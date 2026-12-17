using System;
using System.Collections.Generic;
using Godot;
using MajiRemake.Game;

namespace MajiRemake.Player;

public partial class ScenePlayer
{
    public static bool MobileUi => OS.HasFeature("mobile");

    private bool _mobile;
    private bool _portrait;
    private Control? _mobileRoot;
    private VBoxContainer? _mobileLeft;
    private VBoxContainer? _mobileRight;
    private GridContainer? _mobileGrid;
    private NinePatchRect? _mobilePanel;
    private Label? _mobileName;
    private Label? _mobileText;
    private TextureRect? _mobileClick;
    private Button? _mobileBack;
    private readonly List<(Button Button, Func<bool>? Lit)> _mobileButtons = new();
    private Color _mobileTint = new(0.08f, 0.12f, 0.22f);
    private float _mobileFontScale = 1;
    private float _mobileLaidScale = -1;

    private Font PhoneUiFont => _originalGame ? OgButtonFont : _font;

    private Font PhoneTextFont => _originalGame ? OriginalTextFont : MessageFont;

    private string MobileText(string english, string japanese) =>
        _system.Language == LanguagePacks.Japanese ? japanese : english;

    private void PrepareMobileWindow()
    {
        _mobile = MobileUi;
        if (_mobile)
        {
            GetWindow().ContentScaleMode = Window.ContentScaleModeEnum.Disabled;
        }
    }

