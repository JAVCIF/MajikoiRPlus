using Godot;
using MajikoiRPlus.Game;
using Nexas.Formats;
using Nexas.Runtime;

namespace MajikoiRPlus.Player;

// Fork (Majikoi R+): título de la canción como en la serie A original: "♪ nombre" escrito con la
// fuente de mensajes, en celeste con contorno, arriba a la derecha. Al empezar una pista dentro de
// una escena entra con un fundido, se queda unos segundos y se desvanece; con un menú abierto
// (config, guardar, cargar…) se queda fijo y se desvanece al cerrarlo. El nombre sale de la
// columna 1 de BGM.dat (la misma que usa el modo música).
public partial class ScenePlayer
{
    private const float BgmTitleSeconds = 3f;
    private const float BgmTitleFadeIn = 0.35f;
    private const float BgmTitleFadeOut = 0.6f;
    private static readonly Color BgmTitleColor = new(0.62f, 0.88f, 1f);
    private static readonly Color BgmTitleOutline = new(0.04f, 0.1f, 0.22f);

    private Label? _bgmTitle;
    private Tween? _bgmTitleTween;
    private bool _bgmTitlePinned;

    private bool BgmTitleEnabled => _a1Game && !_originalGame && _game != null;

    private bool PrepareBgmTitle()
    {
        if (!BgmTitleEnabled || _bgmNumber < 0 || !_bgm.Playing || _ui == null)
        {
            return false;
        }

        string name = _game!.BgmTitle(_bgmNumber).Trim();
        if (name.Length == 0 || name.StartsWith("BGM ", System.StringComparison.Ordinal))
        {
            return false;
        }

        if (_bgmTitle == null || !IsInstanceValid(_bgmTitle))
        {
            _bgmTitle = new Label
            {
                MouseFilter = Control.MouseFilterEnum.Ignore,
                ZIndex = 600,
                Visible = false,
                HorizontalAlignment = HorizontalAlignment.Right,
                Position = new Vector2(Screen.X - 435, 4),
                Size = new Vector2(400, 30),
            };
            _bgmTitle.AddThemeFontSizeOverride("font_size", 19);
            _bgmTitle.AddThemeColorOverride("font_color", BgmTitleColor);
            _bgmTitle.AddThemeColorOverride("font_outline_color", BgmTitleOutline);
            _bgmTitle.AddThemeConstantOverride("outline_size", 5);
            _ui.AddChild(_bgmTitle);
        }

        _bgmTitle.AddThemeFontOverride("font", MessageFont);
        string text = "♪ " + name;
        if (_bgmTitle.Text != text)
        {
            _bgmTitle.Text = text;
            Trace($"## título de canción: {_bgmNumber} \"{name}\"");
        }

        return true;
    }

    private void FadeBgmTitleIn()
    {
        _bgmTitleTween?.Kill();
        if (!_bgmTitle!.Visible)
        {
            _bgmTitle.Modulate = new Color(1, 1, 1, 0);
            _bgmTitle.Visible = true;
        }

        _bgmTitleTween = _bgmTitle.CreateTween();
        _bgmTitleTween.TweenProperty(_bgmTitle, "modulate:a", 1f, BgmTitleFadeIn);
    }

    private void FadeBgmTitleOut(float delay)
    {
        if (_bgmTitleTween != null && _bgmTitleTween.IsValid())
        {
            _bgmTitleTween.Kill();
        }

        Label shown = _bgmTitle!;
        _bgmTitleTween = shown.CreateTween();
        if (delay > 0)
        {
            _bgmTitleTween.TweenInterval(delay);
        }

        _bgmTitleTween.TweenProperty(shown, "modulate:a", 0f, BgmTitleFadeOut);
        _bgmTitleTween.TweenCallback(Callable.From(() => shown.Visible = false));
    }

    // Fork: en la Special Edition fn_392() cierra la tarjeta del día de cada escena y pone la pista por
    // defecto (BGM.dat 0, "Every Day is Special"). En casi todas las escenas le sigue BgmFadeOut + BgmPlay,
    // que la reemplaza al instante; en D1 de A-2 no, y el original deja sonando esa canción.
    private BuiltinResult SeDefaultBgm()
    {
        if (!_bgm.Playing)
        {
            Trace("## fn_392: pista por defecto (BGM 0)");
            PlayBgm(0);
        }

        return BuiltinResult.Continue;
    }

    // Al empezar una pista dentro de una escena, y en la pantalla de título (al arrancar o al volver
    // a ella desde donde sea). En los demás menús del sistema (modo música, extras…) no.
    private void FlashBgmTitle()
    {
        if (MusicModeShown)
        {
            HideBgmTitle();
            return;
        }

        if (_vm == null || (IsSystemScript(_vm.ScriptName) && !TitleMenuOnScreen()) || !PrepareBgmTitle())
        {
            return;
        }

        FadeBgmTitleIn();
        if (!_bgmTitlePinned)
        {
            _bgmTitleTween!.TweenInterval(BgmTitleSeconds);
            _bgmTitleTween.TweenProperty(_bgmTitle!, "modulate:a", 0f, BgmTitleFadeOut);
            Label shown = _bgmTitle!;
            _bgmTitleTween.TweenCallback(Callable.From(() => shown.Visible = false));
        }
    }

    // En los modos extra (CG, música, replay, eventos) no sale: en música la canción ya se ve en la
    // lista y en los demás taparía las pestañas de arriba.
    private bool MusicModeShown => _extraMode != 0 && _menu != null;

    // El título carga sus botones (TitleMenu_0..5.png) antes del BgmPlayB de la canción.
    private bool TitleMenuOnScreen()
    {
        foreach (var (_, file) in _layerFiles)
        {
            if (!file.Nmv && file.File.StartsWith("TitleMenu_", System.StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    // Para menús donde el original no lo muestra (el backlog): se quita al instante.
    private void HideBgmTitle()
    {
        _bgmTitleTween?.Kill();
        if (_bgmTitle != null && IsInstanceValid(_bgmTitle))
        {
            _bgmTitle.Visible = false;
        }
    }

    // Con un menú abierto, el título queda fijo; al cerrarlo se desvanece.
    private void PinBgmTitle(bool pinned)
    {
        if (pinned == _bgmTitlePinned)
        {
            return;
        }

        _bgmTitlePinned = pinned;
        if (pinned)
        {
            if (MusicModeShown)
            {
                HideBgmTitle();
            }
            else if (PrepareBgmTitle())
            {
                FadeBgmTitleIn();
            }

            return;
        }

        if (_bgmTitle != null && IsInstanceValid(_bgmTitle) && _bgmTitle.Visible)
        {
            FadeBgmTitleOut(0);
        }
    }
}
