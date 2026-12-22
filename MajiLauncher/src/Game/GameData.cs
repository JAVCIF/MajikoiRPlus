using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using Godot;
using Nexas.Formats;
using Nexas.Pac;

namespace MajiRemake.Game;

public sealed class GameData : IDisposable
{
    private readonly ConcurrentDictionary<string, Image?> _images = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, SpmFile?> _spms = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<int, (Image Image, Vector2I Origin)?> _standImages = new();
    private readonly object _readLock = new();
    private CancellationTokenSource? _preload;

    private GameData(PacFileSystem files)
    {
        Files = files;
        Stands = ReadTable("stand.dat");
        Bgm = ReadTable("bgm.dat");
        StandPositions = ReadTable("standpos.dat");
        FontColors = ReadTable("fontcolor.dat");
        Interface = LoadSpm("Interface.spm");
        Buttons = ReadTable("button.dat");
        ButtonsEx = ReadTable("buttonex.dat");
        CgMode = ReadTable("cgmode.dat");
        MusicMode = ReadTable("musicmode.dat");
        Scenes = ReadTable("scene.dat");
        Events = ReadTable("event.dat");
        EventTypes = ReadTable("eventtype.dat");
        Visuals = ReadTable("visual.dat");
        Characters = ReadTable("char.dat");
        SystemTable = ReadTable("system.dat");
    }

    public DatTable? Characters { get; }

    public int VoiceButton(string voice)
    {
        if (Characters == null || voice.Length < 4 || (voice[0] != 'S' && voice[0] != 's') ||
            !int.TryParse(voice.AsSpan(1, 3), out int id) || id < 0 || id >= Characters.Rows.Count)
        {
            return -1;
        }

        return Characters.Rows[id][2] is int button ? button : -1;
    }

    public DatTable? SystemTable { get; }

    public DatTable? Buttons { get; }

    public DatTable? ButtonsEx { get; }

    public DatTable? CgMode { get; }

    public DatTable? MusicMode { get; }

    public DatTable? Scenes { get; }

    public DatTable? Events { get; }

    public DatTable? EventTypes { get; }

    public DatTable? Visuals { get; }

    public object[]? VisualRow(int index) =>
        Visuals != null && index >= 0 && index < Visuals.Rows.Count ? Visuals.Rows[index] : null;

    public string BgmTitle(int number) =>
        Bgm != null && number >= 0 && number < Bgm.Rows.Count && Bgm.Rows[number][1] is string title ? title : $"BGM {number}";

    public string EventTypeName(int type) =>
        EventTypes != null && type >= 0 && type < EventTypes.Rows.Count && EventTypes.Rows[type][0] is string name ? name : "";

    public DatTable? StandPositions { get; }

    public DatTable? FontColors { get; }

    public SpmFile? Interface { get; }

    private readonly Dictionary<int, (Image Image, Vector2I Origin)?> _interfacePatterns = new();

    public (Image Image, Vector2I Origin)? InterfacePattern(int index)
    {
        if (_interfacePatterns.TryGetValue(index, out var cached))
        {
            return cached;
        }

        (Image, Vector2I)? result = null;
        if (Interface != null && index >= 0 && index < Interface.Patterns.Count &&
            Interface.Patterns[index].Parts.Count > 0)
        {
            var sources = new List<Image?>();
            foreach (string imageName in Interface.Images)
            {
                sources.Add(LoadImage(imageName));
            }

            result = (Interface.Render(index, sources), Interface.Patterns[index].Bounds.Position);
        }

        _interfacePatterns[index] = result;
        return result;
    }

    public List<(int Pattern, int Duration)> InterfaceAnimation(int index)
    {
        var frames = new List<(int, int)>();
        if (Interface != null && index >= 0 && index < Interface.Animations.Count)
        {
            foreach (SpmFile.Frame frame in Interface.Animations[index].Frames)
            {
                frames.Add((frame.Patterns.Length > 0 ? frame.Patterns[0] : -1, frame.Duration));
            }
        }

        return frames;
    }

