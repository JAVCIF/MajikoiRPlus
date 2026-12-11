#if TOOLS
using System;
using Godot;
using Nexas.Pac;

namespace MajiRemake.Editor;

public partial class MajiMountPlugin
{
    private const int MenuExtract = 0;
    private const int MenuExtractArchive = 1;
    private const int MenuCopyPath = 2;
    private const int MenuInfo = 3;
    private const int MenuRemount = 4;
    private const int MenuPlay = 5;
    private const int MenuStop = 6;
    private const int MenuOpen = 7;

    private void InstallBridge(Tree tree)
    {
        var script = GD.Load<GDScript>("res://addons/maji_mount/maji_signal_bridge.gd");
        if (script is null)
        {
            GD.PushWarning("[maji_mount] signal bridge script missing");
            return;
        }

        _bridge = (GodotObject)script.New();
        _bridge.Call(
            "install",
            tree,
            Callable.From<TreeItem, bool>(IsOurs),
            Callable.From<TreeItem>(OnActivated),
            Callable.From<TreeItem, Vector2, long>(OnMouseSelected),
            Callable.From<TreeItem>(OnSelected));
    }

    private bool IsOurs(TreeItem item)
    {
        if (item is null || !GodotObject.IsInstanceValid(item))
        {
            return false;
        }

        string meta = item.GetMetadata(0).AsString();
        return meta == PlaceholderMeta ||
               meta == GameRootMeta ||
               meta.StartsWith(ArchivePrefix, StringComparison.Ordinal) ||
               IsEntryMeta(meta);
    }

    /// <summary>Double-click or Enter.</summary>
    private void OnActivated(TreeItem item)
    {
        string meta = item.GetMetadata(0).AsString();

        if (!TryGetEntryMeta(meta, out PacEntry entry))
        {
            EnsurePopulated(item);
            item.Collapsed = !item.Collapsed;
            return;
        }

        if (IsAudio(entry.Name))
        {
            PlayPreview(entry);
            return;
        }

        if (IsImage(entry.Name))
        {
            OpenImage(entry);
            return;
        }

        ExtractEntry(entry);
    }

    private void OnMouseSelected(TreeItem item, Vector2 position, long button)
    {
        if (button != (long)MouseButton.Right)
        {
            return;
        }

        string meta = item.GetMetadata(0).AsString();
        bool isEntry = IsEntryMeta(meta);

        PopupMenu menu = EnsureMenu();
        menu.Clear();

        if (isEntry)
        {
            string name = item.GetText(0);
            if (IsAudio(name))
            {
                menu.AddItem("Play", MenuPlay);
                menu.AddItem("Stop", MenuStop);
                menu.AddSeparator();
            }
            else if (IsImage(name))
            {
                menu.AddItem("Open in Inspector", MenuOpen);
                menu.AddSeparator();
            }

            menu.AddItem("Extract", MenuExtract);
        }
        else if (meta.StartsWith(ArchivePrefix, StringComparison.Ordinal))
        {
            menu.AddItem("Extract whole archive…", MenuExtractArchive);
        }

        menu.AddItem("Copy path", MenuCopyPath);
        menu.AddItem("Print info", MenuInfo);
        menu.AddSeparator();
        menu.AddItem("Remount archives", MenuRemount);

        menu.ResetSize();
        menu.Position = DisplayServer.MouseGetPosition();
        menu.Popup();
    }

    private void OnMenuPressed(long id)
    {
        Tree? tree = ResolveTree();
        TreeItem? item = tree?.GetSelected();

        if (id == MenuRemount)
        {
            Remount();
            return;
        }

        if (id == MenuStop)
        {
            StopPreview();
            return;
        }

        if (item is null || !GodotObject.IsInstanceValid(item) || _filesystem is null)
        {
            return;
        }

        string meta = item.GetMetadata(0).AsString();

        if (id == MenuCopyPath)
        {
            string path = meta == GameRootMeta ? PacFileSystem.Scheme
                : meta.StartsWith(ArchivePrefix, StringComparison.Ordinal)
                    ? PacFileSystem.Scheme + meta[ArchivePrefix.Length..] + "/"
                    : meta;
            DisplayServer.ClipboardSet(path);
            GD.Print("[maji_mount] copied " + path);
            return;
        }

        if (TryGetEntryMeta(meta, out PacEntry entry))
        {
            switch (id)
            {
                case MenuPlay:
                    PlayPreview(entry);
                    break;
                case MenuOpen:
                    OpenImage(entry);
                    break;
                case MenuExtract:
                    ExtractEntry(entry);
                    break;
                case MenuInfo:
                    GD.Print("[maji_mount] " + Describe(entry).Replace("\n", "\n    "));
                    break;
            }

            return;
        }

        if (meta == GameRootMeta)
        {
            if (id == MenuInfo)
            {
                GD.Print("[maji_mount] " + PacFileSystem.Scheme + " — " + _filesystem.GameDirectory +
                    "\n    " + _filesystem.Archives.Count + " archive(s)");
            }

            return;
        }

        if (!meta.StartsWith(ArchivePrefix, StringComparison.Ordinal) ||
            !_filesystem.TryGetArchive(meta[ArchivePrefix.Length..], out PacArchive archive))
        {
            return;
        }

        if (id == MenuExtractArchive)
        {
            ConfirmExtractArchive(archive);
        }
        else if (id == MenuInfo)
        {
            GD.Print("[maji_mount] " + PacFileSystem.Scheme + archive.Name + " — " + archive.FilePath + "\n    " +
                archive.Entries.Count + " files, pack type " + archive.PackType + ", " +
                FormatSize((ulong)archive.Length));
        }
    }

    private bool IsEntryMeta(string meta) => TryGetEntryMeta(meta, out _);

    private bool TryGetEntryMeta(string meta, out PacEntry entry)
    {
        entry = null!;
        return _filesystem is not null && _filesystem.TryGetFile(meta, out entry);
    }

    private PopupMenu EnsureMenu()
    {
        if (_menu is not null && GodotObject.IsInstanceValid(_menu))
        {
            return _menu;
        }

        _menu = new PopupMenu();
        _menu.IdPressed += OnMenuPressed;
        EditorInterface.Singleton.GetBaseControl().AddChild(_menu);
        return _menu;
    }
}
#endif
