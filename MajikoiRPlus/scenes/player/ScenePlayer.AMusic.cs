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

    private bool AMusicMode => _a1Game && !_originalGame && _game?.LoadSpm(BgmNameSpm) != null;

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

        Trace($"## modo música: rejilla {grid.Columns}x{grid.Rows} en {grid.Origin} paso {grid.Step} (campo {field}{(sane ? "" : ", no válido: valores por defecto")})");
        return grid;
    }

    private void BuildAMusicList(Control menu, DatTable order, int count)
    {
        DumpUiSpms();
        _aMusicNames.Clear();
        ExtraGrid grid = AMusicGrid();
        int perPage = grid.PerPage;
        int pages = (count + perPage - 1) / perPage;
        for (int i = 0; i < perPage; i++)
        {
            int index = _extraPage * perPage + i;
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

        PageButtons(menu, pages, ReopenExtra);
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

    // Nombre de la canción de la fila: la animación de BGMName.spm con el número de BGM, y si no
    // existe, la de la fila. Con "sonando", la segunda imagen de la animación si la hay.
    private Image? AMusicNameImage(int row, bool playing)
    {
        DatTable? order = _game?.MusicMode;
        SpmFile? spm = _game?.LoadSpm(BgmNameSpm);
        if (order == null || spm == null || row < 0 || row >= order.Rows.Count)
        {
            return null;
        }

        int bgm = order.Rows[row][0] is int value ? value : row;
        int animation = bgm >= 0 && bgm < spm.Animations.Count ? bgm : row < spm.Animations.Count ? row : -1;
        if (animation < 0 || spm.Animations[animation].Frames.Count == 0)
        {
            return null;
        }

        var patterns = new List<int>();
        foreach (SpmFile.Frame frame in spm.Animations[animation].Frames)
        {
            foreach (int pattern in frame.Patterns)
            {
                if (pattern >= 0 && pattern < spm.Patterns.Count && !patterns.Contains(pattern))
                {
                    patterns.Add(pattern);
                }
            }
        }

        if (patterns.Count == 0)
        {
            return null;
        }

        int chosen = playing && patterns.Count > 1 ? patterns[1] : patterns[0];
        Image image = _game!.RenderSpmPattern(spm, chosen);
        if (playing && patterns.Count == 1)
        {
            // Sin imagen propia para "sonando": se tiñe de rojo como en el original.
            image = (Image)image.Duplicate();
            for (int y = 0; y < image.GetHeight(); y++)
            {
                for (int x = 0; x < image.GetWidth(); x++)
                {
                    Color c = image.GetPixel(x, y);
                    image.SetPixel(x, y, new Color(c.R * 0.85f + 0.15f, c.G * 0.25f, c.B * 0.35f, c.A));
                }
            }
        }

        return image;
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
        foreach (string file in new[] { "Interface.spm", BgmNameSpm })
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
