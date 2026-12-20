using System;
using Godot;
using MajikoiRPlus.Game;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private bool _hdReady;
    private UpscalePreparation? _hdPreparation;

    private bool PrepareHdTextures()
    {
        if (_hdReady || !UpscalePreparation.Needed(_gameDirectory, _system.Language))
        {
            return false;
        }

        UpscalePreparation preparation = UpscalePreparation.Start(_gameDirectory, _system.Language);
        _hdPreparation = preparation;

        var screen = new Control { Size = Screen, MouseFilter = MouseFilterEnum.Stop, ZIndex = 4000 };
        _stage.AddChild(screen);
        var smoke = new ColorRect { Size = Screen, MouseFilter = MouseFilterEnum.Ignore };
        var material = new ShaderMaterial { Shader = new Shader { Code = SmokeShader } };
        material.SetShaderParameter("aspect", Screen.X / Screen.Y);
        smoke.Material = material;
        screen.AddChild(smoke);

        float width = Screen.X * 0.5f;
        var track = new ColorRect
        {
            Position = new Vector2((Screen.X - width) / 2, Screen.Y * 0.62f),
            Size = new Vector2(width, 2),
            Color = new Color(1, 1, 1, 0.15f),
            MouseFilter = MouseFilterEnum.Ignore,
        };
        screen.AddChild(track);
        var bar = new ColorRect { Size = new Vector2(0, 2), Color = new Color(1, 1, 1, 0.9f), MouseFilter = MouseFilterEnum.Ignore };
        track.AddChild(bar);
        var status = new Label
        {
            Text = "0%",
            HorizontalAlignment = HorizontalAlignment.Center,
            Position = new Vector2(0, Screen.Y * 0.62f + 12),
            Size = new Vector2(Screen.X, 24),
            MouseFilter = MouseFilterEnum.Ignore,
            Modulate = new Color(1, 1, 1, 0.75f),
        };
        status.AddThemeFontOverride("font", LatinUiFont);
        status.AddThemeFontSizeOverride("font_size", 14);
        screen.AddChild(status);

        var timer = new Timer { WaitTime = 0.25, Autostart = true };
        screen.AddChild(timer);

        void Finish()
        {
            if (_hdReady)
            {
                return;
            }

            _hdReady = true;
            timer.Stop();
            screen.QueueFree();
            StartGame();
        }

        timer.Timeout += () =>
        {
            int total = preparation.Total;
            double share = total > 0 ? Math.Min(1.0, (double)preparation.Done / total) : 0;
            bar.Size = new Vector2(width * (float)share, 2);
            status.Text = $"{(int)(share * 100)}%";
            if (preparation.Finished)
            {
                Finish();
            }
        };
        return true;
    }

    private const string SmokeShader = @"shader_type canvas_item;
uniform float aspect = 1.333;
float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }
float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), u.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}
float fbm(vec2 p) {
    float value = 0.0;
    float amount = 0.5;
    for (int i = 0; i < 5; i++) {
        value += amount * noise(p);
        p *= 2.03;
        amount *= 0.5;
    }
    return value;
}
void fragment() {
    vec2 uv = UV * vec2(aspect, 1.0) * 2.6;
    float t = TIME * 0.07;
    vec2 warp = vec2(fbm(uv + vec2(0.0, t)), fbm(uv + vec2(5.2, 1.3) - t));
    float smoke = fbm(uv + 2.2 * warp + vec2(t * 1.6, -t * 0.8));
    smoke = smoothstep(0.35, 0.95, smoke);
    float vignette = smoothstep(1.05, 0.25, length(UV - 0.5) * 1.35);
    vec3 color = mix(vec3(0.015, 0.02, 0.035), vec3(0.5, 0.53, 0.6), smoke * 0.75) * vignette;
    COLOR = vec4(color, 1.0);
}";
}
