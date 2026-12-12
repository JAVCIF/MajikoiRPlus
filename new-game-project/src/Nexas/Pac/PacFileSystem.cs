using System;
using System.Collections.Generic;
using System.IO;

namespace Nexas.Pac;

/// <summary>
/// Every .pac in a game folder, mounted together.
///
/// Files can be addressed two ways:
///   "game://System/movie04.png"  a file in one specific archive
///   "movie04.png"           resolved the way the game does it: the first archive in
///                           <see cref="SearchOrder"/> that has the name wins, so the
///                           Update*.pac patches override the base archives. A loose file in
///                           the game folder (e.g. "Movie/OP.mpg") is the last fallback.
/// </summary>
public sealed class PacFileSystem : IDisposable
{
    /// <summary>
    /// Archive search order, as listed in Majikoi S's system.dat. Earlier names win.
    /// "Movie" is a loose folder in this game, not an archive.
    /// </summary>
    public static readonly string[] SearchOrder =
    {
        "Update8", "Update7", "Update6", "Update5", "Update4", "Update3", "Update2", "Update",
        "Config", "System", "Script", "Voice", "Stand", "Face", "Thumbnail", "Bgm", "Visual",
        "Se", "Movie", "Effect",
    };

    /// <summary>Root of every archive path: "game://Archive/name".</summary>
    public const string Scheme = "game://";

    private readonly List<PacArchive> _archives;
    private readonly Dictionary<string, PacArchive> _byName;
    private readonly List<PacArchive> _searchList;
    private bool _disposed;

    private PacFileSystem(string gameDirectory, List<PacArchive> archives, List<string> warnings)
    {
        GameDirectory = gameDirectory;
        _archives = archives;
        Warnings = warnings;

        _byName = new Dictionary<string, PacArchive>(StringComparer.OrdinalIgnoreCase);
        foreach (PacArchive archive in archives)
        {
            _byName[archive.Name] = archive;
        }

        _searchList = new List<PacArchive>(archives);
        _searchList.Sort(static (a, b) =>
        {
            int ra = Rank(a.Name);
            int rb = Rank(b.Name);
            return ra != rb ? ra.CompareTo(rb)
                : string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
        });
    }

    public string GameDirectory { get; }

    /// <summary>Mounted archives, in search order (highest priority first).</summary>
    public IReadOnlyList<PacArchive> Archives => _searchList;

    /// <summary>Mounted archives sorted by name.</summary>
    public IReadOnlyList<PacArchive> ArchivesByName => _archives;

    public IReadOnlyList<string> Warnings { get; }

    public static PacFileSystem Mount(string gameDirectory) => Mount(gameDirectory, null, null);

    /// <summary>
    /// Mounts the game folder's archives, leaving out any named in <paramref name="skip"/>, plus
    /// extra archive files from elsewhere (language packs shipped with the project).
    /// </summary>
    public static PacFileSystem Mount(string gameDirectory, IEnumerable<string>? extra, ICollection<string>? skip)
    {
        var archives = new List<PacArchive>();
        var warnings = new List<string>();

        if (!Directory.Exists(gameDirectory))
        {
            warnings.Add("No such directory: " + gameDirectory);
            return new PacFileSystem(gameDirectory, archives, warnings);
        }

        var paths = new List<string>();
        foreach (string path in FindPacFiles(gameDirectory, warnings))
        {
            string name = Path.GetFileNameWithoutExtension(path);
            bool skipped = false;
            if (skip != null)
            {
                foreach (string skipName in skip)
                {
                    skipped |= string.Equals(skipName, name, StringComparison.OrdinalIgnoreCase);
                }
            }

            if (!skipped)
            {
                paths.Add(path);
            }
        }

        if (extra != null)
        {
            paths.AddRange(extra);
        }

        foreach (string path in paths)
        {
            try
            {
                archives.Add(PacArchive.Open(path));
            }
            catch (Exception exception)
            {
                warnings.Add(Path.GetFileName(path) + ": " + exception.Message);
            }
        }

        archives.Sort(static (a, b) =>
            string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
        return new PacFileSystem(gameDirectory, archives, warnings);
    }

    public bool TryGetArchive(string name, out PacArchive archive) =>
        _byName.TryGetValue(name, out archive!);

    /// <summary>Looks up "game://Archive/name" in that archive only.</summary>
    public bool TryGetFile(string qualifiedPath, out PacEntry entry)
    {
        entry = null!;
        return TrySplitQualified(qualifiedPath, out string archiveName, out string name) &&
               _byName.TryGetValue(archiveName, out PacArchive? archive) &&
               archive.TryGetEntry(name, out entry);
    }

    /// <summary>Finds a bare file name the way the game does: first archive in search order.</summary>
    public bool TryResolve(string name, out PacEntry entry)
    {
        foreach (PacArchive archive in _searchList)
        {
            if (archive.TryGetEntry(name, out entry))
            {
                return true;
            }
        }

        entry = null!;
        return false;
    }

    /// <summary>
    /// True when another archive earlier in the search order holds a file with the same
    /// name, so the game never reads this copy.
    /// </summary>
    public bool IsOverridden(PacEntry entry, out PacEntry winner)
    {
        if (TryResolve(entry.Name, out winner) && !ReferenceEquals(winner, entry))
        {
            return true;
        }

        winner = null!;
        return false;
    }

    /// <summary>
    /// Reads "game://Archive/name", a bare name (resolved like the game), or a path relative to
    /// the game folder for loose files. Returns null when nothing matches.
    /// </summary>
    public byte[]? ReadFile(string path)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (path.StartsWith(Scheme, StringComparison.OrdinalIgnoreCase))
        {
            return TryGetFile(path, out PacEntry qualified) ? qualified.ReadAllBytes() : null;
        }

        string name = path.Replace('\\', '/');
        string leaf = name[(name.LastIndexOf('/') + 1)..];
        if (TryResolve(leaf, out PacEntry entry))
        {
            return entry.ReadAllBytes();
        }

        string loose = Path.Combine(GameDirectory, name.Replace('/', Path.DirectorySeparatorChar));
        return File.Exists(loose) ? File.ReadAllBytes(loose) : null;
    }

