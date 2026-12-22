using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using MajiRemake.Player;

namespace MajiRemake.Ryouken;

public partial class RyoukenPlayer
{
    private static readonly Color MenuInk = new("2d0a26");

    private void ShakadouLogoVoice()
    {
        var now = DateTime.Now;
        string? special = (now.Month, now.Day) switch
        {
            (2, 14) => "000/S000_W3_0214_0", (3, 14) => "043/S043_W3_0314_0",
            (4, 7) => "043/S043_W3_0407_" + Random.Shared.Next(2), (9, 14) => "000/S000_W3_0914_0", _ => null,
        };
        _titleCaller = special?[..3] ?? (Random.Shared.Next(2) == 0 ? "043" : "000");
        if (special == null)
        {
            SystemVoice(1, _titleCaller);
            return;
        }
        _testGroup = "";
        Play(_sysVoice, $"vo/{special}.ogg");
        ApplyVolumes();
    }

    private void ShowShakadouTitle(bool voice)
    {
        var root = Screen(_screen);
        Sprite(root, "sys/title/base", 0, 0);
        var chara = Sprite(root, "sys/title/chara", 0, 0);
        var logo = Sprite(root, "sys/title/title_logo0", 0, 0);
        var menu = new Control { Size = _stage.Size, MouseFilter = MouseFilterEnum.Ignore };
        root.AddChild(menu);
        var list = new (string Art, Action Click)[]
        {
            ("continue", Continue), ("start", StartGame), ("load", () => ShowSaves(false, () => ShowTitle(false, false))),
            ("config", () => ShowConfig(() => ShowTitle(false, false))), ("exit", ExitFromTitle),
        };
        for (int i = 0; i < list.Length; i++)
        {
            var (art, click) = list[i];
            var button = Button(menu, "sys/title/" + art, 160, 280 + 48 * i, click, 3, art == "start" ? "4" : "2");
            if (_english) Caption(button, TitleText[art], new Rect2(44, 3, 220, 36), 22, true, Colors.White, new Color("0d1a45"));
            if (art == "continue" && !HasContinue) Dim(button);
        }
        if (_sys.Effects[1])
        {
            var tween = root.CreateTween().SetParallel();
            _introTweens.Add(tween);
            foreach (var part in new CanvasItem[] { chara, logo, menu })
            {
                part.Modulate = new Color(1, 1, 1, 0);
                tween.TweenProperty(part, "modulate:a", 1f, 0.75);
            }
            chara.Position = new Vector2(0, 50);
            logo.Position = new Vector2(0, -40);
            foreach (var part in new[] { chara, logo })
                tween.TweenProperty(part, "position:y", 0f, 0.5).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
        }
        _musicFade.Left = 0;
        _musicFade.Gain = 1;
        Music("bgm/BGM_99.ogg");
        if (voice) SystemVoice(2, _titleCaller);
        FocusFirst(root);
    }

    private static readonly Dictionary<string, string> TitleText = new()
    {
        ["continue"] = "Continue", ["start"] = "Start", ["load"] = "Load", ["config"] = "Config", ["exit"] = "Exit",
    };

    private static readonly string[] ConfirmText =
    {
        "Save here?", "Load this save?", "Quick save?", "Quick load?", "Move this save?", "Delete this save?",
        "Return to the last choice?", "Skip to the next choice?", "Jump to this line?", "Reset all settings?",
        "Return to the title screen?", "Exit the game?",
    };

    private void ConfirmLabels(Control panel, int image, TextureButton yes, TextureButton no)
    {
        if (!_shakadou || !_english) return;
        Caption(panel, ConfirmText[Math.Clamp(image, 0, ConfirmText.Length - 1)], new Rect2(325, 212, 310, 40), 22, true, MenuInk, Colors.White);
        Caption(panel, "Don't ask again", new Rect2(424, 312, 150, 24), 16, false, Colors.White, MenuInk);
        Caption(yes, "Yes", new Rect2(0, 0, 96, 30), 18, true, MenuInk, Colors.White);
        Caption(no, "No", new Rect2(0, 0, 96, 30), 18, true, MenuInk, Colors.White);
    }

