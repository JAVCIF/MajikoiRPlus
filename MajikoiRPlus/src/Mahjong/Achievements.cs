namespace MajikoiRPlus.Mahjong;

public static partial class Mj
{
    const int AchPlayerResult = 7840;
    const int AchWinType = 11924;
    const int AchTrialStage = 14880;
    static int achPanelState = -1;

    static void Plat_Achievement(string id) { Host?.Achievement(id); }

    static int AchYaku(int result, int index) { return I32(result + 132 + index * 4); }

    static void AchPanel(int s, int g)
    {
        int state = I32(s + 7080);
        if (state == 2 && achPanelState != 2 && I32(s + 7092) == 0) AchWin(g);
        achPanelState = state;
    }

    static void AchWin(int g)
    {
        int result = g + AchPlayerResult;
        int han = I32(result + 104);
        Plat_Achievement("mjg_001");
        if (AchYaku(result, 27) != 0 || AchYaku(result, 4) != 0 || AchYaku(result, 48) != 0) Plat_Achievement("mjg_002");
        if (AchYaku(result, 26) != 0) Plat_Achievement("mjg_003");
        if (I32(g + AchWinType) == 1) Plat_Achievement("mjg_004");
        if (AchYaku(result, 25) != 0) Plat_Achievement("mjg_005");
        if (AchYaku(result, 13) != 0) Plat_Achievement("mjg_006");
        if (AchYaku(result, 23) != 0) Plat_Achievement("mjg_007");
        if (AchYaku(result, 49) >= 3) Plat_Achievement("mjg_008");
        if (han >= 5 || I32(result + 112) >= 2) Plat_Achievement("mjg_009");
        if (han >= 8) Plat_Achievement("mjg_010");
        if (han >= 13) Plat_Achievement("mjg_011");
    }

    static void AchGameEnd(int obj)
    {
        if (I32(obj + 932) == 2 && I32(obj + 972) == 0) Plat_Achievement("mjg_012");
    }

    static void AchTrial(int obj, int kind)
    {
        if (kind == 1 && I32(obj + 932 + AchTrialStage) + 2 >= 5) Plat_Achievement("mjg_013");
        if (kind == 2 || kind == 3)
        {
            Plat_Achievement("mjg_013");
            Plat_Achievement("mjg_014");
        }
    }
}
