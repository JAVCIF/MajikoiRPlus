using System;
using System.Collections.Generic;
using Godot;

namespace MajikoiRPlus.Ryouken;

public partial class RyoukenPlayer
{
    private void ShowConfig(Action back)
    {
        _scroll = null;
        if (_touch != null)
        {
            ShowTouchConfig(back);
            return;
        }
        var root = Screen(_screen);
        Sprite(root, "sys/config/base", 0, 0);
        var page = new Control { Size = _stage.Size, MouseFilter = MouseFilterEnum.Ignore };
        root.AddChild(page);
        var tabs = new TextureButton[4];
        void Fill()
        {
            Clear(page);
            int p = Math.Clamp(_sys.ConfigPage, 0, 3);
            for (int i = 0; i < tabs.Length; i++) Select(tabs[i], i == p);
            FillConfigPage(page, p, back);
            FocusFirst(page);
        }
        ConfigNavigation(root, tabs, back, Fill);
        Fill();
    }

    private TextureButton[] ConfigNavigation(Control root, TextureButton[] tabs, Action back, Action fill)
    {
        bool title = _mode != Mode.Game;
        void Close()
        {
            PopCancel();
            SaveSystem();
            back();
        }
        for (int i = 0; i < 4; i++)
        {
            int index = i;
            tabs[i] = Button(root, $"sys/config/page{i}", _shakadou ? 410 + 130 * i : 320 + 155 * i, _shakadou ? 30 : 16, () => { _sys.ConfigPage = index; fill(); }, 4);
        }
        TabLabels(tabs);
        int foot = _shakadou ? 480 : 510;
        var reset = Button(root, "sys/config/format", _shakadou ? 64 : 28, foot, () => Confirm(9, 9, () =>
        {
            _sys.ResetConfig();
            ApplyDisplay(true);
            ApplyConfig();
            fill();
        }));
        var save = Button(root, "sys/config/save", _shakadou ? 206 : 220, foot, () => { PopCancel(); ShowSaves(true, back); });
        var load = Button(root, "sys/config/load", _shakadou ? 348 : 360, foot, () => { PopCancel(); ShowSaves(false, back); });
        var toTitle = Button(root, _replay != null ? "sys/config/return" : "sys/config/title", _shakadou ? 490 : 500, foot, ReturnToTitle);
        var exit = Button(root, "sys/config/exit", _shakadou ? 632 : 640, foot, title ? ExitFromTitle : ExitGame);
        var close = Button(root, "sys/config/back", _shakadou ? 774 : 780, foot, Close, 3, "3");
        if (title || _replay != null) Dim(save);
        if (_replay != null) Dim(load);
        if (title) Dim(toTitle);
        PushCancel(Close);
        return new[] { reset, save, load, toTitle, exit, close };
    }

    private void FillConfigPage(Control page, int p, Action back)
    {
        if (_shakadou)
        {
            ShakadouConfig(page, p, back);
            return;
        }
        DrawConfigAtlas(page, p);
        switch (p)
        {
            case 0: SystemPage(page, back); break;
            case 1: MessagePage(page); break;
            case 2: SoundPage(page); break;
            default: VoicePage(page); break;
        }
    }

    private void SystemPage(Control page, Action back)
    {
        DisplayRows(page, back);
        string[] onoff = { "sys/config/onoff0", "sys/config/onoff1" };
        for (int k = 0; k < 3; k++)
        {
            int effect = k;
            Radio(page, onoff, 230, new[] { 369, 412, 457 }[k], 112, () => _sys.Effects[effect] ? 0 : 1, v => _sys.Effects[effect] = v == 0);
        }
        for (int n = 0; n < 12; n++)
        {
            int index = n;
            Check(page, 520 + 187 * (n / 6), 153 + 60 * (n % 6), () => _sys.Confirm[index], v => _sys.Confirm[index] = v);
        }
    }

