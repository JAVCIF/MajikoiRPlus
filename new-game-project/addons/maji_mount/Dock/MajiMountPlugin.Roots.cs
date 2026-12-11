#if TOOLS
using System;
using System.Collections.Generic;
using Godot;
using Nexas.Pac;

namespace MajiRemake.Editor;

/// <summary>The game:// root in the FileSystem dock: injection, lazy folders, signal hand-off.</summary>
public partial class MajiMountPlugin
{
    private const string PlaceholderMeta = "__maji_placeholder__";
    private const string GameRootMeta = "__maji_game_root__";
    private const string ArchivePrefix = "pacdir:";
    private static readonly Color ArchiveColor = new(1.0f, 0.62f, 0.78f);

    private Tree? _tree;
    private Tree? _hookedTree;
    private TreeItem? _rootItem;
    private readonly List<TreeItem> _pending = new();
    private readonly HashSet<string> _expanded = new();


    private Tree? ResolveTree()
    {
        if (_tree != null && GodotObject.IsInstanceValid(_tree))
        {
            return _tree;
        }

        FileSystemDock? dock = EditorInterface.Singleton.GetFileSystemDock();
        _tree = dock != null ? FindByClass(dock, "Tree", 0) as Tree : null;
        return _tree;
    }

    private void Inject()
    {
        if (_fs == null)
        {
            return;
        }

        Tree? tree = ResolveTree();
        TreeItem? root = tree?.GetRoot();
        if (tree == null || root == null)
        {
            return;
        }

        if (_hookedTree == null || !GodotObject.IsInstanceValid(_hookedTree) || _hookedTree != tree)
        {
            Unhook();
            _hookedTree = tree;
            tree.ItemCollapsed += OnItemCollapsed;
            tree.GuiInput += OnTreeGuiInput;
        }

        RemoveRoot();

        if (_fs.Archives.Count == 0)
        {
            GD.Print("[maji_mount] no .pac archives in " + _fs.GameDirectory);
            return;
        }

        TreeItem game = tree.CreateItem(root);
        game.SetText(0, PacFileSystem.Scheme);
        game.SetMetadata(0, GameRootMeta);
        game.SetSelectable(0, false);
        game.SetIcon(0, FolderIcon());
        game.SetIconModulate(0, ArchiveColor);
        game.SetTooltipText(0, $"{_fs.GameDirectory}\n{_fs.Archives.Count} archive(s)");
        AddPlaceholder(tree, game);
        game.Collapsed = true;
        _rootItem = game;

        TreeItem? resRoot = FindResRoot(root);
        if (resRoot != null)
        {
            game.MoveBefore(resRoot);
        }

        RestoreExpansion(game);
    }

    private void Unhook()
    {
        if (_hookedTree != null && GodotObject.IsInstanceValid(_hookedTree))
        {
            _hookedTree.ItemCollapsed -= OnItemCollapsed;
            _hookedTree.GuiInput -= OnTreeGuiInput;
        }

        _hookedTree = null;
    }

    private void RemoveRoot()
    {
        if (_rootItem != null && GodotObject.IsInstanceValid(_rootItem))
        {
            _rootItem.GetParent()?.RemoveChild(_rootItem);
            _rootItem.Free();
        }

        _rootItem = null;
        _pending.Clear();
    }

