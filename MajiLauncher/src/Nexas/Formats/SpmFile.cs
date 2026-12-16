using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using Godot;

namespace Nexas.Formats;

public sealed class SpmFile
{
    private const string Magic = "SPM VER-2.00";

    private byte[] _bytes = Array.Empty<byte>();
    private int _p;

    public sealed record Part(int Image, Rect2I Destination, Rect2I Source);

    public sealed record Pattern(Vector2I Size, Rect2I Bounds, List<Part> Parts)
    {
        public List<Rect2I> Hits { get; } = new();
    }

    public sealed record Frame(int Duration, int[] Patterns);

    public sealed record Animation(string Name, List<Frame> Frames);

    public List<Pattern> Patterns { get; } = new();
    public List<string> Images { get; } = new();

    public int Layers { get; private set; } = 1;

    public List<Animation> Animations { get; } = new();
    public string Error { get; private set; } = "";

    public bool Parse(byte[] bytes)
    {
        _bytes = bytes;
        _p = 13;
        Patterns.Clear();
        Images.Clear();
        Animations.Clear();
        Layers = 1;
        Error = "";

        if (bytes.Length < 17 || System.Text.Encoding.ASCII.GetString(bytes, 0, 12) != Magic)
        {
            Error = "not an SPM VER-2.00 file";
            return false;
        }

        int count = I32();
        if (count < 0 || count > 100_000)
        {
            Error = "bad pattern count";
            return false;
        }

        for (int i = 0; i < count; i++)
        {
            int partCount = I32();
            int width = I32();
            int height = I32();
            int left = I32();
            int top = I32();
            int right = I32();
            int bottom = I32();
            _p += 12;
            int mask = I32();
            if (mask < 0 || mask > 10_000)
            {
                Error = $"pattern {i} has a bad mask count";
                return false;
            }

            int masks = _p;
            _p += mask * 28;

            if (partCount < 0 || partCount > 10_000 || _p > bytes.Length)
            {
                Error = $"pattern {i} is damaged";
                return false;
            }

            var parts = new List<Part>(partCount);
            for (int j = 0; j < partCount; j++)
            {
                var v = new int[14];
                for (int k = 0; k < 14; k++)
                {
                    v[k] = I32();
                }

                parts.Add(new Part(v[0], new Rect2I(v[1], v[2], v[3] - v[1], v[4] - v[2]),
                    new Rect2I(v[7], v[8], v[9] - v[7], v[10] - v[8])));
            }

            var pattern = new Pattern(new Vector2I(width, height),
                new Rect2I(left, top, right - left, bottom - top), parts);
            int next = _p;
            for (int j = 0; j < mask; j++)
            {
                _p = masks + j * 28;
                if (I32() == 2)
                {
                    int hitLeft = I32(), hitTop = I32();
                    pattern.Hits.Add(new Rect2I(hitLeft, hitTop, I32() - hitLeft, I32() - hitTop));
                }
            }

            _p = next;
            Patterns.Add(pattern);
        }

        int imageCount = I32();
        for (int i = 0; i < imageCount && _p < bytes.Length; i++)
        {
            Images.Add(ReadString());
        }

        ReadAnimations();
        return true;
    }

    private void ReadAnimations()
    {
        if (_p + 8 > _bytes.Length)
        {
            return;
        }

        int layers = I32();
        int count = I32();
        if (layers < 1 || layers > 64 || count < 0 || count > 100_000)
        {
            return;
        }

        Layers = layers;
        for (int i = 0; i < count && _p < _bytes.Length; i++)
        {
            if (Array.IndexOf(_bytes, (byte)0, _p) < 0)
            {
                return;
            }

            string name = ReadString();
            int frameCount = I32();
            I32();
            I32();
            if (frameCount < 0 || _p + (long)frameCount * 4 * (1 + layers) > _bytes.Length)
            {
                return;
            }

            var frames = new List<Frame>(frameCount);
            for (int j = 0; j < frameCount; j++)
            {
                int duration = I32();
                var indexes = new int[layers];
                for (int k = 0; k < layers; k++)
                {
                    indexes[k] = I32();
                }

                frames.Add(new Frame(duration, indexes));
            }

            Animations.Add(new Animation(name, frames));
        }
    }

    public Image Render(int index, IReadOnlyList<Image?> sources)
    {
        Pattern pattern = Patterns[index];
        Image canvas = Image.CreateEmpty(Math.Max(pattern.Size.X, 1), Math.Max(pattern.Size.Y, 1),
            false, Image.Format.Rgba8);
        foreach (Part part in pattern.Parts)
        {
            if (part.Image < 0 || part.Image >= sources.Count || sources[part.Image] is not Image source)
            {
                continue;
            }

            canvas.BlendRect(source, part.Source, part.Destination.Position - pattern.Bounds.Position);
        }

        return canvas;
    }

    public Image RenderFrame(Frame frame, IReadOnlyList<Image> rendered)
    {
        Rect2I area = default;
        bool first = true;
        foreach (int index in frame.Patterns)
        {
            if (index < 0 || index >= Patterns.Count)
            {
                continue;
            }

            Rect2I bounds = Patterns[index].Bounds;
            area = first ? bounds : area.Merge(bounds);
            first = false;
        }

        if (first)
        {
            return Image.CreateEmpty(1, 1, false, Image.Format.Rgba8);
        }

        if (frame.Patterns.Length == 1)
        {
            return rendered[frame.Patterns[0]];
        }

        Image canvas = Image.CreateEmpty(Math.Max(area.Size.X, 1), Math.Max(area.Size.Y, 1), false,
            Image.Format.Rgba8);
        foreach (int index in frame.Patterns)
        {
            if (index < 0 || index >= Patterns.Count)
            {
                continue;
            }

            Image image = rendered[index];
            canvas.BlendRect(image, new Rect2I(Vector2I.Zero, image.GetSize()),
                Patterns[index].Bounds.Position - area.Position);
        }

        return canvas;
    }

    private int I32()
    {
        if (_p + 4 > _bytes.Length)
        {
            _p = _bytes.Length + 1;
            return 0;
        }

        int value = BinaryPrimitives.ReadInt32LittleEndian(_bytes.AsSpan(_p));
        _p += 4;
        return value;
    }

    private string ReadString()
    {
        int end = Array.IndexOf(_bytes, (byte)0, _p);
        if (end < 0)
        {
            end = _bytes.Length;
        }

        string text = ShiftJis.Decode(_bytes, _p, end - _p);
        _p = end + 1;
        return text;
    }
}
