#if TOOLS
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Godot;
using Nexas.Pac;

namespace MajiRemake.Editor;

/// <summary>
/// Mounts every .pac in the Majikoi S folder under one "game://" root in the FileSystem
/// dock, above res://, with each archive as a subfolder (game://System, game://Se, …).
/// Modelled on The-Ham-Sandwich's wildstar_mount plugin.
/// </summary>
[Tool]
public partial class MajiMountPlugin : EditorPlugin
{
    internal const string GameDirectorySetting = "maji/paths/game_directory";
    internal const string ExtractDirectorySetting = "maji/paths/extract_directory";
    internal const string IgnoreExtractedSetting = "maji/paths/ignore_extracted";
    internal const string DefaultExtractDirectory = "res://extracted";

    private const string PlaceholderMeta = "__maji_placeholder__";
    private const string GameRootMeta = "__maji_game_root__";
    private const string ArchivePrefix = "pacdir:";

    private const double WatchdogSeconds = 0.5;

    private static readonly Color ArchiveColor = new(1.0f, 0.62f, 0.78f);

    private readonly List<TreeItem> _roots = new();
    private readonly List<TreeItem> _pending = new();
    private readonly HashSet<string> _expanded = new(StringComparer.Ordinal);

    private PacFileSystem? _filesystem;
    private Tree? _tree;
    private Tree? _hookedTree;
    private GodotObject? _bridge;
    private PopupMenu? _menu;
    private ConfirmationDialog? _confirm;
    private Button? _picker;
    private EditorFileDialog? _picking;
    private PacResourceLoader? _loader;
    private Action? _confirmed;
    private Task? _mountTask;
    private double _sinceCheck;
    private bool _reinjected;
    private bool _mounting;

    internal static MajiMountPlugin? Instance { get; private set; }

    /// <summary>The mounted archives, or null while nothing is mounted.</summary>
    internal PacFileSystem? FileSystem => _filesystem;

    public override void _EnterTree()
    {
        Instance = this;
        EnsureSetting(GameDirectorySetting, "");
        EnsureSetting(ExtractDirectorySetting, DefaultExtractDirectory);
        EnsureSetting(IgnoreExtractedSetting, true);

        StartMount();
        InstallLoader();

        EditorInterface.Singleton.GetResourceFilesystem().FilesystemChanged += OnFilesystemChanged;
        CallDeferred(nameof(EnsurePicker));
        SetProcess(true);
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

        if (_filesystem is null || _filesystem.Archives.Count == 0)
        {
            return;
        }

        // The dock rebuilds its tree on every filesystem rescan, which drops our roots.
        if (_roots.Count == 0 || !GodotObject.IsInstanceValid(_roots[0]))
        {
            if (!_reinjected)
            {
                _reinjected = true;
                GD.Print("[maji_mount] dock rebuilt its tree; restoring the archive roots " +
                    "(this is expected and will not be logged again)");
            }

            Inject();
        }
    }

    public override void _ExitTree()
    {
        if (Instance == this)
        {
            Instance = null;
        }

        SetProcess(false);
        EditorInterface.Singleton.GetResourceFilesystem().FilesystemChanged -= OnFilesystemChanged;

        RemoveLoader();
        StopPreview();
        Unhook();
        RemoveRoots();
        FreeControl(ref _menu);
        FreeControl(ref _confirm);
        FreeControl(ref _picker);
        FreeControl(ref _picking);
        FreeControl(ref _preview);

        _filesystem?.Dispose();
        _filesystem = null;
    }

    private void StartMount()
    {
        if (_mounting)
        {
            return;
        }

        _mounting = true;
        UpdatePicker();

        string configured = ProjectSettings.GetSetting(GameDirectorySetting, "").AsString().Trim();
        string repositoryRoot = Path.GetFullPath(
            Path.Combine(ProjectSettings.GlobalizePath("res://"), ".."));

        _mountTask = Task.Run(() =>
        {
            PacFileSystem? mounted = null;
            try
            {
                string directory = configured.Length != 0
                    ? ProjectSettings.GlobalizePath(configured)
                    : PacFileSystem.AutoDetect(repositoryRoot) ?? string.Empty;

                if (directory.Length == 0)
                {
                    GD.PushWarning("[maji_mount] no Majikoi S folder set. Click \"Select game " +
                        "folder…\" at the top of the FileSystem dock, or set " +
                        GameDirectorySetting + " in Project Settings.");
                }
                else
                {
                    mounted = PacFileSystem.Mount(directory);

                    GD.Print("[maji_mount] mounted " + mounted.Archives.Count +
                        " archive(s) from " + directory);
                    foreach (PacArchive archive in mounted.ArchivesByName)
                    {
                        GD.Print("[maji_mount]   " + PacFileSystem.Scheme + archive.Name + " — " +
                            archive.Entries.Count.ToString("N0") + " files, pack type " +
                            archive.PackType);
                    }

                    foreach (string warning in mounted.Warnings)
                    {
                        GD.PushWarning("[maji_mount] " + warning);
                    }
                }
            }
            catch (Exception exception)
            {
                GD.PushWarning("[maji_mount] " + exception.Message);
            }

            _filesystem = mounted;
            _mounting = false;
            CallDeferred(nameof(Inject));
            CallDeferred(nameof(UpdatePicker));
        });
    }

    private void Remount()
    {
        if (_mounting)
        {
            GD.Print("[maji_mount] a mount is already running");
            return;
        }

        PacFileSystem? old = _filesystem;
        _filesystem = null;
        _expanded.Clear();
        RemoveRoots();
        old?.Dispose();
        StartMount();
    }

    private void InstallLoader()
    {
        PacResourceLoader.SetResolver(ReadArchivePath);
        _loader = new PacResourceLoader();
        ResourceLoader.AddResourceFormatLoader(_loader);
    }

    private void RemoveLoader()
    {
        if (_loader is not null)
        {
            ResourceLoader.RemoveResourceFormatLoader(_loader);
            _loader = null;
        }

        PacResourceLoader.SetResolver(null);
    }

    private byte[]? ReadArchivePath(string path)
    {
        PacFileSystem? filesystem = _filesystem;
        if (filesystem is null)
        {
            return null;
        }

        try
        {
            return filesystem.ReadFile(path);
        }
        catch (Exception exception)
        {
            GD.PushError("[maji_mount] " + path + ": " + exception.Message);
            return null;
        }
    }

    private void OnFilesystemChanged() => CallDeferred(nameof(Inject));
}
#endif
