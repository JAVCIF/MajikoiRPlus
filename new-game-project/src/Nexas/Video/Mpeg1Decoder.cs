using System;
using System.Collections.Generic;

namespace Nexas.Video;

/// <summary>
/// MPEG-1 video decoder for the .mpg files in Effect.pac. Picture only (the MP2 audio track
/// is skipped). A port of pl_mpeg's decoding loop (Dominic Szablewski, MIT), checked against
/// ffmpeg's output on Majikoi S's movies.
///
///   Open(bytes) -> bool; TryNextFrame(out y, out cb, out cr) in display order; Close()
/// Planes are whole macroblocks: luma stride MbWidth * 16, chroma stride MbWidth * 8.
/// </summary>
public sealed class Mpeg1Decoder
{
    private const int PictureI = 1;
    private const int PictureP = 2;
    private const int PictureB = 3;

    private static readonly double[] FrameRates = { 0, 23.976, 24, 25, 29.97, 30, 50, 59.94, 60 };

    public int Width { get; private set; }
    public int Height { get; private set; }
    public int MbWidth { get; private set; }
    public int MbHeight { get; private set; }
    public double Fps { get; private set; } = 30;
    public string Error { get; private set; } = "";
    public int DamagedPictures { get; private set; }

    private byte[] _es = Array.Empty<byte>();
    private int _next;
    private bool _finished;
    private int[] _intraQuant = new int[64];
    private int[] _nonIntraQuant = new int[64];
    private byte[][]? _forward;
    private byte[][]? _backward;
    private bool _hasReference;
    private readonly Queue<byte[][]> _queue = new();

    /// <summary>Opens a program stream (.mpg) or a bare video stream (.m1v).</summary>
    public bool Open(byte[] data)
    {
        Error = "";
        _queue.Clear();
        _finished = false;
        _forward = _backward = null;
        _hasReference = false;
        byte[] es = Demux(data);
        if (es.Length == 0 && data.Length >= 4 && data[0] == 0 && data[1] == 0 && data[2] == 1 &&
            data[3] == 0xB3)
        {
            es = data;
        }

        if (es.Length == 0)
        {
            Error = "no MPEG-1 video stream found";
            return false;
        }

        // Sequence end code plus zero padding, so bit reads never run off the end.
        _es = new byte[es.Length + 20];
        Buffer.BlockCopy(es, 0, _es, 0, es.Length);
        _es[es.Length + 2] = 1;
        _es[es.Length + 3] = 0xB7;

        int header = FindCode(0, 0xB3);
        if (header < 0)
        {
            Error = "no sequence header";
            return false;
        }

        SequenceHeader(header);
        if (Width == 0 || Height == 0)
        {
            Error = "bad sequence header";
            return false;
        }

        _next = header;
        return true;
    }

    /// <summary>The next frame in display order; false at the end of the movie.</summary>
    public bool TryNextFrame(out byte[] y, out byte[] cb, out byte[] cr)
    {
        while (_queue.Count == 0 && !_finished)
        {
            Step();
        }

        if (_queue.Count == 0)
        {
            y = cb = cr = Array.Empty<byte>();
            return false;
        }

        byte[][] planes = _queue.Dequeue();
        y = planes[0];
        cb = planes[1];
        cr = planes[2];
        return true;
    }

    public void Close()
    {
        _queue.Clear();
        _finished = true;
    }

    // --- Stream -----------------------------------------------------------------

    private void Step()
    {
        int p = NextStart(_next);
        while (p >= 0)
        {
            int code = _es[p + 3];
            if (code == 0xB3)
            {
                SequenceHeader(p);
            }
            else if (code == 0x00)
            {
                _next = Picture(p);
                return;
            }
            else if (code == 0xB7)
            {
                break;
            }

            p = NextStart(p + 4);
        }

        _finished = true;
        if (_hasReference && _backward != null)
        {
            _queue.Enqueue(_backward);
            _hasReference = false;
        }
    }

