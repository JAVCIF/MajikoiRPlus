using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Godot;
using MajikoiRPlus.Game;
using Nexas.Formats;
using Nexas.Runtime;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer : Control, INexasHost
{
    public const string RunFile = "user://maji_run.txt";
    public const string ResumeFile = "user://maji_resume.json";

    public static string? LaunchDirectory { get; set; }

    public static string? LaunchLanguage { get; set; }

    public const string ScenePath = "res://scenes/player/ScenePlayer.tscn";

    private bool InGameWindow => GetWindow() != GetTree().Root;

    private void RestartPlayer()
    {
        LaunchDirectory ??= _gameDirectory;
        if (!InGameWindow)
        {
            GetTree().ReloadCurrentScene();
            return;
        }

        Window host = GetWindow();
        var scene = GD.Load<PackedScene>(ScenePath);
        Callable.From(() =>
        {
            host.RemoveChild(this);
            QueueFree();
            host.AddChild(scene.Instantiate());
        }).CallDeferred();
    }
    private const string BootScript = "System.bin";
    private static readonly Vector2 Screen = new(800, 600);
    private static readonly Regex VoiceTag = new(@"@v([A-Za-z0-9_]+)", RegexOptions.Compiled);
    private static readonly Regex ContinuationEnd = new(@"(@[wt][0-9]{1,4})*@k\s*$", RegexOptions.Compiled);

    private GameData? _game;
    private NexasVm? _vm;

    private Control _stage = null!;
    private Node2D _layers = null!;
    private Sprite2D _window = null!;
    private ColorRect _fade = null!;
    private Label _messageText = null!;
    private Label _nameText = null!;
    private Sprite2D _clickIcon = null!;
    private Font _font = null!;

    private Font? _proportionalFont;

    private bool PlusEnglish => _plusGame && _system.Language == LanguagePacks.English;

    private Font MessageFont => UserFont is Font chosen ? chosen
        : UseGrisaia && GrisaiaFont is Font grisaia ? grisaia
        : PlusEnglish ? _proportionalFont ??= LoadProportionalFont() : _font;

    // Fork: GrisaiaCustom en inglés y español (en japonés, la fuente del juego). Los parches en español
    // codifican tildes, ñ y ¡¿ como katakana de medio ancho (ｧ ｪ ﾃ ﾚ…) y GameData los pasa a letras
    // reales; la fuente trae las dos formas apuntando al mismo dibujo, así que sale bien de ambas.
    private bool UseGrisaia => !_originalGame && _system.Language is LanguagePacks.English or LanguagePacks.Spanish;

    private Font? _grisaiaFont;
    private bool _grisaiaTried;

    private Font? GrisaiaFont
    {
        get
        {
            if (!_grisaiaTried)
            {
                _grisaiaTried = true;
                _grisaiaFont = LoadGrisaiaFont();
            }

            return _grisaiaFont;
        }
    }

    // Orden de búsqueda: user://fonts, junto al ejecutable, y la copia incluida en el proyecto.
    // Así se puede cambiar la fuente sin recompilar.
    private Font? LoadGrisaiaFont()
    {
        const string fileName = "GrisaiaCustom.ttf";
        string exeDir = System.IO.Path.GetDirectoryName(OS.GetExecutablePath()) ?? "";
        foreach (string path in new[]
                 {
                     ProjectSettings.GlobalizePath("user://fonts/" + fileName),
                     System.IO.Path.Combine(exeDir, fileName),
                 })
        {
            if (!System.IO.File.Exists(path))
            {
                continue;
            }

            var file = new FontFile();
            if (file.LoadDynamicFont(path) == Error.Ok)
            {
                Trace($"## message font: {path}");
                return WithGrisaiaFallbacks(file);
            }
        }

        const string bundled = "res://assets/fonts/" + fileName;
        if (ResourceLoader.Exists(bundled) && ResourceLoader.Load<FontFile>(bundled) is FontFile packed)
        {
            Trace("## message font: " + bundled);
            return WithGrisaiaFallbacks(packed);
        }

        Log("GrisaiaCustom.ttf not found; using the system font");
        return null;
    }

    // Lo que GrisaiaCustom no tenga (p. ej. comillas tipográficas) cae a la fuente del sistema.
    private Font WithGrisaiaFallbacks(FontFile file)
    {
        file.Antialiasing = TextServer.FontAntialiasing.Gray;
        Godot.Collections.Array<Font> fallbacks = file.Fallbacks;
        if (!fallbacks.Contains(_font))
        {
            fallbacks.Add(_font);
            file.Fallbacks = fallbacks;
        }

        return MajikoiRPlus.Game.FontFallback.Cjk(file);
    }

    private Font LoadProportionalFont()
    {
        string windows = System.Environment.GetEnvironmentVariable("WINDIR") ?? "C:\\Windows";
        string path = System.IO.Path.Combine(windows, "Fonts", "msgothic.ttc");
        if (System.IO.File.Exists(path))
        {
            var file = new FontFile();
            if (file.LoadDynamicFont(path) == Error.Ok)
            {
                int faces = (int)file.GetFaceCount();
                int chosen = -1;
                foreach (int face in new[] { 2, 1 })
                {
                    if (face >= faces)
                    {
                        continue;
                    }

                    file.SetFaceIndex(0, face);
                    float narrow = file.GetStringSize("iiiiiiiiii", HorizontalAlignment.Left, -1, 22).X;
                    float wide = file.GetStringSize("WWWWWWWWWW", HorizontalAlignment.Left, -1, 22).X;
                    if (narrow < wide * 0.7f)
                    {
                        chosen = face;
                        break;
                    }
                }

                if (chosen >= 0)
                {
                    file.SetFaceIndex(0, chosen);
                    Trace($"## message font: face {chosen} of {faces} in {path} (proportional)");
                    return MajikoiRPlus.Game.FontFallback.Cjk(file);
                }

                Trace($"## message font: no proportional face among {faces} in {path}");
            }
        }

        var system = new SystemFont { FontNames = new[] { "Meiryo UI", "Yu Gothic UI", "Segoe UI", "sans-serif" } };
        Trace("## message font: system font lookup (Meiryo UI)");
        return MajikoiRPlus.Game.FontFallback.Cjk(system);
    }

    private readonly List<(int Pattern, int Duration)> _clickFrames = new();
    private readonly List<Texture2D> _clickTextures = new();
    private int _clickFrame;
    private double _clickTime;
    private VBoxContainer _choiceBox = null!;
    private Label _log = null!;

    private readonly Dictionary<int, Sprite2D> _layerSprites = new();
    private readonly Dictionary<int, Sprite2D> _stands = new();
    private readonly Dictionary<int, AudioStreamPlayer> _se = new();
    private AudioStreamPlayer _bgm = null!;
    private AudioStreamPlayer _voice = null!;
    private readonly List<Tween> _waitTweens = new();
    private readonly List<string> _choices = new();
    private readonly HashSet<int> _unhandled = new();
    private int _messageArg0;
    private bool _ogAppendNoName;
    private readonly List<string> _logLines = new();

    private string _speaker = "";
    private string _speakerKey = "";
    private bool _waitingClick;
    private bool _waitingButton;
    private bool _waitingVoice;
    private readonly HashSet<int> _buttons = new();
    private readonly Dictionary<int, Image> _layerImages = new();
    private int _hoverButton = -1;
    private bool _waitingEffects;
    private double _skipHeld;

    public override void _Ready()
    {
        MajikoiRPlus.Game.TouchSparkles.Attach(this);
        MajikoiRPlus.Game.FontFallback.Cjk(ThemeDB.FallbackFont);
        if (!InGameWindow)
        {
            Window root = GetTree().Root;
            root.ContentScaleSize = new Vector2I(800, 600);
            root.ContentScaleAspect = Window.ContentScaleAspectEnum.Keep;
        }

        PrepareMobileWindow();
        OpenDebugRun();
        BuildUi();
        ShotDebugSetup();
        AttachController();
        string? sDirectory = GameData.FindSDirectory();
        string? originalDirectory = GameData.FindOriginalDirectory();
        string? a1Directory = GameData.FindA1Directory();
        string? a2Directory = GameData.FindA2Directory();
        string? a3Directory = GameData.FindA3Directory();
        string? a4Directory = GameData.FindA4Directory();
        string? a5Directory = GameData.FindA5Directory();
        string? plusDirectory = GameData.FindPlusDirectory();
        string? sparkDirectory = GameData.FindSparkDirectory();
        var games = new List<(string Name, string Directory)>();
        if (sDirectory != null)
        {
            games.Add(("Majikoi! S", sDirectory));
        }

        if (originalDirectory != null)
        {
            games.Add(("Majikoi!", originalDirectory));
        }

        if (a1Directory != null)
        {
            games.Add(("Majikoi! A-1", a1Directory));
        }

        if (a2Directory != null)
        {
            games.Add(("Majikoi! A-2", a2Directory));
        }

        if (a3Directory != null)
        {
            games.Add(("Majikoi! A-3", a3Directory));
        }

        if (a4Directory != null)
        {
            games.Add(("Majikoi! A-4", a4Directory));
        }

        if (a5Directory != null)
        {
            games.Add(("Majikoi! A-5", a5Directory));
        }

        if (plusDirectory != null)
        {
            games.Add(("Majikoi! Plus", plusDirectory));
        }

        if (sparkDirectory != null)
        {
            games.Add(("Majikoi! Spark", sparkDirectory));
        }

        string? launch = LaunchDirectory;
        LaunchDirectory = null;
        string[] lastLines = FileAccess.FileExists(LastGameFile) ? FileAccess.GetFileAsString(LastGameFile).Trim().Split('\n') : System.Array.Empty<string>();
        string? last = lastLines.Length > 0 ? lastLines[0].Trim() : null;
        // Fork: segunda línea = juego de la Special Edition (1..5) que estaba abierto.
        int lastSe = lastLines.Length > 1 && int.TryParse(lastLines[1].Trim(), out int se) ? se : 0;
        if (launch != null && !FileAccess.FileExists(ResumeFile))
        {
            BeginGame(launch);
        }
        else if (last != null && games.Exists(game => game.Directory == last))
        {
            GameData.SeGame = lastSe;
            BeginGame(last);
        }
        else
        {
            BeginGame(sDirectory ?? originalDirectory ?? a1Directory ?? a2Directory ?? a3Directory ?? a4Directory ?? a5Directory ?? plusDirectory ?? sparkDirectory);
        }
    }

    private const string LastGameFile = "user://maji_game.txt";

    private string? _gameDirectory;

    private void ApplyGameIcon(bool restore = false)
    {
        if (OS.HasFeature("mobile"))
        {
            return;
        }

        Image? icon = restore ? null : GameIcon.ForDirectory(_gameDirectory);
        if (icon == null && restore && ResourceLoader.Exists("res://icon.svg"))
        {
            icon = GD.Load<Texture2D>("res://icon.svg").GetImage();
        }

        if (icon != null)
        {
            DisplayServer.SetIcon(icon);
        }
    }

    private void BeginGame(string? directory)
    {
        _gameDirectory = directory;
        if (GameData.IsSpecialEdition(directory) && GameData.SeGame == 0)
        {
            foreach (int n in GameData.SeGames(directory!))
            {
                GameData.SeGame = n;
                break;
            }
        }
        else if (!GameData.IsSpecialEdition(directory))
        {
            GameData.SeGame = 0;
        }

        ApplyGameIcon();
        _originalGame = directory != null && GameData.IsOriginalGame(directory);
        if (!InGameWindow)
        {
            GetTree().AutoAcceptQuit = false;
        }

        _plusGame = !_originalGame && directory != null && GameData.IsPlusGame(directory);
        _sparkGame = !_originalGame && GameData.IsSparkGame(directory);
        _a5Game = !_originalGame && directory != null && (GameData.IsA5Game(directory) || _plusGame || _sparkGame);
        _seEngine = !_originalGame && GameData.SeGame > 0 && GameData.IsSpecialEdition(directory);
        _a4Game = !_originalGame && directory != null && (GameData.IsA4Game(directory) || _a5Game);
        _a3Game = !_originalGame && directory != null && (GameData.IsA3Game(directory) || _a4Game);
        _a2Game = !_originalGame && directory != null && GameData.IsA2Game(directory);
        _a1Game = !_originalGame && directory != null && (GameData.IsA1Game(directory) || _a2Game || _a3Game);
        if (directory != null)
        {
            using var file = FileAccess.Open(LastGameFile, FileAccess.ModeFlags.Write);
            file?.StoreString(GameData.SeGame > 0 ? $"{directory}\n{GameData.SeGame}" : directory);
        }

        LoadSystemData();
        string? launchLanguage = LaunchLanguage;
        LaunchLanguage = null;
        bool dramaCd = GameData.DramaCdNumber(_gameDirectory) > 0;
        if ((!_originalGame || dramaCd) && launchLanguage == LanguagePacks.Spanish && !LanguagePacks.SpanishFor(_gameDirectory))
        {
            launchLanguage = LanguagePacks.English;
        }

        if ((!_originalGame || dramaCd) && launchLanguage != null && _system.Language != launchLanguage)
        {
            _system.Language = launchLanguage;
            SaveSystemData();
        }
        else if (_originalGame && !dramaCd && launchLanguage != null)
        {
            string wanted = launchLanguage == LanguagePacks.Spanish && LanguagePacks.SpanishFor(_gameDirectory) ? LanguagePacks.Spanish
                : _system.Language == LanguagePacks.Spanish ? LanguagePacks.English : _system.Language;
            if (wanted != _system.Language)
            {
                _system.Language = wanted;
                SaveSystemData();
            }
        }

        if (dramaCd && _system.Language is not (LanguagePacks.English or LanguagePacks.Japanese))
        {
            _system.Language = GameIdentity.PreferredLanguage;
            SaveSystemData();
        }

        if (!_originalGame && _system.Language is not (LanguagePacks.English or LanguagePacks.Japanese or LanguagePacks.Spanish))
        {
            _system.Language = GameIdentity.ChosenLanguage is LanguagePacks.Spanish && LanguagePacks.SpanishFor(_gameDirectory)
                ? LanguagePacks.Spanish
                : GameIdentity.PreferredLanguage;
            SaveSystemData();
        }

        StartGame();
    }

    private void StartGame()
    {
        OpenGameTrace();
        _game = GameData.Open(_system.Language, _gameDirectory);
        Trace("## Majikoi R+ " + ForkBuild);
        Trace("## mount: " + GameData.LastMount);
        Trace($"## mensajes del motor: {EngineMessages.Count} desde {EngineMessages.Source}");
        if (GameData.SeGame > 0 && _game != null)
        {
            // Fork: Special Edition: de qué .pac sale cada archivo clave, para ajustar el montaje.
            foreach (string key in new[] { "System.bin", "system.dat", "Interface.spm", "button.dat", "Start.bin" })
            {
                string from = "-";
                foreach (Nexas.Pac.PacArchive archive in _game.Files.Archives)
                {
                    if (archive.TryGetEntry(key, out _))
                    {
                        from = from == "-" ? archive.Name : from + ", " + archive.Name;
                    }
                }

                Trace($"## SE {key}: {from}");
            }
        }
        TraceSystemTable();
        if (_game == null)
        {
            Log("No game folder: choose the game's folder in the launcher's settings (the cog, top right).");
            return;
        }

        LoadInterface();
        if (_originalGame)
        {
            ApplyOriginalLayout();
        }
        else if (_a1Game)
        {
            ApplyA1Layout();
            // Fork: como en el juego original, el panel de botones arranca fijado (botón naranja).
            _barLocked = true;
        }
        else if (SStyleGame)
        {
            ApplyA1Layout();
        }

        UpdateLockButton();
        // S también: una llamada anidada solo se lleva sus propios argumentos. En el mapa de rutas de S
        // (LayerLoadImage(100, "Bar_A" + fn_077(43) + ".png", …)) el fn_077 borraba la capa y las líneas no salían.
        _vm = new NexasVm(this) { Log = Log, PopOnlyCallArgs = _a1Game || _originalGame || SStyleGame, A4Ops = _a4Game || _seEngine };
        LoadSystemData();
        if (_originalGame)
        {
            ImportOriginalProgress();
        }
        else
        {
            ImportAProgress();
            ImportAchievementProgress();
        }

        MoveOldQuickSaves();
        BuildBars();
        _bgm.Bus = "BGM";
        _voice.Bus = "Voice";
        ApplyConfig();
        ApplyTextSize();

        if (FileAccess.FileExists(ResumeFile))
        {
            string resume = FileAccess.GetFileAsString(ResumeFile);
            DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath(ResumeFile));
            SaveData? data = null;
            try
            {
                data = resume.Trim() == "title" ? null : System.Text.Json.JsonSerializer.Deserialize(resume, SaveJson.Default.SaveData);
            }
            catch (Exception)
            {
                data = null;
            }

            if (data != null)
            {
                RestoreSave(data);
            }
            else
            {
                LoadScript(BootScript, TitleLabel);
            }

            return;
        }

        string start = BootScript;
        if (FileAccess.FileExists(RunFile))
        {
            string requested = FileAccess.GetFileAsString(RunFile).Trim();
            DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath(RunFile));
            if (requested.Length > 0)
            {
                start = requested;
            }
        }

        if (_originalGame && start.Equals(BootScript, StringComparison.OrdinalIgnoreCase) &&
            ProjectSettings.GetSetting("maji/debug/original_chapter_list", false).AsBool())
        {
            ShowOriginalLauncher();
            return;
        }

        LoadScript(start, start.Equals(BootScript, StringComparison.OrdinalIgnoreCase) ? 0 : -1);
    }

    public override void _ExitTree()
    {
        if (!InGameWindow)
        {
            GetTree().AutoAcceptQuit = true;
        }

        ApplyGameIcon(restore: true);
        StopMovie();
        if (_vm != null)
        {
            SaveSystemData();
        }

        _trace?.Close();
        _game?.Dispose();
    }

    private void LoadScript(string name, int label = -1, bool keepScreen = false)
    {
        if (_game == null || _vm == null)
        {
            return;
        }

        string file = name.GetFile();
        NexasScript? script = _game.LoadScript(file);
        if (script == null)
        {
            Log($"cannot load script {file}");
            return;
        }

        Log($"▶ {file}: {script.InstructionCount} instructions, {script.Strings.Count} strings");
        if (_system.PlayedScripts.Add(file.ToLowerInvariant()))
        {
            MarkSystemDirty();
        }

        _game.Preload(script);
        if (_originalGame)
        {
            RepairOriginalCounts(file);
        }

        if (!keepScreen && !script.Legacy)
        {
            ResetScreen();
        }

        _canSkipOpening = _a5Game && label == 0 && file.Equals(BootScript, StringComparison.OrdinalIgnoreCase);
        _skippingOpening = false;
        _vm.Load(script, file, label);
    }

    public override void _Process(double delta)
    {
        if (_vm == null)
        {
            return;
        }

        JumpStep();
        UpdateSystemSave(delta);
        UpdateMovie();
        UpdateBars(delta);
        UpdateTip(delta);
        UpdateOriginalWave(delta);
        UpdateMobile();
        UpdateTextAndModes(delta);
        if (_vm.Finished)
        {
            RedirectModeEnd("");
            return;
        }

        _trace?.Flush();
        if (_menuOpen)
        {
            UpdateNmvLayers(delta);
            return;
        }

        UpdateClickIcon(delta);
        UpdateOriginalFace();
        RunPendingAutosave();
        UpdateButtons(delta);
        if (_waitingVoice && (!_voice.Playing || (HoldSkip && !SkipBlocked)))
        {
            _waitingVoice = false;
            _vm.Resume(ScriptValue.Zero);
        }

        // Las animaciones .nmv no se decodifican durante el salto a la siguiente decisión.
        if (!_jumpToChoice)
        {
            UpdateNmvLayers(delta);
        }

        UpdateShakes(delta);
        UpdateWarps(delta);
        UpdateOriginalLayers(delta);
        bool skipping = Skipping;
        if (_waitingEffects)
        {
            _waitTweens.RemoveAll(t => !t.IsValid() || !t.IsRunning());
            if (_waitTweens.Count > 0 && !skipping)
            {
                return;
            }

            foreach (Tween tween in _waitTweens)
            {
                tween.CustomStep(1000);
            }

            _waitTweens.Clear();
            _waitingEffects = false;
            EndOriginalWait();
            _vm.Resume(ScriptValue.Zero);
        }

        if (_waitingClick && skipping)
        {
            _skipHeld += delta;
            if (_skipHeld > 0.05)
            {
                _skipHeld = 0;
                Advance();
            }
        }

        if (!_vm.Paused)
        {
            _vm.Run(200_000);
            if (_vm.Finished)
            {
                Log($"■ {_vm.ScriptName} finished");
            }
        }
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is not (InputEventJoypadButton or InputEventJoypadMotion))
            HandlePlayerInput(@event);
    }

    private void HandlePlayerInput(InputEvent @event)
    {
        if (CaptureBinding(@event))
        {
            return;
        }

        if (MobileSidebarTap(@event))
        {
            GetViewport().SetInputAsHandled();
            return;
        }

        if (MobileButtonAt(@event))
        {
            return;
        }

        if (MovieInput(@event))
        {
            GetViewport().SetInputAsHandled();
            return;
        }

        if (_vm != null && HandleShortcut(@event))
        {
            GetViewport().SetInputAsHandled();
            return;
        }

        if (_menuOpen || _choiceBox.Visible || _vm == null)
        {
            return;
        }

        Control? hovered = GetViewport().GuiGetHoveredControl();
        if (@event is InputEventMouseButton && hovered != null && _ui.IsAncestorOf(hovered))
        {
            return;
        }

        if (@event is InputEventMouseButton { Pressed: true } mouseButton && !IsSystemScript(_vm.ScriptName))
        {
            if (_windowHidden)
            {
                SetMessageHidden(false);
                GetViewport().SetInputAsHandled();
                return;
            }

            if ((_skipMode || _autoMode) && !OgSelecting && !SkipBlocked)
            {
                SetAutoMode(false);
                SetSkipMode(false);
                GetViewport().SetInputAsHandled();
                return;
            }

            if (mouseButton.ButtonIndex == MouseButton.WheelUp && _waitingClick)
            {
                OpenBacklog();
                GetViewport().SetInputAsHandled();
                return;
            }

            if (mouseButton.ButtonIndex == MouseButton.Right && _waitingClick)
            {
                RunFunction(FuncRightClick);
                GetViewport().SetInputAsHandled();
                return;
            }

            if (mouseButton.ButtonIndex == MouseButton.Middle && _waitingClick)
            {
                RunFunction(FuncMiddleClick);
                GetViewport().SetInputAsHandled();
                return;
            }

            if (mouseButton.ButtonIndex is MouseButton.Left or MouseButton.WheelDown && _waitingClick && _typing)
            {
                TypingClick();
                GetViewport().SetInputAsHandled();
                return;
            }
        }

        if (_originalGame && OriginalButtonInput(@event))
        {
            GetViewport().SetInputAsHandled();
            return;
        }

        bool advance = @event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } ||
                       (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelDown } && !_waitingButton) ||
                       IsButtonA(@event);
        if (advance && _waitingEffects && !_ogHardWait)
        {
            StopOriginalSoundWait();
            foreach (Tween tween in _waitTweens)
            {
                if (tween.IsValid())
                {
                    tween.CustomStep(1000);
                }
            }
        }

        if (_waitingButton && @event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Right })
        {
            _waitingButton = false;
            SetHover(-1);
            Trace("-- button cancel");
            _vm?.Resume(ScriptValue.Of(-1));
            GetViewport().SetInputAsHandled();
            return;
        }

        if (_waitingButton && @event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
        {
            int hit = ButtonAt();
            if (MobileFirstTap(hit))
            {
                GetViewport().SetInputAsHandled();
                return;
            }

            if (hit >= 0)
            {
                _waitingButton = false;
                SetHover(-1);
                Trace($"-- button {hit}");
                _vm?.Resume(ScriptValue.Of(hit));
                GetViewport().SetInputAsHandled();
                return;
            }
        }

        if (advance && _waitingVoice)
        {
            _voice.Stop();
        }

        if (advance && _waitingClick)
        {
            Advance();
            GetViewport().SetInputAsHandled();
        }

        if (@event is InputEventKey { Pressed: true, Keycode: Key.F1 })
        {
            _log.Visible = !_log.Visible;
        }
    }

    private void Advance()
    {
        if (!_waitingClick || _vm == null)
        {
            return;
        }

        if (_typing && _typeStops.Count > 0 && !_skipMode && !_skipToChoice && !_jumpToChoice)
        {
            TypingClick();
            return;
        }

        _messageContinues = _continueLine;
        _continueLine = false;
        CaptureScreen();
        if (_currentReadKey.Length > 0 && _system.Read.Add(_currentReadKey))
        {
            MarkSystemDirty();
        }

        FinishTyping();
        _waitingClick = false;
        _clickIcon.Visible = false;
        TraceProgress();
        _vm.Resume(ScriptValue.Zero);
    }

    public BuiltinResult Call(NexasVm vm, int id, IReadOnlyList<ScriptValue> a)
    {
        return vm.Legacy ? CallOriginal(vm, id, a) : _a1Game ? CallA1(vm, id, a) : CallS(vm, id, a);
    }

    private BuiltinResult CallS(NexasVm vm, int id, IReadOnlyList<ScriptValue> a)
    {
        Trace($"{vm.ScriptName}:{vm.InstructionPointer} {Builtins.NameOf(id)}({string.Join(", ", a)})");
        switch (id)
        {
            case Builtins.TagValue:
                return BuiltinResult.Return(TagValue(Str(a, 0), Str(a, 1)));
            case Builtins.PrepareMessageText:
                return BuiltinResult.Return(Str(a, 0));
            case Builtins.SetSpeaker:
                SetSpeakerName(Str(a, 0));
                return BuiltinResult.Continue;
            case Builtins.BeginMessage:
                _messageBegun = true;
                return BuiltinResult.Continue;
            case Builtins.ShowMessage:
                if (_restoredLine != null)
                {
                    bool already = Str(a, 3) == _restoredLine;
                    _restoredLine = null;
                    if (already)
                    {
                        return BuiltinResult.Continue;
                    }
                }

                _messageArg0 = Int(a, 0);
                if (Str(a, 2).Length > 0)
                {
                    SetSpeakerName(Str(a, 2));
                }

                // Fork: en A-4/A-5 el primer argumento arrastra valores del script; el texto en pantalla es el
                // mensaje sin BeginMessage previo (modo de texto libre con el estilo serie A, si no ScreenText).
                // En el Majikoi original el primer argumento es el personaje que habla: ahí va siempre en el cuadro.
                _messageKind = AStyleText || _originalGame || _messageBegun ? 0 : 112;
                ulong shownFrom = _jumpToChoice ? Time.GetTicksUsec() : 0;
                ShowMessage(Int(a, 1), Str(a, 3), AStyleText && !_messageBegun ? FreeTextMode : 0);
                if (_jumpToChoice)
                {
                    _jumpMessageUsec += Time.GetTicksUsec() - shownFrom;
                }
                _messageKind = 0;
                _waitingClick = true;
                return BuiltinResult.Wait;
            case Builtins.CloseMessage:
                _messageBegun = false;
                CloseMessageWindow();
                return BuiltinResult.Continue;

            case Builtins.LayerLoadImage:
                LayerLoadImage(Int(a, 0), Str(a, 1), Int(a, 2), Int(a, 3), Int(a, 4));
                return BuiltinResult.Continue;
            case Builtins.LayerMove:
                return LayerMove(Int(a, 0), Int(a, 1), Int(a, 2), Int(a, 3), Int(a, 5), ChainArg(a));
            case Builtins.LayerFade:
                return Animate(Layer(Int(a, 0)), "modulate:a", Int(a, 3) / 100f, Int(a, 1), Int(a, 5), ChainArg(a));
            case Builtins.LayerScale:
                return LayerScale(Int(a, 0), Int(a, 1), Int(a, 2), Int(a, 3), Int(a, 5), ChainArg(a));
            case Builtins.LayerRotate:
                return Animate(Layer(Int(a, 0)), "rotation_degrees", (float)Int(a, 2), Int(a, 1), Int(a, 4));
            case Builtins.LayerClear:
                return ClearLayerWhenPlayed(Int(a, 0));

            case Builtins.StandShow:
                StandShow(Int(a, 0), Int(a, 1), Int(a, 3));
                return BuiltinResult.Continue;
            case Builtins.StandChange:
                StandShow(Int(a, 0), Int(a, 1), 0);
                return BuiltinResult.Continue;
            case Builtins.StandFade:
                return Animate(Stand(Int(a, 0)), "modulate:a", Int(a, 3) / 100f, Int(a, 1), Int(a, 5), ChainArg(a));
            case Builtins.StandMotion:
                return StandMotion(Int(a, 0), Int(a, 1), Int(a, 2), Int(a, 3), Int(a, 5));
            case Builtins.StandHide:
                StandHide(Int(a, 0), Int(a, 2));
                return BuiltinResult.Continue;
            case Builtins.StandScale:
                return Animate(Stand(Int(a, 0)), "scale", new Vector2(Int(a, 2), Int(a, 3)) / 100f, Int(a, 1), Int(a, 5));

            case Builtins.BgmPlay:
                PlayBgm(Int(a, 0));
                return BuiltinResult.Continue;
            case Builtins.BgmFadeOut:
                // Fork: la BGM queda apagada; si no, los puntos de guardado/salto recordaban la
                // anterior (p. ej. la del título) y la volvían a poner al saltar a una escena previa.
                _bgmNumber = -1;
                FadeOut(_bgm, Int(a, 0));
                return BuiltinResult.Continue;
            case Builtins.SePlay:
                // Durante el salto (audio silenciado) no se cargan los efectos que suenan una vez; los de bucle sí,
                // porque pueden seguir sonando al parar.
                if (!_jumpToChoice || Int(a, 2) != 0)
                {
                    PlaySe(Int(a, 0), Str(a, 1), Int(a, 2) != 0);
                }

                TrackLoopSe(Int(a, 0), Str(a, 1), Int(a, 2) != 0);
                return BuiltinResult.Continue;
            case Builtins.SeStop:
                TrackLoopSe(Int(a, 0), "", false);
                if (_se.TryGetValue(Int(a, 0), out AudioStreamPlayer? se))
                {
                    FadeOut(se, Int(a, 1));
                }

                return BuiltinResult.Continue;

            case Builtins.ChoiceClear:
                _choices.Clear();
                return BuiltinResult.Continue;
            case Builtins.ChoiceAdd:
                AddChoice(Int(a, 0), Str(a, 1));
                return BuiltinResult.Continue;
            case Builtins.ChoiceShow:
                // El cuarto argumento es el tiempo límite en centésimas (S: "Responde con una de estas opciones", 525).
                return ShowChoices(a.Count > 3 && !a[3].IsString ? a[3].Int : 0);
            case Builtins.LayerLoadSpm when !_originalGame:
                // S: el marco y la barra de tiempo de las opciones con tiempo límite (SelectMenuTimeLimit.spm).
                StopSkipBeforeTimedChoice(Str(a, 1));
                ShowSpmLayer(Int(a, 0), Str(a, 1), Int(a, 2), Int(a, 3), Int(a, 4), Int(a, 5));
                return BuiltinResult.Continue;

            case Builtins.JumpScript:
            case Builtins.JumpScriptB:
            {
                string file = Str(a, 0);
                int label = a.Count > 1 && !a[1].IsString ? a[1].Int : -1;
                AchievementJump(vm.ScriptName, file.GetFile());
                if (_a1Game && id == Builtins.JumpScriptB && label >= 0 &&
                    string.Equals(file, vm.ScriptName, StringComparison.OrdinalIgnoreCase))
                {
                    vm.SetLabelArguments(label, a, 2);
                    if (!vm.CallLabel(label))
                    {
                        Log($"{Builtins.NameOf(id)}: no label {label} in {vm.ScriptName}");
                    }

                    return BuiltinResult.Continue;
                }

                if (_ogExiting && id == Builtins.JumpScriptB && label >= 0)
                {
                    NexasVm.State back = vm.Capture();
                    back.Ip += 1;
                    _exitSkitReturn = back;
                    var skitArguments = new List<ScriptValue>(a);
                    Callable.From(() =>
                    {
                        LoadScript(file, label, keepScreen: true);
                        _vm?.SetLabelArguments(label, skitArguments, 2);
                    }).CallDeferred();
                    return BuiltinResult.Wait;
                }

                // JumpScriptB a una etiqueta de otro script es una llamada: al final de la ruta de Azumi (A-1)
                // B1_190601_0 llama a System.bin 40 (créditos) y su ReturnLabel debe volver al epílogo; antes
                // se quedaba sin llamada pendiente y el juego se colgaba (issue #4).
                if (id == Builtins.JumpScriptB && label >= 0 && !_ogExiting)
                {
                    NexasVm.State back = vm.Capture();
                    back.Ip += 1;
                    _exitSkitReturn = back;
                }
                else if (id == Builtins.JumpScript && !_ogExiting)
                {
                    _exitSkitReturn = null;
                }

                if (!RedirectModeEnd(file))
                {
                    var arguments = new List<ScriptValue>(a);
                    bool keepScene = !IsSystemScript(vm.ScriptName) && !IsSystemScript(file);
                    Callable.From(() =>
                    {
                        LoadScript(file, label, keepScreen: keepScene);
                        if (label >= 0)
                        {
                            _vm?.SetLabelArguments(label, arguments, 2);
                        }
                    }).CallDeferred();
                }

                return BuiltinResult.Wait;
            }
            case Builtins.CallSystem:
                vm.SetLabelArguments(Int(a, 0), a, 1);
                if (!vm.JumpLabel(Int(a, 0)))
                {
                    Log($"{Builtins.NameOf(id)}: no label {Int(a, 0)} in {vm.ScriptName}");
                }

                return BuiltinResult.Continue;
            case Builtins.CallLabelA:
                vm.SetLabelArguments(Int(a, 0), a, 1);
                if (!vm.CallLabel(Int(a, 0)))
                {
                    Log($"{Builtins.NameOf(id)}: no label {Int(a, 0)} in {vm.ScriptName}");
                }

                return BuiltinResult.Continue;
            case Builtins.ReturnLabel:
                if (vm.ReturnFromLabel())
                {
                    return BuiltinResult.Continue;
                }

                if (_exitSkitReturn is NexasVm.State exitBack)
                {
                    _exitSkitReturn = null;
                    Callable.From(() =>
                    {
                        LoadScript(exitBack.Script, -1, keepScreen: true);
                        _vm?.Restore(exitBack);
                        _vm?.Resume(ScriptValue.Zero);
                    }).CallDeferred();
                    return BuiltinResult.Wait;
                }

                Log($"ReturnLabel with no call pending in {vm.ScriptName}");
                return BuiltinResult.Continue;
            case Builtins.StringLength:
                return BuiltinResult.Return(Nexas.Formats.ShiftJis.Instance.GetByteCount(Str(a, 0)));
            case Builtins.Random:
                return BuiltinResult.Return(Int(a, 0) > 0 ? (int)(GD.Randi() % (uint)Int(a, 0)) : 0);
            case Builtins.MakeButton:
                if (Int(a, 2) != 0)
                {
                    _buttons.Add(Int(a, 0));
                }
                else
                {
                    _buttons.Remove(Int(a, 0));
                }

                return BuiltinResult.Continue;
            case Builtins.WaitButton:
                _canSkipOpening = _skippingOpening = false;
                _waitingButton = true;
                return BuiltinResult.Wait;
            case Builtins.TransitionB:
                return Transition(Int(a, 0), Int(a, 1) == 0);
            case Builtins.TransitionA:
                return Transition(Int(a, 0), Int(a, 2) == 0, rule: Int(a, 1));
            case Builtins.BgmPlayB:
                PlayBgm(Int(a, 0));
                return BuiltinResult.Continue;
            case Builtins.SystemVoice:
                if (!_skippingOpening || vm.InstructionPointer >= vm.FindLabel(TitleLabel))
                {
                    PlayVoice(Str(a, 0), systemVoice: _a1Game);
                }
                return BuiltinResult.Continue;
            case Builtins.SystemVoiceStop:
                _voice.Stop();
                return BuiltinResult.Continue;
            case Builtins.SystemVoiceWait:
                if (_voice.Playing)
                {
                    _waitingVoice = true;
                    return BuiltinResult.Wait;
                }

                return BuiltinResult.Continue;
            case Builtins.DebugError:
            case Builtins.DebugNotice:
                Log($"{Builtins.NameOf(id)}: {Str(a, a.Count > 1 && a[1].IsString ? 1 : 0)}");
                return BuiltinResult.Continue;
            case Builtins.StandSwap:
                StandMoveSlot(Int(a, 0), Int(a, 1), Int(a, 2));
                return BuiltinResult.Continue;
            case Builtins.StandStopMotionA:
            case Builtins.StandStopMotionB:
                StandStopMotion(Int(a, 0));
                return BuiltinResult.Continue;
            case 393:
                PlaySe(99, Str(a, 0), false);
                return BuiltinResult.Continue;
            case 78:
            case 80:
            case 82:
                SetScriptArray(id, Int(a, 0), Int(a, 1));
                if (id == 78)
                {
                    MarkVisualSeen(Int(a, 0));
                }

                return BuiltinResult.Continue;
            case 79:
            case 81:
            case 83:
                return BuiltinResult.Return(ScriptArray(id - 1, Int(a, 0)));

            case 125:
                return Transition(Int(a, 0), false);
            case 122:
                return Transition(Int(a, 0), false, Colors.Black);
            case 126:
                return Transition(Int(a, 0), false, Colors.White);
            case 136:
                return Transition(Int(a, 0), false, null,
                    new Vector2(Int(a, 2), Int(a, 3)) / 100f, new Vector2(Int(a, 4), Int(a, 5)));

            case 293:
                LayerLoadImage(Int(a, 0), VisualPrefix + Int(a, 1), Int(a, 2), Int(a, 3), Int(a, 4));
                MarkVisualSeen(Int(a, 1));
                return BuiltinResult.Continue;
            case 361:
                return BuiltinResult.Return(_layerSprites.ContainsKey(Int(a, 0)) ? 1 : 0);
            case Builtins.BgmVolume:
                SetBgmVolume(Int(a, 0), Int(a, 1));
                return BuiltinResult.Continue;
            case 109:
                ScreenColor(Int(a, 0));
                return BuiltinResult.Continue;
            case 179:
            case 180:
                return Flash(Int(a, 0), Int(a, 1), Int(a, 2), Int(a, 3), Int(a, 4) != 0);
            case 181:
                return StartShake(_shaker, Int(a, 0) & 0xFFFF, Int(a, 2) / 5f + 2, Int(a, 4) != 0);
            case 243:
                return StartShake(Stand(Int(a, 0)), Int(a, 1) & 0xFFFF, Int(a, 3) / 2f + 1, Int(a, 6) != 0);
            case 309:
                return StartShake(Layer(Int(a, 0)), Int(a, 1) & 0xFFFF, Int(a, 3) / 2f + 1, Int(a, 6) != 0);
            case 306:
            // Fork: LayerRotate3D(id, tiempo, giro Y, giro X…): el primer ángulo voltea de izquierda a derecha
            // (retratos de A-4 con 180, 0; la luz 日差し1左上 de S entra por la derecha) y el segundo de arriba
            // abajo (las líneas de velocidad con 0, 180).
                return LayerFlip(Int(a, 0), Int(a, 1), Int(a, 3), Int(a, 2), Int(a, 5));
            case 178:
                return ScreenFadeMode(2, Int(a, 0), Int(a, 1), Int(a, 2));
            case 392 when _seEngine || _plusGame:
                return SeDefaultBgm();
            // Fork: fn_094 de la serie A (A-1): texto que se añade al mensaje abierto (el anterior acaba en
            // @tNNNN@k) con la cara de @hNOMBRE; espera clic como un mensaje normal.
            case 94 when _a1Game || SStyleGame:
            {
                string extra = Str(a, 0);
                _messageContinues = _window.Visible && _shownRaw.Length > 0;
                ShowMessage(FaceFromHTag(extra), extra);
                _waitingClick = true;
                return BuiltinResult.Wait;
            }
            case 0: case 1: case 9: case 13: case 14: case 15: case 17: case 25: case 31: case 53:
            case 55: case 56: case 74: case 75: case 84: case 85: case 104: case 105: case 106:
            case 110: case 121: case 159: case 160: case 175: case 254: case 353: case 354:
            case 365: case 391: case 400: case 407:
                return BuiltinResult.Continue;
            case 359:
            case 360:
                Vector2 layerSize = Layer(Int(a, 0))?.Texture?.GetSize() ?? Vector2.Zero;
                return BuiltinResult.Return((int)(id == 359 ? layerSize.X : layerSize.Y));
            case Builtins.LayersClear:
                return LayersClearWhenDone(Int(a, 0), Int(a, 1));
            case Builtins.StandsClear:
                StandHide(Int(a, 0), 0);
                return BuiltinResult.Continue;
            case Builtins.Wait:
                return WaitTime(Int(a, 0));
            case Builtins.ScreenFade:
                return ScreenFadeMode(1, Int(a, 0), Int(a, 1), Int(a, 2));
            case Builtins.CameraZoom:
                return CameraZoom(Int(a, 0), Int(a, 1), Int(a, 2), Int(a, 3), Int(a, 4), Int(a, 5));
            case Builtins.LayerLoadNmv:
                LayerLoadNmv(Int(a, 0), Str(a, 1), Int(a, 2), Int(a, 3), Int(a, 4));
                return BuiltinResult.Continue;
            case Builtins.StandRotate:
                return Animate(Stand(Int(a, 0)), "rotation_degrees", (float)Int(a, 2), Int(a, 1), Int(a, 4));
            case Builtins.PlayMovie:
                return PlayMovie(Str(a, 0), Int(a, 1), Int(a, 3) != 0);
        }

        switch (id)
        {
            case 19:
                OpenSaveLoad(false, () => _vm?.Resume(ScriptValue.Zero));
                return BuiltinResult.Wait;
            case 20:
                OpenConfig(() => _vm?.Resume(ScriptValue.Zero));
                return BuiltinResult.Wait;
            case 21:
                OpenExtraMode(Int(a, 0), () => _vm?.Resume(ScriptValue.Zero));
                return BuiltinResult.Wait;
            case 2:
                if (Int(a, 0) == 1 || _ogExiting)
                {
                    QuitGame();
                    return BuiltinResult.Wait;
                }

                return BuiltinResult.Continue;
            case 34:
                OS.ShellOpen(Str(a, 0));
                return BuiltinResult.Continue;
            case 62:
                StartEvent(Int(a, 0));
                return BuiltinResult.Wait;
            case 76:
                SetSystemFlag(Int(a, 0), Int(a, 1));
                return BuiltinResult.Continue;
            case 77:
                return BuiltinResult.Return(SystemFlag(Int(a, 0)));
            case 319:
                return LayerGlow(Int(a, 0), Int(a, 1));
            case Builtins.FileExists:
                // Fork: el script lo usa para comprobar si un archivo existe (p. ej. las voces de
                // Minato Soft y del título en A-4); sin respuesta las daba por inexistentes.
                return BuiltinResult.Return(GameFileExists(Str(a, 0)) ? 1 : 0);
        }

        if (_unhandled.Add(id))
        {
            Log($"unhandled {Builtins.NameOf(id)}({string.Join(", ", a)})");
        }

        return BuiltinResult.Continue;
    }

    private bool GameFileExists(string name)
    {
        if (_game == null || name.Length == 0)
        {
            return false;
        }

        string leaf = name.Replace('\\', '/');
        leaf = leaf[(leaf.LastIndexOf('/') + 1)..];
        return _game.Files.TryResolve(leaf, out _) ||
               (_gameDirectory != null && Nexas.Pac.GamePath.Exists(_gameDirectory, name));
    }

    private static string Str(IReadOnlyList<ScriptValue> a, int i) =>
        i < a.Count ? (a[i].IsString ? a[i].Text : a[i].Int.ToString()) : "";

    private static int Int(IReadOnlyList<ScriptValue> a, int i) => i < a.Count && !a[i].IsString ? a[i].Int : 0;

    private static string TagValue(string text, string tag)
    {
        int at = text.IndexOf(tag, StringComparison.Ordinal);
        if (at < 0)
        {
            return "";
        }

        int start = at + tag.Length;
        int end = start;
        while (end < text.Length && (char.IsAsciiLetterOrDigit(text[end]) || text[end] == '_'))
        {
            end++;
        }

        return text[start..end];
    }

    private BuiltinResult Animate(CanvasItem? node, string property, Variant target, int time, int wait, bool chain = false)
    {
        if (node == null)
        {
            return BuiltinResult.Continue;
        }

        Tween? tween = EffectTween(node, property, time, chain);
        if (tween == null)
        {
            node.SetIndexed(property, target);
            return BuiltinResult.Continue;
        }

        tween.TweenProperty(node, property, target, (time & 0xFFFF) / 100.0);
        if (wait != 0)
        {
            _waitTweens.Add(tween);
            _waitingEffects = true;
            return BuiltinResult.Wait;
        }

        return BuiltinResult.Continue;
    }

    private readonly Dictionary<(ulong, string), Tween> _effectTweens = new();

    private bool Skipping => _skippingOpening || _jumpToChoice || (!SkipBlocked && (HoldSkip || _skipMode || _skipToChoice));

    private int _fadeMode;

    private BuiltinResult ScreenFadeMode(int mode, int time, int amount, int wait)
    {
        if (_fadeMode != mode)
        {
            _fadeMode = mode;
            EffectTween(_fade, "modulate:a", 0);
            _fade.Color = mode == 1 ? Colors.Black : Colors.White;
            _fade.Modulate = _fade.Modulate with { A = 0 };
        }

        float alpha = mode == 1 ? 1f - amount / 100f : amount / 100f;
        return Animate(_fade, "modulate:a", Mathf.Clamp(alpha, 0f, 1f), time, wait);
    }

    // Fork: en la serie A el quinto argumento de LayerFade/LayerMove/LayerScale/StandFade (1) pone la
    // animación detrás de la que está en curso en vez de reemplazarla. Sin esto, en la tarjeta de día
    // (negro → tarjeta 2 s → negro) el último fundido pisaba a los demás y la pantalla quedaba en negro.
    private readonly Dictionary<(ulong, string), ulong> _effectEnds = new();
    private readonly Dictionary<(ulong, string), List<Tween>> _chainedTweens = new();

    // S también (mismo motor): sin esto la barra de las opciones con tiempo límite salía entera de golpe
    // y los rebotes de capas (LayerMove encadenados) se pisaban.
    private bool ChainArg(IReadOnlyList<ScriptValue> a) => (_a1Game || SStyleGame) && !_originalGame && Int(a, 4) == 1;

    // Fin de la última animación de cada capa, sea de la propiedad que sea: "detrás de la anterior" espera a
    // todo lo de esa capa (en las opciones con tiempo límite el LayerScale encadenado espera a los LayerFade).
    private readonly Dictionary<ulong, ulong> _nodeEffectEnds = new();

    private void NoteNodeEnd(ulong node, ulong end)
    {
        if (!_nodeEffectEnds.TryGetValue(node, out ulong current) || current < end)
        {
            _nodeEffectEnds[node] = end;
        }
    }

    private Tween? EffectTween(Node node, string property, int time, bool chain = false)
    {
        ulong nodeId = node.GetInstanceId();
        var key = (nodeId, property);
        ulong now = Time.GetTicksMsec();
        double delay = 0;
        if (chain && !Skipping && !_jumpToChoice)
        {
            ulong end = Math.Max(_effectEnds.GetValueOrDefault(key), _nodeEffectEnds.GetValueOrDefault(nodeId));
            delay = end > now ? (end - now) / 1000.0 : 0;
        }

        if (delay > 0)
        {
            if (_effectTweens.TryGetValue(key, out Tween? running) && running.IsValid())
            {
                if (!_chainedTweens.TryGetValue(key, out List<Tween>? earlier))
                {
                    _chainedTweens[key] = earlier = new List<Tween>();
                }

                earlier.Add(running);
            }

            Tween next = node.CreateTween();
            next.TweenInterval(delay);
            _effectTweens[key] = next;
            ulong chainedEnd = now + (ulong)(delay * 1000) + (ulong)Math.Max(0, (time & 0xFFFF) * 10);
            _effectEnds[key] = chainedEnd;
            NoteNodeEnd(nodeId, chainedEnd);
            return next;
        }

        if (_chainedTweens.Remove(key, out List<Tween>? chained))
        {
            foreach (Tween old in chained)
            {
                if (old.IsValid())
                {
                    old.Kill();
                }
            }
        }

        if (_effectTweens.Remove(key, out Tween? previous) && previous.IsValid())
        {
            previous.Kill();
        }

        _effectEnds[key] = now + (ulong)Math.Max(0, (time & 0xFFFF) * 10);
        NoteNodeEnd(nodeId, _effectEnds[key]);

        // Fork: durante el salto a la siguiente opción los fundidos se aplican al instante;
        // si no, un fundido de BGM iniciado en pleno salto quedaba a medias.
        if ((time & 0xFFFF) <= 0 || Skipping || _jumpToChoice)
        {
            return null;
        }

        Tween tween = node.CreateTween();
        _effectTweens[key] = tween;
        return tween;
    }

    private void SetSpeakerName(string name)
    {
        int at = name.IndexOf('@');
        _speaker = at >= 0 ? name[(at + 1)..] : name;
        _speakerKey = at >= 0 ? name[..at] : name;
    }

    // Fork: LayersClear(id, 1) sobre una animación .nmv la quita cuando termina
    // (en bucle, a que acabe la vuelta en curso). Antes se borraba en el acto y "エア・吹上" no llegaba a verse.
    // Fork: capas con un borrado pendiente (LayersClear(id, 1) o LayerClear de un NMV que espera a
    // terminar). No se guardan: al volver a ese punto la luz de S quedaba encendida para siempre.
    private readonly HashSet<int> _leavingLayers = new();

    // Línea que se volvió a mostrar al cargar un guardado del original; si el script la repite, no se vuelve a esperar.
    private string? _restoredLine;

    private BuiltinResult LayersClearWhenDone(int id, int wait)
    {
        // Fork: una animación en bucle que ya estuvo en pantalla con una línea de texto, o que ya dio una vuelta
        // (las luces de Zhui-Zhui en A-2), se quita en el acto; esperar a la vuelta la dejaba encima del retrato
        // siguiente. Solo se espera la primera vuelta de un efecto que se borra sin texto de por medio (エア・吹上).
        if (wait == 0 || _jumpToChoice || _restoring || !_nmvLayers.TryGetValue(id, out NmvLayer? layer) || (layer.Loop && (layer.MessageShown || layer.Time >= Math.Max(layer.File.DurationMs, 1))))
        {
            ClearLayer(id);
            return BuiltinResult.Continue;
        }

        int duration = Math.Max(layer.File.DurationMs, 1);
        double remaining = (duration - (layer.Loop ? layer.Time % duration : Math.Min(layer.Time, duration))) / 1000.0;
        if (remaining <= 0)
        {
            ClearLayer(id);
            return BuiltinResult.Continue;
        }

        // No bloquea: en el original el polvo sigue en pantalla mientras el script avanza (destello).
        _leavingLayers.Add(id);
        Tween tween = CreateTween();
        tween.TweenInterval(remaining);
        tween.TweenCallback(Callable.From(() =>
        {
            if (_nmvLayers.TryGetValue(id, out NmvLayer? current) && ReferenceEquals(current, layer))
            {
                ClearLayer(id);
            }
        }));
        return BuiltinResult.Continue;
    }

    private BuiltinResult WaitTime(int time)
    {
        if (time <= 0 || _skippingOpening)
        {
            return BuiltinResult.Continue;
        }

        Tween tween = CreateTween();
        tween.TweenInterval(time / 100.0);
        _waitTweens.Add(tween);
        _waitingEffects = true;
        return BuiltinResult.Wait;
    }

    private BuiltinResult CameraZoom(int time, int sx, int sy, int cx, int cy, int wait)
    {
        var scale = new Vector2(Math.Max(sx, 1), Math.Max(sy, 1)) / 100f;
        var center = new Vector2(cx, cy);
        Vector2 position = center - center * scale;
        Tween? tween = EffectTween(_layers, "camera", time);
        if (tween == null)
        {
            _layers.Scale = scale;
            _layers.Position = position;
            return BuiltinResult.Continue;
        }

        tween.SetParallel();
        tween.TweenProperty(_layers, "scale", scale, time / 100.0);
        tween.TweenProperty(_layers, "position", position, time / 100.0);
        if (wait != 0)
        {
            _waitTweens.Add(tween);
            _waitingEffects = true;
            return BuiltinResult.Wait;
        }

        return BuiltinResult.Continue;
    }

    private int ButtonAt()
    {
        int best = -1;
        int bestZ = int.MinValue;
        foreach (int id in _buttons)
        {
            if (!_layerSprites.TryGetValue(id, out Sprite2D? sprite) || !sprite.IsVisibleInTree() ||
                sprite.Modulate.A <= 0.01f || sprite.Texture == null)
            {
                continue;
            }

            Vector2 local = sprite.GetLocalMousePosition();
            if (!sprite.GetRect().HasPoint(local) || sprite.ZIndex < bestZ)
            {
                continue;
            }

            Image? image = _layerImages.GetValueOrDefault(id);
            Vector2I pixel = (Vector2I)(local - sprite.GetRect().Position);
            if (image != null && image.GetPixelv(pixel.Clamp(Vector2I.Zero, image.GetSize() - Vector2I.One)).A < 0.1f)
            {
                continue;
            }

            best = id;
            bestZ = sprite.ZIndex;
        }

        return best;
    }

    private void UpdateButtons(double delta)
    {
        if (_originalGame)
        {
            UpdateOriginalButtons(delta);
            return;
        }

        if (!_waitingButton || !_pad.Active) SetHover(_waitingButton ? ButtonAt() : -1);
    }

    private void SetHover(int id)
    {
        if (id == _hoverButton)
        {
            return;
        }

        if (_originalGame)
        {
            FocusOriginalButton(id);
            return;
        }

        if (A1Hover(_hoverButton, id))
        {
            _hoverButton = id;
            return;
        }

        if (_layerSprites.TryGetValue(_hoverButton, out Sprite2D? old))
        {
            old.SelfModulate = Colors.White;
        }

        _hoverButton = id;
        if (_layerSprites.TryGetValue(id, out Sprite2D? sprite))
        {
            sprite.SelfModulate = new Color(1.35f, 1.35f, 1.35f);
        }
    }

    private BuiltinResult Transition(int time, bool wait, Color? through = null, Vector2? zoom = null, Vector2? center = null, int rule = -1)
    {
        if ((time & 0x30000) != 0)
        {
            return BuiltinResult.Continue;
        }

        time &= 0xFFFF;
        if (time <= 0 || Skipping)
        {
            return BuiltinResult.Continue;
        }

        Image? last = GetViewport().GetTexture().GetImage();
        if (last == null)
        {
            return BuiltinResult.Continue;
        }

        double seconds = time / 100.0;
        var holder = new Control { Size = GetViewportRect().Size, ZIndex = 4090, MouseFilter = Control.MouseFilterEnum.Ignore };
        AddChild(holder);
        var cover = new TextureRect
        {
            Texture = ImageTexture.CreateFromImage(last),
            Size = GetViewportRect().Size,
            MouseFilter = Control.MouseFilterEnum.Ignore,
            StretchMode = TextureRect.StretchModeEnum.Scale,
        };
        holder.AddChild(cover);
        Tween tween = holder.CreateTween();
        if (through is Color colour)
        {
            var tint = new ColorRect { Size = holder.Size, Color = colour with { A = 0 }, MouseFilter = Control.MouseFilterEnum.Ignore };
            holder.AddChild(tint);
            tween.TweenProperty(tint, "color:a", 1f, seconds / 2);
            tween.TweenCallback(Callable.From(() => cover.Visible = false));
            tween.TweenProperty(tint, "color:a", 0f, seconds / 2);
        }
        else
        {
            if (zoom is Vector2 scale && center is Vector2 point)
            {
                Vector2 screenScale = holder.Size / Screen;
                cover.PivotOffset = point * screenScale;
                tween.SetParallel();
                tween.TweenProperty(cover, "scale", scale, seconds);
            }

            if (rule >= 0 && RuleMaterial(rule) is ShaderMaterial material)
            {
                cover.Material = material;
                tween.TweenProperty(material, "shader_parameter/progress", 1f, seconds);
            }
            else
            {
                tween.TweenProperty(cover, "modulate:a", 0f, seconds);
            }

            tween.SetParallel(false);
        }

        tween.TweenCallback(Callable.From(holder.QueueFree));
        if (wait)
        {
            _waitTweens.Add(tween);
            _waitingEffects = true;
            return BuiltinResult.Wait;
        }

        return BuiltinResult.Continue;
    }

    private void ResetScreen()
    {
        _windowHidden = false;
        FinishTyping();
        ClearLayer(-1);
        StandHide(-1, 0);
        CloseMessageWindow();
        _choiceBox.Visible = false;
        _waitingClick = _waitingButton = _waitingVoice = _waitingEffects = false;
        _waitTweens.Clear();
        EndOriginalWait();
        _layers.Scale = Vector2.One;
        _layers.Position = Vector2.Zero;
        ResetScreenTurn();
        ResetWarps();
        _layers.Modulate = Colors.White;
        _flash.Color = new Color(0, 0, 0, 1);
        foreach (var shake in _shakes)
        {
            ApplyShake(shake, Vector2.Zero);
        }

        _shakes.Clear();
    }

    private sealed class NmvLayer
    {
        public NmvFile File = null!;
        public Sprite2D Sprite = null!;
        public readonly Dictionary<int, ImageTexture> Frames = new();
        public double Time;
        public bool Loop;
        public bool WaitOnClear;
        public bool MessageShown; // hubo una línea de texto mientras estaba en pantalla
        public int Shown = -1;
        public int Polarity; // 0 sin decidir, 1 claro sobre oscuro, -1 oscuro sobre claro
    }

    // Claro sobre oscuro (líneas blancas, fuego): alfa = canal más brillante, color sin premultiplicar.
    // Oscuro sobre claro: alfa = lo oscuro, dibujado en blanco (así lo pinta el motor original).
    private static Image LuminanceAlpha(NmvLayer layer, Image color)
    {
        byte[] rgba = color.GetData();
        int pixels = rgba.Length / 4;
        if (layer.Polarity == 0)
        {
            long sum = 0;
            for (int i = 0; i < pixels; i += 7)
            {
                sum += (rgba[i * 4] + rgba[i * 4 + 1] + rgba[i * 4 + 2]) / 3;
            }

            int samples = Math.Max(1, (pixels + 6) / 7);
            layer.Polarity = sum / samples > 140 ? -1 : 1;
            _traceNmvPolarity?.Invoke(layer.Polarity, (int)(sum / samples));
        }

        for (int i = 0; i < pixels; i++)
        {
            int o = i * 4;
            byte r = rgba[o], g = rgba[o + 1], b = rgba[o + 2];
            if (layer.Polarity > 0)
            {
                int a = Math.Max(r, Math.Max(g, b));
                if (a > 0)
                {
                    rgba[o] = (byte)(r * 255 / a);
                    rgba[o + 1] = (byte)(g * 255 / a);
                    rgba[o + 2] = (byte)(b * 255 / a);
                }

                rgba[o + 3] = (byte)a;
            }
            else
            {
                rgba[o + 3] = (byte)(255 - Math.Min(r, Math.Min(g, b)));
                rgba[o] = rgba[o + 1] = rgba[o + 2] = 255;
            }
        }

        return Image.CreateFromData(color.GetWidth(), color.GetHeight(), false, Image.Format.Rgba8, rgba);
    }

    private static Action<int, int>? _traceNmvPolarity;

    private readonly Dictionary<int, NmvLayer> _nmvLayers = new();

    // Fork: en la serie A, un NMV con 0x1000000 (タイピング1_5.nmv, el apagado de pantalla; 打撃15_H.nmv,
    // el mazazo) se reproduce una vez, y el LayerClear(id, 0) que viene después espera a que termine
    // antes de borrarlo. Antes se esperaba al cargarlo y el LayerScale que lo pone a pantalla completa
    // llegaba cuando ya había acabado.
    private BuiltinResult ClearLayerWhenPlayed(int id)
    {
        if (_restoring || Skipping || _jumpToChoice || !_nmvLayers.TryGetValue(id, out NmvLayer? layer) || !layer.WaitOnClear)
        {
            ClearLayer(id);
            return BuiltinResult.Continue;
        }

        double remaining = (Math.Max(layer.File.DurationMs, 1) - Math.Min(layer.Time, layer.File.DurationMs)) / 1000.0;
        if (remaining <= 0.01)
        {
            ClearLayer(id);
            return BuiltinResult.Continue;
        }

        _leavingLayers.Add(id);
        Tween tween = layer.Sprite.CreateTween();
        tween.TweenInterval(remaining);
        tween.TweenCallback(Callable.From(() =>
        {
            if (_nmvLayers.TryGetValue(id, out NmvLayer? current) && ReferenceEquals(current, layer))
            {
                ClearLayer(id);
            }
        }));
        _waitTweens.Add(tween);
        _waitingEffects = true;
        Trace($"## nmv {id}: LayerClear espera {(int)(remaining * 1000)} ms a que termine");
        return BuiltinResult.Wait;
    }

    private void LayerLoadNmv(int id, string file, int x, int y, int flags)
    {
        byte[]? bytes = _game?.Read(file);
        var nmv = new NmvFile();
        if (bytes == null || !nmv.Parse(bytes) || nmv.Frames.Count == 0)
        {
            Log($"missing animation {file}");
            return;
        }

        DumpNmv(file, bytes);
        ClearLayer(id);
        var sprite = new Sprite2D { ZIndex = LayerZ(id, flags & 0xFF) };
        // Fork: sin mezcla aditiva por flags; con el decodificador nuevo cada fotograma trae su alfa
        // (o se saca del brillo en los JPEG opacos de códec 3).

        _layers.AddChild(sprite);
        _layerSprites[id] = sprite;
        _layerFiles[id] = (file, true, flags);
        // Fork: en la serie A (numeración de A-5 en la SE) "sin bucle" también llega como 0x4000000
        // (p. ej. タイピング1_3.nmv con 0x4000401): se reproduce una vez y se queda en el último fotograma.
        var layer = new NmvLayer
        {
            File = nmv, Sprite = sprite, Loop = (flags & 0x4000) == 0 && (!_a1Game || (flags & 0x5000000) == 0),
            // Fork: "esperar al borrar" es 0x1000000 en la SE y A Plus, y 0x1000 en los A standalone con la
            // numeración vieja (el mazazo 打撃15_H.nmv llega como 0x3401 en A-1), igual que 0x4000/0x4000000.
            WaitOnClear = _a1Game && (flags & 0x1001000) != 0,
        };
        _nmvLayers[id] = layer;
        _traceNmvPolarity = (polarity, mean) => Trace($"## nmv {file}: brillo medio {mean}, " +
            (polarity > 0 ? "claro sobre oscuro" : "oscuro sobre claro (se dibuja en blanco)") + $", bucle {(layer.Loop ? "sí" : "no")}");
        ShowNmvFrame(layer, 0);
        _traceNmvPolarity = null;
        sprite.Position = LayerPoint(sprite, x, y);
        TraceNmv(file, nmv, sprite, flags);
    }

    private void UpdateNmvLayers(double delta)
    {
        foreach (var (id, layer) in _nmvLayers)
        {
            if (!GodotObject.IsInstanceValid(layer.Sprite))
            {
                continue;
            }

            layer.Time += delta * 1000;
            int duration = Math.Max(layer.File.DurationMs, 1);
            double time = layer.Loop ? layer.Time % duration : Math.Min(layer.Time, duration - 1);
            ShowNmvFrame(layer, layer.File.FrameAt((int)time));
        }
    }

    private static void ShowNmvFrame(NmvLayer layer, int index)
    {
        if (index == layer.Shown)
        {
            return;
        }

        if (!layer.Frames.TryGetValue(index, out ImageTexture? texture))
        {
            NmvFile.DecodedFrame? frame = layer.File.DecodeFrame(index);
            if (frame == null)
            {
                return;
            }

            Image color = frame.Color;
            color.Convert(Image.Format.Rgba8);
            if (frame.Alpha != null)
            {
                byte[] rgba = color.GetData();
                Image alpha = frame.Alpha;
                alpha.Convert(Image.Format.L8);
                byte[] a = alpha.GetData();
                int count = Math.Min(a.Length, rgba.Length / 4);
                for (int i = 0; i < count; i++)
                {
                    rgba[i * 4 + 3] = a[i];
                }

                color = Image.CreateFromData(color.GetWidth(), color.GetHeight(), false, Image.Format.Rgba8, rgba);
            }

            else if (frame.Jpeg.Length > 0 && layer.Sprite.Material == null)
            {
                // Fork: JPEG opaco (códec 3, fondo negro): el motor lo suma a la escena. Así la
                // llamarada se ve rosa/blanca sobre el cielo azul, como en el original.
                layer.Sprite.Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add };
            }

            texture = ImageTexture.CreateFromImage(color);
            layer.Frames[index] = texture;
        }

        layer.Sprite.Texture = texture;
        layer.Shown = index;
    }

    private static int LayerZ(int layer, int mode)
    {
        if (layer == VisualBackground)
        {
            return -3100;
        }

        int n = Math.Clamp(layer, 0, 400);
        if ((mode & 0x80) != 0)
        {
            return 1500 + n;
        }

        if ((mode & 0x02) != 0)
        {
            return 500 + n;
        }

        if ((mode & 0x40) != 0)
        {
            return -1000 + n;
        }

        if ((mode & 0x01) != 0)
        {
            return -1500 + n;
        }

        return -3000 + n;
    }

    private Sprite2D? Layer(int id) => _layerSprites.GetValueOrDefault(id);

    private Vector2 LayerPoint(Sprite2D sprite, int x, int y) =>
        new Vector2(x, y) + (sprite.Texture?.GetSize() ?? Vector2.Zero) / 2;

    private BuiltinResult LayerScale(int id, int time, int sx, int sy, int wait, bool chain = false)
    {
        Sprite2D? sprite = Layer(id);
        if (sprite == null)
        {
            return BuiltinResult.Continue;
        }

        var scale = new Vector2(sx, sy) / 100f;
        Tween? tween = EffectTween(sprite, "scale", time, chain);
        if (tween == null)
        {
            sprite.Scale = scale;
            return BuiltinResult.Continue;
        }

        tween.TweenProperty(sprite, "scale", scale, (time & 0xFFFF) / 100.0);
        if (wait != 0)
        {
            _waitTweens.Add(tween);
            _waitingEffects = true;
            return BuiltinResult.Wait;
        }

        return BuiltinResult.Continue;
    }

    private BuiltinResult LayerMove(int id, int time, int x, int y, int wait, bool chain = false)
    {
        Sprite2D? sprite = Layer(id);
        return sprite == null ? BuiltinResult.Continue : Animate(sprite, "position", LayerPoint(sprite, x, y), time, wait, chain);
    }

    private const string VisualPrefix = "visual:";
    private const string SpmPrefix = "spm:";

    private (Image Image, Vector2I Origin)? SpmFrame(string key)
    {
        string[] parts = key.Split(':');
        return parts.Length == 3 && int.TryParse(parts[2], out int animation) ? _game?.RenderSpm(parts[1], animation) : null;
    }

    private Image? VisualImage(int visual)
    {
        object[]? row = _game?.VisualRow(visual);
        if (row == null || row[8] is not string baseName || baseName.Length == 0 || _game!.LoadImage(baseName) is not Image baseImage)
        {
            return null;
        }

        if (row[9] is not string overlayName || overlayName.Length == 0 || VisualOverlay(overlayName) is not Image overlay)
        {
            return baseImage;
        }

        Image picture = (Image)baseImage.Duplicate();
        if (picture.GetFormat() != overlay.GetFormat())
        {
            picture.Convert(overlay.GetFormat());
        }

        picture.BlendRect(overlay, new Rect2I(Vector2I.Zero, overlay.GetSize()), new Vector2I((int)row[10], (int)row[11]));
        return picture;
    }

    private readonly Dictionary<string, Image> _opaqueImages = new(StringComparer.OrdinalIgnoreCase);

    private Image OpaqueImage(string name, Image image)
    {
        if (_opaqueImages.TryGetValue(name, out Image? cached))
        {
            return cached;
        }

        if (!image.DetectAlpha().Equals(Image.AlphaMode.None))
        {
            Image copy = (Image)image.Duplicate();
            copy.Convert(Image.Format.Rgba8);
            byte[] data = copy.GetData();
            for (int i = 3; i < data.Length; i += 4)
            {
                data[i] = 255;
            }

            image = Image.CreateFromData(copy.GetWidth(), copy.GetHeight(), false, Image.Format.Rgba8, data);
        }

        if (_opaqueImages.Count > 16)
        {
            _opaqueImages.Clear();
        }

        _opaqueImages[name] = image;
        return image;
    }

    private readonly Dictionary<string, Image> _keyedOverlays = new(StringComparer.OrdinalIgnoreCase);

    private Image? VisualOverlay(string name)
    {
        if (_game?.LoadImage(name) is not Image overlay)
        {
            return null;
        }

        if (!name.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
        {
            return overlay;
        }

        if (_keyedOverlays.TryGetValue(name, out Image? keyed))
        {
            return keyed;
        }

        Image copy = (Image)overlay.Duplicate();
        copy.Convert(Image.Format.Rgba8);
        byte[] data = copy.GetData();
        for (int i = 0; i < data.Length; i += 4)
        {
            if (data[i] == 0 && data[i + 1] == 0 && data[i + 2] == 0)
            {
                data[i + 3] = 0;
            }
        }

        keyed = Image.CreateFromData(copy.GetWidth(), copy.GetHeight(), false, Image.Format.Rgba8, data);
        if (_keyedOverlays.Count > 16)
        {
            _keyedOverlays.Clear();
        }

        _keyedOverlays[name] = keyed;
        return keyed;
    }

    private void LayerLoadImage(int id, string file, int x, int y, int mode)
    {
        Image? image;
        if (file.StartsWith(VisualPrefix, StringComparison.Ordinal) && int.TryParse(file[VisualPrefix.Length..], out int visual))
        {
            image = VisualImage(visual);
        }
        else if (file.StartsWith(SpmPrefix, StringComparison.Ordinal) && SpmFrame(file) is { } frame)
        {
            image = frame.Image;
            x += frame.Origin.X;
            y += frame.Origin.Y;
        }
        else
        {
            image = _game?.LoadImage(file);
            if (image != null && _originalGame && (mode & 1) != 0 && file.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
            {
                image = OpaqueImage(file, image);
            }
        }
        if (image == null && _game != null && BaseImageName(file) is string baseName)
        {
            // Fork: nombre traducido por error en el parche; se usa el del script japonés.
            image = _game.LoadImage(baseName) ?? (LooksLikeImage(baseName) ? null : _game.LoadImage(baseName + ".png"));
            Trace($"## imagen {file} -> {baseName}{(image == null ? " (tampoco existe)" : "")}");
        }

        if (image == null)
        {
            Log($"missing picture {file}");
            return;
        }

        if (_nmvLayers.ContainsKey(id))
        {
            ClearLayer(id);
        }

        if (!_layerSprites.TryGetValue(id, out Sprite2D? sprite))
        {
            sprite = new Sprite2D();
            _layers.AddChild(sprite);
            _layerSprites[id] = sprite;
        }

        sprite.ZIndex = LayerZ(id, mode);
        sprite.Material = null;
        sprite.Texture = Upscaler.Texture(image);
        _layerImages[id] = image;
        _layerFiles[id] = (file, false, mode);
        if (_system.SeenImages.Add(file.ToLowerInvariant()))
        {
            MarkSystemDirty();
        }
        foreach (string property in new[] { "position", "scale", "modulate:a", "rotation_degrees" })
        {
            EffectTween(sprite, property, 0);
        }

        sprite.Scale = Vector2.One;
        sprite.Position = LayerPoint(sprite, x, y);
        sprite.Modulate = Colors.White;
        sprite.RotationDegrees = 0;
    }

    private void ClearLayer(int id)
    {
        if (id < 0)
        {
            foreach (Sprite2D sprite in _layerSprites.Values)
            {
                sprite.QueueFree();
            }

            _layerSprites.Clear();
            _nmvLayers.Clear();
            _buttons.Clear();
            _layerImages.Clear();
            _layerFiles.Clear();
            _leavingLayers.Clear();
            ForgetOriginalLayer(-1);
            return;
        }

        _nmvLayers.Remove(id);
        _buttons.Remove(id);
        _layerImages.Remove(id);
        _layerFiles.Remove(id);
        _leavingLayers.Remove(id);
        ForgetOriginalLayer(id);
        if (_layerSprites.Remove(id, out Sprite2D? one))
        {
            one.QueueFree();
        }
    }

    private Sprite2D? Stand(int slot) => _stands.GetValueOrDefault(slot);

    private Vector2 StandHome(int slot) => _game?.StandPosition(slot) ?? new Vector2(400, 600);

    private sealed class StandInfo
    {
        public int Character = -1;
        public readonly Queue<(Vector2 Target, double Seconds, int Mode)> Motions = new();
        public Tween? Motion;
        public Tween? Fade;

        // La stand está apareciendo (va hacia opaca): un guardado en ese momento la guarda opaca.
        public bool FadingIn;

        // Stand pedida durante el salto a la siguiente decisión: su imagen se arma al parar.
        public int PendingStand = -1;
    }

    // Durante el salto no se arma la imagen de cada stand (en Android era lo que más tardaba después de
    // los mensajes): se crea la stand sin imagen y solo se arman las que quedan en pantalla al parar.
    private void StandShowDeferred(int slot, int standId)
    {
        int character = _game?.StandCharacter(standId) ?? -1;
        foreach (var (otherSlot, other) in new List<KeyValuePair<int, Sprite2D>>(_stands))
        {
            if (otherSlot != slot && character >= 0 && Info(other).Character == character)
            {
                StandHide(otherSlot, 0);
            }
        }

        if (_stands.TryGetValue(slot, out Sprite2D? current) && Info(current).Character != character)
        {
            StandHide(slot, 0);
            current = null;
        }

        _standIds[slot] = standId;
        if (current == null)
        {
            current = new Sprite2D
            {
                Centered = false,
                ZIndex = -2000 + slot,
                Position = StandHome(slot),
            };
            _layers.AddChild(current);
            _stands[slot] = current;
        }

        Info(current).Character = character;
        Info(current).PendingStand = standId;
    }

    private void BuildPendingStands()
    {
        foreach (Sprite2D sprite in _stands.Values)
        {
            StandInfo info = Info(sprite);
            if (info.PendingStand < 0)
            {
                continue;
            }

            if (_game?.StandTexture(info.PendingStand) is { } picture)
            {
                sprite.Texture = picture.Texture;
                sprite.Offset = -picture.Origin;
            }

            info.PendingStand = -1;
        }
    }

    private BuiltinResult WaitOriginalStand(int slot)
    {
        if (Skipping || Stand(slot) is not { } sprite)
        {
            return BuiltinResult.Continue;
        }

        StandInfo info = Info(sprite);
        var running = new List<Tween>();
        foreach (Tween? tween in new[] { info.Motion, info.Fade })
        {
            if (tween != null && tween.IsValid() && tween.IsRunning())
            {
                running.Add(tween);
            }
        }

        foreach (var (key, tween) in _effectTweens)
        {
            if (key.Item1 == sprite.GetInstanceId() && tween.IsValid() && tween.IsRunning())
            {
                running.Add(tween);
            }
        }

        if (running.Count == 0)
        {
            return BuiltinResult.Continue;
        }

        _waitTweens.AddRange(running);
        _waitingEffects = true;
        return BuiltinResult.Wait;
    }

    private readonly Dictionary<Sprite2D, StandInfo> _standInfo = new();

    private StandInfo Info(Sprite2D sprite)
    {
        if (!_standInfo.TryGetValue(sprite, out StandInfo? info))
        {
            info = new StandInfo();
            _standInfo[sprite] = info;
        }

        return info;
    }

    private void StandShow(int slot, int standId, int time)
    {
        if (_jumpToChoice)
        {
            StandShowDeferred(slot, standId);
            return;
        }

        var picture = _game?.StandTexture(standId);
        if (picture == null)
        {
            Log($"missing character picture for stand {standId}");
            return;
        }

        int character = _game?.StandCharacter(standId) ?? -1;
        foreach (var (otherSlot, other) in new List<KeyValuePair<int, Sprite2D>>(_stands))
        {
            if (otherSlot != slot && character >= 0 && Info(other).Character == character)
            {
                StandHide(otherSlot, 0);
            }
        }

        if (_stands.TryGetValue(slot, out Sprite2D? current) && Info(current).Character != character)
        {
            StandHide(slot, time);
            current = null;
        }

        _standIds[slot] = standId;
        if (current != null)
        {
            if (time > 0 && !Skipping && current.Texture != picture.Value.Texture && current.Texture != null)
            {
                foreach (Node child in current.GetChildren())
                {
                    if (child is Sprite2D old && old.HasMeta("fade"))
                    {
                        old.QueueFree();
                    }
                }

                var ghost = new Sprite2D { Centered = false, Texture = current.Texture, Offset = current.Offset };
                ghost.SetMeta("fade", true);
                current.AddChild(ghost);
                Tween fade = ghost.CreateTween();
                fade.TweenProperty(ghost, "modulate:a", 0f, time / 100.0);
                fade.TweenCallback(Callable.From(ghost.QueueFree));
                Info(current).Fade = fade;
                Info(current).FadingIn = false;
            }

            current.Texture = picture.Value.Texture;
            current.Offset = -picture.Value.Origin;
            Info(current).Character = character;
            return;
        }

        var sprite = new Sprite2D
        {
            Centered = false,
            ZIndex = -2000 + slot,
            Texture = picture.Value.Texture,
            Offset = -picture.Value.Origin,
            Position = StandHome(slot),
            // Al saltar o en modo salto aparece de una vez (antes quedaba a medio aparecer y así se guardaba).
            Modulate = new Color(1, 1, 1, time > 0 && !Skipping ? 0 : 1),
        };
        _layers.AddChild(sprite);
        _stands[slot] = sprite;
        Info(sprite).Character = character;
        if (time > 0 && !Skipping)
        {
            Tween fadeIn = sprite.CreateTween();
            fadeIn.TweenProperty(sprite, "modulate:a", 1.0f, time / 100.0);
            Info(sprite).Fade = fadeIn;
            Info(sprite).FadingIn = true;
        }
    }

    private BuiltinResult StandMotion(int slot, int packed, int dx, int dy, int wait)
    {
        Sprite2D? sprite = Stand(slot);
        if (sprite == null)
        {
            return BuiltinResult.Continue;
        }

        StandInfo info = Info(sprite);
        Vector2 target = StandHome(slot) + new Vector2(dx, dy);
        int time = packed & 0xFFFF;
        int mode = (packed >> 16) & 0xFFFF;
        if (time <= 0 && info.Motion == null)
        {
            sprite.Position = target;
            return BuiltinResult.Continue;
        }

        info.Motions.Enqueue((target, time / 100.0, mode));
        if (info.Motion == null)
        {
            NextMotion(sprite, info);
        }

        if (wait != 0 && info.Motion != null)
        {
            _waitTweens.Add(info.Motion);
            _waitingEffects = true;
            return BuiltinResult.Wait;
        }

        return BuiltinResult.Continue;
    }

    private void NextMotion(Sprite2D sprite, StandInfo info)
    {
        info.Motion = null;
        if (!GodotObject.IsInstanceValid(sprite) || info.Motions.Count == 0)
        {
            return;
        }

        var (target, seconds, mode) = info.Motions.Dequeue();
        Tween tween = sprite.CreateTween();
        tween.SetTrans(Tween.TransitionType.Quad);
        tween.SetEase(mode switch
        {
            1 => Tween.EaseType.Out,
            2 => Tween.EaseType.In,
            3 => Tween.EaseType.InOut,
            _ => Tween.EaseType.InOut,
        });
        tween.TweenProperty(sprite, "position", target, Math.Max(seconds, 1 / 60.0));
        tween.TweenCallback(Callable.From(() => NextMotion(sprite, info)));
        info.Motion = tween;
    }

    private void StandStopMotion(int slot)
    {
        Sprite2D? sprite = Stand(slot);
        if (sprite == null)
        {
            return;
        }

        StandInfo info = Info(sprite);
        info.Motions.Clear();
        info.Motion?.Kill();
        info.Motion = null;
        sprite.Position = StandHome(slot);
    }

    private void StandMoveSlot(int from, int to, int packed)
    {
        if (from == to || !_stands.Remove(from, out Sprite2D? sprite))
        {
            return;
        }

        int movedId = _standIds.GetValueOrDefault(from, -1);
        if (_standIds.TryGetValue(to, out int occupantId))
        {
            _standIds[from] = occupantId;
        }
        else
        {
            _standIds.Remove(from);
        }

        if (movedId >= 0)
        {
            _standIds[to] = movedId;
        }

        if (_stands.TryGetValue(to, out Sprite2D? occupant))
        {
            _stands[from] = occupant;
            occupant.ZIndex = -2000 + from;
            occupant.CreateTween().TweenProperty(occupant, "position", StandHome(from), Math.Max((packed & 0xFFFF) / 100.0, 1 / 60.0));
        }

        _stands[to] = sprite;
        sprite.ZIndex = -2000 + to;
        Tween tween = sprite.CreateTween().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.InOut);
        tween.TweenProperty(sprite, "position", StandHome(to), Math.Max((packed & 0xFFFF) / 100.0, 1 / 60.0));

        if (_originalGame && _game?.StandExit(to) == true)
        {
            tween.TweenCallback(Callable.From(() =>
            {
                if (_stands.TryGetValue(to, out Sprite2D? there) && there == sprite)
                {
                    StandHide(to, 0);
                }
            }));
        }
    }

    private readonly HashSet<Sprite2D> _leavingStands = new();

    private void StandHide(int slot, int time)
    {
        time &= 0xFFFF;
        if (slot < 0)
        {
            foreach (Sprite2D leaving in _leavingStands)
            {
                if (IsInstanceValid(leaving))
                {
                    leaving.QueueFree();
                }
            }

            _leavingStands.Clear();
        }

        var slots = slot < 0 ? new List<int>(_stands.Keys) : new List<int> { slot };
        foreach (int s in slots)
        {
            _standIds.Remove(s);
            if (!_stands.Remove(s, out Sprite2D? sprite))
            {
                continue;
            }

            if (_standInfo.Remove(sprite, out StandInfo? info))
            {
                info.Motion?.Kill();
            }

            if (time > 0 && !Skipping)
            {
                _leavingStands.Add(sprite);
                Tween tween = sprite.CreateTween();
                tween.TweenProperty(sprite, "modulate:a", 0.0f, time / 100.0);
                tween.TweenCallback(Callable.From(() =>
                {
                    _leavingStands.Remove(sprite);
                    sprite.QueueFree();
                }));
            }
            else
            {
                sprite.QueueFree();
            }
        }
    }

    private static readonly Vector2 WindowAnchor = new(0, 425);

    private void ShowMessage(int faceStand, string raw, int mode = 0)
    {
        PrepareMessageMode(mode);
        AchievementMessage(raw);
        bool append = _messageContinues && _window.Visible && _shownRaw.Length > 0;
        _messageContinues = false;
        if (!append)
        {
            _messageStartMs = Time.GetTicksMsec();
        }
        int shownBefore = append ? TypedTotal : 0;
        Match voice = VoiceTag.Match(raw);
        if (!append || voice.Success)
        {
            _lastVoice = voice.Success ? voice.Groups[1].Value : "";
        }

        // Al saltar a la siguiente decisión no se cargan voces (el audio está silenciado); la última se reproduce al parar.
        if (voice.Success && !_jumpToChoice)
        {
            PlayVoice(_lastVoice);
        }

        if (append)
        {
            raw = ContinuationEnd.Replace(_shownRaw, "") + raw;
            if (_speaker.Length == 0 && !_ogAppendNoName)
            {
                _speaker = _shownName;
                _speakerKey = _shownNameKey;
            }
        }

        bool appendNoName = _ogAppendNoName;
        _ogAppendNoName = false;

        _shownRaw = raw;
        string text = NexasScript.CleanText(raw);
        // Durante el salto tampoco se cambia el texto del cuadro (Godot lo vuelve a maquetar al momento).
        if (!(_jumpToChoice && AStyleText))
        {
            _messageText.Text = text;
        }
        _shownText = text;
        _shownName = _speaker;
        _shownNameKey = _speakerKey;
        _currentReadKey = _vm != null ? $"{_vm.ScriptName}:{_vm.InstructionPointer}" : "";
        if (append && _backlog.Count > 0)
        {
            // Fork: se actualiza la entrada (conserva punto, color y tamaño @s).
            _backlog[^1] = _backlog[^1] with { Name = appendNoName ? _backlog[^1].Name : _speaker, Text = text };
        }
        else
        {
            RecordMessage(_speaker, text, _lastVoice);
        }

        _aTagW = _aTagH = 0;
        if (AStyleText && BacklogSizeTag.Match(raw) is { Success: true } sizeTag)
        {
            int tagged = int.Parse(sizeTag.Groups[1].Value);
            if (_backlog.Count > 0)
            {
                _backlog[^1].TextSize = tagged;
            }

            // Fork: el cuadro de la serie A también respeta @sWWHH (ancho, alto, interlineado y renglones).
            if (ASizeTag.Match(raw) is { Success: true } both && int.Parse(both.Groups[2].Value) > 0 && tagged > 0)
            {
                _aTagW = tagged;
                _aTagH = int.Parse(both.Groups[2].Value);
            }
        }
        _windowHidden = false;
        // Al saltar a la siguiente decisión no se dibuja cada mensaje (en Android era lo que más tardaba):
        // se guarda el último y se dibuja cuando el salto se detiene.
        if (_jumpToChoice && AStyleText)
        {
            _jumpPendingMessage = (faceStand, raw, mode, _speaker, _speakerKey);
            _window.Visible = true;
        }
        else
        {
            RenderMessage(faceStand, raw, mode, shownBefore);
        }
        _speaker = "";
        _speakerKey = "";
        SaveData? previousPoint = _lastMessagePoint;
        RememberMessagePoint();
        if (!append && !_restoring && !ReferenceEquals(previousPoint, _lastMessagePoint))
        {
            MarkBacklogPoint(_lastMessagePoint);
        }
    }

    private (int Face, string Raw, int Mode, string Speaker, string SpeakerKey)? _jumpPendingMessage;

    private void RenderMessage(int faceStand, string raw, int mode, int shownBefore)
    {
        StartTyping();
        _nameText.Text = OgClassic ? "" : _speaker;
        _nameText.Visible = _nameText.Text.Length > 0;
        if (AStyleText)
        {
            FitAStyleLines();
        }
        else if (!_originalGame && _system.Language is LanguagePacks.English or LanguagePacks.Spanish)
        {
            // Fork: antes en Windows no se ajustaba nada y Godot volvía a partir las líneas
            // que el parche inglés ya trae cortadas (doble corte y desborde del cuadro).
            FitEnglishLines();
        }
        else if (!_originalGame && !OS.HasFeature("windows"))
        {
            FitMessageLines();
        }
        Color? color = _originalGame ? OriginalMessageColor(_speakerKey) : SpeakerTextColor(_speakerKey);
        _nameText.AddThemeColorOverride("font_color", color ?? Colors.White);
        if (AStyleText)
        {
            SetATextColor(mode == FreeTextMode ? null : color);
            if (_speakerKey.Length > 0)
            {
                Trace($"## color de texto {_speakerKey}: {(color is Color c ? c.ToHtml(false) : "ninguno (blanco)")}");
            }
        }

        if (_originalGame)
        {
            StyleOriginalMessage(color);
        }

        ApplyOriginalMarkup(raw);
        if (_originalGame)
        {
            UpdateOriginalRows();
        }

        if (shownBefore > 0)
        {
            _typed = Math.Min(shownBefore, TypedTotal);
            SetTypedCharacters((int)_typed);
        }

        ApplyScreenText(raw);
        SetWindowVisible(true);
        TraceProgress();
        foreach (NmvLayer shownLayer in _nmvLayers.Values)
        {
            shownLayer.MessageShown = true;
        }

        _clickIcon.Visible = !_screenTextActive;
        _clickFrame = 0;
        _clickTime = 0;
        ApplyMessageMode(mode, raw);
        // Fork: en Majikoi S la cara automática (-1) solo va cuando el primer argumento de ShowMessage no es 0
        // (102, 104, 120…); con 0 el original no pone cara (la "Chica" del inicio, antes de tener nombre).
        bool autoFace = faceStand == -1 && AStyleText && !SStyleGame;
        ShowAFace(autoFace ? SpeakerFace(raw) : FaceForSpeaker(faceStand, raw));
    }

    private void RenderPendingJumpMessage()
    {
        if (_jumpPendingMessage is not { } pending)
        {
            return;
        }

        _jumpPendingMessage = null;
        _messageText.Text = NexasScript.CleanText(pending.Raw);
        _speaker = pending.Speaker;
        _speakerKey = pending.SpeakerKey;
        RenderMessage(pending.Face, pending.Raw, pending.Mode, 0);
        _speaker = "";
        _speakerKey = "";
    }

    private void FitPlusEnglish()
    {
        FitEnglishLines();
        Font font = MessageFont;
        int nameSize = (int)Math.Round(22 * TextScale);
        float nameWidth = font.GetStringSize(_nameText.Text, HorizontalAlignment.Left, -1, nameSize).X;
        float centre = _namePlateCentre ??= _nameText.Position.X + _nameText.Size.X / 2;
        float left = Math.Max(4, centre - nameWidth / 2);
        _nameText.Size = new Vector2(Math.Max(300, nameWidth + 8), _nameText.Size.Y);
        _nameText.Position = new Vector2(left - (_nameText.Size.X - nameWidth) / 2, _nameText.Position.Y);
    }

    // Fork: sangría colgante como el motor original. Si el mensaje abre con 「 『 （ y trae
    // saltos de línea explícitos, las líneas siguientes se desplazan media celda.
    private static string HangingIndent(string text)
    {
        if (text.Length == 0 || text.IndexOf('\n') < 0 || text[0] is not ('「' or '『' or '（'))
        {
            return text;
        }

        string[] lines = text.Split('\n');
        for (int i = 1; i < lines.Length; i++)
        {
            if (lines[i].Length > 0 && !char.IsWhiteSpace(lines[i][0]))
            {
                lines[i] = " " + lines[i];
            }
        }

        return string.Join('\n', lines);
    }

    // Fork: respeta los cortes del parche y reduce el tamaño hasta que cada línea quepa
    // a lo ancho y el total no pase de 4 líneas (antes solo se hacía en A-Plus).
    private void FitEnglishLines()
    {
        _messageText.Text = HangingIndent(_messageText.Text);
        Font font = MessageFont;
        int lineHeight = (int)Math.Round(30 * TextScale);
        int size = (int)Math.Round(22 * TextScale);
        float width = _messageText.Size.X;
        const TextServer.LineBreakFlag breaks = TextServer.LineBreakFlag.Mandatory | TextServer.LineBreakFlag.WordBound |
                                                 TextServer.LineBreakFlag.Adaptive;
        string[] lines = _messageText.Text.Split('\n');
        bool Fits(int s)
        {
            foreach (string line in lines)
            {
                if (font.GetStringSize(line, HorizontalAlignment.Left, -1, s).X > width)
                {
                    return false;
                }
            }

            return Math.Round(font.GetMultilineStringSize(_messageText.Text, HorizontalAlignment.Left, width, s, -1, breaks).Y /
                              font.GetHeight(s)) <= 4;
        }

        while (size > 15 && !Fits(size))
        {
            size--;
        }

        _messageText.AddThemeFontSizeOverride("font_size", size);
        _messageText.AddThemeConstantOverride("line_spacing", Math.Max(0, (int)Math.Round(lineHeight * size / (22f * TextScale)) - (int)font.GetHeight(size)));
    }

    private float? _namePlateCentre;

    private void FitMessageLines()
    {
        Font font = MessageFont;
        int lineHeight = (int)Math.Round(30 * TextScale);
        int size = (int)Math.Round(22 * TextScale);
        float width = _messageText.Size.X;
        const TextServer.LineBreakFlag breaks = TextServer.LineBreakFlag.Mandatory | TextServer.LineBreakFlag.WordBound |
                                                 TextServer.LineBreakFlag.Adaptive;
        string text = _messageText.Text;
        while (size > 14 && Math.Round(font.GetMultilineStringSize(text, HorizontalAlignment.Left, width, size, -1, breaks).Y /
                                       font.GetHeight(size)) > 4)
        {
            size--;
        }

        _messageText.AddThemeFontSizeOverride("font_size", size);
        _messageText.AddThemeConstantOverride("line_spacing", Math.Max(0, (int)Math.Round(lineHeight * size / (22f * TextScale)) - (int)font.GetHeight(size)));
    }

    private void CloseMessageWindow()
    {
        _jumpPendingMessage = null;
        _messageContinues = false;
        _shownRaw = "";
        HideScreenText();
        SetWindowVisible(false);
        _messageText.Text = "";
        _nameText.Text = "";
    }

    private void SetWindowVisible(bool visible)
    {
        if (_screenText != null)
        {
            _screenText.Visible = visible && _screenTextActive;
        }

        if (_screenTextActive)
        {
            visible = false;
        }

        _window.Visible = visible;
        _messageText.Visible = visible;
        _nameText.Visible = visible && _nameText.Text.Length > 0 && !_freeText;
        if (_freeText)
        {
            _window.Visible = false;
        }

        UpdateARules(visible);
        UpdateAFace(visible);
        if (!visible)
        {
            _clickIcon.Visible = false;
        }
    }

    private void UpdateClickIcon(double delta)
    {
        if (!_clickIcon.Visible || _clickFrames.Count == 0)
        {
            return;
        }

        _clickTime += delta * 60;
        while (_clickTime >= Math.Max(1, _clickFrames[_clickFrame].Duration))
        {
            _clickTime -= Math.Max(1, _clickFrames[_clickFrame].Duration);
            _clickFrame = (_clickFrame + 1) % _clickFrames.Count;
        }

        var pattern = _game?.InterfacePattern(_clickFrames[_clickFrame].Pattern);
        if (pattern != null)
        {
            _clickIcon.Texture = _clickTextures[_clickFrame];
            _clickIcon.Offset = pattern.Value.Origin;
        }
    }

    private void AddChoice(int index, string text)
    {
        while (_choices.Count <= index)
        {
            _choices.Add("");
        }

        _choices[index] = NexasScript.CleanText(text);
    }

    private Control ChoicePlate(int firstAnimation, int height, float width = 560)
    {
        var plate = new Control { Size = new Vector2(width, height), MouseFilter = MouseFilterEnum.Ignore };
        var left = UiTexture(firstAnimation);
        var middle = UiTexture(firstAnimation + 1);
        var right = UiTexture(firstAnimation + 2);
        float leftWidth = left?.Texture.GetWidth() ?? 8;
        float rightWidth = right?.Texture.GetWidth() ?? 8;
        plate.AddChild(new TextureRect { Texture = left?.Texture, Position = Vector2.Zero, Size = new Vector2(leftWidth, height), MouseFilter = MouseFilterEnum.Ignore });
        plate.AddChild(new TextureRect
        {
            Texture = middle?.Texture,
            Position = new Vector2(leftWidth, 0),
            Size = new Vector2(width - leftWidth - rightWidth, height),
            StretchMode = TextureRect.StretchModeEnum.Scale,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            MouseFilter = MouseFilterEnum.Ignore,
        });
        plate.AddChild(new TextureRect { Texture = right?.Texture, Position = new Vector2(width - rightWidth, 0), Size = new Vector2(rightWidth, height), MouseFilter = MouseFilterEnum.Ignore });
        return plate;
    }

    private bool KeepPromptWindow()
    {
        if (!_originalGame || OgClassic || _vm == null || _window.Visible || _backlog.Count == 0 ||
            !System.IO.Path.GetFileNameWithoutExtension(_vm.ScriptName).Equals("act_a_op", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        LogEntry last = _backlog[^1];
        _nameText.Text = last.Name;
        _messageText.Text = last.Text;
        SetWindowVisible(true);
        _clickIcon.Visible = false;
        return true;
    }

    private static readonly Color PickedChoiceColor = new(1f, 0.92f, 0.3f);

    // Opciones con tiempo límite: el salto a la siguiente decisión y el modo salto se detienen al empezar a
    // armarse la barra de tiempo, para que su animación (el borde que se llena) se vea entera.
    private void StopSkipBeforeTimedChoice(string file)
    {
        if (!file.Contains("TimeLimit", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (_jumpToChoice)
        {
            EndJump(false);
            Notice("次の選択肢まで進みました");
        }

        if (_skipMode)
        {
            SetSkipMode(false);
        }
    }

    private int _choiceTimerGeneration;

    private BuiltinResult ShowChoices(int timeLimit = 0)
    {
        int generation = ++_choiceTimerGeneration;
        AchievementChoice();
        RememberChoicePoint();
        SetSkipMode(false);
        SetAutoMode(false);
        foreach (Node child in _choiceBox.GetChildren())
        {
            child.QueueFree();
        }

        string choicePoint = _vm == null ? "" : $"{System.IO.Path.GetFileNameWithoutExtension(_vm.ScriptName)}:{_vm.InstructionPointer}:";
        bool keptWindow = KeepPromptWindow();
        var shownChoices = new List<string>(_choices);
        float width = 560;
        if (_originalGame)
        {
            Font choiceFont = OriginalTextFont;
            float longest = 0;
            foreach (string text in _choices)
            {
                longest = Math.Max(longest, choiceFont.GetStringSize(text, HorizontalAlignment.Left, -1, OriginalTextSize).X);
            }

            width = Math.Max(300, longest + 40);
            int count = 0;
            foreach (string text in _choices)
            {
                count += text.Length > 0 ? 1 : 0;
            }

            // Fork: sin cuadro, el original las centra hacia y=282 (medido en Steam: 238-325).
            float centre = _window.Visible ? 180 : OgClassic ? 282 : 260;
            _choiceBox.AddThemeConstantOverride("separation", 3);
            _choiceBox.Position = new Vector2((800 - width) / 2, centre - 47 / 2f - (count - 1) * 50 / 2f);
        }
        else if (_a1Game || timeLimit > 0)
        {
            // Fork: serie A como el original (medido en la A-2 suelta): placas del ancho de la opción más larga,
            // centradas en x y hacia y=282, con el texto a la izquierda.
            var probe = new Label();
            StyleText(probe);
            Font probeFont = probe.GetThemeFont("font");
            int probeSize = probe.GetThemeFontSize("font_size");
            probe.Free();
            float longest = 0;
            int count = 0;
            foreach (string text in _choices)
            {
                longest = Math.Max(longest, probeFont.GetStringSize(text, HorizontalAlignment.Left, -1, probeSize).X);
                count += text.Length > 0 ? 1 : 0;
            }

            width = Math.Clamp(longest + 28, 300, 760);
            float centre = _window.Visible ? 180 : 282;
            _choiceBox.AddThemeConstantOverride("separation", 3);
            _choiceBox.Position = new Vector2((800 - width) / 2, centre - 47 / 2f - (Math.Max(count, 1) - 1) * 50 / 2f);
        }

        for (int i = 0; i < _choices.Count; i++)
        {
            if (_originalGame && _choices[i].Length == 0)
            {
                continue;
            }

            int picked = i;
            var choice = new Control { CustomMinimumSize = new Vector2(width, 47), MouseFilter = MouseFilterEnum.Stop };
            Control normal = ChoicePlate(UiAnim(96), 47, width);
            Control lit = ChoicePlate(UiAnim(99), 40, width);
            lit.Position = new Vector2(0, 3);
            lit.Visible = false;
            choice.AddChild(normal);
            choice.AddChild(lit);
            var label = new Label
            {
                Text = _choices[i],
                Size = new Vector2(width, 47),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                MouseFilter = MouseFilterEnum.Ignore,
            };
            if (_originalGame)
            {
                StyleOriginalText(label, _originalFont ?? _font);
            // Fork: en el original el texto de la opción va a la izquierda de la placa, no centrado.
                if (OgClassic)
                {
                    label.HorizontalAlignment = HorizontalAlignment.Left;
                    label.Position = new Vector2(10, 0);
                    label.Size = new Vector2(width - 10, 47);
                }
            }
            else
            {
                StyleText(label);
                if (_a1Game || timeLimit > 0)
                {
                    label.HorizontalAlignment = HorizontalAlignment.Left;
                    label.Position = new Vector2(12, 0);
                    label.Size = new Vector2(width - 12, 47);
                }
            }

            Font labelFont = label.GetThemeFont("font");
            int labelSize = label.GetThemeFontSize("font_size");
            int fitted = labelSize;
            while (fitted > 10 && labelFont.GetStringSize(label.Text, HorizontalAlignment.Left, -1, fitted).X > width - 24)
            {
                fitted--;
            }

            if (fitted != labelSize)
            {
                label.AddThemeFontSizeOverride("font_size", fitted);
            }

            if (choicePoint.Length > 0 && _system.PickedChoices.Contains(choicePoint + picked))
            {
                label.AddThemeColorOverride("font_color", PickedChoiceColor);
            }

            choice.AddChild(label);
            choice.MouseEntered += () => lit.Visible = true;
            choice.MouseExited += () => lit.Visible = false;
            choice.GuiInput += @event =>
            {
                if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
                {
                    choice.AcceptEvent();
                    if (choicePoint.Length > 0 && _system.PickedChoices.Add(choicePoint + picked))
                    {
                        MarkSystemDirty();
                    }

                    _choiceBox.Visible = false;
                    if (_originalGame)
                    {
                        RecordChoice(shownChoices, picked);
                    }
                    else if (AStyleText)
                    {
                        RecordAChoice(shownChoices, picked);
                    }

                    if (keptWindow)
                    {
                        CloseMessageWindow();
                    }

                    _vm?.Resume(ScriptValue.Of(picked));
                }
            };
            _choiceBox.AddChild(choice);
        }

        if (_originalGame)
        {
            _choices.Clear();
        }

        _choiceBox.Visible = true;
        if (timeLimit > 0)
        {
            // Opción con tiempo límite: si se acaba, el motor devuelve -2 (el script lo pasa a -1 y salta a su
            // etiqueta de "no respondió").
            GetTree().CreateTimer(timeLimit / 100.0).Timeout += () =>
            {
                if (generation != _choiceTimerGeneration || !_choiceBox.Visible)
                {
                    return;
                }

                _choiceBox.Visible = false;
                if (keptWindow)
                {
                    CloseMessageWindow();
                }

                Trace("-- choice: time up");
                _vm?.Resume(ScriptValue.Of(-2));
            };
        }

        return BuiltinResult.Wait;
    }

    private void PlayVoice(string id, bool systemVoice = false)
    {
        if (!systemVoice && !VoiceAllowed(id))
        {
            return;
        }

        AudioStreamOggVorbis? stream;
        try
        {
            stream = _game?.LoadOgg(id);
        }
        catch (Exception e)
        {
            Log($"voice {id} could not be read: {e.Message}");
            return;
        }

        if (stream == null)
        {
            return;
        }

        _voice.Bus = systemVoice ? "SystemVoice" : "Voice";
        _voice.Stream = stream;
        _voice.Play();
    }

    private void PlayBgm(int number)
    {
        _bgmNumber = number;
        if (_system.HeardBgm.Add(number))
        {
            MarkSystemDirty();
        }

        string? name = _game?.BgmName(number);
        AudioStreamOggVorbis? stream = name != null ? _game?.LoadOgg(name) : null;
        if (stream == null)
        {
            Log($"missing BGM {number}");
            // Fork: si la pista nueva no carga, no dejar sonando la anterior (p. ej. la del título).
            EffectTween(_bgm, "volume_db", 0);
            _bgm.Stop();
            _bgm.Stream = null;
            return;
        }

        stream.Loop = true;
        _bgm.Stream = stream;
        EffectTween(_bgm, "volume_db", 0);
        _bgm.VolumeDb = 0;
        _bgm.Play();
        Log($"♪ {name}");
        FlashBgmTitle();
    }

    private void SetBgmVolume(int volume, int time)
    {
        float db = volume <= 0 ? -80f : Mathf.LinearToDb(Math.Min(volume, 100) / 100f);
        Tween? tween = EffectTween(_bgm, "volume_db", time);
        if (tween == null)
        {
            _bgm.VolumeDb = db;
            return;
        }

        tween.TweenProperty(_bgm, "volume_db", db, time / 100.0);
    }

    private void PlaySe(int channel, string name, bool loop)
    {
        AudioStreamOggVorbis? stream = name.Length > 0 ? _game?.LoadOgg(name) : null;
        if (stream == null)
        {
            return;
        }

        stream.Loop = loop;
        if (!_se.TryGetValue(channel, out AudioStreamPlayer? player))
        {
            player = new AudioStreamPlayer { Bus = "SE" };
            AddChild(player);
            _se[channel] = player;
        }

        EffectTween(player, "volume_db", 0);
        player.Stream = stream;
        player.VolumeDb = 0;
        player.Play();
    }

    private void FadeOut(AudioStreamPlayer player, int time)
    {
        if (player == _bgm)
        {
            _bgmNumber = -1;
        }

        Tween? tween = EffectTween(player, "volume_db", time);
        if (tween == null)
        {
            player.Stop();
            return;
        }

        tween.TweenProperty(player, "volume_db", -60.0f, time / 100.0);
        tween.TweenCallback(Callable.From(player.Stop));
    }

    private void BuildUi()
    {
        SetAnchorsPreset(LayoutPreset.FullRect);
        var background = new ColorRect { Color = Colors.Black, ZIndex = (int)RenderingServer.CanvasItemZMin, MouseFilter = MouseFilterEnum.Ignore };
        background.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(background);

        _stage = new Control { Size = Screen, ClipContents = true, MouseFilter = MouseFilterEnum.Ignore };
        AddChild(_stage);
        _layers = new Node2D();
        _stage.AddChild(_layers);
        BuildEffects();

        _font = new SystemFont { FontNames = new[] { "MS Gothic", "ＭＳ ゴシック", "MS UI Gothic", "Osaka-Mono", "monospace" } };
        MajikoiRPlus.Game.FontFallback.Cjk(_font);

        _fade = new ColorRect { Color = Colors.Black, Size = Screen, ZIndex = 400, MouseFilter = Control.MouseFilterEnum.Ignore };
        _fade.Modulate = new Color(1, 1, 1, 0);
        _stage.AddChild(_fade);

        _window = new Sprite2D { Centered = false, Position = WindowAnchor, Visible = false };
        _stage.AddChild(_window);

        _messageText = new Label
        {
            Position = WindowAnchor + new Vector2(170, 40),
            Size = new Vector2(600, 4 * 30),
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            VerticalAlignment = VerticalAlignment.Top,
            Visible = false,
        };
        StyleText(_messageText);
        _stage.AddChild(_messageText);

        _nameText = new Label
        {
            Position = WindowAnchor + new Vector2(108 - 150, 24 - 15),
            Size = new Vector2(300, 30),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Visible = false,
        };
        StyleText(_nameText);
        _stage.AddChild(_nameText);

        _clickIcon = new Sprite2D { Centered = false, Position = WindowAnchor + new Vector2(760, 140), Visible = false };
        _stage.AddChild(_clickIcon);

        _choiceBox = new VBoxContainer { Position = new Vector2(120, 140), Visible = false };
        _choiceBox.AddThemeConstantOverride("separation", 12);
        _stage.AddChild(_choiceBox);

        _log = new Label
        {
            Position = new Vector2(4, 4),
            Size = new Vector2(792, 420),
            Visible = false,
            AutowrapMode = TextServer.AutowrapMode.Off,
            ClipText = true,
        };
        _log.AddThemeColorOverride("font_color", Colors.Yellow);
        _log.AddThemeColorOverride("font_shadow_color", Colors.Black);
        _log.AddThemeFontSizeOverride("font_size", 12);
        _stage.AddChild(_log);

        _window.ZIndex = 0;
        _messageText.ZIndex = 1;
        _nameText.ZIndex = 1;
        _clickIcon.ZIndex = 2;
        _choiceBox.ZIndex = 3000;
        _log.ZIndex = 4000;

        _bgm = new AudioStreamPlayer();
        AddChild(_bgm);
        _voice = new AudioStreamPlayer();
        AddChild(_voice);

        GetViewport().SizeChanged += FitStage;
        FitStage();
    }

    private void LoadInterface()
    {
        var window = _game?.InterfacePattern(0);
        if (window != null)
        {
            _window.Texture = ImageTexture.CreateFromImage(window.Value.Image);
            _window.Offset = window.Value.Origin;
        }
        else
        {
            Log("Interface.spm message window not found");
        }

        _clickFrames.Clear();
        _clickTextures.Clear();
        foreach (var frame in _game?.InterfaceAnimation(UiAnim(10)) ?? new())
        {
            var pattern = _game?.InterfacePattern(frame.Pattern);
            if (pattern == null)
            {
                continue;
            }

            _clickFrames.Add(frame);
            _clickTextures.Add(Upscaler.Texture(pattern.Value.Image));
        }
    }

    private void StyleText(Label label)
    {
        Font font = MessageFont;
        label.AddThemeFontOverride("font", font);
        label.AddThemeFontSizeOverride("font_size", (int)Math.Round(22 * TextScale));
        label.AddThemeConstantOverride("line_spacing", Math.Max(0, (int)Math.Round(30 * TextScale) - (int)font.GetHeight((int)Math.Round(22 * TextScale))));
        label.AddThemeColorOverride("font_color", Colors.White);
        label.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, 0.8f));
        label.AddThemeConstantOverride("shadow_offset_x", 1);
        label.AddThemeConstantOverride("shadow_offset_y", 1);
        if (UseGrisaia && GrisaiaFont != null)
        {
            // Fork: contorno oscuro como el texto del motor original.
            label.AddThemeColorOverride("font_outline_color", new Color(0.12f, 0.1f, 0.08f));
            label.AddThemeConstantOverride("outline_size", Math.Max(2, (int)Math.Round(4 * TextScale)));
        }
        else
        {
            label.AddThemeConstantOverride("outline_size", 0);
        }
    }

    private void FitStage()
    {
        if (!IsInsideTree()) return;
        Vector2 size = GetViewportRect().Size;
        if (_mobile)
        {
            MobileFit(size);
            return;
        }

        float scale = Math.Min(size.X / Screen.X, size.Y / Screen.Y);
        _stage.Scale = new Vector2(scale, scale);
        _stage.Position = (size - Screen * scale) / 2;
    }

    // Fork: en el editor se usa res://debug_run; en la versión exportada, user://debug_run
    // (en Windows: %APPDATA%\Godot\app_userdata\Majikoi R+\debug_run).
    private static string DebugDir => OS.HasFeature("editor") ? "res://debug_run" : AndroidDebugDir ?? "user://debug_run";

    // En Android los registros van a la carpeta de la app que se ve al conectar el teléfono al PC
    // (Almacenamiento interno › Android › data › <paquete> › files › debug), con una carpeta por juego,
    // para poder copiarlos sin adb. user:// es interno y solo se alcanza con adb.
    private static string? _androidDebugDir;
    private static bool _androidDebugDirChecked;

    private static string? AndroidDebugDir
    {
        get
        {
            if (_androidDebugDirChecked)
            {
                return _androidDebugDir;
            }

            _androidDebugDirChecked = true;
            if (!OS.HasFeature("android"))
            {
                return null;
            }

            // user:// es /data/user/0/<paquete>/files; Documents es /storage/emulated/0/Documents.
            string internalDir = OS.GetUserDataDir().TrimEnd('/');
            string package = internalDir.EndsWith("/files", StringComparison.Ordinal) ? internalDir[..^6].GetFile() : "";
            string shared = OS.GetSystemDir(OS.SystemDir.Documents).TrimEnd('/').GetBaseDir();
            if (package.Length == 0 || shared.Length == 0)
            {
                return null;
            }

            string dir = shared + "/Android/data/" + package + "/files/debug";
            if (DirAccess.MakeDirRecursiveAbsolute(dir) != Error.Ok && !DirAccess.DirExistsAbsolute(dir))
            {
                return null;
            }

            _androidDebugDir = dir;
            return dir;
        }
    }

    private const bool DebugCapture = false;

    // Fork: el registro también se activa con el argumento --trace (p. ej. "MajikoiRPlus.exe --trace"),
    // sin capturas de pantalla, para poder diagnosticar desde la versión exportada.
    private static bool TraceRequested =>
        Array.Exists(OS.GetCmdlineArgs(), a => a == "--trace") ||
        Array.Exists(OS.GetCmdlineUserArgs(), a => a == "--trace") ||
        GameIdentity.TraceLogs;

    public static string DebugFolder => ProjectSettings.GlobalizePath(DebugDir);

    private static bool ShotsEnabled => DebugCapture && OS.HasFeature("editor");

    private const int MaxShots = 80;
    private FileAccess? _trace;
    private int _shots;

    // Fork: vuelca la fila 0 de system.dat (índice=valor) para mapear el diseño de cada juego (A1–A5).
    private void TraceSystemTable()
    {
        if (_trace == null || _game?.SystemTable is not DatTable table || table.Rows.Count == 0)
        {
            return;
        }

        object[] row = table.Rows[0];
        var line = new System.Text.StringBuilder($"## system.dat ({row.Length} campos):");
        for (int i = 0; i < row.Length; i++)
        {
            line.Append(i % 16 == 0 ? "\n  " : "  ").Append(i).Append('=').Append(row[i]);
        }

        Trace(line.ToString());
    }

    // Fork: la carpeta de registros se vacía una sola vez por sesión del launcher, y cada juego escribe
    // su propio trace_<juego>.txt (se abre en StartGame). Así, con varios juegos abiertos o abriendo uno
    // tras otro, no se borra lo de los demás. Si el mismo juego se vuelve a abrir en la misma sesión,
    // se añade al final de su archivo. Se activa con --trace o con "Guardar registros" en Ajustes.
    private static bool _debugRunCleaned;
    private static readonly HashSet<string> _tracedThisSession = new();
    private bool _traceEnabled;
    private readonly List<string> _pendingTrace = new();

    private void OpenDebugRun()
    {
        if (!(DebugCapture && OS.HasFeature("editor")) && !TraceRequested)
        {
            return;
        }

        _traceEnabled = true;
        string dir = ProjectSettings.GlobalizePath(DebugDir);
        if (!_debugRunCleaned && DirAccess.DirExistsAbsolute(dir))
        {
            foreach (string file in DirAccess.GetFilesAt(dir))
            {
                DirAccess.RemoveAbsolute(dir.PathJoin(file));
            }
        }
        else if (!DirAccess.DirExistsAbsolute(dir))
        {
            DirAccess.MakeDirRecursiveAbsolute(dir);
        }

        _debugRunCleaned = true;
        using (var ignore = FileAccess.Open(DebugDir + "/.gdignore", FileAccess.ModeFlags.Write))
        {
        }
    }

    private string TraceKey()
    {
        int dramaCd = GameData.DramaCdNumber(_gameDirectory);
        return _originalGame ? (dramaCd > 0 ? $"dramacd{dramaCd}" : "majikoi")
            : _plusGame ? "a-plus"
            : _sparkGame ? "spark"
            : _seEngine ? $"se-a{GameData.SeGame}"
            : _a5Game ? "a5" : _a4Game ? "a4" : _a3Game ? "a3" : _a2Game ? "a2" : _a1Game ? "a1" : "s";
    }

    private void OpenGameTrace()
    {
        if (!_traceEnabled)
        {
            return;
        }

        _trace?.Close();
        string key = TraceKey();
        bool again = !_tracedThisSession.Add(key);
        // En Android, una carpeta por juego (debug/s/trace_s.txt, debug/a2/trace_a2.txt…).
        string traceDir = AndroidDebugDir != null ? DebugDir + "/" + key : DebugDir;
        DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath(traceDir));
        _traceBase = traceDir + "/trace_" + key;
        if (!again || !_traceSegments.TryGetValue(key, out _traceSegment))
        {
            _traceSegment = 1;
            for (int n = 2; FileAccess.FileExists(TraceSegmentPath(n)); n++)
            {
                DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath(TraceSegmentPath(n)));
            }
        }

        _traceKey = key;
        string path = TraceSegmentPath(_traceSegment);
        again &= FileAccess.FileExists(path);
        _trace = again ? FileAccess.Open(path, FileAccess.ModeFlags.ReadWrite) : FileAccess.Open(path, FileAccess.ModeFlags.Write);
        _traceBytes = _trace != null && again ? (long)_trace.GetLength() : 0;
        _traceQuietBytes = 0;
        _traceMuted = false;
        if (_trace == null)
        {
            return;
        }

        if (again)
        {
            _trace.SeekEnd();
            _trace.StoreLine("");
            _trace.StoreLine("## ─────────── " + DateTime.Now.ToString("HH:mm:ss") + " ───────────");
        }

        foreach (string line in _pendingTrace)
        {
            _trace.StoreLine(line);
        }

        _pendingTrace.Clear();
        _trace.Flush();
    }

    private int _traceLines;

    // Fork: el trace se parte en archivos de hasta 400 MB (trace_a2.txt, trace_a2_2.txt…) para no llenar el
    // disco con un solo archivo enorme y que cada parte se pueda abrir y compartir. Si el juego escribe 50 MB
    // sin mostrar texto ni esperar al jugador (un bucle), el trace se calla hasta la siguiente línea o clic.
    private const long TraceSegmentBytes = 400L * 1024 * 1024;
    private const long TraceLoopBytes = 50L * 1024 * 1024;
    private readonly Dictionary<string, int> _traceSegments = new();
    private string _traceBase = "";
    private string _traceKey = "";
    private int _traceSegment = 1;
    private long _traceBytes;
    private long _traceQuietBytes;
    private bool _traceMuted;

    private string TraceSegmentPath(int segment) => _traceBase + (segment > 1 ? $"_{segment}" : "") + ".txt";

    // Hay avance: se mostró texto o el jugador hizo algo.
    private void TraceProgress()
    {
        _traceQuietBytes = 0;
        if (_traceMuted)
        {
            _traceMuted = false;
            Trace("## trace: se reanuda");
        }
    }

    private void Trace(string line)
    {
        if (_trace == null && _traceEnabled && _pendingTrace.Count < 2000)
        {
            _pendingTrace.Add(line);
            return;
        }

        if (_trace == null || _traceMuted)
        {
            return;
        }

        if (line.StartsWith("-- button", StringComparison.Ordinal))
        {
            _traceQuietBytes = 0;
        }

        long size = System.Text.Encoding.UTF8.GetByteCount(line) + 1;
        if (_traceQuietBytes + size > TraceLoopBytes)
        {
            _trace.StoreLine("## trace: 50 MB sin texto ni clics (¿bucle?); se pausa hasta la siguiente línea o clic");
            _trace.Flush();
            _traceMuted = true;
            return;
        }

        if (_traceBytes + size > TraceSegmentBytes)
        {
            _trace.StoreLine($"## trace: sigue en {TraceSegmentPath(_traceSegment + 1).GetFile()}");
            _trace.Close();
            _traceSegment++;
            _traceSegments[_traceKey] = _traceSegment;
            _trace = FileAccess.Open(TraceSegmentPath(_traceSegment), FileAccess.ModeFlags.Write);
            _traceBytes = 0;
            if (_trace == null)
            {
                return;
            }

            _trace.StoreLine($"## trace: parte {_traceSegment} ({DateTime.Now:HH:mm:ss})");
        }

        _traceBytes += size;
        _traceQuietBytes += size;
        _trace.StoreLine(line);
        if (++_traceLines % 50 == 0)
        {
            _trace.Flush();
        }
    }

    private void CaptureScreen()
    {
        if (_trace == null || !ShotsEnabled || _shots >= MaxShots || Input.IsKeyPressed(Key.Ctrl))
        {
            return;
        }

        Image? image = GetViewport().GetTexture().GetImage();
        if (image == null)
        {
            return;
        }

        string name = $"shot_{++_shots:000}.png";
        string path = ProjectSettings.GlobalizePath(DebugDir).PathJoin(name);
        Trace($"-- screenshot {name}");
        _trace?.Flush();
        System.Threading.Tasks.Task.Run(() => image.SavePng(path));
    }

    private void Log(string line)
    {
        GD.Print("[player] " + line);
        Trace("## " + line);
        _logLines.Add(line);
        if (_logLines.Count > 30)
        {
            _logLines.RemoveAt(0);
        }

        if (_log != null)
        {
            _log.Text = string.Join("\n", _logLines);
        }
    }
}
