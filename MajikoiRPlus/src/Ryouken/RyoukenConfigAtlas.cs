using System;
using System.Linq;
using Godot;
using MajikoiRPlus.Game;
using MajikoiRPlus.Player;

namespace MajikoiRPlus.Ryouken;

public partial class RyoukenPlayer
{
    private readonly ColorRect _margin = new() { MouseFilter = MouseFilterEnum.Ignore };
    private readonly TextureRect _marginArt = new()
    {
        ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.Tile,
        MouseFilter = MouseFilterEnum.Ignore,
    };

    private void ApplyMargin()
    {
        _marginArt.Texture = _shakadou ? _sys.Wall < 2 ? Tex($"sys/wall{_sys.Wall}") : null : _sys.Wall == 0 ? Tex("sys/config/base") : null;
        _margin.Color = _sys.Wall == 1 && !_shakadou ? new Color("0a51ce") : Colors.Black;
    }

    private Action? _refreshDisplay;
    private readonly Font _configFont = FontFallback.Cjk(new SystemFont
    {
        FontNames = new[] { "Arial Narrow", "Yu Gothic UI", "Noto Sans CJK JP" }, FontWeight = 700,
    });
    private static bool Desktop => !OS.HasFeature("mobile");

    private void DrawConfigAtlas(Control page, int tab)
    {
        if (Tex($"sys/config/fore{tab}") is not Texture2D atlas) return;
        var scale = atlas.GetSize() / _stage.Size;
        void Slice(int x, int y, int w, int h, int? top = null, int? height = null, int? left = null)
        {
            var region = new Rect2(new Vector2(x, y) * scale, new Vector2(w, h) * scale);
            page.AddChild(new TextureRect
            {
                Texture = new AtlasTexture { Atlas = atlas, Region = region, FilterClip = true },
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                Position = new Vector2(left ?? x, top ?? y), Size = new Vector2(w, height ?? h),
                MouseFilter = MouseFilterEnum.Ignore,
            });
        }
        void Panels(int x, int width, params int[] edges)
        {
            for (int i = 1; i < edges.Length; i++)
                Slice(x, edges[i - 1], width, edges[i] - edges[i - 1]);
        }
        if (Desktop)
        {
            Slice(0, 0, Width, 80);
            Slice(0, 80, 53, 413);
            Slice(909, 80, 51, 413);
            Slice(0, 493, Width, 47);
        }
        switch (tab)
        {
            case 0:
                Panels(480, 429, 80, 140, 200, 260, 320, 380, 440, 493);
                Slice(53, 80, 427, 40);
                Slice(53, 120, 25, 178);
                Slice(465, 120, 15, 178);
                Slice(78, 120, 387, 12, 120, 178);
                Panels(53, 427, 298, 311, 360, 401, 445, 493);
                break;
            case 1:
                Panels(53, 427, 80, 149, 175, 226, 292, 318, 366, 444, 493);
                Panels(480, 429, 80, 174, 226, 325, 387, 411, 446, 493);
                break;
            case 2:
                Panels(53, 427, 80, 125, 206, 299, 393, 493);
                Panels(480, 429, 80, 125, 206, 299, 352, 389, 425, 493);
                break;
            case 3 when !Desktop:
                for (int i = 0; i < 2; i++)
                {
                    int x = 53 + 427 * i;
                    Slice(53, 80, 255, 45, left: x);
                    Slice(737, 80, 170, 45, left: x + 255);
                    Slice(53, 125, 24, 368, left: x);
                    Slice(99 + i * 395, 125, 376, 368, left: x + 24);
                    Slice(882, 125, 25, 368, left: x + 400);
                }
                break;
            case 3:
                foreach (int x in new[] { 53, 480 })
                    Panels(x, x == 53 ? 427 : 429, 80, 125, 210, 295, 380, 493);
                break;
        }
        if (tab != 0) return;
        string[] labels = _english
            ? new[] { "Screen Mode", "Window Size", "Aspect Ratio", "Offscreen Color", "Custom Cursor", "Language" }
            : new[] { "スクリーンモード", "ウィンドウサイズ", "画面比率", "画面外壁紙", "マウスカーソル", "言語" };
        foreach (int i in Desktop ? new[] { 0, 1, 2, 3, 4, 5 } : new[] { 5, 3 })
        {
            int y = Desktop ? 120 + i * 30 : i == 5 ? 147 : 222;
            Slice(78, 135, 11, 31, y, 28);
            Slice(230, 135, 235, 31, y, 28);
            Slice(89, 164, 141, 2, y + 26);
            var label = Text(page, labels[i], 90, y, Px(32, 38), new Color("219fb3"), Colors.White, font: _configFont, outlineSize: 4);
            label.AddThemeColorOverride("font_shadow_color", new Color("317283"));
            label.VerticalAlignment = VerticalAlignment.Center;
            label.Size = new Vector2(268, 56);
            label.Scale = new Vector2(Math.Min(0.5f, 134 / label.Size.X), 0.5f);
        }
    }

