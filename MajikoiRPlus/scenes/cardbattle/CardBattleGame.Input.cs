using System;
using MajikoiRPlus.Mahjong;
using Godot;
using Nexas.Pac;

namespace MajikoiRPlus.CardBattle;

public partial class CardBattleGame
{
    enum Device { Desktop, Xbox, Nintendo, PlayStation, Touch }

    const int IconCell = 96;
    const int AllowanceForShake = 6;
    const int ButtonIconSize = 42;
    const float ListRow = 220;
    static readonly Rect2 TouchBack = new(14, 644, 136, 62);

    Device device = Device.Desktop;
    bool mouseLast = true;
    Texture2D? inputIcons;
    bool mouseMoved, touching, dragged, touchOnChosen, touchOnBack;
    float mouseTravel;
    int latched, lastMenu;
    Vector2 pointer = new(-1, -1), touchStart;
    StyleBoxFlat touchButton = null!, touchButtonDown = null!, hoverGlow = null!;
    Texture2D? padGlyphs;
    float listTravel;

    bool OnPad => device is Device.Xbox or Device.Nintendo or Device.PlayStation;

    void PrepareInput()
    {
        hoverGlow = Rounded(new Color(1, 1, 1, 0.3f), new Color(1, 1, 1, 0.75f), 2, 12);
        touchButton = Rounded(new Color(0.89f, 0.31f, 0.02f), new Color(1f, 0.80f, 0.22f), 3, 20);
        touchButtonDown = Rounded(new Color(1f, 0.55f, 0.20f), Colors.White, 3, 20);
        try
        {
            string? path = MahjongPack.LocateInput();
            if (path != null)
            {
                using PacArchive archive = PacArchive.Open(path);
                var image = new Image();
                if (ReadFile(archive, "input_icons.png") is byte[] data && image.LoadPngFromBuffer(data) == Error.Ok)
                    inputIcons = ImageTexture.CreateFromImage(image);
            }
        }
        catch (Exception e)
        {
            GD.PushWarning("[cardbattle] button pictures: " + e.Message);
        }
        UseDevice(OS.HasFeature("mobile") ? Device.Touch : Device.Desktop);
    }

    static StyleBoxFlat Rounded(Color fill, Color border, int width, int radius)
    {
        var box = new StyleBoxFlat { BgColor = fill, BorderColor = border, CornerDetail = 8 };
        box.SetBorderWidthAll(width);
        box.SetCornerRadiusAll(radius);
        return box;
    }

    void UseDevice(Device now)
    {
        mouseTravel = 0;
        if (device == now) return;
        bool wasPad = OnPad;
        device = now;
        if (OnPad != wasPad) Input.MouseMode = OnPad ? Input.MouseModeEnum.Hidden : Input.MouseModeEnum.Visible;
        MouseDefaultCursorShape = CursorShape.Arrow;
    }

    void UseMouse()
    {
        UseDevice(Device.Desktop);
        mouseLast = true;
        mouseMoved = true;
    }

    void ReleaseInput()
    {
        if (OnPad) Input.MouseMode = Input.MouseModeEnum.Visible;
    }

    static readonly (Key Key, int Pad)[] Keys =
    {
        (Key.Up, Kt.PadUp), (Key.Down, Kt.PadDown), (Key.Left, Kt.PadLeft), (Key.Right, Kt.PadRight),
        (Key.E, Kt.PadCircle), (Key.Z, Kt.PadCircle), (Key.Enter, Kt.PadCircle), (Key.KpEnter, Kt.PadCircle), (Key.Space, Kt.PadCircle),
        (Key.X, Kt.PadCross), (Key.Escape, Kt.PadCross), (Key.Backspace, Kt.PadCross),
        (Key.R, Kt.PadTriangle), (Key.S, Kt.PadTriangle), (Key.A, Kt.PadSquare), (Key.Q, Kt.PadL1), (Key.W, Kt.PadR1),
    };
    static readonly (JoyButton Button, int Pad)[] Buttons =
    {
        (JoyButton.DpadUp, Kt.PadUp), (JoyButton.DpadDown, Kt.PadDown), (JoyButton.DpadLeft, Kt.PadLeft), (JoyButton.DpadRight, Kt.PadRight),
        (JoyButton.Y, Kt.PadTriangle), (JoyButton.X, Kt.PadSquare),
        (JoyButton.LeftShoulder, Kt.PadL1), (JoyButton.RightShoulder, Kt.PadR1),
    };

