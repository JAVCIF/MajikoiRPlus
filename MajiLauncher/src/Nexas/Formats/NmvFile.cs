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

    // Format: u16 variant, "GraF", width, height, codec (byte 14, BytesPerPixel here). Codec 3:
    // zlib(JPEG), opaque; black background = empty. Codec 4 variant 4: no zlib; u32 size + mask
    // JPEG (0 transparent, 128 opaque) + colour JPEG. Codec 4 variant 3: zlib alpha plane width x
    // height (horizontal differences per row, bottom to top) + colour JPEG with R/B swapped. Codec
    // 4 variant 0: zlib BGRA bottom to top, rows padded to 4 pixels, every channel as horizontal
    // differences per row. The differences were worked out from real files (values clustered at
    // 0..3 and 252..255).
    private bool? _fullRangeMask;

    // True if every frame's mask (variant 4) reaches 250 or more; checked once per file so all frames
    // are treated alike and nothing flickers.
    private bool FullRangeMask()
    {
        if (_fullRangeMask is bool known)
        {
            return known;
        }

        bool full = Frames.Count > 0;
        foreach (FrameInfo info in Frames)
        {
            try
            {
                byte[] payload = _bytes.AsSpan(info.Offset, info.Size).ToArray();
                int size = BinaryPrimitives.ReadInt32LittleEndian(payload);
                Image mask = Jpeg(payload[4..(4 + size)], "mask");
                mask.Convert(Image.Format.L8);
                byte peak = 0;
                foreach (byte value in mask.GetData())
                {
                    peak = Math.Max(peak, value);
                }

                if (peak < 250)
                {
                    full = false;
                    break;
                }
            }
            catch (Exception)
            {
                full = false;
                break;
            }
        }

        _fullRangeMask = full;
        return full;
    }

    public int Variant => _bytes.Length >= 2 ? BinaryPrimitives.ReadUInt16LittleEndian(_bytes) : 0;

    public DecodedFrame? DecodeFrame(int index)
    {
        FrameInfo info = Frames[index];
        byte[] payload = _bytes.AsSpan(info.Offset, info.Size).ToArray();
        try
        {
            if (BytesPerPixel == 3)
            {
                byte[] jpeg = Inflate(payload);
                Image color = Jpeg(jpeg, "JPEG");
                if (Variant == 3)
                {
                    color = SwapRedBlue(color);
                }

                return new DecodedFrame(color, null, jpeg);
            }

            if (Variant == 4)
            {
                int maskSize = BinaryPrimitives.ReadInt32LittleEndian(payload);
                if (maskSize < 2 || 4 + maskSize >= payload.Length)
                {
                    throw new InvalidDataException($"invalid mask size {maskSize}");
                }

                Image mask = Jpeg(payload[4..(4 + maskSize)], "mask");
                mask.Convert(Image.Format.L8);
                byte[] a = mask.GetData();
                // The mask is doubled (スピード線1_H.nmv, 打撃15_H.nmv), except in files that reach 255 in
                // every frame (S's 日差し1左上_H.nmv light): doubling it saturated everything and the
                // light came out much stronger than in the original.
                if (!FullRangeMask())
                {
                    for (int i = 0; i < a.Length; i++)
                    {
                        a[i] = (byte)Math.Min(255, a[i] * 255 / 128);
                    }
                }

                byte[] colorJpeg = payload[(4 + maskSize)..];
                // The colour is BGR like variant 3 (checked: 打撃15_H comes out blue and
                // 氷菓風エフェクト赤_H, "red", is only red with the swap).
                Image color = SwapRedBlue(Jpeg(colorJpeg, "color"));
                return new DecodedFrame(color, Image.CreateFromData(mask.GetWidth(), mask.GetHeight(), false, Image.Format.L8, a), colorJpeg);
            }

            byte[] raw = Inflate(payload);
            if (Variant == 3)
            {
                int plane = Width * Height;
                if (raw.Length <= plane + 2 || raw[plane] != 0xFF || raw[plane + 1] != 0xD8)
                {
                    throw new InvalidDataException("no JPEG after the mask");
                }

                Image color = Jpeg(raw[plane..], "color");
                color.Convert(Image.Format.Rgb8);
                byte[] rgb = color.GetData();
                var alpha = new byte[plane];
                int count = Math.Min(plane, rgb.Length / 3);
                // The plane is the real alpha, stored as horizontal differences per row (running
                // sum mod 256), bottom to top.
                for (int y = 0; y < Height; y++)
                {
                    int auxRow = (Height - 1 - y) * Width;
                    int sum = 0;
                    for (int x = 0; x < Width; x++)
                    {
                        sum = (sum + raw[auxRow + x]) & 255;
                        int i = y * Width + x;
                        if (i >= count)
                        {
                            continue;
                        }

                        int o = i * 3;
                        (rgb[o], rgb[o + 2]) = (rgb[o + 2], rgb[o]);
                        alpha[i] = (byte)sum;
                    }
                }

                Image fixedColor = Image.CreateFromData(Width, Height, false, Image.Format.Rgb8, rgb);
                return new DecodedFrame(fixedColor, Image.CreateFromData(Width, Height, false, Image.Format.L8, alpha), raw[plane..]);
            }

            if (Variant == 0)
            {
                // The height is what gets padded to 4, not the row: 驚き11.nmv (150×150) has 152 rows of
                // 150 pixels. With 150×150 both readings are the same size; reading 152-pixel rows came out
                // skewed. The extra rows are at the end (top of the image).
                int stride = Width;
                if (raw.Length < Width * Height * 4 || raw.Length % (Width * 4) != 0)
                {
                    stride = (Width + 3) & ~3;
                    if (raw.Length != stride * Height * 4 && Height > 0 && raw.Length % (Height * 4) == 0)
                    {
                        stride = raw.Length / (Height * 4);
                    }
                }

                if (stride < Width || raw.Length < stride * Height * 4)
                {
                    throw new InvalidDataException($"RGBA is {raw.Length} bytes, expected {stride * Height * 4}");
                }

                // BGRA bottom to top, every channel as horizontal differences per row.
                var packed = new byte[Width * Height * 4];
                for (int y = 0; y < Height; y++)
                {
                    int src = (Height - 1 - y) * stride * 4;
                    int dst = y * Width * 4;
                    int b = 0, g = 0, r = 0, a = 0;
                    for (int x = 0; x < Width; x++)
                    {
                        int o = src + x * 4;
                        b = (b + raw[o]) & 255;
                        g = (g + raw[o + 1]) & 255;
                        r = (r + raw[o + 2]) & 255;
                        a = (a + raw[o + 3]) & 255;
                        int d = dst + x * 4;
                        packed[d] = (byte)r;
                        packed[d + 1] = (byte)g;
                        packed[d + 2] = (byte)b;
                        packed[d + 3] = (byte)a;
                    }
                }

                return new DecodedFrame(Image.CreateFromData(Width, Height, false, Image.Format.Rgba8, packed), null, Array.Empty<byte>());
            }

            throw new InvalidDataException($"unsupported variant {Variant}");
        }
        catch (Exception exception)
        {
            Error = $"frame {index} (codec {BytesPerPixel}, variant {Variant}): {exception.Message}";
            return null;
        }
    }

    private static Image SwapRedBlue(Image image)
    {
        image.Convert(Image.Format.Rgb8);
        byte[] rgb = image.GetData();
        for (int o = 0; o + 2 < rgb.Length; o += 3)
        {
            (rgb[o], rgb[o + 2]) = (rgb[o + 2], rgb[o]);
        }

        return Image.CreateFromData(image.GetWidth(), image.GetHeight(), false, Image.Format.Rgb8, rgb);
    }

    private static byte[] Inflate(byte[] data)
    {
        using var input = new MemoryStream(data, writable: false);
        using var zlib = new ZLibStream(input, CompressionMode.Decompress);
        using var output = new MemoryStream();
        zlib.CopyTo(output);
        return output.ToArray();
    }

    private static Image Jpeg(byte[] data, string what)
    {
        var image = new Image();
        if (image.LoadJpgFromBuffer(data) != Godot.Error.Ok)
        {
            throw new InvalidDataException($"{what} JPEG does not decode");
        }

        return image;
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

    // Mask before the JPEG: raw if it is width x height, or zlib/deflate compressed.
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
                    // try the next variant
                }
            }
        }

        return null;
    }

    // Some effects use a mask scale smaller than 0-255 (e.g. 0-16); stretch it.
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
            // Mask only: white with that transparency (speed lines, sparkles...).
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
