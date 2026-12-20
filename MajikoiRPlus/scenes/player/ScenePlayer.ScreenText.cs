using System.Text.RegularExpressions;
using Godot;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private static readonly Regex ScreenTextSize = new(@"@s([0-9]{2})", RegexOptions.Compiled);
    private Label? _screenText;
    private bool _screenTextActive;
    private int _messageKind;

    private void ApplyScreenText(string raw)
    {
        _screenTextActive = _messageKind >= 100;
        if (!_screenTextActive)
        {
            if (_screenText != null)
            {
                _screenText.Visible = false;
            }

            return;
        }

        if (_screenText == null)
        {
            _screenText = new Label
            {
                Size = Screen,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                MouseFilter = Control.MouseFilterEnum.Ignore,
                ZIndex = 350,
            };
            _screenText.AddThemeColorOverride("font_color", Colors.White);
            _screenText.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, 0.8f));
            _screenText.AddThemeConstantOverride("shadow_offset_x", 2);
            _screenText.AddThemeConstantOverride("shadow_offset_y", 2);
            _stage.AddChild(_screenText);
        }

        Match size = ScreenTextSize.Match(raw);
        _screenText.AddThemeFontOverride("font", MessageFont);
        _screenText.AddThemeFontSizeOverride("font_size", size.Success ? int.Parse(size.Groups[1].Value) : 28);
        _screenText.Text = _messageText.Text;
        _screenText.VisibleCharacters = _messageText.VisibleCharacters;
        _screenText.Visible = true;
    }

    private void HideScreenText()
    {
        _screenTextActive = false;
        if (_screenText != null)
        {
            _screenText.Visible = false;
        }
    }
}
