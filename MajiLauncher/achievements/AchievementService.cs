using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Godot;
using MajiRemake.Game;
using Nexas.Pac;

namespace MajiRemake.Achievements;

/// <summary>
/// Keeps track of which achievements are unlocked, saves them, and shows the unlock popup.
/// It is an autoload called "Achievements" (project.godot), so from anywhere call
/// <c>AchievementService.Instance.Unlock("mjr_002")</c>.
/// </summary>
public partial class AchievementService : Node
{
    [Signal] public delegate void UnlockedEventHandler(string id);
    [Signal] public delegate void ChangedEventHandler();

    /// <summary>The achievement list. A res:// path or a path on disk.</summary>
    [Export] public string CatalogPath = "res://achievements/achievements.json";
    /// <summary>Where unlocks are saved.</summary>
    [Export] public string SavePath = "user://achievements.json";

    public static AchievementService Instance { get; private set; } = null!;

    public AchievementCatalog Catalog { get; private set; } = new();
    public AchievementToast Toast { get; private set; } = null!;

    AchievementLanguage language = AchievementLanguage.English;
    /// <summary>Main language. The launcher sets this from its English / 日本語 buttons.</summary>
    public AchievementLanguage Language
    {
        get => language;
        set { if (language != value) { language = value; EmitSignal(SignalName.Changed); } }
    }

    readonly Dictionary<string, DateTime> unlocked = new();
    readonly HashSet<string> revealed = new();
    readonly Dictionary<string, Texture2D?> textures = new();

