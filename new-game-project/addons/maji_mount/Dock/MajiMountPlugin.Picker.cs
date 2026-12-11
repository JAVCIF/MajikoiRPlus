#if TOOLS
using System.Collections.Generic;
using System.IO;
using Godot;
using Nexas.Pac;

namespace MajiRemake.Editor;

public partial class MajiMountPlugin
{
    private const string PickerHint =
        "\n\nClick to pick the Majikoi S folder (the one with the .pac files). " +
        "Every .pac in it is mounted as a folder under game://.";

    private void EnsurePicker()
    {
        if (_picker is not null && GodotObject.IsInstanceValid(_picker))
        {
            UpdatePicker();
            return;
        }

        if (FindByClass(GetTree().Root, "FileSystemDock", 0) is not Node dock)
        {
            return;
        }

        Node host = dock;
        foreach (Node child in dock.GetChildren())
        {
            if (child is VBoxContainer box)
            {
                host = box;
                break;
            }
        }

        _picker = new Button
        {
            Alignment = HorizontalAlignment.Left,
            ClipText = true,
            Icon = FindIcon("Load", "Folder", "File"),
        };

        _picker.Pressed += OnPickerPressed;
        host.AddChild(_picker);
        host.MoveChild(_picker, 0);
        UpdatePicker();
    }

    private void KeepPickerOnTop()
    {
        if (_picker is null || !GodotObject.IsInstanceValid(_picker))
        {
            EnsurePicker();
            return;
        }

        if (_picker.GetParent() is Node host && _picker.GetIndex() != 0)
        {
            host.MoveChild(_picker, 0);
        }
    }

    private void UpdatePicker()
    {
        if (_picker is null || !GodotObject.IsInstanceValid(_picker))
        {
            return;
        }

        if (_mounting)
        {
            _picker.Text = "Majikoi S: mounting…";
            _picker.TooltipText = "Reading archive tables." + PickerHint;
            return;
        }

        if (_filesystem is null || _filesystem.Archives.Count == 0)
        {
            _picker.Text = "Select game folder…";
            _picker.TooltipText = _filesystem is null
                ? "No Majikoi S folder selected." + PickerHint
                : "No .pac archives in " + _filesystem.GameDirectory + PickerHint;
            return;
        }

        var names = new List<string>(_filesystem.Archives.Count);
        foreach (PacArchive archive in _filesystem.ArchivesByName)
        {
            names.Add(archive.Name);
        }

        _picker.Text = "Majikoi S: " + _filesystem.Archives.Count + " archive(s)";
        _picker.TooltipText = _filesystem.GameDirectory + "\n" +
            string.Join(", ", names) + PickerHint;
    }

    private void OnPickerPressed()
    {
        if (_picking is null || !GodotObject.IsInstanceValid(_picking))
        {
            _picking = new EditorFileDialog
            {
                Title = "Select the Majikoi S folder",
                FileMode = EditorFileDialog.FileModeEnum.OpenDir,
                Access = EditorFileDialog.AccessEnum.Filesystem,
            };

            _picking.DirSelected += OnDirectorySelected;
            EditorInterface.Singleton.GetBaseControl().AddChild(_picking);
        }

        string current = _filesystem?.GameDirectory ?? string.Empty;
        if (current.Length != 0 && Directory.Exists(current))
        {
            _picking.CurrentDir = current;
        }

        _picking.PopupCentered(new Vector2I(900, 640));
    }

    private void OnDirectorySelected(string path)
    {
        string directory = ProjectSettings.GlobalizePath(path);
        if (directory.Length == 0)
        {
            return;
        }

        if (!PacFileSystem.HasArchives(directory))
        {
            GD.PushWarning("[maji_mount] no .pac files in " + directory +
                ". Pick the folder that holds Script.pac, System.pac and so on.");
        }

        ProjectSettings.SetSetting(GameDirectorySetting, directory);
        Error saved = ProjectSettings.Save();
        if (saved != Error.Ok)
        {
            GD.PushWarning("[maji_mount] could not save " + GameDirectorySetting +
                " (" + saved + "); the choice holds for this session only");
        }

        GD.Print("[maji_mount] mounting " + directory);
        Remount();
    }
}
#endif
