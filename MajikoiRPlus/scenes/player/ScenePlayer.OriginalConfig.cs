using System;
using System.Collections.Generic;
using Godot;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private const int MinorCharactersColor = 9;

    private object[]? CharacterRow(string name)
    {
        if (_game?.Characters == null || name.Length == 0)
        {
            return null;
        }

        foreach (object[] row in _game.Characters.Rows)
        {
            if (row.Length > 2 && row[0] is string rowName && string.Equals(rowName, name, StringComparison.OrdinalIgnoreCase))
            {
                return row;
            }
        }

        return null;
    }

    private int FontColorDefault(int colorRow, int component)
    {
        var table = _game?.FontColors;
        if (table == null || colorRow < 0 || colorRow >= table.Rows.Count || component > 2 ||
            table.Rows[colorRow][component + 1] is not int value)
        {
            return 100;
        }

        return (int)Math.Round(Math.Clamp(value, 0, 16) * 100 / 16.0);
    }

    private Color OriginalFontColor(int colorRow)
    {
        float Part(int c) => Math.Clamp(OgConfig(200 + colorRow * 4 + c, FontColorDefault(colorRow, c)), 0, 100) / 100f;
        return new Color(Part(0), Part(1), Part(2));
    }

    private int _ogColorChar = -1;

    // Fork: en Clásico el color sale de quién habla (og_345 arg 0, fila de Char.dat), como en Steam: Miyako
    // va en morado aunque el nombre aún sea "Attacker". En Moderno, por el nombre que se muestra.
    private Color? OriginalMessageColor(string name) =>
        OgClassic && OriginalCharColor(_ogColorChar) is Color colour ? colour : OriginalSpeakerColor(name);

    private Color? OriginalCharColor(int speaker) =>
        speaker >= 0 && speaker != SystemInt(497, 476) && _game?.Characters is { } chars && speaker < chars.Rows.Count &&
        chars.Rows[speaker].Length > 1 && chars.Rows[speaker][1] is int index && index >= 0
            ? OriginalFontColor(index)
            : null;

    private Color? OriginalSpeakerColor(string name)
    {
        if (name.Length == 0)
        {
            return null;
        }

        int colorRow = CharacterRow(name) is { } row && row[1] is int index && index >= 0 ? index : MinorCharactersColor;
        return OriginalFontColor(colorRow);
    }

    private bool OriginalVoiceAllowed(string voice)
    {
        int start = voice.Length == 9 && char.IsAsciiLetter(voice[0]) ? 1 : 0;
        if (voice.Length < 4 || !int.TryParse(voice.AsSpan(start, 4), out int character) ||
            _game?.Characters == null || character < 0 || character >= _game.Characters.Rows.Count ||
            _game.Characters.Rows[character][2] is not int group || group < 0)
        {
            return true;
        }

        return OgConfig(244 + group, 1) != 0;
    }

    private static readonly string[] OriginalFontChoices =
    {
        "",
        "MS Gothic", "MS Mincho", "Meiryo", "Yu Gothic", "Arial", "Segoe UI", "Times New Roman",
    };

    private readonly Dictionary<string, Font> _ogFontCache = new();

    private int OriginalFontIndex => Math.Clamp(OgConfig(135, 0), 0, OriginalFontChoices.Length - 1);

    private string OriginalFontName(int index) => index == 0
        ? (_game?.SystemTable?.Rows.Count > 0 && _game.SystemTable.Rows[0][13] is string own && own.Length > 0 ? own : "MotoyaLMaruM")
        : OriginalFontChoices[index];

    private Font OriginalTextFont
    {
        get
        {
            int index = OriginalFontIndex;
            int bold = OgConfig(141, 141) - 141;
            string key = $"{index}:{bold}";
            if (_ogFontCache.TryGetValue(key, out Font? cached))
            {
                return cached;
            }

            Font baseFont = index == 0
                ? (Font?)_originalFont ?? _font
                : MajikoiRPlus.Game.FontFallback.Cjk(new SystemFont { FontNames = new[] { OriginalFontChoices[index], "Arial" } });
            Font result = bold == 0 ? baseFont : new FontVariation { BaseFont = baseFont, VariationEmbolden = bold == 1 ? 0.45f : 0.9f };
            _ogFontCache[key] = result;
            return result;
        }
    }

    private int OriginalBorderSize => OgConfig(144, 146) switch { 144 => 0, 145 => 3, _ => 5 };

    private int OriginalShadowOffset => OgConfig(147, 148) switch { 147 => 0, 149 => 2, _ => 1 };

    private static Shader? _gradationShader;

    private ShaderMaterial? OriginalGradation(int lineHeight)
    {
        (float top, float bottom) = OgConfig(137, 139) switch
        {
            137 => (0f, 0f),
            138 => (0f, 0.35f),
            140 => (0.35f, 0f),
            _ => (0.2f, 0.15f),
        };
        return GradationMaterial(lineHeight, top, bottom);
    }

    // Fork: material de degradado reutilizable (también lo usa el texto de la serie A).
    private static ShaderMaterial? GradationMaterial(int lineHeight, float top, float bottom)
    {
        if (top == 0 && bottom == 0)
        {
            return null;
        }

        _gradationShader ??= new Shader
        {
            Code = """
                shader_type canvas_item;
                uniform float line_height = 36.0;
                uniform float top_light = 0.2;
                uniform float bottom_shade = 0.15;
                varying float line_y;
                void vertex() { line_y = VERTEX.y; }
                void fragment() {
                    vec4 c = texture(TEXTURE, UV) * COLOR;
                    float f = clamp(mod(line_y, line_height) / line_height, 0.0, 1.0);
                    c.rgb = mix(c.rgb, vec3(1.0), top_light * (1.0 - f));
                    c.rgb *= 1.0 - bottom_shade * f;
                    COLOR = c;
                }
                """,
        };
        var material = new ShaderMaterial { Shader = _gradationShader };
        material.SetShaderParameter("line_height", (float)Math.Max(1, lineHeight));
        material.SetShaderParameter("top_light", top);
        material.SetShaderParameter("bottom_shade", bottom);
        return material;
    }

    private void RefreshOriginalTextLook()
    {
        if (!_originalGame)
        {
            return;
        }

        ApplyTextSize();
        if (_ogSample != null && IsInstanceValid(_ogSample))
        {
            StyleOriginalSample(_ogSample);
        }
    }

    private void OriginalConfigButton(int row, Action? onClosed)
    {
        if (row == 135 || row == 136)
        {
            int count = OriginalFontChoices.Length;
            int next = (OriginalFontIndex + (row == 135 ? -1 : 1) + count) % count;
            _system.Config[135] = next;
            MarkSystemDirty();
            RefreshOriginalTextLook();
        }
        else if (row >= 200 && row <= 243 && (row - 200) % 4 == 3)
        {
            int first = row - 3;
            for (int c = 0; c < 3; c++)
            {
                _system.Config.Remove(first + c);
            }

            MarkSystemDirty();
            RefreshOriginalTextLook();
        }
        else
        {
            return;
        }

        Callable.From(() => OpenOriginalConfig(onClosed)).CallDeferred();
    }

    private readonly Dictionary<int, Label> _ogColorNames = new();

    private void AddOriginalColorNames(Control sheet, float pageTop)
    {
        _ogColorNames.Clear();
        var table = _game?.FontColors;
        if (table == null)
        {
            return;
        }

        for (int k = 0; k < table.Rows.Count && 200 + k * 4 <= 243; k++)
        {
            object[] slider = ButtonRow(200 + k * 4);
            float y = pageTop + (int)slider[1];
            string name = table.Rows[k][0] as string ?? "";
            int size = 13;
            while (size > 9 && OgButtonFont.GetStringSize(name, HorizontalAlignment.Left, -1, size).X > 112)
            {
                size--;
            }

            var label = new Label
            {
                Text = name,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Position = new Vector2(30, y - 10),
                Size = new Vector2(120, 18),
                MouseFilter = MouseFilterEnum.Ignore,
            };
            label.AddThemeFontOverride("font", OgButtonFont);
            label.AddThemeFontSizeOverride("font_size", size);
            label.AddThemeColorOverride("font_color", OriginalFontColor(k));
            label.AddThemeColorOverride("font_outline_color", new Color(0.02f, 0.12f, 0.12f));
            label.AddThemeConstantOverride("outline_size", 3);
            sheet.AddChild(label);
            _ogColorNames[k] = label;
        }
    }

    private void UpdateOriginalColorName(int colorRow)
    {
        if (_ogColorNames.TryGetValue(colorRow, out Label? label) && IsInstanceValid(label))
        {
            label.AddThemeColorOverride("font_color", OriginalFontColor(colorRow));
        }
    }

    private void AddOriginalFontName(Control sheet, float pageTop)
    {
        const int x = 470, y = 480;

        var label = new Label
        {
            Text = OriginalFontName(OriginalFontIndex),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Position = new Vector2(x - 125, pageTop + y - 10),
            Size = new Vector2(250, 18),
            ClipText = true,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        label.AddThemeFontOverride("font", OriginalTextFont);
        label.AddThemeFontSizeOverride("font_size", 14);
        label.AddThemeColorOverride("font_color", Colors.White);
        sheet.AddChild(label);
    }

    private Label? _ogSample;
    private Tween? _ogSampleTween;

    private void AddOriginalSample(Control sheet, int row, Vector2 at)
    {
        string text = _game?.SystemTable?.Rows.Count > 0 && _game.SystemTable.Rows[0][27] is string sample && sample.Length > 0
            ? sample
            : "This is a sample message.";

        var area = new Control
        {
            Position = new Vector2(32, at.Y - 16),
            Size = new Vector2(706, 33),
            MouseFilter = MouseFilterEnum.Stop,
            ClipContents = true,
            TooltipText = (string)ButtonRow(row)[6],
        };
        sheet.AddChild(area);
        TextureRect cursor = UiPicture(sheet, (int)ButtonRow(row)[5], at);
        cursor.Visible = false;
        area.MouseEntered += () => cursor.Visible = true;
        area.MouseExited += () => cursor.Visible = false;

        var label = new Label
        {
            Text = text,
            Position = new Vector2(14, 0),
            Size = new Vector2(680, 33),
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        area.AddChild(label);
        _ogSample = label;
        StyleOriginalSample(label);

        area.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
            {
                area.AcceptEvent();
                _system.Config[row] = OgConfig(row, 1) != 0 ? 0 : 1;
                MarkSystemDirty();
                StyleOriginalSample(label);
            }
        };
    }

    private void StyleOriginalSample(Label label)
    {
        StyleOriginalText(label, OriginalTextFont);
        label.Material = OriginalGradation(Math.Max(1, (int)label.Size.Y));
        label.AddThemeColorOverride("font_color", OriginalFontColor(10));
        label.Visible = OgConfig(129, 1) != 0;

        _ogSampleTween?.Kill();
        label.VisibleRatio = 1;
        if (!label.Visible)
        {
            return;
        }

        var texts = new List<string>();
        if (_game?.SystemTable?.Rows.Count > 0)
        {
            object[] system = _game.SystemTable.Rows[0];
            for (int column = 27; column <= 31 && column < system.Length; column++)
            {
                if (system[column] is string { Length: > 0 } sample)
                {
                    texts.Add(sample);
                }
            }
        }

        if (texts.Count == 0)
        {
            texts.Add(label.Text);
        }

        bool instant = TypeSpeed >= double.MaxValue / 2;
        _ogSampleTween = label.CreateTween().SetLoops();
        foreach (string text in texts)
        {
            string shown = text;
            _ogSampleTween.TweenCallback(Callable.From(() =>
            {
                label.Text = shown;
                label.VisibleRatio = instant ? 1 : 0;
            }));
            if (!instant)
            {
                _ogSampleTween.TweenProperty(label, "visible_ratio", 1.0, shown.Length / Math.Max(1, TypeSpeed));
            }

            _ogSampleTween.TweenInterval(AutoWaitSeconds(shown.Length));
        }
    }
}