    /// <summary>Splits "game://System/movie04.png" into "System" and "movie04.png".</summary>
    public static bool TrySplitQualified(string qualifiedPath, out string archiveName,
        out string name)
    {
        archiveName = string.Empty;
        name = string.Empty;

        if (!qualifiedPath.StartsWith(Scheme, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        string rest = qualifiedPath[Scheme.Length..].Replace('\\', '/');
        int slash = rest.IndexOf('/');
        if (slash <= 0 || slash == rest.Length - 1)
        {
            return false;
        }

        archiveName = rest[..slash];
        name = rest[(slash + 1)..];
        return true;
    }

    public static bool HasArchives(string directory)
    {
        if (!Directory.Exists(directory))
        {
            return false;
        }

        foreach (string unused in FindPacFiles(directory, null))
        {
            return true;
        }

        return false;
    }

    public static IEnumerable<string> ProbePaths(string? repositoryRoot = null)
    {
        if (repositoryRoot is not null)
        {
            yield return Path.Combine(repositoryRoot, "maji_path.cfg");
        }

        yield return @"C:\Program Files (x86)\MinatoSoft\Majikoi S";
        yield return @"C:\Program Files\MinatoSoft\Majikoi S";
    }

    public static string? AutoDetect(string? repositoryRoot = null)
    {
        foreach (string candidate in ProbePaths(repositoryRoot))
        {
            string directory = candidate;

            if (candidate.EndsWith(".cfg", StringComparison.OrdinalIgnoreCase))
            {
                if (!File.Exists(candidate))
                {
                    continue;
                }

                try
                {
                    directory = File.ReadAllText(candidate).Trim();
                }
                catch (Exception)
                {
                    continue;
                }

                if (directory.Length == 0)
                {
                    continue;
                }
            }

            if (HasArchives(directory))
            {
                return directory;
            }
        }

        return null;
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        foreach (PacArchive archive in _archives)
        {
            archive.Dispose();
        }

        _archives.Clear();
        _searchList.Clear();
        _byName.Clear();
    }

    private static int Rank(string archiveName)
    {
        // The sequels' own archives carry a number (A-2: System2, Stand2, ...; A-3: System3, ...)
        // and come before the lower ones of the same name, the plain A-1 one last (A-3's
        // packlist.dat: System5, System4, System3, System2, System, Script5, ...).
        int index = Array.FindIndex(SearchOrder,
            n => string.Equals(n, archiveName, StringComparison.OrdinalIgnoreCase));
        if (index >= 0)
        {
            return index * 10 + 9;
        }

        char last = archiveName.Length > 1 ? archiveName[^1] : ' ';
        if (last >= '2' && last <= '9')
        {
            string baseName = archiveName[..^1];
            index = Array.FindIndex(SearchOrder,
                n => string.Equals(n, baseName, StringComparison.OrdinalIgnoreCase));
            if (index >= 0 && !baseName.StartsWith("Update", StringComparison.OrdinalIgnoreCase))
            {
                return index * 10 + (9 - (last - '0'));
            }
        }

        return SearchOrder.Length * 10 + 9;
    }

    /// <summary>The game keeps its archives next to the exe, so only the top folder is searched.</summary>
    private static IEnumerable<string> FindPacFiles(string directory, List<string>? warnings)
    {
        IEnumerable<string> candidates;
        try
        {
            candidates = Directory.EnumerateFiles(directory, "*", SearchOption.TopDirectoryOnly);
        }
        catch (Exception exception)
        {
            warnings?.Add(directory + ": " + exception.Message);
            yield break;
        }

        foreach (string path in candidates)
        {
            if (path.EndsWith(".pac", StringComparison.OrdinalIgnoreCase))
            {
                yield return path;
            }
        }
    }
}
