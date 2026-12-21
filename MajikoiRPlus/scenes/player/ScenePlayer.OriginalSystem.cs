using System;
using Godot;
using MajikoiRPlus.Game;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private bool TryBuildOriginalSystem(Control sheet, Action refresh, out float height)
    {
        height = 0;
        if (_system.Language == LanguagePacks.Japanese ||
            UiTexture(SystemInt(233, 68))?.Texture is not Texture2D atlas ||
            atlas.GetSize() != new Vector2(770, 690) ||
            GD.Load<Font>("res://assets/ui/poppins/Poppins-Medium.ttf") is not Font font ||
            BlankButton(186) is not Texture2D active || BlankButton(187) is not Texture2D inactive)
        {
            return false;
        }

        var page = new Control { Name = "OriginalSystem", MouseFilter = MouseFilterEnum.Ignore };
        sheet.AddChild(page);
        StyleSystemPage(page, font, active, inactive, new Color("fff8df"), new Color("112a29"), new Color("082f32"));
        int top = 0;

        void Slice(int x, int sourceY, int width, int h, int destinationX)
        {
            page.AddChild(new TextureRect
            {
                Texture = new AtlasTexture { Atlas = atlas, Region = new Rect2(x, sourceY, width, h), FilterClip = true },
                Position = new Vector2(destinationX, top),
                Size = new Vector2(width, h),
                MouseFilter = MouseFilterEnum.Ignore,
            });
        }

        void Header(int sourceY, int h)
        {
            Slice(0, sourceY, 770, h, 0);
            top += h;
        }

        void Caption(string text, int left = 10, int right = 296, HorizontalAlignment align = HorizontalAlignment.Right)
        {
            page.AddChild(new Label
            {
                Text = text,
                ThemeTypeVariation = "SystemCaption",
                HorizontalAlignment = align,
                VerticalAlignment = VerticalAlignment.Center,
                Position = new Vector2(left, top - 2),
                Size = new Vector2(right - left, 24),
                MouseFilter = MouseFilterEnum.Ignore,
            });
        }

        void Row(string text, int sourceY)
        {
            int border = sourceY switch
            {
                650 => 24,
                550 => 96,
                _ => 120,
            };
            Slice(0, sourceY, border, 20, 0);
            Slice(border + 312, sourceY, 310 - border, 20, border);
            Slice(310, sourceY, 460, 20, 310);
            Caption(text);
        }

        void Options(int first, string title, params string[] choices)
        {
            Row(title, (int)ButtonRow(first)[1] - 10);
            SystemOptions(page, top + 10, first, OgConfig(first, OriginalRadioDefault(first)), choices,
                option => (string)ButtonRow(option)[6], option => SetOgConfig(first, option));
            top += 20;
        }

        void Check(int row, string title)
        {
            int sourceY = (int)ButtonRow(row)[1] - 10;
            Slice(0, sourceY, 224, 20, 0);
            for (int x = 224; x < 588; x += 52)
            {
                Slice(588, sourceY, 52, 20, x);
            }
            Slice(588, sourceY, 182, 20, 588);
            Caption(title, 228, 690, HorizontalAlignment.Left);
            OriginalCheckBox(page, row, new Vector2(140, top + 10), (string)ButtonRow(row)[6]);
            top += 20;
        }

        Header(0, 90);
        Options(68, L("Screen mode"), L("Fullscreen"), L("Virt. Fullscr."), L("Window"));
        if (WindowSizeAvailable)
        {
            Row(L("Window size"), 90);
            AddWindowSizeSelector(page, top + 10, 186, 187, font, 11,
                new Color("082f32"), new Color("c2ede6"), refresh);
            top += 20;
        }

        // Fork: estilo del original (Clásico = 1 a 1 Steam, Moderno = mejoras del launcher).
        if (!DramaCdConfig)
        {
            bool spanishStyle = _system.Language == LanguagePacks.Spanish;
            Row(spanishStyle ? "Estilo" : "Display style", 90);
            SystemOptions(page, top + 10, 0, OgClassic ? 0 : 1,
                spanishStyle ? new[] { "Clásico", "Moderno" } : new[] { "Classic", "Modern" },
                option => option == 0
                    ? (spanishStyle ? "Igual que la versión de Steam" : "Exactly like the Steam release")
                    : (spanishStyle ? "Con las mejoras del launcher (nombres, tamaño de texto…)" : "With the launcher's improvements (names, text size…)"),
                option =>
                {
                    if ((option == 0) == OgClassic)
                    {
                        return;
                    }

                    _system.Config[ConfigOgStyle] = option == 0 ? 1 : 0;
                    MarkSystemDirty();
                    ApplyTextSize();
                    Callable.From(refresh).CallDeferred();
                });
            top += 20;
        }

        Options(71, L("Mouse cursor"), L("TYPE 1"), L("TYPE 2"), L("System"));
        Options(74, L("Quicksave"), L("Use"), L("Don't use"));
        Options(78, L("Help"), L("Show"), L("Don't show"));
        Options(80, L("Information messages"), L("Show"), L("Don't show"));
        Options(82, L("BGM names"), L("Show"), L("Don't show"));
        if (LanguagePacks.HasSpanish)
        {
            bool spanish = _system.Language == LanguagePacks.Spanish;
            string[] codes = { LanguagePacks.English, LanguagePacks.Spanish };
            Row(L("Language"), (int)ButtonRow(82)[1] - 10);
            SystemOptions(page, top + 10, 0, spanish ? 1 : 0, new[] { "English", "Español" },
                option => option == 1 ? "Jugar en español" : "Play in English",
                option => Callable.From(() => SwitchLanguage(codes[option])).CallDeferred());
            top += 20;
        }
        Check(84, L("Keep game running when window is inactive"));
        Check(85, L("Keep playing sounds when window is inactive"));
        Header(250, 40);
        string[] effects = { L("Screen"), L("Sprites"), L("Window"), L("Menu") };
        for (int i = 0; i < effects.Length; i++)
        {
            int sourceY = 290 + i * 20;
            Slice(0, sourceY, 140, 20, 0);
            for (int x = 140; x < 252; x += 26)
            {
                Slice(114, sourceY, Math.Min(26, 252 - x), 20, x);
            }
            Slice(252, sourceY, 366, 20, 252);
            Slice(124, sourceY, 16, 20, 618);
            Slice(114, sourceY, 24, 20, 634);
            Slice(658, sourceY, 112, 20, 658);
            Caption(effects[i], 8, 200);
            Caption(L("Slow"), 205, 251, HorizontalAlignment.Center);
            Caption(L("Fast"), 618, _system.Language == LanguagePacks.Spanish ? 712 : 660, HorizontalAlignment.Center);
            OriginalSlider(page, 92 + i, new Vector2(258, top + 10), 354);
            top += 20;
        }

        Header(370, 40);
        foreach (var (row, title) in new[] {
            (96, L("Save")), (98, L("Load")), (100, L("Quicksave")), (102, L("Quickload")),
            (104, L("Move savedata")), (106, L("Delete savedata")), (112, L("Skip to next choice")),
            (110, L("Return to previous choice")), (114, L("Return to title")), (116, L("End game")) })
        {
            Options(row, title, L("Confirm"), L("Don't confirm"));
        }

        Header(610, 40);
        Options(118, L("Show short skit when closing game"), L("Use"), L("Don't use"));
        Header(670, 20);
        height = top;
        page.Size = new Vector2(770, height);
        return true;
    }

    private float AddOriginalLanguageStrip(Control sheet, float y)
    {
        if (GameData.DramaCdNumber(_gameDirectory) > 0 || !LanguagePacks.HasSpanish ||
            GD.Load<Font>("res://assets/ui/poppins/Poppins-Medium.ttf") is not Font font ||
            BlankButton(186) is not Texture2D active || BlankButton(187) is not Texture2D inactive)
        {
            return 0;
        }

        const float height = 36;
        bool spanish = _system.Language == LanguagePacks.Spanish;
        var strip = new Control { Name = "OriginalLanguage", Position = new Vector2(0, y), Size = new Vector2(770, height), MouseFilter = MouseFilterEnum.Ignore };
        sheet.AddChild(strip);
        StyleSystemPage(strip, font, active, inactive, new Color("fff8df"), new Color("112a29"), new Color("082f32"));
        strip.AddChild(new ColorRect { Size = strip.Size, Color = new Color("0d3a3c"), MouseFilter = MouseFilterEnum.Ignore });
        strip.AddChild(new ColorRect { Position = new Vector2(0, height - 2), Size = new Vector2(770, 2), Color = new Color("c2ede6"), MouseFilter = MouseFilterEnum.Ignore });
        strip.AddChild(new Label
        {
            Text = spanish ? "Idioma" : "Language",
            ThemeTypeVariation = "SystemCaption",
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center,
            Position = new Vector2(10, 0),
            Size = new Vector2(286, height),
            MouseFilter = MouseFilterEnum.Ignore,
        });
        string[] codes = { LanguagePacks.English, LanguagePacks.Spanish };
        SystemOptions(strip, (int)(height / 2), 0, spanish ? 1 : 0, new[] { "English", "Español" },
            option => option == 1 ? "Jugar en español" : "Play in English",
            option => Callable.From(() => SwitchLanguage(codes[option])).CallDeferred());
        return height;
    }
}
