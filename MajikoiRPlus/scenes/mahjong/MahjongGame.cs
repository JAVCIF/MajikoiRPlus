using System;
using System.Collections.Generic;
using System.Text;
using Godot;
using MajikoiRPlus.Achievements;
using MajikoiRPlus.Game;
using Nexas.Pac;

namespace MajikoiRPlus.Mahjong;

public partial class MahjongGame : Control, IMahjongHost
{
    [Signal] public delegate void ClosedEventHandler();

    public const string ScenePath = "res://scenes/mahjong/MahjongGame.tscn";
    const string LauncherPath = "res://scenes/launcher/GameLauncher.tscn";

    const string SettingsFile = "user://mahjong.cfg";
    static readonly Vector2 Screen = new(1280, 720);

    bool running;
    int saveTimer;
    string message = "";
    readonly int[] lastSave = new int[Mj.SaveCount];
    readonly long[] order = new long[Mj.MaxSprites + Mj.MaxTexts];
    Font font = null!;

    public override void _Ready()
    {
        FocusMode = FocusModeEnum.All;
        TextureFilter = TextureFilterEnum.Linear;
        font = new SystemFont
        {
            FontNames = new[] { "Yu Gothic UI", "Yu Gothic", "Meiryo", "Noto Sans CJK JP", "Noto Sans JP", "Hiragino Sans", "sans-serif" },
            FontWeight = 700,
            AllowSystemFallback = true,
        };
        FontFallback.Cjk(font);
        MakePlayers();
        PrepareInput();

        try
        {
            art = MajikoiR.Open(GameIdentity.ChosenDirectory(GameId.MajikoiR));
            string? path = MahjongPack.Locate();
            if (path != null) pack = PacArchive.Open(path);
            string? lettering = GameIdentity.PreferredLanguage == LanguagePacks.English ? MahjongPack.LocateEnglish() : null;
            if (lettering != null) english = PacArchive.Open(lettering);
        }
        catch (Exception e)
        {
            GD.PushError("[mahjong] " + e);
        }
        if (art == null) message = "Select Majikoi! R in launcher settings.";
        else if (pack != null) StartGame();
        else message = "Mahjong.pac could not be opened.";
    }

    void StartGame()
    {
        Mj.Host = this;
        int[]? saved = LoadSettings();
        if (saved != null) for (int i = 0; i < 5; i++) Mj.SaveSet(i, saved[i]);
        Mj.Boot();
        if (saved != null) for (int i = 5; i < Mj.SaveCount; i++) Mj.SaveSet(i, saved[i]);
        ReadSettings(lastSave);
        running = true;
    }

    public void Achievement(string id) => AchievementService.Instance?.Unlock(id, true, this);

    public override void _PhysicsProcess(double delta)
    {
        UpdateMusic((float)delta);
        if (!running) return;

        int held = ReadInput();
        try
        {
            if (Mj.Step(held) == 0) { CloseGame(); return; }
            LookUpPrompts();
        }
        catch (Exception e)
        {
            running = false;
            message = "The game stopped: " + e.Message;
            GD.PushError(e.ToString());
        }

        if (++saveTimer >= 60) { saveTimer = 0; SaveSettings(); }
        QueueRedraw();
    }

    void CloseGame()
    {
        running = false;
        foreach (AudioStreamPlayer p in effects) p.Stop();
        voice.Stop();
        music.Stop();
        QueueRedraw();
        EmitSignal(SignalName.Closed);
        if (GetTree().CurrentScene == this) GetTree().ChangeSceneToFile(LauncherPath);
    }

    public override void _ExitTree()
    {
        if (running) SaveSettings();
        ReleaseInput();
        if (ReferenceEquals(Mj.Host, this)) Mj.Host = null;
        pack?.Dispose();
        pack = null;
        english?.Dispose();
        english = null;
    }

    public override void _Notification(int what)
    {
        if (what != NotificationWMGoBackRequest) return;
        if (!running) CloseGame();
        else if (Mj.OnTitle()) { SaveSettings(); CloseGame(); }
        else latched |= Mj.PadCross;
    }

