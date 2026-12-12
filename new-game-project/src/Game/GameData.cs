using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using Godot;
using Nexas.Formats;
using Nexas.Pac;

namespace MajiRemake.Game;

/// <summary>
/// The game's files and lookup tables, read from the mounted .pac archives the way the
/// engine resolves them (Update*.pac first). One instance per running game.
/// </summary>
public sealed class GameData : IDisposable
{
    // Caches are shared with the background preloader, so they are concurrent and the
    // archive reads (one FileStream per .pac) go through a lock.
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
        CgMode = ReadTable("cgmode.dat");
        MusicMode = ReadTable("musicmode.dat");
        Scenes = ReadTable("scene.dat");
        Events = ReadTable("event.dat");
        EventTypes = ReadTable("eventtype.dat");
        Visuals = ReadTable("visual.dat");
        Characters = ReadTable("char.dat");
        SystemTable = ReadTable("system.dat");
    }

    /// <summary>char.dat: per character id (the 050 in S050_...), name, font colour row, voice button.</summary>
    public DatTable? Characters { get; }

    /// <summary>The config voice button (0-75) for a voice file name like S050_A1_0001, or -1.</summary>
    public int VoiceButton(string voice)
    {
        if (Characters == null || voice.Length < 4 || (voice[0] != 'S' && voice[0] != 's') ||
            !int.TryParse(voice.AsSpan(1, 3), out int id) || id < 0 || id >= Characters.Rows.Count)
        {
            return -1;
        }

        return Characters.Rows[id][2] is int button ? button : -1;
    }

    /// <summary>system.dat: one row of layout and behaviour settings (F0..F739).</summary>
    public DatTable? SystemTable { get; }

    /// <summary>button.dat: x, y, slider width, normal / alternate / cursor animation, tooltip.</summary>
    public DatTable? Buttons { get; }

    /// <summary>cgmode.dat: per CG entry, the visual.dat rows of its pictures.</summary>
    public DatTable? CgMode { get; }

    /// <summary>musicmode.dat: bgm.dat rows in music-mode order.</summary>
    public DatTable? MusicMode { get; }

    /// <summary>scene.dat: per replay scene, its visual.dat rows.</summary>
    public DatTable? Scenes { get; }

    /// <summary>event.dat: type, date, ?, ?, script file, flag, ...</summary>
    public DatTable? Events { get; }

    public DatTable? EventTypes { get; }

    /// <summary>visual.dat: colour, ..., base picture, difference picture, difference x, y.</summary>
    public DatTable? Visuals { get; }

    public object[]? VisualRow(int index) =>
        Visuals != null && index >= 0 && index < Visuals.Rows.Count ? Visuals.Rows[index] : null;

    public string BgmTitle(int number) =>
        Bgm != null && number >= 0 && number < Bgm.Rows.Count && Bgm.Rows[number][1] is string title ? title : $"BGM {number}";

    public string EventTypeName(int type) =>
        EventTypes != null && type >= 0 && type < EventTypes.Rows.Count && EventTypes.Rows[type][0] is string name ? name : "";

    /// <summary>standpos.dat: row = stand slot; columns: x, y (the point a character stands on).</summary>
    public DatTable? StandPositions { get; }

    /// <summary>fontcolor.dat: character name, alias, then R, G, B in sixteenths.</summary>
    public DatTable? FontColors { get; }

    /// <summary>Interface.spm from System.pac: message window, icons, menus.</summary>
    public SpmFile? Interface { get; }

    private readonly Dictionary<int, (Image Image, Vector2I Origin)?> _interfacePatterns = new();

    /// <summary>One Interface.spm pattern and where its top-left sits relative to its anchor.</summary>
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

    /// <summary>The patterns and frame lengths (1/60 s) of an Interface.spm animation.</summary>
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

    /// <summary>standpos.dat column 2: 1 marks an off-screen exit spot (the original).</summary>
    public bool StandExit(int slot) =>
        StandPositions != null && slot >= 0 && slot < StandPositions.Rows.Count &&
        StandPositions.Rows[slot].Length > 2 && StandPositions.Rows[slot][2] is int flag && flag == 1;

    /// <summary>The point a character in this slot stands on (standpos.dat).</summary>
    public Vector2 StandPosition(int slot)
    {
        if (StandPositions != null && slot >= 0 && slot < StandPositions.Rows.Count &&
            StandPositions.Rows[slot][0] is int x && StandPositions.Rows[slot][1] is int y)
        {
            return new Vector2(x, y);
        }

        return new Vector2(400, 600);
    }

    /// <summary>The colour fontcolor.dat gives a speaker (matched on the Japanese name), else null.</summary>
    public Color? SpeakerColor(string name)
    {
        if (FontColors == null || name.Length == 0)
        {
            return null;
        }

        foreach (object[] row in FontColors.Rows)
        {
            // S: name, ?, r, g, b. The original: name, r, g, b.
            int c = row.Length >= 5 ? 2 : 1;
            if (row.Length >= c + 3 && row[0] as string == name && row[c] is int r && row[c + 1] is int g && row[c + 2] is int b)
            {
                return new Color(Math.Min(r * 16, 255) / 255f, Math.Min(g * 16, 255) / 255f, Math.Min(b * 16, 255) / 255f);
            }
        }

        return null;
    }

    public PacFileSystem Files { get; }

    /// <summary>stand.dat: row = stand id; columns: char, name, face png, spm, picture index.</summary>
    public DatTable? Stands { get; }

    /// <summary>bgm.dat: columns: file name, title, loop start, volume.</summary>
    public DatTable? Bgm { get; }

    /// <summary>True when the mounted folder is the original Majikoi! Love Me Seriously.</summary>
    public static bool IsOriginal { get; private set; }

    /// <summary>The original game ships Majikoi.exe; Majikoi S ships MajikoiS(.exe / _EN.exe).</summary>
    public static bool IsOriginalGame(string directory) =>
        System.IO.File.Exists(System.IO.Path.Combine(directory, "Majikoi.exe")) &&
        System.IO.Directory.GetFiles(directory, "MajikoiS*.exe").Length == 0;

    /// <summary>True when the mounted folder is Majikoi A-1 (Maji de Watashi ni Koishinasai! A-1).</summary>
    public static bool IsA1 { get; private set; }

    /// <summary>
    /// A-1 ships majikoiA1.exe (the game) and まじこいＡ－１.exe (its loader), with main.bin
    /// beside them; neither Majikoi S nor the original has these.
    /// </summary>
    public static bool IsA2 { get; private set; }

    /// <summary>
    /// A-2 (an append to A-1) ships まじこいＡ－２.exe, its loader, and archives named with a 2
    /// (System2.pac, Script2.pac, ...); the base archives (System.pac, Stand.pac, ...) are
    /// A-1's and are read from A-1's folder (A-2's packlist.dat lists both).
    /// </summary>
    public static bool IsA2Game(string directory) =>
        !string.IsNullOrEmpty(directory) && !IsA3Game(directory) &&
        (System.IO.File.Exists(System.IO.Path.Combine(directory, "まじこいＡ－２.exe")) ||
         System.IO.File.Exists(System.IO.Path.Combine(directory, "Script2.pac")) &&
         System.IO.File.Exists(System.IO.Path.Combine(directory, "System2.pac")));

    public static bool IsA3 { get; private set; }

    /// <summary>
    /// A-3 ships A-3.exe (its loader), main.bin and archives named with a 3 (System3.pac,
    /// Script3.pac, ...). Its packlist.dat also lists the A-1 and A-2 archives (and 4 / 5):
    /// those are read from A-1's and A-2's folders when they are installed.
    /// </summary>
    public static bool IsA3Game(string directory) =>
        !string.IsNullOrEmpty(directory) &&
        System.IO.File.Exists(System.IO.Path.Combine(directory, "Script3.pac")) &&
        System.IO.File.Exists(System.IO.Path.Combine(directory, "System3.pac"));

    public static bool IsA4 { get; private set; }

    /// <summary>
    /// A-4 ships まじこいＡ－４.exe (its loader), main.bin and archives named with a 4
    /// (System4.pac, Script4.pac, ...). Its packlist.dat is A-3's: the A-1, A-2 and A-3
    /// archives are read from their folders when they are installed.
    /// </summary>
    public static bool IsA4Game(string directory) =>
        !string.IsNullOrEmpty(directory) &&
        System.IO.File.Exists(System.IO.Path.Combine(directory, "Script4.pac")) &&
        System.IO.File.Exists(System.IO.Path.Combine(directory, "System4.pac"));

    public static bool IsA5 { get; private set; }

    /// <summary>
    /// A-5 ships まじこいＡ－５.exe (its loader), main.bin and archives named with a 5
    /// (System5.pac, Script5.pac, ...). Its packlist.dat is A-4's: the A-1 to A-4 archives are
    /// read from their folders when they are installed.
    /// </summary>
    public static bool IsA5Game(string directory) =>
        !string.IsNullOrEmpty(directory) &&
        System.IO.File.Exists(System.IO.Path.Combine(directory, "Script5.pac")) &&
        System.IO.File.Exists(System.IO.Path.Combine(directory, "System5.pac"));

    public static bool IsPlus { get; private set; }

    /// <summary>The language and archive search order of the last mount, for the debug trace.</summary>
    public static string LastMount { get; private set; } = "";

    /// <summary>
    /// Majikoi A Plus Disc (まじこいＡ－Ｐ) ships まじこいＡ－Ｐ.exe (Daybreak's English patch adds
    /// majikoiAplus.exe) and its own unnumbered archives (System.pac, Script.pac, ...). It runs
    /// on A-5's engine: same built-ins and ops (its scripts call A-5's numbers).
    /// </summary>
    public static bool IsPlusGame(string directory) =>
        !string.IsNullOrEmpty(directory) &&
        (System.IO.File.Exists(System.IO.Path.Combine(directory, "まじこいＡ－Ｐ.exe")) ||
         System.IO.File.Exists(System.IO.Path.Combine(directory, "majikoiAplus.exe")));

    /// <summary>Where Majikoi A Plus Disc is: the folder chosen for it in the launcher's settings.</summary>
    public static string? FindPlusDirectory() => GameIdentity.ChosenDirectory(GameId.Plus);

    /// <summary>A-1's engine family: A-1 itself, its sequels A-2 to A-5, and the Plus disc.</summary>
    public static bool IsA1Family(string directory) =>
        IsA1Game(directory) || IsA2Game(directory) || IsA3Game(directory) || IsA4Game(directory) || IsA5Game(directory) ||
        IsPlusGame(directory);

    /// <summary>
    /// Where Majikoi A-5 is: the folder chosen for it in the launcher's settings (checked to be
    /// that game when chosen). There are no built-in places to look.
    /// </summary>
    public static string? FindA5Directory() => GameIdentity.ChosenDirectory(GameId.A5);

    /// <summary>
    /// Where Majikoi A-4 is: the folder chosen for it in the launcher's settings (checked to be
    /// that game when chosen). There are no built-in places to look.
    /// </summary>
    public static string? FindA4Directory() => GameIdentity.ChosenDirectory(GameId.A4);

    /// <summary>
    /// Where Majikoi A-3 is: the folder chosen for it in the launcher's settings (checked to be
    /// that game when chosen). There are no built-in places to look.
    /// </summary>
    public static string? FindA3Directory() => GameIdentity.ChosenDirectory(GameId.A3);

    /// <summary>
    /// Where Majikoi A-2 is: the folder chosen for it in the launcher's settings (checked to be
    /// that game when chosen). There are no built-in places to look.
    /// </summary>
    public static string? FindA2Directory() => GameIdentity.ChosenDirectory(GameId.A2);

    /// <summary>
    /// A-1's base archives for an A-2 mount: everything in A-1's folder except its own updates
    /// and config (A-2 has its own), so System.pac, Stand.pac, Voice.pac and the rest.
    /// </summary>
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

            foreach (string path in System.IO.Directory.GetFiles(folder, "*.pac"))
            {
                string name = System.IO.Path.GetFileNameWithoutExtension(path);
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
        !string.IsNullOrEmpty(directory) &&
        (System.IO.File.Exists(System.IO.Path.Combine(directory, "majikoiA1.exe")) ||
         System.IO.File.Exists(System.IO.Path.Combine(directory, "まじこいＡ－１.exe")));

    /// <summary>
    /// Where Majikoi S is: the folder chosen for it in the launcher's settings (checked to be
    /// that game when chosen). There are no built-in places to look.
    /// </summary>
    public static string? FindSDirectory() => GameIdentity.ChosenDirectory(GameId.S);

    /// <summary>
    /// Where Majikoi A-1 is: the folder chosen for it in the launcher's settings (checked to be
    /// that game when chosen). There are no built-in places to look.
    /// </summary>
    public static string? FindA1Directory() => GameIdentity.ChosenDirectory(GameId.A1);

    /// <summary>
    /// Where the original Majikoi is: the folder chosen for it in the launcher's settings (checked to be
    /// that game when chosen). There are no built-in places to look.
    /// </summary>
    public static string? FindOriginalDirectory() => GameIdentity.ChosenDirectory(GameId.Original);

    public static GameData? Open(string? language = null, string? directoryOverride = null)
    {
        if (directoryOverride != null)
        {
            return OpenDirectory(directoryOverride, language);
        }

        // No folder given: the first game with a folder chosen in the launcher's settings.
        string? directory = FindSDirectory() ?? FindOriginalDirectory() ?? FindA1Directory() ?? FindA2Directory()
            ?? FindA3Directory() ?? FindA4Directory() ?? FindA5Directory();
        if (string.IsNullOrEmpty(directory))
        {
            return null;
        }

        return OpenDirectory(directory, language);
    }

    private static GameData? OpenDirectory(string directory, string? language)
    {
        // With a language chosen, the English patch archives in the game folder are never used
        // directly: English mounts the copies shipped in res://lang/en, Japanese leaves them out.
        // (If the shipped English copies are missing, the game folder's own are used instead.)
        // The original Majikoi (Majikoi.exe) is English only and has its own files: the S
        // language packs are never mixed into it.
        IsOriginal = IsOriginalGame(directory);
        IsPlus = !IsOriginal && IsPlusGame(directory);
        IsA5 = !IsOriginal && IsA5Game(directory);
        IsA4 = !IsOriginal && IsA4Game(directory);
        IsA3 = !IsOriginal && IsA3Game(directory);
        IsA2 = !IsOriginal && IsA2Game(directory);
        IsA1 = !IsOriginal && (IsA1Game(directory) || IsA2 || IsA3 || IsA4 || IsA5 || IsPlus);
        if (IsOriginal)
        {
            language = null;
        }
        else
        {
            LanguagePacks.StoreEnglish(directory);
        }

        PacFileSystem files;
        List<string> baseArchives = IsA2 || IsA3 || IsA4 || IsA5 ? A1BaseArchives(IsA3 || IsA4 || IsA5, IsA4 || IsA5, IsA5) : new List<string>();
        if (language == null)
        {
            files = PacFileSystem.Mount(directory, baseArchives, null);
        }
        else
        {
            List<string> shipped = LanguagePacks.Archives(language, directory);
            bool fallBack = language == LanguagePacks.English && shipped.Count == 0;
            baseArchives.AddRange(shipped);
            files = PacFileSystem.Mount(directory, baseArchives, fallBack ? null : LanguagePacks.Skipped(language, directory));
        }
        var mounted = new System.Text.StringBuilder($"language {language ?? "(none)"}; archives, first wins:");
        foreach (Nexas.Pac.PacArchive archive in files.Archives)
        {
            mounted.Append("\n  ").Append(archive.Name).Append("  ").Append(archive.FilePath);
        }

        LastMount = mounted.ToString();
        return files.Archives.Count == 0 ? null : new GameData(files);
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

    /// <summary>A movie: from the archives (Effect.pac) or the game's Movie folder (OP, ED).</summary>
    public byte[]? ReadMovie(string name)
    {
        foreach (string path in new[]
                 {
                     System.IO.Path.Combine(Files.GameDirectory, "Movie", name),
                     System.IO.Path.Combine(Files.GameDirectory, name),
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
        return script.Parse(bytes) ? script : null;
    }

    /// <summary>A picture by file name (png, bmp or jpg), cached. Null when missing.</summary>
    private readonly ConcurrentDictionary<string, (Image Image, Vector2I Origin)?> _spmFrames = new();

    /// <summary>
    /// The first picture of an animation in any .spm (the original Majikoi's menus are spm
    /// layers), with the offset of its top-left corner from the anchor point.
    /// </summary>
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

    public SpmFile? LoadSpm(string name)
    {
        if (_spms.TryGetValue(name, out SpmFile? cached))
        {
            return cached;
        }

        SpmFile? spm = null;
        byte[]? bytes = Read(name);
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

    /// <summary>An .ogg from the archives; name may omit the extension.</summary>
    public AudioStreamOggVorbis? LoadOgg(string name)
    {
        byte[]? bytes = Read(name.EndsWith(".ogg", StringComparison.OrdinalIgnoreCase) ? name : name + ".ogg");
        return bytes == null ? null : AudioStreamOggVorbis.LoadFromBuffer(bytes);
    }

    /// <summary>
    /// Draws a character picture: stand.dat row → .spm in Stand.pac and a picture index
    /// (an animation when the .spm has them, else a pattern). Returns the image and its
    /// origin (the point the engine positions).
    /// </summary>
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

    /// <summary>
    /// Decodes, on a worker thread, the pictures a script names and the character pictures
    /// it shows with literal ids, so they are ready when the script reaches them. A new
    /// call cancels the previous one.
    /// </summary>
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
            // Interleave so the first scenes' characters and backgrounds both arrive early.
            while ((s < stands.Count || p < pictures.Count) && !cancel.IsCancellationRequested)
            {
                if (p < pictures.Count)
                {
                    LoadImage(pictures[p++]);
                }

                if (s < stands.Count)
                {
                    RenderStand(stands[s++]);
                }
            }
        }, cancel.Token);
    }

    /// <summary>A character picture as a texture, cached by stand id (see <see cref="RenderStand"/>).</summary>
    public (ImageTexture Texture, Vector2I Origin)? StandTexture(int standId)
    {
        if (_standTextures.TryGetValue(standId, out var cached))
        {
            return cached;
        }

        var rendered = RenderStand(standId);
        (ImageTexture, Vector2I)? result = rendered == null
            ? null
            : (ImageTexture.CreateFromImage(rendered.Value.Image), rendered.Value.Origin);
        _standTextures[standId] = result;
        return result;
    }

    /// <summary>Which character a stand id shows (stand.dat column 0); -1 when unknown.</summary>
    public int StandCharacter(int standId) =>
        Stands != null && standId >= 0 && standId < Stands.Rows.Count && Stands.Rows[standId][0] is int id ? id : -1;

    /// <summary>The face picture for a message (stand.dat column 2, in Face.pac).</summary>
    public Image? LoadFace(int standId)
    {
        if (Stands == null || standId < 0 || standId >= Stands.Rows.Count)
        {
            return null;
        }

        string face = Stands.Rows[standId][2]?.ToString() ?? "";
        return face.Length > 0 ? LoadImage(face) : null;
    }

    /// <summary>bgm.dat file name for a BGM number: the number is the row (MajikoiS.exe indexes the table directly).</summary>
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
