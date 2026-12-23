using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace MajikoiRPlus.Ryouken;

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
            TitleButton(menu, art, 160, 280 + 48 * i, click);
        }
        if (_sys.Effects[1] && !Upright)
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
        if (_touch != null) UprightTitle(root, list);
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

    private static IEnumerable<Cover> Covers(string path)
    {
        if (path.StartsWith("sys/dialog/confirm")) return new Cover[] { new(26, 24, 308, 32, 25), new(120, 121, 150, 24, 110) };
        if (path is "sys/dialog/yes.tlg" or "sys/dialog/no.tlg") return new Cover[] { new(20, 2, 56, 26, 19) };
        if (path.StartsWith("sys/config/page")) return new Cover[] { new(30, 10, 86, 18, 29) };
        if (path.StartsWith("sys/config/screen") || path.StartsWith("sys/config/already")) return new Cover[] { new(7, 4, 96, 21, 20) };
        if (path.StartsWith("sys/title/") && TitleText.ContainsKey(path[10..^4])) return new Cover[] { new(60, 6, 175, 32, 55) };
        return Array.Empty<Cover>();
    }

    private void CoverJapanese(string path, Image image)
    {
        var covers = Covers(path).ToArray();
        if (covers.Length == 0) return;
        int cells = path.StartsWith("sys/dialog/confirm") ? 1 : path.StartsWith("sys/dialog/") ? 3 : 4;
        if (path.StartsWith("sys/title/")) cells = 3;
        int cell = image.GetHeight() / cells;
        bool pill = path.StartsWith("sys/config/screen") || path.StartsWith("sys/config/already");
        using var blank = pill ? Picture(_data, "sys/config/already1.tlg") : null;
        for (int k = 0; k < cells; k++)
            foreach (var c in covers)
                for (int y = c.Y + cell * k; y < c.Y + c.H + cell * k && y < image.GetHeight(); y++)
                    image.FillRect(new Rect2I(c.X, y, c.W, 1), (blank ?? image).GetPixel(c.From, y));
    }

    private void TabLabels(TextureButton[] tabs)
    {
        if (!_shakadou || !_english) return;
        string[] names = { "System", "Message", "Sound", "Voice" };
        for (int i = 0; i < tabs.Length; i++) Caption(tabs[i], names[i], new Rect2(34, 5, 80, 27), 16, true, MenuInk, Colors.White);
    }
}
