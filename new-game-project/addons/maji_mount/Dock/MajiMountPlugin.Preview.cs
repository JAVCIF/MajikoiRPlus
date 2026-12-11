#if TOOLS
using System.Collections.Generic;
using Godot;
using Nexas.Formats;
using Nexas.Pac;

namespace MajiRemake.Editor;

/// <summary>Audio and image previews, the .dat table viewer and the .bin script viewer.</summary>
public partial class MajiMountPlugin
{
    private AudioStreamPlayer? _preview;
    private AcceptDialog? _tableWindow;
    private Tree? _tableTree;
    private AcceptDialog? _scriptWindow;
    private TabContainer? _scriptTabs;
    private readonly List<TextEdit> _scriptViews = new();
    private NexasScript? _script;

    private void FreeWindows()
    {
        foreach (Node? node in new Node?[] { _preview, _tableWindow, _scriptWindow, _spmWindow, _nmvWindow, _mpegPlayer })
        {
            FreeNode(node);
        }

        _preview = null;
        _tableWindow = null;
        _tableTree = null;
        _scriptWindow = null;
        _scriptTabs = null;
        _scriptViews.Clear();
        _script = null;
        _spmWindow = null;
        _spmImages.Clear();
        _spm = null;
        _nmvWindow = null;
        _mpegPlayer = null;
    }

    // --- Images and audio ---------------------------------------------------------------

    private Resource? LoadEntry(PacEntry entry)
    {
        byte[]? bytes = ReadEntry(entry);
        if (bytes == null)
        {
            return null;
        }

        Resource? resource = PacResourceLoader.Decode(entry.QualifiedPath, bytes);
        if (resource == null)
        {
            GD.PushError("[maji_mount] could not decode " + entry.QualifiedPath);
        }

        return resource;
    }

    private void OpenEntry(PacEntry entry)
    {
        Resource? resource = LoadEntry(entry);
        if (resource != null)
        {
            EditorInterface.Singleton.EditResource(resource);
        }
    }

    private void PlayPreview(PacEntry entry)
    {
        if (LoadEntry(entry) is not AudioStream stream)
        {
            return;
        }

        if (_preview == null || !GodotObject.IsInstanceValid(_preview))
        {
            _preview = new AudioStreamPlayer();
            EditorInterface.Singleton.GetBaseControl().AddChild(_preview);
        }

        _preview.Stream = stream;
        _preview.Play();
        GD.Print($"[maji_mount] playing {stream.ResourceName} — {stream.GetLength():0.00}s");
    }

    private void StopPreview()
    {
        if (_preview != null && GodotObject.IsInstanceValid(_preview))
        {
            _preview.Stop();
        }
    }

    // --- Tables (.dat) -----------------------------------------------------------------------

    private static DatTable? ReadTable(PacEntry entry)
    {
        byte[]? bytes = ReadEntry(entry);
        if (bytes == null)
        {
            return null;
        }

        var table = new DatTable();
        if (!table.Parse(bytes))
        {
            GD.PushWarning($"[maji_mount] {entry.QualifiedPath}: {table.Error}");
            return null;
        }

        return table;
    }

    private void OpenTable(PacEntry entry)
    {
        DatTable? table = ReadTable(entry);
        if (table == null)
        {
            return;
        }

        if (_tableWindow == null || !GodotObject.IsInstanceValid(_tableWindow) || _tableTree == null)
        {
            _tableWindow = MakeWindow(new Vector2I(900, 560));
            _tableTree = new Tree
            {
                HideRoot = true,
                ColumnTitlesVisible = true,
                SelectMode = Tree.SelectModeEnum.Row,
                SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            };
            _tableWindow.AddChild(_tableTree);
        }

        Tree tree = _tableTree;
        int columns = table.ColumnCount;
        tree.Clear();
        tree.Columns = columns + 1;
        tree.SetColumnTitle(0, "#");
        tree.SetColumnExpand(0, false);
        tree.SetColumnCustomMinimumWidth(0, 56);
        for (int c = 0; c < columns; c++)
        {
            tree.SetColumnTitle(c + 1, table.ColumnLabel(c));
            tree.SetColumnExpand(c + 1, true);
            tree.SetColumnClipContent(c + 1, true);
        }

        TreeItem root = tree.CreateItem();
        for (int r = 0; r < table.Rows.Count; r++)
        {
            TreeItem item = tree.CreateItem(root);
            item.SetText(0, r.ToString());
            object[] row = table.Rows[r];
            for (int c = 0; c < columns; c++)
            {
                item.SetText(c + 1, row[c]?.ToString() ?? "");
            }
        }

        _tableWindow.Title = $"{entry.QualifiedPath} — {table.Rows.Count} rows × {columns} columns";
        _tableWindow.PopupCenteredRatio(0.75f);
    }

