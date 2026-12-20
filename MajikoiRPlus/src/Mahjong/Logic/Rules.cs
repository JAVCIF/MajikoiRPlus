#pragma warning disable CS0162, CS0164, CS0168, CS0219
namespace MajikoiRPlus.Mahjong;

public static partial class Mj
{
    public static void sort_ints(int a1, int a2, int a3)
    {
        int v1 = 0, cr1 = 0, v2 = 0, v3 = 0, n1 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, cr2 = 0, v11 = 0;
        int v12 = 0, n2 = 0, v13 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0;
        if (a2 <= 1)
        {
            return;
        }
        if (a1 == 0)
        {
            return;
        }
        if (a3 == 1) goto L_9F858;
        if (a3 != 2)
        {
            return;
        }
        v1 = 1;
        cr1 = Cmp(a2, 1);
        L_9F7E0:;
        if ((cr1 & 4) != 0) goto L_9F7FC;
        v2 = a1 + 4;
        L_9F7E8:;
        v1 = v1 + 1;
        a1 = v2;
        cr1 = Cmp(a2, v1);
        if (a2 != v1) goto L_9F7E0;
        return;
        L_9F7FC:;
        v2 = a1 + 4;
        v3 = a1;
        n1 = a2 - v1;
        v4 = v2;
        if (v1 + 1 > a2) goto L_9F908;
        if (a2 == -2147483648) goto L_9F908;
        L_9F82C:;
        while (true)
        {
            v5 = v4;
            v6 = I32(v3);
            v4 = v4 + 4;
            v7 = I32(v5);
            v8 = v6 ^ v7;
            v9 = v7 ^ v8;
            if (v6 > v7)
            {
                W32(v5, v9);
                W32(v3, v8 ^ v9);
                n1 = n1 - 1;
                if (n1 == 0) goto L_9F7E8;
                goto L_9F82C;
            }
            n1 = n1 - 1;
            if (n1 == 0) goto L_9F7E8;
        }
        L_9F858:;
        v10 = 1;
        if (a2 > 1) goto L_9F87C;
        L_9F864:;
        v10 = v10 + 1;
        cr2 = Cmp(a2, v10);
        a1 = a1 + 4;
        if (a2 == v10)
        {
            return;
        }
        L_9F878:;
        if ((cr2 & 4) == 0) goto L_9F864;
        L_9F87C:;
        v11 = a1 + 4;
        v12 = a1;
        n2 = a2 - v10;
        v13 = v11;
        if (v10 + 1 > a2) goto L_9F914;
        if (a2 == -2147483648) goto L_9F914;
        L_9F8AC:;
        do
        {
            v14 = v13;
            v15 = I32(v12);
            v13 = v13 + 4;
            v16 = I32(v14);
            v17 = v15 ^ v16;
            v18 = v16 ^ v17;
            if (v15 < v16)
            {
                W32(v14, v18);
                W32(v12, v17 ^ v18);
                n2 = n2 - 1;
                if (n2 == 0) goto L_9F8D4;
                goto L_9F8AC;
            }
            n2 = n2 - 1;
        } while (n2 != 0);
        L_9F8D4:;
        v10 = v10 + 1;
        a1 = v11;
        cr2 = Cmp(a2, v10);
        if (a2 != v10) goto L_9F878;
        return;
        L_9F908:;
        n1 = 1;
        goto L_9F82C;
        L_9F914:;
        n2 = 1;
        goto L_9F8AC;
    }

    public static void menu_cursor_move(int a1, int a2, int a3)
    {
        int v1 = 0;
        if ((a3 & 1) == 0)
        {
            if ((a3 & 2) == 0) goto L_9F944;
            if ((a3 & 16) == 0)
            {
                return;
            }
            v1 = a2 - 1;
            if (a1 >= v1)
            {
                a1 = v1;
                goto L_9F944;
            }
            return;
        }
        if ((a3 & 16) == 0)
        {
            return;
        }
        if (a1 <= 0)
        {
            a1 = 0;
            goto L_9F944;
        }
        a1 = a1 - 1;
        L_9F944:;
    }

    public static void mj_stub_ret1_a()
    {
    }

    public static int rng_next(int g)
    {
        int v1 = 0, v2 = 0;
        v1 = I32(g + 7816);
        v2 = v1 * 5 + 1;
        W32(g + 7816, v2);
        return v2;
    }

