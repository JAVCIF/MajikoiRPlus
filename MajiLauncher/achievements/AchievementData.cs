using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MajiRemake.Achievements;

/// <summary>A piece of text in English and Japanese.</summary>
public sealed class LocalText
{
    [JsonPropertyName("en")] public string En { get; set; } = "";
    [JsonPropertyName("ja")] public string Ja { get; set; } = "";

    public string Get(AchievementLanguage lang) => lang == AchievementLanguage.Japanese
        ? (Ja != "" ? Ja : En)
        : (En != "" ? En : Ja);

    /// <summary>The same text in the other language, shown smaller underneath. "" when there is none.</summary>
    public string Secondary(AchievementLanguage lang)
    {
        string other = lang == AchievementLanguage.Japanese ? En : Ja;
        return other != "" && other != Get(lang) ? other : "";
    }
}

/// <summary>Main language. The other language is shown smaller underneath.</summary>
public enum AchievementLanguage { English, Japanese }

public enum AchievementGrade { Bronze, Silver, Gold, Platinum }

public sealed class AchievementRule
{
    /// <summary>"all_in_group": unlocks by itself once every other achievement in its group is unlocked.</summary>
    [JsonPropertyName("type")] public string Type { get; set; } = "";
}

public sealed class AchievementDef
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("icon")] public string Icon { get; set; } = "";
    [JsonPropertyName("grade")] public string GradeName { get; set; } = "bronze";
    [JsonPropertyName("hidden")] public bool Hidden { get; set; }
    [JsonPropertyName("name")] public LocalText Name { get; set; } = new();
    /// <summary>The unlock condition.</summary>
    [JsonPropertyName("description")] public LocalText Description { get; set; } = new();
    [JsonPropertyName("rule")] public AchievementRule? Rule { get; set; }

    [JsonIgnore] public AchievementGroup Group { get; internal set; } = null!;

    [JsonIgnore]
    public AchievementGrade Grade => GradeName switch
    {
        "platinum" => AchievementGrade.Platinum,
        "gold" => AchievementGrade.Gold,
        "silver" => AchievementGrade.Silver,
        _ => AchievementGrade.Bronze,
    };
}

/// <summary>One game, the drama CDs, or one minigame.</summary>
public sealed class AchievementGroup
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("category")] public string Category { get; set; } = "main";
    [JsonPropertyName("title")] public LocalText Title { get; set; } = new();
    /// <summary>Shorter title for the list on the left. Optional.</summary>
    [JsonPropertyName("short")] public LocalText? Short { get; set; }
    /// <summary>Japanese full title, shown under the name like the launcher cards.</summary>
    [JsonPropertyName("subtitle")] public string Subtitle { get; set; } = "";
    /// <summary>Dark and light colour, the same pair the launcher uses for this game's card.</summary>
    [JsonPropertyName("colors")] public string[]? Colors { get; set; }

    [JsonIgnore] public Godot.Color Deep => Colors is { Length: > 0 } ? new Godot.Color(Colors[0]) : new Godot.Color("#0c1a40");
    [JsonIgnore] public Godot.Color Light => Colors is { Length: > 1 } ? new Godot.Color(Colors[1]) : new Godot.Color("#3563c4");
    [JsonPropertyName("cover")] public string? Cover { get; set; }
    [JsonPropertyName("achievements")] public List<AchievementDef> Achievements { get; set; } = new();
}

public sealed class AchievementCategory
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("title")] public LocalText Title { get; set; } = new();
}

public sealed class AchievementCatalog
{
    [JsonPropertyName("version")] public int Version { get; set; }
    [JsonPropertyName("categories")] public List<AchievementCategory> Categories { get; set; } = new();
    [JsonPropertyName("groups")] public List<AchievementGroup> Groups { get; set; } = new();

    [JsonIgnore] public Dictionary<string, AchievementDef> ById { get; } = new();

    public IEnumerable<AchievementDef> All => Groups.SelectMany(g => g.Achievements);

    public IEnumerable<AchievementGroup> GroupsIn(string category) => Groups.Where(g => g.Category == category);

    public static AchievementCatalog Parse(string json)
    {
        var catalog = JsonSerializer.Deserialize<AchievementCatalog>(json) ?? new AchievementCatalog();
        foreach (AchievementGroup g in catalog.Groups)
            foreach (AchievementDef a in g.Achievements)
            {
                a.Group = g;
                catalog.ById[a.Id] = a;
            }
        return catalog;
    }
}
