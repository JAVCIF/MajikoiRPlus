#if TOOLS
using System;
using System.Collections.Generic;
using Godot;
using Nexas.Pac;

namespace MajiRemake.Editor;

/// <summary>Shared helpers: file types, icons, settings, sizes.</summary>
public partial class MajiMountPlugin
{
    private static readonly Dictionary<string, string[]> IconsByExtension =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["png"] = new[] { "ImageTexture", "Texture2D", "Image" },
            ["bmp"] = new[] { "ImageTexture", "Texture2D", "Image" },
            ["jpg"] = new[] { "ImageTexture", "Texture2D", "Image" },
            ["ogg"] = new[] { "AudioStreamOggVorbis", "AudioStream" },
            ["bin"] = new[] { "Script", "TextFile", "File" },
            ["dat"] = new[] { "PackedDataContainer", "ItemList", "File" },
            ["spm"] = new[] { "SpriteFrames", "AnimatedSprite2D", "File" },
            ["fil"] = new[] { "Shader", "File" },
            ["fnt"] = new[] { "FontFile", "Font" },
            ["mpg"] = new[] { "VideoStreamPlayer", "File" },
            ["nmv"] = new[] { "AnimatedTexture", "VideoStreamPlayer", "File" },
        };

    private static string Extension(string fileName) => fileName.GetExtension().ToLowerInvariant();

    private static bool IsAudio(string name) => Extension(name) == "ogg";
    private static bool IsImage(string name) => Extension(name) is "png" or "bmp" or "jpg" or "jpeg";
    private static bool IsTable(string name) => Extension(name) == "dat";
    private static bool IsScript(string name) => Extension(name) == "bin";
    private static bool IsSpm(string name) => Extension(name) == "spm";
    private static bool IsNmv(string name) => Extension(name) == "nmv";
    private static bool IsMpeg(string name) => Extension(name) is "mpg" or "mpeg" or "m1v";

    private static Node? FindByClass(Node? node, string className, int depth)
    {
        if (node == null || depth > 12)
        {
            return null;
        }

        if (node.GetClass() == className)
        {
            return node;
        }

        foreach (Node child in node.GetChildren())
        {
            Node? found = FindByClass(child, className, depth + 1);
            if (found != null)
            {
                return found;
            }
        }

        return null;
    }

    private static void EnsureSetting(string setting, Variant fallback)
    {
        if (!ProjectSettings.HasSetting(setting))
        {
            ProjectSettings.SetSetting(setting, fallback);
        }

        ProjectSettings.SetInitialValue(setting, fallback);
    }

    private static Texture2D? FolderIcon() => FindIcon("Folder");

    private static Texture2D? FileIcon() => FindIcon("File");

    private static Texture2D? IconFor(string fileName) =>
        IconsByExtension.TryGetValue(Extension(fileName), out string[]? candidates)
            ? FindIcon(candidates)
            : null;

    private static Texture2D? FindIcon(params string[] candidates)
    {
        Theme theme = EditorInterface.Singleton.GetEditorTheme();
        foreach (string name in candidates)
        {
            if (theme.HasIcon(name, "EditorIcons"))
            {
                return theme.GetIcon(name, "EditorIcons");
            }
        }

        return null;
    }

    private static string Describe(PacEntry entry)
    {
        string stored = entry.Archive.PackType == 0 ? "stored" : "packed to " + HumanSize(entry.PackedSize);
        return $"{entry.QualifiedPath}\n{HumanSize(entry.Size)}  ·  {stored}  ·  table index {entry.Index}";
    }

    private static string HumanSize(long bytes)
    {
        string[] units = { "B", "KiB", "MiB", "GiB" };
        double value = bytes;
        int unit = 0;
        while (value >= 1024 && unit < units.Length - 1)
        {
            value /= 1024;
            unit++;
        }

        return unit == 0 ? $"{bytes} B" : $"{value:0.#} {units[unit]}";
    }

    /// <summary>File-name order that puts "a2" before "a10", ignoring case.</summary>
    private static int NaturalCompare(string a, string b)
    {
        int i = 0, j = 0;
        while (i < a.Length && j < b.Length)
        {
            if (char.IsAsciiDigit(a[i]) && char.IsAsciiDigit(b[j]))
            {
                int si = i, sj = j;
                while (i < a.Length && char.IsAsciiDigit(a[i]))
                {
                    i++;
                }

                while (j < b.Length && char.IsAsciiDigit(b[j]))
                {
                    j++;
                }

                string na = a[si..i].TrimStart('0'), nb = b[sj..j].TrimStart('0');
                int byLength = na.Length.CompareTo(nb.Length);
                if (byLength != 0)
                {
                    return byLength;
                }

                int byDigits = string.CompareOrdinal(na, nb);
                if (byDigits != 0)
                {
                    return byDigits;
                }

                continue;
            }

            int byChar = char.ToLowerInvariant(a[i]).CompareTo(char.ToLowerInvariant(b[j]));
            if (byChar != 0)
            {
                return byChar;
            }

            i++;
            j++;
        }

        return (a.Length - i).CompareTo(b.Length - j);
    }

    private static void FreeNode(Node? node)
    {
        if (node != null && GodotObject.IsInstanceValid(node))
        {
            node.QueueFree();
        }
    }

    /// <summary>A plain editor window with a Close button, parented to the editor.</summary>
    private static AcceptDialog MakeWindow(Vector2I minimumSize)
    {
        var window = new AcceptDialog { OkButtonText = "Close", MinSize = minimumSize, Exclusive = false };
        EditorInterface.Singleton.GetBaseControl().AddChild(window);
        return window;
    }

    /// <summary>A dark panel with a centred, scaled TextureRect in it, for previews.</summary>
    private static (Panel Stage, TextureRect View) MakeStage(Color background,
        TextureRect.StretchModeEnum stretch)
    {
        var stage = new Panel
        {
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
        };
        stage.AddThemeStyleboxOverride("panel", new StyleBoxFlat { BgColor = background });
        var view = new TextureRect
        {
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = stretch,
        };
        view.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        stage.AddChild(view);
        return (stage, view);
    }
}

/// <summary>File names from the archives made safe to write on Windows.</summary>
internal static class FileNameExtensions
{
    private static readonly char[] Invalid = { ':', '/', '\\', '?', '*', '"', '|', '%', '<', '>' };

    public static string SafeFileName(this string name)
    {
        var chars = name.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            if (Array.IndexOf(Invalid, chars[i]) >= 0 || chars[i] < ' ')
            {
                chars[i] = '_';
            }
        }

        return new string(chars);
    }
}
#endif
