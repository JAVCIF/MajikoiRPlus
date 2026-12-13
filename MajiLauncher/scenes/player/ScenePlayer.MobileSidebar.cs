using System;
using Godot;
using MajiRemake.Game;

namespace MajiRemake.Player;

public partial class ScenePlayer
{
    private Button? _mobilePin;
    private TextureRect? _mobilePinArt;
    private bool? _mobilePinned;
    private bool _mobileRevealed;
    private float _mobileSlide = 1;
    private float _mobileSlideTarget = 1;
    private Tween? _mobileSlideTween;
    private Vector2 _mobileLeftHome;
    private Vector2 _mobileRightHome;
    private Vector2 _mobilePinHome;
    private float _mobileSideWidth;
    private Rect2 _mobileStageRect;
    private bool _mobileSwallowRelease;

    private bool MobilePinned
    {
        get => _mobilePinned ??= GameIdentity.MobileSidebarPinned;
        set
        {
            _mobilePinned = value;
            GameIdentity.MobileSidebarPinned = value;
        }
    }

    private void BuildMobilePin()
    {
        if (_mobileRoot == null)
        {
            return;
        }

        _mobilePin = new Button
        {
            FocusMode = FocusModeEnum.None,
            ClipContents = true,
            ActionMode = BaseButton.ActionModeEnum.Press,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        _mobilePin.AddThemeStyleboxOverride("normal", MobileBox(false));
        _mobilePin.AddThemeStyleboxOverride("hover", MobileBox(false));
        _mobilePin.AddThemeStyleboxOverride("pressed", MobileBox(true));
        _mobilePin.AddThemeStyleboxOverride("focus", new StyleBoxEmpty());
        _mobilePin.AddThemeFontOverride("font", PhoneUiFont);
        _mobilePin.AddThemeColorOverride("font_color", Colors.White);
        _mobilePinArt = new TextureRect
        {
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = MouseFilterEnum.Ignore,
            TextureFilter = TextureFilterEnum.Linear,
        };
        _mobilePinArt.SetAnchorsPreset(LayoutPreset.FullRect);
        _mobilePinArt.OffsetLeft = 4;
        _mobilePinArt.OffsetRight = -4;
        _mobilePinArt.OffsetTop = 4;
        _mobilePinArt.OffsetBottom = -4;
        _mobilePin.AddChild(_mobilePinArt);
        _mobileRoot.AddChild(_mobilePin);
        RefreshMobilePin();
    }

    private void RefreshMobilePin()
    {
        if (_mobilePin == null || _mobilePinArt == null)
        {
            return;
        }

        object[] row = ButtonRow(3);
        int animation = row.Length > 4 && row[MobilePinned ? 4 : 3] is int a ? a : -1;
        Texture2D? art = animation >= 0 ? TrimmedArt(UiTexture(animation)?.Texture) : null;
        _mobilePinArt.Texture = art;
        _mobilePin.Text = art == null ? (MobilePinned ? "●" : "○") : "";
        _mobilePin.TooltipText = MobilePinned ? MobileText("Unpin", "固定解除") : MobileText("Pin", "固定");
    }

    private static Texture2D? TrimmedArt(Texture2D? texture)
    {
        if (texture?.GetImage() is not Image image || image.IsEmpty())
        {
            return texture;
        }

        if (image.IsCompressed())
        {
            image.Decompress();
        }

        Rect2I used = image.GetUsedRect();
        return used.Size.X <= 0 || used.Size == image.GetSize()
            ? texture
            : new AtlasTexture { Atlas = texture, Region = new Rect2(used.Position, used.Size) };
    }

    private void PlaceMobilePin(Rect2 safe, float side, float gap, Rect2 stage)
    {
        _mobileSideWidth = side;
        _mobileStageRect = stage;
        if (_mobileLeft != null)
        {
            _mobileLeftHome = _mobileLeft.Position;
        }

        if (_mobileRight != null)
        {
            _mobileRightHome = _mobileRight.Position;
        }

        if (_mobilePin != null)
        {
            float size = Math.Clamp((side - 2 * gap) * 0.4f, 36, 72);
            _mobilePin.Size = new Vector2(size, size);
            _mobilePin.AddThemeFontSizeOverride("font_size", (int)(size * 0.5f));
            _mobilePinHome = new Vector2(safe.Position.X + (side - size) / 2, safe.Position.Y + gap);
            _mobilePin.Position = _mobilePinHome;
        }

        ApplyMobileSlide(_mobileSlide);
    }

    private void ApplyMobileSlide(float shown)
    {
        _mobileSlide = shown;
        float away = (1 - shown) * (_mobileSideWidth + 8);
        if (_mobileLeft != null)
        {
            _mobileLeft.Position = _mobileLeftHome - new Vector2(away, 0);
        }

        if (_mobileRight != null)
        {
            _mobileRight.Position = _mobileRightHome + new Vector2(away, 0);
        }

        if (_mobilePin != null)
        {
            _mobilePin.Position = _mobilePinHome - new Vector2(away, 0);
        }
    }

    private void UpdateMobileSidebar(bool inGame, bool menu)
    {
        if (_mobilePin == null)
        {
            return;
        }

        _mobilePin.Visible = !_portrait && inGame && !menu;
        if (!inGame)
        {
            _mobileRevealed = false;
        }

        float target = _portrait || menu || MobilePinned || _mobileRevealed ? 1 : 0;
        if (Mathf.IsEqualApprox(target, _mobileSlideTarget))
        {
            return;
        }

        _mobileSlideTarget = target;
        _mobileSlideTween?.Kill();
        _mobileSlideTween = CreateTween();
        _mobileSlideTween.TweenMethod(Callable.From<float>(ApplyMobileSlide), _mobileSlide, target, 0.22)
            .SetTrans(Tween.TransitionType.Cubic).SetEase(target > 0 ? Tween.EaseType.Out : Tween.EaseType.In);
    }

    private bool MobileSidebarTap(InputEvent @event)
    {
        if (!_mobile || _portrait || _menuOpen || @event is not InputEventMouseButton { ButtonIndex: MouseButton.Left } click)
        {
            return false;
        }

        if (!click.Pressed)
        {
            if (_mobileSwallowRelease)
            {
                _mobileSwallowRelease = false;
                return true;
            }

            return false;
        }

        if (_mobilePin != null && _mobilePin.IsVisibleInTree() && _mobilePin.GetGlobalRect().HasPoint(click.Position))
        {
            MobilePinned = !MobilePinned;
            _mobileRevealed = false;
            RefreshMobilePin();
            _mobileSwallowRelease = true;
            return true;
        }

        if (MobilePinned || _vm == null || IsSystemScript(_vm.ScriptName) || _choiceBox.Visible)
        {
            return false;
        }

        if (!_mobileRevealed)
        {
            if (_mobileStageRect.HasPoint(click.Position))
            {
                return false;
            }

            _mobileRevealed = true;
            _mobileSwallowRelease = true;
            return true;
        }

        foreach (var (button, _) in _mobileButtons)
        {
            if (button.IsVisibleInTree() && button.GetGlobalRect().HasPoint(click.Position))
            {
                return false;
            }
        }

        _mobileRevealed = false;
        _mobileSwallowRelease = true;
        return true;
    }
}
