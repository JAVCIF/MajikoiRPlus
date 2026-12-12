using System.Collections.Generic;
using System.IO;
using Godot;

namespace MajiRemake.Game;

/// <summary>
/// Majikoi S and Majikoi A-1 ship in Japanese. Each English translation is two patch archives:
/// Update2.pac (translated interface pictures and tables) and Update3.pac (translated scripts,
/// same code as the Japanese ones, only the text differs). Copies live in the project so they
/// ship with the build: Majikoi S in res://lang/en, A-1 in res://lang/a1/en, A-2 in res://lang/a2/en, A-3 in res://lang/a3/en. A-4's
/// translation is one archive, Update4.pac (pictures, tables and scripts), in res://lang/a4/en. A-5's is
/// MajiTL's patch for all five games cut down to A-5: Update.pac (its pictures) and Update5.pac
/// (scripts and tables), in res://lang/a5/en. Japanese mounts
/// the game without them. (The original Majikoi is English only and has no packs.)
/// </summary>
public static class LanguagePacks
{
    public const string English = "en";
    public const string Japanese = "ja";

    /// <summary>Archive names that make up an English translation.</summary>
    public static readonly string[] EnglishArchives = { "Update2", "Update3" };

    /// <summary>A-4's English translation: Update4.pac alone.</summary>
    private static readonly string[] A4EnglishArchives = { "Update4" };

    /// <summary>The Plus disc's English translation (Daybreak Translations): Update.pac and Update1.pac.</summary>
    private static readonly string[] PlusEnglishArchives = { "Update", "Update1" };

    /// <summary>A script Daybreak's Plus patch translates.</summary>
    private const string PlusProbe = "o1_0200_0.bin";

    /// <summary>A-5's English translation: Update.pac and Update5.pac.</summary>
    private static readonly string[] A5EnglishArchives = { "Update", "Update5" };

    /// <summary>The archives that make up a game's English translation.</summary>
    public static string[] EnglishArchivesFor(string? gameDirectory) =>
        gameDirectory != null && GameData.IsPlusGame(gameDirectory) ? PlusEnglishArchives
        : gameDirectory != null && GameData.IsA5Game(gameDirectory) ? A5EnglishArchives
        : gameDirectory != null && GameData.IsA4Game(gameDirectory) ? A4EnglishArchives
        : EnglishArchives;

    /// <summary>A script the A-1 patch translates, used to tell the patch from Japanese files.</summary>
    private const string A1Probe = "a1_0612_0.bin";

    /// <summary>The A-1 patch as it comes, in its own folder inside the game folder.</summary>
    private const string A1PatchFolder = "a-1 eng patch";

    /// <summary>Project folder (under res://lang) holding a game's English archives.</summary>
    public static string Folder(string? gameDirectory) =>
        gameDirectory == null ? "en"
        : GameData.IsPlusGame(gameDirectory) ? "plus/en"
        : GameData.IsA5Game(gameDirectory) ? "a5/en"
        : GameData.IsA4Game(gameDirectory) ? "a4/en"
        : GameData.IsA3Game(gameDirectory) ? "a3/en"
        : GameData.IsA2Game(gameDirectory) ? "a2/en"
        : GameData.IsA1Game(gameDirectory) ? "a1/en"
        : "en";

    /// <summary>A script the A-2 patch translates.</summary>
    private const string A2Probe = "d1_0612_0.bin";

    /// <summary>A script the A-3 patch translates.</summary>
    private const string A3Probe = "g1_0800_0.bin";

    /// <summary>A script the A-4 patch translates.</summary>
    private const string A4Probe = "j1_0600_0.bin";

    /// <summary>A script every A-5 English patch translates (MajiTL's and the older m1-only one).</summary>
    private const string A5Probe = "m1_1007_0.bin";