    private void ApplyDisplay(bool reset = false)
    {
        if (!Desktop || !IsInsideTree()) return;
        Window host = GetWindow();
        bool full = host.Mode is Window.ModeEnum.Fullscreen or Window.ModeEnum.ExclusiveFullscreen;
        if (full != _sys.Fullscreen)
            host.Mode = _sys.Fullscreen ? Window.ModeEnum.Fullscreen : Window.ModeEnum.Windowed;
        if (_sys.Fullscreen) return;
        Vector2I size = reset ? new(1280, 720) : new(_sys.WindowWidth, _sys.WindowHeight);
        if (size.X < 640 || size.Y < 360) return;
        Vector2I screen = DisplayServer.ScreenGetSize(host.CurrentScreen);
        if (size.X > screen.X || size.Y > screen.Y) size = size.Min(screen);
        if (host.Mode != Window.ModeEnum.Windowed) host.Mode = Window.ModeEnum.Windowed;
        Rect2I work = DisplayServer.ScreenGetUsableRect(host.CurrentScreen);
        host.Size = size;
        host.Position = work.Position + ((work.Size - size) / 2).Max(Vector2I.Zero);
    }

    private void DisplayRows(Control page, Action back)
    {
        const string folder = "sys/config/";
        if (Desktop)
        {
            var host = GetWindow();
            Vector2I WindowSize() => _sys.Fullscreen && _sys.WindowWidth > 0 && _sys.WindowHeight > 0
                ? new Vector2I(_sys.WindowWidth, _sys.WindowHeight) : host.Size;
            var modes = new TextureButton[2];
            var aspects = new TextureButton[2];
            TextureButton picker = null!;
            for (int i = 0; i < 2; i++)
            {
                int index = i;
                modes[i] = Button(page, folder + "screen" + i, 230 + 112 * i, 123, () =>
                {
                    SetFullscreen(index == 1);
                    modes[1 - index].GrabFocus();
                }, 4);
                aspects[i] = Button(page, folder + "aspect" + i, 230 + 112 * i, 183, () =>
                {
                    var current = WindowSize();
                    var size = ScenePlayer.WindowSizeChoices(host, true)
                        .Where(s => ScenePlayer.AspectName(s) == (index == 0 ? "16:9" : "4:3"))
                        .MinBy(s => (s - current).LengthSquared());
                    if (size != Vector2I.Zero) ChooseSize(size);
                    picker.GrabFocus();
                }, 4);
            }
            picker = ConfigButton(page, "", 230, 153, 219, false, () => ShowSizes(picker, WindowSize()));
            var caption = picker.GetChild<Label>(-1);
            void Refresh()
            {
                var size = WindowSize();
                if (size.X <= 0 || size.Y <= 0) return;
                caption.Text = SizeText(size) + "  ▼";
                _sys.Aspect = ScenePlayer.AspectName(size) switch { "16:9" => 0, "4:3" => 1, _ => -1 };
                for (int i = 0; i < 2; i++)
                {
                    Select(modes[i], _sys.Fullscreen == (i == 1));
                    Select(aspects[i], _sys.Aspect == i);
                }
            }
            _refreshDisplay = Refresh;
            host.SizeChanged += Refresh;
            picker.TreeExiting += () =>
            {
                host.SizeChanged -= Refresh;
                _refreshDisplay = null;
            };
            Refresh();
        }
        Radio(page, new[] { folder + "wall0", folder + "wall1", folder + "wall2" }, 230, Desktop ? 213 : 225, 82, () => _sys.Wall, v => { _sys.Wall = v; ApplyMargin(); });
        if (Desktop) Radio(page, new[] { folder + "cursor0", folder + "cursor1", folder + "cursor2" }, 230, 243, 82,
            () => _sys.Cursor, v => { _sys.Cursor = v; ApplyConfig(); });
        var english = ConfigButton(page, "English", 230, Desktop ? 273 : 150, 107, _english, () => ChangeLanguage(true, back));
        if (!_english && EnglishPatch() == null)
        {
            Dim(english);
            english.TooltipText = "英語パッチが見つかりません";
        }
        ConfigButton(page, "日本語", 342, Desktop ? 273 : 150, 107, !_english, () => ChangeLanguage(false, back));
    }