    static Device PadKind(int id)
    {
        string name = Input.GetJoyName(id).ToLowerInvariant();
        bool Has(params string[] words) => Array.Exists(words, name.Contains);
        if (Has("xbox", "xinput", "x-box")) return Device.Xbox;
        if (Has("nintendo", "switch", "joy-con", "joycon")) return Device.Nintendo;
        if (Has("playstation", "dualshock", "dualsense", "sony", "ps3", "ps4", "ps5", "wireless controller")) return Device.PlayStation;
        return Device.Xbox;
    }

    int ReadPads()
    {
        if (!GetWindow().HasFocus()) return 0;
        int held = 0;
        foreach (var (key, pad) in Keys) if (Input.IsPhysicalKeyPressed(key)) held |= pad;
        foreach (int id in Input.GetConnectedJoypads())
        {
            int mine = 0;
            foreach (var (button, pad) in Buttons) if (Input.IsJoyButtonPressed(id, button)) mine |= pad;
            Device kind = PadKind(id);
            bool low = Input.IsJoyButtonPressed(id, JoyButton.A), right = Input.IsJoyButtonPressed(id, JoyButton.B);
            if (kind == Device.Xbox ? low : right) mine |= Kt.PadCircle;
            if (kind == Device.Xbox ? right : low) mine |= Kt.PadCross;
            float x = Input.GetJoyAxis(id, JoyAxis.LeftX), y = Input.GetJoyAxis(id, JoyAxis.LeftY);
            if (x < -0.6f) mine |= Kt.PadLeft; else if (x > 0.6f) mine |= Kt.PadRight;
            if (y < -0.6f) mine |= Kt.PadUp; else if (y > 0.6f) mine |= Kt.PadDown;
            if (mine != 0) UseDevice(kind);
            held |= mine;
        }
        return held;
    }

    int ReadInput()
    {
        int held = ReadPads();
        int menu = Kt.Menu();
        if (device == Device.Desktop && mouseLast && (mouseMoved || menu != lastMenu))
        {
            pointer = ToGame(GetLocalMousePosition());
            MouseDefaultCursorShape = Kt.Hover((int)pointer.X, (int)pointer.Y) ? CursorShape.PointingHand : CursorShape.Arrow;
        }
        mouseMoved = false;
        lastMenu = menu;
        held |= latched;
        latched = 0;
        return held;
    }

    public override void _Input(InputEvent e)
    {
        if (!running) return;
        switch (e)
        {
            case InputEventKey { Pressed: true, Echo: false } k:
                foreach (var (key, pad) in Keys)
                {
                    if (key != k.PhysicalKeycode) continue;
                    latched |= pad;
                    UseDevice(Device.Desktop);
                    mouseLast = false;
                }
                break;
            case InputEventScreenTouch { Index: 0 } touch:
                UseDevice(Device.Touch);
                Touch(ToGame(GetGlobalTransformWithCanvas().AffineInverse() * touch.Position), touch.Pressed, touch.Canceled);
                break;
            case InputEventScreenDrag { Index: 0 } drag:
                Drag(ToGame(GetGlobalTransformWithCanvas().AffineInverse() * drag.Position));
                break;
            case InputEventMouse { Device: -1 }:
                break;
            case InputEventMouseMotion motion:
                mouseTravel += motion.Relative.Length();
                if (device == Device.Desktop && mouseLast || mouseTravel > AllowanceForShake) UseMouse();
                break;
            case InputEventMouseButton { Pressed: true } button:
                MouseButtonDown(button.ButtonIndex);
                break;
        }
    }

