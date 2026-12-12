using System;
using System.Collections.Generic;
using Godot;

namespace MajiRemake.Player;

// The original Majikoi!'s own interface, built from its own data rather than Majikoi S's
// layout: System.dat fields, button.dat rows and Interface.spm animations as Majikoi.exe
// reads them (CMessageWindow, CNameWindow, CConfigMenu, CTabBar, CTitleBar, CScrollBar).
//
// System.dat fields live in one array at 0x64AC88 in Majikoi.exe, so a global there is
// field (address - 0x64AC88) / 4.
public partial class ScenePlayer
{
    // --- Message window ------------------------------------------------------------------------
    //
    // CMessageWindow: picture = animation F114 (0) at F117/F118 (19, 428). Text starts at the
    // window + F119/F120 (145, 30) and is F121 (620) wide (sub_43A500, CMessageLine). The name
    // has no window (F138 = -1); it is written at F140/F141 (140, 410). Text uses the game's
    // own font, System.dat F13 (MotoyaLMaruM), shipped in the game's font folder.

    // Measured on the original at 800x600: 22 px text, lines 36 apart, the first baseline
    // at y 489 (three lines to a window), each line ruled 9 px under its baseline by the
    // MessageLine picture (animation F116: 2, 586 x 2) from the text's left edge.
    private int OriginalTextSize => (int)Math.Round(22 * TextScale);
    private int OriginalLineHeight => (int)Math.Round(36 * TextScale);
    private int OriginalFirstBaseline => 61 + (int)Math.Round(22 * (TextScale - 1)); // below the window's top
    private const int OriginalRuleBelowBaseline = 9;

    private Font? _originalFont;

    private void ApplyOriginalLayout()
    {
        var window = new Vector2(SystemInt(117, 19), SystemInt(118, 428));
        _window.Position = window;

        _originalFont ??= LoadOriginalFont();
        Font font = OriginalTextFont;

        float ascent = font.GetAscent(OriginalTextSize);
        _messageText.Position = window + new Vector2(SystemInt(119, 145), OriginalFirstBaseline - ascent);
        _messageText.Size = new Vector2(SystemInt(121, 620), 4 * OriginalLineHeight + 6);
        StyleOriginalText(_messageText, font);

        // The name: name window F140/F141 (140, 410) + text offset F146/F147 (25, 21); its
        // capitals start at y 434 on the original.
        _nameText.Position = new Vector2(SystemInt(140, 140) + SystemInt(146, 25), 434 - (ascent - OriginalTextSize * 0.7f));
        _nameText.Size = new Vector2(400, OriginalLineHeight);

        // Line rules under each line of text (config row 125 on / 126 off).
        for (int i = 0; i < 4; i++)
        {
            if (_ogRules.Count <= i)
            {
                var created = new Sprite2D { Centered = false, Visible = false, ZIndex = 1 };
                if (UiTexture(SystemInt(116, 2)) is { } line)
                {
                    created.Texture = line.Texture;
                }

                _stage.AddChild(created);
                _ogRules.Add(created);
            }

            _ogRules[i].Position = window + new Vector2(SystemInt(119, 145), OriginalFirstBaseline + OriginalRuleBelowBaseline + i * OriginalLineHeight);
        }
        _nameText.HorizontalAlignment = HorizontalAlignment.Left;
        StyleOriginalText(_nameText, font);

        // The click icon (animation 5) sits in the window's lower right corner.
        _clickIcon.Position = window + new Vector2(734, 140);

        // CFace: the speaker's face picture (stand.dat column 2, F_*.png) at the window +
        // F133/F134 (-24, -46), over the window's left end.
        if (_ogFace == null)
        {
            _ogFace = new Sprite2D { Centered = false, Position = window + new Vector2(SystemInt(133, -24), SystemInt(134, -46)), Visible = false, ZIndex = 1 };
            _stage.AddChild(_ogFace);
        }
    }

    private Sprite2D? _ogFace;
    private readonly Dictionary<int, ImageTexture?> _ogFaceTextures = new();

    /// <summary>
    /// What sub_43A500 does with a line's face (a stand.dat row): a character of the same
    /// person already standing switches to that expression, and the face picture is shown
    /// in the window. -1 = no face.
    /// </summary>
    private void ShowOriginalFace(int face)
    {
        if (_ogFace == null)
        {
            return;
        }

        _ogFaceWanted = false;
        if (face < 0 || _game?.Stands == null || face >= _game.Stands.Rows.Count)
        {
            _ogFace.Visible = false;
            return;
        }

        object character = _game.Stands.Rows[face][0];
        foreach (var (slot, id) in new List<KeyValuePair<int, int>>(_standIds).ConvertAll(p => (p.Key, p.Value)))
        {
            if (id != face && id >= 0 && id < _game.Stands.Rows.Count && Equals(_game.Stands.Rows[id][0], character))
            {
                StandShow(slot, face, 0);
            }
        }

        if (!_ogFaceTextures.TryGetValue(face, out ImageTexture? texture))
        {
            Image? image = _game.LoadFace(face);
            texture = image != null ? ImageTexture.CreateFromImage(image) : null;
            _ogFaceTextures[face] = texture;
        }

        _ogFace.Texture = texture;
        _ogFaceWanted = texture != null;
        _ogFace.Visible = _ogFaceWanted;
    }

    private bool _ogFaceWanted;

    /// <summary>Keeps the face with the window: hidden whenever the text is.</summary>
    private void UpdateOriginalFace()
    {
        UpdateOriginalRules();
        if (_ogFace != null)
        {
            _ogFace.Visible = _ogFaceWanted && _messageText.Visible && _window.Visible;
        }
    }

    private readonly List<Sprite2D> _ogRules = new();
    private int _ogRuleCount;

