using System;
using System.Collections.Generic;
using Godot;
using Nexas.Runtime;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private enum OgFx
    {
        Fade,
        Cross,
        Mosaic,
        Scroll,
        Curtain,
        Rule,
        Turn,
        Wave,
        ScrollCross,
        RuleCross,
    }

    private const string OgFxShaderCode = @"
shader_type canvas_item;
uniform sampler2D screen_tex : hint_screen_texture, filter_nearest;
uniform sampler2D old_tex : filter_linear;
uniform sampler2D rule_tex : filter_linear;
uniform int kind = 0;
uniform float v = 1.0;
uniform bool reverse = false;
uniform vec4 base_colour : source_color = vec4(0.0, 0.0, 0.0, 1.0);
uniform bool use_old = false;
uniform vec2 dir = vec2(0.0);
uniform vec2 old_dir = vec2(0.0);
uniform bool old_fade = false;
uniform bool opaque = false;
uniform bool flip_h = false;
uniform bool flip_v = false;
uniform vec2 zoom = vec2(1.0);
uniform vec2 centre = vec2(400.0, 300.0);
uniform int axis = 0;
uniform float amp = 0.0;
uniform float freq = 1.0;
const vec2 size = vec2(800.0, 600.0);

vec2 to_screen(vec2 g, vec2 uv, vec2 screen_uv, vec2 k) {
    return screen_uv + (g - uv) * k;
}

bool inside(vec2 g) {
    return g.x >= 0.0 && g.y >= 0.0 && g.x < 1.0 && g.y < 1.0;
}