    private Label Caption(Control parent, string text, Rect2 area, int size, bool center, Color ink, Color edge)
    {
        var label = Text(parent, text, 0, 0, size * 2, ink, edge, center ? HorizontalAlignment.Center : HorizontalAlignment.Left, font: _configFont, outlineSize: 8);
        label.VerticalAlignment = VerticalAlignment.Center;
        float fit = Math.Min(0.5f, area.Size.X / Math.Max(1, label.GetMinimumSize().X));
        label.Scale = new Vector2(fit, 0.5f);
        label.Position = area.Position;
        label.Size = area.Size / label.Scale;
        return label;
    }

    private readonly record struct Cover(int X, int Y, int W, int H, int From);

    private static readonly int[] MessageLabels = { 138, 270, 412 }, MessageNotes = { 192, 324, 444 };

    private static IEnumerable<Cover> Covers(string path)
    {
        if (path.StartsWith("sys/dialog/confirm")) return new Cover[] { new(26, 24, 308, 32, 25), new(120, 121, 150, 24, 110) };
        if (path is "sys/dialog/yes.tlg" or "sys/dialog/no.tlg") return new Cover[] { new(20, 2, 56, 26, 19) };
        if (path.StartsWith("sys/config/page")) return new Cover[] { new(30, 10, 86, 18, 29) };
        if (path.StartsWith("sys/config/screen") || path.StartsWith("sys/config/already")) return new Cover[] { new(7, 4, 96, 21, 20) };
        if (path.StartsWith("sys/title/") && TitleText.ContainsKey(path[10..^4])) return new Cover[] { new(60, 6, 175, 32, 55) };
        return path switch
        {
            "sys/config/fore0.tlg" => Enumerable.Range(0, 5).Select(i => new Cover(80, 135 + 35 * i, 180, 21, 79))
                .Concat(Enumerable.Range(0, 3).Select(i => new Cover(80, 366 + 35 * i, 180, 21, 79)))
                .Concat(Enumerable.Range(0, 12).Select(i => new Cover(658, 134 + 27 * i, 180, 22, 657)))
                .Append(new(225, 97, 160, 22, 224)).Append(new(240, 328, 120, 22, 239)).Append(new(645, 97, 160, 22, 644)),
            "sys/config/fore1.tlg" => MessageLabels.Select(y => new Cover(70, y - 11, 145, 20, 69))
                .Concat(MessageNotes.Select(y => new Cover(100, y - 10, 160, 21, 99)))
                .Concat(MessageNotes.Select(y => new Cover(294, y - 10, 164, 21, 293)))
                .Concat(Enumerable.Range(0, 4).Select(i => new Cover(558, 201 + 30 * i, 115, 22, 557)))
                .Concat(new Cover[]
                {
                    new(520, 132, 140, 22, 519), new(520, 377, 160, 20, 519), new(552, 432, 330, 22, 551),
                    new(180, 98, 160, 22, 179), new(180, 230, 160, 22, 179), new(180, 363, 160, 22, 179), new(655, 98, 100, 22, 654), new(645, 345, 120, 22, 644),
                }),
            "sys/config/fore2.tlg" => Enumerable.Range(0, 4).Select(i => new Cover(80, 135 + 80 * i, 160, 21, 79))
                .Concat(Enumerable.Range(0, 2).Select(i => new Cover(530, 135 + 80 * i, 170, 21, 529)))
                .Concat(Enumerable.Range(0, 3).Select(i => new Cover(595, 301 + 30 * i, 290, 22, 594)))
                .Append(new(190, 97, 150, 22, 189)).Append(new(645, 97, 130, 22, 644)),
            "sys/config/fore3.tlg" => Enumerable.Range(0, 4).Select(i => new Cover(167, 180 + 75 * i, 180, 21, 166))
                .Concat(Enumerable.Range(0, 3).Select(i => new Cover(601, 180 + 75 * i, 170, 21, 600)))
                .Append(new(400, 97, 160, 22, 399)),
            _ => Array.Empty<Cover>(),
        };
    }

    private void CoverJapanese(string path, Image image)
    {
        var covers = Covers(path).ToArray();
        if (covers.Length == 0) return;
        int cells = path.StartsWith("sys/config/fore") || path.StartsWith("sys/dialog/confirm") ? 1 : path.StartsWith("sys/dialog/") ? 3 : 4;
        if (path.StartsWith("sys/title/")) cells = 3;
        int cell = image.GetHeight() / cells;
        bool pill = path.StartsWith("sys/config/screen") || path.StartsWith("sys/config/already");
        using var blank = pill ? Picture(_data, "sys/config/already1.tlg") : null;
        for (int k = 0; k < cells; k++)
            foreach (var c in covers)
                for (int y = c.Y + cell * k; y < c.Y + c.H + cell * k && y < image.GetHeight(); y++)
                    image.FillRect(new Rect2I(c.X, y, c.W, 1), (blank ?? image).GetPixel(c.From, y));
    }

