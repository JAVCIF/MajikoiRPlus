#pragma warning disable CS0162, CS0164, CS0168, CS0219
namespace MajikoiRPlus.CardBattle;

public static partial class Kt
{
    static void cutin_clear()
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0;
        v1 = kt_game();
        W32(v1 + 3080, 0);
        v2 = v1 + 3080;
        v3 = I32(v2 + 12);
        W32(v2 + 4, 0);
        W32(v2 + 8, 0);
        if (v3 != 0)
        {
            spr_delete(v3);
            W32(v2 + 12, 0);
        }
        v4 = I32(v2 + 16);
        if (v4 != 0)
        {
            spr_delete(v4);
            W32(v2 + 16, 0);
        }
    }

    static void cutin_start(int a1)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0;
        v1 = kt_game();
        W32(v1 + 3080, a1);
        v2 = v1 + 3080;
        v3 = I32(v2 + 12);
        W32(v2 + 8, 0);
        W32(v2 + 4, 1);
        if (v3 != 0)
        {
            spr_delete(v3);
            W32(v2 + 12, 0);
        }
        v4 = I32(v2 + 16);
        if (v4 != 0)
        {
            spr_delete(v4);
            W32(v2 + 16, 0);
        }
    }

    static void sprites_free()
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0;
        v1 = 0x3065B4;
        do
        {
            v2 = v1;
            v1 = v1 + 4;
            v3 = I32(v2);
            if (v3 != 0)
            {
                txt_delete(v3);
            }
        } while (v1 != 0x3065C8);
        do
        {
            v4 = v1;
            v1 = v1 + 4;
            v5 = I32(v4);
            if (v5 != 0)
            {
                spr_delete(v5);
            }
        } while (v1 != 0x3065DC);
        memset(0x306304, 0, 732);
    }

    static void sprites_create()
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0;
        memset(0x306304, 0, 732);
        v1 = scr_get_white_tex();
        v2 = spr_create(v1, 360, 0, 1, 1, 0, 0, 0, 0, 0, 0, 16, 16, 0, 0, 0, 160);
        W32(0x3065C8, v2);
        v3 = scr_get_white_tex();
        v4 = spr_create(v3, 360, 0, 1, 1, 0, 0, 0, 0, 0, 0, 16, 16, 255, 128, 64, 255);
        W32(0x3065CC, v4);
        v5 = scr_get_white_tex();
        v6 = spr_create(v5, 360, 0, 1, 1, 0, 0, 0, 0, 0, 0, 16, 16, 255, 128, 64, 255);
        W32(0x3065D0, v6);
        v7 = scr_get_white_tex();
        v8 = spr_create(v7, 359, 0, 1, 1, 0, 0, 0, 0, 0, 0, 16, 16, 255, 255, 255, 255);
        W32(0x3065D4, v8);
        v9 = scr_get_white_tex();
        v10 = spr_create(v9, 359, 0, 1, 1, 0, 0, 0, 0, 0, 0, 16, 16, 255, 255, 255, 255);
        W32(3171800, v10);
        spr_set_corner_colour(I32(0x3065D4), 0, 255, 192, 192, 0);
        spr_set_corner_colour(I32(0x3065D4), 1, 255, 192, 192, 0);
        spr_set_corner_colour(I32(0x3065D4), 2, 255, 192, 192, 255);
        spr_set_corner_colour(I32(0x3065D4), 3, 255, 192, 192, 255);
        spr_set_corner_colour(I32(3171800), 0, 255, 192, 192, 255);
        spr_set_corner_colour(I32(3171800), 1, 255, 192, 192, 255);
        spr_set_corner_colour(I32(3171800), 2, 255, 192, 192, 0);
        spr_set_corner_colour(I32(3171800), 3, 255, 192, 192, 0);
        W8(0x306333, -1);
        W8(0x306332, -128);
        W8(0x30632C, -1);
        W8(0x30632D, -1);
        W8(0x30632E, -1);
        W8(0x30632F, -1);
        W8(3171120, -128);
        W8(0x306331, -128);
        W32(0x306324, 24);
        W32(0x306328, 32);
    }

    static void draw_cell_overlays()
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, cr1 = 0, v12 = 0, v13 = 0;
        int cr2 = 0, cr3 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0;
        int v26 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0;
        double x1 = 0, x2 = 0, x3 = 0, x4 = 0, x5 = 0, x6 = 0;
        int sp = Enter(240);
        v1 = kt_game();
        v2 = 0;
        txt_set_scale(22.0, 30.0);
        txt_set_colour(0, 255, 255, 255, 255);
        txt_set_colour(1, 255, 255, 255, 255);
        L_84930:;
        v3 = 0;
        v4 = v2 * 200;
        v5 = v2 * 20 + v1 + 2648;
        v6 = v5 + 200;
        v7 = v5 + 100;
        L_84950:;
        v8 = v3 * 32;
        v9 = v3 * 8;
        v10 = I32(v9 + v8 + v4 + v1 + 316);
        if ((uint)v10 <= 6U)
        {
            switch (v10)
            {
                case 0:
                    goto L_849B0;
                case 1:
                    goto L_84AA4;
                case 2:
                    v14 = v6;
                    v15 = 255;
                    v16 = 176;
                    v17 = 176;
                    goto L_84AB4;
                case 3:
                    v14 = v6;
                    v15 = 255;
                    v16 = 255;
                    v17 = 96;
                    goto L_84AB4;
                case 4:
                    v14 = v6;
                    v15 = 255;
                    v16 = 255;
                    v17 = 176;
                    goto L_84AB4;
                case 5:
                    v22 = v6;
                    v23 = 255;
                    v24 = 176;
                    goto L_84BCC;
                case 6:
                    goto L_84BC0;
            }
            Leave(240); return;
        L_849B0:;
            spr_hide(I32(v6));
        }
        L_849C0:;
        v11 = I32(v9 + v8 + v4 + v1 + 316);
        cr1 = Cmp(v11, 3);
        if (v11 == 3) goto L_84ADC;
        L_849CC:;
        if ((cr1 & 4) != 0)
        {
            if ((uint)(v11 - 5) > 1U) goto L_849D8;
            v27 = v7;
            v28 = I32(v7);
            if (v28 != 0)
            {
                txt_delete(v28);
                W32(v27, 0);
            }
            spr_get_pos(I32(v6), sp + 112, sp + 114);
            if (I32(v9 + v8 + v4 + v1 + 316) == 5)
            {
                txt_set_colour(0, 255, 96, 96, 255);
                txt_set_colour(1, 255, 96, 96, 255);
                v37 = U16(sp + 114);
                W64(sp + 128, (long)(short)U16(sp + 112));
                x6 = F64(sp + 128);
                W64(sp + 128, (long)(short)v37);
                v38 = txt_create(0, (float)(double)Bits(x6), (float)(double)I64(sp + 128), 468, 0x2548F8);
                W32(v27, v38);
                goto L_849FC;
            }
            txt_set_colour(0, 255, 255, 96, 255);
            txt_set_colour(1, 255, 255, 96, 255);
            v29 = U16(sp + 114);
            W64(sp + 128, (long)(short)U16(sp + 112));
            x2 = F64(sp + 128);
            W64(sp + 128, (long)(short)v29);
            v30 = txt_create(0, (float)(double)Bits(x2), (float)(double)I64(sp + 128), 468, 0x254900);
            W32(v27, v30);
            goto L_849FC;
        }
        if (v11 == 1) goto L_84ADC;
        L_849D8:;
        v12 = v7;
        v13 = I32(v7);
        if (v13 != 0)
        {
            txt_delete(v13);
            W32(v12, 0);
        }
        L_849FC:;
        cr2 = Cmp(v3, 4);
        v7 = v7 + 4;
        v6 = v6 + 4;
        v3 = v3 + 1;
        if ((cr2 & 2) == 0) goto L_84950;
        cr3 = Cmp(v2, 4);
        v2 = v2 + 1;
        if ((cr3 & 2) == 0) goto L_84930;
        txt_set_colour(0, 255, 255, 255, 255);
        txt_set_colour(1, 128, 128, 128, 255);
        txt_set_scale(30.0, 40.0);
        Leave(240);
        return;
        L_84AA4:;
        v14 = v6;
        v15 = 255;
        v16 = 96;
        v17 = 96;
        L_84AB4:;
        spr_set_colour(I32(v14), v15, v16, v17, 255);
        spr_show(I32(v14));
        v11 = I32(v9 + v8 + v4 + v1 + 316);
        cr1 = Cmp(v11, 3);
        if (v11 != 3) goto L_849CC;
        L_84ADC:;
        v18 = v7;
        card_slot_to_record(I32(v9 + v8 + v4 + v1 + 320), sp + 120, sp + 116);
        v19 = I32(v7);
        if (v19 != 0)
        {
            txt_delete(v19);
            W32(v18, 0);
        }
        spr_get_pos(I32(v6), sp + 112, sp + 114);
        txt_set_colour(0, 255, 255, 255, 255);
        txt_set_colour(1, 255, 255, 255, 255);
        v20 = I32(sp + 116);
        W32(v6 - 200, v20);
        if ((v20 & 1) != 0)
        {
            v31 = U16(sp + 114);
            W64(sp + 128, (long)(short)U16(sp + 112));
            x3 = F64(sp + 128);
            W64(sp + 128, (long)(short)v31);
            v32 = txt_create(0, (float)(double)Bits(x3), (float)(double)I64(sp + 128), 468, 0x2548D8);
            v21 = v32;
            W32(v18, v32);
            goto L_849FC;
        }
        if ((v20 & 2) != 0)
        {
            v33 = U16(sp + 114);
            W64(sp + 128, (long)(short)U16(sp + 112));
            x4 = F64(sp + 128);
            W64(sp + 128, (long)(short)v33);
            v34 = txt_create(0, (float)(double)Bits(x4), (float)(double)I64(sp + 128), 468, 0x2548E0);
            v21 = v34;
            W32(v18, v34);
            goto L_849FC;
        }
        if ((v20 & 4) != 0)
        {
            v35 = U16(sp + 114);
            W64(sp + 128, (long)(short)U16(sp + 112));
            x5 = F64(sp + 128);
            W64(sp + 128, (long)(short)v35);
            v36 = txt_create(0, (float)(double)Bits(x5), (float)(double)I64(sp + 128), 468, 0x2548E8);
            v21 = v36;
            W32(v18, v36);
            goto L_849FC;
        }
        if ((v20 & 8) != 0)
        {
            v25 = U16(sp + 114);
            W64(sp + 128, (long)(short)U16(sp + 112));
            x1 = F64(sp + 128);
            W64(sp + 128, (long)(short)v25);
            v26 = txt_create(0, (float)(double)Bits(x1), (float)(double)I64(sp + 128), 468, 0x2548F0);
            v21 = v26;
            W32(v18, v26);
            goto L_849FC;
        }
        W32(v18, v21);
        goto L_849FC;
        L_84BC0:;
        v22 = v6;
        v23 = 255;
        v24 = 255;
        L_84BCC:;
        spr_set_colour(I32(v22), v23, v24, 176, 96);
        spr_show(I32(v22));
        goto L_849C0;
    }

    static void draw_board_quads(double f1)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, cr1 = 0, cr2 = 0, v12 = 0;
        int v13 = 0, v14 = 0, cr3 = 0, cr4 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0;
        int v25 = 0, v26 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, cr5 = 0, cr6 = 0, v36 = 0;
        int v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0;
        double x1 = 0;
        int sp = Enter(288);
        v1 = kt_game();
        v2 = v1 + 312;
        if (I32(v2 + 28) == 0) goto L_85154;
        v3 = 0;
        v4 = 20;
        L_84F40:;
        if ((uint)v3 <= 5U)
        {
            switch (v3)
            {
                case 0:
                    v9 = 428;
                    x1 = 153.0;
                    v7 = 153;
                    v6 = 85;
                    v5 = 85;
                    goto L_84F94;
                case 1:
                    v9 = 405;
                    x1 = 201.0;
                    v7 = 201;
                    v6 = 94;
                    v5 = 94;
                    goto L_84F94;
                case 2:
                    v9 = 373;
                    x1 = 260.0;
                    v7 = 260;
                    v6 = 107;
                    v5 = 107;
                    goto L_84F94;
                case 3:
                    v9 = 333;
                    x1 = 340.0;
                    v7 = 340;
                    v6 = 123;
                    v5 = 123;
                    goto L_84F94;
                case 4:
                    v9 = 278;
                    x1 = 443.0;
                    v7 = 443;
                    v6 = 145;
                    v5 = 145;
                    goto L_84F94;
                case 5:
                    v9 = 203;
                    x1 = 592.0;
                    v7 = 592;
                    v6 = 175;
                    v5 = 175;
                    goto L_84F94;
            }
            Leave(288); return;
        }
        v5 = v6;
        x1 = (float)(double)(long)(short)v7;
        L_84F94:;
        v8 = v9;
        v10 = 0;
        v11 = (short)v7;
        cr1 = Cmp(v3, 4);
        cr2 = Cmp(v3, 0);
        v12 = v3 * 200 + v2 - 168;
        W32(sp + 112, F2I((float)(x1 - (float)(f1 * (float)(double)v4))));
        v13 = (short)U16(sp + 114);
        L_84FE4:;
        v14 = v8 + v5;
        if ((cr1 & 4) == 0) goto L_851BC;
        if ((cr2 & 2) == 0) goto L_85220;
        L_84FF4:;
        cr3 = Cmp(v10, 4);
        v12 = v12 + 40;
        v8 = v14;
        v10 = v10 + 1;
        if ((cr3 & 2) == 0) goto L_84FE4;
        cr4 = Cmp(v3, 5);
        v4 = v4 + 4;
        v9 = v5 + v9 + v5 * 4;
        v3 = v3 + 1;
        if ((cr4 & 2) == 0) goto L_84F40;
        v15 = 0;
        do
        {
            v16 = 0;
            v17 = v15 * 200;
            do
            {
                v18 = v16 * 32;
                v19 = v16 * 8;
                v20 = I32(v2 + (v19 + v18 + v17) + 32);
                v21 = I32(v2 + (v19 + v18 + v17) + 28);
                v22 = I32(v2 + (v19 + v18 + v17) + 36);
                v23 = U16(v21 + 16);
                v24 = U16(v21 + 24);
                v25 = U16(v20 + 20);
                v26 = U16(v20 + 28);
                v27 = U16(v21 + 28);
                v28 = U16(v21 + 20);
                spr_set_corner0(v22, (short)U16(v20 + 16), (short)U16(v20 + 24));
                spr_set_corner1(v22, (short)v23, (short)v24);
                spr_set_corner2(v22, (short)v25, (short)v26);
                spr_set_corner3(v22, (short)v28, (short)v27);
                v29 = I32(v2 + (v19 + v18 + v17) + 40);
                v30 = U16(v20 + 18);
                v31 = U16(v20 + 26);
                v32 = U16(v20 + 30);
                v33 = U16(v21 + 22);
                v34 = U16(v20 + 22);
                v35 = U16(v21 + 30);
                spr_set_corner0(v29, (short)U16(v21 + 18), (short)U16(v21 + 26));
                spr_set_corner1(v29, (short)v30, (short)v31);
                spr_set_corner2(v29, (short)v33, (short)v35);
                spr_set_corner3(v29, (short)v34, (short)v32);
                cr5 = Cmp(v16, 4);
                v16 = v16 + 1;
            } while ((cr5 & 2) == 0);
            cr6 = Cmp(v15, 4);
            v15 = v15 + 1;
        } while ((cr6 & 2) == 0);
        L_85154:;
        Leave(288);
        return;
        L_851BC:;
        v36 = (short)v8;
        v37 = (short)v14;
        v38 = I32(v12 + 196);
        spr_set_corner0(v38, v36, v13);
        spr_set_corner1(v38, v37, v13);
        spr_set_corner2(v38, v36, v11);
        spr_set_corner3(v38, v37, v11);
        if ((cr2 & 2) != 0) goto L_84FF4;
        L_85220:;
        v39 = (short)v8;
        v40 = (short)v14;
        v41 = I32(v12);
        spr_set_corner0(v41, v39, v13);
        spr_set_corner1(v41, v40, v13);
        spr_set_corner2(v41, v39, v11);
        spr_set_corner3(v41, v40, v11);
        goto L_84FF4;
    }

    static void draw_range_preview(int a1, int a2, int a3, int a4, int a5)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, cr1 = 0, cr2 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0;
        int cr3 = 0, cr4 = 0, cr5 = 0, v13 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, cr6 = 0, cr7 = 0, v20 = 0, v21 = 0;
        int v22 = 0, v23 = 0, v24 = 0, v25 = 0, cr8 = 0, cr9 = 0, v26 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0;
        int v34 = 0, v35 = 0, v36 = 0, cr10 = 0, cr11 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0, v43 = 0;
        int sp = Enter(224);
        v1 = 0;
        v2 = kt_state();
        v3 = kt_game();
        do
        {
            v4 = 0;
            v5 = v1 * 200 + v3 + 1340;
            do
            {
                v6 = v5;
                v5 = v5 + 40;
                v7 = I32(v6);
                if (v7 != 0)
                {
                    spr_hide(v7);
                }
                cr1 = Cmp(v4, 4);
                v4 = v4 + 1;
            } while ((cr1 & 2) == 0);
            cr2 = Cmp(v1, 4);
            v1 = v1 + 1;
        } while ((cr2 & 2) == 0);
        v8 = 0;
        do
        {
            v9 = 0;
            v10 = v8 * 36 + v3 + 2324;
            do
            {
                v11 = v10;
                v10 = v10 + 4;
                v12 = I32(v11);
                if (v12 != 0)
                {
                    spr_hide(v12);
                }
                cr3 = Cmp(v9, 8);
                v9 = v9 + 1;
            } while ((cr3 & 2) == 0);
            cr4 = Cmp(v8, 8);
            v8 = v8 + 1;
        } while ((cr4 & 2) == 0);
        if (a2 == 1)
        {
            v37 = I32(v3 + (a5 * 40 + a4 * 200) + 1340);
            if (v37 != 0)
            {
                spr_show(v37);
            }
            v38 = I32(v3 + (a3 * 20 + a1 * 124) + 92);
            v39 = v38 * 20 + 2811800;
            if (I32(v39) <= 0) goto L_86FC4;
            v40 = 0;
            do
            {
                v41 = v40 + v39;
                v40 = v40 + 1;
                v42 = a4 + (sbyte)U8(v41 + 12) + 2;
                v43 = I32(v3 + (v42 * 9 + (sbyte)U8(v41 + 4) + a5) * 4 + 2332);
                if (v43 != 0)
                {
                    spr_show(v43);
                }
            } while (I32(v39) > v40);
            goto L_86FC4;
        }
        if (a2 == 2) goto L_87010;
        cr5 = Cmp(a2, 0);
        if (a2 == 0) goto L_87014;
        L_86FC4:;
        L_86FC8:;
        Leave(224);
        return;
        L_87010:;
        cr5 = Cmp(a2, 0);
        L_87014:;
        v13 = -1;
        v14 = 3;
        if (a1 == 0)
        {
            v13 = -64;
            v14 = 0;
        }
        v15 = 0;
        do
        {
            v16 = 0;
            v17 = v15 * 200 + v3 + 1340;
            do
            {
                v18 = v17;
                v17 = v17 + 40;
                v19 = I32(v18);
                if (v19 != 0)
                {
                    spr_delete(v19);
                    W32(v18, 0);
                }
                cr6 = Cmp(v16, 4);
                v16 = v16 + 1;
            } while ((cr6 & 2) == 0);
            cr7 = Cmp(v15, 4);
            v15 = v15 + 1;
        } while ((cr7 & 2) == 0);
        v20 = 0;
        do
        {
            v21 = 0;
            v22 = v20 * 36 + v3 + 2324;
            do
            {
                v23 = v22;
                v24 = v13 & 0xFF;
                v25 = I32(v22);
                v22 = v22 + 4;
                if (v25 != 0)
                {
                    spr_set_colour(v25, 255, v24, 192, 64);
                    spr_hide(I32(v23));
                }
                cr8 = Cmp(v21, 8);
                v21 = v21 + 1;
            } while ((cr8 & 2) == 0);
            cr9 = Cmp(v20, 8);
            v20 = v20 + 1;
        } while ((cr9 & 2) == 0);
        if ((cr5 & 2) != 0) goto L_86FC4;
        if (a3 < 0) goto L_86FC8;
        v26 = v13 & 0xFF;
        v27 = v14;
        v28 = 0;
        spr_get_src(I32(a3 * 20 + a1 * 124 + v3 + 100), sp + 112, sp + 114, sp + 116, sp + 118);
        do
        {
            v29 = 0;
            v30 = v28 * 200;
            do
            {
                v31 = I32(a3 * 20 + a1 * 124 + v3 + 104);
                v32 = v29 * 32;
                v33 = v29 * 8;
                v34 = I32(v31 + 20);
                W32(v33 + v32 + v30 + v3 + 1332, v31);
                v35 = I32(v2 + v34 * 4 + 260);
                W32(v33 + v32 + v30 + v3 + 1336, v35);
                v36 = spr_create_from_tex(v35, 460, 0);
                W32(v33 + v32 + v30 + v3 + 1340, v36);
                spr_set_wrap_u(v36, 1);
                spr_set_wrap_v(I32(v33 + v32 + v30 + v3 + 1340), 1);
                spr_set_rect(I32(v33 + v32 + v30 + v3 + 1340), 0, 0, 150, 211);
                spr_set_src(I32(v33 + v32 + v30 + v3 + 1340), U16(sp + 112), U16(sp + 114), 150, 211);
                spr_set_colour(I32(v33 + v32 + v30 + v3 + 1340), 255, v26, 192, 128);
                spr_set_blend(I32(v33 + v32 + v30 + v3 + 1340), v27);
                cr10 = Cmp(v29, 4);
                v29 = v29 + 1;
            } while ((cr10 & 2) == 0);
            cr11 = Cmp(v28, 4);
            v28 = v28 + 1;
        } while ((cr11 & 2) == 0);
        goto L_86FC4;
    }

    static void draw_cursor_glow()
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, cr1 = 0, v11 = 0, v12 = 0, v13 = 0;
        int v14 = 0, v15 = 0, v16 = 0, cr2 = 0, cr3 = 0;
        v1 = kt_game();
        v2 = 1;
        v3 = I32(v1 + 12);
        if ((uint)(I32(v1 + v3 * 20 + 88) - 117) > 8U)
        {
            v2 = 0;
        }
        v4 = 0;
        do
        {
            v5 = v4 * 4;
            v6 = v1 + (v5 + v4 * 16) + 2948;
            v7 = v5 + v4 * 32 + v1 + 2404;
            v8 = 0;
            v9 = v4 * 200 + v1 + 1340;
            goto L_87438;
        L_87408:;
            spr_set_colour(I32(v10), 255, 96, 96, 255);
            spr_show(I32(v10));
        L_87420:;
            cr1 = Cmp(v8, 4);
            v9 = v9 + 40;
            v6 = v6 + 4;
            v7 = v7 + 4;
            v8 = v8 + 1;
            if ((cr1 & 2) != 0) goto L_87500;
        L_87438:;
            do
            {
                v10 = v6;
                v11 = spr_is_visible(I32(v9));
                v12 = v7;
                if ((v11 & 0xFF) != 0) goto L_87408;
                v13 = v6;
                v14 = spr_is_visible(I32(v12));
                if ((v14 & 0xFF) == 0)
                {
                    spr_hide(I32(v13));
                    goto L_87420;
                }
                spr_set_colour(I32(v13), 255, 176, 176, 255);
                spr_show(I32(v13));
                if (v2 != 1) goto L_87420;
                v15 = title_blink_counter();
                v9 = v9 + 40;
                v16 = title_half_timer();
                v6 = v6 + 4;
                v7 = v7 + 4;
                spr_set_alpha(I32(v13), Div(v15 * 79, v16) + 176 & 0xFF);
                cr2 = Cmp(v8, 4);
                v8 = v8 + 1;
            } while ((cr2 & 2) == 0);
        L_87500:;
            cr3 = Cmp(v4, 4);
            v4 = v4 + 1;
        } while ((cr3 & 2) == 0);
    }

    static void draw_board()
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, cr1 = 0, cr2 = 0, v26 = 0;
        int v27 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, cr3 = 0, cr4 = 0;
        double x1 = 0, x2 = 0, x3 = 0;
        v1 = kt_game();
        v2 = v1 + 2320;
        v3 = v1 + 312;
        v4 = v1 + 1316;
        v5 = kt_state();
        v6 = board_count_side(0);
        v7 = v6 * 15;
        spr_set_rect(I32(v5 + 376), (short)(568 - v7), 57, (short)v7, 45);
        spr_set_rect(I32(v5 + 384), (short)(558 - v7), 57, 20, 45);
        if (v6 != 0)
        {
            spr_show(I32(v5 + 376));
            spr_show(I32(v5 + 384));
            goto L_8792C;
        }
        spr_hide(I32(v5 + 376));
        spr_hide(I32(v5 + 384));
        L_8792C:;
        v8 = board_count_side(1);
        v9 = v8 * 15;
        spr_set_rect(I32(v5 + 380), 713, 57, (short)v9, 45);
        spr_set_rect(I32(v5 + 388), (short)(v9 + 703), 57, 20, 45);
        if (v8 != 0)
        {
            spr_show(I32(v5 + 380));
            spr_show(I32(v5 + 388));
            goto L_8799C;
        }
        spr_hide(I32(v5 + 380));
        spr_hide(I32(v5 + 388));
        L_8799C:;
        if (I32(v3) == 0)
        {
            if (I32(v4) == 0)
            {
                if (I32(v2) != 0) goto L_879B4;
                goto L_87C48;
            }
        }
        L_879B4:;
        v10 = I32(v1 + 8);
        v11 = 0;
        v12 = 297;
        v13 = 410 - v10 * 6;
        x1 = (float)(double)v10;
        x2 = (float)((float)((float)(x1 * 0.699999988079071) / 20.0) + 0.800000011920929);
        x3 = (float)((float)(x1 * -0.3700000047683716) / 20.0);
        while (true)
        {
            v14 = 0;
            v15 = 212;
            v16 = v11 * 200;
            v17 = v16 + 16;
            v18 = v4 + v17 + 8;
            v19 = v3 + v17 + 8;
            do
            {
                v20 = v14 * 32;
                v21 = v14 * 8;
                v22 = I32(v19);
                v19 = v19 + 40;
                if (v22 != 0)
                {
                    spr_set_rect(I32(v3 + (v21 + v20 + v16) + 24), 640, (short)v13, 85, 119);
                    spr_set_scale(I32(v3 + (v21 + v20 + v16) + 24), x2, 0.800000011920929);
                    spr_set_rotation(I32(v3 + (v21 + v20 + v16) + 24), x3, 0.0, 0.0);
                    spr_set_pivot(I32(v3 + (v21 + v20 + v16) + 24), (short)v15, (short)v12);
                }
                v23 = v14 * 32;
                v24 = v14 * 8;
                v25 = I32(v18);
                v18 = v18 + 40;
                if (v25 != 0)
                {
                    spr_set_rect(I32(v4 + (v24 + v23 + v16) + 24), 640, (short)v13, 85, 119);
                    spr_set_scale(I32(v4 + (v24 + v23 + v16) + 24), x2, 0.800000011920929);
                    spr_set_rotation(I32(v4 + (v24 + v23 + v16) + 24), x3, 0.0, 0.0);
                    spr_set_pivot(I32(v4 + (v24 + v23 + v16) + 24), (short)v15, (short)v12);
                }
                cr1 = Cmp(v14, 4);
                v15 = v15 - 85;
                v14 = v14 + 1;
            } while ((cr1 & 2) == 0);
            cr2 = Cmp(v11, 4);
            v11 = v11 + 1;
            if ((cr2 & 2) != 0) goto L_87B64;
            v12 = v12 - 119;
        }
        L_87B64:;
        v26 = 0;
        v27 = 535;
        while (true)
        {
            v28 = 0;
            v29 = 382;
            v30 = v2 + v26 * 36 + 4;
            do
            {
                v31 = v26 * 9 + v28;
                v32 = I32(v30);
                v30 = v30 + 4;
                if (v32 != 0)
                {
                    spr_set_rect(I32(v2 + v31 * 4 + 4), 640, (short)v13, 85, 119);
                    spr_set_scale(I32(v2 + v31 * 4 + 4), x2, 0.800000011920929);
                    spr_set_rotation(I32(v2 + v31 * 4 + 4), x3, 0.0, 0.0);
                    spr_set_pivot(I32(v2 + v31 * 4 + 4), (short)v29, (short)v27);
                }
                cr3 = Cmp(v28, 8);
                v29 = v29 - 85;
                v28 = v28 + 1;
            } while ((cr3 & 2) == 0);
            cr4 = Cmp(v26, 8);
            v26 = v26 + 1;
            if ((cr4 & 2) != 0) goto L_87C38;
            v27 = v27 - 119;
        }
        L_87C38:;
        W32(v3, 0);
        W32(v4, 0);
        W32(v2, 0);
        L_87C48:;
    }

    static int capture_cutin_step()
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, n1 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0;
        int v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0;
        v1 = kt_state();
        v2 = v1 + 3624;
        v3 = I32(v2);
        if ((uint)v3 <= 4U)
        {
            switch (v3)
            {
                case 0:
                    return 0;
                case 1:
                    card_voice_pick(I32(v2 + 4), 2);
                    W32(v2, 2);
                    return 1;
                case 2:
                    v19 = snd_voice_playing(v1);
                    if ((v19 & 0xFF) != 0)
                    {
                        v20 = pad_pressed(0);
                        v21 = pad_cancel_mask();
                        if ((v20 & v21) == 0) goto L_87D48;
                        voice_stop();
                        v4 = 1;
                        goto L_87D4C;
                    }
                    v4 = 1;
                    W32(v2, 3);
                    goto L_87D4C;
                case 3:
                    goto L_87E30;
                case 4:
                    v5 = v2;
                    v6 = v1 + 3648;
                    n1 = 7;
                    do
                    {
                        v7 = I32(v6);
                        v8 = I32(v6 + 4);
                        v9 = I32(v6 + 8);
                        v10 = I32(v6 + 12);
                        v11 = I32(v6 + 16);
                        v12 = I32(v6 + 20);
                        v6 = v6 + 24;
                        W32(v5 + 16, v11);
                        W32(v5 + 20, v12);
                        W32(v5, v7);
                        W32(v5 + 4, v8);
                        W32(v5 + 8, v9);
                        W32(v5 + 12, v10);
                        v5 = v5 + 24;
                        n1 = n1 - 1;
                    } while (n1 != 0);
                    W32(v1 + 3792, 0);
                    v13 = v1 + 3792;
                    W32(v13 + 20, 0);
                    W32(v13 + 4, 0);
                    W32(v13 + 8, 0);
                    W32(v13 + 12, 0);
                    W32(v13 + 16, 0);
                    return 1;
            }
            return 0;
        }
        L_87D48:;
        v4 = 1;
        L_87D4C:;
        return v4;
        L_87E30:;
        v14 = I32(v2 + 8);
        v15 = I32(v2 + 12);
        v16 = I32(v15 * 40 + v14 * 200 + v1 + 860);
        v17 = scr_get_white_tex();
        v18 = spr_create_from_tex(v17, 480, 1);
        W32(v15 * 40 + v14 * 200 + v1 + 860, v18);
        spr_set_wrap_u(v18, 1);
        spr_set_wrap_v(I32(v15 * 40 + v14 * 200 + v1 + 860), 1);
        spr_set_rect(I32(v15 * 40 + v14 * 200 + v1 + 860), 0, 0, 150, 211);
        spr_set_src(I32(v15 * 40 + v14 * 200 + v1 + 860), 0, 0, 32, 32);
        if (I32(v2 + 16) != 0)
        {
            spr_set_colour(I32(v15 * 40 + v14 * 200 + v1 + 860), 255, 255, 192, 128);
            goto L_87F00;
        }
        spr_set_colour(I32(v15 * 40 + v14 * 200 + v1 + 860), 255, 192, 192, 128);
        L_87F00:;
        spr_delete(v16);
        W32(v1 + 836, 1);
        draw_board();
        W32(v2, 4);
        return 1;
    }
}
