using System;
using System.IO;
using System.Linq;
using System.Text;

namespace Nexas.Pac;

public static class GamePath
{
    public static readonly EnumerationOptions AnyCase = new()
    {
        MatchCasing = MatchCasing.CaseInsensitive,
        RecurseSubdirectories = false,
    };

    public static string Resolve(string directory, params string[] parts)
    {
        string direct = Path.Combine(new[] { directory }.Concat(parts).ToArray());
        if (OperatingSystem.IsWindows() || File.Exists(direct) || Directory.Exists(direct))
        {
            return direct;
        }

        string current = directory;
        foreach (string part in parts.SelectMany(p => p.Split('/', '\\')).Where(p => p.Length > 0))
        {
            string next = Path.Combine(current, part);
            if (!File.Exists(next) && !Directory.Exists(next))
            {
                if (!Directory.Exists(current))
                {
                    return direct;
                }

                string wanted = part.Normalize(NormalizationForm.FormC);
                string? match = Directory.EnumerateFileSystemEntries(current)
                    .FirstOrDefault(entry => string.Equals(Path.GetFileName(entry).Normalize(NormalizationForm.FormC), wanted,
                        StringComparison.OrdinalIgnoreCase));
                if (match == null)
                {
                    return direct;
                }

                next = match;
            }

            current = next;
        }

        return current;
    }

    public static bool Exists(string directory, params string[] parts) => File.Exists(Resolve(directory, parts));
}