    private void ChangeLanguage(bool english, Action back)
    {
        var previous = _route;
        LoadLanguage(english);
        _sysTextures.Clear();
        _textures.Clear();
        _textureOrder.Clear();
        GameIdentity.PreferredLanguage = _english ? LanguagePacks.English : LanguagePacks.Japanese;
        Clear(_ui);
        BuildGameUi();
        if (_mode == Mode.Game)
        {
            _route.State = previous.State;
            _route.Replay = previous.Replay;
            foreach (var state in _history)
            {
                state.Key = previous.Key(state.Position);
                _route.Localize(state);
            }
            _route.State.Key = previous.Key(previous.State.Position);
            _route.Localize(_route.State);
            foreach (int i in new[] { 7, 8, 9, 10 }) Dim(_barButtons[i], _replay != null);
            Render(false);
        }
        ApplyConfig();
        PopCancel();
        ShowConfig(back);
    }

    private TextureButton ConfigButton(Control parent, string caption, int x, int y, int width, bool selected, Action click, int height = 22)
    {
        var button = new TextureButton
        {
            Position = new Vector2(x, y), Size = new Vector2(width, height),
            Disabled = selected, FocusMode = selected ? FocusModeEnum.None : FocusModeEnum.All,
        };
        parent.AddChild(button);
        var atlas = Tex("sys/config/onoff0");
        float high = _shakadou ? 28 : 22;
        AtlasTexture Part(int left, int length, int start, int span)
        {
            var slice = new AtlasTexture { Atlas = atlas, Region = new Rect2(left, 0, length, high), FilterClip = true };
            button.AddChild(new TextureRect
            {
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, MouseFilter = MouseFilterEnum.Ignore,
                Texture = slice, Position = new Vector2(start, 0), Size = new Vector2(span, height),
            });
            return slice;
        }
        var parts = new[] { Part(0, 14, 0, 14), Part(14, 4, 14, width - 28), Part(_shakadou ? 96 : 93, 14, width - 14, 14) };
        var label = Text(button, caption, 0, 0, 32, Colors.White, align: HorizontalAlignment.Center, font: _configFont);
        label.VerticalAlignment = VerticalAlignment.Center;
        label.Size = button.Size * 2;
        label.Scale = Vector2.One * 0.5f;
        void Paint()
        {
            int cell = selected ? 3 : button.ButtonPressed ? 2 : button.IsHovered() || button.HasFocus() ? 1 : 0;
            foreach (var part in parts)
            {
                Rect2 r = part.Region;
                part.Region = new Rect2(r.Position.X, cell * high, r.Size.X, high);
            }
            label.AddThemeColorOverride("font_color", cell switch
            {
                _ when _shakadou => MenuInk, 3 => Colors.White, 2 => new Color("f00078"), 1 => new Color("ed007a"), _ => new Color("009ee6"),
            });
        }
        button.MouseEntered += Paint;
        button.MouseExited += Paint;
        button.FocusEntered += Paint;
        button.FocusExited += Paint;
        button.ButtonDown += Paint;
        button.ButtonUp += Paint;
        button.Pressed += () => { Se("se/sysse_02.ogg"); click(); };
        Paint();
        return button;
    }

