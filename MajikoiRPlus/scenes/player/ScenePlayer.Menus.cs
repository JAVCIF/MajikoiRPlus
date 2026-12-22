using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Godot;
using MajikoiRPlus.Game;
using Nexas.Formats;
using Nexas.Runtime;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private sealed class SystemData
    {
        public Dictionary<int, int> Flags { get; set; } = new();
        public Dictionary<uint, int> Globals { get; set; } = new();
        public Dictionary<uint, string> GlobalStrings { get; set; } = new();
        public HashSet<string> Read { get; set; } = new();
        public HashSet<string> OtherRead { get; set; } = new();
        public OriginalEdition ReadEdition { get; set; } = OriginalEdition.Unpatched;
        public HashSet<string> SeenImages { get; set; } = new();
        public HashSet<string> PlayedScripts { get; set; } = new();
        public HashSet<int> HeardBgm { get; set; } = new();
        public HashSet<string> PickedChoices { get; set; } = new();
        public Dictionary<int, int> Config { get; set; } = new();

        public Dictionary<int, Dictionary<int, int>> Arrays { get; set; } = new();

        public string Language { get; set; } = "";

        public string MessageFontName { get; set; } = "";

        public string MessageFontNameJa { get; set; } = "";
    }

    private static bool _originalGame;

    private static bool _a1Game;

    private static bool _a2Game;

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
                _system = JsonSerializer.Deserialize(FileAccess.GetFileAsString(SystemFile), SaveJson.Default.SystemData) ?? new SystemData();
            }
        }
        catch (Exception exception) when (TryLoadSystemBackup())
        {
            Log($"system.json unreadable ({exception.Message}); restored from system.json.bak");
        }
        catch (Exception exception)
        {
            Log($"system.json unreadable ({exception.Message}); starting fresh");
            _system = new SystemData();
        }

        if (_vm != null)
        {
            if (_game != null && _game.Edition != OriginalEdition.Unknown)
            {
                _system.Read = new HashSet<string>(_system.Read, StringComparer.OrdinalIgnoreCase);
                if (_system.ReadEdition != _game.Edition)
                {
                    var next = new HashSet<string>(_system.OtherRead, StringComparer.OrdinalIgnoreCase);
                    foreach (string key in _system.Read)
                    {
                        int colon = key.LastIndexOf(':');
                        if (colon < 1 || !int.TryParse(key.AsSpan(colon + 1), out int ip)) continue;
                        string name = key[..colon];
                        int mapped = OriginalScripts.Translate(name, ip, _game.Edition);
                        if (mapped >= 0) next.Add($"{name}:{mapped}");
                    }
                    _system.OtherRead = _system.Read;
                    _system.Read = next;
                    _system.ReadEdition = _game.Edition;
                }
            }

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
        WriteTextSafely(SystemFile, JsonSerializer.Serialize(_system, SaveJson.Default.SystemData));
        _systemDirty = false;
        AchievementCgCheck();
        if (_originalGame)
        {
            ExportOriginalProgress();
        }
    }

    private void MarkSystemDirty() => _systemDirty = true;

    private void UpdateSystemSave(double delta)
    {
        _systemSaveTimer += delta;
        if (_systemDirty && _systemSaveTimer > 2)
        {
            _systemSaveTimer = 0;
            SaveSystemData();
        }
    }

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

    private double AutoWaitSeconds(int characters) =>
        0.6 + (100 - ConfigValue(RowAutoSpeed, 50)) / 100.0 * 2.5 + characters * 0.02;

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
        Trace($"## config {row} = {value}");
        MarkSystemDirty();
        ApplyConfig();
        if (row is >= AConfigFirst and <= AConfigLast)
        {
            RefreshALook();
        }
        if (!_originalGame)
        {
            ColorChanged(row);
        }
    }

    private const int RowScreenMode = 88;
    private const int RowTextSpeed = 167;
    private const int RowSkipMode = 168;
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

        ApplyWindowSize(host);
    }

    private const int RowCursor = 118;
    private int _cursorShown = -2;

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
        Vector2I shown = (Vector2I)picture.Value.Texture.GetSize();
        if (image.GetSize() != shown)
        {
            image.ClearMipmaps();
            image.Resize(shown.X, shown.Y, Image.Interpolation.Lanczos);
        }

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

    private bool _typing;
    private double _typed;
    private bool _autoMode;
    private bool _skipMode;
    private bool _skipToChoice;
    private double _autoWait;
    private bool _windowHidden;
    private string _currentReadKey = "";
    private string _lastVoice = "";

    private double TypeSpeed => ConfigValue(RowTextSpeed, 70) >= 100 ? double.MaxValue : 15 + ConfigValue(RowTextSpeed, 70) * 1.2;

    private void StartTyping()
    {
        _typing = true;
        _typed = 0;
        SetTypedCharacters(0);
        _autoWait = 0;
    }

    private void FinishTyping()
    {
        _typing = false;
        _typeStops.Clear();
        _stopReached = false;
        SetTypedCharacters(-1);
    }

    private void UpdateTextAndModes(double delta)
    {
        if (_typing)
        {
            UpdateTypeStop(delta);
            if (!_stopReached)
            {
                _typed += delta * TypeSpeed;
            }

            int limit = TypeLimit;
            if (_typeStops.Count == 0 && _typed >= limit)
            {
                FinishTyping();
            }
            else if (_typeStops.Count > 0 && _typed >= limit)
            {
                _typed = limit;
                SetTypedCharacters(limit);
                if (!_stopReached)
                {
                    _stopReached = true;
                    _stopWait = 0;
                    _clickIcon.Visible = _typeStops[0].Wait < 0;
                }
            }
            else
            {
                SetTypedCharacters((int)_typed);
            }
        }

        if (!_waitingClick || _menuOpen)
        {
            return;
        }

        bool read = _system.Read.Contains(_currentReadKey);
        if ((_skipMode || _skipToChoice) && (read || (!_skipToChoice && (!SkipReadOnly || _skipAll))))
        {
            _messageContinues = _continueLine;
            FinishTyping();
            _autoWait += delta;
            if (_autoWait >= Math.Max(0.016, (100 - ConfigValue(RowSkipSpeed, 80)) / 400.0))
            {
                _skipAdvanced = true;
                Advance();
            }

            return;
        }

        if ((_skipMode || _skipToChoice) && !read && (_skipToChoice || (SkipReadOnly && !_skipAll)))
        {
            bool started = !_skipAdvanced;
            bool plain = _skipMode && !_skipToChoice;
            SetSkipMode(false);
            if (plain)
            {
                Notice(started ? "未読文はスキップできません" : "未読文で停止しました");
            }
        }

        if (UpdateContinueLine(delta))
        {
            return;
        }

        if (_autoContinue && !_typing && !_voice.Playing)
        {
            _autoWait += delta;
            if (_autoWait >= 0.35)
            {
                Advance();
            }

            return;
        }

        if (_autoMode && !_typing && !_voice.Playing)
        {
            _autoWait += delta;
            if (_autoWait >= AutoWaitSeconds(_messageText.GetTotalCharacterCount()))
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

    // Fork: si el salto se detiene sin haber avanzado ninguna línea, el aviso es "no se puede
    // saltar"; si avanzó, "se detuvo en texto no leído".
    private bool _skipAdvanced;

    private void SetSkipMode(bool on)
    {
        if (on && !_skipMode)
        {
            _skipAdvanced = false;
        }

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

    private sealed record LogEntry(string Name, string Text, string Voice)
    {
        public SaveData? Point { get; set; }

        // Fork: color del personaje al momento de hablar (el backlog de la serie A lo usa).
        public Color? Color { get; set; }

        // Fork: tamaño de letra del mensaje (@sNN); 0 = normal.
        public int TextSize { get; set; }

        // Fork: entrada de opciones del original ("[ Choice ]" y las opciones, la elegida con ">").
        public bool Choice { get; set; }

        // Fork: quién habla en el original (og_345 arg 0), para el color del backlog en Clásico.
        public int OgSpeaker { get; set; } = -1;
    }

    private const int BacklogJumpPoints = 200;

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

    private void JumpToBacklogLine(LogEntry entry)
    {
        int index = _backlog.IndexOf(entry);
        if (index < 0 || entry.Point == null)
        {
            return;
        }

        SaveData point = entry.Point;
        string voice = entry.Voice;
        Confirm(_originalGame ? 22 : 25, () =>
        {
            int at = _backlog.IndexOf(entry);
            if (at >= 0)
            {
                _backlog.RemoveRange(at, _backlog.Count - at);
            }

            RestoreSave(point);
            if (_seEngine || SStyleGame)
            {
                Notice("クイックジャンプしました", NoticeKind.Save);
            }

            if (voice.Length > 0)
            {
                Callable.From(() => PlayVoice(voice)).CallDeferred();
            }
        }, AskBacklogJump);
    }

    private readonly List<LogEntry> _backlog = new();

    private void RecordMessage(string name, string text, string voice)
    {
        _backlog.Add(new LogEntry(name, text, voice)
        {
            Color = AStyleText && _speakerKey.Length > 0 ? SpeakerTextColor(_speakerKey) : null,
            OgSpeaker = _originalGame ? _ogColorChar : -1,
        });
        if (_backlog.Count > 500)
        {
            _backlog.RemoveAt(0);
        }
    }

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
        public OgLayerState? Og { get; set; }
    }

    private sealed class OgLayerState
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Blend { get; set; }
        public float Opacity { get; set; }
        public double Tick { get; set; }
        public double PulsePeriod { get; set; }
        public float PulseMin { get; set; }
        public float PulseMax { get; set; }
        public bool[]? Button { get; set; }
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
        public string Comment { get; set; } = "";
        public string Date { get; set; } = "";
        public string ReadKey { get; set; } = "";
        public OriginalEdition Edition { get; set; }
        public string OriginalLine { get; set; } = "";
        public string OgFile { get; set; } = "";

        // Fork: texto y fecha del slot del original tal cual los muestra Steam (con " |" y segundos).
        public string OgSlotText { get; set; } = "";
        public int OgSpeaker { get; set; } = -1;
        public string OgDate { get; set; } = "";

        // Fork: tamaño @sNN del mensaje (0 = normal); el texto guardado ya va sin la etiqueta.
        public int TextSize { get; set; }

        // Fork: cola @tNNNN@k del mensaje (sigue solo); el texto guardado va sin etiquetas.
        public string ContinueTail { get; set; } = "";
        public int[]? OgRegisters { get; set; }
        public SelectState? OgSelect { get; set; }

        // Fork: SE en bucle activos (canal -> archivo) y si el mensaje era texto libre.
        public Dictionary<string, string>? LoopSe { get; set; }
        public bool FreeText { get; set; }

        // Fork: voz del mensaje, para volver a oírla al cargar o saltar a esta línea.
        public string Voice { get; set; } = "";

        // Fork: cara mostrada en el cuadro de diálogo (-1 = ninguna).
        public int FaceStand { get; set; } = -1;
    }

    private readonly Dictionary<int, (string File, bool Nmv, int Mode)> _layerFiles = new();
    private readonly Dictionary<int, int> _standIds = new();
    private int _bgmNumber = -1;
    private string _shownName = "";
    private string _shownNameKey = "";
    private string _shownText = "";

    private bool CanSave => _vm != null && (_waitingClick || OgSelecting) && !_vm.InFunction && !IsSystemScript(_vm.ScriptName) && !_ogExiting;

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
            LoopSe = CaptureLoopSe(),
            FreeText = _freeText,
            Voice = _lastVoice,
            FaceStand = _aFaceStand,
            Name = _shownName,
            NameKey = _shownNameKey,
            Text = _shownText,
            Date = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"),
            ReadKey = _currentReadKey,
            Edition = _game?.Edition ?? OriginalEdition.Unknown,
            OriginalLine = _originalGame && !OgSelecting ? _ogLineText : "",
            TextSize = ATagged ? _aTagW * 100 + _aTagH : 0,
            ContinueTail = _originalGame ? "" : ContinuationEnd.Match(_shownRaw).Value.Trim(),
            OgSpeaker = _originalGame ? _ogColorChar : -1,
        };
        foreach (var (id, sprite) in _layerSprites)
        {
            if (!_layerFiles.TryGetValue(id, out var file) || _leavingLayers.Contains(id))
            {
                continue;
            }

            data.Layers.Add(new LayerState
            {
                Id = id, File = file.File, Nmv = file.Nmv, Mode = file.Mode,
                X = sprite.Position.X, Y = sprite.Position.Y, ScaleX = sprite.Scale.X, ScaleY = sprite.Scale.Y,
                Rotation = sprite.RotationDegrees, Alpha = sprite.Modulate.A,
            });
            if (_originalGame && id != OriginalBackground && !file.Nmv)
            {
                SaveOriginalLayer(id, data.Layers[^1]);
            }
        }

        if (_originalGame)
        {
            data.OgRegisters = (int[])_originalRegisters.Clone();
            if (OgSelecting)
            {
                SelectState select = _ogSelect!;
                data.OgSelect = new SelectState
                {
                    Label = select.Label, Default = select.Default, Cancel = select.Cancel, Limit = select.Limit,
                    Autosave = select.Autosave, Focus = _hoverButton,
                };
            }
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
                Alpha = Info(sprite) is { FadingIn: true, Fade: { } fadeIn } && fadeIn.IsValid() && fadeIn.IsRunning() ? 1f : sprite.Modulate.A,
                ScaleX = sprite.Scale.X, ScaleY = sprite.Scale.Y,
                Rotation = sprite.RotationDegrees,
            });
        }

        return data;
    }

    private void RestoreSave(SaveData data)
    {
        _exitSkitReturn = null; // una llamada a otro script pendiente no sigue tras cargar
        if (data.OgFile.Length > 0)
        {
            RestoreOriginalSlot(data.OgFile);
            return;
        }

        if (!PrepareOriginalSave(data))
        {
            IncompatibleOriginalSave();
            return;
        }

        CloseAllMenus();
        SetAutoMode(false);
        SetSkipMode(false);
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
            if (_originalGame && RestoreOriginalLayer(layer))
            {
                continue;
            }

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

        if (_originalGame)
        {
            RestoreOriginalSlotState(data);
            RestoreOriginalRegisters(data.OgRegisters);
        }

        _layers.Scale = new Vector2(data.CameraScaleX, data.CameraScaleY);
        _layers.Position = new Vector2(data.CameraX, data.CameraY);
        _fade.Modulate = new Color(1, 1, 1, data.Fade);
        // Fork: diagnóstico del salto desde el backlog / carga: qué capas y velo se restauran.
        Trace($"## restaurado: velo {data.Fade:0.00}, cámara ({data.CameraX}, {data.CameraY}) x{data.CameraScaleX:0.00}, texto libre {(data.FreeText ? "sí" : "no")}");
        foreach (var (id, sprite) in _layerSprites)
        {
            Trace($"##   capa {id}: {(_layerFiles.TryGetValue(id, out var f) ? f.File : "?")} alfa {sprite.Modulate.A:0.00} z {sprite.ZIndex} visible {(sprite.Visible ? "sí" : "no")} pos {sprite.Position}");
        }
        if (data.Bgm >= 0 && data.Bgm == _bgmNumber && _bgm.Playing)
        {
            EffectTween(_bgm, "volume_db", 0);
            _bgm.VolumeDb = 0;
        }
        else if (data.Bgm >= 0)
        {
            PlayBgm(data.Bgm);
        }
        else
        {
            // Fork: el punto restaurado no tenía música: apagar la que estuviera sonando.
            FadeOut(_bgm, 0);
        }

        RestoreLoopSe(data.LoopSe);

        if (data.OgSelect is SelectState select)
        {
            _ogSelect = new SelectState
            {
                Label = select.Label, Default = select.Default, Cancel = select.Cancel, Limit = select.Limit, Autosave = select.Autosave,
            };
            _hoverButton = select.Focus;
            _lastMessagePoint = null;
            _waitingButton = true;
            return;
        }

        _speaker = data.Name;
        _speakerKey = data.NameKey;
        if (_originalGame)
        {
            // Fork: quien habla en la línea restaurada (si no, el color de Clásico quedaba del último mensaje).
            _ogColorChar = data.OgSpeaker;
        }

        _restoring = true;
        _messageBegun = !data.FreeText;
        // Fork: se vuelve a poner la etiqueta @sNN para que el mensaje restaurado salga a su tamaño.
        string restored = data.OriginalLine.Length > 0 ? data.OriginalLine
            : data.TextSize > 0 && !data.FreeText
                ? (data.TextSize < 100 ? $"@s{data.TextSize:00}{data.TextSize:00}" : $"@s{data.TextSize:0000}") + data.Text
                : data.Text;
        if (data.OriginalLine.Length == 0 && data.ContinueTail.Length > 0)
        {
            restored += data.ContinueTail;
        }

        ShowMessage(data.FaceStand, restored, data.FreeText ? FreeTextMode : 0);
        if (data.Voice.Length > 0 && _lastVoice != data.Voice)
        {
            _lastVoice = data.Voice;
            PlayVoice(data.Voice);
        }

        // Fork: el texto guardado (fuera del Majikoi original) va sin @v, así que la entrada del
        // backlog quedaba sin voz (y la celda de voz vacía). Se le devuelve la voz.
        if (data.Voice.Length > 0 && _backlog.Count > 0 && _backlog[^1].Voice.Length == 0)
        {
            _backlog[^1] = _backlog[^1] with { Voice = data.Voice };
        }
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
        if (OriginalSlotWins(slot) is string original)
        {
            return ReadOriginalSlot(original);
        }

        string path = SlotPath(slot, "json");
        if (!FileAccess.FileExists(path))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize(FileAccess.GetFileAsString(path), SaveJson.Default.SaveData);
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

        AutosaveBeforeOverwrite(slot);
        if (!OgSelecting && WriteOriginalSlot(slot, thumbnail))
        {
            DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath(SlotPath(slot, "json")));
            DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath(SlotPath(slot, "png")));
            SaveSystemData();
            SavedNotice(slot);
            return;
        }

        DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath(SaveDir));
        WriteTextSafely(SlotPath(slot, "json"), JsonSerializer.Serialize(CaptureSave(), SaveJson.Default.SaveData));

        if (thumbnail != null)
        {
            thumbnail.SavePng(ProjectSettings.GlobalizePath(SlotPath(slot, "png")));
        }

        SaveSystemData();
        SavedNotice(slot);
    }

    private Image? SlotThumbnail(int slot)
    {
        if (OriginalSlotWins(slot) is string original)
        {
            return OriginalSlotThumbnail(original);
        }


        string path = ProjectSettings.GlobalizePath(SlotPath(slot, "png"));
        if (!System.IO.File.Exists(path))
        {
            return null;
        }

        var image = new Image();
        return image.Load(path) == Error.Ok ? image : null;
    }

    private Image? TakeThumbnail()
    {
        Image? image = GetViewport().GetTexture().GetImage();
        if (image == null)
        {
            return null;
        }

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

    private Control _ui = null!;
    private Control? _menu;
    private bool _menuOpen;
    private Action? _menuClosed;
    private readonly Dictionary<int, (Texture2D Texture, Vector2 Origin)?> _uiTextures = new();
    private Image? _menuThumbnail;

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
                result = (Upscaler.Texture(pattern.Value.Image), pattern.Value.Origin);
            }
        }

        _uiTextures[animation] = result;
        return result;
    }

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

    private TextureRect UiButton(Control parent, int animation, Vector2 position, Action onPress, string tooltip = "")
    {
        TextureRect button = UiPicture(parent, animation, position);
        button.MouseFilter = MouseFilterEnum.Pass;
        AttachTip(button, tooltip);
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

    private TextureRect RowButton(Control parent, int row, Vector2 origin, Action onPress, bool alternate = false)
    {
        object[] data = ButtonRow(row);
        int animation = alternate && (int)data[4] >= 0 ? (int)data[4] : (int)data[3];
        var button = UiButton(parent, animation, origin + new Vector2((int)data[0], (int)data[1]), onPress, (string)data[6]);
        if (parent == _controlBar) _padBarRows[button] = row;
        return button;
    }

    // Fork: en la serie A la imagen "encendida" (naranja) es la columna 3 y significa panel fijado;
    // el launcher original lo mostraba al revés.
    private void UpdateLockButton()
    {
        // Fork: en el Majikoi original también (fijado = rosado, libre = verde).
        var texture = UiTexture((int)ButtonRow(3)[_barLocked ^ (_a1Game || _originalGame) ? 4 : 3]);
        if (_lockButton != null && texture != null)
        {
            _lockButton.Texture = texture.Value.Texture;
        }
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

    private Func<bool>? _menuRightClick;

    private Control OpenMenu(Action? onClosed, bool dim = true)
    {
        CloseMenuNode();
        _menuThumbnail ??= TakeThumbnail();
        var menu = new Control { Size = Screen, MouseFilter = MouseFilterEnum.Stop, ZIndex = 500 };
        if (dim)
        {
            Color dimColour = _originalGame ? new Color(0, 0, 0, 0.5f) : new Color(0.02f, 0.05f, 0.12f, 0.82f);
            menu.AddChild(new ColorRect { Size = Screen, Color = dimColour, MouseFilter = MouseFilterEnum.Ignore });
            if (_originalGame && _game?.LoadImage("Interlace.png") is Image interlace)
            {
                menu.AddChild(new TextureRect
                {
                    Texture = ImageTexture.CreateFromImage(interlace),
                    Size = Screen,
                    StretchMode = TextureRect.StretchModeEnum.Tile,
                    MouseFilter = MouseFilterEnum.Ignore,
                });
            }
        }

        _menuRightClick = null;
        menu.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Right })
            {
                menu.AcceptEvent();
                // Fork: si el menú tiene algo que deshacer (un modo de guardar/cargar activo), el clic derecho solo lo quita.
                if (_menuRightClick?.Invoke() == true)
                {
                    return;
                }

                CloseMenu();
            }
        };
        _ui.AddChild(menu);
        _menu = menu;
        _menuOpen = true;
        _menuClosed = onClosed;
        HideGameUi(true);
        PinBgmTitle(true);
        return menu;
    }

    private void CloseMenuNode()
    {
        CloseSizeDropdown();
        if (_menu != null && IsInstanceValid(_menu))
        {
            _menu.QueueFree();
        }

        _menu = null;
        PinBgmTitle(false);
    }

    private void HideGameUi(bool hide)
    {
        // Fork: SetWindowVisible ya deja la caja oculta en texto libre (la carta, etc.).
        SetWindowVisible(!hide && _waitingClick && !_windowHidden);
        _clickIcon.Visible = _window.Visible;
        _quickBar.Visible = !hide && !_windowHidden;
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
        ResetSlotModes();
    }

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

    private const int AskSave = 0, AskLoad = 1, AskQuickSave = 2, AskQuickLoad = 3, AskMove = 4, AskDelete = 5,
        AskDefault = 6, AskPreviousChoice = 7, AskNextChoice = 8, AskQuickJump = 9, AskTitle = 10, AskQuit = 11,
        AskBacklogJump = 12;

    private const string RewindWindowArt = "res://assets/ui/og_checkwindow_rewind.png";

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

    private void StopAsking(int kind)
    {
        if (kind == AskBacklogJump)
        {
            _system.Config[ConfigAskBacklogJump] = 1;
            MarkSystemDirty();
        }
        else if (kind >= 0)
        {
            SetConfig(137 + kind * 2, 138 + kind * 2);
        }
    }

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

        if (PhoneMenuOpen)
        {
            PhoneConfirm(windowAnimation, onYes, kind);
            return;
        }

        var box = new Control { Size = Screen, MouseFilter = MouseFilterEnum.Stop, ZIndex = 900 };
        _padDialog = box;
        _ui.AddChild(box);
        var origin = new Vector2(SystemInt(UiField(342), 185), SystemInt(UiField(343), 245));
        TextureRect window = UiPicture(box, UiAnim(windowAnimation), origin);
        if (_originalGame && kind == AskBacklogJump && ResourceLoader.Exists(RewindWindowArt) &&
            GD.Load<Texture2D>(RewindWindowArt) is Texture2D rewind)
        {
            window.Texture = rewind;
        }
        bool dontAsk = false;

        RowButton(box, UiRow(85), origin, () =>
        {
            box.QueueFree();
            if (dontAsk)
            {
                StopAsking(kind);
            }

            onYes();
        });
        _padNo = RowButton(box, UiRow(86), origin, () => box.QueueFree());

        if (kind >= 0)
        {
            object[] check = ButtonRow(UiRow(87));
            var at = origin + new Vector2((int)check[0], (int)check[1]);
            TextureRect cursor = UiPicture(box, (int)check[5], at);
            cursor.Visible = false;
            TextureRect mark = UiPicture(box, (int)check[4], at);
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
        // Fork: el motor limpia la pantalla al volver al título; el script del título del Majikoi original
        // no borra las capas y el calendario de Effect.bin (EF_07_A.spm, "March 3") se quedaba encima.
        ResetScreen();
        // Fork: una partida nueva empieza con el backlog vacío (antes se arrastraba la anterior).
        _backlog.Clear();
        Callable.From(() => LoadScript("System.bin", TitleLabel)).CallDeferred();
    }

    private void QuitGame()
    {
        if (!_ogExiting && StartExitSkit())
        {
            return;
        }

        SaveSystemData();
        if (InGameWindow)
        {
            GetWindow().QueueFree();
            return;
        }

        if (OS.HasFeature("mobile"))
        {
            GetTree().ChangeSceneToFile(ProjectSettings.GetSetting("application/run/main_scene").AsString());
            return;
        }

        GetTree().Quit();
    }

    private Control _controlBar = null!;
    private Control _modeBar = null!;
    private bool _barLocked;
    private TextureRect? _lockButton;

    private void BuildBars()
    {
        _ui = new Control { Size = Screen, MouseFilter = MouseFilterEnum.Ignore, ZIndex = 3000 };
        _stage.AddChild(_ui);

        _controlBar = new Control { Position = new Vector2(195, 600), MouseFilter = MouseFilterEnum.Ignore, Visible = false };
        _ui.AddChild(_controlBar);
        UiPicture(_controlBar, UiAnim(46), Vector2.Zero);
        _lockButton = RowButton(_controlBar, 3, Vector2.Zero, () =>
        {
            _barLocked = !_barLocked;
            UpdateLockButton();
        });
        UpdateLockButton();
        RowButton(_controlBar, 4, Vector2.Zero, () => SetMessageHidden(true));
        RowButton(_controlBar, 5, Vector2.Zero, () =>
        {
            if (_lastVoice.Length > 0)
            {
                PlayVoice(_lastVoice);
            }
            else
            {
                NoVoiceNotice();
            }
        });
        RowButton(_controlBar, 6, Vector2.Zero, JumpToPreviousChoice);
        RowButton(_controlBar, 7, Vector2.Zero, OpenBacklog);
        RowButton(_controlBar, 8, Vector2.Zero, () => SetAutoMode(!_autoMode));
        RowButton(_controlBar, 9, Vector2.Zero, () => SetSkipMode(!_skipMode));
        RowButton(_controlBar, 10, Vector2.Zero, SkipToNextChoice);
        RowButton(_controlBar, 11, Vector2.Zero, () => OpenSaveLoad(true, null));
        RowButton(_controlBar, 12, Vector2.Zero, () => OpenSaveLoad(false, null));
        RowButton(_controlBar, 13, Vector2.Zero, () => OpenConfig(null));

        BuildQuickBar();
        BuildQuickConfig();

        _modeBar = new Control { Position = new Vector2(430, 570), MouseFilter = MouseFilterEnum.Ignore, Visible = false };
        _ui.AddChild(_modeBar);
        BuildMobileUi();
    }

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
        // Fork: en todos los juegos y modos, como en los originales, la barra no tiene espacios propios: es un
        // acceso directo a los guardados normales y luego a los AUTO (un solo sistema de guardado).
        int quickTotal = QuickNormalSlots + QuickAutoSlots;
        _quickScroll = Math.Clamp(_quickScroll, 0, quickTotal - 10);
        RowButton(_quickBar, 14, Vector2.Zero, () =>
        {
            _quickScroll = Math.Max(0, _quickScroll - 10);
            RefreshQuickBar();
        });
        RowButton(_quickBar, UiRow(35), Vector2.Zero, () =>
        {
            _quickScroll = Math.Min(quickTotal - 10, _quickScroll + 10);
            RefreshQuickBar();
        });
        RowButton(_quickBar, UiRow(36), Vector2.Zero, () =>
        {
            _quickLocked = !_quickLocked;
            RefreshQuickBar();
        }, alternate: _quickLocked ^ (_a1Game || _originalGame)); // Fork: como el panel de botones, naranja = fijado en la serie A
        int newest = NewestSlot(0, QuickNormalSlots);
        for (int i = 0; i < 10; i++)
        {
            int slot = QuickSlot(_quickScroll + i);
            bool ogAuto = slot >= QuickAutoFirst;
            object[] row = ButtonRow(15 + i);
            var at = new Vector2((int)row[0], (int)row[1]);
            bool used = ReadSlot(slot) != null;
            var cell = new Control { Position = at, Size = new Vector2(30, 50), MouseFilter = MouseFilterEnum.Stop };
            _quickBar.AddChild(cell);

            TextureRect box = QuickBox(cell, false);
            if (ogAuto)
            {
                box.SelfModulate = new Color(1f, 0.62f, 0.66f);
                if (_originalGame)
                {
                    UiPicture(cell, 64, new Vector2(15, 12));
                }
                else
                {
                    UiPicture(cell, UiAnim(78), new Vector2(15, 14));
                }
            }

            var number = new Control { MouseFilter = MouseFilterEnum.Ignore };
            cell.AddChild(number);
            string digits = (ogAuto ? slot - QuickAutoFirst + 1 : slot + 1).ToString();
            float x = 15 - (digits.Length - 1) * 4.5f;
            foreach (char digit in digits)
            {
                UiPicture(number, UiAnim((ogAuto && !_originalGame ? 68 : 58) + (digit - '0')), new Vector2(x, ogAuto && !_originalGame ? 31 : 25));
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
                if (click.ButtonIndex == MouseButton.Left && CanSave && ogAuto)
                {
                    Notice("このデータは保護されています", NoticeKind.Error);
                }
                else if (click.ButtonIndex == MouseButton.Left && CanSave)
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
                        AutosaveBeforeLoad();
                        RestoreSave(data);
                        LoadedNotice(slot);
                    }, AskQuickLoad);
                }
                else if (click.ButtonIndex == MouseButton.Right)
                {
                    Notice("%d番にはセーブされていません", NoticeKind.Error, SlotNumber(slot));
                }
            };
        }
    }

    // Fork: guardados que recorre la barra rápida: los normales del juego y luego sus AUTO.
    private int QuickNormalSlots => _originalGame ? OgNormalSlots : 100;
    private int QuickAutoFirst => _originalGame ? OgAutoFirst : AutoFirst;
    private int QuickAutoSlots => _originalGame ? OgAutoSlots : AAutoSlots;

    private int QuickSlot(int index) => index < QuickNormalSlots ? index : QuickAutoFirst + index - QuickNormalSlots;

    private readonly Dictionary<bool, AtlasTexture?> _quickBoxes = new();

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

    private void ShowQuickInfo(int slot, float y)
    {
        HideQuickInfo();
        SaveData? data = ReadSlot(slot);
        if (!_originalGame || !OgClassic)
        {
            // Fork: S y serie A, como el original: la placa a la izquierda de la barra, a la altura de la casilla.
            ShowSlotPreview(_quickBar, slot, data, new Vector2(-SlotPreviewSize.X, Mathf.Clamp(y - 27, 4, 600 - SlotPreviewSize.Y - 4)));
            return;
        }

        var info = new Control { MouseFilter = MouseFilterEnum.Ignore, Position = new Vector2(-166, Mathf.Clamp(y - 30, 4, 600 - 175)) };
        _quickBar.AddChild(info);
        // Fork: en el original en Clásico, como Steam, solo la imagen (sin número, fecha ni texto).
        bool pictureOnly = _originalGame && OgClassic;
        info.AddChild(new ColorRect { Size = new Vector2(160, pictureOnly ? 124 : 168), Position = new Vector2(-8, -8), Color = new Color(0.02f, 0.06f, 0.16f, 0.85f), MouseFilter = MouseFilterEnum.Ignore });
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
        if (pictureOnly)
        {
            _quickInfo = info;
            return;
        }

        string label = slot >= 200 ? $"QUICK {slot - 199:00}"
            : slot >= QuickAutoFirst ? $"AUTO {slot - QuickAutoFirst + 1:00}"
            : $"No.{slot + 1:00}";
        UiLabel(info, label, new Vector2(0, 112), 12);
        if (data != null)
        {
            UiLabel(info, data.Date, new Vector2(0, 128), 12, new Vector2(144, 16));
            UiLabel(info, data.Text, new Vector2(0, 144), 11, new Vector2(144, 16));
        }

        _quickInfo = info;
    }

    private void HideQuickInfo()
    {
        HideSlotPreview();
        if (_quickInfo != null && IsInstanceValid(_quickInfo))
        {
            _quickInfo.QueueFree();
        }

        _quickInfo = null;
    }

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
        _quickBar.Visible = inGame && !_windowHidden && QuickSaveBarEnabled;
        if (!inGame)
        {
            return;
        }

        Vector2 mouse = _stage.GetLocalMousePosition();
        bool near = !_pad.Active && mouse.X > 760 && mouse.X < 815 && mouse.Y >= 0 && mouse.Y < 600;
        float target = _quickLocked || near ? 770 : 802;
        _quickBar.Position = new Vector2(Mathf.MoveToward(_quickBar.Position.X, target, (float)delta * 300), 0);
    }

    private readonly List<SaveData> _choicePoints = new();

    private SaveData? _lastMessagePoint;
    private bool _restoring;

    private void RememberMessagePoint()
    {
        if (_restoring || _vm == null || _vm.InFunction || IsSystemScript(_vm.ScriptName))
        {
            return;
        }

        ulong from = _jumpToChoice ? Time.GetTicksUsec() : 0;
        _lastMessagePoint = CaptureSave(ipAdjust: 1);
        if (_jumpToChoice)
        {
            _jumpPointUsec += Time.GetTicksUsec() - from;
        }
    }

    private void RememberChoicePoint()
    {
        if (_lastMessagePoint == null || (_choicePoints.Count > 0 && ReferenceEquals(_choicePoints[^1], _lastMessagePoint)))
        {
            return;
        }

        _choicePoints.Add(_lastMessagePoint);
        AutosaveAtChoice();
        if (_choicePoints.Count > 20)
        {
            _choicePoints.RemoveAt(0);
        }
    }

    private void JumpToPreviousChoice()
    {
        if (_choicePoints.Count == 0)
        {
            Notice("これ以上戻れません");
            return;
        }

        SaveData point = _choicePoints[^1];
        Confirm(23, () =>
        {
            _choicePoints.RemoveAt(_choicePoints.Count - 1);
            RestoreSave(point);
            Notice("前の選択肢に戻りました");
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
        UpdateQuickConfig(delta);
        // Fork: en la serie A la barra de botones sigue en las opciones, como en el original.
        bool inGame = _vm != null && !IsSystemScript(_vm.ScriptName) && !_menuOpen && (_choiceBox.Visible == false || _a1Game);
        _controlBar.Visible = inGame && !_windowHidden;
        if (!inGame)
        {
            return;
        }

        Vector2 mouse = _stage.GetLocalMousePosition();
        bool near = !_pad.Active && mouse.Y > 555 && mouse.Y < 610 && mouse.X > 180 && mouse.X < 815;
        float target = _padBar || _barLocked || near ? 570 : 602;
        Vector2 position = _controlBar.Position;
        position.Y = Mathf.MoveToward(position.Y, target, (float)delta * 300);
        _controlBar.Position = position;
    }

    private void SetMessageHidden(bool hidden)
    {
        _windowHidden = hidden;
        if (hidden)
        {
            SetWindowVisible(false);
            _clickIcon.Visible = false;
            // Fork: como el original, ocultar también retrato, renglones y barras de botones.
            UpdateARules(false);
            UpdateAFace(false);
            _controlBar.Visible = false;
            _quickBar.Visible = false;
        }
        else if (_waitingClick)
        {
            SetWindowVisible(true);
            _clickIcon.Visible = !_screenTextActive;
        }
    }

    private void Slider(Control parent, int row, Vector2 origin, int configRow, int fallback, bool arrows = true)
    {
        object[] data = ButtonRow(row);
        Vector2 start = origin + new Vector2((int)data[0], (int)data[1]);
        int width = Math.Max((int)data[2], 20);
        var track = new PadController.Slider
        {
            Position = start + new Vector2(0, -10),
            Size = new Vector2(width, 20),
            MouseFilter = MouseFilterEnum.Stop,
        };
        parent.AddChild(track);
        AttachTip(track, (string)data[6]);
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

        track.Adjust = step => SetFrom(width * (ConfigValue(configRow, fallback) + step * 5) / 100f);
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
        if (!arrows)
        {
            Place();
            return;
        }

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

    private int _saveTab;
    private int _saveScroll;
    private bool _deleteMode;

    private void OpenSaveLoad(bool save, Action? onClosed)
    {
        if (save && !CanSave)
        {
            if (_choiceBox.Visible)
            {
                Notice("選択肢では使用できません");
            }
            else
            {
                Log("Saving works while a message is waiting for a click.");
            }

            return;
        }

        if (_mobile)
        {
            OpenPhoneSaveLoad(save, onClosed);
            return;
        }

        if (_originalGame)
        {
            OpenOriginalSaveLoad(save, onClosed);
            return;
        }

        // Fork: el modo borrar dura mientras el menú está abierto; al cerrarlo se quita.
        Action? closed = onClosed;
        onClosed = () =>
        {
            ResetSlotModes();
            closed?.Invoke();
        };
        Control menu = OpenMenu(onClosed);
        _menuRightClick = () =>
        {
            if (!_moveMode && !_deleteMode && !_renameMode)
            {
                return false;
            }

            // Con un guardado ya marcado para mover, primero se desmarca; si no, se apaga el modo.
            if (_moveMode && _moveFrom >= 0)
            {
                _moveFrom = -1;
            }
            else
            {
                ResetSlotModes();
            }

            OpenSaveLoad(save, onClosed);
            return true;
        };
        AddSlotModeHint(menu);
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
                _saveScroll = Math.Min(tab < 4 ? tab * 25 : 100, SaveListTotal - 10);
                OpenSaveLoad(save, onClosed);
            }, alternate: false);
        }

        // Fork: mover, borrar y renombrar, al guardar y al cargar, como en el original (filas 61-63).
        RowButton(tabs, 61, SlotToolOrigin, () =>
        {
            bool on = !_moveMode;
            ResetSlotModes();
            _moveMode = on;
            OpenSaveLoad(save, onClosed);
        }, alternate: !_moveMode);
        RowButton(tabs, 62, SlotToolOrigin, () =>
        {
            bool on = !_deleteMode;
            ResetSlotModes();
            _deleteMode = on;
            OpenSaveLoad(save, onClosed);
        }, alternate: !_deleteMode);
        RowButton(tabs, 63, SlotToolOrigin, () =>
        {
            bool on = !_renameMode;
            ResetSlotModes();
            _renameMode = on;
            OpenSaveLoad(save, onClosed);
        }, alternate: !_renameMode);

        // Fork: como el original, una sola lista (1-100 y luego los AUTO) que se recorre fila a fila con la
        // rueda, las flechas o arrastrando la barra; las pestañas solo saltan al principio de cada bloque.
        int maxTop = SaveListTotal - 10;
        _saveScroll = Math.Clamp(_saveScroll, 0, maxTop);
        _saveTab = _saveScroll >= 100 ? 4 : _saveScroll / 25;
        for (int row = 0; row < 10; row++)
        {
            int slot = _saveScroll + row;
            AddSaveRow(menu, save, slot, new Vector2(SaveRowX, 45 + row * 49), onClosed);
        }

        AddAScrollColumn(menu, _saveScroll, maxTop, 10, SaveListTotal, to =>
        {
            _saveScroll = to;
            OpenSaveLoad(save, onClosed);
        });
        AddSystemBar(menu);
    }

    // Fork: espacios AUTO de la serie A como el original: 20, solo los llena el autoguardado
    // (en rotación), no se puede guardar encima ni borrarlos, y al guardar se ven en rojo.
    private int AAutoSlots => _a1Game ? 20 : 10;

    // Espacios de la lista de guardar/cargar: 100 normales y luego los AUTO (los AUTO son los espacios 100+).
    private int SaveListTotal => 100 + AAutoSlots;

    // Fork: mover/borrar/renombrar van alineados encima de TÍTULO/SALIR/VOLVER (x 530/610/690), como en el original; la barra de pestañas está en x 10.
    private static readonly Vector2 SlotToolOrigin = new(-10, 0);

    // Fork: las filas van más a la izquierda, como en el original, para dejar aire antes de la barra de la derecha.
    private float SaveRowX => _a1Game || SStyleGame ? 4 : 15;
    private static bool IsAutoSlot(int slot) => slot >= 100 && slot < 200;

    private void AddSaveRow(Control menu, bool save, int slot, Vector2 position, Action? onClosed)
    {
        SaveData? data = ReadSlot(slot);
        TextureRect row = UiButton(menu, 56, position, () =>
        {
            if (_moveMode || _renameMode)
            {
                if (IsAutoSlot(slot))
                {
                    Notice("このデータは保護されています", NoticeKind.Error);
                }
                else if (_renameMode && data != null)
                {
                    AskSlotComment(slot, data, () => OpenSaveLoad(save, onClosed));
                }
                else if (_moveMode && _moveFrom < 0 && data != null)
                {
                    _moveFrom = slot;
                    OpenSaveLoad(save, onClosed);
                }
                else if (_moveMode && _moveFrom >= 0 && slot != _moveFrom)
                {
                    int from = _moveFrom;
                    Confirm(20, () =>
                    {
                        SwapSaveSlots(from, slot);
                        _moveFrom = -1;
                        OpenSaveLoad(save, onClosed);
                    });
                }

                return;
            }

            if (_deleteMode && data == null && !IsAutoSlot(slot))
            {
                return;
            }

            if (IsAutoSlot(slot) && (save || _deleteMode && data != null))
            {
                Notice("このデータは保護されています", NoticeKind.Error);
            }
            else if (_deleteMode && data != null)
            {
                Confirm(21, () =>
                {
                    DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath(SlotPath(slot, "json")));
                    DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath(SlotPath(slot, "png")));
                    DeleteOriginalSlotFile(slot);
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
                    AutosaveBeforeLoad();
                    RestoreSave(data);
                    LoadedNotice(slot);
                });
            }
            else if (slot >= 100)
            {
                // Fork: como el original, cargar un espacio vacío avisa en vez de no hacer nada.
                Notice("AUTO %d番にはセーブされていません", NoticeKind.Error, SlotNumber(slot));
            }
            else
            {
                Notice("%d番にはセーブされていません", NoticeKind.Error, SlotNumber(slot));
            }
        });

        if (_a1Game || SStyleGame)
        {
            DrawASlot(menu, slot, data, position);
            // Fork: al pasar el ratón, la vista previa debajo de la fila (o encima si no cabe), pegada a la derecha.
            float below = position.Y + 38;
            float previewY = below + SlotPreviewSize.Y > 560 ? position.Y - SlotPreviewSize.Y + 6 : below;
            row.MouseEntered += () => ShowSlotPreview(menu, slot, data, new Vector2(770 - SlotPreviewSize.X, previewY));
            row.MouseExited += HideSlotPreview;
        }
        else
        {
            DrawSlotDefault(menu, slot, data, position);
        }

        // Fork: los AUTO van en rosa al guardar y al cargar, como en el original, para distinguirlos de los normales.
        // Como el original: en modo borrar las filas no cambian; solo los AUTO van en rosa.
        if (IsAutoSlot(slot))
        {
            row.Modulate = new Color(1f, 0.62f, 0.68f);
        }

        // El guardado marcado para mover usa la placa "marcada" de la interfaz (anim 57).
        if (slot == _moveFrom && _moveMode && UiTexture(UiAnim(57)) is var marked && marked != null)
        {
            row.Texture = marked.Value.Texture;
        }
    }

    private void DrawSlotDefault(Control menu, int slot, SaveData? data, Vector2 position)
    {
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
    }

    // Fork: espacio de guardado de la serie A como el original (SE): número en la pestaña, miniatura
    // pegada, la línea en grande con la fuente de mensajes y la fecha a la derecha en amarillo;
    // los vacíos, « NO DATA » centrado en rojo.
    // Fork: centro horizontal de la casilla del número (medido sobre la A-3).
    private const float SlotNumberCenter = 14f;

    private void DrawASlot(Control menu, int slot, SaveData? data, Vector2 position)
    {
        // Fork: el número con las mismas cifras en imagen que la barra rápida; en los AUTO, "AUTO" encima.
        bool auto = IsAutoSlot(slot);
        string digits = (auto ? slot - 99 : slot + 1).ToString();
        float digitX = position.X + SlotNumberCenter - (digits.Length - 1) * 4.5f;
        float digitY = position.Y + (auto ? 31 : 24);
        foreach (char digit in digits)
        {
            // Cifras normales 58-67 y de AUTO (rojas) 68-77; 78 es la etiqueta "AUTO".
            UiPicture(menu, UiAnim((auto ? 68 : 58) + (digit - '0')), new Vector2(digitX, digitY));
            digitX += 9;
        }

        if (auto)
        {
            UiPicture(menu, UiAnim(78), position + new Vector2(SlotNumberCenter, 16));
        }

        if (data == null)
        {
            Label empty = SlotText(menu, "«  NO  DATA  »", position + new Vector2(36, 9), 19,
                SlotNoDataColor, Colors.Black, new Vector2(700, 28));
            empty.HorizontalAlignment = HorizontalAlignment.Center;
            return;
        }

        if (SlotThumbnail(slot) is Image thumbnail)
        {
            thumbnail.Resize(50, 38, Image.Interpolation.Bilinear);
            menu.AddChild(new ColorRect { Color = new Color(0.2f, 0.17f, 0.1f), Position = position + new Vector2(35, 5), Size = new Vector2(52, 40), MouseFilter = MouseFilterEnum.Ignore });
            menu.AddChild(new TextureRect { Texture = ImageTexture.CreateFromImage(thumbnail), Position = position + new Vector2(36, 6), MouseFilter = MouseFilterEnum.Ignore });
        }

        string line = (data.Comment.Length > 0 ? data.Comment : data.Text).Replace("\n", " ").Replace("\u3000", " ").Trim();
        // El texto se corta antes de la fecha, como en el original.
        var clip = new Control { Position = position + new Vector2(93, 7), Size = new Vector2(446, 34), ClipContents = true, MouseFilter = MouseFilterEnum.Ignore };
        menu.AddChild(clip);
        bool choice = line.StartsWith('【') || line.StartsWith('[');
        // Fork: opciones en amarillo; diálogo con el color de quien habla; narración en blanco (como la A-3 suelta).
        Color lineColour = choice ? SlotYellow
            : SpeakerTextColor(data.NameKey.Length > 0 ? data.NameKey : data.Name) is Color speaker ? speaker : Colors.White;
        Label text = SlotText(clip, line, new Vector2(4, 2), 21, lineColour, Colors.Black, new Vector2(900, 30), MessageFont);
        text.ClipText = false;
        Label date = SlotText(menu, data.Date, position + new Vector2(556, 11), 17,
            SlotYellow, Colors.Black, new Vector2(175, 26), MessageFont);
        date.HorizontalAlignment = HorizontalAlignment.Right;
    }

    // Fork: colores de los slots medidos en el original (A-4 / Steam): amarillo y « NO DATA » naranja, borde negro.
    private static readonly Color SlotYellow = new(0.96f, 0.96f, 0.22f);
    private static readonly Color SlotNoDataColor = new(0.93f, 0.48f, 0.17f);

    private Label SlotText(Control parent, string text, Vector2 position, int size, Color color, Color outline, Vector2 box, Font? font = null)
    {
        Label label = UiLabel(parent, text, position, size, box);
        label.VerticalAlignment = VerticalAlignment.Center;
        if (font != null)
        {
            label.AddThemeFontOverride("font", font);
        }

        label.AddThemeColorOverride("font_color", color);
        label.AddThemeColorOverride("font_outline_color", outline);
        label.AddThemeConstantOverride("outline_size", 4);
        label.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, 0));
        return label;
    }

    private int _configTab;
    private static readonly Vector2 AConfigTabs = new(2, 536);
    private float _configScroll;

    private static readonly (int First, int Last)[][] ConfigRows =
    {
        new[] { (88, 166) },
        new[] { (167, 210), (261, 308) },
        new[] { (211, 221), (309, 384) },
        new[] { (222, 260) },
    };

    private void OpenConfig(Action? onClosed)
    {
        if (_mobile)
        {
            OpenPhoneConfig(onClosed);
            return;
        }

        if (_originalGame)
        {
            OpenOriginalConfig(onClosed);
            return;
        }

        Control menu = OpenMenu(onClosed);
        UiPicture(menu, 90, new Vector2(10, 5));
        // Fork: en la serie A la barra va abajo como en el original: pestañas a la izquierda y
        // RESTAURAR (fila 68) a la derecha. Arriba, en x=390, ese botón quedaba fuera de la pantalla.
        var tabs = new Control { Position = _a1Game ? AConfigTabs : new Vector2(390, 5), MouseFilter = MouseFilterEnum.Ignore };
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

        float viewHeight = _a1Game ? AConfigTabs.Y - 42 : 525;
        var view = new Control { Position = new Vector2(15, 40), Size = new Vector2(770, viewHeight), ClipContents = true, MouseFilter = MouseFilterEnum.Pass };
        menu.AddChild(view);
        var page = new Control { MouseFilter = MouseFilterEnum.Ignore };
        view.AddChild(page);
        float height;
        if (_configTab != 0 || !TryBuildSystemMenu(page, () => OpenConfig(onClosed), out height))
        {
            height = BuildConfigPage(page, onClosed);
        }

        _configScroll = Mathf.Clamp(_configScroll, 0, Math.Max(0, height - viewHeight));
        page.Position = new Vector2(0, -_configScroll);
        view.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true } wheel &&
                wheel.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown)
            {
                view.AcceptEvent();
                float step = wheel.ButtonIndex == MouseButton.WheelUp ? -60 : 60;
                _configScroll = Mathf.Clamp(_configScroll + step, 0, Math.Max(0, height - viewHeight));
                page.Position = new Vector2(0, -_configScroll);
            }
        };
        AddSystemBar(menu);
    }

    private bool _aConfigRowsTraced;

    private float BuildConfigPage(Control page, Action? onClosed)
    {
        TextureRect background = UiPicture(page, 84 + _configTab, Vector2.Zero);
        float height = background.Texture?.GetHeight() ?? 525;
        if (_configTab == 1 && !_a1Game && !SStyleGame)
        {
            AddTextSizeRowS(page, () => OpenConfig(onClosed));
        }
        else if (_configTab == 1)
        {
            AddFontNameRowA(page, () => OpenConfig(onClosed));
        }

        if (_configTab == 0 && !_a1Game)
        {
            AddLanguageRow(page);
        }

        var groups = new Dictionary<int, List<int>>();
        foreach (var (first, last) in _a1Game ? A1ConfigRanges[_configTab] : ConfigRows[_configTab])
        {
            for (int at = first; at <= last; at++)
            {
                int row = _a1Game ? A1PortRow(at) : at;
                if (_a1Game && _configTab == 0 && WindowSizeAvailable && at >= A1WindowSizeFirst && at <= A1WindowSizeLast)
                {
                    continue;
                }

                object[] data = ButtonRow(row);
                if (_a1Game && _configTab == 1 && !_aConfigRowsTraced)
                {
                    Trace($"##   fila MESSAGE {at}->{row}: ({data[0]}, {data[1]}) {data[2]} pic {data[3]} {data[4]} {data[5]} \"{data[6]}\"");
                }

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
                // Fork: en S la barra del texto de prueba es una fila sin imagen propia (solo la del
                // cursor, 249); el recuadro sale de esa imagen centrada en la posición de la fila.
                else if (SStyleGame && _configTab == 1 && (int)data[3] < 0 && (int)data[4] < 0 && (int)data[1] != 640 &&
                         UiTexture((int)data[5]) is { } bar)
                {
                    AddAConfigSample(page, new Rect2(new Vector2((int)data[0], (int)data[1]) + bar.Origin, bar.Texture.GetSize()));
                }
                else if ((int)data[3] >= 0 && !AddColorReset(page, row, data, () => OpenConfig(onClosed)))
                {
                    TextureRect picture = UiPicture(page, (int)data[3], new Vector2((int)data[0], (int)data[1]));
                    picture.TooltipText = (string)data[6];
                    if (_configTab == 1 && (int)data[1] == 640 && CanPickFont)
                    {
                        int step = (int)data[0] < 470 ? -1 : 1;
                        OnLeftClick(picture, () => StepMessageFont(step, () => OpenConfig(onClosed)));
                    }
                    if (_a1Game && _configTab == 1 && picture.Texture?.GetWidth() >= 600)
                    {
                        AddAConfigSample(page, picture);
                    }
                }
            }
        }

        foreach (List<int> group in groups.Values)
        {
            AddRadioGroup(page, group, () => OpenConfig(onClosed));
        }

        if (_a1Game && _configTab == 1)
        {
            _aConfigRowsTraced = true;
        }

        AddExitSkitRows(page, _configTab, () => OpenConfig(onClosed));

        if (_a1Game && _configTab == 1)
        {
            AddAConfigSample(page, AConfigSampleBox);
        }

        if (_configTab == 1)
        {
            AddColorNames(page);
        }

        if (_configTab == 0 && _a1Game)
        {
            height += AddA1LanguageRow(page, background);
        }

        if (_configTab == 0)
        {
            height += AddWindowSizeRowS(page, background, () => OpenConfig(onClosed));
        }

        return height;
    }

    private void AddCheckBox(Control page, int row)
    {
        object[] data = ButtonRow(row);
        var at = new Vector2((int)data[0], (int)data[1]);
        int fallback = row == RowAllOtherColor ? 0 : 1;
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

    private void OpenBacklog()
    {
        if (_backlog.Count == 0)
        {
            Notice("バックログが存在しません");
            return;
        }

        if (_mobile)
        {
            OpenPhoneBacklog();
            return;
        }

        if (_originalGame)
        {
            OpenOriginalBacklog();
            return;
        }

        // Fork: Majikoi S tiene el mismo backlog que los A (filas, 【nombre】, icono de voz, barra).
        if (_a1Game || SStyleGame)
        {
            OpenABacklog();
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
                LogEntry clicked = entry;
                line.MouseFilter = MouseFilterEnum.Pass;
                line.TooltipText = _system.Language == MajikoiRPlus.Game.LanguagePacks.Japanese ? "この行に戻る" : "Go back to this line";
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

    private int _extraMode;
    private int _extraPage;
    private Action? _extraClosed;

    private void OpenExtraMode(int mode, Action? onClosed)
    {
        _extraClosed = onClosed;
        _extraPage = 0;
        ShowExtraMode(mode);
    }

    private void ShowExtraMode(int mode)
    {
        _extraMode = mode;
        _menuClosed = null;
        if (_mobile)
        {
            OpenPhoneExtra(mode);
            return;
        }

        Control menu = OpenMenu(() =>
        {
            _extraMode = 0;
            Action? closed = _extraClosed;
            _extraClosed = null;
            closed?.Invoke();
        }, dim: false);
        AddExtraBackground(menu);
        if (_originalGame && mode == 1)
        {
            menu.AddChild(new ColorRect { Size = Screen, Color = new Color(0.02f, 0.1f, 0.09f, 0.32f), MouseFilter = MouseFilterEnum.Ignore });
        }
        int title = mode switch { 1 => 91, 2 => 92, 4 => 93, _ => 94 };
        // Fork: modo música de la serie A con la disposición del original (título arriba a la
        // izquierda, pestañas arriba a la derecha, barra de sonido abajo y sin EXIT).
        bool aMusic = AExtras;
        UiPicture(menu, UiAnim(title), _originalGame || aMusic ? Vector2.Zero : new Vector2(10, 5));

        if (TitleGallery && mode is 1 or 4)
        {
            if (mode == 4) BuildReplayMode(menu);
            else BuildCgMode(menu);
            if (_game?.Edition == OriginalEdition.Patched)
            {
                int next = mode == 1 ? 4 : 1;
                int row = UiRow(next == 4 ? 82 : 80);
                RowButton(menu, row, new Vector2(320 - (int)ButtonRow(row)[0], 568), () =>
                {
                    _extraPage = 0;
                    ShowExtraMode(next);
                });
            }
            RowButton(menu, 29, new Vector2(SystemInt(190, 505), 570), CloseMenu);
            return;
        }

        var bar = new Control
        {
            // Fork: en el original las pestañas van arriba a la derecha (x de system.dat 196), como en Steam.
            Position = _originalGame ? new Vector2(SystemInt(196, 448), 0) : aMusic ? new Vector2(370, 2) : new Vector2(150, 570),
            MouseFilter = MouseFilterEnum.Ignore,
        };
        menu.AddChild(bar);
        UiPicture(bar, UiAnim(55), Vector2.Zero);
        int[] modes = { 1, 2, 4, 8 };
        for (int i = 0; i < 4; i++)
        {
            int target = modes[i];
            if (target == 4 && _game?.Edition == OriginalEdition.Unpatched) continue;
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
            // Fork: sin EXIT/BACK aparte; la barra de sonido (✕, ◀◀, ▶, ▶▶, ■, BACK) como en Steam y en los A.
            if (mode != 2 || !AMusicMode)
            {
                AddASoundBar(menu);
            }
        }
        else if (!aMusic)
        {
            AddSystemBar(menu, allowTitle: false);
        }
        else if (mode is 1 or 4)
        {
            // CG y Replay también llevan la barra de sonido completa, como el original.
            AddASoundBar(menu);
        }
    }

    private void PageButtons(Control menu, int pages, Action<int> show)
    {
        if (AExtras)
        {
            // Serie A: la columna de la derecha con flechas y barra, una página por paso.
            AddAScrollColumn(menu, _extraPage, Math.Max(0, pages - 1), 1, Math.Max(1, pages), show);
            return;
        }

        if (_originalGame)
        {
            AddExtraScroll(menu, _extraPage, Math.Max(0, pages - 1), 1, Math.Max(1, pages), show);
            return;
        }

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

    private readonly Dictionary<string, ImageTexture> _thumbnails = new(StringComparer.OrdinalIgnoreCase);

    private ImageTexture? Thumbnail(string file, int? visualId = null)
    {
        if (_thumbnails.TryGetValue(file, out ImageTexture? cached))
        {
            return cached;
        }

        Image? image = visualId is int id ? VisualImage(id) : _game?.LoadImage(file);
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
        // Fork: el original va en la rejilla de Steam (system.dat 276: 5x4 desde 12,64).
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
                UiButton(menu, UiAnim(256), at, () => Notice("一度も見たことがないＣＧです"));
            }
            else
            {
                ImageTexture? thumb = Thumbnail($"cg:{open[0]}", open[0]);
                var picture = new TextureRect { Texture = thumb, Position = at, Size = new Vector2(144, 108), MouseFilter = MouseFilterEnum.Stop };
                menu.AddChild(picture);
                Label? count = null;
                Tween? blink = null;
                picture.MouseEntered += () =>
                {
                    picture.SelfModulate = new Color(1.25f, 1.25f, 1.25f);
                    // Fork: como Steam, la miniatura destella y muestra cuántas variantes se han visto.
                    if (count != null)
                    {
                        count.Visible = true;
                    }

                    blink?.Kill();
                    blink = picture.CreateTween().SetLoops();
                    blink.TweenProperty(picture, "self_modulate", new Color(1.55f, 1.55f, 1.55f), 0.18);
                    blink.TweenProperty(picture, "self_modulate", Colors.White, 0.18);
                };
                picture.MouseExited += () =>
                {
                    blink?.Kill();
                    blink = null;
                    picture.SelfModulate = Colors.White;
                    if (count != null)
                    {
                        count.Visible = false;
                    }
                };
                picture.GuiInput += @event =>
                {
                    if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
                    {
                        picture.AcceptEvent();
                        ViewCg(open);
                    }
                };
                UiPicture(menu, UiAnim(257), at);
                count = UiLabel(menu, $"{open.Count}/{variants.Count}", at + new Vector2(0, 80), 20, new Vector2(138, 26));
                count.HorizontalAlignment = HorizontalAlignment.Right;
                count.AddThemeColorOverride("font_color", new Color(1f, 0.84f, 0.3f));
                count.AddThemeColorOverride("font_outline_color", new Color(0.35f, 0.12f, 0.02f));
                count.AddThemeConstantOverride("outline_size", 6);
                count.MouseFilter = MouseFilterEnum.Ignore;
                count.Visible = false;
                continue;
            }

            UiPicture(menu, UiAnim(257), at);
        }

        PageButtons(menu, pages, ReopenExtra);
    }

    private Action<bool>? _cgInput;

    private void ViewCg(List<int> visuals)
    {
        Control? parent = _mobile ? _phoneMenu : _menu;
        if (parent == null || _cgInput != null)
        {
            return;
        }

        var viewer = new ColorRect { Color = Colors.Black, MouseFilter = MouseFilterEnum.Stop, ZIndex = 300 };
        viewer.SetAnchorsPreset(LayoutPreset.FullRect);
        var shown = new TextureRect
        {
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        shown.SetAnchorsPreset(LayoutPreset.FullRect);
        viewer.AddChild(shown);
        parent.AddChild(viewer);
        int index = 0;

        void AdvanceCg(bool advance)
        {
            while (advance && index < visuals.Count)
            {
                if (VisualImage(visuals[index++]) is Image picture)
                {
                    shown.Texture = _mobile ? ImageTexture.CreateFromImage(picture) : Upscaler.Texture(picture);
                    return;
                }
            }

            _cgInput = null;
            viewer.Hide();
            viewer.QueueFree();
        }

        viewer.TreeExiting += () =>
        {
            if (_cgInput == AdvanceCg) _cgInput = null;
        };
        viewer.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true } click)
            {
                viewer.AcceptEvent();
                AdvanceCg(click.ButtonIndex == MouseButton.Left);
            }
        };
        _cgInput = AdvanceCg;
        AdvanceCg(true);
    }

    private int _musicTrack = -1;

    private void BuildMusicMode(Control menu)
    {
        DatTable? order = _game?.MusicMode;
        int count = order?.Rows.Count ?? 0;
        bool aList = AMusicMode && order != null;
        if (aList)
        {
            BuildAMusicList(menu, order!, count);
        }

        ExtraGrid grid = ListGrid(282);
        int perPage = aList ? 0 : grid.PerPage;
        int pages = (count + Math.Max(1, perPage) - 1) / Math.Max(1, perPage);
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
                else
                {
                    Notice("一度も聞いたことがない曲です");
                }
            });
            if (!open)
            {
                button.Modulate = new Color(1, 1, 1, 0.5f);
            }

            string title = open ? _game!.BgmTitle(bgm) : "？？？";
            UiLabel(menu, $"{index + 1:00}  {title}", at + new Vector2(14, 7), 16, new Vector2(330, 22));
        }

        if (aList)
        {
            AddASoundBar(menu);
            return;
        }

        var bar = new Control
        {
            Position = _originalGame ? new Vector2(SystemInt(198, 480), 570) : aList ? ASoundBarAt : new Vector2(460, 530),
            MouseFilter = MouseFilterEnum.Ignore,
        };
        menu.AddChild(bar);
        UiPicture(bar, UiAnim(53), Vector2.Zero);
        RowButton(bar, UiRow(70), Vector2.Zero, () => StepMusic(-1));
        RowButton(bar, UiRow(71), Vector2.Zero, () => PlayMusicTrack(Math.Max(0, _musicTrack)));
        RowButton(bar, UiRow(72), Vector2.Zero, () => StepMusic(1));
        RowButton(bar, UiRow(73), Vector2.Zero, () =>
        {
            _bgm.Stop();
            RefreshAMusicNames();
        });
        RowButton(bar, UiRow(74), Vector2.Zero, CloseMenu);
        if (!aList)
        {
            PageButtons(menu, pages, ReopenExtra);
        }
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
        RefreshAMusicNames();
    }

    private void StepMusic(int step)
    {
        DatTable? order = _game?.MusicMode;
        if (order == null)
        {
            return;
        }

        // Fork: sin pista elegida en el modo música, se parte de la que está sonando.
        if (_musicTrack < 0)
        {
            _musicTrack = MusicRowOf(_bgmNumber);
            if (_musicTrack < 0)
            {
                _musicTrack = step > 0 ? -1 : 0;
            }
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

    private int MusicRowOf(int bgm)
    {
        DatTable? order = _game?.MusicMode;
        for (int r = 0; order != null && bgm >= 0 && r < order.Rows.Count; r++)
        {
            if (order.Rows[r][0] is int value && value == bgm)
            {
                return r;
            }
        }

        return -1;
    }

    // ▶: si no suena nada, vuelve a poner la última pista (la de la lista o la que sonaba, p. ej. la del título).
    private void ResumeMusic()
    {
        if (_bgm.Playing)
        {
            return;
        }

        if (_musicTrack >= 0)
        {
            PlayMusicTrack(_musicTrack);
        }
        else if (_bgmNumber >= 0)
        {
            PlayBgm(_bgmNumber);
            RefreshAMusicNames();
        }
        else
        {
            StepMusic(1);
        }
    }

    private void BuildReplayMode(Control menu)
    {
        DatTable? scenes = _game?.Scenes;
        int count = scenes?.Rows.Count ?? 0;
        // Fork: rejilla de Steam también en Replay (system.dat 288: 5x4).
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
            bool open = visuals.Any(VisualSeen) || ScriptArray(_originalGame ? OgReplays : 80, index) != 0;
            Vector2 at = grid.At(i, columnFirst: false);
            if (!open || visuals.Count == 0)
            {
                UiButton(menu, UiAnim(258), at, () => Notice("一度も見たことがないシーンです"));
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

    private void BuildEventMode(Control menu)
    {
        DatTable? events = _game?.Events;
        int count = events?.Rows.Count ?? 0;
        if (_originalGame && events != null)
        {
            BuildOgEventList(menu, events, count);
            return;
        }

        if (AExtras && events != null)
        {
            BuildAEventList(menu, events, count);
            return;
        }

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
                else
                {
                    Notice("一度も見たことがないイベントです");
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
        if (_originalGame && mode == 4)
        {
            ResetScreen();
            ResetOriginalScreen();
            LoadScript(file, entry);
            return;
        }

        LoadScript(file, 0);
        _vm?.SetInt(297, entry);
    }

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

        if (_originalGame && _extraMode == 4)
        {
            Callable.From(() => LoadScript("System.bin", 14)).CallDeferred();
            return true;
        }

        string modeScript = _extraMode == 4 ? "ReplayMode.bin" : "EventMode.bin";
        Callable.From(() => LoadScript(modeScript, 1)).CallDeferred();
        return true;
    }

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
