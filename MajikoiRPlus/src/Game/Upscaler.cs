using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using Godot;

namespace MajikoiRPlus.Game;

public static class Upscaler
{
    private const string Model = "realesrgan-x4plus-anime";
    private const int ModelScale = 4;
    private const int MinimumSide = 24;
    private const int BatchSize = 48;
    private const int MemoryLimit = 96;
    private const int ReadyLimit = 32;

    private static readonly object Gate = new();
    private static readonly Dictionary<string, List<ImageTexture>> Waiting = new();
    private static readonly Dictionary<string, Image> Queued = new();
    private static readonly HashSet<string> Running = new();
    private static readonly HashSet<string> Failed = new();
    private static readonly ConcurrentDictionary<string, Image> Ready = new();
    private static readonly Dictionary<string, ImageTexture> Memory = new();
    private static readonly LinkedList<string> MemoryOrder = new();
    private static readonly string? Tool = FindTool();
    private static readonly string CacheRoot = ProjectSettings.GlobalizePath("user://upscale");
    private static bool _enabled = GameIdentity.Upscaling;
    private static bool _broken;
    private static int _failures;
    private static int _factor;
    private static Thread? _worker;
    private static bool _listening;
    private static readonly ConcurrentQueue<(string Key, Image High)> Delivered = new();

    public static bool Enabled
    {
        get => _enabled;
        set
        {
            _enabled = value;
            GameIdentity.Upscaling = value;
        }
    }

    public static bool Available => Tool != null && !_broken;

    public static int Factor
    {
        get
        {
            if (_factor == 0)
            {
                int height = DisplayServer.ScreenGetSize().Y;
                _factor = Math.Clamp((int)Math.Ceiling(height / 600.0), 2, ModelScale);
            }

            return _factor;
        }
    }

    public static string CacheFolder => Path.Combine(CacheRoot, $"{Model}-{Factor}x");

    public static int Backlog
    {
        get
        {
            lock (Gate)
            {
                return Queued.Count + Running.Count;
            }
        }
    }

    public static bool Prepare(Image? image, CancellationToken cancel)
    {
        if (image == null || !Available || !Usable(image))
        {
            return false;
        }

        string key = Key(image);
        if (File.Exists(CachePath(key)))
        {
            return false;
        }

        lock (Gate)
        {
            while (Queued.Count >= BatchSize * 2 && !cancel.IsCancellationRequested && !_broken)
            {
                Monitor.Wait(Gate, 250);
            }

            if (cancel.IsCancellationRequested || _broken || Failed.Contains(key))
            {
                return false;
            }

            Enqueue(key, image);
            return true;
        }
    }

    public static ImageTexture Texture(Image image)
    {
        Listen();
        if (!Usable(image))
        {
            return ImageTexture.CreateFromImage(image);
        }

        string key = Key(image);
        if (Memory.TryGetValue(key, out ImageTexture? known) && GodotObject.IsInstanceValid(known))
        {
            MemoryOrder.Remove(key);
            MemoryOrder.AddFirst(key);
            return known;
        }

        Image? high = Ready.TryRemove(key, out Image? warmed) ? warmed : ReadCache(key);
        if (high != null)
        {
            ImageTexture sharp = ImageTexture.CreateFromImage(high);
            sharp.SetSizeOverride(image.GetSize());
            Remember(key, sharp);
            return sharp;
        }

        ImageTexture texture = ImageTexture.CreateFromImage(image);
        if (Available)
        {
            lock (Gate)
            {
                if (!Failed.Contains(key))
                {
                    if (!Waiting.TryGetValue(key, out List<ImageTexture>? list))
                    {
                        Waiting[key] = list = new List<ImageTexture>();
                    }

                    list.Add(texture);
                    Enqueue(key, image);
                }
            }
        }

        return texture;
    }

    public static void Warm(Image? image)
    {
        if (image == null || !Usable(image))
        {
            return;
        }

        string key = Key(image);
        if (Ready.ContainsKey(key))
        {
            return;
        }

        string path = CachePath(key);
        if (File.Exists(path))
        {
            if (Ready.Count >= ReadyLimit)
            {
                return;
            }

            Image? high = Decode(path);
            if (high != null)
            {
                Ready[key] = high;
            }

            return;
        }

        if (Available)
        {
            lock (Gate)
            {
                if (!Failed.Contains(key))
                {
                    Enqueue(key, image);
                }
            }
        }
    }

