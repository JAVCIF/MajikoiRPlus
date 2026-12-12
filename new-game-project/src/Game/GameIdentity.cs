using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using Godot;
using Nexas.Pac;

namespace MajiRemake.Game;

/// <summary>The games the port knows.</summary>
public enum GameId
{
    Unknown,
    Original,
    S,
    A1,
    A2,
    A3,
    A4,
    A5,
    Plus,
}

/// <summary>
/// Tells which game a folder holds, and remembers the folder chosen for each game (the
/// launcher's cog). A folder is recognised by the SHA-256 of its program (the original's
/// Majikoi.exe, S's MajikoiS.exe, A-1 to A-5's main.bin), so Majikoi S can never be taken for
/// A-1 or the other way round. A version not in the table (another edition or patch) is told
/// apart by the game's own files instead, as the folder search does.
/// </summary>
public static class GameIdentity
{
    private const string ChosenFile = "user://maji_launcher.cfg";
    private const string ChosenSection = "paths";

    private static readonly (GameId Game, string File, long Size, string Sha256)[] Known =
    {
        (GameId.Original, "Majikoi.exe", 1566208, "5cbc0f205cb66ae09df2d2249e1e22b8d497c44026f91fa662d262cdbed4f35d"),
        (GameId.S, "MajikoiS.exe", 5794816, "71ef40540d3a7dc6dbc94cdda9b85f32922fd1d2676fb3af2d86734249e87593"),
        (GameId.S, "MajikoiS.exe", 5798400, "15283c87914a8cff1413584e6c28939aaf86ddc323b6cf6c85933e1075bf0223"),
        (GameId.S, "MajikoiS.exe", 5262336, "603a72e1aad833b92a6ef7edac65849c3d899b4b7eaac399abf2f6d2cbb4b1e7"),
        (GameId.S, "まじこいＳ.exe", 5262336, "603a72e1aad833b92a6ef7edac65849c3d899b4b7eaac399abf2f6d2cbb4b1e7"),
        (GameId.A1, "main.bin", 2630144, "8557c1f3b8609d08e1f474b36a6b778ad58ca37c696011d810177d3bd7b0e15a"),
        (GameId.A1, "majikoiA1.exe", 2630144, "b8c60f4835e6bca568bc5c3fea09dab17ca3ddbf7541173caf3349195a2af5b8"),
        (GameId.A2, "main.bin", 2645504, "fc77f650ca19c3519ea279691a5e82b5b05dec77be20a2b8d84c46633c1d8dae"),
        (GameId.A3, "main.bin", 2841600, "124cb7ce44c041b97f6f6bcdc968449900de364b78fe2b562d03fa4976fb2c5e"),
        (GameId.A4, "main.bin", 2854400, "5f48909e2e6d713d938ef7d28fb6a6073275b183fd00fc42a1637c3332e0de4b"),
        (GameId.A5, "main.bin", 2861056, "35a30a98e8a35957b865c688dc30b4b657e84b9bacd2ba97fbbd33e75032bcb1"),
        (GameId.Plus, "まじこいＡ－Ｐ.exe", 4959232, "963f94db44b7fdb4ac661e86c455cd03b8b4206e87c8e04be6568a425e10298c"),
    };

    /// <summary>
    /// What <see cref="Identify"/> found: the game, the folder it is in, whether a known hash
    /// proved it, and (when set) why the folder cannot be used even so.
    /// </summary>
    public readonly record struct Result(GameId Game, string Directory, bool ByHash, string? Problem = null);

    public static string Name(GameId game) => game switch
    {
        GameId.Original => "Majikoi!",
        GameId.S => "Majikoi! S",
        GameId.A1 => "Majikoi! A-1",
        GameId.A2 => "Majikoi! A-2",
        GameId.A3 => "Majikoi! A-3",
        GameId.A4 => "Majikoi! A-4",
        GameId.A5 => "Majikoi! A-5",
        GameId.Plus => "Majikoi! Plus",
        _ => "an unknown game",
    };

    /// <summary>
    /// The game in a folder, or in one of the folders directly inside it (a game is often one
    /// folder down, e.g. A-5's "[ENG] Majikoi A-5").
    /// </summary>
    public static Result Identify(string directory)
    {
        Result here = IdentifyHere(directory);
        if (here.Game != GameId.Unknown)
        {
            return here;
        }

        try
        {
            foreach (string inner in Directory.GetDirectories(directory))
            {
                Result found = IdentifyHere(inner);
                if (found.Game != GameId.Unknown)
                {
                    return found;
                }
            }
        }
        catch (Exception)
        {
            // Unreadable folder: nothing found.
        }

        return new Result(GameId.Unknown, directory, false);
    }

