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
        // En la fase de selección (elegir con quién salir, mapas) tampoco se puede, como en el original.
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

        // Como el original: con "saltar solo lo leído", si la línea actual no está leída el salto no
        // arranca (solo el aviso). Con "saltar todo" pide confirmación y salta también lo no leído.
        // Con "saltar solo lo leído" tampoco arranca entre líneas (transiciones, efectos): no se sabe si lo
        // que sigue está leído y el salto movería la escena antes de detenerse.
        if (!JumpSkipsUnread && (!_waitingClick || !_system.Read.Contains(_currentReadKey)))
        {
            Notice("未読文はジャンプできません");
            return;
        }

        // La foto que tapa la pantalla se toma un momento después, sin la ventana de confirmación.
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
        // Debajo de la foto no se dibuja nada mientras dura el salto (ahorra cada fotograma en Android).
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

    // Para medir dónde se va el tiempo del salto (se anota en el trace al terminar).
    private int _jumpFrames;
    private ulong _jumpBusyUsec, _jumpMessageUsec, _jumpPointUsec;

    private void JumpSlice()
    {
        if (!_jumpToChoice || _vm == null)
        {
            return;
        }

        // La pantalla está tapada con una foto fija: se puede gastar más tiempo por fotograma y terminar antes.
        ulong end = Time.GetTicksMsec() + 250;
        while (_jumpToChoice && Time.GetTicksMsec() < end)
        {
            // También para en una pantalla de selección (mapa, elegir con quién salir): espera un botón del script.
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
        Trace($"## salto a la decisión: {_jumpLines} líneas en {Time.GetTicksMsec() - _jumpStarted} ms; {_jumpFrames} fotogramas, {_jumpBusyUsec / 1000} ms trabajando, {_jumpMessageUsec / 1000} ms en mensajes, {_jumpPointUsec / 1000} ms en puntos de backlog");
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

        // La foto se desvanece en vez de desaparecer de golpe.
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
