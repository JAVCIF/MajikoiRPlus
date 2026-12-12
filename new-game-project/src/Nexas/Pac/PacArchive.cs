using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace Nexas.Pac;

/// <summary>
/// A NeXAS (GIGA) .pac archive.
///
/// Layout:
///   "PAC" + one byte (0 in MinatoSoft's archives; fan patches' tools may write another, e.g.
///   Daybreak's Plus patch "PACu")  u32 file count  u32 pack type
///   file data …
///   file table, Huffman coded with every byte inverted
///   u32 size of the coded file table (last four bytes of the file)
///
/// Each table record is 0x4C bytes: a 0x40-byte Shift-JIS name, then u32 offset,
/// u32 unpacked size and u32 stored size.
///
/// Pack types seen in Majikoi S: 0 (stored as is, the .ogg archives) and 3 and 4 (every
/// file zlib compressed, even when the stored and unpacked sizes happen to match).
/// </summary>
public sealed class PacArchive : IDisposable
{
    public const int RecordSize = 0x4C;
    public const int NameSize = 0x40;
    private const int HeaderSize = 12;

    private static readonly Encoding ShiftJis;

    private readonly SafeFileHandle _handle;
    private readonly List<PacEntry> _entries;
    private readonly Dictionary<string, PacEntry> _byName;
    private bool _disposed;

