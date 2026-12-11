using System;
using System.Text.Json;
using Godot;
using MajiRemake.Game;

namespace MajiRemake.Player;

// Language: the game ships in Japanese; English comes from the translation archives shipped in
// res://lang/en (see LanguagePacks). Chosen on first launch, changeable from Config (System tab).
public partial class ScenePlayer
{
    /// <summary>First launch: a plain two-button screen, before any game data is mounted.</summary>
    private void ShowLanguagePicker()
    {
        var picker = new Control { Size = Screen, MouseFilter = MouseFilterEnum.Stop, ZIndex = 4000 };
        _stage.AddChild(picker);
        picker.AddChild(new ColorRect { Size = Screen, Color = new Color(0.03f, 0.06f, 0.14f), MouseFilter = MouseFilterEnum.Ignore });

        var title = new Label
        {
            Text = "Select language\n言語を選択してください",
            HorizontalAlignment = HorizontalAlignment.Center,
            Position = new Vector2(0, 150),
            Size = new Vector2(800, 80),
            MouseFilter = MouseFilterEnum.Ignore,
        };
        title.AddThemeFontOverride("font", _font);
        title.AddThemeFontSizeOverride("font_size", 26);
        picker.AddChild(title);

        PickerButton(picker, "English", new Vector2(130, 290), () => ChooseFirstLanguage(picker, LanguagePacks.English));
        PickerButton(picker, "日本語", new Vector2(430, 290), () => ChooseFirstLanguage(picker, LanguagePacks.Japanese));

        var note = new Label
        {
            Text = "You can change this later in Config → System.\n後からコンフィグ（システム）で変更できます。",
            HorizontalAlignment = HorizontalAlignment.Center,
            Position = new Vector2(0, 430),
            Size = new Vector2(800, 50),
            MouseFilter = MouseFilterEnum.Ignore,
            Modulate = new Color(1, 1, 1, 0.6f),
        };
        note.AddThemeFontOverride("font", _font);
        note.AddThemeFontSizeOverride("font_size", 14);
        picker.AddChild(note);
    }

    private void PickerButton(Control parent, string text, Vector2 position, Action onPress)
    {
        var button = new Button { Text = text, Position = position, Size = new Vector2(240, 80), FocusMode = FocusModeEnum.None };
        button.AddThemeFontOverride("font", _font);
        button.AddThemeFontSizeOverride("font_size", 28);
        var normal = new StyleBoxFlat
        {
            BgColor = new Color(0.12f, 0.28f, 0.55f),
            BorderColor = new Color(0.75f, 0.85f, 1f),
            CornerRadiusTopLeft = 8,
            CornerRadiusTopRight = 8,
            CornerRadiusBottomLeft = 8,
            CornerRadiusBottomRight = 8,
        };
        normal.SetBorderWidthAll(2);
        var hover = (StyleBoxFlat)normal.Duplicate();
        hover.BgColor = new Color(0.2f, 0.4f, 0.75f);
        button.AddThemeStyleboxOverride("normal", normal);
        button.AddThemeStyleboxOverride("hover", hover);
        button.AddThemeStyleboxOverride("pressed", hover);
        button.Pressed += onPress;
        parent.AddChild(button);
    }

    private void ChooseFirstLanguage(Control picker, string language)
    {
        _system.Language = language;
        SaveSystemData();
        picker.QueueFree();
        StartGame();
    }

    /// <summary>
    /// Changes language while playing: remembers where the story is (or that it was at the
    /// title), then restarts the player scene so every picture and table is mounted afresh.
    /// The scripts' code is identical in both languages, so the saved position carries over.
    /// </summary>
    private void SwitchLanguage(string language)
    {
        if (_system.Language == language)
        {
            return;
        }

        string resume = "title";
        if (_vm != null && !IsSystemScript(_vm.ScriptName) && CanSave)
        {
            resume = JsonSerializer.Serialize(CaptureSave());
        }

        using (var file = FileAccess.Open(ResumeFile, FileAccess.ModeFlags.Write))
        {
            file?.StoreString(resume);
        }

        _system.Language = language;
        SaveSystemData();
        StopMovie();
        GetTree().ReloadCurrentScene();
    }

    // --- Config row -----------------------------------------------------------------------
    //
    // The System tab's Display section ends with "Play end-game skits" (row 309-329); the
    // 20-pixel band under it (329-349) is empty in both the English and Japanese art, so the
    // Language row goes there, drawn like its neighbours: label right-aligned at x 295 (white
    // with a navy edge in the English art, navy with a white edge in the Japanese), the row
    // line, and two radio buttons at x 360 / 440 made from the config button art.

    private const float LanguageRowY = 340;
    private const string LanguageRowArt = "res://assets/ui/config_language_en.png";
    private const string LanguageRowArtJa = "res://assets/ui/config_language_ja.png";

