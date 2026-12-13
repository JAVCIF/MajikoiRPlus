using System;
using System.IO;
using System.Linq;
using Godot;

namespace MajiRemake.Game;

public static class FontFallback
{
    private static readonly string[] Candidates =
    {
        "/system/fonts/NotoSansCJK-Regular.ttc",
        "/system/fonts/NotoSansCJKjp-Regular.otf",
        "/system/fonts/NotoSansJP-Regular.otf",
        "/system/fonts/NotoSerifCJK-Regular.ttc",
        "/system/fonts/DroidSansFallbackFull.ttf",
        "/system/fonts/DroidSansFallback.ttf",
        "/system/fonts/DroidSansJapanese.ttf",
    };

    private static Font? _cjk;
    private static bool _tried;

    public static T Cjk<T>(T font) where T : Font
    {
        if (!OS.HasFeature("android") || LoadCjk() is not Font cjk || ReferenceEquals(font, cjk))
        {
            return font;
        }

        Godot.Collections.Array<Font> list = font.Fallbacks;
        if (!list.Contains(cjk))
        {
            list.Add(cjk);
            font.Fallbacks = list;
        }

        return font;
    }

    private static Font? LoadCjk()
    {
        if (_tried)
        {
            return _cjk;
        }

        _tried = true;
        var paths = Candidates.ToList();
        try
        {
            paths.AddRange(Directory.EnumerateFiles("/system/fonts")
                .Where(path => Path.GetFileName(path).Contains("CJK", StringComparison.OrdinalIgnoreCase) ||
                               Path.GetFileName(path).Contains("Japanese", StringComparison.OrdinalIgnoreCase))
                .OrderBy(path => path, StringComparer.Ordinal));
        }
        catch (Exception)
        {
        }

        foreach (string path in paths)
        {
            if (!File.Exists(path))
            {
                continue;
            }

            var file = new FontFile();
            if (file.LoadDynamicFont(path) == Error.Ok)
            {
                _cjk = file;
                break;
            }
        }

        return _cjk;
    }
}
