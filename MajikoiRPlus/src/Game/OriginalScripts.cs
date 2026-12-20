using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Linq;
using System.Text.Json;
using Nexas.Formats;
using Nexas.Pac;

namespace MajikoiRPlus.Game;

public enum OriginalEdition { Unknown, Unpatched, Patched }

internal static class OriginalScripts
{
    public static OriginalEdition Identify(string directory)
    {
        try
        {
            using var archive = PacArchive.Open(GamePath.Resolve(directory, "Script.pac"));
            return archive.TryGetEntry("ReplaySeen.bin", out var replay) ? Identify(replay) : OriginalEdition.Unknown;
        }
        catch (Exception)
        {
            return OriginalEdition.Unknown;
        }
    }

    public static OriginalEdition Identify(PacEntry replay)
    {
        if (replay.Size == 11187) return OriginalEdition.Unpatched;
        if (replay.Size == 1508059) return OriginalEdition.Patched;
        var script = new NexasScript();
        return script.Parse(replay.ReadAllBytes()) && script.Labels.Count >= 20
            ? OriginalEdition.Patched : OriginalEdition.Unknown;
    }

    private sealed record Positions(int[] Sizes, int[] Checkpoints, int[] Instructions);
    private static readonly Lazy<Dictionary<string, Positions>> Maps = new(ReadMaps);

    private static Dictionary<string, Positions> ReadMaps()
    {
        using var stream = typeof(OriginalScripts).Assembly.GetManifestResourceStream("OriginalPositions.json")!;
        using var doc = JsonDocument.Parse(stream);
        var maps = new Dictionary<string, Positions>(StringComparer.OrdinalIgnoreCase);
        static int[] Values(JsonElement array) => array.EnumerateArray().Select(v => v.GetInt32()).ToArray();
        foreach (var row in doc.RootElement.EnumerateObject())
        {
            maps.Add(row.Name, new Positions(Values(row.Value[0]), Values(row.Value[1]), Values(row.Value[2])));
        }
        return maps;
    }

    public static OriginalEdition EditionOf(string name, int size)
    {
        if (!Maps.Value.TryGetValue(name, out var map)) return OriginalEdition.Unknown;
        if (map.Sizes[0] == map.Sizes[1]) return OriginalEdition.Unknown;
        if (size == map.Sizes[0] || size == map.Sizes[2]) return OriginalEdition.Unpatched;
        if (size == map.Sizes[1] || size == map.Sizes[3]) return OriginalEdition.Patched;
        return OriginalEdition.Unknown;
    }

    public static bool IsCheckpointTable(string name, int size) =>
        Maps.Value.TryGetValue(name, out var map) && (size == map.Sizes[2] || size == map.Sizes[3]);

    public static int CheckpointCount(string name, OriginalEdition edition) =>
        Maps.Value.TryGetValue(name, out var map) ? map.Sizes[edition == OriginalEdition.Patched ? 3 : 2] : 0;

    public static IEnumerable<(int Checkpoint, int Ip, string Raw)> Messages(NexasScript script)
    {
        int[] code = script.Code;
        int checkpoint = -1;
        for (int i = 0; i < code.Length; i += 2)
        {
            if (code[i] == 29) checkpoint = code[i + 1];
            if (code[i] != 7 || (code[i + 1] & 65535) is not (345 or 346) || i < 4 || checkpoint < 0) continue;
            int index = code[i - 3];
            if ((uint)index < script.Strings.Count) yield return (checkpoint, i / 2, script.Strings[index]);
        }
    }

    private static readonly Regex Voice = new(@"@v([A-Za-z0-9_]+)", RegexOptions.Compiled);

    public static (int Checkpoint, int Ip, string Raw)? Locate(NexasScript script, string name, int checkpoint,
        string text, OriginalEdition source, OriginalEdition target)
    {
        int translated = Translate(name, checkpoint, target, true);
        string voice = Voice.Match(text).Value;
        bool switching = source != OriginalEdition.Unknown && source != target;
        (int Checkpoint, int Ip, string Raw)? other = null, unique = null;
        int matches = 0;
        foreach (var line in Messages(script))
        {
            bool candidate = line.Checkpoint == translated || (!switching && line.Checkpoint == checkpoint);
            if (!candidate && voice.Length == 0) continue;
            bool exact = line.Raw == text || (voice.Length == 0 && NexasScript.CleanText(line.Raw) == text);
            if (!exact && (voice.Length == 0 || Voice.Match(line.Raw).Value != voice)) continue;
            if (switching && line.Checkpoint == translated) return line;
            if (!switching && line.Checkpoint == checkpoint && exact) return line;
            if (line.Checkpoint == translated) other = line;
            if (voice.Length > 0)
            {
                unique = line;
                matches++;
            }
        }
        return other ?? (matches == 1 ? unique : null);
    }

    public static int Translate(string name, int value, OriginalEdition target, bool checkpoint = false)
    {
        if (target == OriginalEdition.Unknown || !Maps.Value.TryGetValue(name, out var map)) return value;
        if (map.Sizes[0] == map.Sizes[1]) return value;
        var ranges = checkpoint ? map.Checkpoints : map.Instructions;
        int from = target == OriginalEdition.Patched ? 0 : 1;
        int lo = 0, hi = ranges.Length / 3;
        while (lo < hi)
        {
            int mid = (lo + hi) / 2;
            int at = mid * 3;
            int delta = value - ranges[at + from];
            if (delta < 0) hi = mid;
            else if (delta >= ranges[at + 2]) lo = mid + 1;
            else return ranges[at + 1 - from] + delta;
        }
        return -1;
    }
}
