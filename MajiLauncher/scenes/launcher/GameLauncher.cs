using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using MajiRemake.Game;
using MajiRemake.Player;
using Nexas.Formats;
using Nexas.Pac;

namespace MajiRemake.Launch;

public partial class GameLauncher : Control
{
    private const string LastGameFile = "user://maji_game.txt";

    private static readonly Vector2 Design = new(1280, 720);
    private static readonly Vector2I GameSize = new(800, 600);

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
        public Texture2D? Art { get; set; }
        public float ArtFocus { get; set; } = 0.5f;
        public float ArtFade { get; set; }

        public bool PlayHover { get; set; }
        public float PlayHoverEase { get; set; }
        public double PressedAt { get; set; } = -10;
        public Control Panel { get; set; } = null!;
        public float Open { get; set; }
    }

    private readonly List<Entry> _entries = new();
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
    private Button _english = null!;
    private Button _japanese = null!;
    private Control? _settings;
    private Button _cog = null!;
    private Button _credits = null!;
    private bool _creditsOpen;

    private bool _jp;

    private bool _soundEffects = true;

    private string T(string english, string japanese) => _jp ? japanese : english;

    private string TitleOf(GameId game) =>
        _entries.Find(e => e.Game == game) is Entry entry ? (_jp ? entry.TitleJa : entry.Title) : T("an unknown game", "不明なゲーム");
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
        _stage = new Control { Size = Design, MouseFilter = MouseFilterEnum.Ignore };
        _stage.Draw += DrawStage;
        AddChild(_stage);
        for (int i = 0; i < _entries.Count; i++)
        {
            int index = i;
            Entry entry = _entries[i];
            var panel = new Control
            {
                ClipContents = true,
                TextureFilter = TextureFilterEnum.LinearWithMipmaps,
                MouseFilter = MouseFilterEnum.Stop,
                MouseDefaultCursorShape = entry.CanStart ? CursorShape.PointingHand : CursorShape.Arrow,
            };
            panel.Draw += () => DrawPanel(entry);
            panel.MouseEntered += () => _selected = index;
            panel.GuiInput += input =>
            {
                if (input is InputEventMouseMotion motion)
                {
                    entry.PlayHover = entry.Open > 0.5f && PlayRect(panel.Size).HasPoint(motion.Position);
                }
                else if (input is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true })
                {
                    _selected = index;
                    Start(entry);
                }
            };
            panel.MouseExited += () => entry.PlayHover = false;
            entry.Panel = panel;
            _stage.AddChild(panel);
        }

        string last = FileAccess.FileExists(LastGameFile) ? FileAccess.GetFileAsString(LastGameFile).Trim() : "";
        int lastIndex = _entries.FindIndex(e => e.Directory != null && e.Directory == last);
        int firstInstalled = _entries.FindIndex(e => e.Directory != null);
        _selected = lastIndex >= 0 ? lastIndex : Math.Max(0, firstInstalled);
        _entries[_selected].Open = 1;
        Layout();

        LoadArtInBackground(_entries);
        AddSounds();
        AddTopBar();
        _soundedSelection = _selected;

        if (FileAccess.FileExists(ScenePlayer.RunFile) || FileAccess.FileExists(ScenePlayer.ResumeFile))
        {
            Callable.From(() => OpenGameWindow(null, "Majikoi!")).CallDeferred();
        }
    }

    private static string? Verified(GameId game, string? directory)
    {
        if (directory == null)
        {
            return null;
        }

        GameIdentity.Result found = GameIdentity.Identify(directory);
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
            Title = "Majikoi! S", TitleJa = "まじこい！Ｓ", Game = GameId.S, Find = GameData.FindSDirectory, ArtArchive = "Stand", ArtFile = "s050_1ba6aa_000_l.png", Subtitle = "真剣で私に恋しなさい！S", Mark = "S",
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
            Title = "Majikoi! A-5", TitleJa = "まじこい！Ａ－５", Game = GameId.A5, Find = GameData.FindA5Directory, ArtArchive = "System5", ArtFile = "chara51.png", Subtitle = "真剣で私に恋しなさい！A-5", Mark = "A5",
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
        for (int i = 0; i < _entries.Count; i++)
        {
            Entry entry = _entries[i];
            float target = i == _selected ? 1f : 0f;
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
        foreach (Entry entry in _entries)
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

        float open = 0;
        foreach (Entry entry in _entries)
        {
            open += entry.Open;
        }

        int count = _entries.Count;
        if (_portrait)
        {
            float tall = BandHeight - Gap * (count - 1);
            float shut = (tall - OpenHeight * open) / (count - open);
            float y = BandTop;
            foreach (Entry entry in _entries)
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
        foreach (Entry entry in _entries)
        {
            float width = closed + (OpenWidth - closed) * entry.Open;
            entry.Panel.Position = new Vector2(x, BandTop);
            entry.Panel.Size = new Vector2(width, BandHeight);
            x += width + Gap;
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
            var rect = new Rect2(entry.Panel.Position, entry.Panel.Size);
            _stage.DrawRect(new Rect2(rect.Position + new Vector2(7, 8), rect.Size), new Color(0, 0, 0, 0.45f));
            if (entry.Open > 0.01f)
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
        Font markFont = entry.Mark == "真" ? _japaneseFont : _latin;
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
                Shadowed(panel, _latin, Vector2.Zero, entry.Title.ToUpperInvariant(), HorizontalAlignment.Left, -1, fontSize, color);
            }
            panel.DrawSetTransform(Vector2.Zero);
        }

        if (open > 0.01f)
        {
            float alpha = Mathf.Clamp((open - 0.35f) / 0.65f, 0, 1);
            var white = new Color(1, 1, 1, alpha);
            float left = 28;
            float width = (_portrait ? size.X : OpenWidth) - 56;
            if (_jp)
            {
                string main = entry.Subtitle.Length > 0 ? entry.Subtitle : entry.TitleJa;
                Shadowed(panel, _japaneseFont, new Vector2(left, 72), main, HorizontalAlignment.Left, width, FitSize(_japaneseFont, main, width, entry.Subtitle.Length > 0 ? 23 : 34), white);
                Shadowed(panel, _latin, new Vector2(left, 104), entry.Title, HorizontalAlignment.Left, width, 18, new Color(1, 1, 1, 0.85f * alpha));
            }
            else
            {
                Shadowed(panel, _latin, new Vector2(left, 72), entry.Title, HorizontalAlignment.Left, width, 38, white);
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

    private Rect2 PlayRect(Vector2 panelSize) => new(28, panelSize.Y - 100, (_portrait ? panelSize.X : OpenWidth) - 56, 64);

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
        var jobs = new List<(Entry Entry, string Directory, string Archive, string File, int? FaceX)>();
        foreach (Entry entry in entries)
        {
            if (entry.Directory != null && entry.ArtArchive != null && entry.ArtFile != null)
            {
                jobs.Add((entry, entry.Directory, entry.ArtArchive, entry.ArtFile, entry.FaceX));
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
                }
                catch (Exception exception)
                {
                    GD.PushWarning($"[launcher] no art for {job.Entry.Title}: {exception.Message}");
                }

                if (image == null || image.IsEmpty())
                {
                    continue;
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
        string path = System.IO.Path.Combine(directory, archiveName + ".pac");
        if (!System.IO.File.Exists(path))
        {
            return null;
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
        if (_cog == null || _japanese == null || _english == null || _credits == null)
        {
            return;
        }

        float top = BarTop;
        _cog.Position = new Vector2(BandLeft + BandWidth - 46, top);
        _japanese.Position = new Vector2(_cog.Position.X - 12 - 88, top);
        _english.Position = new Vector2(_japanese.Position.X - 96, top);
        _credits.Position = new Vector2(_english.Position.X - 12 - 116, top);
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

        var group = new ButtonGroup();
        _japanese = MakeButton("日本語", new Vector2(88, Height), true);
        _japanese.ButtonGroup = group;
        _japanese.Position = new Vector2(cog.Position.X - 12 - 88, Top);
        _japanese.AddThemeFontOverride("font", _japaneseFont);
        _english = MakeButton("English", new Vector2(96, Height), true);
        _english.ButtonGroup = group;
        _english.Position = new Vector2(_japanese.Position.X - 96, Top);
        _english.Pressed += () => SetLanguage(LanguagePacks.English);
        _japanese.Pressed += () => SetLanguage(LanguagePacks.Japanese);
        _stage.AddChild(_english);
        _stage.AddChild(_japanese);

        _credits = MakeButton("Credits", new Vector2(116, Height));
        _credits.Position = new Vector2(_english.Position.X - 12 - 116, Top);
        _credits.Pressed += () => ShowCredits(quiet: false);
        _stage.AddChild(_credits);
        AddUpdateButton();
        PlaceUpdateButton(Top);
        UpdateLanguageButtons();
    }

    private void SetLanguage(string language)
    {
        if (GameIdentity.PreferredLanguage != language)
        {
            GameIdentity.PreferredLanguage = language;
            PlaySound(_hoverSound);
        }

        UpdateLanguageButtons();
    }

    private void UpdateLanguageButtons()
    {
        bool japanese = GameIdentity.PreferredLanguage == LanguagePacks.Japanese;
        _japanese.SetPressedNoSignal(japanese);
        _english.SetPressedNoSignal(!japanese);
        bool changed = _jp != japanese;
        _jp = japanese;
        _cog.TooltipText = T("Settings", "設定");
        _credits.Text = T("Credits", "クレジット");
        _credits.AddThemeFontOverride("font", _jp ? _japaneseFont : _latinLight);
        if (changed && _settings != null)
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

        AddText("MajiLauncher", bold, 20);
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

        column.AddChild(soundRow);
        column.AddChild(new HSeparator());

        var heading = new Label { Text = T("Game folders", "ゲームフォルダー") };
        heading.AddThemeFontOverride("font", bold);
        heading.AddThemeFontSizeOverride("font_size", 18);
        column.AddChild(heading);

        var grid = new GridContainer { Columns = 4 };
        grid.AddThemeConstantOverride("h_separation", 16);
        grid.AddThemeConstantOverride("v_separation", 8);
        column.AddChild(grid);
        _settingsRows.Clear();
        foreach (Entry entry in _entries)
        {
            if (entry.Game == GameId.Unknown)
            {
                continue;
            }

            var name = new Label { Text = _jp ? entry.TitleJa : entry.Title, CustomMinimumSize = new Vector2(150, 0), VerticalAlignment = VerticalAlignment.Center };
            name.AddThemeFontOverride("font", bold);
            var path = new Label
            {
                CustomMinimumSize = new Vector2(400, 0),
                ClipText = true,
                TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis,
                VerticalAlignment = VerticalAlignment.Center,
            };
            path.AddThemeFontSizeOverride("font_size", 14);
            var status = new Label { CustomMinimumSize = new Vector2(150, 0), VerticalAlignment = VerticalAlignment.Center };
            status.AddThemeFontSizeOverride("font_size", 14);
            var buttons = new HBoxContainer();
            buttons.AddThemeConstantOverride("separation", 6);
            Button browse = MakeButton(T("Browse…", "参照…"), new Vector2(100, 34));
            browse.Pressed += () => ChooseFolder(entry);
            buttons.AddChild(browse);
            Button saves = MakeButton(T("Saves…", "セーブ…"), new Vector2(90, 34));
            saves.Pressed += () => OpenSaveFolder(entry);
            buttons.AddChild(saves);
            grid.AddChild(name);
            grid.AddChild(path);
            grid.AddChild(status);
            grid.AddChild(buttons);
            _settingsRows[entry] = (path, status);
        }

        _settingsMessage = new Label { Text = "", Modulate = new Color(1, 0.85f, 0.55f) };
        column.AddChild(_settingsMessage);
        column.AddChild(new Control { SizeFlagsVertical = SizeFlags.ExpandFill });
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
        _settings?.QueueFree();
        _settings = null;
        _creditsOpen = false;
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

            path.Text = entry.Directory;
            path.TooltipText = entry.Directory;
            GameIdentity.Result found = GameIdentity.Identify(entry.Directory);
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

    private void ChooseFolder(Entry entry)
    {
        bool android = OS.HasFeature("android");
        if (android && System.Array.IndexOf(OS.GetGrantedPermissions(), AllFilesPermission) < 0)
        {
            OS.RequestPermission(AllFilesPermission);
            SettingsMessage(T(
                "Allow \"All files access\" for MajiLauncher in the screen that opened, then come back and tap Browse… again.",
                "開いた画面でMajiLauncherの「すべてのファイルへのアクセス」を許可してから、もう一度「参照…」をタップしてください。"));
            return;
        }

        bool ios = OS.HasFeature("ios");
        if (ios)
        {
            SettingsMessage(T(
                "On iPhone/iPad, copy each game's folder into Files › On My iPhone › MajiLauncher first (or with Finder on a Mac), then choose it here.",
                "iPhone／iPadでは、先に各ゲームのフォルダーを「ファイル」アプリの「このiPhone内 › MajiLauncher」に（またはMacのFinderで）コピーしてから、ここで選んでください。"));
        }

        var dialog = new FileDialog
        {
            FileMode = FileDialog.FileModeEnum.OpenDir,
            Access = FileDialog.AccessEnum.Filesystem,
            UseNativeDialog = !android && !ios,
            Title = T("Choose the " + entry.Title + " folder", entry.TitleJa + "のフォルダーを選択"),
        };
        if (entry.Directory != null)
        {
            dialog.CurrentDir = entry.Directory;
        }
        else if (android)
        {
            dialog.CurrentDir = OS.GetSystemDir(OS.SystemDir.Documents).GetBaseDir();
        }
        else if (ios)
        {
            dialog.CurrentDir = OS.GetUserDataDir();
        }

        dialog.DirSelected += path =>
        {
            dialog.QueueFree();
            FolderChosen(entry, path);
        };
        dialog.Canceled += () => dialog.QueueFree();
        AddChild(dialog);
        dialog.PopupCentered(new Vector2I(900, 600));
    }

    private void OpenSaveFolder(Entry entry)
    {
        string folder = ScenePlayer.SaveFolderFor(entry.Game, entry.Directory);
        DirAccess.MakeDirRecursiveAbsolute(folder);
        if (OS.HasFeature("mobile"))
        {
            ChooseSaveFolder(entry, folder);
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
                "Allow \"All files access\" for MajiLauncher in the screen that opened, then come back and tap Saves… again.",
                "開いた画面でMajiLauncherの「すべてのファイルへのアクセス」を許可してから、もう一度「セーブ…」をタップしてください。"));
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

    private void FolderChosen(Entry entry, string path)
    {
        GameIdentity.Result found = GameIdentity.Identify(path);
        if (found.Game == entry.Game && found.Problem != null)
        {
            PlaySound(_denySound);
            SettingsMessage(T(
                "This " + entry.Title + " folder has another game's Script.pac and Config.pac (the original Majikoi's). Copy Majikoi S's own into it, or reinstall it.",
                "この" + entry.TitleJa + "のフォルダーには、別のゲーム（初代まじこい）のScript.pacとConfig.pacが入っています。まじこいＳのものを入れ直すか、再インストールしてください。"));
            return;
        }

        if (found.Game != entry.Game)
        {
            PlaySound(_denySound);
            SettingsMessage(found.Game == GameId.Unknown
                ? T("No Majikoi game was found in " + path, "まじこいのゲームが見つかりません：" + path)
                : T("That folder is " + TitleOf(found.Game) + ", not " + entry.Title + ".",
                    "そのフォルダーは" + TitleOf(found.Game) + "です（" + entry.TitleJa + "ではありません）。"));
            return;
        }

        GameIdentity.SetChosenDirectory(entry.Game, found.Directory);
        SetDirectory(entry, found.Directory);
        PlaySound(_startSound);
        SettingsMessage(found.ByHash
            ? T(entry.Title + ": folder set (verified).", entry.TitleJa + "：フォルダーを設定しました（確認済み）。")
            : T(entry.Title + ": folder set. Its version is not one the launcher knows; its files match " + entry.Title + ".",
                entry.TitleJa + "：フォルダーを設定しました。不明なバージョンですが、ファイルは" + entry.TitleJa + "と一致します。"));
        RefreshSettings();
    }

    private void SetDirectory(Entry entry, string? directory)
    {
        if (entry.Directory == directory)
        {
            return;
        }

        entry.Directory = directory;
        entry.Art = null;
        entry.ArtFade = 0;
        entry.Panel.MouseDefaultCursorShape = entry.CanStart ? CursorShape.PointingHand : CursorShape.Arrow;
        if (directory != null)
        {
            LoadArtInBackground(new[] { entry });
        }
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
            string iconPath = System.IO.Path.Combine(icons, "MajiLauncher.png");
            if (!System.IO.File.Exists(iconPath) && ProjectSettings.GetSetting("application/config/icon").AsString() is { Length: > 0 } iconRes &&
                GD.Load<Texture2D>(iconRes)?.GetImage() is Image image)
            {
                image.Decompress();
                image.Resize(256, 256, Image.Interpolation.Lanczos);
                image.SavePng(iconPath);
            }

            string executable = OS.GetExecutablePath();
            string folder = System.IO.Path.GetDirectoryName(executable) ?? "";
            string entry = "[Desktop Entry]\nType=Application\nName=MajiLauncher\n" +
                           $"Exec=\"{executable}\"\nPath={folder}\nIcon=MajiLauncher\nTerminal=false\nCategories=Game;\nStartupWMClass=MajiLauncher\n";
            string desktop = System.IO.Path.Combine(apps, "MajiLauncher.desktop");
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

        ScenePlayer.LaunchDirectory = entry.Directory;
        ScenePlayer.LaunchLanguage = GameIdentity.PreferredLanguage;
        if (OS.HasFeature("mobile"))
        {
            GetTree().ChangeSceneToFile(ScenePlayer.ScenePath);
            return;
        }

        OpenGameWindow(entry.Directory, entry.Title);
    }

    private void OpenGameWindow(string? directory, string title)
    {
        var window = new Window
        {
            Title = title,
            Size = GameSize,
            MinSize = GameSize / 2,
            ContentScaleSize = GameSize,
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
        window.AddChild(GD.Load<PackedScene>(ScenePlayer.ScenePath).Instantiate());
        window.GrabFocus();
    }
}
