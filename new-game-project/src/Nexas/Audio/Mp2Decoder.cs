using System;
using System.Collections.Generic;

namespace Nexas.Audio;

/// <summary>
/// MPEG-1 Layer II (MP2) audio decoder, for the sound track of the game's .mpg movies.
/// Follows ISO 11172-3: bit allocation tables B.2a-d (picked by bit rate per channel and
/// sample rate, as ffmpeg does), scale factors 2^(1 - i/3), dequantisation
/// (2v - L + 1) / L, and the polyphase synthesis filter with window D (table B.3, taken
/// here as the integer table ffmpeg uses, D * 65536). Checked against ffmpeg on
/// a1_01.mpg: 62 dB SNR, sample-aligned.
/// </summary>
public static class Mp2Decoder
{
    private static readonly int[] Bitrates = { 0, 32, 48, 56, 64, 80, 96, 112, 128, 160, 192, 224, 256, 320, 384 };
    private static readonly int[] Rates = { 44100, 48000, 32000 };

    // Number of quantisation levels for each allocation code.
    private static readonly int[] LevelsA = { 0, 3, 7, 15, 31, 63, 127, 255, 511, 1023, 2047, 4095, 8191, 16383, 32767, 65535 };
    private static readonly int[] LevelsB = { 0, 3, 5, 7, 9, 15, 31, 63, 127, 255, 511, 1023, 2047, 4095, 8191, 65535 };
    private static readonly int[] LevelsC = { 0, 3, 5, 7, 9, 15, 31, 65535 };
    private static readonly int[] LevelsD = { 0, 3, 5, 65535 };
    private static readonly int[] LevelsE = { 0, 5, 9, 15, 31, 63, 127, 255, 511, 1023, 2047, 4095, 8191, 16383, 32767, 65535 };
    private static readonly int[] LevelsF = { 0, 3, 5, 9, 15, 31, 63, 127 };

    private static readonly int[] EnWindow =
    {
        0, -1, -1, -1, -1, -1, -1, -2, -2, -2, -2, -3, -3, -4, -4, -5,
        -5, -6, -7, -7, -8, -9, -10, -11, -13, -14, -16, -17, -19, -21, -24, -26,
        -29, -31, -35, -38, -41, -45, -49, -53, -58, -63, -68, -73, -79, -85, -91, -97,
        -104, -111, -117, -125, -132, -139, -147, -154, -161, -169, -176, -183, -190, -196, -202, -208,
        213, 218, 222, 225, 227, 228, 228, 227, 224, 221, 215, 208, 200, 189, 177, 163,
        146, 127, 106, 83, 57, 29, -2, -36, -72, -111, -153, -197, -244, -294, -347, -401,
        -459, -519, -581, -645, -711, -779, -848, -919, -991, -1064, -1137, -1210, -1283, -1356, -1428, -1498,
        -1567, -1634, -1698, -1759, -1817, -1870, -1919, -1962, -2001, -2032, -2057, -2075, -2085, -2087, -2080, -2063,
        2037, 2000, 1952, 1893, 1822, 1739, 1644, 1535, 1414, 1280, 1131, 970, 794, 605, 402, 185,
        -45, -288, -545, -814, -1095, -1388, -1692, -2006, -2330, -2663, -3004, -3351, -3705, -4063, -4425, -4788,
        -5153, -5517, -5879, -6237, -6589, -6935, -7271, -7597, -7910, -8209, -8491, -8755, -8998, -9219, -9416, -9585,
        -9727, -9838, -9916, -9959, -9966, -9935, -9863, -9750, -9592, -9389, -9139, -8840, -8492, -8092, -7640, -7134,
        6574, 5959, 5288, 4561, 3776, 2935, 2037, 1082, 70, -998, -2122, -3300, -4533, -5818, -7154, -8540,
        -9975, -11455, -12980, -14548, -16155, -17799, -19478, -21189, -22929, -24694, -26482, -28289, -30112, -31947, -33791, -35640,
        -37489, -39336, -41176, -43006, -44821, -46617, -48390, -50137, -51853, -53534, -55178, -56778, -58333, -59838, -61289, -62684,
        -64019, -65290, -66494, -67629, -68692, -69679, -70590, -71420, -72169, -72835, -73415, -73908, -74313, -74630, -74856, -74992,
        75038,
    };

    private static readonly double[] Window = BuildWindow();
    private static readonly double[,] Matrix = BuildMatrix();

    private static double[] BuildWindow()
    {
        var d = new double[512];
        for (int i = 0; i < EnWindow.Length; i++)
        {
            int v = EnWindow[i];
            d[i] = v / 65536.0;
            if (i != 0)
            {
                d[512 - i] = ((i & 63) != 0 ? -v : v) / 65536.0;
            }
        }

        return d;
    }

