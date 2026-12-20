using System;
using System.Collections.Generic;
using Godot;
using Nexas.Runtime;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private const string WarpCommon = @"
uniform float amp = 0.0;
uniform float phase = 0.0;
uniform float period = 64.0;
uniform float ghost_alpha = 0.0;
uniform float ghost_dist = 0.0;
uniform int ghost_count = 0;
uniform int ghost_n = 0;
uniform vec2 ghost_dirs[8];
uniform vec2 size = vec2(800.0, 600.0);
vec2 warp(vec2 uv) {
    float y = amp * sin((uv.x * size.x / max(period, 1.0) + phase) * 6.2831853);
    return uv + vec2(0.0, y / size.y);
}
";

    private const string ScreenWarpCode = "shader_type canvas_item;\nuniform sampler2D screen : hint_screen_texture, filter_linear;\n" + WarpCommon + @"
void fragment() {
    vec2 uv = warp(SCREEN_UV);
    vec3 col = texture(screen, uv).rgb;
    for (int k = 1; k <= ghost_count; k++) {
        float a = ghost_alpha * (1.0 - float(k - 1) / float(ghost_count + 1)) * 0.5;
        float d = ghost_dist * float(k) / float(ghost_count + 1);
        for (int i = 0; i < ghost_n; i++) {
            col = mix(col, texture(screen, uv + ghost_dirs[i] * d / size).rgb, a);
        }
    }
    COLOR = vec4(col, 1.0);
}";

    private const string SpriteWarpCode = "shader_type canvas_item;\nvarying vec4 tint;\n" + WarpCommon + @"
