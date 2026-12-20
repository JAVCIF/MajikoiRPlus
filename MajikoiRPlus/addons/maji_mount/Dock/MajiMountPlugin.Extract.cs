#if TOOLS
using System;
using System.IO;
using Godot;
using Nexas.Pac;

namespace MajikoiRPlus.Editor;

public partial class MajiMountPlugin
{
    private ConfirmationDialog? _confirm;
    private Action? _confirmed;

    private static byte[]? ReadEntry(PacEntry entry)
    {
        try
        {
            return entry.ReadAllBytes();
        }
        catch (Exception exception)
        {
            GD.PushError($"[maji_mount] {entry.QualifiedPath}: {exception.Message}");
            return null;
        }
    }

    private void ExtractEntry(PacEntry entry)
    {
        string? destination = Write(entry);
        if (destination != null)
        {
            GD.Print($"[maji_mount] {entry.QualifiedPath} -> {destination}");
        }
    }

    private void ConfirmExtractArchive(PacArchive archive)
    {
        if (archive.Entries.Count == 0)
        {
            GD.Print($"[maji_mount] {archive.Name}.pac holds no files");
            return;
        }

        long total = 0;
        foreach (PacEntry entry in archive.Entries)
        {
            total += entry.Size;
        }

        if (_confirm == null || !GodotObject.IsInstanceValid(_confirm))
        {
            _confirm = new ConfirmationDialog { Title = "Extract from archive" };
            _confirm.Confirmed += () =>
            {
                Action? action = _confirmed;
                _confirmed = null;
                action?.Invoke();
            };
            EditorInterface.Singleton.GetBaseControl().AddChild(_confirm);
        }

        _confirm.DialogText = $"Extract game://{archive.Name}\n\n{archive.Entries.Count} files, " +
                              $"{HumanSize(total)} unpacked\ninto {ExtractRoot().PathJoin(archive.Name)}";
        _confirm.OkButtonText = "Extract";
        _confirmed = () => ExtractArchive(archive);
        _confirm.ResetSize();
        _confirm.PopupCentered();
    }

    private void ExtractArchive(PacArchive archive)
    {
        int written = 0;
        foreach (PacEntry entry in archive.Entries)
        {
            if (Write(entry) != null)
            {
                written++;
            }
        }

        GD.Print($"[maji_mount] extracted {written} of {archive.Entries.Count} files from " +
                 $"game://{archive.Name} into {ExtractRoot().PathJoin(archive.Name)}");
    }

    private string? Write(PacEntry entry)
    {
        byte[]? bytes = ReadEntry(entry);
        if (bytes == null)
        {
            return null;
        }

        string destination = ExtractFolder(entry).PathJoin(entry.Name.SafeFileName());
        return WriteFile(destination, bytes) ? destination : null;
    }

    private string ExtractFolder(PacEntry entry)
    {
        string folder = EnsureExtractRoot().PathJoin(entry.Archive.Name);
        Directory.CreateDirectory(folder);
        return folder;
    }

    private string ExportFolder(PacEntry entry)
    {
        string folder = ExtractFolder(entry).PathJoin(entry.Name.GetBaseName().SafeFileName());
        Directory.CreateDirectory(folder);
        return folder;
    }

    private static bool WriteFile(string path, byte[] bytes)
    {
        try
        {
            File.WriteAllBytes(path, bytes);
            return true;
        }
        catch (Exception exception)
        {
            GD.PushError($"[maji_mount] cannot write {path}: {exception.Message}");
            return false;
        }
    }

    private static bool WriteText(string path, string text)
    {
        try
        {
            File.WriteAllText(path, text);
            return true;
        }
        catch (Exception exception)
        {
            GD.PushError($"[maji_mount] cannot write {path}: {exception.Message}");
            return false;
        }
    }

    private static string ExtractRoot()
    {
        string configured = ProjectSettings.GetSetting(ExtractDirectorySetting, DefaultExtractDirectory)
            .AsString().Trim();
        if (configured.Length == 0)
        {
            configured = DefaultExtractDirectory;
        }

        return ProjectSettings.GlobalizePath(configured);
    }

    private static string EnsureExtractRoot()
    {
        string root = ExtractRoot();
        Directory.CreateDirectory(root);
        string projectRoot = ProjectSettings.GlobalizePath("res://");
        bool inside = root.StartsWith(projectRoot, StringComparison.OrdinalIgnoreCase);
        string marker = root.PathJoin(".gdignore");
        if (inside && ProjectSettings.GetSetting(IgnoreExtractedSetting, true).AsBool() && !File.Exists(marker))
        {
            WriteFile(marker, Array.Empty<byte>());
        }

        return root;
    }
}
#endif
