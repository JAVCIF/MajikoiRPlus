using System;
using System.Linq;
using System.Text.Json;
using Godot;

namespace MajiRemake.Ryouken;

public partial class RyoukenPlayer
{
    /// <summary>saveSave 999: where the title's Continue resumes.</summary>
    private const int ContinueSlot = 999;
    private static readonly Color SaveInk = new("#1058fb");

    private static string SlotPath(int n) => $"{SaveDirectory}/save/{n:000}.json";
    private static string ShotPath(int n) => $"{SaveDirectory}/save/{n:000}.png";

    private SaveSlot? ReadSlot(int n)
    {
        string path = SlotPath(n);
        if (!FileAccess.FileExists(path)) return null;
        try { return JsonSerializer.Deserialize(FileAccess.GetFileAsString(path), RouteJson.Default.SaveSlot); }
        catch (JsonException) { return null; }
    }

    private bool WriteSlot(int n, Image? shot)
    {
        var state = _route.State;
        var slot = new SaveSlot
        {
            State = state, Date = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"),
            Text = (state.Chapter.Length > 0 ? state.Chapter + "  " : "") + (state.History.LastOrDefault()?.Text.Replace("\n", "") ?? ""),
        };
        bool ok = WriteText(SlotPath(n), JsonSerializer.Serialize(slot, RouteJson.Default.SaveSlot));
        if (ok && shot != null) shot.SavePng(UserPath(ShotPath(n)));
        else if (ok && FileAccess.FileExists(ShotPath(n))) DirAccess.RemoveAbsolute(UserPath(ShotPath(n)));
        _thumbs.Remove(n);
        return ok;
    }

    private readonly System.Collections.Generic.Dictionary<int, Texture2D?> _thumbs = new();

    private Texture2D? Thumb(int n)
    {
        if (_thumbs.TryGetValue(n, out var cached)) return cached;
        Texture2D? texture = null;
        if (FileAccess.FileExists(ShotPath(n)))
        {
            var image = Image.LoadFromFile(UserPath(ShotPath(n)));
            if (image != null && !image.IsEmpty())
            {
                image.Resize(96, 54, Image.Interpolation.Bilinear);
                texture = ImageTexture.CreateFromImage(image);
            }
        }
        return _thumbs[n] = texture;
    }

    private int NewestSlot(int from, int to)
    {
        int best = -1;
        ulong time = 0;
        for (int n = from; n <= to; n++)
        {
            string path = SlotPath(n);
            if (!FileAccess.FileExists(path)) continue;
            ulong t = FileAccess.GetModifiedTime(path);
            if (t >= time) { time = t; best = n; }
        }
        return best;
    }

