using System;
using Godot;
using MajiRemake.Game;

namespace MajiRemake.Player;

public partial class ScenePlayer
{
    private const int DramaCdBandAt = 170;
    private const int DramaCdRowHeight = 20;

    private bool DramaCdConfig => CurrentGameId is >= GameId.DramaCd1 and <= GameId.DramaCd5;

    private float AddDramaCdConfigRows(Control sheet, TextureRect messagePage, float pageTop, Action refresh)
    {
        if (messagePage.Texture?.GetImage() is not Image source)
        {
            return 0;
        }

        bool japanese = _system.Language == LanguagePacks.Japanese;
        int bandHeight = DramaCdRowHeight * (japanese ? 2 : 1);
        source.Decompress();
        int width = source.GetWidth();
        int height = source.GetHeight();
        if (DramaCdBandAt > height || DramaCdBandAt < DramaCdRowHeight)
        {
            return 0;
        }

        Image row = Image.CreateEmpty(width, DramaCdRowHeight, false, source.GetFormat());
        row.BlitRect(source, new Rect2I(0, DramaCdBandAt - DramaCdRowHeight, width, DramaCdRowHeight), Vector2I.Zero);
        for (int y = 0; y < DramaCdRowHeight - 1; y++)
        {
            for (int x = 60; x < 310 && x + 300 < width; x++)
            {
                row.SetPixel(x, y, row.GetPixel(x + 300, y));
            }
        }

        Image picture = Image.CreateEmpty(width, height + bandHeight, false, source.GetFormat());
        picture.BlitRect(source, new Rect2I(0, 0, width, DramaCdBandAt), Vector2I.Zero);
        for (int r = 0; r < bandHeight / DramaCdRowHeight; r++)
        {
            picture.BlitRect(row, new Rect2I(0, 0, width, DramaCdRowHeight), new Vector2I(0, DramaCdBandAt + r * DramaCdRowHeight));
        }

        picture.BlitRect(source, new Rect2I(0, DramaCdBandAt, width, height - DramaCdBandAt), new Vector2I(0, DramaCdBandAt + bandHeight));
        messagePage.Texture = ImageTexture.CreateFromImage(picture);
        messagePage.Size = picture.GetSize();

        float top = pageTop + DramaCdBandAt;
        foreach (Node child in sheet.GetChildren())
        {
            if (child is Control control && control != messagePage && control.Position.Y >= top - 4)
            {
                control.Position += new Vector2(0, bandHeight);
            }
        }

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
