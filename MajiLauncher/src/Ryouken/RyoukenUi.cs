using System;
using System.Linq;
using Godot;

namespace MajiRemake.Ryouken;

public partial class RyoukenPlayer
{
    private static void Clear(Control root)
    {
        foreach (var child in root.GetChildren())
        {
            root.RemoveChild(child);
            child.QueueFree();
        }
    }

    /// <summary>One cell of an engine sprite: sp's cell argument stacks n+1 frames vertically.</summary>
    private Texture2D? Cell(string path, int cells, int index)
    {
        var texture = Tex(path);
        if (texture == null || cells <= 1) return texture;
        Vector2 size = texture.GetSize();
        float h = Mathf.Floor(size.Y / cells);
        return new AtlasTexture { Atlas = texture, Region = new Rect2(0, h * Math.Min(index, cells - 1), size.X, h) };
    }

    private TextureRect Sprite(Control parent, string path, float x, float y, bool center = false, int cells = 1, int cell = 0)
    {
        var texture = Cell(path, cells, cell);
        var rect = new TextureRect { Texture = texture, MouseFilter = MouseFilterEnum.Ignore };
        Vector2 size = texture?.GetSize() ?? Vector2.Zero;
        rect.Position = center ? new Vector2(x, y) - size / 2 : new Vector2(x, y);
        rect.Size = size;
        parent.AddChild(rect);
        return rect;
    }

    /// <summary>
    /// loadButton + actionButton: cell 0 normal, 1 hover (with the 0x404040 flash and sysse_01), 2 pressed,
    /// 3 the current page. Clicking plays sysse_0{se}.
    /// </summary>
    private TextureButton Button(Control parent, string path, float x, float y, Action? click, int cells = 3, string se = "2")
    {
        var button = new TextureButton
        {
            Position = new Vector2(x, y), FocusMode = FocusModeEnum.All, IgnoreTextureSize = true,
            StretchMode = TextureButton.StretchModeEnum.Scale,
        };
        SetButtonArt(button, path, cells);
        Tween? pulse = null;
        void Enter()
        {
            if (button.Disabled) return;
            Se("se/sysse_01.ogg");
            button.TextureNormal = (Texture2D?)button.GetMeta("hover");
            pulse?.Kill();
            if (!_sys.Effects[1]) return;
            pulse = button.CreateTween().SetLoops();
            button.Modulate = new Color(1.25f, 1.25f, 1.25f);
            pulse.TweenProperty(button, "modulate", Colors.White, 0.5);
            pulse.TweenProperty(button, "modulate", new Color(1.25f, 1.25f, 1.25f), 0.5);
        }
        void Leave()
        {
            if (button.HasFocus() && button.IsHovered()) return;
            pulse?.Kill();
            pulse = null;
            button.Modulate = Colors.White;
            if (!button.Disabled) button.TextureNormal = (Texture2D?)button.GetMeta("normal");
        }
        button.MouseEntered += () => { if (!button.HasFocus()) Enter(); };
        button.MouseExited += Leave;
        button.FocusEntered += () => { if (!button.IsHovered()) Enter(); };
        button.FocusExited += Leave;
        button.Pressed += () =>
        {
            if (se.Length > 0) Se($"se/sysse_0{se}.ogg");
            pulse?.Kill();
            button.Modulate = Colors.White;
            click?.Invoke();
        };
        parent.AddChild(button);
        return button;
    }

    private void SetButtonArt(TextureButton button, string path, int cells = 3)
    {
        var normal = Cell(path, cells, 0);
        var hover = Cell(path, cells, 1);
        button.SetMeta("normal", normal);
        button.SetMeta("hover", hover);
        button.SetMeta("path", path);
        button.SetMeta("cells", cells);
        button.TextureNormal = button.IsHovered() || button.HasFocus() ? hover : normal;
        button.TextureHover = hover;
        button.TexturePressed = Cell(path, cells, 2);
        button.TextureDisabled = normal;
        button.Size = normal?.GetSize() ?? Vector2.Zero;
    }

    /// <summary>sp_l n,3: the selected tab, drawn with its last cell and not clickable.</summary>
    private void Select(TextureButton button, bool selected)
    {
        string path = (string)button.GetMeta("path");
        int cells = (int)button.GetMeta("cells");
        button.Disabled = selected;
        button.TextureDisabled = selected ? Cell(path, cells, cells - 1) : Cell(path, cells, 0);
        button.FocusMode = selected ? FocusModeEnum.None : FocusModeEnum.All;
        if (!selected) button.TextureNormal = (Texture2D?)button.GetMeta("normal");
    }

    /// <summary>A disabled engine button: sp_a 128 and no setBtn.</summary>
    private static void Dim(TextureButton button, bool dim = true)
    {
        button.Disabled = dim;
        button.SelfModulate = dim ? new Color(1, 1, 1, 0.5f) : Colors.White;
        button.FocusMode = dim ? FocusModeEnum.None : FocusModeEnum.All;
    }

