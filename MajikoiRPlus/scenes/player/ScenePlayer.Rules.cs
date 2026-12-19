using System.Collections.Generic;
using Godot;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private const string RuleShaderCode = @"
shader_type canvas_item;
uniform sampler2D rule : filter_linear;
uniform float progress = 0.0;
uniform bool flip_h = false;
uniform bool flip_v = false;
uniform bool invert = false;

void fragment() {
    vec2 uv = vec2(flip_h ? 1.0 - UV.x : UV.x, flip_v ? 1.0 - UV.y : UV.y);
    float m = texture(rule, uv).r * 255.0;
    if (invert) {
        m = 255.0 - m;
    }
    float shown = clamp((m + progress * 512.0 - 256.0) / 256.0, 0.0, 1.0);
    COLOR = texture(TEXTURE, UV);
    COLOR.a *= 1.0 - shown;
}
";

    private static Shader? _ruleShader;
    private readonly Dictionary<int, ImageTexture?> _ruleTextures = new();

    private ShaderMaterial? RuleMaterial(int rule)
    {
        int number = rule & 0xFFFF;
        if (!_ruleTextures.TryGetValue(number, out ImageTexture? texture))
        {
            texture = LoadRule($"rule{number + 1:00}.fil");
            _ruleTextures[number] = texture;
        }

        if (texture == null)
        {
            return null;
        }

        _ruleShader ??= new Shader { Code = RuleShaderCode };
        var material = new ShaderMaterial { Shader = _ruleShader };
        material.SetShaderParameter("rule", texture);
        material.SetShaderParameter("progress", 0f);
        material.SetShaderParameter("flip_h", (rule & 0x10000) != 0);
        material.SetShaderParameter("flip_v", (rule & 0x20000) != 0);
        material.SetShaderParameter("invert", (rule & 0x40000) != 0);
        return material;
    }

    private ImageTexture? LoadRule(string name)
    {
        byte[]? data = _game?.Read(name);
        if (data == null || data.Length < 8)
        {
            return null;
        }

        int width = System.BitConverter.ToInt32(data, 0), height = System.BitConverter.ToInt32(data, 4);
        if (width <= 0 || height <= 0 || data.Length < 8 + width * height)
        {
            return null;
        }

        Image image = Image.CreateFromData(width, height, false, Image.Format.L8, data[8..(8 + width * height)]);
        return ImageTexture.CreateFromImage(image);
    }
}
