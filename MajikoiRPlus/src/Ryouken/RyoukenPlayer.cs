using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Godot;
using MajikoiRPlus.Game;
using Nexas.Formats;

namespace MajikoiRPlus.Ryouken;

public partial class RyoukenPlayer : Control
{
    public const string ScenePath = "res://src/Ryouken/RyoukenPlayer.tscn";
    public static GameId Game { get; set; } = GameId.Ryouken;
    public static string SaveFolder(GameId game) => game == GameId.Shakadou ? "user://shakadou" : "user://ryouken";
    private readonly string SaveDirectory = SaveFolder(Game);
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
        if (bytes.AsSpan().StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47 }))
        {
            var png = new Image();
            if (png.LoadPngFromBuffer(bytes) != Error.Ok) return null;
            png.Convert(Image.Format.Rgba8);
            if (!path.StartsWith("sys/config/fore") && game.Original(path) is byte[] jp && !jp.AsSpan().StartsWith(new byte[] { 0x89, 0x50 }))
            {
                if (Tlg.Size(jp, out int jw, out int jh) && jh > 0 && (jw != png.GetWidth() || jh != png.GetHeight())) png.Resize(jw, jh, Image.Interpolation.Lanczos);
            }
            return png;
        }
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
        if (cache.TryGetValue(path, out var cached))
        {
            if (!system && _textureOrder.Remove(path)) _textureOrder.Add(path);
            return cached;
        }
        Image? image = null;
        if (_prefetch.TryRemove(path, out var pending))
        {
            try { image = pending.Result; } catch (Exception) { image = null; }
        }
        image ??= Picture(_data, path);
        using var owned = image;
        if (image == null) return null;
        if (_shakadou && _english && system) CoverJapanese(path, image);
        if (!system)
        {
            while (_textureOrder.Count >= 48)
            {
                _textures.Remove(_textureOrder[0]);
                _textureOrder.RemoveAt(0);
            }
            _textureOrder.Add(path);
        }
        return cache[path] = ImageTexture.CreateFromImage(image);
    }

    private readonly System.Collections.Concurrent.ConcurrentDictionary<string, System.Threading.Tasks.Task<Image?>> _prefetch = new();

    private readonly List<string> _textureOrder = new();

    private void Prefetch(IEnumerable<string> paths)
    {
        var data = _data;
        if (_shakadou) foreach (string movie in paths.Where(p => p.StartsWith("an/")).Take(2)) PrefetchMovie(movie[3..^4]);
        var wanted = paths.Distinct().Where(p => !p.StartsWith("an/")).Where(p => !_textures.ContainsKey(p)).Take(6).ToHashSet();
        foreach (string stale in _prefetch.Keys.Where(k => !wanted.Contains(k)).ToArray())
            if (_prefetch.TryRemove(stale, out var task))
                task.ContinueWith(t => t.Result?.Dispose(), System.Threading.Tasks.TaskContinuationOptions.OnlyOnRanToCompletion);
        foreach (string path in wanted)
            if (!_prefetch.ContainsKey(path))
                _prefetch[path] = System.Threading.Tasks.Task.Run(() => Picture(data, path));
    }

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        _stage.MouseFilter = MouseFilterEnum.Ignore;
        if (!Desktop) GetWindow().ContentScaleMode = Window.ContentScaleModeEnum.Disabled;
        if (Desktop && GetWindow() != GetTree().Root)
            GetWindow().ContentScaleAspect = Window.ContentScaleAspectEnum.Expand;
        AddChild(_margin);
        _margin.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _margin.AddChild(_marginArt);
        _marginArt.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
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
        if (!Desktop)
        {
            AddChild(_touch = new Control { MouseFilter = MouseFilterEnum.Ignore });
            _touch.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
            _top.Reparent(this, false);
            ResizeStage();
        }
        if (_shakadou) BuildScene();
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
            LoadLanguage(GameIdentity.PreferredLanguage == LanguagePacks.English);
            LoadSystem();
            Callable.From(() => ApplyDisplay()).CallDeferred();
            ApplyConfig();
            BuildGameUi();
            _ui.Visible = false;
            ShowLogo();
        }
        catch (Exception e) { Failure(e); }
    }

    private void LoadLanguage(bool english)
    {
        string? patch = english && !_shakadou ? EnglishPatch() : null;
        _data = new RyoukenData(Directory ?? GameIdentity.ChosenDirectory(Game) ?? "", false, patch);
        _english = _shakadou ? english : _data.Patch != null;
        _font = LoadFont("sys/font/MTLc3m.ttf");
        _gothic = FontFallback.Cjk(new SystemFont { FontNames = new[] { "MS Gothic", "Yu Gothic UI", "Meiryo", "Noto Sans CJK JP" } });
        if ((_english || _shakadou) && ResourceLoader.Exists(PatchFolder + "/VL Gothic.ttf") && GD.Load<Font>(PatchFolder + "/VL Gothic.ttf") is Font vl)
        {
            _font = new FontVariation { BaseFont = vl, Fallbacks = new Godot.Collections.Array<Font> { _font } };
            _gothic = new FontVariation { BaseFont = vl, Fallbacks = new Godot.Collections.Array<Font> { _gothic } };
        }
        _stage.Theme = new Theme { DefaultFont = _font };
        _route = new Route(_data) { Unlock = Unlocked, Command = _shakadou ? Command : null };
    }

    public const string PatchFolder = "res://lang/ryouken/en";

    private bool _english;

    private int Px(int japanese, int english) => _english ? english : japanese;

    private static string? EnglishPatch()
    {
        string? arc = LanguagePacks.RealPath(PatchFolder + "/arc3.dat", "user://lang/ryouken/en/arc3.dat");
        string? script = LanguagePacks.RealPath(PatchFolder + "/script2.dat", "user://lang/ryouken/en/script2.dat");
        if (arc == null || script == null) return null;
        string folder = System.IO.Path.GetDirectoryName(arc)!;
        return System.IO.Path.GetDirectoryName(script) == folder ? folder : null;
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
        Rect2 area = PlayArea();
        _stage.Scale = Vector2.One * Mathf.Min(area.Size.X / Width, area.Size.Y / Height);
        _stage.Position = area.GetCenter() - _stage.Size * _stage.Scale / 2;
        if (_touch != null)
        {
            _top.Position = _stage.Position;
            _top.Scale = _stage.Scale;
            LayoutTouchBar();
        }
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
        if (what == NotificationWMGoBackRequest && !Desktop && IsNodeReady()) MobileBack();
        if (what == NotificationApplicationPaused && !Desktop && _data != null)
        {
            if (_mode == Mode.Game && _route != null && _replay == null) WriteSlot(ContinueSlot, null);
            SaveSystem();
        }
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
            Text = $"Could not read the {GameIdentity.Name(Game)} data. / ルートのデータにアクセスできません。\n" + error.Message,
        };
        label.AddThemeFontSizeOverride("font_size", 20);
        _top.AddChild(label);
        var back = new Button { Text = "Launcher", Position = new Vector2(380, 330), Size = new Vector2(200, 48) };
        back.Pressed += Exit;
        _top.AddChild(back);
        back.GrabFocus();
    }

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
        AchievementKey(key.StartsWith("ev/") ? key[3..] : key);
    }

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
        _music.VolumeDb = Db(Volume(1) * player * (speaking && _sys.BgmDown ? 0.5f : 1) * 0.6f * Gain(_musicFade));
        for (int i = 0; i < _effects.Length; i++) _effects[i].VolumeDb = Db(Volume(2) * Gain(_effectFades[i]) * (speaking && _sys.SeDown ? 0.5f : 1));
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

    private string _testGroup = "";

    private void SystemVoice(int call, string chara = "")
    {
        _testGroup = "";
        if (_shakadou)
        {
            if (chara.Length == 0) chara = Random.Shared.Next(2) == 0 ? "043" : "000";
            Play(_sysVoice, $"vo/{chara}/S{chara}_W3_{call:0000}.ogg");
            ApplyVolumes();
            return;
        }
        if (chara.Length == 0) chara = $"{Random.Shared.Next(1, 7):000}";
        string basis = $"vo/{chara}/S{chara}_Z1_{call:0000}";
        var takes = new List<string> { basis + ".ogg" };
        for (int i = 2; i <= 10 && _data.Read($"{basis}_{i}.ogg") != null; i++) takes.Add($"{basis}_{i}.ogg");
        Play(_sysVoice, takes[Random.Shared.Next(takes.Count)]);
        ApplyVolumes();
    }

    private void ApplyConfig()
    {
        ApplyMargin();
        ApplyVolumes();
        var cursor = _sys.Cursor < 2 ? Tex($"sys/cursor{_sys.Cursor}") : null;
        Input.SetCustomMouseCursor(cursor, Input.CursorShape.Arrow, Vector2.Zero);
        ApplyWindowStyle();
    }

    public override void _ExitTree()
    {
        Input.SetCustomMouseCursor(null);
        var loading = _prefetch.Values.Cast<System.Threading.Tasks.Task>().Concat(_movies.Values).ToArray();
        try { System.Threading.Tasks.Task.WaitAll(loading, 2000); }
        catch (AggregateException error) { GD.PushWarning(error.GetBaseException().Message); }
    }

    private void PushCancel(Action action) => _cancel.Push(action);

    private void PopCancel()
    {
        if (_cancel.Count > 0) _cancel.Pop();
    }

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
            SetFullscreen(!_sys.Fullscreen);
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
        bool skip = IsAccept(e) || IsBack(e) || IsKey(e, Key.Space) || IsMouse(e, MouseButton.WheelDown)
            || e is InputEventMouseButton || IsPad(e, JoyButton.Start);
        if (skip && _logoSkip != null)
        {
            _logoSkip();
            GetViewport().SetInputAsHandled();
            return;
        }
        if (skip && _mode == Mode.Title && FinishIntro())
        {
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
        if (_mode == Mode.Game && GameInput(e)) GetViewport()?.SetInputAsHandled();
    }

    private void SetPaused(bool on)
    {
        if (on == (_pause != null)) return;
        foreach (var player in new[] { _music, _sysVoice }.Concat(_voices).Concat(_effects)) player.StreamPaused = on;
        if (on)
        {
            _pause = new ColorRect { Size = _stage.Size, Color = new Color(0, 0, 0, 0.62f), MouseFilter = MouseFilterEnum.Stop };
            var text = Text(_pause, _english ? "Paused" : "一時停止", 0, 0, 32, Colors.White, Colors.Black, HorizontalAlignment.Center, _stage.Size.X, _gothic);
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
        if (_touchBar != null)
        {
            bool visible = _mode == Mode.Game && _cancel.Count == 0 && !_hidden && _pause == null;
            if (_touchBar.Visible != visible)
            {
                _touchBar.Visible = visible;
                LayoutTouchBar();
            }
        }
        if (_pause != null) return;
        if (_shakadou) ShakadouProcess(delta);
        if (_mode == Mode.Game && !_touchOpen) GameProcess(delta);
        else if (_mode == Mode.Credits) CreditsProcess(delta);
        if (_playerRoot != null) PlayerProcess();
        ApplyVolumes();
    }
}
