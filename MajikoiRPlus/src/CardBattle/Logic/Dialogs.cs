#pragma warning disable CS0162, CS0164, CS0168, CS0219
namespace MajikoiRPlus.CardBattle;

public static partial class Kt
{
    static void dlg_open(int a1, int a2)
    {
        W8(0x3065DC, 0);
        W32(0x306314, a1);
        W32(3171100, a2);
        W32(0x306304, 1);
        W32(0x306318, a2);
        W32(0x306310, 0);
        W32(0x30630C, 0);
        W32(0x306320, 0);
    }

    static void dlg_close()
    {
        W32(0x306304, 99);
    }

    static void dlg_set_pos(int a1, int a2)
    {
        W32(0x306328, a2);
        W32(0x306324, a1);
    }

    static void dlg_set_colour(int a1, int a2, int a3, int a4, int a5)
    {
        int v1 = 0;
        v1 = a1 * 4 + 0x306320;
        W8(v1 + 15, a5);
        W8(v1 + 12, a2);
        W8(v1 + 13, a3);
        W8(v1 + 14, a4);
    }

    static int dlg_result()
    {
        return I32(0x306310);
    }

    static int dlg_state()
    {
        return I32(0x306304);
    }

    static void dlg_step()
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0;
        int v29 = 0, v30 = 0, v31 = 0;
        v1 = I32(0x306304);
        if ((uint)v1 <= 99U)
        {
            switch (v1)
            {
                case 0: case 2: case 3: case 4: case 5: case 6: case 7: case 8: case 9: case 11: case 12: case 13: case 14: case 15: case 16: case 17: case 18: case 19: case 21: case 22: case 23: case 24: case 28: case 29: case 33: case 34: case 35: case 36: case 37: case 38: case 39: case 40: case 41: case 42: case 43: case 44: case 45: case 46: case 47: case 48: case 49: case 50: case 51: case 52: case 53: case 54: case 55: case 56: case 57: case 58: case 59: case 60: case 61: case 62: case 63: case 64: case 65: case 66: case 67: case 68: case 69: case 70: case 71: case 72: case 73: case 74: case 75: case 76: case 77: case 78: case 79: case 80: case 81: case 82: case 83: case 84: case 85: case 86: case 87: case 88: case 89: case 90: case 91: case 92: case 93: case 94: case 95: case 96: case 97: case 98:
                    goto L_81DA4;
                case 1:
                    goto L_81C60;
                case 10:
                    v4 = I32(3171100);
                    if (v4 <= 0) goto L_81DA4;
                    v5 = v4 - 1;
                    W32(3171100, v5);
                    if (v5 > 0) goto L_81DA4;
                    W32(0x306304, 99);
                    goto L_81DA4;
                case 20:
                    v6 = pad_pressed(0);
                    v7 = pad_confirm_mask();
                    v8 = v6 & v7;
                    if (v8 == 0)
                    {
                        v25 = pad_pressed(0);
                        if ((v25 & 16) == 0)
                        {
                            v30 = pad_pressed(0);
                            if ((v30 & 64) == 0) goto L_81DA4;
                            snd_play_auto(0x2548C0, 2, 4, 0, 1);
                            spr_set_rect(I32(0x3065D4), 0, 380, 1280, 20);
                            spr_set_rect(I32(3171800), 0, 400, 1280, 20);
                            W32(0x30630C, 1);
                            goto L_81DA4;
                        }
                        snd_play_auto(0x2548C0, 2, 4, 0, 1);
                        spr_set_rect(I32(0x3065D4), 0, 340, 1280, 20);
                        spr_set_rect(I32(3171800), 0, 360, 1280, 20);
                        W32(0x30630C, v8);
                        goto L_81DA4;
                    }
                    snd_play_auto(0x2548A8, 2, 4, 0, 1);
                    v9 = I32(0x30630C);
                    W32(0x306304, 99);
                    W32(0x306310, v9 + 1);
                    goto L_81DA4;
                case 25:
                    goto L_81E48;
                case 26:
                    goto L_81E9C;
                case 27:
                    v16 = I32(0x306320) + 1;
                    W32(0x306320, v16);
                    if (v16 <= 9) goto L_81F44;
                    W32(0x306304, 99);
                    goto L_81F44;
                case 30:
                    goto L_81F30;
                case 31:
                    goto L_81F54;
                case 32:
                    v10 = I32(0x306320) + 1;
                    W32(0x306320, v10);
                    if (v10 <= 9) goto L_81E5C;
                    W32(0x306304, 99);
                    goto L_81E5C;
                case 99:
                    v20 = 0x3065B4;
                    do
                    {
                        v21 = v20;
                        v22 = I32(v20);
                        if (v22 != 0)
                        {
                            txt_delete(v22);
                            W32(v21, 0);
                        }
                        v20 = v20 + 4;
                    } while (v20 != 0x3065C8);
                    v23 = v20;
                    do
                    {
                        v24 = I32(v23);
                        if (v24 != 0)
                        {
                            spr_hide(v24);
                        }
                        v23 = v23 + 4;
                    } while (v23 != 0x3065DC);
                    W32(0x306304, 0);
                    goto L_81DA4;
            }
            return;
        L_81C60:;
            txt_set_scale(24.0, 32.0);
            v2 = I32(0x306314);
            if (v2 == 2)
            {
                txt_set_colour(0, 255, 255, 255, 255);
                txt_set_colour(1, 255, 255, 255, 255);
                v27 = txt_create(0, 0.0, 0.0, 358, 0x306334);
                W32(0x3065B4, v27);
                txt_set_colour(1, 128, 128, 255, 255);
                v28 = txt_create(0, 0.0, 0.0, 358, 0x3063B4);
                W32(0x3065B8, v28);
                v29 = txt_create(0, 0.0, 0.0, 358, 3171380);
                W32(0x3065BC, v29);
                txt_set_colour(1, 255, 255, 255, 255);
                txt_center_x(I32(0x3065B4), 640, 304);
                txt_center_x(I32(0x3065B8), 640, 344);
                txt_center_x(I32(0x3065BC), 640, 384);
                spr_set_rect(I32(0x3065C8), 0, 296, 1280, 128);
                spr_set_rect(I32(0x3065CC), 0, 298, 1280, 2);
                spr_set_rect(I32(0x3065D0), 0, 420, 1280, 2);
                spr_set_rect(I32(0x3065D4), 0, 340, 1280, 20);
                spr_set_rect(I32(3171800), 0, 360, 1280, 20);
                spr_show(I32(0x3065C8));
                spr_show(I32(0x3065CC));
                spr_show(I32(0x3065D0));
                spr_show(I32(0x3065D4));
                spr_show(I32(3171800));
                W32(0x30630C, 0);
                W32(0x306304, 20);
                goto L_81D78;
            }
            if (v2 > 2)
            {
                if (v2 == 3)
                {
                    txt_set_scale((float)(double)I32(0x306324), (float)(double)I32(0x306328));
                    txt_set_colour(0, U8(0x30632C), U8(0x30632D), U8(0x30632E), U8(0x30632F));
                    txt_set_colour(1, U8(3171120), U8(0x306331), U8(0x306332), U8(0x306333));
                    v31 = txt_create(0, 0.0, 0.0, 358, 0x306334);
                    W32(0x3065B4, v31);
                    txt_center_x(v31, -1280, 344);
                    spr_set_rect(I32(0x3065C8), 0, 336, 1280, 48);
                    spr_set_rect(I32(0x3065CC), 0, 338, 1280, 2);
                    spr_set_rect(I32(0x3065D0), 0, 380, 1280, 2);
                    spr_show(I32(0x3065C8));
                    spr_show(I32(0x3065CC));
                    spr_show(I32(0x3065D0));
                    W32(0x306320, 10);
                    W32(0x306304, 25);
                    goto L_81D78;
                }
                if (v2 != 4) goto L_81D78;
                txt_set_scale((float)(double)I32(0x306324), (float)(double)I32(0x306328));
                txt_set_colour(0, U8(0x30632C), U8(0x30632D), U8(0x30632E), U8(0x30632F));
                txt_set_colour(1, U8(3171120), U8(0x306331), U8(0x306332), U8(0x306333));
                v26 = txt_create(0, 0.0, 0.0, 358, 0x306334);
                W32(0x3065B4, v26);
                txt_center_x(v26, 2560, 344);
                spr_set_rect(I32(0x3065C8), 0, 336, 1280, 48);
                spr_set_rect(I32(0x3065CC), 0, 338, 1280, 2);
                spr_set_rect(I32(0x3065D0), 0, 380, 1280, 2);
                spr_show(I32(0x3065C8));
                spr_show(I32(0x3065CC));
                spr_show(I32(0x3065D0));
                W32(0x306320, 10);
                W32(0x306304, 30);
                goto L_81D78;
            }
            if (v2 == 0)
            {
                txt_set_colour(0, 255, 255, 255, 255);
                txt_set_colour(1, 128, 128, 255, 255);
                v3 = txt_create(0, 0.0, 0.0, 358, 0x306334);
                W32(0x3065B4, v3);
                txt_center_x(v3, 640, 344);
                spr_set_rect(I32(0x3065C8), 0, 336, 1280, 48);
                spr_set_rect(I32(0x3065CC), 0, 338, 1280, 2);
                spr_set_rect(I32(0x3065D0), 0, 380, 1280, 2);
                spr_show(I32(0x3065C8));
                spr_show(I32(0x3065CC));
                spr_show(I32(0x3065D0));
                W32(0x306304, 10);
            }
        L_81D78:;
            snd_play_auto(0x254890, 2, 4, 0, 1);
            txt_set_scale(30.0, 40.0);
        }
        L_81DA4:;
        return;
        L_81E48:;
        v10 = I32(0x306320) - 1;
        W32(0x306320, v10);
        if (v10 <= 0)
        {
            W32(0x306304, 26);
        }
        L_81E5C:;
        v11 = I32(0x3065B4);
        v12 = 590 - v10 * 128;
        L_81E68:;
        txt_center_x(v11, v12, 344);
        return;
        L_81E9C:;
        W32(3171100, I32(3171100) - 1);
        v13 = pad_pressed(0);
        v14 = pad_confirm_mask();
        if ((v13 & v14) == 0)
        {
            if (U8(0x3065DC) == 0) goto L_81EFC;
            goto L_81ED4;
        }
        W8(0x3065DC, 1);
        L_81ED4:;
        W32(3171100, I32(3171100) - I32(0x306318) / 5);
        L_81EFC:;
        v15 = I32(3171100);
        if (v15 <= 0)
        {
            v15 = 0;
            W32(3171100, 0);
            W32(0x306304, 27);
            W32(0x306320, 0);
        }
        txt_center_x(I32(0x3065B4), 690 - Div(v15 * 100, I32(0x306318)), 344);
        goto L_81DA4;
        L_81F30:;
        v16 = I32(0x306320) - 1;
        W32(0x306320, v16);
        if (v16 <= 0)
        {
            W32(0x306304, 31);
        }
        L_81F44:;
        v11 = I32(0x3065B4);
        v12 = v16 * 128 + 690;
        goto L_81E68;
        L_81F54:;
        W32(3171100, I32(3171100) - 1);
        v17 = pad_pressed(0);
        v18 = pad_confirm_mask();
        if ((v17 & v18) == 0)
        {
            if (U8(0x3065DC) == 0) goto L_81FB4;
            goto L_81F8C;
        }
        W8(0x3065DC, 1);
        L_81F8C:;
        W32(3171100, I32(3171100) - I32(0x306318) / 5);
        L_81FB4:;
        v19 = I32(3171100);
        if (v19 <= 0)
        {
            v19 = 0;
            W32(3171100, 0);
            W32(0x306304, 32);
            W32(0x306320, 0);
        }
        txt_center_x(I32(0x3065B4), Div(v19 * 100, I32(0x306318)) + 590, 344);
        goto L_81DA4;
    }

    static void dlg_set_line(int a1, int a2)
    {
        strcpy(a1 * 128 + 0x306334, a2);
        if (I32(3171080) < a1)
        {
            W32(3171080, a1);
        }
    }

    static void dlg_set_title(int a1)
    {
        strcpy(0x306334, a1);
    }

    static void kt_screen_clip()
    {
        scr_set_rect(0, 160, 1280, 400);
    }

    static void kt_rules_screen(int a1)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, cr1 = 0, v8 = 0, cr2 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0;
        int v13 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0;
        int v27 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0;
        int v41 = 0, v42 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0, v51 = 0, v52 = 0, v53 = 0, v54 = 0;
        int v55 = 0, v56 = 0, v57 = 0, v58 = 0, cr3 = 0, v59 = 0, v60 = 0, v61 = 0, cr4 = 0, v62 = 0, v63 = 0, v64 = 0, v65 = 0, v66 = 0;
        int v67 = 0, v68 = 0, v69 = 0, v70 = 0, v71 = 0, v72 = 0;
        v1 = I32(a1 + 4);
        if ((uint)v1 > 5U) goto L_882D8;
        switch (v1)
        {
            case 0:
                goto L_882D8;
            case 1:
                goto L_88318;
            case 2:
                v63 = scr_fade_not_2();
                if ((v63 & 0xFF) == 0) goto L_882D8;
                v64 = I32(a1 + 24);
                v52 = -1;
                v53 = 3;
                v54 = -1;
                W32(a1 + 40, I32(a1 + 32));
                W32(a1 + 36, v64);
                goto L_88CB4;
            case 3:
                goto L_880B4;
            case 4:
                v62 = autosave_busy();
                if ((v62 & 0xFF) != 0) goto L_882D8;
                scr_fade_colour(0, 0, 0, 255);
                scr_fade_a(350, 20);
                v52 = -1;
                v53 = 5;
                v54 = -1;
                goto L_88CB4;
            case 5:
                v55 = scr_fade_not_3();
                if ((v55 & 0xFF) == 0) goto L_882D8;
                v56 = a1 + 364;
                v57 = 0;
                do
                {
                    v58 = I32(v56);
                    if (v58 != 0)
                    {
                        spr_delete(v58);
                        W32(v56, 0);
                    }
                    cr3 = Cmp(v57, 17);
                    v56 = v56 + 4;
                    v57 = v57 + 1;
                } while ((cr3 & 2) == 0);
                v59 = a1 + 484;
                v60 = 0;
                do
                {
                    v61 = I32(v59);
                    if (v61 != 0)
                    {
                        txt_delete(v61);
                        W32(v59, 0);
                    }
                    cr4 = Cmp(v60, 7);
                    v59 = v59 + 4;
                    v60 = v60 + 1;
                } while ((cr4 & 2) == 0);
                tex_release_sub(I32(a1 + 268));
                tex_release_sub(I32(a1 + 264));
                v52 = 3;
                v53 = 1;
                v54 = 0;
                goto L_88CB4;
        }
        return;
        L_880B4:;
        v2 = pad_pressed(0);
        v3 = v2 & 16384;
        if (v3 != 0)
        {
            spr_hide(I32(a1 + 424));
            spr_hide(I32(a1 + 428));
            spr_hide(I32(a1 + 432));
            txt_hide(I32(a1 + 484));
            txt_hide(I32(a1 + 488));
            txt_hide(I32(a1 + 492));
            txt_hide(I32(a1 + 496));
            txt_hide(I32(a1 + 500));
            txt_hide(I32(a1 + 504));
            txt_hide(I32(a1 + 508));
            txt_hide(I32(a1 + 512));
            v65 = I32(a1 + 24);
            if (I32(a1 + 36) == v65)
            {
                if (I32(a1 + 40) == I32(a1 + 32))
                {
                    snd_play_auto(0x254AE8, 2, 4, 0, 1);
                    v52 = -1;
                    v53 = 4;
                    v54 = -1;
                    goto L_88CB4;
                }
            }
            cfg_set(74, v65);
            cfg_set(75, I32(a1 + 32));
            snd_play_auto(0x2548A8, 2, 4, 0, 1);
            autosave_start(0);
            v52 = -1;
            v53 = 4;
            v54 = -1;
            goto L_88CB4;
        }
        v4 = pad_pressed(0);
        if ((v4 & 4096) != 0)
        {
            snd_play_auto(0x2548A8, 2, 4, 0, 1);
            W32(a1 + 24, v3);
            W32(a1 + 32, v3);
        }
        v5 = pad_pressed(0);
        if ((v5 & 16) == 0) goto L_89080;
        if (I32(a1 + 20) != 0)
        {
            snd_play_auto(0x2548C0, 2, 4, 0, 1);
            W32(a1 + 20, v3);
        }
        L_88108:;
        v6 = pad_pressed(0);
        if ((v6 & 128) == 0)
        {
            v69 = pad_pressed(0);
            if ((v69 & 32) == 0) goto L_88154;
            if (I32(a1 + 24) >= I32(a1 + 28)) goto L_88154;
            snd_play_auto(0x2548C0, 2, 4, 0, 1);
            W32(a1 + 24, I32(a1 + 24) + 1);
            goto L_88154;
        }
        if (I32(a1 + 24) > 0)
        {
            snd_play_auto(0x2548C0, 2, 4, 0, 1);
            W32(a1 + 24, I32(a1 + 24) - 1);
        }
        L_88154:;
        v7 = 0;
        do
        {
            spr_hide(I32(a1 + v7 + 384));
            cr1 = Cmp(v7, 12);
            v7 = v7 + 4;
        } while ((cr1 & 2) == 0);
        v8 = 0;
        do
        {
            spr_show(I32(v8 + a1 + 368));
            cr2 = Cmp(v8, 12);
            v8 = v8 + 4;
        } while ((cr2 & 2) == 0);
        spr_show(I32(a1 + I32(a1 + 24) * 4 + 384));
        if (I32(a1 + 32) != 0)
        {
            spr_hide(I32(a1 + 404));
            spr_show(I32(a1 + 400));
            spr_show(I32(a1 + 412));
            spr_hide(I32(a1 + 408));
            goto L_881FC;
        }
        spr_show(I32(a1 + 404));
        spr_hide(I32(a1 + 400));
        spr_hide(I32(a1 + 412));
        spr_show(I32(a1 + 408));
        L_881FC:;
        v9 = title_blink_counter();
        v10 = title_half_timer();
        v11 = I32(a1 + 20);
        v12 = Div(v9 * 128, v10) + 127;
        if (v11 == 0)
        {
            v66 = v12 & 0xFF;
            spr_set_alpha(I32(a1 + 384), v66);
            spr_set_alpha(I32(a1 + 388), v66);
            spr_set_alpha(I32(a1 + 392), v66);
            spr_set_alpha(I32(a1 + 396), v66);
            spr_set_alpha(I32(a1 + 404), 255);
            spr_set_alpha(I32(a1 + 412), 255);
            spr_hide(I32(a1 + I32(a1 + 24) * 4 + 368));
            goto L_88230;
        }
        if (v11 == 1)
        {
            v71 = v12 & 0xFF;
            spr_set_alpha(I32(a1 + 384), 255);
            spr_set_alpha(I32(a1 + 388), 255);
            spr_set_alpha(I32(a1 + 392), 255);
            spr_set_alpha(I32(a1 + 396), 255);
            spr_set_alpha(I32(a1 + 404), v71);
            spr_set_alpha(I32(a1 + 412), v71);
        }
        L_88230:;
        if (I32(a1 + 28) == 2)
        {
            spr_hide(I32(a1 + 380));
            spr_hide(I32(a1 + 396));
        }
        if (I32(a1 + 20) != 0) goto L_88FDC;
        if (I32(a1 + 24) <= 1) goto L_88FDC;
        spr_show(I32(a1 + 424));
        spr_show(I32(a1 + 428));
        spr_show(I32(a1 + 432));
        txt_show(I32(a1 + 484));
        txt_show(I32(a1 + 488));
        txt_show(I32(a1 + 492));
        txt_show(I32(a1 + 496));
        txt_show(I32(a1 + 500));
        txt_show(I32(a1 + 504));
        txt_show(I32(a1 + 508));
        txt_show(I32(a1 + 512));
        L_882D8:;
        return;
        L_88318:;
        tex_addref(I32(a1 + 264));
        tex_addref(I32(a1 + 268));
        v13 = spr_create_from_tex(I32(a1 + 268), 500, 1);
        spr_set_wrap_u(v13, 1);
        spr_set_wrap_v(v13, 1);
        spr_set_rect(v13, 0, 0, 1280, 720);
        spr_set_src(v13, 0, 0, 1280, 720);
        spr_set_colour(v13, 255, 255, 255, 255);
        v14 = I32(a1 + 264);
        W32(a1 + 364, v13);
        v15 = spr_create(v14, 490, 1, 1, 1, 500, 200, 101, 97, 15, 4, 101, 97, 255, 255, 255, 255);
        v16 = I32(a1 + 264);
        W32(a1 + 368, v15);
        v17 = spr_create(v16, 490, 1, 1, 1, 670, 200, 101, 97, 122, 4, 101, 97, 255, 255, 255, 255);
        v18 = I32(a1 + 264);
        W32(a1 + 372, v17);
        v19 = spr_create(v18, 490, 1, 1, 1, 840, 200, 101, 97, 235, 4, 101, 97, 255, 255, 255, 255);
        v20 = I32(a1 + 264);
        W32(a1 + 376, v19);
        v21 = spr_create(v20, 490, 1, 1, 1, 1010, 200, 101, 97, 347, 4, 101, 97, 255, 255, 255, 255);
        W32(a1 + 380, v21);
        spr_centre_pivot(I32(a1 + 368), 0);
        spr_centre_pivot(I32(a1 + 372), 0);
        spr_centre_pivot(I32(a1 + 376), 0);
        spr_centre_pivot(I32(a1 + 380), 0);
        v22 = spr_create(I32(a1 + 264), 485, 0, 1, 1, 500, 200, 142, 221, 10, 124, 142, 221, 255, 255, 255, 255);
        v23 = I32(a1 + 264);
        W32(a1 + 384, v22);
        v24 = spr_create(v23, 485, 0, 1, 1, 670, 200, 141, 221, 181, 123, 141, 221, 255, 255, 255, 255);
        v25 = I32(a1 + 264);
        W32(a1 + 388, v24);
        v26 = spr_create(v25, 485, 0, 1, 1, 840, 200, 142, 221, 352, 123, 142, 221, 255, 255, 255, 255);
        v27 = I32(a1 + 264);
        W32(a1 + 392, v26);
        v28 = spr_create(v27, 485, 0, 1, 1, 1010, 200, 143, 221, 525, 123, 143, 221, 255, 255, 255, 255);
        W32(a1 + 396, v28);
        spr_set_pivot(I32(a1 + 384), 71, 150);
        spr_set_pivot(I32(a1 + 388), 71, 150);
        spr_set_pivot(I32(a1 + 392), 71, 150);
        spr_set_pivot(I32(a1 + 396), 71, 150);
        if (I32(a1 + 28) == 2)
        {
            spr_hide(I32(a1 + 380));
            spr_hide(I32(a1 + 396));
        }
        v29 = spr_create(I32(a1 + 264), 490, 1, 1, 1, 580, 440, 116, 95, 467, 3, 116, 95, 255, 255, 255, 255);
        v30 = I32(a1 + 264);
        W32(a1 + 400, v29);
        v31 = spr_create(v30, 485, 0, 1, 1, 580, 440, 147, 221, 697, 124, 149, 221, 255, 255, 255, 255);
        W32(a1 + 404, v31);
        spr_centre_pivot(I32(a1 + 400), 0);
        spr_set_pivot(I32(a1 + 404), 73, 150);
        v32 = spr_create(I32(a1 + 264), 490, 1, 1, 1, 900, 440, 118, 95, 602, 3, 118, 95, 255, 255, 255, 255);
        v33 = I32(a1 + 264);
        W32(a1 + 408, v32);
        v34 = spr_create(v33, 485, 0, 1, 1, 900, 440, 147, 221, 875, 123, 147, 221, 255, 255, 255, 255);
        W32(a1 + 412, v34);
        spr_centre_pivot(I32(a1 + 408), 0);
        spr_set_pivot(I32(a1 + 412), 73, 150);
        v35 = spr_create(I32(a1 + 264), 490, 1, 1, 1, 530, 600, 292, 59, 742, 1, 292, 59, 255, 255, 255, 255);
        v36 = I32(a1 + 264);
        W32(a1 + 416, v35);
        v37 = spr_create(v36, 490, 1, 1, 1, 840, 600, 292, 59, 742, 59, 292, 59, 255, 255, 255, 255);
        W32(a1 + 420, v37);
        v38 = scr_get_white_tex();
        v39 = spr_create(v38, 360, 0, 1, 1, 0, 360, 1280, 324, 0, 0, 16, 16, 0, 0, 0, 160);
        W32(a1 + 424, v39);
        v40 = scr_get_white_tex();
        v41 = spr_create(v40, 360, 0, 1, 1, 0, 362, 1280, 2, 0, 0, 16, 16, 255, 128, 64, 255);
        W32(a1 + 428, v41);
        v42 = scr_get_white_tex();
        v43 = spr_create(v42, 360, 0, 1, 1, 0, 680, 1280, 2, 0, 0, 16, 16, 255, 128, 64, 255);
        W32(a1 + 432, v43);
        txt_set_scale(24.0, 32.0);
        txt_set_colour(0, 255, 255, 255, 255);
        txt_set_colour(1, 255, 255, 255, 255);
        v44 = txt_create(0, 240.0, 380.0, 358, 0x254910);
        W32(a1 + 484, v44);
        v45 = txt_create(0, 240.0, 416.0, 358, 0x254920);
        W32(a1 + 488, v45);
        v46 = txt_create(0, 240.0, 452.0, 358, 0x254968);
        W32(a1 + 492, v46);
        v47 = txt_create(0, 240.0, 488.0, 358, 0x2549B0);
        W32(a1 + 496, v47);
        v48 = txt_create(0, 240.0, 524.0, 358, 0x2549F8);
        W32(a1 + 500, v48);
        v49 = txt_create(0, 240.0, 560.0, 358, 0x254A38);
        W32(a1 + 504, v49);
        v50 = txt_create(0, 240.0, 596.0, 358, 0x254A80);
        W32(a1 + 508, v50);
        v51 = txt_create(0, 240.0, 632.0, 358, 0x254AC8);
        W32(a1 + 512, v51);
        txt_hide(I32(a1 + 484));
        txt_hide(I32(a1 + 488));
        txt_hide(I32(a1 + 492));
        txt_hide(I32(a1 + 496));
        txt_hide(I32(a1 + 500));
        txt_hide(I32(a1 + 504));
        txt_hide(I32(a1 + 508));
        txt_hide(I32(a1 + 512));
        W32(a1 + 20, 0);
        scr_fade_colour(0, 0, 0, 255);
        scr_fade_b(350, 20);
        v52 = -1;
        v53 = 2;
        v54 = -1;
        L_88CB4:;
        kt_set_state(v52, v53, v54);
        return;
        L_88FDC:;
        spr_hide(I32(a1 + 424));
        spr_hide(I32(a1 + 428));
        spr_hide(I32(a1 + 432));
        txt_hide(I32(a1 + 484));
        txt_hide(I32(a1 + 488));
        txt_hide(I32(a1 + 492));
        txt_hide(I32(a1 + 496));
        txt_hide(I32(a1 + 500));
        txt_hide(I32(a1 + 504));
        txt_hide(I32(a1 + 508));
        txt_hide(I32(a1 + 512));
        goto L_882D8;
        L_89080:;
        v67 = pad_pressed(0);
        if ((v67 & 64) == 0)
        {
            v70 = I32(a1 + 20);
            if (v70 == 0) goto L_88108;
            if (v70 != 1) goto L_88154;
            goto L_890C8;
        }
        if (I32(a1 + 20) != 1)
        {
            snd_play_auto(0x2548C0, 2, 4, 0, 1);
            W32(a1 + 20, 1);
        }
        L_890C8:;
        v68 = pad_pressed(0);
        if ((v68 & 128) == 0)
        {
            v72 = pad_pressed(0);
            if ((v72 & 32) == 0) goto L_88154;
            if (I32(a1 + 32) == 1) goto L_88154;
            snd_play_auto(0x2548C0, 2, 4, 0, 1);
            W32(a1 + 32, 1);
            goto L_88154;
        }
        if (I32(a1 + 32) == 0) goto L_88154;
        snd_play_auto(0x2548C0, 2, 4, 0, 1);
        W32(a1 + 32, 0);
        goto L_88154;
    }

    static void kt_card_list_screen(int a1)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, cr1 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0;
        int v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, cr2 = 0, v24 = 0, v25 = 0, v26 = 0;
        int v27 = 0, v28 = 0, cr3 = 0, v29 = 0, v30 = 0, v31 = 0, cr4 = 0, v32 = 0, cr5 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0;
        int v38 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0, v51 = 0;
        int v52 = 0, v53 = 0, v54 = 0, v55 = 0, v56 = 0, v57 = 0, v58 = 0, v59 = 0, v60 = 0, v61 = 0, cr6 = 0, v62 = 0, v63 = 0, v64 = 0;
        int v65 = 0, v66 = 0, v67 = 0, v68 = 0, v69 = 0, v70 = 0, v71 = 0, v72 = 0, v73 = 0, v74 = 0, v75 = 0, v76 = 0, v77 = 0, v78 = 0;
        int v79 = 0, v80 = 0, v81 = 0, v82 = 0, v83 = 0, v84 = 0, v85 = 0, v86 = 0, v87 = 0, cr7 = 0;
        int sp = Enter(304);
        v1 = I32(a1 + 4);
        if ((uint)v1 > 5U) goto L_8941C;
        switch (v1)
        {
            case 0:
                goto L_8941C;
            case 1:
                v8 = 0;
                tex_addref(I32(a1 + 280));
                do
                {
                    tex_addref(I32(v8 + a1 + 292));
                    cr1 = Cmp(v8, 56);
                    v8 = v8 + 4;
                } while ((cr1 & 2) == 0);
                v9 = spr_create_from_tex(I32(a1 + 280), 500, 1);
                v10 = a1 + 3816;
                spr_set_wrap_u(v9, 1);
                v11 = 0;
                spr_set_wrap_v(v9, 1);
                spr_set_rect(v9, 0, 0, 1280, 720);
                spr_set_src(v9, 0, 0, 1280, 720);
                spr_set_colour(v9, 255, 255, 255, 255);
                W32(a1 + 364, v9);
                v12 = scr_get_white_tex();
                v13 = spr_create_from_tex(v12, 480, 0);
                spr_set_wrap_u(v13, 1);
                spr_set_wrap_v(v13, 1);
                spr_set_rect(v13, 235, 150, 158, 219);
                spr_set_src(v13, 0, 0, 32, 32);
                spr_set_colour(v13, 255, 0, 0, 255);
                spr_centre_pivot(v13, 0);
                W32(a1 + 372, 0);
                W32(a1 + 368, v13);
                deck_build(0);
                goto L_89744;
            case 2:
                v34 = scr_fade_not_2();
                if ((v34 & 0xFF) == 0) goto L_8941C;
                spr_show(I32(a1 + 368));
                W32(a1 + 64, 0);
                W32(a1 + 52, 0);
                W32(a1 + 60, 2);
                W32(a1 + 56, 0);
                kt_set_state(-1, 3, 0);
                goto L_8941C;
            case 3:
                v33 = I32(a1 + 8);
                if ((uint)v33 > 5U) goto L_8941C;
                switch (v33)
                {
                    case 0:
                        goto L_899C0;
                    case 1:
                        v39 = anim_move_busy(I32(a1 + 3820));
                        if (v39 == 1) goto L_8941C;
                        spr_show(I32(a1 + 368));
                        kt_set_state(-1, -1, 0);
                        goto L_8941C;
                    case 2:
                        goto L_89350;
                    case 3:
                        v40 = tex_is_ready(I32(a1 + 360));
                        if ((v40 & 0xFF) == 0) goto L_8941C;
                        tex_addref(I32(a1 + 360));
                        v41 = spr_create_from_tex(I32(a1 + 360), 460, 1);
                        spr_set_wrap_u(v41, 1);
                        spr_set_wrap_v(v41, 1);
                        spr_set_rect(v41, 640, 360, 436, 610);
                        spr_set_src(v41, 0, 0, 436, 610);
                        spr_set_colour(v41, 255, 255, 255, 255);
                        spr_centre_pivot(v41, 0);
                        W32(a1 + 372, v41);
                        kt_set_state(-1, -1, 4);
                        goto L_8941C;
                    case 4:
                        v42 = pad_pressed(0);
                        v43 = pad_confirm_mask();
                        v44 = pad_cancel_mask();
                        if (((v43 | v44) & v42) == 0) goto L_8941C;
                        spr_delete(I32(a1 + 372));
                        v45 = I32(a1 + 360);
                        W32(a1 + 372, 0);
                        tex_release_sub(v45);
                        kt_set_state(-1, -1, 5);
                        goto L_8941C;
                    case 5:
                        tex_release(I32(a1 + 360));
                        W32(a1 + 360, 0);
                        scr_fade_hide();
                        kt_set_state(-1, -1, 0);
                        goto L_8941C;
                }
                Leave(304); return;
            case 4:
                scr_fade_colour(0, 0, 0, 255);
                scr_fade_a(350, 20);
                kt_set_state(-1, 5, -1);
                goto L_8941C;
            case 5:
                v25 = scr_fade_not_3();
                if ((v25 & 0xFF) == 0) goto L_8941C;
                v26 = a1 + 3820;
                v27 = 0;
                do
                {
                    v28 = I32(v26);
                    if (v28 != 0)
                    {
                        spr_delete(v28);
                        W32(v26, 0);
                    }
                    cr3 = Cmp(v27, 125);
                    v26 = v26 + 8;
                    v27 = v27 + 1;
                } while ((cr3 & 2) == 0);
                v29 = a1 + 364;
                v30 = 0;
                do
                {
                    v31 = I32(v29);
                    if (v31 != 0)
                    {
                        spr_delete(v31);
                        W32(v29, 0);
                    }
                    cr4 = Cmp(v30, 2);
                    v29 = v29 + 4;
                    v30 = v30 + 1;
                } while ((cr4 & 2) == 0);
                v32 = 0;
                tex_release_sub(I32(a1 + 280));
                do
                {
                    tex_release_sub(I32(v32 + a1 + 292));
                    cr5 = Cmp(v32, 56);
                    v32 = v32 + 4;
                } while ((cr5 & 2) == 0);
                kt_set_state(3, 1, 0);
                goto L_8941C;
        }
        Leave(304); return;
        L_89350:;
        card_slot_to_record(I32(a1 + 52), sp + 112, sp + 116);
        v2 = I32(sp + 116);
        v3 = I32(sp + 112) * 196 + 2812120;
        if ((v2 & 1) != 0) goto L_89E18;
        if ((v2 & 2) != 0)
        {
            v62 = I32(0x290800);
            v4 = sp + 120;
            goto L_89E20;
        }
        if ((v2 & 4) != 0)
        {
            v62 = I32(0x290804);
            v4 = sp + 120;
            goto L_89E20;
        }
        v4 = sp + 120;
        if ((v2 & 8) != 0)
        {
            v62 = I32(0x290808);
            goto L_89E20;
        }
        L_893B0:;
        v5 = v4;
        strcat(v4, v3 + 28);
        v6 = I32(v3 + 4);
        if (v6 == 1)
        {
            v66 = strlen(v5);
            v67 = I32(0x29080C);
            goto L_89E80;
        }
        if (v6 == 2)
        {
            v66 = strlen(v5);
            v67 = I32(2689040);
            goto L_89E80;
        }
        if (v6 == 3)
        {
            v66 = strlen(v5);
            v67 = I32(0x290814);
            goto L_89E80;
        }
        if (v6 == 4) goto L_89E70;
        L_893F0:;
        v7 = tex_load(v4, 15);
        W32(a1 + 360, v7);
        if (v7 != 0)
        {
            kt_set_state(-1, -1, 3);
        }
        L_8941C:;
        Leave(304);
        return;
        L_895FC:;
        v14 = 211;
        v15 = 0;
        v16 = 211;
        L_89608:;
        v17 = I32(v18 * 196 + 0x2AE8DC) * 150 + v15 - 150;
        v19 = spr_create_from_tex(I32(a1 + I32(v18 * 196 + 2812140) * 4 + 260), 470, 1);
        spr_set_wrap_u(v19, 1);
        spr_set_wrap_v(v19, 1);
        v20 = v11 / 6;
        v21 = v11 - v20 * 6;
        spr_set_rect(v19, (short)(v21 * 160 + 235), (short)(v20 * 220 + 150), 150, 211);
        spr_set_src(v19, v17 + U16(v18 * 196 + 0x2AE8F0) & 0xFFFF, v16 + U16(v18 * 196 + 0x2AE8F2) & 0xFFFF, 150, 211);
        v22 = deck_test_bit(0, v23);
        if (v22 == 1)
        {
            spr_set_colour(v19, 255, 255, 255, 255);
            goto L_89720;
        }
        spr_set_colour(v19, 16, 16, 16, 255);
        L_89720:;
        spr_centre_pivot(v19, 0);
        cr2 = Cmp(v11, 125);
        W32(v10 + 4, v19);
        v11 = v11 + 1;
        if ((cr2 & 2) != 0)
        {
            scr_fade_colour(0, 0, 0, 255);
            scr_fade_b(350, 20);
            kt_set_state(-1, 2, -1);
            goto L_8941C;
        }
        v10 = v10 + 8;
        L_89744:;
        v23 = v11;
        card_slot_to_record(v11, sp + 112, sp + 116);
        v18 = I32(sp + 112);
        v24 = I32(sp + 116);
        if ((v24 & 1) != 0) goto L_895FC;
        if ((v24 & 2) == 0)
        {
            if ((v24 & 4) != 0)
            {
                v14 = 211;
                v15 = 600;
                v16 = 211;
                goto L_89608;
            }
            v15 = v17;
            v16 = v14;
            if ((v24 & 8) == 0) goto L_89608;
            v14 = 0;
            v15 = 0;
            v16 = 0;
            goto L_89608;
        }
        v14 = 0;
        v15 = 600;
        v16 = 0;
        goto L_89608;
        L_899C0:;
        v35 = I32(a1 + 64) + 1;
        v36 = v35 % 256;
        W32(a1 + 64, v36);
        if (v36 > 127)
        {
            spr_set_colour(I32(a1 + 368), 255, ~v36 & 0xFF, 0, 255);
            goto L_89A00;
        }
        spr_set_colour(I32(a1 + 368), 255, v36 & 0xFF, 0, 255);
        L_89A00:;
        v37 = pad_pressed(0);
        v38 = pad_cancel_mask();
        if ((v37 & v38) != 0)
        {
            spr_hide(I32(a1 + 368));
            snd_play_auto(0x254AE8, 2, 4, 0, 1);
            kt_set_state(-1, 4, -1);
            goto L_8941C;
        }
        v46 = I32(a1 + 52);
        v47 = pad_pressed(0);
        v48 = pad_confirm_mask();
        if ((v47 & v48) != 0)
        {
            v49 = deck_test_bit(0, v46);
            if (v49 == 1)
            {
                scr_fade_colour(0, 0, 0, 128);
                scr_fade_out(460);
                snd_play_auto(0x2548A8, 2, 4, 0, 1);
                kt_set_state(-1, -1, 2);
                goto L_8941C;
            }
        }
        v50 = I32(a1 + 52) / 6;
        v51 = pad_repeat(0, 0);
        if ((v51 & 16) == 0)
        {
            v77 = pad_repeat(0, 0);
            if ((v77 & 64) == 0) goto L_89C84;
            if (v50 > 19) goto L_89C84;
            v46 = v46 + 6;
            goto L_89C84;
        }
        if (v50 > 0)
        {
            v46 = v46 - 6;
        }
        L_89C84:;
        v52 = pad_repeat(0, 0);
        if ((v52 & 128) == 0)
        {
            v75 = pad_repeat(0, 0);
            if ((v75 & 32) == 0) goto L_89CCC;
            v76 = v46 / 6;
            if (v46 - v76 * 6 == 5) goto L_89CCC;
            if (v46 > 124) goto L_89CCC;
            v46 = v46 + 1;
            goto L_89CCC;
        }
        v53 = v46 / 6;
        if (v46 != v53 * 6)
        {
            v46 = v46 - 1;
        }
        L_89CCC:;
        if (I32(a1 + 52) == v46) goto L_8941C;
        snd_play_auto(0x2548C0, 2, 4, 0, 1);
        W32(a1 + 52, v46);
        v54 = v46 / 6;
        if (v50 == v54)
        {
            v80 = v46 - v50 * 6;
            spr_set_pos(I32(a1 + 368), (short)(v80 * 160 + 235), (short)(v50 * 220 + I32(a1 + 56) * -220 + 150));
            goto L_8941C;
        }
        if (v54 == 0)
        {
            spr_set_pos(I32(a1 + 368), (short)(v46 * 160 + 235), 150);
            goto L_8941C;
        }
        if (v54 == 20)
        {
            v79 = v46 - 120;
            spr_set_pos(I32(a1 + 368), (short)(v79 * 160 + 235), 590);
            goto L_8941C;
        }
        if (v50 == 0) goto L_89F94;
        if (v50 == 20) goto L_89F94;
        if (v50 >= v54)
        {
            v81 = a1 + 3816;
            v82 = I32(a1 + 60);
            v83 = 0;
            v84 = I32(a1 + 56) - 1;
            W32(a1 + 56, v84);
            W32(a1 + 60, v82 - 1);
            goto L_8A0E8;
        }
        v55 = a1 + 3816;
        v56 = I32(a1 + 60);
        v57 = 0;
        v58 = I32(a1 + 56) + 1;
        W32(a1 + 56, v58);
        W32(a1 + 60, v56 + 1);
        goto L_89D60;
        L_89D5C:;
        v58 = I32(a1 + 56);
        L_89D60:;
        v59 = I32(v55 + 4);
        v55 = v55 + 8;
        v60 = v57 / 6;
        v61 = v57 - v60 * 6;
        anim_move(v59, (short)(v61 * 160 + 235), (short)(v60 * 220 + v58 * -220 + 150), 0, 5, 0);
        cr6 = Cmp(v57, 125);
        v57 = v57 + 1;
        if ((cr6 & 2) == 0) goto L_89D5C;
        L_89DD4:;
        spr_hide(I32(a1 + 368));
        kt_set_state(-1, -1, 1);
        goto L_8941C;
        L_89E18:;
        v62 = I32(2689020);
        v4 = sp + 120;
        L_89E20:;
        v63 = U8(v62 + 1);
        v64 = U8(v62 + 2);
        v65 = U8(v62 + 3);
        W8(v4, U8(v62));
        W8(v4 + 1, v63);
        W8(v4 + 2, v64);
        W8(v4 + 3, v65);
        W8(v4 + 4, U8(v62 + 4));
        goto L_893B0;
        L_89E70:;
        v66 = strlen(v5);
        v67 = I32(0x290818);
        L_89E80:;
        v68 = v66 + v4;
        v69 = U8(v67 + 1);
        v70 = U8(v67 + 2);
        v71 = U8(v67 + 3);
        W8(v68, U8(v67));
        W8(v68 + 1, v69);
        W8(v68 + 2, v70);
        W8(v68 + 3, v71);
        v72 = U8(v67 + 5);
        v73 = U8(v67 + 6);
        v74 = U8(v67 + 7);
        W8(v68 + 4, U8(v67 + 4));
        W8(v68 + 5, v72);
        W8(v68 + 6, v73);
        W8(v68 + 7, v74);
        W8(v68 + 8, U8(v67 + 8));
        goto L_893F0;
        L_89F94:;
        v78 = v46 - v54 * 6;
        spr_set_pos(I32(a1 + 368), (short)(v78 * 160 + 235), 370);
        goto L_8941C;
        L_8A0E4:;
        v84 = I32(a1 + 56);
        L_8A0E8:;
        v85 = I32(v81 + 4);
        v81 = v81 + 8;
        v86 = v83 / 6;
        v87 = v83 - v86 * 6;
        anim_move(v85, (short)(v87 * 160 + 235), (short)(v86 * 220 + v84 * -220 + 150), 0, 5, 0);
        cr7 = Cmp(v83, 125);
        v83 = v83 + 1;
        if ((cr7 & 2) == 0) goto L_8A0E4;
        goto L_89DD4;
    }
}
