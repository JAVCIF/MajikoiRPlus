using System;
using System.Collections.Generic;
using Godot;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private int OriginalTextSize => (int)Math.Round(22 * TextScale);
    private int OriginalLineHeight => (int)Math.Round(36 * TextScale);
    private int OriginalFirstBaseline => 61 + (int)Math.Round(22 * (TextScale - 1));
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

        _nameText.Position = new Vector2(SystemInt(140, 140) + SystemInt(146, 25), 434 - (ascent - OriginalTextSize * 0.7f));
        _nameText.Size = new Vector2(400, OriginalLineHeight);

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

        _clickIcon.Position = window + new Vector2(734, 140);

        if (_ogFace == null)
        {
            _ogFace = new Sprite2D { Centered = false, Position = window + new Vector2(SystemInt(133, -24), SystemInt(134, -46)), Visible = false, ZIndex = 1 };
            _stage.AddChild(_ogFace);
            // Fork: la cara va debajo del texto (BEGIN!!! quedaba tapado por la de Tesshin).
            _stage.MoveChild(_ogFace, _messageText.GetIndex());
        }
    }

    private Sprite2D? _ogFace;
    private readonly Dictionary<int, ImageTexture?> _ogFaceTextures = new();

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

    private void StyleOriginalMessage(Color? speaker)
    {
        Color colour = speaker ?? OriginalFontColor(10);
        Color edge = speaker == null ? new Color(0.08f, 0.12f, 0.12f) : colour.Darkened(0.78f);
        foreach (Label label in new[] { _messageText, _nameText })
        {
            label.AddThemeColorOverride("font_color", colour);
            label.AddThemeColorOverride("font_outline_color", edge);
            label.AddThemeColorOverride("font_shadow_color", edge with { A = 0.7f });
        }

        UpdateOriginalRows();
    }

    private void UpdateOriginalRows()
    {
        // Fork: CleanText recorta los @n del principio ("@s2222@n @s3038Let's do this!" queda en una línea),
        // pero la etiqueta enriquecida sí los dibuja: las rayas se cuentan sobre lo que de verdad se ve.
        string shown = _ogRichActive && _shownRaw.Length > 0
            ? Nexas.Formats.NexasScript.CleanText("\u0001" + _shownRaw)[1..]
            : _messageText.Text;
        Font font = OriginalTextFont;
        Vector2 size = font.GetMultilineStringSize(shown, HorizontalAlignment.Left, _messageText.Size.X, OriginalTextSize);
        _ogRuleCount = Math.Clamp((int)Math.Ceiling(size.Y / Math.Max(1, font.GetHeight(OriginalTextSize)) - 0.01), 1, _ogRules.Count);
        float room = 600 - 8 - (_window.Position.Y + OriginalFirstBaseline);
        _ogRuleCount = Math.Min(_ogRuleCount, 1 + (int)(room / Math.Max(1, OriginalLineHeight)));
        // Fork: como el original, sin raya bajo las líneas vacías (@n@n antes de BEGIN!!!). Solo si ninguna
        // línea se parte; si no, no se sabe qué renglón queda vacío.
        _ogEmptyRows.Clear();
        string[] rows = shown.Split('\n');
        bool wraps = false;
        foreach (string row in rows)
        {
            wraps |= font.GetStringSize(row, HorizontalAlignment.Left, -1, OriginalTextSize).X > _messageText.Size.X;
        }

        if (!wraps)
        {
            for (int i = 0; i < rows.Length; i++)
            {
                if (rows[i].Trim().Length == 0)
                {
                    _ogEmptyRows.Add(i);
                }
            }
        }
    }

    private readonly HashSet<int> _ogEmptyRows = new();

    private void UpdateOriginalRules()
    {
        bool show = OgConfig(125, 125) == 125 && _messageText.Visible && _messageText.Text.Length > 0;
        for (int i = 0; i < _ogRules.Count; i++)
        {
            _ogRules[i].Visible = show && i < _ogRuleCount && !_ogEmptyRows.Contains(i);
        }
    }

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

    private Font? LoadOriginalFont()
    {
        string name = _game?.SystemTable?.Rows.Count > 0 && _game.SystemTable.Rows[0].Length > 13 &&
                      _game.SystemTable.Rows[0][13] is string s && s.Length > 0 ? s : "MotoyaLMaruM";
        string? ogDirectory = MajikoiRPlus.Game.GameIdentity.ChosenDirectory(MajikoiRPlus.Game.GameId.Original);
        // Fork: la fuente viene en la carpeta del juego pero no se llama "MotoyaLMaruM.ttf" (la de Motoya suele
        // ser MTLmr3m.ttf), así que se buscan todas las fuentes de la carpeta (y font/, fonts/) y se elige la
        // que se llame así o cuyo nombre de familia sea Motoya.
        var files = new List<string>();
        foreach (string? root in new[] { _gameDirectory, ogDirectory })
        {
            if (string.IsNullOrEmpty(root))
            {
                continue;
            }

            foreach (string folder in new[] { root, root.PathJoin("font"), root.PathJoin("fonts"), root.PathJoin("Font"), root.PathJoin("Fonts") })
            {
                if (!System.IO.Directory.Exists(folder))
                {
                    continue;
                }

                foreach (string file in System.IO.Directory.GetFiles(folder))
                {
                    string extension = System.IO.Path.GetExtension(file).ToLowerInvariant();
                    if (extension is ".ttf" or ".otf" or ".ttc" && !files.Contains(file))
                    {
                        files.Add(file);
                    }
                }
            }
        }

        int Rank(string file)
        {
            string stem = System.IO.Path.GetFileNameWithoutExtension(file);
            if (stem.Equals(name, StringComparison.OrdinalIgnoreCase)) return 0;
            if (stem.StartsWith("MTLmr", StringComparison.OrdinalIgnoreCase)) return 1;
            if (stem.Contains("motoya", StringComparison.OrdinalIgnoreCase)) return 2;
            return 3;
        }

        files.Sort((x, y) => Rank(x).CompareTo(Rank(y)));
        foreach (string file in files)
        {
            var font = new FontFile();
            if (font.LoadDynamicFont(file) != Error.Ok)
            {
                continue;
            }

            if (Rank(file) < 3 || font.GetFontName().Contains("Motoya", StringComparison.OrdinalIgnoreCase))
            {
                Trace($"## fuente del original: {file} ({font.GetFontName()})");
                return MajikoiRPlus.Game.FontFallback.Cjk(font);
            }
        }

        Trace($"## fuente del original: no está en la carpeta del juego ({files.Count} fuentes revisadas), se usa la del sistema");
        return MajikoiRPlus.Game.FontFallback.Cjk(new SystemFont { FontNames = new[] { "MotoyaLMaru W3 mono", name, "MotoyaLMaru", "Meiryo UI", "Segoe UI" } });
    }

    private static (int Row, Func<int, int> ToS, Func<int, int> FromS) OriginalConfigRow(int sRow)
    {
        static int Same(int v) => v;
        switch (sRow)
        {
            case 88:
                return (68, v => v + 20, v => v - 20);
            case 118:
                return (71, v => v switch { 71 => 118, 72 => 119, _ => 122 }, v => v switch { 118 => 71, 119 => 72, _ => 73 });
            case 167: return (120, Same, Same);
            case 168:
                return (121, v => v + 47, v => v - 47);
            case 179: return (130, Same, Same);
            case 183: return (133, Same, Same);
            case 204: return (150, Same, Same);
            case 211: return (152, Same, Same);
            case 212: return (153, Same, Same);
            case 213: return (154, Same, Same);
            case 214: return (155, Same, Same);
            case 217: return (156, Same, Same);
        }

        if (sRow >= 237 && sRow <= 260)
        {
            return (sRow - 61, v => v + 61, v => v - 61);
        }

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

    private static int OriginalKeyRow(int row) => row switch
    {
        >= 161 and <= 163 => row + 61,
        >= 165 and <= 167 => row + 61,
        >= 169 and <= 175 => row + 61,
        _ => -1,
    };

    private static int OriginalRadioDefault(int firstRow) => firstRow switch
    {
        68 => 70,
        121 => 122,
        137 => 139,
        144 => 146,
        147 => 148,
        192 => 195,
        196 => 198,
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

        float[] pageTop = _ogPageTop;
        float y = 0;
        var pictures = new TextureRect[4];
        bool nativeSystem = false;
        for (int page = 0; page < 4; page++)
        {
            pageTop[page] = y;
            if (page == 0 && TryBuildOriginalSystem(sheet, () => OpenOriginalConfig(onClosed), out float height))
            {
                nativeSystem = true;
                y += height;
                continue;
            }

            TextureRect picture = UiPicture(sheet, SystemInt(233 + page, 68 + page), new Vector2(0, y));
            pictures[page] = picture;
            y += picture.Texture?.GetHeight() ?? 600;
            if (page == 0)
            {
                y += AddOriginalLanguageStrip(sheet, y);
            }
        }

        float sheetHeight = y;
        float maxScroll = Math.Max(0, sheetHeight - OriginalViewHeight);
        _ogConfigScroll = Mathf.Clamp(_ogConfigScroll, 0, maxScroll);

        var groups = new Dictionary<(int Page, int Y), List<int>>();
        foreach (var (first, last, page) in OriginalConfigRows)
        {
            if (nativeSystem && page == 0)
            {
                continue;
            }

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

        float windowSizeRow = nativeSystem ? 0 : AddOriginalWindowSizeRow(sheet, pictures[0], pageTop[0], () => OpenOriginalConfig(onClosed));
        for (int page = 1; page < 4; page++)
        {
            pageTop[page] += windowSizeRow;
        }

        sheetHeight += windowSizeRow;
        maxScroll = Math.Max(0, sheetHeight - OriginalViewHeight);
        _ogConfigScroll = Mathf.Clamp(_ogConfigScroll, 0, maxScroll);

        AddOriginalColorNames(sheet, pageTop[1]);
        AddOriginalFontName(sheet, pageTop[1]);

        if (DramaCdConfig)
        {
            float added = AddDramaCdConfigRows(sheet, pictures[1], pageTop[1], () => OpenOriginalConfig(onClosed));
            for (int page = 2; page < 4; page++)
            {
                pageTop[page] += added;
            }

            sheetHeight += added;
            maxScroll = Math.Max(0, sheetHeight - OriginalViewHeight);
            _ogConfigScroll = Mathf.Clamp(_ogConfigScroll, 0, maxScroll);
        }
        else
        {
            if (!OgClassic)
            {
                AddTextSizeRowOriginal(sheet, pageTop[1], () => OpenOriginalConfig(onClosed));
            }
        }

        // Fork: barra del original (carril, pulgar y flechas), la misma del backlog y el guardado.
        Action syncBar = () => { };
        void Scroll(float to)
        {
            _ogConfigScroll = Mathf.Clamp(to, 0, maxScroll);
            sheet.Position = new Vector2(0, -_ogConfigScroll);
            syncBar();
        }

        syncBar = AddOgScrollRail(menu, OriginalViewHeight / Math.Max(1, sheetHeight),
            () => maxScroll > 0 ? _ogConfigScroll / maxScroll : 0,
            f => Scroll(maxScroll * f), step => Scroll(_ogConfigScroll + step * 60));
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

        UiPicture(menu, SystemInt(239, 74), Vector2.Zero);
        var tabs = new Control { Position = new Vector2(0, 600 - 35), MouseFilter = MouseFilterEnum.Ignore };
        menu.AddChild(tabs);
        var tabStrip = UiPicture(tabs, SystemInt(202, 38), Vector2.Zero);
        for (int page = 0; page < 4; page++)
        {
            float top = pageTop[page];
            RowButton(tabs, 44 + page, Vector2.Zero, () => Scroll(top));
        }

        float left = tabStrip.Size.X;
        float available = Screen.X - left;
        var flowers = UiPicture(tabs, SystemInt(189, 34), new Vector2(left, 0));
        flowers.StretchMode = TextureRect.StretchModeEnum.Scale;
        flowers.Size = new Vector2(available, 30);

        var defaults = RowButton(tabs, 48, Vector2.Zero, () => Confirm(22, () =>
        {
            _system.Config.Clear();
            MarkSystemDirty();
            ApplyConfig();
            OpenOriginalConfig(onClosed);
        }, AskDefault));
        var title = RowButton(tabs, 27, Vector2.Zero, () => Confirm(26, ReturnToTitle));
        var exit = RowButton(tabs, 28, Vector2.Zero, () => Confirm(27, QuitGame));
        var back = RowButton(tabs, 29, Vector2.Zero, CloseMenu);
        const int gap = 8;
        float width = available - title.Size.X - exit.Size.X - back.Size.X - 5 * gap;
        if (defaults.Texture is Texture2D atlas && width < defaults.Size.X)
        {
            float h = defaults.Size.Y;
            float cap = Mathf.Ceil(h / 2);
            float trim = _system.Language == MajikoiRPlus.Game.LanguagePacks.Japanese ? 0 : (defaults.Size.X - width) / 2;
            defaults.Texture = null;
            defaults.Size = new Vector2(width, h);
            defaults.Draw += () =>
            {
                void Slice(float x, float source, float length) =>
                    defaults.DrawTextureRectRegion(atlas, new Rect2(x, 0, length, h), new Rect2(source, 0, length, h));
                Slice(0, 0, cap);
                defaults.DrawTextureRectRegion(atlas, new Rect2(cap, 0, width - 2 * cap, h),
                    new Rect2(cap + trim, 0, atlas.GetWidth() - 2 * (cap + trim), h));
                Slice(width - cap, atlas.GetWidth() - cap, cap);
            };
        }

        foreach (var button in new[] { defaults, title, exit, back })
        {
            button.Position = new Vector2(left + gap, (30 - button.Size.Y) / 2);
            left += button.Size.X + gap;
        }
    }

    private void AddOriginalSystemBar(Control menu, bool allowTitle = true)
    {
        // Fork: en Clásico la barra queda fija como en Steam; en Moderno sale al pasar el ratón (upstream).
        var bar = new Control { Position = new Vector2(SystemInt(190, 505), OgClassic ? 570 : 600), MouseFilter = MouseFilterEnum.Ignore, ZIndex = 10 };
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
            float target = OgClassic || _pad.Active || near ? 570 : 600;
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

    private void OriginalSlider(Control sheet, int row, Vector2 at, int width)
    {
        int fallback = row switch
        {
            120 => 70,
            130 => 50,
            133 => 80,
            >= 200 and <= 243 => FontColorDefault((row - 200) / 4, (row - 200) % 4),
            _ => 100,
        };

        var track = new PadController.Slider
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

        track.Adjust = step => Set(width * (OgConfig(row, fallback) + step * 5) / 100f);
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
    private const int OgNormalSlots = OgAutosaveFirst;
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

        // Fork: la lista se rellena en el sitio al desplazarse (antes se reabría el menú entero y no se podía
        // arrastrar la barra).
        Action syncBar = () => { };
        void Fill()
        {
            foreach (Node child in list.GetChildren())
            {
                list.RemoveChild(child);
                child.QueueFree();
            }

            preview.Visible = false;
            int newest = NewestSlot(0, OgNormalSlots);
            for (int i = 0; i < 10; i++)
            {
                int index = _ogSaveScroll + i;
                int slot = OgListSlot(index);
                object[] row = ButtonRow(15 + i);
                AddOriginalSaveStrip(list, preview, save, slot, new Vector2((int)row[0], (int)row[1]), slot == newest, onClosed, Reopen);
            }

            syncBar();
        }

        void ScrollTo(int to)
        {
            to = Math.Clamp(to, 0, maxScroll);
            if (to != _ogSaveScroll)
            {
                _ogSaveScroll = to;
                Fill();
            }
        }

        list.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true } wheel &&
                wheel.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown)
            {
                list.AcceptEvent();
                ScrollTo(_ogSaveScroll + (wheel.ButtonIndex == MouseButton.WheelUp ? -1 : 1));
            }
        };

        syncBar = AddOgPagedScrollBar(menu, total, 10, () => _ogSaveScroll, ScrollTo);
        Fill();

        UiPicture(menu, SystemInt(237 + (save ? 0 : 1), save ? 72 : 73), Vector2.Zero);

        // Fork: en Steam la fila 1~/25~/…/MOVE/DELETE/EDIT va justo bajo el último slot (y≈538), no 30 px
        // más abajo pegada a TITLE/EXIT/BACK.
        var tabs = new Control { Position = new Vector2(0, 535), MouseFilter = MouseFilterEnum.Ignore };
        menu.AddChild(tabs);
        UiPicture(tabs, SystemInt(201, 37), Vector2.Zero);
        float tabY = (int)ButtonRow(36)[1];
        TextureRect TabButton(int row, Action press, bool alternate = false)
        {
            TextureRect button = RowButton(tabs, row, Vector2.Zero, press, alternate);
            button.Position = new Vector2(button.Position.X, button.Position.Y - (int)ButtonRow(row)[1] + tabY);
            return button;
        }

        int[] jumps = { 0, 24, 49, 74, OgNormalSlots };
        for (int i = 0; i < jumps.Length; i++)
        {
            int to = Math.Min(jumps[i], maxScroll);
            TabButton(36 + i, () => ScrollTo(to));
        }

        TabButton(41, () =>
        {
            _ogMoveMode = !_ogMoveMode;
            _ogDeleteMode = false;
            _ogMoveFrom = -1;
            Reopen();
        }, alternate: !_ogMoveMode);
        TabButton(42, () =>
        {
            _ogDeleteMode = !_ogDeleteMode;
            _ogMoveMode = false;
            _ogMoveFrom = -1;
            Reopen();
        }, alternate: !_ogDeleteMode);
        TabButton(43, () => { }, alternate: true);
        if (_trace != null)
        {
            var rows = new System.Text.StringBuilder("## guardado: filas 36-43");
            for (int row = 36; row <= 43; row++)
            {
                object[] data = ButtonRow(row);
                rows.Append($" {row}=({data[0]},{data[1]}) anim {data[3]}/{data[4]}");
            }

            Trace(rows.ToString());
        }

        AddOriginalSystemBar(menu);
    }

    // Fork: barra del original (carril, pulgar de 3 piezas y flechas de Interface.spm, como el backlog) para
    // listas paginadas por filas (los slots).
    private Action AddOgPagedScrollBar(Control menu, int total, int visible, Func<int> current, Action<int> scrollTo, bool live = true)
    {
        int maxScroll = Math.Max(1, total - visible);
        return AddOgScrollRail(menu, visible / (float)Math.Max(1, total), () => current() / (float)maxScroll,
            f => scrollTo((int)Math.Round(maxScroll * f)), step => scrollTo(current() + step), live);
    }

    // Fork: arrastre de barras de desplazamiento. Lo recibe el carril entero (el pulgar no captura el ratón):
    // al pulsar se fija la distancia ratón-pulgar y se arrastra respecto al ratón, así el pulgar puede ir a
    // saltos (por filas) sin perder el arrastre, hacia arriba o hacia abajo. Si la lista se reconstruye al
    // moverse (modos extra), "live" va en falso: el pulgar se mueve solo y la lista cambia al soltar.
    private static void AttachRailDrag(Control rail, Control thumb, Func<float> travel, Action<float> moved, Action<float> released)
    {
        thumb.MouseFilter = MouseFilterEnum.Ignore;
        foreach (Node child in thumb.GetChildren())
        {
            if (child is Control piece)
            {
                piece.MouseFilter = MouseFilterEnum.Ignore;
            }
        }

        float trackTop = rail.Position.Y;
        bool dragging = false;
        float grab = 0, fraction = 0;
        void Move(float y)
        {
            float span = Math.Max(1, travel());
            fraction = Mathf.Clamp((y - grab) / span, 0, 1);
            thumb.Position = new Vector2(thumb.Position.X, trackTop + span * fraction);
            moved(fraction);
        }

        rail.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { ButtonIndex: MouseButton.Left } button)
            {
                rail.AcceptEvent();
                if (button.Pressed)
                {
                    float top = thumb.Position.Y - trackTop;
                    grab = button.Position.Y >= top && button.Position.Y <= top + thumb.Size.Y ? button.Position.Y - top : thumb.Size.Y / 2;
                    dragging = true;
                    Move(button.Position.Y);
                }
                else if (dragging)
                {
                    dragging = false;
                    released(fraction);
                }
            }
            else if (dragging && @event is InputEventMouseMotion motion)
            {
                rail.AcceptEvent();
                if ((motion.ButtonMask & MouseButtonMask.Left) == 0)
                {
                    dragging = false;
                    released(fraction);
                    return;
                }

                Move(motion.Position.Y);
            }
        };
    }

    // Fork: la misma barra para lo que se desplaza en píxeles (config). page = parte visible (0-1).
    private Action AddOgScrollRail(Control menu, float page, Func<float> current, Action<float> scrollTo, Action<int> step, bool live = true)
    {
        const float trackTop = 38, trackBottom = 534, downArrowY = 538;
        const float trackHeight = trackBottom - trackTop;
        var bar = new Control { Position = new Vector2(770, 0), Size = new Vector2(30, 600), MouseFilter = MouseFilterEnum.Ignore };
        menu.AddChild(bar);
        UiPicture(bar, SystemInt(180, 26), Vector2.Zero);
        var rail = new Control { Position = new Vector2(0, trackTop), Size = new Vector2(30, trackHeight), MouseFilter = MouseFilterEnum.Stop };
        bar.AddChild(rail);
        var thumb = new Control { Size = new Vector2(30, 40), MouseFilter = MouseFilterEnum.Stop };
        bar.AddChild(thumb);
        int topPiece = SystemInt(181, 27), middlePiece = SystemInt(182, 28), bottomPiece = SystemInt(183, 29);
        float capTop = UiTexture(topPiece)?.Texture.GetHeight() ?? 10;
        float capBottom = UiTexture(bottomPiece)?.Texture.GetHeight() ?? 10;
        float size = Mathf.Round(Math.Clamp(trackHeight * page, capTop + capBottom + 10, trackHeight));
        UiPicture(thumb, topPiece, Vector2.Zero);
        TextureRect middle = UiPicture(thumb, middlePiece, new Vector2(0, capTop));
        middle.StretchMode = TextureRect.StretchModeEnum.Scale;
        middle.Size = new Vector2(middle.Size.X, Math.Max(0, size - capTop - capBottom));
        UiPicture(thumb, bottomPiece, new Vector2(0, size - capBottom));
        thumb.Size = new Vector2(30, size);
        float travel = Math.Max(1, trackHeight - size);

        UiButton(bar, SystemInt(184, 30), Vector2.Zero, () => step(-1));
        UiButton(bar, SystemInt(185, 31), new Vector2(0, downArrowY), () => step(1));

        void Sync()
        {
            if (IsInstanceValid(thumb))
            {
                thumb.Position = new Vector2(0, trackTop + travel * Math.Clamp(current(), 0, 1));
            }
        }

        AttachRailDrag(rail, thumb, () => travel,
            f =>
            {
                if (live)
                {
                    scrollTo(f);
                }
            },
            f =>
            {
                if (live)
                {
                    Sync();
                }
                else
                {
                    scrollTo(f);
                }
            });

        Sync();
        return Sync;
    }

    // Fork: texto de los slots en modo Clásico como Steam: celdas fijas de 9 px por carácter de medio ancho
    // (18 los de ancho completo), letra alta y estrecha, amarilla con borde negro, cortado a 52 bytes.
    private const int OgSlotCell = 9, OgSlotFontSize = 22, OgSlotBytes = 52;
    private static readonly Color OgSlotYellow = new(0.94f, 0.94f, 0.2f);

    private static bool OgWide(char c) => c > 0x7f && !(c >= '\uff61' && c <= '\uff9f');

    private static string OgSlotCut(string text)
    {
        int bytes = 0;
        for (int i = 0; i < text.Length; i++)
        {
            bytes += OgWide(text[i]) ? 2 : 1;
            if (bytes > OgSlotBytes)
            {
                return text[..i];
            }
        }

        return text;
    }

    private void OgMonoText(Control parent, string text, Vector2 baseline, Color? colour = null)
    {
        Font font = OriginalTextFont;
        float half = Math.Max(1, font.GetStringSize("0", HorizontalAlignment.Left, -1, OgSlotFontSize).X);
        float scale = OgSlotCell / half;
        int cells = 0;
        foreach (char c in text)
        {
            cells += OgWide(c) ? 2 : 1;
        }

        var box = new Control
        {
            Position = baseline - new Vector2(0, font.GetAscent(OgSlotFontSize)),
            Size = new Vector2(cells * OgSlotCell, font.GetHeight(OgSlotFontSize)),
            MouseFilter = MouseFilterEnum.Ignore,
        };
        float ascent = font.GetAscent(OgSlotFontSize);
        box.Draw += () =>
        {
            box.DrawSetTransform(Vector2.Zero, 0, new Vector2(scale, 1));
            float x = 0;
            foreach (char c in text)
            {
                float cell = (OgWide(c) ? 2 : 1) * OgSlotCell;
                string glyph = c.ToString();
                float width = font.GetStringSize(glyph, HorizontalAlignment.Left, -1, OgSlotFontSize).X * scale;
                var at = new Vector2((x + (cell - width) / 2) / scale, ascent);
                box.DrawStringOutline(font, at, glyph, HorizontalAlignment.Left, -1, OgSlotFontSize, 4, Colors.Black);
                box.DrawString(font, at, glyph, HorizontalAlignment.Left, -1, OgSlotFontSize, colour ?? OgSlotYellow);
                x += cell;
            }
        };
        parent.AddChild(box);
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
                if (_ogMoveFrom < 0 && data != null && !auto)
                {
                    _ogMoveFrom = slot;
                    reopen();
                }
                else if (_ogMoveFrom >= 0 && slot != _ogMoveFrom && !auto)
                {
                    int from = _ogMoveFrom;
                    Confirm(20, () =>
                    {
                        // Fork: mover intercambia los dos espacios (si el destino está vacío, solo se mueve).
                        SwapSaveSlots(from, slot);
                        _ogMoveFrom = -1;
                        reopen();
                    });
                }
            }
            else if (_ogDeleteMode && data != null && !auto)
            {
                Confirm(21, () =>
                {
                    DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath(SlotPath(slot, "json")));
                    DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath(SlotPath(slot, "png")));
                    DeleteOriginalSlotFile(slot);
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
            else if (auto && (save || _ogDeleteMode && data != null))
            {
                Notice("このデータは保護されています", NoticeKind.Error);
            }
            else if (!save && data == null)
            {
                Notice(auto ? "AUTO %d番にはセーブされていません" : "%d番にはセーブされていません", NoticeKind.Error,
                    auto ? slot - OgAutoFirst + 1 : slot + 1);
            }
        });
        if ((_ogDeleteMode && !auto) || slot == _ogMoveFrom)
        {
            var marked = UiTexture(SystemInt(204, 43));
            if (marked != null)
            {
                strip.Texture = marked.Value.Texture;
            }
        }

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
        if (OgClassic)
        {
            if (data != null)
            {
                OgMonoText(list, OgSlotCut(data.OgSlotText.Length > 0 ? data.OgSlotText : data.Text), at + new Vector2(50, 30), OgSlotLineColor(data));
                OgMonoText(list, data.OgDate.Length > 0 ? data.OgDate : data.Date, at + new Vector2(559, 30));
            }
        }
        else
        {
            DrawOgModernSlot(list, slot, data, at);
        }

        if (newest && !OgClassic)
        {
            UiPicture(list, 65, at + new Vector2(770, 26));
        }

        // Fork: los AUTO siempre en rojo (guardar y cargar), como en Steam, para distinguirlos de los normales.
        if (auto && UiTexture(SystemInt(204, 43)) is { } protectedStrip)
        {
            strip.Texture = protectedStrip.Texture;
        }

        if (OgClassic)
        {
            strip.MouseEntered += () => ShowOriginalSavePreview(preview, slot, data != null, at);
        }
        else if (preview.GetParent() is Control previewParent)
        {
            // Fork: en Moderno, la misma vista previa que S y la serie A (imagen, diálogo y fecha).
            float below = at.Y + 50;
            float previewY = below + SlotPreviewSize.Y > 560 ? at.Y - SlotPreviewSize.Y - 2 : below;
            strip.MouseEntered += () => ShowSlotPreview(previewParent, slot, data, new Vector2(770 - SlotPreviewSize.X, previewY));
            strip.MouseExited += HideSlotPreview;
        }

        strip.MouseExited += () => preview.Visible = false;
    }

    // Fork: slot del modo Moderno como en S y los A: miniatura pegada al número, la línea en grande con la
    // fuente del texto, la fecha a la derecha en amarillo y los vacíos con « NO DATA » centrado en rojo.
    // Fork: como en Steam y los A: las decisiones en amarillo y los diálogos con el color del personaje.
    private Color OgSlotLineColor(SaveData data)
    {
        bool choice = (data.OgSlotText.Length > 0 ? data.OgSlotText : data.Text).Contains('|') || data.Text.Contains(" /");
        if (choice)
        {
            return SlotYellow;
        }

        // Fork: diálogo con el color de quien habla (como en Steam, aunque el nombre aún sea "Attacker"); la narración y los pensamientos de Yamato, en blanco.
        return OriginalCharColor(data.OgSpeaker) ?? (data.OgSpeaker < 0 && data.Name.Length > 0 ? OriginalSpeakerColor(data.Name) : null)
            ?? OriginalFontColor(10);
    }

    private void DrawOgModernSlot(Control list, int slot, SaveData? data, Vector2 at)
    {
        if (data == null)
        {
            // Fork: ≪ ≫ (Shift-JIS); la Motoya no trae « ».
            Label empty = SlotText(list, "≪  NO  DATA  ≫", at + new Vector2(40, 11), 19,
                SlotNoDataColor, Colors.Black, new Vector2(690, 28), OriginalTextFont);
            empty.HorizontalAlignment = HorizontalAlignment.Center;
            return;
        }

        if (SlotThumbnail(slot) is Image thumbnail)
        {
            thumbnail = (Image)thumbnail.Duplicate();
            thumbnail.Resize(50, 38, Image.Interpolation.Bilinear);
            list.AddChild(new ColorRect { Color = new Color(0.05f, 0.22f, 0.2f), Position = at + new Vector2(39, 5), Size = new Vector2(52, 40), MouseFilter = MouseFilterEnum.Ignore });
            list.AddChild(new TextureRect { Texture = ImageTexture.CreateFromImage(thumbnail), Position = at + new Vector2(40, 6), MouseFilter = MouseFilterEnum.Ignore });
        }

        string line = data.Text.Replace("\n", " ").Replace("\u3000", " ").Trim();
        var clip = new Control { Position = at + new Vector2(97, 7), Size = new Vector2(450, 36), ClipContents = true, MouseFilter = MouseFilterEnum.Ignore };
        list.AddChild(clip);
        Label text = SlotText(clip, line, new Vector2(4, 2), 21, OgSlotLineColor(data), Colors.Black, new Vector2(900, 32), OriginalTextFont);
        text.ClipText = false;
        Label date = SlotText(list, data.Date, at + new Vector2(552, 12), 17,
            SlotYellow, Colors.Black, new Vector2(160, 26), OriginalTextFont);
        date.HorizontalAlignment = HorizontalAlignment.Right;
    }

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
    // Fork: backlog del original con el orden de S y los A: el nombre arriba y el texto debajo, la voz a la
    // izquierda (clic ahí la reproduce; en el resto de la fila se salta a esa línea) y las opciones como
    // "[ Choice ]". Sin celdas: la fila solo se resalta al pasar el ratón, como en Steam.
    private static readonly Color OgChoiceColor = new(1f, 0.92f, 0.3f);

    private void RecordChoice(List<string> options, int picked)
    {
        var lines = new System.Text.StringBuilder("[ Choice ]");
        for (int i = 0; i < options.Count; i++)
        {
            if (options[i].Length > 0)
            {
                lines.Append('\n').Append(i == picked ? "> " : "   ").Append(options[i]);
            }
        }

        _backlog.Add(new LogEntry("", lines.ToString(), "") { Choice = true, Color = OgChoiceColor });
    }

    // S y serie A: la opción elegida en el backlog como en el original (【選択肢】, las opciones en amarillo y la
    // elegida con ">").
    private void RecordAChoice(List<string> options, int picked)
    {
        var lines = new System.Text.StringBuilder();
        for (int i = 0; i < options.Count; i++)
        {
            if (options[i].Length > 0)
            {
                lines.Append(lines.Length > 0 ? "\n" : "").Append(i == picked ? ">" : " ").Append(options[i]);
            }
        }

        _backlog.Add(new LogEntry("選択肢", lines.ToString(), "") { Choice = true, Color = OgChoiceColor });
        if (_backlog.Count > 500)
        {
            _backlog.RemoveAt(0);
        }
    }

    private bool _ogUiDumped;

    private void DumpOriginalUi()
    {
        if (_trace == null || _ogUiDumped)
        {
            return;
        }

        _ogUiDumped = true;
        string dir = ProjectSettings.GlobalizePath(DebugDir).PathJoin("ui_original");
        DirAccess.MakeDirRecursiveAbsolute(dir);
        for (int id = 15; id <= 40; id++)
        {
            if (UiTexture(id) is { } piece && piece.Texture.GetImage() is Image image)
            {
                image.SavePng(dir.PathJoin($"{id:000}_{image.GetWidth()}x{image.GetHeight()}_{piece.Origin.X}_{piece.Origin.Y}.png"));
            }
        }

        Trace("## interfaz del original 15-40 volcada en " + dir);
    }

    private void OpenOriginalBacklog()
    {
        DumpOriginalUi();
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
            // Fork: en Clásico el nombre y el texto van con el color de quien habla, como Steam ("Attacker" en morado).
            bool named = entry.Name.Length > 0 && !entry.Choice;
            var text = new Label
            {
                Text = entry.Text,
                AutowrapMode = entry.Choice ? TextServer.AutowrapMode.Off : TextServer.AutowrapMode.WordSmart,
                Position = new Vector2(textX, 11 + (named ? OriginalLineHeight : 0)),
                Size = new Vector2(textWidth, 0),
                MouseFilter = MouseFilterEnum.Ignore,
            };
            StyleOriginalText(text, font);
            Color? colour = entry.Choice ? entry.Color
                : OgClassic && OriginalCharColor(entry.OgSpeaker) is Color speaker ? speaker
                : entry.Name.Length > 0 ? OriginalSpeakerColor(entry.Name) : null;
            if (colour is Color tint)
            {
                text.AddThemeColorOverride("font_color", tint);
                text.AddThemeColorOverride("font_outline_color", tint.Darkened(0.78f));
            }

            Vector2 measured = font.GetMultilineStringSize(entry.Text, HorizontalAlignment.Left, textWidth, OriginalTextSize);
            int lines = Math.Max(entry.Text.Split('\n').Length,
                Math.Max(1, (int)Math.Ceiling(measured.Y / Math.Max(1, font.GetHeight(OriginalTextSize)) - 0.01)));
            float height = Math.Max((lines + (named ? 1 : 0)) * OriginalLineHeight + 22, 49);

            var box = new Control { CustomMinimumSize = new Vector2(770, height), MouseFilter = MouseFilterEnum.Pass };
            list.AddChild(box);
            var pieces = new Control { MouseFilter = MouseFilterEnum.Ignore };
            var hover = new Control { MouseFilter = MouseFilterEnum.Ignore, Visible = false };
            box.AddChild(pieces);
            box.AddChild(hover);
            BacklogBox(pieces, SystemInt(168, 19), SystemInt(169, 20), SystemInt(170, 21), height);
            BacklogBox(hover, SystemInt(171, 22), SystemInt(172, 23), SystemInt(173, 24), height);
            bool active = entry.Point != null || entry.Voice.Length > 0;
            box.MouseEntered += () => hover.Visible = active;
            box.MouseExited += () => hover.Visible = false;
            if (entry.Point != null)
            {
                box.TooltipText = _system.Language == MajikoiRPlus.Game.LanguagePacks.Japanese ? "この行に戻る" : "Go back to this line";
            }

            if (named)
            {
                Label name = OgLabel(box, entry.Name, new Vector2(textX - 4, 11), OriginalTextSize, font, textWidth);
                name.Size = new Vector2(textWidth, OriginalLineHeight);
                if ((OgClassic ? OriginalCharColor(entry.OgSpeaker) ?? OriginalSpeakerColor(entry.Name) : OriginalSpeakerColor(entry.Name)) is Color nameColour)
                {
                    name.AddThemeColorOverride("font_color", nameColour);
                    name.AddThemeColorOverride("font_outline_color", nameColour.Darkened(0.78f));
                }
            }

            box.AddChild(text);
            LogEntry line = entry;
            int voiceColumn = textX - 20;
            if (entry.Voice.Length > 0)
            {
                string voice = entry.Voice;
                int iconAnim = SystemInt(174, 25);
                // Fork: centrado en la columna de la voz, como en S y los A.
                TextureRect icon = UiButton(box, iconAnim, new Vector2((textX - 10) / 2f, height / 2f), () => PlayVoice(voice));
                AnimateUi(icon, iconAnim);
            }

            if (active)
            {
                box.GuiInput += @event =>
                {
                    if (@event is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click)
                    {
                        return;
                    }

                    if (click.Position.X < voiceColumn && line.Voice.Length > 0)
                    {
                        box.AcceptEvent();
                        PlayVoice(line.Voice);
                    }
                    else if (line.Point != null)
                    {
                        box.AcceptEvent();
                        Callable.From(() => JumpToBacklogLine(line)).CallDeferred();
                    }
                };
            }
        }

        AddOriginalScrollBar(menu, scroll);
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

    // Fork: barra de desplazamiento del backlog con las piezas del original (Interface.spm): carril 26,
    // pulgar 27-29 (arriba, centro estirado, abajo) y flechas 30/31. El pulgar se arrastra, un clic en el
    // carril salta ahí y las flechas mueven la lista.
    private void AddOriginalScrollBar(Control menu, ScrollContainer scroll)
    {
        const float trackTop = 38, trackBottom = 534, downArrowY = 538;
        const float trackHeight = trackBottom - trackTop;
        var bar = new Control { Position = new Vector2(770, 0), Size = new Vector2(30, 600), MouseFilter = MouseFilterEnum.Ignore };
        menu.AddChild(bar);
        UiPicture(bar, SystemInt(180, 26), Vector2.Zero);
        var rail = new Control { Position = new Vector2(0, trackTop), Size = new Vector2(30, trackHeight), MouseFilter = MouseFilterEnum.Stop };
        bar.AddChild(rail);
        var thumb = new Control { Size = new Vector2(30, 40), MouseFilter = MouseFilterEnum.Stop };
        bar.AddChild(thumb);
        int topPiece = SystemInt(181, 27), middlePiece = SystemInt(182, 28), bottomPiece = SystemInt(183, 29);
        float capTop = UiTexture(topPiece)?.Texture.GetHeight() ?? 10;
        float capBottom = UiTexture(bottomPiece)?.Texture.GetHeight() ?? 10;

        void Draw(float size)
        {
            foreach (Node child in thumb.GetChildren())
            {
                child.QueueFree();
            }

            UiPicture(thumb, topPiece, Vector2.Zero);
            TextureRect middle = UiPicture(thumb, middlePiece, new Vector2(0, capTop));
            middle.StretchMode = TextureRect.StretchModeEnum.Scale;
            middle.Size = new Vector2(middle.Size.X, Math.Max(0, size - capTop - capBottom));
            UiPicture(thumb, bottomPiece, new Vector2(0, size - capBottom));
            thumb.Size = new Vector2(30, size);
        }

        UiButton(bar, SystemInt(184, 30), Vector2.Zero, () => scroll.ScrollVertical = Math.Max(0, scroll.ScrollVertical - 120));
        UiButton(bar, SystemInt(185, 31), new Vector2(0, downArrowY), () => scroll.ScrollVertical += 120);

        float drawn = -1;
        void Sync()
        {
            if (!IsInstanceValid(scroll) || !IsInstanceValid(thumb))
            {
                return;
            }

            VScrollBar v = scroll.GetVScrollBar();
            double range = Math.Max(1, v.MaxValue - v.Page);
            float size = Mathf.Round((float)Math.Clamp(trackHeight * v.Page / Math.Max(1, v.MaxValue), capTop + capBottom + 10, trackHeight));
            if (size != drawn)
            {
                Draw(size);
                drawn = size;
            }

            thumb.Position = new Vector2(0, trackTop + (float)((trackHeight - size) * Math.Clamp(scroll.ScrollVertical / range, 0, 1)));
        }

        AttachRailDrag(rail, thumb, () => trackHeight - thumb.Size.Y, f =>
        {
            VScrollBar v = scroll.GetVScrollBar();
            scroll.ScrollVertical = (int)((v.MaxValue - v.Page) * f);
        }, _ => Sync());

        scroll.GetVScrollBar().ValueChanged += _ => Sync();
        scroll.GetVScrollBar().Changed += Sync;
        Callable.From(() =>
        {
            scroll.ScrollVertical = (int)scroll.GetVScrollBar().MaxValue;
            Sync();
        }).CallDeferred();
    }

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
    private sealed record ExtraGrid(int Columns, int Rows, Vector2 Origin, Vector2 Step)
    {
        public int PerPage => Columns * Rows;

        public Vector2 At(int i, bool columnFirst) => columnFirst
            ? Origin + new Vector2(i / Rows * Step.X, i % Rows * Step.Y)
            : Origin + new Vector2(i % Columns * Step.X, i / Columns * Step.Y);
    }

    private ExtraGrid OriginalGrid(int field, ExtraGrid fallback) => new(
        SystemInt(field, fallback.Columns), SystemInt(field + 1, fallback.Rows),
        new Vector2(SystemInt(field + 2, (int)fallback.Origin.X), SystemInt(field + 3, (int)fallback.Origin.Y)),
        new Vector2(SystemInt(field + 4, (int)fallback.Step.X), SystemInt(field + 5, (int)fallback.Step.Y)));

    private ExtraGrid ThumbnailGrid(int originalField)
    {
        // Fork: serie A, rejilla de system.dat (SE: CG 461, Replay 473 → 5x4 desde 12,64 cada 152x116).
        if (AExtras)
        {
            return AThumbGrid(originalField == 288 ? 473 : 461);
        }

        var s = new ExtraGrid(4, 3, new Vector2(40, 60), new Vector2(180, 160));
        return _originalGame ? OriginalGrid(originalField, new ExtraGrid(5, 4, new Vector2(12, 64), new Vector2(152, 116))) : s;
    }

    private ExtraGrid ListGrid(int originalField)
    {
        var s = new ExtraGrid(2, 13, new Vector2(25, 50), new Vector2(380, 39));
        return _originalGame ? OriginalGrid(originalField, new ExtraGrid(2, 12, new Vector2(20, 56), new Vector2(380, 39))) : s;
    }

    private void AddExtraBackground(Control menu)
    {
        // Fork: los modos extra de la serie A (standalone y SE) y de S usan visual_mode.png de System.pac.
        if (AExtras && _game?.LoadImage("visual_mode.png") is Image modeBackground)
        {
            menu.AddChild(new TextureRect { Texture = ImageTexture.CreateFromImage(modeBackground), Size = Screen, MouseFilter = MouseFilterEnum.Ignore });
            return;
        }

        // Fork: en Steam solo el modo música pone el cuarto (system.dat 265); CG, Replay y Eventos dejan
        // detrás el fondo del título (Momoyo).
        if (_originalGame && _extraMode != 2)
        {
            // Fork: Momoyo con el puño (hg010000.bmp de Visual.pac), el fondo de esos modos en Steam.
            if (_game?.LoadImage("hg010000.bmp") is Image momoyo)
            {
                menu.AddChild(new TextureRect { Texture = ImageTexture.CreateFromImage(momoyo), MouseFilter = MouseFilterEnum.Ignore });
            }

            return;
        }

        if (_originalGame && VisualImage(SystemInt(265, 725)) is Image picture)
        {
            menu.AddChild(new TextureRect { Texture = ImageTexture.CreateFromImage(picture), MouseFilter = MouseFilterEnum.Ignore });
            return;
        }

        menu.AddChild(new ColorRect { Size = Screen, Color = new Color(0.05f, 0.1f, 0.22f, 1), MouseFilter = MouseFilterEnum.Ignore });
    }
}