    private void ExportCsv(PacEntry entry)
    {
        DatTable? table = ReadTable(entry);
        if (table == null)
        {
            return;
        }

        string destination = ExtractFolder(entry).PathJoin(entry.Name.GetBaseName().SafeFileName() + ".csv");
        if (WriteText(destination, table.ToCsv()))
        {
            GD.Print($"[maji_mount] {entry.QualifiedPath} -> {destination} ({table.Rows.Count} rows)");
        }
    }

    // --- Scripts (.bin) ------------------------------------------------------------------------

    private static NexasScript? ReadScript(PacEntry entry)
    {
        byte[]? bytes = ReadEntry(entry);
        if (bytes == null)
        {
            return null;
        }

        var script = new NexasScript();
        if (!script.Parse(bytes))
        {
            GD.PushWarning($"[maji_mount] {entry.QualifiedPath}: {script.Error}");
            return null;
        }

        return script;
    }

    /// <summary>Shows a script's dialogue, string constants and code listing in tabs.</summary>
    private void OpenScript(PacEntry entry)
    {
        NexasScript? script = ReadScript(entry);
        if (script == null)
        {
            ExtractEntry(entry);
            return;
        }

        EnsureScriptWindow();
        _script = script;
        int messages = script.Dialogue().Count;
        _scriptViews[0].Text = script.DialogueText();
        _scriptViews[1].Text = script.StringsText();
        _scriptViews[2].Text = "";
        _scriptViews[2].SetMeta("filled", false);
        foreach (TextEdit view in _scriptViews)
        {
            view.ScrollVertical = 0;
        }

        _scriptTabs!.CurrentTab = 0;
        _scriptWindow!.Title = $"{entry.QualifiedPath} — {messages} messages, {script.Strings.Count} " +
                               $"strings, {script.InstructionCount} instructions" +
                               (script.Legacy ? " (older layout)" : "");
        _scriptWindow.PopupCenteredRatio(0.75f);
    }

    private void EnsureScriptWindow()
    {
        if (_scriptWindow != null && GodotObject.IsInstanceValid(_scriptWindow) && _scriptTabs != null)
        {
            return;
        }

        _scriptWindow = MakeWindow(new Vector2I(900, 600));
        _scriptTabs = new TabContainer { SizeFlagsVertical = Control.SizeFlags.ExpandFill };
        _scriptWindow.AddChild(_scriptTabs);
        _scriptViews.Clear();
        foreach (string title in new[] { "Dialogue", "Strings", "Code" })
        {
            var view = new TextEdit
            {
                Name = title,
                Editable = false,
                WrapMode = title == "Dialogue" ? TextEdit.LineWrappingMode.Boundary : TextEdit.LineWrappingMode.None,
                SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            };
            _scriptTabs.AddChild(view);
            _scriptViews.Add(view);
        }

        // The listing can run to hundreds of thousands of lines: build it when first shown.
        _scriptTabs.TabChanged += tab =>
        {
            TextEdit code = _scriptViews[2];
            if (tab == 2 && _script != null && !code.GetMeta("filled", false).AsBool())
            {
                code.Text = _script.Disassembly();
                code.SetMeta("filled", true);
            }
        };
    }

    /// <summary>Writes the dialogue to extracted/&lt;archive&gt;/&lt;name&gt;.txt.</summary>
    private void ExportDialogue(PacEntry entry)
    {
        NexasScript? script = ReadScript(entry);
        if (script == null)
        {
            return;
        }

        string destination = ExtractFolder(entry).PathJoin(entry.Name.GetBaseName().SafeFileName() + ".txt");
        if (WriteText(destination, script.DialogueText()))
        {
            GD.Print($"[maji_mount] {entry.QualifiedPath} -> {destination} ({script.Dialogue().Count} messages)");
        }
    }
}
#endif
