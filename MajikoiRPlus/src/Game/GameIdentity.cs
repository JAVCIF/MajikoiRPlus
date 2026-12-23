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
    Ryouken,
    Spark,
    Shakadou,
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
        (GameId.A1, "まじこいＡ－１.exe", 3023360, "7cf6962ba85e916e94908b8b27c508e6f6379ed0778208a88ab1cf7a36b512c5"),
        (GameId.A1, "main.bin", 2630144, "8557c1f3b8609d08e1f474b36a6b778ad58ca37c696011d810177d3bd7b0e15a"),
        (GameId.A1, "majikoiA1.exe", 2630144, "b8c60f4835e6bca568bc5c3fea09dab17ca3ddbf7541173caf3349195a2af5b8"),
        (GameId.A2, "まじこいＡ－２.exe", 3038720, "d4a167554e9e231594b258afca6fb38fe67ae0aa225e28fd1e8db92b828a22d9"),
        (GameId.A2, "main.bin", 2645504, "fc77f650ca19c3519ea279691a5e82b5b05dec77be20a2b8d84c46633c1d8dae"),
        (GameId.A3, "main.exe", 2841600, "bc8781f7b97fb84d65712a7308f113c162191a5457e2cfbf6fd91353563577b2"),
        (GameId.A3, "A-3.exe", 3234816, "36d1c1be03abd06b91292fecbc9f0476182656c66c100c65d4df48a1fde485c8"),
        (GameId.A3, "main.bin", 2841600, "124cb7ce44c041b97f6f6bcdc968449900de364b78fe2b562d03fa4976fb2c5e"),
        (GameId.A4, "main.bin", 2854400, "5f48909e2e6d713d938ef7d28fb6a6073275b183fd00fc42a1637c3332e0de4b"),
        (GameId.A5, "main.bin", 2861056, "35a30a98e8a35957b865c688dc30b4b657e84b9bacd2ba97fbbd33e75032bcb1"),
        (GameId.Plus, "majikoiAplus.exe", 4959232, "c2a5e6262f65cb191427ef9de1a19310a4051ae1a4ddd9aa83b3b4fbdd6965fc"),
        (GameId.Plus, "まじこいＡ－Ｐ.exe", 4959232, "963f94db44b7fdb4ac661e86c455cd03b8b4206e87c8e04be6568a425e10298c"),
        (GameId.DramaCd1, "まじこいドラマＣＤ Vol.1.exe", 1844224, "6708cb7d77953cd8e6269229c86ca600b5e0247e89b370075f2f970fa9b8cda0"),
        (GameId.DramaCd2, "まじこいドラマＣＤ Vol.2.exe", 1844224, "ad7a1204451b9e8159dbc754e1f56023d302fcd7939017219196fc6b68ff5e8e"),
        (GameId.DramaCd3, "まじこいドラマＣＤ Vol.3.exe", 1844224, "38af4b42a07bdf6f466919ac9e6a90a82023f583ff3c7a5cd2037dde367927e2"),
        (GameId.DramaCd4, "まじこいドラマＣＤ Vol.4.exe", 1844224, "a22ebc45da14d53d75e10fade3859f7a6ee9ca3a3f051030c57a456e6edc5f19"),
        (GameId.DramaCd5, "まじこいドラマＣＤ Vol.5.exe", 1844224, "e376290f4ff903d5b97cf67452b4c50dc9abf2480c7276f3d43b72e63242eacf"),
    };

    private const long SparkExeSize = 2861056;
    private const string SparkExeSha256 = "8e393ea81153a503ab80b484894ea0c4463fd3ba225bc57b5f463d71c2c99edb";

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
        GameId.Ryouken => "Ryouken Route After",
        GameId.Spark => "Majikoi! Spark",
        GameId.Shakadou => "Shakadou-san no Jun'ai Road",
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
            if (Path.GetExtension(directory).Equals(".iso", StringComparison.OrdinalIgnoreCase))
            {
                if (MajikoiR.Open(directory) != null) yield return new Result(GameId.MajikoiR, directory, false);
                yield break;
            }
            directory = Path.GetDirectoryName(directory) ?? directory;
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
                        candidate = item.Name.Equals("script.dat", StringComparison.OrdinalIgnoreCase)
                            || item.Extension.Equals(".pac", StringComparison.OrdinalIgnoreCase)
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

        string script = Path.Combine(directory, "script.dat");
        if (File.Exists(script) && new FileInfo(script).Length == 193825 &&
            Sha256(script) == "de375c16d4571f4e61b4d2313b9e7cfc3a5fad400bf48539c2a42f692ebf9c30")
        {
            for (int index = 0; index < 3; index++)
            {
                string archive = Path.Combine(directory, $"arc{index}.dat");
                if (!File.Exists(archive)) return new Result(GameId.Ryouken, directory, false, "archive");
                using var stream = File.OpenRead(archive);
                using var reader = new BinaryReader(stream);
                if (reader.ReadUInt32() != 0x31564341) return new Result(GameId.Ryouken, directory, false, "archive");
            }
            return new Result(GameId.Ryouken, directory, true);
        }

        if (File.Exists(script) && File.Exists(Path.Combine(directory, "arc0.dat")) && Ryouken.RyoukenData.IsShakadou(directory))
            return new Result(GameId.Shakadou, directory, true);

        foreach (var known in Known)
        {
            string path = GamePath.Resolve(directory, known.File);
            if (File.Exists(path) && new FileInfo(path).Length == known.Size && Sha256(path) == known.Sha256)
            {
                return Checked(new Result(known.Game, directory, true));
            }
        }

        if (GameData.IsSparkGame(directory))
        {
            bool verified = false;
            foreach (string path in Directory.GetFiles(directory, "*.exe", GamePath.AnyCase))
            {
                verified |= new FileInfo(path).Length == SparkExeSize && Sha256(path) == SparkExeSha256;
            }

            return new Result(GameId.Spark, directory, verified);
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

    public static Error SetChosenDirectories(IReadOnlyDictionary<GameId, string> directories)
    {
        using var config = new ConfigFile();
        Error loaded = config.Load(ChosenFile);
        if (loaded != Error.Ok && Godot.FileAccess.FileExists(ChosenFile)) return loaded;
        foreach (var (game, directory) in directories)
            config.SetValue(ChosenSection, Key(game), directory);
        return config.Save(ChosenFile);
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

    public static bool TraceLogs
    {
        get
        {
            var config = new ConfigFile();
            return config.Load(ChosenFile) == Error.Ok && config.GetValue("launcher", "trace_logs", false).AsBool();
        }
        set
        {
            var config = new ConfigFile();
            config.Load(ChosenFile);
            config.SetValue("launcher", "trace_logs", value);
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

    public static string ChosenLanguage
    {
        get
        {
            var config = new ConfigFile();
            string value = config.Load(ChosenFile) == Error.Ok ? config.GetValue("launcher", "language", "").AsString() : "";
            return value is LanguagePacks.Japanese or LanguagePacks.Spanish ? value : LanguagePacks.English;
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
