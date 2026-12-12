using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using MajiRemake.Game;
using MajiRemake.Player;
using Nexas.Formats;
using Nexas.Pac;

namespace MajiRemake.Launch;

/// <summary>
/// The first screen: one tall panel per game (the original Majikoi, S, A-1 to A-5, Plus), laid
/// out like the A-series character select. The panels themselves are drawn here from shapes,
/// gradients and the system's fonts, so the launcher ships nothing. Once a game's folder is
/// found, its lead character is read from that game's own installed archives (on a worker
/// thread) and fades in over its panel; games that are not installed keep the drawn panel.
/// Pointing at a panel (or the arrow keys) opens it up; clicking it (or Enter) starts that game
/// in the scene player, in a window of its own (800 x 600, the games' size) beside the
/// launcher; closing that window, or quitting from the game, comes back here. One game runs at
/// a time. Games that are not installed are shown dimmed.
/// </summary>
public partial class GameLauncher : Control
{
    private const string LastGameFile = "user://maji_game.txt";

    /// <summary>The launcher's own size; the games keep theirs (800 x 600) in their window.</summary>
    private static readonly Vector2 Design = new(1280, 720);
    private static readonly Vector2I GameSize = new(800, 600);

    // Panel band in the 1280 x 720 design space.
    private const float BandLeft = 48;
    private const float BandWidth = 1184;
    private const float BandTop = 132;
    private const float BandHeight = 508;
    private const float Gap = 12;
    private const float OpenWidth = 380;

    private sealed class Entry
    {
        public required string Title { get; init; }
        public required string Subtitle { get; init; }
        public required string Mark { get; init; }
        public required Color Deep { get; init; }
        public required Color Light { get; init; }
        public string? Directory { get; set; }
        public string Missing { get; init; } = "Not installed";

        /// <summary>Archive (in the game's folder, without .pac) and file of the panel's art.</summary>
        public string? ArtArchive { get; init; }
        public string? ArtFile { get; init; }
        public Texture2D? Art { get; set; }
        /// <summary>Where across the art (0-1) the character's face is; kept at the panel's centre.</summary>
        public float ArtFocus { get; set; } = 0.5f;
        public float ArtFade { get; set; }
        public Control Panel { get; set; } = null!;
        public float Open { get; set; }
    }

    private readonly List<Entry> _entries = new();
    private Control _stage = null!;
    private int _selected;
    private SystemFont _latin = null!;
    private SystemFont _latinLight = null!;
    private SystemFont _japanese = null!;
    private double _time;
    private Window? _gameWindow;
    private string _notice = "";
    private double _noticeUntil;

