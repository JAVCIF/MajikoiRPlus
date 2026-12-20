using System;
using Godot;

namespace MajikoiRPlus.Player;

// Fork: panel de opciones rápidas (izquierda) como el original. Aparece al llevar el ratón a la
// esquina inferior izquierda. Filas 46-55 de Button.dat: modo de pantalla, modo de salto,
// velocidad del texto, transparencia, velocidad de voz, volumen general y la casilla para
// desactivar el panel. Se respeta la opción "Quick-options bar" (fila 95) y la de la barra de
// guardado rápido (fila 93).
public partial class ScenePlayer
{
    private const int RowQuickSaveBar = 93;
    private const int RowQuickConfigBar = 95;
    private const int RowVoiceSpeed = 220;
    private int _quickConfigAnimation = -2;

    private Control? _quickConfig;
    private Rect2 _quickConfigRect;
    private bool _quickConfigOpen;
    private bool _quickConfigTraced;

    private bool QuickSaveBarEnabled => ConfigValue(RowQuickSaveBar, RowQuickSaveBar) == RowQuickSaveBar;

    private bool QuickConfigEnabled => ConfigValue(RowQuickConfigBar, RowQuickConfigBar) == RowQuickConfigBar;

    private void BuildQuickConfig()
    {
        if (_originalGame)
        {
            return;
        }

        _quickConfig = new Control { MouseFilter = MouseFilterEnum.Ignore, Visible = false };
        _ui.AddChild(_quickConfig);
        RefreshQuickConfig();
        _quickConfig.Position = new Vector2(QuickConfigHiddenX, _quickConfig.Position.Y);
    }

    // Abierto, el borde visible de la imagen queda pegado al borde izquierdo de la ventana.
    private float _quickConfigOpenX;

    private float QuickConfigHiddenX => _quickConfigOpenX - (_quickConfigRect.Position.X + _quickConfigRect.Size.X) - 4;

    private void RefreshQuickConfig()
    {
        if (_quickConfig == null || !IsInstanceValid(_quickConfig))
        {
            return;
        }

        foreach (Node child in _quickConfig.GetChildren())
        {
            child.QueueFree();
        }

        if (_quickConfigAnimation == -2)
        {
            _quickConfigAnimation = FindQuickConfigBackground();
        }

        if (_quickConfigAnimation < 0)
        {
            // Sin fondo reconocible no se muestra nada (mejor que un panel roto).
            _quickConfigRect = new Rect2();
            return;
        }

        TextureRect back = UiPicture(_quickConfig, _quickConfigAnimation, Vector2.Zero);
        back.MouseFilter = MouseFilterEnum.Stop;
        _quickConfigRect = new Rect2(back.Position, back.Size);
        // Margen transparente a la izquierda de la imagen (sombra/borde): se descuenta.
        int clearLeft = 0;
        int clearBottom = 0;
        if (back.Texture?.GetImage() is Image picture && !picture.IsEmpty())
        {
            Rect2I used = picture.GetUsedRect();
            float scale = back.Size.X / Math.Max(1, picture.GetWidth());
            clearLeft = (int)Math.Round(used.Position.X * scale);
            clearBottom = (int)Math.Round((picture.GetHeight() - used.End.Y) * scale);
        }

        _quickConfigOpenX = -(back.Position.X + clearLeft);

        // Pegado a la esquina inferior izquierda: el borde visible toca el fondo de la ventana.
        float y = Screen.Y - (back.Position.Y + back.Size.Y) + clearBottom;
        _quickConfig.Position = new Vector2(_quickConfig.Position.X, y);

        if (!_quickConfigTraced)
        {
            _quickConfigTraced = true;
            var label = UiTexture(294);
            Trace($"## panel de opciones rápidas: anim {_quickConfigAnimation} {back.Position}+{back.Size}, " +
                  $"pieza 294 {(label == null ? "no existe" : label.Value.Texture.GetSize().ToString())}");
        }

        void Radio(int firstRow, int firstValue, int count, int current, Action<int> set)
        {
            for (int i = 0; i < count; i++)
            {
                object[] data = ButtonRow(firstRow + i);
                int value = firstValue + i;
                bool on = value == current;
                UiButton(_quickConfig, on ? (int)data[3] : (int)data[4], new Vector2((int)data[0], (int)data[1]), () =>
                {
                    set(value);
                    Callable.From(RefreshQuickConfig).CallDeferred();
                }, (string)data[6]);
            }
        }

        Radio(46, RowScreenMode, 3, Math.Clamp(ConfigValue(RowScreenMode, 90), 88, 90), value => SetConfig(RowScreenMode, value));
        Radio(49, RowSkipMode, 2, SkipReadOnly ? 169 : 168, value => SetConfig(RowSkipMode, value));
        Slider(_quickConfig, 51, Vector2.Zero, RowTextSpeed, 70, arrows: false);
        Slider(_quickConfig, 52, Vector2.Zero, RowWindowAlpha, 100, arrows: false);
        Slider(_quickConfig, 53, Vector2.Zero, RowVoiceSpeed, 0, arrows: false);
        Slider(_quickConfig, 54, Vector2.Zero, RowMasterVolume, 100, arrows: false);

        object[] check = ButtonRow(55);
        var at = new Vector2((int)check[0], (int)check[1]);
        // Columna 5 (294, "クイック設定・カーソル"): realce de la fila al pasar el ratón; el
        // rótulo "Disable Quick Options Bar" ya viene dibujado en el fondo.
        TextureRect cursor = UiPicture(_quickConfig, (int)check[5], at);
        cursor.Visible = false;
        // Columna 4 = casilla sin marcar (así se ve siempre); marcarla desactiva el panel, que
        // solo vuelve con "Enable" en el menú de configuración.
        UiButton(_quickConfig, (int)check[4], at, () =>
        {
            SetConfig(RowQuickConfigBar, RowQuickConfigBar + 1);
            _quickConfigOpen = false;
        }, (string)check[6]);
        if (_quickConfig.GetChild(_quickConfig.GetChildCount() - 1) is TextureRect box)
        {
            box.MouseEntered += () => cursor.Visible = true;
            box.MouseExited += () => cursor.Visible = false;
        }
    }

