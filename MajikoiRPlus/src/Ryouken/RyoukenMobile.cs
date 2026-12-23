using System;
using Godot;

namespace MajikoiRPlus.Ryouken;

public partial class RyoukenPlayer
{
    private Control? _touch, _touchBar;
    private TextureButton? _touchMenu;
    private ColorRect? _touchShade;
    private ColorRect _touchStory = null!;
    private readonly TextureButton[] _touchActions = new TextureButton[12];
    private bool _touchOpen;

    private Rect2 PlayArea()
    {
        var window = new Rect2(Vector2.Zero, Size);
        if (Desktop) return window;
        var area = window.Intersection((Rect2)DisplayServer.GetDisplaySafeArea());
        return area.HasArea() ? area : window;
    }

    private void MobileBack()
    {
        if (_pause != null) SetPaused(false);
        else if (_cancel.Count > 0) _cancel.Peek()();
        else if (_mode == Mode.Title)
        {
            if (!FinishIntro()) ExitFromTitle();
        }
        else if (_mode == Mode.Game)
        {
            if (_touchOpen) CloseTouchBar();
            else if (_hidden) ShowWindow();
            else if (_auto || _skip || _jump) StopModes();
            else OpenConfig();
        }
    }

    private static void FitTouch(Control control, float x, float y, float width, float height)
    {
        control.Position = new Vector2(x, y);
        control.Scale = new Vector2(width, height) / control.Size;
        if (control.GetChildCount() > 0 && control.GetChild(-1) is Label caption)
        {
            float factor = Math.Min(height * 0.6f / 38, width * 0.86f / Math.Max(151, caption.GetMinimumSize().X));
            caption.Scale = Vector2.One * factor / control.Scale;
            caption.Position = (control.Size - caption.Size * caption.Scale) / 2;
        }
    }

    private void BuildTouchBar(Action[] actions)
    {
        if (_touchBar != null)
        {
            _touch!.RemoveChild(_touchBar);
            _touchBar.QueueFree();
        }
        _touchBar = new Control { MouseFilter = MouseFilterEnum.Ignore, Visible = false };
        _touch!.AddChild(_touchBar);
        _touchOpen = false;
        _touchStory = new ColorRect { MouseFilter = MouseFilterEnum.Ignore, Visible = false };
        _touchBar.AddChild(_touchStory);
        _touchShade = new ColorRect { Color = new Color("052940bb") };
        _touchBar.AddChild(_touchShade);
        _touchShade.GuiInput += e =>
        {
            if (IsMouse(e, MouseButton.Left) && e.IsPressed()) CloseTouchBar();
        };
        _touchMenu = ConfigButton(_touchBar, _english ? "Menu" : "メニュー", 0, 0, 67, false, () =>
        {
            StopModes();
            _touchOpen = !_touchOpen;
            LayoutTouchBar();
        });
        string[] names = _english
            ? new[] { "Save", "Load", "Quick save", "Quick load", "Settings", "Previous", "History", "Auto", "Skip", "Next choice", "Replay", "Hide" }
            : new[] { "セーブ", "ロード", "Ｑセーブ", "Ｑロード", "設定", "前の選択肢", "履歴", "オート", "スキップ", "次の選択肢", "音声再生", "非表示" };
        int[] order = { 9, 10, 7, 8, 11, 2, 3, 4, 5, 6, 1, 12 };
        for (int i = 0; i < names.Length; i++)
        {
            int index = order[i];
            _touchActions[i] = ConfigButton(_touchBar, names[i], 0, 0, 98, false, () =>
            {
                CloseTouchBar();
                actions[index]();
            });
        }
        LayoutTouchBar();
    }

    private void CloseTouchBar()
    {
        if (!_touchOpen) return;
        _touchOpen = false;
        LayoutTouchBar();
    }

    private void RefreshTouchModes()
    {
        if (_touchBar == null) return;
        for (int i = 0; i < 4; i++) Dim(_touchActions[i], _replay != null);
        _touchActions[7].Modulate = _auto ? new Color("87ffdd") : Colors.White;
        _touchActions[8].Modulate = _skip ? new Color("87ffdd") : Colors.White;
        _touchActions[9].Modulate = _jump ? new Color("87ffdd") : Colors.White;
    }

