using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using Godot;
using Nexas.Pac;

namespace MajikoiRPlus.Game;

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
    DramaCd1,
    DramaCd2,
    DramaCd3,
    DramaCd4,
    DramaCd5,
    MajikoiR,
}

public static class GameIdentity
{
    private const string ChosenFile = "user://majikoi_rplus.cfg";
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
        GameId.MajikoiR => "Majikoi! R",
        >= GameId.DramaCd1 and <= GameId.DramaCd5 => $"Majikoi! Drama CD Vol.{game - GameId.DramaCd1 + 1}",
        _ => "an unknown game",
    };

    public static Result Identify(string directory)
    {
        try
        {
            return IdentifyHere(directory);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            return new Result(GameId.Unknown, directory, false);
        }
    }

    // Fork: con la Special Edition una carpeta vale para A-1..A-5; se comprueba el juego esperado.
    public static Result Identify(string directory, GameId expected)
    {
        if (expected is >= GameId.A1 and <= GameId.A5 && GameData.IsSpecialEdition(directory))
        {
            int n = expected - GameId.A1 + 1;
            foreach (int have in GameData.SeGames(directory))
            {
                if (have == n)
                {
                    return new Result(expected, directory, false);
                }
            }
        }

        return Identify(directory);
    }

    public static IEnumerable<Result> IdentifyAll(string directory, CancellationToken cancel = default)
    {
        if (File.Exists(directory))
        {
            if (MajikoiR.Open(directory) != null) yield return new Result(GameId.MajikoiR, directory, false);
            yield break;
        }
        var pending = new Queue<DirectoryInfo>();
        pending.Enqueue(new DirectoryInfo(directory));
        while (pending.TryDequeue(out var folder))
        {
            cancel.ThrowIfCancellationRequested();
            bool candidate = false;
            var discs = new List<string>();
            try
            {
                foreach (var item in folder.EnumerateFileSystemInfos())
                {
                    cancel.ThrowIfCancellationRequested();
                    if (item is DirectoryInfo child)
                    {
                        if (child.LinkTarget == null) pending.Enqueue(child);
                    }
                    else if (item.Extension.Equals(".iso", StringComparison.OrdinalIgnoreCase))
                        discs.Add(item.FullName);
                    else if (item.Name.Equals("LIST15.BIN", StringComparison.OrdinalIgnoreCase))
                        discs.Add(folder.FullName);
                    else if (!candidate)
                    {
                        candidate = item.Extension.Equals(".pac", StringComparison.OrdinalIgnoreCase)
                            || item.Extension.Equals(".exe", StringComparison.OrdinalIgnoreCase)
                            || item.Name.Equals("main.bin", StringComparison.OrdinalIgnoreCase);
                    }
                }
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                continue;
            }

            foreach (string source in discs)
            {
                cancel.ThrowIfCancellationRequested();
                if (MajikoiR.Open(source) != null) yield return new Result(GameId.MajikoiR, source, false);
            }
            if (!candidate) continue;
            if (GameData.IsSpecialEdition(folder.FullName))
            {
                foreach (int n in GameData.SeGames(folder.FullName))
                {
                    yield return new Result(GameId.A1 + n - 1, folder.FullName, false);
                }

                continue;
            }

            Result found = Identify(folder.FullName);
            if (found.Game != GameId.Unknown) yield return found;
        }
    }

    private static Result IdentifyHere(string directory)
    {
        if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory))
        {
            return new Result(GameId.Unknown, directory, false);
        }

        foreach (var known in Known)
        {
            string path = GamePath.Resolve(directory, known.File);
            if (File.Exists(path) && new FileInfo(path).Length == known.Size && Sha256(path) == known.Sha256)
            {
                return Checked(new Result(known.Game, directory, true));
            }
        }

        if (GameData.IsSpecialEdition(directory))
        {
            int first = GameData.SeGame > 0 ? GameData.SeGame : 0;
            foreach (int n in GameData.SeGames(directory))
            {
                first = first > 0 ? first : n;
            }

            return new Result(first > 0 ? GameId.A1 + first - 1 : GameId.Unknown, directory, false);
        }

        int dramaCd = GameData.DramaCdNumber(directory);
        GameId game = dramaCd > 0 ? GameId.DramaCd1 + dramaCd - 1
            : GameData.IsPlusGame(directory) ? GameId.Plus
            : GameData.IsOriginalGame(directory) ? GameId.Original
            : GameData.IsA5Game(directory) ? GameId.A5
            : GameData.IsA4Game(directory) ? GameId.A4
            : GameData.IsA3Game(directory) ? GameId.A3
            : GameData.IsA2Game(directory) ? GameId.A2
            : GameData.IsA1Game(directory) ? GameId.A1
            : PacFileSystem.HasArchives(directory) && GamePath.Exists(directory, "Script.pac") ? GameId.S
            : GameId.Unknown;
        return Checked(new Result(game, directory, false));
    }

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
            string path = GamePath.Resolve(directory, archiveFile);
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

    public static string? ChosenDirectory(GameId game)
    {
        var config = new ConfigFile();
        if (config.Load(ChosenFile) != Error.Ok)
        {
            return null;
        }

        string path = config.GetValue(ChosenSection, Key(game), "").AsString();
        return Directory.Exists(path) || game == GameId.MajikoiR && File.Exists(path) ? path : null;
    }

    public static void SetChosenDirectory(GameId game, string directory)
    {
        var config = new ConfigFile();
        config.Load(ChosenFile);
        config.SetValue(ChosenSection, Key(game), directory);
        config.Save(ChosenFile);
    }

    private const string SavesSection = "saves";

    public static string? OriginalSaveDirectory(GameId game)
    {
        var config = new ConfigFile();
        if (config.Load(ChosenFile) != Error.Ok)
        {
            return null;
        }

        string path = config.GetValue(SavesSection, Key(game), "").AsString();
        return path.Length > 0 && Directory.Exists(path) ? path : null;
    }

    public static void SetOriginalSaveDirectory(GameId game, string directory)
    {
        var config = new ConfigFile();
        config.Load(ChosenFile);
        config.SetValue(SavesSection, Key(game), directory);
        config.Save(ChosenFile);
    }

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

    public static bool MobileSidebarPinned
    {
        get
        {
            var config = new ConfigFile();
            return config.Load(ChosenFile) != Error.Ok || config.GetValue("launcher", "sidebar_pinned", true).AsBool();
        }
        set
        {
            var config = new ConfigFile();
            config.Load(ChosenFile);
            config.SetValue("launcher", "sidebar_pinned", value);
            config.Save(ChosenFile);
        }
    }

    public static bool TouchEffect
    {
        get
        {
            var config = new ConfigFile();
            return config.Load(ChosenFile) != Error.Ok || config.GetValue("launcher", "touch_effect", true).AsBool();
        }
        set
        {
            var config = new ConfigFile();
            config.Load(ChosenFile);
            config.SetValue("launcher", "touch_effect", value);
            config.Save(ChosenFile);
        }
    }

    public static bool Upscaling
    {
        get
        {
            var config = new ConfigFile();
            return config.Load(ChosenFile) != Error.Ok || config.GetValue("launcher", "upscaling", true).AsBool();
        }
        set
        {
            var config = new ConfigFile();
            config.Load(ChosenFile);
            config.SetValue("launcher", "upscaling", value);
            config.Save(ChosenFile);
        }
    }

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