    public override void _Ready()
    {
        // Games open in real windows of their own, not inside this one.
        Window root = GetTree().Root;
        root.GuiEmbedSubwindows = false;
        root.ContentScaleSize = new Vector2I((int)Design.X, (int)Design.Y);
        root.ContentScaleAspect = Window.ContentScaleAspectEnum.Expand;
        if (!Engine.IsEmbeddedInEditor() && root.Mode == Window.ModeEnum.Windowed)
        {
            // 1280 x 720, smaller on a small screen, centred.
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
        _japanese = new SystemFont
        {
            FontNames = new[] { "Yu Gothic UI", "Yu Gothic", "Meiryo", "MS Gothic", "Hiragino Sans", "Noto Sans CJK JP", "Noto Sans JP" },
            FontWeight = 700,
        };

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
                MouseDefaultCursorShape = entry.Directory != null ? CursorShape.PointingHand : CursorShape.Arrow,
                TooltipText = entry.Directory ?? "",
            };
            panel.Draw += () => DrawPanel(entry);
            panel.MouseEntered += () => _selected = index;
            panel.GuiInput += input =>
            {
                if (input is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true })
                {
                    _selected = index;
                    Start(entry);
                }
            };
            entry.Panel = panel;
            _stage.AddChild(panel);
        }

        // Start on the game played last, else the first one installed.
        string last = FileAccess.FileExists(LastGameFile) ? FileAccess.GetFileAsString(LastGameFile).Trim() : "";
        int lastIndex = _entries.FindIndex(e => e.Directory != null && e.Directory == last);
        int firstInstalled = _entries.FindIndex(e => e.Directory != null);
        _selected = lastIndex >= 0 ? lastIndex : Math.Max(0, firstInstalled);
        _entries[_selected].Open = 1;
        Layout();

        LoadArtInBackground();

        // The editor's "Run in player", or a game left mid-way by a language change, opens the
        // player straight away.
        if (FileAccess.FileExists(ScenePlayer.RunFile) || FileAccess.FileExists(ScenePlayer.ResumeFile))
        {
            Callable.From(() => OpenGameWindow(null, "Majikoi!")).CallDeferred();
        }
    }

    private void AddEntries()
    {
        _entries.Add(new Entry
        {
            Title = "Majikoi!", ArtArchive = "Stand", ArtFile = "S01_MOMO_0_00A_00_00_N.spm", Subtitle = "真剣で私に恋しなさい！", Mark = "真",
            Deep = new Color("#4a0c18"), Light = new Color("#b5283b"),
            Directory = GameData.FindOriginalDirectory(),
        });
        _entries.Add(new Entry
        {
            Title = "Majikoi! S", ArtArchive = "Stand", ArtFile = "s001_1aa1aa_000_y.png", Subtitle = "真剣で私に恋しなさい！S", Mark = "S",
            Deep = new Color("#0c1a40"), Light = new Color("#3563c4"),
            Directory = GameData.FindSDirectory(),
        });
        _entries.Add(new Entry
        {
            Title = "Majikoi! A-1", ArtArchive = "System", ArtFile = "chara11.png", Subtitle = "真剣で私に恋しなさい！A-1", Mark = "A1",
            Deep = new Color("#47102e"), Light = new Color("#c4487c"),
            Directory = GameData.FindA1Directory(),
        });
        _entries.Add(new Entry
        {
            Title = "Majikoi! A-2", ArtArchive = "System2", ArtFile = "chara21.png", Subtitle = "真剣で私に恋しなさい！A-2", Mark = "A2",
            Deep = new Color("#0f3a27"), Light = new Color("#2f9b64"),
            Directory = GameData.FindA2Directory(),
        });
        _entries.Add(new Entry
        {
            Title = "Majikoi! A-3", ArtArchive = "System3", ArtFile = "chara31.png", Subtitle = "真剣で私に恋しなさい！A-3", Mark = "A3",
            Deep = new Color("#29134d"), Light = new Color("#7c52c6"),
            Directory = GameData.FindA3Directory(),
        });
        _entries.Add(new Entry
        {
            Title = "Majikoi! A-4", ArtArchive = "System4", ArtFile = "chara41.png", Subtitle = "真剣で私に恋しなさい！A-4", Mark = "A4",
            Deep = new Color("#0d3942"), Light = new Color("#2895a8"),
            Directory = GameData.FindA4Directory(),
        });
        _entries.Add(new Entry
        {
            Title = "Majikoi! A-5", ArtArchive = "System5", ArtFile = "chara51.png", Subtitle = "真剣で私に恋しなさい！A-5", Mark = "A5",
            Deep = new Color("#4a2707"), Light = new Color("#d27b1c"),
            Directory = GameData.FindA5Directory(),
        });
        // Plus is not ported yet: always shown, never startable.
        _entries.Add(new Entry
        {
            Title = "Majikoi! Plus", Subtitle = "", Mark = "+",
            Deep = new Color("#33333f"), Light = new Color("#8b8ba3"),
            Directory = null, Missing = "Coming soon",
        });
    }

    public override void _Process(double delta)
    {
        if (_stage == null)
        {
            return;
        }

        _time += delta;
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
        }

        Layout();
        QueueRedraw();
        _stage.QueueRedraw();
        foreach (Entry entry in _entries)
        {
            entry.Panel.QueueRedraw();
        }
    }

    /// <summary>Fits the 800 x 600 design into the window and sizes the panels.</summary>
    private void Layout()
    {
        Vector2 window = Size;
        float scale = Mathf.Min(window.X / Design.X, window.Y / Design.Y);
        _stage.Scale = new Vector2(scale, scale);
        _stage.Position = ((window - Design * scale) / 2).Floor();

        float open = 0;
        foreach (Entry entry in _entries)
        {
            open += entry.Open;
        }

        int count = _entries.Count;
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

    // --- Drawing --------------------------------------------------------------------------------

    public override void _Draw()
    {
        // Window background: deep blue, darker at the top, with fine scan lines.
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
        // Pale flowers behind the panels (drawn: petals are circles round a centre).
        DrawFlower(_stage, new Vector2(1100, 640), 96, 0.2f);
        DrawFlower(_stage, new Vector2(1240, 510), 62, 1.1f);
        DrawFlower(_stage, new Vector2(950, 715), 70, 0.7f);
        DrawFlower(_stage, new Vector2(110, 680), 76, 0.4f);
        DrawFlower(_stage, new Vector2(250, 730), 52, 1.4f);
        DrawFlower(_stage, new Vector2(1210, 90), 58, 0.9f);

        // Heading.
        _stage.DrawString(_latin, new Vector2(BandLeft, 80), "MAJIKOI!", HorizontalAlignment.Left, -1, 50, Colors.White);
        float titleWidth = _latin.GetStringSize("MAJIKOI!", HorizontalAlignment.Left, -1, 50).X;
        _stage.DrawString(_latinLight, new Vector2(BandLeft + titleWidth + 16, 80), "Love Me Seriously!!", HorizontalAlignment.Left, -1, 22, new Color(1, 1, 1, 0.75f));
        _stage.DrawString(_japanese, new Vector2(BandLeft + 3, 108), "真剣で私に恋しなさい！", HorizontalAlignment.Left, -1, 17, new Color(1, 1, 1, 0.6f));
        _stage.DrawLine(new Vector2(BandLeft, 118), new Vector2(BandLeft + BandWidth, 118), new Color(1, 1, 1, 0.18f), 1);

        // Panel shadows and the selected panel's glow (outside the panels' own clipping).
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

        // Footer.
        Entry selected = _entries[_selected];
        string hint = _time < _noticeUntil ? _notice
            : _gameWindow != null ? _gameWindow.Title + " is running in its own window"
            : selected.Directory != null ? "Click or press Enter to play " + selected.Title
            : selected.Title + ": " + selected.Missing.ToLowerInvariant();
        _stage.DrawString(_latinLight, new Vector2(BandLeft, 684), hint, HorizontalAlignment.Left, -1, 18, new Color(1, 1, 1, 0.85f));
        _stage.DrawString(_latinLight, new Vector2(BandLeft, 684), "←  →  choose      Enter  play      Esc  quit", HorizontalAlignment.Right, BandWidth, 16, new Color(1, 1, 1, 0.55f));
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

        // White frame, then the colour body: a vertical gradient with a lighter top corner.
        panel.DrawRect(new Rect2(Vector2.Zero, size), new Color(0.96f, 0.96f, 0.98f));
        var inner = new Rect2(new Vector2(3, 3), size - new Vector2(6, 6));
        panel.DrawPolygon(
            new[] { inner.Position, new Vector2(inner.End.X, inner.Position.Y), inner.End, new Vector2(inner.Position.X, inner.End.Y) },
            new[] { light, light.Darkened(0.15f), deep, deep });

        // Fine scan lines and a diagonal sheen across the body.
        var scan = new Color(0, 0, 0, 0.12f);
        for (float y = inner.Position.Y; y < inner.End.Y; y += 3)
        {
            panel.DrawLine(new Vector2(inner.Position.X, y), new Vector2(inner.End.X, y), scan, 1);
        }

        panel.DrawColoredPolygon(
            new[] { inner.Position, new Vector2(inner.Position.X + 220, inner.Position.Y), new Vector2(inner.Position.X, inner.Position.Y + 380) },
            new Color(1, 1, 1, 0.08f));

        // The game's mark, large and faint at the foot of the panel.
        float markSize = entry.Mark.Length > 1 ? 230 : 320;
        Font markFont = entry.Mark == "真" ? _japanese : _latin;
        panel.DrawString(markFont, new Vector2(inner.Position.X - 10, inner.End.Y - 20), entry.Mark, HorizontalAlignment.Left, -1, (int)markSize, new Color(1, 1, 1, 0.12f));

        float open = entry.Open;

        // The game's own art: as tall as the panel, the character's face at the panel's centre,
        // with the foot (and, open, the head) shaded so the text stays readable.
        if (entry.Art != null && entry.ArtFade > 0)
        {
            float scale = inner.Size.Y / entry.Art.GetHeight();
            Vector2 drawn = entry.Art.GetSize() * scale;
            float x = size.X / 2 - drawn.X * entry.ArtFocus;
            if (drawn.X >= inner.Size.X)
            {
                // Wide enough to fill the panel: never leave a bare edge.
                x = Mathf.Clamp(x, inner.End.X - drawn.X, inner.Position.X);
            }
            panel.DrawTextureRect(entry.Art, new Rect2(new Vector2(x, inner.Position.Y), drawn), false, new Color(1, 1, 1, entry.ArtFade));
            Shade(panel, inner.End.Y - 260, inner.End.Y, 0f, 0.75f * entry.ArtFade, inner);
            Shade(panel, inner.Position.Y, inner.Position.Y + 170, 0.6f * entry.ArtFade * open, 0f, inner);
        }

        // Closed: the title runs up the panel.
        if (open < 0.99f)
        {
            var color = new Color(1, 1, 1, (installed ? 0.95f : 0.55f) * (1 - open));
            const int fontSize = 28;
            panel.DrawSetTransform(new Vector2(size.X / 2 + fontSize * 0.36f, size.Y - 30), -Mathf.Pi / 2);
            Shadowed(panel, _latin, Vector2.Zero, entry.Title.ToUpperInvariant(), HorizontalAlignment.Left, -1, fontSize, color);
            panel.DrawSetTransform(Vector2.Zero);
        }

        // Open: title, Japanese title, and a play button (or why it cannot start).
        if (open > 0.01f)
        {
            float alpha = Mathf.Clamp((open - 0.35f) / 0.65f, 0, 1);
            var white = new Color(1, 1, 1, alpha);
            float left = 28;
            float width = OpenWidth - 56;
            Shadowed(panel, _latin, new Vector2(left, 72), entry.Title, HorizontalAlignment.Left, width, 38, white);
            if (entry.Subtitle.Length > 0)
            {
                Shadowed(panel, _japanese, new Vector2(left, 104), entry.Subtitle, HorizontalAlignment.Left, width, 18, new Color(1, 1, 1, 0.85f * alpha));
            }

            panel.DrawLine(new Vector2(left, 122), new Vector2(left + 90, 122), new Color(1, 1, 1, 0.6f * alpha), 3);

            var button = new Rect2(left, size.Y - 100, width, 64);
            bool running = _gameWindow != null && _gameWindow.Title == entry.Title;
            if (installed)
            {
                panel.DrawRect(button, new Color(1, 1, 1, 0.92f * alpha));
                panel.DrawString(_latin, new Vector2(button.Position.X, button.Position.Y + 42), running ? "RUNNING" : "▶  PLAY", HorizontalAlignment.Center, button.Size.X, 25, new Color(deep, alpha));
            }
            else
            {
                panel.DrawRect(button, new Color(1, 1, 1, 0.5f * alpha), false, 2);
                panel.DrawString(_latin, new Vector2(button.Position.X, button.Position.Y + 40), entry.Missing.ToUpperInvariant(), HorizontalAlignment.Center, button.Size.X, 20, new Color(1, 1, 1, 0.7f * alpha));
            }
        }

        if (!installed)
        {
            panel.DrawRect(new Rect2(Vector2.Zero, size), new Color(0, 0, 0, 0.25f));
        }
    }

    /// <summary>Text with a soft dark shadow under it, readable over the art.</summary>
    private static void Shadowed(CanvasItem canvas, Font font, Vector2 position, string text, HorizontalAlignment alignment, float width, int fontSize, Color color)
    {
        canvas.DrawString(font, position + new Vector2(2, 2), text, alignment, width, fontSize, new Color(0, 0, 0, 0.6f * color.A));
        canvas.DrawString(font, position, text, alignment, width, fontSize, color);
    }

    /// <summary>A black band across the panel fading from one alpha at the top to another at the bottom.</summary>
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

    // --- The games' own art ---------------------------------------------------------------------
    //
    // Read straight from each installed game's archive: A-1 to A-5 their route-select character
    // (System*.pac chara*1.png), S Momoyo's full-length picture (Stand.pac), the original Momoyo
    // put together from her picture's parts (Stand.pac .spm). Nothing is copied into the build.

    private void LoadArtInBackground()
    {
        var jobs = new List<(Entry Entry, string Directory, string Archive, string File)>();
        foreach (Entry entry in _entries)
        {
            if (entry.Directory != null && entry.ArtArchive != null && entry.ArtFile != null)
            {
                jobs.Add((entry, entry.Directory, entry.ArtArchive, entry.ArtFile));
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

                float focus = FaceFocus(image);
                // Twice the panel's height is plenty; mipmaps keep it smooth when drawn smaller.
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

                    entry.ArtFocus = focus;
                    entry.Art = ImageTexture.CreateFromImage(ready);
                }).CallDeferred();
            }
        });
    }

    /// <summary>One picture from a game's archive; an .spm is drawn from its first pattern.</summary>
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

    /// <summary>
    /// Across the picture (0-1), the middle of what is drawn in its top fifth: the character's
    /// head, which the panel keeps centred.
    /// </summary>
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

    // --- Input ------------------------------------------------------------------------------------

    public override void _UnhandledInput(InputEvent input)
    {
        if (_stage == null)
        {
            return;
        }

        if (input.IsActionPressed("ui_left"))
        {
            _selected = (_selected + _entries.Count - 1) % _entries.Count;
        }
        else if (input.IsActionPressed("ui_right"))
        {
            _selected = (_selected + 1) % _entries.Count;
        }
        else if (input.IsActionPressed("ui_accept"))
        {
            Start(_entries[_selected]);
        }
        else if (input.IsActionPressed("ui_cancel"))
        {
            GetTree().Quit();
        }
        else
        {
            return;
        }

        GetViewport().SetInputAsHandled();
    }

    private void Start(Entry entry)
    {
        if (entry.Directory == null)
        {
            return;
        }

        if (_gameWindow != null)
        {
            // One game at a time: bring the running one forward.
            _gameWindow.GrabFocus();
            if (_gameWindow.Title != entry.Title)
            {
                _notice = "Close " + _gameWindow.Title + " first to start " + entry.Title;
                _noticeUntil = _time + 3;
            }

            return;
        }

        ScenePlayer.LaunchDirectory = entry.Directory;
        OpenGameWindow(entry.Directory, entry.Title);
    }

    /// <summary>
    /// The game's own window: 800 x 600, scaled like the games' main window was (the picture
    /// keeps its shape), with the scene player inside. Closing it ends the game.
    /// </summary>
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
        window.CloseRequested += () => window.QueueFree();
        window.TreeExited += () =>
        {
            if (_gameWindow == window)
            {
                _gameWindow = null;
            }

            if (IsInsideTree())
            {
                GetTree().Root.GrabFocus();
            }
        };
        _gameWindow = window;
        AddChild(window);
        window.AddChild(GD.Load<PackedScene>(ScenePlayer.ScenePath).Instantiate());
        window.GrabFocus();
    }
}
