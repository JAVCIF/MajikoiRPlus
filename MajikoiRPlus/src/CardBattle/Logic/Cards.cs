#pragma warning disable CS0162, CS0164, CS0168, CS0219
namespace MajikoiRPlus.CardBattle;

public static partial class Kt
{
    static void deck_set_bit(int a1, int a2)
    {
        int v1 = 0, v2 = 0, v3 = 0;
        v1 = kt_game();
        v2 = a2 / 32;
        v3 = v1 + a1 * 124 + v2 * 4 + 64;
        W32(v3 + 4, I32(v3 + 4) | Slw(1, a2 - v2 * 32));
    }

    static int deck_test_bit(int a1, int a2)
    {
        int v1 = 0, v2 = 0;
        v1 = kt_game();
        v2 = a2 / 32;
        return (Slw(1, a2 - v2 * 32) & I32(v1 + (a1 * 31 + v2) * 4 + 68)) != 0 ? 1 : 0;
    }

    static void card_slot_to_record(int a1, int a2, int a3)
    {
        int v1 = 0, v2 = 0;
        if ((uint)a1 <= 125U)
        {
            switch (a1)
            {
                case 0: case 1: case 2:
                    goto L_810BC;
                case 3:
                    v1 = 1;
                    v2 = 8;
                    goto L_810C8;
                case 4: case 5: case 6:
                    v1 = 2;
                    v2 = Slw(1, a1 - 4);
                    goto L_810C8;
                case 7:
                    v1 = 3;
                    v2 = 8;
                    goto L_810C8;
                case 8: case 9: case 10:
                    v1 = 4;
                    v2 = Slw(1, a1 - 8);
                    goto L_810C8;
                case 11:
                    v1 = 5;
                    v2 = 8;
                    goto L_810C8;
                case 12: case 13: case 14:
                    v1 = 6;
                    v2 = Slw(1, a1 - 12);
                    goto L_810C8;
                case 15:
                    v1 = 7;
                    v2 = 8;
                    goto L_810C8;
                case 16: case 17: case 18:
                    v1 = 8;
                    v2 = Slw(1, a1 - 16);
                    goto L_810C8;
                case 19:
                    v1 = 9;
                    v2 = 8;
                    goto L_810C8;
                case 20: case 21: case 22:
                    v1 = 10;
                    v2 = Slw(1, a1 - 20);
                    goto L_810C8;
                case 23: case 24: case 25:
                    v1 = 11;
                    v2 = Slw(1, a1 - 23);
                    goto L_810C8;
                case 26: case 27: case 28:
                    v1 = 12;
                    v2 = Slw(1, a1 - 26);
                    goto L_810C8;
                case 29: case 30: case 31:
                    v1 = 13;
                    v2 = Slw(1, a1 - 29);
                    goto L_810C8;
                case 32: case 33: case 34:
                    v1 = 14;
                    v2 = Slw(1, a1 - 32);
                    goto L_810C8;
                case 35: case 36: case 37:
                    v1 = 15;
                    v2 = Slw(1, a1 - 35);
                    goto L_810C8;
                case 38: case 39: case 40:
                    v1 = 16;
                    v2 = Slw(1, a1 - 38);
                    goto L_810C8;
                case 41: case 42: case 43:
                    v1 = 17;
                    v2 = Slw(1, a1 - 41);
                    goto L_810C8;
                case 44: case 45: case 46:
                    v1 = 18;
                    v2 = Slw(1, a1 - 44);
                    goto L_810C8;
                case 47: case 48: case 49:
                    v1 = 19;
                    v2 = Slw(1, a1 - 47);
                    goto L_810C8;
                case 50: case 51: case 52:
                    v1 = 20;
                    v2 = Slw(1, a1 - 50);
                    goto L_810C8;
                case 53: case 54: case 55:
                    v1 = 21;
                    v2 = Slw(1, a1 - 53);
                    goto L_810C8;
                case 56: case 57: case 58:
                    v1 = 22;
                    v2 = Slw(1, a1 - 56);
                    goto L_810C8;
                case 59: case 60: case 61:
                    v1 = 23;
                    v2 = Slw(1, a1 - 59);
                    goto L_810C8;
                case 62: case 63: case 64:
                    v1 = 24;
                    v2 = Slw(1, a1 - 62);
                    goto L_810C8;
                case 65: case 66: case 67:
                    v1 = 25;
                    v2 = Slw(1, a1 - 65);
                    goto L_810C8;
                case 68: case 69: case 70:
                    v1 = 26;
                    v2 = Slw(1, a1 - 68);
                    goto L_810C8;
                case 71: case 72: case 73:
                    v1 = 27;
                    v2 = Slw(1, a1 - 71);
                    goto L_810C8;
                case 74: case 75: case 76:
                    v1 = 28;
                    v2 = Slw(1, a1 - 74);
                    goto L_810C8;
                case 77: case 78: case 79:
                    v1 = 29;
                    v2 = Slw(1, a1 - 77);
                    goto L_810C8;
                case 80: case 81: case 82:
                    v1 = 30;
                    v2 = Slw(1, a1 - 80);
                    goto L_810C8;
                case 83:
                    v1 = 31;
                    v2 = 8;
                    goto L_810C8;
                case 84: case 85: case 86:
                    v1 = 32;
                    v2 = Slw(1, a1 - 84);
                    goto L_810C8;
                case 87: case 88: case 89:
                    v1 = 33;
                    v2 = Slw(1, a1 - 87);
                    goto L_810C8;
                case 90:
                    v1 = 34;
                    v2 = 8;
                    goto L_810C8;
                case 91: case 92: case 93:
                    v1 = 35;
                    v2 = Slw(1, a1 - 91);
                    goto L_810C8;
                case 94: case 95: case 96:
                    v1 = 36;
                    v2 = Slw(1, a1 - 94);
                    goto L_810C8;
                case 97: case 98: case 99:
                    v1 = 37;
                    v2 = Slw(1, a1 - 97);
                    goto L_810C8;
                case 100: case 101: case 102:
                    v1 = 38;
                    v2 = Slw(1, a1 - 100);
                    goto L_810C8;
                case 103: case 104: case 105:
                    v1 = 39;
                    v2 = Slw(1, a1 - 103);
                    goto L_810C8;
                case 106: case 107: case 108:
                    v1 = 40;
                    v2 = Slw(1, a1 - 106);
                    goto L_810C8;
                case 109: case 110: case 111:
                    v1 = 41;
                    v2 = Slw(1, a1 - 109);
                    goto L_810C8;
                case 112:
                    v1 = 42;
                    v2 = 8;
                    goto L_810C8;
                case 113: case 114: case 115:
                    v1 = 43;
                    v2 = Slw(1, a1 - 113);
                    goto L_810C8;
                case 116:
                    v1 = 44;
                    v2 = 8;
                    goto L_810C8;
                case 117: case 118: case 119:
                    v1 = 45;
                    v2 = Slw(1, a1 - 117);
                    goto L_810C8;
                case 120: case 121: case 122:
                    v1 = 46;
                    v2 = Slw(1, a1 - 120);
                    goto L_810C8;
                case 123: case 124: case 125:
                    v1 = 47;
                    v2 = Slw(1, a1 - 123);
                    goto L_810C8;
            }
            return;
        }
        W32(a2, 0);
        W32(a3, 0);
        return;
        L_810BC:;
        v1 = 0;
        v2 = Slw(1, a1);
        L_810C8:;
        W32(a2, v1);
        W32(a3, v2);
    }

