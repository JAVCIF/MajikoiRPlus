#if TOOLS
using System;
using Godot;
using Nexas.Pac;

namespace MajiRemake.Editor;

/// <summary>Double-click, single click and the right-click menu on game:// items.</summary>
public partial class MajiMountPlugin
{
    private enum MenuId
    {
        Extract, ExtractArchive, CopyPath, Info, Remount, Play, Stop, Open, OpenTable, ExportCsv,
        PlayNmv, ExportNmv, PlayMpeg, OpenScript, ExportDialogue, OpenSpm, ExportSpm, RunScript,
    }

    private PopupMenu? _menu;

    private bool IsOurs(TreeItem? item)
    {
        if (item == null || !GodotObject.IsInstanceValid(item))
        {
            return false;
        }

        string meta = Meta(item);
        return meta == PlaceholderMeta || meta == GameRootMeta ||
               meta.StartsWith(ArchivePrefix, StringComparison.Ordinal) || EntryFor(meta) != null;
    }

    private PacEntry? EntryFor(string meta)
    {
        if (_fs == null || !meta.StartsWith(PacFileSystem.Scheme, StringComparison.Ordinal))
        {
            return null;
        }

        return _fs.TryGetFile(meta, out PacEntry entry) ? entry : null;
    }

    /// <summary>Double-click or Enter.</summary>
    private void OnActivated(TreeItem item)
    {
        PacEntry? entry = EntryFor(Meta(item));
        if (entry == null)
        {
            EnsurePopulated(item);
            item.Collapsed = !item.Collapsed;
            return;
        }

        string name = entry.Name;
        if (IsAudio(name))
        {
            PlayPreview(entry);
        }
        else if (IsImage(name))
        {
            OpenEntry(entry);
        }
        else if (IsTable(name))
        {
            OpenTable(entry);
        }
        else if (IsNmv(name))
        {
            PlayNmv(entry);
        }
        else if (IsMpeg(name))
        {
            PlayMpeg(entry);
        }
        else if (IsScript(name))
        {
            OpenScript(entry);
        }
        else if (IsSpm(name))
        {
            OpenSpm(entry);
        }
        else
        {
            ExtractEntry(entry);
        }
    }

    /// <summary>Single click: show images and audio in the Inspector.</summary>
    private void OnSelected(TreeItem item)
    {
        PacEntry? entry = EntryFor(Meta(item));
        if (entry != null && (IsImage(entry.Name) || IsAudio(entry.Name)))
        {
            OpenEntry(entry);
        }
    }

    private void OnMouseSelected(TreeItem item, MouseButton button)
    {
        if (button != MouseButton.Right)
        {
            return;
        }

        string meta = Meta(item);
        PopupMenu menu = EnsureMenu();
        menu.Clear();

        PacEntry? entry = EntryFor(meta);
        if (entry != null)
        {
            string name = entry.Name;
            if (IsAudio(name))
            {
                Add(menu, "Play", MenuId.Play);
                Add(menu, "Stop", MenuId.Stop);
                menu.AddSeparator();
            }
            else if (IsImage(name))
            {
                Add(menu, "Open in Inspector", MenuId.Open);
                menu.AddSeparator();
            }
            else if (IsTable(name))
            {
                Add(menu, "Open table", MenuId.OpenTable);
                Add(menu, "Export as CSV", MenuId.ExportCsv);
                menu.AddSeparator();
            }
            else if (IsNmv(name))
            {
                Add(menu, "Play", MenuId.PlayNmv);
                Add(menu, "Export frames", MenuId.ExportNmv);
                menu.AddSeparator();
            }
            else if (IsMpeg(name))
            {
                Add(menu, "Play", MenuId.PlayMpeg);
                menu.AddSeparator();
            }
            else if (IsSpm(name))
            {
                Add(menu, "Open sprites", MenuId.OpenSpm);
                Add(menu, "Export sprites as PNG", MenuId.ExportSpm);
                menu.AddSeparator();
            }
            else if (IsScript(name))
            {
                Add(menu, "Open script", MenuId.OpenScript);
                Add(menu, "Export dialogue", MenuId.ExportDialogue);
                Add(menu, "Run in player", MenuId.RunScript);
                menu.AddSeparator();
            }

            Add(menu, "Extract", MenuId.Extract);
        }
        else if (meta.StartsWith(ArchivePrefix, StringComparison.Ordinal))
        {
            Add(menu, "Extract whole archive…", MenuId.ExtractArchive);
        }

        Add(menu, "Copy path", MenuId.CopyPath);
        Add(menu, "Print info", MenuId.Info);
        menu.AddSeparator();
        Add(menu, "Remount archives", MenuId.Remount);

        menu.ResetSize();
        menu.Position = DisplayServer.MouseGetPosition();
        menu.Popup();
    }

