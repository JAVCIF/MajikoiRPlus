using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Godot;
using MajiRemake.Game;
using Nexas.Formats;

namespace MajiRemake.Ryouken;

/// <summary>
/// Plays 真剣で私に恋しなさい！Ａ猟犬ルートアフター with the screens of the original: the logo, title and extra menus,
/// the message window and its button bar, backlog, save/load, the four config pages, dialogs and the gallery modes.
/// Layouts come from the game's *pos_setting script and its embed/*.nut menus; art is read from arc0-2.dat.
/// </summary>
public partial class RyoukenPlayer : Control
{
    public const string ScenePath = "res://src/Ryouken/RyoukenPlayer.tscn";
    public const string SaveDirectory = "user://ryouken";
    public static string? Directory { get; set; }

    private const int Width = 960, Height = 540;
    private RyoukenData _data = null!;
    private Route _route = null!;
    private RyoukenSystem _sys = new();
    private readonly Control _stage = new() { Size = new Vector2(Width, Height), ClipContents = true };
    private readonly Control _art = new(), _ui = new(), _screen = new(), _top = new();
    private readonly Dictionary<string, Texture2D> _sysTextures = new();
    private readonly Dictionary<string, Texture2D> _textures = new();
    private Font _font = null!;
    private Font _gothic = null!;
    private readonly AudioStreamPlayer _music = new();
    private readonly AudioStreamPlayer[] _voices = new AudioStreamPlayer[6], _effects = new AudioStreamPlayer[3];
    private readonly AudioStreamPlayer[] _sysSe = new AudioStreamPlayer[3];
    private readonly AudioStreamPlayer _sysVoice = new();
    private string _musicPath = "";
    private readonly string[] _voiceGroups = new string[6];
    private readonly Stack<Action> _cancel = new();
    private Tween? _fade;

    private enum Mode { Boot, Logo, Title, Game, Credits }
    private Mode _mode = Mode.Boot;

    public static Image? Picture(RyoukenData game, string path, int depth = 0)
    {
        if (depth > 4 || game.Read(path) is not byte[] bytes) return null;
        byte[] pixels = Tlg.Decode(bytes, out int w, out int h);
        Image image = Image.CreateFromData(w, h, false, Image.Format.Rgba8, pixels);
        if (!bytes.AsSpan().StartsWith("TLG0"u8)) return image;
        int at = 15 + BitConverter.ToInt32(bytes, 11);
        if (at + 8 > bytes.Length || !bytes.AsSpan(at).StartsWith("tags"u8)) return image;
        at += 8;
        int x = 0, y = 0;
        string parent = "";
        while (at + 6 <= bytes.Length && bytes[at] == '1')
        {
            int tag = bytes[at + 2];
            at += 4;
            int len = 0;
            while (at < bytes.Length && bytes[at] >= '0' && bytes[at] <= '9')
                len = checked(len * 10 + bytes[at++] - '0');
            if (at >= bytes.Length || bytes[at++] != ':' || len > bytes.Length - at) break;
            if (tag == 1) parent = ShiftJis.Decode(bytes, at, len);
            if (tag == 2 && len == 4) x = BitConverter.ToInt32(bytes, at);
            if (tag == 3 && len == 4) y = BitConverter.ToInt32(bytes, at);
            at += len + 1;
        }
        if (parent.Length == 0 || Picture(game, path[..(path.LastIndexOf('/') + 1)] + parent, depth + 1) is not Image basis) return image;
        basis.BlendRect(image, new Rect2I(0, 0, w, h), new Vector2I(x, y));
        image.Dispose();
        return basis;
    }