    public bool StandExit(int slot) =>
        StandPositions != null && slot >= 0 && slot < StandPositions.Rows.Count &&
        StandPositions.Rows[slot].Length > 2 && StandPositions.Rows[slot][2] is int flag && flag == 1;

    public Vector2 StandPosition(int slot)
    {
        if (StandPositions != null && slot >= 0 && slot < StandPositions.Rows.Count &&
            StandPositions.Rows[slot][0] is int x && StandPositions.Rows[slot][1] is int y)
        {
            return new Vector2(x, y);
        }

        return new Vector2(400, 600);
    }

    public Color? SpeakerColor(string name)
    {
        if (FontColors == null || name.Length == 0)
        {
            return null;
        }

        foreach (object[] row in FontColors.Rows)
        {
            int c = row.Length >= 5 ? 2 : 1;
            if (row.Length >= c + 3 && row[0] as string == name && row[c] is int r && row[c + 1] is int g && row[c + 2] is int b)
            {
                return new Color(Math.Min(r * 16, 255) / 255f, Math.Min(g * 16, 255) / 255f, Math.Min(b * 16, 255) / 255f);
            }
        }

        return null;
    }

    public PacFileSystem Files { get; }
    public OriginalEdition Edition { get; private init; }

    public DatTable? Stands { get; }

    public DatTable? Bgm { get; }

    public static bool IsOriginal { get; private set; }

    public static bool IsOriginalGame(string directory) =>
        DramaCdNumber(directory) > 0 ||
        Nexas.Pac.GamePath.Exists(directory, "Majikoi.exe") &&
        System.IO.Directory.GetFiles(directory, "MajikoiS*.exe", Nexas.Pac.GamePath.AnyCase).Length == 0;

    // Cached per folder: the game asks for it on every message (achievements) and on Android each check
    // to the disk took ~0.2 s (it was what slowed the jump to the next choice).
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, int> DramaCdCache = new();

    public static int DramaCdNumber(string? directory)
    {
        if (string.IsNullOrEmpty(directory))
        {
            return 0;
        }

        return DramaCdCache.GetOrAdd(directory, ReadDramaCdNumber);
    }

    private static int ReadDramaCdNumber(string directory)
    {
        if (!System.IO.Directory.Exists(directory))
        {
            return 0;
        }

        for (int n = 1; n <= 5; n++)
        {
            if (Nexas.Pac.GamePath.Exists(directory, $"まじこいドラマＣＤ Vol.{n}.exe") ||
                Nexas.Pac.GamePath.Exists(directory, $"まじこいドラマＣＤ Vol.{n}.EXE"))
            {
                return n;
            }
        }

        return 0;
    }

    public static string? FindDramaCdDirectory(int number) => GameIdentity.ChosenDirectory(GameId.DramaCd1 + number - 1);

    // Special Edition (A-1 to A-5 in one folder: Script1..5.pac, Voice1..5.pac, Update/Update1..5.pac,
    // a shared System.pac and one まじこいＡ－Ｎ.pac per game). The folder alone does not say which
    // game to run: the launcher sets SeGame (1..5) before opening it.
    public static int SeGame { get; set; }

    public static bool IsSpecialEdition(string? directory) =>
        !string.IsNullOrEmpty(directory) &&
        Nexas.Pac.GamePath.Exists(directory, "Script1.pac") &&
        Nexas.Pac.GamePath.Exists(directory, "System.pac") &&
        !Nexas.Pac.GamePath.Exists(directory, "Script.pac");

    public static IEnumerable<int> SeGames(string directory)
    {
        for (int n = 1; n <= 5; n++)
        {
            if (Nexas.Pac.GamePath.Exists(directory, $"Script{n}.pac"))
            {
                yield return n;
            }
        }
    }

    private static bool IsSeGame(string directory, int n) => SeGame == n && IsSpecialEdition(directory);

