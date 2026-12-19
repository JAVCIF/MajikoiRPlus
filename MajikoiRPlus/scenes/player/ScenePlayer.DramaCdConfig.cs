using System;
using Godot;
using MajikoiRPlus.Game;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private const int DramaCdBandAt = 170;
    private const int DramaCdRowHeight = 20;

    private bool DramaCdConfig => CurrentGameId is >= GameId.DramaCd1 and <= GameId.DramaCd5;

    private float AddDramaCdConfigRows(Control sheet, TextureRect messagePage, float pageTop, Action refresh)
    {
        bool japanese = _system.Language == LanguagePacks.Japanese;
        float bandHeight = InsertConfigBand(sheet, messagePage, pageTop, DramaCdBandAt, DramaCdRowHeight, japanese ? 2 : 1);
        if (bandHeight == 0)
        {
            return 0;
        }

        float top = pageTop + DramaCdBandAt;
        float sizeY = top + DramaCdRowHeight / 2f;
        float languageY = japanese ? sizeY + DramaCdRowHeight : sizeY;
        if (japanese)
        {
            DramaCdLabel(sheet, "文字サイズ", sizeY, true);
            AddTextSizeButtons(sheet, new float[] { 360, 440, 520, 600 }, sizeY, 78, true,
                186, 187, new Color(0.05f, 0.24f, 0.23f), new Color(0.66f, 0.86f, 0.8f), OgButtonFont, 13, refresh);
        }
        else
        {
            AddTextSizeRowOriginal(sheet, pageTop, refresh);
        }


        DramaCdLabel(sheet, japanese ? "言語" : "Language", languageY, japanese);
        DramaCdLanguageButton(sheet, "English", LanguagePacks.English, new Vector2(360, languageY));
        DramaCdLanguageButton(sheet, "日本語", LanguagePacks.Japanese, new Vector2(440, languageY));
        return bandHeight;
    }

    private const string DramaCdLanguageArt = "res://assets/ui/og_config_language.png";

    private void DramaCdLabel(Control sheet, string text, float y, bool japanese)
    {
        if (!japanese && ResourceLoader.Exists(DramaCdLanguageArt) && GD.Load<Texture2D>(DramaCdLanguageArt) is Texture2D art)
        {
            sheet.AddChild(new TextureRect
            {
                Texture = art,
                Position = new Vector2(291 - art.GetWidth(), y - 8),
                MouseFilter = MouseFilterEnum.Ignore,
            });
            return;
        }

        var label = new Label
        {
            Text = text,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center,
            Position = new Vector2(96, y - 11),
            Size = new Vector2(201, 20),
            MouseFilter = MouseFilterEnum.Ignore,
        };
        label.AddThemeFontOverride("font", japanese ? JapaneseUiFont : OgLabelFont);
        label.AddThemeFontSizeOverride("font_size", japanese ? 13 : 14);
        label.AddThemeColorOverride("font_color", new Color(0.97f, 0.97f, 0.95f));
        label.AddThemeColorOverride("font_outline_color", new Color(0.04f, 0.2f, 0.2f));
        label.AddThemeConstantOverride("outline_size", 3);
        sheet.AddChild(label);
    }

    private void DramaCdLanguageButton(Control sheet, string text, string language, Vector2 centre)
    {
        bool lit = _system.Language == language;
        Texture2D? art = BlankButton(lit ? 186 : 187);
        float height = art?.GetHeight() ?? 18;
        var button = new NinePatchRect
        {
            Texture = art,
            PatchMarginLeft = 9,
            PatchMarginRight = 9,
            Position = new Vector2(centre.X - 39, centre.Y - height / 2),
            Size = new Vector2(78, height),
            MouseFilter = MouseFilterEnum.Stop,
            TooltipText = language == LanguagePacks.English ? "Play in English" : "日本語でプレイします",
        };
        sheet.AddChild(button);

        bool latin = language == LanguagePacks.English;
        var caption = new Label
        {
            Text = text,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Position = new Vector2(0, -2),
            Size = button.Size,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        caption.AddThemeFontOverride("font", latin ? OgButtonFont : JapaneseUiFont);
        caption.AddThemeFontSizeOverride("font_size", latin ? 13 : 12);
        caption.AddThemeColorOverride("font_color", lit ? new Color(0.05f, 0.24f, 0.23f) : new Color(0.66f, 0.86f, 0.8f));
        button.AddChild(caption);

        button.MouseEntered += () => button.SelfModulate = new Color(1.25f, 1.25f, 1.25f);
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