    private Texture2D? Tex(string path)
    {
        if (!path.Contains('.')) path += ".tlg";
        bool system = path.StartsWith("sys/");
        var cache = system ? _sysTextures : _textures;
        if (cache.TryGetValue(path, out var cached)) return cached;
        using var image = Picture(_data, path);
        if (image == null) return null;
        if (!system && _textures.Count >= 32) _textures.Remove(_textures.Keys.First());
        return cache[path] = ImageTexture.CreateFromImage(image);
    }

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        _stage.MouseFilter = MouseFilterEnum.Ignore;
        AddChild(_stage);
        ResizeStage();
        Resized += ResizeStage;
        _stage.AddChild(new ColorRect { Size = _stage.Size, Color = Colors.Black, MouseFilter = MouseFilterEnum.Ignore });
        foreach (var root in new[] { _art, _ui, _screen, _top })
        {
            root.Size = _stage.Size;
            root.MouseFilter = MouseFilterEnum.Ignore;
            _stage.AddChild(root);
        }
        AddChild(_music);
        _music.Finished += () =>
        {
            if (_playerTrack < 0 || _playerPaused) return;
            if (_playerMode == 1) PlayTrack(_playerTrack);
            else StepTrack(1);
        };
        AddChild(_sysVoice);
        foreach (var group in new[] { _voices, _effects, _sysSe })
            for (int i = 0; i < group.Length; i++)
                AddChild(group[i] = new AudioStreamPlayer());

