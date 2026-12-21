using System;
using System.Collections.Generic;
using Godot;
using MajikoiRPlus.Game;
using Nexas.Formats;

namespace MajikoiRPlus.Player;

// Fork (Majikoi R+): modo música de la serie A con las imágenes del juego. Los nombres de las
// canciones salen de BGMName.spm (system.dat 233), ya traducidos por el parche; la lista va por
// filas (1 izquierda, 2 derecha…) en la rejilla de system.dat. La pista que suena usa la segunda
// imagen de su animación si la tiene (en el original sale en rojo).
public partial class ScenePlayer
{
    private const string BgmNameSpm = "BGMName.spm";

    private readonly List<(TextureRect Name, int Row)> _aMusicNames = new();

    private bool _aMusicGridTraced;

    private bool AMusicMode => (_a1Game || SStyleGame || _originalGame) && _game?.LoadSpm(BgmNameSpm) != null;

    // Rejilla de la lista en system.dat: columnas, filas, origen x/y, paso x/y.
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
            Trace($"## modo música: rejilla {grid.Columns}x{grid.Rows} en {grid.Origin} paso {grid.Step} (campo {field}{(sane ? "" : ", no válido: valores por defecto")})");
        }

        return grid;
    }

    // Modos extra de la serie A con la disposición del original: título arriba a la izquierda,
    // pestañas arriba a la derecha, columna de desplazamiento y barra de sonido abajo (sin EXIT).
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

    // ✕ de la barra: oculta botones y lista para ver el fondo; cualquier clic los devuelve.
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

    // ── Modo eventos ──────────────────────────────────────────────────────────────────────
    // Cada barra lleva el nombre del evento (EventName.spm) y el icono del personaje
    // (CharIcon.spm); la fecha y la ruta salen en una ventanita (piezas de ayuda 102-110) al
    // pasar el ratón, como en el original.
    private const string EventNameSpm = "EventName.spm";
    private const string CharIconSpm = "CharIcon.spm";

    private void BuildAEventList(Control menu, DatTable events, int count)
    {
        DumpAEventData(events);
        List<int> shown = AEventsOfThisGame(events);
        ExtraGrid grid = AListGrid(479, "eventos");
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
                // Fork: el título va en el centro de la barra más el origen del patrón, como el motor.
                // Con EventName.spm ampliado la imagen es la celda entera (360 px) y el texto no está en
                // su centro (inglés de S: x≈202); centrar la imagen lo corría unos 22 px a la derecha.
                picture.Position = SpmOrigin(EventNameSpm, index) is Vector2 nameOrigin
                    ? bar.Position + (barSize / 2).Floor() + nameOrigin
                    : bar.Position + ((barSize - picture.Size) / 2).Floor();
                menu.AddChild(picture);
            }

            // Icono: Event.dat columna 7 (65 en la ruta de Benkei, 20 = あずみ en la de Azumi).
            // Su origen es negativo (-31, -34): se ancla a la esquina inferior izquierda de la barra.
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

    // Fork: modo eventos del original como en Steam: por filas, el título de EventName.spm centrado en la
    // barra, y al pasar el ratón la barra se ilumina y sale una ventanita con título, tipo y subtítulo.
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

    // Event.dat puede traer los eventos de varios juegos (los cinco en la SE, todos en A Plus): solo
    // van los del juego abierto, los que tienen su script en el primer Script*.pac montado (Script2 en
    // A-2 de la SE, Script en un standalone).
    private string _aEventTraced = "";

    private List<int> AEventsOfThisGame(DatTable events)
    {
        var all = new List<int>();
        for (int r = 0; r < events.Rows.Count; r++)
        {
            all.Add(r);
        }

        // También en los standalone: el Event.dat de A Plus trae los de todos los juegos (411 filas).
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
            Trace($"## eventos: {mine.Count} de {events.Rows.Count} son de este juego ({own.Name})");
        }

        // Si el pac del juego no tiene ninguno (o los tiene todos), se deja la lista completa.
        return mine.Count > 0 ? mine : all;
    }

    private Control AEventTip(Control menu, Vector2 at, string date, string route)
    {
        var size = new Vector2(340, 64);
        var tip = new Control { Position = at, Size = size, MouseFilter = MouseFilterEnum.Ignore, ZIndex = 5 };
        menu.AddChild(tip);
        // Ventana de nueve piezas: esquinas, bordes estirados y centro.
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

    // Con --trace: las tablas de eventos y las SPM de nombres e iconos, una vez.
    private bool _aEventDumped;

    private void DumpAEventData(DatTable events)
    {
        if (_trace == null || _aEventDumped || _game == null)
        {
            return;
        }

        _aEventDumped = true;
        Trace($"## volcado Event.dat: {events.Rows.Count} filas");
        for (int r = 0; r < events.Rows.Count && r < 40; r++)
        {
            Trace($"##   evento {r}: {string.Join(" | ", events.Rows[r])}");
        }

        DatTable? types = _game.EventTypes;
        if (types != null)
        {
            for (int r = 0; r < types.Rows.Count; r++)
            {
                Trace($"##   tipo {r}: {string.Join(" | ", types.Rows[r])}");
            }
        }

        foreach (string file in new[] { EventNameSpm, CharIconSpm })
        {
            SpmFile? spm = _game.LoadSpm(file);
            Trace(spm == null
                ? $"## volcado {file}: no se pudo leer"
                : $"## volcado {file}: {spm.Animations.Count} animaciones; 0: \"{(spm.Animations.Count > 0 ? spm.Animations[0].Name : "")}\"");
            for (int a = 0; spm != null && a < spm.Animations.Count && a < 40; a++)
            {
                int[] p = spm.Animations[a].Frames.Count > 0 ? spm.Animations[a].Frames[0].Patterns : Array.Empty<int>();
                string box = p.Length > 0 && p[0] >= 0 && p[0] < spm.Patterns.Count
                    ? $"{spm.Patterns[p[0]].Bounds.Size.X}x{spm.Patterns[p[0]].Bounds.Size.Y} en {spm.Patterns[p[0]].Bounds.Position}"
                    : "vacía";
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

            // Las canciones no oídas se quedan con la barra vacía, como en el original.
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

    // Fork: en el original, la barra del original (carril 26 y flechas 30/31) y la rueda; en los A, su columna.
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

    // Columna derecha como la del original: flecha arriba (128), carril (42), barra (43-45) y
    // flecha abajo (129). La rueda y las flechas mueven una fila.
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
            // Fork: el pulgar va en un contenedor para poder arrastrarlo (el carril recibe el ratón).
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

    // Nombre de la canción de la fila: la animación de BGMName.spm con el número de BGM. La que
    // suena usa la misma animación de PlayBGMName.spm (la versión con degradado rojo).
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

    // Fork: el parche inglés del original (BGMName.spm) ensancha el destino de cada pieza (-160..160) pero deja
    // el recuadro del patrón con el ancho japonés (-66..66); Steam dibuja la pieza entera, así que el área es
    // la unión de ambos (si no, los títulos largos salían recortados por los lados).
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

    // Al cambiar de pista se repinta la fila que suena.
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

    // Con --trace, la primera vez que se abre: cada animación de Interface.spm y BGMName.spm como
    // PNG en debug_run/ui (número, nombre, tamaño y posición), para rehacer la pantalla del original.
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
                Trace($"## volcado {file}: no se pudo leer");
                continue;
            }

            string dir = ProjectSettings.GlobalizePath(DebugDir).PathJoin("ui").PathJoin(file.GetBaseName());
            try
            {
                System.IO.Directory.CreateDirectory(dir);
            }
            catch (Exception exception)
            {
                Trace($"## volcado {file}: {exception.Message}");
                continue;
            }

            Trace($"## volcado {file}: {spm.Animations.Count} animaciones, {spm.Patterns.Count} patrones -> {dir}");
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
                        // una imagen rota no debe cortar el volcado
                    }
                }

                Trace($"##   {file} {a}: \"{animation.Name}\" {animation.Frames.Count} fotogramas; {string.Join("; ", line)}");
            }
        }

        DatTable? music = _game.MusicMode;
        if (music != null)
        {
            Trace($"## volcado MusicMode.dat: {music.Rows.Count} filas");
            for (int r = 0; r < music.Rows.Count; r++)
            {
                Trace($"##   música {r}: {string.Join(" | ", music.Rows[r])}");
            }
        }

        DatTable? buttons = _game.Buttons;
        if (buttons != null)
        {
            Trace($"## volcado button.dat: {buttons.Rows.Count} filas");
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

        return chars.Length == 0 ? "sin_nombre" : chars.ToString();
    }
}