    private void SequenceHeader(int p)
    {
        byte[] b = _es;
        Width = (b[p + 4] << 4) | (b[p + 5] >> 4);
        Height = ((b[p + 5] & 0x0F) << 8) | b[p + 6];
        int rate = b[p + 7] & 0x0F;
        Fps = rate > 0 && rate < FrameRates.Length ? FrameRates[rate] : 30;
        MbWidth = (Width + 15) >> 4;
        MbHeight = (Height + 15) >> 4;

        int bit = (p + 8) * 8 + 30;
        var intra = (int[])IntraQuantDefault.Clone();
        var nonIntra = new int[64];
        Array.Fill(nonIntra, 16);
        if (Bits(bit, 1) == 1)
        {
            bit++;
            for (int i = 0; i < 64; i++, bit += 8)
            {
                intra[ZigZag[i]] = Bits(bit, 8);
            }
        }
        else
        {
            bit++;
        }

        if (Bits(bit, 1) == 1)
        {
            bit++;
            for (int i = 0; i < 64; i++, bit += 8)
            {
                nonIntra[ZigZag[i]] = Bits(bit, 8);
            }
        }

        _intraQuant = intra;
        _nonIntraQuant = nonIntra;
    }

    private int Picture(int p)
    {
        int bit = (p + 4) * 8 + 10;
        int type = Bits(bit, 3);
        bit += 3 + 16;
        bool forwardFull = false, backwardFull = false;
        int forwardR = 0, backwardR = 0;
        if (type == PictureP || type == PictureB)
        {
            forwardFull = Bits(bit, 1) == 1;
            forwardR = Bits(bit + 1, 3) - 1;
            bit += 4;
        }

        if (type == PictureB)
        {
            backwardFull = Bits(bit, 1) == 1;
            backwardR = Bits(bit + 1, 3) - 1;
        }

        var slices = new List<int>();
        int q = NextStart(p + 4);
        while (q >= 0)
        {
            int code = _es[q + 3];
            if (code >= 0x01 && code <= 0xAF)
            {
                slices.Add(q);
            }
            else if (code == 0x00 || code == 0xB3 || code == 0xB8 || code == 0xB7)
            {
                break;
            }

            q = NextStart(q + 4);
        }

        int end = q >= 0 ? q : _es.Length;
        if (type < PictureI || type > PictureB || slices.Count == 0 || forwardR < 0 || backwardR < 0)
        {
            return end;
        }

        if (type == PictureP && _backward == null)
        {
            return end;
        }

        if (type == PictureB && (_forward == null || _backward == null))
        {
            return end;
        }

        var decoder = new PictureDecoder(_es, slices, type, MbWidth, MbHeight, _intraQuant,
            _nonIntraQuant, forwardFull, forwardR, backwardFull, backwardR,
            type == PictureB ? _forward : _backward, type == PictureB ? _backward : null);
        decoder.Decode();
        if (decoder.Damaged)
        {
            DamagedPictures++;
        }

        var planes = new[] { decoder.Y, decoder.Cb, decoder.Cr };
        if (type == PictureB)
        {
            _queue.Enqueue(planes);
            return end;
        }

        if (_hasReference && _backward != null)
        {
            _queue.Enqueue(_backward);
        }

        _hasReference = true;
        _forward = _backward;
        _backward = planes;
        return end;
    }

    private int Bits(int position, int count)
    {
        int i = position >> 3;
        byte[] b = _es;
        uint word = ((uint)b[i] << 24) | ((uint)b[i + 1] << 16) | ((uint)b[i + 2] << 8) | b[i + 3];
        return (int)((word >> (32 - (position & 7) - count)) & ((1u << count) - 1));
    }

    private int NextStart(int from)
    {
        byte[] b = _es;
        int limit = b.Length - 4;
        for (int p = Math.Max(from, 0); p < limit; p++)
        {
            int q = Array.IndexOf(b, (byte)1, p + 2, limit + 2 - (p + 2));
            if (q < 0)
            {
                return -1;
            }

            if (b[q - 1] == 0 && b[q - 2] == 0)
            {
                return q - 2;
            }

            p = q - 2;
        }

        return -1;
    }

    private int FindCode(int from, int code)
    {
        int p = NextStart(from);
        while (p >= 0 && _es[p + 3] != code)
        {
            p = NextStart(p + 4);
        }

        return p;
    }

    /// <summary>The MP2 sound track (stream 0xC0) of an MPEG-1 program stream; empty if none.</summary>
    public static byte[] DemuxAudio(byte[] data) => Demux(data, 0xC0);

