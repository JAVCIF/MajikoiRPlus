using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using Nexas.Formats;

namespace MajiRemake.Ryouken;

public sealed class RyoukenData
{
    public const string Title = "真剣で私に恋しなさい！Ａ猟犬ルートアフター";
    public const string Portrait = "st/001M/S001_1AA1AA_000_M.tlg";
    private const uint Mask = 0x8b6a4e5f;
    private readonly record struct Entry(string File, ulong Hash, byte Flags, uint Offset, uint Size, uint Raw);
    private readonly Dictionary<ulong, Entry> _files = new();
    private readonly string _directory;

    public RyoukenData(string directory, bool portraitOnly = false)
    {
        _directory = directory;
        for (int i = 0; i < (portraitOnly ? 1 : 3); i++)
            foreach (var e in Index($"arc{i}.dat")) _files.TryAdd(e.Hash, e);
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

    private IEnumerable<Entry> Index(string name)
    {
        string file = Path.Combine(_directory, name);
        using var reader = new BinaryReader(File.OpenRead(file));
        if (reader.ReadUInt32() != 0x31564341) throw new InvalidDataException(name);
        uint count = reader.ReadUInt32() ^ Mask;
        if (count > 100000 || count * 21L + 8 > reader.BaseStream.Length) throw new InvalidDataException(name);
        for (int i = 0; i < count; i++)
        {
            ulong hash = reader.ReadUInt64();
            uint key = (uint)hash;
            yield return new Entry(file, hash, (byte)(reader.ReadByte() ^ key),
                reader.ReadUInt32() ^ key ^ Mask, reader.ReadUInt32() ^ key, reader.ReadUInt32() ^ key);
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
        byte[] name = ShiftJis.Instance.GetBytes(path);
        if (name.Length == 0 || !_files.TryGetValue(Checksum(name), out var e)) return null;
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
        uint title = (uint)Checksum(ShiftJis.Instance.GetBytes(Title));
        foreach (var e in Index("script.dat"))
        {
            if (e.Flags != 6 || e.Raw > 4 << 20) throw new InvalidDataException("script.dat");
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
