using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Godot;
using MajikoiRPlus.Game;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private const int ConfigWindowSize = 900002;
    private const int WindowSizeBandAt = 110;
    private const int WindowSizeRowHeight = 20;
    private const int A1WindowSizeFirst = 92;
    private const int A1WindowSizeLast = 96;
    private const float WindowSizeLeft = 321;

    private static readonly Vector2I DefaultWindowSize = new(800, 600);

    private static readonly Vector2I[] WindowSizes =
    {
        new(640, 480), new(800, 600), new(1024, 768), new(1280, 720), new(1280, 800), new(1280, 960),
        new(1366, 768), new(1440, 900), new(1600, 900), new(1600, 1200), new(1680, 1050), new(1920, 1080),
        new(1920, 1200), new(1920, 1440), new(2560, 1080), new(2560, 1440), new(2560, 1600), new(3440, 1440),
        new(2880, 2160), new(3840, 2160),
    };

    private Vector2I _windowSizeShown;

    private static bool WindowSizeAvailable => !OS.HasFeature("mobile");

    private Vector2I? ChosenWindowSize
    {
        get
        {
            if (_system.Config.TryGetValue(ConfigWindowSize, out int packed) && packed > 0)
            {
                return packed >= 10000 ? new Vector2I(packed / 10000, packed % 10000) : new Vector2I(packed, packed * 3 / 4);
            }

            if (_a1Game)
            {
                int row = ConfigValue(A1ConfigRow + A1WindowSizeFirst, -1) - A1ConfigRow;
                if (row >= A1WindowSizeFirst && row <= A1WindowSizeLast)
                {
                    int width = new[] { 640, 800, 1024, 1280, 1600 }[row - A1WindowSizeFirst];
                    return new Vector2I(width, width * 3 / 4);
                }
            }

            return null;
        }
    }

    internal static string AspectName(Vector2I size)
    {
        float ratio = (float)size.X / size.Y;
        foreach (var (w, h) in new[] { (4, 3), (16, 9), (16, 10), (21, 9), (32, 9) })
        {
            if (Math.Abs(ratio - (float)w / h) < (w == 21 ? 0.07f : 0.01f))
                return $"{w}:{h}";
        }

        int a = size.X, b = size.Y;
        while (b != 0) (a, b) = (b, a % b);
        return $"{size.X / a}:{size.Y / a}";
    }

    private static class WindowsModes
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct MonitorInfo
        {
            public int Size;
            public Rect2I Monitor, Work;
            public int Flags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Device;
        }

        [StructLayout(LayoutKind.Explicit, Size = 220)]
        private struct DisplayMode
        {
            [FieldOffset(68)] public ushort Size;
            [FieldOffset(172)] public int Width;
            [FieldOffset(176)] public int Height;
        }

        [DllImport("user32.dll")]
        private static extern IntPtr MonitorFromPoint(Vector2I point, uint flags);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        private static extern bool GetMonitorInfoW(IntPtr monitor, ref MonitorInfo info);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        private static extern bool EnumDisplaySettingsW(string device, int index, ref DisplayMode mode);

        public static IEnumerable<Vector2I> ForScreen(Vector2I centre)
        {
            var info = new MonitorInfo { Size = Marshal.SizeOf<MonitorInfo>() };
            if (!GetMonitorInfoW(MonitorFromPoint(centre, 0), ref info)) yield break;
            var mode = new DisplayMode { Size = (ushort)Marshal.SizeOf<DisplayMode>() };
            for (int i = 0; EnumDisplaySettingsW(info.Device, i, ref mode); i++)
                yield return new Vector2I(mode.Width, mode.Height);
        }
    }

    internal static Vector2I[] WindowSizeChoices(Window host, bool widescreen = false)
    {
        int monitor = host.CurrentScreen;
        Vector2I screen = DisplayServer.ScreenGetSize(monitor);
        if (screen.X <= 0 || screen.Y <= 0) screen = DefaultWindowSize;
        var choices = new HashSet<Vector2I>(WindowSizes) { screen };
        if (widescreen) choices.UnionWith(new Vector2I[] { new(640, 360), new(960, 540) });
        if (OperatingSystem.IsWindows())
            choices.UnionWith(WindowsModes.ForScreen(DisplayServer.ScreenGetPosition(monitor) + screen / 2));
        choices.RemoveWhere(size => size.X > screen.X || size.Y > screen.Y || size.X < 640 || size.Y < (widescreen ? 360 : 480));
        if (choices.Count == 0) choices.Add(screen);
        var sorted = new List<Vector2I>(choices);
        sorted.Sort((a, b) => a.X != b.X ? a.X.CompareTo(b.X) : a.Y.CompareTo(b.Y));
        return sorted.ToArray();
    }

    private void ApplyWindowSize(Window host)
    {
        if (!WindowSizeAvailable || ChosenWindowSize is not Vector2I size || size == _windowSizeShown || host.Mode != Window.ModeEnum.Windowed)
        {
            return;
        }

        _windowSizeShown = size;
        Rect2I usable = DisplayServer.ScreenGetUsableRect(host.CurrentScreen);
        host.Size = size;
        host.Position = new Vector2I(
            usable.Position.X + Math.Max(0, (usable.Size.X - size.X) / 2),
            usable.Position.Y + Math.Max(0, (usable.Size.Y - size.Y) / 2));
    }

    private void ChooseWindowSize(Vector2I size, Action refresh)
    {
        _system.Config[ConfigWindowSize] = size.X * 10000 + size.Y;
        MarkSystemDirty();
        _windowSizeShown = default;
        ApplyWindowSize(GetWindow());
        Callable.From(refresh).CallDeferred();
    }

    private static float InsertConfigBand(Control parent, TextureRect picture, float pictureTop,
        int at = WindowSizeBandAt, int rowHeight = WindowSizeRowHeight, int rows = 1, int labelLeft = 60)
    {
        if (picture.Texture is not Texture2D atlas || at > atlas.GetHeight() || at < rowHeight || atlas.GetWidth() < 610)
        {
            return 0;
        }

        int width = atlas.GetWidth();
        int height = atlas.GetHeight();
        int added = rowHeight * rows;
        picture.Texture = null;
        picture.Size = new Vector2(width, height + added);
        picture.Draw += () =>
        {
            void Slice(int x, int y, int w, int h, int left, int top) =>
                picture.DrawTextureRectRegion(atlas, new Rect2(left, top, w, h), new Rect2(x, y, w, h));

            Slice(0, 0, width, at, 0, 0);
            for (int y = at; y < at + added; y += rowHeight)
            {
                Slice(0, at - rowHeight, labelLeft, rowHeight, 0, y);
                Slice(labelLeft + 300, at - rowHeight, 310 - labelLeft, rowHeight - 1, labelLeft, y);
                Slice(labelLeft, at - 1, 310 - labelLeft, 1, labelLeft, y + rowHeight - 1);
                Slice(310, at - rowHeight, width - 310, rowHeight, 310, y);
            }
            Slice(0, at, width, height - at, 0, at + added);
        };

        float top = pictureTop + at;
        foreach (Node child in parent.GetChildren())
        {
            if (child is Control control && control != picture && control.Position.Y >= top - 4)
            {
                control.Position += new Vector2(0, added);
            }
        }

        return added;
    }

    // Fork: modo del Majikoi original. Moderno (por defecto) = las mejoras de upstream (nombre en el cuadro,
    // "Skip the prologue?" junto a las opciones, tamaño de texto…). Clásico = 1 a 1 como Steam: sin nombre,
    // el cuadro se cierra antes de las opciones (centradas hacia y=282, texto a la izquierda) y texto a 22 px.
    private const int ConfigOgStyle = 900010;

    private bool OgClassic => _originalGame && _system.Config.TryGetValue(ConfigOgStyle, out int style) && style == 1;

    private float AddOriginalWindowSizeRow(Control sheet, TextureRect page, float pageTop, Action refresh)
    {
        bool styleRow = !DramaCdConfig;
        int rows = (WindowSizeAvailable ? 1 : 0) + (styleRow ? 1 : 0);
        if (rows == 0)
        {
            return 0;
        }

        float added = InsertConfigBand(sheet, page, pageTop, rows: rows);
        if (added == 0)
        {
            return 0;
        }

        bool japanese = _system.Language == LanguagePacks.Japanese;
        float rowY = pageTop + WindowSizeBandAt + WindowSizeRowHeight / 2f;
        if (styleRow)
        {
            AddOriginalStyleRow(sheet, WindowSizeAvailable ? rowY + WindowSizeRowHeight : rowY, refresh);
        }

        if (!WindowSizeAvailable)
        {
            return added;
        }

        var label = new Label
        {
            Text = japanese ? "ウィンドウサイズ" : "Window size",
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center,
            Position = new Vector2(96, rowY - 12),
            Size = new Vector2(194, 22),
            MouseFilter = MouseFilterEnum.Ignore,
        };
        label.AddThemeFontOverride("font", japanese ? JapaneseUiFont : OgLabelFont);
        label.AddThemeFontSizeOverride("font_size", japanese ? 13 : 16);
        label.AddThemeColorOverride("font_color", new Color(0.97f, 0.95f, 0.87f));
        label.AddThemeColorOverride("font_outline_color", new Color(0.1f, 0.1f, 0.09f));
        label.AddThemeConstantOverride("outline_size", 3);
        sheet.AddChild(label);

        AddWindowSizeSelector(sheet, rowY, 186, 187, OgButtonFont, 12,
            new Color(0.05f, 0.24f, 0.23f), new Color(0.66f, 0.86f, 0.8f), refresh);
        return added;
    }

    private void AddOriginalStyleRow(Control sheet, float rowY, Action refresh)
    {
        string language = _system.Language;
        string Text(string ja, string en, string es) =>
            language == LanguagePacks.Japanese ? ja : language == LanguagePacks.Spanish ? es : en;
        bool japanese = language == LanguagePacks.Japanese;
        var label = new Label
        {
            Text = Text("表示モード", "Display style", "Estilo"),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center,
            Position = new Vector2(96, rowY - 12),
            Size = new Vector2(194, 22),
            MouseFilter = MouseFilterEnum.Ignore,
        };
        label.AddThemeFontOverride("font", japanese ? JapaneseUiFont : OgLabelFont);
        label.AddThemeFontSizeOverride("font_size", japanese ? 13 : 16);
        label.AddThemeColorOverride("font_color", new Color(0.97f, 0.95f, 0.87f));
        label.AddThemeColorOverride("font_outline_color", new Color(0.1f, 0.1f, 0.09f));
        label.AddThemeConstantOverride("outline_size", 3);
        sheet.AddChild(label);

        string tip = Text("クラシック：Steam版と同じ表示　モダン：ランチャーの改良つき",
            "Classic: exactly like the Steam release. Modern: with the launcher's improvements.",
            "Clásico: igual que la versión de Steam. Moderno: con las mejoras del launcher.");
        bool classic = OgClassic;
        void Choose(bool wanted)
        {
            if (wanted == OgClassic)
            {
                return;
            }

            _system.Config[ConfigOgStyle] = wanted ? 1 : 0;
            MarkSystemDirty();
            ApplyTextSize();
            Callable.From(refresh).CallDeferred();
        }

        WindowSizeBox(sheet, Text("クラシック", "Classic", "Clásico"), WindowSizeLeft, 100, rowY, classic ? 186 : 187,
            OgButtonFont, 12, classic ? new Color(0.05f, 0.24f, 0.23f) : new Color(0.66f, 0.86f, 0.8f), tip, _ => Choose(true));
        WindowSizeBox(sheet, Text("モダン", "Modern", "Moderno"), WindowSizeLeft + 104, 100, rowY, classic ? 187 : 186,
            OgButtonFont, 12, classic ? new Color(0.66f, 0.86f, 0.8f) : new Color(0.05f, 0.24f, 0.23f), tip, _ => Choose(false));
    }

    private float AddWindowSizeRowS(Control page, TextureRect background, Action refresh)
    {
        if (!WindowSizeAvailable)
        {
            return 0;
        }

        if (_a1Game)
        {
            AddWindowSizeSelector(page, 120, 199, 200, LatinUiFont, 12,
                new Color(0.08f, 0.08f, 0.08f), new Color(0.42f, 0.4f, 0.36f), refresh);
            return 0;
        }

        float added = InsertConfigBand(page, background, background.Position.Y);
        if (added == 0)
        {
            return 0;
        }

        float rowY = background.Position.Y + WindowSizeBandAt + WindowSizeRowHeight / 2f;
        bool japanese = _system.Language == LanguagePacks.Japanese;
        var navy = new Color(29 / 255f, 49 / 255f, 92 / 255f);
        var label = new Label
        {
            Text = japanese ? "ウィンドウサイズ" : "Window size",
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center,
            Position = new Vector2(96, rowY - 11),
            Size = new Vector2(201, 20),
            MouseFilter = MouseFilterEnum.Ignore,
        };
        label.AddThemeFontOverride("font", japanese ? JapaneseUiFont : LatinUiFont);
        label.AddThemeFontSizeOverride("font_size", japanese ? 14 : 16);
        label.AddThemeColorOverride("font_color", japanese ? navy : Colors.White);
        label.AddThemeColorOverride("font_outline_color", japanese ? Colors.White : navy);
        label.AddThemeConstantOverride("outline_size", japanese ? 3 : 4);
        page.AddChild(label);

        AddWindowSizeSelector(page, rowY, 199, 200, LatinUiFont, 12,
            Colors.White, new Color(0.8f, 0.84f, 0.9f), refresh);
        return added;
    }

    private void AddWindowSizeSelector(Control parent, float centreY, int litAnimation, int offAnimation, Font font, int fontSize,
        Color litText, Color offText, Action refresh)
    {
        var host = GetWindow();
        Vector2I current = ChosenWindowSize ?? (host.Mode == Window.ModeEnum.Windowed ? host.Size : DefaultWindowSize);
        string tip = MobileText("Change the size of the game window", "ゲーム画面のウィンドウサイズを変更します");

        void Step(int direction)
        {
            var sizes = WindowSizeChoices(GetWindow());
            int index = Array.IndexOf(sizes, current);
            if (index < 0) index = direction > 0 ? -1 : 0;
            ChooseWindowSize(sizes[(index + direction + sizes.Length) % sizes.Length], refresh);
        }

        float x = WindowSizeLeft;
        WindowSizeBox(parent, "◄", x, 30, centreY, offAnimation, font, fontSize, offText, tip, _ => Step(-1));
        x += 34;
        var selector = WindowSizeBox(parent, $"{current.X}x{current.Y}  {AspectName(current)}", x, 140, centreY,
            litAnimation, font, fontSize, litText, tip, box => OpenSizeDropdown(box, current, font, refresh));
        selector.Name = "WindowSize";
        selector.AddChild(new Polygon2D
        {
            Polygon = new Vector2[] { new(-3, -2), new(3, -2), new(0, 2) },
            Position = new Vector2(129, selector.Size.Y / 2),
            Color = litText,
        });
        x += 144;
        WindowSizeBox(parent, "►", x, 30, centreY, offAnimation, font, fontSize, offText, tip, _ => Step(1));
    }

    private Control? _sizeDropdown;
    private Action<int>? _moveSize;
    private Action? _acceptSize;

    private void CloseSizeDropdown()
    {
        if (PadMenu.Alive(_sizeDropdown)) _sizeDropdown!.QueueFree();
        _sizeDropdown = null;
        _moveSize = null;
        _acceptSize = null;
    }

    private void OpenSizeDropdown(Control anchor, Vector2I current, Font font, Action refresh)
    {
        if (_menu == null || _sizeDropdown != null) return;
        var host = GetWindow();
        var sizes = WindowSizeChoices(host);
        Vector2I desktop = DisplayServer.ScreenGetSize(host.CurrentScreen);
        int index = Math.Max(0, Array.IndexOf(sizes, current));
        const int rowHeight = 23, width = 208;
        int height = Math.Min(10, sizes.Length) * rowHeight + 8;
        Vector2 at = _menu.GetGlobalTransform().AffineInverse() * anchor.GlobalPosition;
        float top = at.Y + anchor.Size.Y + 2;
        if (top + height > Screen.Y) top = at.Y - height - 2;
        var overlay = new Control { Size = Screen, ZIndex = 200, MouseFilter = MouseFilterEnum.Stop };
        _menu.AddChild(overlay);
        _sizeDropdown = overlay;
        overlay.GuiInput += input =>
        {
            if (input is InputEventMouseButton { Pressed: true } click)
            {
                overlay.AcceptEvent();
                if (click.ButtonIndex is MouseButton.Left or MouseButton.Right) CloseSizeDropdown();
            }
        };

        Color ink = new(_originalGame ? "123e40" : _a1Game ? "473826" : "1b365c");
        Color paper = new(_originalGame ? "f4fff9" : _a1Game ? "fffbef" : "f3faff");
        Color accent = new(_originalGame ? "98e2d3" : _a1Game ? "efd4a0" : "addaff");
        var panel = new PanelContainer
        {
            Position = new Vector2(at.X - (width - anchor.Size.X) / 2, top).Round(),
            Size = new Vector2(width, height),
        };
        var frame = new StyleBoxFlat
        {
            BgColor = paper, BorderColor = ink, ShadowSize = 5, ShadowOffset = new Vector2(1, 3),
            ShadowColor = new Color(0, 0, 0, 0.36f),
        };
        frame.SetBorderWidthAll(1);
        frame.SetCornerRadiusAll(6);
        frame.SetContentMarginAll(4);
        panel.AddThemeStyleboxOverride("panel", frame);
        overlay.AddChild(panel);
        var scroll = new ScrollContainer { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        panel.AddChild(scroll);
        var bar = scroll.GetVScrollBar();
        var track = new StyleBoxFlat { BgColor = ink with { A = 0.10f } };
        track.SetCornerRadiusAll(4);
        track.ContentMarginLeft = 8;
        bar.AddThemeStyleboxOverride("scroll", track);
        var grip = new StyleBoxFlat { BgColor = ink with { A = 0.62f } };
        grip.SetCornerRadiusAll(4);
        foreach (string style in new[] { "grabber", "grabber_highlight", "grabber_pressed" })
            bar.AddThemeStyleboxOverride(style, grip);
        var list = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        list.AddThemeConstantOverride("separation", 0);
        scroll.AddChild(list);
        var rows = new Panel[sizes.Length];
        var focus = new StyleBoxFlat { BgColor = accent };
        focus.SetCornerRadiusAll(4);
        var clear = new StyleBoxEmpty();
        void Highlight(int next)
        {
            rows[index].AddThemeStyleboxOverride("panel", clear);
            index = next;
            rows[index].AddThemeStyleboxOverride("panel", focus);
        }

        void SelectSize()
        {
            CloseSizeDropdown();
            if (current != sizes[index]) ChooseWindowSize(sizes[index], refresh);
        }

        for (int i = 0; i < sizes.Length; i++)
        {
            int n = i;
            Vector2I size = sizes[i];
            var row = new Panel { CustomMinimumSize = new Vector2(0, rowHeight), MouseFilter = MouseFilterEnum.Pass };
            rows[i] = row;
            row.AddThemeStyleboxOverride("panel", clear);
            list.AddChild(row);
            void TextAt(string text, int left, int points, Color colour)
            {
                var label = new Label
                {
                    Text = text, Position = new Vector2(left, 0), Size = new Vector2(0, rowHeight),
                    VerticalAlignment = VerticalAlignment.Center, MouseFilter = MouseFilterEnum.Ignore,
                };
                label.AddThemeFontOverride("font", font);
                label.AddThemeFontSizeOverride("font_size", points);
                label.AddThemeColorOverride("font_color", colour);
                row.AddChild(label);
            }

            TextAt($"{size.X}x{size.Y}", 18, 12, ink);
            TextAt(AspectName(size), 98, 11, ink);
            if (size == desktop) TextAt(MobileText("Desktop", "画面"), 142, 9, ink);
            if (size == current)
                row.AddChild(new Polygon2D { Color = ink, Position = new Vector2(9, 11),
                    Polygon = new Vector2[] { new(-3, -4), new(3, 0), new(-3, 4) } });
            row.GuiInput += input =>
            {
                if (input is InputEventMouseMotion { Relative: var motion } && motion != Vector2.Zero) Highlight(n);
                if (input is InputEventMouseButton { Pressed: true } click && click.ButtonIndex is MouseButton.Left or MouseButton.Right)
                {
                    row.AcceptEvent();
                    if (click.ButtonIndex == MouseButton.Right) CloseSizeDropdown();
                    else { Highlight(n); SelectSize(); }
                }
            };
        }

        Highlight(index);
        _moveSize = delta =>
        {
            Highlight(Math.Clamp(index + delta, 0, sizes.Length - 1));
            scroll.EnsureControlVisible(rows[index]);
        };
        _acceptSize = SelectSize;
        scroll.SetDeferred(ScrollContainer.PropertyName.ScrollVertical, Math.Max(0, index - 4) * rowHeight);
    }

    private NinePatchRect WindowSizeBox(Control parent, string text, float left, float width, float centreY, int animation, Font font, int fontSize,
        Color colour, string tooltip, Action<NinePatchRect> onPress)
    {
        Texture2D? art = BlankButton(animation);
        float height = art?.GetHeight() ?? 18;
        var box = new NinePatchRect
        {
            Texture = art,
            PatchMarginLeft = 9,
            PatchMarginRight = 9,
            Position = new Vector2(left, centreY - height / 2),
            Size = new Vector2(width, height),
            MouseFilter = MouseFilterEnum.Stop,
            TooltipText = tooltip,
        };
        parent.AddChild(box);

        var caption = new Label
        {
            Text = text,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Position = new Vector2(0, -2),
            Size = box.Size,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        caption.AddThemeFontOverride("font", font);
        caption.AddThemeFontSizeOverride("font_size", fontSize);
        caption.AddThemeColorOverride("font_color", colour);
        box.AddChild(caption);

        box.MouseEntered += () => box.SelfModulate = new Color(1.25f, 1.25f, 1.25f);
        box.MouseExited += () => box.SelfModulate = Colors.White;
        box.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
            {
                box.AcceptEvent();
                onPress(box);
            }
        };
        return box;
    }
}
