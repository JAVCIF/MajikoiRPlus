using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Godot;
using MajiRemake.Game;
using Nexas.Formats;
using Nexas.Runtime;

namespace MajiRemake.Player;

/// <summary>
/// Runs a Majikoi S scene script and draws it with Godot: the original bytecode runs on
/// <see cref="NexasVm"/>, and each built-in it calls is handled here (see re/builtins.md).
///
/// Handled so far: picture layers (load, move, fade, scale, rotate), characters (show,
/// change, fade, move, hide), messages with name, face and voice, BGM, sound effects,
/// choices, script jumps and effect waits. Everything else is logged once per id and
/// otherwise ignored; press F1 for the log.
///
/// The script to run comes from user://maji_run.txt (written by the editor plugin's
/// "Run in player"), else <see cref="DefaultScript"/>. Click, Enter or Space advances;
/// hold Ctrl to skip.
/// </summary>
public partial class ScenePlayer : Control, INexasHost
{
    public const string RunFile = "user://maji_run.txt";
    public const string ResumeFile = "user://maji_resume.json";

    /// <summary>Set by the launcher (scenes/launcher): the folder of the game to start.</summary>
    public static string? LaunchDirectory { get; set; }

    /// <summary>Set by the launcher: the language to play in ("en" / "ja"), from its switch.</summary>
    public static string? LaunchLanguage { get; set; }

    public const string ScenePath = "res://scenes/player/ScenePlayer.tscn";

    /// <summary>
    /// True when the player runs in its own window opened by the launcher, rather than as the
    /// main scene (the editor's "Run in player").
    /// </summary>
    private bool InGameWindow => GetWindow() != GetTree().Root;

    /// <summary>
    /// Starts the player over (after a language change; ResumeFile carries the place). In the
    /// launcher's game window the player is replaced inside that window; as the main scene the
    /// scene reloads.
    /// </summary>
    private void RestartPlayer()
    {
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

    private GameData? _game;
    private NexasVm? _vm;

    private Control _stage = null!;
    private Node2D _layers = null!;
    private Sprite2D _window = null!;
    private ColorRect _fade = null!;
    private Label _messageText = null!;
    private Label _nameText = null!;
    private Sprite2D _clickIcon = null!;
    private SystemFont _font = null!;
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
        if (!InGameWindow)
        {
            // Run as the main scene (the editor's "Run in player"): the project's window is
            // the launcher's 1280 x 720; the games are drawn at 800 x 600, kept in shape.
            Window root = GetTree().Root;
            root.ContentScaleSize = new Vector2I(800, 600);
            root.ContentScaleAspect = Window.ContentScaleAspectEnum.Keep;
        }

        OpenDebugRun();
        BuildUi();
        // Three games: Majikoi S, the original Majikoi and Majikoi A-1. With more than one
        // installed, ask which. After a language change the scene restarts into the same game.
        string? sDirectory = GameData.FindSDirectory();
        string? originalDirectory = GameData.FindOriginalDirectory();
        string? a1Directory = GameData.FindA1Directory();
        string? a2Directory = GameData.FindA2Directory();
        string? a3Directory = GameData.FindA3Directory();
        string? a4Directory = GameData.FindA4Directory();
        string? a5Directory = GameData.FindA5Directory();
        string? plusDirectory = GameData.FindPlusDirectory();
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

        string? launch = LaunchDirectory;
        LaunchDirectory = null;
        string? last = FileAccess.FileExists(LastGameFile) ? FileAccess.GetFileAsString(LastGameFile).Trim() : null;
        if (launch != null && !FileAccess.FileExists(ResumeFile))
        {
            // Chosen in the launcher.
            BeginGame(launch);
        }
        else if (FileAccess.FileExists(ResumeFile) && last != null && games.Exists(game => game.Directory == last))
        {
            BeginGame(last);
        }
        else if (games.Count > 1 && !FileAccess.FileExists(RunFile) && !FileAccess.FileExists(ResumeFile))
        {
            ShowGamePicker(games);
        }
        else
        {
            BeginGame(sDirectory ?? originalDirectory ?? a1Directory ?? a2Directory ?? a3Directory ?? a4Directory ?? a5Directory ?? plusDirectory);
        }
    }

    /// <summary>The folder of the game last started, so a language change comes back to it.</summary>
    private const string LastGameFile = "user://maji_game.txt";

    private string? _gameDirectory;

