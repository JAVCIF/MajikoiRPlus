using System;
using System.Collections.Generic;
using Godot;

namespace MajiRemake.Player;

// Key config (Config → Keys tab, button.dat 222-260):
//   222-225 keyboard A-D, 226-229 gamepad A-D, 230-236 shortcut keys (panic, speed, screenshot,
//   screen mode, save, load, config): a box (cursor picture 248) showing the assigned key; click
//   it, then press the key (right-click cancels).
//   237-260: what right click, middle click, B, C, Ctrl and Shift do: close window / auto /
//   skip read text / skip everything (radio groups, first row of each is the key).
// A advances like a left click, B and C run their function, D opens the backlog.
public partial class ScenePlayer
{
    private const int RowKeyA = 222, RowKeyB = 223, RowKeyC = 224, RowKeyD = 225;
    private const int RowPadA = 226, RowPadB = 227, RowPadC = 228, RowPadD = 229;
    private const int RowPanic = 230, RowSpeed = 231, RowScreenshot = 232, RowScreenModeKey = 233;
    private const int RowSaveKey = 234, RowLoadKey = 235, RowConfigKey = 236;
    private const int FuncRightClick = 237, FuncMiddleClick = 241, FuncB = 245, FuncC = 249, FuncCtrl = 253, FuncShift = 257;

    // Defaults are this port's choice (the original's are not in the data files).
    private static readonly Dictionary<int, int> DefaultBindings = new()
    {
        [RowKeyA] = (int)Key.Enter,
        [RowKeyB] = (int)Key.Escape,
        [RowKeyC] = (int)Key.Space,
        [RowKeyD] = (int)Key.Backspace,
        [RowPadA] = (int)JoyButton.A,
        [RowPadB] = (int)JoyButton.B,
        [RowPadC] = (int)JoyButton.X,
        [RowPadD] = (int)JoyButton.Y,
        [RowPanic] = 0,
        [RowSpeed] = 0,
        [RowScreenshot] = (int)Key.F12,
        [RowScreenModeKey] = (int)Key.F11,
        [RowSaveKey] = (int)Key.F2,
        [RowLoadKey] = (int)Key.F3,
        [RowConfigKey] = (int)Key.F4,
    };

    /// <summary>Default choice of each radio group whose default is not its first row.</summary>
    private static readonly Dictionary<int, int> RadioDefaults = new()
    {
        [FuncCtrl] = FuncCtrl + 3,   // Ctrl: skip everything while held
        [FuncShift] = FuncShift + 2, // Shift: skip read text while held
    };

    private int RadioValue(int first) => ConfigValue(first, RadioDefaults.GetValueOrDefault(first, first));

    /// <summary>0 close window, 1 auto mode, 2 skip read text, 3 skip everything.</summary>
    private int FunctionOf(int first) => Math.Clamp(RadioValue(first) - first, 0, 3);

    private int Binding(int row) => ConfigValue(row, DefaultBindings.GetValueOrDefault(row));

    private bool IsPad(int row) => row >= RowPadA && row <= RowPadD;

    private string BindingName(int row)
    {
        int value = Binding(row);
        if (IsPad(row))
        {
            return value < 0 ? "—" : $"Button {value + 1}";
        }

        return value == 0 ? "—" : OS.GetKeycodeString((Key)value);
    }

    // --- Binding capture -----------------------------------------------------------------------

    private int _bindingRow = -1;
    private Action? _bindingRefresh;

    private void AddKeySlot(Control page, int row, Action refresh, Vector2? position = null, int cursorAnimation = -1, string? tooltip = null)
    {
        // The original passes its own place, cursor picture and tooltip (its rows differ).
        object[] data = position == null ? ButtonRow(row) : new object[] { 0, 0, -1, -1, -1, cursorAnimation, tooltip ?? "" };
        Vector2 at = position ?? new Vector2((int)data[0], (int)data[1]);
        TextureRect cursor = UiPicture(page, (int)data[5], at);
        cursor.Visible = _bindingRow == row;

        bool japanese = _system.Language == MajiRemake.Game.LanguagePacks.Japanese;
        string text = _bindingRow == row
            ? (IsPad(row) ? (japanese ? "ボタンを押してください" : "Press a button…") : (japanese ? "キーを押してください" : "Press a key…"))
            : BindingName(row);
        var label = new Label
        {
            Text = text,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Position = cursor.Position,
            Size = cursor.Size,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        label.AddThemeFontOverride("font", japanese ? JapaneseUiFont : LatinUiFont);
        label.AddThemeFontSizeOverride("font_size", japanese ? 12 : 14);
        label.AddThemeColorOverride("font_color", new Color(29 / 255f, 49 / 255f, 92 / 255f));
        page.AddChild(label);

        var hit = new Control { Position = cursor.Position, Size = cursor.Size, MouseFilter = MouseFilterEnum.Stop, TooltipText = (string)data[6] };
        page.AddChild(hit);
        hit.MouseEntered += () => cursor.Visible = true;
        hit.MouseExited += () => cursor.Visible = _bindingRow == row;
        hit.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
            {
                hit.AcceptEvent();
                _bindingRow = row;
                _bindingRefresh = refresh;
                refresh();
            }
        };
    }