    float FitScale => Mathf.Min(Size.X / Screen.X, Size.Y / Screen.Y);
    Vector2 FitOffset => (Size - Screen * FitScale) / 2;
    Vector2 ToGame(Vector2 p) => FitScale > 0 ? (p - FitOffset) / FitScale : p;

    static Color ToColor(int rgba) => new((uint)rgba);

    public override void _Draw()
    {
        DrawRect(new Rect2(Vector2.Zero, Size), Colors.Black);
        DrawSetTransform(FitOffset, 0, Vector2.One * FitScale);
        if (message != "")
            DrawMultilineString(font, new Vector2(80, 320), message, HorizontalAlignment.Center, 1120, 26);
        if (!running) return;

        int count = 0;
        for (int i = 1; i < Mj.MaxSprites; i++)
            if (Mj.SprUsed[i] != 0 && Mj.SprHidden[i] == 0 && (Mj.SprColour[i] & 255) != 0 && Mj.SprW[i] > 0 && Mj.SprH[i] > 0)
                order[count++] = ((long)(4096 - Mj.SprLayer[i]) << 20) | (uint)i;
        for (int i = 1; i < Mj.MaxTexts; i++)
            if (Mj.TxtUsed[i] != 0 && Mj.TxtHidden[i] == 0)
                order[count++] = ((long)(4096 - Mj.TxtLayer[i]) << 20) | (uint)(Mj.MaxSprites + i);
        Array.Sort(order, 0, count);

        for (int n = 0; n < count; n++)
        {
            int i = (int)(order[n] & 0xFFFFF);
            if (i < Mj.MaxSprites) DrawSprite(i); else DrawText(i - Mj.MaxSprites);
        }
        if (Mj.Loading != 0)
            DrawString(font, new Vector2(1060, 690), "Now loading", HorizontalAlignment.Left, -1, 26);
    }

    void DrawSprite(int i)
    {
        int tex = Mj.SprTex[i];
        if (tex <= 0 || tex > textures.Count) return;
        if (Mj.SprU[i] == 828 && Mj.SprV[i] == 73 && textureIds.TryGetValue("MahjongPart5.gtf", out int labels)) tex = labels;
        float w = (float)(Mj.SprW[i] * Mj.SprScaleX[i]), h = (float)(Mj.SprH[i] * Mj.SprScaleY[i]);
        float x = Mj.SprX[i], y = Mj.SprY[i];
        if (Mj.SprCentre[i] != 0) { x += (Mj.SprW[i] - w) / 2; y += (Mj.SprH[i] - h) / 2; }
        if (Mj.SprU[i] == 140 && Mj.SprV[i] == 462 && Mj.SprUW[i] == 110 && Mj.SprVH[i] == 20) return;
        if (IsSpareCopy(i) || DrawPrompt(i)) return;
        if (Mj.CallMenuPercent != 100 && Mj.CallMenuPart(i))
        {
            x = Mj.CallMenuX(Mj.SprX[i]);
            y = Mj.CallMenuY(Mj.SprY[i]);
            w = w * Mj.CallMenuPercent / 100;
            h = Mj.CallMenuY(Mj.SprY[i] + Mj.SprH[i]) - y;
        }
        if (textures[tex - 1].GetWidth() == 128)
        {
            DrawTextureRect(textures[tex - 1], new Rect2(x, y, w, h), false, ToColor(Mj.SprColour[i]));
            return;
        }
        DrawTextureRectRegion(textures[tex - 1], new Rect2(x, y, w, h),
            new Rect2(Mj.SprU[i], Mj.SprV[i], Mj.SprUW[i], Mj.SprVH[i]), ToColor(Mj.SprColour[i]));
    }

    readonly Dictionary<string, (int Size, List<string> Rows)> englishRows = new();