    /// <summary>embed/save.nut: 12 pages of ten (1-10, Q quick saves 100-109, A auto saves 110-119).</summary>
    private void ShowSaves(bool save, Action back)
    {
        bool title = _mode != Mode.Game;
        var root = Screen(_screen);
        Sprite(root, $"sys/save/base{(save ? 1 : 0)}", 0, 0);
        var page = new Control { Size = _stage.Size, MouseFilter = MouseFilterEnum.Ignore };
        root.AddChild(page);
        var tabs = new TextureButton[12];
        void Close()
        {
            PopCancel();
            back();
        }
        void Fill()
        {
            Clear(page);
            int p = _sys.SavePage;
            for (int i = 0; i < tabs.Length; i++) Select(tabs[i], i == p);
            int basis = p < 10 ? p * 10 : p * 10;
            int newest = NewestSlot(p < 10 ? 0 : basis, p < 10 ? 99 : basis + 9);
            for (int i = 0; i < 10; i++)
            {
                int n = basis + i;
                float x = 35 + 448 * (i / 5), y = 77 + 80 * (i % 5);
                var slot = ReadSlot(n);
                bool locked = _sys.Protected.Contains(n);
                bool usable = save ? p < 10 && !locked : slot != null;
                var data = Button(page, "sys/save/data", x, y, () =>
                {
                    if (save)
                        Confirm(0, 0, () =>
                        {
                            WriteSlot(n, _shot);
                            SaveSystem();
                            Fill();
                        });
                    else if (slot != null)
                        Confirm(1, 1, () =>
                        {
                            PopCancel();
                            LoadState(slot.State);
                        });
                });
                if (!usable) Dim(data, true);
                data.SelfModulate = Colors.White;
                if (slot != null && Thumb(n) is { } thumb)
                    page.AddChild(new TextureRect { Texture = thumb, Position = new Vector2(x + 15, y + 10), Size = new Vector2(96, 54), MouseFilter = MouseFilterEnum.Ignore });
                string number = $"No.{(p < 10 ? n : n % 10):00}";
                Text(page, number + " " + (slot?.Date ?? "----/--/-- --:--:--"), x + 118, y + 3, 16, SaveInk, Colors.White, outlineSize: 4);
                if (slot != null)
                {
                    var comment = Text(page, slot.Text, x + 118, y + 25, 16, SaveInk, Colors.White, outlineSize: 4);
                    comment.Size = new Vector2(300, 46);
                    comment.AutowrapMode = TextServer.AutowrapMode.Arbitrary;
                    comment.ClipText = true;
                }
                if (n == newest) Sprite(page, "sys/save/new", x + 5, y + 4);
                if (p >= 10) continue;
                var protect = Button(page, $"sys/save/protect{(locked ? 1 : 0)}", x + 390, y + 4, () =>
                {
                    if (!_sys.Protected.Remove(n)) _sys.Protected.Add(n);
                    Fill();
                });
                protect.TooltipText = locked ? "保護解除" : "保護";
                var delete = Button(page, "sys/save/delete", x + 414, y + 4, () => Confirm(5, 5, () =>
                {
                    DirAccess.RemoveAbsolute(UserPath(SlotPath(n)));
                    if (FileAccess.FileExists(ShotPath(n))) DirAccess.RemoveAbsolute(UserPath(ShotPath(n)));
                    _thumbs.Remove(n);
                    Fill();
                }));
                delete.TooltipText = "削除";
                if (slot == null || locked) Dim(delete);
            }
            FocusFirst(page);
        }
        for (int i = 0; i < 12; i++)
        {
            int index = i;
            tabs[i] = Button(root, $"sys/save/page{i}", 420 + 40 * i, 14, () => { _sys.SavePage = index; Fill(); }, 4);
        }
        Button(root, "sys/save/prev", 380, 16, () => { _sys.SavePage = (_sys.SavePage + 11) % 12; Fill(); });
        Button(root, "sys/save/next", 900, 16, () => { _sys.SavePage = (_sys.SavePage + 1) % 12; Fill(); });
        var swap = Button(root, $"sys/save/swap{(save ? 1 : 0)}", 220, 510, () => { PopCancel(); ShowSaves(!save, back); });
        if (title || _replay != null) Dim(swap);
        Button(root, "sys/save/config", 360, 510, () => { PopCancel(); ShowConfig(back); });
        var toTitle = Button(root, "sys/save/title", 500, 510, ReturnToTitle);
        if (title) Dim(toTitle);
        Button(root, "sys/save/exit", 640, 510, title ? ExitFromTitle : ExitGame);
        Button(root, "sys/save/back", 780, 510, Close, 3, "3");
        PlayTime(root, 62, 510);
        PushCancel(Close);
        _scroll = step => { _sys.SavePage = (_sys.SavePage + step + 12) % 12; Fill(); };
        Fill();
    }

    /// <summary>saveTime3: HH:MM of total play time in sys/save/play0-9 and playX digits.</summary>
    private void PlayTime(Control root, float x, float y)
    {
        int minutes = Math.Min(5999, (int)(_sys.PlaySeconds / 60));
        int[] digits = { minutes / 600 % 10, minutes / 60 % 10, -1, minutes % 60 / 10, minutes % 10 };
        for (int i = 0; i < digits.Length; i++)
            Sprite(root, digits[i] < 0 ? "sys/save/playX" : $"sys/save/play{digits[i]}", x + 18 * i, y);
    }
}
