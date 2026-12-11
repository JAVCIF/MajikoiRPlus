#if TOOLS
using System;
using Godot;

namespace MajiRemake.Editor;

/// <summary>
/// Lets Godot load files straight out of the mounted archives:
///   GD.Load("game://System/movie04.png")  -> ImageTexture
///   GD.Load("game://Se/se_455.ogg")       -> AudioStreamOggVorbis
/// </summary>
[Tool]
public partial class PacResourceLoader : ResourceFormatLoader
{
    public const string Scheme = "game://";
    private static readonly string[] Extensions = { "png", "bmp", "jpg", "jpeg", "ogg" };

    /// <summary>Reads a game:// path; set by the plugin. Returns null when nothing matches.</summary>
    public Func<string, byte[]?>? Resolver { get; set; }

    public static bool Recognises(string path) =>
        path.StartsWith(Scheme, StringComparison.Ordinal) &&
        Array.IndexOf(Extensions, path.GetExtension().ToLowerInvariant()) >= 0;

    /// <summary>Turns file bytes into a texture or an audio stream, chosen by extension; null on failure.</summary>
    public static Resource? Decode(string path, byte[] bytes)
    {
        string extension = path.GetExtension().ToLowerInvariant();
        if (extension == "ogg")
        {
            AudioStreamOggVorbis? stream = AudioStreamOggVorbis.LoadFromBuffer(bytes);
            if (stream != null)
            {
                stream.ResourceName = path.GetFile();
            }

            return stream;
        }

        var image = new Image();
        Error error = extension switch
        {
            "png" => image.LoadPngFromBuffer(bytes),
            "bmp" => image.LoadBmpFromBuffer(bytes),
            "jpg" or "jpeg" => image.LoadJpgFromBuffer(bytes),
            _ => Error.FileUnrecognized,
        };
        if (error != Error.Ok)
        {
            return null;
        }

        ImageTexture texture = ImageTexture.CreateFromImage(image);
        texture.ResourceName = path.GetFile();
        return texture;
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
            return "";
        }

        return path.GetExtension().ToLowerInvariant() == "ogg" ? "AudioStreamOggVorbis" : "ImageTexture";
    }

    public override Variant _Load(string path, string originalPath, bool useSubThreads, int cacheMode)
    {
        if (!Recognises(path))
        {
            return (int)Error.FileUnrecognized;
        }

        byte[]? bytes = Resolver?.Invoke(path);
        if (bytes == null || bytes.Length == 0)
        {
            GD.PushWarning("[maji_mount] not found in the mounted archives: " + path);
            return (int)Error.FileNotFound;
        }

        Resource? resource = Decode(path, bytes);
        if (resource == null)
        {
            GD.PushWarning("[maji_mount] could not decode " + path);
            return (int)Error.FileCorrupt;
        }

        resource.ResourcePath = path;
        return resource;
    }
}
#endif
