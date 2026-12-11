#if TOOLS
using System;
using Godot;
using Nexas.Pac;

namespace MajiRemake.Editor;

public partial class MajiMountPlugin
{
    private AudioStreamPlayer? _preview;

    private static bool IsAudio(string name) =>
        name.EndsWith(".ogg", StringComparison.OrdinalIgnoreCase);

    private static bool IsImage(string name) =>
        name.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
        name.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase) ||
        name.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
        name.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase);

    /// <summary>Single click: show images and audio in the Inspector.</summary>
    private void OnSelected(TreeItem item)
    {
        string meta = item.GetMetadata(0).AsString();
        if (!TryGetEntryMeta(meta, out PacEntry entry))
        {
            return;
        }

        if (IsImage(entry.Name))
        {
            OpenImage(entry);
        }
        else if (IsAudio(entry.Name))
        {
            Resource? stream = LoadEntry(entry);
            if (stream is not null)
            {
                EditorInterface.Singleton.EditResource(stream);
            }
        }
    }

    private void OpenImage(PacEntry entry)
    {
        Resource? texture = LoadEntry(entry);
        if (texture is not null)
        {
            EditorInterface.Singleton.EditResource(texture);
        }
    }

    private void PlayPreview(PacEntry entry)
    {
        if (LoadEntry(entry) is not AudioStream stream)
        {
            return;
        }

        AudioStreamPlayer player = EnsurePreview();
        player.Stream = stream;
        player.Play();

        GD.Print("[maji_mount] playing " + entry.QualifiedPath + " — " +
            stream.GetLength().ToString("0.00") + "s");
    }

    private Resource? LoadEntry(PacEntry entry)
    {
        try
        {
            Resource? resource = PacResourceLoader.Decode(entry.QualifiedPath,
                entry.ReadAllBytes(), out string error);
            if (resource is null)
            {
                GD.PushError("[maji_mount] " + entry.QualifiedPath + ": " + error);
            }

            return resource;
        }
        catch (Exception exception)
        {
            GD.PushError("[maji_mount] " + entry.QualifiedPath + ": " + exception.Message);
            return null;
        }
    }

    private void StopPreview()
    {
        if (_preview is not null && GodotObject.IsInstanceValid(_preview))
        {
            _preview.Stop();
        }
    }

    private AudioStreamPlayer EnsurePreview()
    {
        if (_preview is not null && GodotObject.IsInstanceValid(_preview))
        {
            return _preview;
        }

        _preview = new AudioStreamPlayer { Bus = "Master" };
        EditorInterface.Singleton.GetBaseControl().AddChild(_preview);
        return _preview;
    }
}
#endif
