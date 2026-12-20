using System;
using System.Collections.Generic;
using Godot;
using Nexas.Formats;
using Nexas.Runtime;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private const int OgPlayOnce = 0x400, OgRandomStart = 0x100;
    private const int OgNoWait = int.MinValue;

    private sealed class OgLayer
    {
        public Sprite2D Sprite = null!;
        public int X, Y, Mode;
        public int? TitleQuitX;
        public Vector2 ScaleTo = Vector2.One;
        public int Blend;
        public float Opacity, OpacityTo;
        public double PulsePeriod, PulseTime;
        public float PulseMin, PulseMax;
        public readonly Queue<(string Kind, Action Run)> Queue = new();

        public SpmFile? Spm;
        public string File = "";
        public int Animation, Pattern = -1;
        public double Tick;
        public readonly Dictionary<int, (ImageTexture Texture, Image Image, Vector2I Origin)> Patterns = new();
    }

    private readonly Dictionary<int, OgLayer> _ogLayers = new();
    private readonly List<OgLayer> _ogLeaving = new();
    private int _ogWaitLayer = OgNoWait;
    private bool _ogHardWait, _ogSoundWait;
    private Shader? _ogWhitenShader, _ogGlowShader;

    private static readonly string[] OgEffectKinds = { "position", "scale", "modulate:a", "rotation_degrees" };

    private void EndOriginalWait()
    {
        _ogWaitLayer = OgNoWait;
        _ogHardWait = _ogSoundWait = false;
    }

    private OgLayer? Og(int id)
    {
        if (Layer(id) is not Sprite2D sprite)
        {
            return null;
        }

        if (!_ogLayers.TryGetValue(id, out OgLayer? layer) || layer.Sprite != sprite)
        {
            Vector2 corner = sprite.Position - (sprite.Texture?.GetSize() ?? Vector2.Zero) / 2;
            layer = new OgLayer
            {
                Sprite = sprite, X = Mathf.RoundToInt(corner.X), Y = Mathf.RoundToInt(corner.Y), Blend = 3, Opacity = sprite.Modulate.A,
                OpacityTo = sprite.Modulate.A,
            };
            _ogLayers[id] = layer;
        }

        return layer;
    }

    private void ForgetOriginalLayer(int id)
    {
        if (id >= 0 || id == OriginalBackground)
        {
            if (id == 19 && TitleGallery) ClearLayer(OgGallery);
            _ogLayers.Remove(id);
            _ogButtons.Remove(id);
            _ogScaleCenter.Remove(id);
            _ogRotateCenter.Remove(id);
            return;
        }

        DropLeavingLayers();
        _ogLayers.Clear();
        _ogButtons.Clear();
        _ogScaleCenter.Clear();
        _ogRotateCenter.Clear();
    }

    private void DropLeavingLayers()
    {
        foreach (OgLayer leaving in _ogLeaving)
        {
            leaving.Sprite.QueueFree();
        }

        _ogLeaving.Clear();
    }

    private void OriginalImageLayer(int id, string file, int x, int y, int mode)
    {
        ClearLayer(id);
        LayerLoadImage(id, file, x, y, mode);
        if (Layer(id) is Sprite2D sprite)
        {
            _ogLayers[id] = new OgLayer { Sprite = sprite, X = x, Y = y, Mode = mode };
        }
    }

    private void OriginalSpmLayer(int id, string file, int animation, int x, int y, int mode)
    {
        SpmFile? spm = _game?.LoadSpm(file);
        if (spm == null)
        {
            Log($"missing picture {file}");
            return;
        }

        ClearLayer(id);
        var sprite = new Sprite2D { Centered = false, Position = new Vector2(x, y), ZIndex = LayerZ(id, mode) };
        _layers.AddChild(sprite);
        _layerSprites[id] = sprite;
        _ogLayers[id] = new OgLayer { Sprite = sprite, X = x, Y = y, Mode = mode, Spm = spm, File = file };
        SetOriginalAnimation(id, animation, 0);
    }

    private void SaveOriginalLayer(int id, LayerState saved)
    {
        if (Og(id) is not OgLayer layer)
        {
            return;
        }

        saved.Og = new OgLayerState
        {
            X = layer.X, Y = layer.Y, Blend = layer.Blend, Opacity = layer.OpacityTo, Tick = layer.Tick,
            PulsePeriod = layer.PulsePeriod, PulseMin = layer.PulseMin, PulseMax = layer.PulseMax,
        };
        if (OriginalRunning(layer, "scale") != null)
        {
            saved.ScaleX = layer.ScaleTo.X;
            saved.ScaleY = layer.ScaleTo.Y;
        }

        if (OriginalRunning(layer, "position") != null)
        {
            Vector2 target = layer.Spm != null ? new Vector2(layer.X, layer.Y) : LayerPoint(layer.Sprite, layer.X, layer.Y);
            saved.X = target.X;
            saved.Y = target.Y;
        }

        if (_ogButtons.TryGetValue(id, out OgButton? button))
        {
            saved.Og.Button = new[] { button.Clickable, button.PerPixel, button.SaveOnClick };
        }
    }

    private bool RestoreOriginalLayer(LayerState saved)
    {
        if (saved.Og is not OgLayerState og)
        {
            return false;
        }

        string[] parts = saved.File.Split(':');
        if (saved.File.StartsWith(SpmPrefix, StringComparison.Ordinal) && parts.Length == 3 && int.TryParse(parts[2], out int animation))
        {
            OriginalSpmLayer(saved.Id, parts[1], animation, og.X, og.Y, saved.Mode);
        }
        else
        {
            OriginalImageLayer(saved.Id, saved.File, og.X, og.Y, saved.Mode);
        }

        if (Og(saved.Id) is not OgLayer layer)
        {
            return true;
        }

        layer.Sprite.Position = new Vector2(saved.X, saved.Y);
        layer.Sprite.Scale = new Vector2(saved.ScaleX, saved.ScaleY);
        layer.Sprite.RotationDegrees = saved.Rotation;
        layer.Blend = og.Blend;
        layer.Opacity = layer.OpacityTo = og.Opacity;
        layer.Tick = og.Tick;
        layer.PulsePeriod = og.PulsePeriod;
        layer.PulseMin = og.PulseMin;
        layer.PulseMax = og.PulseMax;
        ApplyOriginalBlend(layer);
        if (og.Button is { Length: 3 } button)
        {
            MakeOriginalButton(saved.Id, true, button[0], button[1], button[2]);
        }

        return true;
    }

    private void SetOriginalAnimation(int id, int animation, int start)
    {
        if (Og(id) is not { Spm: SpmFile spm } layer || animation < 0 || animation >= spm.Animations.Count)
        {
            return;
        }

        layer.Animation = animation;
        layer.Tick = Math.Max(start, 0);
        if (start < 0 && (layer.Mode & OgRandomStart) != 0)
        {
            layer.Tick = GD.RandRange(0, Math.Max(AnimationTicks(spm.Animations[animation]) - 1, 0));
        }

        string name = $"{SpmPrefix}{layer.File}:{animation}";
        _layerFiles[id] = (name, false, layer.Mode);
        if (_system.SeenImages.Add(name.ToLowerInvariant()))
        {
            MarkSystemDirty();
        }

        ShowOriginalFrame(layer);
    }

    private static int AnimationTicks(SpmFile.Animation animation)
    {
        int total = 0;
        foreach (SpmFile.Frame frame in animation.Frames)
        {
            total += frame.Duration + 1;
        }

        return total;
    }

    private void SetOriginalLayerMode(int id, int mode)
    {
        if (Og(id) is OgLayer layer)
        {
            layer.Mode = mode;
            layer.Sprite.ZIndex = LayerZ(id, mode);
            if (_layerFiles.TryGetValue(id, out var file))
            {
                _layerFiles[id] = file with { Mode = mode };
            }
        }
    }

    private void ShowOriginalFrame(OgLayer layer)
    {
        SpmFile.Animation animation = layer.Spm!.Animations[layer.Animation];
        int total = AnimationTicks(animation);
        int pattern = -1;
        if (total > 0)
        {
            int tick = (layer.Mode & OgPlayOnce) != 0 ? (int)Math.Min(layer.Tick, total - 1) : (int)(layer.Tick % total);
            foreach (SpmFile.Frame frame in animation.Frames)
            {
                tick -= frame.Duration + 1;
                if (tick < 0)
                {
                    pattern = frame.Patterns.Length > 0 ? frame.Patterns[0] : -1;
                    break;
                }
            }
        }

        if (pattern < 0 || pattern >= layer.Spm.Patterns.Count)
        {
            layer.Pattern = -1;
            layer.Sprite.Texture = null;
            return;
        }

        if (pattern == layer.Pattern)
        {
            return;
        }

        layer.Pattern = pattern;
        if (!layer.Patterns.TryGetValue(pattern, out var shown))
        {
            Image image = _game!.RenderSpmPattern(layer.Spm, pattern);
            shown = (MajikoiRPlus.Game.Upscaler.Texture(image), image, layer.Spm.Patterns[pattern].Bounds.Position);
            layer.Patterns[pattern] = shown;
        }

        layer.Sprite.Texture = shown.Texture;
        layer.Sprite.Offset = shown.Origin;
    }

    private void ApplyOriginalBlend(OgLayer layer)
    {
        float amount = layer.Opacity;
        if (layer.PulsePeriod > 0)
        {
            double turn = layer.PulseTime / layer.PulsePeriod * Math.Tau;
            amount *= layer.PulseMax - (layer.PulseMax - layer.PulseMin) * (float)(1 + Math.Cos(turn)) / 2;
        }

        amount = Mathf.Clamp(amount, 0f, 1f);
        Sprite2D sprite = layer.Sprite;
        sprite.Modulate = sprite.Modulate with { A = layer.Blend is 3 or 4 or 5 ? amount : 1f };
        sprite.SelfModulate = layer.Blend == 1 ? new Color(amount, amount, amount) : Colors.White;
        switch (layer.Blend)
        {
            case 2:
                OriginalMaterial(sprite, _ogWhitenShader ??= new Shader
                {
                    Code = "shader_type canvas_item; uniform float amount; void fragment() { COLOR.rgb = mix(COLOR.rgb, vec3(1.0), amount); }",
                }, amount);
                break;
            case 4:
            case 5:
                var mode = layer.Blend == 4 ? CanvasItemMaterial.BlendModeEnum.Add : CanvasItemMaterial.BlendModeEnum.Sub;
                if (sprite.Material is not CanvasItemMaterial current || current.BlendMode != mode)
                {
                    sprite.Material = new CanvasItemMaterial { BlendMode = mode };
                }

                break;
            case 6:
                OriginalMaterial(sprite, _ogGlowShader ??= new Shader
                {
                    Code = "shader_type canvas_item; render_mode blend_premul_alpha; uniform float amount; " +
                           "void fragment() { float a = COLOR.a * amount; COLOR = vec4(COLOR.rgb * a * 2.0, a); }",
                }, amount);
                break;
            default:
                sprite.Material = null;
                break;
        }
    }

    private static void OriginalMaterial(Sprite2D sprite, Shader shader, float amount)
    {
        if (sprite.Material is not ShaderMaterial material || material.Shader != shader)
        {
            material = new ShaderMaterial { Shader = shader };
            sprite.Material = material;
        }

        material.SetShaderParameter("amount", amount);
    }

    private Tween? OriginalRunning(OgLayer layer, string kind) =>
        _effectTweens.TryGetValue((layer.Sprite.GetInstanceId(), kind), out Tween? tween) && tween.IsValid() && tween.IsRunning() ? tween : null;

    private bool OriginalBusy(OgLayer layer, string kind) =>
        kind.Length > 0 ? OriginalRunning(layer, kind) != null : Array.Exists(OgEffectKinds, one => OriginalRunning(layer, one) != null);

    private static void RunOriginalQueue(OgLayer layer)
    {
        while (layer.Queue.TryDequeue(out var next))
        {
            next.Run();
        }
    }

    private BuiltinResult OriginalLayerEffect(int id, string kind, bool queue, bool wait, Action<OgLayer> run)
    {
        if (Og(id) is not OgLayer layer)
        {
            return BuiltinResult.Continue;
        }

        if (queue && !Skipping && (layer.Queue.Count > 0 || OriginalBusy(layer, kind)))
        {
            layer.Queue.Enqueue((kind, () => run(layer)));
            return wait ? WaitOriginalLayers(id, false) : BuiltinResult.Continue;
        }

        RunOriginalQueue(layer);
        run(layer);
        if (wait && OriginalRunning(layer, kind) is Tween tween)
        {
            _waitTweens.Add(tween);
            _waitingEffects = true;
            return BuiltinResult.Wait;
        }

        return BuiltinResult.Continue;
    }

    private Tween? OriginalTween(Node node, string property, int time)
    {
        Tween? tween = EffectTween(node, property, time);
        if (tween != null && (time & 0x30000) != 0)
        {
            tween.SetTrans(Tween.TransitionType.Quad).SetEase((time & 0x10000) != 0 ? Tween.EaseType.In : Tween.EaseType.Out);
        }

        return tween;
    }

    private BuiltinResult OriginalFade(int id, int time, int blend, int percent, bool queue, bool wait) =>
        OriginalLayerEffect(id, "modulate:a", queue, wait, layer =>
        {
            layer.Blend = blend;
            float target = layer.OpacityTo = percent / 100f;
            void Set(float value)
            {
                layer.Opacity = value;
                ApplyOriginalBlend(layer);
                if (id == 19 && TitleGallery) _ogLayers[OgGallery].Sprite.Modulate = layer.Sprite.Modulate;
            }

            Tween? tween = OriginalTween(layer.Sprite, "modulate:a", time);
            if (tween == null)
            {
                Set(target);
                return;
            }

            ApplyOriginalBlend(layer);
            tween.TweenMethod(Callable.From<float>(Set), layer.Opacity, target, (time & 0xFFFF) / 100.0);
        });

    private BuiltinResult OriginalPulse(int id, int time, int low, int high, bool queue) =>
        OriginalLayerEffect(id, "pulse", queue, false, layer =>
        {
            layer.PulsePeriod = (time & 0xFFFF) / 100.0;
            layer.PulseTime = 0;
            layer.PulseMin = low / 100f;
            layer.PulseMax = high / 100f;
            ApplyOriginalBlend(layer);
        });

    private BuiltinResult OriginalMove(int id, int time, int x, int y, bool queue, bool wait) =>
        OriginalLayerEffect(id, "position", queue, wait, layer =>
        {
            layer.X = x;
            layer.Y = y;
            Sprite2D sprite = layer.Sprite;
            Vector2 target = layer.Spm != null ? new Vector2(x, y) : LayerPoint(sprite, x, y);
            Tween? tween = OriginalTween(sprite, "position", time);
            if (tween == null)
            {
                sprite.Position = target;
                return;
            }

            tween.TweenProperty(sprite, "position", target, (time & 0xFFFF) / 100.0);
        });

    private BuiltinResult OriginalScale(int id, int time, int sx, int sy, bool queue, bool wait) =>
        OriginalLayerEffect(id, "scale", queue, wait, layer => ScaleOriginalLayer(id, layer, time, sx, sy));

    private void ScaleOriginalLayer(int id, OgLayer layer, int time, int sx, int sy)
    {
        Sprite2D sprite = layer.Sprite;
        var scale = new Vector2(Math.Max(sx, 0), Math.Max(sy, 0)) / 100f;
        layer.ScaleTo = scale;
        Vector2 position = sprite.Position;
        bool centred = layer.Spm != null || !_ogScaleCenter.TryGetValue(id, out Vector2 set) || set == new Vector2(-999999, -999999);
        if (!centred)
        {
            Vector2 size = sprite.Texture?.GetSize() ?? Vector2.Zero;
            set = _ogScaleCenter[id];
            var anchor = new Vector2(set.X == -999999 ? size.X / 2 : set.X, set.Y == -999999 ? size.Y / 2 : set.Y);
            Vector2 point = sprite.Position - size * sprite.Scale / 2 + anchor * sprite.Scale;
            position = point - anchor * scale + size * scale / 2;
        }

        Tween? tween = OriginalTween(sprite, "scale", time);
        double seconds = (time & 0xFFFF) / 100.0;
        if (tween == null)
        {
            sprite.Scale = scale;
            sprite.Position = position;
            return;
        }

        tween.SetParallel();
        tween.TweenProperty(sprite, "scale", scale, seconds);
        if (!centred)
        {
            tween.TweenProperty(sprite, "position", position, seconds);
        }
    }

    private void RemoveOriginalLayers(int id, bool afterEffects)
    {
        if (id < 0)
        {
            foreach (int layer in new List<int>(_layerSprites.Keys))
            {
                if (layer != OriginalBackground)
                {
                    RemoveOriginalLayers(layer, afterEffects);
                }
            }

            if (!afterEffects)
            {
                DropLeavingLayers();
            }

            return;
        }

        if (afterEffects && !Skipping && _ogLayers.TryGetValue(id, out OgLayer? leaving) && leaving.Sprite == Layer(id) &&
            (leaving.Queue.Count > 0 || OriginalBusy(leaving, "")))
        {
            _layerSprites.Remove(id);
            _ogLeaving.Add(leaving);
        }

        ClearLayer(id);
    }

    private BuiltinResult WaitOriginalLayers(int id, bool hard)
    {
        _ogWaitLayer = id;
        _ogHardWait = hard;
        if (Skipping)
        {
            FinishOriginalEffects();
        }

        if (!CollectOriginalWaits())
        {
            EndOriginalWait();
            return BuiltinResult.Continue;
        }

        _waitingEffects = true;
        return BuiltinResult.Wait;
    }

    private bool CollectOriginalWaits()
    {
        var waited = new List<OgLayer>();
        if (_ogWaitLayer >= 0)
        {
            if (_ogLayers.TryGetValue(_ogWaitLayer, out OgLayer? one))
            {
                waited.Add(one);
            }
        }
        else
        {
            waited.AddRange(_ogLayers.Values);
            waited.AddRange(_ogLeaving);
        }

        bool busy = false;
        foreach (OgLayer layer in waited)
        {
            foreach (string kind in OgEffectKinds)
            {
                if (OriginalRunning(layer, kind) is Tween tween)
                {
                    busy = true;
                    if (!_waitTweens.Contains(tween))
                    {
                        _waitTweens.Add(tween);
                    }
                }
            }
        }

        return busy;
    }

    private void FinishOriginalEffects()
    {
        var layers = new List<OgLayer>(_ogLayers.Values);
        layers.AddRange(_ogLeaving);
        foreach (OgLayer layer in layers)
        {
            FinishOriginalLayer(layer);
        }
    }

    private void FinishOriginalLayer(OgLayer layer)
    {
        foreach (string kind in OgEffectKinds)
        {
            OriginalRunning(layer, kind)?.CustomStep(1000);
        }

        while (layer.Queue.TryDequeue(out var next))
        {
            next.Run();
            OriginalRunning(layer, next.Kind)?.CustomStep(1000);
        }
    }

    private void UpdateOriginalLayers(double delta)
    {
        if (!_originalGame)
        {
            return;
        }

        if (!_waitingEffects)
        {
            EndOriginalWait();
        }

        if (Skipping)
        {
            FinishOriginalEffects();
        }

        foreach (OgLayer layer in _ogLayers.Values)
        {
            UpdateOriginalLayer(layer, delta);
        }

        for (int i = _ogLeaving.Count - 1; i >= 0; i--)
        {
            OgLayer layer = _ogLeaving[i];
            UpdateOriginalLayer(layer, delta);
            if (layer.Queue.Count == 0 && !OriginalBusy(layer, ""))
            {
                layer.Sprite.QueueFree();
                _ogLeaving.RemoveAt(i);
            }
        }

        if (_ogWaitLayer != OgNoWait)
        {
            CollectOriginalWaits();
        }
    }

    private void UpdateOriginalLayer(OgLayer layer, double delta)
    {
        while (layer.Queue.TryPeek(out var next) && !OriginalBusy(layer, next.Kind))
        {
            layer.Queue.Dequeue();
            next.Run();
        }

        if (layer.PulsePeriod > 0)
        {
            layer.PulseTime = (layer.PulseTime + delta) % layer.PulsePeriod;
            ApplyOriginalBlend(layer);
        }

        if (layer.Spm != null)
        {
            layer.Tick += delta * 60;
            ShowOriginalFrame(layer);
        }
    }

    private BuiltinResult WaitOriginalSound(int channel)
    {
        double longest = 0;
        foreach (var (id, player) in _se)
        {
            if (id >= 0 && (channel < 0 || id == channel) && player.Playing &&
                player.Stream is AudioStreamOggVorbis { Loop: false } stream)
            {
                longest = Math.Max(longest, stream.GetLength() - player.GetPlaybackPosition());
            }
        }

        if (longest <= 0 || Skipping)
        {
            return BuiltinResult.Continue;
        }

        _ogSoundWait = channel < 0;
        _ogHardWait = channel >= 0;
        return WaitTime((int)Math.Ceiling(longest * 100));
    }

    private void StopOriginalSoundWait()
    {
        if (!_ogSoundWait)
        {
            return;
        }

        foreach (var (id, player) in _se)
        {
            if (id >= 0 && player.Stream is AudioStreamOggVorbis { Loop: false })
            {
                player.Stop();
            }
        }
    }
}