    /// <summary>After the game is chosen: its own settings and saves, then (S only) the language.</summary>
    private void BeginGame(string? directory)
    {
        _gameDirectory = directory;
        _originalGame = directory != null && GameData.IsOriginalGame(directory);
        // A-2 is A-1's engine with its own numbering on top (see ScenePlayer.A1.cs): everything
        // A-1 does applies to it too.
        // A-4 is A-3's engine with four built-ins slotted in, and shares A-3's tables: what A-3
        // does applies to it too (_a3Game), with its own differences under _a4Game.
        // A-5 is likewise A-4's engine with two more built-ins: _a4Game covers it, _a5Game
        // its differences.
        // The Plus disc runs on A-5's engine (same built-ins and ops) with its own button table
        // (voice rows as A-4's) and saves: _a5Game covers it, _plusGame its differences.
        _plusGame = !_originalGame && directory != null && GameData.IsPlusGame(directory);
        _a5Game = !_originalGame && directory != null && (GameData.IsA5Game(directory) || _plusGame);
        _a4Game = !_originalGame && directory != null && (GameData.IsA4Game(directory) || _a5Game);
        _a3Game = !_originalGame && directory != null && (GameData.IsA3Game(directory) || _a4Game);
        _a2Game = !_originalGame && directory != null && GameData.IsA2Game(directory);
        _a1Game = !_originalGame && directory != null && (GameData.IsA1Game(directory) || _a2Game || _a3Game);
        if (directory != null)
        {
            using var file = FileAccess.Open(LastGameFile, FileAccess.ModeFlags.Write);
            file?.StoreString(directory);
        }

        LoadSystemData();
        string? launchLanguage = LaunchLanguage;
        LaunchLanguage = null;
        if (!_originalGame && launchLanguage != null && _system.Language != launchLanguage)
        {
            // The launcher's English / Japanese switch: no question at the start.
            _system.Language = launchLanguage;
            SaveSystemData();
        }

        if (_originalGame || _system.Language is LanguagePacks.English or LanguagePacks.Japanese)
        {
            StartGame();
        }
        else
        {
            // First launch: ask which language to play in, then start.
            ShowLanguagePicker();
        }
    }

    private void StartGame()
    {
        _game = GameData.Open(_system.Language, _gameDirectory);
        Trace("## mount: " + GameData.LastMount);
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
        }

        _vm = new NexasVm(this) { Log = Log, PopOnlyCallArgs = _a1Game, A4Ops = _a4Game };
        LoadSystemData();
        BuildBars();
        _bgm.Bus = "BGM";
        _voice.Bus = "Voice";
        ApplyConfig();
        ApplyTextSize();

        // After a language change the scene restarts and picks up where it was (ResumeFile).
        if (FileAccess.FileExists(ResumeFile))
        {
            string resume = FileAccess.GetFileAsString(ResumeFile);
            DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath(ResumeFile));
            SaveData? data = null;
            try
            {
                data = resume.Trim() == "title" ? null : System.Text.Json.JsonSerializer.Deserialize<SaveData>(resume);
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

        // A normal start boots like the game: System.bin from label 0 (logo, notice,
        // title). The editor's "Run in player" leaves a script name in RunFile, used once.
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
            // Debug: a list of the original's scripts instead of its title.
            ShowOriginalLauncher();
            return;
        }

