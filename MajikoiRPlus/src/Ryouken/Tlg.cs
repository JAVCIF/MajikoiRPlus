using System;
using System.IO;
using System.Numerics;
using System.Buffers.Binary;

namespace MajikoiRPlus.Ryouken;

internal static class Tlg
{
    private static readonly byte[,] Rice = BuildRice();

    private static byte[,] BuildRice()
    {
        int[,] lengths = {
            {3,7,15,27,63,108,223,448,130}, {3,5,13,24,51,95,192,384,257},
            {2,5,12,21,39,86,155,320,384}, {2,3,9,18,33,61,129,258,511}
        };
        var table = new byte[4,1024];
        for (int n = 0; n < 4; n++)
        {
            int pos = 0;
            for (byte k = 0; k < 9; k++)
                for (int j = 0; j < lengths[n,k]; j++) table[n,pos++] = k;
        }
        return table;
    }

    private static byte[] Filters(BinaryReader reader, int length)
    {
        int packed = reader.ReadInt32();
        long end = reader.BaseStream.Position + packed;
        var ring = new byte[4096];
        for (int i = 0; i < ring.Length; i++)
            ring[i] = (byte)((i & 4) == 0 ? i / 128 : i / 8 % 16);
        var result = new byte[length];
        int written = 0;
        while (written < length && reader.BaseStream.Position < end)
        {
            int flags = reader.ReadByte();
            for (int i = 0; i < 8 && written < length; i++)
            {
                int count = 1, src = -1;
                if ((flags & (1 << i)) != 0)
                {
                    int pair = reader.ReadUInt16();
                    src = pair & 4095;
                    count = 3 + (pair >> 12);
                    if (count == 18) count += reader.ReadByte();
                }
                for (int j = 0; j < count; j++)
                {
                    byte value = src < 0 ? reader.ReadByte() : ring[(src + j) & 4095];
                    if (written >= length || value > 31) throw new InvalidDataException("TLG filter");
                    ring[written & 4095] = result[written] = value;
                    written++;
                }
            }
        }
        if (written != length || reader.BaseStream.Position != end) throw new InvalidDataException("TLG filter length");
        return result;
    }