    /// <summary>
    /// Per line: the text takes the speaker's fontcolor.dat colour (the name's), white for
    /// narration, edged in a dark shade of it; the line rules follow the number of lines.
    /// </summary>
    private void StyleOriginalMessage(Color? speaker)
    {
        // Narration takes the "Other" colour (fontcolor.dat row 10, white unless changed).
        Color colour = speaker ?? OriginalFontColor(10);
        Color edge = speaker == null ? new Color(0.08f, 0.12f, 0.12f) : colour.Darkened(0.78f);
        foreach (Label label in new[] { _messageText, _nameText })
        {
            label.AddThemeColorOverride("font_color", colour);
            label.AddThemeColorOverride("font_outline_color", edge);
            label.AddThemeColorOverride("font_shadow_color", edge with { A = 0.7f });
        }

        Font font = OriginalTextFont;
        Vector2 size = font.GetMultilineStringSize(_messageText.Text, HorizontalAlignment.Left, _messageText.Size.X, OriginalTextSize);
        _ogRuleCount = Math.Clamp((int)Math.Ceiling(size.Y / Math.Max(1, font.GetHeight(OriginalTextSize)) - 0.01), 1, _ogRules.Count);
        // Only the lines that fit in the window get a rule.
        float room = 600 - 8 - (_window.Position.Y + OriginalFirstBaseline);
        _ogRuleCount = Math.Min(_ogRuleCount, 1 + (int)(room / Math.Max(1, OriginalLineHeight)));
    }

    private void UpdateOriginalRules()
    {
        bool show = OgConfig(125, 125) == 125 && _messageText.Visible && _messageText.Text.Length > 0;
        for (int i = 0; i < _ogRules.Count; i++)
        {
            _ogRules[i].Visible = show && i < _ogRuleCount;
        }
    }