    private static Result IdentifyHere(string directory)
    {
        if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory))
        {
            return new Result(GameId.Unknown, directory, false);
        }

        foreach (var known in Known)
        {
            string path = Path.Combine(directory, known.File);
            if (File.Exists(path) && new FileInfo(path).Length == known.Size && Sha256(path) == known.Sha256)
            {
                return Checked(new Result(known.Game, directory, true));
            }
        }

        // Not a version in the table: the games' own files tell them apart.
        GameId game = GameData.IsPlusGame(directory) ? GameId.Plus
            : GameData.IsOriginalGame(directory) ? GameId.Original
            : GameData.IsA5Game(directory) ? GameId.A5
            : GameData.IsA4Game(directory) ? GameId.A4
            : GameData.IsA3Game(directory) ? GameId.A3
            : GameData.IsA2Game(directory) ? GameId.A2
            : GameData.IsA1Game(directory) ? GameId.A1
            : PacFileSystem.HasArchives(directory) && File.Exists(Path.Combine(directory, "Script.pac")) ? GameId.S
            : GameId.Unknown;
        return Checked(new Result(game, directory, false));
    }

    /// <summary>
    /// Majikoi S's program next to another game's data: its Script.pac must hold S's own
    /// scripts (a1_0500_0.bin). A folder with the original Majikoi's Script.pac and Config.pac
    /// copied in runs with the wrong tables (no character pictures).
    /// </summary>
    private static Result Checked(Result found)
    {
        if (found.Game != GameId.S || ArchiveHas(found.Directory, "Script.pac", "a1_0500_0.bin"))
        {
            return found;
        }

        return found with { Problem = "script" };
    }

    private static bool ArchiveHas(string directory, string archiveFile, string entryName)
    {
        try
        {
            string path = Path.Combine(directory, archiveFile);
            if (!File.Exists(path))
            {
                return false;
            }

            using PacArchive archive = PacArchive.Open(path);
            return archive.TryGetEntry(entryName, out _);
        }
        catch (Exception)
        {
            return false;
        }
    }

    private static readonly Dictionary<string, string> _hashes = new();

    private static string Sha256(string path)
    {
        var info = new FileInfo(path);
        string key = path + "|" + info.Length + "|" + info.LastWriteTimeUtc.Ticks;
        lock (_hashes)
        {
            if (_hashes.TryGetValue(key, out string? known))
            {
                return known;
            }
        }

        string hash;
        try
        {
            using FileStream stream = File.OpenRead(path);
            hash = Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
        }
        catch (Exception)
        {
            hash = "";
        }

        lock (_hashes)
        {
            _hashes[key] = hash;
        }

        return hash;
    }

    // --- Folders chosen in the launcher ---------------------------------------------------------

    /// <summary>The folder chosen for a game (launcher cog), when it still exists.</summary>
    public static string? ChosenDirectory(GameId game)
    {
        var config = new ConfigFile();
        if (config.Load(ChosenFile) != Error.Ok)
        {
            return null;
        }

        string path = config.GetValue(ChosenSection, Key(game), "").AsString();
        return path.Length > 0 && Directory.Exists(path) ? path : null;
    }

    public static void SetChosenDirectory(GameId game, string directory)
    {
        var config = new ConfigFile();
        config.Load(ChosenFile); // missing is fine: starts empty
        config.SetValue(ChosenSection, Key(game), directory);
        config.Save(ChosenFile);
    }

    /// <summary>Clears a chosen folder: the game is looked for in the usual places again.</summary>
    public static void ClearChosenDirectory(GameId game)
    {
        var config = new ConfigFile();
        if (config.Load(ChosenFile) == Error.Ok && config.HasSectionKey(ChosenSection, Key(game)))
        {
            config.EraseSectionKey(ChosenSection, Key(game));
            config.Save(ChosenFile);
        }
    }

    private static string Key(GameId game) => game.ToString().ToLowerInvariant();

    // --- The launcher's language switch ---------------------------------------------------------

    /// <summary>The launcher's sound effects (hover tick, start click), on unless turned off.</summary>
    public static bool LauncherSoundEffects
    {
        get
        {
            var config = new ConfigFile();
            return config.Load(ChosenFile) != Error.Ok || config.GetValue("launcher", "sound_effects", true).AsBool();
        }
        set
        {
            var config = new ConfigFile();
            config.Load(ChosenFile);
            config.SetValue("launcher", "sound_effects", value);
            config.Save(ChosenFile);
        }
    }

    /// <summary>
    /// The language games start in ("en" or "ja"), set by the launcher's switch and by a
    /// game's own language setting. English until set.
    /// </summary>
    public static string PreferredLanguage
    {
        get
        {
            var config = new ConfigFile();
            string value = config.Load(ChosenFile) == Error.Ok ? config.GetValue("launcher", "language", "").AsString() : "";
            return value == LanguagePacks.Japanese ? LanguagePacks.Japanese : LanguagePacks.English;
        }
        set
        {
            var config = new ConfigFile();
            config.Load(ChosenFile);
            config.SetValue("launcher", "language", value);
            config.Save(ChosenFile);
        }
    }
}