    void MouseButtonDown(MouseButton button)
    {
        if (button is MouseButton.WheelUp or MouseButton.WheelDown)
        {
            if (Kt.ScrollList(button == MouseButton.WheelUp ? -1 : 1)) UseMouse();
            return;
        }
        if (button is not (MouseButton.Left or MouseButton.Right)) return;
        UseMouse();
        pointer = ToGame(GetLocalMousePosition());
        latched |= button == MouseButton.Right ? Kt.PadCross : Kt.Click((int)pointer.X, (int)pointer.Y);
    }

    static bool TapsTwice => Kt.Menu() == Kt.MenuBoard;

    bool BackShown => device == Device.Touch && Kt.CanGoBack();

    void Touch(Vector2 p, bool down, bool cancelled)
    {
        int x = (int)p.X, y = (int)p.Y;
        pointer = p;
        if (down)
        {
            touching = true;
            dragged = false;
            listTravel = 0;
            touchStart = p;
            touchOnBack = BackShown && TouchBack.HasPoint(p);
            touchOnChosen = !touchOnBack && Kt.IsChosen(Kt.ItemAt(x, y));
            if (!touchOnBack) Kt.Hover(x, y);
            return;
        }
        bool started = touching;
        touching = false;
        if (!started || cancelled) return;
        if (touchOnBack)
        {
            if (BackShown && TouchBack.HasPoint(p)) latched |= Kt.PadCross;
            return;
        }
        if (dragged) return;
        if (!TapsTwice || Kt.ItemAt(x, y) < 0 || touchOnChosen) latched |= Kt.Click(x, y);
    }

    void Drag(Vector2 p)
    {
        if (!touching || touchOnBack) return;
        float moved = pointer.Y - p.Y;
        pointer = p;
        if ((p - touchStart).Length() > 30) dragged = true;
        if (!dragged) return;
        if (TapsTwice) Kt.Hover((int)p.X, (int)p.Y);
        if (Kt.Menu() != Kt.MenuCards) return;
        listTravel += moved;
        while (Mathf.Abs(listTravel) >= ListRow / 2)
        {
            int rows = listTravel > 0 ? 1 : -1;
            listTravel -= rows * ListRow / 2;
            Kt.ScrollList(rows);
        }
    }

    void DrawButtonIcon(int i)
    {
        if (Kt.SprUW[i] != 292 || Kt.SprVH[i] != 59 || Kt.SprU[i] != 742) return;
        bool reset = Kt.SprV[i] == 1;
        var box = new Rect2(Kt.SprX[i] + 6, Kt.SprY[i] + 5, 278, 46);
        if (device == Device.Desktop && mouseLast && box.HasPoint(pointer)) DrawStyleBox(hoverGlow, box);
        if (device == Device.Touch) return;
        var middle = new Vector2(Kt.SprX[i] + (reset ? 57 : 101), Kt.SprY[i] + 24);
        if (device == Device.PlayStation || inputIcons == null)
        {
            if (padGlyphs == null) padGlyphs = textures[LoadTexture("KT_PadGlyphs.png") - 1];
            DrawTextureRectRegion(padGlyphs, new Rect2(middle - Vector2.One * 18, Vector2.One * 36), new Rect2(reset ? 0 : 36, 0, 36, 36));
            return;
        }
        int icon = reset ? 2 : 1;
        DrawTextureRectRegion(inputIcons, new Rect2(middle - Vector2.One * ButtonIconSize / 2, Vector2.One * ButtonIconSize),
            new Rect2(icon * IconCell, (int)device * IconCell, IconCell, IconCell));
    }

    void DrawTouchButton()
    {
        if (!BackShown) return;
        DrawStyleBox(touching && touchOnBack && TouchBack.HasPoint(pointer) ? touchButtonDown : touchButton, TouchBack);
        bool leaving = Kt.Menu() == Kt.MenuHand;
        string label = english != null ? leaving ? "Quit" : "Back" : leaving ? "やめる" : "戻る";
        float baseline = TouchBack.GetCenter().Y + (font.GetAscent(28) - font.GetDescent(28)) / 2;
        DrawString(font, new Vector2(TouchBack.Position.X, baseline), label, HorizontalAlignment.Center, TouchBack.Size.X, 28);
    }
}
