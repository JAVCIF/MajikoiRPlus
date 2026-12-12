using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Godot;
using MajiRemake.Game;
using Nexas.Formats;
using Nexas.Runtime;

namespace MajiRemake.Player;

/// <summary>
/// The engine-drawn half of Majikoi S: everything MajikoiS.exe draws itself rather than
/// through scripts. That is the control bar, save / load, config, backlog, auto / skip,
/// the system bar and the extra modes (CG, music, replay, event).
///
/// Layouts and pictures come from the game: button.dat gives each button's position and
/// its Interface.spm animations (normal, alternate, cursor), System.dat the bar positions
/// (control bar x 195, system bar x 505, auto / skip bars x 430, all at the bottom edge),
/// and the extra modes read cgmode.dat, visual.dat, musicmode.dat, bgm.dat, scene.dat
/// and event.dat. Positions not found in the data (row layouts inside the save list, the
/// thumbnail grids) are placed by eye and marked as such.
///
/// Persistent data lives in user://: system.json (system flags from fn 76/77, global
/// variables, read lines, seen pictures, played scenes, heard music, config) and
/// save/NNN.json + NNN.png for save slots.
/// </summary>
public partial class ScenePlayer
{
    // --- Persistent system data -------------------------------------------------------------

    private sealed class SystemData
    {
        public Dictionary<int, int> Flags { get; set; } = new();
        public Dictionary<uint, int> Globals { get; set; } = new();
        public Dictionary<uint, string> GlobalStrings { get; set; } = new();
        public HashSet<string> Read { get; set; } = new();
        public HashSet<string> SeenImages { get; set; } = new();
        public HashSet<string> PlayedScripts { get; set; } = new();
        public HashSet<int> HeardBgm { get; set; } = new();
        public Dictionary<int, int> Config { get; set; } = new();

        /// <summary>Script arrays set by fn 78 / 80 / 82 (keyed by that id), index -> value.</summary>
        public Dictionary<int, Dictionary<int, int>> Arrays { get; set; } = new();

        /// <summary>"en" or "ja"; empty until chosen on first launch.</summary>
        public string Language { get; set; } = "";
    }

    /// <summary>True while playing the original Majikoi: it keeps its own settings and saves.</summary>
    private static bool _originalGame;

    /// <summary>True while playing Majikoi A-1: it keeps its own settings and saves too.</summary>
    private static bool _a1Game;

    /// <summary>True while playing Majikoi A-2 (also _a1Game: same engine family).</summary>
    private static bool _a2Game;

    /// <summary>True while playing Majikoi A-3 (also _a1Game; not _a2Game).</summary>
    private static bool _a3Game;
    private static bool _a4Game;
    private static bool _a5Game;
    private static bool _plusGame;

    private static string SystemFile => _originalGame ? "user://original/system.json" : _plusGame ? "user://plus/system.json" : _a5Game ? "user://a5/system.json" : _a4Game ? "user://a4/system.json" : _a3Game ? "user://a3/system.json" : _a2Game ? "user://a2/system.json" : _a1Game ? "user://a1/system.json" : "user://system.json";
    private static string SaveDir => _originalGame ? "user://original/save" : _plusGame ? "user://plus/save" : _a5Game ? "user://a5/save" : _a4Game ? "user://a4/save" : _a3Game ? "user://a3/save" : _a2Game ? "user://a2/save" : _a1Game ? "user://a1/save" : "user://save";
    private SystemData _system = new();
    private bool _systemDirty;
    private double _systemSaveTimer;

    private void LoadSystemData()
    {
        try
        {
            if (FileAccess.FileExists(SystemFile))
            {
                _system = JsonSerializer.Deserialize<SystemData>(FileAccess.GetFileAsString(SystemFile)) ?? new SystemData();
            }
        }
        catch (Exception exception)
        {
            Log($"system.json unreadable ({exception.Message}); starting fresh");
            _system = new SystemData();
        }

        if (_vm != null)
        {
            foreach (var (key, value) in _system.Globals)
            {
                _vm.Globals[key] = value;
            }

            foreach (var (key, value) in _system.GlobalStrings)
            {
                _vm.GlobalStrings[key] = value;
            }
        }
    }

