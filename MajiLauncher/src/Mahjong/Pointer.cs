namespace MajiRemake.Mahjong;

public static partial class Mj
{
    public const int MenuNone = 0, MenuTitle = 1, MenuSettings = 2, MenuRules = 3, MenuOpponents = 4, MenuHand = 5, MenuCalls = 6, MenuScores = 7;

    const int TitleScene = 23000, SettingsScene = 23000 + 92, OpponentScene = 23000 + 12 * 92, RuleScene = 23000 + 13 * 92;
    const int Work = 15836, Game = 932;

    public static int Menu()
    {
        int obj = Obj();
        if (obj == 0) return MenuNone;
        if (I32(obj) == 100)
        {
            int scene = I32(obj + 148);
            if (scene == fn_scene0_update) return MenuTitle;
            if (scene == fn_scene1_update) return MenuSettings;
            if (scene == fn_scene13_update) return MenuRules;
            return scene == fn_scene12_update && I32(obj + Work + 10448) < 3 ? MenuOpponents : MenuNone;
        }
        if (I32(obj) != 2) return MenuNone;
        int state = I32(obj + 700);
        return state == 187 ? MenuHand : state == 182 ? MenuCalls : state == 9204 ? MenuSettings : state == 9004 ? MenuScores : MenuNone;
    }

    static int CursorAddress(int menu)
    {
        int obj = Obj();
        if (menu == MenuTitle) return obj + TitleScene + 20;
        if (menu == MenuSettings) return I32(obj) == 100 ? obj + SettingsScene + 20 : obj + Work + 10448;
        if (menu == MenuRules) return obj + RuleScene + 20;
        if (menu == MenuOpponents) return obj + OpponentScene + 20;
        return obj + 788;
    }

    public static int ItemAt(int x, int y)
    {
        int menu = Menu(), obj = Obj();
        if (menu == MenuTitle)
        {
            for (int i = 0; i < 3; i++)
                if (x >= 755 && x < 1125 && y >= 85 + i * 115 && y < 178 + i * 115) return i;
        }
        else if (menu == MenuSettings)
        {
            if (x < 85 || x >= 1232) return -1;
            for (int i = 0; i < 5; i++)
                if (y >= 84 + i * 106 && y < 180 + i * 106) return i;
        }
        else if (menu == MenuRules)
        {
            if (y < 60 || y >= 615) return -1;
            if (x >= 40 && x < 625) return (y - 60) / 111;
            if (x >= 655 && x < 1240) return 5 + (y - 60) / 111;
        }
        else if (menu == MenuOpponents)
        {
            if (y < 100 || y >= 665) return -1;
            int i = x < 64 ? 0 : (x - 64) / 128;
            if (i > 8) i = 8;
            return (I32(obj + Work + 10400 + i * 4) & 240) == 0 ? i : -1;
        }
        else if (menu == MenuHand)
        {
            for (int i = 0; i < 14; i++)
            {
                int box = obj + Work + 6504 + i * 24;
                int left = I32(box), top = I32(box + 4);
                if (x < left || x >= left + I32(box + 8) || y < top - 20 || y >= top + I32(box + 12)) continue;
                return I32(obj + 792 + i * 4) != 0 ? i : -1;
            }
        }
        else if (menu == MenuCalls)
        {
            int count = 0;
            while (count < 13 && I32(obj + 792 + count * 4) != -1) count++;
            for (int i = 1; i < MaxSprites; i++)
            {
                if (!CallMenuPart(i) || SprH[i] != 60) continue;
                int top = CallMenuY(SprY[i]), left = CallMenuX(SprX[i]);
                if (x < left || x >= left + 327 * CallMenuPercent / 100 || y < top || y >= top + 60 * CallMenuPercent / 100) continue;
                int row = (SprY[i] - 293) / 60;
                return row < count ? row : -1;
            }
        }
        return -1;
    }

    public static bool IsChosen(int item)
    {
        int menu = Menu();
        return item >= 0 && menu != MenuNone && I32(CursorAddress(menu)) == (menu == MenuTitle ? item + 1 : item);
    }

    public static bool Hover(int x, int y)
    {
        int item = ItemAt(x, y);
        if (item < 0) return false;
        if (IsChosen(item)) return true;
        int menu = Menu();
        W32(CursorAddress(menu), menu == MenuTitle ? item + 1 : item);
        MenuChanged(menu);
        snd_play_auto(menu == MenuHand ? 0x255A90 : 0x255AB0, 2, 2, 0, 1);
        return true;
    }

    static void MenuChanged(int menu)
    {
        int obj = Obj();
        if (I32(obj) != 100) return;
        W32(obj + (menu == MenuTitle ? TitleScene : menu == MenuSettings ? SettingsScene : menu == MenuRules ? RuleScene : OpponentScene), 1);
    }

