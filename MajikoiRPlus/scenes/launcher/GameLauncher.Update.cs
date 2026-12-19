using System;
using System.IO;
using System.IO.Compression;
using Godot;

namespace MajikoiRPlus.Launch;

public partial class GameLauncher
{
    // Fork: actualizador desactivado hasta tener releases propias (y verificación de integridad).
    // Para activarlo, poner aquí la API de releases del repo propio.
    private const string ReleaseApi = "";
    private const string UpdateZip = "user://update_download.zip";

    private Button? _update;
    private HttpRequest? _updateRequest;
    private string _updateTag = "";
    private string _updateUrl = "";
    private bool _updating;

    private static string CurrentVersion =>
        ProjectSettings.GetSetting("application/config/version", "0.0.0").AsString();

    private static string UpdateAssetName =>
        OS.HasFeature("android") ? "MajikoiRPlus-Android.apk"
        : OS.HasFeature("linuxbsd") ? "MajikoiRPlus-Linux.zip"
        : "MajikoiRPlus-Windows.zip";

    private void AddUpdateButton()
    {
        CleanOldUpdateFiles();
        _update = MakeButton("", new Vector2(150, 42));
        _update.Visible = false;
        _update.Pressed += StartUpdate;
        _stage.AddChild(_update);
        if (!OS.HasFeature("editor") && ReleaseApi.Length > 0)
        {
            CheckForUpdate();
        }
    }

    private void PlaceUpdateButton(float top)
    {
        if (_update != null)
        {
            _update.Position = new Vector2(_credits.Position.X - 12 - _update.Size.X, top);
        }
    }

    private void CheckForUpdate()
    {
        _updateRequest = new HttpRequest { Timeout = 15 };
        AddChild(_updateRequest);
        _updateRequest.RequestCompleted += (result, code, _, body) =>
        {
            _updateRequest.QueueFree();
            _updateRequest = null;
            if (result != (long)HttpRequest.Result.Success || code != 200)
            {
                return;
            }

            Variant parsed = Json.ParseString(body.GetStringFromUtf8());
            if (parsed.VariantType != Variant.Type.Dictionary)
            {
                return;
            }

            var release = parsed.AsGodotDictionary();
            if (!release.TryGetValue("tag_name", out Variant tagValue))
            {
                return;
            }

            string tag = tagValue.AsString();
            if (!IsNewer(tag, CurrentVersion) || !release.TryGetValue("assets", out Variant assetsValue))
            {
                return;
            }

            foreach (Variant asset in assetsValue.AsGodotArray())
            {
                var info = asset.AsGodotDictionary();
                if (info.TryGetValue("name", out Variant name) && name.AsString() == UpdateAssetName &&
                    info.TryGetValue("browser_download_url", out Variant url))
                {
                    _updateTag = tag;
                    _updateUrl = url.AsString();
                    ShowUpdateButton(T($"Update {tag}", $"更新 {tag}"));
                    return;
                }
            }
        };
        _updateRequest.Request(ReleaseApi, new[] { "User-Agent: MajikoiRPlus", "Accept: application/vnd.github+json" });
    }

    private void ShowUpdateButton(string text)
    {
        if (_update == null)
        {
            return;
        }

        _update.Text = text;
        _update.Visible = true;
        PlaceTopBar();
    }

    private static bool IsNewer(string tag, string current)
    {
        static int[] Parts(string version)
        {
            string[] pieces = version.TrimStart('v', 'V').Split('.', '-', '+');
            var numbers = new int[3];
            for (int i = 0; i < 3 && i < pieces.Length; i++)
            {
                int.TryParse(pieces[i], out numbers[i]);
            }

            return numbers;
        }

        int[] a = Parts(tag);
        int[] b = Parts(current);
        for (int i = 0; i < 3; i++)
        {
            if (a[i] != b[i])
            {
                return a[i] > b[i];
            }
        }

        return false;
    }