    /// <summary>
    /// Story text in the original's look, following its config: the chosen font (arrows,
    /// row 135), bold (141-143), border (144-146), shadow (147-149) and gradation (137-140).
    /// The font argument is kept for callers; the configured font is used.
    /// </summary>
    private void StyleOriginalText(Label label, Font font)
    {
        font = OriginalTextFont;
        label.AddThemeFontOverride("font", font);
        label.AddThemeFontSizeOverride("font_size", OriginalTextSize);
        label.AddThemeConstantOverride("line_spacing", Math.Max(0, OriginalLineHeight - (int)font.GetHeight(OriginalTextSize)));
        label.AddThemeColorOverride("font_color", Colors.White);
        label.AddThemeColorOverride("font_outline_color", new Color(0.08f, 0.12f, 0.12f));
        label.AddThemeConstantOverride("outline_size", OriginalBorderSize);
        int shadow = OriginalShadowOffset;
        label.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, shadow == 0 ? 0 : 0.5f));
        label.AddThemeConstantOverride("shadow_offset_x", shadow);
        label.AddThemeConstantOverride("shadow_offset_y", shadow);
        label.Material = OriginalGradation(OriginalLineHeight);
    }

    /// <summary>The game's font file (font/&lt;System.dat F13&gt;.ttf), or null.</summary>
    private Font? LoadOriginalFont()
    {
        string name = _game?.SystemTable?.Rows.Count > 0 && _game.SystemTable.Rows[0].Length > 13 &&
                      _game.SystemTable.Rows[0][13] is string s && s.Length > 0 ? s : "MotoyaLMaruM";
        foreach (string file in new[] { $"{_gameDirectory}/font/{name}.ttf", $"{_gameDirectory}/font/{name}.otf", $"{_gameDirectory}/{name}.ttf" })
        {
            if (!FileAccess.FileExists(file))
            {
                continue;
            }

            var font = new FontFile();
            if (font.LoadDynamicFont(file) == Error.Ok)
            {
                return font;
            }
        }

        // Installed with the game's font setup.
        return new SystemFont { FontNames = new[] { "MotoyaLMaru W3 mono", name, "MotoyaLMaru", "Meiryo UI", "Segoe UI" } };
    }

    // --- Config values -------------------------------------------------------------------------
    //
    // The shared code asks for Majikoi S rows (RowTextSpeed 167 ...). The original keeps
    // its settings under its own button.dat rows, so those calls are translated here.
    // Settings the original has no row for are kept apart (100000 + S row) so they never
    // collide with one of the original's rows.

    private static (int Row, Func<int, int> ToS, Func<int, int> FromS) OriginalConfigRow(int sRow)
    {
        static int Same(int v) => v;
        switch (sRow)
        {
            case 88: // screen mode: S 88 full / 89 fixed full / 90 window = 68 / 69 / 70
                return (68, v => v + 20, v => v - 20);
            case 118: // mouse cursor: S 118 A / 119 B / 122 system = 71 type 1 / 72 type 2 / 73 system
                return (71, v => v switch { 71 => 118, 72 => 119, _ => 122 }, v => v switch { 118 => 71, 119 => 72, _ => 73 });
            case 167: return (120, Same, Same); // message speed
            case 168: // skip: S 168 all / 169 read only = 121 / 122
                return (121, v => v + 47, v => v - 47);
            case 179: return (130, Same, Same); // auto mode speed
            case 183: return (133, Same, Same); // skip mode speed
            case 204: return (150, Same, Same); // window opacity
            case 211: return (152, Same, Same); // master
            case 212: return (153, Same, Same); // music
            case 213: return (154, Same, Same); // sound effects
            case 214: return (155, Same, Same); // voices
            case 217: return (156, Same, Same); // system sounds
        }

        // What right click, middle click, B, C, Ctrl and Shift do: S 237-260 = 176-199.
        if (sRow >= 237 && sRow <= 260)
        {
            return (sRow - 61, v => v + 61, v => v - 61);
        }

        // Confirmation rows: S 137 + 2k (ask) / 138 + 2k (don't), k = AskSave ... AskQuit.
        if (sRow >= 137 && sRow <= 159 && (sRow - 137) % 2 == 0)
        {
            int ask = OriginalAskRow((sRow - 137) / 2);
            if (ask >= 0)
            {
                int sAsk = sRow;
                return (ask, v => v == ask ? sAsk : sAsk + 1, v => v == sAsk ? ask : ask + 1);
            }
        }

        return (100000 + sRow, Same, Same);
    }

    /// <summary>The original's "display a confirmation window" row for an Ask kind, or -1.</summary>
    private static int OriginalAskRow(int kind) => kind switch
    {
        AskSave => 96,
        AskLoad => 98,
        AskQuickSave => 100,
        AskQuickLoad => 102,
        AskMove => 104,
        AskDelete => 106,
        AskPreviousChoice => 110,
        AskNextChoice => 112,
        AskTitle => 114,
        AskQuit => 116,
        _ => -1,
    };

    private int OgConfig(int row, int fallback) => _system.Config.TryGetValue(row, out int value) ? value : fallback;

    private void SetOgConfig(int row, int value)
    {
        _system.Config[row] = value;
        MarkSystemDirty();
        ApplyConfig();
        if (row >= 120 && row <= 151 || row >= 200 && row <= 243)
        {
            RefreshOriginalTextLook();
        }

        if (row >= 200 && row <= 243)
        {
            UpdateOriginalColorName((row - 200) / 4);
        }
    }

    // --- Config menu -----------------------------------------------------------------------------
    //
    // CConfigMenu: the four pages (animations F233-F236: 68 system, 69 message, 70 sound,
    // 71 key config) hang one under another and scroll as one sheet between the title bar
    // (top, 35 high) and the tab bar (bottom, 30 high); the scroll bar fills the right edge.
    // Title bar: animation F237 + 2 (74, CONFIG MENU) at the top left. Tab bar: animation
    // F202 (38) at the bottom left with button.dat rows 44-47 (jump to a page) and 48
    // (defaults). Every control is a button.dat row placed on its page:
    //   - a width (column 2) makes a slider: knob = column 3 (228);
    //   - check boxes: 221 on / 222 off;
    //   - two pictures (columns 3 / 4 = on / off) make a radio option; the options on one
    //     line of a page form a group.

    private static readonly (int First, int Last, int Page)[] OriginalConfigRows =
    {
        (68, 119, 0),
        (120, 151, 1), (200, 243, 1),
        (152, 160, 2), (244, 272, 2),
        (161, 199, 3),
    };

    private const float OriginalViewTop = 35;
    private const float OriginalViewHeight = 530;
    private float _ogConfigScroll;
    private readonly float[] _ogPageTop = new float[4];

    /// <summary>
    /// The key-config rows (161-175) as the shared key code numbers them (Majikoi S rows
    /// 222-236): keyboard A-C, pad A-C, panic, speed, screenshot, screen mode, save, load,
    /// config. -1 = no key there.
    /// </summary>
    private static int OriginalKeyRow(int row) => row switch
    {
        >= 161 and <= 163 => row + 61,
        >= 165 and <= 167 => row + 61,
        >= 169 and <= 175 => row + 61,
        _ => -1,
    };

    /// <summary>Which row of a radio group is chosen when the player never picked one.</summary>
    private static int OriginalRadioDefault(int firstRow) => firstRow switch
    {
        68 => 70,   // windowed
        121 => 122, // skip read text only
        137 => 139, // gradation: standard
        144 => 146, // border: strong
        147 => 148, // shadow: light
        192 => 195, // Ctrl: skip all text
        196 => 198, // Shift: skip read text
        _ => firstRow,
    };

    private void OpenOriginalConfig(Action? onClosed)
    {
        Control menu = OpenMenu(onClosed);

        var view = new Control
        {
            Position = new Vector2(0, OriginalViewTop),
            Size = new Vector2(770, OriginalViewHeight),
            ClipContents = true,
            MouseFilter = MouseFilterEnum.Pass,
        };
        menu.AddChild(view);
        var sheet = new Control { MouseFilter = MouseFilterEnum.Ignore };
        view.AddChild(sheet);

        // The four pages, one under another.
        float[] pageTop = _ogPageTop;
        float y = 0;
        for (int page = 0; page < 4; page++)
        {
            pageTop[page] = y;
            TextureRect picture = UiPicture(sheet, SystemInt(233 + page, 68 + page), new Vector2(0, y));
            y += picture.Texture?.GetHeight() ?? 600;
        }

        float sheetHeight = y;
        float maxScroll = Math.Max(0, sheetHeight - OriginalViewHeight);
        _ogConfigScroll = Mathf.Clamp(_ogConfigScroll, 0, maxScroll);

        var groups = new Dictionary<(int Page, int Y), List<int>>();
        foreach (var (first, last, page) in OriginalConfigRows)
        {
            var origin = new Vector2(0, pageTop[page]);
            for (int row = first; row <= last; row++)
            {
                object[] data = ButtonRow(row);
                int on = (int)data[3], off = (int)data[4], extra = (int)data[5];
                if (on < 0 && off < 0 && extra < 0)
                {
                    continue;
                }

                var at = origin + new Vector2((int)data[0], (int)data[1]);
                if (extra == 219 && OriginalKeyRow(row) is int keyRow and >= 0)
                {
                    AddKeySlot(sheet, keyRow, () => OpenOriginalConfig(onClosed), at, extra, (string)data[6]);
                    continue;
                }

                if ((int)data[2] > 0)
                {
                    OriginalSlider(sheet, row, at, (int)data[2]);
                }
                else if (on == 221)
                {
                    OriginalCheckBox(sheet, row, at, (string)data[6]);
                }
                else if (on >= 0 && off >= 0)
                {
                    var key = (page, (int)data[1]);
                    if (!groups.TryGetValue(key, out List<int>? group))
                    {
                        group = new List<int>();
                        groups[key] = group;
                    }

                    group.Add(row);
                }
                else if (on >= 0)
                {
                    // One-picture buttons: font arrows (135 / 136), colour defaults (203 + 4k).
                    int pressed = row;
                    UiButton(sheet, on, at, () => OriginalConfigButton(pressed, onClosed), (string)data[6]);
                }
                else if (extra == 220)
                {
                    AddOriginalSample(sheet, row, at);
                }
            }
        }

        foreach (List<int> group in groups.Values)
        {
            OriginalRadioGroup(sheet, group);
        }

        AddOriginalColorNames(sheet, pageTop[1]);
        AddOriginalFontName(sheet, pageTop[1]);

        // Not in the original: text size, on the MESSAGE page's empty row.
        AddTextSizeRowOriginal(sheet, pageTop[1], () => OpenOriginalConfig(onClosed));

        // Scroll bar on the right edge (animation 26 under, the bar 27-29 over it).
        var scrollBar = new Control { Position = new Vector2(770, OriginalViewTop), MouseFilter = MouseFilterEnum.Ignore };
        menu.AddChild(scrollBar);
        UiPicture(scrollBar, 26, Vector2.Zero);
        var thumb = new ColorRect
        {
            Color = new Color(0.62f, 0.86f, 0.8f, 0.9f),
            Size = new Vector2(20, Math.Max(20, OriginalViewHeight * OriginalViewHeight / sheetHeight)),
            MouseFilter = MouseFilterEnum.Ignore,
        };
        scrollBar.AddChild(thumb);

        void Scroll(float to)
        {
            _ogConfigScroll = Mathf.Clamp(to, 0, maxScroll);
            sheet.Position = new Vector2(0, -_ogConfigScroll);
            float travel = OriginalViewHeight - thumb.Size.Y;
            thumb.Position = new Vector2(5, maxScroll > 0 ? travel * _ogConfigScroll / maxScroll : 0);
        }

        Scroll(_ogConfigScroll);
        view.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true } wheel &&
                wheel.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown)
            {
                view.AcceptEvent();
                Scroll(_ogConfigScroll + (wheel.ButtonIndex == MouseButton.WheelUp ? -60 : 60));
            }
        };
        scrollBar.MouseFilter = MouseFilterEnum.Pass; // left clicks taken here; a right click closes the menu
        scrollBar.Size = new Vector2(30, OriginalViewHeight);
        scrollBar.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click)
            {
                scrollBar.AcceptEvent();
                Scroll(maxScroll * Mathf.Clamp(click.Position.Y / OriginalViewHeight, 0, 1));
            }
            else if (@event is InputEventMouseMotion { ButtonMask: MouseButtonMask.Left } drag)
            {
                scrollBar.AcceptEvent();
                Scroll(maxScroll * Mathf.Clamp(drag.Position.Y / OriginalViewHeight, 0, 1));
            }
        };

        // Title bar (top left) and tab bar (bottom left).
        UiPicture(menu, SystemInt(239, 74), Vector2.Zero);
        var tabs = new Control { Position = new Vector2(0, 600 - 35), MouseFilter = MouseFilterEnum.Ignore };
        menu.AddChild(tabs);
        UiPicture(tabs, SystemInt(202, 38), Vector2.Zero);
        for (int page = 0; page < 4; page++)
        {
            float top = pageTop[page];
            RowButton(tabs, 44 + page, Vector2.Zero, () => Scroll(top));
        }

        RowButton(tabs, 48, Vector2.Zero, () => Confirm(22, () =>
        {
            _system.Config.Clear();
            MarkSystemDirty();
            ApplyConfig();
            OpenOriginalConfig(onClosed);
        }, AskDefault));

        AddOriginalSystemBar(menu);
    }

    /// <summary>
    /// CSystemBar: animation F189 (34) at x F190 (505), resting below the bottom edge and
    /// rising when the mouse comes to the lower right; button.dat 27-29 (title, quit, back).
    /// </summary>
    private void AddOriginalSystemBar(Control menu, bool allowTitle = true)
    {
        var bar = new Control { Position = new Vector2(SystemInt(190, 505), 600), MouseFilter = MouseFilterEnum.Ignore, ZIndex = 10 };
        menu.AddChild(bar);
        UiPicture(bar, SystemInt(189, 34), Vector2.Zero);
        if (allowTitle)
        {
            RowButton(bar, 27, Vector2.Zero, () => Confirm(26, ReturnToTitle));
        }

        RowButton(bar, 28, Vector2.Zero, () => Confirm(27, QuitGame));
        RowButton(bar, 29, Vector2.Zero, CloseMenu);

        void Follow()
        {
            if (!IsInstanceValid(bar))
            {
                GetTree().ProcessFrame -= Follow;
                return;
            }

            Vector2 mouse = menu.GetLocalMousePosition();
            bool near = mouse.Y >= 600 - 30 && mouse.X >= bar.Position.X - 10;
            float target = near ? 570 : 600;
            bar.Position = new Vector2(bar.Position.X, Mathf.MoveToward(bar.Position.Y, target, 8));
        }

        GetTree().ProcessFrame += Follow;
    }

    private void OriginalRadioGroup(Control sheet, List<int> rows)
    {
        int first = rows[0];
        int chosen = OgConfig(first, OriginalRadioDefault(first));
        var pictures = new List<TextureRect>();
        foreach (int row in rows)
        {
            object[] data = ButtonRow(row);
            int option = row;
            Vector2 at = new Vector2((int)data[0], _ogPageTop[PageOf(row)] + (int)data[1]);
            TextureRect button = UiButton(sheet, option == chosen ? (int)data[3] : (int)data[4], at, () =>
            {
                SetOgConfig(first, option);
                for (int i = 0; i < rows.Count; i++)
                {
                    object[] other = ButtonRow(rows[i]);
                    var texture = UiTexture(rows[i] == option ? (int)other[3] : (int)other[4]);
                    if (texture != null)
                    {
                        pictures[i].Texture = texture.Value.Texture;
                    }
                }
            }, (string)data[6]);
            pictures.Add(button);
        }
    }

    /// <summary>The config page (0-3) a button.dat row is placed on.</summary>
    private static int PageOf(int row)
    {
        foreach (var (first, last, page) in OriginalConfigRows)
        {
            if (row >= first && row <= last)
            {
                return page;
            }
        }

        return 0;
    }

    private void OriginalCheckBox(Control sheet, int row, Vector2 at, string tooltip)
    {
        bool on = OgConfig(row, 1) != 0;
        TextureRect box = UiButton(sheet, on ? 221 : 222, at, () => { }, tooltip);
        box.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
            {
                bool now = OgConfig(row, 1) == 0;
                SetOgConfig(row, now ? 1 : 0);
                var texture = UiTexture(now ? 221 : 222);
                if (texture != null)
                {
                    box.Texture = texture.Value.Texture;
                }
            }
        };
    }

    /// <summary>
    /// A button.dat slider: a knob (228) on the line drawn in the page art from the row's x
    /// to x + width, at the row's y. Values are 0-100.
    /// </summary>
    private void OriginalSlider(Control sheet, int row, Vector2 at, int width)
    {
        int fallback = row switch
        {
            120 => 70,
            130 => 50,
            133 => 80,
            // Text colour sliders: the fontcolor.dat value (0-16) as a percentage.
            >= 200 and <= 243 => FontColorDefault((row - 200) / 4, (row - 200) % 4),
            _ => 100,
        };

        var track = new Control
        {
            Position = at - new Vector2(0, 9),
            Size = new Vector2(width, 18),
            MouseFilter = MouseFilterEnum.Pass,
            TooltipText = (string)ButtonRow(row)[6],
        };
        sheet.AddChild(track);
        TextureRect knob = UiPicture(track, 228, new Vector2(width * OgConfig(row, fallback) / 100f, 9));
        Vector2 knobOrigin = UiTexture(228)?.Origin ?? Vector2.Zero;

        void Set(float x)
        {
            int value = (int)Math.Round(Mathf.Clamp(x / width, 0, 1) * 100);
            knob.Position = new Vector2(width * value / 100f, 9) + knobOrigin;
            SetOgConfig(row, value);
        }

        track.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click)
            {
                track.AcceptEvent();
                Set(click.Position.X);
            }
            else if (@event is InputEventMouseMotion { ButtonMask: MouseButtonMask.Left } drag)
            {
                track.AcceptEvent();
                Set(drag.Position.X);
            }
        };
    }
}