    private void RestoreExpansion(TreeItem item)
    {
        if (!_expanded.Contains(Meta(item)))
        {
            return;
        }

        EnsurePopulated(item);
        item.Collapsed = false;
        for (TreeItem? child = item.GetFirstChild(); child != null; child = child.GetNext())
        {
            if (Meta(child).StartsWith(ArchivePrefix, StringComparison.Ordinal))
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

        string meta = Meta(item);
        if (item.Collapsed)
        {
            _expanded.Remove(meta);
        }
        else
        {
            _expanded.Add(meta);
        }

        if (item.Collapsed || _fs == null || !HasPlaceholder(item))
        {
            return;
        }

        _pending.Add(item);
        Callable.From(FlushPending).CallDeferred();
    }

    private void FlushPending()
    {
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
        if (!HasPlaceholder(item) || _fs == null)
        {
            return;
        }

        TreeItem placeholder = item.GetChild(0);
        item.RemoveChild(placeholder);
        placeholder.Free();

        string meta = Meta(item);
        if (meta == GameRootMeta)
        {
            PopulateGame(item);
        }
        else if (meta.StartsWith(ArchivePrefix, StringComparison.Ordinal) &&
                 _fs.TryGetArchive(meta[ArchivePrefix.Length..], out PacArchive archive))
        {
            PopulateArchive(item, archive);
        }
    }

    /// <summary>game:// holds one folder per .pac.</summary>
    private void PopulateGame(TreeItem parent)
    {
        Tree? tree = ResolveTree();
        if (tree == null || _fs == null)
        {
            return;
        }

        foreach (PacArchive archive in _fs.ArchivesByName)
        {
            TreeItem item = tree.CreateItem(parent);
            item.SetText(0, archive.Name);
            item.SetMetadata(0, ArchivePrefix + archive.Name);
            item.SetIcon(0, FolderIcon());
            item.SetIconModulate(0, ArchiveColor);
            item.SetTooltipText(0, $"{archive.FilePath}\n{archive.Entries.Count} files · " +
                                   $"pack type {archive.PackType} · {HumanSize(archive.Length)}");
            AddPlaceholder(tree, item);
            item.Collapsed = true;
        }
    }

    private void PopulateArchive(TreeItem parent, PacArchive archive)
    {
        Tree? tree = ResolveTree();
        if (tree == null)
        {
            return;
        }

        var entries = new List<PacEntry>(archive.Entries);
        entries.Sort((a, b) => NaturalCompare(a.Name, b.Name));

        Texture2D? fileIcon = FileIcon();
        foreach (PacEntry entry in entries)
        {
            TreeItem item = tree.CreateItem(parent);
            item.SetText(0, entry.Name);
            item.SetMetadata(0, entry.QualifiedPath);
            Texture2D? icon = IconFor(entry.Name) ?? fileIcon;
            if (icon != null)
            {
                item.SetIcon(0, icon);
            }

            item.SetTooltipText(0, Describe(entry));
        }
    }

    private static bool HasPlaceholder(TreeItem item) =>
        item.GetChildCount() == 1 && Meta(item.GetChild(0)) == PlaceholderMeta;

    private static void AddPlaceholder(Tree tree, TreeItem parent)
    {
        TreeItem placeholder = tree.CreateItem(parent);
        placeholder.SetText(0, "…");
        placeholder.SetSelectable(0, false);
        placeholder.SetMetadata(0, PlaceholderMeta);
    }

    private static TreeItem? FindResRoot(TreeItem root)
    {
        for (TreeItem? child = root.GetFirstChild(); child != null; child = child.GetNext())
        {
            if (child.GetText(0).StartsWith("res://", StringComparison.Ordinal))
            {
                return child;
            }
        }

        return null;
    }

    private static string Meta(TreeItem item) => item.GetMetadata(0).AsString();

    // --- Input on our items ---------------------------------------------------------------
    //
    // The dock's handlers for item_activated / item_mouse_selected / multi_selected are
    // native callables that C# cannot hold, so they cannot be taken over. Instead, clicks
    // and keys on game:// items are handled here, in the tree's gui_input signal, which
    // runs before the Tree itself. Accepting the event keeps it from the Tree, so the
    // dock never sees our items and its res:// items work as before.

    private void OnTreeGuiInput(InputEvent @event)
    {
        Tree? tree = _hookedTree;
        if (tree == null || !GodotObject.IsInstanceValid(tree))
        {
            return;
        }

        if (@event is InputEventMouseButton mouse)
        {
            if (mouse.ButtonIndex is not (MouseButton.Left or MouseButton.Right))
            {
                return;
            }

            TreeItem? item = tree.GetItemAtPosition(mouse.Position);
            if (item == null || !IsOurs(item))
            {
                return;
            }

            // Clicks on the fold arrow still go to the Tree; it only folds, never selects.
            if (mouse.ButtonIndex == MouseButton.Left && OnFoldArrow(tree, item, mouse.Position))
            {
                return;
            }

            tree.AcceptEvent();
            if (!mouse.Pressed)
            {
                return;
            }

            tree.GrabFocus();
            SelectQuietly(tree, item);
            if (mouse.ButtonIndex == MouseButton.Right)
            {
                OnMouseSelected(item, MouseButton.Right);
            }
            else if (mouse.DoubleClick)
            {
                OnActivated(item);
            }
            else
            {
                OnSelected(item);
            }

            return;
        }

        if (@event is InputEventKey { Pressed: true } key &&
            key.Keycode is Key.Enter or Key.KpEnter)
        {
            TreeItem? selected = tree.GetSelected();
            if (selected != null && IsOurs(selected))
            {
                tree.AcceptEvent();
                OnActivated(selected);
            }
        }
    }

    /// <summary>Selects one item without the Tree emitting signals the dock would act on.</summary>
    private static void SelectQuietly(Tree tree, TreeItem item)
    {
        if (!item.IsSelectable(0))
        {
            return;
        }

        tree.SetBlockSignals(true);
        tree.DeselectAll();
        item.Select(0);
        tree.SetBlockSignals(false);
        tree.QueueRedraw();
    }

    /// <summary>Whether a click lands on the item's fold arrow (Tree folds when x is within one indent).</summary>
    private static bool OnFoldArrow(Tree tree, TreeItem item, Vector2 position)
    {
        if (item.GetFirstChild() == null)
        {
            return false;
        }

        int depth = 0;
        for (TreeItem? parent = item.GetParent(); parent != null; parent = parent.GetParent())
        {
            depth++;
        }

        if (tree.HideRoot)
        {
            depth--;
        }

        int margin = tree.GetThemeConstant("item_margin");
        StyleBox panel = tree.GetThemeStylebox("panel");
        float start = panel.GetMargin(Side.Left) + depth * margin - tree.GetScroll().X;
        return position.X < start + margin;
    }
}
#endif