    /// <summary>While a key box is waiting: the next key / pad button is assigned to it.</summary>
    private bool CaptureBinding(InputEvent @event)
    {
        if (_bindingRow < 0)
        {
            return false;
        }

        int value;
        if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Right })
        {
            value = int.MinValue; // cancel
        }
        else if (!IsPad(_bindingRow) && @event is InputEventKey { Pressed: true, Echo: false } key)
        {
            value = (int)(key.Keycode != Key.None ? key.Keycode : key.PhysicalKeycode);
        }
        else if (IsPad(_bindingRow) && @event is InputEventJoypadButton { Pressed: true } pad)
        {
            value = (int)pad.ButtonIndex;
        }
        else
        {
            return false;
        }

        int row = _bindingRow;
        _bindingRow = -1;
        if (value != int.MinValue)
        {
            // A key can only do one thing: whatever else had it loses it.
            foreach (int other in DefaultBindings.Keys)
            {
                if (other != row && IsPad(other) == IsPad(row) && Binding(other) == value)
                {
                    SetConfig(other, IsPad(other) ? -1 : 0);
                }
            }

            SetConfig(row, value);
        }

        GetViewport().SetInputAsHandled();
        Action? refresh = _bindingRefresh;
        _bindingRefresh = null;
        refresh?.Invoke();
        return true;
    }

    // --- Using the bindings ------------------------------------------------------------------------

    private bool KeyIs(InputEvent @event, int row) =>
        @event is InputEventKey { Pressed: true, Echo: false } key && Binding(row) != 0 &&
        ((int)key.Keycode == Binding(row) || (int)key.PhysicalKeycode == Binding(row));

    private bool PadIs(InputEvent @event, int row) =>
        @event is InputEventJoypadButton { Pressed: true } pad && (int)pad.ButtonIndex == Binding(row);

    private bool IsButtonA(InputEvent @event) => KeyIs(@event, RowKeyA) || PadIs(@event, RowPadA) ||
        @event is InputEventKey { Pressed: true, Keycode: Key.KpEnter };

    private bool IsButtonB(InputEvent @event) => KeyIs(@event, RowKeyB) || PadIs(@event, RowPadB);

    private bool IsButtonC(InputEvent @event) => KeyIs(@event, RowKeyC) || PadIs(@event, RowPadC);

    private bool IsButtonD(InputEvent @event) => KeyIs(@event, RowKeyD) || PadIs(@event, RowPadD);

    private bool HeldKey(int row) => Binding(row) != 0 && Input.IsKeyPressed((Key)Binding(row));

    /// <summary>Skipping while a key is held: Ctrl / Shift set to a skip function, or speed mode.</summary>
    private bool HoldSkip =>
        (Input.IsKeyPressed(Key.Ctrl) && FunctionOf(FuncCtrl) >= 2) ||
        (Input.IsKeyPressed(Key.Shift) && FunctionOf(FuncShift) >= 2) ||
        HeldKey(RowSpeed);

    /// <summary>Runs one of the four assignable functions (toggle).</summary>
    private void RunFunction(int first)
    {
        switch (FunctionOf(first))
        {
            case 0:
                SetMessageHidden(!_windowHidden);
                break;
            case 1:
                SetAutoMode(!_autoMode);
                break;
            case 2:
                _skipAll = false;
                SetSkipMode(!_skipMode);
                break;
            default:
                bool on = !_skipMode;
                SetSkipMode(on);
                _skipAll = on;
                break;
        }
    }

    /// <summary>Skip mode started by an "skip everything" function ignores the read-only setting.</summary>
    private bool _skipAll;

    /// <summary>Shortcut keys and the B / C / D buttons, Ctrl / Shift presses. True when used.</summary>
    private bool HandleShortcut(InputEvent @event)
    {
        if (KeyIs(@event, RowScreenModeKey))
        {
            bool full = DisplayServer.WindowGetMode() is DisplayServer.WindowMode.Fullscreen or DisplayServer.WindowMode.ExclusiveFullscreen;
            DisplayServer.WindowSetMode(full ? DisplayServer.WindowMode.Windowed : DisplayServer.WindowMode.Fullscreen);
            return true;
        }

        if (KeyIs(@event, RowScreenshot))
        {
            Image? image = GetViewport().GetTexture().GetImage();
            if (image != null)
            {
                DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath("user://screenshots"));
                string path = $"user://screenshots/{DateTime.Now:yyyyMMdd_HHmmss}.png";
                image.SavePng(ProjectSettings.GlobalizePath(path));
                Log($"screenshot saved: {ProjectSettings.GlobalizePath(path)}");
            }

            return true;
        }

        if (KeyIs(@event, RowPanic))
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.Minimized);
            return true;
        }

        if (_menuOpen)
        {
            if (IsButtonB(@event))
            {
                CloseMenu();
                return true;
            }

            return false;
        }

        bool inGame = _vm != null && !IsSystemScript(_vm.ScriptName) && !_choiceBox.Visible;
        if (!inGame)
        {
            return false;
        }

        if (KeyIs(@event, RowSaveKey))
        {
            OpenSaveLoad(true, null);
            return true;
        }

        if (KeyIs(@event, RowLoadKey))
        {
            OpenSaveLoad(false, null);
            return true;
        }

        if (KeyIs(@event, RowConfigKey))
        {
            OpenConfig(null);
            return true;
        }

        if (!_waitingClick)
        {
            return false;
        }

        if (IsButtonB(@event))
        {
            RunFunction(FuncB);
            return true;
        }

        if (IsButtonC(@event))
        {
            RunFunction(FuncC);
            return true;
        }

        if (IsButtonD(@event))
        {
            OpenBacklog();
            return true;
        }

        if (@event is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Ctrl } && FunctionOf(FuncCtrl) < 2)
        {
            RunFunction(FuncCtrl);
            return true;
        }

        if (@event is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Shift } && FunctionOf(FuncShift) < 2)
        {
            RunFunction(FuncShift);
            return true;
        }

        return false;
    }
}
