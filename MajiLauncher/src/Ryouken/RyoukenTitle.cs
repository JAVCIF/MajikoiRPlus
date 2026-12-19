using System;
using System.Linq;
using Godot;

namespace MajiRemake.Ryouken;

public partial class RyoukenPlayer
{
    private string _titleCaller = "";

    /// <summary>*logo: the Minato Soft logo with a heroine's call, then the notice screen.</summary>
    private void ShowLogo()
    {
        _mode = Mode.Logo;
        var root = Screen(_screen, false);
        root.AddChild(new ColorRect { Size = _stage.Size, Color = Colors.White, MouseFilter = MouseFilterEnum.Ignore });
        var logo = Sprite(root, "sys/title/logo", 0, 0);
        logo.Modulate = new Color(1, 1, 1, 0);
        _titleCaller = $"{Random.Shared.Next(1, 7):000}";
        SystemVoice(1, _titleCaller);
        var tween = root.CreateTween();
        tween.TweenProperty(logo, "modulate:a", 1f, 1.0);
        tween.TweenInterval(2.1);
        tween.TweenProperty(logo, "modulate:a", 0f, 1.0);
        TextureRect? notice = Tex("sys/title/Attention1") != null ? Sprite(root, "sys/title/Attention1", 0, 0) : null;
        if (notice != null)
        {
            notice.Modulate = new Color(1, 1, 1, 0);
            tween.TweenProperty(notice, "modulate:a", 1f, 1.0);
            tween.TweenInterval(2.0);
            tween.TweenProperty(notice, "modulate:a", 0f, 1.0);
        }
        bool done = false;
        void Finish()
        {
            if (done) return;
            done = true;
            tween.Kill();
            _logoSkip = null;
            PopCancel();
            ShowTitle();
        }
        tween.TweenCallback(Callable.From(Finish));
        _logoSkip = Finish;
        PushCancel(Finish);
    }

    private bool HasContinue => FileAccess.FileExists(SlotPath(ContinueSlot));

    /// <summary>*title: base, Margit, the logo dropping in, and the six buttons popping in one after another.</summary>
    private void ShowTitle(bool extra = false, bool voice = true)
    {
        _mode = Mode.Title;
        _cancel.Clear();
        _logoSkip = null;
        _scroll = null;
        _screenAccept = null;
        _ui.Visible = false;
        Clear(_art);
        Clear(_top);
        StopScene();
        ClosePlayer();
        var root = Screen(_screen);
        Sprite(root, "sys/title/base", 0, 0);
        var chara = Sprite(root, "sys/title/chara", -50, 0);
        var logo = Sprite(root, "sys/title/title_logo1", 480, -50);
        bool animate = _sys.Effects[1] && !extra;
        if (animate)
        {
            var tween = root.CreateTween().SetParallel();
            chara.Modulate = logo.Modulate = new Color(1, 1, 1, 0);
            tween.TweenProperty(chara, "position:x", 0f, 1.0).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
            tween.TweenProperty(chara, "modulate:a", 1f, 1.0);
            tween.TweenProperty(logo, "position:y", 0f, 1.0).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
            tween.TweenProperty(logo, "modulate:a", 1f, 1.0);
        }
        else
        {
            chara.Position = Vector2.Zero;
            logo.Position = new Vector2(480, 0);
        }
        var enquete = Button(root, "sys/title/enquete", 0, 508,
            () => OS.ShellOpen("http://www.minatosoft.com/majikoi-10thanniversary/enquete.html"));

        var main = new (string Art, Action Click)[]
        {
            ("continue", Continue), ("start", StartGame), ("load", () => ShowSaves(false, () => ShowTitle(false, false))),
            ("config", () => ShowConfig(() => ShowTitle(false, false))), ("extra", () => ShowTitle(true)), ("exit", ExitFromTitle),
        };
        var more = new (string Art, Action Click)[]
        {
            ("cgmode", () => ShowExtra(0)), ("rpmode", () => ShowExtra(1)), ("sdmode", () => ShowExtra(2)),
            ("evmode", () => ShowExtra(3)), ("exmode", () => ShowExtra(4)), ("next", NextSeries), ("back", () => ShowTitle(false, false)),
        };
        var list = extra ? more : main;
        int y = 270, step = extra ? 36 : 40;
        for (int i = 0; i < list.Length; i++)
        {
            var (art, click) = list[i];
            var button = Button(root, $"sys/title/{art}", 670, y, click, 3, art == "start" ? "4" : "2");
            y += step;
            if (art == "continue" && !HasContinue)
            {
                button.Disabled = true;
                button.SelfModulate = new Color(1, 1, 1, 0.5f);
                button.FocusMode = FocusModeEnum.None;
            }
            if (!animate) continue;
            button.Modulate = new Color(1, 1, 1, 0);
            button.PivotOffset = button.Size / 2;
            button.Scale = Vector2.One * 2;
            var pop = button.CreateTween();
            pop.TweenInterval(0.2 * i);
            pop.TweenProperty(button, "scale", Vector2.One, 0.5).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
            pop.Parallel().TweenProperty(button, "modulate:a", 1f, 0.25);
        }
        if (extra) PushCancel(() => ShowTitle(false, false));
        Music("bgm/BGM_99.ogg");
        if (voice && !extra) SystemVoice(2, _titleCaller.Length > 0 ? _titleCaller : "");
        FocusFirst(root);
    }

