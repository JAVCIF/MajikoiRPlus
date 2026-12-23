using System;
using System.Linq;
using System.Text.Json;
using Godot;

namespace MajikoiRPlus.Ryouken;

public partial class RyoukenPlayer
{
    private const int ContinueSlot = 999;
    private static readonly Color SaveInk = new("#1058fb");

    private string SlotPath(int n) => $"{SaveDirectory}/save/{n:000}.json";
    private string ShotPath(int n) => $"{SaveDirectory}/save/{n:000}.png";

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
        state.Key = _route.Key(state.Position);
        if (_shakadou && n == ContinueSlot && _mode == Mode.Game) state.Scene = CaptureScene();
        var slot = new SaveSlot
        {
            State = state, Date = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"),
            Text = (state.Chapter.Length > 0 && !(_shakadou && _english) ? state.Chapter + "  " : "") + (state.History.LastOrDefault()?.Text.Replace("\n", "") ?? ""),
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
        Action<Control, int, float, float> card = null!;
        Action<bool>? upright = null;
        void Fill(bool changed = true)
        {
            Clear(page);
            int p = _sys.SavePage;
            for (int i = 0; i < tabs.Length; i++) Select(tabs[i], i == p);
            int basis = p < 10 ? p * 10 : p * 10;
            int newest = NewestSlot(p < 10 ? 0 : basis, p < 10 ? 99 : basis + 9);
            card = (parent, i, x, y) => SaveCard(parent, basis + i, x, y, save, newest, () => Fill(false));
            for (int i = 0; i < 10; i++)
                card(page, i, _shakadou ? 32 + 453 * (i / 5) : 35 + 448 * (i / 5), _shakadou ? 82 + 78 * (i % 5) : 77 + 80 * (i % 5));
            upright?.Invoke(changed);
            FocusFirst(page);
        }
        for (int i = 0; i < 12; i++)
        {
            int index = i;
            tabs[i] = Button(root, $"sys/save/page{i}", _shakadou ? 455 + 36 * i : 420 + 40 * i, _shakadou ? 36 : 14, () => { _sys.SavePage = index; Fill(); }, 4);
        }
        Button(root, "sys/save/prev", _shakadou ? 419 : 380, _shakadou ? 36 : 16, () => { _sys.SavePage = (_sys.SavePage + 11) % 12; Fill(); });
        Button(root, "sys/save/next", _shakadou ? 887 : 900, _shakadou ? 36 : 16, () => { _sys.SavePage = (_sys.SavePage + 1) % 12; Fill(); });
        int foot = _shakadou ? 480 : 510;
        Action[] footer =
        {
            () => { PopCancel(); ShowSaves(!save, back); }, () => { PopCancel(); ShowConfig(back); }, ReturnToTitle, title ? ExitFromTitle : ExitGame, Close,
        };
        var swap = Button(root, $"sys/save/swap{(save ? 1 : 0)}", _shakadou ? 206 : 220, foot, footer[0]);
        if (title || _replay != null) Dim(swap);
        Button(root, "sys/save/config", _shakadou ? 348 : 360, foot, footer[1]);
        var toTitle = Button(root, "sys/save/title", _shakadou ? 490 : 500, foot, footer[2]);
        if (title) Dim(toTitle);
        Button(root, "sys/save/exit", _shakadou ? 632 : 640, foot, footer[3]);
        Button(root, "sys/save/back", _shakadou ? 774 : 780, foot, footer[4], 3, "3");
        PlayTime(root, 62, _shakadou ? 500 : 510);
        PushCancel(Close);
        void Turn(int step)
        {
            _sys.SavePage = (_sys.SavePage + step + 12) % 12;
            Fill();
        }
        _scroll = Turn;
        if (_shakadou && _touch != null)
            upright = UprightSaves(root, save, Turn, i => { _sys.SavePage = i; Fill(); }, (parent, i, x, y) => card(parent, i, x, y), footer,
                new[] { title || _replay != null, false, title, false, false });
        Fill();
    }

    private void SaveCard(Control parent, int n, float x, float y, bool save, int newest, Action refill)
    {
        float textX = _shakadou ? 125 : 118;
        var ink = _shakadou ? new Color("091a78") : SaveInk;
        var slot = ReadSlot(n);
        bool locked = _sys.Protected.Contains(n);
        bool usable = save ? n < 100 && !locked : slot != null;
        var data = Button(parent, "sys/save/data", x, y, () =>
        {
            if (save)
                Confirm(0, 0, () =>
                {
                    WriteSlot(n, _shot);
                    SaveSystem();
                    refill();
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
            parent.AddChild(new TextureRect { Texture = thumb, Position = new Vector2(x + (_shakadou ? 16 : 15), y + (_shakadou ? 12 : 10)), Size = new Vector2(96, 54), MouseFilter = MouseFilterEnum.Ignore });
        string number = $"No.{(n < 100 ? n : n % 10):00}";
        Text(parent, number + " " + (slot?.Date ?? "----/--/-- --:--:--"), x + textX, y + 3, 16, ink, Colors.White, outlineSize: 4);
        if (slot != null)
        {
            var comment = Text(parent, slot.Text, x + textX, y + 25, Px(16, 12), ink, Colors.White, outlineSize: 4);
            comment.AutowrapMode = _english ? TextServer.AutowrapMode.WordSmart : TextServer.AutowrapMode.Arbitrary;
            comment.ClipText = true;
            comment.Size = new Vector2(300, 46);
        }
        if (n == newest) Sprite(parent, "sys/save/new", x + (_shakadou ? 8 : 5), y + (_shakadou ? 8 : 4));
        if (n >= 100) return;
        var protect = Button(parent, $"sys/save/protect{(locked ? 1 : 0)}", x + (_shakadou ? 403 : 390), y + (_shakadou ? 6 : 4), () =>
        {
            if (!_sys.Protected.Remove(n)) _sys.Protected.Add(n);
            refill();
        });
        protect.TooltipText = _shakadou && _english ? locked ? "Unprotect" : "Protect" : locked ? "保護解除" : "保護";
        var delete = Button(parent, "sys/save/delete", x + (_shakadou ? 421 : 414), y + (_shakadou ? 6 : 4), () => Confirm(5, 5, () =>
        {
            DirAccess.RemoveAbsolute(UserPath(SlotPath(n)));
            if (FileAccess.FileExists(ShotPath(n))) DirAccess.RemoveAbsolute(UserPath(ShotPath(n)));
            _thumbs.Remove(n);
            refill();
        }));
        delete.TooltipText = _shakadou && _english ? "Delete" : "削除";
        if (slot == null || locked) Dim(delete);
    }

    private void PlayTime(Control root, float x, float y)
    {
        int minutes = Math.Min(5999, (int)(_sys.PlaySeconds / 60));
        int[] digits = { minutes / 600 % 10, minutes / 60 % 10, -1, minutes % 60 / 10, minutes % 10 };
        for (int i = 0; i < digits.Length; i++)
            Sprite(root, digits[i] < 0 ? "sys/save/playX" : $"sys/save/play{digits[i]}", x + 18 * i, y);
    }
}