    // まじこいA－N / まじこいＡ－Ｎ / まじこいA−N: game number of a Special Edition per-game archive (or exe), or 0.
    public static int SeGamePac(string archiveName)
    {
        string flat = archiveName.Normalize(System.Text.NormalizationForm.FormKC);
        var kept = new System.Text.StringBuilder();
        foreach (char c in flat)
        {
            if (char.IsLetterOrDigit(c))
            {
                kept.Append(c);
            }
        }

        string name = kept.ToString();
        return name.Length == 6 && name.StartsWith("まじこいA", StringComparison.OrdinalIgnoreCase) && name[5] is >= '1' and <= '5'
            ? name[5] - '0'
            : 0;
    }

    // Archives of the Special Edition folder that are not mounted for game N: scripts, voices and
    // patches of later games (their System.bin would hide N's), the patches of earlier games, the
    // per-game archives of the other games and, in Japanese, every Update.
    private static List<string> SeSkipped(string directory, int n, string? language)
    {
        var skip = new List<string>();
        foreach (string path in System.IO.Directory.GetFiles(directory, "*.pac", Nexas.Pac.GamePath.AnyCase))
        {
            string name = System.IO.Path.GetFileNameWithoutExtension(path);
            int own = SeGamePac(name);
            char last = name.Length > 0 ? name[^1] : ' ';
            int digit = last is >= '1' and <= '9' ? last - '0' : 0;
            bool update = name.StartsWith("Update", StringComparison.OrdinalIgnoreCase);
            bool numbered = digit > 0 && (update ||
                name.StartsWith("Script", StringComparison.OrdinalIgnoreCase) ||
                name.StartsWith("Voice", StringComparison.OrdinalIgnoreCase) ||
                name.StartsWith("System", StringComparison.OrdinalIgnoreCase));
            if (own > 0 && own != n ||
                numbered && digit > n ||
                update && digit > 0 && digit != n ||
                update && language == LanguagePacks.Japanese)
            {
                skip.Add(name);
            }
        }

        return skip;
    }

    public static bool IsA1 { get; private set; }

    public static bool IsA2 { get; private set; }

    public static bool IsA2Game(string directory) =>
        !string.IsNullOrEmpty(directory) && (IsSeGame(directory, 2) || !IsSpecialEdition(directory) && !IsA3Game(directory) &&
        (Nexas.Pac.GamePath.Exists(directory, "まじこいＡ－２.exe") ||
         Nexas.Pac.GamePath.Exists(directory, "Script2.pac") &&
         Nexas.Pac.GamePath.Exists(directory, "System2.pac")));

    public static bool IsA3 { get; private set; }

    public static bool IsA3Game(string directory) =>
        !string.IsNullOrEmpty(directory) && (IsSeGame(directory, 3) ||
        Nexas.Pac.GamePath.Exists(directory, "Script3.pac") &&
        Nexas.Pac.GamePath.Exists(directory, "System3.pac"));

    public static bool IsA4 { get; private set; }

    public static bool IsA4Game(string directory) =>
        !string.IsNullOrEmpty(directory) && (IsSeGame(directory, 4) ||
        Nexas.Pac.GamePath.Exists(directory, "Script4.pac") &&
        Nexas.Pac.GamePath.Exists(directory, "System4.pac"));

    public static bool IsA5 { get; private set; }

    public static bool IsA5Game(string directory) =>
        !string.IsNullOrEmpty(directory) && (IsSeGame(directory, 5) ||
        Nexas.Pac.GamePath.Exists(directory, "Script5.pac") &&
        Nexas.Pac.GamePath.Exists(directory, "System5.pac"));

    public static bool IsPlus { get; private set; }

    public static string LastMount { get; private set; } = "";

    public static bool IsPlusGame(string directory) =>
        !string.IsNullOrEmpty(directory) &&
        (Nexas.Pac.GamePath.Exists(directory, "まじこいＡ－Ｐ.exe") ||
         Nexas.Pac.GamePath.Exists(directory, "majikoiAplus.exe"));

    public static bool IsSpark { get; private set; }

    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, bool> SparkCache = new();

    public static bool IsSparkGame(string? directory)
    {
        if (string.IsNullOrEmpty(directory))
        {
            return false;
        }

        string scripts = Nexas.Pac.GamePath.Resolve(directory, "Script.pac");
        return System.IO.File.Exists(scripts) &&
            SparkCache.GetOrAdd(scripts + "|" + new System.IO.FileInfo(scripts).Length, _ => HasSparkScripts(scripts));
    }

