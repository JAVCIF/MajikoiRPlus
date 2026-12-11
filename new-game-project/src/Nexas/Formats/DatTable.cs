using System;
using System.Buffers.Binary;
using System.Collections.Generic;

namespace Nexas.Formats;

/// <summary>
/// A NeXAS .dat table (the files in Config.pac: bgm.dat, char.dat, event.dat, stand.dat, ...).
///
/// Layout:
///   u32 column count N
///   N × u32 column type: 1 = Shift-JIS string (zero-terminated), 2 = int32
///   rows until the end of the file, each holding N values in column order
///
/// There is no row count; the file ends after the last row. system.dat is not a table
/// (it is the engine's own settings block) and fails to parse here on purpose.
/// </summary>
public sealed class DatTable
{
    public const int TypeString = 1;
    public const int TypeInt = 2;
    private const int MaxColumns = 256;

    public int[] ColumnTypes { get; private set; } = Array.Empty<int>();

    /// <summary>Each row holds string or int values, in column order.</summary>
    public List<object[]> Rows { get; } = new();

    public string Error { get; private set; } = "";

    public int ColumnCount => ColumnTypes.Length;

    /// <summary>True when the bytes are a well-formed table that ends exactly at the last row.</summary>
    public bool Parse(byte[] bytes)
    {
        ColumnTypes = Array.Empty<int>();
        Rows.Clear();
        Error = "";

        if (bytes.Length < 4)
        {
            Error = "too small to be a table";
            return false;
        }

        uint columns = BinaryPrimitives.ReadUInt32LittleEndian(bytes);
        if (columns == 0 || columns > MaxColumns || 4 + columns * 4 > bytes.Length)
        {
            Error = $"not a table (column count {columns})";
            return false;
        }

        var types = new int[columns];
        for (int i = 0; i < columns; i++)
        {
            int kind = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(4 + i * 4));
            if (kind != TypeString && kind != TypeInt)
            {
                Error = $"not a table (unknown column type {kind})";
                return false;
            }

            types[i] = kind;
        }

        ColumnTypes = types;
        int p = 4 + (int)columns * 4;
        while (p < bytes.Length)
        {
            var row = new object[columns];
            for (int c = 0; c < columns; c++)
            {
                if (types[c] == TypeInt)
                {
                    if (p + 4 > bytes.Length)
                    {
                        Error = $"row {Rows.Count} ends early";
                        return false;
                    }

                    row[c] = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(p));
                    p += 4;
                }
                else
                {
                    int end = Array.IndexOf(bytes, (byte)0, p);
                    if (end < 0)
                    {
                        Error = $"row {Rows.Count} has an unterminated string";
                        return false;
                    }

                    row[c] = ShiftJis.Decode(bytes, p, end - p);
                    p = end + 1;
                }
            }

            Rows.Add(row);
        }

        return true;
    }

    /// <summary>"0 str", "1 int", ... for headers.</summary>
    public string ColumnLabel(int index) =>
        $"{index} {(ColumnTypes[index] == TypeString ? "str" : "int")}";

    /// <summary>The table as CSV text, with a header row.</summary>
    public string ToCsv()
    {
        var text = new System.Text.StringBuilder();
        var header = new string[ColumnCount];
        for (int c = 0; c < ColumnCount; c++)
        {
            header[c] = ColumnLabel(c);
        }

        AppendCsvLine(text, header);
        foreach (object[] row in Rows)
        {
            var line = new string[row.Length];
            for (int c = 0; c < row.Length; c++)
            {
                line[c] = row[c]?.ToString() ?? "";
            }

            AppendCsvLine(text, line);
        }

        return text.ToString();
    }

    private static void AppendCsvLine(System.Text.StringBuilder text, string[] values)
    {
        for (int i = 0; i < values.Length; i++)
        {
            if (i > 0)
            {
                text.Append(',');
            }

            string value = values[i];
            bool quote = value.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0;
            text.Append(quote ? "\"" + value.Replace("\"", "\"\"") + "\"" : value);
        }

        text.Append('\n');
    }
}
