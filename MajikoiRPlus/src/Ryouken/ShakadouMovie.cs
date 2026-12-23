using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using Godot;

namespace MajikoiRPlus.Ryouken;

internal sealed class Movie
{
    private readonly (int At, Image Image)[] _frames;
    private ImageTexture _texture = null!;
    private readonly int _length;
    private int _shown = -1;
    private double _time;

    public int Loops { get; private set; }

    public Texture2D Frame => _texture;

    private Movie((int, Image)[] frames, int length) => (_frames, _length) = (frames, length);

    public Movie Start(int loops, double delay)
    {
        var copy = new Movie(_frames, _length) { Loops = loops, _texture = new ImageTexture(), _time = -delay };
        copy.Show(0);
        return copy;
    }

    private void Show(int index)
    {
        if (index == _shown) return;
        if (_shown < 0) _texture.SetImage(_frames[index].Image);
        else _texture.Update(_frames[index].Image);
        _shown = index;
    }

    public bool Advance(double ms)
    {
        _time += ms;
        if (_time < 0) return true;
        if (Loops > 0 && _time >= (double)_length * Loops) return false;
        double at = _time % _length;
        int index = 0;
        while (index + 1 < _frames.Length && _frames[index + 1].At <= at) index++;
        Show(index);
        return true;
    }

    public static Movie? Decode(byte[]? data)
    {
        if (data == null || data.Length < 44 || !data.AsSpan().StartsWith("MJPG"u8)) return null;
        int length = BitConverter.ToInt32(data, 20);
        var parts = new List<(int At, int From, int Size)>();
        for (int i = 44; i + 12 <= data.Length && data.AsSpan(i).StartsWith("00dc"u8);)
        {
            int size = BitConverter.ToInt32(data, i + 8);
            if (size < 0 || i + 12 + size > data.Length) break;
            parts.Add((BitConverter.ToInt32(data, i + 4), i + 12, size));
            i += 12 + size;
        }
        if (parts.Count == 0 || length <= 0) return null;
        var frames = new (int, Image)[parts.Count];
        Parallel.For(0, parts.Count, new ParallelOptions { MaxDegreeOfParallelism = 4 },
            i => frames[i] = (parts[i].At, Picture(data.AsSpan(parts[i].From, parts[i].Size).ToArray())));
        return new Movie(frames, length);
    }

    private static Image Picture(byte[] jpeg)
    {
        var image = new Image();
        if (image.LoadJpgFromBuffer(jpeg) != Error.Ok) throw new InvalidDataException("Animation frame");
        image.Convert(Image.Format.Rgba8);
        byte[]? alpha = Alpha(jpeg, image.GetWidth(), image.GetHeight());
        if (alpha == null) return image;
        byte[] pixels = image.GetData();
        for (int i = 0; i < alpha.Length; i++) pixels[i * 4 + 3] = alpha[i];
        var result = Image.CreateFromData(image.GetWidth(), image.GetHeight(), false, Image.Format.Rgba8, pixels);
        image.Dispose();
        return result;
    }

    private static byte[]? Alpha(byte[] jpeg, int width, int height)
    {
        using var packed = new MemoryStream();
        for (int i = 2; i + 4 <= jpeg.Length && jpeg[i] == 0xff && jpeg[i + 1] != 0xda;)
        {
            int size = jpeg[i + 2] << 8 | jpeg[i + 3];
            if (jpeg[i + 1] is >= 0xe1 and <= 0xef) packed.Write(jpeg, i + 4, size - 2);
            i += 2 + size;
        }
        byte[] block = packed.ToArray();
        if (block.Length < 8 || !block.AsSpan().StartsWith("ALP"u8)) return null;
        int length = Math.Min(BitConverter.ToInt32(block, 4), block.Length - 8);
        if (block[3] == 1)
        {
            using var mask = new Image();
            if (mask.LoadJpgFromBuffer(block.AsSpan(8, length).ToArray()) != Error.Ok) return null;
            if (mask.GetWidth() != width || mask.GetHeight() != height) return null;
            mask.Convert(Image.Format.L8);
            return mask.GetData();
        }
        var result = new byte[width * height];
        using var stream = new ZLibStream(new MemoryStream(block, 8, length), CompressionMode.Decompress);
        return stream.ReadAtLeast(result, result.Length, false) == result.Length ? result : null;
    }
}
