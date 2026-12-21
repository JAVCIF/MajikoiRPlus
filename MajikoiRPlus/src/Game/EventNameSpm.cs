using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;

namespace MajikoiRPlus.Game;

// Fork: "Liberar EventName SPM" de Majikoi Project Studio, hecho al cargar. El parche en inglés recorta
// el ancho de cada título de EventName.spm al del texto japonés, y los títulos largos salen cortados
// ("gend Resto"). Aquí cada recorte se amplía a su celda completa de la textura; el ancho de celda se
// deduce solo de la geometría del SPM (separación entre columnas). Si algo no cuadra, el archivo queda
// tal cual. Los parches en español ya lo traen ampliado y no cambian.
public static class EventNameSpm
{
    private const int RecordOffset = 21, RecordSize = 100, Fields = 25;

    public static bool Applies(string name) =>
        name.StartsWith("eventname", StringComparison.OrdinalIgnoreCase) && name.EndsWith(".spm", StringComparison.OrdinalIgnoreCase);

    public static byte[] FreeSlots(byte[] data, out int changed)
    {
        changed = 0;
        List<int[]>? records = Parse(data);
        if (records == null)
        {
            return data;
        }

        int slot = InferSlot(records);
        if (slot < 32)
        {
            return data;
        }

        byte[] patched = (byte[])data.Clone();
        for (int index = 0; index < records.Count; index++)
        {
            int[] v = records[index];
            if (!Compatible(v))
            {
                continue;
            }

            int x0 = v[17], x1 = v[19];
            int column = Math.Max(0, (int)Math.Round(((x0 + x1) / 2.0 - slot / 2.0) / slot, MidpointRounding.ToEven));
            int cell0 = column * slot, cell1 = cell0 + slot;
            if (x0 < cell0 - 2 || x1 > cell1 + 2 || v[15] == slot && x0 == cell0 && x1 == cell1)
            {
                continue;
            }

            int extra = x0 - cell0;
            v[0] = slot;
            v[2] -= extra;
            v[4] = v[2] + slot;
            v[11] -= extra;
            v[13] = v[11] + slot;
            v[15] = slot;
            v[17] = cell0;
            v[19] = cell1;
            for (int f = 0; f < Fields; f++)
            {
                BinaryPrimitives.WriteInt32LittleEndian(patched.AsSpan(RecordOffset + index * RecordSize + f * 4), v[f]);
            }

            changed++;
        }

        return changed > 0 ? patched : data;
    }

    private static List<int[]>? Parse(byte[] data)
    {
        if (data.Length < RecordOffset || !data.AsSpan(0, 13).SequenceEqual("SPM VER-2.00\0"u8))
        {
            return null;
        }

        uint count = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(13));
        if (count == 0 || count > 100000 || RecordOffset + count * RecordSize > data.Length)
        {
            return null;
        }

        var records = new List<int[]>((int)count);
        for (int i = 0; i < count; i++)
        {
            var v = new int[Fields];
            for (int f = 0; f < Fields; f++)
            {
                v[f] = BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(RecordOffset + i * RecordSize + f * 4));
            }

            if (v[10] < 0 || v[10] > 4096)
            {
                return null;
            }

            records.Add(v);
        }

        return records;
    }

    private static bool Compatible(int[] v)
    {
        int w = v[15];
        return w > 0 && v[19] > v[17] && v[0] == w && v[4] - v[2] == w && v[13] - v[11] == w && v[19] - v[17] == w;
    }

    private static double Median(List<double> values)
    {
        var sorted = values.OrderBy(x => x).ToList();
        int n = sorted.Count;
        return n % 2 == 1 ? sorted[n / 2] : (sorted[n / 2 - 1] + sorted[n / 2]) / 2.0;
    }

    private static List<double> Clusters(IEnumerable<double> values, double tolerance)
    {
        var groups = new List<List<double>>();
        foreach (double value in values.OrderBy(x => x))
        {
            if (groups.Count == 0 || Math.Abs(value - Median(groups[^1])) > tolerance)
            {
                groups.Add(new List<double> { value });
            }
            else
            {
                groups[^1].Add(value);
            }
        }

        return groups.Select(Median).ToList();
    }

    private static int InferSlot(List<int[]> records)
    {
        List<int[]> compatible = records.Where(Compatible).ToList();
        if (compatible.Count == 0)
        {
            return 0;
        }

        var spacing = new List<double>();
        foreach (var page in compatible.GroupBy(v => v[10]).OrderBy(g => g.Key))
        {
            List<double> centres = Clusters(page.Select(v => (v[17] + v[19]) / 2.0), 8.0);
            for (int i = 0; i + 1 < centres.Count; i++)
            {
                double diff = centres[i + 1] - centres[i];
                if (diff >= 16)
                {
                    spacing.Add(diff);
                }
            }
        }

        int slot = 0;
        List<double> spacingClusters = Clusters(spacing, 6.0);
        if (spacingClusters.Count > 0)
        {
            (int Support, double Value) best = (-1, 0);
            foreach (double c in spacingClusters)
            {
                int support = spacing.Count(x => Math.Abs(x - c) <= 6.0);
                if (support > best.Support || support == best.Support && c > best.Value)
                {
                    best = (support, c);
                }
            }

            slot = (int)Math.Round(best.Value, MidpointRounding.ToEven);
        }
        else
        {
            var widths = new Dictionary<int, int>();
            foreach (int[] v in compatible)
            {
                int w = v[15], rem = v[17] % w;
                if (w >= 32 && Math.Min(rem, w - rem) <= 2)
                {
                    widths[w] = widths.GetValueOrDefault(w) + 1;
                }
            }

            if (widths.Count > 0)
            {
                var top = widths.OrderByDescending(kv => kv.Value).ThenByDescending(kv => kv.Key).First();
                slot = top.Value >= 2 ? top.Key : 0;
            }
        }

        if (slot < 32)
        {
            return 0;
        }

        int failures = 0;
        double worst = 0;
        foreach (int[] v in compatible)
        {
            double centre = (v[17] + v[19]) / 2.0;
            int column = Math.Max(0, (int)Math.Round((centre - slot / 2.0) / slot, MidpointRounding.ToEven));
            int cell0 = column * slot;
            worst = Math.Max(worst, Math.Abs(centre - (cell0 + slot / 2.0)));
            if (v[17] < cell0 - 2 || v[19] > cell0 + slot + 2)
            {
                failures++;
            }
        }

        if (failures > Math.Max(2, (int)(compatible.Count * 0.03)) || worst > slot * 0.20)
        {
            return 0;
        }

        return slot;
    }
}