    (int Size, List<string> Rows) FitEnglish(string text)
    {
        if (englishRows.TryGetValue(text, out (int Size, List<string> Rows) fit)) return fit;
        foreach (int size in new[] { 32, 30, 28, 26 })
        {
            var rows = new List<string> { "" };
            foreach (string word in text.Split(' '))
            {
                string longer = rows[^1] == "" ? word : rows[^1] + " " + word;
                if (rows[^1] != "" && font.GetStringSize(longer, HorizontalAlignment.Left, -1, size).X > 690) rows.Add(word);
                else rows[^1] = longer;
            }
            fit = (size, rows);
            if (rows.Count <= (size > 28 ? 2 : 3)) break;
        }
        return englishRows[text] = fit;
    }

    bool DrawEnglish(int t, Color colour, Color outline)
    {
        var japanese = new StringBuilder();
        for (int k = 0; k < Mj.TxtLength[t]; k++) japanese.Append(Mj.CharOf(Mj.TxtCodes[t * Mj.MaxChars + k]));
        string? text = MahjongEnglish.Find(japanese.ToString());
        if (text == null) return false;
        (int size, List<string> rows) = FitEnglish(text);
        float height = size * 1.3f;
        float middle = (float)Mj.TxtY[t] - 30 + 149 / 2f - 4;
        float first = middle - (rows.Count - 1) * height / 2 + (font.GetAscent(size) - font.GetDescent(size)) / 2;
        for (int r = 0; r < rows.Count; r++)
            DrawStringOutline(font, new Vector2((float)Mj.TxtX[t], first + r * height), rows[r], HorizontalAlignment.Left, -1, size, 8, outline);
        for (int r = 0; r < rows.Count; r++)
            DrawString(font, new Vector2((float)Mj.TxtX[t], first + r * height), rows[r], HorizontalAlignment.Left, -1, size, colour);
        return true;
    }

    void DrawText(int t)
    {
        int size = Mathf.Max(8, (int)Mj.TxtW[t]);
        float step = (float)(Mj.TxtW[t] + Mj.TxtGapX[t]);
        float baseline = (float)Mj.TxtY[t] + ((float)Mj.TxtH[t] + font.GetAscent(size) - font.GetDescent(size)) / 2;
        Color colour = ToColor(Mj.TxtColour[t]);
        var outline = new Color(0.36f, 0.12f, 0.27f, colour.A);
        if (english != null && DrawEnglish(t, colour, outline)) return;
        for (int pass = 0; pass < 2; pass++)
        {
            float x = (float)Mj.TxtX[t], y = baseline;
            for (int k = 0; k < Mj.TxtLength[t]; k++, x += step)
            {
                int code = Mj.TxtCodes[t * Mj.MaxChars + k];
                if (code == '\n')
                {
                    x = (float)Mj.TxtX[t] - step;
                    y += (float)(Mj.TxtH[t] + Mj.TxtGapY[t]);
                    continue;
                }
                string c = Mj.CharOf(code).ToString();
                if (pass == 0) DrawStringOutline(font, new Vector2(x, y), c, HorizontalAlignment.Left, -1, size, 8, outline);
                else DrawString(font, new Vector2(x, y), c, HorizontalAlignment.Left, -1, size, colour);
            }
        }
    }

    static void ReadSettings(int[] into) { for (int i = 0; i < Mj.SaveCount; i++) into[i] = Mj.SaveGet(i); }

    int[]? LoadSettings()
    {
        var cfg = new ConfigFile();
        if (cfg.Load(SettingsFile) != Error.Ok || !cfg.HasSectionKey("game", "settings")) return null;
        int[] v = cfg.GetValue("game", "settings").AsInt32Array();
        return v.Length == Mj.SaveCount ? v : null;
    }

    void SaveSettings()
    {
        if (Mj.Obj() == 0) return;
        var now = new int[Mj.SaveCount];
        ReadSettings(now);
        if (now.AsSpan().SequenceEqual(lastSave)) return;
        now.CopyTo(lastSave, 0);
        var cfg = new ConfigFile();
        cfg.Load(SettingsFile);
        cfg.SetValue("game", "settings", now);
        cfg.Save(SettingsFile);
    }
}