void fragment() {
    vec2 k = vec2(dFdx(SCREEN_UV.x) / max(dFdx(UV.x), 1e-6), dFdy(SCREEN_UV.y) / max(dFdy(UV.y), 1e-6));
    vec2 px = UV * size;
    vec2 g = UV;
    float a = v;
    vec4 base = use_old ? texture(old_tex, SCREEN_UV) : base_colour;
    if (kind == 0) {
        vec2 s = mix(vec2(1.0), zoom, 1.0 - v);
        g = ((px - centre) / s + centre) / size;
    } else if (kind == 2) {
        float block = floor(65.0 - 64.0 * v);
        g = (floor(px / block) + 0.5) * block / size;
    } else if (kind == 3) {
        g = UV - dir * (1.0 - v);
        if (opaque) {
            a = 1.0;
        }
    } else if (kind == 4) {
        float col = floor(px.x / 20.0) * 20.0;
        float p = (reverse ? 1.0 - v : v) * (size.x + 256.0);
        float t = reverse ? p - col : col + 256.0 - p;
        a = 1.0 - clamp(t / 128.0, 0.0, 1.0);
    } else if (kind == 5 || kind == 9) {
        vec2 ruv = vec2(flip_h ? 1.0 - UV.x : UV.x, flip_v ? 1.0 - UV.y : UV.y);
        float m = texture(rule_tex, ruv).r * 255.0;
        a = clamp((m + 512.0 * v - 256.0) / 256.0, 0.0, 1.0);
    } else if (kind == 6) {
        float c = cos((1.0 - v) * PI * 0.5);
        if (c < 0.001) {
            g = vec2(-1.0);
        } else if (axis == 0 || axis == 2) {
            g.y = (UV.y - 0.5) / c + 0.5;
        } else {
            g.x = (UV.x - 0.5) / c + 0.5;
        }
    } else if (kind == 7) {
        vec2 d = px - vec2(400.0, 300.0);
        float dist = length(d);
        float phi = atan(d.y, d.x);
        float theta = 2.0 * PI * (dist - 256.0 * v) * freq / 2880.0;
        float disp = 256.0 * (1.0 - v) * sin(theta) * amp;
        g = (px - vec2(cos(phi), sin(phi)) * disp) / size;
    }
    vec3 scene = inside(g) ? texture(screen_tex, to_screen(g, UV, SCREEN_UV, k)).rgb : vec3(0.0);
    vec3 result = mix(base.rgb, scene, a);
    if (kind == 8) {
        vec2 ng = UV - dir * (1.0 - v);
        vec2 og = UV - old_dir * v;
        if (inside(ng)) {
            result = texture(screen_tex, to_screen(ng, UV, SCREEN_UV, k)).rgb;
        } else if (inside(og)) {
            vec3 o = texture(old_tex, to_screen(og, UV, SCREEN_UV, k)).rgb;
            result = old_fade ? o * (1.0 - v) : o;
        } else {
            result = vec3(0.0);
        }
    }
    COLOR = vec4(result, 1.0);
}
";

    private static readonly int[] OgFadeModes = { 0, 2, 1, 3, 4, 5 };

    private static readonly Vector2[] OgScrollDirections =
    {
        new(0, 0), new(1, 0), new(1, 1), new(0, 1), new(-1, 1), new(-1, 0), new(-1, -1), new(0, -1), new(1, -1),
    };

    private static Shader? _ogFxShader;
    private ColorRect? _ogFxRect;
    private ShaderMaterial? _ogFxMaterial;
    private Tween? _ogFxTween;
    private Action? _ogFxFinish;

    private static (OgFx Kind, int Mode)? OriginalEffect(int id) => id switch
    {
        >= 186 and <= 191 => (OgFx.Fade, OgFadeModes[id - 186]),
        192 or 199 or 206 => (OgFx.Cross, 0),
        >= 193 and <= 198 => (OgFx.Fade, OgFadeModes[id - 193]),
        >= 200 and <= 205 => (OgFx.Fade, OgFadeModes[id - 200]),
        >= 207 and <= 212 => (OgFx.Mosaic, OgFadeModes[id - 207]),
        213 => (OgFx.Cross, 0),
        214 => (OgFx.Scroll, 0),
        215 => (OgFx.Scroll, 2),
        216 => (OgFx.Scroll, 1),
        217 => (OgFx.Scroll, 3),
        218 => (OgFx.Scroll, 4),
        219 => (OgFx.Scroll, 5),
        220 => (OgFx.ScrollCross, 1),
        221 => (OgFx.Scroll, 6),
        222 => (OgFx.Scroll, 7),
        223 => (OgFx.ScrollCross, 0),
        224 => (OgFx.Curtain, 0),
        225 => (OgFx.Curtain, 2),
        226 => (OgFx.Rule, 0),
        227 => (OgFx.Rule, 2),
        228 => (OgFx.Rule, 1),
        229 => (OgFx.Rule, 3),
        230 => (OgFx.RuleCross, 0),
        >= 231 and <= 234 => (OgFx.Turn, id - 231),
        235 => (OgFx.Wave, 0),
        236 => (OgFx.Wave, 2),
        237 => (OgFx.Wave, 1),
        238 => (OgFx.Wave, 3),
        239 => (OgFx.Cross, 0),
        _ => null,
    };

    private static bool OriginalEffectOut(OgFx kind, int mode) => kind switch
    {
        OgFx.Cross or OgFx.ScrollCross or OgFx.RuleCross => false,
        OgFx.Turn => mode is 1 or 3,
        OgFx.Curtain => mode == 2,
        _ => mode is 2 or 3 or 5 or 7,
    };

    private BuiltinResult OriginalTransitionEffect(int id, IReadOnlyList<ScriptValue> a, Color? coverColour)
    {
        if (OriginalEffect(id) is not { } effect)
        {
            return BuiltinResult.Continue;
        }

        FinishOriginalEffect();
        int raw = Int(a, 0);
        int time = raw & 0xFFFF;
        bool wait = Int(a, a.Count - 1) == 0;
        bool goingOut = OriginalEffectOut(effect.Kind, effect.Mode);
        bool cross = effect.Kind is OgFx.Cross or OgFx.ScrollCross or OgFx.RuleCross;
        Color target = coverColour ?? Colors.Black;

        Action finish = goingOut
            ? () => SetOriginalCover(target)
            : () => SetOriginalCover(null);

        if ((raw & 0x20000) != 0 || time <= 0 || Skipping)
        {
            finish();
            return BuiltinResult.Continue;
        }

        Image? old = cross ? GetViewport().GetTexture().GetImage() : null;
        ShaderMaterial material = OriginalEffectMaterial();
        Color baseColour = goingOut
            ? target
            : effect.Mode is 1 or 4 && effect.Kind is not OgFx.Turn ? Colors.White : Colors.Black;

        material.SetShaderParameter("kind", effect.Kind switch
        {
            OgFx.Fade or OgFx.Cross => 0,
            OgFx.Mosaic => 2,
            OgFx.Scroll => 3,
            OgFx.Curtain => 4,
            OgFx.Rule => 5,
            OgFx.Turn => 6,
            OgFx.Wave => 7,
            OgFx.ScrollCross => 8,
            OgFx.RuleCross => 9,
            _ => 0,
        });
        material.SetShaderParameter("reverse", goingOut);
        material.SetShaderParameter("base_colour", baseColour);
        material.SetShaderParameter("use_old", old != null);
        material.SetShaderParameter("old_tex", old != null ? Variant.From(ImageTexture.CreateFromImage(old)) : default);
        material.SetShaderParameter("opaque", effect.Kind == OgFx.Scroll && effect.Mode is 6 or 7);
        material.SetShaderParameter("dir", Vector2.Zero);
        material.SetShaderParameter("old_dir", Vector2.Zero);
        material.SetShaderParameter("old_fade", effect.Kind == OgFx.ScrollCross && effect.Mode == 1);
        material.SetShaderParameter("zoom", Vector2.One);
        material.SetShaderParameter("centre", new Vector2(400, 300));
        material.SetShaderParameter("flip_h", false);
        material.SetShaderParameter("flip_v", false);
        material.SetShaderParameter("axis", 0);
        material.SetShaderParameter("amp", 0f);
        material.SetShaderParameter("freq", 1f);

        switch (effect.Kind)
        {
            case OgFx.Fade when id is >= 193 and <= 198:
                material.SetShaderParameter("zoom", new Vector2(Math.Max(1, Int(a, 1)), Math.Max(1, Int(a, 2))) / 100f);
                material.SetShaderParameter("centre", new Vector2(Int(a, 3), Int(a, 4)));
                break;
            case OgFx.Scroll:
                material.SetShaderParameter("dir", ScrollDirection(Int(a, 1)));
                break;
            case OgFx.ScrollCross:
                material.SetShaderParameter("dir", ScrollDirection(Int(a, 1)));
                material.SetShaderParameter("old_dir", ScrollDirection(Int(a, 2)));
                break;
            case OgFx.Rule:
            case OgFx.RuleCross:
                int rule = Int(a, 1);
                int number = rule & 0xFFFF;
                if (!_ruleTextures.TryGetValue(number, out ImageTexture? mask))
                {
                    mask = LoadRule($"rule{number + 1:00}.fil");
                    _ruleTextures[number] = mask;
                }

                if (mask == null)
                {
                    material.SetShaderParameter("kind", 0);
                }
                else
                {
                    material.SetShaderParameter("rule_tex", mask);
                    material.SetShaderParameter("flip_h", (rule & 0x10000) != 0);
                    material.SetShaderParameter("flip_v", (rule & 0x20000) != 0);
                }

                break;
            case OgFx.Turn:
                material.SetShaderParameter("axis", Int(a, 1));
                break;
            case OgFx.Wave:
                int shift = 9 - Int(a, 1);
                material.SetShaderParameter("amp", shift >= 0 ? 1f / (1 << Math.Min(shift, 30)) : 0f);
                material.SetShaderParameter("freq", (float)Math.Pow(2, Math.Clamp(Int(a, 2), 0, 16)));
                break;
        }

        HideOriginalCover();
        ColorRect rect = OriginalEffectRect();
        rect.Visible = true;
        float from = goingOut ? 1f : 0f, to = goingOut ? 0f : 1f;
        material.SetShaderParameter("v", from);
        _ogFxFinish = finish;
        Tween tween = rect.CreateTween();
        if ((raw & 0x10000) != 0)
        {
            tween.SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
        }

        tween.TweenProperty(material, "shader_parameter/v", to, time / 100.0);
        tween.TweenCallback(Callable.From(FinishOriginalEffect));
        _ogFxTween = tween;
        if (wait)
        {
            _waitTweens.Add(tween);
            _waitingEffects = true;
            return BuiltinResult.Wait;
        }

        return BuiltinResult.Continue;
    }

    private static Vector2 ScrollDirection(int direction) =>
        direction >= 0 && direction < OgScrollDirections.Length ? OgScrollDirections[direction] : Vector2.Zero;

    private void FinishOriginalEffect()
    {
        if (_ogFxTween != null && _ogFxTween.IsValid())
        {
            _ogFxTween.Kill();
        }

        _ogFxTween = null;
        if (_ogFxRect != null && IsInstanceValid(_ogFxRect))
        {
            _ogFxRect.Visible = false;
        }

        _ogFxMaterial?.SetShaderParameter("old_tex", default(Variant));
        Action? finish = _ogFxFinish;
        _ogFxFinish = null;
        finish?.Invoke();
    }

    private void CancelOriginalEffect()
    {
        _ogFxFinish = null;
        if (_ogFxTween != null && _ogFxTween.IsValid())
        {
            _ogFxTween.Kill();
        }

        _ogFxTween = null;
        if (_ogFxRect != null && IsInstanceValid(_ogFxRect))
        {
            _ogFxRect.Visible = false;
        }
    }

    private void HideOriginalCover()
    {
        if (_originalCover != null && IsInstanceValid(_originalCover))
        {
            EffectTween(_originalCover, "color:a", 0);
            _originalCover.Visible = false;
        }
    }

    private void SetOriginalCover(Color? colour)
    {
        if (colour is not Color shown)
        {
            HideOriginalCover();
            if (_originalCover != null && IsInstanceValid(_originalCover))
            {
                _originalCover.Color = _originalCover.Color with { A = 0 };
            }

            return;
        }

        if (_originalCover == null || !IsInstanceValid(_originalCover))
        {
            _originalCover = new ColorRect { Size = Screen, ZIndex = -1, MouseFilter = MouseFilterEnum.Ignore };
            _stage.AddChild(_originalCover);
        }

        EffectTween(_originalCover, "color:a", 0);
        _originalCover.Color = shown with { A = 1 };
        _originalCover.Visible = true;
    }

    private ShaderMaterial OriginalEffectMaterial()
    {
        _ogFxShader ??= new Shader { Code = OgFxShaderCode };
        return _ogFxMaterial ??= new ShaderMaterial { Shader = _ogFxShader };
    }

    private ColorRect OriginalEffectRect()
    {
        if (_ogFxRect == null || !IsInstanceValid(_ogFxRect))
        {
            _ogFxRect = new ColorRect
            {
                Size = Screen,
                ZIndex = -1,
                MouseFilter = MouseFilterEnum.Ignore,
                Material = OriginalEffectMaterial(),
                Visible = false,
            };
            _stage.AddChild(_ogFxRect);
        }

        _stage.MoveChild(_ogFxRect, -1);
        return _ogFxRect;
    }
}
