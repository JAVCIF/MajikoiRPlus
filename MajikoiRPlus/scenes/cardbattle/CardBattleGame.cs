using System;
using System.Text;
using Godot;
using MajikoiRPlus.Achievements;
using MajikoiRPlus.Game;
using Nexas.Pac;

namespace MajikoiRPlus.CardBattle;

public partial class CardBattleGame : Control, ICardBattleHost
{
    [Signal] public delegate void ClosedEventHandler();

    public const string ScenePath = "res://scenes/cardbattle/CardBattleGame.tscn";
    const string LauncherPath = "res://scenes/launcher/GameLauncher.tscn";
    const string SettingsFile = "user://cardbattle.cfg";

    const int FadeItem = 0, SpriteItem = 1, TextItem = 2;
    const int CutInFront = 407, CutInBack = 409;
    const float CutInTop = 160, CutInBottom = 560;
    const double TiltDepth = 0.25;

    static readonly Vector2 Screen = new(1280, 720);
    static readonly Color TextOutline = new(0.05f, 0.03f, 0.08f);

    bool running;
    string message = "";
    readonly (long Key, int Item)[] order = new (long, int)[Kt.MaxSprites + Kt.MaxTexts + 1];
    readonly Vector2[] points = new Vector2[4], uvs = new Vector2[4];
    readonly Color[] colours = new Color[4], corners = new Color[4];
    Font font = null!;

