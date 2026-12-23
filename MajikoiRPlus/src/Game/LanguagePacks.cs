using System.Linq;
using System.Collections.Generic;
using System.IO;
using Godot;
using Nexas.Pac;

namespace MajikoiRPlus.Game;

public static class LanguagePacks
{
    public const string English = "en";
    public const string Japanese = "ja";
    public const string Spanish = "es";

    private const string SpanishFolder = "original/es";

    private static readonly string[] SpanishArchives = { "Update", "Update2", "Update3", "Update4", "Update5" };

    private static readonly Dictionary<char, char> SpanishLetters = new()
    {
        ['ｧ'] = 'á', ['ｨ'] = 'í', ['ｩ'] = 'ú', ['ｪ'] = 'é', ['ｫ'] = 'ó', ['ｯ'] = 'ü',
        ['ｱ'] = 'Á', ['ｲ'] = 'Í', ['ｳ'] = 'Ú', ['ｴ'] = 'É', ['ｵ'] = 'Ó', ['ﾂ'] = 'Ü',
        ['ﾃ'] = 'ñ', ['ﾆ'] = 'Ñ', ['ｷ'] = '¡', ['ﾚ'] = '¿',
    };

    public static void SpanishText(List<string> strings)
    {
        for (int i = 0; i < strings.Count; i++)
        {
            string text = strings[i];
            if (text.Any(SpanishLetters.ContainsKey))
            {
                strings[i] = string.Concat(text.Select(c => SpanishLetters.TryGetValue(c, out char letter) ? letter : c));
            }
        }
    }

    public static bool IsSGame(string? gameDirectory) =>
        gameDirectory != null && Folder(gameDirectory) == "en" && !GameData.IsOriginalGame(gameDirectory);

    public static bool SpanishFor(string? gameDirectory) =>
        gameDirectory != null && GameData.DramaCdNumber(gameDirectory) == 0 &&
        (GameData.IsOriginalGame(gameDirectory) ? HasSpanish : SpanishResources(gameDirectory).Length > 0);

    private static string[] SpanishResources(string gameDirectory)
    {
        if (IsSGame(gameDirectory))
        {
            return Godot.FileAccess.FileExists("res://lang/es/Update4.pac") ? new[] { "en/Update2", "es/Update3", "es/Update4" } : System.Array.Empty<string>();
        }

        string folder = Folder(gameDirectory);
        if (!folder.EndsWith("/en"))
        {
            return System.Array.Empty<string>();
        }

        string spanish = folder[..^2] + "es";
        return EnglishArchivesFor(gameDirectory)
            .Select(name => $"{spanish}/{name}")
            .Where(resource => Godot.FileAccess.FileExists($"res://lang/{resource}.pac"))
            .ToArray();
    }

    public static bool HasSpanish => Godot.FileAccess.FileExists($"res://lang/{SpanishFolder}/Update4.pac");

    public static readonly string[] EnglishArchives = { "Update2", "Update3" };

    private static readonly string[] A4EnglishArchives = { "Update4" };

    private static readonly string[] PlusEnglishArchives = { "Update", "Update1" };

    private const string PlusProbe = "o1_0200_0.bin";

    private static readonly string[] A5EnglishArchives = { "Update", "Update5" };

    private static readonly string[] SparkEnglishArchives = { "Update" };

    private static readonly string[] DramaCdEnglishArchives = { "Update" };

    public static string[] EnglishArchivesFor(string? gameDirectory) =>
        GameData.DramaCdNumber(gameDirectory) > 0 ? DramaCdEnglishArchives
        : GameData.IsSparkGame(gameDirectory) ? SparkEnglishArchives
        : gameDirectory != null && GameData.IsPlusGame(gameDirectory) ? PlusEnglishArchives
        : gameDirectory != null && GameData.IsA5Game(gameDirectory) ? A5EnglishArchives
        : gameDirectory != null && GameData.IsA4Game(gameDirectory) ? A4EnglishArchives
        : EnglishArchives;

    private const string A1Probe = "a1_0612_0.bin";

    private const string A1PatchFolder = "a-1 eng patch";

    public static string Folder(string? gameDirectory) =>
        gameDirectory == null ? "en"
        : GameData.DramaCdNumber(gameDirectory) is > 0 and var cd ? $"dramacd{cd}/en"
        : GameData.IsSparkGame(gameDirectory) ? "spark/en"
        : GameData.IsPlusGame(gameDirectory) ? "plus/en"
        : GameData.IsA5Game(gameDirectory) ? "a5/en"
        : GameData.IsA4Game(gameDirectory) ? "a4/en"
        : GameData.IsA3Game(gameDirectory) ? "a3/en"
        : GameData.IsA2Game(gameDirectory) ? "a2/en"
        : GameData.IsA1Game(gameDirectory) ? "a1/en"
        : "en";

