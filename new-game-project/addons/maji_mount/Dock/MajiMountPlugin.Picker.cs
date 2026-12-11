#if TOOLS
using System.Linq;
using Godot;
using Nexas.Pac;

namespace MajiRemake.Editor;

/// <summary>The "Select game folder…" button at the top of the FileSystem dock.</summary>
public partial class MajiMountPlugin
{
    private const string PickerHint = "\n\nClick to pick the Majikoi S folder (the one with the .pac " +
                                      "files). Every .pac in it is mounted as a folder under game://.";

    private Button? _picker;
    private EditorFileDialog? _picking;

    private void EnsurePicker()
    {
        if (_picker != null && GodotObject.IsInstanceValid(_picker))
        {
            UpdatePicker();
            return;
        }

        FileSystemDock? dock = EditorInterface.Singleton.GetFileSystemDock();
        if (dock == null)
        {
            return;
        }

        Node host = dock;
        foreach (Node child in dock.GetChildren())
        {
            if (child is VBoxContainer)
            {
                host = child;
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
        if (_picker == null || !GodotObject.IsInstanceValid(_picker))
        {
            EnsurePicker();
            return;
        }

        Node? host = _picker.GetParent();
        if (host != null && _picker.GetIndex() != 0)
        {
            host.MoveChild(_picker, 0);
        }
    }

    private void UpdatePicker()
    {
        if (_picker == null || !GodotObject.IsInstanceValid(_picker))
        {
            return;
        }

        if (_fs == null || _fs.Archives.Count == 0)
        {
            _picker.Text = "Select game folder…";
            _picker.TooltipText = (_fs == null
                ? "No Majikoi S folder selected."
                : "No .pac archives in " + _fs.GameDirectory) + PickerHint;
            return;
        }

        _picker.Text = $"Majikoi S: {_fs.Archives.Count} archive(s)";
        _picker.TooltipText = _fs.GameDirectory + "\n" +
                              string.Join(", ", _fs.ArchivesByName.Select(a => a.Name)) + PickerHint;
    }

    private void OnPickerPressed()
    {
        if (_picking == null || !GodotObject.IsInstanceValid(_picking))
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

        if (_fs != null && System.IO.Directory.Exists(_fs.GameDirectory))
        {
            _picking.CurrentDir = _fs.GameDirectory;
        }

        _picking.PopupCentered(new Vector2I(900, 640));
    }

    private void OnDirectorySelected(string path)
    {
        string directory = ProjectSettings.GlobalizePath(path);
        if (!PacFileSystem.HasArchives(directory))
        {
            GD.PushWarning($"[maji_mount] no .pac files in {directory}. Pick the folder that holds " +
                           "Script.pac, System.pac and so on.");
        }

        ProjectSettings.SetSetting(GameDirectorySetting, directory);
        Error saved = ProjectSettings.Save();
        if (saved != Error.Ok)
        {
            GD.PushWarning($"[maji_mount] could not save {GameDirectorySetting} ({saved}); the " +
                           "choice holds for this session only");
        }

        GD.Print("[maji_mount] mounting " + directory);
        Remount();
    }

    private void FreePicker()
    {
        FreeNode(_picker);
        _picker = null;
        FreeNode(_picking);
        _picking = null;
    }
}
#endif