    /// <summary>sys/config/check0/1: a check box whose art flips with the value.</summary>
    private TextureButton Check(Control parent, float x, float y, Func<bool> get, Action<bool> set, string folder = "sys/config/check")
    {
        TextureButton button = null!;
        button = Button(parent, folder + (get() ? 1 : 0), x, y, () =>
        {
            set(!get());
            SetButtonArt(button, folder + (get() ? 1 : 0));
        });
        return button;
    }

    /// <summary>Two or three exclusive choices (screen0/1, already0/1, onoff0/1 ...): the chosen one keeps its last cell.</summary>
    private void Radio(Control parent, string[] paths, float x, float y, float step, Func<int> get, Action<int> set)
    {
        var buttons = new TextureButton[paths.Length];
        void Refresh()
        {
            for (int i = 0; i < buttons.Length; i++) Select(buttons[i], get() == i);
        }
        for (int i = 0; i < paths.Length; i++)
        {
            int index = i;
            buttons[i] = Button(parent, paths[i], x + step * i, y, () => { set(index); Refresh(); }, 4);
        }
        Refresh();
    }

    /// <summary>
    /// loadSlider: a bar with a knob (sys/config/btn) that moves across it, 0-100. Dragging, clicking the bar,
    /// the wheel and left/right on a focused knob all move it.
    /// </summary>
    private TextureButton Slider(Control parent, string folder, string knob, string bar, float x, float y, Func<int> get, Action<int> set, int max = 100)
    {
        var barRect = Sprite(parent, folder + bar, x, y);
        barRect.MouseFilter = MouseFilterEnum.Stop;
        TextureButton thumb = Button(parent, folder + knob, x, y, null, 3, "");
        Vector2 barSize = barRect.Size, knobSize = thumb.Size;
        float range = Math.Max(1, barSize.X - knobSize.X);
        void Place() => thumb.Position = new Vector2(x + range * get() / max, y + (barSize.Y - knobSize.Y) / 2);
        void SetFrom(float localX)
        {
            int value = Mathf.Clamp(Mathf.RoundToInt((localX - knobSize.X / 2) / range * max), 0, max);
            if (value == get()) return;
            set(value);
            Place();
        }
        bool dragging = false;
        barRect.GuiInput += e =>
        {
            if (e is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true } click) SetFrom(click.Position.X);
            else if (e is InputEventMouseButton { ButtonIndex: MouseButton.WheelUp or MouseButton.WheelDown, Pressed: true } wheel)
            {
                set(Mathf.Clamp(get() + (wheel.ButtonIndex == MouseButton.WheelUp ? 1 : -1) * Math.Max(1, max / 20), 0, max));
                Place();
            }
            else return;
            barRect.AcceptEvent();
        };
        thumb.ButtonDown += () => dragging = true;
        thumb.ButtonUp += () => dragging = false;
        thumb.GuiInput += e =>
        {
            if (dragging && e is InputEventMouseMotion motion)
            {
                SetFrom(thumb.Position.X - x + motion.Position.X);
                thumb.AcceptEvent();
            }
            else if (e.IsActionPressed("ui_left") || e.IsActionPressed("ui_right"))
            {
                set(Mathf.Clamp(get() + (e.IsActionPressed("ui_right") ? 1 : -1) * Math.Max(1, max / 20), 0, max));
                Place();
                thumb.AcceptEvent();
            }
        };
        Place();
        return thumb;
    }

    private Label Text(Control parent, string text, float x, float y, int size, Color color, Color? outline = null,
        HorizontalAlignment align = HorizontalAlignment.Left, float width = 0, Font? font = null, int outlineSize = 4)
    {
        var label = new Label
        {
            Text = text, Position = new Vector2(x, y), MouseFilter = MouseFilterEnum.Ignore, HorizontalAlignment = align,
        };
        if (width > 0)
        {
            label.Size = new Vector2(width, size * 1.4f);
            if (align == HorizontalAlignment.Center) label.Position = new Vector2(x - width / 2, y);
        }
        label.AddThemeFontOverride("font", font ?? _font);
        label.AddThemeFontSizeOverride("font_size", size);
        label.AddThemeColorOverride("font_color", color);
        if (outline is Color o)
        {
            label.AddThemeConstantOverride("outline_size", outlineSize);
            label.AddThemeColorOverride("font_outline_color", o);
        }
        parent.AddChild(label);
        return label;
    }

    /// <summary>Replaces what is on a layer and fades it in like systemEffect 250.</summary>
    private Control Screen(Control layer, bool fade = true)
    {
        Clear(layer);
        var root = new Control { Size = _stage.Size, MouseFilter = MouseFilterEnum.Stop };
        layer.AddChild(root);
        if (fade && _sys.Effects[1])
        {
            root.Modulate = new Color(1, 1, 1, 0);
            _fade = root.CreateTween();
            _fade.TweenProperty(root, "modulate:a", 1f, 0.25);
        }
        return root;
    }

    private static void FocusFirst(Control root)
    {
        var first = root.FindChildren("*", nameof(TextureButton), true, false).OfType<TextureButton>()
            .FirstOrDefault(b => !b.Disabled && b.FocusMode != FocusModeEnum.None && b.IsVisibleInTree());
        first?.CallDeferred(Control.MethodName.GrabFocus);
    }
}