    private void BuildMobileUi()
    {
        if (!_mobile || _mobileRoot != null)
        {
            return;
        }

        _mobileTint = WindowTint();
        _mobileRoot = new Control { MouseFilter = MouseFilterEnum.Ignore, ZIndex = 3500 };
        _mobileRoot.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(_mobileRoot);

        _mobileLeft = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore, Alignment = BoxContainer.AlignmentMode.Center };
        _mobileRight = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore, Alignment = BoxContainer.AlignmentMode.Center };
        _mobileGrid = new GridContainer { Columns = 6, MouseFilter = MouseFilterEnum.Ignore };
        _mobileRoot.AddChild(_mobileLeft);
        _mobileRoot.AddChild(_mobileRight);
        _mobileRoot.AddChild(_mobileGrid);

        _mobilePanel = new NinePatchRect
        {
            Texture = _window.Texture,
            PatchMarginLeft = 40,
            PatchMarginRight = 40,
            PatchMarginTop = 40,
            PatchMarginBottom = 40,
            MouseFilter = MouseFilterEnum.Ignore,
            Visible = false,
        };
        _mobileRoot.AddChild(_mobilePanel);
        _mobileName = new Label { MouseFilter = MouseFilterEnum.Ignore };
        _mobileText = new Label
        {
            MouseFilter = MouseFilterEnum.Ignore,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            VerticalAlignment = VerticalAlignment.Top,
            ClipText = true,
        };
        _mobileClick = new TextureRect { MouseFilter = MouseFilterEnum.Ignore, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize };
        _mobilePanel.AddChild(_mobileName);
        _mobilePanel.AddChild(_mobileText);
        _mobilePanel.AddChild(_mobileClick);

        var save = MobileButton(11, MobileText("Save", "セーブ"), () => OpenSaveLoad(true, null));
        var load = MobileButton(12, MobileText("Load", "ロード"), () => OpenSaveLoad(false, null));
        var quickSave = MobileButton(-1, MobileText("Q.Save", "Qセーブ"), MobileQuickSave);
        var quickLoad = MobileButton(-1, MobileText("Q.Load", "Qロード"), MobileQuickLoad);
        var config = MobileButton(13, MobileText("Config", "設定"), () => OpenConfig(null));
        var choice = MobileButton(6, MobileText("◀ Choice", "前の選択肢"), JumpToPreviousChoice);
        var log = MobileButton(7, MobileText("Log", "ログ"), OpenBacklog);
        var auto = MobileButton(8, MobileText("Auto", "オート"), () => SetAutoMode(!_autoMode), () => _autoMode);
        var skip = MobileButton(9, MobileText("Skip", "スキップ"), () => SetSkipMode(!_skipMode), () => _skipMode && !_skipToChoice);
        var skipChoice = MobileButton(10, MobileText("Skip ▶", "次の選択肢"), SkipToNextChoice, () => _skipToChoice);
        var voice = MobileButton(5, MobileText("Voice", "ボイス"), () =>
        {
            if (_lastVoice.Length > 0)
            {
                PlayVoice(_lastVoice);
            }
        });
        var hide = MobileButton(4, MobileText("Hide", "消す"), () => SetMessageHidden(!_windowHidden), () => _windowHidden);
        _mobileBack = MobileButton(-1, MobileText("Back", "戻る"), MobileBack);

        _mobileOrder = new[] { save, load, quickSave, quickLoad, config, choice, log, auto, skip, skipChoice, voice, hide };
        BuildMobilePin();
        FitStage();
    }

    private Button[] _mobileOrder = Array.Empty<Button>();
    private readonly Dictionary<Button, Action> _mobileActions = new();
    private bool _mobileButtonRelease;

    private Button MobileButton(int row, string text, Action onPress, Func<bool>? lit = null)
    {
        var button = new Button
        {
            FocusMode = FocusModeEnum.None,
            ClipContents = true,
            ActionMode = BaseButton.ActionModeEnum.Press,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        button.AddThemeStyleboxOverride("normal", MobileBox(false));
        button.AddThemeStyleboxOverride("hover", MobileBox(false));
        button.AddThemeStyleboxOverride("pressed", MobileBox(true));
        button.AddThemeStyleboxOverride("disabled", MobileBox(false));
        button.AddThemeStyleboxOverride("focus", new StyleBoxEmpty());

        Texture2D? art = row >= 0 && !_originalGame && (int)ButtonRow(row)[3] >= 0 ? UiTexture((int)ButtonRow(row)[3])?.Texture : null;
        if (art != null)
        {
            var picture = new TextureRect
            {
                Texture = art,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                MouseFilter = MouseFilterEnum.Ignore,
                TextureFilter = TextureFilterEnum.Linear,
            };
            picture.SetAnchorsPreset(LayoutPreset.FullRect);
            picture.OffsetLeft = 6;
            picture.OffsetRight = -6;
            picture.OffsetTop = 4;
            picture.OffsetBottom = -4;
            button.AddChild(picture);
            button.TooltipText = text;
        }
        else
        {
            button.Text = text;
            button.AddThemeFontOverride("font", PhoneUiFont);
            button.AddThemeColorOverride("font_color", Colors.White);
            button.AddThemeColorOverride("font_pressed_color", Colors.White);
            button.AddThemeColorOverride("font_hover_color", Colors.White);
        }

        _mobileActions[button] = onPress;
        _mobileButtons.Add((button, lit));
        return button;
    }

    private StyleBoxFlat MobileBox(bool pressed)
    {
        Color fill = pressed ? _mobileTint.Lightened(0.25f) : _mobileTint;
        fill.A = 0.92f;
        var box = new StyleBoxFlat
        {
            BgColor = fill,
            BorderColor = _mobileTint.Lightened(0.55f),
            CornerDetail = 6,
        };
        box.SetBorderWidthAll(2);
        box.SetCornerRadiusAll(10);
        return box;
    }

    private Color WindowTint()
    {
        Image? image = _window.Texture?.GetImage();
        if (image == null || image.IsEmpty())
        {
            return new Color(0.08f, 0.12f, 0.22f);
        }

        if (image.IsCompressed())
        {
            image.Decompress();
        }

        float r = 0, g = 0, b = 0;
        int count = 0;
        int stepX = Math.Max(1, image.GetWidth() / 40);
        int stepY = Math.Max(1, image.GetHeight() / 20);
        for (int y = 0; y < image.GetHeight(); y += stepY)
        {
            for (int x = 0; x < image.GetWidth(); x += stepX)
            {
                Color c = image.GetPixel(x, y);
                if (c.A > 0.5f)
                {
                    r += c.R;
                    g += c.G;
                    b += c.B;
                    count++;
                }
            }
        }

        return count == 0 ? new Color(0.08f, 0.12f, 0.22f) : new Color(r / count, g / count, b / count).Darkened(0.45f);
    }

    private void RefreshMobileButtons()
    {
        foreach (var (button, lit) in _mobileButtons)
        {
            bool on = lit?.Invoke() ?? false;
            button.SelfModulate = on ? new Color(1.5f, 1.4f, 0.9f) : Colors.White;
        }
    }

    private void MobileFit(Vector2 size)
    {
        Rect2 safe = new(Vector2.Zero, size);
        if (OS.HasFeature("mobile"))
        {
            Rect2I area = DisplayServer.GetDisplaySafeArea();
            Rect2 window = new(Vector2.Zero, size);
            if (area.Size.X > 0 && area.Size.Y > 0)
            {
                safe = window.Intersection(new Rect2(area.Position, area.Size));
            }
        }

        _portrait = size.Y > size.X;
        float gap = Math.Max(6, Math.Min(size.X, size.Y) * 0.012f);
        if (!_portrait)
        {
            float bar = Math.Max(safe.Size.X * 0.1f, 72);
            float scale = Math.Min(safe.Size.Y / Screen.Y, (safe.Size.X - 2 * bar) / Screen.X);
            Vector2 stage = Screen * scale;
            _stage.Scale = new Vector2(scale, scale);
            _stage.Position = safe.Position + (safe.Size - stage) / 2;
            float side = (safe.Size.X - stage.X) / 2;
            _mobileFontScale = scale;
            if (_mobileLeft != null && _mobileRight != null)
            {
                float reserve = _mobilePin != null ? Math.Clamp((side - 2 * gap) * 0.4f, 36, 72) + gap : 0;
                PlaceColumn(_mobileLeft, new Rect2(safe.Position.X + gap, safe.Position.Y + gap + reserve, side - 2 * gap, safe.Size.Y - 2 * gap - reserve), 0, gap);
                PlaceColumn(_mobileRight, new Rect2(safe.Position.X + safe.Size.X - side + gap, safe.Position.Y + gap + reserve, side - 2 * gap, safe.Size.Y - 2 * gap - reserve), 6, gap);
            }

            PlaceMobilePin(safe, side, gap, new Rect2(_stage.Position, stage));
        }
        else
        {
            float scale = safe.Size.X / Screen.X;
            _stage.Scale = new Vector2(scale, scale);
            _stage.Position = safe.Position;
            float top = safe.Position.Y + Screen.Y * scale + gap;
            float cell = (safe.Size.X - 7 * gap) / 6;
            float cellHeight = Math.Min(cell * 0.6f, (safe.Size.Y - Screen.Y * scale) * 0.12f);
            float gridHeight = 2 * cellHeight + gap;
            float bottom = safe.Position.Y + safe.Size.Y - gap;
            _mobileFontScale = scale * 1.25f;
            if (_mobileGrid != null)
            {
                foreach (Button button in _mobileBack == null ? (IEnumerable<Button>)_mobileOrder : new List<Button>(_mobileOrder) { _mobileBack })
                {
                    MoveTo(button, _mobileGrid);
                    button.CustomMinimumSize = new Vector2(cell, cellHeight);
                    button.AddThemeFontSizeOverride("font_size", (int)(cellHeight * 0.36f));
                }

                _mobileGrid.AddThemeConstantOverride("h_separation", (int)gap);
                _mobileGrid.AddThemeConstantOverride("v_separation", (int)gap);
                _mobileGrid.Position = new Vector2(safe.Position.X + gap, bottom - gridHeight);
                _mobileGrid.Size = new Vector2(safe.Size.X - 2 * gap, gridHeight);
            }

            if (_mobilePanel != null)
            {
                _mobilePanel.Position = new Vector2(safe.Position.X + gap, top);
                _mobilePanel.Size = new Vector2(safe.Size.X - 2 * gap, Math.Max(80, bottom - gridHeight - gap - top));
            }
        }

        if (_mobileBack != null && !_portrait && _mobileLeft != null)
        {
            MoveTo(_mobileBack, _mobileLeft);
            _mobileBack.CustomMinimumSize = _mobileOrder.Length > 0 ? _mobileOrder[0].CustomMinimumSize : new Vector2(120, 60);
            _mobileBack.AddThemeFontSizeOverride("font_size", (int)(_mobileBack.CustomMinimumSize.Y * 0.34f));
        }

        LayoutMobilePanel();
    }

    private void PlaceColumn(VBoxContainer column, Rect2 area, int first, float gap)
    {
        float height = Math.Min(area.Size.X * 0.62f, (area.Size.Y - 5 * gap) / 6);
        for (int i = first; i < first + 6 && i < _mobileOrder.Length; i++)
        {
            Button button = _mobileOrder[i];
            MoveTo(button, column);
            button.CustomMinimumSize = new Vector2(area.Size.X, height);
            button.AddThemeFontSizeOverride("font_size", (int)(height * 0.34f));
        }

        column.AddThemeConstantOverride("separation", (int)gap);
        column.Position = area.Position;
        column.Size = area.Size;
    }

    private static void MoveTo(Control child, Control? parent)
    {
        if (parent == null || child.GetParent() == parent)
        {
            return;
        }

        child.GetParent()?.RemoveChild(child);
        parent.AddChild(child);
    }

    private void LayoutMobilePanel()
    {
        if (_mobilePanel == null || _mobileName == null || _mobileText == null || _mobileClick == null)
        {
            return;
        }

        _mobileLaidScale = TextScale;
        Font font = PhoneTextFont;
        int size = (int)Math.Round(22 * TextScale * _mobileFontScale);
        Vector2 inner = _mobilePanel.Size;
        float pad = Math.Max(16, size * 0.8f);
        foreach (Label label in new[] { _mobileName, _mobileText })
        {
            label.AddThemeFontOverride("font", font);
            label.AddThemeFontSizeOverride("font_size", size);
            label.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, 0.8f));
            label.AddThemeConstantOverride("shadow_offset_x", 1);
            label.AddThemeConstantOverride("shadow_offset_y", 1);
        }

        _mobileText.AddThemeColorOverride("font_color", Colors.White);
        _mobileText.AddThemeConstantOverride("line_spacing", (int)(size * 0.35f));
        _mobileName.Position = new Vector2(pad, pad * 0.6f);
        _mobileName.Size = new Vector2(inner.X - 2 * pad, size * 1.4f);
        _mobileText.Position = new Vector2(pad, pad * 0.6f + size * 1.6f);
        _mobileText.Size = new Vector2(inner.X - 2 * pad, Math.Max(size, inner.Y - _mobileText.Position.Y - pad));
        _mobileClick.Size = new Vector2(size * 1.4f, size * 1.4f);
        _mobileClick.Position = inner - _mobileClick.Size - new Vector2(pad * 0.5f, pad * 0.4f);
    }

    private void UpdateMobile()
    {
        if (!_mobile || _mobileRoot == null || _vm == null)
        {
            return;
        }

        _controlBar.Visible = false;
        _quickBar.Visible = false;

        bool inGame = !IsSystemScript(_vm.ScriptName) && !_choiceBox.Visible;
        bool menu = _menuOpen;
        foreach (Button button in _mobileOrder)
        {
            button.Visible = inGame && !menu;
        }

        if (_mobileBack != null)
        {
            _mobileBack.Visible = menu;
        }

        UpdateMobileSidebar(inGame, menu);

        if (_mobileLeft != null && _mobileRight != null && _mobileGrid != null)
        {
            _mobileLeft.Visible = !_portrait;
            _mobileRight.Visible = !_portrait;
            _mobileGrid.Visible = _portrait;
        }

        RefreshMobileButtons();
        if (!Mathf.IsEqualApprox(_mobileLaidScale, TextScale))
        {
            LayoutMobilePanel();
        }

        float hidden = _portrait ? 0 : 1;
        foreach (CanvasItem item in new CanvasItem[] { _window, _messageText, _nameText, _clickIcon })
        {
            item.Modulate = new Color(1, 1, 1, hidden);
        }

        if (_mobilePanel == null || _mobileText == null || _mobileName == null || _mobileClick == null)
        {
            return;
        }

        bool show = _portrait && _window.Visible && !menu;
        _mobilePanel.Visible = show;
        if (!show)
        {
            return;
        }

        string join = _system.Language == LanguagePacks.Japanese ? "​" : " ";
        string text = _messageText.Text.Replace("\n", join);
        if (_mobileText.Text != text)
        {
            _mobileText.Text = text;
        }

        _mobileText.VisibleCharacters = _messageText.VisibleCharacters;
        _mobileName.Text = _nameText.Visible ? _nameText.Text : "";
        _mobileName.AddThemeColorOverride("font_color", _nameText.GetThemeColor("font_color"));
        _mobileClick.Texture = _clickIcon.Texture;
        _mobileClick.Visible = _clickIcon.Visible;
    }

    private bool MobileButtonAt(InputEvent @event)
    {
        if (!_mobile || @event is not InputEventMouseButton { ButtonIndex: MouseButton.Left } click)
        {
            return false;
        }

        if (click.Pressed && PhoneMenuOpen)
        {
            return false;
        }

        if (!click.Pressed)
        {
            if (!_mobileButtonRelease)
            {
                return false;
            }

            _mobileButtonRelease = false;
            GetViewport().SetInputAsHandled();
            return true;
        }

        foreach (var (button, _) in _mobileButtons)
        {
            if (!button.IsVisibleInTree() || !button.GetGlobalRect().HasPoint(click.Position) ||
                !_mobileActions.TryGetValue(button, out Action? action))
            {
                continue;
            }

            _mobileButtonRelease = true;
            GetViewport().SetInputAsHandled();
            button.AddThemeStyleboxOverride("normal", MobileBox(true));
            GetTree().CreateTimer(0.12).Timeout += () =>
            {
                if (IsInstanceValid(button))
                {
                    button.AddThemeStyleboxOverride("normal", MobileBox(false));
                }
            };
            action();
            RefreshMobileButtons();
            return true;
        }

        return false;
    }

    private bool MobileFirstTap(int hit)
    {
        if (!_mobile || hit < 0 || hit == _hoverButton)
        {
            return false;
        }

        SetHover(hit);
        return true;
    }

    private void MobileBack()
    {
        if (_phoneViewer != null && IsInstanceValid(_phoneViewer))
        {
            _phoneViewer.QueueFree();
            _phoneViewer = null;
            return;
        }

        if (PhoneMenuOpen && !ConfirmShowing())
        {
            CloseMenu();
            return;
        }

        Vector2 centre = _stage.GetGlobalTransformWithCanvas() * (Screen / 2);
        foreach (bool pressed in new[] { true, false })
        {
            Input.ParseInputEvent(new InputEventMouseButton
            {
                ButtonIndex = MouseButton.Right,
                Pressed = pressed,
                Position = centre,
                GlobalPosition = centre,
            });
        }
    }

    private void MobileQuickSave()
    {
        if (!CanSave)
        {
            return;
        }

        int slot = -1;
        ulong oldest = ulong.MaxValue;
        for (int s = 200; s < 240; s++)
        {
            string path = SlotPath(s, "json");
            if (!FileAccess.FileExists(path))
            {
                slot = s;
                break;
            }

            ulong modified = FileAccess.GetModifiedTime(path);
            if (modified < oldest)
            {
                oldest = modified;
                slot = s;
            }
        }

        Image? thumbnail = TakeThumbnail();
        Confirm(18, () =>
        {
            WriteSlot(slot, thumbnail);
            RefreshQuickBar();
        }, AskQuickSave);
    }

    private void MobileQuickLoad()
    {
        int newest = NewestSlot(200, 240);
        if (newest < 0 || ReadSlot(newest) is not SaveData data)
        {
            return;
        }

        Confirm(19, () => RestoreSave(data), AskQuickLoad);
    }

    public bool HandleCloseRequest()
    {
        ResumePlayer();
        if (_vm == null)
        {
            return false;
        }

        if (_ogExiting)
        {
            QuitGame();
        }
        else if (!ConfirmShowing())
        {
            CloseAllMenus();
            Confirm(27, QuitGame);
        }

        return true;
    }

    public override void _Notification(int what)
    {
        if (what == NotificationWMCloseRequest && !InGameWindow)
        {
            if (!HandleCloseRequest())
            {
                GetTree().Quit();
            }

            return;
        }

        if (what == NotificationWMGoBackRequest && _vm != null)
        {
            if (_menuOpen || _waitingButton || !IsSystemScript(_vm.ScriptName))
            {
                MobileBack();
            }
            else
            {
                Confirm(27, QuitGame);
            }
        }
    }
}
