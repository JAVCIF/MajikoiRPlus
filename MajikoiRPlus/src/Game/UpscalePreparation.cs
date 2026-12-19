using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Godot;
using Nexas.Formats;
using Nexas.Pac;

namespace MajikoiRPlus.Game;

public sealed class UpscalePreparation
{
    private static readonly string[] Pictures = { ".png", ".bmp", ".jpg", ".jpeg" };
    private static readonly HashSet<string> SkippedArchives = new(StringComparer.OrdinalIgnoreCase) { "Thumbnail" };
    private static readonly HashSet<string> SkippedPictures = new(StringComparer.OrdinalIgnoreCase) { "Interlace.png" };

    private readonly string? _directory;
    private readonly string? _language;
    private readonly CancellationTokenSource _cancel = new();
    private int _total;
    private int _handled;
    private int _queued;
    private volatile bool _finished;
    private readonly DateTime _started = DateTime.UtcNow;

    private UpscalePreparation(string? directory, string? language)
    {
        _directory = directory;
        _language = language;
    }

    public int Total => _total;

    public bool Finished => _finished;

    public int Done => Math.Max(0, _handled - Math.Min(Upscaler.Backlog, _queued));

    public TimeSpan? Remaining
    {
        get
        {
            double seconds = (DateTime.UtcNow - _started).TotalSeconds;
            int done = Done;
            if (done < 8 || seconds < 5 || _total <= done)
            {
                return null;
            }

            return TimeSpan.FromSeconds(seconds / done * (_total - done));
        }
    }

    public static bool Needed(string? directory, string? language) =>
        Upscaler.Enabled && Upscaler.Available && !File.Exists(Marker(directory, language));

    public static UpscalePreparation Start(string? directory, string? language)
    {
        var preparation = new UpscalePreparation(directory, language);
        new Thread(preparation.Work) { IsBackground = true, Name = "UpscalePreparation", Priority = ThreadPriority.BelowNormal }.Start();
        return preparation;
    }

    public void Cancel() => _cancel.Cancel();

    private static string Marker(string? directory, string? language)
    {
        byte[] name = SHA1.HashData(Encoding.UTF8.GetBytes((directory ?? "").ToLowerInvariant() + "|" + (language ?? "")));
        return Path.Combine(Upscaler.CacheFolder, "prepared", Convert.ToHexString(name).ToLowerInvariant()[..16]);
    }

    private void Work()
    {
        try
        {
            Prepare();
        }
        catch (Exception error)
        {
            GD.PushWarning($"Upscaler: preparation stopped: {error.Message}");
        }

        _finished = true;
    }

    private void Prepare()
    {
        using GameData? data = GameData.Open(_language, _directory);
        if (data == null)
        {
            return;
        }

        var spmNames = new List<string>();
        var pictureNames = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (PacArchive archive in data.Files.Archives)
        {
            if (SkippedArchives.Contains(archive.Name))
            {
                continue;
            }

            foreach (PacEntry entry in archive.Entries)
            {
                if (!seen.Add(entry.Name))
                {
                    continue;
                }

                string extension = Path.GetExtension(entry.Name);
                if (extension.Equals(".spm", StringComparison.OrdinalIgnoreCase))
                {
                    spmNames.Add(entry.Name);
                }
                else if (Pictures.Contains(extension, StringComparer.OrdinalIgnoreCase) && !SkippedPictures.Contains(entry.Name))
                {
                    pictureNames.Add(entry.Name);
                }
            }
        }

        var parts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var patterns = new List<(string Name, int Count)>();
        foreach (string name in spmNames)
        {
            SpmFile? spm = data.LoadSpm(name);
            if (spm == null)
            {
                continue;
            }

            parts.UnionWith(spm.Images);
            patterns.Add((name, spm.Patterns.Count));
        }

        pictureNames.RemoveAll(parts.Contains);
        int stands = data.Stands?.Rows.Count ?? 0;
        var visuals = new List<int>();
        for (int i = 0; i < (data.Visuals?.Rows.Count ?? 0); i++)
        {
            if (data.VisualRow(i) is { } row && row.Length > 11 && row[9] is string overlay && overlay.Length > 0)
            {
                visuals.Add(i);
            }
        }

        data.Forget();
        _total = pictureNames.Count + stands + visuals.Count + patterns.Sum(entry => entry.Count);

        foreach (string name in pictureNames)
        {
            Hand(data, data.LoadImage(name));
        }

        for (int i = 0; i < stands && !Stopped; i++)
        {
            Hand(data, data.RenderStand(i)?.Image);
        }

        foreach (int visual in visuals)
        {
            Hand(data, Stopped ? null : Visual(data, visual));
        }

        foreach ((string name, int count) in patterns)
        {
            SpmFile? spm = Stopped ? null : data.LoadSpm(name);
            bool window = name.Equals("Interface.spm", StringComparison.OrdinalIgnoreCase);
            for (int pattern = 0; pattern < count; pattern++)
            {
                bool skip = spm == null || (window && pattern == 0) || spm.Patterns[pattern].Parts.Count == 0;
                Hand(data, skip ? null : data.RenderSpmPattern(spm!, pattern));
            }
        }

        while (Upscaler.Backlog > 0 && !Stopped)
        {
            Thread.Sleep(250);
        }

        if (!Stopped)
        {
            string marker = Marker(_directory, _language);
            Directory.CreateDirectory(Path.GetDirectoryName(marker)!);
            File.WriteAllText(marker, DateTime.UtcNow.ToString("o"));
        }
    }

    private bool Stopped => _cancel.IsCancellationRequested || !Upscaler.Available || !Upscaler.Enabled;

    private void Hand(GameData data, Image? image)
    {
        if (!Stopped && Upscaler.Prepare(image, _cancel.Token))
        {
            Interlocked.Increment(ref _queued);
        }

        if (Interlocked.Increment(ref _handled) % 64 == 0)
        {
            data.Forget();
        }
    }

    private static Image? Visual(GameData data, int visual)
    {
        object[]? row = data.VisualRow(visual);
        if (row == null || row[8] is not string baseName || baseName.Length == 0 || data.LoadImage(baseName) is not Image baseImage)
        {
            return null;
        }

        if (row[9] is not string overlayName || data.LoadImage(overlayName) is not Image overlay)
        {
            return null;
        }

        if (overlayName.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
        {
            Image copy = (Image)overlay.Duplicate();
            copy.Convert(Image.Format.Rgba8);
            byte[] bytes = copy.GetData();
            for (int i = 0; i < bytes.Length; i += 4)
            {
                if (bytes[i] == 0 && bytes[i + 1] == 0 && bytes[i + 2] == 0)
                {
                    bytes[i + 3] = 0;
                }
            }

            overlay = Image.CreateFromData(copy.GetWidth(), copy.GetHeight(), false, Image.Format.Rgba8, bytes);
        }

        Image picture = (Image)baseImage.Duplicate();
        if (picture.GetFormat() != overlay.GetFormat())
        {
            picture.Convert(overlay.GetFormat());
        }

        picture.BlendRect(overlay, new Rect2I(Vector2I.Zero, overlay.GetSize()), new Vector2I((int)row[10], (int)row[11]));
        return picture;
    }
}