    private void SaveSystemData()
    {
        if (_vm != null)
        {
            _system.Globals = new Dictionary<uint, int>(_vm.Globals);
            _system.GlobalStrings = new Dictionary<uint, string>(_vm.GlobalStrings);
        }

        DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath(SystemFile.GetBaseDir()));
        using var file = FileAccess.Open(SystemFile, FileAccess.ModeFlags.Write);
        file?.StoreString(JsonSerializer.Serialize(_system));
        _systemDirty = false;
    }

    private void MarkSystemDirty() => _systemDirty = true;

    /// <summary>Writes system.json at most every two seconds while things change.</summary>
    private void UpdateSystemSave(double delta)
    {
        _systemSaveTimer += delta;
        if (_systemDirty && _systemSaveTimer > 2)
        {
            _systemSaveTimer = 0;
            SaveSystemData();
        }
    }

    // fn 76 (index, value, ?) sets a system flag; fn 77 (index) reads it. They survive
    // restarts (first-run birthday screen, unlocked title items, character modes).
    private int SystemFlag(int index) => _system.Flags.GetValueOrDefault(index);

    private int ScriptArray(int setter, int index) =>
        _system.Arrays.TryGetValue(setter, out Dictionary<int, int>? values) ? values.GetValueOrDefault(index) : 0;

    private void SetScriptArray(int setter, int index, int value)
    {
        if (!_system.Arrays.TryGetValue(setter, out Dictionary<int, int>? values))
        {
            values = new Dictionary<int, int>();
            _system.Arrays[setter] = values;
        }

        if (values.GetValueOrDefault(index) != value)
        {
            values[index] = value;
            MarkSystemDirty();
        }
    }

    /// <summary>Records a visual.dat picture as seen (its files), which opens it in CG mode.</summary>
    private void MarkVisualSeen(int visual)
    {
        object[]? row = _game?.VisualRow(visual);
        if (row == null)
        {
            return;
        }

        foreach (object value in new[] { row[8], row[9] })
        {
            if (value is string name && name.Length > 0 && _system.SeenImages.Add(name.ToLowerInvariant()))
            {
                MarkSystemDirty();
            }
        }
    }

    private void SetSystemFlag(int index, int value)
    {
        _system.Flags[index] = value;
        MarkSystemDirty();
    }

    // --- Config --------------------------------------------------------------------------------
    //
    // Values are kept per button.dat row: a radio group under the row of its first option
    // (holding the chosen row), a check box or slider under its own row.

    // The rows below are Majikoi S numbers. The original keeps its own button.dat rows
    // (ScenePlayer.OriginalUi.cs); OriginalConfigRow translates for it.
    private int ConfigValue(int row, int fallback)
    {
        if (_originalGame)
        {
            var (ogRow, toS, _) = OriginalConfigRow(row);
            return _system.Config.TryGetValue(ogRow, out int ogValue) ? toS(ogValue) : fallback;
        }

        return _system.Config.TryGetValue(row, out int value) ? value : fallback;
    }

    private void SetConfig(int row, int value)
    {
        if (_originalGame)
        {
            var (ogRow, _, fromS) = OriginalConfigRow(row);
            row = ogRow;
            value = fromS(value);
        }

        _system.Config[row] = value;
        MarkSystemDirty();
        ApplyConfig();
        if (!_originalGame)
        {
            ColorChanged(row);
        }
    }

    private const int RowScreenMode = 88;      // 88 full screen, 89 fixed full screen, 90 window
    private const int RowTextSpeed = 167;
    private const int RowSkipMode = 168;       // 168 all text, 169 read text only
    private const int RowAutoSpeed = 179;
    private const int RowSkipSpeed = 183;
    private const int RowWindowAlpha = 204;
    private const int RowMasterVolume = 211;
    private const int RowBgmVolume = 212;
    private const int RowSeVolume = 213;
    private const int RowVoiceVolume = 214;
    private const int RowSystemVoiceVolume = 217;

    private bool SkipReadOnly => ConfigValue(RowSkipMode, 169) == 169;

    private void ApplyConfig()
    {
        EnsureBuses();
        SetBusVolume("Master", ConfigValue(RowMasterVolume, 100));
        SetBusVolume("BGM", ConfigValue(RowBgmVolume, 100));
        SetBusVolume("SE", ConfigValue(RowSeVolume, 100));
        SetBusVolume("Voice", ConfigValue(RowVoiceVolume, 100));
        SetBusVolume("SystemVoice", ConfigValue(RowSystemVoiceVolume, 100));
        if (_window != null)
        {
            _window.SelfModulate = new Color(1, 1, 1, ConfigValue(RowWindowAlpha, 100) / 100f);
        }

        ApplyCursor();

        bool fullScreen = ConfigValue(RowScreenMode, 90) != 90;
        Window host = GetWindow();
        bool isFull = host.Mode is Window.ModeEnum.Fullscreen or Window.ModeEnum.ExclusiveFullscreen;
        if (fullScreen != isFull)
        {
            host.Mode = fullScreen ? Window.ModeEnum.Fullscreen : Window.ModeEnum.Windowed;
        }
    }

    private const int RowCursor = 118; // 118-121 cursor types A-D, 122 the system cursor
    private int _cursorShown = -2;

    /// <summary>
    /// The mouse cursor chosen under Config → Mouse: types A-D are Interface.spm animations
    /// 111-114 ("マウスカーソル（TYPE1-4）", 45×45, point at the top-left); the last choice is
    /// the system's own arrow. The original Majikoi has only TYPE1 and TYPE2 (95, 96).
    /// </summary>
    private void ApplyCursor()
    {
        if (_game == null)
        {
            return;
        }

        int type = Math.Clamp(RadioValue(RowCursor) - RowCursor, 0, 4);
        int animation = _originalGame ? (type < 2 ? 95 + type : -1) : (type < 4 ? UiAnim(111 + type) : -1);
        if (animation == _cursorShown)
        {
            return;
        }

        _cursorShown = animation;
        var picture = animation >= 0 ? UiTexture(animation) : null;
        if (picture == null)
        {
            Input.SetCustomMouseCursor(null);
            return;
        }

        Image image = picture.Value.Texture.GetImage();
        image.Decompress();
        Input.SetCustomMouseCursor(ImageTexture.CreateFromImage(image), Input.CursorShape.Arrow, Vector2.Zero);
    }

    private static void EnsureBuses()
    {
        foreach (string name in new[] { "BGM", "SE", "Voice", "SystemVoice" })
        {
            if (AudioServer.GetBusIndex(name) < 0)
            {
                int index = AudioServer.BusCount;
                AudioServer.AddBus(index);
                AudioServer.SetBusName(index, name);
                AudioServer.SetBusSend(index, "Master");
            }
        }
    }

    private static void SetBusVolume(string bus, int percent)
    {
        int index = AudioServer.GetBusIndex(bus);
        if (index >= 0)
        {
            AudioServer.SetBusVolumeDb(index, percent <= 0 ? -80 : Mathf.LinearToDb(percent / 100f));
        }
    }

    // --- Text display, auto and skip ---------------------------------------------------------

    private bool _typing;
    private double _typed;
    private bool _autoMode;
    private bool _skipMode;
    private bool _skipToChoice;
    private double _autoWait;
    private bool _windowHidden;
    private string _currentReadKey = "";
    private string _lastVoice = "";

    /// <summary>Characters per second for the text speed slider (100 = all at once).</summary>
    private double TypeSpeed => ConfigValue(RowTextSpeed, 70) >= 100 ? double.MaxValue : 15 + ConfigValue(RowTextSpeed, 70) * 1.2;

    private void StartTyping()
    {
        _typing = true;
        _typed = 0;
        _messageText.VisibleCharacters = 0;
        _autoWait = 0;
    }

    private void FinishTyping()
    {
        _typing = false;
        _messageText.VisibleCharacters = -1;
    }

    private void UpdateTextAndModes(double delta)
    {
        if (_typing)
        {
            _typed += delta * TypeSpeed;
            int total = _messageText.GetTotalCharacterCount();
            if (_typed >= total)
            {
                FinishTyping();
            }
            else
            {
                _messageText.VisibleCharacters = (int)_typed;
            }
        }

        if (!_waitingClick || _menuOpen)
        {
            return;
        }

        bool read = _system.Read.Contains(_currentReadKey);
        if ((_skipMode || _skipToChoice) && (read || !SkipReadOnly || _skipToChoice || _skipAll))
        {
            FinishTyping();
            _autoWait += delta;
            if (_autoWait >= Math.Max(0.016, (100 - ConfigValue(RowSkipSpeed, 80)) / 400.0))
            {
                Advance();
            }

            return;
        }

        if (_skipMode && SkipReadOnly && !read && !_skipAll)
        {
            SetSkipMode(false); // the original stops at the first unread line
        }

        if (_autoMode && !_typing && !_voice.Playing)
        {
            _autoWait += delta;
            double wait = 0.6 + (100 - ConfigValue(RowAutoSpeed, 50)) / 100.0 * 2.5 +
                          _messageText.GetTotalCharacterCount() * 0.02;
            if (_autoWait >= wait)
            {
                Advance();
            }
        }
    }

    private void SetAutoMode(bool on)
    {
        _autoMode = on;
        if (on)
        {
            _skipMode = false;
        }

        RefreshModeBars();
    }

    private void SetSkipMode(bool on)
    {
        _skipMode = on;
        if (on)
        {
            _autoMode = false;
        }
        else
        {
            _skipToChoice = false;
            _skipAll = false;
        }

        RefreshModeBars();
    }

    // --- Backlog -----------------------------------------------------------------------------------

    private sealed record LogEntry(string Name, string Text, string Voice)
    {
        /// <summary>Where the story was when this line showed: clicking it in the backlog goes back there.</summary>
        public SaveData? Point { get; set; }
    }

    /// <summary>Only the newest lines keep a way back (each is a whole save state).</summary>
    private const int BacklogJumpPoints = 200;

    /// <summary>The line on screen becomes a way back for its backlog entry.</summary>
    private void MarkBacklogPoint(SaveData? point)
    {
        if (_backlog.Count == 0 || point == null)
        {
            return;
        }

        _backlog[^1].Point = point;
        if (_backlog.Count > BacklogJumpPoints)
        {
            _backlog[^(BacklogJumpPoints + 1)].Point = null;
        }
    }

    /// <summary>Back to a backlog line: later lines leave the backlog and the line plays again.</summary>
    private void JumpToBacklogLine(LogEntry entry)
    {
        int index = _backlog.IndexOf(entry);
        if (index < 0 || entry.Point == null)
        {
            return;
        }

        SaveData point = entry.Point;
        // The original: its "Okay?" window (animation 13) retitled "Rewind to this point?";
        // Majikoi S: its jump window (animation 25).
        Confirm(_originalGame ? 22 : 25, () =>
        {
            int at = _backlog.IndexOf(entry);
            if (at >= 0)
            {
                _backlog.RemoveRange(at, _backlog.Count - at);
            }

            RestoreSave(point);
        }, AskBacklogJump);
    }

    private readonly List<LogEntry> _backlog = new();

    private void RecordMessage(string name, string text, string voice)
    {
        _backlog.Add(new LogEntry(name, text, voice));
        if (_backlog.Count > 500)
        {
            _backlog.RemoveAt(0);
        }
    }

    // --- What is on screen (for save files) ----------------------------------------------------

    private sealed class LayerState
    {
        public int Id { get; set; }
        public string File { get; set; } = "";
        public bool Nmv { get; set; }
        public int Mode { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public float ScaleX { get; set; } = 1;
        public float ScaleY { get; set; } = 1;
        public float Rotation { get; set; }
        public float Alpha { get; set; } = 1;
    }

    private sealed class StandState
    {
        public int Slot { get; set; }
        public int StandId { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public float Alpha { get; set; } = 1;
        public float ScaleX { get; set; } = 1;
        public float ScaleY { get; set; } = 1;
        public float Rotation { get; set; }
    }

    private sealed class SaveData
    {
        public NexasVm.State Vm { get; set; } = new();
        public List<LayerState> Layers { get; set; } = new();
        public List<StandState> Stands { get; set; } = new();
        public float CameraScaleX { get; set; } = 1;
        public float CameraScaleY { get; set; } = 1;
        public float CameraX { get; set; }
        public float CameraY { get; set; }
        public float Fade { get; set; }
        public int Bgm { get; set; } = -1;
        public string Name { get; set; } = "";
        public string NameKey { get; set; } = "";
        public string Text { get; set; } = "";
        public string Date { get; set; } = "";
        public string ReadKey { get; set; } = "";
    }

    // Filled in by LayerLoadImage / LayerLoadNmv / StandShow / PlayBgm.
    private readonly Dictionary<int, (string File, bool Nmv, int Mode)> _layerFiles = new();
    private readonly Dictionary<int, int> _standIds = new();
    private int _bgmNumber = -1;
    private string _shownName = "";
    private string _shownNameKey = "";
    private string _shownText = "";

    private bool CanSave => _vm != null && _waitingClick && !_vm.InFunction && !IsSystemScript(_vm.ScriptName);

    /// <summary>System.bin label that rebuilds the title: 11 in Majikoi S, 30 in the original.</summary>
    private static int TitleLabel => _originalGame ? 30 : 11;

    private static bool IsSystemScript(string name) =>
        name.Equals("System.bin", StringComparison.OrdinalIgnoreCase) ||
        name.Equals("ReplayMode.bin", StringComparison.OrdinalIgnoreCase) ||
        name.Equals("EventMode.bin", StringComparison.OrdinalIgnoreCase);

    private SaveData CaptureSave(int ipAdjust = 0)
    {
        NexasVm.State vmState = _vm!.Capture();
        vmState.Ip += ipAdjust;
        var data = new SaveData
        {
            Vm = vmState,
            CameraScaleX = _layers.Scale.X,
            CameraScaleY = _layers.Scale.Y,
            CameraX = _layers.Position.X,
            CameraY = _layers.Position.Y,
            Fade = _fade.Modulate.A,
            Bgm = _bgmNumber,
            Name = _shownName,
            NameKey = _shownNameKey,
            Text = _shownText,
            Date = DateTime.Now.ToString("yyyy/MM/dd HH:mm"),
            ReadKey = _currentReadKey,
        };
        foreach (var (id, sprite) in _layerSprites)
        {
            if (!_layerFiles.TryGetValue(id, out var file))
            {
                continue;
            }

            data.Layers.Add(new LayerState
            {
                Id = id, File = file.File, Nmv = file.Nmv, Mode = file.Mode,
                X = sprite.Position.X, Y = sprite.Position.Y, ScaleX = sprite.Scale.X, ScaleY = sprite.Scale.Y,
                Rotation = sprite.RotationDegrees, Alpha = sprite.Modulate.A,
            });
        }

        foreach (var (slot, sprite) in _stands)
        {
            if (!_standIds.TryGetValue(slot, out int standId))
            {
                continue;
            }

            data.Stands.Add(new StandState
            {
                Slot = slot, StandId = standId, X = sprite.Position.X, Y = sprite.Position.Y,
                Alpha = sprite.Modulate.A, ScaleX = sprite.Scale.X, ScaleY = sprite.Scale.Y,
                Rotation = sprite.RotationDegrees,
            });
        }

        return data;
    }

    private void RestoreSave(SaveData data)
    {
        CloseAllMenus();
        SetAutoMode(false);
        SetSkipMode(false);
        // The original's scripts keep the screen when loaded, so clear it here: a load or a
        // jump back to a choice starts from what the save holds, not from what is showing.
        ResetScreen();
        if (_originalGame)
        {
            ResetOriginalScreen();
        }

        LoadScript(data.Vm.Script);
        if (_vm == null)
        {
            return;
        }

        _vm.Restore(data.Vm);
        foreach (LayerState layer in data.Layers)
        {
            if (layer.Nmv)
            {
                LayerLoadNmv(layer.Id, layer.File, 0, 0, layer.Mode);
            }
            else
            {
                LayerLoadImage(layer.Id, layer.File, 0, 0, layer.Mode);
            }

            if (_layerSprites.TryGetValue(layer.Id, out Sprite2D? sprite))
            {
                sprite.Position = new Vector2(layer.X, layer.Y);
                sprite.Scale = new Vector2(layer.ScaleX, layer.ScaleY);
                sprite.RotationDegrees = layer.Rotation;
                sprite.Modulate = new Color(1, 1, 1, layer.Alpha);
            }
        }

        foreach (StandState stand in data.Stands)
        {
            StandShow(stand.Slot, stand.StandId, 0);
            if (_stands.TryGetValue(stand.Slot, out Sprite2D? sprite))
            {
                sprite.Position = new Vector2(stand.X, stand.Y);
                sprite.Modulate = new Color(1, 1, 1, stand.Alpha);
                sprite.Scale = new Vector2(stand.ScaleX, stand.ScaleY);
                sprite.RotationDegrees = stand.Rotation;
            }
        }

        _layers.Scale = new Vector2(data.CameraScaleX, data.CameraScaleY);
        _layers.Position = new Vector2(data.CameraX, data.CameraY);
        _fade.Modulate = new Color(1, 1, 1, data.Fade);
        if (data.Bgm >= 0)
        {
            PlayBgm(data.Bgm);
        }

        _speaker = data.Name;
        _speakerKey = data.NameKey;
        _restoring = true;
        ShowMessage(-1, data.Text);
        _restoring = false;
        MarkBacklogPoint(data);
        _lastMessagePoint = data;
        FinishTyping();
        _currentReadKey = data.ReadKey;
        _waitingClick = true;
    }

    private static string SlotPath(int slot, string extension) => $"{SaveDir}/{slot:000}.{extension}";

    private SaveData? ReadSlot(int slot)
    {
        string path = SlotPath(slot, "json");
        if (!FileAccess.FileExists(path))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<SaveData>(FileAccess.GetFileAsString(path));
        }
        catch (Exception)
        {
            return null;
        }
    }

    private void WriteSlot(int slot, Image? thumbnail)
    {
        if (!CanSave)
        {
            return;
        }

        DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath(SaveDir));
        using (var file = FileAccess.Open(SlotPath(slot, "json"), FileAccess.ModeFlags.Write))
        {
            file?.StoreString(JsonSerializer.Serialize(CaptureSave()));
        }

        if (thumbnail != null)
        {
            thumbnail.SavePng(ProjectSettings.GlobalizePath(SlotPath(slot, "png")));
        }

        SaveSystemData();
    }

    private Image? SlotThumbnail(int slot)
    {
        string path = ProjectSettings.GlobalizePath(SlotPath(slot, "png"));
        if (!System.IO.File.Exists(path))
        {
            return null;
        }

        var image = new Image();
        return image.Load(path) == Error.Ok ? image : null;
    }

    /// <summary>The screen as it is now, shrunk for a save slot (taken before a menu opens).</summary>
    private Image? TakeThumbnail()
    {
        Image? image = GetViewport().GetTexture().GetImage();
        if (image == null)
        {
            return null;
        }

        // Only the 800x600 picture, not the letterbox around it.
        Rect2 rect = new(_stage.Position, Screen * _stage.Scale);
        var region = new Rect2I((Vector2I)rect.Position, (Vector2I)rect.Size);
        region = region.Intersection(new Rect2I(Vector2I.Zero, image.GetSize()));
        if (region.Size.X > 0 && region.Size.Y > 0)
        {
            image = image.GetRegion(region);
        }

        image.Resize(144, 108, Image.Interpolation.Bilinear);
        return image;
    }

    // --- Shared UI pieces ----------------------------------------------------------------------

    private Control _ui = null!;
    private Control? _menu;
    private bool _menuOpen;
    private Action? _menuClosed;
    private readonly Dictionary<int, (Texture2D Texture, Vector2 Origin)?> _uiTextures = new();
    private Image? _menuThumbnail;

    /// <summary>The first picture of an Interface.spm animation and its offset from the anchor.</summary>
    private (Texture2D Texture, Vector2 Origin)? UiTexture(int animation)
    {
        if (animation < 0 || _game == null)
        {
            return null;
        }

        if (_uiTextures.TryGetValue(animation, out var cached))
        {
            return cached;
        }

        (Texture2D, Vector2)? result = null;
        var frames = _game.InterfaceAnimation(animation);
        if (frames.Count > 0)
        {
            var pattern = _game.InterfacePattern(frames[0].Pattern);
            if (pattern != null)
            {
                result = (ImageTexture.CreateFromImage(pattern.Value.Image), pattern.Value.Origin);
            }
        }

        _uiTextures[animation] = result;
        return result;
    }

    /// <summary>A picture from Interface.spm placed with its anchor at position.</summary>
    private TextureRect UiPicture(Control parent, int animation, Vector2 position)
    {
        var rect = new TextureRect { MouseFilter = MouseFilterEnum.Ignore, StretchMode = TextureRect.StretchModeEnum.Keep };
        var texture = UiTexture(animation);
        if (texture != null)
        {
            rect.Texture = texture.Value.Texture;
            rect.Position = position + texture.Value.Origin;
            rect.Size = texture.Value.Texture.GetSize();
        }
        else
        {
            rect.Position = position;
        }

        parent.AddChild(rect);
        return rect;
    }

    /// <summary>A clickable Interface.spm picture; brighter under the mouse.</summary>
    private TextureRect UiButton(Control parent, int animation, Vector2 position, Action onPress, string tooltip = "")
    {
        TextureRect button = UiPicture(parent, animation, position);
        // Pass, not Stop: a left click is taken here, anything else (a right click to close
        // the menu or a confirm box, the wheel to scroll a list) goes on to what it sits on.
        button.MouseFilter = MouseFilterEnum.Pass;
        button.TooltipText = tooltip;
        button.MouseEntered += () => button.SelfModulate = new Color(1.35f, 1.35f, 1.35f);
        button.MouseExited += () => button.SelfModulate = Colors.White;
        button.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
            {
                button.AcceptEvent();
                onPress();
            }
        };
        return button;
    }

    /// <summary>A button from a button.dat row, relative to origin (its panel's corner).</summary>
    private TextureRect RowButton(Control parent, int row, Vector2 origin, Action onPress, bool alternate = false)
    {
        object[] data = ButtonRow(row);
        int animation = alternate && (int)data[4] >= 0 ? (int)data[4] : (int)data[3];
        return UiButton(parent, animation, origin + new Vector2((int)data[0], (int)data[1]), onPress, (string)data[6]);
    }

    private object[] ButtonRow(int row)
    {
        if (_a1Game)
        {
            row = row >= A1ConfigRow ? row - A1ConfigRow : SRowToA1(row);
        }

        DatTable? table = _game?.Buttons;
        return table != null && row >= 0 && row < table.Rows.Count
            ? table.Rows[row]
            : new object[] { 0, 0, -1, -1, -1, -1, "" };
    }

    private Label UiLabel(Control parent, string text, Vector2 position, int size = 16, Vector2? box = null)
    {
        var label = new Label
        {
            Text = text,
            Position = position,
            MouseFilter = MouseFilterEnum.Ignore,
            ClipText = box != null,
        };
        if (box != null)
        {
            label.Size = box.Value;
        }

        label.AddThemeFontOverride("font", _originalGame && _originalFont != null ? _originalFont : _font);
        label.AddThemeFontSizeOverride("font_size", size);
        label.AddThemeColorOverride("font_color", Colors.White);
        label.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, 0.85f));
        label.AddThemeConstantOverride("shadow_offset_x", 1);
        label.AddThemeConstantOverride("shadow_offset_y", 1);
        parent.AddChild(label);
        return label;
    }

    /// <summary>Opens a full-screen menu; while it is open the script waits.</summary>
    private Control OpenMenu(Action? onClosed, bool dim = true)
    {
        CloseMenuNode();
        _menuThumbnail ??= TakeThumbnail();
        var menu = new Control { Size = Screen, MouseFilter = MouseFilterEnum.Stop, ZIndex = 500 };
        if (dim)
        {
            // The original's CMenuBG: the screen under a half-transparent fill (alpha 128).
            Color dimColour = _originalGame ? new Color(0, 0, 0, 0.5f) : new Color(0.02f, 0.05f, 0.12f, 0.82f);
            menu.AddChild(new ColorRect { Size = Screen, Color = dimColour, MouseFilter = MouseFilterEnum.Ignore });
            if (_originalGame && _game?.LoadImage("Interlace.png") is Image interlace)
            {
                // ... with Interlace.png (scan lines) tiled over it.
                menu.AddChild(new TextureRect
                {
                    Texture = ImageTexture.CreateFromImage(interlace),
                    Size = Screen,
                    StretchMode = TextureRect.StretchModeEnum.Tile,
                    MouseFilter = MouseFilterEnum.Ignore,
                });
            }
        }

        menu.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Right })
            {
                menu.AcceptEvent();
                CloseMenu();
            }
        };
        _ui.AddChild(menu);
        _menu = menu;
        _menuOpen = true;
        _menuClosed = onClosed;
        HideGameUi(true);
        return menu;
    }

    private void CloseMenuNode()
    {
        if (_menu != null && IsInstanceValid(_menu))
        {
            _menu.QueueFree();
        }

        _menu = null;
    }

    /// <summary>Closes the open menu and runs what was waiting on it.</summary>
    private void HideGameUi(bool hide)
    {
        _window.Visible = !hide && _waitingClick && !_windowHidden;
        _messageText.Visible = _window.Visible;
        _nameText.Visible = _window.Visible && _nameText.Text.Length > 0;
        _clickIcon.Visible = _window.Visible;
        _quickBar.Visible = !hide;
    }

    private void CloseMenu()
    {
        CloseMenuNode();
        _menuOpen = false;
        HideGameUi(false);
        _menuThumbnail = null;
        Action? closed = _menuClosed;
        _menuClosed = null;
        closed?.Invoke();
    }

    private void CloseAllMenus()
    {
        CloseMenuNode();
        _menuOpen = false;
        if (_quickBar != null)
        {
            _quickBar.Visible = true;
        }
        _menuThumbnail = null;
        _menuClosed = null;
    }

    /// <summary>The system bar (title / quit / close), bottom right as in System.dat (x 505).</summary>
    private void AddSystemBar(Control menu, bool allowTitle = true)
    {
        var bar = new Control { Position = new Vector2(505, 570), MouseFilter = MouseFilterEnum.Ignore };
        menu.AddChild(bar);
        UiPicture(bar, UiAnim(48), Vector2.Zero);
        if (allowTitle)
        {
            RowButton(bar, UiRow(37), Vector2.Zero, () => Confirm(26, ReturnToTitle));
        }

        RowButton(bar, UiRow(38), Vector2.Zero, () => Confirm(27, QuitGame));
        RowButton(bar, UiRow(39), Vector2.Zero, CloseMenu);
    }

    // Confirmation kinds, in the order of the config rows 137-160 (two rows each: ask / don't ask).
    private const int AskSave = 0, AskLoad = 1, AskQuickSave = 2, AskQuickLoad = 3, AskMove = 4, AskDelete = 5,
        AskDefault = 6, AskPreviousChoice = 7, AskNextChoice = 8, AskQuickJump = 9, AskTitle = 10, AskQuit = 11,
        AskBacklogJump = 12; // not in either game: going back to a backlog line

    private const string RewindWindowArt = "res://assets/ui/og_checkwindow_rewind.png";

    /// <summary>The "don't ask" setting of the backlog jump: a key of its own in both games.</summary>
    private const int ConfigAskBacklogJump = 900002;

    private static int AskKindOf(int windowAnimation) => windowAnimation switch
    {
        18 => AskSave,
        19 => AskLoad,
        20 => AskMove,
        21 => AskDelete,
        22 => AskDefault,
        23 => AskPreviousChoice,
        24 => AskNextChoice,
        25 => AskQuickJump,
        26 => AskTitle,
        27 => AskQuit,
        _ => -1,
    };

    private bool ShouldAsk(int kind) => kind < 0 ||
        (kind == AskBacklogJump
            ? _system.Config.GetValueOrDefault(ConfigAskBacklogJump) == 0
            : ConfigValue(137 + kind * 2, 137 + kind * 2) == 137 + kind * 2);

    /// <summary>
    /// A yes / no box over the current screen, laid out as the original: CheckWindow picture
    /// (animations 18-27) at System.dat F342/F343 (185, 245), Yes / No / "do not ask next time"
    /// from button.dat rows 85-87. Skipped when the matching config row says not to ask.
    /// </summary>
    private void Confirm(int windowAnimation, Action onYes, int kind = -2)
    {
        if (kind == -2)
        {
            kind = AskKindOf(windowAnimation);
        }

        if (!ShouldAsk(kind))
        {
            onYes();
            return;
        }

        var box = new Control { Size = Screen, MouseFilter = MouseFilterEnum.Stop, ZIndex = 900 };
        _ui.AddChild(box);
        var origin = new Vector2(SystemInt(UiField(342), 185), SystemInt(UiField(343), 245));
        TextureRect window = UiPicture(box, UiAnim(windowAnimation), origin);
        if (_originalGame && kind == AskBacklogJump && ResourceLoader.Exists(RewindWindowArt) &&
            GD.Load<Texture2D>(RewindWindowArt) is Texture2D rewind)
        {
            // Not in the original: its "Okay?" window retitled "Rewind to this point?" with
            // letters taken from its other windows (w from two v's).
            window.Texture = rewind;
        }
        bool dontAsk = false;

        RowButton(box, UiRow(85), origin, () =>
        {
            box.QueueFree();
            if (dontAsk && kind == AskBacklogJump)
            {
                _system.Config[ConfigAskBacklogJump] = 1;
                MarkSystemDirty();
            }
            else if (dontAsk && kind >= 0)
            {
                SetConfig(137 + kind * 2, 138 + kind * 2);
            }

            onYes();
        });
        RowButton(box, UiRow(86), origin, () => box.QueueFree());

        if (kind >= 0)
        {
            // Check button: 181 off / 180 on, with the cursor strip (182) under the mouse.
            object[] check = ButtonRow(UiRow(87));
            var at = origin + new Vector2((int)check[0], (int)check[1]);
            TextureRect cursor = UiPicture(box, (int)check[5], at);
            cursor.Visible = false;
            TextureRect mark = UiPicture(box, (int)check[4], at);
            // The cursor strip is hidden until hovered, so a transparent control over its area
            // takes the mouse.
            var hit = new Control { Position = cursor.Position, Size = cursor.Size, MouseFilter = MouseFilterEnum.Stop };
            box.AddChild(hit);
            hit.MouseEntered += () => cursor.Visible = true;
            hit.MouseExited += () => cursor.Visible = false;
            hit.GuiInput += @event =>
            {
                if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
                {
                    hit.AcceptEvent();
                    dontAsk = !dontAsk;
                    var texture = UiTexture(dontAsk ? (int)check[3] : (int)check[4]);
                    if (texture != null)
                    {
                        mark.Texture = texture.Value.Texture;
                    }
                }
            };
        }

        box.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Right })
            {
                box.AcceptEvent();
                box.QueueFree();
            }
        };
    }

    private int SystemInt(int field, int fallback)
    {
        DatTable? table = _game?.SystemTable;
        return table != null && table.Rows.Count > 0 && field < table.Rows[0].Length && table.Rows[0][field] is int value
            ? value
            : fallback;
    }

    private void ReturnToTitle()
    {
        CloseAllMenus();
        SetAutoMode(false);
        SetSkipMode(false);
        _extraMode = 0;
        SaveSystemData();
        Callable.From(() => LoadScript("System.bin", TitleLabel)).CallDeferred();
    }

    private void QuitGame()
    {
        SaveSystemData();
        if (InGameWindow)
        {
            // Started from the launcher: close this game's window, back to the launcher.
            GetWindow().QueueFree();
            return;
        }

        GetTree().Quit();
    }

    // --- In-game bars ----------------------------------------------------------------------------

    private Control _controlBar = null!;
    private Control _modeBar = null!;
    private bool _barLocked;
    private TextureRect? _lockButton;

    private void BuildBars()
    {
        _ui = new Control { Size = Screen, MouseFilter = MouseFilterEnum.Ignore, ZIndex = 3000 };
        _stage.AddChild(_ui);

        // Control bar: System.dat F377/F378 (animation 46 at x 195), resting below the
        // bottom edge and sliding up when the mouse comes near; buttons are button.dat 3-13.
        _controlBar = new Control { Position = new Vector2(195, 600), MouseFilter = MouseFilterEnum.Ignore, Visible = false };
        _ui.AddChild(_controlBar);
        UiPicture(_controlBar, UiAnim(46), Vector2.Zero);
        _lockButton = RowButton(_controlBar, 3, Vector2.Zero, () =>
        {
            _barLocked = !_barLocked;
            var texture = UiTexture((int)ButtonRow(3)[_barLocked ? 4 : 3]);
            if (_lockButton != null && texture != null)
            {
                _lockButton.Texture = texture.Value.Texture;
            }
        });
        RowButton(_controlBar, 4, Vector2.Zero, () => SetMessageHidden(true));
        RowButton(_controlBar, 5, Vector2.Zero, () =>
        {
            if (_lastVoice.Length > 0)
            {
                PlayVoice(_lastVoice);
            }
        });
        RowButton(_controlBar, 6, Vector2.Zero, JumpToPreviousChoice);
        RowButton(_controlBar, 7, Vector2.Zero, OpenBacklog);
        RowButton(_controlBar, 8, Vector2.Zero, () => SetAutoMode(!_autoMode));
        RowButton(_controlBar, 9, Vector2.Zero, () => SetSkipMode(!_skipMode));
        RowButton(_controlBar, 10, Vector2.Zero, () =>
        {
            _skipToChoice = true;
            SetSkipMode(true);
        });
        RowButton(_controlBar, 11, Vector2.Zero, () => OpenSaveLoad(true, null));
        RowButton(_controlBar, 12, Vector2.Zero, () => OpenSaveLoad(false, null));
        RowButton(_controlBar, 13, Vector2.Zero, () => OpenConfig(null));

        BuildQuickBar();

        // Auto / skip bar: F382-F385 (animations 49 / 50 at x 430), shown while the mode runs.
        _modeBar = new Control { Position = new Vector2(430, 570), MouseFilter = MouseFilterEnum.Ignore, Visible = false };
        _ui.AddChild(_modeBar);
    }

    // --- Quick save bar ------------------------------------------------------------------------
    //
    // SaveBar (animation 47, 30x600) on the right edge, out of sight until the mouse comes
    // near: button.dat 14 / 35 scroll, 15-24 are ten quick slots, 36 locks it. Left click
    // saves to a slot, right click loads it (both ask first). Quick slots are saved as
    // slots 200-239.

    private Control _quickBar = null!;
    private int _quickScroll;
    private bool _quickLocked;

    private void BuildQuickBar()
    {
        _quickBar = new Control { Position = new Vector2(802, 0), MouseFilter = MouseFilterEnum.Ignore };
        _ui.AddChild(_quickBar);
        RefreshQuickBar();
    }

    private void RefreshQuickBar()
    {
        foreach (Node child in _quickBar.GetChildren())
        {
            child.QueueFree();
        }

        UiPicture(_quickBar, UiAnim(47), Vector2.Zero);
        RowButton(_quickBar, 14, Vector2.Zero, () =>
        {
            _quickScroll = Math.Max(0, _quickScroll - 10);
            RefreshQuickBar();
        });
        RowButton(_quickBar, UiRow(35), Vector2.Zero, () =>
        {
            _quickScroll = Math.Min(30, _quickScroll + 10);
            RefreshQuickBar();
        });
        RowButton(_quickBar, UiRow(36), Vector2.Zero, () =>
        {
            _quickLocked = !_quickLocked;
            RefreshQuickBar();
        }, alternate: _quickLocked);
        int newest = NewestSlot(200, 240);
        for (int i = 0; i < 10; i++)
        {
            int slot = 200 + _quickScroll + i;
            object[] row = ButtonRow(15 + i);
            var at = new Vector2((int)row[0], (int)row[1]);
            bool used = FileAccess.FileExists(SlotPath(slot, "json"));
            var cell = new Control { Position = at, Size = new Vector2(30, 50), MouseFilter = MouseFilterEnum.Stop };
            _quickBar.AddChild(cell);

            // The cell is the left end of the slot's SaveMenu strip (56, marked 57): its small
            // number box shows while the rest of the strip is past the screen edge.
            TextureRect box = QuickBox(cell, false);

            // Slot number in the save-number digits (animations 58-67), centred in the cell.
            var number = new Control { MouseFilter = MouseFilterEnum.Ignore };
            cell.AddChild(number);
            string digits = (slot - 199).ToString();
            float x = 15 - (digits.Length - 1) * 4.5f;
            foreach (char digit in digits)
            {
                UiPicture(number, UiAnim(58 + (digit - '0')), new Vector2(x, 25));
                x += 9;
            }

            number.Modulate = used ? Colors.White : new Color(1, 1, 1, 0.4f);
            if (slot == newest)
            {
                UiPicture(cell, UiAnim(80), new Vector2(15, 25));
            }

            cell.MouseEntered += () =>
            {
                box.Texture = QuickBoxTexture(true);
                number.Modulate = new Color(1.4f, 1.4f, 1.4f);
                ShowQuickInfo(slot, at.Y);
            };
            cell.MouseExited += () =>
            {
                box.Texture = QuickBoxTexture(false);
                number.Modulate = used ? Colors.White : new Color(1, 1, 1, 0.4f);
                HideQuickInfo();
            };
            cell.GuiInput += @event =>
            {
                if (@event is not InputEventMouseButton { Pressed: true } click)
                {
                    return;
                }

                cell.AcceptEvent();
                if (click.ButtonIndex == MouseButton.Left && CanSave)
                {
                    Image? thumbnail = TakeThumbnail();
                    Confirm(18, () =>
                    {
                        WriteSlot(slot, thumbnail);
                        RefreshQuickBar();
                    }, AskQuickSave);
                }
                else if (click.ButtonIndex == MouseButton.Right && ReadSlot(slot) is SaveData data)
                {
                    Confirm(19, () =>
                    {
                        HideQuickInfo();
                        RestoreSave(data);
                    }, AskQuickLoad);
                }
            };
        }
    }

    private readonly Dictionary<bool, AtlasTexture?> _quickBoxes = new();

    /// <summary>The left 30 x 50 of the SaveMenu strip picture (normal or marked), added to parent.</summary>
    private TextureRect QuickBox(Control parent, bool marked)
    {
        var rect = new TextureRect { Texture = QuickBoxTexture(marked), MouseFilter = MouseFilterEnum.Ignore, StretchMode = TextureRect.StretchModeEnum.Keep };
        parent.AddChild(rect);
        return rect;
    }

    private AtlasTexture? QuickBoxTexture(bool marked)
    {
        if (!_quickBoxes.TryGetValue(marked, out AtlasTexture? atlas))
        {
            var strip = UiTexture(UiAnim(marked ? 57 : 56));
            atlas = strip == null ? null : new AtlasTexture
            {
                Atlas = strip.Value.Texture,
                Region = new Rect2(0, 0, 30, Math.Min(50, strip.Value.Texture.GetHeight())),
            };
            _quickBoxes[marked] = atlas;
        }

        return atlas;
    }

    private Control? _quickInfo;

    /// <summary>
    /// The slot preview beside the bar while the mouse is over a quick slot: the save-info frame
    /// (animation 83) round the 144x108 thumbnail, or the no-data picture (81), then the date
    /// and the line that was showing.
    /// </summary>
    private void ShowQuickInfo(int slot, float y)
    {
        HideQuickInfo();
        SaveData? data = ReadSlot(slot);
        var info = new Control { MouseFilter = MouseFilterEnum.Ignore, Position = new Vector2(-166, Mathf.Clamp(y - 30, 4, 600 - 175)) };
        _quickBar.AddChild(info);
        info.AddChild(new ColorRect { Size = new Vector2(160, 168), Position = new Vector2(-8, -8), Color = new Color(0.02f, 0.06f, 0.16f, 0.85f), MouseFilter = MouseFilterEnum.Ignore });
        Image? thumbnail = data != null ? SlotThumbnail(slot) : null;
        if (thumbnail != null)
        {
            thumbnail.Resize(144, 108, Image.Interpolation.Bilinear);
            info.AddChild(new TextureRect
            {
                Texture = ImageTexture.CreateFromImage(thumbnail),
                Size = new Vector2(144, 108),
                MouseFilter = MouseFilterEnum.Ignore,
            });
        }
        else
        {
            UiPicture(info, UiAnim(81), Vector2.Zero);
        }

        UiPicture(info, UiAnim(83), Vector2.Zero);
        UiLabel(info, $"QUICK {slot - 199:00}", new Vector2(0, 112), 12);
        if (data != null)
        {
            UiLabel(info, data.Date, new Vector2(0, 128), 12, new Vector2(144, 16));
            UiLabel(info, data.Text, new Vector2(0, 144), 11, new Vector2(144, 16));
        }

        _quickInfo = info;
    }

    private void HideQuickInfo()
    {
        if (_quickInfo != null && IsInstanceValid(_quickInfo))
        {
            _quickInfo.QueueFree();
        }

        _quickInfo = null;
    }

    /// <summary>The most recently written slot in [first, end), or -1.</summary>
    private static int NewestSlot(int first, int end)
    {
        int newest = -1;
        ulong time = 0;
        for (int slot = first; slot < end; slot++)
        {
            string path = SlotPath(slot, "json");
            if (FileAccess.FileExists(path))
            {
                ulong modified = FileAccess.GetModifiedTime(path);
                if (modified >= time)
                {
                    time = modified;
                    newest = slot;
                }
            }
        }

        return newest;
    }

    private void UpdateQuickBar(double delta)
    {
        bool inGame = _vm != null && !IsSystemScript(_vm.ScriptName) && !_menuOpen;
        _quickBar.Visible = inGame;
        if (!inGame)
        {
            return;
        }

        Vector2 mouse = _stage.GetLocalMousePosition();
        bool near = mouse.X > 760 && mouse.X < 815 && mouse.Y >= 0 && mouse.Y < 600;
        float target = _quickLocked || near ? 770 : 802;
        _quickBar.Position = new Vector2(Mathf.MoveToward(_quickBar.Position.X, target, (float)delta * 300), 0);
    }

    // --- Previous choice -------------------------------------------------------------------
    //
    // The state at each choice is kept (in memory, last 20); "previous choice" on the
    // control bar goes back to the most recent one, asking first (CheckWindow06).

    private readonly List<SaveData> _choicePoints = new();

    private SaveData? _lastMessagePoint;
    private bool _restoring;

    /// <summary>Called by ShowMessage (during its CALL): a point that resumes just after it.</summary>
    private void RememberMessagePoint()
    {
        if (_restoring || _vm == null || _vm.InFunction || IsSystemScript(_vm.ScriptName))
        {
            return;
        }

        _lastMessagePoint = CaptureSave(ipAdjust: 1);
    }

    /// <summary>Called when choices appear: the last message before them becomes a choice point.</summary>
    private void RememberChoicePoint()
    {
        if (_lastMessagePoint == null || (_choicePoints.Count > 0 && ReferenceEquals(_choicePoints[^1], _lastMessagePoint)))
        {
            return;
        }

        _choicePoints.Add(_lastMessagePoint);
        if (_choicePoints.Count > 20)
        {
            _choicePoints.RemoveAt(0);
        }
    }

    private void JumpToPreviousChoice()
    {
        if (_choicePoints.Count == 0)
        {
            Log("No earlier choice to go back to.");
            return;
        }

        SaveData point = _choicePoints[^1];
        Confirm(23, () =>
        {
            _choicePoints.RemoveAt(_choicePoints.Count - 1);
            RestoreSave(point);
        });
    }

    private void RefreshModeBars()
    {
        if (_modeBar == null)
        {
            return;
        }

        foreach (Node child in _modeBar.GetChildren())
        {
            child.QueueFree();
        }

        _modeBar.Visible = _autoMode || _skipMode;
        if (!_modeBar.Visible)
        {
            return;
        }

        UiPicture(_modeBar, UiAnim(_autoMode ? 49 : 50), Vector2.Zero);
        RowButton(_modeBar, UiRow(_autoMode ? 41 : 44), Vector2.Zero, () =>
        {
            SetAutoMode(false);
            SetSkipMode(false);
        });
        Slider(_modeBar, UiRow(_autoMode ? 42 : 45), Vector2.Zero, _autoMode ? RowAutoSpeed : RowSkipSpeed, _autoMode ? 50 : 80);
    }

    private void UpdateBars(double delta)
    {
        UpdateQuickBar(delta);
        bool inGame = _vm != null && !IsSystemScript(_vm.ScriptName) && !_menuOpen && _choiceBox.Visible == false;
        _controlBar.Visible = inGame;
        if (!inGame)
        {
            return;
        }

        Vector2 mouse = _stage.GetLocalMousePosition();
        bool near = mouse.Y > 555 && mouse.Y < 610 && mouse.X > 180 && mouse.X < 815;
        float target = _barLocked || near ? 570 : 602;
        Vector2 position = _controlBar.Position;
        position.Y = Mathf.MoveToward(position.Y, target, (float)delta * 300);
        _controlBar.Position = position;
    }

    private void SetMessageHidden(bool hidden)
    {
        _windowHidden = hidden;
        if (hidden)
        {
            _window.Visible = false;
            _messageText.Visible = false;
            _nameText.Visible = false;
            _clickIcon.Visible = false;
        }
        else if (_waitingClick)
        {
            SetWindowVisible(true);
            _clickIcon.Visible = true;
        }
    }

    /// <summary>A button.dat slider: knob (253) on a track of the row's width, arrows 254/255.</summary>
    private void Slider(Control parent, int row, Vector2 origin, int configRow, int fallback)
    {
        object[] data = ButtonRow(row);
        Vector2 start = origin + new Vector2((int)data[0], (int)data[1]);
        int width = Math.Max((int)data[2], 20);
        var track = new Control
        {
            Position = start + new Vector2(0, -10),
            Size = new Vector2(width, 20),
            MouseFilter = MouseFilterEnum.Stop,
            TooltipText = (string)data[6],
        };
        parent.AddChild(track);
        TextureRect knob = UiPicture(parent, UiAnim(253), start);
        Vector2 knobOrigin = knob.Position - start;

        void Place()
        {
            knob.Position = start + knobOrigin + new Vector2(width * ConfigValue(configRow, fallback) / 100f, 0);
        }

        void SetFrom(float x)
        {
            SetConfig(configRow, (int)Mathf.Clamp(Mathf.Round(x / width * 100), 0, 100));
            Place();
        }

        track.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click)
            {
                track.AcceptEvent();
                SetFrom(click.Position.X);
            }
            else if (@event is InputEventMouseMotion { ButtonMask: MouseButtonMask.Left } drag)
            {
                track.AcceptEvent();
                SetFrom(drag.Position.X);
            }
        };
        UiButton(parent, UiAnim(254), start + new Vector2(-16, 0), () =>
        {
            SetConfig(configRow, Math.Max(0, ConfigValue(configRow, fallback) - 5));
            Place();
        });
        UiButton(parent, UiAnim(255), start + new Vector2(width + 16, 0), () =>
        {
            SetConfig(configRow, Math.Min(100, ConfigValue(configRow, fallback) + 5));
            Place();
        });
        Place();
    }

    // --- Save / load ---------------------------------------------------------------------------
    //
    // Title bar (88 / 89), tab bar (51) with button.dat 56-60 (slots 1-, 25-, 50-, 75-,
    // auto) and 62 (delete), a list of SaveMenu rows (56, 770x50), and the system bar.
    // The placing of things inside a row is by eye.

    private int _saveTab;
    private int _saveScroll;
    private bool _deleteMode;

    private void OpenSaveLoad(bool save, Action? onClosed)
    {
        if (save && !CanSave)
        {
            Log("Saving works while a message is waiting for a click.");
            return;
        }

        if (_originalGame)
        {
            OpenOriginalSaveLoad(save, onClosed);
            return;
        }

        Control menu = OpenMenu(onClosed);
        UiPicture(menu, save ? 88 : 89, new Vector2(10, 5));
        var tabs = new Control { Position = new Vector2(10, 535), MouseFilter = MouseFilterEnum.Ignore };
        menu.AddChild(tabs);
        UiPicture(tabs, 51, Vector2.Zero);
        for (int i = 0; i < 5; i++)
        {
            int tab = i;
            RowButton(tabs, 56 + i, Vector2.Zero, () =>
            {
                _saveTab = tab;
                _saveScroll = 0;
                OpenSaveLoad(save, onClosed);
            }, alternate: false);
        }

        if (!save)
        {
            RowButton(tabs, 62, Vector2.Zero, () =>
            {
                _deleteMode = !_deleteMode;
                OpenSaveLoad(save, onClosed);
            }, alternate: !_deleteMode);
        }

        int first = _saveTab < 4 ? _saveTab * 25 : 100;
        int count = _saveTab < 4 ? 25 : 10;
        for (int row = 0; row < 10; row++)
        {
            int index = _saveScroll + row;
            if (index >= count)
            {
                break;
            }

            int slot = first + index;
            AddSaveRow(menu, save, slot, new Vector2(15, 45 + row * 49), onClosed);
        }

        UiButton(menu, 128, new Vector2(770, 45), () =>
        {
            _saveScroll = Math.Max(0, _saveScroll - 5);
            OpenSaveLoad(save, onClosed);
        });
        UiButton(menu, 129, new Vector2(770, 490), () =>
        {
            _saveScroll = Math.Min(Math.Max(0, count - 10), _saveScroll + 5);
            OpenSaveLoad(save, onClosed);
        });
        AddSystemBar(menu);
    }

    private void AddSaveRow(Control menu, bool save, int slot, Vector2 position, Action? onClosed)
    {
        SaveData? data = ReadSlot(slot);
        TextureRect row = UiButton(menu, 56, position, () =>
        {
            if (_deleteMode && data != null)
            {
                Confirm(21, () =>
                {
                    DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath(SlotPath(slot, "json")));
                    DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath(SlotPath(slot, "png")));
                    OpenSaveLoad(save, onClosed);
                });
            }
            else if (save)
            {
                Image? thumbnail = _menuThumbnail;
                void Write()
                {
                    WriteSlot(slot, thumbnail);
                    OpenSaveLoad(true, onClosed);
                }

                if (data != null)
                {
                    Confirm(18, Write);
                }
                else
                {
                    Write();
                }
            }
            else if (data != null)
            {
                Confirm(19, () =>
                {
                    _menuClosed = null;
                    RestoreSave(data);
                });
            }
        });

        string number = slot >= 100 ? $"AUTO {slot - 99:00}" : $"No.{slot + 1:000}";
        UiLabel(menu, number, position + new Vector2(14, 16), 14);
        Image? thumbnail = data != null ? SlotThumbnail(slot) : null;
        Vector2 thumbAt = position + new Vector2(110, 7);
        if (thumbnail != null)
        {
            thumbnail.Resize(48, 36, Image.Interpolation.Bilinear);
            menu.AddChild(new TextureRect
            {
                Texture = ImageTexture.CreateFromImage(thumbnail),
                Position = thumbAt,
                MouseFilter = MouseFilterEnum.Ignore,
            });
        }

        UiPicture(menu, 82, thumbAt);
        if (data != null)
        {
            UiLabel(menu, data.Date, position + new Vector2(175, 5), 13);
            string preview = (data.Name.Length > 0 ? $"【{data.Name}】" : "") + data.Text.Replace("\n", " ");
            UiLabel(menu, preview, position + new Vector2(175, 23), 14, new Vector2(570, 20));
        }
        else
        {
            UiLabel(menu, "NO DATA", position + new Vector2(175, 14), 14);
        }

        if (_deleteMode)
        {
            row.Modulate = new Color(1, 0.8f, 0.8f);
        }
    }

    // --- Config ----------------------------------------------------------------------------------
    //
    // Title bar (90), tab bar (52) with button.dat 64-67 (system / message / sound / keys)
    // and 68 (defaults). Each tab is one tall ConfigMenu picture (84-87) scrolled under a
    // viewport, with its options from button.dat placed on it:
    //   system 88-166, message 167-210 and 261-308, sound 211-221 and 309-384, keys 222-260.
    // Options in one row of a tab form a radio group (ON picture = column 3, OFF = 4),
    // rows using pictures 250 / 251 are check boxes, and rows with a width are sliders.

    private int _configTab;
    private float _configScroll;

    private static readonly (int First, int Last)[][] ConfigRows =
    {
        new[] { (88, 166) },
        new[] { (167, 210), (261, 308) },
        new[] { (211, 221), (309, 384) }, // 385-460 are the same buttons as "???" (not used here)
        new[] { (222, 260) },
    };

    private void OpenConfig(Action? onClosed)
    {
        if (_originalGame)
        {
            OpenOriginalConfig(onClosed);
            return;
        }

        Control menu = OpenMenu(onClosed);
        UiPicture(menu, 90, new Vector2(10, 5));
        var tabs = new Control { Position = new Vector2(390, 5), MouseFilter = MouseFilterEnum.Ignore };
        menu.AddChild(tabs);
        UiPicture(tabs, 52, Vector2.Zero);
        for (int i = 0; i < 4; i++)
        {
            int tab = i;
            RowButton(tabs, 64 + i, Vector2.Zero, () =>
            {
                _configTab = tab;
                _configScroll = 0;
                OpenConfig(onClosed);
            });
        }

        RowButton(tabs, 68, Vector2.Zero, () => Confirm(22, () =>
        {
            _system.Config.Clear();
            MarkSystemDirty();
            ApplyConfig();
            OpenConfig(onClosed);
        }));

        var view = new Control { Position = new Vector2(15, 40), Size = new Vector2(770, 525), ClipContents = true, MouseFilter = MouseFilterEnum.Pass };
        menu.AddChild(view);
        var page = new Control { MouseFilter = MouseFilterEnum.Ignore };
        view.AddChild(page);
        TextureRect background = UiPicture(page, 84 + _configTab, Vector2.Zero);
        float height = background.Texture?.GetHeight() ?? 525;
        if (_configTab == 1)
        {
            // Not in the original: text size buttons on the Font Type row.
            AddTextSizeRowS(page, () => OpenConfig(onClosed));
        }

        if (_configTab == 0 && !_a1Game)
        {
            // Not in the original: a Language row under Display (see ScenePlayer.Language.cs).
            AddLanguageRow(page);
        }

        page.Position = new Vector2(0, -_configScroll);

        var groups = new Dictionary<int, List<int>>();
        foreach (var (first, last) in _a1Game ? A1ConfigRanges[_configTab] : ConfigRows[_configTab])
        {
            for (int at = first; at <= last; at++)
            {
                // A-1: its own rows, as Majikoi S's row where it has the same option (so the
                // game reads it as usual), else as one of its own (A1ConfigRow + row).
                int row = _a1Game ? A1PortRow(at) : at;
                object[] data = ButtonRow(row);
                if ((int)data[3] < 0 && (int)data[5] < 0)
                {
                    continue;
                }

                if ((int)data[3] < 0 && (int)data[5] >= 0 && row >= RowKeyA && row <= RowConfigKey)
                {
                    AddKeySlot(page, row, () => OpenConfig(onClosed));
                    continue;
                }

                if (_a1Game ? at >= A1VoiceFirst && at <= A1VoiceLast : row >= 309 && row <= 384)
                {
                    AddToggle(page, row);
                }
                else if ((int)data[2] > 0)
                {
                    Slider(page, row, Vector2.Zero, row, ColorSliderDefault(row) ?? (row is RowAutoSpeed ? 50 : row is RowSkipSpeed ? 80 : row is RowTextSpeed ? 70 : 100));
                }
                else if ((int)data[3] == UiAnim(250))
                {
                    AddCheckBox(page, row);
                }
                else if ((int)data[4] >= 0)
                {
                    int key = (int)data[1] * 10000 + _configTab;
                    if (!groups.TryGetValue(key, out List<int>? group))
                    {
                        group = new List<int>();
                        groups[key] = group;
                    }

                    group.Add(row);
                }
                else if ((int)data[3] >= 0 && !AddColorReset(page, row, data, () => OpenConfig(onClosed)))
                {
                    UiPicture(page, (int)data[3], new Vector2((int)data[0], (int)data[1])).TooltipText = (string)data[6];
                }
            }
        }

        foreach (List<int> group in groups.Values)
        {
            AddRadioGroup(page, group, () => OpenConfig(onClosed));
        }

        if (_configTab == 1)
        {
            AddColorNames(page);
        }

        if (_configTab == 0 && _a1Game)
        {
            // A-1's page has no free band under Display: one is made (see ScenePlayer.Language.cs).
            height += AddA1LanguageRow(page, background);
        }

        view.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true } wheel &&
                wheel.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown)
            {
                view.AcceptEvent();
                float step = wheel.ButtonIndex == MouseButton.WheelUp ? -60 : 60;
                _configScroll = Mathf.Clamp(_configScroll + step, 0, Math.Max(0, height - 525));
                page.Position = new Vector2(0, -_configScroll);
            }
        };
        AddSystemBar(menu);
    }

    private void AddCheckBox(Control page, int row)
    {
        object[] data = ButtonRow(row);
        var at = new Vector2((int)data[0], (int)data[1]);
        int fallback = row == RowAllOtherColor ? 0 : 1; // "one colour for all text" starts off
        bool on = ConfigValue(row, fallback) != 0;
        TextureRect box = UiButton(page, UiAnim(on ? 250 : 251), at, () => { }, (string)data[6]);
        box.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
            {
                bool now = ConfigValue(row, fallback) == 0;
                SetConfig(row, now ? 1 : 0);
                var texture = UiTexture(UiAnim(now ? 250 : 251));
                if (texture != null)
                {
                    box.Texture = texture.Value.Texture;
                }
            }
        };
    }

    /// <summary>A single on / off picture button (column 3 = on, column 4 = off), default on.</summary>
    private void AddToggle(Control page, int row)
    {
        object[] data = ButtonRow(row);
        var at = new Vector2((int)data[0], (int)data[1]);
        TextureRect button = UiButton(page, ConfigValue(row, 1) != 0 ? (int)data[3] : (int)data[4], at, () => { }, (string)data[6]);
        button.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
            {
                bool now = ConfigValue(row, 1) == 0;
                SetConfig(row, now ? 1 : 0);
                var texture = UiTexture(now ? (int)data[3] : (int)data[4]);
                if (texture != null)
                {
                    button.Texture = texture.Value.Texture;
                }
            }
        };
    }

    /// <summary>Whether the config lets this voice play (sound tab, button.dat 309 + char.dat button).</summary>
    private bool VoiceAllowed(string voice)
    {
        if (_originalGame)
        {
            return OriginalVoiceAllowed(voice);
        }

        int button = _game?.VoiceButton(voice) ?? -1;
        if (_a1Game)
        {
            return button < 0 || ConfigValue(A1ConfigRow + A1VoiceFirst + button, 1) != 0;
        }

        return button < 0 || ConfigValue(309 + button, 1) != 0;
    }

    private void AddRadioGroup(Control page, List<int> group, Action refresh)
    {
        int chosen = RadioValue(group[0]);
        if (!group.Contains(chosen))
        {
            chosen = group[0];
        }

        foreach (int row in group)
        {
            object[] data = ButtonRow(row);
            bool on = row == chosen;
            int option = row;
            UiButton(page, on ? (int)data[3] : (int)data[4], new Vector2((int)data[0], (int)data[1]), () =>
            {
                SetConfig(group[0], option);
                refresh();
            }, (string)data[6]);
        }
    }

    // --- Backlog ---------------------------------------------------------------------------------

    private void OpenBacklog()
    {
        if (_backlog.Count == 0)
        {
            return;
        }

        if (_originalGame)
        {
            OpenOriginalBacklog();
            return;
        }

        Control menu = OpenMenu(null);
        var scroll = new ScrollContainer
        {
            Position = new Vector2(20, 20),
            Size = new Vector2(745, 540),
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
        };
        menu.AddChild(scroll);
        var list = new VBoxContainer { CustomMinimumSize = new Vector2(725, 0) };
        list.AddThemeConstantOverride("separation", 10);
        scroll.AddChild(list);
        foreach (LogEntry entry in _backlog)
        {
            var line = new HBoxContainer();
            list.AddChild(line);
            if (entry.Point != null)
            {
                // Clicking a line goes back to it.
                LogEntry clicked = entry;
                line.MouseFilter = MouseFilterEnum.Pass; // Pass: the wheel still reaches the scroll box
                line.TooltipText = _system.Language == MajiRemake.Game.LanguagePacks.Japanese ? "この行に戻る" : "Go back to this line";
                line.MouseEntered += () => line.Modulate = new Color(1.2f, 1.2f, 1.35f);
                line.MouseExited += () => line.Modulate = Colors.White;
                line.GuiInput += @event =>
                {
                    if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
                    {
                        line.AcceptEvent();
                        Callable.From(() => JumpToBacklogLine(clicked)).CallDeferred();
                    }
                };
            }

            var voiceSlot = new Control { CustomMinimumSize = new Vector2(30, 24), MouseFilter = MouseFilterEnum.Ignore };
            line.AddChild(voiceSlot);
            if (entry.Voice.Length > 0)
            {
                string voice = entry.Voice;
                UiButton(voiceSlot, 41, new Vector2(12, 12), () => PlayVoice(voice));
            }

            var text = new Label
            {
                Text = (entry.Name.Length > 0 ? $"【{entry.Name}】\n" : "") + entry.Text,
                AutowrapMode = TextServer.AutowrapMode.WordSmart,
                CustomMinimumSize = new Vector2(690, 0),
            };
            StyleText(text);
            line.AddChild(text);
        }

        Callable.From(() => scroll.ScrollVertical = (int)scroll.GetVScrollBar().MaxValue).CallDeferred();
        // Turning the wheel down past the newest line closes the backlog, back to the story.
        scroll.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelDown })
            {
                VScrollBar bar = scroll.GetVScrollBar();
                if (scroll.ScrollVertical >= bar.MaxValue - bar.Page - 1)
                {
                    scroll.AcceptEvent();
                    Callable.From(CloseMenu).CallDeferred();
                }
            }
        };
        AddSystemBar(menu);
    }

    // --- Extra modes (fn 21) ---------------------------------------------------------------------
    //
    // fn 21 (mode, ?) opens CG (1), music (2), replay (4) or event (8) mode; the script
    // waits until it is closed. Each has its title bar (91-94) and the extra-mode bar
    // (55, System.dat F386/F387) with button.dat 80-83 to switch between them.
    // Replay and event entries run ReplayMode.bin / EventMode.bin: label 0 with the chosen
    // entry in variable 297, and label 1 when the scene ends (it reopens the mode).

    private int _extraMode;
    private int _extraPage;
    private Action? _extraClosed;

    private void OpenExtraMode(int mode, Action? onClosed)
    {
        _extraClosed = onClosed;
        _extraPage = 0;
        ShowExtraMode(mode);
    }

    /// <summary>(Re)builds an extra mode screen; paging and switching modes come back here.</summary>
    private void ShowExtraMode(int mode)
    {
        _extraMode = mode;
        _menuClosed = null; // a rebuild is not a close
        Control menu = OpenMenu(() =>
        {
            _extraMode = 0;
            Action? closed = _extraClosed;
            _extraClosed = null;
            closed?.Invoke();
        }, dim: false);
        AddExtraBackground(menu);
        int title = mode switch { 1 => 91, 2 => 92, 4 => 93, _ => 94 };
        UiPicture(menu, UiAnim(title), _originalGame ? Vector2.Zero : new Vector2(10, 5));

        // The original: ExtraModeBar (F195: 41) at x F196 (448) on the bottom edge; in music
        // mode the sound bar takes its place.
        var bar = new Control
        {
            Position = _originalGame ? new Vector2(SystemInt(196, 448), 570) : new Vector2(150, 570),
            MouseFilter = MouseFilterEnum.Ignore,
            Visible = !(_originalGame && mode == 2),
        };
        menu.AddChild(bar);
        UiPicture(bar, UiAnim(55), Vector2.Zero);
        int[] modes = { 1, 2, 4, 8 };
        for (int i = 0; i < 4; i++)
        {
            int target = modes[i];
            RowButton(bar, UiRow(80 + i), Vector2.Zero, () =>
            {
                _extraPage = 0;
                ShowExtraMode(target);
            }, alternate: target != mode);
        }

        switch (mode)
        {
            case 1:
                BuildCgMode(menu);
                break;
            case 2:
                BuildMusicMode(menu);
                break;
            case 4:
                BuildReplayMode(menu);
                break;
            default:
                BuildEventMode(menu);
                break;
        }

        if (_originalGame)
        {
            AddOriginalSystemBar(menu, false);
        }
        else
        {
            AddSystemBar(menu, allowTitle: false);
        }
    }

    private void PageButtons(Control menu, int pages, Action<int> show)
    {
        if (pages <= 1)
        {
            return;
        }

        UiButton(menu, UiAnim(128), _originalGame ? new Vector2(770, 35) : new Vector2(770, 45), () => show(Math.Max(0, _extraPage - 1)));
        UiButton(menu, UiAnim(129), _originalGame ? new Vector2(770, 510) : new Vector2(770, 490), () => show(Math.Min(pages - 1, _extraPage + 1)));
        UiLabel(menu, $"{_extraPage + 1} / {pages}", new Vector2(690, 12), 16);
        menu.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true } wheel &&
                wheel.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown)
            {
                int next = Math.Clamp(_extraPage + (wheel.ButtonIndex == MouseButton.WheelUp ? -1 : 1), 0, pages - 1);
                if (next != _extraPage)
                {
                    show(next);
                }
            }
        };
    }

    private void ReopenExtra(int page)
    {
        _extraPage = page;
        ShowExtraMode(_extraMode);
    }

    // CG mode: cgmode.dat rows are lists of visual.dat rows (bit 0x40000000 marks the
    // variants after the first). A row is open once one of its pictures has been shown.

    private readonly Dictionary<string, ImageTexture> _thumbnails = new(StringComparer.OrdinalIgnoreCase);

    private ImageTexture? Thumbnail(string file)
    {
        if (_thumbnails.TryGetValue(file, out ImageTexture? cached))
        {
            return cached;
        }

        Image? image = _game?.LoadImage(file);
        if (image == null)
        {
            return null;
        }

        Image copy = (Image)image.Duplicate();
        copy.Resize(144, 108, Image.Interpolation.Bilinear);
        ImageTexture texture = ImageTexture.CreateFromImage(copy);
        _thumbnails[file] = texture;
        return texture;
    }

    private List<int> CgVariants(int row)
    {
        var list = new List<int>();
        DatTable? table = _game?.CgMode;
        if (table == null || row >= table.Rows.Count)
        {
            return list;
        }

        foreach (object value in table.Rows[row])
        {
            if (value is int v && v != -1)
            {
                list.Add(v & 0x3FFFFFFF);
            }
        }

        return list;
    }

    private bool VisualSeen(int visual)
    {
        object[]? row = _game?.VisualRow(visual);
        if (row == null)
        {
            return false;
        }

        string top = (row[9] as string) is { Length: > 0 } overlay ? overlay : row[8] as string ?? "";
        return top.Length > 0 && _system.SeenImages.Contains(top.ToLowerInvariant());
    }

    private void BuildCgMode(Control menu)
    {
        int rows = _game?.CgMode?.Rows.Count ?? 0;
        ExtraGrid grid = ThumbnailGrid(276);
        int perPage = grid.PerPage;
        int pages = (rows + perPage - 1) / perPage;
        for (int i = 0; i < perPage; i++)
        {
            int index = _extraPage * perPage + i;
            if (index >= rows)
            {
                break;
            }

            Vector2 at = grid.At(i, columnFirst: false);
            List<int> variants = CgVariants(index);
            List<int> open = variants.Where(VisualSeen).ToList();
            if (open.Count == 0)
            {
                UiPicture(menu, UiAnim(256), at);
            }
            else
            {
                object[]? visual = _game?.VisualRow(open[0]);
                ImageTexture? thumb = visual != null ? Thumbnail((string)visual[8]) : null;
                var picture = new TextureRect { Texture = thumb, Position = at, Size = new Vector2(144, 108), MouseFilter = MouseFilterEnum.Stop };
                menu.AddChild(picture);
                picture.MouseEntered += () => picture.SelfModulate = new Color(1.25f, 1.25f, 1.25f);
                picture.MouseExited += () => picture.SelfModulate = Colors.White;
                picture.GuiInput += @event =>
                {
                    if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
                    {
                        picture.AcceptEvent();
                        ViewCg(open, 0);
                    }
                };
            }

            UiPicture(menu, UiAnim(257), at);
            UiLabel(menu, $"{open.Count}/{variants.Count}", at + new Vector2(100, 110), 12);
        }

        PageButtons(menu, pages, ReopenExtra);
    }

    /// <summary>Shows one visual.dat picture (base + difference at its offset); click for the next.</summary>
    private void ViewCg(List<int> visuals, int index)
    {
        var viewer = new Control { Size = Screen, MouseFilter = MouseFilterEnum.Stop, ZIndex = 800 };
        viewer.AddChild(new ColorRect { Size = Screen, Color = Colors.Black, MouseFilter = MouseFilterEnum.Ignore });
        _ui.AddChild(viewer);
        object[]? row = _game?.VisualRow(visuals[index]);
        if (row != null)
        {
            Image? baseImage = _game!.LoadImage((string)row[8]);
            if (baseImage != null)
            {
                Image picture = (Image)baseImage.Duplicate();
                if (row[9] is string overlayName && overlayName.Length > 0 && VisualOverlay(overlayName) is Image overlay)
                {
                    if (picture.GetFormat() != overlay.GetFormat())
                    {
                        picture.Convert(overlay.GetFormat());
                    }

                    picture.BlendRect(overlay, new Rect2I(Vector2I.Zero, overlay.GetSize()), new Vector2I((int)row[10], (int)row[11]));
                }

                viewer.AddChild(new TextureRect { Texture = ImageTexture.CreateFromImage(picture), MouseFilter = MouseFilterEnum.Ignore });
            }
        }

        viewer.GuiInput += @event =>
        {
            if (@event is not InputEventMouseButton { Pressed: true } click)
            {
                return;
            }

            viewer.AcceptEvent();
            viewer.QueueFree();
            if (click.ButtonIndex == MouseButton.Left && index + 1 < visuals.Count)
            {
                ViewCg(visuals, index + 1);
            }
        };
    }

    // Music mode: musicmode.dat lists bgm.dat rows in play order; a track is open once it has
    // played in the game. Buttons are animation 260 in two columns; the sound bar (53,
    // button.dat 69-74) plays, stops and steps through them.

    private int _musicTrack = -1;

    private void BuildMusicMode(Control menu)
    {
        DatTable? order = _game?.MusicMode;
        int count = order?.Rows.Count ?? 0;
        ExtraGrid grid = ListGrid(282);
        int perPage = grid.PerPage;
        int pages = (count + perPage - 1) / perPage;
        for (int i = 0; i < perPage; i++)
        {
            int index = _extraPage * perPage + i;
            if (index >= count)
            {
                break;
            }

            int bgm = order!.Rows[index][0] is int value ? value : index;
            bool open = _system.HeardBgm.Contains(bgm);
            Vector2 at = grid.At(i, columnFirst: true);
            TextureRect button = UiButton(menu, UiAnim(260), at, () =>
            {
                if (open)
                {
                    PlayMusicTrack(index);
                }
            });
            if (!open)
            {
                button.Modulate = new Color(1, 1, 1, 0.5f);
            }

            string title = open ? _game!.BgmTitle(bgm) : "？？？";
            UiLabel(menu, $"{index + 1:00}  {title}", at + new Vector2(14, 7), 16, new Vector2(330, 22));
        }

        // The original's SoundBar: F197 (39) at x F198 (480) on the bottom edge.
        var bar = new Control
        {
            Position = _originalGame ? new Vector2(SystemInt(198, 480), 570) : new Vector2(460, 530),
            MouseFilter = MouseFilterEnum.Ignore,
        };
        menu.AddChild(bar);
        UiPicture(bar, UiAnim(53), Vector2.Zero);
        RowButton(bar, UiRow(70), Vector2.Zero, () => StepMusic(-1));
        RowButton(bar, UiRow(71), Vector2.Zero, () => PlayMusicTrack(Math.Max(0, _musicTrack)));
        RowButton(bar, UiRow(72), Vector2.Zero, () => StepMusic(1));
        RowButton(bar, UiRow(73), Vector2.Zero, () => _bgm.Stop());
        RowButton(bar, UiRow(74), Vector2.Zero, CloseMenu);
        PageButtons(menu, pages, ReopenExtra);
    }

    private void PlayMusicTrack(int index)
    {
        DatTable? order = _game?.MusicMode;
        if (order == null || index < 0 || index >= order.Rows.Count)
        {
            return;
        }

        _musicTrack = index;
        int bgm = order.Rows[index][0] is int value ? value : index;
        PlayBgm(bgm);
    }

    private void StepMusic(int step)
    {
        DatTable? order = _game?.MusicMode;
        if (order == null)
        {
            return;
        }

        for (int tries = 0; tries < order.Rows.Count; tries++)
        {
            _musicTrack = (_musicTrack + step + order.Rows.Count) % order.Rows.Count;
            int bgm = order.Rows[_musicTrack][0] is int value ? value : _musicTrack;
            if (_system.HeardBgm.Contains(bgm))
            {
                PlayMusicTrack(_musicTrack);
                return;
            }
        }
    }

    // Replay mode: scene.dat row n holds the visual.dat rows of scene n; it is open once one
    // of them has been seen. Choosing it runs ReplayMode.bin label 0 with variable 297 = n.

    private void BuildReplayMode(Control menu)
    {
        DatTable? scenes = _game?.Scenes;
        int count = scenes?.Rows.Count ?? 0;
        ExtraGrid grid = ThumbnailGrid(288);
        int perPage = grid.PerPage;
        int pages = (count + perPage - 1) / perPage;
        for (int i = 0; i < perPage; i++)
        {
            int index = _extraPage * perPage + i;
            if (index >= count)
            {
                break;
            }

            var visuals = scenes!.Rows[index].OfType<int>().Where(v => v >= 0).ToList();
            bool open = visuals.Any(VisualSeen) || ScriptArray(80, index) != 0;
            Vector2 at = grid.At(i, columnFirst: false);
            if (!open || visuals.Count == 0)
            {
                UiPicture(menu, UiAnim(258), at);
            }
            else
            {
                object[]? visual = _game?.VisualRow(visuals[0]);
                var picture = new TextureRect
                {
                    Texture = visual != null ? Thumbnail((string)visual[8]) : null,
                    Position = at,
                    Size = new Vector2(144, 108),
                    MouseFilter = MouseFilterEnum.Stop,
                };
                menu.AddChild(picture);
                int scene = index;
                picture.MouseEntered += () => picture.SelfModulate = new Color(1.25f, 1.25f, 1.25f);
                picture.MouseExited += () => picture.SelfModulate = Colors.White;
                picture.GuiInput += @event =>
                {
                    if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
                    {
                        picture.AcceptEvent();
                        StartModeScript("ReplayMode.bin", scene, 4);
                    }
                };
            }

            UiPicture(menu, UiAnim(259), at);
        }

        PageButtons(menu, pages, ReopenExtra);
    }

    // Event mode: event.dat rows (type, date, ?, ?, script, ...); a row is open once its
    // script has been played. Choosing it runs EventMode.bin label 0 with variable 297 = n,
    // whose fn 62 (n) starts that script.

    private void BuildEventMode(Control menu)
    {
        DatTable? events = _game?.Events;
        int count = events?.Rows.Count ?? 0;
        ExtraGrid grid = ListGrid(294);
        int perPage = grid.PerPage;
        int pages = (count + perPage - 1) / perPage;
        for (int i = 0; i < perPage; i++)
        {
            int index = _extraPage * perPage + i;
            if (index >= count)
            {
                break;
            }

            object[] row = events!.Rows[index];
            string script = row[4] as string ?? "";
            bool open = _system.PlayedScripts.Contains(script.ToLowerInvariant());
            Vector2 at = grid.At(i, columnFirst: true);
            int chosen = index;
            TextureRect button = UiButton(menu, UiAnim(261), at, () =>
            {
                if (open)
                {
                    StartModeScript("EventMode.bin", chosen, 8);
                }
            });
            if (!open)
            {
                button.Modulate = new Color(1, 1, 1, 0.5f);
            }

            string type = row[0] is int t ? _game!.EventTypeName(t) : "";
            string label = open ? $"{row[1]}  {type}" : "？？？";
            UiLabel(menu, label, at + new Vector2(14, 7), 15, new Vector2(330, 22));
        }

        PageButtons(menu, pages, ReopenExtra);
    }

    private void StartModeScript(string file, int entry, int mode)
    {
        CloseAllMenus();
        _extraMode = mode;
        _bgm.Stop();
        LoadScript(file, 0);
        _vm?.SetInt(297, entry);
    }

    /// <summary>
    /// In replay / event mode a scene that ends, or jumps on to the next scene, goes back to
    /// the mode script's label 1 instead (it reopens the mode, then returns to the title).
    /// </summary>
    private bool RedirectModeEnd(string nextScript)
    {
        if (_extraMode is not (4 or 8) || _vm == null || IsSystemScript(_vm.ScriptName))
        {
            return false;
        }

        if (IsSystemScript(nextScript))
        {
            return false;
        }

        string modeScript = _extraMode == 4 ? "ReplayMode.bin" : "EventMode.bin";
        Callable.From(() => LoadScript(modeScript, 1)).CallDeferred();
        return true;
    }

    /// <summary>fn 62 (n) in EventMode.bin: starts event.dat row n's script.</summary>
    private void StartEvent(int index)
    {
        DatTable? events = _game?.Events;
        if (events == null || index < 0 || index >= events.Rows.Count)
        {
            return;
        }

        string script = events.Rows[index][4] as string ?? "";
        if (script.Length > 0)
        {
            Callable.From(() => LoadScript(script)).CallDeferred();
        }
    }
}
