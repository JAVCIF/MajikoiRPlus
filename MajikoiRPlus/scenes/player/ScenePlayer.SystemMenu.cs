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

        ClearText(138, 304, 90, 350);
        ClearText(224, 595, 390, _a1Game ? 550 : 530);
        ClearText(245, 305, 600, 640);
        ClearText(217, 305, 640, 660);
        ClearText(224, 409, 660, 680);
        for (int row = 131; row <= 136; row++)
        {
            int y = (int)ButtonRow(row)[1];
            ClearText(115, 254, y - 10, y + 9);
            ClearText(625, 665, y - 10, y + 9);
        }

        int confirmation = (int)ButtonRow(137)[1];
        int autosave = (int)ButtonRow(161)[1];
        ClearText(110, 301, confirmation - 10, confirmation + 230);
        ClearText(132, 301, autosave - 10, autosave + 50);
        using var clean = Image.CreateFromData(image.GetWidth(), image.GetHeight(), false, Image.Format.Rgba8, pixels);
        _systemAtlas = Upscaler.Texture(clean);
        return _systemAtlas;
    }

    private bool TryBuildSystemMenu(Control page, Action refresh, out float height)
    {
        height = 0;
        if (_system.Language != LanguagePacks.English || !WindowSizeAvailable ||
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
        Caption("Screen mode", 100);
        Options(88, 100, "Fullscreen", "Win. Fullscr.", "Windowed");
        Caption("Window size", 120);
        AddWindowSizeSelector(page, 120, 199, 200, font, 11, ink,
            _a1Game ? new Color("534838") : new Color("deedff"), refresh);
        string[] display = { "Auto-load last save", "Quick-save bar", "Quick-options bar", "Newest save marker",
            "Tooltips", "Error messages", "Voice gauge", "Auto mode gauge", "Background music titles",
            _a1Game ? "Save/load notifications" : "Save notifications" };
        for (int i = 0; i < display.Length; i++)
        {
            int first = 91 + i * 2;
            int y = 140 + i * 20;
            Caption(display[i], y);
            Options(first, y, i < 3 ? "Enable" : "Yes", i < 3 ? "Disable" : "No");
        }

        Caption("Play end-game skits", 340);
        SystemOptions(page, 340, ExitSkitSetting, ExitSkitEnabled ? ExitSkitSetting : ExitSkitSetting + 1,
            new[] { "Yes", "No" }, option => ExitSkitTip(option == ExitSkitSetting),
            option => ExitSkitEnabled = option == ExitSkitSetting);
        Caption("Language", 360);
        LanguageButton(page, "English", LanguagePacks.English, new Vector2(360, 360), font);
        LanguageButton(page, "日本語", LanguagePacks.Japanese, new Vector2(440, 360));

        var controls = new Control { Position = new Vector2(0, 20), Size = atlas.GetSize(), MouseFilter = MouseFilterEnum.Ignore };
        void Check(int row, string title)
        {
            int y = (int)ButtonRow(row)[1];
            Caption(title, y + 20, 228, 750, HorizontalAlignment.Left);
            AddCheckBox(controls, row);
        }

        string[] program = { "Keep game running when window is inactive.", "Keep playing sounds when window is inactive.",
            "Keep cursor within window boundaries in fullscreen mode.", "Minimize when focus is taken away in fullscreen mode.",
            "Minimize to tray/notification area.", "Stop the screensaver.", "Improved save files.", "Fixed window size in windowed mode." };
        for (int i = 0; i < (_a1Game ? 8 : 7); i++)
        {
            Check(_a1Game ? A1PortRow(119 + i) : 111 + i, program[i]);
        }

        Caption("Cursor", 635);
        AddRadioGroup(controls, new() { 118, 119, 120, 121, 122 }, refresh);
        Caption("Scroll wheel", 670);
        Options(123, 670, "Slow", "Medium", "Fast");
        Check(126, "Hide cursor when not in use.");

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
        string[] sliders = { "Transparency", "Scanlines", "Screen", "Sprites", "Message box", "Menu" };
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

        string[] prompts = { "Saving", "Loading", "Quick-saving", "Quick-loading", "Moving save data",
            "Deleting save data", "Resetting config settings", "Returning to previous choice", "Jumping to next choice",
            "Quick jumping", "Returning to title screen", "Exiting game" };
        for (int i = 0; i < prompts.Length; i++)
        {
            int y = confirmation + 20 * i;
            Caption(prompts[i], y + 20);
            Options(137 + 2 * i, y + 20, "Confirm", "Don't confirm");
        }

        string[] saves = { "At choices", "Before loading saves", "Before overwriting saves" };
        for (int i = 0; i < saves.Length; i++)
        {
            int y = autosave + 20 * i;
            Caption(saves[i], y + 20);
            Options(161 + 2 * i, y + 20, "Yes", "No");
        }

        page.AddChild(controls);
        return true;
    }
}
