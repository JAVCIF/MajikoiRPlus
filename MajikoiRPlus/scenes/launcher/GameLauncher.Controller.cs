using Godot;
using MajikoiRPlus.Player;

namespace MajikoiRPlus.Launch;

public partial class GameLauncher
{
    private readonly PadController _pad = new();

    private void AttachController()
    {
        _pad.Pressed = LauncherButton;
        _pad.Forward = input =>
        {
            if (_gameWindow != null && _gameWindow.HasFocus() && _gameWindow.GetChildCount() > 0 &&
                _gameWindow.GetChild(0) is ScenePlayer player) player.ReceivePad(input);
        };
        _pad.Navigate = (step, scroll) =>
        {
            if (_settings != null) _pad.Move(_settings, step, scroll);
            else _pad.Move(_stage, step, scroll, _entries[_selected].Panel);
        };
        AddChild(_pad);
    }

    private void LauncherButton(InputEventJoypadButton button)
    {
        var key = button.ButtonIndex;
        if (_settings != null)
        {
            if (key is JoyButton.B or JoyButton.Back)
            {
                _pad.ClearFocus();
                CloseSettings();
            }
            else if (key == JoyButton.A)
            {
                _pad.Move(_settings, Vector2I.Zero, 0);
                _pad.Accept();
            }
            return;
        }
        if (key == JoyButton.A)
        {
            _pad.Move(_stage, Vector2I.Zero, 0, _entries[_selected].Panel);
            _pad.Accept();
        }
        else if (key is JoyButton.LeftShoulder or JoyButton.RightShoulder)
        {
            var tabs = new[] { _games, _cds, _extras };
            int index = System.Array.IndexOf(tabs, _entries);
            SwitchTab(tabs[(index + (key == JoyButton.LeftShoulder ? 2 : 1)) % 3]);
            _pad.ClearFocus();
        }
        else if (key == JoyButton.Start) ShowSettings();
        else if (key == JoyButton.Y) ShowAchievements();
    }
}
