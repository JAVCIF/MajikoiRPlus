using System;
using System.Collections.Generic;
using Godot;
using Nexas.Pac;

namespace MajiRemake.Mahjong;

public partial class MahjongGame
{
    enum Device { Desktop, Xbox, Nintendo, PlayStation, Touch }

    const int IconCell = 96;
    const int AllowanceForShake = 6;
    const float TouchMenuScale = 1.3f;

    Device device = Device.Desktop;
    bool mouseLast = true;
    Texture2D? inputIcons;
    bool mouseMoved, touching, dragged, touchOnChosen;
    float mouseTravel;
    int latched, lastMenu;
    Vector2 pointer = new(-1, -1), touchStart;
    StyleBoxFlat touchButton = null!, touchButtonDown = null!, hoverGlow = null!;

    bool OnPad => device is Device.Xbox or Device.Nintendo or Device.PlayStation;

    void PrepareInput()
    {
        hoverGlow = Rounded(new Color(1, 1, 1, 0.3f), new Color(1, 1, 1, 0.75f), 2, 12);
        touchButton = Rounded(new Color(0.80f, 0.16f, 0.49f), new Color(1f, 0.85f, 0.94f), 3, 20);
        touchButtonDown = Rounded(new Color(0.95f, 0.45f, 0.70f), Colors.White, 3, 20);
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
            GD.PushWarning("[mahjong] button pictures: " + e.Message);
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
        Mj.CallMenuPercent = now == Device.Touch ? (int)(TouchMenuScale * 100) : 100;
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
        Mj.CallMenuPercent = 100;
    }