    static void hand_clear(int a1)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, cr1 = 0;
        v1 = kt_game();
        v2 = 0;
        v3 = v1 + a1 * 124 + 64;
        v4 = v3 + 24;
        W32(v3 + 20, 0);
        W32(v3, 0);
        W32(v3 + 4, 0);
        W32(v3 + 8, 0);
        W32(v3 + 12, 0);
        W32(v3 + 16, 0);
        do
        {
            v5 = v4;
            v4 = v4 + 20;
            v6 = I32(v5 + 12);
            W32(v5, 0);
            W32(v5 + 4, 0);
            W32(v5 + 8, 0);
            if (v6 != 0)
            {
                spr_delete(v6);
                W32(v5 + 12, 0);
            }
            cr1 = Cmp(v2, 4);
            W32(v5 + 16, 0);
            v2 = v2 + 1;
        } while ((cr1 & 2) == 0);
    }

    static void hand_clear_thunk(int a1)
    {
        hand_clear(a1);
    }

    static int card_owned(int a1)
    {
        int v1 = 0;
        v1 = flag_test(a1 + 2432);
        return v1 & 0xFF;
    }

    static int deck_draw(int a1)
    {
        int v1 = 0, v2 = 0, v3 = 0, cr1 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, cr2 = 0, v12 = 0;
        int v13 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0;
        v1 = kt_game();
        v2 = -1;
        if (I32(v1 + a1 * 124 + 84) <= 0) goto L_83D68;
        if (a1 == 1) goto L_83E60;
        L_83CF8:;
        v3 = 0;
        goto L_83D10;
        L_83D0C:;
        if ((cr1 & 2) != 0) goto L_83D8C;
        L_83D10:;
        v4 = rand();
        v5 = v4 / 126;
        v6 = v4 - v5 * 126;
        v7 = deck_test_bit(a1, v6);
        cr1 = Cmp(v3, 29);
        v3 = v3 + 1;
        if (v7 != 1) goto L_83D0C;
        v2 = v6;
        if (v6 < 0) goto L_83D8C;
        L_83D68:;
        return v2;
        L_83D8C:;
        v8 = rand();
        v9 = v8 / 126;
        v10 = v8 - v9 * 126;
        if (v10 <= 125)
        {
            v11 = v10;
            goto L_83DD8;
        L_83DD0:;
            v11 = v11 + 1;
            if ((cr2 & 2) != 0) goto L_83DFC;
        L_83DD8:;
            v12 = deck_test_bit(a1, v11);
            cr2 = Cmp(v11, 125);
            if (v12 != 1) goto L_83DD0;
            v2 = v11;
            if (v11 >= 0) goto L_83D68;
        }
        L_83DFC:;
        if (v10 > 0)
        {
            v13 = 0;
            goto L_83E18;
        L_83E0C:;
            v13 = v13 + 1;
            if (v10 == v13) goto L_83E38;
        L_83E18:;
            v14 = deck_test_bit(a1, v13);
            if (v14 != 1) goto L_83E0C;
            v2 = v13;
            if (v13 >= 0) goto L_83D68;
        }
        L_83E38:;
        return -1;
        L_83E60:;
        if (I32(v1 + 24) != 1) goto L_83CF8;
        v15 = deck_test_bit(1, 113);
        if (v15 == 1)
        {
            v21 = card_owned(113);
            if ((v21 & 0xFF) != 0) goto L_83E80;
            v22 = rand();
            v2 = 113;
            v23 = v22 / 5;
            if (v22 != v23 * 5) goto L_83E80;
            goto L_83D68;
        }
        L_83E80:;
        v16 = deck_test_bit(1, 114);
        if (v16 == 1)
        {
            v24 = card_owned(114);
            if ((v24 & 0xFF) != 0) goto L_83E94;
            v25 = rand();
            v2 = 114;
            v26 = v25 / 5;
            if (v25 != v26 * 5) goto L_83E94;
            goto L_83D68;
        }
        L_83E94:;
        v17 = deck_test_bit(1, 115);
        if (v17 != 1) goto L_83CF8;
        v18 = card_owned(115);
        if ((v18 & 0xFF) != 0) goto L_83CF8;
        v19 = rand();
        v2 = 115;
        v20 = v19 / 5;
        if (v19 != v20 * 5) goto L_83CF8;
        goto L_83D68;
    }

    static void card_owned_clear(int a1)
    {
        flag_clear(a1 + 2432);
    }

    static void card_owned_set(int a1)
    {
        flag_set(a1 + 2432);
    }

    static void hand_hide(int a1)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, cr1 = 0;
        v1 = kt_game();
        if (a1 == 0)
        {
            v2 = v1 + 64;
            if (I32(v2) != 0)
            {
                v3 = v1 + 100;
                spr_set_layer(I32(v2 + 36), 435);
                v4 = 0;
                spr_set_layer(I32(v2 + 56), 436);
                spr_set_layer(I32(v2 + 76), 437);
                spr_set_layer(I32(v2 + 96), 438);
                spr_set_layer(I32(v2 + 116), 439);
                spr_set_rect(I32(v2 + 36), 100, 520, 150, 211);
                spr_set_rect(I32(v2 + 56), 140, 440, 150, 211);
                spr_set_rect(I32(v2 + 76), 100, 360, 150, 211);
                spr_set_rect(I32(v2 + 96), 140, 280, 150, 211);
                spr_set_rect(I32(v2 + 116), 100, 200, 150, 211);
                do
                {
                    v5 = v3;
                    v3 = v3 + 20;
                    v6 = I32(v5);
                    if (v6 != 0)
                    {
                        spr_set_scale(v6, 0.5, 0.5);
                        spr_show(I32(v5));
                    }
                    cr1 = Cmp(v4, 4);
                    v4 = v4 + 1;
                } while ((cr1 & 2) == 0);
            }
            W32(v2, 0);
        }
    }

    static void hand_card_create(int a1, int a2, int a3)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, cr1 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0;
        int v14 = 0;
        int sp = Enter(176);
        v1 = a3;
        v2 = kt_state();
        v3 = v2;
        v4 = kt_game();
        v5 = I32(a2 * 20 + a1 * 124 + v4 + 100);
        W32(a2 * 20 + a1 * 124 + v4 + 104, 0);
        W32(a2 * 20 + a1 * 124 + v4 + 88, 0);
        W32(a2 * 20 + a1 * 124 + v4 + 92, 0);
        W32(a2 * 20 + a1 * 124 + v4 + 96, 0);
        W32(a2 * 20 + a1 * 124 + v4 + 100, 0);
        if (a3 < 0)
        {
            if (v5 != 0)
            {
                spr_delete(v5);
            }
            W32(a2 * 20 + a1 * 124 + v4 + 88, -1);
            Leave(176);
            return;
        }
        card_slot_to_record(v1, sp + 112, sp + 116);
        v6 = I32(sp + 112);
        if (v6 < 0)
        {
            if (v5 == 0) goto L_84444;
            spr_delete(v5);
            goto L_84444;
        }
        W32(a2 * 20 + a1 * 124 + v4 + 88, v1);
        v7 = I32(sp + 116);
        v8 = v6 * 196 + 2812120;
        W32(a2 * 20 + a1 * 124 + v4 + 104, v8);
        W32(a2 * 20 + a1 * 124 + v4 + 96, I32(v3 + I32(v8 + 20) * 4 + 260));
        if ((v7 & 1) == 0)
        {
            if ((v7 & 2) != 0)
            {
                cr1 = Cmp(v5, 0);
                v3 = 600;
                v1 = 0;
                goto L_8431C;
            }
            if ((v7 & 4) == 0)
            {
                if ((v7 & 8) != 0)
                {
                    cr1 = Cmp(v5, 0);
                    v3 = 0;
                    v1 = 0;
                    goto L_8431C;
                }
                cr1 = Cmp(v5, 0);
                if (v5 == 0) goto L_8431C;
                spr_delete(v5);
                goto L_8431C;
            }
            cr1 = Cmp(v5, 0);
            v3 = 600;
            v1 = 211;
            goto L_8431C;
        }
        v3 = 0;
        v1 = 211;
        cr1 = Cmp(v5, 0);
        L_8431C:;
        v9 = I32(I32(a2 * 20 + a1 * 124 + v4 + 104) + 4);
        v10 = spr_create_from_tex(I32(a2 * 20 + a1 * 124 + v4 + 96), 440, 0);
        W32(a2 * 20 + a1 * 124 + v4 + 100, v10);
        spr_set_wrap_u(v10, 1);
        spr_set_wrap_v(I32(a2 * 20 + a1 * 124 + v4 + 100), 1);
        spr_set_rect(I32(a2 * 20 + a1 * 124 + v4 + 100), 0, 0, 150, 211);
        v11 = I32(a2 * 20 + a1 * 124 + v4 + 104);
        spr_set_src(I32(a2 * 20 + a1 * 124 + v4 + 100), v9 * 150 + (v3 + U16(v11 + 24)) - 150 & 0xFFFF, v1 + U16(v11 + 26) & 0xFFFF, 150, 211);
        spr_set_colour(I32(a2 * 20 + a1 * 124 + v4 + 100), 255, 255, 255, 255);
        spr_set_rotation(I32(a2 * 20 + a1 * 124 + v4 + 100), 0.0, 0.0, 0.0);
        spr_centre_pivot(I32(a2 * 20 + a1 * 124 + v4 + 100), 0);
        if ((cr1 & 2) == 0)
        {
            spr_delete(v5);
        }
        v12 = I32(I32(a2 * 20 + a1 * 124 + v4 + 104) + 12);
        if ((v12 & 256) != 0)
        {
            v13 = rand();
            v14 = v13 / 6;
            W32(a2 * 20 + a1 * 124 + v4 + 92, v13 - v14 * 6 + 9);
            goto L_84434;
        }
        if ((v12 & 1) == 0)
        {
            if ((v12 & 2) != 0)
            {
                W32(a2 * 20 + a1 * 124 + v4 + 92, 2);
                goto L_84434;
            }
            if ((v12 & 4) == 0)
            {
                if ((v12 & 8) != 0)
                {
                    W32(a2 * 20 + a1 * 124 + v4 + 92, 4);
                    goto L_84434;
                }
                if ((v12 & 16) == 0)
                {
                    if ((v12 & 32) == 0)
                    {
                        if ((v12 & 64) != 0)
                        {
                            W32(a2 * 20 + a1 * 124 + v4 + 92, 7);
                            goto L_84434;
                        }
                        if ((v12 & 128) != 0)
                        {
                            W32(a2 * 20 + a1 * 124 + v4 + 92, 8);
                            goto L_84434;
                        }
                        if ((v12 & 16384) != 0)
                        {
                            W32(a2 * 20 + a1 * 124 + v4 + 92, 15);
                            goto L_84434;
                        }
                        if ((v12 & 0x8000) == 0) goto L_84434;
                        W32(a2 * 20 + a1 * 124 + v4 + 92, 16);
                        goto L_84434;
                    }
                    W32(a2 * 20 + a1 * 124 + v4 + 92, 6);
                    goto L_84434;
                }
                W32(a2 * 20 + a1 * 124 + v4 + 92, 5);
                goto L_84434;
            }
            W32(a2 * 20 + a1 * 124 + v4 + 92, 3);
            goto L_84434;
        }
        W32(a2 * 20 + a1 * 124 + v4 + 92, 1);
        L_84434:;
        W32(a2 * 20 + a1 * 124 + v4 + 92, I32(a2 * 20 + a1 * 124 + v4 + 92) - 1);
        L_84444:;
        Leave(176);
    }

    static void hand_add(int a1, int a2)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, cr1 = 0, v10 = 0, v11 = 0, n1 = 0, v12 = 0;
        int v13 = 0, v14 = 0, n2 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0;
        v1 = a1 * 4;
        v2 = a1 * 128;
        v3 = kt_game();
        v4 = 0;
        v5 = v3 + (v2 - v1) + 64;
        v6 = v5 + 24;
        v7 = v5;
        v8 = v6;
        v9 = v5;
        do
        {
            if (I32(v8) < 0)
            {
                v14 = v9 + 24;
                n2 = 4 - v4;
                v15 = v7 + 24;
                if (v4 + 1 > 4)
                {
                    n2 = 1;
                }
                do
                {
                    v14 = v14 + 20;
                    v16 = v15;
                    v15 = v15 + 20;
                    v17 = I32(v14 + 4);
                    v18 = I32(v14 + 8);
                    v19 = I32(v14 + 12);
                    W32(v16, I32(v14));
                    W32(v16 + 4, v17);
                    W32(v16 + 8, v18);
                    W32(v16 + 12, v19);
                    W32(v16 + 16, I32(v14 + 16));
                    n2 = n2 - 1;
                } while (n2 != 0);
                W32(v5 + 104, 0);
                W32(v5 + 108, 0);
                W32(v5 + 112, 0);
                W32(v5 + 116, 0);
                W32(v5 + 120, 0);
                hand_card_create(a1, 4, -1);
            }
            cr1 = Cmp(v4, 3);
            v9 = v9 + 20;
            v7 = v7 + 20;
            v8 = v8 + 20;
            v4 = v4 + 1;
        } while ((cr1 & 2) == 0);
        if (a2 >= 0)
        {
            v10 = a2 / 32;
            v11 = v6;
            n1 = 5;
            v12 = 0;
            do
            {
                v13 = v11;
                v11 = v11 + 20;
                if (I32(v13) < 0)
                {
                    hand_card_create(a1, v12, a2);
                    v20 = kt_game();
                    v21 = v20 + (v2 - v1) + v10 * 4 + 64;
                    W32(v21 + 4, I32(v21 + 4) & ~Slw(1, a2 - v10 * 32));
                    return;
                }
                v12 = v12 + 1;
                n1 = n1 - 1;
            } while (n1 != 0);
        }
    }

    static void deck_build(int a1)
    {
        int v1 = 0, v2 = 0, cr1 = 0, v3 = 0, cr2 = 0, v4 = 0, v5 = 0, cr3 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0;
        int v12 = 0, v13 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, cr4 = 0;
        int v25 = 0, v26 = 0, cr5 = 0, v27 = 0, cr6 = 0, v28 = 0, v29 = 0, cr7 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0;
        int v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0;
        int v50 = 0, v51 = 0, cr8 = 0, v52 = 0, v53 = 0, v54 = 0, v55 = 0, v56 = 0, v57 = 0, v58 = 0, v59 = 0, v60 = 0, v61 = 0, v62 = 0;
        int v63 = 0, v64 = 0, v65 = 0, v66 = 0, v67 = 0, v68 = 0;
        v1 = 0;
        v2 = kt_game();
        W32(a1 * 124 + v2 + 68, 0x77777);
        W32(a1 * 124 + v2 + 72, 262080);
        W32(a1 * 124 + v2 + 76, 0x70000);
        W32(a1 * 124 + v2 + 80, 0);
        W32(a1 * 124 + v2 + 84, 126);
        do
        {
            hand_card_create(a1, v1, -1);
            cr1 = Cmp(v1, 4);
            v1 = v1 + 1;
        } while ((cr1 & 2) == 0);
        if (a1 != 0) goto L_85670;
        v3 = 0;
        goto L_853D0;
        L_853C4:;
        cr2 = Cmp(v3, 125);
        v3 = v3 + 1;
        if ((cr2 & 2) != 0) goto L_85400;
        L_853D0:;
        do
        {
            v4 = v3;
            v5 = card_owned(v3);
            if ((v5 & 0xFF) == 0) goto L_853C4;
            deck_set_bit(0, v4);
            cr3 = Cmp(v3, 125);
            v3 = v3 + 1;
        } while ((cr3 & 2) == 0);
        L_85400:;
        v6 = flag_progress(1);
        if ((v6 & 0xFF) != 0) goto L_85C08;
        v7 = flag_progress(2);
        if ((v7 & 0xFF) != 0) goto L_85C2C;
        L_85430:;
        v8 = flag_progress(3);
        if ((v8 & 0xFF) != 0) goto L_85C50;
        L_85448:;
        v9 = flag_progress(4);
        if ((v9 & 0xFF) != 0) goto L_85C74;
        L_85460:;
        v10 = flag_progress(5);
        if ((v10 & 0xFF) != 0) goto L_85C98;
        L_85478:;
        v11 = flag_progress(12);
        if ((v11 & 0xFF) != 0) goto L_85CBC;
        L_85490:;
        v12 = flag_progress(8);
        if ((v12 & 0xFF) != 0) goto L_85CF8;
        L_854A8:;
        v13 = flag_progress(6);
        if ((v13 & 0xFF) != 0) goto L_85D34;
        L_854C0:;
        v14 = flag_progress(7);
        if ((v14 & 0xFF) != 0) goto L_85D70;
        L_854D8:;
        v15 = flag_progress(0);
        if ((v15 & 0xFF) != 0) goto L_85DAC;
        L_854F0:;
        v16 = flag_progress(0);
        if ((v16 & 0xFF) != 0) goto L_85DE8;
        L_85508:;
        v17 = flag_progress(0);
        if ((v17 & 0xFF) != 0) goto L_85E24;
        L_85520:;
        v18 = flag_progress(0);
        if ((v18 & 0xFF) != 0) goto L_85E60;
        L_85538:;
        v19 = flag_progress(0);
        if ((v19 & 0xFF) != 0) goto L_85E9C;
        L_85550:;
        v20 = flag_progress(0);
        if ((v20 & 0xFF) != 0) goto L_85ED8;
        L_85568:;
        v21 = flag_progress(0);
        if ((v21 & 0xFF) != 0) goto L_85F14;
        L_85580:;
        v22 = flag_progress(4);
        if ((v22 & 0xFF) != 0) goto L_85F50;
        L_85598:;
        v23 = flag_progress(0);
        if ((v23 & 0xFF) != 0) goto L_85F8C;
        L_855B0:;
        v24 = 0;
        goto L_855C4;
        L_855B8:;
        cr4 = Cmp(v24, 125);
        v24 = v24 + 1;
        if ((cr4 & 2) != 0) goto L_855F0;
        L_855C4:;
        do
        {
            v25 = v24;
            v26 = deck_test_bit(0, v24);
            if (v26 == 0) goto L_855B8;
            card_owned_set(v25);
            cr5 = Cmp(v24, 125);
            v24 = v24 + 1;
        } while ((cr5 & 2) == 0);
        L_855F0:;
        v27 = 0;
        W32(a1 * 124 + v2 + 84, 0);
        goto L_8560C;
        L_85600:;
        cr6 = Cmp(v27, 125);
        v27 = v27 + 1;
        if ((cr6 & 2) != 0) goto L_85644;
        L_8560C:;
        do
        {
            v28 = v27;
            v29 = deck_test_bit(a1, v27);
            if (v29 != 1) goto L_85600;
            if (a1 == 0)
            {
                card_owned_set(v28);
            }
            cr7 = Cmp(v27, 125);
            v27 = v27 + 1;
            W32(a1 * 124 + v2 + 84, I32(a1 * 124 + v2 + 84) + 1);
        } while ((cr7 & 2) == 0);
        L_85644:;
        return;
        L_85670:;
        if (I32(v2 + 24) == 3)
        {
            v51 = 0;
            do
            {
                deck_set_bit(a1, v51);
                cr8 = Cmp(v51, 125);
                v51 = v51 + 1;
            } while ((cr8 & 2) == 0);
            goto L_855F0;
        }
        v30 = flag_progress(1);
        if ((v30 & 0xFF) != 0)
        {
            if (I32(v2 + 24) > 1)
            {
                deck_set_bit(a1, 116);
            }
        }
        v31 = flag_progress(1);
        if ((v31 & 0xFF) != 0)
        {
            if (I32(v2 + 24) > 1)
            {
                deck_set_bit(a1, 83);
            }
        }
        v32 = flag_progress(12);
        if ((v32 & 0xFF) != 0)
        {
            if (I32(v2 + 24) > 1)
            {
                deck_set_bit(a1, 90);
            }
        }
        v33 = flag_progress(12);
        if ((v33 & 0xFF) != 0)
        {
            if (I32(v2 + 24) > 1)
            {
                deck_set_bit(a1, 112);
            }
        }
        v34 = flag_progress(12);
        if ((v34 & 0xFF) != 0)
        {
            if (I32(v2 + 24) > 0)
            {
                deck_set_bit(a1, 117);
                deck_set_bit(a1, 118);
                deck_set_bit(a1, 119);
            }
        }
        v35 = flag_progress(12);
        if ((v35 & 0xFF) != 0)
        {
            if (I32(v2 + 24) > 0)
            {
                deck_set_bit(a1, 120);
                deck_set_bit(a1, 121);
                deck_set_bit(a1, 122);
            }
        }
        v36 = flag_progress(0);
        if ((v36 & 0xFF) != 0)
        {
            if (I32(v2 + 24) >= 0)
            {
                deck_set_bit(a1, 97);
                deck_set_bit(a1, 98);
                deck_set_bit(a1, 99);
            }
        }
        v37 = flag_progress(0);
        if ((v37 & 0xFF) == 0)
        {
            v38 = I32(v2 + 24);
            goto L_85860;
        }
        v38 = I32(v2 + 24);
        if (v38 >= 0)
        {
            deck_set_bit(a1, 103);
            deck_set_bit(a1, 104);
            deck_set_bit(a1, 105);
            v38 = I32(v2 + 24);
        }
        L_85860:;
        if (v38 > 0)
        {
            deck_set_bit(a1, 113);
            deck_set_bit(a1, 114);
            deck_set_bit(a1, 115);
        }
        v39 = flag_progress(0);
        if ((v39 & 0xFF) != 0)
        {
            if (I32(v2 + 24) >= 0)
            {
                deck_set_bit(a1, 62);
                deck_set_bit(a1, 63);
                deck_set_bit(a1, 64);
            }
        }
        v40 = flag_progress(0);
        if ((v40 & 0xFF) != 0)
        {
            if (I32(v2 + 24) >= 0)
            {
                deck_set_bit(a1, 65);
                deck_set_bit(a1, 66);
                deck_set_bit(a1, 67);
            }
        }
        v41 = flag_progress(0);
        if ((v41 & 0xFF) != 0)
        {
            if (I32(v2 + 24) >= 0)
            {
                deck_set_bit(a1, 68);
                deck_set_bit(a1, 69);
                deck_set_bit(a1, 70);
            }
        }
        v42 = flag_progress(0);
        if ((v42 & 0xFF) != 0)
        {
            if (I32(v2 + 24) >= 0)
            {
                deck_set_bit(a1, 71);
                deck_set_bit(a1, 72);
                deck_set_bit(a1, 73);
            }
        }
        v43 = flag_progress(0);
        if ((v43 & 0xFF) != 0)
        {
            if (I32(v2 + 24) >= 0)
            {
                deck_set_bit(a1, 74);
                deck_set_bit(a1, 75);
                deck_set_bit(a1, 76);
            }
        }
        v44 = flag_progress(12);
        if ((v44 & 0xFF) != 0)
        {
            if (I32(v2 + 24) > 0)
            {
                deck_set_bit(a1, 84);
                deck_set_bit(a1, 85);
                deck_set_bit(a1, 86);
            }
        }
        v45 = flag_progress(12);
        if ((v45 & 0xFF) != 0)
        {
            if (I32(v2 + 24) > 0)
            {
                deck_set_bit(a1, 87);
                deck_set_bit(a1, 88);
                deck_set_bit(a1, 89);
            }
        }
        v46 = flag_progress(12);
        if ((v46 & 0xFF) != 0)
        {
            if (I32(v2 + 24) > 0)
            {
                deck_set_bit(a1, 94);
                deck_set_bit(a1, 95);
                deck_set_bit(a1, 96);
            }
        }
        v47 = flag_progress(0);
        if ((v47 & 0xFF) == 0)
        {
            v48 = I32(v2 + 24);
            goto L_85B18;
        }
        v48 = I32(v2 + 24);
        if (v48 >= 0)
        {
            deck_set_bit(a1, 100);
            deck_set_bit(a1, 101);
            deck_set_bit(a1, 102);
            v48 = I32(v2 + 24);
        }
        L_85B18:;
        if (v48 > 0)
        {
            deck_set_bit(a1, 80);
            deck_set_bit(a1, 81);
            deck_set_bit(a1, 82);
        }
        v49 = flag_progress(12);
        if ((v49 & 0xFF) != 0)
        {
            if (I32(v2 + 24) > 0)
            {
                deck_set_bit(a1, 109);
                deck_set_bit(a1, 110);
                deck_set_bit(a1, 111);
            }
        }
        v50 = flag_progress(12);
        if ((v50 & 0xFF) == 0) goto L_855F0;
        if (I32(v2 + 24) <= 0) goto L_855F0;
        deck_set_bit(a1, 91);
        deck_set_bit(a1, 92);
        deck_set_bit(a1, 93);
        goto L_855F0;
        L_85C08:;
        deck_set_bit(0, 3);
        v52 = flag_progress(2);
        if ((v52 & 0xFF) == 0) goto L_85430;
        L_85C2C:;
        deck_set_bit(0, 7);
        v53 = flag_progress(3);
        if ((v53 & 0xFF) == 0) goto L_85448;
        L_85C50:;
        deck_set_bit(0, 11);
        v54 = flag_progress(4);
        if ((v54 & 0xFF) == 0) goto L_85460;
        L_85C74:;
        deck_set_bit(0, 15);
        v55 = flag_progress(5);
        if ((v55 & 0xFF) == 0) goto L_85478;
        L_85C98:;
        deck_set_bit(0, 19);
        v56 = flag_progress(12);
        if ((v56 & 0xFF) == 0) goto L_85490;
        L_85CBC:;
        deck_set_bit(0, 123);
        deck_set_bit(0, 124);
        deck_set_bit(0, 125);
        v57 = flag_progress(8);
        if ((v57 & 0xFF) == 0) goto L_854A8;
        L_85CF8:;
        deck_set_bit(0, 35);
        deck_set_bit(0, 36);
        deck_set_bit(0, 37);
        v58 = flag_progress(6);
        if ((v58 & 0xFF) == 0) goto L_854C0;
        L_85D34:;
        deck_set_bit(0, 23);
        deck_set_bit(0, 24);
        deck_set_bit(0, 25);
        v59 = flag_progress(7);
        if ((v59 & 0xFF) == 0) goto L_854D8;
        L_85D70:;
        deck_set_bit(0, 29);
        deck_set_bit(0, 30);
        deck_set_bit(0, 31);
        v60 = flag_progress(0);
        if ((v60 & 0xFF) == 0) goto L_854F0;
        L_85DAC:;
        deck_set_bit(0, 32);
        deck_set_bit(0, 33);
        deck_set_bit(0, 34);
        v61 = flag_progress(0);
        if ((v61 & 0xFF) == 0) goto L_85508;
        L_85DE8:;
        deck_set_bit(0, 20);
        deck_set_bit(0, 21);
        deck_set_bit(0, 22);
        v62 = flag_progress(0);
        if ((v62 & 0xFF) == 0) goto L_85520;
        L_85E24:;
        deck_set_bit(0, 26);
        deck_set_bit(0, 27);
        deck_set_bit(0, 28);
        v63 = flag_progress(0);
        if ((v63 & 0xFF) == 0) goto L_85538;
        L_85E60:;
        deck_set_bit(0, 50);
        deck_set_bit(0, 51);
        deck_set_bit(0, 52);
        v64 = flag_progress(0);
        if ((v64 & 0xFF) == 0) goto L_85550;
        L_85E9C:;
        deck_set_bit(0, 53);
        deck_set_bit(0, 54);
        deck_set_bit(0, 55);
        v65 = flag_progress(0);
        if ((v65 & 0xFF) == 0) goto L_85568;
        L_85ED8:;
        deck_set_bit(0, 56);
        deck_set_bit(0, 57);
        deck_set_bit(0, 58);
        v66 = flag_progress(0);
        if ((v66 & 0xFF) == 0) goto L_85580;
        L_85F14:;
        deck_set_bit(0, 59);
        deck_set_bit(0, 60);
        deck_set_bit(0, 61);
        v67 = flag_progress(4);
        if ((v67 & 0xFF) == 0) goto L_85598;
        L_85F50:;
        deck_set_bit(0, 106);
        deck_set_bit(0, 107);
        deck_set_bit(0, 108);
        v68 = flag_progress(0);
        if ((v68 & 0xFF) == 0) goto L_855B0;
        L_85F8C:;
        deck_set_bit(0, 77);
        deck_set_bit(0, 78);
        deck_set_bit(0, 79);
        goto L_855B0;
    }
}
