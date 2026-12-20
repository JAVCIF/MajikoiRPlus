using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Godot;

namespace MajikoiRPlus.Game;

public static class GameIcon
{
    private const int ResourceIcon = 3;
    private const int ResourceGroupIcon = 14;

    private static readonly string[] Tools =
    {
        "filechk", "launcher", "setup", "startuptool", "uninstall", "directxcheck", "start", "dxsetup", "fontsetup",
    };

    public static Image? ForDirectory(string? directory)
    {
        if (directory == null || !Directory.Exists(directory))
        {
            return null;
        }

        var candidates = new List<string>();
        string main = Nexas.Pac.GamePath.Resolve(directory, "main.bin");
        if (File.Exists(main))
        {
            candidates.Add(main);
        }

        candidates.AddRange(Directory.GetFiles(directory, "*.exe", Nexas.Pac.GamePath.AnyCase)
            .Where(path =>
            {
                string name = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
                return !Tools.Contains(name) && !name.Contains("patch") && !name.Contains("uninst");
            })
            // Fork: en la Special Edition hay un exe por juego (まじこいA－1..5); va primero el del abierto.
            .OrderByDescending(path => GameData.SeGame > 0 &&
                GameData.SeGamePac(Path.GetFileNameWithoutExtension(path)) == GameData.SeGame)
            .ThenByDescending(path => new FileInfo(path).Length));

        foreach (string path in candidates)
        {
            try
            {
                Image? icon = FromProgram(path);
                if (icon != null)
                {
                    return icon;
                }
            }
            catch (Exception)
            {
            }
        }

        return null;
    }

    public static Image? FromProgram(string path)
    {
        byte[] data = File.ReadAllBytes(path);
        if (data.Length < 0x40 || data[0] != 'M' || data[1] != 'Z')
        {
            return null;
        }

        int pe = BitConverter.ToInt32(data, 0x3C);
        if (pe <= 0 || pe + 24 > data.Length || BitConverter.ToUInt32(data, pe) != 0x4550)
        {
            return null;
        }

        int sections = BitConverter.ToUInt16(data, pe + 6);
        int optionalSize = BitConverter.ToUInt16(data, pe + 20);
        int optional = pe + 24;
        bool plus = BitConverter.ToUInt16(data, optional) == 0x20B;
        int directories = optional + (plus ? 112 : 96);
        uint resourceRva = BitConverter.ToUInt32(data, directories + 2 * 8);
        if (resourceRva == 0)
        {
            return null;
        }

        var table = new List<(uint Va, uint Size, uint Raw)>();
        for (int i = 0; i < sections; i++)
        {
            int at = optional + optionalSize + i * 40;
            uint virtualSize = BitConverter.ToUInt32(data, at + 8);
            uint va = BitConverter.ToUInt32(data, at + 12);
            uint rawSize = BitConverter.ToUInt32(data, at + 16);
            uint raw = BitConverter.ToUInt32(data, at + 20);
            table.Add((va, Math.Max(virtualSize, rawSize), raw));
        }

        int Offset(uint rva)
        {
            foreach (var (va, size, raw) in table)
            {
                if (rva >= va && rva < va + size)
                {
                    return (int)(rva - va + raw);
                }
            }

            return -1;
        }

        int root = Offset(resourceRva);
        if (root < 0)
        {
            return null;
        }

        IEnumerable<(uint Id, uint Target)> Entries(int at)
        {
            int named = BitConverter.ToUInt16(data, at + 12);
            int numbered = BitConverter.ToUInt16(data, at + 14);
            for (int i = 0; i < named + numbered; i++)
            {
                int entry = at + 16 + i * 8;
                yield return (BitConverter.ToUInt32(data, entry), BitConverter.ToUInt32(data, entry + 4));
            }
        }

        Dictionary<uint, byte[]> Resources(int type)
        {
            var found = new Dictionary<uint, byte[]>();
            foreach (var (id, target) in Entries(root))
            {
                if (id != type || (target & 0x80000000) == 0)
                {
                    continue;
                }

                foreach (var (name, nameTarget) in Entries(root + (int)(target & 0x7FFFFFFF)))
                {
                    if ((nameTarget & 0x80000000) == 0)
                    {
                        continue;
                    }

                    foreach (var (_, leaf) in Entries(root + (int)(nameTarget & 0x7FFFFFFF)))
                    {
                        int entry = root + (int)(leaf & 0x7FFFFFFF);
                        int at = Offset(BitConverter.ToUInt32(data, entry));
                        int size = (int)BitConverter.ToUInt32(data, entry + 4);
                        if (at >= 0 && at + size <= data.Length && !found.ContainsKey(name))
                        {
                            found[name] = data.AsSpan(at, size).ToArray();
                        }
                    }
                }
            }

            return found;
        }

        Dictionary<uint, byte[]> groups = Resources(ResourceGroupIcon);
        if (groups.Count == 0)
        {
            return null;
        }

        Dictionary<uint, byte[]> icons = Resources(ResourceIcon);
        byte[] group = groups.OrderBy(pair => pair.Key).First().Value;
        int count = BitConverter.ToUInt16(group, 4);
        uint best = 0;
        int bestScore = -1;
        for (int i = 0; i < count && 6 + i * 14 + 14 <= group.Length; i++)
        {
            int at = 6 + i * 14;
            int width = group[at] == 0 ? 256 : group[at];
            int bits = BitConverter.ToUInt16(group, at + 6);
            uint id = BitConverter.ToUInt16(group, at + 12);
            int score = width * 64 + bits;
            if (icons.ContainsKey(id) && score > bestScore)
            {
                bestScore = score;
                best = id;
            }
        }

        return bestScore < 0 ? null : Decode(icons[best]);
    }

