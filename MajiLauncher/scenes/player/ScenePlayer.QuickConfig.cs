using System;
using Godot;

namespace MajiRemake.Player;

// Quick-options panel (left side) like the original. It slides in when the mouse reaches the
// bottom-left corner. Button.dat rows 46-55: screen mode, skip mode, text speed, box transparency,
// voice speed, master volume and the box that disables the panel. Follows the "Quick-options bar"
// option (row 95); the quick-save bar follows row 93.
public partial class ScenePlayer
{
    private const int RowQuickSaveBar = 93;
    private const int RowQuickConfigBar = 95;
    private const int RowVoiceSpeed = 220;
    private int _quickConfigAnimation = -2;

    private Control? _quickConfig;
    private Rect2 _quickConfigRect;
    private bool _quickConfigOpen;
    private bool _quickConfigTraced;

    private bool QuickSaveBarEnabled => ConfigValue(RowQuickSaveBar, RowQuickSaveBar) == RowQuickSaveBar;

    private bool QuickConfigEnabled => ConfigValue(RowQuickConfigBar, RowQuickConfigBar) == RowQuickConfigBar;

    private void BuildQuickConfig()
    {
        if (_originalGame)
        {
            return;
        }

        _quickConfig = new Control { MouseFilter = MouseFilterEnum.Ignore, Visible = false };
        _ui.AddChild(_quickConfig);
        RefreshQuickConfig();
        _quickConfig.Position = new Vector2(QuickConfigHiddenX, _quickConfig.Position.Y);
    }

    // When open, the visible edge of the image sits against the left edge of the window.
    private float _quickConfigOpenX;

    private float QuickConfigHiddenX => _quickConfigOpenX - (_quickConfigRect.Position.X + _quickConfigRect.Size.X) - 4;

    private void RefreshQuickConfig()
    {
        if (_quickConfig == null || !IsInstanceValid(_quickConfig))
        {
            return;
        }

        foreach (Node child in _quickConfig.GetChildren())
        {
            child.QueueFree();
        }

        if (_quickConfigAnimation == -2)
        {
            _quickConfigAnimation = FindQuickConfigBackground();
        }

        if (_quickConfigAnimation < 0)
        {
            // Without a recognisable background nothing is shown (better than a broken panel).
            _quickConfigRect = new Rect2();
            return;
        }

        TextureRect back = UiPicture(_quickConfig, _quickConfigAnimation, Vector2.Zero);
        back.MouseFilter = MouseFilterEnum.Stop;
        _quickConfigRect = new Rect2(back.Position, back.Size);
        // Transparent margin on the left of the image (shadow/border) is subtracted.
        int clearLeft = 0;
        int clearBottom = 0;
        if (back.Texture?.GetImage() is Image picture && !picture.IsEmpty())
        {
            Rect2I used = picture.GetUsedRect();
            float scale = back.Size.X / Math.Max(1, picture.GetWidth());
            clearLeft = (int)Math.Round(used.Position.X * scale);
            clearBottom = (int)Math.Round((picture.GetHeight() - used.End.Y) * scale);
        }

        _quickConfigOpenX = -(back.Position.X + clearLeft);

        // Anchored to the bottom-left corner: the visible edge touches the bottom of the window.
        float y = Screen.Y - (back.Position.Y + back.Size.Y) + clearBottom;
        _quickConfig.Position = new Vector2(_quickConfig.Position.X, y);

        if (!_quickConfigTraced)
        {
            _quickConfigTraced = true;
            var label = UiTexture(294);
            Trace($"## quick-options panel: anim {_quickConfigAnimation} {back.Position}+{back.Size}, " +
                  $"piece 294 {(label == null ? "missing" : label.Value.Texture.GetSize().ToString())}");
        }

        void Radio(int firstRow, int firstValue, int count, int current, Action<int> set)
        {
            for (int i = 0; i < count; i++)
            {
                object[] data = ButtonRow(firstRow + i);
                int value = firstValue + i;
                bool on = value == current;
                UiButton(_quickConfig, on ? (int)data[3] : (int)data[4], new Vector2((int)data[0], (int)data[1]), () =>
                {
                    set(value);
                    Callable.From(RefreshQuickConfig).CallDeferred();
                }, (string)data[6]);
            }
        }

        Radio(46, RowScreenMode, 3, Math.Clamp(ConfigValue(RowScreenMode, 90), 88, 90), value => SetConfig(RowScreenMode, value));
        Radio(49, RowSkipMode, 2, SkipReadOnly ? 169 : 168, value => SetConfig(RowSkipMode, value));
        Slider(_quickConfig, 51, Vector2.Zero, RowTextSpeed, 70, arrows: false);
        Slider(_quickConfig, 52, Vector2.Zero, RowWindowAlpha, 100, arrows: false);
        Slider(_quickConfig, 53, Vector2.Zero, RowVoiceSpeed, 0, arrows: false);
        Slider(_quickConfig, 54, Vector2.Zero, RowMasterVolume, 100, arrows: false);

        object[] check = ButtonRow(55);
        var at = new Vector2((int)check[0], (int)check[1]);
        // Column 5 (294, "クイック設定・カーソル"): row highlight on hover; the "Disable Quick Options Bar"
        // label is already part of the background.
        TextureRect cursor = UiPicture(_quickConfig, (int)check[5], at);
        cursor.Visible = false;
        // Column 4 = unticked box (always shown that way); ticking it disables the panel, which
        // only comes back with "Enable" in the config menu.
        UiButton(_quickConfig, (int)check[4], at, () =>
        {
            SetConfig(RowQuickConfigBar, RowQuickConfigBar + 1);
            _quickConfigOpen = false;
        }, (string)check[6]);
        if (_quickConfig.GetChild(_quickConfig.GetChildCount() - 1) is TextureRect box)
        {
            box.MouseEntered += () => cursor.Visible = true;
            box.MouseExited += () => cursor.Visible = false;
        }
    }

