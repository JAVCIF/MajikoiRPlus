using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using MajikoiRPlus.Game;
using Nexas.Formats;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private const int OgSaveVersion = 100;
    private const int OgGlobalFlags = 1352, OgSeenVisuals = 1354, OgHeardBgm = 1356, OgReplays = 1358, OgEvents = 1360;

    private static readonly int[] OgArrayBlocks = { -1, OgGlobalFlags, OgHeardBgm, OgSeenVisuals, OgReplays, -1, -1, -1, OgEvents, -1 };

    private readonly Dictionary<string, int> _ogScriptLengths = new(StringComparer.OrdinalIgnoreCase);

    private string? OriginalSaveFolder()
    {
        if (!_originalGame && !SFormatGame)
        {
            return null;
        }

        string? folder = GameIdentity.OriginalSaveDirectory(CurrentGameId) ?? GameSaveDirectory() ??
                         (Godot.OS.HasFeature("mobile") ? AppSaveFolder(CurrentGameId) : null);
        if (folder == null)
        {
            return null;
        }

        string inner = Nexas.Pac.GamePath.Resolve(folder, "Save");
        return Directory.Exists(inner) && File.Exists(Nexas.Pac.GamePath.Resolve(inner, "Config.dat")) ? inner : folder;
    }

    private string? GameSaveDirectory() => GameSaveDirectory(_game?.SystemTable);

    public static string SaveFolderFor(GameId game, string? gameDirectory)
    {
        string? folder = GameIdentity.OriginalSaveDirectory(game);
        if (folder == null && gameDirectory != null && !Godot.OS.HasFeature("mobile"))
        {
            try
            {
                using GameData? data = GameData.Open(null, gameDirectory);
                folder = GameSaveDirectory(data?.SystemTable);
            }
            catch (Exception)
            {
                folder = null;
            }
        }

        if (folder != null)
        {
            string inner = Nexas.Pac.GamePath.Resolve(folder, "Save");
            return Directory.Exists(inner) && File.Exists(Nexas.Pac.GamePath.Resolve(inner, "Config.dat")) ? inner : folder;
        }

        return AppSaveFolder(game);
    }

    public static string AppSaveFolder(GameId game)
    {
        string own = game switch
        {
            GameId.Original => "user://original/Save",
            >= GameId.DramaCd1 and <= GameId.DramaCd5 => $"user://dramacd{game - GameId.DramaCd1 + 1}/Save",
            GameId.Plus => "user://plus/Save",
            GameId.Spark => "user://spark/Save",
            GameId.A5 => "user://a5/Save",
            GameId.A4 => "user://a4/Save",
            GameId.A3 => "user://a3/Save",
            GameId.A2 => "user://a2/Save",
            GameId.A1 => "user://a1/Save",
            _ => "user://s/Save",
        };
        return Godot.ProjectSettings.GlobalizePath(own);
    }

    private static string? GameSaveDirectory(DatTable? systemTable)
    {
        if (Godot.OS.HasFeature("mobile") || systemTable is not DatTable table || table.Rows.Count == 0 ||
            SaveFolderName(table.Rows[0]) is not string name)
        {
            return null;
        }

        string documents = System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments);
        if (documents.Length == 0)
        {
            return null;
        }

        string relative = name.Replace('\\', Path.DirectorySeparatorChar).TrimEnd(Path.DirectorySeparatorChar);
        string unicode = Path.Combine(documents, relative);
        string? ansi = AnsiFolderName(relative) is string legacy ? Path.Combine(documents, legacy) : null;
        foreach (string? folder in new[] { unicode, ansi })
        {
            if (folder != null && Directory.Exists(folder))
            {
                return Nexas.Pac.GamePath.Resolve(folder, "Save");
            }
        }

        return OperatingSystem.IsWindows() ? Path.Combine(ansi ?? unicode, "Save") : null;
    }

    private static string? SaveFolderName(object[] row)
    {
        for (int i = 6; i < Math.Min(row.Length, 16); i++)
        {
            if (row[i] is string { Length: > 0 } text && text.Contains('\\'))
            {
                return text;
            }
        }

        return row.Length > 6 && row[6] is string { Length: > 0 } title ? title : null;
    }

    private static string? AnsiFolderName(string name)
    {
        if (!OperatingSystem.IsWindows())
        {
            return null;
        }

        int codePage = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ANSICodePage;
        if (codePage == 932 || codePage <= 0)
        {
            return null;
        }

        byte[] bytes = ShiftJis.Instance.GetBytes(name);
        System.Text.Encoding ansi;
        try
        {
            ansi = System.Text.Encoding.GetEncoding(codePage, System.Text.EncoderFallback.ExceptionFallback,
                System.Text.DecoderFallback.ExceptionFallback);
        }
        catch (Exception)
        {
            return null;
        }

        if (!ansi.IsSingleByte)
        {
            return ansi.GetString(bytes);
        }

        var text = new System.Text.StringBuilder(bytes.Length);
        foreach (byte b in bytes)
        {
            try
            {
                text.Append(ansi.GetString(new[] { b }));
            }
            catch (System.Text.DecoderFallbackException)
            {
                text.Append((char)b);
            }
        }

        string result = text.ToString();
        return result == name || result.IndexOfAny(new[] { '|', ':', '*', '?', '"', '<', '>' }) >= 0 ? null : result;
    }

    private static byte[] Inflate(byte[] data, int at, int length)
    {
        using var input = new MemoryStream(data, at, length);
        using var zlib = new ZLibStream(input, CompressionMode.Decompress);
        using var output = new MemoryStream();
        zlib.CopyTo(output);
        return output.ToArray();
    }

    private static byte[] Deflate(byte[] data)
    {
        using var output = new MemoryStream();
        using (var zlib = new ZLibStream(output, CompressionLevel.Optimal, leaveOpen: true))
        {
            zlib.Write(data, 0, data.Length);
        }

        return output.ToArray();
    }

    private static List<byte[]>? ReadOgConfig(string path)
    {
        if (!File.Exists(path))
        {
            return null;
        }

        byte[] data = File.ReadAllBytes(path);
        if (data.Length < 4 || BitConverter.ToInt32(data, 0) != OgSaveVersion)
        {
            return null;
        }

        var blocks = new List<byte[]>();
        int p = 4;
        while (p + 8 <= data.Length)
        {
            int raw = BitConverter.ToInt32(data, p);
            int packed = BitConverter.ToInt32(data, p + 4);
            p += 8;
            if (packed < 0 || p + packed > data.Length)
            {
                return null;
            }

            byte[] block = Inflate(data, p, packed);
            if (block.Length != raw)
            {
                return null;
            }

            blocks.Add(block);
            p += packed;
        }

        return blocks;
    }

    private static void WriteOgConfig(string path, List<byte[]> blocks)
    {
        using var output = new MemoryStream();
        output.Write(BitConverter.GetBytes(OgSaveVersion));
        foreach (byte[] block in blocks)
        {
            byte[] packed = Deflate(block);
            output.Write(BitConverter.GetBytes(block.Length));
            output.Write(BitConverter.GetBytes(packed.Length));
            output.Write(packed);
        }

        WriteAtomically(path, output.ToArray());
    }

    private sealed class OgScriptEntry
    {
        public string Name = "";
        public byte[] Executed = Array.Empty<byte>();
        public byte[] Choices = Array.Empty<byte>();
    }

    private static List<OgScriptEntry>? ReadOgScripts(string path)
    {
        if (!File.Exists(path))
        {
            return null;
        }

        byte[] data = File.ReadAllBytes(path);
        if (data.Length < 4 || BitConverter.ToInt32(data, 0) != OgSaveVersion)
        {
            return null;
        }

        var entries = new List<OgScriptEntry>();
        int p = 4;
        byte[] Blob()
        {
            int raw = BitConverter.ToInt32(data, p);
            p += 4;
            if (raw == 0)
            {
                return Array.Empty<byte>();
            }

            int packed = BitConverter.ToInt32(data, p);
            p += 4;
            byte[] blob = Inflate(data, p, packed);
            p += packed;
            return blob;
        }

        while (p < data.Length)
        {
            int end = Array.IndexOf(data, (byte)0, p);
            if (end < 0)
            {
                break;
            }

            var entry = new OgScriptEntry { Name = ShiftJis.Instance.GetString(data, p, end - p) };
            p = end + 1;
            entry.Executed = Blob();
            entry.Choices = Blob();
            entries.Add(entry);
        }

        return entries;
    }

    private static void WriteOgScripts(string path, List<OgScriptEntry> entries)
    {
        using var output = new MemoryStream();
        output.Write(BitConverter.GetBytes(OgSaveVersion));
        void Blob(byte[] blob)
        {
            output.Write(BitConverter.GetBytes(blob.Length));
            if (blob.Length == 0)
            {
                return;
            }

            byte[] packed = Deflate(blob);
            output.Write(BitConverter.GetBytes(packed.Length));
            output.Write(packed);
        }

        foreach (OgScriptEntry entry in entries)
        {
            output.Write(ShiftJis.Instance.GetBytes(entry.Name));
            output.WriteByte(0);
            Blob(entry.Executed);
            Blob(entry.Choices);
        }

        WriteAtomically(path, output.ToArray());
    }

    private static void WriteAtomically(string path, byte[] bytes)
    {
        string backup = path + ".before-remake";
        if (File.Exists(path) && !File.Exists(backup))
        {
            File.Copy(path, backup);
        }

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string temp = path + ".tmp";
        File.WriteAllBytes(temp, bytes);
        File.Move(temp, path, true);
    }

    private static int OgInt(byte[] block, int index) =>
        index * 4 + 4 <= block.Length ? BitConverter.ToInt32(block, index * 4) : 0;

    private static void SetOgInt(byte[] block, int index, int value)
    {
        if (index * 4 + 4 <= block.Length)
        {
            BitConverter.TryWriteBytes(block.AsSpan(index * 4), value);
        }
    }

    private readonly Dictionary<string, Dictionary<int, int>> _originalMessagePositions = new(StringComparer.OrdinalIgnoreCase);

    private Dictionary<int, int> OriginalMessagePositions(string name)
    {
        if (_originalMessagePositions.TryGetValue(name, out var positions)) return positions;
        positions = new Dictionary<int, int>();
        if (_game?.LoadScript(name) is { } script)
        {
            foreach (var line in OriginalScripts.Messages(script)) positions[line.Ip] = line.Checkpoint;
        }
        _originalMessagePositions[name] = positions;
        return positions;
    }

    private void ImportOriginalProgress()
    {
        string? folder = OriginalSaveFolder();
        if (folder == null || _game == null)
        {
            return;
        }

        try
        {
            List<byte[]>? blocks = ReadOgConfig(Nexas.Pac.GamePath.Resolve(folder, "Config.dat"));
            if (blocks != null)
            {
                for (int b = 0; b < blocks.Count && b < OgArrayBlocks.Length; b++)
                {
                    int setter = OgArrayBlocks[b];
                    if (setter < 0)
                    {
                        continue;
                    }

                    for (int i = 0; i < blocks[b].Length / 4; i++)
                    {
                        int value = OgInt(blocks[b], i);
                        if (value != 0 && ScriptArray(setter, i) == 0)
                        {
                            SetScriptArray(setter, i, value);
                        }
                    }
                }

                if (blocks.Count > 3)
                {
                    for (int i = 0; i < blocks[3].Length / 4; i++)
                    {
                        if (OgInt(blocks[3], i) != 0 && _game.VisualRow(i) is object[] row &&
                            ((row[9] as string) is { Length: > 0 } overlay ? overlay : row[8] as string) is { Length: > 0 } top)
                        {
                            _system.SeenImages.Add(top.ToLowerInvariant());
                        }
                    }
                }

                if (blocks.Count > 2)
                {
                    for (int i = 0; i < blocks[2].Length / 4; i++)
                    {
                        if (OgInt(blocks[2], i) != 0)
                        {
                            _system.HeardBgm.Add(i);
                        }
                    }
                }

                if (blocks.Count > 8 && _game.Events is DatTable events)
                {
                    for (int i = 0; i < blocks[8].Length / 4 && i < events.Rows.Count; i++)
                    {
                        if (OgInt(blocks[8], i) != 0 && events.Rows[i].Length > 4 && events.Rows[i][4] is string { Length: > 0 } script)
                        {
                            _system.PlayedScripts.Add(script.ToLowerInvariant());
                        }
                    }
                }
            }

            List<OgScriptEntry>? scripts = ReadOgScripts(Nexas.Pac.GamePath.Resolve(folder, "Script.dat"));
            if (scripts != null)
            {
                foreach (OgScriptEntry entry in scripts)
                {
                    int length = entry.Executed.Length;
                    OriginalEdition source = OriginalScripts.EditionOf(entry.Name, length);
                    bool convert = source != OriginalEdition.Unknown && source != _game.Edition;
                    if (_game.Edition != OriginalEdition.Unknown && OriginalScripts.IsCheckpointTable(entry.Name, length))
                    {
                        foreach (var (ip, checkpoint) in OriginalMessagePositions(entry.Name))
                        {
                            int index = convert ? OriginalScripts.Translate(entry.Name, checkpoint, source, true) : checkpoint;
                            if ((uint)index < length && entry.Executed[index] != 0) _system.Read.Add($"{entry.Name}:{ip}");
                        }
                        continue;
                    }
                    for (int i = 0; i < length; i++)
                    {
                        if (entry.Executed[i] == 0) continue;
                        int ip = convert ? OriginalScripts.Translate(entry.Name, i, _game.Edition) : i;
                        if (ip >= 0) _system.Read.Add($"{entry.Name}:{ip}");
                    }
                }
            }

            MarkSystemDirty();
            Trace($"## original saves: imported progress from {folder}");
        }
        catch (Exception exception)
        {
            Log("Couldn't read the original game's saves: " + exception.Message);
        }
    }

    private void ExportOriginalProgress()
    {
        string? folder = OriginalSaveFolder();
        if (folder == null || _game == null)
        {
            return;
        }

        try
        {
            string configPath = Nexas.Pac.GamePath.Resolve(folder, "Config.dat");
            List<byte[]>? blocks = ReadOgConfig(configPath);
            if (blocks != null)
            {
                for (int b = 0; b < blocks.Count && b < OgArrayBlocks.Length; b++)
                {
                    int setter = OgArrayBlocks[b];
                    if (setter < 0)
                    {
                        continue;
                    }

                    for (int i = 0; i < blocks[b].Length / 4; i++)
                    {
                        int value = ScriptArray(setter, i);
                        if (value != 0)
                        {
                            SetOgInt(blocks[b], i, value);
                        }
                    }
                }

                if (blocks.Count > 3)
                {
                    for (int i = 0; i < blocks[3].Length / 4; i++)
                    {
                        if (VisualSeen(i))
                        {
                            SetOgInt(blocks[3], i, 1);
                        }
                    }
                }

                if (blocks.Count > 2)
                {
                    foreach (int bgm in _system.HeardBgm)
                    {
                        if (bgm >= 0 && bgm < blocks[2].Length / 4)
                        {
                            SetOgInt(blocks[2], bgm, 1);
                        }
                    }
                }

                if (blocks.Count > 8 && _game.Events is DatTable events)
                {
                    for (int i = 0; i < blocks[8].Length / 4 && i < events.Rows.Count; i++)
                    {
                        if (events.Rows[i].Length > 4 && events.Rows[i][4] is string { Length: > 0 } script &&
                            _system.PlayedScripts.Contains(script.ToLowerInvariant()))
                        {
                            SetOgInt(blocks[8], i, 1);
                        }
                    }
                }

                WriteOgConfig(configPath, blocks);
            }

            string scriptPath = Nexas.Pac.GamePath.Resolve(folder, "Script.dat");
            List<OgScriptEntry> scripts = ReadOgScripts(scriptPath) ?? new List<OgScriptEntry>();
            var byName = new Dictionary<string, OgScriptEntry>(StringComparer.OrdinalIgnoreCase);
            foreach (OgScriptEntry entry in scripts)
            {
                byName[entry.Name] = entry;
            }

            foreach (string key in _system.Read)
            {
                int colon = key.LastIndexOf(':');
                if (colon <= 0 || !int.TryParse(key.AsSpan(colon + 1), out int ip) || ip < 0)
                {
                    continue;
                }

                string name = key[..colon];
                if (!byName.TryGetValue(name, out OgScriptEntry? entry))
                {
                    if (!_ogScriptLengths.TryGetValue(name, out int count))
                    {
                        count = _game.Edition == OriginalEdition.Unknown ? 0 : OriginalScripts.CheckpointCount(name, _game.Edition);
                        if (count == 0) count = _game.LoadScript(name)?.InstructionCount ?? 0;
                        _ogScriptLengths[name] = count;
                    }

                    if (count == 0)
                    {
                        continue;
                    }

                    entry = new OgScriptEntry { Name = name, Executed = new byte[count] };
                    byName[name] = entry;
                    scripts.Add(entry);
                }

                if (_game.Edition != OriginalEdition.Unknown)
                {
                    bool checkpoints = OriginalScripts.IsCheckpointTable(name, entry.Executed.Length);
                    if (checkpoints && !OriginalMessagePositions(name).TryGetValue(ip, out ip)) continue;
                    OriginalEdition target = OriginalScripts.EditionOf(name, entry.Executed.Length);
                    if (target != _game.Edition) ip = OriginalScripts.Translate(name, ip, target, checkpoints);
                }
                if ((uint)ip < entry.Executed.Length) entry.Executed[ip] = 1;
            }

            WriteOgScripts(scriptPath, scripts);
        }
        catch (Exception exception)
        {
            Log("Couldn't write the original game's saves: " + exception.Message);
        }
    }
}
