#if TOOLS
using System;
using System.IO;
using Godot;
using Nexas.Pac;

namespace MajiRemake.Editor;

public partial class MajiMountPlugin
{
    private void ExtractEntry(PacEntry entry)
    {
        try
        {
            string destination = Write(entry);
            GD.Print("[maji_mount] " + entry.QualifiedPath + " -> " + destination);
        }
        catch (Exception exception)
        {
            GD.PushError("[maji_mount] " + entry.QualifiedPath + ": " + exception.Message);
        }
    }

    private void ConfirmExtractArchive(PacArchive archive)
    {
        if (archive.Entries.Count == 0)
        {
            GD.Print("[maji_mount] " + archive.Name + ".pac holds no files");
            return;
        }

        ulong bytes = 0;
        foreach (PacEntry entry in archive.Entries)
        {
            bytes += entry.Size;
        }

        ConfirmationDialog dialog = EnsureConfirm();
        dialog.DialogText =
            "Extract " + PacFileSystem.Scheme + archive.Name + "\n\n" +
            archive.Entries.Count.ToString("N0") + " files, " + FormatSize(bytes) + " unpacked\n" +
            "into " + Path.Combine(ExtractRoot(), archive.Name);
        dialog.OkButtonText = "Extract";
        _confirmed = () => ExtractArchive(archive);
        dialog.ResetSize();
        dialog.PopupCentered();
    }

    private void ExtractArchive(PacArchive archive)
    {
        int written = 0;
        int failed = 0;

        foreach (PacEntry entry in archive.Entries)
        {
            try
            {
                Write(entry);
                written++;
            }
            catch (Exception exception)
            {
                failed++;
                if (failed <= 10)
                {
                    GD.PushWarning("[maji_mount] " + entry.QualifiedPath + ": " + exception.Message);
                }
            }
        }

        GD.Print("[maji_mount] extracted " + written + " of " + archive.Entries.Count +
            " files from " + PacFileSystem.Scheme + archive.Name + " into " + Path.Combine(ExtractRoot(), archive.Name) +
            (failed != 0 ? " (" + failed + " failed)" : ""));
    }

    private static string Write(PacEntry entry)
    {
        string root = EnsureExtractRoot();
        string destination = Path.Combine(root, entry.Archive.Name, SafeFileName(entry.Name));

        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        File.WriteAllBytes(destination, entry.ReadAllBytes());
        return destination;
    }

    private static string SafeFileName(string name)
    {
        char[] invalid = Path.GetInvalidFileNameChars();
        char[] chars = name.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            if (Array.IndexOf(invalid, chars[i]) >= 0)
            {
                chars[i] = '_';
            }
        }

        return new string(chars);
    }

    private static string ExtractRoot()
    {
        string configured = ProjectSettings
            .GetSetting(ExtractDirectorySetting, DefaultExtractDirectory).AsString().Trim();

        if (configured.Length == 0)
        {
            configured = DefaultExtractDirectory;
        }

        return Path.GetFullPath(ProjectSettings.GlobalizePath(configured));
    }

    /// <summary>
    /// Creates the extract folder. Inside the project it gets a .gdignore, so Godot does not
    /// import thousands of extracted files.
    /// </summary>
    private static string EnsureExtractRoot()
    {
        string root = ExtractRoot();
        Directory.CreateDirectory(root);

        string projectRoot = Path.GetFullPath(ProjectSettings.GlobalizePath("res://"));
        string marker = Path.Combine(root, ".gdignore");

        if (!root.StartsWith(projectRoot, StringComparison.OrdinalIgnoreCase) ||
            !ProjectSettings.GetSetting(IgnoreExtractedSetting, true).AsBool())
        {
            if (File.Exists(marker))
            {
                File.Delete(marker);
            }

            return root;
        }

        if (!File.Exists(marker))
        {
            File.WriteAllBytes(marker, Array.Empty<byte>());
        }

        return root;
    }

    private ConfirmationDialog EnsureConfirm()
    {
        if (_confirm is not null && GodotObject.IsInstanceValid(_confirm))
        {
            return _confirm;
        }

        _confirm = new ConfirmationDialog { Title = "Extract from archive" };
        _confirm.Confirmed += () =>
        {
            Action? action = _confirmed;
            _confirmed = null;
            action?.Invoke();
        };

        EditorInterface.Singleton.GetBaseControl().AddChild(_confirm);
        return _confirm;
    }
}
#endif
