#pragma warning disable CS0162, CS0164, CS0168, CS0219
namespace MajikoiRPlus.CardBattle;

public static partial class Kt
{
    static int ai_search_moves(int a1, long a2, long a3, long a4)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, cr1 = 0, v12 = 0, v13 = 0;
        int v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0;
        int v28 = 0, v29 = 0, cr2 = 0, v30 = 0, v31 = 0, cr3 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0;
        int sp = Enter(1392);
        W64(sp + 1184, a2);
        W64(sp + 1192, a3);
        W64(sp + 1200, a4);
        v1 = 0;
        v2 = kt_game();
        v3 = (int)I64(sp + 1184);
        v4 = (int)I64(sp + 1192);
        v5 = (int)I64(sp + 1200);
        W32(sp + 1180, 0);
        W32(sp + 1176, 0);
        W32(v3, 0);
        W32(sp + 1172, 0);
        W32(v4, 0);
        W32(sp + 1168, 0);
        W32(sp + 1164, 0);
        W32(sp + 1160, 0);
        W32(sp + 1156, 0);
        W32(sp + 1152, 0);
        W32(sp + 1148, 0);
        W32(sp + 1144, 0);
        W32(sp + 1140, 0);
        W32(sp + 1136, 0);
        W32(v5, 0);
        L_8327C:;
        v6 = v1 * 4;
        v7 = v1 * 16;
        v8 = I32(v6 + v7 + v2 + 212);
        if (v8 < 0) goto L_83534;
        v9 = 1;
        if ((uint)(v8 - 117) > 8U)
        {
            v9 = 0;
        }
        v10 = 0;
        W64(sp + 1208, (long)(uint)v2);
        goto L_832E0;
        L_832C4:;
        if (v11 == 5) goto L_83338;
        if (v11 == 6) goto L_83338;
        L_832D4:;
        cr1 = Cmp(v10, 24);
        v10 = v10 + 1;
        if ((cr1 & 2) != 0) goto L_83534;
        L_832E0:;
        v12 = v10 / 5;
        v13 = v10 - v12 * 5;
        v11 = I32((int)I64(sp + 1208) + (v13 * 40 + v12 * 200) + 316);
        if (v11 != 0) goto L_832C4;
        L_83338:;
        v14 = 0;
        memcpy(sp + 128, v2 + 312, 1004);
        v15 = I32(v6 + v7 + v2 + 216);
        v16 = 0;
        v17 = 0;
        v18 = v15 * 20 + 2811800;
        v19 = 0;
        v20 = v9 & 0xFF;
        if (I32(v18) <= 0) goto L_8343C;
        v21 = 0;
        W64(sp + 1216, (long)(sp + 112));
        W64(sp + 1224, (long)(sp + 120));
        W64(sp + 1232, (long)(sp + 116));
        W64(sp + 1240, (long)(sp + 124));
        L_833B8:;
        v22 = v18 + v21;
        v23 = U8(v22 + 4);
        v24 = v12 - (sbyte)U8(v22 + 12);
        if ((uint)v24 <= 4U)
        {
            v25 = v13 - (sbyte)v23;
            if ((uint)v25 <= 4U)
            {
                v26 = I32(v25 * 40 + v24 * 200 + (sp + 128) + 4);
                if (v26 == 1) goto L_835E0;
                if (v26 == 2)
                {
                    if (v20 != 0)
                    {
                        v19 = v19 + 1;
                        goto L_8342C;
                    }
                    v14 = v14 + 1;
                    v16 = v16 + 1;
                    goto L_8342C;
                }
                if (v26 == 0)
                {
                    if (v20 == 0)
                    {
                        v14 = v14 + 1;
                    }
                }
            }
        }
        L_8342C:;
        v21 = v21 + 1;
        if (I32(v18) > v21) goto L_833B8;
        L_8343C:;
        if (v20 != 0)
        {
            v14 = 0;
            v16 = 0;
            v17 = 0;
        }
        if (v14 > I32(sp + 1180))
        {
            W32(sp + 1180, v14);
            W32(sp + 1164, v10);
            W32(sp + 1160, v1);
        }
        if (v16 > I32(sp + 1176))
        {
            W32(sp + 1176, v16);
            W32(sp + 1156, v10);
            W32(sp + 1152, v1);
        }
        if (v17 > I32(sp + 1172))
        {
            W32(sp + 1172, v17);
            W32(sp + 1148, v10);
            W32(sp + 1144, v1);
        }
        if (v19 > I32(sp + 1168))
        {
            W32(sp + 1168, v19);
            W32(sp + 1140, v10);
            W32(sp + 1136, v1);
        }
        if ((uint)a1 > 5U) goto L_832D4;
        switch (a1)
        {
            case 0:
                goto L_834E0;
            case 1:
                goto L_83508;
            case 2:
                if (v16 <= 0) goto L_832D4;
                goto L_834E8;
            case 3:
                if (v16 > 0) goto L_83510;
                goto L_832D4;
            case 4:
                if (v17 <= 0) goto L_832D4;
                goto L_834E8;
            case 5:
                if (v17 > 0) goto L_83510;
                goto L_832D4;
        }
        Leave(1392); return 0;
        L_834E0:;
        if (v14 <= 0) goto L_832D4;
        L_834E8:;
        v27 = 1;
        v28 = (int)I64(sp + 1192);
        v29 = (int)I64(sp + 1200);
        W32((int)I64(sp + 1184), v1);
        W32(v28, v12);
        W32(v29, v13);
        goto L_8354C;
        L_83508:;
        if (v14 <= 0) goto L_832D4;
        L_83510:;
        cr2 = Cmp(v10, 24);
        v30 = (int)I64(sp + 1192);
        v10 = v10 + 1;
        v31 = (int)I64(sp + 1200);
        W32((int)I64(sp + 1184), v1);
        W32(v30, v12);
        W32(v31, v13);
        if ((cr2 & 2) == 0) goto L_832E0;
        L_83534:;
        cr3 = Cmp(v1, 4);
        v1 = v1 + 1;
        if ((cr3 & 2) == 0) goto L_8327C;
        if ((uint)a1 <= 20U)
        {
            switch (a1)
            {
                case 0: case 2: case 4: case 6: case 7: case 8: case 9: case 13: case 14: case 15: case 16: case 17: case 18: case 19:
                    goto L_83548;
                case 1:
                    v33 = I32(sp + 1180);
                    v27 = (v33 >> 31) - v33 < 0 ? 1 : 0;
                    goto L_8354C;
                case 3:
                    v34 = I32(sp + 1176);
                    v27 = (v34 >> 31) - v34 < 0 ? 1 : 0;
                    goto L_8354C;
                case 5:
                    v35 = I32(sp + 1172);
                    v27 = (v35 >> 31) - v35 < 0 ? 1 : 0;
                    goto L_8354C;
                case 10:
                    goto L_8377C;
                case 11:
                    if (I32(sp + 1176) <= 0) goto L_83548;
                    v27 = 1;
                    v36 = 0x66666667;
                    v37 = I32(sp + 1156) >> 31;
                    W32((int)I64(sp + 1184), I32(sp + 1152));
                    v38 = I32(sp + 1156);
                    goto L_837AC;
                case 12:
                    if (I32(sp + 1172) <= 0) goto L_83548;
                    v27 = 1;
                    v36 = 0x66666667;
                    v37 = I32(sp + 1148) >> 31;
                    W32((int)I64(sp + 1184), I32(sp + 1144));
                    v38 = I32(sp + 1148);
                    goto L_837AC;
                case 20:
                    if (I32(sp + 1168) <= 0) goto L_83548;
                    v27 = 1;
                    v36 = 0x66666667;
                    v37 = I32(sp + 1140) >> 31;
                    W32((int)I64(sp + 1184), I32(sp + 1136));
                    v38 = I32(sp + 1140);
                    goto L_837AC;
            }
            Leave(1392); return 0;
        }
        L_83548:;
        v27 = 0;
        L_8354C:;
        return Leave(1392, v27);
        L_835E0:;
        card_slot_to_record(I32(v6 + v7 + v2 + 212), (int)I64(sp + 1216), (int)I64(sp + 1224));
        card_slot_to_record(I32(v25 * 40 + v24 * 200 + (sp + 128) + 8), (int)I64(sp + 1232), (int)I64(sp + 1240));
        v32 = I32(sp + 120);
        if ((v32 & 1) == 0)
        {
            if ((v32 & 2) == 0)
            {
                if ((v32 & 4) == 0)
                {
                    if ((v32 & 8) == 0) goto L_8342C;
                    if ((I32(sp + 124) & 8) != 0) goto L_8342C;
                    goto L_83638;
                }
                if ((I32(sp + 124) & 1) == 0) goto L_8342C;
                goto L_83638;
            }
            if ((I32(sp + 124) & 4) == 0) goto L_8342C;
            goto L_83638;
        }
        if ((I32(sp + 124) & 2) == 0) goto L_8342C;
        L_83638:;
        v14 = v14 + 1;
        v16 = v16 + 1;
        v17 = v17 + 1;
        goto L_8342C;
        L_8377C:;
        if (I32(sp + 1180) <= 0) goto L_83548;
        v27 = 1;
        v36 = 0x66666667;
        v37 = I32(sp + 1164) >> 31;
        W32((int)I64(sp + 1184), I32(sp + 1160));
        v38 = I32(sp + 1164);
        L_837AC:;
        v39 = (MulHi(v38, v36) >> 1) - v37;
        W32((int)I64(sp + 1192), v39);
        W32((int)I64(sp + 1200), v38 - v39 * 5);
        goto L_8354C;
    }

    static void ai_choose_move()
    {
        int v1 = 0, v2 = 0, v3 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0;
        int v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0;
        int v32 = 0, v33 = 0, v34 = 0;
        long v4 = 0, v5 = 0, v6 = 0;
        int sp = Enter(192);
        v1 = kt_game();
        v2 = I32(v1 + 24);
        if (v2 > 2) goto L_83A00;
        if (v2 < 1) goto L_83B68;
        v3 = board_count_free();
        if (v3 > 10)
        {
            v23 = ai_search_moves(10, (long)(sp + 120), (long)(sp + 116), (long)(sp + 112));
            if (v23 == 1) goto L_83AD4;
            v4 = (long)(sp + 120);
            v5 = (long)(sp + 116);
            v6 = (long)(sp + 112);
            v24 = ai_search_moves(20, (long)(sp + 120), (long)(sp + 116), (long)(sp + 112));
            if (v24 != 1) goto L_83900;
            goto L_83AD4;
        }
        v4 = (long)(sp + 120);
        v5 = (long)(sp + 116);
        v6 = (long)(sp + 112);
        v7 = ai_search_moves(20, (long)(sp + 120), (long)(sp + 116), (long)(sp + 112));
        if (v7 == 1) goto L_83AD4;
        L_83900:;
        v8 = board_count_free();
        if (v8 <= 4)
        {
            v31 = ai_search_moves(12, v4, v5, v6);
            if (v31 != 1) goto L_8390C;
            goto L_83AD4;
        }
        L_8390C:;
        if (I32(v1 + 24) == 2)
        {
            v34 = ai_search_moves(12, (long)(sp + 120), (long)(sp + 116), (long)(sp + 112));
            if (v34 != 1) goto L_83918;
            goto L_83AD4;
        }
        L_83918:;
        v9 = ai_search_moves(11, (long)(sp + 120), (long)(sp + 116), (long)(sp + 112));
        if (v9 == 1) goto L_83AD4;
        v10 = ai_search_moves(10, (long)(sp + 120), (long)(sp + 116), (long)(sp + 112));
        if (v10 == 1) goto L_83AD4;
        v11 = v1;
        if (I32(v1 + 24) == 1) goto L_83AB8;
        L_8396C:;
        do
        {
            v12 = rand();
            v13 = v12 / 5;
            v14 = v12 - v13 * 5;
        } while (I32(v11 + v14 * 20 + 212) < 0);
        W32(v1 + 12, v14);
        W32(0x3065E4, -1);
        W32(0x3065E0, -1);
        L_839D0:;
        Leave(192);
        return;
        L_83A00:;
        v11 = v1;
        if (v2 != 3) goto L_8396C;
        v15 = board_count_free();
        if (v15 <= 11)
        {
            v16 = ai_search_moves(20, (long)(sp + 112), (long)(sp + 116), (long)(sp + 120));
            if (v16 == 1) goto L_83AA4;
        }
        v17 = ai_search_moves(12, (long)(sp + 112), (long)(sp + 116), (long)(sp + 120));
        if (v17 != 1)
        {
            v18 = ai_search_moves(11, (long)(sp + 112), (long)(sp + 116), (long)(sp + 120));
            if (v18 != 1)
            {
                v11 = v1;
                v19 = ai_search_moves(10, (long)(sp + 112), (long)(sp + 116), (long)(sp + 120));
                if (v19 != 1) goto L_8396C;
            }
        }
        L_83AA4:;
        v20 = 0x306300;
        W32(v1 + 12, I32(sp + 112));
        v21 = I32(sp + 120);
        goto L_83AE4;
        L_83AB8:;
        v22 = ai_search_moves(12, (long)(sp + 120), (long)(sp + 116), (long)(sp + 112));
        if (v22 != 1) goto L_8396C;
        L_83AD4:;
        v20 = 0x306300;
        W32(v1 + 12, I32(sp + 120));
        v21 = I32(sp + 112);
        L_83AE4:;
        W32(v20 + 740, v21);
        W32(v20 + 736, I32(sp + 116));
        Leave(192);
        return;
        L_83B68:;
        v11 = v1;
        if (v2 != 0) goto L_8396C;
        v25 = board_count_free();
        if (v25 <= 5)
        {
            v32 = ai_search_moves(11, (long)(sp + 116), (long)(sp + 120), (long)(sp + 112));
            if (v32 != 1) goto L_83B80;
            W32(v1 + 12, I32(sp + 116));
            v33 = I32(sp + 120);
            W32(0x3065E4, I32(sp + 112));
            W32(0x3065E0, v33);
            goto L_839D0;
        }
        L_83B80:;
        v26 = rand();
        v11 = v1;
        if ((v26 & 1) != 0) goto L_8396C;
        v27 = rand();
        v28 = v27 % 2;
        if (v28 == 0)
        {
            v29 = 0;
            goto L_83BC4;
        }
        if (v28 == 1)
        {
            v29 = 1;
            goto L_83BC4;
        }
        v29 = 10;
        L_83BC4:;
        v11 = v1;
        v30 = ai_search_moves(v29, (long)(sp + 112), (long)(sp + 116), (long)(sp + 120));
        if (v30 != 1) goto L_8396C;
        goto L_83AA4;
    }
}
