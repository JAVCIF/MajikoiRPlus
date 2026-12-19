using System;
using System.Buffers.Binary;
using System.Collections.Generic;

namespace Nexas.Formats;

public sealed class DatTable
{
    public const int TypeString = 1;
    public const int TypeInt = 2;
    private const int MaxColumns = 4096;

    public int[] ColumnTypes { get; private set; } = Array.Empty<int>();

    public List<object[]> Rows { get; } = new();

    public string Error { get; private set; } = "";

    public int ColumnCount => ColumnTypes.Length;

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

    public string ColumnLabel(int index) =>
        $"{index} {(ColumnTypes[index] == TypeString ? "str" : "int")}";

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
