using System;
using Godot;
using MajikoiRPlus.Game;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private Button? _mobilePin;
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

        _mobilePin = CommandButton(CommandIcon.Pin, "");
        _mobileRoot.AddChild(_mobilePin);
        RefreshMobilePin();
    }

    private void RefreshMobilePin()
    {
        if (_mobilePin == null)
        {
            return;
        }

        _mobilePin.SetPressedNoSignal(MobilePinned);
        _mobilePin.TooltipText = MobilePinned ? MobileText("Unpin", "固定解除") : MobileText("Pin", "固定");
        _mobilePin.QueueRedraw();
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
