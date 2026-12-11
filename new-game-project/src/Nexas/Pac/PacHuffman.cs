using System;
using System.IO;

namespace Nexas.Pac;

/// <summary>
/// The Huffman coder NeXAS uses for PAC file tables.
/// The tree is stored in front of the data: a 1 bit is an inner node (left subtree, then right
/// subtree), a 0 bit is a leaf followed by an 8-bit symbol. Bits are read most significant first.
/// While decoding, a 0 bit takes the left branch and a 1 bit takes the right one.
/// </summary>
internal static class PacHuffman
{
    private const int MaxNodes = 512;

    public static byte[] Decode(ReadOnlySpan<byte> packed, int outputLength)
    {
        var reader = new BitReader(packed);
        var left = new int[MaxNodes];
        var right = new int[MaxNodes];
        int next = 256;

        int root = ReadTree(ref reader, left, right, ref next);

        var output = new byte[outputLength];
        for (int i = 0; i < outputLength; i++)
        {
            int node = root;
            while (node >= 256)
            {
                node = reader.ReadBit() != 0 ? right[node] : left[node];
            }

            output[i] = (byte)node;
        }

        return output;
    }

    private static int ReadTree(ref BitReader reader, int[] left, int[] right, ref int next)
    {
        if (reader.ReadBit() == 0)
        {
            return reader.ReadBits(8);
        }

        int node = next++;
        if (node >= MaxNodes)
        {
            throw new InvalidDataException("Huffman tree has too many nodes");
        }

        left[node] = ReadTree(ref reader, left, right, ref next);
        right[node] = ReadTree(ref reader, left, right, ref next);
        return node;
    }

    private ref struct BitReader
    {
        private readonly ReadOnlySpan<byte> _data;
        private int _position;
        private int _bitsLeft;
        private int _current;

        public BitReader(ReadOnlySpan<byte> data)
        {
            _data = data;
            _position = 0;
            _bitsLeft = 0;
            _current = 0;
        }

        public int ReadBit()
        {
            if (_bitsLeft == 0)
            {
                if (_position >= _data.Length)
                {
                    throw new InvalidDataException("Huffman data ended early");
                }

                _current = _data[_position++];
                _bitsLeft = 8;
            }

            _bitsLeft--;
            return (_current >> _bitsLeft) & 1;
        }

        public int ReadBits(int count)
        {
            int value = 0;
            for (int i = 0; i < count; i++)
            {
                value = (value << 1) | ReadBit();
            }

            return value;
        }
    }
}
