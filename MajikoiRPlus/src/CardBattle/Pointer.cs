namespace MajikoiRPlus.CardBattle;

public static partial class Kt
{
    public const int MenuNone = 0, MenuTitle = 1, MenuSettings = 2, MenuCards = 3, MenuHand = 4, MenuBoard = 5, MenuQuestion = 6, MenuNote = 7;
    const int VoiceOn = 4, VoiceOff = 5, ResetButton = 6, BackButton = 7;
    const int ListRows = 21, TopRowLimit = 18;
    const int CursorSound = 0x2548C0, ConfirmSound = 0x2548A8;

    static int wantedCard = -1;

    public static int Menu()
    {
        int s = State();
        if (s == 0) return MenuNone;
        if (I32(0x306304) == 20) return MenuQuestion;
        int screen = I32(s), step = I32(s + 4), part = I32(s + 8);
        if (screen == 2) return step == 2 ? MenuNote : MenuNone;
        if (screen == 3) return step == 3 ? MenuTitle : MenuNone;
        if (screen == 5) return step == 3 ? MenuSettings : MenuNone;
        if (screen == 6) return step != 3 ? MenuNone : part == 0 ? MenuCards : part == 4 ? MenuNote : MenuNone;
        if (screen == 4 && step == 3) return part == 4 ? MenuHand : part == 13 ? MenuBoard : MenuNone;
        return MenuNone;
    }

    static int HandAt(int x, int y)
    {
        for (int i = 0; i < 5; i++)
        {
            int left = (i % 2 == 0 ? 100 : 140) - 38, top = 520 - i * 80 - 53;
            if (x >= left && x < left + 76 && y >= top && y < top + 106) return i;
        }
        return -1;
    }

    static int CellAt(int x, int y)
    {
        if (y < 153 || y >= 592) return -1;
        double k = -0.0016144, s = (double)y - 360.0;
        double flat = s / (1.0 - k * s);
        double column = ((double)x - 640.0) * (1.0 + k * flat) / 127.5 + 2.5;
        double row = (flat + 307.6) / 95.2;
        if (column < 0.0 || column >= 5.0 || row < 0.0 || row >= 5.0) return -1;
        return (int)row * 5 + (int)column;
    }

    public static int ItemAt(int x, int y)
    {
        int menu = Menu(), s = State();
        if (menu == MenuTitle)
        {
            if (x >= 450 && x < 820 && y >= 500 && y < 696) return (y - 500) / 49;
        }
        else if (menu == MenuSettings)
        {
            if (y >= 606 && y < 652)
            {
                if (I32(s + 20) == 0 && I32(s + 24) > 1) return -1;
                if (x >= 536 && x < 812) return ResetButton;
                if (x >= 846 && x < 1122) return BackButton;
            }
            for (int i = 0; i <= I32(s + 28); i++)
                if (x >= 480 + i * 170 && x < 630 + i * 170 && y >= 180 && y < 320) return i;
            if (I32(s + 20) == 0 && I32(s + 24) > 1) return -1;
            if (y < 420 || y >= 560) return -1;
            if (x >= 560 && x < 720) return VoiceOn;
            if (x >= 880 && x < 1040) return VoiceOff;
        }
        else if (menu == MenuCards)
        {
            for (int c = 0; c < 6; c++)
            {
                int left = 235 + c * 160 - 75;
                if (x < left || x >= left + 150) continue;
                for (int r = 0; r < ListRows; r++)
                {
                    int top = 150 + (r - I32(s + 56)) * 220 - 105;
                    if (y >= top && y < top + 211) return r * 6 + c;
                }
            }
        }
        else if (menu == MenuHand) return HandAt(x, y);
        else if (menu == MenuBoard) return CellAt(x, y);
        else if (menu == MenuQuestion)
        {
            if (y >= 336 && y < 420) return y < 380 ? 0 : 1;
        }
        return -1;
    }

    public static bool IsChosen(int item)
    {
        int menu = Menu(), s = State(), game = s + 524;
        if (item < 0 || s == 0) return false;
        if (menu == MenuTitle) return I32(s + 68) == item;
        if (menu == MenuSettings) return item < VoiceOn ? I32(s + 24) == item : item == VoiceOn + I32(s + 32);
        if (menu == MenuCards) return I32(s + 52) == item;
        if (menu == MenuHand) return I32(game + 12) == item;
        if (menu == MenuBoard) return I32(game + 16) * 5 + I32(game + 20) == item;
        if (menu == MenuQuestion) return I32(0x30630C) == item;
        return false;
    }

    static void PlayCursor() { snd_play_auto(CursorSound, 2, 4, 0, 1); }

