using System;
using System.Collections.Generic;
using Godot;
using Nexas.Runtime;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private Node2D _shaker = null!;
    private ColorRect _flash = null!;
    private Node2D _spin = null!;
    private float _spinFlip;

    private sealed class Shake
    {
        public CanvasItem Target = null!;
        public double Left;
        public double Total;
        public float Amplitude;
        public Vector2 Applied;
    }

    private readonly List<Shake> _shakes = new();
    private readonly Random _random = new();

    private void BuildEffects()
    {
        _shaker = new Node2D();
        _stage.AddChild(_shaker);
        _stage.MoveChild(_shaker, _layers.GetIndex());
        _spin = new Node2D { Position = Screen / 2 };
        _shaker.AddChild(_spin);
        var unspin = new Node2D { Position = -Screen / 2 };
        _spin.AddChild(unspin);
        _layers.Reparent(unspin, false);

        // Fork: ScreenTintB suma un color a la pantalla (255,255,255 = destello blanco; 0,0,0 = nada).
        _flash = new ColorRect
        {
            Size = Screen, ZIndex = 450, MouseFilter = MouseFilterEnum.Ignore, Color = new Color(0, 0, 0, 1),
            Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add },
        };
        _stage.AddChild(_flash);
    }

    private const int VisualBackground = -3;

    private void ScreenColor(int visual)
    {
        object[]? row = _game?.VisualRow(visual);
        if (row == null || row[0] is not int r || row[1] is not int g || row[2] is not int b)
        {
            return;
        }

        LayerLoadImage(VisualBackground, VisualPrefix + visual, (int)row[3], (int)row[4], 0);
        MarkVisualSeen(visual);
        _layers.Modulate = new Color(r / 255f, g / 255f, b / 255f);
    }

    // Fork: el último argumento es "esperar", no "encender": ScreenTintB(10, 255,255,255, 1) sube a
    // blanco y espera; ScreenTintB(10, 0,0,0, 0) vuelve. Antes el segundo cortaba al primero al instante.
    private BuiltinResult Flash(int time, int r, int g, int b, bool wait)
    {
        var target = new Color(r / 255f, g / 255f, b / 255f, 1);
        Tween? tween = EffectTween(_flash, "color", time);
        if (tween == null)
        {
            _flash.Color = target;
            return BuiltinResult.Continue;
        }

        tween.TweenProperty(_flash, "color", target, time / 100.0);
        if (wait)
        {
            _waitTweens.Add(tween);
            _waitingEffects = true;
            return BuiltinResult.Wait;
        }

        return BuiltinResult.Continue;
    }

    private BuiltinResult ScreenTurn(int time, int flip, int turn, int wait)
    {
        float fromTurn = _spin.RotationDegrees;
        float fromFlip = _spinFlip;
        void Apply(float t)
        {
            _spin.RotationDegrees = Mathf.Lerp(fromTurn, turn, t);
            _spinFlip = Mathf.Lerp(fromFlip, flip, t);
            _spin.Scale = new Vector2(Mathf.Cos(Mathf.DegToRad(_spinFlip)), 1);
        }

        Tween? tween = EffectTween(_spin, "turn", time);
        if (tween == null)
        {
            Apply(1);
            return BuiltinResult.Continue;
        }

        tween.TweenMethod(Callable.From<float>(Apply), 0f, 1f, (time & 0xFFFF) / 100.0);
        return WaitScreenTween(tween, wait);
    }

    private BuiltinResult ScreenPan(int time, int x, int y, int wait)
    {
        Vector2 target = new(-x, -y);
        Tween? tween = EffectTween(_spin, "pan", time);
        if (tween == null)
        {
            _spin.Position = Screen / 2 + target;
            return BuiltinResult.Continue;
        }

        tween.TweenProperty(_spin, "position", Screen / 2 + target, (time & 0xFFFF) / 100.0);
        return WaitScreenTween(tween, wait);
    }

    private BuiltinResult WaitScreenTween(Tween tween, int wait)
    {
        if (wait == 0)
        {
            return BuiltinResult.Continue;
        }

        _waitTweens.Add(tween);
        _waitingEffects = true;
        return BuiltinResult.Wait;
    }

    private void ResetScreenTurn()
    {
        EffectTween(_spin, "turn", 0);
        EffectTween(_spin, "pan", 0);
        _spinFlip = 0;
        _spin.Position = Screen / 2;
        _spin.RotationDegrees = 0;
        _spin.Scale = Vector2.One;
    }

    private BuiltinResult WaitScreenEffects()
    {
        var running = new List<Tween>();
        var nodes = new List<Node> { _fade, _flash, _spin, _layers };
        if (_warpScreen != null)
        {
            nodes.Add(_warpScreen);
        }

        foreach (Node node in nodes)
        {
            ulong id = node.GetInstanceId();
            foreach (var (key, tween) in _effectTweens)
            {
                if (key.Item1 == id && tween.IsValid() && tween.IsRunning())
                {
                    running.Add(tween);
                }
            }
        }

        if (Skipping)
        {
            foreach (Tween tween in running)
            {
                tween.CustomStep(1000);
            }

            return BuiltinResult.Continue;
        }

        if (running.Count == 0)
        {
            return BuiltinResult.Continue;
        }

        _waitTweens.AddRange(running);
        _waitingEffects = true;
        return BuiltinResult.Wait;
    }

    private BuiltinResult StartShake(CanvasItem? target, int time, float amplitude, bool wait)
    {
        if (target == null || time <= 0 || amplitude <= 0)
        {
            return BuiltinResult.Continue;
        }

        _shakes.RemoveAll(s =>
        {
            if (s.Target != target)
            {
                return false;
            }

            ApplyShake(s, Vector2.Zero);
            return true;
        });
        _shakes.Add(new Shake { Target = target, Left = time / 100.0, Total = time / 100.0, Amplitude = amplitude });
        if (wait)
        {
            Tween tween = CreateTween();
            tween.TweenInterval(time / 100.0);
            _waitTweens.Add(tween);
            _waitingEffects = true;
            return BuiltinResult.Wait;
        }

        return BuiltinResult.Continue;
    }

    private void UpdateShakes(double delta)
    {
        for (int i = _shakes.Count - 1; i >= 0; i--)
        {
            Shake shake = _shakes[i];
            if (!IsInstanceValid(shake.Target))
            {
                _shakes.RemoveAt(i);
                continue;
            }

            shake.Left -= delta;
            if (shake.Left <= 0)
            {
                ApplyShake(shake, Vector2.Zero);
                _shakes.RemoveAt(i);
                continue;
            }

            float strength = shake.Amplitude * (float)(shake.Left / shake.Total);
            var offset = new Vector2((float)(_random.NextDouble() * 2 - 1), (float)(_random.NextDouble() * 2 - 1)) * strength;
            ApplyShake(shake, offset);
        }
    }

    private static void ApplyShake(Shake shake, Vector2 offset)
    {
        switch (shake.Target)
        {
            case Sprite2D sprite:
                sprite.Offset += offset - shake.Applied;
                break;
            case Node2D node:
                node.Position += offset - shake.Applied;
                break;
        }

        shake.Applied = offset;
    }

    private BuiltinResult LayerFlip(int id, int time, int degreesX, int degreesY, int wait)
    {
        Sprite2D? sprite = Layer(id);
        if (sprite == null)
        {
            return BuiltinResult.Continue;
        }

        Vector2 baseScale = sprite.Scale.Abs();
        var target = new Vector2(
            baseScale.X * Mathf.Cos(Mathf.DegToRad(degreesY)),
            baseScale.Y * Mathf.Cos(Mathf.DegToRad(degreesX)));
        target = new Vector2(Mathf.Abs(target.X) < 0.001f ? 0.001f : target.X, Mathf.Abs(target.Y) < 0.001f ? 0.001f : target.Y);
        return Animate(sprite, "scale", target, time, wait);
    }
}
