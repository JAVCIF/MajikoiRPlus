using System;
using System.Collections.Generic;
using MajiRemake.Achievements;

namespace MajiRemake.Player;

// Fallback for the retroactive achievements when Script.dat comes from another edition (its checkpoints do not
// match). It uses the Event mode scenes seen (Config.dat block 8, valid across editions): if the day scene that holds
// the ending was seen, the achievement is given. Only endings with a scene of their own are listed; endings that share
// a scene with another ending, or sit in a branch script (_1, _2), are left out so a wrong one is never given.
// To remove it: delete this file and the ImportEndingsFromScenes call in ScenePlayer.AchievementImport.cs.
public partial class ScenePlayer
{
    private static readonly (string Game, string Script, string Id)[] EndingScenes =
    {
        ("a1", "A1_0922_0.bin", "mja1_001"),
        ("a1", "C1_0999_0.bin", "mja1_003"),
        ("a1", "A1_0701_0.bin", "mja1_004"),
        ("a1", "A1_0710_0.bin", "mja1_005"),
        ("a1", "B1_100726_0.bin", "mja1_007"),
        ("a1", "C1_0812_0.bin", "mja1_008"),
        ("a2", "D1_0626_0.bin", "mja2_007"),
        ("a2", "F1_0726_0.bin", "mja2_008"),
        ("a2", "F1_0728_0.bin", "mja2_009"),
        ("a3", "G1_1100_0.bin", "mja3_001"),
        ("a3", "H1_0930_0.bin", "mja3_002"),
        ("a3", "I1_1030_0.bin", "mja3_003"),
        ("a3", "I2_1103_0.bin", "mja3_004"),
        ("a3", "G1_0921_0.bin", "mja3_005"),
        ("a3", "H1_0702_0.bin", "mja3_006"),
        ("a3", "H1_0707_0.bin", "mja3_007"),
        ("a3", "H1_0822_0.bin", "mja3_008"),
        ("a3", "I1_0930_0.bin", "mja3_009"),
        ("a4", "J1_0901_0.bin", "mja4_002"),
        ("a4", "K1_0999_0.bin", "mja4_003"),
        ("a4", "J1_0626_0.bin", "mja4_004"),
        ("a5", "M1_1124_0.bin", "mja5_005"),
        ("a5", "N1_1018_0.bin", "mja5_007"),
        ("a5", "N1_0810_0.bin", "mja5_009"),
    };

    private int ImportEndingsFromScenes(string game, HashSet<string> exactScripts)
    {
        if (_game?.Events is not { } events || AConfigBlocks() is not List<byte[]> blocks)
        {
            return 0;
        }

        int unlocked = 0;
        foreach (var (owner, script, id) in EndingScenes)
        {
            // When this edition's Script.dat was usable for that script, it decides (it knows whether the ending was reached).
            if (owner != game || exactScripts.Contains(script))
            {
                continue;
            }

            int row = events.Rows.FindIndex(r => r.Length > 4 && r[4] is string name && name.Equals(script, StringComparison.OrdinalIgnoreCase));
            if (row >= 0 && AConfigFlag(blocks, AConfigEventBlock, row) && AchievementService.Instance.Unlock(id, false, this))
            {
                unlocked++;
            }
        }

        return unlocked;
    }
}
