using System;
using System.Collections.Generic;
using Godot;

namespace MajiRemake.Player;

public sealed class PadState
{
    private const float StickOn = 0.55f, StickOff = 0.35f, TriggerOn = 0.4f;
    private const double RepeatDelay = 0.4, RepeatRate = 0.09;

    private readonly HashSet<(int Device, JoyButton Button)> _held = new();
    private readonly Dictionary<(int Device, JoyAxis Axis), float> _axes = new();
    private Vector2I _stick;
    private Vector2I _direction;
    private Vector2I _pending;
    private double _repeat;
    private double _scrollRepeat;

    public static bool IsDirection(JoyButton button) =>
        button is JoyButton.DpadUp or JoyButton.DpadDown or JoyButton.DpadLeft or JoyButton.DpadRight;

    public bool Trigger => Axis(JoyAxis.TriggerRight) > TriggerOn;

    public void Feed(InputEvent @event)
    {
        if (@event is InputEventJoypadButton button)
        {
            if (button.Pressed)
            {
                _held.Add((button.Device, button.ButtonIndex));
            }
            else
            {
                _held.Remove((button.Device, button.ButtonIndex));
            }
        }
        else if (@event is InputEventJoypadMotion motion)
        {
            _axes[(motion.Device, motion.Axis)] = motion.AxisValue;
        }
        else
        {
            return;
        }

        Vector2I now = Direction();
        if (now != _direction)
        {
            _direction = now;
            _pending = now != Vector2I.Zero ? now : _pending;
            _repeat = RepeatDelay;
        }
    }

    public bool Moving => _direction != Vector2I.Zero || Math.Abs(Axis(JoyAxis.RightY)) > StickOn || Trigger;

    public void Clear()
    {
        _held.Clear();
        _axes.Clear();
        _stick = _direction = _pending = Vector2I.Zero;
    }

    public void DropPending() => _pending = Vector2I.Zero;

    public Vector2I Step(double delta)
    {
        if (_pending != Vector2I.Zero)
        {
            Vector2I first = _pending;
            _pending = Vector2I.Zero;
            return first;
        }

        if (_direction == Vector2I.Zero || (_repeat -= delta) > 0)
        {
            return Vector2I.Zero;
        }

        _repeat = RepeatRate;
        return _direction;
    }

    public int Scroll(double delta)
    {
        float y = Axis(JoyAxis.RightY);
        if (Math.Abs(y) < StickOn)
        {
            _scrollRepeat = 0;
            return 0;
        }

        bool first = _scrollRepeat == 0;
        _scrollRepeat += delta;
        if (!first && _scrollRepeat < RepeatDelay)
        {
            return 0;
        }

        _scrollRepeat = first ? delta + 0.0001 : RepeatDelay - RepeatRate;
        return Math.Sign(y);
    }

    private float Axis(JoyAxis axis)
    {
        float best = 0;
        foreach (var (key, value) in _axes)
        {
            if (key.Axis == axis && Math.Abs(value) > Math.Abs(best))
            {
                best = value;
            }
        }

        return best;
    }

    private bool Held(JoyButton button)
    {
        foreach (var (_, held) in _held)
        {
            if (held == button)
            {
                return true;
            }
        }

        return false;
    }

    private Vector2I Direction()
    {
        int x = (Held(JoyButton.DpadRight) ? 1 : 0) - (Held(JoyButton.DpadLeft) ? 1 : 0);
        int y = (Held(JoyButton.DpadDown) ? 1 : 0) - (Held(JoyButton.DpadUp) ? 1 : 0);
        if (x != 0 || y != 0)
        {
            return x != 0 ? new Vector2I(x, 0) : new Vector2I(0, y);
        }

        float sx = Axis(JoyAxis.LeftX), sy = Axis(JoyAxis.LeftY);
        float threshold = _stick != Vector2I.Zero ? StickOff : StickOn;
        _stick = Math.Max(Math.Abs(sx), Math.Abs(sy)) < threshold ? Vector2I.Zero
            : Math.Abs(sx) > Math.Abs(sy) ? new Vector2I(Math.Sign(sx), 0) : new Vector2I(0, Math.Sign(sy));
        return _stick;
    }
}

public static class PadMenu
{
    public static bool Alive(Control? control) =>
        control != null && GodotObject.IsInstanceValid(control) && !control.IsQueuedForDeletion() &&
        control.IsInsideTree() && control.IsVisibleInTree();

    public static void Collect(Node node, List<Control> found, Func<Control, bool> wanted)
    {
        if (node.IsQueuedForDeletion() || node is CanvasItem { Visible: false })
        {
            return;
        }

        if (node is Control control && control.Size.X > 1 && control.Size.Y > 1 && wanted(control))
        {
            found.Add(control);
        }

        foreach (Node child in node.GetChildren())
        {
            Collect(child, found, wanted);
        }
    }

    public static bool Clickable(Control control, bool hoverNeeded = true)
    {
        if (control is BaseButton button)
        {
            return !button.Disabled;
        }

        return control.MouseFilter != Control.MouseFilterEnum.Ignore && control is not ScrollContainer &&
            control.GetSignalConnectionList(Control.SignalName.GuiInput).Count > 0 &&
            (!hoverNeeded || control.GetSignalConnectionList(Control.SignalName.MouseEntered).Count > 0);
    }