    public static void ClearCache()
    {
        lock (Gate)
        {
            Queued.Clear();
            Waiting.Clear();
            Failed.Clear();
        }

        Ready.Clear();
        Memory.Clear();
        MemoryOrder.Clear();
        if (Directory.Exists(CacheRoot))
        {
            try
            {
                Directory.Delete(CacheRoot, true);
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }

    private static bool Usable(Image image) =>
        _enabled
        && !image.IsCompressed()
        && image.GetWidth() >= MinimumSide
        && image.GetHeight() >= MinimumSide;

    private static string Key(Image image)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
        hash.AppendData(BitConverter.GetBytes(image.GetWidth()));
        hash.AppendData(BitConverter.GetBytes(image.GetHeight()));
        hash.AppendData(BitConverter.GetBytes((int)image.GetFormat()));
        hash.AppendData(image.GetData());
        return Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
    }

    private static string CachePath(string key) => Path.Combine(CacheFolder, key[..2], key + ".png");

    private static Image? ReadCache(string key)
    {
        string path = CachePath(key);
        return File.Exists(path) ? Decode(path) : null;
    }

    private static Image? Decode(string path)
    {
        try
        {
            byte[] bytes = File.ReadAllBytes(path);
            var image = new Image();
            if (image.LoadPngFromBuffer(bytes) != Error.Ok)
            {
                File.Delete(path);
                return null;
            }

            if (image.GetFormat() != Image.Format.Rgba8)
            {
                image.Convert(Image.Format.Rgba8);
            }

            return image;
        }
        catch (IOException)
        {
            return null;
        }
        catch (UnauthorizedAccessException)
        {
            return null;
        }
    }

    private static void Remember(string key, ImageTexture texture)
    {
        if (Memory.ContainsKey(key))
        {
            MemoryOrder.Remove(key);
        }

        Memory[key] = texture;
        MemoryOrder.AddFirst(key);
        while (MemoryOrder.Count > MemoryLimit)
        {
            string last = MemoryOrder.Last!.Value;
            MemoryOrder.RemoveLast();
            Memory.Remove(last);
        }
    }

    private static void Enqueue(string key, Image image)
    {
        if (Queued.ContainsKey(key) || Running.Contains(key))
        {
            return;
        }

        Queued[key] = (Image)image.Duplicate();
        if (_worker == null)
        {
            _worker = new Thread(Work) { IsBackground = true, Name = "Upscaler", Priority = ThreadPriority.BelowNormal };
            _worker.Start();
        }

        Monitor.PulseAll(Gate);
    }

    private static void Work()
    {
        while (true)
        {
            lock (Gate)
            {
                while (Queued.Count == 0)
                {
                    Monitor.Wait(Gate);
                }
            }

            Thread.Sleep(300);
            List<KeyValuePair<string, Image>> batch;
            lock (Gate)
            {
                batch = Queued.OrderByDescending(job => Waiting.ContainsKey(job.Key)).Take(BatchSize).ToList();
                foreach (KeyValuePair<string, Image> job in batch)
                {
                    Queued.Remove(job.Key);
                    Running.Add(job.Key);
                }

                Monitor.PulseAll(Gate);
            }

            try
            {
                Run(batch);
            }
            catch (Exception error)
            {
                GD.PushWarning($"Upscaler: {error.Message}");
                Fail(batch.Select(job => job.Key), true);
            }

            lock (Gate)
            {
                foreach (KeyValuePair<string, Image> job in batch)
                {
                    Running.Remove(job.Key);
                }

                if (_broken)
                {
                    foreach (string key in Queued.Keys)
                    {
                        Waiting.Remove(key);
                    }

                    Queued.Clear();
                }

                Monitor.PulseAll(Gate);
            }
        }
    }

    private static void Run(List<KeyValuePair<string, Image>> batch)
    {
        string work = Path.Combine(CacheRoot, "work");
        string input = Path.Combine(work, "in");
        string output = Path.Combine(work, "out");
        if (Directory.Exists(work))
        {
            Directory.Delete(work, true);
        }

        Directory.CreateDirectory(input);
        Directory.CreateDirectory(output);
        foreach (KeyValuePair<string, Image> job in batch)
        {
            Image source = job.Value;
            if (source.GetFormat() != Image.Format.Rgba8)
            {
                source.Convert(Image.Format.Rgba8);
            }

            File.WriteAllBytes(Path.Combine(input, job.Key + ".png"), source.SavePngToBuffer());
        }

        string folder = Path.GetDirectoryName(Tool!)!;
        var start = new ProcessStartInfo(Tool!)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            WorkingDirectory = folder,
        };
        foreach (string argument in new[] { "-i", input, "-o", output, "-n", Model, "-s", ModelScale.ToString(), "-f", "png", "-j", "2:2:2", "-m", Path.Combine(folder, "models") })
        {
            start.ArgumentList.Add(argument);
        }

        var said = new ConcurrentQueue<string>();
        using (Process process = Process.Start(start)!)
        {
            try
            {
                process.PriorityClass = ProcessPriorityClass.BelowNormal;
            }
            catch (Exception)
            {
            }

            process.OutputDataReceived += (_, line) => { };
            process.ErrorDataReceived += (_, line) =>
            {
                if (!string.IsNullOrWhiteSpace(line.Data) && !line.Data.EndsWith('%'))
                {
                    said.Enqueue(line.Data);
                    while (said.Count > 8)
                    {
                        said.TryDequeue(out string? dropped);
                    }
                }
            };
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            process.WaitForExit();
        }

        int factor = Factor;
        int made = 0;
        var missing = new List<string>();
        foreach (KeyValuePair<string, Image> job in batch)
        {
            string result = Path.Combine(output, job.Key + ".png");
            Image? high = File.Exists(result) ? Load(result) : null;
            if (high == null)
            {
                missing.Add(job.Key);
                continue;
            }

            Vector2I size = job.Value.GetSize() * factor;
            if (high.GetSize() != size)
            {
                high.Resize(size.X, size.Y, Image.Interpolation.Lanczos);
            }

            string path = CachePath(job.Key);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            string temporary = path + ".tmp";
            File.WriteAllBytes(temporary, high.SavePngToBuffer());
            File.Move(temporary, path, true);
            Deliver(job.Key, high);
            made++;
        }

        try
        {
            Directory.Delete(work, true);
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }

        if (made == 0)
        {
            GD.PushWarning($"Upscaler: Real-ESRGAN made nothing. {string.Join(" | ", said)}");
        }

        Fail(missing, made == 0);
    }

