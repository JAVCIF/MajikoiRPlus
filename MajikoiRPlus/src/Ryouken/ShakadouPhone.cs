using System;
using System.Linq;
using Godot;

namespace MajikoiRPlus.Ryouken;

public partial class RyoukenPlayer
{
    private bool Upright
    {
        get
        {
            var area = PlayArea();
            return _touch != null && area.Size.Y > area.Size.X;
        }
    }

    private TextureRect Backdrop(Control parent, string path, Rect2 region)
    {
        var rect = new TextureRect
        {
            Texture = Crop(path, region.Position.X, region.Position.Y, region.Size.X, region.Size.Y), MouseFilter = MouseFilterEnum.Ignore,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered,
        };
        parent.AddChild(rect);
        return rect;
    }

    private Control UprightLayer(Control owner, TextureRect? backdrop, Action<Control, float> place)
    {
        var root = new Control { MouseFilter = MouseFilterEnum.Stop };
        _touch!.AddChild(root);
        if (backdrop != null) root.AddChild(backdrop);
        var canvas = new Control { MouseFilter = MouseFilterEnum.Ignore };
        root.AddChild(canvas);
        void Layout()
        {
            var area = PlayArea();
            root.Visible = Upright;
            if (!root.Visible) return;
            root.Size = Size;
            if (backdrop != null) backdrop.Size = Size;
            float unit = area.Size.X / 450;
            canvas.Position = area.Position;
            canvas.Scale = Vector2.One * unit;
            canvas.Size = area.Size / unit;
            place(canvas, canvas.Size.Y);
        }
        Resized += Layout;
        Callable.From(() => { if (IsInstanceValid(root) && root.IsInsideTree()) Layout(); }).CallDeferred();
        owner.TreeExiting += () =>
        {
            Resized -= Layout;
            _touch.RemoveChild(root);
            root.QueueFree();
        };
        if (_sys.Effects[1])
        {
            root.Modulate = new Color(1, 1, 1, 0);
            root.CreateTween().TweenProperty(root, "modulate:a", 1f, 0.25);
        }
        return canvas;
    }

    private static TextureRect Fitted(Control parent, Texture2D? texture)
    {
        var rect = new TextureRect
        {
            Texture = texture, MouseFilter = MouseFilterEnum.Ignore,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
        };
        parent.AddChild(rect);
        return rect;
    }

    private static void At(Control control, float x, float y, float width, float height)
    {
        control.Position = new Vector2(x, y);
        control.Size = new Vector2(width, height);
    }

    private static void Fill(Control control, float x, float y, float width)
    {
        control.Position = new Vector2(x, y);
        control.Scale = Vector2.One * (width / control.Size.X);
    }

    private void UprightTitle(Control owner, (string Art, Action Click)[] list)
    {
        var backdrop = Backdrop(this, "sys/title/base", new Rect2(300, 20, 260, 500));
        RemoveChild(backdrop);
        TextureRect chara = null!, logo = null!;
        var buttons = new TextureButton[list.Length];
        var canvas = UprightLayer(owner, backdrop, (_, height) =>
        {
            float tall = height * 0.7f, step = Math.Min(62, height * 0.066f), width = step * 0.86f * 294 / 44;
            At(chara, 225 - tall * 264 / 507 / 2, height - tall, tall * 264 / 507, tall);
            float mark = Math.Min(290, height * 0.31f);
            At(logo, 0, height * 0.015f, 450, mark);
            for (int i = 0; i < buttons.Length; i++)
                Fill(buttons[i], 225 - width / 2, height - 14 - step * (buttons.Length - i), width);
        });
        chara = Fitted(canvas, Crop("sys/title/chara", 511, 33, 264, 507));
        logo = Fitted(canvas, Crop("sys/title/title_logo0", 134, 14, 354, 265));
        for (int i = 0; i < list.Length; i++) buttons[i] = TitleButton(canvas, list[i].Art, 0, 0, list[i].Click);
    }