    private void LayoutTouchBar()
    {
        if (_touchBar == null) return;
        Rect2 area = PlayArea();
        if (!area.HasArea()) return;
        float w = area.Size.X, h = area.Size.Y;
        float side = (w - _stage.Size.X * _stage.Scale.X) / 2;
        float below = (h - _stage.Size.Y * _stage.Scale.Y) / 2;
        bool wide = side >= h * 0.17f;
        bool tall = below >= w * 0.43f;
        bool reading = tall && _touchBar.Visible;
        _stage.Position = reading ? area.Position : area.GetCenter() - _stage.Size * _stage.Scale / 2;
        _touchStory.Visible = reading;
        _window.Visible = !reading;
        if (_shakadou) foreach (var part in new[] { _frame, _plateFrame, _plate }) part.SelfModulate = part.SelfModulate with { A = reading ? 0 : 1 };
        if (reading)
        {
            float zoom = w / 510;
            float top = _stage.Size.Y * _stage.Scale.Y;
            _touchStory.Position = new Vector2(0, top);
            _touchStory.Size = new Vector2(w, h - top - w * 0.44f) / zoom;
            _touchStory.Scale = Vector2.One * zoom;
            _touchStory.Color = new Color(_shakadou ? "5a1840" : "132e56").Darkened((100 - _sys.WindowAlpha) / 200f);
            if (_text.GetParent() != _touchStory)
            {
                _name.Reparent(_touchStory, false);
                _text.Reparent(_touchStory, false);
            }
            _name.Position = new Vector2(18, 8);
            if (_shakadou) _name.HorizontalAlignment = HorizontalAlignment.Left;
            _text.Position = new Vector2(18, 42);
            _text.Size = _touchStory.Size - new Vector2(36, 48);
        }
        else if (_text.GetParent() == _touchStory)
        {
            _name.Reparent(_ui, false);
            _text.Reparent(_ui, false);
            _ui.MoveChild(_name, _window.GetIndex() + (_shakadou ? 4 : 1));
            _ui.MoveChild(_text, _name.GetIndex() + 1);
            PlaceText();
        }
        if (_shakadou && _wasReading != reading)
        {
            _wasReading = reading;
            Callable.From(ShowChoices).CallDeferred();
        }
        bool compact = !wide && !tall;
        if (!compact) _touchOpen = false;
        _touchBar.Position = area.Position;
        _touchBar.Size = area.Size;
        _touchShade!.Size = area.Size;
        _touchShade.Visible = _touchOpen;
        _touchMenu!.Visible = compact;
        float unit = Math.Min(w, h);
        float gap = unit * 0.012f;
        FitTouch(_touchMenu, w - unit * 0.26f - gap, gap, unit * 0.26f, unit * 0.09f);
        for (int i = 0; i < _touchActions.Length; i++)
        {
            var button = _touchActions[i];
            button.Visible = !compact || _touchOpen;
            if (wide)
            {
                float width = Math.Min(side - gap * 2, h * 0.26f);
                float x = i < 6 ? side / 2 : w - side / 2;
                float height = h * 0.102f;
                FitTouch(button, x - width / 2, h * (0.062f + i % 6 * 0.155f), width, height);
            }
            else
            {
                float width = Math.Min(w / 3, unit * 0.48f);
                float height = width * 0.31f;
                float y = tall ? h - w * 0.22f : h / 2;
                if (tall) height = Math.Min(height, below / 4);
                FitTouch(button, (w - width * 3) / 2 + i % 3 * width + gap / 2,
                    y + (i / 3 - 2) * height + gap / 2, width - gap, height - gap);
            }
        }
    }

