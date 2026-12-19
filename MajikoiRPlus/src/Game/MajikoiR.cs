using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Godot;
using Nexas.Pac;

namespace MajikoiRPlus.Game;

public sealed class MajikoiR
{
    const int Sector = 2048;
    const int RecordSize = 96;
    const int MaxImageBytes = 32 * 1024 * 1024;
    readonly record struct Region(string Path, long Offset, long Length)
    {
        public byte[] Read(int limit)
        {
            if (Length <= 0 || Length > limit) throw new InvalidDataException("Invalid Majikoi R file length");
            using var stream = File.OpenRead(Path);
            if (Offset < 0 || Offset > stream.Length - Length) throw new InvalidDataException("Truncated Majikoi R data");
            stream.Position = Offset;
            byte[] bytes = new byte[(int)Length];
            stream.ReadExactly(bytes);
            return bytes;
        }
    }

    static bool IsPng(Region file) => file.Length >= 8 &&
        (file with { Length = 8 }).Read(8).AsSpan().SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });

    readonly Dictionary<string, Region> pictures = new(StringComparer.OrdinalIgnoreCase);
    public string ArtPath { get; }

    public static MajikoiR? Open(string? path)
    {
        if (string.IsNullOrEmpty(path)) return null;
        try { return new MajikoiR(path); }
        catch (Exception e) when (e is IOException or InvalidDataException or UnauthorizedAccessException or OverflowException)
        {
            return null;
        }
    }

    MajikoiR(string path)
    {
        var iso = File.Exists(path) ? DiscFiles(path) : null;
        Region Locate(string name)
        {
            if (iso != null)
                return iso.TryGetValue(name, out var file) ? file : throw new InvalidDataException(name);
            string full = GamePath.Resolve(path, name);
            return new Region(full, 0, new FileInfo(full).Length);
        }

        Region data = Locate("DATA15.BIN");
        ArtPath = data.Path;
        Index(Locate("LIST15.BIN"), data, false);
        if (!pictures.TryGetValue("MahjongTitle.png", out var title) || !IsPng(title) || !pictures.ContainsKey("KT_Title.png")
            || !pictures.ContainsKey("MahjongHai.png") || !pictures.ContainsKey("KT_PlayField.gtf"))
            throw new InvalidDataException("Missing Majikoi R minigames");
        Index(Locate("LIST16.BIN"), Locate("DATA16.BIN"), true);
        if (!pictures.TryGetValue("S23_KOYU_0_00A_03_00_L.png", out var portrait) || !IsPng(portrait))
            throw new InvalidDataException("Missing Majikoi R portraits");
    }

    static Dictionary<string, Region> DiscFiles(string path)
    {
        byte[] header = new Region(path, 16 * Sector, Sector).Read(Sector);
        if (header[0] != 1 || !header.AsSpan(1, 5).SequenceEqual("CD001"u8))
            throw new InvalidDataException("Expected an ISO 9660 volume");
        Region Record(ReadOnlySpan<byte> record) => new(path,
            (long)BinaryPrimitives.ReadUInt32LittleEndian(record[2..]) * Sector,
            BinaryPrimitives.ReadUInt32LittleEndian(record[10..]));

        Region folder = Record(header.AsSpan(156));
        var files = new Dictionary<string, Region>(StringComparer.OrdinalIgnoreCase);
        foreach (string part in new[] { "PS3_GAME", "USRDIR", "DATA", "" })
        {
            byte[] directory = folder.Read(4 * 1024 * 1024);
            files.Clear();
            for (int pos = 0; pos < directory.Length;)
            {
                int length = directory[pos];
                if (length == 0)
                {
                    pos += Sector - pos % Sector;
                    continue;
                }
                if (length < 34 || length > directory.Length - pos || directory[pos + 32] > length - 33)
                    throw new InvalidDataException("Invalid ISO directory");
                var record = directory.AsSpan(pos, length);
                pos += length;
                string name = Encoding.ASCII.GetString(record.Slice(33, record[32])).Split(';')[0];
                if (part != "" && !name.Equals(part, StringComparison.OrdinalIgnoreCase)) continue;
                if (part == "" && name.ToUpperInvariant() is not ("LIST15.BIN" or "DATA15.BIN" or "LIST16.BIN" or "DATA16.BIN")) continue;
                Region file = Record(record);
                if (files.TryGetValue(name, out var previous))
                {
                    if (previous.Offset + previous.Length != file.Offset)
                        throw new InvalidDataException("Non-contiguous ISO file");
                    file = previous with { Length = previous.Length + file.Length };
                }
                files[name] = file;
            }
            if (part != "" && !files.TryGetValue(part, out folder)) throw new InvalidDataException(part);
        }
        return files;
    }

    void Index(Region list, Region data, bool portraits)
    {
        byte[] records = list.Read(4 * 1024 * 1024);
        if (records.Length % RecordSize != 0 || data.Offset > new FileInfo(data.Path).Length - data.Length)
            throw new InvalidDataException("Invalid Majikoi R archive");
        for (int i = 0; i < records.Length; i += RecordSize)
        {
            var record = records.AsSpan(i, RecordSize);
            var name = record[32..];
            int end = name.IndexOf((byte)0);
            if (end >= 0) name = name[..end];
            if (portraits && !name.EndsWith("_L.png"u8) && !name.EndsWith("_N.png"u8)) continue;
            long size = BinaryPrimitives.ReadInt64BigEndian(record);
            long offset = BinaryPrimitives.ReadInt64BigEndian(record[16..]);
            if (size <= 0 || size > MaxImageBytes || offset < 0 || offset > data.Length - size)
                throw new InvalidDataException("Invalid Majikoi R image range");
            pictures[Encoding.ASCII.GetString(name)] = new Region(data.Path, data.Offset + offset, size);
        }
    }

    public Image? Picture(string file, PacArchive? translation = null)
    {
        string stem = Path.GetFileNameWithoutExtension(file);
        if (translation != null && translation.TryGetEntry(stem + "_en.png", out var entry))
        {
            var translated = new Image();
            if (translated.LoadPngFromBuffer(entry.ReadAllBytes()) == Error.Ok) return translated;
            translated.Dispose();
        }
        if (stem == "KT_PadGlyphs")
        {
            using var parts = Read("KT_ConfigParts.png");
            if (parts == null) return null;
            var glyphs = Image.CreateEmpty(72, 36, false, parts.GetFormat());
            glyphs.BlitRect(parts, new Rect2I(781, 7, 36, 36), Vector2I.Zero);
            glyphs.BlitRect(parts, new Rect2I(825, 66, 36, 36), new Vector2I(36, 0));
            for (int y = 0; y < 36; y++)
            for (int x = 0; x < 72; x++)
            {
                float distance = new Vector2(x % 36 - 17.5f, y - 17.5f).Length();
                glyphs.SetPixel(x, y, new Color(glyphs.GetPixel(x, y), Mathf.Clamp(15.3f - distance, 0, 1)));
            }
            return glyphs;
        }

        var image = Read(Path.GetFileName(file)) ?? Read(stem + (file.EndsWith(".gtf", StringComparison.OrdinalIgnoreCase) ? ".png" : ".gtf"));
        if (image != null && stem == "KT_ConfigParts")
        {
            image.FillRect(new Rect2I(784, 10, 31, 31), new Color("e24c05"));
            image.FillRect(new Rect2I(828, 69, 31, 31), new Color("e24c05"));
        }
        return image;
    }

    Image? Read(string name)
    {
        if (!pictures.TryGetValue(name, out var region)) return null;
        byte[] bytes = region.Read(MaxImageBytes);
        if (name.EndsWith(".gtf", StringComparison.OrdinalIgnoreCase)) return DecodeGtf(bytes);
        var image = new Image();
        if (image.LoadPngFromBuffer(bytes) == Error.Ok) return image;
        image.Dispose();
        return null;
    }

    static Image? DecodeGtf(ReadOnlySpan<byte> data)
    {
        if (data.Length < 48 || data[24] is not (0x86 or 0xa6 or 0xa8)) return null;
        int offset = BinaryPrimitives.ReadInt32BigEndian(data[16..]);
        int width = BinaryPrimitives.ReadUInt16BigEndian(data[32..]);
        int height = BinaryPrimitives.ReadUInt16BigEndian(data[34..]);
        bool dxt5 = data[24] == 0xa8;
        if (width is 0 or > 4096 || height is 0 or > 4096 || offset < 48) return null;
        int size = ((width + 3) / 4) * ((height + 3) / 4) * (dxt5 ? 16 : 8);
        if (offset > data.Length - size) return null;
        var image = Image.CreateFromData(width, height, false, dxt5 ? Image.Format.Dxt5 : Image.Format.Dxt1,
            data.Slice(offset, size).ToArray());
        if (image.Decompress() == Error.Ok) return image;
        image.Dispose();
        return null;
    }
}