    static readonly (Key Key, int Pad)[] Keys =
    {
        (Key.Up, Mj.PadUp), (Key.Down, Mj.PadDown), (Key.Left, Mj.PadLeft), (Key.Right, Mj.PadRight),
        (Key.E, Mj.PadCircle), (Key.Z, Mj.PadCircle), (Key.Enter, Mj.PadCircle), (Key.KpEnter, Mj.PadCircle), (Key.Space, Mj.PadCircle),
        (Key.X, Mj.PadCross), (Key.Escape, Mj.PadCross), (Key.Backspace, Mj.PadCross),
        (Key.R, Mj.PadTriangle), (Key.S, Mj.PadTriangle), (Key.A, Mj.PadSquare), (Key.Q, Mj.PadL1), (Key.W, Mj.PadR1),
    };
    static readonly (JoyButton Button, int Pad)[] Buttons =
    {
        (JoyButton.DpadUp, Mj.PadUp), (JoyButton.DpadDown, Mj.PadDown), (JoyButton.DpadLeft, Mj.PadLeft), (JoyButton.DpadRight, Mj.PadRight),
        (JoyButton.Y, Mj.PadTriangle), (JoyButton.X, Mj.PadSquare),
        (JoyButton.LeftShoulder, Mj.PadL1), (JoyButton.RightShoulder, Mj.PadR1),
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
            if (kind == Device.Xbox ? low : right) mine |= Mj.PadCircle;
            if (kind == Device.Xbox ? right : low) mine |= Mj.PadCross;
            float x = Input.GetJoyAxis(id, JoyAxis.LeftX), y = Input.GetJoyAxis(id, JoyAxis.LeftY);
            if (x < -0.6f) mine |= Mj.PadLeft; else if (x > 0.6f) mine |= Mj.PadRight;
            if (y < -0.6f) mine |= Mj.PadUp; else if (y > 0.6f) mine |= Mj.PadDown;
            if (mine != 0) UseDevice(kind);
            held |= mine;
        }
        return held;
    }

    int ReadInput()
    {
        int held = ReadPads();
        LookUpPrompts();
        int menu = Mj.Menu();
        if (device == Device.Desktop && mouseLast && (mouseMoved || menu != lastMenu))
        {
            pointer = ToGame(GetLocalMousePosition());
            int x = (int)pointer.X, y = (int)pointer.Y;
            int prompt = Mj.PromptAt(x, y);
            bool overButton = prompt >= 0 && Mj.PromptPad[prompt] != 0;
            bool overItem = !overButton && Mj.Hover(x, y);
            MouseDefaultCursorShape = overButton || overItem ? CursorShape.PointingHand : CursorShape.Arrow;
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
                UseMouse();
                MouseButtonDown(button.ButtonIndex);
                break;
        }
    }

    void MouseButtonDown(MouseButton button)
    {
        switch (button)
        {
            case MouseButton.WheelUp: latched |= Mj.MovesSideways() ? Mj.PadLeft : Mj.PadUp; break;
            case MouseButton.WheelDown: latched |= Mj.MovesSideways() ? Mj.PadRight : Mj.PadDown; break;
            case MouseButton.Right: latched |= Mj.PadCross; break;
            case MouseButton.Left:
                pointer = ToGame(GetLocalMousePosition());
                LookUpPrompts();
                latched |= Mj.Click((int)pointer.X, (int)pointer.Y);
                break;
        }
    }

    static bool TapsTwice => Mj.Menu() is Mj.MenuHand or Mj.MenuOpponents;

    void Touch(Vector2 p, bool down, bool cancelled)
    {
        int x = (int)p.X, y = (int)p.Y;
        LookUpPrompts();
        pointer = p;
        if (down)
        {
            touching = true;
            dragged = false;
            touchStart = p;
            touchOnChosen = Mj.IsChosen(Mj.ItemAt(x, y));
            if (Mj.PromptAt(x, y) < 0) Mj.Hover(x, y);
            return;
        }
        bool started = touching;
        touching = false;
        if (!started || cancelled) return;

        Vector2 moved = p - touchStart;
        if (!dragged)
        {
            bool onItem = Mj.PromptAt(x, y) < 0 && Mj.ItemAt(x, y) >= 0;
            if (!onItem || !TapsTwice || touchOnChosen) latched |= Mj.Click(x, y);
        }
        else if (TapsTwice || Mj.PromptAt((int)touchStart.X, (int)touchStart.Y) >= 0) { }
        else if (Mathf.Abs(moved.X) > Mathf.Abs(moved.Y)) latched |= moved.X < 0 ? Mj.PadLeft : Mj.PadRight;
        else latched |= moved.Y < 0 ? Mj.PadUp : Mj.PadDown;
    }

    void Drag(Vector2 p)
    {
        if (!touching) return;
        pointer = p;
        if ((p - touchStart).Length() > 40) dragged = true;
        if (dragged && TapsTwice) Mj.Hover((int)p.X, (int)p.Y);
    }

    bool DrawPrompt(int i)
    {
        int icon = Mj.IconOf(i);
        int prompt = -1;
        for (int n = 0; n < Mj.PromptCount && prompt < 0; n++)
            if (Mj.PromptIcon[n] == i || Mj.PromptLabel[n] == i) prompt = n;

        if (device == Device.Touch)
        {
            if (Mj.SprV[i] == 890 && Mj.SprVH[i] == 55 && Mj.SprW[i] == 1280)
            {
                DrawTextureRectRegion(textures[Mj.SprTex[i] - 1], new Rect2(0, 648, 1280, 72), new Rect2(0, 890, 1200, 55), ToColor(Mj.SprColour[i]));
                return true;
            }
            if (prompt >= 0 && Mj.PromptIcon[prompt] == i) DrawTouchButton(prompt);
            return prompt >= 0 || Mj.PromptCount > 0 && (icon >= 0 || Mj.IsLabel(i));
        }

        if (device == Device.Desktop && Mj.IsNeedlessWithMouse(i)) return true;
        if (prompt < 0 || Mj.PromptIcon[prompt] != i) return false;
        if (device == Device.Desktop && mouseLast && Mj.PromptPad[prompt] != 0 && Mj.PromptAt((int)pointer.X, (int)pointer.Y) == prompt)
            DrawStyleBox(hoverGlow, new Rect2(Mj.PromptX[prompt], Mj.PromptY[prompt], Mj.PromptW[prompt], Mj.PromptH[prompt]));
        if (device == Device.PlayStation || inputIcons == null || icon > 6) return false;

        float size = Mj.InBox(prompt) ? 44 : 50;
        var middle = new Vector2(Mj.SprX[i] + Mj.SprW[i] / 2f, Mj.SprY[i] + Mj.SprH[i] / 2f);
        DrawTextureRectRegion(inputIcons, new Rect2(middle - Vector2.One * size / 2, Vector2.One * size),
            new Rect2(icon * IconCell, (int)device * IconCell, IconCell, IconCell), new Color(1, 1, 1, (Mj.SprColour[i] & 255) / 255f));
        return true;
    }

    void DrawTouchButton(int prompt)
    {
        var box = new Rect2(Mj.PromptX[prompt], Mj.PromptY[prompt], Mj.PromptW[prompt], Mj.PromptH[prompt]);
        float alpha = (Mj.SprColour[Mj.PromptIcon[prompt]] & 255) / 255f;
        StyleBoxFlat style = touching && box.HasPoint(pointer) && box.HasPoint(touchStart) ? touchButtonDown : touchButton;
        style.BgColor = new Color(style.BgColor, alpha);
        style.BorderColor = new Color(style.BorderColor, alpha);
        DrawStyleBox(style, box);

        int label = Mj.PromptLabel[prompt];
        if (label == 0) return;
        int tex = Mj.SprTex[label];
        if (tex <= 0 || tex > textures.Count) return;
        float w = Mj.PromptInkW[prompt], h = Mj.SprH[label], scale = Mathf.Min((box.Size.X - 16) / w, (box.Size.Y + 4) / h);
        scale = Mathf.Min(scale, 1.35f);
        var size = new Vector2(w, h) * scale;
        DrawTextureRectRegion(textures[tex - 1], new Rect2(box.GetCenter() - size / 2, size),
            new Rect2(Mj.SprU[label] + Mj.PromptInkX[prompt], Mj.SprV[label], w, h), new Color(1, 1, 1, alpha));
    }

    readonly Dictionary<(int Tex, int U, int V), Vector2I> inkCache = new();
    readonly Dictionary<int, Image> labelSheets = new();

    void LookUpPrompts()
    {
        Mj.FindPrompts();
        for (int n = 0; n < Mj.PromptCount; n++)
        {
            int label = Mj.PromptLabel[n], tex = label == 0 ? 0 : Mj.SprTex[label];
            if (tex <= 0 || tex > textures.Count) continue;
            var key = (tex, Mj.SprU[label], Mj.SprV[label]);
            if (!inkCache.TryGetValue(key, out Vector2I ink))
            {
                if (!labelSheets.TryGetValue(tex, out Image? sheet)) labelSheets[tex] = sheet = textures[tex - 1].GetImage();
                Rect2I used = sheet.GetRegion(new Rect2I(Mj.SprU[label], Mj.SprV[label], Mj.SprUW[label], Mj.SprVH[label])).GetUsedRect();
                inkCache[key] = ink = used.Size.X > 0 ? new Vector2I(used.Position.X, used.Size.X) : new Vector2I(0, Mj.SprW[label]);
            }
            Mj.SetInk(n, ink.X, ink.Y);
        }
        if (device == Device.Touch) Mj.EnlargePrompts();
        else if (device == Device.Desktop) Mj.DropNeedlessPrompts();
    }

    static bool IsSpareCopy(int i)
    {
        if (Mj.SprUW[i] != 286 || Mj.SprVH[i] != 596) return false;
        for (int k = 1; k < i; k++)
            if (Mj.SprUsed[k] != 0 && Mj.SprHidden[k] == 0 && Mj.SprTex[k] == Mj.SprTex[i] && Mj.SprX[k] == Mj.SprX[i]
                && Mj.SprY[k] == Mj.SprY[i] && Mj.SprUW[k] == 286 && Mj.SprVH[k] == 596) return true;
        return false;
    }
}