        LoadScript(start, start.Equals(BootScript, StringComparison.OrdinalIgnoreCase) ? 0 : -1);
    }

    public override void _ExitTree()
    {
        StopMovie();
        if (_vm != null)
        {
            SaveSystemData();
        }

        _trace?.Close();
        _game?.Dispose();
    }

    // --- Running ---------------------------------------------------------------------------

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
        // The original Majikoi's script jumps and calls keep what is on screen (Majikoi.exe
        // sub_43C080 only loads the file); Majikoi S scripts start from a clean screen.
        if (!keepScreen && !script.Legacy)
        {
            ResetScreen();
        }

        _vm.Load(script, file, label);
    }

    public override void _Process(double delta)
    {
        if (_vm == null)
        {
            return;
        }

        UpdateSystemSave(delta);
        UpdateMovie();
        UpdateBars(delta);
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
        UpdateButtons();
        if (_waitingVoice && (!_voice.Playing || HoldSkip))
        {
            _waitingVoice = false;
            _vm.Resume(ScriptValue.Zero);
        }

        UpdateNmvLayers(delta);
        UpdateShakes(delta);
        bool skipping = HoldSkip || _skipMode || _skipToChoice;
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
        if (CaptureBinding(@event))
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

        // Menus and the bars are ordinary GUI; choices handle the mouse themselves too.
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

            if (_skipMode || _autoMode)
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
                FinishTyping();
                GetViewport().SetInputAsHandled();
                return;
            }
        }

        // Advance: left click, the wheel turned towards you, or the A button.
        bool advance = @event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } ||
                       (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelDown } && !_waitingButton) ||
                       IsButtonA(@event);
        if (advance && _waitingEffects)
        {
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
            // Right-click is "cancel": WaitButton returns -1, which the menus check for.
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

        CaptureScreen();
        if (_currentReadKey.Length > 0 && _system.Read.Add(_currentReadKey))
        {
            MarkSystemDirty();
        }

        FinishTyping();
        _waitingClick = false;
        _clickIcon.Visible = false;
        _vm.Resume(ScriptValue.Zero);
    }

    // --- Built-ins ---------------------------------------------------------------------------

    public BuiltinResult Call(NexasVm vm, int id, IReadOnlyList<ScriptValue> a)
    {
        // The original Majikoi's scripts number their built-ins differently: they are
        // translated to the Majikoi S ones in ScenePlayer.Original.cs.
        // Majikoi A-1's are shifted by the built-ins it added: see ScenePlayer.A1.cs.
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
                return BuiltinResult.Continue;
            case Builtins.ShowMessage:
                if (Str(a, 2).Length > 0)
                {
                    SetSpeakerName(Str(a, 2));
                }

                ShowMessage(Int(a, 1), Str(a, 3));
                _waitingClick = true;
                return BuiltinResult.Wait;
            case Builtins.CloseMessage:
                CloseMessageWindow();
                return BuiltinResult.Continue;

            case Builtins.LayerLoadImage:
                LayerLoadImage(Int(a, 0), Str(a, 1), Int(a, 2), Int(a, 3), Int(a, 4));
                return BuiltinResult.Continue;
            case Builtins.LayerMove:
                return LayerMove(Int(a, 0), Int(a, 1), Int(a, 2), Int(a, 3), Int(a, 5));
            case Builtins.LayerFade:
                return Animate(Layer(Int(a, 0)), "modulate:a", Int(a, 3) / 100f, Int(a, 1), Int(a, 5));
            case Builtins.LayerScale:
                return LayerScale(Int(a, 0), Int(a, 1), Int(a, 2), Int(a, 3), Int(a, 5));
            case Builtins.LayerRotate:
                return Animate(Layer(Int(a, 0)), "rotation_degrees", (float)Int(a, 2), Int(a, 1), Int(a, 4));
            case Builtins.LayerClear:
                ClearLayer(Int(a, 0));
                return BuiltinResult.Continue;

            case Builtins.StandShow:
                StandShow(Int(a, 0), Int(a, 1), Int(a, 3));
                return BuiltinResult.Continue;
            case Builtins.StandChange:
                StandShow(Int(a, 0), Int(a, 1), 0);
                return BuiltinResult.Continue;
            case Builtins.StandFade:
                return Animate(Stand(Int(a, 0)), "modulate:a", Int(a, 3) / 100f, Int(a, 1), Int(a, 5));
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
                FadeOut(_bgm, Int(a, 0));
                return BuiltinResult.Continue;
            case Builtins.SePlay:
                PlaySe(Int(a, 0), Str(a, 1), Int(a, 2) != 0);
                return BuiltinResult.Continue;
            case Builtins.SeStop:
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
                return ShowChoices();

            case Builtins.JumpScript:
            case Builtins.JumpScriptB:
            {
                // (file, label, ...): label is a label number, or a string ("" = the top).
                string file = Str(a, 0);
                int label = a.Count > 1 && !a[1].IsString ? a[1].Int : -1;
                if (!RedirectModeEnd(file))
                {
                    var arguments = new List<ScriptValue>(a);
                    Callable.From(() =>
                    {
                        LoadScript(file, label);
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
                if (!vm.ReturnFromLabel())
                {
                    Log($"ReturnLabel with no call pending in {vm.ScriptName}");
                }

                return BuiltinResult.Continue;
            case Builtins.StringLength:
                return BuiltinResult.Return(Nexas.Formats.ShiftJis.Instance.GetByteCount(Str(a, 0)));
            case Builtins.Random:
                return BuiltinResult.Return(Int(a, 0) > 0 ? (int)(GD.Randi() % (uint)Int(a, 0)) : 0);
            case Builtins.MakeButton:
                // (layer, sound, enabled, ?, ?): enabled 0 turns the button off again.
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
                _waitingButton = true;
                return BuiltinResult.Wait;
            case Builtins.TransitionB:
                return Transition(Int(a, 0), false);
            case Builtins.TransitionA:
                return Transition(Int(a, 0), Int(a, 2) == 0);
            case Builtins.BgmPlayB:
                PlayBgm(Int(a, 0));
                return BuiltinResult.Continue;
            case Builtins.SystemVoice:
                PlayVoice(Str(a, 0));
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
            case 393: // system sound effect (file, volume, ...)
                PlaySe(99, Str(a, 0), false);
                return BuiltinResult.Continue;
            // Three more persistent int arrays the game keeps in Save\Config.dat:
            // 78/79 CG seen (by visual.dat row), 80/81 replay scenes, 82/83 general.
            case 78:
            case 80:
            case 82: // (index, value, save)
                SetScriptArray(id, Int(a, 0), Int(a, 1));
                if (id == 78)
                {
                    MarkVisualSeen(Int(a, 0));
                }

                return BuiltinResult.Continue;
            case 79:
            case 81:
            case 83: // (index) -> value
                return BuiltinResult.Return(ScriptArray(id - 1, Int(a, 0)));

            // Screen transitions (time, ...) like 127: 125 cross-fade, 122 through black,
            // 126 through white, 136 (time, ?, x%, y%, cx, cy, ?) old picture zooms away.
            case 125:
                return Transition(Int(a, 0), false);
            case 122:
                return Transition(Int(a, 0), false, Colors.Black);
            case 126:
                return Transition(Int(a, 0), false, Colors.White);
            case 136:
                return Transition(Int(a, 0), false, null,
                    new Vector2(Int(a, 2), Int(a, 3)) / 100f, new Vector2(Int(a, 4), Int(a, 5)));

            case 293: // LayerLoadVisual (layer, visual.dat row, x, y, mode, ?, r, g, b)
                LayerLoadImage(Int(a, 0), VisualPrefix + Int(a, 1), Int(a, 2), Int(a, 3), Int(a, 4));
                MarkVisualSeen(Int(a, 1));
                return BuiltinResult.Continue;
            case 361: // LayerExists (layer) -> 1 / 0
                return BuiltinResult.Return(_layerSprites.ContainsKey(Int(a, 0)) ? 1 : 0);
            case Builtins.BgmVolume: // (volume %, time)
                SetBgmVolume(Int(a, 0), Int(a, 1));
                return BuiltinResult.Continue;
            case 109: // ScreenColor (visual.dat row, ...)
                ScreenColor(Int(a, 0));
                return BuiltinResult.Continue;
            case 179:
            case 180: // flash (time, r, g, b, on)
                return Flash(Int(a, 0), Int(a, 1), Int(a, 2), Int(a, 3), Int(a, 4) != 0);
            case 181: // screen shake (time, ?, power, ?, wait)
                return StartShake(_shaker, Int(a, 0) & 0xFFFF, Int(a, 2) / 5f + 2, Int(a, 4) != 0);
            case 243: // character shake (slot, time, ?, power, ?, ?, wait)
                return StartShake(Stand(Int(a, 0)), Int(a, 1) & 0xFFFF, Int(a, 3) / 2f + 1, Int(a, 6) != 0);
            case 309: // layer shake (layer, time, ?, power, ?, ?, wait)
                return StartShake(Layer(Int(a, 0)), Int(a, 1) & 0xFFFF, Int(a, 3) / 2f + 1, Int(a, 6) != 0);
            case 306: // layer 3-D turn (layer, time, x°, y°, ?, wait)
                return LayerFlip(Int(a, 0), Int(a, 1), Int(a, 2), Int(a, 3), Int(a, 5));
            case 178: // screen flash (time, white %, wait)
                return ScreenFadeMode(2, Int(a, 0), Int(a, 1), Int(a, 2));
            case 0: case 1: case 9: case 13: case 14: case 15: case 17: case 25: case 31: case 53:
            case 55: case 56: case 74: case 75: case 84: case 85: case 104: case 105: case 106:
            case 110: case 121: case 159: case 160: case 175: case 254: case 353: case 354:
            case 359: case 360: case 365: case 391: case 400: case 407:
                // bookkeeping the original needs (config loads, flags for its own menus,
                // layer resets right after loads, freeze / unfreeze); nothing to draw here.
                return BuiltinResult.Continue;
            case Builtins.LayersClear:
                ClearLayer(Int(a, 0));
                return BuiltinResult.Continue;
            case Builtins.StandsClear:
                StandHide(Int(a, 0), 0);
                return BuiltinResult.Continue;
            case Builtins.Wait:
                return WaitTime(Int(a, 0));
            case Builtins.ScreenFade: // (time, brightness %, wait)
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
            case 19: // open the load menu (title "Load")
                OpenSaveLoad(false, () => _vm?.Resume(ScriptValue.Zero));
                return BuiltinResult.Wait;
            case 20: // open the config menu
                OpenConfig(() => _vm?.Resume(ScriptValue.Zero));
                return BuiltinResult.Wait;
            case 21: // extra modes: 1 CG, 2 music, 4 replay, 8 event
                OpenExtraMode(Int(a, 0), () => _vm?.Resume(ScriptValue.Zero));
                return BuiltinResult.Wait;
            case 2: // fn 2 (1) quits the game
                if (Int(a, 0) == 1)
                {
                    QuitGame();
                    return BuiltinResult.Wait;
                }

                return BuiltinResult.Continue;
            case 34: // open a web page
                OS.ShellOpen(Str(a, 0));
                return BuiltinResult.Continue;
            case 62: // EventMode.bin: start event.dat row n
                StartEvent(Int(a, 0));
                return BuiltinResult.Wait;
            case 76: // system flag (index, value, ?)
                SetSystemFlag(Int(a, 0), Int(a, 1));
                return BuiltinResult.Continue;
            case 77: // read a system flag
                return BuiltinResult.Return(SystemFlag(Int(a, 0)));
        }

        if (_unhandled.Add(id))
        {
            Log($"unhandled {Builtins.NameOf(id)}({string.Join(", ", a)})");
        }

        return BuiltinResult.Continue;
    }

    private static string Str(IReadOnlyList<ScriptValue> a, int i) =>
        i < a.Count ? (a[i].IsString ? a[i].Text : a[i].Int.ToString()) : "";

    private static int Int(IReadOnlyList<ScriptValue> a, int i) => i < a.Count && !a[i].IsString ? a[i].Int : 0;

    /// <summary>The value after a tag: TagValue("@vS212_A1_0001「…」", "@v") is "S212_A1_0001".</summary>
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

    // --- Effects ---------------------------------------------------------------------------------

    /// <summary>Tweens a property over time (1/100 s); wait != 0 pauses the script until it ends.</summary>
    private BuiltinResult Animate(CanvasItem? node, string property, Variant target, int time, int wait)
    {
        if (node == null)
        {
            return BuiltinResult.Continue;
        }

        Tween? tween = EffectTween(node, property, time);
        if (tween == null)
        {
            // SetIndexed, not Set: Set ignores sub-property paths such as "modulate:a", so
            // an instant fade (time 0) did nothing and pictures meant to start hidden stayed
            // visible (A-1's route select loads all three girls at alpha 0 this way).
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

    private bool Skipping => HoldSkip || _skipMode || _skipToChoice;

    /// <summary>
    /// A new tween for one property of one node, stopping any earlier tween on the same
    /// property first (otherwise a slow fade started earlier keeps running and overwrites a
    /// later instant change: the black screens while skipping). Null when the change should
    /// just happen at once: no time given, or skipping.
    /// </summary>
    private int _fadeMode;

    /// <summary>
    /// fn 177 / fn 178 share one screen effect whose mode is whichever ran last
    /// (dword_8295C4 in MajikoiS.exe): 177 is brightness, starting from full when it takes
    /// over (100 = normal, 0 = black); 178 is a white flash, starting from none (0 = none).
    /// Every scene starts with 177 (0, 0) then 178 (0, 0): black, then straight back to
    /// normal; a scene change fades with 177 (25, 0) and back with 177 (25, 100).
    /// </summary>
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

    private Tween? EffectTween(Node node, string property, int time)
    {
        var key = (node.GetInstanceId(), property);
        if (_effectTweens.Remove(key, out Tween? previous) && previous.IsValid())
        {
            previous.Kill();
        }

        if ((time & 0xFFFF) <= 0 || Skipping)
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

    /// <summary>Wait(time): pauses the script for time/100 s (a click or Ctrl ends it early).</summary>
    private BuiltinResult WaitTime(int time)
    {
        if (time <= 0)
        {
            return BuiltinResult.Continue;
        }

        Tween tween = CreateTween();
        tween.TweenInterval(time / 100.0);
        _waitTweens.Add(tween);
        _waitingEffects = true;
        return BuiltinResult.Wait;
    }

    /// <summary>
    /// fn 191 (time, x%, y%, cx, cy, wait): zooms the whole picture by x%, y% keeping the
    /// point (cx, cy) in place. (0, 100, 100, 400, 300, 0) is the normal view.
    /// </summary>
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

    // --- Buttons (title menu and other System.bin screens) ---------------------------------------
    //
    // MakeButton (fn 326) marks a picture layer as clickable; WaitButton (fn 88) pauses the
    // script until one is clicked and returns that layer's number, which the script
    // branches on. The original's hover look is not mapped yet: hovered buttons are
    // drawn brighter.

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

    private void UpdateButtons()
    {
        SetHover(_waitingButton ? ButtonAt() : -1);
    }

    private void SetHover(int id)
    {
        if (id == _hoverButton)
        {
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

    // --- Screen transitions --------------------------------------------------------------------
    //
    // TransitionA / TransitionB (fn 165 / fn 127, time first): the picture changes by
    // cross-fading from what was on screen. The engine waits on fn 165 unless its third
    // argument is set; fn 127 does not wait (System.bin waits itself).

    /// <summary>
    /// A transition from the last shown frame to what the script has drawn since: the old frame
    /// fades out over the new one; with a colour it first fades to that colour, then the colour
    /// fades away (half the time each); with a zoom it also grows to that scale about center.
    /// </summary>
    private BuiltinResult Transition(int time, bool wait, Color? through = null, Vector2? zoom = null, Vector2? center = null)
    {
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

            tween.TweenProperty(cover, "modulate:a", 0f, seconds);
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

    /// <summary>Clears everything a script left on screen before another script starts.</summary>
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
        _layers.Scale = Vector2.One;
        _layers.Position = Vector2.Zero;
        _layers.Modulate = Colors.White;
        _flash.Color = new Color(1, 1, 1, 0);
        foreach (var shake in _shakes)
        {
            ApplyShake(shake, Vector2.Zero);
        }

        _shakes.Clear();
    }

    // --- Animated layers (.nmv) ---------------------------------------------------------------
    //
    // LayerLoadNmv(layer, file, x, y, flags). The low byte of flags is a layer mode (see
    // LayerZ). Not yet confirmed from the exe: 0x10000 is taken as additive blending (it is
    // set on the sunlight overlays) and 0x4000 as play-once (set on the date title).

    private sealed class NmvLayer
    {
        public NmvFile File = null!;
        public Sprite2D Sprite = null!;
        public readonly Dictionary<int, ImageTexture> Frames = new();
        public double Time;
        public bool Loop;
        public int Shown = -1;
    }

    private readonly Dictionary<int, NmvLayer> _nmvLayers = new();

    private void LayerLoadNmv(int id, string file, int x, int y, int flags)
    {
        byte[]? bytes = _game?.Read(file);
        var nmv = new NmvFile();
        if (bytes == null || !nmv.Parse(bytes) || nmv.Frames.Count == 0)
        {
            Log($"missing animation {file}");
            return;
        }

        ClearLayer(id);
        var sprite = new Sprite2D { ZIndex = LayerZ(id, flags & 0xFF) };
        // Animations on black are drawn added onto the picture: Majikoi S marks them with
        // 0x10000; A-3 also with 0x2000000 / 0x4000000 (its muzzle flashes, speed lines and
        // dust, "..._AH.nmv" / "..._H.nmv" with 0x2000001 / 0x2000005, dust with 0x4000401).
        if ((flags & 0x10000) != 0 || (flags & 0x6000000) != 0)
        {
            sprite.Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add };
        }

        _layers.AddChild(sprite);
        _layerSprites[id] = sprite;
        _layerFiles[id] = (file, true, flags);
        var layer = new NmvLayer { File = nmv, Sprite = sprite, Loop = (flags & 0x4000) == 0 };
        _nmvLayers[id] = layer;
        ShowNmvFrame(layer, 0);
        sprite.Position = LayerPoint(sprite, x, y);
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

            texture = ImageTexture.CreateFromImage(color);
            layer.Frames[index] = texture;
        }

        layer.Sprite.Texture = texture;
        layer.Shown = index;
    }

    // --- Picture layers -----------------------------------------------------------------------
    //
    // A layer's x, y is where the picture's top-left goes (BG at 0,0 fills the screen; the
    // _Z close-ups use negative offsets). Sprites are centred so scale and rotation turn
    // around the middle, so positions are stored as top-left + half size.
    //
    // Draw order follows the engine's priorities (sub_4F06A0): a layer sits at 2 + its
    // number, unless its mode has flag 1 (110002+), 0x40 (120002+), 2 (130016+, above the
    // message window at 130008) or 0x80 (140016+). Characters are between plain layers and
    // flag-1 layers.

    private static int LayerZ(int layer, int mode)
    {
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

    /// <summary>Layer positions name the picture's top-left corner (at its current scale).</summary>
    private Vector2 LayerPoint(Sprite2D sprite, int x, int y) =>
        // A-1: (x, y) is the picture's unscaled top-left and scaling turns about its centre
        // (the engine's default scale centre is width / 2, height / 2: majikoiA1.exe
        // sub_419F90 / sub_419FB0), so the centre sits at (x, y) + size / 2 at any scale.
        _a1Game
            ? new Vector2(x, y) + (sprite.Texture?.GetSize() ?? Vector2.Zero) / 2
            : new Vector2(x, y) + (sprite.Texture?.GetSize() ?? Vector2.Zero) * sprite.Scale / 2;

    /// <summary>
    /// fn 301 (layer, time, x%, y%, ?, wait): scales a picture about its top-left corner, as the
    /// game does (a 1333x1000 "_Z" background at 60% fills the 800x600 screen exactly).
    /// </summary>
    private BuiltinResult LayerScale(int id, int time, int sx, int sy, int wait)
    {
        Sprite2D? sprite = Layer(id);
        if (sprite == null)
        {
            return BuiltinResult.Continue;
        }

        Vector2 size = sprite.Texture?.GetSize() ?? Vector2.Zero;
        Vector2 corner = sprite.Position - size * sprite.Scale / 2;
        var scale = new Vector2(sx, sy) / 100f;
        // A-1 scales about the picture's centre (see LayerPoint): the centre stays put.
        Vector2 position = _a1Game ? sprite.Position : corner + size * scale / 2;
        Tween? tween = EffectTween(sprite, "scale", time);
        if (tween == null)
        {
            sprite.Scale = scale;
            sprite.Position = position;
            return BuiltinResult.Continue;
        }

        tween.SetParallel();
        tween.TweenProperty(sprite, "scale", scale, (time & 0xFFFF) / 100.0);
        tween.TweenProperty(sprite, "position", position, (time & 0xFFFF) / 100.0);
        if (wait != 0)
        {
            _waitTweens.Add(tween);
            _waitingEffects = true;
            return BuiltinResult.Wait;
        }

        return BuiltinResult.Continue;
    }

    private BuiltinResult LayerMove(int id, int time, int x, int y, int wait)
    {
        Sprite2D? sprite = Layer(id);
        return sprite == null ? BuiltinResult.Continue : Animate(sprite, "position", LayerPoint(sprite, x, y), time, wait);
    }

    private const string VisualPrefix = "visual:";
    private const string SpmPrefix = "spm:";

    private (Image Image, Vector2I Origin)? SpmFrame(string key)
    {
        string[] parts = key.Split(':');
        return parts.Length == 3 && int.TryParse(parts[2], out int animation) ? _game?.RenderSpm(parts[1], animation) : null;
    }

    /// <summary>A visual.dat picture: base image with its difference image at its offset.</summary>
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

    private readonly Dictionary<string, Image> _keyedOverlays = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// A visual.dat difference picture. Majikoi S ships them as PNGs with transparency; the
    /// original as 24-bit BMPs where pure black marks the unchanged pixels, so black is made
    /// transparent before it goes over the base picture.
    /// </summary>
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
            // "spm:file:animation" (original Majikoi spm layers): x, y name the anchor point.
            image = frame.Image;
            x += frame.Origin.X;
            y += frame.Origin.Y;
        }
        else
        {
            image = _game?.LoadImage(file);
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
        sprite.Texture = ImageTexture.CreateFromImage(image);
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
            return;
        }

        _nmvLayers.Remove(id);
        _buttons.Remove(id);
        _layerImages.Remove(id);
        _layerFiles.Remove(id);
        if (_layerSprites.Remove(id, out Sprite2D? one))
        {
            one.QueueFree();
        }
    }

    // --- Characters ---------------------------------------------------------------------------
    //
    // A slot is a row of standpos.dat: the point the character's picture is anchored on
    // (its feet, y = 600). Slots 0-16, 17-33 and 34-50 repeat the same 17 spots.

    private Sprite2D? Stand(int slot) => _stands.GetValueOrDefault(slot);

    private Vector2 StandHome(int slot) => _game?.StandPosition(slot) ?? new Vector2(400, 600);

    // A character can stand in one slot only: showing them in another slot removes the
    // old one. A different character shown in an occupied slot cross-fades; the same
    // character (a new pose or expression) swaps at once.

    private sealed class StandInfo
    {
        public int Character = -1;
        public readonly Queue<(Vector2 Target, double Seconds, int Mode)> Motions = new();
        public Tween? Motion;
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
            Modulate = new Color(1, 1, 1, time > 0 ? 0 : 1),
        };
        _layers.AddChild(sprite);
        _stands[slot] = sprite;
        Info(sprite).Character = character;
        if (time > 0)
        {
            sprite.CreateTween().TweenProperty(sprite, "modulate:a", 1.0f, time / 100.0);
        }
    }

    /// <summary>
    /// StandMotion(slot, mode << 16 | time, dx, dy, ?, wait): moves the character to its
    /// slot's spot + (dx, dy). Motions given back to back play one after another (a dip
    /// then a return). The mode picks the easing; 1 = ease out, 2 = ease in and
    /// 3 = both are a reading of how the scripts use them, not yet checked in the exe.
    /// </summary>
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

    /// <summary>StandSwap(from, to, mode << 16 | time, ?): moves a character to another slot.</summary>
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

        // The original's standpos.dat marks its off-screen exit spots (column 2 = 1, e.g.
        // 29 / 30 at x -400 / 1200): a character walked there has left and is taken off, so
        // a later move into that spot does not swap them back in.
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

    /// <summary>Characters fading out after StandHide: no longer in a slot, still on screen.</summary>
    private readonly HashSet<Sprite2D> _leavingStands = new();

    private void StandHide(int slot, int time)
    {
        // The time can carry a curve in its high 16 bits ((1 << 16) | 25 in A-1's scripts):
        // only the low 16 are hundredths of a second. Unmasked, that was a 655-second fade,
        // and the character stayed on screen through the next scenes.
        time &= 0xFFFF;
        if (slot < 0)
        {
            // Clearing every slot also ends any character still fading out.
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

    // --- Message window ---------------------------------------------------------------------
    //
    // Layout from System.dat as MajikoiS.exe uses it:
    //   window: Interface.spm animation 0 at (0, 425)               F281, F286, F287 (sub_53F400)
    //   text:   window + (170, 40), 600 wide                        F288, F289, F290 (sub_559060)
    //   name:   centred on window + (108, 24); 22 px, 30 high       F318, F320, F321, F670, F671
    //   font:   MS Gothic, default size step 2 = 22 px on 30 px lines  F199, F200, F650/F651
    //   click icon: animation 10 (11 once read) at window + (760, 140)  F292-F296 (sub_586960)
    // f91 closes the window and clears it (sub_57C910); f93 opens it again.

    private static readonly Vector2 WindowAnchor = new(0, 425);

    private void ShowMessage(int faceStand, string raw)
    {
        Match voice = VoiceTag.Match(raw);
        _lastVoice = voice.Success ? voice.Groups[1].Value : "";
        if (voice.Success)
        {
            PlayVoice(_lastVoice);
        }

        string text = NexasScript.CleanText(raw);
        _messageText.Text = text;
        _shownText = text;
        _shownName = _speaker;
        _shownNameKey = _speakerKey;
        _currentReadKey = _vm != null ? $"{_vm.ScriptName}:{_vm.InstructionPointer}" : "";
        RecordMessage(_speaker, text, _lastVoice);
        _windowHidden = false;
        StartTyping();
        _nameText.Text = _speaker;
        _nameText.Visible = _speaker.Length > 0;
        Color? color = _originalGame ? OriginalSpeakerColor(_speakerKey) : SpeakerTextColor(_speakerKey);
        _nameText.AddThemeColorOverride("font_color", color ?? Colors.White);
        if (_originalGame)
        {
            StyleOriginalMessage(color);
        }

        SetWindowVisible(true);
        _clickIcon.Visible = true;
        _clickFrame = 0;
        _clickTime = 0;
        _speaker = "";
        _speakerKey = "";
        SaveData? previousPoint = _lastMessagePoint;
        RememberMessagePoint();
        if (!_restoring && !ReferenceEquals(previousPoint, _lastMessagePoint))
        {
            MarkBacklogPoint(_lastMessagePoint);
        }
    }

    private void CloseMessageWindow()
    {
        SetWindowVisible(false);
        _messageText.Text = "";
        _nameText.Text = "";
    }

    private void SetWindowVisible(bool visible)
    {
        _window.Visible = visible;
        _messageText.Visible = visible;
        _nameText.Visible = visible && _nameText.Text.Length > 0;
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

    /// <summary>A 560-wide plate from three SelectMenu pieces (left cap, stretched middle, right cap).</summary>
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

    private BuiltinResult ShowChoices()
    {
        RememberChoicePoint();
        SetSkipMode(false);
        SetAutoMode(false);
        foreach (Node child in _choiceBox.GetChildren())
        {
            child.QueueFree();
        }

        // SelectMenu.png pieces from Interface.spm: 96 / 97 / 98 = left, middle, right of a
        // choice, 99 / 100 / 101 = the same for the highlighted choice.
        // The original (CSelectMenuManager): as wide as the longest choice + 20, at least 300,
        // centred; one every 50 px, the column centred on y 180 (260 with no message window).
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

            float centre = _window.Visible ? 180 : 260;
            _choiceBox.AddThemeConstantOverride("separation", 3);
            _choiceBox.Position = new Vector2((800 - width) / 2, centre - 47 / 2f - (count - 1) * 50 / 2f);
        }

        for (int i = 0; i < _choices.Count; i++)
        {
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
            }
            else
            {
                StyleText(label);
            }
            choice.AddChild(label);
            choice.MouseEntered += () => lit.Visible = true;
            choice.MouseExited += () => lit.Visible = false;
            choice.GuiInput += @event =>
            {
                if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
                {
                    choice.AcceptEvent();
                    _choiceBox.Visible = false;
                    _vm?.Resume(ScriptValue.Of(picked));
                }
            };
            _choiceBox.AddChild(choice);
        }

        _choiceBox.Visible = true;
        return BuiltinResult.Wait;
    }

    // --- Sound -----------------------------------------------------------------------------------

    private void PlayVoice(string id)
    {
        if (!VoiceAllowed(id))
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
            return;
        }

        stream.Loop = true;
        _bgm.Stream = stream;
        EffectTween(_bgm, "volume_db", 0);
        _bgm.VolumeDb = 0;
        _bgm.Play();
        Log($"♪ {name}");
    }

    /// <summary>
    /// fn 384 BgmVolume (volume %, time): the script's own music level, e.g. 0 before the
    /// opening movie on the title screen and back up afterwards. Config volume is the bus.
    /// </summary>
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
        // Shares the volume tween slot with PlayBgm / BgmVolume, so music started right after a
        // fade-out is not cut off when the old fade finishes.
        Tween? tween = EffectTween(player, "volume_db", time);
        if (tween == null)
        {
            player.Stop();
            return;
        }

        tween.TweenProperty(player, "volume_db", -60.0f, time / 100.0);
        tween.TweenCallback(Callable.From(player.Stop));
    }

    // --- Screen ----------------------------------------------------------------------------------

    private void BuildUi()
    {
        SetAnchorsPreset(LayoutPreset.FullRect);
        // Lowest draw order: pictures and characters use negative z (see LayerZ).
        var background = new ColorRect { Color = Colors.Black, ZIndex = (int)RenderingServer.CanvasItemZMin, MouseFilter = MouseFilterEnum.Ignore };
        background.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(background);

        _stage = new Control { Size = Screen, ClipContents = true, MouseFilter = MouseFilterEnum.Ignore };
        AddChild(_stage);
        _layers = new Node2D();
        _stage.AddChild(_layers);
        BuildEffects();

        _font = new SystemFont { FontNames = new[] { "MS Gothic", "ＭＳ ゴシック", "MS UI Gothic", "Osaka-Mono", "monospace" } };

        // ScreenFade (fn 177) shows and hides the whole picture between shots; it covers
        // layers and characters but not the message window.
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

    /// <summary>Loads the window and icon pictures from Interface.spm once the game is mounted.</summary>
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
            _clickTextures.Add(ImageTexture.CreateFromImage(pattern.Value.Image));
        }
    }

    private void StyleText(Label label)
    {
        label.AddThemeFontOverride("font", _font);
        label.AddThemeFontSizeOverride("font_size", (int)Math.Round(22 * TextScale));
        label.AddThemeConstantOverride("line_spacing", Math.Max(0, (int)Math.Round(30 * TextScale) - (int)_font.GetHeight((int)Math.Round(22 * TextScale))));
        label.AddThemeColorOverride("font_color", Colors.White);
        label.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, 0.8f));
        label.AddThemeConstantOverride("shadow_offset_x", 1);
        label.AddThemeConstantOverride("shadow_offset_y", 1);
    }

    /// <summary>Scales the 800x600 screen to fit the window, keeping its shape.</summary>
    private void FitStage()
    {
        Vector2 size = GetViewportRect().Size;
        float scale = Math.Min(size.X / Screen.X, size.Y / Screen.Y);
        _stage.Scale = new Vector2(scale, scale);
        _stage.Position = (size - Screen * scale) / 2;
    }

    // --- Debug capture ------------------------------------------------------------------------
    //
    // Each run writes res://debug_run/: trace.txt (every built-in call with its arguments)
    // and shot_NNN.png (the screen at each of the first 80 messages), so a run can be
    // compared with the original game without anyone describing it.

    private const string DebugDir = "res://debug_run";
    private const int MaxShots = 80;
    private FileAccess? _trace;
    private int _shots;

    private void OpenDebugRun()
    {
        if (!OS.HasFeature("editor"))
        {
            return; // only runs from the editor record themselves
        }

        string dir = ProjectSettings.GlobalizePath(DebugDir);
        if (DirAccess.DirExistsAbsolute(dir))
        {
            foreach (string file in DirAccess.GetFilesAt(dir))
            {
                DirAccess.RemoveAbsolute(dir.PathJoin(file));
            }
        }
        else
        {
            DirAccess.MakeDirRecursiveAbsolute(dir);
        }

        using (var ignore = FileAccess.Open(DebugDir + "/.gdignore", FileAccess.ModeFlags.Write))
        {
        }

        _trace = FileAccess.Open(DebugDir + "/trace.txt", FileAccess.ModeFlags.Write);
    }

    private int _traceLines;

    private void Trace(string line)
    {
        _trace?.StoreLine(line);
        // Flushed every 50 lines so the file can be read while the game is still running.
        if (_trace != null && ++_traceLines % 50 == 0)
        {
            _trace.Flush();
        }
    }

    /// <summary>
    /// Saves what is on screen while a message waits for its click (called just before the
    /// click advances), so the picture is the settled one the player saw. The PNG is
    /// written on a worker thread so the game does not stall.
    /// </summary>
    private void CaptureScreen()
    {
        if (_shots >= MaxShots || Input.IsKeyPressed(Key.Ctrl))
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