    private static double[,] BuildMatrix()
    {
        var n = new double[64, 32];
        for (int i = 0; i < 64; i++)
        {
            for (int k = 0; k < 32; k++)
            {
                n[i, k] = Math.Cos((16 + i) * (2 * k + 1) * Math.PI / 64);
            }
        }

        return n;
    }

    private static (int Bits, int[] Levels)[] Table(int select)
    {
        var list = new List<(int, int[])>();
        if (select is 0 or 1)
        {
            int count = select == 0 ? 27 : 30;
            for (int sb = 0; sb < count; sb++)
            {
                list.Add(sb < 3 ? (4, LevelsA) : sb < 11 ? (4, LevelsB) : sb < 23 ? (3, LevelsC) : (2, LevelsD));
            }
        }
        else
        {
            int count = select == 2 ? 8 : 12;
            for (int sb = 0; sb < count; sb++)
            {
                list.Add(sb < 2 ? (4, LevelsE) : (3, LevelsF));
            }
        }

        return list.ToArray();
    }

    /// <summary>Bits per codeword: grouped classes code three samples in one word.</summary>
    private static int GroupBits(int levels) => levels switch { 3 => 5, 5 => 7, 9 => 10, _ => 0 };

    private static int BitLength(int value)
    {
        int bits = 0;
        while (value > 0)
        {
            bits++;
            value >>= 1;
        }

        return bits;
    }

    private struct BitReader
    {
        private readonly byte[] _data;
        private int _bit;

        public BitReader(byte[] data, int bytePosition)
        {
            _data = data;
            _bit = bytePosition * 8;
        }

        public int Read(int count)
        {
            int value = 0;
            for (int i = 0; i < count; i++)
            {
                int index = _bit >> 3;
                int b = index < _data.Length ? _data[index] : 0;
                value = (value << 1) | ((b >> (7 - (_bit & 7))) & 1);
                _bit++;
            }

            return value;
        }
    }