    // The panel background is the Interface.spm animation named クイック設定パネル (287 in A-4). As a
    // fallback, the animation with the size of the original panel (about 215x270) closest to its
    // pieces (288-294) is used. With --trace the full list is written to
    // debug_run/interface_anims.txt.
    private int FindQuickConfigBackground()
    {
        if (_game?.Interface is not { } spm)
        {
            return -1;
        }

        for (int i = 0; i < spm.Animations.Count; i++)
        {
            if (spm.Animations[i].Name.Contains("クイック設定パネル"))
            {
                Trace($"## quick-options panel: background {i} (by name)");
                return i;
            }
        }

        var dump = _trace != null ? new System.Text.StringBuilder() : null;
        int best = -1;
        int bestDistance = int.MaxValue;
        for (int i = 0; i < spm.Animations.Count; i++)
        {
            var frames = _game.InterfaceAnimation(i);
            int pattern = frames.Count > 0 ? frames[0].Pattern : -1;
            if (pattern < 0 || pattern >= spm.Patterns.Count)
            {
                dump?.AppendLine($"{i}\t{spm.Animations[i].Name}\t-");
                continue;
            }

            Rect2I bounds = spm.Patterns[pattern].Bounds;
            dump?.AppendLine($"{i}\t{spm.Animations[i].Name}\tpattern {pattern}\t{bounds.Size.X}x{bounds.Size.Y}\tat {bounds.Position.X},{bounds.Position.Y}\t{frames.Count} frames");
            if (bounds.Size.X is >= 190 and <= 260 && bounds.Size.Y is >= 230 and <= 320)
            {
                int distance = Math.Abs(i - 291);
                if (distance < bestDistance)
                {
                    best = i;
                    bestDistance = distance;
                }
            }
        }

        if (dump != null)
        {
            try
            {
                string dir = ProjectSettings.GlobalizePath(DebugDir);
                System.IO.Directory.CreateDirectory(dir);
                System.IO.File.WriteAllText(System.IO.Path.Combine(dir, "interface_anims.txt"), dump.ToString());
            }
            catch (Exception exception)
            {
                Trace($"## interface_anims.txt: could not write ({exception.Message})");
            }
        }

        Trace($"## quick-options panel: background candidate {best}");
        return best;
    }

    private void UpdateQuickConfig(double delta)
    {
        if (_quickConfig == null || !IsInstanceValid(_quickConfig))
        {
            return;
        }

        bool inGame = _vm != null && !IsSystemScript(_vm.ScriptName) && !_menuOpen && !_mobile;
        bool show = inGame && !_windowHidden && QuickConfigEnabled && _quickConfigRect.Size.X > 0;
        if (!show)
        {
            _quickConfig.Visible = false;
            _quickConfigOpen = false;
            _quickConfig.Position = new Vector2(QuickConfigHiddenX, _quickConfig.Position.Y);
            return;
        }

        Vector2 mouse = _stage.GetLocalMousePosition();
        var panel = new Rect2(_quickConfig.Position + _quickConfigRect.Position, _quickConfigRect.Size).Grow(6);
        bool corner = !_pad.Active && mouse.X >= 0 && mouse.X < 24 && mouse.Y > panel.Position.Y && mouse.Y < 600;
        bool inside = _quickConfigOpen && panel.HasPoint(mouse);
        bool dragging = _quickConfigOpen && Input.IsMouseButtonPressed(MouseButton.Left);
        bool open = corner || inside || dragging;
        if (open && !_quickConfigOpen)
        {
            RefreshQuickConfig();
        }

        _quickConfigOpen = open;
        float target = open ? _quickConfigOpenX : QuickConfigHiddenX;
        float x = Mathf.MoveToward(_quickConfig.Position.X, target, (float)delta * 900);
        _quickConfig.Position = new Vector2(x, _quickConfig.Position.Y);
        _quickConfig.Visible = x > QuickConfigHiddenX + 0.5f;
    }
}