    public static void hand_sort(int g, int a2)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, n1 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, n2 = 0, n3 = 0;
        v1 = 1;
        v2 = 1;
        v3 = 0;
        v4 = a2 * 100;
        L_9F9FC:;
        v5 = v4 + v3;
        v6 = g + (v4 + v1) * 4 + 320;
        n1 = 13 - v1;
        if (v1 + 1 > 13)
        {
            n1 = 1;
        }
        do
        {
            v7 = v6;
            v8 = I32(g + v5 * 4 + 320);
            v6 = v6 + 4;
            v9 = I32(v7);
            if ((v8 & 0xFF) > (v9 & 0xFF))
            {
                v10 = v8 ^ v9;
                if (v8 != v9)
                {
                    v11 = v9 ^ v10;
                    W32(v7, v11);
                    W32(g + v5 * 4 + 320, v10 ^ v11);
                }
            }
            n1 = n1 - 1;
        } while (n1 != 0);
        n2 = 13 - v2;
        if (v2 > 12)
        {
            n2 = 1;
        }
        v1 = v2 + 1;
        n3 = n2 - 1;
        if (n3 != 0)
        {
            do
            {
                if (v1 <= 12)
                {
                    v3 = v2;
                    v2 = v1;
                    goto L_9F9FC;
                }
                v2 = v1;
                v1 = v1 + 1;
                n3 = n3 - 1;
            } while (n3 != 0);
        }
    }

    public static void discard_push(int g, int a2)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0;
        v1 = 0;
        n1 = 25;
        v2 = g + a2 * 400 + 480;
        goto L_9FAF4;
        L_9FAF0:;
        n1 = n1 - 1;
        if (n1 == 0)
        {
            v4 = 65;
            goto L_9FB14;
        }
        L_9FAF4:;
        v3 = v2;
        v4 = v1 + 40;
        v2 = v2 + 4;
        v1 = v1 + 1;
        if ((uint)(I32(v3) - 254) > 1U) goto L_9FAF0;
        L_9FB14:;
        if (I32(g + a2 * 48 + 7044) != 2)
        {
            v5 = a2 * 100;
            v6 = v5 + v4;
            if (I32(g + v6 * 4 + 320) == 254) goto L_9FB6C;
            W32(g + v6 * 4 + 320, I32(g + 11208));
            return;
        }
        v5 = a2 * 100;
        L_9FB6C:;
        W32(g + (v5 + v4) * 4 + 320, I32(g + 11208) | 128);
    }

    public static void called_tile_push(int g, int a2, int a3)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0;
        v1 = a2 * 64 + 13968;
        n1 = 16;
        v2 = g + v1 + 12;
        do
        {
            v3 = v2;
            v2 = v2 + 4;
            if (I32(v3) == 255)
            {
                W32(g + v1 + 12, a3);
                return;
            }
            v1 = v1 + 4;
            n1 = n1 - 1;
        } while (n1 != 0);
    }

    public static void passed_tile_push(int g, int a2, int a3)
    {
        int v1 = 0, v2 = 0, n1 = 0, v3 = 0, v4 = 0;
        v1 = a2 * 16;
        v2 = a2 * 64 - v1 + g + 14236;
        n1 = 12;
        v3 = (v1 - a2 * 4) * 4 + 14224;
        do
        {
            v4 = v2;
            v2 = v2 + 4;
            if (I32(v4) == 255)
            {
                W32(g + v3 + 12, a3);
                return;
            }
            v3 = v3 + 4;
            n1 = n1 - 1;
        } while (n1 != 0);
    }

    public static void passed_tile_clear(int g, int a2)
    {
        int n1 = 0, v1 = 0, v2 = 0;
        n1 = 12;
        v1 = a2 * 48 + g + 14236;
        do
        {
            v2 = v1;
            v1 = v1 + 4;
            W32(v2, 255);
            n1 = n1 - 1;
        } while (n1 != 0);
    }

    public static int tile_index(int a1)
    {
        if (a1 > 127)
        {
            a1 = a1 - 128;
        }
        if (a1 > 255)
        {
            a1 = a1 - 256;
        }
        return a1;
    }

    public static int tile_matches_mask(int g, int a2, int a3)
    {
        int v1 = 0, v2 = 0, n1 = 0, v3 = 0, v4 = 0;
        v1 = tile_index(a2);
        if ((a3 & 0x20000000) != 0)
        {
            v2 = 0;
            n1 = 5;
            do
            {
                v3 = I32(g + v2 + 6720);
                if (v3 == 255) goto L_9FCF4;
                if (v1 == v3)
                {
                    v4 = 1;
                    goto L_9FD00;
                }
                v2 = v2 + 4;
                n1 = n1 - 1;
            } while (n1 != 0);
        }
        L_9FCF4:;
        v4 = 0;
        if ((uint)v1 <= 33U)
        {
            switch (v1)
            {
                case 0:
                    v4 = a3 >> 9 & 1;
                    goto L_9FD00;
                case 1:
                    v4 = a3 >> 10 & 1;
                    goto L_9FD00;
                case 2:
                    v4 = a3 >> 11 & 1;
                    goto L_9FD00;
                case 3:
                    v4 = a3 >> 12 & 1;
                    goto L_9FD00;
                case 4:
                    v4 = a3 >> 13 & 1;
                    goto L_9FD00;
                case 5:
                    v4 = a3 >> 14 & 1;
                    goto L_9FD00;
                case 6:
                    v4 = a3 >> 15 & 1;
                    goto L_9FD00;
                case 7:
                    v4 = a3 >> 16 & 1;
                    goto L_9FD00;
                case 8:
                    v4 = a3 >> 17 & 1;
                    goto L_9FD00;
                case 9:
                    v4 = a3 & 1;
                    goto L_9FD00;
                case 10:
                    v4 = a3 >> 1 & 1;
                    goto L_9FD00;
                case 11:
                    v4 = a3 >> 2 & 1;
                    goto L_9FD00;
                case 12:
                    v4 = a3 >> 3 & 1;
                    goto L_9FD00;
                case 13:
                    v4 = a3 >> 4 & 1;
                    goto L_9FD00;
                case 14:
                    v4 = a3 >> 5 & 1;
                    goto L_9FD00;
                case 15:
                    v4 = a3 >> 6 & 1;
                    goto L_9FD00;
                case 16:
                    v4 = a3 >> 7 & 1;
                    goto L_9FD00;
                case 17:
                    v4 = a3 >> 8 & 1;
                    goto L_9FD00;
                case 18:
                    v4 = a3 >> 18 & 1;
                    goto L_9FD00;
                case 19:
                    v4 = a3 >> 19 & 1;
                    goto L_9FD00;
                case 20:
                    v4 = a3 >> 20 & 1;
                    goto L_9FD00;
                case 21:
                    v4 = a3 >> 21 & 1;
                    goto L_9FD00;
                case 22:
                    v4 = a3 >> 22 & 1;
                    goto L_9FD00;
                case 23:
                    v4 = a3 >> 23 & 1;
                    goto L_9FD00;
                case 24:
                    v4 = a3 >> 24 & 1;
                    goto L_9FD00;
                case 25:
                    v4 = a3 >> 25 & 1;
                    goto L_9FD00;
                case 26:
                    v4 = a3 >> 26 & 1;
                    goto L_9FD00;
                case 27: case 28: case 29: case 30:
                    v4 = a3 >> 27 & 1;
                    goto L_9FD00;
                case 31: case 32: case 33:
                    v4 = a3 >> 28 & 1;
                    goto L_9FD00;
            }
            return 0;
        }
        L_9FD00:;
        return v4;
    }

    public static void kandora_pending_clear(int a1)
    {
        W32(a1 + 12, 0);
        W32(a1 + 4, -1);
        W32(a1, 0);
        W32(a1 + 8, 0);
    }

    public static void riichi_pending_clear(int a1)
    {
        W32(a1 + 4, -1);
        W32(a1, 0);
    }

    public static void riichi_pending_set(int g, int a2, int a3)
    {
        if ((uint)(a3 - 1) <= 1U)
        {
            if ((uint)a2 <= 3U)
            {
                W32(g + 14464, a2);
                W32(g + 14460, a3);
            }
        }
    }

    public static void riichi_pending_commit(int g, int a2)
    {
        int v1 = 0;
        if (I32(g + 14460) != a2)
        {
            return;
        }
        v1 = I32(g + 14464);
        W32(g + 11212, I32(g + 11212) + 1);
        W32(g + v1 * 400 + 392, I32(g + v1 * 400 + 392) - 1000);
        riichi_pending_clear(g + 14460);
    }

    public static void dora_clear(int g)
    {
        int v1 = 0, n1 = 0, v2 = 0;
        v1 = 0;
        n1 = 10;
        do
        {
            v2 = g + v1;
            v1 = v1 + 4;
            W32(v2 + 6720, 255);
            n1 = n1 - 1;
        } while (n1 != 0);
    }

    public static int dora_from_indicator(int a1)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0;
        v1 = a1 + 10;
        if (a1 > 26)
        {
            v4 = (a1 - 22 & 3) + 27;
            if (a1 <= 30) goto L_A0014;
            v5 = a1 - 27;
            v4 = a1;
            if (a1 > 33) goto L_A0014;
            v6 = v5 / 3;
            return v5 - v6 * 3 + 31;
        }
        v2 = a1 / 9;
        v3 = v1 / 9;
        v4 = v1 - v3 * 9 + v2 * 9;
        L_A0014:;
        return v4;
    }

    public static void dora_reveal(int g)
    {
        int n1 = 0, v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0;
        int v14 = 0;
        n1 = 5;
        v1 = 0;
        v2 = g + 6720;
        do
        {
            v3 = I32(v2);
            v2 = v2 + 4;
            if (v3 == 255)
            {
                if (v1 <= 0) goto L_A00C0;
                goto L_A00B4;
            }
            v1 = v1 + 1;
            n1 = n1 - 1;
        } while (n1 != 0);
        L_A00B4:;
        if (I32(g + 12084) == 0) goto L_A0168;
        L_A00C0:;
        if (I32(g + 12116) == 0) goto L_A0190;
        v4 = v1 * 2;
        v5 = v1 * 4;
        v6 = v4 * 4 + 488;
        W32(g + v5 + 6720, U8(g + v6 + 11355));
        v7 = I32(g + 7260) - v4;
        v8 = I32(g + 7256);
        v9 = v7 - 6;
        W32(g + v5 + 6740, U8(g + v1 * 8 + 11847));
        if (v9 < 0) goto L_A01FC;
        L_A0134:;
        W32(g + (v8 * 34 + v9) * 4 + 7268, I32(g + v6 + 11352));
        L_A0168:;
        return;
        L_A0190:;
        v10 = v1 * 2;
        v11 = v1 * 4;
        v6 = v10 * 4 + 488;
        v12 = dora_from_indicator(U8(g + v6 + 11355));
        W32(g + v11 + 6720, v12);
        v13 = dora_from_indicator(U8(g + v1 * 8 + 11847));
        v14 = I32(g + 7260);
        W32(g + v11 + 6740, v13);
        v7 = v14 - v10;
        v8 = I32(g + 7256);
        v9 = v7 - 6;
        if (v9 >= 0) goto L_A0134;
        L_A01FC:;
        v8 = v8 + 1;
        if (v8 > 3)
        {
            v8 = 0;
        }
        v9 = v7 + 28;
        goto L_A0134;
    }

    public static int kandora_reveal_pending(int g, int a2)
    {
        if ((uint)(a2 - 1) <= 1U)
        {
            if (I32(g + 14444) == a2)
            {
                dora_reveal(g);
                W32(g + 14456, 0);
                W32(g + 14444, 0);
                W32(g + 14452, 0);
                return 1;
            }
        }
        return 0;
    }

    public static void kandora_on_kan(int g, int a2, int a3)
    {
        int v1 = 0;
        if (a2 == 1) goto L_A0308;
        if (a2 >= 1)
        {
            if (a2 <= 3) goto L_A030C;
        }
        L_A02DC:;
        L_A02E0:;
        return;
        L_A0308:;
        W32(g + 14452, a2);
        L_A030C:;
        if ((uint)a3 > 3U) goto L_A02DC;
        if (I32(g + 14444) != 0)
        {
            dora_reveal(g);
        }
        v1 = I32(g + 12156);
        W32(g + 14444, 0);
        W32(g + 14448, a3);
        W32(g + 14456, 1);
        if (v1 == 0)
        {
            W32(g + 14444, 1);
            return;
        }
        if (v1 == 1)
        {
            if (a2 == 1)
            {
                W32(g + 14444, a2);
                goto L_A02E0;
            }
            if (a2 < 1) goto L_A037C;
            if (a2 > 3) goto L_A037C;
            W32(g + 14444, 2);
            goto L_A02E0;
        }
        L_A037C:;
    }

    public static int dora_to_indicator(int a1)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0;
        v1 = a1 + 8;
        if (a1 > 26)
        {
            v4 = (a1 & 3) + 27;
            if (a1 <= 30) goto L_A0434;
            v5 = a1 - 29;
            v4 = a1;
            if (a1 > 33) goto L_A0434;
            v6 = v5 / 3;
            return v5 - v6 * 3 + 31;
        }
        v2 = a1 / 9;
        v3 = v1 / 9;
        v4 = v1 - v3 * 9 + v2 * 9;
        L_A0434:;
        return v4;
    }

    public static void count_unseen_tiles(int a1, int a2, int a3)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0, n2 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0;
        int v13 = 0, v14 = 0, v15 = 0, v16 = 0, n3 = 0, v17 = 0, cr1 = 0, v18 = 0, n4 = 0, v19 = 0, v20 = 0, v21 = 0, cr2 = 0, v22 = 0;
        int v23 = 0, v24 = 0, v25 = 0, cr3 = 0;
        if (a3 != 0)
        {
            v1 = 0;
            n1 = 34;
            do
            {
                v2 = v1 + a3;
                v1 = v1 + 4;
                W32(v2, 4);
                n1 = n1 - 1;
            } while (n1 != 0);
            if ((uint)a2 <= 3U)
            {
                v3 = a2 * 400;
                n2 = 13;
                v4 = a1 + v3 + 320;
                do
                {
                    v5 = v4;
                    v4 = v4 + 4;
                    v6 = I32(v5);
                    if ((v6 & 256) != 0)
                    {
                        v6 = RotL(RotL(v6, 23) & 0x7FFFFFFF, 9);
                    }
                    if ((v6 & 128) != 0)
                    {
                        v6 = RotL(RotL(v6, 24) & 0x7FFFFFFF, 8);
                    }
                    v7 = v6 * 4;
                    if (v6 == 255) goto L_A0540;
                    W32(a3 + v7, I32(a3 + v7) - 1);
                    n2 = n2 - 1;
                } while (n2 != 0);
            L_A0540:;
                v8 = I32(a1 + v3 + 396);
                if ((v8 & 256) != 0)
                {
                    v8 = RotL(RotL(v8, 23) & 0x7FFFFFFF, 9);
                }
                if ((v8 & 128) != 0)
                {
                    v8 = RotL(RotL(v8, 24) & 0x7FFFFFFF, 8);
                }
                if (v8 != 255)
                {
                    v9 = v8 * 4;
                    W32(a3 + v9, I32(a3 + v9) - 1);
                }
            }
            v10 = 0;
            do
            {
                v11 = a3 + 84;
                v12 = 0;
                v13 = v10 * 400;
                v14 = a1 + v13 + 400;
                do
                {
                    v15 = I32(v14);
                    if ((uint)(v15 % 16 & 0xFF) <= 3U)
                    {
                        v16 = v11;
                        n3 = 4;
                        do
                        {
                            v17 = v16;
                            v16 = v16 + 4;
                            W32(v17, I32(v17) - 1);
                            n3 = n3 - 1;
                        } while (n3 != 0);
                    }
                    cr1 = Cmp(v12, 3);
                    v14 = v14 + 20;
                    v11 = v11 + 20;
                    v12 = v12 + 1;
                } while ((cr1 & 2) == 0);
                v18 = a1 + v13 + 480;
                n4 = 24;
                goto L_A0634;
            L_A0624:;
                W32(a3 + v19, I32(a3 + v19) - 1);
                n4 = n4 - 1;
                if (n4 == 0) goto L_A067C;
            L_A0634:;
                v20 = v18;
                v18 = v18 + 4;
                v21 = I32(v20);
                if ((v21 & 256) != 0)
                {
                    v21 = RotL(RotL(v21, 23) & 0x7FFFFFFF, 9);
                }
                if ((v21 & 128) != 0)
                {
                    v21 = RotL(RotL(v21, 24) & 0x7FFFFFFF, 8);
                }
                v19 = v21 * 4;
                if (v21 != 255) goto L_A0624;
            L_A067C:;
                cr2 = Cmp(v10, 3);
                v10 = v10 + 1;
            } while ((cr2 & 2) == 0);
            v22 = 0;
            do
            {
                v23 = I32(a1 + v22 + 6720);
                if ((v23 & 256) != 0)
                {
                    v23 = RotL(RotL(v23, 23) & 0x7FFFFFFF, 9);
                }
                if ((v23 & 128) != 0)
                {
                    v23 = RotL(RotL(v23, 24) & 0x7FFFFFFF, 8);
                }
                v24 = v23;
                if (v23 == 255) goto L_A06F4;
                v25 = dora_to_indicator(v24);
                cr3 = Cmp(v22, 16);
                v22 = v22 + 4;
                W32(a3 + v25 * 4, I32(a3 + v25 * 4) - 1);
            } while ((cr3 & 2) == 0);
        }
        L_A06F4:;
    }

    public static int count_visible_of_tile(int g, int a2, int a3)
    {
        int v1 = 0, v2 = 0, n1 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, n2 = 0;
        int v13 = 0, v14 = 0, cr1 = 0, v15 = 0, n3 = 0, v16 = 0, v17 = 0, v18 = 0, cr2 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, cr3 = 0;
        v1 = 0;
        if ((uint)a2 > 3U) goto L_A07FC;
        v2 = a2 * 400;
        n1 = 13;
        v3 = g + v2 + 320;
        do
        {
            v4 = v3;
            v3 = v3 + 4;
            v5 = I32(v4);
            if ((v5 & 256) != 0)
            {
                v5 = RotL(RotL(v5, 23) & 0x7FFFFFFF, 9);
            }
            if ((v5 & 128) != 0)
            {
                v5 = RotL(RotL(v5, 24) & 0x7FFFFFFF, 8);
            }
            v6 = v5 ^ a3;
            if (v5 == 255) goto L_A07B0;
            v1 = v1 + (v6 == 0 ? 1 : 0);
            n1 = n1 - 1;
        } while (n1 != 0);
        L_A07B0:;
        v7 = I32(g + v2 + 396);
        if ((v7 & 256) != 0)
        {
            v7 = RotL(RotL(v7, 23) & 0x7FFFFFFF, 9);
            if ((v7 & 128) == 0) goto L_A07D8;
            goto L_A0988;
        }
        if ((v7 & 128) != 0) goto L_A0988;
        L_A07D8:;
        if (v7 == 255) goto L_A07FC;
        L_A07E0:;
        v1 = v1 + (v7 == a3 ? 1 : 0);
        L_A07FC:;
        v8 = 0;
        do
        {
            v9 = 21;
            v10 = v8 * 400;
            v11 = g + v10 + 400;
            do
            {
                v12 = I32(v11);
                if ((uint)(v12 % 16 & 0xFF) <= 3U)
                {
                    n2 = 4;
                    v13 = g + (v8 * 100 + v9) * 4 + 320;
                    do
                    {
                        v14 = v13;
                        v13 = v13 + 4;
                        v1 = v1 + (I32(v14) == a3 ? 1 : 0);
                        n2 = n2 - 1;
                    } while (n2 != 0);
                }
                cr1 = Cmp(v9, 36);
                v11 = v11 + 20;
                v9 = v9 + 5;
            } while ((cr1 & 2) == 0);
            v15 = g + v10 + 480;
            n3 = 24;
            goto L_A08A8;
        L_A08A0:;
            v1 = v1 + (v16 == 0 ? 1 : 0);
            n3 = n3 - 1;
            if (n3 == 0) goto L_A08FC;
        L_A08A8:;
            v17 = v15;
            v15 = v15 + 4;
            v18 = I32(v17);
            if ((v18 & 256) != 0)
            {
                v18 = RotL(RotL(v18, 23) & 0x7FFFFFFF, 9);
            }
            if ((v18 & 128) != 0)
            {
                v18 = RotL(RotL(v18, 24) & 0x7FFFFFFF, 8);
            }
            v16 = v18 ^ a3;
            if (v18 != 255) goto L_A08A0;
        L_A08FC:;
            cr2 = Cmp(v8, 3);
            v8 = v8 + 1;
        } while ((cr2 & 2) == 0);
        v19 = 0;
        do
        {
            v20 = I32(g + v19 + 6720);
            v21 = v20 & 256;
            if (v20 == 255) goto L_A0964;
            if (v21 != 0)
            {
                v20 = RotL(RotL(v20, 23) & 0x7FFFFFFF, 9);
            }
            v22 = dora_to_indicator(v20);
            cr3 = Cmp(v19, 16);
            v19 = v19 + 4;
            v1 = v1 + (v22 == a3 ? 1 : 0);
        } while ((cr3 & 2) == 0);
        L_A0964:;
        return v1;
        L_A0988:;
        v7 = RotL(RotL(v7, 24) & 0x7FFFFFFF, 8);
        if (v7 != 255) goto L_A07E0;
        goto L_A07FC;
    }

    public static int digits_count(int a1)
    {
        int v1 = 0;
        v1 = 1;
        if (a1 > 9)
        {
            do
            {
                v1 = v1 + 1;
                a1 = a1 / 10;
            } while (a1 > 9);
        }
        return v1;
    }

    public static int digit_at(int a1, int a2)
    {
        int v1 = 0, v2 = 0, n1 = 0, v3 = 0, v4 = 0;
        v1 = 0;
        if (a2 > 0)
        {
            v2 = 1;
            if (a2 > 1)
            {
                n1 = a2 - 1;
                do
                {
                    v2 = v2 * 10;
                    n1 = n1 - 1;
                } while (n1 != 0);
            }
            v3 = Div(a1, v2);
            v4 = v3 / 10;
            v1 = v3 - v4 * 10;
        }
        return v1;
    }

    public static int dealer_seat(int g)
    {
        return I32(g + 7224);
    }

    public static int first_int(int a1)
    {
        return I32(a1);
    }

    public static int seat_wind_index(int a1, int a2)
    {
        int v1 = 0, v2 = 0, n1 = 0, v3 = 0;
        v1 = a1 + 7224;
        v2 = 0;
        n1 = 4;
        do
        {
            v3 = I32(v1);
            v1 = v1 + 4;
            if (v3 == a2) goto L_A0A98;
            v2 = v2 + 1;
            n1 = n1 - 1;
        } while (n1 != 0);
        L_A0A98:;
        return v2;
    }

    public static int wall_draw(int g, int a2)
    {
        int cr1 = 0, v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, cr2 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0;
        int v13 = 0, v14 = 0, v15 = 0;
        if (a2 == 1) goto L_A0ACC;
        if (a2 <= 1)
        {
            if (a2 != 0) goto L_A0AC0;
            v15 = I32(g + 11896);
            W32(g + 11896, v15 + 1);
            v1 = I32(g + v15 * 4 + 11352);
            goto L_A0AC4;
        }
        if (a2 == 2) goto L_A0BAC;
        cr1 = Cmp(a2, 3);
        if (a2 == 3) goto L_A0AD0;
        L_A0AC0:;
        v1 = 0;
        L_A0AC4:;
        return v1;
        L_A0ACC:;
        cr1 = Cmp(a2, 3);
        L_A0AD0:;
        v2 = I32(g + 11896);
        W32(g + 7244, I32(g + 7244) + 1);
        W32(g + 11896, v2 + 1);
        v1 = I32(g + v2 * 4 + 11352);
        if ((cr1 & 2) != 0)
        {
            v5 = I32(g + 7252);
            v3 = I32(g + 7248);
            v4 = v5 + 3;
            W32(g + 7252, v4);
            goto L_A0B10;
        }
        v3 = 0;
        v4 = I32(g + 7252);
        v5 = 0;
        L_A0B10:;
        v6 = 0;
        while (true)
        {
            cr2 = Cmp(v6, 0);
            if (v4 > 33)
            {
                v4 = v4 - 34;
                v7 = I32(g + 7248) - 1;
                W32(g + 7248, v7);
                if (v7 < 0)
                {
                    W32(g + 7248, 3);
                    W32(g + 7252, v4);
                    goto L_A0B40;
                }
                W32(g + 7252, v4);
            }
        L_A0B40:;
            if ((cr2 & 2) == 0)
            {
                if ((cr1 & 2) == 0) goto L_A0AC4;
                W32(g + 7252, v5);
                W32(g + 7248, v3);
                return v1;
            }
            v8 = I32(g + 7248);
            v9 = v8 * 34 + v4;
            v4 = v4 + 1;
            v10 = g + v9 * 4 + 7264;
            if (I32(v10 + 4) != -1)
            {
                v6 = 1;
                W32(v10 + 4, -1);
            }
            W32(g + 7252, v4);
        }
        L_A0BAC:;
        v11 = I32(g + 11900);
        W32(g + 7244, I32(g + 7244) + 1);
        v12 = I32(g + v11 * 4 + 11880);
        if (v11 == 1)
        {
            v13 = I32(g + 7260) - 1;
            goto L_A0BF4;
        }
        if (v11 <= 1)
        {
            if (v11 != 0) goto L_A0BF0;
            v13 = I32(g + 7260) - 2;
            goto L_A0BF4;
        }
        if (v11 == 2)
        {
            v13 = I32(g + 7260) - 4;
            goto L_A0BF4;
        }
        if (v11 == 3)
        {
            v13 = I32(g + 7260) - 3;
            goto L_A0BF4;
        }
        L_A0BF0:;
        v13 = 0;
        L_A0BF4:;
        v14 = I32(g + 7256);
        W32(g + 11900, v11 + 1);
        W32(g + (v14 * 34 + v13) * 4 + 7268, -1);
        return v12;
    }

    public static int hand_count_tiles(int g, int a2)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0;
        v1 = 0;
        n1 = 13;
        v2 = g + a2 * 400 + 320;
        do
        {
            v3 = v2;
            v2 = v2 + 4;
            v1 = v1 + (-(U8(v3 + 3) ^ 255) < 0 ? 1 : 0);
            n1 = n1 - 1;
        } while (n1 != 0);
        return v1;
    }

    public static void discard_mark_called(int g, int a2)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0, v4 = 0;
        v1 = 0;
        n1 = 25;
        v2 = g + a2 * 400 + 480;
        goto L_A0D10;
        L_A0D08:;
        v1 = v1 + 1;
        n1 = n1 - 1;
        if (n1 == 0) goto L_A0D2C;
        L_A0D10:;
        v3 = v2;
        v2 = v2 + 4;
        if (I32(v3) != 255) goto L_A0D08;
        if (v1 == 0)
        {
            return;
        }
        L_A0D2C:;
        v4 = v1 + 39;
        if ((I32(g + (a2 * 100 + v4) * 4 + 320) & 128) != 0)
        {
            W32(g + (a2 * 100 + v4) * 4 + 320, 254);
            return;
        }
        W32(g + (a2 * 100 + v4) * 4 + 320, 255);
    }

    public static int rank_of_seat(int g, int a2, int a3)
    {
        int v1 = 0, v2 = 0, n1 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, n2 = 0, v11 = 0, v12 = 0;
        int v13 = 0, v14 = 0, v15 = 0, v16 = 0, n3 = 0;
        int sp = Enter(0);
        v1 = g + 392;
        v2 = 0;
        n1 = 4;
        v3 = 0;
        do
        {
            v4 = v3 + (sp + -32);
            v5 = I32(v1);
            v3 = v3 + 8;
            v1 = v1 + 400;
            W32(v4 + 4, v2);
            W32(v4, v5);
            v2 = v2 + 1;
            n1 = n1 - 1;
        } while (n1 != 0);
        v6 = 1;
        v7 = 1;
        v8 = 0;
        L_A0DBC:;
        v9 = v8 * 8;
        v10 = v6 * 8 + (sp + -32);
        n2 = 4 - v6;
        v11 = sp + -80 + v9;
        v12 = sp + -80 + v9 + 4;
        if (v6 + 1 > 4)
        {
            n2 = 1;
        }
        do
        {
            v13 = v10;
            v14 = I32(v11 + 48);
            v10 = v10 + 8;
            v15 = I32(v13);
            if (v14 < v15)
            {
                W32(v11 + 48, v15);
                W32(v13, v14);
                v16 = I32(v12 + 48);
                W32(v12 + 48, I32(v13 + 4));
                W32(v13 + 4, v16);
            }
            n2 = n2 - 1;
        } while (n2 != 0);
        n3 = 4 - v7;
        if (v7 > 3) goto L_A0F08;
        L_A0E40:;
        while (true)
        {
            v6 = v7 + 1;
            n3 = n3 - 1;
            if (n3 != 0)
            {
                if (v6 > 3) goto L_A0F00;
                v8 = v7;
                v7 = v6;
                goto L_A0DBC;
            }
            W32(sp + -80 + I32(sp + -28) * 8 + 48, 0);
            W32(sp + -80 + I32(sp + -20) * 8 + 48, 1);
            W32(sp + -80 + I32(sp + -12) * 8 + 48, 2);
            W32(sp + -80 + I32(sp + -4) * 8 + 48, 3);
            return Leave(0, a3 == I32(sp + -80 + a2 * 8 + 48) ? 1 : 0);
        L_A0F00:;
            v7 = v6;
        }
        L_A0F08:;
        n3 = 1;
        goto L_A0E40;
    }

    public static void ingame_state_swap(int g, int a2, int a3, int a4)
    {
        if (a3 != 0)
        {
            if (a3 != 1)
            {
                return;
            }
            W32(a2, I32(g + 14772));
            return;
        }
        W32(g + 14772, I32(a2));
        W32(a2, a4);
    }

    public static void hand_advance(int g)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, n1 = 0, cr1 = 0, v16 = 0;
        v1 = I32(g + 12008);
        v2 = I32(g + 392) + I32(g + 388);
        v3 = I32(g + 792) + I32(g + 788);
        v4 = I32(g + 1192) + I32(g + 1188);
        v5 = I32(g + 1592) + I32(g + 1588);
        W32(g + 256, 90);
        W32(g + 392, v2);
        W32(g + 264, v2);
        W32(g + 792, v3);
        W32(g + 268, v3);
        W32(g + 1192, v4);
        W32(g + 272, v4);
        W32(g + 1592, v5);
        W32(g + 276, v5);
        if (v1 != 0)
        {
            if (v2 < 0) goto L_A1084;
            if (v3 < 0) goto L_A1084;
            if (v4 < 0) goto L_A1084;
            if (v5 < 0) goto L_A1084;
        }
        v6 = I32(g + 12048);
        v7 = v6 ^ 2;
        v8 = ((v7 >> 31) - (v7 >> 31 ^ v7) >> 31 & -8) + 16;
        if (v6 == 1)
        {
            v8 = 4;
            v9 = I32(g + 248);
            if (4 <= v9) goto L_A1084;
            goto L_A1024;
        }
        v9 = I32(g + 248);
        if (v8 <= v9) goto L_A1084;
        L_A1024:;
        v10 = I32(g + 7812);
        if (v8 - 1 <= v10)
        {
            v11 = I32(g + 10856);
            if (v11 == -1) goto L_A107C;
            v12 = first_int(g + 296);
            if (I32(g + 12076) == 1)
            {
                if (v11 != v12) goto L_A1084;
                v13 = g;
                v14 = 0;
                v15 = 1;
                n1 = 4;
                do
                {
                    cr1 = Cmp(v11, v14);
                    v16 = v13;
                    v14 = v14 + 1;
                    v13 = v13 + 4;
                    if ((cr1 & 2) == 0)
                    {
                        if (I32(g + v11 * 4 + 264) <= I32(v16 + 264))
                        {
                            v15 = 0;
                        }
                    }
                    n1 = n1 - 1;
                } while (n1 != 0);
                if ((v15 & 0xFF) != 0) goto L_A1084;
            }
        }
        L_A1058:;
        return;
        L_A107C:;
        if (v9 == v10) goto L_A1058;
        L_A1084:;
        W32(g + 256, 5000);
    }

    public static void save_counts_clear(int a1)
    {
        W8(a1 + 20, 0);
        W32(a1, 0);
        W32(a1 + 4, 0);
        W32(a1 + 8, 0);
        W32(a1 + 12, 0);
        W32(a1 + 16, 0);
    }

    public static void rank_unset(int g)
    {
        W32(g + 40, 255);
    }

    public static int trial_next_kind(int g)
    {
        int v1 = 0, v2 = 0;
        v1 = 0;
        if (I32(g + 40) == 0)
        {
            v2 = I32(g + 14880);
            v1 = 3;
            if (v2 != 9)
            {
                if (v2 + 1 == 100) goto L_A119C;
                goto L_A1198;
            }
            v1 = 2;
            if (U8(g + 14900) == 0) goto L_A119C;
        L_A1198:;
            v1 = 1;
        }
        L_A119C:;
        return v1;
    }

    public static int trial_best_stage(int g)
    {
        int v1 = 0, v2 = 0;
        v1 = U8(g + 14828);
        v2 = 0;
        if ((uint)(v1 - 1 & 0xFF) <= 98U)
        {
            v2 = v1 & 0xFF;
        }
        return v2;
    }

    public static void trial_stage_next(int g, int a2)
    {
        int v1 = 0;
        if (a2 != 0)
        {
            if (U8(g + 14900) == 0) goto L_A11F4;
            W32(g + 14880, I32(g + 14880) + 1);
            return;
        }
        v1 = I32(g + 14880);
        if (v1 <= 98)
        {
            W32(g + 14880, v1 + 1);
        }
        L_A11F4:;
    }

    public static void rules_unpack_dora(int a1)
    {
        int v1 = 0, v2 = 0, v3 = 0;
        v1 = I32(a1 + 32);
        if (v1 == 0)
        {
            W32(a1 + 36, v1);
        }
        W32(a1 + 132, 0);
        v2 = a1 + 132;
        W32(a1 + 4, 0);
        v3 = I32(a1 + 264);
        W32(a1, 0);
        if (v3 != 2)
        {
            if (v3 == 3)
            {
                W32(v2, 1);
                W32(a1 + 52, I32(a1 + 136));
                return;
            }
            if (v3 != 0)
            {
                W32(a1 + 52, I32(a1 + 136));
                return;
            }
            W32(a1, 1);
            W32(v2, 1);
            W32(a1 + 4, 1);
            W32(a1 + 52, I32(a1 + 136));
            return;
        }
        W32(a1, 1);
        W32(a1 + 52, I32(a1 + 136));
    }

    public static void rules_pack_dora(int a1)
    {
        int v1 = 0, v2 = 0;
        v1 = I32(a1);
        if (v1 == 1)
        {
            v2 = I32(a1 + 132);
            if (v2 != 1)
            {
                if (v2 != 0) goto L_A12CC;
                W32(a1 + 264, 2);
                return;
            }
            W32(a1 + 264, 0);
            return;
        }
        if (v1 == 0)
        {
            if (I32(a1 + 132) != 1) goto L_A12CC;
            W32(a1 + 264, 3);
            return;
        }
        L_A12CC:;
        W32(a1 + 264, 1);
    }

    public static void rules_apply_menu(int g)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0;
        v1 = U8(g + 11941);
        if (v1 == 0) goto L_A149C;
        if (v1 == 1) goto L_A149C;
        L_A1344:;
        v2 = U8(g + 11942);
        if (v2 == 0) goto L_A1494;
        if (v2 == 1) goto L_A1494;
        L_A1358:;
        v3 = U8(g + 11943);
        if (v3 == 0) goto L_A148C;
        if (v3 == 1) goto L_A148C;
        L_A136C:;
        v4 = U8(g + 11944);
        if (v4 == 0) goto L_A1484;
        if (v4 == 1) goto L_A1484;
        L_A1380:;
        v5 = U8(g + 11945);
        if (v5 == 0) goto L_A147C;
        if (v5 == 1) goto L_A147C;
        L_A1394:;
        v6 = U8(g + 11946);
        if (v6 == 0) goto L_A1474;
        if (v6 == 1) goto L_A1474;
        L_A13A8:;
        v7 = U8(g + 11947);
        if (v7 == 0) goto L_A146C;
        if (v7 == 1) goto L_A146C;
        L_A13BC:;
        v8 = U8(g + 11948);
        if (v8 == 0) goto L_A1420;
        if (v8 == 1) goto L_A1420;
        v9 = U8(g + 11949);
        if (v9 == 0) goto L_A1430;
        L_A13DC:;
        if (v9 == 1)
        {
            W32(g + 12128, 2);
            goto L_A1434;
        }
        v10 = U8(g + 11950);
        if (v10 == 0) goto L_A1440;
        L_A13F0:;
        if (v10 == 1)
        {
            W32(g + 12088, 2);
            goto L_A1444;
        }
        rules_pack_dora(g + 11952);
        rules_unpack_dora(g + 11952);
        return;
        L_A1420:;
        W32(g + 12252, v8);
        v9 = U8(g + 11949);
        if (v9 != 0) goto L_A13DC;
        L_A1430:;
        W32(g + 12128, v9);
        L_A1434:;
        v10 = U8(g + 11950);
        if (v10 != 0) goto L_A13F0;
        L_A1440:;
        W32(g + 12088, v10);
        L_A1444:;
        rules_pack_dora(g + 11952);
        rules_unpack_dora(g + 11952);
        return;
        L_A146C:;
        W32(g + 12056, v7);
        goto L_A13BC;
        L_A1474:;
        W32(g + 12076, v6);
        goto L_A13A8;
        L_A147C:;
        W32(g + 12084, v5);
        goto L_A1394;
        L_A1484:;
        W32(g + 11952, v4);
        goto L_A1380;
        L_A148C:;
        W32(g + 11960, v3);
        goto L_A136C;
        L_A1494:;
        W32(g + 11968, v2);
        goto L_A1358;
        L_A149C:;
        W32(g + 12048, v1);
        goto L_A1344;
    }

    public static void rules_menu_defaults(int a1)
    {
        W8(a1 + 8, 1);
        W8(a1 + 9, 0);
        W8(a1, 0);
        W8(a1 + 1, 1);
        W8(a1 + 2, 1);
        W8(a1 + 3, 1);
        W8(a1 + 4, 1);
        W8(a1 + 5, 1);
        W8(a1 + 6, 1);
        W8(a1 + 7, 1);
    }

    public static void rules_trial_preset(int g, int a2)
    {
        if (a2 == 1)
        {
            W8(g + 11950, 0);
            W8(g + 11947, a2);
            W8(g + 11948, 1);
            W8(g + 11941, 0);
            W8(g + 11942, 0);
            W8(g + 11943, 0);
            W8(g + 11944, 0);
            W8(g + 11945, 0);
            W8(g + 11946, 0);
            W8(g + 11949, 0);
            goto L_A1528;
        }
        if (a2 == 2)
        {
            W8(g + 11950, 1);
            W8(g + 11941, 1);
            W8(g + 11942, 1);
            W8(g + 11943, 1);
            W8(g + 11944, 1);
            W8(g + 11945, 1);
            W8(g + 11946, 1);
            W8(g + 11947, 1);
            W8(g + 11948, 1);
            W8(g + 11949, 1);
            goto L_A1528;
        }
        if (a2 != 0) goto L_A1540;
        rules_menu_defaults(g + 11941);
        L_A1528:;
        rules_apply_menu(g);
        return;
        L_A1540:;
        goto L_A1540;
    }

    public static void config_clear(int a1)
    {
        W8(a1 + 4, 0);
        W8(a1, 0);
        W8(a1 + 1, 0);
        W8(a1 + 2, 0);
        W8(a1 + 3, 0);
    }

    public static void config_backup(int g)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0;
        v1 = U8(g + 14833);
        v2 = U8(g + 14834);
        v3 = U8(g + 14835);
        v4 = U8(g + 14836);
        W8(g + 11936, U8(g + 14832));
        W8(g + 11940, v4);
        W8(g + 11937, v1);
        W8(g + 11938, v2);
        W8(g + 11939, v3);
    }

    public static int config_changed(int g)
    {
        int v1 = 0, n1 = 0, v2 = 0;
        v1 = 0;
        n1 = 5;
        do
        {
            v2 = g + v1;
            v1 = v1 + 1;
            if (U8(v2 + 11936) != U8(v2 + 14832))
            {
                return 1;
            }
            n1 = n1 - 1;
        } while (n1 != 0);
        return 0;
    }

    public static void progress_clear(int a1)
    {
        W8(a1 + 3, 0);
        W8(a1, 0);
        W8(a1 + 1, 0);
        W8(a1 + 2, 0);
        config_clear(a1 + 4);
        rules_menu_defaults(a1 + 9);
        W32(a1 + 48, 0);
        W32(a1 + 36, 0);
        W32(a1 + 40, 0);
        W32(a1 + 44, 0);
    }

    public static void over50000_flag_set(int g)
    {
        int v1 = 0;
        v1 = I32(g + 392);
        W8(g + 14830, 0);
        if (v1 <= 0xC34F)
        {
            return;
        }
        W8(g + 14830, 1);
    }

    public static void over50000_flag_write(int g, int a2)
    {
        W8(g + 14830, a2);
    }

    public static void face_result_clear(int g)
    {
        W32(g + 212, 0);
        W32(g + 32, 0);
        W32(g + 92, 0);
        W32(g + 152, 0);
    }

    public static void face_result_clear_one(int a1, int a2)
    {
        W32(a1 + a2 * 60 + 32, 0);
    }

    public static void face_result_set(int g, int a2, int a3)
    {
        W32(g + a2 * 60 + 32, a3);
    }

    public static void face_result_update(int g, int a2, int a3, int a4)
    {
        int v1 = 0, v2 = 0, cr1 = 0, v3 = 0, cr2 = 0, v4 = 0, cr3 = 0;
        if (a4 != 1)
        {
            if (a4 == 2)
            {
                v3 = 0;
                do
                {
                    cr2 = Cmp(a3, v3);
                    if (a2 != v3)
                    {
                        v4 = v3;
                        if ((cr2 & 2) == 0)
                        {
                            face_result_set(g, v4, 0);
                        }
                    }
                    cr3 = Cmp(v3, 3);
                    v3 = v3 + 1;
                } while ((cr3 & 2) == 0);
                face_result_set(g, a2, 1);
                face_result_set(g, a3, 2);
                return;
            }
            return;
        }
        v1 = 0;
        do
        {
            v2 = v1;
            if (a2 != v1)
            {
                face_result_set(g, v2, 2);
            }
            cr1 = Cmp(v1, 3);
            v1 = v1 + 1;
        } while ((cr1 & 2) == 0);
        face_result_set(g, a2, 1);
    }

    public static void reaction_flags_clear_all(int a1)
    {
        int n1 = 0, v1 = 0, v2 = 0;
        n1 = 4;
        v1 = 0;
        W32(a1 + 192, 0);
        W32(a1 + 184, 255);
        W32(a1 + 188, 0);
        W32(a1 + 172, 0);
        W32(a1 + 176, 0);
        W32(a1 + 180, 0);
        do
        {
            v2 = a1 + v1;
            v1 = v1 + 8;
            W32(v2 + 132, 0);
            W32(v2 + 128, 0);
            n1 = n1 - 1;
        } while (n1 != 0);
    }

    public static void reaction_flags_shift(int a1)
    {
        W32(a1 + 188, I32(a1 + 176));
        W32(a1 + 184, 255);
        W32(a1 + 180, 0);
        W32(a1 + 172, 0);
        W32(a1 + 176, 0);
    }

    public static void reaction_flags_reset(int a1)
    {
        W32(a1 + 180, 0);
        W32(a1 + 184, 255);
        W32(a1 + 188, 0);
        W32(a1 + 172, 0);
        W32(a1 + 176, 0);
    }

    public static void reaction_target_clear(int a1)
    {
        W32(a1 + 168, -1);
    }

    public static void reaction_flags_record(int g, int a2, int a3, int a4)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, n1 = 0, v9 = 0, v10 = 0, v11 = 0, n2 = 0, cr1 = 0;
        int v12 = 0, v13 = 0, v14 = 0, n3 = 0, v15 = 0, v16 = 0, cr2 = 0, v17 = 0, v18 = 0, v19 = 0, cr3 = 0, v20 = 0, v21 = 0, v22 = 0;
        int v23 = 0, v24 = 0, n4 = 0, v25 = 0, v26 = 0, v27 = 0, n5 = 0, v28 = 0, v29 = 0, cr4 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0;
        if (U8(g + 14833) != 1)
        {
            if (a4 == 1) goto L_A19AC;
            if (a4 <= 1)
            {
                if (a4 != 0) goto L_A1968;
                if (I32(g + 7244) > 23) goto L_A19BC;
                W32(g + 14648, 1);
                goto L_A1968;
            }
            if (a4 == 2) goto L_A1B94;
            if (a4 == 3) goto L_A19F0;
        }
        L_A1968:;
        return;
        L_A19AC:;
        v1 = I32(g + 7244);
        W32(g + 14632, a2);
        if (v1 <= 23)
        {
            W32(g + 14648, a4);
            goto L_A1968;
        }
        L_A19BC:;
        W32(g + 14648, 2);
        goto L_A1968;
        L_A19F0:;
        if (I32(g + a2 * 20 + 14524) != 0) goto L_A1968;
        if ((uint)(I32(g + 14640) - 2) <= 2U) goto L_A1968;
        v2 = g + 7040;
        v3 = 0;
        v4 = g + 13968;
        v5 = g + 12416;
        v6 = 0;
        L_A1A44:;
        if (a2 == v3) goto L_A1B74;
        if (I32(v2) == 0) goto L_A1B74;
        v7 = 40;
        v8 = g + v6 + 480;
        n1 = 24;
        do
        {
            v9 = v8;
            v8 = v8 + 4;
            v10 = I32(v9);
            if (v10 == 255) goto L_A1C34;
            if (v10 > 127) goto L_A1C34;
            v7 = v7 + 1;
            n1 = n1 - 1;
        } while (n1 != 0);
        L_A1A90:;
        v11 = v5 + 12;
        n2 = 96;
        goto L_A1AB4;
        L_A1AA0:;
        if ((cr1 & 4) != 0)
        {
            v12 = v12 - 128;
        }
        if (v12 == a3) goto L_A1B74;
        n2 = n2 - 1;
        if (n2 == 0) goto L_A1ACC;
        L_A1AB4:;
        v13 = v11;
        v11 = v11 + 4;
        v12 = I32(v13);
        cr1 = Cmp(v12, 127);
        if (v12 != 255) goto L_A1AA0;
        L_A1ACC:;
        v14 = v4 + 12;
        n3 = 16;
        do
        {
            v15 = v14;
            v14 = v14 + 4;
            v16 = U8(v15 + 3);
            cr2 = Cmp(v16, 127);
            if (v16 != 255)
            {
                if ((cr2 & 4) != 0)
                {
                    v16 = v16 - 128;
                }
                if (v16 == a3) goto L_A1B74;
            }
            n3 = n3 - 1;
        } while (n3 != 0);
        if (I32(g + 11960) != 0)
        {
            if (I32(v2 + 4) != 0)
            {
                v31 = tile_matches_mask(g, a3, 0x7FFFFFF);
                if ((v31 & 0xFF) != 0) goto L_A1C9C;
                v32 = count_visible_of_tile(g, a2, a3);
                if (v32 > 1) goto L_A1B74;
                W32(g + 14640, 10);
                goto L_A1968;
            }
        }
        v17 = tile_matches_mask(g, a3, 0x1F0F87C);
        if ((v17 & 0xFF) != 0) goto L_A1C9C;
        v18 = tile_matches_mask(g, a3, 0x18000000);
        if ((v18 & 0xFF) == 0) goto L_A1C80;
        v19 = tile_matches_mask(g, a3, 0x20000000);
        if ((v19 & 0xFF) != 0)
        {
            v33 = count_visible_of_tile(g, a2, a3);
            if (v33 > 2) goto L_A1B74;
            W32(g + 14640, 10);
            goto L_A1968;
        }
        L_A1B74:;
        cr3 = Cmp(v3, 3);
        v6 = v6 + 400;
        v5 = v5 + 384;
        v4 = v4 + 64;
        v2 = v2 + 48;
        v3 = v3 + 1;
        if ((cr3 & 2) == 0) goto L_A1A44;
        goto L_A1968;
        L_A1B94:;
        if ((uint)(a3 - 27) <= 3U)
        {
            v20 = g + a2 * 8 + 14592;
            v21 = I32(v20 + 4) + 1;
            W32(v20 + 4, v21);
            if (v21 > 2) goto L_A1BF4;
        }
        if ((uint)(a3 - 31) > 2U) goto L_A1C00;
        v22 = g + a2 * 8 + 14596;
        v23 = I32(v22 + 4) + 1;
        W32(v22 + 4, v23);
        if (v23 <= 1) goto L_A1C00;
        L_A1BF4:;
        W32(g + 14644, 3);
        goto L_A1968;
        L_A1C00:;
        v24 = 0;
        n4 = 5;
        do
        {
            v25 = v24 + g;
            v24 = v24 + 4;
            v26 = I32(v25 + 6720);
            if (v26 != 255)
            {
                if (a3 == v26) goto L_A1BF4;
            }
            n4 = n4 - 1;
        } while (n4 != 0);
        goto L_A1968;
        L_A1C34:;
        if (v7 <= 40) goto L_A1A90;
        v27 = g + v6 + 480;
        n5 = v7 - 40;
        do
        {
            v28 = v27;
            v27 = v27 + 4;
            v29 = I32(v28);
            cr4 = Cmp(v29, 127);
            if (v29 != 255)
            {
                if ((cr4 & 4) != 0)
                {
                    v29 = v29 - 128;
                }
                if (v29 == a3) goto L_A1B74;
            }
            n5 = n5 - 1;
        } while (n5 != 0);
        goto L_A1A90;
        L_A1C80:;
        v30 = tile_matches_mask(g, a3, 0x20000000);
        if ((v30 & 0xFF) == 0) goto L_A1B74;
        L_A1C9C:;
        W32(g + 14640, 10);
        goto L_A1968;
    }

    public static void seat_has_character(int a1, int a2)
    {
        int v1 = 0, n1 = 0, v2 = 0, cr1 = 0;
        v1 = 0;
        n1 = 4;
        do
        {
            v2 = I32(a1);
            cr1 = Cmp(v1, 3);
            a1 = a1 + 60;
            v1 = v1 + 1;
            if (v2 == a2)
            {
                return;
            }
            if ((cr1 & 2) != 0) goto L_A1D34;
            n1 = n1 - 1;
        } while (n1 != 0);
        L_A1D34:;
    }

    public static int meld_count(int g, int a2)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0;
        v1 = 0;
        n1 = 4;
        v2 = g + a2 * 400 + 400;
        do
        {
            v3 = v2;
            v2 = v2 + 20;
            if (I32(v3) == 255) goto L_A1D80;
            v1 = v1 + 1;
            n1 = n1 - 1;
        } while (n1 != 0);
        L_A1D80:;
        return v1;
    }

    public static int other_riichi_exists(int g, int a2)
    {
        int v1 = 0, v2 = 0, n1 = 0, cr1 = 0;
        v1 = g + 7040;
        v2 = 0;
        n1 = 4;
        do
        {
            cr1 = Cmp(a2, v2);
            v2 = v2 + 1;
            if ((cr1 & 2) == 0)
            {
                if (I32(v1) == 1)
                {
                    return 1;
                }
            }
            v1 = v1 + 48;
            n1 = n1 - 1;
        } while (n1 != 0);
        return 0;
    }

    public static void deal_rigged_wall(int a1, int a2, int a3, int a4, int a5)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, n2 = 0, v10 = 0, v11 = 0, v12 = 0;
        int v13 = 0, v14 = 0, v15 = 0, v16 = 0, n3 = 0, cr1 = 0, n4 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, n5 = 0;
        int v23 = 0, v24 = 0, n6 = 0, cr2 = 0, v25 = 0, n7 = 0, v26 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0;
        int v34 = 0;
        int sp = Enter(608);
        memcpy(sp + 300, 0x24DB20, 224);
        v1 = 0;
        n1 = 21;
        do
        {
            v2 = v1 + (sp + 216);
            v1 = v1 + 4;
            W32(v2, -1);
            n1 = n1 - 1;
        } while (n1 != 0);
        v3 = seat_wind_index(a1, a4);
        if ((uint)a2 > 4U) goto L_A1EB0;
        switch (a2)
        {
            case 0:
                goto L_A1EEC;
            case 1:
                W32(sp + 216, 27);
                W32(sp + 220, 28);
                v6 = 4;
                W32(sp + 224, 29);
                W32(sp + 228, 30);
                goto L_A1F00;
            case 2:
                W32(sp + 216, 1);
                W32(sp + 220, 2);
                W32(sp + 224, 3);
                W32(sp + 228, 4);
                W32(sp + 232, 5);
                W32(sp + 236, 6);
                W32(sp + 240, 7);
                W32(sp + 244, 10);
                W32(sp + 248, 11);
                W32(sp + 252, 12);
                W32(sp + 256, 13);
                W32(sp + 260, 14);
                W32(sp + 264, 15);
                W32(sp + 268, 16);
                W32(sp + 272, 19);
                W32(sp + 276, 20);
                W32(sp + 280, 21);
                W32(sp + 284, 22);
                W32(sp + 288, 23);
                v6 = 21;
                W32(sp + 292, 24);
                W32(sp + 296, 25);
                goto L_A1F00;
            case 3:
                W32(sp + 216, 31);
                v6 = 3;
                W32(sp + 220, 32);
                W32(sp + 224, 33);
                goto L_A1F00;
            case 4:
                W32(sp + 216, 18);
                W32(sp + 220, 19);
                W32(sp + 224, 20);
                W32(sp + 228, 21);
                W32(sp + 232, 22);
                W32(sp + 236, 23);
                W32(sp + 240, 24);
                v6 = 9;
                W32(sp + 244, 25);
                W32(sp + 248, 26);
                goto L_A1F00;
        }
        Leave(608); return;
        L_A1EA4:;
        v4 = a5;
        L_A1EA8:;
        if (v4 != 0) goto L_A21FC;
        L_A1EB0:;
        L_A1EB4:;
        Leave(608);
        return;
        L_A1EEC:;
        v5 = dora_from_indicator(I32(a1 + 11840));
        v6 = 1;
        W32(sp + 216, v5);
        L_A1F00:;
        v7 = a1 + 11352;
        v8 = 0;
        if (a3 == 0) goto L_A2058;
        if (a3 != 1) goto L_A1EB0;
        v9 = 0;
        n2 = 13;
        do
        {
            v10 = v9 + (sp + 164);
            v11 = v9 + (sp + 112);
            v9 = v9 + 4;
            W32(v10, -1);
            W32(v11, -1);
            n2 = n2 - 1;
        } while (n2 != 0);
        v12 = 0;
        v13 = 0;
        v4 = 0;
        v14 = v3 * 2;
        v15 = v3 * 16;
        while (true)
        {
            if (v12 < v6)
            {
                do
                {
                    if (I32(a1 + I32(sp + 112 + (v15 - v14 + v13) * 4 + 188) * 4 + 11352) == I32(sp + 112 + v12 * 4 + 104)) goto L_A1FF4;
                    v12 = v12 + 1;
                } while (v12 < v6);
            }
            v16 = v4 * 4;
            v4 = v4 + 1;
            W32(sp + v16 + 112, I32(sp + 112 + (v15 - v14 + v13) * 4 + 188));
            if (a5 == v4) goto L_A1EA4;
        L_A1FF4:;
            v13 = v13 + 1;
            if (v13 > 12) goto L_A1EA8;
            v12 = 0;
        }
        L_A2008:;
        if (v6 > 0)
        {
            n3 = v6;
            do
            {
                n3 = n3 - 1;
            } while (n3 != 0);
        }
        L_A2048:;
        cr1 = Cmp(v8, 135);
        v7 = v7 + 4;
        v8 = v8 + 1;
        if ((cr1 & 2) != 0) goto L_A1EB4;
        L_A2058:;
        if (I32(v7) == 255) goto L_A2048;
        if (v8 > 131) goto L_A2048;
        if (v8 > 121) goto L_A2048;
        if (I32(a1 + 11896) > v8) goto L_A2048;
        n4 = 13;
        v17 = v3 * 56 + (sp + 300);
        do
        {
            if (I32(v17) == v8) goto L_A2048;
            v17 = v17 + 4;
            n4 = n4 - 1;
        } while (n4 != 0);
        goto L_A2008;
        L_A21FC:;
        v18 = a1 + 11352;
        v19 = I32(sp + 216);
        v20 = 0;
        v21 = 0;
        L_A2214:;
        v22 = v3 * 56 + (sp + 300);
        n5 = 13;
        do
        {
            if (I32(v22) == v20) goto L_A2280;
            v22 = v22 + 4;
            n5 = n5 - 1;
        } while (n5 != 0);
        if (v6 > 0)
        {
            v23 = I32(v18);
            v24 = 0;
            n6 = v6;
            if (v23 != v19) goto L_A2278;
            goto L_A2324;
        L_A2260:;
            if (I32(v24 * 4 + (sp + 216)) == v23) goto L_A2324;
        L_A2278:;
            v24 = v24 + 1;
            n6 = n6 - 1;
            if (n6 != 0) goto L_A2260;
        }
        L_A2280:;
        cr2 = Cmp(v20, 121);
        v18 = v18 + 4;
        v20 = v20 + 1;
        if ((cr2 & 2) == 0) goto L_A2214;
        L_A2290:;
        if (v21 == 0) goto L_A1EB0;
        if (a5 <= 0) goto L_A1EB0;
        v25 = 0;
        n7 = a5;
        do
        {
            v26 = I32(v25 + (sp + 164));
            if (v26 != -1)
            {
                v27 = I32(v25 + (sp + 112));
                if (v27 != -1)
                {
                    v28 = a1 + v27 * 4 + 11344;
                    v29 = a1 + v26 * 4 + 11344;
                    v30 = I32(v28 + 8);
                    v31 = I32(v29 + 8);
                    if (v30 != v31)
                    {
                        v32 = v30 ^ v31;
                        v33 = v31 ^ v32;
                        W32(v29 + 8, v33);
                        W32(v28 + 8, v32 ^ v33);
                    }
                }
            }
            v25 = v25 + 4;
            n7 = n7 - 1;
        } while (n7 != 0);
        goto L_A1EB0;
        L_A2324:;
        v34 = v21 * 4;
        v21 = v21 + 1;
        W32(sp + 112 + v34 + 52, v20);
        if (a5 != v21) goto L_A2280;
        goto L_A2290;
    }

    public static void voice_queue_clear(int g)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0, n2 = 0, v4 = 0;
        v1 = 0;
        n1 = 8;
        do
        {
            v2 = g + v1;
            v1 = v1 + 4;
            W32(v2 + 14728, -1);
            n1 = n1 - 1;
        } while (n1 != 0);
        v3 = 0;
        n2 = 16;
        do
        {
            v4 = v3 + g;
            v3 = v3 + 4;
            W32(v4 + 14664, -1);
            n2 = n2 - 1;
        } while (n2 != 0);
        W32(g + 14768, 0);
        W32(g + 14764, 10);
        W32(g + 14760, 0);
    }

    public static void win_type_set(int g, int a2)
    {
        W32(g + 11924, a2);
    }

    public static void melds_parse(int g, int a2, int a3)
    {
        int n1 = 0, v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, n2 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0;
        int cr1 = 0;
        n1 = 4;
        v1 = a3 + 88;
        v2 = 0;
        W8(a3, 0);
        W8(a3 + 20, 0);
        W32(a3 + 104, 0);
        W32(a3 + 4, 0);
        W32(a3 + 8, 0);
        W32(a3 + 12, 0);
        W32(a3 + 16, 0);
        do
        {
            v3 = a3 + v2;
            W32(v1, 0);
            v1 = v1 + 4;
            v2 = v2 + 16;
            W32(v3 + 36, 255);
            W32(v3 + 24, 255);
            W32(v3 + 28, 255);
            W32(v3 + 32, 255);
            n1 = n1 - 1;
        } while (n1 != 0);
        v4 = I32(a3 + 104);
        v5 = v4 * 4 + 80;
        n2 = 20;
        v6 = 20;
        v7 = g + a2 * 400 + 400;
        goto L_A24B0;
        L_A245C:;
        v8 = (short)(v9 % 16);
        W32(a3 + v5 + 8, v8);
        if (v8 == 1)
        {
            W32(a3 + 8, I32(a3 + 8) + 1);
            goto L_A2498;
        }
        if (v8 <= 1)
        {
            if (v8 != 0) goto L_A2498;
            W32(a3 + 4, I32(a3 + 4) + 1);
            goto L_A2498;
        }
        if (v8 == 2)
        {
            W32(a3 + 12, I32(a3 + 12) + 1);
            goto L_A2498;
        }
        if (v8 == 3)
        {
            W32(a3 + 16, I32(a3 + 16) + 1);
        }
        L_A2498:;
        v4 = v4 + 1;
        v5 = v5 + 4;
        W32(a3 + 104, v4);
        L_A24A4:;
        v6 = v6 + 1;
        v7 = v7 + 4;
        n2 = n2 - 1;
        if (n2 == 0) goto L_A2520;
        L_A24B0:;
        do
        {
            v9 = I32(v7);
            if (v9 == 255) goto L_A24A4;
            v10 = v6 / 5;
            v11 = v6 - v10 * 5;
            if (v11 == 0) goto L_A245C;
            v12 = v9 & 0xFF;
            if (v12 > 127)
            {
                v12 = v12 - 128;
            }
            v6 = v6 + 1;
            v7 = v7 + 4;
            W32(a3 + (v4 * 4 + v11) * 4 + 4, (short)v12);
            n2 = n2 - 1;
        } while (n2 != 0);
        L_A2520:;
        if (v4 == 0)
        {
            W8(a3 + 20, 1);
            return;
        }
        cr1 = Cmp(v4, I32(a3 + 16));
        W8(a3, 1);
        if ((cr1 & 2) != 0)
        {
            W8(a3 + 20, 1);
            return;
        }
        W8(a3 + 20, 0);
    }

    public static int sequence_possible(int a1, int a2, int a3)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, cr1 = 0;
        if (a3 != 0)
        {
            v1 = 18;
            if (a2 > 17) goto L_A25C4;
            v1 = 9;
            if (a2 > 8) goto L_A25C4;
            v1 = 0;
            goto L_A25C4;
        }
        v1 = 8;
        if (a2 > 8)
        {
            v1 = 17;
            if (a2 <= 17) goto L_A25C4;
            v1 = 26;
        }
        L_A25C4:;
        v2 = a1 + a2 * 4;
        v3 = 0;
        if (v2 != 0) goto L_A2608;
        v3 = 0;
        goto L_A261C;
        L_A25E0:;
        if (a3 == 0) goto L_A261C;
        L_A25E4:;
        if (I32(v4) == 0) goto L_A261C;
        v3 = v3 + 1;
        if (a3 != 0)
        {
            v2 = v2 - 4;
            a2 = a2 - 1;
            goto L_A2600;
        }
        v2 = v2 + 4;
        a2 = a2 + 1;
        L_A2600:;
        if (v2 == 0) goto L_A261C;
        L_A2608:;
        cr1 = Cmp(v1, a2);
        v4 = v2;
        if (v1 < a2) goto L_A25E0;
        if ((cr1 & 4) == 0) goto L_A25E4;
        if (a3 != 1) goto L_A25E4;
        L_A261C:;
        return v3;
    }

    public static void win_result_clear(int a1)
    {
        int n1 = 0, v1 = 0, v2 = 0, v3 = 0, n2 = 0, v4 = 0, v5 = 0;
        n1 = 7;
        v1 = a1 + 92;
        v2 = 0;
        W32(a1, 255);
        W32(a1 + 4, 0);
        do
        {
            v3 = v2 + a1;
            W8(v1, 0);
            v2 = v2 + 12;
            v1 = v1 + 1;
            W32(v3 + 8, 255);
            W32(v3 + 16, 255);
            W32(v3 + 12, 255);
            n1 = n1 - 1;
        } while (n1 != 0);
        n2 = 70;
        v4 = 0;
        W32(a1 + 124, 1);
        W32(a1 + 120, 255);
        W8(a1 + 128, 0);
        W32(a1 + 100, 0);
        W32(a1 + 104, 0);
        W32(a1 + 108, 0);
        W32(a1 + 112, 0);
        W32(a1 + 116, 0);
        do
        {
            v5 = a1 + v4;
            v4 = v4 + 4;
            W32(v5 + 412, 0);
            W32(v5 + 132, 0);
            n2 = n2 - 1;
        } while (n2 != 0);
        W32(a1 + 748, 0);
        W32(a1 + 692, 0);
        W32(a1 + 696, 0);
        W32(a1 + 700, 0);
        W32(a1 + 704, 0);
        W32(a1 + 708, 0);
        W32(a1 + 712, 0);
        W32(a1 + 724, 0);
        W32(a1 + 720, 0);
        W32(a1 + 716, 0);
        W32(a1 + 728, 0);
        W32(a1 + 732, 0);
        W32(a1 + 736, 0);
        W32(a1 + 740, 0);
        W32(a1 + 744, 0);
    }

    public static void get_label_ptr()
    {
    }

    public static void hand_start(int g)
    {
        int n1 = 0, v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, n2 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0;
        int v13 = 0, cr1 = 0, v14 = 0, v15 = 0, n3 = 0, v16 = 0, v17 = 0, v18 = 0, n4 = 0, v19 = 0, v20 = 0, cr2 = 0, v21 = 0, v22 = 0;
        int v24 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, cr3 = 0, v32 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0;
        int v38 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0, v51 = 0, v52 = 0;
        int v53 = 0, v54 = 0, v55 = 0, n5 = 0, v56 = 0, v57 = 0, n6 = 0, v58 = 0, cr4 = 0;
        long v23 = 0, v33 = 0, v43 = 0;
        n1 = 4;
        v1 = 0;
        v2 = g + 7040;
        v3 = g + 7048;
        do
        {
            W32(v2, 0);
            W32(v2 + 4, 0);
            W32(v3, 0);
            W32(v3 + 4, 0);
            W32(v3 + 8, 0);
            W32(v2 + 32, 0);
            W32(v2 + 36, 0);
            W32(v2 - 4, 1);
            W8(g + v1 + 11916, 0);
            v1 = v1 + 1;
            v2 = v2 + 48;
            v3 = v3 + 48;
            n1 = n1 - 1;
        } while (n1 != 0);
        v4 = I32(g + 12020);
        W32(g + 12400, 0);
        W32(g + 12408, 0);
        W32(g + 12404, 0);
        if (v4 != 0)
        {
            v5 = I32(g + 12028);
            v6 = I32(g + 12032);
            W32(g + 12400, I32(g + 12024));
            W32(g + 12404, v5);
            W32(g + 12408, v6);
        }
        v7 = 0;
        n2 = 10;
        do
        {
            v8 = v7 + g;
            v7 = v7 + 4;
            W32(v8 + 6720, 255);
            n2 = n2 - 1;
        } while (n2 != 0);
        v9 = 0;
        do
        {
            v10 = 0;
            v11 = v9 * 100;
            goto L_A2878;
        L_A2854:;
            v12 = v11 + v10;
            v10 = v10 + 1;
            W32(g + v12 * 4 + 320, 0);
            if (v10 > 99) goto L_A28AC;
        L_A2878:;
            do
            {
                if (v10 > 65) goto L_A2854;
                if (v10 == 18)
                {
                    v10 = 19;
                }
                v13 = v11 + v10;
                v10 = v10 + 1;
                W32(g + v13 * 4 + 320, 255);
            } while (v10 <= 99);
        L_A28AC:;
            cr1 = Cmp(v9, 7);
            v9 = v9 + 1;
        } while ((cr1 & 2) == 0);
        if (I32(g + 12016) != 0)
        {
            v15 = I32(g + 7224);
            goto L_A28D8;
        }
        v14 = I32(g + 7224);
        v15 = (int)((uint)((v14 >> 31) - (v14 >> 31 ^ v14)) >> 30) & 2;
        L_A28D8:;
        W32(g + 10848, v15);
        n3 = 34;
        v16 = 0;
        W32(g + 7244, 0);
        W32(g + 11208, 255);
        do
        {
            v17 = v16 + g;
            v16 = v16 + 4;
            W32(v17 + 6896, 0);
            n3 = n3 - 1;
        } while (n3 != 0);
        W32(g + 7264, -1);
        W32(g + 11908, 0);
        W32(g + 11912, 0);
        W32(g + 11920, 0);
        W32(g + 11928, 0);
        reaction_flags_clear_all(g + 14468);
        dora_clear(g);
        v18 = 0;
        W32(g + 11900, 0);
        W32(g + 7248, 0);
        W32(g + 7252, 0);
        W32(g + 7256, 0);
        W32(g + 7260, 0);
        W32(g + 11896, 0);
        do
        {
            n4 = 34;
            v19 = v18 * 136 + g + 7268;
            do
            {
                v20 = v19;
                v19 = v19 + 4;
                W32(v20, 255);
                n4 = n4 - 1;
            } while (n4 != 0);
            cr2 = Cmp(v18, 3);
            v18 = v18 + 1;
        } while ((cr2 & 2) == 0);
        v21 = 0;
        v22 = 0;
        L_A299C:;
        v23 = 4;
        W32(v22 + g + 11216, 0);
        v24 = v22 * 4 + g + 11352;
        v25 = v21 / 9;
        v26 = v21 - v25 * 9;
        L_A29E0:;
        v27 = I32(g + 12020);
        if (v27 == 0) goto L_A2C68;
        if (v21 > 26) goto L_A2C68;
        if ((uint)v27 <= 12U)
        {
            switch (v27)
            {
                case 0:
                    goto L_A2A60;
                case 1:
                    goto L_A2C60;
                case 2:
                    if (v26 == 4) goto L_A2A60;
                    v30 = v21;
                    goto L_A2A94;
                case 3:
                    if (v26 == 6) goto L_A2A60;
                    v30 = v21;
                    goto L_A2A94;
                case 4: case 5: case 6: case 7: case 8: case 9: case 10: case 11: case 12:
                    goto L_A2A54;
            }
            return;
        L_A2A54:;
            if (v27 - 4 != v26) goto L_A2C68;
        }
        L_A2A60:;
        v28 = g + 12408;
        if (v21 > 8)
        {
            v28 = g + 12400;
            if (v21 > 17)
            {
                v28 = g + 12404;
            }
        }
        v29 = I32(v28);
        if (v29 <= 0) goto L_A2C68;
        v30 = v21 | 256;
        W32(v28, v29 - 1);
        L_A2A94:;
        v31 = v24;
        v23 = v23 + -1;
        v24 = v24 + 4;
        W32(v31, v30);
        if (v23 != 0) goto L_A29E0;
        cr3 = Cmp(v21, 33);
        v22 = v22 + 4;
        v21 = v21 + 1;
        if ((cr3 & 2) == 0) goto L_A299C;
        v32 = g + 11352;
        v33 = 0;
        v34 = v32;
        do
        {
            v35 = rng_next(g);
            v36 = 136 - (int)v33;
            v37 = I32(v34);
            v38 = g + (v35 - DivU(v35, v36) * v36 + (int)v33) * 4 + 11344;
            v39 = I32(v38 + 8);
            if (v37 != v39)
            {
                v40 = v37 ^ v39;
                v41 = v39 ^ v40;
                W32(v38 + 8, v41);
                W32(v34, v40 ^ v41);
            }
            v33 = v33 + 1;
            v34 = v34 + 4;
        } while (v33 != 135);
        v42 = v32;
        v43 = 0;
        do
        {
            v44 = rng_next(g);
            v45 = 136 - (int)v43;
            v46 = I32(v42);
            v47 = g + (v44 - DivU(v44, v45) * v45 + (int)v43) * 4 + 11344;
            v48 = I32(v47 + 8);
            if (v46 != v48)
            {
                v49 = v46 ^ v48;
                v50 = v48 ^ v49;
                W32(v47 + 8, v50);
                W32(v42, v49 ^ v50);
            }
            v43 = v43 + 1;
            v42 = v42 + 4;
        } while (v43 != 135);
        v51 = g + 13964;
        v52 = 0;
        v53 = g + 13968;
        v54 = g + 12416;
        do
        {
            v55 = v54 + 12;
            n5 = 96;
            W32(v51, 0);
            do
            {
                v56 = v55;
                v55 = v55 + 4;
                W32(v56, 255);
                n5 = n5 - 1;
            } while (n5 != 0);
            v57 = v53 + 12;
            n6 = 16;
            do
            {
                v58 = v57;
                v57 = v57 + 4;
                W32(v58, 255);
                n6 = n6 - 1;
            } while (n6 != 0);
            v54 = v54 + 384;
            passed_tile_clear(g, v52);
            cr4 = Cmp(v52, 3);
            v53 = v53 + 64;
            v51 = v51 + 4;
            v52 = v52 + 1;
        } while ((cr4 & 2) == 0);
        W32(g + 10856, -1);
        kandora_pending_clear(g + 14444);
        riichi_pending_clear(g + 14460);
        face_result_clear(g);
        return;
        L_A2C60:;
        if (v26 == 2) goto L_A2A60;
        L_A2C68:;
        v30 = v21;
        goto L_A2A94;
    }

    public static void score_fu(int g, int a2, int a3, int a4)
    {
        int v1 = 0, v2 = 0, n1 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, cr1 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0;
        int v13 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0;
        int v27 = 0, v28 = 0, cr2 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, n2 = 0;
        int v39 = 0, v40 = 0, v41 = 0, v42 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, cr3 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0, v51 = 0;
        int v52 = 0, v53 = 0, v54 = 0, v55 = 0, v56 = 0, v57 = 0, v58 = 0, v59 = 0;
        int sp = Enter(336);
        v1 = g + 7224;
        v2 = 0;
        n1 = 4;
        if (I32(a3 + 112) == 1)
        {
            W32(a3 + 108, 255);
            Leave(336);
            return;
        }
        do
        {
            v3 = I32(v1);
            v1 = v1 + 4;
            if (v3 == a2)
            {
                v4 = v2 + 27;
                goto L_A2D1C;
            }
            v2 = v2 + 1;
            n1 = n1 - 1;
        } while (n1 != 0);
        v4 = 0;
        L_A2D1C:;
        v5 = I32(g + 7812);
        melds_parse(g, a2, sp + 136);
        v6 = I32(g + 11924);
        if (v6 == 1) goto L_A3264;
        v7 = 255;
        if (v6 == 2)
        {
            v50 = I32(g + 11208);
            v7 = v50 % 256;
            if (v7 <= 127) goto L_A2D4C;
            v7 = v7 - 128;
        }
        L_A2D4C:;
        cr1 = Cmp(a4, -1);
        v8 = 0;
        W32(sp + 128, 0);
        W32(sp + 132, 0);
        if (a4 == -1) goto L_A32B0;
        L_A2D84:;
        v9 = a3;
        v10 = a4 * 12;
        v11 = 0;
        if (I32(a3 + v10 + 8) == v7) goto L_A3398;
        v11 = 1;
        if (I32(v9 + v10 + 12) == v7) goto L_A3398;
        v12 = 0;
        if (I32(v9 + v10 + 16) == v7) goto L_A3394;
        L_A2DE4:;
        W32(a3 + 716, 0);
        v13 = I32(g + 11924);
        v14 = 20;
        v15 = 0;
        if (v13 == 1)
        {
            W32(a3 + 716, v13);
            v15 = 2;
            if (I32(g + 12064) != 1) goto L_A2E10;
            if (I32(g + 10940) == 0) goto L_A2E10;
            if (I32(g + 10944) == 0) goto L_A2E10;
            W32(a3 + 716, 0);
            v15 = 0;
            goto L_A2E10;
        }
        if (v13 == 2)
        {
            if (U8(sp + 156) == 0) goto L_A2E10;
            W32(a3 + 716, v13);
            v15 = 10;
        }
        L_A2E10:;
        v16 = 0;
        W32(a3 + 720, 0);
        if (I32(v9 + (a4 * 3 + v12) * 4 + 8) > 26) goto L_A2EC4;
        v17 = a4 * 12;
        v18 = I32(v9 + v17 + 8);
        if (I32(v9 + v17 + 12) == v18) goto L_A2EC4;
        v19 = v18 / 9;
        v20 = v18 - v19 * 9;
        if (v20 != 0) goto L_A3338;
        if (v12 == 2) goto L_A3348;
        L_A2EA8:;
        if (v12 == 1)
        {
            W32(a3 + 720, 2);
            v16 = 2;
            goto L_A2ED4;
        }
        L_A2EC4:;
        if (I32(g + 10944) == 0)
        {
            if ((cr1 & 2) != 0)
            {
                W32(a3 + 720, 3);
                v16 = 2;
            }
        }
        L_A2ED4:;
        v21 = I32(a3 + 120);
        W32(a3 + 724, 0);
        if (v21 <= 30)
        {
            cr3 = Cmp(v4, v21);
            if (v4 == v21)
            {
                W32(a3 + 724, 2);
                v8 = v8 + 2;
                goto L_A2EFC;
            }
            if (v5 / 4 + 27 != v21) goto L_A2EFC;
            v8 = v8 + 2;
            if ((cr3 & 2) != 0)
            {
                W32(a3 + 724, 4);
                goto L_A2EFC;
            }
            W32(a3 + 724, 3);
            goto L_A2EFC;
        }
        W32(a3 + 724, 1);
        v8 = v8 + 2;
        L_A2EFC:;
        v22 = I32(sp + 240);
        v23 = v9 + a4 * 4 + 720;
        v24 = a3 + 728;
        v25 = 0;
        v26 = 0;
        L_A2F34:;
        v27 = v26 + a3;
        v28 = I32(v27 + 8);
        if (I32(v27 + 12) == v28)
        {
            if (v22 <= 0) goto L_A33F4;
            n2 = v22;
            v39 = sp + 160;
            v40 = sp + 224;
            v41 = MulHi(v28, 0x38E38E39) >> 1;
            goto L_A30D0;
        }
        L_A2F4C:;
        cr2 = Cmp(v25, 3);
        v26 = v26 + 12;
        v24 = v24 + 4;
        v25 = v25 + 1;
        if ((cr2 & 2) == 0) goto L_A2F34;
        if (I32(a3 + 720) == 0)
        {
            if (v14 + v15 + I32(sp + 128) + (v16 + v8 + I32(sp + 132)) == 20)
            {
                if (U8(sp + 156) != 0) goto L_A2FA0;
                v14 = 30;
            }
        }
        L_A2FA0:;
        if (I32(g + 10944) == 1) goto L_A31C0;
        L_A2FAC:;
        v29 = I32(g + 11020);
        if (v29 != 0)
        {
            v15 = 0;
            v14 = 25;
            W32(sp + 132, 0);
            W32(sp + 128, 0);
            v8 = 0;
            v16 = 0;
        }
        v30 = v14;
        v31 = v15;
        v32 = v16;
        v33 = v8;
        v34 = I32(sp + 128);
        v35 = I32(sp + 132);
        v36 = v14 + v15 + v34 + (v16 + v8 + v35);
        W32(g + 11204, v36);
        if (v29 == 0)
        {
            v37 = (v36 + 9) / 10;
            W32(g + 11204, v37 * 10);
        }
        if (I32(a3 + 104) == 1)
        {
            v38 = I32(g + 11204);
            if (v38 != 20) goto L_A3048;
            v30 = 30;
            v38 = 30;
            W32(g + 11204, 30);
            goto L_A3048;
        }
        v38 = I32(g + 11204);
        L_A3048:;
        W32(a3 + 712, v35);
        W32(a3 + 108, v38);
        W32(a3 + 692, v30);
        W32(a3 + 696, v31);
        W32(a3 + 700, v32);
        W32(a3 + 704, v33);
        W32(a3 + 708, v34);
        Leave(336);
        return;
        L_A30C8:;
        v40 = v40 + 4;
        n2 = n2 - 1;
        if (n2 == 0) goto L_A33F4;
        L_A30D0:;
        v42 = v39;
        v39 = v39 + 16;
        v43 = I32(v42);
        if (v43 == 255) goto L_A30C8;
        v44 = v40;
        if (v28 != v43) goto L_A30C8;
        v45 = I32(v44);
        if (v45 == 2) goto L_A31A4;
        if (v45 == 3)
        {
            if (v28 <= 26)
            {
                v48 = v41 - (v28 >> 31);
                v49 = v28 - v48 * 9;
                if (v49 != 0)
                {
                    v47 = 16;
                    if (v49 != 8) goto L_A31AC;
                }
            }
            v47 = 32;
            goto L_A31AC;
        }
        if (v45 != 0) goto L_A30C8;
        if (v28 <= 26)
        {
            v53 = v41 - (v28 >> 31);
            v54 = v28 - v53 * 9;
            if (v54 == 0) goto L_A3110;
            v46 = 2;
            if (v54 != 8) goto L_A3114;
        }
        L_A3110:;
        v46 = 4;
        L_A3114:;
        W32(sp + 128, I32(sp + 128) + v46);
        W32(v24, v46);
        goto L_A2F4C;
        L_A31A4:;
        if (v28 <= 26)
        {
            v51 = v41 - (v28 >> 31);
            v52 = v28 - v51 * 9;
            if (v52 == 0) goto L_A31A8;
            v47 = 8;
            if (v52 != 8) goto L_A31AC;
        }
        L_A31A8:;
        v47 = 16;
        L_A31AC:;
        W32(sp + 132, I32(sp + 132) + v47);
        W32(v24, v47);
        goto L_A2F4C;
        L_A31C0:;
        v14 = 20;
        if (I32(g + 11924) == 1)
        {
            W32(a3 + 716, 0);
            v15 = 0;
            goto L_A31E4;
        }
        v15 = 10;
        W32(a3 + 716, 2);
        L_A31E4:;
        v16 = 0;
        W32(a3 + 720, 0);
        W32(sp + 132, 0);
        W32(sp + 128, 0);
        v8 = 0;
        goto L_A2FAC;
        L_A3264:;
        cr1 = Cmp(a4, -1);
        v7 = I32(g + a2 * 400 + 396) & 0xFF;
        v8 = 0;
        W32(sp + 128, 0);
        W32(sp + 132, 0);
        if (a4 != -1) goto L_A2D84;
        L_A32B0:;
        v12 = -1;
        v9 = a3;
        goto L_A2DE4;
        L_A3338:;
        if (v20 != 6) goto L_A2EA8;
        if (v12 != 0) goto L_A2EA8;
        L_A3348:;
        W32(a3 + 720, 1);
        v16 = 2;
        goto L_A2ED4;
        L_A3394:;
        v11 = 2;
        L_A3398:;
        v12 = v11;
        goto L_A2DE4;
        L_A33F4:;
        if (I32(g + 11924) == 2) goto L_A3454;
        L_A3400:;
        if (v28 <= 26)
        {
            v55 = v28 / 9;
            v56 = v28 - v55 * 9;
            if (v56 != 0)
            {
                v46 = 4;
                if (v56 != 8) goto L_A3114;
            }
        }
        v46 = 8;
        goto L_A3114;
        L_A3454:;
        if (a4 != v25) goto L_A3400;
        if (v28 > 26) goto L_A34B4;
        v57 = v28 / 9;
        v58 = v28 - v57 * 9;
        if (v58 == 0) goto L_A34B4;
        v59 = 2;
        if (v58 == 8) goto L_A34B4;
        L_A3494:;
        W32(sp + 128, I32(sp + 128) + v59);
        W32(v23 + 8, v59);
        goto L_A2F4C;
        L_A34B4:;
        v59 = 4;
        goto L_A3494;
    }

    public static int kind_count_with_kan(int g, int a2, int a3)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0, v4 = 0;
        v1 = I32(g + a3 * 4 + 6760);
        if (v1 == 3) goto L_A34E4;
        L_A34DC:;
        return v1;
        L_A34E4:;
        n1 = 4;
        v2 = g + a2 * 400 + 400;
        v3 = v2;
        v4 = v2 + 20;
        if ((uint)((I32(v2) & 0xF) - 2) <= 1U) goto L_A3538;
        L_A3518:;
        do
        {
            n1 = n1 - 1;
            if (n1 == 0) goto L_A34DC;
            v3 = v4;
            v4 = v4 + 20;
        } while ((uint)((I32(v3) & 0xF) - 2) > 1U);
        L_A3538:;
        if (U8(v3 + 7) != (a3 & 0xFF)) goto L_A3518;
        v1 = 4;
        goto L_A34DC;
    }

    public static int discard_contains(int g, int a2, int a3)
    {
        int n1 = 0, v1 = 0, v2 = 0, v3 = 0, v4 = 0, cr1 = 0;
        n1 = 25;
        v1 = g + a2 * 400 + 480;
        do
        {
            v2 = v1;
            v1 = v1 + 4;
            v3 = I32(v2);
            v4 = v3 & 0xFF;
            cr1 = Cmp(v4, 127);
            if ((uint)(v3 - 254) > 1U)
            {
                if ((cr1 & 4) != 0)
                {
                    v4 = v4 - 128;
                }
                if (v4 != a3) goto L_A3580;
                return -1;
            }
        L_A3580:;
            n1 = n1 - 1;
        } while (n1 != 0);
        return 0;
    }

    public static int score_total_han(int g, int a2)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, cr1 = 0, cr2 = 0, v5 = 0, n1 = 0, v6 = 0;
        v1 = 1;
        v2 = 0;
        while (true)
        {
            do
            {
                if ((uint)v1 > 1U)
                {
                    if (v1 == 32) goto L_A36A0;
                    if (v1 == 50) goto L_A36A0;
                    if (v1 == 51) goto L_A36A0;
                    if (v1 == 52) goto L_A36A0;
                    if (v1 == 53) goto L_A36A0;
                    if (I32(g + 12120) != 3)
                    {
                        if (v1 == 49) goto L_A36A0;
                    }
                    v2 = v2 + I32(v1 * 4 + a2);
                }
                v1 = v1 + 1;
            } while (v1 <= 69);
            v3 = 30;
        L_A361C:;
            v4 = v3 * 4;
            v3 = v3 + 1;
            cr1 = Cmp(v3, 45);
            cr2 = Cmp(v3, 32);
            if (I32(v4 + a2) == 0)
            {
                do
                {
                    if ((cr1 & 4) != 0) goto L_A3674;
                    if ((cr2 & 2) == 0) goto L_A361C;
                    v3 = 34;
                    cr1 = Cmp(34, 45);
                    cr2 = Cmp(34, 32);
                } while (I32(a2 + 132) == 0);
            }
            v2 = 255;
        L_A3674:;
            v5 = a2 + 240;
            n1 = 4;
            do
            {
                v6 = v5;
                v5 = v5 + 4;
                if (I32(v6) != 0) goto L_A36A8;
                n1 = n1 - 1;
            } while (n1 != 0);
            return v2;
        L_A36A0:;
            v1 = v1 + 1;
        }
        L_A36A8:;
        return 255;
    }

    public static void score_check_paarenchan(int g, int a2, int a3)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0;
        if (I32(g + 11992) != 0)
        {
            v1 = a2 * 64;
            v2 = a2 * 16;
            if (I32(g + (v1 - v2) + 7068) > 6) goto L_A373C;
        }
        L_A3714:;
        return;
        L_A373C:;
        v3 = score_total_han(g, a3);
        if (I32(g + 11996) == 1)
        {
            v4 = 2;
            if (I32(g + 7820) > 4) goto L_A3754;
        }
        v4 = 1;
        L_A3754:;
        if (v4 <= v3)
        {
            v5 = I32(g + 11992);
            if (v5 == 1)
            {
                W32(a3 + 128, v5);
                goto L_A3714;
            }
            if (v5 == 2)
            {
                v6 = I32(g + (v1 - v2) + 7068);
                if (v6 % 8 == 7)
                {
                    W32(a3 + 128, 1);
                    goto L_A3714;
                }
            }
        }
    }

    public static int score_points(int g, int a2, int a3, int a4, int a5, int a6)
    {
        int v1 = 0, v2 = 0, n1 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, cr1 = 0;
        if (a3 == 255) goto L_A3928;
        if (a3 == 3) goto L_A3958;
        if (a3 == 4) goto L_A3BF8;
        if (a3 > 4)
        {
            if (a3 == 5) goto L_A3960;
            if (a3 > 7) goto L_A3C10;
            v4 = 12000;
            W32(a6, 3);
            goto L_A396C;
        }
        v1 = a3 + 2;
        W32(a6, 0);
        v2 = a4;
        if (v1 <= 0) goto L_A388C;
        L_A3870:;
        v2 = a4;
        n1 = v1;
        if (v1 < 1)
        {
            n1 = 1;
        }
        do
        {
            v2 = v2 * 2;
            n1 = n1 - 1;
        } while (n1 != 0);
        L_A388C:;
        v3 = dealer_seat(g);
        v4 = v2 * 6;
        v5 = a2 == v3 ? 1 : 0;
        if (v5 == 0)
        {
            v4 = v2 * 4;
        }
        v6 = v4 / 100 * 100;
        if (v4 != v6)
        {
            v4 = v6 + 100;
        }
        if (I32(g + 12252) != 1) goto L_A397C;
        if (a3 == 3)
        {
            if (a4 != 60) goto L_A397C;
            goto L_A390C;
        }
        if (a3 != 4) goto L_A397C;
        if (a4 != 30) goto L_A397C;
        L_A390C:;
        W32(a6, 2);
        v4 = (v5 - 1 & -4000) + 12000;
        goto L_A397C;
        L_A3928:;
        if (a4 == 255) goto L_A39B4;
        L_A3930:;
        if (I32(g + 11984) == 0) goto L_A3C20;
        W32(a6, 6);
        if (I32(g + 11984) == 2)
        {
            if (a3 <= 23) goto L_A3950;
            v4 = 64000;
            W32(a6, 7);
            goto L_A396C;
        }
        L_A3950:;
        v4 = 32000;
        goto L_A396C;
        L_A3958:;
        if (a4 <= 69) goto L_A3C00;
        L_A3960:;
        v4 = 8000;
        W32(a6, 2);
        L_A396C:;
        v7 = dealer_seat(g);
        if (v7 == a2) goto L_A3B90;
        L_A397C:;
        return v4;
        L_A39B4:;
        W32(a6, 2);
        v8 = (I32(a5 + 120) != 0 ? 1 : 0) + (I32(a5 + 128) != 0 ? 1 : 0) + (I32(a5 + 132) != 0 ? 1 : 0) + (I32(a5 + 136) != 0 ? 1 : 0) + (I32(a5 + 140) != 0 ? 1 : 0) + (I32(a5 + 144) != 0 ? 1 : 0) + (I32(a5 + 148) != 0 ? 1 : 0) + (I32(a5 + 152) != 0 ? 1 : 0) + (I32(a5 + 156) != 0 ? 1 : 0) + (I32(a5 + 160) != 0 ? 1 : 0) + (I32(a5 + 164) != 0 ? 1 : 0) + (I32(a5 + 168) != 0 ? 1 : 0) + (I32(a5 + 172) != 0 ? 1 : 0) + (I32(a5 + 176) != 0 ? 1 : 0) + (I32(a5 + 180) != 0 ? 1 : 0);
        if (I32(a5 + 240) != 0)
        {
            v8 = v8 + 2;
        }
        if (I32(a5 + 244) != 0)
        {
            v8 = v8 + 2;
        }
        if (I32(a5 + 248) != 0)
        {
            v8 = v8 + 2;
        }
        if (I32(a5 + 252) != 0)
        {
            v8 = v8 + 2;
        }
        if (I32(g + 12208) != 0)
        {
            v4 = v8 * 32000;
            if (v8 == 1) goto L_A3B78;
            if (v8 == 2)
            {
                W32(a6, 7);
                goto L_A3B80;
            }
            if (v8 == 3)
            {
                W32(a6, 8);
                goto L_A3B80;
            }
            if (v8 == 4)
            {
                W32(a6, 11);
                goto L_A3B80;
            }
            cr1 = Cmp(v8, 5);
            if (v8 == 5)
            {
                W32(a6, 12);
                goto L_A3B80;
            }
            if ((cr1 & 4) == 0) goto L_A3B80;
            W32(a6, 13);
            goto L_A3B80;
        }
        v4 = 32000;
        if (v8 <= 0)
        {
            v4 = v8 * 32000;
            goto L_A3B80;
        }
        L_A3B78:;
        W32(a6, 1);
        L_A3B80:;
        v9 = dealer_seat(g);
        if (a2 != v9) goto L_A397C;
        L_A3B90:;
        return v4 * 3 / 2;
        L_A3BF8:;
        if (a4 > 39) goto L_A3960;
        L_A3C00:;
        v1 = a3 + 2;
        W32(a6, 0);
        goto L_A3870;
        L_A3C10:;
        if (a3 <= 10)
        {
            v4 = 16000;
            W32(a6, 4);
            goto L_A396C;
        }
        if (a3 > 12) goto L_A3930;
        L_A3C20:;
        v4 = 24000;
        W32(a6, 5);
        goto L_A396C;
    }

    public static int score_nagashi_mangan(int g, int a2)
    {
        int n1 = 0, v1 = 0, v2 = 0, v3 = 0, cr1 = 0, v4 = 0, n2 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, cr2 = 0, v10 = 0;
        int v11 = 0, v12 = 0, v13 = 0, v14 = 0, n3 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, cr3 = 0, v19 = 0, v20 = 0, n4 = 0, v21 = 0;
        int v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, cr4 = 0, v27 = 0, n5 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0;
        n1 = 70;
        v1 = 0;
        do
        {
            v2 = v1 + g;
            v1 = v1 + 4;
            W32(v2 + 10920, 0);
            n1 = n1 - 1;
        } while (n1 != 0);
        v3 = 0;
        do
        {
            win_result_clear(a2 + v3);
            cr1 = Cmp(v3, 2256);
            v3 = v3 + 752;
        } while ((cr1 & 2) == 0);
        v4 = 0;
        L_A3D68:;
        n2 = 24;
        v5 = I32(g + v4 + 7224);
        v6 = g + v5 * 400 + 480;
        do
        {
            v7 = v6;
            v6 = v6 + 4;
            v8 = I32(v7);
            v9 = v8 & 0xFF;
            cr2 = Cmp(v9, 127);
            if (v8 != 255)
            {
                if ((cr2 & 4) != 0)
                {
                    v9 = v9 - 128;
                }
                v10 = v9 >> 31;
                if (v9 <= 26)
                {
                    v11 = (MulHi(v9, 0x38E38E39) >> 1) - v10;
                    v12 = v9 - v11 * 9;
                    if (v12 != 0)
                    {
                        if (v12 != 8) goto L_A3F48;
                    }
                }
            }
            n2 = n2 - 1;
        } while (n2 != 0);
        v13 = 1;
        do
        {
            v14 = v5 + v13;
            n3 = 4;
            v15 = g + v14 % 4 * 400 + 400;
            do
            {
                v16 = v15;
                v15 = v15 + 20;
                v17 = I32(v16);
                v18 = v17 / 16;
                if (v17 != 255)
                {
                    if (v17 - v18 * 16 != 3)
                    {
                        if (v18 == v5) goto L_A3F48;
                    }
                }
                n3 = n3 - 1;
            } while (n3 != 0);
            cr3 = Cmp(v13, 3);
            v13 = v13 + 1;
        } while ((cr3 & 2) == 0);
        W32(g + 11044, 1);
        W32(v5 * 752 + a2 + 112, 1);
        L_A3E6C:;
        v19 = -1;
        if (I32(g + 11044) != 0)
        {
            v20 = g + 10920;
            n4 = 70;
            v21 = v5 * 752 + a2;
            v22 = v20;
            v23 = 0;
            W32(v21 + 112, 10);
            W32(g + 11200, 255);
            W32(v21 + 104, 255);
            W32(g + 11204, 255);
            W32(v21 + 108, 255);
            do
            {
                v24 = v23 + v21;
                v23 = v23 + 4;
                W32(v24 + 132, I32(v22));
                v25 = I32(v22);
                v22 = v22 + 4;
                W32(v24 + 412, v25);
                n4 = n4 - 1;
            } while (n4 != 0);
            W32(v21 + 116, 8000);
            v26 = dealer_seat(g);
            if (v5 == v26)
            {
                v19 = v5;
                W32(v21 + 116, 12000);
                score_check_paarenchan(g, v5, v20);
                if (I32(g + 11048) != 1) goto L_A3F18;
                goto L_A3F58;
            }
            v19 = v5;
            score_check_paarenchan(g, v5, v20);
            if (I32(g + 11048) == 1) goto L_A3F58;
        }
        L_A3F18:;
        return v19;
        L_A3F48:;
        cr4 = Cmp(v4, 12);
        v4 = v4 + 4;
        if ((cr4 & 2) == 0) goto L_A3D68;
        goto L_A3E6C;
        L_A3F58:;
        v27 = v20;
        n5 = 70;
        v28 = 0;
        W32(g + 11044, 0);
        do
        {
            v29 = v21 + v28;
            v28 = v28 + 4;
            W32(v29 + 132, I32(v27));
            v30 = I32(v27);
            v27 = v27 + 4;
            W32(v29 + 412, v30);
            n5 = n5 - 1;
        } while (n5 != 0);
        W32(v21 + 112, 1);
        W32(g + 11200, 255);
        W32(v21 + 104, 255);
        W32(g + 11204, 255);
        v31 = I32(v21 + 104);
        W32(v21 + 108, 255);
        v32 = score_points(g, v19, v31, 255, v21 + 132, v21 + 112);
        W32(v21 + 116, v32);
        return v19;
    }

    public static int win_result_better(int a1, int a2)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0;
        v1 = I32(a1 + 116);
        v2 = I32(a2 + 116);
        if (v1 <= v2)
        {
            if (v1 < v2) goto L_A4104;
            v3 = I32(a1 + 104);
            v4 = I32(a2 + 104);
            if (v3 <= v4)
            {
                if (v3 < v4) goto L_A4104;
                v5 = I32(a1 + 108);
                v6 = I32(a2 + 108);
                if (v5 <= v6)
                {
                    if (v5 < v6) goto L_A4104;
                    if (v3 == 1)
                    {
                        if (v5 != 30) goto L_A407C;
                        v7 = I32(a1 + 692);
                        if (v7 != 30)
                        {
                            if (v7 == 20) goto L_A40EC;
                            v8 = I32(a2 + 692);
                            goto L_A4084;
                        }
                        v8 = I32(a2 + 692);
                        v10 = 1;
                        if (v8 != 20) goto L_A4084;
                        goto L_A40FC;
                    }
                L_A407C:;
                    v7 = I32(a1 + 692);
                    v8 = I32(a2 + 692);
                L_A4084:;
                    v9 = 1;
                    if (v7 + I32(a1 + 696) + I32(a1 + 708) + (I32(a1 + 700) + I32(a1 + 704) + I32(a1 + 712)) < v8 + I32(a2 + 696) + I32(a2 + 708) + (I32(a2 + 700) + I32(a2 + 704) + I32(a2 + 712)))
                    {
                        v9 = 0;
                    }
                    v10 = (v9 ^ 1) & 0xFF;
                    goto L_A40FC;
                L_A40EC:;
                    v8 = I32(a2 + 692);
                    if (v8 != 30) goto L_A4084;
                }
            }
        }
        v10 = 0;
        L_A40FC:;
        return v10;
        L_A4104:;
        return 1;
    }

    public static void free_rules_store(int a1)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        v1 = a1 + 14828;
        v2 = I32(v1 + 24);
        v3 = I32(v1 + 28);
        v4 = I32(v1 + 32);
        v5 = I32(v1 + 36);
        v6 = I32(v1 + 40);
        v7 = I32(v1 + 44);
        v8 = I32(v1 + 48);
        v9 = I32(v1 + 4);
        v10 = I32(v1 + 8);
        v11 = I32(v1 + 12);
        v12 = I32(v1 + 16);
        v13 = I32(v1 + 20);
        W32(a1 + 14776, I32(v1));
        v14 = a1 + 14776;
        W32(v14 + 48, v8);
        W32(v14 + 4, v9);
        W32(v14 + 8, v10);
        W32(v14 + 12, v11);
        W32(v14 + 16, v12);
        W32(v14 + 20, v13);
        W32(v14 + 24, v2);
        W32(v14 + 28, v3);
        W32(v14 + 32, v4);
        W32(v14 + 36, v5);
        W32(v14 + 40, v6);
        W32(v14 + 44, v7);
    }

    public static void free_rules_load(int a1)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        v1 = a1 + 14776;
        v2 = I32(v1 + 28);
        v3 = I32(v1 + 32);
        v4 = I32(v1 + 36);
        v5 = I32(v1 + 40);
        v6 = I32(v1 + 44);
        v7 = I32(v1 + 48);
        v8 = I32(v1 + 4);
        v9 = I32(v1 + 8);
        v10 = I32(v1 + 12);
        v11 = I32(v1 + 16);
        v12 = I32(v1 + 20);
        v13 = I32(v1 + 24);
        W32(a1 + 14828, I32(v1));
        v14 = a1 + 14828;
        W32(v14 + 48, v7);
        W32(v14 + 4, v8);
        W32(v14 + 8, v9);
        W32(v14 + 12, v10);
        W32(v14 + 16, v11);
        W32(v14 + 20, v12);
        W32(v14 + 24, v13);
        W32(v14 + 28, v2);
        W32(v14 + 32, v3);
        W32(v14 + 36, v4);
        W32(v14 + 40, v5);
        W32(v14 + 44, v6);
        rules_apply_menu(a1);
    }

    public static int chat_expression(int a1, int a2)
    {
        int v1 = 0;
        v1 = chatter_expression(a1, a2);
        return v1;
    }

    public static void seats_shuffle(int g)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, cr1 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0;
        int n1 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0;
        int v27 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0;
        int sp = Enter(400);
        W32(sp + 112, 0);
        W32(sp + 116, 1);
        v1 = 1;
        W32(sp + 120, 2);
        W32(sp + 124, 3);
        memcpy(sp + 128, g + 8, 240);
        do
        {
            v2 = 1;
            if (v1 != 0)
            {
                v2 = v1;
                goto L_A4338;
            }
            v1 = 1;
        L_A4338:;
            v3 = rand();
            v4 = 4 - v1;
            v5 = sp + v1 * 4;
            v6 = v3 - Div(v3, v4) * v4 + v1;
            v1 = v2 + 1;
            cr1 = Cmp(v1, 2);
            v7 = I32(v5 + 112);
            v8 = sp + v6 * 4;
            v9 = I32(v8 + 112);
            v10 = v7 ^ v9;
            v11 = v9 ^ v10;
            if (v7 != v9)
            {
                W32(v8 + 112, v11);
                W32(v5 + 112, v10 ^ v11);
            }
        } while ((cr1 & 4) == 0);
        v12 = g + 8;
        v13 = sp + 112;
        n1 = 4;
        do
        {
            v14 = v13;
            v15 = v12;
            v13 = v13 + 4;
            v12 = v12 + 60;
            v16 = I32(v14);
            v17 = I32(v16 * 60 + (sp + 128));
            v18 = I32(v16 * 60 + (sp + 128) + 4);
            v19 = I32(v16 * 60 + (sp + 128) + 12);
            v20 = I32(v16 * 60 + (sp + 128) + 8);
            W32(v15, v17);
            W32(v15 + 4, v18);
            W32(v15 + 8, v20);
            W32(v15 + 12, v19);
            v21 = I32(v16 * 60 + (sp + 128) + 20);
            v22 = I32(v16 * 60 + (sp + 128) + 24);
            v23 = I32(v16 * 60 + (sp + 128) + 28);
            W32(v15 + 16, I32(v16 * 60 + (sp + 128) + 16));
            W32(v15 + 20, v21);
            W32(v15 + 24, v22);
            W32(v15 + 28, v23);
            v24 = I32(v16 * 60 + (sp + 128) + 36);
            v25 = I32(v16 * 60 + (sp + 128) + 40);
            v26 = I32(v16 * 60 + (sp + 128) + 44);
            W32(v15 + 32, I32(v16 * 60 + (sp + 128) + 32));
            W32(v15 + 44, v26);
            W32(v15 + 36, v24);
            W32(v15 + 40, v25);
            v27 = I32(v16 * 60 + (sp + 128) + 52);
            v28 = I32(v16 * 60 + (sp + 128) + 56);
            W32(v15 + 48, I32(v16 * 60 + (sp + 128) + 48));
            W32(v15 + 52, v27);
            W32(v15 + 56, v28);
            W32(v16 * 60 + (sp + 128), v17);
            W32(v16 * 60 + (sp + 128) + 4, v18);
            W32(v16 * 60 + (sp + 128) + 8, v20);
            W32(v16 * 60 + (sp + 128) + 12, v19);
            v29 = I32(v15 + 20);
            v30 = I32(v15 + 24);
            v31 = I32(v15 + 28);
            W32(v16 * 60 + (sp + 128) + 16, I32(v15 + 16));
            W32(v16 * 60 + (sp + 128) + 20, v29);
            W32(v16 * 60 + (sp + 128) + 24, v30);
            W32(v16 * 60 + (sp + 128) + 28, v31);
            v32 = I32(v15 + 36);
            v33 = I32(v15 + 40);
            v34 = I32(v15 + 44);
            W32(v16 * 60 + (sp + 128) + 32, I32(v15 + 32));
            W32(v16 * 60 + (sp + 128) + 36, v32);
            W32(v16 * 60 + (sp + 128) + 40, v33);
            W32(v16 * 60 + (sp + 128) + 44, v34);
            v35 = I32(v15 + 48);
            v36 = I32(v15 + 52);
            W32(v16 * 60 + (sp + 128) + 56, I32(v15 + 56));
            W32(v16 * 60 + (sp + 128) + 48, v35);
            W32(v16 * 60 + (sp + 128) + 52, v36);
            n1 = n1 - 1;
        } while (n1 != 0);
        Leave(400);
    }

    public static int random_other_seat(int a1)
    {
        int v1 = 0, v2 = 0;
        do
        {
            do
            {
                v1 = rand();
                v2 = v1 % 4;
            } while (v2 == a1);
        } while (v2 == 0);
        return v2;
    }

    public static void chance_of_256(int a1)
    {
        int v1 = 0;
        v1 = rand();
        if (a1 - 1 >= v1 % 256)
        {
        }
    }

    public static int chance_percent(int a1)
    {
        int v1 = 0, v2 = 0;
        v1 = rand();
        v2 = 1;
        if (a1 - 1 < v1 % 100)
        {
            v2 = 0;
        }
        return v2;
    }

    public static int chatter_start(int g, int a2, int a3, int a4, int a5)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0;
        int v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0;
        int v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0;
        v1 = a3 * 64;
        v2 = a3 * 4;
        v3 = a5;
        v4 = I32(g + (v1 - v2) + 8);
        if (U8(g + 14833) == 1) goto L_A46FC;
        if (I32(a2 + 24) != 0) goto L_A46FC;
        if (v4 == 0) goto L_A46FC;
        if ((uint)(a4 - 1) > 20U) goto L_A46FC;
        if ((uint)a4 <= 21U)
        {
            switch (a4)
            {
                case 0:
                    goto L_A4688;
                case 1:
                    v5 = 1250;
                    v6 = chat_expression(v4, 1250);
                    goto L_A4690;
                case 2:
                    v5 = 1260;
                    v6 = chat_expression(v4, 1260);
                    goto L_A4690;
                case 3:
                    v5 = 960;
                    v6 = chat_expression(v4, 960);
                    goto L_A4690;
                case 4:
                    v5 = 970;
                    v6 = chat_expression(v4, 970);
                    goto L_A4690;
                case 5: case 6: case 13:
                    goto L_A47DC;
                case 7:
                    v45 = rand();
                    v46 = v45 % 2;
                    v47 = v46 ^ 1;
                    v5 = ((v47 >> 31) - (v47 >> 31 ^ v47) >> 31 & -1130) + 1130;
                    if (v46 != 0) goto L_A4B44;
                    v5 = 1120;
                    goto L_A4B44;
                case 8:
                    v48 = rand();
                    v49 = v48 % 2;
                    v50 = v49 ^ 1;
                    v5 = ((v50 >> 31) - (v50 >> 31 ^ v50) >> 31 & -1110) + 1110;
                    if (v49 != 0) goto L_A4B44;
                    v5 = 1100;
                    goto L_A4B44;
                case 9:
                    v5 = 1180;
                    v6 = chat_expression(v4, 1180);
                    goto L_A4690;
                case 10:
                    v42 = rand();
                    v43 = v42 % 2;
                    v44 = v43 ^ 1;
                    v5 = ((v44 >> 31) - (v44 >> 31 ^ v44) >> 31 & -1170) + 1170;
                    if (v43 != 0) goto L_A4B44;
                    v5 = 1160;
                    goto L_A4B44;
                case 11:
                    goto L_A483C;
                case 12:
                    v16 = a3 * 16;
                    if (I32(g + (v1 - v16) + 7040) != 0) goto L_A46FC;
                    if (I32(a2 + (v2 + v16) + 56) != 0) goto L_A46FC;
                    v17 = rand();
                    v18 = v17 % 2;
                    v19 = v18 ^ 1;
                    v5 = ((v19 >> 31) - (v19 >> 31 ^ v19) >> 31 & -1240) + 1240;
                    if (v18 == 0)
                    {
                        v5 = 1230;
                    }
                    v6 = chat_expression(v4, v5);
                    W32(a2 + (v2 + v16) + 56, 1);
                    goto L_A4690;
                case 14:
                    v20 = a3 * 16;
                    if (I32(g + (v1 - v20) + 7040) != 0) goto L_A46FC;
                    if (I32(a2 + (v2 + v20) + 48) != 0) goto L_A46FC;
                    v21 = rng_next(g);
                    v5 = 1210;
                    v22 = v21 & 1;
                    if (v22 != 0)
                    {
                        v5 = (-(v22 ^ 1) & -1220) + 1220;
                    }
                    v6 = chat_expression(v4, v5);
                    W32(a2 + (v2 + v20) + 48, 1);
                    goto L_A4690;
                case 15:
                    v23 = a3 * 16;
                    if (I32(a2 + (v2 + v23) + 60) != 0) goto L_A46FC;
                    v24 = rand();
                    v25 = v24 % 2;
                    v26 = v25 ^ 1;
                    v5 = ((v26 >> 31) - (v26 >> 31 ^ v26) >> 31 & -1150) + 1150;
                    if (v25 == 0)
                    {
                        v5 = 1140;
                    }
                    v6 = chat_expression(v4, v5);
                    W32(a2 + (v2 + v23) + 60, 1);
                    goto L_A4690;
                case 16:
                    v27 = a3 * 16;
                    if (I32(a2 + (v2 + v27) + 52) != 0) goto L_A46FC;
                    v28 = rand();
                    v29 = v28 % 2;
                    v30 = v29 ^ 1;
                    v5 = ((v30 >> 31) - (v30 >> 31 ^ v30) >> 31 & -1090) + 1090;
                    if (v29 == 0)
                    {
                        v5 = 1080;
                    }
                    v6 = chat_expression(v4, v5);
                    W32(a2 + (v2 + v27) + 52, 1);
                    goto L_A4690;
                case 17:
                    goto L_A4AF4;
                case 18:
                    goto L_A47D0;
                case 19:
                    if (I32(a2 + 160) != 0) goto L_A46FC;
                    v34 = rand();
                    v35 = v34 % 2;
                    v36 = v35 ^ 1;
                    v5 = ((v36 >> 31) - (v36 >> 31 ^ v36) >> 31 & -1070) + 1070;
                    if (v35 != 0) goto L_A4B44;
                    v5 = 1060;
                    goto L_A4B44;
                case 20:
                    goto L_A4830;
                case 21:
                    v37 = a3 * 16;
                    if (I32(a2 + (v2 + v37) + 64) != 0) goto L_A46FC;
                    if (I32(g + 7040) != 0) goto L_A46FC;
                    if (I32(g + 7088) != 0) goto L_A46FC;
                    if (I32(g + 7136) != 0) goto L_A46FC;
                    if (I32(g + 7184) != 0) goto L_A46FC;
                    v38 = chance_percent(3);
                    if ((v38 & 0xFF) == 0) goto L_A46FC;
                    v39 = rand();
                    v40 = v39 % 2;
                    v41 = v40 ^ 1;
                    v5 = ((v41 >> 31) - (v41 >> 31 ^ v41) >> 31 & -1200) + 1200;
                    if (v40 == 0)
                    {
                        v5 = 1190;
                    }
                    v6 = chat_expression(v4, v5);
                    W32(a2 + (v2 + v37) + 64, 1);
                    goto L_A4690;
            }
            return 0;
        }
        L_A4688:;
        v5 = 0;
        v6 = 0;
        L_A4690:;
        v7 = I32(g + (v1 - v2) + 8);
        W32(a2 + 24, 1);
        W32(a2 + 8, v7);
        W32(a2 + 28, 16);
        W32(a2 + 44, v3);
        W32(a2 + 12, a3);
        if (a3 == 2)
        {
            W32(a2, 310);
            W32(a2 + 4, -180);
            W32(a2 + 16, 0);
            W32(a2 + 20, 19);
            goto L_A46D4;
        }
        if (a3 == 3)
        {
            W32(a2, -180);
            W32(a2 + 4, 148);
            W32(a2 + 16, 22);
            W32(a2 + 20, 0);
            goto L_A46D4;
        }
        if (a3 == 1)
        {
            W32(a2, 1280);
            W32(a2 + 4, 148);
            W32(a2 + 16, -22);
            W32(a2 + 20, 0);
        }
        L_A46D4:;
        v3 = 7000;
        v8 = I32(g + (v1 - v2) + 12);
        W32(a2 + 40, 5);
        W32(a2 + 36, v6);
        W32(a2 + 32, v5 + v8);
        L_A46FC:;
        return v3;
        L_A47D0:;
        if (I32(a2 + 160) != 0) goto L_A46FC;
        L_A47DC:;
        v9 = rand();
        v5 = 990;
        v10 = v9 / 3;
        v11 = v9 - v10 * 3;
        if (v11 == 1) goto L_A4B44;
        v5 = 1000;
        if (v11 == 2) goto L_A4B44;
        v5 = 980;
        if (v11 == 0) goto L_A4B44;
        v5 = 0;
        goto L_A4B44;
        L_A4830:;
        if (I32(a2 + 160) != 0) goto L_A46FC;
        L_A483C:;
        v12 = I32(g + 12048);
        if (v12 == 1)
        {
            if (I32(g + 7812) != 3) goto L_A4864;
            goto L_A46FC;
        }
        if (v12 == 2)
        {
            if (I32(g + 7812) != 15) goto L_A4864;
            goto L_A46FC;
        }
        if (v12 == 0)
        {
            if (I32(g + 7812) == 7) goto L_A46FC;
        }
        L_A4864:;
        v13 = rand();
        v5 = 1020;
        v14 = v13 / 3;
        v15 = v13 - v14 * 3;
        if (v15 == 1) goto L_A4B44;
        v5 = 1030;
        if (v15 == 2) goto L_A4B44;
        v5 = 1010;
        if (v15 == 0) goto L_A4B44;
        v5 = 0;
        goto L_A4B44;
        L_A4AF4:;
        if (I32(a2 + 160) != 0) goto L_A46FC;
        v31 = rand();
        v32 = v31 % 2;
        v33 = v32 ^ 1;
        v5 = ((v33 >> 31) - (v33 >> 31 ^ v33) >> 31 & -1050) + 1050;
        if (v32 == 0)
        {
            v5 = 1040;
        }
        L_A4B44:;
        v6 = chat_expression(v4, v5);
        goto L_A4690;
    }

    public static void shuffle_ints(int a1, int a2)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, cr1 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0;
        if (a1 != 0)
        {
            if (a2 <= 1) goto L_A4E44;
            v1 = a2;
            v2 = 0;
            v3 = 0;
            do
            {
                v4 = rand();
                v5 = v3 + a1;
                cr1 = Cmp(v1, 2);
                v3 = v3 + 4;
                v6 = I32(v5);
                v7 = Div(v4, v1) * v1;
                v1 = v1 - 1;
                v8 = v4 - v7 + v2;
                v2 = v2 + 1;
                v9 = I32(a1 + v8 * 4);
                v10 = v6 ^ v9;
                v11 = v9 ^ v10;
                if (v6 != v9)
                {
                    W32(a1 + v8 * 4, v11);
                    W32(v5, v10 ^ v11);
                }
            } while ((cr1 & 2) == 0);
            return;
        }
        L_A4E44:;
    }

    public static void chat_clear(int a1)
    {
        memset(a1, 0, 196);
    }

    public static void match_init(int g)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, n1 = 0, v10 = 0, v11 = 0, v12 = 0, cr1 = 0;
        int v13 = 0, v14 = 0, n2 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0;
        v1 = g + 7032;
        v2 = g + 7048;
        v3 = g + 7064;
        v4 = g + 392;
        v5 = 0;
        v6 = g;
        v7 = 320;
        do
        {
            W32(v1, 0);
            W32(v1 + 4, 1);
            W32(v1 + 8, 0);
            W32(v1 + 12, 0);
            W32(v2, 0);
            W32(v2 + 4, 0);
            W32(v2 + 8, 0);
            v8 = rng_next(g);
            v9 = g + v7;
            n1 = 100;
            v10 = (int)((uint)MulHiU(v8, -1431655765) >> 1);
            W32(v3 + 4, 0);
            W32(v2 + 12, 0);
            W32(v3 + 12, 0);
            W32(v3, v8 - v10 * 3);
            do
            {
                v11 = v9;
                v9 = v9 + 4;
                W32(v11, 0);
                n1 = n1 - 1;
            } while (n1 != 0);
            v12 = I32(g + 12060);
            W32(v4 - 4, 0);
            if (v12 > 999)
            {
                if (v12 <= 30000) goto L_A5034;
                v12 = 30000;
                W32(g + 12060, 30000);
                goto L_A5034;
            }
            v12 = 1000;
            W32(g + 12060, 1000);
        L_A5034:;
            cr1 = Cmp(v5, 3);
            W32(v4, v12);
            v7 = v7 + 400;
            W32(v6 + 12412, 0);
            v6 = v6 + 4;
            v1 = v1 + 48;
            v2 = v2 + 48;
            v3 = v3 + 48;
            v4 = v4 + 400;
            v5 = v5 + 1;
        } while ((cr1 & 2) == 0);
        W32(g + 11932, 0);
        W32(g + 7812, 0);
        W32(g + 7820, 0);
        W32(g + 11212, 0);
        reaction_flags_clear_all(g + 14468);
        face_result_clear(g);
        dora_clear(g);
        v13 = rng_next(g);
        v14 = 0;
        n2 = 4;
        do
        {
            v15 = v14 + 1;
            v16 = (v13 & 3) + v15;
            v17 = v14 % 4;
            v14 = v15;
            W32(g + v16 % 4 * 4 + 7224, v17);
            n2 = n2 - 1;
        } while (n2 != 0);
        W32(g + 12260, I32(g + 7224));
        chat_clear(g + 14468);
        rules_unpack_dora(g + 11952);
        v18 = I32(g + 12052);
        W32(g + 12256, 0);
        if (v18 == 1)
        {
            W32(g + 12256, 300);
            goto L_A5134;
        }
        if (v18 == 2)
        {
            W32(g + 12256, 1500);
            goto L_A5134;
        }
        if (v18 == 3)
        {
            W32(g + 12256, 3000);
        }
        L_A5134:;
        W32(g + 10856, -1);
        W32(g + 11896, 0);
        W32(g + 312, 0);
        kandora_pending_clear(g + 14444);
        riichi_pending_clear(g + 14460);
    }

    public static void hand_count_kinds(int g, int a2, int a3)
    {
        int n1 = 0, v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0;
        memset(g + 6760, 0, 136);
        n1 = 13;
        v1 = a2 * 400;
        v2 = g + v1 + 320;
        do
        {
            v3 = v2;
            v2 = v2 + 4;
            v4 = U8(v3 + 3);
            if (v4 != 255)
            {
                v5 = g + v4 * 4 + 6752;
                W32(v5 + 8, I32(v5 + 8) + 1);
            }
            n1 = n1 - 1;
        } while (n1 != 0);
        if (a3 != 0)
        {
            v6 = I32(g + v1 + 396) & 0xFF;
            if (v6 != 255)
            {
                v7 = g + v6 * 4 + 6752;
                W32(v7 + 8, I32(v7 + 8) + 1);
            }
        }
    }

    public static void yaku_evaluate(int g, int a2, int a3, int a4)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0;
        int v14 = 0, n2 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, n3 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0;
        int v26 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0, n4 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, cr1 = 0, v35 = 0, v36 = 0, v37 = 0;
        int v38 = 0, v39 = 0, v40 = 0, n5 = 0, v41 = 0, v42 = 0, cr2 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0;
        int v50 = 0, v51 = 0, v52 = 0, v53 = 0, v54 = 0, v55 = 0, v56 = 0, v57 = 0, v58 = 0, v59 = 0, v60 = 0, v61 = 0, v62 = 0, n6 = 0;
        int v63 = 0, v64 = 0, v65 = 0, cr3 = 0, v66 = 0, v67 = 0, v68 = 0, v69 = 0, v70 = 0, v71 = 0, v72 = 0, v73 = 0, v74 = 0, n7 = 0;
        int v75 = 0, v76 = 0, v77 = 0, cr4 = 0, v78 = 0, v79 = 0, v80 = 0, v81 = 0, v82 = 0, v83 = 0, v84 = 0, v85 = 0, v86 = 0, v87 = 0;
        int v88 = 0, v89 = 0, v90 = 0, v91 = 0, v92 = 0, cr5 = 0, cr6 = 0, v93 = 0, v94 = 0, v95 = 0, v96 = 0, v97 = 0, v98 = 0, v99 = 0;
        int v100 = 0, v101 = 0, cr7 = 0, v102 = 0, v103 = 0, v104 = 0, v105 = 0, v106 = 0, n8 = 0, v107 = 0, v108 = 0, v109 = 0, v110 = 0, v111 = 0;
        int n9 = 0, v112 = 0, v113 = 0, v114 = 0, v115 = 0, v116 = 0, v117 = 0, v118 = 0, v119 = 0, v120 = 0, v121 = 0, v122 = 0, v123 = 0, v124 = 0;
        int cr8 = 0, v125 = 0, v126 = 0, v127 = 0, v128 = 0, n10 = 0, v129 = 0, v130 = 0, v131 = 0, n11 = 0, v132 = 0, v133 = 0, v134 = 0, v135 = 0;
        int cr9 = 0, cr10 = 0, v136 = 0, v137 = 0, v138 = 0, v139 = 0, v140 = 0, v141 = 0, v142 = 0, v143 = 0, v144 = 0, v145 = 0, v146 = 0, n12 = 0;
        int v147 = 0, v148 = 0, v149 = 0, v150 = 0, v151 = 0, v152 = 0, v153 = 0, v154 = 0, v155 = 0, v156 = 0, v157 = 0, cr11 = 0, v158 = 0, v159 = 0;
        int n13 = 0, v160 = 0, v161 = 0, v162 = 0, v163 = 0, v164 = 0, v165 = 0, v166 = 0, v167 = 0, v168 = 0, v169 = 0, n14 = 0, v170 = 0, v171 = 0;
        int cr12 = 0, v172 = 0, v173 = 0, v174 = 0, v175 = 0, v176 = 0, n15 = 0, v177 = 0, v178 = 0, v179 = 0, v180 = 0, v182 = 0, n16 = 0, v183 = 0;
        int v184 = 0, v185 = 0, n17 = 0, v186 = 0, v187 = 0, n18 = 0, v188 = 0, v189 = 0, v190 = 0, n19 = 0, v191 = 0, v192 = 0, v193 = 0, n20 = 0;
        int v194 = 0, v195 = 0, v196 = 0, v197 = 0, v198 = 0, v199 = 0, v200 = 0, v201 = 0, v202 = 0, v203 = 0, v204 = 0, v205 = 0, v206 = 0, v207 = 0;
        int v208 = 0, n21 = 0, v209 = 0, v210 = 0, v211 = 0, v212 = 0, v213 = 0, v214 = 0, v215 = 0, v216 = 0, cr13 = 0, cr14 = 0, cr15 = 0, cr16 = 0;
        int v217 = 0, cr17 = 0, v218 = 0, v219 = 0, v220 = 0, cr18 = 0, cr19 = 0, v221 = 0, v222 = 0, v223 = 0, v224 = 0, v225 = 0, n22 = 0, v226 = 0;
        int v227 = 0, n23 = 0, v228 = 0, v229 = 0, v230 = 0, v231 = 0, v232 = 0, v233 = 0, v234 = 0, v235 = 0, v236 = 0, v237 = 0, v238 = 0, v239 = 0;
        int v240 = 0, v241 = 0, v242 = 0, v243 = 0, v244 = 0, n24 = 0, v245 = 0, v246 = 0, v247 = 0, v248 = 0, v249 = 0, v250 = 0, cr20 = 0, v251 = 0;
        int v252 = 0, v253 = 0, v254 = 0, v255 = 0, n25 = 0, v256 = 0, v257 = 0, v258 = 0, v259 = 0, v260 = 0, v261 = 0, n26 = 0, v262 = 0, v263 = 0;
        int v264 = 0, v265 = 0, v266 = 0, v267 = 0, v268 = 0, v269 = 0, v270 = 0, v271 = 0, v272 = 0, v273 = 0, v274 = 0, v275 = 0, v276 = 0, v277 = 0;
        int v278 = 0, v279 = 0, v280 = 0, n27 = 0, v281 = 0, v282 = 0, n28 = 0, v283 = 0, v284 = 0, v285 = 0, v286 = 0, v287 = 0, v288 = 0, n29 = 0;
        int v289 = 0, v290 = 0, v291 = 0, v292 = 0, v293 = 0, v294 = 0, n30 = 0, v295 = 0, v296 = 0, v297 = 0, v298 = 0, v299 = 0, v300 = 0, v301 = 0;
        int v302 = 0, v303 = 0, n31 = 0, v304 = 0, v305 = 0, v306 = 0, v307 = 0, n32 = 0, v308 = 0, v309 = 0, v310 = 0, v311 = 0, n33 = 0, v312 = 0;
        int v313 = 0;
        long v181 = 0;
        int sp = Enter(528);
        voice_queue_clear(g);
        v1 = 0;
        n1 = 70;
        do
        {
            v2 = g + v1;
            v1 = v1 + 4;
            W32(v2 + 10920, 0);
            n1 = n1 - 1;
        } while (n1 != 0);
        W64(sp + 352, (long)a2);
        hand_count_kinds(g, a2, 0);
        v3 = I32(g + 11924);
        if (v3 == 1) goto L_A6A6C;
        v4 = 255;
        if (v3 == 2)
        {
            v269 = I32(g + 11208);
            v4 = v269 % 256;
            if (v4 <= 127) goto L_A6A80;
            v4 = v4 - 128;
            goto L_A6A80;
        }
        L_A5390:;
        melds_parse(g, (int)I64(sp + 352), sp + 236);
        v5 = I32(sp + 340);
        if (v5 > 0)
        {
            v6 = 0;
            v7 = sp + 260;
            do
            {
                v8 = v7;
                v6 = v6 + 1;
                v7 = v7 + 16;
                v9 = I32(v8);
                if (v9 != 255)
                {
                    v10 = g + v9 * 4 + 6752;
                    W32(v10 + 8, I32(v10 + 8) + 1);
                    v11 = g + I32(v8 + 4) * 4 + 6752;
                    W32(v11 + 8, I32(v11 + 8) + 1);
                    v12 = g + I32(v8 + 8) * 4 + 6752;
                    W32(v12 + 8, I32(v12 + 8) + 1);
                    v5 = I32(sp + 340);
                }
            } while (v5 > v6);
        }
        v13 = g + 7224;
        v14 = 0;
        n2 = 4;
        do
        {
            v15 = I32(v13);
            v13 = v13 + 4;
            if (v15 == a2)
            {
                v16 = v14 + 27;
                goto L_A5460;
            }
            v14 = v14 + 1;
            n2 = n2 - 1;
        } while (n2 != 0);
        v16 = 0;
        L_A5460:;
        v17 = I32(g + 7812);
        if (a4 == -1)
        {
            v20 = -1;
            goto L_A54CC;
        }
        v18 = a4 * 12;
        v19 = 0;
        if (I32(a3 + v18 + 8) == v4) goto L_A7440;
        v19 = 1;
        if (I32(a3 + v18 + 12) == v4) goto L_A7440;
        v20 = 0;
        if (I32(a3 + v18 + 16) == v4) goto L_A743C;
        L_A54CC:;
        v21 = 0;
        n3 = 7;
        do
        {
            v22 = a3 + v21;
            v23 = v21 + (sp + 152);
            v21 = v21 + 12;
            W32(v23, I32(v22 + 8));
            W32(v23 + 4, I32(v22 + 12));
            W32(v23 + 8, I32(v22 + 16));
            n3 = n3 - 1;
        } while (n3 != 0);
        if ((I32(a3 + 124) & 1) != 0)
        {
            v24 = 0;
            v25 = 0;
            do
            {
                v26 = 0;
                v27 = 0;
                v28 = v24 * 12 + (sp + 152);
                v29 = v24 * 2;
                if (I32(v25 + (sp + 152)) != 255)
                {
                    do
                    {
                        v30 = (v29 + v24 + v26) * 4 + (sp + 152);
                        n4 = 3 - v26;
                        v31 = v28;
                        if (v26 + 1 > 3)
                        {
                            n4 = 1;
                        }
                        do
                        {
                            v32 = v30;
                            v33 = I32(v31);
                            v30 = v30 + 4;
                            v34 = I32(v32);
                            if (v33 > v34)
                            {
                                W32(v31, v34);
                                W32(v32, v33);
                            }
                            n4 = n4 - 1;
                        } while (n4 != 0);
                        v27 = v27 + 1;
                        v28 = v28 + 4;
                        v26 = v27;
                    } while (v27 != 3);
                }
                cr1 = Cmp(v24, 6);
                v25 = v25 + 12;
                v24 = v24 + 1;
            } while ((cr1 & 2) == 0);
        }
        v35 = I32(g + 11924);
        if (v35 == 1)
        {
            if (U8(sp + 256) == 0) goto L_A55D8;
            W32(g + 10940, v35);
        }
        L_A55D8:;
        v36 = I32(a3 + 124);
        if ((v36 & 1) == 0) goto L_A5C00;
        v37 = U8(sp + 256);
        v38 = v17 / 4 + 27;
        W64(sp + 368, (long)(sp + 112));
        if (v37 != 0) goto L_A6604;
        L_A5608:;
        v39 = 0;
        v40 = 0;
        n5 = 4;
        v41 = 0;
        W32(g + 11120, 0);
        W32(g + 11128, 0);
        W32(g + 11124, 0);
        L_A564C:;
        v42 = I32(v41 + (sp + 152));
        cr2 = Cmp(v42, 30);
        if (v38 == v42) goto L_A5FEC;
        L_A5664:;
        if (v16 == v42)
        {
            W32(g + 10968, I32(g + 10968) + 1);
            if (v42 == 28)
            {
                v270 = v39 * 4;
                v39 = v39 + 1;
                W32(g + v270 + 14728, 440);
                if ((v40 | a2) != 0) goto L_A566C;
                v40 = 1;
                goto L_A566C;
            }
            if (v42 > 28)
            {
                if (v42 == 29)
                {
                    v278 = v39 * 4;
                    v39 = v39 + 1;
                    W32(g + v278 + 14728, 450);
                    if ((v40 | a2) != 0) goto L_A566C;
                    v40 = 1;
                    goto L_A566C;
                }
                if ((cr2 & 2) == 0) goto L_A566C;
                v268 = v39 * 4;
                v39 = v39 + 1;
                W32(g + v268 + 14728, 460);
                if ((v40 | a2) != 0) goto L_A566C;
                v40 = 1;
                goto L_A566C;
            }
            if (v42 != 27) goto L_A566C;
            v79 = v39 * 4;
            v39 = v39 + 1;
            W32(g + v79 + 14728, 430);
            if ((v40 | a2) != 0) goto L_A566C;
            v40 = 1;
        }
        L_A566C:;
        if ((cr2 & 4) != 0)
        {
            W32(g + 10960, I32(g + 10960) + 1);
            W32(g + v42 * 4 + 10996, 1);
            if (v42 == 32) goto L_A6A38;
            if (v42 == 33)
            {
                v267 = v39 * 4;
                v39 = v39 + 1;
                W32(g + v267 + 14728, 400);
                if ((v40 | a2) == 0) goto L_A6A5C;
                v41 = v41 + 12;
                n5 = n5 - 1;
                if (n5 != 0) goto L_A564C;
                goto L_A56B0;
            }
            if (v42 == 31)
            {
                v272 = v39 * 4;
                v39 = v39 + 1;
                W32(g + v272 + 14728, 410);
                if ((v40 | a2) != 0) goto L_A56A8;
                v40 = 1;
                goto L_A6A60;
            }
        }
        L_A56A8:;
        v41 = v41 + 12;
        n5 = n5 - 1;
        if (n5 != 0) goto L_A564C;
        L_A56B0:;
        sort_ints(g + 14728, 8, 2);
        v43 = I32(sp + 164);
        v44 = I32(sp + 168);
        v45 = I32(sp + 176);
        v46 = I32(sp + 152) ^ I32(sp + 156);
        v47 = I32(sp + 180);
        v48 = I32(sp + 188);
        v49 = I32(sp + 192);
        W32(sp + 360, Cmp(v45, v47) << 28);
        if ((v46 == 0 ? 1 : 0) + (v43 == v44 ? 1 : 0) + (v45 == v47 ? 1 : 0) + (v48 == v49 ? 1 : 0) == 4)
        {
            W32(g + 10972, 2);
        }
        v50 = U8(sp + 256);
        v51 = 0;
        L_A5780:;
        v52 = v51 * 12;
        v53 = I32(sp + 112 + v52 + 40);
        v54 = I32(sp + 112 + v52 + 44);
        if (v53 == v54) goto L_A5DC4;
        L_A57B4:;
        v55 = v51 + 1;
        if (v55 <= 3)
        {
            v56 = v52 + 8;
            v57 = v55;
            v58 = v54 / 9;
            v59 = v54 - v58 * 9;
            v60 = v53 / 9;
            v61 = v53 - v60 * 9;
        L_A5810:;
            v62 = v57 * 12 + (sp + 152);
            n6 = 4 - v57;
            if (v57 + 1 <= 4) goto L_A5848;
            n6 = 1;
            goto L_A5848;
        L_A5840:;
            v57 = v57 + 1;
            n6 = n6 - 1;
            if (n6 == 0) goto L_A5D8C;
        L_A5848:;
            v63 = v62;
            v62 = v62 + 12;
            v64 = I32(v63);
            v65 = I32(v63 + 4);
            cr3 = Cmp(v53, v64);
            if (v64 == v65) goto L_A5840;
            if ((cr3 & 2) != 0) goto L_A5840;
            v66 = v64 / 9;
            if (v64 - v66 * 9 != v61) goto L_A5840;
            v67 = v65 / 9;
            if (v65 - v67 * 9 != v59) goto L_A5840;
            v68 = I32(v63 + 8);
            v69 = I32(sp + 112 + v56 + 40);
            v70 = v69 / 9;
            v71 = v68 / 9;
            v72 = v69 - v70 * 9;
            if (v68 - v71 * 9 != v72) goto L_A5840;
            v73 = v57 + 1;
            if (v73 > 3) goto L_A5D8C;
            v74 = v73 * 12 + (sp + 152);
            n7 = 4 - v73;
        L_A5928:;
            v75 = v74;
            v57 = v73;
            v74 = v74 + 12;
            v76 = I32(v75);
            v77 = I32(v75 + 4);
            if (v76 != v77)
            {
                cr4 = Cmp(v53, v76);
                if (v64 != v76)
                {
                    if ((cr4 & 2) == 0)
                    {
                        v78 = v76 / 9;
                        if (v76 - v78 * 9 == v61) goto L_A59D8;
                    }
                }
            }
        L_A5984:;
            n7 = n7 - 1;
            if (n7 != 0) goto L_A5928;
            goto L_A5810;
        L_A59D8:;
            v80 = v77 / 9;
            if (v77 - v80 * 9 != v59) goto L_A5984;
            v81 = I32(v75 + 8);
            v82 = v81 / 9;
            if (v81 - v82 * 9 != v72) goto L_A5984;
            if ((v50 & 0xFF) != 0)
            {
                W32(g + 10980, 2);
                goto L_A5A2C;
            }
            W32(g + 10980, 1);
        }
        L_A5A2C:;
        v83 = U8(sp + 256);
        v84 = 0;
        do
        {
            v85 = v84 + (sp + 152);
            v86 = I32(v85);
            if (I32(v85 + 4) != v86)
            {
                v87 = v86 / 9;
                if (v86 == v87 * 9)
                {
                    v88 = 0;
                    v89 = 0;
                    do
                    {
                        v90 = v89 + (sp + 152);
                        v91 = I32(v90);
                        if (I32(v90 + 4) != v91)
                        {
                            v92 = v91 / 9;
                            if (v91 - v92 * 9 == 3)
                            {
                                if (v92 != v87) goto L_A5AC8;
                                v146 = 0;
                                n12 = 4;
                                do
                                {
                                    v147 = v146 + (sp + 152);
                                    v146 = v146 + 12;
                                    v148 = I32(v147);
                                    if (I32(v147 + 4) != v148)
                                    {
                                        v149 = v148 / 9;
                                        if (v148 - v149 * 9 == 6)
                                        {
                                            if (v149 != v87) goto L_A60A0;
                                            if ((v83 & 0xFF) == 0)
                                            {
                                                v88 = 1;
                                                W32(g + 10984, 1);
                                                goto L_A5AC8;
                                            }
                                            v88 = 1;
                                            W32(g + 10984, 2);
                                            goto L_A5AC8;
                                        }
                                    }
                                L_A60A0:;
                                    n12 = n12 - 1;
                                } while (n12 != 0);
                            }
                        }
                    L_A5AC8:;
                        cr5 = Cmp(v89, 36);
                        v89 = v89 + 12;
                    } while ((cr5 & 2) == 0);
                    if ((v88 & 0xFF) != 0) goto L_A5AEC;
                }
            }
            cr6 = Cmp(v84, 36);
            v84 = v84 + 12;
        } while ((cr6 & 2) == 0);
        L_A5AEC:;
        v93 = 0;
        L_A5AF8:;
        do
        {
            v94 = v93 * 12;
            v95 = I32(sp + 112 + v94 + 40);
            if (v95 <= 26)
            {
                v96 = I32(sp + 112 + v94 + 44);
                if (v96 == v95) goto L_A6D64;
            }
            v93 = v93 + 1;
        } while (v93 <= 3);
        L_A5B40:;
        v97 = v46 == 0 ? 1 : 0;
        if (v43 == v44) goto L_A70D4;
        if (((I32(sp + 360) >> 28 & 15) & 2) != 0) goto L_A70E4;
        L_A5B68:;
        if (v48 == v49) goto L_A70EC;
        L_A5B6C:;
        if (v97 > 2) goto L_A65A8;
        L_A5B74:;
        v98 = I32(sp + 248);
        L_A5B78:;
        v99 = I32(sp + 252) + v98;
        if (v99 > 2)
        {
            if (v99 == 4)
            {
                W32(g + 11088, 1);
                goto L_A5B98;
            }
            W32(g + 11000, 2);
        }
        L_A5B98:;
        v100 = I32(g + 6884);
        if (v100 > 1)
        {
            v101 = I32(g + 6888);
            cr7 = Cmp(v100, 2);
            if (v101 > 2) goto L_A69A0;
        }
        cr7 = Cmp(v100, 2);
        if (v100 > 2) goto L_A6994;
        L_A5BBC:;
        v102 = I32(g + 6868);
        if (v102 <= 2) goto L_A6EB4;
        v103 = I32(g + 6872);
        if (v103 > 2)
        {
            v274 = I32(g + 6876);
            if (v274 <= 2)
            {
                if (v274 > 1) goto L_A5BE8;
                v36 = I32(a3 + 124);
                goto L_A5C00;
            }
            v275 = I32(g + 6880);
            if (v275 <= 2)
            {
                if (v275 == 2) goto L_A5BF4;
                v36 = I32(a3 + 124);
                goto L_A5C00;
            }
            if (I32(g + 11988) == 1)
            {
                W32(g + 11172, 2);
                v36 = I32(a3 + 124);
                goto L_A5C00;
            }
            W32(g + 11068, 1);
            v36 = I32(a3 + 124);
            goto L_A5C00;
        }
        if (v103 <= 1) goto L_A6EC8;
        L_A5BDC:;
        if (I32(g + 6876) <= 2) goto L_A6EC8;
        L_A5BE8:;
        if (I32(g + 6880) <= 2) goto L_A6EC8;
        L_A5BF4:;
        W32(g + 11072, 1);
        v36 = I32(a3 + 124);
        L_A5C00:;
        if ((v36 & 3) == 0) goto L_A5EE4;
        v104 = I32(g + 6760);
        v105 = 0;
        v106 = I32(g + 6796);
        n8 = 7;
        v107 = I32(g + 6832);
        v108 = v104 + I32(g + 6792) + v107 + (v106 + I32(g + 6828) + I32(g + 6864));
        do
        {
            v109 = v105 + g;
            v105 = v105 + 4;
            v108 = v108 + I32(v109 + 6868);
            n8 = n8 - 1;
        } while (n8 != 0);
        if (v108 == 0)
        {
            W32(g + 10948, 1);
            v110 = I32(a3 + 120);
            if (v110 > 26) goto L_A5C70;
            goto L_A67AC;
        }
        v110 = I32(a3 + 120);
        if (v110 <= 26) goto L_A67AC;
        L_A5C70:;
        v111 = 0;
        n9 = 4;
        v112 = 0;
        L_A5C88:;
        v113 = v112 + (sp + 152);
        v114 = I32(v113);
        if (v114 > 26) goto L_A6920;
        if (I32(v113 + 4) == v114) goto L_A68FC;
        v115 = v114 / 9;
        if (v114 == v115 * 9) goto L_A6920;
        v116 = I32(v113 + 8);
        v117 = v116 / 9;
        if (v116 - v117 * 9 == 8) goto L_A6920;
        L_A5CF8:;
        v112 = v112 + 12;
        n9 = n9 - 1;
        if (n9 != 0) goto L_A5C88;
        if (v111 == 4) goto L_A73E4;
        L_A5D08:;
        v118 = 0;
        v119 = 8;
        v120 = 0;
        v121 = 0;
        while (true)
        {
            v122 = 0;
            v123 = v120 * 4 + g + 6760;
            do
            {
                v124 = v123;
                v120 = v120 + 1;
                v123 = v123 + 4;
                cr8 = Cmp(v119, v120);
                v125 = I32(v124);
                if (v125 != 0)
                {
                    v121 = v121 + v125;
                    v122 = 1;
                }
            } while ((cr8 & 8) == 0);
            if ((v122 & 0xFF) != 0) goto L_A5DD4;
            v126 = 18 - v118;
            v118 = v118 + 9;
            if (v126 * 0x38E38E39 == 0) goto L_A5DD4;
            v120 = v118;
            v119 = v118 + 8;
        }
        L_A5D8C:;
        v51 = v55;
        v52 = v55 * 12;
        v53 = I32(sp + 112 + v52 + 40);
        v54 = I32(sp + 112 + v52 + 44);
        if (v53 != v54) goto L_A57B4;
        L_A5DC4:;
        v51 = v51 + 1;
        if (v51 > 3) goto L_A5A2C;
        goto L_A5780;
        L_A5DD4:;
        v127 = 0;
        v128 = 0;
        n10 = 7;
        do
        {
            v129 = v128 + g;
            v128 = v128 + 4;
            v130 = I32(v129 + 6868);
            if (v130 != 0)
            {
                v121 = v121 + v130;
                v127 = 1;
            }
            n10 = n10 - 1;
        } while (n10 != 0);
        if (v121 == 14) goto L_A72C4;
        L_A5E10:;
        v131 = 0;
        n11 = 18;
        do
        {
            v132 = v131 + g;
            v131 = v131 + 4;
            if (I32(v132 + 6760) != 0)
            {
                v133 = 0;
                goto L_A5E3C;
            }
            n11 = n11 - 1;
        } while (n11 != 0);
        v133 = 1;
        L_A5E3C:;
        v134 = 27;
        L_A5E40:;
        v135 = v134 * 4;
        v134 = v134 + 1;
        cr9 = Cmp(v134, 31);
        cr10 = Cmp(v134, 33);
        if (I32(g + v135 + 6760) == 0)
        {
            do
            {
                if ((cr10 & 4) != 0) goto L_A5EA0;
                if ((cr9 & 2) == 0) goto L_A5E40;
                v134 = 33;
                cr9 = Cmp(33, 31);
                cr10 = Cmp(33, 33);
            } while (I32(g + 6888) == 0);
        }
        v133 = 0;
        L_A5EA0:;
        if (v107 != 0) goto L_A6928;
        if (I32(g + 6848) != 0) goto L_A6928;
        if (I32(g + 6856) != 0) goto L_A6928;
        if (I32(g + 6864) != 0) goto L_A6928;
        if ((v133 & 0xFF) == 0) goto L_A6928;
        W32(g + 11084, 1);
        v36 = I32(a3 + 124);
        L_A5EE4:;
        if ((v36 & 2) != 0)
        {
            W32(g + 11020, 2);
            v36 = I32(a3 + 124);
        }
        if ((v36 & 4) != 0)
        {
            if (I32(g + 11988) == 1)
            {
                v273 = I32(g + I32(a3) * 4 + 6760);
                if (v273 != 2) goto L_A5F14;
                W32(g + 11164, v273);
                goto L_A5F1C;
            }
        L_A5F14:;
            W32(g + 11092, 1);
        }
        L_A5F1C:;
        if (I32(g + 11960) == 0) goto L_A60A8;
        v136 = a2 * 16;
        v137 = a2 * 64;
        v138 = g + (v137 - v136) + 7024;
        v139 = I32(v138 + 16);
        if (v139 == 1)
        {
            if (I32(v138 + 20) == 0) goto L_A60CC;
            W32(g + 11028, v139);
            W32(g + 11024, v139);
        }
        L_A5F4C:;
        if (I32(g + (v137 - v136) + 7048) == 1) goto L_A60F0;
        L_A5F68:;
        v140 = I32(g + 12016);
        if (I32(g + 7244) < ((v140 >> 31) - (v140 >> 31 ^ v140) >> 31 & 35) + 35) goto L_A612C;
        L_A5F94:;
        v141 = I32(g + 11924);
        if (v141 == 2)
        {
            v152 = I32(g + 11920);
            if (v152 == 1) goto L_A6E9C;
            W32(g + 11036, 1);
            goto L_A6134;
        }
        v142 = I32(g + 11920);
        if (v142 != 1)
        {
            W32(g + 11032, 1);
            if (v142 != 1) goto L_A613C;
        }
        L_A5FBC:;
        if (v141 != 1) goto L_A613C;
        W32(g + 10928, v141);
        v143 = v137 - v136;
        v144 = I32(g + v143 + 7072);
        if (v144 != 1) goto L_A6160;
        L_A5FE4:;
        W32(g + 11112, v144);
        goto L_A6160;
        L_A5FEC:;
        W32(g + 10964, I32(g + 10964) + 1);
        if (v42 == 28)
        {
            v271 = v39 * 4;
            v39 = v39 + 1;
            cr2 = Cmp(v42, 30);
            W32(g + v271 + 14728, 440);
            if ((a2 | v40) != 0) goto L_A5664;
            cr2 = Cmp(v42, 30);
            goto L_A6038;
        }
        if (v42 > 28)
        {
            if (v42 == 29)
            {
                v279 = v39 * 4;
                v39 = v39 + 1;
                cr2 = Cmp(v42, 30);
                W32(g + v279 + 14728, 450);
                if ((a2 | v40) != 0) goto L_A5664;
                cr2 = Cmp(v42, 30);
                goto L_A6038;
            }
            cr2 = Cmp(v42, 30);
            if (v42 != 30) goto L_A5664;
            v266 = v39 * 4;
            v39 = v39 + 1;
            W32(g + v266 + 14728, 460);
            if ((a2 | v40) != 0) goto L_A5664;
            v40 = 1;
            goto L_A5664;
        }
        if (v42 != 27) goto L_A5664;
        v145 = v39 * 4;
        v39 = v39 + 1;
        cr2 = Cmp(v42, 30);
        W32(g + v145 + 14728, 430);
        if ((a2 | v40) != 0) goto L_A5664;
        cr2 = Cmp(v42, 30);
        L_A6038:;
        v40 = 1;
        goto L_A5664;
        L_A60A8:;
        v136 = a2 * 16;
        v137 = a2 * 64;
        if (I32(g + (v137 - v136) + 7040) != 1) goto L_A5F4C;
        L_A60CC:;
        W32(g + 11028, 1);
        if (I32(g + (v137 - v136) + 7048) != 1) goto L_A5F68;
        L_A60F0:;
        v150 = I32(g + 7244);
        W32(g + 10936, 2);
        v151 = I32(g + 12016);
        W32(g + 11028, 0);
        if (v150 >= ((v151 >> 31) - (v151 >> 31 ^ v151) >> 31 & 35) + 35) goto L_A5F94;
        L_A612C:;
        v141 = I32(g + 11924);
        v152 = I32(g + 11920);
        L_A6134:;
        if (v152 == 1) goto L_A5FBC;
        L_A613C:;
        if (v141 == 2) goto L_A6E9C;
        L_A6144:;
        v143 = v137 - v136;
        v144 = I32(g + v143 + 7072);
        if (v144 == 1) goto L_A5FE4;
        L_A6160:;
        v153 = v143 + 7024;
        v154 = g + 6720;
        v155 = 0;
        W32(g + 10920, 0);
        W32(g + 10924, 0);
        L_A6180:;
        v156 = U8(v154 + 3);
        if (v156 != 255)
        {
            v157 = kind_count_with_kan(g, (int)I64(sp + 352), v156);
            W32(g + 10920, v157 + I32(g + 10920));
        }
        if (I32(g + v153 + 16) == 1) goto L_A655C;
        L_A61B4:;
        if (I32(g + 12084) != 0)
        {
            cr11 = Cmp(v155, 3);
            v154 = v154 + 4;
            v155 = v155 + 1;
            if ((cr11 & 2) == 0) goto L_A6180;
        }
        v158 = I32(g + 12020);
        W32(g + 11116, 0);
        if (v158 != 0)
        {
            v159 = a2 * 400;
            n13 = 13;
            v160 = g + v159 + 320;
            do
            {
                v161 = v160;
                v160 = v160 + 4;
                v162 = I32(v161);
                if ((v162 & 0xFF) == 255) goto L_A622C;
                if ((v162 & 256) != 0)
                {
                    W32(g + 11116, I32(g + 11116) + 1);
                }
                n13 = n13 - 1;
            } while (n13 != 0);
        L_A622C:;
            v163 = 21;
            v164 = g + v159 + 400;
            v165 = a2 * 400 + 404;
            do
            {
                v166 = 0;
                v167 = I32(v164) & 0xF;
                if ((uint)v167 <= 1U)
                {
                    v166 = 3;
                }
                if ((uint)(v167 - 2) <= 1U)
                {
                    v166 = 4;
                    goto L_A6270;
                }
                v168 = 0;
                if (v166 <= 0) goto L_A62BC;
            L_A6270:;
                v169 = g + v165;
                v168 = 0;
                n14 = v166;
                if (v166 < 1)
                {
                    n14 = 1;
                }
                do
                {
                    v170 = v169;
                    v168 = v168 + 1;
                    v169 = v169 + 4;
                    v171 = I32(v170);
                    if (v171 != 255)
                    {
                        if ((v171 & 256) != 0)
                        {
                            W32(g + 11116, I32(g + 11116) + 1);
                        }
                    }
                    n14 = n14 - 1;
                } while (n14 != 0);
            L_A62BC:;
                cr12 = Cmp(v163, 36);
                v164 = v164 + 20;
                v165 = v165 + 20;
                v163 = v163 + 5;
            } while ((cr12 & 2) == 0);
            v172 = I32(g + 11924);
            if (v172 == 1)
            {
                v168 = I32(g + v159 + 396);
                goto L_A62E4;
            }
            if (v172 == 2)
            {
                v168 = I32(g + 11208);
            }
        L_A62E4:;
            if (v168 != 255)
            {
                if ((v168 & 256) != 0)
                {
                    W32(g + 11116, I32(g + 11116) + 1);
                }
            }
        }
        if (I32(g + 11908) == 0)
        {
            v173 = I32(g + 7244);
            if (v173 == 1)
            {
                if (I32(g + 11924) != 1) goto L_A631C;
                W32(g + 11096, v173);
                goto L_A631C;
            }
            v174 = I32(g + 11924);
            if (v174 == 1)
            {
                v276 = I32(g + 12016);
                if (((int)((uint)((v276 >> 31) - (v276 >> 31 ^ v276)) >> 30) & 2) + 3 <= v173) goto L_A631C;
                W32(g + 11100, v174);
            }
        }
        L_A631C:;
        v175 = I32(g + 11976);
        if (v175 != 0)
        {
            v176 = 0;
            n15 = 7;
            do
            {
                v177 = v176 + g;
                v176 = v176 + 4;
                if (I32(v177 + 6868) != 0) goto L_A636C;
                n15 = n15 - 1;
            } while (n15 != 0);
            v178 = g + 6760;
            v179 = 0;
            v180 = -1;
            v181 = 27;
            if (U8(sp + 256) != 0) goto L_A688C;
        }
        L_A636C:;
        if (I32(g + 12092) == 1) goto L_A6C04;
        L_A6378:;
        if (I32(g + 11972) == 1)
        {
            v234 = 0;
            goto L_A6AF0;
        }
        L_A6384:;
        score_check_paarenchan(g, (int)I64(sp + 352), g + 10920);
        W32(a3 + 112, 0);
        if (I32(g + 12064) == 0)
        {
            if (I32(g + 10940) != 0)
            {
                if (I32(g + 10944) == 0) goto L_A63B8;
                W32(g + 10944, 0);
            }
        }
        L_A63B8:;
        if (I32(g + 10948) != 0)
        {
            if (I32(g + 11968) == 0) goto L_A67E4;
        }
        L_A63D0:;
        v182 = 0;
        n16 = 70;
        do
        {
            v183 = v182 + g;
            v184 = v182 + a3;
            v182 = v182 + 4;
            W32(v184 + 412, I32(v183 + 10920));
            n16 = n16 - 1;
        } while (n16 != 0);
        v185 = 0;
        n17 = 18;
        do
        {
            v186 = v185 + g;
            v185 = v185 + 4;
            if (I32(v186 + 11040) != 0)
            {
                v225 = 0;
                n22 = 30;
                W32(a3 + 112, 1);
                do
                {
                    v226 = v225 + g;
                    v225 = v225 + 4;
                    W32(v226 + 10920, 0);
                    n22 = n22 - 1;
                } while (n22 != 0);
                v227 = 0;
                n23 = 7;
                do
                {
                    v228 = v227 + g;
                    v227 = v227 + 4;
                    W32(v228 + 11112, 0);
                    n23 = n23 - 1;
                } while (n23 != 0);
                goto L_A6424;
            }
            n17 = n17 - 1;
        } while (n17 != 0);
        L_A6424:;
        v187 = 0;
        n18 = 4;
        do
        {
            v188 = v187 + g;
            v187 = v187 + 4;
            if (I32(v188 + 11160) != 0)
            {
                v280 = 0;
                n27 = 30;
                W32(a3 + 112, 1);
                do
                {
                    v281 = v280 + g;
                    v280 = v280 + 4;
                    W32(v281 + 10920, 0);
                    n27 = n27 - 1;
                } while (n27 != 0);
                v282 = 0;
                n28 = 7;
                do
                {
                    v283 = v282 + g;
                    v282 = v282 + 4;
                    W32(v283 + 11112, 0);
                    n28 = n28 - 1;
                } while (n28 != 0);
                goto L_A644C;
            }
            n18 = n18 - 1;
        } while (n18 != 0);
        L_A644C:;
        v189 = 0;
        v190 = 0;
        n19 = 30;
        W32(g + 11200, 0);
        do
        {
            v191 = v190 + g;
            v190 = v190 + 4;
            v189 = v189 + I32(v191 + 10920);
            n19 = n19 - 1;
        } while (n19 != 0);
        W32(g + 11200, I32(g + 11116) + I32(g + 11112) + I32(g + 11136) + v189);
        v192 = I32(a3 + 112);
        if (v192 == 1)
        {
            W32(g + 11200, 255);
            v192 = I32(a3 + 112);
        }
        v193 = 0;
        n20 = 70;
        W32(a3 + 104, I32(g + 11200));
        do
        {
            v194 = v193 + g;
            v195 = v193 + a3;
            v193 = v193 + 4;
            W32(v195 + 132, I32(v194 + 10920));
            n20 = n20 - 1;
        } while (n20 != 0);
        if ((uint)v192 <= 8U)
        {
            if ((ShlL(1, v192) & 498) != 0)
            {
                v212 = g + a2 * 4 + 12400;
                W32(v212 + 12, I32(v212 + 12) + 1);
            }
        }
        Leave(528);
        return;
        L_A655C:;
        if (I32(g + 11952) == 1)
        {
            if (v155 != 0) goto L_A6568;
            v230 = U8(g + 6743);
            if (v230 == 255) goto L_A6568;
            v231 = kind_count_with_kan(g, (int)I64(sp + 352), v230);
            W32(g + 10924, v231 + I32(g + 10924));
        }
        L_A6568:;
        if (I32(g + 11956) != 1) goto L_A61B4;
        if (v155 == 0) goto L_A61B4;
        v196 = U8(v154 + 23);
        if (v196 == 255) goto L_A61B4;
        v197 = kind_count_with_kan(g, (int)I64(sp + 352), v196);
        W32(g + 10924, v197 + I32(g + 10924));
        goto L_A61B4;
        L_A65A8:;
        v98 = I32(sp + 248);
        v198 = v97 - (I32(sp + 240) + v98);
        if (I32(g + 11924) == 2)
        {
            if (a4 == -1) goto L_A65C4;
            v277 = a4 * 12;
            v198 = v198 - (I32(sp + 112 + v277 + 40) == I32(sp + 112 + v277 + 44) ? 1 : 0);
        }
        L_A65C4:;
        if (v198 == 3)
        {
            W32(g + 10996, 2);
            goto L_A5B78;
        }
        if (v198 != 4) goto L_A5B78;
        if (I32(g + 11988) == 1)
        {
            v301 = I32(g + I32(a3) * 4 + 6760);
            if (v301 != 2) goto L_A65E0;
            W32(g + 11160, v301);
            goto L_A5B78;
        }
        L_A65E0:;
        W32(g + 11060, 1);
        goto L_A5B78;
        L_A6604:;
        if (I32(sp + 152) != I32(sp + 156))
        {
            if (I32(sp + 164) != I32(sp + 168))
            {
                if (I32(sp + 176) != I32(sp + 180))
                {
                    if (I32(sp + 188) != I32(sp + 192))
                    {
                        v199 = I32(a3 + 120);
                        if (v199 <= 30)
                        {
                            if (v38 == v199) goto L_A6650;
                            if (v16 == v199) goto L_A6650;
                            if (a4 == -1)
                            {
                                W64(sp + 368, (long)(sp + 112));
                                goto L_A6650;
                            }
                            if (v20 == 1) goto L_A6650;
                            v296 = a4 * 12;
                            v297 = I32(sp + 112 + v296 + 40);
                            v298 = v297 / 9;
                            if (v297 == v298 * 9)
                            {
                                if (v20 == 2) goto L_A6650;
                            }
                            v299 = I32(sp + 112 + v296 + 48);
                            v300 = v299 / 9;
                            if (v299 - v300 * 9 == 8)
                            {
                                if (v20 == 0) goto L_A6650;
                            }
                            W32(g + 10944, 1);
                        }
                    }
                }
            }
        }
        L_A6650:;
        v200 = 0;
        v201 = 0;
        W8(sp + 115, 0);
        W8(sp + 112, 0);
        W8(sp + 113, 0);
        W8(sp + 114, 0);
        L_A666C:;
        do
        {
            v202 = sp + v200;
            if (U8(v202 + 112) == 0)
            {
                do
                {
                    v203 = v200 * 12;
                    W8(v202 + 112, 1);
                    v204 = I32(sp + 112 + v203 + 40);
                    if (I32(sp + 112 + v203 + 44) == v204) goto L_A6764;
                    v205 = v200 + 1;
                    if (v205 > 3) goto L_A6770;
                    v206 = v205 + (int)I64(sp + 368);
                    v207 = v205 * 12 + (sp + 152);
                    v208 = 0;
                    n21 = sp + 116 - v206;
                    goto L_A6704;
                L_A66FC:;
                    v206 = v206 + 1;
                    n21 = n21 - 1;
                    if (n21 == 0) goto L_A6738;
                L_A6704:;
                    do
                    {
                        v209 = v207;
                        v207 = v207 + 12;
                        v210 = I32(v209);
                        if (I32(v209 + 4) == v210) goto L_A66FC;
                        v211 = v206;
                        if (v204 != v210) goto L_A66FC;
                        v208 = v208 + 1;
                        W8(v211, 1);
                        v206 = v206 + 1;
                        n21 = n21 - 1;
                    } while (n21 != 0);
                L_A6738:;
                    if ((uint)(v208 - 1) <= 1U)
                    {
                        v201 = v201 + 1;
                        v200 = v205;
                        goto L_A666C;
                    }
                    if (v208 == 3)
                    {
                        v201 = v201 + 2;
                        v200 = v205;
                        goto L_A6750;
                    }
                    v200 = v205;
                L_A6750:;
                    v202 = sp + v200;
                } while (U8(v202 + 112) == 0);
            }
        L_A6764:;
            v200 = v200 + 1;
        } while (v200 <= 3);
        L_A6770:;
        if (v201 == 1)
        {
            W32(g + 10952, v201);
            goto L_A5608;
        }
        if (v201 != 2) goto L_A5608;
        W32(g + 10956, 3);
        goto L_A5608;
        L_A67AC:;
        v213 = v110 / 9;
        v214 = v110 - v213 * 9;
        if (v214 == 0) goto L_A5C70;
        if (v214 != 8) goto L_A5D08;
        goto L_A5C70;
        L_A67E4:;
        v215 = U8(sp + 256);
        if (v215 != 0) goto L_A63D0;
        v216 = 1;
        W32(g + 10948, v215);
        L_A67F8:;
        do
        {
            cr13 = Cmp(v216, 1);
            if (v216 == 0) goto L_A7260;
            cr14 = Cmp(v216, 7);
            if ((cr13 & 2) != 0) goto L_A7260;
            cr15 = Cmp(v216, 49);
            if ((cr14 & 2) != 0) goto L_A7260;
            cr16 = Cmp(v216, 53);
            if ((cr15 & 2) != 0) goto L_A7260;
            v217 = v216 * 4;
            if ((cr16 & 2) != 0) goto L_A7260;
            v216 = v216 + 1;
            cr17 = Cmp(v216, 69);
            if (I32(g + v217 + 10920) != 0) goto L_A63D0;
        } while ((cr17 & 4) == 0);
        W32(g + (v137 - v136) + 7076, 1);
        goto L_A63D0;
        L_A6878:;
        v180 = v218;
        L_A687C:;
        v181 = v181 + -1;
        v179 = v179 + 1;
        v178 = v178 + 4;
        if (v181 == 0)
        {
            v222 = 1;
            goto L_A68DC;
        }
        L_A688C:;
        v219 = I32(v178);
        v220 = v179 >> 31;
        if (v219 == 0) goto L_A687C;
        cr18 = Cmp(v180, -1);
        if (v219 == 2)
        {
            v218 = (MulHi(v179, 0x38E38E39) >> 1) - v220;
            cr19 = Cmp(v218, v180);
            v221 = v179 - v218 * 9;
            if (v221 != 0)
            {
                if (v221 == 8) goto L_A68D8;
                if ((cr18 & 2) != 0) goto L_A6878;
                if ((cr19 & 2) != 0) goto L_A687C;
            }
        }
        L_A68D8:;
        v222 = 0;
        L_A68DC:;
        if (v175 == 1)
        {
            if (v180 != 0) goto L_A636C;
        }
        if ((v222 & 0xFF) == 0) goto L_A636C;
        W32(g + 11052, 1);
        goto L_A636C;
        L_A68FC:;
        v223 = v114 / 9;
        v224 = v114 - v223 * 9;
        if (v224 != 0)
        {
            if (v224 != 8) goto L_A5CF8;
            v111 = v111 + 1;
            goto L_A5CF8;
        }
        L_A6920:;
        v111 = v111 + 1;
        goto L_A5CF8;
        L_A6928:;
        v36 = I32(a3 + 124);
        goto L_A5EE4;
        L_A6994:;
        v101 = I32(g + 6888);
        if (v101 <= 1) goto L_A69B0;
        L_A69A0:;
        if (I32(g + 6892) > 2) goto L_A7014;
        if ((cr7 & 4) == 0) goto L_A5BBC;
        L_A69B0:;
        if (v101 <= 2) goto L_A5BBC;
        v229 = I32(g + 6892);
        if (v229 <= 1) goto L_A5BBC;
        if (v229 == 2) goto L_A7020;
        L_A69CC:;
        W32(g + 11064, 1);
        goto L_A5BBC;
        L_A6A38:;
        v232 = v39 * 4;
        v39 = v39 + 1;
        W32(g + v232 + 14728, 420);
        if ((v40 | a2) != 0) goto L_A56A8;
        L_A6A5C:;
        v40 = 1;
        L_A6A60:;
        v41 = v41 + 12;
        n5 = n5 - 1;
        if (n5 != 0) goto L_A564C;
        goto L_A56B0;
        L_A6A6C:;
        v4 = I32(g + a2 * 400 + 396) & 0xFF;
        L_A6A80:;
        if (v4 == 255) goto L_A5390;
        v233 = g + v4 * 4 + 6752;
        W32(v233 + 8, I32(v233 + 8) + 1);
        goto L_A5390;
        L_A6AB4:;
        if (I32(g + v235 + 6796) == 3)
        {
            if (I32(g + v235 + 6800) != 3) goto L_A6ACC;
            if (I32(g + v235 + 6804) != 3) goto L_A6ACC;
            if (I32(g + v235 + 6808) != 3) goto L_A6ACC;
            W32(g + 11056, 1);
        }
        L_A6ACC:;
        if (I32(g + v235 + 6832) == 3)
        {
            if (I32(g + v235 + 6836) != 3) goto L_A6AE4;
            if (I32(g + v235 + 6840) != 3) goto L_A6AE4;
            if (I32(g + v235 + 6844) != 3) goto L_A6AE4;
            W32(g + 11056, 1);
        }
        L_A6AE4:;
        if (v236 > 5) goto L_A6384;
        v234 = v236;
        L_A6AF0:;
        v235 = v234 * 4;
        v236 = v234 + 1;
        if (I32(g + v235 + 6760) != 3) goto L_A6AB4;
        if (I32(g + v236 * 4 + 6760) != 3) goto L_A6AB4;
        if (I32(g + v235 + 6768) != 3) goto L_A6AB4;
        if (I32(g + v235 + 6772) != 3) goto L_A6AB4;
        W32(g + 11056, 1);
        goto L_A6AB4;
        L_A6C04:;
        v237 = g + 6760;
        v238 = 0;
        v239 = -1;
        if (I32(v237) == 3) goto L_A6CF0;
        L_A6C20:;
        do
        {
            v240 = v238 + 9;
            if (I32(v237 + 36) == 3)
            {
                if (I32(v237 + 40) != 3) goto L_A6C30;
                if (I32(v237 + 44) != 3) goto L_A6C30;
                v239 = v240;
            }
        L_A6C30:;
            v241 = v238 + 18;
            if (I32(v237 + 72) == 3)
            {
                if (I32(v237 + 76) != 3) goto L_A6C40;
                if (I32(v237 + 80) != 3) goto L_A6C40;
                v239 = v241;
            }
        L_A6C40:;
            if (v239 != -1)
            {
                v242 = v239 + 1;
                v243 = 0;
                v244 = v242;
                n24 = 7;
            L_A6C5C:;
                do
                {
                    v245 = v243 + (sp + 152);
                    v243 = v243 + 12;
                    v246 = I32(v245);
                    if (v246 != 255)
                    {
                        v247 = I32(v245 + 4);
                        v248 = v247 ^ v239;
                        v249 = v247 ^ v244;
                        v250 = v247 ^ v242;
                        if (v247 == v246)
                        {
                            v239 = v239 & (v248 >> 31) - (v248 >> 31 ^ v248) >> 31;
                            v244 = v244 & (v249 >> 31) - (v249 >> 31 ^ v249) >> 31;
                            v242 = v242 & (v250 >> 31) - (v250 >> 31 ^ v250) >> 31;
                            n24 = n24 - 1;
                            if (n24 != 0) goto L_A6C5C;
                            goto L_A6CC0;
                        }
                    }
                    n24 = n24 - 1;
                } while (n24 != 0);
            L_A6CC0:;
                if ((v239 | v244 | v242) == 0)
                {
                    W32(g + 11136, 2);
                }
            }
            cr20 = Cmp(v238, 6);
            v237 = v237 + 4;
            v238 = v238 + 1;
            if ((cr20 & 2) != 0) goto L_A6378;
        } while (I32(v237) != 3);
        L_A6CF0:;
        if (I32(v237 + 4) != 3) goto L_A6C20;
        if (I32(v237 + 8) != 3) goto L_A6C20;
        v239 = v238;
        goto L_A6C20;
        L_A6D64:;
        v251 = v93 + 1;
        if (v251 > 3) goto L_A5B40;
        v252 = v251;
        v253 = v96 / 9;
        v254 = v96 - v253 * 9;
        while (true)
        {
            v255 = v252 * 12 + (sp + 152);
            n25 = 4 - v252;
            if (v252 + 1 <= 4) goto L_A6DCC;
            n25 = 1;
            goto L_A6DCC;
        L_A6DC4:;
            v252 = v252 + 1;
            n25 = n25 - 1;
            if (n25 == 0) goto L_A6ED8;
        L_A6DCC:;
            v256 = v255;
            v255 = v255 + 12;
            v257 = I32(v256);
            if (v257 > 26) goto L_A6DC4;
            v258 = I32(v256 + 4);
            if (v258 != v257) goto L_A6DC4;
            v259 = v258 / 9;
            if (v258 - v259 * 9 != v254) goto L_A6DC4;
            v260 = v252 + 1;
            if (v260 > 3) goto L_A6ED8;
            v261 = v260 * 12 + (sp + 152);
            n26 = 4 - v260;
            do
            {
                v262 = v261;
                v252 = v260;
                v261 = v261 + 12;
                v263 = I32(v262);
                if (v263 <= 26)
                {
                    v264 = I32(v262 + 4);
                    if (v264 == v263)
                    {
                        v265 = v264 / 9;
                        if (v264 - v265 * 9 != v254) goto L_A6E68;
                        W32(g + 10988, 2);
                        goto L_A5B40;
                    }
                }
            L_A6E68:;
                n26 = n26 - 1;
            } while (n26 != 0);
        }
        L_A6E9C:;
        if (I32(g + 7824) == -1) goto L_A6144;
        W32(g + 10932, 1);
        goto L_A6144;
        L_A6EB4:;
        if (v102 > 1)
        {
            if (I32(g + 6872) > 2) goto L_A5BDC;
        }
        L_A6EC8:;
        v36 = I32(a3 + 124);
        goto L_A5C00;
        L_A6ED8:;
        v93 = v251;
        goto L_A5AF8;
        L_A7014:;
        if ((cr7 & 4) != 0)
        {
            if (v101 > 2) goto L_A69CC;
        }
        L_A7020:;
        W32(g + 11004, 2);
        goto L_A5BBC;
        L_A70D4:;
        v97 = v97 + 1;
        if (((I32(sp + 360) >> 28 & 15) & 2) == 0) goto L_A5B68;
        L_A70E4:;
        v97 = v97 + 1;
        if (v48 != v49) goto L_A5B6C;
        L_A70EC:;
        v97 = v97 + 1;
        if (v97 <= 2) goto L_A5B74;
        goto L_A65A8;
        L_A7260:;
        v216 = v216 + 1;
        goto L_A67F8;
        L_A72C4:;
        if (v127 != 0)
        {
            if (U8(sp + 256) != 0)
            {
                W32(g + 11008, 3);
                goto L_A5E10;
            }
            W32(g + 11008, 2);
            goto L_A5E10;
        }
        v284 = U8(sp + 256);
        if (v284 == 0)
        {
            W32(g + 11012, 5);
            goto L_A72E0;
        }
        W32(g + 11012, 6);
        L_A72E0:;
        if ((I32(a3 + 124) & 1) == 0) goto L_A5E10;
        if (v284 == 0) goto L_A5E10;
        v285 = v104;
        v286 = 0;
        if (v104 == 0)
        {
            v285 = v106;
            v286 = 9;
            if (v106 == 0)
            {
                v285 = v107;
                if (v107 == 0) goto L_A5E10;
                v286 = 18;
            }
        }
        if (v285 == 3)
        {
            v309 = v286 * 4 + 32;
            if (I32(g + v309 + 6760) == 3)
            {
                v310 = v286 * 4;
                v311 = 0;
                n33 = 7;
                v312 = v310 + g + 6764;
                do
                {
                    v313 = I32(v312);
                    if (v313 == 1)
                    {
                        v311 = v311 + 1;
                        goto L_A7804;
                    }
                    v127 = v127 + (v313 == 2 ? 1 : 0);
                L_A7804:;
                    v312 = v312 + 4;
                    n33 = n33 - 1;
                } while (n33 != 0);
                if (v311 != 6) goto L_A7338;
                if (v127 != 1) goto L_A7338;
                W32(g + 11040, v127);
                v285 = I32(g + v310 + 6760);
                if (v285 != 3) goto L_A7330;
            }
            if (I32(g + v309 + 6760) != 4) goto L_A7338;
            v305 = v286 * 4;
            goto L_A772C;
        }
        L_A7330:;
        if (v285 == 4) goto L_A7710;
        L_A7338:;
        if (I32(g + 11988) != 1) goto L_A5E10;
        if (I32(g + 11040) != 1) goto L_A5E10;
        v287 = 0;
        v288 = v286 * 4 + g + 6760;
        n29 = 9;
        do
        {
            v289 = v287 + (sp + 116);
            v290 = v288;
            v288 = v288 + 4;
            v287 = v287 + 4;
            W32(v289, I32(v290));
            n29 = n29 - 1;
        } while (n29 != 0);
        v291 = I32(a3);
        v292 = v291 / 9;
        v293 = sp + 112 + (v291 - v292 * 9) * 4;
        W32(v293 + 4, I32(v293 + 4) - 1);
        if (I32(sp + 116) == 3)
        {
            if (I32(sp + 120) != 1) goto L_A73DC;
            if (I32(sp + 124) != 1) goto L_A73DC;
            if (I32(sp + 128) != 1) goto L_A73DC;
            if (I32(sp + 132) != 1) goto L_A73DC;
            if (I32(sp + 136) != 1) goto L_A73DC;
            if (I32(sp + 140) != 1) goto L_A73DC;
            if (I32(sp + 144) != 1) goto L_A73DC;
            if (I32(sp + 148) != 3) goto L_A73DC;
            v107 = I32(g + 6832);
            W32(g + 11040, 0);
            W32(g + 11168, 2);
            goto L_A5E10;
        }
        L_A73DC:;
        v107 = I32(g + 6832);
        goto L_A5E10;
        L_A73E4:;
        if (I32(sp + 152) == I32(sp + 156))
        {
            if (I32(sp + 164) != I32(sp + 168)) goto L_A73F4;
            if (I32(sp + 176) != I32(sp + 180)) goto L_A73F4;
            if (I32(sp + 188) != I32(sp + 192)) goto L_A73F4;
            v302 = 0;
            v303 = 0;
            n31 = 7;
            do
            {
                v304 = v303 + g;
                v303 = v303 + 4;
                v302 = v302 + I32(v304 + 6868);
                n31 = n31 - 1;
            } while (n31 != 0);
            if (v302 != 0)
            {
                if (v302 != 14)
                {
                    W32(g + 10992, 2);
                    goto L_A5D08;
                }
                W32(g + 11076, 1);
                goto L_A5D08;
            }
            W32(g + 11080, 1);
            goto L_A5D08;
        }
        L_A73F4:;
        v294 = 0;
        n30 = 7;
        do
        {
            v295 = v294 + g;
            v294 = v294 + 4;
            if (I32(v295 + 6868) != 0)
            {
                if (U8(sp + 256) == 0)
                {
                    W32(g + 10976, 1);
                    goto L_A5D08;
                }
                W32(g + 10976, 2);
                goto L_A5D08;
            }
            n30 = n30 - 1;
        } while (n30 != 0);
        if (U8(sp + 256) == 0)
        {
            W32(g + 11016, 2);
            goto L_A5D08;
        }
        W32(g + 11016, 3);
        goto L_A5D08;
        L_A743C:;
        v19 = 2;
        L_A7440:;
        v20 = v19;
        goto L_A54CC;
        L_A7710:;
        v305 = v286 * 4;
        if (I32(g + v305 + 6792) != 3) goto L_A7338;
        L_A772C:;
        v306 = 0;
        v307 = v305 + g + 6764;
        n32 = 7;
        do
        {
            v308 = v307;
            v307 = v307 + 4;
            v306 = v306 + (I32(v308) == 1 ? 1 : 0);
            n32 = n32 - 1;
        } while (n32 != 0);
        if (v306 != 7) goto L_A7338;
        W32(g + 11040, 1);
        goto L_A7338;
    }

    public static void win_evaluate_split(int g, int a2, int a3)
    {
        int v1 = 0, v2 = 0, n1 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0;
        int v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, n2 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0;
        int v27 = 0, v28 = 0, v29 = 0, v30 = 0, cr1 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0;
        int sp = Enter(1136);
        v1 = I32(a3 + 4);
        if (v1 > 0)
        {
            v2 = 0;
            n1 = v1;
            do
            {
                v3 = a3 + v2;
                v2 = v2 + 12;
                v4 = I32(v3 + 8);
                v5 = sp + v4 * 4;
                if (v4 <= 33)
                {
                    W32(v5 + 112, I32(v5 + 112) + 1);
                }
                v6 = I32(v3 + 12);
                v7 = sp + v6 * 4;
                if (v6 <= 33)
                {
                    W32(v7 + 112, I32(v7 + 112) + 1);
                }
                v8 = I32(v3 + 16);
                v9 = sp + v8 * 4;
                if (v8 <= 33)
                {
                    W32(v9 + 112, I32(v9 + 112) + 1);
                }
                n1 = n1 - 1;
            } while (n1 != 0);
        }
        v10 = I32(a3 + 124);
        if (v10 == 2) goto L_A79C4;
        if (v10 == 4) goto L_A7A70;
        if (v10 == 1) goto L_A7B40;
        L_A7978:;
        Leave(1136);
        return;
        L_A79C4:;
        v11 = I32(a3);
        W32(a3 + 112, 0);
        if (I32(sp + v11 * 4 + 112) == 2)
        {
            W32(a3 + 100, 1);
        }
        W32(a3 + 120, 255);
        v12 = I32(g + 11924);
        if (v12 == 1)
        {
            W32(a3, I32(g + a2 * 400 + 396) & 0xFF);
            goto L_A7A0C;
        }
        if (v12 == 2)
        {
            v33 = I32(g + 11208);
            v34 = v33 % 256;
            W32(a3, v34);
            if (v34 <= 127) goto L_A7A0C;
            W32(a3, v34 - 128);
            goto L_A7A0C;
        }
        W32(a3, 255);
        L_A7A0C:;
        yaku_evaluate(g, a2, a3, -1);
        score_fu(g, a2, a3, -1);
        v13 = a3 + 112;
        v14 = I32(a3 + 104);
        v15 = a3 + 132;
        v16 = I32(a3 + 108);
        v17 = g;
        v18 = a2;
        L_A7A54:;
        v19 = score_points(v17, v18, v14, v16, v15, v13);
        W32(a3 + 116, v19);
        goto L_A7978;
        L_A7A70:;
        v20 = I32(a3);
        W32(a3 + 112, 1);
        if (I32(sp + v20 * 4 + 112) == 2)
        {
            W32(a3 + 100, 1);
        }
        v21 = I32(g + 11924);
        if (v21 == 1)
        {
            W32(a3, I32(g + a2 * 400 + 396) & 0xFF);
            goto L_A7AB4;
        }
        if (v21 == 2)
        {
            v37 = I32(g + 11208);
            v38 = v37 % 256;
            W32(a3, v38);
            if (v38 <= 127) goto L_A7AB4;
            W32(a3, v38 - 128);
            goto L_A7AB4;
        }
        W32(a3, 255);
        L_A7AB4:;
        yaku_evaluate(g, a2, a3, -1);
        score_fu(g, a2, a3, -1);
        v22 = 0;
        n2 = 34;
        v23 = sp + 112;
        W32(a3 + 108, 255);
        W32(a3 + 104, 255);
        goto L_A7B0C;
        L_A7B04:;
        v22 = v22 + 1;
        n2 = n2 - 1;
        if (n2 == 0) goto L_A7B24;
        L_A7B0C:;
        v24 = v23;
        v23 = v23 + 4;
        if (I32(v24) != 2) goto L_A7B04;
        W32(a3 + 120, v22);
        L_A7B24:;
        v13 = a3 + 112;
        v14 = I32(a3 + 104);
        v16 = I32(a3 + 108);
        v15 = a3 + 132;
        v17 = g;
        v18 = a2;
        goto L_A7A54;
        L_A7B40:;
        W32(a3 + 112, 0);
        v25 = I32(g + 11924);
        if (v25 == 1)
        {
            v26 = I32(g + a2 * 400 + 396) & 0xFF;
            goto L_A7B64;
        }
        v26 = 255;
        if (v25 == 2)
        {
            v39 = I32(g + 11208);
            v26 = v39 % 256;
            if (v26 <= 127) goto L_A7B64;
            v26 = v26 - 128;
        }
        L_A7B64:;
        v27 = 0;
        v28 = 0;
        L_A7B8C:;
        v29 = v28 + a3;
        v30 = v27;
        v28 = v28 + 12;
        if (U8(v27 + a3 + 92) == 0)
        {
            if (I32(v29 + 8) == v26) goto L_A7CF8;
            if (I32(v29 + 12) == v26) goto L_A7CF8;
            if (I32(v29 + 16) == v26) goto L_A7CF8;
        }
        L_A7BE0:;
        cr1 = Cmp(v27, 3);
        v27 = v27 + 1;
        if ((cr1 & 2) == 0) goto L_A7B8C;
        if (I32(a3 + 120) != v26) goto L_A7978;
        memcpy(sp + 248, a3, 752);
        W32(a3, v26);
        yaku_evaluate(g, a2, a3, -1);
        score_fu(g, a2, a3, -1);
        v31 = score_points(g, a2, I32(a3 + 104), I32(a3 + 108), a3 + 132, a3 + 112);
        W32(a3 + 116, v31);
        v32 = win_result_better(a3, sp + 248);
        if (v32 != 1) goto L_A7978;
        memcpy(a3, sp + 248, 752);
        goto L_A7978;
        L_A7CF8:;
        memcpy(sp + 248, a3, 752);
        W32(a3, v26);
        yaku_evaluate(g, a2, a3, v30);
        score_fu(g, a2, a3, v30);
        v35 = score_points(g, a2, I32(a3 + 104), I32(a3 + 108), a3 + 132, a3 + 112);
        W32(a3 + 116, v35);
        v36 = win_result_better(a3, sp + 248);
        if (v36 != 1) goto L_A7BE0;
        memcpy(a3, sp + 248, 752);
        goto L_A7BE0;
    }

    public static int win_check_special(int g, int a2, int a3, int a4, int a5, int a6, int a7, int a8)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0, n2 = 0, v4 = 0, v5 = 0, v6 = 0, n3 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, n4 = 0;
        int v11 = 0, v12 = 0, v13 = 0, v14 = 0, cr1 = 0, cr2 = 0, v15 = 0, n5 = 0, v16 = 0, v17 = 0, v18 = 0, cr3 = 0, v19 = 0, v20 = 0;
        int v21 = 0, v22 = 0, n6 = 0, v23 = 0, v24 = 0, v25 = 0, n7 = 0, v26 = 0, v27 = 0, v28 = 0, n8 = 0, v29 = 0, v30 = 0, v31 = 0;
        int v32 = 0, v33 = 0, v34 = 0, v35 = 0, n9 = 0, v36 = 0, v37 = 0, v38 = 0, cr4 = 0, v39 = 0, v40 = 0, v41 = 0, cr5 = 0, v42 = 0;
        int n10 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, n11 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0, v51 = 0, v52 = 0, v53 = 0, v54 = 0;
        int v55 = 0, v56 = 0, v57 = 0, v58 = 0, v59 = 0, v60 = 0, cr6 = 0, v61 = 0, v62 = 0, v63 = 0;
        int sp = Enter(512);
        v1 = 0;
        n1 = 7;
        do
        {
            v2 = v1 + (sp + 164);
            v1 = v1 + 12;
            W32(v2 + 8, 255);
            W32(v2, 255);
            W32(v2 + 4, 255);
            n1 = n1 - 1;
        } while (n1 != 0);
        v3 = 0;
        n2 = 34;
        do
        {
            v4 = v3 + a3;
            v5 = v3 + (sp + 248);
            v3 = v3 + 4;
            W32(v5, I32(v4));
            n2 = n2 - 1;
        } while (n2 != 0);
        v6 = 0;
        n3 = 13;
        do
        {
            v7 = v6 + (sp + 112);
            v6 = v6 + 4;
            W32(v7, 255);
            n3 = n3 - 1;
        } while (n3 != 0);
        if (a8 != 0)
        {
            W32(a8 + 52, 0);
        }
        v8 = 0;
        if (I32(sp + 248) > 0)
        {
            v8 = 1;
            W32(sp + 164, 0);
        }
        if (I32(sp + 280) > 0)
        {
            v8 = v8 + 1;
            W32(sp + 168, 8);
        }
        if (I32(sp + 284) > 0)
        {
            v8 = v8 + 1;
            W32(sp + 176, 9);
        }
        if (I32(sp + 316) > 0)
        {
            v8 = v8 + 1;
            W32(sp + 180, 17);
        }
        if (I32(sp + 320) > 0)
        {
            v8 = v8 + 1;
            W32(sp + 188, 18);
        }
        if (I32(sp + 352) > 0)
        {
            v8 = v8 + 1;
            W32(sp + 192, 26);
        }
        if (I32(sp + 356) > 0)
        {
            v8 = v8 + 1;
            W32(sp + 200, 27);
        }
        if (I32(sp + 360) > 0)
        {
            v8 = v8 + 1;
            W32(sp + 204, 28);
        }
        if (I32(sp + 364) > 0)
        {
            v8 = v8 + 1;
            W32(sp + 212, 29);
        }
        if (I32(sp + 368) > 0)
        {
            v8 = v8 + 1;
            W32(sp + 216, 30);
        }
        if (I32(sp + 372) > 0)
        {
            v8 = v8 + 1;
            W32(sp + 224, 31);
        }
        if (I32(sp + 376) > 0)
        {
            v8 = v8 + 1;
            W32(sp + 228, 32);
        }
        if (I32(sp + 380) > 0)
        {
            v8 = v8 + 1;
            W32(sp + 232, 33);
        }
        v9 = 255;
        v10 = 0;
        n4 = 6;
        if (v8 > 11) goto L_A80CC;
        goto L_A8278;
        L_A8078:;
        v11 = I32(v12 + 4);
        if (v11 != 255)
        {
            if (I32(sp + 112 + v11 * 4 + 136) == 2)
            {
                v9 = v11;
            }
        }
        v13 = I32(v12 + 8);
        if (v13 != 255)
        {
            if (I32(sp + 112 + v13 * 4 + 136) == 2) goto L_A8100;
        }
        v10 = v10 + 12;
        n4 = n4 - 1;
        if (n4 == 0) goto L_A810C;
        L_A80CC:;
        v12 = v10 + (sp + 164);
        v14 = I32(v12);
        if (v14 == 255) goto L_A8078;
        if (I32(sp + 112 + v14 * 4 + 136) != 2) goto L_A8078;
        v9 = v14;
        goto L_A8078;
        L_A8100:;
        v9 = v13;
        v10 = v10 + 12;
        n4 = n4 - 1;
        if (n4 != 0) goto L_A80CC;
        L_A810C:;
        cr1 = Cmp(v8, 13);
        if (v8 == 13) goto L_A8430;
        cr2 = Cmp(v9, 255);
        if (v9 == 255) goto L_A8278;
        v15 = sp + 248;
        n5 = 34;
        v16 = 0;
        do
        {
            v17 = v15;
            v18 = v16 >> 31;
            cr3 = Cmp(v16, 26);
            v15 = v15 + 4;
            if (I32(v17) == 0)
            {
                if ((cr3 & 4) != 0) goto L_A857C;
                v19 = (MulHi(v16, 0x38E38E39) >> 1) - v18;
                v20 = v16 - v19 * 9;
                if (v20 == 0) goto L_A857C;
                if (v20 == 8) goto L_A857C;
            }
            v16 = v16 + 1;
            n5 = n5 - 1;
        } while (n5 != 0);
        L_A8184:;
        if (a7 != 0)
        {
            if ((cr1 & 2) != 0)
            {
                if ((cr2 & 2) != 0) goto L_A8190;
                v22 = 0;
                n6 = 7;
                W32(a7 + 4, 7);
                do
                {
                    v23 = v22 + (sp + 164);
                    v24 = a7 + v22;
                    v22 = v22 + 12;
                    W32(v24 + 8, I32(v23));
                    W32(v24 + 12, I32(v23 + 4));
                    W32(v24 + 16, I32(v23 + 8));
                    n6 = n6 - 1;
                } while (n6 != 0);
                W8(a7 + 128, 1);
                W32(a7, a4);
                W32(a7 + 124, 4);
                W32(a7 + 120, v9);
                win_evaluate_split(g, a2, a7);
                v21 = 1;
                goto L_A8194;
            }
        }
        L_A8190:;
        v21 = 1;
        L_A8194:;
        return Leave(512, v21);
        L_A8278:;
        v25 = 0;
        n7 = 7;
        do
        {
            v26 = v25 + (sp + 164);
            v25 = v25 + 12;
            W32(v26 + 8, 255);
            W32(v26, 255);
            W32(v26 + 4, 255);
            n7 = n7 - 1;
        } while (n7 != 0);
        v27 = 0;
        v28 = 0;
        n8 = 34;
        v29 = sp + 248;
        v30 = 0;
        do
        {
            v31 = v30 + 4;
            v32 = v30;
            v33 = I32(v29);
            v29 = v29 + 4;
            if (v33 > 1)
            {
                v28 = v28 + 1;
                v30 = v30 + 12;
                W32(sp + 112 + v32 + 52, v27);
                W32(sp + 112 + v31 + 52, v27);
            }
            v27 = v27 + 1;
            n8 = n8 - 1;
        } while (n8 != 0);
        if (v28 <= 5) goto L_A855C;
        v34 = sp + 248;
        v35 = 0;
        n9 = 34;
        v36 = 0;
        goto L_A8324;
        L_A831C:;
        v35 = v35 + 1;
        n9 = n9 - 1;
        if (n9 == 0) goto L_A8354;
        L_A8324:;
        do
        {
            v37 = v34;
            v38 = v36 * 4;
            v34 = v34 + 4;
            if (I32(v37) != 1) goto L_A831C;
            W32(sp + v38 + 112, v35);
            v36 = v36 + 1;
            v35 = v35 + 1;
            n9 = n9 - 1;
        } while (n9 != 0);
        L_A8354:;
        cr4 = Cmp(v36, 0);
        if (v36 == 0) goto L_A8554;
        if ((cr4 & 4) != 0)
        {
            v39 = sp + 112;
            v40 = 0;
            do
            {
                v40 = v40 + 1;
                v41 = I32(v39);
                v39 = v39 + 4;
                if (a4 == v41)
                {
                    W8(a5, 1);
                    v63 = discard_contains(g, a2, a4);
                    if (v63 != -1) goto L_A8394;
                    W8(a6, 1);
                }
            L_A8394:;
                cr5 = Cmp(v40, v36);
                if (a8 != 0)
                {
                    W32(v41 * 4 + a8, 1);
                }
            } while ((cr5 & 2) == 0);
        }
        L_A83B0:;
        if (a7 == 0) goto L_A8588;
        if (v28 != 7) goto L_A8588;
        v42 = 0;
        n10 = 7;
        W32(a7 + 4, 7);
        do
        {
            v43 = v42 + (sp + 164);
            v44 = v42 + a7;
            v42 = v42 + 12;
            W32(v44 + 8, I32(v43));
            W32(v44 + 12, I32(v43 + 4));
            W32(v44 + 16, I32(v43 + 8));
            n10 = n10 - 1;
        } while (n10 != 0);
        W8(a7 + 128, 1);
        W32(a7, a4);
        W32(a7 + 124, 2);
        win_evaluate_split(g, a2, a7);
        v21 = 2;
        goto L_A8194;
        L_A8430:;
        cr2 = Cmp(v9, 255);
        if (v9 != 255) goto L_A8184;
        v45 = 0;
        v46 = 0;
        n11 = 6;
        do
        {
            v47 = v46 + (sp + 164);
            v48 = v45 * 4;
            v49 = I32(v47);
            if (v49 != 255)
            {
                v45 = v45 + 1;
                W32(sp + v48 + 112, v49);
            }
            v50 = I32(v47 + 4);
            v51 = v45 * 4;
            if (v50 != 255)
            {
                v45 = v45 + 1;
                W32(sp + v51 + 112, v50);
            }
            v52 = I32(v47 + 8);
            v53 = v45 * 4;
            if (v52 != 255)
            {
                v45 = v45 + 1;
                W32(sp + v53 + 112, v52);
            }
            v46 = v46 + 12;
            n11 = n11 - 1;
        } while (n11 != 0);
        if (v45 <= 0) goto L_A8184;
        L_A84C0:;
        v54 = 1;
        v55 = g;
        v56 = 1;
        v57 = a2;
        v58 = a4;
        v59 = I32(sp + 112);
        if (a4 == v59) goto L_A853C;
        L_A84F0:;
        do
        {
            v60 = v59 * 4;
            cr6 = Cmp(v56, v45);
            if (a8 != 0)
            {
                W32(v60 + a8, 1);
            }
            if ((cr6 & 8) == 0) goto L_A8184;
            v61 = v56 * 4;
            v54 = 1;
            v56 = v56 + 1;
            v55 = g;
            v57 = a2;
            v58 = a4;
            v59 = I32(v61 + (sp + 112));
        } while (a4 != v59);
        L_A853C:;
        W8(a5, v54);
        v62 = discard_contains(v55, v57, v58);
        if (v62 != -1) goto L_A84F0;
        W8(a6, v54);
        goto L_A84F0;
        L_A8554:;
        if (v28 == 7) goto L_A83B0;
        L_A855C:;
        v21 = -1;
        goto L_A8194;
        L_A857C:;
        v45 = 1;
        W32(sp + 112, v16);
        goto L_A84C0;
        L_A8588:;
        v21 = 2;
        goto L_A8194;
    }

    public static int win_check_standard(int g, int a2, int a3, int a4, int a5, int a6, int a7, int a8, int a9, int a10)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0, n2 = 0, v4 = 0, v5 = 0, v6 = 0, n3 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0;
        int v12 = 0, v13 = 0, v14 = 0, cr1 = 0, v15 = 0, n4 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, n5 = 0, v21 = 0, v22 = 0;
        int v23 = 0, v24 = 0, n6 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, n7 = 0, v34 = 0;
        int v35 = 0, v36 = 0, n8 = 0, v37 = 0, v38 = 0, v39 = 0, n9 = 0, v40 = 0, v41 = 0, v42 = 0, v43 = 0, cr2 = 0, v44 = 0, v45 = 0;
        int v46 = 0, v47 = 0, v48 = 0, v49 = 0, n10 = 0, v50 = 0, v51 = 0, v52 = 0, cr3 = 0, cr4 = 0, v53 = 0, v54 = 0, v55 = 0, v56 = 0;
        int v57 = 0, v58 = 0, v59 = 0, v60 = 0, v61 = 0, v62 = 0, v63 = 0, v64 = 0, v65 = 0, v66 = 0, v67 = 0, v68 = 0, v69 = 0, v70 = 0;
        int v71 = 0, v72 = 0, v73 = 0, v74 = 0, v75 = 0, n11 = 0, v76 = 0, v77 = 0, v78 = 0, cr5 = 0, v79 = 0, v80 = 0, v81 = 0, v82 = 0;
        int n12 = 0, v83 = 0, v84 = 0, v85 = 0, n13 = 0, v86 = 0, v87 = 0, v88 = 0, v89 = 0, v90 = 0, v91 = 0, v92 = 0, v93 = 0, v94 = 0;
        int v95 = 0, v96 = 0, v97 = 0, v98 = 0, v99 = 0, v100 = 0, v101 = 0, v102 = 0, v103 = 0, v104 = 0, v105 = 0, v106 = 0, v107 = 0, v108 = 0;
        int v109 = 0, n14 = 0, v110 = 0, v111 = 0, v112 = 0, v113 = 0, v114 = 0, v115 = 0, v116 = 0, v117 = 0, n15 = 0, v118 = 0, v119 = 0, v120 = 0;
        int v121 = 0, v122 = 0, n16 = 0, v123 = 0, v124 = 0, v125 = 0, v126 = 0, v127 = 0, n17 = 0, v128 = 0, v129 = 0, v130 = 0, v131 = 0, v132 = 0;
        int n18 = 0, v133 = 0, v134 = 0, v135 = 0, v136 = 0, v137 = 0, v138 = 0, v139 = 0, v140 = 0, v141 = 0, v142 = 0, v143 = 0, v144 = 0, v145 = 0;
        int n19 = 0, v146 = 0, v147 = 0, v148 = 0, v149 = 0, v150 = 0, v151 = 0, v152 = 0, n20 = 0, v153 = 0, v154 = 0, v155 = 0, v156 = 0, v157 = 0;
        int n21 = 0, v158 = 0, v159 = 0, v160 = 0, v161 = 0, v162 = 0, v163 = 0, v164 = 0, n22 = 0, v165 = 0, v166 = 0, v167 = 0, v168 = 0, v169 = 0;
        int v170 = 0, n23 = 0, v171 = 0, v172 = 0, v173 = 0, v174 = 0;
        int sp = Enter(2048);
        v1 = 0;
        W32(sp + 1872, a7);
        W32(sp + 1876, a8);
        n1 = 7;
        do
        {
            v2 = v1 + (sp + 292);
            v1 = v1 + 12;
            W32(v2 + 8, 255);
            W32(v2, 255);
            W32(v2 + 4, 255);
            n1 = n1 - 1;
        } while (n1 != 0);
        v3 = 0;
        n2 = 34;
        do
        {
            v4 = v3 + a3;
            v5 = v3 + (sp + 568);
            v3 = v3 + 4;
            W32(v5, I32(v4));
            n2 = n2 - 1;
        } while (n2 != 0);
        v6 = 0;
        n3 = 13;
        do
        {
            v7 = v6 + (sp + 240);
            v6 = v6 + 4;
            W32(v7, 255);
            n3 = n3 - 1;
        } while (n3 != 0);
        if (a9 != 0)
        {
            W8(a9, 1);
        }
        v8 = 0;
        v9 = 0;
        v10 = 0;
        v11 = 0;
        v12 = 0;
        v13 = 0;
        v14 = 0;
        cr1 = Cmp(0, 0);
        W32(sp + 200, 0);
        L_A86D0:;
        if ((cr1 & 8) == 0) goto L_A86DC;
        L_A86D4:;
        if (v10 == 1) goto L_A896C;
        L_A86DC:;
        if (v8 <= 33)
        {
            if ((uint)v11 > 4U) goto L_A86D0;
            switch (v11 & 7)
            {
                case 0:
                    v59 = v8 * 4;
                    W64(sp + 1888, (long)(sp + 112));
                    v60 = sp + 112 + v59;
                    v61 = I32(v60 + 456);
                    if (v61 != 0) goto L_A8FA4;
                    v8 = v8 + 1;
                    goto L_A86D0;
                case 1:
                    v66 = v8 + 1;
                    v67 = sp + 112 + v8 * 4;
                    v68 = v8 + 2;
                    v69 = sp + 112 + v66 * 4;
                    W32(v67 + 456, I32(v67 + 456) - 1);
                    v70 = v12 * 12;
                    v71 = I32(v69 + 456);
                    v72 = sp + 112 + v68 * 4;
                    W64(sp + 1888, (long)(sp + 112));
                    W32(v69 + 456, v71 - 1);
                    v73 = I32(v72 + 456);
                    v74 = sp + 112 + v9 * 4;
                    v9 = v9 + 1;
                    cr1 = Cmp(v9, 0);
                    v12 = v12 + 1;
                    v11 = 0;
                    W32(sp + 112 + v70 + 180, v8);
                    W32(v72 + 456, v73 - 1);
                    W32(sp + 112 + v70 + 184, (short)v66);
                    W32(v74 + 48, 1);
                    W32(sp + 112 + v70 + 188, (short)v68);
                    W32(v74 + 88, v8);
                    goto L_A86D0;
                case 2:
                    v62 = v12 * 12;
                    v63 = sp + 112 + v8 * 4;
                    v64 = sp + 112 + v9 * 4;
                    v9 = v9 + 1;
                    W64(sp + 1888, (long)(sp + 112));
                    v65 = I32(v63 + 456);
                    cr1 = Cmp(v9, 0);
                    v12 = v12 + 1;
                    v11 = 0;
                    W32(sp + 112 + v62 + 188, v8);
                    W32(v63 + 456, v65 - 3);
                    W32(sp + 112 + v62 + 184, v8);
                    W32(v64 + 48, 0);
                    W32(v64 + 88, v8);
                    W32(sp + 112 + v62 + 180, v8);
                    goto L_A86D0;
                case 3:
                    goto L_A86E4;
                case 4:
                    goto L_A8DA4;
            }
            Leave(2048); return 0;
        }
        L_A86E4:;
        v15 = 0;
        n4 = 7;
        do
        {
            v16 = v15 + (sp + 292);
            v17 = v15 + (sp + 376);
            v15 = v15 + 12;
            v18 = I32(v16);
            v19 = I32(v16 + 4);
            W32(v17 + 8, I32(v16 + 8));
            W32(v17, v18);
            W32(v17 + 4, v19);
            n4 = n4 - 1;
        } while (n4 != 0);
        W64(sp + 1888, (long)(sp + 112));
        W64(sp + 1880, (long)a2);
        melds_parse(g, a2, sp + 460);
        v20 = 0;
        n5 = 7;
        do
        {
            v21 = (int)I64(sp + 1888);
            v22 = v20 + v21;
            v20 = v20 + 1;
            W8(v22, 0);
            n5 = n5 - 1;
        } while (n5 != 0);
        v23 = I32(sp + 564);
        if (v23 == 0) goto L_A9088;
        if (v23 <= 0) goto L_A9088;
        v24 = v12 + v21;
        n6 = v23;
        v25 = sp + 484;
        v26 = v12 * 12 + (sp + 292);
        do
        {
            v27 = v25;
            v28 = v26;
            v29 = v24;
            v25 = v25 + 16;
            v26 = v26 + 12;
            v24 = v24 + 1;
            v30 = I32(v27);
            v31 = I32(v27 + 4);
            W32(v28 + 8, I32(v27 + 8));
            W32(v28, v30);
            W32(v28 + 4, v31);
            W8(v29, 1);
            n6 = n6 - 1;
        } while (n6 != 0);
        v32 = v12 + v23;
        L_A87E0:;
        if (v32 <= 2) goto L_A8D60;
        v33 = 0;
        W64(sp + 1896, (long)(sp + 704));
        n7 = 34;
        do
        {
            v34 = v33 + (sp + 568);
            v35 = v33 + (int)I64(sp + 1896);
            v33 = v33 + 4;
            W32(v35, I32(v34));
            n7 = n7 - 1;
        } while (n7 != 0);
        v36 = 0;
        n8 = 7;
        do
        {
            v37 = v36 + (sp + 132);
            v36 = v36 + 4;
            W32(v37, 255);
            n8 = n8 - 1;
        } while (n8 != 0);
        v38 = 0;
        v39 = 0;
        n9 = 34;
        v40 = 0;
        W32(sp + 128, 255);
        W32(sp + 120, 255);
        W32(sp + 124, 255);
        do
        {
            v41 = v40 + (sp + 568);
            v42 = I32(v41);
            if (v42 > 1)
            {
                v43 = v39 * 4;
                v39 = v39 + 1;
                W32(v41, v42 - 2);
                W32(sp + 112 + v43 + 20, v38);
            }
            v38 = v38 + 1;
            v40 = v40 + 4;
            n9 = n9 - 1;
        } while (n9 != 0);
        cr2 = Cmp(v32, 4);
        if (v32 == 4) goto L_A8C20;
        L_A88B8:;
        if (v39 != 0) goto L_A91E0;
        v44 = 0;
        if (v32 == 3) goto L_A8C30;
        v45 = I32(sp + 120);
        v46 = 0;
        v47 = sp + 568;
        do
        {
            if (I32(v47) != 0)
            {
                if (v13 > 0)
                {
                    v48 = 1;
                    v49 = sp + 240;
                    n10 = v13;
                    do
                    {
                        v50 = v49;
                        v49 = v49 + 4;
                        v51 = I32(v50) ^ v46;
                        v48 = (v51 >> 31) - (v51 >> 31 ^ v51) >> 31 & v48;
                        n10 = n10 - 1;
                    } while (n10 != 0);
                    if ((v48 & 0xFF) == 0) goto L_A8954;
                }
                v52 = v13 * 4;
                v13 = v13 + 1;
                v45 = v46;
                v44 = 1;
                W32(sp + 112 + v52 + 128, v46);
            }
        L_A8954:;
            cr3 = Cmp(v46, 33);
            v47 = v47 + 4;
            v46 = v46 + 1;
        } while ((cr3 & 2) == 0);
        W32(sp + 120, v45);
        goto L_A8C30;
        L_A896C:;
        cr4 = Cmp(v13, 0);
        if (v13 == 0)
        {
            v57 = -1;
            if ((v14 & 0xFF) != 0) goto L_A89CC;
            goto L_A89D0;
        }
        if ((cr4 & 4) != 0)
        {
            v53 = I32(sp + 1876);
            v54 = sp + 240;
            v55 = 0;
            do
            {
                v56 = I32(v54);
                if (v56 != 255)
                {
                    if (a4 == v56)
                    {
                        W8(a5, 1);
                        v58 = discard_contains(g, a2, v56);
                        if (v58 != -1) goto L_A89A4;
                        W8(a6, 1);
                    }
                L_A89A4:;
                    if (v53 != 0)
                    {
                        W32(v56 * 4 + I32(sp + 1876), 1);
                    }
                }
                v55 = v55 + 1;
                v54 = v54 + 4;
            } while (v13 != v55);
        }
        L_A89CC:;
        v57 = 1;
        L_A89D0:;
        return Leave(2048, v57);
        L_A8C20:;
        if (v39 != 1) goto L_A88B8;
        v13 = 0;
        v44 = 1;
        L_A8C30:;
        if (a9 == 0) goto L_A8D1C;
        if ((v44 & 0xFF) == 0) goto L_A8D1C;
        v75 = 0;
        n11 = 7;
        do
        {
            v76 = I32(v75 + (sp + 132));
            if (v76 != 255)
            {
                if (a10 == v76)
                {
                    W8(a9, 0);
                }
            }
            v75 = v75 + 4;
            n11 = n11 - 1;
        } while (n11 != 0);
        v77 = 0;
        do
        {
            v78 = I32(v77 + (sp + 120));
            if (v78 != 255)
            {
                if (a10 == v78)
                {
                    W8(a9, 0);
                }
            }
            cr5 = Cmp(v77, 8);
            v77 = v77 + 4;
        } while ((cr5 & 2) == 0);
        v79 = sp + 296;
        L_A8CD4:;
        v80 = I32(v79 - 4);
        if (v80 != 255)
        {
            if (v80 == a10) goto L_A91C8;
            v81 = v79;
            if (I32(v79) == a10) goto L_A91CC;
            if (I32(v81 + 4) == a10) goto L_A91CC;
        }
        L_A8D10:;
        v79 = v79 + 12;
        if (v79 != sp + 380) goto L_A8CD4;
        L_A8D1C:;
        if (I32(sp + 1872) != 0)
        {
            if ((cr2 & 2) != 0)
            {
                if (v39 != 1) goto L_A8D2C;
                win_result_clear(sp + 1120);
                v108 = 0;
                v109 = 0;
                n14 = 4;
                W32(sp + 1124, v32);
                do
                {
                    v110 = v109 + (sp + 292);
                    v111 = v109 + (sp + 1120);
                    v112 = v108 + (int)I64(sp + 1888);
                    v113 = v108 + (sp + 1120);
                    v108 = v108 + 1;
                    v114 = U8(v112);
                    v109 = v109 + 12;
                    v115 = I32(v110);
                    v116 = I32(v110 + 4);
                    W32(v111 + 16, I32(v110 + 8));
                    W8(v113 + 92, v114);
                    W32(v111 + 8, v115);
                    W32(v111 + 12, v116);
                    n14 = n14 - 1;
                } while (n14 != 0);
                v117 = 0;
                n15 = 70;
                W32(sp + 1240, I32(sp + 132));
                W8(sp + 1248, 1);
                W32(sp + 1120, a4);
                W32(sp + 1244, 1);
                do
                {
                    v118 = v117 + g;
                    v119 = v117 + (sp + 840);
                    v117 = v117 + 4;
                    W32(v119, I32(v118 + 10920));
                    n15 = n15 - 1;
                } while (n15 != 0);
                v120 = I32(sp + 1872);
                win_evaluate_split(g, (int)I64(sp + 1880), sp + 1120);
                v121 = win_result_better(v120, sp + 1120);
                v122 = 0;
                n16 = 70;
                if (v121 == 1)
                {
                    v14 = 1;
                    memcpy(v120, sp + 1120, 752);
                    goto L_A8D2C;
                }
                do
                {
                    v123 = v122 + (sp + 840);
                    v124 = g + v122;
                    v122 = v122 + 4;
                    W32(v124 + 10920, I32(v123));
                    n16 = n16 - 1;
                } while (n16 != 0);
                v14 = 1;
            }
        }
        L_A8D2C:;
        v82 = 0;
        n12 = 34;
        do
        {
            v83 = v82 + (sp + 568);
            v84 = v82 + (int)I64(sp + 1896);
            v82 = v82 + 4;
            W32(v83, I32(v84));
            n12 = n12 - 1;
        } while (n12 != 0);
        v8 = 34;
        L_A8D60:;
        v85 = 0;
        n13 = 7;
        do
        {
            v86 = v85 + (sp + 376);
            v87 = v85 + (sp + 292);
            v85 = v85 + 12;
            v88 = I32(v86);
            v89 = I32(v86 + 4);
            W32(v87 + 8, I32(v86 + 8));
            W32(v87, v88);
            W32(v87 + 4, v89);
            n13 = n13 - 1;
        } while (n13 != 0);
        v10 = 1;
        v11 = 4;
        L_A8DA4:;
        v9 = v9 - 1;
        cr1 = Cmp(v9, 0);
        if (v9 < 0) goto L_A86D4;
        W64(sp + 1888, (long)(sp + 112));
        v90 = sp + 112 + v9 * 4;
        v8 = I32(v90 + 88);
        if (I32(v90 + 48) != 0)
        {
            v98 = v8 + 1;
            v99 = sp + 112 + v8 * 4;
            v12 = v12 - 1;
            v100 = sp + 112 + v98 * 4;
            v101 = v12 * 12;
            W32(v99 + 456, I32(v99 + 456) + 1);
            v102 = sp + 112 + v8 * 4 + 8;
            W32(v100 + 456, I32(v100 + 456) + 1);
            v103 = I32(v102 + 456);
            v8 = v98;
            v11 = 0;
            W32(sp + 112 + v101 + 188, 255);
            W32(v102 + 456, v103 + 1);
            W32(sp + 112 + v101 + 184, 255);
            W32(sp + 112 + v101 + 180, 255);
            goto L_A86D0;
        }
        v12 = v12 - 1;
        v91 = v8 * 4;
        v92 = v12 * 12;
        v93 = sp + 112 + v91;
        v94 = I32(v93 + 456);
        W32(sp + 112 + v92 + 188, 255);
        W32(v93 + 456, v94 + 3);
        W32(sp + 112 + v92 + 184, 255);
        W32(sp + 112 + v92 + 180, 255);
        if (v8 > 26) goto L_A86D0;
        v95 = sequence_possible(sp + 568, v8, 0);
        v96 = v8 + 1;
        if (v95 <= 2)
        {
            if (I32(v93 + 456) <= 2)
            {
                if (I32(sp + 112 + v96 * 4 + 456) <= 2) goto L_A8F98;
            }
        }
        v97 = v8 / 9;
        if (v8 - v97 * 9 > 6) goto L_A8F98;
        if (I32(sp + 112 + v91 + 456) <= 0) goto L_A8F98;
        if (I32(sp + 112 + v96 * 4 + 456) <= 0) goto L_A8F98;
        if (I32(sp + 112 + v91 + 464) <= 0) goto L_A8F98;
        L_A8EEC:;
        v11 = 1;
        goto L_A86D0;
        L_A8F98:;
        v8 = v96;
        v11 = 0;
        goto L_A86D0;
        L_A8FA4:;
        if (v8 <= 26) goto L_A8FD8;
        if (v61 <= 2) goto L_A8FBC;
        L_A8FB4:;
        v11 = 2;
        goto L_A86D0;
        L_A8FBC:;
        sequence_possible(sp + 568, v8, 0);
        v104 = v8 + 1;
        L_A8FD0:;
        v8 = v104;
        goto L_A86D0;
        L_A8FD8:;
        v105 = sequence_possible(sp + 568, v8, 0);
        if (v105 > 2)
        {
            v106 = I32(v60 + 456);
            if (v106 > 2) goto L_A8FB4;
            v104 = v8 + 1;
            goto L_A901C;
        }
        v106 = I32(v60 + 456);
        if (v106 > 2) goto L_A8FB4;
        v104 = v8 + 1;
        if (I32(sp + 112 + v104 * 4 + 456) <= 2) goto L_A8FD0;
        L_A901C:;
        v107 = v8 / 9;
        if (v8 - v107 * 9 > 6) goto L_A8FD0;
        if (v106 <= 0) goto L_A8FD0;
        if (I32(sp + 112 + v104 * 4 + 456) <= 0) goto L_A8FD0;
        if (I32(sp + 112 + v59 + 464) > 0) goto L_A8EEC;
        goto L_A8FD0;
        L_A9088:;
        v32 = v12;
        goto L_A87E0;
        L_A91C8:;
        v81 = v79;
        L_A91CC:;
        if (I32(v81) == v80) goto L_A8D10;
        W8(a9, 0);
        goto L_A8D10;
        L_A91E0:;
        if (v39 != 1)
        {
            v44 = 0;
            if (v39 != 2) goto L_A8C30;
            if (v13 <= 0) goto L_A92AC;
            v125 = I32(sp + 132);
            v126 = 1;
            v127 = sp + 240;
            n17 = v13;
            do
            {
                v128 = v127;
                v127 = v127 + 4;
                v129 = I32(v128) ^ v125;
                v126 = (v129 >> 31) - (v129 >> 31 ^ v129) >> 31 & v126;
                n17 = n17 - 1;
            } while (n17 != 0);
            if ((v126 & 0xFF) != 0) goto L_A92B0;
        L_A9244:;
            v130 = I32(sp + 136);
            v131 = 1;
            v132 = sp + 240;
            n18 = v13;
            do
            {
                v133 = v132;
                v132 = v132 + 4;
                v134 = I32(v133) ^ v130;
                v131 = (v134 >> 31) - (v134 >> 31 ^ v134) >> 31 & v131;
                n18 = n18 - 1;
            } while (n18 != 0);
            if ((v131 & 0xFF) == 0) goto L_A92EC;
            goto L_A92D4;
        L_A92AC:;
            v125 = I32(sp + 132);
        L_A92B0:;
            v135 = v13 * 4;
            v13 = v13 + 1;
            W32(sp + 112 + v135 + 128, v125);
            if (v13 > 0) goto L_A9244;
            v130 = I32(sp + 136);
        L_A92D4:;
            v136 = v13 * 4;
            v13 = v13 + 1;
            W32(sp + 112 + v136 + 128, v130);
        L_A92EC:;
            v44 = 1;
            W32(sp + 120, v125);
            W32(sp + 124, v130);
            goto L_A8C30;
        }
        v137 = 0;
        v44 = 0;
        L_A930C:;
        v138 = v137 * 4;
        v139 = v137 + 1;
        v140 = I32(sp + 112 + v138 + 456);
        if (v140 == 0) goto L_A93EC;
        v141 = v137 / 9;
        v142 = v137 - v141 * 9;
        if (v142 > 7) goto L_A93EC;
        v143 = v139 * 4;
        if (I32(sp + 112 + v143 + 456) <= 0) goto L_A94C8;
        if (v142 != 0) goto L_A9424;
        v144 = v137 + 2;
        if (v13 <= 0) goto L_A93FC;
        v144 = v137 + 2;
        v145 = 1;
        n19 = v13;
        v146 = sp + 240;
        do
        {
            v147 = v146;
            v146 = v146 + 4;
            v148 = I32(v147) ^ v144;
            v145 = (v148 >> 31) - (v148 >> 31 ^ v148) >> 31 & v145;
            n19 = n19 - 1;
        } while (n19 != 0);
        L_A93B8:;
        if ((v145 & 0xFF) != 0) goto L_A93FC;
        L_A93C4:;
        v149 = sp + 112 + v143;
        W32(sp + 112 + v138 + 456, v140 - 1);
        W32(v149 + 456, I32(v149 + 456) - 1);
        L_A93EC:;
        if (v139 > 26) goto L_A8C30;
        v137 = v139;
        goto L_A930C;
        L_A93FC:;
        v150 = v13 * 4;
        v13 = v13 + 1;
        v44 = 1;
        W32(sp + 120, v137);
        W32(sp + 124, v139);
        W32(sp + 112 + v150 + 128, v144);
        goto L_A93C4;
        L_A9424:;
        if (v142 == 7)
        {
            v144 = v137 - 1;
            if (v13 <= 0) goto L_A93FC;
            v144 = v137 - 1;
            v145 = 1;
            n23 = v13;
            v171 = sp + 240;
            do
            {
                v172 = v171;
                v171 = v171 + 4;
                v173 = I32(v172) ^ v144;
                v145 = (v173 >> 31) - (v173 >> 31 ^ v173) >> 31 & v145;
                n23 = n23 - 1;
            } while (n23 != 0);
            goto L_A93B8;
        }
        v151 = v137 - 1;
        if (v13 <= 0) goto L_A9574;
        v151 = v137 - 1;
        v152 = 1;
        n20 = v13;
        v153 = sp + 240;
        do
        {
            v154 = v153;
            v153 = v153 + 4;
            v155 = I32(v154) ^ v151;
            v152 = (v155 >> 31) - (v155 >> 31 ^ v155) >> 31 & v152;
            n20 = n20 - 1;
        } while (n20 != 0);
        if ((v152 & 0xFF) != 0) goto L_A9574;
        L_A947C:;
        v156 = v137 + 2;
        v157 = 1;
        n21 = v13;
        v158 = sp + 240;
        do
        {
            v159 = v158;
            v158 = v158 + 4;
            v160 = I32(v159) ^ v156;
            v157 = (v160 >> 31) - (v160 >> 31 ^ v160) >> 31 & v157;
            n21 = n21 - 1;
        } while (n21 != 0);
        if ((v157 & 0xFF) == 0) goto L_A95B0;
        goto L_A9598;
        L_A94C8:;
        if (v142 > 6) goto L_A93EC;
        v161 = v137 + 2;
        v162 = v161 * 4;
        if (I32(sp + 112 + v162 + 456) <= 0) goto L_A93EC;
        if (v13 <= 0) goto L_A960C;
        v163 = 1;
        v164 = sp + 240;
        n22 = v13;
        do
        {
            v165 = v164;
            v164 = v164 + 4;
            v166 = I32(v165) ^ v139;
            v163 = (v166 >> 31) - (v166 >> 31 ^ v166) >> 31 & v163;
            n22 = n22 - 1;
        } while (n22 != 0);
        if ((v163 & 0xFF) != 0) goto L_A960C;
        L_A953C:;
        v167 = sp + 112 + v162;
        v44 = 1;
        W32(sp + 120, v137);
        W32(sp + 112 + v138 + 456, v140 - 1);
        v168 = I32(v167 + 456);
        W32(sp + 124, v161);
        W32(v167 + 456, v168 - 1);
        goto L_A93EC;
        L_A9574:;
        v169 = v13 * 4;
        v13 = v13 + 1;
        v156 = v137 + 2;
        W32(sp + 112 + v169 + 128, v151);
        if (v13 > 0) goto L_A947C;
        L_A9598:;
        v170 = v13 * 4;
        v13 = v13 + 1;
        W32(sp + 112 + v170 + 128, v156);
        L_A95B0:;
        v44 = 1;
        W32(sp + 120, v137);
        W32(sp + 124, v139);
        goto L_A93C4;
        L_A960C:;
        v174 = v13 * 4;
        v13 = v13 + 1;
        W32(sp + 112 + v174 + 128, v139);
        goto L_A953C;
    }

    public static void tenpai_furiten_update(int g, int a2)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, n2 = 0, v6 = 0, v7 = 0, n3 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0;
        int n4 = 0, v12 = 0, v13 = 0, v14 = 0, v15 = 0, n5 = 0, v16 = 0, v17 = 0, v18 = 0, n6 = 0, v19 = 0;
        int sp = Enter(224);
        W8(sp + 129, 0);
        W8(sp + 128, 0);
        if (I32(g + a2 * 48 + 7040) != 0)
        {
            v1 = a2 + 11904;
            if (U8(g + v1 + 12) == 0)
            {
                n1 = 34;
                v2 = a2 * 400;
                v3 = g + v2 + 584;
                do
                {
                    v4 = v3;
                    v3 = v3 + 4;
                    W32(v4, 0);
                    n1 = n1 - 1;
                } while (n1 != 0);
                v5 = 0;
                n2 = 34;
                do
                {
                    v6 = g + v5;
                    v5 = v5 + 4;
                    W32(v6 + 6760, 0);
                    n2 = n2 - 1;
                } while (n2 != 0);
                v7 = g + v2 + 320;
                n3 = 13;
                do
                {
                    v8 = v7;
                    v7 = v7 + 4;
                    v9 = I32(v8);
                    if (v9 != 255)
                    {
                        v10 = g + (v9 & 255) * 4 + 6752;
                        W32(v10 + 8, I32(v10 + 8) + 1);
                    }
                    n3 = n3 - 1;
                } while (n3 != 0);
                v11 = 0;
                n4 = 34;
                do
                {
                    v12 = g + v11;
                    v11 = v11 + 4;
                    W32(v12 + 6896, 0);
                    n4 = n4 - 1;
                } while (n4 != 0);
                v13 = g + v2 + 584;
                v14 = v13;
                v15 = win_check_special(g, a2, g + 6760, -1, sp + 128, sp + 129, 0, v13);
                n5 = 34;
                goto L_A97B4;
            L_A97B0:;
                n5 = n5 - 1;
                if (n5 == 0)
                {
                    v17 = 0;
                    goto L_A97CC;
                }
            L_A97B4:;
                v16 = v13;
                v13 = v13 + 4;
                if (I32(v16) != 1) goto L_A97B0;
                v17 = 1;
            L_A97CC:;
                if (v15 == 1) goto L_A9878;
                win_check_standard(g, a2, g + 6760, -1, sp + 128, sp + 129, 0, v14, 0, 0);
                v18 = g + v2 + 584;
                n6 = 34;
                goto L_A981C;
            L_A9818:;
                n6 = n6 - 1;
                if (n6 == 0) goto L_A9878;
            L_A981C:;
                v19 = v18;
                v18 = v18 + 4;
                if (I32(v19) != 1) goto L_A9818;
                W8(g + v1 + 12, 1);
            }
        }
        L_A9840:;
        Leave(224);
        return;
        L_A9878:;
        if (v17 == 0) goto L_A9840;
        W8(g + v1 + 12, 1);
        goto L_A9840;
    }

    public static int riichi_options(int g, int a2)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, n2 = 0, v6 = 0, v7 = 0, n3 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0;
        int v12 = 0, v13 = 0, n4 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, cr1 = 0, v19 = 0, n5 = 0, v20 = 0, v21 = 0, v22 = 0;
        int v23 = 0, v24 = 0, v25 = 0, v26 = 0, cr2 = 0, v27 = 0, v28 = 0, cr3 = 0, v29 = 0, n6 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0;
        int v34 = 0, v35 = 0, v36 = 0, cr4 = 0, v37 = 0, n7 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0, v43 = 0, v44 = 0, v45 = 0;
        int cr5 = 0, v46 = 0, n8 = 0, v47 = 0, v48 = 0, n9 = 0, v49 = 0, v50 = 0, v51 = 0, v52 = 0;
        int sp = Enter(272);
        W32(g + 7240, 0xFFFF);
        W32(g + 11912, 1);
        if (I32(g + a2 * 48 + 7040) != 0) goto L_A9CF8;
        if (I32(g + 12164) == 0) goto L_A9CDC;
        L_A9938:;
        v1 = a2 * 400;
        n1 = 4;
        v2 = g + v1 + 400;
        do
        {
            v3 = v2;
            v2 = v2 + 20;
            v4 = I32(v3);
            if ((v4 & 0xFF) != 255)
            {
                if ((v4 & 0xF) != 3) goto L_A9CF8;
            }
            n1 = n1 - 1;
        } while (n1 != 0);
        if (I32(g + v1 + 392) <= 999) goto L_A9CF8;
        v5 = 0;
        n2 = 34;
        do
        {
            v6 = g + v5;
            v5 = v5 + 4;
            W32(v6 + 6760, 0);
            n2 = n2 - 1;
        } while (n2 != 0);
        v7 = g + v1 + 320;
        n3 = 13;
        do
        {
            v8 = v7;
            v7 = v7 + 4;
            v9 = I32(v8);
            if (v9 != 255)
            {
                v10 = g + (v9 & 255) * 4 + 6752;
                W32(v10 + 8, I32(v10 + 8) + 1);
            }
            n3 = n3 - 1;
        } while (n3 != 0);
        v11 = I32(g + v1 + 396);
        if (v11 != 255)
        {
            v12 = g + (v11 & 255) * 4 + 6752;
            W32(v12 + 8, I32(v12 + 8) + 1);
        }
        v13 = 0;
        n4 = 34;
        do
        {
            v14 = g + v13;
            v13 = v13 + 4;
            W32(v14 + 6896, 0);
            n4 = n4 - 1;
        } while (n4 != 0);
        v15 = g + 6760;
        v16 = 0;
        v17 = v15;
        v18 = 0;
        W8(sp + 129, 0);
        W8(sp + 128, 0);
        do
        {
            if (I32(v17) != 255)
            {
                cr1 = Cmp(v16, 13);
                if (v16 == 13)
                {
                    v19 = 19;
                    goto L_A9A88;
                }
                v19 = v16;
            L_A9A88:;
                n5 = 34;
                v20 = g + v1 + 584;
                v21 = I32(g + (a2 * 100 + v19) * 4 + 320) & 0xFF;
                v22 = v21 * 4;
                v23 = g + v22 + 6752;
                W32(v23 + 8, I32(v23 + 8) - 1);
                do
                {
                    v24 = v20;
                    v20 = v20 + 4;
                    W32(v24, 0);
                    n5 = n5 - 1;
                } while (n5 != 0);
                if ((cr1 & 2) == 0)
                {
                    v21 = -1;
                }
                v25 = win_check_special(g, a2, v15, v21, sp + 128, sp + 129, 0, 0);
                if (v25 != -1)
                {
                    W32(g + v22 + 6896, 1);
                    if (v25 == 1)
                    {
                        v18 = 1;
                        goto L_A9B2C;
                    }
                    if (v25 == 2)
                    {
                        v18 = 2;
                    }
                }
            L_A9B2C:;
                v26 = g + v22 + 6752;
                W32(v26 + 8, I32(v26 + 8) + 1);
            }
            cr2 = Cmp(v16, 13);
            v17 = v17 + 4;
            v16 = v16 + 1;
        } while ((cr2 & 2) == 0);
        if (v18 == 1) goto L_A9D80;
        v27 = v15;
        v28 = 0;
        do
        {
            if (I32(v27) != 255)
            {
                cr3 = Cmp(v28, 13);
                if (v28 == 13)
                {
                    v29 = 19;
                    goto L_A9B94;
                }
                v29 = v28;
            L_A9B94:;
                n6 = 34;
                v30 = g + v1 + 584;
                v31 = I32(g + (a2 * 100 + v29) * 4 + 320) & 0xFF;
                v32 = v31 * 4;
                v33 = g + v32 + 6752;
                W32(v33 + 8, I32(v33 + 8) - 1);
                do
                {
                    v34 = v30;
                    v30 = v30 + 4;
                    W32(v34, 0);
                    n6 = n6 - 1;
                } while (n6 != 0);
                if ((cr3 & 2) == 0)
                {
                    v31 = -1;
                }
                v35 = win_check_standard(g, a2, v15, v31, sp + 128, sp + 129, 0, 0, 0, 0);
                if (v35 != -1)
                {
                    v18 = 3;
                    W32(g + v32 + 6896, 1);
                }
                v36 = g + v32 + 6752;
                W32(v36 + 8, I32(v36 + 8) + 1);
            }
            cr4 = Cmp(v28, 13);
            v27 = v27 + 4;
            v28 = v28 + 1;
        } while ((cr4 & 2) == 0);
        if (v18 == 1) goto L_A9D80;
        if (I32(g + 12044) == 1) goto L_A9D98;
        L_A9C70:;
        W32(g + 7240, 0xFFFF);
        if (v18 == 0) goto L_A9CF8;
        L_A9C84:;
        v37 = 0;
        n7 = 34;
        goto L_A9C98;
        L_A9C94:;
        n7 = n7 - 1;
        if (n7 == 0) goto L_A9CB4;
        L_A9C98:;
        v38 = g + v37;
        v37 = v37 + 4;
        v39 = I32(v38 + 6896);
        if (v39 == 0) goto L_A9C94;
        W32(g + 7240, v39);
        L_A9CB4:;
        v40 = U8(sp + 129);
        if (U8(sp + 128) == 0) goto L_A9D90;
        v41 = v40 & 0xFF;
        if (v41 != 0) goto L_A9D90;
        v42 = 1;
        W32(g + 11912, v41);
        goto L_A9CFC;
        L_A9CDC:;
        if (I32(g + 12016) == 0)
        {
            if (35 - I32(g + 7244) > 1) goto L_A9938;
            goto L_A9CF8;
        }
        if (70 - I32(g + 7244) > 3) goto L_A9938;
        L_A9CF8:;
        v42 = 0;
        L_A9CFC:;
        return Leave(272, v42);
        L_A9D80:;
        W32(g + 7240, 0xFFFF);
        goto L_A9C84;
        L_A9D90:;
        v42 = 1;
        goto L_A9CFC;
        L_A9D98:;
        v43 = g + 7072;
        v44 = 0;
        v45 = 584;
        L_A9DA4:;
        if (I32(v43) == 1) goto L_A9E00;
        L_A9DB0:;
        cr5 = Cmp(v44, 3);
        v45 = v45 + 400;
        v43 = v43 + 48;
        v44 = v44 + 1;
        if ((cr5 & 2) == 0) goto L_A9DA4;
        v46 = 0;
        n8 = 34;
        do
        {
            v47 = v46 + g;
            v46 = v46 + 4;
            if (I32(v47 + 6896) == 1) goto L_A9C70;
            n8 = n8 - 1;
        } while (n8 != 0);
        v42 = 0;
        W32(g + 7240, 0xFFFF);
        goto L_A9CFC;
        L_A9E00:;
        v48 = g + v45;
        n9 = 34;
        v49 = v48 + 4;
        v50 = g;
        v51 = 4;
        if (I32(v48) == 1) goto L_A9E58;
        L_A9E34:;
        n9 = n9 - 1;
        if (n9 == 0) goto L_A9DB0;
        L_A9E38:;
        v52 = v49;
        v49 = v49 + 4;
        v50 = g + v51;
        v51 = v51 + 4;
        if (I32(v52) != 1) goto L_A9E34;
        L_A9E58:;
        W32(v50 + 6896, 0);
        n9 = n9 - 1;
        if (n9 != 0) goto L_A9E38;
        goto L_A9DB0;
    }

    public static int own_turn_options(int g, int a2, int a3, int a4)
    {
        int v1 = 0, v2 = 0, n1 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, n2 = 0, v10 = 0, v11 = 0, v12 = 0;
        int v13 = 0, v14 = 0, v15 = 0, n3 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0;
        int n4 = 0, v26 = 0, v27 = 0, v28 = 0, v29 = 0, n5 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, cr1 = 0, v34 = 0, v35 = 0, v36 = 0;
        int v37 = 0, n6 = 0, v38 = 0, v39 = 0, v40 = 0, n7 = 0, v41 = 0, v42 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0;
        int v49 = 0, v50 = 0, v51 = 0, v53 = 0, v54 = 0, v56 = 0, v58 = 0, v59 = 0, v61 = 0, v63 = 0, v64 = 0, v65 = 0, v66 = 0, v67 = 0;
        int v68 = 0, v69 = 0, v70 = 0, v71 = 0, v72 = 0, v73 = 0, v74 = 0, v75 = 0, v76 = 0, v77 = 0, v78 = 0, v79 = 0, v80 = 0, v81 = 0;
        int v82 = 0, v83 = 0, v84 = 0, v85 = 0, v86 = 0, v87 = 0, v88 = 0, v89 = 0, v90 = 0, v91 = 0, v92 = 0, v93 = 0, v94 = 0, v95 = 0;
        int v96 = 0, v97 = 0, v98 = 0, v99 = 0, v100 = 0, v101 = 0, v102 = 0, v103 = 0;
        long v52 = 0, v55 = 0, v57 = 0, v60 = 0, v62 = 0;
        int sp = Enter(784);
        W32(a3 + 36, 255);
        W32(a3 + 44, 0);
        W32(a3 + 48, 255);
        W32(a3 + 28, 0);
        W32(a3 + 40, 255);
        W32(a3 + 32, 255);
        W32(a3 + 60, 255);
        W32(a3 + 56, 255);
        W32(a3 + 52, 255);
        if (I32(g + 12016) != 0) goto L_A9F64;
        if (I32(g + 7244) <= 34) goto L_A9F70;
        L_A9F14:;
        if (I32(a3 + 28) == 1) goto L_AA130;
        L_A9F20:;
        if (I32(a3 + 100) == 1) goto L_AA130;
        if (I32(a3 + 92) == 1) goto L_AA130;
        if (I32(a3 + 44) == 1) goto L_AA130;
        v1 = I32(a3 + 104) == 1 ? 1 : 0;
        goto L_AA134;
        L_A9F64:;
        if (I32(g + 7244) > 69) goto L_A9F14;
        L_A9F70:;
        v2 = 0;
        n1 = 4;
        do
        {
            v3 = v2 + a4;
            v2 = v2 + 4;
            if (I32(v3) == 4) goto L_A9F14;
            n1 = n1 - 1;
        } while (n1 != 0);
        v4 = a2 * 400;
        hand_count_kinds(g, a2, 0);
        v5 = I32(g + v4 + 396) & 0xFF;
        if (v5 != 255)
        {
            v6 = g + v5 * 4 + 6752;
            W32(v6 + 8, I32(v6 + 8) + 1);
        }
        v7 = g + 6760;
        v8 = 0;
        v9 = v7;
        n2 = 34;
        v10 = 16;
        goto L_AA014;
        L_AA00C:;
        v8 = v8 + 1;
        n2 = n2 - 1;
        if (n2 == 0) goto L_AA040;
        L_AA014:;
        do
        {
            v11 = I32(v9);
            v9 = v9 + 4;
            if (v11 != 4) goto L_AA00C;
            v10 = v10 + 4;
            W32(a3 + 28, 1);
            W32(a3 + v10 + 12, v8);
            v8 = v8 + 1;
            n2 = n2 - 1;
        } while (n2 != 0);
        L_AA040:;
        v12 = a2 * 16;
        v13 = a2 * 64;
        W32(sp + 632, v12);
        W32(sp + 636, v13);
        if (I32(g + (v13 - v12) + 7040) != 0)
        {
            if (I32(a3 + 28) == 1)
            {
                v21 = I32(a3 + 32);
                v22 = I32(g + v4 + 396);
                if (v21 != (v22 & 0xFF))
                {
                    v21 = 255;
                    W32(a3 + 32, 255);
                    v22 = I32(g + v4 + 396);
                }
                if (I32(a3 + 36) != (v22 & 0xFF))
                {
                    W32(a3 + 36, 255);
                    v22 = I32(g + v4 + 396);
                }
                if (I32(a3 + 40) != (v22 & 0xFF))
                {
                    W32(a3 + 40, 255);
                }
                v23 = 1;
                W32(a3 + 28, 0);
                if (v21 == 255)
                {
                    v23 = 2;
                    if (I32(a3 + 36) == 255)
                    {
                        if (I32(a3 + 40) == 255) goto L_AA078;
                        v23 = 3;
                    }
                }
                W32(a3 + 28, 1);
                W32(a3 + 32, I32(a3 + v23 * 4 + 28));
                tenpai_furiten_update(g, a2);
                v24 = 0;
                v25 = g + v4 + 320;
                n4 = 100;
                do
                {
                    v26 = v24 + (sp + 132);
                    v27 = v25;
                    v25 = v25 + 4;
                    v24 = v24 + 4;
                    W32(v26, I32(v27));
                    n4 = n4 - 1;
                } while (n4 != 0);
                v28 = I32(g + v4 + 396);
                W32(g + v4 + 396, 255);
                W8(sp + 128, 0);
                hand_count_kinds(g, a2, 0);
                v29 = g + v4 + 584;
                n5 = 34;
                do
                {
                    v30 = v29;
                    v29 = v29 + 4;
                    W32(v30, 0);
                    n5 = n5 - 1;
                } while (n5 != 0);
                v31 = g + v4 + 584;
                W64(sp + 624, (long)(uint)v31);
                v32 = (int)I64(sp + 624);
                W64(sp + 616, (long)(uint)v7);
                win_check_standard(g, a2, v7, -1, sp + 129, sp + 128, 0, v32, sp + 130, v28 & 0xFF);
                v33 = sp + 396;
                goto L_AA34C;
            }
        }
        L_AA078:;
        v14 = g + v4 + 400;
        v15 = 32;
        n3 = 4;
        do
        {
            v16 = v14;
            v14 = v14 + 20;
            if ((I32(v16) & 0xF) == 0)
            {
                v17 = U8(v16 + 7);
                v18 = I32(g + v17 * 4 + 6760);
                if (v18 == 1)
                {
                    v15 = v15 + 4;
                    W32(a3 + v15 + 12, v17);
                    W32(a3 + 44, v18);
                }
            }
            n3 = n3 - 1;
        } while (n3 != 0);
        v19 = I32(g + 12056);
        if (v19 != 0) goto L_A9F14;
        if (I32(g + (I32(sp + 636) - I32(sp + 632)) + 7040) == 0) goto L_A9F14;
        W32(a3 + 28, v19);
        W32(a3 + 48, 255);
        W32(a3 + 40, 255);
        W32(a3 + 36, 255);
        W32(a3 + 32, 255);
        W32(a3 + 60, 255);
        W32(a3 + 56, 255);
        W32(a3 + 52, 255);
        v20 = I32(a3 + 28);
        W32(a3 + 44, v19);
        if (v20 != 1) goto L_A9F20;
        L_AA130:;
        v1 = 1;
        L_AA134:;
        return Leave(784, v1);
        L_AA348:;
        if ((cr1 & 2) != 0)
        {
            v40 = g + v4 + 320;
            n7 = 100;
            v41 = 0;
            if (U8(sp + 130) == 0) goto L_AA370;
            do
            {
                v42 = v41 + (sp + 132);
                v43 = v40;
                v41 = v41 + 4;
                v40 = v40 + 4;
                W32(v43, I32(v42));
                n7 = n7 - 1;
            } while (n7 != 0);
            hand_count_kinds(g, a2, 0);
            v44 = I32(g + v4 + 396);
            W32(g + v4 + 396, 255);
            v45 = v44 & 0xFF;
            if (v45 > 26) goto L_AA38C;
            v46 = (int)((uint)MulHi(v45, 0x38E38E39) >> 1);
            v47 = v45 - v46 * 9;
            W32(sp + 552, v47);
            if (v47 > 1)
            {
                v48 = v45 - 2;
                W32(sp + 556, v48);
                v49 = g + v48 * 4 + 6752;
                if (I32(v49 + 8) != 0)
                {
                    v50 = v45 - 1;
                    W32(sp + 548, v50);
                    v51 = g + v50 * 4 + 6752;
                    if (I32(v51 + 8) != 0)
                    {
                        v52 = (long)(uint)g + (long)(v45 * 4 + 6752);
                        W64(sp + 576, v52);
                        if (I32((int)v52 + 8) != 0)
                        {
                            v77 = meld_count(g, I32(g + 10848));
                            v78 = (int)I64(sp + 576);
                            v79 = I32(g + 10848);
                            v80 = v77 * 5;
                            v81 = I32(sp + 556);
                            W32(v49 + 8, I32(v49 + 8) - 1);
                            v82 = (int)I64(sp + 616);
                            v83 = (int)I64(sp + 624);
                            W32(v51 + 8, I32(v51 + 8) - 1);
                            W32(v78 + 8, I32((int)I64(sp + 576) + 8) - 1);
                            v84 = I32(sp + 548);
                            v85 = a2 * 100;
                            W32(g + (v85 + v80) * 4 + 400, v79 * 16 + 1);
                            W32(g + (v85 + v80) * 4 + 404, v81);
                            W32(g + (v85 + v80) * 4 + 408, v84);
                            W32(g + (v85 + v80) * 4 + 412, v45);
                            v86 = win_check_standard(g, a2, v82, -1, sp + 129, sp + 128, 0, v83, 0, 0);
                            v87 = I32(v49 + 8);
                            W32(g + (v85 + v80) * 4 + 400, 0);
                            W32(v49 + 8, v87 + 1);
                            v88 = I32(v51 + 8);
                            W32(g + (v85 + v80) * 4 + 412, 255);
                            W32(v51 + 8, v88 + 1);
                            v89 = (int)I64(sp + 576);
                            W32(g + (v85 + v80) * 4 + 408, 255);
                            W32(g + (v85 + v80) * 4 + 404, 255);
                            W32(v89 + 8, I32(v89 + 8) + 1);
                            if (v86 != -1) goto L_AA370;
                        }
                    }
                }
            }
            if ((uint)(I32(sp + 552) - 1) <= 6U)
            {
                v53 = v45 - 1;
                W32(sp + 560, v53);
                v54 = g + v53 * 4 + 6752;
                if (I32(v54 + 8) != 0)
                {
                    v55 = (long)(uint)g + (long)(v45 * 4 + 6752);
                    W64(sp + 584, v55);
                    if (I32((int)v55 + 8) != 0)
                    {
                        v56 = v45 + 1;
                        W32(sp + 544, v56);
                        v57 = (long)(uint)g + (long)(v56 * 4 + 6752);
                        W64(sp + 592, v57);
                        if (I32((int)v57 + 8) != 0)
                        {
                            v90 = meld_count(g, I32(g + 10848));
                            v91 = (int)I64(sp + 592);
                            v92 = I32(g + 10848);
                            v93 = v90 * 5;
                            v94 = I32(sp + 560);
                            W32(v54 + 8, I32(v54 + 8) - 1);
                            v95 = (int)I64(sp + 584);
                            v96 = (int)I64(sp + 616);
                            v97 = (int)I64(sp + 624);
                            W32(v95 + 8, I32(v95 + 8) - 1);
                            W32(v91 + 8, I32(v91 + 8) - 1);
                            v98 = I32(sp + 544);
                            v99 = a2 * 100;
                            W32(g + (v99 + v93) * 4 + 400, v92 * 16 + 1);
                            W32(g + (v99 + v93) * 4 + 404, v94);
                            W32(g + (v99 + v93) * 4 + 408, v45);
                            W32(g + (v99 + v93) * 4 + 412, v98);
                            v100 = win_check_standard(g, a2, v96, -1, sp + 129, sp + 128, 0, v97, 0, 0);
                            W32(v54 + 8, I32(v54 + 8) + 1);
                            v101 = I32((int)I64(sp + 584) + 8);
                            W32(g + (v99 + v93) * 4 + 400, 0);
                            v102 = (int)I64(sp + 584);
                            W32(g + (v99 + v93) * 4 + 412, 255);
                            W32(g + (v99 + v93) * 4 + 408, 255);
                            W32(g + (v99 + v93) * 4 + 404, 255);
                            W32(v102 + 8, v101 + 1);
                            v103 = (int)I64(sp + 592);
                            W32(v103 + 8, I32(v103 + 8) + 1);
                            if (v100 != -1) goto L_AA370;
                        }
                    }
                }
            }
            if (I32(sp + 552) > 6) goto L_AA38C;
            v58 = g + v45 * 4 + 6752;
            if (I32(v58 + 8) == 0) goto L_AA38C;
            v59 = v45 + 1;
            W32(sp + 564, v59);
            v60 = (long)(uint)g + (long)(v59 * 4 + 6752);
            W64(sp + 600, v60);
            if (I32((int)v60 + 8) == 0) goto L_AA38C;
            v61 = v45 + 2;
            W32(sp + 568, v61);
            v62 = (long)(uint)g + (long)(v61 * 4 + 6752);
            W64(sp + 608, v62);
            if (I32((int)v62 + 8) == 0) goto L_AA38C;
            v63 = meld_count(g, I32(g + 10848));
            v64 = (int)I64(sp + 608);
            v65 = I32(g + 10848);
            v66 = v63 * 5;
            v67 = I32(sp + 564);
            W32(v58 + 8, I32(v58 + 8) - 1);
            v68 = (int)I64(sp + 600);
            v69 = (int)I64(sp + 616);
            v70 = (int)I64(sp + 624);
            W32(v68 + 8, I32(v68 + 8) - 1);
            W32(v64 + 8, I32(v64 + 8) - 1);
            v71 = I32(sp + 568);
            v72 = a2 * 100;
            W32(g + (v72 + v66) * 4 + 400, v65 * 16 + 1);
            W32(g + (v72 + v66) * 4 + 404, v45);
            W32(g + (v72 + v66) * 4 + 408, v67);
            W32(g + (v72 + v66) * 4 + 412, v71);
            v73 = win_check_standard(g, a2, v69, -1, sp + 129, sp + 128, 0, v70, 0, 0);
            W32(v58 + 8, I32(v58 + 8) + 1);
            v74 = I32((int)I64(sp + 600) + 8);
            W32(g + (v72 + v66) * 4 + 400, 0);
            v75 = (int)I64(sp + 600);
            W32(g + (v72 + v66) * 4 + 412, 255);
            W32(g + (v72 + v66) * 4 + 408, 255);
            W32(g + (v72 + v66) * 4 + 404, 255);
            W32(v75 + 8, v74 + 1);
            v76 = (int)I64(sp + 608);
            W32(v76 + 8, I32(v76 + 8) + 1);
            if (v73 == -1) goto L_AA38C;
            goto L_AA370;
        }
        L_AA34C:;
        v34 = v31;
        v35 = v33;
        v33 = v33 + 4;
        v31 = v31 + 4;
        cr1 = Cmp(v33, sp + 532);
        if (I32(v34) == I32(v35)) goto L_AA348;
        L_AA370:;
        W32(a3 + 36, 255);
        W32(a3 + 28, 0);
        W32(a3 + 32, 255);
        W32(a3 + 40, 255);
        L_AA38C:;
        v36 = 0;
        v37 = g + v4 + 320;
        n6 = 100;
        do
        {
            v38 = v36 + (sp + 132);
            v39 = v37;
            v36 = v36 + 4;
            v37 = v37 + 4;
            W32(v39, I32(v38));
            n6 = n6 - 1;
        } while (n6 != 0);
        hand_count_kinds(g, a2, 1);
        goto L_AA078;
    }

    public static int win_possible(int g, int a2, int a3)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, n1 = 0, v9 = 0, v10 = 0, n2 = 0, v11 = 0, v12 = 0;
        int v13 = 0, v14 = 0, v15 = 0, n3 = 0, v16 = 0, v17 = 0, n4 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0;
        int v25 = 0, v26 = 0, v27 = 0, n5 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0;
        int sp = Enter(1008);
        if (a3 != 0)
        {
            if (a3 != 1)
            {
                v2 = a2;
                v7 = 0;
                v1 = g;
                v3 = g + 6760;
                v4 = sp + 128;
                v5 = sp + 129;
                v6 = a2 * 400;
                goto L_AAA00;
            }
            v24 = I32(g + 11208);
            v1 = g;
            v7 = v24 % 256;
            if (v7 > 127)
            {
                v7 = v7 - 128;
            }
            v2 = a2;
            W32(g + 11924, 2);
            hand_count_kinds(v1, a2, 0);
            v6 = a2 * 400;
            v25 = I32(v1 + v6 + 396);
            if (v25 != 255)
            {
                v26 = v1 + (v25 & 255) * 4 + 6752;
                W32(v26 + 8, I32(v26 + 8) + 1);
            }
            v27 = 0;
            n5 = 34;
            do
            {
                v28 = g + v27;
                v27 = v27 + 4;
                W32(v28 + 12264, 0);
                n5 = n5 - 1;
            } while (n5 != 0);
            v3 = g + 6760;
            v4 = sp + 128;
            v5 = sp + 129;
            v29 = v3;
            W8(sp + 129, 0);
            W8(sp + 128, 0);
            v30 = win_check_special(v1, v2, v3, -1, sp + 128, sp + 129, 0, g + 12264);
            if (v30 == 1) goto L_AAA00;
            win_check_standard(v1, v2, v29, -1, sp + 128, sp + 129, 0, g + 12264, 0, 0);
            goto L_AAA00;
        }
        v1 = g;
        v2 = a2;
        W32(g + 11924, 1);
        v3 = g + 6760;
        v4 = sp + 128;
        v5 = sp + 129;
        v6 = a2 * 400;
        v7 = I32(g + v6 + 396) & 0xFF;
        L_AAA00:;
        v8 = 0;
        n1 = 34;
        do
        {
            v9 = v8 + g;
            v8 = v8 + 4;
            W32(v9 + 6760, 0);
            n1 = n1 - 1;
        } while (n1 != 0);
        v10 = g + v6 + 320;
        n2 = 13;
        do
        {
            v11 = v10;
            v10 = v10 + 4;
            v12 = I32(v11);
            if (v12 != 255)
            {
                v13 = v1 + (v12 & 255) * 4 + 6752;
                W32(v13 + 8, I32(v13 + 8) + 1);
            }
            n2 = n2 - 1;
        } while (n2 != 0);
        if (v7 != 255)
        {
            v14 = v1 + v7 * 4 + 6752;
            W32(v14 + 8, I32(v14 + 8) + 1);
        }
        v15 = 0;
        n3 = 34;
        do
        {
            v16 = g + v15;
            v15 = v15 + 4;
            W32(v16 + 6896, 0);
            n3 = n3 - 1;
        } while (n3 != 0);
        W8(sp + 129, 0);
        W8(sp + 128, 0);
        win_result_clear(sp + 132);
        v17 = 0;
        n4 = 70;
        do
        {
            v18 = g + v17;
            v17 = v17 + 4;
            W32(v18 + 10920, 0);
            n4 = n4 - 1;
        } while (n4 != 0);
        v19 = v3;
        v20 = v7;
        v21 = v4;
        v22 = v5;
        win_check_special(v1, v2, v3, v7, v4, v5, sp + 132, 0);
        if (I32(sp + 236) - (I32(g + 10920) + I32(g + 10924)) <= 0) goto L_AACD8;
        v23 = 1;
        W32(g + 11924, 0);
        L_AAB44:;
        return Leave(1008, v23);
        L_AACD8:;
        win_check_standard(v1, v2, v19, v20, v21, v22, sp + 132, 0, 0, 0);
        if (I32(g + 11996) == 1)
        {
            v31 = 2;
            if (I32(g + 7820) > 4) goto L_AAD18;
        }
        v31 = 1;
        L_AAD18:;
        v32 = score_total_han(v1, sp + 264);
        if (v31 <= v32)
        {
            v23 = 1;
            W32(g + 11924, 0);
            goto L_AAB44;
        }
        v23 = 0;
        W32(g + 11924, 0);
        goto L_AAB44;
    }

    public static void call_options(int g, int a2, int a3, int a4)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, n1 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, cr1 = 0, v10 = 0, v11 = 0, n2 = 0;
        int v12 = 0, v13 = 0, cr2 = 0, v14 = 0, v15 = 0, v16 = 0, n3 = 0, v17 = 0, v18 = 0, v19 = 0, cr3 = 0, v20 = 0, v21 = 0, v22 = 0;
        int v23 = 0, v24 = 0, v25 = 0, v26 = 0, n4 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, n5 = 0, v34 = 0;
        int v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0, n6 = 0, v42 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0;
        int v48 = 0, v49 = 0, n7 = 0, v50 = 0, v51 = 0, v52 = 0, v53 = 0, v54 = 0, cr4 = 0, v55 = 0, v56 = 0, n8 = 0, v57 = 0, v58 = 0;
        int v59 = 0, n9 = 0, v60 = 0, v61 = 0, v62 = 0, v63 = 0, cr5 = 0, v64 = 0, v65 = 0, cr6 = 0, v66 = 0, v67 = 0, v68 = 0, n10 = 0;
        int v69 = 0, v70 = 0, v71 = 0, v72 = 0, v73 = 0, cr7 = 0, v74 = 0, v75 = 0, n11 = 0, v76 = 0, v77 = 0, v78 = 0, v79 = 0, v80 = 0;
        int v81 = 0, v82 = 0, v83 = 0, n12 = 0, v84 = 0, v85 = 0, v86 = 0, cr8 = 0;
        W32(a4 + 12, 0);
        W32(a4, 0);
        W32(a4 + 16, 255);
        W32(a4 + 8, 255);
        W32(a4 + 4, 255);
        W32(a4 + 64, 0);
        W32(a4 + 88, 255);
        W32(a4 + 84, 255);
        W32(a4 + 80, 255);
        W32(a4 + 76, 255);
        W32(a4 + 72, 255);
        W32(a4 + 68, 255);
        W32(a4 + 24, 255);
        W32(a4 + 20, 255);
        if (I32(g + 12016) != 0) goto L_AAE64;
        if (I32(g + 7244) <= 34)
        {
            v1 = g;
            if (I32(g + a3 * 48 + 7040) == 0) goto L_AAE98;
        }
        L_AAE2C:;
        return;
        L_AAE64:;
        if (I32(g + 7244) > 69) goto L_AAE2C;
        v1 = g;
        if (I32(g + a3 * 48 + 7040) != 0) goto L_AAE2C;
        L_AAE98:;
        hand_count_kinds(v1, a3, 0);
        v2 = I32(g + 11208);
        v3 = v2 % 256;
        if (v3 > 127)
        {
            v3 = v3 - 128;
        }
        v4 = v3 * 4;
        if (I32(v1 + v4 + 6760) > 1)
        {
            v5 = 0;
            n1 = 13;
            v6 = a3 * 400;
            W32(a4, 1);
            v7 = g + v6 + 320;
            do
            {
                v8 = v7;
                v7 = v7 + 4;
                v9 = U8(v8 + 3);
                cr1 = Cmp(v3, v9);
                if (v9 == 255) goto L_AAF28;
                if ((cr1 & 2) != 0)
                {
                    W32(a4 + 4, v5);
                    W32(a4 + 8, v5 + 1);
                    goto L_AAF28;
                }
                v5 = v5 + 1;
                n1 = n1 - 1;
            } while (n1 != 0);
        L_AAF28:;
            v10 = 0;
            v11 = g + v6 + 320;
            n2 = 13;
            do
            {
                v12 = v11;
                v11 = v11 + 4;
                v13 = U8(v12 + 3);
                cr2 = Cmp(v3, v13);
                if (v13 == 255) goto L_AAF60;
                if ((cr2 & 2) == 0)
                {
                    v10 = 1;
                }
                n2 = n2 - 1;
            } while (n2 != 0);
        L_AAF60:;
            v14 = v10 & 0xFF;
            if (v14 == 0)
            {
                W32(a4, v14);
                W32(a4 + 4, 255);
                W32(a4 + 8, 255);
                v15 = hand_count_tiles(v1, a3);
                if (v3 > 26) goto L_AAF80;
                goto L_AB020;
            }
        }
        v15 = hand_count_tiles(v1, a3);
        if (v3 <= 26) goto L_AB020;
        L_AAF80:;
        if (I32(g + 12016) == 1)
        {
            if (a3 == 0)
            {
                if (a2 == 3) goto L_AAF8C;
                W32(a4 + 64, a3);
                goto L_AAF8C;
            }
            if (a3 == 1) goto L_AB5A8;
            if (a3 == 2)
            {
                if (a2 != 1) goto L_AB5B0;
                goto L_AAF8C;
            }
            if (a3 != 3) goto L_AAF8C;
            if (a2 == 2) goto L_AAF8C;
            W32(a4 + 64, 0);
        }
        L_AAF8C:;
        if (I32(v1 + v4 + 6760) <= 2) goto L_AAE2C;
        v16 = 0;
        n3 = 13;
        v17 = g + a3 * 400 + 320;
        W32(a4 + 12, 1);
        do
        {
            v18 = v17;
            v17 = v17 + 4;
            v19 = U8(v18 + 3);
            cr3 = Cmp(v3, v19);
            if (v19 == 255) goto L_AAE2C;
            if ((cr3 & 2) != 0)
            {
                W32(a4 + 24, v16 + 2);
                W32(a4 + 20, v16 + 1);
                W32(a4 + 16, v16);
                goto L_AAE2C;
            }
            v16 = v16 + 1;
            n3 = n3 - 1;
        } while (n3 != 0);
        return;
        L_AB020:;
        v20 = v3 / 9;
        v21 = v3 - v20 * 9;
        if (v21 > 6) goto L_AB1C4;
        v22 = v3 + 1;
        v23 = v22 * 4;
        if (I32(v1 + v23 + 6760) == 0) goto L_AB1C4;
        v24 = v3 + 2;
        v25 = v24 * 4;
        if (I32(v1 + v25 + 6760) == 0) goto L_AB1C4;
        v26 = 0;
        n4 = 13;
        v27 = a3 * 400;
        v28 = I32(a4 + 64) + 1;
        v29 = g + v27 + 320;
        W32(a4 + 64, v28);
        do
        {
            v30 = v29;
            v29 = v29 + 4;
            v31 = U8(v30 + 3);
            if (v31 == 255) goto L_AB0D4;
            if (v22 == v31)
            {
                W32(a4 + 68, v26);
                goto L_AB0D4;
            }
            v26 = v26 + 1;
            n4 = n4 - 1;
        } while (n4 != 0);
        L_AB0D4:;
        v32 = 0;
        v33 = g + v27 + 320;
        n5 = 13;
        do
        {
            v34 = v33;
            v33 = v33 + 4;
            v35 = U8(v34 + 3);
            if (v35 == 255) goto L_AB10C;
            if (v24 == v35)
            {
                W32(a4 + 72, v32);
                goto L_AB10C;
            }
            v32 = v32 + 1;
            n5 = n5 - 1;
        } while (n5 != 0);
        L_AB10C:;
        v36 = v3;
        v37 = 255;
        if (I32(g + 12152) == 0)
        {
            if (v21 <= 5)
            {
                v37 = v3 + 3;
            }
        }
        v38 = v37;
        v39 = v1 + v23 + 6752;
        v40 = g + v27 + 320;
        v41 = v1 + v25 + 6752;
        n6 = 13;
        v42 = 0;
        L_AB168:;
        v43 = v40;
        v40 = v40 + 4;
        v44 = U8(v43 + 3);
        if (v44 == 255) goto L_AB1A0;
        if (v44 == v36) goto L_AB1A0;
        if (v44 == v38) goto L_AB1A0;
        if (v22 == v44) goto L_AB518;
        if (v24 == v44) goto L_AB518;
        L_AB19C:;
        v42 = 1;
        L_AB1A0:;
        n6 = n6 - 1;
        if (n6 != 0) goto L_AB168;
        if ((v42 & 0xFF) == 0)
        {
            W32(a4 + 68, 255);
            W32(a4 + 64, v28 - 1);
            W32(a4 + 72, 255);
        }
        L_AB1C4:;
        if (v21 == 0) goto L_AAF80;
        if (v21 == 8)
        {
            v45 = v3 - 1;
            v46 = v45 * 4;
            goto L_AB32C;
        }
        v45 = v3 - 1;
        v46 = v45 * 4;
        if (I32(v1 + v46 + 6760) != 0)
        {
            v47 = v3 + 1;
            v48 = v47 * 4;
            if (I32(v1 + v48 + 6760) != 0)
            {
                v49 = 0;
                n7 = 13;
                v50 = a3 * 400;
                v51 = I32(a4 + 64) + 1;
                v52 = g + v50 + 320;
                W32(a4 + 64, v51);
                do
                {
                    v53 = v52;
                    v52 = v52 + 4;
                    v54 = U8(v53 + 3);
                    cr4 = Cmp(v45, v54);
                    if (v54 == 255) goto L_AB25C;
                    if ((cr4 & 2) != 0)
                    {
                        W32(a4 + 76, v49);
                        goto L_AB25C;
                    }
                    v49 = v49 + 1;
                    n7 = n7 - 1;
                } while (n7 != 0);
            L_AB25C:;
                v55 = 0;
                v56 = g + v50 + 320;
                n8 = 13;
                do
                {
                    v57 = v56;
                    v56 = v56 + 4;
                    v58 = U8(v57 + 3);
                    if (v58 == 255) goto L_AB294;
                    if (v47 == v58)
                    {
                        W32(a4 + 80, v55);
                        goto L_AB294;
                    }
                    v55 = v55 + 1;
                    n8 = n8 - 1;
                } while (n8 != 0);
            L_AB294:;
                v59 = v1 + v46 + 6752;
                n9 = 13;
                v60 = g + v50 + 320;
                v61 = v1 + v48 + 6752;
                v62 = v1 + v4 + 6752;
                v63 = 0;
                cr5 = Cmp(v15, 4);
                do
                {
                    v64 = v60;
                    v60 = v60 + 4;
                    v65 = U8(v64 + 3);
                    cr6 = Cmp(v3, v65);
                    if (v65 != 255)
                    {
                        if ((cr6 & 2) == 0)
                        {
                            if ((cr5 & 2) != 0)
                            {
                                if (I32(v59 + 8) != 1) goto L_AB2FC;
                                if (I32(v61 + 8) != 1) goto L_AB2FC;
                                if (I32(v62 + 8) == 2) goto L_AB300;
                                v63 = 1;
                                goto L_AB300;
                            }
                        L_AB2FC:;
                            v63 = 1;
                        }
                    }
                L_AB300:;
                    n9 = n9 - 1;
                } while (n9 != 0);
                if ((v63 & 0xFF) == 0)
                {
                    W32(a4 + 76, 255);
                    W32(a4 + 64, v51 - 1);
                    W32(a4 + 80, 255);
                }
            }
        }
        if (v21 <= 1) goto L_AAF80;
        L_AB32C:;
        if (I32(v1 + v46 + 6760) == 0) goto L_AAF80;
        v66 = v3 - 2;
        v67 = v66 * 4;
        if (I32(v1 + v67 + 6760) == 0) goto L_AAF80;
        v68 = 0;
        n10 = 13;
        v69 = a3 * 400;
        v70 = I32(a4 + 64) + 1;
        v71 = g + v69 + 320;
        W32(a4 + 64, v70);
        do
        {
            v72 = v71;
            v71 = v71 + 4;
            v73 = U8(v72 + 3);
            cr7 = Cmp(v73, v45);
            if (v73 == 255) goto L_AB3AC;
            if ((cr7 & 2) != 0)
            {
                W32(a4 + 84, v68);
                goto L_AB3AC;
            }
            v68 = v68 + 1;
            n10 = n10 - 1;
        } while (n10 != 0);
        L_AB3AC:;
        v74 = 0;
        v75 = g + v69 + 320;
        n11 = 13;
        do
        {
            v76 = v75;
            v75 = v75 + 4;
            v77 = U8(v76 + 3);
            if (v77 == 255) goto L_AB3E4;
            if (v66 == v77)
            {
                W32(a4 + 88, v74);
                goto L_AB3E4;
            }
            v74 = v74 + 1;
            n11 = n11 - 1;
        } while (n11 != 0);
        L_AB3E4:;
        v78 = v3;
        v79 = 255;
        if (v21 != 2)
        {
            v79 = v3 - 3;
        }
        v80 = v79;
        v81 = v1 + v46 + 6752;
        v82 = g + v69 + 320;
        v83 = v1 + v67 + 6752;
        n12 = 13;
        v84 = 0;
        L_AB434:;
        v85 = v82;
        v82 = v82 + 4;
        v86 = U8(v85 + 3);
        if (v86 == 255) goto L_AB46C;
        if (v86 == v78) goto L_AB46C;
        cr8 = Cmp(v86, v45);
        if (v86 == v80) goto L_AB46C;
        if ((cr8 & 2) != 0) goto L_AB538;
        if (v66 == v86) goto L_AB538;
        L_AB468:;
        v84 = 1;
        L_AB46C:;
        n12 = n12 - 1;
        if (n12 != 0) goto L_AB434;
        if ((v84 & 0xFF) != 0) goto L_AAF80;
        W32(a4 + 84, 255);
        W32(a4 + 64, v70 - 1);
        W32(a4 + 88, 255);
        goto L_AAF80;
        L_AB518:;
        if (I32(v39 + 8) != 1) goto L_AB19C;
        if (I32(v41 + 8) == 1) goto L_AB1A0;
        v42 = 1;
        goto L_AB1A0;
        L_AB538:;
        if (I32(v81 + 8) != 1) goto L_AB468;
        if (I32(v83 + 8) == 1) goto L_AB46C;
        v84 = 1;
        goto L_AB46C;
        L_AB5A8:;
        if (a2 == 0) goto L_AAF8C;
        L_AB5B0:;
        W32(a4 + 64, 0);
        goto L_AAF8C;
    }

    public static void rules_defaults(int a1)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0, v4 = 0;
        if (a1 != 0)
        {
            v1 = 0;
            n1 = 76;
            do
            {
                v2 = v1 + a1;
                v1 = v1 + 4;
                W32(v2 + 11952, 0);
                n1 = n1 - 1;
            } while (n1 != 0);
            W32(a1 + 12060, 25000);
            W32(a1 + 11952, 1);
            W32(a1 + 11960, 1);
            W32(a1 + 11964, 1);
            W32(a1 + 11968, 1);
            W32(a1 + 11984, 1);
            W32(a1 + 11988, 1);
            W32(a1 + 12000, 1);
            W32(a1 + 12016, 1);
            W32(a1 + 12052, 1);
            W32(a1 + 12056, 1);
            W32(a1 + 12064, 1);
            W32(a1 + 12076, 1);
            W32(a1 + 12084, 1);
            W32(a1 + 11956, 0);
            W32(a1 + 11972, 0);
            W32(a1 + 11976, 0);
            W32(a1 + 11980, 0);
            W32(a1 + 11992, 0);
            W32(a1 + 11996, 0);
            W32(a1 + 12004, 0);
            W32(a1 + 12012, 0);
            W32(a1 + 12020, 0);
            W32(a1 + 12024, 0);
            W32(a1 + 12028, 0);
            W32(a1 + 12032, 0);
            W32(a1 + 12044, 0);
            W32(a1 + 12048, 0);
            W32(a1 + 12068, 0);
            W32(a1 + 12072, 0);
            W32(a1 + 12080, 0);
            W32(a1 + 12088, 0);
            W32(a1 + 12092, 0);
            W32(a1 + 12096, 1);
            W32(a1 + 12232, 301);
            W32(a1 + 12008, 1);
            W32(a1 + 12132, 1);
            W32(a1 + 12136, 1);
            W32(a1 + 12140, 1);
            W32(a1 + 12208, 1);
            W32(a1 + 12212, 1);
            W32(a1 + 12240, 1);
            W32(a1 + 12252, 1);
            W32(a1 + 12144, 2);
            W32(a1 + 12128, 2);
            W32(a1 + 12100, 0);
            W32(a1 + 12104, 0);
            W32(a1 + 12116, 0);
            W32(a1 + 12120, 0);
            W32(a1 + 12124, 0);
            W32(a1 + 12152, 0);
            W32(a1 + 12156, 0);
            W32(a1 + 12164, 0);
            W32(a1 + 12180, 0);
            W32(a1 + 12216, 0);
            W32(a1 + 12228, 0);
            W32(a1 + 12036, 0);
            W32(a1 + 12040, 0);
            W32(a1 + 12108, 0);
            W32(a1 + 12112, 0);
            W32(a1 + 12148, 0);
            W32(a1 + 12160, 0);
            W32(a1 + 12168, 0);
            W32(a1 + 12172, 0);
            W32(a1 + 12176, 0);
            W32(a1 + 12184, 0);
            W32(a1 + 12188, 0);
            W32(a1 + 12192, 0);
            W32(a1 + 12224, 15);
            W32(a1 + 12220, 15000);
            W32(a1 + 12196, 0);
            W32(a1 + 12200, 0);
            W32(a1 + 12204, 0);
            W32(a1 + 12236, 0);
            W32(a1 + 7812, 0);
            v3 = time(0);
            srand(v3);
            W32(a1 + 7816, 14992);
            v4 = rand();
            W32(a1 + 7816, v4 % 14992 + 14992);
            chat_clear(a1 + 14468);
            progress_clear(a1 + 14776);
            W32(a1 + 12424, 0);
            W32(a1 + 12412, 0);
            W32(a1 + 12416, 0);
            W32(a1 + 12420, 0);
        }
    }
}
