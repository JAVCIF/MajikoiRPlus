using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using Godot;

namespace Nexas.Formats;

public sealed class NmvFile
{
    private const uint TagFull = 0x46617247;
    private const uint TagKey = 0x4B617247;
    private const uint TagOgg = 0x5367674F;

    private byte[] _bytes = Array.Empty<byte>();

    public sealed record FrameInfo(int Time, int Offset, int Size);

    public sealed record DecodedFrame(Image Color, Image? Alpha, byte[] Jpeg);

    public int Version { get; private set; }
    public int Mode { get; private set; }
    public int Width { get; private set; }
    public int Height { get; private set; }
    public int BytesPerPixel { get; private set; }
    public List<FrameInfo> Frames { get; } = new();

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
        catch (Exception)
        {
            // Fork: algunos fotogramas vienen sin comprimir (zlib no los reconoce).
            data = _bytes.AsSpan(info.Offset, info.Size).ToArray();
        }

        int plane = Width * Height;
        bool hasAlpha = data.Length > plane + 2 && data[plane] == 0xFF && data[plane + 1] == 0xD8;
        int jpegStart = hasAlpha ? plane : 0;
        if (!hasAlpha && (data.Length < 2 || data[0] != 0xFF || data[1] != 0xD8))
        {
            // Fork: JPEG precedido de una máscara comprimida (o de bytes de cabecera).
            int start = IndexOfJpeg(data);
            if (start > 0)
            {
                byte[]? mask = MaskFrom(data[..start], plane);
                var embedded = new Image();
                byte[] tail = data[start..];
                if (embedded.LoadJpgFromBuffer(tail) == Godot.Error.Ok)
                {
                    Image? maskImage = null;
                    if (mask != null)
                    {
                        maskImage = Image.CreateFromData(Width, Height, false, Image.Format.L8, NormalizeAlpha(mask));
                        maskImage.FlipY();
                    }

                    if (mask == null)
                    {
                        Error = $"frame {index}: JPEG en {start}, prefijo de {start} bytes sin máscara reconocible";
                    }

                    return new DecodedFrame(embedded, maskImage, tail);
                }
            }
        }

        if (data.Length < jpegStart + 2 || data[jpegStart] != 0xFF || data[jpegStart + 1] != 0xD8)
        {
            // Fork: fotogramas sin JPEG. Según el tamaño: píxeles BGRA/BGR crudos o solo máscara.
            DecodedFrame? raw = RawFrame(data);
            if (raw == null)
            {
                Error = $"frame {index} holds no JPEG ({data.Length} bytes, {Width}x{Height})";
            }

            return raw;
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
            alpha = Image.CreateFromData(Width, Height, false, Image.Format.L8, NormalizeAlpha(data[..plane]));
            alpha.FlipY();
        }

        return new DecodedFrame(color, alpha, jpeg);
    }

    private static int IndexOfJpeg(byte[] data)
    {
        for (int i = 0; i + 2 < data.Length; i++)
        {
            if (data[i] == 0xFF && data[i + 1] == 0xD8 && data[i + 2] == 0xFF)
            {
                return i;
            }
        }

        return -1;
    }

    // Máscara antes del JPEG: tal cual si mide ancho×alto, o comprimida con zlib/deflate.
    private static byte[]? MaskFrom(byte[] prefix, int plane)
    {
        if (prefix.Length == plane)
        {
            return prefix;
        }

        foreach (int skip in new[] { 0, 4, 8 })
        {
            if (prefix.Length <= skip + 2)
            {
                continue;
            }

            foreach (bool raw in new[] { false, true })
            {
                try
                {
                    using var input = new MemoryStream(prefix, skip, prefix.Length - skip, writable: false);
                    using Stream inflate = raw ? new DeflateStream(input, CompressionMode.Decompress) : new ZLibStream(input, CompressionMode.Decompress);
                    using var output = new MemoryStream();
                    inflate.CopyTo(output);
                    if (output.Length >= plane)
                    {
                        return output.ToArray()[..plane];
                    }
                }
                catch (Exception)
                {
                    // probar la siguiente variante
                }
            }
        }

        return null;
    }

    // Fork: la máscara de algunos efectos usa una escala menor que 0-255 (p. ej. 0-16); se estira.
    private static byte[] NormalizeAlpha(byte[] alpha)
    {
        int max = 0;
        foreach (byte value in alpha)
        {
            if (value > max)
            {
                max = value;
            }
        }

        if (max == 0 || max >= 200)
        {
            return alpha;
        }

        var scaled = new byte[alpha.Length];
        for (int i = 0; i < alpha.Length; i++)
        {
            scaled[i] = (byte)Math.Min(255, alpha[i] * 255 / max);
        }

        return scaled;
    }

    private DecodedFrame? RawFrame(byte[] data)
    {
        int plane = Width * Height;
        if (plane <= 0)
        {
            return null;
        }

        var rgba = new byte[plane * 4];
        if (data.Length >= plane * 4)
        {
            for (int i = 0; i < plane; i++)
            {
                rgba[i * 4] = data[i * 4 + 2];
                rgba[i * 4 + 1] = data[i * 4 + 1];
                rgba[i * 4 + 2] = data[i * 4];
                rgba[i * 4 + 3] = data[i * 4 + 3];
            }
        }
        else if (data.Length >= plane * 3)
        {
            for (int i = 0; i < plane; i++)
            {
                rgba[i * 4] = data[i * 3 + 2];
                rgba[i * 4 + 1] = data[i * 3 + 1];
                rgba[i * 4 + 2] = data[i * 3];
                rgba[i * 4 + 3] = 255;
            }
        }
        else if (data.Length >= plane)
        {
            // Solo máscara: blanco con esa transparencia (líneas de velocidad, destellos...).
            byte[] alpha = NormalizeAlpha(data[..plane]);
            for (int i = 0; i < plane; i++)
            {
                rgba[i * 4] = rgba[i * 4 + 1] = rgba[i * 4 + 2] = 255;
                rgba[i * 4 + 3] = alpha[i];
            }
        }
        else
        {
            return null;
        }

        Image image = Image.CreateFromData(Width, Height, false, Image.Format.Rgba8, rgba);
        image.FlipY();
        return new DecodedFrame(image, null, Array.Empty<byte>());
    }
}
