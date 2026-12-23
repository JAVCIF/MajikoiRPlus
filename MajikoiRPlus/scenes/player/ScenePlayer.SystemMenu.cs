using System.Collections.Generic;
using System;
using Godot;
using MajikoiRPlus.Game;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private static void StyleSystemPage(Control page, Font font, Texture2D active, Texture2D inactive,
        Color caption, Color outline, Color ink)
    {
        var theme = new Theme { DefaultFont = font, DefaultFontSize = 15 };
        theme.SetTypeVariation("SystemCaption", "Label");
        theme.SetColor("font_color", "SystemCaption", caption);
        theme.SetColor("font_outline_color", "SystemCaption", outline);
        theme.SetConstant("outline_size", "SystemCaption", 3);
        theme.SetFontSize("font_size", "Label", 11);
        theme.SetFontSize("font_size", "SystemCaption", 15);
        var normal = new StyleBoxTexture { Texture = inactive, TextureMarginLeft = 8, TextureMarginRight = 8 };
        var pressed = new StyleBoxTexture { Texture = active, TextureMarginLeft = 8, TextureMarginRight = 8 };
        theme.SetStylebox("normal", "Button", normal);
        theme.SetStylebox("pressed", "Button", pressed);
        theme.SetStylebox("hover", "Button", new StyleBoxTexture { Texture = inactive, TextureMarginLeft = 8, TextureMarginRight = 8, ModulateColor = new Color(1.4f, 1.4f, 1.4f) });
        theme.SetStylebox("hover_pressed", "Button", pressed);
        theme.SetStylebox("disabled", "Button", normal);
        theme.SetColor("font_color", "Label", ink);
        AddTooltipTheme(theme, font);
        page.Theme = theme;
    }

    private static void SystemOptions(Control page, int centre, int first, int selected, string[] choices,
        Func<int, string> tooltip, Action<int> select)
    {
        float left = WindowSizeLeft;
        var group = new ButtonGroup();

        for (int i = 0; i < choices.Length; i++)
        {
            int option = first + i;

            float width = Math.Max(78, page.Theme.DefaultFont.GetStringSize(choices[i], fontSize: 11).X + 10);
            var button = new Button
            {
                Name = $"Option{option}",
                TooltipText = tooltip(option),
                ToggleMode = true,
                ButtonGroup = group,
                ButtonPressed = option == selected,
                Position = new Vector2(left, centre - 9),
                Size = new Vector2(width, 18),
                FocusMode = FocusModeEnum.None,
                MouseFilter = MouseFilterEnum.Pass,
            };
            button.AddChild(new Label
            {
                Size = button.Size,
                ClipText = true,
                Text = choices[i],
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Position = new Vector2(0, -2),
                MouseFilter = MouseFilterEnum.Ignore,
            });
            button.Pressed += () => select(option);
            page.AddChild(button);
            left += width + 2;
        }
    }

    private static readonly Dictionary<string, string> SpanishSystemText = new()
    {
        ["Screen mode"] = "Visualización",
        ["Fullscreen"] = "P. Completa",
        ["Win. Fullscr."] = "Ven. Completa",
        ["Windowed"] = "Ventana",
        ["Window size"] = "Tamaño",
        ["Auto-load last save"] = "Cargar último guardado",
        ["Quick-save bar"] = "Menú de guardado rápido",
        ["Quick-options bar"] = "Panel de opciones rápidas",
        ["Newest save marker"] = "Indicador de guardado reciente",
        ["Tooltips"] = "Descripción emergente",
        ["Error messages"] = "Mensajes de error",
        ["Voice gauge"] = "Medidor de diálogos",
        ["Auto mode gauge"] = "Medidor para Modo Automático",
        ["Background music titles"] = "Títulos musicales de fondo",
        ["Save/load notifications"] = "Notificaciones para guardar/cargar",
        ["Save notifications"] = "Notificaciones de guardado",
        ["Enable"] = "Activar",
        ["Disable"] = "Desactivar",
        ["Yes"] = "Sí",
        ["No"] = "No",
        ["Play end-game skits"] = "Sketches al finalizar partida",
        ["Play a character skit when exiting the game."] = "Muestra un sketch de un personaje al salir del juego.",
        ["Keep game running when window is inactive."] = "Mantener el juego activo cuando la ventana esté inactiva.",
        ["Keep playing sounds when window is inactive."] = "Continuar reproduciendo sonidos cuando la ventana está inactiva.",
        ["Keep cursor within window boundaries in fullscreen mode."] = "Mantener el cursor en la ventana en pantalla completa.",
        ["Minimize when focus is taken away in fullscreen mode."] = "Minimizar al perder el foco en pantalla completa.",
        ["Minimize to tray/notification area."] = "Minimizar ventana al área de notificaciones/widgets.",
        ["Stop the screensaver."] = "Suspender el protector de pantalla.",
        ["Improved save files."] = "Archivos de guardado mejorados.",
        ["Fixed window size in windowed mode."] = "Tamaño de ventana fijo en modo ventana.",
        ["Cursor"] = "Cursor",
        ["Scroll wheel"] = "Rueda del ratón",
        ["Slow"] = "Lento",
        ["Medium"] = "Medio",
        ["Fast"] = "Rápido",
        ["Hide cursor when not in use."] = "Ocultar el cursor cuando no se use.",
        ["Transparency"] = "Transparencia",
        ["Scanlines"] = "Líneas de escaneo",
        ["Screen"] = "Pantalla",
        ["Sprites"] = "Sprites",
        ["Message box"] = "Cuadro de texto",
        ["Menu"] = "Menú",
        ["Saving"] = "Guardar",
        ["Loading"] = "Cargar",
        ["Quick-saving"] = "Guardado rápido",
        ["Quick-loading"] = "Carga rápida",
        ["Moving save data"] = "Mover datos de guardado",
        ["Deleting save data"] = "Borrar datos de guardado",
        ["Resetting config settings"] = "Restablecer configuración",
        ["Returning to previous choice"] = "Volver a la elección anterior",
        ["Jumping to next choice"] = "Saltar a la siguiente elección",
        ["Quick jumping"] = "Salto rápido",
        ["Returning to title screen"] = "Volver a la pantalla de título",
        ["Exiting game"] = "Salir del juego",
        ["Confirm"] = "Confirmar",
        ["Don't confirm"] = "No confirmar",
        ["At choices"] = "En las elecciones",
        ["Before loading saves"] = "Antes de cargar partidas",
        ["Before overwriting saves"] = "Antes de sobrescribir partidas",
        ["Language"] = "Idioma",
        ["Virt. Fullscr."] = "Pant. Virtual",
        ["Window"] = "Ventana",
        ["Mouse cursor"] = "Cursor del ratón",
        ["TYPE 1"] = "TIPO 1",
        ["TYPE 2"] = "TIPO 2",
        ["System"] = "Sistema",
        ["Quicksave"] = "Guardado rápido",
        ["Use"] = "Usar",
        ["Don't use"] = "No usar",
        ["Help"] = "Ayuda",
        ["Show"] = "Mostrar",
        ["Don't show"] = "No mostrar",
        ["Information messages"] = "Mensajes informativos",
        ["BGM names"] = "Nombres de la música",
        ["Keep game running when window is inactive"] = "Mantener el juego activo con la ventana inactiva",
        ["Keep playing sounds when window is inactive"] = "Seguir reproduciendo sonidos con la ventana inactiva",
        ["Save"] = "Guardar",
        ["Load"] = "Cargar",
        ["Quickload"] = "Carga rápida",
        ["Move savedata"] = "Mover datos de guardado",
        ["Delete savedata"] = "Borrar datos de guardado",
        ["Skip to next choice"] = "Saltar a la siguiente elección",
        ["Return to previous choice"] = "Volver a la elección anterior",
        ["Return to title"] = "Volver al título",
        ["End game"] = "Salir del juego",
        ["Show short skit when closing game"] = "Mostrar un sketch al cerrar el juego",
    };

    private string L(string english) => _system.Language == LanguagePacks.Spanish && SpanishSystemText.TryGetValue(english, out string? spanish) ? spanish : english;

    private Texture2D? _systemAtlas;

    private Texture2D? SystemAtlas()
    {
        if (_systemAtlas != null)
        {
            return _systemAtlas;
        }

        var frames = _game?.InterfaceAnimation(84);
        if (frames == null || frames.Count == 0 ||
            _game?.InterfacePattern(frames[0].Pattern)?.Image is not Image image ||
            image.GetSize() != new Vector2I(770, _a1Game ? 1300 : 1400) ||
            image.GetFormat() != Image.Format.Rgba8)
        {
            return null;
        }

        byte[] pixels = image.GetData();
        int stride = image.GetWidth() * 4;
        int paperAlpha = _a1Game ? 217 : 204;

        void ClearText(int left, int right, int top, int bottom)
        {
            for (int y = Math.Max(0, top); y < Math.Min(bottom, image.GetHeight()); y++)
            {
                int line = stride * y;
                int a = line + (left - 1) * 4;
                int b = line + right * 4;
                for (int x = left; x < right; x++)
                {
                    int i = line + x * 4;
                    if (pixels[i + 3] <= paperAlpha)
                    {
                        continue;
                    }

                    for (int c = 0; c < 4; c++)
                    {
                        pixels[i + c] = (byte)((pixels[a + c] * (right - x) + pixels[b + c] * (x - left + 1)) / (right - left + 1));
                    }
                }
            }
        }

        int wide = _sparkGame || _system.Language == LanguagePacks.Spanish ? 1 : 0;
        ClearText(wide == 1 ? 60 : 138, 304, 90, 350);
        ClearText(224, wide == 1 ? 760 : 595, 390, _a1Game ? 550 : 530);
        ClearText(wide == 1 ? 150 : 245, wide == 1 ? 318 : 305, 600, 640);
        ClearText(wide == 1 ? 150 : 217, wide == 1 ? 318 : 305, 640, 660);
        ClearText(wide == 1 ? 160 : 224, wide == 1 ? 700 : 409, 660, 680);
        for (int row = 131; row <= 136; row++)
        {
            int y = (int)ButtonRow(row)[1];
            ClearText(wide == 1 ? 40 : 115, 254, y - 10, y + 9);
            ClearText(625, 665, y - 10, y + 9);
        }

        int confirmation = (int)ButtonRow(137)[1];
        int autosave = (int)ButtonRow(161)[1];
        ClearText(wide == 1 ? 40 : 110, 301, confirmation - 10, confirmation + 230);
        ClearText(wide == 1 ? 40 : 132, 301, autosave - 10, autosave + 50);
        using var clean = Image.CreateFromData(image.GetWidth(), image.GetHeight(), false, Image.Format.Rgba8, pixels);
        _systemAtlas = Upscaler.Texture(clean);
        return _systemAtlas;
    }

    private bool TryBuildSystemMenu(Control page, Action refresh, out float height)
    {
        height = 0;
        if (_system.Language is not (LanguagePacks.English or LanguagePacks.Spanish) || !WindowSizeAvailable ||
            SystemAtlas() is not Texture2D atlas ||
            GD.Load<Font>("res://assets/ui/poppins/Poppins-Medium.ttf") is not Font font ||
            BlankButton(199) is not Texture2D active || BlankButton(200) is not Texture2D inactive)
        {
            return false;
        }

        height = atlas.GetHeight() + 20;
        page.Size = new Vector2(770, height);
        var ink = _a1Game ? new Color("241d16") : Colors.White;
        var outline = _a1Game ? new Color("fffdf4") : new Color("193368");
        StyleSystemPage(page, font, active, inactive, ink, outline, ink);

        void Section(int start, int end, int offset = 20)
        {
            page.AddChild(new TextureRect
            {
                Texture = new AtlasTexture { Atlas = atlas, Region = new Rect2(0, start, 770, end - start), FilterClip = true },
                Position = new Vector2(0, start + offset),
                Size = new Vector2(770, end - start),
                MouseFilter = MouseFilterEnum.Ignore,
            });
        }

        void Caption(string text, int y, int left = 8, int right = 296, HorizontalAlignment align = HorizontalAlignment.Right)
        {
            page.AddChild(new Label
            {
                Text = text,
                ThemeTypeVariation = "SystemCaption",
                Position = new Vector2(left, y - 12),
                Size = new Vector2(right - left, 24),
                HorizontalAlignment = align,
                VerticalAlignment = VerticalAlignment.Center,
                MouseFilter = MouseFilterEnum.Ignore,
            });
        }

        void Options(int first, int y, params string[] choices)
        {
            int selected = first == RowScreenMode ? ConfigValue(first, 90) : RadioValue(first);
            SystemOptions(page, y, first, selected >= first && selected < first + choices.Length ? selected : first,
                choices, option => (string)ButtonRow(option)[6], option => SetConfig(first, option));
        }

        int insert = _a1Game ? 350 : 110;
        Section(0, insert, 0);
        if (_a1Game)
        {
            Section(insert - 20, insert);
        }
        else
        {
            Section(insert, insert + 20, 0);
        }
        Section(insert, atlas.GetHeight());
        Caption(L("Screen mode"), 100);
        Options(88, 100, L("Fullscreen"), L("Win. Fullscr."), L("Windowed"));
        Caption(L("Window size"), 120);
        AddWindowSizeSelector(page, 120, 199, 200, font, 11, ink,
            _a1Game ? new Color("534838") : new Color("deedff"), refresh);
        string[] display = { L("Auto-load last save"), L("Quick-save bar"), L("Quick-options bar"), L("Newest save marker"),
            L("Tooltips"), L("Error messages"), L("Voice gauge"), L("Auto mode gauge"), L("Background music titles"),
            _a1Game ? L("Save/load notifications") : L("Save notifications") };
        for (int i = 0; i < display.Length; i++)
        {
            int first = 91 + i * 2;
            int y = 140 + i * 20;
            Caption(display[i], y);
            Options(first, y, i < 3 ? L("Enable") : L("Yes"), i < 3 ? L("Disable") : L("No"));
        }

        Caption(L("Play end-game skits"), 340);
        SystemOptions(page, 340, ExitSkitSetting, ExitSkitEnabled ? ExitSkitSetting : ExitSkitSetting + 1,
            new[] { L("Yes"), L("No") }, option => ExitSkitTip(option == ExitSkitSetting),
            option => ExitSkitEnabled = option == ExitSkitSetting);
        Caption(L("Language"), 360);
        LanguageButton(page, "English", LanguagePacks.English, new Vector2(360, 360), font);
        LanguageButton(page, "日本語", LanguagePacks.Japanese, new Vector2(440, 360));
        if (LanguagePacks.SpanishFor(_gameDirectory)) LanguageButton(page, "Español", LanguagePacks.Spanish, new Vector2(520, 360), font);

        var controls = new Control { Position = new Vector2(0, 20), Size = atlas.GetSize(), MouseFilter = MouseFilterEnum.Ignore };
        void Check(int row, string title)
        {
            int y = (int)ButtonRow(row)[1];
            Caption(title, y + 20, 228, 750, HorizontalAlignment.Left);
            AddCheckBox(controls, row);
        }

        string[] program = { L("Keep game running when window is inactive."), L("Keep playing sounds when window is inactive."),
            L("Keep cursor within window boundaries in fullscreen mode."), L("Minimize when focus is taken away in fullscreen mode."),
            L("Minimize to tray/notification area."), L("Stop the screensaver."), L("Improved save files."), L("Fixed window size in windowed mode.") };
        for (int i = 0; i < (_a1Game ? 8 : 7); i++)
        {
            Check(_a1Game ? A1PortRow(119 + i) : 111 + i, program[i]);
        }

        Caption(L("Cursor"), 635);
        AddRadioGroup(controls, new() { 118, 119, 120, 121, 122 }, refresh);
        Caption(L("Scroll wheel"), 670);
        Options(123, 670, L("Slow"), L("Medium"), L("Fast"));
        Check(126, L("Hide cursor when not in use."));

        int confirmation = (int)ButtonRow(137)[1];
        int autosave = (int)ButtonRow(161)[1];
        object[] reset = ButtonRow(130);
        UiButton(controls, (int)reset[3], new Vector2((int)reset[0], (int)reset[1]), () =>
        {
            for (int row = 127; row <= 129; row++)
            {
                _system.Config.Remove(row);
            }
            MarkSystemDirty();
            ApplyConfig();
            refresh();
        }, (string)reset[6]);
        string[] sliders = { L("Transparency"), L("Scanlines"), L("Screen"), L("Sprites"), L("Message box"), L("Menu") };
        for (int row = 127; row <= 136; row++)
        {
            if (row == 130)
            {
                continue;
            }

            Slider(controls, row, Vector2.Zero, row, ColorSliderDefault(row) ?? 100);
            if (row >= 131)
            {
                int y = (int)ButtonRow(row)[1];
                Caption(sliders[row - 131], y + 20, 8, 205);
            }
        }

        string[] prompts = { L("Saving"), L("Loading"), L("Quick-saving"), L("Quick-loading"), L("Moving save data"),
            L("Deleting save data"), L("Resetting config settings"), L("Returning to previous choice"), L("Jumping to next choice"),
            L("Quick jumping"), L("Returning to title screen"), L("Exiting game") };
        for (int i = 0; i < prompts.Length; i++)
        {
            int y = confirmation + 20 * i;
            Caption(prompts[i], y + 20);
            Options(137 + 2 * i, y + 20, L("Confirm"), L("Don't confirm"));
        }

        string[] saves = { L("At choices"), L("Before loading saves"), L("Before overwriting saves") };
        for (int i = 0; i < saves.Length; i++)
        {
            int y = autosave + 20 * i;
            Caption(saves[i], y + 20);
            Options(161 + 2 * i, y + 20, L("Yes"), L("No"));
        }

        page.AddChild(controls);
        return true;
    }
}