    private static bool HasSparkScripts(string path)
    {
        try
        {
            using Nexas.Pac.PacArchive archive = Nexas.Pac.PacArchive.Open(path);
            return archive.TryGetEntry("a_0000_0.bin", out _) && archive.TryGetEntry("w_0000_0.bin", out _) &&
                archive.TryGetEntry("y_0000_0.bin", out _);
        }
        catch (Exception)
        {
            return false;
        }
    }

    public static string? FindSparkDirectory() => GameIdentity.ChosenDirectory(GameId.Spark);

    public static string? FindShakadouDirectory() => GameIdentity.ChosenDirectory(GameId.Shakadou);

    public static string? FindPlusDirectory() => GameIdentity.ChosenDirectory(GameId.Plus);

    public static bool IsA1Family(string directory) =>
        IsA1Game(directory) || IsA2Game(directory) || IsA3Game(directory) || IsA4Game(directory) || IsA5Game(directory) ||
        IsPlusGame(directory) || IsSparkGame(directory);

    public static string? FindA5Directory() => GameIdentity.ChosenDirectory(GameId.A5);

    public static string? FindA4Directory() => GameIdentity.ChosenDirectory(GameId.A4);

    public static string? FindA3Directory() => GameIdentity.ChosenDirectory(GameId.A3);

    public static string? FindA2Directory() => GameIdentity.ChosenDirectory(GameId.A2);

    private static List<string> A1BaseArchives(bool withA2, bool withA3 = false, bool withA4 = false)
    {
        var paths = new List<string>();
        var folders = new List<string?> { FindA1Directory() };
        if (withA2)
        {
            folders.Add(FindA2Directory());
        }

        if (withA3)
        {
            folders.Add(FindA3Directory());
        }

        if (withA4)
        {
            folders.Add(FindA4Directory());
        }

        if (folders[0] == null)
        {
            GD.PushWarning("[game] A-2 / A-3 read Majikoi A-1's base archives from A-1's folder: A-1 is not installed.");
        }

        foreach (string? folder in folders)
        {
            if (folder == null)
            {
                continue;
            }

            // When the folder chosen as base is the Special Edition, only its assets are used (faces, stands, CGs,
            // voices, music...). Its scripts (Script1-5) and per-game packs belong to another engine: the SE's
            // System.bin won over the standalone A-2 one and the game stayed on a black screen.
            bool special = IsSpecialEdition(folder);
            foreach (string path in System.IO.Directory.GetFiles(folder, "*.pac", Nexas.Pac.GamePath.AnyCase))
            {
                string name = System.IO.Path.GetFileNameWithoutExtension(path);
                if (special && (name.StartsWith("Script", StringComparison.OrdinalIgnoreCase) || SeGamePac(name) > 0))
                {
                    continue;
                }

                if (!name.StartsWith("Update", StringComparison.OrdinalIgnoreCase) &&
                    !name.Equals("Config", StringComparison.OrdinalIgnoreCase))
                {
                    paths.Add(path);
                }
            }
        }

        return paths;
    }

    public static bool IsA1Game(string directory) =>
        !string.IsNullOrEmpty(directory) && (IsSeGame(directory, 1) ||
        Nexas.Pac.GamePath.Exists(directory, "majikoiA1.exe") ||
        Nexas.Pac.GamePath.Exists(directory, "まじこいＡ－１.exe"));

    public static string? FindSDirectory() => GameIdentity.ChosenDirectory(GameId.S);

    public static string? FindA1Directory() => GameIdentity.ChosenDirectory(GameId.A1);

    public static string? FindOriginalDirectory() => GameIdentity.ChosenDirectory(GameId.Original);

    public static GameData? Open(string? language = null, string? directoryOverride = null)
    {
        if (directoryOverride != null)
        {
            return OpenDirectory(directoryOverride, language);
        }

        string? directory = FindSDirectory() ?? FindOriginalDirectory() ?? FindA1Directory() ?? FindA2Directory()
            ?? FindA3Directory() ?? FindA4Directory() ?? FindA5Directory() ?? FindSparkDirectory();
        if (string.IsNullOrEmpty(directory))
        {
            return null;
        }

        return OpenDirectory(directory, language);
    }