    static PacArchive()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        ShiftJis = Encoding.GetEncoding(932);
    }

    private PacArchive(string path, SafeFileHandle handle, long length, int packType)
    {
        FilePath = path;
        Name = System.IO.Path.GetFileNameWithoutExtension(path);
        _handle = handle;
        Length = length;
        PackType = packType;
        _entries = new List<PacEntry>();
        _byName = new Dictionary<string, PacEntry>(StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>Archive name without extension, e.g. "Update2". Used as the root "Update2://".</summary>
    public string Name { get; }

    public string FilePath { get; }

    public long Length { get; }

    public int PackType { get; }

    public IReadOnlyList<PacEntry> Entries => _entries;

    public static bool LooksLikePac(string path)
    {
        try
        {
            using FileStream stream = File.OpenRead(path);
            Span<byte> magic = stackalloc byte[4];
            return stream.Read(magic) == 4 && magic[0] == (byte)'P' && magic[1] == (byte)'A' &&
                   magic[2] == (byte)'C';
        }
        catch (Exception)
        {
            return false;
        }
    }

    public static PacArchive Open(string path)
    {
        SafeFileHandle handle = File.OpenHandle(path, FileMode.Open, FileAccess.Read,
            FileShare.Read, FileOptions.RandomAccess);

        try
        {
            long length = RandomAccess.GetLength(handle);
            if (length < HeaderSize + 4)
            {
                throw new InvalidDataException("file is too small to be a PAC archive");
            }

            Span<byte> header = stackalloc byte[HeaderSize];
            ReadExactly(handle, header, 0);
            if (header[0] != (byte)'P' || header[1] != (byte)'A' || header[2] != (byte)'C')
            {
                throw new InvalidDataException("missing PAC signature");
            }

            int count = BinaryPrimitives.ReadInt32LittleEndian(header[4..]);
            int packType = BinaryPrimitives.ReadInt32LittleEndian(header[8..]);
            if (count < 0 || count > 1_000_000)
            {
                throw new InvalidDataException("implausible file count " + count);
            }

            var archive = new PacArchive(path, handle, length, packType);
            archive.ReadTable(count);
            return archive;
        }
        catch
        {
            handle.Dispose();
            throw;
        }
    }

    public bool TryGetEntry(string name, out PacEntry entry) =>
        _byName.TryGetValue(name, out entry!);

    /// <summary>Reads and unpacks one file.</summary>
    public byte[] Read(PacEntry entry)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (!ReferenceEquals(entry.Archive, this))
        {
            throw new ArgumentException("entry belongs to " + entry.Archive.Name, nameof(entry));
        }

        byte[] stored = new byte[entry.PackedSize];
        ReadExactly(_handle, stored, entry.Offset);
        return Unpack(entry, stored);
    }

    /// <summary>Reads the bytes exactly as stored, without unpacking.</summary>
    public byte[] ReadStored(PacEntry entry)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        byte[] stored = new byte[entry.PackedSize];
        ReadExactly(_handle, stored, entry.Offset);
        return stored;
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _handle.Dispose();
    }

    public override string ToString() => Name + ".pac";

    private void ReadTable(int count)
    {
        if (count == 0)
        {
            return;
        }

        Span<byte> tail = stackalloc byte[4];
        ReadExactly(_handle, tail, Length - 4);
        uint packedTableSize = BinaryPrimitives.ReadUInt32LittleEndian(tail);
        if (packedTableSize == 0 || packedTableSize > Length - HeaderSize - 4)
        {
            throw new InvalidDataException("file table size " + packedTableSize +
                " does not fit in the archive");
        }

        byte[] packed = new byte[packedTableSize];
        ReadExactly(_handle, packed, Length - 4 - packedTableSize);
        for (int i = 0; i < packed.Length; i++)
        {
            packed[i] = (byte)~packed[i];
        }

        byte[] table = PacHuffman.Decode(packed, count * RecordSize);

        for (int i = 0; i < count; i++)
        {
            ReadOnlySpan<byte> record = table.AsSpan(i * RecordSize, RecordSize);
            ReadOnlySpan<byte> rawName = record[..NameSize];
            int end = rawName.IndexOf((byte)0);
            string name = ShiftJis.GetString(end >= 0 ? rawName[..end] : rawName);

            uint offset = BinaryPrimitives.ReadUInt32LittleEndian(record[NameSize..]);
            uint size = BinaryPrimitives.ReadUInt32LittleEndian(record[(NameSize + 4)..]);
            uint packedSize = BinaryPrimitives.ReadUInt32LittleEndian(record[(NameSize + 8)..]);

            if ((long)offset + packedSize > Length)
            {
                throw new InvalidDataException(name + " points past the end of the archive");
            }

            var entry = new PacEntry(this, i, name, offset, size, packedSize);
            _entries.Add(entry);
            _byName.TryAdd(name, entry);
        }
    }

    private byte[] Unpack(PacEntry entry, byte[] stored)
    {
        switch (PackType)
        {
            case 0:
                return stored;

            case 3:
            case 4:
                if (IsZlib(stored))
                {
                    return Inflate(stored, (int)entry.Size);
                }

                if (stored.Length == entry.Size)
                {
                    return stored;
                }

                throw new InvalidDataException(entry.QualifiedPath + " is not zlib data");

            default:
                throw new NotSupportedException(Name + ".pac uses pack type " + PackType +
                    ", which is not supported yet");
        }
    }

    private static bool IsZlib(ReadOnlySpan<byte> data) =>
        data.Length >= 2 && (data[0] & 0x0F) == 8 && ((data[0] << 8) | data[1]) % 31 == 0;

    private static byte[] Inflate(byte[] stored, int size)
    {
        var output = new byte[size];
        using var input = new MemoryStream(stored, writable: false);
        using var zlib = new ZLibStream(input, CompressionMode.Decompress);

        int total = 0;
        while (total < size)
        {
            int read = zlib.Read(output, total, size - total);
            if (read == 0)
            {
                throw new InvalidDataException("zlib data ended after " + total + " of " +
                    size + " bytes");
            }

            total += read;
        }

        return output;
    }

    private static void ReadExactly(SafeFileHandle handle, Span<byte> buffer, long offset)
    {
        int total = 0;
        while (total < buffer.Length)
        {
            int read = RandomAccess.Read(handle, buffer[total..], offset + total);
            if (read == 0)
            {
                throw new EndOfStreamException("unexpected end of archive");
            }

            total += read;
        }
    }
}