        try
        {
            _data = new RyoukenData(Directory ?? GameIdentity.ChosenDirectory(GameId.Ryouken) ?? "");
            LoadSystem();
            _font = LoadFont("sys/font/MTLc3m.ttf");
            _gothic = FontFallback.Cjk(new SystemFont { FontNames = new[] { "MS Gothic", "Yu Gothic UI", "Meiryo", "Noto Sans CJK JP" } });
            _stage.Theme = new Theme { DefaultFont = _font };
            _route = new Route(_data) { Unlock = Unlocked };
            ApplyConfig();
            BuildGameUi();
            _ui.Visible = false;
            ShowLogo();
        }
        catch (Exception e) { Failure(e); }
    }

    private Font LoadFont(string path)
    {
        var fallback = FontFallback.Cjk(new SystemFont { FontNames = new[] { "Yu Gothic UI", "Meiryo", "Noto Sans CJK JP", "Hiragino Sans" } });
        if (_data.Read(path) is not byte[] bytes) return fallback;
        var font = new FontFile { Data = bytes, Antialiasing = TextServer.FontAntialiasing.Gray };
        font.Fallbacks = new Godot.Collections.Array<Font> { fallback };
        return font;
    }

    private void ResizeStage()
    {
        _stage.Scale = Vector2.One * Mathf.Min(Size.X / Width, Size.Y / Height);
        _stage.Position = (Size - _stage.Size * _stage.Scale) / 2;
    }

    private void Exit()
    {
        SaveSystem();
        _music.Stop();
        if (GetWindow() == GetTree().Root) GetTree().ChangeSceneToFile("res://scenes/launcher/GameLauncher.tscn");
        else GetWindow().QueueFree();
    }

    public override void _Notification(int what)
    {
        if (what == NotificationWMCloseRequest || what == NotificationPredelete)
        {
            if (_mode == Mode.Game && _route != null && _replay == null) WriteSlot(ContinueSlot, null);
            if (_data != null) SaveSystem();
        }
    }

    private void Failure(Exception error)
    {
        GD.PushError(error.ToString());
        Clear(_top);
        _top.AddChild(new ColorRect { Size = _stage.Size, Color = new Color("#07112ae6") });
        var label = new Label
        {
            Position = new Vector2(80, 180), Size = new Vector2(800, 120), AutowrapMode = TextServer.AutowrapMode.WordSmart,
            Text = "Could not read the Ryouken Route After data. / ルートのデータにアクセスできません。\n" + error.Message,
        };
        label.AddThemeFontSizeOverride("font_size", 20);
        _top.AddChild(label);
        var back = new Button { Text = "Launcher", Position = new Vector2(380, 330), Size = new Vector2(200, 48) };
        back.Pressed += Exit;
        _top.AddChild(back);
        back.GrabFocus();
    }

    // ---- persistence -------------------------------------------------------------------------------------------

    private static string UserPath(string path) => ProjectSettings.GlobalizePath(path);

    private void LoadSystem()
    {
        DirAccess.MakeDirRecursiveAbsolute(UserPath(SaveDirectory + "/save"));
        string path = SaveDirectory + "/system.json";
        if (FileAccess.FileExists(path))
        {
            try { _sys = JsonSerializer.Deserialize(FileAccess.GetFileAsString(path), RouteJson.Default.RyoukenSystem) ?? new(); }
            catch (JsonException) { _sys = new(); }
        }
        if (_sys.Volume.Length != 6) _sys.Volume = new RyoukenSystem().Volume;
        if (_sys.Mute.Length != 6) _sys.Mute = new bool[6];
        if (_sys.Effects.Length != 3) _sys.Effects = new RyoukenSystem().Effects;
        if (_sys.Confirm.Length != 12) _sys.Confirm = new RyoukenSystem().Confirm;
        ImportOldSlots();
    }

    private void SaveSystem() => WriteText(SaveDirectory + "/system.json", JsonSerializer.Serialize(_sys, RouteJson.Default.RyoukenSystem));

    private static bool WriteText(string path, string text)
    {
        using (var file = FileAccess.Open(path + ".tmp", FileAccess.ModeFlags.Write))
        {
            if (file == null || !file.StoreString(text)) return false;
        }
        return DirAccess.RenameAbsolute(UserPath(path + ".tmp"), UserPath(path)) == Error.Ok;
    }

    /// <summary>Earlier builds kept six RouteState files beside system.json; they become the first six slots.</summary>
    private void ImportOldSlots()
    {
        for (int i = 1; i <= 6; i++)
        {
            string old = $"{SaveDirectory}/{i}.json";
            if (!FileAccess.FileExists(old)) continue;
            try
            {
                var state = JsonSerializer.Deserialize(FileAccess.GetFileAsString(old), RouteJson.Default.RouteState);
                if (state != null && !FileAccess.FileExists(SlotPath(i - 1)))
                {
                    var slot = new SaveSlot
                    {
                        State = state,
                        Date = DateTimeOffset.FromUnixTimeSeconds((long)FileAccess.GetModifiedTime(old)).LocalDateTime.ToString("yyyy/MM/dd HH:mm:ss"),
                        Text = state.History.LastOrDefault()?.Text.Replace("\n", "") ?? "",
                    };
                    WriteText(SlotPath(i - 1), JsonSerializer.Serialize(slot, RouteJson.Default.SaveSlot));
                }
                DirAccess.RenameAbsolute(UserPath(old), UserPath(old + ".imported"));
            }
            catch (JsonException) { }
        }
    }

    private void Unlocked(string key)
    {
        _sys.Seen.Add(key);
        if (key.StartsWith("ev/")) _sys.Seen.Add(key[3..]);
    }

    // ---- audio -------------------------------------------------------------------------------------------------

    private float Volume(int category, string group = "")
    {
        if (_sys.Mute[0] || _sys.Mute[category]) return 0;
        float v = _sys.Volume[0] / 100f * _sys.Volume[category] / 100f;
        if (group.Length > 0)
        {
            if (_sys.CharaMute.GetValueOrDefault(group)) return 0;
            v *= _sys.CharaVolume.GetValueOrDefault(group, 100) / 100f;
        }
        return v;
    }

    private static float Db(float linear) => linear <= 0.0001f ? -80 : Mathf.LinearToDb(linear);

    private void ApplyVolumes()
    {
        bool speaking = _voices.Any(v => v.Playing);
        float player = _playerTrack >= 0 ? _playerVolume / 100f : 1;
        _music.VolumeDb = Db(Volume(1) * player * (speaking && _sys.BgmDown ? 0.5f : 1) * 0.6f);
        foreach (var e in _effects) e.VolumeDb = Db(Volume(2) * (speaking && _sys.SeDown ? 0.5f : 1));
        foreach (var e in _sysSe) e.VolumeDb = Db(Volume(3));
        for (int i = 0; i < _voices.Length; i++) _voices[i].VolumeDb = Db(Volume(4, _voiceGroups[i] ?? ""));
        _sysVoice.VolumeDb = Db(_testGroup.Length > 0 ? Volume(4, _testGroup) : Volume(5));
    }

    private AudioStream? Stream(string path, bool loop = false)
    {
        if (path.Length == 0 || _data.Read(path) is not byte[] bytes) return null;
        var audio = AudioStreamOggVorbis.LoadFromBuffer(bytes);
        if (audio != null) audio.Loop = loop;
        return audio;
    }

    private void Play(AudioStreamPlayer channel, string path, bool loop = false)
    {
        channel.Stop();
        if (Stream(path, loop) is not { } audio) return;
        channel.Stream = audio;
        channel.Play();
    }

    private void Music(string path)
    {
        if (_musicPath == path && (_music.Playing || path.Length == 0)) return;
        _musicPath = path;
        Play(_music, path, true);
        ApplyVolumes();
    }

    private void Se(string file)
    {
        var channel = _sysSe.FirstOrDefault(c => !c.Playing) ?? _sysSe[0];
        Play(channel, file);
    }

    /// <summary>*systemVo: a heroine's system call, vo/00n/S00n_Z1_00kk with a random take.</summary>
    private string _testGroup = "";

    private void SystemVoice(int call, string chara = "")
    {
        _testGroup = "";
        if (chara.Length == 0) chara = $"{Random.Shared.Next(1, 7):000}";
        string basis = $"vo/{chara}/S{chara}_Z1_{call:0000}";
        var takes = new List<string> { basis + ".ogg" };
        for (int i = 2; i <= 10 && _data.Read($"{basis}_{i}.ogg") != null; i++) takes.Add($"{basis}_{i}.ogg");
        Play(_sysVoice, takes[Random.Shared.Next(takes.Count)]);
        ApplyVolumes();
    }

    private void ApplyConfig()
    {
        ApplyVolumes();
        var mode = DisplayServer.WindowGetMode();
        bool full = mode is DisplayServer.WindowMode.Fullscreen or DisplayServer.WindowMode.ExclusiveFullscreen;
        if (GetWindow() == GetTree().Root && full != _sys.Fullscreen && OS.GetName() is "Windows" or "Linux" or "macOS")
            DisplayServer.WindowSetMode(_sys.Fullscreen ? DisplayServer.WindowMode.Fullscreen : DisplayServer.WindowMode.Windowed);
        var cursor = _sys.Cursor < 2 ? Tex($"sys/cursor{_sys.Cursor}") : null;
        Input.SetCustomMouseCursor(cursor, Input.CursorShape.Arrow, Vector2.Zero);
        ApplyWindowStyle();
    }

    public override void _ExitTree()
    {
        Input.SetCustomMouseCursor(null);
    }

    // ---- input -------------------------------------------------------------------------------------------------

    private void PushCancel(Action action) => _cancel.Push(action);

    private void PopCancel()
    {
        if (_cancel.Count > 0) _cancel.Pop();
    }

    // Controls follow the other games' player (ScenePlayer.Keys / Controller defaults):
    //   left click, wheel down, Enter, pad A ........ advance (finish the line first)
    //   right / middle click, Esc, Space, pad B ...... hide the window; in a menu, go back
    //   wheel up, Backspace, pad Back ................ backlog (Backspace / Back also close a menu)
    //   hold Ctrl (all) / Shift (read) / pad RT ...... skip while held
    //   pad X voice, LB previous choice, RB auto, Y bar, Start pause
    //   F2 save, F3 load, F4 config, F11 fullscreen, F12 screenshot
    // Everything but the left click / accept is taken in _Input, before the GUI: every screen root, the
    // message window and the buttons stop mouse events, so they would otherwise never get here.
    private static bool IsKey(InputEvent e, params Key[] keys) =>
        e is InputEventKey k && Array.IndexOf(keys, k.Keycode != Key.None ? k.Keycode : k.PhysicalKeycode) >= 0;

    private static bool IsPad(InputEvent e, JoyButton button) => e is InputEventJoypadButton { ButtonIndex: var b } && b == button;

    private static bool IsMouse(InputEvent e, MouseButton button) => e is InputEventMouseButton { ButtonIndex: var b } && b == button;

    private static bool IsAccept(InputEvent e) =>
        IsKey(e, Key.Enter, Key.KpEnter) || IsPad(e, JoyButton.A) || IsMouse(e, MouseButton.Left);

    private static bool IsBack(InputEvent e) =>
        IsKey(e, Key.Escape) || IsPad(e, JoyButton.B) || IsMouse(e, MouseButton.Right);

    private ColorRect? _pause;

    public override void _Input(InputEvent e)
    {
        if (!e.IsPressed() || e.IsEcho() || e is InputEventJoypadMotion) return;
        if (_pause != null)
        {
            if (IsPad(e, JoyButton.Start) || IsAccept(e) || IsBack(e) || IsKey(e, Key.Space)) SetPaused(false);
            GetViewport().SetInputAsHandled();
            return;
        }
        if (IsKey(e, Key.F11))
        {
            _sys.Fullscreen = !_sys.Fullscreen;
            ApplyConfig();
            SaveSystem();
            GetViewport().SetInputAsHandled();
            return;
        }
        if (IsKey(e, Key.F12))
        {
            DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath("user://screenshots"));
            GetViewport().GetTexture().GetImage()?.SavePng(ProjectSettings.GlobalizePath($"user://screenshots/{DateTime.Now:yyyyMMdd_HHmmss}.png"));
            GetViewport().SetInputAsHandled();
            return;
        }
        bool back = IsBack(e) || IsKey(e, Key.Backspace) || IsPad(e, JoyButton.Back);
        bool wheel = IsMouse(e, MouseButton.WheelUp) || IsMouse(e, MouseButton.WheelDown);
        if (_cancel.Count > 0)
        {
            if (back)
            {
                Se("se/sysse_03.ogg");
                _cancel.Peek()();
                GetViewport().SetInputAsHandled();
            }
            else if (wheel && _scroll != null)
            {
                _scroll(IsMouse(e, MouseButton.WheelUp) ? -1 : 1);
                GetViewport().SetInputAsHandled();
            }
            return;
        }
        if (_mode == Mode.Game && IsPad(e, JoyButton.Start))
        {
            SetPaused(true);
            GetViewport().SetInputAsHandled();
            return;
        }
        // left click and accept go through the GUI first, so the bar buttons and the choices get them
        if (_mode == Mode.Game && !IsMouse(e, MouseButton.Left) && !IsKey(e, Key.Enter, Key.KpEnter) && !IsPad(e, JoyButton.A)
            && GameInput(e)) GetViewport().SetInputAsHandled();
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (!e.IsPressed() || e.IsEcho()) return;
        if (_cancel.Count > 0)
        {
            if (_logoSkip != null && IsAccept(e))
            {
                _logoSkip();
                GetViewport().SetInputAsHandled();
            }
            else if (_screenAccept != null && IsAccept(e))
            {
                _screenAccept();
                GetViewport().SetInputAsHandled();
            }
            return;
        }
        if (_mode == Mode.Game && GameInput(e)) GetViewport().SetInputAsHandled();
    }

    /// <summary>Start on a pad: the same "Paused" shade the other games use.</summary>
    private void SetPaused(bool on)
    {
        if (on == (_pause != null)) return;
        foreach (var player in new[] { _music, _sysVoice }.Concat(_voices).Concat(_effects)) player.StreamPaused = on;
        if (on)
        {
            _pause = new ColorRect { Size = _stage.Size, Color = new Color(0, 0, 0, 0.62f), MouseFilter = MouseFilterEnum.Stop };
            var text = Text(_pause, "一時停止", 0, 0, 32, Colors.White, Colors.Black, HorizontalAlignment.Center, _stage.Size.X, _gothic);
            text.Size = _stage.Size;
            text.VerticalAlignment = VerticalAlignment.Center;
            _top.AddChild(_pause);
        }
        else
        {
            _pause!.QueueFree();
            _pause = null;
        }
    }

    private Action? _logoSkip;
    private Action<int>? _scroll;
    private Action? _screenAccept;

    public override void _Process(double delta)
    {
        if (_pause != null) return;
        if (_mode == Mode.Game) GameProcess(delta);
        else if (_mode == Mode.Credits) CreditsProcess(delta);
        if (_playerRoot != null) PlayerProcess();
        ApplyVolumes();
    }
}
