using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Godot;
using MajikoiRPlus.Game;
using Nexas.Pac;

namespace MajikoiRPlus.Achievements;

internal sealed class AchievementIcons
{
    const int Size = 240;
    readonly Dictionary<IconLayer[], Texture2D?> textures = new();
    readonly Dictionary<IconLayer[], Texture2D> greys = new();
    readonly Dictionary<string, FileInfo?> archives = new();
    readonly Func<GameId, string?> directory;
    readonly string cache;
    MajikoiR? minigames;

    public AchievementIcons(Func<GameId, string?> directory, string cache)
    {
        this.directory = directory;
        this.cache = cache;
    }

    public void Reset()
    {
        textures.Clear();
        greys.Clear();
        archives.Clear();
        minigames = null;
        ryoukenFolder = null;
    }

    public Texture2D? Get(IconLayer[]? layers, bool grey = false)
    {
        if (layers == null || layers.Length == 0) return null;
        if (!textures.TryGetValue(layers, out var texture))
        {
            try
            {
                using var image = Load(layers);
                if (image != null)
                {
                    image.GenerateMipmaps();
                    texture = ImageTexture.CreateFromImage(image);
                }
            }
            catch (Exception e)
            {
                GD.PushWarning($"Could not load achievement picture {layers[0].Source}: {e.Message}");
            }
            textures[layers] = texture;
        }
        if (!grey || texture == null) return texture;
        if (greys.TryGetValue(layers, out var result)) return result;
        using var copy = (Image)texture.GetImage().Duplicate();
        copy.ClearMipmaps();
        copy.Convert(Image.Format.Rgba8);
        byte[] pixels = copy.GetData();
        for (int i = 0; i < pixels.Length; i += 4)
        {
            float l = 30.6f + 0.55f * (pixels[i] * 0.3f + pixels[i + 1] * 0.59f + pixels[i + 2] * 0.11f);
            pixels[i] = pixels[i + 1] = (byte)l;
            pixels[i + 2] = (byte)(l * 1.06f);
        }
        copy.SetData(Size, Size, false, Image.Format.Rgba8, pixels);
        copy.GenerateMipmaps();
        return greys[layers] = ImageTexture.CreateFromImage(copy);
    }

    const string RyoukenPrefix = "Ryouken/", ShakadouPrefix = "Shakadou/";

    string? NvlFolder(string prefix) => prefix == ShakadouPrefix ? directory(GameId.Shakadou) : RyoukenFolder();

    string? ryoukenFolder;

    string? RyoukenFolder()
    {
        if (ryoukenFolder != null) return ryoukenFolder;
        var candidates = new List<string?> { directory(GameId.Ryouken) };
        foreach (GameId game in new[] { GameId.Original, GameId.S, GameId.A1, GameId.A2, GameId.A3, GameId.A4, GameId.A5, GameId.Plus })
            if (directory(game) is string folder && Path.GetDirectoryName(folder.TrimEnd('/', '\\')) is string root)
                candidates.Add(Path.Combine(root, "Maji de Watashi ni Koishinasai! A-Ryouken Route After", MajikoiRPlus.Ryouken.RyoukenData.Title));
        return ryoukenFolder = candidates.FirstOrDefault(c => c != null && File.Exists(Path.Combine(c, "arc0.dat")));
    }

    public bool Loaded(IconLayer[] layers) => textures.ContainsKey(layers);

    FileInfo? Resolve(string key)
    {
        if (archives.TryGetValue(key, out var file)) return file;
        string? path = null;
        if (key is "Mahjong" or "CardBattle")
        {
            minigames ??= MajikoiR.Open(directory(GameId.MajikoiR));
            path = minigames?.ArtPath;
        }
        if (key.Split('/') is [var game, var archive] && Enum.TryParse<GameId>(game, out var id)
            && directory(id) is string folder && archive == Path.GetFileName(archive))
        {
            path = Path.Combine(folder, archive);
            if (!File.Exists(path))
                path = Directory.EnumerateFiles(folder).FirstOrDefault(f =>
                    string.Equals(Path.GetFileName(f), archive, StringComparison.OrdinalIgnoreCase));
        }
        return archives[key] = path == null ? null : new FileInfo(path);
    }

