using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Godot;
using MajikoiRPlus.Game;

namespace MajikoiRPlus.Achievements;

public partial class AchievementService : Node
{
    [Signal] public delegate void UnlockedEventHandler(string id);
    [Signal] public delegate void ChangedEventHandler();

    [Export] public string CatalogPath = "res://achievements/achievements.json";

    [Export] public string SavePath = "user://achievements.json";

    public static AchievementService Instance { get; private set; } = null!;

    public AchievementCatalog Catalog { get; private set; } = new();
    public AchievementToast Toast { get; private set; } = null!;

    AchievementLanguage language = AchievementLanguage.English;

    public AchievementLanguage Language
    {
        get => language;
        set { if (language != value) { language = value; EmitSignal(SignalName.Changed); } }
    }

    readonly Dictionary<string, DateTime> unlocked = new();
    readonly HashSet<string> revealed = new();
    readonly AchievementIcons icons = new(GameIdentity.ChosenDirectory, "user://achievements/icons");

    public override void _EnterTree() => Instance = this;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        Catalog = AchievementCatalog.Parse(ReadText(CatalogPath) ?? "{}");
        language = MajikoiRPlus.Game.GameIdentity.PreferredLanguage == MajikoiRPlus.Game.LanguagePacks.Japanese
            ? AchievementLanguage.Japanese : AchievementLanguage.English;
        Load();
        var layer = new CanvasLayer { Layer = 128 };
        AddChild(layer);
        layer.AddChild(Toast = new AchievementToast());
    }

    public bool IsUnlocked(string id) => unlocked.ContainsKey(id);
    public DateTime? UnlockedAt(string id) => unlocked.TryGetValue(id, out DateTime t) ? t : null;
    public bool IsRevealed(string id) => revealed.Contains(id);

    public bool IsVisible(AchievementDef a) => !a.Hidden || IsUnlocked(a.Id) || IsRevealed(a.Id);

    public (int Unlocked, int Total) Count(IEnumerable<AchievementDef> list)
    {
        int u = 0, t = 0;
        foreach (AchievementDef a in list) { t++; if (IsUnlocked(a.Id)) u++; }
        return (u, t);
    }

    public (int Unlocked, int Total) Count(AchievementGroup g) => Count(g.Achievements);
    public (int Unlocked, int Total) CountAll() => Count(Catalog.All);

    readonly Dictionary<Window, AchievementToast> windowToasts = new();

    AchievementToast ToastFor(Node? source)
    {
        Window? window = source != null && source.IsInsideTree() ? source.GetWindow() : null;
        if (window == null || window == GetTree().Root) return Toast;
        if (windowToasts.TryGetValue(window, out AchievementToast? toast) && IsInstanceValid(toast)) return toast;
        var layer = new CanvasLayer { Layer = 128, ProcessMode = ProcessModeEnum.Always };
        window.AddChild(layer);
        layer.AddChild(toast = new AchievementToast());
        windowToasts[window] = toast;
        window.TreeExiting += () => windowToasts.Remove(window);
        return toast;
    }

    public bool Unlock(string id, bool showPopup = true, Node? source = null)
    {
        if (!Catalog.ById.TryGetValue(id, out AchievementDef? a))
        {
            GD.PushWarning("Unknown achievement: " + id);
            return false;
        }
        if (unlocked.ContainsKey(id)) return false;
        unlocked[id] = DateTime.UtcNow;
        if (showPopup) ToastFor(source).Push(a);
        EmitSignal(SignalName.Unlocked, id);
        CheckAutoUnlocks(a.Group, showPopup, source);
        Save();
        EmitSignal(SignalName.Changed);
        return true;
    }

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

    void CheckAutoUnlocks(AchievementGroup g, bool showPopup, Node? source)
    {
        foreach (AchievementDef a in g.Achievements)
        {
            if (unlocked.ContainsKey(a.Id)) continue;
            bool done = a.Rule?.Type switch
            {
                "all_in_group" => g.Achievements.All(o => o == a || unlocked.ContainsKey(o.Id)),
                "all_of" => a.Rule.Ids.Count > 0 && a.Rule.Ids.All(unlocked.ContainsKey),
                _ => false,
            };
            if (done) Unlock(a.Id, showPopup, source);
        }
    }

    public void RefreshIconSources() => icons.Reset();

    public Texture2D? Texture(IconLayer[]? icon) => icons.Get(icon);

    public bool IconLoaded(IconLayer[] icon) => icons.Loaded(icon);

    public Texture2D? GreyTexture(IconLayer[] icon) => icons.Get(icon, true);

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

    string Resolve(string path)
    {
        if (path.StartsWith("res://") || path.StartsWith("user://") || Path.IsPathRooted(path)) return path;
        string dir = CatalogPath.GetBaseDir();
        return dir.EndsWith("/") ? dir + path : dir + "/" + path;
    }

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
