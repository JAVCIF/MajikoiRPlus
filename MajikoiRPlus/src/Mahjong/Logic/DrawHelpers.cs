#pragma warning disable CS0162, CS0164, CS0168, CS0219
namespace MajikoiRPlus.Mahjong;

public static partial class Mj
{
    public static void texlist_add_a(int a1)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0;
        v1 = 0;
        n1 = 32;
        v2 = I32(0x326634);
        goto L_AB850;
        L_AB84C:;
        n1 = n1 - 1;
        if (n1 == 0)
        {
            return;
        }
        L_AB850:;
        v3 = v1 * 4;
        v1 = v1 + 1;
        if (I32(v2 + v3 + 20) != 0) goto L_AB84C;
        W32(v2 + v3 + 20, a1);
    }

    public static void texlist_add_b(int a1)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0;
        v1 = 0;
        n1 = 32;
        v2 = I32(0x326634);
        goto L_AB8B8;
        L_AB8B4:;
        n1 = n1 - 1;
        if (n1 == 0)
        {
            return;
        }
        L_AB8B8:;
        v3 = v1 * 4;
        v1 = v1 + 1;
        if (I32(v2 + v3 + 280) != 0) goto L_AB8B4;
        W32(v2 + v3 + 280, a1);
    }

    public static int texlist_add_request(int a2, int a3)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0;
        v1 = 0;
        n1 = 32;
        v2 = I32(0x326634);
        goto L_AB91C;
        L_AB918:;
        n1 = n1 - 1;
        if (n1 == 0)
        {
            return 0;
        }
        L_AB91C:;
        v3 = v1 * 4;
        v1 = v1 + 1;
        if (I32(v2 + v3 + 540) != 0) goto L_AB918;
        W32(v2 + v3 + 668, a2);
        W32(v2 + v3 + 540, a3);
        return 1;
    }

    public static void texlist_total_add(int a1)
    {
        int v1 = 0;
        v1 = I32(0x326634);
        W32(v1, I32(v1) + a1);
    }

    public static int texset_process(int s, int a2, int a3)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0;
        int v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0;
        int v43 = 0, v44 = 0, v45 = 0, v46 = 0;
        if (a2 == 1)
        {
            v2 = fn_texture_file_load;
            goto L_AB9D8;
        }
        if (a2 == 2)
        {
            v2 = fn_texlist_add_request;
            goto L_AB9D8;
        }
        v1 = -1;
        if (a2 != 0) goto L_ABA00;
        v2 = fn_texture_release;
        L_AB9D8:;
        v1 = 0;
        if ((a3 & 1) != 0) goto L_ABD70;
        L_AB9E8:;
        if ((a3 & 2) != 0) goto L_ABF50;
        L_AB9F4:;
        if ((a3 & 4) != 0) goto L_ABA40;
        L_ABA00:;
        return v1;
        L_ABA40:;
        v3 = v2;
        v4 = 1;
        v5 = CallPtr(I32(v2), s, 20, 90010000, 0);
        if ((v5 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            v4 = 0;
        }
        v6 = CallPtr(I32(v3), s, 21, 0x55D7961, 0);
        if ((v6 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_ABAC0;
        }
        v4 = v4 + 1;
        L_ABAC0:;
        v7 = CallPtr(I32(v3), s, 26, 0x55D7964, 0);
        if ((v7 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_ABAF8;
        }
        v4 = v4 + 1;
        L_ABAF8:;
        v8 = CallPtr(I32(v3), s, 22, 0x55D757A, 0);
        if ((v8 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_ABB30;
        }
        v4 = v4 + 1;
        L_ABB30:;
        v9 = CallPtr(I32(v3), s, 7, 90000010, 0);
        if ((v9 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_ABB68;
        }
        v4 = v4 + 1;
        L_ABB68:;
        v10 = CallPtr(I32(v3), s, 8, 0x55D4A8B, 0);
        if ((v10 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_ABBA0;
        }
        v4 = v4 + 1;
        L_ABBA0:;
        v11 = CallPtr(I32(v3), s, 9, 0x55D4A8C, 0);
        if ((v11 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_ABBD8;
        }
        v4 = v4 + 1;
        L_ABBD8:;
        v12 = CallPtr(I32(v3), s, 10, 0x55D4A8D, 0);
        if ((v12 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_ABC10;
        }
        v4 = v4 + 1;
        L_ABC10:;
        v13 = CallPtr(I32(v3), s, 11, 0x55D4A8E, 0);
        if ((v13 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_ABC48;
        }
        v4 = v4 + 1;
        L_ABC48:;
        v14 = CallPtr(I32(v3), s, 12, 0x55D4A8F, 0);
        if ((v14 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_ABC80;
        }
        v4 = v4 + 1;
        L_ABC80:;
        v15 = CallPtr(I32(v3), s, 13, 0x55D4A90, 0);
        if ((v15 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_ABCB8;
        }
        v4 = v4 + 1;
        L_ABCB8:;
        v16 = CallPtr(I32(v3), s, 14, 0x55D4A91, 0);
        if ((v16 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_ABCF0;
        }
        v4 = v4 + 1;
        L_ABCF0:;
        v17 = CallPtr(I32(v3), s, 15, 0x55D4A92, 0);
        if ((v17 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_ABD28;
        }
        v4 = v4 + 1;
        L_ABD28:;
        v18 = CallPtr(I32(v3), s, 16, 0x55D4A93, 0);
        if ((v18 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_ABD60;
        }
        v4 = v4 + 1;
        L_ABD60:;
        if (v4 == 0) goto L_ABA00;
        v1 = -2;
        goto L_ABA00;
        L_ABD70:;
        v19 = v2;
        v20 = 1;
        v21 = CallPtr(I32(v2), s, 0, 90010010, 0);
        if ((v21 & 0xFF) != 0)
        {
            v20 = 0;
            v1 = 1;
        }
        v22 = CallPtr(I32(v19), s, 1, 0x55D719B, 0);
        if ((v22 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_ABDF0;
        }
        v20 = v20 + 1;
        L_ABDF0:;
        v23 = CallPtr(I32(v19), s, 4, 90012000, 0);
        if ((v23 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_ABE28;
        }
        v20 = v20 + 1;
        L_ABE28:;
        v24 = CallPtr(I32(v19), s, 5, 0x55D7962, 0);
        if ((v24 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_ABE60;
        }
        v20 = v20 + 1;
        L_ABE60:;
        v25 = CallPtr(I32(v19), s, 6, 0x55D7963, 0);
        if ((v25 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_ABE98;
        }
        v20 = v20 + 1;
        L_ABE98:;
        v26 = CallPtr(I32(v19), s, 27, 0x55D7965, 0);
        if ((v26 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_ABED0;
        }
        v20 = v20 + 1;
        L_ABED0:;
        v27 = CallPtr(I32(v19), s, 17, 0x55D719B, 0);
        if ((v27 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_ABF08;
        }
        v20 = v20 + 1;
        L_ABF08:;
        v28 = CallPtr(I32(v19), s, 18, 0x55D719B, 0);
        if ((v28 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_ABF40;
        }
        v20 = v20 + 1;
        L_ABF40:;
        if (v20 == 0) goto L_AB9E8;
        v1 = -2;
        goto L_ABA00;
        L_ABF50:;
        v29 = v2;
        v30 = 1;
        v31 = CallPtr(I32(v2), s, 23, 0x55D7191, 0);
        if ((v31 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            v30 = 0;
        }
        v32 = CallPtr(I32(v29), s, 25, 0x55D7195, 0);
        if ((v32 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_ABFD0;
        }
        v30 = v30 + 1;
        L_ABFD0:;
        v33 = CallPtr(I32(v29), s, 3, 0x55D719B, 0);
        if ((v33 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_AC008;
        }
        v30 = v30 + 1;
        L_AC008:;
        v34 = CallPtr(I32(v29), s, 30, 0x55D719B, 0);
        if ((v34 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_AC040;
        }
        v30 = v30 + 1;
        L_AC040:;
        v35 = CallPtr(I32(v29), s, 31, 0x55D719B, 0);
        if ((v35 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_AC078;
        }
        v30 = v30 + 1;
        L_AC078:;
        v36 = CallPtr(I32(v29), s, 32, 0x55D719B, 0);
        if ((v36 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_AC0B0;
        }
        v30 = v30 + 1;
        L_AC0B0:;
        v37 = CallPtr(I32(v29), s, 7, 90000000, 0);
        if ((v37 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_AC0E8;
        }
        v30 = v30 + 1;
        L_AC0E8:;
        v38 = CallPtr(I32(v29), s, 8, 0x55D4A81, 0);
        if ((v38 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_AC120;
        }
        v30 = v30 + 1;
        L_AC120:;
        v39 = CallPtr(I32(v29), s, 9, 0x55D4A82, 0);
        if ((v39 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_AC158;
        }
        v30 = v30 + 1;
        L_AC158:;
        v40 = CallPtr(I32(v29), s, 10, 0x55D4A83, 0);
        if ((v40 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_AC190;
        }
        v30 = v30 + 1;
        L_AC190:;
        v41 = CallPtr(I32(v29), s, 11, 0x55D4A84, 0);
        if ((v41 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_AC1C8;
        }
        v30 = v30 + 1;
        L_AC1C8:;
        v42 = CallPtr(I32(v29), s, 12, 0x55D4A85, 0);
        if ((v42 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_AC200;
        }
        v30 = v30 + 1;
        L_AC200:;
        v43 = CallPtr(I32(v29), s, 13, 0x55D4A86, 0);
        if ((v43 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_AC238;
        }
        v30 = v30 + 1;
        L_AC238:;
        v44 = CallPtr(I32(v29), s, 14, 0x55D4A87, 0);
        if ((v44 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_AC270;
        }
        v30 = v30 + 1;
        L_AC270:;
        v45 = CallPtr(I32(v29), s, 15, 0x55D4A88, 0);
        if ((v45 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_AC2A8;
        }
        v30 = v30 + 1;
        L_AC2A8:;
        v46 = CallPtr(I32(v29), s, 16, 0x55D4A89, 0);
        if ((v46 & 0xFF) != 0)
        {
            v1 = v1 + 1;
            goto L_AC2E0;
        }
        v30 = v30 + 1;
        L_AC2E0:;
        if (v30 == 0) goto L_AB9F4;
        v1 = -2;
        goto L_ABA00;
    }

    public static void ui_state_clear(int a1)
    {
        int n1 = 0, v1 = 0, v2 = 0;
        n1 = 8;
        v1 = 0;
        W32(a1 + 12, 255);
        W32(a1 + 24, 0);
        W32(a1, 0);
        W32(a1 + 4, 0);
        W32(a1 + 8, 0);
        W32(a1 + 16, 0);
        W32(a1 + 20, 0);
        do
        {
            v2 = a1 + v1;
            v1 = v1 + 4;
            W32(v2 + 28, 0);
            n1 = n1 - 1;
        } while (n1 != 0);
        W32(a1 + 88, 0);
        W32(a1 + 60, 0);
        W32(a1 + 64, 0);
        W32(a1 + 68, 0);
        W32(a1 + 76, 0);
        W32(a1 + 84, 0);
    }

    public static void ui_state_hand_reset(int s)
    {
        W32(s + 6500, 255);
        W32(s + 7124, 1);
        W32(s + 6456, -1);
        W32(s + 6460, 120);
        W32(s + 7100, 0);
        W32(s + 6496, -1);
        W32(s + 6448, 0);
        W32(s + 6440, 0);
        W32(s + 6444, 0);
        W32(s + 6464, 0);
        W32(s + 6468, 0);
        W32(s + 6472, 0);
        W32(s + 6476, 0);
        W32(s + 6480, 0);
        W32(s + 6484, 0);
        W32(s + 6488, 0);
        W32(s + 6492, -1);
        W8(s + 7112, 0);
        W32(s + 7104, 0);
    }

    public static void ui_flag_clear(int s)
    {
        W32(s + 9664, 0);
    }

    public static void rank_seats(int s, int g)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, n1 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0;
        int v14 = 0, v15 = 0, n2 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0;
        int v27 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0;
        int sp = Enter(0);
        W32(s + 7128, 0);
        v1 = I32(g + 392);
        v2 = 1;
        W32(s + 7148, 0);
        v3 = I32(g + 792);
        v4 = 0;
        W32(s + 7152, 0);
        v5 = I32(g + 1192);
        v6 = 1;
        W32(s + 7156, 0);
        v7 = I32(g + 1592);
        W32(sp + -32, v1);
        W32(sp + -24, v3);
        W32(sp + -20, 1);
        W32(sp + -16, v5);
        W32(sp + -12, 2);
        W32(sp + -8, v7);
        W32(sp + -4, 3);
        W32(s + 7160, 0);
        W32(sp + -28, 0);
        while (true)
        {
            v8 = v4 * 8;
            v9 = v2 * 8 + (sp + -32);
            n1 = 4 - v2;
            v10 = sp + -80 + v8;
            v11 = sp + -80 + v8 + 4;
            if (v2 + 1 > 4)
            {
                n1 = 1;
            }
            do
            {
                v12 = v9;
                v13 = I32(v10 + 48);
                v9 = v9 + 8;
                v14 = I32(v12);
                if (v13 < v14)
                {
                    W32(v10 + 48, v14);
                    W32(v12, v13);
                    v15 = I32(v11 + 48);
                    W32(v11 + 48, I32(v12 + 4));
                    W32(v12 + 4, v15);
                }
                n1 = n1 - 1;
            } while (n1 != 0);
            n2 = 4 - v6;
            if (v6 > 3)
            {
                n2 = 1;
            }
            do
            {
                v16 = v6;
                v6 = v6 + 1;
                n2 = n2 - 1;
                if (n2 == 0) goto L_AC5EC;
            } while (v6 > 3);
            v4 = v16;
            v2 = v6;
        }
        L_AC5EC:;
        v17 = I32(sp + -32);
        v18 = I32(sp + -24);
        if (v17 <= v18) goto L_AC6D8;
        v19 = I32(sp + -16);
        if (v18 == v19)
        {
            v33 = I32(sp + -8);
            if (v19 == v33) goto L_AC97C;
            if (v19 <= v33) goto L_AC6DC;
            v34 = I32(sp + -28);
            W32(s + v34 * 4 + 7148, 1);
            W32(s + I32(sp + -4) * 4 + 7148, 2);
            W32(sp + -80 + v34 * 8 + 48, 0);
            v23 = sp + -80;
            W32(sp + -80 + I32(sp + -20) * 8 + 48, 1);
            W32(sp + -80 + I32(sp + -12) * 8 + 48, 1);
            goto L_AC69C;
        }
        if (v18 <= v19) goto L_AC6DC;
        v20 = I32(sp + -8);
        if (v20 == v19)
        {
            v35 = I32(sp + -28);
            W32(s + v35 * 4 + 7148, 1);
            W32(sp + -80 + v35 * 8 + 48, 0);
            W32(sp + -80 + I32(sp + -20) * 8 + 48, 1);
            W32(sp + -80 + I32(sp + -12) * 8 + 48, 2);
            W32(sp + -80 + I32(sp + -4) * 8 + 48, 2);
            goto L_AC734;
        }
        if (v20 >= v19) goto L_AC6DC;
        v21 = I32(sp + -28);
        v22 = 2;
        W32(s + v21 * 4 + 7148, 1);
        W32(s + I32(sp + -4) * 4 + 7148, 2);
        W32(sp + -80 + v21 * 8 + 48, 0);
        v23 = sp + -80;
        W32(sp + -80 + I32(sp + -20) * 8 + 48, 1);
        L_AC688:;
        W32(v23 + I32(sp + -12) * 8 + 48, v22);
        L_AC69C:;
        W32(v23 + I32(sp + -4) * 8 + 48, 3);
        v24 = I32(sp + -24);
        v25 = I32(sp + -16);
        v26 = I32(sp + -32);
        W32(s + 7144, I32(sp + -8));
        W32(s + 7132, v26);
        W32(s + 7136, v24);
        W32(s + 7140, v25);
        Leave(0);
        return;
        L_AC6D8:;
        if (v17 == v18)
        {
            v30 = I32(sp + -16);
            if (v18 <= v30)
            {
                if (v18 != v30) goto L_AC6DC;
                if (I32(sp + -8) != v17) goto L_AC6DC;
                W32(sp + -80 + I32(sp + -28) * 8 + 48, -1);
                W32(sp + -80 + I32(sp + -20) * 8 + 48, -1);
                W32(sp + -80 + I32(sp + -12) * 8 + 48, -1);
                W32(sp + -80 + I32(sp + -4) * 8 + 48, -1);
                goto L_AC734;
            }
            v31 = I32(sp + -8);
            if (v30 == v31)
            {
                if (v30 + 4000 > v18) goto L_AC6DC;
                v39 = I32(sp + -28);
                v37 = 1;
                W32(s + v39 * 4 + 7148, 1);
                W32(s + I32(sp + -20) * 4 + 7148, 1);
                W32(sp + -80 + v39 * 8 + 48, 0);
                v38 = sp + -80;
                W32(sp + -80 + I32(sp + -20) * 8 + 48, 0);
                goto L_AC9D8;
            }
            if (v30 <= v31) goto L_AC6DC;
            v32 = I32(sp + -28);
            v22 = 2;
            W32(s + v32 * 4 + 7148, 1);
            W32(s + I32(sp + -20) * 4 + 7148, 1);
            W32(s + I32(sp + -4) * 4 + 7148, 2);
            W32(sp + -80 + v32 * 8 + 48, 0);
            v23 = sp + -80;
            W32(sp + -80 + I32(sp + -20) * 8 + 48, 0);
            goto L_AC688;
        }
        L_AC6DC:;
        W32(sp + -80 + I32(sp + -28) * 8 + 48, -1);
        W32(sp + -80 + I32(sp + -20) * 8 + 48, -1);
        W32(sp + -80 + I32(sp + -12) * 8 + 48, -1);
        W32(sp + -80 + I32(sp + -4) * 8 + 48, -1);
        L_AC734:;
        v27 = I32(sp + -24);
        v28 = I32(sp + -16);
        v29 = I32(sp + -32);
        W32(s + 7144, I32(sp + -8));
        W32(s + 7132, v29);
        W32(s + 7136, v27);
        W32(s + 7140, v28);
        Leave(0);
        return;
        L_AC97C:;
        if (v19 + 8000 > v17) goto L_AC6DC;
        v36 = I32(sp + -28);
        v37 = 1;
        W32(s + v36 * 4 + 7148, 1);
        W32(sp + -80 + v36 * 8 + 48, 0);
        v38 = sp + -80;
        W32(sp + -80 + I32(sp + -20) * 8 + 48, 1);
        L_AC9D8:;
        W32(v38 + I32(sp + -12) * 8 + 48, v37);
        W32(v38 + I32(sp + -4) * 8 + 48, v37);
        goto L_AC734;
    }

    public static int select_voice_for_char(int a1)
    {
        int v1 = 0;
        if ((uint)a1 <= 9U)
        {
            switch (a1)
            {
                case 0:
                    goto L_ACAE0;
                case 1:
                    v1 = 11030;
                    goto L_ACAE4;
                case 2:
                    v1 = 21040;
                    goto L_ACAE4;
                case 3:
                    v1 = 31020;
                    goto L_ACAE4;
                case 4:
                    v1 = 41020;
                    goto L_ACAE4;
                case 5:
                    v1 = 51230;
                    goto L_ACAE4;
                case 6:
                    v1 = 60990;
                    goto L_ACAE4;
                case 7:
                    v1 = 71100;
                    goto L_ACAE4;
                case 8:
                    v1 = 81170;
                    goto L_ACAE4;
                case 9:
                    v1 = 91100;
                    goto L_ACAE4;
            }
            return 0;
        }
        L_ACAE0:;
        v1 = 0;
        L_ACAE4:;
        return v1 & 131070;
    }

    public static int bgm_for_char(int a1)
    {
        int v1 = 0;
        v1 = 255;
        if ((uint)a1 <= 9U)
        {
            switch (a1)
            {
                case 0:
                    v1 = 26;
                    goto L_ACBA0;
                case 1:
                    v1 = 10;
                    goto L_ACBA0;
                case 2:
                    v1 = 21;
                    goto L_ACBA0;
                case 3:
                    v1 = 56;
                    goto L_ACBA0;
                case 4:
                    v1 = 31;
                    goto L_ACBA0;
                case 5:
                    v1 = 24;
                    goto L_ACBA0;
                case 6:
                    v1 = 40;
                    goto L_ACBA0;
                case 7:
                    v1 = 38;
                    goto L_ACBA0;
                case 8:
                    goto L_ACB9C;
                case 9:
                    v1 = 34;
                    goto L_ACBA0;
            }
            return 0;
        L_ACB9C:;
            v1 = 39;
        }
        L_ACBA0:;
        return v1 & 0xFF;
    }

    public static int ui_win_wait_set(int s, int a2, int a3)
    {
        int v1 = 0;
        W32(s + 7096, 0);
        if (a3 != 1)
        {
            if (a3 != 5)
            {
                v1 = 0;
                if (a3 == 0)
                {
                    if (I32(a2) == -1)
                    {
                        v1 = 1;
                        W32(s + 7096, 5);
                        goto L_ACC14;
                    }
                    W32(s + 7096, a3);
                    return 1;
                }
            L_ACC14:;
                return v1;
            }
        }
        if (I32(a2) == -1)
        {
            W32(s + 7096, 10);
            return 1;
        }
        W32(s + 7096, 0);
        return 1;
    }

    public static int ui_win_wait_step(int s)
    {
        int v1 = 0, v2 = 0;
        v1 = I32(s + 7096);
        v2 = 1;
        if (v1 > 0)
        {
            v2 = 0;
            W32(s + 7096, v1 - 1);
        }
        return v2;
    }

    public static void mj_stub_noop_c()
    {
    }

    public static void text_center_x(int a1, int a2, int a3)
    {
        int v1 = 0, v2 = 0, v3 = 0;
        L_ACCAC:;
        while (true)
        {
            v1 = U8(a3);
            if (v1 == 0) goto L_ACCD8;
        L_ACCB8:;
            v2 = U8(a3 + 1);
            if (v1 == 37) goto L_ACCE8;
        L_ACCC8:;
            a3 = a3 + 2;
            v1 = U8(a3);
            if (v1 != 0) goto L_ACCB8;
        L_ACCD8:;
            return;
        L_ACCE8:;
            v3 = v2 & 0xFF;
            if (v3 == 37) goto L_ACCC8;
            if (v3 != 99) goto L_ACCC8;
            if (U8(a3 + 2) == 45) goto L_ACD10;
        L_ACD08:;
            a3 = a3 + 10;
            goto L_ACCAC;
        L_ACD10:;
            if (U8(a3 + 3) != 45) goto L_ACD08;
            a3 = a3 + 4;
        }
    }

    public static int text_length(int a1)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0;
        v1 = 0;
        L_ACD28:;
        while (true)
        {
            v2 = U8(a1);
            if (v2 == 0) goto L_ACD54;
        L_ACD34:;
            v3 = U8(a1 + 1);
            if (v2 == 37) goto L_ACD5C;
            v1 = v1 + 1;
        L_ACD44:;
            a1 = a1 + 2;
            v2 = U8(a1);
            if (v2 != 0) goto L_ACD34;
        L_ACD54:;
            return v1;
        L_ACD5C:;
            v4 = v3 & 0xFF;
            if (v4 == 37) goto L_ACD44;
            if (v4 != 99) goto L_ACD44;
            if (U8(a1 + 2) == 45) goto L_ACD84;
        L_ACD7C:;
            a1 = a1 + 10;
            goto L_ACD28;
        L_ACD84:;
            if (U8(a1 + 3) != 45) goto L_ACD7C;
            a1 = a1 + 4;
        }
    }

    public static void button_glyphs_clear(int s)
    {
        int v1 = 0, n1 = 0, v2 = 0;
        v1 = 0;
        n1 = 16;
        do
        {
            v2 = s + v1;
            v1 = v1 + 4;
            W32(v2 + 10336, -1);
            n1 = n1 - 1;
        } while (n1 != 0);
    }

    public static int hint_text(int a1)
    {
        if (a1 != 2)
        {
            if (a1 == 3)
            {
                return 0x2559C8;
            }
            if (a1 == 1)
            {
                return 0x2559F0;
            }
            return 0;
        }
        return 0x255A20;
    }

    public static void chatter_code_compact(int a1)
    {
        int v1 = 0;
        v1 = a1 - 970;
        if ((uint)v1 <= 330U)
        {
            switch (v1)
            {
                case 0: case 280: case 290:
                    a1 = 960;
                    goto L_AD360;
                case 1: case 2: case 3: case 4: case 5: case 6: case 7: case 8: case 9: case 11: case 12: case 13: case 14: case 15: case 16: case 17: case 18: case 19: case 21: case 22: case 23: case 24: case 25: case 26: case 27: case 28: case 29: case 31: case 32: case 33: case 34: case 35: case 36: case 37: case 38: case 39: case 41: case 42: case 43: case 44: case 45: case 46: case 47: case 48: case 49: case 51: case 52: case 53: case 54: case 55: case 56: case 57: case 58: case 59: case 61: case 62: case 63: case 64: case 65: case 66: case 67: case 68: case 69: case 71: case 72: case 73: case 74: case 75: case 76: case 77: case 78: case 79: case 81: case 82: case 83: case 84: case 85: case 86: case 87: case 88: case 89: case 91: case 92: case 93: case 94: case 95: case 96: case 97: case 98: case 99: case 101: case 102: case 103: case 104: case 105: case 106: case 107: case 108: case 109: case 111: case 112: case 113: case 114: case 115: case 116: case 117: case 118: case 119: case 121: case 122: case 123: case 124: case 125: case 126: case 127: case 128: case 129: case 131: case 132: case 133: case 134: case 135: case 136: case 137: case 138: case 139: case 141: case 142: case 143: case 144: case 145: case 146: case 147: case 148: case 149: case 151: case 152: case 153: case 154: case 155: case 156: case 157: case 158: case 159: case 161: case 162: case 163: case 164: case 165: case 166: case 167: case 168: case 169: case 171: case 172: case 173: case 174: case 175: case 176: case 177: case 178: case 179: case 181: case 182: case 183: case 184: case 185: case 186: case 187: case 188: case 189: case 191: case 192: case 193: case 194: case 195: case 196: case 197: case 198: case 199: case 201: case 202: case 203: case 204: case 205: case 206: case 207: case 208: case 209: case 211: case 212: case 213: case 214: case 215: case 216: case 217: case 218: case 219: case 221: case 222: case 223: case 224: case 225: case 226: case 227: case 228: case 229: case 231: case 232: case 233: case 234: case 235: case 236: case 237: case 238: case 239: case 241: case 242: case 243: case 244: case 245: case 246: case 247: case 248: case 249: case 251: case 252: case 253: case 254: case 255: case 256: case 257: case 258: case 259: case 261: case 262: case 263: case 264: case 265: case 266: case 267: case 268: case 269: case 271: case 272: case 273: case 274: case 275: case 276: case 277: case 278: case 279: case 281: case 282: case 283: case 284: case 285: case 286: case 287: case 288: case 289: case 291: case 292: case 293: case 294: case 295: case 296: case 297: case 298: case 299: case 301: case 302: case 303: case 304: case 305: case 306: case 307: case 308: case 309: case 311: case 312: case 313: case 314: case 315: case 316: case 317: case 318: case 319: case 321: case 322: case 323: case 324: case 325: case 326: case 327: case 328: case 329:
                    goto L_AD360;
                case 10: case 20: case 30:
                    a1 = 970;
                    goto L_AD360;
                case 40: case 50: case 60:
                    a1 = 980;
                    goto L_AD360;
                case 70: case 80:
                    a1 = 990;
                    goto L_AD360;
                case 90: case 100:
                    a1 = 1000;
                    goto L_AD360;
                case 110: case 120:
                    a1 = 1010;
                    goto L_AD360;
                case 130: case 140:
                    a1 = 1020;
                    goto L_AD360;
                case 150: case 160:
                    a1 = 1030;
                    goto L_AD360;
                case 170: case 180:
                    a1 = 1040;
                    goto L_AD360;
                case 190: case 200:
                    a1 = 1050;
                    goto L_AD360;
                case 210:
                    a1 = 1060;
                    goto L_AD360;
                case 220: case 230:
                    a1 = 1070;
                    goto L_AD360;
                case 240: case 250:
                    a1 = 1080;
                    goto L_AD360;
                case 260: case 270:
                    goto L_AD35C;
                case 300:
                    a1 = 1100;
                    goto L_AD360;
                case 310:
                    a1 = 1110;
                    goto L_AD360;
                case 320:
                    a1 = 1120;
                    goto L_AD360;
                case 330:
                    a1 = 1130;
                    goto L_AD360;
            }
            return;
        L_AD35C:;
            a1 = 1090;
        }
        L_AD360:;
    }

    public static int ui_seat_has_theme(int s, int g, int a3)
    {
        int v1 = 0, v2 = 0;
        v1 = 0;
        if (I32(s + 7104) != 0)
        {
            v2 = I32(s + 9648);
            if (v2 != 26)
            {
                v1 = 1;
                if (v2 == 11)
                {
                    return I32(g + a3 * 60 + 8) == 0 ? 1 : 0;
                }
            }
        }
        return v1;
    }

    public static void mj_stub_noop_d()
    {
    }

    public static int texload_stub_free()
    {
        return 1;
    }

    public static void mj_stub_ret0_c()
    {
    }

    public static int texset_valid_hi(int a1)
    {
        int v1 = 0;
        v1 = 0;
        if ((uint)a1 > 2U)
        {
            v1 = -1;
        }
        return v1;
    }

    public static void mj_stub_ret1_b()
    {
    }

    public static void mj_stub_ret1_c()
    {
    }

    public static int texload_stub_ready()
    {
        return 1;
    }

    public static void mj_stub_ret1_d()
    {
    }

    public static int voice_wait_ok()
    {
        return 1;
    }

    public static int texset_valid(int a1)
    {
        int v1 = 0;
        v1 = -1;
        if ((uint)a1 <= 2U)
        {
            v1 = 0;
        }
        return v1;
    }

    public static void texset_free(int s, int a2, int g)
    {
        if (a2 != 3)
        {
            if (a2 == 4)
            {
                texset_valid(0);
                texset_process(s, 0, 3);
                return;
            }
            if (a2 == 2)
            {
                texset_valid(0);
                texset_process(s, 0, 4);
                return;
            }
            return;
        }
        texset_valid(0);
        texset_process(s, 0, 2);
    }

    public static void texset_load_direct(int a1, int a2, int a3)
    {
        if (a2 != 2)
        {
            if (a2 == 3)
            {
                texset_valid(1);
                texset_process(a1, 1, 4);
                return;
            }
            if (a2 == 1)
            {
                texset_valid(1);
                texset_process(a1, 1, 3);
                return;
            }
            return;
        }
        texset_valid(1);
        texset_process(a1, 1, 2);
    }

    public static void texset_switch(int a1, int a2, int a3)
    {
        int v1 = 0, v2 = 0, v3 = 0;
        if (a2 != 2)
        {
            if (a2 > 2)
            {
                if (a2 == 3)
                {
                    texset_valid(0);
                    texset_process(a1, 0, 2);
                    texset_valid(1);
                    texset_process(a1, 1, 4);
                    return;
                }
                if (a2 != 4) goto L_AD6A4;
                texset_valid(0);
                v1 = a1;
                v2 = 0;
                v3 = 3;
                goto L_AD700;
            }
            if (a2 == 1)
            {
                texset_valid(1);
                texset_process(a1, 1, 3);
                return;
            }
        L_AD6A4:;
            return;
        }
        texset_valid(0);
        texset_process(a1, 0, 4);
        texset_valid(1);
        v1 = a1;
        v2 = 1;
        v3 = 2;
        L_AD700:;
        texset_process(v1, v2, v3);
    }

    public static int texset_queue(int s, int a2, int g)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0;
        if (a2 == 2) goto L_AD804;
        if (a2 == 3)
        {
            v6 = texset_valid_hi(2);
            v1 = Max0(v6);
            v7 = texset_valid(2);
            if (v7 >= 0)
            {
                v1 = v1 + v7;
            }
            v8 = texset_process(s, 2, 4);
            if (v8 < 0) goto L_AD7E4;
            v5 = v1 + v8;
            goto L_AD858;
        }
        v1 = 0;
        if (a2 == 1)
        {
            v9 = texset_valid_hi(2);
            v1 = Max0(v9);
            v10 = texset_valid(2);
            if (v10 >= 0)
            {
                v1 = v1 + v10;
            }
            v11 = texset_process(s, 2, 3);
            if (v11 < 0) goto L_AD7E4;
            v5 = v1 + v11;
            goto L_AD858;
        }
        L_AD7E4:;
        return v1;
        L_AD804:;
        v2 = texset_valid_hi(2);
        v1 = Max0(v2);
        v3 = texset_valid(2);
        if (v3 >= 0)
        {
            v1 = v1 + v3;
        }
        v4 = texset_process(s, 2, 2);
        if (v4 < 0) goto L_AD7E4;
        v5 = v1 + v4;
        L_AD858:;
        return v5;
    }

    public static int fade_step(int s)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0;
        v1 = I32(s + 10464) - 1;
        W32(s + 10464, v1);
        if (v1 < 0)
        {
            v1 = 0;
            W32(s + 10464, 0);
        }
        v2 = I32(s + 10472);
        v3 = v1 * 255;
        if (v2 != 0)
        {
            if (v2 == 1)
            {
                v6 = I32(s + 10468);
                v7 = v6 - v1;
                W32(s + 10460, Div(v7 * 255, v6));
                v8 = v1 >> 31;
                return (v8 ^ v1) - v8 - 1 < 0 ? 1 : 0;
            }
            v4 = v1 >> 31;
            return (v4 ^ v1) - v4 - 1 < 0 ? 1 : 0;
        }
        W32(s + 10460, Div(v3, I32(s + 10468)));
        v5 = v1 >> 31;
        return (v5 ^ v1) - v5 - 1 < 0 ? 1 : 0;
    }

    public static void nonzero_sign(int a1)
    {
    }

    public static void ui_banner_seats_clear(int s, int a2)
    {
        int v1 = 0, n1 = 0, v2 = 0;
        v1 = 0;
        n1 = 4;
        W32(s + 6464, 4);
        do
        {
            v2 = v1 + a2;
            v1 = v1 + 4;
            W32(v2, -1);
            n1 = n1 - 1;
        } while (n1 != 0);
    }

    public static int ui_cursor_repeat(int a1, int a2, int a3)
    {
        int v1 = 0;
        v1 = I32(a2);
        if (v1 != 0)
        {
            W32(a2, v1 - 1);
            return 10;
        }
        if (I32(a1) == 0)
        {
            W32(a1, 1);
            W32(a2, 8);
            return 11;
        }
        W32(a2, a3);
        return 11;
    }

    public static void ui_result_reset(int s, int g)
    {
        int n1 = 0, v1 = 0, v2 = 0, v3 = 0, v4 = 0, n2 = 0, v5 = 0, v6 = 0, v7 = 0;
        n1 = 4;
        v1 = g + 7944;
        v2 = 0;
        W8(s + 7112, 0);
        W32(s + 7092, -1);
        W32(s + 7080, 0);
        W32(s + 7084, 0);
        do
        {
            if (I32(v1) > 0) goto L_ADB24;
            v3 = I32(v1 + 4);
            v1 = v1 + 752;
            if (v3 > 0) goto L_ADB24;
            v2 = v2 + 1;
            n1 = n1 - 1;
        } while (n1 != 0);
        L_ADAD4:;
        W32(s + 7080, 5);
        W32(s + 7084, 30);
        L_ADAE4:;
        v4 = g + 388;
        n2 = 4;
        v5 = 0;
        W32(s + 7116, 0);
        do
        {
            v6 = g + v5;
            v7 = I32(v4);
            v5 = v5 + 4;
            v4 = v4 + 400;
            W32(v6 + 14428, v7);
            W32(s + 7120, 0);
            n2 = n2 - 1;
        } while (n2 != 0);
        return;
        L_ADB24:;
        W32(s + 7092, v2);
        if (v2 != -1) goto L_ADAE4;
        goto L_ADAD4;
    }

    public static void mj_stub_noop_e()
    {
    }

    public static void mj_stub_noop_f()
    {
    }

    public static void ui_hand_cursor_set(int s, int a2, int a3, int a4)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, cr1 = 0, cr2 = 0, v5 = 0, v6 = 0;
        W32(s + 6460, 120);
        v1 = 0;
        W32(s + 6456, -1);
        v2 = I32(a4);
        v3 = a4 + 4;
        v4 = -1;
        cr1 = Cmp(0x100000, v2);
        cr2 = Cmp(v2, -1);
        if (0x40000 == v2) goto L_ADBCC;
        L_ADB9C:;
        if ((cr1 & 2) != 0) goto L_ADBD4;
        L_ADBA0:;
        if ((cr2 & 2) != 0) goto L_ADBDC;
        L_ADBA4:;
        v5 = v3;
        v1 = v1 + 1;
        v3 = v3 + 4;
        v6 = I32(v5);
        cr1 = Cmp(v1 + 0x100000, v6);
        cr2 = Cmp(v6, -1);
        if (v1 + 0x40000 != v6) goto L_ADB9C;
        L_ADBCC:;
        v4 = v1;
        if ((cr1 & 2) == 0) goto L_ADBA0;
        L_ADBD4:;
        v4 = v1;
        if ((cr2 & 2) == 0) goto L_ADBA4;
        L_ADBDC:;
        if (a3 == 256)
        {
            mj_stub_noop_f();
            W32(s + 6456, 0);
        }
        if (v4 != -1)
        {
            W32(a2, v4);
            return;
        }
        W32(a2, v1 - 1);
    }

    public static void mj_stub_noop_g()
    {
    }

    public static void ui_title_anim_start(int a1)
    {
        W32(a1 + 4, 0);
        W32(a1, 1);
    }

    public static int tile_source_rect(int a1, int a2, int a3, int a4, int a5, int a6)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0;
        if (a6 != 0) goto L_ADCE8;
        v1 = 90;
        v2 = 60;
        if (a5 == 0) goto L_ADCF8;
        L_ADC84:;
        if (a6 == 0) goto L_ADD5C;
        if ((uint)a4 <= 5U)
        {
            switch (a4)
            {
                case 0:
                    goto L_ADC90;
                case 1:
                    v2 = 50;
                    v1 = 45;
                    v3 = 455;
                    v4 = 304;
                    goto L_ADC98;
                case 2: case 4:
                    v3 = 730;
                    v4 = 0;
                    goto L_ADC98;
                case 3:
                    v2 = 50;
                    v1 = 45;
                    v3 = 0;
                    v4 = 304;
                    goto L_ADC98;
                case 5:
                    v3 = 365;
                    v4 = 0;
                    goto L_ADC98;
            }
            return 0;
        }
        L_ADC90:;
        v3 = 0;
        v4 = 0;
        L_ADC98:;
        v5 = a1 & 0xFF;
        if (a1 > 254)
        {
            W32(a3, v1 * 4);
            v8 = (int)((uint)MulHi(v5, 0x38E38E39) >> 1);
            v9 = v2 * (v8 * 3);
            v10 = v5 - v8 * 9;
            W32(a2, v9);
            if (v10 == 2) goto L_ADCC4;
            if (v10 == 4)
            {
                W32(a2, v2 + v9);
                goto L_ADCC4;
            }
            if (v10 != 6) goto L_ADD78;
            W32(a2, v9 + v2 * 2);
            goto L_ADCC4;
        }
        if (v5 <= 8)
        {
            W32(a2, v2 * v5);
            W32(a3, 0);
            v6 = 1;
            W32(a2, v3 + I32(a2));
            W32(a3, v4 + I32(a3));
            goto L_ADCE0;
        }
        if (v5 > 17)
        {
            if (v5 <= 26)
            {
                W32(a2, v2 * (v5 - 18));
                W32(a3, v1 * 2);
                goto L_ADCC4;
            }
            W32(a2, v2 * (v5 - 27));
            W32(a3, v1 * 3);
            goto L_ADCC4;
        }
        W32(a2, v2 * (v5 - 9));
        W32(a3, v1);
        L_ADCC4:;
        v6 = 1;
        W32(a2, v3 + I32(a2));
        W32(a3, v4 + I32(a3));
        L_ADCE0:;
        return v6;
        L_ADCE8:;
        v1 = 60;
        v2 = 40;
        if (a5 != 0) goto L_ADC84;
        L_ADCF8:;
        if (a6 == 0)
        {
            W32(a3, 990);
            if ((uint)a4 > 5U) goto L_ADD0C;
            switch (a4)
            {
                case 0: case 4:
                    v7 = 1;
                    W32(a2, 270);
                    goto L_ADD10;
                case 1:
                    v7 = 1;
                    W32(a2, 165);
                    goto L_ADD10;
                case 2: case 5:
                    v7 = 1;
                    W32(a2, 330);
                    goto L_ADD10;
                case 3:
                    v7 = 1;
                    W32(a2, 210);
                    goto L_ADD10;
            }
            return 0;
        }
        W32(a3, 305);
        if ((uint)a4 <= 7U)
        {
            switch (a4)
            {
                case 0: case 4:
                    v7 = 1;
                    W32(a2, 1090);
                    goto L_ADD10;
                case 1:
                    v7 = 1;
                    W32(a2, 1020);
                    goto L_ADD10;
                case 2: case 5:
                    v7 = 1;
                    W32(a2, 1130);
                    goto L_ADD10;
                case 3:
                    v7 = 1;
                    W32(a2, 1050);
                    goto L_ADD10;
                case 6: case 7:
                    v7 = 1;
                    W32(a2, 910);
                    W32(a3, 305);
                    goto L_ADD10;
            }
            return 0;
        }
        L_ADD0C:;
        v7 = 1;
        L_ADD10:;
        return v7;
        L_ADD5C:;
        v3 = 0;
        v4 = 535;
        if (a4 == 0) goto L_ADC98;
        v3 = 545;
        if (a4 == 5) goto L_ADC98;
        L_ADD78:;
        return 0;
    }

    public static void ui_drawn_tile_x(int s, int a2)
    {
        W32(s + 6816, a2 * 60 + 50);
    }

    public static void ui_drawn_tile_place(int s, int g)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0;
        v1 = g + 320;
        n1 = 13;
        v2 = 0;
        do
        {
            v3 = I32(v1);
            v1 = v1 + 4;
            if (v3 == 255)
            {
                ui_drawn_tile_x(s, v2);
                W32(s + 6456, -1);
                W32(s + 6460, 120);
                return;
            }
            v2 = v2 + 1;
            n1 = n1 - 1;
        } while (n1 != 0);
        ui_drawn_tile_x(s, 13);
        W32(s + 6456, -1);
        W32(s + 6460, 120);
    }

    public static void ui_set_phase(int s, int a2)
    {
        W32(s + 10328, a2);
    }

    public static void mj_stub_ret0_d()
    {
    }

    public static void sprites_reset_colour(int s)
    {
        int v1 = 0, v2 = 0, cr1 = 0;
        v1 = 0;
        do
        {
            v2 = I32(s + v1 + 132);
            if (v2 != 0)
            {
                spr_set_colour(v2, 255, 255, 255, 255);
            }
            cr1 = Cmp(v1, 3068);
            v1 = v1 + 4;
        } while ((cr1 & 2) == 0);
    }

    public static void wait_confirm(int a1, int a2)
    {
        int v1 = 0, v2 = 0;
        if (a2 != 0)
        {
            if (a2 == 1)
            {
                v1 = pad_pressed(0);
                v2 = pad_confirm_mask();
                if ((v1 & v2) == 0) goto L_AE10C;
                W32(a1 + 7180, a2);
                W32(a1 + 7084, a2);
                W32(a1 + 7132, a2);
            }
        L_AE10C:;
        }
    }

    public static void petals_clear(int s)
    {
        memset(s + 9928, 0, 360);
    }

    public static void seat_set_character(int g, int a2, int a3)
    {
        int v1 = 0;
        v1 = g + a3 * 60 + 8;
        W32(v1, a2);
        if ((uint)a2 <= 9U)
        {
            switch (a2)
            {
                case 0:
                    W32(v1 + 4, -1);
                    W32(v1 + 24, 0);
                    W32(v1 + 12, 26);
                    W32(v1 + 8, 90000000);
                    W32(v1 + 20, 502);
                    W32(v1 + 16, 0);
                    goto L_AE23C;
                case 1:
                    W32(v1 + 4, 1100000);
                    W32(v1 + 24, 0);
                    W32(v1 + 12, 10);
                    W32(v1 + 8, 0x55D4A81);
                    W32(v1 + 20, 509);
                    W32(v1 + 16, 1);
                    goto L_AE23C;
                case 2:
                    W32(v1 + 4, 2100000);
                    W32(v1 + 24, 0);
                    W32(v1 + 12, 21);
                    W32(v1 + 8, 0x55D4A82);
                    W32(v1 + 20, 516);
                    W32(v1 + 16, 1);
                    goto L_AE23C;
                case 3:
                    W32(v1 + 4, 3100000);
                    W32(v1 + 24, 0);
                    W32(v1 + 12, 56);
                    W32(v1 + 8, 0x55D4A83);
                    W32(v1 + 20, 523);
                    W32(v1 + 16, 1);
                    goto L_AE23C;
                case 4:
                    W32(v1 + 4, 4100000);
                    W32(v1 + 24, 0);
                    W32(v1 + 12, 31);
                    W32(v1 + 8, 0x55D4A84);
                    W32(v1 + 20, 530);
                    W32(v1 + 16, 1);
                    goto L_AE23C;
                case 5:
                    W32(v1 + 4, 5100000);
                    W32(v1 + 24, 0);
                    W32(v1 + 12, 24);
                    W32(v1 + 8, 0x55D4A85);
                    W32(v1 + 20, 537);
                    W32(v1 + 16, 1);
                    goto L_AE23C;
                case 6:
                    W32(v1 + 4, 6100000);
                    W32(v1 + 24, 0);
                    W32(v1 + 12, 40);
                    W32(v1 + 8, 0x55D4A86);
                    W32(v1 + 20, 544);
                    W32(v1 + 16, 1);
                    goto L_AE23C;
                case 7:
                    W32(v1 + 4, 7100000);
                    W32(v1 + 24, 0);
                    W32(v1 + 12, 38);
                    W32(v1 + 8, 0x55D4A87);
                    W32(v1 + 20, 551);
                    W32(v1 + 16, 1);
                    goto L_AE23C;
                case 8:
                    W32(v1 + 4, 8100000);
                    W32(v1 + 24, 0);
                    W32(v1 + 12, 39);
                    W32(v1 + 8, 0x55D4A88);
                    W32(v1 + 20, 700);
                    W32(v1 + 16, 1);
                    goto L_AE23C;
                case 9:
                    goto L_AE204;
            }
            return;
        L_AE204:;
            W32(v1 + 4, 9100000);
            W32(v1 + 24, 0);
            W32(v1 + 12, 34);
            W32(v1 + 8, 0x55D4A89);
            W32(v1 + 20, 707);
            W32(v1 + 16, 1);
        }
        L_AE23C:;
        W32(v1 + 56, 0);
        W32(v1 + 28, 0);
        W32(v1 + 32, 0);
        W32(v1 + 36, 0);
        W32(v1 + 40, 0);
        W32(v1 + 44, 0);
        W32(v1 + 48, 0);
        W32(v1 + 52, 0);
    }

    public static void voice_request(int s, long a2, int a3)
    {
        if (a2 == 0)
        {
            W32(s + 9676, (int)a2);
            W32(s + 9668, (int)a2);
            W32(s + 9672, (int)a2);
            return;
        }
        voice_stop();
        W32(s + 9676, 1);
        W32(s + 9668, (int)a2);
        W32(s + 9672, a3);
    }

    public static void spritelist_hide_hud()
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0;
        v1 = I32(0x326638);
        if (I32(0x32663C) > 0)
        {
            v2 = v1;
            v3 = 0;
            do
            {
                v4 = v2;
                v3 = v3 + 1;
                v2 = v2 + 4;
                spr_hide(I32(v4));
            } while (I32(0x32663C) > v3);
        }
    }

    public static void spritelist_hide_hud_thunk()
    {
        spritelist_hide_hud();
    }

    public static void spritelist_hide_select()
    {
        int v1 = 0;
        v1 = I32(0x326640);
        spr_hide(I32(v1));
        spr_hide(I32(v1 + 4));
    }

    public static void spritelist_hide_rules()
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0;
        v1 = I32(3302980);
        if (I32(0x326648) > 0)
        {
            v2 = v1;
            v3 = 0;
            do
            {
                v4 = v2;
                v3 = v3 + 1;
                v2 = v2 + 4;
                spr_hide(I32(v4));
            } while (I32(0x326648) > v3);
        }
    }

    public static void spritelist_hide_config()
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0;
        v1 = I32(0x32664C);
        if (I32(0x326650) > 0)
        {
            v2 = v1;
            v3 = 0;
            do
            {
                v4 = v2;
                v3 = v3 + 1;
                v2 = v2 + 4;
                spr_hide(I32(v4));
            } while (I32(0x326650) > v3);
        }
    }

    public static void spritelist_hide_all(int a1)
    {
        spritelist_hide_config();
        spritelist_hide_rules();
        spritelist_hide_select();
        spritelist_hide_hud();
    }

    public static void sprite_show(int a1, int a2)
    {
        if (a2 != -1)
        {
            if (a2 == 1)
            {
                spr_show(I32(a1));
                return;
            }
            spr_hide(I32(a1));
        }
    }

    public static void ui_hide_action_menu(int s)
    {
        int v1 = 0, v2 = 0, v3 = 0, cr1 = 0;
        v1 = 167;
        v2 = s + 800;
        do
        {
            v3 = v2;
            v2 = v2 + 4;
            sprite_show(v3, 0);
            cr1 = Cmp(v1, 179);
            v1 = v1 + 1;
        } while ((cr1 & 2) == 0);
        W32(s + 6456, -1);
        W32(s + 6460, 120);
    }

    public static void ui_show_black(int a1)
    {
        sprite_show(a1 + 2544, 1);
        spr_set_colour(I32(a1 + 2544), 255, 255, 255, U8(a1 + 10463));
    }

    public static void ui_show_table(int a1)
    {
        sprite_show(a1 + 2532, 1);
    }

    public static void button_glyphs_show(int s, int a2)
    {
        int v1 = 0, v2 = 0, cr1 = 0;
        v1 = 0;
        do
        {
            v2 = I32(s + v1 + 10336);
            if (v2 != -1)
            {
                sprite_show(v2 * 4 + s + 132, a2);
            }
            cr1 = Cmp(v1, 60);
            v1 = v1 + 4;
        } while ((cr1 & 2) == 0);
    }

    public static void sprites_show_group(int s, int a2, int a3)
    {
        int v1 = 0, v2 = 0, v3 = 0, cr1 = 0, v4 = 0, v5 = 0, cr2 = 0;
        v1 = s + 132;
        v2 = s + 3352;
        v3 = 0;
        goto L_AE8E4;
        L_AE8D8:;
        cr1 = Cmp(v3, 767);
        v3 = v3 + 1;
        if ((cr1 & 2) != 0) goto L_AE910;
        L_AE8E4:;
        do
        {
            v4 = I32(v2);
            v5 = v1;
            v1 = v1 + 4;
            v2 = v2 + 4;
            if (v4 != a2) goto L_AE8D8;
            sprite_show(v5, a3);
            cr2 = Cmp(v3, 767);
            v3 = v3 + 1;
        } while ((cr2 & 2) == 0);
        L_AE910:;
    }

    public static void sprites_hide_n(int a1, int a2)
    {
        int v1 = 0, v2 = 0, v3 = 0;
        if (a2 > 0)
        {
            v1 = a1;
            v2 = 0;
            do
            {
                v3 = v1;
                v2 = v2 + 1;
                v1 = v1 + 4;
                sprite_show(v3, 0);
            } while (a2 != v2);
        }
    }

    public static void sprites_hide_all(int s)
    {
        int v1 = 0, v2 = 0, v3 = 0, cr1 = 0;
        v1 = 0;
        v2 = s + 132;
        do
        {
            v3 = v2;
            v2 = v2 + 4;
            sprite_show(v3, 0);
            cr1 = Cmp(v1, 767);
            v1 = v1 + 1;
        } while ((cr1 & 2) == 0);
    }

    public static void sprites_hide_all_thunk(int a1)
    {
        sprites_hide_all(a1);
    }

    public static int input_read(int s, int a2)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0;
        v1 = I32(s + 6440);
        v2 = I32(s + 6444);
        W32(s + 6440, 0);
        W32(s + 6444, 0);
        if (a2 == 110) goto L_AEABC;
        if (a2 <= 110) goto L_AEA64;
        if (a2 == 120) goto L_AEABC;
        if (a2 == 200)
        {
            v6 = pad_pressed(0);
            v7 = pad_confirm_mask();
            if ((v6 & v7) == 0) goto L_AEA3C;
            v3 = 20010;
            W32(s + 6444, v2);
            W32(s + 6440, v1);
            goto L_AEA40;
        }
        L_AEA3C:;
        v3 = -1;
        L_AEA40:;
        return v3;
        L_AEA64:;
        if (a2 == 0)
        {
            v4 = pad_held(0);
            if ((v4 & 128) == 0)
            {
                v8 = pad_held(0);
                if ((v8 & 32) == 0)
                {
                    v9 = pad_pressed(0);
                    v10 = pad_confirm_mask();
                    v3 = 2;
                    if ((v9 & v10) != 0) goto L_AEA40;
                    v11 = pad_pressed(0);
                    v12 = pad_cancel_mask();
                    v3 = 5;
                    if ((v11 & v12) != 0) goto L_AEA40;
                    v13 = pad_pressed(0);
                    v3 = 6;
                    if ((v13 & 4096) != 0) goto L_AEA40;
                    v14 = pad_pressed(0);
                    v3 = 7;
                    if ((v14 & 0x8000) != 0) goto L_AEA40;
                    v15 = pad_pressed(0);
                    v3 = 4;
                    if ((v15 & 2048) != 0) goto L_AEA40;
                    goto L_AEA3C;
                }
                v3 = 1;
                W32(s + 6444, v2);
                W32(s + 6440, v1);
                goto L_AEA40;
            }
            W32(s + 6444, v2);
            W32(s + 6440, v1);
            return 0;
        }
        if (a2 != 100) goto L_AEA3C;
        L_AEABC:;
        v5 = pad_held(0);
        if ((v5 & 16) == 0)
        {
            v16 = pad_held(0);
            if ((v16 & 64) != 0)
            {
                v3 = 10012;
                W32(s + 6444, v2);
                W32(s + 6440, v1);
                goto L_AEA40;
            }
            v17 = pad_pressed(0);
            v18 = pad_confirm_mask();
            v3 = 10013;
            if ((v17 & v18) != 0) goto L_AEA40;
            v19 = pad_pressed(0);
            v20 = pad_cancel_mask();
            v3 = 10010;
            if ((v19 & v20) != 0) goto L_AEA40;
            goto L_AEA3C;
        }
        W32(s + 6444, v2);
        W32(s + 6440, v1);
        return 10011;
    }

    public static void ui_action_menu_build(int s, int g, int a3, int a4, int a5)
    {
        int v1 = 0, v2 = 0, v3 = 0, n1 = 0, v4 = 0, cr1 = 0, v5 = 0, v6 = 0, cr2 = 0, cr3 = 0, v7 = 0, v8 = 0, v9 = 0, n2 = 0;
        int v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0, v15 = 0, n3 = 0, v16 = 0, cr4 = 0, v17 = 0, cr5 = 0, v18 = 0, cr6 = 0, v19 = 0;
        int v20 = 0;
        v1 = a5;
        hand_count_kinds(g, 0, 1);
        if (I32(a5 + 52) == 0) goto L_AEDB8;
        if (I32(g + 396) == 255) goto L_AEDB8;
        W32(a3, 13);
        L_AECFC:;
        W8(s + 7114, 1);
        if ((a4 & 8) == 0) goto L_AEE2C;
        L_AED10:;
        v2 = 0;
        v3 = 0;
        n1 = 14;
        do
        {
            v4 = v1;
            cr1 = Cmp(v2, 13);
            v5 = v2;
            v1 = v1 + 4;
            v2 = v2 + 1;
            v6 = I32(v4);
            if (v6 != 0)
            {
                cr2 = Cmp(v3, 0);
                if ((cr1 & 2) != 0)
                {
                    v5 = 19;
                }
                if (I32(g + v5 * 4 + 320) != 255)
                {
                    cr3 = Cmp(v6, v3);
                    if ((cr2 & 2) == 0)
                    {
                        if ((cr3 & 2) == 0) goto L_AEF28;
                    }
                    v3 = v6;
                }
            }
            n1 = n1 - 1;
        } while (n1 != 0);
        L_AED74:;
        W32(s + 6460, 120);
        if (a4 == 8) goto L_AEEB0;
        L_AED84:;
        W32(s + 6456, -1);
        return;
        L_AEDB8:;
        v7 = v1 + 48;
        v8 = 12;
        v9 = 368;
        n2 = 13;
        if ((a4 & 42) == 0)
        {
            do
            {
                v19 = v7;
                v20 = v9;
                v7 = v7 - 4;
                v9 = v9 - 4;
                if (I32(v19) != 0)
                {
                    if (I32(g + v20) != 255)
                    {
                        W32(a3, v8);
                        goto L_AECFC;
                    }
                }
                v8 = v8 - 1;
                n2 = n2 - 1;
            } while (n2 != 0);
            goto L_AECFC;
        }
        v10 = 0;
        v11 = 0;
        do
        {
            v12 = v11 + v1;
            v13 = v11 + g;
            v11 = v11 + 4;
            if (I32(v12) != 0)
            {
                if (I32(v13 + 320) != 255)
                {
                    W32(a3, v10);
                    goto L_AECFC;
                }
            }
            v10 = v10 + 1;
            n2 = n2 - 1;
        } while (n2 != 0);
        W8(s + 7114, 1);
        if ((a4 & 8) != 0) goto L_AED10;
        L_AEE2C:;
        if ((a4 & 34) == 0) goto L_AED74;
        v14 = 0;
        v15 = 255;
        n3 = 14;
        do
        {
            v16 = v1;
            cr4 = Cmp(v14, 13);
            v17 = v14;
            v1 = v1 + 4;
            v14 = v14 + 1;
            if (I32(v16) != 0)
            {
                cr5 = Cmp(v15, 255);
                if ((cr4 & 2) != 0)
                {
                    v17 = 19;
                }
                v18 = I32(g + v17 * 4 + 320);
                if (v18 != 255)
                {
                    cr6 = Cmp(v18, v15);
                    v15 = v18;
                    if ((cr5 & 2) == 0)
                    {
                        if ((cr6 & 2) == 0) goto L_AEF28;
                    }
                }
            }
            n3 = n3 - 1;
        } while (n3 != 0);
        W32(s + 6460, 120);
        if (a4 != 8) goto L_AED84;
        L_AEEB0:;
        W32(s + 6456, 0);
        return;
        L_AEF28:;
        W8(s + 7114, 0);
        goto L_AED74;
    }

    public static void sprite_ensure(int a1, int a2, int a3)
    {
        int v1 = 0, v2 = 0;
        v1 = spr_flags(I32(a1));
        if ((v1 & 1) != 0)
        {
            if ((v1 & 2) == 0) goto L_AEFAC;
        }
        v2 = spr_create_from_tex(a2, a3, 1);
        W32(a1, v2);
        L_AEFAC:;
    }

    public static void sprite_set_texture(int a1, int a2)
    {
        int v1 = 0, v2 = 0, v3 = 0;
        v1 = I32(a1);
        if (v1 != 0)
        {
            if (a2 != 0)
            {
                v2 = I32(v1 + 4);
                spr_delete(v1);
                v3 = spr_create_from_tex(a2, v2, 1);
                W32(a1, v3);
            }
        }
    }

    public static void sprites_delete_all(int a1)
    {
        int v1 = 0, cr1 = 0;
        v1 = 0;
        do
        {
            spr_delete(I32(a1 + v1 + 132));
            cr1 = Cmp(v1, 3068);
            v1 = v1 + 4;
        } while ((cr1 & 2) == 0);
    }

    public static void sprite_delete(int a1)
    {
        int v1 = 0;
        v1 = I32(a1);
        if (v1 != 0)
        {
            spr_hide(v1);
            spr_delete(I32(a1));
            W32(a1, 0);
        }
    }

    public static int sprite_delete2(int a1)
    {
        int v1 = 0;
        v1 = I32(a1);
        if (v1 != 0)
        {
            spr_hide(v1);
            spr_delete(I32(a1));
            W32(a1, 0);
        }
        return 1;
    }

    public static void spritelist_delete_hud()
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, cr1 = 0;
        v1 = I32(0x326638);
        if (I32(0x32663C) > 0)
        {
            v2 = 0;
            v3 = 0;
            do
            {
                v4 = v3 + v1;
                v2 = v2 + 1;
                v3 = v3 + 4;
                spr_delete(I32(v4));
                cr1 = Cmp(I32(0x32663C), v2);
                W32(v4, 0);
            } while ((cr1 & 4) != 0);
        }
        W32(0x326654, 0);
    }

    public static void spritelist_delete_select()
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, cr1 = 0;
        v1 = I32(0x326640);
        if (I32(3303000) > 0)
        {
            v2 = 0;
            v3 = 0;
            do
            {
                v4 = v3 + v1;
                v2 = v2 + 1;
                v3 = v3 + 4;
                spr_delete(I32(v4));
                cr1 = Cmp(I32(3303000), v2);
                W32(v4, 0);
            } while ((cr1 & 4) != 0);
        }
        W32(0x32665C, 0);
    }

    public static void spritelist_delete_rules()
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, cr1 = 0;
        v1 = I32(3302980);
        if (I32(0x326648) > 0)
        {
            v2 = 0;
            v3 = 0;
            do
            {
                v4 = v3 + v1;
                v2 = v2 + 1;
                v3 = v3 + 4;
                spr_delete(I32(v4));
                cr1 = Cmp(I32(0x326648), v2);
                W32(v4, 0);
            } while ((cr1 & 4) != 0);
        }
    }

    public static void spritelist_delete_config()
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, cr1 = 0;
        v1 = I32(0x32664C);
        if (I32(0x326650) > 0)
        {
            v2 = 0;
            v3 = 0;
            do
            {
                v4 = v3 + v1;
                v2 = v2 + 1;
                v3 = v3 + 4;
                spr_delete(I32(v4));
                cr1 = Cmp(I32(0x326650), v2);
                W32(v4, 0);
            } while ((cr1 & 4) != 0);
        }
    }
}
