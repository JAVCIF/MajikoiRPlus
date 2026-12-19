# Achievements

Everything for the launcher's achievements lives in this folder.

| File | What it is |
|---|---|
| `achievements.json` | every group (games, drama CDs, extras) and achievement: EN + JP name and unlock condition, grade, icon, hidden |
| `AchievementIcons.pac` | every achievement picture, packed (no loose images); the 25 Majikoi! icons are `majikoi/trop000.png` .. `trop024.png` |
| `pack_achievement_icons.py` | rebuilds `AchievementIcons.pac` from a folder of pictures |
| `AchievementTestKeys.cs` | TEMPORARY test keys: R unlocks a random one, P unlocks the rest (platinum), Backspace resets |
| `sounds/` | the unlock sound, and a longer one for platinum (made for this) |
| `AchievementService.cs` | autoload `Achievements`: unlock, save (`user://achievements.json`), auto-unlocking the platinum |
| `AchievementToast.cs` | the unlock popup |
| `AchievementsScreen.cs` | the achievements panel |
| `AchievementStyle.cs` | launcher colours, fonts and drawing helpers |

The launcher side is `scenes/launcher/GameLauncher.Achievements.cs`: the Achievements button at the bottom right,
in line with the Games / Drama CDs / Extras tabs, and the panel it opens. The panel follows the launcher's
English / 日本語 buttons and shows the other language smaller underneath.

## Unlocking

```csharp
MajikoiRPlus.Achievements.AchievementService.Instance.Unlock("mjr_002");
```

Nothing calls this yet. The Majikoi! achievements are ending and CG based, so they need hooks wherever endings are detected.

## Adding achievements

Add entries to a group's `achievements` list:

```json
{
 "id": "mahjong_first_win",
 "icon": "mahjong/first_win.png",
 "grade": "bronze",
 "hidden": false,
 "name": {"en": "First Win", "ja": "初勝利"},
 "description": {"en": "Finish first in a game of mahjong.", "ja": "麻雀で1位になった"}
}
```

- `grade`: `bronze`, `silver`, `gold` or `platinum`.
- `hidden`: shows "Hidden achievement" until unlocked; the player can still choose to read the condition.
- `"rule": {"type": "all_in_group"}` unlocks it by itself once everything else in its group is unlocked.
- `icon` is a name inside `AchievementIcons.pac` (PNG, square works best). To add pictures, put them in a folder laid out the
  same way (`majikoi/trop000.png`, `mahjong/first_win.png`, ...) and run
  `python pack_achievement_icons.py <that folder> AchievementIcons.pac`. The pack is the launcher's usual NeXAS PAC format,
  read with `Nexas.Pac.PacArchive`.
- `achievements/*.json` and `achievements/*.pac` were added to the export presets' include filter so they ship in builds.