    private void MessagePage(Control page)
    {
        const string folder = "sys/config/";
        Slider(page, folder, "btn", "bar0", 128, 147, () => _sys.TextSpeed, v => _sys.TextSpeed = v);
        Check(page, 83, 184, () => _sys.PointWait, v => _sys.PointWait = v);
        Check(page, 267, 184, () => _sys.ReadInstant, v => _sys.ReadInstant = v);
        Slider(page, folder, "btn", "bar0", 128, 290, () => _sys.AutoWait, v => _sys.AutoWait = v);
        Check(page, 83, 327, () => _sys.AutoStopAtChoice, v => _sys.AutoStopAtChoice = v);
        Check(page, 267, 327, () => _sys.AutoWaitVoice, v => _sys.AutoWaitVoice = v);
        Radio(page, new[] { folder + "already0", folder + "already1" }, 230, 417, 112, () => _sys.SkipAll ? 1 : 0, v => _sys.SkipAll = v == 1);
        Check(page, 83, 455, () => _sys.SkipStopAtChoice, v => _sys.SkipStopAtChoice = v);
        Check(page, 267, 455, () => _sys.AutoSkipRead, v => _sys.AutoSkipRead = v);

        Sprite(page, folder + "font_plate0", 518, 140).SelfModulate = new Color(1, 1, 1, _sys.WindowAlpha / 100f);
        Sprite(page, folder + "font_frame0", 518, 140);
        Text(page, _english ? "VL Gothic" : "MTLc3m", 526, 141, 22, Colors.White, new Color("#d0ffa0"), font: _font);

        Check(page, 505, 184, () => _sys.FontBold, v => { _sys.FontBold = v; ApplyWindowStyle(); });
        Check(page, 593, 184, () => _sys.FontShadow, v => { _sys.FontShadow = v; ApplyWindowStyle(); });
        Check(page, 680, 184, () => _sys.FontOutline, v => { _sys.FontOutline = v; ApplyWindowStyle(); });
        Check(page, 764, 184, () => _sys.FontGradation, v => { _sys.FontGradation = v; ApplyWindowStyle(); });
        Check(page, 516, 283, () => _sys.IconView, v => _sys.IconView = v);
        Check(page, 701, 283, () => _sys.ModeView, v => _sys.ModeView = v);
        Slider(page, folder, "btn", "bar0", 562, 384, () => _sys.WindowAlpha, v => { _sys.WindowAlpha = v; ApplyWindowStyle(); });
        Check(page, 516, 420, () => _sys.SimpleWindow, v => { _sys.SimpleWindow = v; ApplyWindowStyle(); });
        Check(page, 516, 455, () => _sys.FaceView, v => _sys.FaceView = v);
    }

    private void SoundPage(Control page)
    {
        for (int n = 0; n < 6; n++)
        {
            int index = n;
            float x = 433 * (n / 4), y = 93 * (n % 4);
            Slider(page, "sys/config/", "btn", "bar0", 128 + x, 162 + y, () => _sys.Volume[index], v => { _sys.Volume[index] = v; ApplyVolumes(); TestSound(index); });
            Check(page, 330 + x, 138 + y, () => _sys.Mute[index], v => { _sys.Mute[index] = v; ApplyVolumes(); });
        }
        Check(page, 513, 361, () => _sys.BgmDown, v => _sys.BgmDown = v);
        Check(page, 513, 397, () => _sys.SeDown, v => _sys.SeDown = v);
        Check(page, 513, 433, () => _sys.VoiceCancel, v => _sys.VoiceCancel = v);
    }

    private double _lastTest;

    private void TestSound(int category)
    {
        double now = Time.GetTicksMsec() / 1000.0;
        if (now - _lastTest < 0.4) return;
        _lastTest = now;
        if (category == 3) Se("se/sysse_01.ogg");
        else if (category == 5) SystemVoice(3);
    }

    private void VoicePage(Control page)
    {
        for (int n = 0; n < RyoukenSystem.VoiceGroups.Length; n++)
        {
            string group = RyoukenSystem.VoiceGroups[n];
            float x = 395 * (n % 2), y = 85 * (n / 2);
            Slider(page, "sys/config/", "btn", "bar1", 228 + x, 167 + y,
                () => _sys.CharaVolume.GetValueOrDefault(group, 100), v => { _sys.CharaVolume[group] = v; ApplyVolumes(); });
            var test = Button(page, "sys/config/test", 350 + x, 130 + y, () =>
            {
                if (group is "300" or "600") return;
                SystemVoice(2, group);
                _testGroup = group;
            });
            if (group is "300" or "600") test.Visible = false;
            Check(page, 392 + x, 150 + y, () => _sys.CharaMute.GetValueOrDefault(group), v => { _sys.CharaMute[group] = v; ApplyVolumes(); });
        }
    }
}