    private static GameData? OpenDirectory(string directory, string? language)
    {
        IsOriginal = IsOriginalGame(directory);
        IsPlus = !IsOriginal && IsPlusGame(directory);
        IsSpark = !IsOriginal && IsSparkGame(directory);
        IsA5 = !IsOriginal && IsA5Game(directory);
        IsA4 = !IsOriginal && IsA4Game(directory);
        IsA3 = !IsOriginal && IsA3Game(directory);
        IsA2 = !IsOriginal && IsA2Game(directory);
        IsA1 = !IsOriginal && (IsA1Game(directory) || IsA2 || IsA3 || IsA4 || IsA5 || IsPlus || IsSpark);
        if (IsOriginal && DramaCdNumber(directory) == 0)
        {
            language = language == LanguagePacks.Spanish ? language : null;
        }
        else if (!IsOriginal && !IsSpecialEdition(directory))
        {
            LanguagePacks.StoreEnglish(directory);
        }

        PacFileSystem files;
        bool special = !IsOriginal && SeGame > 0 && IsSpecialEdition(directory);
        List<string> baseArchives = !special && (IsA2 || IsA3 || IsA4 || IsA5) ? A1BaseArchives(IsA3 || IsA4 || IsA5, IsA4 || IsA5, IsA5) : new List<string>();
        if (special)
        {
            // The Special Edition ships its own English patches; the standalone ones (lang/aN/en) are not mixed in.
            files = PacFileSystem.Mount(directory, null, SeSkipped(directory, SeGame, language));
        }
        else if (language == null)
        {
            files = PacFileSystem.Mount(directory, baseArchives, null);
        }
        else
        {
            List<string> shipped = LanguagePacks.Archives(language, directory);
            bool fallBack = language is LanguagePacks.English or LanguagePacks.Spanish && shipped.Count == 0;
            baseArchives.AddRange(shipped);
            files = PacFileSystem.Mount(directory, baseArchives, fallBack ? null : LanguagePacks.Skipped(language, directory));
        }
        var mounted = new System.Text.StringBuilder(
            $"language {language ?? "(none)"}{(special ? $"; Special Edition, A-{SeGame}" : "")}; archives, first wins:");
        foreach (Nexas.Pac.PacArchive archive in files.Archives)
        {
            mounted.Append("\n  ").Append(archive.Name).Append("  ").Append(archive.FilePath);
        }

        LastMount = mounted.ToString();
        return files.Archives.Count == 0 ? null : new GameData(files)
        {
            Spanish = language == LanguagePacks.Spanish,
            Edition = IsOriginal && DramaCdNumber(directory) == 0 && language != LanguagePacks.Spanish && files.TryResolve("ReplaySeen.bin", out var replay)
                ? OriginalScripts.Identify(replay) : OriginalEdition.Unknown,
        };
    }

    public byte[]? Read(string name)
    {
        try
        {
            lock (_readLock)
            {
                return Files.ReadFile(name);
            }
        }
        catch (Exception exception)
        {
            GD.PushWarning($"[game] {name}: {exception.Message}");
            return null;
        }
    }

    public byte[]? ReadMovie(string name)
    {
        foreach (string path in new[]
                 {
                     Nexas.Pac.GamePath.Resolve(Files.GameDirectory, "Movie", name),
                     Nexas.Pac.GamePath.Resolve(Files.GameDirectory, name),
                 })
        {
            if (System.IO.File.Exists(path))
            {
                return System.IO.File.ReadAllBytes(path);
            }
        }

        return Read(name);
    }

    public NexasScript? LoadScript(string name)
    {
        byte[]? bytes = Read(name.EndsWith(".bin", StringComparison.OrdinalIgnoreCase) ? name : name + ".bin");
        if (bytes == null)
        {
            return null;
        }

        var script = new NexasScript();
        if (!script.Parse(bytes))
        {
            return null;
        }

        if (Spanish)
        {
            LanguagePacks.SpanishText(script.Strings);
            foreach (NexasScript.Function function in script.Functions)
            {
                LanguagePacks.SpanishText(function.Strings);
            }
        }

        return script;
    }

