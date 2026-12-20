using System;
using Godot;

namespace MajikoiRPlus.Player;

// Fork: globos de ayuda con el aspecto del original (marco claro, borde oscuro, texto azul
// marino) y también dentro del juego (barra SAVE/LOAD/CONFIG, barra lateral), con los textos
// de Button.dat. Respetan la opción "Tooltips" del menú.
public partial class ScenePlayer
{
    private static readonly Color TipInk = new(0.1f, 0.2f, 0.48f);
    private PanelContainer? _tip;
    private Label? _tipLabel;
    private Control? _tipOwner;
    private double _tipDelay;

    private static StyleBoxFlat TipStyle() => new()
    {
        BgColor = new Color(0.99f, 0.97f, 0.88f),
        BorderColor = new Color(0.2f, 0.17f, 0.13f),
        BorderWidthLeft = 2, BorderWidthTop = 2, BorderWidthRight = 2, BorderWidthBottom = 2,
        CornerRadiusTopLeft = 2, CornerRadiusTopRight = 2, CornerRadiusBottomLeft = 2, CornerRadiusBottomRight = 2,
        ShadowColor = new Color(0, 0, 0, 0.45f), ShadowSize = 3, ShadowOffset = new Vector2(2, 2),
        ContentMarginLeft = 7, ContentMarginRight = 7, ContentMarginTop = 2, ContentMarginBottom = 3,
    };

    // Para los tooltips nativos de Godot (controles del menú de sistema).
    private static void AddTooltipTheme(Theme theme, Font? font)
    {
        theme.SetStylebox("panel", "TooltipPanel", TipStyle());
        theme.SetColor("font_color", "TooltipLabel", TipInk);
        theme.SetColor("font_outline_color", "TooltipLabel", Colors.White);
        theme.SetConstant("outline_size", "TooltipLabel", 2);
        theme.SetFontSize("font_size", "TooltipLabel", 15);
        if (font != null)
        {
            theme.SetFont("font", "TooltipLabel", font);
        }
    }

    private bool TooltipsEnabled => ConfigValue(99, 99) == 99;

    private void AttachTip(Control control, string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        control.TooltipText = "";
        control.MouseEntered += () =>
        {
            _tipOwner = control;
            _tipDelay = 0.45;
            EnsureTip();
            _tipLabel!.Text = text;
            _tip!.Visible = false;
        };
        control.MouseExited += () =>
        {
            if (_tipOwner == control)
            {
                _tipOwner = null;
                if (_tip != null)
                {
                    _tip.Visible = false;
                }
            }
        };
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
        _tipLabel.AddThemeFontSizeOverride("font_size", 15);
        _tipLabel.AddThemeColorOverride("font_color", TipInk);
        _tipLabel.AddThemeColorOverride("font_outline_color", Colors.White);
        _tipLabel.AddThemeConstantOverride("outline_size", 2);
        _tip.AddChild(_tipLabel);
        _ui.AddChild(_tip);
    }

    private void UpdateTip(double delta)
    {
        if (_tip == null || !IsInstanceValid(_tip))
        {
            return;
        }

        if (_tipOwner == null || !IsInstanceValid(_tipOwner) || !_tipOwner.IsVisibleInTree() || !TooltipsEnabled)
        {
            _tip.Visible = false;
            return;
        }

        if (!_tip.Visible)
        {
            _tipDelay -= delta;
            if (_tipDelay > 0)
            {
                return;
            }

            _tip.Visible = true;
            _tip.ResetSize();
        }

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