public partial class ScenePlayer
{
    // --- Save / load menu ------------------------------------------------------------------------
    //
    // CSaveMenu rows: ten SaveMenu strips (animations F203 / F204: 42 normal, 43 marked; 770x50)
    // at button.dat rows 15-24 (x 0, y 35 + 50n) under the title bar (F237: 72 save, 73
    // load). The slot number sits in the strip's left cell: digits 44-53 (54-63 and the
    // "auto" label 64 for the automatic slots), tens at +10, ones at +19, a single digit at
    // +15. The list scrolls one strip at a time with the scroll bar on the right edge
    // (CScrollBar: ten of the list shown). Tab bar (F201: 37) at the bottom with rows 36-40
    // (jump to 1 / 25 / 50 / 75 / auto) and 41-43 (move / delete / rename, ON 129/131/133,
    // OFF 130/132/134). Hovering a used slot shows its picture (or NoData, 67) beside it.
    //
    // Slots 0-99 are the hundred save slots; "auto" lists the autosaves (100-118) after them.

    private const int OgNormalSlots = 100;
    private const int OgAutoFirst = OgAutosaveFirst;
    private const int OgAutoSlots = OgAutosaveCount;
    private int _ogSaveScroll;
    private bool _ogDeleteMode;
    private bool _ogMoveMode;
    private int _ogMoveFrom = -1;