    private void ConfigLabels(Control page, int tab)
    {
        if (!_english) return;
        void Head(int x, int y, string text) => Caption(page, text, new Rect2(x - 95, y - 14, 190, 28), 20, true, Colors.White, MenuInk);
        void Item(int x, int y, string text, int width = 175) => Caption(page, text, new Rect2(x, y - 12, width, 24), 17, false, MenuInk, Colors.White);
        void Note(int x, int y, string text, int width = 175) => Caption(page, text, new Rect2(x, y - 12, width, 24), 16, false, Colors.White, MenuInk);
        void Items(int x, int y, int step, int width, params string[] names)
        {
            for (int i = 0; i < names.Length; i++) Item(x, y + step * i, names[i], width);
        }
        switch (tab)
        {
            case 0:
                Head(307, 108, "Operation");
                Head(303, 339, "Effects");
                Head(725, 108, "Confirmations");
                Items(83, 145, 35, 170, "Screen mode", "Aspect ratio", "Screen border", "Mouse cursor", "Ending skits");
                Items(83, 376, 35, 170, "Screen effects", "Menu effects", "Click skips effects");
                Items(661, 145, 27, 220, "Save", "Load", "Quick save", "Quick load", "Move a save", "Delete a save", "Previous choice",
                    "Next choice", "Quick jump", "Reset settings", "Return to title", "Exit the game");
                break;
            case 1:
                Head(255, 109, "Message Display");
                Head(255, 240, "Auto Mode");
                Head(255, 374, "Skip Mode");
                Head(705, 109, "Font");
                Head(705, 356, "Window");
                string[] labels = { "Text speed", "Auto speed", "Skip mode" }, left = { "Pause at punctuation", "Stop auto at choices", "Stop skip at choices" },
                    right = { "Show read text at once", "Wait for voices", "Auto-skip read text" };
                for (int i = 0; i < 3; i++)
                {
                    Note(73, MessageLabels[i], labels[i], 130);
                    Note(102, MessageNotes[i], left[i], 150);
                    Note(296, MessageNotes[i], right[i], 160);
                }
                Note(522, 143, "Font");
                string[] styles = { "Bold", "Shadow", "Outline", "Name colour" };
                for (int i = 0; i < 4; i++) Note(560, 212 + 30 * i, styles[i]);
                Note(522, 387, "Window opacity");
                Note(555, 443, "Simple window during event pictures", 320);
                break;
            case 2:
                Head(261, 108, "Sound Settings");
                Head(708, 108, "Voice Settings");
                Items(83, 146, 80, 200, "Master volume", "Music volume", "Sound effect volume", "Menu sound volume");
                Items(532, 146, 80, 200, "Voice volume", "Menu voice volume");
                Items(598, 312, 30, 280, "Lower music while speaking", "Lower sounds while speaking", "Stop voice on next line");
                break;
            default:
                if (_touch == null) Head(480, 108, "Character Voices");
                Items(170, 191, 75, 185, "Shakadou Gyoubu", "Inoue Jun", "Hume Hellsing", "Other women");
                Items(605, 191, 75, 175, "Kugenuma Sakura", "Oomura Yoshitsugu", "Other men");
                break;
        }
    }

    private void TabLabels(TextureButton[] tabs)
    {
        if (!_shakadou || !_english) return;
        string[] names = { "System", "Message", "Sound", "Voice" };
        for (int i = 0; i < tabs.Length; i++) Caption(tabs[i], names[i], new Rect2(34, 5, 80, 27), 16, true, MenuInk, Colors.White);
    }

    private static readonly float[] ShakadouSplit = { 530, 480, 480, 490 };
    private static readonly float[,] ShakadouShift = { { 32, 479 }, { 10, 460 }, { 10, 460 }, { 17, 452 } };
    private static readonly Rect2[][] ShakadouPanels =
    {
        new Rect2[] { new(34, 84, 488, 382), new(538, 84, 374, 382) },
        new Rect2[] { new(34, 84, 442, 382), new(485, 84, 441, 382) },
        new Rect2[] { new(34, 84, 442, 382), new(485, 84, 441, 382) },
        new Rect2[] { new(69, 133, 388, 301), new(503, 133, 389, 226) },
    };