    private const string A2Probe = "d1_0612_0.bin";

    private const string A3Probe = "g1_0800_0.bin";

    private const string A4Probe = "j1_0600_0.bin";

    private const string A5Probe = "m1_1007_0.bin";

    public static void StoreEnglish(string gameDirectory)
    {
        if (!OS.HasFeature("editor") || string.IsNullOrEmpty(gameDirectory))
        {
            return;
        }

        if (GameData.IsA5Game(gameDirectory) || GameData.IsPlusGame(gameDirectory) || GameData.IsSparkGame(gameDirectory))
        {
            return;
        }

        if (GameData.IsA4Game(gameDirectory))
        {
            try
            {
                if (IsEnglishScripts(GamePath.Resolve(gameDirectory, "Update4.pac"), A4Probe))
                {
                    Copy(gameDirectory, ProjectSettings.GlobalizePath("res://lang/a4/en"), "res://lang/a4/en", A4EnglishArchives);
                }
            }
            catch (System.Exception exception)
            {
                GD.PushWarning("[lang] could not store the A-4 English archive: " + exception.Message);
            }

            return;
        }

        if (GameData.IsA2Game(gameDirectory) || GameData.IsA3Game(gameDirectory))
        {
            bool a3 = GameData.IsA3Game(gameDirectory);
            string sequelFolder = a3 ? "res://lang/a3/en" : "res://lang/a2/en";
            try
            {
                if (IsEnglishScripts(GamePath.Resolve(gameDirectory, "Update3.pac"), a3 ? A3Probe : A2Probe))
                {
                    Copy(gameDirectory, ProjectSettings.GlobalizePath(sequelFolder), sequelFolder);
                }
            }
            catch (System.Exception exception)
            {
                GD.PushWarning("[lang] could not store the A-2 English archives: " + exception.Message);
            }

            return;
        }

        if (GameData.IsA1Game(gameDirectory))
        {
            StoreA1English(gameDirectory);
            return;
        }

        string folder = ProjectSettings.GlobalizePath("res://lang/en");
        try
        {
            string scripts = GamePath.Resolve(gameDirectory, "Update3.pac");
            if (!File.Exists(scripts))
            {
                return;
            }

            using (Nexas.Pac.PacArchive archive = Nexas.Pac.PacArchive.Open(scripts))
            {
                if (!archive.TryGetEntry("a1_0500_0.bin", out _))
                {
                    return;
                }
            }

            Copy(gameDirectory, folder, "res://lang/en");
        }
        catch (System.Exception exception)
        {
            GD.PushWarning("[lang] could not store the English archives: " + exception.Message);
        }
    }

    private static void StoreA1English(string gameDirectory)
    {
        try
        {
            foreach (string source in new[] { GamePath.Resolve(gameDirectory, A1PatchFolder), gameDirectory })
            {
                if (IsEnglishScripts(GamePath.Resolve(source, "Update3.pac"), A1Probe))
                {
                    Copy(source, ProjectSettings.GlobalizePath("res://lang/a1/en"), "res://lang/a1/en");
                    return;
                }
            }
        }
        catch (System.Exception exception)
        {
            GD.PushWarning("[lang] could not store the A-1 English archives: " + exception.Message);
        }
    }

    private static void Copy(string sourceFolder, string folder, string shown, string[]? names = null)
    {
        Directory.CreateDirectory(folder);
        foreach (string name in names ?? EnglishArchives)
        {
            string source = GamePath.Resolve(sourceFolder, name + ".pac");
            string target = Path.Combine(folder, name + ".pac");
            if (File.Exists(source) &&
                (!File.Exists(target) || new FileInfo(target).Length != new FileInfo(source).Length))
            {
                File.Copy(source, target, true);
                GD.Print($"[lang] stored {name}.pac in {shown}");
            }
        }
    }

    private static readonly Dictionary<string, bool> _englishScripts = new();

    private static bool IsEnglishScripts(string path, string probe)
    {
        if (!File.Exists(path))
        {
            return false;
        }

        string key = path + "|" + new FileInfo(path).Length;
        if (_englishScripts.TryGetValue(key, out bool known))
        {
            return known;
        }

        bool english = false;
        try
        {
            using Nexas.Pac.PacArchive archive = Nexas.Pac.PacArchive.Open(path);
            if (archive.TryGetEntry(probe, out Nexas.Pac.PacEntry entry))
            {
                byte[] data = archive.Read(entry);
                byte[] word = System.Text.Encoding.ASCII.GetBytes(" the ");
                int count = 0;
                for (int at = 0; at + word.Length <= data.Length && count < 5; at++)
                {
                    int k = 0;
                    while (k < word.Length && data[at + k] == word[k])
                    {
                        k++;
                    }

                    if (k == word.Length)
                    {
                        count++;
                    }
                }

                english = count >= 5;
            }
        }
        catch (System.Exception)
        {
            english = false;
        }

        _englishScripts[key] = english;
        return english;
    }