    /// <summary>Payload of one stream (video 0xE0 by default) from an MPEG-1 program stream; empty if not one.</summary>
    private static byte[] Demux(byte[] data, int stream = 0xE0)
    {
        int n = data.Length;
        if (n < 4 || data[0] != 0 || data[1] != 0 || data[2] != 1 || data[3] != 0xBA)
        {
            return Array.Empty<byte>();
        }

        var output = new List<byte>(n);
        int p = 0;
        while (p + 6 <= n)
        {
            if (data[p] != 0 || data[p + 1] != 0 || data[p + 2] != 1)
            {
                p++;
                continue;
            }

            int code = data[p + 3];
            if (code == 0xBA)
            {
                if ((data[p + 4] & 0xF0) == 0x20)
                {
                    p += 12;
                }
                else if (p + 14 <= n)
                {
                    p += 14 + (data[p + 13] & 0x07);
                }
                else
                {
                    break;
                }
            }
            else if (code == 0xB9)
            {
                break;
            }
            else if (code >= 0xBB)
            {
                int length = (data[p + 4] << 8) | data[p + 5];
                int start = p + 6;
                int end = Math.Min(start + length, n);
                if (code == stream)
                {
                    int q = start;
                    while (q < end && data[q] == 0xFF)
                    {
                        q++;
                    }

                    if (q < end && (data[q] & 0xC0) == 0x40)
                    {
                        q += 2;
                    }

                    if (q < end)
                    {
                        int marker = data[q] & 0xF0;
                        q += marker == 0x20 ? 5 : marker == 0x30 ? 10 : 1;
                    }

                    for (; q < end; q++)
                    {
                        output.Add(data[q]);
                    }
                }

                p = end;
            }
            else
            {
                p += 4;
            }
        }

        return output.ToArray();
    }

    // --- One picture -------------------------------------------------------------

    private sealed class PictureDecoder
    {
        private readonly byte[] _bytes;
        private readonly List<int> _slices;
        private readonly int _type;
        private readonly int _mbWidth;
        private readonly int _mbHeight;
        private readonly int[] _intraQuant;
        private readonly int[] _nonIntraQuant;
        private readonly bool _forwardFull;
        private readonly int _forwardR;
        private readonly bool _backwardFull;
        private readonly int _backwardR;
        private readonly byte[][]? _forward;
        private readonly byte[][]? _backwardRef;
        private readonly int[] _typeTree;
        private readonly int _lumaWidth;
        private readonly int _chromaWidth;
        private readonly int[] _block = new int[64];

        public readonly byte[] Y;
        public readonly byte[] Cb;
        public readonly byte[] Cr;
        public bool Damaged;

        private int _pos;
        private int _end;
        private bool _bad;
        private int _quant = 1;
        private int _dc0 = 128, _dc1 = 128, _dc2 = 128;
        private int _fwH, _fwV, _bwH, _bwV;
        private bool _fwSet, _bwSet;
        private int _row, _col;

        public PictureDecoder(byte[] bytes, List<int> slices, int type, int mbWidth, int mbHeight,
            int[] intraQuant, int[] nonIntraQuant, bool forwardFull, int forwardR, bool backwardFull,
            int backwardR, byte[][]? forward, byte[][]? backward)
        {
            _bytes = bytes;
            _slices = slices;
            _type = type;
            _mbWidth = mbWidth;
            _mbHeight = mbHeight;
            _intraQuant = intraQuant;
            _nonIntraQuant = nonIntraQuant;
            _forwardFull = forwardFull;
            _forwardR = forwardR;
            _backwardFull = backwardFull;
            _backwardR = backwardR;
            _forward = forward;
            _backwardRef = backward;
            _typeTree = type == PictureI ? TreeTypeI : type == PictureP ? TreeTypeP : TreeTypeB;
            _lumaWidth = mbWidth * 16;
            _chromaWidth = mbWidth * 8;
            Y = new byte[_lumaWidth * mbHeight * 16];
            Cb = new byte[_chromaWidth * mbHeight * 8];
            Cr = new byte[_chromaWidth * mbHeight * 8];
            Array.Fill(Cb, (byte)128);
            Array.Fill(Cr, (byte)128);
        }

        public void Decode()
        {
            _end = _bytes.Length - 8;
            foreach (int offset in _slices)
            {
                DecodeSlice(offset);
                if (_bad)
                {
                    Damaged = true;
                    _bad = false;
                }
            }
        }

