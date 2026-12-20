using System;
using System.Collections.Generic;
using System.IO;

namespace Nexas.Pac;

public sealed class PacFileSystem : IDisposable
{
    public static readonly string[] SearchOrder =
    {
        "Update8", "Update7", "Update6", "Update5", "Update4", "Update3", "Update2", "Update1", "Update",
        "Config", "System", "Script", "Voice", "Stand", "Face", "Thumbnail", "Bgm", "Visual",
        "Se", "Movie", "Effect",
    };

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

    public IReadOnlyList<PacArchive> Archives => _searchList;

    public IReadOnlyList<PacArchive> ArchivesByName => _archives;

    public IReadOnlyList<string> Warnings { get; }

    public static PacFileSystem Mount(string gameDirectory) => Mount(gameDirectory, null, null);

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

    public bool TryGetFile(string qualifiedPath, out PacEntry entry)
    {
        entry = null!;
        return TrySplitQualified(qualifiedPath, out string archiveName, out string name) &&
               _byName.TryGetValue(archiveName, out PacArchive? archive) &&
               archive.TryGetEntry(name, out entry);
    }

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

    public bool IsOverridden(PacEntry entry, out PacEntry winner)
    {
        if (TryResolve(entry.Name, out winner) && !ReferenceEquals(winner, entry))
        {
            return true;
        }

        winner = null!;
        return false;
    }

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

        string loose = GamePath.Resolve(GameDirectory, name);
        return File.Exists(loose) ? File.ReadAllBytes(loose) : null;
    }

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
        int index = Array.FindIndex(SearchOrder,
            n => string.Equals(n, archiveName, StringComparison.OrdinalIgnoreCase));
        if (index >= 0)
        {
            return index * 10 + 9;
        }

        // Fork: .pac propio de cada juego de la Special Edition (まじこいA－N): justo después de
        // los Update, por delante de System/Script comunes.
        if (SpecialEditionGamePac(archiveName))
        {
            return Array.IndexOf(SearchOrder, "Config") * 10 + 8;
        }

        char last = archiveName.Length > 1 ? archiveName[^1] : ' ';
        // Fork: también Script1/Voice1 de la Special Edition (el 1 va detrás del 2..9).
        if (last >= '1' && last <= '9')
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

    private static bool SpecialEditionGamePac(string archiveName)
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
        return name.Length == 6 && name.StartsWith("まじこいA", StringComparison.OrdinalIgnoreCase) && name[5] is >= '1' and <= '5';
    }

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
