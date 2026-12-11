#if TOOLS
using System;
using Godot;

namespace MajiRemake.Editor;

/// <summary>
/// Lets Godot load files straight out of the mounted archives:
///   GD.Load&lt;Texture2D&gt;("game://System/movie04.png")
///   GD.Load&lt;AudioStream&gt;("game://Se/se_455.ogg")
/// Images come back as ImageTexture, .ogg as AudioStreamOggVorbis.
/// </summary>
[Tool]
public partial class PacResourceLoader : ResourceFormatLoader
{
    private static readonly string[] Extensions = { "png", "bmp", "jpg", "jpeg", "ogg" };

    private static Func<string, byte[]?>? _resolver;

    public static void SetResolver(Func<string, byte[]?>? resolver) => _resolver = resolver;

    public static bool Recognises(string path)
    {
        if (!path.StartsWith(Nexas.Pac.PacFileSystem.Scheme, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        foreach (string extension in Extensions)
        {
            if (path.EndsWith("." + extension, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Turns file bytes into a texture or audio stream, chosen by extension.</summary>
    public static Resource? Decode(string path, byte[] bytes, out string error)
    {
        error = string.Empty;
        string lower = path.ToLowerInvariant();
        string name = NameOf(path);

        if (lower.EndsWith(".ogg", StringComparison.Ordinal))
        {
            AudioStreamOggVorbis? stream = AudioStreamOggVorbis.LoadFromBuffer(bytes);
            if (stream is null)
            {
                error = "not a valid Ogg Vorbis stream";
                return null;
            }

            stream.ResourceName = name;
            return stream;
        }

        var image = new Image();
        Error result;
        if (lower.EndsWith(".png", StringComparison.Ordinal))
        {
            result = image.LoadPngFromBuffer(bytes);
        }
        else if (lower.EndsWith(".bmp", StringComparison.Ordinal))
        {
            result = image.LoadBmpFromBuffer(bytes);
        }
        else if (lower.EndsWith(".jpg", StringComparison.Ordinal) ||
                 lower.EndsWith(".jpeg", StringComparison.Ordinal))
        {
            result = image.LoadJpgFromBuffer(bytes);
        }
        else
        {
            error = "no decoder for this file type";
            return null;
        }

        if (result != Error.Ok)
        {
            error = "image decode failed (" + result + ")";
            return null;
        }

        ImageTexture texture = ImageTexture.CreateFromImage(image);
        texture.ResourceName = name;
        return texture;
    }

    public static string NameOf(string path)
    {
        int slash = path.LastIndexOfAny(new[] { '/', '\\' });
        return slash >= 0 ? path[(slash + 1)..] : path;
    }

    public override string[] _GetRecognizedExtensions() => Extensions;

    public override bool _RecognizePath(string path, StringName type) => Recognises(path);

    public override bool _Exists(string path) => Recognises(path);

    public override bool _HandlesType(StringName type)
    {
        string name = type.ToString();
        return name is "Texture2D" or "ImageTexture" or "Texture" or "AudioStream" or
            "AudioStreamOggVorbis" or "Resource";
    }

    public override string _GetResourceType(string path)
    {
        if (!Recognises(path))
        {
            return string.Empty;
        }

        return path.EndsWith(".ogg", StringComparison.OrdinalIgnoreCase)
            ? "AudioStreamOggVorbis"
            : "ImageTexture";
    }

    public override Variant _Load(
        string path, string originalPath, bool useSubThreads, int cacheMode)
    {
        if (!Recognises(path))
        {
            return Variant.CreateFrom((int)Error.FileUnrecognized);
        }

        byte[]? bytes = _resolver?.Invoke(path);
        if (bytes is null)
        {
            GD.PushWarning("[maji_mount] not found in the mounted archives: " + path);
            return Variant.CreateFrom((int)Error.FileNotFound);
        }

        Resource? resource = Decode(path, bytes, out string error);
        if (resource is null)
        {
            GD.PushWarning("[maji_mount] " + path + ": " + error);
            return Variant.CreateFrom((int)Error.FileCorrupt);
        }

        resource.ResourcePath = path;
        return resource;
    }
}
#endif
