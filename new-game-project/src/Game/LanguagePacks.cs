using System.Collections.Generic;
using System.IO;
using Godot;

namespace MajiRemake.Game;

/// <summary>
/// The game ships in Japanese. The English translation is two patch archives: Update2.pac
/// (translated interface pictures and tables) and Update3.pac (translated scripts, same code as
/// the Japanese ones, only the text differs). Copies live in res://lang/en so they ship with
/// the build; Japanese simply mounts the game without them.
/// </summary>
public static class LanguagePacks
{
    public const string English = "en";
    public const string Japanese = "ja";

    /// <summary>Archive names that make up the English translation.</summary>
    public static readonly string[] EnglishArchives = { "Update2", "Update3" };

    /// <summary>
    /// Editor only: copies the English patch archives from the game folder into res://lang/en
    /// when they are not there yet, so they are part of the project and ship with exports.
    /// Only copies when Update3 really holds the scripts (a1_0500_0.bin), i.e. is the patch.
    /// </summary>
    public static void StoreEnglish(string gameDirectory)
    {
        if (!OS.HasFeature("editor") || string.IsNullOrEmpty(gameDirectory))
        {
            return;
        }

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

            Directory.CreateDirectory(folder);
            foreach (string name in EnglishArchives)
            {
                string source = Path.Combine(gameDirectory, name + ".pac");
                string target = Path.Combine(folder, name + ".pac");
                if (File.Exists(source) &&
                    (!File.Exists(target) || new FileInfo(target).Length != new FileInfo(source).Length))
                {
                    File.Copy(source, target, true);
                    GD.Print($"[lang] stored {name}.pac in res://lang/en");
                }
            }
        }
        catch (System.Exception exception)
        {
            GD.PushWarning("[lang] could not store the English archives: " + exception.Message);
        }
    }

    /// <summary>Real file paths of the shipped archives for a language (empty for Japanese).</summary>
    public static List<string> Archives(string language)
    {
        var paths = new List<string>();
        if (language != English)
        {
            return paths;
        }

        foreach (string name in EnglishArchives)
        {
            string? path = RealPath($"res://lang/en/{name}.pac", $"user://lang/en/{name}.pac");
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