    public static Control? View(Control control, Node? limit)
    {
        for (Node? at = control.GetParent(); at != null && at != limit; at = at.GetParent())
        {
            if (at is ScrollContainer or Control { ClipContents: true })
            {
                return (Control)at;
            }
        }

        return null;
    }

    public static bool InView(Control control, Control? view) =>
        view == null || view.GetGlobalRect().HasPoint(control.GetGlobalRect().GetCenter());

    public static int Next(Rect2 from, Vector2I step, IReadOnlyList<Rect2> places)
    {
        int best = -1;
        float nearest = float.MaxValue;
        Vector2 centre = from.GetCenter();
        for (int i = 0; i < places.Count; i++)
        {
            Vector2 away = places[i].GetCenter() - centre;
            float along = step.X != 0 ? away.X * step.X : away.Y * step.Y;
            if (along < 2)
            {
                continue;
            }

            float gap = step.X != 0
                ? Math.Max(places[i].Position.Y - from.End.Y, from.Position.Y - places[i].End.Y)
                : Math.Max(places[i].Position.X - from.End.X, from.Position.X - places[i].End.X);
            float across = Math.Abs(step.X != 0 ? away.Y : away.X);
            float score = along + Math.Max(0, gap) * 3 + across * 0.3f + (step.X != 0 && gap > 0 ? 400 : 0);
            if (score < nearest)
            {
                nearest = score;
                best = i;
            }
        }

        return best;
    }

    public static Control? Next(Control from, Vector2I step, List<Control> controls)
    {
        controls.Remove(from);
        int best = Next(from.GetGlobalRect(), step, controls.ConvertAll(c => c.GetGlobalRect()));
        return best >= 0 ? controls[best] : null;
    }

    public static Control? Nearest(Vector2 point, List<Control> controls)
    {
        Control? best = null;
        float nearest = float.MaxValue;
        foreach (Control control in controls)
        {
            float distance = control.GetGlobalRect().GetCenter().DistanceSquaredTo(point);
            if (distance < nearest)
            {
                nearest = distance;
                best = control;
            }
        }

        return best;
    }

    public static Control? First(List<Control> controls, bool last = false)
    {
        Control? best = null;
        foreach (Control control in controls)
        {
            if (best == null)
            {
                best = control;
                continue;
            }

            Vector2 at = control.GetGlobalRect().Position, than = best.GetGlobalRect().Position;
            bool sameRow = Math.Abs(at.Y - than.Y) < 12;
            if (sameRow ? at.X < than.X : at.Y < than.Y != last)
            {
                best = control;
            }
        }

        return best;
    }

    public static void Hover(Control? control, bool on)
    {
        if (control != null && GodotObject.IsInstanceValid(control) && !control.IsQueuedForDeletion())
        {
            control.EmitSignal(on ? Control.SignalName.MouseEntered : Control.SignalName.MouseExited);
        }
    }

    public static void Press(Control control, MouseButton which = MouseButton.Left)
    {
        if (control is LinkButton link)
        {
            OS.ShellOpen(link.Uri);
            return;
        }

        if (control is BaseButton button)
        {
            if (which != MouseButton.Left || button.Disabled)
            {
                return;
            }

            if (button.ToggleMode)
            {
                button.ButtonPressed = button.ButtonGroup != null || !button.ButtonPressed;
            }

            button.EmitSignal(BaseButton.SignalName.Pressed);
            return;
        }

        foreach (bool pressed in new[] { true, false })
        {
            if (Alive(control))
            {
                control.EmitSignal(Control.SignalName.GuiInput, Click(control, which, pressed));
            }
        }
    }

    public static InputEventMouseButton Click(Control control, MouseButton which, bool pressed = true) => new()
    {
        ButtonIndex = which,
        Pressed = pressed,
        Position = control.Size / 2,
        GlobalPosition = control.GetGlobalRect().GetCenter(),
    };

    public static Panel Ring(int z)
    {
        var box = new StyleBoxFlat { DrawCenter = false, BorderColor = new Color(1f, 0.86f, 0.35f) };
        box.SetBorderWidthAll(2);
        box.SetCornerRadiusAll(5);
        box.ShadowColor = new Color(0, 0, 0, 0.45f);
        box.ShadowSize = 2;
        var ring = new Panel { MouseFilter = Control.MouseFilterEnum.Ignore, ZIndex = z, Visible = false };
        ring.AddThemeStyleboxOverride("panel", box);
        return ring;
    }

    public static void PlaceRing(Panel ring, Control? focus, Control? view)
    {
        ring.Visible = focus != null;
        if (focus == null)
        {
            return;
        }

        Rect2 rect = focus.GetGlobalRect().Grow(2);
        if (view != null)
        {
            rect = rect.Intersection(view.GetGlobalRect().Grow(2));
        }

        Transform2D into = ((CanvasItem)ring.GetParent()).GetGlobalTransform().AffineInverse();
        rect = into * rect;
        ring.Position = rect.Position;
        ring.Size = rect.Size;
        ring.Visible = rect.HasArea();
        ring.SelfModulate = new Color(1, 1, 1, 0.75f + 0.25f * Mathf.Sin(Time.GetTicksMsec() / 180f));
    }
}
