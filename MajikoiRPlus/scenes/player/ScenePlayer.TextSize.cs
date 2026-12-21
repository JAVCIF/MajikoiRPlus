using System;
using Godot;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private const int ConfigTextSize = 900001;

    private static readonly (int Percent, string Short, string Long)[] TextSizes =
    {
        (90, "S", "Small"),
        (100, "M", "Normal"),
        (115, "L", "Large"),
        (130, "XL", "Larger"),
    };

    // Fork: en la serie A el tamaño es el del juego (22 px); el selector M/L/XL no se muestra.
    private float TextScale => _a1Game || SStyleGame || OgClassic ? 1f
        : (_system.Config.TryGetValue(ConfigTextSize, out int percent) ? percent : 100) / 100f;

    private void SetTextSize(int percent)
    {
        _system.Config[ConfigTextSize] = percent;
        MarkSystemDirty();
        ApplyTextSize();
    }

    private void ApplyTextSize()
    {
        if (_messageText == null)
        {
            return;
        }

        if (_originalGame)
        {
            ApplyOriginalLayout();
            // Fork: al cambiar Clásico/Moderno con un mensaje en pantalla, el nombre se quita o se pone ya.
            _nameText.Text = OgClassic ? "" : _shownName;
            _nameText.Visible = _messageText.Visible && _window.Visible && _nameText.Text.Length > 0 && !_freeText;
            StyleOriginalMessage(OriginalMessageColor(_shownNameKey));
            if (IsInstanceValid(_quickBar)) RefreshQuickBar();
            return;
        }

        StyleText(_messageText);
        StyleText(_nameText);
        _messageText.Size = new Vector2(600, 4 * (int)Math.Round(30 * TextScale));
    }

    private void AddTextSizeButtons(Control page, float[] centres, float y, float width, bool longNames,
        int onAnimation, int offAnimation, Color onText, Color offText, Font font, int fontSize, Action refresh)
    {
        int current = (int)Math.Round(TextScale * 100);
        for (int i = 0; i < TextSizes.Length && i < centres.Length; i++)
        {
            var (percent, shortName, longName) = TextSizes[i];
            bool lit = percent == current;
            Texture2D? picture = BlankButton(lit ? onAnimation : offAnimation);
            float height = picture?.GetHeight() ?? 18;
            var button = new NinePatchRect
            {
                Texture = picture,
                PatchMarginLeft = 9,
                PatchMarginRight = 9,
                Position = new Vector2(centres[i] - width / 2, y - height / 2),
                Size = new Vector2(width, height),
                MouseFilter = MouseFilterEnum.Stop,
                TooltipText = $"Text size: {longName}",
            };
            page.AddChild(button);

            var caption = new Label
            {
                Text = longNames ? longName : shortName,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Position = new Vector2(0, -2),
                Size = button.Size,
                MouseFilter = MouseFilterEnum.Ignore,
            };
            caption.AddThemeFontOverride("font", font);
            caption.AddThemeFontSizeOverride("font_size", fontSize);
            caption.AddThemeColorOverride("font_color", lit ? onText : offText);
            button.AddChild(caption);

            button.MouseEntered += () => button.SelfModulate = new Color(1.25f, 1.25f, 1.25f);
            button.MouseExited += () => button.SelfModulate = Colors.White;
            button.GuiInput += @event =>
            {
                if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
                {
                    button.AcceptEvent();
                    SetTextSize(percent);
                    refresh();
                }
            };
        }
    }

    private SystemFont? _ogButtonFont;
    private SystemFont OgButtonFont => _ogButtonFont ??= MajikoiRPlus.Game.FontFallback.Cjk(new SystemFont { FontNames = new[] { "Arial", "Liberation Sans", "Segoe UI" } });

    private SystemFont? _ogLabelFont;
    private SystemFont OgLabelFont => _ogLabelFont ??= MajikoiRPlus.Game.FontFallback.Cjk(new SystemFont
    {
        FontNames = new[] { "Century Gothic", "URW Gothic", "URW Gothic L", "Avant Garde", "Futura", "Segoe UI" },
        FontWeight = 400,
    });

    private void AddTextSizeRowS(Control page, Action refresh)
    {
        AddTextSizeButtons(page, new float[] { 628, 666, 704, 742 }, 640, 36, false,
            199, 200, Colors.White, new Color(0.8f, 0.84f, 0.9f), LatinUiFont, 13, refresh);
    }

    private void AddTextSizeRowOriginal(Control sheet, float pageTop, Action refresh)
    {
        const string labelArt = "res://assets/ui/og_config_text_size.png";
        if (ResourceLoader.Exists(labelArt) && GD.Load<Texture2D>(labelArt) is Texture2D labelTexture)
        {
            sheet.AddChild(new TextureRect
            {
                Texture = labelTexture,
                Position = new Vector2(290 - labelTexture.GetWidth() + 1, pageTop + 140 - 8),
                MouseFilter = MouseFilterEnum.Ignore,
            });
        }
        else
        {
            var label = new Label
            {
                Text = "Text size",
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center,
                Position = new Vector2(96, pageTop + 140 - 12),
                Size = new Vector2(194, 22),
                MouseFilter = MouseFilterEnum.Ignore,
            };
            label.AddThemeFontOverride("font", OgLabelFont);
            label.AddThemeFontSizeOverride("font_size", 16);
            label.AddThemeColorOverride("font_color", new Color(0.97f, 0.95f, 0.87f));
            label.AddThemeColorOverride("font_outline_color", new Color(0.1f, 0.1f, 0.09f));
            label.AddThemeConstantOverride("outline_size", 3);
            sheet.AddChild(label);
        }

        AddTextSizeButtons(sheet, new float[] { 360, 440, 520, 600 }, pageTop + 140, 78, true,
            186, 187, new Color(0.05f, 0.24f, 0.23f), new Color(0.66f, 0.86f, 0.8f), OgButtonFont, 13, refresh);
    }
}