    private static string SizeText(Vector2I size) => $"{size.X}×{size.Y}   {ScenePlayer.AspectName(size)}";

    private void SetFullscreen(bool full)
    {
        if (!Desktop) return;
        if (full && GetWindow().Mode == Window.ModeEnum.Windowed)
        {
            _sys.WindowWidth = GetWindow().Size.X;
            _sys.WindowHeight = GetWindow().Size.Y;
        }
        _sys.Fullscreen = full;
        ApplyDisplay();
        _refreshDisplay?.Invoke();
        SaveSystem();
    }

    private void ChooseSize(Vector2I size)
    {
        _sys.WindowWidth = size.X;
        _sys.WindowHeight = size.Y;
        SetFullscreen(false);
    }

    private void ShowSizes(TextureButton picker, Vector2I current)
    {
        var sizes = ScenePlayer.WindowSizeChoices(GetWindow(), true);
        var shade = new ColorRect { Color = new Color(_shakadou ? "2d0a2644" : "001c3544"), Size = _stage.Size };
        _top.AddChild(shade);
        Vector2 at = _shakadou ? (_stage.GetGlobalTransform().AffineInverse() * picker.GetGlobalTransform()).Origin + new Vector2(-3, 30) : new Vector2(224, 176);
        var panel = new ColorRect
        {
            Position = at, Size = new Vector2(231, Math.Min(12, sizes.Length) * 25 + 8),
            Color = new Color(_shakadou ? "b83c8c" : "1386a0"),
        };
        shade.AddChild(panel);
        var scroll = new ScrollContainer
        {
            Position = new Vector2(3, 4), Size = panel.Size - new Vector2(6, 8),
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, FollowFocus = true,
        };
        panel.AddChild(scroll);
        var list = new Control { CustomMinimumSize = new Vector2(205, sizes.Length * 25) };
        scroll.AddChild(list);
        void Close()
        {
            PopCancel();
            _top.RemoveChild(shade);
            shade.QueueFree();
            if (IsInstanceValid(picker) && picker.IsInsideTree()) picker.GrabFocus();
        }
        PushCancel(Close);
        shade.GuiInput += e =>
        {
            if (e is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left }) Close();
        };
        var rows = new TextureButton[sizes.Length];
        for (int i = 0; i < sizes.Length; i++)
        {
            var size = sizes[i];
            var row = ConfigButton(list, SizeText(size), 0, i * 25, 205, false, () =>
            {
                Close();
                ChooseSize(size);
            });
            rows[i] = row;
            if (size == current) row.Modulate = new Color("a5fff5");
            row.FocusNeighborLeft = row.FocusNeighborRight = row.GetPath();
        }
        for (int i = 0; i < rows.Length; i++)
        {
            rows[i].FocusPrevious = rows[i].FocusNeighborTop = rows[Math.Max(0, i - 1)].GetPath();
            rows[i].FocusNext = rows[i].FocusNeighborBottom = rows[Math.Min(rows.Length - 1, i + 1)].GetPath();
        }
        rows[Math.Max(0, Array.IndexOf(sizes, current))].CallDeferred(Control.MethodName.GrabFocus);
    }
}
