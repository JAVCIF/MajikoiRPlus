using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using MajikoiRPlus.Player;

namespace MajikoiRPlus.Ryouken;

public partial class RyoukenPlayer
{
    private static readonly Rect2 PanelPiece = new(0, 0, 442, 140), HeaderPiece = new(0, 144, 222, 29), DiamondPiece = new(230, 144, 17, 17);
    private static Rect2 PlatePiece(int kind) => new(0, 180 + 22 * kind, 373, 18);
    private static Rect2 CardPiece(int n) => new(0, 250 + 78 * n, 387, 74);

    private Texture2D? _menuAtlas;

    private Texture2D? MenuAtlas()
    {
        if (_menuAtlas != null) return _menuAtlas;
        var sheets = new Image?[4];
        try
        {
            for (int i = 0; i < 4; i++)
            {
                sheets[i] = Picture(_data, $"sys/config/fore{i}.tlg");
                if (sheets[i] == null || sheets[i]!.GetWidth() != 960) return null;
                sheets[i]!.Convert(Image.Format.Rgba8);
            }
            using var atlas = Image.CreateEmpty(460, 796, false, Image.Format.Rgba8);
            Image system = sheets[0]!, message = sheets[1]!, sound = sheets[2]!, voice = sheets[3]!;

            using var fill = sound.GetRegion(new Rect2I(495, 392, 422, 48));
            atlas.BlitRect(sound, new Rect2I(34, 84, 442, 22), Vector2I.Zero);
            atlas.BlitRect(sound, new Rect2I(34, 444, 442, 22), new Vector2I(0, 118));
            atlas.BlitRect(sound, new Rect2I(34, 200, 10, 96), new Vector2I(0, 22));
            atlas.BlitRect(sound, new Rect2I(466, 200, 10, 96), new Vector2I(432, 22));
            atlas.BlitRect(fill, new Rect2I(0, 0, 422, 48), new Vector2I(10, 22));
            atlas.BlitRect(fill, new Rect2I(0, 0, 394, 13), new Vector2I(24, 9));
            fill.FlipY();
            atlas.BlitRect(fill, new Rect2I(0, 0, 422, 48), new Vector2I(10, 70));

            atlas.BlitRect(sound, new Rect2I(63, 94, 122, 29), new Vector2I(0, 144));
            atlas.BlitRect(sound, new Rect2I(345, 94, 100, 29), new Vector2I(122, 144));

            for (int y = 0; y < 17; y++)
                for (int x = 0; x < 17; x++)
                    if (Math.Abs(x - 8) + Math.Abs(y - 8) <= 8)
                        atlas.SetPixel(230 + x, 144 + y, system.GetPixel(59 + x, 138 + y));

            var bars = new (Image Sheet, int X, int Y)[] { (sound, 108, 174), (message, 120, 157), (message, 570, 407) };
            for (int k = 0; k < bars.Length; k++)
                for (int y = 0; y < 18; y++)
                    for (int x = 0; x < 373; x++)
                    {
                        float edge = x < 9 ? 9 - x - 0.5f : x >= 364 ? x - 364 + 0.5f : 0, rise = y - 8.5f;
                        if (edge * edge + rise * rise > 84) continue;
                        atlas.SetPixel(x, 180 + 22 * k + y, bars[k].Sheet.GetPixel(bars[k].X - 52 + x, bars[k].Y - 2 + y));
                    }

            for (int n = 0; n < ShakadouVoices.Length; n++)
            {
                int left = 69 + 435 * (n % 2), top = 134 + 75 * (n / 2), at = 250 + 78 * n;
                atlas.BlitRect(voice, new Rect2I(left, top, 387, 74), new Vector2I(0, at));
                for (int y = at + 46; y < at + 67; y++) atlas.FillRect(new Rect2I(98, y, 180, 1), atlas.GetPixel(97, y));
            }
            return _menuAtlas = ImageTexture.CreateFromImage(atlas);
        }
        finally
        {
            foreach (var sheet in sheets) sheet?.Dispose();
        }
    }

