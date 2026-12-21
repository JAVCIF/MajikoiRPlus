using System;
using System.Collections.Generic;
using Godot;
using MajiRemake.Game;
using Nexas.Formats;

namespace MajiRemake.Player;

// A-series extra modes built from the game's own images. Track names come from
// BGMName.spm (system.dat 233), already translated by the patch; the list runs by
// rows (1 left, 2 right…) on the system.dat grid. The playing track uses the same animation
// from PlayBGMName.spm (red gradient, like the original).
public partial class ScenePlayer
{
    private const string BgmNameSpm = "BGMName.spm";

    private readonly List<(TextureRect Name, int Row)> _aMusicNames = new();

    private bool _aMusicGridTraced;

    private bool AMusicMode => (_a1Game || SStyleGame || _originalGame) && _game?.LoadSpm(BgmNameSpm) != null;

    // List grid in system.dat: columns, rows, origin x/y, step x/y.
    private ExtraGrid AMusicGrid()
    {
        int d = _seEngine || _a3Game ? -46 : _a2Game ? -59 : 0;
        int field = 513 + d;
        var grid = new ExtraGrid(SystemInt(field, 2), SystemInt(field + 1, 13),
            new Vector2(SystemInt(field + 2, 20), SystemInt(field + 3, 45)),
            new Vector2(SystemInt(field + 4, 380), SystemInt(field + 5, 40)));
        bool sane = grid.Columns is >= 1 and <= 4 && grid.Rows is >= 4 and <= 20 &&
                    grid.Step.X is >= 100 and <= 800 && grid.Step.Y is >= 20 and <= 80;
        if (!sane)
        {
            grid = new ExtraGrid(2, 13, new Vector2(20, 45), new Vector2(380, 40));
        }

        if (!_aMusicGridTraced)
        {
            _aMusicGridTraced = true;
            Trace($"## music mode: grid {grid.Columns}x{grid.Rows} at {grid.Origin} step {grid.Step} (field {field}{(sane ? "" : ", invalid: defaults")})");
        }

        return grid;
    }

    // A-series extra modes with the original layout: title at the top left,
    // tabs at the top right, scroll column and sound bar at the bottom (no EXIT).
    private bool AExtras => (_a1Game || SStyleGame) && !_originalGame;

    private static readonly Vector2 ASoundBarAt = new(485, 570);

    private void AddASoundBar(Control menu)
    {
        var bar = new Control { Position = _originalGame ? new Vector2(SystemInt(198, 480), 570) : ASoundBarAt, MouseFilter = MouseFilterEnum.Ignore };
        menu.AddChild(bar);
        UiPicture(bar, UiAnim(53), Vector2.Zero);
        RowButton(bar, UiRow(69), Vector2.Zero, () => HideAExtraButtons(menu));
        RowButton(bar, UiRow(70), Vector2.Zero, () => StepMusic(-1));
        RowButton(bar, UiRow(71), Vector2.Zero, ResumeMusic);
        RowButton(bar, UiRow(72), Vector2.Zero, () => StepMusic(1));
        RowButton(bar, UiRow(73), Vector2.Zero, () =>
        {
            _bgm.Stop();
            RefreshAMusicNames();
        });
        RowButton(bar, UiRow(74), Vector2.Zero, CloseMenu);
    }