    private static Image? Load(string path)
    {
        var image = new Image();
        if (image.LoadPngFromBuffer(File.ReadAllBytes(path)) != Error.Ok)
        {
            return null;
        }

        if (image.GetFormat() != Image.Format.Rgba8)
        {
            image.Convert(Image.Format.Rgba8);
        }

        return image;
    }

    private static void Fail(IEnumerable<string> keys, bool whole)
    {
        lock (Gate)
        {
            foreach (string key in keys)
            {
                Failed.Add(key);
                Waiting.Remove(key);
            }

            if (whole && ++_failures >= 3)
            {
                _broken = true;
                GD.PushWarning("Upscaler: Real-ESRGAN failed three times, generation is off until restart.");
            }
            else if (!whole)
            {
                _failures = 0;
            }
        }
    }

    private static void Deliver(string key, Image high) => Delivered.Enqueue((key, high));

    private static void Listen()
    {
        if (_listening || Engine.GetMainLoop() is not SceneTree tree)
        {
            return;
        }

        _listening = true;
        tree.ProcessFrame += Drain;
    }

    private static void Drain()
    {
        while (Delivered.TryDequeue(out (string Key, Image High) done))
        {
            Swap(done.Key, done.High);
        }
    }

    private static void Swap(string key, Image high)
    {
        List<ImageTexture>? textures;
        lock (Gate)
        {
            Waiting.Remove(key, out textures);
        }

        ImageTexture? kept = null;
        foreach (ImageTexture texture in textures ?? new List<ImageTexture>())
        {
            if (!GodotObject.IsInstanceValid(texture))
            {
                continue;
            }

            Vector2I size = (Vector2I)texture.GetSize();
            texture.SetImage(high);
            texture.SetSizeOverride(size);
            kept ??= texture;
        }

        if (kept != null)
        {
            Remember(key, kept);
        }
        else if (Ready.Count < ReadyLimit)
        {
            Ready[key] = high;
        }
    }

    private static string? FindTool()
    {
        string name = OS.GetName() switch
        {
            "Windows" => "realesrgan-ncnn-vulkan.exe",
            "Linux" => "realesrgan-ncnn-vulkan",
            _ => "",
        };
        if (name.Length == 0)
        {
            return null;
        }

        var folders = new List<string>();
        string? beside = Path.GetDirectoryName(OS.GetExecutablePath());
        if (!string.IsNullOrEmpty(beside))
        {
            folders.Add(Path.Combine(beside, "tools", "realesrgan"));
            folders.Add(Path.Combine(beside, "realesrgan"));
        }

        string project = ProjectSettings.GlobalizePath("res://tools/realesrgan");
        if (Path.IsPathRooted(project))
        {
            folders.Add(project);
        }

        folders.Add(ProjectSettings.GlobalizePath("user://realesrgan"));
        foreach (string folder in folders)
        {
            string path = Path.Combine(folder, name);
            if (File.Exists(path) && File.Exists(Path.Combine(folder, "models", Model + ".param")))
            {
                return path;
            }
        }

        return null;
    }
}