    private void ShakadouConfig(Control page, int tab)
    {
        if (_touch == null) Sprite(page, $"sys/config/fore{tab}", 0, 0);
        else
            foreach (var region in ShakadouPanels[tab])
                page.AddChild(new TextureRect
                {
                    Texture = new AtlasTexture { Atlas = Tex($"sys/config/fore{tab}"), Region = region, FilterClip = true },
                    Position = region.Position, Size = region.Size, MouseFilter = MouseFilterEnum.Ignore,
                });
        ConfigLabels(page, tab);
        const string folder = "sys/config/";
        string[] onoff = { folder + "onoff0", folder + "onoff1" };
        switch (tab)
        {
            case 0:
                if (Desktop) ShakadouDisplay(page);
                else foreach (var (art, y) in new[] { ("screen", 135), ("aspect", 170) })
                    for (int i = 0; i < 2; i++)
                    {
                        var fixedButton = Button(page, folder + art + i, 270 + 120 * i, y, null, 4);
                        if (_english && art == "screen") Caption(fixedButton, i == 0 ? "Window" : "Full screen", new Rect2(0, 0, 110, 28), 16, true, Colors.White, MenuInk).Modulate = new Color(1, 1, 1, 0.5f);
                        Dim(fixedButton);
                    }
                Radio(page, new[] { folder + "wall0", folder + "wall1", folder + "wall2" }, 270, 205, 80, () => _sys.Wall, v => { _sys.Wall = v; ApplyMargin(); });
                Radio(page, new[] { folder + "cursor0", folder + "cursor1", folder + "cursor2" }, 270, 240, 80, () => _sys.Cursor, v => { _sys.Cursor = v; ApplyConfig(); });
                Radio(page, onoff, 270, 275, 120, () => _sys.ExitSkits ? 0 : 1, v => _sys.ExitSkits = v == 0);
                for (int k = 0; k < 3; k++)
                {
                    int effect = k;
                    Radio(page, onoff, 270, 363 + 35 * k, 120, () => _sys.Effects[effect] ? 0 : 1, v => _sys.Effects[effect] = v == 0);
                }
                for (int n = 0; n < 12; n++)
                {
                    int index = n;
                    Check(page, 630, 134 + 27 * n, () => _sys.Confirm[index], v => _sys.Confirm[index] = v);
                }
                break;
            case 1:
                Slider(page, folder, "btn", "bar0", 120, 157, () => _sys.TextSpeed, v => _sys.TextSpeed = v);
                Check(page, 76, 181, () => _sys.PointWait, v => _sys.PointWait = v);
                Check(page, 270, 181, () => _sys.ReadInstant, v => _sys.ReadInstant = v);
                Slider(page, folder, "btn", "bar0", 120, 288, () => _sys.AutoWait, v => _sys.AutoWait = v);
                Check(page, 76, 313, () => _sys.AutoStopAtChoice, v => _sys.AutoStopAtChoice = v);
                Check(page, 270, 313, () => _sys.AutoWaitVoice, v => _sys.AutoWaitVoice = v);
                Radio(page, new[] { folder + "already0", folder + "already1" }, 230, 398, 120, () => _sys.SkipAll ? 1 : 0, v => _sys.SkipAll = v == 1);
                if (_english)
                {
                    var modes = page.GetChildren().OfType<TextureButton>().TakeLast(2).ToArray();
                    Caption(modes[0], "Read", new Rect2(0, 0, 110, 28), 16, true, Colors.White, MenuInk);
                    Caption(modes[1], "Everything", new Rect2(0, 0, 110, 28), 16, true, Colors.White, MenuInk);
                }
                Check(page, 76, 434, () => _sys.SkipStopAtChoice, v => _sys.SkipStopAtChoice = v);
                Check(page, 270, 434, () => _sys.AutoSkipRead, v => _sys.AutoSkipRead = v);
                var plate = Sprite(page, folder + "font_plate0", 560, 164);
                plate.SelfModulate = new Color(1, 1, 1, _sys.WindowAlpha / 100f);
                Sprite(page, folder + "font_frame0", 560, 164);
                Text(page, "VL Gothic", 568, 163, 20, Colors.White, MenuInk, font: _font);
                Check(page, 535, 200, () => _sys.FontBold, v => { _sys.FontBold = v; ApplyWindowStyle(); });
                Check(page, 535, 230, () => _sys.FontShadow, v => { _sys.FontShadow = v; ApplyWindowStyle(); });
                Check(page, 535, 260, () => _sys.FontOutline, v => { _sys.FontOutline = v; ApplyWindowStyle(); });
                Check(page, 535, 290, () => _sys.FontGradation, v => { _sys.FontGradation = v; ApplyWindowStyle(); });
                Slider(page, folder, "btn", "bar0", 570, 407, () => _sys.WindowAlpha, v =>
                {
                    _sys.WindowAlpha = v;
                    plate.SelfModulate = new Color(1, 1, 1, v / 100f);
                    ApplyWindowStyle();
                });
                Check(page, 530, 433, () => _sys.SimpleWindow, v => { _sys.SimpleWindow = v; ApplyWindowStyle(); });
                break;
            case 2:
                for (int n = 0; n < 6; n++)
                {
                    int index = n;
                    float x = 450 * (n / 4), y = 80 * (n % 4);
                    Slider(page, folder, "btn", "bar0", 108 + x, 174 + y, () => _sys.Volume[index], v => { _sys.Volume[index] = v; ApplyVolumes(); TestSound(index); });
                    Check(page, 435 + x, 170 + y, () => _sys.Mute[index], v => { _sys.Mute[index] = v; ApplyVolumes(); });
                }
                Check(page, 571, 301, () => _sys.BgmDown, v => _sys.BgmDown = v);
                Check(page, 571, 331, () => _sys.SeDown, v => _sys.SeDown = v);
                Check(page, 571, 361, () => _sys.VoiceCancel, v => _sys.VoiceCancel = v);
                break;
            default:
                for (int n = 0; n < ShakadouVoices.Length; n++)
                {
                    string group = ShakadouVoices[n];
                    float x = 435 * (n % 2), y = 75 * (n / 2);
                    Slider(page, folder, "btn", "bar1", 188 + x, 160 + y,
                        () => _sys.CharaVolume.GetValueOrDefault(group, 100), v => { _sys.CharaVolume[group] = v; ApplyVolumes(); });
                    Check(page, 395 + x, 155 + y, () => _sys.CharaMute.GetValueOrDefault(group), v => { _sys.CharaMute[group] = v; ApplyVolumes(); });
                    Button(page, folder + "test", 426 + x, 155 + y, () =>
                    {
                        SystemVoice(3, group);
                        _testGroup = group;
                        ApplyVolumes();
                    });
                }
                break;
        }
    }

