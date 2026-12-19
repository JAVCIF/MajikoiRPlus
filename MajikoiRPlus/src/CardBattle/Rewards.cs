namespace MajikoiRPlus.CardBattle;

public static partial class Kt
{
    public static int Wins;

    static int WinsNeeded(int flag)
    {
        switch (flag)
        {
            case 0: return 1;
            case 6: return 2;
            case 7: return 3;
            case 8: return 4;
            case 12: return 6;
            case 1: return 8;
            case 2: return 10;
            case 3: return 12;
            case 4: return 14;
            case 5: return 16;
        }
        return 1000000;
    }

    static int flag_progress(int flag) { return Wins >= WinsNeeded(flag) ? 1 : 0; }

    static void MatchWon()
    {
        Wins++;
        W32(State() + 28, flag_progress(12) != 0 ? 3 : 2);
        Plat_Save();
        AchProgress();
    }

    const int OwnedFlags = 2432;
    public const int SaveCount = 7 + 126;
    public static int SaveGet(int i) { return i == 0 ? Wins : i < 7 ? config[73 + i] : flags[OwnedFlags + i - 7]; }
    public static void SaveSet(int i, int v)
    {
        if (i == 0) Wins = v;
        else if (i < 7) config[73 + i] = v;
        else flags[OwnedFlags + i - 7] = v;
    }
}
