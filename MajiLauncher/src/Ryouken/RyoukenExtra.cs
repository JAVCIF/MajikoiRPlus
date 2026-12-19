using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Nexas.Formats;

namespace MajiRemake.Ryouken;

public partial class RyoukenPlayer
{
    // ---- backlog (*backlog) ------------------------------------------------------------------------------------

    private void ShowBacklog()
    {
        if (_route.State.History.Count == 0) return;
        StopModes();
        _ui.Visible = false;
        var root = Screen(_screen);
        root.AddChild(new ColorRect { Size = _stage.Size, Color = new Color(0, 0, 0, 0.35f), MouseFilter = MouseFilterEnum.Ignore });
        Sprite(root, "sys/backlog/base", 480, 270, true);
        var rows = new Control { Size = _stage.Size, MouseFilter = MouseFilterEnum.Ignore };
        root.AddChild(rows);
        var history = _route.State.History;
        int newest = history.Count - 1;
        const int lines = 4, barX = 897, barY = 48;
        var bar = Sprite(root, "sys/backlog/bar", barX, barY);
        var knob = Sprite(root, "sys/backlog/btn", barX, barY, false, 3);
        float travel = bar.Size.Y - knob.Size.Y;
        void Close()
        {
            PopCancel();
            _scroll = null;
            ReturnToGame();
        }
        void Fill()
        {
            Clear(rows);
            int count = history.Count;
            newest = Math.Clamp(newest, Math.Min(lines - 1, count - 1), count - 1);
            for (int k = 0; k < lines && newest - k >= 0; k++)
            {
                var line = history[newest - k];
                float y = 122 * (lines - 1 - k);
                if (line.Voices.Length > 0)
                {
                    var light = Button(rows, "sys/backlog/light", 36, 32 + y, () => Speak(line), 3, "");
                    light.Modulate = new Color(1, 1, 1, 0.6f);
                    light.FocusMode = FocusModeEnum.None;
                    Button(rows, "sys/backlog/voice", 96, 46 + y, () => Speak(line), 3, "");
                }
                if (line.Speaker.Length > 0) Text(rows, line.Speaker, 160, 30 + y, 24, Colors.White, Colors.Black);
                var text = Text(rows, line.Text, 160, 56 + y, 24, Colors.White, Colors.Black);
                text.Size = new Vector2(720, 90);
                text.AutowrapMode = TextServer.AutowrapMode.Arbitrary;
            }
            int span = Math.Max(1, count - lines);
            knob.Position = new Vector2(barX, barY + travel * Math.Clamp((float)(newest - (lines - 1)) / span, 0, 1));
            FocusFirst(rows);
        }
        void Move(int step)
        {
            if (step > 0 && newest >= history.Count - 1)
            {
                Close();
                return;
            }
            newest += step;
            Fill();
        }
        Button(root, "sys/backlog/prev", barX + 1, barY - 22, () => Move(-1));
        Button(root, "sys/backlog/next", barX + 1, barY + bar.Size.Y, () => Move(1));
        Button(root, "sys/backlog/back", 894, 487, Close, 3, "3");
        bar.MouseFilter = MouseFilterEnum.Stop;
        bar.GuiInput += e =>
        {
            if (e is not InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true } && e is not InputEventMouseMotion { ButtonMask: MouseButtonMask.Left }) return;
            float at = e is InputEventMouseButton b ? b.Position.Y : ((InputEventMouseMotion)e).Position.Y;
            float t = Math.Clamp((at - knob.Size.Y / 2) / Math.Max(1, travel), 0, 1);
            newest = lines - 1 + (int)Math.Round(t * Math.Max(0, history.Count - lines));
            Fill();
        };
        PushCancel(Close);
        _scroll = Move;
        Fill();
    }

    // ---- extra modes (*cgmode, *rpmode, *sdmode, *exmode, *ezmode) ---------------------------------------------

    private sealed record Track(string Name, string Title);
    private List<string[]>? _cgList;
    private List<(string Label, string Art)>? _rpList;
    private List<Track>? _sdList;
    private List<(string Label, string Title)>? _exList, _ezList;
    private int _extraRow;

    private List<string> CsvLines(string path)
    {
        if (_data.Read(path) is not byte[] bytes) return new();
        return ShiftJis.Instance.GetString(bytes).Split('\n')
            .Select(l => l.TrimEnd('\r'))
            .Where(l => l.Length >= 3 && l[0] != ';').ToList();
    }

    private void LoadLists()
    {
        if (_cgList != null) return;
        _cgList = CsvLines("sys/mode/cglist.csv").Select(l => l.Split(',', StringSplitOptions.RemoveEmptyEntries)).ToList();
        _rpList = CsvLines("sys/mode/rplist.csv").Select(l => l.Split('\t')).Select(f => (f[0], f.ElementAtOrDefault(1) ?? "")).ToList();
        _sdList = CsvLines("sys/mode/sdlist.csv").Select(l => l.Split('\t')).Select(f => new Track(f[0], f.ElementAtOrDefault(1) ?? f[0])).ToList();
        _exList = CsvLines("sys/mode/exlist.csv").Select(l => l.Split('\t')).Select(f => (f[0], f.ElementAtOrDefault(1) ?? "")).ToList();
        _ezList = CsvLines("sys/mode/ezlist.csv").Select(l => l.Split('\t')).Select(f => (f[0], f.ElementAtOrDefault(1) ?? "")).ToList();
    }

    private void ShowExtra(int tab, bool keepRow = false)
    {
        LoadLists();
        _mode = Mode.Title;
        _cancel.Clear();
        _ui.Visible = false;
        Clear(_art);
        Clear(_top);
        if (_playerTrack < 0 && _musicPath == "bgm/BGM_99.ogg") Music("");
        if (!keepRow) _extraRow = 0;
        var root = Screen(_screen);
        Sprite(root, new[] { "sys/mode/cgmode", "sys/mode/rpmode", "sys/mode/sdmode", "sys/mode/exmode", "sys/mode/ezmode" }[tab], 0, 0);
        var grid = new Control { Size = _stage.Size, MouseFilter = MouseFilterEnum.Ignore };
        root.AddChild(grid);
        BuildPlayer(root);
        for (int i = 0; i < 5; i++)
        {
            int index = i;
            var page = Button(root, $"sys/mode/page{i}", 320 + 128 * i, 16, () => ShowExtra(index), 4);
            Select(page, i == tab);
        }
        void Back()
        {
            PopCancel();
            ClosePlayer();
            ShowTitle(true);
        }
        Button(root, "sys/mode/back", 780, 510, Back, 3, "3");
        PushCancel(Back);

        int columns = tab switch { 0 => 5, 1 => 3, _ => 2 }, visible = tab switch { 0 or 1 => 3, _ => 7 };
        int count = tab switch { 0 => _cgList!.Count, 1 => _rpList!.Count, 2 => _sdList!.Count, 3 => _exList!.Count, _ => _ezList!.Count };
        int rows = (count + columns - 1) / columns, maxRow = Math.Max(0, rows - visible);
        _extraRow = Math.Clamp(_extraRow, 0, maxRow);
        TextureRect? knob = null;
        float travel = 0;

        void Fill()
        {
            Clear(grid);
            for (int slot = 0; slot < columns * visible; slot++)
            {
                int index = _extraRow * columns + slot;
                if (index >= count) break;
                int c = slot % columns, r = slot / columns;
                switch (tab)
                {
                    case 0: CgCell(grid, index, 56 + 168 * c, 96 + 110 * r); break;
                    case 1: ReplayCell(grid, index, 110 + 280 * c, 80 + 116 * r); break;
                    default: ListCell(grid, tab, index, 52 + 424 * c, 96 + 46 * r); break;
                }
            }
            if (knob != null) knob.Position = new Vector2(knob.Position.X, 123 + travel * _extraRow / Math.Max(1, maxRow));
            FocusFirst(grid);
        }
        void Scroll(int step)
        {
            _extraRow = Math.Clamp(_extraRow + step, 0, maxRow);
            Fill();
        }
        if (maxRow > 0)
        {
            var bar = Sprite(root, "sys/mode/bar", 910, 123);
            knob = Sprite(root, "sys/mode/btn", 910 + (bar.Size.X - 23) / 2, 123, false, 3);
            travel = bar.Size.Y - knob.Size.Y;
            Button(root, "sys/mode/prev", 910 + (bar.Size.X - 22) / 2, 123 - 27, () => Scroll(-1));
            Button(root, "sys/mode/next", 910 + (bar.Size.X - 22) / 2, 123 + bar.Size.Y - 22 + 27, () => Scroll(1));
        }
        _scroll = Scroll;

        // *percent: completion in full-width digits
        int done = tab switch
        {
            0 => _cgList!.Sum(g => g.Count(_sys.Seen.Contains)),
            1 => Enumerable.Range(0, count).Count(i => _sys.Seen.Contains($"rp:{i}")),
            2 => _sdList!.Count(t => _sys.Seen.Contains(t.Name)),
            3 => Enumerable.Range(0, count).Count(i => _sys.Seen.Contains($"ex:{i}")),
            _ => Enumerable.Range(0, count).Count(i => _sys.Seen.Contains($"ez:{i}")),
        };
        int total = tab == 0 ? _cgList!.Sum(g => g.Length) : count;
        string percent = (100 * done / Math.Max(1, total)).ToString();
        percent = string.Concat(percent.Select(ch => (char)(ch - '0' + '０'))) + "％";
        Text(root, percent, 874, 462, 28, new Color("#0167fa"), Colors.White, HorizontalAlignment.Center, 120, _gothic, 6);
        Fill();
    }

    private void CgCell(Control grid, int index, float x, float y)
    {
        var group = _cgList![index];
        int seen = group.Count(_sys.Seen.Contains);
        Sprite(grid, "sys/mode/cgframe", x, y);
        if (seen == 0)
        {
            Sprite(grid, "sys/mode/cgno", x + 4, y + 4);
            return;
        }
        Button(grid, "sys/mode/cg/" + group[0], x + 4, y + 4, () => ViewCg(index), 1);
        string label = $"{seen}/{group.Length}";
        Text(grid, label, x + 152 - 8 * label.Length - 4, y + 89 - 20, 16, Colors.White, Colors.Black, font: _gothic);
    }

    /// <summary>*cgmode_view: click through the seen variants; a picture larger than the screen follows the cursor.</summary>
    private void ViewCg(int index)
    {
        var seen = _cgList![index].Where(_sys.Seen.Contains).ToList();
        if (seen.Count == 0) return;
        var root = Screen(_top);
        root.AddChild(new ColorRect { Size = _stage.Size, Color = Colors.Black });
        var picture = new TextureRect { MouseFilter = MouseFilterEnum.Ignore };
        root.AddChild(picture);
        int at = 0;
        void Show()
        {
            picture.Texture = Tex($"ev/{seen[at]}");
            Vector2 size = picture.Texture?.GetSize() ?? _stage.Size;
            picture.Size = size;
            picture.Position = (_stage.Size - size) / 2;
        }
        void Close()
        {
            PopCancel();
            _screenAccept = null;
            Clear(_top);
        }
        void Next(int step)
        {
            at += step;
            if (at >= seen.Count || at < 0) Close();
            else Show();
        }
        root.GuiInput += e =>
        {
            if (e is InputEventMouseMotion motion && picture.Texture != null)
            {
                Vector2 extra = picture.Size - _stage.Size;
                Vector2 t = motion.Position / _stage.Size;
                picture.Position = new Vector2(extra.X > 0 ? -extra.X * t.X : picture.Position.X, extra.Y > 0 ? -extra.Y * t.Y : picture.Position.Y);
            }
            else if (e is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true })
            {
                Next(1);
                root.AcceptEvent();
            }
        };
        _screenAccept = () => Next(1);
        PushCancel(Close);
        Show();
    }

    private void ReplayCell(Control grid, int index, float x, float y)
    {
        var (label, art) = _rpList![index];
        Sprite(grid, "sys/mode/rpframe", x, y);
        if (!_sys.Seen.Contains($"rp:{index}") || !_route.HasLabel(label))
        {
            Sprite(grid, "sys/mode/rpno", x + 4, y + 4);
            return;
        }
        Button(grid, "sys/mode/rp/" + art, x + 4, y + 4, () => StartReplay('R', index, label, 1), 1);
    }

    private void ListCell(Control grid, int tab, int index, float x, float y)
    {
        string name;
        Action? click;
        if (tab == 2)
        {
            var track = _sdList![index];
            bool open = _sys.Seen.Contains(track.Name);
            name = open ? track.Title : "";
            click = open ? () => PlayTrack(index) : null;
        }
        else
        {
            var list = tab == 3 ? _exList! : _ezList!;
            var (label, title) = list[index];
            bool open = _sys.Seen.Contains($"{(tab == 3 ? "ex" : "ez")}:{index}") && _route.HasLabel(label);
            name = open ? title : "";
            click = open ? () => StartReplay(tab == 3 ? 'X' : 'Z', index, label, tab) : null;
        }
        var button = Button(grid, "sys/mode/sdbar", x, y, click, 4);
        if (click == null) Dim(button);
        button.SelfModulate = Colors.White;
        if (name.Length > 0)
        {
            var label = Text(button, name, 0, 0, 24, SaveInk, Colors.White, HorizontalAlignment.Center, button.Size.X, _gothic, 4);
            label.Position = new Vector2(4, (button.Size.Y - label.Size.Y) / 2 + 2);
        }
    }

    private void StartReplay(char kind, int index, string label, int tab)
    {
        ClosePlayer();
        _route.Replay = (kind, index);
        _route.Start(label);
        _history.Clear();
        int row = _extraRow;
        _replay = new ReplayInfo(kind, index, () =>
        {
            _extraRow = row;
            _musicPath = "";
            _music.Stop();
            ShowExtra(tab, true);
        });
        EnterGame(true);
    }

    // ---- music player (*sdload / *sdmode) -----------------------------------------------------------------------

    private Control? _playerRoot;
    private int _playerTrack = -1, _playerMode, _playerVolume = 100;
    private bool _playerPaused;
    private Label? _playerTime, _playerLength, _playerTitle;
    private TextureButton? _seekKnob;
    private float _seekX, _seekRange;
    private bool _seeking;

    private void BuildPlayer(Control root)
    {
        _playerRoot = root;
        const float px = 0, py = 452;
        Sprite(root, "sys/mode/player/base", px, py);
        string[] art = { "prev", "rewind", "stop", "pause", "play", "forward", "next" };
        Action[] actions =
        {
            () => StepTrack(-1), () => SeekBy(-10), StopTrack, PauseTrack, ResumeTrack, () => SeekBy(10), () => StepTrack(1),
        };
        for (int i = 0; i < art.Length; i++)
            Button(root, $"sys/mode/player/{art[i]}", px + 370 + 36 * i, py + 13, actions[i]);
        TextureButton mode = null!;
        string[] modes = { "normal", "repeat", "random" };
        mode = Button(root, $"sys/mode/player/{modes[_playerMode]}", px + 370 + 36 * 7, py + 13, () =>
        {
            _playerMode = (_playerMode + 1) % 3;
            SetButtonArt(mode, $"sys/mode/player/{modes[_playerMode]}");
        });
        mode.TooltipText = new[] { "ノーマル再生", "リピート再生", "ランダム再生" }[_playerMode];
        _seekKnob = Slider(root, "sys/mode/player/", "seek", "bar1", px + 37, py + 50, SeekPercent, SeekTo, 1000);
        _seekX = px + 37;
        _seekRange = (Tex("sys/mode/player/bar1")?.GetSize().X ?? 245) - _seekKnob.Size.X;
        _seekKnob.ButtonDown += () => _seeking = true;
        _seekKnob.ButtonUp += () => _seeking = false;
        Slider(root, "sys/mode/player/", "seek", "bar2", px + 401, py + 50, () => _playerVolume, v => { _playerVolume = v; ApplyVolumes(); });
        // *pos_setting PlayText1: "now", "/" and "length" are three strings 12px apart in steps.
        _playerTime = Text(root, "00:00", px + 288, py + 57, 12, SaveInk, Colors.White, font: _gothic, outlineSize: 3);
        Text(root, "/", px + 288 + 30, py + 57, 12, SaveInk, Colors.White, font: _gothic, outlineSize: 3);
        _playerLength = Text(root, "00:00", px + 288 + 36, py + 57, 12, SaveInk, Colors.White, font: _gothic, outlineSize: 3);
        _playerTitle = Text(root, "", px + 234, py + 18, 24, SaveInk, Colors.White, HorizontalAlignment.Center, 400, _gothic, 4);
        UpdatePlayerTitle();
    }

    private void ClosePlayer()
    {
        if (_playerTrack >= 0) _music.Stop();
        _playerTrack = -1;
        _playerRoot = null;
        _seekKnob = null;
        _playerTime = _playerLength = _playerTitle = null;
    }

    private void UpdatePlayerTitle()
    {
        if (_playerTitle != null) _playerTitle.Text = _playerTrack >= 0 ? _sdList![_playerTrack].Title : "　";
    }

    private void PlayTrack(int index)
    {
        _playerTrack = index;
        _playerPaused = false;
        _musicPath = $"bgm/{_sdList![index].Name}.ogg";
        Play(_music, _musicPath, false);
        ApplyVolumes();
        UpdatePlayerTitle();
    }

    private void StepTrack(int step)
    {
        var open = Enumerable.Range(0, _sdList!.Count).Where(i => _sys.Seen.Contains(_sdList[i].Name)).ToList();
        if (open.Count == 0) return;
        int at = open.IndexOf(_playerTrack);
        int next = _playerMode == 2 ? open[Random.Shared.Next(open.Count)] : open[((at < 0 ? (step > 0 ? -1 : 0) : at) + step + open.Count) % open.Count];
        PlayTrack(next);
    }

    private void StopTrack()
    {
        _music.Stop();
        _playerPaused = false;
    }

    private void PauseTrack()
    {
        if (!_music.Playing) return;
        _music.StreamPaused = true;
        _playerPaused = true;
    }

    private void ResumeTrack()
    {
        if (_playerPaused)
        {
            _music.StreamPaused = false;
            _playerPaused = false;
        }
        else if (!_music.Playing && _playerTrack >= 0) PlayTrack(_playerTrack);
        else if (_playerTrack < 0) StepTrack(1);
    }

    private double TrackLength => _music.Stream?.GetLength() ?? 0;

    private void SeekBy(double seconds)
    {
        if (!_music.Playing) return;
        _music.Seek((float)Math.Clamp(_music.GetPlaybackPosition() + seconds, 0, Math.Max(0, TrackLength - 0.1)));
    }

    private int SeekPercent() => TrackLength > 0 ? (int)(1000 * _music.GetPlaybackPosition() / TrackLength) : 0;

    private void SeekTo(int value)
    {
        if (TrackLength <= 0 || !_music.Playing) return;
        _music.Seek((float)(TrackLength * value / 1000.0));
    }

    private void PlayerProcess()
    {
        if (_playerTime != null && !IsInstanceValid(_playerTime)) _playerTime = null;
        if (_seekKnob != null && !IsInstanceValid(_seekKnob)) _seekKnob = null;
        if (_playerTime != null)
        {
            bool track = _playerTrack >= 0;
            double now = track && (_music.Playing || _playerPaused) ? _music.GetPlaybackPosition() : 0, length = track ? TrackLength : 0;
            _playerTime.Text = $"{(int)now / 60:00}:{(int)now % 60:00}";
            if (_playerLength != null && IsInstanceValid(_playerLength)) _playerLength.Text = $"{(int)length / 60:00}:{(int)length % 60:00}";
        }
        if (_seekKnob != null && !_seeking)
            _seekKnob.Position = new Vector2(_seekX + _seekRange * (_playerTrack >= 0 && TrackLength > 0 ? (float)(_music.GetPlaybackPosition() / TrackLength) : 0), _seekKnob.Position.Y);
    }
}