    private static uint Peek(byte[] data, int bit) =>
        BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(bit >> 3)) >> (bit & 7);

    private static void Channel(BinaryReader reader, byte[] residual, int channel, int pixels)
    {
        uint bits = reader.ReadUInt32();
        if (bits > 64 * pixels + 128) throw new InvalidDataException("TLG bit count");
        int bytes = (int)((bits + 7) / 8);
        var data = new byte[bytes + 8];
        reader.BaseStream.ReadExactly(data.AsSpan(0, bytes));
        int p = 1, dest = channel, n = 3, sum = 0;
        bool values = (data[0] & 1) != 0;
        while (dest < pixels * 4)
        {
            int zeros = BitOperations.TrailingZeroCount(Peek(data, p));
            if (zeros > 23) throw new InvalidDataException("TLG run");
            p += zeros + 1;
            int count = (1 << zeros) | ((int)Peek(data, p) & ((1 << zeros) - 1));
            p += zeros;
            if (count > pixels - dest / 4) throw new InvalidDataException("TLG run size");
            if (!values) dest += count * 4;
            else while (count-- > 0)
            {
                int k = Rice[n,sum];
                uint word = Peek(data, p);
                int quotient;
                if (word == 0)
                {
                    quotient = data[(p >> 3) + 4];
                    p = (p / 8 + 5) * 8;
                }
                else
                {
                    quotient = BitOperations.TrailingZeroCount(word);
                    p += quotient + 1;
                }
                int code = (quotient << k) | ((int)Peek(data, p) & ((1 << k) - 1));
                p += k;
                int magnitude = code >> 1;
                residual[dest] = (byte)((code & 1) == 0 ? -1 - magnitude : magnitude + 1);
                dest += 4;
                sum += magnitude;
                if (--n < 0) { n = 3; sum >>= 1; }
            }
            values = !values;
        }
        if (p != bits) throw new InvalidDataException("TLG channel length");
    }

    private static (int,int,int) Color(int mode, int b, int g, int r) => mode switch
    {
        0 => (r,g,b), 1 => (r+g,g,b+g), 2 => (r+b+g,g+b,b), 3 => (r,g+r,b+r+g),
        4 => (2*r+b+g,g+b+r,b+r), 5 => (r,g+b+r,b+r), 6 => (r,g,b+g), 7 => (r,g+b,b),
        8 => (r+g,g,b), 9 => (r+b,g+r+b,2*b+g+r), 10 => (r,g+r,b+r), 11 => (r+b,g+b,b),
        12 => (r+b,g+r+b,b), 13 => (r+b+g,2*g+r+b,b+g), 14 => (2*r+b+g,g+r,b+g+r),
        _ => (r+2*b,g+2*b,b)
    };

    public static bool Size(byte[] data, out int width, out int height)
    {
        int at = data.AsSpan().StartsWith("TLG0"u8) ? 15 : 0;
        width = height = 0;
        if (data.Length < at + 23 || !data.AsSpan(at, 11).SequenceEqual("TLG6.0\0raw\u001a"u8)) return false;
        width = BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(at + 15));
        height = BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(at + 19));
        return width > 0 && height > 0;
    }

    public static byte[] Decode(byte[] data, out int width, out int height)
    {
        using var reader = new BinaryReader(new MemoryStream(data));
        if (data.AsSpan().StartsWith("TLG0"u8)) reader.BaseStream.Position = 15;
        if (!reader.ReadBytes(11).AsSpan().SequenceEqual("TLG6.0\0raw\u001a"u8)) throw new InvalidDataException("Expected TLG6");
        int channels = reader.ReadInt32();
        width = reader.ReadInt32();
        height = reader.ReadInt32();
        reader.ReadUInt32();
        if (channels is not (3 or 4) || width is < 1 or > 8192 || height is < 1 or > 8192 || width * height > 16777216)
            throw new InvalidDataException("TLG dimensions");
        int cols = (width + 7) / 8;
        var filters = Filters(reader, cols * ((height + 7) / 8));
        var pixels = new byte[width * height * 4];
        var stripe = new byte[width * 32];
        for (int top = 0; top < height; top += 8)
        {
            int rows = Math.Min(8, height - top);
            Array.Clear(stripe);
            for (int c = 0; c < channels; c++) Channel(reader, stripe, c, rows * width);
            for (int y = 0; y < rows; y++)
            for (int x = 0; x < width; x++)
            {
                int block = x & ~7, size = Math.Min(width - block, 8);
                int filter = filters[top / 8 * cols + x / 8];
                int row = (x & 8) == 0 ? y : rows - y - 1;
                int src = 4 * (block * rows + row * size + ((y & 1) == 0 ? x - block : size - 1 - (x - block)));
                var (r,g,b) = Color(filter >> 1, stripe[src], stripe[src+1], stripe[src+2]);
                int dest = ((top + y) * width + x) * 4;
                pixels[dest+3] = 255;
                for (int c = 0; c < channels; c++)
                {
                    int i = dest + c;
                    int up = top + y == 0 ? 0 : pixels[i - width * 4];
                    int left = x == 0 ? 0 : pixels[i - 4];
                    int corner = x == 0 || top + y == 0 ? 0 : pixels[i - 4 - width * 4];
                    int predicted = (filter & 1) != 0 ? (left + up + 1) / 2 :
                        left + up - Math.Clamp(corner, Math.Min(left, up), Math.Max(left, up));
                    pixels[i] = (byte)(predicted + (c == 0 ? r : c == 1 ? g : c == 2 ? b : stripe[src+3]));
                }
            }
        }
        return pixels;
    }
}