    private void StartGame()
    {
        _replay = null;
        _route.Replay = null;
        _route.Start("*A1_0000_0");
        _history.Clear();
        EnterGame(true);
    }

    private void Continue()
    {
        if (ReadSlot(ContinueSlot) is { } slot) LoadState(slot.State);
    }

    /// <summary>The "Next" extra: Minato Soft's announcement of its next title, *next_series.</summary>
    private void NextSeries()
    {
        if (!_route.HasLabel("*next_series")) return;
        _route.Replay = null;
        _route.Start("*next_series");
        _history.Clear();
        _replay = new ReplayInfo('N', 0, () => ShowTitle(true));
        EnterGame(true);
    }

    /// <summary>
    /// Exit: as *execute_exit3 does, a heroine's bonus scene (*Y1_0000_n, one not seen yet when possible)
    /// plays before the game closes.
    /// </summary>
    private void ExitFromTitle()
    {
        Confirm(11, 11, () =>
        {
            var unseen = Enumerable.Range(0, 6).Where(i => !_sys.Seen.Contains($"ez:{i}")).ToList();
            int pick = unseen.Count > 0 ? unseen[Random.Shared.Next(unseen.Count)] : Random.Shared.Next(6);
            string label = $"*Y1_0000_{pick}";
            if (!_route.HasLabel(label)) { Exit(); return; }
            _route.Replay = null;
            _route.Start(label);
            _history.Clear();
            _replay = new ReplayInfo('E', pick, Exit);
            EnterGame(true);
        });
    }

    /// <summary>diaLog: confirm{image} slides down with Yes/No and the "don't ask again" box for ConfirmDialog{index}.</summary>
    private void Confirm(int index, int image, Action yes, Action? no = null)
    {
        if (!_sys.Confirm[index])
        {
            yes();
            return;
        }
        StopModes();
        var root = Screen(_top, false);
        var panel = new Control { Size = _stage.Size, MouseFilter = MouseFilterEnum.Ignore };
        root.AddChild(panel);
        Sprite(panel, $"sys/dialog/confirm{image}", 480, 270, true);
        void Close(Action? then)
        {
            PopCancel();
            Clear(_top);
            then?.Invoke();
        }
        var yesButton = Button(panel, "sys/dialog/yes", 323, 326, () => Close(yes));
        Button(panel, "sys/dialog/no", 499, 326, () => Close(no), 3, "3");
        TextureButton check = null!;
        check = Button(panel, "sys/dialog/check0", 498, 384, () =>
        {
            _sys.Confirm[index] = !_sys.Confirm[index];
            SetButtonArt(check, "sys/dialog/check" + (_sys.Confirm[index] ? 0 : 1));
        });
        if (_sys.Effects[1])
        {
            panel.Position = new Vector2(0, -340);
            panel.CreateTween().TweenProperty(panel, "position:y", 0f, 0.25).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
        }
        PushCancel(() => Close(no));
        yesButton.CallDeferred(Control.MethodName.GrabFocus);
    }
}