        private int Read(int count)
        {
            int p = _pos;
            int i = p >> 3;
            byte[] b = _bytes;
            uint word = ((uint)b[i] << 24) | ((uint)b[i + 1] << 16) | ((uint)b[i + 2] << 8) | b[i + 3];
            _pos = p + count;
            return (int)((word >> (32 - (p & 7) - count)) & ((1u << count) - 1));
        }

        private int Bit()
        {
            int p = _pos++;
            return (_bytes[p >> 3] >> (7 - (p & 7))) & 1;
        }

        private int Vlc(int[] tree)
        {
            byte[] b = _bytes;
            int p = _pos;
            int node = 0;
            while (true)
            {
                int e = tree[(node << 1) | ((b[p >> 3] >> (7 - (p & 7))) & 1)];
                p++;
                if ((e & 1) == 1)
                {
                    _pos = p;
                    return e >> 1;
                }

                if (e == 0)
                {
                    _pos = p;
                    _bad = true;
                    return 0;
                }

                node = e >> 1;
            }
        }

        private bool AtStartCode()
        {
            int p = _pos;
            int i = p >> 3;
            if (i + 4 >= _end)
            {
                return true;
            }

            byte[] b = _bytes;
            uint word = ((uint)b[i] << 24) | ((uint)b[i + 1] << 16) | ((uint)b[i + 2] << 8) | b[i + 3];
            return ((word >> (9 - (p & 7))) & 0x7FFFFF) == 0;
        }

        private void DecodeSlice(int offset)
        {
            _pos = (offset + 4) * 8;
            int sliceRow = _bytes[offset + 3] - 1;
            _quant = Read(5);
            while (Bit() == 1)
            {
                _pos += 8;
            }

            _dc0 = _dc1 = _dc2 = 128;
            _fwH = _fwV = _bwH = _bwV = 0;
            _fwSet = _bwSet = false;

            int address = sliceRow * _mbWidth - 1;
            int count = _mbWidth * _mbHeight;
            bool begin = true;
            while (!_bad)
            {
                if (AtStartCode())
                {
                    return;
                }

                int increment = 0;
                int t = Vlc(TreeIncrement);
                while (t == 34 && !_bad)
                {
                    t = Vlc(TreeIncrement);
                }

                while (t == 35 && !_bad)
                {
                    increment += 33;
                    t = Vlc(TreeIncrement);
                }

                if (_bad)
                {
                    return;
                }

                increment += t;
                if (begin)
                {
                    begin = false;
                    address += increment;
                }
                else
                {
                    if (address + increment >= count)
                    {
                        return;
                    }

                    if (increment > 1)
                    {
                        _dc0 = _dc1 = _dc2 = 128;
                        if (_type == PictureP)
                        {
                            _fwH = _fwV = 0;
                        }
                    }

                    while (increment > 1)
                    {
                        address++;
                        _row = address / _mbWidth;
                        _col = address % _mbWidth;
                        Predict();
                        increment--;
                    }

                    address++;
                }

                if (address < 0 || address >= count)
                {
                    return;
                }

                _row = address / _mbWidth;
                _col = address % _mbWidth;
                DecodeMacroblock();
            }
        }

        private void DecodeMacroblock()
        {
            int mbType = Vlc(_typeTree);
            if (_bad)
            {
                return;
            }

            bool intra = (mbType & 0x01) != 0;
            _fwSet = (mbType & 0x08) != 0;
            _bwSet = (mbType & 0x04) != 0;
            if ((mbType & 0x10) != 0)
            {
                _quant = Read(5);
            }

            if (intra)
            {
                _fwH = _fwV = _bwH = _bwV = 0;
            }
            else
            {
                _dc0 = _dc1 = _dc2 = 128;
                if (_fwSet)
                {
                    _fwH = Motion(_forwardR, _fwH);
                    _fwV = Motion(_forwardR, _fwV);
                }
                else if (_type == PictureP)
                {
                    _fwH = _fwV = 0;
                }

                if (_bwSet)
                {
                    _bwH = Motion(_backwardR, _bwH);
                    _bwV = Motion(_backwardR, _bwV);
                }

                if (_bad)
                {
                    return;
                }

                Predict();
            }

            int cbp = (mbType & 0x02) != 0 ? Vlc(TreeCbp) : intra ? 0x3F : 0;
            int mask = 0x20;
            for (int block = 0; block < 6; block++, mask >>= 1)
            {
                if ((cbp & mask) != 0)
                {
                    DecodeBlock(block, intra);
                    if (_bad)
                    {
                        return;
                    }
                }
            }
        }