    public bool Spanish { get; private init; }

    private readonly ConcurrentDictionary<string, (Image Image, Vector2I Origin)?> _spmFrames = new();

    public (Image Image, Vector2I Origin)? RenderSpm(string file, int animation)
    {
        string key = file.ToLowerInvariant() + ":" + animation;
        if (_spmFrames.TryGetValue(key, out var cached))
        {
            return cached;
        }

        (Image, Vector2I)? result = null;
        SpmFile? spm = LoadSpm(file);
        if (spm != null && animation >= 0 && animation < spm.Animations.Count && spm.Animations[animation].Frames.Count > 0)
        {
            int pattern = spm.Animations[animation].Frames[0].Patterns.Length > 0 ? spm.Animations[animation].Frames[0].Patterns[0] : -1;
            if (pattern >= 0 && pattern < spm.Patterns.Count)
            {
                var sources = new List<Image?>();
                foreach (string imageName in spm.Images)
                {
                    sources.Add(LoadImage(imageName));
                }

                result = (spm.Render(pattern, sources), spm.Patterns[pattern].Bounds.Position);
            }
        }

        _spmFrames[key] = result;
        return result;
    }

    public Image RenderSpmPattern(SpmFile spm, int pattern)
    {
        var sources = new Image?[spm.Images.Count];
        foreach (SpmFile.Part part in spm.Patterns[pattern].Parts)
        {
            if (part.Image >= 0 && part.Image < sources.Length)
            {
                sources[part.Image] ??= LoadImage(spm.Images[part.Image]);
            }
        }

        return spm.Render(pattern, sources);
    }

    public Image? LoadImage(string name)
    {
        if (_images.TryGetValue(name, out Image? cached))
        {
            return cached;
        }

        Image? image = null;
        byte[]? bytes = Read(name);
        if (bytes != null)
        {
            image = new Image();
            string extension = name.GetExtension().ToLowerInvariant();
            Error error = extension switch
            {
                "bmp" => image.LoadBmpFromBuffer(bytes),
                "jpg" or "jpeg" => image.LoadJpgFromBuffer(bytes),
                _ => image.LoadPngFromBuffer(bytes),
            };
            if (error != Error.Ok)
            {
                image = null;
            }
            else
            {
                image.Convert(Image.Format.Rgba8);
            }
        }

        _images[name] = image;
        return image;
    }

    public void Forget()
    {
        _images.Clear();
        _spms.Clear();
        _standImages.Clear();
        _spmFrames.Clear();
    }

    public SpmFile? LoadSpm(string name)
    {
        if (_spms.TryGetValue(name, out SpmFile? cached))
        {
            return cached;
        }

        SpmFile? spm = null;
        byte[]? bytes = Read(name);
        if (bytes != null && EventNameSpm.Applies(name))
        {
            bytes = EventNameSpm.FreeSlots(bytes, out int widened);
            if (widened > 0)
            {
                GD.Print($"[player] EventName.spm: {widened} titles widened to their cell");
            }
        }

        if (bytes != null)
        {
            spm = new SpmFile();
            if (!spm.Parse(bytes))
            {
                spm = null;
            }
        }

        _spms[name] = spm;
        return spm;
    }

    public AudioStreamOggVorbis? LoadOgg(string name)
    {
        byte[]? bytes = Read(name.EndsWith(".ogg", StringComparison.OrdinalIgnoreCase) ? name : name + ".ogg");
        return bytes == null ? null : AudioStreamOggVorbis.LoadFromBuffer(bytes);
    }

    public (Image Image, Vector2I Origin)? RenderStand(int standId) =>
        _standImages.GetOrAdd(standId, RenderStandUncached);

