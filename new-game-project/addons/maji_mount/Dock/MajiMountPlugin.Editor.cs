#if TOOLS
using System;
using System.Collections.Generic;
using System.IO;
using Godot;
using Nexas.Pac;

namespace MajiRemake.Editor;

public partial class MajiMountPlugin
{
    private static readonly Dictionary<string, string[]> IconsByExtension =
        new(StringComparer.OrdinalIgnoreCase)
        {
            [".png"] = new[] { "ImageTexture", "Texture2D", "Image" },
            [".bmp"] = new[] { "ImageTexture", "Texture2D", "Image" },
            [".jpg"] = new[] { "ImageTexture", "Texture2D", "Image" },
            [".ogg"] = new[] { "AudioStreamOggVorbis", "AudioStream" },
            [".wav"] = new[] { "AudioStreamWAV", "AudioStream" },
            [".bin"] = new[] { "Script", "TextFile", "File" },
            [".dat"] = new[] { "PackedDataContainer", "ItemList", "File" },
            [".spm"] = new[] { "SpriteFrames", "AnimatedSprite2D", "File" },
            [".fil"] = new[] { "Shader", "File" },
            [".fnt"] = new[] { "FontFile", "Font" },
            [".mpg"] = new[] { "VideoStreamPlayer", "File" },
        };

    private static readonly Dictionary<string, Texture2D?> IconCache = new(StringComparer.Ordinal);

    private static ulong _iconCacheTheme;

    private Tree? ResolveTree()
    {
        if (GodotObject.IsInstanceValid(_tree))
        {
            return _tree;
        }

        Node? dock = FindByClass(GetTree().Root, "FileSystemDock", 0);
        _tree = dock is null ? null : FindByClass(dock, "Tree", 0) as Tree;
        return _tree;
    }

    private static Node? FindByClass(Node node, string className, int depth)
    {
        if (depth > 12)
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
            if (found is not null)
            {
                return found;
            }
        }

        return null;
    }

    private static void FreeControl<T>(ref T? control) where T : Node
    {
        if (control is not null && GodotObject.IsInstanceValid(control))
        {
            control.GetParent()?.RemoveChild(control);
            control.QueueFree();
        }

        control = null;
    }

    private static void EnsureSetting(string name, Variant fallback)
    {
        if (!ProjectSettings.HasSetting(name))
        {
            ProjectSettings.SetSetting(name, fallback);
        }

        ProjectSettings.SetInitialValue(name, fallback);
    }

    private static Texture2D GetFolderIcon() =>
        EditorInterface.Singleton.GetEditorTheme().GetIcon("Folder", "EditorIcons");

    private static Texture2D GetFileIcon() =>
        EditorInterface.Singleton.GetEditorTheme().GetIcon("File", "EditorIcons");

    private static Texture2D? IconFor(string fileName) =>
        IconsByExtension.TryGetValue(Path.GetExtension(fileName), out string[]? candidates)
            ? FindIcon(candidates)
            : null;

    private static Texture2D? FindIcon(params string[] candidates)
    {
        Theme theme = EditorInterface.Singleton.GetEditorTheme();
        ulong id = theme.GetInstanceId();
        if (id != _iconCacheTheme)
        {
            IconCache.Clear();
            _iconCacheTheme = id;
        }

        string key = string.Join(' ', candidates);
        if (IconCache.TryGetValue(key, out Texture2D? cached))
        {
            return cached;
        }

        Texture2D? found = null;
        foreach (string name in candidates)
        {
            if (theme.HasIcon(name, "EditorIcons"))
            {
                found = theme.GetIcon(name, "EditorIcons");
                break;
            }
        }

        IconCache[key] = found;
        return found;
    }

    private static string Describe(PacEntry entry)
    {
        string stored = entry.PackedSize == entry.Size && entry.Archive.PackType == 0
            ? "stored"
            : "packed to " + FormatSize(entry.PackedSize);

        return entry.QualifiedPath + "\n" +
            FormatSize(entry.Size) + "  ·  " + stored + "  ·  table index " + entry.Index;
    }

    private static string FormatSize(ulong bytes)
    {
        string[] units = { "B", "KiB", "MiB", "GiB", "TiB" };
        double value = bytes;
        int unit = 0;

        while (value >= 1024 && unit < units.Length - 1)
        {
            value /= 1024;
            unit++;
        }

        return unit == 0 ? bytes + " B" : value.ToString("0.##") + " " + units[unit];
    }
}
#endif
