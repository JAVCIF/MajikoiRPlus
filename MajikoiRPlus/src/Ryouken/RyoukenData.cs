using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using Nexas.Formats;

namespace MajikoiRPlus.Ryouken;

public sealed class RyoukenData
{
    public const string Title = "真剣で私に恋しなさい！Ａ猟犬ルートアフター";
    public const string Portrait = "st/001M/S001_1AA1AA_000_M.tlg";
    public const string ShakadouTitle = "釈迦堂さんの純愛ロード";
    private const uint Mask = 0x8b6a4e5f, OldMask = 0x26aca46e;
    private readonly record struct Entry(string File, ulong Hash, byte Flags, uint Offset, uint Size, uint Raw);
    private readonly Dictionary<ulong, Entry> _files = new();
    private readonly string _directory;

    public string? Patch { get; }
    public bool Shakadou { get; }
    private readonly string? _patchArchive;

    public RyoukenData(string directory, bool portraitOnly = false, string? patch = null)
    {
        _directory = directory;
        Shakadou = Old(Path.Combine(directory, "arc0.dat"));
        if (!portraitOnly && patch != null && File.Exists(Path.Combine(patch, "arc3.dat")))
        {
            Patch = patch;
            _patchArchive = Path.Combine(patch, "arc3.dat");
            foreach (var e in Index(_patchArchive)) _files.TryAdd(e.Hash, e);
        }
        for (int i = 0; i < (portraitOnly || Shakadou ? 1 : 3); i++)
            foreach (var e in Index(Path.Combine(directory, $"arc{i}.dat"))) _files.TryAdd(e.Hash, e);
    }

    private static ulong Checksum(byte[] name)
    {
        ulong crc = ulong.MaxValue;
        foreach (byte b in name)
        {
            crc ^= (ulong)b << 56;
            for (int i = 0; i < 8; i++)
                crc = (crc << 1) ^ ((crc >> 63) * 0x42f0e1eba9ea3693UL);
        }
        return ~crc;
    }

    private static IEnumerable<Entry> Index(string file)
    {
        string name = Path.GetFileName(file);
        using var reader = new BinaryReader(File.OpenRead(file));
        uint first = reader.ReadUInt32();
        bool old = first != 0x31564341;
        uint count = old ? first ^ OldMask : reader.ReadUInt32() ^ Mask, mask = old ? 0 : Mask;
        if (count > 100000 || count * 21L + 8 > reader.BaseStream.Length) throw new InvalidDataException(name);
        for (int i = 0; i < count; i++)
        {
            ulong hash = reader.ReadUInt64();
            uint key = (uint)hash;
            yield return new Entry(file, hash, (byte)(reader.ReadByte() ^ key),
                reader.ReadUInt32() ^ key ^ mask, reader.ReadUInt32() ^ key, reader.ReadUInt32() ^ key);
        }
    }

    public static bool Old(string file)
    {
        using var stream = File.OpenRead(file);
        var head = new byte[4];
        return stream.ReadAtLeast(head, 4, false) == 4 && !head.AsSpan().SequenceEqual("ACV1"u8);
    }

    public static bool IsShakadou(string directory)
    {
        try
        {
            string script = Path.Combine(directory, "script.dat"), archive = Path.Combine(directory, "arc0.dat");
            if (!Old(script) || !Old(archive) || !new RyoukenData(directory, true)._files.ContainsKey(Checksum(ShiftJis.Instance.GetBytes("ev/EV_000_01_00.tlg")))) return false;
            foreach (string text in Scripts(script))
                if (text.Contains("*W1_0000_0")) return true;
            return false;
        }
        catch (Exception error) when (error is IOException or InvalidDataException)
        {
            return false;
        }
    }

    private static byte[] Bytes(Entry e, uint at, uint size)
    {
        using var stream = File.OpenRead(e.File);
        if (size > 128 << 20 || at + (long)size > stream.Length) throw new InvalidDataException(e.File);
        stream.Position = at;
        byte[] data = new byte[size];
        stream.ReadExactly(data);
        return data;
    }

    public byte[]? Read(string path)
    {
        if (Patch != null && !path.StartsWith("z/") && Raw("z/" + path, true) is byte[] english) return english;
        return Raw(path);
    }

    public byte[]? Original(string path) => Raw(path);

    private byte[]? Raw(string path, bool patchOnly = false)
    {
        byte[] name = ShiftJis.Instance.GetBytes(path);
        if (name.Length == 0 || !_files.TryGetValue(Checksum(name), out var e)) return null;
        if (patchOnly && e.File != _patchArchive) return null;
        byte[] data = Bytes(e, e.Offset ^ name[name.Length / 2], e.Size ^ name[name.Length / 4]);
        if ((e.Flags & 1) != 0)
        {
            int span = data.Length / name.Length;
            for (int i = 0; i < name.Length - 1; i++)
                for (int j = i * span; j < (i + 1) * span; j++) data[j] ^= name[i];
        }
        return data;
    }

    public IEnumerable<string> Scripts()
    {
        if (Patch != null && File.Exists(Path.Combine(Patch, "script2.dat")))
            foreach (var text in Scripts(Path.Combine(Patch, "script2.dat"))) yield return text;
        foreach (var text in Scripts(Path.Combine(_directory, "script.dat"))) yield return text;
    }

    public static IEnumerable<string> Scripts(string file)
    {
        bool old = Old(file);
        uint title = (uint)Checksum(ShiftJis.Instance.GetBytes(old ? ShakadouTitle : Title));
        foreach (var e in Index(file))
        {
            if ((e.Flags & (old ? 2 : 4)) == 0 || e.Raw > 4 << 20) throw new InvalidDataException(Path.GetFileName(file));
            var data = Bytes(e, e.Offset, e.Size);
            uint key = (uint)e.Hash ^ title;
            for (int i = 0; i + 4 <= data.Length; i += 4)
            {
                var word = data.AsSpan(i, 4);
                BinaryPrimitives.WriteUInt32LittleEndian(word, BinaryPrimitives.ReadUInt32LittleEndian(word) ^ key);
            }
            using var z = new ZLibStream(new MemoryStream(data), CompressionMode.Decompress);
            var text = new byte[e.Raw];
            int length = z.ReadAtLeast(text, text.Length, false);
            if (z.ReadByte() >= 0) throw new InvalidDataException("Script length");
            yield return ShiftJis.Instance.GetString(text, 0, length);
        }
    }
}