    private TextureButton TitleButton(Control parent, string art, float x, float y, Action click)
    {
        var button = Button(parent, "sys/title/" + art, x, y, click, 3, art == "start" ? "4" : "2");
        if (_english) Caption(button, TitleText[art], new Rect2(44, 3, 220, 36), 22, true, Colors.White, new Color("0d1a45"));
        if (art == "continue" && !HasContinue) Dim(button);
        return button;
    }

    private static void ScrollThrough(Control root)
    {
        foreach (var button in root.FindChildren("*", nameof(TextureButton), true, false).OfType<TextureButton>())
        {
            bool slider = button.HasMeta("path") && button.GetMeta("path").AsString() == "sys/config/btn";
            button.MouseFilter = slider ? MouseFilterEnum.Stop : MouseFilterEnum.Pass;
            button.FocusMode = FocusModeEnum.None;
        }
    }

    private static ScrollContainer Scroller(Control parent, out Control content)
    {
        var scroll = new ScrollContainer
        {
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, VerticalScrollMode = ScrollContainer.ScrollMode.Auto, ScrollDeadzone = 12,
        };
        parent.AddChild(scroll);
        content = new Control { MouseFilter = MouseFilterEnum.Ignore };
        scroll.AddChild(content);
        return scroll;
    }

    private Action<bool> UprightSaves(Control owner, bool save, Action<int> turn, Action<int> open, Action<Control, int, float, float> card, Action[] footer, bool[] dimmed)
    {
        string basis = $"sys/save/base{(save ? 1 : 0)}";
        var backdrop = Backdrop(this, basis, new Rect2(40, 90, 610, 360));
        RemoveChild(backdrop);
        Control clock = null!;
        TextureRect heading = null!;
        ScrollContainer scroll = null!;
        var tabs = new TextureButton[14];
        var foot = new TextureButton[footer.Length];
        var canvas = UprightLayer(owner, backdrop, (_, height) =>
        {
            At(heading, 6, 6, 276, 44);
            clock.Position = new Vector2(288, 6);
            for (int i = 0; i < tabs.Length; i++) Fill(tabs[i], 4 + 31.6f * i, 58, 31);
            for (int i = 0; i < foot.Length; i++)
            {
                int cell = i < 3 ? i : i + 1;
                Fill(foot[i], 5 + 148 * (cell % 3), height - 84 + 42 * (cell / 3), 143);
            }
            At(scroll, 0, 96, 450, height - 184);
        });
        heading = Fitted(canvas, Crop(basis, 26, 18, 375, 60));
        heading.StretchMode = TextureRect.StretchModeEnum.Scale;
        clock = new Control { MouseFilter = MouseFilterEnum.Ignore };
        canvas.AddChild(clock);
        var plate = Fitted(clock, Crop(basis, 29, 482, 157, 45));
        At(plate, 0, 0, 157, 45);
        PlayTime(clock, 33, 18);
        for (int i = 0; i < 14; i++)
        {
            int index = i - 1;
            tabs[i] = i == 0 ? Button(canvas, "sys/save/prev", 0, 0, () => turn(-1)) : i == 13 ? Button(canvas, "sys/save/next", 0, 0, () => turn(1))
                : Button(canvas, $"sys/save/page{index}", 0, 0, () => open(index), 4);
            tabs[i].FocusMode = FocusModeEnum.None;
        }
        string[] art = { $"swap{(save ? 1 : 0)}", "config", "title", "exit", "back" };
        for (int i = 0; i < foot.Length; i++)
        {
            foot[i] = Button(canvas, "sys/save/" + art[i], 0, 0, footer[i], 3, i == 4 ? "3" : "2");
            if (dimmed[i]) Dim(foot[i]);
        }
        scroll = Scroller(canvas, out var content);
        content.CustomMinimumSize = new Vector2(1, 800);
        return changed =>
        {
            Clear(content);
            for (int i = 0; i < 12; i++) Select(tabs[i + 1], i == _sys.SavePage);
            for (int i = 0; i < 10; i++) card(content, i, 0, 80 * i);
            foreach (Control child in content.GetChildren())
            {
                child.Position *= 0.965f;
                child.Position += new Vector2(3, 0);
                child.Scale *= 0.965f;
            }
            content.CustomMinimumSize = new Vector2(1, 772);
            ScrollThrough(content);
            if (changed) scroll.ScrollVertical = 0;
        };
    }