    public static bool Hover(int x, int y)
    {
        int menu = Menu(), s = State();
        if (menu == MenuSettings)
        {
            int row = y < 360 ? 0 : I32(s + 20) == 0 && I32(s + 24) > 1 && y >= 684 ? 0 : 1;
            if (I32(s + 20) != row) W32(s + 20, row);
            return ItemAt(x, y) >= 0;
        }
        int item = ItemAt(x, y);
        if (item < 0) return false;
        if (!IsChosen(item)) Choose(menu, item);
        return menu != MenuCards || deck_test_bit(0, item) == 1;
    }

    static void Choose(int menu, int item)
    {
        int s = State(), game = s + 524;
        if (menu == MenuTitle)
        {
            W32(s + 52 + item * 4, 255);
            W32(s + 68, item);
        }
        else if (menu == MenuCards)
        {
            W32(s + 52, item);
            PlaceListFrame();
        }
        else if (menu == MenuHand) ChooseHandCard(item);
        else if (menu == MenuBoard)
        {
            W32(game + 16, item / 5);
            W32(game + 20, item % 5);
            draw_range_preview(0, 1, I32(game + 12), item / 5, item % 5);
            W32(game + 1316, 1);
            draw_board();
            draw_cursor_glow();
        }
        else if (menu == MenuQuestion)
        {
            W32(0x30630C, item);
            spr_set_rect(I32(0x3065D4), 0, 340 + item * 40, 1280, 20);
            spr_set_rect(I32(0x3065D8), 0, 360 + item * 40, 1280, 20);
        }
        PlayCursor();
    }

    static void ChooseHandCard(int item)
    {
        int game = State() + 524, old = I32(game + 12);
        spr_set_layer(I32(game + 100 + old * 20), old + 435);
        spr_set_scale(I32(game + 100 + old * 20), 0.5, 0.5);
        W32(game + 12, item);
        spr_set_layer(I32(game + 100 + item * 20), 435);
        spr_set_scale(I32(game + 100 + item * 20), 0.75, 0.75);
        title_set_timer(120);
    }

    public static int Click(int x, int y)
    {
        int menu = Menu(), s = State();
        if (menu == MenuNone || menu == MenuNote) return PadCircle | PadCross;
        int item = ItemAt(x, y);
        if (menu == MenuBoard && item < 0)
        {
            wantedCard = HandAt(x, y);
            return wantedCard >= 0 ? PadCross : 0;
        }
        if (item < 0) return 0;
        if (menu != MenuSettings)
        {
            if (!IsChosen(item)) Choose(menu, item);
            return PadCircle;
        }
        if (item == ResetButton) return PadTriangle;
        if (item == BackButton) return PadCross;
        if (IsChosen(item)) return 0;
        if (item < VoiceOn) { W32(s + 20, 0); W32(s + 24, item); }
        else { W32(s + 20, 1); W32(s + 32, item - VoiceOn); }
        PlayCursor();
        return 0;
    }

    static void PlaceListFrame()
    {
        int s = State(), item = I32(s + 52);
        spr_set_pos(I32(s + 368), item % 6 * 160 + 235, (item / 6 - I32(s + 56)) * 220 + 150);
    }

    static void MoveList(int top, int frames)
    {
        int s = State();
        W32(s + 56, top);
        W32(s + 60, top + 2);
        for (int i = 0; i < 126; i++)
            anim_move(I32(s + 3820 + i * 8), i % 6 * 160 + 235, (i / 6 - top) * 220 + 150, 0, frames, 0);
    }

    public static bool ScrollList(int rows)
    {
        if (Menu() != MenuCards) return false;
        int s = State(), top = I32(s + 56), next = top + rows;
        if (next < 0) next = 0;
        if (next > TopRowLimit) next = TopRowLimit;
        if (next == top) return false;
        int item = I32(s + 52);
        while (item / 6 < next) item += 6;
        while (item / 6 > next + 2) item -= 6;
        W32(s + 52, item);
        MoveList(next, 5);
        PlaceListFrame();
        PlayCursor();
        return true;
    }

    static void SettleList()
    {
        int s = State(), row = I32(s + 52) / 6, top = row - 1;
        if (top < 0) top = 0;
        if (top > TopRowLimit) top = TopRowLimit;
        if (top == I32(s + 56)) return;
        MoveList(top, 1);
        PlaceListFrame();
    }

    static int AdjustPad(int held)
    {
        int menu = Menu();
        if (menu == MenuCards && (held & (PadUp | PadDown)) != 0) SettleList();
        if (menu == MenuHand)
        {
            if ((held & PadCross) != 0 && (padHeld & PadCross) == 0 && wantedCard < 0) held = held & ~PadCross | PadSquare;
            if (wantedCard >= 0)
            {
                if (I32(State() + 524 + 12) != wantedCard) ChooseHandCard(wantedCard);
                held |= PadCircle;
                wantedCard = -1;
            }
        }
        else if (menu != MenuBoard) wantedCard = -1;
        return held;
    }

    public static bool OnTitle() { return State() != 0 && I32(State()) == 3; }
    public static bool CanGoBack() { int m = Menu(); return m == MenuCards || m == MenuHand || m == MenuBoard; }
}