    private void ShakadouDisplay(Control page)
    {
        const string folder = "sys/config/";
        var host = GetWindow();
        var modes = new TextureButton[2];
        var aspects = new TextureButton[2];
        for (int i = 0; i < 2; i++)
        {
            int index = i;
            modes[i] = Button(page, folder + "screen" + i, 270 + 120 * i, 135, () => SetFullscreen(index == 1), 4);
            if (_english) Caption(modes[i], i == 0 ? "Window" : "Full screen", new Rect2(0, 0, 110, 28), 16, true, Colors.White, MenuInk);
            aspects[i] = Button(page, folder + "aspect" + i, 270 + 120 * i, 170, () =>
            {
                var current = host.Size;
                var size = ScenePlayer.WindowSizeChoices(host, true)
                    .Where(s => ScenePlayer.AspectName(s) == (index == 0 ? "16:9" : "4:3")).MinBy(s => (s - current).LengthSquared());
                if (size != Vector2I.Zero) ChooseSize(size);
            }, 4);
        }
        void Refresh()
        {
            _sys.Aspect = ScenePlayer.AspectName(host.Size) switch { "16:9" => 0, "4:3" => 1, _ => -1 };
            for (int i = 0; i < 2; i++)
            {
                Select(modes[i], _sys.Fullscreen == (i == 1));
                Select(aspects[i], _sys.Aspect == i);
            }
        }
        _refreshDisplay = Refresh;
        host.SizeChanged += Refresh;
        page.GetChild(0).TreeExiting += () =>
        {
            host.SizeChanged -= Refresh;
            _refreshDisplay = null;
        };
        Refresh();
    }
}