    private void UprightBacklog(Control owner, Action close)
    {
        ScrollContainer scroll = null!;
        TextureButton back = null!;
        var shade = Backdrop(this, "sys/wall0", new Rect2(0, 0, 128, 128));
        RemoveChild(shade);
        shade.StretchMode = TextureRect.StretchModeEnum.Tile;
        shade.Texture = Tex("sys/wall0");
        shade.SelfModulate = new Color(0.32f, 0.2f, 0.32f);
        var canvas = UprightLayer(owner, shade, (_, height) =>
        {
            At(scroll, 0, 8, 450, height - 62);
            Fill(back, 153, height - 46, 143);
        });
        scroll = Scroller(canvas, out var content);
        back = Button(canvas, "sys/save/back", 0, 0, close, 3, "3");
        var history = _route.State.History;
        float y = 6;
        foreach (var line in history.Skip(Math.Max(0, history.Count - 100)))
        {
            if (line.Speaker.Length > 0)
            {
                var name = Text(content, line.Speaker, 56, y, 40, LineColor(line), Colors.Black, outlineSize: 8);
                name.Scale = Vector2.One * 0.5f;
                y += 26;
            }
            if (line.Voices.Length > 0) Button(content, "sys/backlog/voice", 16, y, () => Speak(line), 3, "");
            var text = Text(content, "", 56, y, 40, Colors.White, Colors.Black, outlineSize: 8);
            text.AutowrapMode = _english ? TextServer.AutowrapMode.WordSmart : TextServer.AutowrapMode.Arbitrary;
            text.Scale = Vector2.One * 0.5f;
            text.Size = new Vector2(740, 60);
            text.Text = line.Text;
            y += Math.Max(30, text.GetLineCount() * text.GetLineHeight() / 2f) + 18;
        }
        content.CustomMinimumSize = new Vector2(1, y);
        ScrollThrough(content);
        Callable.From(() => { if (IsInstanceValid(scroll)) scroll.ScrollVertical = (int)y; }).CallDeferred();
        GetTree().CreateTimer(0.05).Timeout += () => { if (IsInstanceValid(scroll)) scroll.ScrollVertical = (int)y; };
    }

    private Control? _uprightChoices;
    private bool _wasReading;

    private bool UprightChoices()
    {
        if (_uprightChoices != null && IsInstanceValid(_uprightChoices)) _uprightChoices.QueueFree();
        _uprightChoices = null;
        var choices = _route.State.Choices;
        if (!_shakadou || _touch == null || !_touchStory.Visible || choices.Count == 0 || choices.Any(c => c.Image.Length > 0)) return false;
        _uprightChoices = new Control { MouseFilter = MouseFilterEnum.Ignore };
        _touchStory.AddChild(_uprightChoices);
        for (int i = 0; i < choices.Count; i++)
        {
            int index = i;
            bool seen = _sys.Seen.Contains("choice:" + choices[i].Label);
            var button = new Button { FocusMode = FocusModeEnum.None, Size = new Vector2(327, 36), Scale = Vector2.One * 1.5f, Position = new Vector2(10, 60 + 84 * i) };
            foreach (var (state, cell) in new[] { ("normal", 0), ("hover", 0), ("pressed", 2), ("hover_pressed", 2) })
                button.AddThemeStyleboxOverride(state, new StyleBoxTexture
                {
                    Texture = Tex("sys/window/selectbar"), RegionRect = new Rect2(0, 36 * cell, 710, 36), TextureMarginLeft = 56, TextureMarginRight = 56,
                });
            button.Pressed += () =>
            {
                Se("se/sysse_02.ogg");
                Choose(index);
            };
            _uprightChoices.AddChild(button);
            Caption(button, choices[i].Text, new Rect2(56, 3, 215, 28), 15, true, seen ? new Color(1f, 0.92f, 0.3f) : Colors.White, Colors.Black);
        }
        return true;
    }
}
