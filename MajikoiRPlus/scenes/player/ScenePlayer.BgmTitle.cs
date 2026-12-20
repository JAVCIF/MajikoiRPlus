using Godot;

namespace MajikoiRPlus.Player;

// Fork (Majikoi R+): título de la canción como en la serie A original. Al empezar una pista
// dentro de una escena sale arriba a la derecha unos segundos; con un menú abierto (config,
// guardar, cargar…) se queda fijo para saber qué se está oyendo. La imagen sale de
// PlayBGMName.spm (una animación por pista, ya traducida por el parche).
public partial class ScenePlayer
{
    private const string BgmTitleSpm = "PlayBGMName.spm";
    private const float BgmTitleSeconds = 3f;
    private const float BgmTitleFade = 0.5f;

    private TextureRect? _bgmTitle;
    private Tween? _bgmTitleTween;
    private int _bgmTitleNumber = -1;
    private bool _bgmTitleTraced;

    private bool BgmTitleEnabled => _a1Game && !_originalGame && _game != null;

    private bool PrepareBgmTitle()
    {
        if (!BgmTitleEnabled || _bgmNumber < 0 || !_bgm.Playing || _ui == null)
        {
            return false;
        }

        if (_bgmTitleNumber != _bgmNumber || _bgmTitle == null || !IsInstanceValid(_bgmTitle))
        {
            var frame = _game!.RenderSpm(BgmTitleSpm, _bgmNumber) ?? _game.RenderSpm("BGMName.spm", _bgmNumber);
            if (frame is not var (image, origin))
            {
                if (!_bgmTitleTraced)
                {
                    Trace($"## título de canción: {BgmTitleSpm} no tiene la animación {_bgmNumber}");
                    _bgmTitleTraced = true;
                }

                return false;
            }

            if (_bgmTitle == null || !IsInstanceValid(_bgmTitle))
            {
                _bgmTitle = new TextureRect { MouseFilter = Control.MouseFilterEnum.Ignore, ZIndex = 600, Visible = false };
                _ui.AddChild(_bgmTitle);
            }

            _bgmTitle.Texture = ImageTexture.CreateFromImage(image);
            _bgmTitle.Size = new Vector2(image.GetWidth(), image.GetHeight());
            // Si el SPM trae la posición en pantalla, se usa; si no, arriba a la derecha.
            bool placed = origin.X > 0 && origin.Y >= 0 && origin.X + image.GetWidth() <= Screen.X + 1 && origin.Y < 80;
            _bgmTitle.Position = placed ? new Vector2(origin.X, origin.Y) : new Vector2(Screen.X - image.GetWidth() - 8, 4);
            _bgmTitleNumber = _bgmNumber;
            Trace($"## título de canción: anim {_bgmNumber} {image.GetWidth()}x{image.GetHeight()} origen {origin} en {_bgmTitle.Position}");
        }

        return true;
    }

    // Al empezar una pista dentro de una escena (no en el título ni en los menús del sistema).
    private void FlashBgmTitle()
    {
        if (_menuOpen || _vm == null || IsSystemScript(_vm.ScriptName) || !PrepareBgmTitle())
        {
            return;
        }

        _bgmTitleTween?.Kill();
        _bgmTitle!.Modulate = Colors.White;
        _bgmTitle.Visible = true;
        _bgmTitleTween = _bgmTitle.CreateTween();
        _bgmTitleTween.TweenInterval(BgmTitleSeconds);
        _bgmTitleTween.TweenProperty(_bgmTitle, "modulate:a", 0f, BgmTitleFade);
        TextureRect shown = _bgmTitle;
        _bgmTitleTween.TweenCallback(Callable.From(() => shown.Visible = false));
    }

    // Con un menú abierto, el título queda fijo.
    private void PinBgmTitle(bool pinned)
    {
        if (pinned)
        {
            if (!PrepareBgmTitle())
            {
                return;
            }

            _bgmTitleTween?.Kill();
            _bgmTitle!.Modulate = Colors.White;
            _bgmTitle.Visible = true;
            return;
        }

        if (_bgmTitle != null && IsInstanceValid(_bgmTitle) && (_bgmTitleTween == null || !_bgmTitleTween.IsRunning()))
        {
            _bgmTitle.Visible = false;
        }
    }
}