        private int Motion(int rSize, int value)
        {
            int fscale = 1 << rSize;
            int code = Vlc(TreeMotion);
            int delta = code;
            if (code != 0 && fscale != 1)
            {
                int r = Read(rSize);
                delta = ((Math.Abs(code) - 1) << rSize) + r + 1;
                if (code < 0)
                {
                    delta = -delta;
                }
            }

            value += delta;
            if (value > (fscale << 4) - 1)
            {
                value -= fscale << 5;
            }
            else if (value < -(fscale << 4))
            {
                value += fscale << 5;
            }

            return value;
        }

        private void Predict()
        {
            int fh = _fwH, fv = _fwV;
            if (_forwardFull)
            {
                fh <<= 1;
                fv <<= 1;
            }

            if (_type == PictureB)
            {
                int bh = _bwH, bv = _bwV;
                if (_backwardFull)
                {
                    bh <<= 1;
                    bv <<= 1;
                }

                if (_fwSet)
                {
                    CopyMacroblock(_forward!, fh, fv, false);
                    if (_bwSet)
                    {
                        CopyMacroblock(_backwardRef!, bh, bv, true);
                    }
                }
                else
                {
                    CopyMacroblock(_backwardRef!, bh, bv, false);
                }
            }
            else
            {
                CopyMacroblock(_forward!, fh, fv, false);
            }
        }

        private void CopyMacroblock(byte[][] source, int h, int v, bool average)
        {
            CopyBlock(source[0], Y, _lumaWidth, 16, h, v, average);
            // C division truncates toward zero.
            int ch = h / 2, cv = v / 2;
            CopyBlock(source[1], Cb, _chromaWidth, 8, ch, cv, average);
            CopyBlock(source[2], Cr, _chromaWidth, 8, ch, cv, average);
        }

        private void CopyBlock(byte[] s, byte[] d, int dw, int size, int h, int v, bool average)
        {
            int si = (_row * size + (v >> 1)) * dw + _col * size + (h >> 1);
            int di = (_row * dw + _col) * size;
            int maxAddress = dw * (_mbHeight * size - size + 1) - size;
            if (si < 0 || si > maxAddress || di > maxAddress)
            {
                return;
            }

            int skip = dw - size;
            int mode = ((h & 1) << 1) | (v & 1);
            for (int y = 0; y < size; y++, si += skip, di += skip)
            {
                for (int x = 0; x < size; x++, si++, di++)
                {
                    int p = mode switch
                    {
                        0 => s[si],
                        1 => (s[si] + s[si + dw] + 1) >> 1,
                        2 => (s[si] + s[si + 1] + 1) >> 1,
                        _ => (s[si] + s[si + 1] + s[si + dw] + s[si + dw + 1] + 2) >> 2,
                    };
                    d[di] = (byte)(average ? (d[di] + p + 1) >> 1 : p);
                }
            }
        }