    private Control Piece(Control parent, Rect2 region, float x, float y, float width, float height, int side = 0, int edge = 0, bool tile = false)
    {
        var piece = new NinePatchRect
        {
            Texture = MenuAtlas(), RegionRect = region, Position = new Vector2(x, y), Size = new Vector2(width, height),
            PatchMarginLeft = side, PatchMarginRight = side, PatchMarginTop = edge, PatchMarginBottom = edge,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        if (tile) piece.AxisStretchVertical = NinePatchRect.AxisStretchMode.Tile;
        parent.AddChild(piece);
        return piece;
    }

    private Texture2D? Crop(string path, float x, float y, float width, float height) => Tex(path) is Texture2D sheet
        ? new AtlasTexture { Atlas = sheet, Region = new Rect2(x, y, width, height), FilterClip = true } : null;

    private string Words(string english, string japanese) => _english ? english : japanese;

    private Control Panel(Control parent, float x, float y, float width, float height, string title)
    {
        var panel = Piece(parent, PanelPiece, x, y, width, height, 22, 22, true);
        Piece(panel, HeaderPiece, width / 2 - 191, 10, 382, 29, 16, 12);
        Caption(panel, title, new Rect2(width / 2 - 160, 10, 320, 28), 20, true, Colors.White, MenuInk);
        return panel;
    }

    private static readonly GradientTexture2D RowGlow = new()
    {
        Width = 200, Height = 1,
        Gradient = new Gradient { Offsets = new[] { 0f, 0.6f, 1f }, Colors = new[] { new Color("beaaffd0"), new Color("beaaffd0"), new Color("beaaff00") } },
    };

    private void MenuRow(Control panel, float y, string text, float width = 148)
    {
        panel.AddChild(new TextureRect
        {
            Texture = RowGlow, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, MouseFilter = MouseFilterEnum.Ignore,
            Position = new Vector2(24, y + 3), Size = new Vector2(width + 32, 7),
        });
        Piece(panel, DiamondPiece, 23, y - 9, 17, 17);
        Caption(panel, text, new Rect2(46, y - 13, width, 26), 17, false, MenuInk, Colors.White);
    }

    private void MenuCheck(Control panel, float x, float y, string text, float width, Func<bool> get, Action<bool> set)
    {
        Check(panel, x, y - 11, get, set);
        Caption(panel, text, new Rect2(x + 28, y - 13, width, 26), 16, false, MenuInk, Colors.White);
    }

    private void MenuSlider(Control panel, float x, float y, int plate, Func<int> get, Action<int> set)
    {
        Piece(panel, PlatePiece(plate), x, y - 9, 373, 18);
        Slider(panel, "sys/config/", "btn", "bar0", x + 52, y - 7, get, set);
    }

    private void ShakadouConfig(Control page, int tab, Action back)
    {
        var holder = new Control { Position = new Vector2(34, 84), Size = new Vector2(892, 382), MouseFilter = MouseFilterEnum.Ignore };
        page.AddChild(holder);
        ShakadouPage(holder, tab, true, back);
    }

    private Vector2 ShakadouPage(Control page, int tab, bool wide, Action back)
    {
        const string folder = "sys/config/";
        string[] onoff = { folder + "onoff0", folder + "onoff1" };
        float column = 0, next = 0, tallest = 0;
        Control Section(string title, float height)
        {
            var panel = Panel(page, column, next, 442, height, title);
            next += height + 8;
            tallest = Math.Max(tallest, next - 8);
            return panel;
        }
        void SecondColumn()
        {
            if (!wide) return;
            column = 450;
            next = 0;
        }
        switch (tab)
        {
            case 0:
            {
                var system = Section(Words("Operation", "オペレーション"), Desktop ? 382 : 196);
                float y = 70;
                if (Desktop)
                {
                    ShakadouDisplay(system, y);
                    y += 138;
                }
                MenuRow(system, y, Words("Screen border", "画面外壁紙"));
                Radio(system, new[] { folder + "wall0", folder + "wall1", folder + "wall2" }, 202, y - 14, 77, () => _sys.Wall, v => { _sys.Wall = v; ApplyMargin(); });
                y += 46;
                if (Desktop)
                {
                    MenuRow(system, y, Words("Mouse cursor", "マウスカーソル"));
                    Radio(system, new[] { folder + "cursor0", folder + "cursor1", folder + "cursor2" }, 202, y - 14, 77, () => _sys.Cursor, v => { _sys.Cursor = v; ApplyConfig(); });
                    y += 46;
                }
                MenuRow(system, y, Words("Ending skits", "終了時の掛け合い"));
                Radio(system, onoff, 202, y - 14, 114, () => _sys.ExitSkits ? 0 : 1, v => _sys.ExitSkits = v == 0);
                y += 46;
                MenuRow(system, y, Words("Menu language", "メニュー言語"));
                ConfigButton(system, "English", 202, (int)y - 14, 110, _english, () => ChangeLanguage(true, back), 28);
                ConfigButton(system, "日本語", 316, (int)y - 14, 110, !_english, () => ChangeLanguage(false, back), 28);

                SecondColumn();
                float step = Desktop ? 36 : 46;
                var effects = Section(Words("Effects", "エフェクト"), 54 + 3 * step);
                string[] names = _english ? new[] { "Screen effects", "Menu effects", "Click skips effects" } : new[] { "画面エフェクト", "システムエフェクト", "エフェクトキャンセル" };
                for (int k = 0; k < 3; k++)
                {
                    int effect = k;
                    MenuRow(effects, 46 + step / 2 + step * k, names[k]);
                    Radio(effects, onoff, 202, 32 + step / 2 + step * k, 114, () => _sys.Effects[effect] ? 0 : 1, v => _sys.Effects[effect] = v == 0);
                }
                step = Desktop ? 27 : 42;
                var confirm = Section(Words("Confirmations", "確認ダイアログ"), Desktop ? 212 : 54 + 6 * step);
                string[] asks = _english
                    ? new[] { "Save", "Load", "Quick save", "Quick load", "Move a save", "Delete a save", "Previous choice", "Next choice", "Quick jump", "Reset settings", "Return to title", "Exit the game" }
                    : new[] { "セーブ", "ロード", "クイックセーブ", "クイックロード", "セーブデータ移動", "セーブデータ削除", "前の選択肢へジャンプ", "次の選択肢へジャンプ", "クイックジャンプ", "設定初期化", "タイトル画面に戻る", "ゲームを終了" };
                for (int n = 0; n < 12; n++)
                {
                    int index = n;
                    MenuCheck(confirm, 34 + 200 * (n / 6), 44 + step / 2 + step * (n % 6), asks[n], 164, () => _sys.Confirm[index], v => _sys.Confirm[index] = v);
                }
                break;
            }
            case 1:
            {
                float gap = Desktop ? 0 : 10;
                Control Mode(string title, string label, float height)
                {
                    var panel = Section(title, height);
                    MenuRow(panel, 54, label);
                    return panel;
                }
                float ticks = 100 + gap;
                var text = Mode(Words("Message Display", "メッセージ表示"), Words("Text speed", "メッセージ速度"), 122 + 2 * gap);
                MenuSlider(text, 34, 76 + gap / 2, 1, () => _sys.TextSpeed, v => _sys.TextSpeed = v);
                MenuCheck(text, 26, ticks, Words("Pause at punctuation", "句読点ウェイト"), 164, () => _sys.PointWait, v => _sys.PointWait = v);
                MenuCheck(text, 230, ticks, Words("Show read text at once", "既読文章の瞬間表示"), 166, () => _sys.ReadInstant, v => _sys.ReadInstant = v);
                var auto = Mode(Words("Auto Mode", "オートモード"), Words("Auto speed", "オートモード速度"), 122 + 2 * gap);
                MenuSlider(auto, 34, 76 + gap / 2, 1, () => _sys.AutoWait, v => _sys.AutoWait = v);
                MenuCheck(auto, 26, ticks, Words("Stop auto at choices", "選択肢でオート解除"), 164, () => _sys.AutoStopAtChoice, v => _sys.AutoStopAtChoice = v);
                MenuCheck(auto, 230, ticks, Words("Wait for voices", "ボイス再生終了を待つ"), 166, () => _sys.AutoWaitVoice, v => _sys.AutoWaitVoice = v);
                var skip = Section(Words("Skip Mode", "スキップモード"), 122 + 2 * gap);
                MenuRow(skip, 62 + gap / 2, Words("Skip mode", "スキップモード"));
                Radio(skip, new[] { folder + "already0", folder + "already1" }, 202, 48 + gap / 2, 114, () => _sys.SkipAll ? 1 : 0, v => _sys.SkipAll = v == 1);
                if (_english)
                {
                    var modes = skip.GetChildren().OfType<TextureButton>().TakeLast(2).ToArray();
                    Caption(modes[0], "Read", new Rect2(0, 0, 110, 28), 16, true, Colors.White, MenuInk);
                    Caption(modes[1], "Everything", new Rect2(0, 0, 110, 28), 16, true, Colors.White, MenuInk);
                }
                MenuCheck(skip, 26, ticks - 2, Words("Stop skip at choices", "選択肢でスキップ解除"), 164, () => _sys.SkipStopAtChoice, v => _sys.SkipStopAtChoice = v);
                MenuCheck(skip, 230, ticks - 2, Words("Auto-skip read text", "既読文章のオートスキップ"), 166, () => _sys.AutoSkipRead, v => _sys.AutoSkipRead = v);

                SecondColumn();
                float step = Desktop ? 32 : 42;
                var font = Section(Words("Font", "フォント"), Desktop ? 246 : 280);
                MenuRow(font, 60, Words("Font", "フォントタイプ"));
                var plate = Sprite(font, folder + "font_plate0", 76, 78);
                plate.SelfModulate = new Color(1, 1, 1, _sys.WindowAlpha / 100f);
                Sprite(font, folder + "font_frame0", 76, 78);
                Text(font, "VL Gothic", 84, 77, 20, Colors.White, MenuInk, font: _font);
                var styles = new (string Name, Func<bool> Get, Action<bool> Set)[]
                {
                    (Words("Bold", "太文字"), () => _sys.FontBold, v => _sys.FontBold = v), (Words("Shadow", "影文字"), () => _sys.FontShadow, v => _sys.FontShadow = v),
                    (Words("Outline", "縁文字"), () => _sys.FontOutline, v => _sys.FontOutline = v), (Words("Name colour", "グラデーション"), () => _sys.FontGradation, v => _sys.FontGradation = v),
                };
                for (int i = 0; i < styles.Length; i++)
                {
                    var style = styles[i];
                    MenuCheck(font, 76, 126 + step * i, style.Name, 240, style.Get, v => { style.Set(v); ApplyWindowStyle(); });
                }
                var window = Mode(Words("Window", "ウィンドウ"), Words("Window opacity", "ウィンドウ不透明度"), 128 + 2 * gap);
                MenuSlider(window, 34, 77 + gap / 2, 2, () => _sys.WindowAlpha, v =>
                {
                    _sys.WindowAlpha = v;
                    plate.SelfModulate = new Color(1, 1, 1, v / 100f);
                    ApplyWindowStyle();
                });
                MenuCheck(window, 34, ticks + 3, Words("Simple window during event pictures", "イベントＣＧ表示時はシンプルなウィンドウに変更"), 360, () => _sys.SimpleWindow, v => { _sys.SimpleWindow = v; ApplyWindowStyle(); });
                break;
            }
            case 2:
            {
                string[] names = _english
                    ? new[] { "Master volume", "Music volume", "Sound effect volume", "Menu sound volume", "Voice volume", "Menu voice volume" }
                    : new[] { "マスター音量", "ＢＧＭ音量", "ＳＥ音量", "システムＳＥ音量", "ボイス音量", "システムボイス音量" };
                void Volume(Control panel, int index, int row)
                {
                    MenuRow(panel, 64 + 80 * row, names[index], 200);
                    MenuSlider(panel, 22, 95 + 80 * row, 0, () => _sys.Volume[index], v => { _sys.Volume[index] = v; ApplyVolumes(); TestSound(index); });
                    Check(panel, 402, 84 + 80 * row, () => _sys.Mute[index], v => { _sys.Mute[index] = v; ApplyVolumes(); });
                }
                var sounds = Section(Words("Sound Settings", "サウンド設定"), 382);
                for (int i = 0; i < 4; i++) Volume(sounds, i, i);
                SecondColumn();
                float step = Desktop ? 32 : 44;
                var voices = Section(Words("Voice Settings", "ボイス設定"), Desktop || wide ? 382 : 230 + 3 * step);
                for (int i = 0; i < 2; i++) Volume(voices, i + 4, i);
                MenuCheck(voices, 60, 228, Words("Lower music while speaking", "ボイス再生時にＢＧＭ音量を下げる"), 320, () => _sys.BgmDown, v => _sys.BgmDown = v);
                MenuCheck(voices, 60, 228 + step, Words("Lower sounds while speaking", "ボイス再生時にＳＥ音量を下げる"), 320, () => _sys.SeDown, v => _sys.SeDown = v);
                MenuCheck(voices, 60, 228 + 2 * step, Words("Stop voice on next line", "改ページ時にボイスを停止させる"), 320, () => _sys.VoiceCancel, v => _sys.VoiceCancel = v);
                break;
            }
            default:
            {
                tallest = wide ? 382 : 58 + 80 * ShakadouVoices.Length;
                var panel = Panel(page, 0, 0, wide ? 892 : 442, tallest, Words("Character Voices", "個別ボイス設定"));
                string[] names = _english
                    ? new[] { "Shakadou Gyoubu", "Kugenuma Sakura", "Inoue Jun", "Oomura Yoshitsugu", "Hume Hellsing", "Other men", "Other women" }
                    : new[] { "釈迦堂 刑部", "鵠沼 さくら", "井上 準", "大村 ヨシツグ", "ヒューム・ヘルシング", "モブ男", "モブ女" };
                for (int n = 0; n < ShakadouVoices.Length; n++)
                {
                    string group = ShakadouVoices[n];
                    float x = wide ? 37 + 431 * (n % 2) : 27, y = wide ? 54 + 79 * (n / 2) : 48 + 80 * n;
                    Piece(panel, CardPiece(n), x, y, 387, 74);
                    Caption(panel, names[n], new Rect2(x + 101, y + 44, 185, 26), 17, false, MenuInk, Colors.White);
                    Slider(panel, folder, "btn", "bar1", x + 119, y + 26, () => _sys.CharaVolume.GetValueOrDefault(group, 100), v => { _sys.CharaVolume[group] = v; ApplyVolumes(); });
                    Check(panel, x + 326, y + 21, () => _sys.CharaMute.GetValueOrDefault(group), v => { _sys.CharaMute[group] = v; ApplyVolumes(); });
                    Button(panel, folder + "test", x + 357, y + 21, () =>
                    {
                        SystemVoice(3, group);
                        _testGroup = group;
                        ApplyVolumes();
                    });
                }
                break;
            }
        }
        return new Vector2(wide ? 892 : 442, tallest);
    }

    private void ShakadouDisplay(Control panel, float y)
    {
        const string folder = "sys/config/";
        var host = GetWindow();
        var modes = new TextureButton[2];
        var aspects = new TextureButton[2];
        TextureButton picker = null!;
        Vector2I WindowSize() => _sys.Fullscreen && _sys.WindowWidth > 0 && _sys.WindowHeight > 0
            ? new Vector2I(_sys.WindowWidth, _sys.WindowHeight) : host.Size;
        MenuRow(panel, y, Words("Screen mode", "スクリーンモード"));
        MenuRow(panel, y + 46, Words("Window size", "ウィンドウサイズ"));
        MenuRow(panel, y + 92, Words("Aspect ratio", "画面比率"));
        for (int i = 0; i < 2; i++)
        {
            int index = i;
            modes[i] = Button(panel, folder + "screen" + i, 202 + 114 * i, y - 14, () =>
            {
                SetFullscreen(index == 1);
                modes[1 - index].GrabFocus();
            }, 4);
            if (_english) Caption(modes[i], i == 0 ? "Window" : "Full screen", new Rect2(0, 0, 110, 28), 16, true, Colors.White, MenuInk);
        }
        picker = ConfigButton(panel, "", 202, (int)y + 32, 224, false, () => ShowSizes(picker, WindowSize()), 28);
        var caption = picker.GetChild<Label>(-1);
        for (int i = 0; i < 2; i++)
        {
            int index = i;
            aspects[i] = Button(panel, folder + "aspect" + i, 202 + 114 * i, y + 78, () =>
            {
                var current = WindowSize();
                var size = ScenePlayer.WindowSizeChoices(host, true)
                    .Where(s => ScenePlayer.AspectName(s) == (index == 0 ? "16:9" : "4:3")).MinBy(s => (s - current).LengthSquared());
                if (size != Vector2I.Zero) ChooseSize(size);
                picker.GrabFocus();
            }, 4);
        }
        void Refresh()
        {
            var size = WindowSize();
            if (size.X <= 0 || size.Y <= 0) return;
            caption.Text = SizeText(size) + "  ▼";
            _sys.Aspect = ScenePlayer.AspectName(size) switch { "16:9" => 0, "4:3" => 1, _ => -1 };
            for (int i = 0; i < 2; i++)
            {
                Select(modes[i], _sys.Fullscreen == (i == 1));
                Select(aspects[i], _sys.Aspect == i);
            }
        }
        _refreshDisplay = Refresh;
        host.SizeChanged += Refresh;
        picker.TreeExiting += () =>
        {
            host.SizeChanged -= Refresh;
            _refreshDisplay = null;
        };
        Refresh();
    }
}
