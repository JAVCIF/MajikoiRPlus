using System;
using System.Collections.Generic;
using Godot;
using MajikoiRPlus.Achievements;

namespace MajikoiRPlus.Player;

public partial class PadController : Node
{
    public partial class Slider : Control
    {
        public Action<int>? Adjust;
    }

    private readonly PadState _state = new();
    private Panel? _ring;
    private Control? _focus;
    private Control? _scope;
    private Vector2? _last;
    public Action<InputEventJoypadButton>? Pressed;
    public Action<Vector2I, int>? Navigate;
    public Action? Pointer;
    public Func<Rect2?>? LayerFocus;
    public Func<InputEvent, bool>? Resume;
    public Action<InputEvent>? Forward;
    public bool Active { get; private set; }
    public bool Trigger => Active && _state.Trigger;
    public Control? Focus => PadMenu.Alive(_focus) ? _focus : null;

    public static bool Nintendo(string name) =>
        name.Contains("Nintendo", StringComparison.OrdinalIgnoreCase) ||
        name.Contains("Switch", StringComparison.OrdinalIgnoreCase) ||
        name.Contains("Joy-Con", StringComparison.OrdinalIgnoreCase) ||
        name.Contains("JoyCon", StringComparison.OrdinalIgnoreCase);

    public static JoyButton Logical(JoyButton button, bool nintendo) => !nintendo ? button : button switch
    {
        JoyButton.A => JoyButton.B,
        JoyButton.B => JoyButton.A,
        JoyButton.X => JoyButton.Y,
        JoyButton.Y => JoyButton.X,
        _ => button
    };

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        GetWindow().FocusExited += Reset;
        Input.JoyConnectionChanged += ConnectionChanged;
    }

    public override void _ExitTree()
    {
        Input.JoyConnectionChanged -= ConnectionChanged;
        GetWindow().FocusExited -= Reset;
    }

    private void ConnectionChanged(long device, bool connected)
    {
        if (!connected) Reset();
    }

    private void Reset()
    {
        _state.Clear();
        Active = false;
        ClearFocus();
        Pointer?.Invoke();
    }

    public override void _Input(InputEvent input)
    {
        if (!GetWindow().HasFocus())
        {
            if (input is InputEventJoypadButton or InputEventJoypadMotion)
            {
                GetViewport().SetInputAsHandled();
                Forward?.Invoke(input);
            }
            return;
        }

        if (input is InputEventJoypadButton or InputEventJoypadMotion)
        {
            GetViewport().SetInputAsHandled();
            Receive(input);
        }
        else if (Resume?.Invoke(input) == true)
        {
            GetViewport().SetInputAsHandled();
        }
        else if (Active && (input is InputEventMouseButton { Pressed: true } or InputEventKey { Pressed: true }
            || input is InputEventMouseMotion motion && motion.Relative.LengthSquared() > 1))
        {
            Reset();
        }
    }

    public void Receive(InputEvent input)
    {
        if (!_state.Feed(input)) return;
        if (input is InputEventJoypadButton { Pressed: true } button)
        {
            Active = true;
            if (!PadState.IsDirection(button.ButtonIndex))
            {
                var logical = button.ButtonIndex == JoyButton.Touchpad ? JoyButton.Back :
                    Logical(button.ButtonIndex, Nintendo(Input.GetJoyName(button.Device)));
                Pressed?.Invoke(new InputEventJoypadButton { Device = button.Device, ButtonIndex = logical, Pressed = true });
            }
        }
        else if (_state.Moving) Active = true;
    }

    public override void _Process(double delta)
    {
        if (!Active) return;
        Navigate?.Invoke(_state.Step(delta), _state.Scroll(delta));
        var focus = Focus;
        var bounds = focus?.GetGlobalRect() ?? LayerFocus?.Invoke();
        if (bounds == null)
        {
            _ring?.Hide();
            return;
        }
        if (_ring == null)
        {
            _ring = PadMenu.Ring(4095);
            ((Control)GetParent()).AddChild(_ring);
        }
        PadMenu.PlaceRing(_ring, bounds.Value, focus == null ? null : PadMenu.View(focus, _scope));
    }

    public void ClearFocus()
    {
        PadMenu.Hover(_focus, false);
        _scope = _focus = null;
        _last = null;
        if (_ring != null && IsInstanceValid(_ring)) _ring.Hide();
    }

    public void Select(Control scope, Control? next)
    {
        if (_scope != scope) ClearFocus();
        _scope = scope;
        if (next == _focus) return;
        PadMenu.Hover(_focus, false);
        _focus = next;
        if (next == null) return;
        _last = next.GetGlobalRect().GetCenter();
        var view = PadMenu.View(next, scope);
        if (view is ScrollContainer scroll) scroll.EnsureControlVisible(next);
        else if (view != null)
        {
            for (int i = 0; i < 64 && !PadMenu.InView(next, view); i++)
            {
                float y = next.GetGlobalRect().GetCenter().Y;
                PadMenu.Press(view, y < view.GetGlobalRect().Position.Y ? MouseButton.WheelUp : MouseButton.WheelDown);
                if (Mathf.IsEqualApprox(y, next.GetGlobalRect().GetCenter().Y)) break;
            }
        }
        PadMenu.Hover(next, true);
    }

    public void Move(Control scope, Vector2I step, int scroll, Control? initial = null)
    {
        if (scope != _scope) ClearFocus();
        if (Focus is Slider slider && step.X != 0)
        {
            slider.Adjust?.Invoke(step.X);
            return;
        }
        if (scroll != 0)
        {
            var lists = new List<Control>();
            PadMenu.Collect(scope, lists, c => c is ScrollContainer);
            var target = Focus != null ? PadMenu.View(Focus, scope) as ScrollContainer : null;
            target ??= lists.Count > 0 ? (ScrollContainer)lists[^1] : null;
            if (target != null) target.ScrollVertical += scroll * 100;
            else
            {
                var views = new List<Control>();
                PadMenu.Collect(scope, views, c => c != scope && (c.ClipContents || c.Size == scope.Size) && c.GetSignalConnectionList(Control.SignalName.GuiInput).Count > 0);
                if (views.Count > 0) PadMenu.Press(views[0], scroll < 0 ? MouseButton.WheelUp : MouseButton.WheelDown);
            }
        }
        if (Focus is Control current && step == Vector2I.Zero)
        {
            if (PadMenu.InView(current, PadMenu.View(current, scope))) return;
            _last = current.GetGlobalRect().GetCenter();
            Select(scope, null);
        }
        var items = new List<Control>();
        PadMenu.Collect(scope, items, c => c is AchievementsScreen.Clickable { MouseFilter: not Control.MouseFilterEnum.Ignore } or Slider || PadMenu.Clickable(c));
        if (Focus == null)
        {
            items.RemoveAll(c => !PadMenu.InView(c, PadMenu.View(c, scope)));
            var first = _last is Vector2 pos ? PadMenu.Nearest(pos, items) : PadMenu.Alive(initial) ? initial : null;
            Select(scope, first ?? PadMenu.First(items));
            if (step == Vector2I.Zero || initial == null) return;
        }
        if (Focus is Control from && PadMenu.Next(from, step, items) is Control next) Select(scope, next);
    }

    public void Accept()
    {
        if (Focus is AchievementsScreen.Clickable item) item.ActivateFromPad();
        else if (Focus is Control control && control is not Slider) PadMenu.Press(control);
    }
}
