using Godot;
using MajiRemake.Game;
using Nexas.Formats;
using Nexas.Runtime;

namespace MajiRemake.Player;

// Track title like the original A series: "♪ name" written in the
// message font, light blue with an outline, at the top right. When a track starts in
// a scene it fades in, stays a few seconds and fades out; with a menu open
// (config, save, load…) it stays pinned and fades out when the menu closes. The name comes from
// column 1 of BGM.dat (the one music mode uses).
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
            Trace($"## track title: {_bgmNumber} \"{name}\"");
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

    // In the Special Edition fn_392() closes each scene's day card and sets the default
    // track (BGM.dat 0, "Every Day is Special"). Almost every scene follows it with BgmFadeOut + BgmPlay,
    // which replaces it at once; A-2's D1 does not, and the original leaves that track playing.
    private BuiltinResult SeDefaultBgm()
    {
        if (!_bgm.Playing)
        {
            Trace("## fn_392: default track (BGM 0)");
            PlayBgm(0);
        }

        return BuiltinResult.Continue;
    }

    // When a track starts in a scene, and on the title screen (at start-up or when returning
    // to it from anywhere). Not in the other system menus (music mode, extras…).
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

    // Not shown in the extra modes (CG, music, replay, events): in music mode the track is already in
    // the list, and in the others it would cover the tabs at the top.
    private bool MusicModeShown => _extraMode != 0 && _menu != null;

    // The title loads its buttons (TitleMenu_0..5.png) before the track's BgmPlayB.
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

    // For menus where the original does not show it (the backlog): removed at once.
    private void HideBgmTitle()
    {
        _bgmTitleTween?.Kill();
        if (_bgmTitle != null && IsInstanceValid(_bgmTitle))
        {
            _bgmTitle.Visible = false;
        }
    }

    // With a menu open the title stays pinned; it fades out when the menu closes.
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