    public static int Click(int x, int y)
    {
        int prompt = PromptAt(x, y);
        if (prompt >= 0) return PromptPad[prompt];
        int menu = Menu();
        if (menu == MenuNone) return PadCircle;
        if (menu == MenuScores) return I32(Obj() + Work + 7128) == 0 ? PadCircle : 0;
        int item = ItemAt(x, y);
        if (item < 0) return 0;
        Hover(x, y);
        if (menu == MenuRules) return PadTriangle;
        if (menu != MenuSettings) return PadCircle;

        int at = Obj() + Game + 14832 + item, choices = item < 2 ? 2 : 3, value;
        if (x < 470) value = (U8(at) + 1) % choices;
        else if (choices == 2) value = x < 793 ? 0 : 1;
        else value = x < 680 ? 0 : x < 832 ? 1 : 2;
        if (value == U8(at)) return 0;
        W8(at, value);
        config_apply(item, value);
        MenuChanged(menu);
        snd_play_auto(0x255AB0, 2, 2, 0, 1);
        return 0;
    }

    public static int CallMenuPercent = 100;

    public static bool CallMenuPart(int i)
    {
        return SprUsed[i] != 0 && SprHidden[i] == 0 && SprUW[i] == 327 && SprW[i] == 327 && (SprU[i] == 23 || SprU[i] == 376)
            && (SprX[i] == 612 || SprX[i] == -4) && SprY[i] >= 260 && (SprH[i] == 33 || SprH[i] == 60 || SprH[i] == 55);
    }

    public static int CallMenuX(int x) { return x < 300 ? x : 939 - (939 - x) * CallMenuPercent / 100; }

    public static int CallMenuY(int y)
    {
        if (CallMenuPercent == 100) return y;
        int bottom = 0;
        for (int i = 1; i < MaxSprites; i++)
            if (CallMenuPart(i) && SprY[i] + SprH[i] > bottom) bottom = SprY[i] + SprH[i];
        int low = bottom + 30 < 590 ? bottom + 30 : 590;
        return low - (bottom - y) * CallMenuPercent / 100;
    }

    public const int MaxPrompts = 12;
    public static int PromptCount;
    public static readonly int[] PromptPad = new int[MaxPrompts];
    public static readonly int[] PromptIcon = new int[MaxPrompts];
    public static readonly int[] PromptLabel = new int[MaxPrompts];
    public static readonly int[] PromptX = new int[MaxPrompts];
    public static readonly int[] PromptY = new int[MaxPrompts];
    public static readonly int[] PromptW = new int[MaxPrompts];
    public static readonly int[] PromptH = new int[MaxPrompts];

    public static readonly int[] PromptInkX = new int[MaxPrompts];
    public static readonly int[] PromptInkW = new int[MaxPrompts];

    static bool SprVisible(int i) { return SprUsed[i] != 0 && SprHidden[i] == 0 && (SprColour[i] & 255) != 0; }

    public static int IconOf(int i)
    {
        if (SprV[i] == 1336 && SprUW[i] == 49 && SprVH[i] == 46) return SprU[i] / 49;
        if (SprV[i] == 857 && SprUW[i] == 34 && SprVH[i] == 36)
            return SprU[i] == 1138 ? 0 : SprU[i] == 1172 ? 1 : SprU[i] == 1207 ? 2 : SprU[i] == 1242 ? 3 : -1;
        return -1;
    }

    public static bool InBox(int prompt) { return SprV[PromptIcon[prompt]] == 857; }

    public static void FindPrompts()
    {
        PromptCount = 0;
        int menu = Menu();
        for (int i = 1; i < MaxSprites; i++)
        {
            if (!SprVisible(i)) continue;
            int icon = IconOf(i);
            if (icon < 0 || PromptCount == MaxPrompts) continue;
            bool box = SprV[i] == 857;
            if (box && menu != MenuHand && menu != MenuCalls) continue;
            int n = PromptCount++;
            while (n > 0 && (box ? SprY[i] < SprY[PromptIcon[n - 1]] : SprX[i] < SprX[PromptIcon[n - 1]])) { PromptIcon[n] = PromptIcon[n - 1]; n--; }
            PromptIcon[n] = i;
        }
        for (int n = 0; n < PromptCount; n++)
        {
            int i = PromptIcon[n], icon = IconOf(i);
            bool box = SprV[i] == 857;
            PromptPad[n] = icon == 0 ? PadCircle : icon == 1 ? PadCross : icon == 2 ? PadTriangle : icon == 3 ? PadSquare
                : icon == 5 ? PadL1 : icon == 6 ? PadR1 : 0;
            PromptLabel[n] = 0;
            for (int k = 1; k < MaxSprites; k++)
            {
                if (!SprVisible(k) || k == i || SprLayer[k] != SprLayer[i]) continue;
                if (box ? SprU[k] == 1116 && SprUW[k] == 164 && SprX[k] == SprX[i] + 36 && SprY[k] == SprY[i] - 6
                        : SprY[k] == 665 && SprVH[k] == 60 && SprX[k] == SprX[i] + 49) PromptLabel[n] = k;
            }
            int label = PromptLabel[n];
            PromptInkX[n] = 0;
            PromptInkW[n] = label != 0 ? SprW[label] : 0;
            PromptX[n] = box ? 1000 : SprX[i] - 6;
            PromptY[n] = box ? SprY[i] - 6 : 668;
            PromptH[n] = box ? 47 : 50;
            SetInk(n, PromptInkX[n], PromptInkW[n]);
        }
    }