    public override void _EnterTree() => Instance = this;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        Catalog = AchievementCatalog.Parse(ReadText(CatalogPath) ?? "{}");
        language = MajiRemake.Game.GameIdentity.PreferredLanguage == MajiRemake.Game.LanguagePacks.Japanese
            ? AchievementLanguage.Japanese : AchievementLanguage.English;
        Load();
        var layer = new CanvasLayer { Layer = 120 };
        AddChild(layer);
        layer.AddChild(Toast = new AchievementToast());
    }

    // ------------------------------------------------------------------ queries

    public bool IsUnlocked(string id) => unlocked.ContainsKey(id);
    public DateTime? UnlockedAt(string id) => unlocked.TryGetValue(id, out DateTime t) ? t : null;
    public bool IsRevealed(string id) => revealed.Contains(id);

    /// <summary>True when the player may read the name and condition: unlocked, not hidden, or revealed.</summary>
    public bool IsVisible(AchievementDef a) => !a.Hidden || IsUnlocked(a.Id) || IsRevealed(a.Id);

    public (int Unlocked, int Total) Count(IEnumerable<AchievementDef> list)
    {
        int u = 0, t = 0;
        foreach (AchievementDef a in list) { t++; if (IsUnlocked(a.Id)) u++; }
        return (u, t);
    }

    public (int Unlocked, int Total) Count(AchievementGroup g) => Count(g.Achievements);
    public (int Unlocked, int Total) CountAll() => Count(Catalog.All);

    // ------------------------------------------------------------------ changes

    /// <summary>Unlocks an achievement and shows the popup. Returns false if it was already unlocked or doesn't exist.</summary>
    public bool Unlock(string id, bool showPopup = true)
    {
        if (!Catalog.ById.TryGetValue(id, out AchievementDef? a))
        {
            GD.PushWarning("Unknown achievement: " + id);
            return false;
        }
        if (unlocked.ContainsKey(id)) return false;
        unlocked[id] = DateTime.UtcNow;
        if (showPopup) Toast.Push(a);
        EmitSignal(SignalName.Unlocked, id);
        CheckAutoUnlocks(a.Group, showPopup);
        Save();
        EmitSignal(SignalName.Changed);
        return true;
    }

    /// <summary>Locks an achievement again (for testing).</summary>
    public void Lock(string id)
    {
        if (unlocked.Remove(id)) { Save(); EmitSignal(SignalName.Changed); }
    }

    public void Reveal(string id)
    {
        if (revealed.Add(id)) { Save(); EmitSignal(SignalName.Changed); }
    }

    public void ResetAll()
    {
        unlocked.Clear();
        revealed.Clear();
        Save();
        EmitSignal(SignalName.Changed);
    }

    void CheckAutoUnlocks(AchievementGroup g, bool showPopup)
    {
        foreach (AchievementDef a in g.Achievements)
        {
            if (a.Rule?.Type != "all_in_group" || unlocked.ContainsKey(a.Id)) continue;
            if (g.Achievements.All(o => o == a || unlocked.ContainsKey(o.Id))) Unlock(a.Id, showPopup);
        }
    }

    // ------------------------------------------------------------------ pictures

    /// <summary>All achievement pictures live in this archive (no loose images). Build it with pack_achievement_icons.py.</summary>
    public const string IconPack = "res://achievements/AchievementIcons.pac";
    PacArchive? iconPack;
    bool iconPackTried;

    PacArchive? IconArchive()
    {
        if (iconPackTried) return iconPack;
        iconPackTried = true;
        try
        {
            string? path = LanguagePacks.RealPath(IconPack, "user://achievements/AchievementIcons.pac");
            if (path != null) iconPack = PacArchive.Open(path);
            else GD.PushWarning("Achievement icon pack not found: " + IconPack);
        }
        catch (Exception e) { GD.PushWarning("Could not open the achievement icon pack: " + e.Message); }
        return iconPack;
    }

    /// <summary>A picture by its name inside AchievementIcons.pac, e.g. "majikoi/trop000.png".</summary>
    public Texture2D? Texture(string? path)
    {
        if (string.IsNullOrEmpty(path)) return null;
        if (textures.TryGetValue(path, out Texture2D? t)) return t;
        if (IconArchive() is { } pac && pac.TryGetEntry(path, out PacEntry entry))
        {
            var img = new Image();
            if (img.LoadPngFromBuffer(entry.ReadAllBytes()) == Error.Ok && !img.IsEmpty())
            {
                img.GenerateMipmaps();
                t = ImageTexture.CreateFromImage(img);
            }
        }
        if (t == null) GD.PushWarning("Achievement picture not found in the icon pack: " + path);
        return textures[path] = t;
    }

    readonly Dictionary<string, Texture2D?> greys = new();

    /// <summary>A black-and-white copy of a picture, for locked achievements.</summary>
    public Texture2D? GreyTexture(string? path)
    {
        if (string.IsNullOrEmpty(path)) return null;
        if (greys.TryGetValue(path, out Texture2D? g)) return g;
        Image? img = Texture(path)?.GetImage();
        if (img == null) return greys[path] = null;
        img = (Image)img.Duplicate();
        if (img.IsCompressed()) img.Decompress();
        img.Convert(Image.Format.Rgba8);
        for (int y = 0; y < img.GetHeight(); y++)
            for (int x = 0; x < img.GetWidth(); x++)
            {
                Color c = img.GetPixel(x, y);
                float l = c.R * 0.3f + c.G * 0.59f + c.B * 0.11f;
                l = 0.12f + l * 0.55f;
                img.SetPixel(x, y, new Color(l, l, l * 1.06f, c.A));
            }
        img.GenerateMipmaps();
        return greys[path] = ImageTexture.CreateFromImage(img);
    }

    public AudioStream? Sound(string name)
    {
        foreach (string ext in new[] { ".ogg", ".wav" })
        {
            string full = Resolve("sounds/" + name + ext);
            if (ResourceLoader.Exists(full)) return ResourceLoader.Load<AudioStream>(full);
            string disk = ProjectSettings.GlobalizePath(full);
            if (File.Exists(disk)) return ext == ".ogg" ? AudioStreamOggVorbis.LoadFromFile(disk) : AudioStreamWav.LoadFromFile(disk);
        }
        return null;
    }

    /// <summary>Paths in the catalog are relative to the catalog file.</summary>
    string Resolve(string path)
    {
        if (path.StartsWith("res://") || path.StartsWith("user://") || Path.IsPathRooted(path)) return path;
        string dir = CatalogPath.GetBaseDir();
        return dir.EndsWith("/") ? dir + path : dir + "/" + path;
    }

    // ------------------------------------------------------------------ saving

    static string? ReadText(string path)
    {
        using var f = Godot.FileAccess.Open(path, Godot.FileAccess.ModeFlags.Read);
        if (f == null)
        {
            GD.PushError($"Can't open {path}: {Godot.FileAccess.GetOpenError()}");
            return null;
        }
        return f.GetAsText();
    }

    sealed class SaveData
    {
        public Dictionary<string, DateTime> Unlocked { get; set; } = new();
        public List<string> Revealed { get; set; } = new();
    }

    void Load()
    {
        if (!Godot.FileAccess.FileExists(SavePath)) return;
        try
        {
            using var f = Godot.FileAccess.Open(SavePath, Godot.FileAccess.ModeFlags.Read);
            SaveData? s = JsonSerializer.Deserialize<SaveData>(f.GetAsText());
            if (s == null) return;
            foreach (var (id, t) in s.Unlocked) unlocked[id] = t;
            foreach (string id in s.Revealed) revealed.Add(id);
        }
        catch (Exception e) { GD.PushError("Achievement save could not be read: " + e.Message); }
    }

    void Save()
    {
        var s = new SaveData { Unlocked = new(unlocked), Revealed = revealed.ToList() };
        using var f = Godot.FileAccess.Open(SavePath, Godot.FileAccess.ModeFlags.Write);
        f?.StoreString(JsonSerializer.Serialize(s, new JsonSerializerOptions { WriteIndented = true }));
    }
}