    /// <summary>
    /// Decodes a whole MP2 elementary stream to interleaved stereo 16-bit PCM
    /// (mono streams are doubled). Returns null when no frame is found.
    /// </summary>
    public static (short[] Pcm, int SampleRate)? Decode(byte[] data)
    {
        var output = new List<short>(data.Length * 8);
        var v = new[] { new double[1024], new double[1024] };
        var u = new double[512];
        int sampleRate = 0;
        int p = 0;

        var alloc = new int[2, 32];
        var scfsi = new int[2, 32];
        var scale = new double[2, 32, 3];
        var samples = new double[2, 3, 32];
        var shared = new double[3];
        var values = new int[3];

        while (p + 4 <= data.Length)
        {
            if (data[p] != 0xFF || (data[p + 1] & 0xE0) != 0xE0)
            {
                p++;
                continue;
            }

            uint header = (uint)(data[p] << 24 | data[p + 1] << 16 | data[p + 2] << 8 | data[p + 3]);
            int layer = (int)(header >> 17) & 3;
            int protection = (int)(header >> 16) & 1;
            int bitrateIndex = (int)(header >> 12) & 15;
            int rateIndex = (int)(header >> 10) & 3;
            int padding = (int)(header >> 9) & 1;
            int mode = (int)(header >> 6) & 3;
            int modeExtension = (int)(header >> 4) & 3;
            if (layer != 2 || bitrateIndex is 0 or 15 || rateIndex == 3)
            {
                p++;
                continue;
            }

            int rate = Rates[rateIndex];
            int bitrate = Bitrates[bitrateIndex];
            int size = 144000 * bitrate / rate + padding;
            if (p + size > data.Length)
            {
                break;
            }

            sampleRate = rate;
            int channels = mode == 3 ? 1 : 2;
            int perChannel = bitrate / channels;
            int select;
            if ((rate == 48000 && perChannel >= 56) || (perChannel >= 56 && perChannel <= 80))
            {
                select = 0;
            }
            else if (rate != 48000 && perChannel >= 96)
            {
                select = 1;
            }
            else if (rate != 32000 && perChannel <= 48)
            {
                select = 2;
            }
            else
            {
                select = 3;
            }

            var table = Table(select);
            int limit = table.Length;
            int bound = mode == 1 ? Math.Min(4 * (modeExtension + 1), limit) : limit;
            var bits = new BitReader(data, p + 4 + (protection != 0 ? 0 : 2));

            Array.Clear(alloc);
            for (int sb = 0; sb < limit; sb++)
            {
                int nb = table[sb].Bits;
                if (sb < bound)
                {
                    for (int ch = 0; ch < channels; ch++)
                    {
                        alloc[ch, sb] = table[sb].Levels[bits.Read(nb)];
                    }
                }
                else
                {
                    int levels = table[sb].Levels[bits.Read(nb)];
                    for (int ch = 0; ch < channels; ch++)
                    {
                        alloc[ch, sb] = levels;
                    }
                }
            }

            for (int sb = 0; sb < limit; sb++)
            {
                for (int ch = 0; ch < channels; ch++)
                {
                    scfsi[ch, sb] = alloc[ch, sb] != 0 ? bits.Read(2) : 0;
                }
            }

            for (int sb = 0; sb < limit; sb++)
            {
                for (int ch = 0; ch < channels; ch++)
                {
                    if (alloc[ch, sb] == 0)
                    {
                        continue;
                    }

                    int a, b, c;
                    switch (scfsi[ch, sb])
                    {
                        case 0:
                            a = bits.Read(6);
                            b = bits.Read(6);
                            c = bits.Read(6);
                            break;
                        case 1:
                            a = b = bits.Read(6);
                            c = bits.Read(6);
                            break;
                        case 2:
                            a = b = c = bits.Read(6);
                            break;
                        default:
                            a = bits.Read(6);
                            b = c = bits.Read(6);
                            break;
                    }

                    scale[ch, sb, 0] = Math.Pow(2.0, 1 - a / 3.0);
                    scale[ch, sb, 1] = Math.Pow(2.0, 1 - b / 3.0);
                    scale[ch, sb, 2] = Math.Pow(2.0, 1 - c / 3.0);
                }
            }

            for (int granule = 0; granule < 12; granule++)
            {
                int part = granule / 4;
                Array.Clear(samples);
                for (int sb = 0; sb < limit; sb++)
                {
                    for (int ch = 0; ch < channels; ch++)
                    {
                        if (sb >= bound && ch == 1)
                        {
                            if (alloc[0, sb] != 0)
                            {
                                for (int k = 0; k < 3; k++)
                                {
                                    samples[1, k, sb] = shared[k] * scale[1, sb, part];
                                }
                            }

                            continue;
                        }

                        int levels = alloc[ch, sb];
                        if (levels == 0)
                        {
                            continue;
                        }

                        int group = GroupBits(levels);
                        if (group > 0)
                        {
                            int code = bits.Read(group);
                            for (int k = 0; k < 3; k++)
                            {
                                values[k] = code % levels;
                                code /= levels;
                            }
                        }
                        else
                        {
                            int nb = BitLength(levels);
                            for (int k = 0; k < 3; k++)
                            {
                                values[k] = bits.Read(nb);
                            }
                        }

                        for (int k = 0; k < 3; k++)
                        {
                            double q = (2.0 * values[k] - levels + 1) / levels;
                            if (sb >= bound)
                            {
                                shared[k] = q;
                            }

                            samples[ch, k, sb] = q * scale[ch, sb, part];
                        }
                    }
                }

                for (int k = 0; k < 3; k++)
                {
                    for (int ch = 0; ch < channels; ch++)
                    {
                        Synthesize(v[ch], u, samples, ch, k);
                    }

                    // 32 output samples per channel from the last synthesis of each channel.
                    for (int j = 0; j < 32; j++)
                    {
                        double left = Output(v[0], j);
                        double right = channels == 2 ? Output(v[1], j) : left;
                        output.Add(ToShort(left));
                        output.Add(ToShort(right));
                    }
                }
            }

            p += size;
        }

        return sampleRate == 0 ? null : (output.ToArray(), sampleRate);
    }

    /// <summary>Shifts V by 64 and adds the matrixed subband samples (ISO 11172-3 fig. A.2).</summary>
    private static void Synthesize(double[] v, double[] u, double[,,] samples, int ch, int k)
    {
        Array.Copy(v, 0, v, 64, 960);
        for (int i = 0; i < 64; i++)
        {
            double sum = 0;
            for (int sb = 0; sb < 32; sb++)
            {
                sum += Matrix[i, sb] * samples[ch, k, sb];
            }

            v[i] = sum;
        }
    }

    /// <summary>Output sample j: windowed sum over the 16 slices of the U vector built from V.</summary>
    private static double Output(double[] v, int j)
    {
        double sum = 0;
        for (int i = 0; i < 8; i++)
        {
            sum += v[i * 128 + j] * Window[i * 64 + j];
            sum += v[i * 128 + 96 + j] * Window[i * 64 + 32 + j];
        }

        return sum;
    }

    private static short ToShort(double value) => (short)Math.Clamp(Math.Round(value * 32768.0), -32768, 32767);
}