    // El fondo del panel no tiene número fijo conocido: se busca la animación de Interface.spm
    // del tamaño del panel del original (unos 215×270), la más cercana a sus piezas (288-294).
    // Con --trace se vuelca la lista completa a debug_run/interface_anims.txt.
    private int FindQuickConfigBackground()
    {
        if (_game?.Interface is not { } spm)
        {
            return -1;
        }

        for (int i = 0; i < spm.Animations.Count; i++)
        {
            if (spm.Animations[i].Name.Contains("クイック設定パネル"))
            {
                Trace($"## panel de opciones rápidas: fondo {i} (por nombre)");
                return i;
            }
        }

        var dump = _trace != null ? new System.Text.StringBuilder() : null;
        int best = -1;
        int bestDistance = int.MaxValue;
        for (int i = 0; i < spm.Animations.Count; i++)
        {
            var frames = _game.InterfaceAnimation(i);
            int pattern = frames.Count > 0 ? frames[0].Pattern : -1;
            if (pattern < 0 || pattern >= spm.Patterns.Count)
            {
                dump?.AppendLine($"{i}\t{spm.Animations[i].Name}\t-");
                continue;
            }

            Rect2I bounds = spm.Patterns[pattern].Bounds;
            dump?.AppendLine($"{i}\t{spm.Animations[i].Name}\tpatrón {pattern}\t{bounds.Size.X}x{bounds.Size.Y}\ten {bounds.Position.X},{bounds.Position.Y}\t{frames.Count} fotogramas");
            if (bounds.Size.X is >= 190 and <= 260 && bounds.Size.Y is >= 230 and <= 320)
            {
                int distance = Math.Abs(i - 291);
                if (distance < bestDistance)
                {
                    best = i;
                    bestDistance = distance;
                }
            }
        }

        if (dump != null)
        {
            try
            {
                string dir = ProjectSettings.GlobalizePath(DebugDir);
                System.IO.Directory.CreateDirectory(dir);
                System.IO.File.WriteAllText(System.IO.Path.Combine(dir, "interface_anims.txt"), dump.ToString());
            }
            catch (Exception exception)
            {
                Trace($"## interface_anims.txt: no se pudo escribir ({exception.Message})");
            }
        }

        Trace($"## panel de opciones rápidas: fondo candidato {best}");
        return best;
    }

    private void UpdateQuickConfig(double delta)
    {
        if (_quickConfig == null || !IsInstanceValid(_quickConfig))
        {
            return;
        }

        bool inGame = _vm != null && !IsSystemScript(_vm.ScriptName) && !_menuOpen && !_mobile;
        bool show = inGame && !_windowHidden && QuickConfigEnabled && _quickConfigRect.Size.X > 0;
        if (!show)
        {
            _quickConfig.Visible = false;
            _quickConfigOpen = false;
            _quickConfig.Position = new Vector2(QuickConfigHiddenX, _quickConfig.Position.Y);
            return;
        }

        Vector2 mouse = _stage.GetLocalMousePosition();
        var panel = new Rect2(_quickConfig.Position + _quickConfigRect.Position, _quickConfigRect.Size).Grow(6);
        bool corner = !_pad.Active && mouse.X >= 0 && mouse.X < 24 && mouse.Y > panel.Position.Y && mouse.Y < 600;
        bool inside = _quickConfigOpen && panel.HasPoint(mouse);
        bool dragging = _quickConfigOpen && Input.IsMouseButtonPressed(MouseButton.Left);
        bool open = corner || inside || dragging;
        if (open && !_quickConfigOpen)
        {
            RefreshQuickConfig();
        }

        _quickConfigOpen = open;
        float target = open ? _quickConfigOpenX : QuickConfigHiddenX;
        float x = Mathf.MoveToward(_quickConfig.Position.X, target, (float)delta * 900);
        _quickConfig.Position = new Vector2(x, _quickConfig.Position.Y);
        _quickConfig.Visible = x > QuickConfigHiddenX + 0.5f;
    }
}
