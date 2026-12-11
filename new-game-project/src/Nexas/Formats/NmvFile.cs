using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using Godot;

namespace Nexas.Formats;

/// <summary>
/// A NeXAS .nmv animation ("CWaveDecodeNMV" in the engine).
///
/// Layout:
///   u8 version (3)  u8 mode (0 = pictures only, 2 = pictures with Ogg Vorbis audio)
///   then chunks, each starting with a 4-byte tag:
///     "GraF"  u32 width, u32 height, u8 bytes per pixel, u32 size, data[size]   frame at 0 ms
///     "GraK"  u32 time in ms,                            u32 size, data[size]   later frames
///     "OggS"  a standard Ogg page (the audio track, interleaved)
///
/// Every frame is complete (no deltas). Its data is zlib; unpacked it is width × height
/// alpha bytes, stored bottom-up like a Windows DIB, followed by a top-down JPEG holding
/// the colour. Without an alpha plane the data is the JPEG alone.
/// </summary>
public sealed class NmvFile
{
    private const uint TagFull = 0x46617247; // "GraF"
    private const uint TagKey = 0x4B617247;  // "GraK"
    private const uint TagOgg = 0x5367674F;  // "OggS"

    private byte[] _bytes = Array.Empty<byte>();

    public sealed record FrameInfo(int Time, int Offset, int Size);

    public sealed record DecodedFrame(Image Color, Image? Alpha, byte[] Jpeg);

    public int Version { get; private set; }
    public int Mode { get; private set; }
    public int Width { get; private set; }
    public int Height { get; private set; }
    public int BytesPerPixel { get; private set; }
    public List<FrameInfo> Frames { get; } = new();

    /// <summary>The Ogg pages, concatenated: a playable Ogg Vorbis stream (empty without audio).</summary>
    public byte[] Audio { get; private set; } = Array.Empty<byte>();

    public string Error { get; private set; } = "";

    public bool Parse(byte[] bytes)
    {
        _bytes = bytes;
        Frames.Clear();
        Audio = Array.Empty<byte>();
        Error = "";
        if (bytes.Length < 6)
        {
            Error = "too small to be an .nmv";
            return false;
        }

        Version = bytes[0];
        Mode = bytes[1];
        var audio = new List<byte>();
        int p = 2;
        int size = bytes.Length;
        while (p + 4 <= size)
        {
            uint tag = BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(p));
            if (tag == TagFull)
            {
                if (p + 17 > size)
                {
                    break;
                }

                Width = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(p + 4));
                Height = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(p + 8));
                BytesPerPixel = bytes[p + 12];
                int length = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(p + 13));
                Frames.Add(new FrameInfo(0, p + 17, length));
                p += 17 + length;
            }
            else if (tag == TagKey)
            {
                if (p + 12 > size)
                {
                    break;
                }

                int time = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(p + 4));
                int length = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(p + 8));
                Frames.Add(new FrameInfo(time, p + 12, length));
                p += 12 + length;
            }
            else if (tag == TagOgg)
            {
                if (p + 27 > size)
                {
                    break;
                }

                int segments = bytes[p + 26];
                int length = 27 + segments;
                for (int i = 0; i < segments && p + 27 + i < size; i++)
                {
                    length += bytes[p + 27 + i];
                }

                length = Math.Min(length, size - p);
                audio.AddRange(new ArraySegment<byte>(bytes, p, length));
                p += length;
            }
            else
            {
                // The engine resyncs by scanning forward a byte at a time.
                p++;
            }
        }

        Audio = audio.ToArray();
        if (Frames.Count == 0 || Width <= 0 || Height <= 0)
        {
            Error = "no GraF frame found";
            return false;
        }

        foreach (FrameInfo frame in Frames)
        {
            if (frame.Size < 0 || (long)frame.Offset + frame.Size > size)
            {
                Error = "frame data runs past the end of the file";
                return false;
            }
        }

        return true;
    }

    /// <summary>Length in ms: the last frame's time plus one frame interval.</summary>
    public int DurationMs
    {
        get
        {
            if (Frames.Count < 2)
            {
                return 1000;
            }

            int last = Frames[^1].Time;
            return last + Math.Max(last - Frames[^2].Time, 1);
        }
    }

    public double FramesPerSecond =>
        Frames.Count < 2 || Frames[^1].Time <= 0 ? 0 : (Frames.Count - 1) * 1000.0 / Frames[^1].Time;

    /// <summary>Index of the frame shown at the given time.</summary>
    public int FrameAt(int timeMs)
    {
        int low = 0, high = Frames.Count - 1;
        while (low < high)
        {
            int mid = (low + high + 1) / 2;
            if (Frames[mid].Time <= timeMs)
            {
                low = mid;
            }
            else
            {
                high = mid - 1;
            }
        }

        return low;
    }

    /// <summary>Splits a frame into its colour (JPEG) and alpha plane (top-down); null on failure.</summary>
    public DecodedFrame? DecodeFrame(int index)
    {
        FrameInfo info = Frames[index];
        byte[] data;
        try
        {
            using var input = new MemoryStream(_bytes, info.Offset, info.Size, writable: false);
            using var zlib = new ZLibStream(input, CompressionMode.Decompress);
            using var output = new MemoryStream();
            zlib.CopyTo(output);
            data = output.ToArray();
        }
        catch (Exception exception)
        {
            Error = $"frame {index} did not unpack: {exception.Message}";
            return null;
        }

        int plane = Width * Height;
        bool hasAlpha = data.Length > plane + 2 && data[plane] == 0xFF && data[plane + 1] == 0xD8;
        int jpegStart = hasAlpha ? plane : 0;
        if (data.Length < jpegStart + 2 || data[jpegStart] != 0xFF || data[jpegStart + 1] != 0xD8)
        {
            Error = $"frame {index} holds no JPEG";
            return null;
        }

        byte[] jpeg = data[jpegStart..];
        var color = new Image();
        if (color.LoadJpgFromBuffer(jpeg) != Godot.Error.Ok)
        {
            Error = $"frame {index}: JPEG did not decode";
            return null;
        }

        Image? alpha = null;
        if (hasAlpha)
        {
            alpha = Image.CreateFromData(Width, Height, false, Image.Format.L8, data[..plane]);
            alpha.FlipY();
        }

        return new DecodedFrame(color, alpha, jpeg);
    }
}