    public static void SetInk(int prompt, int x, int w)
    {
        PromptInkX[prompt] = x;
        PromptInkW[prompt] = w;
        PromptW[prompt] = InBox(prompt) ? 248 : 49 + x + w + 14;
    }

    public static bool IsLabel(int i)
    {
        return SprY[i] == 665 && SprVH[i] == 60 && SprH[i] == 60 || SprU[i] == 1116 && SprUW[i] == 164 && SprVH[i] == 48 && SprX[i] == 1056;
    }

    public static bool IsNeedlessWithMouse(int i)
    {
        if (SprY[i] == 665 && SprVH[i] == 60) return SprU[i] == 0 && (SprV[i] == 720 || SprV[i] == 1080);
        if (SprV[i] != 1336 || SprVH[i] != 46) return false;
        for (int k = 1; k < MaxSprites; k++)
            if (SprVisible(k) && SprX[k] == SprX[i] + 49 && SprY[k] == 665 && SprVH[k] == 60 && SprLayer[k] == SprLayer[i]) return IsNeedlessWithMouse(k);
        return false;
    }

    public static void DropNeedlessPrompts()
    {
        int kept = 0;
        for (int n = 0; n < PromptCount; n++)
        {
            if (IsNeedlessWithMouse(PromptIcon[n])) continue;
            PromptPad[kept] = PromptPad[n]; PromptIcon[kept] = PromptIcon[n]; PromptLabel[kept] = PromptLabel[n];
            PromptX[kept] = PromptX[n]; PromptY[kept] = PromptY[n]; PromptW[kept] = PromptW[n]; PromptH[kept] = PromptH[n];
            PromptInkX[kept] = PromptInkX[n]; PromptInkW[kept] = PromptInkW[n];
            kept++;
        }
        PromptCount = kept;
    }

    public static int PromptAt(int x, int y)
    {
        for (int n = 0; n < PromptCount; n++)
            if (x >= PromptX[n] && x < PromptX[n] + PromptW[n] && y >= PromptY[n] && y < PromptY[n] + PromptH[n]) return n;
        return -1;
    }

    public static void EnlargePrompts()
    {
        int kept = 0, total = 0, boxes = 0;
        for (int n = 0; n < PromptCount; n++)
        {
            if (PromptPad[n] == 0) continue;
            PromptPad[kept] = PromptPad[n]; PromptIcon[kept] = PromptIcon[n]; PromptLabel[kept] = PromptLabel[n];
            PromptInkX[kept] = PromptInkX[n]; PromptInkW[kept] = PromptInkW[n];
            if (InBox(kept)) boxes++;
            else total += 60 + PromptInkW[kept];
            kept++;
        }
        PromptCount = kept;
        int bars = kept - boxes, gap = 14, right = 1264;
        int percent = bars == 0 ? 100 : (1248 - gap * bars) * 100 / total;
        if (percent > 120) percent = 120;
        for (int n = kept - 1, box = boxes; n >= 0; n--)
        {
            if (InBox(n))
            {
                box--;
                if (boxes > 2) { PromptX[n] = 990 + box % 2 * 144; PromptY[n] = 512 + box / 2 * 101; PromptW[n] = 136; PromptH[n] = 93; }
                else { PromptX[n] = 990; PromptY[n] = 512 + box * 101; PromptW[n] = 280; PromptH[n] = 93; }
                continue;
            }
            PromptW[n] = (60 + PromptInkW[n]) * percent / 100;
            if (PromptW[n] < 170) PromptW[n] = 170;
            PromptH[n] = 62;
            right -= PromptW[n];
            PromptX[n] = right;
            PromptY[n] = 654;
            right -= gap;
        }
    }

    public static bool MovesSideways() { int menu = Menu(); return menu == MenuHand || menu == MenuOpponents; }

    public static bool OnTitle() { return Menu() == MenuTitle; }
}