        private void DecodeBlock(int block, bool intra)
        {
            int[] bd = _block;
            byte[] b = _bytes;
            int n = 0;
            int[] quantMatrix;

            if (intra)
            {
                int predictor = block < 4 ? _dc0 : block == 4 ? _dc1 : _dc2;
                int size = Vlc(block < 4 ? TreeDcLuma : TreeDcChroma);
                int dc = predictor;
                if (size > 0)
                {
                    int differential = Read(size);
                    dc = (differential & (1 << (size - 1))) != 0
                        ? predictor + differential
                        : predictor + ((-(1 << size)) | (differential + 1));
                }

                if (block < 4)
                {
                    _dc0 = dc;
                }
                else if (block == 4)
                {
                    _dc1 = dc;
                }
                else
                {
                    _dc2 = dc;
                }

                bd[0] = dc << 8;
                quantMatrix = _intraQuant;
                n = 1;
            }
            else
            {
                quantMatrix = _nonIntraQuant;
            }

            int quant = _quant;
            while (true)
            {
                int p = _pos;
                int node = 0;
                int coeff;
                while (true)
                {
                    int e = TreeDct[(node << 1) | ((b[p >> 3] >> (7 - (p & 7))) & 1)];
                    p++;
                    if ((e & 1) == 1)
                    {
                        coeff = e >> 1;
                        break;
                    }

                    if (e == 0)
                    {
                        _pos = p;
                        _bad = true;
                        Array.Clear(bd);
                        return;
                    }

                    node = e >> 1;
                }

                _pos = p;
                if (coeff == 1 && n > 0)
                {
                    // "10" ends the block; "11" is run 0, level 1.
                    int next = (b[p >> 3] >> (7 - (p & 7))) & 1;
                    _pos = p + 1;
                    if (next == 0)
                    {
                        break;
                    }
                }

                int run, level;
                if (coeff == -1)
                {
                    run = Read(6);
                    level = Read(8);
                    if (level == 0)
                    {
                        level = Read(8);
                    }
                    else if (level == 128)
                    {
                        level = Read(8) - 256;
                    }
                    else if (level > 128)
                    {
                        level -= 256;
                    }
                }
                else
                {
                    run = coeff >> 8;
                    level = coeff & 0xFF;
                    if (Bit() == 1)
                    {
                        level = -level;
                    }
                }

                n += run;
                if (n < 0 || n >= 64)
                {
                    _bad = true;
                    Array.Clear(bd);
                    return;
                }

                int z = ZigZag[n];
                n++;
                level <<= 1;
                if (!intra)
                {
                    level += level < 0 ? -1 : 1;
                }

                level = (level * quant * quantMatrix[z]) >> 4;
                if ((level & 1) == 0)
                {
                    level -= level > 0 ? 1 : -1;
                }

                level = Math.Clamp(level, -2048, 2047);
                bd[z] = level * Premultiplier[z];
            }

            byte[] d;
            int dw, di;
            if (block < 4)
            {
                d = Y;
                dw = _lumaWidth;
                di = (_row * dw + _col) << 4;
                if ((block & 1) != 0)
                {
                    di += 8;
                }

                if ((block & 2) != 0)
                {
                    di += dw << 3;
                }
            }
            else
            {
                d = block == 4 ? Cb : Cr;
                dw = _chromaWidth;
                di = (_row * dw + _col) << 3;
            }

            int skip = dw - 8;
            if (n == 1)
            {
                int dcValue = (bd[0] + 128) >> 8;
                bd[0] = 0;
                for (int y = 0; y < 8; y++, di += skip)
                {
                    for (int x = 0; x < 8; x++, di++)
                    {
                        d[di] = Clamp(intra ? dcValue : d[di] + dcValue);
                    }
                }
            }
            else
            {
                Idct(bd);
                int si = 0;
                for (int y = 0; y < 8; y++, di += skip)
                {
                    for (int x = 0; x < 8; x++, di++, si++)
                    {
                        d[di] = Clamp(intra ? bd[si] : d[di] + bd[si]);
                        bd[si] = 0;
                    }
                }
            }
        }

        private static byte Clamp(int value) => (byte)(value < 0 ? 0 : value > 255 ? 255 : value);