    public override void _Ready()
    {
        FocusMode = FocusModeEnum.All;
        TextureFilter = TextureFilterEnum.LinearWithMipmaps;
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
            string? path = CardBattlePack.Locate();
            if (path != null) pack = PacArchive.Open(path);
            string? lettering = GameIdentity.PreferredLanguage == LanguagePacks.English ? CardBattlePack.LocateEnglish() : null;
            if (lettering != null) english = PacArchive.Open(lettering);
        }
        catch (Exception e)
        {
            GD.PushError("[cardbattle] " + e);
        }
        if (art == null) message = "Select Majikoi! R in launcher settings.";
        else if (pack != null) StartGame();
        else message = "CardBattle.pac could not be opened.";
    }

    void StartGame()
    {
        Kt.Host = this;
        int[]? saved = LoadSettings();
        for (int i = 0; i < Kt.SaveCount; i++) Kt.SaveSet(i, saved != null ? saved[i] : 0);
        Kt.Boot();
        running = true;
        Kt.AchProgress();
    }

    public void Achievement(string id) => AchievementService.Instance?.Unlock(id, true, this);

    public override void _PhysicsProcess(double delta)
    {
        UpdateMusic((float)delta);
        if (!running) return;

        int held = ReadInput();
        try
        {
            if (Kt.Step(held) == 0) { CloseGame(); return; }
        }
        catch (Exception e)
        {
            running = false;
            message = "The game stopped: " + e.Message;
            GD.PushError(e.ToString());
        }
        QueueRedraw();
    }

    void CloseGame()
    {
        Save();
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
        if (running) Save();
        ReleaseInput();
        if (ReferenceEquals(Kt.Host, this)) Kt.Host = null;
        pack?.Dispose();
        pack = null;
        english?.Dispose();
        english = null;
    }

    public override void _Notification(int what)
    {
        if (what != NotificationWMGoBackRequest) return;
        if (!running || Kt.OnTitle()) CloseGame();
        else latched |= Kt.PadCross;
    }

    float FitScale => Mathf.Min(Size.X / Screen.X, Size.Y / Screen.Y);
    Vector2 FitOffset => (Size - Screen * FitScale) / 2;
    Vector2 ToGame(Vector2 p) => FitScale > 0 ? (p - FitOffset) / FitScale : p;

    static Color ToColor(int rgba) => new((uint)rgba);

    static long DrawKey(int layer, int kind, int age) => (long)(4096 - layer) << 40 | (long)kind << 32 | (uint)age;

    public override void _Draw()
    {
        DrawRect(new Rect2(Vector2.Zero, Size), Colors.Black);
        DrawSetTransform(FitOffset, 0, Vector2.One * FitScale);
        if (message != "")
            DrawMultilineString(font, new Vector2(80, 320), message, HorizontalAlignment.Center, 1120, 26);
        if (!running) return;

        int count = 0;
        for (int i = 1; i < Kt.MaxSprites; i++)
            if (Kt.SprUsed[i] != 0 && Kt.SprHidden[i] == 0 && Kt.SprTex[i] != Kt.ClipTexture)
                order[count++] = (DrawKey(Kt.SprLayer[i], SpriteItem, Kt.SprOrder[i]), i);
        for (int i = 1; i < Kt.MaxTexts; i++)
            if (Kt.TxtUsed[i] != 0 && Kt.TxtHidden[i] == 0)
                order[count++] = (DrawKey(Kt.TxtLayer[i], TextItem, i), i);
        if (Kt.FadeState != 0)
            order[count++] = (DrawKey(Kt.FadeLayer, FadeItem, 0), 0);
        Array.Sort(order, 0, count);

        for (int n = 0; n < count; n++)
        {
            (long key, int item) = order[n];
            int kind = (int)(key >> 32 & 0xFF);
            if (kind == FadeItem) DrawRect(new Rect2(Vector2.Zero, Screen), ToColor(Kt.FadeColour));
            else if (kind == SpriteItem) DrawSprite(item);
            else DrawText(item);
        }
        DrawTouchButton();

        DrawSetTransform(Vector2.Zero, 0, Vector2.One);
        DrawBorder();
    }

    void DrawBorder()
    {
        Vector2 edge = FitOffset;
        if (edge.Y > 0.5f)
        {
            DrawRect(new Rect2(0, 0, Size.X, edge.Y), Colors.Black);
            DrawRect(new Rect2(0, Size.Y - edge.Y, Size.X, edge.Y), Colors.Black);
        }
        if (edge.X > 0.5f)
        {
            DrawRect(new Rect2(0, 0, edge.X, Size.Y), Colors.Black);
            DrawRect(new Rect2(Size.X - edge.X, 0, edge.X, Size.Y), Colors.Black);
        }
    }

    void DrawSprite(int i)
    {
        int tex = Kt.SprTex[i];
        Texture2D? texture = tex > 0 && tex <= textures.Count ? textures[tex - 1] : null;
        if (texture == null && tex != Kt.WhiteTexture) return;

        bool visible = false, plain = true;
        for (int c = 0; c < 4; c++)
        {
            int rgba = Kt.SprColour[i * 4 + c];
            corners[c] = ToColor(rgba);
            visible |= (rgba & 255) != 0;
            plain &= rgba == Kt.SprColour[i * 4];
        }
        if (!visible) return;

        var source = new Rect2(Kt.SprU[i], Kt.SprV[i], Kt.SprUW[i], Kt.SprVH[i]);
        if (Kt.SprQuad[i] != 0)
        {
            DrawQuad(texture, source, Kt.SprFlip[i],
                Corner(i, 0), Corner(i, 1), Corner(i, 2), Corner(i, 3), 0, 1);
            return;
        }

        float left = (float)(Kt.SprX[i] - Kt.SprPivotX[i] * Kt.SprScaleX[i]), top = (float)(Kt.SprY[i] - Kt.SprPivotY[i] * Kt.SprScaleY[i]);
        var box = new Rect2(left, top, (float)(Kt.SprW[i] * Kt.SprScaleX[i]), (float)(Kt.SprH[i] * Kt.SprScaleY[i]));
        if (box.Size.X <= 0 || box.Size.Y <= 0) return;

        if (Kt.SprTilt[i] != 0)
        {
            DrawTilted(texture, source, Kt.SprFlip[i], box, Kt.SprTilt[i]);
            return;
        }
        if (Kt.SprLayer[i] is >= CutInFront and <= CutInBack && !CropToCutIn(ref box, ref source)) return;
        if (!plain || Kt.SprFlip[i] != 0)
        {
            Vector2 a = box.Position, d = box.End;
            DrawQuad(texture, source, Kt.SprFlip[i], a, new Vector2(d.X, a.Y), new Vector2(a.X, d.Y), d, 0, 1);
            return;
        }
        if (texture == null) DrawRect(box, corners[0]);
        else DrawTextureRectRegion(texture, box, source, corners[0]);
        DrawButtonIcon(i);
    }

    static Vector2 Corner(int i, int c) => new(Kt.SprCorner[i * 8 + c * 2], Kt.SprCorner[i * 8 + c * 2 + 1]);

    static bool CropToCutIn(ref Rect2 box, ref Rect2 source)
    {
        float top = Mathf.Max(box.Position.Y, CutInTop), bottom = Mathf.Min(box.End.Y, CutInBottom);
        if (bottom <= top) return false;
        float ratio = source.Size.Y / box.Size.Y;
        source = new Rect2(source.Position.X, source.Position.Y + (top - box.Position.Y) * ratio, source.Size.X, (bottom - top) * ratio);
        box = new Rect2(box.Position.X, top, box.Size.X, bottom - top);
        return true;
    }

    void DrawTilted(Texture2D? texture, Rect2 source, int flip, Rect2 box, double tilt)
    {
        double slope = TiltDepth * Math.Sin(tilt * Math.PI / 180);
        Vector2 Tilted(float x, float y)
        {
            double w = 1 + slope * (y - 360);
            return new Vector2((float)(640 + (x - 640) / w), (float)(360 + (y - 360) / w));
        }
        int strips = Math.Clamp((int)(box.Size.Y / 14), 4, 40);
        for (int n = 0; n < strips; n++)
        {
            float from = n / (float)strips, to = (n + 1) / (float)strips;
            float upper = box.Position.Y + box.Size.Y * from, lower = box.Position.Y + box.Size.Y * to;
            DrawQuad(texture, source, flip, Tilted(box.Position.X, upper), Tilted(box.End.X, upper),
                Tilted(box.Position.X, lower), Tilted(box.End.X, lower), from, to);
        }
    }

    void DrawQuad(Texture2D? texture, Rect2 source, int flip, Vector2 a, Vector2 b, Vector2 c, Vector2 d, float from, float to)
    {
        points[0] = a; points[1] = b; points[2] = d; points[3] = c;
        colours[0] = corners[0].Lerp(corners[2], from);
        colours[1] = corners[1].Lerp(corners[3], from);
        colours[2] = corners[1].Lerp(corners[3], to);
        colours[3] = corners[0].Lerp(corners[2], to);
        if (texture == null)
        {
            DrawPrimitive(points, colours, uvs);
            return;
        }
        Vector2 size = texture.GetSize();
        float left = (source.Position.X + 0.5f) / size.X, right = (source.End.X - 0.5f) / size.X;
        float top = source.Position.Y + 0.5f, height = source.Size.Y - 1;
        if ((flip & 1) != 0) (left, right) = (right, left);
        float upper = (top + height * ((flip & 2) != 0 ? 1 - from : from)) / size.Y;
        float lower = (top + height * ((flip & 2) != 0 ? 1 - to : to)) / size.Y;
        uvs[0] = new Vector2(left, upper); uvs[1] = new Vector2(right, upper);
        uvs[2] = new Vector2(right, lower); uvs[3] = new Vector2(left, lower);
        DrawPrimitive(points, colours, uvs, texture);
    }

    void DrawText(int t)
    {
        var written = new StringBuilder();
        for (int k = 0; k < Kt.TxtLength[t]; k++) written.Append(Kt.CharOf(Kt.TxtCodes[t * Kt.MaxChars + k]));
        string text = written.ToString();
        string? translated = english != null ? CardBattleEnglish.Find(text) : null;
        if (translated == "") return;

        float cell = (float)Kt.TxtW[t], height = (float)Kt.TxtH[t];
        int size = Mathf.Max(8, (int)(translated != null ? height * 0.8f : cell));
        Color top = ToColor(Kt.TxtTop[t]), bottom = ToColor(Kt.TxtBottom[t]);
        Color colour = top.Lerp(bottom, 0.5f);
        var outline = new Color(TextOutline, colour.A);
        float baseline = (float)Kt.TxtY[t] + (height + font.GetAscent(size) - font.GetDescent(size)) / 2;

        if (translated != null)
        {
            float width = font.GetStringSize(translated, HorizontalAlignment.Left, -1, size).X;
            var at = new Vector2((float)Kt.TxtX[t] - (Kt.TxtCentred[t] != 0 ? width / 2 : 0), baseline);
            DrawStringOutline(font, at, translated, HorizontalAlignment.Left, -1, size, 6, outline);
            DrawString(font, at, translated, HorizontalAlignment.Left, -1, size, colour);
            return;
        }

        float length = 0;
        foreach (char c in text) length += c < 128 ? cell / 2 : cell;
        float start = (float)Kt.TxtX[t] - (Kt.TxtCentred[t] != 0 ? length / 2 : 0);
        for (int pass = 0; pass < 2; pass++)
        {
            float x = start;
            foreach (char c in text)
            {
                float step = c < 128 ? cell / 2 : cell;
                var at = new Vector2(x, baseline);
                if (pass == 0) DrawStringOutline(font, at, c.ToString(), HorizontalAlignment.Left, -1, size, 6, outline);
                else DrawString(font, at, c.ToString(), HorizontalAlignment.Left, -1, size, colour);
                x += step;
            }
        }
    }

    static int[]? LoadSettings()
    {
        var cfg = new ConfigFile();
        if (cfg.Load(SettingsFile) != Error.Ok || !cfg.HasSectionKey("game", "progress")) return null;
        int[] v = cfg.GetValue("game", "progress").AsInt32Array();
        return v.Length == Kt.SaveCount ? v : null;
    }

    public void Save()
    {
        var now = new int[Kt.SaveCount];
        for (int i = 0; i < now.Length; i++) now[i] = Kt.SaveGet(i);
        var cfg = new ConfigFile();
        cfg.Load(SettingsFile);
        cfg.SetValue("game", "progress", now);
        cfg.Save(SettingsFile);
    }
}
