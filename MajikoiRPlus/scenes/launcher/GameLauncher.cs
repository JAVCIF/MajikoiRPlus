using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using MajikoiRPlus.Game;
using MajikoiRPlus.CardBattle;
using MajikoiRPlus.Mahjong;
using MajikoiRPlus.Player;
using MajikoiRPlus.Ryouken;
using Nexas.Formats;
using Nexas.Pac;

namespace MajikoiRPlus.Launch;

public partial class GameLauncher : Control
{
    private const string LastGameFile = "user://maji_game.txt";

    private static readonly Vector2 Design = new(1280, 720);
    private static readonly Vector2I GameSize = new(800, 600);
    private static readonly Vector2I ExtraSize = new(1280, 720);

    private static readonly Vector2 PortraitDesign = new(720, 1280);

    private bool _portrait;
    private Vector2 DesignNow => _portrait ? PortraitDesign : Design;
    private float BandLeft => _portrait ? 40 : 48;
    private float BandWidth => _portrait ? 640 : 1184;
    private float BandTop => _portrait ? 176 : 132;
    private float BandHeight => _portrait ? 1064 : 508;
    private float TitleY => _portrait ? 40 : 0;
    private float BarTop => _portrait ? 24 : 44;
    private const float Gap = 12;
    private const float OpenWidth = 380;
    private const float OpenHeight = 560;

    private sealed class Entry
    {
        public required string Title { get; init; }
        public required string Subtitle { get; init; }
        public required string Mark { get; init; }
        public required Color Deep { get; init; }
        public required Color Light { get; init; }
        public string? Directory { get; set; }
        public string Missing { get; init; } = "Not installed";

        public required string TitleJa { get; init; }
        public string MissingJa { get; init; } = "未インストール";

        public GameId Game { get; init; } = GameId.Unknown;

        public bool Playable { get; init; } = true;

        public bool CanStart => Directory != null && Playable;
        public Func<string?>? Find { get; init; }

        public string? ArtArchive { get; init; }
        public string? ArtFile { get; init; }
        public int? FaceX { get; init; }
        public Rect2I? ArtRegion { get; init; }
        public string? Scene { get; init; }
        public Texture2D? Art { get; set; }
        public float ArtFocus { get; set; } = 0.5f;
        public float ArtFade { get; set; }

        public bool PlayHover { get; set; }
        public float PlayHoverEase { get; set; }
        public double PressedAt { get; set; } = -10;
        public Control Panel { get; set; } = null!;
        public float Open { get; set; }
    }

    private List<Entry> _entries = new();
    private List<Entry> _games = null!;
    private readonly List<Entry> _cds = new();
    private readonly List<Entry> _extras = new();
    private List<Entry> _previous = null!;
    private double _flipStart = -10;
    private Button? _gamesTab;
    private Button? _cdsTab;
    private Button? _extrasTab;
    private const float FlipStagger = 0.09f;
    private const float FlipLength = 0.6f;
    private Control _stage = null!;
    private int _selected;
    private SystemFont _latin = null!;
    private SystemFont _latinLight = null!;
    private SystemFont _japaneseFont = null!;
    private double _time;
    private Window? _gameWindow;
    private int _soundedSelection = -1;
    private AudioStreamPlayer _hoverSound = null!;
    private AudioStreamPlayer _startSound = null!;
    private AudioStreamPlayer _denySound = null!;
    private OptionButton _language = null!;
    private static readonly (string Code, string Name)[] LauncherLanguages =
    {
        (LanguagePacks.English, "English"), (LanguagePacks.Japanese, "日本語"), (LanguagePacks.Spanish, "Español"),
    };
    private Control? _settings;
    private Button _cog = null!;
    private Button _credits = null!;
    private bool _creditsOpen;

    private bool _jp;

    private bool _soundEffects = true;

    private string T(string english, string japanese) => _jp ? japanese : english;

    private IEnumerable<Entry> AllEntries => _games.Concat(_cds).Concat(_extras);

    private CancellationTokenSource? _folderScan;
    private string? _lastBrowseFolder;
    private Label? _settingsMessage;
    private readonly Dictionary<Entry, (Label Path, Label Status)> _settingsRows = new();

    public override void _Ready()
    {
        InstallLinuxDesktopEntry();
        TouchSparkles.Attach(this);
        FontFallback.Cjk(ThemeDB.FallbackFont);
        Window root = GetTree().Root;
        root.GuiEmbedSubwindows = OS.HasFeature("mobile");
        root.ContentScaleMode = Window.ContentScaleModeEnum.CanvasItems;
        root.ContentScaleSize = new Vector2I((int)Design.X, (int)Design.Y);
        root.ContentScaleAspect = Window.ContentScaleAspectEnum.Expand;
        if (!Engine.IsEmbeddedInEditor() && root.Mode == Window.ModeEnum.Windowed)
        {
            Rect2I usable = DisplayServer.ScreenGetUsableRect(root.CurrentScreen);
            float fit = Mathf.Min(1f, Mathf.Min(usable.Size.X * 0.9f / Design.X, usable.Size.Y * 0.9f / Design.Y));
            root.Size = new Vector2I((int)(Design.X * fit), (int)(Design.Y * fit));
            root.MoveToCenter();
        }

        SetAnchorsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        _latin = new SystemFont
        {
            FontNames = new[] { "Segoe UI", "Helvetica Neue", "Arial", "Noto Sans", "DejaVu Sans" },
            FontWeight = 700,
        };
        _latinLight = new SystemFont
        {
            FontNames = new[] { "Segoe UI", "Helvetica Neue", "Arial", "Noto Sans", "DejaVu Sans" },
            FontWeight = 400,
        };
        _japaneseFont = new SystemFont
        {
            FontNames = new[] { "Yu Gothic UI", "Yu Gothic", "Meiryo", "MS Gothic", "Hiragino Sans", "Noto Sans CJK JP", "Noto Sans JP" },
            FontWeight = 700,
        };

        FontFallback.Cjk(_latin);
        FontFallback.Cjk(_latinLight);
        FontFallback.Cjk(_japaneseFont);
        Theme = new Theme { DefaultFont = _latinLight, DefaultFontSize = 16 };
        AddEntries();
        _games = _entries;
        AddCdEntries();
        AddExtraEntries();
        _previous = _cds;
        _stage = new Control { Size = Design, MouseFilter = MouseFilterEnum.Ignore };
        _stage.Draw += DrawStage;
        AddChild(_stage);
        for (int i = 0; i < _games.Count; i++)
        {
            CreatePanel(_games, i);
        }

        for (int i = 0; i < _cds.Count; i++)
        {
            CreatePanel(_cds, i);
            _cds[i].Panel.Visible = false;
        }

        for (int i = 0; i < _extras.Count; i++)
        {
            CreatePanel(_extras, i);
            _extras[i].Open = 1;
            _extras[i].Panel.Visible = false;
        }

        string[] lastLines = FileAccess.FileExists(LastGameFile) ? FileAccess.GetFileAsString(LastGameFile).Trim().Split('\n') : new[] { "" };
        string last = lastLines[0].Trim();
        int lastSe = lastLines.Length > 1 && int.TryParse(lastLines[1].Trim(), out int se) ? se : 0;
        int lastIndex = _entries.FindIndex(e => e.Directory != null && e.Directory == last &&
            (lastSe == 0 || e.Game == GameId.A1 + lastSe - 1));
        int firstInstalled = _entries.FindIndex(e => e.Directory != null);
        _selected = lastIndex >= 0 ? lastIndex : Math.Max(0, firstInstalled);
        _entries[_selected].Open = 1;
        Layout();

        LoadArtInBackground(AllEntries);
        AddSounds();
        AddTopBar();
        AddTabs();
        AddAchievementsButton();
        AttachController();
        _soundedSelection = _selected;

        if (FileAccess.FileExists(ScenePlayer.RunFile) || FileAccess.FileExists(ScenePlayer.ResumeFile))
        {
            Callable.From(() => OpenGameWindow(null, "Majikoi!")).CallDeferred();
        }
    }