    public static ICollection<string>? Skipped(string language, string gameDirectory)
    {
        if (GameData.DramaCdNumber(gameDirectory) > 0 || GameData.IsOriginalGame(gameDirectory))
        {
            return null;
        }

        if (language == Spanish && SpanishFor(gameDirectory))
        {
            return EnglishArchivesFor(gameDirectory);
        }

        if (GameData.IsSparkGame(gameDirectory))
        {
            return language == English ? SparkEnglishArchives : null;
        }

        if (GameData.IsPlusGame(gameDirectory))
        {
            return language == English || IsEnglishScripts(GamePath.Resolve(gameDirectory, "Update1.pac"), PlusProbe)
                ? PlusEnglishArchives
                : null;
        }

        if (GameData.IsA5Game(gameDirectory))
        {
            return language == English || IsEnglishScripts(GamePath.Resolve(gameDirectory, "Update5.pac"), A5Probe)
                ? A5EnglishArchives
                : null;
        }

        if (GameData.IsA4Game(gameDirectory))
        {
            return language == English || IsEnglishScripts(GamePath.Resolve(gameDirectory, "Update4.pac"), A4Probe)
                ? A4EnglishArchives
                : null;
        }

        bool a2 = GameData.IsA2Game(gameDirectory);
        bool a3 = GameData.IsA3Game(gameDirectory);
        if (!a2 && !a3 && !GameData.IsA1Game(gameDirectory) || language == English)
        {
            return EnglishArchives;
        }

        string probe = a3 ? A3Probe : a2 ? A2Probe : A1Probe;
        return IsEnglishScripts(GamePath.Resolve(gameDirectory, "Update3.pac"), probe) ? EnglishArchives : null;
    }

    public static List<string> Archives(string language, string? gameDirectory = null)
    {
        string folder = Folder(gameDirectory);
        var paths = new List<string>();
        if (language == Spanish && gameDirectory != null && GameData.IsOriginalGame(gameDirectory) && GameData.DramaCdNumber(gameDirectory) == 0)
        {
            foreach (string name in SpanishArchives)
            {
                if (RealPath($"res://lang/{SpanishFolder}/{name}.pac", $"user://lang/{SpanishFolder}/{name}.pac") is string spanish)
                {
                    paths.Add(spanish);
                }
            }

            return paths;
        }

        if (language == Spanish && gameDirectory != null && !GameData.IsOriginalGame(gameDirectory))
        {
            foreach (string resource in SpanishResources(gameDirectory))
            {
                if (RealPath($"res://lang/{resource}.pac", $"user://lang/{resource}.pac") is string spanish)
                {
                    paths.Add(spanish);
                }
            }

            return paths;
        }

        if (language != English)
        {
            return paths;
        }

        foreach (string name in EnglishArchivesFor(gameDirectory))
        {
            string? path = RealPath($"res://lang/{folder}/{name}.pac", $"user://lang/{folder}/{name}.pac");
            if (path != null)
            {
                paths.Add(path);
            }
        }

        return paths;
    }

    internal static string? RealPath(string resource, string copy)
    {
        string direct = ProjectSettings.GlobalizePath(resource);
        if (File.Exists(direct))
        {
            return direct;
        }

        if (!Godot.FileAccess.FileExists(resource))
        {
            return null;
        }

        string target = ProjectSettings.GlobalizePath(copy);
        using Godot.FileAccess source = Godot.FileAccess.Open(resource, Godot.FileAccess.ModeFlags.Read);
        if (source == null)
        {
            return null;
        }

        ulong length = source.GetLength();
        if (File.Exists(target) && (ulong)new FileInfo(target).Length == length)
        {
            return target;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        string temporary = target + ".part";
        using (FileStream output = File.Create(temporary))
        {
            while (source.GetPosition() < length)
            {
                byte[] chunk = source.GetBuffer((long)System.Math.Min(1UL << 20, length - source.GetPosition()));
                if (chunk.Length == 0)
                {
                    break;
                }

                output.Write(chunk, 0, chunk.Length);
            }
        }

        File.Move(temporary, target, true);
        return target;
    }
}
