using System.Linq;
using Godot;

namespace MajiRemake.Achievements;

/// <summary>
/// TEMPORARY test keys. Delete this file and the one line in GameLauncher.Achievements.cs that adds it.
/// R = unlock a random locked achievement (normal popup)
/// P = unlock everything that is left (last popup, then the platinum)
/// Backspace = reset all achievements
/// (Not F keys: F8 stops the game when it is run from the Godot editor.)
/// </summary>
public partial class AchievementTestKeys : Node
{
    public override void _Input(InputEvent e)
    {
        if (e is not InputEventKey { Pressed: true, Echo: false } key || key.CtrlPressed || key.AltPressed || key.MetaPressed) return;
        var svc = AchievementService.Instance;
        switch (key.Keycode)
        {
            case Key.R:
            {
                var locked = svc.Catalog.All.Where(a => !svc.IsUnlocked(a.Id) && a.Rule?.Type != "all_in_group").ToList();
                if (locked.Count > 0) svc.Unlock(locked[(int)(GD.Randi() % (uint)locked.Count)].Id);
                break;
            }
            case Key.P:
            {
                // Unlock all but one quietly, then the last one with its popup; that also pops the platinum.
                var left = svc.Catalog.All.Where(a => !svc.IsUnlocked(a.Id) && a.Rule?.Type != "all_in_group").ToList();
                for (int i = 0; i < left.Count - 1; i++) svc.Unlock(left[i].Id, false);
                if (left.Count > 0) svc.Unlock(left[^1].Id);
                break;
            }
            case Key.Backspace:
                svc.ResetAll();
                break;
            default:
                return;
        }
        GetViewport().SetInputAsHandled();
    }
}
