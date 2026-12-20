#pragma warning disable CS0162, CS0164, CS0168, CS0219
namespace MajikoiRPlus.CardBattle;

public static partial class Kt
{
    static int voice_enabled()
    {
        int v1 = 0;
        v1 = kt_state();
        return I32(v1 + 32);
    }

    static int voice_set_name(int a1)
    {
        int v1 = 0, v2 = 0;
        v1 = voice_enabled();
        if (v1 == 0)
        {
            v2 = kt_game();
            strcpy(v2 + 32, a1);
        }
        return 0;
    }

    static void voice_stop()
    {
        int v1 = 0, v2 = 0;
        v1 = voice_enabled();
        if (v1 == 0)
        {
            v2 = kt_game();
            snd_stop_kind(3, 0);
            W8(v2 + 32, v1);
        }
    }

    static int voice_is_playing()
    {
        int v1 = 0, v2 = 0, v3 = 0;
        v1 = voice_enabled();
        v2 = 0;
        if (v1 == 0)
        {
            v3 = snd_voice_playing(v2);
            v2 = v3 & 0xFF;
        }
        return v2;
    }

    static void card_voice_pick(int a1, int a2)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0;
        int sp = Enter(192);
        if (a1 >= 0)
        {
            card_slot_to_record(a1, sp + 112, sp + 116);
            v1 = I32(sp + 112);
            W8(sp + 120, 0);
            W8(sp + 121, 0);
            W8(sp + 122, 0);
            W8(sp + 123, 0);
            W8(sp + 124, 0);
            W8(sp + 125, 0);
            W8(sp + 126, 0);
            W8(sp + 127, 0);
            W8(sp + 128, 0);
            W8(sp + 129, 0);
            W8(sp + 130, 0);
            W8(sp + 131, 0);
            W8(sp + 132, 0);
            W8(sp + 133, 0);
            W8(sp + 134, 0);
            W8(sp + 135, 0);
            W8(sp + 136, 0);
            W8(sp + 137, 0);
            W8(sp + 138, 0);
            W8(sp + 139, 0);
            W8(sp + 140, 0);
            W8(sp + 141, 0);
            W8(sp + 142, 0);
            W8(sp + 143, 0);
            W8(sp + 144, 0);
            W8(sp + 145, 0);
            W8(sp + 146, 0);
            W8(sp + 147, 0);
            W8(sp + 148, 0);
            W8(sp + 149, 0);
            W8(sp + 150, 0);
            v2 = v1 * 196 + 2812120;
            W8(sp + 151, 0);
            if (a2 == 1)
            {
                if (U8(v2 + 100) == 0) goto L_87688;
                v4 = 0;
                if (U8(v2 + 116) != 0)
                {
                    v6 = rand();
                    v7 = v6 / 9;
                    v4 = (v6 - v7 * 9) / 3;
                }
                sprintf(sp + 120, 0x254908, v4 * 16 + v2 + 100);
                goto L_87688;
            }
            if (a2 == 2)
            {
                if (U8(v2 + 148) == 0) goto L_87688;
                v5 = 0;
                if (U8(v2 + 164) != 0)
                {
                    v10 = rand();
                    v11 = v10 / 9;
                    v5 = (v10 - v11 * 9) / 3;
                }
                sprintf(sp + 120, 0x254908, v5 * 16 + v2 + 148);
                goto L_87688;
            }
            if (a2 == 0)
            {
                if (U8(v2 + 52) != 0)
                {
                    v3 = 0;
                    if (U8(v2 + 68) != 0)
                    {
                        v8 = rand();
                        v9 = v8 / 9;
                        v3 = (v8 - v9 * 9) / 3;
                    }
                    sprintf(sp + 120, 0x254908, v3 * 16 + v2 + 52);
                }
            }
        L_87688:;
            if (U8(sp + 120) != 0)
            {
                voice_set_name(sp + 120);
            }
        }
        Leave(192);
    }

    static int voice_is_loading()
    {
        int v1 = 0, v2 = 0, v3 = 0;
        v1 = voice_enabled();
        v2 = 0;
        if (v1 == 0)
        {
            v3 = snd_voice_starting(v2);
            v2 = v3 & 0xFF;
        }
        return v2;
    }
}