    private (Image Image, Vector2I Origin)? RenderStandUncached(int standId)
    {
        if (Stands == null || standId < 0 || standId >= Stands.Rows.Count)
        {
            return null;
        }

        object[] row = Stands.Rows[standId];
        string spmName = row[3]?.ToString() ?? "";
        int index = row[4] is int value ? value : 0;
        SpmFile? spm = LoadSpm(spmName);
        if (spm == null || spm.Patterns.Count == 0)
        {
            return null;
        }

        var sources = new List<Image?>();
        foreach (string imageName in spm.Images)
        {
            sources.Add(LoadImage(imageName));
        }

        int pattern;
        if (spm.Animations.Count > 0)
        {
            SpmFile.Animation animation = spm.Animations[Math.Clamp(index, 0, spm.Animations.Count - 1)];
            pattern = animation.Frames.Count > 0 ? animation.Frames[0].Patterns[0] : 0;
        }
        else
        {
            pattern = Math.Clamp(index, 0, spm.Patterns.Count - 1);
        }

        pattern = Math.Clamp(pattern, 0, spm.Patterns.Count - 1);
        Image image = spm.Render(pattern, sources);
        return (image, -spm.Patterns[pattern].Bounds.Position);
    }

    private readonly Dictionary<int, (ImageTexture Texture, Vector2I Origin)?> _standTextures = new();

    public void Preload(NexasScript script)
    {
        _preload?.Cancel();
        var cancel = new CancellationTokenSource();
        _preload = cancel;
        var pictures = new List<string>();
        foreach (string text in script.Strings)
        {
            if (text.EndsWith(".png", StringComparison.OrdinalIgnoreCase) && !_images.ContainsKey(text))
            {
                pictures.Add(text);
            }
        }

        var stands = new List<int>();
        int[] code = script.Code;
        var literals = new List<int>();
        for (int i = 0; i + 3 < code.Length; i += 2)
        {
            if (code[i] == 0 && code[i + 2] == 5)
            {
                literals.Add(code[i + 1]);
            }
            else if (code[i] == 7)
            {
                int id = code[i + 1] & 0xFFFF;
                int argc = (code[i + 1] >> 16) & 0xFFFF;
                if ((id == 226 || id == 230) && literals.Count >= argc && argc >= 2)
                {
                    stands.Add(literals[literals.Count - argc + 1]);
                }

                literals.Clear();
            }
        }

        System.Threading.Tasks.Task.Run(() =>
        {
            int s = 0, p = 0;
            while ((s < stands.Count || p < pictures.Count) && !cancel.IsCancellationRequested)
            {
                if (p < pictures.Count)
                {
                    Upscaler.Warm(LoadImage(pictures[p++]));
                }

                if (s < stands.Count)
                {
                    Upscaler.Warm(RenderStand(stands[s++])?.Image);
                }
            }
        }, cancel.Token);
    }

    public (ImageTexture Texture, Vector2I Origin)? StandTexture(int standId)
    {
        if (_standTextures.TryGetValue(standId, out var cached))
        {
            return cached;
        }

        var rendered = RenderStand(standId);
        (ImageTexture, Vector2I)? result = rendered == null
            ? null
            : (Upscaler.Texture(rendered.Value.Image), rendered.Value.Origin);
        _standTextures[standId] = result;
        return result;
    }

    public int StandCharacter(int standId) =>
        Stands != null && standId >= 0 && standId < Stands.Rows.Count && Stands.Rows[standId][0] is int id ? id : -1;

    public Image? LoadFace(int standId)
    {
        if (Stands == null || standId < 0 || standId >= Stands.Rows.Count)
        {
            return null;
        }

        string face = Stands.Rows[standId][2]?.ToString() ?? "";
        return face.Length > 0 ? LoadImage(face) : null;
    }

    public string? BgmName(int number) =>
        Bgm != null && number >= 0 && number < Bgm.Rows.Count && Bgm.Rows[number][0] is string name && name.Length > 0
            ? name
            : null;

    private DatTable? ReadTable(string name)
    {
        byte[]? bytes = Read(name);
        if (bytes == null)
        {
            return null;
        }

        var table = new DatTable();
        return table.Parse(bytes) ? table : null;
    }

    public void Dispose()
    {
        _preload?.Cancel();
        Files.Dispose();
    }
}