    private static void Add(PopupMenu menu, string label, MenuId id) => menu.AddItem(label, (int)id);

    private void OnMenuPressed(long rawId)
    {
        var id = (MenuId)rawId;
        if (id == MenuId.Remount)
        {
            Remount();
            return;
        }

        if (id == MenuId.Stop)
        {
            StopPreview();
            return;
        }

        TreeItem? item = ResolveTree()?.GetSelected();
        if (item == null || _fs == null)
        {
            return;
        }

        string meta = Meta(item);
        if (id == MenuId.CopyPath)
        {
            string path = meta;
            if (meta == GameRootMeta)
            {
                path = PacFileSystem.Scheme;
            }
            else if (meta.StartsWith(ArchivePrefix, StringComparison.Ordinal))
            {
                path = PacFileSystem.Scheme + meta[ArchivePrefix.Length..] + "/";
            }

            DisplayServer.ClipboardSet(path);
            GD.Print("[maji_mount] copied " + path);
            return;
        }

        PacEntry? entry = EntryFor(meta);
        if (entry != null)
        {
            switch (id)
            {
                case MenuId.Play: PlayPreview(entry); break;
                case MenuId.Open: OpenEntry(entry); break;
                case MenuId.OpenTable: OpenTable(entry); break;
                case MenuId.ExportCsv: ExportCsv(entry); break;
                case MenuId.PlayNmv: PlayNmv(entry); break;
                case MenuId.ExportNmv: ExportNmv(entry); break;
                case MenuId.PlayMpeg: PlayMpeg(entry); break;
                case MenuId.OpenScript: OpenScript(entry); break;
                case MenuId.ExportDialogue: ExportDialogue(entry); break;
                case MenuId.RunScript: RunInPlayer(entry); break;
                case MenuId.OpenSpm: OpenSpm(entry); break;
                case MenuId.ExportSpm: ExportSpm(entry); break;
                case MenuId.Extract: ExtractEntry(entry); break;
                case MenuId.Info:
                    GD.Print("[maji_mount] " + Describe(entry).Replace("\n", "\n    "));
                    break;
            }

            return;
        }

        if (meta == GameRootMeta)
        {
            if (id == MenuId.Info)
            {
                GD.Print($"[maji_mount] game:// — {_fs.GameDirectory}\n    {_fs.Archives.Count} archive(s)");
            }

            return;
        }

        if (meta.StartsWith(ArchivePrefix, StringComparison.Ordinal) &&
            _fs.TryGetArchive(meta[ArchivePrefix.Length..], out PacArchive archive))
        {
            if (id == MenuId.ExtractArchive)
            {
                ConfirmExtractArchive(archive);
            }
            else if (id == MenuId.Info)
            {
                GD.Print($"[maji_mount] game://{archive.Name} — {archive.FilePath}\n    " +
                         $"{archive.Entries.Count} files, pack type {archive.PackType}, " +
                         HumanSize(archive.Length));
            }
        }
    }

    private PopupMenu EnsureMenu()
    {
        if (_menu != null && GodotObject.IsInstanceValid(_menu))
        {
            return _menu;
        }

        _menu = new PopupMenu();
        _menu.IdPressed += OnMenuPressed;
        EditorInterface.Singleton.GetBaseControl().AddChild(_menu);
        return _menu;
    }

    private void FreeMenus()
    {
        FreeNode(_menu);
        _menu = null;
        FreeNode(_confirm);
        _confirm = null;
    }

    /// <summary>Starts the scene player on this script (see scenes/player/ScenePlayer.cs).</summary>
    private static void RunInPlayer(PacEntry entry)
    {
        using (var file = FileAccess.Open("user://maji_run.txt", FileAccess.ModeFlags.Write))
        {
            file?.StoreString(entry.Name);
        }

        EditorInterface.Singleton.PlayCustomScene("res://scenes/player/ScenePlayer.tscn");
    }
}
#endif