    Image? Load(IconLayer[] layers)
    {
        var sources = new List<(IconLayer Layer, string Archive, string Name)>();
        string key = "v1" + JsonSerializer.Serialize(layers);
        foreach (var layer in layers)
        {
            string? prefix = new[] { RyoukenPrefix, ShakadouPrefix }.FirstOrDefault(layer.Source.StartsWith);
            if (prefix != null)
            {
                if (NvlFolder(prefix) is not string ryouken) return null;
                sources.Add((layer, prefix, layer.Source[prefix.Length..]));
                foreach (string arc in new[] { "arc0.dat", "arc1.dat", "arc2.dat" })
                {
                    var info = new FileInfo(Path.Combine(ryouken, arc));
                    key += $"|{info.FullName}|{(info.Exists ? info.Length : 0)}";
                }
                continue;
            }
            int split = layer.Source.LastIndexOf('/');
            if (split < 1 || Resolve(layer.Source[..split]) is not { Exists: true } file) return null;
            sources.Add((layer, file.FullName, layer.Source[(split + 1)..]));
            key += $"|{file.FullName}|{file.Length}|{file.LastWriteTimeUtc.Ticks}";
        }

        string path = cache.PathJoin(key.Sha256Text() + ".png");
        if (Godot.FileAccess.FileExists(path))
        {
            var saved = Image.LoadFromFile(path);
            if (saved != null && saved.GetSize() == new Vector2I(Size, Size)) return saved;
            saved?.Dispose();
        }

        using var canvas = Image.CreateEmpty(Size, Size, false, Image.Format.Rgba8);
        canvas.Fill(new Color("efe6d5"));
        foreach (var group in sources.GroupBy(s => s.Archive))
        {
            if (group.Key is RyoukenPrefix or ShakadouPrefix)
            {
                var data = new MajikoiRPlus.Ryouken.RyoukenData(NvlFolder(group.Key)!);
                foreach (var (layer, _, name) in group)
                {
                    using var picture = MajikoiRPlus.Ryouken.RyoukenPlayer.Picture(data, name);
                    if (picture == null || !Draw(canvas, picture, layer)) return null;
                }
                continue;
            }
            if (minigames != null && group.Key == Path.GetFullPath(minigames.ArtPath))
            {
                foreach (var (layer, _, name) in group)
                {
                    using var picture = minigames.Picture(name);
                    if (picture == null || !Draw(canvas, picture, layer)) return null;
                }
                continue;
            }
            using var pac = PacArchive.Open(group.Key);
            foreach (var (layer, _, name) in group)
            {
                if (!pac.TryGetEntry(name, out var entry)) return null;
                using var source = new Image();
                byte[] bytes = entry.ReadAllBytes();
                Error error = entry.Extension == ".bmp" ? source.LoadBmpFromBuffer(bytes) : source.LoadPngFromBuffer(bytes);
                if (error != Error.Ok || !Draw(canvas, source, layer)) return null;
            }
        }

        if (DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath(cache)) == Error.Ok)
            canvas.SavePng(path);
        return (Image)canvas.Duplicate();
    }

    static bool Draw(Image canvas, Image source, IconLayer layer)
    {
        if (layer.Crop is not [var x, var y, var w, var h] || w <= 0 || h <= 0) return false;
        var crop = new Rect2I(x, y, w, h);
        var area = crop.Intersection(new Rect2I(Vector2I.Zero, source.GetSize()));
        if (!area.HasArea()) return false;
        var dest = layer.Dest is [var dx, var dy, var dw, var dh]
            ? new Rect2I(dx, dy, dw, dh) : new Rect2I(0, 0, Size, Size);
        source.Convert(Image.Format.Rgba8);
        using var part = Image.CreateEmpty(w, h, false, Image.Format.Rgba8);
        part.Fill(Colors.Transparent);
        part.BlitRect(source, area, area.Position - crop.Position);
        if (layer.Rotate) part.Rotate90(ClockDirection.Clockwise);
        part.Resize(dest.Size.X, dest.Size.Y, Image.Interpolation.Cubic);
        canvas.BlendRect(part, new Rect2I(Vector2I.Zero, dest.Size), dest.Position);
        return true;
    }
}