    // ✕ on the bar: hides the buttons and list to show the background; any click brings them back.
    private void HideAExtraButtons(Control menu)
    {
        var hidden = new List<CanvasItem>();
        foreach (Node child in menu.GetChildren())
        {
            if (child is CanvasItem item && item.Visible && child.GetIndex() > 0)
            {
                item.Visible = false;
                hidden.Add(item);
            }
        }

        var catcher = new Control { Size = Screen, MouseFilter = MouseFilterEnum.Stop };
        menu.AddChild(catcher);
        catcher.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true })
            {
                catcher.AcceptEvent();
                foreach (CanvasItem item in hidden)
                {
                    if (IsInstanceValid(item))
                    {
                        item.Visible = true;
                    }
                }

                catcher.QueueFree();
            }
        };
    }

    // ── Event mode ────────────────────────────────────────────────────────────────────────
    // Each bar holds the event name (EventName.spm) and the character icon
    // (CharIcon.spm); the date and route show in a small window (help-tip pieces 102-110) on
    // mouse-over, like the original.
    private const string EventNameSpm = "EventName.spm";
    private const string CharIconSpm = "CharIcon.spm";

    private void BuildAEventList(Control menu, DatTable events, int count)
    {
        DumpAEventData(events);
        List<int> shown = AEventsOfThisGame(events);
        ExtraGrid grid = AListGrid(479, "events");
        int totalRows = (shown.Count + grid.Columns - 1) / grid.Columns;
        int maxTop = Math.Max(0, totalRows - grid.Rows);
        int top = Math.Clamp(_extraPage, 0, maxTop);
        _extraPage = top;
        Control? tip = null;
        for (int i = 0; i < grid.PerPage; i++)
        {
            int slot = top * grid.Columns + i;
            if (slot >= shown.Count)
            {
                break;
            }

            int index = shown[slot];
            object[] row = events.Rows[index];
            string script = row.Length > 4 ? row[4] as string ?? "" : "";
            bool open = _system.PlayedScripts.Contains(script.ToLowerInvariant());
            Vector2 at = grid.At(i, columnFirst: false);
            int chosen = index;
            TextureRect bar = UiButton(menu, UiAnim(261), at, () =>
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
                continue;
            }

            Vector2 barSize = bar.Size == Vector2.Zero ? new Vector2(360, 35) : bar.Size;
            if (SpmImage(EventNameSpm, index) is Image name)
            {
                var picture = new TextureRect
                {
                    Texture = ImageTexture.CreateFromImage(name),
                    MouseFilter = MouseFilterEnum.Ignore,
                    Size = new Vector2(name.GetWidth(), name.GetHeight()),
                };
                // The title goes at the bar's centre plus the pattern's origin, like the engine. With
                // EventName.spm widened the image is the whole 360 px cell and the text is not at its
                // centre (S English: x≈202); centring the image pushed it about 22 px to the right.
                picture.Position = SpmOrigin(EventNameSpm, index) is Vector2 nameOrigin
                    ? bar.Position + (barSize / 2).Floor() + nameOrigin
                    : bar.Position + ((barSize - picture.Size) / 2).Floor();
                menu.AddChild(picture);
            }

            // Icon: Event.dat column 7 (65 on Benkei's route, 20 = あずみ on Azumi's).
            // Its origin is negative (-31, -34): it is anchored to the bar's bottom-left corner.
            int character = row.Length > 7 && row[7] is int c ? c : -1;
            if (character > 0 && _game?.RenderSpm(CharIconSpm, character) is var (icon, origin))
            {
                menu.AddChild(new TextureRect
                {
                    Texture = ImageTexture.CreateFromImage(icon),
                    MouseFilter = MouseFilterEnum.Ignore,
                    Size = new Vector2(icon.GetWidth(), icon.GetHeight()),
                    Position = bar.Position + AEventIconAnchor + new Vector2(origin.X, origin.Y),
                });
            }

            string date = row.Length > 1 ? row[1]?.ToString() ?? "" : "";
            string route = row[0] is int type ? _game!.EventTypeName(type) : "";
            bar.MouseEntered += () =>
            {
                tip?.QueueFree();
                tip = AEventTip(menu, bar.Position + new Vector2(10, barSize.Y - 4), date, route);
            };
            bar.MouseExited += () =>
            {
                tip?.QueueFree();
                tip = null;
            };
        }

        AddAScrollColumn(menu, top, maxTop, grid.Rows, totalRows, ReopenExtra);
        AddASoundBar(menu);
    }

    private static readonly Vector2 AEventIconAnchor = new(35, 34);

    // Original event mode like on Steam: row by row, the EventName.spm title centred on the bar, and on hover
    // the bar lights up and a small window shows the title, type and subtitle.
    private void BuildOgEventList(Control menu, DatTable events, int count)
    {
        DumpAEventData(events);
        ExtraGrid grid = ListGrid(294);
        int totalRows = (count + grid.Columns - 1) / grid.Columns;
        int maxTop = Math.Max(0, totalRows - grid.Rows);
        int top = Math.Clamp(_extraPage, 0, maxTop);
        _extraPage = top;
        Control? tip = null;
        for (int i = 0; i < grid.PerPage; i++)
        {
            int index = top * grid.Columns + i;
            if (index >= count)
            {
                break;
            }

            object[] row = events.Rows[index];
            string script = row.Length > 4 ? row[4] as string ?? "" : "";
            bool open = _system.PlayedScripts.Contains(script.ToLowerInvariant());
            Vector2 at = grid.At(i, columnFirst: false);
            int chosen = index;
            TextureRect bar = UiButton(menu, UiAnim(261), at, () =>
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
                continue;
            }

            Vector2 barSize = bar.Size == Vector2.Zero ? new Vector2(360, 35) : bar.Size;
            string title = row.Length > 1 ? row[1]?.ToString() ?? "" : "";
            if (SpmImage(EventNameSpm, index) is Image name)
            {
                var picture = new TextureRect
                {
                    Texture = ImageTexture.CreateFromImage(name),
                    MouseFilter = MouseFilterEnum.Ignore,
                    Size = new Vector2(name.GetWidth(), name.GetHeight()),
                };
                picture.Position = SpmOrigin(EventNameSpm, index) is Vector2 nameOrigin
                    ? bar.Position + (barSize / 2).Floor() + nameOrigin
                    : bar.Position + ((barSize - picture.Size) / 2).Floor();
                menu.AddChild(picture);
            }
            else
            {
                Label label = UiLabel(menu, title, at, 16, barSize);
                label.HorizontalAlignment = HorizontalAlignment.Center;
                label.VerticalAlignment = VerticalAlignment.Center;
            }

            string type = row[0] is int t ? _game!.EventTypeName(t) : "";
            string subtitle = "";
            foreach (int column in new[] { 2, 3, 5, 6 })
            {
                if (row.Length > column && row[column] is string { Length: > 0 } text && text != script)
                {
                    subtitle = text;
                    break;
                }
            }

            bar.MouseEntered += () =>
            {
                bar.SelfModulate = new Color(1.35f, 1.3f, 0.55f);
                tip?.QueueFree();
                float tipY = bar.Position.Y + barSize.Y + 96 > 560 ? bar.Position.Y - 92 : bar.Position.Y + barSize.Y - 2;
                tip = OgEventTip(menu, new Vector2(bar.Position.X + 8, tipY), title, type, subtitle);
            };
            bar.MouseExited += () =>
            {
                tip?.QueueFree();
                tip = null;
            };
        }

        AddExtraScroll(menu, top, maxTop, grid.Rows, totalRows, ReopenExtra);
    }

    private Control OgEventTip(Control menu, Vector2 at, string title, string type, string subtitle)
    {
        var size = new Vector2(340, subtitle.Length > 0 ? 90 : 62);
        var tip = new Control { Position = at, Size = size, MouseFilter = MouseFilterEnum.Ignore, ZIndex = 5 };
        menu.AddChild(tip);
        tip.AddChild(new ColorRect { Size = size, Color = new Color(0.12f, 0.12f, 0.55f), MouseFilter = MouseFilterEnum.Ignore });
        tip.AddChild(new ColorRect { Position = new Vector2(2, 2), Size = size - new Vector2(4, 4), Color = new Color(0.97f, 0.97f, 0.95f, 0.96f), MouseFilter = MouseFilterEnum.Ignore });
        void Line(string text, float y, Color colour)
        {
            var label = new Label
            {
                Text = text,
                Position = new Vector2(6, y),
                Size = new Vector2(size.X - 12, 26),
                HorizontalAlignment = HorizontalAlignment.Center,
                MouseFilter = MouseFilterEnum.Ignore,
            };
            label.AddThemeFontOverride("font", OriginalTextFont);
            label.AddThemeFontSizeOverride("font_size", 20);
            label.AddThemeColorOverride("font_color", colour);
            label.AddThemeColorOverride("font_outline_color", Colors.Black);
            label.AddThemeConstantOverride("outline_size", 4);
            tip.AddChild(label);
        }

        void Rule(float y) => tip.AddChild(new ColorRect { Position = new Vector2(6, y), Size = new Vector2(size.X - 12, 2), Color = new Color(0.1f, 0.1f, 0.1f), MouseFilter = MouseFilterEnum.Ignore });
        Line(title, 4, new Color(1f, 0.92f, 0.2f));
        Rule(31);
        Line(type, 33, Colors.White);
        if (subtitle.Length > 0)
        {
            Rule(60);
            Line(subtitle, 62, new Color(0.35f, 0.9f, 1f));
        }

        return tip;
    }

    // Event.dat can hold the events of several games (all five in the SE, every game in A Plus): only
    // the running game's are listed, i.e. those whose script is in the first mounted Script*.pac
    // (Script2 for A-2 in the SE, Script in a standalone game).
    private string _aEventTraced = "";

    private List<int> AEventsOfThisGame(DatTable events)
    {
        var all = new List<int>();
        for (int r = 0; r < events.Rows.Count; r++)
        {
            all.Add(r);
        }

        // Standalone games too: A Plus's Event.dat holds every game's events (411 rows).
        Nexas.Pac.PacArchive? own = null;
        if (_game != null)
        {
            foreach (Nexas.Pac.PacArchive archive in _game.Files.Archives)
            {
                if (archive.Name.StartsWith("Script", StringComparison.OrdinalIgnoreCase))
                {
                    own = archive;
                    break;
                }
            }
        }

        if (own == null)
        {
            return all;
        }

        var mine = all.FindAll(r =>
            events.Rows[r].Length > 4 && events.Rows[r][4] is string { Length: > 0 } script && own.TryGetEntry(script, out _));
        if (_aEventTraced != own.Name)
        {
            _aEventTraced = own.Name;
            Trace($"## events: {mine.Count} of {events.Rows.Count} belong to this game ({own.Name})");
        }

        // If the game's pac has none of them, the full list is kept.
        return mine.Count > 0 ? mine : all;
    }

    private Control AEventTip(Control menu, Vector2 at, string date, string route)
    {
        var size = new Vector2(340, 64);
        var tip = new Control { Position = at, Size = size, MouseFilter = MouseFilterEnum.Ignore, ZIndex = 5 };
        menu.AddChild(tip);
        // Nine-piece window: corners, stretched edges and centre.
        int[,] pieces = { { 102, 103, 104 }, { 105, 106, 107 }, { 108, 109, 110 } };
        float left = 10, right = 13, upper = 10, lower = 14;
        float[] xs = { 0, left, size.X - right }, ws = { left, size.X - left - right, right };
        float[] ys = { 0, upper, size.Y - lower }, hs = { upper, size.Y - upper - lower, lower };
        for (int r = 0; r < 3; r++)
        {
            for (int c = 0; c < 3; c++)
            {
                TextureRect piece = UiPicture(tip, UiAnim(pieces[r, c]), new Vector2(xs[c], ys[r]));
                piece.StretchMode = TextureRect.StretchModeEnum.Scale;
                piece.Position = new Vector2(xs[c], ys[r]);
                piece.Size = new Vector2(ws[c], hs[r]);
            }
        }

        Label TipLabel(string text, float y, Color colour)
        {
            var label = new Label
            {
                Text = text,
                Position = new Vector2(8, y),
                Size = new Vector2(size.X - 21, 24),
                HorizontalAlignment = HorizontalAlignment.Center,
                MouseFilter = MouseFilterEnum.Ignore,
            };
            label.AddThemeFontOverride("font", MessageFont);
            label.AddThemeFontSizeOverride("font_size", 19);
            label.AddThemeColorOverride("font_color", colour);
            label.AddThemeColorOverride("font_outline_color", new Color(0.12f, 0.08f, 0.02f));
            label.AddThemeConstantOverride("outline_size", 5);
            tip.AddChild(label);
            return label;
        }

        TipLabel(date, 4, new Color(1f, 0.92f, 0.2f));
        tip.AddChild(new ColorRect { Position = new Vector2(10, 31), Size = new Vector2(size.X - 23, 2), Color = new Color(0.1f, 0.08f, 0.05f), MouseFilter = MouseFilterEnum.Ignore });
        TipLabel(route, 34, Colors.White);
        return tip;
    }

    // With --trace: the event tables and the name and icon SPMs, once.
    private bool _aEventDumped;

    private void DumpAEventData(DatTable events)
    {
        if (_trace == null || _aEventDumped || _game == null)
        {
            return;
        }

        _aEventDumped = true;
        Trace($"## dump Event.dat: {events.Rows.Count} rows");
        for (int r = 0; r < events.Rows.Count && r < 40; r++)
        {
            Trace($"##   event {r}: {string.Join(" | ", events.Rows[r])}");
        }

        DatTable? types = _game.EventTypes;
        if (types != null)
        {
            for (int r = 0; r < types.Rows.Count; r++)
            {
                Trace($"##   type {r}: {string.Join(" | ", types.Rows[r])}");
            }
        }

        foreach (string file in new[] { EventNameSpm, CharIconSpm })
        {
            SpmFile? spm = _game.LoadSpm(file);
            Trace(spm == null
                ? $"## dump {file}: could not read"
                : $"## dump {file}: {spm.Animations.Count} animations; 0: \"{(spm.Animations.Count > 0 ? spm.Animations[0].Name : "")}\"");
            for (int a = 0; spm != null && a < spm.Animations.Count && a < 40; a++)
            {
                int[] p = spm.Animations[a].Frames.Count > 0 ? spm.Animations[a].Frames[0].Patterns : Array.Empty<int>();
                string box = p.Length > 0 && p[0] >= 0 && p[0] < spm.Patterns.Count
                    ? $"{spm.Patterns[p[0]].Bounds.Size.X}x{spm.Patterns[p[0]].Bounds.Size.Y} en {spm.Patterns[p[0]].Bounds.Position}"
                    : "empty";
                Trace($"##   {file} {a}: \"{spm.Animations[a].Name}\" {box}");
            }
        }
    }

    private ExtraGrid AThumbGrid(int seField)
    {
        int d = _seEngine || _a3Game ? -46 : _a2Game ? -59 : 0;
        int field = seField + 46 + d;
        var grid = new ExtraGrid(SystemInt(field, 5), SystemInt(field + 1, 4),
            new Vector2(SystemInt(field + 2, 12), SystemInt(field + 3, 64)),
            new Vector2(SystemInt(field + 4, 152), SystemInt(field + 5, 116)));
        bool sane = grid.Columns is >= 2 and <= 8 && grid.Rows is >= 1 and <= 8 &&
                    grid.Step.X is >= 146 and <= 400 && grid.Step.Y is >= 110 and <= 300;
        return sane ? grid : new ExtraGrid(5, 4, new Vector2(12, 64), new Vector2(152, 116));
    }

    private ExtraGrid AListGrid(int seField, string what)
    {
        int d = _seEngine || _a3Game ? -46 : _a2Game ? -59 : 0;
        int field = seField + 46 + d;
        var grid = new ExtraGrid(SystemInt(field, 2), SystemInt(field + 1, 13),
            new Vector2(SystemInt(field + 2, 20), SystemInt(field + 3, 45)),
            new Vector2(SystemInt(field + 4, 380), SystemInt(field + 5, 40)));
        bool sane = grid.Columns is >= 1 and <= 4 && grid.Rows is >= 4 and <= 20 &&
                    grid.Step.X is >= 100 and <= 800 && grid.Step.Y is >= 20 and <= 80;
        return sane ? grid : new ExtraGrid(2, 13, new Vector2(20, 45), new Vector2(380, 40));
    }

    private const int AMusicColumnX = 770;

    private void BuildAMusicList(Control menu, DatTable order, int count)
    {
        _aMusicNames.Clear();
        ExtraGrid grid = _originalGame ? ListGrid(282) : AMusicGrid();
        int totalRows = (count + grid.Columns - 1) / grid.Columns;
        int maxTop = Math.Max(0, totalRows - grid.Rows);
        int top = Math.Clamp(_extraPage, 0, maxTop);
        _extraPage = top;
        for (int i = 0; i < grid.PerPage; i++)
        {
            int index = top * grid.Columns + i;
            if (index >= count)
            {
                break;
            }

            int bgm = order.Rows[index][0] is int value ? value : index;
            bool open = _system.HeardBgm.Contains(bgm);
            Vector2 at = grid.At(i, columnFirst: false);
            int row = index;
            TextureRect bar = UiButton(menu, UiAnim(260), at, () =>
            {
                if (open)
                {
                    PlayMusicTrack(row);
                }
                else
                {
                    Notice("一度も聞いたことがない曲です");
                }
            });

            // Unheard tracks keep an empty bar, like the original.
            if (!open)
            {
                continue;
            }

            var name = new TextureRect { MouseFilter = MouseFilterEnum.Ignore };
            menu.AddChild(name);
            _aMusicNames.Add((name, row));
            PlaceAMusicName(name, row, bar);
        }

        AddExtraScroll(menu, top, maxTop, grid.Rows, totalRows, ReopenExtra);
    }

    // In the original, the original scroll bar (rail 26 and arrows 30/31) plus the wheel; in the A games, their column.
    private void AddExtraScroll(Control menu, int top, int maxTop, int visible, int total, Action<int> show)
    {
        if (!_originalGame)
        {
            AddAScrollColumn(menu, top, maxTop, visible, total, show);
            return;
        }

        AddOgPagedScrollBar(menu, Math.Max(total, visible + maxTop), visible, () => top, to => show(Math.Clamp(to, 0, maxTop)), live: false);
        menu.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true } wheel &&
                wheel.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown)
            {
                int next = Math.Clamp(top + (wheel.ButtonIndex == MouseButton.WheelUp ? -1 : 1), 0, maxTop);
                if (next != top)
                {
                    show(next);
                }
            }
        };
    }

    // Right-hand column like the original: up arrow (128), track (42), bar (43-45) and
    // down arrow (129). The wheel and arrows move one row.
    private void AddAScrollColumn(Control menu, int top, int maxTop, int visible, int total, Action<int> show)
    {
        UiPicture(menu, UiAnim(42), new Vector2(AMusicColumnX, 0));
        UiButton(menu, UiAnim(128), new Vector2(AMusicColumnX, 0), () => show(Math.Max(0, top - 1)));
        UiButton(menu, UiAnim(129), new Vector2(AMusicColumnX, 535), () => show(Math.Min(maxTop, top + 1)));
        if (maxTop > 0)
        {
            const float trackTop = 37, trackHeight = 496;
            float height = Math.Max(30, trackHeight * visible / Math.Max(visible, total));
            float y = trackTop + (trackHeight - height) * top / maxTop;
            // The thumb goes in a container so it can be dragged (the rail takes the mouse).
            var rail = new Control { Position = new Vector2(AMusicColumnX, trackTop), Size = new Vector2(30, trackHeight), MouseFilter = MouseFilterEnum.Stop };
            menu.AddChild(rail);
            var thumb = new Control { Position = new Vector2(AMusicColumnX, y), Size = new Vector2(30, height) };
            menu.AddChild(thumb);
            UiPicture(thumb, UiAnim(43), Vector2.Zero);
            TextureRect middle = UiPicture(thumb, UiAnim(44), new Vector2(0, 10));
            middle.StretchMode = TextureRect.StretchModeEnum.Scale;
            middle.Size = new Vector2(middle.Size.X, Math.Max(0, height - 20));
            UiPicture(thumb, UiAnim(45), new Vector2(0, height - 10));
            AttachRailDrag(rail, thumb, () => trackHeight - height, _ => { }, f =>
            {
                int to = (int)Math.Round(maxTop * f);
                if (to != top)
                {
                    show(to);
                }
                else
                {
                    thumb.Position = new Vector2(AMusicColumnX, y);
                }
            });
        }

        menu.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true } wheel &&
                wheel.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown)
            {
                int next = Math.Clamp(top + (wheel.ButtonIndex == MouseButton.WheelUp ? -1 : 1), 0, maxTop);
                if (next != top)
                {
                    show(next);
                }
            }
        };
    }

    private void PlaceAMusicName(TextureRect name, int row, TextureRect bar)
    {
        Image? image = AMusicNameImage(row, row == _musicTrack && _bgm.Playing);
        if (image == null)
        {
            return;
        }

        name.Texture = ImageTexture.CreateFromImage(image);
        name.Size = new Vector2(image.GetWidth(), image.GetHeight());
        Vector2 barSize = bar.Size == Vector2.Zero ? new Vector2(360, 32) : bar.Size;
        name.Position = bar.Position + ((barSize - name.Size) / 2).Floor();
    }

    // Track name for the row: the BGMName.spm animation with the BGM number. The playing
    // one uses the same PlayBGMName.spm animation (the red-gradient version).
    private Image? AMusicNameImage(int row, bool playing)
    {
        DatTable? order = _game?.MusicMode;
        if (order == null || row < 0 || row >= order.Rows.Count)
        {
            return null;
        }

        int bgm = order.Rows[row][0] is int value ? value : row;
        if (playing && SpmImage(PlayBgmNameSpm, bgm) is Image lit)
        {
            return lit;
        }

        return SpmImage(BgmNameSpm, bgm) ?? SpmImage(BgmNameSpm, row);
    }

    private const string PlayBgmNameSpm = "PlayBGMName.spm";

    private readonly Dictionary<string, Image?> _spmImageCache = new(StringComparer.OrdinalIgnoreCase);

    private Image? SpmImage(string file, int animation)
    {
        string key = file + ":" + animation;
        if (!_spmImageCache.TryGetValue(key, out Image? cached))
        {
            cached = RenderSpmImage(file, animation);
            _spmImageCache[key] = cached;
        }

        return cached;
    }

    private Vector2? SpmOrigin(string file, int animation)
    {
        SpmFile? spm = _game?.LoadSpm(file);
        if (spm == null || animation < 0 || animation >= spm.Animations.Count || spm.Animations[animation].Frames.Count == 0)
        {
            return null;
        }

        int[] patterns = spm.Animations[animation].Frames[0].Patterns;
        return patterns.Length > 0 && patterns[0] >= 0 && patterns[0] < spm.Patterns.Count
            ? SpmPatternArea(spm.Patterns[patterns[0]]).Position
            : null;
    }

    // The original's English patch (BGMName.spm) widens each part's destination (-160..160) but leaves the
    // pattern box at the Japanese width (-66..66); Steam draws the whole part, so the area is the union of
    // both (otherwise long titles were cut off at the sides).
    private static Rect2I SpmPatternArea(SpmFile.Pattern pattern)
    {
        Rect2I area = pattern.Bounds;
        foreach (SpmFile.Part part in pattern.Parts)
        {
            area = area.Merge(part.Destination);
        }

        return area;
    }

    private Image? RenderSpmImage(string file, int animation)
    {
        SpmFile? spm = _game?.LoadSpm(file);
        if (spm == null || animation < 0 || animation >= spm.Animations.Count || spm.Animations[animation].Frames.Count == 0)
        {
            return null;
        }

        int[] patterns = spm.Animations[animation].Frames[0].Patterns;
        if (patterns.Length == 0 || patterns[0] < 0 || patterns[0] >= spm.Patterns.Count)
        {
            return null;
        }

        SpmFile.Pattern pattern = spm.Patterns[patterns[0]];
        Rect2I area = SpmPatternArea(pattern);
        if (area == pattern.Bounds)
        {
            return _game!.RenderSpmPattern(spm, patterns[0]);
        }

        Image canvas = Image.CreateEmpty(Math.Max(area.Size.X, 1), Math.Max(area.Size.Y, 1), false, Image.Format.Rgba8);
        foreach (SpmFile.Part part in pattern.Parts)
        {
            if (part.Image >= 0 && part.Image < spm.Images.Count && _game!.LoadImage(spm.Images[part.Image]) is Image source)
            {
                canvas.BlendRect(source, part.Source, part.Destination.Position - area.Position);
            }
        }

        return canvas;
    }

    // Repaint the playing row when the track changes.
    private void RefreshAMusicNames()
    {
        foreach (var (name, row) in _aMusicNames)
        {
            if (!IsInstanceValid(name))
            {
                continue;
            }

            Image? image = AMusicNameImage(row, row == _musicTrack && _bgm.Playing);
            if (image != null)
            {
                name.Texture = ImageTexture.CreateFromImage(image);
            }
        }
    }

    // With --trace, on demand: every Interface.spm and BGMName.spm animation as
    // PNG in debug_run/ui (number, name, size and position), to rebuild the original screens.
    private bool _uiSpmsDumped;

    private void DumpUiSpms()
    {
        if (_trace == null || _uiSpmsDumped || _game == null)
        {
            return;
        }

        _uiSpmsDumped = true;
        foreach (string file in new[] { "Interface.spm", BgmNameSpm, PlayBgmNameSpm })
        {
            SpmFile? spm = _game.LoadSpm(file);
            if (spm == null)
            {
                Trace($"## dump {file}: could not read");
                continue;
            }

            string dir = ProjectSettings.GlobalizePath(DebugDir).PathJoin("ui").PathJoin(file.GetBaseName());
            try
            {
                System.IO.Directory.CreateDirectory(dir);
            }
            catch (Exception exception)
            {
                Trace($"## dump {file}: {exception.Message}");
                continue;
            }

            Trace($"## dump {file}: {spm.Animations.Count} animations, {spm.Patterns.Count} patterns -> {dir}");
            for (int a = 0; a < spm.Animations.Count; a++)
            {
                SpmFile.Animation animation = spm.Animations[a];
                var patterns = new List<int>();
                foreach (SpmFile.Frame frame in animation.Frames)
                {
                    foreach (int pattern in frame.Patterns)
                    {
                        if (pattern >= 0 && pattern < spm.Patterns.Count && !patterns.Contains(pattern))
                        {
                            patterns.Add(pattern);
                        }
                    }
                }

                var line = new List<string>();
                for (int k = 0; k < patterns.Count && k < 4; k++)
                {
                    SpmFile.Pattern p = spm.Patterns[patterns[k]];
                    line.Add($"p{patterns[k]} {p.Bounds.Size.X}x{p.Bounds.Size.Y} en ({p.Bounds.Position.X}, {p.Bounds.Position.Y})");
                    try
                    {
                        Image image = _game.RenderSpmPattern(spm, patterns[k]);
                        if (image.GetWidth() > 0 && image.GetHeight() > 0)
                        {
                            image.SavePng(System.IO.Path.Combine(dir, $"{a:000}_{k}_{SafeFileName(animation.Name)}.png"));
                        }
                    }
                    catch (Exception)
                    {
                        // a broken image must not stop the dump
                    }
                }

                Trace($"##   {file} {a}: \"{animation.Name}\" {animation.Frames.Count} frames; {string.Join("; ", line)}");
            }
        }

        DatTable? music = _game.MusicMode;
        if (music != null)
        {
            Trace($"## dump MusicMode.dat: {music.Rows.Count} rows");
            for (int r = 0; r < music.Rows.Count; r++)
            {
                Trace($"##   music {r}: {string.Join(" | ", music.Rows[r])}");
            }
        }

        DatTable? buttons = _game.Buttons;
        if (buttons != null)
        {
            Trace($"## dump button.dat: {buttons.Rows.Count} rows");
            for (int r = 0; r < buttons.Rows.Count; r++)
            {
                Trace($"##   button {r}: {string.Join(" | ", buttons.Rows[r])}");
            }
        }
    }

    private static string SafeFileName(string name)
    {
        var chars = new System.Text.StringBuilder();
        foreach (char c in name)
        {
            chars.Append(char.IsLetterOrDigit(c) || c is '-' or '_' ? c : '_');
        }

        return chars.Length == 0 ? "unnamed" : chars.ToString();
    }
}
