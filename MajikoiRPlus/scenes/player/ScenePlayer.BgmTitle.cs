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

    // Fork: en la Special Edition cada escena abre con fn_085(n) y fn_084(n, -1, 1), y tras la tarjeta del
    // día llama a fn_392(). En D1 de A-2 (n = 64) no hay BgmPlay y el original pone "Every Day is Special"
    // justo después de fn_392: hipótesis, n es la escena de Scene.dat y fn_392 pone su música. Por ahora
    // solo se vuelca al trace la fila de la escena con cada número traducido a título de BGM.dat.
    private int _seScene = -1;
    private bool _bgmListTraced;

    private BuiltinResult SeSceneBgm(int scene)
    {
        _seScene = scene;
        TraceSceneRow("fn_084");
        return BuiltinResult.Continue;
    }

    private void TraceSceneRow(string from)
    {
        if (_game == null)
        {
            return;
        }

        if (!_bgmListTraced && _game.Bgm != null)
        {
            _bgmListTraced = true;
            var list = new System.Text.StringBuilder("## BGM.dat:");
            for (int i = 0; i < _game.Bgm.Rows.Count; i++)
            {
                list.Append($"  {i}={_game.BgmTitle(i)}");
            }

            Trace(list.ToString());
        }

        DatTable? scenes = _game.Scenes;
        if (scenes == null || _seScene < 0 || _seScene >= scenes.Rows.Count)
        {
            Trace($"## {from}: escena {_seScene} sin fila en Scene.dat ({scenes?.Rows.Count ?? 0} filas)");
            return;
        }

        var row = new System.Text.StringBuilder($"## {from}: Scene.dat[{_seScene}]:");
        object[] cells = scenes.Rows[_seScene];
        for (int c = 0; c < cells.Length; c++)
        {
            row.Append($"  c{c}={cells[c]}");
            if (cells[c] is int value && value >= 0 && _game.Bgm != null && value < _game.Bgm.Rows.Count)
            {
                row.Append($" (\"{_game.BgmTitle(value)}\")");
            }
        }

        Trace(row.ToString());
    }

    // Al empezar una pista dentro de una escena (no en el título ni en los menús del sistema).
    private void FlashBgmTitle()
    {
        if (_vm == null || IsSystemScript(_vm.ScriptName) || !PrepareBgmTitle())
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
            if (PrepareBgmTitle())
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