        private static void Idct(int[] b)
        {
            int b1, b3, b4, b6, b7, t1, t2, m0, x0, x1, x2, x3, x4, y3, y4, y5, y6, y7;
            for (int i = 0; i < 8; i++)
            {
                b1 = b[32 + i];
                b3 = b[16 + i] + b[48 + i];
                b4 = b[40 + i] - b[24 + i];
                t1 = b[8 + i] + b[56 + i];
                t2 = b[24 + i] + b[40 + i];
                b6 = b[8 + i] - b[56 + i];
                b7 = t1 + t2;
                m0 = b[i];
                x4 = ((b6 * 473 - b4 * 196 + 128) >> 8) - b7;
                x0 = x4 - (((t1 - t2) * 362 + 128) >> 8);
                x1 = m0 - b1;
                x2 = (((b[16 + i] - b[48 + i]) * 362 + 128) >> 8) - b3;
                x3 = m0 + b1;
                y3 = x1 + x2;
                y4 = x3 + b3;
                y5 = x1 - x2;
                y6 = x3 - b3;
                y7 = -x0 - ((b4 * 473 + b6 * 196 + 128) >> 8);
                b[i] = b7 + y4;
                b[8 + i] = x4 + y3;
                b[16 + i] = y5 - x0;
                b[24 + i] = y6 - y7;
                b[32 + i] = y6 + y7;
                b[40 + i] = x0 + y5;
                b[48 + i] = y3 - x4;
                b[56 + i] = y4 - b7;
            }

            for (int i = 0; i < 64; i += 8)
            {
                b1 = b[4 + i];
                b3 = b[2 + i] + b[6 + i];
                b4 = b[5 + i] - b[3 + i];
                t1 = b[1 + i] + b[7 + i];
                t2 = b[3 + i] + b[5 + i];
                b6 = b[1 + i] - b[7 + i];
                b7 = t1 + t2;
                m0 = b[i];
                x4 = ((b6 * 473 - b4 * 196 + 128) >> 8) - b7;
                x0 = x4 - (((t1 - t2) * 362 + 128) >> 8);
                x1 = m0 - b1;
                x2 = (((b[2 + i] - b[6 + i]) * 362 + 128) >> 8) - b3;
                x3 = m0 + b1;
                y3 = x1 + x2;
                y4 = x3 + b3;
                y5 = x1 - x2;
                y6 = x3 - b3;
                y7 = -x0 - ((b4 * 473 + b6 * 196 + 128) >> 8);
                b[i] = (b7 + y4 + 128) >> 8;
                b[1 + i] = (x4 + y3 + 128) >> 8;
                b[2 + i] = (y5 - x0 + 128) >> 8;
                b[3 + i] = (y6 - y7 + 128) >> 8;
                b[4 + i] = (y6 + y7 + 128) >> 8;
                b[5 + i] = (x0 + y5 + 128) >> 8;
                b[6 + i] = (y3 - x4 + 128) >> 8;
                b[7 + i] = (y4 - b7 + 128) >> 8;
            }
        }
    }

    // --- Tables (ISO/IEC 11172-2 Annex B) ----------------------------------------
    // Binary trees: node n's children are tree[2n] and tree[2n + 1]. An odd entry is a
    // leaf holding value << 1 | 1; an even, non-zero entry is the next node << 1; 0 marks
    // an invalid code. DCT values are run << 8 | level, -1 is the escape code.

    private static readonly int[] ZigZag =
    {
        0, 1, 8, 16, 9, 2, 3, 10, 17, 24, 32, 25, 18, 11, 4, 5, 12, 19, 26, 33,
        40, 48, 41, 34, 27, 20, 13, 6, 7, 14, 21, 28, 35, 42, 49, 56, 57, 50, 43, 36,
        29, 22, 15, 23, 30, 37, 44, 51, 58, 59, 52, 45, 38, 31, 39, 46, 53, 60, 61, 54,
        47, 55, 62, 63,
    };

    private static readonly int[] IntraQuantDefault =
    {
        8, 16, 19, 22, 26, 27, 29, 34, 16, 16, 22, 24, 27, 29, 34, 37, 19, 22, 26, 27,
        29, 34, 34, 38, 22, 22, 26, 27, 29, 34, 37, 40, 22, 26, 27, 29, 32, 35, 40, 48,
        26, 27, 29, 32, 35, 40, 48, 58, 26, 27, 29, 34, 38, 46, 56, 69, 27, 29, 35, 38,
        46, 56, 69, 83,
    };

    private static readonly int[] Premultiplier =
    {
        32, 44, 42, 38, 32, 25, 17, 9, 44, 62, 58, 52, 44, 35, 24, 12, 42, 58, 55, 49,
        42, 33, 23, 12, 38, 52, 49, 44, 38, 30, 20, 10, 32, 44, 42, 38, 32, 25, 17, 9,
        25, 35, 33, 30, 25, 20, 14, 7, 17, 24, 23, 20, 17, 14, 9, 5, 9, 12, 12, 10,
        9, 7, 5, 2,
    };

    private static readonly int[] TreeIncrement =
    {
        2, 3, 6, 4, 7, 5, 10, 8, 11, 9, 14, 12, 15, 13, 26, 16, 20, 18, 19, 17,
        24, 22, 23, 21, 27, 25, 50, 28, 32, 30, 31, 29, 40, 34, 38, 36, 35, 33, 39, 37,
        44, 42, 43, 41, 48, 46, 47, 45, 51, 49, 68, 52, 0, 54, 62, 56, 60, 58, 55, 53,
        59, 57, 66, 64, 63, 61, 67, 65, 0, 70, 76, 72, 0, 74, 0, 69, 78, 0, 71, 0,
    };