    private void AddLanguageRow(Control page)
    {
        bool japanese = _system.Language == LanguagePacks.Japanese;
        string art = japanese ? LanguageRowArtJa : LanguageRowArt;
        if (ResourceLoader.Exists(art))
        {
            // English: the label is put together from the config art's own letters (L from
            // "Load", a/n/g/e from "Change", u from "Menu" on the Keys page) with the row line
            // copied from the line above, so it matches the other labels exactly.
            // Japanese: 言 and 語 are not in the art, so they are drawn in its style (thin navy
            // strokes shaded blue on a white edge, 13 px) and saved as a picture the same way.
            page.AddChild(new TextureRect
            {
                Texture = GD.Load<Texture2D>(art),
                Position = new Vector2(0, LanguageRowY - 12),
                MouseFilter = MouseFilterEnum.Ignore,
            });
            LanguageButton(page, "English", LanguagePacks.English, new Vector2(360, LanguageRowY));
            LanguageButton(page, "日本語", LanguagePacks.Japanese, new Vector2(440, LanguageRowY));
            return;
        }

        page.AddChild(new ColorRect
        {
            Position = new Vector2(109, LanguageRowY + 9),
            Size = new Vector2(617, 1),
            Color = new Color(1, 1, 1, 0.38f),
            MouseFilter = MouseFilterEnum.Ignore,
        });

        var navy = new Color(29 / 255f, 49 / 255f, 92 / 255f);
        var label = new Label
        {
            Text = japanese ? "言語" : "Language",
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center,
            Position = new Vector2(96, LanguageRowY - 11),
            Size = new Vector2(201, 20),
            MouseFilter = MouseFilterEnum.Ignore,
        };
        // Matched to the art: English labels are a semibold humanist sans about 16 px, white
        // with a 2 px navy edge; Japanese labels a bold gothic about 13 px, navy with white.
        label.AddThemeFontOverride("font", japanese ? JapaneseUiFont : LatinUiFont);
        label.AddThemeFontSizeOverride("font_size", japanese ? 14 : 16);
        label.AddThemeColorOverride("font_color", japanese ? navy : Colors.White);
        label.AddThemeColorOverride("font_outline_color", japanese ? Colors.White : navy);
        label.AddThemeConstantOverride("outline_size", japanese ? 3 : 4);
        page.AddChild(label);

        LanguageButton(page, "English", LanguagePacks.English, new Vector2(360, LanguageRowY));
        LanguageButton(page, "日本語", LanguagePacks.Japanese, new Vector2(440, LanguageRowY));
    }

    private SystemFont? _configFont;
    private SystemFont? _latinUiFont;
    private SystemFont? _japaneseUiFont;

    private SystemFont ConfigFont => _configFont ??= new SystemFont
    {
        FontNames = new[] { "Meiryo UI", "Meiryo", "Yu Gothic UI", "MS UI Gothic", "Noto Sans CJK JP", "sans-serif" },
        FontWeight = 700,
    };

    private SystemFont LatinUiFont => _latinUiFont ??= new SystemFont
    {
        FontNames = new[] { "Segoe UI Semibold", "Segoe UI", "Myriad Pro", "Noto Sans", "sans-serif" },
        FontWeight = 600,
        Antialiasing = TextServer.FontAntialiasing.Gray,
    };

    // The Japanese labels are a bold gothic with 2-pixel strokes, about 13 px tall. Meiryo is
    // not on every Windows install (it is not on this one), so Yu Gothic UI Bold comes first;
    // full hinting and whole-pixel placement keep it crisp like the art.
    private SystemFont JapaneseUiFont => _japaneseUiFont ??= new SystemFont
    {
        FontNames = new[] { "Yu Gothic UI", "Yu Gothic", "Meiryo UI", "Meiryo", "MS UI Gothic", "MS Gothic", "Noto Sans CJK JP", "sans-serif" },
        FontWeight = 700,
        Antialiasing = TextServer.FontAntialiasing.Gray,
        Hinting = TextServer.Hinting.Normal,
        SubpixelPositioning = TextServer.SubpixelPositioning.Disabled,
    };

    private readonly System.Collections.Generic.Dictionary<int, Texture2D?> _blankButtons = new();

    /// <summary>
    /// The config "Enable" button (animation 199 on / 200 off) with its word wiped out: each
    /// row of the middle is refilled from a column at the left edge, keeping the rounded ends.
    /// </summary>
    private Texture2D? BlankButton(int animation)
    {
        if (_blankButtons.TryGetValue(animation, out Texture2D? cached))
        {
            return cached;
        }

        Texture2D? result = null;
        var source = UiTexture(animation);
        if (source != null)
        {
            Image image = source.Value.Texture.GetImage();
            image.Decompress();
            int width = image.GetWidth();
            const int sample = 6;
            for (int y = 0; y < image.GetHeight(); y++)
            {
                Color fill = image.GetPixel(sample, y);
                for (int x = sample + 1; x < width - sample; x++)
                {
                    image.SetPixel(x, y, fill);
                }
            }

            result = ImageTexture.CreateFromImage(image);
        }

        _blankButtons[animation] = result;
        return result;
    }

    private void LanguageButton(Control page, string text, string language, Vector2 at)
    {
        bool on = _system.Language == language;
        var origin = UiTexture(199)?.Origin ?? new Vector2(-39, -9);
        var button = new TextureRect
        {
            Texture = BlankButton(on ? 199 : 200),
            Position = at + origin,
            MouseFilter = MouseFilterEnum.Stop,
            TooltipText = language == LanguagePacks.English ? "Play in English" : "日本語でプレイします",
        };
        if (button.Texture != null)
        {
            button.Size = button.Texture.GetSize();
        }

        page.AddChild(button);
        var caption = new Label
        {
            Text = text,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Size = button.Size,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        bool latin = language == LanguagePacks.English;
        caption.AddThemeFontOverride("font", latin ? LatinUiFont : JapaneseUiFont);
        caption.AddThemeFontSizeOverride("font_size", latin ? 14 : 12);
        caption.AddThemeColorOverride("font_color", on ? Colors.White : new Color(0.8f, 0.84f, 0.9f));
        button.AddChild(caption);

        button.MouseEntered += () => button.SelfModulate = new Color(1.3f, 1.3f, 1.3f);
        button.MouseExited += () => button.SelfModulate = Colors.White;
        button.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
            {
                button.AcceptEvent();
                Callable.From(() => SwitchLanguage(language)).CallDeferred();
            }
        };
    }
}
