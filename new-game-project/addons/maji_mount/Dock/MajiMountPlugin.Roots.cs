#if TOOLS
using System;
using System.Collections.Generic;
using Godot;
using Nexas.Pac;

namespace MajiRemake.Editor;

public partial class MajiMountPlugin
{
    private void Inject()
    {
        if (_filesystem is null)
        {
            return;
        }

        Tree? tree = ResolveTree();
        TreeItem? root = tree?.GetRoot();
        if (tree is null || root is null)
        {
            return;
        }

        if (_hookedTree is null || !GodotObject.IsInstanceValid(_hookedTree) || _hookedTree != tree)
        {
            Unhook();
            _hookedTree = tree;
            tree.ItemCollapsed += OnItemCollapsed;
            InstallBridge(tree);
        }

        RemoveRoots();

        if (_filesystem.Archives.Count == 0)
        {
            GD.Print("[maji_mount] no .pac archives in " + _filesystem.GameDirectory);
            foreach (string warning in _filesystem.Warnings)
            {
                GD.Print("[maji_mount]   " + warning);
            }

            return;
        }

        TreeItem game = tree.CreateItem(root);
        game.SetText(0, PacFileSystem.Scheme);
        game.SetMetadata(0, GameRootMeta);
        game.SetSelectable(0, false);
        game.SetIcon(0, GetFolderIcon());
        game.SetIconModulate(0, ArchiveColor);
        game.SetTooltipText(0, _filesystem.GameDirectory + "\n" +
            _filesystem.Archives.Count + " archive(s)");
        AddPlaceholder(tree, game);
        game.Collapsed = true;
        _roots.Add(game);

        TreeItem? resRoot = FindResRoot(root);
        if (resRoot is not null)
        {
            game.MoveBefore(resRoot);
        }

        RestoreExpansion(game);
    }

    private void Unhook()
    {
        if (_bridge is not null && GodotObject.IsInstanceValid(_bridge))
        {
            _bridge.Call("uninstall");
        }

        _bridge = null;

        if (_hookedTree is not null && GodotObject.IsInstanceValid(_hookedTree))
        {
            _hookedTree.ItemCollapsed -= OnItemCollapsed;
        }

        _hookedTree = null;
    }

    private void RemoveRoots()
    {
        foreach (TreeItem item in _roots)
        {
            if (!GodotObject.IsInstanceValid(item))
            {
                continue;
            }

            item.GetParent()?.RemoveChild(item);
            item.Free();
        }

        _roots.Clear();
        _pending.Clear();
    }

    private void RestoreExpansion(TreeItem item)
    {
        if (!_expanded.Contains(item.GetMetadata(0).AsString()))
        {
            return;
        }

        EnsurePopulated(item);
        item.Collapsed = false;

        for (TreeItem? child = item.GetFirstChild(); child is not null; child = child.GetNext())
        {
            if (child.GetMetadata(0).AsString().StartsWith(ArchivePrefix, StringComparison.Ordinal))
            {
                RestoreExpansion(child);
            }
        }
    }

    private void OnItemCollapsed(TreeItem item)
    {
        if (!IsOurs(item))
        {
            return;
        }

        string meta = item.GetMetadata(0).AsString();
        if (item.Collapsed)
        {
            _expanded.Remove(meta);
        }
        else
        {
            _expanded.Add(meta);
        }

        if (item.Collapsed || _filesystem is null || !HasPlaceholder(item))
        {
            return;
        }

        _pending.Add(item);
        CallDeferred(nameof(FlushPending));
    }

    private void FlushPending()
    {
        if (_pending.Count == 0)
        {
            return;
        }

        var work = new List<TreeItem>(_pending);
        _pending.Clear();

        foreach (TreeItem item in work)
        {
            if (GodotObject.IsInstanceValid(item))
            {
                EnsurePopulated(item);
            }
        }
    }

    private void EnsurePopulated(TreeItem item)
    {
        if (!HasPlaceholder(item) || _filesystem is null)
        {
            return;
        }

        TreeItem placeholder = item.GetChild(0);
        item.RemoveChild(placeholder);
        placeholder.Free();

        string meta = item.GetMetadata(0).AsString();
        if (meta == GameRootMeta)
        {
            PopulateGame(item);
        }
        else if (meta.StartsWith(ArchivePrefix, StringComparison.Ordinal) &&
                 _filesystem.TryGetArchive(meta[ArchivePrefix.Length..], out PacArchive archive))
        {
            PopulateArchive(item, archive);
        }
    }

    /// <summary>game:// holds one folder per .pac.</summary>
    private void PopulateGame(TreeItem parent)
    {
        Tree? tree = ResolveTree();
        if (tree is null || _filesystem is null)
        {
            return;
        }

        Texture2D folder = GetFolderIcon();

        foreach (PacArchive archive in _filesystem.ArchivesByName)
        {
            TreeItem item = tree.CreateItem(parent);
            item.SetText(0, archive.Name);
            item.SetMetadata(0, ArchivePrefix + archive.Name);
            item.SetIcon(0, folder);
            item.SetIconModulate(0, ArchiveColor);
            item.SetTooltipText(0, archive.FilePath + "\n" +
                archive.Entries.Count.ToString("N0") + " files · pack type " + archive.PackType +
                " · " + FormatSize((ulong)archive.Length));
            AddPlaceholder(tree, item);
            item.Collapsed = true;
        }
    }

    private void PopulateArchive(TreeItem parent, PacArchive archive)
    {
        Tree? tree = ResolveTree();
        if (tree is null)
        {
            return;
        }

        Texture2D file = GetFileIcon();

        var entries = new List<PacEntry>(archive.Entries);
        entries.Sort(static (a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));

        foreach (PacEntry entry in entries)
        {
            TreeItem item = tree.CreateItem(parent);
            item.SetText(0, entry.Name);
            item.SetMetadata(0, entry.QualifiedPath);
            item.SetIcon(0, IconFor(entry.Name) ?? file);
            item.SetTooltipText(0, Describe(entry));
        }
    }

    private static bool HasPlaceholder(TreeItem item) =>
        item.GetChildCount() == 1 &&
        item.GetChild(0).GetMetadata(0).AsString() == PlaceholderMeta;

    private static void AddPlaceholder(Tree tree, TreeItem parent)
    {
        TreeItem placeholder = tree.CreateItem(parent);
        placeholder.SetText(0, "…");
        placeholder.SetSelectable(0, false);
        placeholder.SetMetadata(0, PlaceholderMeta);
    }

    private static TreeItem? FindResRoot(TreeItem root)
    {
        for (TreeItem? child = root.GetFirstChild(); child is not null; child = child.GetNext())
        {
            if (child.GetText(0).StartsWith("res://", StringComparison.Ordinal))
            {
                return child;
            }
        }

        return null;
    }
}
#endif