    private static readonly int[] TreeTypeI =
    {
        2, 3, 0, 35,
    };

    private static readonly int[] TreeTypeP =
    {
        2, 21, 4, 5, 6, 17, 10, 8, 53, 3, 12, 37, 0, 35,
    };

    private static readonly int[] TreeTypeB =
    {
        4, 2, 25, 29, 8, 6, 9, 13, 12, 10, 17, 21, 16, 14, 61, 3, 20, 18, 45, 53,
        0, 35,
    };

    private static readonly int[] TreeCbp =
    {
        18, 2, 8, 4, 6, 121, 17, 9, 12, 10, 65, 33, 16, 14, 97, 25, 81, 41, 34, 20,
        28, 22, 26, 24, 89, 57, 113, 105, 32, 30, 123, 3, 125, 5, 58, 36, 44, 38, 42, 40,
        73, 49, 127, 7, 52, 46, 50, 48, 19, 11, 67, 35, 56, 54, 21, 13, 69, 37, 90, 60,
        76, 62, 70, 64, 68, 66, 23, 15, 71, 39, 74, 72, 99, 27, 83, 43, 84, 78, 82, 80,
        101, 29, 85, 45, 88, 86, 103, 31, 87, 47, 106, 92, 100, 94, 98, 96, 75, 51, 77, 53,
        104, 102, 91, 59, 115, 107, 114, 108, 112, 110, 93, 61, 117, 109, 122, 116, 120, 118, 95, 63,
        119, 111, 0, 124, 79, 55,
    };

    private static readonly int[] TreeMotion =
    {
        2, 1, 6, 4, 3, -1, 10, 8, 5, -3, 14, 12, 7, -5, 26, 16, 20, 18, 9, -7,
        24, 22, 11, -9, 13, -11, 50, 28, 32, 30, 15, -13, 40, 34, 38, 36, 17, -15, 19, -17,
        44, 42, 21, -19, 48, 46, 23, -21, 25, -23, 0, 52, 0, 54, 62, 56, 60, 58, 27, -25,
        29, -27, 66, 64, 31, -29, 33, -31,
    };

    private static readonly int[] TreeDcLuma =
    {
        6, 2, 4, 8, 1, 7, 3, 5, 9, 10, 11, 12, 13, 14, 15, 16, 17, 0,
    };

    private static readonly int[] TreeDcChroma =
    {
        2, 4, 1, 3, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 0,
    };

    private static readonly int[] TreeDct =
    {
        2, 3, 8, 4, 6, 515, 5, 1027, 16, 10, 12, 14, 32, 7, 2051, 1539, 24, 18, 22, 20,
        517, 2563, 3587, 3075, 46, 26, 30, 28, 9, 4099, 1029, 4611, 38, 34, 42, 36, 11, 5123, 40, 44,
        6659, 13, 1541, 519, 6147, 5635, 48, -1, 64, 50, 52, 56, 62, 54, 15, 1031, 58, 60, 521, 7683,
        7171, 2053, 8195, 2565, 96, 66, 78, 68, 74, 70, 72, 92, 1543, 17, 76, 86, 19, 9731, 80, 88,
        84, 82, 2055, 21, 23, 4101, 9219, 523, 90, 94, 1033, 3589, 3077, 8707, 10755, 10243, 128, 98, 108, 100,
        102, 122, 106, 104, 25, 13315, 29, 27, 116, 110, 114, 112, 525, 31, 1035, 527, 120, 118, 2567, 1545,
        5125, 4613, 126, 124, 11779, 11267, 12803, 12291, 160, 130, 146, 132, 140, 134, 138, 136, 35, 33, 39, 37,
        144, 142, 43, 41, 47, 45, 154, 148, 152, 150, 51, 49, 55, 53, 158, 156, 59, 57, 63, 61,
        192, 162, 170, 164, 166, 184, 168, 190, 65, 541, 178, 172, 176, 174, 69, 67, 73, 71, 182, 180,
        77, 75, 81, 79, 188, 186, 531, 529, 535, 533, 539, 537, 0, 194, 196, 208, 198, 204, 202, 200,
        545, 543, 549, 547, 206, 216, 3079, 8197, 210, 218, 214, 212, 5637, 15875, 6661, 6149, 7685, 7173, 222, 220,
        14339, 13827, 15363, 14851,
    };
}
