using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Godot;

namespace MajikoiRPlus.Game;

// Fork: mensajes propios del motor (los que el exe original lleva dentro: "ボイスがありません",
// "%d番にセーブしました", la galería...). Se leen de una tabla .xlsx con columnas "japonés",
// "inglés" y "español" (hoja "Mensajes"), así no dependen del exe ni de su runtime. Si existe
// user://mensajes_motor.xlsx tiene prioridad sobre la incluida (res://lang/mensajes_motor.xlsx).
public static class EngineMessages
{
    private const string Bundled = "res://lang/mensajes_motor.xlsx";
    private const string Override = "user://mensajes_motor.xlsx";

    private static Dictionary<string, (string English, string Spanish)>? _table;

    public static string Source { get; private set; } = "";

    public static int Count => Table.Count;

    private static Dictionary<string, (string English, string Spanish)> Table => _table ??= Load();

    public static void Reload() => _table = null;

    public static string Text(string japanese, string? language)
    {
        if (language is null or LanguagePacks.Japanese || !Table.TryGetValue(japanese, out var row))
        {
            return japanese;
        }

        return language == LanguagePacks.English
            ? (row.English.Length > 0 ? row.English : japanese)
            : (row.Spanish.Length > 0 ? row.Spanish : row.English.Length > 0 ? row.English : japanese);
    }

    // %d / %s del motor, en orden.
    public static string Format(string template, params object[] args)
    {
        var text = new StringBuilder();
        int next = 0;
        for (int i = 0; i < template.Length; i++)
        {
            if (template[i] == '%' && i + 1 < template.Length && template[i + 1] is 'd' or 's' && next < args.Length)
            {
                text.Append(args[next++]);
                i++;
            }
            else
            {
                text.Append(template[i]);
            }
        }

        return text.ToString();
    }

    private static Dictionary<string, (string, string)> Load()
    {
        var table = new Dictionary<string, (string, string)>();
        foreach (string path in new[] { Override, Bundled })
        {
            if (!Godot.FileAccess.FileExists(path))
            {
                continue;
            }

            try
            {
                byte[] bytes = Godot.FileAccess.GetFileAsBytes(path);
                foreach (var (japanese, english, spanish) in ReadRows(bytes))
                {
                    table[japanese] = (english, spanish);
                }

                Source = path;
                break;
            }
            catch (Exception exception)
            {
                GD.PushWarning($"[mensajes] {path}: {exception.Message}");
            }
        }

        return table;
    }

    private static IEnumerable<(string Japanese, string English, string Spanish)> ReadRows(byte[] xlsx)
    {
        using var zip = new ZipArchive(new MemoryStream(xlsx), ZipArchiveMode.Read);
        XNamespace main = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        XNamespace rel = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
        XNamespace pkg = "http://schemas.openxmlformats.org/package/2006/relationships";

        var shared = new List<string>();
        if (zip.GetEntry("xl/sharedStrings.xml") is { } sharedEntry)
        {
            XDocument doc = Read(sharedEntry);
            foreach (XElement item in doc.Root!.Elements(main + "si"))
            {
                shared.Add(string.Concat(item.Descendants(main + "t").Select(t => t.Value)));
            }
        }

        // Hoja "Mensajes" (o la primera).
        XDocument workbook = Read(zip.GetEntry("xl/workbook.xml")!);
        XElement[] sheets = workbook.Root!.Element(main + "sheets")!.Elements(main + "sheet").ToArray();
        XElement sheet = sheets.FirstOrDefault(s => (string?)s.Attribute("name") == "Mensajes") ?? sheets[0];
        string id = (string?)sheet.Attribute(rel + "id") ?? "";
        string target = "worksheets/sheet1.xml";
        if (zip.GetEntry("xl/_rels/workbook.xml.rels") is { } relsEntry)
        {
            foreach (XElement link in Read(relsEntry).Root!.Elements(pkg + "Relationship"))
            {
                if ((string?)link.Attribute("Id") == id)
                {
                    target = (string?)link.Attribute("Target") ?? target;
                }
            }
        }

        target = target.StartsWith("/") ? target.TrimStart('/') : "xl/" + target;
        XDocument data = Read(zip.GetEntry(target)!);

        int jpColumn = -1, enColumn = -1, esColumn = -1;
        foreach (XElement row in data.Root!.Element(main + "sheetData")!.Elements(main + "row"))
        {
            var cells = new Dictionary<int, string>();
            foreach (XElement cell in row.Elements(main + "c"))
            {
                int column = ColumnIndex((string?)cell.Attribute("r") ?? "");
                string type = (string?)cell.Attribute("t") ?? "";
                string value = type == "inlineStr"
                    ? string.Concat(cell.Descendants(main + "t").Select(t => t.Value))
                    : cell.Element(main + "v")?.Value ?? "";
                if (type == "s" && int.TryParse(value, out int index) && index >= 0 && index < shared.Count)
                {
                    value = shared[index];
                }

                cells[column] = value;
            }

            if (jpColumn < 0)
            {
                foreach (var (column, header) in cells)
                {
                    switch (header.Trim().ToLowerInvariant())
                    {
                        case "japonés": jpColumn = column; break;
                        case "inglés": enColumn = column; break;
                        case "español": esColumn = column; break;
                    }
                }

                continue;
            }

            string japanese = Unescape(cells.GetValueOrDefault(jpColumn, ""));
            if (japanese.Length > 0)
            {
                yield return (japanese, Unescape(cells.GetValueOrDefault(enColumn, "")), Unescape(cells.GetValueOrDefault(esColumn, "")));
            }
        }
    }

    private static XDocument Read(ZipArchiveEntry entry)
    {
        using Stream stream = entry.Open();
        return XDocument.Load(stream);
    }

    private static int ColumnIndex(string reference)
    {
        int column = 0;
        foreach (char c in reference)
        {
            if (c is < 'A' or > 'Z')
            {
                break;
            }

            column = column * 26 + (c - 'A' + 1);
        }

        return column - 1;
    }

    // En la tabla los saltos de línea de las ventanas van escritos como \n.
    private static string Unescape(string text) => text.Replace("\\n", "\n");
}