    private void CreatePanel(List<Entry> list, int index)
    {
        Entry entry = list[index];
        var panel = new Control
        {
            ClipContents = true,
            TextureFilter = TextureFilterEnum.LinearWithMipmaps,
            MouseFilter = MouseFilterEnum.Stop,
            MouseDefaultCursorShape = entry.CanStart ? CursorShape.PointingHand : CursorShape.Arrow,
        };
        panel.Draw += () => DrawPanel(entry);
        panel.MouseEntered += () =>
        {
            if (list == _entries && list != _extras)
            {
                _selected = index;
            }
        };
        panel.GuiInput += input =>
        {
            if (list != _entries)
            {
                return;
            }

            if (input is InputEventMouseMotion motion)
            {
                entry.PlayHover = list != _extras && entry.Open > 0.5f && PlayRect(panel.Size).HasPoint(motion.Position);
            }
            else if (input is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true })
            {
                if (list != _extras)
                {
                    _selected = index;
                }

                Start(entry);
            }
        };
        panel.MouseExited += () => entry.PlayHover = false;
        entry.Panel = panel;
        _stage.AddChild(panel);
    }

    private void AddCdEntries()
    {
        var colours = new[]
        {
            (new Color("#3a1030"), new Color("#c2457f")),
            (new Color("#102a3a"), new Color("#3f8fc2")),
            (new Color("#2a3a10"), new Color("#86b33a")),
            (new Color("#3a2a10"), new Color("#c28d3f")),
            (new Color("#24103a"), new Color("#8a55c9")),
        };
        for (int n = 1; n <= 5; n++)
        {
            int number = n;
            GameId game = GameId.DramaCd1 + n - 1;
            bool ready = n <= 5;
            _cds.Add(new Entry
            {
                Title = $"Drama CD Vol.{n}", TitleJa = $"ドラマCD Vol.{n}",
                Subtitle = $"真剣で私に恋しなさい！ドラマＣＤ Vol.{n}", Mark = $"CD{n}",
                Deep = colours[n - 1].Item1, Light = colours[n - 1].Item2,
                ArtArchive = n <= 5 ? "Stand" : null,
                ArtFile = n switch { 1 => "S01_MOMO_0_05A_00_00_N.png", 2 => "S02_KAZU_0_05A_00_00_N.png", 3 => "S03_MIYA_0_05A_00_00_N.png", 4 => "S05_CHRI_0_05A_00_00_N.png", 5 => "S04_YUKI_0_00A_00_00_N.png", _ => null },
                Game = ready ? game : GameId.Unknown,
                Find = ready ? () => GameData.FindDramaCdDirectory(number) : null,
                Directory = ready ? Verified(game, GameData.FindDramaCdDirectory(number)) : null,
                Playable = ready,
                Missing = ready ? "Not installed" : "Coming soon",
                MissingJa = ready ? "未インストール" : "準備中",
            });
        }
    }

    private readonly Entry _ps3 = new()
    {
        Title = "Majikoi! R (PS3)", TitleJa = "まじこい！Ｒ (PS3)", Subtitle = "", Mark = "R",
        Deep = Colors.Black, Light = Colors.White, Game = GameId.MajikoiR
    };

    private IEnumerable<Entry> GameSources => _games.Concat(_cds).Concat(_extras.Where(e => e.Game != GameId.Unknown)).Append(_ps3);

    private void AddExtraEntries()
    {
        var path = GameIdentity.ChosenDirectory(GameId.MajikoiR);
        if (MajikoiR.Open(path) != null) _ps3.Directory = path;
        _extras.Add(new Entry
        {
            Title = "Mahjong", TitleJa = "麻雀", Subtitle = "まじこい麻雀", Mark = "麻",
            Scene = MahjongGame.ScenePath, Directory = MahjongPack.Exists ? _ps3.Directory : null,
            Missing = "Requires Majikoi! R", MissingJa = "まじこい！Ｒが必要です",
            ArtArchive = "Mahjong", ArtFile = "MahjongGACK1.gtf", ArtRegion = new Rect2I(578, 8, 290, 444),
            Deep = new Color("#0c3a22"), Light = new Color("#2f9a5c"),
        });
        _extras.Add(new Entry
        {
            Title = "Kawakami Taisen", TitleJa = "川神大戦", Subtitle = "川神大戦", Mark = "戦",
            Scene = CardBattleGame.ScenePath, Directory = CardBattlePack.Exists ? _ps3.Directory : null,
            Missing = "Requires Majikoi! R", MissingJa = "まじこい！Ｒが必要です",
            ArtArchive = "CardBattle", ArtFile = "S23_KOYU_0_00A_03_00_L.png", ArtRegion = new Rect2I(308, 0, 372, 560),
            Deep = new Color("#4a0d12"), Light = new Color("#d9652b"),
        });
        _extras.Add(new Entry
        {
            Title = "Majikoi! Spark", TitleJa = "まじこい！ＳＰＡＲＫ！", Subtitle = "真剣で私に恋しなさい！番外編 ―ＳＰＡＲＫ！―", Mark = "火",
            Game = GameId.Spark, Find = GameData.FindSparkDirectory,
            ArtArchive = "Stand", ArtFile = "s151_1aa1aa_000_z.png", FaceX = 220,
            Deep = new Color("#3d2a05"), Light = new Color("#e0a020"),
            Directory = Verified(GameId.Spark, GameData.FindSparkDirectory()),
        });
        _extras.Add(new Entry
        {
            Title = GameIdentity.Name(GameId.Shakadou), TitleJa = "釈迦堂さんの純愛ロード", Subtitle = RyoukenData.ShakadouTitle, Mark = "釈",
            Game = GameId.Shakadou, Find = GameData.FindShakadouDirectory, Scene = RyoukenPlayer.ScenePath,
            ArtArchive = "arc0", ArtFile = RyoukenPlayer.ShakadouPortrait, FaceX = 211,
            Deep = new Color("#2b2f33"), Light = new Color("#d95fa0"),
            Directory = Verified(GameId.Shakadou, GameData.FindShakadouDirectory()),
        });
    }

    private void AddTabs()
    {
        _gamesTab = MakeButton(T("Games", "ゲーム"), new Vector2(120, 36), true);
        _cdsTab = MakeButton(T("Drama CDs", "ドラマCD"), new Vector2(140, 36), true);
        _extrasTab = MakeButton(T("Extras", "エクストラ"), new Vector2(120, 36), true);
        _gamesTab.Pressed += () => SwitchTab(_games);
        _cdsTab.Pressed += () => SwitchTab(_cds);
        _extrasTab.Pressed += () => SwitchTab(_extras);
        _stage.AddChild(_gamesTab);
        _stage.AddChild(_cdsTab);
        _stage.AddChild(_extrasTab);
        MarkTabs();
        PlaceTabs();
    }

    private void PlaceTabs()
    {
        if (_gamesTab == null || _cdsTab == null || _extrasTab == null)
        {
            return;
        }

        float y = BandTop + BandHeight + (_portrait ? 2 : 22);
        _gamesTab.Position = new Vector2(BandLeft, y);
        _cdsTab.Position = new Vector2(_gamesTab.Position.X + _gamesTab.Size.X + 10, y);
        _extrasTab.Position = new Vector2(_cdsTab.Position.X + _cdsTab.Size.X + 10, y);
        _gamesTab.Text = T("Games", "ゲーム");
        _cdsTab.Text = T("Drama CDs", "ドラマCD");
        _extrasTab.Text = T("Extras", "エクストラ");
        PlaceAchievementsButton();
    }

    private void MarkTabs()
    {
        _gamesTab?.SetPressedNoSignal(_entries == _games);
        _cdsTab?.SetPressedNoSignal(_entries == _cds);
        _extrasTab?.SetPressedNoSignal(_entries == _extras);
    }

    private void SwitchTab(List<Entry> list)
    {
        if (list == _entries || _time - _flipStart < FlipStagger * Math.Max(_previous.Count, _entries.Count) + FlipLength)
        {
            MarkTabs();
            return;
        }

        _previous = _entries;
        _entries = list;
        _selected = 0;
        foreach (Entry entry in _entries)
        {
            entry.PlayHover = false;
        }

        MarkTabs();
        _flipStart = _time;
        PlaySound(_hoverSound);
    }

    private void ApplyFlip()
    {
        List<Entry> previous = _previous;
        float elapsed = (float)(_time - _flipStart);
        int count = Math.Max(_entries.Count, previous.Count);
        for (int i = 0; i < count; i++)
        {
            float progress = Mathf.Clamp((elapsed - FlipStagger * i) / FlipLength, 0f, 1f);
            float grow = 1f + 0.15f * Mathf.Sin(progress * Mathf.Pi);
            float turn = Mathf.Abs(Mathf.Cos(progress * Mathf.Pi));
            if (i < previous.Count)
            {
                Control panel = previous[i].Panel;
                panel.Visible = progress < 0.5f;
                panel.PivotOffset = panel.Size / 2;
                panel.Scale = new Vector2(grow * turn, grow);
                panel.ZIndex = progress > 0f && progress < 1f ? 1 : 0;
            }

            if (i < _entries.Count)
            {
                Control panel = _entries[i].Panel;
                panel.Visible = progress >= 0.5f;
                panel.PivotOffset = panel.Size / 2;
                panel.Scale = progress >= 1f ? Vector2.One : new Vector2(grow * Math.Max(turn, 0.001f), grow);
                panel.ZIndex = progress > 0f && progress < 1f ? 1 : 0;
            }
        }
    }

    private static string? Verified(GameId game, string? directory)
    {
        if (directory == null)
        {
            return null;
        }

        GameIdentity.Result found = GameIdentity.Identify(directory, game);
        return found.Game == game && found.Problem == null ? found.Directory : null;
    }

    private void AddEntries()
    {
        _entries.Add(new Entry
        {
            Title = "Majikoi!", TitleJa = "まじこい！", Game = GameId.Original, Find = GameData.FindOriginalDirectory, ArtArchive = "Stand", ArtFile = "S01_MOMO_0_00A_00_00_N.png", Subtitle = "真剣で私に恋しなさい！", Mark = "真",
            Deep = new Color("#4a0c18"), Light = new Color("#b5283b"),
            Directory = Verified(GameId.Original, GameData.FindOriginalDirectory()),
        });
        _entries.Add(new Entry
        {
            Title = "Majikoi! S", TitleJa = "まじこい！Ｓ", Game = GameId.S, Find = GameData.FindSDirectory, ArtArchive = "Visual", ArtFile = "ev_023_02_00.png", FaceX = 366, Subtitle = "真剣で私に恋しなさい！S", Mark = "S",
            Deep = new Color("#0c1a40"), Light = new Color("#3563c4"),
            Directory = Verified(GameId.S, GameData.FindSDirectory()),
        });
        _entries.Add(new Entry
        {
            Title = "Majikoi! A-1", TitleJa = "まじこい！Ａ－１", Game = GameId.A1, Find = GameData.FindA1Directory, ArtArchive = "System", ArtFile = "chara11.png", Subtitle = "真剣で私に恋しなさい！A-1", Mark = "A1",
            Deep = new Color("#47102e"), Light = new Color("#c4487c"),
            Directory = Verified(GameId.A1, GameData.FindA1Directory()),
        });
        _entries.Add(new Entry
        {
            Title = "Majikoi! A-2", TitleJa = "まじこい！Ａ－２", Game = GameId.A2, Find = GameData.FindA2Directory, ArtArchive = "System2", ArtFile = "chara21.png", FaceX = 510, Subtitle = "真剣で私に恋しなさい！A-2", Mark = "A2",
            Deep = new Color("#0f3a27"), Light = new Color("#2f9b64"),
            Directory = Verified(GameId.A2, GameData.FindA2Directory()),
        });
        _entries.Add(new Entry
        {
            Title = "Majikoi! A-3", TitleJa = "まじこい！Ａ－３", Game = GameId.A3, Find = GameData.FindA3Directory, ArtArchive = "System3", ArtFile = "chara31.png", Subtitle = "真剣で私に恋しなさい！A-3", Mark = "A3",
            Deep = new Color("#29134d"), Light = new Color("#7c52c6"),
            Directory = Verified(GameId.A3, GameData.FindA3Directory()),
        });
        _entries.Add(new Entry
        {
            Title = "Majikoi! A-4", TitleJa = "まじこい！Ａ－４", Game = GameId.A4, Find = GameData.FindA4Directory, ArtArchive = "System4", ArtFile = "chara41.png", Subtitle = "真剣で私に恋しなさい！A-4", Mark = "A4",
            Deep = new Color("#0d3942"), Light = new Color("#2895a8"),
            Directory = Verified(GameId.A4, GameData.FindA4Directory()),
        });
        _entries.Add(new Entry
        {
            Title = "Majikoi! A-5", TitleJa = "まじこい！Ａ－５", Game = GameId.A5, Find = GameData.FindA5Directory, ArtArchive = "System5", ArtFile = "chara52.png", FaceX = 720, Subtitle = "真剣で私に恋しなさい！A-5", Mark = "A5",
            Deep = new Color("#4a2707"), Light = new Color("#d27b1c"),
            Directory = Verified(GameId.A5, GameData.FindA5Directory()),
        });
        _entries.Add(new Entry
        {
            Title = "Majikoi! Plus", TitleJa = "まじこい！Plus", Subtitle = "真剣で私に恋しなさい！Ａ プラスディスク", Mark = "+",
            Game = GameId.Plus, Find = GameData.FindPlusDirectory,
            ArtArchive = "System", ArtFile = "chara61.png", FaceX = 690,
            Deep = new Color("#33333f"), Light = new Color("#8b8ba3"),
            Directory = Verified(GameId.Plus, GameData.FindPlusDirectory()),
        });
        string? after = GameIdentity.ChosenDirectory(GameId.Ryouken);
        if (after == null)
        {
            foreach (var root in _entries.Select(e => e.Directory?.GetBaseDir()).OfType<string>().Distinct())
            {
                string candidate = System.IO.Path.Combine(root, "Maji de Watashi ni Koishinasai! A-Ryouken Route After", RyoukenData.Title);
                if (Verified(GameId.Ryouken, candidate) is string found)
                {
                    after = found;
                    break;
                }
            }
        }
        _entries.Add(new Entry
        {
            Title = GameIdentity.Name(GameId.Ryouken), TitleJa = "猟犬ルートアフター", Subtitle = RyoukenData.Title, Mark = "猟",
            Game = GameId.Ryouken, Directory = Verified(GameId.Ryouken, after), Scene = RyoukenPlayer.ScenePath,
            ArtArchive = "arc0", ArtFile = RyoukenData.Portrait, FaceX = 327,
            Deep = new Color("#421128"), Light = new Color("#bf354b"),
        });
    }

    public override void _Process(double delta)
    {
        if (_stage == null)
        {
            return;
        }

        _time += delta;
        if (_selected != _soundedSelection)
        {
            _soundedSelection = _selected;
            PlaySound(_hoverSound);
        }

        float step = Mathf.Min(1f, (float)delta * 12f);
        foreach (Entry entry in AllEntries.Except(_entries).Except(_extras))
        {
            entry.Open += (0f - entry.Open) * step;
        }

        for (int i = 0; i < _entries.Count; i++)
        {
            Entry entry = _entries[i];
            float target = _entries == _extras || i == _selected ? 1f : 0f;
            entry.Open += (target - entry.Open) * step;
            if (Mathf.Abs(target - entry.Open) < 0.001f)
            {
                entry.Open = target;
            }

            if (entry.Art != null)
            {
                entry.ArtFade = Mathf.MoveToward(entry.ArtFade, 1f, (float)delta * 2.5f);
            }

            bool hover = entry.PlayHover && i == _selected && entry.CanStart;
            entry.PlayHoverEase = Mathf.MoveToward(entry.PlayHoverEase, hover ? 1f : 0f, (float)delta * 8f);
        }

        Layout();
        QueueRedraw();
        _stage.QueueRedraw();
        foreach (Entry entry in AllEntries)
        {
            entry.Panel.QueueRedraw();
        }
    }

    private void Layout()
    {
        Vector2 window = Size;
        bool portrait = window.Y > window.X;
        if (portrait != _portrait)
        {
            _portrait = portrait;
            PlaceTopBar();
        }

        Vector2 design = DesignNow;
        float scale = Mathf.Min(window.X / design.X, window.Y / design.Y);
        _stage.Size = design;
        _stage.Scale = new Vector2(scale, scale);
        _stage.Position = ((window - design * scale) / 2).Floor();
        FitOverlay();

        if (portrait != _lastTabsPortrait)
        {
            _lastTabsPortrait = portrait;
            PlaceTabs();
        }

        LayoutList(_games);
        LayoutList(_cds);
        LayoutList(_extras);
        SlideIn();
        ApplyFlip();
    }

    private bool _lastTabsPortrait;

    private void LayoutList(List<Entry> list)
    {
        if (list == _extras)
        {
            LayoutEqual(list);
            return;
        }

        float open = 0;
        foreach (Entry entry in list)
        {
            open += entry.Open;
        }

        int count = list.Count;
        if (count == 1)
        {
            list[0].Panel.Position = new Vector2(BandLeft, BandTop);
            list[0].Panel.Size = _portrait ? new Vector2(BandWidth, OpenHeight) : new Vector2(OpenWidth, BandHeight);
            return;
        }

        if (_portrait)
        {
            float tall = BandHeight - Gap * (count - 1);
            float shut = (tall - OpenHeight * open) / (count - open);
            float y = BandTop;
            foreach (Entry entry in list)
            {
                float height = shut + (OpenHeight - shut) * entry.Open;
                entry.Panel.Position = new Vector2(BandLeft, y);
                entry.Panel.Size = new Vector2(BandWidth, height);
                y += height + Gap;
            }

            return;
        }

        float room = BandWidth - Gap * (count - 1);
        float closed = (room - OpenWidth * open) / (count - open);
        float x = BandLeft;
        foreach (Entry entry in list)
        {
            float width = closed + (OpenWidth - closed) * entry.Open;
            entry.Panel.Position = new Vector2(x, BandTop);
            entry.Panel.Size = new Vector2(width, BandHeight);
            x += width + Gap;
        }
    }

    private void LayoutEqual(List<Entry> list)
    {
        int count = Math.Max(1, list.Count);
        Vector2 size = _portrait
            ? new Vector2(BandWidth, Math.Min(OpenHeight, (BandHeight - Gap * (count - 1)) / count))
            : new Vector2(Math.Min(OpenWidth, (BandWidth - Gap * (count - 1)) / count), BandHeight);
        for (int i = 0; i < list.Count; i++)
        {
            list[i].Panel.Position = new Vector2(BandLeft, BandTop) + (_portrait ? new Vector2(0, (size.Y + Gap) * i) : new Vector2((size.X + Gap) * i, 0));
            list[i].Panel.Size = size;
        }
    }

    private void SlideIn()
    {
        const float delay = 0.15f, stagger = 0.07f, length = 0.55f;
        for (int i = 0; i < _entries.Count; i++)
        {
            Control panel = _entries[i].Panel;
            float progress = Mathf.Clamp(((float)_time - delay - stagger * i) / length, 0f, 1f);
            float eased = 1f - Mathf.Pow(1f - progress, 3f);
            panel.Position -= new Vector2((1f - eased) * (panel.Position.X + panel.Size.X + 40), 0);
            panel.Modulate = new Color(1, 1, 1, eased);
        }
    }

    private void FitOverlay()
    {
        if (_settings == null || !IsInstanceValid(_settings))
        {
            return;
        }

        float fit = _portrait ? PortraitDesign.X / Design.X : 1f;
        _settings.Scale = new Vector2(fit, fit);
        _settings.Position = _portrait ? new Vector2(0, (PortraitDesign.Y - Design.Y * fit) / 2) : Vector2.Zero;
        if (_settings.GetChildCount() > 0 && _settings.GetChild(0) is ColorRect dim)
        {
            dim.Position = new Vector2(0, -_settings.Position.Y / fit);
            dim.Size = new Vector2(Design.X, (_portrait ? PortraitDesign.Y : Design.Y) / fit);
        }
    }

    public override void _Draw()
    {
        Vector2 size = Size;
        DrawPolygon(
            new[] { Vector2.Zero, new Vector2(size.X, 0), size, new Vector2(0, size.Y) },
            new[] { new Color("#0a1f4a"), new Color("#0d2a5e"), new Color("#1c4f98"), new Color("#174386") });
        var line = new Color(0, 0, 0, 0.07f);
        for (float y = 0; y < size.Y; y += 3)
        {
            DrawLine(new Vector2(0, y), new Vector2(size.X, y), line, 1);
        }
    }

    private void DrawStage()
    {
        DrawFlower(_stage, new Vector2(1100, 640), 96, 0.2f);
        DrawFlower(_stage, new Vector2(1240, 510), 62, 1.1f);
        DrawFlower(_stage, new Vector2(950, 715), 70, 0.7f);
        DrawFlower(_stage, new Vector2(110, 680), 76, 0.4f);
        DrawFlower(_stage, new Vector2(250, 730), 52, 1.4f);
        DrawFlower(_stage, new Vector2(1210, 90), 58, 0.9f);

        if (_jp)
        {
            _stage.DrawString(_japaneseFont, new Vector2(BandLeft, 80 + TitleY), "まじこい！", HorizontalAlignment.Left, -1, 48, Colors.White);
            _stage.DrawString(_latinLight, new Vector2(BandLeft + 3, 108 + TitleY), "Majikoi! Love Me Seriously!!", HorizontalAlignment.Left, -1, 16, new Color(1, 1, 1, 0.6f));
        }
        else
        {
            _stage.DrawString(_latin, new Vector2(BandLeft, 80 + TitleY), "MAJIKOI!", HorizontalAlignment.Left, -1, 50, Colors.White);
            float titleWidth = _latin.GetStringSize("MAJIKOI!", HorizontalAlignment.Left, -1, 50).X;
            _stage.DrawString(_latinLight, new Vector2(BandLeft + titleWidth + 16, 80 + TitleY), "Love Me Seriously!!", HorizontalAlignment.Left, -1, 22, new Color(1, 1, 1, 0.75f));
            _stage.DrawString(_japaneseFont, new Vector2(BandLeft + 3, 108 + TitleY), "真剣で私に恋しなさい！", HorizontalAlignment.Left, -1, 17, new Color(1, 1, 1, 0.6f));
        }
        _stage.DrawLine(new Vector2(BandLeft, 118 + TitleY), new Vector2(BandLeft + BandWidth, 118 + TitleY), new Color(1, 1, 1, 0.18f), 1);

        for (int i = 0; i < _entries.Count; i++)
        {
            Entry entry = _entries[i];
            if (!entry.Panel.Visible || entry.Panel.Scale != Vector2.One)
            {
                continue;
            }

            var rect = new Rect2(entry.Panel.Position, entry.Panel.Size);
            _stage.DrawRect(new Rect2(rect.Position + new Vector2(7, 8), rect.Size), new Color(0, 0, 0, 0.45f));
            if (entry.Open > 0.01f && _entries != _extras)
            {
                float pulse = 0.55f + 0.25f * Mathf.Sin((float)_time * 3f);
                Color glow = entry.Light.Lightened(0.4f);
                glow.A = 0.5f * entry.Open * pulse;
                _stage.DrawRect(rect.Grow(4), glow, false, 4);
            }
        }
    }

    private static void DrawFlower(CanvasItem canvas, Vector2 centre, float radius, float turn)
    {
        var petal = new Color(1, 1, 1, 0.07f);
        for (int k = 0; k < 6; k++)
        {
            float angle = turn + k * Mathf.Tau / 6;
            canvas.DrawCircle(centre + Vector2.FromAngle(angle) * radius * 0.55f, radius * 0.5f, petal);
        }

        canvas.DrawCircle(centre, radius * 0.3f, new Color(1, 1, 1, 0.09f));
    }

    private void DrawPanel(Entry entry)
    {
        Control panel = entry.Panel;
        Vector2 size = panel.Size;
        bool installed = entry.Directory != null;
        Color deep = installed ? entry.Deep : entry.Deep.Darkened(0.25f);
        Color light = installed ? entry.Light : Grey(entry.Light).Darkened(0.2f);

        panel.DrawRect(new Rect2(Vector2.Zero, size), new Color(0.96f, 0.96f, 0.98f));
        var inner = new Rect2(new Vector2(3, 3), size - new Vector2(6, 6));
        panel.DrawPolygon(
            new[] { inner.Position, new Vector2(inner.End.X, inner.Position.Y), inner.End, new Vector2(inner.Position.X, inner.End.Y) },
            new[] { light, light.Darkened(0.15f), deep, deep });

        var scan = new Color(0, 0, 0, 0.12f);
        for (float y = inner.Position.Y; y < inner.End.Y; y += 3)
        {
            panel.DrawLine(new Vector2(inner.Position.X, y), new Vector2(inner.End.X, y), scan, 1);
        }

        panel.DrawColoredPolygon(
            new[] { inner.Position, new Vector2(inner.Position.X + 220, inner.Position.Y), new Vector2(inner.Position.X, inner.Position.Y + 380) },
            new Color(1, 1, 1, 0.08f));

        float markSize = entry.Mark.Length > 1 ? 230 : 320;
        Font markFont = entry.Mark is "真" or "麻" or "戦" ? _japaneseFont : _latin;
        panel.DrawString(markFont, new Vector2(inner.Position.X - 10, inner.End.Y - 20), entry.Mark, HorizontalAlignment.Left, -1, (int)markSize, new Color(1, 1, 1, 0.12f));

        float open = entry.Open;

        if (entry.Art != null && entry.ArtFade > 0)
        {
            float scale = _portrait
                ? Mathf.Max(inner.Size.Y / entry.Art.GetHeight(), inner.Size.X / entry.Art.GetWidth())
                : inner.Size.Y / entry.Art.GetHeight();
            Vector2 drawn = entry.Art.GetSize() * scale;
            float x = size.X / 2 - drawn.X * entry.ArtFocus;
            if (drawn.X >= inner.Size.X)
            {
                x = Mathf.Clamp(x, inner.End.X - drawn.X, inner.Position.X);
            }

            float top = inner.Position.Y;
            if (_portrait && drawn.Y > inner.Size.Y)
            {
                top = Mathf.Clamp(size.Y / 2 - drawn.Y * 0.16f, inner.End.Y - drawn.Y, inner.Position.Y);
            }

            panel.DrawTextureRect(entry.Art, new Rect2(new Vector2(x, top), drawn), false, new Color(1, 1, 1, entry.ArtFade));
            Shade(panel, inner.End.Y - 260, inner.End.Y, 0f, 0.75f * entry.ArtFade, inner);
            Shade(panel, inner.Position.Y, inner.Position.Y + 170, 0.6f * entry.ArtFade * open, 0f, inner);
        }

        if (open < 0.99f)
        {
            var color = new Color(1, 1, 1, (installed ? 0.95f : 0.55f) * (1 - open));
            const int fontSize = 28;
            if (_portrait)
            {
                panel.DrawSetTransform(new Vector2(24, size.Y / 2 + fontSize * 0.36f));
            }
            else
            {
                panel.DrawSetTransform(new Vector2(size.X / 2 + fontSize * 0.36f, size.Y - 30), -Mathf.Pi / 2);
            }

            if (_jp)
            {
                Shadowed(panel, _japaneseFont, Vector2.Zero, entry.TitleJa, HorizontalAlignment.Left, -1, fontSize - 2, color);
            }
            else
            {
                Shadowed(panel, _latin, Vector2.Zero, entry.Title.ToUpperInvariant(), HorizontalAlignment.Left, -1, entry.Game == GameId.Ryouken ? 21 : fontSize, color);
            }
            panel.DrawSetTransform(Vector2.Zero);
        }

        if (open > 0.01f)
        {
            float alpha = Mathf.Clamp((open - 0.35f) / 0.65f, 0, 1);
            var white = new Color(1, 1, 1, alpha);
            float left = 28;
            float width = (_portrait || _entries == _extras ? size.X : OpenWidth) - 56;
            if (_jp)
            {
                string main = entry.Subtitle.Length > 0 ? entry.Subtitle : entry.TitleJa;
                Shadowed(panel, _japaneseFont, new Vector2(left, 72), main, HorizontalAlignment.Left, width, FitSize(_japaneseFont, main, width, entry.Subtitle.Length > 0 ? 23 : 34), white);
                Shadowed(panel, _latin, new Vector2(left, 104), entry.Title, HorizontalAlignment.Left, width, FitSize(_latin, entry.Title, width, 18), new Color(1, 1, 1, 0.85f * alpha));
            }
            else
            {
                Shadowed(panel, _latin, new Vector2(left, 72), entry.Title, HorizontalAlignment.Left, width, FitSize(_latin, entry.Title, width, 38), white);
                if (entry.Subtitle.Length > 0)
                {
                    Shadowed(panel, _japaneseFont, new Vector2(left, 104), entry.Subtitle, HorizontalAlignment.Left, width, FitSize(_japaneseFont, entry.Subtitle, width, 18), new Color(1, 1, 1, 0.85f * alpha));
                }
            }

            panel.DrawLine(new Vector2(left, 122), new Vector2(left + 90, 122), new Color(1, 1, 1, 0.6f * alpha), 3);

            var button = PlayRect(size);
            bool running = _gameWindow != null && _gameWindow.Title == entry.Title;
            if (entry.CanStart)
            {
                float hover = entry.PlayHoverEase;
                float since = (float)(_time - entry.PressedAt);
                float press = since >= 0 && since < 0.25f ? 1f - since / 0.25f : 0f;
                Rect2 shape = button.Grow(3 * hover - 4 * press);
                Color face = new Color(1, 1, 1, (0.92f + 0.08f * hover) * alpha).Lerp(new Color(light, alpha), press * 0.85f);
                panel.DrawRect(new Rect2(shape.Position + new Vector2(0, 4 * (1 - press)), shape.Size), new Color(0, 0, 0, 0.3f * alpha * (0.4f + hover)));
                panel.DrawRect(shape, face);
                if (hover > 0.01f)
                {
                    panel.DrawRect(shape.Grow(3), new Color(light.Lightened(0.35f), hover * alpha), false, 3);
                }

                Color text = new Color(deep, alpha).Lerp(new Color(1, 1, 1, alpha), press);
                int textSize = 25 + (int)Mathf.Round(hover * 1.5f);
                string label = running ? T("RUNNING", "起動中") : T("▶  PLAY", "▶  プレイ");
                panel.DrawString(_jp ? _japaneseFont : _latin, new Vector2(shape.Position.X, shape.Position.Y + shape.Size.Y / 2 + 9), label, HorizontalAlignment.Center, shape.Size.X, textSize, text);
            }
            else
            {
                panel.DrawRect(button, new Color(1, 1, 1, 0.5f * alpha), false, 2);
                panel.DrawString(_jp ? _japaneseFont : _latin, new Vector2(button.Position.X, button.Position.Y + 40), _jp ? entry.MissingJa : entry.Missing.ToUpperInvariant(), HorizontalAlignment.Center, button.Size.X, 20, new Color(1, 1, 1, 0.7f * alpha));
            }
        }

        if (!installed)
        {
            panel.DrawRect(new Rect2(Vector2.Zero, size), new Color(0, 0, 0, 0.25f));
        }
    }

    private static int FitSize(Font font, string text, float width, int max)
    {
        int size = max;
        while (size > 10 && font.GetStringSize(text, HorizontalAlignment.Left, -1, size).X > width)
        {
            size--;
        }

        return size;
    }

    private Rect2 PlayRect(Vector2 panelSize) => new(28, panelSize.Y - 100, (_portrait || _entries == _extras ? panelSize.X : OpenWidth) - 56, 64);

    private static void Shadowed(CanvasItem canvas, Font font, Vector2 position, string text, HorizontalAlignment alignment, float width, int fontSize, Color color)
    {
        canvas.DrawString(font, position + new Vector2(2, 2), text, alignment, width, fontSize, new Color(0, 0, 0, 0.6f * color.A));
        canvas.DrawString(font, position, text, alignment, width, fontSize, color);
    }

    private static void Shade(CanvasItem canvas, float top, float bottom, float topAlpha, float bottomAlpha, Rect2 inner)
    {
        if (topAlpha <= 0 && bottomAlpha <= 0)
        {
            return;
        }

        var a = new Color(0, 0, 0, topAlpha);
        var b = new Color(0, 0, 0, bottomAlpha);
        canvas.DrawPolygon(
            new[] { new Vector2(inner.Position.X, top), new Vector2(inner.End.X, top), new Vector2(inner.End.X, bottom), new Vector2(inner.Position.X, bottom) },
            new[] { a, a, b, b });
    }

    private static Color Grey(Color color)
    {
        float v = color.R * 0.3f + color.G * 0.59f + color.B * 0.11f;
        return new Color(v, v, v, color.A);
    }

    private void LoadArtInBackground(IEnumerable<Entry> entries)
    {
        var jobs = new List<(Entry Entry, string Directory, string Archive, string File, int? FaceX, Rect2I? Region)>();
        foreach (Entry entry in entries)
        {
            if (entry.Directory != null && entry.ArtArchive != null && entry.ArtFile != null)
            {
                jobs.Add((entry, entry.Directory, entry.ArtArchive, entry.ArtFile, entry.FaceX, entry.ArtRegion));
            }
        }

        Task.Run(() =>
        {
            foreach (var job in jobs)
            {
                Image? image = null;
                try
                {
                    image = LoadArt(job.Directory, job.Archive, job.File);
                    if (job.Entry.Game == GameId.S && image != null) MaskKoyuki(image);
                }
                catch (Exception exception)
                {
                    GD.PushWarning($"[launcher] no art for {job.Entry.Title}: {exception.Message}");
                }

                if (image == null || image.IsEmpty())
                {
                    continue;
                }

                if (job.Region is Rect2I region)
                {
                    image = image.GetRegion(region);
                }

                float focus = job.FaceX is int faceX ? Mathf.Clamp(faceX / (float)image.GetWidth(), 0f, 1f) : FaceFocus(image);

                const int MaxHeight = 1016;
                if (image.GetHeight() > MaxHeight)
                {
                    image.Resize(Math.Max(1, image.GetWidth() * MaxHeight / image.GetHeight()), MaxHeight, Image.Interpolation.Lanczos);
                }

                image.GenerateMipmaps();
                Entry entry = job.Entry;
                Image ready = image;
                Callable.From(() =>
                {
                    if (!IsInstanceValid(this))
                    {
                        return;
                    }

                    if (entry.Directory != job.Directory)
                    {
                        return;
                    }

                    entry.ArtFocus = focus;
                    entry.Art = ImageTexture.CreateFromImage(ready);
                }).CallDeferred();
            }
        });
    }

    private static Image? LoadArt(string directory, string archiveName, string file)
    {
        if (archiveName == "arc0") return RyoukenPlayer.Picture(new RyoukenData(directory, true), file);
        if (archiveName is "Mahjong" or "CardBattle") return MajikoiR.Open(directory)?.Picture(file);
        string path = System.IO.Path.Combine(directory, archiveName + ".pac");
        if (!System.IO.File.Exists(path))
        {
            // Fork: en la Special Edition no hay System4.pac etc.; se busca en los .pac de la carpeta.
            if (!GameData.IsSpecialEdition(directory))
            {
                return null;
            }

            string? found = null;
            foreach (string candidate in System.IO.Directory.GetFiles(directory, "*.pac"))
            {
                try
                {
                    using PacArchive probe = PacArchive.Open(candidate);
                    if (probe.TryGetEntry(file, out _))
                    {
                        found = candidate;
                        break;
                    }
                }
                catch (Exception)
                {
                }
            }

            if (found == null)
            {
                return null;
            }

            path = found;
        }

        using PacArchive archive = PacArchive.Open(path);
        if (!file.EndsWith(".spm", StringComparison.OrdinalIgnoreCase))
        {
            return Decode(archive, file);
        }

        if (!archive.TryGetEntry(file, out PacEntry entry))
        {
            return null;
        }

        var spm = new SpmFile();
        if (!spm.Parse(archive.Read(entry)) || spm.Patterns.Count == 0)
        {
            return null;
        }

        var sources = new List<Image?>();
        foreach (string name in spm.Images)
        {
            sources.Add(Decode(archive, name));
        }

        int pattern = spm.Animations.Count > 0 && spm.Animations[0].Frames.Count > 0 && spm.Animations[0].Frames[0].Patterns.Length > 0
            ? spm.Animations[0].Frames[0].Patterns[0]
            : 0;
        return spm.Render(Math.Clamp(pattern, 0, spm.Patterns.Count - 1), sources);
    }

    private static Image? Decode(PacArchive archive, string name)
    {
        if (!archive.TryGetEntry(name, out PacEntry entry))
        {
            return null;
        }

        var image = new Image();
        if (image.LoadPngFromBuffer(archive.Read(entry)) != Error.Ok)
        {
            return null;
        }

        image.Convert(Image.Format.Rgba8);
        return image;
    }

    private static void MaskKoyuki(Image image)
    {
        const string silhouette = """
            <svg xmlns="http://www.w3.org/2000/svg" width="800" height="600">
            <path fill="white" fill-rule="evenodd" d="
                M304 -2 C259 30 270 94 279 148 L287 211 Q271 219 274 244 L278 327
                L275 359 Q275 373 290 382 L293 391
                C285 495 218 573 88 563 Q126 572 173 558 Q151 576 79 578
                Q136 586 182 558 Q259 550 295 507 L289 539 L287 563 L291 569
                L282 579 L299 590 Q330 586 347 593 L379 587 L381 601 L491 601
                L490 587 Q508 587 525 572 L535 569 L535 561 L550 563 L533 523
                Q553 522 532 492 L526 482 Q538 492 558 493
                Q648 551 757 521 Q722 529 686 528 Q723 526 767 511 L725 517
                Q769 510 788 495 Q769 503 753 505
                C664 518 568 475 532 425 L527 373 L531 343 Q538 340 527 303
                C510 251 509 217 493 197 L474 185 C466 103 456 24 413 -2 Z
                M317 421 L308 414 Q304 471 283 501 L307 480 Q309 452 317 421 Z
                M519 404 L526 390 L532 424 Z
                M539 457 Q594 500 651 509 Q596 505 539 457 Z
                M221 545 Q273 512 290 476 Q274 517 221 545 Z"/>
            </svg>
            """;
        using var mask = new Image();
        if (mask.LoadSvgFromString(silhouette) != Error.Ok) return;
        if (mask.GetSize() != image.GetSize()) mask.Resize(image.GetWidth(), image.GetHeight(), Image.Interpolation.Bilinear);
        byte[] rgba = image.GetData(), alpha = mask.GetData();
        for (int i = 3; i < rgba.Length; i += 4) rgba[i] = alpha[i];
        image.SetData(image.GetWidth(), image.GetHeight(), false, Image.Format.Rgba8, rgba);
        image.FixAlphaEdges();
    }

    private static float FaceFocus(Image image)
    {
        int width = image.GetWidth();
        int band = Math.Max(1, image.GetHeight() / 5);
        Rect2I used = image.GetRegion(new Rect2I(0, 0, width, band)).GetUsedRect();
        if (used.Size.X <= 0)
        {
            used = image.GetUsedRect();
        }

        return used.Size.X <= 0 ? 0.5f : (used.Position.X + used.Size.X / 2f) / width;
    }

    private void PlaySound(AudioStreamPlayer player)
    {
        if (_soundEffects)
        {
            player.Play();
        }
    }

    private void AddSounds()
    {
        _soundEffects = GameIdentity.LauncherSoundEffects;
        _hoverSound = new AudioStreamPlayer { Stream = Synth(0.08f, Tick), VolumeDb = -10, MaxPolyphony = 4 };
        _startSound = new AudioStreamPlayer { Stream = Synth(0.06f, CrispClick), VolumeDb = -6 };
        _denySound = new AudioStreamPlayer { Stream = Synth(0.22f, Thud), VolumeDb = -6 };
        AddChild(_hoverSound);
        AddChild(_startSound);
        AddChild(_denySound);
    }

    private static float Tick(float t) =>
        Attack(t, 0.002f) * MathF.Exp(-t * 85) * 0.4f *
        (MathF.Sin(MathF.Tau * 1900 * t) + 0.35f * MathF.Sin(MathF.Tau * 2850 * t));

    private static float CrispClick(float t)
    {
        int index = Math.Min((int)(t * 44100), ClickNoise.Length - 1);
        return MathF.Exp(-t * 500) * 0.35f * ClickNoise[index]
            + Attack(t, 0.0008f) * MathF.Exp(-t * 90) * 0.35f * MathF.Sin(MathF.Tau * 2400 * t);
    }

    private static readonly float[] ClickNoise = MakeNoise(44100 / 10, 7);

    private static float[] MakeNoise(int count, int seed)
    {
        var random = new Random(seed);
        var noise = new float[count];
        for (int i = 0; i < count; i++)
        {
            noise[i] = (float)(random.NextDouble() * 2 - 1);
        }

        return noise;
    }

    private static float Thud(float t) =>
        Attack(t, 0.004f) * MathF.Exp(-t * 16) * 0.45f *
        (MathF.Sin(MathF.Tau * 196 * t) + 0.3f * MathF.Sin(MathF.Tau * 147 * t));

    private static float Attack(float t, float length) => t >= length ? 1f : t / length;

    private static AudioStreamWav Synth(float seconds, Func<float, float> wave)
    {
        const int Rate = 44100;
        int count = (int)(seconds * Rate);
        var data = new byte[count * 2];
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)Rate;
            float tail = Math.Min(1f, (count - i) / (Rate * 0.01f));
            short sample = (short)(Math.Clamp(wave(t) * tail, -1f, 1f) * 32767);
            data[i * 2] = (byte)(sample & 0xFF);
            data[i * 2 + 1] = (byte)((sample >> 8) & 0xFF);
        }

        return new AudioStreamWav
        {
            Format = AudioStreamWav.FormatEnum.Format16Bits,
            MixRate = Rate,
            Stereo = false,
            Data = data,
        };
    }

    private void PlaceTopBar()
    {
        if (_cog == null || _language == null || _credits == null)
        {
            return;
        }

        float top = BarTop;
        _cog.Position = new Vector2(BandLeft + BandWidth - 46, top);
        _language.Position = new Vector2(_cog.Position.X - 12 - _language.Size.X, top);
        _credits.Position = new Vector2(_language.Position.X - 12 - 116, top);
        PlaceUpdateButton(top);
    }

    private void AddTopBar()
    {
        float Top = BarTop;
        const float Height = 42;
        var cog = MakeButton("", new Vector2(46, Height));
        _cog = cog;
        cog.Position = new Vector2(BandLeft + BandWidth - 46, Top);
        cog.Draw += () => DrawCog(cog, cog.Size / 2, 12, cog.IsHovered() ? Colors.White : new Color(1, 1, 1, 0.85f));
        cog.Pressed += ShowSettings;
        _stage.AddChild(cog);

        _language = MakeLanguagePicker();
        _language.Position = new Vector2(cog.Position.X - 12 - _language.Size.X, Top);
        _stage.AddChild(_language);

        _credits = MakeButton("Credits", new Vector2(116, Height));
        _credits.Position = new Vector2(_language.Position.X - 12 - 116, Top);
        _credits.Pressed += () => ShowCredits(quiet: false);
        _stage.AddChild(_credits);
        AddUpdateButton();
        PlaceUpdateButton(Top);
        UpdateLanguageButtons();
    }

    private OptionButton MakeLanguagePicker()
    {
        var size = new Vector2(132, 42);
        var picker = new OptionButton
        {
            CustomMinimumSize = size,
            Size = size,
            FocusMode = FocusModeEnum.None,
            MouseDefaultCursorShape = CursorShape.PointingHand,
            Alignment = HorizontalAlignment.Center,
            FitToLongestItem = false,
        };
        foreach (var (_, name) in LauncherLanguages)
        {
            picker.AddItem(name);
        }

        picker.AddThemeStyleboxOverride("normal", Box(new Color(1, 1, 1, 0.1f), new Color(1, 1, 1, 0.45f)));
        picker.AddThemeStyleboxOverride("hover", Box(new Color(1, 1, 1, 0.22f), new Color(1, 1, 1, 0.85f)));
        picker.AddThemeStyleboxOverride("pressed", Box(new Color(1, 1, 1, 0.22f), Colors.White));
        picker.AddThemeStyleboxOverride("focus", new StyleBoxEmpty());
        picker.AddThemeColorOverride("font_color", Colors.White);
        picker.AddThemeColorOverride("font_hover_color", Colors.White);
        picker.AddThemeColorOverride("font_pressed_color", Colors.White);
        picker.AddThemeFontOverride("font", _japaneseFont);
        PopupMenu popup = picker.GetPopup();
        popup.AddThemeFontOverride("font", _japaneseFont);
        popup.AddThemeStyleboxOverride("panel", Box(new Color("#0c1a40"), new Color(1, 1, 1, 0.45f)));
        popup.AddThemeColorOverride("font_color", Colors.White);
        popup.AddThemeColorOverride("font_hover_color", new Color("#0c1a40"));
        popup.AddThemeStyleboxOverride("hover", Box(new Color(1, 1, 1, 0.92f), Colors.White, 4));
        picker.ItemSelected += index => SetLanguage(LauncherLanguages[index].Code);
        return picker;
    }

    private void SetLanguage(string language)
    {
        if (GameIdentity.ChosenLanguage != language)
        {
            GameIdentity.ChosenLanguage = language;
            PlaySound(_hoverSound);
        }

        UpdateLanguageButtons();
    }

    private void UpdateLanguageButtons()
    {
        bool japanese = GameIdentity.PreferredLanguage == LanguagePacks.Japanese;
        string chosen = GameIdentity.ChosenLanguage;
        _language.Select(System.Math.Max(0, System.Array.FindIndex(LauncherLanguages, entry => entry.Code == chosen)));
        bool changed = _jp != japanese;
        _jp = japanese;
        PlaceTabs();
        _cog.TooltipText = T("Settings", "設定");
        _credits.Text = T("Credits", "クレジット");
        _credits.AddThemeFontOverride("font", _jp ? _japaneseFont : _latinLight);
        SyncAchievementLanguage();
        if (changed && _settings != null && !_achievementsOpen)
        {
            bool credits = _creditsOpen;
            CloseSettings();
            if (credits)
            {
                ShowCredits(quiet: true);
            }
            else
            {
                ShowSettings(quiet: true);
            }
        }
    }

    private static void DrawCog(CanvasItem canvas, Vector2 centre, float radius, Color color)
    {
        for (int k = 0; k < 8; k++)
        {
            Vector2 along = Vector2.FromAngle(k * Mathf.Tau / 8);
            Vector2 across = new Vector2(-along.Y, along.X);
            canvas.DrawColoredPolygon(new[]
            {
                centre + along * radius * 0.75f - across * radius * 0.26f,
                centre + along * radius * 1.3f - across * radius * 0.2f,
                centre + along * radius * 1.3f + across * radius * 0.2f,
                centre + along * radius * 0.75f + across * radius * 0.26f,
            }, color);
        }

        canvas.DrawArc(centre, radius * 0.72f, 0, Mathf.Tau, 40, color, radius * 0.5f, true);
    }

    private Button MakeButton(string text, Vector2 minimumSize, bool toggle = false)
    {
        var button = new Button
        {
            Text = text,
            CustomMinimumSize = minimumSize,
            Size = minimumSize,
            ToggleMode = toggle,
            FocusMode = FocusModeEnum.None,
            MouseDefaultCursorShape = CursorShape.PointingHand,
        };
        StyleBoxFlat on = Box(new Color(1, 1, 1, 0.92f), Colors.White);
        button.AddThemeStyleboxOverride("normal", Box(new Color(1, 1, 1, 0.1f), new Color(1, 1, 1, 0.45f)));
        button.AddThemeStyleboxOverride("hover", Box(new Color(1, 1, 1, 0.22f), new Color(1, 1, 1, 0.85f)));
        button.AddThemeStyleboxOverride("pressed", on);
        button.AddThemeStyleboxOverride("hover_pressed", on);
        button.AddThemeStyleboxOverride("disabled", Box(new Color(1, 1, 1, 0.04f), new Color(1, 1, 1, 0.2f)));
        button.AddThemeStyleboxOverride("focus", new StyleBoxEmpty());
        var dark = new Color("#0c1a40");
        button.AddThemeColorOverride("font_color", Colors.White);
        button.AddThemeColorOverride("font_hover_color", Colors.White);
        button.AddThemeColorOverride("font_pressed_color", dark);
        button.AddThemeColorOverride("font_hover_pressed_color", dark);
        button.AddThemeColorOverride("font_disabled_color", new Color(1, 1, 1, 0.35f));
        return button;
    }

    private static StyleBoxFlat Box(Color background, Color border, int radius = 6)
    {
        var box = new StyleBoxFlat { BgColor = background, BorderColor = border };
        box.SetBorderWidthAll(2);
        box.SetCornerRadiusAll(radius);
        box.ContentMarginLeft = 12;
        box.ContentMarginRight = 12;
        box.ContentMarginTop = 6;
        box.ContentMarginBottom = 6;
        return box;
    }

    private void ShowCredits(bool quiet)
    {
        if (_settings != null)
        {
            return;
        }

        if (!quiet)
        {
            PlaySound(_hoverSound);
        }

        Font bold = _jp ? _japaneseFont : _latin;
        var overlay = new Control { Size = Design, MouseFilter = MouseFilterEnum.Stop };
        overlay.AddChild(new ColorRect { Size = Design, Color = new Color(0, 0, 0, 0.6f), MouseFilter = MouseFilterEnum.Ignore });
        overlay.GuiInput += input =>
        {
            if (input is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Right })
            {
                CloseSettings();
            }
        };
        var frame = new PanelContainer { Position = new Vector2(290, 110), Size = new Vector2(700, 500) };
        StyleBoxFlat frameBox = Box(new Color("#0d2152"), new Color(1, 1, 1, 0.55f), 12);
        frameBox.SetContentMarginAll(32);
        frame.AddThemeStyleboxOverride("panel", frameBox);
        overlay.AddChild(frame);

        var column = new VBoxContainer();
        column.AddThemeConstantOverride("separation", 6);
        frame.AddChild(column);

        Label AddText(string text, Font font, int size, float alpha = 1f)
        {
            var label = new Label { Text = text, Modulate = new Color(1, 1, 1, alpha) };
            label.AddThemeFontOverride("font", font);
            label.AddThemeFontSizeOverride("font_size", size);
            column.AddChild(label);
            return label;
        }

        void AddLink(string url)
        {
            var link = new LinkButton
            {
                Text = url,
                Uri = url,
                Underline = LinkButton.UnderlineMode.OnHover,
                FocusMode = FocusModeEnum.None,
                MouseDefaultCursorShape = CursorShape.PointingHand,
            };
            link.AddThemeFontSizeOverride("font_size", 15);
            link.AddThemeColorOverride("font_color", new Color("#9cc8ff"));
            link.AddThemeColorOverride("font_hover_color", Colors.White);
            link.AddThemeColorOverride("font_pressed_color", Colors.White);
            column.AddChild(link);
        }

        void Gap(float height) => column.AddChild(new Control { CustomMinimumSize = new Vector2(0, height) });

        AddText(T("Credits", "クレジット"), bold, 30);
        Gap(12);

        AddText(T("Translations", "翻訳"), bold, 20);
        Gap(4);
        AddText("Maji Translations", _latin, 17);
        AddText(T("Majikoi! S, A-1 – A-5", "まじこい！Ｓ、Ａ－１～Ａ－５"), _jp ? _japaneseFont : _latinLight, 15, 0.75f);
        AddLink("https://majitranslations.wordpress.com/");
        Gap(10);
        AddText("Daybreak Translations", _latin, 17);
        AddText(T("Majikoi! Plus", "まじこい！Plus"), _jp ? _japaneseFont : _latinLight, 15, 0.75f);
        AddLink("https://daybreaktl.wordpress.com/tag/majikoi/");
        Gap(18);

        AddText("MajikoiRPlus", bold, 20);
        Gap(4);
        AddText("Adarec1994 / Matthew W", _latin, 17);

        column.AddChild(new Control { SizeFlagsVertical = SizeFlags.ExpandFill });
        var bottom = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.End };
        Button close = MakeButton(T("Close", "閉じる"), new Vector2(110, 40));
        close.Pressed += CloseSettings;
        bottom.AddChild(close);
        column.AddChild(bottom);

        _settings = overlay;
        _creditsOpen = true;
        _stage.AddChild(overlay);
        FitOverlay();
    }

    private void ShowSettings() => ShowSettings(quiet: false);

    private void ShowSettings(bool quiet)
    {
        if (_settings != null)
        {
            return;
        }

        if (!quiet)
        {
            PlaySound(_hoverSound);
        }

        Font bold = _jp ? _japaneseFont : _latin;
        var overlay = new Control { Size = Design, MouseFilter = MouseFilterEnum.Stop };
        overlay.AddChild(new ColorRect { Size = Design, Color = new Color(0, 0, 0, 0.6f), MouseFilter = MouseFilterEnum.Ignore });
        var frame = new PanelContainer { Position = new Vector2(150, 70), Size = new Vector2(980, 580) };
        StyleBoxFlat frameBox = Box(new Color("#0d2152"), new Color(1, 1, 1, 0.55f), 12);
        frameBox.SetContentMarginAll(28);
        frame.AddThemeStyleboxOverride("panel", frameBox);
        overlay.AddChild(frame);

        var column = new VBoxContainer();
        column.AddThemeConstantOverride("separation", 10);
        frame.AddChild(column);
        var title = new Label { Text = T("Settings", "設定") };
        title.AddThemeFontOverride("font", bold);
        title.AddThemeFontSizeOverride("font_size", 30);
        column.AddChild(title);
        var sound = new CheckButton
        {
            Text = T("Sound effects", "効果音"),
            ButtonPressed = _soundEffects,
            FocusMode = FocusModeEnum.None,
            MouseDefaultCursorShape = CursorShape.PointingHand,
        };
        sound.AddThemeFontOverride("font", bold);
        sound.AddThemeFontSizeOverride("font_size", 18);
        sound.AddThemeColorOverride("font_color", Colors.White);
        sound.AddThemeColorOverride("font_hover_color", Colors.White);
        sound.AddThemeColorOverride("font_pressed_color", Colors.White);
        sound.AddThemeColorOverride("font_hover_pressed_color", Colors.White);
        sound.Toggled += on =>
        {
            _soundEffects = on;
            GameIdentity.LauncherSoundEffects = on;
            PlaySound(_hoverSound);
        };
        var soundRow = new HBoxContainer();
        soundRow.AddChild(sound);
        if (OS.HasFeature("mobile"))
        {
            var touch = new CheckButton
            {
                Text = T("Touch effect", "タッチエフェクト"),
                ButtonPressed = TouchSparkles.Enabled,
                FocusMode = FocusModeEnum.None,
            };
            touch.AddThemeFontOverride("font", bold);
            touch.AddThemeFontSizeOverride("font_size", 18);
            touch.AddThemeColorOverride("font_color", Colors.White);
            touch.AddThemeColorOverride("font_hover_color", Colors.White);
            touch.AddThemeColorOverride("font_pressed_color", Colors.White);
            touch.AddThemeColorOverride("font_hover_pressed_color", Colors.White);
            touch.Toggled += on =>
            {
                TouchSparkles.Enabled = on;
                PlaySound(_hoverSound);
            };
            soundRow.AddThemeConstantOverride("separation", 30);
            soundRow.AddChild(touch);
        }

        if (!OS.HasFeature("mobile"))
        {
            var upscale = new CheckButton
            {
                Text = T("Texture Upscaling", "テクスチャアップスケーリング"),
                ButtonPressed = Upscaler.Enabled,
                FocusMode = FocusModeEnum.None,
                MouseDefaultCursorShape = CursorShape.PointingHand,
                TooltipText = Upscaler.Available
                    ? T("Game pictures are upscaled once and kept in a cache.", "ゲームの画像を一度だけ高画質化してキャッシュに保存します。")
                    : T("Real-ESRGAN was not found in tools/realesrgan.", "tools/realesrgan に Real-ESRGAN が見つかりません。"),
            };
            upscale.AddThemeFontOverride("font", bold);
            upscale.AddThemeFontSizeOverride("font_size", 18);
            upscale.AddThemeColorOverride("font_color", Colors.White);
            upscale.AddThemeColorOverride("font_hover_color", Colors.White);
            upscale.AddThemeColorOverride("font_pressed_color", Colors.White);
            upscale.AddThemeColorOverride("font_hover_pressed_color", Colors.White);
            upscale.Toggled += on =>
            {
                Upscaler.Enabled = on;
                PlaySound(_hoverSound);
            };
            soundRow.AddThemeConstantOverride("separation", 30);
            soundRow.AddChild(upscale);
        }

        column.AddChild(soundRow);
        var traceRow = new HBoxContainer();
        traceRow.AddThemeConstantOverride("separation", 20);
        var trace = new CheckButton
        {
            Text = T("Save logs (trace)", "ログを保存（トレース）"),
            ButtonPressed = GameIdentity.TraceLogs,
            FocusMode = FocusModeEnum.None,
            MouseDefaultCursorShape = CursorShape.PointingHand,
            TooltipText = T("Each game writes its own trace_<game>.txt; attach it when reporting an issue. Applies the next time a game starts.",
                "ゲームごとに trace_<ゲーム>.txt を書き出します。不具合の報告に添付してください。次にゲームを起動したときから有効です。"),
        };
        trace.AddThemeFontOverride("font", bold);
        trace.AddThemeFontSizeOverride("font_size", 18);
        trace.AddThemeColorOverride("font_color", Colors.White);
        trace.AddThemeColorOverride("font_hover_color", Colors.White);
        trace.AddThemeColorOverride("font_pressed_color", Colors.White);
        trace.AddThemeColorOverride("font_hover_pressed_color", Colors.White);
        trace.Toggled += on =>
        {
            GameIdentity.TraceLogs = on;
            PlaySound(_hoverSound);
        };
        traceRow.AddChild(trace);
        if (!OS.HasFeature("mobile"))
        {
            Button openLogs = MakeButton(T("Open logs folder", "ログフォルダーを開く"), new Vector2(200, 36));
            openLogs.Pressed += () =>
            {
                string folder = MajikoiRPlus.Player.ScenePlayer.DebugFolder;
                DirAccess.MakeDirRecursiveAbsolute(folder);
                OS.ShellOpen(folder);
            };
            traceRow.AddChild(openLogs);
        }

        column.AddChild(traceRow);
        column.AddChild(new HSeparator());

        var heading = new Label { Text = T("Game folders", "ゲームフォルダー") };
        heading.AddThemeFontOverride("font", bold);
        heading.AddThemeFontSizeOverride("font_size", 18);
        var folderHeader = new HBoxContainer();
        heading.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        heading.VerticalAlignment = VerticalAlignment.Center;
        folderHeader.AddChild(heading);
        Button browse = MakeButton(T("Browse…", "参照…"), new Vector2(120, 36));
        browse.TooltipText = T("Choose a folder to scan for every Majikoi game and the Majikoi! R PS3 ISO.", "すべてのまじこいゲームとまじこい！ＲのPS3 ISOを探すフォルダーを選択します。");
        browse.Pressed += () => ChooseFolder(browse);
        folderHeader.AddChild(browse);
        column.AddChild(folderHeader);

        var scroller = new ScrollContainer
        {
            SizeFlagsVertical = SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            CustomMinimumSize = new Vector2(0, 120),
        };
        column.AddChild(scroller);
        var grid = new GridContainer { Columns = 4, SizeFlagsHorizontal = SizeFlags.ExpandFill };
        grid.AddThemeConstantOverride("h_separation", 16);
        grid.AddThemeConstantOverride("v_separation", 8);
        scroller.AddChild(grid);
        _settingsRows.Clear();
        foreach (Entry entry in GameSources)
        {
            if (entry.Game == GameId.Unknown)
            {
                continue;
            }

            var name = new Label { Text = _jp ? entry.TitleJa : entry.Title, CustomMinimumSize = new Vector2(150, 0), VerticalAlignment = VerticalAlignment.Center };
            name.AddThemeFontOverride("font", bold);
            var path = new Label
            {
                SizeFlagsHorizontal = SizeFlags.ExpandFill,
                ClipText = true,
                TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis,
                VerticalAlignment = VerticalAlignment.Center,
                MouseFilter = MouseFilterEnum.Stop,
                MouseDefaultCursorShape = CursorShape.PointingHand,
            };
            path.AddThemeFontSizeOverride("font_size", 14);
            Entry target = entry;
            path.MouseEntered += () => path.AddThemeColorOverride("font_color", new Color(0.55f, 0.8f, 1f));
            path.MouseExited += () => path.RemoveThemeColorOverride("font_color");
            path.GuiInput += @event =>
            {
                if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } && !browse.Disabled)
                {
                    path.AcceptEvent();
                    PlaySound(_hoverSound);
                    ChooseFolder(browse, target);
                }
            };
            var status = new Label { CustomMinimumSize = new Vector2(150, 0), VerticalAlignment = VerticalAlignment.Center };
            status.AddThemeFontSizeOverride("font_size", 14);
            grid.AddChild(name);
            grid.AddChild(path);
            grid.AddChild(status);
            if (entry == _ps3)
            {
                grid.AddChild(new Control());
            }
            else
            {
                Button saves = MakeButton(T("Saves…", "セーブ…"), new Vector2(90, 34));
                saves.Pressed += () => OpenSaveFolder(entry);
                grid.AddChild(saves);
            }
            _settingsRows[entry] = (path, status);
        }

        _settingsMessage = new Label { Text = "", Modulate = new Color(1, 0.85f, 0.55f) };
        column.AddChild(_settingsMessage);
        var bottom = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.End };
        Button close = MakeButton(T("Close", "閉じる"), new Vector2(110, 40));
        close.Pressed += CloseSettings;
        bottom.AddChild(close);
        column.AddChild(bottom);

        _settings = overlay;
        _stage.AddChild(overlay);
        FitOverlay();
        RefreshSettings();
    }

    private void CloseSettings()
    {
        _folderScan?.Cancel();
        _settings?.QueueFree();
        _settings = null;
        _creditsOpen = false;
        _achievementsOpen = false;
        _settingsMessage = null;
        _settingsRows.Clear();
    }

    private void RefreshSettings()
    {
        foreach (KeyValuePair<Entry, (Label Path, Label Status)> row in _settingsRows)
        {
            Entry entry = row.Key;
            Label path = row.Value.Path;
            Label status = row.Value.Status;
            if (entry.Directory == null)
            {
                path.Text = "—";
                status.Text = T("Not found", "見つかりません");
                status.Modulate = new Color(1, 1, 1, 0.5f);
                continue;
            }

            string fullPath = entry.Directory.Replace('\\', '/').TrimEnd('/');
            path.TooltipText = fullPath;
            path.Text = _latinLight.GetStringSize(fullPath, fontSize: 14).X > 400
                ? $"…/{fullPath.GetBaseDir().GetFile()}/{fullPath.GetFile()}"
                : fullPath;
            if (entry == _ps3)
            {
                status.Text = fullPath.EndsWith(".iso", StringComparison.OrdinalIgnoreCase)
                    ? T("✓ ISO · Minigames", "✓ ISO・ミニゲーム") : T("✓ Minigames", "✓ ミニゲーム");
                status.Modulate = new Color(0.6f, 1f, 0.75f);
                continue;
            }
            GameIdentity.Result found = GameIdentity.Identify(entry.Directory, entry.Game);
            if (entry.Game == GameId.Original && GameData.DramaCdNumber(entry.Directory) == 0)
            {
                OriginalEdition edition = OriginalScripts.Identify(entry.Directory);
                if (edition != OriginalEdition.Unknown)
                {
                    status.Text = edition == OriginalEdition.Patched ? T("✓ Patched", "✓ パッチ適用済み") : T("✓ Unpatched", "✓ パッチ未適用");
                    status.Modulate = new Color(0.6f, 1f, 0.65f);
                    continue;
                }
            }
            bool chosen = GameIdentity.ChosenDirectory(entry.Game) != null;
            status.Text = (found.ByHash ? T("✓ Verified", "✓ 確認済み") : T("✓ Unknown version", "✓ 不明なバージョン"))
                + (chosen ? T(" · chosen", "・選択") : T(" · found", "・自動検出"));
            status.Modulate = found.ByHash ? new Color(0.6f, 1f, 0.65f) : new Color(1f, 0.85f, 0.5f);
        }
    }

    private void SettingsMessage(string text)
    {
        if (_settingsMessage != null)
        {
            _settingsMessage.Text = text;
        }
    }

    private const string AllFilesPermission = "android.permission.MANAGE_EXTERNAL_STORAGE";

    private void ChooseFolder(Button browse, Entry? only = null)
    {
        bool android = OS.HasFeature("android");
        if (android && System.Array.IndexOf(OS.GetGrantedPermissions(), AllFilesPermission) < 0)
        {
            OS.RequestPermission(AllFilesPermission);
            SettingsMessage(T(
                "Allow \"All files access\" for MajikoiRPlus in the screen that opened, then come back and tap Browse… again.",
                "開いた画面でMajikoiRPlusの「すべてのファイルへのアクセス」を許可してから、もう一度「参照…」をタップしてください。"));
            return;
        }

        bool ios = OS.HasFeature("ios");
        if (ios)
        {
            SettingsMessage(T(
                "On iPhone/iPad, copy each game's folder into Files › On My iPhone › MajikoiRPlus first (or with Finder on a Mac), then choose it here.",
                "iPhone／iPadでは、先に各ゲームのフォルダーを「ファイル」アプリの「このiPhone内 › MajikoiRPlus」に（またはMacのFinderで）コピーしてから、ここで選んでください。"));
        }

        var dialog = new FileDialog
        {
            FileMode = FileDialog.FileModeEnum.OpenDir,
            Access = FileDialog.AccessEnum.Filesystem,
            UseNativeDialog = OperatingSystem.IsWindows(),
            Title = only != null ? T($"Select the folder for {only.Title}", $"{only.TitleJa}のフォルダーを選択") : T("Select your Majikoi folder", "まじこいのフォルダーを選択"),
        };
        string? initial = only?.Directory?.Replace('\\', '/').TrimEnd('/').GetBaseDir() ?? _lastBrowseFolder ?? GameSources.FirstOrDefault(e => e.Directory != null)?.Directory?.GetBaseDir();
        if (initial != null && DirAccess.DirExistsAbsolute(initial))
        {
            dialog.CurrentDir = initial;
        }
        else if (android)
        {
            dialog.CurrentDir = OS.GetSystemDir(OS.SystemDir.Documents).GetBaseDir();
        }
        else if (ios)
        {
            dialog.CurrentDir = OS.GetUserDataDir();
        }

        dialog.DirSelected += async path =>
        {
            if (dialog.IsQueuedForDeletion() || browse.Disabled) return;
            dialog.QueueFree();
            await FolderChosen(path, browse, only);
        };
        dialog.Canceled += () => dialog.QueueFree();
        AddChild(dialog);
        dialog.PopupCentered(new Vector2I(900, 600));
    }

    private void OpenSaveFolder(Entry entry)
    {
        string folder = entry.Game is GameId.Ryouken or GameId.Shakadou ? ProjectSettings.GlobalizePath(RyoukenPlayer.SaveFolder(entry.Game))
            : ScenePlayer.SaveFolderFor(entry.Game, entry.Directory);
        DirAccess.MakeDirRecursiveAbsolute(folder);
        if (OS.HasFeature("mobile"))
        {
            if (entry.Game is GameId.Ryouken or GameId.Shakadou) SettingsMessage(folder);
            else ChooseSaveFolder(entry, folder);
            return;
        }

        if (OS.ShellOpen(folder) != Error.Ok)
        {
            PlaySound(_denySound);
            SettingsMessage(folder);
        }
    }

    private void ChooseSaveFolder(Entry entry, string current)
    {
        bool android = OS.HasFeature("android");
        if (android && System.Array.IndexOf(OS.GetGrantedPermissions(), AllFilesPermission) < 0)
        {
            OS.RequestPermission(AllFilesPermission);
            SettingsMessage(T(
                "Allow \"All files access\" for MajikoiRPlus in the screen that opened, then come back and tap Saves… again.",
                "開いた画面でMajikoiRPlusの「すべてのファイルへのアクセス」を許可してから、もう一度「セーブ…」をタップしてください。"));
            return;
        }

        var dialog = new FileDialog
        {
            FileMode = FileDialog.FileModeEnum.OpenDir,
            Access = FileDialog.AccessEnum.Filesystem,
            UseNativeDialog = false,
            Title = T(entry.Title + " save folder", entry.TitleJa + "のセーブフォルダー"),
            CurrentDir = current,
        };
        dialog.DirSelected += path =>
        {
            dialog.QueueFree();
            GameIdentity.SetOriginalSaveDirectory(entry.Game, path);
            PlaySound(_hoverSound);
            SettingsMessage(path);
        };
        dialog.Canceled += () => dialog.QueueFree();
        AddChild(dialog);
        dialog.PopupCentered(new Vector2I(900, 600));
    }

    private async Task FolderChosen(string path, Button browse, Entry? only = null)
    {
        using var scan = new CancellationTokenSource();
        _folderScan = scan;
        browse.Disabled = true;
        SettingsMessage(only != null
            ? T($"Searching this folder and all subfolders for {only.Title}…", $"サブフォルダーを含めて{only.TitleJa}を検索中…")
            : T("Searching this folder and all subfolders…", "サブフォルダーを含めてゲームを検索中…"));
        ILookup<GameId, GameIdentity.Result> matches;
        try
        {
            matches = await Task.Run(() => GameIdentity.IdentifyAll(path, scan.Token).ToLookup(result => result.Game), scan.Token);
        }
        catch (OperationCanceledException)
        {
            return;
        }
        finally
        {
            if (_folderScan == scan) _folderScan = null;
            if (IsInstanceValid(browse)) browse.Disabled = false;
        }

        if (scan.IsCancellationRequested || !IsInsideTree()) return;
        var updated = new List<Entry>();
        var paths = new Dictionary<GameId, string>();
        var changed = new List<Entry>();
        bool duplicates = false;
        foreach (Entry entry in GameSources)
        {
            if (only != null && entry != only) continue;
            var candidates = matches[entry.Game].Where(result => result.Problem == null).ToList();
            if (candidates.Count == 0) continue;
            if (entry == _ps3 && candidates.Any(result => result.Directory.EndsWith(".iso", StringComparison.OrdinalIgnoreCase)))
                candidates.RemoveAll(result => !result.Directory.EndsWith(".iso", StringComparison.OrdinalIgnoreCase));
            duplicates |= candidates.Count > 1;
            string directory = candidates
                .OrderByDescending(result => result.Directory.Replace('\\', '/') == path.Replace('\\', '/').TrimEnd('/'))
                .ThenByDescending(result => result.ByHash)
                .ThenByDescending(result => result.Directory.Replace('\\', '/') == entry.Directory?.Replace('\\', '/'))
                .ThenByDescending(result => entry.Game == GameId.Original && candidates.Count > 1 &&
                    OriginalScripts.Identify(result.Directory) == OriginalEdition.Patched)
                .ThenBy(result => result.Directory, StringComparer.Ordinal)
                .First().Directory.Replace('\\', '/');
            paths[entry.Game] = directory;
            updated.Add(entry);
        }

        if (paths.Count > 0 && GameIdentity.SetChosenDirectories(paths) != Error.Ok)
        {
            SettingsMessage(T("Could not save the selected game paths.", "ゲームのパスを保存できませんでした。"));
            return;
        }
        foreach (Entry entry in updated)
        {
            string directory = paths[entry.Game];
            if (entry == _ps3)
            {
                entry.Directory = directory;
                foreach (var extra in _extras.Where(e => e.Scene != null && e.Game == GameId.Unknown))
                {
                    bool hasAudio = extra.Scene == MahjongGame.ScenePath ? MahjongPack.Exists : CardBattlePack.Exists;
                    extra.Directory = hasAudio ? directory : null;
                    extra.Art = null;
                    extra.ArtFade = 0;
                    extra.Panel.MouseDefaultCursorShape = extra.CanStart ? CursorShape.PointingHand : CursorShape.Arrow;
                    changed.Add(extra);
                }
                continue;
            }
            if (entry.Directory == directory) continue;
            entry.Directory = directory;
            entry.Art = null;
            entry.ArtFade = 0;
            entry.Panel.MouseDefaultCursorShape = entry.CanStart ? CursorShape.PointingHand : CursorShape.Arrow;
            changed.Add(entry);
        }

        if (changed.Count > 0) LoadArtInBackground(changed);
        if (updated.Count > 0)
        {
            MajikoiRPlus.Achievements.AchievementService.Instance.RefreshIconSources();
            PlaceAchievementsButton();
            _lastBrowseFolder = updated.Count == 1 ? updated[0].Directory!.GetBaseDir() : path;
            RefreshSettings();
        }

        PlaySound(updated.Count > 0 ? _startSound : _denySound);
        bool foundIso = paths.TryGetValue(GameId.MajikoiR, out var rPath) && rPath.EndsWith(".iso", StringComparison.OrdinalIgnoreCase);
        string message = updated.Count switch
        {
            0 => T("No game folders added.", "ゲームフォルダーは追加されませんでした。"),
            1 when foundIso => T("Majikoi! R ISO loaded.", "まじこい！ＲのISOを読み込みました。"),
            1 => T($"Folder set for {updated[0].Title}.", $"{updated[0].TitleJa}のフォルダーを設定しました。"),
            _ when foundIso => T($"Loaded {updated.Count - 1} game folders and the Majikoi! R ISO.", $"ゲームフォルダー{updated.Count - 1}件とまじこい！ＲのISOを読み込みました。"),
            _ => T($"Set {updated.Count} game folders.", $"{updated.Count}件のゲームフォルダーを設定しました。"),
        };
        if ((only == null || only.Game == GameId.S) && matches[GameId.S].Any(result => result.Problem != null))
            message += T(" Majikoi! S skipped. Check its Script.pac.", " まじこい！ＳのScript.pacを確認してください。");
        if (duplicates)
            message += T(" Multiple copies found. Browse directly to a game to change its folder.", " 複数のコピーがあります。使用するフォルダーを直接選択してください。");
        if (only != null && updated.Count == 0)
            message = T($"{only.Title} wasn't found in that folder.", $"そのフォルダーに{only.TitleJa}が見つかりませんでした。");
        else if (matches.Count == 0)
            message = T("No Majikoi game found. Select a game folder or its parent.", "ゲームが見つかりません。ゲームフォルダーまたは親フォルダーを選択してください。");
        if (matches.Count == 0 && path.EndsWith(".iso", StringComparison.OrdinalIgnoreCase))
            message = T("Select a readable, decrypted Majikoi! R PS3 ISO.", "復号済みのまじこい！ＲのPS3 ISOを選択してください。");
        SettingsMessage(message);
    }

    private static void InstallLinuxDesktopEntry()
    {
        if (OS.GetName() != "Linux" || OS.HasFeature("editor"))
        {
            return;
        }

        try
        {
            string home = System.Environment.GetEnvironmentVariable("HOME") ?? "";
            string data = System.Environment.GetEnvironmentVariable("XDG_DATA_HOME") is { Length: > 0 } xdg ? xdg : System.IO.Path.Combine(home, ".local", "share");
            if (home.Length == 0)
            {
                return;
            }

            string apps = System.IO.Path.Combine(data, "applications");
            string icons = System.IO.Path.Combine(data, "icons", "hicolor", "256x256", "apps");
            System.IO.Directory.CreateDirectory(apps);
            System.IO.Directory.CreateDirectory(icons);
            string iconPath = System.IO.Path.Combine(icons, "MajikoiRPlus.png");
            if (!System.IO.File.Exists(iconPath) && ProjectSettings.GetSetting("application/config/icon").AsString() is { Length: > 0 } iconRes &&
                GD.Load<Texture2D>(iconRes)?.GetImage() is Image image)
            {
                image.Decompress();
                image.Resize(256, 256, Image.Interpolation.Lanczos);
                image.SavePng(iconPath);
            }

            string executable = OS.GetExecutablePath();
            string folder = System.IO.Path.GetDirectoryName(executable) ?? "";
            string entry = "[Desktop Entry]\nType=Application\nName=MajikoiRPlus\n" +
                           $"Exec=\"{executable}\"\nPath={folder}\nIcon=MajikoiRPlus\nTerminal=false\nCategories=Game;\nStartupWMClass=MajikoiRPlus\n";
            string desktop = System.IO.Path.Combine(apps, "MajikoiRPlus.desktop");
            if (!System.IO.File.Exists(desktop) || System.IO.File.ReadAllText(desktop) != entry)
            {
                System.IO.File.WriteAllText(desktop, entry);
            }
        }
        catch (Exception)
        {
        }
    }

    public override void _Notification(int what)
    {
        if (what != NotificationWMGoBackRequest)
        {
            return;
        }

        if (_settings != null)
        {
            CloseSettings();
        }
        else
        {
            GetTree().Quit();
        }
    }

    public override void _UnhandledInput(InputEvent input)
    {
        if (_stage == null)
        {
            return;
        }

        if (_settings != null)
        {
            if (input.IsActionPressed("ui_cancel"))
            {
                CloseSettings();
                GetViewport().SetInputAsHandled();
            }

            return;
        }
    }

    private void Start(Entry entry)
    {
        if (!entry.CanStart)
        {
            PlaySound(_denySound);
            return;
        }

        PlaySound(_startSound);
        entry.PressedAt = _time;
        if (_gameWindow != null)
        {
            _gameWindow.GrabFocus();

            return;
        }

        if (entry.Scene != null)
        {
            if (entry.Game is GameId.Ryouken or GameId.Shakadou) (RyoukenPlayer.Game, RyoukenPlayer.Directory) = (entry.Game, entry.Directory);
            StartExtra(entry, entry.Scene);
            return;
        }

        // Fork: en la Special Edition la carpeta es la misma para A-1..A-5.
        GameData.SeGame = entry.Game is >= GameId.A1 and <= GameId.A5 && GameData.IsSpecialEdition(entry.Directory)
            ? entry.Game - GameId.A1 + 1
            : 0;
        ScenePlayer.LaunchDirectory = entry.Directory;
        ScenePlayer.LaunchLanguage = GameIdentity.ChosenLanguage;
        if (OS.HasFeature("mobile"))
        {
            GetTree().ChangeSceneToFile(ScenePlayer.ScenePath);
            return;
        }

        OpenGameWindow(entry.Directory, entry.Title);
    }

    private void StartExtra(Entry entry, string scene)
    {
        if (OS.HasFeature("mobile"))
        {
            GetTree().ChangeSceneToFile(scene);
            return;
        }

        Window window = OpenWindow(entry.Title, ExtraSize, scene);
        Rect2I usable = DisplayServer.ScreenGetUsableRect(GetTree().Root.CurrentScreen);
        float fit = Mathf.Min(1f, Mathf.Min(usable.Size.X * 0.9f / ExtraSize.X, usable.Size.Y * 0.9f / ExtraSize.Y));
        if (fit < 1f)
        {
            window.Size = new Vector2I((int)(ExtraSize.X * fit), (int)(ExtraSize.Y * fit));
            window.MoveToCenter();
        }

        if (window.GetChild(0) is MahjongGame game)
        {
            game.Closed += window.QueueFree;
        }
        else if (window.GetChild(0) is CardBattleGame battle)
        {
            battle.Closed += window.QueueFree;
        }
    }

    private void OpenGameWindow(string? directory, string title) => OpenWindow(title, GameSize, ScenePlayer.ScenePath);

    private Window OpenWindow(string title, Vector2I size, string scene)
    {
        var window = new Window
        {
            Title = title,
            Size = size,
            MinSize = size / 2,
            ContentScaleSize = size,
            ContentScaleMode = Window.ContentScaleModeEnum.CanvasItems,
            ContentScaleAspect = Window.ContentScaleAspectEnum.Keep,
            InitialPosition = Window.WindowInitialPosition.CenterMainWindowScreen,
            WrapControls = false,
        };
        window.CloseRequested += () =>
        {
            if (window.GetChildCount() > 0 && window.GetChild(0) is ScenePlayer player && player.HandleCloseRequest())
            {
                return;
            }

            window.QueueFree();
        };
        window.TreeExited += () =>
        {
            if (_gameWindow == window)
            {
                _gameWindow = null;
            }

            if (IsInsideTree())
            {
                GetTree().Root.GrabFocus();
                UpdateLanguageButtons();
            }
        };
        _gameWindow = window;
        AddChild(window);
        window.AddChild(GD.Load<PackedScene>(scene).Instantiate());
        window.GrabFocus();
        return window;
    }
}
