using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using MajiRemake.Achievements;
using MajiRemake.Game;

namespace MajiRemake.Player;

public partial class ScenePlayer
{
    private static readonly Dictionary<string, (string Id, int Lines)> EndingVoices = new(StringComparer.OrdinalIgnoreCase)
    {
        ["00290028"] = ("mjr_001", 1),
        ["B00011164"] = ("mjr_002", 2),
        ["B00030035"] = ("mjr_003", 0),
        ["MOB01420001"] = ("mjr_004", 10),
        ["B00100421"] = ("mjr_005", 1),
        ["C00021950"] = ("mjr_006", 1),
        ["D00050356"] = ("mjr_007", 1),
        ["MOB01760024"] = ("mjr_008", 3),
        ["E00041408"] = ("mjr_009", 35),
        ["E00370237"] = ("mjr_010", 12),
        ["F00052552"] = ("mjr_011", 1),
        ["F00120024"] = ("mjr_012", 1),
        ["F00030270"] = ("mjr_013", 0),
        ["J00100401"] = ("mjr_014", 4),
        ["K00110392"] = ("mjr_015", 2),
        ["L00120480"] = ("mjr_016", 1),
        ["H00070484"] = ("mjr_017", 1),
        ["G00060471"] = ("mjr_018", 1),
        ["I00010023"] = ("mjr_019", 3),
        ["M00020241"] = ("mjr_020", 1),
        ["U00100001"] = ("mjr_022", 1),
    };

    private static readonly (string Text, string Id)[] EndingTexts =
    {
        ("Hermit Crab Professor", "mjr_021"),
        ("生涯、独身であった", "mjr_021"),
    };

    private const int EndingSlack = 5;

    private static readonly Regex EndingVoiceTag = new(@"@v([0-9A-Za-z]+)", RegexOptions.Compiled);

    private string? _endingArmed;
    private int _endingLinesLeft;
    private bool _cgCompleteChecked;

    private static bool AchievementsActive => _originalGame && AchievementService.Instance != null;

    private void AchievementLine(string text)
    {
        if (!AchievementsActive || string.IsNullOrEmpty(text))
        {
            return;
        }

        Match voice = EndingVoiceTag.Match(text);
        if (voice.Success && EndingVoices.TryGetValue(voice.Groups[1].Value, out var ending))
        {
            ArmEnding(ending.Id, ending.Lines);
            return;
        }

        foreach (var (key, id) in EndingTexts)
        {
            if (text.Contains(key, StringComparison.Ordinal))
            {
                ArmEnding(id, 0);
                return;
            }
        }

        if (_endingArmed != null && --_endingLinesLeft < 0)
        {
            _endingArmed = null;
        }
    }

    private void ArmEnding(string id, int lines)
    {
        _endingArmed = id;
        _endingLinesLeft = lines + EndingSlack;
    }

    private void AchievementChoice() => _endingArmed = null;

    private void AchievementJump(string from, string to)
    {
        if (_extraMode is 4 or 8)
        {
            _endingArmed = null;
            return;
        }

        if (SGameActive)
        {
            SAchievementJump(from, to);
            return;
        }

        if (!AchievementsActive || _endingArmed == null)
        {
            return;
        }

        string id = _endingArmed;
        _endingArmed = null;
        if (to.Equals(BootScript, StringComparison.OrdinalIgnoreCase) && !IsSystemScript(from))
        {
            AchievementService.Instance.Unlock(id);
        }
    }

    private void AchievementCgCheck()
    {
        if (!AchievementsActive || _cgCompleteChecked || _game?.CgMode == null)
        {
            return;
        }

        if (AchievementService.Instance.IsUnlocked("mjr_024"))
        {
            _cgCompleteChecked = true;
            return;
        }

        int rows = _game.CgMode.Rows.Count;
        if (rows == 0)
        {
            return;
        }

        for (int row = 0; row < rows; row++)
        {
            List<int> variants = CgVariants(row);
            if (variants.Count > 0 && !variants.All(VisualSeen))
            {
                return;
            }
        }

        _cgCompleteChecked = true;
        AchievementService.Instance.Unlock("mjr_024");
    }

    private static readonly Dictionary<string, string> SEndings = new(StringComparer.OrdinalIgnoreCase)
    {
        ["a1_0608_2"] = "mjs_001",
        ["a1_0610_2"] = "mjs_002",
        ["a1_0612_1"] = "mjs_003",
        ["m2_0901_0"] = "mjs_004",
        ["m3_0903_0"] = "mjs_005",
        ["n2_0827_0"] = "mjs_006",
        ["n2_0816_0"] = "mjs_007",
        ["n2_0729_0"] = "mjs_008",
        ["n1_0619_1"] = "mjs_009",
        ["i1_0920_0"] = "mjs_010",
        ["h1_1006_0"] = "mjs_011",
        ["h1_0617_0"] = "mjs_012",
        ["g1_1005_1"] = "mjs_013",
        ["g1_0919_1"] = "mjs_014",
        ["o2_0927_5"] = "mjs_015",
        ["k1_0003_0"] = "mjs_016",
        ["l1_0000_1"] = "mjs_017",
        ["l1_0000_0"] = "mjs_018",
        ["p1_0000_0"] = "mjs_019",
        ["x2_0001_0:S212_X2_0004"] = "mjs_020",
        ["x2_0001_0:S044_X2_0028"] = "mjs_021",
        ["b1_1122_2"] = "mjs_022",
        ["c1_1127_0"] = "mjs_023",
        ["d1_1201_0"] = "mjs_024",
        ["e1_1031_0"] = "mjs_025",
        ["f1_1224_0"] = "mjs_026",
        ["n3_0923_0"] = "mjs_027",
        ["o3_0000_7"] = "mjs_028",
        ["m4_0928_0"] = "mjs_029",
        ["m5_0910_0"] = "mjs_030",
    };

    private string _sLastVoice = "";

    private bool SGameActive =>
        !_originalGame && !_a1Game && !_a4Game && !_a5Game && !_plusGame &&
        GameData.DramaCdNumber(_gameDirectory) == 0 && AchievementService.Instance != null;

    private void AchievementMessage(string raw)
    {
        if (!SGameActive)
        {
            return;
        }

        Match voice = EndingVoiceTag.Match(raw);
        if (voice.Success)
        {
            _sLastVoice = voice.Groups[1].Value;
        }
    }

    private void SAchievementJump(string from, string to)
    {
        if (!to.Equals(BootScript, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        string script = System.IO.Path.GetFileNameWithoutExtension(from);
        if (SEndings.TryGetValue(script, out string? id) || SEndings.TryGetValue(script + ":" + _sLastVoice, out id))
        {
            AchievementService.Instance.Unlock(id);
        }
    }
}
