using Godot;

namespace MajiRemake.Player;

// Save preview as in the original S and A series: a plate with the thumbnail on the left and, on the right, the
// saved line (always the line, even if the save was renamed) and the date in yellow. Shown next to the quick bar
// and when hovering the rows of the save/load menu.
public partial class ScenePlayer
{
    private static readonly Vector2 SlotPreviewSize = new(400, 124);
    private Control? _slotPreview;

    private Control BuildSlotPreview(int slot, SaveData data)
    {
        var preview = new Control { Size = SlotPreviewSize, MouseFilter = Control.MouseFilterEnum.Ignore, ZIndex = 20 };
        var plate = new Panel { Size = SlotPreviewSize, MouseFilter = Control.MouseFilterEnum.Ignore };
        plate.AddThemeStyleboxOverride("panel", new StyleBoxFlat
        {
            BgColor = new Color(0.93f, 0.95f, 0.97f, 0.95f),
            BorderColor = new Color(0.12f, 0.16f, 0.26f),
            BorderWidthLeft = 2, BorderWidthTop = 2, BorderWidthRight = 2, BorderWidthBottom = 2,
            ShadowColor = new Color(0, 0, 0, 0.45f),
            ShadowSize = 4,
            ShadowOffset = new Vector2(2, 3),
        });
        preview.AddChild(plate);

        var at = new Vector2(8, 8);
        if (SlotThumbnail(slot) is Image thumbnail)
        {
            thumbnail.Resize(144, 108, Image.Interpolation.Bilinear);
            preview.AddChild(new TextureRect
            {
                Texture = ImageTexture.CreateFromImage(thumbnail),
                Position = at,
                Size = new Vector2(144, 108),
                MouseFilter = Control.MouseFilterEnum.Ignore,
            });
        }
        else if (_originalGame)
        {
            UiPicture(preview, 67, at);
        }
        else
        {
            UiPicture(preview, UiAnim(81), at);
        }

        if (_originalGame)
        {
            preview.AddChild(new ReferenceRect { Position = at, Size = new Vector2(144, 108), BorderColor = new Color(0.9f, 0.95f, 0.9f), BorderWidth = 2, EditorOnly = false, MouseFilter = Control.MouseFilterEnum.Ignore });
        }
        else
        {
            UiPicture(preview, UiAnim(83), at);
        }

        Font lineFont = _originalGame ? OriginalTextFont : MessageFont;
        var line = new Label
        {
            Text = WrapPreviewText(data.Text.Replace("\n", "").Replace("\u3000", " ").Trim(), lineFont, 16, 226, 3),
            Position = new Vector2(162, 8),
            Size = new Vector2(230, 78),
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        line.AddThemeFontOverride("font", lineFont);
        line.AddThemeFontSizeOverride("font_size", 16);
        line.AddThemeConstantOverride("line_spacing", 2);
        // Same colour as the row: choices yellow, dialogue in the speaker colour, narration white.
        line.AddThemeColorOverride("font_color", PreviewLineColor(data));
        line.AddThemeColorOverride("font_outline_color", Colors.Black);
        line.AddThemeConstantOverride("outline_size", 4);
        preview.AddChild(line);

        var date = new Label
        {
            Text = data.Date,
            Position = new Vector2(162, 88),
            Size = new Vector2(230, 24),
            HorizontalAlignment = HorizontalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        date.AddThemeFontOverride("font", _originalGame ? OriginalTextFont : MessageFont);
        date.AddThemeFontSizeOverride("font_size", 16);
        date.AddThemeColorOverride("font_color", SlotYellow);
        date.AddThemeColorOverride("font_outline_color", Colors.Black);
        date.AddThemeConstantOverride("outline_size", 4);
        preview.AddChild(date);
        return preview;
    }

    // Breaks the text letter by letter at the given width, as the original does ("Y / amato"); at most maxLines lines.
    private static string WrapPreviewText(string text, Font font, int size, float width, int maxLines)
    {
        var lines = new System.Collections.Generic.List<string>();
        var current = new System.Text.StringBuilder();
        foreach (char c in text)
        {
            current.Append(c);
            if (font.GetStringSize(current.ToString(), HorizontalAlignment.Left, -1, size).X > width && current.Length > 1)
            {
                current.Length--;
                lines.Add(current.ToString());
                current.Clear();
                if (c != ' ')
                {
                    current.Append(c);
                }

                if (lines.Count == maxLines)
                {
                    return string.Join("\n", lines);
                }
            }
        }

        if (current.Length > 0)
        {
            lines.Add(current.ToString());
        }

        return string.Join("\n", lines.GetRange(0, System.Math.Min(lines.Count, maxLines)));
    }

    private Color PreviewLineColor(SaveData data)
    {
        if (_originalGame)
        {
            return OgSlotLineColor(data);
        }

        string text = data.Text.TrimStart();
        if (text.StartsWith('【') || text.StartsWith('['))
        {
            return SlotYellow;
        }

        return SpeakerTextColor(data.NameKey.Length > 0 ? data.NameKey : data.Name) ?? Colors.White;
    }

    private void ShowSlotPreview(Control parent, int slot, SaveData? data, Vector2 position)
    {
        HideSlotPreview();
        if (data == null)
        {
            return;
        }

        Control preview = BuildSlotPreview(slot, data);
        preview.Position = position;
        parent.AddChild(preview);
        _slotPreview = preview;
    }

    private void HideSlotPreview()
    {
        if (_slotPreview != null && IsInstanceValid(_slotPreview))
        {
            _slotPreview.QueueFree();
        }

        _slotPreview = null;
    }
}