    private static int OgListSlot(int index) => index < OgNormalSlots ? index : OgAutoFirst + index - OgNormalSlots;

    private void OpenOriginalSaveLoad(bool save, Action? onClosed)
    {
        Control menu = OpenMenu(onClosed);
        int total = OgNormalSlots + OgAutoSlots;
        int maxScroll = total - 10;
        _ogSaveScroll = Math.Clamp(_ogSaveScroll, 0, maxScroll);

        void Reopen() => OpenOriginalSaveLoad(save, onClosed);

        var list = new Control { Size = Screen, MouseFilter = MouseFilterEnum.Pass };
        menu.AddChild(list);
        var preview = new Control { MouseFilter = MouseFilterEnum.Ignore, Visible = false, ZIndex = 20 };
        menu.AddChild(preview);

        int newest = NewestSlot(0, OgNormalSlots);
        for (int i = 0; i < 10; i++)
        {
            int index = _ogSaveScroll + i;
            int slot = OgListSlot(index);
            object[] row = ButtonRow(15 + i);
            AddOriginalSaveStrip(list, preview, save, slot, new Vector2((int)row[0], (int)row[1]), slot == newest, onClosed, Reopen);
        }

        list.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true } wheel &&
                wheel.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown)
            {
                list.AcceptEvent();
                int to = Math.Clamp(_ogSaveScroll + (wheel.ButtonIndex == MouseButton.WheelUp ? -1 : 1), 0, maxScroll);
                if (to != _ogSaveScroll)
                {
                    _ogSaveScroll = to;
                    Reopen();
                }
            }
        };

        // Scroll bar (animation 26) with a thumb for the ten strips shown.
        var bar = new Control { Position = new Vector2(770, 35), Size = new Vector2(30, 530), MouseFilter = MouseFilterEnum.Pass };
        menu.AddChild(bar);
        UiPicture(bar, 26, Vector2.Zero);
        float thumbHeight = Math.Max(20, 530f * 10 / total);
        bar.AddChild(new ColorRect
        {
            Color = new Color(0.62f, 0.86f, 0.8f, 0.9f),
            Position = new Vector2(5, (530 - thumbHeight) * _ogSaveScroll / maxScroll),
            Size = new Vector2(20, thumbHeight),
            MouseFilter = MouseFilterEnum.Ignore,
        });
        bar.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click)
            {
                bar.AcceptEvent();
                _ogSaveScroll = (int)Math.Round(maxScroll * Mathf.Clamp(click.Position.Y / 530f, 0, 1));
                Reopen();
            }
        };

        UiPicture(menu, SystemInt(237 + (save ? 0 : 1), save ? 72 : 73), Vector2.Zero);

        var tabs = new Control { Position = new Vector2(0, 565), MouseFilter = MouseFilterEnum.Ignore };
        menu.AddChild(tabs);
        UiPicture(tabs, SystemInt(201, 37), Vector2.Zero);
        int[] jumps = { 0, 24, 49, 74, OgNormalSlots };
        for (int i = 0; i < jumps.Length; i++)
        {
            int to = Math.Min(jumps[i], maxScroll);
            RowButton(tabs, 36 + i, Vector2.Zero, () =>
            {
                _ogSaveScroll = to;
                Reopen();
            });
        }

        // Move (41) and delete (42): ON pictures while active. Rename (43) is shown only.
        RowButton(tabs, 41, Vector2.Zero, () =>
        {
            _ogMoveMode = !_ogMoveMode;
            _ogDeleteMode = false;
            _ogMoveFrom = -1;
            Reopen();
        }, alternate: !_ogMoveMode);
        RowButton(tabs, 42, Vector2.Zero, () =>
        {
            _ogDeleteMode = !_ogDeleteMode;
            _ogMoveMode = false;
            _ogMoveFrom = -1;
            Reopen();
        }, alternate: !_ogDeleteMode);
        RowButton(tabs, 43, Vector2.Zero, () => { }, alternate: true);

        AddOriginalSystemBar(menu);
    }

    private void AddOriginalSaveStrip(Control list, Control preview, bool save, int slot, Vector2 at, bool newest,
        Action? onClosed, Action reopen)
    {
        SaveData? data = ReadSlot(slot);
        bool auto = slot >= OgAutoFirst;
        TextureRect strip = UiButton(list, SystemInt(203, 42), at, () =>
        {
            if (_ogMoveMode)
            {
                if (_ogMoveFrom < 0 && data != null)
                {
                    _ogMoveFrom = slot;
                    reopen();
                }
                else if (_ogMoveFrom >= 0 && slot != _ogMoveFrom && !auto)
                {
                    int from = _ogMoveFrom;
                    Confirm(20, () =>
                    {
                        foreach (string extension in new[] { "json", "png" })
                        {
                            string target = ProjectSettings.GlobalizePath(SlotPath(slot, extension));
                            DirAccess.RemoveAbsolute(target);
                            DirAccess.RenameAbsolute(ProjectSettings.GlobalizePath(SlotPath(from, extension)), target);
                        }

                        _ogMoveFrom = -1;
                        reopen();
                    });
                }
            }
            else if (_ogDeleteMode && data != null)
            {
                Confirm(21, () =>
                {
                    DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath(SlotPath(slot, "json")));
                    DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath(SlotPath(slot, "png")));
                    reopen();
                });
            }
            else if (save && !auto)
            {
                Image? thumbnail = _menuThumbnail;
                void Write()
                {
                    WriteSlot(slot, thumbnail);
                    reopen();
                }

                if (data != null)
                {
                    Confirm(18, Write);
                }
                else
                {
                    Write();
                }
            }
            else if (!save && data != null)
            {
                Confirm(19, () =>
                {
                    _menuClosed = null;
                    RestoreSave(data);
                });
            }
        });
        if (_ogDeleteMode || slot == _ogMoveFrom)
        {
            var marked = UiTexture(SystemInt(204, 43));
            if (marked != null)
            {
                strip.Texture = marked.Value.Texture;
            }
        }

        // Slot number in the left cell.
        int number = auto ? slot - OgAutoFirst + 1 : slot + 1;
        int digitBase = auto ? 54 : 44;
        string digits = number.ToString();
        float y = at.Y + 25;
        if (digits.Length == 1)
        {
            UiPicture(list, digitBase + (digits[0] - '0'), new Vector2(at.X + 15, y));
        }
        else
        {
            // Hundreds (100) squeeze in front of the tens.
            float x = at.X + 19 - (digits.Length - 1) * 9;
            foreach (char digit in digits)
            {
                UiPicture(list, digitBase + (digit - '0'), new Vector2(x, y));
                x += 9;
            }
        }

        if (auto)
        {
            UiPicture(list, 64, new Vector2(at.X + 15, at.Y + 12));
        }

        Font font = _originalFont ?? _font;
        if (data != null)
        {
            OgLabel(list, data.Date, at + new Vector2(45, 5), 14, font, 300);
            string line = (data.Name.Length > 0 ? $"[{data.Name}] " : "") + data.Text.Replace("\n", " ");
            OgLabel(list, line, at + new Vector2(45, 24), 15, font, 700);
        }
        else
        {
            OgLabel(list, "NO DATA", at + new Vector2(45, 14), 15, font, 300);
        }

        if (newest)
        {
            UiPicture(list, 65, at + new Vector2(770, 26));
        }

        strip.MouseEntered += () => ShowOriginalSavePreview(preview, slot, data != null, at);
        strip.MouseExited += () => preview.Visible = false;
    }

    /// <summary>The slot's picture (133x100, NoData when empty) beside the strip under the mouse.</summary>
    private void ShowOriginalSavePreview(Control preview, int slot, bool used, Vector2 stripAt)
    {
        foreach (Node child in preview.GetChildren())
        {
            child.QueueFree();
        }

        Image? thumbnail = used ? SlotThumbnail(slot) : null;
        if (thumbnail != null)
        {
            thumbnail = (Image)thumbnail.Duplicate();
            thumbnail.Resize(133, 100, Image.Interpolation.Bilinear);
            preview.AddChild(new TextureRect { Texture = ImageTexture.CreateFromImage(thumbnail), MouseFilter = MouseFilterEnum.Ignore });
            preview.AddChild(new ReferenceRect { Size = new Vector2(133, 100), BorderColor = new Color(0.9f, 0.95f, 0.9f), BorderWidth = 2, EditorOnly = false, MouseFilter = MouseFilterEnum.Ignore });
        }
        else
        {
            UiPicture(preview, 67, Vector2.Zero);
        }

        float y = stripAt.Y - 105;
        if (y < 35)
        {
            y = stripAt.Y + 55;
        }

        preview.Position = new Vector2(620, y);
        preview.Visible = true;
    }

    private static Label OgLabel(Control parent, string text, Vector2 position, int size, Font font, float width)
    {
        var label = new Label
        {
            Text = text,
            Position = position,
            Size = new Vector2(width, size + 6),
            ClipText = true,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        label.AddThemeFontOverride("font", font);
        label.AddThemeFontSizeOverride("font_size", size);
        label.AddThemeColorOverride("font_color", Colors.White);
        label.AddThemeColorOverride("font_outline_color", new Color(0.05f, 0.25f, 0.22f));
        label.AddThemeConstantOverride("outline_size", 4);
        parent.AddChild(label);
        return label;
    }
}

