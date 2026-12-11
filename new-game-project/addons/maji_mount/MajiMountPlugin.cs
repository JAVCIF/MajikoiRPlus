#if TOOLS
using System;
using Godot;
using Nexas.Pac;

namespace MajiRemake.Editor;

/// <summary>
/// Mounts the Majikoi S .pac archives under one "game://" root in the FileSystem dock, above
/// res://, with each archive as a subfolder: game://System, game://Se, ... Double-clicking a
/// file opens it in a viewer that fits its type; right-click offers extract and export.
///
/// The parts live in Dock/: Roots (the dock tree), Menu (clicks), Picker (folder button),
/// Extract, Preview (audio, images, tables, scripts), Sprites (.spm), Movies (.nmv, .mpg)
/// and Editor (shared helpers).
/// </summary>
[Tool]
public partial class MajiMountPlugin : EditorPlugin
{
    private const string GameDirectorySetting = "maji/paths/game_directory";
    private const string ExtractDirectorySetting = "maji/paths/extract_directory";
    private const string IgnoreExtractedSetting = "maji/paths/ignore_extracted";
    private const string DefaultExtractDirectory = "res://extracted";

    private const double WatchdogSeconds = 0.5;

    private PacFileSystem? _fs;
    private PacResourceLoader? _loader;
    private double _sinceCheck;
    private bool _reinjected;

    public override void _EnterTree()
    {
        EnsureSetting(GameDirectorySetting, "");
        EnsureSetting(ExtractDirectorySetting, DefaultExtractDirectory);
        EnsureSetting(IgnoreExtractedSetting, true);

        _loader = new PacResourceLoader { Resolver = ReadArchivePath };
        ResourceLoader.AddResourceFormatLoader(_loader);

        EditorInterface.Singleton.GetResourceFilesystem().FilesystemChanged += OnFilesystemChanged;

        Mount();
        Callable.From(EnsurePicker).CallDeferred();
        Callable.From(Inject).CallDeferred();
        SetProcess(true);
    }

    public override void _ExitTree()
    {
        SetProcess(false);
        EditorInterface.Singleton.GetResourceFilesystem().FilesystemChanged -= OnFilesystemChanged;

        if (_loader != null)
        {
            ResourceLoader.RemoveResourceFormatLoader(_loader);
            _loader.Resolver = null;
            _loader = null;
        }

        StopPreview();
        StopNmv();
        Unhook();
        RemoveRoot();
        FreeWindows();
        FreePicker();
        FreeMenus();

        _fs?.Dispose();
        _fs = null;
    }

    public override void _Process(double delta)
    {
        _sinceCheck += delta;
        if (_sinceCheck < WatchdogSeconds)
        {
            return;
        }

        _sinceCheck = 0;
        KeepPickerOnTop();

        if (_fs == null || _fs.Archives.Count == 0)
        {
            return;
        }

        // The dock rebuilds its tree on every filesystem rescan, which drops our root.
        if (_rootItem == null || !GodotObject.IsInstanceValid(_rootItem))
        {
            if (!_reinjected)
            {
                _reinjected = true;
                GD.Print("[maji_mount] dock rebuilt its tree; restoring game:// " +
                         "(this is expected and will not be logged again)");
            }

            Inject();
        }
    }

    // --- Mounting -----------------------------------------------------------------------

    private void Mount()
    {
        string configured = ProjectSettings.GetSetting(GameDirectorySetting, "").AsString().Trim();
        string repositoryRoot = ProjectSettings.GlobalizePath("res://").PathJoin("..").SimplifyPath();
        string? directory = configured.Length > 0
            ? ProjectSettings.GlobalizePath(configured)
            : PacFileSystem.AutoDetect(repositoryRoot);

        _fs?.Dispose();
        _fs = null;
        if (string.IsNullOrEmpty(directory))
        {
            GD.Print("[maji_mount] no Majikoi S folder set yet. Click \"Select game folder…\" at " +
                     "the top of the FileSystem dock.");
            UpdatePicker();
            return;
        }

        MajiRemake.Game.LanguagePacks.StoreEnglish(directory);
        _fs = PacFileSystem.Mount(directory);
        GD.Print($"[maji_mount] mounted {_fs.Archives.Count} archive(s) from {directory}");
        foreach (string warning in _fs.Warnings)
        {
            GD.PushWarning("[maji_mount] " + warning);
        }

        UpdatePicker();
    }

    private void Remount()
    {
        _expanded.Clear();
        RemoveRoot();
        Mount();
        Inject();
    }

    private byte[]? ReadArchivePath(string path)
    {
        try
        {
            return _fs?.ReadFile(path);
        }
        catch (Exception exception)
        {
            GD.PushError($"[maji_mount] {path}: {exception.Message}");
            return null;
        }
    }

    private void OnFilesystemChanged() => Callable.From(Inject).CallDeferred();
}
#endif