    private void StartUpdate()
    {
        if (_updating || _updateUrl.Length == 0 || _update == null)
        {
            return;
        }

        if (OS.HasFeature("android"))
        {
            if (OS.ShellOpen(_updateUrl) != Error.Ok)
            {
                UpdateFailed();
            }

            return;
        }

        _updating = true;
        _update.Disabled = true;
        _update.Text = T("Downloading…", "ダウンロード中…");
        var download = new HttpRequest { DownloadFile = UpdateZip, Timeout = 0 };
        AddChild(download);
        download.RequestCompleted += (result, code, _, _) =>
        {
            download.QueueFree();
            if (result != (long)HttpRequest.Result.Success || code != 200)
            {
                UpdateFailed();
                return;
            }

            try
            {
                InstallUpdate(ProjectSettings.GlobalizePath(UpdateZip));
            }
            catch (Exception)
            {
                UpdateFailed();
                return;
            }

            OS.CreateProcess(OS.GetExecutablePath(), Array.Empty<string>());
            GetTree().Quit();
        };

        if (download.Request(_updateUrl, new[] { "User-Agent: MajikoiRPlus" }) != Error.Ok)
        {
            download.QueueFree();
            UpdateFailed();
        }
    }

    private void UpdateFailed()
    {
        _updating = false;
        if (_update != null)
        {
            _update.Disabled = false;
            _update.Text = T("Update failed – retry", "更新失敗・再試行");
        }
    }

    private static void InstallUpdate(string zipPath)
    {
        string folder = Path.GetDirectoryName(OS.GetExecutablePath()) ?? throw new InvalidOperationException();
        using (ZipArchive archive = ZipFile.OpenRead(zipPath))
        {
            string prefix = CommonRoot(archive);
            foreach (ZipArchiveEntry entry in archive.Entries)
            {
                string relative = entry.FullName.Replace('\\', '/');
                if (prefix.Length > 0 && relative.StartsWith(prefix, StringComparison.Ordinal))
                {
                    relative = relative[prefix.Length..];
                }

                if (relative.Length == 0 || relative.EndsWith('/') || relative.Contains(".."))
                {
                    continue;
                }

                string destination = Path.Combine(folder, relative.Replace('/', Path.DirectorySeparatorChar));
                Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
                if (File.Exists(destination))
                {
                    string old = destination + ".old";
                    if (File.Exists(old))
                    {
                        File.Delete(old);
                    }

                    File.Move(destination, old);
                }

                entry.ExtractToFile(destination);
                if (!OperatingSystem.IsWindows() && relative.EndsWith(".x86_64", StringComparison.Ordinal))
                {
                    File.SetUnixFileMode(destination, File.GetUnixFileMode(destination) |
                                                      UnixFileMode.UserExecute | UnixFileMode.GroupExecute | UnixFileMode.OtherExecute);
                }
            }
        }

        File.Delete(zipPath);
    }

    private static string CommonRoot(ZipArchive archive)
    {
        string? root = null;
        foreach (ZipArchiveEntry entry in archive.Entries)
        {
            string name = entry.FullName.Replace('\\', '/');
            int slash = name.IndexOf('/');
            if (slash < 0)
            {
                return "";
            }

            string first = name[..(slash + 1)];
            if (root == null)
            {
                root = first;
            }
            else if (root != first)
            {
                return "";
            }
        }

        return root != null && !root.StartsWith("data_", StringComparison.Ordinal) ? root : "";
    }

    private static void CleanOldUpdateFiles()
    {
        if (OS.HasFeature("editor") || OS.HasFeature("android"))
        {
            return;
        }

        try
        {
            string folder = Path.GetDirectoryName(OS.GetExecutablePath()) ?? "";
            foreach (string old in Directory.EnumerateFiles(folder, "*.old", SearchOption.AllDirectories))
            {
                try
                {
                    File.Delete(old);
                }
                catch (Exception)
                {
                }
            }
        }
        catch (Exception)
        {
        }
    }
}