public partial class ScenePlayer
{
    // --- Backlog -----------------------------------------------------------------------------------
    //
    // CBackLog: one box per line, 770 wide, built from Backlog.png pieces: top (F168: 19),
    // middle (F169: 20, stretched to the text) and bottom (F170: 21); under the mouse the
    // cursor pieces (F171-F173: 22-24). Text at x F179 (144), F121 (620) wide; the speaker's
    // name before it. Lines with a voice get the voice icon (F174: 25), which replays it.
    // Boxes stack upward from the bottom of the screen; no title bar; the scroll bar fills
    // the right edge. Wheel down past the newest line closes it.

    private void OpenOriginalBacklog()
    {
        Control menu = OpenMenu(null);
        Font font = _originalFont ?? _font;
        var scroll = new ScrollContainer
        {
            Position = Vector2.Zero,
            Size = new Vector2(770, 600),
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.ShowNever,
        };
        menu.AddChild(scroll);
        var list = new VBoxContainer { CustomMinimumSize = new Vector2(770, 600), Alignment = BoxContainer.AlignmentMode.End };
        list.AddThemeConstantOverride("separation", 0);
        scroll.AddChild(list);

        int textX = SystemInt(179, 144);
        int textWidth = SystemInt(121, 620);
        foreach (LogEntry entry in _backlog)
        {
            var text = new Label
            {
                Text = entry.Text,
                AutowrapMode = TextServer.AutowrapMode.WordSmart,
                Position = new Vector2(textX, 12),
                Size = new Vector2(textWidth, 0),
                MouseFilter = MouseFilterEnum.Ignore,
            };
            StyleOriginalText(text, font);
            if (entry.Name.Length > 0 && OriginalSpeakerColor(entry.Name) is Color speaker)
            {
                text.AddThemeColorOverride("font_color", speaker);
                text.AddThemeColorOverride("font_outline_color", speaker.Darkened(0.78f));
            }

            Vector2 measured = font.GetMultilineStringSize(entry.Text, HorizontalAlignment.Left, textWidth, OriginalTextSize);
            int lines = Math.Max(1, (int)Math.Ceiling(measured.Y / Math.Max(1, font.GetHeight(OriginalTextSize)) - 0.01));
            float textHeight = lines * OriginalLineHeight;
            float height = Math.Max(textHeight + 22, 49);

            var box = new Control { CustomMinimumSize = new Vector2(770, height), MouseFilter = MouseFilterEnum.Pass };
            list.AddChild(box);
            var pieces = new Control { MouseFilter = MouseFilterEnum.Ignore };
            var hover = new Control { MouseFilter = MouseFilterEnum.Ignore, Visible = false };
            box.AddChild(pieces);
            box.AddChild(hover);
            BacklogBox(pieces, SystemInt(168, 19), SystemInt(169, 20), SystemInt(170, 21), height);
            BacklogBox(hover, SystemInt(171, 22), SystemInt(172, 23), SystemInt(173, 24), height);
            box.MouseEntered += () => hover.Visible = true;
            box.MouseExited += () => hover.Visible = false;
            if (entry.Point != null)
            {
                LogEntry line = entry;
                box.TooltipText = "Go back to this line";
                box.GuiInput += @event =>
                {
                    if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
                    {
                        box.AcceptEvent();
                        Callable.From(() => JumpToBacklogLine(line)).CallDeferred();
                    }
                };
            }

            if (entry.Name.Length > 0)
            {
                Label name = OgLabel(box, entry.Name, new Vector2(24, 12), 18, font, textX - 50);
                name.HorizontalAlignment = HorizontalAlignment.Right;
                Color? colour = OriginalSpeakerColor(entry.Name);
                if (colour != null)
                {
                    name.AddThemeColorOverride("font_color", colour.Value);
                }
            }

            box.AddChild(text);
            if (entry.Voice.Length > 0)
            {
                string voice = entry.Voice;
                UiButton(box, SystemInt(174, 25), new Vector2(textX - 16, 12 + OriginalLineHeight / 2f), () => PlayVoice(voice));
            }
        }

        // Scroll bar (animation 26) on the right edge, following the list.
        var bar = new Control { Position = new Vector2(770, 0), Size = new Vector2(30, 600), MouseFilter = MouseFilterEnum.Pass };
        menu.AddChild(bar);
        UiPicture(bar, 26, Vector2.Zero);
        var thumb = new ColorRect { Color = new Color(0.62f, 0.86f, 0.8f, 0.9f), Size = new Vector2(20, 40), MouseFilter = MouseFilterEnum.Ignore };
        bar.AddChild(thumb);
        void SyncThumb()
        {
            if (!IsInstanceValid(scroll))
            {
                return;
            }

            VScrollBar v = scroll.GetVScrollBar();
            double range = Math.Max(1, v.MaxValue - v.Page);
            float size = (float)Math.Clamp(600 * v.Page / Math.Max(1, v.MaxValue), 20, 600);
            thumb.Size = new Vector2(20, size);
            thumb.Position = new Vector2(5, (float)((600 - size) * Math.Clamp(scroll.ScrollVertical / range, 0, 1)));
        }

        scroll.GetVScrollBar().ValueChanged += _ => SyncThumb();
        bar.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } ||
                @event is InputEventMouseMotion { ButtonMask: MouseButtonMask.Left })
            {
                bar.AcceptEvent();
                VScrollBar v = scroll.GetVScrollBar();
                float y = ((InputEventMouse)@event).Position.Y;
                scroll.ScrollVertical = (int)((v.MaxValue - v.Page) * Mathf.Clamp(y / 600f, 0, 1));
            }
        };

        Callable.From(() =>
        {
            scroll.ScrollVertical = (int)scroll.GetVScrollBar().MaxValue;
            SyncThumb();
        }).CallDeferred();

        scroll.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelDown })
            {
                VScrollBar v = scroll.GetVScrollBar();
                if (scroll.ScrollVertical >= v.MaxValue - v.Page - 1)
                {
                    scroll.AcceptEvent();
                    Callable.From(CloseMenu).CallDeferred();
                }
            }
        };
        AddOriginalSystemBar(menu, false);
    }

    /// <summary>A backlog box: top piece, middle piece stretched, bottom piece.</summary>
    private void BacklogBox(Control parent, int top, int middle, int bottom, float height)
    {
        var topTexture = UiTexture(top);
        var bottomTexture = UiTexture(bottom);
        float topHeight = topTexture?.Texture.GetHeight() ?? 15;
        float bottomHeight = bottomTexture?.Texture.GetHeight() ?? 15;
        UiPicture(parent, top, Vector2.Zero);
        var middleTexture = UiTexture(middle);
        if (middleTexture != null)
        {
            parent.AddChild(new TextureRect
            {
                Texture = middleTexture.Value.Texture,
                Position = new Vector2(0, topHeight),
                Size = new Vector2(middleTexture.Value.Texture.GetWidth(), Math.Max(0, height - topHeight - bottomHeight)),
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.Scale,
                MouseFilter = MouseFilterEnum.Ignore,
            });
        }

        UiPicture(parent, bottom, new Vector2(0, height - bottomHeight));
    }
}

