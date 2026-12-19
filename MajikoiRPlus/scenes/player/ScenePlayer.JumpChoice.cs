using Godot;
using Nexas.Runtime;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private bool _jumpToChoice;
    private bool _jumpFirstClick;
    private CanvasLayer? _jumpCover;

    private void SkipToNextChoice()
    {
        if (_jumpToChoice || _vm == null || _menuOpen || _choiceBox.Visible || IsSystemScript(_vm.ScriptName))
        {
            return;
        }

        SetAutoMode(false);
        SetSkipMode(false);
        _jumpToChoice = true;
        _jumpFirstClick = true;

        Image screen = GetViewport().GetTexture().GetImage();
        _jumpCover = new CanvasLayer { Layer = 120 };
        var picture = new TextureRect
        {
            Texture = ImageTexture.CreateFromImage(screen),
            MouseFilter = Control.MouseFilterEnum.Stop,
            StretchMode = TextureRect.StretchModeEnum.Scale,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
        };
        picture.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        _jumpCover.AddChild(picture);
        AddChild(_jumpCover);
        AudioServer.SetBusMute(0, true);
    }

    private void JumpStep()
    {
        if (!_jumpToChoice || _vm == null)
        {
            return;
        }

        ulong end = Time.GetTicksMsec() + 30;
        while (_jumpToChoice && Time.GetTicksMsec() < end)
        {
            if (_vm.Finished || _menuOpen || _choiceBox.Visible || OgSelecting)
            {
                EndJump(false);
                return;
            }

            if (_waitingVoice)
            {
                _waitingVoice = false;
                _vm.Resume(ScriptValue.Zero);
                continue;
            }

            if (_waitingEffects)
            {
                foreach (Tween tween in _waitTweens)
                {
                    if (tween.IsValid())
                    {
                        tween.CustomStep(1000);
                    }
                }

                FinishOriginalEffects();
                _waitTweens.Clear();
                _waitingEffects = false;
                EndOriginalWait();
                _vm.Resume(ScriptValue.Zero);
                continue;
            }

            if (_waitingClick)
            {
                if (!_jumpFirstClick && !_system.Read.Contains(_currentReadKey))
                {
                    EndJump(true);
                    return;
                }

                _jumpFirstClick = false;
                Advance();
                continue;
            }

            if (_vm.Paused)
            {
                return;
            }

            _vm.Run(200_000);
        }
    }

    private void EndJump(bool unread)
    {
        _jumpToChoice = false;
        _jumpFirstClick = false;
        FinishTyping();
        AudioServer.SetBusMute(0, false);
        _voice.Stop();
        if (unread && _lastVoice.Length > 0)
        {
            PlayVoice(_lastVoice);
        }

        _jumpCover?.QueueFree();
        _jumpCover = null;
        if (unread)
        {
            ShowJumpNotice();
        }
    }

    private Label? _jumpNotice;

    // Fork: aviso como el del motor original (未読文はジャンプできません) cuando el salto
    // se detiene por texto no leído, en vez de quedarse parado sin explicación.
    private void ShowJumpNotice()
    {
        if (_jumpNotice == null)
        {
            _jumpNotice = new Label
            {
                Position = new Vector2(4, Screen.Y - 30),
                ZIndex = 450,
                MouseFilter = Control.MouseFilterEnum.Ignore,
            };
            _jumpNotice.AddThemeColorOverride("font_color", new Color(1f, 0.25f, 0.25f));
            _jumpNotice.AddThemeColorOverride("font_shadow_color", Colors.Black);
            _jumpNotice.AddThemeConstantOverride("shadow_offset_x", 1);
            _jumpNotice.AddThemeConstantOverride("shadow_offset_y", 1);
            _jumpNotice.AddThemeFontSizeOverride("font_size", 16);
            _stage.AddChild(_jumpNotice);
        }

        _jumpNotice.Text = _system.Language == MajikoiRPlus.Game.LanguagePacks.Japanese
            ? "未読文はジャンプできません"
            : "Unread text can't be jumped";
        _jumpNotice.Modulate = Colors.White;
        _jumpNotice.Visible = true;
        Tween tween = _jumpNotice.CreateTween();
        tween.TweenInterval(2.0);
        tween.TweenProperty(_jumpNotice, "modulate:a", 0.0f, 0.4);
        Label notice = _jumpNotice;
        tween.TweenCallback(Callable.From(() => notice.Visible = false));
    }
}
