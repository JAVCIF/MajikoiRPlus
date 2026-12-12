using System;
using System.Collections.Generic;
using Godot;

namespace MajiRemake.Player;

// The original's MESSAGE and SOUND config settings that change how text looks and which
// voices play: font (arrows, rows 135 / 136), gradation (137-140), bold (141-143), border
// (144-146), shadow (147-149), the sample message (129), the text colours (200-243, one
// group of four rows per fontcolor.dat row: R, G, B, Default) and the voice switches
// (244-272, one per char.dat voice group).
public partial class ScenePlayer
{
    // --- Colours -------------------------------------------------------------------------------
    //
    // char.dat: name, fontcolor.dat row, voice group. A speaker missing from char.dat takes
    // the "Minor Characters" colour (row 9). Colour values are 0-16 (x 16 = 0-255); the
    // config sliders keep them as 0-100 %.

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

    /// <summary>The colour of a speaker's text in the original; null for narration.</summary>
    private Color? OriginalSpeakerColor(string name)
    {
        if (name.Length == 0)
        {
            return null;
        }

        int colorRow = CharacterRow(name) is { } row && row[1] is int index && index >= 0 ? index : MinorCharactersColor;
        return OriginalFontColor(colorRow);
    }

    // --- Voices --------------------------------------------------------------------------------

    /// <summary>
    /// A voice file name starts with the char.dat row (0001 = Momoyo); its voice group
    /// (column 2) is switch 244 + group on the SOUND page. Yamato (-1) has no switch.
    /// </summary>
    private bool OriginalVoiceAllowed(string voice)
    {
        if (voice.Length < 4 || !int.TryParse(voice.AsSpan(0, 4), out int character) ||
            _game?.Characters == null || character < 0 || character >= _game.Characters.Rows.Count ||
            _game.Characters.Rows[character][2] is not int group || group < 0)
        {
            return true;
        }

        return OgConfig(244 + group, 1) != 0;
    }

    // --- Font and its options ------------------------------------------------------------------

    private static readonly string[] OriginalFontChoices =
    {
        "", // the game's own (System.dat F13, from its font folder)
        "MS Gothic", "MS Mincho", "Meiryo", "Yu Gothic", "Arial", "Segoe UI", "Times New Roman",
    };

    private readonly Dictionary<string, Font> _ogFontCache = new();

    private int OriginalFontIndex => Math.Clamp(OgConfig(135, 0), 0, OriginalFontChoices.Length - 1);

    private string OriginalFontName(int index) => index == 0
        ? (_game?.SystemTable?.Rows.Count > 0 && _game.SystemTable.Rows[0][13] is string own && own.Length > 0 ? own : "MotoyaLMaruM")
        : OriginalFontChoices[index];

    /// <summary>The story text's font: the chosen one, made bolder when Bold asks.</summary>
    private Font OriginalTextFont
    {
        get
        {
            int index = OriginalFontIndex;
            int bold = OgConfig(141, 141) - 141; // 0 none, 1 slightly, 2 heavily
            string key = $"{index}:{bold}";
            if (_ogFontCache.TryGetValue(key, out Font? cached))
            {
                return cached;
            }

            Font baseFont = index == 0
                ? (Font?)_originalFont ?? _font
                : new SystemFont { FontNames = new[] { OriginalFontChoices[index], "Arial" } };
            Font result = bold == 0 ? baseFont : new FontVariation { BaseFont = baseFont, VariationEmbolden = bold == 1 ? 0.45f : 0.9f };
            _ogFontCache[key] = result;
            return result;
        }
    }

    /// <summary>Border: none / weak / strong (rows 144-146).</summary>
    private int OriginalBorderSize => OgConfig(144, 146) switch { 144 => 0, 145 => 3, _ => 5 };

    /// <summary>Shadow: none / light / heavy (rows 147-149).</summary>
    private int OriginalShadowOffset => OgConfig(147, 148) switch { 147 => 0, 149 => 2, _ => 1 };

    private static Shader? _gradationShader;

    /// <summary>
    /// Gradation (rows 137-140: none / dark / standard / bright): each line is lit towards
    /// its top and shaded towards its bottom, line by line (line height in the label).
    /// </summary>
    private ShaderMaterial? OriginalGradation(int lineHeight)
    {
        (float top, float bottom) = OgConfig(137, 139) switch
        {
            137 => (0f, 0f),
            138 => (0f, 0.35f),
            140 => (0.35f, 0f),
            _ => (0.2f, 0.15f),
        };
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

    /// <summary>After a text setting changes: the message, the name and the sample follow it.</summary>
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

    // --- Config page pieces ----------------------------------------------------------------------

    /// <summary>One-picture config buttons: font arrows, and the colour rows' Default.</summary>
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

    /// <summary>
    /// The text colour rows' name boxes (x 30-149, 18 high, centred on the row): each
    /// fontcolor.dat name in its own colour, following its sliders as they move.
    /// </summary>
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
                // The box: x 30-149, y row-9 to row+8; label centring counts the descender,
                // so it sits 1 px higher to look centred.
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

    /// <summary>A colour slider moved: its row's name takes the new colour at once.</summary>
    private void UpdateOriginalColorName(int colorRow)
    {
        if (_ogColorNames.TryGetValue(colorRow, out Label? label) && IsInstanceValid(label))
        {
            label.AddThemeColorOverride("font_color", OriginalFontColor(colorRow));
        }
    }

    /// <summary>The chosen font's name in the Font box (configstring.dat row 1: 470, 480).</summary>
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

    // --- Sample message (row 129) --------------------------------------------------------------

    private Label? _ogSample;
    private Tween? _ogSampleTween;

    /// <summary>
    /// The sample box under the text options: System.dat F27 typed out at the message speed
    /// in the current look, over and over. Clicking it turns it on or off (row 129).
    /// </summary>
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
        if (!label.Visible || TypeSpeed >= double.MaxValue / 2)
        {
            return;
        }

        double seconds = label.Text.Length / Math.Max(1, TypeSpeed);
        _ogSampleTween = label.CreateTween().SetLoops();
        _ogSampleTween.TweenProperty(label, "visible_ratio", 1.0, seconds).From(0.0);
        _ogSampleTween.TweenInterval(1.5);
    }
}
