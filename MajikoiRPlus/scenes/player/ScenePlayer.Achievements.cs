using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using MajikoiRPlus.Achievements;
using MajikoiRPlus.Game;

namespace MajikoiRPlus.Player;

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
        ["TRE_S00_YAMA_0217"] = ("dcd1_001", 12),
        ["DG1_S01_MOMO_0111"] = ("dcd1_002", 8),
        ["DG1_S00_YAMA_0109"] = ("dcd1_003", 3),
        ["DG1_S01_MOMO_0135"] = ("dcd1_004", 3),
        ["DG1_S00_YAMA_0130"] = ("dcd1_005", 3),
        ["DG2_S02_KAZU_0133"] = ("dcd2_001", 1),
        ["DG2_S00_YAMA_0037_2"] = ("dcd2_002", 0),
        ["DG2_S02_KAZU_0084"] = ("dcd2_003", 5),
        ["DG3_S12_0051"] = ("dcd3_001", 3),
        ["DG3_S03_0105"] = ("dcd3_002", 2),
        ["DC4_S01_MOMO_0061"] = ("dcd4_001", 0),
        ["DC4_S00_YAMA_0122"] = ("dcd4_002", 1),
        ["DC5_S02_KAZU_0073"] = ("dcd5_001", 1),
        ["DC5_S00_YAMA_0092"] = ("dcd5_002", 0),
        ["DC5_S00_YAMA_0077"] = ("dcd5_003", 1),
    };

    private static readonly Dictionary<string, (string Id, int Lines)> SceneEndings = new(StringComparer.OrdinalIgnoreCase)
    {
        ["京といっしょ:99"] = ("dcd3_003", 2),
    };

    private static readonly (string Text, string Id)[] EndingTexts =
    {
        ("Hermit Crab Professor", "mjr_021"),
        ("生涯、独身であった", "mjr_021"),
    };

    private const int EndingSlack = 5;

    private static readonly Regex EndingVoiceTag = new(@"@v([0-9A-Za-z_]+)", RegexOptions.Compiled);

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

    private void AchievementScene(string script, int scene)
    {
        if (AchievementsActive && GameData.DramaCdNumber(_gameDirectory) != 0 &&
            SceneEndings.TryGetValue(System.IO.Path.GetFileNameWithoutExtension(script) + ":" + scene, out var ending))
        {
            ArmEnding(ending.Id, ending.Lines);
        }
    }

    private void AchievementJump(string from, string to)
    {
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
            AchievementService.Instance.Unlock(id, true, this);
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
        AchievementService.Instance.Unlock("mjr_024", true, this);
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

    private static readonly Dictionary<string, string> A1Endings = new(StringComparer.OrdinalIgnoreCase)
    {
        ["a1_0922_0"] = "mja1_001",
        ["b1_190999_1"] = "mja1_002",
        ["c1_0999_0"] = "mja1_003",
        ["a1_0701_0"] = "mja1_004",
        ["a1_0710_0"] = "mja1_005",
        ["b1_090914_1"] = "mja1_006",
        ["b1_100726_0"] = "mja1_007",
        ["c1_0812_0"] = "mja1_008",
    };

    private static readonly Dictionary<string, string> A2Endings = new(StringComparer.OrdinalIgnoreCase)
    {
        ["*:S067_D1_1347"] = "mja2_001",
        ["*:S067_D1_1365"] = "mja2_002",
        ["*:S051_E1_0724"] = "mja2_003",
        ["*:S051_E1_0674"] = "mja2_004",
        ["*:S079_F1_1206"] = "mja2_005",
        ["*:S049_F1_0270"] = "mja2_006",
        ["*:S022_D1_0037"] = "mja2_007",
        ["*:S285_F1_0002"] = "mja2_008",
        ["*:S003_F1_0089"] = "mja2_009",
    };

    private static readonly Dictionary<string, string> A3Endings = new(StringComparer.OrdinalIgnoreCase)
    {
        ["*:S056_G1_1418"] = "mja3_001",
        ["*:S055_H8_0387"] = "mja3_002",
        ["*:S050_IA_0077"] = "mja3_003",
        ["*:S050_IC_0012"] = "mja3_004",
        ["*:S003_G1_0032"] = "mja3_005",
        ["*:S003_H1_0030"] = "mja3_006",
        ["*:S021_H1_0028"] = "mja3_007",
        ["*:S103_H8_0140"] = "mja3_008",
        ["*:S012_I5_0006"] = "mja3_009",
    };

    private static readonly Dictionary<string, string> A4Endings = new(StringComparer.OrdinalIgnoreCase)
    {
        ["*:S106_JK_0037"] = "mja4_001",
        ["*:S082_JN_0421"] = "mja4_002",
        ["*:S061_KO_0482"] = "mja4_003",
        ["*:S003_J3_0034"] = "mja4_004",
        ["*:S003_KP_0055"] = "mja4_005",
    };

    private static readonly Dictionary<string, string> A5Endings = new(StringComparer.OrdinalIgnoreCase)
    {
        ["*:S064_L1_1312"] = "mja5_001",
        ["*:S064_L1_1327"] = "mja5_002",
        ["*:S110_L3_0224"] = "mja5_003",
        ["*:S111_L1_0119"] = "mja5_004",
        ["*:S032_M5_0007"] = "mja5_005",
        ["*:S032_M4_0319"] = "mja5_006",
        ["*:S075_N5_0418"] = "mja5_007",
        ["*:S103_N3_0185"] = "mja5_008",
        ["*:S003_N3_0029"] = "mja5_009",
    };

    private static readonly Dictionary<string, string> APlusEndings = new(StringComparer.OrdinalIgnoreCase)
    {
        ["*:S001_O1_0145"] = "mjap_001",
        ["*:S110_P1_0936"] = "mjap_002",
        ["*:S117_Q1_0362"] = "mjap_003",
        ["*:S108_R3_0247"] = "mjap_004",
        ["*:S063_R1_0031"] = "mjap_005",
    };

    private static readonly Dictionary<string, Dictionary<string, string>> GameEndings = new()
    {
        ["s"] = SEndings,
        ["a1"] = A1Endings,
        ["a2"] = A2Endings,
        ["a3"] = A3Endings,
        ["a4"] = A4Endings,
        ["a5"] = A5Endings,
        ["aplus"] = APlusEndings,
        ["spark"] = new(StringComparer.OrdinalIgnoreCase)
        {
            ["*:S021_A_0197"] = "mjsp_001",
            ["*:S153_W_0007"] = "mjsp_008",
        },
    };

    private static readonly Dictionary<string, Dictionary<string, string>> GameVoices = new()
    {
        ["a1"] = new(StringComparer.OrdinalIgnoreCase) { ["S044_X1_0018"] = "mja1_010" },
        ["a2"] = new(StringComparer.OrdinalIgnoreCase) { ["S001_X2_0018"] = "mja2_010" },
        ["a3"] = new(StringComparer.OrdinalIgnoreCase) { ["S044_X3A_0026"] = "mja3_010", ["S008_X3_0024"] = "mja3_011" },
        ["a4"] = new(StringComparer.OrdinalIgnoreCase) { ["S044_X4_0022"] = "mja4_006", ["S066_X4A_0036"] = "mja4_007" },
        ["a5"] = new(StringComparer.OrdinalIgnoreCase) { ["S044_X5_0031"] = "mja5_010" },
        ["aplus"] = new(StringComparer.OrdinalIgnoreCase) { ["S071_X6_0018"] = "mjap_006" },
        ["spark"] = new(StringComparer.OrdinalIgnoreCase)
        {
            ["S151_A_0014"] = "mjsp_002",
            ["S151_A_0050"] = "mjsp_003",
            ["S021_A_0137"] = "mjsp_004",
            ["S004_A_0006"] = "mjsp_005",
            ["S021_A_0169"] = "mjsp_006",
            ["S023_A_0054"] = "mjsp_007",
        },
    };

    private static readonly HashSet<string> SparkExitSkits = new(StringComparer.OrdinalIgnoreCase)
    {
        "S011_Y_0001", "S011_Y_0004", "S159_Y_0001", "S021_Y_0002", "S154_Y_0001", "S156_Y_0001", "S031_Y_0001",
    };

    private bool SparkExitSkit(string voice, bool popup)
    {
        if (!_sparkGame || !SparkExitSkits.Contains(voice))
        {
            return false;
        }

        if (_system.PlayedScripts.Add("skit:" + voice.ToLowerInvariant()))
        {
            MarkSystemDirty();
        }

        return SparkExitSkits.All(skit => _system.PlayedScripts.Contains("skit:" + skit.ToLowerInvariant())) &&
               AchievementService.Instance.Unlock("mjsp_009", popup, this);
    }

    private string _sLastVoice = "";

    private string? AchievementGame =>
        _originalGame || AchievementService.Instance == null || GameData.DramaCdNumber(_gameDirectory) != 0 ? null :
        _plusGame ? "aplus" : _sparkGame ? "spark" : _a5Game ? "a5" : _a4Game ? "a4" : _a3Game ? "a3" : _a2Game ? "a2" : _a1Game ? "a1" : "s";

    private bool SGameActive => AchievementGame != null;

    private void AchievementMessage(string raw)
    {
        if (AchievementGame is not string game)
        {
            return;
        }

        Match voice = EndingVoiceTag.Match(raw);
        if (!voice.Success)
        {
            return;
        }

        _sLastVoice = voice.Groups[1].Value;
        SparkExitSkit(_sLastVoice, true);
        if (GameVoices.TryGetValue(game, out var voices) && voices.TryGetValue(_sLastVoice, out string? id))
        {
            AchievementService.Instance.Unlock(id, true, this);
        }
    }

    private void SAchievementJump(string from, string to)
    {
        if (!to.Equals(BootScript, StringComparison.OrdinalIgnoreCase) || AchievementGame is not string game ||
            !GameEndings.TryGetValue(game, out var endings))
        {
            return;
        }

        string script = System.IO.Path.GetFileNameWithoutExtension(from);
        if (endings.TryGetValue(script, out string? id) || endings.TryGetValue(script + ":" + _sLastVoice, out id) ||
            endings.TryGetValue("*:" + _sLastVoice, out id))
        {
            AchievementService.Instance.Unlock(id, true, this);
        }
    }
}