public partial class ScenePlayer
{
    // --- Extra modes ------------------------------------------------------------------------------
    //
    // The original lays its extra-mode screens out from System.dat: six fields per mode
    // (columns, rows, x, y, x step, y step): CG F276 (5 x 4 from 12, 64, step 152 x 116),
    // music F282 (2 x 12 from 20, 56, step 380 x 39), replay F288, event F294. The screens
    // sit on visual.dat row F265 (725). Majikoi S keeps its own fixed layout.

    private sealed record ExtraGrid(int Columns, int Rows, Vector2 Origin, Vector2 Step)
    {
        public int PerPage => Columns * Rows;

        /// <summary>Cell i: across then down (thumbnails) or down then across (lists).</summary>
        public Vector2 At(int i, bool columnFirst) => columnFirst
            ? Origin + new Vector2(i / Rows * Step.X, i % Rows * Step.Y)
            : Origin + new Vector2(i % Columns * Step.X, i / Columns * Step.Y);
    }

    private ExtraGrid OriginalGrid(int field, ExtraGrid fallback) => new(
        SystemInt(field, fallback.Columns), SystemInt(field + 1, fallback.Rows),
        new Vector2(SystemInt(field + 2, (int)fallback.Origin.X), SystemInt(field + 3, (int)fallback.Origin.Y)),
        new Vector2(SystemInt(field + 4, (int)fallback.Step.X), SystemInt(field + 5, (int)fallback.Step.Y)));

