using System;
using Godot;

namespace MajiRemake.Player;

// Help balloons that look like the original (ocean-blue background with a dark gradient, light
// border, light text with an outline) in the chosen message font, also in game, with the Button.dat
// texts. They appear immediately, like the original, and follow the "Tooltips" option. Native Godot
// TooltipText values are moved into this balloon the first time the mouse is over them, so Godot's
// delay and style never show.
public partial class ScenePlayer
{
    private static readonly Color TipInk = new(0.9f, 0.96f, 1f);
    private static readonly Color TipOutline = new(0.02f, 0.05f, 0.14f);
    private static readonly StringName TipMeta = "help_tip";
    private static StyleBoxTexture? _tipBox;
    private PanelContainer? _tip;
    private Label? _tipLabel;
    private Control? _tipOwner;

    private static StyleBox TipStyle()
    {
        if (_tipBox != null)
        {
            return _tipBox;
        }

        const int w = 8, h = 48;
        var image = Image.CreateEmpty(w, h, false, Image.Format.Rgba8);
        var border = new Color(0.86f, 0.84f, 0.78f);
        var inner = new Color(0.01f, 0.02f, 0.05f);
        var top = new Color(0.13f, 0.3f, 0.5f);
        var bottom = new Color(0.02f, 0.05f, 0.12f);
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                int ring = Math.Min(Math.Min(x, y), Math.Min(w - 1 - x, h - 1 - y));
                image.SetPixel(x, y, ring == 0 ? border : ring == 1 ? inner : top.Lerp(bottom, (y - 2) / (float)(h - 5)));
            }
        }

        _tipBox = new StyleBoxTexture
        {
            Texture = ImageTexture.CreateFromImage(image),
            TextureMarginLeft = 3, TextureMarginRight = 3, TextureMarginTop = 3, TextureMarginBottom = 3,
            ContentMarginLeft = 7, ContentMarginRight = 7, ContentMarginTop = 2, ContentMarginBottom = 3,
        };
        return _tipBox;
    }

    // For native Godot tooltips (in case one shows before it is moved into the balloon).
    private static Font? _tipFont;

    private static void AddTooltipTheme(Theme theme, Font? font)
    {
        theme.SetStylebox("panel", "TooltipPanel", TipStyle());
        theme.SetColor("font_color", "TooltipLabel", TipInk);
        theme.SetColor("font_outline_color", "TooltipLabel", TipOutline);
        theme.SetConstant("outline_size", "TooltipLabel", 3);
        theme.SetFontSize("font_size", "TooltipLabel", 16);
        if ((_tipFont ?? font) is Font chosen)
        {
            theme.SetFont("font", "TooltipLabel", chosen);
        }
    }

    private bool TooltipsEnabled => ConfigValue(99, 99) == 99;

    private static void AttachTip(Control control, string text)
    {
        control.TooltipText = "";
        control.SetMeta(TipMeta, text ?? "");
    }

    // The control under the mouse that has help text (its own or native), walking up through
    // parents that pass the mouse, like Godot does.
    private Control? HoveredTip(out string text)
    {
        text = "";
        Control? control = GetViewport().GuiGetHoveredControl();
        while (control != null && IsAncestorOf(control))
        {
            if (control.TooltipText.Length > 0)
            {
                control.SetMeta(TipMeta, control.TooltipText);
                control.TooltipText = "";
            }

            if (control.HasMeta(TipMeta) && control.GetMeta(TipMeta).AsString() is { Length: > 0 } tip)
            {
                text = tip;
                return control;
            }

            if (control.MouseFilter == MouseFilterEnum.Stop)
            {
                return null;
            }

            control = control.GetParent() as Control;
        }

        return null;
    }

    private void EnsureTip()
    {
        if (_tip != null && IsInstanceValid(_tip))
        {
            return;
        }

        _tip = new PanelContainer { MouseFilter = MouseFilterEnum.Ignore, Visible = false, ZIndex = 1000 };
        _tip.AddThemeStyleboxOverride("panel", TipStyle());
        _tipLabel = new Label { MouseFilter = MouseFilterEnum.Ignore };
        _tipLabel.AddThemeFontOverride("font", MessageFont);
        _tipLabel.AddThemeFontSizeOverride("font_size", 16);
        _tipLabel.AddThemeColorOverride("font_color", TipInk);
        _tipLabel.AddThemeColorOverride("font_outline_color", TipOutline);
        _tipLabel.AddThemeConstantOverride("outline_size", 3);
        _tip.AddChild(_tipLabel);
        _ui.AddChild(_tip);
    }

    private void UpdateTip(double delta)
    {
        _tipFont = MessageFont;
        string text = "";
        Control? owner = _mobile || !TooltipsEnabled ? null : HoveredTip(out text);
        if (owner == null)
        {
            _tipOwner = null;
            if (_tip != null && IsInstanceValid(_tip))
            {
                _tip.Visible = false;
            }

            return;
        }

        EnsureTip();
        if (owner != _tipOwner || _tipLabel!.Text != text)
        {
            _tipOwner = owner;
            _tipLabel!.AddThemeFontOverride("font", MessageFont);
            _tipLabel.Text = text;
            _tip!.ResetSize();
        }

        _tip!.Visible = true;
        Vector2 mouse = _ui.GetLocalMousePosition();
        Vector2 size = _tip.Size;
        float x = Math.Clamp(mouse.X + 10, 2, Screen.X - size.X - 2);
        float y = mouse.Y + 22;
        if (y + size.Y > Screen.Y - 2)
        {
            y = mouse.Y - size.Y - 6;
        }

        _tip.Position = new Vector2(Mathf.Round(x), Mathf.Round(y));
    }
}
