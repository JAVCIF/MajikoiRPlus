using System.Collections.Generic;
using System.Linq;
using MajikoiRPlus.Achievements;

namespace MajikoiRPlus.Ryouken;

public partial class RyoukenPlayer
{
    private static readonly Dictionary<string, string> AchievementVoices = new()
    {
        ["S003_A1_0229"] = "mjrr_002",
        ["S004_A1_0180"] = "mjrr_003",
        ["S005_A1_0217"] = "mjrr_004",
        ["S006_A1_0247"] = "mjrr_005",
        ["S002_A1_0174"] = "mjrr_006",
        ["S006_A1_0248"] = "mjrr_007",
        ["S003_Y1_0003"] = "mjrr_009",
        ["S003_Y1_0005"] = "mjrr_009",
    };

    private static readonly Dictionary<string, string> ShakadouAchievements = new()
    {
        ["S000_W1_0001"] = "mjsk_002",
        ["S052_W1_0006"] = "mjsk_003",
        ["S043_W1_0043"] = "mjsk_004",
        ["S043_W1_0051"] = "mjsk_005",
        ["S043_W1_0063"] = "mjsk_006",
        ["S000_W1_0046"] = "mjsk_007",
        ["S000_W1_0069"] = "mjsk_008",
        ["S043_W1_0165"] = "mjsk_009",
        ["S000_W1_0084"] = "mjsk_010",
    };

    private const string GlassesOn = "choice:*A1_0230_0_1";
    private const string GlassesOff = "choice:*A1_0230_0_0";
    private string[]? _allCgs;

    private void Achieve(string id)
    {
        if (AchievementService.Instance is { } service && !service.IsUnlocked(id)) service.Unlock(id, true, this);
    }

    private void AchievementLine(Line? line)
    {
        if (line == null || line.Voices.Length == 0) return;
        string voice = System.IO.Path.GetFileNameWithoutExtension(line.Voices[0]);
        if ((_shakadou ? ShakadouAchievements : AchievementVoices).TryGetValue(voice, out string? id)) Achieve(id);
    }

    private void AchievementKey(string key)
    {
        if (_shakadou)
        {
            if (key.StartsWith("ez:") && Enumerable.Range(0, 6).All(i => _sys.Seen.Contains($"ez:{i}"))) Achieve("mjsk_011");
            return;
        }
        if (key == "choice:*Y1_0000_1_3") Achieve("mjrr_010");
        if (key is GlassesOn or GlassesOff && _sys.Seen.Contains(GlassesOn) && _sys.Seen.Contains(GlassesOff)) Achieve("mjrr_008");
        if (key.StartsWith("ez:") && Enumerable.Range(0, 6).All(i => _sys.Seen.Contains($"ez:{i}"))) Achieve("mjrr_011");
        if (!key.Contains(':') && key.StartsWith("EV_"))
        {
            _allCgs ??= CsvLines("sys/mode/cglist.csv").SelectMany(l => l.Split(',', System.StringSplitOptions.RemoveEmptyEntries)).ToArray();
            if (_allCgs.Length > 0 && _allCgs.All(_sys.Seen.Contains)) Achieve("mjrr_012");
        }
    }
}
