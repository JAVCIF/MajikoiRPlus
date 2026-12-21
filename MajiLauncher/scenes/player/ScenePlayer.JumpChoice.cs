using Godot;
using Nexas.Runtime;

namespace MajiRemake.Player;

public partial class ScenePlayer
{
    private bool _jumpToChoice;
    private bool _jumpFirstClick;
    private CanvasLayer? _jumpCover;

    private void SkipToNextChoice()
    {
        // Not during the selection phase either (choosing who to go out with, maps), like the original.
        bool selecting = OgSelecting || (_waitingButton && _vm != null && !IsSystemScript(_vm.ScriptName));
        if ((_choiceBox.Visible || selecting) && !_jumpToChoice && !_menuOpen)
        {
            Notice("選択肢ではジャンプできません");
            return;
        }

        if (_jumpToChoice || _vm == null || _menuOpen || _choiceBox.Visible || IsSystemScript(_vm.ScriptName))
        {
            return;
        }

        // Like the original: with "skip read text only", an unread current line stops the jump before it
        // starts (notice only). With "skip all" it asks for confirmation and also skips unread text.
        // With "skip read text only" it does not start between lines either (transitions, effects): what
        // follows may be unread and the jump would move the scene before stopping.
        if (!JumpSkipsUnread && (!_waitingClick || !_system.Read.Contains(_currentReadKey)))
        {
            Notice("未読文はジャンプできません");
            return;
        }

        // The picture covering the screen is taken a moment later, without the confirmation window.
        Confirm(24, () => GetTree().CreateTimer(0.05).Timeout += StartJump, AskNextChoice);
    }

    private bool JumpSkipsUnread => !SkipReadOnly || _skipAll;

    private void StartJump()
    {
        if (_jumpToChoice || _vm == null || _menuOpen || _choiceBox.Visible)
        {
            return;
        }

        SetAutoMode(false);
        SetSkipMode(false);
        _jumpToChoice = true;
        _jumpFirstClick = true;
        _jumpStarted = Time.GetTicksMsec();
        _jumpLines = 0;
        _jumpFrames = 0;
        _jumpBusyUsec = _jumpMessageUsec = _jumpPointUsec = 0;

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
        // Nothing is drawn under the picture while the jump lasts (saves every frame on Android).
        _stage.Visible = false;
    }

    private void JumpStep()
    {
        if (!_jumpToChoice || _vm == null)
        {
            return;
        }

        ulong busyFrom = Time.GetTicksUsec();
        _jumpFrames++;
        try
        {
            JumpSlice();
        }
        finally
        {
            _jumpBusyUsec += Time.GetTicksUsec() - busyFrom;
        }
    }

    // To measure where the jump time goes (written to the trace when it ends).
    private int _jumpFrames;
    private ulong _jumpBusyUsec, _jumpMessageUsec, _jumpPointUsec;

    private void JumpSlice()
    {
        if (!_jumpToChoice || _vm == null)
        {
            return;
        }

        // The screen is covered by a still picture: more time per frame can be spent so the jump ends sooner.
        ulong end = Time.GetTicksMsec() + 250;
        while (_jumpToChoice && Time.GetTicksMsec() < end)
        {
            // It also stops at a selection screen (map, choosing who to go out with): it waits for a script button.
            if (_vm.Finished || _menuOpen || _choiceBox.Visible || OgSelecting || _waitingButton)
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
                if (!_jumpFirstClick && !JumpSkipsUnread && !_system.Read.Contains(_currentReadKey))
                {
                    EndJump(true);
                    return;
                }

                _jumpFirstClick = false;
                _jumpLines++;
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

    private ulong _jumpStarted;
    private int _jumpLines;

    private void EndJump(bool unread)
    {
        Trace($"## jump to the choice: {_jumpLines} lines in {Time.GetTicksMsec() - _jumpStarted} ms; {_jumpFrames} frames, {_jumpBusyUsec / 1000} ms working, {_jumpMessageUsec / 1000} ms in messages, {_jumpPointUsec / 1000} ms in backlog points");
        _jumpToChoice = false;
        _jumpFirstClick = false;
        _stage.Visible = true;
        BuildPendingStands();
        RenderPendingJumpMessage();
        FinishTyping();
        AudioServer.SetBusMute(0, false);
        _voice.Stop();
        if (unread && _lastVoice.Length > 0)
        {
            PlayVoice(_lastVoice);
        }

        // The picture fades out instead of vanishing at once.
        if (_jumpCover?.GetChild(0) is TextureRect picture)
        {
            CanvasLayer cover = _jumpCover;
            picture.MouseFilter = Control.MouseFilterEnum.Ignore;
            Tween fade = CreateTween();
            fade.TweenProperty(picture, "modulate:a", 0f, 0.15);
            fade.TweenCallback(Callable.From(cover.QueueFree));
        }
        else
        {
            _jumpCover?.QueueFree();
        }

        _jumpCover = null;
        if (unread)
        {
            Notice("未読文はジャンプできません");
        }
        else if (_choiceBox.Visible || OgSelecting || _waitingButton)
        {
            Notice("次の選択肢まで進みました");
        }
    }
}