    private static Image? Decode(byte[] icon)
    {
        if (icon.Length > 8 && icon[0] == 0x89 && icon[1] == 'P' && icon[2] == 'N' && icon[3] == 'G')
        {
            var png = new Image();
            return png.LoadPngFromBuffer(icon) == Error.Ok ? png : null;
        }

        int header = BitConverter.ToInt32(icon, 0);
        int width = BitConverter.ToInt32(icon, 4);
        int height = BitConverter.ToInt32(icon, 8) / 2;
        int bits = BitConverter.ToUInt16(icon, 14);
        if (width <= 0 || height <= 0 || width > 1024 || height > 1024)
        {
            return null;
        }

        int colours = BitConverter.ToInt32(icon, 32);
        if (bits <= 8 && colours == 0)
        {
            colours = 1 << bits;
        }

        int palette = header;
        int pixels = palette + (bits <= 8 ? colours * 4 : 0);
        int stride = ((width * bits + 31) / 32) * 4;
        int maskStride = ((width + 31) / 32) * 4;
        int mask = pixels + stride * height;
        var rgba = new byte[width * height * 4];
        bool anyAlpha = false;
        for (int y = 0; y < height; y++)
        {
            int row = pixels + (height - 1 - y) * stride;
            for (int x = 0; x < width; x++)
            {
                byte r, g, b, a = 255;
                switch (bits)
                {
                    case 32:
                    {
                        int at = row + x * 4;
                        b = icon[at];
                        g = icon[at + 1];
                        r = icon[at + 2];
                        a = icon[at + 3];
                        anyAlpha |= a != 0;
                        break;
                    }
                    case 24:
                    {
                        int at = row + x * 3;
                        b = icon[at];
                        g = icon[at + 1];
                        r = icon[at + 2];
                        break;
                    }
                    default:
                    {
                        int bit = x * bits;
                        int index = (icon[row + bit / 8] >> (8 - bits - bit % 8)) & ((1 << bits) - 1);
                        int entry = palette + index * 4;
                        b = icon[entry];
                        g = icon[entry + 1];
                        r = icon[entry + 2];
                        break;
                    }
                }

                int o = (y * width + x) * 4;
                rgba[o] = r;
                rgba[o + 1] = g;
                rgba[o + 2] = b;
                rgba[o + 3] = a;
            }
        }

        if ((bits != 32 || !anyAlpha) && mask + maskStride * height <= icon.Length)
        {
            for (int y = 0; y < height; y++)
            {
                int row = mask + (height - 1 - y) * maskStride;
                for (int x = 0; x < width; x++)
                {
                    bool clear = ((icon[row + x / 8] >> (7 - x % 8)) & 1) != 0;
                    rgba[(y * width + x) * 4 + 3] = clear ? (byte)0 : (byte)255;
                }
            }
        }

        return Image.CreateFromData(width, height, false, Image.Format.Rgba8, rgba);
    }
}
