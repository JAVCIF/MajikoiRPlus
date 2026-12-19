using Godot;
using Nexas.Runtime;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private const string OgWaveShaderCode = @"
shader_type canvas_item;
uniform sampler2D screen_tex : hint_screen_texture, filter_linear;
uniform float amp_y = 0.0;
uniform float freq_y = 0.0;
uniform float phase_y = 0.0;
uniform float speed_y = 0.0;
uniform float amp_x = 0.0;
uniform float freq_x = 0.0;
uniform float phase_x = 0.0;
uniform float speed_x = 0.0;
const vec2 size = vec2(800.0, 600.0);

void fragment() {
    vec2 k = vec2(dFdx(SCREEN_UV.x) / max(dFdx(UV.x), 1e-6), dFdy(SCREEN_UV.y) / max(dFdy(UV.y), 1e-6));
    vec2 px = UV * size;
    float dy = amp_y * sin(TAU * (phase_y + 8.0 * freq_y * px.x) / 65536.0);
    float dx = amp_x * sin(TAU * (phase_x + 8.0 * freq_x * px.y) / 65536.0);
    vec2 g = clamp((px - vec2(dx, dy)) / size, vec2(0.0), vec2(0.9999));
    COLOR = texture(screen_tex, SCREEN_UV + (g - UV) * k);
}";

    private ColorRect? _ogWaveRect;
    private ShaderMaterial? _ogWaveMaterial;

    private ColorRect OriginalWaveRect()
    {
        if (_ogWaveRect == null || !IsInstanceValid(_ogWaveRect))
        {
            _ogWaveMaterial = new ShaderMaterial { Shader = new Shader { Code = OgWaveShaderCode } };
            foreach (string name in new[] { "amp", "freq", "phase", "speed" })
            {
                _ogWaveMaterial.SetShaderParameter(name + "_x", 0f);
                _ogWaveMaterial.SetShaderParameter(name + "_y", 0f);
            }

            _ogWaveRect = new ColorRect
            {
                Size = Screen,
                MouseFilter = MouseFilterEnum.Ignore,
                Material = _ogWaveMaterial,
                Visible = false,
            };
            _stage.AddChild(_ogWaveRect);
        }

        _stage.MoveChild(_ogWaveRect, -1);
        return _ogWaveRect;
    }

    private BuiltinResult OriginalWave(bool columns, int time, int amp, int freq, int speed, bool wait)
    {
        string axis = columns ? "y" : "x";
        ColorRect rect = OriginalWaveRect();
        _ogWaveMaterial!.SetShaderParameter("freq_" + axis, (float)freq);
        rect.Visible = true;
        Animate(rect, "material:shader_parameter/speed_" + axis, (float)speed, time, 0);
        return Animate(rect, "material:shader_parameter/amp_" + axis, (float)amp, time, wait ? 1 : 0);
    }

    private void UpdateOriginalWave(double delta)
    {
        if (_ogWaveRect == null || !IsInstanceValid(_ogWaveRect) || !_ogWaveRect.Visible || _ogWaveMaterial == null)
        {
            return;
        }

        bool active = false;
        foreach (string axis in new[] { "x", "y" })
        {
            float amp = (float)_ogWaveMaterial.GetShaderParameter("amp_" + axis);
            float speed = (float)_ogWaveMaterial.GetShaderParameter("speed_" + axis);
            float phase = (float)_ogWaveMaterial.GetShaderParameter("phase_" + axis);
            _ogWaveMaterial.SetShaderParameter("phase_" + axis, (phase + speed * 64f * 60f * (float)delta) % 65536f);
            active |= amp > 0.01f || speed > 0.01f;
        }

        if (!active && !HasRunningWaveTween())
        {
            _ogWaveRect.Visible = false;
        }
    }

    private bool HasRunningWaveTween()
    {
        foreach (var ((id, _), tween) in _effectTweens)
        {
            if (_ogWaveRect != null && id == _ogWaveRect.GetInstanceId() && tween.IsValid() && tween.IsRunning())
            {
                return true;
            }
        }

        return false;
    }
}