    private void ShowTouchConfig(Action back)
    {
        var owner = Screen(_screen, false);
        var root = new Control { MouseFilter = MouseFilterEnum.Stop };
        _touch!.AddChild(root);
        var background = _shakadou ? Backdrop(root, "sys/config/base", new Rect2(40, 90, 610, 360)) : Sprite(root, "sys/config/base", 0, 0);
        var extent = new Vector2(430, 836);
        bool upright = Upright;
        background.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;
        if (!_shakadou) background.StretchMode = TextureRect.StretchModeEnum.Tile;
        var scroll = new ScrollContainer
        {
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto,
            ScrollDeadzone = 12,
        };
        root.AddChild(scroll);
        var canvas = new Control { MouseFilter = MouseFilterEnum.Ignore };
        scroll.AddChild(canvas);
        var tabs = new TextureButton[4];
        TextureButton[] footer = null!;
        var columns = new Control[2];
        void Layout()
        {
            Rect2 safe = PlayArea();
            root.Size = Size;
            background.Size = Size;
            float w = safe.Size.X, h = safe.Size.Y;
            if (w <= 18 || h <= 0) return;
            bool portrait = h > w;
            if (_shakadou && portrait != upright)
            {
                Fill();
                return;
            }
            float bar = Math.Min(w * 0.074f, h * 0.115f);
            float gap = bar * 0.12f;
            int count = portrait ? 3 : 6;
            float bottom = safe.End.Y - bar * (6 / count);
            for (int i = 0; i < tabs.Length; i++)
                FitTouch(tabs[i], safe.Position.X + w / 4 * i + gap, safe.Position.Y + gap, w / 4 - gap * 2, bar - gap * 2);
            for (int i = 0; i < footer.Length; i++)
                FitTouch(footer[i], safe.Position.X + w / count * (i % count) + gap, bottom + bar * (i / count) + gap,
                    w / count - gap * 2, bar - gap * 2);
            scroll.Position = safe.Position + new Vector2(0, bar);
            scroll.Size = new Vector2(w, bottom - scroll.Position.Y);
            float zoom = (w - 2 * gap - 18) / extent.X;
            if (!_shakadou) zoom = Math.Min(zoom, h / 302);
            float x = (w - 18 - extent.X * zoom) / 2;
            canvas.CustomMinimumSize = new Vector2(1, extent.Y * zoom);
            for (int i = 0; i < columns.Length; i++)
            {
                columns[i].Scale = Vector2.One * zoom;
                columns[i].Position = new Vector2(x, i * 418 * zoom);
            }
        }
        void Fill()
        {
            int tab = Math.Clamp(_sys.ConfigPage, 0, 3);
            for (int i = 0; i < tabs.Length; i++) Select(tabs[i], i == tab);
            Clear(canvas);
            for (int i = 0; i < columns.Length; i++)
            {
                columns[i] = new Control { MouseFilter = MouseFilterEnum.Ignore };
                canvas.AddChild(columns[i]);
            }
            if (_shakadou)
            {
                upright = Upright;
                extent = ShakadouPage(columns[0], tab, !upright, back);
                ScrollThrough(canvas);
                scroll.ScrollVertical = 0;
                Layout();
                return;
            }
            var source = new Control { Size = _stage.Size };
            canvas.AddChild(source);
            FillConfigPage(source, tab, back);
            foreach (Control item in source.GetChildren())
            {
                int i = item.Position.X >= 480 ? 1 : 0;
                if (tab == 3 && item is not TextureRect { Texture: AtlasTexture })
                    item.Position += new Vector2(i == 0 ? -22 : 10, 0);
                item.Position -= new Vector2(i == 0 ? 53 : 480, 80);
                item.Reparent(columns[i], false);
                if (item is TextureButton button)
                {
                    bool slider = button.HasMeta("path") && button.GetMeta("path").AsString() == "sys/config/btn";
                    button.MouseFilter = slider ? MouseFilterEnum.Stop : MouseFilterEnum.Pass;
                    button.FocusMode = FocusModeEnum.None;
                }
            }
            canvas.RemoveChild(source);
            source.QueueFree();
            scroll.ScrollVertical = 0;
            Layout();
        }
        footer = ConfigNavigation(root, tabs, back, Fill);
        Fill();
        Resized += Layout;
        owner.TreeExiting += () =>
        {
            Resized -= Layout;
            _touch.RemoveChild(root);
            root.QueueFree();
        };
    }
}