void vertex() {
    tint = COLOR;
}
void fragment() {
    COLOR = texture(TEXTURE, warp(UV)) * tint;
}";

    private static readonly Vector2[][] GhostDirections =
    {
        new[] { new Vector2(-1, -1), new Vector2(1, -1), new Vector2(-1, 1), new Vector2(1, 1) },
        new[] { new Vector2(-1, -1), new Vector2(0, -1), new Vector2(1, -1), new Vector2(-1, 0), new Vector2(1, 0), new Vector2(-1, 1), new Vector2(0, 1), new Vector2(1, 1) },
        new[] { new Vector2(0, -1), new Vector2(-1, 0), new Vector2(0, 1), new Vector2(1, 0) },
        new[] { new Vector2(-1, 0), new Vector2(1, 0) },
        new[] { new Vector2(0, -1), new Vector2(0, 1) },
    };

    private sealed class Warp
    {
        public ShaderMaterial Material = null!;
        public float Amp;
        public float Speed;
        public float Phase;
        public float Ghost;
    }

    private ColorRect? _warpScreen;
    private Warp? _screenWarp;
    private readonly Dictionary<CanvasItem, Warp> _warps = new();
    private static Shader? _screenWarpShader;
    private static Shader? _spriteWarpShader;

    private Warp ScreenWarp()
    {
        if (_screenWarp != null && _warpScreen != null)
        {
            return _screenWarp;
        }

        _screenWarpShader ??= new Shader { Code = ScreenWarpCode };
        var material = new ShaderMaterial { Shader = _screenWarpShader };
        material.SetShaderParameter("size", Screen);
        _warpScreen = new ColorRect { Size = Screen, ZIndex = -1, MouseFilter = Control.MouseFilterEnum.Ignore, Material = material, Visible = false };
        _stage.AddChild(_warpScreen);
        _stage.MoveChild(_warpScreen, _shaker.GetIndex() + 1);
        _screenWarp = new Warp { Material = material };
        return _screenWarp;
    }

    private Warp? SpriteWarp(Sprite2D? sprite)
    {
        if (sprite == null)
        {
            return null;
        }

        if (_warps.TryGetValue(sprite, out Warp? warp) && GodotObject.IsInstanceValid(sprite))
        {
            return warp;
        }

        if (sprite.Material != null)
        {
            return null;
        }

        _spriteWarpShader ??= new Shader { Code = SpriteWarpCode };
        var material = new ShaderMaterial { Shader = _spriteWarpShader };
        material.SetShaderParameter("size", sprite.Texture?.GetSize() ?? Screen);
        sprite.Material = material;
        warp = new Warp { Material = material };
        _warps[sprite] = warp;
        return warp;
    }

    private BuiltinResult WaveEffect(Warp? warp, Node owner, int time, int amp, int speed, int period, int wait)
    {
        if (warp == null)
        {
            return BuiltinResult.Continue;
        }

        warp.Material.SetShaderParameter("period", Math.Max(period, 1) * 8f);
        float fromAmp = warp.Amp;
        float fromSpeed = warp.Speed;
        void Apply(float t)
        {
            warp.Amp = Mathf.Lerp(fromAmp, amp, t);
            warp.Speed = Mathf.Lerp(fromSpeed, speed, t);
            warp.Material.SetShaderParameter("amp", warp.Amp);
            RefreshWarpScreen();
        }

        Tween? tween = EffectTween(owner, "wave", time);
        if (tween == null)
        {
            Apply(1);
            return BuiltinResult.Continue;
        }

        if (_warpScreen != null && warp == _screenWarp)
        {
            _warpScreen.Visible = true;
        }

        tween.TweenMethod(Callable.From<float>(Apply), 0f, 1f, (time & 0xFFFF) / 100.0);
        return WaitScreenTween(tween, wait);
    }

    private BuiltinResult GhostEffect(int time, int mode, int alpha, int distance, int count, int wait)
    {
        Warp warp = ScreenWarp();
        Vector2[] dirs = GhostDirections[Math.Clamp(mode, 0, GhostDirections.Length - 1)];
        var padded = new Vector2[8];
        Array.Copy(dirs, padded, dirs.Length);
        warp.Material.SetShaderParameter("ghost_dirs", padded);
        warp.Material.SetShaderParameter("ghost_n", dirs.Length);
        warp.Material.SetShaderParameter("ghost_dist", (float)distance);
        warp.Material.SetShaderParameter("ghost_count", Math.Max(count, 0));
        float from = warp.Ghost;
        float target = Mathf.Clamp(alpha / 100f, 0f, 1f);
        void Apply(float t)
        {
            warp.Ghost = Mathf.Lerp(from, target, t);
            warp.Material.SetShaderParameter("ghost_alpha", warp.Ghost);
            RefreshWarpScreen();
        }

        Tween? tween = EffectTween(_warpScreen!, "ghost", time);
        if (tween == null)
        {
            Apply(1);
            return BuiltinResult.Continue;
        }

        _warpScreen!.Visible = true;
        tween.TweenMethod(Callable.From<float>(Apply), 0f, 1f, (time & 0xFFFF) / 100.0);
        return WaitScreenTween(tween, wait);
    }

    private void RefreshWarpScreen()
    {
        if (_warpScreen != null && _screenWarp != null)
        {
            _warpScreen.Visible = _screenWarp.Amp > 0.01f || _screenWarp.Ghost > 0.001f;
        }
    }

    private void UpdateWarps(double delta)
    {
        if (_screenWarp != null && _warpScreen is { Visible: true })
        {
            StepWarp(_screenWarp, delta);
        }

        if (_warps.Count == 0)
        {
            return;
        }

        foreach (var (sprite, warp) in new List<KeyValuePair<CanvasItem, Warp>>(_warps))
        {
            if (!GodotObject.IsInstanceValid(sprite))
            {
                _warps.Remove(sprite);
                continue;
            }

            StepWarp(warp, delta);
        }
    }

    private static void StepWarp(Warp warp, double delta)
    {
        warp.Phase = (float)((warp.Phase + warp.Speed * 64.0 * 60.0 / 65536.0 * delta) % 1.0);
        warp.Material.SetShaderParameter("phase", warp.Phase);
    }

    private void ResetWarps()
    {
        if (_screenWarp != null)
        {
            _screenWarp.Amp = _screenWarp.Speed = _screenWarp.Ghost = 0;
            _screenWarp.Material.SetShaderParameter("amp", 0f);
            _screenWarp.Material.SetShaderParameter("ghost_alpha", 0f);
            RefreshWarpScreen();
        }

        foreach (var (sprite, _) in _warps)
        {
            if (GodotObject.IsInstanceValid(sprite))
            {
                sprite.Material = null;
            }
        }

        _warps.Clear();
    }
}
