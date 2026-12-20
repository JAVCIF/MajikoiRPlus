#pragma warning disable CS0162, CS0164, CS0168, CS0219
namespace MajikoiRPlus.Mahjong;

public static partial class Mj
{
    public static void text_set_pos(int a1, int a2, int a3, int a4)
    {
        txt_set_pos(I32(a1 + a2 * 4 + 3204), a3, a4);
    }

    public static void text_set_alpha(int a1, int a2, int a3)
    {
        txt_obj_colour(I32(a1 + a2 * 4 + 3204), 0, 255, 255, 255, a3);
    }

    public static void text_set_colour(int a1, int a2, int a3, int a4, int a5, int a6)
    {
        txt_obj_colour(I32(a1 + a2 * 4 + 3204), 0, a4, a5, a6, a3);
    }

    public static void text_delete(int s, int a2)
    {
        int v1 = 0, v2 = 0;
        v1 = s + a2 * 4 + 3200;
        v2 = I32(v1 + 4);
        if (v2 != 0)
        {
            txt_delete(v2);
            W32(v1 + 4, 0);
        }
    }

    public static void text_delete_all(int a1)
    {
        int v1 = 0, cr1 = 0;
        v1 = 0;
        do
        {
            text_delete(a1, v1);
            cr1 = Cmp(v1, 3);
            v1 = v1 + 1;
        } while ((cr1 & 2) == 0);
    }

    public static void text_show(int s, int a2, int a3)
    {
        int v1 = 0;
        v1 = I32(s + a2 * 4 + 3204);
        if (v1 != 0)
        {
            if (a3 == 1)
            {
                txt_show(v1);
                return;
            }
            txt_hide(v1);
        }
    }

    public static void draw_chatter(int a1, int a2)
    {
        int v1 = 0;
        v1 = I32(a2 + 14496);
        if (v1 != 64)
        {
            if (v1 != 80)
            {
                return;
            }
        }
        sprite_show(a1 + 2136, 1);
        text_show(a1, 0, 1);
    }

    public static void text_show_group(int a1, int a2, int a3)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, cr1 = 0;
        v1 = a1 + 6424;
        v2 = 0;
        do
        {
            v3 = I32(v1);
            v4 = v2;
            v1 = v1 + 4;
            if (v3 == a2)
            {
                text_show(a1, v4, a3);
            }
            cr1 = Cmp(v2, 3);
            v2 = v2 + 1;
        } while ((cr1 & 2) == 0);
    }

    public static void text_hide_n(int a1, int a2, int a3)
    {
        int v1 = 0, v2 = 0, v3 = 0;
        if (a3 > 0)
        {
            v1 = a2;
            v2 = 0;
            do
            {
                v3 = v1;
                v2 = v2 + 1;
                v1 = v1 + 1;
                text_show(a1, v3, 0);
            } while (a3 != v2);
        }
    }

    public static void text_hide_all(int a1)
    {
        int v1 = 0, cr1 = 0;
        v1 = 0;
        do
        {
            text_show(a1, v1, 0);
            cr1 = Cmp(v1, 3);
            v1 = v1 + 1;
        } while ((cr1 & 2) == 0);
    }

    public static void text_style(int a1, int a2, int a3, int a4, int a5, int a6, int a7, int a8, int a9, int a10)
    {
        if ((a1 & 1) != 0)
        {
            txt_set_colour(a6, a10 & 0xFF, a9 & 0xFF, a8 & 0xFF, a7 & 0xFF);
        }
        if ((a1 & 2) != 0)
        {
            txt_set_scale((float)(double)a2, (float)(double)a3);
        }
        if ((a1 & 4) != 0)
        {
            txt_set_spacing((float)(double)a4, (float)(double)a5);
        }
    }

    public static void text_create(int s, int a2, int a3, int a4, int a5, int a6, int a7)
    {
        int v1 = 0, cr1 = 0, v2 = 0;
        v1 = 255 - a5;
        cr1 = Cmp(v1, 255);
        if (v1 < 0)
        {
            v1 = 0;
            goto L_B1708;
        }
        if ((cr1 & 4) != 0)
        {
            v1 = 255;
        }
        L_B1708:;
        v2 = txt_create(0, (float)(double)a3, (float)(double)a4, v1, a7);
        W32(s + a2 * 4 + 3204, v2);
        text_show(s, a2, a6);
    }

    public static void sprites_snapshot(int s)
    {
        int v1 = 0, v2 = 0, cr1 = 0, v3 = 0, v4 = 0, cr2 = 0;
        v1 = 0;
        v2 = s + 3352;
        goto L_B17E0;
        L_B17CC:;
        W32(v2, 0);
        L_B17D0:;
        cr1 = Cmp(v1, 767);
        v2 = v2 + 4;
        v1 = v1 + 1;
        if ((cr1 & 2) != 0) goto L_B1824;
        L_B17E0:;
        do
        {
            W32(v2, -1);
            v3 = I32(v2 - 3220);
            if (v3 == 0) goto L_B17D0;
            v4 = spr_is_hidden(v3);
            if ((v4 & 0xFF) != 0) goto L_B17CC;
            cr2 = Cmp(v1, 767);
            W32(v2, 1);
            v1 = v1 + 1;
            v2 = v2 + 4;
        } while ((cr2 & 2) == 0);
        L_B1824:;
    }

    public static void sprite_set_layer(int a1, int a2)
    {
        int v1 = 0, cr1 = 0, v2 = 0, v3 = 0;
        v1 = 255 - a2;
        if (a2 == -1) goto L_B18A0;
        if ((a2 & 4096) != 0)
        {
            v3 = spr_get_layer(I32(a1));
            v1 = v3 - RotL(RotL(a2, 19) & 0x7FFFFFFF, 13);
        }
        cr1 = Cmp(v1, 255);
        v2 = 255;
        if (v1 < 0) goto L_B18B8;
        if ((cr1 & 4) == 0) goto L_B18BC;
        L_B1890:;
        spr_set_layer(I32(a1), v2);
        L_B18A0:;
        return;
        L_B18B8:;
        v1 = 0;
        L_B18BC:;
        v2 = v1;
        goto L_B1890;
    }

    public static void sprite_put(int a1, int a2, int a3, int a4, int a5, int a6, int a7, int a8, int a9, int a10, int a11)
    {
        spr_set_rect(I32(a1), (short)a2, (short)a3, (short)a4, (short)a5);
        spr_set_src(I32(a1), a7 & 0xFFFF, a8 & 0xFFFF, a9 & 0xFFFF, a10 & 0xFFFF);
        sprite_set_layer(a1, a6);
        sprite_show(a1, a11);
    }

    public static int scene25_fade_plate(int s, int a3, int a4, int a5)
    {
        int v1 = 0;
        if (a4 == 1)
        {
            if (a5 == 2) goto L_B1AD4;
            if (a5 == 3) goto L_B1AD4;
            if (a5 == 1)
            {
                W32(a3 + 8, a5);
                a5 = 10;
                goto L_B19D8;
            }
            if (a5 <= 4095)
            {
                a5 = 10;
                goto L_B19D8;
            }
            a5 = 0;
            W32(a3 + 8, a4);
            goto L_B19D8;
        }
        if (a4 <= 1)
        {
            if (a4 != 0) goto L_B19D4;
            a5 = 10;
            W32(a3 + 28, a4);
            W32(a3 + 56, a4);
            W32(a3 + 52, a4);
            W32(a3 + 48, a4);
            W32(a3 + 44, a4);
            W32(a3 + 40, a4);
            W32(a3 + 36, a4);
            W32(a3 + 32, a4);
            goto L_B19D8;
        }
        if (a4 == 2)
        {
            v1 = I32(a3 + 8) - 1;
            W32(a3 + 8, v1);
            if (v1 > 0) goto L_B19D4;
            W32(a3 + 8, 0);
            if ((uint)(a5 - 1) <= 2U) goto L_B19D8;
            if (a5 > 4095) goto L_B19D8;
            goto L_B19D4;
        }
        if (a4 == 5)
        {
            sprite_put(s + 2544, 0, 0, 1280, 720, I32(a3 + 16), 0, 0, 1280, 720, 1);
            spr_set_colour(I32(s + 2544), 255, 255, 255, U8(a3 + 15));
            return 0;
        }
        L_B19D4:;
        a5 = 0;
        L_B19D8:;
        return a5;
        L_B1AD4:;
        W32(a3 + 8, a4);
        return 10;
    }

    public static int draw_icon(int s, int a3, int a4, int a5, int a6, int a8, int a9)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0;
        int sp = Enter(304);
        v1 = a4 * 4;
        v2 = a6;
        v3 = a8;
        memcpy(sp + 144, 0x24DC00, 72);
        v4 = U16(a4 * 8 + (sp + 144) + 6);
        v5 = U16(a4 * 8 + (sp + 144));
        v6 = U16(a4 * 8 + (sp + 144) + 2);
        v7 = U16(a4 * 8 + (sp + 144) + 4);
        if ((I32(s + v1 + 10400) & 240) == 0)
        {
            v8 = a9;
            if (I32(a9 + 20) != a4) goto L_B1BF8;
            v5 = v5 + v7;
            if (a4 != 4) goto L_B1BF8;
            v5 = 552;
            v6 = 0;
            goto L_B1BF8;
        }
        v5 = v5 + v7 * 2;
        if ((uint)a4 <= 8U)
        {
            switch (a4)
            {
                case 0: case 2:
                    v2 = v2 - 1;
                    goto L_B1BF0;
                case 1: case 6: case 7:
                    goto L_B1BF0;
                case 3:
                    v2 = v2 + 2;
                    goto L_B1BF0;
                case 4:
                    v2 = v2 - 11;
                    v5 = 600;
                    v6 = 544;
                    goto L_B1BF0;
                case 5:
                    v2 = v2 + 7;
                    goto L_B1BF0;
                case 8:
                    v2 = v2 - 3;
                    goto L_B1BF0;
            }
            Leave(304); return 0;
        }
        L_B1BF0:;
        v3 = v3 + 2;
        v8 = a9;
        L_B1BF8:;
        v9 = a5 * 4 + 128;
        v10 = v2 - v7 / 2;
        sprite_put(s + v9 + 4, v10, 700 - v4, v7, v4, v3, v5, v6, v7, v4, 1);
        spr_set_colour(I32(s + v9 + 4), 255, 255, 255, U8(v8 + 15));
        v11 = a3 * 4 + 128;
        sprite_put(s + v11 + 4, v10 + 36, 176, 48, 20, v3 + 4, ((I32(s + v1 + 10400) & 240) - 1 >> 31 & 48) + 416, 40, 48, 20, 0);
        spr_set_colour(I32(s + v11 + 4), 255, 255, 255, 0);
        Leave(304);
        return 1;
    }

    public static void petal_step(int a1, int a2, int a3, int a4, int a5, int a6, int a7)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0;
        int v29 = 0, v30 = 0;
        L_B1E2C:;
        if ((uint)a3 <= 6U)
        {
            switch (a3)
            {
                case 0:
                    goto L_B1FD0;
                case 1:
                    v17 = rand();
                    W32(a1 + 32, 0);
                    W8(a1 + 28, 1);
                    W32(a1 + 20, 1);
                    W32(a1 + 24, 1);
                    v18 = v17 / 10;
                    W32(a1 + 16, v17 - v18 * 10 + 10);
                    goto L_B1FD0;
                case 2:
                    v23 = rand();
                    v24 = v23 / 1280;
                    W32(a1, v23 - v24 * 1280 + 12);
                    v25 = rand();
                    W32(a1 + 4, v25 % 360 + 360);
                    v26 = rand();
                    W32(a1 + 8, v26 % 2);
                    v27 = rand();
                    v28 = v27 / 3;
                    W32(a1 + 12, -5 - (v27 - v28 * 3));
                    v29 = rand();
                    W32(a1 + 20, 2);
                    W32(a1 + 32, a2);
                    W8(a1 + 28, 1);
                    W32(a1 + 24, 1);
                    v30 = v29 / 10;
                    W32(a1 + 16, v29 - v30 * 10 + 10);
                    if (a2 == 0) goto L_B1FD0;
                    v9 = a2;
                    v10 = 24;
                    v11 = I32(a1 + 4);
                    v12 = I32(a1);
                    v13 = 24;
                    v14 = 24;
                    v15 = -1;
                    v16 = 292;
                    goto L_B1F9C;
                case 3:
                    goto L_B1E6C;
                case 4:
                    v19 = rand();
                    v20 = v19 / 3;
                    v21 = v19 - v20 * 3;
                    v22 = v21 ^ 2;
                    a3 = ((v22 >> 31) - (v22 >> 31 ^ v22) >> 31 & -2) + 3;
                    if (v21 != 1) goto L_B1E2C;
                    a3 = 2;
                    goto L_B1E2C;
                case 5:
                    W32(a1 + 8, 8);
                    W32(a1 + 20, 5);
                    W8(a1 + 28, 1);
                    W32(a1 + 24, 1);
                    W32(a1 + 32, a2);
                    sprite_put(a2, a4, a5, 120, 40, a6, 304, 432, 120, 40, a7);
                    spr_set_colour(I32(a2), 255, 255, 255, 1);
                    goto L_B1FD0;
                case 6:
                    W32(a1 + 32, 0);
                    W32(a1, 0);
                    W32(a1 + 4, 0);
                    W32(a1 + 8, 0);
                    W32(a1 + 12, 0);
                    W32(a1 + 16, 0);
                    W32(a1 + 20, 0);
                    W32(a1 + 24, 0);
                    W8(a1 + 28, 0);
                    if (a2 == 0) goto L_B1FD0;
                    sprite_show(a2, 0);
                    spr_set_colour(I32(a2), 255, 255, 255, 255);
                    goto L_B1FD0;
            }
            return;
        L_B1E6C:;
            v1 = rand();
            v2 = v1 / 1280;
            W32(a1, v1 - v2 * 1280 + 24);
            v3 = rand();
            W32(a1 + 4, v3 % 360 + 360);
            v4 = rand();
            W32(a1 + 8, v4 % 2);
            v5 = rand();
            v6 = v5 / 3;
            W32(a1 + 12, -5 - (v5 - v6 * 3));
            v7 = rand();
            W32(a1 + 20, 3);
            W32(a1 + 32, a2);
            W8(a1 + 28, 1);
            W32(a1 + 24, 1);
            v8 = v7 / 10;
            W32(a1 + 16, v7 - v8 * 10 + 10);
            if (a2 == 0) goto L_B1FD0;
            v9 = a2;
            v10 = 48;
            v11 = I32(a1 + 4);
            v12 = I32(a1);
            v13 = 48;
            v14 = 48;
            v15 = -1;
            v16 = 244;
        L_B1F9C:;
            sprite_put(v9, v12, v11, v13, v14, v15, v16, 272, v10, v10, 0);
            spr_set_colour(I32(a2), 255, 255, 255, 160);
        }
        L_B1FD0:;
    }

    public static void petal_draw(int s, int a2, int a3, int a4, int a5, int a6, int a7, int a8)
    {
        int v1 = 0, v2 = 0, n1 = 0, v3 = 0;
        if (I32(a2) != 0) goto L_B2300;
        L_B22E8:;
        return;
        L_B2300:;
        if ((uint)(a4 - 1) > 5U) goto L_B22E8;
        v1 = s + 9928;
        v2 = 0;
        n1 = 10;
        if (a3 != -1)
        {
            v2 = a3;
            if ((uint)a3 > 9U) goto L_B22E8;
            v3 = a3 * 36 + s + 9928;
            if (U8(v3 + 28) == 0) goto L_B2354;
            goto L_B22E8;
        }
        do
        {
            v3 = v1;
            v1 = v1 + 36;
            if (U8(v3 + 28) == 0) goto L_B234C;
            v2 = v2 + 1;
            n1 = n1 - 1;
        } while (n1 != 0);
        L_B2344:;
        goto L_B22E8;
        L_B234C:;
        if (v2 == -1) goto L_B2344;
        L_B2354:;
        petal_step(v3, a2 + v2 * 4, a4, a5, a6, a7, a8);
        goto L_B22E8;
    }

    public static int draw_yaku_row(int a2, int a3, int a4, int a5, int a6, int a7, int a8, int a9, int a10)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0;
        int v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0, n1 = 0, v40 = 0, v41 = 0;
        int v42 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0, v51 = 0, v52 = 0, v53 = 0, v54 = 0, v55 = 0;
        int sp = Enter(304);
        v1 = I32(a8);
        v2 = I32(0x326638);
        W32(sp + 144, I32(I32(a4) * 4 + v2));
        if (v1 > 13) goto L_B2778;
        v3 = a2 + 14664;
        v4 = a3 + 108;
        v5 = I32(v4);
        if (v5 != 0) goto L_B25E0;
        v6 = a3 + 28;
        v7 = I32(v6);
        L_B2474:;
        if (v7 != 0)
        {
            v8 = a3 + 24;
            v9 = I32(v8);
            if (v9 != 0)
            {
                v26 = I32(a9);
                if (v26 < 0) goto L_B400C;
                if ((uint)v26 > 63U) goto L_B2618;
                switch (v26)
                {
                    case 0:
                        goto L_B5CF8;
                    case 1:
                        goto L_B5D1C;
                    case 2:
                        goto L_B5C14;
                    case 3:
                        goto L_B5CAC;
                    case 4:
                        goto L_B5AFC;
                    case 5:
                        goto L_B5C60;
                    case 6:
                        goto L_B4C6C;
                    case 7:
                        goto L_B4018;
                    case 8:
                        goto L_B5D40;
                    case 9:
                        goto L_B5D8C;
                    case 10:
                        goto L_B5DD8;
                    case 11:
                        goto L_B5DFC;
                    case 12:
                        goto L_B5E20;
                    case 13:
                        goto L_B5E44;
                    case 14:
                        goto L_B5E90;
                    case 15:
                        goto L_B5EDC;
                    case 16:
                        goto L_B5F28;
                    case 17:
                        goto L_B5F74;
                    case 18:
                        goto L_B5FC0;
                    case 19:
                        goto L_B600C;
                    case 20:
                        goto L_B6058;
                    case 21:
                        goto L_B609C;
                    case 22:
                        goto L_B60E0;
                    case 23:
                        goto L_B6124;
                    case 24:
                        goto L_B6168;
                    case 25:
                        goto L_B61AC;
                    case 26:
                        goto L_B5B48;
                    case 27:
                        goto L_B5ABC;
                    case 28:
                        goto L_B5B8C;
                    case 29:
                        goto L_B5BD0;
                    case 30:
                        goto L_B61F0;
                    case 31:
                        goto L_B6234;
                    case 32:
                        goto L_B6278;
                    case 33:
                        goto L_B62C4;
                    case 34:
                        goto L_B6308;
                    case 35:
                        goto L_B6324;
                    case 36:
                        goto L_B6370;
                    case 37:
                        goto L_B63B4;
                    case 38:
                        goto L_B63F8;
                    case 39:
                        goto L_B643C;
                    case 40:
                        goto L_B6480;
                    case 41:
                        goto L_B64C4;
                    case 42:
                        goto L_B6508;
                    case 43:
                        goto L_B654C;
                    case 44:
                        goto L_B6590;
                    case 45:
                        goto L_B65D4;
                    case 46: case 47: case 50: case 51: case 52: case 55: case 56: case 57: case 58: case 59:
                        goto L_B2618;
                    case 48:
                        goto L_B6618;
                    case 49:
                        goto L_B663C;
                    case 53:
                        goto L_B6660;
                    case 54:
                        goto L_B6684;
                    case 60:
                        goto L_B66A8;
                    case 61:
                        goto L_B66F4;
                    case 62:
                        goto L_B6740;
                    case 63:
                        goto L_B678C;
                }
                Leave(304); return 0;
            }
        }
        v10 = a3 + 88;
        v11 = I32(v10);
        if (v11 == 3)
        {
            v28 = I32(a9);
            if (v28 < 0) goto L_B59DC;
            if ((uint)v28 > 63U) goto L_B2618;
            switch (v28)
            {
                case 0:
                    goto L_B58C0;
                case 1:
                    goto L_B58E4;
                case 2:
                    goto L_B508C;
                case 3:
                    goto L_B50D8;
                case 4:
                    goto L_B5990;
                case 5:
                    goto L_B5124;
                case 6:
                    goto L_B5170;
                case 7:
                    goto L_B51C0;
                case 8:
                    goto L_B5208;
                case 9:
                    goto L_B5254;
                case 10:
                    goto L_B52A0;
                case 11:
                    goto L_B52C4;
                case 12:
                    goto L_B52E8;
                case 13:
                    goto L_B530C;
                case 14:
                    goto L_B5358;
                case 15:
                    goto L_B53A4;
                case 16:
                    goto L_B53F0;
                case 17:
                    goto L_B543C;
                case 18:
                    goto L_B5488;
                case 19:
                    goto L_B54D4;
                case 20:
                    goto L_B5520;
                case 21:
                    goto L_B5564;
                case 22:
                    goto L_B5A34;
                case 23:
                    goto L_B55A8;
                case 24:
                    goto L_B55EC;
                case 25:
                    goto L_B5630;
                case 26:
                    goto L_B594C;
                case 27:
                    goto L_B59F4;
                case 28:
                    goto L_B5908;
                case 29:
                    goto L_B5674;
                case 30:
                    goto L_B56B8;
                case 31:
                    goto L_B56FC;
                case 32:
                    goto L_B5740;
                case 33:
                    goto L_B578C;
                case 34:
                    goto L_B57D0;
                case 35:
                    goto L_B57EC;
                case 36:
                    goto L_B5838;
                case 37:
                    goto L_B587C;
                case 38:
                    goto L_B4CB4;
                case 39:
                    goto L_B5048;
                case 40:
                    goto L_B4FC0;
                case 41:
                    goto L_B5004;
                case 42:
                    goto L_B4EB0;
                case 43:
                    goto L_B4EF4;
                case 44:
                    goto L_B4F38;
                case 45:
                    goto L_B4F7C;
                case 46: case 47: case 50: case 51: case 52: case 55: case 56: case 57: case 58: case 59:
                    goto L_B2618;
                case 48:
                    goto L_B4CF8;
                case 49:
                    goto L_B4D1C;
                case 53:
                    goto L_B4D40;
                case 54:
                    goto L_B4D64;
                case 60:
                    goto L_B4D88;
                case 61:
                    goto L_B4DD4;
                case 62:
                    goto L_B4E20;
                case 63:
                    goto L_B4E6C;
            }
            Leave(304); return 0;
        }
        v12 = a3 + 92;
        v13 = I32(v12);
        if (v13 == 6)
        {
            v27 = I32(a9);
            if (v27 < 0) goto L_B82E8;
            if ((uint)v27 > 63U) goto L_B2618;
            switch (v27)
            {
                case 0:
                    goto L_B7588;
                case 1:
                    goto L_B75AC;
                case 2:
                    goto L_B814C;
                case 3:
                    goto L_B75D0;
                case 4:
                    goto L_B8264;
                case 5:
                    goto L_B761C;
                case 6:
                    goto L_B7668;
                case 7:
                    goto L_B76B8;
                case 8:
                    goto L_B7700;
                case 9:
                    goto L_B774C;
                case 10:
                    goto L_B7798;
                case 11:
                    goto L_B7A7C;
                case 12:
                    goto L_B7A0C;
                case 13:
                    goto L_B7A30;
                case 14:
                    goto L_B77BC;
                case 15:
                    goto L_B7808;
                case 16:
                    goto L_B7854;
                case 17:
                    goto L_B78A0;
                case 18:
                    goto L_B78EC;
                case 19:
                    goto L_B7938;
                case 20:
                    goto L_B7984;
                case 21:
                    goto L_B79C8;
                case 22:
                    goto L_B7AA4;
                case 23:
                    goto L_B82B0;
                case 24:
                    goto L_B7AE4;
                case 25:
                    goto L_B7B28;
                case 26:
                    goto L_B8220;
                case 27:
                    goto L_B8300;
                case 28:
                    goto L_B8198;
                case 29:
                    goto L_B81DC;
                case 30:
                    goto L_B7B6C;
                case 31:
                    goto L_B7BB0;
                case 32:
                    goto L_B7BF4;
                case 33:
                    goto L_B7C40;
                case 34:
                    goto L_B7C84;
                case 35:
                    goto L_B7CA0;
                case 36:
                    goto L_B7CEC;
                case 37:
                    goto L_B7D30;
                case 38:
                    goto L_B7D74;
                case 39:
                    goto L_B7DB8;
                case 40:
                    goto L_B7DFC;
                case 41:
                    goto L_B7E40;
                case 42:
                    goto L_B7E84;
                case 43:
                    goto L_B7EC8;
                case 44:
                    goto L_B7F0C;
                case 45:
                    goto L_B7F50;
                case 46: case 47: case 50: case 51: case 52: case 55: case 56: case 57: case 58: case 59:
                    goto L_B2618;
                case 48:
                    goto L_B7F94;
                case 49:
                    goto L_B7FB8;
                case 53:
                    goto L_B7FDC;
                case 54:
                    goto L_B8000;
                case 60:
                    goto L_B8024;
                case 61:
                    goto L_B8070;
                case 62:
                    goto L_B80BC;
                case 63:
                    goto L_B8108;
            }
            Leave(304); return 0;
        }
        v14 = I32(a9);
        if (v14 < 0) goto L_B2E1C;
        if ((uint)v14 > 63U) goto L_B2618;
        switch (v14)
        {
            case 0:
                goto L_B3CF4;
            case 1:
                goto L_B3DA8;
            case 2:
                goto L_B3254;
            case 3:
                goto L_B32EC;
            case 4:
                goto L_B3080;
            case 5:
                goto L_B32A0;
            case 6:
                goto L_B3D18;
            case 7:
                goto L_B333C;
            case 8:
                goto L_B3E5C;
            case 9:
                goto L_B38D4;
            case 10:
                goto L_B3920;
            case 11:
                goto L_B3944;
            case 12:
                goto L_B3968;
            case 13:
                goto L_B398C;
            case 14:
                goto L_B39D8;
            case 15:
                goto L_B3A24;
            case 16:
                goto L_B3A70;
            case 17:
                goto L_B3ABC;
            case 18:
                goto L_B3B08;
            case 19:
                goto L_B3B54;
            case 20:
                goto L_B3BA0;
            case 21:
                goto L_B3BE4;
            case 22:
                goto L_B3C2C;
            case 23:
                goto L_B3C70;
            case 24:
                goto L_B3CB0;
            case 25:
                goto L_B368C;
            case 26:
                goto L_B313C;
            case 27:
                goto L_B2E28;
            case 28:
                goto L_B31CC;
            case 29:
                goto L_B3210;
            case 30:
                goto L_B3D64;
            case 31:
                goto L_B3DCC;
            case 32:
                goto L_B3E10;
            case 33:
                goto L_B348C;
            case 34:
                goto L_B34D0;
            case 35:
                goto L_B34EC;
            case 36:
                goto L_B3538;
            case 37:
                goto L_B357C;
            case 38:
                goto L_B35C0;
            case 39:
                goto L_B3604;
            case 40:
                goto L_B3648;
            case 41:
                goto L_B36D0;
            case 42:
                goto L_B3714;
            case 43:
                goto L_B3758;
            case 44:
                goto L_B379C;
            case 45:
                goto L_B37E0;
            case 46: case 47: case 50: case 51: case 52: case 55: case 56: case 57: case 58: case 59:
                goto L_B2618;
            case 48:
                goto L_B3824;
            case 49:
                goto L_B3848;
            case 53:
                goto L_B386C;
            case 54:
                goto L_B3384;
            case 60:
                goto L_B33A8;
            case 61:
                goto L_B33F4;
            case 62:
                goto L_B3440;
            case 63:
                goto L_B3890;
        }
        Leave(304); return 0;
        L_B25E0:;
        v6 = a3 + 28;
        v7 = I32(v6);
        if (v7 == 0) goto L_B2624;
        v15 = a3 + 24;
        v16 = I32(v15);
        if (v16 == 0) goto L_B2624;
        v17 = I32(a9);
        if (v17 < 0) goto L_B5A6C;
        if ((uint)v17 <= 63U)
        {
            switch (v17)
            {
                case 0:
                    goto L_B7128;
                case 1:
                    goto L_B714C;
                case 2:
                    goto L_B69CC;
                case 3:
                    goto L_B7090;
                case 4:
                    goto L_B68B4;
                case 5:
                    goto L_B70DC;
                case 6:
                    goto L_B6820;
                case 7:
                    goto L_B67D4;
                case 8:
                    goto L_B6A18;
                case 9:
                    goto L_B6A64;
                case 10:
                    goto L_B7280;
                case 11:
                    goto L_B72A4;
                case 12:
                    goto L_B72C8;
                case 13:
                    goto L_B72EC;
                case 14:
                    goto L_B7338;
                case 15:
                    goto L_B7384;
                case 16:
                    goto L_B73D0;
                case 17:
                    goto L_B741C;
                case 18:
                    goto L_B7468;
                case 19:
                    goto L_B74B4;
                case 20:
                    goto L_B7500;
                case 21:
                    goto L_B7544;
                case 22:
                    goto L_B7170;
                case 23:
                    goto L_B71B4;
                case 24:
                    goto L_B71F8;
                case 25:
                    goto L_B723C;
                case 26:
                    goto L_B6900;
                case 27:
                    goto L_B5A78;
                case 28:
                    goto L_B6944;
                case 29:
                    goto L_B6988;
                case 30:
                    goto L_B6AB0;
                case 31:
                    goto L_B6AF4;
                case 32:
                    goto L_B6B38;
                case 33:
                    goto L_B6B84;
                case 34:
                    goto L_B6BC8;
                case 35:
                    goto L_B6BE4;
                case 36:
                    goto L_B6C30;
                case 37:
                    goto L_B6C74;
                case 38:
                    goto L_B6CB8;
                case 39:
                    goto L_B6CFC;
                case 40:
                    goto L_B6D40;
                case 41:
                    goto L_B6D84;
                case 42:
                    goto L_B6DC8;
                case 43:
                    goto L_B6E0C;
                case 44:
                    goto L_B6E50;
                case 45:
                    goto L_B6E94;
                case 46: case 47: case 50: case 51: case 52: case 55: case 56: case 57: case 58: case 59:
                    goto L_B2618;
                case 48:
                    goto L_B6ED8;
                case 49:
                    goto L_B6EFC;
                case 53:
                    goto L_B6F20;
                case 54:
                    goto L_B6F44;
                case 60:
                    goto L_B6F68;
                case 61:
                    goto L_B6FB4;
                case 62:
                    goto L_B7000;
                case 63:
                    goto L_B704C;
            }
            Leave(304); return 0;
        }
        L_B2618:;
        v18 = 0;
        L_B261C:;
        v19 = v18 & 0xFF;
        goto L_B27E4;
        L_B2624:;
        v20 = a3 + 20;
        v21 = I32(v20);
        if (v21 != 0)
        {
            v25 = I32(a9);
            if (v25 < 0) goto L_B3180;
            if ((uint)v25 > 63U) goto L_B2618;
            switch (v25)
            {
                case 0:
                    goto L_B432C;
                case 1:
                    goto L_B4350;
                case 2:
                    goto L_B4060;
                case 3:
                    goto L_B40AC;
                case 4:
                    goto L_B3EF4;
                case 5:
                    goto L_B3EAC;
                case 6:
                    goto L_B4C1C;
                case 7:
                    goto L_B40FC;
                case 8:
                    goto L_B4144;
                case 9:
                    goto L_B4190;
                case 10:
                    goto L_B41DC;
                case 11:
                    goto L_B4200;
                case 12:
                    goto L_B4224;
                case 13:
                    goto L_B4248;
                case 14:
                    goto L_B4294;
                case 15:
                    goto L_B42E0;
                case 16:
                    goto L_B48CC;
                case 17:
                    goto L_B4918;
                case 18:
                    goto L_B4964;
                case 19:
                    goto L_B49B0;
                case 20:
                    goto L_B49FC;
                case 21:
                    goto L_B4A40;
                case 22:
                    goto L_B4A84;
                case 23:
                    goto L_B4AC8;
                case 24:
                    goto L_B4B0C;
                case 25:
                    goto L_B4B50;
                case 26:
                    goto L_B3F40;
                case 27:
                    goto L_B318C;
                case 28:
                    goto L_B3F84;
                case 29:
                    goto L_B3FC8;
                case 30:
                    goto L_B4B94;
                case 31:
                    goto L_B4BD8;
                case 32:
                    goto L_B44E4;
                case 33:
                    goto L_B4530;
                case 34:
                    goto L_B4574;
                case 35:
                    goto L_B4590;
                case 36:
                    goto L_B45DC;
                case 37:
                    goto L_B4620;
                case 38:
                    goto L_B4664;
                case 39:
                    goto L_B46A8;
                case 40:
                    goto L_B46EC;
                case 41:
                    goto L_B4730;
                case 42:
                    goto L_B4774;
                case 43:
                    goto L_B47B8;
                case 44:
                    goto L_B47FC;
                case 45:
                    goto L_B4840;
                case 46: case 47: case 50: case 51: case 52: case 55: case 56: case 57: case 58: case 59:
                    goto L_B2618;
                case 48:
                    goto L_B4884;
                case 49:
                    goto L_B48A8;
                case 53:
                    goto L_B4374;
                case 54:
                    goto L_B4398;
                case 60:
                    goto L_B43BC;
                case 61:
                    goto L_B4408;
                case 62:
                    goto L_B4454;
                case 63:
                    goto L_B44A0;
            }
            Leave(304); return 0;
        }
        v22 = a3 + 24;
        v23 = I32(v22);
        if (v23 == 0) goto L_B2474;
        v24 = I32(a9);
        if (v24 < 0) goto L_B6868;
        if ((uint)v24 > 63U) goto L_B2618;
        switch (v24)
        {
            case 0:
                goto L_B877C;
            case 1:
                goto L_B87A0;
            case 2:
                goto L_B84A4;
            case 3:
                goto L_B853C;
            case 4:
                goto L_B838C;
            case 5:
                goto L_B85D8;
            case 6:
                goto L_B8344;
            case 7:
                goto L_B858C;
            case 8:
                goto L_B84F0;
            case 9:
                goto L_B8730;
            case 10:
                goto L_B87C4;
            case 11:
                goto L_B87E8;
            case 12:
                goto L_B880C;
            case 13:
                goto L_B8830;
            case 14:
                goto L_B887C;
            case 15:
                goto L_B88C8;
            case 16:
                goto L_B8914;
            case 17:
                goto L_B8960;
            case 18:
                goto L_B89AC;
            case 19:
                goto L_B89F8;
            case 20:
                goto L_B8A44;
            case 21:
                goto L_B8A88;
            case 22:
                goto L_B8620;
            case 23:
                goto L_B8664;
            case 24:
                goto L_B86A8;
            case 25:
                goto L_B86EC;
            case 26:
                goto L_B83D8;
            case 27:
                goto L_B6874;
            case 28:
                goto L_B841C;
            case 29:
                goto L_B8460;
            case 30:
                goto L_B8ACC;
            case 31:
                goto L_B8B10;
            case 32:
                goto L_B8B54;
            case 33:
                goto L_B8BA0;
            case 34:
                goto L_B8BE4;
            case 35:
                goto L_B8C00;
            case 36:
                goto L_B8C4C;
            case 37:
                goto L_B8C90;
            case 38:
                goto L_B8CD4;
            case 39:
                goto L_B8D18;
            case 40:
                goto L_B8D5C;
            case 41:
                goto L_B8DA0;
            case 42:
                goto L_B8DE4;
            case 43:
                goto L_B8E28;
            case 44:
                goto L_B8E6C;
            case 45:
                goto L_B8EB0;
            case 46: case 47: case 50: case 51: case 52: case 55: case 56: case 57: case 58: case 59:
                goto L_B2618;
            case 48:
                goto L_B8EF4;
            case 49:
                goto L_B8F18;
            case 53:
                goto L_B8F3C;
            case 54:
                goto L_B8F60;
            case 60:
                goto L_B8F84;
            case 61:
                goto L_B8FD0;
            case 62:
                goto L_B901C;
            case 63:
                goto L_B9068;
        }
        Leave(304); return 0;
        L_B2778:;
        sprite_put(sp + 144, a5 + 30, a6, 117, 37, a7, 949, 999, 117, 37, 1);
        spr_set_colour(I32(sp + 144), 255, 255, 255, 255);
        v19 = 0;
        W32(a4, I32(a4) + 1);
        L_B27E4:;
        return Leave(304, v19);
        L_B2E1C:;
        W32(a9, 27);
        v5 = I32(v4);
        L_B2E28:;
        if (v5 == 0) goto L_B3080;
        v29 = 259;
        W32(a9, 4);
        W32(I32(a10) * 4 + v3, 120);
        W32(a10, I32(a10) + 1);
        L_B2E64:;
        v30 = a7;
        v31 = a6;
        v32 = sp + 144;
        sprite_put(sp + 144, a5, a6, 117, 37, a7, 949, v29, 117, 37, 1);
        v33 = -1;
        v34 = 0;
        spr_set_colour(I32(sp + 144), 255, 255, 255, 255);
        L_B2ED0:;
        v18 = 1;
        v35 = I32(a4) + 1;
        W32(a4, v35);
        W32(a8, I32(a8) + 1);
        W32(sp + 144, I32(v35 * 4 + v2));
        if ((uint)v33 > 1U) goto L_B261C;
        if (v34 == 2) goto L_B9170;
        v36 = I32(a3 + 40);
        v37 = I32(a3 + 44);
        v38 = 0;
        v39 = I32(a3 + 48);
        n1 = 8;
        do
        {
            v40 = I32(v38 + a2 + 14728);
            if (v40 != -1)
            {
                W32(a2 + I32(a10) * 4 + 14664, v40);
                W32(a10, I32(a10) + 1);
            }
            v38 = v38 + 4;
            n1 = n1 - 1;
        } while (n1 != 0);
        v41 = v36 + v37 + v39;
        L_B2F78:;
        v42 = v41 >> 31;
        v43 = I32(0x24DC6C);
        v44 = I32(0x24DC4C);
        v45 = I32(0x24DC50);
        v46 = I32(2415700);
        v47 = I32(0x24DC58);
        v48 = I32(0x24DC5C);
        v49 = I32(0x24DC60);
        v50 = I32(0x24DC64);
        v51 = I32(2415720);
        W32(sp + 148, I32(0x24DC48));
        W32(sp + 152, v44);
        W32(sp + 156, v45);
        W32(sp + 160, v46);
        W32(sp + 164, v47);
        W32(sp + 168, v48);
        W32(sp + 172, v49);
        W32(sp + 176, v50);
        W32(sp + 180, v51);
        W32(sp + 184, v43);
        if (v41 > 9)
        {
            sprite_put(v32, a5 + 80, v31, 26, 36, v30, I32(v32 + ((MulHi(v41, 0x66666667) >> 2) - v42) * 4 + 4), 1036, 26, 36, 1);
            spr_set_colour(I32(sp + 144), 255, 255, 255, 255);
            v54 = I32(a4) + 1;
            W32(a4, v54);
            W32(sp + 144, I32(v54 * 4 + v2));
        }
        v52 = (MulHi(v41, 0x66666667) >> 2) - v42;
        sprite_put(v32, a5 + 104, v31, 26, 36, v30, I32(v32 + (v41 - v52 * 10) * 4 + 4), 1036, 26, 36, 1);
        spr_set_colour(I32(sp + 144), 255, 255, 255, 255);
        v19 = 1;
        W32(a4, I32(a4) + 1);
        goto L_B27E4;
        L_B3080:;
        if (I32(a3 + 16) == 0) goto L_B313C;
        v34 = 0;
        W32(a9, 26);
        v53 = 111;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 910);
        W32(a10, I32(a10) + 1);
        L_B30C8:;
        v30 = a7;
        v32 = sp + 144;
        v31 = a6;
        sprite_put(sp + 144, a5, a6, 214, 37, a7, 1066, v53, 214, 37, 1);
        if (I32(a3 + 244) != 0)
        {
            spr_set_rect(I32(sp + 144), (short)a5, (short)a6, 139, 37);
        }
        spr_set_colour(I32(sp + 144), 255, 255, 255, 255);
        goto L_B2ED0;
        L_B313C:;
        if (I32(a3 + 104) == 0) goto L_B31CC;
        v29 = 222;
        W32(a9, 28);
        W32(I32(a10) * 4 + v3, 140);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B3180:;
        W32(a9, 27);
        v5 = I32(v4);
        L_B318C:;
        if (v5 == 0) goto L_B3EA8;
        v29 = 259;
        W32(a9, 5);
        W32(I32(a10) * 4 + v3, 120);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B31CC:;
        if (I32(a3 + 112) != 0)
        {
            v29 = 296;
            W32(a9, 29);
            W32(I32(a10) * 4 + v3, 150);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        L_B3210:;
        if (I32(a3 + 116) != 0)
        {
            v29 = 333;
            W32(a9, 2);
            W32(I32(a10) * 4 + v3, 160);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        L_B3254:;
        if (I32(a3 + 8) != 0)
        {
            v34 = 0;
            W32(a9, 5);
            v53 = 37;
            v33 = -1;
            W32(I32(a10) * 4 + v3, 170);
            W32(a10, I32(a10) + 1);
            goto L_B30C8;
        }
        L_B32A0:;
        if (I32(a3 + 20) != 0)
        {
            v34 = 0;
            W32(a9, 3);
            v53 = 148;
            v33 = -1;
            W32(I32(a10) * 4 + v3, 180);
            W32(a10, I32(a10) + 1);
            goto L_B30C8;
        }
        L_B32EC:;
        if (I32(a3 + 12) != 0)
        {
            v34 = 0;
            W32(a9, 7);
            v53 = 74;
            v33 = -1;
            W32(I32(a10) * 4 + v3, 190);
            W32(a10, I32(a10) + 1);
            goto L_B30C8;
        }
        v7 = I32(v6);
        L_B333C:;
        if (v7 == 0) goto L_B3D18;
        v34 = 0;
        W32(a9, 6);
        v53 = 222;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 200);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B3384:;
        if (I32(a3 + 216) == 0) goto L_B3824;
        v34 = 0;
        v53 = 740;
        v33 = -1;
        W32(a9, 48);
        goto L_B30C8;
        L_B33A8:;
        if (I32(a3 + 240) == 0) goto L_B34EC;
        v34 = 0;
        W32(a9, 35);
        v53 = 777;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 740);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B33F4:;
        if (I32(a3 + 244) == 0) goto L_B3758;
        v34 = 0;
        W32(a9, 43);
        v53 = 814;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 640);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B3440:;
        if (I32(a3 + 248) == 0) goto L_B3D64;
        v34 = 0;
        W32(a9, 30);
        v53 = 851;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 750);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B348C:;
        if (I32(a3 + 132) == 0) goto L_B3890;
        v29 = 481;
        W32(a9, 63);
        W32(I32(a10) * 4 + v3, 740);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B34D0:;
        if (I32(a3 + 136) == 0) goto L_B3384;
        v29 = 518;
        W32(a9, 54);
        goto L_B2E64;
        L_B34EC:;
        if (I32(a3 + 140) == 0) goto L_B33F4;
        W32(a9, 61);
        v29 = 555;
        W32(I32(a10) * 4 + v3, 630);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B3538:;
        if (I32(a3 + 144) == 0) goto L_B36D0;
        v29 = 592;
        W32(a9, 41);
        W32(I32(a10) * 4 + v3, 670);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B357C:;
        if (I32(a3 + 148) == 0) goto L_B3DCC;
        v29 = 629;
        W32(a9, 31);
        W32(I32(a10) * 4 + v3, 660);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B35C0:;
        if (I32(a3 + 152) == 0) goto L_B3538;
        v29 = 666;
        W32(a9, 36);
        W32(I32(a10) * 4 + v3, 650);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B3604:;
        if (I32(a3 + 156) == 0) goto L_B3440;
        v29 = 703;
        W32(a9, 62);
        W32(I32(a10) * 4 + v3, 700);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B3648:;
        if (I32(a3 + 160) == 0) goto L_B3604;
        v29 = 740;
        W32(a9, 39);
        W32(I32(a10) * 4 + v3, 690);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B368C:;
        if (I32(a3 + 100) == 0) goto L_B3A24;
        v29 = 185;
        W32(a9, 15);
        W32(I32(a10) * 4 + v3, 930);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B36D0:;
        if (I32(a3 + 164) == 0) goto L_B3648;
        v29 = 777;
        W32(a9, 40);
        W32(I32(a10) * 4 + v3, 680);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B3714:;
        if (I32(a3 + 168) == 0) goto L_B3E10;
        v29 = 814;
        W32(a9, 32);
        W32(I32(a10) * 4 + v3, 620);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B3758:;
        if (I32(a3 + 172) == 0) goto L_B35C0;
        v29 = 851;
        W32(a9, 38);
        W32(I32(a10) * 4 + v3, 640);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B379C:;
        if (I32(a3 + 176) != 0)
        {
            v29 = 888;
            W32(a9, 45);
            W32(I32(a10) * 4 + v3, 600);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        L_B37E0:;
        if (I32(a3 + 180) == 0) goto L_B3714;
        v29 = 925;
        W32(a9, 42);
        W32(I32(a10) * 4 + v3, 610);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B3824:;
        if (I32(a3 + 192) == 0) goto L_B386C;
        v34 = 0;
        v53 = 629;
        v33 = -1;
        W32(a9, 53);
        goto L_B30C8;
        L_B3848:;
        if (I32(a3 + 196) == 0) goto L_B2618;
        v34 = 0;
        v53 = 666;
        v33 = -1;
        W32(a9, 255);
        goto L_B30C8;
        L_B386C:;
        if (I32(a3 + 212) == 0) goto L_B3848;
        v34 = 0;
        v53 = 703;
        v33 = -1;
        W32(a9, 49);
        goto L_B30C8;
        L_B3890:;
        if (I32(a3 + 252) == 0) goto L_B357C;
        v29 = 629;
        W32(a9, 37);
        W32(I32(a10) * 4 + v3, 660);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B38D4:;
        if (I32(a3 + 36) == 0) goto L_B3C28;
        v34 = 0;
        W32(a9, 22);
        v53 = 296;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 360);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B3920:;
        if (I32(a3 + 40) != 0)
        {
            v34 = 1;
            v53 = 333;
            v33 = 0;
            W32(a9, 1);
            goto L_B30C8;
        }
        L_B3944:;
        if (I32(a3 + 44) != 0)
        {
            v34 = 1;
            v53 = 333;
            v33 = 0;
            W32(a9, 1);
            goto L_B30C8;
        }
        L_B3968:;
        if (I32(a3 + 48) == 0) goto L_B3DA8;
        v34 = 1;
        v53 = 333;
        v33 = 0;
        W32(a9, 1);
        goto L_B30C8;
        L_B398C:;
        if (I32(a3 + 52) == 0) goto L_B3BA0;
        v34 = 0;
        W32(a9, 20);
        v53 = 370;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 920);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B39D8:;
        if (I32(a3 + 56) == 0) goto L_B3B08;
        v34 = 0;
        W32(a9, 18);
        v53 = 407;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 300);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B3A24:;
        if (I32(a3 + 60) == 0) goto L_B3ABC;
        v34 = 0;
        W32(a9, 17);
        v53 = 444;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 260);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B3A70:;
        if (I32(a3 + 64) == 0) goto L_B3B54;
        v34 = 0;
        W32(a9, 19);
        v53 = 481;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 880);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B3ABC:;
        if (I32(a3 + 68) == 0) goto L_B3A70;
        v34 = 0;
        W32(a9, 16);
        v53 = 518;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 270);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B3B08:;
        if (I32(a3 + 72) == 0) goto L_B3BE4;
        v34 = 0;
        W32(a9, 21);
        v53 = 555;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 310);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B3B54:;
        if (I32(a3 + 76) == 0) goto L_B39D8;
        v34 = 0;
        W32(a9, 14);
        v53 = 592;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 290);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B3BA0:;
        if (I32(a3 + 80) == 0) goto L_B368C;
        v29 = 0;
        W32(a9, 25);
        W32(I32(a10) * 4 + v3, 240);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B3BE4:;
        if (I32(a3 + 84) == 0) goto L_B3CB0;
        v29 = 37;
        W32(a9, 24);
        W32(I32(a10) * 4 + v3, 320);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B3C28:;
        v11 = I32(v10);
        L_B3C2C:;
        if (v11 != 0)
        {
            v29 = 74;
            W32(a9, 23);
            W32(I32(a10) * 4 + v3, 370);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        v13 = I32(v12);
        L_B3C70:;
        if (v13 == 0) goto L_B3920;
        v29 = 111;
        W32(a9, 10);
        W32(I32(a10) * 4 + v3, 380);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B3CB0:;
        if (I32(a3 + 96) == 0) goto L_B38D4;
        v29 = 148;
        W32(a9, 9);
        W32(I32(a10) * 4 + v3, 350);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B3CF4:;
        if (I32(a3) == 0) goto L_B379C;
        v34 = 2;
        v53 = 0;
        v33 = 1;
        W32(a9, 44);
        goto L_B30C8;
        L_B3D18:;
        if (I32(a3 + 24) == 0) goto L_B3E5C;
        v34 = 0;
        W32(a9, 8);
        v53 = 185;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 210);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B3D64:;
        if (I32(a3 + 120) == 0) goto L_B348C;
        v29 = 370;
        W32(a9, 33);
        W32(I32(a10) * 4 + v3, 710);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B3DA8:;
        if (I32(a3 + 4) == 0) goto L_B3CF4;
        v34 = 2;
        v53 = 0;
        v33 = 1;
        W32(a9, 44);
        goto L_B30C8;
        L_B3DCC:;
        if (I32(a3 + 124) == 0) goto L_B34D0;
        v29 = 407;
        W32(a9, 34);
        W32(I32(a10) * 4 + v3, 730);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B3E10:;
        if (I32(a3 + 128) == 0) goto L_B33A8;
        W32(a9, 60);
        v29 = 444;
        W32(I32(a10) * 4 + v3, 750);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B3E5C:;
        if (I32(a3 + 32) == 0) goto L_B398C;
        v34 = 0;
        W32(a9, 13);
        v53 = 259;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 220);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B3EA8:;
        v21 = I32(v20);
        L_B3EAC:;
        if (v21 != 0)
        {
            v34 = 0;
            W32(a9, 4);
            v53 = 148;
            v33 = -1;
            W32(I32(a10) * 4 + v3, 180);
            W32(a10, I32(a10) + 1);
            goto L_B30C8;
        }
        L_B3EF4:;
        if (I32(a3 + 16) != 0)
        {
            v34 = 0;
            W32(a9, 26);
            v53 = 111;
            v33 = -1;
            W32(I32(a10) * 4 + v3, 910);
            W32(a10, I32(a10) + 1);
            goto L_B30C8;
        }
        L_B3F40:;
        if (I32(a3 + 104) != 0)
        {
            v29 = 222;
            W32(a9, 28);
            W32(I32(a10) * 4 + v3, 140);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        L_B3F84:;
        if (I32(a3 + 112) != 0)
        {
            v29 = 296;
            W32(a9, 29);
            W32(I32(a10) * 4 + v3, 150);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        L_B3FC8:;
        if (I32(a3 + 116) == 0) goto L_B4060;
        v29 = 333;
        W32(a9, 2);
        W32(I32(a10) * 4 + v3, 160);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B400C:;
        W32(a9, 7);
        v7 = I32(v6);
        L_B4018:;
        if (v7 == 0) goto L_B4C68;
        v34 = 0;
        W32(a9, 6);
        v53 = 222;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 200);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B4060:;
        if (I32(a3 + 8) != 0)
        {
            v34 = 0;
            W32(a9, 3);
            v53 = 37;
            v33 = -1;
            W32(I32(a10) * 4 + v3, 170);
            W32(a10, I32(a10) + 1);
            goto L_B30C8;
        }
        L_B40AC:;
        if (I32(a3 + 12) != 0)
        {
            v34 = 0;
            W32(a9, 7);
            v53 = 74;
            v33 = -1;
            W32(I32(a10) * 4 + v3, 190);
            W32(a10, I32(a10) + 1);
            goto L_B30C8;
        }
        v7 = I32(v6);
        L_B40FC:;
        if (v7 == 0) goto L_B4C1C;
        v34 = 0;
        W32(a9, 6);
        v53 = 222;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 200);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B4144:;
        if (I32(a3 + 32) == 0) goto L_B4248;
        v34 = 0;
        W32(a9, 13);
        v53 = 259;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 220);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B4190:;
        if (I32(a3 + 36) == 0) goto L_B4A84;
        v34 = 0;
        W32(a9, 22);
        v53 = 296;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 360);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B41DC:;
        if (I32(a3 + 40) != 0)
        {
            v34 = 1;
            v53 = 333;
            v33 = 0;
            W32(a9, 1);
            goto L_B30C8;
        }
        L_B4200:;
        if (I32(a3 + 44) != 0)
        {
            v34 = 1;
            v53 = 333;
            v33 = 0;
            W32(a9, 1);
            goto L_B30C8;
        }
        L_B4224:;
        if (I32(a3 + 48) == 0) goto L_B4350;
        v34 = 1;
        v53 = 333;
        v33 = 0;
        W32(a9, 1);
        goto L_B30C8;
        L_B4248:;
        if (I32(a3 + 52) == 0) goto L_B49FC;
        v34 = 0;
        W32(a9, 20);
        v53 = 370;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 920);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B4294:;
        if (I32(a3 + 56) == 0) goto L_B4964;
        v34 = 0;
        W32(a9, 18);
        v53 = 407;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 300);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B42E0:;
        if (I32(a3 + 60) == 0) goto L_B4918;
        v34 = 0;
        W32(a9, 17);
        v53 = 444;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 260);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B432C:;
        if (I32(a3) == 0) goto L_B47FC;
        v34 = 2;
        v53 = 0;
        v33 = 1;
        W32(a9, 44);
        goto L_B30C8;
        L_B4350:;
        if (I32(a3 + 4) == 0) goto L_B432C;
        v34 = 2;
        v53 = 0;
        v33 = 1;
        W32(a9, 44);
        goto L_B30C8;
        L_B4374:;
        if (I32(a3 + 212) == 0) goto L_B48A8;
        v34 = 0;
        v53 = 703;
        v33 = -1;
        W32(a9, 49);
        goto L_B30C8;
        L_B4398:;
        if (I32(a3 + 216) == 0) goto L_B4884;
        v34 = 0;
        v53 = 740;
        v33 = -1;
        W32(a9, 48);
        goto L_B30C8;
        L_B43BC:;
        if (I32(a3 + 240) == 0) goto L_B4590;
        v34 = 0;
        W32(a9, 35);
        v53 = 777;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 740);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B4408:;
        if (I32(a3 + 244) == 0) goto L_B47B8;
        v34 = 0;
        W32(a9, 43);
        v53 = 814;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 640);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B4454:;
        if (I32(a3 + 248) == 0) goto L_B4B94;
        v34 = 0;
        W32(a9, 30);
        v53 = 851;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 750);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B44A0:;
        if (I32(a3 + 252) == 0) goto L_B4620;
        v29 = 629;
        W32(a9, 37);
        W32(I32(a10) * 4 + v3, 660);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B44E4:;
        if (I32(a3 + 128) == 0) goto L_B43BC;
        W32(a9, 60);
        v29 = 444;
        W32(I32(a10) * 4 + v3, 750);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B4530:;
        if (I32(a3 + 132) == 0) goto L_B44A0;
        v29 = 481;
        W32(a9, 63);
        W32(I32(a10) * 4 + v3, 740);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B4574:;
        if (I32(a3 + 136) == 0) goto L_B4398;
        v29 = 518;
        W32(a9, 54);
        goto L_B2E64;
        L_B4590:;
        if (I32(a3 + 140) == 0) goto L_B4408;
        W32(a9, 61);
        v29 = 555;
        W32(I32(a10) * 4 + v3, 630);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B45DC:;
        if (I32(a3 + 144) == 0) goto L_B4730;
        v29 = 592;
        W32(a9, 41);
        W32(I32(a10) * 4 + v3, 670);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B4620:;
        if (I32(a3 + 148) == 0) goto L_B4BD8;
        v29 = 629;
        W32(a9, 31);
        W32(I32(a10) * 4 + v3, 660);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B4664:;
        if (I32(a3 + 152) == 0) goto L_B45DC;
        v29 = 666;
        W32(a9, 36);
        W32(I32(a10) * 4 + v3, 650);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B46A8:;
        if (I32(a3 + 156) == 0) goto L_B4454;
        v29 = 703;
        W32(a9, 62);
        W32(I32(a10) * 4 + v3, 700);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B46EC:;
        if (I32(a3 + 160) == 0) goto L_B46A8;
        v29 = 740;
        W32(a9, 39);
        W32(I32(a10) * 4 + v3, 690);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B4730:;
        if (I32(a3 + 164) == 0) goto L_B46EC;
        v29 = 777;
        W32(a9, 40);
        W32(I32(a10) * 4 + v3, 680);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B4774:;
        if (I32(a3 + 168) == 0) goto L_B44E4;
        v29 = 814;
        W32(a9, 32);
        W32(I32(a10) * 4 + v3, 620);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B47B8:;
        if (I32(a3 + 172) == 0) goto L_B4664;
        v29 = 851;
        W32(a9, 38);
        W32(I32(a10) * 4 + v3, 640);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B47FC:;
        if (I32(a3 + 176) != 0)
        {
            v29 = 888;
            W32(a9, 45);
            W32(I32(a10) * 4 + v3, 600);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        L_B4840:;
        if (I32(a3 + 180) == 0) goto L_B4774;
        v29 = 925;
        W32(a9, 42);
        W32(I32(a10) * 4 + v3, 610);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B4884:;
        if (I32(a3 + 192) == 0) goto L_B4374;
        v34 = 0;
        v53 = 629;
        v33 = -1;
        W32(a9, 53);
        goto L_B30C8;
        L_B48A8:;
        if (I32(a3 + 196) == 0) goto L_B2618;
        v34 = 0;
        v53 = 666;
        v33 = -1;
        W32(a9, 255);
        goto L_B30C8;
        L_B48CC:;
        if (I32(a3 + 64) == 0) goto L_B49B0;
        v34 = 0;
        W32(a9, 19);
        v53 = 481;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 880);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B4918:;
        if (I32(a3 + 68) == 0) goto L_B48CC;
        v34 = 0;
        W32(a9, 16);
        v53 = 518;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 270);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B4964:;
        if (I32(a3 + 72) == 0) goto L_B4A40;
        v34 = 0;
        W32(a9, 21);
        v53 = 555;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 310);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B49B0:;
        if (I32(a3 + 76) == 0) goto L_B4294;
        v34 = 0;
        W32(a9, 14);
        v53 = 592;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 290);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B49FC:;
        if (I32(a3 + 80) == 0) goto L_B4B50;
        v29 = 0;
        W32(a9, 25);
        W32(I32(a10) * 4 + v3, 240);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B4A40:;
        if (I32(a3 + 84) == 0) goto L_B4B0C;
        v29 = 37;
        W32(a9, 24);
        W32(I32(a10) * 4 + v3, 320);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B4A84:;
        if (I32(a3 + 88) != 0)
        {
            v29 = 74;
            W32(a9, 23);
            W32(I32(a10) * 4 + v3, 370);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        L_B4AC8:;
        if (I32(a3 + 92) == 0) goto L_B41DC;
        v29 = 111;
        W32(a9, 10);
        W32(I32(a10) * 4 + v3, 380);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B4B0C:;
        if (I32(a3 + 96) == 0) goto L_B4190;
        v29 = 148;
        W32(a9, 9);
        W32(I32(a10) * 4 + v3, 350);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B4B50:;
        if (I32(a3 + 100) == 0) goto L_B42E0;
        v29 = 185;
        W32(a9, 15);
        W32(I32(a10) * 4 + v3, 930);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B4B94:;
        if (I32(a3 + 120) == 0) goto L_B4530;
        v29 = 370;
        W32(a9, 33);
        W32(I32(a10) * 4 + v3, 710);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B4BD8:;
        if (I32(a3 + 124) == 0) goto L_B4574;
        v29 = 407;
        W32(a9, 34);
        W32(I32(a10) * 4 + v3, 730);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B4C1C:;
        if (I32(a3 + 24) == 0) goto L_B4144;
        v34 = 0;
        W32(a9, 8);
        v53 = 185;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 210);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B4C68:;
        v9 = I32(v8);
        L_B4C6C:;
        if (v9 == 0) goto L_B5AB8;
        v34 = 0;
        W32(a9, 27);
        v53 = 185;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 210);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B4CB4:;
        if (I32(a3 + 152) == 0) goto L_B5838;
        v29 = 666;
        W32(a9, 36);
        W32(I32(a10) * 4 + v3, 650);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B4CF8:;
        if (I32(a3 + 192) == 0) goto L_B4D40;
        v34 = 0;
        v53 = 629;
        v33 = -1;
        W32(a9, 53);
        goto L_B30C8;
        L_B4D1C:;
        if (I32(a3 + 196) == 0) goto L_B2618;
        v34 = 0;
        v53 = 666;
        v33 = -1;
        W32(a9, 255);
        goto L_B30C8;
        L_B4D40:;
        if (I32(a3 + 212) == 0) goto L_B4D1C;
        v34 = 0;
        v53 = 703;
        v33 = -1;
        W32(a9, 49);
        goto L_B30C8;
        L_B4D64:;
        if (I32(a3 + 216) == 0) goto L_B4CF8;
        v34 = 0;
        v53 = 740;
        v33 = -1;
        W32(a9, 48);
        goto L_B30C8;
        L_B4D88:;
        if (I32(a3 + 240) == 0) goto L_B57EC;
        v34 = 0;
        W32(a9, 35);
        v53 = 777;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 740);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B4DD4:;
        if (I32(a3 + 244) == 0) goto L_B4EF4;
        v34 = 0;
        W32(a9, 43);
        v53 = 814;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 640);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B4E20:;
        if (I32(a3 + 248) == 0) goto L_B56B8;
        v34 = 0;
        W32(a9, 30);
        v53 = 851;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 750);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B4E6C:;
        if (I32(a3 + 252) == 0) goto L_B587C;
        v29 = 629;
        W32(a9, 37);
        W32(I32(a10) * 4 + v3, 660);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B4EB0:;
        if (I32(a3 + 168) == 0) goto L_B5740;
        v29 = 814;
        W32(a9, 32);
        W32(I32(a10) * 4 + v3, 620);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B4EF4:;
        if (I32(a3 + 172) == 0) goto L_B4CB4;
        v29 = 851;
        W32(a9, 38);
        W32(I32(a10) * 4 + v3, 640);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B4F38:;
        if (I32(a3 + 176) != 0)
        {
            v29 = 888;
            W32(a9, 45);
            W32(I32(a10) * 4 + v3, 600);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        L_B4F7C:;
        if (I32(a3 + 180) == 0) goto L_B4EB0;
        v29 = 925;
        W32(a9, 42);
        W32(I32(a10) * 4 + v3, 610);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B4FC0:;
        if (I32(a3 + 160) == 0) goto L_B5048;
        v29 = 740;
        W32(a9, 39);
        W32(I32(a10) * 4 + v3, 690);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B5004:;
        if (I32(a3 + 164) == 0) goto L_B4FC0;
        v29 = 777;
        W32(a9, 40);
        W32(I32(a10) * 4 + v3, 680);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B5048:;
        if (I32(a3 + 156) == 0) goto L_B4E20;
        v29 = 703;
        W32(a9, 62);
        W32(I32(a10) * 4 + v3, 700);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B508C:;
        if (I32(a3 + 8) == 0) goto L_B5124;
        v34 = 0;
        W32(a9, 5);
        v53 = 37;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 170);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B50D8:;
        if (I32(a3 + 12) == 0) goto L_B51BC;
        v34 = 0;
        W32(a9, 7);
        v53 = 74;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 190);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B5124:;
        if (I32(a3 + 20) == 0) goto L_B50D8;
        v34 = 0;
        W32(a9, 3);
        v53 = 148;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 180);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B5170:;
        if (I32(a3 + 24) == 0) goto L_B5208;
        v34 = 0;
        W32(a9, 8);
        v53 = 185;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 210);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B51BC:;
        v7 = I32(v6);
        L_B51C0:;
        if (v7 == 0) goto L_B5170;
        v34 = 0;
        W32(a9, 6);
        v53 = 222;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 200);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B5208:;
        if (I32(a3 + 32) == 0) goto L_B530C;
        v34 = 0;
        W32(a9, 13);
        v53 = 259;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 220);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B5254:;
        if (I32(a3 + 36) == 0) goto L_B55A8;
        v34 = 0;
        W32(a9, 23);
        v53 = 296;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 360);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B52A0:;
        if (I32(a3 + 40) != 0)
        {
            v34 = 1;
            v53 = 333;
            v33 = 0;
            W32(a9, 1);
            goto L_B30C8;
        }
        L_B52C4:;
        if (I32(a3 + 44) != 0)
        {
            v34 = 1;
            v53 = 333;
            v33 = 0;
            W32(a9, 1);
            goto L_B30C8;
        }
        L_B52E8:;
        if (I32(a3 + 48) == 0) goto L_B58E4;
        v34 = 1;
        v53 = 333;
        v33 = 0;
        W32(a9, 1);
        goto L_B30C8;
        L_B530C:;
        if (I32(a3 + 52) == 0) goto L_B5520;
        v34 = 0;
        W32(a9, 20);
        v53 = 370;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 920);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B5358:;
        if (I32(a3 + 56) == 0) goto L_B5488;
        v34 = 0;
        W32(a9, 18);
        v53 = 407;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 300);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B53A4:;
        if (I32(a3 + 60) == 0) goto L_B543C;
        v34 = 0;
        W32(a9, 17);
        v53 = 444;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 260);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B53F0:;
        if (I32(a3 + 64) == 0) goto L_B54D4;
        v34 = 0;
        W32(a9, 19);
        v53 = 481;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 880);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B543C:;
        if (I32(a3 + 68) == 0) goto L_B53F0;
        v34 = 0;
        W32(a9, 16);
        v53 = 518;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 270);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B5488:;
        if (I32(a3 + 72) == 0) goto L_B5564;
        v34 = 0;
        W32(a9, 21);
        v53 = 555;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 310);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B54D4:;
        if (I32(a3 + 76) == 0) goto L_B5358;
        v34 = 0;
        W32(a9, 14);
        v53 = 592;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 290);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B5520:;
        if (I32(a3 + 80) == 0) goto L_B5630;
        v29 = 0;
        W32(a9, 25);
        W32(I32(a10) * 4 + v3, 240);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B5564:;
        if (I32(a3 + 84) == 0) goto L_B55EC;
        v29 = 37;
        W32(a9, 24);
        W32(I32(a10) * 4 + v3, 320);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B55A8:;
        if (I32(a3 + 92) == 0) goto L_B52A0;
        v29 = 111;
        W32(a9, 10);
        W32(I32(a10) * 4 + v3, 380);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B55EC:;
        if (I32(a3 + 96) == 0) goto L_B5254;
        v29 = 148;
        W32(a9, 9);
        W32(I32(a10) * 4 + v3, 350);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B5630:;
        if (I32(a3 + 100) == 0) goto L_B53A4;
        v29 = 185;
        W32(a9, 15);
        W32(I32(a10) * 4 + v3, 930);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B5674:;
        if (I32(a3 + 116) == 0) goto L_B508C;
        v29 = 333;
        W32(a9, 2);
        W32(I32(a10) * 4 + v3, 160);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B56B8:;
        if (I32(a3 + 120) == 0) goto L_B578C;
        v29 = 370;
        W32(a9, 33);
        W32(I32(a10) * 4 + v3, 710);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B56FC:;
        if (I32(a3 + 124) == 0) goto L_B57D0;
        v29 = 407;
        W32(a9, 34);
        W32(I32(a10) * 4 + v3, 730);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B5740:;
        if (I32(a3 + 128) == 0) goto L_B4D88;
        W32(a9, 60);
        v29 = 444;
        W32(I32(a10) * 4 + v3, 750);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B578C:;
        if (I32(a3 + 132) == 0) goto L_B4E6C;
        v29 = 481;
        W32(a9, 63);
        W32(I32(a10) * 4 + v3, 740);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B57D0:;
        if (I32(a3 + 136) == 0) goto L_B4D64;
        v29 = 518;
        W32(a9, 54);
        goto L_B2E64;
        L_B57EC:;
        if (I32(a3 + 140) == 0) goto L_B4DD4;
        W32(a9, 61);
        v29 = 555;
        W32(I32(a10) * 4 + v3, 630);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B5838:;
        if (I32(a3 + 144) == 0) goto L_B5004;
        v29 = 592;
        W32(a9, 41);
        W32(I32(a10) * 4 + v3, 670);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B587C:;
        if (I32(a3 + 148) == 0) goto L_B56FC;
        v29 = 629;
        W32(a9, 31);
        W32(I32(a10) * 4 + v3, 660);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B58C0:;
        if (I32(a3) == 0) goto L_B4F38;
        v34 = 2;
        v53 = 0;
        v33 = 1;
        W32(a9, 44);
        goto L_B30C8;
        L_B58E4:;
        if (I32(a3 + 4) == 0) goto L_B58C0;
        v34 = 2;
        v53 = 0;
        v33 = 1;
        W32(a9, 44);
        goto L_B30C8;
        L_B5908:;
        if (I32(a3 + 112) == 0) goto L_B5674;
        v29 = 296;
        W32(a9, 29);
        W32(I32(a10) * 4 + v3, 150);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B594C:;
        if (I32(a3 + 104) == 0) goto L_B5908;
        v29 = 222;
        W32(a9, 28);
        W32(I32(a10) * 4 + v3, 140);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B5990:;
        if (I32(a3 + 16) == 0) goto L_B594C;
        v34 = 0;
        W32(a9, 26);
        v53 = 111;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 910);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B59DC:;
        W32(a9, 22);
        if (I32(v10) != 0) goto L_B5A34;
        v5 = I32(v4);
        L_B59F4:;
        if (v5 == 0) goto L_B5990;
        v29 = 259;
        W32(a9, 4);
        W32(I32(a10) * 4 + v3, 120);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B5A34:;
        v29 = 74;
        W32(a9, 27);
        W32(I32(a10) * 4 + v3, 370);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B5A6C:;
        W32(a9, 27);
        v5 = I32(v4);
        L_B5A78:;
        if (v5 == 0) goto L_B67D0;
        v29 = 259;
        W32(a9, 7);
        W32(I32(a10) * 4 + v3, 120);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B5AB8:;
        v5 = I32(v4);
        L_B5ABC:;
        if (v5 != 0)
        {
            v29 = 259;
            W32(a9, 4);
            W32(I32(a10) * 4 + v3, 120);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        L_B5AFC:;
        if (I32(a3 + 16) != 0)
        {
            v34 = 0;
            W32(a9, 26);
            v53 = 111;
            v33 = -1;
            W32(I32(a10) * 4 + v3, 910);
            W32(a10, I32(a10) + 1);
            goto L_B30C8;
        }
        L_B5B48:;
        if (I32(a3 + 104) != 0)
        {
            v29 = 222;
            W32(a9, 28);
            W32(I32(a10) * 4 + v3, 140);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        L_B5B8C:;
        if (I32(a3 + 112) != 0)
        {
            v29 = 296;
            W32(a9, 29);
            W32(I32(a10) * 4 + v3, 150);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        L_B5BD0:;
        if (I32(a3 + 116) != 0)
        {
            v29 = 333;
            W32(a9, 2);
            W32(I32(a10) * 4 + v3, 160);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        L_B5C14:;
        if (I32(a3 + 8) != 0)
        {
            v34 = 0;
            W32(a9, 5);
            v53 = 37;
            v33 = -1;
            W32(I32(a10) * 4 + v3, 170);
            W32(a10, I32(a10) + 1);
            goto L_B30C8;
        }
        L_B5C60:;
        if (I32(a3 + 20) != 0)
        {
            v34 = 0;
            W32(a9, 3);
            v53 = 148;
            v33 = -1;
            W32(I32(a10) * 4 + v3, 180);
            W32(a10, I32(a10) + 1);
            goto L_B30C8;
        }
        L_B5CAC:;
        if (I32(a3 + 12) == 0) goto L_B5D40;
        v34 = 0;
        W32(a9, 8);
        v53 = 74;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 190);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B5CF8:;
        if (I32(a3) == 0) goto L_B6590;
        v34 = 2;
        v53 = 0;
        v33 = 1;
        W32(a9, 44);
        goto L_B30C8;
        L_B5D1C:;
        if (I32(a3 + 4) == 0) goto L_B5CF8;
        v34 = 2;
        v53 = 0;
        v33 = 1;
        W32(a9, 44);
        goto L_B30C8;
        L_B5D40:;
        if (I32(a3 + 32) == 0) goto L_B5E44;
        v34 = 0;
        W32(a9, 13);
        v53 = 259;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 220);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B5D8C:;
        if (I32(a3 + 36) == 0) goto L_B60E0;
        v34 = 0;
        W32(a9, 22);
        v53 = 296;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 360);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B5DD8:;
        if (I32(a3 + 40) != 0)
        {
            v34 = 1;
            v53 = 333;
            v33 = 0;
            W32(a9, 1);
            goto L_B30C8;
        }
        L_B5DFC:;
        if (I32(a3 + 44) != 0)
        {
            v34 = 1;
            v53 = 333;
            v33 = 0;
            W32(a9, 1);
            goto L_B30C8;
        }
        L_B5E20:;
        if (I32(a3 + 48) == 0) goto L_B5D1C;
        v34 = 1;
        v53 = 333;
        v33 = 0;
        W32(a9, 1);
        goto L_B30C8;
        L_B5E44:;
        if (I32(a3 + 52) == 0) goto L_B6058;
        v34 = 0;
        W32(a9, 20);
        v53 = 370;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 920);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B5E90:;
        if (I32(a3 + 56) == 0) goto L_B5FC0;
        v34 = 0;
        W32(a9, 18);
        v53 = 407;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 300);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B5EDC:;
        if (I32(a3 + 60) == 0) goto L_B5F74;
        v34 = 0;
        W32(a9, 17);
        v53 = 444;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 260);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B5F28:;
        if (I32(a3 + 64) == 0) goto L_B600C;
        v34 = 0;
        W32(a9, 19);
        v53 = 481;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 880);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B5F74:;
        if (I32(a3 + 68) == 0) goto L_B5F28;
        v34 = 0;
        W32(a9, 16);
        v53 = 518;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 270);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B5FC0:;
        if (I32(a3 + 72) == 0) goto L_B609C;
        v34 = 0;
        W32(a9, 21);
        v53 = 555;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 310);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B600C:;
        if (I32(a3 + 76) == 0) goto L_B5E90;
        v34 = 0;
        W32(a9, 14);
        v53 = 592;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 290);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B6058:;
        if (I32(a3 + 80) == 0) goto L_B61AC;
        v29 = 0;
        W32(a9, 25);
        W32(I32(a10) * 4 + v3, 240);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B609C:;
        if (I32(a3 + 84) == 0) goto L_B6168;
        v29 = 37;
        W32(a9, 24);
        W32(I32(a10) * 4 + v3, 320);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B60E0:;
        if (I32(a3 + 88) != 0)
        {
            v29 = 74;
            W32(a9, 23);
            W32(I32(a10) * 4 + v3, 370);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        L_B6124:;
        if (I32(a3 + 92) == 0) goto L_B5DD8;
        v29 = 111;
        W32(a9, 10);
        W32(I32(a10) * 4 + v3, 380);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B6168:;
        if (I32(a3 + 96) == 0) goto L_B5D8C;
        v29 = 148;
        W32(a9, 9);
        W32(I32(a10) * 4 + v3, 350);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B61AC:;
        if (I32(a3 + 100) == 0) goto L_B5EDC;
        v29 = 185;
        W32(a9, 15);
        W32(I32(a10) * 4 + v3, 930);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B61F0:;
        if (I32(a3 + 120) == 0) goto L_B62C4;
        v29 = 370;
        W32(a9, 33);
        W32(I32(a10) * 4 + v3, 710);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B6234:;
        if (I32(a3 + 124) == 0) goto L_B6308;
        v29 = 407;
        W32(a9, 34);
        W32(I32(a10) * 4 + v3, 730);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B6278:;
        if (I32(a3 + 128) == 0) goto L_B66A8;
        W32(a9, 60);
        v29 = 444;
        W32(I32(a10) * 4 + v3, 750);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B62C4:;
        if (I32(a3 + 132) == 0) goto L_B678C;
        v29 = 481;
        W32(a9, 63);
        W32(I32(a10) * 4 + v3, 740);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B6308:;
        if (I32(a3 + 136) == 0) goto L_B6684;
        v29 = 518;
        W32(a9, 54);
        goto L_B2E64;
        L_B6324:;
        if (I32(a3 + 140) == 0) goto L_B66F4;
        W32(a9, 61);
        v29 = 555;
        W32(I32(a10) * 4 + v3, 630);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B6370:;
        if (I32(a3 + 144) == 0) goto L_B64C4;
        v29 = 592;
        W32(a9, 41);
        W32(I32(a10) * 4 + v3, 670);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B63B4:;
        if (I32(a3 + 148) == 0) goto L_B6234;
        v29 = 629;
        W32(a9, 31);
        W32(I32(a10) * 4 + v3, 660);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B63F8:;
        if (I32(a3 + 152) == 0) goto L_B6370;
        v29 = 666;
        W32(a9, 36);
        W32(I32(a10) * 4 + v3, 650);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B643C:;
        if (I32(a3 + 156) == 0) goto L_B6740;
        v29 = 703;
        W32(a9, 62);
        W32(I32(a10) * 4 + v3, 700);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B6480:;
        if (I32(a3 + 160) == 0) goto L_B643C;
        v29 = 740;
        W32(a9, 39);
        W32(I32(a10) * 4 + v3, 690);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B64C4:;
        if (I32(a3 + 164) == 0) goto L_B6480;
        v29 = 777;
        W32(a9, 40);
        W32(I32(a10) * 4 + v3, 680);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B6508:;
        if (I32(a3 + 168) == 0) goto L_B6278;
        v29 = 814;
        W32(a9, 32);
        W32(I32(a10) * 4 + v3, 620);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B654C:;
        if (I32(a3 + 172) == 0) goto L_B63F8;
        v29 = 851;
        W32(a9, 38);
        W32(I32(a10) * 4 + v3, 640);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B6590:;
        if (I32(a3 + 176) != 0)
        {
            v29 = 888;
            W32(a9, 45);
            W32(I32(a10) * 4 + v3, 600);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        L_B65D4:;
        if (I32(a3 + 180) == 0) goto L_B6508;
        v29 = 925;
        W32(a9, 42);
        W32(I32(a10) * 4 + v3, 610);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B6618:;
        if (I32(a3 + 192) == 0) goto L_B6660;
        v34 = 0;
        v53 = 629;
        v33 = -1;
        W32(a9, 53);
        goto L_B30C8;
        L_B663C:;
        if (I32(a3 + 196) == 0) goto L_B2618;
        v34 = 0;
        v53 = 666;
        v33 = -1;
        W32(a9, 255);
        goto L_B30C8;
        L_B6660:;
        if (I32(a3 + 212) == 0) goto L_B663C;
        v34 = 0;
        v53 = 703;
        v33 = -1;
        W32(a9, 49);
        goto L_B30C8;
        L_B6684:;
        if (I32(a3 + 216) == 0) goto L_B6618;
        v34 = 0;
        v53 = 740;
        v33 = -1;
        W32(a9, 48);
        goto L_B30C8;
        L_B66A8:;
        if (I32(a3 + 240) == 0) goto L_B6324;
        v34 = 0;
        W32(a9, 35);
        v53 = 777;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 740);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B66F4:;
        if (I32(a3 + 244) == 0) goto L_B654C;
        v34 = 0;
        W32(a9, 43);
        v53 = 814;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 640);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B6740:;
        if (I32(a3 + 248) == 0) goto L_B61F0;
        v34 = 0;
        W32(a9, 30);
        v53 = 851;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 750);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B678C:;
        if (I32(a3 + 252) == 0) goto L_B63B4;
        v29 = 629;
        W32(a9, 37);
        W32(I32(a10) * 4 + v3, 660);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B67D0:;
        v7 = I32(v6);
        L_B67D4:;
        if (v7 != 0)
        {
            v34 = 0;
            W32(a9, 6);
            v53 = 222;
            v33 = -1;
            W32(I32(a10) * 4 + v3, 200);
            W32(a10, I32(a10) + 1);
            goto L_B30C8;
        }
        v16 = I32(v15);
        L_B6820:;
        if (v16 == 0) goto L_B68B4;
        v34 = 0;
        W32(a9, 4);
        v53 = 185;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 210);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B6868:;
        W32(a9, 27);
        v5 = I32(v4);
        L_B6874:;
        if (v5 == 0) goto L_B8340;
        v29 = 259;
        W32(a9, 6);
        W32(I32(a10) * 4 + v3, 120);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B68B4:;
        if (I32(a3 + 16) != 0)
        {
            v34 = 0;
            W32(a9, 26);
            v53 = 111;
            v33 = -1;
            W32(I32(a10) * 4 + v3, 910);
            W32(a10, I32(a10) + 1);
            goto L_B30C8;
        }
        L_B6900:;
        if (I32(a3 + 104) != 0)
        {
            v29 = 222;
            W32(a9, 28);
            W32(I32(a10) * 4 + v3, 140);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        L_B6944:;
        if (I32(a3 + 112) != 0)
        {
            v29 = 296;
            W32(a9, 29);
            W32(I32(a10) * 4 + v3, 150);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        L_B6988:;
        if (I32(a3 + 116) != 0)
        {
            v29 = 333;
            W32(a9, 2);
            W32(I32(a10) * 4 + v3, 160);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        L_B69CC:;
        if (I32(a3 + 8) == 0) goto L_B70DC;
        v34 = 0;
        W32(a9, 5);
        v53 = 37;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 170);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B6A18:;
        if (I32(a3 + 32) == 0) goto L_B72EC;
        v34 = 0;
        W32(a9, 13);
        v53 = 259;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 220);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B6A64:;
        if (I32(a3 + 36) == 0) goto L_B7170;
        v34 = 0;
        W32(a9, 22);
        v53 = 296;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 360);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B6AB0:;
        if (I32(a3 + 120) == 0) goto L_B6B84;
        v29 = 370;
        W32(a9, 33);
        W32(I32(a10) * 4 + v3, 710);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B6AF4:;
        if (I32(a3 + 124) == 0) goto L_B6BC8;
        v29 = 407;
        W32(a9, 34);
        W32(I32(a10) * 4 + v3, 730);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B6B38:;
        if (I32(a3 + 128) == 0) goto L_B6F68;
        W32(a9, 60);
        v29 = 444;
        W32(I32(a10) * 4 + v3, 750);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B6B84:;
        if (I32(a3 + 132) == 0) goto L_B704C;
        v29 = 481;
        W32(a9, 63);
        W32(I32(a10) * 4 + v3, 740);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B6BC8:;
        if (I32(a3 + 136) == 0) goto L_B6F44;
        v29 = 518;
        W32(a9, 54);
        goto L_B2E64;
        L_B6BE4:;
        if (I32(a3 + 140) == 0) goto L_B6FB4;
        W32(a9, 61);
        v29 = 555;
        W32(I32(a10) * 4 + v3, 630);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B6C30:;
        if (I32(a3 + 144) == 0) goto L_B6D84;
        v29 = 592;
        W32(a9, 41);
        W32(I32(a10) * 4 + v3, 670);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B6C74:;
        if (I32(a3 + 148) == 0) goto L_B6AF4;
        v29 = 629;
        W32(a9, 31);
        W32(I32(a10) * 4 + v3, 660);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B6CB8:;
        if (I32(a3 + 152) == 0) goto L_B6C30;
        v29 = 666;
        W32(a9, 36);
        W32(I32(a10) * 4 + v3, 650);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B6CFC:;
        if (I32(a3 + 156) == 0) goto L_B7000;
        v29 = 703;
        W32(a9, 62);
        W32(I32(a10) * 4 + v3, 700);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B6D40:;
        if (I32(a3 + 160) == 0) goto L_B6CFC;
        v29 = 740;
        W32(a9, 39);
        W32(I32(a10) * 4 + v3, 690);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B6D84:;
        if (I32(a3 + 164) == 0) goto L_B6D40;
        v29 = 777;
        W32(a9, 40);
        W32(I32(a10) * 4 + v3, 680);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B6DC8:;
        if (I32(a3 + 168) == 0) goto L_B6B38;
        v29 = 814;
        W32(a9, 32);
        W32(I32(a10) * 4 + v3, 620);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B6E0C:;
        if (I32(a3 + 172) == 0) goto L_B6CB8;
        v29 = 851;
        W32(a9, 38);
        W32(I32(a10) * 4 + v3, 640);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B6E50:;
        if (I32(a3 + 176) != 0)
        {
            v29 = 888;
            W32(a9, 45);
            W32(I32(a10) * 4 + v3, 600);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        L_B6E94:;
        if (I32(a3 + 180) == 0) goto L_B6DC8;
        v29 = 925;
        W32(a9, 42);
        W32(I32(a10) * 4 + v3, 610);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B6ED8:;
        if (I32(a3 + 192) == 0) goto L_B6F20;
        v34 = 0;
        v53 = 629;
        v33 = -1;
        W32(a9, 53);
        goto L_B30C8;
        L_B6EFC:;
        if (I32(a3 + 196) == 0) goto L_B2618;
        v34 = 0;
        v53 = 666;
        v33 = -1;
        W32(a9, 255);
        goto L_B30C8;
        L_B6F20:;
        if (I32(a3 + 212) == 0) goto L_B6EFC;
        v34 = 0;
        v53 = 703;
        v33 = -1;
        W32(a9, 49);
        goto L_B30C8;
        L_B6F44:;
        if (I32(a3 + 216) == 0) goto L_B6ED8;
        v34 = 0;
        v53 = 740;
        v33 = -1;
        W32(a9, 48);
        goto L_B30C8;
        L_B6F68:;
        if (I32(a3 + 240) == 0) goto L_B6BE4;
        v34 = 0;
        W32(a9, 35);
        v53 = 777;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 740);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B6FB4:;
        if (I32(a3 + 244) == 0) goto L_B6E0C;
        v34 = 0;
        W32(a9, 43);
        v53 = 814;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 640);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B7000:;
        if (I32(a3 + 248) == 0) goto L_B6AB0;
        v34 = 0;
        W32(a9, 30);
        v53 = 851;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 750);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B704C:;
        if (I32(a3 + 252) == 0) goto L_B6C74;
        v29 = 629;
        W32(a9, 37);
        W32(I32(a10) * 4 + v3, 660);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B7090:;
        if (I32(a3 + 12) == 0) goto L_B6A18;
        v34 = 0;
        W32(a9, 8);
        v53 = 74;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 190);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B70DC:;
        if (I32(a3 + 20) == 0) goto L_B7090;
        v34 = 0;
        W32(a9, 3);
        v53 = 148;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 180);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B7128:;
        if (I32(a3) == 0) goto L_B6E50;
        v34 = 2;
        v53 = 0;
        v33 = 1;
        W32(a9, 44);
        goto L_B30C8;
        L_B714C:;
        if (I32(a3 + 4) == 0) goto L_B7128;
        v34 = 2;
        v53 = 0;
        v33 = 1;
        W32(a9, 44);
        goto L_B30C8;
        L_B7170:;
        if (I32(a3 + 88) != 0)
        {
            v29 = 74;
            W32(a9, 23);
            W32(I32(a10) * 4 + v3, 370);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        L_B71B4:;
        if (I32(a3 + 92) == 0) goto L_B7280;
        v29 = 111;
        W32(a9, 10);
        W32(I32(a10) * 4 + v3, 380);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B71F8:;
        if (I32(a3 + 96) == 0) goto L_B6A64;
        v29 = 148;
        W32(a9, 9);
        W32(I32(a10) * 4 + v3, 350);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B723C:;
        if (I32(a3 + 100) == 0) goto L_B7384;
        v29 = 185;
        W32(a9, 15);
        W32(I32(a10) * 4 + v3, 930);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B7280:;
        if (I32(a3 + 40) != 0)
        {
            v34 = 1;
            v53 = 333;
            v33 = 0;
            W32(a9, 1);
            goto L_B30C8;
        }
        L_B72A4:;
        if (I32(a3 + 44) != 0)
        {
            v34 = 1;
            v53 = 333;
            v33 = 0;
            W32(a9, 1);
            goto L_B30C8;
        }
        L_B72C8:;
        if (I32(a3 + 48) == 0) goto L_B714C;
        v34 = 1;
        v53 = 333;
        v33 = 0;
        W32(a9, 1);
        goto L_B30C8;
        L_B72EC:;
        if (I32(a3 + 52) == 0) goto L_B7500;
        v34 = 0;
        W32(a9, 20);
        v53 = 370;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 920);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B7338:;
        if (I32(a3 + 56) == 0) goto L_B7468;
        v34 = 0;
        W32(a9, 18);
        v53 = 407;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 300);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B7384:;
        if (I32(a3 + 60) == 0) goto L_B741C;
        v34 = 0;
        W32(a9, 17);
        v53 = 444;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 260);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B73D0:;
        if (I32(a3 + 64) == 0) goto L_B74B4;
        v34 = 0;
        W32(a9, 19);
        v53 = 481;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 880);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B741C:;
        if (I32(a3 + 68) == 0) goto L_B73D0;
        v34 = 0;
        W32(a9, 16);
        v53 = 518;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 270);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B7468:;
        if (I32(a3 + 72) == 0) goto L_B7544;
        v34 = 0;
        W32(a9, 21);
        v53 = 555;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 310);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B74B4:;
        if (I32(a3 + 76) == 0) goto L_B7338;
        v34 = 0;
        W32(a9, 14);
        v53 = 592;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 290);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B7500:;
        if (I32(a3 + 80) == 0) goto L_B723C;
        v29 = 0;
        W32(a9, 25);
        W32(I32(a10) * 4 + v3, 240);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B7544:;
        if (I32(a3 + 84) == 0) goto L_B71F8;
        v29 = 37;
        W32(a9, 24);
        W32(I32(a10) * 4 + v3, 320);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B7588:;
        if (I32(a3) == 0) goto L_B7F0C;
        v34 = 2;
        v53 = 0;
        v33 = 1;
        W32(a9, 44);
        goto L_B30C8;
        L_B75AC:;
        if (I32(a3 + 4) == 0) goto L_B7588;
        v34 = 2;
        v53 = 0;
        v33 = 1;
        W32(a9, 44);
        goto L_B30C8;
        L_B75D0:;
        if (I32(a3 + 12) == 0) goto L_B76B4;
        v34 = 0;
        W32(a9, 7);
        v53 = 74;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 190);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B761C:;
        if (I32(a3 + 20) == 0) goto L_B75D0;
        v34 = 0;
        W32(a9, 3);
        v53 = 148;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 180);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B7668:;
        if (I32(a3 + 24) == 0) goto L_B7700;
        v34 = 0;
        W32(a9, 8);
        v53 = 185;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 210);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B76B4:;
        v7 = I32(v6);
        L_B76B8:;
        if (v7 == 0) goto L_B7668;
        v34 = 0;
        W32(a9, 6);
        v53 = 222;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 200);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B7700:;
        if (I32(a3 + 32) == 0) goto L_B7A30;
        v34 = 0;
        W32(a9, 13);
        v53 = 259;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 220);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B774C:;
        if (I32(a3 + 36) == 0) goto L_B7AA0;
        v34 = 0;
        W32(a9, 22);
        v53 = 296;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 360);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B7798:;
        if (I32(a3 + 40) == 0) goto L_B7A7C;
        v34 = 1;
        v53 = 333;
        v33 = 0;
        W32(a9, 1);
        goto L_B30C8;
        L_B77BC:;
        if (I32(a3 + 56) == 0) goto L_B78EC;
        v34 = 0;
        W32(a9, 18);
        v53 = 407;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 300);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B7808:;
        if (I32(a3 + 60) == 0) goto L_B78A0;
        v34 = 0;
        W32(a9, 17);
        v53 = 444;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 260);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B7854:;
        if (I32(a3 + 64) == 0) goto L_B7938;
        v34 = 0;
        W32(a9, 19);
        v53 = 481;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 880);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B78A0:;
        if (I32(a3 + 68) == 0) goto L_B7854;
        v34 = 0;
        W32(a9, 16);
        v53 = 518;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 270);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B78EC:;
        if (I32(a3 + 72) == 0) goto L_B79C8;
        v34 = 0;
        W32(a9, 21);
        v53 = 555;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 310);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B7938:;
        if (I32(a3 + 76) == 0) goto L_B77BC;
        v34 = 0;
        W32(a9, 14);
        v53 = 592;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 290);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B7984:;
        if (I32(a3 + 80) == 0) goto L_B7B28;
        v29 = 0;
        W32(a9, 25);
        W32(I32(a10) * 4 + v3, 240);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B79C8:;
        if (I32(a3 + 84) == 0) goto L_B7AE4;
        v29 = 37;
        W32(a9, 24);
        W32(I32(a10) * 4 + v3, 320);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B7A0C:;
        if (I32(a3 + 48) == 0) goto L_B75AC;
        v34 = 1;
        v53 = 333;
        v33 = 0;
        W32(a9, 1);
        goto L_B30C8;
        L_B7A30:;
        if (I32(a3 + 52) == 0) goto L_B7984;
        v34 = 0;
        W32(a9, 20);
        v53 = 370;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 920);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B7A7C:;
        if (I32(a3 + 44) == 0) goto L_B7A0C;
        v34 = 1;
        v53 = 333;
        v33 = 0;
        W32(a9, 1);
        goto L_B30C8;
        L_B7AA0:;
        v11 = I32(v10);
        L_B7AA4:;
        if (v11 == 0) goto L_B7798;
        v29 = 74;
        W32(a9, 10);
        W32(I32(a10) * 4 + v3, 370);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B7AE4:;
        if (I32(a3 + 96) == 0) goto L_B774C;
        v29 = 148;
        W32(a9, 9);
        W32(I32(a10) * 4 + v3, 350);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B7B28:;
        if (I32(a3 + 100) == 0) goto L_B7808;
        v29 = 185;
        W32(a9, 15);
        W32(I32(a10) * 4 + v3, 930);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B7B6C:;
        if (I32(a3 + 120) == 0) goto L_B7C40;
        v29 = 370;
        W32(a9, 33);
        W32(I32(a10) * 4 + v3, 710);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B7BB0:;
        if (I32(a3 + 124) == 0) goto L_B7C84;
        v29 = 407;
        W32(a9, 34);
        W32(I32(a10) * 4 + v3, 730);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B7BF4:;
        if (I32(a3 + 128) == 0) goto L_B8024;
        W32(a9, 60);
        v29 = 444;
        W32(I32(a10) * 4 + v3, 750);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B7C40:;
        if (I32(a3 + 132) == 0) goto L_B8108;
        v29 = 481;
        W32(a9, 63);
        W32(I32(a10) * 4 + v3, 740);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B7C84:;
        if (I32(a3 + 136) == 0) goto L_B8000;
        v29 = 518;
        W32(a9, 54);
        goto L_B2E64;
        L_B7CA0:;
        if (I32(a3 + 140) == 0) goto L_B8070;
        W32(a9, 61);
        v29 = 555;
        W32(I32(a10) * 4 + v3, 630);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B7CEC:;
        if (I32(a3 + 144) == 0) goto L_B7E40;
        v29 = 592;
        W32(a9, 41);
        W32(I32(a10) * 4 + v3, 670);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B7D30:;
        if (I32(a3 + 148) == 0) goto L_B7BB0;
        v29 = 629;
        W32(a9, 31);
        W32(I32(a10) * 4 + v3, 660);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B7D74:;
        if (I32(a3 + 152) == 0) goto L_B7CEC;
        v29 = 666;
        W32(a9, 36);
        W32(I32(a10) * 4 + v3, 650);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B7DB8:;
        if (I32(a3 + 156) == 0) goto L_B80BC;
        v29 = 703;
        W32(a9, 62);
        W32(I32(a10) * 4 + v3, 700);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B7DFC:;
        if (I32(a3 + 160) == 0) goto L_B7DB8;
        v29 = 740;
        W32(a9, 39);
        W32(I32(a10) * 4 + v3, 690);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B7E40:;
        if (I32(a3 + 164) == 0) goto L_B7DFC;
        v29 = 777;
        W32(a9, 40);
        W32(I32(a10) * 4 + v3, 680);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B7E84:;
        if (I32(a3 + 168) == 0) goto L_B7BF4;
        v29 = 814;
        W32(a9, 32);
        W32(I32(a10) * 4 + v3, 620);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B7EC8:;
        if (I32(a3 + 172) == 0) goto L_B7D74;
        v29 = 851;
        W32(a9, 38);
        W32(I32(a10) * 4 + v3, 640);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B7F0C:;
        if (I32(a3 + 176) != 0)
        {
            v29 = 888;
            W32(a9, 45);
            W32(I32(a10) * 4 + v3, 600);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        L_B7F50:;
        if (I32(a3 + 180) == 0) goto L_B7E84;
        v29 = 925;
        W32(a9, 42);
        W32(I32(a10) * 4 + v3, 610);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B7F94:;
        if (I32(a3 + 192) == 0) goto L_B7FDC;
        v34 = 0;
        v53 = 629;
        v33 = -1;
        W32(a9, 53);
        goto L_B30C8;
        L_B7FB8:;
        if (I32(a3 + 196) == 0) goto L_B2618;
        v34 = 0;
        v53 = 666;
        v33 = -1;
        W32(a9, 255);
        goto L_B30C8;
        L_B7FDC:;
        if (I32(a3 + 212) == 0) goto L_B7FB8;
        v34 = 0;
        v53 = 703;
        v33 = -1;
        W32(a9, 49);
        goto L_B30C8;
        L_B8000:;
        if (I32(a3 + 216) == 0) goto L_B7F94;
        v34 = 0;
        v53 = 740;
        v33 = -1;
        W32(a9, 48);
        goto L_B30C8;
        L_B8024:;
        if (I32(a3 + 240) == 0) goto L_B7CA0;
        v34 = 0;
        W32(a9, 35);
        v53 = 777;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 740);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B8070:;
        if (I32(a3 + 244) == 0) goto L_B7EC8;
        v34 = 0;
        W32(a9, 43);
        v53 = 814;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 640);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B80BC:;
        if (I32(a3 + 248) == 0) goto L_B7B6C;
        v34 = 0;
        W32(a9, 30);
        v53 = 851;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 750);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B8108:;
        if (I32(a3 + 252) == 0) goto L_B7D30;
        v29 = 629;
        W32(a9, 37);
        W32(I32(a10) * 4 + v3, 660);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B814C:;
        if (I32(a3 + 8) == 0) goto L_B761C;
        v34 = 0;
        W32(a9, 5);
        v53 = 37;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 170);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B8198:;
        if (I32(a3 + 112) != 0)
        {
            v29 = 296;
            W32(a9, 29);
            W32(I32(a10) * 4 + v3, 150);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        L_B81DC:;
        if (I32(a3 + 116) == 0) goto L_B814C;
        v29 = 333;
        W32(a9, 2);
        W32(I32(a10) * 4 + v3, 160);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B8220:;
        if (I32(a3 + 104) == 0) goto L_B8198;
        v29 = 222;
        W32(a9, 28);
        W32(I32(a10) * 4 + v3, 140);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B8264:;
        if (I32(a3 + 16) == 0) goto L_B8220;
        v34 = 0;
        W32(a9, 26);
        v53 = 111;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 910);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B82B0:;
        v29 = 111;
        W32(a9, 27);
        W32(I32(a10) * 4 + v3, 380);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B82E8:;
        W32(a9, 23);
        if (I32(v12) != 0) goto L_B82B0;
        v5 = I32(v4);
        L_B8300:;
        if (v5 == 0) goto L_B8264;
        v29 = 259;
        W32(a9, 4);
        W32(I32(a10) * 4 + v3, 120);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B8340:;
        v23 = I32(v22);
        L_B8344:;
        if (v23 != 0)
        {
            v34 = 0;
            W32(a9, 4);
            v53 = 185;
            v33 = -1;
            W32(I32(a10) * 4 + v3, 210);
            W32(a10, I32(a10) + 1);
            goto L_B30C8;
        }
        L_B838C:;
        if (I32(a3 + 16) != 0)
        {
            v34 = 0;
            W32(a9, 26);
            v53 = 111;
            v33 = -1;
            W32(I32(a10) * 4 + v3, 910);
            W32(a10, I32(a10) + 1);
            goto L_B30C8;
        }
        L_B83D8:;
        if (I32(a3 + 104) != 0)
        {
            v29 = 222;
            W32(a9, 28);
            W32(I32(a10) * 4 + v3, 140);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        L_B841C:;
        if (I32(a3 + 112) != 0)
        {
            v29 = 296;
            W32(a9, 29);
            W32(I32(a10) * 4 + v3, 150);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        L_B8460:;
        if (I32(a3 + 116) != 0)
        {
            v29 = 333;
            W32(a9, 2);
            W32(I32(a10) * 4 + v3, 160);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        L_B84A4:;
        if (I32(a3 + 8) == 0) goto L_B85D4;
        v34 = 0;
        W32(a9, 5);
        v53 = 37;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 170);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B84F0:;
        if (I32(a3 + 32) == 0) goto L_B8830;
        v34 = 0;
        W32(a9, 13);
        v53 = 259;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 220);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B853C:;
        if (I32(a3 + 12) != 0)
        {
            v34 = 0;
            W32(a9, 7);
            v53 = 74;
            v33 = -1;
            W32(I32(a10) * 4 + v3, 190);
            W32(a10, I32(a10) + 1);
            goto L_B30C8;
        }
        v7 = I32(v6);
        L_B858C:;
        if (v7 == 0) goto L_B84F0;
        v34 = 0;
        W32(a9, 8);
        v53 = 222;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 200);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B85D4:;
        v21 = I32(v20);
        L_B85D8:;
        if (v21 == 0) goto L_B853C;
        v34 = 0;
        W32(a9, 3);
        v53 = 148;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 180);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B8620:;
        if (I32(a3 + 88) != 0)
        {
            v29 = 74;
            W32(a9, 23);
            W32(I32(a10) * 4 + v3, 370);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        L_B8664:;
        if (I32(a3 + 92) == 0) goto L_B87C4;
        v29 = 111;
        W32(a9, 10);
        W32(I32(a10) * 4 + v3, 380);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B86A8:;
        if (I32(a3 + 96) == 0) goto L_B8730;
        v29 = 148;
        W32(a9, 9);
        W32(I32(a10) * 4 + v3, 350);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B86EC:;
        if (I32(a3 + 100) == 0) goto L_B88C8;
        v29 = 185;
        W32(a9, 15);
        W32(I32(a10) * 4 + v3, 930);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B8730:;
        if (I32(a3 + 36) == 0) goto L_B8620;
        v34 = 0;
        W32(a9, 22);
        v53 = 296;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 360);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B877C:;
        if (I32(a3) == 0) goto L_B8E6C;
        v34 = 2;
        v53 = 0;
        v33 = 1;
        W32(a9, 44);
        goto L_B30C8;
        L_B87A0:;
        if (I32(a3 + 4) == 0) goto L_B877C;
        v34 = 2;
        v53 = 0;
        v33 = 1;
        W32(a9, 44);
        goto L_B30C8;
        L_B87C4:;
        if (I32(a3 + 40) != 0)
        {
            v34 = 1;
            v53 = 333;
            v33 = 0;
            W32(a9, 1);
            goto L_B30C8;
        }
        L_B87E8:;
        if (I32(a3 + 44) != 0)
        {
            v34 = 1;
            v53 = 333;
            v33 = 0;
            W32(a9, 1);
            goto L_B30C8;
        }
        L_B880C:;
        if (I32(a3 + 48) == 0) goto L_B87A0;
        v34 = 1;
        v53 = 333;
        v33 = 0;
        W32(a9, 1);
        goto L_B30C8;
        L_B8830:;
        if (I32(a3 + 52) == 0) goto L_B8A44;
        v34 = 0;
        W32(a9, 20);
        v53 = 370;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 920);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B887C:;
        if (I32(a3 + 56) == 0) goto L_B89AC;
        v34 = 0;
        W32(a9, 18);
        v53 = 407;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 300);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B88C8:;
        if (I32(a3 + 60) == 0) goto L_B8960;
        v34 = 0;
        W32(a9, 17);
        v53 = 444;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 260);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B8914:;
        if (I32(a3 + 64) == 0) goto L_B89F8;
        v34 = 0;
        W32(a9, 19);
        v53 = 481;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 880);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B8960:;
        if (I32(a3 + 68) == 0) goto L_B8914;
        v34 = 0;
        W32(a9, 16);
        v53 = 518;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 270);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B89AC:;
        if (I32(a3 + 72) == 0) goto L_B8A88;
        v34 = 0;
        W32(a9, 21);
        v53 = 555;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 310);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B89F8:;
        if (I32(a3 + 76) == 0) goto L_B887C;
        v34 = 0;
        W32(a9, 14);
        v53 = 592;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 290);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B8A44:;
        if (I32(a3 + 80) == 0) goto L_B86EC;
        v29 = 0;
        W32(a9, 25);
        W32(I32(a10) * 4 + v3, 240);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B8A88:;
        if (I32(a3 + 84) == 0) goto L_B86A8;
        v29 = 37;
        W32(a9, 24);
        W32(I32(a10) * 4 + v3, 320);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B8ACC:;
        if (I32(a3 + 120) == 0) goto L_B8BA0;
        v29 = 370;
        W32(a9, 33);
        W32(I32(a10) * 4 + v3, 710);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B8B10:;
        if (I32(a3 + 124) == 0) goto L_B8BE4;
        v29 = 407;
        W32(a9, 34);
        W32(I32(a10) * 4 + v3, 730);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B8B54:;
        if (I32(a3 + 128) == 0) goto L_B8F84;
        W32(a9, 60);
        v29 = 444;
        W32(I32(a10) * 4 + v3, 750);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B8BA0:;
        if (I32(a3 + 132) == 0) goto L_B9068;
        v29 = 481;
        W32(a9, 63);
        W32(I32(a10) * 4 + v3, 740);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B8BE4:;
        if (I32(a3 + 136) == 0) goto L_B8F60;
        v29 = 518;
        W32(a9, 54);
        goto L_B2E64;
        L_B8C00:;
        if (I32(a3 + 140) == 0) goto L_B8FD0;
        W32(a9, 61);
        v29 = 555;
        W32(I32(a10) * 4 + v3, 630);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B8C4C:;
        if (I32(a3 + 144) == 0) goto L_B8DA0;
        v29 = 592;
        W32(a9, 41);
        W32(I32(a10) * 4 + v3, 670);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B8C90:;
        if (I32(a3 + 148) == 0) goto L_B8B10;
        v29 = 629;
        W32(a9, 31);
        W32(I32(a10) * 4 + v3, 660);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B8CD4:;
        if (I32(a3 + 152) == 0) goto L_B8C4C;
        v29 = 666;
        W32(a9, 36);
        W32(I32(a10) * 4 + v3, 650);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B8D18:;
        if (I32(a3 + 156) == 0) goto L_B901C;
        v29 = 703;
        W32(a9, 62);
        W32(I32(a10) * 4 + v3, 700);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B8D5C:;
        if (I32(a3 + 160) == 0) goto L_B8D18;
        v29 = 740;
        W32(a9, 39);
        W32(I32(a10) * 4 + v3, 690);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B8DA0:;
        if (I32(a3 + 164) == 0) goto L_B8D5C;
        v29 = 777;
        W32(a9, 40);
        W32(I32(a10) * 4 + v3, 680);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B8DE4:;
        if (I32(a3 + 168) == 0) goto L_B8B54;
        v29 = 814;
        W32(a9, 32);
        W32(I32(a10) * 4 + v3, 620);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B8E28:;
        if (I32(a3 + 172) == 0) goto L_B8CD4;
        v29 = 851;
        W32(a9, 38);
        W32(I32(a10) * 4 + v3, 640);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B8E6C:;
        if (I32(a3 + 176) != 0)
        {
            v29 = 888;
            W32(a9, 45);
            W32(I32(a10) * 4 + v3, 600);
            W32(a10, I32(a10) + 1);
            goto L_B2E64;
        }
        L_B8EB0:;
        if (I32(a3 + 180) == 0) goto L_B8DE4;
        v29 = 925;
        W32(a9, 42);
        W32(I32(a10) * 4 + v3, 610);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B8EF4:;
        if (I32(a3 + 192) == 0) goto L_B8F3C;
        v34 = 0;
        v53 = 629;
        v33 = -1;
        W32(a9, 53);
        goto L_B30C8;
        L_B8F18:;
        if (I32(a3 + 196) == 0) goto L_B2618;
        v34 = 0;
        v53 = 666;
        v33 = -1;
        W32(a9, 255);
        goto L_B30C8;
        L_B8F3C:;
        if (I32(a3 + 212) == 0) goto L_B8F18;
        v34 = 0;
        v53 = 703;
        v33 = -1;
        W32(a9, 49);
        goto L_B30C8;
        L_B8F60:;
        if (I32(a3 + 216) == 0) goto L_B8EF4;
        v34 = 0;
        v53 = 740;
        v33 = -1;
        W32(a9, 48);
        goto L_B30C8;
        L_B8F84:;
        if (I32(a3 + 240) == 0) goto L_B8C00;
        v34 = 0;
        W32(a9, 35);
        v53 = 777;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 740);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B8FD0:;
        if (I32(a3 + 244) == 0) goto L_B8E28;
        v34 = 0;
        W32(a9, 43);
        v53 = 814;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 640);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B901C:;
        if (I32(a3 + 248) == 0) goto L_B8ACC;
        v34 = 0;
        W32(a9, 30);
        v53 = 851;
        v33 = -1;
        W32(I32(a10) * 4 + v3, 750);
        W32(a10, I32(a10) + 1);
        goto L_B30C8;
        L_B9068:;
        if (I32(a3 + 252) == 0) goto L_B8C90;
        v29 = 629;
        W32(a9, 37);
        W32(I32(a10) * 4 + v3, 660);
        W32(a10, I32(a10) + 1);
        goto L_B2E64;
        L_B9170:;
        v41 = I32(a3) + I32(a3 + 4);
        if ((uint)v41 <= 10U)
        {
            switch (v41)
            {
                case 0:
                    goto L_B91CC;
                case 1:
                    v55 = 470;
                    goto L_B91D0;
                case 2:
                    v55 = 480;
                    goto L_B91D0;
                case 3:
                    v55 = 510;
                    goto L_B91D0;
                case 4:
                    v55 = 520;
                    goto L_B91D0;
                case 5:
                    v55 = 530;
                    goto L_B91D0;
                case 6:
                    v55 = 540;
                    goto L_B91D0;
                case 7:
                    v55 = 550;
                    goto L_B91D0;
                case 8:
                    v55 = 560;
                    goto L_B91D0;
                case 9:
                    v55 = 570;
                    goto L_B91D0;
                case 10:
                    v55 = 580;
                    goto L_B91D0;
            }
            Leave(304); return 0;
        }
        L_B91CC:;
        v55 = 590;
        L_B91D0:;
        W32(a2 + I32(a10) * 4 + 14664, v55);
        W32(a10, I32(a10) + 1);
        goto L_B2F78;
    }

    public static void draw_black_full(int a1)
    {
        sprite_put(a1 + 2544, 0, 0, 1280, 720, 254, 0, 0, 1280, 720, 1);
        spr_set_colour(I32(a1 + 2544), 255, 255, 255, 255);
    }

    public static void fade_start(int s, int a2, int a3)
    {
        if (a3 == 0)
        {
            W32(s + 10460, 255);
            goto L_B9300;
        }
        if (a3 == 1)
        {
            W32(s + 10460, 0);
        }
        L_B9300:;
        W32(s + 10464, a2);
        W32(s + 10468, a2);
        W32(s + 10472, a3);
        sprite_put(s + 2544, 0, 0, 1280, 720, 254, 0, 0, 1280, 720, 0);
    }

    public static void draw_seat_wind(int a1, int a2, int a3, int a4, int a5, int a6, int a7, int a8, int a9, int a10, int a11)
    {
        int n1 = 0, v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0;
        n1 = 4;
        v1 = a2 + 7224;
        v2 = 251;
        do
        {
            v3 = I32(v1);
            v1 = v1 + 4;
            if (v3 == a3) goto L_B93EC;
            v2 = v2 + 70;
            n1 = n1 - 1;
        } while (n1 != 0);
        v2 = 0;
        L_B93EC:;
        v4 = a9 & 0xFF;
        v5 = a10 & 0xFF;
        v6 = a11 & 0xFF;
        v7 = a8 & 0xFF;
        sprite_put(a1, a4, a5, 70, 70, a6, v2, 817, 70, 70, a7);
        v8 = a1 + 4;
        spr_set_colour(I32(a1), v4, v5, v6, v7);
        sprite_put(v8, a4 + 70, a5, 68, 70, a6, 810, 887, 68, 70, a7);
        spr_set_colour(I32(v8), v4, v5, v6, v7);
    }

    public static void draw_honba(int a1, int a2, int a3, int a4, int a5, int a6, int a7, int a8, int a9, int a10)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0;
        v1 = ~a2;
        v2 = digits_count(a2 & v1 >> 31);
        v3 = digit_at(a2 & v1 >> 31, 1);
        v4 = a9 & 0xFF;
        v5 = a10 & 0xFF;
        v6 = a8 & 0xFF;
        v7 = a7 & 0xFF;
        sprite_put(a1, a3 - 30, a4, 30, 41, a5, v3 * 30 + 254, 887, 30, 41, a6);
        v8 = a1 + 4;
        spr_set_colour(I32(a1), v6, v4, v5, v7);
        if (v2 == 2)
        {
            v9 = digit_at(a2 & v1 >> 31, 2);
            sprite_put(v8, a3 - 60, a4, 30, 41, a5, v9 * 30 + 254, 887, 30, 41, a6);
            v10 = I32(v8);
            v8 = v8 + 4;
            spr_set_colour(v10, v6, v4, v5, v7);
        }
        sprite_put(v8, a3, a4, 86, 41, a5, 610, 887, 86, 41, a6);
        spr_set_colour(I32(v8), v6, v4, v5, v7);
    }

    public static void draw_round_name(int a1, int a2, int a3, int a4, int a5, int a6, int a7, int a8, int a9, int a10, int a11, int a12)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0;
        v1 = I32(a1 + 12048);
        if (v1 == 1)
        {
            v15 = I32(a1 + 7812) ^ 3;
            goto L_B99AC;
        }
        if (v1 == 2)
        {
            v15 = I32(a1 + 7812) ^ 15;
            goto L_B99AC;
        }
        v2 = 0;
        if (v1 == 0) goto L_B99A4;
        L_B97B4:;
        if (a12 == 0) goto L_B9814;
        if (a12 == 1)
        {
            v23 = a3 / 4;
            v5 = a9 & 0xFF;
            v6 = a10 & 0xFF;
            v7 = a11 & 0xFF;
            v8 = a8 & 0xFF;
            v24 = a3 - v23 * 4;
            sprite_put(a2, a4, a5, 70, 70, a6, v23 * 70 + 251, 817, 70, 70, a7);
            v25 = a2 + 4;
            spr_set_colour(I32(a2), v5, v6, v7, v8);
            sprite_put(v25, a4 + 70, a5, 68, 70, a6, v24 * 68 + 532, 817, 68, 70, a7);
            v26 = v25 + 4;
            spr_set_colour(I32(v25), v5, v6, v7, v8);
            sprite_put(v26, a4 + 138, a5, 68, 70, a6, 804, 817, 68, 70, a7);
            v14 = I32(v26);
            goto L_B9988;
        }
        L_B97C4:;
        return;
        L_B9814:;
        if ((v2 & 0xFF) != 0)
        {
            v17 = a10 & 0xFF;
            v18 = a9 & 0xFF;
            v19 = a11 & 0xFF;
            v20 = a8 & 0xFF;
            sprite_put(a2, a4, a5, 185, 62, a6, 126, 1195, 185, 62, a7);
            v21 = a2 + 4;
            spr_set_rect(I32(a2), (short)a4, (short)a5, 180, 49);
            v22 = v21 + 4;
            spr_set_colour(I32(a2), v18, v17, v19, v20);
            sprite_show(v21, 0);
            spr_set_colour(I32(v21), v18, v17, v19, v20);
            sprite_show(v22, 0);
            spr_set_colour(I32(v22), v18, v17, v19, v20);
            goto L_B97C4;
        }
        v3 = a3 / 4;
        v4 = 66;
        if (v3 != 1)
        {
            v4 = 133;
            if (v3 != 2)
            {
                v4 = 0;
                if (v3 != 0)
                {
                    v4 = 201;
                }
            }
        }
        v5 = a9 & 0xFF;
        v6 = a10 & 0xFF;
        v7 = a11 & 0xFF;
        v8 = a8 & 0xFF;
        sprite_put(a2, a4, a5, 60, 54, a6, v4, 1077, 60, 54, a7);
        v9 = a2 + 4;
        spr_set_colour(I32(a2), v5, v6, v7, v8);
        v10 = a3 - v3 * 4;
        v11 = a4 + 60;
        v12 = 66;
        if (v10 != 1)
        {
            v12 = 131;
            if (v10 != 2)
            {
                v12 = 0;
                if (v10 != 0)
                {
                    v12 = 195;
                }
            }
        }
        sprite_put(v9, v11, a5, 60, 54, a6, v12, 1136, 60, 54, a7);
        v13 = v9 + 4;
        spr_set_colour(I32(v9), v5, v6, v7, v8);
        sprite_put(v13, v11 + 60, a5, 60, 54, a6, 261, 1136, 60, 54, a7);
        v14 = I32(v13);
        L_B9988:;
        spr_set_colour(v14, v5, v6, v7, v8);
        goto L_B97C4;
        L_B99A4:;
        v15 = I32(a1 + 7812) ^ 7;
        L_B99AC:;
        v16 = v15 >> 31;
        v2 = (v16 ^ v15) - v16 - 1 < 0 ? 1 : 0;
        goto L_B97B4;
    }

    public static void draw_button_help(int a1, int a4, int a5, int a6, int a7, int a8, int a9, int a10)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0;
        int sp = Enter(272);
        sprite_put(a1, 0, 665, 1280, 55, a4, 0, 890, 1200, 55, a5);
        v1 = Max0(a7);
        v2 = Max0(a8) & 0xFF;
        v3 = v1 & 0xFF;
        v4 = Max0(a9) & 0xFF;
        v5 = Max0(a6) & 0xFF;
        spr_set_colour(I32(a1), v3, v2, v4, v5);
        if (a10 <= 0) goto L_B9DA4;
        v6 = a1 + 4;
        v7 = 1248;
        v8 = 0;
        v9 = sp + 400;
        L_B9CF8:;
        v10 = v9;
        v9 = v9 + 8;
        v11 = I32(v10 + 4);
        v12 = RotL(RotL(v11, 17) & 0x1FFFFFF, 15);
        if (v12 == 0) goto L_B9E54;
        if ((uint)v12 <= 23U)
        {
            switch (v12)
            {
                case 0: case 11:
                    goto L_B9DA4;
                case 1:
                    v13 = 105;
                    v14 = 60;
                    v15 = 0;
                    v1 = 720;
                    goto L_B9DF8;
                case 2:
                    v13 = 225;
                    v14 = 60;
                    v15 = 105;
                    v1 = 720;
                    goto L_B9DF8;
                case 3:
                    v13 = 105;
                    v14 = 60;
                    v15 = 0;
                    v1 = 780;
                    goto L_B9DF8;
                case 4:
                    v13 = 225;
                    v14 = 60;
                    v15 = 105;
                    v1 = 780;
                    goto L_B9DF8;
                case 5:
                    v13 = 105;
                    v14 = 60;
                    v15 = 0;
                    v1 = 840;
                    goto L_B9DF8;
                case 6:
                    v13 = 225;
                    v14 = 60;
                    v15 = 105;
                    v1 = 840;
                    goto L_B9DF8;
                case 7:
                    v13 = 100;
                    v14 = 60;
                    v15 = 0;
                    v1 = 900;
                    goto L_B9DF8;
                case 8:
                    v13 = 100;
                    v14 = 60;
                    v15 = 100;
                    v1 = 900;
                    goto L_B9DF8;
                case 9:
                    v13 = 330;
                    v14 = 60;
                    v15 = 0;
                    v1 = 1020;
                    goto L_B9DF8;
                case 10:
                    v13 = 100;
                    v14 = 60;
                    v15 = 230;
                    v1 = 900;
                    goto L_B9DF8;
                case 12: case 20: case 23:
                    goto L_B9DE8;
                case 13:
                    v13 = 330;
                    v14 = 60;
                    v15 = 0;
                    v1 = 1080;
                    goto L_B9DF8;
                case 14:
                    v13 = 308;
                    v14 = 60;
                    v15 = 0;
                    v1 = 0;
                    goto L_B9DF8;
                case 15:
                    v13 = 564;
                    v14 = 60;
                    v15 = 0;
                    v1 = 1140;
                    goto L_B9DF8;
                case 16:
                    v13 = 420;
                    v14 = 60;
                    v15 = 0;
                    v1 = 1200;
                    goto L_B9DF8;
                case 17:
                    v13 = 420;
                    v14 = 60;
                    v15 = 0;
                    v1 = 1260;
                    goto L_B9DF8;
                case 18:
                    v13 = 225;
                    v14 = 60;
                    v15 = 105;
                    v1 = 960;
                    goto L_B9DF8;
                case 19:
                    v13 = 308;
                    v14 = 60;
                    v15 = 0;
                    v1 = 60;
                    goto L_B9DF8;
                case 21:
                    v13 = 308;
                    v14 = 60;
                    v15 = 0;
                    v1 = 120;
                    goto L_B9DF8;
                case 22:
                    v13 = 308;
                    v14 = 60;
                    v15 = 0;
                    v1 = 180;
                    goto L_B9DF8;
            }
            Leave(272); return;
        }
        L_B9DA4:;
        Leave(272);
        return;
        L_B9DE8:;
        v13 = 0;
        v14 = 0;
        v15 = 0;
        v1 = 0;
        L_B9DF8:;
        v7 = v7 - v13;
        sprite_put(v6, v7, 665, v13, v14, a4, v15, v1, v13, v14, a5);
        v16 = I32(v6);
        v6 = v6 + 4;
        spr_set_colour(v16, v3, v2, v4, v5);
        L_B9E54:;
        if ((v11 & 32512) == 0) goto L_B9F0C;
        if ((v11 & 256) == 0)
        {
            if ((v11 & 512) != 0) goto L_B9F2C;
            if ((v11 & 1024) != 0) goto L_B9F48;
            if ((v11 & 2048) != 0)
            {
                v15 = 98;
                v1 = 1336;
                goto L_B9EB0;
            }
            if ((v11 & 4096) == 0)
            {
                if ((v11 & 8192) != 0)
                {
                    v15 = 245;
                    v1 = 1336;
                    goto L_B9EB0;
                }
                if ((v11 & 16384) == 0) goto L_B9EB0;
                v15 = 294;
                v1 = 1336;
                goto L_B9EB0;
            }
            v15 = 147;
            v1 = 1336;
        }
        else
        {
            v15 = 196;
            v1 = 1336;
        }
        L_B9EB0:;
        v7 = v7 - 49;
        sprite_put(v6, v7, 671, 49, 46, a4, v15, v1, 49, 46, a5);
        v17 = I32(v6);
        v6 = v6 + 4;
        spr_set_colour(v17, v3, v2, v4, v5);
        L_B9F0C:;
        v8 = v8 + 1;
        if (a10 == v8) goto L_B9DA4;
        v7 = v7 - 16;
        goto L_B9CF8;
        L_B9F2C:;
        v18 = pad_confirm_swap();
        if (v18 != 0) goto L_B9F58;
        L_B9F3C:;
        v15 = 0;
        v1 = 1336;
        goto L_B9EB0;
        L_B9F48:;
        v19 = pad_confirm_swap();
        if (v19 != 0) goto L_B9F3C;
        L_B9F58:;
        v15 = 49;
        v1 = 1336;
        goto L_B9EB0;
    }

    public static int scene14_rules_confirm(int s, int g, int a3, int a4)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, cr1 = 0, v21 = 0, v22 = 0, v23 = 0;
        int sp = Enter(272);
        v1 = 10;
        if (a4 != 1)
        {
            if (a4 <= 1)
            {
                if (a4 != 0) goto L_BA184;
                v1 = 10;
                W32(a3 + 28, a4);
                W32(a3 + 20, a4);
                W32(a3 + 56, a4);
                W32(a3 + 52, a4);
                W32(a3 + 48, a4);
                W32(a3 + 44, a4);
                W32(a3 + 40, a4);
                W32(a3 + 36, a4);
                W32(a3 + 32, a4);
                goto L_BA188;
            }
            if (a4 == 2)
            {
                v2 = pad_pressed(0);
                v3 = pad_confirm_mask();
                if ((v2 & v3) == 0) goto L_BA184;
                snd_play_auto(0x255A80, 2, 2, 0, 1);
                v1 = 11;
                W32(a3, 1);
                goto L_BA188;
            }
            if (a4 == 5)
            {
                v4 = I32(a3 + 68);
                v5 = I32(a3 + 16);
                W64(sp + 128, 1);
                v6 = I32(a3 + 84);
                sprite_put(v4 * 4 + s + 132, 0, 0, 1280, 720, v5, 0, 0, 1280, 720, 1);
                v7 = v6;
                v8 = 0;
                spr_set_colour(I32(s + I32(a3 + 68) * 4 + 132), 255, 255, 255, U8(a3 + 15));
                do
                {
                    v9 = I32(a3 + 16);
                    v10 = I32(a3 + 12) & 0xFF;
                    v11 = v8 / 5;
                    v12 = v7 * 4 + s + 132;
                    v13 = v8 - v11 * 5;
                    v14 = v11 * 240 + 16;
                    v15 = v13 * 40 + 32;
                    W64(sp + 128, 1);
                    sprite_put(v12, v14, v15, 208, 28, v9, 0, 56, 208, 28, 1);
                    v16 = v12 + 4;
                    spr_set_colour(I32(v12), 255, 255, 255, v10);
                    v17 = 0;
                    v18 = 56;
                    v19 = 0;
                    if ((uint)v8 <= 9U)
                    {
                        switch (v8)
                        {
                            case 0:
                                goto L_BA3D0;
                            case 1:
                                v17 = 0;
                                v18 = 108;
                                v19 = 228;
                                goto L_BA3DC;
                            case 2:
                                v17 = 0;
                                v18 = 132;
                                v19 = 228;
                                goto L_BA3DC;
                            case 3:
                                v17 = 0;
                                v18 = 156;
                                v19 = 228;
                                goto L_BA3DC;
                            case 4:
                                v17 = 0;
                                v18 = 180;
                                v19 = 228;
                                goto L_BA3DC;
                            case 5:
                                v17 = 76;
                                v18 = 84;
                                v19 = 228;
                                goto L_BA3DC;
                            case 6:
                                v17 = 76;
                                v18 = 108;
                                v19 = 228;
                                goto L_BA3DC;
                            case 7:
                                v17 = 76;
                                v18 = 132;
                                v19 = 228;
                                goto L_BA3DC;
                            case 8:
                                v17 = 76;
                                v18 = 156;
                                v19 = 228;
                                goto L_BA3DC;
                            case 9:
                                v17 = 76;
                                v18 = 180;
                                v19 = 252;
                                goto L_BA3DC;
                        }
                        Leave(272); return 0;
                    L_BA3D0:;
                        v17 = 0;
                        v18 = 84;
                        v19 = 204;
                    }
                L_BA3DC:;
                    W64(sp + 128, 1);
                    sprite_put(v16, v14 + 20, v15 + 2, 76, 24, v9, v17, v18, 76, 24, 1);
                    spr_set_colour(I32(v16), 255, 255, 255, v10);
                    v20 = U8(v8 + g + 11941);
                    W64(sp + 128, 1);
                    v7 = v7 + 3;
                    sprite_put(v16 + 4, v14 + 112, v15 + 2, 76, 24, v9, v20 * 76, v19, 76, 24, 1);
                    spr_set_colour(I32(v16 + 4), 255, 255, 255, v10);
                    cr1 = Cmp(v8, 9);
                    v8 = v8 + 1;
                } while ((cr1 & 2) == 0);
                v21 = I32(a3 + 60);
                v22 = I32(a3 + 16);
                v23 = I32(a3 + 12);
                W64(sp + 128, 515);
                draw_button_help(v21 * 4 + s + 132, v22 + 2, 1, v23, 255, 255, 255, 1);
                v1 = 0;
                goto L_BA188;
            }
        L_BA184:;
            v1 = 0;
        }
        L_BA188:;
        return Leave(272, v1);
    }

    public static int scene5_save_stub(int s, int a3, int a4)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0;
        int sp = Enter(160);
        if (a4 == 1)
        {
            mj_saveui_stub_noop();
            Leave(160);
            return 10;
        }
        if (a4 <= 1)
        {
            if (a4 != 0) goto L_BA610;
            v1 = 10;
            W32(a3 + 28, a4);
            W32(a3 + 20, a4);
            W32(a3 + 56, a4);
            W32(a3 + 52, a4);
            W32(a3 + 48, a4);
            W32(a3 + 44, a4);
            W32(a3 + 40, a4);
            W32(a3 + 36, a4);
            W32(a3 + 32, a4);
            goto L_BA614;
        }
        if (a4 == 2)
        {
            v2 = mj_saveui_stub_busy();
            if ((v2 & 0xFF) != 0) goto L_BA610;
            v3 = mj_saveui_stub_result();
            return Leave(160, (v3 != 0 ? 1 : 0) + 30);
        }
        if (a4 == 5)
        {
            v4 = I32(a3 + 72);
            v5 = I32(a3 + 16);
            W64(sp + 128, 1);
            sprite_put(v4 * 4 + s + 132, 0, 0, 1280, 720, v5, 0, 0, 1280, 720, 1);
            spr_set_colour(I32(s + I32(a3 + 72) * 4 + 132), 255, 255, 255, U8(a3 + 15));
            v6 = I32(a3 + 60);
            v7 = I32(a3 + 16);
            v8 = I32(a3 + 12);
            W64(sp + 128, 520);
            W64(sp + 136, 257);
            draw_button_help(v6 * 4 + s + 132, v7 + 2, 1, v8, 255, 255, 255, 2);
            Leave(160);
            return 0;
        }
        L_BA610:;
        v1 = 0;
        L_BA614:;
        return Leave(160, v1);
    }

    public static int scene4_load_stub(int s, int g, int a3, int a4)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0;
        int sp = Enter(160);
        if (a4 == 1)
        {
            mj_saveui_stub_noop();
            Leave(160);
            return 10;
        }
        if (a4 <= 1)
        {
            if (a4 != 0) goto L_BA818;
            W32(a3 + 28, a4);
            W32(a3 + 20, a4);
            W32(a3 + 56, a4);
            W32(a3 + 52, a4);
            W32(a3 + 48, a4);
            W32(a3 + 44, a4);
            W32(a3 + 40, a4);
            W32(a3 + 36, a4);
            W32(a3 + 32, a4);
            v1 = 10;
            W32(a3 + 28, U8(g + 14828) + 1);
            goto L_BA81C;
        }
        if (a4 == 2)
        {
            v2 = mj_saveui_stub_busy();
            if ((v2 & 0xFF) != 0) goto L_BA818;
            v3 = mj_saveui_stub_result();
            return Leave(160, (v3 != 0 ? 1 : 0) + 11);
        }
        if (a4 == 5)
        {
            v4 = I32(a3 + 72);
            v5 = I32(a3 + 16);
            W64(sp + 128, 1);
            sprite_put(v4 * 4 + s + 132, 0, 0, 1280, 720, v5, 0, 0, 1280, 720, 1);
            spr_set_colour(I32(s + I32(a3 + 72) * 4 + 132), 255, 255, 255, U8(a3 + 15));
            v6 = I32(a3 + 60);
            v7 = I32(a3 + 16);
            v8 = I32(a3 + 12);
            W64(sp + 128, 520);
            W64(sp + 136, 257);
            draw_button_help(v6 * 4 + s + 132, v7 + 2, 1, v8, 255, 255, 255, 2);
            Leave(160);
            return 0;
        }
        L_BA818:;
        v1 = 0;
        L_BA81C:;
        return Leave(160, v1);
    }

    public static int scene2_save_stub(int s, int a3, int a4, int a5)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0;
        int sp = Enter(176);
        if (a4 == 1)
        {
            mj_saveui_stub_noop();
            Leave(176);
            return 10;
        }
        if (a4 <= 1)
        {
            if (a4 != 0) goto L_BAA34;
            v1 = 10;
            W32(a3 + 28, a4);
            W32(a3 + 20, a4);
            W32(a3 + 56, a4);
            W32(a3 + 52, a4);
            W32(a3 + 48, a4);
            W32(a3 + 44, a4);
            W32(a3 + 40, a4);
            W32(a3 + 36, a4);
            W32(a3 + 32, a4);
            goto L_BAA38;
        }
        if (a4 == 2)
        {
            v2 = mj_saveui_stub_busy();
            if ((v2 & 0xFF) != 0) goto L_BAA34;
            if (a5 == 2)
            {
                v7 = mj_saveui_stub_result();
                v1 = (v7 != 0 ? 1 : 0) + 24;
                goto L_BAA38;
            }
            if (a5 <= 2)
            {
                if (a5 != 1) goto L_BAA34;
                v6 = mj_saveui_stub_result();
                v1 = (v6 != 0 ? 1 : 0) + 22;
                goto L_BAA38;
            }
            if (a5 == 3)
            {
                v8 = mj_saveui_stub_result();
                v1 = (v8 != 0 ? 1 : 0) + 26;
                goto L_BAA38;
            }
            if (a5 != 4) goto L_BAA34;
            v3 = mj_saveui_stub_result();
            v1 = (v3 != 0 ? 1 : 0) + 35;
            goto L_BAA38;
        }
        if (a4 == 5)
        {
            v4 = I32(a3 + 72);
            v5 = I32(a3 + 16);
            W64(sp + 128, 1);
            sprite_put(v4 * 4 + s + 132, 0, 0, 1280, 720, v5, 0, 0, 1280, 720, 1);
            spr_set_colour(I32(s + I32(a3 + 72) * 4 + 132), 255, 255, 255, U8(a3 + 15));
            draw_button_help(I32(a3 + 60) * 4 + s + 132, I32(a3 + 16) + 2, 1, I32(a3 + 12), 255, 255, 255, 0);
            Leave(176);
            return 0;
        }
        L_BAA34:;
        v1 = 0;
        L_BAA38:;
        return Leave(176, v1);
    }

    public static void draw_face(int a1, int a2, int a3, int a4, int a5, int a6, int a7, int a8, int a9, int a10, int a11, int a12, int a13, int a14)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0;
        v1 = a2 * 4 + a1;
        v2 = a11 & 0xFF;
        v3 = a12 & 0xFF;
        v4 = a13 & 0xFF;
        v5 = 300;
        v6 = 0;
        if (a5 != 2)
        {
            v6 = 167;
            if (a5 != 3)
            {
                v5 = 0;
                v6 = 0;
                if (a5 == 1)
                {
                    v6 = 167;
                }
            }
        }
        v7 = a14 & 0xFF;
        if (a4 == 0)
        {
            v5 = 0;
            v6 = 0;
        }
        sprite_put(v1, a7, a8, 300, 167, a9, v5, v6, 300, 167, a10);
        spr_set_colour(I32(v1), v3, v4, v7, v2);
        if (a2 != 6)
        {
            if ((a6 & 1) != 0)
            {
                sprite_put(v1 + 4, a7, a8, 82, 162, a9 + 1, 0, ((a3 >> 31) - (a3 >> 31 ^ a3) >> 31 & 167) + 167, 82, 162, a10);
                spr_set_colour(I32(v1 + 4), v3, v4, v7, v2);
            }
        }
    }

    public static void draw_cutin(int a1, int a2, int a3, int a4, int a5)
    {
        int v1 = 0, cr1 = 0, v2 = 0, v3 = 0, v4 = 0;
        v1 = a5;
        sprite_put(a1 + 752, a3, 501, 300, 219, 30, 965, 552, 302, 222, 1);
        draw_face(I32(a2 + 88) * 4 + a1 + 132, 0, 1, I32(a2 + 68), I32(a2 + 92), 0, a3, 0, 29, 1, 255, 255, 255, 255);
        draw_face(I32(a2 + 148) * 4 + a1 + 132, 0, 2, I32(a2 + 128), I32(a2 + 152), 0, a3, 167, 29, 1, 255, 255, 255, 255);
        draw_face(I32(a2 + 208) * 4 + a1 + 132, 0, 3, I32(a2 + 188), I32(a2 + 212), 0, a3, 334, 29, 1, 255, 255, 255, 255);
        if (a4 == 0)
        {
            v1 = I32(a2 + 10848);
        }
        cr1 = Cmp(v1, 1);
        if (v1 != 1)
        {
            if ((cr1 & 4) == 0)
            {
                if (v1 != 0) goto L_BB008;
                sprite_show(a1 + 884, 0);
                return;
            }
            if (v1 == 2)
            {
                v2 = a3;
                v3 = a1 + 884;
                v4 = 167;
                goto L_BB048;
            }
            if (v1 == 3)
            {
                v2 = a3;
                v3 = a1 + 884;
                v4 = 334;
                goto L_BB048;
            }
        L_BB008:;
            return;
        }
        v2 = a3;
        v3 = a1 + 884;
        v4 = 0;
        L_BB048:;
        sprite_put(v3, v2, v4, 300, 167, 31, 972, 213, 300, 167, 1);
    }

    public static void draw_action_menu(int s, int a2)
    {
        int v1 = 0, cr1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0;
        int v14 = 0, v15 = 0, cr2 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, cr3 = 0;
        int v26 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0;
        v1 = 0;
        do
        {
            spr_set_colour(I32(s + v1 + 852), 255, 255, 255, 255);
            cr1 = Cmp(v1, 28);
            v1 = v1 + 4;
        } while ((cr1 & 2) == 0);
        if (I32(s + 7124) == 0)
        {
            v15 = 0;
            do
            {
                spr_hide(I32(v15 + s + 852));
                cr2 = Cmp(v15, 28);
                v15 = v15 + 4;
            } while ((cr2 & 2) == 0);
            return;
        }
        if (a2 == 1) goto L_BB1C8;
        if (a2 <= 1) goto L_BB4AC;
        if (a2 == 2)
        {
            v25 = 0;
            do
            {
                spr_hide(I32(s + v25 + 852));
                cr3 = Cmp(v25, 28);
                v25 = v25 + 4;
            } while ((cr3 & 2) == 0);
            return;
        }
        if (a2 == 3) goto L_BB3D0;
        L_BB1A0:;
        return;
        L_BB1C8:;
        v2 = pad_confirm_swap();
        if (v2 != 0)
        {
            v3 = 1;
            v4 = 34;
            v5 = 36;
            sprite_put(s + 852, 1020, 568, 34, 36, -1, 1172, 857, 34, 36, 1);
            v6 = 164;
            v7 = 48;
            sprite_put(s + 856, 1056, 562, 164, 48, -1, 1116, 907, 164, 48, 1);
            v8 = 1020;
            v9 = s + 860;
            v10 = 616;
            v11 = 34;
            v12 = 36;
            v13 = -1;
            v14 = 1138;
            goto L_BB274;
        }
        v3 = 1;
        v4 = 34;
        v5 = 36;
        sprite_put(s + 852, 1020, 568, 34, 36, -1, 1138, 857, 34, 36, 1);
        v6 = 164;
        v7 = 48;
        sprite_put(s + 856, 1056, 562, 164, 48, -1, 1116, 907, 164, 48, 1);
        v8 = 1020;
        v9 = s + 860;
        v10 = 616;
        v11 = 34;
        v12 = 36;
        v13 = -1;
        v14 = 1172;
        L_BB274:;
        sprite_put(v9, v8, v10, v11, v12, v13, v14, 857, v4, v5, v3);
        sprite_put(s + 864, 1056, 610, 164, 48, -1, 1116, 1052, v6, v7, v3);
        return;
        L_BB3D0:;
        v16 = pad_confirm_swap();
        if (v16 != 0)
        {
            v17 = 1;
            v18 = s + 852;
            v19 = 1020;
            v20 = 592;
            v21 = 34;
            v22 = 36;
            v23 = -1;
            v24 = 1172;
            goto L_BB404;
        }
        v17 = 1;
        v18 = s + 852;
        v19 = 1020;
        v20 = 592;
        v21 = 34;
        v22 = 36;
        v23 = -1;
        v24 = 1138;
        L_BB404:;
        sprite_put(v18, v19, v20, v21, v22, v23, v24, 857, 34, 36, v17);
        sprite_put(s + 856, 1056, 586, 164, 48, -1, 1116, 907, 164, 48, v17);
        goto L_BB1A0;
        L_BB4AC:;
        if (a2 != 0) goto L_BB1A0;
        sprite_put(s + 852, 1020, 520, 34, 36, -1, 1207, 857, 34, 36, 1);
        sprite_put(s + 856, 1056, 514, 164, 48, -1, 1116, 1004, 164, 48, 1);
        sprite_put(s + 860, 1020, 568, 34, 36, -1, 1242, 857, 34, 36, 1);
        sprite_put(s + 864, 1056, 562, 164, 48, -1, 1116, 1100, 164, 48, 1);
        v26 = pad_confirm_swap();
        if (v26 != 0)
        {
            sprite_put(s + 868, 1020, 616, 34, 36, -1, 1172, 857, 34, 36, 1);
            sprite_put(s + 872, 1056, 610, 164, 48, -1, 1116, 907, 164, 48, 1);
            v27 = 1020;
            v28 = s + 876;
            v29 = 664;
            v30 = 34;
            v31 = 36;
            v32 = -1;
            v33 = 1138;
            goto L_BB630;
        }
        sprite_put(s + 868, 1020, 616, 34, 36, -1, 1138, 857, 34, 36, 1);
        sprite_put(s + 872, 1056, 610, 164, 48, -1, 1116, 907, 164, 48, 1);
        v27 = 1020;
        v28 = s + 876;
        v29 = 664;
        v30 = 34;
        v31 = 36;
        v32 = -1;
        v33 = 1172;
        L_BB630:;
        sprite_put(v28, v27, v29, v30, v31, v32, v33, 857, 34, 36, 1);
        sprite_put(s + 880, 1056, 658, 164, 48, -1, 1116, 956, 164, 48, 1);
        goto L_BB1A0;
    }

    public static int action_menu_step(int s, int g, int a3, int a4, int a5, int a6, int a7)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, cr1 = 0;
        if (a3 == 110) goto L_BB824;
        if (a3 <= 110) goto L_BB7B8;
        if (a3 == 120) goto L_BB824;
        L_BB784:;
        v1 = 11;
        L_BB788:;
        return v1;
        L_BB7B8:;
        if (a3 == 0)
        {
            if ((uint)a4 <= 1U) goto L_BB8FC;
            if (a4 == 4) goto L_BB8FC;
            if (a4 == 2)
            {
                v19 = I32(a5);
                if (v19 == -1) goto L_BBCE4;
                if (I32(v19 * 4 + a7) == 0) goto L_BBCE4;
                v20 = I32(a6);
                if ((v20 & 35) == 0) goto L_BBCE8;
                if ((v20 & 1) != 0)
                {
                    reaction_flags_record(g, 0, 0, 1);
                    v1 = 10;
                    goto L_BB788;
                }
                if ((v20 & 34) == 0) goto L_BB784;
                v1 = 10;
                goto L_BB788;
            }
            if (a4 == 5)
            {
                snd_play_auto(0x255A80, 2, 2, 0, 1);
                v1 = 20;
                goto L_BB788;
            }
            if (a4 == 6)
            {
                snd_play_auto(0x255A80, 2, 2, 0, 1);
                v1 = 21;
                goto L_BB788;
            }
            if (a4 != 7) goto L_BB784;
            snd_play_auto(0x255A80, 2, 2, 0, 1);
            v1 = 22;
            goto L_BB788;
        }
        if (a3 != 100) goto L_BB784;
        L_BB824:;
        if (a4 != 10010)
        {
            if ((uint)(a4 - 10011) <= 1U)
            {
                v21 = ui_cursor_repeat(s + 6440, s + 6444, 2);
                if (v21 == 10) goto L_BB784;
                v22 = 0;
                v23 = I32(a5);
                v24 = v23;
                if (I32(a7) == -1) goto L_BBC5C;
                v25 = a7;
                do
                {
                    v25 = v25 + 4;
                    v22 = v22 + 1;
                } while (I32(v25) != -1);
                goto L_BBC5C;
            }
            if (a4 == 10013)
            {
                v5 = I32(a5);
                if (v5 < 0) goto L_BB784;
                if (I32(v5 * 4 + a7) == -1) goto L_BB784;
                v1 = 10;
                goto L_BB788;
            }
            if (a4 <= 10013) goto L_BB784;
            W32(a5, a4 - 10014);
            return 11;
        }
        v2 = I32(a7);
        if (v2 == -1) goto L_BB784;
        v3 = 0;
        if ((v2 & 0x800000) != 0) goto L_BBA10;
        v3 = 0;
        goto L_BB8A8;
        L_BB8A4:;
        if ((v4 & 0x800000) != 0) goto L_BBA10;
        L_BB8A8:;
        v3 = v3 + 1;
        v4 = I32(v3 * 4 + a7);
        if (v4 != -1) goto L_BB8A4;
        goto L_BB784;
        L_BB8FC:;
        v6 = ui_cursor_repeat(s + 6440, s + 6444, 2);
        if (v6 == 10) goto L_BB784;
        v7 = I32(a6);
        v8 = I32(a5);
        if ((v7 & 34) == 0)
        {
            v10 = 0;
            if (v7 != 8) goto L_BB954;
            v10 = 2;
            v16 = I32(v8 * 4 + a7);
            if ((v16 & 2) != 0) goto L_BB954;
            v10 = 4;
            if ((v16 & 4) != 0) goto L_BB954;
            v10 = v16 & 1;
            goto L_BB954;
        }
        v9 = v8;
        if (v8 == 13)
        {
            v9 = 19;
        }
        v10 = I32(g + v9 * 4 + 320);
        L_BB954:;
        v11 = I32(a5);
        if (v11 == -1) goto L_BBAB8;
        L_BB960:;
        if (a4 != 0)
        {
            if (a4 == 1)
            {
                if (v11 > 13)
                {
                    v12 = 0;
                    W32(a5, 0);
                    v7 = I32(a6);
                    goto L_BB994;
                }
                v11 = v11 + 1;
                W32(a5, v11);
                v7 = I32(a6);
                goto L_BB97C;
            }
            if (a4 != 4) goto L_BB97C;
            if (v7 != 4) goto L_BB784;
            if (I32(g + 396) == 255) goto L_BB784;
            v13 = a7 + 52;
            if (I32(v13) != 1) goto L_BB784;
            W32(a5, 13);
            goto L_BBAC8;
        }
        if (v11 <= 0) goto L_BBAB8;
        v11 = v11 - 1;
        W32(a5, v11);
        v7 = I32(a6);
        L_BB97C:;
        v12 = v11;
        v13 = a7 + 52;
        v14 = 19;
        if (v11 == 13) goto L_BB9A4;
        L_BB994:;
        v14 = v12;
        v13 = a7 + v12 * 4;
        L_BB9A4:;
        if ((v7 & 34) == 0) goto L_BBA7C;
        if (I32(v13) == 0) goto L_BB954;
        v15 = I32(g + v14 * 4 + 320);
        if (v15 == 255) goto L_BB954;
        if (v10 == v15) goto L_BB954;
        L_BB9E4:;
        if (v8 == v12) goto L_BB784;
        snd_play_auto(0x255A90, 2, 2, 0, 1);
        v1 = 11;
        goto L_BB788;
        L_BBA10:;
        snd_play_auto(0x255AA0, 2, 2, 0, 1);
        v1 = 10;
        W32(a5, v3);
        goto L_BB788;
        L_BBA7C:;
        if (v7 == 8)
        {
            v17 = I32(v13);
            v18 = 2;
            if ((v17 & 2) == 0)
            {
                v18 = 4;
                if ((v17 & 4) == 0)
                {
                    if ((v17 & 1) == 0) goto L_BB954;
                    v18 = 1;
                }
            }
            if (v18 != v10) goto L_BBA90;
            goto L_BB954;
        }
        if (I32(v13) == 0) goto L_BB954;
        L_BBA90:;
        if (I32(g + v14 * 4 + 320) != 255) goto L_BB9E4;
        v11 = I32(a5);
        if (v11 != -1) goto L_BB960;
        L_BBAB8:;
        v13 = a7 + 52;
        W32(a5, 13);
        L_BBAC8:;
        v14 = 19;
        v7 = I32(a6);
        v12 = 13;
        goto L_BB9A4;
        L_BBC3C:;
        if (a4 == 10012)
        {
            if (v22 - 1 <= v23) goto L_BBC88;
            W32(a5, v23 + 1);
            goto L_BBC78;
        }
        L_BBC44:;
        if (I32(v23 * 4 + a7) != -1)
        {
            if (v24 == v23) goto L_BB784;
            snd_play_auto(0x255AB0, 2, 2, 0, 1);
            v1 = 11;
            goto L_BB788;
        }
        L_BBC5C:;
        cr1 = Cmp(v23, 0);
        if (v23 < 0) goto L_BBC88;
        if (a4 != 10011) goto L_BBC3C;
        if ((cr1 & 2) == 0)
        {
            W32(a5, v23 - 1);
            goto L_BBC78;
        }
        W32(a5, v22 - 1);
        L_BBC78:;
        v23 = I32(a5);
        if (v23 >= 0) goto L_BBC44;
        goto L_BBC5C;
        L_BBC88:;
        v23 = 0;
        W32(a5, 0);
        goto L_BBC44;
        L_BBCE4:;
        v20 = I32(a6);
        L_BBCE8:;
        if (v20 == 8)
        {
            if (v19 < 0) goto L_BB784;
            if (I32(v19 * 4 + a7) == 0) goto L_BB784;
            v1 = 10;
            goto L_BB788;
        }
        if (I32(v19 * 4 + a7) == 0) goto L_BB784;
        if (v19 == -1) goto L_BB784;
        draw_action_menu(s, 2);
        v1 = 10;
        goto L_BB788;
    }

    public static int action_menu_call(int s, int g, int a3, int a4, int a5)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0;
        v1 = 100;
        if (a4 != 128)
        {
            v2 = a4 ^ 512;
            v1 = 110;
            if (a4 != 256)
            {
                v1 = ((v2 >> 31) - (v2 >> 31 ^ v2) >> 31 & -120) + 120;
            }
        }
        v3 = v1;
        v4 = input_read(s, v1);
        if (v4 != -1)
        {
            v5 = action_menu_step(s, g, v3, v4, a3, 0, a5);
            v6 = 10;
            if (v5 == 10) goto L_BBE6C;
        }
        v6 = -1;
        L_BBE6C:;
        return v6;
    }

    public static int action_menu_own(int s, int g, int a3, int a4, int a5)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0;
        int sp = Enter(144);
        v1 = I32(g + 7040);
        W32(sp + 216, a4);
        if (v1 == 1)
        {
            if (a4 == 2) goto L_BBF6C;
            W32(a3, 19);
            Leave(144);
            return 10;
        }
        if ((a4 & 42) != 0) goto L_BBF6C;
        L_BBEE0:;
        v2 = input_read(s, 0);
        if (v2 != -1)
        {
            v3 = action_menu_step(s, g, 0, v2, a3, sp + 216, a5);
            v4 = 20;
            if (v3 == 20) goto L_BBF48;
            if (v3 <= 20)
            {
                if (v3 != 10) goto L_BBF44;
                v5 = 10;
                goto L_BBF7C;
            }
            v4 = 21;
            if (v3 == 21) goto L_BBF48;
            v4 = 22;
            if (v3 == 22) goto L_BBF48;
        }
        L_BBF44:;
        v4 = 0;
        L_BBF48:;
        return Leave(144, v4);
        L_BBF6C:;
        if (U8(s + 7114) == 0) goto L_BBEE0;
        v5 = 10;
        L_BBF7C:;
        return Leave(144, v5);
    }

    public static void draw_call_banner(int a1, int a2, int a3, int a4)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, cr1 = 0, v19 = 0, v20 = 0, n1 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, cr2 = 0;
        int v26 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0, cr3 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, cr4 = 0, v37 = 0;
        int v38 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0, cr5 = 0, v43 = 0, v44 = 0, v45 = 0, n2 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0;
        int n3 = 0, v50 = 0, v51 = 0, v52 = 0, v53 = 0, cr6 = 0, v54 = 0;
        v1 = I32(a1 + 6464);
        if (v1 == -1)
        {
            W32(a1 + 6488, 0);
            W32(a1 + 7100, -300);
            W32(a1 + 6464, 0);
            W32(a1 + 6468, 0);
            W32(a1 + 6472, 0);
            W32(a1 + 6476, 0);
            W32(a1 + 6480, 0);
            W32(a1 + 6484, 0);
            W32(a1 + 6492, v1);
            if (a4 != 1) goto L_BC1B8;
            W32(a1 + 6456, v1);
            goto L_BC1B8;
        }
        if (a4 == 8) goto L_BC1B8;
        if (a4 == 1)
        {
            v2 = 0;
            v20 = 0;
            n1 = 4;
            do
            {
                v21 = v20 + a3;
                v20 = v20 + 4;
                v2 = v2 + (~I32(v21) != 0 ? 1 : 0);
                n1 = n1 - 1;
            } while (n1 != 0);
            if (v2 != 3) goto L_BC06C;
            W32(a2 + 14628, 1);
            goto L_BC06C;
        }
        v2 = 0;
        L_BC06C:;
        v3 = a2;
        v4 = 0;
        v5 = 0;
        v6 = 0;
        v7 = 0;
        v8 = 0;
        L_BC084:;
        if (I32(v4 * 4 + a3) == -1) goto L_BC2DC;
        if ((uint)(a4 - 9) > 1U)
        {
            if (v2 != 3)
            {
                if (v4 == 2) goto L_BC208;
                if (v4 == 3)
                {
                    v5 = 42;
                    v6 = 277;
                    goto L_BC210;
                }
                if (v4 == 1)
                {
                    v5 = 618;
                    v6 = 277;
                    goto L_BC210;
                }
                if (v4 != 0) goto L_BC210;
            }
        }
        if ((uint)a4 > 9U) goto L_BC278;
        L_BC0D8:;
        switch (a4)
        {
            case 0: case 7:
                v7 = 372;
                v8 = 774;
                goto L_BC280;
            case 1:
                v7 = 744;
                v8 = 774;
                goto L_BC280;
            case 2:
                v7 = 0;
                v8 = 774;
                goto L_BC280;
            case 3:
                v7 = 372;
                v8 = 978;
                goto L_BC280;
            case 4: case 6:
                v7 = 0;
                v8 = 978;
                goto L_BC280;
            case 5:
                v7 = 744;
                v8 = 978;
                goto L_BC280;
            case 8:
                goto L_BC278;
            case 9:
                goto L_BC340;
        }
        return;
        L_BC11C:;
        if (a4 == 5) goto L_BC724;
        if (a4 == 1) goto L_BC724;
        if (a4 == 0) goto L_BC814;
        if (a4 != 9)
        {
            v47 = voice_is_playing();
            W32(a1 + 6468, ((v47 & 0xFF) - 1 >> 31 & 0xF) + 5);
            goto L_BC1A8;
        }
        if (I32(a1 + I32(a1 + 10332) * 4 + 6476) == 1)
        {
            snd_play_auto(0x255AC0, 2, 2, 0, 1);
            v54 = I32(a1 + 10332);
            W32(a2 + v54 * 48 + 7036, 2);
            goto L_BC1A0;
        }
        snd_play_auto(0x255AC0, 2, 2, 0, 1);
        v9 = I32(a1 + 10332);
        W32(a2 + v9 * 48 + 7036, 3);
        L_BC1A0:;
        W32(a1 + 6468, 60);
        L_BC1A8:;
        W32(a1 + 7100, 0);
        W32(a1 + 6464, 1);
        L_BC1B8:;
        return;
        L_BC208:;
        v5 = 330;
        v6 = 74;
        L_BC210:;
        draw_face(I32(v3 + 28) * 4 + a1 + 132, 6, v4, I32(v3 + 8), 1, 0, v5, v6, 80, 1, 255, 255, 255, 255);
        if ((uint)a4 <= 9U) goto L_BC0D8;
        L_BC278:;
        if (a4 == 9) goto L_BC370;
        L_BC280:;
        v10 = 304;
        v11 = a1 + 1456;
        v12 = 330;
        v13 = 372;
        v14 = 204;
        v15 = 81;
        v16 = v7;
        v17 = v8;
        v18 = 372;
        L_BC2A8:;
        sprite_put(v11, v10, v12, v13, v14, v15, v16, v17, v18, 204, 1);
        spr_set_colour(I32(a1 + 1456), 255, 255, 255, 255);
        L_BC2DC:;
        cr1 = Cmp(v4, 3);
        v3 = v3 + 60;
        v4 = v4 + 1;
        if ((cr1 & 2) == 0) goto L_BC084;
        v19 = I32(a1 + 6464);
        if ((uint)v19 > 10U) goto L_BC1B8;
        switch (v19)
        {
            case 0:
                goto L_BC11C;
            case 1:
                goto L_BC614;
            case 2:
                v30 = 0;
                do
                {
                    spr_hide(I32(a1 + I32(v30 + a2 + 28) * 4 + 156));
                    cr3 = Cmp(v30, 180);
                    v30 = v30 + 60;
                } while ((cr3 & 2) == 0);
                spr_hide(I32(a1 + 1456));
                if (a4 == 100)
                {
                    v45 = 0;
                    n2 = 4;
                    W32(a1 + 6464, 4);
                    do
                    {
                        v46 = v45 + a3;
                        v45 = v45 + 4;
                        W32(v46, -1);
                        n2 = n2 - 1;
                    } while (n2 != 0);
                    goto L_BC1B8;
                }
                W32(a1 + 6464, 3);
                goto L_BC1B8;
            case 3: case 6: case 7: case 8: case 9:
                goto L_BC1B8;
            case 4:
                v26 = pad_pressed(0);
                v27 = pad_confirm_mask();
                v28 = v26 & v27;
                if (v28 != 0)
                {
                    W32(a1 + 6464, 5);
                    goto L_BC1B8;
                }
                v29 = I32(a1 + 6468) + 1;
                W32(a1 + 6468, v29);
                if (v29 <= 59) goto L_BC1B8;
                if (v29 <= 119) goto L_BC1B8;
                W32(a1 + 6468, v28);
                goto L_BC1B8;
            case 5:
                v25 = 0;
                do
                {
                    sprite_show(I32(v25 + a2 + 28) * 4 + a1 + 156, 0);
                    cr2 = Cmp(v25, 180);
                    v25 = v25 + 60;
                } while ((cr2 & 2) == 0);
                spr_hide(I32(a1 + 1456));
                goto L_BC1B8;
            case 10:
                sprite_put(a1 + 1456, 243, 248, 494, 223, -1, 0, 320, 494, 223, 1);
                spr_set_colour(I32(a1 + 1456), 255, 255, 255, 255);
                v22 = I32(a1 + 6468) - 1;
                W32(a1 + 6468, v22);
                if (v22 >= 0)
                {
                    v23 = pad_pressed(0);
                    v24 = pad_confirm_mask();
                    if ((v23 & v24) == 0) goto L_BC1B8;
                }
                W32(a1 + 6468, 1);
                W32(a1 + 6464, 11);
                goto L_BC1B8;
        }
        return;
        L_BC340:;
        v7 = 406;
        if (I32(a1 + I32(a1 + 10332) * 4 + 6476) != 1)
        {
            v7 = 0;
        }
        v8 = 1182;
        L_BC370:;
        v10 = 287;
        v11 = a1 + 1456;
        v12 = 330;
        v13 = 406;
        v14 = 204;
        v15 = 81;
        v16 = v7;
        v17 = v8;
        v18 = 406;
        goto L_BC2A8;
        L_BC614:;
        v31 = pad_pressed(0);
        v32 = pad_confirm_mask();
        if ((v31 & v32) != 0)
        {
            voice_stop();
            W32(a1 + 6468, 0);
        }
        v33 = voice_is_playing();
        if ((v33 & 0xFF) != 0) goto L_BC1B8;
        v34 = I32(a1 + 6468) - 1;
        W32(a1 + 6468, v34);
        if (v34 >= 0) goto L_BC1B8;
        W32(a1 + 6468, 20);
        W32(a1 + 6464, 2);
        if (a4 == 1) goto L_BC890;
        if (a4 == 5) goto L_BC890;
        if (a4 != 0) goto L_BC1B8;
        v35 = 0;
        if (I32(a3) != 1)
        {
            v36 = a3 + 4;
            v35 = 1;
            do
            {
                if (I32(v36) == 1) goto L_BC6B8;
                cr4 = Cmp(v35, 3);
                v36 = v36 + 4;
                v35 = v35 + 1;
            } while ((cr4 & 2) == 0);
        }
        L_BC6B8:;
        v37 = a1;
        v38 = a2;
        v39 = v35;
        v40 = 1;
        L_BC6C8:;
        bgm_for_situation(v37, v38, v39, v40);
        return;
        L_BC724:;
        v41 = a2 + 7036;
        v42 = 0;
        do
        {
            if (I32(v42 + a3) != -1)
            {
                snd_play_auto(0x255AC0, 2, 2, 0, 1);
                W32(v41, 2);
            }
            cr5 = Cmp(v42, 12);
            v41 = v41 + 48;
            v42 = v42 + 4;
        } while ((cr5 & 2) == 0);
        v43 = voice_is_playing();
        v44 = I32(a1 + 7104);
        W32(a1 + 6468, ((v43 & 0xFF) - 1 >> 31 & 70) + 10);
        if (v44 == 0) goto L_BC1A8;
        bgm_stop(a1, 20);
        goto L_BC1A8;
        L_BC814:;
        v48 = voice_is_playing();
        v49 = a3;
        n3 = 4;
        v50 = 0;
        W32(a1 + 6468, ((v48 & 0xFF) - 1 >> 31 & 70) + 10);
        do
        {
            if (I32(v49) != -1) goto L_BC860;
            v50 = v50 + 1;
            v49 = v49 + 4;
            n3 = n3 - 1;
        } while (n3 != 0);
        L_BC860:;
        v51 = ui_seat_has_theme(a1, a2, v50);
        if ((v51 & 0xFF) == 0) goto L_BC1A8;
        bgm_stop(a1, 20);
        goto L_BC1A8;
        L_BC890:;
        v52 = 0;
        if (I32(a3) == -1)
        {
            v53 = a3 + 4;
            v52 = 1;
            do
            {
                if (I32(v53) != -1) goto L_BC8C8;
                cr6 = Cmp(v52, 3);
                v53 = v53 + 4;
                v52 = v52 + 1;
            } while ((cr6 & 2) == 0);
        }
        L_BC8C8:;
        v37 = a1;
        v38 = a2;
        v39 = v52;
        v40 = 2;
        goto L_BC6C8;
    }

    public static void draw_hand_overlay(int a1, int a2, int a3, int a4, int a5)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0;
        v1 = I32(a2 + 10848) ^ 1;
        v2 = (v1 >> 31) - (v1 >> 31 ^ v1);
        if (a5 != 16)
        {
            sprite_put(a1 + 800, (v2 >> 31 & 616) - 4, 260, 327, 33, -1, 23, 17, 327, 33, 1);
            v3 = 293;
            spr_set_colour(I32(a1 + 800), 255, 255, 255, 160);
            v4 = I32(a3);
            v5 = 168;
            if (v4 != -1)
            {
                v6 = 0;
                v7 = 0;
                v8 = 0;
                v9 = a1 + 804;
                goto L_BCAD4;
            L_BCA34:;
                v6 = 50;
            L_BCA38:;
                sprite_put(v9, (v2 >> 31 & 616) - 4, v3, 327, 60, -1, (Abs(a4 ^ v7) - 1 >> 31 & 353) + 23, v6, 327, 60, 1);
                v7 = v7 + 1;
                v10 = I32(v8 + a1 + 804);
                v8 = v7 * 4;
                v3 = v3 + 60;
                spr_set_colour(v10, 255, 255, 255, 160);
                v9 = v9 + 4;
                v4 = I32(v8 + a3);
                if (v4 == -1) goto L_BCB08;
            L_BCAD4:;
                if ((v4 & 0x10000) != 0) goto L_BCA34;
                if ((v4 & 0x20000) != 0)
                {
                    v6 = 110;
                    goto L_BCA38;
                }
                if ((v4 & 0x40000) == 0)
                {
                    if ((v4 & 0x80000) == 0)
                    {
                        if ((v4 & 0x100000) != 0)
                        {
                            v6 = 290;
                            goto L_BCA38;
                        }
                        if ((v4 & 0x200000) == 0)
                        {
                            if ((v4 & 0x400000) == 0)
                            {
                                if ((v4 & 0x800000) == 0)
                                {
                                    if ((v4 & 0x1000000) != 0)
                                    {
                                        v6 = 530;
                                        goto L_BCA38;
                                    }
                                    if ((v4 & 0x2000000) != 0)
                                    {
                                        v6 = 590;
                                        goto L_BCA38;
                                    }
                                    if ((v4 & 0x4000000) == 0) goto L_BCA38;
                                    v6 = 650;
                                    goto L_BCA38;
                                }
                                v6 = 470;
                                goto L_BCA38;
                            }
                            v6 = 410;
                            goto L_BCA38;
                        }
                        v6 = 350;
                        goto L_BCA38;
                    }
                    v6 = 230;
                    goto L_BCA38;
                }
                v6 = 170;
                goto L_BCA38;
            L_BCB08:;
                v5 = v7 + 168;
            }
            v11 = v5 * 4 + 128;
            sprite_put(a1 + v11 + 4, (v2 >> 31 & 616) - 4, v3, 327, 55, -1, 23, 710, 327, 55, 1);
            spr_set_colour(I32(a1 + v11 + 4), 255, 255, 255, 160);
        }
    }

    public static int chatter_step(int s, int g)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0;
        int sp = Enter(272);
        v1 = I32(g + 14496);
        if (v1 == 48) goto L_BCD28;
        if (v1 > 48)
        {
            if (v1 == 80) goto L_BCFD8;
            if (v1 == 96)
            {
                voice_stop();
                W32(g + 14508, 0);
                W32(g + 14496, 0);
                W32(g + 14492, 0);
                sprite_show(s + 2136, 0);
                text_show(s, 0, 0);
                text_delete(s, 0);
                v3 = I32(g + 14512);
                goto L_BCCF4;
            }
            if (v1 != 64) goto L_BCCF0;
            v2 = voice_is_playing();
            v3 = v2 & 0xFF;
            if (v3 != 0)
            {
                v14 = 0;
                goto L_BCFF0;
            }
            W32(g + 14496, 80);
            goto L_BCCF4;
        }
        if (v1 == 16)
        {
            voice_stop();
            W32(g + 14496, 32);
            Leave(272);
            return 0;
        }
        if (v1 == 32)
        {
            v6 = I32(g + 14480);
            v7 = 177;
            v8 = 207;
            if (v6 != 2)
            {
                v7 = 344;
                v8 = 374;
                if (v6 != 3)
                {
                    v7 = 0;
                    v8 = 30;
                    if (v6 == 1)
                    {
                        v7 = 10;
                        v8 = 40;
                    }
                }
            }
            sprite_put(s + 2136, 145, v7, 770, 149, 90, 510, 395, 770, 149, 0);
            spr_set_colour(I32(s + 2136), 255, 255, 255, 255);
            v9 = I32(g + 14500);
            v10 = I32(g + 14476);
            memset(sp + 144, 0, 64);
            v11 = chatter_text(v10, v9 % 10000);
            strcpy(sp + 144, v11);
            text_show(s, 0, 0);
            text_delete(s, 0);
            text_style(7, 30, 40, 0, 0, 0, 255, 255, 255, 255);
            txt_set_scale(30.0, 40.0);
            txt_set_spacing(0.0, 4.0);
            chatter_name_colour(v10);
            text_create(s, 0, 165, v8, 92, 0, sp + 144);
            v12 = I32(g + 14500);
            if (v12 != 0)
            {
                if (v12 % 10000 <= 1300)
                {
                    voice_play(v12, 0);
                }
            }
            face_result_set(g, I32(g + 14480), I32(g + 14504));
            v3 = 0;
            W32(g + 14496, 48);
            goto L_BCCF4;
        }
        L_BCCF0:;
        v3 = 0;
        L_BCCF4:;
        return Leave(272, v3);
        L_BCD28:;
        v4 = pad_pressed(0);
        v5 = pad_confirm_mask();
        if ((v4 & v5) == 0)
        {
            v17 = voice_finished();
            if ((v17 & 0xFF) == 0) goto L_BCCF0;
            v3 = 0;
            W32(g + 14496, 64);
            goto L_BCCF4;
        }
        L_BCD4C:;
        W32(g + 14496, 96);
        Leave(272);
        return 0;
        L_BCFD8:;
        v13 = I32(g + 14508);
        if (v13 <= 0) goto L_BCD4C;
        v14 = 0;
        W32(g + 14508, v13 - 1);
        L_BCFF0:;
        v15 = pad_pressed(v14);
        v16 = pad_confirm_mask();
        if ((v15 & v16) != 0) goto L_BCD4C;
        goto L_BCCF0;
    }

    public static void draw_small_digits(int a1, int a2, int a3)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0;
        if (a3 > 0)
        {
            v1 = 0;
            v2 = 0;
            v3 = 164;
            v4 = a1 + 1400;
            do
            {
                sprite_put(v4, v3, 140, 16, 24, -1, I32(v2 + a2) * 16, 0, 16, 24, 1);
                v1 = v1 + 1;
                v5 = I32(a1 + v2 + 1400);
                v4 = v4 + 4;
                v2 = v2 + 4;
                spr_set_colour(v5, 255, 255, 255, 255);
                v3 = v3 + 16;
            } while (a3 != v1);
        }
    }

    public static void draw_number_colour(int a1, int a2, int a3, int a4, int a5, int a6, int a7, int a8, int a9, int a10, int a11, int a12, int a13)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0;
        if (a7 == 3) goto L_BD29C;
        if (a7 == 4)
        {
            v1 = 95;
            v2 = 109;
            v3 = 0;
            v4 = 653;
            goto L_BD2BC;
        }
        if (a7 == 2)
        {
            v1 = 38;
            v2 = 55;
            v3 = 0;
            v4 = 1022;
            goto L_BD2BC;
        }
        L_BD234:;
        return;
        L_BD29C:;
        v1 = 30;
        v2 = 46;
        v3 = 260;
        v4 = 930;
        L_BD2BC:;
        v5 = 0;
        v6 = 0;
        v7 = digits_count(Abs(a2));
        if (a8 > 0)
        {
            v8 = 0;
            v9 = v1;
            v10 = 0;
            v11 = a1;
            v12 = v2;
            v13 = v4;
            v14 = a3;
            v6 = 0;
            goto L_BD36C;
        L_BD364:;
            if (a8 == v8) goto L_BD434;
        L_BD36C:;
            do
            {
                v8 = v8 + 1;
                v15 = v11;
                v16 = digit_at(Abs(a2), v8);
                v17 = v14;
                v6 = v6 + 1;
                v11 = v11 + 4;
                v14 = v14 - v9;
                sprite_put(v15, v17, a4, v9, v12, a5, v3 + v1 * v16, v13, v9, v12, a6);
                v18 = v10 + I32(a1);
                v10 = v10 + 152;
                spr_set_colour(v18, a11 & 0xFF, a12 & 0xFF, a13 & 0xFF, a10 & 0xFF);
                if ((a9 & 1) != 0) goto L_BD364;
                if (v7 >= v8) goto L_BD364;
                v6 = v6 - 1;
                sprite_show(v15, 0);
            } while (a8 != v8);
        L_BD434:;
            v5 = a8;
        }
        if ((a9 & 12) == 0) goto L_BD234;
        sprite_show(a8 * 4 + a1 - 4, 0);
        v19 = a8 - 1;
        if ((a9 & 4) == 0)
        {
            if ((a9 & 8) == 0) goto L_BD480;
            v3 = 631;
            goto L_BD480;
        }
        v3 = 587;
        L_BD480:;
        v20 = v1;
        v21 = a3 - v1 * (v6 - 1);
        if ((a9 & 2) == 0)
        {
            v21 = a3 - v20 * v19;
        }
        if ((a9 & 1) != 0)
        {
            v6 = v6 - 1;
            goto L_BD4C4;
        }
        v19 = v6;
        L_BD4C4:;
        sprite_put(a1 + v19 * 4, v21 - 12, a4, v1 + 12, v2, a5, v3, v4, v1 + 12, v2, a6);
        spr_set_colour(v5 * 152 + I32(a1), a11 & 0xFF, a12 & 0xFF, a13 & 0xFF, a10 & 0xFF);
        goto L_BD234;
    }

    public static int draw_number(int s, int a2, int a3, int a4, int a5, int a6, int a7, int a8, int a9, int a10, int a11, int a12, int a13, int a14)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, n1 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0;
        int v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0;
        int v42 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0, v51 = 0, v52 = 0, v53 = 0, v54 = 0, v55 = 0;
        int v56 = 0, v57 = 0, v58 = 0, v59 = 0, v60 = 0, v61 = 0, v62 = 0, v63 = 0, v64 = 0, v65 = 0, v66 = 0, v67 = 0, v68 = 0, v69 = 0;
        int v70 = 0, v71 = 0, v72 = 0, v73 = 0, v74 = 0, v75 = 0, v76 = 0;
        int sp = Enter(432);
        v1 = I32(0x24DC88);
        v2 = I32(0x24DC84);
        v3 = I32(0x24DCA0);
        v4 = I32(0x24DC80);
        v5 = I32(2415740);
        v6 = I32(0x24DC78);
        v7 = I32(0x24DC74);
        v8 = I32(0x24DC9C);
        v9 = I32(0x24DC94);
        v10 = I32(2415760);
        v11 = I32(0x24DC8C);
        v12 = I32(0x24DC98);
        W32(sp + 144, I32(0x24DC70));
        W32(sp + 148, v7);
        W32(sp + 152, v6);
        W32(sp + 156, v5);
        W32(sp + 160, v4);
        W32(sp + 164, v2);
        W32(sp + 168, v1);
        v13 = I32(2415780);
        W32(sp + 192, v3);
        v14 = I32(0x24DCBC);
        v15 = I32(0x24DCA8);
        v16 = I32(0x24DCAC);
        v17 = I32(0x24DCB0);
        n1 = 10;
        v18 = I32(0x24DCB4);
        v19 = I32(2415800);
        W32(sp + 172, v11);
        W32(sp + 176, v10);
        W32(sp + 180, v9);
        W32(sp + 188, v8);
        W32(sp + 184, v12);
        v20 = a4;
        v21 = 0;
        W32(sp + 196, v13);
        W32(sp + 200, v15);
        W32(sp + 204, v16);
        W32(sp + 208, v17);
        W32(sp + 212, v18);
        W32(sp + 216, v19);
        W32(sp + 220, v14);
        do
        {
            v22 = v21 + (sp + 184);
            v21 = v21 + 4;
            W32(v22, I32(v22) - 11);
            n1 = n1 - 1;
        } while (n1 != 0);
        if (a9 > 0)
        {
            if (a9 + a2 <= 767)
            {
                if (a8 == 2) goto L_BD800;
                if (a8 > 2)
                {
                    if (a8 == 3)
                    {
                        v24 = 46;
                        v25 = 930;
                        v26 = 30;
                        W32(sp + 228, 30);
                        W32(sp + 224, 260);
                        goto L_BD81C;
                    }
                    if (a8 != 4) goto L_BD764;
                    v24 = 109;
                    v25 = 653;
                    v26 = 93;
                    W32(sp + 228, 93);
                    W32(sp + 224, 0);
                    goto L_BD81C;
                }
                if (a8 == 1)
                {
                    v24 = 43;
                    v25 = 979;
                    v26 = 22;
                    W32(sp + 228, 38);
                    W32(sp + 224, 8);
                    goto L_BD81C;
                }
            }
        }
        L_BD764:;
        v23 = 0;
        L_BD768:;
        return Leave(432, v23);
        L_BD800:;
        v24 = 55;
        v25 = 1022;
        v26 = 28;
        W32(sp + 228, 38);
        W32(sp + 224, 5);
        L_BD81C:;
        v27 = digits_count(Abs(a3));
        W32(sp + 232, v27);
        if ((a10 & 32) != 0)
        {
            v28 = a2;
            v29 = 0;
            v30 = a2 * 4 + s + 132;
            do
            {
                v29 = v29 + 1;
                sprite_show(v30, 0);
                v30 = v30 + 4;
            } while (a9 != v29);
            if (I32(sp + 232) <= 0) goto L_BD764;
            v31 = a12 & 0xFF;
            v32 = v25;
            v33 = I32(sp + 232);
            v34 = v24;
            v35 = a13 & 0xFF;
            v36 = a14 & 0xFF;
            v37 = a11 & 0xFF;
            v38 = v26;
            W64(sp + 272, (long)(uint)s);
            goto L_BD974;
        L_BD8D8:;
            v39 = v28 * 4;
            v40 = digit_at(Abs(a3), v33);
            v41 = v20;
            v33 = v33 - 1;
            v20 = v20 + v26;
            v28 = v28 + 1;
            sprite_put(v39 + s + 132, v41, a5, v38, v34, a6, I32(sp + 224) + I32(sp + 228) * v40, v32, v38, v34, a7);
            spr_set_colour(I32((int)I64(sp + 272) + v39 + 132), v31, v35, v36, v37);
            if (v33 == 0) goto L_BDA28;
        L_BD974:;
            do
            {
                v42 = v33;
                v43 = v28 * 4;
                if (a8 == 1)
                {
                    v51 = digit_at(Abs(a3), v42);
                    v46 = v20;
                    v47 = a5;
                    v48 = v43 + s + 132;
                    v49 = v38;
                    v50 = I32(sp + v51 * 4 + 184);
                    goto L_BD9C8;
                }
                v44 = v33;
                v43 = v28 * 4;
                if (a8 != 3) goto L_BD8D8;
                v45 = digit_at(Abs(a3), v44);
                v46 = v20;
                v47 = a5;
                v48 = v43 + s + 132;
                v49 = v38;
                v50 = I32(sp + v45 * 4 + 144);
            L_BD9C8:;
                sprite_put(v48, v46, v47, v49, v34, a6, v50, v32, v38, v34, a7);
                v33 = v33 - 1;
                v20 = v20 + v26;
                v28 = v28 + 1;
                spr_set_colour(I32((int)I64(sp + 272) + v43 + 132), v31, v35, v36, v37);
            } while (v33 != 0);
        L_BDA28:;
            v23 = I32(sp + 232);
            goto L_BD768;
        }
        W64(sp + 264, (long)(a12 & 0xFF));
        v52 = v25;
        W64(sp + 256, (long)(a13 & 0xFF));
        W64(sp + 248, (long)(a14 & 0xFF));
        v53 = v24;
        v54 = 0;
        v23 = 0;
        v55 = v26;
        v56 = 0;
        v57 = 0;
        v58 = 0;
        W64(sp + 240, (long)(a11 & 0xFF));
        W64(sp + 272, (long)(uint)s);
        L_BDB18:;
        if (a8 == 1)
        {
            v75 = a2 + v54;
            v54 = v54 + 1;
            v60 = v75 * 4;
            v76 = digit_at(Abs(a3), v54);
            v71 = v20 - v58;
            v72 = v60 + s + 132;
            v73 = a5;
            v74 = I32(sp + v76 * 4 + 184);
            goto L_BDD10;
        }
        if (a8 == 3) goto L_BDCCC;
        v59 = a2 + v54;
        v54 = v54 + 1;
        v60 = v59 * 4;
        v61 = digit_at(Abs(a3), v54);
        v62 = v20 - v56;
        v58 = v58 + v26;
        v57 = v57 + v26;
        v56 = v56 + v26;
        sprite_put(v60 + s + 132, v62, a5, v55, v53, a6, I32(sp + 224) + I32(sp + 228) * v61, v52, v55, v53, a7);
        L_BDB98:;
        v63 = v60 + 128;
        v23 = v23 + 1;
        spr_set_colour(I32((int)I64(sp + 272) + v63 + 4), (int)I64(sp + 264), (int)I64(sp + 256), (int)I64(sp + 248), (int)I64(sp + 240));
        if ((a10 & 1) == 0)
        {
            if (v54 > I32(sp + 232))
            {
                v23 = v23 - 1;
                sprite_show(s + v63 + 4, 0);
            }
        }
        if (v54 < a9) goto L_BDB18;
        if ((a10 & 28) == 0) goto L_BD768;
        v64 = a9 - 1;
        v65 = v64;
        if (v64 > v23)
        {
            v64 = v23;
        }
        if ((a10 & 4) == 0)
        {
            if ((a10 & 8) == 0)
            {
                if ((a10 & 16) == 0) goto L_BDC20;
                W32(sp + 224, 673);
                goto L_BDC20;
            }
            W32(sp + 224, 631);
            goto L_BDC20;
        }
        W32(sp + 224, 587);
        L_BDC20:;
        v66 = v20 - v64 * v26;
        if ((a10 & 2) == 0)
        {
            v66 = v20 - v26 * v65;
        }
        if ((a10 & 1) == 0)
        {
            v65 = v64;
        }
        v67 = v26 + 12;
        v68 = (v65 + a2) * 4 + 128;
        sprite_put(s + v68 + 4, v66 - 12, a5, v67, v53, a6, I32(sp + 224), v52, v67, v53, a7);
        v23 = v64 + 1;
        spr_set_colour(I32((int)I64(sp + 272) + v68 + 4), (int)I64(sp + 264), (int)I64(sp + 256), (int)I64(sp + 248), (int)I64(sp + 240));
        goto L_BD768;
        L_BDCCC:;
        v69 = a2 + v54;
        v54 = v54 + 1;
        v60 = v69 * 4;
        v70 = digit_at(Abs(a3), v54);
        v71 = v20 - v57;
        v72 = v60 + s + 132;
        v73 = a5;
        v74 = I32(sp + v70 * 4 + 144);
        L_BDD10:;
        v58 = v58 + v26;
        v57 = v57 + v26;
        v56 = v56 + v26;
        sprite_put(v72, v71, v73, v55, v53, a6, v74, v52, v55, v53, a7);
        goto L_BDB98;
    }

    public static int scene6_trial_select(int s, int g, int a3, int a4)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, cr1 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0;
        int v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0;
        int v42 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0, v51 = 0, v52 = 0, v53 = 0, v54 = 0, v55 = 0;
        int v56 = 0, v57 = 0, v58 = 0, v59 = 0, v60 = 0, v61 = 0, v62 = 0, v63 = 0, v64 = 0, v65 = 0, v66 = 0, v67 = 0, v68 = 0, v69 = 0;
        int v70 = 0, v71 = 0, v72 = 0, v73 = 0, v74 = 0, v75 = 0, v76 = 0, v77 = 0, v78 = 0, v79 = 0, v80 = 0, v81 = 0, v82 = 0, v83 = 0;
        int v84 = 0, v85 = 0, v86 = 0, v87 = 0, v88 = 0, v89 = 0, v90 = 0, v91 = 0, v92 = 0;
        int sp = Enter(304);
        if (a4 == 1)
        {
            v2 = I32(g + 14880);
            if (v2 != 0)
            {
                if (U8(g + 14829) < v2 + 1)
                {
                    snd_play_auto(0x255AD0, 2, 2, 0, 1);
                }
            }
            bgm_request(s, 1, 1, 0);
            v1 = 10;
            W32(a3 + 28, 0);
            goto L_BDE68;
        }
        if (a4 <= 1) goto L_BE4FC;
        if (a4 == 2)
        {
            v3 = pad_pressed(0);
            v4 = pad_confirm_mask();
            if ((v3 & v4) == 0)
            {
                v83 = pad_pressed(0);
                v84 = pad_cancel_mask();
                if ((v83 & v84) != 0)
                {
                    if (I32(g + 14880) == 0)
                    {
                        voice_stop();
                        snd_play_auto(0x255AA0, 2, 2, 0, 1);
                        v1 = 12;
                        W32(a3, 1);
                        goto L_BDE68;
                    }
                }
                v85 = I32(a3 + 28);
                if ((uint)v85 > 12U) goto L_BDE64;
                switch (v85)
                {
                    case 0:
                        v90 = I32(s + 10440);
                        goto L_BEDB4;
                    case 1: case 3: case 5: case 7: case 9: case 11:
                        goto L_BDE64;
                    case 2: case 6: case 10:
                        v86 = voice_is_playing();
                        v1 = v86 & 0xFF;
                        if (v1 != 0) goto L_BDE64;
                        v87 = I32(a3 + 28);
                        W32(a3 + 32, 8);
                        W32(a3 + 28, v87 + 2);
                        goto L_BDE68;
                    case 4:
                        goto L_BED9C;
                    case 8:
                        v92 = I32(a3 + 32) - 1;
                        W32(a3 + 32, v92);
                        if (v92 > 0) goto L_BDE64;
                        v90 = I32(s + 10436);
                        goto L_BEDB4;
                    case 12:
                        v88 = I32(a3 + 32) - 1;
                        W32(a3 + 32, v88);
                        if (v88 > 0) goto L_BDE64;
                        v1 = 0;
                        W32(a3 + 28, v85 + 2);
                        goto L_BDE68;
                }
                Leave(304); return 0;
            }
            v5 = s + 10436;
            snd_play_auto(0x255A80, 2, 2, 0, 1);
            v6 = 0;
            seat_set_character(g, 0, 0);
            do
            {
                v7 = I32(v5);
                v6 = v6 + 1;
                v5 = v5 + 4;
                seat_set_character(g, v7, v6);
            } while (v6 != 3);
            v1 = 11;
            W32(a3, 1);
            goto L_BDE68;
        }
        if (a4 == 5) goto L_BDF98;
        L_BDE64:;
        v1 = 0;
        L_BDE68:;
        return Leave(304, v1);
        L_BDF98:;
        v8 = I32(a3 + 68);
        v9 = I32(a3 + 16);
        W64(sp + 128, 1);
        v10 = I32(a3 + 88);
        v11 = I32(a3 + 76);
        sprite_put(v8 * 4 + s + 132, 0, 0, 1280, 720, v9, 0, 0, 1280, 720, 1);
        v12 = 255;
        v13 = 32;
        v14 = 0;
        v15 = -1;
        v16 = 20;
        v17 = -1;
        v18 = 32;
        spr_set_colour(I32(s + I32(a3 + 68) * 4 + 132), 255, 255, 255, U8(a3 + 15));
        v19 = I32(g + 14880) + 1;
        if (v19 > 2)
        {
            v12 = 6;
            v14 = -76;
            v16 = 0;
            v17 = 6;
            if (v19 > 4)
            {
                v12 = 255;
                v13 = 255;
                v14 = -1;
                v15 = -56;
                v17 = -1;
                v18 = -1;
                if (v19 <= 10) goto L_BE068;
                v14 = 0;
                v15 = 100;
                v16 = -1;
                if (v19 <= 19) goto L_BE068;
                v14 = -1;
                v15 = -1;
                if (v19 <= 49) goto L_BE068;
                v13 = 0;
                v14 = 0;
                v15 = 28;
                v16 = 40;
                v18 = 0;
                if (v19 <= 79) goto L_BE068;
                v13 = 60;
                v14 = -1;
                v15 = 100;
                v16 = 0;
                v18 = 60;
            }
        }
        L_BE068:;
        v20 = I32(a3 + 16);
        v21 = v10 * 4 + 128;
        W64(sp + 128, 1);
        sprite_put(s + v21 + 4, 48, 12, 384, 64, v20, 0, 304, 384, 64, 1);
        spr_set_colour(I32(s + v21 + 4), v14 & 0xFF, v15 & 0xFF, v16 & 0xFF, U8(a3 + 15));
        if (v19 == 100)
        {
            v73 = I32(a3 + 16);
            v74 = v10 * 4 + 132;
            W64(sp + 128, 1);
            sprite_put(s + v74 + 4, 104, 16, 272, 56, v73 + 2, 136, 120, 272, 56, 1);
            spr_set_colour(I32(s + v74 + 4), 255, v17 & 0xFF, v18 & 0xFF, U8(a3 + 15));
            v75 = I32(a3 + 16);
            v76 = I32(a3 + 64);
            v77 = I32(a3 + 12);
            cr1 = Cmp(v19, 1);
            W64(sp + 128, (long)v77);
            W64(sp + 136, 255);
            W64(sp + 144, (long)v12);
            W64(sp + 152, (long)v13);
            draw_number(s, v76, 100, 104, 16, v75 + 2, 0, 4, 2, 1, v77, 255, v12, v13);
            goto L_BE1C0;
        }
        v22 = I32(a3 + 16);
        v23 = v10 * 4 + 132;
        W64(sp + 128, 1);
        sprite_put(s + v23 + 4, 116, 16, 136, 56, v22 + 2, 0, 120, 136, 56, 1);
        cr1 = Cmp(v19, 1);
        spr_set_colour(I32(s + v23 + 4), 255, v17 & 0xFF, v18 & 0xFF, U8(a3 + 15));
        v24 = I32(a3 + 16);
        v25 = I32(a3 + 64);
        v26 = I32(a3 + 12);
        W64(sp + 128, (long)v26);
        W64(sp + 136, 255);
        W64(sp + 144, (long)v12);
        W64(sp + 152, (long)v13);
        draw_number(s, v25, v19, 324, 16, v24 + 2, 1, 4, 2, 1, v26, 255, v12, v13);
        if (v19 == 1) goto L_BE1CC;
        L_BE1C0:;
        if (U8(g + 14829) < v19)
        {
            v81 = I32(a3 + 16);
            v82 = v10 * 4 + 136;
            W64(sp + 128, 1);
            sprite_put(s + v82 + 4, 376, 56, 88, 32, v81 + 2, 0, 260, 88, 32, 1);
            v28 = 4;
            v27 = 3;
            spr_set_colour(I32(s + v82 + 4), 255, 255, 255, U8(a3 + 15));
            goto L_BE1D4;
        }
        L_BE1CC:;
        v27 = 2;
        v28 = 3;
        L_BE1D4:;
        v29 = I32(a3 + 16);
        v30 = (v27 + v10) * 4 + 128;
        W64(sp + 128, 1);
        sprite_put(s + v30 + 4, 48, 88, 384, 80, v29, 0, 368, 384, 80, 1);
        v31 = 0;
        spr_set_colour(I32(s + v30 + 4), 255, 255, 255, U8(a3 + 15));
        L_BE254:;
        v32 = 58;
        L_BE258:;
        v33 = v31 * 4;
        v34 = I32(a3 + 16);
        v35 = v32;
        v36 = I32(a3 + 12);
        v37 = v31;
        v31 = v31 + 1;
        v38 = I32(s + v33 + 10436);
        W64(sp + 128, (long)v36);
        W64(sp + 152, 255);
        W64(sp + 136, 255);
        W64(sp + 144, 255);
        draw_face(v38 * 28 + s + 2140, v11, v37, v38, 0, 0, v32, 96, v34, 1, v36, 255, 255, 255);
        v39 = v31 * 4 + s + 10436;
        do
        {
            if (v31 == 1)
            {
                v32 = 182;
                goto L_BE258;
            }
            if (v31 == 2)
            {
                v57 = I32(s + 10444);
                v58 = I32(a3 + 16);
                v59 = I32(a3 + 12);
                W64(sp + 128, (long)v59);
                W64(sp + 152, 255);
                W64(sp + 136, 255);
                W64(sp + 144, 255);
                draw_face(v57 * 28 + s + 2140, v11, 2, v57, 0, 0, 306, 96, v58, 1, v59, 255, 255, 255);
                goto L_BE380;
            }
            if (v31 == 0) goto L_BE254;
            v40 = I32(a3 + 16);
            v41 = I32(a3 + 12);
            v42 = v31;
            v43 = I32(v39);
            v31 = v31 + 1;
            W64(sp + 128, (long)v41);
            W64(sp + 152, 255);
            W64(sp + 136, 255);
            W64(sp + 144, 255);
            draw_face(v43 * 28 + s + 2140, v11, v42, v43, 0, 0, v35, 96, v40, 1, v41, 255, 255, 255);
            v39 = v39 + 4;
        } while (v31 <= 2);
        L_BE380:;
        v44 = v10 + v28;
        v45 = I32(a3 + 16);
        v46 = v44 * 4 + 128;
        W64(sp + 128, 1);
        sprite_put(s + v46 + 4, 48, 180, 384, 64, v45, 0, 448, 384, 64, 1);
        spr_set_colour(I32(s + v46 + 4), 255, 255, 255, U8(a3 + 15));
        v47 = I32(g + 14884);
        v48 = I32(a3 + 16);
        v49 = v44 * 4 + 132;
        W64(sp + 128, 1);
        sprite_put(s + v49 + 4, 152, 208, 176, 28, v48, 0, v47 * 28 + 176, 176, 28, 1);
        spr_set_colour(I32(s + v49 + 4), 255, 255, 255, U8(a3 + 15));
        if ((cr1 & 2) != 0)
        {
            v78 = I32(a3 + 60);
            v79 = I32(a3 + 16);
            v80 = I32(a3 + 12);
            W64(sp + 128, 1031);
            W64(sp + 136, 515);
            draw_button_help(v78 * 4 + s + 132, v79 + 2, 1, v80, 255, 255, 255, 2);
            v1 = 0;
            goto L_BDE68;
        }
        v50 = I32(a3 + 60);
        v51 = I32(a3 + 16);
        v52 = I32(a3 + 12);
        W64(sp + 128, 515);
        draw_button_help(v50 * 4 + s + 132, v51 + 2, 1, v52, 255, 255, 255, 1);
        v1 = 0;
        goto L_BDE68;
        L_BE4FC:;
        if (a4 != 0) goto L_BDE64;
        W32(a3 + 32, a4);
        W32(a3 + 28, 0);
        W32(a3 + 20, a4);
        W32(a3 + 56, a4);
        W32(a3 + 52, a4);
        W32(a3 + 48, a4);
        W32(a3 + 44, a4);
        W32(a3 + 40, a4);
        W32(a3 + 36, a4);
        W32(s + 10448, 0);
        W32(s + 10436, 0);
        W32(s + 10440, 0);
        W32(s + 10444, 0);
        v53 = I32(g + 14880) + 1;
        if (v53 <= 1)
        {
            W32(g + 14884, 2);
            goto L_BE578;
        }
        v54 = rand();
        v55 = v54 / 3;
        W32(g + 14884, v54 - v55 * 3);
        L_BE578:;
        if (I32(g + 14892) == 1)
        {
            W32(g + 14884, 2);
            W32(g + 14892, 0);
        }
        v56 = v53 - 10;
        if ((uint)v56 <= 90U)
        {
            switch (v56)
            {
                case 0: case 10: case 20: case 30: case 40: case 50: case 60: case 70: case 80: case 90:
                    goto L_BE814;
                case 1: case 2: case 3: case 4: case 5: case 6: case 7: case 8: case 9: case 11: case 12: case 13: case 14: case 15: case 16: case 17: case 18: case 19: case 21: case 22: case 23: case 24: case 25: case 26: case 27: case 28: case 29: case 31: case 32: case 33: case 34: case 35: case 36: case 37: case 38: case 39: case 41: case 42: case 43: case 44: case 45: case 46: case 47: case 48: case 49: case 51: case 52: case 53: case 54: case 55: case 56: case 57: case 58: case 59: case 61: case 62: case 63: case 64: case 65: case 66: case 67: case 68: case 69: case 71: case 72: case 73: case 74: case 75: case 76: case 77: case 78: case 79: case 81: case 82: case 83: case 84: case 85: case 86: case 87: case 88: case 89:
                    goto L_BE81C;
            }
            Leave(304); return 0;
        L_BE814:;
            W32(g + 14884, 0);
        }
        L_BE81C:;
        W32(s + 10400, 4);
        W32(s + 10404, 5);
        W32(s + 10408, 2);
        W32(s + 10412, 3);
        W32(s + 10416, 1);
        if ((uint)v56 <= 90U)
        {
            switch (v56)
            {
                case 0: case 10: case 20: case 30: case 50: case 60: case 70: case 80:
                    v60 = 5;
                    v62 = 4;
                    v61 = 1;
                    W32(s + 10440, 6);
                    goto L_BE9E0;
                case 1: case 2: case 3: case 4: case 5: case 6: case 7: case 8: case 9: case 11: case 12: case 13: case 14: case 15: case 16: case 17: case 18: case 19: case 21: case 22: case 23: case 24: case 25: case 26: case 27: case 28: case 29: case 31: case 32: case 33: case 34: case 35: case 36: case 37: case 38: case 39: case 41: case 42: case 43: case 44: case 45: case 46: case 47: case 48: case 49: case 51: case 52: case 53: case 54: case 55: case 56: case 57: case 58: case 59: case 61: case 62: case 63: case 64: case 65: case 66: case 67: case 68: case 69: case 71: case 72: case 73: case 74: case 75: case 76: case 77: case 78: case 79: case 81: case 82: case 83: case 84: case 85: case 86: case 87: case 88: case 89:
                    goto L_BE9D4;
                case 40: case 90:
                    v60 = 4;
                    v62 = 3;
                    v61 = 1;
                    W32(s + 10440, 7);
                    goto L_BE9E0;
            }
            Leave(304); return 0;
        }
        L_BE9D4:;
        v60 = 5;
        v61 = 0;
        v62 = 4;
        L_BE9E0:;
        v63 = s + 10400;
        v64 = 0;
        do
        {
            v65 = rand();
            v66 = v60 - v64;
            v67 = I32(v63);
            v68 = v64 + (v65 - Div(v65, v66) * v66);
            v69 = I32(s + v68 * 4 + 10400);
            if (v67 != v69)
            {
                v70 = v67 ^ v69;
                v71 = v69 ^ v70;
                W32(s + v68 * 4 + 10400, v71);
                W32(v63, v70 ^ v71);
            }
            v64 = v64 + 1;
            v63 = v63 + 4;
        } while (v62 > v64);
        v72 = 1;
        W32(s + 10436, I32(s + 10400));
        if (v61 == 0)
        {
            v72 = 2;
            W32(s + 10440, I32(s + 10404));
        }
        v1 = 10;
        W32(s + 10444, I32(s + v72 * 4 + 10400));
        goto L_BDE68;
        L_BED9C:;
        v89 = I32(a3 + 32) - 1;
        W32(a3 + 32, v89);
        if (v89 > 0) goto L_BDE64;
        v90 = I32(s + 10444);
        L_BEDB4:;
        v91 = select_voice_for_char(v90);
        voice_play(v91, 0);
        v1 = 0;
        W32(a3 + 28, I32(a3 + 28) + 2);
        goto L_BDE68;
    }

    public static int draw_standing_row(int s, int g, int a4, int a5, int a6, int a7, int a8, int a9, int a10, int a11, int a12, int a13, int a14)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0;
        int v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0;
        int v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0, v51 = 0, v52 = 0, v53 = 0, v54 = 0, v55 = 0, v56 = 0;
        int v57 = 0, v58 = 0, v59 = 0, v60 = 0, v61 = 0, v62 = 0, v63 = 0, v64 = 0, v65 = 0, v66 = 0, v67 = 0, v68 = 0, v69 = 0, v70 = 0;
        int v71 = 0, v72 = 0, v73 = 0, v74 = 0, v75 = 0, v76 = 0, v77 = 0, v78 = 0, v79 = 0, v80 = 0, v81 = 0, v82 = 0, v83 = 0, v84 = 0;
        int v85 = 0, v86 = 0, v87 = 0, v88 = 0, v89 = 0, v90 = 0, v91 = 0, v92 = 0, v93 = 0, v94 = 0, v95 = 0, v96 = 0, v97 = 0, v98 = 0;
        int v99 = 0, v100 = 0, v101 = 0, v102 = 0, v103 = 0, v104 = 0, v105 = 0, v106 = 0, v107 = 0, v108 = 0, v109 = 0, v110 = 0, v111 = 0, v112 = 0;
        int v113 = 0, v114 = 0, v115 = 0, v116 = 0, v117 = 0, v118 = 0, v119 = 0, v120 = 0, v121 = 0, v122 = 0, v123 = 0, v124 = 0, v125 = 0, v126 = 0;
        int v127 = 0, v128 = 0, v129 = 0, v130 = 0, v131 = 0, v132 = 0;
        v1 = a6 * 64;
        v2 = a6 * 4;
        v3 = v1 - v2;
        if (I32(g + v3 + 8) != 0)
        {
            v4 = a13;
            v33 = g + v3 + 16;
            v6 = a10;
            sprite_put((a4 + I32(v33 + 12)) * 4 + s + 140, a12, a13, 980, 167, a10, 0, 542, 980, 167, 1);
            v7 = s;
            v34 = a14 & 0xFF;
            v9 = v34;
            spr_set_colour(I32(s + (a4 + I32(v33 + 12)) * 4 + 140), 255, 255, 255, v34);
            v10 = 16;
            v11 = a4 + I32(v33 + 12);
            v12 = 558;
            goto L_BEF64;
        }
        v4 = a13;
        v5 = g + v3 + 16;
        v6 = a10;
        sprite_put((a4 + I32(v5 + 12)) * 4 + s + 140, a12, a13, 980, 167, a10, 0, 330, 980, 167, 1);
        v7 = s;
        v8 = a14 & 0xFF;
        v9 = v8;
        spr_set_colour(I32(s + (a4 + I32(v5 + 12)) * 4 + 140), 255, 255, 255, v8);
        v10 = 16;
        v11 = a4 + I32(v5 + 12);
        v12 = 346;
        L_BEF64:;
        spr_set_src(I32(v7 + v11 * 4 + 140), v10, v12, 948, 135);
        if ((uint)a5 > 9U) goto L_BF2FC;
        switch (a5)
        {
            case 0:
                sprite_put(I32(a7) * 4 + s + 132, 640, v4, 320, 167, v6, 0, 0, 320, 167, a11);
                spr_set_rect(I32(v7 + I32(a7) * 4 + 132), 640, (short)(a13 + 7), 320, 72);
                spr_set_src(I32(v7 + I32(a7) * 4 + 132), 50, 50, 4, 4);
                v35 = a14 * 96;
                v36 = ((int)(long)((ulong)((long)v35 * 2155905153L) >> 32) >> 7) - (v35 >> 31) & 0xFF;
                spr_set_colour(I32(v7 + I32(a7) * 4 + 132), 64, 128, 255, v36);
                v37 = I32(a7) + 1;
                W32(a7, v37);
                sprite_put(v37 * 4 + s + 132, 640, a13 + 83, 320, 167, v6, 0, 0, 320, 167, a11);
                spr_set_rect(I32(v7 + I32(a7) * 4 + 132), 640, (short)(a13 + 86), 320, 72);
                spr_set_src(I32(v7 + I32(a7) * 4 + 132), 50, 50, 4, 4);
                spr_set_colour(I32(v7 + I32(a7) * 4 + 132), 64, 128, 255, v36);
                W32(a7, I32(a7) + 1);
                goto L_BF2FC;
            case 1:
                goto L_C031C;
            case 2: case 8:
                goto L_BF2FC;
            case 3:
                goto L_BFFD8;
            case 4:
                goto L_BFC94;
            case 5:
                goto L_BEFD4;
            case 6: case 7:
                goto L_BF964;
            case 9:
                goto L_BF628;
        }
        return 0;
        L_BEFD4:;
        v13 = a11;
        sprite_put(I32(a7) * 4 + s + 132, 640, v4, 320, 167, v6, 0, 0, 320, 167, a11);
        spr_set_rect(I32(v7 + I32(a7) * 4 + 132), 640, (short)(a13 + 7), 320, 72);
        spr_set_src(I32(v7 + I32(a7) * 4 + 132), 50, 50, 4, 4);
        v14 = a14 * 96;
        v15 = ((int)(long)((ulong)((long)v14 * 2155905153L) >> 32) >> 7) - (v14 >> 31) & 0xFF;
        spr_set_colour(I32(v7 + I32(a7) * 4 + 132), 64, 128, 255, v15);
        W32(a7, I32(a7) + 1);
        v16 = I32(g + (v1 - v2) + 40);
        if (v16 == 0) goto L_C068C;
        if (v16 == 1)
        {
            v17 = a10 + 1;
            sprite_put(I32(a8) * 4 + s + 132, 764, a13 + 73, 72, 20, v17, 196, 250, 72, 20, 1);
            spr_set_rect(I32(v7 + I32(a8) * 4 + 132), 742, (short)(a13 + 9), 115, 65);
            v121 = 0;
            v122 = 838;
            v123 = 230;
            v124 = I32(a8) * 4 + 128;
            v125 = 130;
            goto L_C0738;
        }
        if (v16 == 2)
        {
            v17 = a10 + 1;
            sprite_put(I32(a8) * 4 + s + 132, 764, a13 + 73, 72, 20, v17, 268, 250, 72, 20, 1);
            spr_set_rect(I32(v7 + I32(a8) * 4 + 132), 742, (short)(a13 + 9), 115, 65);
            v121 = 0;
            v122 = 968;
            v123 = 230;
            v124 = I32(a8) * 4 + 128;
            v125 = 130;
            goto L_C0738;
        }
        v17 = a10 + 1;
        if (v16 == 3)
        {
            sprite_put(I32(a8) * 4 + s + 132, 764, a13 + 73, 72, 20, v17, 340, 250, 72, 20, 1);
            spr_set_rect(I32(v7 + I32(a8) * 4 + 132), 742, (short)(a13 + 9), 115, 65);
            v121 = 0;
            v122 = 1098;
            v123 = 230;
            v124 = I32(a8) * 4 + 128;
            v125 = 130;
            goto L_C0738;
        }
        L_BF140:;
        v18 = a13 + 83;
        spr_set_colour(I32(v7 + I32(a8) * 4 + 132), 255, 255, 255, v9);
        W32(a8, I32(a8) + 1);
        sprite_put(I32(a7) * 4 + s + 132, 640, v18, 102, 28, v6, 102, 472, 102, 28, v13);
        spr_set_rect(I32(v7 + I32(a7) * 4 + 132), 640, (short)(a13 + 86), 320, 72);
        spr_set_src(I32(v7 + I32(a7) * 4 + 132), 50, 50, 4, 4);
        spr_set_colour(I32(v7 + I32(a7) * 4 + 132), 64, 128, 255, v15);
        v19 = I32(a7) + 1;
        W32(a7, v19);
        v20 = I32(g + (v1 - v2) + 44);
        if (v20 <= 0)
        {
            v21 = 64;
            v22 = 64;
            v23 = 18;
            if (v20 > -1) goto L_BF288;
            goto L_BF294;
        }
        L_BF288:;
        v21 = 255;
        v22 = 255;
        v23 = 0;
        L_BF294:;
        v24 = v18 + 19;
        v25 = v23;
        v26 = v21;
        v27 = v22;
        v28 = v19;
        v29 = a14;
        v30 = v7;
        v31 = v20;
        L_BF2B8:;
        v32 = draw_number(v30, v28, v31, 854, v24, v17, v13, 3, 7, v25, v29, 255, v26, v27);
        W32(a7, v32 + I32(a7));
        L_BF2FC:;
        return 0;
        L_BF628:;
        sprite_put(I32(a7) * 4 + s + 132, 640, v4, 320, 167, v6, 0, 0, 320, 167, a11);
        v38 = a13 + 83;
        spr_set_rect(I32(v7 + I32(a7) * 4 + 132), 640, (short)(a13 + 7), 320, 72);
        spr_set_src(I32(v7 + I32(a7) * 4 + 132), 50, 50, 4, 4);
        v39 = a14 * 96;
        v40 = ((int)(long)((ulong)((long)v39 * 2155905153L) >> 32) >> 7) - (v39 >> 31) & 0xFF;
        spr_set_colour(I32(v7 + I32(a7) * 4 + 132), 64, 128, 255, v40);
        W32(a7, I32(a7) + 1);
        sprite_put(I32(a8) * 4 + s + 132, 764, a13 + 73, 72, 20, a10 + 1, 412, 230, 72, 20, 0);
        spr_set_colour(I32(v7 + I32(a8) * 4 + 132), 255, 255, 255, v9);
        W32(a8, I32(a8) + 1);
        sprite_put(I32(a7) * 4 + s + 132, 640, v38, 320, 167, v6, 0, 0, 320, 167, a11);
        spr_set_rect(I32(v7 + I32(a7) * 4 + 132), 640, (short)(a13 + 86), 320, 72);
        spr_set_src(I32(v7 + I32(a7) * 4 + 132), 50, 50, 4, 4);
        spr_set_colour(I32(v7 + I32(a7) * 4 + 132), 64, 128, 255, v40);
        v41 = I32(a7) + 1;
        W32(a7, v41);
        v42 = I32(g + a6 * 400 + 392);
        if (v42 <= 0)
        {
            v43 = 64;
            v44 = 64;
            v45 = 18;
            if (v42 > -1) goto L_BF8EC;
            goto L_BF8F8;
        }
        L_BF8EC:;
        v43 = 255;
        v44 = 255;
        v45 = 0;
        L_BF8F8:;
        v46 = draw_number(v7, v41, v42, 854, v38 + 19, a10 + 1, a11, 3, 7, v45, a14, 255, v43, v44);
        W32(a7, v46 + I32(a7));
        goto L_BF2FC;
        L_BF964:;
        v13 = a11;
        sprite_put(I32(a7) * 4 + s + 132, 640, v4, 320, 167, v6, 0, 0, 320, 167, a11);
        spr_set_rect(I32(v7 + I32(a7) * 4 + 132), 640, (short)(a13 + 7), 320, 72);
        spr_set_src(I32(v7 + I32(a7) * 4 + 132), 50, 50, 4, 4);
        v47 = a14 * 96;
        v48 = ((int)(long)((ulong)((long)v47 * 2155905153L) >> 32) >> 7) - (v47 >> 31) & 0xFF;
        spr_set_colour(I32(v7 + I32(a7) * 4 + 132), 64, 128, 255, v48);
        W32(a7, I32(a7) + 1);
        v49 = I32(v7 + v2 + 7132);
        if (v49 == 0) goto L_C077C;
        if (v49 == 1)
        {
            v17 = a10 + 1;
            sprite_put(I32(a8) * 4 + s + 132, 764, a13 + 73, 72, 20, v17, 196, 230, 72, 20, 1);
            spr_set_rect(I32(v7 + I32(a8) * 4 + 132), 720, (short)(a13 + 9), 157, 65);
            v126 = 230;
            v127 = 838;
            v128 = 315;
            v129 = I32(a8) * 4 + 128;
            v130 = 130;
            goto L_C0828;
        }
        if (v49 == 2)
        {
            v17 = a10 + 1;
            sprite_put(I32(a8) * 4 + s + 132, 764, a13 + 73, 72, 20, v17, 268, 230, 72, 20, 1);
            spr_set_rect(I32(v7 + I32(a8) * 4 + 132), 720, (short)(a13 + 9), 157, 65);
            v126 = 230;
            v127 = 968;
            v128 = 315;
            v129 = I32(a8) * 4 + 128;
            v130 = 130;
            goto L_C0828;
        }
        if (v49 == 3)
        {
            v17 = a10 + 1;
            sprite_put(I32(a8) * 4 + s + 132, 764, a13 + 73, 72, 20, v17, 340, 230, 72, 20, 1);
            spr_set_rect(I32(v7 + I32(a8) * 4 + 132), 720, (short)(a13 + 9), 157, 65);
            v126 = 230;
            v127 = 1098;
            v128 = 315;
            v129 = I32(a8) * 4 + 128;
            v130 = 130;
            goto L_C0828;
        }
        v17 = a10 + 1;
        sprite_put(I32(a8) * 4 + s + 132, 764, a13 + 73, 72, 20, v17, 412, 230, 72, 20, 0);
        L_BFB1C:;
        v50 = a13 + 83;
        spr_set_colour(I32(v7 + I32(a8) * 4 + 132), 255, 255, 255, v9);
        W32(a8, I32(a8) + 1);
        sprite_put(I32(a7) * 4 + s + 132, 640, v50, 102, 28, v6, 102, 472, 102, 28, v13);
        spr_set_rect(I32(v7 + I32(a7) * 4 + 132), 640, (short)(a13 + 86), 320, 72);
        spr_set_src(I32(v7 + I32(a7) * 4 + 132), 50, 50, 4, 4);
        spr_set_colour(I32(v7 + I32(a7) * 4 + 132), 64, 128, 255, v48);
        v51 = I32(a7) + 1;
        W32(a7, v51);
        v52 = I32(g + a6 * 400 + 392);
        if (v52 <= 0)
        {
            v53 = 64;
            v54 = 64;
            v55 = 18;
            if (v52 > -1) goto L_BFC60;
            goto L_BFC6C;
        }
        L_BFC60:;
        v53 = 255;
        v54 = 255;
        v55 = 0;
        L_BFC6C:;
        v24 = v50 + 19;
        v25 = v55;
        v26 = v53;
        v27 = v54;
        v28 = v51;
        v29 = a14;
        v30 = v7;
        v31 = v52;
        goto L_BF2B8;
        L_BFC94:;
        v56 = a11;
        sprite_put(I32(a7) * 4 + s + 132, 640, v4, 320, 167, v6, 0, 0, 320, 167, a11);
        v57 = a6 * 400;
        spr_set_rect(I32(v7 + I32(a7) * 4 + 132), 640, (short)(a13 + 7), 320, 72);
        spr_set_src(I32(v7 + I32(a7) * 4 + 132), 50, 50, 4, 4);
        v58 = a14 * 96;
        v59 = ((int)(long)((ulong)((long)v58 * 2155905153L) >> 32) >> 7) - (v58 >> 31) & 0xFF;
        spr_set_colour(I32(v7 + I32(a7) * 4 + 132), 64, 128, 255, v59);
        v60 = I32(a7) + 1;
        W32(a7, v60);
        v61 = I32(g + v57 + 388);
        if (v61 <= 0)
        {
            v62 = 255;
            v63 = 255;
            v65 = 255;
            v66 = 0;
            if (v61 > -1) goto L_BFE14;
            v63 = 64;
            v65 = 64;
            v131 = g + v2 + 14416;
            v132 = I32(v131 + 12);
            if (v132 == 0) goto L_BFE14;
            v66 = 10;
            W32(v131 + 12, v132 + 100);
            v60 = I32(a7);
            goto L_BFE14;
        }
        v62 = 64;
        v63 = 64;
        v64 = g + v2 + 14416;
        v65 = 255;
        v66 = 0;
        v67 = I32(v64 + 12);
        if (v67 != 0)
        {
            v66 = 6;
            W32(v64 + 12, v67 - 100);
            v60 = I32(a7);
        }
        L_BFE14:;
        v68 = a10 + 1;
        v69 = g + v2 + 14416;
        v70 = a14;
        v71 = draw_number(v7, v60, I32(v69 + 12), 854, a13 + 19, v68, v56, 3, 7, v66, a14, v62, v63, v65);
        v72 = a13 + 83;
        v73 = v71 + I32(a7);
        W32(a7, v73);
        sprite_put(v73 * 4 + s + 132, 640, v72, 320, 167, v6, 0, 0, 320, 167, v56);
        spr_set_rect(I32(v7 + I32(a7) * 4 + 132), 640, (short)(a13 + 86), 320, 72);
        spr_set_src(I32(v7 + I32(a7) * 4 + 132), 50, 50, 4, 4);
        spr_set_colour(I32(v7 + I32(a7) * 4 + 132), 64, 128, 255, v59);
        v74 = I32(a7) + 1;
        W32(a7, v74);
        v75 = I32(g + v57 + 388) - I32(v69 + 12) + I32(g + v57 + 392);
        if (v75 <= 0)
        {
            v76 = 64;
            v77 = 64;
            v78 = 18;
            if (v75 > -1) goto L_BFFAC;
            goto L_BFFB8;
        }
        L_BFFAC:;
        v76 = 255;
        v77 = 255;
        v78 = 0;
        L_BFFB8:;
        v79 = v72 + 19;
        v80 = v78;
        v81 = v76;
        v82 = v77;
        v83 = v74;
        v84 = v7;
        v85 = v75;
        goto L_C060C;
        L_BFFD8:;
        sprite_put(I32(a7) * 4 + s + 132, 640, v4, 320, 167, v6, 0, 0, 320, 167, a11);
        v86 = 64;
        v87 = 64;
        v88 = 255;
        v89 = a6 * 400;
        spr_set_rect(I32(v7 + I32(a7) * 4 + 132), 640, (short)(a13 + 7), 320, 72);
        spr_set_src(I32(v7 + I32(a7) * 4 + 132), 50, 50, 4, 4);
        v90 = a14 * 96;
        v91 = ((int)(long)((ulong)((long)v90 * 2155905153L) >> 32) >> 7) - (v90 >> 31) & 0xFF;
        spr_set_colour(I32(v7 + I32(a7) * 4 + 132), 64, 128, 255, v91);
        v92 = I32(a7) + 1;
        W32(a7, v92);
        v93 = I32(g + v89 + 388);
        if (v93 <= 0)
        {
            v86 = 255;
            v88 = 64;
            if (v93 <= -1) goto L_C012C;
            v87 = 255;
            v88 = 255;
        }
        L_C012C:;
        v94 = draw_number(v7, v92, 0, 854, a13 + 19, a10 + 1, a11, 3, 7, 0, a14, v86, v87, v88);
        v95 = a13 + 83;
        v96 = v94 + I32(a7);
        W32(a7, v96);
        sprite_put(v96 * 4 + s + 132, 640, v95, 320, 167, v6, 0, 0, 320, 167, a11);
        spr_set_rect(I32(v7 + I32(a7) * 4 + 132), 640, (short)(a13 + 86), 320, 72);
        spr_set_src(I32(v7 + I32(a7) * 4 + 132), 50, 50, 4, 4);
        spr_set_colour(I32(v7 + I32(a7) * 4 + 132), 64, 128, 255, v91);
        v97 = I32(a7) + 1;
        W32(a7, v97);
        v98 = I32(g + v89 + 392) + I32(g + v89 + 388);
        if (v98 <= 0)
        {
            v99 = 64;
            v100 = 64;
            v101 = 18;
            if (v98 > -1) goto L_C02AC;
            goto L_C02B8;
        }
        L_C02AC:;
        v99 = 255;
        v100 = 255;
        v101 = 0;
        L_C02B8:;
        v102 = draw_number(v7, v97, v98, 854, v95 + 19, a10 + 1, a11, 3, 7, v101, a14, 255, v99, v100);
        W32(a7, v102 + I32(a7));
        goto L_BF2FC;
        L_C031C:;
        v56 = a11;
        sprite_put(I32(a7) * 4 + s + 132, 640, v4, 320, 167, v6, 0, 0, 320, 167, a11);
        v103 = 64;
        v104 = 64;
        v105 = 255;
        v106 = a6 * 400;
        spr_set_rect(I32(v7 + I32(a7) * 4 + 132), 640, (short)(a13 + 7), 320, 72);
        spr_set_src(I32(v7 + I32(a7) * 4 + 132), 50, 50, 4, 4);
        v107 = a14 * 96;
        v108 = ((int)(long)((ulong)((long)v107 * 2155905153L) >> 32) >> 7) - (v107 >> 31) & 0xFF;
        spr_set_colour(I32(v7 + I32(a7) * 4 + 132), 64, 128, 255, v108);
        v109 = I32(a7) + 1;
        v110 = 6;
        W32(a7, v109);
        v111 = I32(g + v106 + 388);
        if (v111 <= 0)
        {
            v103 = 255;
            v105 = 64;
            v110 = 10;
            if (v111 <= -1) goto L_C0474;
            v104 = 255;
            v105 = 255;
            v110 = 0;
        }
        L_C0474:;
        v68 = a10 + 1;
        v70 = a14;
        v112 = draw_number(v7, v109, v111, 854, a13 + 19, v68, v56, 3, 7, v110, a14, v103, v104, v105);
        v113 = a13 + 83;
        v114 = v112 + I32(a7);
        W32(a7, v114);
        sprite_put(v114 * 4 + s + 132, 640, v113, 320, 167, v6, 0, 0, 320, 167, v56);
        spr_set_rect(I32(v7 + I32(a7) * 4 + 132), 640, (short)(a13 + 86), 320, 72);
        spr_set_src(I32(v7 + I32(a7) * 4 + 132), 50, 50, 4, 4);
        spr_set_colour(I32(v7 + I32(a7) * 4 + 132), 64, 128, 255, v108);
        v115 = I32(a7) + 1;
        W32(a7, v115);
        v116 = I32(g + v106 + 392);
        if (v116 <= 0)
        {
            v117 = 64;
            v118 = 64;
            v119 = 18;
            if (v116 > -1) goto L_C05E4;
            goto L_C05F0;
        }
        L_C05E4:;
        v117 = 255;
        v118 = 255;
        v119 = 0;
        L_C05F0:;
        v79 = v113 + 19;
        v80 = v119;
        v81 = v117;
        v82 = v118;
        v83 = v115;
        v84 = v7;
        v85 = v116;
        L_C060C:;
        v120 = draw_number(v84, v83, v85, 854, v79, v68, v56, 3, 7, v80, v70, 255, v81, v82);
        W32(a7, v120 + I32(a7));
        if (I32(g + 14428) != 0) goto L_BF2FC;
        if (I32(g + 14432) != 0) goto L_BF2FC;
        if (I32(g + 14436) != 0) goto L_BF2FC;
        if (I32(g + 14440) != 0) goto L_BF2FC;
        W32(s + 7120, 1);
        goto L_BF2FC;
        L_C068C:;
        v17 = a10 + 1;
        sprite_put(I32(a8) * 4 + s + 132, 764, a13 + 73, 72, 20, v17, 124, 250, 72, 20, 1);
        spr_set_rect(I32(v7 + I32(a8) * 4 + 132), 718, (short)(a13 + 13), 163, 59);
        v121 = 0;
        v122 = 720;
        v123 = 326;
        v124 = I32(a8) * 4 + 128;
        v125 = 118;
        L_C0738:;
        spr_set_src(I32(v7 + v124 + 4), v121, v122, v123, v125);
        spr_set_colour(I32(v7 + I32(a8) * 4 + 132), 255, 255, 255, 255);
        goto L_BF140;
        L_C077C:;
        v17 = a10 + 1;
        sprite_put(I32(a8) * 4 + s + 132, 764, a13 + 73, 72, 20, v17, 124, 230, 72, 20, 1);
        spr_set_rect(I32(v7 + I32(a8) * 4 + 132), 720, (short)(a13 + 13), 158, 59);
        v126 = 326;
        v127 = 720;
        v128 = 316;
        v129 = I32(a8) * 4 + 128;
        v130 = 118;
        L_C0828:;
        spr_set_src(I32(v7 + v129 + 4), v126, v127, v128, v130);
        spr_set_colour(I32(v7 + I32(a8) * 4 + 132), 255, 255, 255, 255);
        goto L_BFB1C;
    }

    public static int scene16_standings(int s, int g, int a3, int a4)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v15 = 0;
        int v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, cr1 = 0, cr2 = 0, cr3 = 0, cr4 = 0, v24 = 0, v25 = 0;
        int v26 = 0;
        long v14 = 0;
        int sp = Enter(320);
        v1 = 10;
        if (a4 == 1) goto L_C0E2C;
        if (a4 <= 1)
        {
            if (a4 != 0) goto L_C0E28;
            v1 = 10;
            W32(s + 7128, 3);
            W32(a3 + 28, a4);
            W32(a3 + 20, a4);
            W32(a3 + 56, a4);
            W32(a3 + 52, a4);
            W32(a3 + 48, a4);
            W32(a3 + 44, a4);
            W32(a3 + 40, a4);
            W32(a3 + 36, a4);
            W32(a3 + 32, a4);
            goto L_C0E2C;
        }
        if (a4 == 2)
        {
            v2 = pad_pressed(0);
            v3 = pad_confirm_mask();
            if ((v2 & v3) == 0) goto L_C0E28;
            snd_play_auto(0x255AE0, 2, 2, 0, 0);
            v1 = 11;
            W32(a3, 1);
            goto L_C0E2C;
        }
        if (a4 == 5) goto L_C0ED8;
        L_C0E28:;
        v1 = 0;
        L_C0E2C:;
        return Leave(320, v1);
        L_C0ED8:;
        v4 = I32(a3 + 68);
        v5 = I32(a3 + 16);
        v6 = I32(a3 + 80);
        W32(sp + 160, I32(a3 + 64));
        W32(sp + 164, v6);
        W64(sp + 128, 1);
        v7 = I32(a3 + 76);
        v8 = I32(a3 + 84);
        sprite_put(v4 * 4 + s + 132, 0, 0, 1280, 720, v5, 0, 0, 1280, 720, 1);
        v9 = 0;
        spr_set_colour(I32(s + I32(a3 + 68) * 4 + 132), 255, 255, 255, U8(a3 + 15));
        L_C0F84:;
        v10 = v9 * 4;
        v11 = v9 * 64 - v10 + g + 28;
        v12 = v10 + s + 7148;
        v13 = 2 - (I32(g) != 3 ? 1 : 0);
        v14 = 501;
        while (true)
        {
            v15 = I32(a3 + 16);
            v16 = I32(a3 + 12);
            v17 = v9;
            v18 = I32(v11);
            v19 = I32(v12);
            v20 = I32(v11 - 20);
            W64(sp + 128, (long)v16);
            W64(sp + 136, 255);
            W64(sp + 144, 255);
            W64(sp + 152, 255);
            draw_face(v18 * 4 + s + 132, v7, v9, v20, v19, v13, 0, (int)v14, v15, 1, v16, 255, 255, 255);
            v21 = I32(a3 + 16);
            v9 = v9 + 1;
            v22 = I32(a3 + 12);
            W64(sp + 136, 300);
            W64(sp + 152, (long)v22);
            W64(sp + 144, v14);
            W64(sp + 128, 1);
            v23 = draw_standing_row(s, g, v7, 9, v17, sp + 160, sp + 164, v8, v21, 1, 300, (int)v14, v22);
            cr1 = Cmp(v9, 3);
            cr2 = Cmp(v9, 1);
            v8 = v8 + v23;
            if (v9 > 3)
            {
                if (I32(s + 7128) != 3) goto L_C0E28;
                v24 = I32(a3 + 60);
                v25 = I32(a3 + 16);
                v26 = I32(a3 + 12);
                W64(sp + 128, 518);
                draw_button_help(v24 * 4 + s + 132, v25 + 2, 1, v26, 255, 255, 255, 1);
                v1 = 0;
                goto L_C0E2C;
            }
            if ((cr2 & 2) != 0)
            {
                v14 = 0;
                goto L_C10C4;
            }
            cr3 = Cmp(v9, 0);
            cr4 = Cmp(v9, 2);
            if ((cr2 & 4) == 0)
            {
                if ((cr3 & 2) == 0) goto L_C10C4;
                goto L_C0F84;
            }
            if ((cr4 & 2) != 0)
            {
                v14 = 167;
                goto L_C10C4;
            }
            if ((cr1 & 2) != 0)
            {
                v14 = 334;
            }
        L_C10C4:;
            v11 = v11 + 60;
            v12 = v12 + 4;
            v13 = 1;
        }
    }

    public static int scene15_lineup(int s, int g, int a3, int a4)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v13 = 0, v14 = 0, v15 = 0;
        int v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, cr1 = 0, cr2 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0;
        int v28 = 0;
        long v12 = 0;
        int sp = Enter(320);
        if ((uint)a4 <= 5U)
        {
            switch (a4)
            {
                case 0:
                    v1 = 10;
                    W32(a3 + 28, 0);
                    W32(a3 + 20, 0);
                    W32(a3 + 56, 0);
                    W32(a3 + 52, 0);
                    W32(a3 + 48, 0);
                    W32(a3 + 44, 0);
                    W32(a3 + 40, 0);
                    W32(a3 + 36, 0);
                    W32(a3 + 32, 0);
                    goto L_C123C;
                case 1:
                    v1 = 10;
                    goto L_C123C;
                case 2:
                    v22 = pad_pressed(0);
                    v23 = pad_confirm_mask();
                    if ((v22 & v23) == 0)
                    {
                        v27 = pad_pressed(0);
                        v28 = pad_cancel_mask();
                        if ((v27 & v28) == 0) goto L_C1238;
                        snd_play_auto(0x255AA0, 2, 2, 0, 1);
                        v1 = 12;
                        W32(a3, 1);
                        goto L_C123C;
                    }
                    snd_play_auto(0x255A80, 2, 2, 0, 1);
                    v1 = 11;
                    W32(a3, 1);
                    goto L_C123C;
                case 3:
                    goto L_C1238;
                case 4:
                    petal_step(s + 9928, I32(s + 9960), 6, -1, -1, -1, -1);
                    v1 = 0;
                    goto L_C123C;
                case 5:
                    goto L_C12C8;
            }
            Leave(320); return 0;
        }
        L_C1238:;
        v1 = 0;
        L_C123C:;
        return Leave(320, v1);
        L_C12C8:;
        v2 = I32(a3 + 68);
        v3 = I32(a3 + 16);
        v4 = I32(a3 + 80);
        W32(sp + 160, I32(a3 + 64));
        W32(sp + 164, v4);
        W64(sp + 128, 1);
        v5 = I32(a3 + 76);
        v6 = I32(a3 + 84);
        sprite_put(v2 * 4 + s + 132, 0, 0, 1280, 720, v3, 0, 0, 1280, 720, 1);
        v7 = 0;
        spr_set_colour(I32(s + I32(a3 + 68) * 4 + 132), 255, 255, 255, U8(a3 + 15));
        L_C1378:;
        v8 = v7 * 4;
        v9 = v7 * 64 - v8 + g + 28;
        v10 = v8 + s + 7148;
        v11 = 2 - (I32(g) != 3 ? 1 : 0);
        v12 = 501;
        while (true)
        {
            v13 = I32(a3 + 16);
            v14 = I32(a3 + 12);
            v15 = v7;
            v16 = I32(v9);
            v17 = I32(v10);
            v18 = I32(v9 - 20);
            W64(sp + 128, (long)v14);
            W64(sp + 136, 255);
            W64(sp + 144, 255);
            W64(sp + 152, 255);
            draw_face(v16 * 4 + s + 132, v5, v7, v18, v17, v11, 0, (int)v12, v13, 1, v14, 255, 255, 255);
            v19 = I32(a3 + 16);
            v20 = I32(a3 + 12);
            v7 = v7 + 1;
            W64(sp + 136, 300);
            W64(sp + 152, (long)v20);
            W64(sp + 128, 1);
            W64(sp + 144, v12);
            v21 = draw_standing_row(s, g, v5, 7, v15, sp + 160, sp + 164, v6, v19, 1, 300, (int)v12, v20);
            cr1 = Cmp(v7, 3);
            if (v7 > 3)
            {
                v24 = I32(a3 + 60);
                v25 = I32(a3 + 16);
                v26 = I32(a3 + 12);
                W64(sp + 128, 515);
                draw_button_help(v24 * 4 + s + 132, v25 + 2, 1, v26, 255, 255, 255, 1);
                v1 = 0;
                goto L_C123C;
            }
            cr2 = Cmp(v7, 1);
            v6 = v6 + v21;
            if (v7 == 1)
            {
                v12 = 0;
                goto L_C14B4;
            }
            if ((cr2 & 4) == 0)
            {
                if (v7 != 0) goto L_C14B4;
                goto L_C1378;
            }
            if (v7 == 2)
            {
                v12 = 167;
                goto L_C14B4;
            }
            if ((cr1 & 2) != 0)
            {
                v12 = 334;
            }
        L_C14B4:;
            v9 = v9 + 60;
            v10 = v10 + 4;
            v11 = 1;
        }
    }

    public static void draw_score_table(int s, int g, int a3, long a4)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0, v15 = 0;
        int cr1 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, cr2 = 0, cr3 = 0, cr4 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, cr5 = 0;
        int v25 = 0, v26 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0;
        long v8 = 0;
        int sp = Enter(336);
        W32(sp + 176, a3);
        v1 = 0;
        v2 = 354;
        W32(sp + 160, 189);
        W32(sp + 164, 337);
        L_C16B8:;
        v3 = 501;
        v4 = 2 - (I32(g) != 3 ? 1 : 0);
        L_C16D8:;
        v5 = v1 * 4;
        v6 = v1 * 64 - v5;
        v7 = v1;
        v8 = (long)v3;
        v9 = I32(g + v6 + 8);
        v10 = I32(g + v6 + 28);
        v11 = I32(s + v5 + 7148);
        W64(sp + 152, 255);
        W64(sp + 136, 255);
        W64(sp + 144, 255);
        W64(sp + 128, a4);
        draw_face(v10 * 4 + s + 132, 3, v1, v9, v11, v4, 0, v3, a3 + 1, 1, (int)a4, 255, 255, 255);
        v1 = v1 + 1;
        W64(sp + 128, 1);
        W64(sp + 136, 300);
        W64(sp + 144, (long)v3);
        W64(sp + 152, a4);
        v12 = draw_standing_row(s, g, 3, 6, v7, sp + 160, sp + 164, v2, a3, 1, 300, v3, (int)a4);
        v13 = v1 * 4;
        v2 = v2 + v12;
        v14 = v13 + s + 7148;
        v15 = v1 * 64 - v13 + g + 28;
        do
        {
            cr1 = Cmp(v1, 1);
            v16 = v15 - 20;
            v17 = v1;
            v18 = v15;
            v19 = v14;
            cr2 = Cmp(v1, 0);
            cr3 = Cmp(v1, 2);
            cr4 = Cmp(v1, 3);
            v15 = v15 + 60;
            v14 = v14 + 4;
            if (v1 == 1)
            {
                v3 = 0;
                v4 = 1;
                goto L_C16D8;
            }
            if ((cr1 & 4) == 0)
            {
                if ((cr2 & 2) == 0) goto L_C182C;
                goto L_C16B8;
            }
            if ((cr3 & 2) != 0)
            {
                v3 = 167;
                v4 = 1;
                goto L_C16D8;
            }
            if ((cr4 & 2) != 0) goto L_C1960;
        L_C182C:;
            v20 = I32(v18);
            v1 = v1 + 1;
            v21 = I32(v16);
            v22 = I32(v19);
            W64(sp + 152, 255);
            W64(sp + 136, 255);
            W64(sp + 144, 255);
            W64(sp + 128, a4);
            draw_face(v20 * 4 + s + 132, 3, v17, v21, v22, 1, 0, (int)v8, a3 + 1, 1, (int)a4, 255, 255, 255);
            W64(sp + 128, 1);
            W64(sp + 136, 300);
            W64(sp + 144, v8);
            W64(sp + 152, a4);
            v23 = draw_standing_row(s, g, 3, 6, v17, sp + 160, sp + 164, v2, a3, 1, 300, (int)v8, (int)a4);
            v2 = v2 + v23;
        } while (v1 <= 3);
        v24 = I32(s + 7128);
        cr5 = Cmp(v24, 1);
        if (v24 == 1) goto L_C1A14;
        L_C18D0:;
        if ((cr5 & 4) == 0)
        {
            if (v24 != 0) goto L_C18E4;
            v30 = I32(sp + 176);
            W64(sp + 128, 4111);
            W64(sp + 136, 519);
            draw_button_help(s + 1984, v30 + 2, 1, (int)a4, 255, 255, 255, 2);
            goto L_C18E4;
        }
        if (v24 == 2)
        {
            v29 = I32(sp + 176);
            W64(sp + 128, 529);
            W64(sp + 136, 1042);
            draw_button_help(s + 1984, v29 + 2, 1, (int)a4, 255, 255, 255, 2);
            goto L_C18E4;
        }
        if (v24 == 3)
        {
            v31 = I32(sp + 176);
            W64(sp + 128, 518);
            draw_button_help(s + 1984, v31 + 2, 1, (int)a4, 255, 255, 255, 1);
        }
        L_C18E4:;
        Leave(336);
        return;
        L_C1960:;
        v25 = I32(g + 208);
        v26 = I32(g + 188);
        v27 = I32(s + 7160);
        W64(sp + 152, 255);
        W64(sp + 136, 255);
        W64(sp + 144, 255);
        W64(sp + 128, a4);
        draw_face(v25 * 4 + s + 132, 3, 3, v26, v27, 1, 0, 334, a3 + 1, 1, (int)a4, 255, 255, 255);
        W64(sp + 128, 1);
        W64(sp + 136, 300);
        W64(sp + 144, 334);
        W64(sp + 152, a4);
        draw_standing_row(s, g, 3, 6, 3, sp + 160, sp + 164, v2, a3, 1, 300, 334, (int)a4);
        v24 = I32(s + 7128);
        cr5 = Cmp(v24, 1);
        if (v24 != 1) goto L_C18D0;
        L_C1A14:;
        v28 = I32(sp + 176);
        W64(sp + 128, 2064);
        W64(sp + 136, 1042);
        draw_button_help(s + 1984, v28 + 2, 1, (int)a4, 255, 255, 255, 2);
        goto L_C18E4;
    }

    public static int score_table_step(int s, int g, int a3)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0;
        int v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0;
        if ((uint)a3 <= 5U)
        {
            switch (a3)
            {
                case 0:
                    W32(s + 7084, 5);
                    W32(s + 7080, 1);
                    rank_seats(s, g);
                    v3 = 10;
                    goto L_C1BE4;
                case 1:
                    v10 = I32(s + 7080);
                    if (v10 == 1) goto L_C1E20;
                    if (v10 != 2) goto L_C1BE0;
                    v3 = 10;
                    W32(s + 7084, 0);
                    W32(s + 7080, 3);
                    goto L_C1BE4;
                case 2:
                    if (I32(s + 7080) != 3) goto L_C1BE0;
                    v9 = I32(s + 7128);
                    if (v9 == 1)
                    {
                        v18 = pad_pressed(0);
                        v19 = v18 & 4096;
                        if (v19 == 0) goto L_C1F20;
                        snd_play_auto(0x255A80, 2, 2, 0, 1);
                        v3 = 0;
                        W32(s + 7128, 2);
                        goto L_C1BE4;
                    }
                    if (v9 <= 1) goto L_C1F6C;
                    if (v9 == 2) goto L_C1EC8;
                    if (v9 != 3) goto L_C1BE0;
                    pad_pressed(0);
                    pad_confirm_mask();
                    v3 = 0;
                    goto L_C1BE4;
                case 3:
                    v5 = I32(s + 7080);
                    v3 = 10;
                    if (v5 == 5) goto L_C1BE4;
                    if (v5 == 6)
                    {
                        v11 = I32(s + 7084);
                        v3 = 13;
                        if (v11 == 0) goto L_C1BE4;
                        v12 = v11 - 1;
                        W32(s + 7084, v12);
                        if (v12 >= 0) goto L_C1BE0;
                        v3 = 0;
                        W32(s + 7084, 0);
                        goto L_C1BE4;
                    }
                    if (v5 != 4) goto L_C1BE0;
                    v6 = pad_pressed(0);
                    v7 = pad_confirm_mask();
                    v8 = v6 & v7;
                    if (v8 == 0)
                    {
                        v16 = I32(s + 7084);
                        if (v16 != 0) goto L_C1E50;
                    }
                    v3 = 10;
                    W32(s + 7084, 0);
                    W32(s + 7080, 5);
                    goto L_C1BE4;
                case 4:
                    goto L_C1BE0;
                case 5:
                    v4 = I32(s + 7080);
                    if ((uint)v4 > 6U) goto L_C1BE0;
                    switch (v4)
                    {
                        case 0: case 5:
                            goto L_C1BE0;
                        case 1:
                            goto L_C1BC0;
                        case 2: case 3:
                            draw_score_table(s, g, 100, 255);
                            v3 = 0;
                            goto L_C1BE4;
                        case 4:
                            v2 = I32(s + 7084);
                            v1 = s;
                            goto L_C1BCC;
                        case 6:
                            v13 = 10 - I32(s + 7084);
                            sprite_put(s + 2544, 0, 0, 1280, 720, 255, 0, 0, 1280, 720, 1);
                            spr_set_colour(I32(s + 2544), 255, 255, 255, v13 * 255 / 10 & 0xFF);
                            goto L_C1BE0;
                    }
                    return 0;
            }
            return 0;
        L_C1BC0:;
            v1 = s;
            v2 = 5 - I32(s + 7084);
        L_C1BCC:;
            draw_score_table(v1, g, 100, (long)(v2 * 51));
        }
        L_C1BE0:;
        v3 = 0;
        L_C1BE4:;
        return v3;
        L_C1E20:;
        v14 = pad_pressed(0);
        v15 = pad_confirm_mask();
        v8 = v14 & v15;
        if (v8 != 0) goto L_C1E6C;
        v16 = I32(s + 7084);
        if (v16 == 0) goto L_C1E6C;
        L_C1E50:;
        v17 = v16 - 1;
        W32(s + 7084, v17);
        if (v17 >= 0) goto L_C1BE0;
        v3 = 0;
        W32(s + 7084, v8);
        goto L_C1BE4;
        L_C1E6C:;
        v3 = 0;
        W32(s + 7084, 30);
        W32(s + 7080, 2);
        goto L_C1BE4;
        L_C1EC8:;
        v20 = pad_pressed(0);
        v21 = pad_confirm_mask();
        v19 = v20 & v21;
        if (v19 != 0)
        {
            snd_play_auto(0x255A80, 2, 2, 0, 1);
            v3 = 13;
            W32(s + 7084, 10);
            W32(s + 7080, 6);
            goto L_C1BE4;
        }
        L_C1F20:;
        v22 = pad_pressed(0);
        v23 = pad_cancel_mask();
        if ((v22 & v23) == 0) goto L_C1BE0;
        snd_play_auto(0x255AA0, 2, 2, 0, 1);
        v3 = 0;
        W32(s + 7128, v19);
        goto L_C1BE4;
        L_C1F6C:;
        if (v9 != 0) goto L_C1BE0;
        v24 = pad_pressed(0);
        if ((v24 & 0x8000) != 0)
        {
            snd_play_auto(0x255A80, 2, 2, 0, 1);
            v3 = 0;
            W32(s + 7128, 1);
            goto L_C1BE4;
        }
        v25 = pad_pressed(0);
        v26 = pad_confirm_mask();
        if ((v25 & v26) == 0)
        {
            v32 = pad_pressed(0);
            v33 = pad_cancel_mask();
            if ((v32 & v33) == 0) goto L_C1BE0;
            v27 = 0x255AA0;
            v28 = 2;
            v29 = 2;
            v30 = 0;
            v31 = 1;
            goto L_C1FF0;
        }
        v27 = 0x255A80;
        v28 = 2;
        v29 = 2;
        v30 = 0;
        v31 = 1;
        L_C1FF0:;
        snd_play_auto(v27, v28, v29, v30, v31);
        v3 = 12;
        W32(s + 7084, 5);
        W32(s + 7080, 4);
        goto L_C1BE4;
    }

    public static void draw_points_move(long a1, int a2, int a3, int a4, int a5, int a6, int a7)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, cr1 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0;
        int v14 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0, cr2 = 0;
        int v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0;
        long v15 = 0;
        int sp = Enter(384);
        W64(sp + 176, a1);
        W32(sp + 184, a4);
        W32(sp + 188, a6);
        if (a7 != 0)
        {
            v1 = 403;
            v2 = 3;
            W32(sp + 160, 253);
            W32(sp + 164, 337);
            goto L_C20F0;
        }
        v1 = 354;
        v2 = 0;
        W32(sp + 160, 189);
        W32(sp + 164, 332);
        L_C20F0:;
        v3 = I32(sp + 184);
        W32(sp + 204, a3 + 2);
        W64(sp + 224, (long)(sp + 160));
        W32(sp + 192, (int)a1 + 748);
        v4 = I32(sp + 188);
        v5 = v2;
        v6 = a2 + 28;
        v7 = a2 + 388;
        v8 = 0;
        v9 = 0;
        W32(sp + 196, a3 + 1);
        W32(sp + 200, (int)a1 + 1940);
        W32(sp + 208, (int)a1 + 1984);
        L_C215C:;
        cr1 = Cmp(v8, 1);
        if (v8 == 1)
        {
            v16 = 0;
            v10 = 1;
            goto L_C217C;
        }
        if ((cr1 & 4) == 0)
        {
            if (v8 != 0) goto L_C2178;
            v16 = 501;
            v10 = 2;
            if (I32(a2) == 3) goto L_C217C;
            v10 = 1;
            goto L_C217C;
        }
        if (v8 == 2)
        {
            v16 = 167;
            v10 = 1;
            goto L_C217C;
        }
        if (v8 == 3)
        {
            v16 = 334;
            v10 = 1;
            goto L_C217C;
        }
        L_C2178:;
        v10 = 1;
        L_C217C:;
        if (v4 != 0) goto L_C2310;
        v11 = I32(v7);
        v12 = (int)((uint)v11 >> 30) & 2;
        if (v11 > 0)
        {
            v12 = 1;
        }
        v13 = I32(v6);
        v14 = v8;
        v15 = (long)v16;
        v17 = I32(a2 + v9 + 8);
        W64(sp + 128, (long)v3);
        W64(sp + 136, 255);
        W64(sp + 144, 255);
        W64(sp + 152, 255);
        draw_face(v13 * 4 + (int)a1 + 132, v5, v8, v17, v12, v10, 0, v16, a3, 1, v3, 255, 255, 255);
        if (a5 > 4)
        {
            v18 = v14;
            v19 = v1;
            v20 = (int)a1;
            v21 = a2;
            v22 = v5;
            v23 = 0;
            goto L_C2228;
        }
        if (a5 == 4)
        {
            v18 = v14;
            v19 = v1;
            v20 = (int)a1;
            v21 = a2;
            v22 = v5;
            v23 = 1;
            goto L_C2228;
        }
        if (a5 > 2)
        {
            v18 = v14;
            v19 = v1;
            v20 = (int)a1;
            v21 = a2;
            v22 = v5;
            v23 = 2;
            goto L_C2228;
        }
        if (a5 == 2)
        {
            v18 = v14;
            v19 = v1;
            v20 = (int)a1;
            v21 = a2;
            v22 = v5;
            v23 = 4;
            goto L_C2228;
        }
        v18 = v14;
        v19 = v1;
        v20 = (int)a1;
        v21 = a2;
        v22 = v5;
        v23 = 3;
        L_C2228:;
        v24 = (int)I64(sp + 224);
        W64(sp + 128, 1);
        W64(sp + 136, 300);
        W64(sp + 144, v15);
        W64(sp + 152, (long)v3);
        v25 = draw_standing_row(v20, v21, v22, v23, v18, v24, sp + 164, v19, a3, 1, 300, (int)v15, v3);
        v26 = I32(sp + 204);
        v1 = v1 + v25;
        v27 = I32(sp + 200);
        W64(sp + 128, 520);
        draw_button_help(v27, v26, 1, v3, 255, 255, 255, 1);
        L_C2290:;
        cr2 = Cmp(v8, 3);
        v6 = v6 + 60;
        v9 = v9 + 60;
        v7 = v7 + 400;
        v8 = v8 + 1;
        if ((cr2 & 2) == 0) goto L_C215C;
        Leave(384);
        return;
        L_C2310:;
        if (I32(sp + 188) != 1)
        {
            v36 = I32(v6);
            v37 = I32(a2 + v9 + 8);
            W64(sp + 128, (long)v3);
            W64(sp + 136, 255);
            W64(sp + 144, 255);
            W64(sp + 152, 255);
            draw_face(v36 * 4 + (int)a1 + 132, v5, v8, v37, 0, v10, 0, v16, a3, 1, v3, 255, 255, 255);
            goto L_C2290;
        }
        if (I32(a2 + 12260) == v8)
        {
            v38 = I32(sp + 196);
            v39 = I32(sp + 192);
            W64(sp + 128, 1);
            sprite_put(v39, 257, v16 + 124, 43, 43, v38, 7740, 0, 43, 43, 1);
            spr_set_colour(I32((int)I64(sp + 176) + 748), 255, 255, 255, I32(sp + 184) & 0xFF);
        }
        v28 = I32(v6 + 12);
        v29 = 1;
        if (v28 != 0)
        {
            v29 = 0;
            if (v28 != 3) goto L_C2338;
            v29 = 2;
        }
        L_C2338:;
        v30 = I32(v6);
        v31 = I32(a2 + v9 + 8);
        W64(sp + 128, (long)v3);
        W64(sp + 136, 255);
        W64(sp + 144, 255);
        W64(sp + 152, 255);
        draw_face(v30 * 4 + (int)a1 + 132, v5, v8, v31, v29, v10, 0, v16, a3, 1, v3, 255, 255, 255);
        v32 = (int)I64(sp + 224);
        W64(sp + 136, 300);
        W64(sp + 144, (long)v16);
        W64(sp + 128, 1);
        W64(sp + 152, (long)v3);
        v33 = draw_standing_row((int)a1, a2, v5, 5, v8, v32, sp + 164, v1, a3, 1, 300, v16, v3);
        v34 = I32(sp + 204);
        v1 = v1 + v33;
        v35 = I32(sp + 208);
        W64(sp + 128, 517);
        draw_button_help(v35, v34, 1, v3, 255, 255, 255, 1);
        goto L_C2290;
    }

    public static void points_move_step(int a1, int a2)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        long v5 = 0;
        v1 = I32(a1 + 7080);
        if ((uint)v1 <= 8U)
        {
            switch (v1)
            {
                case 0:
                    goto L_C271C;
                case 1:
                    v5 = (long)(uint)a1;
                    v12 = I32(a1 + 7084) - 1;
                    W32(a1 + 7084, v12);
                    if (v12 < 0)
                    {
                        v12 = 0;
                        W32(a1 + 7084, 0);
                    }
                    v13 = 30 - v12;
                    v6 = a2;
                    v7 = 100;
                    v9 = 999;
                    v10 = 1;
                    v11 = 1;
                    v8 = v13 * 255 / 30;
                    goto L_C2764;
                case 2:
                    W32(a1 + 7084, I32(a1 + 7084) - 1);
                    sprites_hide_all(a1);
                    draw_points_move((long)(uint)a1, a2, 20, 255, 999, 1, 0);
                    if (I32(a1 + 7084) >= 0) goto L_C26FC;
                    goto L_C2730;
                case 3:
                    v5 = (long)(uint)a1;
                    v14 = I32(a1 + 7084) - 1;
                    W32(a1 + 7084, v14);
                    if (v14 < 0)
                    {
                        v14 = 0;
                        W32(a1 + 7084, 0);
                    }
                    v6 = a2;
                    v9 = v14;
                    v7 = 20;
                    v8 = 255;
                    v10 = 1;
                    v11 = 0;
                    goto L_C2764;
                case 4:
                    if (I32(a1 + 7084) >= 0) goto L_C26FC;
                    goto L_C2730;
                case 5:
                    goto L_C265C;
                case 6: case 7:
                    goto L_C26FC;
                case 8:
                    goto L_C273C;
            }
            return;
        L_C265C:;
            v2 = I32(a1 + 7084) - 1;
            W32(a1 + 7084, v2);
            if (v2 < 0)
            {
                v2 = 0;
                W32(a1 + 7084, 0);
            }
            v3 = 30 - v2;
            sprite_put(a1 + 2544, 0, 0, 1280, 720, 254, 0, 0, 1280, 720, 1);
            spr_set_colour(I32(a1 + 2544), 255, 255, 255, v3 * 255 / 30 & 0xFF);
        }
        L_C26FC:;
        return;
        L_C271C:;
        v4 = I32(a1 + 7084) - 1;
        W32(a1 + 7084, v4);
        if (v4 >= 0) goto L_C26FC;
        L_C2730:;
        W32(a1 + 7084, 0);
        goto L_C26FC;
        L_C273C:;
        sprites_hide_all(a1);
        v5 = (long)(uint)a1;
        v6 = a2;
        v7 = 20;
        v8 = 255;
        v9 = 999;
        v10 = 1;
        v11 = 0;
        L_C2764:;
        draw_points_move(v5, v6, v7, v8, v9, v10, v11);
    }

    public static void text_button_glyphs(int s, int a2, int a3, int a4, int a6, int a7, int a8, int a9, int a10, int a11)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0;
        int v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0;
        int sp = Enter(416);
        v1 = a2;
        v2 = a3 + a7 - 1;
        button_glyphs_clear(s);
        v3 = a11;
        v4 = a4 + a6;
        v5 = a11;
        v6 = a2;
        v7 = 463;
        v8 = 0;
        v9 = U8(a11);
        v10 = a2;
        v11 = v9 & 0xFF;
        v12 = a2;
        v13 = a2;
        v14 = a2;
        v15 = 1980;
        if (v11 == 0) goto L_C2A5C;
        L_C2958:;
        v16 = U8(v5 + 1);
        if (v11 == 37) goto L_C2B00;
        L_C2964:;
        W8(sp + 144, v9);
        W8(sp + 145, v16);
        W8(sp + 147, 0);
        W8(sp + 146, 0);
        v17 = strncmp(sp + 144, 0x255AF0, 2);
        if (v17 != 0)
        {
            v28 = strncmp(sp + 144, 2448120, 2);
            if (v28 != 0)
            {
                v30 = strncmp(sp + 144, 0x255B00, 2);
                if (v30 == 0)
                {
                    v18 = v3;
                    v19 = v14;
                    v20 = v2;
                    v21 = s + v15 + 4;
                    v22 = 16;
                    v23 = 16;
                    v24 = a8;
                    v25 = 384;
                    v26 = 32;
                    goto L_C29C0;
                }
                v31 = strncmp(sp + 144, 0x255B08, 2);
                if (v31 != 0)
                {
                    v32 = strncmp(sp + 144, 0x255B10, 2);
                    if (v32 != 0)
                    {
                        v33 = strncmp(sp + 144, 0x255B18, 2);
                        if (v33 != 0) goto L_C2A2C;
                        v18 = v3;
                        v19 = v10;
                        v20 = v2;
                        v21 = s + v15 + 4;
                        v22 = 16;
                        v23 = 16;
                        v24 = a8;
                        v25 = 384;
                        v26 = 96;
                        goto L_C29C0;
                    }
                    v18 = v3;
                    v19 = v12;
                    v20 = v2;
                    v21 = s + v15 + 4;
                    v22 = 16;
                    v23 = 16;
                    v24 = a8;
                    v25 = 384;
                    v26 = 80;
                    goto L_C29C0;
                }
                v18 = v3;
                v19 = v13;
                v20 = v2;
                v21 = s + v15 + 4;
                v22 = 16;
                v23 = 16;
                v24 = a8;
                v25 = 384;
                v26 = 48;
                goto L_C29C0;
            }
            v18 = v3;
            v19 = v1;
            v20 = v2;
            v21 = s + v15 + 4;
            v22 = 16;
            v23 = 16;
            v24 = a8;
            v25 = 384;
            v26 = 16;
            goto L_C29C0;
        }
        v18 = v3;
        v19 = v6;
        v20 = v2;
        v21 = s + v15 + 4;
        v22 = 16;
        v23 = 16;
        v24 = a8;
        v25 = 384;
        v26 = 0;
        L_C29C0:;
        W8(v18 + 1, 64);
        W8(v18, -127);
        sprite_put(v21, v19, v20, v22, v23, v24, v25, v26, 16, 16, a9);
        spr_set_colour(I32(s + v15 + 4), 255, 255, 255, a10 & 0xFF);
        if (v8 != 16)
        {
            v27 = v8 * 4;
            v8 = v8 + 1;
            W32(s + v27 + 10336, v7);
        }
        v7 = v7 + 1;
        v15 = v15 + 4;
        L_C2A2C:;
        v6 = v6 + v4;
        v1 = v1 + v4;
        v14 = v14 + v4;
        v13 = v13 + v4;
        v12 = v12 + v4;
        v10 = v10 + v4;
        L_C2A44:;
        v3 = v3 + 2;
        v5 = v3;
        v9 = U8(v3);
        v11 = v9 & 0xFF;
        if (v11 != 0) goto L_C2958;
        L_C2A5C:;
        Leave(416);
        return;
        L_C2B00:;
        v29 = v16 & 0xFF;
        if (v29 == 37) goto L_C2A44;
        if (v29 != 99) goto L_C2A44;
        if (U8(v5 + 2) == 45)
        {
            if (U8(v5 + 3) != 45) goto L_C2B20;
            v3 = v3 + 4;
            goto L_C2964;
        }
        L_C2B20:;
        v3 = v3 + 10;
        goto L_C2964;
    }

    public static void draw_plain_sprite(int a1, int a2, int a3, int a4, int a5, int a6, int a7, int a8, int a9, int a10, int a11, int a12)
    {
        int v1 = 0, v2 = 0;
        v1 = a4 * a12 / 100;
        v2 = a12 * a5 / 100;
        sprite_put(a1, a2 - v1 / 2, a3 - v2 / 2, a4 + v1, a5 + v2, a6, a7, a8, a9, a10, a11);
    }

    public static void draw_tile(int a2, int a3, int a4, int a5, int a6, int a7, int a8, int a9, int a10)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0;
        int sp = Enter(224);
        if (I32(a2) != 0)
        {
            if (a8 == 1) goto L_C2DB0;
            v1 = 40;
            v2 = 40;
            v3 = a6;
            if (a8 == 2) goto L_C2E00;
            if (a6 == 0) goto L_C2E80;
            if (a6 == 5) goto L_C2E80;
        }
        L_C2D84:;
        Leave(224);
        return;
        L_C2DB0:;
        if ((uint)a6 > 7U) goto L_C2D84;
        v3 = a6;
        v4 = Shl(1, a6);
        v1 = 40;
        v2 = 60;
        if (((long)v4 & 53) == 0)
        {
            if (((long)v4 & 10) != 0)
            {
                v1 = 30;
                v2 = 65;
                if (a7 == 0) goto L_C2E00;
                goto L_C2DF8;
            }
            if (((long)v4 & 192) == 0) goto L_C2D84;
        L_C2DF8:;
            v1 = 50;
            v2 = 45;
        }
        L_C2E00:;
        W32(sp + 144, 0);
        W32(sp + 148, 0);
        v5 = tile_source_rect(a3, sp + 144, sp + 148, v3, a7 & 0xFF, a8);
        if ((v5 & 0xFF) == 0) goto L_C2D84;
        L_C2E30:;
        if (a6 <= 127)
        {
            sprite_put(a2, a4, a5, v1, v2, a9, I32(sp + 144), I32(sp + 148), v1, v2, a10);
        }
        spr_set_colour(I32(a2), 255, 255, 255, 255);
        Leave(224);
        return;
        L_C2E80:;
        W32(sp + 144, 0);
        W32(sp + 148, 0);
        v6 = tile_source_rect(a3, sp + 144, sp + 148, a6, a7 & 0xFF, a8);
        v1 = 60;
        v2 = 90;
        if ((v6 & 0xFF) != 0) goto L_C2E30;
        goto L_C2D84;
    }

    public static int draw_meld(int a1, int a2, int a3, int a4, int a5, int a6, int a7, int a8, int a9)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, cr1 = 0, v13 = 0;
        int v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, cr2 = 0, v24 = 0, v25 = 0, v26 = 0;
        int v27 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, cr3 = 0, v35 = 0, v36 = 0, v37 = 0, cr4 = 0, v38 = 0;
        v1 = a4 * 100;
        v2 = (v1 + a7) * 4;
        v3 = I32(a2 + v2 + 320);
        v4 = v3 / 16;
        v5 = v3 - v4 * 16 & 0xFF;
        if (v5 == 2)
        {
            v14 = I32(a3);
            v15 = (v1 + a7) * 4 + 324;
            v16 = a5;
            v17 = 0;
            v18 = v15;
            v19 = v15;
            do
            {
                v20 = v14 * 4;
                v21 = v16;
                v22 = v18;
                v23 = v19;
                if (I32(v17 + a9) == v4)
                {
                    v15 = v15 + 4;
                    v19 = v19 + 4;
                    draw_tile(v20 + a1 + 132, I32(a2 + v22), v21, a6 - 4, 1, 1, 1, a8 - 1, 1);
                    v24 = I32(a3) + 1;
                    W32(a3, v24);
                    v18 = v18 + 4;
                    v16 = v16 + 50;
                    draw_tile(v24 * 4 + a1 + 132, I32(a2 + v15), v21, a6 + 6, 1, 1, 1, a8, 1);
                    goto L_C3188;
                }
                v16 = v16 + 40;
                draw_tile(v20 + a1 + 132, I32(a2 + v23), v21, a6, 5, 1, 1, a8, 1);
            L_C3188:;
                cr2 = Cmp(v17, 8);
                v19 = v19 + 4;
                v14 = I32(a3) + 1;
                v18 = v18 + 4;
                v15 = v15 + 4;
                v17 = v17 + 4;
                W32(a3, v14);
            } while ((cr2 & 2) == 0);
            v13 = v16 - a5;
            goto L_C307C;
        }
        if (v5 <= 2)
        {
            v6 = I32(a3);
            v7 = a5;
            v8 = a2 + v2 + 324;
            v9 = 0;
            do
            {
                v10 = v8;
                v11 = v6 * 4 + a1 + 132;
                v12 = v7;
                if (I32(v9 + a9) == v4)
                {
                    v25 = v7;
                    v7 = v7 + 50;
                    draw_tile(v11, I32(v10), v25, a6 + 6, 1, 1, 1, a8, 1);
                    goto L_C304C;
                }
                v7 = v7 + 40;
                draw_tile(v11, I32(v10), v12, a6, 5, 1, 1, a8, 1);
            L_C304C:;
                cr1 = Cmp(v9, 8);
                v8 = v8 + 4;
                v6 = I32(a3) + 1;
                v9 = v9 + 4;
                W32(a3, v6);
            } while ((cr1 & 2) == 0);
            v13 = v7 - a5;
        }
        else
        {
            v13 = 0;
            if (v5 == 3) goto L_C3268;
        }
        L_C307C:;
        return v13;
        L_C3268:;
        v26 = I32(a3);
        v27 = a5;
        v28 = (v1 + a7) * 4 + 324;
        v29 = 0;
        v30 = v28;
        v31 = v28;
        L_C32AC:;
        v32 = v26 * 4;
        v33 = v31;
        v34 = v27;
        cr3 = Cmp(v29, 2);
        if (v29 == 0) goto L_C33B8;
        v35 = v26 * 4;
        v36 = v30;
        if ((cr3 & 2) != 0) goto L_C33B8;
        draw_tile(v35 + a1 + 132, I32(a2 + v36), v34, a6 - 4, 1, 1, 1, a8 - 1, 1);
        v28 = v28 + 4;
        v37 = I32(a3) + 1;
        W32(a3, v37);
        v31 = v31 + 4;
        v30 = v30 + 4;
        v27 = v27 + 50;
        draw_tile(v37 * 4 + a1 + 132, I32(a2 + v28), v34, a6 + 6, 1, 1, 1, a8, 1);
        L_C3388:;
        cr4 = Cmp(v29, 2);
        v31 = v31 + 4;
        v38 = I32(a3) + 1;
        v30 = v30 + 4;
        v28 = v28 + 4;
        v26 = v38;
        W32(a3, v38);
        v29 = v29 + 1;
        if ((cr4 & 2) == 0) goto L_C32AC;
        v13 = v27 - a5;
        goto L_C307C;
        L_C33B8:;
        v27 = v27 + 40;
        draw_tile(v32 + a1 + 132, I32(a2 + v33), v34, a6, 5, 0, 1, a8, 1);
        goto L_C3388;
    }

    public static void draw_discards_seat(int a1, int a2, int a3, int a4)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0;
        if (a3 == 1)
        {
            v1 = 620;
            v2 = 395;
            goto L_C3468;
        }
        if (a3 <= 1)
        {
            v1 = 360;
            v2 = 436;
            if (a3 == 0) goto L_C3468;
            goto L_C3460;
        }
        v1 = 570;
        v2 = 200;
        if (a3 == 2) goto L_C3468;
        v1 = 306;
        v2 = 265;
        if (a3 == 3) goto L_C3468;
        L_C3460:;
        v1 = 0;
        v2 = 0;
        L_C3468:;
        v3 = 0;
        v4 = 40;
        v5 = Cmp(a3, 0) << 0 << 28;
        v6 = a2 + a3 * 400 + 480;
        L_C349C:;
        v7 = I32(v6);
        if ((uint)(v7 - 254) <= 1U) goto L_C34F4;
        v8 = I32(a4);
        if (v8 > 143) goto L_C35B0;
        if ((v7 & 0xFF) <= 127) goto L_C3678;
        v9 = v7 - 128;
        if (a3 == 1)
        {
            v3 = v3 + 1;
            draw_tile(v8 * 4 + a1 + 132, v9, v1 + 5, v2 - 14, 2, 1, 1, v4, 1);
            v19 = v3 / 6;
            if (v3 == v19 * 6) goto L_C3764;
            v2 = v2 - 40;
            v8 = I32(a4);
            v4 = v4 - 1;
            goto L_C34E0;
        }
        if (a3 <= 1)
        {
            v24 = RotL(v5, 4);
            v5 = RotL(v24, 28);
            if (((v24 >> 0 & 15) & 2) == 0) goto L_C34DC;
            v3 = v3 + 1;
            draw_tile(v8 * 4 + a1 + 132, v9, v1, v2 + 7, 1, 1, 1, v4, 1);
            v25 = v3 / 6;
            if (v3 == v25 * 6) goto L_C3948;
            v1 = v1 + 50;
            v8 = I32(a4);
            goto L_C34E0;
        }
        if (a3 == 2)
        {
            v3 = v3 + 1;
            draw_tile(v8 * 4 + a1 + 132, v9, v1 - 10, v2 + 7, 3, 1, 1, v4, 1);
            v21 = v3 / 6;
            if (v3 == v21 * 6) goto L_C3850;
            v1 = v1 - 50;
            v8 = I32(a4);
            goto L_C34E0;
        }
        if (a3 == 3) goto L_C3604;
        L_C34DC:;
        v3 = v3 + 1;
        L_C34E0:;
        v6 = v6 + 4;
        W32(a4, v8 + 1);
        if (v3 <= 24) goto L_C349C;
        L_C34F4:;
        v10 = I32(a1 + 6456);
        if (v10 != -1)
        {
            if (I32(a2 + 14456) == 0)
            {
                if (v10 != 0)
                {
                    if (v10 != 1) goto L_C35B0;
                    if (I32(a2 + 10852) != a3) goto L_C35B0;
                    goto L_C3520;
                }
                if (I32(a2 + 10848) != a3) goto L_C35B0;
            L_C3520:;
                v11 = I32(a4) - 1;
                W32(a4, v11);
                v12 = I32(a1 + 6460);
                if (v12 <= 59)
                {
                    v13 = (60 - v12) * 55 / 60 + 150;
                    goto L_C3560;
                }
                v13 = (v12 * 55 - 3300) / 60 + 150;
            L_C3560:;
                v14 = v13 & 0xFF;
                spr_set_colour(I32(a1 + v11 * 4 + 132), v14, v14, 255, 255);
                v15 = I32(a1 + 6460);
                if (v15 != 0)
                {
                    W32(a1 + 6460, v15 - 1);
                    goto L_C35A4;
                }
                W32(a1 + 6460, 120);
            L_C35A4:;
                W32(a4, I32(a4) + 1);
            }
        }
        L_C35B0:;
        return;
        L_C3604:;
        v3 = v3 + 1;
        draw_tile(v8 * 4 + a1 + 132, v9, v1 + 5, v2, 5, 1, 1, v4, 1);
        v16 = v3 / 6;
        if (v3 != v16 * 6)
        {
            v2 = v2 + 40;
            v8 = I32(a4);
            goto L_C34E0;
        }
        L_C3668:;
        v1 = v1 - 50;
        v8 = I32(a4);
        v2 = 265;
        goto L_C34E0;
        L_C3678:;
        if (a3 != 1)
        {
            if (a3 <= 1) goto L_C38D8;
            if (a3 == 2) goto L_C37F0;
            if (a3 != 3) goto L_C34DC;
            v3 = v3 + 1;
            draw_tile(v8 * 4 + a1 + 132, v7, v1, v2, 3, 1, 1, v4, 1);
            v17 = v3 / 6;
            if (v3 == v17 * 6) goto L_C3668;
            v2 = v2 + 26;
            v8 = I32(a4);
            goto L_C34E0;
        }
        v3 = v3 + 1;
        draw_tile(v8 * 4 + a1 + 132, v7, v1, v2, 1, 1, 1, v4, 1);
        v18 = v3 / 6;
        if (v3 != v18 * 6)
        {
            v2 = v2 - 26;
            v8 = I32(a4);
            v4 = v4 - 1;
            goto L_C34E0;
        }
        L_C3764:;
        v1 = v1 + 50;
        v8 = I32(a4);
        v2 = 395;
        v4 = 40;
        goto L_C34E0;
        L_C37F0:;
        v3 = v3 + 1;
        draw_tile(v8 * 4 + a1 + 132, v7, v1, v2, 2, 1, 1, v4, 1);
        v20 = v3 / 6;
        if (v3 != v20 * 6)
        {
            v1 = v1 - 40;
            v8 = I32(a4);
            goto L_C34E0;
        }
        L_C3850:;
        v2 = v2 - 40;
        v8 = I32(a4);
        v4 = v4 - 1;
        v1 = 570;
        goto L_C34E0;
        L_C38D8:;
        v22 = RotL(v5, 4);
        v5 = RotL(v22, 28);
        if (((v22 >> 0 & 15) & 2) == 0) goto L_C34DC;
        v3 = v3 + 1;
        draw_tile(v8 * 4 + a1 + 132, v7, v1, v2, 5, 1, 1, v4, 1);
        v23 = v3 / 6;
        if (v3 != v23 * 6)
        {
            v1 = v1 + 40;
            v8 = I32(a4);
            goto L_C34E0;
        }
        L_C3948:;
        v2 = v2 + 40;
        v8 = I32(a4);
        v1 = 360;
        goto L_C34E0;
    }

    public static void draw_discards(int a1, int a2)
    {
        int v1 = 0;
        int sp = Enter(176);
        W32(sp + 112, 72);
        draw_discards_seat(a1, a2, 1, sp + 112);
        draw_discards_seat(a1, a2, 2, sp + 112);
        draw_discards_seat(a1, a2, 3, sp + 112);
        draw_discards_seat(a1, a2, 0, sp + 112);
        v1 = I32(sp + 112);
        if (v1 <= 143)
        {
            do
            {
                sprite_show(v1 * 4 + a1 + 132, 0);
                v1 = I32(sp + 112) + 1;
                W32(sp + 112, v1);
            } while (v1 <= 143);
        }
        Leave(176);
    }

    public static void draw_opponent_hand(int a1, int a2, int a3)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, cr1 = 0;
        int v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0;
        int v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, cr2 = 0, v38 = 0, v39 = 0, v40 = 0;
        int v41 = 0, v42 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0, v51 = 0, cr3 = 0, v52 = 0, v53 = 0;
        int v54 = 0, v55 = 0, v56 = 0, v57 = 0, v58 = 0, v59 = 0, v60 = 0, v61 = 0, v62 = 0, v63 = 0, v64 = 0, v65 = 0, v66 = 0, cr4 = 0;
        int v67 = 0, v68 = 0, v69 = 0, v70 = 0, v71 = 0, v72 = 0, v73 = 0, cr5 = 0, v74 = 0, v75 = 0, v76 = 0, v77 = 0, v78 = 0, v79 = 0;
        int v80 = 0, v81 = 0, v82 = 0, v83 = 0, v84 = 0, v85 = 0, cr6 = 0, v86 = 0, v87 = 0, v88 = 0, v89 = 0, v90 = 0, v91 = 0, v92 = 0;
        int v93 = 0, v94 = 0, v95 = 0, v96 = 0, v97 = 0, v98 = 0, v99 = 0, v100 = 0, v101 = 0, cr7 = 0, v102 = 0, v103 = 0, v104 = 0, v105 = 0;
        int v106 = 0, v107 = 0, v108 = 0, v109 = 0, v110 = 0, v111 = 0, v112 = 0, v113 = 0, v114 = 0, v115 = 0, v116 = 0, cr8 = 0, v117 = 0, v118 = 0;
        int v119 = 0, v120 = 0, v121 = 0, v122 = 0, v123 = 0, v124 = 0, v125 = 0, v126 = 0, v127 = 0, v128 = 0, cr9 = 0, v129 = 0, v130 = 0, v131 = 0;
        int v132 = 0, v133 = 0, v134 = 0, v135 = 0, v136 = 0, cr10 = 0, v137 = 0, v138 = 0, v139 = 0, v140 = 0, v141 = 0, v142 = 0, v143 = 0, v144 = 0;
        int v145 = 0, v146 = 0, v147 = 0, v148 = 0, v149 = 0, v150 = 0, v151 = 0, cr11 = 0, v152 = 0, v153 = 0, v154 = 0, v155 = 0, v156 = 0, cr12 = 0;
        int v157 = 0, v158 = 0, v159 = 0, v160 = 0, v161 = 0, cr13 = 0, v162 = 0, v163 = 0, v164 = 0, v165 = 0, v166 = 0, v167 = 0, v168 = 0, v169 = 0;
        int v170 = 0, v171 = 0, v172 = 0, v173 = 0, v174 = 0, v175 = 0, v176 = 0, v177 = 0, cr14 = 0, v178 = 0, v179 = 0, cr15 = 0, v180 = 0, v181 = 0;
        int v182 = 0, cr16 = 0, v183 = 0;
        int sp = Enter(384);
        W32(sp + 168, a2);
        v1 = I32(a2 + a3 * 48 + 7036) == 2 ? 1 : 0;
        if (a3 == 2)
        {
            v134 = 36;
            v135 = a1 + 276;
            do
            {
                v136 = v135;
                v135 = v135 + 4;
                sprite_show(v136, 0);
                cr10 = Cmp(v134, 53);
                v134 = v134 + 1;
            } while ((cr10 & 2) == 0);
            v137 = I32(a2 + 7132);
            v2 = 0;
            W32(sp + 164, 30);
            v4 = 0;
            v5 = 4;
            v3 = 36;
            W32(sp + 160, 30);
            if (v137 != 3) goto L_C3C1C;
            v5 = 5;
            goto L_C3C1C;
        }
        if (a3 == 3) goto L_C4A78;
        v2 = 0;
        v3 = 0;
        W32(sp + 164, 0);
        v4 = 0;
        v5 = 0;
        W32(sp + 160, 0);
        if (a3 == 1) goto L_C4C58;
        L_C3C1C:;
        v6 = 0;
        v7 = 540;
        v8 = v3 * 4 + a1 + 132;
        v9 = 730;
        v10 = a3 * 400;
        v11 = I32(sp + 168) + v10 + 320;
        goto L_C3CBC;
        L_C3C58:;
        if (a3 == 3)
        {
            W32(sp + 164, 608 - v7);
            goto L_C3C60;
        }
        if (a3 == 1)
        {
            v14 = I32(sp + 160);
            W32(sp + 164, v7);
            W32(sp + 160, v14 - 1);
        }
        L_C3C60:;
        v12 = v8;
        v6 = v6 + 1;
        v3 = v3 + 1;
        v8 = v8 + 4;
        draw_tile(v12, v13, v2, I32(sp + 164) + v4, v5, v1 & 0xFF, 1, I32(sp + 160), 1);
        L_C3CA8:;
        cr1 = Cmp(v7, 228);
        v11 = v11 + 4;
        v9 = v9 - 40;
        v7 = v7 - 26;
        if ((cr1 & 2) != 0) goto L_C3CF8;
        L_C3CBC:;
        v13 = I32(v11);
        if (v13 == 255) goto L_C3CA8;
        if (a3 != 2) goto L_C3C58;
        v2 = v9;
        goto L_C3C60;
        L_C3CF8:;
        v15 = I32(a2 + v10 + 396);
        if (v15 != 255)
        {
            if (a3 == 2)
            {
                v2 = v6 * -40 + 714;
                goto L_C3D20;
            }
            if (a3 == 3)
            {
                W32(sp + 164, v6 * 26 + 84);
                goto L_C3D20;
            }
            if (a3 == 1)
            {
                W32(sp + 160, I32(sp + 160) - 1);
                W32(sp + 164, v6 * -26 + 524);
            }
        L_C3D20:;
            v16 = v3 * 4;
            v3 = v3 + 1;
            draw_tile(v16 + a1 + 132, v15, v2, I32(sp + 164) + v4, v5, v1 & 1, 1, I32(sp + 160), 1);
        }
        if (a3 == 2)
        {
            v2 = 20;
            W32(sp + 144, 1);
            W32(sp + 164, 20);
            W32(sp + 148, 0);
            W32(sp + 152, 3);
            goto L_C3D84;
        }
        if (a3 == 3)
        {
            W32(sp + 144, 2);
            v2 = 20;
            W32(sp + 164, 580);
            W32(sp + 160, 45);
            W32(sp + 148, 1);
            W32(sp + 152, 0);
            goto L_C3D84;
        }
        if (a3 == 1)
        {
            W32(sp + 160, 25);
            W32(sp + 144, 0);
            v2 = 895;
            W32(sp + 164, 83);
            W32(sp + 148, 3);
            W32(sp + 152, 2);
        }
        L_C3D84:;
        v17 = 20;
        W32(sp + 204, a3 * 100);
        L_C3D90:;
        do
        {
            v18 = I32(a2 + (I32(sp + 204) + v17) * 4 + 320);
            if (v18 != 255)
            {
                do
                {
                    if (v17 > 39) goto L_C3EFC;
                    v19 = v18 / 16;
                    v20 = v18 - v19 * 16 & 0xFF;
                    if (v20 == 2) goto L_C3F74;
                    if (v20 > 2)
                    {
                        if (v20 == 3) goto L_C40B0;
                        v17 = v17 + 5;
                        goto L_C3D90;
                    }
                    v17 = v17 + 1;
                    if (a3 == 2)
                    {
                        v86 = I32(sp + 164);
                        v87 = v3 * 4 + a1 + 132;
                        v88 = I32(sp + 160);
                        v89 = v17;
                        v90 = 2;
                        v91 = v87;
                        do
                        {
                            v92 = v89 >> 31;
                            v93 = v2;
                            v94 = v91;
                            v95 = v86;
                            v96 = 2;
                            v97 = 1;
                            v98 = 1;
                            if (I32(sp + v90 * 4 + 144) == v19)
                            {
                                v93 = v2;
                                v94 = v87;
                                v2 = v2 + 50;
                                v95 = v86;
                                v96 = 3;
                                v97 = 1;
                                v98 = 1;
                                v99 = (MulHi(v89, 0x66666667) >> 1) - v92;
                                goto L_C43EC;
                            }
                            v2 = v2 + 40;
                            v99 = (MulHi(v89, 0x66666667) >> 1) - v92;
                        L_C43EC:;
                            v91 = v91 + 4;
                            v100 = v99 * 5;
                            v87 = v87 + 4;
                            v101 = v89 - v100;
                            v89 = v89 + 1;
                            draw_tile(v94, I32(a2 + (v100 - v101) * 4 + 1136), v93, v95, v96, v97, v98, v88, 1);
                            cr7 = Cmp(v90, 0);
                            v90 = v90 - 1;
                        } while ((cr7 & 2) == 0);
                        v3 = v3 + 3;
                        v17 = v17 + 4;
                        v2 = v2 + 40;
                        goto L_C3D90;
                    }
                    if (a3 == 3)
                    {
                        v118 = I32(sp + 164);
                        v119 = v3 * 4 + a1 + 132;
                        v120 = I32(sp + 168) + v17 * 4 + 1520;
                        v121 = I32(sp + 160);
                        W64(sp + 224, (long)(sp + 144));
                        v122 = v118 - 92;
                        v123 = 0;
                        v124 = v2;
                        v125 = v119;
                        do
                        {
                            v126 = v120;
                            v127 = v122;
                            v128 = v125;
                            if (I32(v123 + (int)I64(sp + 224)) == v19)
                            {
                                v129 = v122;
                                v122 = v122 + 40;
                                draw_tile(v119, I32(v126), v124, v129, 5, 1, 1, v121, 1);
                                goto L_C4688;
                            }
                            v122 = v122 + 26;
                            draw_tile(v128, I32(v126), v124, v127, 3, 1, 1, v121, 1);
                        L_C4688:;
                            cr9 = Cmp(v123, 8);
                            v125 = v125 + 4;
                            v119 = v119 + 4;
                            v120 = v120 + 4;
                            v123 = v123 + 4;
                        } while ((cr9 & 2) == 0);
                        v3 = v3 + 3;
                        v17 = v17 + 4;
                        W32(sp + 160, I32(sp + 160) - 1);
                        W32(sp + 164, v122 - 105);
                        goto L_C3D90;
                    }
                    if (a3 != 1) goto L_C3D90;
                    v21 = v3 * 4 + a1 + 132;
                    v22 = I32(sp + 160);
                    v23 = v17;
                    v24 = 2;
                    v25 = v2;
                    v26 = v2 + 4;
                    v27 = v21;
                    do
                    {
                        v28 = v23 >> 31;
                        v29 = I32(sp + 164);
                        v30 = v27;
                        v31 = v25;
                        v32 = 1;
                        v33 = 1;
                        v34 = 1;
                        if (I32(sp + v24 * 4 + 144) == v19)
                        {
                            v133 = I32(sp + 164);
                            v30 = v21;
                            v29 = v133;
                            v31 = v26;
                            v32 = 2;
                            v33 = 1;
                            v34 = 1;
                            W32(sp + 164, v133 + 40);
                            v35 = (MulHi(v23, 0x66666667) >> 1) - v28;
                            goto L_C3E80;
                        }
                        v35 = (MulHi(v23, 0x66666667) >> 1) - v28;
                        W32(sp + 164, I32(sp + 164) + 26);
                    L_C3E80:;
                        v27 = v27 + 4;
                        v36 = v35 * 5;
                        v21 = v21 + 4;
                        v37 = v23 - v36;
                        v23 = v23 + 1;
                        draw_tile(v30, I32(a2 + (v36 - v37) * 4 + 736), v31, v29, v32, v33, v34, v22, 1);
                        cr2 = Cmp(v24, 0);
                        v24 = v24 - 1;
                    } while ((cr2 & 2) == 0);
                    v17 = v17 + 4;
                    v3 = v3 + 3;
                    W32(sp + 164, I32(sp + 164) + 13);
                    v18 = I32(a2 + (I32(sp + 204) + v17) * 4 + 320);
                } while (v18 != 255);
            }
        L_C3EFC:;
            Leave(384);
            return;
        L_C3F74:;
            v17 = v17 + 1;
            if (a3 == 2) goto L_C427C;
            if (a3 == 3) goto L_C4500;
        } while (a3 != 1);
        v38 = v3 * 4 + a1 + 132;
        v39 = I32(sp + 160);
        v40 = v17;
        v41 = 2;
        v42 = v38;
        v43 = v38;
        W64(sp + 216, (long)v2);
        W32(sp + 172, v2 + 4);
        W32(sp + 176, v2 - 12);
        do
        {
            v44 = I32(sp + 164);
            v45 = v40 >> 31;
            v46 = I32(sp + 172);
            v47 = v42;
            if (I32(sp + v41 * 4 + 144) == v19)
            {
                v38 = v38 + 4;
                v3 = v3 + 1;
                v43 = v43 + 4;
                W32(sp + 164, I32(sp + 164) + 40);
                v42 = v42 + 4;
                v130 = (MulHi(v40, 0x66666667) >> 1) - v45;
                v131 = v130 * 5;
                v132 = v40 - v131;
                draw_tile(v47, I32(a2 + (v131 - v132) * 4 + 736), v46, v44, 2, 1, 1, v39, 1);
                draw_tile(v38, I32(a2 + (v131 - v132) * 4 + 736), I32(sp + 176), v44, 2, 1, 1, v39, 1);
                goto L_C407C;
            }
            v48 = I32(sp + 164);
            v49 = (int)I64(sp + 216);
            W32(sp + 164, I32(sp + 164) + 26);
            v50 = (MulHi(v40, 0x66666667) >> 1) - v45;
            v51 = v50 * 5;
            draw_tile(v43, I32(a2 + (v51 - (v40 - v51)) * 4 + 736), v49, v48, 1, 1, 1, v39, 1);
        L_C407C:;
            cr3 = Cmp(v41, 0);
            v3 = v3 + 1;
            v43 = v43 + 4;
            v42 = v42 + 4;
            v38 = v38 + 4;
            v40 = v40 + 1;
            v41 = v41 - 1;
        } while ((cr3 & 2) == 0);
        L_C409C:;
        v17 = v17 + 4;
        W32(sp + 164, I32(sp + 164) + 13);
        goto L_C3D90;
        L_C40B0:;
        v17 = v17 + 1;
        if (a3 == 2) goto L_C4898;
        if (a3 == 3) goto L_C4AF0;
        if (a3 != 1) goto L_C3D90;
        v52 = 2;
        v53 = v3 * 4 + a1 + 132;
        v54 = I32(sp + 160);
        v55 = v2;
        v56 = v53;
        v57 = I32(sp + 164);
        v58 = v17;
        W64(sp + 208, (long)(uint)a1);
        v59 = v53;
        W32(sp + 188, v2 + 4);
        W32(sp + 192, v2 - 12);
        v60 = v53;
        v61 = v2;
        v62 = 20;
        v63 = 18;
        v64 = v54;
        v65 = 364;
        v66 = 122;
        cr4 = Cmp(2, 2);
        if (2 == 0) goto L_C4254;
        L_C4144:;
        v67 = I32(sp + 164);
        v68 = v58 >> 31;
        if ((cr4 & 2) != 0) goto L_C4254;
        v69 = I32(sp + 188);
        v70 = v59;
        W32(sp + 164, I32(sp + 164) + 40);
        v53 = v53 + 4;
        v3 = v3 + 1;
        v56 = v56 + 4;
        v59 = v59 + 4;
        v71 = (MulHi(v58, 0x66666667) >> 1) - v68;
        v72 = v71 * 5;
        v73 = v58 - v72;
        draw_tile(v70, I32(a2 + (v72 - v73) * 4 + 736), v69, v67, 2, 1, 1, v54, 1);
        draw_tile(v53, I32(a2 + (v72 - v73) * 4 + 736), I32(sp + 192), v67, 2, 1, 1, v54, 1);
        L_C4204:;
        cr5 = Cmp(v52, 0);
        v3 = v3 + 1;
        v56 = v56 + 4;
        v59 = v59 + 4;
        v53 = v53 + 4;
        v58 = v58 + 1;
        v52 = v52 - 1;
        if ((cr5 & 2) != 0) goto L_C409C;
        v60 = v56;
        v57 = I32(sp + 164);
        v61 = v55;
        v62 = 20;
        v63 = 18;
        v64 = v54;
        v65 = 364;
        v66 = 122;
        cr4 = Cmp(v52, 2);
        if (v52 != 0) goto L_C4144;
        L_C4254:;
        W32(sp + 164, I32(sp + 164) + 26);
        sprite_put(v60, v61, v57, v62, v63, v64, v65, v66, 20, 18, 1);
        goto L_C4204;
        L_C427C:;
        v74 = I32(sp + 164);
        v75 = v3 * 4 + a1 + 132;
        v76 = I32(sp + 160);
        v77 = v17;
        v78 = 2;
        v79 = v75;
        v80 = v75;
        W32(sp + 180, v74 + 10);
        do
        {
            v81 = v2;
            v82 = v77 >> 31;
            v83 = v79;
            if (I32(sp + v78 * 4 + 144) == v19)
            {
                v75 = v75 + 4;
                v2 = v2 + 50;
                v3 = v3 + 1;
                v80 = v80 + 4;
                v79 = v79 + 4;
                v102 = (MulHi(v77, 0x66666667) >> 1) - v82;
                v103 = v102 * 5;
                v104 = v77 - v103;
                draw_tile(v83, I32(a2 + (v103 - v104) * 4 + 1136), v81, v74, 3, 1, 1, v76, 1);
                draw_tile(v75, I32(a2 + (v103 - v104) * 4 + 1136), v81, I32(sp + 180), 3, 1, 1, v76, 1);
                goto L_C4340;
            }
            v2 = v2 + 40;
            v84 = (MulHi(v77, 0x66666667) >> 1) - v82;
            v85 = v84 * 5;
            draw_tile(v80, I32(a2 + (v85 - (v77 - v85)) * 4 + 1136), v81, v74, 2, 1, 1, v76, 1);
        L_C4340:;
            cr6 = Cmp(v78, 0);
            v3 = v3 + 1;
            v80 = v80 + 4;
            v79 = v79 + 4;
            v75 = v75 + 4;
            v77 = v77 + 1;
            v78 = v78 - 1;
        } while ((cr6 & 2) == 0);
        L_C4360:;
        v17 = v17 + 4;
        v2 = v2 + 40;
        goto L_C3D90;
        L_C4500:;
        v105 = v3 * 4 + a1 + 132;
        v106 = I32(sp + 164) - 92;
        v107 = I32(sp + 168) + v17 * 4 + 1520;
        v108 = I32(sp + 160);
        v109 = 0;
        v110 = v2;
        v111 = v105;
        v112 = v105;
        W64(sp + 224, (long)(sp + 144));
        W32(sp + 184, v2 + 16);
        do
        {
            v113 = v106;
            v114 = I32(sp + 184);
            v115 = v107;
            v116 = v111;
            if (I32(v109 + (int)I64(sp + 224)) == v19)
            {
                v105 = v105 + 4;
                draw_tile(v116, I32(v115), v114, v113, 5, 1, 1, v108, 1);
                v106 = v106 + 40;
                v3 = v3 + 1;
                v112 = v112 + 4;
                v111 = v111 + 4;
                draw_tile(v105, I32(v115), v110, v113, 5, 1, 1, v108, 1);
                goto L_C45B4;
            }
            v106 = v106 + 26;
            draw_tile(v112, I32(v115), v110, v113, 3, 1, 1, v108, 1);
        L_C45B4:;
            cr8 = Cmp(v109, 8);
            v3 = v3 + 1;
            v112 = v112 + 4;
            v111 = v111 + 4;
            v105 = v105 + 4;
            v107 = v107 + 4;
            v109 = v109 + 4;
        } while ((cr8 & 2) == 0);
        L_C45D4:;
        v117 = I32(sp + 160);
        v17 = v17 + 4;
        W32(sp + 164, v106 - 105);
        W32(sp + 160, v117 - 1);
        goto L_C3D90;
        L_C4898:;
        v138 = I32(sp + 164);
        v139 = 2;
        v140 = v3 * 4 + a1 + 132;
        v141 = I32(sp + 160);
        v142 = v17;
        v143 = v140;
        v144 = v140;
        W32(sp + 196, v138 + 10);
        v145 = v17 >> 31;
        v146 = v2;
        v147 = v140;
        v148 = v138;
        v149 = 2;
        v150 = 0;
        v151 = 1;
        cr11 = Cmp(2, 2);
        if (2 == 0) goto L_C49F8;
        L_C4908:;
        v152 = v146;
        if ((cr11 & 2) != 0) goto L_C49F8;
        v153 = v144;
        v140 = v140 + 4;
        v2 = v2 + 50;
        v3 = v3 + 1;
        v143 = v143 + 4;
        v144 = v144 + 4;
        v154 = (MulHi(v142, 0x66666667) >> 1) - v145;
        v155 = v154 * 5;
        v156 = v142 - v155;
        draw_tile(v153, I32(a2 + (v155 - v156) * 4 + 1136), v146, v138, 3, 1, 1, v141, 1);
        draw_tile(v140, I32(a2 + (v155 - v156) * 4 + 1136), v152, I32(sp + 196), 3, 1, 1, v141, 1);
        L_C49AC:;
        cr12 = Cmp(v139, 0);
        v3 = v3 + 1;
        v143 = v143 + 4;
        v144 = v144 + 4;
        v140 = v140 + 4;
        v142 = v142 + 1;
        v139 = v139 - 1;
        if ((cr12 & 2) != 0) goto L_C4360;
        v145 = v142 >> 31;
        v146 = v2;
        v147 = v143;
        v148 = v138;
        v149 = 2;
        v150 = 0;
        v151 = 1;
        cr11 = Cmp(v139, 2);
        if (v139 != 0) goto L_C4908;
        L_C49F8:;
        v2 = v2 + 40;
        v157 = (MulHi(v142, 0x66666667) >> 1) - v145;
        v158 = v157 * 5;
        draw_tile(v147, I32(a2 + (v158 - (v142 - v158)) * 4 + 1136), v146, v148, v149, v150, v151, v141, 1);
        goto L_C49AC;
        L_C4A78:;
        v159 = 54;
        v160 = a1 + 348;
        do
        {
            v161 = v160;
            v160 = v160 + 4;
            sprite_show(v161, 0);
            cr13 = Cmp(v159, 71);
            v159 = v159 + 1;
        } while ((cr13 & 2) == 0);
        v162 = I32(a2 + 7180);
        if (v162 == 3)
        {
            v1 = 0;
            v5 = 7;
            goto L_C4AD0;
        }
        v2 = 30;
        W32(sp + 164, 0);
        v4 = 0;
        v5 = 3;
        v3 = 54;
        W32(sp + 160, 40);
        if (v162 == 1) goto L_C3C1C;
        L_C4AD0:;
        v2 = 30;
        v4 = 8;
        v3 = 54;
        W32(sp + 164, 0);
        W32(sp + 160, 40);
        goto L_C3C1C;
        L_C4AF0:;
        v163 = v3 * 4 + a1 + 132;
        v164 = 0;
        v165 = I32(sp + 168) + v17 * 4 + 1520;
        v166 = I32(sp + 160);
        v106 = I32(sp + 164) - 92;
        v167 = v2;
        W32(sp + 200, v2 + 16);
        v168 = v163;
        v169 = v163;
        v170 = v106;
        v171 = v163;
        v172 = v2;
        v173 = 20;
        v174 = 18;
        v175 = v166;
        v176 = 364;
        v177 = 122;
        cr14 = Cmp(0, 2);
        if (0 == 0) goto L_C4C38;
        L_C4B68:;
        v178 = v165;
        v179 = v170;
        if ((cr14 & 2) != 0) goto L_C4C38;
        v163 = v163 + 4;
        draw_tile(v169, I32(v178), I32(sp + 200), v179, 5, 1, 1, v166, 1);
        v106 = v106 + 40;
        v3 = v3 + 1;
        v168 = v168 + 4;
        v169 = v169 + 4;
        draw_tile(v163, I32(v178), v167, v179, 5, 1, 1, v166, 1);
        L_C4BEC:;
        cr15 = Cmp(v164, 2);
        v3 = v3 + 1;
        v168 = v168 + 4;
        v169 = v169 + 4;
        v163 = v163 + 4;
        v165 = v165 + 4;
        v164 = v164 + 1;
        if ((cr15 & 2) != 0) goto L_C45D4;
        v170 = v106;
        v171 = v168;
        v172 = v167;
        v173 = 20;
        v174 = 18;
        v175 = v166;
        v176 = 364;
        v177 = 122;
        cr14 = Cmp(v164, 2);
        if (v164 != 0) goto L_C4B68;
        L_C4C38:;
        v106 = v106 + 26;
        sprite_put(v171, v172, v170, v173, v174, v175, v176, v177, 20, 18, 1);
        goto L_C4BEC;
        L_C4C58:;
        v180 = 18;
        v181 = a1 + 204;
        do
        {
            v182 = v181;
            v181 = v181 + 4;
            sprite_show(v182, 0);
            cr16 = Cmp(v180, 35);
            v180 = v180 + 1;
        } while ((cr16 & 2) == 0);
        v183 = I32(a2 + 7084);
        if (v183 == 3)
        {
            v1 = 0;
            v5 = 6;
            goto L_C4CB0;
        }
        v2 = 910;
        W32(sp + 164, 0);
        v4 = 0;
        v5 = 1;
        v3 = 18;
        W32(sp + 160, 40);
        if (v183 == 1) goto L_C3C1C;
        L_C4CB0:;
        v2 = 890;
        v4 = 8;
        v3 = 18;
        W32(sp + 164, 0);
        W32(sp + 160, 40);
        goto L_C3C1C;
    }

    public static void draw_opponent_hands(int a1, int a2)
    {
        draw_opponent_hand(a1, a2, 1);
        draw_opponent_hand(a1, a2, 2);
        draw_opponent_hand(a1, a2, 3);
    }

    public static void draw_player_hand(int a1, long a2, int a3, int a4, int a5)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0, n2 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, cr1 = 0, v9 = 0, v10 = 0, n3 = 0;
        int v11 = 0, cr2 = 0, cr3 = 0, v12 = 0, v13 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0;
        int v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0, cr4 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0;
        int v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0;
        int v50 = 0, v51 = 0, v52 = 0, v53 = 0, v54 = 0, v55 = 0, v56 = 0, v57 = 0, v58 = 0, v59 = 0, v60 = 0, v61 = 0, v62 = 0, v63 = 0;
        int cr5 = 0, v64 = 0, v65 = 0, v66 = 0, v67 = 0, v68 = 0, v69 = 0, v70 = 0, v71 = 0, cr6 = 0, v72 = 0, cr7 = 0, v73 = 0, v74 = 0;
        int v75 = 0, v76 = 0, v77 = 0, v78 = 0, v79 = 0, v80 = 0, v81 = 0, v82 = 0, v83 = 0, v84 = 0, cr8 = 0, v85 = 0, v86 = 0, v87 = 0;
        int v88 = 0, n4 = 0, v89 = 0, v90 = 0, v91 = 0, v92 = 0;
        int sp = Enter(416);
        v1 = 0;
        W64(sp + 248, a2);
        W32(sp + 240, (int)a2);
        n1 = 14;
        do
        {
            v2 = v1 + (sp + 164);
            v1 = v1 + 4;
            W32(v2, -1);
            n1 = n1 - 1;
        } while (n1 != 0);
        if ((a4 & 47) != 0)
        {
            v3 = 0;
            n2 = 14;
            do
            {
                v4 = v3 + a5;
                v5 = v3 + (sp + 164);
                v3 = v3 + 4;
                W32(v5, I32(v4));
                n2 = n2 - 1;
            } while (n2 != 0);
        }
        v6 = 0;
        v7 = a1 + 132;
        do
        {
            v8 = v7;
            v7 = v7 + 4;
            sprite_show(v8, 0);
            cr1 = Cmp(v6, 17);
            v6 = v6 + 1;
        } while ((cr1 & 2) == 0);
        v9 = 0;
        v10 = I32(sp + 240) + 320;
        n3 = 14;
        goto L_C4EC8;
        L_C4EC0:;
        v9 = v9 + 1;
        n3 = n3 - 1;
        if (n3 == 0) goto L_C4EE8;
        L_C4EC8:;
        v11 = I32(v10);
        cr2 = Cmp(v9, 13);
        v10 = v10 + 4;
        if (v11 != 255)
        {
            if ((cr2 & 2) == 0) goto L_C4EC0;
        }
        ui_drawn_tile_x(a1, v9);
        L_C4EE8:;
        if (I32((int)I64(sp + 248) + 7040) == 1)
        {
            W32(sp + 224, 0);
            if (a4 != 4) goto L_C4EF8;
            goto L_C4F00;
        }
        L_C4EF8:;
        W32(sp + 224, 12);
        L_C4F00:;
        if (U8(a1 + 7114) != 0)
        {
            if ((a4 & 42) != 0) goto L_C5994;
        }
        W32(sp + 228, 128);
        cr3 = Cmp(a4 & 34, 0);
        W32(sp + 232, 128);
        W32(sp + 236, 128);
        if ((a4 & 34) != 0) goto L_C59BC;
        L_C4F3C:;
        v12 = I32(sp + 240);
        L_C4F40:;
        v13 = a1 + 6504;
        v14 = a1 + 6508;
        v15 = a1 + 6512;
        v16 = a1 + 6516;
        v17 = 0;
        v18 = 0;
        v19 = 0;
        v20 = 0;
        v21 = 128;
        v22 = a1 + 132;
        W64(sp + 256, (long)(uint)(a3 * 4 + (sp + 164)));
        goto L_C504C;
        L_C4F7C:;
        if (a3 == v17)
        {
            if (I32((int)I64(sp + 256)) != 0)
            {
                v42 = a1;
                v86 = I32(a1 + v20 + 6512);
                v87 = I32(a1 + v20 + 6516);
                sprite_put(a1 + v21 + 4, I32(a1 + v20 + 6504), I32(a1 + v20 + 6508) - I32(sp + 224), v86, v87, -1, I32(sp + 144), I32(sp + 148), v86, v87, 1);
                goto L_C52B8;
            }
            v25 = a1;
            v47 = I32(a1 + v20 + 6512);
            v48 = I32(a1 + v20 + 6516);
            sprite_put(a1 + v21 + 4, I32(a1 + v20 + 6504), I32(a1 + v20 + 6508), v47, v48, -1, I32(sp + 144), I32(sp + 148), v47, v48, 1);
            v26 = v21;
            v27 = 0;
            goto L_C5000;
        }
        if (I32(v19 + (sp + 164)) != 0) goto L_C5258;
        v23 = I32(v15);
        v24 = I32(v16);
        sprite_put(a1 + v21 + 4, I32(v13), I32(v14), v23, v24, -1, I32(sp + 144), I32(sp + 148), v23, v24, 1);
        v25 = a1;
        v26 = v21;
        v27 = 128;
        L_C5000:;
        spr_set_colour(I32(v25 + v26 + 4), v27, 128, 128, 255);
        L_C501C:;
        v18 = v18 + 1;
        v22 = v22 + 4;
        v21 = v21 + 4;
        L_C5028:;
        cr4 = Cmp(v17, 13);
        v20 = v20 + 24;
        v19 = v19 + 4;
        v13 = v13 + 24;
        v14 = v14 + 24;
        v15 = v15 + 24;
        v16 = v16 + 24;
        v17 = v17 + 1;
        if ((cr4 & 2) != 0) goto L_C5488;
        L_C504C:;
        if (v17 == 13)
        {
            if (I32((int)I64(sp + 248) + 396) == 255) goto L_C5488;
            v28 = 19;
            goto L_C5070;
        }
        v28 = v17;
        if (I32(I32(sp + 240) + v19 + 320) == 255) goto L_C5028;
        L_C5070:;
        v29 = 0;
        v30 = 1;
        v31 = I32((int)I64(sp + 248) + 7036);
        if (v31 != 1)
        {
            v29 = 5;
            v30 = 0;
            if (v31 != 3)
            {
                v30 = 1;
            }
        }
        v32 = v28 * 4;
        tile_source_rect(I32(v12 + v32 + 320), sp + 144, sp + 148, v29, v30 & 1, 0);
        if (a4 == 16)
        {
            v45 = I32(v15);
            v46 = I32(v16);
            sprite_put(v22, I32(v13), I32(v14), v45, v46, -1, I32(sp + 144), I32(sp + 148), v45, v46, 1);
            spr_set_colour(I32(v19 + a1 + 132), 255, 255, 255, 255);
            goto L_C501C;
        }
        if ((a4 & 5) != 0) goto L_C4F7C;
        if ((cr3 & 2) != 0) goto L_C51F0;
        v33 = 19;
        if (a3 != 13)
        {
            if (a3 < 0) goto L_C5130;
            v33 = a3;
        }
        if ((I32(v12 + v32 + 320) & 0xFF) == (I32(v12 + v33 * 4 + 320) & 0xFF))
        {
            if (I32(v19 + (sp + 164)) != 1) goto L_C5144;
            goto L_C52F4;
        }
        L_C5130:;
        if (I32(v19 + (sp + 164)) == 1) goto L_C5258;
        L_C5144:;
        v34 = I32(v15);
        v35 = I32(v16);
        v36 = a1;
        sprite_put(a1 + v21 + 4, I32(v13), I32(v14), v34, v35, -1, I32(sp + 144), I32(sp + 148), v34, v35, 1);
        L_C51A4:;
        spr_set_colour(I32(v36 + v21 + 4), I32(sp + 228) & 0xFF, I32(sp + 232) & 0xFF, I32(sp + 236) & 0xFF, 255);
        goto L_C501C;
        L_C51F0:;
        if (a4 == 8)
        {
            v37 = 0;
            if (a3 >= 0)
            {
                v38 = I32((int)I64(sp + 256));
                v37 = 2;
                if ((v38 & 2) == 0)
                {
                    v37 = 4;
                    if ((v38 & 4) == 0)
                    {
                        v37 = v38 & 1;
                    }
                }
            }
            if (a3 == v17) goto L_C52E0;
            v39 = I32(v19 + (sp + 164));
            if ((v37 & v39) != 0) goto L_C52F4;
            if (v39 == 0) goto L_C5144;
        }
        L_C5258:;
        v40 = I32(v15);
        v41 = I32(v16);
        v42 = a1;
        sprite_put(a1 + v21 + 4, I32(v13), I32(v14), v40, v41, -1, I32(sp + 144), I32(sp + 148), v40, v41, 1);
        L_C52B8:;
        spr_set_colour(I32(v42 + v21 + 4), 255, 255, 255, 255);
        goto L_C501C;
        L_C52E0:;
        if ((v37 & I32((int)I64(sp + 256))) == 0)
        {
            v36 = a1;
            v91 = I32(a1 + v20 + 6512);
            v92 = I32(a1 + v20 + 6516);
            sprite_put(a1 + v21 + 4, I32(a1 + v20 + 6504), I32(a1 + v20 + 6508), v91, v92, -1, I32(sp + 144), I32(sp + 148), v91, v92, 1);
            goto L_C51A4;
        }
        L_C52F4:;
        v43 = I32(v15);
        v44 = I32(v16);
        v42 = a1;
        sprite_put(a1 + v21 + 4, I32(v13), I32(v14) - I32(sp + 224), v43, v44, -1, I32(sp + 144), I32(sp + 148), v43, v44, 1);
        goto L_C52B8;
        L_C5488:;
        W32(sp + 152, 3);
        v49 = 20;
        v50 = 950;
        v51 = 80;
        W32(sp + 156, 2);
        W32(sp + 160, 1);
        L_C54AC:;
        do
        {
            v52 = I32(v12 + v51 + 320);
            if (v52 != 255)
            {
                do
                {
                    if (v49 > 39) goto L_C55AC;
                    v53 = v52 / 16;
                    v54 = v52 - v53 * 16 & 0xFF;
                    if (v54 == 2) goto L_C573C;
                    if (v54 > 2) goto L_C560C;
                    v55 = v49 + 1;
                    v56 = v18 * 4 + a1 + 132;
                    v57 = v50 - 130;
                    v58 = I32(sp + 240) + v55 * 4 + 320;
                    v59 = 0;
                    v60 = v56;
                    do
                    {
                        v61 = v58;
                        v62 = v57;
                        v63 = v60;
                        if (I32(v59 + (sp + 152)) == v53)
                        {
                            v85 = v57;
                            v57 = v57 + 50;
                            draw_tile(v56, I32(v61), v85, 661, 1, 1, 1, -1, 1);
                            goto L_C5570;
                        }
                        v57 = v57 + 40;
                        draw_tile(v63, I32(v61), v62, 655, 5, 1, 1, -1, 1);
                    L_C5570:;
                        cr5 = Cmp(v59, 8);
                        v60 = v60 + 4;
                        v56 = v56 + 4;
                        v58 = v58 + 4;
                        v59 = v59 + 4;
                    } while ((cr5 & 2) == 0);
                    v49 = v55 + 4;
                    v18 = v18 + 3;
                    v51 = v49 * 4;
                    v50 = v57 - 170;
                    v52 = I32(v12 + v51 + 320);
                } while (v52 != 255);
            }
        L_C55AC:;
            Leave(416);
            return;
        L_C560C:;
        } while (v54 != 3);
        v49 = v49 + 1;
        v64 = v50 - 130;
        v65 = v18 * 4 + a1 + 132;
        v66 = 0;
        v67 = v65;
        v68 = v65;
        L_C5648:;
        v69 = v49 * 4;
        v70 = v64;
        v71 = v68;
        cr6 = Cmp(v66, 2);
        if (v66 == 0) goto L_C58DC;
        v72 = v49 * 4;
        if ((cr6 & 2) != 0) goto L_C58DC;
        v49 = v49 + 1;
        draw_tile(v67, I32(v12 + v72 + 320), v70, 651, 1, 1, 1, 49, 1);
        v65 = v65 + 4;
        v64 = v64 + 50;
        v18 = v18 + 1;
        v68 = v68 + 4;
        v67 = v67 + 4;
        draw_tile(v65, I32(v12 + v49 * 4 + 320), v70, 661, 1, 1, 1, 50, 1);
        L_C5710:;
        cr7 = Cmp(v66, 2);
        v18 = v18 + 1;
        v68 = v68 + 4;
        v67 = v67 + 4;
        v65 = v65 + 4;
        v49 = v49 + 1;
        v66 = v66 + 1;
        if ((cr7 & 2) == 0) goto L_C5648;
        L_C5730:;
        v50 = v64 - 170;
        v51 = v49 * 4;
        goto L_C54AC;
        L_C573C:;
        v73 = 0;
        v49 = v49 + 1;
        v74 = v18 * 4 + a1 + 132;
        v64 = v50 - 130;
        v75 = v74;
        v76 = v64;
        v77 = v49 * 4 + 320;
        v78 = v74;
        v79 = v74;
        v80 = v64;
        v81 = 651;
        v82 = 1;
        v83 = 1;
        v84 = 1;
        if (I32(sp + 152) == v53) goto L_C5838;
        L_C57B4:;
        v64 = v64 + 40;
        draw_tile(v78, I32(v12 + v77), v80, 655, 5, v83, v84, -1, 1);
        L_C57D8:;
        cr8 = Cmp(v73, 8);
        v18 = v18 + 1;
        v78 = v78 + 4;
        v75 = v75 + 4;
        v74 = v74 + 4;
        v49 = v49 + 1;
        v73 = v73 + 4;
        if ((cr8 & 2) != 0) goto L_C5730;
        v76 = v64;
        v77 = v49 * 4 + 320;
        v79 = v75;
        v80 = v64;
        v81 = 651;
        v82 = 1;
        v83 = 1;
        v84 = 1;
        if (I32(v73 + (sp + 152)) != v53) goto L_C57B4;
        L_C5838:;
        v49 = v49 + 1;
        draw_tile(v79, I32(v12 + v77), v80, v81, v82, v83, v84, 49, 1);
        v74 = v74 + 4;
        v64 = v64 + 50;
        v18 = v18 + 1;
        v78 = v78 + 4;
        v75 = v75 + 4;
        draw_tile(v74, I32(v12 + v49 * 4 + 320), v76, 661, 1, 1, 1, 50, 1);
        goto L_C57D8;
        L_C58DC:;
        v64 = v64 + 40;
        draw_tile(v71, I32(v12 + v69 + 320), v70, 655, 5, 0, 1, -1, 1);
        goto L_C5710;
        L_C5994:;
        W32(sp + 224, 0);
        W32(sp + 228, 255);
        W32(sp + 232, 255);
        cr3 = Cmp(a4 & 34, 0);
        W32(sp + 236, 255);
        if ((a4 & 34) == 0) goto L_C4F3C;
        L_C59BC:;
        v12 = I32(sp + 240);
        hand_count_kinds(v12, 0, 1);
        if ((a4 & 32) == 0) goto L_C4F40;
        v88 = 0;
        n4 = 4;
        L_C59F0:;
        do
        {
            v89 = v88 + I32(sp + 240);
            v88 = v88 + 20;
            if ((I32(v89 + 400) & 0xF) == 0)
            {
                v90 = v12 + U8(v89 + 407) * 4 + 6752;
                if (I32(v90 + 8) == 1)
                {
                    W32(v90 + 8, 4);
                    n4 = n4 - 1;
                    if (n4 != 0) goto L_C59F0;
                    goto L_C4F40;
                }
            }
            n4 = n4 - 1;
        } while (n4 != 0);
        goto L_C4F40;
    }

    public static void draw_dora_row(int a1, int a2, int a3, int a4, int a5, int a6, int a7, int a8, int a9, int a10, int a11, int a12)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, cr1 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0;
        int v14 = 0, v15 = 0, v16 = 0, cr2 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, cr3 = 0, v23 = 0, v24 = 0, v25 = 0;
        int v26 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, cr4 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0;
        int v39 = 0, cr5 = 0;
        v1 = a1 + 708;
        if (a3 == 1)
        {
            v8 = a5;
            v9 = a10 & 0xFF;
            v10 = a11 & 0xFF;
            v11 = a12 & 0xFF;
            v12 = a9 & 0xFF;
            v13 = a5;
            v14 = v1;
            v15 = 0;
            do
            {
                draw_tile(v14, I32(v15 + a2 + 11840), v8, a6, 5, 0, 1, a7, a8);
                v16 = I32(v14);
                v14 = v14 + 4;
                spr_set_colour(v16, v9, v10, v11, v12);
                cr2 = Cmp(v15, 32);
                v8 = v8 + 40;
                v15 = v15 + 8;
            } while ((cr2 & 2) == 0);
            v17 = v1 + 20;
            v18 = 0;
            v19 = a2;
            do
            {
                v20 = v13;
                v21 = I32(v19 + 11840);
                v19 = v19 + 8;
                v13 = v13 + 40;
                draw_tile(v17, v21, v20, a6 - 21, 5, I32(a2 + v18 + 6720) != 255 ? 1 : 0, 1, a7, a8);
                v22 = I32(v17);
                v17 = v17 + 4;
                spr_set_colour(v22, v9, v10, v11, v12);
                cr3 = Cmp(v18, 16);
                v18 = v18 + 4;
            } while ((cr3 & 2) == 0);
            goto L_C5C44;
        }
        if (a3 == 2)
        {
            v23 = a5;
            v24 = a10 & 0xFF;
            v25 = a11 & 0xFF;
            v26 = a12 & 0xFF;
            v27 = a9 & 0xFF;
            v28 = a5;
            v29 = v1;
            v30 = 0;
            v31 = a2;
            do
            {
                v32 = v23;
                v33 = I32(v31 + 11840);
                v31 = v31 + 8;
                v23 = v23 + 40;
                draw_tile(v29, v33, v32, a6, 5, I32(a2 + v30 + 6720) != 255 ? 1 : 0, 1, a7, a8);
                v34 = I32(v29);
                v29 = v29 + 4;
                spr_set_colour(v34, v24, v25, v26, v27);
                cr4 = Cmp(v30, 16);
                v30 = v30 + 4;
            } while ((cr4 & 2) == 0);
            v35 = v1 + 20;
            v36 = 0;
            v37 = a2;
            do
            {
                v38 = v36 + a2;
                v39 = 0;
                if (I32(a2 + a4 * 48 + 7040) != 0)
                {
                    if (I32(v38 + 6740) != 255)
                    {
                        v39 = I32(a2 + 11952) == 1 ? 1 : 0;
                    }
                }
                draw_tile(v35, I32(v37 + 11844), v28, a6 + 42, 5, v39 & 1, 1, a7, a8);
                v37 = v37 + 8;
                spr_set_colour(I32(v35), v24, v25, v26, v27);
                cr5 = Cmp(v36, 16);
                v28 = v28 + 40;
                v35 = v35 + 4;
                v36 = v36 + 4;
            } while ((cr5 & 2) == 0);
            goto L_C5C44;
        }
        if (a3 == 0)
        {
            v2 = a5;
            v3 = a2;
            v4 = 0;
            do
            {
                v5 = v2;
                v6 = I32(v3 + 11840);
                v3 = v3 + 8;
                v2 = v2 + 40;
                draw_tile(v1, v6, v5, a6, 5, I32(v4 + a2 + 6720) != 255 ? 1 : 0, 2, a7, a8);
                v7 = I32(v1);
                v1 = v1 + 4;
                spr_set_colour(v7, a10 & 0xFF, a11 & 0xFF, a12 & 0xFF, a9 & 0xFF);
                cr1 = Cmp(v4, 16);
                v4 = v4 + 4;
            } while ((cr1 & 2) == 0);
        }
        L_C5C44:;
    }

    public static void draw_win_panel(long a1, long a2, int a3, int a4, int a5, int a6, int a7, int a8)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0;
        int v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0;
        int v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0, v51 = 0, cr1 = 0, v52 = 0, v53 = 0, v54 = 0, v55 = 0;
        int v56 = 0, v57 = 0, v58 = 0, cr2 = 0, v59 = 0, v60 = 0, v61 = 0, v62 = 0, v63 = 0, v64 = 0, v65 = 0, v66 = 0, v67 = 0, v68 = 0;
        int v69 = 0, v70 = 0, v71 = 0, v72 = 0, v73 = 0, v74 = 0, v75 = 0, v76 = 0, v77 = 0, v78 = 0, v79 = 0, v80 = 0, v81 = 0, v82 = 0;
        int cr3 = 0, cr4 = 0, v83 = 0, v84 = 0, v85 = 0, v86 = 0, v87 = 0, v88 = 0, v89 = 0, v90 = 0, v91 = 0, v92 = 0, v93 = 0, v94 = 0;
        int v95 = 0, v96 = 0, v97 = 0, v98 = 0, v99 = 0, v100 = 0, v101 = 0, v102 = 0, v103 = 0, cr5 = 0, v104 = 0, v105 = 0, v106 = 0, v107 = 0;
        int v108 = 0, v109 = 0, v110 = 0, v111 = 0, v112 = 0, v113 = 0, v114 = 0, v115 = 0, v116 = 0, v117 = 0, v118 = 0, v119 = 0, v120 = 0, v121 = 0;
        int v122 = 0, v123 = 0, v124 = 0, v125 = 0, v126 = 0, v127 = 0, v128 = 0, v129 = 0, v130 = 0, v131 = 0, v132 = 0, v133 = 0, v134 = 0, v135 = 0;
        int v136 = 0, v137 = 0, v138 = 0, v139 = 0, v140 = 0, v141 = 0, v142 = 0, v143 = 0, v144 = 0, v145 = 0, v146 = 0, v147 = 0, v148 = 0, v149 = 0;
        int v150 = 0, v151 = 0, cr6 = 0, v152 = 0, v153 = 0, v154 = 0, v155 = 0, v156 = 0, v157 = 0, v158 = 0, v159 = 0, v160 = 0, v161 = 0, v162 = 0;
        int v163 = 0, v164 = 0, v165 = 0, v166 = 0, v167 = 0, v168 = 0, v169 = 0, v170 = 0, v171 = 0, v172 = 0, v173 = 0, v174 = 0, v175 = 0, v176 = 0;
        int v177 = 0, v178 = 0, v179 = 0, cr7 = 0, v180 = 0, v181 = 0, v182 = 0, v183 = 0, v184 = 0, v185 = 0, v186 = 0, v187 = 0, cr8 = 0, v188 = 0;
        int v189 = 0, v190 = 0, v191 = 0, v192 = 0;
        int sp = Enter(480);
        W64(sp + 248, a1);
        W64(sp + 264, a2);
        W32(sp + 256, (int)a2);
        v1 = I32(0x326638);
        W32(sp + 240, v1);
        W32(sp + 168, 32);
        spritelist_hide_hud_thunk();
        W32(sp + 164, I32(v1));
        sprite_show((int)a1 + 2576, 1);
        v2 = a6 & 0xFF;
        sprite_set_layer((int)a1 + 2576, a4);
        v3 = a4 + 1;
        spr_set_colour(I32((int)I64(sp + 248) + 2576), 255, 255, 255, v2);
        v4 = a3 * 4;
        v5 = a3 * 64;
        v6 = I32((int)a2 + (v5 - v4) + 8);
        if (v6 == 0)
        {
            v7 = 2;
            if (I32((int)I64(sp + 264)) == 3) goto L_C60B0;
        }
        v7 = 1;
        L_C60B0:;
        W64(sp + 304, (long)a3);
        v8 = I32((int)a2 + (v5 - v4) + 28);
        W64(sp + 128, (long)a6);
        W64(sp + 136, 255);
        W64(sp + 144, 255);
        W64(sp + 152, 255);
        draw_face(v8 * 4 + (int)a1 + 132, a7, a3, v6, 1, v7, 21, 21, v3, 1, a6, 255, 255, 255);
        v9 = (int)I64(sp + 248);
        v10 = v3 + 1;
        W32(sp + 224, v10);
        v11 = I32(v9 + 7116);
        if (v11 != 0)
        {
            if (v11 != 1) goto L_C617C;
            if (a8 == 0) goto L_C6140;
            v27 = I32(sp + 224);
            W64(sp + 128, 515);
            W64(sp + 136, 2062);
            draw_button_help((int)a1 + 1984, v27, 1, a6, 255, 255, 255, 2);
            goto L_C617C;
        }
        if (a8 != 0) goto L_C659C;
        L_C6140:;
        v12 = I32(sp + 224);
        W64(sp + 128, 515);
        draw_button_help((int)a1 + 1984, v12, 1, a6, 255, 255, 255, 1);
        L_C617C:;
        if (a5 <= 45) goto L_C65E8;
        L_C6184:;
        if (a5 <= 30)
        {
            v28 = a3 * 752;
            v29 = I32((int)a2 + v28 + 7952);
            if (v29 == 1) goto L_C6988;
            if (v29 == 7) goto L_C6988;
            if (v29 == 8) goto L_C6988;
            if (v29 == 10) goto L_C6988;
            if (v29 == 11) goto L_C6988;
            if (v29 == 12) goto L_C6988;
            if (v29 == 13) goto L_C6988;
            v30 = I32(sp + 224);
            v31 = I32(sp + 244) * 4 + 128;
            W64(sp + 128, 0);
            sprite_put((int)a1 + v31 + 4, 256, 213, 63, 124, v30, 703, 451, 63, 124, 0);
            v32 = I32(v1 + 48);
            W32(sp + 164, v32);
            spr_set_rect(v32, 256, 213, 63, 124);
            spr_set_src(I32(sp + 164), 703, 451, 63, 124);
            v33 = I32(sp + 164);
            W32(sp + 244, I32(sp + 244) + 1);
            spr_set_colour(v33, 255, 255, 255, v2);
            sprite_set_layer(sp + 164, v30);
            spr_show(I32(sp + 164));
            v34 = (int)a2 + v28 + 7936;
            spr_set_colour(I32((int)a1 + v31 + 4), 255, 255, 255, v2);
            v35 = I32(v34 + 12);
            W64(sp + 128, (long)a6);
            W64(sp + 136, 255);
            W64(sp + 144, 255);
            W64(sp + 152, 255);
            v36 = draw_number((int)a1, 189, v35, 219, 213, v30, 1, 3, 3, 0, a6, 255, 255, 255);
            v37 = I32(v34 + 8);
            W64(sp + 152, 255);
            W64(sp + 128, (long)a6);
            W64(sp + 136, 255);
            W64(sp + 144, 255);
            v38 = draw_number((int)a1, v36 + 189, v37, 219, 275, v30, 1, 3, 2, 0, a6, 255, 255, 255);
            v13 = v36 + v38;
            goto L_C698C;
        }
        v13 = 0;
        v14 = I32((int)I64(sp + 248) + 7116);
        L_C6198:;
        if (a5 <= 15)
        {
            if (v14 == 0)
            {
                v15 = I32(sp + 224);
                v16 = v14;
                v17 = 378;
                v18 = 544;
                v19 = 544;
                W32(sp + 176, -1);
                W32(sp + 180, v14);
                W32(sp + 172, v14);
                v20 = a3 * 752;
            L_C61E4:;
                v17 = v17 + 181;
                v21 = v16 / 3;
                v22 = v16 - v21 * 3;
                W32(sp + 180, v22);
                if (v22 != 0) goto L_C6218;
            L_C6214:;
                v17 = 378;
            L_C6218:;
                v23 = draw_yaku_row((int)a2, v20 + I32(sp + 256) + 7972, sp + 168, v17, v19, v15, sp + 180, sp + 176, sp + 172);
                if (v23 != 0)
                {
                    do
                    {
                        v16 = I32(sp + 180);
                        if (v16 <= 2) goto L_C61E4;
                        v18 = v18 + 37;
                        v17 = v17 + 181;
                        v19 = v18;
                        v24 = v16 / 3;
                        v25 = v16 - v24 * 3;
                        W32(sp + 180, v25);
                        if (v25 == 0) goto L_C6214;
                        v26 = draw_yaku_row((int)a2, v20 + I32(sp + 256) + 7972, sp + 168, v17, v19, v15, sp + 180, sp + 176, sp + 172);
                    } while (v26 != 0);
                }
                v14 = I32((int)I64(sp + 248) + 7116);
            }
        }
        if (v14 == 1) goto L_C6E38;
        L_C62EC:;
        Leave(480);
        return;
        L_C659C:;
        W64(sp + 128, 515);
        W64(sp + 136, 2052);
        draw_button_help((int)a1 + 1984, v10, 1, a6, 255, 255, 255, 2);
        if (a5 > 45) goto L_C6184;
        L_C65E8:;
        v39 = I32(sp + 224);
        v40 = I32((int)I64(sp + 264) + 7812);
        W64(sp + 136, 1);
        W64(sp + 128, 255);
        draw_round_name((int)a2, (int)a1 + 1408, v40, 373, 21, v39, 1, a6, 255, 255, 255, 1);
        v41 = (int)I64(sp + 304);
        W64(sp + 128, 255);
        draw_seat_wind((int)a1 + 1432, (int)a2, v41, 576, 21, v39, 1, a6, 255, 255, 255);
        draw_honba((int)a1 + 1420, I32((int)I64(sp + 264) + 7820), 480, 96, v39, 1, a6, 255, 255, 255);
        v42 = (int)I64(sp + 304);
        W64(sp + 136, 255);
        W64(sp + 128, 255);
        draw_dora_row((int)a1, (int)a2, 2, v42, 922, 21, v39, 1, a6, 255, 255, 255);
        W64(sp + 128, 0);
        sprite_put((int)a1 + 1460, 752, 21, 87, 62, v39, 703, 324, 87, 62, 0);
        v43 = I32(v1 + 40);
        W32(sp + 164, v43);
        spr_set_rect(v43, 825, 21, 87, 62);
        v44 = I32(sp + 164);
        W64(sp + 320, (long)(sp + 164));
        spr_set_src(v44, 703, 324, 87, 62);
        v45 = (int)I64(sp + 320);
        v46 = 0;
        spr_set_colour(I32(sp + 164), 255, 255, 255, v2);
        v47 = 341;
        sprite_set_layer(v45, v39);
        spr_show(I32(sp + 164));
        v48 = I32(v1 + 44);
        W32(sp + 164, v48);
        spr_set_rect(v48, 752, 83, 160, 62);
        spr_set_src(I32(sp + 164), 703, 386, 160, 62);
        spr_set_colour(I32(sp + 164), 255, 255, 255, v2);
        sprite_set_layer(v45, v39);
        spr_show(I32(sp + 164));
        spr_set_colour(I32((int)I64(sp + 248) + 1460), 255, 255, 255, v2);
        v49 = I32(sp + 256);
        W32(sp + 160, 0);
        v50 = v49 + a3 * 400 + 320;
        do
        {
            v51 = I32(v50);
            if (v51 != 255)
            {
                draw_tile(I32(sp + 160) * 4 + (int)a1 + 132, v51, v47, 197, 5, 1, 0, v39, 1);
                v47 = v47 + 60;
                W32(sp + 160, I32(sp + 160) + 1);
            }
            cr1 = Cmp(v46, 12);
            v50 = v50 + 4;
            v46 = v46 + 1;
        } while ((cr1 & 2) == 0);
        v52 = (int)I64(sp + 264);
        v53 = v47 + 21;
        if (I32(v52 + 11044) == 0) goto L_C7C1C;
        L_C68D0:;
        W32(sp + 244, 333);
        L_C68D8:;
        v54 = v53 - 42;
        v55 = 35;
        W32(sp + 272, Cmp(a3, 0) << 0 << 28);
        v56 = a3 * 400 + 460;
        do
        {
            if (I32((int)a2 + v56) != 255)
            {
                v57 = v54 + 42;
                if (a3 == 1)
                {
                    W32(sp + 184, 0);
                    W32(sp + 188, 3);
                    W32(sp + 192, 2);
                    goto L_C6948;
                }
                if (a3 <= 1)
                {
                    if (((RotL(I32(sp + 272), 4) >> 0 & 15) & 2) == 0) goto L_C6948;
                    W32(sp + 184, 3);
                    W32(sp + 188, 2);
                    W32(sp + 192, 1);
                    goto L_C6948;
                }
                if (a3 == 2)
                {
                    W32(sp + 184, 1);
                    W32(sp + 188, 0);
                    W32(sp + 192, 3);
                    goto L_C6948;
                }
                if (a3 == 3)
                {
                    W32(sp + 184, 2);
                    W32(sp + 188, 1);
                    W32(sp + 192, 0);
                }
            L_C6948:;
                v58 = draw_meld((int)a1, (int)a2, sp + 160, (int)I64(sp + 304), v57, 229, v55, v39, sp + 184);
                v54 = v57 + v58;
            }
            cr2 = Cmp(v55, 20);
            v56 = v56 - 20;
            v55 = v55 - 5;
        } while ((cr2 & 2) == 0);
        goto L_C6184;
        L_C6988:;
        v13 = 0;
        L_C698C:;
        v14 = I32((int)I64(sp + 248) + 7116);
        if (v14 != 0) goto L_C6198;
        v59 = 841;
        v60 = 0;
        v61 = 183;
        v62 = 841;
        v63 = 0;
        v64 = I32((int)a2 + v28 + 7952);
        v65 = 183;
        if (v64 != 1)
        {
            v59 = 0;
            v60 = 105;
            v61 = 324;
            v62 = 0;
            v63 = 105;
            v65 = 381;
            if (v64 != 7)
            {
                v59 = 381;
                v62 = 381;
                v65 = 401;
                if (v64 != 8)
                {
                    v59 = 0;
                    v60 = 0;
                    v61 = 174;
                    v62 = 0;
                    v63 = 0;
                    v65 = 174;
                    if (v64 != 10)
                    {
                        v59 = 805;
                        v60 = 105;
                        v61 = 324;
                        v62 = 805;
                        v63 = 105;
                        v65 = 325;
                        if (v64 != 11)
                        {
                            v59 = 0;
                            v60 = 210;
                            v62 = 0;
                            v63 = 210;
                            v65 = 324;
                            if (v64 != 12)
                            {
                                if (v64 != 13)
                                {
                                    v66 = I32(sp + 224);
                                    W64(sp + 320, (long)(sp + 164));
                                    if ((uint)(v64 - 2) > 4U) goto L_C6BD8;
                                    if ((uint)v64 > 6U) goto L_C7F14;
                                    switch (v64)
                                    {
                                        case 0: case 1:
                                            goto L_C7F14;
                                        case 2:
                                            v188 = 0;
                                            v189 = 0;
                                            v61 = 174;
                                            v190 = 0;
                                            v191 = 0;
                                            goto L_C7F24;
                                        case 3:
                                            v188 = 174;
                                            v189 = 0;
                                            v61 = 236;
                                            v190 = 174;
                                            v191 = 0;
                                            goto L_C7F24;
                                        case 4:
                                            v188 = 410;
                                            v189 = 0;
                                            v61 = 183;
                                            v190 = 410;
                                            v191 = 0;
                                            goto L_C7F24;
                                        case 5:
                                            v188 = 593;
                                            v189 = 0;
                                            v61 = 248;
                                            v190 = 593;
                                            v191 = 0;
                                            goto L_C7F24;
                                        case 6:
                                            v188 = 661;
                                            v189 = 210;
                                            v61 = 311;
                                            v190 = 661;
                                            v191 = 210;
                                            goto L_C7F24;
                                    }
                                    Leave(480); return;
                                }
                                v59 = 324;
                                v61 = 322;
                                v62 = 324;
                                v65 = 322;
                            }
                        }
                    }
                }
            }
        }
        v66 = I32(sp + 224);
        v67 = I32(sp + 244) * 4 + 128;
        W64(sp + 128, 0);
        sprite_put((int)a1 + v67 + 4, 181, 400, 174, 102, v66, v59, v60, 174, 102, 0);
        v68 = I32(v1);
        W32(sp + 164, v68);
        spr_set_rect(v68, 181, 400, (short)v61, 102);
        v69 = I32(sp + 164);
        v70 = v62 & 893;
        v71 = v63 & 251;
        v72 = v65 & 0x1FF;
        v73 = 102;
        W64(sp + 320, (long)(sp + 164));
        L_C6B6C:;
        spr_set_src(v69, v70, v71, v72, v73);
        v74 = I32(sp + 164);
        W32(sp + 244, I32(sp + 244) + 1);
        spr_set_colour(v74, 255, 255, 255, v2);
        sprite_set_layer(sp + 164, v66);
        spr_show(I32(sp + 164));
        spr_set_colour(I32((int)a1 + v67 + 4), 255, 255, 255, v2);
        L_C6BD8:;
        W32(sp + 196, -1);
        W32(sp + 216, -1);
        W32(sp + 212, -1);
        W32(sp + 208, -1);
        W32(sp + 204, -1);
        W32(sp + 200, -1);
        v75 = I32((int)a2 + v28 + 8588);
        if (v75 > 0x1869F)
        {
            W32(sp + 200, 0);
            W32(sp + 216, 0);
            W32(sp + 212, 0);
            W32(sp + 208, 0);
            W32(sp + 204, 0);
            v186 = v75 / 100000;
            W32(sp + 196, v186);
            v75 = v75 - v186 * 100000;
            if (v75 <= 9999) goto L_C6C1C;
            goto L_C7DCC;
        }
        if (v75 > 9999) goto L_C7DCC;
        L_C6C1C:;
        if (v75 > 999) goto L_C7D54;
        L_C6C24:;
        if (v75 > 99) goto L_C7D18;
        L_C6C2C:;
        if (v75 > 9) goto L_C7D94;
        L_C6C34:;
        v76 = 0;
        v77 = 412;
        W32(sp + 216, v75);
        goto L_C6CF8;
        L_C6C50:;
        v78 = (short)v77;
        v77 = v77 + 93;
        spr_set_rect(v79, v78, 409, 93, 109);
        v80 = v81 + 9;
        v82 = v80 / 10;
        spr_set_src(I32(sp + 164), (v80 - v82 * 10) * 95 & 0xFFFF, 653, 93, 109);
        spr_set_colour(I32(sp + 164), 255, 255, 255, v2);
        sprite_set_layer((int)I64(sp + 320), v66);
        spr_show(I32(sp + 164));
        cr3 = Cmp(v76, 20);
        v76 = v76 + 4;
        if ((cr3 & 2) != 0) goto L_C6D3C;
        L_C6CF8:;
        do
        {
            v81 = I32(v76 + (sp + 196));
            v79 = I32(I32(sp + 240) + v76 + 8);
            W32(sp + 164, v79);
            if (v81 >= 0) goto L_C6C50;
            v77 = v77 + 93;
            spr_hide(v79);
            cr4 = Cmp(v76, 20);
            v76 = v76 + 4;
        } while ((cr4 & 2) == 0);
        L_C6D3C:;
        v83 = I32(sp + 244) * 4 + 128;
        W64(sp + 128, 0);
        sprite_put((int)a1 + v83 + 4, 1077, 416, 40, 40, v66, 280, 382, 40, 40, 0);
        v84 = I32(v1 + 4);
        W32(sp + 164, v84);
        spr_set_rect(v84, 1077, 416, 104, 102);
        v85 = I32(sp + 164);
        W32(sp + 244, I32(sp + 244) + 1);
        spr_set_src(v85, 0, 545, 104, 102);
        spr_set_colour(I32(sp + 164), 255, 255, 255, v2);
        sprite_set_layer(sp + 164, v66);
        spr_show(I32(sp + 164));
        spr_set_colour(I32((int)a1 + v83 + 4), 255, 255, 255, v2);
        v14 = I32((int)I64(sp + 248) + 7116);
        goto L_C6198;
        L_C6E38:;
        v86 = I32(sp + 224);
        v87 = I32(sp + 244) * 4;
        v88 = v87 + 128;
        W32(sp + 296, v87);
        W64(sp + 128, 0);
        sprite_put((int)a1 + v88 + 4, 42, 341, 100, 100, v86, 0, 382, 100, 100, 0);
        v89 = I32(v1 + 72);
        W32(sp + 164, v89);
        spr_set_rect(v89, 42, 341, 115, 62);
        v90 = I32(sp + 164);
        W64(sp + 320, (long)(sp + 164));
        spr_set_src(v90, 703, 11, 115, 62);
        v91 = (int)I64(sp + 320);
        v92 = I32(sp + 164);
        W32(sp + 236, I32(sp + 244) + 1);
        spr_set_colour(v92, 255, 255, 255, v2);
        W64(sp + 280, (long)(uint)v91);
        sprite_set_layer(v91, v86);
        v93 = I32(sp + 240) + 52;
        spr_show(I32(sp + 164));
        v94 = I32(v1 + 76);
        W32(sp + 164, v94);
        spr_set_rect(v94, 42, 394, 246, 62);
        spr_set_src(I32(sp + 164), 703, 73, 246, 62);
        v95 = 333;
        spr_set_colour(I32(sp + 164), 255, 255, 255, v2);
        v96 = 333;
        sprite_set_layer(v91, v86);
        spr_show(I32(sp + 164));
        v97 = I32(v1 + 80);
        W32(sp + 164, v97);
        spr_set_rect(v97, 42, 447, 168, 62);
        spr_set_src(I32(sp + 164), 703, 135, 168, 62);
        spr_set_colour(I32(sp + 164), 255, 255, 255, v2);
        sprite_set_layer(v91, v86);
        spr_show(I32(sp + 164));
        v98 = I32(v1 + 84);
        W32(sp + 164, v98);
        spr_set_rect(v98, 42, 500, 115, 62);
        spr_set_src(I32(sp + 164), 703, 200, 115, 62);
        spr_set_colour(I32(sp + 164), 255, 255, 255, v2);
        sprite_set_layer(v91, v86);
        spr_show(I32(sp + 164));
        v99 = I32(v1 + 88);
        W32(sp + 164, v99);
        spr_set_rect(v99, 42, 553, 115, 62);
        spr_set_src(I32(sp + 164), 703, 262, 115, 62);
        spr_set_colour(I32(sp + 164), 255, 255, 255, v2);
        sprite_set_layer(v91, v86);
        spr_show(I32(sp + 164));
        spr_set_colour(I32((int)a1 + v88 + 4), 255, 255, 255, v2);
        v100 = I32(sp + 236) * 4 + (int)a1 + 132;
        v101 = v100;
        do
        {
            W64(sp + 128, 0);
            sprite_put(v100, 453, v95, 20, 20, v86, 100, 422, 20, 20, 0);
            v102 = I32(v93);
            v100 = v100 + 4;
            v93 = v93 + 4;
            W32(sp + 164, v102);
            spr_set_rect(v102, 453, (short)v96, 63, 62);
            v96 = v96 + 53;
            spr_set_src(I32(sp + 164), 703, 451, 63, 62);
            spr_set_colour(I32(sp + 164), 255, 255, 255, v2);
            sprite_set_layer((int)I64(sp + 280), v86);
            spr_show(I32(sp + 164));
            v103 = I32(v101);
            v101 = v101 + 4;
            spr_set_colour(v103, 255, 255, 255, v2);
            cr5 = Cmp(v95, 413);
            v95 = v95 + 20;
        } while ((cr5 & 2) == 0);
        v104 = I32(sp + 236);
        W32(sp + 232, v104 + 8);
        v105 = v104 * 4 + 148;
        v106 = a3 * 752;
        v107 = (int)a2 + v106 + 8528;
        v108 = (int)a2 + v106 + 8532;
        v109 = I32(v107 + 4);
        W64(sp + 128, (long)a6);
        W64(sp + 136, 255);
        W64(sp + 144, 255);
        W64(sp + 152, 255);
        v110 = draw_number((int)a1, v13 + 189, v109, 416, 341, v86, 1, 3, 2, 0, a6, 255, 255, 255);
        v111 = v13 + v110;
        v112 = I32(v108 + 4);
        v113 = (int)a2 + v106 + 8536;
        W64(sp + 128, (long)a6);
        W64(sp + 136, 255);
        W64(sp + 144, 255);
        W64(sp + 152, 255);
        v114 = draw_number((int)a1, v111 + 189, v112, 416, 394, v86, 1, 3, 2, 0, a6, 255, 255, 255);
        v115 = v111 + v114;
        v116 = I32(v113 + 4);
        v117 = (int)a2 + v106 + 8540;
        W64(sp + 128, (long)a6);
        W64(sp + 136, 255);
        W64(sp + 144, 255);
        W64(sp + 152, 255);
        v118 = draw_number((int)a1, v115 + 189, v116, 416, 447, v86, 1, 3, 1, 0, a6, 255, 255, 255);
        v119 = v115 + v118;
        v120 = I32(v117 + 4);
        v121 = (int)a2 + v106 + 8544;
        v122 = (int)a2 + v106 + 8548;
        W64(sp + 128, (long)a6);
        W64(sp + 136, 255);
        W64(sp + 144, 255);
        W64(sp + 152, 255);
        v123 = draw_number((int)a1, v119 + 189, v120, 416, 500, v86, 1, 3, 1, 0, a6, 255, 255, 255);
        v124 = v119 + v123;
        v125 = I32(v122 + 4);
        v126 = I32(v121 + 4);
        W64(sp + 128, (long)a6);
        W64(sp + 136, 255);
        W64(sp + 144, 255);
        W64(sp + 152, 255);
        v127 = draw_number((int)a1, v124 + 189, v126 + v125, 416, 553, v86, 1, 3, 3, 0, a6, 255, 255, 255);
        v128 = v124 + v127;
        W64(sp + 128, 0);
        sprite_put((int)a1 + v105 + 4, 42, 608, 40, 20, v86, 100, 462, 40, 20, 0);
        v129 = I32(v1 + 92);
        W32(sp + 164, v129);
        spr_set_rect(v129, 42, 608, 110, 62);
        spr_set_src(I32(sp + 164), 703, 578, 110, 62);
        spr_set_colour(I32(sp + 164), 255, 255, 255, v2);
        v130 = v104 * 4 + 156;
        sprite_set_layer((int)I64(sp + 280), v86);
        spr_show(I32(sp + 164));
        spr_set_colour(I32((int)a1 + v105 + 4), 255, 255, 255, v2);
        v131 = I32(sp + 236) * 4 + 152;
        W64(sp + 128, 0);
        sprite_put((int)a1 + v131 + 4, 453, 608, 20, 20, v86, 100, 422, 20, 20, 0);
        v132 = I32(v1 + 96);
        W32(sp + 164, v132);
        spr_set_rect(v132, 453, 608, 63, 62);
        spr_set_src(I32(sp + 164), 703, 451, 63, 62);
        spr_set_colour(I32(sp + 164), 255, 255, 255, v2);
        sprite_set_layer((int)I64(sp + 280), v86);
        spr_show(I32(sp + 164));
        spr_set_colour(I32((int)a1 + v131 + 4), 255, 255, 255, v2);
        v133 = I32(v107 + 4) + I32(v108 + 4) + I32(v121 + 4) + (I32(v113 + 4) + I32(v117 + 4) + I32(v122 + 4));
        v134 = v133;
        W64(sp + 152, 255);
        W64(sp + 128, (long)a6);
        W64(sp + 136, 255);
        W64(sp + 144, 255);
        v135 = draw_number((int)a1, v128 + 189, v133, 416, 616, v86, 1, 3, 3, 0, a6, 255, 255, 255);
        v136 = v128 + v135;
        W64(sp + 128, 1);
        sprite_put((int)a1 + v130 + 4, 533, 608, 110, 20, v86, 140, 462, 110, 20, 1);
        v137 = I32(v1 + 100);
        W32(sp + 164, v137);
        spr_set_rect(v137, 533, 608, 50, 62);
        spr_set_src(I32(sp + 164), 814, 578, 50, 62);
        spr_set_colour(I32(sp + 164), 255, 255, 255, v2);
        sprite_set_layer((int)I64(sp + 280), v86);
        spr_show(I32(sp + 164));
        v138 = I32(v1 + 104);
        W32(sp + 164, v138);
        spr_set_rect(v138, 593, 608, 194, 62);
        spr_set_src(I32(sp + 164), 703, 640, 194, 62);
        spr_set_colour(I32(sp + 164), 255, 255, 255, v2);
        sprite_set_layer((int)I64(sp + 280), v86);
        spr_show(I32(sp + 164));
        spr_set_colour(I32((int)a1 + v130 + 4), 255, 255, 255, v2);
        v139 = I32(sp + 232) * 4 + 128;
        W64(sp + 128, 0);
        sprite_put((int)a1 + v139 + 4, 1002, 608, 20, 20, v86, 100, 422, 20, 20, 0);
        v140 = I32(v1 + 108);
        W32(sp + 164, v140);
        spr_set_rect(v140, 1002, 608, 63, 62);
        spr_set_src(I32(sp + 164), 703, 451, 63, 62);
        spr_set_colour(I32(sp + 164), 255, 255, 255, v2);
        sprite_set_layer((int)I64(sp + 280), v86);
        spr_show(I32(sp + 164));
        spr_set_colour(I32((int)a1 + v139 + 4), 255, 255, 255, v2);
        if (I32((int)I64(sp + 264) + 11020) == 0)
        {
            v141 = v133 >> 31;
            v142 = MulHi(v133, 0x66666667);
            v143 = (v142 >> 2) - v141;
            if (v133 != v143 * 10)
            {
                v144 = v133 + 10;
                v141 = v144 >> 31;
                v142 = MulHi(v144, 0x66666667);
            }
            v145 = (v142 >> 2) - v141;
            v134 = v145 * 10;
        }
        W64(sp + 152, 255);
        W64(sp + 128, (long)a6);
        W64(sp + 136, 255);
        W64(sp + 144, 255);
        v146 = draw_number((int)a1, v136 + 189, v134, 965, 616, v86, 1, 3, 3, 0, a6, 255, 255, 255);
        if (I32((int)I64(sp + 248) + 7116) != 1) goto L_C62EC;
        if (I32((int)a2 + v106 + 8072) != 0) goto L_C62EC;
        if (I32((int)a2 + v106 + 8144) != 0) goto L_C62EC;
        if (I32((int)a2 + v106 + 8216) != 0) goto L_C62EC;
        v147 = I32(sp + 232);
        v148 = 0;
        v149 = I32(sp + 256);
        v150 = v106 + I32(sp + 256);
        v151 = I32(sp + 296);
        cr6 = Cmp(0, 1);
        v152 = I32(sp + 240);
        W32(sp + 228, v136 + v146);
        v153 = v150 + 7848;
        v154 = v150 + 7852;
        v155 = v150 + 7932;
        v156 = v147 * 4 + (int)a1 + 136;
        v157 = v152 + 112;
        v158 = v151 + (int)a1 + 172;
        v159 = v106 + v149 + 8568;
        W64(sp + 288, (long)(sp + 184));
        v160 = v106 + v149 + 7840;
        v161 = 965;
        W64(sp + 328, (long)(sp + 160));
        W32(sp + 312, 20);
        W32(sp + 316, 20);
        if (0 == 1) goto L_C7C04;
        L_C7A08:;
        if ((cr6 & 4) == 0)
        {
            if (v148 != 0) goto L_C7A1C;
            v161 = 528;
            goto L_C7A1C;
        }
        if (v148 == 2)
        {
            v161 = 922;
            goto L_C7A1C;
        }
        if (v148 == 3)
        {
            v161 = 1120;
        }
        L_C7A1C:;
        v162 = v160 + 8;
        v163 = 0;
        if (U8(v155) == 0)
        {
            do
            {
                v187 = I32(v162);
                if (v187 != 255)
                {
                    draw_tile(I32(sp + 160) * 4 + (int)a1 + 132, v187, v161 + v163, 469, 5, 1, 1, v86, 1);
                    W32(sp + 160, I32(sp + 160) + 1);
                }
                cr8 = Cmp(v163, 80);
                v162 = v162 + 4;
                v163 = v163 + 40;
            } while ((cr8 & 2) == 0);
            goto L_C7A94;
        }
        if (I32(v153) == I32(v154))
        {
            v165 = (int)a1;
            v170 = v161;
            v167 = I32(sp + 312);
            v168 = (int)I64(sp + 304);
            v169 = (int)I64(sp + 328);
            v164 = I32(sp + 316);
            v166 = (int)a2;
            v171 = 469;
            v172 = v86;
            goto L_C7A74;
        }
        v164 = I32(sp + 316);
        v165 = (int)a1;
        v166 = (int)a2;
        v167 = v164;
        v168 = (int)I64(sp + 304);
        v169 = (int)I64(sp + 328);
        v170 = v161;
        v171 = 469;
        v172 = v86;
        L_C7A74:;
        v173 = (int)I64(sp + 288);
        W32(sp + 316, v164 + 5);
        W32(sp + 312, I32(sp + 312) + 5);
        draw_meld(v165, v166, v169, v168, v170, v171, v167, v172, v173);
        L_C7A94:;
        v174 = v161 + 80;
        W64(sp + 128, 0);
        sprite_put(v156, v174, 543, 20, 20, v86, 100, 422, 20, 20, 0);
        v175 = I32(v157);
        v161 = v161 + 43;
        v160 = v160 + 12;
        W32(sp + 164, v175);
        spr_set_rect(v175, (short)v174, 543, 63, 62);
        v157 = v157 + 4;
        spr_set_src(I32(sp + 164), 703, 451, 63, 62);
        v153 = v153 + 12;
        spr_set_colour(I32(sp + 164), 255, 255, 255, v2);
        v154 = v154 + 12;
        sprite_set_layer((int)I64(sp + 320), v86);
        v155 = v155 + 1;
        spr_show(I32(sp + 164));
        v176 = I32(v158);
        v158 = v158 + 4;
        spr_set_colour(v176, 255, 255, 255, v2);
        v177 = I32(sp + 228);
        v178 = I32(v159);
        W64(sp + 128, (long)a6);
        W64(sp + 136, 255);
        W64(sp + 144, 255);
        W64(sp + 152, 255);
        v179 = draw_number((int)a1, v177 + 189, v178, v161, 551, v86, 1, 3, 2, 0, a6, 255, 255, 255);
        cr7 = Cmp(v148, 3);
        v159 = v159 + 4;
        v148 = v148 + 1;
        if ((cr7 & 2) != 0) goto L_C62EC;
        cr6 = Cmp(v148, 1);
        v156 = v156 + 4;
        W32(sp + 228, I32(sp + 228) + v179);
        if (v148 != 1) goto L_C7A08;
        L_C7C04:;
        v161 = 725;
        goto L_C7A1C;
        L_C7C1C:;
        if (I32(v52 + 11924) == 1)
        {
            v180 = I32((int)a2 + I32(v52 + 10848) * 400 + 396);
            goto L_C7C40;
        }
        v180 = I32((int)I64(sp + 264) + 11208);
        if ((v180 & 0xFF) > 127)
        {
            v180 = v180 - 128;
        }
        L_C7C40:;
        if (v180 == 255) goto L_C68D0;
        draw_tile(I32(sp + 160) * 4 + (int)a1 + 132, v180, v53, 197, 5, 1, 0, v39, 1);
        if (I32((int)I64(sp + 264) + 11924) == 1)
        {
            W64(sp + 128, 1);
            sprite_put((int)a1 + 1464, v53 - 21, 287, 121, 62, v39, 828, 73, 121, 62, 1);
            goto L_C7CDC;
        }
        W64(sp + 128, 0);
        sprite_put((int)a1 + 1464, v53 - 21, 287, 121, 62, v39, 828, 73, 121, 62, 0);
        L_C7CDC:;
        v53 = v53 + 68;
        spr_set_colour(I32((int)I64(sp + 248) + 1464), 255, 255, 255, v2);
        v181 = I32(sp + 160);
        W32(sp + 244, 334);
        W32(sp + 160, v181 + 1);
        goto L_C68D8;
        L_C7D18:;
        W32(sp + 212, 0);
        v182 = v75 / 100;
        W32(sp + 216, 0);
        W32(sp + 208, v182);
        v75 = v75 - v182 * 100;
        if (v75 <= 9) goto L_C6C34;
        goto L_C7D94;
        L_C7D54:;
        W32(sp + 208, 0);
        v183 = v75 / 1000;
        W32(sp + 216, 0);
        W32(sp + 204, v183);
        W32(sp + 212, 0);
        v75 = v75 - v183 * 1000;
        if (v75 <= 99) goto L_C6C2C;
        goto L_C7D18;
        L_C7D94:;
        W32(sp + 216, 0);
        v184 = v75 / 10;
        W32(sp + 212, v184);
        v75 = v75 - v184 * 10;
        goto L_C6C34;
        L_C7DCC:;
        W32(sp + 204, 0);
        v185 = v75 / 10000;
        W32(sp + 216, 0);
        W32(sp + 200, v185);
        W32(sp + 212, 0);
        W32(sp + 208, 0);
        v75 = v75 - v185 * 10000;
        if (v75 <= 999) goto L_C6C24;
        goto L_C7D54;
        L_C7F14:;
        v188 = 0;
        v189 = 0;
        v190 = 0;
        v191 = 0;
        L_C7F24:;
        v66 = I32(sp + 224);
        v67 = I32(sp + 244) * 4 + 128;
        W64(sp + 128, 0);
        sprite_put((int)a1 + v67 + 4, 181, 400, 174, 102, v66, v188, v189, 174, 102, 0);
        v192 = I32(v1);
        W32(sp + 164, v192);
        spr_set_rect(v192, 181, 400, (short)v61, 102);
        v69 = I32(sp + 164);
        v70 = v190 & 0x3FF;
        v71 = v191 & 210;
        v72 = v61 & 0xFFFF;
        v73 = 102;
        W64(sp + 320, (long)(sp + 164));
        goto L_C6B6C;
    }

    public static void win_panel_step(int a1, int a2)
    {
        int v1 = 0, v3 = 0, v4 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v13 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0;
        int v18 = 0, v19 = 0, v20 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0;
        long v2 = 0, v5 = 0, v12 = 0, v21 = 0, v22 = 0;
        AchPanel(a1, a2);
        v1 = I32(a1 + 7080);
        if ((uint)v1 <= 10U)
        {
            switch (v1)
            {
                case 0: case 8: case 9:
                    goto L_C8170;
                case 1:
                    goto L_C818C;
                case 2:
                    if (I32(a1 + 7084) == 20)
                    {
                        sprites_hide_all(a1);
                        spritelist_hide_all(a1);
                    }
                    v21 = (long)(uint)a1;
                    v22 = (long)(uint)a2;
                    v23 = I32(a1 + 7092);
                    v25 = 0;
                    v24 = 999;
                    goto L_C835C;
                case 3:
                    goto L_C832C;
                case 4:
                    if (I32(a1 + 7088) == 1)
                    {
                        draw_win_panel((long)(uint)a1, (long)(uint)a2, I32(a1 + 7092), 0, I32(a1 + 7084), 255, 0, 1);
                    }
                    v27 = pad_pressed(0);
                    if ((v27 & 4096) != 0)
                    {
                        snd_play_auto(0x255B20, 2, 2, 0, 1);
                        W32(a1 + 7116, I32(a1 + 7116) ^ 1);
                        sprites_hide_all(a1);
                        spritelist_hide_all(a1);
                        v2 = (long)(uint)a1;
                        v5 = (long)(uint)a2;
                        v6 = I32(a1 + 7092);
                        v8 = I32(a1 + 7084);
                        v7 = 0;
                        v11 = 255;
                        v9 = 0;
                        v10 = 1;
                        goto L_C81EC;
                    }
                    if (I32(a1 + 7084) >= 0) goto L_C8170;
                    goto L_C8380;
                case 5:
                    v12 = (long)(uint)a1;
                    v19 = I32(a1 + 7084) - 1;
                    W32(a1 + 7084, v19);
                    if (v19 < 0)
                    {
                        v19 = 0;
                        W32(a1 + 7084, 0);
                    }
                    v20 = 30 - v19;
                    v13 = a2;
                    v14 = 100;
                    v16 = 999;
                    v17 = 0;
                    v18 = 1;
                    v15 = v20 * 255 / 30;
                    goto L_C8238;
                case 6:
                    sprites_hide_all(a1);
                    spritelist_hide_all(a1);
                    draw_points_move((long)(uint)a1, a2, 20, 255, I32(a1 + 7084), 0, 0);
                    if (I32(a1 + 7120) == 1)
                    {
                        W32(a1 + 7084, 0);
                        draw_points_move((long)(uint)a1, a2, 20, 255, 0, 0, 0);
                    }
                    if (I32(a1 + 7084) > 0) goto L_C8170;
                    v12 = (long)(uint)a1;
                    v13 = a2;
                    v14 = 20;
                    v15 = 255;
                    v16 = 0;
                    v17 = 0;
                    v18 = 0;
                    W32(a1 + 7084, 0);
                    goto L_C8238;
                case 7:
                    goto L_C815C;
                case 10:
                    goto L_C8208;
            }
            return;
        L_C815C:;
            if (I32(a1 + 7084) < 0)
            {
                W32(a1 + 7084, 0);
            }
        }
        L_C8170:;
        return;
        L_C818C:;
        v2 = (long)(uint)a1;
        v3 = I32(a1 + 7084) - 1;
        W32(a1 + 7084, v3);
        if (v3 < 0)
        {
            v3 = 0;
            W32(a1 + 7084, 0);
        }
        v4 = 30 - v3;
        v5 = (long)(uint)a2;
        v6 = I32(a1 + 7092);
        v7 = 128;
        v8 = 999;
        v9 = 3;
        v10 = 0;
        v11 = v4 * 255 / 30;
        L_C81EC:;
        draw_win_panel(v2, v5, v6, v7, v8, v11, v9, v10);
        return;
        L_C8208:;
        sprites_hide_all(a1);
        spritelist_hide_all(a1);
        v12 = (long)(uint)a1;
        v13 = a2;
        v14 = 20;
        v15 = 255;
        v16 = 4;
        v17 = 0;
        v18 = 0;
        L_C8238:;
        draw_points_move(v12, v13, v14, v15, v16, v17, v18);
        return;
        L_C832C:;
        sprites_hide_all(a1);
        spritelist_hide_all(a1);
        v21 = (long)(uint)a1;
        v22 = (long)(uint)a2;
        v23 = I32(a1 + 7092);
        v24 = I32(a1 + 7084);
        v25 = 0;
        L_C835C:;
        draw_win_panel(v21, v22, v23, v25, v24, 255, 0, 0);
        v26 = I32(a1 + 7084) - 1;
        W32(a1 + 7084, v26);
        if (v26 >= 0) goto L_C8170;
        L_C8380:;
        W32(a1 + 7084, 0);
        goto L_C8170;
    }

    public static void draw_table_centre(int a1, int a2)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, cr1 = 0;
        sprite_show(a1 + 756, 1);
        v1 = I32(a2 + 7812);
        v2 = I32(a2 + 12260);
        v3 = 800;
        v4 = 84;
        if (v2 != 1)
        {
            if (v2 <= 1)
            {
                v4 = 550;
                if (v2 == 0) goto L_C8580;
                goto L_C8578;
            }
            v3 = 104;
            v4 = 84;
            if (v2 == 2) goto L_C8580;
            v4 = 550;
            if (v2 == 3) goto L_C8580;
        L_C8578:;
            v3 = 0;
            v4 = 0;
        }
        L_C8580:;
        v5 = v2 * 43 + v1 / 4 * 172;
        sprite_put(a1 + 748, v3, v4, 43, 43, -1, v5, 774, 43, 43, 1);
        sprite_show(a1 + 760, 1);
        v6 = 255;
        v7 = a1;
        v8 = 158;
        v9 = 69;
        if (U8(a1 + 7113) != 0)
        {
            v6 = 255;
            v7 = a1;
            v8 = 158;
            v9 = 70 - I32(a2 + 7244);
        }
        draw_number(v7, v8, v9, 577, 374, -1, 1, 2, 2, 1, v6, v6, v6, v6);
        sprite_show(a1 + 772, 1);
        draw_number(a1, 161, I32(a2 + 11212), 525, 357, -1, 1, 1, 2, 1, 255, 255, 255, 255);
        sprite_show(a1 + 784, 1);
        draw_number(a1, 164, I32(a2 + 7820), 525, 387, -1, 1, 1, 2, 1, 255, 255, 255, 255);
        v10 = I32(a2 + 7224);
        if (v10 == 1)
        {
            v11 = 63;
            v5 = 765;
            goto L_C870C;
        }
        if (v10 <= 1)
        {
            if (v10 != 0) goto L_C8708;
            v11 = 52;
            v5 = 828;
            goto L_C870C;
        }
        if (v10 == 2)
        {
            v11 = 52;
            v5 = 708;
            goto L_C870C;
        }
        if (v10 == 3)
        {
            v11 = 63;
            v5 = 880;
            goto L_C870C;
        }
        L_C8708:;
        v11 = 0;
        L_C870C:;
        sprite_put(a1 + 796, 397, 389, v11, 80, 14, v5, 710, v11, 80, 1);
        v12 = a2 + 7040;
        spr_centre_pivot(I32(a1 + 796), 0);
        v13 = 327;
        v14 = a1 + 1440;
        spr_set_scale(I32(a1 + 796), 0.800000011920929, 0.800000011920929);
        do
        {
            v15 = I32(v12);
            v16 = v14;
            v12 = v12 + 48;
            v14 = v14 + 4;
            sprite_show(v16, v15 != 0 ? 1 : 0);
            cr1 = Cmp(v13, 330);
            v13 = v13 + 1;
        } while ((cr1 & 2) == 0);
        draw_round_name(a2, a1 + 1408, I32(a2 + 7812), 400, 268, 14, 1, 255, 255, 255, 255, 0);
        draw_dora_row(a1, a2, 0, 0, 390, 318, 14, 1, 255, 255, 255, 255);
    }

    public static void sprites_load_setup(int s, int a2)
    {
        int v1 = 0, cr1 = 0, v2 = 0, cr2 = 0, v3 = 0, cr3 = 0, v4 = 0, cr4 = 0, v5 = 0, cr5 = 0, v6 = 0, v7 = 0, cr6 = 0, v8 = 0;
        int cr7 = 0, v9 = 0, cr8 = 0, v10 = 0, cr9 = 0, v11 = 0, cr10 = 0, v12 = 0, cr11 = 0, v13 = 0, cr12 = 0, v14 = 0, cr13 = 0, v15 = 0;
        int cr14 = 0, v16 = 0, v17 = 0, cr15 = 0, v18 = 0, v19 = 0, cr16 = 0, v20 = 0, v21 = 0, cr17 = 0, v22 = 0, v23 = 0, cr18 = 0, v24 = 0;
        int cr19 = 0;
        if ((a2 & 1) != 0)
        {
            sprite_put(s + 2536, 0, 0, 1280, 720, -1, 0, 0, 1280, 720, 0);
            sprite_put(s + 2540, 0, 0, 1280, 720, -1, 0, 0, 1280, 720, 0);
            sprite_put(s + 2544, 0, 0, 1280, 720, -1, 0, 0, 128, 128, 0);
            v16 = 0;
            sprite_put(s + 2548, 0, 0, 1280, 720, -1, 0, 0, 128, 128, 0);
            do
            {
                v17 = s + v16;
                spr_hide(I32(v17 + 888));
                spr_hide(I32(v17 + 1144));
                cr15 = Cmp(v16, 252);
                v16 = v16 + 4;
            } while ((cr15 & 2) == 0);
            v18 = 0;
            do
            {
                v19 = v18 + s;
                spr_hide(I32(v19 + 1548));
                spr_hide(I32(v19 + 1744));
                cr16 = Cmp(v18, 192);
                v18 = v18 + 4;
            } while ((cr16 & 2) == 0);
            v20 = 0;
            spr_hide(I32(s + 1940));
            spr_hide(I32(s + 1984));
            do
            {
                v21 = v20 + s;
                spr_hide(I32(v21 + 1944));
                spr_hide(I32(v21 + 1988));
                cr17 = Cmp(v20, 36);
                v20 = v20 + 4;
            } while ((cr17 & 2) == 0);
            v22 = 0;
            do
            {
                v23 = v22 + s;
                spr_hide(I32(v23 + 2028));
                spr_hide(I32(v23 + 2072));
                cr18 = Cmp(v22, 40);
                v22 = v22 + 4;
            } while ((cr18 & 2) == 0);
            v24 = 0;
            spr_hide(I32(s + 2500));
            sprite_put(s + 2504, 0, 0, 120, 40, -1, 304, 432, 120, 40, 0);
            do
            {
                spr_hide(I32(v24 + s + 2508));
                cr19 = Cmp(v24, 4);
                v24 = v24 + 4;
            } while ((cr19 & 2) == 0);
        }
        if ((a2 & 2) != 0)
        {
            sprite_put(s + 2552, 0, 0, 1280, 720, -1, 0, 0, 1280, 720, 0);
            sprite_put(s + 2556, 0, 0, 1280, 720, -1, 0, 0, 1280, 720, 0);
            sprite_put(s + 2580, 0, 0, 1280, 720, -1, 0, 0, 1280, 720, 0);
            sprite_put(s + 2584, 0, 0, 1280, 720, -1, 0, 0, 1280, 720, 0);
            sprite_put(s + 2588, 0, 0, 276, 55, -1, 0, 273, 276, 55, 0);
            sprite_put(s + 2564, 0, 0, 1280, 720, -1, 0, 0, 1280, 720, 0);
            sprite_put(s + 2568, 0, 0, 1280, 720, -1, 0, 0, 1280, 720, 0);
            v10 = 0;
            sprite_put(s + 2572, 0, 0, 1280, 720, -1, 0, 0, 1280, 720, 0);
            do
            {
                spr_hide(I32(s + v10 + 2116));
                cr9 = Cmp(v10, 16);
                v10 = v10 + 4;
            } while ((cr9 & 2) == 0);
            v11 = 0;
            do
            {
                spr_hide(I32(v11 + s + 2364));
                cr10 = Cmp(v11, 52);
                v11 = v11 + 4;
            } while ((cr10 & 2) == 0);
            v12 = 0;
            do
            {
                spr_hide(I32(v12 + s + 2516));
                cr11 = Cmp(v12, 12);
                v12 = v12 + 4;
            } while ((cr11 & 2) == 0);
            v13 = 0;
            do
            {
                spr_hide(I32(v13 + s + 2592));
                cr12 = Cmp(v13, 8);
                v13 = v13 + 4;
            } while ((cr12 & 2) == 0);
            v14 = 0;
            do
            {
                spr_hide(I32(v14 + s + 2604));
                cr13 = Cmp(v14, 44);
                v14 = v14 + 4;
            } while ((cr13 & 2) == 0);
            v15 = 0;
            do
            {
                spr_hide(I32(v15 + s + 2652));
                cr14 = Cmp(v15, 4);
                v15 = v15 + 4;
            } while ((cr14 & 2) == 0);
        }
        if ((a2 & 4) == 0)
        {
            return;
        }
        sprite_put(s + 2532, 0, 0, 980, 720, -1, 0, 0, 640, 360, 0);
        v1 = 0;
        sprite_put(s + 2576, 0, 0, 1280, 720, -1, 0, 0, 1280, 720, 0);
        do
        {
            spr_hide(I32(s + v1 + 132));
            cr1 = Cmp(v1, 68);
            v1 = v1 + 4;
        } while ((cr1 & 2) == 0);
        v2 = 0;
        do
        {
            spr_hide(I32(v2 + s + 204));
            cr2 = Cmp(v2, 500);
            v2 = v2 + 4;
        } while ((cr2 & 2) == 0);
        v3 = 0;
        do
        {
            spr_hide(I32(v3 + s + 708));
            cr3 = Cmp(v3, 36);
            v3 = v3 + 4;
        } while ((cr3 & 2) == 0);
        v4 = 0;
        sprite_put(s + 752, 980, 501, 300, 219, -1, 965, 552, 302, 222, 0);
        do
        {
            spr_hide(I32(v4 + s + 852));
            cr4 = Cmp(v4, 28);
            v4 = v4 + 4;
        } while ((cr4 & 2) == 0);
        sprite_put(s + 756, 365, 267, 250, 162, 12, 0, 817, 251, 162, 0);
        sprite_put(s + 748, 0, 0, 43, 43, -1, 0, 774, 43, 43, 0);
        sprite_put(s + 760, 545, 356, 60, 55, -1, 380, 1022, 60, 55, 0);
        v5 = 0;
        spr_set_scale(I32(s + 760), 1.0, 0.6000000238418579);
        spr_hide(I32(s + 764));
        spr_hide(I32(s + 768));
        sprite_put(s + 772, 435, 369, 73, 30, -1, 807, 976, 73, 30, 0);
        spr_hide(I32(s + 776));
        spr_hide(I32(s + 780));
        sprite_put(s + 784, 435, 394, 73, 30, -1, 807, 1006, 73, 30, 0);
        spr_hide(I32(s + 788));
        spr_hide(I32(s + 792));
        spr_hide(I32(s + 796));
        do
        {
            spr_hide(I32(v5 + s + 800));
            cr5 = Cmp(v5, 48);
            v5 = v5 + 4;
        } while ((cr5 & 2) == 0);
        spr_hide(I32(s + 1456));
        sprite_put(s + 884, 0, 0, 300, 167, -1, 972, 213, 300, 167, 0);
        sprite_put(s + 1440, 660, 468, 65, 70, -1, 672, 992, 65, 70, 0);
        sprite_put(s + 1444, 670, 180, 46, 70, -1, 629, 992, 46, 70, 0);
        sprite_put(s + 1448, 275, 160, 65, 70, -1, 562, 992, 65, 70, 0);
        v6 = 0;
        sprite_put(s + 1452, 260, 462, 46, 70, -1, 516, 992, 46, 70, 0);
        do
        {
            v7 = v6 + s;
            spr_hide(I32(v7 + 1408));
            spr_hide(I32(v7 + 1420));
            cr6 = Cmp(v6, 8);
            v6 = v6 + 4;
        } while ((cr6 & 2) == 0);
        v8 = 0;
        do
        {
            spr_hide(I32(v8 + s + 1432));
            cr7 = Cmp(v8, 4);
            v8 = v8 + 4;
        } while ((cr7 & 2) == 0);
        v9 = 0;
        do
        {
            spr_hide(I32(v9 + s + 1460));
            cr8 = Cmp(v9, 84);
            v9 = v9 + 4;
        } while ((cr8 & 2) == 0);
        spr_hide(I32(s + 2136));
    }

    public static void draw_char_select_pictures(int a4, int a5)
    {
        int v1 = 0;
        v1 = I32(0x326640);
        if (a5 != 0)
        {
            if (I32(0x32665C) == 1)
            {
                spr_set_rect(I32(v1), 472, 0, 460, 200);
                spr_set_src(I32(v1), 0, 720, 460, 200);
                spr_set_colour(I32(v1), 255, 255, 255, a5 & 0xFF);
                sprite_set_layer(v1, a4 + 8);
                spr_show(I32(v1));
                spr_hide(I32(v1 + 4));
                return;
            }
            return;
        }
        spr_hide(I32(v1));
        spr_hide(I32(v1 + 4));
    }

    public static int scene12_char_select(int s, int g, int a3, int a4)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0;
        int v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0;
        int v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0, v51 = 0, v52 = 0, v53 = 0, v54 = 0, v55 = 0, v56 = 0;
        int v57 = 0, v58 = 0;
        int sp = Enter(240);
        v1 = 10;
        if (a4 == 1) goto L_C9454;
        if (a4 <= 1)
        {
            if (a4 != 0) goto L_C9450;
            W32(s + 10400, 9);
            W32(s + 10404, 8);
            W32(s + 10408, 4);
            W32(s + 10412, 3);
            W32(s + 10416, 1);
            W32(s + 10420, 2);
            W32(s + 10424, 5);
            v1 = 10;
            W32(s + 10428, 6);
            W32(s + 10432, 7);
            W32(s + 10448, a4);
            W32(s + 10436, a4);
            W32(s + 10440, a4);
            W32(s + 10444, a4);
            W32(a3 + 28, a4);
            W32(a3 + 20, 4);
            W32(a3 + 56, a4);
            W32(a3 + 52, a4);
            W32(a3 + 48, a4);
            W32(a3 + 44, a4);
            W32(a3 + 40, a4);
            W32(a3 + 36, a4);
            W32(a3 + 32, a4);
            goto L_C9454;
        }
        if (a4 == 2) goto L_C948C;
        if (a4 == 5) goto L_C95EC;
        L_C9450:;
        v1 = 0;
        L_C9454:;
        return Leave(240, v1);
        L_C948C:;
        voice_request_flush(s);
        if (I32(s + 10448) > 2)
        {
            v39 = pad_pressed(0);
            v40 = pad_confirm_mask();
            if ((v39 & v40) == 0) goto L_C9C88;
            voice_request(s, 0, 0);
            snd_play_auto(0x255A80, 2, 2, 0, 1);
            W32(a3, 1);
            spritelist_hide_select();
            seat_set_character(g, 0, 0);
            v1 = 21;
            goto L_C9454;
        }
        v2 = pad_pressed(0);
        if (v2 == 128) goto L_C9BA8;
        if (v2 == 32)
        {
            snd_play_auto(0x255AB0, 2, 2, 0, 1);
            v48 = I32(a3 + 20);
            do
            {
                v49 = v48 + 10;
                v50 = v49 / 9;
                v48 = v49 - v50 * 9;
                W32(a3 + 20, v48);
            } while ((I32(s + v48 * 4 + 10400) & 240) != 0);
            goto L_C9C10;
        }
        L_C94C0:;
        v3 = pad_pressed(0);
        v4 = pad_confirm_mask();
        if ((v3 & v4) == 0)
        {
            v42 = pad_pressed(0);
            v43 = pad_cancel_mask();
            if ((v42 & v43) == 0) goto L_C9450;
            snd_play_auto(0x255AA0, 2, 2, 0, 1);
            W32(a3, 1);
            v44 = I32(s + 10448);
            if (v44 != 0)
            {
                v57 = v44 - 1;
                v1 = 0;
                W32(s + 10448, v57);
                v58 = I32(s + v57 * 4 + 10436);
                v55 = v58 * 4;
                W32(a3 + 20, v58);
                goto L_C9CFC;
            }
            voice_request(s, 0, 0);
            v1 = 12;
            goto L_C9454;
        }
        W32(a3, 1);
        if (I32(s + 10448) == 0)
        {
            v41 = bgm_for_char(I32(s + I32(a3 + 20) * 4 + 10400));
            bgm_request(s, v41, 1, 1);
            W32(s + 9664, I32(s + 9664) | 1);
        }
        v5 = select_voice_for_char(I32(s + I32(a3 + 20) * 4 + 10400));
        voice_request(s, (long)(uint)v5, 0);
        seat_set_character(g, I32(s + I32(a3 + 20) * 4 + 10400), I32(s + 10448) + 1);
        v6 = I32(a3 + 20);
        v7 = I32(s + 10448);
        v8 = v7 + 1;
        W32(s + v6 * 4 + 10400, I32(s + v6 * 4 + 10400) | 240);
        v9 = I32(a3 + 20);
        W32(s + 10448, v8);
        W32(s + v7 * 4 + 10436, v9);
        if (v8 == 3) goto L_C9450;
        v10 = I32(a3 + 20);
        do
        {
            v11 = v10 + 10;
            v12 = v11 / 9;
            v10 = v11 - v12 * 9;
            W32(a3 + 20, v10);
        } while ((I32(s + v10 * 4 + 10400) & 240) != 0);
        v1 = 0;
        goto L_C9454;
        L_C95EC:;
        v13 = I32(a3 + 76);
        v14 = I32(a3 + 88);
        sprite_show(s + 2572, 1);
        sprite_set_layer(s + 2572, I32(a3 + 16));
        spr_set_colour(I32(s + 2572), 255, 255, 255, U8(a3 + 15));
        v15 = draw_icon(s, v14, 0, v13 + 707, 128, I32(a3 + 16), a3);
        v16 = draw_icon(s, v14 + v15, 1, v13 + 700, 256, I32(a3 + 16) + 1, a3);
        v17 = v15 + v16;
        v18 = draw_icon(s, v14 + v17, 2, v13 + 530, 384, I32(a3 + 16) + 2, a3);
        v19 = v17 + v18;
        v20 = draw_icon(s, v14 + v19, 3, v13 + 523, 512, I32(a3 + 16) + 3, a3);
        v21 = v19 + v20;
        v22 = draw_icon(s, v14 + v21, 4, v13 + 509, 640, I32(a3 + 16) + 4, a3);
        v23 = v21 + v22;
        v24 = draw_icon(s, v14 + v23, 5, v13 + 516, 768, I32(a3 + 16) + 3, a3);
        v25 = v23 + v24;
        v26 = draw_icon(s, v14 + v25, 6, v13 + 537, 896, I32(a3 + 16) + 2, a3);
        v27 = v25 + v26;
        v28 = draw_icon(s, v14 + v27, 7, v13 + 544, 1024, I32(a3 + 16) + 1, a3);
        v29 = v14 + (v27 + v28);
        v30 = draw_icon(s, v29, 8, v13 + 551, 1152, I32(a3 + 16), a3);
        if (I32(s + 10448) == 3)
        {
            draw_char_select_pictures(I32(a3 + 16), I32(a3 + 12));
            goto L_C992C;
        }
        v31 = I32(a3 + 16);
        v32 = (v29 + v30) * 4 + 128;
        v33 = I32(s + I32(a3 + 20) * 4 + 10400);
        v34 = v33 / 4;
        v35 = v33 - v34 * 4;
        W64(sp + 128, 0);
        sprite_put(s + v32 + 4, 188, 212, 104, 20, v31 + 5, v34 * 104 + 176, v35 * 20 + 176, 104, 20, 0);
        spr_set_colour(I32(s + v32 + 4), 255, 255, 255, 0);
        draw_char_select_pictures(I32(a3 + 16), 0);
        L_C992C:;
        v36 = I32(a3 + 60);
        v37 = I32(a3 + 16);
        v38 = I32(a3 + 12);
        W64(sp + 128, 1031);
        W64(sp + 144, 257);
        W64(sp + 136, 520);
        draw_button_help(v36 * 4 + s + 132, v37 + 10, 1, v38, 255, 255, 255, 4);
        Leave(240);
        return 0;
        L_C9BA8:;
        snd_play_auto(0x255AB0, 2, 2, 0, 1);
        v45 = I32(a3 + 20);
        do
        {
            v46 = v45 + 8;
            v47 = v46 / 9;
            v45 = v46 - v47 * 9;
            W32(a3 + 20, v45);
        } while ((I32(s + v45 * 4 + 10400) & 240) != 0);
        L_C9C10:;
        W32(a3, 1);
        goto L_C94C0;
        L_C9C88:;
        v51 = pad_pressed(0);
        v52 = pad_cancel_mask();
        if ((v51 & v52) == 0) goto L_C9450;
        snd_play_auto(0x255AA0, 2, 2, 0, 1);
        W32(a3, 1);
        v1 = 0;
        v53 = I32(s + 10448) - 1;
        W32(s + 10448, v53);
        v54 = I32(s + v53 * 4 + 10436);
        v55 = v54 * 4;
        W32(a3 + 20, v54);
        L_C9CFC:;
        v56 = v55 + 10400;
        W32(s + v56, RotL(RotL(I32(s + v56), 24) & 0xFFFFFFF, 8));
        goto L_C9454;
    }

    public static void draw_rule_items(int g, int a3, int a4, int a5)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0;
        v1 = a5 & 0xFF;
        v2 = 0;
        v3 = I32(3302980);
        L_C9DC4:;
        while (true)
        {
            v4 = v3 + v2 * 4;
            v5 = v2 / 5;
            v6 = v5 * 4;
            v7 = v5 * 615 + 40;
            v8 = v2 - (v6 + v5);
            v9 = v8 * 111 + 60;
            spr_set_rect(I32(v4), (short)v7, (short)v9, 585, 111);
            if (a3 >= 0)
            {
                if (a3 == v2)
                {
                    spr_set_src(I32(v4), 2, 766, 585, 111);
                    goto L_C9E48;
                }
            }
            spr_set_src(I32(v4), 585, 766, 585, 111);
        L_C9E48:;
            spr_set_colour(I32(v4), 255, 255, 255, v1);
            sprite_set_layer(v4, a4 + 1);
            spr_show(I32(v4));
            v10 = (short)(v9 + 14);
            spr_set_rect(I32(v4 + 40), (short)(v7 + 60), v10, 260, 83);
            spr_set_src(I32(v4 + 40), v6 + v5 * 256 + 400 & 0xFFFC, v8 * 83 + 960 & 0xFFFF, 260, 83);
            spr_set_colour(I32(v4 + 40), 255, 255, 255, v1);
            sprite_set_layer(v4 + 40, a4 + 2);
            spr_show(I32(v4 + 40));
            v11 = v7 + 340;
            if (v2 != 0)
            {
                if (v2 == 9) goto L_CA06C;
                v12 = 0;
                if (U8(g + v2 + 11941) != 1)
                {
                    v12 = 129;
                }
                v2 = v2 + 1;
                spr_set_rect(I32(v4 + 80), (short)(v7 + 385), v10, 129, 80);
                spr_set_src(I32(v4 + 80), v12 & 129, 950, 129, 80);
                spr_set_colour(I32(v4 + 80), 255, 255, 255, v1);
                sprite_set_layer(v4 + 80, a4 + 2);
                spr_show(I32(v4 + 80));
                if (v2 <= 9) goto L_C9DC4;
                goto L_CA0FC;
            }
            v13 = 180;
            v14 = 220;
            v15 = 220;
            if (U8(g + 11941) == 1)
            {
                v11 = v7 + 360;
                v13 = 0;
                v14 = 180;
                v15 = 180;
            }
            v2 = 1;
            spr_set_rect(I32(v4 + 80), (short)v11, v10, (short)v15, 80);
            spr_set_src(I32(v4 + 80), v13 & 180, 1030, v14 & 252, 80);
            spr_set_colour(I32(v4 + 80), 255, 255, 255, v1);
            sprite_set_layer(v4 + 80, a4 + 2);
            spr_show(I32(v4 + 80));
        }
        L_CA06C:;
        v16 = 180;
        v17 = 220;
        v18 = 220;
        if (U8(g + 11950) == 1)
        {
            v11 = v7 + 360;
            v16 = 0;
            v17 = 180;
            v18 = 180;
        }
        spr_set_rect(I32(v4 + 80), (short)v11, v10, (short)v18, 80);
        spr_set_src(I32(v4 + 80), v16 & 180, 1110, v17 & 252, 80);
        spr_set_colour(I32(v4 + 80), 255, 255, 255, v1);
        sprite_set_layer(v4 + 80, a4 + 2);
        spr_show(I32(v4 + 80));
        L_CA0FC:;
    }

    public static void draw_rule_window(int s, int g, int a4, int a5)
    {
        int sp = Enter(224);
        W64(sp + 128, 1);
        sprite_put(s + 2540, 0, 0, 1280, 720, a4, 0, 0, 1280, 720, 1);
        spr_set_colour(I32(s + 2540), 255, 255, 255, a5 & 0xFF);
        draw_rule_items(g, -1, a4, a5);
        W64(sp + 128, 519);
        draw_button_help(s + 1984, a4 + 2, 1, a5, 255, 255, 255, 1);
        Leave(224);
    }

    public static int rule_window_step(int s, int g, int a3)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0;
        if ((uint)a3 <= 5U)
        {
            switch (a3)
            {
                case 0:
                    v2 = 10;
                    W32(s + 7084, 5);
                    W32(s + 7080, 1);
                    goto L_CA338;
                case 1:
                    goto L_CA320;
                case 2:
                    goto L_CA3D0;
                case 3:
                    v5 = I32(s + 7080);
                    if (v5 == 4)
                    {
                        v13 = I32(s + 7084);
                        if (v13 != 0) goto L_CA498;
                        v2 = 0;
                        W32(s + 7084, v13);
                        W32(s + 7080, 5);
                        goto L_CA338;
                    }
                    v2 = 10;
                    if (v5 != 5) goto L_CA334;
                    goto L_CA338;
                case 4:
                    goto L_CA334;
                case 5:
                    goto L_CA36C;
            }
            return 0;
        L_CA320:;
            v1 = I32(s + 7080);
            if (v1 == 1) goto L_CA474;
            if (v1 == 2)
            {
                v2 = 10;
                W32(s + 7084, 0);
                W32(s + 7080, 3);
                goto L_CA338;
            }
        }
        L_CA334:;
        v2 = 0;
        L_CA338:;
        return v2;
        L_CA36C:;
        v3 = I32(s + 7080);
        if (v3 == 2)
        {
            draw_rule_window(s, g, 100, 255);
            v2 = 0;
            goto L_CA338;
        }
        if (v3 == 4)
        {
            v4 = I32(s + 7084);
            goto L_CA394;
        }
        if (v3 != 1) goto L_CA334;
        v4 = 5 - I32(s + 7084);
        L_CA394:;
        draw_rule_window(s, g, 100, v4 * 51);
        v2 = 0;
        goto L_CA338;
        L_CA3D0:;
        if (I32(s + 7080) != 3) goto L_CA334;
        v6 = pad_pressed(0);
        v7 = pad_confirm_mask();
        if ((v6 & v7) == 0)
        {
            v15 = pad_pressed(0);
            v16 = pad_cancel_mask();
            if ((v15 & v16) == 0) goto L_CA334;
            v8 = 0x255AA0;
            v9 = 2;
            v10 = 2;
            v11 = 0;
            v12 = 1;
            goto L_CA414;
        }
        v8 = 0x255A80;
        v9 = 2;
        v10 = 2;
        v11 = 0;
        v12 = 1;
        L_CA414:;
        snd_play_auto(v8, v9, v10, v11, v12);
        v2 = 12;
        W32(s + 7084, 5);
        W32(s + 7080, 4);
        goto L_CA338;
        L_CA474:;
        v13 = I32(s + 7084);
        if (v13 == 0)
        {
            v2 = 0;
            W32(s + 7084, 30);
            W32(s + 7080, 2);
            goto L_CA338;
        }
        L_CA498:;
        v14 = v13 - 1;
        W32(s + 7084, v14);
        if (v14 >= 0) goto L_CA334;
        v2 = 0;
        W32(s + 7084, 0);
        goto L_CA338;
    }

    public static void draw_config_items(int g, int a3, int a5)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0;
        int v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0;
        v1 = I32(0x32664C);
        spr_set_rect(I32(v1), 0, 0, 1280, 720);
        spr_set_src(I32(v1), 0, 0, 1280, 720);
        if (U8(g + 14832) != 0)
        {
            v2 = v1 + 4;
            v3 = v2;
            spr_set_src(I32(v2), 350, 720, 175, 96);
            v4 = v1 + 8;
            v5 = 175;
            goto L_CA5F0;
        }
        v2 = v1 + 4;
        v3 = v2;
        spr_set_src(I32(v2), 0, 720, 175, 96);
        v4 = v1 + 8;
        v5 = 525;
        L_CA5F0:;
        v6 = v4;
        spr_set_src(I32(v4), v5, 720, 175, 96);
        spr_set_rect(I32(v3), 480, 84, 175, 96);
        spr_set_rect(I32(v4), 930, 84, 175, 96);
        if (U8(g + 14833) != 0)
        {
            v7 = v1 + 12;
            spr_set_src(I32(v7), 350, 816, 175, 96);
            v8 = v1 + 16;
            v9 = 175;
            goto L_CA688;
        }
        v7 = v1 + 12;
        spr_set_src(I32(v7), 0, 816, 175, 96);
        v8 = v1 + 16;
        v9 = 525;
        L_CA688:;
        v10 = v8;
        spr_set_src(I32(v8), v9, 816, 175, 96);
        spr_set_rect(I32(v7), 480, 190, 175, 96);
        spr_set_rect(I32(v8), 930, 190, 175, 96);
        v11 = U8(g + 14834);
        if (v11 == 0)
        {
            v12 = v1 + 20;
            spr_set_src(I32(v12), 0, 912, 175, 96);
            v29 = 175;
            v13 = v1 + 24;
            v30 = 1008;
            goto L_CAAE8;
        }
        if (v11 == 1) goto L_CAAB4;
        v12 = v1 + 20;
        spr_set_src(I32(v12), 0, 1008, 175, 96);
        v13 = v1 + 24;
        spr_set_src(I32(v13), 175, 1008, 102, 96);
        v14 = v1 + 28;
        spr_set_src(I32(v14), 277, 912, 248, 96);
        L_CA75C:;
        spr_set_rect(I32(v12), 480, 296, 175, 96);
        spr_set_rect(I32(v13), 705, 296, 102, 96);
        spr_set_rect(I32(v14), 857, 296, 248, 96);
        v15 = U8(g + 14835);
        if (v15 == 0) goto L_CAC64;
        if (v15 == 1)
        {
            v16 = v1 + 32;
            spr_set_src(I32(v16), 0, 1008, 175, 96);
            v34 = 175;
            v17 = v1 + 36;
            v35 = 912;
            goto L_CAC98;
        }
        v16 = v1 + 32;
        spr_set_src(I32(v16), 0, 1008, 175, 96);
        v17 = v1 + 36;
        spr_set_src(I32(v17), 175, 1008, 102, 96);
        v18 = v1 + 40;
        spr_set_src(I32(v18), 277, 912, 248, 96);
        L_CA830:;
        spr_set_rect(I32(v16), 480, 403, 175, 96);
        spr_set_rect(I32(v17), 705, 403, 102, 96);
        spr_set_rect(I32(v18), 857, 403, 248, 96);
        v19 = U8(g + 14836);
        if (v19 == 0) goto L_CABF4;
        if (v19 == 1)
        {
            v20 = v1 + 44;
            spr_set_src(I32(v20), 0, 1008, 175, 96);
            v32 = 175;
            v21 = v1 + 48;
            v33 = 912;
            goto L_CAC28;
        }
        v20 = v1 + 44;
        spr_set_src(I32(v20), 0, 1008, 175, 96);
        v21 = v1 + 48;
        spr_set_src(I32(v21), 175, 1008, 102, 96);
        v22 = v1 + 52;
        spr_set_src(I32(v22), 277, 912, 248, 96);
        L_CA904:;
        spr_set_rect(I32(v20), 480, 509, 175, 96);
        spr_set_rect(I32(v21), 705, 509, 102, 96);
        spr_set_rect(I32(v22), 857, 509, 248, 96);
        sprite_set_layer(v1, 101);
        if (I32(0x326650) > 1)
        {
            v23 = v2;
            v24 = 1;
            do
            {
                v24 = v24 + 1;
                sprite_set_layer(v23, 102);
                v23 = v23 + 4;
            } while (I32(0x326650) > v24);
        }
        v25 = a5 & 0xFF;
        if (I32(0x326650) > 0)
        {
            v26 = 0;
            v27 = 0;
            do
            {
                v28 = v27 + v1;
                v26 = v26 + 1;
                v27 = v27 + 4;
                spr_set_colour(I32(v28), 176, 176, 176, v25);
                spr_show(I32(v28));
            } while (I32(0x326650) > v26);
        }
        spr_set_colour(I32(v1), 255, 255, 255, v25);
        if ((uint)a3 > 4U) goto L_CAB64;
        switch (a3)
        {
            case 0:
                goto L_CAB24;
            case 1:
                spr_set_colour(I32(v7), 255, 255, 255, v25);
                v31 = I32(v10);
                goto L_CAB4C;
            case 2:
                spr_set_colour(I32(v12), 255, 255, 255, v25);
                spr_set_colour(I32(v13), 255, 255, 255, v25);
                v31 = I32(v14);
                goto L_CAB4C;
            case 3:
                spr_set_colour(I32(v16), 255, 255, 255, v25);
                spr_set_colour(I32(v17), 255, 255, 255, v25);
                v31 = I32(v18);
                goto L_CAB4C;
            case 4:
                spr_set_colour(I32(v20), 255, 255, 255, v25);
                spr_set_colour(I32(v21), 255, 255, 255, v25);
                v31 = I32(v22);
                goto L_CAB4C;
        }
        return;
        L_CAAB4:;
        v12 = v1 + 20;
        spr_set_src(I32(v12), 0, 1008, 175, 96);
        v29 = 175;
        v13 = v1 + 24;
        v30 = 912;
        L_CAAE8:;
        spr_set_src(I32(v13), v29, v30, 102, 96);
        v14 = v1 + 28;
        spr_set_src(I32(v14), 277, 1008, 248, 96);
        goto L_CA75C;
        L_CAB24:;
        spr_set_colour(I32(v3), 255, 255, 255, v25);
        v31 = I32(v6);
        L_CAB4C:;
        spr_set_colour(v31, 255, 255, 255, v25);
        L_CAB64:;
        return;
        L_CABF4:;
        v20 = v1 + 44;
        spr_set_src(I32(v20), 0, 912, 175, 96);
        v32 = 175;
        v21 = v1 + 48;
        v33 = 1008;
        L_CAC28:;
        spr_set_src(I32(v21), v32, v33, 102, 96);
        v22 = v1 + 52;
        spr_set_src(I32(v22), 277, 1008, 248, 96);
        goto L_CA904;
        L_CAC64:;
        v16 = v1 + 32;
        spr_set_src(I32(v16), 0, 912, 175, 96);
        v34 = 175;
        v17 = v1 + 36;
        v35 = 1008;
        L_CAC98:;
        spr_set_src(I32(v17), v34, v35, 102, 96);
        v18 = v1 + 40;
        spr_set_src(I32(v18), 277, 1008, 248, 96);
        goto L_CA830;
    }

    public static void draw_config_window(int s, int g, int a4, int a5)
    {
        int sp = Enter(208);
        draw_config_items(g, I32(s + 10448), a5);
        W64(sp + 128, 4098);
        W64(sp + 136, 2067);
        W64(sp + 144, 520);
        W64(sp + 152, 257);
        draw_button_help(s + 1984, a4 + 2, 1, a5, 255, 255, 255, 4);
        Leave(208);
    }

    public static void sprites_set_layers(int s, int a2)
    {
        int v1 = 0, v2 = 0, v3 = 0, cr1 = 0, v4 = 0, v5 = 0, cr2 = 0, v6 = 0, v7 = 0, v8 = 0, cr3 = 0, v9 = 0, v10 = 0, v11 = 0;
        int v12 = 0, v13 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0;
        int v26 = 0, v27 = 0, v28 = 0, v29 = 0, cr4 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, cr5 = 0, v35 = 0, v36 = 0, v37 = 0;
        int cr6 = 0, v38 = 0, v39 = 0, v40 = 0, cr7 = 0, v41 = 0, v42 = 0, v43 = 0, v44 = 0, v45 = 0, cr8 = 0, v46 = 0, v47 = 0, v48 = 0;
        int v49 = 0, v50 = 0, cr9 = 0, v51 = 0, v52 = 0, v53 = 0, v54 = 0, v55 = 0, cr10 = 0, v56 = 0, v57 = 0, v58 = 0, v59 = 0, v60 = 0;
        int cr11 = 0, v61 = 0, v62 = 0, v63 = 0, cr12 = 0, v64 = 0, v65 = 0, v66 = 0, cr13 = 0;
        if ((a2 & 4) != 0)
        {
            v1 = 0;
            sprite_set_layer(s + 2532, 10);
            v2 = s + 132;
            sprite_set_layer(s + 2544, 10);
            do
            {
                v3 = v2;
                v2 = v2 + 4;
                sprite_set_layer(v3, 50);
                cr1 = Cmp(v1, 17);
                v1 = v1 + 1;
            } while ((cr1 & 2) == 0);
            v4 = s + 204;
            do
            {
                v5 = v4;
                v4 = v4 + 4;
                sprite_set_layer(v5, 40);
                cr2 = Cmp(v1, 143);
                v1 = v1 + 1;
            } while ((cr2 & 2) == 0);
            v6 = 144;
            v7 = s + 708;
            do
            {
                v8 = v7;
                v7 = v7 + 4;
                sprite_set_layer(v8, 40);
                cr3 = Cmp(v6, 153);
                v6 = v6 + 1;
            } while ((cr3 & 2) == 0);
            v9 = 502;
            v10 = s + 2960;
            v11 = s + 2932;
            v12 = s + 2336;
            v13 = s + 2308;
            v14 = s + 2280;
            v15 = s + 2252;
            v16 = s + 2224;
            v17 = s + 2196;
            v18 = s + 2168;
            v19 = s + 2140;
            do
            {
                v20 = v19;
                v19 = v19 + 4;
                sprite_set_layer(v20, 30);
                v21 = v18;
                v18 = v18 + 4;
                sprite_set_layer(v21, 30);
                v22 = v17;
                v17 = v17 + 4;
                sprite_set_layer(v22, 30);
                v23 = v16;
                v16 = v16 + 4;
                sprite_set_layer(v23, 30);
                v24 = v15;
                v15 = v15 + 4;
                sprite_set_layer(v24, 30);
                v25 = v14;
                v14 = v14 + 4;
                sprite_set_layer(v25, 30);
                v26 = v13;
                v13 = v13 + 4;
                sprite_set_layer(v26, 30);
                v27 = v12;
                v12 = v12 + 4;
                sprite_set_layer(v27, 30);
                v28 = v11;
                v11 = v11 + 4;
                sprite_set_layer(v28, 30);
                v29 = v10;
                v10 = v10 + 4;
                sprite_set_layer(v29, 30);
                cr4 = Cmp(v9, 508);
                v9 = v9 + 1;
            } while ((cr4 & 2) == 0);
            v30 = 157;
            sprite_set_layer(s + 752, 30);
            v31 = s + 772;
            sprite_set_layer(s + 756, 12);
            v32 = s + 760;
            sprite_set_layer(s + 748, 14);
            do
            {
                v33 = v32;
                v32 = v32 + 4;
                sprite_set_layer(v33, 14);
                v34 = v31;
                v31 = v31 + 4;
                sprite_set_layer(v34, 14);
                cr5 = Cmp(v30, 159);
                v30 = v30 + 1;
            } while ((cr5 & 2) == 0);
            v35 = 167;
            v36 = s + 800;
            do
            {
                v37 = v36;
                v36 = v36 + 4;
                sprite_set_layer(v37, 50);
                cr6 = Cmp(v35, 179);
                v35 = v35 + 1;
            } while ((cr6 & 2) == 0);
            v38 = 180;
            v39 = s + 852;
            do
            {
                v40 = v39;
                v39 = v39 + 4;
                sprite_set_layer(v40, 40);
                cr7 = Cmp(v38, 187);
                v38 = v38 + 1;
            } while ((cr7 & 2) == 0);
            v41 = 189;
            sprite_set_layer(s + 1456, 60);
            v42 = s + 1144;
            v43 = s + 888;
            sprite_set_layer(s + 884, 31);
            do
            {
                v44 = v43;
                v43 = v43 + 4;
                sprite_set_layer(v44, 20);
                v45 = v42;
                v42 = v42 + 4;
                sprite_set_layer(v45, 20);
                cr8 = Cmp(v41, 252);
                v41 = v41 + 1;
            } while ((cr8 & 2) == 0);
            v46 = 354;
            v47 = s + 1744;
            v48 = s + 1548;
            do
            {
                v49 = v48;
                v48 = v48 + 4;
                sprite_set_layer(v49, 20);
                v50 = v47;
                v47 = v47 + 4;
                sprite_set_layer(v50, 20);
                cr9 = Cmp(v46, 402);
                v46 = v46 + 1;
            } while ((cr9 & 2) == 0);
            v51 = 453;
            sprite_set_layer(s + 1940, 100);
            v52 = s + 1988;
            v53 = s + 1944;
            sprite_set_layer(s + 1984, 100);
            do
            {
                v54 = v53;
                v53 = v53 + 4;
                sprite_set_layer(v54, 101);
                v55 = v52;
                v52 = v52 + 4;
                sprite_set_layer(v55, 101);
                cr10 = Cmp(v51, 462);
                v51 = v51 + 1;
            } while ((cr10 & 2) == 0);
            v56 = 319;
            v57 = s + 1420;
            v58 = s + 1408;
            do
            {
                v59 = v58;
                v58 = v58 + 4;
                sprite_set_layer(v59, 14);
                v60 = v57;
                v57 = v57 + 4;
                sprite_set_layer(v60, 14);
                cr11 = Cmp(v56, 321);
                v56 = v56 + 1;
            } while ((cr11 & 2) == 0);
            v61 = 325;
            v62 = s + 1432;
            do
            {
                v63 = v62;
                v62 = v62 + 4;
                sprite_set_layer(v63, 14);
                cr12 = Cmp(v61, 326);
                v61 = v61 + 1;
            } while ((cr12 & 2) == 0);
            v64 = s + 1460;
            v65 = 332;
            do
            {
                v66 = v64;
                v64 = v64 + 4;
                sprite_set_layer(v66, 14);
                cr13 = Cmp(v65, 353);
                v65 = v65 + 1;
            } while ((cr13 & 2) == 0);
        }
    }

    public static void ui_deal_positions(int s, int g)
    {
        bgm_for_situation(s, g, 0, 0);
        W32(s + 6504, 34);
        W32(s + 6528, 94);
        W32(s + 6552, 154);
        W32(s + 6576, 214);
        W32(s + 6600, 274);
        W32(s + 6624, 334);
        W32(s + 6508, 600);
        W32(s + 6512, 60);
        W32(s + 6516, 90);
        W32(s + 6532, 600);
        W32(s + 6536, 60);
        W32(s + 6540, 90);
        W32(s + 6556, 600);
        W32(s + 6560, 60);
        W32(s + 6564, 90);
        W32(s + 6580, 600);
        W32(s + 6584, 60);
        W32(s + 6588, 90);
        W32(s + 6604, 600);
        W32(s + 6608, 60);
        W32(s + 6612, 90);
        W32(s + 6628, 600);
        W32(s + 6632, 60);
        W32(s + 6520, 0);
        W32(s + 6524, 0);
        W32(s + 6544, 0);
        W32(s + 6548, 0);
        W32(s + 6568, 0);
        W32(s + 6572, 0);
        W32(s + 6592, 0);
        W32(s + 6596, 0);
        W32(s + 6616, 0);
        W32(s + 6620, 0);
        W32(s + 6636, 90);
        W32(s + 6648, 394);
        W32(s + 6672, 454);
        W32(s + 6696, 514);
        W32(s + 6720, 574);
        W32(s + 6744, 634);
        W32(s + 6768, 694);
        W32(s + 6652, 600);
        W32(s + 6656, 60);
        W32(s + 6660, 90);
        W32(s + 6676, 600);
        W32(s + 6680, 60);
        W32(s + 6684, 90);
        W32(s + 6700, 600);
        W32(s + 6704, 60);
        W32(s + 6708, 90);
        W32(s + 6724, 600);
        W32(s + 6728, 60);
        W32(s + 6732, 90);
        W32(s + 6748, 600);
        W32(s + 6752, 60);
        W32(s + 6756, 90);
        W32(s + 6640, 0);
        W32(s + 6644, 0);
        W32(s + 6664, 0);
        W32(s + 6668, 0);
        W32(s + 6688, 0);
        W32(s + 6692, 0);
        W32(s + 6712, 0);
        W32(s + 6716, 0);
        W32(s + 6736, 0);
        W32(s + 6740, 0);
        W32(s + 6760, 0);
        W32(s + 6764, 0);
        W32(s + 6772, 600);
        W32(s + 6792, 754);
        W32(s + 6816, 830);
        W32(s + 6820, 600);
        W32(s + 6824, 60);
        W32(s + 6828, 90);
        W32(s + 6776, 60);
        W32(s + 6780, 90);
        W32(s + 6784, 0);
        W32(s + 6788, 0);
        W32(s + 6796, 600);
        W32(s + 6800, 60);
        W32(s + 6804, 90);
        W32(s + 6808, 0);
        W32(s + 6812, 0);
        W32(s + 6832, 0);
        W32(s + 6836, 0);
        ui_drawn_tile_x(s, 13);
        W32(s + 6844, 124);
        W32(s + 6868, 148);
        W32(s + 6892, 172);
        W32(s + 6916, 196);
        W32(s + 6940, 220);
        W32(s + 6964, 244);
        W32(s + 6856, 0);
        W32(s + 6860, 0);
        W32(s + 6880, 0);
        W32(s + 6884, 0);
        W32(s + 6904, 0);
        W32(s + 6908, 0);
        W32(s + 6928, 0);
        W32(s + 6932, 0);
        W32(s + 6952, 0);
        W32(s + 6956, 0);
        W32(s + 6840, 228);
        W32(s + 6848, 144);
        W32(s + 6852, 24);
        W32(s + 6864, 228);
        W32(s + 6872, 144);
        W32(s + 6876, 24);
        W32(s + 6888, 228);
        W32(s + 6896, 144);
        W32(s + 6900, 24);
        W32(s + 6912, 228);
        W32(s + 6920, 144);
        W32(s + 6924, 24);
        W32(s + 6936, 228);
        W32(s + 6944, 144);
        W32(s + 6948, 24);
        W32(s + 6960, 228);
        W32(s + 6968, 144);
        W32(s + 6972, 24);
        W32(s + 6988, 268);
        W32(s + 7036, 316);
        W32(s + 10332, 0);
        W32(s + 7060, 340);
        W32(s + 6976, 0);
        W32(s + 6980, 0);
        W32(s + 7000, 0);
        W32(s + 7004, 0);
        W32(s + 7024, 0);
        W32(s + 7028, 0);
        W32(s + 7048, 0);
        W32(s + 7052, 0);
        W32(s + 7072, 0);
        W32(s + 7076, 0);
        W8(s + 7113, 0);
        W32(s + 7012, 292);
        W32(s + 7056, 228);
        W32(s + 7064, 144);
        W32(s + 7068, 24);
        W32(s + 6984, 228);
        W32(s + 6992, 144);
        W32(s + 6996, 24);
        W32(s + 7008, 228);
        W32(s + 7016, 144);
        W32(s + 7020, 24);
        W32(s + 7032, 228);
        W32(s + 7040, 144);
        W32(s + 7044, 24);
        sprites_set_layers(s, 4);
    }

    public static void sprite_move_show(int a1, int a2, int a3, int a4, int a5)
    {
        spr_set_pos(I32(a1), (short)a2, (short)a3);
        sprite_set_layer(a1, a4);
        sprite_show(a1, a5);
    }

    public static void petals_step(int s, int a2)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, cr1 = 0, v8 = 0, v9 = 0, cr2 = 0, v10 = 0, v11 = 0, v12 = 0;
        int v13 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0;
        v1 = s + 9944;
        v2 = s + 9928;
        v3 = s + 9960;
        v4 = s + 9952;
        v5 = 0;
        goto L_CB708;
        L_CB6C0:;
        if ((uint)v6 >= 2U) goto L_CB7B4;
        if (v6 == 1) goto L_CB850;
        L_CB6D0:;
        petal_step(v7, I32(v3), 6, -1, -1, -1, -1);
        L_CB6EC:;
        cr1 = Cmp(v5, 9);
        v3 = v3 + 36;
        v4 = v4 + 36;
        v1 = v1 + 36;
        v5 = v5 + 1;
        if ((cr1 & 2) != 0) goto L_CB778;
        L_CB704:;
        v2 = v2 + 36;
        L_CB708:;
        v7 = v2;
        if (U8(v2 + 28) == 0) goto L_CB6EC;
        v6 = I32(v2 + 20);
        if ((uint)v6 <= 3U) goto L_CB6C0;
        if (v6 != 5) goto L_CB6D0;
        v8 = I32(v2 + 8);
        v9 = v9 + v8;
        if ((uint)(v9 - 2) > 189U)
        {
            v16 = I32(I32(v3));
            W32(v2 + 8, -v8);
            spr_set_colour(v16, 255, 255, 255, v9 & 0xFF);
            goto L_CB760;
        }
        spr_set_colour(I32(I32(v3)), 255, 255, 255, v9 & 0xFF);
        L_CB760:;
        cr2 = Cmp(v5, 9);
        v3 = v3 + 36;
        v4 = v4 + 36;
        v1 = v1 + 36;
        v5 = v5 + 1;
        if ((cr2 & 2) == 0) goto L_CB704;
        L_CB778:;
        return;
        L_CB7B4:;
        v10 = v4;
        v11 = I32(v4);
        if (v11 == 2)
        {
            v17 = v3;
            v18 = I32(v3);
            if (v18 != 0)
            {
                W32(v10, 3);
                sprite_show(v18, 0);
                spr_set_colour(I32(I32(v17)), 255, 255, 255, 255);
                goto L_CB6EC;
            }
            W32(v10, 3);
            goto L_CB6EC;
        }
        if (v11 != 3)
        {
            if (v11 != 1) goto L_CB6EC;
            if (I32(v3) == 0)
            {
                W32(v10, 2);
                goto L_CB6EC;
            }
            v9 = v9 - 6;
            v12 = v9;
            v13 = I32(v2) + I32(v2 + 8);
            v14 = I32(v2 + 4) + I32(v2 + 12);
            W32(v2, v13);
            W32(v2 + 4, v14);
            if (v9 < 0)
            {
                v9 = 0;
                v12 = 0;
                W32(v10, 2);
            }
            sprite_move_show(I32(v3), v13, v14, a2, 1);
            spr_set_colour(I32(I32(v3)), 255, 255, 255, v12 & 0xFF);
            goto L_CB6EC;
        }
        L_CB850:;
        v15 = I32(v1) - 1;
        W32(v1, v15);
        if (v15 > 0) goto L_CB6EC;
        goto L_CB6D0;
    }

    public static int scene9_all_clear(int s, int a3, int a4)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0;
        int sp = Enter(224);
        if ((uint)a4 <= 5U)
        {
            switch (a4)
            {
                case 0:
                    goto L_CB9BC;
                case 1:
                    goto L_CB9F0;
                case 2:
                    goto L_CB974;
                case 3:
                    goto L_CB980;
                case 4:
                    text_show(s, 0, 0);
                    text_delete(s, 0);
                    petals_clear(s);
                    v1 = 0;
                    goto L_CB984;
                case 5:
                    goto L_CBA2C;
            }
            Leave(224); return 0;
        L_CB974:;
            if ((uint)I32(a3 + 28) <= 1U)
            {
                v7 = I32(a3 + 56);
                W32(a3, 1);
                if ((uint)v7 > 6U) goto L_CBCE0;
                if ((ShlL(1, v7) & 110) == 0) goto L_CBCE0;
                v8 = pad_pressed(0);
                v9 = pad_confirm_mask();
                if ((v8 & v9) == 0) goto L_CBCE0;
                W32(a3 + 32, I32(a3 + 32) + 1);
                W32(a3 + 56, 6);
                text_show(s, 0, 0);
                button_glyphs_show(s, 0);
                sprite_show(s + 2544, 0);
                sprite_show(s + 2424, 0);
                sprite_show(s + 2420, 0);
                sprite_show(s + 2428, 0);
                v1 = 11;
                goto L_CB984;
            }
        }
        L_CB980:;
        v1 = 0;
        L_CB984:;
        return Leave(224, v1);
        L_CB9BC:;
        W32(a3 + 28, 1);
        W32(a3 + 32, 0);
        W32(a3 + 20, 0);
        W32(a3 + 56, 0);
        W32(a3 + 52, 0);
        W32(a3 + 48, 0);
        W32(a3 + 44, 0);
        W32(a3 + 40, 0);
        W32(a3 + 36, 0);
        petals_clear(s);
        L_CB9F0:;
        Leave(224);
        return 10;
        L_CBA2C:;
        sprite_set_layer(s + 2580, I32(a3 + 16));
        sprite_show(s + 2580, 1);
        spr_set_colour(I32(s + 2580), 255, 255, 255, U8(a3 + 15));
        v2 = I32(a3 + 44);
        if (v2 == 0)
        {
            v10 = I32(a3 + 16);
            W64(sp + 128, 1);
            sprite_put(s + 2604, 0, 0, 1280, 720, v10 + 1, 0, 0, 1280, 720, 1);
            spr_set_colour(I32(s + 2604), 255, 255, 255, U8(a3 + 15));
            goto L_CBA80;
        }
        if (v2 == 2) goto L_CC27C;
        L_CBA80:;
        petals_step(s, I32(a3 + 16) + 1);
        if (I32(a3 + 56) == 0) goto L_CB980;
        sprite_set_layer(s + 2652, I32(a3 + 16) + 2);
        sprite_set_layer(s + 2656, I32(a3 + 16) + 4);
        sprite_set_layer(s + 2608, I32(a3 + 16) + 6);
        sprite_set_layer(s + 2336, I32(a3 + 16) + 8);
        v3 = I32(a3 + 56);
        if (v3 == 2)
        {
            v4 = I32(a3 + 52);
            v5 = I32(a3 + 16) + 11;
            v6 = I32(a3 + 60) * 4 + s + 132;
            goto L_CBB40;
        }
        if (v3 < 2) goto L_CB980;
        if (v3 > 6) goto L_CB980;
        v4 = I32(a3 + 12) - 64;
        v5 = I32(a3 + 16) + 11;
        v6 = I32(a3 + 60) * 4 + s + 132;
        L_CBB40:;
        W64(sp + 128, 515);
        draw_button_help(v6, v5, 1, v4, 255, 255, 255, 1);
        v1 = 0;
        goto L_CB984;
        L_CBCE0:;
        v11 = I32(a3 + 32);
        if ((uint)v11 > 14U) goto L_CB980;
        switch (v11)
        {
            case 0:
                v12 = I32(a3 + 16);
                W32(a3 + 36, 26);
                W32(a3 + 32, 1);
                W64(sp + 128, 0);
                sprite_put(s + 2548, 0, 0, 1280, 720, v12 + 10, 0, 0, 1280, 720, 0);
                spr_set_colour(I32(s + 2548), 255, 255, 255, 0);
                v13 = I32(a3 + 16);
                W64(sp + 128, 0);
                sprite_put(s + 2652, 8, 24, 320, 240, v13 + 2, 0, 240, 320, 240, 0);
                spr_set_colour(I32(s + 2652), 255, 255, 255, 255);
                v14 = I32(a3 + 16);
                W64(sp + 128, 0);
                sprite_put(s + 2656, 8, 24, 320, 240, v14 + 4, 0, 0, 320, 240, 0);
                spr_set_colour(I32(s + 2656), 255, 255, 255, 0);
                v15 = I32(a3 + 16);
                W64(sp + 128, 0);
                sprite_put(s + 2608, 48, 86, 244, 70, v15 + 6, 0, 274, 244, 70, 0);
                spr_set_colour(I32(s + 2608), 255, 255, 255, 255);
                v16 = I32(a3 + 16);
                W64(sp + 128, 0);
                sprite_put(s + 2336, 1280, 12, 244, 260, v16 + 8, 120, 0, 244, 260, 0);
                spr_set_colour(I32(s + 2336), 255, 255, 255, 255);
                v17 = I32(a3 + 16);
                W64(sp + 128, 0);
                sprite_put(s + 2544, 0, 0, 1280, 720, v17 + 11, 0, 0, 1280, 720, 0);
                spr_set_colour(I32(s + 2544), 255, 255, 255, 0);
                v1 = 0;
                goto L_CB984;
            case 1:
                v18 = I32(a3 + 36) - 1;
                W32(a3 + 36, v18);
                if (v18 > 0) goto L_CB980;
                W32(a3 + 32, 2);
                W32(a3 + 36, 0);
                sprite_show(s + 2548, 1);
                v1 = 0;
                goto L_CB984;
            case 2:
                v19 = a3 + 32;
                if (v19 > 255)
                {
                    W32(a3 + 44, 1);
                    W32(a3 + 32, 3);
                    W32(a3 + 36, 26);
                    sprite_show(s + 2604, 0);
                    v19 = -1;
                }
                spr_set_colour(I32(s + 2548), 255, 255, 255, v19 & 0xFF);
                v1 = 0;
                goto L_CB984;
            case 3:
                v20 = I32(a3 + 36) - 1;
                W32(a3 + 36, v20);
                if (v20 > 0) goto L_CB980;
                W32(a3 + 32, 4);
                W32(a3 + 36, 0);
                sprite_show(s + 2652, 1);
                sprite_show(s + 2656, 1);
                sprite_show(s + 2608, 1);
                sprite_show(s + 2336, 1);
                v1 = 0;
                goto L_CB984;
            case 4:
                goto L_CC064;
            case 5:
                petal_draw(s, s + 2612, -1, 4, -1, -1, -1, -1);
                v22 = I32(a3 + 36) - 1;
                W32(a3 + 36, v22);
                if (v22 > 0) goto L_CB980;
                W32(a3 + 48, 4);
                W32(a3 + 36, 60);
                W32(a3 + 32, 6);
                v1 = 0;
                W32(a3 + 56, 1);
                W32(a3 + 44, 2);
                goto L_CB984;
            case 6:
                petal_draw(s, s + 2612, -1, 4, -1, -1, -1, -1);
                v24 = I32(a3 + 36) - 1;
                W32(a3 + 36, v24);
                if (v24 > 0) goto L_CB980;
                v1 = 0;
                W32(a3 + 32, 7);
                goto L_CB984;
            case 7:
                petal_draw(s, s + 2612, -1, 4, -1, -1, -1, -1);
                W32(a3 + 32, 8);
                v1 = 0;
                W32(a3 + 56, 2);
                W32(a3 + 52, 0);
                goto L_CB984;
            case 8:
                petal_draw(s, s + 2612, -1, 4, -1, -1, -1, -1);
                v23 = I32(a3 + 52) + 4;
                W32(a3 + 52, v23);
                if (v23 <= 190) goto L_CB980;
                v1 = 0;
                W32(a3 + 32, 14);
                W32(a3 + 56, 3);
                goto L_CB984;
            case 9: case 10: case 11: case 12: case 13:
                goto L_CB980;
            case 14:
                petal_draw(s, s + 2612, -1, 4, -1, -1, -1, -1);
                v1 = 0;
                goto L_CB984;
        }
        Leave(224); return 0;
        L_CC064:;
        v21 = a3 - 64;
        petal_draw(s, s + 2612, -1, 4, -1, -1, -1, -1);
        if (v21 <= 0)
        {
            sprite_show(s + 2548, 0);
            spr_set_colour(I32(s + 2548), 255, 255, 255, 0);
            goto L_CC0BC;
        }
        spr_set_colour(I32(s + 2548), 255, 255, 255, v21 & 0xFF);
        if (v21 > 175) goto L_CB980;
        L_CC0BC:;
        sprite_move_show(s + 2336, 236, 12, I32(a3 + 16) + 8, 1);
        v1 = 0;
        W32(a3 + 32, 5);
        W32(a3 + 36, 10);
        goto L_CB984;
        L_CC27C:;
        v25 = a3 + I32(a3 + 48);
        if (v25 <= 127)
        {
            if (v25 >= 0) goto L_CC298;
            v25 = 0;
            W32(a3 + 48, 4);
            goto L_CC298;
        }
        v25 = -128;
        W32(a3 + 48, -4);
        L_CC298:;
        spr_set_colour(I32(s + 2656), 255, 255, 255, v25 & 0xFF);
        goto L_CBA80;
    }

    public static int scene8_clear_hint(int s, int g, int a3, int a4)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0;
        int v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0;
        int v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0;
        int sp = Enter(336);
        if ((uint)a4 <= 5U)
        {
            switch (a4)
            {
                case 0:
                    v2 = 10;
                    W32(a3 + 28, 1);
                    W32(a3 + 56, 0);
                    W32(a3 + 32, 0);
                    W32(a3 + 20, 0);
                    W32(a3 + 52, 0);
                    W32(a3 + 48, 0);
                    W32(a3 + 44, 0);
                    W32(a3 + 40, 0);
                    W32(a3 + 36, 0);
                    goto L_CC480;
                case 1:
                    v2 = 10;
                    goto L_CC480;
                case 2:
                    if ((uint)I32(a3 + 28) > 1U) goto L_CC47C;
                    v3 = I32(a3 + 56);
                    W32(a3, 1);
                    if (v3 < 1) goto L_CC810;
                    if (v3 <= 3) goto L_CC878;
                    if ((uint)(v3 - 5) > 1U) goto L_CC810;
                    v4 = pad_pressed(0);
                    v5 = pad_confirm_mask();
                    if ((v4 & v5) == 0) goto L_CC810;
                    v6 = I32(a3 + 32);
                    W32(a3 + 56, 6);
                    W32(a3 + 32, v6 + 1);
                    text_show(s, 0, 0);
                    button_glyphs_show(s, 0);
                    sprite_show(s + 2544, 0);
                    sprite_show(s + 2424, 0);
                    sprite_show(s + 2420, 0);
                    sprite_show(s + 2428, 0);
                    v2 = 11;
                    goto L_CC480;
                case 3:
                    goto L_CC47C;
                case 4:
                    se_stop_channel(5);
                    text_show(s, 0, 0);
                    text_delete(s, 0);
                    v2 = 0;
                    goto L_CC480;
                case 5:
                    goto L_CC3EC;
            }
            Leave(336); return 0;
        L_CC3EC:;
            sprite_set_layer(s + 2552, I32(a3 + 16));
            sprite_show(s + 2552, 1);
            spr_set_colour(I32(s + 2552), 255, 255, 255, U8(a3 + 15));
            if (I32(a3 + 44) > 999)
            {
                v1 = s + I32(a3 + 52);
                if (v1 <= 238)
                {
                    if (v1 >= 0) goto L_CC454;
                    v1 = 0;
                    W32(a3 + 52, 8);
                    goto L_CC454;
                }
                v1 = -17;
                W32(a3 + 52, -8);
            L_CC454:;
                spr_set_colour(I32(s + 2596), 255, 255, 255, v1 & 0xFF);
            }
            if (I32(a3 + 56) != 0) goto L_CC614;
        }
        L_CC47C:;
        v2 = 0;
        L_CC480:;
        return Leave(336, v2);
        L_CC614:;
        sprite_set_layer(s + 2592, I32(a3 + 16) + 1);
        sprite_set_layer(s + 2596, I32(a3 + 16) + 2);
        sprite_set_layer(s + 2600, I32(a3 + 16) + 3);
        sprite_set_layer(s + 2252, I32(a3 + 16) + 5);
        spr_set_colour(I32(s + 2252), 255, 255, 255, U8(a3 + 15));
        sprite_set_layer(s + 2196, I32(a3 + 16) + 6);
        spr_set_colour(I32(s + 2196), 255, 255, 255, U8(a3 + 15));
        sprite_set_layer(s + 2280, I32(a3 + 16) + 7);
        spr_set_colour(I32(s + 2280), 255, 255, 255, U8(a3 + 15));
        sprite_set_layer(s + 2224, I32(a3 + 16) + 8);
        spr_set_colour(I32(s + 2224), 255, 255, 255, U8(a3 + 15));
        sprite_set_layer(s + 2168, I32(a3 + 16) + 9);
        spr_set_colour(I32(s + 2168), 255, 255, 255, U8(a3 + 15));
        sprite_set_layer(s + 2308, I32(a3 + 16) + 10);
        spr_set_colour(I32(s + 2308), 255, 255, 255, U8(a3 + 15));
        v7 = I32(a3 + 56);
        if (v7 == 2)
        {
            v8 = I32(a3 + 40);
            v9 = I32(a3 + 16) + 11;
            v10 = I32(a3 + 60) * 4 + s + 132;
            goto L_CC7D4;
        }
        if (v7 < 2) goto L_CC47C;
        if (v7 > 6) goto L_CC47C;
        v8 = I32(a3 + 12) - 64;
        v9 = I32(a3 + 16) + 11;
        v10 = I32(a3 + 60) * 4 + s + 132;
        L_CC7D4:;
        W64(sp + 128, 515);
        draw_button_help(v10, v9, 1, v8, 255, 255, 255, 1);
        v2 = 0;
        goto L_CC480;
        L_CC810:;
        v11 = I32(a3 + 32);
        if ((uint)v11 > 15U) goto L_CC47C;
        switch (v11)
        {
            case 0:
                goto L_CCAF4;
            case 1:
                v37 = I32(a3 + 48);
                v38 = I32(a3 + 44) + v37;
                W32(a3 + 48, v37 - 5);
                W32(a3 + 44, v38);
                if (v38 <= 39)
                {
                    sprite_move_show(s + 2592, v38, 72, -1, 1);
                    sprite_move_show(s + 2600, I32(a3 + 44) + 80, 72, -1, 1);
                    v2 = 0;
                    goto L_CC480;
                }
                sprite_move_show(s + 2592, 40, 72, -1, 1);
                sprite_move_show(s + 2600, 120, 72, -1, 1);
                v2 = 0;
                W32(a3 + 32, 2);
                W32(a3 + 36, 24);
                goto L_CC480;
            case 2:
                v39 = I32(a3 + 36) - 1;
                W32(a3 + 36, v39);
                if (v39 > 0) goto L_CC47C;
                W32(a3 + 40, 0);
                W32(a3 + 52, 0);
                W32(a3 + 32, 3);
                sprite_show(s + 2548, 1);
                sprite_move_show(s + 2596, 28, 60, -1, 1);
                v2 = 0;
                goto L_CC480;
            case 3:
                goto L_CD274;
            case 4:
                v43 = I32(a3 + 36) - 1;
                W32(a3 + 36, v43);
                if (v43 > 0) goto L_CC47C;
                v44 = I32(s + 2596);
                W32(a3 + 40, 255);
                W32(a3 + 52, -8);
                W32(a3 + 44, 1000);
                W32(a3 + 32, 5);
                spr_set_colour(v44, 255, 255, 255, 239);
                sprite_move_show(s + 2592, 40, 12, -1, 1);
                sprite_move_show(s + 2596, 28, 0, -1, 1);
                sprite_move_show(s + 2600, 120, 12, -1, 1);
                snd_play(5, 0x255B30, 2, 2, 0, 1);
                v2 = 0;
                goto L_CC480;
            case 5:
                v45 = I32(a3 + 40) - 32;
                W32(a3 + 40, v45);
                if (v45 < 0)
                {
                    W32(a3 + 40, 0);
                    sprite_show(s + 2548, 0);
                    v45 = I32(a3 + 40);
                }
                spr_set_colour(I32(s + 2548), 255, 255, 255, v45 & 0xFF);
                sprite_move_show(s + 2252, 0, 80, -1, 1);
                spr_set_colour(I32(s + 2252), 255, 255, 255, 0);
                sprite_move_show(s + 2196, 56, 80, -1, 1);
                spr_set_colour(I32(s + 2196), 255, 255, 255, 56);
                sprite_move_show(s + 2280, 120, 80, -1, 1);
                spr_set_colour(I32(s + 2280), 255, 255, 255, 120);
                sprite_move_show(s + 2224, 184, 80, -1, 1);
                spr_set_colour(I32(s + 2224), 255, 255, 255, 184);
                sprite_move_show(s + 2168, 248, 80, -1, 1);
                spr_set_colour(I32(s + 2168), 255, 255, 255, 248);
                W32(a3 + 36, 4);
                W32(a3 + 32, 6);
                sprite_move_show(s + 2252, -8, 80, -1, 1);
                spr_set_colour(I32(s + 2252), 255, 255, 255, 255);
                sprite_move_show(s + 2196, 56, 80, -1, 1);
                spr_set_colour(I32(s + 2196), 255, 255, 255, 255);
                sprite_move_show(s + 2280, 120, 80, -1, 1);
                spr_set_colour(I32(s + 2280), 255, 255, 255, 255);
                sprite_move_show(s + 2224, 184, 80, -1, 1);
                spr_set_colour(I32(s + 2224), 255, 255, 255, 255);
                sprite_move_show(s + 2168, 248, 80, -1, 1);
                v16 = I32(s + 2168);
                goto L_CCAD4;
            case 6:
                v46 = I32(a3 + 36) - 1;
                W32(a3 + 36, v46);
                if (v46 > 0) goto L_CC47C;
                v2 = 0;
                W32(a3 + 32, 7);
                goto L_CC480;
            case 7:
                goto L_CD680;
            case 8:
                v47 = I32(a3 + 36) - 1;
                W32(a3 + 36, v47);
                if (v47 > 0) goto L_CC47C;
                v2 = 0;
                W32(a3 + 32, 9);
                goto L_CC480;
            case 9:
                v2 = 0;
                W32(a3 + 32, 10);
                W32(a3 + 56, 2);
                W32(a3 + 40, 0);
                goto L_CC480;
            case 10:
                v48 = I32(a3 + 40) + 4;
                W32(a3 + 40, v48);
                if (v48 <= 190) goto L_CC47C;
                v2 = 0;
                W32(a3 + 32, v11 + 1);
                W32(a3 + 56, 3);
                goto L_CC480;
            case 11:
                goto L_CC47C;
            case 12:
                goto L_CC8A4;
            case 13:
                v14 = I32(a3 + 36) - 1;
                W32(a3 + 36, v14);
                if (v14 > 0) goto L_CC47C;
                W32(a3 + 36, 0);
                W32(a3 + 40, 0);
                W32(a3 + 32, v11 + 1);
                sprite_show(s + 2424, 1);
                sprite_show(s + 2420, 1);
                sprite_show(s + 2428, 1);
                text_show(s, 0, 1);
                button_glyphs_show(s, 1);
                sprite_show(s + 2544, 1);
                v2 = 0;
                goto L_CC480;
            case 14:
                v15 = I32(a3 + 40) + 64;
                W32(a3 + 40, v15);
                if (v15 > 254)
                {
                    v15 = 255;
                    W32(a3 + 40, 255);
                }
                spr_set_colour(I32(s + 2544), 255, 255, 255, v15 / 2 & 0xFF);
                spr_set_colour(I32(s + 2424), 255, 255, 255, U8(a3 + 43));
                spr_set_colour(I32(s + 2420), 255, 255, 255, U8(a3 + 43));
                spr_set_colour(I32(s + 2428), 255, 255, 255, U8(a3 + 43));
                if (I32(a3 + 40) != 255) goto L_CC47C;
                v2 = 0;
                W32(a3 + 32, I32(a3 + 32) + 1);
                goto L_CC480;
            case 15:
                goto L_CCA0C;
        }
        Leave(336); return 0;
        L_CC878:;
        v12 = pad_pressed(0);
        v13 = pad_confirm_mask();
        if ((v12 & v13) == 0) goto L_CC810;
        v11 = 12;
        W32(a3 + 32, 12);
        L_CC8A4:;
        v2 = 0;
        W32(a3 + 32, v11 + 1);
        W32(a3 + 36, 0);
        W32(a3 + 56, 4);
        goto L_CC480;
        L_CCA0C:;
        W32(a3 + 32, v11 + 1);
        W32(a3 + 56, 5);
        text_show(s, 0, 1);
        button_glyphs_show(s, 1);
        sprite_show(s + 2544, 1);
        spr_set_colour(I32(s + 2544), 255, 255, 255, 128);
        sprite_show(s + 2424, 1);
        sprite_show(s + 2420, 1);
        sprite_show(s + 2428, 1);
        spr_set_colour(I32(s + 2424), 255, 255, 255, 255);
        spr_set_colour(I32(s + 2420), 255, 255, 255, 255);
        v16 = I32(s + 2428);
        L_CCAD4:;
        spr_set_colour(v16, 255, 255, 255, 255);
        v2 = 0;
        goto L_CC480;
        L_CCAF4:;
        v17 = I32(a3 + 16);
        W32(a3 + 44, -400);
        W64(sp + 128, 0);
        sprite_put(s + 2592, -400, 72, 400, 88, v17 + 1, 0, 112, 400, 88, 0);
        spr_set_colour(I32(s + 2592), 255, 255, 255, 255);
        v18 = I32(a3 + 44);
        v19 = I32(a3 + 16);
        W64(sp + 128, 0);
        sprite_put(s + 2596, v18 - 12, 60, 424, 112, v19 + 2, 0, 0, 424, 112, 0);
        spr_set_colour(I32(s + 2596), 255, 255, 255, 0);
        v20 = I32(a3 + 44);
        v21 = I32(a3 + 16);
        W64(sp + 128, 0);
        sprite_put(s + 2600, v20 + 80, 72, 240, 88, v21 + 3, 0, 200, 240, 88, 0);
        spr_set_colour(I32(s + 2600), 255, 255, 255, 255);
        v22 = I32(a3 + 16);
        W64(sp + 128, 0);
        sprite_put(s + 2548, 0, 0, 1280, 720, v22 + 4, 0, 0, 1280, 720, 0);
        spr_set_colour(I32(s + 2548), 255, 255, 255, 0);
        v23 = I32(a3 + 16);
        W64(sp + 128, 0);
        sprite_put(s + 2252, 1280, 80, 128, 192, v23 + 5, 364, 320, 128, 192, 0);
        spr_set_colour(I32(s + 2252), 255, 255, 255, 0);
        v24 = I32(a3 + 16);
        W64(sp + 128, 0);
        sprite_put(s + 2196, 1472, 80, 128, 192, v24 + 6, 364, 320, 128, 192, 0);
        spr_set_colour(I32(s + 2196), 255, 255, 255, 0);
        v25 = I32(a3 + 16);
        W64(sp + 128, 0);
        sprite_put(s + 2280, 1664, 80, 128, 192, v25 + 7, 364, 320, 128, 192, 0);
        spr_set_colour(I32(s + 2280), 255, 255, 255, 0);
        v26 = I32(a3 + 16);
        W64(sp + 128, 0);
        sprite_put(s + 2224, 1856, 80, 128, 192, v26 + 8, 364, 320, 128, 192, 0);
        spr_set_colour(I32(s + 2224), 255, 255, 255, 0);
        v27 = I32(a3 + 16);
        W64(sp + 128, 0);
        sprite_put(s + 2168, 2048, 80, 148, 192, v27 + 9, 364, 320, 148, 192, 0);
        spr_set_colour(I32(s + 2168), 255, 255, 255, 0);
        v28 = I32(a3 + 16);
        W64(sp + 128, 0);
        sprite_put(s + 2308, -192, 24, 192, 248, v28 + 10, 120, 0, 192, 248, 0);
        spr_set_colour(I32(s + 2308), 255, 255, 255, 0);
        v29 = I32(a3 + 16);
        W32(a3 + 48, 68);
        W32(a3 + 32, 1);
        W32(a3 + 40, 0);
        W64(sp + 128, 0);
        sprite_put(s + 2544, 0, 0, 1280, 720, v29 + 11, 0, 0, 1280, 720, 0);
        spr_set_colour(I32(s + 2544), 255, 255, 255, 0);
        if ((uint)U8(g + 14831) <= 1U)
        {
            v30 = 1;
            if ((uint)U8(g + 14829) <= 10U) goto L_CCF28;
        }
        v30 = 2;
        L_CCF28:;
        v31 = I32(a3 + 16);
        memset(sp + 144, 0, 64);
        v32 = hint_text(v30);
        strcpy(sp + 144, v32);
        text_show(s, 0, 0);
        text_delete(s, 0);
        sprite_show(s + 2424, 0);
        spr_set_colour(I32(s + 2424), 255, 255, 255, 0);
        sprite_show(s + 2420, 0);
        spr_set_colour(I32(s + 2420), 255, 255, 255, 0);
        sprite_show(s + 2428, 0);
        spr_set_colour(I32(s + 2428), 255, 255, 255, 0);
        text_style(7, 14, 14, 2, 0, 0, 255, 255, 255, 255);
        v33 = text_length(sp + 144);
        v34 = 640 - v33 * 8;
        W64(sp + 128, (long)(sp + 144));
        text_button_glyphs(s, v34, 205, 16, 0, 0, v31 + 14, 0, 255, sp + 144);
        text_create(s, 0, v34, 205, v31 + 14, 0, sp + 144);
        v35 = v33 * 16;
        W64(sp + 128, 0);
        sprite_put(s + 2424, v34 - 10, 202, 10, 20, v31 + 12, 6, 486, 10, 20, 0);
        spr_set_colour(I32(s + 2424), 255, 255, 255, 0);
        W64(sp + 128, 0);
        sprite_put(s + 2420, v34, 202, v35, 20, v31 + 12, 16, 486, v35, 20, 0);
        spr_set_colour(I32(s + 2420), 255, 255, 255, 0);
        W64(sp + 128, 0);
        sprite_put(s + 2428, v35 + v34, 202, 10, 20, v31 + 12, 496, 486, 10, 20, 0);
        v36 = I32(s + 2428);
        goto L_CD6A0;
        L_CD274:;
        v40 = I32(a3 + 52) + 32;
        W32(a3 + 52, v40);
        if (v40 <= 159)
        {
            v41 = I32(a3 + 40);
            goto L_CD294;
        }
        v41 = I32(a3 + 40) + 32;
        W32(a3 + 40, v41);
        L_CD294:;
        if (v40 > 254)
        {
            W32(a3 + 52, 255);
        }
        if (v41 > 254)
        {
            v41 = 255;
            W32(a3 + 40, 255);
        }
        spr_set_colour(I32(s + 2548), 255, 255, 255, v41 & 0xFF);
        spr_set_colour(I32(s + 2596), 255, 255, 255, U8(a3 + 55));
        if (I32(a3 + 40) != 255) goto L_CC47C;
        v42 = I32(s + 2548);
        W32(a3 + 32, 4);
        W32(a3 + 52, 255);
        W32(a3 + 36, 20);
        spr_set_colour(v42, 255, 255, 255, 255);
        v16 = I32(s + 2596);
        goto L_CCAD4;
        L_CD680:;
        sprite_move_show(s + 2308, 0, 24, -1, 1);
        v36 = I32(s + 2308);
        L_CD6A0:;
        spr_set_colour(v36, 255, 255, 255, 0);
        v2 = 0;
        goto L_CC480;
    }

    public static int scene7_stage_result(int s, int g, int a3, int a4)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v12 = 0, v13 = 0, v15 = 0, v16 = 0;
        int v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0;
        long v11 = 0, v14 = 0;
        int sp = Enter(240);
        if (a4 == 1)
        {
            v1 = 10;
            if (I32(g + 14888) == 0) goto L_CD854;
            snd_play_auto(0x255AD0, 2, 2, 0, 1);
            Leave(240);
            return 10;
        }
        if (a4 <= 1)
        {
            if (a4 != 0) goto L_CD850;
            v1 = 10;
            W32(a3 + 28, a4);
            W32(a3 + 20, a4);
            W32(a3 + 56, a4);
            W32(a3 + 52, a4);
            W32(a3 + 48, a4);
            W32(a3 + 44, a4);
            W32(a3 + 40, a4);
            W32(a3 + 36, a4);
            W32(a3 + 32, a4);
            goto L_CD854;
        }
        if (a4 == 2)
        {
            v2 = pad_pressed(0);
            v3 = pad_confirm_mask();
            if ((v2 & v3) == 0) goto L_CD850;
            snd_play_auto(0x255A80, 2, 2, 0, 1);
            W32(a3, 1);
            Leave(240);
            return 11;
        }
        if (a4 == 5) goto L_CD978;
        L_CD850:;
        v1 = 0;
        L_CD854:;
        return Leave(240, v1);
        L_CD978:;
        v4 = I32(a3 + 88);
        sprite_set_layer(s + 2584, I32(a3 + 16));
        sprite_show(s + 2584, 1);
        spr_set_colour(I32(s + 2584), 255, 255, 255, U8(a3 + 15));
        sprite_move_show(s + 2588, 102, 109, I32(a3 + 16), 1);
        spr_set_colour(I32(s + 2588), 255, 255, 255, U8(a3 + 15));
        v5 = I32(g + 14880);
        if (v5 <= 0)
        {
            v6 = v4 * 4;
            v24 = I32(a3 + 16);
            v25 = v6 + 128;
            v9 = 1;
            W64(sp + 128, 1);
            sprite_put(s + v25 + 4, 192, 172, 96, 20, v24 + 2, 416, 80, 96, 20, 1);
            spr_set_colour(I32(s + v25 + 4), 255, 255, 255, U8(a3 + 15));
            v10 = I32(a3 + 64);
            v11 = (long)I32(a3 + 12);
            v12 = v5;
            v13 = I32(a3 + 16) + 2;
            v14 = 255;
            v15 = s;
            v16 = 302;
            v17 = 172;
            v18 = 0;
            goto L_CDAB4;
        }
        v6 = v4 * 4;
        v7 = I32(a3 + 16);
        v8 = v6 + 128;
        v9 = 1;
        W64(sp + 128, 1);
        sprite_put(s + v8 + 4, 192, 172, 68, 20, v7 + 2, 416, 60, 68, 20, 1);
        spr_set_colour(I32(s + v8 + 4), 255, 255, 255, U8(a3 + 15));
        v10 = I32(a3 + 64);
        v11 = (long)I32(a3 + 12);
        v12 = v5;
        v13 = I32(a3 + 16) + 2;
        v14 = 255;
        v15 = s;
        v16 = 274;
        v17 = 172;
        v18 = 1;
        L_CDAB4:;
        W64(sp + 128, v11);
        W64(sp + 152, v14);
        W64(sp + 136, v14);
        W64(sp + 144, v14);
        draw_number(v15, v10, v12, v16, v17, v13, v18, 3, 2, v9, (int)v11, (int)v14, (int)v14, (int)v14);
        if (I32(g + 14888) == 0)
        {
            sprite_show(v6 + s + 136, 0);
            goto L_CDB5C;
        }
        v19 = I32(a3 + 16);
        v20 = v4 * 4 + 132;
        W64(sp + 128, 1);
        sprite_put(s + v20 + 4, 192, 192, 96, 20, v19 + 2, 416, 100, 96, 20, 1);
        spr_set_colour(I32(s + v20 + 4), 255, 255, 255, U8(a3 + 15));
        L_CDB5C:;
        v21 = I32(a3 + 60);
        v22 = I32(a3 + 16);
        v23 = I32(a3 + 12);
        W64(sp + 128, 515);
        draw_button_help(v21 * 4 + s + 132, v22 + 2, 1, v23, 255, 255, 255, 1);
        Leave(240);
        return 0;
    }

    public static int sprite_load_if(int a1, int a2, int a3, int a4)
    {
        int v1 = 0, v2 = 0, v3 = 0;
        v1 = 0;
        if (I32(a1) == 0)
        {
            v2 = tex_is_valid(a2);
            v1 = 1;
            if ((v2 & 0xFF) == 0) goto L_CDD2C;
            v3 = spr_create_from_tex(a2, 255 - a3, a4);
            v1 = 1;
            W32(a1, v3);
        }
        L_CDD2C:;
        return v1;
    }

    public static int deal_animation_step(int s, int g, int a3, int a4, int a5)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, cr1 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0;
        int cr2 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, cr3 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0;
        int cr4 = 0, v40 = 0, v41 = 0, v42 = 0, v43 = 0, v44 = 0, cr5 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0, cr6 = 0;
        int v51 = 0, v52 = 0, v53 = 0, v54 = 0, v55 = 0, v56 = 0, cr7 = 0, v57 = 0, v58 = 0, v59 = 0, v60 = 0, v61 = 0, v62 = 0, cr8 = 0;
        int v63 = 0, v64 = 0, v65 = 0, v66 = 0, v67 = 0, cr9 = 0, v68 = 0, v69 = 0, v70 = 0, v71 = 0, v72 = 0, v73 = 0, cr10 = 0, v74 = 0;
        int v75 = 0, v76 = 0, v77 = 0, v78 = 0, v79 = 0, cr11 = 0, v80 = 0, v81 = 0, v82 = 0, v83 = 0, v84 = 0, v85 = 0, cr12 = 0, v86 = 0;
        int v87 = 0, v88 = 0, v89 = 0, v90 = 0, v91 = 0, v92 = 0, v93 = 0, v94 = 0, v95 = 0, v96 = 0, v97 = 0, v98 = 0, v99 = 0, cr13 = 0;
        int v100 = 0, v101 = 0, v102 = 0, v103 = 0, v104 = 0, v105 = 0, v106 = 0, v107 = 0, v108 = 0;
        v1 = pad_pressed(0);
        v2 = pad_confirm_mask();
        if ((v1 & v2) != 0)
        {
            v4 = I32(a3);
            v3 = 1;
            v13 = v4 / 5;
            if (v4 == v13 * 5) goto L_CDE04;
            v14 = v4 + 1;
            do
            {
                v15 = v14 / 5;
                v16 = v14 - v15 * 5;
                v14 = v14 + 1;
            } while (v16 != 0);
            v4 = v14 - 1;
            v3 = 1;
            W32(a3, v4);
            goto L_CDE04;
        }
        v3 = 0;
        v4 = I32(a3);
        L_CDE04:;
        v5 = v4 - 5;
        if ((uint)v5 <= 80U)
        {
            switch (v5)
            {
                case 0:
                    goto L_CE094;
                case 1: case 2: case 3: case 4: case 6: case 7: case 8: case 9: case 11: case 12: case 13: case 14: case 16: case 17: case 18: case 19: case 21: case 22: case 23: case 24: case 26: case 27: case 28: case 29: case 31: case 32: case 33: case 34: case 36: case 37: case 38: case 39: case 41: case 42: case 43: case 44: case 46: case 47: case 48: case 49: case 51: case 52: case 53: case 54: case 56: case 57: case 58: case 59: case 61: case 62: case 63: case 64: case 66: case 67: case 68: case 69: case 71: case 72: case 73: case 74: case 76: case 77: case 78: case 79:
                    goto L_CDFE8;
                case 5:
                    v7 = v3 & 0xFF;
                    v6 = g;
                    goto L_CE0F4;
                case 10:
                    v7 = v3 & 0xFF;
                    v6 = g;
                    goto L_CE154;
                case 15:
                    v7 = v3 & 0xFF;
                    v6 = g;
                    goto L_CE1B4;
                case 20:
                    v7 = v3 & 0xFF;
                    v6 = g;
                    goto L_CE214;
                case 25:
                    v7 = v3 & 0xFF;
                    v6 = g;
                    goto L_CE260;
                case 30:
                    v7 = v3 & 0xFF;
                    v6 = g;
                    goto L_CE2C0;
                case 35:
                    v7 = v3 & 0xFF;
                    v6 = g;
                    goto L_CE320;
                case 40:
                    v7 = v3 & 0xFF;
                    v6 = g;
                    goto L_CE380;
                case 45:
                    v7 = v3 & 0xFF;
                    v6 = g;
                    goto L_CE3CC;
                case 50:
                    v7 = v3 & 0xFF;
                    v6 = g;
                    goto L_CE42C;
                case 55:
                    v7 = v3 & 0xFF;
                    v6 = g;
                    goto L_CE48C;
                case 60:
                    goto L_CDF70;
                case 65:
                    v6 = g;
                    v7 = v3 & 0xFF;
                    v100 = dealer_seat(g);
                    v101 = v100 + 1;
                    v102 = wall_draw(g, 1);
                    W32(g + v101 % 4 * 400 + 368, v102);
                    if (v7 == 0) goto L_CDFCC;
                    goto L_CE57C;
                case 70:
                    v6 = g;
                    v7 = v3 & 0xFF;
                    v103 = dealer_seat(g);
                    v104 = v103 + 2;
                    v105 = wall_draw(g, 1);
                    W32(g + v104 % 4 * 400 + 368, v105);
                    if (v7 == 0) goto L_CDFCC;
                    goto L_CE5C0;
                case 75:
                    v6 = g;
                    v7 = v3 & 0xFF;
                    v106 = dealer_seat(g);
                    v107 = v106 + 3;
                    v108 = wall_draw(g, 1);
                    W32(g + v107 % 4 * 400 + 368, v108);
                    if (v7 == 0) goto L_CDFCC;
                    goto L_CE604;
                case 80:
                    v6 = g;
                    v7 = v3 & 0xFF;
                    goto L_CE604;
            }
            return 0;
        L_CDF70:;
            v6 = g;
            v7 = v3 & 0xFF;
            v8 = dealer_seat(g);
            v9 = v8 * 400;
            v10 = wall_draw(g, 1);
            W32(g + v9 + 368, v10);
            v11 = wall_draw(g, 3);
            W32(g + v9 + 396, v11);
            if (v7 != 0) goto L_CE538;
        L_CDFCC:;
            snd_play_auto(0x255B50, 2, 2, 0, 1);
        }
        L_CDFE8:;
        v12 = 0;
        L_CDFEC:;
        return v12;
        L_CE094:;
        v6 = g;
        v17 = 0;
        v18 = dealer_seat(g);
        v19 = g + v18 * 400 + 320;
        do
        {
            v20 = wall_draw(v6, 1);
            v21 = v19;
            cr1 = Cmp(v17, 3);
            v19 = v19 + 4;
            v17 = v17 + 1;
            W32(v21, v20);
        } while ((cr1 & 2) == 0);
        if (I32(g + 12068) == 1)
        {
            W32(g + 7264, I32(g + 7256));
        }
        v7 = v3 & 0xFF;
        if (v7 == 0)
        {
            snd_play_auto(0x255B40, 2, 2, 0, 1);
            goto L_CDFE8;
        }
        L_CE0F4:;
        v22 = 0;
        v23 = dealer_seat(v6);
        v24 = v23 + 1;
        v25 = g + v24 % 4 * 400 + 320;
        do
        {
            v26 = wall_draw(v6, 1);
            v27 = v25;
            cr2 = Cmp(v22, 3);
            v25 = v25 + 4;
            v22 = v22 + 1;
            W32(v27, v26);
        } while ((cr2 & 2) == 0);
        if (v7 == 0) goto L_CE838;
        L_CE154:;
        v28 = 0;
        v29 = dealer_seat(v6);
        v30 = v29 + 2;
        v31 = g + v30 % 4 * 400 + 320;
        do
        {
            v32 = wall_draw(v6, 1);
            v33 = v31;
            cr3 = Cmp(v28, 3);
            v31 = v31 + 4;
            v28 = v28 + 1;
            W32(v33, v32);
        } while ((cr3 & 2) == 0);
        if (v7 == 0) goto L_CE838;
        L_CE1B4:;
        v34 = 0;
        v35 = dealer_seat(v6);
        v36 = v35 + 3;
        v37 = g + v36 % 4 * 400 + 320;
        do
        {
            v38 = wall_draw(v6, 1);
            v39 = v37;
            cr4 = Cmp(v34, 3);
            v37 = v37 + 4;
            v34 = v34 + 1;
            W32(v39, v38);
        } while ((cr4 & 2) == 0);
        if (v7 == 0) goto L_CE838;
        L_CE214:;
        v40 = 4;
        v41 = dealer_seat(v6);
        v42 = g + v41 * 400 + 336;
        do
        {
            v43 = wall_draw(v6, 1);
            v44 = v42;
            cr5 = Cmp(v40, 7);
            v42 = v42 + 4;
            v40 = v40 + 1;
            W32(v44, v43);
        } while ((cr5 & 2) == 0);
        if (v7 == 0) goto L_CE838;
        L_CE260:;
        v45 = 4;
        v46 = dealer_seat(v6);
        v47 = v46 + 1;
        v48 = g + v47 % 4 * 400 + 336;
        do
        {
            v49 = wall_draw(v6, 1);
            v50 = v48;
            cr6 = Cmp(v45, 7);
            v48 = v48 + 4;
            v45 = v45 + 1;
            W32(v50, v49);
        } while ((cr6 & 2) == 0);
        if (v7 == 0) goto L_CE838;
        L_CE2C0:;
        v51 = 4;
        v52 = dealer_seat(v6);
        v53 = v52 + 2;
        v54 = g + v53 % 4 * 400 + 336;
        do
        {
            v55 = wall_draw(v6, 1);
            v56 = v54;
            cr7 = Cmp(v51, 7);
            v54 = v54 + 4;
            v51 = v51 + 1;
            W32(v56, v55);
        } while ((cr7 & 2) == 0);
        if (v7 == 0) goto L_CE838;
        L_CE320:;
        v57 = 4;
        v58 = dealer_seat(v6);
        v59 = v58 + 3;
        v60 = g + v59 % 4 * 400 + 336;
        do
        {
            v61 = wall_draw(v6, 1);
            v62 = v60;
            cr8 = Cmp(v57, 7);
            v60 = v60 + 4;
            v57 = v57 + 1;
            W32(v62, v61);
        } while ((cr8 & 2) == 0);
        if (v7 == 0) goto L_CE838;
        L_CE380:;
        v63 = 8;
        v64 = dealer_seat(v6);
        v65 = g + v64 * 400 + 352;
        do
        {
            v66 = wall_draw(v6, 1);
            v67 = v65;
            cr9 = Cmp(v63, 11);
            v65 = v65 + 4;
            v63 = v63 + 1;
            W32(v67, v66);
        } while ((cr9 & 2) == 0);
        if (v7 == 0) goto L_CE838;
        L_CE3CC:;
        v68 = 8;
        v69 = dealer_seat(v6);
        v70 = v69 + 1;
        v71 = g + v70 % 4 * 400 + 352;
        do
        {
            v72 = wall_draw(v6, 1);
            v73 = v71;
            cr10 = Cmp(v68, 11);
            v71 = v71 + 4;
            v68 = v68 + 1;
            W32(v73, v72);
        } while ((cr10 & 2) == 0);
        if (v7 == 0) goto L_CE838;
        L_CE42C:;
        v74 = 8;
        v75 = dealer_seat(v6);
        v76 = v75 + 2;
        v77 = g + v76 % 4 * 400 + 352;
        do
        {
            v78 = wall_draw(v6, 1);
            v79 = v77;
            cr11 = Cmp(v74, 11);
            v77 = v77 + 4;
            v74 = v74 + 1;
            W32(v79, v78);
        } while ((cr11 & 2) == 0);
        if (v7 == 0) goto L_CE838;
        L_CE48C:;
        v80 = 8;
        v81 = dealer_seat(v6);
        v82 = v81 + 3;
        v83 = g + v82 % 4 * 400 + 352;
        do
        {
            v84 = wall_draw(v6, 1);
            v85 = v83;
            cr12 = Cmp(v80, 11);
            v83 = v83 + 4;
            v80 = v80 + 1;
            W32(v85, v84);
        } while ((cr12 & 2) == 0);
        if (v7 == 0) goto L_CE838;
        v86 = dealer_seat(v6);
        v87 = v86 * 400;
        v88 = wall_draw(v6, 1);
        W32(v6 + v87 + 368, v88);
        v89 = wall_draw(v6, 3);
        W32(v6 + v87 + 396, v89);
        L_CE538:;
        v90 = dealer_seat(v6);
        v91 = v90 + 1;
        v92 = wall_draw(v6, 1);
        W32(v6 + v91 % 4 * 400 + 368, v92);
        L_CE57C:;
        v93 = dealer_seat(v6);
        v94 = v93 + 2;
        v95 = wall_draw(v6, 1);
        W32(v6 + v94 % 4 * 400 + 368, v95);
        L_CE5C0:;
        v96 = dealer_seat(v6);
        v97 = v96 + 3;
        v98 = wall_draw(v6, 1);
        W32(v6 + v97 % 4 * 400 + 368, v98);
        L_CE604:;
        dora_reveal(v6);
        if (I32(g + 12124) == 1)
        {
            dora_reveal(v6);
            W32(a4, I32(a4) + 1);
        }
        v99 = 0;
        W8(a5, 1);
        W32(g + 7244, 1);
        W8(s + 7113, 1);
        do
        {
            hand_sort(v6, v99);
            cr13 = Cmp(v99, 3);
            v99 = v99 + 1;
        } while ((cr13 & 2) == 0);
        v12 = 1;
        W32(a3, 85);
        if (v7 == 0) goto L_CDFEC;
        snd_play_auto(0x255B40, 2, 2, 0, 1);
        snd_play_auto(0x255B50, 2, 2, 0, 1);
        v12 = 1;
        goto L_CDFEC;
        L_CE838:;
        snd_play_auto(0x255B40, 2, 2, 0, 1);
        return 0;
    }

    public static int pad_repeat()
    {
        int v1 = 0;
        v1 = pad_repeat(0, 0);
        return v1;
    }

    public static int scene13_rules(int s, int g, int a3, int a4)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0;
        int v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0;
        int sp = Enter(224);
        v1 = 10;
        if (a4 == 1) goto L_CE960;
        if (a4 <= 1)
        {
            if (a4 != 0) goto L_CE95C;
            W32(a3 + 20, a4);
            v10 = g + 14837;
            v1 = 10;
            v11 = U8(v10 + 9);
            v12 = U8(v10 + 1);
            v13 = U8(v10 + 2);
            v14 = U8(v10 + 3);
            v15 = U8(v10 + 4);
            v16 = U8(v10 + 5);
            v17 = U8(v10 + 6);
            v18 = U8(v10 + 7);
            v19 = U8(v10 + 8);
            W8(g + 11941, U8(v10));
            v20 = g + 11941;
            W8(v20 + 9, v11);
            W8(v20 + 1, v12);
            W8(v20 + 2, v13);
            W8(v20 + 3, v14);
            W8(v20 + 4, v15);
            W8(v20 + 5, v16);
            W8(v20 + 6, v17);
            W8(v20 + 7, v18);
            W8(v20 + 8, v19);
            W32(a3 + 28, a4);
            W32(a3 + 56, a4);
            W32(a3 + 52, a4);
            W32(a3 + 48, a4);
            W32(a3 + 44, a4);
            W32(a3 + 40, a4);
            W32(a3 + 36, a4);
            W32(a3 + 32, a4);
            goto L_CE960;
        }
        if (a4 == 2) goto L_CE988;
        if (a4 == 5)
        {
            v5 = I32(a3 + 68);
            v6 = I32(a3 + 16);
            W64(sp + 128, 1);
            sprite_put(v5 * 4 + s + 132, 0, 0, 1280, 720, v6, 0, 0, 1280, 720, 1);
            spr_set_colour(I32(s + I32(a3 + 68) * 4 + 132), 255, 255, 255, U8(a3 + 15));
            draw_rule_items(g, I32(a3 + 20), I32(a3 + 16), I32(a3 + 12));
            v7 = I32(a3 + 60);
            v8 = I32(a3 + 16);
            v9 = I32(a3 + 12);
            W64(sp + 128, 1031);
            W64(sp + 136, 520);
            W64(sp + 144, 4098);
            W64(sp + 160, 257);
            W64(sp + 152, 2061);
            draw_button_help(v7 * 4 + s + 132, v8 + 2, 1, v9, 255, 255, 255, 5);
            Leave(224);
            return 0;
        }
        L_CE95C:;
        v1 = 0;
        L_CE960:;
        return Leave(224, v1);
        L_CE988:;
        v2 = pad_repeat();
        if (v2 == 32)
        {
            snd_play_auto(0x255AB0, 2, 2, 0, 1);
            v21 = 0x66660000;
            v22 = I32(a3 + 20) + 15;
            goto L_CEC28;
        }
        if (v2 > 32) goto L_CEBF0;
        if (v2 == 16)
        {
            snd_play_auto(0x255AB0, 2, 2, 0, 1);
            v24 = I32(a3 + 20);
            v25 = 0x66660000;
            v26 = v24 + 4;
            goto L_CEC84;
        }
        L_CE9A4:;
        v3 = pad_pressed(0);
        v4 = pad_cancel_mask();
        if ((v3 & v4) == 0)
        {
            v30 = pad_pressed(0);
            if ((v30 & 0x8000) != 0)
            {
                v1 = 0;
                snd_play_auto(0x255A80, 2, 2, 0, 1);
                W32(a3, 1);
                rules_menu_defaults(g + 14837);
                rules_menu_defaults(g + 11941);
                goto L_CE960;
            }
            v31 = pad_pressed(0);
            if ((v31 & 4096) != 0)
            {
                v1 = 0;
                snd_play_auto(0x255B20, 2, 2, 0, 1);
                v32 = g + I32(a3 + 20) + 14816;
                W32(a3, 1);
                W8(v32 + 21, U8(v32 + 21) ^ 1);
                v33 = I32(a3 + 20);
                W8(g + v33 + 11941, U8(g + v33 + 14837));
                goto L_CE960;
            }
            v34 = pad_pressed(0);
            v35 = pad_confirm_mask();
            if ((v34 & v35) == 0) goto L_CE95C;
            v1 = 11;
            snd_play_auto(0x255A80, 2, 2, 0, 1);
            W32(a3, 1);
            goto L_CE960;
        }
        snd_play_auto(0x255AA0, 2, 2, 0, 1);
        W32(a3, 1);
        Leave(224);
        return 12;
        L_CEBF0:;
        if (v2 == 64) goto L_CEC5C;
        if (v2 != 128) goto L_CE9A4;
        snd_play_auto(0x255AB0, 2, 2, 0, 1);
        v21 = 0x66660000;
        v22 = I32(a3 + 20) + 5;
        L_CEC28:;
        W32(a3, 1);
        v23 = (MulHi(v22, v21 | 26215) >> 2) - (v22 >> 31);
        W32(a3 + 20, v22 - v23 * 10);
        goto L_CE9A4;
        L_CEC5C:;
        snd_play_auto(0x255AB0, 2, 2, 0, 1);
        v24 = I32(a3 + 20);
        v25 = 0x66660000;
        v26 = v24 + 6;
        L_CEC84:;
        v27 = v25 | 26215;
        W32(a3, 1);
        v28 = (MulHi(v24, v27) >> 1) - (v24 >> 31);
        v29 = (MulHi(v26, v27) >> 1) - (v26 >> 31);
        W32(a3 + 20, v26 - v29 * 5 + v28 * 5);
        goto L_CE9A4;
    }

    public static void scene10_two_choice(int a1, int a2, int a3, int a4)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int cr1 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0;
        int v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0;
        int v42 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0, v51 = 0, v52 = 0, v53 = 0, v54 = 0, v55 = 0;
        int v56 = 0, v57 = 0, v58 = 0, v59 = 0;
        int sp = Enter(304);
        if (a4 == 1)
        {
            if ((I32(a1 + 9664) & 1) != 0) goto L_CEEE8;
            bgm_request(a1, 2, 0, 0);
            goto L_CEEE8;
        }
        if (a4 <= 1)
        {
            if (a4 != 0) goto L_CEEE4;
            W32(a3 + 28, a4);
            W32(a3 + 56, a4);
            W32(a3 + 52, a4);
            W32(a3 + 48, a4);
            W32(a3 + 44, a4);
            W32(a3 + 40, a4);
            W32(a3 + 36, a4);
            W32(a3 + 32, a4);
            goto L_CEEE8;
        }
        if (a4 == 2) goto L_CEF74;
        if (a4 == 5)
        {
            v5 = I32(a3 + 16);
            W64(sp + 128, 1);
            v6 = I32(a3 + 88);
            sprite_put(a1 + 2568, 0, 0, 1280, 720, v5, 0, 0, 1280, 720, 1);
            v7 = v6 * 4 + 128;
            spr_set_colour(I32(a1 + 2568), 255, 255, 255, U8(a3 + 15));
            v8 = I32(a3 + 16);
            W64(sp + 128, 1);
            sprite_put(a1 + v7 + 4, 56, 112, 192, 16, v8, 88, 288, 192, 16, 1);
            v9 = v6 + 1;
            v10 = 144;
            spr_set_colour(I32(a1 + v7 + 4), 255, 255, 255, U8(a3 + 15));
            v11 = v9 * 4 + a1 + 132;
            v12 = v11;
            do
            {
                v13 = I32(a3 + 16);
                W64(sp + 128, 1);
                sprite_put(v11, v10, 111, 16, 16, v13 + 2, 288, 288, 16, 16, 1);
                v11 = v11 + 4;
                v14 = I32(v12);
                v12 = v12 + 4;
                spr_set_colour(v14, 255, 255, 255, U8(a3 + 15));
                cr1 = Cmp(v10, 216);
                v10 = v10 + 24;
            } while ((cr1 & 2) == 0);
            v15 = I32(a3 + 20);
            v16 = I32(a3 + 16);
            v17 = v9 * 4 + 144;
            W64(sp + 128, 1);
            sprite_put(a1 + v17 + 4, 48, 50, 208, 60, v16, 0, ((v15 >> 31) - (v15 >> 31 ^ v15) >> 31 & -60) + 60, 208, 60, 1);
            v18 = v9 * 4 + 148;
            spr_set_colour(I32(a1 + v17 + 4), 255, 255, 255, U8(a3 + 15));
            v19 = I32(a3 + 16);
            W64(sp + 128, 1);
            sprite_put(a1 + v18 + 4, 288, 56, 80, 20, v19, 416, 0, 80, 20, 1);
            spr_set_colour(I32(a1 + v18 + 4), 255, 255, 255, U8(a3 + 15));
            v20 = I32(a3 + 64);
            v21 = I32(a2 + 14872);
            v22 = I32(a3 + 16);
            v23 = I32(a3 + 12);
            v24 = v9 * 4 + 152;
            W64(sp + 128, (long)v23);
            W64(sp + 136, 255);
            W64(sp + 144, 255);
            W64(sp + 152, 255);
            v25 = draw_number(a1, v20, v21, 368, 56, v22, 1, 3, 5, 32, v23, 255, 255, 255);
            v26 = I32(a3 + 16);
            W64(sp + 128, 1);
            sprite_put(a1 + v24 + 4, 288, 84, 80, 20, v26, 416, 20, 80, 20, 1);
            spr_set_colour(I32(a1 + v24 + 4), 255, 255, 255, U8(a3 + 15));
            v27 = I32(a3 + 64);
            v28 = I32(a2 + 14864);
            v29 = I32(a3 + 16);
            v30 = I32(a3 + 12);
            W64(sp + 128, (long)v30);
            W64(sp + 136, 255);
            W64(sp + 144, 255);
            W64(sp + 152, 255);
            v31 = draw_number(a1, v25 + v27, v28, 368, 84, v29, 1, 3, 5, 32, v30, 255, 255, 255);
            v32 = I32(a3 + 16);
            v33 = v25 + v31;
            v34 = I32(a3 + 20) ^ 1;
            v35 = v9 * 4 + 156;
            v36 = v9 * 4 + 160;
            W64(sp + 128, 1);
            sprite_put(a1 + v35 + 4, 48, 146, 208, 60, v32, 208, ((v34 >> 31) - (v34 >> 31 ^ v34) >> 31 & -60) + 60, 208, 60, 1);
            spr_set_colour(I32(a1 + v35 + 4), 255, 255, 255, U8(a3 + 15));
            v37 = I32(a3 + 16);
            W64(sp + 128, 1);
            sprite_put(a1 + v36 + 4, 288, 152, 80, 20, v37, 416, 0, 80, 20, 1);
            spr_set_colour(I32(a1 + v36 + 4), 255, 255, 255, U8(a3 + 15));
            v38 = I32(a3 + 64);
            v39 = I32(a2 + 14876);
            v40 = I32(a3 + 16);
            v41 = I32(a3 + 12);
            v42 = v9 * 4 + 164;
            W64(sp + 128, (long)v41);
            W64(sp + 136, 255);
            W64(sp + 144, 255);
            W64(sp + 152, 255);
            v43 = draw_number(a1, v33 + v38, v39, 368, 152, v40, 1, 3, 5, 32, v41, 255, 255, 255);
            v44 = I32(a3 + 16);
            W64(sp + 128, 1);
            sprite_put(a1 + v42 + 4, 288, 180, 80, 20, v44, 416, 20, 80, 20, 1);
            spr_set_colour(I32(a1 + v42 + 4), 255, 255, 255, U8(a3 + 15));
            v45 = I32(a3 + 64);
            v46 = I32(a2 + 14868);
            v47 = I32(a3 + 16);
            v48 = I32(a3 + 12);
            W64(sp + 128, (long)v48);
            W64(sp + 136, 255);
            W64(sp + 144, 255);
            W64(sp + 152, 255);
            draw_number(a1, v43 + (v33 + v45), v46, 368, 180, v47, 1, 3, 5, 32, v48, 255, 255, 255);
            if (I32(a3 + 20) != 0)
            {
                v54 = I32(a3 + 60);
                v55 = I32(a3 + 16);
                v56 = I32(a3 + 12);
                W64(sp + 128, 1031);
                W64(sp + 136, 520);
                W64(sp + 144, 257);
                draw_button_help(v54 * 4 + a1 + 132, v55 + 2, 1, v56, 255, 255, 255, 3);
                goto L_CEEE8;
            }
            v49 = I32(a3 + 60);
            v50 = I32(a3 + 16);
            v51 = I32(a3 + 12);
            W64(sp + 128, 1031);
            W64(sp + 136, 520);
            W64(sp + 144, 2068);
            W64(sp + 152, 257);
            draw_button_help(v49 * 4 + a1 + 132, v50 + 2, 1, v51, 255, 255, 255, 4);
        }
        L_CEEE4:;
        L_CEEE8:;
        Leave(304);
        return;
        L_CEF74:;
        v1 = pad_pressed(0);
        if ((v1 & 16) == 0)
        {
            v57 = pad_pressed(0);
            if ((v57 & 64) == 0) goto L_CEFA8;
            if (I32(a3 + 20) == 0)
            {
                snd_play_auto(0x255AB0, 2, 2, 0, 1);
            }
            W32(a3, 1);
            W32(a3 + 20, 1);
            goto L_CEFA8;
        }
        if (I32(a3 + 20) == 1)
        {
            snd_play_auto(0x255AB0, 2, 2, 0, 1);
        }
        W32(a3 + 20, 0);
        W32(a3, 1);
        L_CEFA8:;
        v2 = pad_pressed(0);
        v3 = pad_confirm_mask();
        if ((v2 & v3) != 0)
        {
            snd_play_auto(0x255A80, 2, 2, 0, 1);
            v4 = I32(a3 + 20);
            if (v4 == 0)
            {
                W32(a3, 1);
                goto L_CEEE8;
            }
            if (v4 == 1)
            {
                W32(a3, v4);
                goto L_CEEE8;
            }
        }
        v52 = pad_pressed(0);
        v53 = pad_cancel_mask();
        if ((v52 & v53) == 0)
        {
            if (I32(a3 + 20) != 0) goto L_CEEE4;
            v58 = pad_repeat();
            if (v58 != 128)
            {
                if (v58 != 32)
                {
                    v59 = pad_pressed(0);
                    if ((v59 & 4096) == 0) goto L_CEEE4;
                }
            }
            snd_play_auto(0x255A80, 2, 2, 0, 1);
            W32(a3, 1);
            goto L_CEEE8;
        }
        snd_play_auto(0x255AA0, 2, 2, 0, 1);
        W32(a3, 1);
        goto L_CEEE8;
    }

    public static int scene1_config(int s, int g, int a3, int a4)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0;
        int sp = Enter(208);
        if (a4 == 1)
        {
            W32(0x326660, 0);
            Leave(208);
            return 10;
        }
        if (a4 <= 1)
        {
            if (a4 != 0) goto L_CF848;
            W32(0x326660, a4);
            W32(a3 + 28, a4);
            W32(a3 + 20, a4);
            W32(a3 + 56, a4);
            W32(a3 + 52, a4);
            W32(a3 + 48, a4);
            W32(a3 + 44, a4);
            W32(a3 + 40, a4);
            W32(a3 + 36, a4);
            W32(a3 + 32, a4);
            config_backup(g);
            v1 = 10;
            goto L_CF84C;
        }
        if (a4 == 2) goto L_CF8AC;
        if (a4 == 5)
        {
            draw_config_items(g, I32(a3 + 20), I32(a3 + 12));
            v11 = I32(a3 + 12);
            if (I32(0x326660) == 1) goto L_CF848;
            if (v11 <= 0) goto L_CF848;
            v12 = I32(a3 + 60);
            W64(sp + 128, 4098);
            W64(sp + 136, 2067);
            W64(sp + 144, 520);
            W64(sp + 152, 257);
            draw_button_help(v12 * 4 + s + 132, 103, 1, v11, 255, 255, 255, 4);
            v1 = 0;
            goto L_CF84C;
        }
        L_CF848:;
        v1 = 0;
        L_CF84C:;
        return Leave(208, v1);
        L_CF8AC:;
        W32(0x326660, 0);
        v2 = pad_repeat();
        if (v2 != 16)
        {
            if (v2 == 64)
            {
                snd_play_auto(0x255AB0, 2, 2, 0, 1);
                v17 = 0x66660000;
                v18 = I32(a3 + 20) + 6;
                goto L_CFAD8;
            }
            v3 = I32(a3 + 20);
            if (v3 < 0) goto L_CFA54;
            v4 = 2;
            if (v3 > 1) goto L_CFA48;
        L_CF8E8:;
            v5 = pad_pressed(0);
            if ((v5 & 128) == 0)
            {
                v13 = pad_pressed(0);
                if ((v13 & 32) == 0) goto L_CFB38;
                v14 = I32(a3 + 20);
                v7 = g;
                W32(a3, 1);
                v15 = g + v14 + 14816;
                v16 = U8(v15 + 16);
                if ((v16 & 0xFF) >= v4 - 1) goto L_CF848;
                W8(v15 + 16, v16 + 1);
                goto L_CF930;
            }
            v6 = I32(a3 + 20);
            v7 = g;
            W32(a3, 1);
            v8 = g + v6 + 14816;
            v9 = U8(v8 + 16);
            if (v9 == 0) goto L_CF848;
            W8(v8 + 16, v9 - 1);
        L_CF930:;
            v10 = I32(a3 + 20);
            config_apply(v10, U8(v7 + v10 + 14832));
            v1 = 0;
            goto L_CF84C;
        L_CFA48:;
            v4 = 3;
            if (v3 <= 4) goto L_CF8E8;
        L_CFA54:;
            v4 = 0;
            goto L_CF8E8;
        }
        snd_play_auto(0x255AB0, 2, 2, 0, 1);
        v17 = 0x66660000;
        v18 = I32(a3 + 20) + 4;
        L_CFAD8:;
        v1 = 0;
        W32(a3, 1);
        v19 = (MulHi(v18, v17 | 26215) >> 1) - (v18 >> 31);
        W32(a3 + 20, v18 - v19 * 5);
        goto L_CF84C;
        L_CFB38:;
        v20 = pad_pressed(0);
        v21 = pad_confirm_mask();
        if ((v20 & v21) == 0) goto L_CFBA4;
        snd_play_auto(0x255A80, 2, 2, 0, 1);
        W32(a3, 1);
        W32(0x326660, 1);
        v22 = config_changed(g);
        if ((v22 & 0xFF) == 0) goto L_CFC08;
        L_CFB9C:;
        v1 = 28;
        goto L_CF84C;
        L_CFBA4:;
        v23 = pad_pressed(0);
        v24 = pad_cancel_mask();
        if ((v23 & v24) == 0)
        {
            v26 = pad_pressed(0);
            if ((v26 & 0x8000) != 0)
            {
                W32(a3, 1);
                config_clear(g + 14832);
                config_apply_all(g);
                v1 = 0;
                goto L_CF84C;
            }
            v27 = pad_pressed(0);
            if ((v27 & 4096) == 0) goto L_CF848;
            W32(a3, 1);
            W8(g + 14836, 2);
            W8(g + 14834, 2);
            W8(g + 14835, 2);
            config_apply_all(g);
            v1 = 0;
            goto L_CF84C;
        }
        snd_play_auto(0x255AA0, 2, 2, 0, 1);
        W32(0x326660, 1);
        W32(a3, 1);
        v25 = config_changed(g);
        if ((v25 & 0xFF) != 0) goto L_CFB9C;
        L_CFC08:;
        v1 = 29;
        goto L_CF84C;
    }

    public static int scene0_title(int s, int g, int a3, int a4)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v19 = 0, v20 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0;
        int v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0, v43 = 0, v44 = 0;
        int v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0, v51 = 0, v52 = 0;
        long v18 = 0, v21 = 0;
        int sp = Enter(240);
        if ((uint)a4 <= 5U)
        {
            switch (a4)
            {
                case 0:
                    v6 = s + 10288;
                    W32(a3 + 28, 0);
                    W32(a3 + 20, 1);
                    W32(a3 + 56, 0);
                    W32(a3 + 52, 0);
                    W32(a3 + 48, 0);
                    W32(a3 + 44, 0);
                    W32(a3 + 40, 0);
                    W32(a3 + 36, 0);
                    W32(a3 + 32, 0);
                    W32(v6 + 8, 1024);
                    W32(v6 + 16, 4096);
                    W32(v6 + 24, 2048);
                    W32(v6 + 28, 16384);
                    W32(v6 + 32, 8192);
                    W32(v6 + 36, 0xB8F47C);
                    W32(v6 + 12, 16384);
                    W32(v6 + 20, 16384);
                    ui_title_anim_start(v6);
                    v2 = 10;
                    goto L_CFD84;
                case 1:
                    goto L_D0290;
                case 2:
                    goto L_D01D8;
                case 3:
                    goto L_CFD10;
                case 4:
                    voice_stop();
                    v1 = 0x326634;
                    goto L_CFD14;
                case 5:
                    goto L_CFEDC;
            }
            Leave(240); return 0;
        }
        L_CFD10:;
        v1 = 0x326634;
        L_CFD14:;
        if (I32(v1 + 48) != 0)
        {
            v3 = title_blink_counter();
            v4 = title_half_timer();
            v5 = Div(v3 * 255, v4) & 0xFF;
            spr_set_alpha(I32(I32(v1 + 52)), v5);
            spr_set_alpha(I32(I32(v1 + 52) + 4), v5);
            spr_set_alpha(I32(I32(v1 + 52) + 8), v5);
            Leave(240);
            return 0;
        }
        spr_hide(I32(I32(v1 + 52)));
        spr_hide(I32(I32(v1 + 52) + 4));
        spr_hide(I32(I32(v1 + 52) + 8));
        spr_hide(I32(I32(v1 + 52) + 12));
        spr_hide(I32(I32(v1 + 52) + 16));
        spr_hide(I32(I32(v1 + 52) + 20));
        v2 = 0;
        L_CFD84:;
        return Leave(240, v2);
        L_CFEDC:;
        v7 = I32(a3 + 84);
        printf(0x255B60, I32(a3 + 12), I32(a3 + 16));
        v8 = I32(a3 + 16);
        W64(sp + 128, 1);
        sprite_put(s + 2564, 0, 0, 1280, 720, v8 - 1, 0, 0, 1280, 720, 1);
        spr_set_colour(I32(s + 2564), 255, 255, 255, U8(a3 + 15));
        v1 = 0x326634;
        spr_set_alpha(I32(I32(0x326668)), U8(a3 + 15));
        spr_set_alpha(I32(I32(0x326668) + 4), U8(a3 + 15));
        spr_set_alpha(I32(I32(0x326668) + 8), U8(a3 + 15));
        spr_set_alpha(I32(I32(0x326668) + 12), U8(a3 + 15));
        spr_set_alpha(I32(I32(0x326668) + 16), U8(a3 + 15));
        spr_set_alpha(I32(I32(0x326668) + 20), U8(a3 + 15));
        v9 = I32(a3 + 20);
        if (v9 == 1)
        {
            spr_show(I32(I32(v1 + 52)));
            spr_hide(I32(I32(v1 + 52) + 4));
            spr_hide(I32(I32(v1 + 52) + 8));
            v9 = I32(a3 + 20);
        }
        if (v9 == 3)
        {
            spr_hide(I32(I32(v1 + 52)));
            spr_hide(I32(I32(v1 + 52) + 4));
            spr_show(I32(I32(v1 + 52) + 8));
            v9 = I32(a3 + 20);
        }
        if (v9 == 2)
        {
            spr_hide(I32(I32(v1 + 52)));
            spr_show(I32(I32(v1 + 52) + 4));
            spr_hide(I32(I32(v1 + 52) + 8));
        }
        v10 = v7 * 4;
        v11 = v10 + 128;
        spr_show(I32(I32(v1 + 52) + 12));
        spr_show(I32(I32(v1 + 52) + 16));
        spr_show(I32(I32(v1 + 52) + 20));
        v12 = I32(a3 + 16);
        W64(sp + 128, 0);
        sprite_put(s + v11 + 4, 12, 280, 108, 12, v12 + 4, 152, 120, 108, 12, 0);
        spr_set_colour(I32(s + v11 + 4), 255, 255, 255, U8(a3 + 15));
        v13 = U8(g + 14829);
        if (v13 == 100)
        {
            v41 = v10 + 132;
            v42 = I32(a3 + 16);
            W64(sp + 128, 1);
            sprite_put(s + v41 + 4, 300, 228, 100, 20, v42, 260, 256, 100, 20, 1);
            v43 = v10 + 136;
            spr_set_colour(I32(s + v41 + 4), 255, 255, 255, U8(a3 + 15));
            v44 = I32(a3 + 16);
            W64(sp + 128, 1);
            sprite_put(s + v43 + 4, 444, 228, 16, 16, v44, 280, 476, 16, 16, 1);
            spr_set_colour(I32(s + v43 + 4), 255, 255, 255, U8(a3 + 15));
            v45 = I32(a3 + 64);
            v46 = I32(a3 + 16);
            v47 = I32(a3 + 12);
            v48 = U8(g + 14829);
            W64(sp + 128, (long)v47);
            W64(sp + 144, 255);
            W64(sp + 152, 24);
            W64(sp + 136, 255);
            draw_number(s, v45, v48, 428, 226, v46, 1, 3, 3, 0, v47, 255, 255, 24);
            goto L_D017C;
        }
        if (v13 == 0)
        {
            sprite_show(v10 + s + 136, 0);
            v16 = s;
            v17 = U8(g + 14829);
            v19 = I32(a3 + 64);
            v18 = (long)I32(a3 + 12);
            v20 = I32(a3 + 16);
            v21 = 255;
            v22 = 428;
            v23 = 226;
            v24 = 0;
            v25 = 3;
            v26 = 3;
            v27 = 0;
            goto L_D0168;
        }
        v14 = I32(a3 + 16);
        v15 = v7 * 4 + 132;
        W64(sp + 128, 1);
        sprite_put(s + v15 + 4, 300, 228, 100, 20, v14, 260, 256, 100, 20, 1);
        spr_set_colour(I32(s + v15 + 4), 255, 255, 255, U8(a3 + 15));
        v16 = s;
        v17 = U8(g + 14829);
        v18 = (long)I32(a3 + 12);
        v19 = I32(a3 + 64);
        v20 = I32(a3 + 16);
        v21 = 255;
        v22 = 428;
        v23 = 226;
        v24 = 1;
        v25 = 3;
        v26 = 2;
        v27 = 1;
        L_D0168:;
        W64(sp + 128, v18);
        W64(sp + 152, v21);
        W64(sp + 136, v21);
        W64(sp + 144, v21);
        draw_number(v16, v19, v17, v22, v23, v20, v24, v25, v26, v27, (int)v18, (int)v21, (int)v21, (int)v21);
        L_D017C:;
        draw_button_help(I32(a3 + 60) * 4 + s + 132, I32(a3 + 16) + 2, 0, 0, 0, 0, 0, 0);
        goto L_CFD14;
        L_D01D8:;
        v28 = pad_repeat();
        v1 = 0x326634;
        W32(0x326664, 1);
        if (v28 == 16) goto L_D03F0;
        if (v28 == 64) goto L_D0608;
        L_D01FC:;
        v29 = s + 10288;
        v30 = I32(v29);
        if (v30 <= 0)
        {
            v50 = pad_pressed(0);
            v51 = I32(v29 + 4);
            if (I32(v29 + v51 * 4 + 8) != v50)
            {
                v52 = pad_pressed(0);
                if (v52 == 0) goto L_D0218;
                ui_title_anim_start(v29);
                goto L_D0218;
            }
            W32(v29 + 4, v51 + 1);
            W32(v29, 1);
            goto L_D0218;
        }
        W32(v29, v30 - 1);
        L_D0218:;
        v31 = pad_pressed(0);
        v32 = pad_confirm_mask();
        if ((v31 & v32) == 0) goto L_CFD14;
        snd_play_auto(0x255A80, 2, 2, 0, 1);
        v2 = 18;
        W32(a3, 1);
        W32(v1 + 48, 0);
        v33 = I32(a3 + 20);
        if (v33 == 2) goto L_CFD84;
        if (v33 == 3)
        {
            v2 = 13;
            W32(v1 + 48, 0);
            goto L_CFD84;
        }
        v2 = 16;
        if (v33 != 1) goto L_CFD14;
        goto L_CFD84;
        L_D0290:;
        W32(0x326664, 1);
        save_counts_clear(g + 14880);
        v34 = I32(s + 10328);
        if (v34 < 1) goto L_D03E8;
        if (v34 <= 2) goto L_D0388;
        if (v34 > 5) goto L_D03E8;
        v35 = 9100050;
        if ((uint)U8(g + 14829) <= 9U)
        {
            v35 = 9100000;
        }
        v36 = s;
        ui_set_phase(s, 0);
        L_D02F4:;
        voice_play(v35, 0);
        L_D0300:;
        v2 = 10;
        if ((I32(s + 9664) & 1) != 0) goto L_CFD84;
        bgm_request(v36, 99, 1, 0);
        v2 = 10;
        goto L_CFD84;
        L_D0388:;
        v37 = rand();
        v38 = v37 / 9;
        v39 = (v37 - v38 * 9) * 10000 + 11310;
        L_D03BC:;
        v36 = s;
        ui_set_phase(s, 0);
        if (v39 == 0) goto L_D0300;
        v35 = v39;
        goto L_D02F4;
        L_D03E8:;
        v39 = 0;
        goto L_D03BC;
        L_D03F0:;
        snd_play_auto(0x255AB0, 2, 2, 0, 1);
        v40 = I32(a3 + 20);
        if (v40 == 1) goto L_D0680;
        if (v40 == 2) goto L_D0638;
        L_D0420:;
        W32(a3 + 20, 2);
        L_D0428:;
        W32(a3, 1);
        goto L_D01FC;
        L_D0608:;
        snd_play_auto(0x255AB0, 2, 2, 0, 1);
        v49 = I32(a3 + 20);
        if (v49 == 1) goto L_D0420;
        if (v49 == 2) goto L_D0680;
        L_D0638:;
        W32(a3 + 20, 1);
        goto L_D0428;
        L_D0680:;
        W32(a3 + 20, 3);
        goto L_D0428;
    }

    public static int config_window_step(int s, int g, int a3)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0;
        int v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0;
        if ((uint)a3 <= 5U)
        {
            switch (a3)
            {
                case 0:
                    W32(s + 10448, 0);
                    v2 = 10;
                    W32(s + 7080, 1);
                    W32(s + 7084, 5);
                    goto L_D072C;
                case 1:
                    goto L_D0714;
                case 2:
                    goto L_D07BC;
                case 3:
                    v5 = I32(s + 7080);
                    if (v5 == 4)
                    {
                        v15 = I32(s + 7084);
                        if (v15 != 0) goto L_D090C;
                        v2 = 0;
                        W32(s + 7084, v15);
                        W32(s + 7080, 5);
                        goto L_D072C;
                    }
                    v2 = 10;
                    if (v5 != 5) goto L_D0728;
                    goto L_D072C;
                case 4:
                    goto L_D0728;
                case 5:
                    v3 = I32(s + 7080);
                    if (v3 == 2) goto L_D08AC;
                    if (v3 <= 2) goto L_D0864;
                    if (v3 == 3) goto L_D08AC;
                    if (v3 != 4) goto L_D0728;
                    v4 = I32(s + 7084);
                    goto L_D0874;
            }
            return 0;
        L_D0714:;
            v1 = I32(s + 7080);
            if (v1 == 1) goto L_D08E8;
            if (v1 == 2)
            {
                v2 = 10;
                W32(s + 7084, 0);
                W32(s + 7080, 3);
                goto L_D072C;
            }
        }
        L_D0728:;
        v2 = 0;
        L_D072C:;
        return v2;
        L_D07BC:;
        v6 = s + 10448;
        v7 = pad_repeat();
        if (v7 == 16) goto L_D0978;
        if (v7 == 64)
        {
            snd_play_auto(0x255AB0, 2, 2, 0, 1);
            v20 = 0x66660000;
            v21 = I32(v6) + 6;
            goto L_D09A0;
        }
        v8 = I32(v6);
        if (v8 >= 0)
        {
            v9 = 2;
            if (v8 <= 1) goto L_D0800;
            v9 = 3;
            if (v8 <= 4) goto L_D0800;
        }
        v9 = 0;
        L_D0800:;
        v10 = pad_pressed(0);
        if ((v10 & 128) == 0)
        {
            v17 = pad_pressed(0);
            if ((v17 & 32) == 0) goto L_D09F8;
            v11 = g;
            v18 = g + I32(v6) + 14816;
            v19 = U8(v18 + 16);
            if ((v19 & 0xFF) >= v9 - 1) goto L_D0728;
            W8(v18 + 16, v19 + 1);
            goto L_D0840;
        }
        v11 = g;
        v12 = g + I32(v6) + 14816;
        v13 = U8(v12 + 16);
        if (v13 == 0) goto L_D0728;
        W8(v12 + 16, v13 - 1);
        L_D0840:;
        v14 = I32(v6);
        config_apply(v14, U8(v11 + v14 + 14832));
        v2 = 0;
        goto L_D072C;
        L_D0864:;
        if (v3 != 1) goto L_D0728;
        v4 = 5 - I32(s + 7084);
        L_D0874:;
        draw_config_window(s, g, 100, v4 * 51);
        v2 = 0;
        goto L_D072C;
        L_D08AC:;
        draw_config_window(s, g, 100, 255);
        v2 = 0;
        goto L_D072C;
        L_D08E8:;
        v15 = I32(s + 7084);
        if (v15 == 0)
        {
            v2 = 0;
            W32(s + 7084, 30);
            W32(s + 7080, 2);
            goto L_D072C;
        }
        L_D090C:;
        v16 = v15 - 1;
        W32(s + 7084, v16);
        if (v16 >= 0) goto L_D0728;
        v2 = 0;
        W32(s + 7084, 0);
        goto L_D072C;
        L_D0978:;
        snd_play_auto(0x255AB0, 2, 2, 0, 1);
        v20 = 0x66660000;
        v21 = I32(v6) + 4;
        L_D09A0:;
        v2 = 0;
        v22 = (MulHi(v21, v20 | 26215) >> 1) - (v21 >> 31);
        W32(v6, v21 - v22 * 5);
        goto L_D072C;
        L_D09F8:;
        v23 = pad_pressed(0);
        v24 = pad_confirm_mask();
        if ((v23 & v24) == 0)
        {
            v30 = pad_pressed(0);
            v31 = pad_cancel_mask();
            if ((v30 & v31) != 0)
            {
                v25 = 0x255AA0;
                v26 = 2;
                v27 = 2;
                v28 = 0;
                v29 = 1;
                goto L_D0A30;
            }
            v32 = pad_pressed(0);
            if ((v32 & 0x8000) != 0)
            {
                config_clear(g + 14832);
                config_apply_all(g);
                v2 = 0;
                goto L_D072C;
            }
            v33 = pad_pressed(0);
            if ((v33 & 4096) == 0) goto L_D0728;
            W8(g + 14836, 2);
            W8(g + 14834, 2);
            W8(g + 14835, 2);
            config_apply_all(g);
            v2 = 0;
            goto L_D072C;
        }
        v25 = 0x255A80;
        v26 = 2;
        v27 = 2;
        v28 = 0;
        v29 = 1;
        L_D0A30:;
        snd_play_auto(v25, v26, v27, v28, v29);
        v2 = 12;
        W32(s + 7084, 5);
        W32(s + 7080, 4);
        goto L_D072C;
    }

    public static void spritelist_create_hud(int a1)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, cr1 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, cr2 = 0;
        v1 = 0;
        v2 = I32(a1 + 104);
        v3 = I32(a1 + 108);
        v4 = I32(0x326638);
        do
        {
            v5 = spr_create(v2, 120, 0, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 255, 255, 255, 255);
            v6 = v1 + v4;
            cr1 = Cmp(v1, 36);
            v1 = v1 + 4;
            W32(v6, v5);
        } while ((cr1 & 2) == 0);
        v7 = v4 + 40;
        v8 = 10;
        do
        {
            v9 = spr_create(v3, 120, 0, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 255, 255, 255, 255);
            v10 = v7;
            cr2 = Cmp(v8, 63);
            v7 = v7 + 4;
            v8 = v8 + 1;
            W32(v10, v9);
        } while ((cr2 & 2) == 0);
        W32(0x32663C, 64);
        W32(0x326654, 1);
    }

    public static void spritelist_create_select(int a1)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, cr1 = 0;
        v1 = I32(a1 + 100);
        v2 = 0;
        v3 = I32(0x326640);
        do
        {
            v4 = spr_create(v1, 120, 0, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 255, 255, 255, 255);
            v5 = v2 + v3;
            cr1 = Cmp(v2, 4);
            v2 = v2 + 4;
            W32(v5, v4);
        } while ((cr1 & 2) == 0);
        W32(3303000, 2);
        W32(0x32665C, 1);
    }

    public static void spritelist_create_rules(int a1)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, cr1 = 0;
        v1 = I32(a1 + 24);
        v2 = 0;
        v3 = I32(3302980);
        do
        {
            v4 = spr_create(v1, 120, 0, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 255, 255, 255, 255);
            v5 = v2 + v3;
            cr1 = Cmp(v2, 116);
            v2 = v2 + 4;
            W32(v5, v4);
        } while ((cr1 & 2) == 0);
        W32(0x326648, 30);
    }

    public static void spritelist_create_config(int a1)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, cr1 = 0;
        v1 = I32(a1 + 16);
        v2 = I32(0x32664C);
        v3 = spr_create(v1, 90, 0, 1, 1, 0, 0, 1280, 720, 0, 0, 1280, 720, 255, 255, 255, 255);
        v4 = 1;
        v5 = v2 + 4;
        W32(v2, v3);
        do
        {
            v6 = spr_create(v1, 85, 0, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 255, 255, 255, 255);
            v7 = v5;
            cr1 = Cmp(v4, 13);
            v5 = v5 + 4;
            v4 = v4 + 1;
            W32(v7, v6);
        } while ((cr1 & 2) == 0);
        W32(0x326650, 14);
    }

    public static void workarea_free()
    {
        int v1 = 0;
        v1 = I32(3303020);
        if (v1 != 0)
        {
            mem_free(v1);
            W32(3303020, 0);
        }
    }

    public static void loadlist_free()
    {
        mem_free(I32(0x326634));
        W32(0x326634, 0);
    }

    public static void workarea_alloc()
    {
        int v1 = 0;
        if (I32(3303020) != 0)
        {
            return;
        }
        v1 = mem_alloc(504);
        W32(0x326638, v1 + 208);
        W32(0x326668, v1);
        W32(0x32664C, v1 + 24);
        W32(3302980, v1 + 80);
        W32(0x326640, v1 + 200);
        W32(3303020, v1);
    }

    public static void loadlist_alloc()
    {
        int v1 = 0;
        v1 = mem_alloc(796);
        W32(0x326634, v1);
    }

    public static void se_unload_all()
    {
        int v1 = 0;
        v1 = I32(0x326668);
        snd_unload(0x255A80, 3);
        snd_unload(0x255AA0, 3);
        snd_unload(0x255AB0, 3);
        snd_unload(0x255B20, 3);
        snd_unload(0x255B80, 3);
        snd_unload(0x255A50, 3);
        snd_unload(0x255AC0, 3);
        snd_unload(0x255B40, 3);
        spr_delete(I32(v1));
        spr_delete(I32(v1 + 4));
        spr_delete(I32(v1 + 8));
        spr_delete(I32(v1 + 12));
        spr_delete(I32(v1 + 16));
        spr_delete(I32(v1 + 20));
        W32(0x326664, 0);
    }

    public static void se_load_all(int a1)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0;
        ui_set_phase(a1, 0);
        audio_state_clear(a1);
        v1 = I32(a1 + 92);
        v2 = I32(0x326668);
        v3 = spr_create(v1, 128, 0, 1, 1, 755, 85, 370, 93, 0, 720, 370, 93, 255, 255, 255, 255);
        W32(v2, v3);
        v4 = spr_create(v1, 128, 0, 1, 1, 755, 200, 370, 93, 0, 813, 370, 93, 255, 255, 255, 255);
        W32(v2 + 4, v4);
        v5 = spr_create(v1, 128, 0, 1, 1, 755, 315, 370, 93, 0, 906, 370, 93, 255, 255, 255, 255);
        W32(v2 + 8, v5);
        v6 = spr_create(v1, 129, 0, 1, 1, 755, 85, 370, 93, 370, 720, 370, 93, 255, 255, 255, 255);
        W32(v2 + 12, v6);
        v7 = spr_create(v1, 129, 0, 1, 1, 755, 200, 370, 93, 370, 813, 370, 93, 255, 255, 255, 255);
        W32(v2 + 16, v7);
        v8 = spr_create(v1, 129, 0, 1, 1, 755, 315, 370, 93, 370, 906, 370, 93, 255, 255, 255, 255);
        W32(v2 + 20, v8);
        snd_preload(0x255A80, 3);
        snd_preload(0x255AA0, 3);
        snd_preload(0x255AB0, 3);
        snd_preload(0x255B20, 3);
        snd_preload(0x255B80, 3);
        snd_preload(0x255A50, 3);
        snd_preload(0x255AC0, 3);
        snd_preload(0x255B40, 3);
        W32(0x326664, 0);
    }

    public static void texset_sprites_build(int s, int a2, int a3)
    {
        int cr1 = 0, v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, cr2 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0;
        int v13 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, cr3 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, cr4 = 0;
        int v25 = 0, v26 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, cr5 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0;
        int cr6 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0;
        int v51 = 0, v52 = 0, v53 = 0, v54 = 0, cr7 = 0, v55 = 0, v56 = 0, cr8 = 0, v57 = 0, v58 = 0, v59 = 0, v60 = 0, cr9 = 0, v61 = 0;
        int v62 = 0, cr10 = 0, v63 = 0, v64 = 0, v65 = 0, v66 = 0, cr11 = 0, v67 = 0, v68 = 0, v69 = 0, v70 = 0, v71 = 0, v72 = 0, v73 = 0;
        int v74 = 0, v75 = 0, v76 = 0, v77 = 0, v78 = 0, v79 = 0, v80 = 0, v81 = 0, v82 = 0, v83 = 0, v84 = 0, v85 = 0, v86 = 0, cr12 = 0;
        int v87 = 0, v88 = 0, v89 = 0, v90 = 0, v91 = 0, cr13 = 0, v92 = 0, v93 = 0, v94 = 0, cr14 = 0, v95 = 0, v96 = 0, v97 = 0, v98 = 0;
        int cr15 = 0, v99 = 0, v100 = 0, v101 = 0, v102 = 0, v103 = 0, v104 = 0, v105 = 0, v106 = 0, v107 = 0, v108 = 0, v109 = 0, v110 = 0, v111 = 0;
        int v112 = 0, v113 = 0, cr16 = 0, v114 = 0, v115 = 0, v116 = 0, v117 = 0, v118 = 0, v119 = 0, cr17 = 0, v120 = 0, v121 = 0, v122 = 0, v123 = 0;
        int v124 = 0, cr18 = 0, v125 = 0, v126 = 0, v127 = 0, cr19 = 0, v128 = 0, v129 = 0, cr20 = 0, v130 = 0, v131 = 0, v132 = 0, v133 = 0, v134 = 0;
        int v135 = 0, v136 = 0, v137 = 0, v138 = 0, v139 = 0, v140 = 0, v141 = 0, v142 = 0, v143 = 0, v144 = 0, v145 = 0, v146 = 0, v147 = 0, v148 = 0;
        int v149 = 0, v150 = 0, v151 = 0, cr21 = 0, v152 = 0, v153 = 0, v154 = 0, v155 = 0, v156 = 0, v157 = 0, v158 = 0, v159 = 0, v160 = 0;
        if (a2 == 0) goto L_D1564;
        cr1 = Cmp(a2, 1);
        if (a2 == 1)
        {
            v1 = fn_sprite_load_if;
            goto L_D156C;
        }
        L_D14FC:;
        return;
        L_D1564:;
        v1 = fn_sprite_delete2;
        cr1 = Cmp(a2, 1);
        L_D156C:;
        if ((a3 & 1) != 0)
        {
            v9 = v1;
            v10 = 1;
            v11 = CallPtr(I32(v1), s + 2536, I32(s + 24), 10, 1);
            if ((v11 & 0xFF) != 0)
            {
                v10 = 0;
            }
            v12 = CallPtr(I32(v9), s + 2540, I32(s + 24), 10, 1);
            if ((v12 & 0xFF) == 0)
            {
                v10 = v10 + 1;
            }
            v13 = CallPtr(I32(v9), s + 2544, I32(s), 10, 1);
            if ((v13 & 0xFF) == 0)
            {
                v10 = v10 + 1;
            }
            v14 = CallPtr(I32(v9), s + 2548, I32(s + 4), 10, 1);
            if ((v14 & 0xFF) == 0)
            {
                v10 = v10 + 1;
            }
            v15 = 189;
            v16 = s + 1144;
            v17 = s + 888;
            goto L_D17EC;
        }
        L_D157C:;
        if ((a3 & 2) != 0)
        {
            v45 = v1;
            v46 = 1;
            v47 = CallPtr(I32(v1), s + 2552, I32(s + 112), 10, 1);
            if ((v47 & 0xFF) != 0)
            {
                v46 = 0;
            }
            v48 = CallPtr(I32(v45), s + 2556, I32(s + 112), 10, 1);
            if ((v48 & 0xFF) == 0)
            {
                v46 = v46 + 1;
            }
            v49 = CallPtr(I32(v45), s + 2564, I32(s + 92), 10, 1);
            if ((v49 & 0xFF) == 0)
            {
                v46 = v46 + 1;
            }
            v50 = CallPtr(I32(v45), s + 2568, I32(s + 96), 10, 1);
            if ((v50 & 0xFF) == 0)
            {
                v46 = v46 + 1;
            }
            v51 = CallPtr(I32(v45), s + 2572, I32(s + 100), 10, 1);
            if ((v51 & 0xFF) == 0)
            {
                v46 = v46 + 1;
            }
            v52 = 496;
            v53 = s + 2116;
            do
            {
                v54 = CallPtr(I32(v45), v53, I32(s + 104), 14, 1);
                if ((v54 & 0xFF) == 0)
                {
                    v46 = v46 + 1;
                }
                cr7 = Cmp(v52, 500);
                v53 = v53 + 4;
                v52 = v52 + 1;
            } while ((cr7 & 2) == 0);
            v55 = 558;
            v56 = s + 2364;
            goto L_D1DB4;
        }
        L_D1588:;
        if ((a3 & 4) != 0)
        {
            v2 = v1;
            v3 = 1;
            v4 = CallPtr(I32(v1), s + 2532, I32(s + 80), 10, 1);
            if ((v4 & 0xFF) != 0)
            {
                v3 = 0;
            }
            v5 = CallPtr(I32(v2), s + 2576, I32(s + 84), 10, 1);
            if ((v5 & 0xFF) == 0)
            {
                v3 = v3 + 1;
            }
            v6 = 0;
            v7 = s + 132;
            goto L_D1654;
        }
        if ((cr1 & 2) == 0) goto L_D14FC;
        L_D1598:;
        sprites_load_setup(s, a3);
        goto L_D14FC;
        L_D1640:;
        v3 = v3 + 1;
        L_D1644:;
        cr2 = Cmp(v6, 17);
        v7 = v7 + 4;
        v6 = v6 + 1;
        if ((cr2 & 2) != 0)
        {
            v91 = s + 204;
            goto L_D2268;
        }
        L_D1654:;
        v8 = CallPtr(I32(v2), v7, I32(s + 88), 50, 1);
        if ((v8 & 0xFF) == 0) goto L_D1640;
        goto L_D1644;
        L_D179C:;
        v10 = v10 + 1;
        v18 = CallPtr(I32(v9), v16, I32(s + 108), 20, 1);
        if ((v18 & 0xFF) != 0) goto L_D1858;
        L_D17D4:;
        v10 = v10 + 1;
        L_D17D8:;
        cr3 = Cmp(v15, 252);
        v17 = v17 + 4;
        v16 = v16 + 4;
        v15 = v15 + 1;
        if ((cr3 & 2) != 0)
        {
            v21 = 354;
            v22 = s + 1744;
            v23 = s + 1548;
            goto L_D18C0;
        }
        L_D17EC:;
        v19 = CallPtr(I32(v9), v17, I32(s + 108), 20, 1);
        if ((v19 & 0xFF) == 0) goto L_D179C;
        v20 = CallPtr(I32(v9), v16, I32(s + 108), 20, 1);
        if ((v20 & 0xFF) == 0) goto L_D17D4;
        L_D1858:;
        goto L_D17D8;
        L_D1870:;
        v10 = v10 + 1;
        v24 = CallPtr(I32(v9), v22, I32(s + 20), 20, 1);
        if ((v24 & 0xFF) != 0) goto L_D192C;
        L_D18A8:;
        v10 = v10 + 1;
        L_D18AC:;
        cr4 = Cmp(v21, 402);
        v23 = v23 + 4;
        v22 = v22 + 4;
        v21 = v21 + 1;
        if ((cr4 & 2) != 0)
        {
            v27 = CallPtr(I32(v9), s + 1940, I32(s + 24), 100, 1);
            if ((v27 & 0xFF) == 0)
            {
                v10 = v10 + 1;
            }
            v28 = CallPtr(I32(v9), s + 1984, I32(s + 24), 100, 1);
            if ((v28 & 0xFF) == 0)
            {
                v10 = v10 + 1;
            }
            v29 = 453;
            v30 = s + 1988;
            v31 = s + 1944;
            goto L_D1A0C;
        }
        L_D18C0:;
        v25 = CallPtr(I32(v9), v23, I32(s + 20), 20, 1);
        if ((v25 & 0xFF) == 0) goto L_D1870;
        v26 = CallPtr(I32(v9), v22, I32(s + 20), 20, 1);
        if ((v26 & 0xFF) == 0) goto L_D18A8;
        L_D192C:;
        goto L_D18AC;
        L_D19BC:;
        v10 = v10 + 1;
        L_D19C0:;
        v32 = CallPtr(I32(v9), v30, I32(s + 20), 101, 1);
        if ((v32 & 0xFF) == 0)
        {
            v10 = v10 + 1;
        }
        cr5 = Cmp(v29, 462);
        v31 = v31 + 4;
        v30 = v30 + 4;
        v29 = v29 + 1;
        if ((cr5 & 2) != 0)
        {
            v34 = 474;
            v35 = s + 2072;
            v36 = s + 2028;
            goto L_D1AB0;
        }
        L_D1A0C:;
        v33 = CallPtr(I32(v9), v31, I32(s + 20), 101, 1);
        if ((v33 & 0xFF) == 0) goto L_D19BC;
        goto L_D19C0;
        L_D1A60:;
        v10 = v10 + 1;
        L_D1A64:;
        v37 = CallPtr(I32(v9), v35, I32(s + 24), 14, 1);
        if ((v37 & 0xFF) == 0)
        {
            v10 = v10 + 1;
        }
        cr6 = Cmp(v34, 484);
        v36 = v36 + 4;
        v35 = v35 + 4;
        v34 = v34 + 1;
        if ((cr6 & 2) != 0) goto L_D1AF4;
        L_D1AB0:;
        v38 = CallPtr(I32(v9), v36, I32(s + 24), 14, 1);
        if ((v38 & 0xFF) == 0) goto L_D1A60;
        goto L_D1A64;
        L_D1AF4:;
        v39 = CallPtr(I32(v9), s + 2496, I32(s + 20), 14, 1);
        if ((v39 & 0xFF) == 0)
        {
            v10 = v10 + 1;
        }
        v40 = CallPtr(I32(v9), s + 2500, I32(s + 108), 10, 1);
        if ((v40 & 0xFF) == 0)
        {
            v10 = v10 + 1;
        }
        v41 = CallPtr(I32(v9), s + 2504, I32(s + 108), 10, 1);
        if ((v41 & 0xFF) == 0)
        {
            v10 = v10 + 1;
        }
        v42 = obj_find(0x255B90);
        v43 = obj_get_work(v42);
        if ((cr1 & 2) != 0)
        {
            spritelist_create_config(v43 + 15836);
            v157 = obj_find(0x255B90);
            v158 = obj_get_work(v157);
            spritelist_create_rules(v158 + 15836);
            goto L_D1BFC;
        }
        if (a2 != 0)
        {
            v155 = obj_find(0x255B90);
            obj_get_work(v155);
            goto L_D1BFC;
        }
        spritelist_delete_config();
        v44 = obj_find(0x255B90);
        obj_get_work(v44);
        spritelist_delete_rules();
        L_D1BFC:;
        if (v10 == 0) goto L_D157C;
        L_D1C04:;
        goto L_D14FC;
        L_D1DA0:;
        v46 = v46 + 1;
        L_D1DA4:;
        cr8 = Cmp(v55, 571);
        v56 = v56 + 4;
        v55 = v55 + 1;
        if ((cr8 & 2) != 0)
        {
            v58 = 615;
            v59 = s + 2592;
            do
            {
                v60 = CallPtr(I32(v45), v59, I32(s + 120), 0, 1);
                if ((v60 & 0xFF) == 0)
                {
                    v46 = v46 + 1;
                }
                cr9 = Cmp(v58, 617);
                v59 = v59 + 4;
                v58 = v58 + 1;
            } while ((cr9 & 2) == 0);
            v61 = 618;
            v62 = s + 2604;
            goto L_D1E68;
        }
        L_D1DB4:;
        v57 = CallPtr(I32(v45), v56, I32(s + 108), 14, 1);
        if ((v57 & 0xFF) == 0) goto L_D1DA0;
        goto L_D1DA4;
        L_D1E54:;
        v46 = v46 + 1;
        L_D1E58:;
        cr10 = Cmp(v61, 629);
        v62 = v62 + 4;
        v61 = v61 + 1;
        if ((cr10 & 2) != 0)
        {
            v64 = 630;
            v65 = s + 2652;
            do
            {
                v66 = CallPtr(I32(v45), v65, I32(s + 128), 0, 1);
                if ((v66 & 0xFF) == 0)
                {
                    v46 = v46 + 1;
                }
                cr11 = Cmp(v64, 631);
                v65 = v65 + 4;
                v64 = v64 + 1;
            } while ((cr11 & 2) == 0);
            v67 = 502;
            v68 = s + 2960;
            v69 = s + 2932;
            v70 = s + 2336;
            v71 = s + 2308;
            v72 = s + 2280;
            v73 = s + 2252;
            v74 = s + 2224;
            v75 = s + 2196;
            v76 = s + 2168;
            v77 = s + 2140;
            goto L_D215C;
        }
        L_D1E68:;
        v63 = CallPtr(I32(v45), v62, I32(s + 124), 0, 1);
        if ((v63 & 0xFF) == 0) goto L_D1E54;
        goto L_D1E58;
        L_D1F2C:;
        v46 = v46 + 1;
        L_D1F30:;
        v78 = CallPtr(I32(v45), v76, I32(s + 32), 30, 1);
        if ((v78 & 0xFF) == 0)
        {
            v46 = v46 + 1;
        }
        v79 = CallPtr(I32(v45), v75, I32(s + 36), 30, 1);
        if ((v79 & 0xFF) == 0)
        {
            v46 = v46 + 1;
        }
        v80 = CallPtr(I32(v45), v74, I32(s + 40), 30, 1);
        if ((v80 & 0xFF) == 0)
        {
            v46 = v46 + 1;
        }
        v81 = CallPtr(I32(v45), v73, I32(s + 44), 30, 1);
        if ((v81 & 0xFF) == 0)
        {
            v46 = v46 + 1;
        }
        v82 = CallPtr(I32(v45), v72, I32(s + 48), 30, 1);
        if ((v82 & 0xFF) == 0)
        {
            v46 = v46 + 1;
        }
        v83 = CallPtr(I32(v45), v71, I32(s + 52), 30, 1);
        if ((v83 & 0xFF) == 0)
        {
            v46 = v46 + 1;
        }
        v84 = CallPtr(I32(v45), v70, I32(s + 56), 30, 1);
        if ((v84 & 0xFF) == 0)
        {
            v46 = v46 + 1;
        }
        v85 = CallPtr(I32(v45), v69, I32(s + 60), 30, 1);
        if ((v85 & 0xFF) == 0)
        {
            v46 = v46 + 1;
        }
        v86 = CallPtr(I32(v45), v68, I32(s + 64), 30, 1);
        if ((v86 & 0xFF) == 0)
        {
            v46 = v46 + 1;
        }
        cr12 = Cmp(v67, 508);
        v77 = v77 + 4;
        v76 = v76 + 4;
        v75 = v75 + 4;
        v74 = v74 + 4;
        v73 = v73 + 4;
        v72 = v72 + 4;
        v71 = v71 + 4;
        v70 = v70 + 4;
        v69 = v69 + 4;
        v68 = v68 + 4;
        v67 = v67 + 1;
        if ((cr12 & 2) != 0) goto L_D21E8;
        L_D215C:;
        v87 = CallPtr(I32(v45), v77, I32(s + 28), 30, 1);
        if ((v87 & 0xFF) == 0) goto L_D1F2C;
        goto L_D1F30;
        L_D21E8:;
        v88 = obj_find(0x255B90);
        v89 = obj_get_work(v88);
        if ((cr1 & 2) != 0)
        {
            se_load_all(v89 + 15836);
            v159 = obj_find(0x255B90);
            v160 = obj_get_work(v159);
            spritelist_create_select(v160 + 15836);
            goto L_D223C;
        }
        if (a2 != 0)
        {
            v156 = obj_find(0x255B90);
            obj_get_work(v156);
            goto L_D223C;
        }
        se_unload_all();
        v90 = obj_find(0x255B90);
        obj_get_work(v90);
        spritelist_delete_select();
        L_D223C:;
        if (v46 == 0) goto L_D1588;
        goto L_D14FC;
        L_D2254:;
        v3 = v3 + 1;
        L_D2258:;
        cr13 = Cmp(v6, 143);
        v91 = v91 + 4;
        v6 = v6 + 1;
        if ((cr13 & 2) != 0)
        {
            v93 = 144;
            v94 = s + 708;
            goto L_D22C4;
        }
        L_D2268:;
        v92 = CallPtr(I32(v2), v91, I32(s + 88), 40, 1);
        if ((v92 & 0xFF) == 0) goto L_D2254;
        goto L_D2258;
        L_D22B0:;
        v3 = v3 + 1;
        L_D22B4:;
        cr14 = Cmp(v93, 153);
        v94 = v94 + 4;
        v93 = v93 + 1;
        if ((cr14 & 2) != 0)
        {
            v96 = CallPtr(I32(v2), s + 752, I32(s + 104), 30, 1);
            if ((v96 & 0xFF) == 0)
            {
                v3 = v3 + 1;
            }
            v97 = 180;
            v98 = s + 852;
            goto L_D235C;
        }
        L_D22C4:;
        v95 = CallPtr(I32(v2), v94, I32(s + 88), 40, 1);
        if ((v95 & 0xFF) == 0) goto L_D22B0;
        goto L_D22B4;
        L_D2348:;
        v3 = v3 + 1;
        L_D234C:;
        cr15 = Cmp(v97, 187);
        v98 = v98 + 4;
        v97 = v97 + 1;
        if ((cr15 & 2) != 0)
        {
            v100 = CallPtr(I32(v2), s + 756, I32(s + 108), 12, 1);
            if ((v100 & 0xFF) == 0)
            {
                v3 = v3 + 1;
            }
            v101 = CallPtr(I32(v2), s + 748, I32(s + 108), 14, 1);
            if ((v101 & 0xFF) == 0)
            {
                v3 = v3 + 1;
            }
            v102 = CallPtr(I32(v2), s + 760, I32(s + 108), 14, 1);
            if ((v102 & 0xFF) == 0)
            {
                v3 = v3 + 1;
            }
            v103 = CallPtr(I32(v2), s + 764, I32(s + 108), 14, 1);
            if ((v103 & 0xFF) == 0)
            {
                v3 = v3 + 1;
            }
            v104 = CallPtr(I32(v2), s + 768, I32(s + 108), 14, 1);
            if ((v104 & 0xFF) == 0)
            {
                v3 = v3 + 1;
            }
            v105 = CallPtr(I32(v2), s + 772, I32(s + 108), 14, 1);
            if ((v105 & 0xFF) == 0)
            {
                v3 = v3 + 1;
            }
            v106 = CallPtr(I32(v2), s + 776, I32(s + 108), 14, 1);
            if ((v106 & 0xFF) == 0)
            {
                v3 = v3 + 1;
            }
            v107 = CallPtr(I32(v2), s + 780, I32(s + 108), 14, 1);
            if ((v107 & 0xFF) == 0)
            {
                v3 = v3 + 1;
            }
            v108 = CallPtr(I32(v2), s + 784, I32(s + 108), 14, 1);
            if ((v108 & 0xFF) == 0)
            {
                v3 = v3 + 1;
            }
            v109 = CallPtr(I32(v2), s + 788, I32(s + 108), 14, 1);
            if ((v109 & 0xFF) == 0)
            {
                v3 = v3 + 1;
            }
            v110 = CallPtr(I32(v2), s + 792, I32(s + 108), 14, 1);
            if ((v110 & 0xFF) == 0)
            {
                v3 = v3 + 1;
            }
            v111 = CallPtr(I32(v2), s + 796, I32(s + 108), 14, 1);
            if ((v111 & 0xFF) == 0)
            {
                v3 = v3 + 1;
            }
            v112 = 167;
            v113 = s + 800;
            goto L_D2688;
        }
        L_D235C:;
        v99 = CallPtr(I32(v2), v98, I32(s + 104), 40, 1);
        if ((v99 & 0xFF) == 0) goto L_D2348;
        goto L_D234C;
        L_D2674:;
        v3 = v3 + 1;
        L_D2678:;
        cr16 = Cmp(v112, 179);
        v113 = v113 + 4;
        v112 = v112 + 1;
        if ((cr16 & 2) != 0)
        {
            v115 = CallPtr(I32(v2), s + 1456, I32(s + 104), 60, 1);
            if ((v115 & 0xFF) == 0)
            {
                v3 = v3 + 1;
            }
            v116 = CallPtr(I32(v2), s + 884, I32(s + 104), 31, 1);
            if ((v116 & 0xFF) == 0)
            {
                v3 = v3 + 1;
            }
            v117 = 327;
            v118 = s + 1440;
            do
            {
                v119 = CallPtr(I32(v2), v118, I32(s + 108), 14, 1);
                if ((v119 & 0xFF) == 0)
                {
                    v3 = v3 + 1;
                }
                cr17 = Cmp(v117, 330);
                v118 = v118 + 4;
                v117 = v117 + 1;
            } while ((cr17 & 2) == 0);
            v120 = 319;
            v121 = s + 1420;
            v122 = s + 1408;
            do
            {
                v123 = CallPtr(I32(v2), v122, I32(s + 108), 14, 1);
                if ((v123 & 0xFF) == 0)
                {
                    v3 = v3 + 1;
                }
                v124 = CallPtr(I32(v2), v121, I32(s + 108), 14, 1);
                if ((v124 & 0xFF) == 0)
                {
                    v3 = v3 + 1;
                }
                cr18 = Cmp(v120, 321);
                v122 = v122 + 4;
                v121 = v121 + 4;
                v120 = v120 + 1;
            } while ((cr18 & 2) == 0);
            v125 = 325;
            v126 = s + 1432;
            do
            {
                v127 = CallPtr(I32(v2), v126, I32(s + 108), 14, 1);
                if ((v127 & 0xFF) == 0)
                {
                    v3 = v3 + 1;
                }
                cr19 = Cmp(v125, 326);
                v126 = v126 + 4;
                v125 = v125 + 1;
            } while ((cr19 & 2) == 0);
            v128 = 332;
            v129 = s + 1460;
            goto L_D288C;
        }
        L_D2688:;
        v114 = CallPtr(I32(v2), v113, I32(s + 108), 50, 1);
        if ((v114 & 0xFF) == 0) goto L_D2674;
        goto L_D2678;
        L_D2878:;
        v3 = v3 + 1;
        L_D287C:;
        cr20 = Cmp(v128, 353);
        v129 = v129 + 4;
        v128 = v128 + 1;
        if ((cr20 & 2) != 0)
        {
            v131 = CallPtr(I32(v2), s + 2136, I32(s + 104), 14, 1);
            if ((v131 & 0xFF) == 0)
            {
                v3 = v3 + 1;
            }
            v132 = 502;
            v133 = s + 2960;
            v134 = s + 2932;
            v135 = s + 2336;
            v136 = s + 2308;
            v137 = s + 2280;
            v138 = s + 2252;
            v139 = s + 2224;
            v140 = s + 2196;
            v141 = s + 2168;
            v142 = s + 2140;
            goto L_D2B84;
        }
        L_D288C:;
        v130 = CallPtr(I32(v2), v129, I32(s + 84), 14, 1);
        if ((v130 & 0xFF) == 0) goto L_D2878;
        goto L_D287C;
        L_D2954:;
        v3 = v3 + 1;
        L_D2958:;
        v143 = CallPtr(I32(v2), v141, I32(s + 32), 30, 1);
        if ((v143 & 0xFF) == 0)
        {
            v3 = v3 + 1;
        }
        v144 = CallPtr(I32(v2), v140, I32(s + 36), 30, 1);
        if ((v144 & 0xFF) == 0)
        {
            v3 = v3 + 1;
        }
        v145 = CallPtr(I32(v2), v139, I32(s + 40), 30, 1);
        if ((v145 & 0xFF) == 0)
        {
            v3 = v3 + 1;
        }
        v146 = CallPtr(I32(v2), v138, I32(s + 44), 30, 1);
        if ((v146 & 0xFF) == 0)
        {
            v3 = v3 + 1;
        }
        v147 = CallPtr(I32(v2), v137, I32(s + 48), 30, 1);
        if ((v147 & 0xFF) == 0)
        {
            v3 = v3 + 1;
        }
        v148 = CallPtr(I32(v2), v136, I32(s + 52), 30, 1);
        if ((v148 & 0xFF) == 0)
        {
            v3 = v3 + 1;
        }
        v149 = CallPtr(I32(v2), v135, I32(s + 56), 30, 1);
        if ((v149 & 0xFF) == 0)
        {
            v3 = v3 + 1;
        }
        v150 = CallPtr(I32(v2), v134, I32(s + 60), 30, 1);
        if ((v150 & 0xFF) == 0)
        {
            v3 = v3 + 1;
        }
        v151 = CallPtr(I32(v2), v133, I32(s + 64), 30, 1);
        if ((v151 & 0xFF) == 0)
        {
            v3 = v3 + 1;
        }
        cr21 = Cmp(v132, 508);
        v142 = v142 + 4;
        v141 = v141 + 4;
        v140 = v140 + 4;
        v139 = v139 + 4;
        v138 = v138 + 4;
        v137 = v137 + 4;
        v136 = v136 + 4;
        v135 = v135 + 4;
        v134 = v134 + 4;
        v133 = v133 + 4;
        v132 = v132 + 1;
        if ((cr21 & 2) != 0) goto L_D2C08;
        L_D2B84:;
        v152 = CallPtr(I32(v2), v142, I32(s + 28), 30, 1);
        if ((v152 & 0xFF) == 0) goto L_D2954;
        goto L_D2958;
        L_D2C08:;
        v153 = obj_find(0x255B90);
        v154 = obj_get_work(v153);
        if ((cr1 & 2) != 0)
        {
            spritelist_create_hud(v154 + 15836);
            goto L_D2C28;
        }
        if (a2 == 0)
        {
            spritelist_delete_hud();
        }
        L_D2C28:;
        if (v3 != 0) goto L_D1C04;
        if ((cr1 & 2) == 0) goto L_D14FC;
        goto L_D1598;
    }

    public static void texset_sprites_free(int s, int a2)
    {
        int v1 = 0;
        if (a2 != 3)
        {
            v1 = 3;
            if (a2 != 4)
            {
                v1 = 4;
                if (a2 != 2)
                {
                    return;
                }
            }
            texset_sprites_build(s, 0, v1);
            return;
        }
        texset_sprites_build(s, 0, 2);
    }

    public static void texset_sprites_create(int s, int a2)
    {
        int v1 = 0;
        if (a2 != 2)
        {
            v1 = 4;
            if (a2 != 3)
            {
                v1 = 3;
                if (a2 != 1)
                {
                    return;
                }
            }
            texset_sprites_build(s, 1, v1);
            return;
        }
        texset_sprites_build(s, 1, 2);
    }

    public static void texset_sprites_switch(int a1, int a2)
    {
        int v1 = 0, v2 = 0, v3 = 0;
        if (a2 != 2)
        {
            if (a2 > 2)
            {
                if (a2 == 3)
                {
                    texset_sprites_build(a1, 0, 2);
                    texset_sprites_build(a1, 1, 4);
                    return;
                }
                if (a2 != 4) goto L_D2E9C;
                v1 = a1;
                v2 = 0;
                v3 = 3;
                goto L_D2ED0;
            }
            if (a2 == 1)
            {
                texset_sprites_build(a1, 1, 3);
                return;
            }
        L_D2E9C:;
            return;
        }
        texset_sprites_build(a1, 0, 4);
        v1 = a1;
        v2 = 1;
        v3 = 2;
        L_D2ED0:;
        texset_sprites_build(v1, v2, v3);
    }

    public static int texture_release(int a1, int a2)
    {
        int v1 = 0;
        v1 = I32(a1 + a2 * 4);
        if (v1 != 0)
        {
            tex_release(v1);
            W32(a1 + a2 * 4, 0);
        }
        return 1;
    }

    public static void loading_spinner()
    {
        load_spinner_step();
    }

    public static int texture_file_load(int s, int a2, int a3)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0;
        int v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0;
        int v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0, v51 = 0, v52 = 0, v53 = 0, v54 = 0, v55 = 0, v56 = 0;
        int v57 = 0, v58 = 0, v59 = 0, v60 = 0, v61 = 0, v62 = 0, v63 = 0, v64 = 0, v65 = 0, v66 = 0, v67 = 0, v68 = 0, v69 = 0, v70 = 0;
        int v71 = 0, v72 = 0, v73 = 0, v74 = 0, v75 = 0, v76 = 0, v77 = 0, v78 = 0, v79 = 0, v80 = 0, v81 = 0, v82 = 0, v83 = 0, v84 = 0;
        int v85 = 0, v86 = 0, v87 = 0, v88 = 0, v89 = 0, v90 = 0, v91 = 0, v92 = 0, v93 = 0, v94 = 0, v95 = 0, v96 = 0, v97 = 0, v98 = 0;
        int v99 = 0, v100 = 0, v101 = 0, v102 = 0, v103 = 0, v104 = 0, v105 = 0, v106 = 0, v107 = 0, v108 = 0, v109 = 0, v110 = 0, v111 = 0, v112 = 0;
        int v113 = 0, v114 = 0, v115 = 0, v116 = 0, v117 = 0, v118 = 0, v119 = 0, v120 = 0, v121 = 0, v122 = 0, v123 = 0, v124 = 0, v125 = 0, v126 = 0;
        int v127 = 0;
        int sp = Enter(272);
        v1 = a3 - 89980928;
        if ((uint)(v1 - 19083) <= 8U)
        {
            v2 = v1 - 19082;
            v3 = I32(s + I32(s + 10440) * 4 + 10400);
            v4 = I32(s + I32(s + 10444) * 4 + 10400);
            if ((I32(s + I32(s + 10436) * 4 + 10400) & 0xF) != v2)
            {
                if ((v3 & 0xF) != v2)
                {
                    if ((v4 & 0xF) != v2)
                    {
                        Leave(272);
                        return 1;
                    }
                }
            }
        }
        if (a3 == 0x55D4A90) goto L_D31A4;
        if ((uint)a3 > 90000016U)
        {
            if (a3 == 90010010)
            {
                v42 = U8(0x255E44);
                v43 = U8(0x255E39);
                v44 = U8(0x255E3A);
                v45 = U8(0x255E3B);
                v46 = U8(0x255E3C);
                v47 = U8(0x255E3D);
                v48 = U8(0x255E3E);
                v49 = U8(0x255E3F);
                v50 = U8(2448960);
                v51 = U8(0x255E41);
                v52 = U8(0x255E42);
                v53 = U8(0x255E43);
                W8(sp + 112, U8(0x255E38));
                W8(sp + 113, v43);
                W8(sp + 114, v44);
                W8(sp + 115, v45);
                W8(sp + 116, v46);
                W8(sp + 117, v47);
                W8(sp + 118, v48);
                W8(sp + 119, v49);
                W8(sp + 120, v50);
                W8(sp + 121, v51);
                W8(sp + 122, v52);
                W8(sp + 123, v53);
                W8(sp + 124, v42);
                goto L_D3230;
            }
            if ((uint)a3 <= 90010010U) goto L_D32EC;
            if (a3 == 0x55D7961)
            {
                v6 = 0x255DC0;
                goto L_D31A8;
            }
            if ((uint)a3 <= 90012001U)
            {
                if ((a3 ^ 0x55D0000) == 30074)
                {
                    v96 = U8(0x255D76);
                    v97 = U8(0x255D69);
                    v98 = U8(0x255D6A);
                    v99 = U8(0x255D6B);
                    v100 = U8(0x255D6C);
                    v101 = U8(0x255D6D);
                    v102 = U8(2448750);
                    v103 = U8(0x255D6F);
                    v104 = U8(0x255D70);
                    v105 = U8(0x255D71);
                    v106 = U8(0x255D72);
                    v107 = U8(0x255D73);
                    v108 = U8(0x255D74);
                    v109 = U8(0x255D75);
                    W8(sp + 112, U8(0x255D68));
                    W8(sp + 113, v97);
                    W8(sp + 114, v98);
                    W8(sp + 115, v99);
                    W8(sp + 116, v100);
                    W8(sp + 117, v101);
                    W8(sp + 118, v102);
                    W8(sp + 119, v103);
                    W8(sp + 120, v104);
                    W8(sp + 121, v105);
                    W8(sp + 122, v106);
                    W8(sp + 123, v107);
                    W8(sp + 124, v108);
                    W8(sp + 125, v109);
                    W8(sp + 126, v96);
                    goto L_D3230;
                }
                if ((a3 ^ 0x55D0000) == 31072) goto L_D3764;
                if ((a3 ^ 0x55D0000) != 29083) goto L_D318C;
                v70 = U8(2448980);
                v71 = U8(0x255E49);
                v72 = U8(2448970);
                v73 = U8(0x255E4B);
                v74 = U8(0x255E4C);
                v75 = U8(0x255E4D);
                v76 = U8(0x255E4E);
                v77 = U8(0x255E4F);
                v78 = U8(0x255E50);
                v79 = U8(0x255E51);
                v80 = U8(0x255E52);
                v81 = U8(0x255E53);
                W8(sp + 112, U8(0x255E48));
                W8(sp + 113, v71);
                W8(sp + 114, v72);
                W8(sp + 115, v73);
                W8(sp + 116, v74);
                W8(sp + 117, v75);
                W8(sp + 118, v76);
                W8(sp + 119, v77);
                W8(sp + 120, v78);
                W8(sp + 121, v79);
                W8(sp + 122, v80);
                W8(sp + 123, v81);
                W8(sp + 124, v70);
                goto L_D3230;
            }
            if (a3 == 0x55D7963)
            {
                v5 = 0x255DF0;
                goto L_D347C;
            }
            if ((uint)a3 < 90012003U)
            {
                v5 = 0x255DD8;
                goto L_D347C;
            }
            if ((a3 ^ 0x55D0000) == 31076)
            {
                v5 = 0x255E08;
                goto L_D347C;
            }
            if ((a3 ^ 0x55D0000) != 31077) goto L_D318C;
            v5 = 0x255E20;
            goto L_D347C;
        }
        if (a3 == 0x55D4A87)
        {
            v6 = 0x255C48;
            goto L_D31A8;
        }
        if ((uint)a3 <= 90000007U)
        {
            if (a3 == 0x55D4A83)
            {
                v6 = 0x255BE8;
                goto L_D31A8;
            }
            if ((uint)a3 <= 90000003U) goto L_D3508;
            if (a3 == 0x55D4A85)
            {
                v5 = 0x255C18;
                goto L_D347C;
            }
            if ((uint)a3 <= 90000005U)
            {
                v5 = 0x255C00;
                goto L_D347C;
            }
            v5 = 0x255C30;
            goto L_D347C;
        }
        if (a3 == 0x55D4A8B)
        {
            v6 = 0x255C88;
            goto L_D31A8;
        }
        if ((uint)a3 <= 90000011U) goto L_D3460;
        if (a3 == 0x55D4A8D)
        {
            v5 = 0x255CB8;
            goto L_D347C;
        }
        if ((uint)a3 < 90000013U)
        {
            v5 = 0x255CA0;
            goto L_D347C;
        }
        if ((a3 ^ 0x55D0000) == 19086)
        {
            v5 = 0x255CD0;
            goto L_D347C;
        }
        if ((a3 ^ 0x55D0000) == 19087)
        {
            v5 = 0x255CE8;
            goto L_D347C;
        }
        L_D318C:;
        sprintf(sp + 112, 0x255E58, a3, 0);
        goto L_D3230;
        L_D31A4:;
        v6 = 0x255D00;
        L_D31A8:;
        v7 = U8(v6 + 16);
        v8 = U8(v6 + 1);
        v9 = U8(v6 + 2);
        v10 = U8(v6 + 3);
        v11 = U8(v6 + 4);
        v12 = U8(v6 + 5);
        v13 = U8(v6 + 6);
        v14 = U8(v6 + 7);
        v15 = U8(v6 + 8);
        v16 = U8(v6 + 9);
        v17 = U8(v6 + 10);
        v18 = U8(v6 + 11);
        v19 = U8(v6 + 12);
        v20 = U8(v6 + 13);
        v21 = U8(v6 + 14);
        v22 = U8(v6 + 15);
        W8(sp + 112, U8(v6));
        W8(sp + 113, v8);
        W8(sp + 114, v9);
        W8(sp + 115, v10);
        W8(sp + 116, v11);
        W8(sp + 117, v12);
        W8(sp + 118, v13);
        W8(sp + 119, v14);
        W8(sp + 120, v15);
        W8(sp + 121, v16);
        W8(sp + 122, v17);
        W8(sp + 123, v18);
        W8(sp + 124, v19);
        W8(sp + 125, v20);
        W8(sp + 126, v21);
        W8(sp + 127, v22);
        W8(sp + 128, v7);
        L_D3230:;
        v23 = tex_load(sp + 112, 15);
        v24 = a2 * 4;
        W32(s + v24, v23);
        W32(s + v24 + 3220, 1);
        goto L_D3280;
        L_D3268:;
        scr_text_system_reset();
        load_spinner_step();
        scr_text_system_start();
        L_D3280:;
        sysPrxForUser_import();
        tex_load_start(1);
        v25 = tex_is_ready(I32(s + v24));
        if ((v25 & 0xFF) == 0) goto L_D3268;
        Leave(272);
        return 1;
        L_D32EC:;
        if (a3 == 90010000)
        {
            v82 = U8(0x255D66);
            v83 = U8(0x255D59);
            v84 = U8(2448730);
            v85 = U8(0x255D5B);
            v86 = U8(0x255D5C);
            v87 = U8(0x255D5D);
            v88 = U8(0x255D5E);
            v89 = U8(0x255D5F);
            v90 = U8(0x255D60);
            v91 = U8(0x255D61);
            v92 = U8(0x255D62);
            v93 = U8(0x255D63);
            v94 = U8(2448740);
            v95 = U8(0x255D65);
            W8(sp + 112, U8(0x255D58));
            W8(sp + 113, v83);
            W8(sp + 114, v84);
            W8(sp + 115, v85);
            W8(sp + 116, v86);
            W8(sp + 117, v87);
            W8(sp + 118, v88);
            W8(sp + 119, v89);
            W8(sp + 120, v90);
            W8(sp + 121, v91);
            W8(sp + 122, v92);
            W8(sp + 123, v93);
            W8(sp + 124, v94);
            W8(sp + 125, v95);
            W8(sp + 126, v82);
            goto L_D3230;
        }
        if ((uint)a3 > 90010000U)
        {
            if ((a3 ^ 0x55D0000) != 29075)
            {
                if ((a3 ^ 0x55D0000) == 29077)
                {
                    v110 = 0x255D90;
                    goto L_D3768;
                }
                if ((a3 ^ 0x55D0000) != 29073) goto L_D318C;
            }
            v5 = 0x255D78;
            goto L_D347C;
        }
        if (a3 == 0x55D4A92)
        {
            v5 = 0x255D30;
            goto L_D347C;
        }
        if ((uint)a3 < 90000018U)
        {
            v5 = 0x255D18;
            goto L_D347C;
        }
        if ((a3 ^ 0x55D0000) != 19091) goto L_D318C;
        v26 = 0x255D48;
        L_D332C:;
        v27 = U8(v26 + 15);
        v28 = U8(v26 + 1);
        v29 = U8(v26 + 2);
        v30 = U8(v26 + 3);
        v31 = U8(v26 + 4);
        v32 = U8(v26 + 5);
        v33 = U8(v26 + 6);
        v34 = U8(v26 + 7);
        v35 = U8(v26 + 8);
        v36 = U8(v26 + 9);
        v37 = U8(v26 + 10);
        v38 = U8(v26 + 11);
        v39 = U8(v26 + 12);
        v40 = U8(v26 + 13);
        v41 = U8(v26 + 14);
        W8(sp + 112, U8(v26));
        W8(sp + 113, v28);
        W8(sp + 114, v29);
        W8(sp + 115, v30);
        W8(sp + 116, v31);
        W8(sp + 117, v32);
        W8(sp + 118, v33);
        W8(sp + 119, v34);
        W8(sp + 120, v35);
        W8(sp + 121, v36);
        W8(sp + 122, v37);
        W8(sp + 123, v38);
        W8(sp + 124, v39);
        W8(sp + 125, v40);
        W8(sp + 126, v41);
        W8(sp + 127, v27);
        goto L_D3230;
        L_D3460:;
        if (a3 == 0x55D4A89)
        {
            v26 = 0x255C78;
            goto L_D332C;
        }
        if ((uint)a3 > 90000009U) goto L_D352C;
        v5 = 0x255C60;
        L_D347C:;
        v54 = U8(v5 + 16);
        v55 = U8(v5 + 1);
        v56 = U8(v5 + 2);
        v57 = U8(v5 + 3);
        v58 = U8(v5 + 4);
        v59 = U8(v5 + 5);
        v60 = U8(v5 + 6);
        v61 = U8(v5 + 7);
        v62 = U8(v5 + 8);
        v63 = U8(v5 + 9);
        v64 = U8(v5 + 10);
        v65 = U8(v5 + 11);
        v66 = U8(v5 + 12);
        v67 = U8(v5 + 13);
        v68 = U8(v5 + 14);
        v69 = U8(v5 + 15);
        W8(sp + 112, U8(v5));
        W8(sp + 113, v55);
        W8(sp + 114, v56);
        W8(sp + 115, v57);
        W8(sp + 116, v58);
        W8(sp + 117, v59);
        W8(sp + 118, v60);
        W8(sp + 119, v61);
        W8(sp + 120, v62);
        W8(sp + 121, v63);
        W8(sp + 122, v64);
        W8(sp + 123, v65);
        W8(sp + 124, v66);
        W8(sp + 125, v67);
        W8(sp + 126, v68);
        W8(sp + 127, v69);
        W8(sp + 128, v54);
        goto L_D3230;
        L_D3508:;
        if (a3 == 0x55D4A81)
        {
            v5 = 0x255BB8;
            goto L_D347C;
        }
        if ((uint)a3 > 90000001U)
        {
            v5 = 0x255BD0;
            goto L_D347C;
        }
        if ((a3 ^ 0x55D0000) != 19072) goto L_D318C;
        L_D352C:;
        v26 = 0x255BA8;
        goto L_D332C;
        L_D3764:;
        v110 = 0x255DA8;
        L_D3768:;
        v111 = U8(v110 + 17);
        v112 = U8(v110 + 16);
        v113 = U8(v110 + 1);
        v114 = U8(v110 + 2);
        v115 = U8(v110 + 3);
        v116 = U8(v110 + 4);
        v117 = U8(v110 + 5);
        v118 = U8(v110 + 6);
        v119 = U8(v110 + 7);
        v120 = U8(v110 + 8);
        v121 = U8(v110 + 9);
        v122 = U8(v110 + 10);
        v123 = U8(v110 + 11);
        v124 = U8(v110 + 12);
        v125 = U8(v110 + 13);
        v126 = U8(v110 + 14);
        v127 = U8(v110 + 15);
        W8(sp + 112, U8(v110));
        W8(sp + 113, v113);
        W8(sp + 114, v114);
        W8(sp + 115, v115);
        W8(sp + 116, v116);
        W8(sp + 117, v117);
        W8(sp + 118, v118);
        W8(sp + 119, v119);
        W8(sp + 120, v120);
        W8(sp + 121, v121);
        W8(sp + 122, v122);
        W8(sp + 123, v123);
        W8(sp + 124, v124);
        W8(sp + 125, v125);
        W8(sp + 126, v126);
        W8(sp + 127, v127);
        W8(sp + 128, v112);
        W8(sp + 129, v111);
        goto L_D3230;
    }

    public static int load_queue_step(int s)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0;
        v1 = I32(0x326634);
        v2 = I32(v1 + 16);
        if (I32(v1 + v2 * 4 + 20) != 0) goto L_D38B4;
        v3 = I32(v1 + 276);
        if (I32(v1 + v3 * 4 + 280) != 0)
        {
            W32(v1 + 276, v3 + 1);
            v9 = texload_stub_ready();
            v4 = -1;
            if ((v9 & 0xFF) == 0) goto L_D389C;
            v8 = 1;
            goto L_D38D8;
        }
        v4 = 2;
        v5 = I32(v1 + 536) * 4;
        v6 = I32(v1 + v5 + 540);
        if (v6 != 0)
        {
            v10 = texture_file_load(s, I32(v1 + v5 + 668), v6);
            v4 = -1;
            if ((v10 & 0xFF) == 0) goto L_D389C;
            v11 = I32(0x326634);
            v4 = 1;
            W32(v11 + 536, I32(v11 + 536) + 1);
        }
        L_D389C:;
        return v4;
        L_D38B4:;
        W32(v1 + 16, v2 + 1);
        v7 = texload_stub_free();
        v4 = -1;
        if ((v7 & 0xFF) == 0) goto L_D389C;
        v8 = 1;
        L_D38D8:;
        return v8;
    }

    public static void load_finish(int s)
    {
        texset_sprites_create(s, I32(I32(0x326634) + 12));
        memset(I32(0x326634), 0, 796);
        load_spinner_close();
    }

    public static void load_begin(int s, int a2, int g)
    {
        int v1 = 0, v2 = 0;
        memset(I32(0x326634), 0, 796);
        texset_sprites_free(s, a2);
        texset_free(s, a2, g);
        v1 = I32(0x326634);
        W32(v1 + 12, a2);
        v2 = texset_queue(s, a2, g);
        W32(v1 + 4, v2);
        load_spinner_open(0);
    }
}