    /// <summary>CG / replay grid: S 4 x 3 from (40, 60); the original's from its System.dat.</summary>
    private ExtraGrid ThumbnailGrid(int originalField)
    {
        var s = new ExtraGrid(4, 3, new Vector2(40, 60), new Vector2(180, 160));
        return _originalGame ? OriginalGrid(originalField, new ExtraGrid(5, 4, new Vector2(12, 64), new Vector2(152, 116))) : s;
    }

    /// <summary>Music / event list: S 2 x 13 from (25, 50); the original's from its System.dat.</summary>
    private ExtraGrid ListGrid(int originalField)
    {
        var s = new ExtraGrid(2, 13, new Vector2(25, 50), new Vector2(380, 39));
        return _originalGame ? OriginalGrid(originalField, new ExtraGrid(2, 12, new Vector2(20, 56), new Vector2(380, 39))) : s;
    }

    private void AddExtraBackground(Control menu)
    {
        if (_originalGame && VisualImage(SystemInt(265, 725)) is Image picture)
        {
            menu.AddChild(new TextureRect { Texture = ImageTexture.CreateFromImage(picture), MouseFilter = MouseFilterEnum.Ignore });
            return;
        }

        menu.AddChild(new ColorRect { Size = Screen, Color = new Color(0.05f, 0.1f, 0.22f, 1), MouseFilter = MouseFilterEnum.Ignore });
    }
}
