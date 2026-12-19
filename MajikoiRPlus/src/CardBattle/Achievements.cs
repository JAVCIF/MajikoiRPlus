namespace MajikoiRPlus.CardBattle;

public static partial class Kt
{
    const int AchCardSlots = 126;
    static int achAttributes, achEnemyCards, achEnemyLand, achTrapBonus, achSlot = -1;

    static void Plat_Achievement(string id) { Host?.Achievement(id); }

    static int AchAttribute(int slot)
    {
        int sp = Enter(16);
        card_slot_to_record(slot, sp, sp + 4);
        return Leave(16, I32(sp + 4));
    }

    static int AchCells(int state)
    {
        int board = kt_game() + 312, count = 0;
        for (int row = 0; row < 5; row++)
            for (int col = 0; col < 5; col++)
                if (I32(board + row * 200 + col * 40 + 4) == state) count++;
        return count;
    }

    static void AchMatchStart() { achAttributes = 0; }

    static void AchPlaceBegin(int side)
    {
        achSlot = -1;
        if (side != 0) return;
        int game = kt_game();
        achSlot = I32(I32(game + 12) * 20 + game + 88);
        achEnemyCards = AchCells(3);
        achEnemyLand = AchCells(4);
        achTrapBonus = I32(0x3065E8);
    }

    static void AchPlaceEnd(int side)
    {
        if (side != 0 || (uint)achSlot >= AchCardSlots) return;
        int mask = AchAttribute(achSlot);
        if ((mask & 8) != 0) Plat_Achievement("kt_008");
        achAttributes |= mask & 15;
        if (achAttributes == 15) Plat_Achievement("kt_015");
        if (achEnemyCards - AchCells(3) >= 3) Plat_Achievement("kt_007");
        if (I32(0x3065E8) > achTrapBonus) Plat_Achievement("kt_009");
        if (achSlot >= 117 && achEnemyLand - AchCells(4) >= 4) Plat_Achievement("kt_010");
        achSlot = -1;
    }

    static void AchMatchEnd(int mine, int theirs)
    {
        if (mine <= theirs) return;
        Plat_Achievement("kt_001");
        if (mine - theirs == 1) Plat_Achievement("kt_002");
        if (theirs == 0) Plat_Achievement("kt_003");
        if (kt_difficulty() == 3) Plat_Achievement("kt_004");
    }

    static void AchSpoils()
    {
        Plat_Achievement("kt_011");
        AchProgress();
    }

    public static void AchProgress()
    {
        if (Wins >= WinsNeeded(12)) Plat_Achievement("kt_005");
        if (Wins >= WinsNeeded(5)) Plat_Achievement("kt_006");
        int owned = 0;
        for (int i = 0; i < AchCardSlots; i++) if (flags[OwnedFlags + i] != 0) owned++;
        if (owned >= 50) Plat_Achievement("kt_012");
        if (owned >= 100) Plat_Achievement("kt_013");
        if (owned >= AchCardSlots) Plat_Achievement("kt_014");
    }
}