    /// <summary>
    /// Editor only: copies the English patch archives from the game folder into the project
    /// (res://lang/en for Majikoi S, res://lang/a1/en for A-1) when they are not there yet, so
    /// they are part of the project and ship with exports.
    /// </summary>
    public static void StoreEnglish(string gameDirectory)
    {
        if (!OS.HasFeature("editor") || string.IsNullOrEmpty(gameDirectory))
        {
            return;
        }

        if (GameData.IsA5Game(gameDirectory) || GameData.IsPlusGame(gameDirectory))
        {
            // A-5: the project's copy was cut from MajiTL's all-games patch. Plus: Daybreak's
            // patch, copied in from its own folder. The game folders hold no copy to take.
            return;
        }

        if (GameData.IsA4Game(gameDirectory))
        {
            // A-4: the patch is the game folder's Update4.pac.
            try
            {
                if (IsEnglishScripts(Path.Combine(gameDirectory, "Update4.pac"), A4Probe))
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
            // A-2 / A-3: the patch is copied over the game's own Update2 / Update3.
            bool a3 = GameData.IsA3Game(gameDirectory);
            string sequelFolder = a3 ? "res://lang/a3/en" : "res://lang/a2/en";
            try
            {
                if (IsEnglishScripts(Path.Combine(gameDirectory, "Update3.pac"), a3 ? A3Probe : A2Probe))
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

        // Majikoi S: only copies when Update3 really holds the scripts (a1_0500_0.bin), i.e. is the patch.
        string folder = ProjectSettings.GlobalizePath("res://lang/en");
        try
        {
            string scripts = Path.Combine(gameDirectory, "Update3.pac");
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

    /// <summary>
    /// A-1: the patch comes in "a-1 eng patch" and is usually also copied over the game's own
    /// Update2/Update3. Takes whichever holds English scripts, the patch folder first.
    /// </summary>
    private static void StoreA1English(string gameDirectory)
    {
        try
        {
            foreach (string source in new[] { Path.Combine(gameDirectory, A1PatchFolder), gameDirectory })
            {
                if (IsEnglishScripts(Path.Combine(source, "Update3.pac"), A1Probe))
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
            string source = Path.Combine(sourceFolder, name + ".pac");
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

    /// <summary>
    /// True when the archive's copy of <paramref name="probe"/> is English text: the Japanese
    /// script has no " the " at all, the translated one has dozens.
    /// </summary>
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

    /// <summary>
    /// Game-folder archives left out of the mount. Majikoi S: its Update2/Update3 always (English
    /// comes from the project, Japanese goes without). A-1: in English its Update2/Update3 give
    /// way to the project's copies; in Japanese they are left out only when they are the English
    /// patch copied over the game (otherwise they are A-1's own Japanese updates and stay).
    /// </summary>
    public static ICollection<string>? Skipped(string language, string gameDirectory)
    {
        if (GameData.IsPlusGame(gameDirectory))
        {
            // Plus: the disc has no updates of its own; an Update / Update1 in its folder is
            // Daybreak's patch copied over it, which the project's copy replaces (English) or
            // which is left out (Japanese).
            return language == English || IsEnglishScripts(Path.Combine(gameDirectory, "Update1.pac"), PlusProbe)
                ? PlusEnglishArchives
                : null;
        }

        if (GameData.IsA5Game(gameDirectory))
        {
            // A-5: a game folder's Update5.pac is an English patch when it has English scripts
            // (often an older one); in English the project's pair replaces it, in Japanese it
            // is left out then too.
            return language == English || IsEnglishScripts(Path.Combine(gameDirectory, "Update5.pac"), A5Probe)
                ? A5EnglishArchives
                : null;
        }

        if (GameData.IsA4Game(gameDirectory))
        {
            // A-4: in English the project's Update4 replaces the folder's; in Japanese the
            // folder's is left out when it is the English patch.
            return language == English || IsEnglishScripts(Path.Combine(gameDirectory, "Update4.pac"), A4Probe)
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
        return IsEnglishScripts(Path.Combine(gameDirectory, "Update3.pac"), probe) ? EnglishArchives : null;
    }

    /// <summary>Real file paths of a game's shipped archives for a language (empty for Japanese).</summary>
    public static List<string> Archives(string language, string? gameDirectory = null)
    {
        string folder = Folder(gameDirectory);
        var paths = new List<string>();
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

    /// <summary>
    /// The archive reader needs a real file. In the editor res:// is a folder on disk; in an
    /// exported build the file sits inside the package, so it is copied out once to user://.
    /// </summary>
    private static string? RealPath(string resource, string copy)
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
