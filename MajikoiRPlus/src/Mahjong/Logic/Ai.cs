#pragma warning disable CS0162, CS0164, CS0168, CS0219
namespace MajikoiRPlus.Mahjong;

public static partial class Mj
{
    public static void ai_count_own_discards(int g, int a2)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0, n2 = 0, v4 = 0, v5 = 0, v6 = 0, cr1 = 0;
        v1 = 0;
        n1 = 34;
        do
        {
            v2 = v1 + a2;
            v1 = v1 + 4;
            W32(v2, 0);
            n1 = n1 - 1;
        } while (n1 != 0);
        v3 = 40;
        do
        {
            n2 = 4;
            v4 = g + v3 * 4 + 320;
            goto L_D3AC0;
        L_D3AAC:;
            W32(v5 - 512, I32(v5 - 512) + 1);
        L_D3AB8:;
            v4 = v4 + 400;
            n2 = n2 - 1;
            if (n2 == 0) goto L_D3B04;
        L_D3AC0:;
            do
            {
                v6 = I32(v4);
                if (v6 == 255) goto L_D3AB8;
                v5 = a2 + v6 * 4;
                if (v6 > 127) goto L_D3AAC;
                v4 = v4 + 400;
                W32(v5, I32(v5) + 1);
                n2 = n2 - 1;
            } while (n2 != 0);
        L_D3B04:;
            cr1 = Cmp(v3, 63);
            v3 = v3 + 1;
        } while ((cr1 & 2) == 0);
    }

    public static int ai_seat_wind_tile(int g, int a2)
    {
        int v1 = 0, v2 = 0, n1 = 0, v3 = 0;
        v1 = g + 7224;
        v2 = 0;
        n1 = 4;
        do
        {
            v3 = I32(v1);
            v1 = v1 + 4;
            if (v3 == a2)
            {
                return v2 + 27;
            }
            v2 = v2 + 1;
            n1 = n1 - 1;
        } while (n1 != 0);
        return 27;
    }

    public static int ai_round_wind_tile(int g)
    {
        int v1 = 0;
        v1 = ai_seat_wind_tile(g, I32(g + 7812) / 4);
        return v1;
    }

    public static void ai_unseen_tiles(int g, int a2, int a3, int a4)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0, v4 = 0, n2 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, n3 = 0, v10 = 0, v11 = 0;
        int v12 = 0, v13 = 0, n4 = 0, v14 = 0, v15 = 0, v16 = 0, cr1 = 0, v17 = 0, cr2 = 0;
        v1 = 0;
        n1 = 34;
        do
        {
            v2 = v1 + a4;
            v3 = v1 + a3;
            v1 = v1 + 4;
            WF32(v3, (float)(double)(4 - I32(v2)));
            n1 = n1 - 1;
        } while (n1 != 0);
        v4 = a2 * 400;
        n2 = 13;
        v5 = g + v4 + 320;
        do
        {
            v6 = v5;
            v5 = v5 + 4;
            v7 = I32(v6);
            if (v7 != 255)
            {
                WF32(a3 + v7 * 4, (float)(F32(a3 + v7 * 4) - 1.0));
            }
            n2 = n2 - 1;
        } while (n2 != 0);
        v8 = I32(g + v4 + 396);
        if (v8 != 255)
        {
            WF32(a3 + v8 * 4, (float)(F32(a3 + v8 * 4) - 1.0));
        }
        v9 = 0;
        n3 = 5;
        do
        {
            v10 = g + v9;
            v9 = v9 + 4;
            v11 = U8(v10 + 6723);
            if (v11 != 255)
            {
                WF32(a3 + v11 * 4, (float)(F32(a3 + v11 * 4) - 1.0));
            }
            n3 = n3 - 1;
        } while (n3 != 0);
        v12 = 0;
        do
        {
            v13 = 21;
            n4 = 19;
            v14 = g + v12 * 400 + 404;
            do
            {
                v15 = v14;
                v14 = v14 + 4;
                v16 = v13 / 5;
                cr1 = Cmp(v13, v16 * 5);
                v13 = v13 + 1;
                if ((cr1 & 2) == 0)
                {
                    v17 = I32(v15);
                    if (v17 != 255)
                    {
                        WF32(v17 * 4 + a3, (float)(F32(v17 * 4 + a3) - 1.0));
                    }
                }
                n4 = n4 - 1;
            } while (n4 != 0);
            cr2 = Cmp(v12, 3);
            v12 = v12 + 1;
        } while ((cr2 & 2) == 0);
    }

    public static int ai_is_dora(int g, int a2)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0;
        v1 = 0;
        n1 = 5;
        do
        {
            v2 = g + v1;
            v1 = v1 + 4;
            v3 = U8(v2 + 6723);
            if (v3 != 255)
            {
                if (v3 == a2)
                {
                    return 1;
                }
            }
            n1 = n1 - 1;
        } while (n1 != 0);
        return 0;
    }

    public static void ai_safety_suji(int a1, int a2, double f1)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0;
        if (a1 > 254)
        {
            return;
        }
        if (a1 > 26)
        {
            return;
        }
        v1 = a1 / 9;
        v2 = a2 + a1 * 4 + 12;
        v3 = a1 - v1 * 9;
        if (v3 > 2)
        {
            v4 = a2 + a1 * 4;
            if (v3 <= 5)
            {
                WF32(v4 + 12, (float)(f1 + F32(v4 + 12)));
                WF32(v4 - 12, (float)(f1 + F32(v4 - 12)));
                return;
            }
            if (v3 > 8)
            {
                return;
            }
            v2 = a1 * 4 + a2 - 12;
        }
        WF32(v2, (float)(F32(v2) + f1));
    }

    public static void ai_safety_from_discards(int g, int a2, int a3)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, cr1 = 0, v10 = 0, v11 = 0, cr2 = 0;
        int v12 = 0, cr3 = 0;
        v1 = 40;
        n1 = 24;
        v2 = -1;
        v3 = -1;
        v4 = g + a2 * 400 + 480;
        do
        {
            v5 = v4;
            v4 = v4 + 4;
            v6 = I32(v5);
            if (v6 != 255)
            {
                v3 = v1;
                if (v6 > 127)
                {
                    v2 = v1;
                }
            }
            v1 = v1 + 1;
            n1 = n1 - 1;
        } while (n1 != 0);
        if (v2 != -1)
        {
            v3 = v2;
        }
        v7 = v3;
        v8 = 0;
        v9 = (a2 * 100 + v3) * 4 + 320;
        do
        {
            cr1 = Cmp(v7, 39);
            v10 = v9;
            v7 = v7 - 1;
            v9 = v9 - 4;
            if ((cr1 & 4) != 0)
            {
                v11 = I32(g + v10);
                cr2 = Cmp(v11, 127);
                if (v11 != 255)
                {
                    if ((cr2 & 4) != 0)
                    {
                        v11 = v11 - 128;
                    }
                    v12 = v11;
                    if (v11 <= 26)
                    {
                        ai_safety_suji(v12, a3, 35.0);
                    }
                }
            }
            cr3 = Cmp(v8, 2);
            v8 = v8 + 1;
        } while ((cr3 & 2) == 0);
    }

    public static void ai_shape_clear(int a1)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0, n2 = 0, v4 = 0, v5 = 0, n3 = 0, v6 = 0;
        v1 = 0;
        n1 = 4;
        W32(a1 + 52, 0);
        W32(a1, 0);
        do
        {
            v2 = a1 + v1;
            v1 = v1 + 12;
            W32(v2 + 12, 255);
            W32(v2 + 4, 255);
            W32(v2 + 8, 255);
            n1 = n1 - 1;
        } while (n1 != 0);
        v3 = 0;
        n2 = 34;
        do
        {
            v4 = v3 + a1;
            v3 = v3 + 4;
            W32(v4 + 112, 0);
            n2 = n2 - 1;
        } while (n2 != 0);
        v5 = 0;
        n3 = 14;
        do
        {
            v6 = v5 + a1;
            v5 = v5 + 4;
            W32(v6 + 56, 255);
            n3 = n3 - 1;
        } while (n3 != 0);
    }

    public static void ai_tile_usefulness(int a2, int a3, int a4, int a5, int a6, int a7, int a8, int a9, int a10)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0;
        double x1 = 0, x2 = 0, x3 = 0, x4 = 0, x5 = 0, x6 = 0, x7 = 0, x8 = 0, x9 = 0, x10 = 0, x11 = 0, x12 = 0, x13 = 0, x14 = 0;
        double x15 = 0, x16 = 0, x17 = 0, x18 = 0, x19 = 0, x20 = 0, x21 = 0, x22 = 0, x23 = 0, x24 = 0, x25 = 0, x26 = 0, x27 = 0, x28 = 0;
        double x29 = 0, x30 = 0, x31 = 0, x32 = 0, x33 = 0, x34 = 0, x35 = 0, x36 = 0, x37 = 0, x38 = 0, x39 = 0, x40 = 0, x41 = 0, x42 = 0;
        double x43 = 0, x44 = 0, x45 = 0, x46 = 0, x47 = 0, x48 = 0, x49 = 0, x50 = 0, x51 = 0, x52 = 0, x53 = 0, x54 = 0, x55 = 0;
        W32(a10, 0);
        W32(a9, 0);
        W32(a8, 0);
        W32(a7, 0);
        W32(a6, 0);
        W32(a5, 0);
        if ((uint)a4 > 6U) goto L_D4154;
        switch (a4)
        {
            case 0:
                x10 = 0.0;
                v2 = a3 + a2 * 4;
                x11 = F32(v2);
                if (x11 > 1.0 || x11 == 1.0)
                {
                    x10 = (float)((float)((float)(F32(v2 - 4) + 0.0) + (float)(x11 - 1.0)) + F32(v2 + 8));
                }
                x12 = F32(v2 + 4);
                if (x12 > 1.0 || x12 == 1.0)
                {
                    x10 = (float)((float)((float)(x10 + F32(v2 - 4)) + (float)(x12 - 1.0)) + F32(v2 + 8));
                }
                WF32(a5, (float)((float)(x10 / 20.0) * 0.375));
                goto L_D4154;
            case 1:
                goto L_D4590;
            case 2:
                goto L_D3FFC;
            case 3:
                goto L_D44B0;
            case 4:
                goto L_D4368;
            case 5:
                v5 = a2 / 9;
                if (a2 == v5 * 9)
                {
                    x37 = 0.0;
                    v19 = a3 + a2 * 4;
                    x38 = F32(v19);
                    if (x38 > 1.0 || x38 == 1.0)
                    {
                        x37 = (float)((float)((float)((float)(x38 + x37) + F32(v19 + 4)) / 6.0) * 0.1899999976158142);
                    }
                    WF32(a8, x37);
                    x39 = F32(v19);
                    x40 = 0.0;
                    if (x39 > 1.0 || x39 == 1.0)
                    {
                        x40 = (float)((float)((float)((float)(x39 + x40) + F32(v19 + 8)) / 6.0) * 0.10000000149011612);
                    }
                    WF32(a9, x40);
                    goto L_D4154;
                }
                x18 = 0.0;
                v6 = a3 + a2 * 4;
                v7 = v6 - 8;
                v8 = v6 - 4;
                x19 = F32(v7);
                if (x19 > 1.0 || x19 == 1.0)
                {
                    x18 = (float)((float)((float)((float)(F32(v8) + x18) + F32(v6)) / 6.0) * 0.1899999976158142);
                }
                WF32(a8, x18);
                x20 = F32(v8);
                x21 = 0.0;
                if (!(x20 > 1.0) && !(x20 == 1.0)) goto L_D44A8;
                x22 = F32(v7);
                goto L_D4488;
            case 6:
                v3 = a2 / 9;
                if (a2 == v3 * 9)
                {
                    x41 = 0.0;
                    x42 = F32(a3 + a2 * 4);
                    if (x42 > 1.0 || x42 == 1.0)
                    {
                        x41 = (float)((float)((float)(x42 - 1.0) + 0.0) + F32(a3 + a2 * 4 + 8));
                    }
                    x43 = F32(a3 + a2 * 4 + 4);
                    if (x43 > 1.0 || x43 == 1.0)
                    {
                        x41 = (float)((float)(x41 + (float)(x43 - 1.0)) + F32(a3 + a2 * 4 + 8));
                    }
                    x44 = 0.0;
                    WF32(a9, (float)((float)(x41 / 12.0) * 0.10000000149011612));
                    x45 = F32(a3 + a2 * 4 + 12);
                    if (x45 > 1.0 || x45 == 1.0)
                    {
                        x44 = (float)((float)((float)(F32(a3 + a2 * 4 + 8) + 0.0) * 0.25) * 0.05000000074505806);
                    }
                    WF32(a10, x44);
                    goto L_D4154;
                }
                x13 = 0.0;
                v4 = a2 * 4 + a3;
                x14 = F32(v4);
                if (x14 > 1.0 || x14 == 1.0)
                {
                    x13 = (float)((float)(F32(v4 - 4) + 0.0) + (float)(x14 - 1.0));
                }
                x15 = F32(v4 + 4);
                if (x15 > 1.0 || x15 == 1.0)
                {
                    x13 = (float)((float)(x13 + x14) + (float)(x15 - 1.0));
                }
                x16 = 0.0;
                WF32(a9, (float)((float)(x13 * 0.125) * 0.10000000149011612));
                x17 = F32(v4 - 8);
                if (x17 > 1.0 || x17 == 1.0)
                {
                    x16 = (float)((float)((float)(F32(v4 - 4) + 0.0) * 0.25) * 0.05000000074505806);
                }
                WF32(a10, x16);
                goto L_D4154;
        }
        return;
        L_D3FFC:;
        x1 = 0.0;
        v1 = a3 + a2 * 4;
        x2 = F32(v1 - 4);
        if (x2 > 1.0 || x2 == 1.0)
        {
            x1 = (float)((float)((float)(F32(v1 - 8) + 0.0) + F32(v1)) + F32(v1 + 4));
        }
        x3 = F32(v1 + 4);
        if (x3 > 1.0 || x3 == 1.0)
        {
            x1 = (float)((float)((float)(x1 + x2) + F32(v1)) + F32(v1 + 8));
        }
        x4 = 0.0;
        WF32(a5, (float)((float)(x1 / 20.0) * 0.375));
        x5 = F32(v1 - 4);
        if (x5 > 1.0 || x5 == 1.0)
        {
            x4 = (float)((float)(F32(v1 - 8) + 0.0) + F32(v1 + 4));
        }
        x6 = F32(v1 + 4);
        if (x6 > 1.0 || x6 == 1.0)
        {
            x4 = (float)((float)(x4 + x5) + F32(v1 + 8));
        }
        x7 = 0.0;
        WF32(a6, (float)((float)(x4 * 0.0625) * 0.30000001192092896));
        x8 = F32(v1 - 8);
        if (x8 > 1.0 || x8 == 1.0)
        {
            x7 = (float)((float)(F32(v1 - 4) + 0.0) + F32(v1));
        }
        x9 = F32(v1 + 8);
        if (x9 > 1.0 || x9 == 1.0)
        {
            x7 = (float)((float)(x7 + F32(v1)) + F32(v1 + 4));
        }
        L_D4140:;
        WF32(a8, (float)((float)(x7 / 12.0) * 0.1899999976158142));
        L_D4154:;
        return;
        L_D4368:;
        v9 = a2 / 9;
        if (a2 - v9 * 9 == 1)
        {
            x46 = 0.0;
            v20 = a3 + a2 * 4;
            x47 = F32(v20 + 4);
            if (x47 > 1.0 || x47 == 1.0)
            {
                x46 = (float)((float)((float)((float)((float)(F32(v20 - 4) + x46) + F32(v20)) + F32(v20 + 8)) / 10.0) * 0.375);
            }
            WF32(a5, x46);
            x48 = F32(v20 + 4);
            x49 = 0.0;
            x50 = 0.0;
            if (x48 > 1.0 || x48 == 1.0)
            {
                x49 = (float)((float)(F32(v20 - 4) + x50) + F32(v20 + 8));
                x50 = (float)((float)(x49 * 0.125) * 0.30000001192092896);
            }
            WF32(a6, x50);
            x51 = F32(v20 + 8);
            if (x51 > 1.0 || x51 == 1.0)
            {
                x49 = (float)((float)(x49 + F32(v20)) + F32(v20 + 4));
            }
            x52 = 0.0;
            WF32(a8, (float)((float)(x49 / 6.0) * 0.1899999976158142));
            x53 = F32(v20 - 4);
            if (x53 > 1.0 || x53 == 1.0)
            {
                x52 = (float)((float)((float)((float)(F32(v20) + 0.0) + F32(v20 + 4)) / 6.0) * 0.10000000149011612);
            }
            WF32(a9, x52);
            goto L_D4154;
        }
        x23 = 0.0;
        v6 = a3 + a2 * 4;
        v10 = v6 - 4;
        v11 = v6 - 8;
        v12 = v6 + 4;
        x24 = F32(v10);
        if (x24 > 1.0 || x24 == 1.0)
        {
            x23 = (float)((float)((float)((float)((float)(F32(v11) + x23) + F32(v6)) + F32(v12)) / 10.0) * 0.375);
        }
        WF32(a5, x23);
        x25 = F32(v10);
        x26 = 0.0;
        if (x25 > 1.0 || x25 == 1.0)
        {
            x26 = (float)((float)((float)((float)(F32(v11) + x26) + F32(v12)) * 0.125) * 0.30000001192092896);
        }
        WF32(a6, x26);
        x27 = F32(v11);
        x28 = 0.0;
        if (x27 > 1.0 || x27 == 1.0)
        {
            x28 = (float)((float)((float)((float)(F32(v10) + x28) + F32(v6)) / 6.0) * 0.1899999976158142);
        }
        WF32(a8, x28);
        x29 = F32(v12);
        x21 = 0.0;
        if (!(x29 > 1.0) && !(x29 == 1.0)) goto L_D44A8;
        x22 = F32(v10);
        L_D4488:;
        x21 = (float)((float)((float)((float)(x22 + x21) + F32(v6)) / 6.0) * 0.10000000149011612);
        L_D44A8:;
        WF32(a9, x21);
        goto L_D4154;
        L_D44B0:;
        v13 = a2 / 9;
        if ((uint)(a2 - v13 * 9) <= 1U)
        {
            x30 = 1.0;
            x54 = 0.0;
            v14 = a3 + a2 * 4;
            v21 = v14 + 12;
            v22 = v14 + 16;
            v17 = v14;
            if (F32(v21) > 1.0 || F32(v21) == 1.0)
            {
                v22 = v14 + 16;
                x54 = (float)((float)((float)((float)(F32(v17 + 4) + x54) + F32(v22)) * 0.125) * 0.30000001192092896);
            }
            WF32(a6, x54);
            x55 = 0.0;
            if (F32(v22) > x30 || F32(v22) == x30)
            {
                x55 = (float)((float)((float)((float)(F32(v17 + 4) + 0.0) + F32(v21)) * 0.125) * 0.20000000298023224);
            }
            WF32(a7, x55);
            goto L_D4574;
        }
        x30 = 1.0;
        x31 = 0.0;
        v14 = a3 + a2 * 4;
        v15 = v14 - 4;
        v16 = v14 - 8;
        v17 = v14;
        if (F32(v15) > 1.0 || F32(v15) == 1.0)
        {
            v16 = v14 - 8;
            x31 = (float)((float)((float)((float)(F32(v16) + x31) + F32(v17 + 4)) * 0.125) * 0.30000001192092896);
        }
        WF32(a6, x31);
        x32 = 0.0;
        if (F32(v16) > x30 || F32(v16) == x30)
        {
            x32 = (float)((float)((float)((float)(F32(v15) + x32) + F32(v17 + 4)) * 0.125) * 0.20000000298023224);
        }
        WF32(a7, x32);
        L_D4574:;
        x7 = 0.0;
        x33 = F32(v14);
        if (x33 >= x30) goto L_D468C;
        goto L_D46A0;
        L_D4590:;
        x30 = 1.0;
        x34 = 0.0;
        v18 = a3 + a2 * 4;
        v17 = v18;
        if (F32(v18 - 4) > 1.0 || F32(v18 - 4) == 1.0)
        {
            x34 = (float)((float)(F32(v18 - 8) + 0.0) + F32(v17 + 4));
        }
        if (F32(v18 + 12) > x30 || F32(v18 + 12) == x30)
        {
            x34 = (float)((float)(x34 + F32(v17 + 4)) + F32(v18 + 16));
        }
        x35 = 0.0;
        WF32(a6, (float)((float)(x34 * 0.0625) * 0.30000001192092896));
        if (F32(v18 - 8) > x30 || F32(v18 - 8) == x30)
        {
            x35 = (float)((float)(F32(v18 - 4) + 0.0) + F32(v17 + 4));
        }
        if (F32(v18 + 16) > x30 || F32(v18 + 16) == x30)
        {
            x35 = (float)((float)(x35 + F32(v17 + 4)) + F32(v18 + 12));
        }
        x7 = 0.0;
        WF32(a7, (float)((float)(x35 * 0.0625) * 0.20000000298023224));
        x33 = F32(v18);
        if (!(x33 > x30) && !(x33 == x30)) goto L_D46A0;
        L_D468C:;
        x7 = (float)((float)((float)(x33 - x30) + 0.0) + F32(v17 + 4));
        L_D46A0:;
        x36 = F32(v17 + 8);
        if (!(x36 > x30) && !(x36 == x30)) goto L_D4140;
        x7 = (float)((float)(x7 + F32(v17 + 4)) + (float)(x36 - x30));
        goto L_D4140;
    }

    public static void ai_discard_value(int a1, int a2, int a3, int a4, int a5, int a6, int a7)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0;
        int v29 = 0;
        double x1 = 0, x2 = 0, x3 = 0, x4 = 0, x5 = 0, x6 = 0, x7 = 0, x8 = 0, x9 = 0, x10 = 0, x11 = 0, x12 = 0, x13 = 0, x14 = 0;
        double x15 = 0, x16 = 0, x17 = 0, x18 = 0, x19 = 0, x20 = 0, x21 = 0, x22 = 0, x23 = 0;
        int sp = Enter(224);
        if (a2 > 26) goto L_D4BC0;
        v1 = a2 / 9;
        v2 = a2 - v1 * 9;
        if ((uint)(v2 - 1) <= 5U)
        {
            v11 = a2 * 4;
            if (I32(a3 + v11 + 4) == 0) goto L_D4A28;
            ai_tile_usefulness(a2, a5, 0, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
            v12 = a5 + v11;
            v13 = a4 + v11;
            x5 = (float)(F32(sp + 148) * 0.0 + (float)(F32(sp + 132) * 0.0 + (float)(F32(sp + 136) * 0.0 + (float)(F32(sp + 140) * 0.0 + (float)(F32(sp + 144) * 0.0 + (float)((float)(F32(v12) + F32(v12 + 4)) * F32(sp + 128) + (float)(F32(v12 - 4) + F32(v12 + 8))))))));
            if (F32(v13) < x5)
            {
                WF32(v13, x5);
            }
            v3 = 1;
            if (!(F32(v13 + 4) < x5)) goto L_D4A2C;
            WF32(v13 + 4, x5);
            goto L_D4A2C;
        }
        L_D4A28:;
        v3 = 0;
        L_D4A2C:;
        v4 = v2 - 2;
        if ((uint)v4 > 2U)
        {
            if ((uint)v4 > 4U) goto L_D4B1C;
            v5 = a2 * 4;
            v6 = a3 + v5;
            goto L_D4A50;
        }
        v5 = a2 * 4;
        v6 = a3 + v5;
        if (I32(v6 + 8) != 0)
        {
            ai_tile_usefulness(a2, a5, 1, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
            v25 = a5 + v5;
            v26 = a4 + v5;
            x23 = (float)(F32(sp + 148) * 0.0 + (float)(F32(sp + 132) * 0.0 + (float)((float)(F32(v25) + F32(v25 + 8)) * F32(sp + 136) + (float)((float)(F32(v25 - 8) + F32(v25 + 16)) * F32(sp + 140) + (float)((float)(F32(v25 - 4) + F32(v25 + 12)) * F32(sp + 144) + (float)(F32(sp + 128) * 0.0 + F32(v25 + 4)))))));
            if (F32(v26) < x23)
            {
                WF32(v26, x23);
            }
            v3 = 1;
            if (!(F32(v26 + 8) < x23)) goto L_D4A50;
            WF32(v26 + 8, x23);
        }
        L_D4A50:;
        if (I32(v6) > 1)
        {
            ai_tile_usefulness(a2, a5, 2, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
            v7 = a5 + v5;
            x1 = (float)(F32(v7 - 4) + F32(v7 + 4));
            x2 = (float)(F32(sp + 148) * 0.0 + (float)(F32(sp + 132) * 0.0 + (float)((float)(F32(v7 - 8) + F32(v7 + 8)) * F32(sp + 136) + (float)(F32(sp + 140) * 0.0 + (float)(x1 * F32(sp + 144) + (float)(x1 * F32(sp + 128) + F32(v7)))))));
            if (v2 == 4)
            {
                x2 = (float)(x2 * 1.024999976158142);
            }
            v8 = a4 + v5;
            v3 = 1;
            if (F32(v8) < x2)
            {
                WF32(v8, x2);
            }
        }
        L_D4B1C:;
        if ((uint)v2 <= 1U) goto L_D4D50;
        if (v2 == 5) goto L_D4D50;
        if (v2 == 6) goto L_D4D50;
        L_D4B34:;
        if (v2 == 1) goto L_D4FE8;
        if (v2 == 7) goto L_D4FE8;
        L_D4B44:;
        if (v2 == 0) goto L_D4E3C;
        if (v2 == 8) goto L_D4E3C;
        L_D4B54:;
        if (v2 == 7)
        {
            v17 = a2 * 4;
            v18 = a3 + v17;
            goto L_D4EF4;
        }
        L_D4B5C:;
        if ((v3 & 0xFF) != 0) goto L_D4B88;
        v9 = a2 * 4;
        L_D4B6C:;
        x3 = 0.0;
        v10 = v9 + a4;
        if (!(F32(v10) < 0.0)) goto L_D4B88;
        L_D4B84:;
        WF32(v10, x3);
        L_D4B88:;
        Leave(224);
        return;
        L_D4BC0:;
        v9 = a2 * 4;
        if (I32(v9 + a3) <= 1) goto L_D4B6C;
        WF32(sp + 148, 0.0);
        WF32(sp + 132, 0.0);
        WF32(sp + 136, 0.0);
        x4 = F32(v9 + a5);
        WF32(sp + 140, 0.0);
        WF32(sp + 144, 0.0);
        WF32(sp + 128, 0.0);
        x3 = (float)((float)((float)((float)((float)((float)(x4 + 0.0) + 0.0) + 0.0) + 0.0) + 0.0) + 0.0);
        if (a2 <= 30)
        {
            if (a2 == a6) goto L_D4C20;
            if (a2 != a7) goto L_D4C28;
        }
        L_D4C20:;
        x3 = (float)(x3 * 2.5);
        L_D4C28:;
        v10 = a4 + v9;
        if (F32(v10) < x3) goto L_D4B84;
        Leave(224);
        return;
        L_D4D50:;
        v14 = a2 * 4;
        if (I32(a3 + v14 + 8) == 0) goto L_D4B34;
        ai_tile_usefulness(a2, a5, 3, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
        if ((uint)v2 <= 1U)
        {
            x6 = (float)(F32(a5 + v14) + F32(a5 + v14 + 8));
            x7 = F32(a5 + v14 + 4);
            x9 = F32(a5 + v14 + 12);
            x8 = F32(a5 + v14 + 16);
            goto L_D4DD4;
        }
        v15 = a5 + v14;
        x6 = (float)(F32(v15) + F32(v15 + 8));
        x7 = F32(v15 + 4);
        x8 = F32(v15 - 8);
        x9 = F32(v15 - 4);
        L_D4DD4:;
        v16 = a4 + v14;
        x10 = (float)(F32(sp + 148) * 0.0 + (float)(F32(sp + 132) * 0.0 + (float)(x6 * F32(sp + 136) + (float)(x8 * F32(sp + 140) + (float)(x9 * F32(sp + 144) + (float)(F32(sp + 128) * 0.0 + x7))))));
        if (F32(v16) < x10)
        {
            WF32(v16, x10);
        }
        v3 = 1;
        if (!(F32(v16 + 8) < x10)) goto L_D4B34;
        WF32(v16 + 8, x10);
        goto L_D4B34;
        L_D4E3C:;
        v17 = a2 * 4;
        v18 = a3 + v17;
        if (I32(v18) > 1)
        {
            ai_tile_usefulness(a2, a5, 5, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
            if (v2 != 0)
            {
                v27 = a5 + v17;
                x11 = F32(v27 - 4);
                x13 = F32(v27 - 8);
                x12 = F32(v27);
                goto L_D4EA0;
            }
            v19 = a5 + v17;
            x11 = F32(v19 + 4);
            x12 = F32(v19);
            x13 = F32(v19 + 8);
        L_D4EA0:;
            v20 = a4 + v17;
            v3 = 1;
            x14 = (float)(F32(sp + 148) * 0.0 + (float)(x11 * F32(sp + 132) + (float)(x13 * F32(sp + 136) + (float)(F32(sp + 140) * 0.0 + (float)(F32(sp + 144) * 0.0 + (float)(F32(sp + 128) * 0.0 + x12))))));
            if (F32(v20) < x14)
            {
                WF32(v20, x14);
            }
        }
        if (v2 != 0) goto L_D4B54;
        L_D4EF4:;
        if (I32(v18 + 4) == 0) goto L_D4B5C;
        ai_tile_usefulness(a2, a5, 6, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
        if (v2 == 0)
        {
            v28 = a5 + v17;
            x15 = (float)(F32(v28) + F32(v28 + 4));
            x16 = F32(v28 + 12);
            x17 = F32(v28 + 8);
            goto L_D4F68;
        }
        v21 = a5 + v17;
        x15 = (float)(F32(v21) + F32(v21 + 4));
        x16 = F32(v21 - 8);
        x17 = F32(v21 - 4);
        L_D4F68:;
        v22 = a4 + v17;
        x3 = (float)((float)(x16 * F32(sp + 148) + (float)(x15 * F32(sp + 132) + (float)(F32(sp + 136) * 0.0 + (float)(F32(sp + 140) * 0.0 + (float)(F32(sp + 144) * 0.0 + (float)(F32(sp + 128) * 0.0 + x17)))))) * 0.625);
        if (F32(v22) < x3)
        {
            WF32(v22, x3);
        }
        v10 = v22 + 4;
        if (F32(v10) < x3) goto L_D4B84;
        goto L_D4B88;
        L_D4FE8:;
        v23 = a2 * 4;
        if (I32(a3 + v23) <= 1) goto L_D4B44;
        ai_tile_usefulness(a2, a5, 4, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
        if (v2 == 1)
        {
            v29 = a5 + v23;
            x18 = F32(v29 + 8);
            x19 = F32(v29 - 4);
            x21 = F32(v29);
            x20 = F32(v29 + 4);
            goto L_D5060;
        }
        v24 = a5 + v23;
        x18 = F32(v24 - 8);
        x19 = F32(v24 + 4);
        x20 = F32(v24 - 4);
        x21 = F32(v24);
        L_D5060:;
        v3 = 1;
        x22 = (float)(F32(sp + 148) * 0.0 + (float)(x19 * F32(sp + 132) + (float)(x18 * F32(sp + 136) + (float)(F32(sp + 140) * 0.0 + (float)(x20 * F32(sp + 144) + (float)(x20 * F32(sp + 128) + x21))))));
        if (!(F32(a4 + v23) < x22)) goto L_D4B44;
        WF32(a4 + v23, x22);
        goto L_D4B44;
    }

    public static void ai_discard_values_all(int a1, int a2, int a3, int a4, int a5, int a6, int a7)
    {
        int n1 = 0, v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, cr1 = 0, v8 = 0, v9 = 0, cr2 = 0;
        n1 = 34;
        v1 = 0;
        do
        {
            v2 = a7 + v1;
            v3 = v1 + a3;
            v4 = v1 + a2;
            v1 = v1 + 4;
            v5 = I32(v2 + 52);
            WF32(v3, F32(v2 + 440));
            W32(v4, v5);
            n1 = n1 - 1;
        } while (n1 != 0);
        v6 = 0;
        v7 = a2;
        goto L_D5308;
        L_D52FC:;
        cr1 = Cmp(v6, 33);
        v6 = v6 + 1;
        if ((cr1 & 2) != 0) goto L_D5348;
        L_D5308:;
        do
        {
            v8 = v6;
            v9 = I32(v7);
            v7 = v7 + 4;
            if (v9 == 0) goto L_D52FC;
            ai_discard_value(a1, v8, a2, a3, a4, a5, a6);
            cr2 = Cmp(v6, 33);
            v6 = v6 + 1;
        } while ((cr2 & 2) == 0);
        L_D5348:;
    }

    public static void ai_suit_neighbours(int a1, int a2, double f1)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, n1 = 0, v7 = 0;
        if (a1 > 26)
        {
            return;
        }
        v1 = -7;
        v2 = a1 / 9;
        v3 = v2 * 9;
        v4 = a1 - v3;
        if (v4 <= 6)
        {
            v1 = -4;
            if (v4 > 4) goto L_D53B0;
            if (v4 != 4)
            {
                v1 = -2;
                if (v4 > 1) goto L_D53B0;
                v1 = 1;
                goto L_D53B0;
            }
            v6 = a2 + v3 * 4;
            n1 = 9;
            do
            {
                v7 = v6;
                v6 = v6 + 4;
                WF32(v7, (float)(f1 + F32(v7)));
                n1 = n1 - 1;
            } while (n1 != 0);
            return;
        }
        L_D53B0:;
        v5 = v1 + a1;
        WF32(v5 * 4 + a2, (float)(F32(v5 * 4 + a2) + f1));
        WF32(a2 + v5 * 4 + 12, (float)(f1 + F32(a2 + v5 * 4 + 12)));
        WF32(a2 + v5 * 4 + 24, (float)(f1 + F32(a2 + v5 * 4 + 24)));
    }

    public static void ai_threat_scan(int g, int a2, int a3, int a4, int a5)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, n1 = 0, v6 = 0, cr1 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, n2 = 0, v11 = 0;
        int v12 = 0, v13 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, n3 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0;
        int cr2 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0, n4 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0;
        int v37 = 0, v38 = 0, v39 = 0, n5 = 0, v40 = 0, v41 = 0, cr3 = 0, v42 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, cr4 = 0;
        int v48 = 0, v49 = 0, v50 = 0, v51 = 0, v52 = 0, cr5 = 0, v53 = 0, v54 = 0, n6 = 0, v55 = 0, v56 = 0, v57 = 0, v58 = 0, v59 = 0;
        int v60 = 0, n7 = 0, v61 = 0, v62 = 0, v63 = 0, v64 = 0, cr6 = 0, v65 = 0, v66 = 0, v67 = 0, v68 = 0, v69 = 0, v70 = 0, v71 = 0;
        int v72 = 0, v73 = 0, v74 = 0, cr7 = 0, v75 = 0, v76 = 0, cr8 = 0, v77 = 0, v78 = 0, n8 = 0, cr9 = 0, cr10 = 0, v79 = 0, v80 = 0;
        int v81 = 0, v82 = 0, v83 = 0, v84 = 0, v85 = 0, v86 = 0, v87 = 0, v88 = 0, v89 = 0, v90 = 0, v91 = 0, v92 = 0, v93 = 0, v94 = 0;
        int v95 = 0, v96 = 0, v97 = 0, v98 = 0, v99 = 0, v100 = 0, v101 = 0, v102 = 0, v103 = 0, v104 = 0, v105 = 0, v106 = 0, v107 = 0, v108 = 0;
        int v109 = 0, v110 = 0;
        double x1 = 0, x2 = 0, x3 = 0, x4 = 0, x5 = 0, x6 = 0, x7 = 0, x8 = 0, x9 = 0, x10 = 0, x11 = 0, x12 = 0, x13 = 0, x14 = 0;
        double x15 = 0, x16 = 0, x17 = 0, x18 = 0, x19 = 0, x20 = 0, x21 = 0, x22 = 0, x23 = 0, x24 = 0, x25 = 0, x26 = 0, x27 = 0, x28 = 0;
        double x29 = 0, x30 = 0, x31 = 0, x32 = 0, x33 = 0, x34 = 0, x35 = 0, x36 = 0, x37 = 0, x38 = 0;
        int sp = Enter(272);
        v1 = 0;
        v2 = 0;
        v3 = 480;
        do
        {
            v4 = v2 + (sp + 112);
            W32(v4, 255);
            if (a2 != v1)
            {
                v5 = g + v3;
                n1 = 24;
                goto L_D5508;
            L_D54FC:;
                W32(v4, v6 - 128);
            L_D5500:;
                v5 = v5 + 4;
                n1 = n1 - 1;
                if (n1 == 0) goto L_D5530;
            L_D5508:;
                do
                {
                    v6 = I32(v5);
                    if (v6 == 255) goto L_D5500;
                    if (v6 > 127) goto L_D54FC;
                    W32(v4, v6);
                    v5 = v5 + 4;
                    n1 = n1 - 1;
                } while (n1 != 0);
            }
        L_D5530:;
            cr1 = Cmp(v1, 3);
            v3 = v3 + 400;
            v2 = v2 + 4;
            v1 = v1 + 1;
        } while ((cr1 & 2) == 0);
        v7 = a2 - 1;
        if (v7 < 0)
        {
            v7 = 3;
        }
        v8 = v7 * 4;
        v9 = a3 - 4;
        v10 = a3;
        n2 = 34;
        v11 = v9;
        v12 = 0;
        v13 = 0;
        L_D5584:;
        if (I32(v13 + a4) == 0) goto L_D5624;
        if (I32(sp + v8 + 112) == v12)
        {
            v81 = v13 + a5;
            WF32(v81, (float)(F32(v81) + 100.0));
        }
        if (v12 > 26) goto L_D5624;
        v14 = v13 + a3;
        if (!(F32(v14) == 0.0)) goto L_D5624;
        v15 = v12 / 9;
        v16 = v12 - v15 * 9;
        if (v16 == 0) goto L_D5624;
        if (v16 == 8) goto L_D5624;
        if (v16 == 1) goto L_D638C;
        v17 = v11;
        if (v16 == 7)
        {
            if (!(F32(v17) == 0.0)) goto L_D5604;
            goto L_D639C;
        }
        L_D5604:;
        if (F32(v17) == 0.0)
        {
            if (F32(v10 + 4) == 0.0)
            {
                v102 = v13 + a5;
                v12 = v12 + 1;
                v13 = v13 + 4;
                v10 = v10 + 4;
                v11 = v11 + 4;
                WF32(v102, (float)(F32(v102) + 100.0));
                n2 = n2 - 1;
                if (n2 != 0) goto L_D5584;
                goto L_D5638;
            }
        }
        L_D5624:;
        v12 = v12 + 1;
        v13 = v13 + 4;
        v10 = v10 + 4;
        v11 = v11 + 4;
        n2 = n2 - 1;
        if (n2 != 0) goto L_D5584;
        L_D5638:;
        v18 = a3 + 4;
        v19 = v18;
        v20 = v9;
        n3 = 34;
        v21 = 0;
        v22 = 0;
        L_D5670:;
        if (I32(v22 + a4) == 0) goto L_D56EC;
        if (v21 > 26) goto L_D5E04;
        v23 = v21 / 9;
        v24 = v21 - v23 * 9;
        if (v24 == 1) goto L_D5EA8;
        if (v24 <= 1)
        {
            if (v24 != 0) goto L_D56CC;
            if (!(F32(v22 + a3) == 0.0)) goto L_D56EC;
            if (!(F32(v19) == 0.0)) goto L_D56EC;
            goto L_D5E18;
        }
        if (v24 == 7)
        {
            if (!(F32(v20) == 0.0)) goto L_D56D4;
            x17 = F32(v22 + a3);
            if (!(x17 < 1.0) && !(x17 == 1.0)) goto L_D56D4;
            x18 = F32(v19);
            if (!(x18 < 2.0) && !(x18 == 2.0)) goto L_D56D4;
            goto L_D5EE0;
        }
        cr2 = Cmp(v24, 8);
        if (v24 == 8)
        {
            if (!(F32(v20) == 0.0)) goto L_D56D0;
            if (!(F32(v22 + a3) == 0.0)) goto L_D56D0;
            v100 = v22 + a5;
            WF32(v100, (float)(F32(v100) + 99.0));
            goto L_D56D0;
        }
        if (v24 == 0) goto L_D56EC;
        L_D56CC:;
        cr2 = Cmp(v24, 8);
        L_D56D0:;
        if ((cr2 & 2) != 0) goto L_D56EC;
        L_D56D4:;
        if (F32(v22 + a3) <= 1.0) goto L_D5F0C;
        L_D56EC:;
        v21 = v21 + 1;
        v22 = v22 + 4;
        v19 = v19 + 4;
        v20 = v20 + 4;
        n3 = n3 - 1;
        if (n3 != 0) goto L_D5670;
        v25 = v18;
        v26 = a3;
        v27 = v9;
        v28 = 0;
        n4 = 34;
        v29 = 0;
        goto L_D5784;
        L_D5740:;
        v30 = v28 / 9;
        v31 = v28 - v30 * 9;
        if (v31 == 0) goto L_D5E48;
        if (v31 == 8)
        {
            v86 = v27;
            v87 = v29 + a3;
            if (F32(v27) == 0.0)
            {
                if (F32(v87) <= 1.0)
                {
                    v108 = v29 + a5;
                    WF32(v108, (float)(F32(v108) + 90.0));
                }
            }
            if (!(F32(v87 - 8) == 0.0)) goto L_D576C;
            x19 = F32(v86);
            if (!(x19 < 1.0) && !(x19 == 1.0)) goto L_D576C;
            x20 = F32(v87);
            if (!(x20 < 1.0) && !(x20 == 1.0)) goto L_D576C;
            goto L_D5E90;
        }
        L_D576C:;
        v28 = v28 + 1;
        v29 = v29 + 4;
        v25 = v25 + 4;
        v26 = v26 + 4;
        v27 = v27 + 4;
        n4 = n4 - 1;
        if (n4 == 0) goto L_D57E4;
        L_D5784:;
        do
        {
            if (I32(v29 + a4) == 0) goto L_D576C;
            if (v28 <= 26) goto L_D5740;
            x1 = F32(v29 + a3);
            if (!(x1 < 1.0) && !(x1 == 1.0)) goto L_D576C;
            v32 = v29 + a5;
            v28 = v28 + 1;
            v29 = v29 + 4;
            v25 = v25 + 4;
            v26 = v26 + 4;
            v27 = v27 + 4;
            WF32(v32, (float)(F32(v32) + 80.0));
            n4 = n4 - 1;
        } while (n4 != 0);
        L_D57E4:;
        v33 = a3;
        v34 = v9;
        v35 = v18;
        v36 = a3 - 8;
        v37 = 0;
        v38 = 0;
        v39 = a3;
        n5 = 34;
        L_D5838:;
        if (I32(v38 + a4) == 0) goto L_D58EC;
        if (v37 > 26) goto L_D58EC;
        v40 = v37 / 9;
        v41 = v37 - v40 * 9;
        if (v41 == 1)
        {
            x21 = F32(v34);
            if (!(x21 < 2.0) && !(x21 == 2.0)) goto L_D58A4;
            x22 = F32(v39);
            if (!(x22 < 2.0) && !(x22 == 2.0)) goto L_D58A4;
            if (!(F32(v35) == 0.0)) goto L_D58A4;
            v88 = v38 + a5;
            WF32(v88, (float)(F32(v88) + 65.0));
            goto L_D58A4;
        }
        if (v41 <= 1) goto L_D60AC;
        if (v41 == 7)
        {
            if (!(F32(v34) == 0.0)) goto L_D58A4;
            x23 = F32(v39);
            if (!(x23 < 2.0) && !(x23 == 2.0)) goto L_D58A4;
            x24 = F32(v35);
            if (!(x24 < 2.0) && !(x24 == 2.0)) goto L_D58A4;
            v89 = v38 + a5;
            WF32(v89, (float)(F32(v89) + 65.0));
            goto L_D58A4;
        }
        cr3 = Cmp(v41, 8);
        if (v41 == 8) goto L_D61CC;
        if (v41 == 0) goto L_D58EC;
        L_D589C:;
        cr3 = Cmp(v41, 8);
        L_D58A0:;
        if ((cr3 & 2) != 0) goto L_D58EC;
        L_D58A4:;
        x2 = F32(v39);
        if (x2 < 2.0 || x2 == 2.0)
        {
            if (F32(v34) == 0.0)
            {
                if (F32(v35) == 0.0)
                {
                    v42 = v38 + a5;
                    WF32(v42, (float)(F32(v42) + 70.0));
                }
            }
        }
        L_D58EC:;
        v37 = v37 + 1;
        v38 = v38 + 4;
        v39 = v39 + 4;
        v33 = v33 + 4;
        v34 = v34 + 4;
        v35 = v35 + 4;
        v36 = v36 + 4;
        n5 = n5 - 1;
        if (n5 != 0) goto L_D5838;
        v43 = v9;
        v44 = 0;
        v45 = sp + v7 * 4;
        v46 = 0;
        goto L_D5964;
        L_D5944:;
        if (v47 == 8) goto L_D6140;
        L_D594C:;
        cr4 = Cmp(v44, 33);
        v46 = v46 + 4;
        v18 = v18 + 4;
        v43 = v43 + 4;
        v44 = v44 + 1;
        if ((cr4 & 2) != 0) goto L_D5A5C;
        L_D5964:;
        if (I32(v46 + a4) == 0) goto L_D594C;
        if (v44 > 26) goto L_D594C;
        v48 = v44 / 9;
        v47 = v44 - v48 * 9;
        if (v47 != 0) goto L_D5944;
        v49 = v46 + a3;
        x3 = F32(v49);
        if (x3 < 2.0 || x3 == 2.0)
        {
            if (F32(v18) <= 1.0)
            {
                if (!(F32(v49 + 8) == 1.0)) goto L_D59D4;
                v105 = v46 + a5;
                WF32(v105, (float)(F32(v105) + 35.0));
            }
        }
        L_D59D4:;
        x4 = F32(v49);
        if (x4 < 3.0 || x4 == 3.0)
        {
            if (F32(v18) == 0.0)
            {
                v50 = v46 + a5;
                WF32(v50, (float)(F32(v50) + 5.0));
            }
        }
        if (I32(v45 + 112) - 3 != v44) goto L_D594C;
        v51 = ai_is_dora(g, v44);
        if ((v51 & 0xFF) != 0) goto L_D594C;
        L_D5A30:;
        v52 = v46 + a5;
        cr5 = Cmp(v44, 33);
        v46 = v46 + 4;
        v18 = v18 + 4;
        v43 = v43 + 4;
        v44 = v44 + 1;
        WF32(v52, (float)(F32(v52) + 35.0));
        if ((cr5 & 2) == 0) goto L_D5964;
        L_D5A5C:;
        v53 = 0;
        v54 = 0;
        n6 = 34;
        v55 = a3;
        goto L_D5AE0;
        L_D5A8C:;
        v56 = v55;
        x5 = F32(v55);
        if (!(x5 < 2.0) && !(x5 == 2.0)) goto L_D5AD0;
        x6 = F32(v56 + 4);
        if (!(x6 < 2.0) && !(x6 == 2.0)) goto L_D5AD0;
        if (!(F32(v56 + 8) == 1.0)) goto L_D5AD0;
        L_D5ABC:;
        v57 = v54 + a5;
        WF32(v57, (float)(F32(v57) + 30.0));
        L_D5AD0:;
        v53 = v53 + 1;
        v54 = v54 + 4;
        v55 = v55 + 4;
        n6 = n6 - 1;
        if (n6 == 0) goto L_D5B7C;
        L_D5AE0:;
        do
        {
            if (I32(v54 + a4) == 0) goto L_D5AD0;
            if (v53 > 26) goto L_D5AD0;
            v58 = v53 / 9;
            v59 = v53 - v58 * 9;
            if (v59 == 0) goto L_D5A8C;
            if (v59 != 8) goto L_D5AD0;
            x7 = F32(v55 - 8);
            if (!(x7 < 2.0) && !(x7 == 2.0)) goto L_D5AD0;
            x8 = F32(v55 - 4);
            if (!(x8 < 2.0) && !(x8 == 2.0)) goto L_D5AD0;
            if (F32(v55) <= 2.0) goto L_D5ABC;
            v53 = v53 + 1;
            v54 = v54 + 4;
            v55 = v55 + 4;
            n6 = n6 - 1;
        } while (n6 != 0);
        L_D5B7C:;
        v60 = 0;
        n7 = 34;
        v61 = 0;
        v62 = a3 - 8;
        goto L_D5BD8;
        L_D5BA4:;
        x9 = F32(v63 + 8);
        v64 = v61 + a5;
        if (!(x9 < 1.0) && !(x9 == 1.0)) goto L_D5BC8;
        L_D5BBC:;
        WF32(v64, (float)(F32(v64) + 20.0));
        L_D5BC8:;
        v60 = v60 + 1;
        v61 = v61 + 4;
        v62 = v62 + 4;
        n7 = n7 - 1;
        if (n7 == 0) goto L_D5C54;
        L_D5BD8:;
        do
        {
            cr6 = Cmp(v60, 26);
            if (I32(v61 + a4) == 0) goto L_D5BC8;
            v65 = v60 >> 31;
            if ((cr6 & 4) != 0) goto L_D5BC8;
            v63 = a3 + v61;
            v66 = (MulHi(v60, 0x38E38E39) >> 1) - v65;
            v67 = v60 - v66 * 9;
            if (v67 == 0) goto L_D5BA4;
            v68 = v62;
            if (v67 != 8) goto L_D5BC8;
            v64 = v61 + a5;
            if (F32(v68) <= 1.0) goto L_D5BBC;
            v60 = v60 + 1;
            v61 = v61 + 4;
            v62 = v62 + 4;
            n7 = n7 - 1;
        } while (n7 != 0);
        L_D5C54:;
        v69 = 0;
        v70 = 0;
        v71 = a3 - 4;
        goto L_D5CE0;
        L_D5C7C:;
        v72 = v69 / 9;
        v73 = v69 - v72 * 9;
        if (v73 != 0)
        {
            if (v73 != 8) goto L_D5CCC;
            x29 = F32(v71);
            if (!(x29 < 1.0) && !(x29 == 1.0)) goto L_D5CCC;
            goto L_D5CB8;
        }
        x10 = F32(a3 + v70 + 4);
        if (!(x10 < 1.0) && !(x10 == 1.0)) goto L_D5CCC;
        L_D5CB8:;
        v74 = v70 + a5;
        WF32(v74, (float)(F32(v74) + 20.0));
        L_D5CCC:;
        cr7 = Cmp(v69, 33);
        v70 = v70 + 4;
        v71 = v71 + 4;
        v69 = v69 + 1;
        if ((cr7 & 2) != 0) goto L_D5D54;
        L_D5CE0:;
        do
        {
            if (I32(v70 + a4) == 0) goto L_D5CCC;
            if (v69 <= 26) goto L_D5C7C;
            x11 = F32(v70 + a3);
            if (!(x11 < 2.0) && !(x11 == 2.0)) goto L_D5CCC;
            v75 = ai_is_dora(g, v69);
            if ((v75 & 0xFF) != 0) goto L_D5CCC;
            v76 = v70 + a5;
            cr8 = Cmp(v69, 33);
            v70 = v70 + 4;
            v71 = v71 + 4;
            v69 = v69 + 1;
            WF32(v76, (float)(F32(v76) + 30.0));
        } while ((cr8 & 2) == 0);
        L_D5D54:;
        v77 = v7 * 4;
        v78 = 0;
        n8 = 4;
        do
        {
            cr9 = Cmp(v7, v78);
            cr10 = Cmp(a2, v78);
            v78 = v78 + 1;
            if ((cr9 & 2) == 0)
            {
                if ((cr10 & 2) == 0)
                {
                    v79 = I32(sp + v77 + 112);
                    if (v79 != 255)
                    {
                        WF32(v79 * 4 + a5, (float)(F32(v79 * 4 + a5) + 75.0));
                    }
                }
            }
            n8 = n8 - 1;
        } while (n8 != 0);
        Leave(272);
        return;
        L_D5E04:;
        if (!(F32(v22 + a3) == 0.0)) goto L_D56EC;
        L_D5E18:;
        v80 = v22 + a5;
        WF32(v80, (float)(F32(v80) + 99.0));
        goto L_D56EC;
        L_D5E48:;
        v82 = v29 + a3;
        x12 = F32(v82);
        if (x12 <= 1.0)
        {
            x13 = F32(v25);
            if (!(x13 == 0.0)) goto L_D5E74;
            v101 = v29 + a5;
            WF32(v101, (float)(F32(v101) + 90.0));
            x12 = F32(v82);
        }
        if (!(x12 < 1.0) && !(x12 == 1.0)) goto L_D576C;
        x13 = F32(v25);
        L_D5E74:;
        if (!(x13 < 1.0) && !(x13 == 1.0)) goto L_D576C;
        if (!(F32(v26 + 8) == 0.0)) goto L_D576C;
        L_D5E90:;
        v83 = v29 + a5;
        WF32(v83, (float)(F32(v83) + 90.0));
        goto L_D576C;
        L_D5EA8:;
        x14 = F32(v20);
        if (!(x14 < 2.0) && !(x14 == 2.0)) goto L_D56D4;
        x15 = F32(v22 + a3);
        if (!(x15 < 1.0) && !(x15 == 1.0)) goto L_D56D4;
        if (!(F32(v19) == 0.0)) goto L_D56D4;
        L_D5EE0:;
        v84 = v22 + a5;
        WF32(v84, (float)(F32(v84) + 96.0));
        x16 = F32(v22 + a3);
        if (!(x16 < 1.0) && !(x16 == 1.0)) goto L_D56EC;
        L_D5F0C:;
        if (!(F32(v20) == 0.0)) goto L_D56EC;
        if (!(F32(v19) == 0.0)) goto L_D56EC;
        v85 = v22 + a5;
        WF32(v85, (float)(F32(v85) + 96.0));
        goto L_D56EC;
        L_D60AC:;
        if (v41 != 0) goto L_D589C;
        v90 = v39;
        x25 = F32(v39);
        if (x25 <= 2.0)
        {
            x26 = F32(v35);
            if (!(x26 == 0.0)) goto L_D60DC;
            v103 = v38 + a5;
            WF32(v103, (float)(F32(v103) + 60.0));
            x25 = F32(v90);
        }
        if (!(x25 < 2.0) && !(x25 == 2.0)) goto L_D60F8;
        x26 = F32(v35);
        L_D60DC:;
        if (x26 < 2.0 || x26 == 2.0)
        {
            if (F32(v33 + 8) == 0.0)
            {
                v110 = v38 + a5;
                WF32(v110, (float)(F32(v110) + 60.0));
                v91 = v39;
                x38 = F32(v39);
                if (!(x38 < 1.0) && !(x38 == 1.0)) goto L_D58EC;
                goto L_D610C;
            }
        }
        L_D60F8:;
        v91 = v39;
        x27 = F32(v39);
        if (!(x27 < 1.0) && !(x27 == 1.0)) goto L_D58EC;
        L_D610C:;
        x28 = F32(v35);
        if (!(x28 < 1.0) && !(x28 == 1.0)) goto L_D58EC;
        if (!(F32(v91 + 8) == 1.0)) goto L_D58EC;
        v92 = v38 + a5;
        WF32(v92, (float)(F32(v92) + 40.0));
        goto L_D58EC;
        L_D6140:;
        v93 = a3 + v46;
        v94 = v43;
        if (F32(v93 - 8) <= 1.0)
        {
            x35 = F32(v94);
            if (!(x35 < 1.0) && !(x35 == 1.0)) goto L_D6160;
            x36 = F32(v93);
            if (!(x36 < 2.0) && !(x36 == 2.0)) goto L_D6160;
            v107 = v46 + a5;
            WF32(v107, (float)(F32(v107) + 35.0));
        }
        L_D6160:;
        if (F32(v94) == 0.0)
        {
            if (F32(v93) <= 3.0)
            {
                v104 = v46 + a5;
                WF32(v104, (float)(F32(v104) + 5.0));
                if (I32(v45 + 112) + 3 != v44) goto L_D594C;
                goto L_D6190;
            }
        }
        if (I32(v45 + 112) + 3 != v44) goto L_D594C;
        L_D6190:;
        v95 = ai_is_dora(g, v44);
        if ((v95 & 0xFF) != 0) goto L_D594C;
        goto L_D5A30;
        L_D61CC:;
        v96 = v34;
        if (F32(v34) == 0.0)
        {
            x30 = F32(v39);
            if (x30 < 2.0 || x30 == 2.0)
            {
                v97 = v38 + a5;
                WF32(v97, (float)(F32(v97) + 60.0));
            }
        }
        v98 = v36;
        if (F32(v36) == 0.0)
        {
            x31 = F32(v96);
            if (x31 < 2.0 || x31 == 2.0)
            {
                if (F32(v39) <= 2.0)
                {
                    v109 = v38 + a5;
                    WF32(v109, (float)(F32(v109) + 60.0));
                    x37 = F32(v98);
                    if (!(x37 < 1.0) && !(x37 == 1.0)) goto L_D58A0;
                    goto L_D6248;
                }
            }
        }
        x32 = F32(v98);
        if (!(x32 < 1.0) && !(x32 == 1.0)) goto L_D58A0;
        L_D6248:;
        x33 = F32(v96);
        if (!(x33 < 1.0) && !(x33 == 1.0)) goto L_D58A0;
        x34 = F32(v39);
        if (!(x34 < 1.0) && !(x34 == 1.0)) goto L_D58A0;
        v99 = v38 + a5;
        WF32(v99, (float)(F32(v99) + 40.0));
        goto L_D58A0;
        L_D638C:;
        v17 = v11;
        if (!(F32(v14 + 4) == 0.0)) goto L_D5604;
        L_D639C:;
        v106 = v13 + a5;
        WF32(v106, (float)(F32(v106) + 100.0));
        goto L_D5604;
    }

    public static int ai_open_riichi_seats(int g, int a2, int a3)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0, v4 = 0, n2 = 0, v5 = 0, cr1 = 0, v6 = 0, v7 = 0;
        v1 = 0;
        n1 = 4;
        do
        {
            v2 = v1 + a3;
            v1 = v1 + 4;
            W32(v2, 0);
            n1 = n1 - 1;
        } while (n1 != 0);
        v3 = g + 7072;
        v4 = 0;
        n2 = 4;
        v5 = 0;
        do
        {
            cr1 = Cmp(a2, v4);
            v4 = v4 + 1;
            if ((cr1 & 2) == 0)
            {
                v6 = I32(v3);
                v7 = a3;
                if (v6 == 1)
                {
                    v5 = v5 + 1;
                    W32(v7, v6);
                }
            }
            a3 = a3 + 4;
            v3 = v3 + 48;
            n2 = n2 - 1;
        } while (n2 != 0);
        return v5;
    }

    public static int ai_hand_slot_of_tile(int g, int a2, int a3)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0;
        if (a3 != 255)
        {
            v1 = 0;
            n1 = 13;
            v2 = g + a2 * 400 + 320;
            do
            {
                v3 = v2;
                v2 = v2 + 4;
                if (I32(v3) == a3)
                {
                    return v1;
                }
                v1 = v1 + 1;
                n1 = n1 - 1;
            } while (n1 != 0);
        }
        return 19;
    }

    public static double ai_keep_values(int a1, int a2, int a3, int a4, int a5)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0;
        double x1 = 0, x2 = 0, x3 = 0, x4 = 0, x5 = 0, x6 = 0, x7 = 0, x8 = 0, x9 = 0, x10 = 0, x11 = 0, x12 = 0, x13 = 0, x14 = 0;
        double x15 = 0, x16 = 0, x17 = 0, x18 = 0, x19 = 0, x20 = 0, x21 = 0, x22 = 0, x23 = 0, x24 = 0, x25 = 0, x26 = 0, x27 = 0, x28 = 0;
        double x29 = 0, x30 = 0, x31 = 0, x32 = 0, x33 = 0, x34 = 0, x35 = 0, x36 = 0, x37 = 0, x38 = 0, x39 = 0, x40 = 0, x41 = 0, x42 = 0;
        double x43 = 0, x44 = 0;
        int sp = Enter(256);
        if (a2 > 26)
        {
            WF32(sp + 148, 0.0);
            WF32(sp + 132, 0.0);
            x2 = F32(a2 * 4 + a3);
            WF32(sp + 136, 0.0);
            WF32(sp + 140, 0.0);
            WF32(sp + 144, 0.0);
            WF32(sp + 128, 0.0);
            x1 = (float)((float)((float)((float)((float)((float)((float)((float)(x2 - 1.0) + 0.0) + 0.0) + 0.0) + 0.0) + 0.0) + 0.0) * (float)(x2 / 3.0) + 0.0);
            if (a2 != a4)
            {
                if (a2 != a5)
                {
                    if (a2 <= 30) goto L_D65B8;
                }
            }
            return LeaveF(256, (float)(x1 * 2.5));
        }
        x1 = 0.0;
        v1 = a2 / 9;
        v2 = a2 - v1 * 9;
        if ((uint)v2 <= 8U)
        {
            switch (v2)
            {
                case 0:
                    goto L_D72FC;
                case 1:
                    x1 = 0.0;
                    v19 = a3 + a2 * 4;
                    if (F32(v19 - 4) > 0.0)
                    {
                        ai_tile_usefulness(a2 - 1, a3, 6, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
                        x41 = F32(v19 - 4);
                        x1 = (float)((float)((float)(F32(v19 + 8) * F32(sp + 148) + (float)((float)((float)(x41 + F32(v19)) - 1.0) * F32(sp + 132) + (float)(F32(sp + 136) * 0.0 + (float)(F32(sp + 140) * 0.0 + (float)(F32(sp + 144) * 0.0 + (float)(F32(sp + 128) * 0.0 + F32(v19 + 4))))))) * (float)(x41 * 0.25)) * 0.625 + 0.0);
                    }
                    x4 = 0.0;
                    if (F32(v19) > 0.0)
                    {
                        ai_tile_usefulness(a2, a3, 4, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
                        x42 = F32(v19);
                        x43 = F32(v19 + 4);
                        x1 = (float)((float)(F32(sp + 148) * x4 + (float)(F32(v19 - 4) * F32(sp + 132) + (float)(F32(v19 + 8) * F32(sp + 136) + (float)(F32(sp + 140) * x4 + (float)(x43 * F32(sp + 144) + (float)(x43 * F32(sp + 128) + (float)(x42 - 1.0))))))) * (float)(x42 / 3.0) + x1);
                    }
                    if (F32(v19 + 4) > x4)
                    {
                        ai_tile_usefulness(a2, a3, 0, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
                        x44 = F32(v19 + 4);
                        x1 = (float)((float)(F32(sp + 148) * x4 + (float)(F32(sp + 132) * x4 + (float)(F32(sp + 136) * x4 + (float)(F32(sp + 140) * x4 + (float)(F32(sp + 144) * x4 + (float)((float)((float)(x44 + F32(v19)) - 1.0) * F32(sp + 128) + (float)(F32(v19 - 4) + F32(v19 + 8)))))))) * (float)(x44 * 0.25) + x1);
                    }
                    if (!(F32(v19 + 8) > x4)) goto L_D65B8;
                    ai_tile_usefulness(a2, a3, 3, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
                    x33 = F32(v19 + 8);
                    x34 = (float)(F32(sp + 128) * x4 + F32(v19 + 4));
                    x37 = (float)(x33 + F32(v19));
                    x35 = F32(v19 + 12);
                    x36 = F32(v19 + 16);
                    goto L_D74BC;
                case 2: case 3:
                    goto L_D66F0;
                case 4:
                    x1 = 0.0;
                    v14 = a3 + a2 * 4;
                    v4 = v14 - 8;
                    v6 = v14 + 4;
                    v5 = v14 - 4;
                    v7 = v14 + 8;
                    v8 = v14;
                    if (F32(v4) > 0.0)
                    {
                        ai_tile_usefulness(a2 - 2, a3, 1, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
                        x21 = F32(v4);
                        v5 = v14 - 4;
                        v6 = v14 + 4;
                        v8 = v14;
                        v7 = v14 + 8;
                        x1 = (float)((float)(F32(sp + 148) * x1 + (float)(F32(sp + 132) * x1 + (float)((float)((float)(x21 + F32(v14)) - 1.0) * F32(sp + 136) + (float)((float)(F32(v14 - 16) + F32(v7)) * F32(sp + 140) + (float)((float)(F32(v14 - 12) + F32(v6)) * F32(sp + 144) + (float)(F32(sp + 128) * x1 + F32(v5))))))) * (float)(x21 * 0.25) + x1);
                    }
                    x4 = 0.0;
                    if (F32(v5) > 0.0)
                    {
                        ai_tile_usefulness(a2 - 1, a3, 0, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
                        x22 = F32(v5);
                        x1 = (float)((float)(F32(sp + 148) * x4 + (float)(F32(sp + 132) * x4 + (float)(F32(sp + 136) * x4 + (float)(F32(sp + 140) * x4 + (float)(F32(sp + 144) * x4 + (float)((float)((float)(x22 + F32(v8)) - 1.0) * F32(sp + 128) + (float)(F32(v14 - 12) + F32(v6)))))))) * (float)(x22 * 0.25) + x1);
                    }
                    if (!(F32(v8) > x4)) goto L_D6920;
                    ai_tile_usefulness(a2, a3, 2, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
                    x23 = F32(v8);
                    x24 = (float)(F32(v5) + F32(v6));
                    x1 = (float)((float)((float)(F32(sp + 148) * x4 + (float)(F32(sp + 132) * x4 + (float)((float)(F32(v4) + F32(v7)) * F32(sp + 136) + (float)(F32(sp + 140) * x4 + (float)(x24 * F32(sp + 144) + (float)(x24 * F32(sp + 128) + (float)(x23 - 1.0))))))) * (float)(x23 / 3.0)) * 1.024999976158142 + x1);
                    goto L_D6920;
                case 5: case 6:
                    goto L_D6AA8;
                case 7:
                    x1 = 0.0;
                    v15 = a3 + a2 * 4;
                    if (F32(v15 - 8) > 0.0)
                    {
                        ai_tile_usefulness(a2 - 2, a3, 3, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
                        x25 = F32(v15 - 8);
                        x1 = (float)((float)(F32(sp + 148) * 0.0 + (float)(F32(sp + 132) * 0.0 + (float)((float)((float)(x25 + F32(v15)) - 1.0) * F32(sp + 136) + (float)(F32(v15 - 16) * F32(sp + 140) + (float)(F32(v15 - 12) * F32(sp + 144) + (float)(F32(sp + 128) * 0.0 + F32(v15 - 4))))))) * (float)(x25 * 0.25) + 0.0);
                    }
                    if (F32(v15 - 4) > 0.0)
                    {
                        ai_tile_usefulness(a2 - 1, a3, 0, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
                        x26 = F32(v15 - 4);
                        x1 = (float)((float)(F32(sp + 148) * 0.0 + (float)(F32(sp + 132) * 0.0 + (float)(F32(sp + 136) * 0.0 + (float)(F32(sp + 140) * 0.0 + (float)(F32(sp + 144) * 0.0 + (float)((float)((float)(x26 + F32(v15)) - 1.0) * F32(sp + 128) + (float)(F32(v15 - 8) + F32(v15 + 4)))))))) * (float)(x26 * 0.25) + x1);
                    }
                    if (F32(v15) > 0.0)
                    {
                        ai_tile_usefulness(a2, a3, 4, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
                        x27 = F32(v15);
                        x28 = F32(v15 - 4);
                        x1 = (float)((float)(F32(sp + 148) * 0.0 + (float)(F32(v15 + 4) * F32(sp + 132) + (float)(F32(v15 - 8) * F32(sp + 136) + (float)(F32(sp + 140) * 0.0 + (float)(x28 * F32(sp + 144) + (float)(x28 * F32(sp + 128) + (float)(x27 - 1.0))))))) * (float)(x27 / 3.0) + x1);
                    }
                    if (!(F32(v15 + 4) > 0.0)) goto L_D65B8;
                    ai_tile_usefulness(a2, a3, 6, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
                    x29 = F32(v15 + 4);
                    x1 = (float)((float)((float)(F32(v15 - 8) * F32(sp + 148) + (float)((float)((float)(x29 + F32(v15)) - 1.0) * F32(sp + 132) + (float)(F32(sp + 136) * 0.0 + (float)(F32(sp + 140) * 0.0 + (float)(F32(sp + 144) * 0.0 + (float)(F32(sp + 128) * 0.0 + F32(v15 - 4))))))) * (float)(x29 * 0.25)) * 0.625 + x1);
                    goto L_D65B8;
                case 8:
                    x1 = 0.0;
                    v18 = a3 + a2 * 4;
                    if (F32(v18 - 8) > 0.0)
                    {
                        ai_tile_usefulness(a2 - 2, a3, 3, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
                        x38 = F32(v18 - 8);
                        x1 = (float)((float)(F32(sp + 148) * 0.0 + (float)(F32(sp + 132) * 0.0 + (float)((float)((float)(x38 + F32(v18)) - 1.0) * F32(sp + 136) + (float)(F32(v18 - 16) * F32(sp + 140) + (float)(F32(v18 - 12) * F32(sp + 144) + (float)(F32(sp + 128) * 0.0 + F32(v18 - 4))))))) * (float)(x38 * 0.25) + 0.0);
                    }
                    if (F32(v18 - 4) > 0.0)
                    {
                        ai_tile_usefulness(a2 - 1, a3, 6, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
                        x39 = F32(v18 - 4);
                        x1 = (float)((float)((float)(F32(v18 - 12) * F32(sp + 148) + (float)((float)((float)(x39 + F32(v18)) - 1.0) * F32(sp + 132) + (float)(F32(sp + 136) * 0.0 + (float)(F32(sp + 140) * 0.0 + (float)(F32(sp + 144) * 0.0 + (float)(F32(sp + 128) * 0.0 + F32(v18 - 8))))))) * (float)(x39 * 0.25)) * 0.625 + x1);
                    }
                    if (!(F32(v18) > 0.0)) goto L_D65B8;
                    ai_tile_usefulness(a2, a3, 5, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
                    x40 = F32(v18);
                    x1 = (float)((float)(F32(sp + 148) * 0.0 + (float)(F32(v18 - 4) * F32(sp + 132) + (float)(F32(v18 - 8) * F32(sp + 136) + (float)(F32(sp + 140) * 0.0 + (float)(F32(sp + 144) * 0.0 + (float)(F32(sp + 128) * 0.0 + (float)(x40 - 1.0))))))) * (float)(x40 / 3.0) + x1);
                    goto L_D65B8;
            }
            Leave(256); return 0;
        }
        L_D65B8:;
        return LeaveF(256, x1);
        L_D66F0:;
        x1 = 0.0;
        v3 = a3 + a2 * 4;
        v4 = v3 - 8;
        v5 = v3 - 4;
        v6 = v3 + 4;
        v7 = v3 + 8;
        v8 = v3;
        if (F32(v4) > 0.0)
        {
            ai_tile_usefulness(a2 - 2, a3, 3, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
            x3 = F32(v4);
            v5 = v3 - 4;
            v8 = v3;
            v6 = v3 + 4;
            v7 = v3 + 8;
            x1 = (float)((float)(F32(sp + 148) * x1 + (float)(F32(sp + 132) * x1 + (float)((float)((float)(x3 + F32(v3)) - 1.0) * F32(sp + 136) + (float)(F32(v7) * F32(sp + 140) + (float)(F32(v6) * F32(sp + 144) + (float)(F32(sp + 128) * x1 + F32(v5))))))) * (float)(x3 * 0.25) + x1);
        }
        x4 = 0.0;
        if (F32(v5) > 0.0)
        {
            ai_tile_usefulness(a2 - 1, a3, 0, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
            x5 = F32(v5);
            x1 = (float)((float)(F32(sp + 148) * x4 + (float)(F32(sp + 132) * x4 + (float)(F32(sp + 136) * x4 + (float)(F32(sp + 140) * x4 + (float)(F32(sp + 144) * x4 + (float)((float)((float)(x5 + F32(v8)) - 1.0) * F32(sp + 128) + (float)(F32(v4) + F32(v6)))))))) * (float)(x5 * 0.25) + x1);
        }
        if (F32(v8) > x4)
        {
            ai_tile_usefulness(a2, a3, 2, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
            x6 = F32(v8);
            x7 = (float)(F32(v5) + F32(v6));
            x1 = (float)((float)(F32(sp + 148) * x4 + (float)(F32(sp + 132) * x4 + (float)((float)(F32(v4) + F32(v7)) * F32(sp + 136) + (float)(F32(sp + 140) * x4 + (float)(x7 * F32(sp + 144) + (float)(x7 * F32(sp + 128) + (float)(x6 - 1.0))))))) * (float)(x6 / 3.0) + x1);
        }
        L_D6920:;
        if (F32(v6) > x4)
        {
            ai_tile_usefulness(a2, a3, 0, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
            x8 = F32(v6);
            x1 = (float)((float)(F32(sp + 148) * x4 + (float)(F32(sp + 132) * x4 + (float)(F32(sp + 136) * x4 + (float)(F32(sp + 140) * x4 + (float)(F32(sp + 144) * x4 + (float)((float)((float)(x8 + F32(v8)) - 1.0) * F32(sp + 128) + (float)(F32(v5) + F32(v7)))))))) * (float)(x8 * 0.25) + x1);
        }
        if (!(F32(v7) > x4)) goto L_D65B8;
        ai_tile_usefulness(a2, a3, 1, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
        x9 = (float)(F32(v5) + F32(v8 + 12));
        x10 = F32(v7);
        x11 = (float)(F32(sp + 128) * x4 + F32(v6));
        x12 = (float)(x10 + F32(v8));
        x13 = (float)(F32(v4) + F32(v8 + 16));
        L_D6A2C:;
        x14 = (float)(x10 * 0.25);
        x15 = (float)((float)(x12 - 1.0) * F32(sp + 136) + (float)(x13 * F32(sp + 140) + (float)(x9 * F32(sp + 144) + x11)));
        L_D6A54:;
        return LeaveF(256, (float)((float)(F32(sp + 148) * x4 + (float)(F32(sp + 132) * x4 + x15)) * x14 + x1));
        L_D6AA8:;
        x1 = 0.0;
        v9 = a3 + a2 * 4;
        if (!(F32(v9 - 8) > 0.0))
        {
            v10 = v9 - 4;
            v11 = v9 + 4;
            v12 = v9 + 8;
            v13 = v9;
            goto L_D6B98;
        }
        ai_tile_usefulness(a2 - 2, a3, 1, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
        x16 = F32(v9 - 8);
        v10 = v9 - 4;
        v11 = v9 + 4;
        v12 = v9 + 8;
        v13 = v9;
        x1 = (float)((float)(F32(sp + 148) * x1 + (float)(F32(sp + 132) * x1 + (float)((float)((float)(x16 + F32(v9)) - 1.0) * F32(sp + 136) + (float)((float)(F32(v9 - 16) + F32(v12)) * F32(sp + 140) + (float)((float)(F32(v9 - 12) + F32(v11)) * F32(sp + 144) + (float)(F32(sp + 128) * x1 + F32(v10))))))) * (float)(x16 * 0.25) + x1);
        L_D6B98:;
        x4 = 0.0;
        if (F32(v10) > 0.0)
        {
            ai_tile_usefulness(a2 - 1, a3, 0, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
            x17 = F32(v10);
            x1 = (float)((float)(F32(sp + 148) * x4 + (float)(F32(sp + 132) * x4 + (float)(F32(sp + 136) * x4 + (float)(F32(sp + 140) * x4 + (float)(F32(sp + 144) * x4 + (float)((float)((float)(x17 + F32(v13)) - 1.0) * F32(sp + 128) + (float)(F32(v9 - 8) + F32(v11)))))))) * (float)(x17 * 0.25) + x1);
        }
        if (F32(v13) > x4)
        {
            ai_tile_usefulness(a2, a3, 2, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
            x18 = F32(v13);
            x19 = (float)(F32(v10) + F32(v11));
            x1 = (float)((float)(F32(sp + 148) * x4 + (float)(F32(sp + 132) * x4 + (float)((float)(F32(v9 - 8) + F32(v12)) * F32(sp + 136) + (float)(F32(sp + 140) * x4 + (float)(x19 * F32(sp + 144) + (float)(x19 * F32(sp + 128) + (float)(x18 - 1.0))))))) * (float)(x18 / 3.0) + x1);
        }
        if (F32(v11) > x4)
        {
            ai_tile_usefulness(a2, a3, 0, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
            x20 = F32(v11);
            x1 = (float)((float)(F32(sp + 148) * x4 + (float)(F32(sp + 132) * x4 + (float)(F32(sp + 136) * x4 + (float)(F32(sp + 140) * x4 + (float)(F32(sp + 144) * x4 + (float)((float)((float)(x20 + F32(v13)) - 1.0) * F32(sp + 128) + (float)(F32(v10) + F32(v12)))))))) * (float)(x20 * 0.25) + x1);
        }
        if (!(F32(v12) > x4)) goto L_D65B8;
        ai_tile_usefulness(a2, a3, 3, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
        x10 = F32(v12);
        x11 = (float)(F32(sp + 128) * x4 + F32(v11));
        x12 = (float)(x10 + F32(v13));
        x9 = F32(v10);
        x13 = F32(v9 - 8);
        goto L_D6A2C;
        L_D72FC:;
        x1 = 0.0;
        v16 = a3 + a2 * 4;
        v17 = v16;
        if (F32(v16) > 0.0)
        {
            ai_tile_usefulness(a2, a3, 5, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
            x30 = F32(v17);
            x1 = (float)((float)(F32(sp + 148) * 0.0 + (float)(F32(v16 + 4) * F32(sp + 132) + (float)(F32(v16 + 8) * F32(sp + 136) + (float)(F32(sp + 140) * 0.0 + (float)(F32(sp + 144) * 0.0 + (float)(F32(sp + 128) * 0.0 + (float)(x30 - 1.0))))))) * (float)(x30 / 3.0) + 0.0);
        }
        x4 = 0.0;
        if (F32(v16 + 4) > 0.0)
        {
            ai_tile_usefulness(a2, a3, 6, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
            x31 = F32(v17);
            x32 = F32(v16 + 4);
            v17 = v16;
            x1 = (float)((float)((float)(F32(v16 + 12) * F32(sp + 148) + (float)((float)((float)(x32 + x31) - 1.0) * F32(sp + 132) + (float)(F32(sp + 136) * x4 + (float)(F32(sp + 140) * x4 + (float)(F32(sp + 144) * x4 + (float)(F32(sp + 128) * x4 + F32(v16 + 8))))))) * (float)(x32 * 0.25)) * 0.625 + x1);
        }
        if (!(F32(v16 + 8) > x4)) goto L_D65B8;
        ai_tile_usefulness(a2, a3, 3, sp + 128, sp + 144, sp + 140, sp + 136, sp + 132, sp + 148);
        x33 = F32(v16 + 8);
        x34 = (float)(F32(sp + 128) * x4 + F32(v16 + 4));
        x35 = F32(v17 + 12);
        x36 = F32(v17 + 16);
        x37 = (float)(x33 + F32(v16));
        L_D74BC:;
        x14 = (float)(x33 * 0.25);
        x15 = (float)((float)(x37 - 1.0) * F32(sp + 136) + (float)(x36 * F32(sp + 140) + (float)(x35 * F32(sp + 144) + x34)));
        goto L_D6A54;
    }

    public static int ai_is_own_discard(int g, int a2, int a3)
    {
        int n1 = 0, v1 = 0, v2 = 0, v3 = 0, cr1 = 0;
        n1 = 24;
        v1 = g + a2 * 400 + 480;
        do
        {
            v2 = v1;
            v1 = v1 + 4;
            v3 = I32(v2);
            cr1 = Cmp(v3, 127);
            if (v3 != 255)
            {
                if ((cr1 & 4) != 0)
                {
                    v3 = v3 - 128;
                }
                if (v3 == a3)
                {
                    return 1;
                }
            }
            n1 = n1 - 1;
        } while (n1 != 0);
        return 0;
    }

    public static void ai_plan_clear(int a1)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0, n2 = 0, v4 = 0;
        v1 = 0;
        n1 = 13;
        W32(a1 + 316, 0);
        W32(a1 + 96, 0);
        W8(a1 + 308, 0);
        do
        {
            v2 = a1 + v1;
            v1 = v1 + 4;
            W32(v2 + 256, 0);
            W32(v2 + 100, 255);
            W32(v2 + 152, 0);
            W32(v2 + 204, 0);
            n1 = n1 - 1;
        } while (n1 != 0);
        v3 = 0;
        n2 = 7;
        W32(a1, 0);
        do
        {
            v4 = v3 + a1;
            v3 = v3 + 12;
            W32(v4 + 12, 255);
            W32(v4 + 4, 255);
            W32(v4 + 8, 255);
            n2 = n2 - 1;
        } while (n2 != 0);
        W32(a1 + 312, 255);
        W32(a1 + 92, -1);
        W32(a1 + 88, 255);
    }

    public static int ai_waits_furiten(int g, int a2, int a3, int a4)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, n1 = 0, v5 = 0, v6 = 0, cr1 = 0, cr2 = 0;
        v1 = 40;
        v2 = g + a2 * 400 + 480;
        do
        {
            v3 = I32(v2);
            if (v3 != 255)
            {
                if (v3 > 127)
                {
                    v3 = v3 - 128;
                }
                if (a4 > 0)
                {
                    v4 = a3;
                    n1 = a4;
                    do
                    {
                        v5 = v4;
                        v4 = v4 + 4;
                        v6 = I32(v5);
                        cr1 = Cmp(v3, v6);
                        if (v6 != 255)
                        {
                            if ((cr1 & 2) == 0) goto L_D7AC8;
                            return -1;
                        }
                    L_D7AC8:;
                        n1 = n1 - 1;
                    } while (n1 != 0);
                }
            }
            cr2 = Cmp(v1, 63);
            v2 = v2 + 4;
            v1 = v1 + 1;
        } while ((cr2 & 2) == 0);
        return 0;
    }

    public static int ai_points_from_han(int a2, int a3)
    {
        int v1 = 0, n1 = 0, v2 = 0;
        v1 = 0;
        if (a2 != 0)
        {
            v1 = 32000;
            if (a2 <= 12)
            {
                v1 = 24000;
                if (a2 > 10) goto L_D7B10;
                v1 = 16000;
                if (a2 > 7) goto L_D7B10;
                v1 = 12000;
                if (a2 > 5) goto L_D7B10;
                if (a2 != 5)
                {
                    if (a2 == 4)
                    {
                        if (a3 <= 39) goto L_D7B98;
                        v1 = 8000;
                        goto L_D7B10;
                    }
                    if (a2 == 3) goto L_D7BA0;
                L_D7B98:;
                    v1 = 0;
                    goto L_D7B10;
                L_D7BA0:;
                    if (a3 <= 69) goto L_D7B98;
                }
                v1 = 8000;
            }
        L_D7B10:;
            if (v1 == 0)
            {
                v1 = a3 * 16;
                if (a2 > 0)
                {
                    n1 = a2;
                    do
                    {
                        v1 = v1 * 2;
                        n1 = n1 - 1;
                    } while (n1 != 0);
                }
                v2 = v1 / 100 * 100;
                if (v1 != v2)
                {
                    v1 = v2 + 100;
                }
            }
        }
        return v1;
    }

    public static void ai_flush_bonus(int a1, int a2)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0;
        double x1 = 0, x2 = 0;
        v1 = a2 * 12;
        v2 = I32(a1 + v1 + 4) * 4;
        v3 = I32(a1 + v1 + 8) * 4;
        v4 = a1 + v2 + 432;
        v5 = a1 + v3 + 432;
        v6 = I32(a1 + v1 + 12) * 4;
        v7 = I32(a1);
        v8 = a1 + v2 + 48;
        v9 = a1 + v6 + 432;
        v10 = I32(v8 + 4);
        v11 = a1 + v3 + 48;
        WF32(v4 + 8, (float)(F32(v4 + 8) - 1.0));
        x1 = F32(v5 + 8);
        W32(v8 + 4, v10 + 1);
        v12 = a1 + v6 + 48;
        v13 = v7 - 1;
        W32(v11 + 4, I32(v11 + 4) + 1);
        v14 = I32(v12 + 4);
        WF32(v5 + 8, (float)(x1 - 1.0));
        x2 = F32(v9 + 8);
        W32(a1 + v6 + 304, 0);
        W32(a1 + v3 + 304, 0);
        W32(v12 + 4, v14 + 1);
        W32(a1 + v2 + 304, 0);
        W32(a1, v13);
        WF32(v9 + 8, (float)(x2 - 1.0));
        if (a2 < v13)
        {
            v15 = a2;
            v16 = v1;
            v17 = v1 + 12;
            goto L_D7D28;
        L_D7CFC:;
            v15 = v15 + 1;
            v16 = v16 + 12;
            W32(v18 + 4, I32(a1 + v19 + 4));
            v17 = v17 + 12;
            W32(a1 + v20 + 4, I32(a1 + v21 + 4));
            W32(a1 + v22 + 4, I32(a1 + v23 + 4));
            if (v15 >= v13) goto L_D7D88;
        L_D7D28:;
            do
            {
                v19 = v17;
                v20 = v16 + 4;
                v18 = a1 + v16;
                v21 = v17 + 4;
                v23 = v17 + 8;
                v22 = v16 + 8;
                if (I32(v18 + 4) != 255) goto L_D7CFC;
                v15 = v15 + 1;
                v16 = v16 + 12;
                v17 = v17 + 12;
            } while (v15 < v13);
        }
        L_D7D88:;
        v24 = v13 * 12;
        W32(a1 + v24 + 4, 255);
        W32(a1 + v24 + 8, 255);
        W32(a1 + v24 + 12, 255);
    }

    public static int ai_find_isolated(int a1, int a2, int a3)
    {
        int v1 = 0, v2 = 0, v3 = 0, cr1 = 0, cr2 = 0, v4 = 0, v5 = 0, v6 = 0;
        v1 = a2;
        if (a3 != 0)
        {
            v2 = 26;
            v3 = 18;
            if (a2 > 17) goto L_D7E30;
            v3 = 0;
            v2 = 8;
            if (v1 <= 8) goto L_D7E30;
            v3 = 9;
            v2 = 17;
            v1 = v1 - 1;
            goto L_D7E34;
        }
        v2 = 0;
        v3 = 8;
        if (a2 > 8)
        {
            v3 = 26;
            v2 = 18;
            if (v1 > 17) goto L_D7DF8;
            v3 = 17;
            v2 = 9;
        }
        L_D7DF8:;
        v1 = v1 + 1;
        cr1 = Cmp(a3, 1);
        cr2 = Cmp(v1, v3);
        v4 = a1 + v1 * 4;
        v5 = v4;
        if (v4 == 0) goto L_D7E50;
        L_D7E18:;
        if ((cr2 & 8) == 0)
        {
            if (a3 == 0) goto L_D7E50;
            if ((cr2 & 4) == 0) goto L_D7E1C;
            goto L_D7E20;
        }
        L_D7E1C:;
        if ((cr1 & 2) != 0) goto L_D7E50;
        L_D7E20:;
        if (I32(v5) != 0)
        {
            if (a3 == 0)
            {
                return v1 - v2;
            }
            return v1 - v3;
        }
        if (a3 == 0) goto L_D7DF8;
        L_D7E30:;
        v1 = v1 - 1;
        L_D7E34:;
        cr2 = Cmp(v1, v3);
        v6 = a1 + v1 * 4;
        cr1 = Cmp(a3, 1);
        v5 = v6;
        if (v6 != 0) goto L_D7E18;
        L_D7E50:;
        return -1;
    }

    public static int ai_place_and_kan_gate(int g, int a2, int a3, int a4)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, n1 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, n2 = 0, cr1 = 0, v11 = 0;
        int v12 = 0, v13 = 0, v14 = 0;
        W32(a3 + 716, 0);
        v1 = 1;
        v2 = I32(g + a2 * 400 + 392);
        if (I32(g + 392) <= v2)
        {
            v1 = 0;
        }
        v3 = v1;
        if (I32(g + 792) > v2)
        {
            v3 = v1 + 1;
        }
        if (I32(g + 1192) > v2)
        {
            v3 = v3 + 1;
        }
        if (I32(g + 1592) > v2)
        {
            v3 = v3 + 1;
        }
        if (v3 != 0)
        {
            v4 = I32(a3 + 296);
            if (v4 < 4 - (v3 != 3 ? 1 : 0))
            {
                v5 = I32(a3);
                if (v5 > 0)
                {
                    v6 = 0;
                    n1 = v5;
                    v7 = 0;
                    goto L_D7F94;
                L_D7F8C:;
                    v6 = v6 + 1;
                    n1 = n1 - 1;
                    if (n1 == 0) goto L_D8078;
                L_D7F94:;
                    v8 = v7 + a3;
                    v7 = v7 + 12;
                    if (I32(v8 + 4) != a4) goto L_D7F8C;
                    if (I32(v8 + 8) != a4) goto L_D7F8C;
                    v9 = g + 7040;
                    v10 = 0;
                    n2 = 4;
                    W32(a3 + 716, v6);
                    do
                    {
                        cr1 = Cmp(a2, v10);
                        v10 = v10 + 1;
                        if ((cr1 & 2) == 0)
                        {
                            if (I32(v9) == 1) goto L_D8070;
                        }
                        v9 = v9 + 48;
                        n2 = n2 - 1;
                    } while (n2 != 0);
                L_D7FEC:;
                    v11 = 0;
                    goto L_D8048;
                L_D8000:;
                    v12 = (MulHi(v11, 0x38E38E39) >> 1) - v13;
                    if (v11 - v12 * 9 > 6) goto L_D8068;
                    v11 = v11 + 1;
                    if (I32(a3 + v11 * 4 + 52) != 0)
                    {
                        v14 = 1;
                        goto L_D807C;
                    }
                L_D8040:;
                    if (v11 > 26) goto L_D8078;
                L_D8048:;
                    v13 = v11 >> 31;
                    if (I32(a3 + v11 * 4 + 52) != 0) goto L_D8000;
                L_D8068:;
                    v11 = v11 + 1;
                    goto L_D8040;
                L_D8070:;
                    if (v4 <= 1) goto L_D7FEC;
                }
            }
        }
        L_D8078:;
        v14 = 0;
        L_D807C:;
        return v14;
    }

    public static void ai_split_search(int a2, int a3, int a4, int a5, int a6, int a7, int a9, int a10, int a11)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, cr1 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0;
        int v13 = 0, n2 = 0, v14 = 0, v15 = 0, cr2 = 0, v16 = 0, v17 = 0, n3 = 0, v18 = 0, v19 = 0, v20 = 0, cr3 = 0, v21 = 0, v22 = 0;
        int v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0;
        int v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0;
        int v51 = 0, v52 = 0, v53 = 0, v54 = 0, v55 = 0, v56 = 0, v57 = 0;
        double x1 = 0, x2 = 0, x3 = 0, x4 = 0, x5 = 0;
        int sp = Enter(992);
        ai_shape_clear(sp + 328);
        v1 = 0;
        n1 = 34;
        do
        {
            v2 = v1 + a6;
            v3 = v1 + (sp + 192);
            v1 = v1 + 4;
            W32(v3, I32(v2));
            n1 = n1 - 1;
        } while (n1 != 0);
        v4 = 0;
        v5 = a3;
        v6 = 0;
        v7 = 0;
        cr1 = Cmp(0, 0);
        W32(sp + 112, 0);
        L_D815C:;
        while (true)
        {
            while (true)
            {
                while (true)
                {
                    while (true)
                    {
                        if ((cr1 & 8) == 0) goto L_D8168;
                    L_D8160:;
                        if (v7 == 1)
                        {
                            Leave(992);
                            return;
                        }
                    L_D8168:;
                        if (a3 + a5 != v5)
                        {
                            if ((uint)v4 > 4U) goto L_D815C;
                            switch (v4 & 7)
                            {
                                case 0:
                                    goto L_D8620;
                                case 1:
                                    goto L_D8724;
                                case 2:
                                    goto L_D8698;
                                case 3:
                                    goto L_D8204;
                                case 4:
                                    goto L_D8338;
                            }
                            Leave(992); return;
                        }
                    L_D8204:;
                        v8 = 0;
                        memcpy(sp + 576, sp + 328, 248);
                    L_D822C:;
                        v9 = v8 * 4;
                        v10 = sp + 112 + v9;
                        if (I32(v10 + 80) != 0) goto L_D841C;
                    L_D8244:;
                        v8 = v8 + 1;
                    L_D8248:;
                        if (v8 <= 33) goto L_D822C;
                        v11 = I32(sp + 328);
                        v12 = I32(a9);
                        if (v12 <= v11)
                        {
                            if (v12 < v11) goto L_D8554;
                            x1 = 0.0;
                            x2 = 0.0;
                            v13 = 0;
                            n2 = 34;
                            do
                            {
                                v14 = v13 + a9;
                                v15 = sp + 328 + v13;
                                v13 = v13 + 4;
                                x1 = (float)(x1 + F32(v14 + 112));
                                x2 = (float)(x2 + F32(v15 + 112));
                                n2 = n2 - 1;
                            } while (n2 != 0);
                            cr2 = CmpF(x1, x2);
                            if (!(x1 > x2))
                            {
                                if ((cr2 & 8) != 0) goto L_D8554;
                                v16 = I32(a9 + 52);
                                v17 = 0;
                                x3 = 0.0;
                                x4 = 0.0;
                                n3 = v16;
                                if (v16 > 0)
                                {
                                    do
                                    {
                                        v18 = v17 + a9;
                                        v19 = sp + 328 + v17;
                                        v17 = v17 + 4;
                                        v20 = I32(v19 + 56);
                                        W64(sp + 832, (long)I32(v18 + 56));
                                        x5 = F64(sp + 832);
                                        W64(sp + 832, (long)v20);
                                        x3 = (float)(x3 + (float)(double)Bits(x5));
                                        x4 = (float)(x4 + (float)(double)I64(sp + 832));
                                        n3 = n3 - 1;
                                    } while (n3 != 0);
                                    cr3 = CmpF(x4, x3);
                                    if (!(x4 < x3)) goto L_D8550;
                                }
                            }
                        }
                    L_D8330:;
                        v4 = 4;
                        v7 = 1;
                    L_D8338:;
                        v6 = v6 - 1;
                        cr1 = Cmp(v6, 0);
                        if (v6 < 0) goto L_D8160;
                        v21 = v6 * 4;
                        v5 = I32(sp + v21 + 112);
                        if (I32(sp + 112 + v21 + 40) != 0)
                        {
                            v34 = v5 + 1;
                            v35 = sp + 112 + v5 * 4;
                            v36 = I32(sp + 328) - 1;
                            v37 = sp + 112 + v34 * 4;
                            v38 = v36 * 12;
                            W32(v35 + 80, I32(v35 + 80) + 1);
                            v39 = sp + 112 + v5 * 4 + 8;
                            W32(v37 + 80, I32(v37 + 80) + 1);
                            v40 = I32(v39 + 80);
                            v5 = v34;
                            v4 = 0;
                            W32(sp + 112 + v38 + 228, 255);
                            W32(v39 + 80, v40 + 1);
                            W32(sp + 112 + v38 + 224, 255);
                            W32(sp + 328, v36);
                            W32(sp + 112 + v38 + 220, 255);
                            goto L_D815C;
                        }
                        v22 = v5 * 4;
                        v23 = I32(sp + 328) - 1;
                        v24 = sp + 112 + v22;
                        v25 = v23 * 12;
                        v26 = I32(v24 + 80) + 3;
                        W32(sp + 328, v23);
                        W32(sp + 112 + v25 + 228, 255);
                        W32(v24 + 80, v26);
                        W32(sp + 112 + v25 + 224, 255);
                        W32(sp + 112 + v25 + 220, 255);
                        if (v5 > 26) goto L_D815C;
                        v27 = v5 + 1;
                        if (a4 > 6) goto L_D8570;
                        if (v26 <= 0) goto L_D8570;
                        if (I32(sp + 112 + v27 * 4 + 80) <= 0) goto L_D8570;
                        if (I32(sp + 112 + v22 + 88) <= 0) goto L_D8570;
                    L_D8414:;
                        v4 = 1;
                        goto L_D815C;
                    L_D841C:;
                        ai_discard_value(a2, v8, sp + 192, sp + 440, a7, a10, a11);
                        if (I32(v10 + 80) != 1) goto L_D8244;
                        v28 = v8 / 9;
                        v29 = v8 - v28 * 9;
                        if (v29 <= 1)
                        {
                            if (v29 != 1)
                            {
                                v31 = 1;
                                goto L_D84C0;
                            }
                            v30 = 1;
                            goto L_D8490;
                        }
                        v30 = I32(sp + 112 + v9 + 72) == 0 ? 1 : 0;
                    L_D8490:;
                        v31 = Abs(I32(sp + 112 + v9 + 76)) - 1 >> 31 & v30;
                        if (v29 > 5)
                        {
                            v32 = v8 + 1;
                            if (v29 != 6) goto L_D84F8;
                            goto L_D84DC;
                        }
                    L_D84C0:;
                        if (I32(sp + 112 + v9 + 88) != 0)
                        {
                            v31 = 0;
                        }
                    L_D84DC:;
                        v32 = v8 + 1;
                        if (I32(sp + 112 + v32 * 4 + 80) != 0) goto L_D8524;
                    L_D84F8:;
                        if ((v31 & 0xFF) != 0)
                        {
                            v33 = I32(sp + 380);
                            W32(sp + 380, v33 + 1);
                            W32(sp + 112 + v33 * 4 + 272, v8);
                        }
                    L_D8524:;
                        v8 = v32;
                        goto L_D8248;
                    L_D8550:;
                        if ((cr3 & 4) == 0) goto L_D8330;
                    L_D8554:;
                        v7 = 1;
                        memcpy(a9, sp + 328, 248);
                        v4 = 4;
                        goto L_D8338;
                    L_D8570:;
                        v5 = v27;
                        v4 = 0;
                        goto L_D815C;
                    L_D8620:;
                        v41 = v5 * 4;
                        v42 = I32(sp + 112 + v41 + 80);
                        if (v42 > 2) goto L_D8690;
                        v43 = v5 + 1;
                        if (v5 <= 26)
                        {
                            if (a4 <= 6)
                            {
                                if (v42 > 0)
                                {
                                    if (I32(sp + 112 + v43 * 4 + 80) > 0)
                                    {
                                        if (I32(sp + 112 + v41 + 88) > 0) goto L_D8414;
                                    }
                                }
                            }
                        }
                        v5 = v43;
                    }
                L_D8690:;
                    v4 = 2;
                }
            L_D8698:;
                v44 = I32(sp + 328);
                v45 = v44 * 12;
                v46 = sp + 112 + v5 * 4;
                v47 = v6 * 4;
                v48 = I32(v46 + 80);
                v6 = v6 + 1;
                cr1 = Cmp(v6, 0);
                v4 = 0;
                W32(sp + 112 + v45 + 220, v5);
                W32(sp + 112 + v47 + 40, 0);
                W32(sp + 112 + v45 + 224, v5);
                W32(v46 + 80, v48 - 3);
                W32(sp + v47 + 112, v5);
                W32(sp + 328, v44 + 1);
                W32(sp + 112 + v45 + 228, v5);
            }
        L_D8724:;
            v49 = I32(sp + 328);
            v50 = v5 + 1;
            v51 = sp + 112 + v5 * 4;
            v52 = v5 + 2;
            v53 = sp + 112 + v50 * 4;
            v54 = v49 * 12;
            W32(v51 + 80, I32(v51 + 80) - 1);
            v55 = sp + 112 + v52 * 4;
            v56 = v6 * 4;
            W32(v53 + 80, I32(v53 + 80) - 1);
            v57 = I32(v55 + 80);
            v6 = v6 + 1;
            cr1 = Cmp(v6, 0);
            v4 = 0;
            W32(sp + 112 + v54 + 220, v5);
            W32(sp + 112 + v56 + 40, 1);
            W32(sp + 112 + v54 + 224, v50);
            W32(v55 + 80, v57 - 1);
            W32(sp + v56 + 112, v5);
            W32(sp + 328, v49 + 1);
            W32(sp + 112 + v54 + 228, v52);
        }
    }

    public static int ai_win_changes_place(int g, int a2, int a3, int a4, int a5, int a6)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, n1 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0;
        int v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, n2 = 0, cr1 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0;
        int v26 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, cr2 = 0, v37 = 0, v38 = 0;
        int v39 = 0, n3 = 0, v40 = 0, v41 = 0, cr3 = 0, v42 = 0, v43 = 0, v44 = 0;
        int sp = Enter(224);
        if (a6 != 0) goto L_D8A00;
        L_D8840:;
        v1 = I32(g + 792);
        v2 = 0;
        v3 = I32(g + 1192);
        v4 = I32(g + 1592);
        v5 = 0;
        v6 = 0;
        v7 = sp + 112;
        n1 = 4;
        W32(sp + 112, I32(g + 392));
        W32(sp + 116, v1);
        W32(sp + 120, v3);
        W32(sp + 124, v4);
        do
        {
            v8 = v7;
            if (a2 != v2)
            {
                v9 = I32(v8);
                v10 = I32(sp + a2 * 4 + 112);
                if (v10 >= v9)
                {
                    v6 = v6 + 1;
                    goto L_D88B0;
                }
                if (v10 + 8000 > v9)
                {
                    v5 = v5 + 1;
                }
            }
        L_D88B0:;
            v2 = v2 + 1;
            v7 = v7 + 4;
            n1 = n1 - 1;
        } while (n1 != 0);
        if (v6 == 3) goto L_D8A14;
        dealer_seat(g);
        v11 = ai_points_from_han(a4, a5);
        v12 = v11;
        if (a3 == -1)
        {
            v24 = dealer_seat(g);
            if (a2 != v24)
            {
                v13 = a2 * 4;
                v25 = v12 / 200;
                v26 = sp + v13;
                v27 = v25 * 100;
                W32(v26 + 112, v12 + I32(v26 + 112));
                if (v12 != v25 * 200)
                {
                    v27 = v27 + 100;
                }
                v28 = 0;
                v29 = dealer_seat(g);
                v30 = 0;
                v31 = sp + v29 * 4;
                v32 = v27 / 200;
                v33 = v27 - v32 * 200;
                W32(v31 + 112, I32(v31 + 112) - v27);
                do
                {
                    if (a2 != v28)
                    {
                        v34 = dealer_seat(g);
                        v35 = v30 + (sp + 112);
                        if (v34 != v28)
                        {
                            v36 = I32(v35) - v32 * 100;
                            W32(v35, v36);
                            if (v33 != 0)
                            {
                                W32(v35, v36 - 100);
                            }
                        }
                    }
                    cr2 = Cmp(v28, 3);
                    v30 = v30 + 4;
                    v28 = v28 + 1;
                } while ((cr2 & 2) == 0);
                goto L_D8938;
            }
            v13 = a2 * 4;
            v37 = v12 >> 31;
            v38 = sp + v13;
            v39 = 0;
            n3 = 4;
            v40 = 0;
            v41 = MulHi(v12, 0x1B4E81B5);
            W32(v38 + 112, v12 + I32(v38 + 112));
            do
            {
                cr3 = Cmp(a2, v39);
                v42 = v40 + (sp + 112);
                v39 = v39 + 1;
                if ((cr3 & 2) == 0)
                {
                    v43 = I32(v42) - ((v41 >> 5) - v37) * 100;
                    W32(v42, v43);
                    v44 = v43 / 3;
                    if (v43 != v44 * 3)
                    {
                        W32(v42, v43 - 100);
                    }
                }
                v40 = v40 + 4;
                n3 = n3 - 1;
            } while (n3 != 0);
            goto L_D8938;
        }
        v13 = a2 * 4;
        v14 = sp + a3 * 4;
        v15 = sp + v13;
        W32(v14 + 112, I32(v14 + 112) - v11);
        W32(v15 + 112, v11 + I32(v15 + 112));
        L_D8938:;
        v16 = I32(g + 11212);
        if (v16 > 0)
        {
            v12 = v12 + v16 * 1000 - 1000;
        }
        if (v12 > 7999) goto L_D8A14;
        v17 = v13;
        v18 = 0;
        v19 = 0;
        v20 = sp + 112;
        n2 = 4;
        do
        {
            cr1 = Cmp(a2, v19);
            v21 = v20;
            v19 = v19 + 1;
            v20 = v20 + 4;
            if ((cr1 & 2) == 0)
            {
                if (I32(sp + v17 + 112) > I32(v21))
                {
                    v18 = v18 + 1;
                }
            }
            n2 = n2 - 1;
        } while (n2 != 0);
        v22 = 0;
        if (v5 == 0) goto L_D8A18;
        v22 = 1;
        if (v18 >= v5 + v6) goto L_D8A18;
        Leave(224);
        return 0;
        L_D8A00:;
        v23 = dealer_seat(g);
        if (a2 != v23) goto L_D8840;
        L_D8A14:;
        v22 = 1;
        L_D8A18:;
        return Leave(224, v22);
    }

    public static void ai_yaku_outlook(int g, int a2, int a3, int a4, int a5, int a6, int a7, int a8)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, n2 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0;
        int v13 = 0, v14 = 0, n3 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, n4 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, cr1 = 0;
        int cr2 = 0, cr3 = 0, v24 = 0, n5 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0;
        int v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0, n6 = 0, v42 = 0, v43 = 0, v44 = 0, v45 = 0, n7 = 0, v46 = 0;
        int v47 = 0, v48 = 0, v49 = 0, v50 = 0, v51 = 0, v52 = 0, v53 = 0, v54 = 0, v55 = 0, v56 = 0, v57 = 0, n8 = 0, v58 = 0, v59 = 0;
        int v60 = 0, v61 = 0, v62 = 0, v64 = 0, v65 = 0, v66 = 0, v67 = 0, v68 = 0, v69 = 0, v70 = 0, n9 = 0, v71 = 0, v72 = 0, v73 = 0;
        int v74 = 0, v75 = 0, v76 = 0, v77 = 0, v78 = 0, n10 = 0, v79 = 0, v80 = 0, v81 = 0, n11 = 0, v82 = 0, v83 = 0, v84 = 0, v85 = 0;
        int v86 = 0, v87 = 0, v88 = 0, v89 = 0, v90 = 0, v91 = 0, v92 = 0, v93 = 0, v94 = 0, v95 = 0, v96 = 0, v97 = 0, v98 = 0, v99 = 0;
        int n12 = 0, v100 = 0, v101 = 0, v102 = 0, v103 = 0, v104 = 0, n13 = 0, v105 = 0, v106 = 0, v107 = 0, n14 = 0, v108 = 0, v109 = 0, v110 = 0;
        int v111 = 0, v112 = 0, v113 = 0, v114 = 0, v115 = 0, v116 = 0, v117 = 0, v118 = 0, v119 = 0, v120 = 0, v121 = 0, v122 = 0, v123 = 0, v124 = 0;
        int cr4 = 0, v125 = 0, v126 = 0, v127 = 0, v128 = 0, v129 = 0, v130 = 0, cr5 = 0, v131 = 0, v132 = 0, v133 = 0, n15 = 0, v134 = 0, v135 = 0;
        int v136 = 0, v137 = 0, n16 = 0, v138 = 0, v139 = 0, v140 = 0, cr6 = 0, v141 = 0, v142 = 0, v143 = 0, v144 = 0, v145 = 0, v146 = 0, v147 = 0;
        int v148 = 0, cr7 = 0, v149 = 0, v150 = 0, v151 = 0, v152 = 0, cr8 = 0, cr9 = 0, v153 = 0, v154 = 0, v155 = 0, n17 = 0, v156 = 0, v157 = 0;
        int v158 = 0, v159 = 0, v160 = 0, n18 = 0, v161 = 0, v162 = 0, v163 = 0, v164 = 0, v165 = 0, v166 = 0, v167 = 0, v168 = 0, v169 = 0, v170 = 0;
        int v171 = 0, v172 = 0, v173 = 0, v174 = 0, v175 = 0, v176 = 0, v177 = 0, v179 = 0, v180 = 0, v181 = 0, v182 = 0, v183 = 0, v184 = 0, v185 = 0;
        int cr10 = 0, v186 = 0, v187 = 0, v188 = 0, v189 = 0, v190 = 0, v191 = 0, v192 = 0, v193 = 0, v194 = 0, v196 = 0, v197 = 0, v198 = 0, v199 = 0;
        int v200 = 0, v201 = 0, v202 = 0, v203 = 0, v204 = 0, cr11 = 0, v205 = 0, n19 = 0, v206 = 0, v207 = 0, v208 = 0, v209 = 0, v210 = 0, n20 = 0;
        int v211 = 0, v212 = 0, v213 = 0, v214 = 0, v215 = 0, cr12 = 0, v216 = 0, v217 = 0, v218 = 0, n21 = 0, v219 = 0, v220 = 0, v221 = 0, v222 = 0;
        int v223 = 0, v224 = 0, n22 = 0, v225 = 0, v226 = 0, v227 = 0, n23 = 0, v228 = 0, v229 = 0, n24 = 0, v230 = 0, v231 = 0, v232 = 0, v233 = 0;
        int n25 = 0, v234 = 0, v235 = 0, v236 = 0, v237 = 0, v238 = 0, v239 = 0, v240 = 0, v241 = 0, v242 = 0, v243 = 0, v244 = 0, v245 = 0, v246 = 0;
        int v247 = 0, v248 = 0, cr13 = 0, cr14 = 0, v249 = 0, v250 = 0, cr15 = 0, v251 = 0, v252 = 0, v253 = 0, v254 = 0, v255 = 0, n26 = 0, v256 = 0;
        int v257 = 0, v258 = 0, v259 = 0, cr16 = 0, v260 = 0, v261 = 0, n27 = 0, v262 = 0, v263 = 0, v264 = 0, v265 = 0, v266 = 0, v267 = 0, v268 = 0;
        int n28 = 0, v269 = 0, v270 = 0, v271 = 0, n29 = 0, v272 = 0, v273 = 0, v274 = 0, v275 = 0, cr17 = 0, v276 = 0, n30 = 0, v277 = 0, v278 = 0;
        int v279 = 0, v280 = 0, v281 = 0, v282 = 0, n31 = 0, v283 = 0, v284 = 0, v285 = 0, n32 = 0, v286 = 0, v287 = 0, v288 = 0, n33 = 0, v289 = 0;
        int v290 = 0, v291 = 0, v292 = 0, v293 = 0, n34 = 0, v294 = 0, v295 = 0, v296 = 0, v297 = 0, v298 = 0, v299 = 0, v300 = 0, v301 = 0, n35 = 0;
        int v302 = 0, v303 = 0, v304 = 0, v305 = 0, v306 = 0, n36 = 0, v307 = 0, v308 = 0, v309 = 0, v310 = 0, v311 = 0, n37 = 0, v312 = 0, v313 = 0;
        int v314 = 0, n38 = 0, v315 = 0, v316 = 0, v317 = 0, v318 = 0, n39 = 0, v319 = 0, cr18 = 0, cr19 = 0, cr20 = 0, v320 = 0, v321 = 0, v322 = 0;
        int v323 = 0, v324 = 0, v325 = 0, v326 = 0, v327 = 0, v328 = 0, v329 = 0, v330 = 0, v331 = 0, v332 = 0, v333 = 0, v334 = 0, v335 = 0, v336 = 0;
        int v337 = 0, cr21 = 0, v338 = 0, v339 = 0, v340 = 0, cr22 = 0, v341 = 0, v342 = 0, v343 = 0, v345 = 0, n40 = 0, v346 = 0, v347 = 0, v348 = 0;
        int n41 = 0, v349 = 0, v350 = 0, v351 = 0, v352 = 0, v353 = 0, v354 = 0, v355 = 0, v356 = 0, v357 = 0, n42 = 0, v358 = 0, v359 = 0, v360 = 0;
        int v361 = 0, v362 = 0, v363 = 0, v364 = 0, v365 = 0, cr23 = 0, v366 = 0, v367 = 0, n43 = 0, v368 = 0, v369 = 0, v370 = 0, v371 = 0, n44 = 0;
        int v372 = 0, v373 = 0, v374 = 0, v375 = 0, v376 = 0, v377 = 0, v378 = 0, v379 = 0, cr24 = 0, v380 = 0, v381 = 0, v382 = 0, n45 = 0, v383 = 0;
        int v384 = 0, v385 = 0, v386 = 0, v387 = 0, n46 = 0, v388 = 0, v389 = 0, v390 = 0, n47 = 0, v391 = 0, v392 = 0, v393 = 0, v394 = 0, n48 = 0;
        int v395 = 0, v396 = 0, v397 = 0, v398 = 0, v399 = 0, v400 = 0, n49 = 0, v401 = 0, v402 = 0, v403 = 0, n50 = 0, v404 = 0, v405 = 0, v406 = 0;
        int v407 = 0, v408 = 0, v409 = 0, v410 = 0, v411 = 0, v412 = 0, n51 = 0, v413 = 0, v414 = 0, v415 = 0, n52 = 0, v416 = 0, v417 = 0, v418 = 0;
        int v419 = 0, n53 = 0, v420 = 0, v421 = 0, v422 = 0, v423 = 0, cr25 = 0, v424 = 0, n54 = 0, v425 = 0, v426 = 0, v427 = 0, v428 = 0, cr26 = 0;
        int v429 = 0, v430 = 0, v431 = 0, v432 = 0, v433 = 0, v434 = 0, v435 = 0, n55 = 0, v436 = 0, v437 = 0, v438 = 0, v439 = 0, v440 = 0, v441 = 0;
        int n56 = 0, v442 = 0, v443 = 0, n57 = 0, v444 = 0, v445 = 0, n58 = 0, v446 = 0, v447 = 0, v448 = 0, v449 = 0, n59 = 0, v450 = 0, v451 = 0;
        int v452 = 0, v453 = 0, v454 = 0, n60 = 0, v455 = 0, v456 = 0, v457 = 0, n61 = 0, v458 = 0, v459 = 0, v460 = 0, v461 = 0, v462 = 0, v463 = 0;
        int n62 = 0, v464 = 0, v465 = 0, v466 = 0, n63 = 0, v467 = 0, v468 = 0, v469 = 0, v470 = 0, v471 = 0;
        long v63 = 0, v178 = 0, v195 = 0, v344 = 0;
        double x1 = 0, x2 = 0, x3 = 0, x4 = 0, x5 = 0, x6 = 0, x7 = 0, x8 = 0, x9 = 0, x10 = 0, x11 = 0, x12 = 0, x13 = 0, x14 = 0;
        double x15 = 0, x16 = 0, x17 = 0, x18 = 0, x19 = 0, x20 = 0, x21 = 0, x22 = 0, x23 = 0, x24 = 0, x25 = 0, x26 = 0, x27 = 0, x28 = 0;
        double x29 = 0;
        int sp = Enter(640);
        v1 = 0;
        n1 = 34;
        do
        {
            v2 = g + v1;
            v3 = v1 + (sp + 168);
            v1 = v1 + 4;
            W32(v3, I32(v2 + 6760));
            n1 = n1 - 1;
        } while (n1 != 0);
        v4 = I32(a8 + 292);
        v5 = 0;
        if (v4 <= 0) goto L_D8D80;
        v6 = a8 + 212;
        n2 = v4;
        L_D8CD0:;
        do
        {
            v7 = I32(v6);
            v8 = sp + 112 + v7 * 4;
            W32(v8 + 56, I32(v8 + 56) + 1);
            v9 = sp + 112 + I32(v6 + 4) * 4;
            W32(v9 + 56, I32(v9 + 56) + 1);
            v10 = I32(v6 + 8);
            v6 = v6 + 16;
            v11 = sp + 112 + v10 * 4;
            W32(v11 + 56, I32(v11 + 56) + 1);
            if (v7 > 26) goto L_D9068;
            v12 = v7 / 9;
            if (v7 == v12 * 9) goto L_D9068;
            v13 = v10 / 9;
            if (v10 - v13 * 9 == 8) goto L_D9068;
            n2 = n2 - 1;
        } while (n2 != 0);
        L_D8D80:;
        v14 = 0;
        n3 = 14;
        do
        {
            v15 = v14 + (sp + 112);
            v14 = v14 + 4;
            W32(v15, 255);
            n3 = n3 - 1;
        } while (n3 != 0);
        v16 = dealer_seat(g);
        v17 = I32(a8 + 296);
        if ((v16 == a2 ? 1 : 0) + 3 < v17) goto L_D908C;
        v18 = 0;
        v19 = 27;
        n4 = 7;
        v20 = 0;
        v21 = sp + 276;
        do
        {
            v22 = v21;
            v23 = v18 * 4;
            cr1 = Cmp(a3, v19);
            v21 = v21 + 4;
            if (I32(v22) > 1)
            {
                cr2 = Cmp(a4, v19);
                if ((cr1 & 2) == 0)
                {
                    cr3 = Cmp(v19, 30);
                    if ((cr2 & 2) != 0) goto L_D8E34;
                    if ((cr3 & 4) == 0) goto L_D8E3C;
                }
                if (a3 == a4)
                {
                    if ((cr1 & 2) == 0) goto L_D8E34;
                    v20 = 1;
                }
            L_D8E34:;
                v18 = v18 + 1;
                W32(sp + v23 + 112, v19);
            }
        L_D8E3C:;
            v19 = v19 + 1;
            n4 = n4 - 1;
        } while (n4 != 0);
        if (v18 <= 1) goto L_D9080;
        L_D8E4C:;
        v24 = sp + 112;
        n5 = v18;
        if (v18 <= 0) goto L_D908C;
        do
        {
            v25 = v24;
            v24 = v24 + 4;
            v26 = I32(v25);
            W32(a6 + v26 * 4, I32(a6 + v26 * 4) | 1);
            n5 = n5 - 1;
        } while (n5 != 0);
        v27 = U8(a8 + 208);
        L_D8E8C:;
        if ((v27 & 0xFF) == 0) goto L_D9264;
        v28 = 0;
        L_D8EA8:;
        v29 = v28 * 4;
        v30 = v28 + 1;
        v31 = I32(g + v29 + 6760);
        if (v31 == 0) goto L_D9058;
        v32 = v28 / 9;
        if (v28 - v32 * 9 > 5) goto L_D9058;
        if (v31 <= 0) goto L_D9058;
        v30 = v28 + 1;
        v33 = I32(g + v30 * 4 + 6760);
        if (v33 <= 0) goto L_D9058;
        v34 = v28 + 2;
        v35 = I32(g + v34 * 4 + 6760);
        if (v35 <= 0) goto L_D9058;
        W64(sp + 464, (long)v31);
        if ((float)((float)(double)I64(sp + 464) + F32(a5 + v29)) < 2.0) goto L_D9058;
        x1 = F32(a5 + v29 + 4);
        W64(sp + 464, (long)v33);
        if ((float)((float)(double)I64(sp + 464) + x1) < 2.0) goto L_D9058;
        x2 = F32(a5 + v29 + 8);
        W64(sp + 464, (long)v35);
        if ((float)((float)(double)I64(sp + 464) + x2) < 2.0) goto L_D9058;
        v36 = (v31 != 1 ? 1 : 0) + (v33 != 1 ? 1 : 0) + (v35 != 1 ? 1 : 0);
        if (v36 <= 0) goto L_D9058;
        v37 = 32;
        if (v36 == 1) goto L_D9014;
        if (v31 == 1) goto L_DB7A0;
        if (v33 == 1) goto L_DB7A8;
        L_D9010:;
        v37 = 8;
        L_D9014:;
        v38 = a6 + v29;
        W32(v38, v37 | I32(v38));
        W32(v38 + 4, v37 | I32(v38 + 4));
        W32(v38 + 8, v37 | I32(v38 + 8));
        if (v36 > 2)
        {
            v30 = v34 + 1;
        }
        L_D9058:;
        if (v30 > 26) goto L_D9264;
        v28 = v30;
        goto L_D8EA8;
        L_D9068:;
        v5 = 1;
        n2 = n2 - 1;
        if (n2 != 0) goto L_D8CD0;
        goto L_D8D80;
        L_D9080:;
        if ((v20 & 0xFF) != 0) goto L_D8E4C;
        L_D908C:;
        if ((v5 & 0xFF) == 0)
        {
            if (v17 > 2) goto L_D9098;
            v45 = 0;
            n7 = 27;
            v46 = 0;
            v47 = 0;
            v48 = sp + 168;
            do
            {
                v49 = v48;
                v50 = v46 >> 31;
                v48 = v48 + 4;
                v51 = I32(v49);
                if (v51 != 0)
                {
                    v52 = (MulHi(v46, 0x38E38E39) >> 1) - v50;
                    v53 = v46 - v52 * 9;
                    if (v53 != 0)
                    {
                        v54 = v45 * 4;
                        if (v53 != 8)
                        {
                            v47 = v47 + v51;
                            v45 = v45 + 1;
                            W32(sp + v54 + 112, v46);
                        }
                    }
                }
                v46 = v46 + 1;
                n7 = n7 - 1;
            } while (n7 != 0);
            v55 = I32(a8);
            if (v55 <= 0) goto L_DB698;
            v27 = U8(a8 + 208);
            v56 = 0;
            v57 = v27 & 0xFF;
            n8 = v55;
            goto L_D9244;
        }
        L_D9098:;
        v27 = U8(a8 + 208);
        L_D909C:;
        if (U8(a8 + 188) != 0) goto L_D8E8C;
        if (v17 == 1)
        {
            v457 = a8 + 52;
            n61 = 27;
            v458 = 0;
            v459 = 56;
            goto L_DB62C;
        }
        L_D90B0:;
        v39 = I32(a8);
        if (v39 <= 0)
        {
            v422 = 0;
            v40 = 0;
            v41 = 0;
            goto L_DB210;
        }
        v40 = 0;
        v41 = 0;
        n6 = v39;
        v42 = 0;
        goto L_D90E0;
        L_D90D4:;
        v40 = v40 + 1;
        L_D90D8:;
        v42 = v42 + 12;
        n6 = n6 - 1;
        if (n6 == 0)
        {
            v422 = 0;
            goto L_DB210;
        }
        L_D90E0:;
        v43 = a8 + v42;
        v44 = I32(v43 + 4);
        if (v44 == 255) goto L_D90D8;
        if (a3 == v44) goto L_DB20C;
        if (a4 == v44) goto L_DB20C;
        if (v44 > 30) goto L_DB20C;
        if (I32(v43 + 8) != v44) goto L_D90D4;
        v41 = v41 + 1;
        goto L_D90D8;
        L_D91D0:;
        if (a3 == v58) goto L_DB454;
        if (a4 == v58) goto L_DB454;
        if (v57 != 0) goto L_DB454;
        L_D91E4:;
        v59 = I32(v60 + 12);
        if (v58 != v59)
        {
            v61 = v58 / 9;
            if (v58 == v61 * 9) goto L_DB1FC;
            v62 = v59 / 9;
            if (v59 - v62 * 9 == 8) goto L_DB1FC;
        }
        L_D923C:;
        v56 = v56 + 12;
        n8 = n8 - 1;
        if (n8 == 0) goto L_DB69C;
        L_D9244:;
        v60 = a8 + v56;
        v58 = I32(v60 + 4);
        if (v58 <= 26) goto L_D91D0;
        if (v58 != 255) goto L_D91E4;
        goto L_D923C;
        L_D9264:;
        v63 = 0;
        v64 = 0;
        goto L_D9280;
        L_D9274:;
        v64 = v64 + 4;
        if (v63 == 34) goto L_D9314;
        L_D9280:;
        do
        {
            v65 = (int)v63;
            v63 = v63 + 1;
            if (I32(v64 + (sp + 168)) == 0) goto L_D9274;
            v66 = ai_is_dora(g, v65);
            if ((v66 & 0xFF) == 0) goto L_D9274;
            v67 = v64 + g;
            v68 = v64 + a5;
            v69 = a6 + v64;
            if (v65 > 26)
            {
                x3 = F32(v68);
                W64(sp + 464, (long)I32(v67 + 6760));
                if ((float)((float)(double)I64(sp + 464) + x3) < 2.0) goto L_D9274;
            }
            v64 = v64 + 4;
            W32(v69, I32(v69) | 64);
        } while (v63 != 34);
        L_D9314:;
        v70 = a2 * 400;
        n9 = 13;
        v71 = g + v70 + 320;
        do
        {
            v72 = v71;
            v71 = v71 + 4;
            v73 = I32(v72);
            if (v73 != 255)
            {
                v74 = v73 * 4;
                if ((I32(v72 + 3200) & 256) != 0)
                {
                    if (I32(sp + 112 + v74 + 56) != 0)
                    {
                        W32(a6 + v74, I32(a6 + v74) | 64);
                    }
                }
            }
            n9 = n9 - 1;
        } while (n9 != 0);
        v75 = I32(g + v70 + 396);
        if (v75 != 255)
        {
            if ((I32(g + v70 + 3596) & 256) != 0)
            {
                v76 = v75 * 4;
                if (I32(sp + 112 + v76 + 56) != 0)
                {
                    W32(a6 + v76, I32(a6 + v76) | 64);
                }
            }
        }
        v77 = I32(a8);
        if (v77 > 0)
        {
            v78 = 0;
            n10 = v77;
            do
            {
                v79 = a8 + v78;
                v78 = v78 + 12;
                v80 = I32(v79 + 4);
                if (v80 != 255)
                {
                    if (I32(v79 + 8) != v80) goto L_D9714;
                }
                n10 = n10 - 1;
            } while (n10 != 0);
        }
        L_D9414:;
        if (I32(a8 + 196) != 0) goto L_D9720;
        v81 = 0;
        n11 = 34;
        v82 = 0;
        v83 = 0;
        v84 = 0;
        v85 = 0;
        v86 = 0;
        v87 = 0;
        v88 = 0;
        goto L_D94C4;
        L_D9458:;
        if (v89 <= 2) goto L_D94B8;
        if (v82 > 26) goto L_DA8FC;
        v90 = v82 / 9;
        v91 = v82 - v90 * 9;
        if (v91 == 0) goto L_DA8FC;
        if (v91 == 8) goto L_DA8FC;
        if (v91 == 1) goto L_DAF60;
        if (v91 == 7) goto L_DAF60;
        L_D94A0:;
        v92 = v81 * 4;
        v84 = v84 + 1;
        v81 = v81 + 1;
        W32(sp + v92 + 112, v82);
        L_D94B8:;
        v82 = v82 + 1;
        v88 = v88 + 4;
        n11 = n11 - 1;
        if (n11 == 0) goto L_D9560;
        L_D94C4:;
        v89 = I32(v88 + g + 6760);
        if (v89 == 0) goto L_D94B8;
        if (v89 != 2) goto L_D9458;
        if (F32(v88 + a5) == 0.0)
        {
            v85 = v85 + 1;
        }
        if (v82 > 26) goto L_DA904;
        v93 = v82 / 9;
        v94 = v82 - v93 * 9;
        if (v94 == 0) goto L_DA904;
        if (v94 == 8) goto L_DA904;
        if (v94 == 1) goto L_DB184;
        if (v94 == 7) goto L_DB184;
        v95 = v81 * 4;
        v83 = v83 + 1;
        v81 = v81 + 1;
        W32(sp + v95 + 112, v82);
        L_D9554:;
        v82 = v82 + 1;
        v88 = v88 + 4;
        n11 = n11 - 1;
        if (n11 != 0) goto L_D94C4;
        L_D9560:;
        v96 = I32(a8 + 292);
        v97 = 0;
        if (v96 <= 0) goto L_D95E8;
        v98 = a8 + 212;
        v99 = 0;
        n12 = v96;
        L_D9580:;
        if (I32(v98) == 255) goto L_D95DC;
        v100 = v99 / 9;
        v101 = v99 - v100 * 9;
        if (v99 > 26)
        {
            v86 = v86 + 1;
            if (v101 == 0) goto L_D95DC;
            if (v101 != 8) goto L_D95D8;
            goto L_D95DC;
        }
        if (v101 == 0) goto L_DAE38;
        if (v101 == 8) goto L_DAE38;
        if (v101 == 1) goto L_DAE18;
        if (v101 == 7) goto L_DAE18;
        L_D95D8:;
        v97 = 1;
        L_D95DC:;
        v99 = v99 + 1;
        v98 = v98 + 16;
        n12 = n12 - 1;
        if (n12 != 0) goto L_D9580;
        L_D95E8:;
        if (v85 != 0)
        {
            v83 = v83 - v85 + 1;
        }
        v102 = v84 * 3 + (v83 * 2 + v96 * 3);
        if (v102 <= 7) goto L_D9724;
        if (I32(a8 + 192) != 0) goto L_DB13C;
        L_D9628:;
        v103 = v87 + v86;
        if (v84 <= 0) goto L_DB1B4;
        if (v102 > 10) goto L_DB144;
        if (v103 <= 2) goto L_DB1B4;
        if (v102 == 8) goto L_DB1B4;
        if (v81 > 0)
        {
            v104 = sp + 112;
            n13 = v81;
            do
            {
                v105 = v104;
                v104 = v104 + 4;
                v106 = I32(v105);
                W32(a6 + v106 * 4, I32(a6 + v106 * 4) | 256);
                n13 = n13 - 1;
            } while (n13 != 0);
        }
        L_D9688:;
        if (v86 <= 3) goto L_D9724;
        if ((v97 & 0xFF) != 0) goto L_D9724;
        if (v81 <= 0) goto L_D9724;
        v107 = sp + 112;
        n14 = v81;
        do
        {
            v108 = v107;
            v107 = v107 + 4;
            v109 = I32(v108);
            if (v109 <= 26)
            {
                v110 = v109 / 9;
                if ((uint)(v109 - v110 * 9 - 1) <= 6U) goto L_D970C;
            }
            W32(a6 + v109 * 4, I32(a6 + v109 * 4) | 1024);
        L_D970C:;
            n14 = n14 - 1;
        } while (n14 != 0);
        goto L_D9724;
        L_D9714:;
        if (I32(a8 + 192) != 0) goto L_D9414;
        L_D9720:;
        v96 = I32(a8 + 292);
        L_D9724:;
        v111 = I32(a8 + 204);
        if (v96 - v111 <= 1)
        {
            v393 = 0;
            v394 = 0;
            n48 = 34;
            v395 = 0;
            v396 = 0;
            goto L_DAFAC;
        }
        L_D9734:;
        v112 = U8(a8 + 208);
        v113 = I32(a8 + 200);
        v114 = v112;
        if (v112 == 0)
        {
            v115 = v111 + v113;
            if (v96 - v115 <= 1)
            {
                v448 = 0;
                v449 = 0;
                n59 = 34;
                goto L_DB540;
            }
        }
        L_D9758:;
        v116 = 0;
        v117 = sp + 292;
        do
        {
            v118 = I32(v117);
            if (v118 != 0)
            {
                if (v118 == 4)
                {
                    v116 = v116 + 3;
                    goto L_D9780;
                }
                v116 = v116 + v118;
            }
        L_D9780:;
            v117 = v117 + 4;
        } while (v117 != sp + 304);
        if (v116 > 4)
        {
            v119 = 0;
            v120 = 31;
            v121 = 0;
            do
            {
                v122 = v120 * 4;
                v123 = I32(v122 + (sp + 168));
                if (v123 != 0)
                {
                    W64(sp + 464, (long)v123);
                    x4 = F64(sp + 464);
                    x5 = F32(v122 + a5);
                    if (!((float)((float)(double)Bits(x4) + x5) == 2.0))
                    {
                        if (!((float)((float)(double)Bits(x4) + x5) < 2.0)) goto L_D97EC;
                        v125 = 1;
                        goto L_D9810;
                    }
                    v121 = v121 + 1;
                L_D97EC:;
                    v124 = v119 * 4;
                    v119 = v119 + 1;
                    W32(sp + v124 + 112, v120);
                }
                cr4 = Cmp(v120, 33);
                v120 = v120 + 1;
            } while ((cr4 & 2) == 0);
            v125 = 0;
        L_D9810:;
            if (v121 <= 1)
            {
                if ((v125 & 0xFF) != 0) goto L_D9818;
                if (v119 <= 0) goto L_D9818;
                v445 = sp + 112;
                n58 = v119;
                do
                {
                    v446 = v445;
                    v445 = v445 + 4;
                    v447 = I32(v446);
                    W32(a6 + v447 * 4, I32(a6 + v447 * 4) | 8192);
                    n58 = n58 - 1;
                } while (n58 != 0);
            }
        }
        L_D9818:;
        v126 = a6;
        v127 = a5;
        v128 = 0;
        v129 = 0;
        v130 = 0;
        cr5 = Cmp(v96, 0);
        L_D9834:;
        v131 = 0;
        v132 = v129 * 4 + (sp + 168);
        v133 = 0;
        n15 = 9;
        do
        {
            v134 = v132;
            v135 = v133 + (sp + 112);
            v132 = v132 + 4;
            v133 = v133 + 4;
            v136 = I32(v134);
            W32(v135, 0);
            if (v136 != 0)
            {
                v131 = v131 + 1;
                W32(v135, v136);
            }
            n15 = n15 - 1;
        } while (n15 != 0);
        if (v131 > 6)
        {
            if ((cr5 & 4) == 0) goto L_DAE54;
            v137 = a8 + 212;
            n16 = v96;
            v138 = a8 + 276;
            v139 = 0;
            do
            {
                v140 = I32(v137);
                if (v140 <= 26)
                {
                    if (v140 / 9 == v128)
                    {
                        v320 = sp + (v140 - v130) * 4;
                        if (I32(v138) == 1)
                        {
                            v380 = v140 / 3;
                            if (v140 == v380 * 3) goto L_D98D4;
                        }
                        W32(v320 + 112, I32(v320 + 112) - 1);
                        v321 = I32(v137 + 4);
                        v322 = v321 / 9;
                        v323 = sp + (v321 - v322 * 9) * 4;
                        W32(v323 + 112, I32(v323 + 112) - 1);
                        v324 = I32(v137 + 8);
                        v325 = v324 / 9;
                        v326 = sp + (v324 - v325 * 9) * 4;
                        W32(v326 + 112, I32(v326 + 112) - 1);
                    }
                }
                v139 = v139 + 1;
            L_D98D4:;
                v137 = v137 + 16;
                v138 = v138 + 4;
                n16 = n16 - 1;
            } while (n16 != 0);
            if (v139 <= 1) goto L_DAE54;
        }
        L_D98E8:;
        cr6 = Cmp(v128, 2);
        v130 = v130 + 9;
        v129 = v129 + 9;
        v126 = v126 + 36;
        v127 = v127 + 36;
        v128 = v128 + 1;
        if ((cr6 & 2) == 0) goto L_D9834;
        v141 = 0;
        v142 = 0;
        v143 = 0;
        do
        {
            v144 = v143 + (sp + 168);
            if (I32(v144) == 0)
            {
                if (I32(v144 + 36) == 0)
                {
                    if (I32(v144 + 72) == 0) goto L_D99B8;
                }
            }
            v145 = 0;
            v146 = v142 * 4 + (sp + 168);
            v147 = 0;
            do
            {
                v148 = v146;
                cr7 = Cmp(v145, 2);
                v146 = v146 + 4;
                v145 = v145 + 1;
                v149 = I32(v148);
                v150 = I32(v148 + 36);
                v151 = I32(v148 + 72);
                v147 = v147 + ((v149 >> 31) - v149 < 0 ? 1 : 0) + ((v150 >> 31) - v150 < 0 ? 1 : 0) + ((v151 >> 31) - v151 < 0 ? 1 : 0);
            } while ((cr7 & 2) == 0);
            if (v147 > 6)
            {
                v152 = v141 * 4;
                v141 = v141 + 1;
                W32(sp + v152 + 112, v142);
            }
        L_D99B8:;
            cr8 = Cmp(v142, 6);
            v143 = v143 + 4;
            v142 = v142 + 1;
        } while ((cr8 & 2) == 0);
        cr9 = Cmp(v141, 0);
        if (v141 < 0) goto L_D9B14;
        if ((cr9 & 4) == 0) goto L_D9B14;
        v153 = 0;
        v154 = sp + 112;
        L_D99E4:;
        v155 = 0;
        n17 = 34;
        do
        {
            v156 = v155 + (sp + 168);
            v157 = v155 + (sp + 304);
            v155 = v155 + 4;
            W32(v157, I32(v156));
            n17 = n17 - 1;
        } while (n17 != 0);
        v158 = I32(v154);
        v159 = v158 / 9;
        if ((cr5 & 4) == 0) goto L_DA924;
        v160 = a8 + 276;
        n18 = v96;
        v161 = a8 + 212;
        v162 = 0;
        goto L_D9ABC;
        L_D9A58:;
        v163 = I32(v161);
        L_D9A5C:;
        v162 = v162 + 1;
        v160 = v160 + 4;
        v164 = sp + 112 + v163 * 4;
        W32(v164 + 192, I32(v164 + 192) - 1);
        v165 = sp + 112 + I32(v161 + 4) * 4;
        W32(v165 + 192, I32(v165 + 192) - 1);
        v166 = I32(v161 + 8);
        v161 = v161 + 16;
        v167 = sp + 112 + v166 * 4;
        W32(v167 + 192, I32(v167 + 192) - 1);
        n18 = n18 - 1;
        if (n18 == 0) goto L_D9AFC;
        L_D9ABC:;
        do
        {
            if (I32(v160) != 1) goto L_D9A58;
            v163 = I32(v161);
            v168 = v163 / 9;
            if (v163 - v168 * 9 != v158 - v159 * 9) goto L_D9A5C;
            v160 = v160 + 4;
            v161 = v161 + 16;
            n18 = n18 - 1;
        } while (n18 != 0);
        L_D9AFC:;
        if (v162 <= 1) goto L_DA924;
        L_D9B04:;
        v153 = v153 + 1;
        v154 = v154 + 4;
        if (v153 != v141) goto L_D99E4;
        L_D9B14:;
        v169 = a5;
        v170 = 0;
        v171 = 0;
        v172 = 0;
        v173 = sp + 192;
        v174 = sp + 196;
        v175 = 1;
        do
        {
            v176 = v175 - 1;
            v177 = I32(v173 - 24);
            if (v177 > 0)
            {
                v178 = (long)v177;
                x6 = F32(v169);
                v171 = v171 + v177;
                W64(sp + 464, (long)v177);
                v179 = 10;
                if (!((float)((float)(double)I64(sp + 464) + x6) == 2.0))
                {
                    v179 = 0;
                }
                v180 = v170 * 4;
                v170 = v170 + 1;
                v181 = v175 * 4 + (sp + 168);
                v182 = v169 + 4;
                v183 = 1;
                W32(sp + v180 + 112, v176);
                do
                {
                    v184 = v181;
                    W64(sp + 464, v178);
                    v185 = v182;
                    x7 = F64(sp + 464);
                    cr10 = Cmp(v183, 2);
                    v181 = v181 + 4;
                    v186 = I32(v184);
                    v182 = v182 + 4;
                    v183 = v183 + 1;
                    x8 = F32(v185);
                    W64(sp + 464, (long)v186);
                    x9 = (float)((float)(double)I64(sp + 464) + x8);
                    if ((float)(double)Bits(x7) > x9)
                    {
                        W32(sp + 448, F2I(x8));
                        v177 = v186 + I32(sp + 448);
                    }
                    v178 = (long)v177;
                    if (x9 == 0.0)
                    {
                        v179 = v179 + 1;
                    }
                } while ((cr10 & 2) == 0);
                if (v179 > 10)
                {
                    v172 = v172 + 1;
                }
                if (v177 > 0)
                {
                    v187 = I32(v173 - 20);
                    if (v187 > 0)
                    {
                        if (v177 >= v187)
                        {
                            v171 = v171 + v187;
                            goto L_D9C54;
                        }
                        v171 = v171 + v177;
                    L_D9C54:;
                        v188 = v170 * 4;
                        v170 = v170 + 1;
                        W32(sp + v188 + 112, v175);
                    }
                    v189 = v175 + 1;
                    v190 = I32(v173 - 16);
                    if (v190 > 0)
                    {
                        if (v177 >= v190)
                        {
                            v171 = v171 + v190;
                            goto L_D9C8C;
                        }
                        v171 = v171 + v177;
                    L_D9C8C:;
                        v191 = v170 * 4;
                        v170 = v170 + 1;
                        W32(sp + v191 + 112, v189);
                    }
                }
            }
            v192 = v173;
            v193 = v175 + 7;
            v194 = I32(v173 + 8);
            if (v194 > 0)
            {
                v195 = (long)v194;
                x10 = F32(v169 + 32);
                v171 = v171 + v194;
                W64(sp + 464, (long)v194);
                v196 = 10;
                x11 = (float)(double)I64(sp + 464);
                if (!((float)(x11 + x10) == 2.0))
                {
                    v196 = 0;
                }
                v197 = v169;
                v198 = v170 * 4;
                v170 = v170 + 1;
                v199 = I32(v174);
                x12 = F32(v169 + 28);
                W64(sp + 464, (long)v199);
                x13 = F64(sp + 464);
                W32(sp + v198 + 112, v193);
                x14 = (float)((float)(double)Bits(x13) + x12);
                if (x14 < x11)
                {
                    W32(sp + 448, F2I(x12));
                    v194 = v199 + I32(sp + 448);
                    v195 = (long)v194;
                }
                if (x14 == 0.0)
                {
                    v196 = v196 + 1;
                }
                v200 = I32(v192);
                x15 = F32(v197 + 24);
                W64(sp + 464, v195);
                x16 = F64(sp + 464);
                W64(sp + 464, (long)v200);
                x17 = (float)((float)(double)I64(sp + 464) + x15);
                if ((float)(double)Bits(x16) > x17)
                {
                    W32(sp + 448, F2I(x15));
                    v194 = v200 + I32(sp + 448);
                }
                if (x17 == 0.0)
                {
                    v196 = v196 + 1;
                }
                if (v196 > 10)
                {
                    v172 = v172 + 1;
                }
                if (v194 > 0)
                {
                    v201 = v175 + 6;
                    if (v199 > 0)
                    {
                        if (v199 <= v194)
                        {
                            v171 = v171 + v199;
                            goto L_D9DD8;
                        }
                        v171 = v171 + v194;
                    L_D9DD8:;
                        v202 = v170 * 4;
                        v170 = v170 + 1;
                        W32(sp + v202 + 112, v201);
                    }
                    v203 = v175 + 5;
                    if (v200 > 0)
                    {
                        if (v194 >= v200)
                        {
                            v171 = v171 + v200;
                            goto L_D9E04;
                        }
                        v171 = v171 + v194;
                    L_D9E04:;
                        v204 = v170 * 4;
                        v170 = v170 + 1;
                        W32(sp + v204 + 112, v203);
                    }
                }
            }
            cr11 = Cmp(v175, 19);
            v173 = v173 + 36;
            v174 = v174 + 36;
            v169 = v169 + 36;
            v175 = v175 + 9;
        } while ((cr11 & 2) == 0);
        v205 = 27;
        n19 = 7;
        do
        {
            v206 = v205 * 4;
            v207 = I32(v206 + (sp + 168));
            if (v207 > 0)
            {
                v208 = v170 * 4;
                W32(sp + 448, F2I(F32(v206 + a5)));
                v209 = v207 + I32(sp + 448);
                if (v209 > 1)
                {
                    v171 = v171 + v207;
                    v170 = v170 + 1;
                    v172 = v172 + (v209 == 2 ? 1 : 0);
                    W32(sp + v208 + 112, v205);
                }
            }
            v205 = v205 + 1;
            n19 = n19 - 1;
        } while (n19 != 0);
        if (v172 > 1)
        {
            v171 = v171 - v172 + 1;
        }
        if (v171 <= 8) goto L_DA02C;
        if ((cr5 & 4) == 0) goto L_D9F38;
        v210 = a8 + 276;
        n20 = v96;
        v211 = a8 + 212;
        L_D9EEC:;
        v212 = I32(v210);
        v210 = v210 + 4;
        if (v212 == 1) goto L_DA8C4;
        v213 = I32(v211);
        if (v213 <= 26)
        {
            v214 = v213 / 9;
            v215 = v213 - v214 * 9;
            cr12 = Cmp(v215, 8);
            if (v215 != 0) goto L_DA8F0;
        }
        L_D9F30:;
        v211 = v211 + 16;
        n20 = n20 - 1;
        if (n20 != 0) goto L_D9EEC;
        L_D9F38:;
        v216 = 0;
        L_D9F3C:;
        v217 = I32(a8 + 296);
        if (v217 <= 2)
        {
            if (I32(sp + 112) <= 26)
            {
                if (v114 != 0)
                {
                    if (v77 > 0)
                    {
                        v218 = 0;
                        n21 = v77;
                        do
                        {
                            v219 = a8 + v218;
                            v218 = v218 + 12;
                            v220 = I32(v219 + 4);
                            if (v220 <= 26)
                            {
                                v221 = v220 / 9;
                                if (v220 != v221 * 9)
                                {
                                    v222 = I32(v219 + 12);
                                    v223 = v222 / 9;
                                    if (v222 - v223 * 9 != 8)
                                    {
                                        v216 = 1;
                                        goto L_D9FDC;
                                    }
                                }
                            }
                            n21 = n21 - 1;
                        } while (n21 != 0);
                    }
                L_D9FDC:;
                    if (v217 <= 1)
                    {
                        v469 = I32(a8 + 576);
                        if (v469 == 255) goto L_D9FE4;
                        if (v469 > 26) goto L_D9FE4;
                        v470 = v469 / 9;
                        v471 = v469 - v470 * 9;
                        if (v471 == 0) goto L_D9FE4;
                        if (v471 != 8) goto L_DA02C;
                    }
                }
            }
        }
        L_D9FE4:;
        if ((v216 & 0xFF) == 0)
        {
            if (v170 > 0)
            {
                v224 = sp + 112;
                n22 = v170;
                do
                {
                    v225 = v224;
                    v224 = v224 + 4;
                    v226 = I32(v225);
                    W32(a6 + v226 * 4, I32(a6 + v226 * 4) | 0x10000);
                    n22 = n22 - 1;
                } while (n22 != 0);
            }
        }
        L_DA02C:;
        v227 = 0;
        n23 = 9;
        do
        {
            v228 = v227 + (sp + 112);
            v227 = v227 + 4;
            W32(v228, 0);
            n23 = n23 - 1;
        } while (n23 != 0);
        v229 = 0;
        n24 = 34;
        do
        {
            v230 = v229 + (sp + 168);
            v231 = v229 + (sp + 304);
            v229 = v229 + 4;
            W32(v231, I32(v230));
            n24 = n24 - 1;
        } while (n24 != 0);
        if ((cr5 & 4) != 0)
        {
            v232 = a8 + 276;
            v233 = a8 + 212;
            n25 = v96;
            goto L_DA09C;
        L_DA094:;
            v233 = v233 + 16;
            n25 = n25 - 1;
            if (n25 == 0) goto L_DA110;
        L_DA09C:;
            do
            {
                v234 = I32(v232);
                v232 = v232 + 4;
                if (v234 != 1) goto L_DA094;
                v235 = I32(v233);
                v236 = sp + 112 + v235 * 4;
                if (v235 == 255) goto L_DA094;
                W32(v236 + 192, I32(v236 + 192) - 1);
                v237 = sp + 112 + I32(v233 + 4) * 4;
                W32(v237 + 192, I32(v237 + 192) - 1);
                v238 = I32(v233 + 8);
                v233 = v233 + 16;
                v239 = sp + 112 + v238 * 4;
                W32(v239 + 192, I32(v239 + 192) - 1);
                n25 = n25 - 1;
            } while (n25 != 0);
        }
        L_DA110:;
        v240 = 0;
        v241 = 0;
        v242 = 0;
        do
        {
            v243 = v240 * 4 + (sp + 304);
            v244 = a5 + v242;
            v245 = 0;
            v246 = 0;
            v247 = I32(v242 + (sp + 112));
            do
            {
                v248 = I32(v243);
                cr13 = Cmp(v248, 2);
                if (v248 <= 3)
                {
                    v343 = v244;
                    v344 = (long)v248;
                    if ((cr13 & 4) != 0) goto L_DA154;
                    W64(sp + 464, v344);
                    if (!((float)((float)(double)I64(sp + 464) + F32(v343)) < 3.0)) goto L_DA154;
                    v246 = 1;
                    goto L_DA154;
                }
                v248 = 3;
            L_DA154:;
                cr14 = Cmp(v245, 2);
                v247 = v247 + v248;
                v243 = v243 + 36;
                v244 = v244 + 36;
                v245 = v245 + 1;
            } while ((cr14 & 2) == 0);
            v249 = v242 + (sp + 112);
            W32(v249, v247);
            if ((v246 & 0xFF) != 0)
            {
                W32(v249, 0);
            }
            v250 = I32(v249);
            if (v241 < v250)
            {
                v241 = v250;
            }
            cr15 = Cmp(v240, 8);
            v242 = v242 + 4;
            v240 = v240 + 1;
        } while ((cr15 & 2) == 0);
        if (v241 <= 6) goto L_DA294;
        v251 = a6 + 36;
        v252 = a6 + 72;
        v253 = 0;
        v254 = 0;
        L_DA1CC:;
        do
        {
            if (I32(v254 + (sp + 112)) > 6)
            {
                if ((cr5 & 4) == 0) goto L_DACFC;
                v255 = a8 + 212;
                n26 = v96;
                v256 = a8 + 276;
                v257 = 0;
                goto L_DA240;
            L_DA204:;
                v258 = v259 / 9;
                v257 = v257 + (v259 - v258 * 9 != v253 ? 1 : 0);
            L_DA234:;
                v255 = v255 + 16;
                v256 = v256 + 4;
                n26 = n26 - 1;
                if (n26 == 0) goto L_DA274;
            L_DA240:;
                do
                {
                    v259 = I32(v255);
                    if (v259 == 255) goto L_DA234;
                    if (I32(v256) != 1)
                    {
                        if (v259 <= 26) goto L_DA204;
                    }
                    v257 = v257 + 1;
                    v255 = v255 + 16;
                    v256 = v256 + 4;
                    n26 = n26 - 1;
                } while (n26 != 0);
            L_DA274:;
                if (v257 <= 1) goto L_DACFC;
            }
            cr16 = Cmp(v253, 8);
            v254 = v254 + 4;
            v251 = v251 + 4;
            v252 = v252 + 4;
            v253 = v253 + 1;
        } while ((cr16 & 2) == 0);
        L_DA294:;
        v260 = I32(a8 + 296);
        if (v260 <= 2)
        {
            v261 = 0;
            n27 = 9;
            do
            {
                v262 = v261 + (sp + 112);
                v261 = v261 + 4;
                W32(v262, 0);
                n27 = n27 - 1;
            } while (n27 != 0);
            v263 = 0;
            v264 = 0;
            v265 = 0;
            do
            {
                v266 = v265 * 4;
                v267 = 0;
                v268 = v266 + (sp + 168);
                n28 = 9;
                do
                {
                    v269 = v268;
                    v268 = v268 + 4;
                    v270 = I32(v269);
                    if (v270 != 0)
                    {
                        v267 = v267 + v270;
                    }
                    n28 = n28 - 1;
                } while (n28 != 0);
                if (v267 > v264)
                {
                    v271 = v266 + (sp + 168);
                    v263 = 0;
                    n29 = 9;
                    v272 = 0;
                    do
                    {
                        v273 = v271;
                        v274 = v263 * 4;
                        v275 = v265 + v272;
                        v271 = v271 + 4;
                        v272 = v272 + 1;
                        if (I32(v273) != 0)
                        {
                            v263 = v263 + 1;
                            W32(sp + v274 + 112, v275);
                        }
                        n29 = n29 - 1;
                    } while (n29 != 0);
                    v264 = v267;
                }
                cr17 = Cmp(v265, 18);
                v265 = v265 + 9;
            } while ((cr17 & 2) == 0);
            v276 = 27;
            n30 = 7;
            do
            {
                v277 = v276 * 4;
                v278 = I32(v277 + (sp + 168));
                if (v278 > 1)
                {
                    W64(sp + 464, (long)v278);
                    x18 = F64(sp + 464);
                    x19 = F32(v277 + a5);
                    if ((float)((float)(double)Bits(x18) + x19) > 3.0 || (float)((float)(double)Bits(x18) + x19) == 3.0)
                    {
                        if (v278 == 4)
                        {
                            v264 = v264 + 3;
                            goto L_DA3C4;
                        }
                        v264 = v264 + v278;
                    L_DA3C4:;
                        v279 = v263 * 4;
                        v263 = v263 + 1;
                        W32(sp + v279 + 112, v276);
                    }
                }
                v276 = v276 + 1;
                n30 = n30 - 1;
            } while (n30 != 0);
            if (v264 > 7)
            {
                v280 = I32(sp + 112);
                if (v280 > 26) goto L_DAA18;
                v281 = v280 / 9;
                if ((cr5 & 4) != 0)
                {
                    v282 = a8 + 212;
                    n31 = v96;
                    do
                    {
                        v283 = I32(v282);
                        v282 = v282 + 16;
                        if (v283 <= 26)
                        {
                            if (v283 / 9 != v281)
                            {
                                v284 = 1;
                                goto L_DA450;
                            }
                        }
                        n31 = n31 - 1;
                    } while (n31 != 0);
                }
                v284 = 0;
            L_DA450:;
                if (v114 != 0)
                {
                    if (v77 > 0)
                    {
                        v285 = 0;
                        n32 = v77;
                        do
                        {
                            v286 = a8 + v285;
                            v285 = v285 + 12;
                            v287 = I32(v286 + 4);
                            if (v287 <= 26)
                            {
                                if (v287 / 9 == v281)
                                {
                                    v284 = 1;
                                    goto L_DA4A8;
                                }
                            }
                            n32 = n32 - 1;
                        } while (n32 != 0);
                    }
                L_DA4A8:;
                    if (v260 <= 1)
                    {
                        if (I32(a8 + 576) != 255) goto L_DA4BC;
                    }
                }
                if ((v284 & 0xFF) == 0) goto L_DAA18;
            }
        }
        L_DA4BC:;
        x20 = 1.0;
        L_DA4C0:;
        if (I32(a8 + 196) == 0)
        {
            if ((cr5 & 4) == 0) goto L_DB03C;
            v288 = I32(a8 + 212);
            n33 = v96;
            v289 = a8 + 228;
            if (v288 <= 26)
            {
                do
                {
                    v290 = v288 / 9;
                    v291 = v288 - v290 * 9;
                    if (v291 != 0)
                    {
                        if (v291 != 8) goto L_DA530;
                    }
                    n33 = n33 - 1;
                    if (n33 == 0) goto L_DB03C;
                    v288 = I32(v289);
                    v289 = v289 + 16;
                } while (v288 <= 26);
            }
        }
        L_DA530:;
        v292 = 0;
        v293 = 27;
        n34 = 4;
        v294 = 0;
        v295 = 0;
        do
        {
            v296 = v293 * 4;
            v297 = I32(v296 + (sp + 168));
            x21 = F32(v296 + a5);
            W64(sp + 464, (long)v297);
            x22 = (float)((float)(double)I64(sp + 464) + x21);
            if (x22 <= x20) goto L_DB1A4;
            if (x22 == 2.0)
            {
                v295 = v295 + 1;
                if (v295 > 1) goto L_DB1A4;
            }
            if (v297 != 0)
            {
                if (x22 > 3.0 || x22 == 3.0)
                {
                    if (v297 == 4)
                    {
                        v294 = v294 + 3;
                        goto L_DA5C4;
                    }
                    v294 = v294 + v297;
                L_DA5C4:;
                    v298 = v292 * 4;
                    v292 = v292 + 1;
                    W32(sp + v298 + 112, v293);
                }
            }
            v293 = v293 + 1;
            n34 = n34 - 1;
        } while (n34 != 0);
        v299 = 0;
        L_DA5E4:;
        if (v294 > 7)
        {
            if ((v299 & 0xFF) == 0)
            {
                if ((cr5 & 4) == 0) goto L_DB6F4;
                v300 = a8 + 212;
                v301 = 0;
                n35 = v96;
                v302 = 0;
                do
                {
                    v303 = I32(v300);
                    v304 = a8 + v302;
                    v300 = v300 + 16;
                    v302 = v302 + 12;
                    if (v303 <= 26)
                    {
                        if (I32(v304 + 4) > 30)
                        {
                            v301 = v301 + 1;
                        }
                    }
                    n35 = n35 - 1;
                } while (n35 != 0);
                if (v301 <= 1) goto L_DB6F4;
            }
        }
        L_DA648:;
        v305 = 0;
        v306 = 27;
        n36 = 7;
        v307 = 0;
        do
        {
            v308 = v306 * 4;
            v309 = I32(v308 + (sp + 168));
            if (v309 != 0)
            {
                W64(sp + 464, (long)v309);
                x23 = F64(sp + 464);
                x24 = F32(v308 + a5);
                if ((float)((float)(double)Bits(x23) + x24) > 3.0 || (float)((float)(double)Bits(x23) + x24) == 3.0)
                {
                    if (v309 == 4)
                    {
                        v307 = v307 + 3;
                        goto L_DA6B4;
                    }
                    v307 = v307 + v309;
                L_DA6B4:;
                    v310 = v305 * 4;
                    v305 = v305 + 1;
                    W32(sp + v310 + 112, v306);
                }
            }
            v306 = v306 + 1;
            n36 = n36 - 1;
        } while (n36 != 0);
        if (v307 > 10)
        {
            if ((cr5 & 4) == 0) goto L_DAF18;
            v311 = a8 + 228;
            n37 = v96;
            if (I32(a8 + 212) > 26)
            {
                do
                {
                    n37 = n37 - 1;
                    if (n37 == 0) goto L_DAF18;
                    v312 = I32(v311);
                    v311 = v311 + 16;
                } while (v312 > 26);
            }
        }
        L_DA708:;
        v313 = 0;
        v314 = 0;
        n38 = 34;
        do
        {
            v315 = v314 + a7;
            v316 = v314 + a6;
            v314 = v314 + 4;
            if (I32(v315) == 0)
            {
                v317 = I32(v316);
                if (v317 == 0) goto L_DA750;
                if (v317 == 64) goto L_DA750;
            }
            v313 = 1;
        L_DA750:;
            n38 = n38 - 1;
        } while (n38 != 0);
        if (v313 == 0)
        {
            if (v260 <= 2)
            {
                v318 = 27;
                n39 = 7;
                goto L_DA77C;
            L_DA774:;
                v318 = v318 + 1;
                n39 = n39 - 1;
                if (n39 == 0) goto L_DA7C0;
            L_DA77C:;
                do
                {
                    v319 = v318 * 4;
                    cr18 = Cmp(a3, v318);
                    if (I32(v319 + (sp + 168)) != 2) goto L_DA774;
                    cr19 = Cmp(a4, v318);
                    if ((cr18 & 2) == 0)
                    {
                        cr20 = Cmp(v318, 30);
                        if ((cr19 & 2) == 0)
                        {
                            if ((cr20 & 4) == 0) goto L_DA774;
                        }
                    }
                    W32(v319 + a6, 0x400000);
                    v318 = v318 + 1;
                    n39 = n39 - 1;
                } while (n39 != 0);
            }
        }
        L_DA7C0:;
        Leave(640);
        return;
        L_DA8C4:;
        v327 = I32(v211);
        v328 = v327 / 9;
        v329 = v327 - v328 * 9;
        cr12 = Cmp(v329, 6);
        if (v329 == 0) goto L_D9F30;
        L_DA8F0:;
        if ((cr12 & 2) != 0) goto L_D9F30;
        v216 = 1;
        goto L_D9F3C;
        L_DA8FC:;
        v86 = v86 + 1;
        goto L_D94A0;
        L_DA904:;
        v330 = v81 * 4;
        v86 = v86 + 1;
        v83 = v83 + 1;
        v81 = v81 + 1;
        W32(sp + v330 + 112, v82);
        goto L_D9554;
        L_DA924:;
        v331 = v158 * 4;
        v332 = 0;
        v333 = v331 + (sp + 304);
        v334 = a5 + v331;
        v335 = 0;
        v336 = 0;
        L_DA940:;
        v337 = v333;
        if (I32(v333) <= 0)
        {
            if (!(F32(v334) == 0.0)) goto L_DA954;
            v335 = 1;
            goto L_DA954;
        }
        v336 = v336 + 1;
        L_DA954:;
        if (I32(v337 + 4) <= 0) goto L_DAD7C;
        v336 = v336 + 1;
        L_DA964:;
        if (I32(v337 + 8) <= 0) goto L_DAD9C;
        L_DA970:;
        v336 = v336 + 1;
        L_DA974:;
        cr21 = Cmp(v332, 2);
        v333 = v333 + 36;
        v334 = v334 + 36;
        v332 = v332 + 1;
        if ((cr21 & 2) == 0) goto L_DA940;
        if (v336 <= 6) goto L_D9B04;
        if ((v335 & 0xFF) != 0) goto L_D9B04;
        v338 = a6 + v331;
        v339 = 0;
        do
        {
            v340 = v338;
            cr22 = Cmp(v339, 2);
            v338 = v338 + 36;
            v339 = v339 + 1;
            v341 = I32(v340 + 4);
            v342 = I32(v340 + 8);
            W32(v340, I32(v340) | 16384);
            W32(v340 + 8, v342 | 16384);
            W32(v340 + 4, v341 | 16384);
        } while ((cr22 & 2) == 0);
        goto L_D9B04;
        L_DAA18:;
        x20 = 1.0;
        v345 = 27;
        n40 = 7;
        goto L_DAA38;
        L_DAA30:;
        v345 = v345 + 1;
        n40 = n40 - 1;
        if (n40 == 0) goto L_DAA88;
        L_DAA38:;
        do
        {
            v346 = v345 * 4;
            if (I32(v346 + (sp + 168)) != 1) goto L_DAA30;
            v347 = v263 * 4;
            x25 = (float)(F32(v346 + a5) + x20);
            if (!(x25 > 3.0) && !(x25 == 3.0)) goto L_DAA30;
            W32(sp + v347 + 112, v345);
            v263 = v263 + 1;
            v345 = v345 + 1;
            n40 = n40 - 1;
        } while (n40 != 0);
        L_DAA88:;
        if (v263 <= 0) goto L_DA4C0;
        v348 = 0;
        n41 = v263;
        v349 = 0;
        v350 = sp + 112;
        goto L_DAAC4;
        L_DAAB4:;
        v351 = v349;
        L_DAAB8:;
        v349 = v351;
        v350 = v350 + 4;
        n41 = n41 - 1;
        if (n41 == 0) goto L_DAB6C;
        L_DAAC4:;
        do
        {
            v351 = I32(v350);
            v352 = v351 * 4;
            v353 = v351 >> 31;
            W32(a6 + v352, I32(a6 + v352) | 0x100000);
            if (v351 > 26) goto L_DAAB4;
            v354 = (MulHi(v351, 0x38E38E39) >> 1) - v353;
            v355 = v351 - v354 * 9;
            if (v355 != 0)
            {
                if (v355 != 8) goto L_DAAB8;
            }
            v356 = I32(sp + 112 + v352 + 56);
            x26 = F32(a5 + v352);
            W64(sp + 464, (long)v356);
            x27 = F64(sp + 464);
            if (!((float)((float)(double)Bits(x27) + x26) > 3.0) && !((float)((float)(double)Bits(x27) + x26) == 3.0)) goto L_DAAB8;
            if (v356 == 4)
            {
                v348 = v348 + 3;
                goto L_DAAB8;
            }
            v348 = v348 + v351;
            v349 = v351;
            v350 = v350 + 4;
            n41 = n41 - 1;
        } while (n41 != 0);
        L_DAB6C:;
        if (v348 > 4)
        {
            if (U8(a8 + 188) == 0)
            {
                v357 = sp + 112;
                n42 = v263;
                do
                {
                    v358 = v357;
                    v357 = v357 + 4;
                    v359 = I32(v358);
                    if (v359 <= 26)
                    {
                        W32(a7 + v359 * 4, I32(a7 + v359 * 4) | 8);
                    }
                    n42 = n42 - 1;
                } while (n42 != 0);
            }
        }
        if ((uint)(v351 - 18) > 8U) goto L_DA4C0;
        if ((cr5 & 4) != 0)
        {
            v360 = 0;
            v361 = 0;
            v362 = a8 + 192;
            do
            {
                v363 = v362 + 20;
                v364 = 0;
                do
                {
                    v365 = v363;
                    cr23 = Cmp(v364, 2);
                    v363 = v363 + 4;
                    v364 = v364 + 1;
                    v366 = I32(v365);
                    if ((uint)(v366 - 19) > 2U)
                    {
                        if (v366 != 23)
                        {
                            if (v366 != 25)
                            {
                                if (v366 != 31)
                                {
                                    v361 = 1;
                                    goto L_DAC1C;
                                }
                            }
                        }
                    }
                } while ((cr23 & 2) == 0);
            L_DAC1C:;
                v360 = v360 + 1;
                v362 = v362 + 16;
            } while (v96 != v360);
            if ((v361 & 0xFF) != 0) goto L_DA4C0;
        }
        v367 = 0;
        n43 = v263;
        do
        {
            v368 = v367 + (sp + 112);
            v369 = v367 + (sp + 304);
            v367 = v367 + 4;
            W32(v369, I32(v368));
            n43 = n43 - 1;
        } while (n43 != 0);
        v370 = sp + 304;
        v371 = 0;
        n44 = v263;
        v372 = 0;
        goto L_DACB4;
        L_DAC7C:;
        if (v373 == 23) goto L_DACC8;
        if (v373 == 25) goto L_DACC8;
        if (v373 == 31) goto L_DACC8;
        if (I32(sp + 112 + v373 * 4 + 56) > 2) goto L_DA4C0;
        L_DACAC:;
        v370 = v370 + 4;
        n44 = n44 - 1;
        if (n44 == 0)
        {
            if (v372 <= 8) goto L_DA4C0;
            v463 = sp + 112;
            n62 = v371;
            if (v371 <= 0) goto L_DA4C0;
            do
            {
                v464 = v463;
                v463 = v463 + 4;
                v465 = I32(v464);
                W32(a7 + v465 * 4, I32(a7 + v465 * 4) | 16);
                n62 = n62 - 1;
            } while (n62 != 0);
            goto L_DA4C0;
        }
        L_DACB4:;
        v373 = I32(v370);
        if ((uint)(v373 - 19) > 2U) goto L_DAC7C;
        L_DACC8:;
        v374 = I32(sp + 112 + v373 * 4 + 56);
        if (v374 == 4)
        {
            v372 = v372 + 3;
            goto L_DACE4;
        }
        v372 = v372 + v374;
        L_DACE4:;
        v375 = v371 * 4;
        v371 = v371 + 1;
        W32(sp + v375 + 112, v373);
        goto L_DACAC;
        L_DACFC:;
        v376 = v253 / 9;
        v377 = v253 - v376 * 9;
        if ((uint)v377 <= 1U) goto L_DAF10;
        if (v377 == 7) goto L_DAF10;
        v378 = 0x40000;
        if (v377 == 8) goto L_DAF10;
        L_DAD34:;
        v379 = v254 + a6;
        cr24 = Cmp(v253, 8);
        v254 = v254 + 4;
        v253 = v253 + 1;
        W32(v379, v378 | I32(v379));
        W32(v251, v378 | I32(v251));
        v251 = v251 + 4;
        W32(v252, v378 | I32(v252));
        v252 = v252 + 4;
        if ((cr24 & 2) == 0) goto L_DA1CC;
        goto L_DA294;
        L_DAD7C:;
        if (!(F32(v334 + 4) == 0.0)) goto L_DA964;
        v335 = 1;
        if (I32(v337 + 8) > 0) goto L_DA970;
        L_DAD9C:;
        if (!(F32(v334 + 8) == 0.0)) goto L_DA974;
        v335 = 1;
        goto L_DA974;
        L_DAE18:;
        v87 = v87 + 1;
        goto L_D95D8;
        L_DAE38:;
        v86 = v86 + 1;
        goto L_D95DC;
        L_DAE54:;
        v381 = v127;
        v382 = 0;
        n45 = 9;
        v383 = 0;
        v384 = 0;
        goto L_DAE84;
        L_DAE74:;
        v382 = v382 + 1;
        L_DAE78:;
        v384 = v384 + 4;
        v381 = v381 + 4;
        n45 = n45 - 1;
        if (n45 == 0) goto L_DAEB8;
        L_DAE84:;
        do
        {
            v385 = v381;
            if (I32(v384 + (sp + 112)) > 0) goto L_DAE74;
            if (!(F32(v385) == 0.0)) goto L_DAE78;
            v383 = 1;
            v384 = v384 + 4;
            v381 = v381 + 4;
            n45 = n45 - 1;
        } while (n45 != 0);
        L_DAEB8:;
        if ((v383 & 0xFF) != 0) goto L_D98E8;
        if (v382 <= 5) goto L_D98E8;
        v386 = v126;
        v387 = 0;
        n46 = 9;
        do
        {
            v388 = v387 + (sp + 112);
            v389 = v386;
            v387 = v387 + 4;
            v386 = v386 + 4;
            if (I32(v388) != 0)
            {
                W32(v389, I32(v389) | 0x8000);
            }
            n46 = n46 - 1;
        } while (n46 != 0);
        goto L_D98E8;
        L_DAF10:;
        v378 = 0x20000;
        goto L_DAD34;
        L_DAF18:;
        if (v305 <= 0) goto L_DA708;
        v390 = sp + 112;
        n47 = v305;
        do
        {
            v391 = v390;
            v390 = v390 + 4;
            v392 = I32(v391);
            W32(a7 + v392 * 4, I32(a7 + v392 * 4) | 128);
            n47 = n47 - 1;
        } while (n47 != 0);
        goto L_DA708;
        L_DAF60:;
        v87 = v87 + 1;
        goto L_D94A0;
        L_DAF88:;
        v395 = v395 + 1;
        L_DAF8C:;
        v397 = v393 * 4;
        v393 = v393 + 1;
        W32(sp + v397 + 112, v394);
        L_DAFA0:;
        v394 = v394 + 1;
        v396 = v396 + 4;
        n48 = n48 - 1;
        if (n48 == 0) goto L_DAFF0;
        L_DAFAC:;
        do
        {
            v398 = I32(v396 + g + 6760);
            if (v398 == 0) goto L_DAFA0;
            if (v398 <= 1) goto L_DAFA0;
            v399 = v396 + a5;
            if (v398 != 2) goto L_DAF88;
            if (!(F32(v399) == 0.0)) goto L_DAF8C;
            v394 = v394 + 1;
            v396 = v396 + 4;
            n48 = n48 - 1;
        } while (n48 != 0);
        L_DAFF0:;
        if (v395 + v111 <= 1) goto L_D9734;
        if (v393 <= 2) goto L_D9734;
        v400 = sp + 112;
        n49 = v393;
        do
        {
            v401 = v400;
            v400 = v400 + 4;
            v402 = I32(v401);
            W32(a6 + v402 * 4, I32(a6 + v402 * 4) | 2048);
            n49 = n49 - 1;
        } while (n49 != 0);
        goto L_D9734;
        L_DB03C:;
        v403 = 0;
        n50 = 27;
        v404 = 0;
        v405 = 0;
        goto L_DB070;
        L_DB060:;
        if (v406 == 8) goto L_DB0B8;
        L_DB064:;
        v404 = v404 + 1;
        v405 = v405 + 4;
        n50 = n50 - 1;
        if (n50 == 0) goto L_DB0FC;
        L_DB070:;
        v407 = v404 >> 31;
        v408 = I32(v405 + (sp + 168));
        if (v408 <= 1) goto L_DB064;
        v409 = v405 + a5;
        v410 = (MulHi(v404, 0x38E38E39) >> 1) - v407;
        v406 = v404 - v410 * 9;
        if (v406 != 0) goto L_DB060;
        L_DB0B8:;
        W64(sp + 464, (long)v408);
        x28 = F64(sp + 464);
        v411 = v403 * 4;
        x29 = F32(v409);
        if (!((float)((float)(double)Bits(x28) + x29) > 3.0) && !((float)((float)(double)Bits(x28) + x29) == 3.0)) goto L_DB064;
        W32(sp + v411 + 112, v404);
        v403 = v403 + 1;
        v404 = v404 + 1;
        v405 = v405 + 4;
        n50 = n50 - 1;
        if (n50 != 0) goto L_DB070;
        L_DB0FC:;
        if (v403 <= 3) goto L_DA530;
        v412 = sp + 112;
        n51 = v403;
        do
        {
            v413 = v412;
            v412 = v412 + 4;
            v414 = I32(v413);
            W32(a7 + v414 * 4, I32(a7 + v414 * 4) | 4);
            n51 = n51 - 1;
        } while (n51 != 0);
        goto L_DA530;
        L_DB13C:;
        if (v102 <= 9) goto L_D9628;
        L_DB144:;
        v415 = sp + 112;
        n52 = v81;
        if (v81 <= 0) goto L_D9688;
        do
        {
            v416 = v415;
            v415 = v415 + 4;
            v417 = I32(v416);
            W32(a6 + v417 * 4, I32(a6 + v417 * 4) | 128);
            n52 = n52 - 1;
        } while (n52 != 0);
        goto L_D9688;
        L_DB184:;
        v418 = v81 * 4;
        v87 = v87 + 1;
        v83 = v83 + 1;
        v81 = v81 + 1;
        W32(sp + v418 + 112, v82);
        goto L_D9554;
        L_DB1A4:;
        v299 = 1;
        goto L_DA5E4;
        L_DB1B4:;
        if (v103 <= 3) goto L_D9688;
        if (v81 <= 0) goto L_D9688;
        v419 = sp + 112;
        n53 = v81;
        do
        {
            v420 = v419;
            v419 = v419 + 4;
            v421 = I32(v420);
            W32(a6 + v421 * 4, I32(a6 + v421 * 4) | 512);
            n53 = n53 - 1;
        } while (n53 != 0);
        goto L_D9688;
        L_DB1FC:;
        v47 = v47 - 2;
        goto L_D923C;
        L_DB20C:;
        v422 = 1;
        L_DB210:;
        v423 = I32(a8 + 576);
        if (a3 == v423) goto L_DB44C;
        if (a4 == v423) goto L_DB44C;
        if (v423 > 30) goto L_DB44C;
        L_DB22C:;
        if (v40 <= 1) goto L_D8E8C;
        cr25 = Cmp(v41, 1);
        if (v41 > 1) goto L_D8E8C;
        if ((v422 & 0xFF) != 0) goto L_D8E8C;
        v424 = 0;
        n54 = 31;
        v425 = v423 != 255 ? 1 : 0;
        v426 = v425;
        do
        {
            v427 = a8 + v424;
            v424 = v424 + 4;
            v428 = I32(v427 + 52);
            if (v428 != 0)
            {
                v426 = v426 + (v428 == 2 ? 1 : 0);
            }
            n54 = n54 - 1;
        } while (n54 != 0);
        cr26 = Cmp(v426, 0);
        if (v426 != 0)
        {
            if ((cr26 & 4) != 0) goto L_DB2B0;
            goto L_D8E8C;
        }
        if ((cr25 & 2) == 0) goto L_D8E8C;
        L_DB2B0:;
        v429 = 0;
        do
        {
            v430 = v429 * 4;
            v431 = v429 >> 31;
            v432 = v429 + 1;
            if (I32(a8 + v430 + 52) != 0)
            {
                v433 = (MulHi(v429, 0x38E38E39) >> 1) - v431;
                if (v429 - v433 * 9 <= 5)
                {
                    v434 = a6 + v430;
                    if (I32(a8 + v432 * 4 + 52) != 0)
                    {
                        W32(v434, I32(v434) | 4);
                        W32(v434 + 4, I32(v434 + 4) | 4);
                    }
                    if (I32(a8 + v430 + 60) != 0)
                    {
                        W32(v434, I32(v434) | 4);
                        W32(v434 + 8, I32(v434 + 8) | 4);
                    }
                }
            }
            v429 = v432;
        } while (v432 <= 26);
        if (v39 > 0)
        {
            v435 = 0;
            n55 = v39;
            do
            {
                v436 = v435 + a8;
                v435 = v435 + 12;
                v437 = I32(v436 + 4);
                if (v437 != 255)
                {
                    v438 = I32(v436 + 8);
                    if (v437 != v438)
                    {
                        v439 = I32(v436 + 12);
                        W32(a6 + v437 * 4, I32(a6 + v437 * 4) | 4);
                        W32(a6 + v438 * 4, I32(a6 + v438 * 4) | 4);
                        W32(a6 + v439 * 4, I32(a6 + v439 * 4) | 4);
                    }
                }
                n55 = n55 - 1;
            } while (n55 != 0);
        }
        if (v425 == 0) goto L_D8E8C;
        if (a3 == v423) goto L_D8E8C;
        if (a4 == v423) goto L_D8E8C;
        if (v423 > 30) goto L_D8E8C;
        W32(a6 + v423 * 4, I32(a6 + v423 * 4) | 4);
        goto L_D8E8C;
        L_DB44C:;
        v422 = 1;
        goto L_DB22C;
        L_DB454:;
        v440 = 1;
        L_DB458:;
        if (v47 <= 10) goto L_D909C;
        if ((v440 & 0xFF) != 0) goto L_D909C;
        if (v45 <= 0) goto L_D909C;
        v441 = sp + 112;
        n56 = v45;
        do
        {
            v442 = v441 + 4;
            v443 = I32(v441);
            W32(a6 + v443 * 4, I32(a6 + v443 * 4) | 2);
            n57 = n56 - 1;
            if (n57 == 0) goto L_D909C;
            v441 = v442 + 4;
            v444 = I32(v442);
            W32(a6 + v444 * 4, I32(a6 + v444 * 4) | 2);
            n56 = n57 - 1;
        } while (n56 != 0);
        goto L_D909C;
        L_DB538:;
        v449 = v449 + 1;
        n59 = n59 - 1;
        if (n59 == 0) goto L_DB5AC;
        L_DB540:;
        do
        {
            v450 = v112 + g;
            v451 = v112 + a5;
            v112 = v112 + 4;
            v452 = I32(v450 + 6760);
            if (v452 <= 2) goto L_DB538;
            W64(sp + 464, (long)v452);
            if (!((float)((float)(double)I64(sp + 464) + F32(v451)) == 4.0)) goto L_DB538;
            v453 = v448 * 4;
            if ((uint)(v452 - 3) > 1U) goto L_DB538;
            v448 = v448 + 1;
            W32(sp + v453 + 112, v449);
            v449 = v449 + 1;
            n59 = n59 - 1;
        } while (n59 != 0);
        L_DB5AC:;
        if (v115 <= 1) goto L_D9758;
        if (v448 <= 2) goto L_D9758;
        v454 = sp + 112;
        n60 = v448;
        do
        {
            v455 = v454;
            v454 = v454 + 4;
            v456 = I32(v455);
            if (v456 != 255)
            {
                W32(a6 + v456 * 4, I32(a6 + v456 * 4) | 4096);
            }
            n60 = n60 - 1;
        } while (n60 != 0);
        goto L_D9758;
        L_DB620:;
        v458 = v458 + 1;
        v459 = v459 + 4;
        n61 = n61 - 1;
        if (n61 == 0) goto L_D90B0;
        L_DB62C:;
        v460 = I32(v457);
        v457 = v457 + 4;
        if (v460 == 0) goto L_DB620;
        if (v460 != 1) goto L_D8E8C;
        v461 = v458 / 9;
        v462 = v458 - v461 * 9;
        if (v462 == 0) goto L_D8E8C;
        if (v462 == 7) goto L_D8E8C;
        if (v462 == 8) goto L_D8E8C;
        if (I32(a8 + v459 + 4) != 0) goto L_D8E8C;
        goto L_D90B0;
        L_DB698:;
        v27 = U8(a8 + 208);
        L_DB69C:;
        v440 = 0;
        goto L_DB458;
        L_DB6F4:;
        if (v292 <= 0) goto L_DA648;
        v466 = sp + 112;
        n63 = v292;
        do
        {
            v467 = v466;
            v466 = v466 + 4;
            v468 = I32(v467);
            W32(a7 + v468 * 4, I32(a7 + v468 * 4) | 32);
            n63 = n63 - 1;
        } while (n63 != 0);
        goto L_DA648;
        L_DB7A0:;
        if (v33 != 1)
        {
            if (v35 != 1) goto L_D9010;
        }
        L_DB7A8:;
        v37 = 16;
        goto L_D9014;
    }

    public static void ai_call_decide(int g, int a2, int a3, int a4, int a5, int a6, int a7, int a8, int a9, int a10, int a11, int a12, int a13)
    {
        int n1 = 0, v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, n2 = 0, v11 = 0, v12 = 0;
        int v13 = 0, v14 = 0, v15 = 0, cr1 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, n3 = 0, v23 = 0, v24 = 0;
        int cr2 = 0, cr3 = 0, v25 = 0, v26 = 0, v27 = 0, n4 = 0, v28 = 0, v29 = 0, v30 = 0, cr4 = 0, cr5 = 0, v31 = 0, n5 = 0, v32 = 0;
        int v33 = 0, v34 = 0, n6 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0, v43 = 0, v44 = 0, v45 = 0;
        int v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0, v51 = 0, v52 = 0, n7 = 0, v53 = 0, v54 = 0, v55 = 0, v56 = 0, v57 = 0, v58 = 0;
        int v59 = 0, v60 = 0, v61 = 0, v62 = 0, v63 = 0, n8 = 0, v64 = 0, v65 = 0, v66 = 0, v67 = 0, v68 = 0, v69 = 0, v70 = 0, v71 = 0;
        int v72 = 0, v73 = 0, v74 = 0, n9 = 0, v75 = 0, v76 = 0, v77 = 0, v78 = 0, v79 = 0, v80 = 0, v81 = 0, v82 = 0, v83 = 0, v84 = 0;
        int v85 = 0, n10 = 0, v86 = 0, v87 = 0, n11 = 0, v88 = 0, v89 = 0, v90 = 0, v91 = 0, v92 = 0, v93 = 0, v94 = 0, v95 = 0, v96 = 0;
        int v97 = 0, v98 = 0, v99 = 0, v100 = 0, v101 = 0, n12 = 0, v102 = 0, v103 = 0, n13 = 0, v104 = 0, v105 = 0, v106 = 0, v107 = 0, v108 = 0;
        int v109 = 0, v110 = 0, v111 = 0, v112 = 0, v113 = 0, v114 = 0, v115 = 0, v116 = 0, v117 = 0, n14 = 0, v118 = 0, v119 = 0, n15 = 0, v120 = 0;
        int v121 = 0, v122 = 0, v123 = 0, v124 = 0, v125 = 0, v126 = 0, v127 = 0, v128 = 0, v129 = 0, v130 = 0, v131 = 0, v132 = 0, v133 = 0, v134 = 0;
        int v135 = 0, n16 = 0, v136 = 0, v137 = 0, v138 = 0, v139 = 0, v140 = 0, v141 = 0, v142 = 0, v143 = 0, v144 = 0, v145 = 0, v146 = 0, v147 = 0;
        int n17 = 0, v148 = 0, v149 = 0, v150 = 0, v151 = 0, v152 = 0, v153 = 0, v154 = 0, v155 = 0, v156 = 0, v157 = 0, v158 = 0, v159 = 0, n18 = 0;
        int v160 = 0, v161 = 0, v162 = 0, v163 = 0, v164 = 0, v165 = 0, v166 = 0, v167 = 0, v168 = 0, v169 = 0, v170 = 0, v171 = 0, v172 = 0, n19 = 0;
        int v173 = 0, v174 = 0, v175 = 0, v176 = 0, v177 = 0, v178 = 0, v179 = 0, v180 = 0, v181 = 0, v182 = 0, v183 = 0, v184 = 0, n20 = 0, v185 = 0;
        int v186 = 0, v187 = 0, v188 = 0, v189 = 0, v190 = 0, v191 = 0, v192 = 0, v193 = 0, v194 = 0, v195 = 0, v196 = 0, n21 = 0, v197 = 0, v198 = 0;
        int v199 = 0, v200 = 0, v201 = 0, v202 = 0, v203 = 0, v204 = 0, v205 = 0, v206 = 0, v207 = 0, v208 = 0, v209 = 0, v210 = 0, v211 = 0, v212 = 0;
        int v213 = 0;
        int sp = Enter(608);
        n1 = 34;
        v1 = 0;
        v2 = I32(a9);
        v3 = I32(a11);
        v4 = I32(a12);
        v5 = I32(a10);
        W32(a9, -1);
        W32(sp + 432, a3);
        W32(a10, -1);
        do
        {
            v6 = v1 + (sp + 284);
            v7 = v1 + (sp + 148);
            v1 = v1 + 4;
            W32(v6, 0);
            W32(v7, 0);
            n1 = n1 - 1;
        } while (n1 != 0);
        v8 = -1;
        ai_yaku_outlook(g, a2, a4, a5, a6, sp + 284, sp + 148, a7);
        v9 = -1;
        v10 = 0;
        n2 = 34;
        v11 = 0;
        v12 = 0;
        v13 = 0;
        do
        {
            v14 = v13 + (sp + 284);
            v15 = v13 + (sp + 148);
            cr1 = Cmp(v10, 26);
            v13 = v13 + 4;
            v16 = I32(v14);
            if (v16 != 0)
            {
                v17 = v10 >> 31;
                v11 = v11 | v16;
                if ((v16 & 0x8000) != 0)
                {
                    v8 = (MulHi(v10, 0x38E38E39) >> 1) - v17;
                }
                if ((cr1 & 4) == 0)
                {
                    v18 = v10 >> 31;
                    if ((v16 & 0x100000) != 0)
                    {
                        v9 = (MulHi(v10, 0x38E38E39) >> 1) - v18;
                    }
                }
                v12 = v12 | I32(v15);
            }
            v10 = v10 + 1;
            n2 = n2 - 1;
        } while (n2 != 0);
        if ((v11 & 4) == 0)
        {
            v19 = I32(sp + a8 * 4 + 284);
            if ((v19 & 8) == 0)
            {
                if ((v19 & 16) != 0) goto L_DB99C;
                if ((v19 & 32) == 0) goto L_DB9A4;
            }
        }
        L_DB99C:;
        W32(a11, -1);
        L_DB9A4:;
        if ((v11 & 1) != 0)
        {
            if (v3 != -1)
            {
                W32(a11, v3);
            }
            if (v2 != -1)
            {
                W32(a9, v2);
                if (I32(a3 + 68) != 255)
                {
                    W32(a13, I32(a13) | 1);
                }
                if (I32(a3 + 76) != 255)
                {
                    W32(a13, I32(a13) | 2);
                }
                if (I32(a3 + 84) != 255)
                {
                    W32(a13, I32(a13) | 4);
                }
            }
            if (v4 != -1)
            {
                W32(a12, v4);
            }
            if (v5 != -1)
            {
                if (a8 > 26)
                {
                    if (I32(g + a8 * 4 + 6760) <= 2)
                    {
                        W32(a10, 255);
                        goto L_DBA38;
                    }
                    W32(a10, v5);
                }
            }
        }
        L_DBA38:;
        if ((v11 & 0x400000) != 0)
        {
            if (v5 != -1)
            {
                if ((I32(sp + a8 * 4 + 284) & 0x400000) != 0)
                {
                    W32(a10, 255);
                }
            }
        }
        if (I32(g + 11968) == 0)
        {
            if ((v11 & 2) != 0) goto L_DCA5C;
        }
        L_DBA80:;
        if ((v11 & 896) != 0)
        {
            if (v5 != -1)
            {
                if (I32(g + a8 * 4 + 6760) > 2)
                {
                    W32(a10, v5);
                    goto L_DBAB8;
                }
                W32(a10, 255);
            }
        L_DBAB8:;
            W32(a11, -1);
            W32(a12, -1);
        }
        if ((v11 & 1024) != 0)
        {
            if (v5 != -1)
            {
                if (a8 <= 26)
                {
                    v207 = a8 / 9;
                    v208 = a8 - v207 * 9;
                    if (v208 == 0) goto L_DBAE0;
                    if (v208 == 8) goto L_DBAE0;
                    if (I32(g + a8 * 4 + 6760) > 2)
                    {
                        W32(a10, v5);
                        goto L_DBAE0;
                    }
                    W32(a10, 255);
                }
            }
        L_DBAE0:;
            W32(a11, -1);
            W32(a12, -1);
            W32(a9, -1);
        }
        if ((v11 & 2048) != 0)
        {
            v20 = a8 * 4;
            W64(sp + 448, (long)(sp + 112));
            if ((I32(sp + 112 + v20 + 172) & 2048) != 0)
            {
                if (I32(a10) != -1)
                {
                    if (I32(g + v20 + 6760) != 2)
                    {
                        if (F32(v20 + a6) > 1.0)
                        {
                            if ((v11 & -2945) == 0)
                            {
                                W32(a10, -1);
                            }
                        }
                    }
                }
                W32(a11, -1);
                if (I32(a9) != -1) goto L_DBB30;
                goto L_DBBC8;
            }
            if (I32(a9) == -1) goto L_DBBC8;
        L_DBB30:;
            v21 = 1;
            v22 = I32(sp + 432) + 68;
            n3 = 6;
            do
            {
                v23 = I32(v22);
                if (v23 != 255)
                {
                    v24 = I32(g + (a2 * 100 + v23) * 4 + 320);
                    if (v24 != 255)
                    {
                        cr2 = Cmp(v21, 4);
                        if ((I32(sp + 112 + v24 * 4 + 172) & 2048) != 0)
                        {
                            cr3 = Cmp(v21, 2);
                            if ((cr2 & 4) == 0)
                            {
                                if ((cr3 & 4) != 0)
                                {
                                    W32(a13, RotL(RotL(I32(a13), 30) & 0x7FFFFFFF, 2));
                                    goto L_DBBB0;
                                }
                                W32(a13, I32(a13) & -2);
                                goto L_DBBB0;
                            }
                            W32(a13, RotL(RotL(I32(a13), 29) & 0x7FFFFFFF, 3));
                        }
                    }
                }
            L_DBBB0:;
                v21 = v21 + 1;
                v22 = v22 + 4;
                n3 = n3 - 1;
            } while (n3 != 0);
            if (I32(a13) == 0)
            {
                W32(a9, -1);
            }
        }
        L_DBBC8:;
        if ((v11 & 4096) != 0)
        {
            if (v3 != -1)
            {
                W32(a11, 255);
            }
        }
        if ((v11 & 0x8000) != 0)
        {
            if (a8 <= 26) goto L_DC480;
        }
        L_DBBF8:;
        if ((v11 & 16384) != 0)
        {
            if (a8 <= 26) goto L_DBF98;
        }
        L_DBC0C:;
        if ((v11 & 0x10000) != 0)
        {
            if (a8 <= 26) goto L_DCE54;
            if (v3 != -1)
            {
                W32(a11, v3);
            }
            if (v2 != -1)
            {
                W32(a9, v2);
            }
            if (v5 != -1)
            {
                W32(a10, v5);
            }
            if (v4 != -1)
            {
                W32(a12, v4);
            }
        }
        L_DBC50:;
        if ((v11 & 0x60000) != 0)
        {
            v25 = a8 * 4;
            W64(sp + 448, (long)(sp + 112));
            if ((I32(sp + 112 + v25 + 172) & 0x20000) != 0)
            {
                if (v5 == -1) goto L_DBC84;
                if (I32(g + v25 + 6760) != 2) goto L_DBC84;
                W32(a10, 255);
            }
        L_DBC84:;
            if (I32(a9) != -1)
            {
                v26 = 1;
                v27 = I32(sp + 432) + 68;
                n4 = 6;
                goto L_DBCCC;
            L_DBCB0:;
                W32(a13, RotL(RotL(I32(a13), 29) & 0x7FFFFFFF, 3));
            L_DBCC0:;
                v26 = v26 + 1;
                v27 = v27 + 4;
                n4 = n4 - 1;
                if (n4 == 0) goto L_DBD4C;
            L_DBCCC:;
                do
                {
                    v28 = I32(v27);
                    if (v28 == 255) goto L_DBCC0;
                    v29 = I32(g + (a2 * 100 + v28) * 4 + 320);
                    if (v29 == 255) goto L_DBCC0;
                    v30 = I32(sp + 112 + v29 * 4 + 172);
                    cr4 = Cmp(v26, 4);
                    if ((v30 & 0x20000) == 0)
                    {
                        if ((v30 & 0x40000) == 0) goto L_DBCC0;
                    }
                    cr5 = Cmp(v26, 2);
                    if ((cr4 & 4) != 0) goto L_DBCB0;
                    if ((cr5 & 4) == 0)
                    {
                        W32(a13, I32(a13) & -2);
                        goto L_DBCC0;
                    }
                    v26 = v26 + 1;
                    v27 = v27 + 4;
                    W32(a13, RotL(RotL(I32(a13), 30) & 0x7FFFFFFF, 2));
                    n4 = n4 - 1;
                } while (n4 != 0);
            L_DBD4C:;
                if (I32(a13) == 0)
                {
                    W32(a9, -1);
                }
            }
        }
        if ((v11 & 0x100000) != 0)
        {
            if (a8 <= 26)
            {
                v31 = v9;
                if (v9 == -1) goto L_DBDF0;
                if (a8 / 9 != v31) goto L_DBDF0;
            }
            if (v3 != -1)
            {
                W32(a11, v3);
            }
            if (v2 != -1)
            {
                W32(a9, v2);
                if (I32(a3 + 68) != 255)
                {
                    W32(a13, I32(a13) | 1);
                }
                if (I32(a3 + 76) != 255)
                {
                    W32(a13, I32(a13) | 2);
                }
                if (I32(a3 + 84) != 255)
                {
                    W32(a13, I32(a13) | 4);
                }
            }
            if (v5 != -1)
            {
                W32(a10, v5);
            }
            if (v4 != -1)
            {
                W32(a12, v4);
            }
        }
        L_DBDF0:;
        if ((v12 & 4) != 0)
        {
            if (v5 != -1)
            {
                if (I32(g + a8 * 4 + 6760) == 2)
                {
                    v209 = a8 / 9;
                    v210 = a8 - v209 * 9;
                    if (v210 != 0)
                    {
                        if (v210 != 8) goto L_DBE20;
                    }
                    W32(a10, 255);
                }
            }
        L_DBE20:;
            W32(a11, -1);
            W32(a12, -1);
            W32(a9, -1);
        }
        if ((v12 & 32) != 0)
        {
            if (v5 != -1)
            {
                if (I32(g + a8 * 4 + 6760) == 2)
                {
                    if ((uint)(a8 - 27) > 3U) goto L_DBE60;
                    W32(a10, 255);
                }
            }
        L_DBE60:;
            W32(a11, -1);
            W32(a12, -1);
            W32(a9, -1);
        }
        if ((v12 & 128) != 0)
        {
            if (v5 != -1)
            {
                if (I32(g + a8 * 4 + 6760) == 2)
                {
                    if (a8 <= 26) goto L_DBEA0;
                    W32(a10, 255);
                }
            }
        L_DBEA0:;
            W32(a11, -1);
            W32(a12, -1);
            W32(a9, -1);
        }
        if ((v11 & 8192) != 0)
        {
            if (v5 != -1)
            {
                if (I32(g + a8 * 4 + 6760) == 2)
                {
                    if (a8 <= 30) goto L_DBEE0;
                    W32(a10, 255);
                }
            }
        }
        L_DBEE0:;
        Leave(608);
        return;
        L_DBF98:;
        if (v2 == -1) goto L_DBC0C;
        n5 = 9;
        v32 = 0;
        W32(a9, 255);
        W64(sp + 448, (long)(sp + 112));
        W32(a13, 0);
        do
        {
            v33 = v32 + (int)I64(sp + 448);
            v32 = v32 + 4;
            W32(v33, 0);
            n5 = n5 - 1;
        } while (n5 != 0);
        v34 = 0;
        n6 = 9;
        L_DBFF4:;
        v35 = v34 + (sp + 284);
        v36 = v34 + (int)I64(sp + 448);
        if ((I32(v35) & 16384) != 0) goto L_DD240;
        v36 = v34 + (int)I64(sp + 448);
        if ((I32(v35 + 36) & 16384) != 0) goto L_DD240;
        v36 = v34 + (int)I64(sp + 448);
        if ((I32(v35 + 72) & 16384) != 0) goto L_DD240;
        L_DC050:;
        v34 = v34 + 4;
        n6 = n6 - 1;
        if (n6 != 0) goto L_DBFF4;
        v37 = I32(sp + 148);
        v38 = g + a8 * 4 + 6752;
        v39 = I32(sp + 152);
        v40 = I32(sp + 156);
        v41 = 0;
        v42 = a8 / 9;
        v43 = sp + (a8 - v42 * 9) * 4;
        L_DC0B8:;
        v44 = v41 * 4;
        v45 = v41 + 1;
        v46 = v41 * 4 + 8;
        v47 = v45 * 4;
        v48 = I32(sp + v46 + 112);
        v49 = I32(sp + v47 + 112);
        if (I32(sp + v44 + 112) == 0) goto L_DD458;
        if (v49 == 0) goto L_DD458;
        if (v48 == 0) goto L_DD458;
        v50 = I32(a3 + 68);
        if (v50 != 255)
        {
            v51 = a2 * 100;
            if (I32(v38 + 8) != 0)
            {
                if (I32(g + I32(g + (v51 + v50) * 4 + 320) * 4 + 6760) != 0)
                {
                    if (I32(g + I32(g + (v51 + I32(a3 + 72)) * 4 + 320) * 4 + 6760) != 0) goto L_DC230;
                }
            }
            v52 = 0;
            n7 = 9;
            do
            {
                v53 = v52 + (int)I64(sp + 448);
                v52 = v52 + 4;
                W32(v53, 0);
                n7 = n7 - 1;
            } while (n7 != 0);
            W32(v43 + 112, I32(v43 + 112) + 1);
            v54 = I32(a3 + 72);
            v55 = I32(g + (v51 + v50) * 4 + 320);
            v56 = v55 / 9;
            v57 = sp + (v55 - v56 * 9) * 4;
            W32(v57 + 112, I32(v57 + 112) + 1);
            v58 = I32(g + (v51 + v54) * 4 + 320);
            v59 = v58 / 9;
            v60 = sp + (v58 - v59 * 9) * 4;
            W32(v60 + 112, I32(v60 + 112) + 1);
            if (I32(sp + v44 + 112) == 1)
            {
                if (I32(sp + v47 + 112) != 1) goto L_DC230;
                if (I32(sp + v46 + 112) != 1) goto L_DC230;
                W32(a13, I32(a13) | 1);
            }
        }
        L_DC230:;
        v61 = I32(a3 + 76);
        if (v61 != 255)
        {
            v62 = a2 * 100;
            if (I32(v38 + 8) != 0)
            {
                if (I32(g + I32(g + (v62 + v61) * 4 + 320) * 4 + 6760) != 0)
                {
                    if (I32(g + I32(g + (v62 + I32(a3 + 80)) * 4 + 320) * 4 + 6760) != 0) goto L_DC34C;
                }
            }
            v63 = 0;
            n8 = 9;
            do
            {
                v64 = v63 + (int)I64(sp + 448);
                v63 = v63 + 4;
                W32(v64, 0);
                n8 = n8 - 1;
            } while (n8 != 0);
            W32(v43 + 112, I32(v43 + 112) + 1);
            v65 = I32(a3 + 80);
            v66 = I32(g + (v62 + v61) * 4 + 320);
            v67 = v66 / 9;
            v68 = sp + (v66 - v67 * 9) * 4;
            W32(v68 + 112, I32(v68 + 112) + 1);
            v69 = I32(g + (v62 + v65) * 4 + 320);
            v70 = v69 / 9;
            v71 = sp + (v69 - v70 * 9) * 4;
            W32(v71 + 112, I32(v71 + 112) + 1);
            if (v37 == 1)
            {
                if (v39 != 1) goto L_DC348;
                if (v40 != 1) goto L_DC348;
                v41 = 9;
                W32(a13, I32(a13) | 2);
                goto L_DC34C;
            }
        L_DC348:;
            v41 = 9;
        }
        L_DC34C:;
        v72 = I32(a3 + 84);
        v45 = v41 + 1;
        if (v72 == 255) goto L_DD458;
        if (I32(v38 + 8) == 0)
        {
            v73 = a2 * 100;
            goto L_DC39C;
        }
        v73 = a2 * 100;
        if (I32(g + I32(g + (v73 + v72) * 4 + 320) * 4 + 6760) != 0) goto L_DD424;
        L_DC39C:;
        v74 = 0;
        n9 = 9;
        do
        {
            v75 = v74 + (int)I64(sp + 448);
            v74 = v74 + 4;
            W32(v75, 0);
            n9 = n9 - 1;
        } while (n9 != 0);
        W32(v43 + 112, I32(v43 + 112) + 1);
        v76 = v73 + I32(a3 + 88);
        v77 = I32(g + (v73 + v72) * 4 + 320);
        v78 = v77 / 9;
        v79 = sp + (v77 - v78 * 9) * 4;
        W32(v79 + 112, I32(v79 + 112) + 1);
        v80 = I32(g + v76 * 4 + 320);
        v81 = v80 / 9;
        v82 = sp + (v80 - v81 * 9) * 4;
        W32(v82 + 112, I32(v82 + 112) + 1);
        if (v37 == 1)
        {
            if (v39 != 1) goto L_DC468;
            if (v40 != 1) goto L_DC468;
            W32(a13, I32(a13) | 4);
        }
        L_DC468:;
        if (I32(a13) != 0) goto L_DBC0C;
        W32(a9, -1);
        goto L_DBC0C;
        L_DC480:;
        if (v2 == -1) goto L_DBBF8;
        W32(a9, 255);
        W32(a13, 0);
        v83 = I32(a3 + 68);
        if (v83 != 255)
        {
            v84 = a2 * 100;
            if (I32(g + a8 * 4 + 6760) != 0)
            {
                if (I32(g + I32(g + (v84 + v83) * 4 + 320) * 4 + 6760) != 0)
                {
                    if (I32(g + I32(g + (v84 + I32(a3 + 72)) * 4 + 320) * 4 + 6760) != 0) goto L_DC64C;
                }
            }
            W64(sp + 448, (long)(sp + 112));
            v85 = 0;
            n10 = 9;
            do
            {
                v86 = v85 + (int)I64(sp + 448);
                v85 = v85 + 4;
                W32(v86, 0);
                n10 = n10 - 1;
            } while (n10 != 0);
            v87 = I32(a3 + 72);
            n11 = 9;
            v88 = (int)I64(sp + 448);
            v89 = 0;
            v90 = a8 / 9;
            v91 = sp + (a8 - v90 * 9) * 4;
            W32(v91 + 112, I32(v91 + 112) + 1);
            v92 = I32(g + (v84 + v83) * 4 + 320);
            v93 = v92 / 9;
            v94 = sp + (v92 - v93 * 9) * 4;
            W32(v94 + 112, I32(v94 + 112) + 1);
            v95 = I32(g + (v84 + v87) * 4 + 320);
            v96 = v95 / 9;
            v97 = sp + (v95 - v96 * 9) * 4;
            W32(v97 + 112, I32(v97 + 112) + 1);
            do
            {
                v98 = v88;
                v88 = v88 + 4;
                if (I32(v98) != 0)
                {
                    v213 = v89 / 3;
                    if (v89 != v213 * 3) goto L_DC64C;
                    goto L_DC630;
                }
                v89 = v89 + 1;
                n11 = n11 - 1;
            } while (n11 != 0);
        L_DC630:;
            if (v92 / 9 == v8)
            {
                W32(a13, 1);
            }
        }
        L_DC64C:;
        v99 = I32(a3 + 76);
        if (v99 != 255)
        {
            v100 = a2 * 100;
            if (I32(g + a8 * 4 + 6760) != 0)
            {
                if (I32(g + I32(g + (v100 + v99) * 4 + 320) * 4 + 6760) != 0)
                {
                    if (I32(g + I32(g + (v100 + I32(a3 + 80)) * 4 + 320) * 4 + 6760) != 0) goto L_DC7FC;
                }
            }
            v101 = 0;
            n12 = 9;
            W64(sp + 448, (long)(sp + 112));
            do
            {
                v102 = v101 + (int)I64(sp + 448);
                v101 = v101 + 4;
                W32(v102, 0);
                n12 = n12 - 1;
            } while (n12 != 0);
            v103 = I32(a3 + 80);
            n13 = 9;
            v104 = (int)I64(sp + 448);
            v105 = 0;
            v106 = a8 / 9;
            v107 = sp + (a8 - v106 * 9) * 4;
            W32(v107 + 112, I32(v107 + 112) + 1);
            v108 = I32(g + (v100 + v99) * 4 + 320);
            v109 = v108 / 9;
            v110 = sp + (v108 - v109 * 9) * 4;
            W32(v110 + 112, I32(v110 + 112) + 1);
            v111 = I32(g + (v100 + v103) * 4 + 320);
            v112 = v111 / 9;
            v113 = sp + (v111 - v112 * 9) * 4;
            W32(v113 + 112, I32(v113 + 112) + 1);
            do
            {
                v114 = v104;
                v104 = v104 + 4;
                if (I32(v114) != 0)
                {
                    v212 = v105 / 3;
                    if (v105 != v212 * 3) goto L_DC7FC;
                    goto L_DC7E0;
                }
                v105 = v105 + 1;
                n13 = n13 - 1;
            } while (n13 != 0);
        L_DC7E0:;
            if (v108 / 9 == v8)
            {
                W32(a13, I32(a13) | 2);
            }
        }
        L_DC7FC:;
        v115 = I32(a3 + 84);
        if (v115 != 255)
        {
            v116 = a2 * 100;
            if (I32(g + a8 * 4 + 6760) != 0)
            {
                if (I32(g + I32(g + (v116 + v115) * 4 + 320) * 4 + 6760) != 0)
                {
                    if (I32(g + I32(g + (v116 + I32(a3 + 88)) * 4 + 320) * 4 + 6760) != 0) goto L_DC9AC;
                }
            }
            v117 = 0;
            n14 = 9;
            W64(sp + 448, (long)(sp + 112));
            do
            {
                v118 = v117 + (int)I64(sp + 448);
                v117 = v117 + 4;
                W32(v118, 0);
                n14 = n14 - 1;
            } while (n14 != 0);
            v119 = I32(a3 + 88);
            n15 = 9;
            v120 = (int)I64(sp + 448);
            v121 = 0;
            v122 = a8 / 9;
            v123 = sp + (a8 - v122 * 9) * 4;
            W32(v123 + 112, I32(v123 + 112) + 1);
            v124 = I32(g + (v116 + v115) * 4 + 320);
            v125 = v124 / 9;
            v126 = sp + (v124 - v125 * 9) * 4;
            W32(v126 + 112, I32(v126 + 112) + 1);
            v127 = I32(g + (v116 + v119) * 4 + 320);
            v128 = v127 / 9;
            v129 = sp + (v127 - v128 * 9) * 4;
            W32(v129 + 112, I32(v129 + 112) + 1);
            do
            {
                v130 = v120;
                v120 = v120 + 4;
                if (I32(v130) != 0)
                {
                    v211 = v121 / 3;
                    if (v121 != v211 * 3) goto L_DC9AC;
                    goto L_DC990;
                }
                v121 = v121 + 1;
                n15 = n15 - 1;
            } while (n15 != 0);
        L_DC990:;
            if (v124 / 9 == v8)
            {
                W32(a13, I32(a13) | 4);
                goto L_DBBF8;
            }
        }
        L_DC9AC:;
        if (I32(a13) != 0) goto L_DBBF8;
        W32(a9, -1);
        goto L_DBBF8;
        L_DCA5C:;
        if (a8 > 26) goto L_DBA80;
        v131 = a8 / 9;
        v132 = a8 - v131 * 9;
        if (v3 != -1)
        {
            W32(a11, v3);
        }
        if (v2 != -1)
        {
            W32(a9, v2);
        }
        if (v5 != -1)
        {
            W32(a10, v5);
        }
        if (v4 != -1)
        {
            W32(a12, v4);
        }
        if (v132 == 0) goto L_DD410;
        if (v132 == 8) goto L_DD410;
        L_DCACC:;
        if (I32(a9) == -1) goto L_DBA80;
        W32(a13, 0);
        v133 = I32(a3 + 68);
        if (v133 != 255)
        {
            v134 = a2 * 100;
            if (I32(g + a8 * 4 + 6760) != 0)
            {
                if (I32(g + I32(g + (v134 + v133) * 4 + 320) * 4 + 6760) == 0) goto L_DCB10;
                if (I32(g + I32(g + (v134 + I32(a3 + 72)) * 4 + 320) * 4 + 6760) != 0) goto L_DCC00;
            }
        L_DCB10:;
            v135 = 0;
            n16 = 9;
            W64(sp + 448, (long)(sp + 112));
            do
            {
                v136 = v135 + (int)I64(sp + 448);
                v135 = v135 + 4;
                W32(v136, 0);
                n16 = n16 - 1;
            } while (n16 != 0);
            v137 = I32(a3 + 72);
            v138 = sp + v132 * 4;
            W32(v138 + 112, I32(v138 + 112) + 1);
            v139 = I32(g + (v134 + v133) * 4 + 320);
            v140 = v139 / 9;
            v141 = sp + (v139 - v140 * 9) * 4;
            W32(v141 + 112, I32(v141 + 112) + 1);
            v142 = I32(g + (v134 + v137) * 4 + 320);
            v143 = v142 / 9;
            v144 = sp + (v142 - v143 * 9) * 4;
            W32(v144 + 112, I32(v144 + 112) + 1);
            if (I32(sp + 112) == 0)
            {
                if (I32(sp + 144) != 0) goto L_DCC00;
                W32(a13, 1);
            }
        }
        L_DCC00:;
        v145 = I32(a3 + 76);
        if (v145 != 255)
        {
            v146 = a2 * 100;
            if (I32(g + a8 * 4 + 6760) != 0)
            {
                if (I32(g + I32(g + (v146 + v145) * 4 + 320) * 4 + 6760) == 0) goto L_DCC2C;
                if (I32(g + I32(g + (v146 + I32(a3 + 80)) * 4 + 320) * 4 + 6760) != 0) goto L_DCD1C;
            }
        L_DCC2C:;
            v147 = 0;
            n17 = 9;
            W64(sp + 448, (long)(sp + 112));
            do
            {
                v148 = v147 + (int)I64(sp + 448);
                v147 = v147 + 4;
                W32(v148, 0);
                n17 = n17 - 1;
            } while (n17 != 0);
            v149 = I32(a3 + 80);
            v150 = sp + v132 * 4;
            W32(v150 + 112, I32(v150 + 112) + 1);
            v151 = I32(g + (v146 + v145) * 4 + 320);
            v152 = v151 / 9;
            v153 = sp + (v151 - v152 * 9) * 4;
            W32(v153 + 112, I32(v153 + 112) + 1);
            v154 = I32(g + (v146 + v149) * 4 + 320);
            v155 = v154 / 9;
            v156 = sp + (v154 - v155 * 9) * 4;
            W32(v156 + 112, I32(v156 + 112) + 1);
            if (I32(sp + 112) == 0)
            {
                if (I32(sp + 144) != 0) goto L_DCD1C;
                W32(a13, I32(a13) | 2);
            }
        }
        L_DCD1C:;
        v157 = I32(a3 + 84);
        if (v157 == 255) goto L_DD3F8;
        v158 = a2 * 100;
        if (I32(g + a8 * 4 + 6760) != 0) goto L_DD394;
        L_DCD48:;
        v159 = 0;
        n18 = 9;
        W64(sp + 448, (long)(sp + 112));
        do
        {
            v160 = v159 + (int)I64(sp + 448);
            v159 = v159 + 4;
            W32(v160, 0);
            n18 = n18 - 1;
        } while (n18 != 0);
        v161 = I32(a3 + 88);
        v162 = sp + v132 * 4;
        W32(v162 + 112, I32(v162 + 112) + 1);
        v163 = I32(g + (v158 + v157) * 4 + 320);
        v164 = v163 / 9;
        v165 = sp + (v163 - v164 * 9) * 4;
        W32(v165 + 112, I32(v165 + 112) + 1);
        v166 = I32(g + (v158 + v161) * 4 + 320);
        v167 = v166 / 9;
        v168 = sp + (v166 - v167 * 9) * 4;
        W32(v168 + 112, I32(v168 + 112) + 1);
        if (I32(sp + 112) != 0) goto L_DD3F8;
        if (I32(sp + 144) != 0) goto L_DD3F8;
        W32(a13, I32(a13) | 4);
        goto L_DBA80;
        L_DCE54:;
        v169 = a8 / 9;
        v170 = a8 - v169 * 9;
        if (v3 != -1)
        {
            W32(a11, v3);
        }
        if (v2 != -1)
        {
            W32(a9, v2);
        }
        if (v5 != -1)
        {
            W32(a10, v5);
        }
        if (v4 != -1)
        {
            W32(a12, v4);
        }
        if (v170 != 0)
        {
            if (v170 != 8)
            {
                W32(a11, -1);
                W32(a12, -1);
                W32(a10, -1);
            }
        }
        if (v2 == -1) goto L_DBC50;
        W32(a13, 0);
        v171 = I32(a3 + 68);
        if (v171 != 255)
        {
            v172 = 0;
            W64(sp + 448, (long)(sp + 112));
            n19 = 9;
            do
            {
                v173 = v172 + (int)I64(sp + 448);
                v172 = v172 + 4;
                W32(v173, 0);
                n19 = n19 - 1;
            } while (n19 != 0);
            v174 = I32(a3 + 72);
            v175 = sp + v170 * 4;
            v176 = a2 * 100;
            W32(v175 + 112, I32(v175 + 112) + 1);
            v177 = I32(g + (v176 + v171) * 4 + 320);
            v178 = v177 / 9;
            v179 = sp + (v177 - v178 * 9) * 4;
            W32(v179 + 112, I32(v179 + 112) + 1);
            v180 = I32(g + (v176 + v174) * 4 + 320);
            v181 = v180 / 9;
            v182 = sp + (v180 - v181 * 9) * 4;
            W32(v182 + 112, I32(v182 + 112) + 1);
            if (I32(sp + 112) != 0) goto L_DD388;
            if (I32(sp + 144) != 0) goto L_DD388;
        }
        L_DCFE0:;
        v183 = I32(a3 + 76);
        if (v183 != 255)
        {
            W64(sp + 448, (long)(sp + 112));
            v184 = 0;
            n20 = 9;
            do
            {
                v185 = v184 + (int)I64(sp + 448);
                v184 = v184 + 4;
                W32(v185, 0);
                n20 = n20 - 1;
            } while (n20 != 0);
            v186 = I32(a3 + 80);
            v187 = sp + v170 * 4;
            v188 = a2 * 100;
            W32(v187 + 112, I32(v187 + 112) + 1);
            v189 = I32(g + (v188 + v183) * 4 + 320);
            v190 = v189 / 9;
            v191 = sp + (v189 - v190 * 9) * 4;
            W32(v191 + 112, I32(v191 + 112) + 1);
            v192 = I32(g + (v188 + v186) * 4 + 320);
            v193 = v192 / 9;
            v194 = sp + (v192 - v193 * 9) * 4;
            W32(v194 + 112, I32(v194 + 112) + 1);
            if (I32(sp + 112) != 0) goto L_DD368;
            if (I32(sp + 144) != 0) goto L_DD368;
        }
        L_DD0EC:;
        v195 = I32(a3 + 84);
        if (v195 != 255)
        {
            v196 = 0;
            n21 = 9;
            W64(sp + 448, (long)(sp + 112));
            do
            {
                v197 = v196 + (int)I64(sp + 448);
                v196 = v196 + 4;
                W32(v197, 0);
                n21 = n21 - 1;
            } while (n21 != 0);
            v198 = I32(a3 + 88);
            v199 = sp + v170 * 4;
            v200 = a2 * 100;
            W32(v199 + 112, I32(v199 + 112) + 1);
            v201 = I32(g + (v200 + v195) * 4 + 320);
            v202 = v201 / 9;
            v203 = sp + (v201 - v202 * 9) * 4;
            W32(v203 + 112, I32(v203 + 112) + 1);
            v204 = I32(g + (v200 + v198) * 4 + 320);
            v205 = v204 / 9;
            v206 = sp + (v204 - v205 * 9) * 4;
            W32(v206 + 112, I32(v206 + 112) + 1);
            if (I32(sp + 112) != 0) goto L_DD378;
            if (I32(sp + 144) != 0) goto L_DD378;
        }
        if (I32(a13) != 0) goto L_DBC50;
        W32(a9, -1);
        goto L_DBC50;
        L_DD240:;
        W32(v36, 1);
        goto L_DC050;
        L_DD368:;
        W32(a13, I32(a13) | 2);
        goto L_DD0EC;
        L_DD378:;
        W32(a13, I32(a13) | 4);
        goto L_DBC50;
        L_DD388:;
        W32(a13, 1);
        goto L_DCFE0;
        L_DD394:;
        if (I32(g + I32(g + (v158 + v157) * 4 + 320) * 4 + 6760) == 0) goto L_DCD48;
        if (I32(g + I32(g + (v158 + I32(a3 + 88)) * 4 + 320) * 4 + 6760) == 0) goto L_DCD48;
        L_DD3F8:;
        if (I32(a13) != 0) goto L_DBA80;
        W32(a9, -1);
        goto L_DBA80;
        L_DD410:;
        W32(a9, -1);
        W32(a11, -1);
        W32(a12, -1);
        W32(a10, -1);
        goto L_DCACC;
        L_DD424:;
        if (I32(g + I32(g + (v73 + I32(a3 + 88)) * 4 + 320) * 4 + 6760) == 0) goto L_DC39C;
        L_DD458:;
        if (v45 > 6) goto L_DC468;
        v41 = v45;
        goto L_DC0B8;
    }

    public static void ai_yaku_discard_cost(int g, int a2, int a3, int a4, int a5, int a6, int a7, int a8, int a9)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0, v4 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0;
        int v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0;
        int v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0, v51 = 0, v52 = 0, v53 = 0, v54 = 0, v55 = 0, v56 = 0;
        int v57 = 0, v58 = 0, v59 = 0, v60 = 0, v61 = 0, v62 = 0, v63 = 0, v64 = 0, v65 = 0, v66 = 0, v67 = 0, v68 = 0, v69 = 0, v70 = 0;
        int v71 = 0, n2 = 0, v72 = 0, v73 = 0, v74 = 0, v75 = 0, v76 = 0, v77 = 0, v78 = 0, v79 = 0, v80 = 0, v81 = 0, v82 = 0, v83 = 0;
        int v84 = 0, v85 = 0, v86 = 0, v87 = 0, v88 = 0, v89 = 0, v90 = 0, v91 = 0, v92 = 0, cr1 = 0, v93 = 0, n3 = 0, v94 = 0, v95 = 0;
        int v96 = 0, v97 = 0, v98 = 0, v99 = 0, v100 = 0, v101 = 0, v102 = 0, n4 = 0, v103 = 0, v104 = 0, v105 = 0, v106 = 0, cr2 = 0, cr3 = 0;
        int v107 = 0, v108 = 0, v109 = 0, n5 = 0, v110 = 0, v111 = 0, v112 = 0, v113 = 0, v114 = 0, v115 = 0, v116 = 0, v117 = 0, v118 = 0, v119 = 0;
        int v120 = 0, v121 = 0;
        long v5 = 0;
        double x1 = 0, x2 = 0, x3 = 0, x4 = 0, x5 = 0, x6 = 0, x7 = 0, x8 = 0, x9 = 0, x10 = 0, x11 = 0, x12 = 0, x13 = 0, x14 = 0;
        double x15 = 0, x16 = 0, x17 = 0, x18 = 0, x19 = 0, x20 = 0, x21 = 0;
        int sp = Enter(592);
        W32(sp + 264, g);
        if (I32(a7 + 300) != 0) goto L_DE438;
        W64(sp + 320, (long)(sp + 112));
        v1 = 0;
        n1 = 34;
        do
        {
            v2 = v1 + a6;
            v3 = v1 + a9;
            v4 = v1 + (int)I64(sp + 320);
            v1 = v1 + 4;
            W32(v2, 0);
            W32(v3, 0);
            W32(v4, 0);
            n1 = n1 - 1;
        } while (n1 != 0);
        v5 = (long)(uint)I32(sp + 264);
        W64(sp + 272, v5);
        W64(sp + 304, (long)(uint)a5);
        W64(sp + 280, (long)a2);
        W64(sp + 288, (long)a3);
        W64(sp + 296, (long)a4);
        W32(sp + 268, 0x38E30000);
        ai_yaku_outlook((int)v5, a2, a3, a4, a5, a9, sp + 112, a7);
        v6 = a7 + 440;
        v7 = I32(sp + 264) + 6760;
        v8 = 0;
        v9 = 0;
        v10 = -2;
        W32(sp + 268, I32(sp + 268) | 0x8E39);
        W32(sp + 260, -1);
        L_DD93C:;
        v11 = v9 + a9;
        v12 = I32(v11);
        if (v12 == 0) goto L_DE3DC;
        if ((v12 & 1) == 0)
        {
            if ((v12 & 0x400000) == 0) goto L_DD9B0;
        }
        W64(sp + 328, (long)I32(v7));
        x1 = F64(sp + 328);
        x2 = F32(v9 + a5);
        if ((float)((float)(double)Bits(x1) + x2) > 2.0 || (float)((float)(double)Bits(x1) + x2) == 2.0)
        {
            v13 = v9 + a6;
            WF32(v13, (float)(F32(v13) + 1.5));
        }
        L_DD9B0:;
        if ((v12 & 2) != 0)
        {
            if (I32(a7 + 296) > 2)
            {
                if (U8(a7 + 188) == 0) goto L_DDAE4;
            }
            v14 = v9 + a6;
            v15 = I32(a7);
            W32(a8, I32(a8) | 2);
            WF32(v14, (float)(F32(v14) + 1.5));
            if (v15 > 0)
            {
                v16 = 0;
                v17 = 0;
                goto L_DDA3C;
            L_DDA0C:;
                v18 = I32(v19 + 12);
                v20 = v18 / 9;
                if (v18 - v20 * 9 == 8) goto L_DDA90;
            L_DDA34:;
                if (v15 <= v16) goto L_DDAA0;
            L_DDA3C:;
                v19 = v17 + a7;
                v21 = v16;
                v16 = v16 + 1;
                v17 = v17 + 12;
                v22 = I32(v19 + 4);
                if (v22 == 255) goto L_DDA34;
                if (v22 <= 26)
                {
                    v23 = v22 / 9;
                    if (v22 != v23 * 9) goto L_DDA0C;
                }
            L_DDA90:;
                ai_flush_bonus(a7, v21);
                v15 = I32(a7);
                if (v15 > v16) goto L_DDA3C;
            }
        L_DDAA0:;
            v24 = I32(a7 + 576);
            if (v24 != 255)
            {
                if (v24 > 26) goto L_DE4C4;
                v25 = (MulHi(v24, I32(sp + 268)) >> 1) - (v24 >> 31);
                v26 = v24 - v25 * 9;
                if (v26 == 0) goto L_DE4C4;
                if (v26 == 8) goto L_DE4C4;
            }
        }
        L_DDAE4:;
        v27 = I32(v11);
        if ((v27 & 4) == 0) goto L_DDBC0;
        if (I32(a7 + 296) > 2)
        {
            if (U8(a7 + 188) == 0) goto L_DDBC0;
        }
        if (v8 > 26)
        {
            if (I32(a7 + 576) == v8) goto L_DDBAC;
        }
        if (I32(v9 + a7 + 52) == 0) goto L_DDBAC;
        v28 = (MulHi(v8, I32(sp + 268)) >> 1) - (v8 >> 31);
        v29 = v8 - v28 * 9;
        if (v29 <= 1) goto L_DE75C;
        v30 = (int)I64(sp + 272);
        v31 = I32(v30 + v10 * 4 + 6760) + I32(v30 + I32(sp + 260) * 4 + 6760);
        if (v29 <= 6) goto L_DE764;
        if (v29 == 7)
        {
            v118 = I32(sp + 264) + v9;
            goto L_DE778;
        }
        L_DDBA4:;
        if (v31 == 0) goto L_DDBC0;
        L_DDBAC:;
        v32 = v9 + a6;
        WF32(v32, (float)(F32(v32) + 1.5));
        L_DDBC0:;
        if ((v27 & 56) == 0) goto L_DDD28;
        v33 = (MulHi(v8, I32(sp + 268)) >> 1) - (v8 >> 31);
        v34 = v8 - v33 * 9;
        if (v34 > 5) goto L_DDD28;
        v35 = v8 - v34;
        if (v34 > 1)
        {
            v35 = v10;
        }
        v36 = v35;
        v37 = v35 + 3;
        x3 = 0.0;
        L_DDC3C:;
        v38 = v36 * 4;
        v39 = v36 + 1;
        if ((I32(a9 + v38) & 56) == 0) goto L_DDCF0;
        if ((I32(a9 + v38 + 4) & 56) == 0) goto L_DDCF0;
        if ((I32(a9 + v38 + 8) & 56) == 0) goto L_DDCF0;
        v40 = 0;
        if (I32((int)I64(sp + 272) + v38 + 6760) <= 1)
        {
            W32(sp + 256, F2I(F32(a5 + v38)));
            v40 = I32(sp + 256);
        }
        v39 = v36 + 1;
        if (I32((int)I64(sp + 272) + v39 * 4 + 6760) <= 1)
        {
            W32(sp + 256, F2I(F32(a5 + v38 + 4)));
            v40 = v40 + I32(sp + 256);
        }
        if (I32((int)I64(sp + 272) + v38 + 6768) <= 1)
        {
            W32(sp + 256, F2I(F32(a5 + v38 + 8)));
            v40 = v40 + I32(sp + 256);
        }
        if ((v27 & 8) == 0) goto L_DE83C;
        x4 = 2.0;
        L_DDCE4:;
        if (x4 > x3)
        {
            x3 = x4;
        }
        L_DDCF0:;
        if (v37 > v39)
        {
            v36 = v39;
            goto L_DDC3C;
        }
        x5 = (float)(x3 + 1.0);
        if (I32(v7) <= 2)
        {
            v41 = v9 + a6;
            WF32(v41, (float)(x5 + F32(v41)));
        }
        L_DDD28:;
        if ((v27 & 64) != 0)
        {
            v42 = I32(a7 + v9 + 52);
            if (v42 != 0)
            {
                if (v8 > 26)
                {
                    if (v42 == 1)
                    {
                        x20 = F32(v6);
                        x21 = ai_keep_values((int)I64(sp + 280), v8, (int)I64(sp + 304), (int)I64(sp + 288), (int)I64(sp + 296));
                        WF32(v6, (float)(x20 + x21));
                        goto L_DDD78;
                    }
                }
                if (v42 == 2)
                {
                    WF32(v6, (float)(F32(v6) + 20.0));
                    goto L_DDD78;
                }
                if (v42 != 3) goto L_DE788;
                WF32(v6, (float)(F32(v6) + 30.0));
            }
        }
        L_DDD78:;
        v43 = I32(v11);
        if ((v43 & 896) != 0)
        {
            v44 = I32(v7);
            if (v44 <= 3)
            {
                W64(sp + 328, (long)v44);
                x6 = F64(sp + 328);
                x7 = F32(v9 + a5);
                if ((float)((float)(double)Bits(x6) + x7) > 2.0 || (float)((float)(double)Bits(x6) + x7) == 2.0)
                {
                    if ((v43 & 128) == 0)
                    {
                        if ((v43 & 256) != 0)
                        {
                            x8 = 2.5;
                            goto L_DDDD8;
                        }
                        x8 = 1.5;
                        goto L_DDDD8;
                    }
                    x8 = 3.0;
                L_DDDD8:;
                    v45 = v9 + a6;
                    WF32(v45, (float)(x8 + F32(v45)));
                }
            }
        }
        if ((v43 & 1024) != 0)
        {
            v46 = I32(v7);
            if (v46 <= 3)
            {
                W64(sp + 328, (long)v46);
                x9 = F64(sp + 328);
                x10 = F32(v9 + a5);
                if ((float)((float)(double)Bits(x9) + x10) > 2.0 || (float)((float)(double)Bits(x9) + x10) == 2.0)
                {
                    v47 = v9 + a6;
                    WF32(v47, (float)(F32(v47) + 5.0));
                }
            }
        }
        if ((v43 & 2048) != 0)
        {
            v48 = I32(v7);
            if (v48 <= 3)
            {
                W64(sp + 328, (long)v48);
                x11 = F64(sp + 328);
                x12 = F32(v9 + a5);
                if ((float)((float)(double)Bits(x11) + x12) > 2.0 || (float)((float)(double)Bits(x11) + x12) == 2.0)
                {
                    v49 = v9 + a6;
                    WF32(v49, (float)(F32(v49) + 3.0));
                }
            }
        }
        if ((v43 & 4096) != 0)
        {
            v50 = v9 + a6;
            WF32(v50, (float)(F32(v50) + 3.0));
        }
        if ((v43 & 8192) != 0)
        {
            if (I32(v7) <= 3)
            {
                v51 = v9 + a6;
                WF32(v51, (float)(F32(v51) + 7.0));
                WF32(v6, (float)(F32(v6) + 2.5));
            }
        }
        if ((v43 & 0x8000) != 0)
        {
            if (I32(v7) == 1)
            {
                v108 = I32(a7 + 292);
                if (v108 <= 0) goto L_DE740;
                v109 = v8 >> 31;
                n5 = v108;
                v110 = MulHi(v8, I32(sp + 268));
                v111 = a7 + 212;
                v112 = 0;
                v113 = 192;
                v114 = a7;
                goto L_DE6B4;
            }
        }
        L_DDF18:;
        if ((v43 & 16384) != 0)
        {
            if (I32(v7) == 1) goto L_DE55C;
        }
        L_DDF30:;
        if ((v43 & 0x10000) == 0) goto L_DE0C0;
        if (I32(a7 + 296) > 2)
        {
            if (U8(a7 + 188) == 0) goto L_DE0C0;
        }
        if (v8 <= 26) goto L_DE4EC;
        v52 = I32(v7);
        if (v52 > 3) goto L_DE4EC;
        W64(sp + 328, (long)v52);
        x13 = F64(sp + 328);
        x14 = F32(v9 + a5);
        if (!((float)((float)(double)Bits(x13) + x14) > 2.0) && !((float)((float)(double)Bits(x13) + x14) == 2.0)) goto L_DE4EC;
        L_DDF98:;
        v53 = a6 + v9;
        WF32(v53, (float)(F32(v53) + 7.0));
        L_DDFAC:;
        v54 = I32(a7);
        W32(a8, I32(a8) | 0x10000);
        if (v54 > 0)
        {
            v55 = 0;
            v56 = 0;
            do
            {
                v57 = a7 + v56;
                v56 = v56 + 12;
                v58 = I32(v57 + 4);
                if (v58 != 255)
                {
                    if (v58 <= 26)
                    {
                        v59 = v58 / 9;
                        if (v58 != v59 * 9)
                        {
                            v60 = I32(v57 + 12);
                            v61 = v55;
                            v62 = v60 / 9;
                            if (v60 - v62 * 9 != 8)
                            {
                                ai_flush_bonus(a7, v61);
                                v54 = I32(a7);
                            }
                        }
                    }
                }
                v55 = v55 + 1;
            } while (v54 > v55);
        }
        v63 = I32(a7 + 576);
        if (v63 != 255)
        {
            if (v63 <= 26)
            {
                v64 = (MulHi(v63, I32(sp + 268)) >> 1) - (v63 >> 31);
                v65 = v63 - v64 * 9;
                if (v65 != 0)
                {
                    if (v65 != 8)
                    {
                        W32(a7 + 576, 255);
                        v66 = a7 + v63 * 4 + 48;
                        W32(v66 + 4, I32(v66 + 4) + 2);
                    }
                }
            }
        }
        L_DE0C0:;
        v67 = I32(v11);
        if ((v67 & 0x60000) != 0)
        {
            v68 = I32(v7);
            if (v68 <= 3)
            {
                W64(sp + 328, (long)v68);
                x15 = F64(sp + 328);
                x16 = F32(v9 + a5);
                if ((float)((float)(double)Bits(x15) + x16) > 2.0 || (float)((float)(double)Bits(x15) + x16) == 2.0)
                {
                    if ((v67 & 0x20000) == 0)
                    {
                        v121 = v9 + a6;
                        WF32(v121, (float)(F32(v121) + 2.0));
                        goto L_DE130;
                    }
                    v69 = v9 + a6;
                    WF32(v69, (float)(F32(v69) + 7.0));
                }
            }
        }
        L_DE130:;
        if ((v67 & 0x100000) != 0)
        {
            if (I32(a7 + 296) > 2)
            {
                if (U8(a7 + 188) == 0) goto L_DE2A4;
            }
            if (v8 > 26)
            {
                v70 = I32(v7);
                if (v70 <= 3)
                {
                    W64(sp + 328, (long)v70);
                }
            }
            v71 = a6 + v9;
            n2 = 27;
            v72 = 0;
            v73 = a9;
            W32(a8, I32(a8) | 0x100000);
            WF32(v71, (float)(F32(v71) + 9.0));
            goto L_DE1AC;
        L_DE1A4:;
            v72 = v72 + 1;
            n2 = n2 - 1;
            if (n2 == 0) goto L_DE2A4;
        L_DE1AC:;
            v74 = v73;
            v73 = v73 + 4;
            if ((I32(v74) & 0x100000) == 0) goto L_DE1A4;
            v75 = I32(a7);
            if (v75 > 0)
            {
                v76 = v72 >> 31;
                v77 = 0;
                v78 = 0;
                v79 = MulHi(v72, I32(sp + 268));
                do
                {
                    v80 = v78 + a7;
                    v78 = v78 + 12;
                    v81 = I32(v80 + 4);
                    if (v81 <= 26)
                    {
                        v82 = v77;
                        if (v81 / 9 != (v79 >> 1) - v76)
                        {
                            ai_flush_bonus(a7, v82);
                            v75 = I32(a7);
                        }
                    }
                    v77 = v77 + 1;
                } while (v75 > v77);
            }
            v83 = I32(a7 + 576);
            if (v83 != 255)
            {
                if (v83 <= 26)
                {
                    v84 = I32(sp + 268);
                    if ((MulHi(v83, v84) >> 1) - (v83 >> 31) != (MulHi(v72, v84) >> 1) - (v72 >> 31))
                    {
                        W32(a7 + 576, 255);
                        v85 = a7 + v83 * 4 + 48;
                        W32(v85 + 4, I32(v85 + 4) + 2);
                    }
                }
            }
        }
        L_DE2A4:;
        v86 = I32(v9 + (int)I64(sp + 320));
        if ((v86 & 4) != 0)
        {
            if (I32(v7) <= 3)
            {
                v87 = v9 + a6;
                WF32(v87, (float)(F32(v87) + 5.0));
            }
        }
        if ((v86 & 8) != 0)
        {
            v88 = (MulHi(v8, I32(sp + 268)) >> 1) - (v8 >> 31);
            v89 = v8 - v88 * 9;
            if (v89 == 0) goto L_DE538;
            if (v89 == 8) goto L_DE538;
            if (I32(v7) == 1) goto L_DE544;
        }
        L_DE328:;
        if ((v86 & 16) != 0)
        {
            if (I32(v7) <= 3)
            {
                v90 = v9 + a6;
                WF32(v90, (float)(F32(v90) + 9.0));
            }
        }
        if ((v86 & 32) != 0)
        {
            if (I32(v7) <= 3)
            {
                v91 = v9 + a6;
                WF32(v91, (float)(F32(v91) + 9.0));
            }
        }
        if ((v86 & 128) != 0)
        {
            if (I32(v7) <= 3)
            {
                v92 = v9 + a6;
                WF32(v92, (float)(F32(v92) + 9.0));
            }
        }
        if (I32(v11) != 0)
        {
            if (F32(v9 + a6) == 1.0)
            {
                W32(v11, 0);
            }
        }
        L_DE3DC:;
        cr1 = Cmp(v8, 33);
        v9 = v9 + 4;
        v7 = v7 + 4;
        v6 = v6 + 4;
        v10 = v10 + 1;
        W32(sp + 260, I32(sp + 260) + 1);
        v8 = v8 + 1;
        if ((cr1 & 2) == 0) goto L_DD93C;
        v93 = 0;
        n3 = 34;
        do
        {
            v94 = v93 + a6;
            v93 = v93 + 4;
            if (F32(v94) == 0.0)
            {
                WF32(v94, 1.0);
            }
            n3 = n3 - 1;
        } while (n3 != 0);
        L_DE438:;
        Leave(592);
        return;
        L_DE4C4:;
        W32(a7 + 576, 255);
        v95 = a7 + v24 * 4 + 48;
        W32(v95 + 4, I32(v95 + 4) + 2);
        goto L_DDAE4;
        L_DE4EC:;
        v96 = (MulHi(v8, I32(sp + 268)) >> 1) - (v8 >> 31);
        v97 = v8 - v96 * 9;
        if (v97 == 0) goto L_DDF98;
        if (v97 == 8) goto L_DDF98;
        v98 = a6 + v9;
        WF32(v98, (float)(F32(v98) + 6.0));
        goto L_DDFAC;
        L_DE538:;
        if (I32(v7) == 4) goto L_DE328;
        L_DE544:;
        v99 = v9 + a6;
        WF32(v99, (float)(F32(v99) + 9.0));
        goto L_DE328;
        L_DE55C:;
        v100 = I32(a7 + 292);
        if (v100 <= 0) goto L_DE620;
        v101 = a7 + 216;
        v102 = 0;
        n4 = v100;
        v103 = 192;
        L_DE57C:;
        if ((I32(I32(v101 - 4) * 4 + a9) & 16384) != 0)
        {
            v104 = I32(v101);
            if ((I32(v104 * 4 + a9) & 16384) != 0)
            {
                v105 = I32(v101 + 4);
                v106 = v103;
                cr2 = Cmp(v8, v104);
                cr3 = Cmp(v8, v105);
                if ((I32(v105 * 4 + a9) & 16384) != 0)
                {
                    if (I32(a7 + v106 + 20) == v8)
                    {
                        v102 = 1;
                        if ((cr2 & 2) == 0) goto L_DE604;
                        goto L_DE63C;
                    }
                    if ((cr2 & 2) != 0) goto L_DE63C;
                L_DE604:;
                    if ((cr3 & 2) != 0) goto L_DE644;
                }
            }
        }
        L_DE608:;
        v103 = v103 + 16;
        v101 = v101 + 16;
        n4 = n4 - 1;
        if (n4 != 0) goto L_DE57C;
        if ((v102 & 0xFF) != 0) goto L_DDF30;
        L_DE620:;
        v107 = v9 + a6;
        WF32(v107, (float)(F32(v107) + 4.0));
        goto L_DDF30;
        L_DE63C:;
        v102 = 1;
        if ((cr3 & 2) == 0) goto L_DE608;
        L_DE644:;
        v102 = 1;
        goto L_DE608;
        L_DE6A4:;
        v114 = v114 + 4;
        v113 = v113 + 16;
        v111 = v111 + 16;
        n5 = n5 - 1;
        if (n5 == 0) goto L_DE734;
        L_DE6B4:;
        v115 = I32(v111);
        if (v115 > 26) goto L_DE6A4;
        if (I32(v114 + 276) != 1) goto L_DE6A4;
        if (v115 / 9 != (v110 >> 1) - v109) goto L_DE6A4;
        v116 = v115 / 3;
        if (v115 != v116 * 3) goto L_DE6A4;
        if (I32(a7 + v113 + 20) == v8)
        {
            v112 = 1;
        }
        if (I32(v111 + 4) == v8)
        {
            v112 = 1;
        }
        if (I32(v111 + 8) != v8) goto L_DE6A4;
        v112 = 1;
        goto L_DE6A4;
        L_DE734:;
        if ((v112 & 0xFF) != 0) goto L_DDF18;
        L_DE740:;
        v117 = v9 + a6;
        WF32(v117, (float)(F32(v117) + 4.0));
        goto L_DDF18;
        L_DE75C:;
        if (v29 == 1)
        {
            v31 = I32((int)I64(sp + 272) + I32(sp + 260) * 4 + 6760);
            goto L_DE764;
        }
        v31 = 0;
        L_DE764:;
        v118 = I32(sp + 264) + v9;
        v31 = v31 + I32(v118 + 6768);
        L_DE778:;
        v31 = v31 + I32(v118 + 6764);
        goto L_DDBA4;
        L_DE788:;
        v119 = (MulHi(v8, I32(sp + 268)) >> 1) - (v8 >> 31);
        v120 = v8 - v119 * 9;
        x17 = ai_keep_values((int)I64(sp + 280), v8, (int)I64(sp + 304), (int)I64(sp + 288), (int)I64(sp + 296));
        if (v120 != 0)
        {
            if (v120 != 8)
            {
                if (v120 == 1) goto L_DE938;
                if (v120 == 7) goto L_DE938;
                x18 = (float)(x17 / 5.0);
                goto L_DE7EC;
            }
        }
        x18 = (float)(x17 / 3.0);
        L_DE7EC:;
        WF32(v6, (float)(x18 + F32(v6)));
        goto L_DDD78;
        L_DE83C:;
        if ((v27 & 16) == 0)
        {
            x4 = 0.0;
            goto L_DE85C;
        }
        W64(sp + 328, (long)v40);
        x4 = (float)((float)((float)(double)I64(sp + 328) / 3.0) * 0.800000011920929);
        L_DE85C:;
        if ((v27 & 32) == 0) goto L_DDCE4;
        W64(sp + 328, (long)v40);
        x19 = (float)((float)((float)(double)I64(sp + 328) / 6.0) * 0.5);
        if (x4 > x19) goto L_DDCE4;
        x4 = x19;
        goto L_DDCE4;
        L_DE938:;
        x18 = (float)(x17 * 0.25);
        goto L_DE7EC;
    }

    public static void ai_wait_value(int g, int a2, int a3, int a4, int a5, int a6)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, n1 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, cr1 = 0, v22 = 0, v23 = 0, v24 = 0, n2 = 0, v25 = 0;
        int v26 = 0, v27 = 0, cr2 = 0, cr3 = 0, v28 = 0, v29 = 0, v30 = 0, cr4 = 0, n3 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, cr5 = 0;
        int v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0, n4 = 0, v40 = 0, v41 = 0, v42 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0;
        int cr6 = 0, v48 = 0, v49 = 0, cr7 = 0, v50 = 0, v51 = 0, n5 = 0, v52 = 0, v53 = 0, v54 = 0;
        int sp = Enter(512);
        ai_plan_clear(sp + 112);
        v1 = I32(a3);
        W32(sp + 428, 2);
        v2 = 0;
        if (v1 > 0)
        {
            v2 = 1;
            W32(sp + 116, 0);
        }
        if (I32(a3 + 32) > 0)
        {
            v2 = v2 + 1;
            W32(sp + 120, 8);
        }
        if (I32(a3 + 36) > 0)
        {
            v2 = v2 + 1;
            W32(sp + 128, 9);
        }
        if (I32(a3 + 68) > 0)
        {
            v2 = v2 + 1;
            W32(sp + 132, 17);
        }
        if (I32(a3 + 72) > 0)
        {
            v2 = v2 + 1;
            W32(sp + 140, 18);
        }
        if (I32(a3 + 104) > 0)
        {
            v2 = v2 + 1;
            W32(sp + 144, 26);
        }
        if (I32(a3 + 108) > 0)
        {
            v2 = v2 + 1;
            W32(sp + 152, 27);
        }
        if (I32(a3 + 112) > 0)
        {
            v2 = v2 + 1;
            W32(sp + 156, 28);
        }
        if (I32(a3 + 116) > 0)
        {
            v2 = v2 + 1;
            W32(sp + 164, 29);
        }
        if (I32(a3 + 120) > 0)
        {
            v2 = v2 + 1;
            W32(sp + 168, 30);
        }
        if (I32(a3 + 124) > 0)
        {
            v2 = v2 + 1;
            W32(sp + 176, 31);
        }
        if (I32(a3 + 128) > 0)
        {
            v2 = v2 + 1;
            W32(sp + 180, 32);
        }
        if (I32(a3 + 132) > 0)
        {
            v2 = v2 + 1;
            W32(sp + 184, 33);
        }
        v3 = 0;
        v4 = 255;
        v5 = 0;
        if (v2 > 11) goto L_DED70;
        L_DEB28:;
        if (I32(sp + 204) == -1) goto L_DEE70;
        L_DEB34:;
        v6 = ai_waits_furiten(g, a2, sp + 212, I32(sp + 208));
        if (v6 == -1) goto L_DEF04;
        if (a6 != 255)
        {
            if (I32(sp + 212) == a6) goto L_DEF04;
        }
        v7 = dealer_seat(g);
        if (a2 == v7)
        {
        }
        v8 = 255;
        v9 = 255;
        if (I32(sp + 428) != 2)
        {
            v10 = I32(sp + 208);
            v8 = 2;
            if (v10 > 0)
            {
                v11 = 0;
                v12 = 0;
                goto L_DEBCC;
            L_DEBB4:;
                v8 = v8 + 2;
                v10 = I32(sp + 208);
            L_DEBBC:;
                v11 = v11 + 1;
                v12 = v12 + 12;
                if (v10 <= v11) goto L_DEC0C;
            L_DEBCC:;
                do
                {
                    v13 = I32(v12 + (sp + 112) + 4);
                    if (v13 == 255) goto L_DEBBC;
                    v14 = ai_is_dora(g, v13);
                    if ((v14 & 0xFF) != 0) goto L_DEBB4;
                    v10 = I32(sp + 208);
                    v11 = v11 + 1;
                    v12 = v12 + 12;
                } while (v10 > v11);
            }
        L_DEC0C:;
            v15 = I32(sp + 424);
            if (v15 != 255)
            {
                v16 = ai_is_dora(g, v15);
                if ((v16 & 0xFF) != 0)
                {
                    v8 = v8 + 2;
                }
            }
            v17 = a6;
            n1 = 13;
            v18 = a2 * 400;
            v19 = g + v18 + 320;
            goto L_DEC5C;
        L_DEC50:;
            v8 = v8 + 1;
        L_DEC54:;
            v19 = v19 + 4;
            n1 = n1 - 1;
            if (n1 == 0) goto L_DEC90;
        L_DEC5C:;
            do
            {
                v20 = v19;
                v21 = I32(v19);
                if (v21 == 255) goto L_DEC54;
                cr1 = Cmp(v21, v17);
                if ((I32(v20 + 3200) & 256) == 0) goto L_DEC54;
                if ((cr1 & 2) == 0) goto L_DEC50;
                v17 = -1;
                v19 = v19 + 4;
                n1 = n1 - 1;
            } while (n1 != 0);
        L_DEC90:;
            v22 = I32(g + v18 + 396);
            if (v22 == 255) goto L_DEF44;
            if ((I32(g + v18 + 3596) & 256) == 0) goto L_DEF44;
            if (v17 == v22) goto L_DEF44;
            v8 = v8 + 1;
            v9 = 25;
        }
        L_DECCC:;
        v23 = ai_points_from_han(v8, v9);
        v24 = I32(sp + 208);
        if (v24 > 0)
        {
            n2 = v24;
            v25 = sp + 264;
            do
            {
                v26 = v25;
                v25 = v25 + 4;
                W32(v26 + 104, v23);
                W32(v26, v8);
                W32(v26 + 52, v9);
                n2 = n2 - 1;
            } while (n2 != 0);
        }
        L_DED0C:;
        memcpy(a4, sp + 112, 320);
        Leave(512);
        return;
        L_DED58:;
        v3 = v3 + 1;
        v4 = v27;
        L_DED60:;
        if ((cr2 & 2) == 0) goto L_DED88;
        L_DED64:;
        cr3 = Cmp(v5, 5);
        v5 = v5 + 1;
        if ((cr3 & 2) != 0) goto L_DEDC4;
        L_DED70:;
        v28 = 0;
        v29 = v5 * 12 + (sp + 112) + 4;
        L_DED88:;
        do
        {
            v30 = v29;
            cr2 = Cmp(v28, 2);
            v29 = v29 + 4;
            v28 = v28 + 1;
            v27 = I32(v30);
            if (v27 == 255) goto L_DED60;
            if (I32(v27 * 4 + a3) == 2) goto L_DED58;
        } while ((cr2 & 2) == 0);
        goto L_DED64;
        L_DEDC4:;
        cr4 = Cmp(v2, 13);
        if (v2 == 13)
        {
            if (v4 == 255) goto L_DEDCC;
            W32(sp + 112, v2);
            W32(sp + 424, v4);
            memcpy(a4, sp + 112, 320);
            goto L_DEF0C;
        }
        L_DEDCC:;
        if (v3 != 255)
        {
            W32(sp + 424, v4);
        }
        W32(sp + 112, v2);
        if ((cr4 & 2) != 0)
        {
            if (I32(sp + 424) != 255) goto L_DEB28;
            v44 = 0;
            W32(sp + 204, 7);
            do
            {
                v45 = 0;
                v46 = v44 * 12 + (sp + 112) + 4;
                do
                {
                    v47 = v46;
                    cr6 = Cmp(v45, 2);
                    v46 = v46 + 4;
                    v45 = v45 + 1;
                    v48 = I32(v47);
                    if (v48 != 255)
                    {
                        v49 = I32(sp + 208);
                        W32(sp + 208, v49 + 1);
                        W32(sp + 112 + v49 * 4 + 100, v48);
                    }
                } while ((cr6 & 2) == 0);
                cr7 = Cmp(v44, 5);
                v44 = v44 + 1;
            } while ((cr7 & 2) == 0);
            goto L_DEB28;
        }
        n3 = 34;
        v31 = 0;
        v32 = a3;
        W32(sp + 204, 1);
        L_DEE00:;
        v33 = v32;
        v34 = v31 >> 31;
        cr5 = Cmp(v31, 26);
        v32 = v32 + 4;
        if (I32(v33) != 0) goto L_DEF50;
        if ((cr5 & 4) == 0)
        {
            v35 = (MulHi(v31, 0x38E38E39) >> 1) - v34;
            v36 = v31 - v35 * 9;
            if (v36 != 0) goto L_DEF4C;
        }
        L_DEE44:;
        v37 = I32(sp + 208);
        v38 = I32(sp + 204);
        W32(sp + 208, v37 + 1);
        W32(sp + 112 + v37 * 4 + 100, v31);
        if (v38 != -1) goto L_DEB34;
        L_DEE70:;
        ai_plan_clear(sp + 112);
        v39 = 0;
        n4 = 34;
        v40 = a3;
        W32(sp + 428, 1);
        do
        {
            v41 = v40;
            v40 = v40 + 4;
            if (I32(v41) > 1)
            {
                v42 = I32(sp + 112);
                v43 = v42 * 12;
                W32(sp + 112, v42 + 1);
                W32(sp + 112 + v43 + 4, v39);
                W32(sp + 112 + v43 + 8, v39);
            }
            v39 = v39 + 1;
            n4 = n4 - 1;
        } while (n4 != 0);
        if (v2 == 7) goto L_DED0C;
        if (I32(sp + 112) == 6)
        {
            v50 = a3;
            v51 = 0;
            n5 = 34;
            goto L_DF028;
        }
        L_DEEF4:;
        if (I32(sp + 204) != -1) goto L_DEB34;
        goto L_DEF0C;
        L_DEF04:;
        W8(a5, 1);
        L_DEF0C:;
        Leave(512);
        return;
        L_DEF44:;
        v9 = 25;
        goto L_DECCC;
        L_DEF4C:;
        if (v36 == 8) goto L_DEE44;
        L_DEF50:;
        v31 = v31 + 1;
        n3 = n3 - 1;
        if (n3 != 0) goto L_DEE00;
        goto L_DEB34;
        L_DF020:;
        v51 = v51 + 1;
        n5 = n5 - 1;
        if (n5 == 0) goto L_DEEF4;
        L_DF028:;
        v52 = v50;
        v50 = v50 + 4;
        v53 = I32(v52);
        if (v53 != 1) goto L_DF020;
        W32(sp + 204, v53);
        v54 = I32(sp + 208);
        W32(sp + 212, v51);
        W32(sp + 208, v54 + 1);
        goto L_DEEF4;
    }

    public static void ai_yaku_tile_weights(int g, int a2, int a3, int a4, int a5)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0, v4 = 0, n2 = 0, v5 = 0, cr1 = 0, v6 = 0, cr2 = 0, v7 = 0, v8 = 0, n3 = 0, v9 = 0;
        int v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, cr3 = 0, v19 = 0, n4 = 0, v20 = 0, v21 = 0;
        int v22 = 0, v23 = 0, v24 = 0, n5 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0, n6 = 0, v31 = 0, v32 = 0, v33 = 0;
        int v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0, cr4 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0;
        int v47 = 0, v48 = 0, v49 = 0, v50 = 0, v51 = 0, cr5 = 0, v52 = 0, v53 = 0, v54 = 0, v55 = 0, v56 = 0, n7 = 0, v57 = 0, v58 = 0;
        int v59 = 0, v60 = 0, v61 = 0, v62 = 0, v63 = 0, v64 = 0, v65 = 0, v66 = 0, v67 = 0, v68 = 0, v69 = 0, v70 = 0, n8 = 0, v71 = 0;
        int v72 = 0, n9 = 0, v73 = 0, v74 = 0, v75 = 0, v76 = 0, v77 = 0, v78 = 0, v79 = 0, v80 = 0, n10 = 0, v81 = 0, v82 = 0, v83 = 0;
        int v84 = 0, v85 = 0, v86 = 0, v87 = 0, v88 = 0, v89 = 0, v90 = 0, v91 = 0, v92 = 0, v93 = 0, v94 = 0, v95 = 0, cr6 = 0, v96 = 0;
        int v97 = 0, v98 = 0, n11 = 0, v99 = 0, v100 = 0, v101 = 0, v102 = 0, v103 = 0, v104 = 0, v105 = 0, v106 = 0, v107 = 0, n12 = 0, v108 = 0;
        int v109 = 0, n13 = 0, v110 = 0, v111 = 0, v112 = 0, v113 = 0, v114 = 0, v115 = 0, v116 = 0, v117 = 0, v118 = 0, v119 = 0, v120 = 0, cr7 = 0;
        int v121 = 0, v122 = 0, v123 = 0, v124 = 0, v125 = 0, v126 = 0, v127 = 0, cr8 = 0, v128 = 0, v129 = 0, v130 = 0, v131 = 0, v132 = 0, v133 = 0;
        int v134 = 0, v135 = 0, cr9 = 0, v136 = 0, v137 = 0, v138 = 0, v139 = 0, v140 = 0, cr10 = 0, v141 = 0, v142 = 0, v143 = 0, v144 = 0, v145 = 0;
        int v146 = 0, v147 = 0, v148 = 0, v149 = 0, v150 = 0, v151 = 0, v152 = 0, v153 = 0, v154 = 0, v155 = 0, v156 = 0, v157 = 0, v158 = 0, v159 = 0;
        int v160 = 0, v161 = 0, v162 = 0, v163 = 0, v164 = 0, v165 = 0, v166 = 0, v167 = 0, v168 = 0, v169 = 0, v170 = 0, v171 = 0, v172 = 0, v173 = 0;
        int v174 = 0, v175 = 0, v176 = 0, v177 = 0, v178 = 0, v179 = 0, v180 = 0, v181 = 0, v182 = 0, v183 = 0, v184 = 0, v185 = 0, v186 = 0, v187 = 0;
        int v188 = 0, v189 = 0, v190 = 0, v191 = 0, v192 = 0, v193 = 0, v194 = 0, v195 = 0, v196 = 0, v197 = 0, v198 = 0, v199 = 0, v200 = 0, v201 = 0;
        int v202 = 0, v203 = 0, v204 = 0;
        double x1 = 0, x2 = 0, x3 = 0, x4 = 0, x5 = 0, x6 = 0, x7 = 0, x8 = 0, x9 = 0, x10 = 0, x11 = 0, x12 = 0, x13 = 0;
        int sp = Enter(1184);
        v1 = 0;
        n1 = 34;
        W32(sp + 872, a2);
        do
        {
            v2 = v1 + g;
            v3 = v1 + (sp + 152);
            v1 = v1 + 4;
            W32(v3, I32(v2 + 6760));
            n1 = n1 - 1;
        } while (n1 != 0);
        v4 = 0;
        n2 = 34;
        v5 = 0;
        W8(sp + 869, 0);
        W8(sp + 868, 0);
        goto L_DF174;
        L_DF160:;
        W8(sp + 869, 1);
        L_DF168:;
        v4 = v4 + 1;
        v5 = v5 + 4;
        n2 = n2 - 1;
        if (n2 == 0) goto L_DF1B8;
        L_DF174:;
        do
        {
            cr1 = Cmp(v4, 30);
            v6 = I32(v5 + (sp + 152));
            W32(v5 + a5, 0);
            if (v6 == 0) goto L_DF168;
            cr2 = Cmp(v4, 26);
            if ((cr1 & 4) != 0) goto L_DF160;
            if ((cr2 & 4) == 0) goto L_DF168;
            v4 = v4 + 1;
            W8(sp + 868, 1);
            v5 = v5 + 4;
            n2 = n2 - 1;
        } while (n2 != 0);
        L_DF1B8:;
        v7 = I32(a4 + 292);
        if (v7 > 0)
        {
            v8 = a4 + 212;
            n3 = v7;
            do
            {
                v9 = I32(v8);
                v10 = sp + 112 + v9 * 4;
                if (v9 != 255)
                {
                    W32(v10 + 40, I32(v10 + 40) + 1);
                    v11 = sp + 112 + I32(v8 + 4) * 4;
                    W32(v11 + 40, I32(v11 + 40) + 1);
                    v12 = sp + 112 + I32(v8 + 8) * 4;
                    W32(v12 + 40, I32(v12 + 40) + 1);
                }
                v8 = v8 + 16;
                n3 = n3 - 1;
            } while (n3 != 0);
        }
        v13 = 0;
        v14 = sp + 528;
        v15 = sp + 440;
        v16 = 0;
        W64(sp + 880, (long)(sp + 424));
        L_DF290:;
        if (I32(sp + 872) != v13)
        {
            v17 = v14;
            v18 = v13;
            melds_parse(g, v13, v16 + (int)I64(sp + 880));
            if (I32(v14) != 0)
            {
                v21 = ai_seat_wind_tile(g, I32(v13 * 4 + g + 7224));
                v22 = ai_round_wind_tile(g);
                if (U8(sp + 869) == 0) goto L_DF478;
                v23 = I32(v17);
                if (v23 <= 0) goto L_DF478;
                v24 = 0;
                n5 = v23;
                v25 = 0;
                v26 = v16 + (int)I64(sp + 880) + 24;
                goto L_DF43C;
            }
        }
        L_DF2CC:;
        cr3 = Cmp(v13, 3);
        v16 = v16 + 108;
        v14 = v14 + 108;
        v15 = v15 + 108;
        v13 = v13 + 1;
        if ((cr3 & 2) == 0) goto L_DF290;
        v19 = 0;
        n4 = 34;
        do
        {
            v20 = v19 + a5;
            v19 = v19 + 4;
            if (F32(v20) == 0.0)
            {
                WF32(v20, 1.0);
            }
            n4 = n4 - 1;
        } while (n4 != 0);
        Leave(1184);
        return;
        L_DF428:;
        if (v27 == 32)
        {
            v25 = v25 + 1;
            v24 = v24 | 2;
            goto L_DF434;
        }
        if (v27 == 33)
        {
            v25 = v25 + 1;
            v24 = v24 | 4;
        }
        L_DF434:;
        v26 = v26 + 16;
        n5 = n5 - 1;
        if (n5 == 0) goto L_DF460;
        L_DF43C:;
        do
        {
            v27 = I32(v26);
            if (v27 != 31) goto L_DF428;
            v25 = v25 + 1;
            v24 = v24 | 1;
            v26 = v26 + 16;
            n5 = n5 - 1;
        } while (n5 != 0);
        L_DF460:;
        if (v25 != 0)
        {
            if (v25 == 2) goto L_E0564;
            if (v25 == 1)
            {
                v177 = 32;
                v178 = 128;
                v179 = 33;
                v180 = 132;
                if ((v24 & 1) == 0)
                {
                    v177 = 31;
                    v178 = 124;
                    v179 = 33;
                    if ((v24 & 2) == 0)
                    {
                        v180 = 128;
                        v179 = 32;
                        if ((v24 & 4) == 0)
                        {
                            v177 = 255;
                            v179 = 255;
                            v178 = 1020;
                            v180 = 1020;
                        }
                    }
                }
                x10 = F32(a3 + v178);
                x11 = F32(a3 + v180);
                v181 = I32(sp + 112 + (v177 & 255) * 4 + 40);
                v182 = I32(sp + 112 + (v179 & 255) * 4 + 40);
                W32(sp + 864, F2I(x10));
                v183 = I32(sp + 864);
                W32(sp + 864, F2I(x11));
                v184 = 4 - (v183 + v181);
                v185 = 4 - (I32(sp + 864) + v182);
                if (v184 > 1)
                {
                    if (v185 > 1) goto L_DF478;
                }
                if (v184 > 2) goto L_DF478;
                if (v185 > 2) goto L_DF478;
                if (x10 == 0.0) goto L_DF478;
                if (x11 == 0.0) goto L_DF478;
                if (v181 > 2)
                {
                    if (v182 > 2) goto L_DF478;
                }
                v186 = v184 + v185;
                if (v186 != 0)
                {
                    if (v186 == 1) goto L_E085C;
                    if (v186 != 2) goto L_DF478;
                    v199 = a5 + v178;
                    v200 = a5 + v180;
                    WF32(v199, (float)(F32(v199) + 1.5));
                    WF32(v200, (float)(F32(v200) + 1.5));
                    goto L_DF478;
                }
                if (v181 <= 0) goto L_E06EC;
                if (v182 <= 0) goto L_E06EC;
                v187 = a5 + v178;
                v188 = a5 + v180;
                WF32(v187, (float)(F32(v187) + 3.0));
                WF32(v188, (float)(F32(v188) + 3.0));
            }
        }
        L_DF478:;
        if (U8(sp + 868) != 0)
        {
            v55 = I32(v17);
            v29 = 0;
            v31 = 0;
            if (v55 <= 0) goto L_DF544;
            v56 = 0;
            n7 = v55;
            v57 = 0;
            v58 = v16 + (int)I64(sp + 880) + 24;
            goto L_DF718;
        }
        v28 = I32(v17);
        v29 = 0;
        if (v28 <= 0) goto L_DF5C4;
        L_DF498:;
        v30 = 0;
        n6 = v28;
        v31 = 0;
        v32 = v16 + (int)I64(sp + 880) + 24;
        v33 = 0;
        goto L_DF50C;
        L_DF4BC:;
        v34 = v35 / 9;
        if (v35 == v34 * 9) goto L_DF528;
        v36 = I32(v37 + 8);
        v38 = v36 / 9;
        if (v36 - v38 * 9 == 8) goto L_DF528;
        v30 = 1;
        v32 = v32 + 16;
        n6 = n6 - 1;
        if (n6 == 0) goto L_DF538;
        L_DF50C:;
        v37 = v32;
        v35 = I32(v32);
        if (v35 <= 26) goto L_DF4BC;
        L_DF528:;
        v31 = 1;
        v33 = 1;
        v32 = v32 + 16;
        n6 = n6 - 1;
        if (n6 != 0) goto L_DF50C;
        L_DF538:;
        v29 = (v30 & 1) - 1 & v33;
        L_DF544:;
        if ((v31 & 0xFF) == 0) goto L_DF5C4;
        v39 = a5 + 108;
        v40 = 27;
        L_DF56C:;
        v41 = v40 * 4;
        v42 = I32(v41 + (sp + 152));
        x1 = F32(v41 + a3);
        if (v42 != 0)
        {
            W32(sp + 864, F2I(x1));
            if (4 - (I32(sp + 864) + v42) <= 1) goto L_DFF60;
        }
        L_DF5B4:;
        cr4 = Cmp(v40, 33);
        v39 = v39 + 4;
        v40 = v40 + 1;
        if ((cr4 & 2) == 0) goto L_DF56C;
        L_DF5C4:;
        if ((v29 & 0xFF) == 0) goto L_DF894;
        v43 = 0;
        v44 = 0;
        goto L_DF65C;
        L_DF5DC:;
        v45 = v46 * 4;
        v47 = v45 + a3;
        v48 = sp + 112 + v45;
        L_DF5F4:;
        v49 = I32(v48 + 40);
        W32(sp + 864, F2I(F32(v47)));
        if (I32(sp + 864) + v49 != 0)
        {
            v50 = ai_is_own_discard(g, v18, v43);
            if ((v50 & 0xFF) == 0)
            {
                v51 = v44 + a5;
                WF32(v51, (float)(F32(v51) + 1.2000000476837158));
            }
        }
        L_DF64C:;
        cr5 = Cmp(v43, 26);
        v44 = v44 + 4;
        v43 = v43 + 1;
        if ((cr5 & 2) != 0) goto L_DF894;
        L_DF65C:;
        if (I32(v44 + (sp + 152)) == 0) goto L_DF64C;
        v52 = v43 / 9;
        v46 = v52 * 9;
        v53 = v43 - v46;
        if ((uint)v53 <= 2U) goto L_DF5DC;
        if ((uint)(v53 - 6) > 2U) goto L_DF64C;
        v54 = v46 * 4 + 32;
        v47 = v54 + a3;
        v48 = sp + 112 + v54;
        goto L_DF5F4;
        L_DF6FC:;
        if (v59 == 28)
        {
            v56 = v56 + 1;
            v57 = v57 | 2;
            goto L_DF710;
        }
        if (v59 == 29)
        {
            v56 = v56 + 1;
            v57 = v57 | 4;
            goto L_DF710;
        }
        if (v59 == 30)
        {
            v56 = v56 + 1;
            v57 = v57 | 8;
        }
        L_DF710:;
        v58 = v58 + 16;
        n7 = n7 - 1;
        if (n7 == 0) goto L_DF73C;
        L_DF718:;
        do
        {
            v59 = I32(v58);
            if (v59 != 27) goto L_DF6FC;
            v56 = v56 + 1;
            v57 = v57 | 1;
            v58 = v58 + 16;
            n7 = n7 - 1;
        } while (n7 != 0);
        L_DF73C:;
        if (v56 > 1)
        {
            if (v56 == 3)
            {
                v142 = ~v57;
                v143 = 27;
                v144 = 108;
                if ((v142 & 1) == 0)
                {
                    v143 = 28;
                    v144 = 112;
                    if ((v142 & 2) == 0)
                    {
                        v143 = 29;
                        v144 = 116;
                        if ((v142 & 4) == 0)
                        {
                            v143 = 30;
                            v144 = 120;
                            if ((v142 & 8) == 0)
                            {
                                v143 = 255;
                                v144 = 1020;
                            }
                        }
                    }
                }
                v145 = I32(sp + 112 + (v143 & 255) * 4 + 40);
                W32(sp + 864, F2I(F32(a3 + v144)));
                if (4 - (I32(sp + 864) + v145) > 2) goto L_DF88C;
                v28 = I32(v17);
                WF32(a5 + v144, -999.0);
                goto L_DF498;
            }
            if (v56 == 2)
            {
                v60 = ~v57;
                v61 = 0;
                if ((v60 & 1) != 0)
                {
                    v61 = 1;
                    W32(sp + 112, 27);
                }
                if ((v60 & 2) != 0)
                {
                    v190 = v61 * 4;
                    v61 = v61 + 1;
                    W32(sp + v190 + 112, 28);
                }
                if ((v60 & 4) != 0)
                {
                    v189 = v61 * 4;
                    v61 = v61 + 1;
                    W32(sp + v189 + 112, 29);
                }
                if ((v60 & 8) != 0)
                {
                    W32(sp + v61 * 4 + 112, 30);
                }
                v62 = I32(sp + 112) * 4;
                v63 = I32(sp + 116) * 4;
                x2 = F32(a3 + v62);
                x3 = F32(a3 + v63);
                v64 = I32(sp + 112 + v62 + 40);
                v65 = I32(sp + 112 + v63 + 40);
                W32(sp + 864, F2I(x2));
                v66 = I32(sp + 864);
                W32(sp + 864, F2I(x3));
                v67 = 4 - (v66 + v64);
                v68 = 4 - (I32(sp + 864) + v65);
                if (v67 > 1)
                {
                    if (v68 > 1) goto L_DF88C;
                }
                if (v67 <= 2)
                {
                    if (v68 <= 2)
                    {
                        if (!(x2 == 0.0))
                        {
                            if (!(x3 == 0.0))
                            {
                                if (v64 > 2)
                                {
                                    if (v65 > 2) goto L_DF88C;
                                }
                                v69 = v67 + v68;
                                if (v69 != 0) goto L_E078C;
                                if (v64 <= 0) goto L_E0758;
                                if (v65 <= 0) goto L_E0758;
                                WF32(a5 + v62, (float)(F32(a5 + v62) + 6.0));
                                WF32(a5 + v63, (float)(F32(a5 + v63) + 6.0));
                            }
                        }
                    }
                }
            }
        }
        L_DF88C:;
        v28 = I32(v17);
        goto L_DF498;
        L_DF894:;
        v70 = 0;
        n8 = 34;
        do
        {
            v71 = v70 + (sp + 288);
            v70 = v70 + 4;
            W32(v71, 0);
            n8 = n8 - 1;
        } while (n8 != 0);
        v72 = I32(v17);
        if (v72 > 0)
        {
            n9 = v72;
            v73 = v16 + (int)I64(sp + 880) + 24;
            do
            {
                v74 = v73;
                v73 = v73 + 16;
                v75 = I32(v74);
                v76 = sp + 112 + v75 * 4;
                if (v75 != 255)
                {
                    W32(v76 + 176, I32(v76 + 176) + 1);
                    v77 = sp + 112 + I32(v74 + 4) * 4;
                    W32(v77 + 176, I32(v77 + 176) + 1);
                    v78 = sp + 112 + I32(v74 + 8) * 4;
                    W32(v78 + 176, I32(v78 + 176) + 1);
                }
                n9 = n9 - 1;
            } while (n9 != 0);
        }
        v79 = 0;
        v80 = 0;
        n10 = 7;
        do
        {
            v81 = v80 + (sp + 288);
            if (I32(v81) != 0)
            {
                if (I32(v81 + 4) != 0)
                {
                    v82 = 1;
                    v83 = 1;
                    if (I32(v81 + 8) != 0) goto L_DF990;
                }
            }
            v82 = 0;
            v83 = 0;
        L_DF990:;
            v84 = v80 + (sp + 288);
            v85 = v79 + 9;
            if (I32(v84 + 36) != 0)
            {
                if (I32(v84 + 40) != 0)
                {
                    if (I32(v84 + 44) != 0)
                    {
                        v82 = v82 + 1;
                        v83 = v83 | 2;
                    }
                }
            }
            v86 = v79 + 18;
            if (I32(v84 + 72) != 0)
            {
                if (I32(v84 + 76) != 0)
                {
                    if (I32(v84 + 80) != 0)
                    {
                        v82 = v82 + 1;
                        v83 = v83 | 4;
                    }
                }
            }
            if (v82 == 2) goto L_E005C;
            v79 = v79 + 1;
            v80 = v80 + 4;
            n10 = n10 - 1;
        } while (n10 != 0);
        L_DFA0C:;
        v87 = 0;
        v88 = 0;
        do
        {
            v89 = v87 + (sp + 288);
            v90 = v88;
            if (I32(v89) != 0)
            {
                if (I32(v89 + 4) != 0)
                {
                    v91 = 1;
                    v92 = 1;
                    if (I32(v89 + 8) != 0) goto L_DFA58;
                }
            }
            v91 = 0;
            v92 = 0;
        L_DFA58:;
            v93 = v87 + (sp + 288);
            v94 = v88 + 3;
            if (I32(v93 + 12) != 0)
            {
                if (I32(v93 + 16) != 0)
                {
                    if (I32(v93 + 20) != 0)
                    {
                        v91 = v91 + 1;
                        v92 = v92 | 2;
                    }
                }
            }
            v95 = v88 + 6;
            if (I32(v93 + 24) != 0)
            {
                if (I32(v93 + 28) != 0)
                {
                    if (I32(v93 + 32) != 0)
                    {
                        v91 = v91 + 1;
                        v92 = v92 | 4;
                    }
                }
            }
            if (v91 == 2) goto L_E01F8;
            cr6 = Cmp(v87, 72);
            v88 = v88 + 9;
            v87 = v87 + 36;
        } while ((cr6 & 2) == 0);
        L_DFAD8:;
        v96 = I32(v17);
        v97 = v15;
        if (v96 > 0)
        {
            v98 = I32(v97 + 8);
            n11 = v96;
            v99 = v16 + (int)I64(sp + 880) + 40;
            v100 = 0;
            v101 = 0;
            v102 = 0;
            if (I32(v14 - 76) == v98) goto L_DFB50;
            goto L_DFB8C;
        L_DFB2C:;
            v100 = v100 + 1;
            v102 = 1;
        L_DFB34:;
            v103 = v99;
            n11 = n11 - 1;
            if (n11 == 0)
            {
                if (v100 <= 1) goto L_DFB8C;
                v133 = (v102 & 1) - 1 & v101;
                v134 = 0;
                v135 = 0;
                goto L_DFEA8;
            }
            v99 = v99 + 16;
            v98 = I32(v103);
            if (I32(v103 + 4) != v98) goto L_DFB8C;
        L_DFB50:;
            v104 = v98 >> 31;
            if (v98 > 26) goto L_DFB2C;
            v100 = v100 + 1;
            v101 = 1;
            v105 = (MulHi(v98, 0x38E38E39) >> 1) - v104;
            v106 = v98 - v105 * 9;
            if (v106 == 0) goto L_DFB34;
            if (v106 == 8) goto L_DFB34;
        }
        L_DFB8C:;
        v107 = 0;
        n12 = 34;
        do
        {
            v108 = v107 + (sp + 288);
            v107 = v107 + 4;
            W32(v108, 0);
            n12 = n12 - 1;
        } while (n12 != 0);
        v109 = I32(v17);
        if (v109 > 0)
        {
            n13 = v109;
            v110 = v16 + (int)I64(sp + 880) + 24;
        L_DFBD0:;
            do
            {
                v111 = v110;
                v110 = v110 + 16;
                v112 = I32(v111);
                if (v112 != 255)
                {
                    v113 = I32(v111 + 4);
                    v114 = sp + 112 + v113 * 4;
                    if (v113 == v112)
                    {
                        W32(v114 + 176, I32(v114 + 176) + 2);
                        v125 = sp + 112 + I32(v111 + 8) * 4;
                        W32(v125 + 176, I32(v125 + 176) + 1);
                        n13 = n13 - 1;
                        if (n13 != 0) goto L_DFBD0;
                        goto L_DFC04;
                    }
                }
                n13 = n13 - 1;
            } while (n13 != 0);
        }
        L_DFC04:;
        v115 = 0;
        v116 = 0;
        goto L_DFC58;
        L_DFC18:;
        v117 = v115 + 9;
        v118 = v116 + (sp + 288);
        if (I32(v118 + 36) == 3) goto L_DFC94;
        L_DFC30:;
        v119 = v115 + 18;
        if (I32(v118 + 72) == 3) goto L_DFCAC;
        L_DFC40:;
        if (v120 == 2) goto L_DFCBC;
        L_DFC48:;
        cr7 = Cmp(v115, 8);
        v116 = v116 + 4;
        v115 = v115 + 1;
        if ((cr7 & 2) != 0)
        {
            v126 = I32(v14 - 92) + I32(v97);
            if (v126 <= 1) goto L_DF2CC;
            v127 = 0;
            goto L_DFDA8;
        }
        L_DFC58:;
        v121 = v115;
        v120 = 0;
        if (I32(v116 + (sp + 288)) != 3) goto L_DFC18;
        v120 = 1;
        v118 = v116 + (sp + 288);
        v121 = 255;
        v117 = v115 + 9;
        if (I32(v118 + 36) != 3) goto L_DFC30;
        L_DFC94:;
        v120 = v120 + 1;
        v117 = v121;
        v119 = v115 + 18;
        if (I32(v118 + 72) != 3) goto L_DFC40;
        L_DFCAC:;
        v119 = v117;
        if (v120 + 1 != 2) goto L_DFC48;
        L_DFCBC:;
        v122 = v119 * 4;
        x4 = F32(a3 + v122);
        v123 = I32(sp + 112 + v122 + 40);
        W32(sp + 864, F2I(x4));
        if (4 - (I32(sp + 864) + v123) > 1) goto L_DFC48;
        if (x4 == 0.0) goto L_DFC48;
        v124 = ai_is_own_discard(g, v18, v119);
        if ((v124 & 0xFF) != 0) goto L_DFC48;
        WF32(a5 + v122, (float)(F32(a5 + v122) + 2.5));
        goto L_DFC48;
        L_DFD9C:;
        cr8 = Cmp(v127, 132);
        v127 = v127 + 4;
        if ((cr8 & 2) != 0) goto L_DF2CC;
        L_DFDA8:;
        v128 = v127 + a3;
        v129 = I32(v127 + (sp + 152));
        if (v129 == 0) goto L_DFD9C;
        W32(sp + 864, F2I(F32(v128)));
        if (4 - (v129 + I32(sp + 864)) > 0) goto L_DFD9C;
        v130 = v119;
        if (v129 > 1) goto L_DFD9C;
        v131 = ai_is_own_discard(g, v18, v130);
        if ((v131 & 0xFF) != 0) goto L_DFD9C;
        v132 = v127 + a5;
        if (v126 == 2)
        {
            WF32(v132, (float)(F32(v132) + 2.5));
            goto L_DFD9C;
        }
        WF32(v132, -999.0);
        goto L_DFD9C;
        L_DFE98:;
        cr9 = Cmp(v134, 33);
        v135 = v135 + 4;
        v134 = v134 + 1;
        if ((cr9 & 2) != 0) goto L_DFB8C;
        L_DFEA8:;
        v136 = I32(v135 + (sp + 152));
        if (v136 == 0) goto L_DFE98;
        x5 = F32(v135 + a3);
        W32(sp + 864, F2I(x5));
        if (4 - (v136 + I32(sp + 864)) > 1) goto L_DFE98;
        if (x5 == 0.0) goto L_DFE98;
        if (v134 > 26)
        {
            v158 = ai_is_own_discard(g, v18, v134);
            if ((v158 & 0xFF) != 0) goto L_DFE98;
            goto L_DFF48;
        }
        v137 = v134 / 9;
        v138 = v134 - v137 * 9;
        if (v138 != 0)
        {
            if (v138 != 8) goto L_DFE98;
        }
        v139 = ai_is_own_discard(g, v18, v134);
        if ((v139 & 0xFF) != 0) goto L_DFE98;
        if ((v133 & 0xFF) != 0)
        {
            v176 = v135 + a5;
            WF32(v176, (float)(F32(v176) + 2.5));
            goto L_DFE98;
        }
        L_DFF48:;
        v140 = v135 + a5;
        WF32(v140, (float)(F32(v140) + 1.5));
        goto L_DFE98;
        L_DFF60:;
        if (x1 <= 1.0) goto L_DF5B4;
        if (v40 > 30)
        {
            cr10 = Cmp(v21, v40);
            goto L_DFF84;
        }
        cr10 = Cmp(v21, v40);
        if (v21 != v40)
        {
            if (v22 != v40) goto L_DF5B4;
        }
        L_DFF84:;
        v141 = dealer_seat(g);
        if (v13 == v141) goto L_E0624;
        if ((cr10 & 2) != 0)
        {
            if (v40 != v22) goto L_DFF9C;
            WF32(v39, (float)(F32(v39) + 2.0));
            goto L_DF5B4;
        }
        L_DFF9C:;
        WF32(v39, (float)(F32(v39) + 1.2999999523162842));
        goto L_DF5B4;
        L_E005C:;
        v146 = ~v83;
        if ((v146 & 1) == 0)
        {
            if ((v146 & 2) != 0)
            {
                v79 = v85;
                goto L_E0088;
            }
            if ((v146 & 4) != 0)
            {
                v79 = v86;
            }
        }
        L_E0088:;
        v147 = v79 * 4;
        v148 = v79 + 1;
        v149 = v148 * 4;
        v150 = v79 + 2;
        v151 = v150 * 4;
        v152 = I32(sp + 112 + v149 + 40);
        v153 = I32(sp + 112 + v147 + 40);
        v154 = I32(sp + 112 + v151 + 40);
        W32(sp + 864, F2I(F32(a3 + v147)));
        x6 = F32(a3 + v149);
        x7 = F32(a3 + v151);
        if (4 - (I32(sp + 864) + v153) > 3) goto L_DFA0C;
        W32(sp + 864, F2I(x6));
        if (4 - (I32(sp + 864) + v152) > 3) goto L_DFA0C;
        W32(sp + 864, F2I(x7));
        if (4 - (I32(sp + 864) + v154) > 3) goto L_DFA0C;
        v155 = ai_is_own_discard(g, v18, v79);
        if ((v155 & 0xFF) == 0)
        {
            WF32(a5 + v147, (float)(F32(a5 + v147) + 1.5));
        }
        v156 = ai_is_own_discard(g, v18, v148);
        if ((v156 & 0xFF) == 0)
        {
            WF32(a5 + v149, (float)(F32(a5 + v149) + 1.5));
        }
        v157 = ai_is_own_discard(g, v18, v150);
        if ((v157 & 0xFF) != 0) goto L_DFA0C;
        WF32(a5 + v151, (float)(F32(a5 + v151) + 1.5));
        goto L_DFA0C;
        L_E01F8:;
        v159 = ~v92;
        v160 = v88 + 1;
        v161 = v88 + 2;
        v162 = v160 * 4;
        v163 = v161 * 4;
        v164 = v88 * 4;
        v165 = v162;
        v166 = v163;
        if ((v159 & 1) == 0)
        {
            if ((v159 & 2) == 0)
            {
                if ((v159 & 4) != 0)
                {
                    v160 = v95 + 1;
                    v161 = v95 + 2;
                    v162 = v160 * 4;
                    v163 = v161 * 4;
                    v90 = v95;
                    v164 = v95 * 4;
                    v165 = v162;
                    v166 = v163;
                    goto L_E0250;
                }
                v90 = 0;
                v160 = 1;
                v161 = 2;
                v164 = 0;
                v162 = 4;
                v163 = 8;
                v165 = 4;
                v166 = 8;
                goto L_E0250;
            }
            v160 = v94 + 1;
            v161 = v94 + 2;
            v162 = v160 * 4;
            v163 = v161 * 4;
            v90 = v94;
            v164 = v94 * 4;
            v165 = v162;
            v166 = v163;
        }
        L_E0250:;
        v167 = I32(sp + 112 + v90 * 4 + 40);
        v168 = I32(sp + 112 + v165 + 40);
        v169 = I32(sp + 112 + v166 + 40);
        W32(sp + 864, F2I(F32(a3 + v164)));
        x8 = F32(a3 + v162);
        x9 = F32(a3 + v163);
        if (4 - (I32(sp + 864) + v167) > 3) goto L_DFAD8;
        W32(sp + 864, F2I(x8));
        if (4 - (I32(sp + 864) + v168) > 3) goto L_DFAD8;
        W32(sp + 864, F2I(x9));
        if (4 - (I32(sp + 864) + v169) > 3) goto L_DFAD8;
        v170 = ai_is_own_discard(g, v18, v90);
        if ((v170 & 0xFF) == 0)
        {
            v171 = a5 + v164;
            WF32(v171, (float)(F32(v171) + 1.5));
        }
        v172 = ai_is_own_discard(g, v18, v160);
        if ((v172 & 0xFF) == 0)
        {
            v173 = a5 + v162;
            WF32(v173, (float)(F32(v173) + 1.5));
        }
        v174 = ai_is_own_discard(g, v18, v161);
        if ((v174 & 0xFF) != 0) goto L_DFAD8;
        v175 = a5 + v163;
        WF32(v175, (float)(F32(v175) + 1.5));
        goto L_DFAD8;
        L_E0564:;
        v191 = ~v24;
        v192 = 31;
        v193 = 124;
        if ((v191 & 1) == 0)
        {
            v192 = 32;
            v193 = 128;
            if ((v191 & 2) == 0)
            {
                v192 = 33;
                v193 = 132;
                if ((v191 & 4) == 0)
                {
                    v192 = 255;
                    v193 = 1020;
                }
            }
        }
        v194 = a3 + v193;
        x12 = F32(v194);
        if (x12 == 0.0) goto L_DF478;
        v195 = I32(sp + 112 + (v192 & 255) * 4 + 40);
        W32(sp + 864, F2I(x12));
        if (4 - (I32(sp + 864) + v195) <= 1)
        {
            if (!(x12 > 2.0) && !(x12 == 2.0)) goto L_E05F8;
            WF32(a5 + v193, -999.0);
        }
        L_E05F8:;
        x13 = F32(v194);
        if (!(x13 > 1.0) && !(x13 == 1.0)) goto L_DF478;
        v196 = a5 + v193;
        WF32(v196, (float)(F32(v196) + 3.0));
        goto L_DF478;
        L_E0624:;
        if ((cr10 & 2) != 0)
        {
            if (v40 != v22) goto L_E0628;
            WF32(v39, (float)(F32(v39) + 2.5));
            goto L_DF5B4;
        }
        L_E0628:;
        WF32(v39, (float)(F32(v39) + 1.5));
        goto L_DF5B4;
        L_E06EC:;
        v197 = a5 + v178;
        v198 = a5 + v180;
        WF32(v197, (float)(F32(v197) + 5.0));
        WF32(v198, (float)(F32(v198) + 5.0));
        goto L_DF478;
        L_E0758:;
        v28 = I32(v17);
        WF32(a5 + v62, (float)(F32(a5 + v62) + 7.0));
        WF32(a5 + v63, (float)(F32(a5 + v63) + 7.0));
        goto L_DF498;
        L_E078C:;
        if (v69 == 1) goto L_E0820;
        if (v69 != 2)
        {
            if (v69 != 3) goto L_DF88C;
            if (v67 <= 1)
            {
                WF32(a5 + v62, (float)(F32(a5 + v62) + 2.0));
            }
            if (v68 > 1) goto L_DF88C;
            v28 = I32(v17);
            WF32(a5 + v63, (float)(F32(a5 + v63) + 2.0));
            goto L_DF498;
        }
        if (v67 != 0)
        {
            WF32(a5 + v62, (float)(F32(a5 + v62) + 3.5));
            goto L_E07FC;
        }
        WF32(a5 + v62, (float)(F32(a5 + v62) + 4.0));
        L_E07FC:;
        if (v68 != 0)
        {
            v28 = I32(v17);
            WF32(a5 + v63, (float)(F32(a5 + v63) + 3.5));
            goto L_DF498;
        }
        L_E0804:;
        v28 = I32(v17);
        WF32(a5 + v63, (float)(F32(a5 + v63) + 4.0));
        goto L_DF498;
        L_E0820:;
        if (v67 == 1)
        {
            WF32(a5 + v62, (float)(F32(a5 + v62) + 4.0));
            goto L_E0838;
        }
        WF32(a5 + v62, (float)(F32(a5 + v62) + 6.0));
        L_E0838:;
        if (v68 == 1) goto L_E0804;
        v28 = I32(v17);
        WF32(a5 + v63, (float)(F32(a5 + v63) + 6.0));
        goto L_DF498;
        L_E085C:;
        if (v184 == 1)
        {
            v204 = a5 + v178;
            WF32(v204, (float)(F32(v204) + 1.5));
            goto L_E0874;
        }
        v201 = a5 + v178;
        WF32(v201, (float)(F32(v201) + 2.0));
        L_E0874:;
        if (v185 == 1)
        {
            v203 = a5 + v180;
            WF32(v203, (float)(F32(v203) + 1.5));
            goto L_DF478;
        }
        v202 = a5 + v180;
        WF32(v202, (float)(F32(v202) + 2.0));
        goto L_DF478;
    }

    public static int ai_shape_after_call(int g, int a2, int a3, int a4, int a5, int a6)
    {
        int n1 = 0, v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, cr1 = 0, v10 = 0, v11 = 0, v12 = 0;
        int v13 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0, n2 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, n3 = 0, v23 = 0, v24 = 0;
        int v25 = 0, v26 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0, n4 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, cr2 = 0, v35 = 0, v36 = 0;
        int v37 = 0, v38 = 0, v39 = 0, v40 = 0;
        int sp = Enter(416);
        n1 = 34;
        v1 = 0;
        do
        {
            v2 = v1 + a3;
            v3 = v1 + (sp + 220);
            v1 = v1 + 4;
            W32(v3, I32(v2));
            n1 = n1 - 1;
        } while (n1 != 0);
        v4 = 0;
        v5 = 0;
        v6 = 0;
        v7 = 0;
        L_E0994:;
        while (true)
        {
            v8 = sp + 112 + v7;
            v9 = I32(v8 + 108);
            cr1 = Cmp(v9, 0);
            if (v9 != 0)
            {
                do
                {
                    if (v9 == 2) goto L_E0A44;
                    if (v4 > 26) goto L_E0A30;
                    v10 = v4 / 9;
                    v11 = v4 - v10 * 9;
                    if (v11 > 7) goto L_E0AFC;
                    if ((cr1 & 4) == 0) goto L_E0AFC;
                    v12 = sp + 112 + v4 * 4 + 4;
                    if (I32(v12 + 108) <= 0) goto L_E0AFC;
                    v5 = v5 + 1;
                    W32(v8 + 108, v9 - 1);
                    v8 = sp + 112 + v7;
                    W32(v12 + 108, I32(v12 + 108) - 1);
                    v9 = I32(v8 + 108);
                    cr1 = Cmp(v9, 0);
                } while (v9 != 0);
            }
        L_E0A30:;
            v4 = v4 + 1;
            if (v4 > 33) goto L_E0A58;
        L_E0A3C:;
            v7 = v4 * 4;
            goto L_E0994;
        L_E0A44:;
            v6 = v6 + 1;
            W32(v8 + 108, 0);
            if (v4 <= 33) goto L_E0A3C;
        L_E0A58:;
            v13 = 0;
            if (v6 != 0)
            {
                v6 = v6 - 1;
                v13 = 1;
            }
            v14 = v6 + v5;
            v15 = 4 - a4;
            if (v14 > v15)
            {
                v14 = v15;
            }
            v16 = v15 * 3 - v14 * 2 - v13 + (a4 + v14) - 3;
            melds_parse(g, a2, sp + 112);
            v17 = 0;
            n2 = 34;
            if (U8(sp + 112) == 0) goto L_E0B48;
            W32(a5, v16);
            Leave(416);
            return 0;
        L_E0AFC:;
            if (v11 > 6) goto L_E0A30;
            if ((cr1 & 4) == 0) goto L_E0A30;
            v18 = sp + 112 + v4 * 4 + 8;
            if (I32(v18 + 108) <= 0) goto L_E0A30;
            v5 = v5 + 1;
            W32(sp + 112 + v7 + 108, v9 - 1);
            W32(v18 + 108, I32(v18 + 108) - 1);
        }
        L_E0B48:;
        do
        {
            v19 = g + v17;
            v20 = v17 + (sp + 220);
            v17 = v17 + 4;
            W32(v20, I32(v19 + 6760));
            n2 = n2 - 1;
        } while (n2 != 0);
        v21 = 0;
        v22 = 0;
        n3 = 34;
        v23 = 0;
        goto L_E0B8C;
        L_E0B80:;
        v21 = v21 + 1;
        L_E0B84:;
        v23 = v23 + 4;
        n3 = n3 - 1;
        if (n3 == 0) goto L_E0BB8;
        L_E0B8C:;
        do
        {
            v24 = I32(v23 + (sp + 220));
            if (v24 == 0) goto L_E0B84;
            if (v24 > 1) goto L_E0B80;
            if (v24 != 1) goto L_E0B84;
            v22 = v22 + 1;
            v23 = v23 + 4;
            n3 = n3 - 1;
        } while (n3 != 0);
        L_E0BB8:;
        v25 = 7 - v21;
        v26 = v22;
        v27 = v25 * 2;
        if (v22 > v25)
        {
            v29 = 0;
            v28 = v27 - v25;
            if (v16 <= v28) goto L_E0BDC;
            goto L_E0CD8;
        }
        v28 = v27 - v26;
        v29 = 0;
        if (v16 > v28) goto L_E0CD8;
        L_E0BDC:;
        v30 = 0;
        n4 = 34;
        v31 = 0;
        L_E0BF8:;
        v32 = v31 + (sp + 220);
        v33 = v31 + a6;
        v34 = v30 >> 31;
        cr2 = Cmp(v30, 26);
        v31 = v31 + 4;
        v35 = I32(v32);
        if (v35 == 0) goto L_E0C94;
        if ((cr2 & 4) == 0)
        {
            v36 = (MulHi(v30, 0x38E38E39) >> 1) - v34;
            v37 = v30 - v36 * 9;
            if (v37 != 0)
            {
                if (v37 != 8) goto L_E0CC8;
            }
        }
        v38 = 12;
        if (v35 <= 1)
        {
            v38 = 13;
        }
        L_E0C54:;
        if (v16 > v38)
        {
            v16 = v38;
            v29 = 2;
        }
        L_E0C64:;
        W32(a5, v16);
        return Leave(416, v29);
        L_E0C94:;
        if ((cr2 & 4) == 0)
        {
            v39 = (MulHi(v30, 0x38E38E39) >> 1) - v34;
            v40 = v30 - v39 * 9;
            if (v40 != 0)
            {
                if (v40 != 8) goto L_E0CC8;
            }
        }
        if (F32(v33) == 0.0) goto L_E0C64;
        L_E0CC8:;
        v30 = v30 + 1;
        n4 = n4 - 1;
        if (n4 != 0) goto L_E0BF8;
        v38 = 14;
        goto L_E0C54;
        L_E0CD8:;
        v16 = v28;
        v29 = 1;
        goto L_E0BDC;
    }

    public static int ai_best_shape_after_call(int g, int a2, int a3, int a4, int a5, int a6, int a7)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, n1 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0;
        int v28 = 0, v29 = 0;
        int sp = Enter(208);
        if (a4 == 255)
        {
            v1 = a3;
            goto L_E0D80;
        }
        v1 = a3;
        v2 = a3 + a4 * 4 + 48;
        v3 = I32(v2 + 4);
        if (v3 != 0)
        {
            v4 = 1;
            W32(v2 + 4, v3 - 1);
            goto L_E0D84;
        }
        L_E0D80:;
        v4 = 0;
        L_E0D84:;
        if (a5 != 255)
        {
            v5 = v1 + a5 * 4 + 48;
            v6 = I32(v5 + 4);
            if (v6 != 0)
            {
                v7 = 1;
                W32(v5 + 4, v6 - 1);
                goto L_E0DAC;
            }
        }
        v7 = 0;
        L_E0DAC:;
        if (a6 != 255)
        {
            v8 = v1 + a6 * 4 + 48;
            v9 = I32(v8 + 4);
            if (v9 != 0)
            {
                v10 = 1;
                W32(v8 + 4, v9 - 1);
                goto L_E0DD4;
            }
        }
        v10 = 0;
        L_E0DD4:;
        v11 = 0;
        L_E0DE0:;
        v12 = v11 * 4;
        v13 = I32(v1 + v12 + 52);
        if (v13 != 0)
        {
            if (v11 <= 26) goto L_E0FB4;
            if (v13 == 1) goto L_E1058;
        }
        L_E0E0C:;
        v11 = v11 + 1;
        L_E0E10:;
        if (v11 <= 33) goto L_E0DE0;
        L_E0E18:;
        v14 = a3 + 52;
        v15 = 0;
        v16 = v14;
        n1 = 34;
        goto L_E0E38;
        L_E0E30:;
        v15 = v15 + 1;
        n1 = n1 - 1;
        if (n1 == 0)
        {
            W32(sp + 112, 0);
            goto L_E0F00;
        }
        L_E0E38:;
        v17 = I32(v16);
        v16 = v16 + 4;
        if (v17 == 0) goto L_E0E30;
        W32(sp + 112, 0);
        if (v15 == -1) goto L_E0F00;
        L_E0E58:;
        v18 = I32(a3 + 576);
        v19 = v1 + v15 * 4 + 48;
        W32(v19 + 4, I32(v19 + 4) - 1);
        if (v18 != 255)
        {
            v20 = v1 + v18 * 4 + 48;
            W32(v20 + 4, I32(v20 + 4) + 2);
        }
        v21 = ai_shape_after_call(g, a2, v14, I32(a3) + I32(a3 + 292) + 1, sp + 112, a7);
        v22 = I32(a3 + 576);
        W32(a3 + 300, v21);
        if (v22 != 255)
        {
            v23 = v1 + v22 * 4 + 48;
            W32(v23 + 4, I32(v23 + 4) - 2);
        }
        W32(v19 + 4, I32(v19 + 4) - 1);
        L_E0F00:;
        if ((v4 & 0xFF) != 0)
        {
            v24 = v1 + a4 * 4 + 48;
            W32(v24 + 4, I32(v24 + 4) + 1);
        }
        if ((v7 & 0xFF) != 0)
        {
            v25 = v1 + a5 * 4 + 48;
            W32(v25 + 4, I32(v25 + 4) + 1);
        }
        if ((v10 & 0xFF) != 0)
        {
            v26 = v1 + a6 * 4 + 48;
            W32(v26 + 4, I32(v26 + 4) + 1);
        }
        return Leave(208, I32(sp + 112));
        L_E0FB4:;
        v27 = v11 / 9;
        v28 = v11 - v27 * 9;
        if (v28 <= 1)
        {
            if (v28 > 0) goto L_E0FF0;
            if (v28 != 0) goto L_E1010;
            if (v13 > 1) goto L_E0E0C;
            goto L_E1010;
        }
        if (I32(v1 + v12 + 44) != 0) goto L_E0E0C;
        L_E0FF0:;
        if (I32(v1 + v12 + 48) != 0) goto L_E0E0C;
        if (v28 > 7) goto L_E1030;
        L_E1010:;
        v29 = v11 + 1;
        if (I32(v1 + v29 * 4 + 52) != 0)
        {
            v11 = v29;
            goto L_E0E10;
        }
        L_E1030:;
        if (v28 <= 6)
        {
            if (I32(v1 + v12 + 60) != 0) goto L_E0E0C;
        }
        if (v11 == -1) goto L_E0E18;
        L_E1058:;
        v15 = v11;
        v14 = a3 + 52;
        W32(sp + 112, 0);
        goto L_E0E58;
    }

    public static void ai_hand_plan(int g, int a2, int a3, long a4, long a5, int a6)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, cr1 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, n2 = 0, v11 = 0;
        int v12 = 0, v13 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, n3 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, n4 = 0, v23 = 0;
        int v24 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0, n5 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0;
        int v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0, v43 = 0, n6 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0;
        int v50 = 0, v51 = 0, v52 = 0, v53 = 0, v54 = 0, v55 = 0, n7 = 0, v56 = 0, v57 = 0, v58 = 0, v59 = 0, v60 = 0, v61 = 0, cr2 = 0;
        int v62 = 0, v63 = 0, v64 = 0, v65 = 0, v66 = 0, v67 = 0, v68 = 0, v69 = 0, v70 = 0, v71 = 0, v72 = 0, v73 = 0, v74 = 0, v75 = 0;
        int v76 = 0, v77 = 0, v78 = 0, v79 = 0, v80 = 0, v81 = 0, v82 = 0, v83 = 0, v84 = 0, v85 = 0, v86 = 0, v87 = 0, v88 = 0, v89 = 0;
        int v90 = 0, v91 = 0, v92 = 0, v93 = 0, v94 = 0, v95 = 0, v96 = 0, v97 = 0, v98 = 0, v99 = 0, v100 = 0, v101 = 0, v102 = 0, v103 = 0;
        int v104 = 0, v105 = 0, v106 = 0, v107 = 0, v108 = 0, v109 = 0, v110 = 0, v111 = 0, v112 = 0, v113 = 0, v114 = 0, v115 = 0, v116 = 0, v117 = 0;
        int v118 = 0, v119 = 0, v120 = 0, v121 = 0, v122 = 0, v123 = 0, n8 = 0, v124 = 0, v125 = 0, v126 = 0, v127 = 0, v128 = 0, v129 = 0, v130 = 0;
        int v131 = 0, v132 = 0, v133 = 0, v134 = 0, cr3 = 0, v135 = 0, v136 = 0, v137 = 0, n9 = 0, v138 = 0, v139 = 0, v140 = 0, v141 = 0, v142 = 0;
        int v143 = 0, v144 = 0, v145 = 0, v146 = 0, v147 = 0, v148 = 0, cr4 = 0, v149 = 0, v150 = 0, v151 = 0, v152 = 0, v153 = 0, v154 = 0, n10 = 0;
        int v155 = 0, v156 = 0, v157 = 0, v158 = 0, v159 = 0, v160 = 0, v161 = 0, cr5 = 0, v162 = 0, v163 = 0, v164 = 0, v165 = 0, v166 = 0, v167 = 0;
        int n11 = 0, v168 = 0, v169 = 0, v170 = 0, v171 = 0, v172 = 0, v173 = 0, v174 = 0, v175 = 0, v176 = 0, v177 = 0, cr6 = 0, v178 = 0, cr7 = 0;
        int cr8 = 0, v179 = 0, v180 = 0, n12 = 0, v181 = 0, v182 = 0, v183 = 0, v184 = 0, v185 = 0, v186 = 0, v187 = 0, v188 = 0, n13 = 0, v189 = 0;
        int v190 = 0, v191 = 0, v192 = 0, v193 = 0, v194 = 0, v195 = 0, v196 = 0, v197 = 0, v198 = 0, cr9 = 0, cr10 = 0, v199 = 0, v200 = 0, n14 = 0;
        int v201 = 0, v202 = 0, v203 = 0, v204 = 0, v205 = 0, v206 = 0, v207 = 0, v208 = 0, v209 = 0, v210 = 0, v211 = 0, v212 = 0, v213 = 0, n15 = 0;
        int cr11 = 0, v214 = 0, v215 = 0, v216 = 0, v217 = 0, v218 = 0, n16 = 0, v219 = 0, v220 = 0, n17 = 0, v221 = 0, v222 = 0, v223 = 0, v224 = 0;
        int v225 = 0, n18 = 0, cr12 = 0, v226 = 0, cr13 = 0, v227 = 0, cr14 = 0, cr15 = 0, v228 = 0, v229 = 0, n19 = 0, v230 = 0, v231 = 0, cr16 = 0;
        int v232 = 0, n20 = 0, v233 = 0, v234 = 0, v235 = 0, v236 = 0, v237 = 0, v238 = 0, v239 = 0, v240 = 0, n21 = 0, v241 = 0, v242 = 0, v243 = 0;
        int v244 = 0, v245 = 0, n22 = 0, v246 = 0, v247 = 0, v248 = 0, v249 = 0, v250 = 0, v251 = 0, v252 = 0, v253 = 0, v254 = 0, v255 = 0, v256 = 0;
        int v257 = 0, v258 = 0, v259 = 0, n23 = 0, v260 = 0, v261 = 0, cr17 = 0, v262 = 0, v263 = 0, v264 = 0, v265 = 0, v266 = 0, v267 = 0, cr18 = 0;
        int v268 = 0, v269 = 0, v270 = 0, v271 = 0, v272 = 0, v273 = 0, n24 = 0, v274 = 0, v275 = 0, v276 = 0, v277 = 0, v278 = 0, v279 = 0, v280 = 0;
        int v281 = 0, v282 = 0, v283 = 0, v284 = 0, v285 = 0, v286 = 0, v287 = 0, v288 = 0, v289 = 0, v290 = 0, v291 = 0, v292 = 0, v293 = 0, v294 = 0;
        int v295 = 0, v296 = 0, v297 = 0, v298 = 0, v299 = 0, n25 = 0, v300 = 0, v301 = 0, n26 = 0, v302 = 0, v303 = 0, v304 = 0, v305 = 0, v306 = 0;
        int v307 = 0, v308 = 0, cr19 = 0, v309 = 0, v310 = 0, v311 = 0, v312 = 0, v313 = 0, v314 = 0, v315 = 0, v316 = 0, v317 = 0, v318 = 0, v319 = 0;
        int sp = Enter(1776);
        W32(sp + 1556, g);
        W64(sp + 1576, a5);
        W64(sp + 1568, a4);
        W32(sp + 1560, a2);
        W32(sp + 1584, a6);
        ai_plan_clear(sp + 1212);
        v1 = 0;
        W32(sp + 1564, (int)I64(sp + 1568));
        n1 = 34;
        do
        {
            v2 = v1 + a3;
            v3 = v1 + (sp + 620);
            v1 = v1 + 4;
            W32(v3, I32(v2));
            n1 = n1 - 1;
        } while (n1 != 0);
        v4 = 0;
        v5 = 0;
        v6 = 1;
        W32(sp + 1536, 0);
        W32(sp + 1544, 0);
        W32(sp + 180, 0);
        L_E11A0:;
        if (v5 <= 33)
        {
            cr1 = Cmp(v6, 0);
            if ((uint)v4 > 4U) goto L_E1530;
            switch (v4 & 7)
            {
                case 0:
                    goto L_E1904;
                case 1:
                    v99 = I32(sp + 1212);
                    v100 = v5 + 1;
                    v101 = sp + 112 + v5 * 4;
                    v102 = v5 + 2;
                    v103 = sp + 112 + v100 * 4;
                    v104 = v99 * 12;
                    W32(v101 + 508, I32(v101 + 508) - 1);
                    v105 = sp + 112 + v102 * 4;
                    W32(v103 + 508, I32(v103 + 508) - 1);
                    v106 = sp + 112 + v6 * 4;
                    v107 = I32(v105 + 508);
                    v6 = v6 + 1;
                    W32(sp + 112 + v104 + 1104, v5);
                    v4 = 0;
                    W32(sp + 112 + v104 + 1108, v100);
                    W32(v105 + 508, v107 - 1);
                    W32(v106 + 28, 1);
                    W32(v106 + 68, v5);
                    W32(sp + 112 + v104 + 1112, v102);
                    W32(sp + 1212, v99 + 1);
                    if (v6 != 0) goto L_E11A0;
                    goto L_E1534;
                case 2:
                    v108 = I32(sp + 1212);
                    v109 = v108 * 12;
                    v110 = sp + 112 + v5 * 4;
                    v111 = I32(v110 + 508);
                    v112 = sp + 112 + v6 * 4;
                    v6 = v6 + 1;
                    W32(sp + 112 + v109 + 1112, v5);
                    v4 = 0;
                    W32(sp + 112 + v109 + 1108, v5);
                    W32(v110 + 508, v111 - 3);
                    W32(v112 + 28, 0);
                    W32(v112 + 68, v5);
                    W32(sp + 112 + v109 + 1104, v5);
                    W32(sp + 1212, v108 + 1);
                    if (v6 != 0) goto L_E11A0;
                    goto L_E1534;
                case 3:
                    goto L_E11E4;
                case 4:
                    goto L_E1498;
            }
            Leave(1776); return;
        }
        L_E11E4:;
        v7 = I32(sp + 1556);
        W64(sp + 1600, (long)I32(sp + 1560));
        memcpy(sp + 892, sp + 1212, 320);
        melds_parse(v7, (int)I64(sp + 1600), sp + 268);
        if (I32(sp + 284) == 0) goto L_E164C;
        v8 = I32(sp + 372);
        if (v8 <= 0) goto L_E164C;
        v9 = I32(sp + 1212);
        v10 = sp + 356;
        n2 = v8;
        v11 = sp + 292;
        v12 = v9 * 12;
        goto L_E1268;
        L_E125C:;
        v10 = v10 + 4;
        v11 = v11 + 16;
        n2 = n2 - 1;
        if (n2 == 0) goto L_E12CC;
        L_E1268:;
        do
        {
            if (I32(v10) != 3) goto L_E125C;
            v13 = v12 + 4;
            v14 = v12 + 8;
            v15 = v12;
            v16 = I32(v11 + 8);
            v9 = v9 + 1;
            v17 = I32(v11 + 4);
            v12 = v12 + 12;
            W32(sp + 112 + v15 + 1104, I32(v11));
            W32(sp + 1212, v9);
            W32(sp + 112 + v13 + 1104, v17);
            v10 = v10 + 4;
            W32(sp + 112 + v14 + 1104, v16);
            v11 = v11 + 16;
            n2 = n2 - 1;
        } while (n2 != 0);
        L_E12CC:;
        if (v9 <= 2) goto L_E1480;
        v18 = 0;
        n3 = 34;
        do
        {
            v19 = v18 + (sp + 620);
            v20 = v18 + (sp + 484);
            v18 = v18 + 4;
            W32(v20, I32(v19));
            n3 = n3 - 1;
        } while (n3 != 0);
        v21 = 0;
        v22 = 0;
        n4 = 34;
        v23 = 0;
        do
        {
            v24 = v23 + (sp + 620);
            v25 = I32(v24);
            if (v25 > 1)
            {
                v26 = v21 * 4;
                v21 = v21 + 1;
                W32(v24, v25 - 2);
                W32(sp + v26 + 112, v22);
            }
            v22 = v22 + 1;
            v23 = v23 + 4;
            n4 = n4 - 1;
        } while (n4 != 0);
        if (v9 == 4)
        {
            if (v21 != 1) goto L_E135C;
            v280 = I32(sp + 1564);
            W32(sp + 1524, I32(sp + 112));
            memcpy(v280, sp + 1212, 320);
            goto L_E1450;
        }
        L_E135C:;
        if (v21 != 0) goto L_E159C;
        if (v9 == 3) goto L_E15AC;
        v27 = I32(sp + 1308);
        v28 = 0;
        n5 = 34;
        v29 = v27 * 4 + 96;
        v30 = sp + 620;
        W32(sp + 1304, 1);
        do
        {
            if (I32(v30) != 0)
            {
                v31 = v29;
                v27 = v27 + 1;
                v29 = v29 + 4;
                W32(sp + 1536, v28);
                W32(sp + 112 + v31 + 1104, v28);
            }
            v28 = v28 + 1;
            v30 = v30 + 4;
            n5 = n5 - 1;
        } while (n5 != 0);
        W32(sp + 1308, v27);
        goto L_E15B0;
        L_E13D0:;
        v32 = v33;
        L_E13D4:;
        v34 = v35 * 4;
        v36 = I32(v32);
        W32(v37 + v34 + 256, I32(v32 + 156));
        v38 = (int)I64(sp + 1568);
        v35 = v35 + 1;
        v39 = I32(v32 + 52);
        v40 = I32(v32 + 104);
        W32(v37 + v34 + 100, v36);
        W32(v37 + v34 + 152, v39);
        W32(v37 + v34 + 204, v40);
        W32(v38 + 96, v35);
        L_E1434:;
        v41 = v41 + 1;
        v33 = v33 + 4;
        if (v42 > v41) goto L_E286C;
        L_E1444:;
        W32((int)I64(sp + 1568) + 92, 6);
        L_E1450:;
        v43 = 0;
        n6 = 34;
        do
        {
            v44 = v43 + (sp + 484);
            v45 = v43 + (sp + 620);
            v43 = v43 + 4;
            W32(v45, I32(v44));
            n6 = n6 - 1;
        } while (n6 != 0);
        v5 = 34;
        L_E1480:;
        v4 = 4;
        memcpy(sp + 1212, sp + 892, 320);
        L_E1498:;
        cr1 = Cmp(v6, 0);
        if (v6 > 0)
        {
            v6 = v6 - 1;
            v46 = sp + 112 + v6 * 4;
            v5 = I32(v46 + 68);
            if (I32(v46 + 28) != 0) goto L_E1858;
            v47 = v5 * 4;
            v48 = I32(sp + 1212) - 1;
            v49 = sp + 112 + v47;
            v50 = v48 * 12;
            v51 = I32(v49 + 508);
            W32(sp + 1212, v48);
            W32(sp + 112 + v50 + 1112, 255);
            W32(v49 + 508, v51 + 3);
            W32(sp + 112 + v50 + 1108, 255);
            cr1 = Cmp(v6, 0);
            W32(sp + 112 + v50 + 1104, 255);
            if (v5 <= 26) goto L_E1A90;
        }
        L_E1530:;
        if ((cr1 & 2) == 0) goto L_E11A0;
        L_E1534:;
        Leave(1776);
        return;
        L_E159C:;
        if (v21 == 1)
        {
            v283 = 0;
            v27 = I32(sp + 1308);
            W32(sp + 1524, I32(sp + 112));
            goto L_E2D80;
        }
        if (v21 == 2)
        {
            v295 = I32(sp + 1308);
            v296 = I32(sp + 112);
            v297 = I32(sp + 116);
            v298 = v295 + 1;
            v27 = v298 + 1;
            W32(sp + 1536, v296);
            W32(sp + 112 + v295 * 4 + 1200, v296);
            W32(sp + 1544, v297);
            W32(sp + 1304, 4);
            W32(sp + 112 + v298 * 4 + 1200, v297);
            W32(sp + 1308, v27);
            goto L_E15B0;
        }
        L_E15AC:;
        v27 = I32(sp + 1308);
        L_E15B0:;
        v52 = (int)I64(sp + 1600);
        W64(sp + 1616, (long)(sp + 1312));
        v53 = ai_waits_furiten(v7, v52, sp + 1312, v27);
        if (v53 != -1)
        {
            if (I32(sp + 1584) == 255) goto L_E1654;
            v54 = I32(sp + 1308);
            if (v54 <= 0) goto L_E1654;
            v55 = I32(v7 + (I32(sp + 1560) * 100 + I32(sp + 1584)) * 4 + 320);
            if (I32(sp + 1312) != v55)
            {
                n7 = v54;
                v56 = sp + 1316;
                do
                {
                    n7 = n7 - 1;
                    if (n7 == 0) goto L_E1654;
                    v57 = v56;
                    v56 = v56 + 4;
                } while (v55 != I32(v57));
            }
        }
        W8((int)I64(sp + 1576), 1);
        goto L_E1534;
        L_E164C:;
        v9 = I32(sp + 1212);
        goto L_E12CC;
        L_E1654:;
        if (I32(sp + 1304) == -1) goto L_E1450;
        v58 = ai_seat_wind_tile(v7, I32(v7 + I32(sp + 1560) * 4 + 7224));
        W32(sp + 1552, v58);
        v59 = ai_round_wind_tile(v7);
        v42 = I32(sp + 1308);
        W32(sp + 1548, v59);
        if (v42 <= 0)
        {
            v60 = I32(sp + 1304);
            goto L_E2838;
        }
        v60 = I32(sp + 1304);
        v61 = (int)I64(sp + 1616);
        W32(sp + 1540, 0);
        goto L_E16F4;
        L_E16B8:;
        if (v60 == 2)
        {
            cr2 = Cmp(v60, 5);
            v278 = I32(sp + 1536);
            v279 = I32(sp + 1544);
            v73 = I32(sp + 1524);
            W32(sp + 260, v63);
            W32(sp + 256, v278);
            W32(sp + 264, v279);
            goto L_E1790;
        }
        cr2 = Cmp(v60, 5);
        if (v60 == 5) goto L_E29A4;
        if (v60 == 3) goto L_E29A4;
        if (v60 == 4)
        {
            v73 = I32(sp + 1312);
            W32(sp + 256, v63);
            W32(sp + 260, v63);
            W32(sp + 264, v63);
            if (v63 != v73) goto L_E1790;
            v73 = I32(sp + 1316);
            goto L_E1790;
        }
        v42 = I32(sp + 1308);
        L_E16DC:;
        v61 = v61 + 4;
        v62 = I32(sp + 1540) + 1;
        W32(sp + 1540, v62);
        if (v42 <= v62) goto L_E2838;
        L_E16F4:;
        W64(sp + 1592, (long)(uint)v61);
        v63 = I32(v61);
        if (v60 == -1) goto L_E16DC;
        melds_parse(v7, (int)I64(sp + 1600), sp + 376);
        v60 = I32(sp + 1304);
        W32(sp + 228, I32(sp + 1224));
        v64 = I32(sp + 1216);
        v65 = I32(sp + 1220);
        v66 = I32(sp + 1228);
        v67 = I32(sp + 1232);
        v68 = I32(sp + 1240);
        v69 = I32(sp + 1244);
        W32(sp + 240, I32(sp + 1236));
        v70 = I32(sp + 1248);
        W32(sp + 220, v64);
        W32(sp + 224, v65);
        W32(sp + 232, v66);
        W32(sp + 236, v67);
        W32(sp + 244, v68);
        W32(sp + 248, v69);
        W32(sp + 252, v70);
        if (v60 != 1) goto L_E16B8;
        cr2 = Cmp(v60, 5);
        v71 = I32(sp + 1256);
        v72 = I32(sp + 1260);
        v73 = I32(sp + 1536);
        W32(sp + 256, I32(sp + 1252));
        W32(sp + 260, v71);
        W32(sp + 264, v72);
        L_E1790:;
        v74 = 1;
        v75 = 1;
        while (true)
        {
            if (v74 > 0)
            {
                do
                {
                    v76 = v74 - 1;
                    v77 = v74 * 12;
                    v78 = v76 * 12;
                    v79 = sp + 112 + v77;
                    v80 = sp + 112 + v78;
                    v81 = I32(v79 + 108);
                    v82 = I32(v80 + 108);
                    if (v82 <= v81) goto L_E1844;
                    v83 = sp + 112 + v78 + 4;
                    v84 = sp + 112 + v77 + 4;
                    v85 = sp + 112 + v78 + 8;
                    v86 = sp + 112 + v77 + 8;
                    W32(v80 + 108, v81);
                    W32(v79 + 108, v82);
                    v87 = I32(v83 + 108);
                    v74 = v76;
                    W32(v83 + 108, I32(v84 + 108));
                    W32(v84 + 108, v87);
                    v88 = I32(v85 + 108);
                    W32(v85 + 108, I32(v86 + 108));
                    W32(v86 + 108, v88);
                } while (v76 > 0);
            }
        L_E1844:;
            v74 = v75 + 1;
            if (v74 > 3) goto L_E1B30;
            v75 = v74;
        }
        L_E1858:;
        v89 = v5 + 1;
        v90 = sp + 112 + v5 * 4;
        v91 = I32(sp + 1212) - 1;
        v92 = sp + 112 + v89 * 4;
        v93 = v91 * 12;
        W32(v90 + 508, I32(v90 + 508) + 1);
        v94 = sp + 112 + v5 * 4 + 8;
        W32(v92 + 508, I32(v92 + 508) + 1);
        v95 = I32(v94 + 508);
        W32(sp + 112 + v93 + 1112, 255);
        v5 = v89;
        W32(sp + 112 + v93 + 1108, 255);
        v4 = 0;
        W32(v94 + 508, v95 + 1);
        W32(sp + 112 + v93 + 1104, 255);
        W32(sp + 1212, v91);
        if (v6 != 0) goto L_E11A0;
        goto L_E1534;
        L_E1904:;
        v96 = v5 * 4;
        v97 = sp + 112 + v96;
        v98 = I32(v97 + 508);
        if (v98 == 0)
        {
            v5 = v5 + 1;
            if (v6 != 0) goto L_E11A0;
            goto L_E1534;
        }
        if (v5 <= 26) goto L_E31F4;
        if (v98 <= 2)
        {
            sequence_possible(sp + 620, v5, 0);
            v318 = v5 + 1;
            goto L_E329C;
        }
        L_E1930:;
        v4 = 2;
        if (v6 != 0) goto L_E11A0;
        goto L_E1534;
        L_E1A90:;
        v113 = sequence_possible(sp + 620, v5, 0);
        v114 = v5 + 1;
        if (v113 <= 2) goto L_E2E9C;
        L_E1AB0:;
        v115 = v5 / 9;
        if (v5 - v115 * 9 > 6) goto L_E2EC0;
        if (I32(sp + 112 + v47 + 508) <= 0) goto L_E2EC0;
        if (I32(sp + 112 + v114 * 4 + 508) <= 0) goto L_E2EC0;
        if (I32(sp + 112 + v47 + 516) <= 0) goto L_E2EC0;
        L_E1B20:;
        v4 = 1;
        if (v6 != 0) goto L_E11A0;
        goto L_E1534;
        L_E1B30:;
        if ((cr2 & 2) != 0)
        {
            v264 = U8(sp + 396);
            v117 = v264;
            if (v264 != 0) goto L_E1B44;
            v127 = I32(sp + 220);
            v128 = I32(sp + 224);
            if (v127 == v128) goto L_E304C;
            v129 = I32(sp + 232);
            v130 = I32(sp + 236);
            if (v129 == v130)
            {
                v131 = I32(sp + 244);
                v126 = 0;
                v132 = I32(sp + 248);
                v133 = I32(sp + 256);
                v134 = I32(sp + 260);
                goto L_E1C40;
            }
            v131 = I32(sp + 244);
            v132 = I32(sp + 248);
            if (v131 == v132)
            {
                v133 = I32(sp + 256);
                v126 = 0;
                v134 = I32(sp + 260);
                goto L_E1C40;
            }
            v133 = I32(sp + 256);
            v134 = I32(sp + 260);
            if (v133 == v134) goto L_E3064;
            if (v73 == I32(sp + 1552)) goto L_E3064;
            if (v73 == I32(sp + 1548)) goto L_E3064;
            if (v73 > 30) goto L_E3064;
            v126 = 1;
            W8(sp + 1520, 1);
            goto L_E1C40;
        }
        v116 = U8(sp + 396);
        v117 = v116;
        if (v116 == 0) goto L_E1C1C;
        L_E1B44:;
        v118 = 0;
        v119 = 0;
        while (true)
        {
            v120 = v118 + 1;
            v121 = v118 * 12;
            v122 = I32(sp + 112 + v121 + 108);
            if (v122 <= 26)
            {
                v120 = v118 + 1;
                if (v120 <= 3)
                {
                    v123 = v120 * 12 + (sp + 220);
                    n8 = 4 - v120;
                    goto L_E1BA8;
                L_E1BA0:;
                    v123 = v123 + 12;
                    n8 = n8 - 1;
                    if (n8 == 0) goto L_E1BFC;
                L_E1BA8:;
                    v124 = v123;
                    v125 = I32(v123);
                    if (v125 > 26) goto L_E1BA0;
                    if (v122 != v125) goto L_E1BA0;
                    if (I32(sp + 112 + v121 + 112) != I32(v124 + 4)) goto L_E1BA0;
                    if (I32(sp + 112 + v121 + 116) != I32(v124 + 8)) goto L_E1BA0;
                    v119 = v119 + 1;
                }
            }
        L_E1BFC:;
            if (v120 > 2) goto L_E1C0C;
            v118 = v120;
        }
        L_E1C0C:;
        if (v119 == 1)
        {
            v126 = 1;
            v127 = I32(sp + 220);
            v128 = I32(sp + 224);
            v129 = I32(sp + 232);
            v130 = I32(sp + 236);
            v131 = I32(sp + 244);
            v132 = I32(sp + 248);
            v133 = I32(sp + 256);
            v134 = I32(sp + 260);
            W8(sp + 1520, v119);
            goto L_E1C40;
        }
        if (v119 == 2)
        {
            v127 = I32(sp + 220);
            v126 = 3;
            v128 = I32(sp + 224);
            v129 = I32(sp + 232);
            v130 = I32(sp + 236);
            v131 = I32(sp + 244);
            v132 = I32(sp + 248);
            v133 = I32(sp + 256);
            v134 = I32(sp + 260);
            W8(sp + 1520, 1);
            goto L_E1C40;
        }
        L_E1C1C:;
        v126 = 0;
        v127 = I32(sp + 220);
        v128 = I32(sp + 224);
        v129 = I32(sp + 232);
        v130 = I32(sp + 236);
        v131 = I32(sp + 244);
        v132 = I32(sp + 248);
        v133 = I32(sp + 256);
        v134 = I32(sp + 260);
        L_E1C40:;
        cr3 = Cmp(v73, 26);
        if (v73 <= 26)
        {
            v135 = v73 / 9;
            v136 = v73 - v135 * 9;
            if (v136 != 0)
            {
                if (v136 != 8)
                {
                    v137 = 0;
                    n9 = 4;
                    do
                    {
                        v138 = v137 + (sp + 220);
                        v139 = I32(v138);
                        if (v139 > 26) goto L_E1D04;
                        v140 = v139 / 9;
                        if (v139 == v140 * 9) goto L_E1D04;
                        v141 = I32(v138 + 8);
                        v142 = v141 / 9;
                        if (v141 - v142 * 9 == 8) goto L_E1D04;
                        v137 = v137 + 12;
                        n9 = n9 - 1;
                    } while (n9 != 0);
                    v126 = v126 + 1;
                    W8(sp + 1520, 1);
                }
            }
        }
        L_E1D04:;
        v143 = 0;
        v144 = 0;
        do
        {
            v145 = I32(sp + 112 + v144 + 108);
            if (v145 <= 26)
            {
                v146 = v145 / 9;
                if (v145 == v146 * 9)
                {
                    if (I32(sp + 112 + v144 + 112) != v145)
                    {
                        v143 = v143 + 1;
                        v144 = v144 + 12;
                        if (v143 > 2) goto L_E1E64;
                        v147 = v144 + (sp + 220);
                        v148 = v143;
                        goto L_E1D90;
                    L_E1D80:;
                        cr4 = Cmp(v148, 2);
                        v147 = v147 + 12;
                        v148 = v148 + 1;
                        if ((cr4 & 2) != 0) goto L_E1E64;
                    L_E1D90:;
                        v149 = v147;
                        v150 = I32(v147);
                        if (v150 > 26) goto L_E1D80;
                        if (v150 - 3 != v145) goto L_E1D80;
                        v151 = v148;
                        if (I32(v149 + 4) == v150) goto L_E1D80;
                        v152 = v151 * 4;
                        v153 = v151 * 16;
                        if (v150 - 6 == v145) goto L_E1E24;
                    L_E1DD0:;
                        do
                        {
                            v154 = v153 - v152 + (sp + 220) + 12;
                            n10 = 4 - v151;
                            if (v151 + 1 > 4)
                            {
                                n10 = 1;
                            }
                            do
                            {
                                v151 = v151 + 1;
                                n10 = n10 - 1;
                                if (n10 == 0) goto L_E1D80;
                                v155 = v154;
                                v154 = v154 + 12;
                                v150 = I32(v155);
                            } while (v150 > 26);
                            v152 = v151 * 4;
                            v153 = v151 * 16;
                        } while (v150 - 6 != v145);
                    L_E1E24:;
                        if (I32(sp + 112 + (v153 - v152) + 112) == v150) goto L_E1DD0;
                        if (v117 == 0)
                        {
                            v126 = v126 + 1;
                            goto L_E1E50;
                        }
                        v126 = v126 + 2;
                    L_E1E50:;
                        W8(sp + 1520, 1);
                        goto L_E1E6C;
                    }
                }
            }
            v143 = v143 + 1;
            v144 = v144 + 12;
        L_E1E64:;
        } while (v143 <= 1);
        L_E1E6C:;
        v156 = 0;
        v157 = 0;
        L_E1E78:;
        v158 = I32(sp + 112 + v157 + 108);
        if (v158 > 26) goto L_E1FC4;
        if (I32(sp + 112 + v157 + 112) == v158) goto L_E1FC4;
        v156 = v156 + 1;
        v157 = v157 + 12;
        if (v156 > 2) goto L_E1FCC;
        v159 = v158 + 18;
        v160 = v157 + (sp + 220);
        v161 = v156;
        goto L_E1ED8;
        L_E1EC8:;
        cr5 = Cmp(v161, 2);
        v160 = v160 + 12;
        v161 = v161 + 1;
        if ((cr5 & 2) != 0) goto L_E1FCC;
        L_E1ED8:;
        v162 = v160;
        v163 = I32(v160);
        if (v163 > 26) goto L_E1EC8;
        if (v158 + 9 != v163) goto L_E1EC8;
        v164 = v161;
        if (I32(v162 + 4) == v163) goto L_E1EC8;
        v165 = v164 * 4;
        v166 = v164 * 16;
        if (v163 == v159) goto L_E1F60;
        L_E1F10:;
        do
        {
            v167 = v166 - v165 + (sp + 220) + 12;
            n11 = 4 - v164;
            if (v164 + 1 > 4)
            {
                n11 = 1;
            }
            do
            {
                v164 = v164 + 1;
                n11 = n11 - 1;
                if (n11 == 0) goto L_E1EC8;
                v168 = v167;
                v167 = v167 + 12;
                v169 = I32(v168);
            } while (v169 > 26);
            v165 = v164 * 4;
            v166 = v164 * 16;
        } while (v169 != v159);
        L_E1F60:;
        if (I32(sp + 112 + (v166 - v165) + 112) == v159) goto L_E1F10;
        if (v117 == 0)
        {
            v126 = v126 + 1;
            goto L_E1F8C;
        }
        v126 = v126 + 2;
        L_E1F8C:;
        W8(sp + 1520, 1);
        if (v127 != v128) goto L_E1FDC;
        L_E1F9C:;
        if (v129 != v130) goto L_E1FDC;
        if (v131 != v132) goto L_E1FDC;
        if (v133 != v134) goto L_E1FDC;
        v126 = v126 + 2;
        W8(sp + 1520, 1);
        goto L_E1FDC;
        L_E1FC4:;
        v156 = v156 + 1;
        v157 = v157 + 12;
        L_E1FCC:;
        if (v156 <= 1) goto L_E1E78;
        if (v127 == v128) goto L_E1F9C;
        L_E1FDC:;
        v170 = 0;
        v171 = 0;
        L_E1FE8:;
        v172 = I32(sp + 112 + v171 + 108);
        if (v172 <= 26)
        {
            if (I32(sp + 112 + v171 + 112) == v172)
            {
                v170 = v170 + 1;
                v171 = v171 + 12;
                if (v170 > 2) goto L_E201C;
                v265 = v172 + 18;
                v266 = v171 + (sp + 220);
                v267 = v170;
                goto L_E2A7C;
            }
        }
        v170 = v170 + 1;
        v171 = v171 + 12;
        L_E201C:;
        if (v170 <= 1) goto L_E1FE8;
        L_E2024:;
        v173 = I32(sp + 388);
        v174 = (v127 == v128 ? 1 : 0) + (v130 == v129 ? 1 : 0) + (v132 == v131 ? 1 : 0) + (v134 == v133 ? 1 : 0) - (v173 + I32(sp + 380));
        if (v174 == 4) goto L_E27BC;
        if (v174 == 3)
        {
            v126 = v126 + 2;
            W8(sp + 1520, 1);
        }
        v175 = v173 + I32(sp + 392);
        if (v175 == 3)
        {
            v126 = v126 + 2;
            W8(sp + 1520, 1);
            goto L_E20C8;
        }
        if (v175 == 4) goto L_E27BC;
        L_E20C8:;
        if (v73 <= 30)
        {
            if ((cr3 & 4) != 0)
            {
                cr6 = Cmp(v129, 30);
                v176 = (Cmp(v127, 30) << 24 & 251658240) * 16;
                cr7 = Cmp(v131, 30);
                cr8 = Cmp(v133, 30);
                goto L_E2118;
            }
            v176 = Cmp(v127, 30) << 0 << 28;
            cr6 = Cmp(v129, 30);
            v276 = v73 / 9;
            cr7 = Cmp(v131, 30);
            cr8 = Cmp(v133, 30);
            v277 = v73 - v276 * 9;
            if (v277 == 0) goto L_E2118;
            v182 = sp + 220;
            if (v277 != 8) goto L_E2220;
            cr6 = Cmp(v129, 30);
            v176 = Cmp(v127, 30) << 0 << 28;
            cr7 = Cmp(v131, 30);
            cr8 = Cmp(v133, 30);
            goto L_E2118;
        }
        v176 = (Cmp(v127, 30) << 24 & 251658240) * 16;
        v177 = 1;
        if (v127 <= 30)
        {
            v177 = 0;
        }
        cr6 = Cmp(v129, 30);
        v178 = v177;
        if (v129 > 30)
        {
            v178 = v178 + 1;
        }
        cr7 = Cmp(v131, 30);
        if (v131 > 30)
        {
            v178 = v178 + 1;
        }
        cr8 = Cmp(v133, 30);
        if (v133 > 30)
        {
            v178 = v178 + 1;
        }
        if (v178 == 2)
        {
            v126 = v126 + 2;
            W8(sp + 1520, 1);
        }
        L_E2118:;
        v179 = 0;
        v180 = 0;
        n12 = 4;
        v181 = 0;
        v182 = sp + 220;
        goto L_E21B0;
        L_E2134:;
        v183 = v184 / 9;
        if (v184 != v183 * 9)
        {
            v185 = I32(v186 + 8);
            v187 = v185 / 9;
            if (v185 - v187 * 9 != 8) goto L_E2220;
        }
        v181 = v181 + 12;
        v179 = v179 + (I32(v186 + 4) == v184 ? 1 : 0);
        n12 = n12 - 1;
        if (n12 == 0) goto L_E21F4;
        L_E21B0:;
        do
        {
            v186 = v181 + v182;
            v184 = I32(v186);
            if (v184 <= 26) goto L_E2134;
            v180 = v180 + 1;
            v181 = v181 + 12;
            v179 = v179 + (I32(v186 + 4) == v184 ? 1 : 0);
            n12 = n12 - 1;
        } while (n12 != 0);
        L_E21F4:;
        if (v180 == 0)
        {
            if ((cr3 & 4) != 0)
            {
                if (v117 == 0) goto L_E2B30;
                v126 = v126 + 3;
                goto L_E2218;
            }
        }
        if (v179 == 4) goto L_E2B30;
        if (v117 != 0) goto L_E2B30;
        v126 = v126 + 1;
        L_E2218:;
        W8(sp + 1520, 1);
        L_E2220:;
        v188 = -1;
        n13 = 4;
        v189 = 0;
        v190 = 0;
        v191 = 0;
        v192 = v182;
        do
        {
            v193 = I32(v191 + v192);
            if (v193 <= 26)
            {
                if (v188 != -1)
                {
                    if (v188 / 9 != v193 / 9) goto L_E2268;
                    v189 = v189 + 1;
                    goto L_E2260;
                }
                v189 = v189 + 1;
                v188 = v193;
                goto L_E2260;
            }
            v189 = v189 + 1;
            v190 = 1;
        L_E2260:;
            v191 = v191 + 12;
            n13 = n13 - 1;
        } while (n13 != 0);
        L_E2268:;
        if (v189 == 4) goto L_E28C4;
        L_E2270:;
        v194 = 0;
        do
        {
            v195 = 0;
            v196 = v194 * 12 + v182;
            do
            {
                v197 = v196;
                v196 = v196 + 4;
                v198 = ai_is_dora(v7, I32(v197));
                cr9 = Cmp(v195, 2);
                v195 = v195 + 1;
                v126 = v126 + (-(v198 & 0xFF) < 0 ? 1 : 0);
            } while ((cr9 & 2) == 0);
            cr10 = Cmp(v194, 3);
            v194 = v194 + 1;
        } while ((cr10 & 2) == 0);
        v199 = ai_is_dora(v7, v73);
        if ((v199 & 0xFF) != 0)
        {
            v126 = v126 + 2;
        }
        v200 = 0;
        n14 = 4;
        do
        {
            v201 = v200 + v192;
            v202 = v200 + (sp + 756);
            v200 = v200 + 12;
            v203 = I32(v201);
            v204 = I32(v201 + 4);
            W32(v202 + 8, I32(v201 + 8));
            W32(v202, v203);
            W32(v202 + 4, v204);
            n14 = n14 - 1;
        } while (n14 != 0);
        v205 = I32(sp + 1560);
        v206 = 0;
        v207 = I32(sp + 1556);
        W32(sp + 804, v73);
        W32(sp + 808, v73);
        v208 = v205 * 400;
        v209 = v207 + v208 + 320;
        L_E2348:;
        do
        {
            v210 = v209;
            v211 = I32(v209);
            if (v211 != 255)
            {
                if ((I32(v210 + 3200) & 256) != 0)
                {
                    v212 = 0;
                    if (I32(sp + 756) == v211) goto L_E293C;
                    v213 = 1;
                    n15 = 13;
                    do
                    {
                        v212 = v213 * 4;
                        if (I32(v212 + (sp + 756)) == v211) goto L_E293C;
                        v213 = v213 + 1;
                        n15 = n15 - 1;
                    } while (n15 != 0);
                }
            }
            cr11 = Cmp(v206, 12);
            v209 = v209 + 4;
            v206 = v206 + 1;
        } while ((cr11 & 2) == 0);
        L_E23B4:;
        v214 = I32(v7 + v208 + 396);
        if (v214 != 255)
        {
            if ((I32(v7 + v208 + 3596) & 256) != 0)
            {
                v215 = sp + 760;
                if (I32(sp + 756) != v214) goto L_E240C;
                goto L_E313C;
            L_E23F8:;
                v216 = v215;
                v215 = v215 + 4;
                if (v214 == I32(v216)) goto L_E313C;
            L_E240C:;
                if (v215 != sp + 812) goto L_E23F8;
            }
        }
        L_E2414:;
        v217 = U8(sp + 1520);
        v218 = 0;
        n16 = 4;
        L_E2424:;
        v219 = I32(v218 + v192);
        if (v219 > 30) goto L_E2930;
        if (I32(sp + 1552) == v219) goto L_E2930;
        if (I32(sp + 1548) == v219) goto L_E2930;
        L_E2450:;
        v218 = v218 + 12;
        n16 = n16 - 1;
        if (n16 != 0) goto L_E2424;
        v220 = 0;
        n17 = 4;
        L_E2464:;
        v221 = I32(v220 + v192);
        if (v221 > 30) goto L_E2924;
        if (I32(sp + 1552) == v221) goto L_E2924;
        if (I32(sp + 1548) == v221) goto L_E2924;
        L_E2490:;
        v220 = v220 + 12;
        n17 = n17 - 1;
        if (n17 != 0) goto L_E2464;
        W8(sp + 1520, v217);
        v222 = 1;
        if (((RotL(v176, 28) >> 24 & 15) & 4) == 0)
        {
            v222 = 0;
        }
        v223 = v222;
        if ((cr6 & 4) != 0)
        {
            v223 = v223 + 1;
        }
        if ((cr7 & 4) != 0)
        {
            v223 = v223 + 1;
        }
        if ((cr8 & 4) != 0)
        {
            v223 = v223 + 1;
        }
        if (v223 == 3) goto L_E27BC;
        v224 = 0;
        v225 = 0;
        n18 = 4;
        do
        {
            if ((uint)(I32(v225 + v192) - 27) <= 3U)
            {
                v224 = v224 + 1;
            }
            v225 = v225 + 12;
            n18 = n18 - 1;
        } while (n18 != 0);
        if (v224 == 4) goto L_E27BC;
        if (v224 == 3) goto L_E27B0;
        L_E251C:;
        cr12 = Cmp(v127, 26);
        v226 = 1;
        if (v127 <= 26)
        {
            v226 = 0;
        }
        cr13 = Cmp(v129, 26);
        v227 = v226;
        if (v129 > 26)
        {
            v227 = v227 + 1;
        }
        cr14 = Cmp(v131, 26);
        if (v131 > 26)
        {
            v227 = v227 + 1;
        }
        cr15 = Cmp(v133, 26);
        if (v133 > 26)
        {
            v227 = v227 + 1;
        }
        v228 = 0;
        v229 = 0;
        if (v227 == 4) goto L_E27BC;
        L_E2564:;
        n19 = 4;
        v230 = v229 * 12 + v182;
        L_E257C:;
        v231 = I32(v230);
        if (v231 == 31) goto L_E291C;
        if (v231 == 19) goto L_E291C;
        if (v231 == 20) goto L_E291C;
        if (v231 == 21) goto L_E291C;
        if (v231 == 23) goto L_E291C;
        v228 = v228 + (v231 == 25 ? 1 : 0);
        L_E25C8:;
        v230 = v230 + 4;
        n19 = n19 - 1;
        if (n19 != 0) goto L_E257C;
        cr16 = Cmp(v229, 3);
        v229 = v229 + 1;
        if ((cr16 & 2) == 0) goto L_E2564;
        if (v228 == 13)
        {
            if (v73 == 31) goto L_E27BC;
            if (v73 == 19) goto L_E27BC;
            if (v73 == 20) goto L_E27BC;
            if (v73 == 21) goto L_E27BC;
            if (v73 == 23) goto L_E27BC;
            if (v73 == 25) goto L_E27BC;
            if ((cr12 & 4) != 0) goto L_E25E8;
            goto L_E2ED4;
        }
        if ((cr12 & 4) == 0) goto L_E2ED4;
        L_E25E8:;
        v232 = 0;
        n20 = 4;
        v233 = 0;
        L_E2600:;
        v234 = v233 + v192;
        v235 = I32(v234);
        if (v235 > 26) goto L_E2648;
        v236 = v235 / 9;
        v237 = v235 - v236 * 9;
        if (v237 == 0) goto L_E2BA8;
        if (v237 == 8) goto L_E2BA8;
        L_E2640:;
        v233 = v233 + 12;
        n20 = n20 - 1;
        if (n20 != 0) goto L_E2600;
        L_E2648:;
        if (v232 == 4)
        {
            v309 = v73 / 9;
            v239 = v73 - v309 * 9;
            if (v239 == 0) goto L_E27BC;
            goto L_E2674;
        }
        v238 = v73 / 9;
        v239 = v73 - v238 * 9;
        L_E2674:;
        if (v239 == 8) goto L_E27BC;
        v240 = 20;
        n21 = 4;
        v241 = 0;
        do
        {
            v242 = v241 + v192;
            v243 = I32(v242 + 4);
            if (v243 == I32(v242))
            {
                if (v243 <= 26)
                {
                    v314 = v243 / 9;
                    v315 = v243 - v314 * 9;
                    if (v315 != 0)
                    {
                        if (v315 != 8)
                        {
                            v240 = v240 + 4;
                            goto L_E26AC;
                        }
                    }
                }
                v240 = v240 + 8;
            }
        L_E26AC:;
            v241 = v241 + 12;
            n21 = n21 - 1;
        } while (n21 != 0);
        v244 = I32(sp + 480);
        if (v244 <= 0) goto L_E2744;
        v245 = sp + 464;
        n22 = v244;
        v246 = 0;
        L_E26D8:;
        v247 = I32(v245);
        if ((uint)v247 <= 1U) goto L_E2738;
        v248 = I32(v246 + v192);
        if (v248 > 26) goto L_E309C;
        v249 = v248 / 9;
        v250 = v248 - v249 * 9;
        if (v250 == 0) goto L_E309C;
        if (v250 == 8) goto L_E309C;
        v232 = v232 + 8;
        L_E272C:;
        if (v247 == 3)
        {
            v232 = v232 * 2;
        }
        v240 = v240 + v232;
        L_E2738:;
        v245 = v245 + 4;
        v246 = v246 + 12;
        n22 = n22 - 1;
        if (n22 != 0) goto L_E26D8;
        L_E2744:;
        if ((uint)(I32(sp + 1304) - 1) <= 2U)
        {
            v240 = v240 + 2;
        }
        v251 = v240 / 10;
        v252 = v251 * 10;
        v253 = (~(Abs(v240 - v252) - 1 >> 31) & 10) + v252;
        if (v126 != 255) goto L_E27CC;
        goto L_E27C4;
        L_E27B0:;
        if ((uint)(v73 - 27) > 3U) goto L_E251C;
        L_E27BC:;
        v126 = 255;
        v253 = 255;
        L_E27C4:;
        W8(sp + 1520, 1);
        L_E27CC:;
        v254 = (int)I64(sp + 1592);
        v61 = v61 + 4;
        W32(v254 + 104, v253);
        W32(v254 + 52, v126);
        dealer_seat(v7);
        v255 = ai_points_from_han(v126, v253);
        v42 = I32(sp + 1308);
        v256 = I32(sp + 1540) + 1;
        v257 = (int)I64(sp + 1592);
        v60 = I32(sp + 1304);
        W32(sp + 1540, v256);
        W32(v257 + 156, v255);
        if (v42 > v256) goto L_E16F4;
        L_E2838:;
        if (v60 == -1) goto L_E1450;
        v258 = (int)I64(sp + 1568);
        v37 = I32(sp + 1564);
        if (I32(v258 + 92) == -1)
        {
            ai_plan_clear(v37);
            memcpy(v37, sp + 1212, 320);
            W32((int)I64(sp + 1568) + 88, I32(sp + 1584));
            goto L_E1450;
        }
        if (v42 <= 0) goto L_E1444;
        v41 = 0;
        v35 = I32(v258 + 96);
        v33 = (int)I64(sp + 1616);
        L_E286C:;
        do
        {
            if (v35 <= 0) goto L_E13D0;
            v32 = v33;
            v259 = I32(sp + 1564) + 104;
            n23 = v35;
            v260 = I32(v33);
            if (I32((int)I64(sp + 1568) + 100) == v260) goto L_E1434;
            do
            {
                n23 = n23 - 1;
                if (n23 == 0) goto L_E13D4;
                v261 = I32(v259);
                v259 = v259 + 4;
            } while (v261 != v260);
            v41 = v41 + 1;
            v33 = v33 + 4;
        } while (v42 > v41);
        goto L_E1444;
        L_E28C4:;
        if (v190 == 0)
        {
            if ((cr3 & 4) != 0) goto L_E2900;
            if (v188 / 9 != v73 / 9) goto L_E2270;
            if (v117 == 0)
            {
                v126 = v126 + 5;
                goto L_E2910;
            }
            v126 = v126 + 6;
            goto L_E2910;
        }
        if ((cr3 & 4) == 0)
        {
            if (v188 / 9 != v73 / 9) goto L_E2270;
        }
        L_E2900:;
        if (v117 == 0)
        {
            v126 = v126 + 2;
            goto L_E2910;
        }
        v126 = v126 + 3;
        L_E2910:;
        W8(sp + 1520, 1);
        goto L_E2270;
        L_E291C:;
        v228 = v228 + 1;
        goto L_E25C8;
        L_E2924:;
        v126 = v126 + 1;
        v217 = 1;
        goto L_E2490;
        L_E2930:;
        v126 = v126 + 1;
        v217 = 1;
        goto L_E2450;
        L_E293C:;
        cr17 = Cmp(v206, 12);
        v126 = v126 + 1;
        v209 = v209 + 4;
        v206 = v206 + 1;
        W32(sp + 112 + v212 + 644, -1);
        if ((cr17 & 2) == 0) goto L_E2348;
        goto L_E23B4;
        L_E29A4:;
        v262 = I32(sp + 1536);
        if (v63 >= v262)
        {
            v281 = I32(sp + 1536);
            v282 = I32(sp + 1544);
            v73 = I32(sp + 1524);
            W32(sp + 264, v63);
            W32(sp + 256, v281);
            W32(sp + 260, v282);
            goto L_E1790;
        }
        v263 = I32(sp + 1544);
        v73 = I32(sp + 1524);
        W32(sp + 256, v63);
        W32(sp + 260, v262);
        W32(sp + 264, v263);
        goto L_E1790;
        L_E2A6C:;
        cr18 = Cmp(v267, 2);
        v266 = v266 + 12;
        v267 = v267 + 1;
        if ((cr18 & 2) != 0) goto L_E201C;
        L_E2A7C:;
        v268 = v266;
        v269 = I32(v266);
        if (v269 > 26) goto L_E2A6C;
        if (v172 + 9 != v269) goto L_E2A6C;
        v270 = v267;
        if (I32(v268 + 4) != v269) goto L_E2A6C;
        v271 = v270 * 4;
        v272 = v270 * 16;
        if (v269 == v265) goto L_E2B04;
        L_E2AB4:;
        do
        {
            v273 = v272 - v271 + (sp + 220) + 12;
            n24 = 4 - v270;
            if (v270 + 1 > 4)
            {
                n24 = 1;
            }
            do
            {
                v270 = v270 + 1;
                n24 = n24 - 1;
                if (n24 == 0) goto L_E2A6C;
                v274 = v273;
                v273 = v273 + 12;
                v275 = I32(v274);
            } while (v275 > 26);
            v271 = v270 * 4;
            v272 = v270 * 16;
        } while (v275 != v265);
        L_E2B04:;
        if (I32(sp + 112 + (v272 - v271) + 112) != v265) goto L_E2AB4;
        v126 = v126 + 2;
        W8(sp + 1520, 1);
        goto L_E2024;
        L_E2B30:;
        v126 = v126 + 2;
        goto L_E2218;
        L_E2BA8:;
        v232 = v232 + (I32(v234 + 4) == v235 ? 1 : 0);
        goto L_E2640;
        L_E2CB0:;
        v284 = v283 / 9;
        v285 = v283 - v284 * 9;
        if (v285 > 7) goto L_E2D98;
        v286 = v283 + 1;
        v287 = v286 * 4;
        if (I32(sp + 112 + v287 + 508) <= 0)
        {
            if (v285 > 6) goto L_E3144;
            v310 = v283 + 2;
            v311 = sp + 112 + v310 * 4;
            if (I32(v311 + 508) <= 0) goto L_E3144;
            v312 = v27 * 4;
            W32(v294 + 508, v292 - 1);
            v313 = I32(v311 + 508);
            v27 = v27 + 1;
            W32(sp + 1536, v283);
            v283 = v286;
            W32(sp + 1544, v310);
            W32(v311 + 508, v313 - 1);
            W32(sp + 1304, 2);
            W32(sp + 112 + v312 + 1200, v286);
            W32(sp + 1308, v27);
            goto L_E2D78;
        }
        if (v285 == 0) goto L_E30A4;
        if (v285 == 7)
        {
            W32(sp + 1304, 3);
            W32(sp + 112 + v27 * 4 + 1200, v283 - 1);
            goto L_E30C4;
        }
        v288 = v27 * 4;
        v289 = v27 + 1;
        v27 = v289 + 1;
        W32(sp + 112 + v288 + 1200, v283 - 1);
        W32(sp + 1304, 5);
        W32(sp + 112 + v289 * 4 + 1200, v283 + 2);
        W32(sp + 1308, v27);
        L_E2D48:;
        v290 = sp + 112 + v287;
        W32(sp + 1536, v283);
        v283 = v286;
        W32(sp + 112 + v291 + 508, v292 - 1);
        v293 = I32(v290 + 508);
        W32(sp + 1544, v286);
        W32(v290 + 508, v293 - 1);
        L_E2D78:;
        if (v283 > 26) goto L_E15B0;
        L_E2D80:;
        v291 = v283 * 4;
        v294 = sp + 112 + v291;
        v292 = I32(v294 + 508);
        if (v292 != 0) goto L_E2CB0;
        L_E2D98:;
        v283 = v283 + 1;
        goto L_E2D78;
        L_E2E9C:;
        if (I32(v49 + 508) > 2) goto L_E1AB0;
        if (I32(sp + 112 + v114 * 4 + 508) > 2) goto L_E1AB0;
        L_E2EC0:;
        v5 = v114;
        v4 = 0;
        if (v6 != 0) goto L_E11A0;
        goto L_E1534;
        L_E2ED4:;
        if ((cr13 & 4) != 0) goto L_E25E8;
        if ((cr14 & 4) != 0) goto L_E25E8;
        if ((cr15 & 4) != 0) goto L_E25E8;
        v299 = 0;
        n25 = 34;
        do
        {
            v300 = v299 + (sp + 756);
            v299 = v299 + 4;
            W32(v300, 0);
            n25 = n25 - 1;
        } while (n25 != 0);
        v301 = 0;
        n26 = 4;
        do
        {
            v302 = v301 + v192;
            v301 = v301 + 12;
            v303 = sp + 112 + I32(v302) * 4;
            v304 = sp + 112 + I32(v302 + 4) * 4;
            v305 = sp + 112 + I32(v302 + 8) * 4;
            W32(v303 + 644, I32(v303 + 644) + 1);
            W32(v304 + 644, I32(v304 + 644) + 1);
            W32(v305 + 644, I32(v305 + 644) + 1);
            n26 = n26 - 1;
        } while (n26 != 0);
        v306 = 0;
        v307 = sp + 112 + v73 * 4;
        W32(v307 + 644, I32(v307 + 644) + 2);
        do
        {
            v308 = v306 + (sp + 756);
            if (I32(v308) > 2)
            {
                if (I32(v308 + 4) > 0)
                {
                    if (I32(v308 + 8) > 0)
                    {
                        if (I32(v308 + 12) > 0)
                        {
                            if (I32(v308 + 16) > 0)
                            {
                                if (I32(v308 + 20) > 0)
                                {
                                    if (I32(v308 + 24) > 0)
                                    {
                                        if (I32(v308 + 28) > 0)
                                        {
                                            if (I32(v308 + 32) > 2) goto L_E27BC;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            cr19 = Cmp(v306, 72);
            v306 = v306 + 36;
        } while ((cr19 & 2) == 0);
        goto L_E25E8;
        L_E304C:;
        v129 = I32(sp + 232);
        v130 = I32(sp + 236);
        v131 = I32(sp + 244);
        v132 = I32(sp + 248);
        v133 = I32(sp + 256);
        v134 = I32(sp + 260);
        L_E3064:;
        v126 = 0;
        goto L_E1C40;
        L_E309C:;
        v232 = v232 + 16;
        goto L_E272C;
        L_E30A4:;
        W32(sp + 1304, 3);
        W32(sp + 112 + v27 * 4 + 1200, v283 + 2);
        L_E30C4:;
        v27 = v27 + 1;
        W32(sp + 1308, v27);
        goto L_E2D48;
        L_E313C:;
        v126 = v126 + 1;
        goto L_E2414;
        L_E3144:;
        v283 = v286;
        goto L_E2D78;
        L_E31F4:;
        v316 = sequence_possible(sp + 620, v5, 0);
        if (v316 > 2)
        {
            v317 = I32(v97 + 508);
            if (v317 > 2) goto L_E1930;
            v318 = v5 + 1;
            goto L_E3238;
        }
        v317 = I32(v97 + 508);
        if (v317 > 2) goto L_E1930;
        v318 = v5 + 1;
        if (I32(sp + 112 + v318 * 4 + 508) <= 2) goto L_E329C;
        L_E3238:;
        v319 = v5 / 9;
        if (v5 - v319 * 9 <= 6)
        {
            if (v317 > 0)
            {
                if (I32(sp + 112 + v318 * 4 + 508) > 0)
                {
                    if (I32(sp + 112 + v96 + 516) > 0) goto L_E1B20;
                }
            }
        }
        L_E329C:;
        v5 = v318;
        if (v6 != 0) goto L_E11A0;
        goto L_E1534;
    }

    public static void ai_open_hand_waits(int g, int a2, int a3)
    {
        int n1 = 0, v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, cr1 = 0, v8 = 0, n2 = 0, v9 = 0, v10 = 0, v11 = 0;
        int v12 = 0, n3 = 0, v13 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, n4 = 0, v21 = 0, v22 = 0;
        int sp = Enter(832);
        n1 = 34;
        v1 = 0;
        do
        {
            v2 = v1 + a2;
            v3 = v1 + g;
            v4 = v1 + (sp + 252);
            v1 = v1 + 4;
            W32(v2, 0);
            W32(v4, I32(v3 + 6760));
            n1 = n1 - 1;
        } while (n1 != 0);
        v5 = a3;
        v6 = g + 7040;
        v7 = 0;
        do
        {
            if (I32(v6) == 1)
            {
                if (I32(v5) != 1) goto L_E3428;
                v11 = v7;
                hand_count_kinds(g, v7, 0);
                ai_plan_clear(sp + 388);
                v12 = 0;
                n3 = 34;
                W8(sp + 112, 0);
                do
                {
                    v13 = g + v12;
                    v14 = v12 + (sp + 116);
                    v12 = v12 + 4;
                    W32(v14, I32(v13 + 6760));
                    n3 = n3 - 1;
                } while (n3 != 0);
                ai_hand_plan(g, v11, sp + 116, (long)(sp + 388), (long)(sp + 112), 255);
                if (U8(sp + 112) != 0) goto L_E3428;
                if (I32(sp + 480) == -1)
                {
                    ai_plan_clear(sp + 388);
                    v20 = 0;
                    n4 = 34;
                    do
                    {
                        v21 = v20 + g;
                        v22 = v20 + (sp + 116);
                        v20 = v20 + 4;
                        W32(v22, I32(v21 + 6760));
                        n4 = n4 - 1;
                    } while (n4 != 0);
                    W8(sp + 112, 0);
                    ai_wait_value(g, v11, sp + 116, sp + 388, sp + 112, 255);
                    if (U8(sp + 112) != 0) goto L_E3428;
                }
                v15 = I32(sp + 484);
                if (v15 <= 0) goto L_E3428;
                v16 = 0;
                v17 = sp + 488;
                do
                {
                    v18 = v17;
                    v16 = v16 + 1;
                    v17 = v17 + 4;
                    v19 = I32(v18);
                    if (v19 != 255)
                    {
                        v15 = I32(sp + 484);
                        W32(v19 * 4 + a2, I32(v19 * 4 + a2) + 1);
                    }
                } while (v15 > v16);
            }
        L_E3428:;
            cr1 = Cmp(v7, 3);
            v5 = v5 + 4;
            v6 = v6 + 48;
            v7 = v7 + 1;
        } while ((cr1 & 2) == 0);
        v8 = 0;
        n2 = 34;
        do
        {
            v9 = v8 + (sp + 252);
            v10 = v8 + g;
            v8 = v8 + 4;
            W32(v10 + 6760, I32(v9));
            n2 = n2 - 1;
        } while (n2 != 0);
        Leave(832);
    }

    public static void ai_shanten(int g, int a2, int a3, int a4, int a5, int a6)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0, n2 = 0, v4 = 0, n3 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0;
        int v12 = 0, v13 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, cr1 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0;
        int v25 = 0, cr2 = 0, cr3 = 0, cr4 = 0, cr5 = 0, v26 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0;
        int v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0, v43 = 0, n4 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0;
        int v48 = 0, cr6 = 0, v49 = 0, v50 = 0, n5 = 0, v51 = 0, v52 = 0, v53 = 0, v54 = 0, v55 = 0, v56 = 0, v57 = 0, v58 = 0, v59 = 0;
        int v60 = 0, v61 = 0, v62 = 0, v63 = 0, v64 = 0, n6 = 0, v65 = 0, v66 = 0, v67 = 0, n7 = 0, v68 = 0, v69 = 0, v70 = 0, v71 = 0;
        int v72 = 0, v73 = 0, v74 = 0, v75 = 0, v76 = 0, v77 = 0, v78 = 0, n8 = 0, v79 = 0, v80 = 0, v81 = 0, v82 = 0, v83 = 0, v84 = 0;
        int v85 = 0, v86 = 0, v87 = 0, v88 = 0, v89 = 0, v90 = 0, v91 = 0, v92 = 0, v93 = 0, v94 = 0, v95 = 0;
        double x1 = 0, x2 = 0, x3 = 0, x4 = 0, x5 = 0, x6 = 0, x7 = 0, x8 = 0, x9 = 0;
        int sp = Enter(1152);
        v1 = 0;
        n1 = 34;
        do
        {
            v2 = a3 + v1;
            v1 = v1 + 4;
            WF32(v2 + 580, 1.0);
            W32(v2 + 52, 0);
            W32(v2 + 304, 0);
            WF32(v2 + 440, 1.0);
            n1 = n1 - 1;
        } while (n1 != 0);
        v3 = 0;
        n2 = 4;
        W32(a3, 0);
        do
        {
            v4 = v3 + a3;
            v3 = v3 + 12;
            W32(v4 + 12, 255);
            W32(v4 + 4, 255);
            W32(v4 + 8, 255);
            n2 = n2 - 1;
        } while (n2 != 0);
        n3 = 34;
        W32(a3 + 296, 13);
        v5 = 0;
        W32(a3 + 576, 255);
        W8(a3 + 188, 0);
        W8(a3 + 208, 1);
        W32(a3 + 300, 0);
        W32(a3 + 196, 0);
        W32(a3 + 200, 0);
        W32(a3 + 292, 0);
        W32(a3 + 192, 0);
        W32(a3 + 204, 0);
        do
        {
            v6 = g + v5;
            v7 = v5 + a3;
            v5 = v5 + 4;
            W32(v7 + 52, I32(v6 + 6760));
            n3 = n3 - 1;
        } while (n3 != 0);
        W64(sp + 968, (long)(sp + 144));
        W32(sp + 912, 0x38E38E39);
        W64(sp + 920, (long)(uint)g);
        W64(sp + 928, (long)a2);
        W64(sp + 936, (long)a5);
        W64(sp + 944, (long)a6);
        v8 = 0;
        W32(sp + 916, a3 + 52);
        W64(sp + 960, (long)(sp + 416));
        W64(sp + 976, (long)(sp + 528));
        ai_unseen_tiles(g, a2, sp + 144, a4);
        L_E37A8:;
        v9 = v8 * 4;
        v10 = a3 + v9 + 48;
        v11 = I32(v10 + 4);
        if (v11 != 0)
        {
            if (v8 <= 26) goto L_E3C3C;
            if (v11 > 2)
            {
                v12 = I32(a3);
                v13 = v12 * 12;
                W32(v10 + 4, v11 - 3);
                W32(a3, v12 + 1);
                W32(a3 + v13 + 4, v8);
                W32(a3 + v13 + 8, v8);
                W32(a3 + v13 + 12, v8);
            }
        }
        L_E3820:;
        v14 = 1;
        L_E3824:;
        v8 = v8 + v14;
        if (v8 <= 33) goto L_E37A8;
        melds_parse((int)I64(sp + 920), (int)I64(sp + 928), a3 + 188);
        v15 = ai_shape_after_call((int)I64(sp + 920), (int)I64(sp + 928), I32(sp + 916), I32(a3) + I32(a3 + 292), a3 + 296, sp + 144);
        v16 = I32(sp + 916);
        v17 = 0;
        v18 = 0;
        v19 = 0;
        W32(a3 + 300, v15);
        goto L_E389C;
        L_E388C:;
        cr1 = Cmp(v18, 33);
        v16 = v16 + 4;
        v18 = v18 + 1;
        if ((cr1 & 2) != 0) goto L_E394C;
        L_E389C:;
        do
        {
            v20 = I32(v16);
            if (v20 <= 1) goto L_E388C;
            if (v20 != 2) goto L_E388C;
            if (I32(a3) <= 2)
            {
                if (v18 > 26) goto L_E388C;
                v21 = -2;
                v22 = v18 / 9;
                v23 = v18 - v22 * 9;
                while (true)
                {
                    do
                    {
                        v24 = v18 + v21;
                        v25 = v23 + v21;
                        v21 = v21 + 1;
                        cr2 = Cmp(v21, 2);
                        cr3 = Cmp(v21, 0);
                        if ((uint)v25 <= 8U)
                        {
                            if (I32(a3 + v24 * 4 + 52) != 0) goto L_E3934;
                        }
                        if ((cr2 & 4) != 0) goto L_E388C;
                    } while ((cr3 & 2) == 0);
                    v21 = 1;
                }
            }
        L_E3934:;
            cr4 = Cmp(v18, 33);
            v19 = v18;
            v17 = v17 + 1;
            v16 = v16 + 4;
            v18 = v18 + 1;
        } while ((cr4 & 2) == 0);
        L_E394C:;
        cr5 = Cmp(v17, 1);
        if (v17 <= 1) goto L_E40D0;
        if (I32(a3) <= 2) goto L_E3BD0;
        v26 = 0;
        v27 = 0;
        v28 = 0;
        goto L_E3988;
        L_E397C:;
        if (v29 > 33) goto L_E3BC4;
        L_E3984:;
        v28 = v29;
        L_E3988:;
        v30 = v28 * 4;
        v29 = v28 + 1;
        v31 = I32(a3 + v30 + 52);
        if (v31 <= 1) goto L_E397C;
        if (v31 != 2) goto L_E397C;
        if (v28 > 26)
        {
            v29 = v28 + 1;
            if (!(F32(sp + v30 + 144) == 0.0)) goto L_E397C;
            goto L_E3BB4;
        }
        if (!(F32(sp + v30 + 144) == 0.0)) goto L_E397C;
        v32 = v28 / 9;
        v33 = v28 - v32 * 9;
        if (v33 <= 1) goto L_E4098;
        v34 = v28 * 4 - 8;
        x1 = F32(sp + v34 + 144);
        W64(sp + 984, (long)I32(a3 + v34 + 52));
        if (!((float)((float)(double)I64(sp + 984) + x1) == 0.0))
        {
            v35 = v28 * 4 - 4;
            x2 = F32(sp + v35 + 144);
            W64(sp + 984, (long)I32(a3 + v35 + 52));
            if (!((float)((float)(double)I64(sp + 984) + x2) == 0.0)) goto L_E4098;
        }
        v36 = 2;
        L_E3A80:;
        v29 = v28 + 1;
        if ((uint)(v33 - 1) <= 6U)
        {
            v37 = v29;
            v38 = v28 * 4 - 4;
            x3 = F32(sp + v38 + 144);
            W64(sp + 984, (long)I32(a3 + v38 + 52));
            if ((float)((float)(double)I64(sp + 984) + x3) == 0.0) goto L_E40A8;
            v39 = v29 * 4;
            x4 = F32(sp + v39 + 144);
            W64(sp + 984, (long)I32(a3 + v39 + 52));
            if ((float)((float)(double)I64(sp + 984) + x4) == 0.0) goto L_E40A8;
        }
        L_E3B1C:;
        if (v33 <= 6)
        {
            v40 = v29 * 4;
            x5 = F32(sp + v40 + 144);
            W64(sp + 984, (long)I32(a3 + v40 + 52));
            if ((float)((float)(double)I64(sp + 984) + x5) == 0.0) goto L_E40A0;
            v41 = v28 * 4 + 8;
            x6 = F32(sp + v41 + 144);
            W64(sp + 984, (long)I32(a3 + v41 + 52));
            if ((float)((float)(double)I64(sp + 984) + x6) == 0.0) goto L_E40A0;
        }
        L_E3BAC:;
        if (v36 != 3) goto L_E397C;
        L_E3BB4:;
        v26 = v26 + 1;
        v27 = v28;
        if (v29 <= 33) goto L_E3984;
        L_E3BC4:;
        v19 = v27;
        if (v26 == 1) goto L_E40D4;
        L_E3BD0:;
        Leave(1152);
        return;
        L_E3C3C:;
        v42 = v8;
        v43 = sequence_possible(I32(sp + 916), v8, 0);
        v14 = v43;
        if (v43 <= 2)
        {
            if (I32(v10 + 4) <= 2)
            {
                if (I32(a3 + v9 + 56) > 2) goto L_E3C6C;
                if (v14 >= 0) goto L_E3824;
                goto L_E3820;
            }
        }
        L_E3C6C:;
        n4 = 34;
        v44 = 0;
        v45 = (MulHi(v8, I32(sp + 912)) >> 1) - (v8 >> 31);
        v46 = v8 - v45 * 9;
        do
        {
            v47 = v44 + (sp + 280);
            v44 = v44 + 4;
            W32(v47, 0);
            n4 = n4 - 1;
        } while (n4 != 0);
        v48 = v8 + v14;
        cr6 = Cmp(v48, v8);
        if (v48 > v8)
        {
            v49 = v9 + a3 + 52;
            v50 = v9 + (sp + 280);
            n5 = v48 - v8;
            do
            {
                v51 = v49;
                v52 = v50;
                v49 = v49 + 4;
                v50 = v50 + 4;
                W32(v52, I32(v51));
                n5 = n5 - 1;
            } while (n5 != 0);
        }
        v53 = (int)I64(sp + 960);
        x7 = 0.0;
        ai_shape_clear(v53);
        ai_split_search((int)I64(sp + 928), v42, v46, v14, sp + 280, (int)I64(sp + 968), v53, (int)I64(sp + 936), (int)I64(sp + 944));
        v54 = (int)I64(sp + 976);
        do
        {
            v55 = v54;
            v54 = v54 + 4;
            x7 = (float)(x7 + F32(v55));
        } while (v54 != sp + 664);
        v56 = I32(sp + 468);
        v57 = v14 + 2;
        v58 = 0;
        v59 = sp + 472;
        if (v56 > 0)
        {
            do
            {
                if (v57 > -2)
                {
                    v60 = v9 - 8;
                    v61 = -2;
                    v62 = v60 + (sp + 280);
                    do
                    {
                        if ((uint)(v61 + v46) <= 8U)
                        {
                            v63 = v60 + (int)I64(sp + 968);
                            x8 = F32(v63);
                            if (!(x8 == 0.0))
                            {
                                v64 = 0;
                                n6 = 34;
                                do
                                {
                                    v65 = v64 + (sp + 280);
                                    v64 = v64 + 4;
                                    W32(v65, 0);
                                    n6 = n6 - 1;
                                } while (n6 != 0);
                                if ((cr6 & 4) != 0)
                                {
                                    v66 = v9 + a3 + 52;
                                    v67 = v9 + (sp + 280);
                                    n7 = v48 - v8;
                                    do
                                    {
                                        v68 = v66;
                                        v69 = v67;
                                        v66 = v66 + 4;
                                        v67 = v67 + 4;
                                        W32(v69, I32(v68));
                                        n7 = n7 - 1;
                                    } while (n7 != 0);
                                }
                                W32(v62, I32(v62) + 1);
                                WF32(v63, (float)(x8 - 1.0));
                                ai_shape_clear(sp + 664);
                                if (v61 < 0)
                                {
                                    v71 = v8 - v61;
                                    v70 = v14;
                                    v94 = (MulHi(v71, I32(sp + 912)) >> 1) - (v71 >> 31);
                                    v72 = v71 - v94 * 9;
                                    goto L_E3E58;
                                }
                                v70 = v14;
                                v71 = v8;
                                v72 = v46;
                                if (v61 >= v14)
                                {
                                    v70 = v61 + v14;
                                    v71 = v8;
                                    v72 = v46;
                                }
                            L_E3E58:;
                                ai_split_search((int)I64(sp + 928), v71, v72, v70, sp + 280, (int)I64(sp + 968), sp + 664, (int)I64(sp + 936), (int)I64(sp + 944));
                                v56 = I32(sp + 468);
                                if (I32(sp + 716) < v56)
                                {
                                    if (I32(sp + 664) < I32(sp + 416)) goto L_E3F00;
                                }
                                v73 = sp + 776;
                                x9 = 0.0;
                                do
                                {
                                    v74 = v73;
                                    v73 = v73 + 4;
                                    x9 = (float)(x9 + F32(v74));
                                } while (v73 != sp + 912);
                                if (x9 > x7)
                                {
                                    v75 = I32(v59);
                                    WF32(a3 + v75 * 4 + 304, (float)(F32(a3 + v75 * 4 + 304) + (float)(x9 - x7)));
                                }
                            L_E3F00:;
                                WF32(v63, (float)(F32(v63) + 1.0));
                            }
                        }
                        v61 = v61 + 1;
                        v60 = v60 + 4;
                        v62 = v62 + 4;
                    } while (v57 != v61);
                }
                v58 = v58 + 1;
                v59 = v59 + 4;
            } while (v56 > v58);
        }
        v76 = I32(sp + 416);
        if (v76 > 0)
        {
            v77 = I32(a3);
            v78 = 0;
            n8 = v76;
            v79 = v77 * 12;
            v80 = (int)I64(sp + 960);
            do
            {
                v81 = v80 + v78;
                v77 = v77 + 1;
                v82 = v79 + 4;
                v83 = v79 + 8;
                v84 = v79;
                v85 = I32(v81 + 4);
                v86 = a3 + v85 * 4 + 48;
                v79 = v79 + 12;
                v78 = v78 + 12;
                W32(v86 + 4, I32(v86 + 4) - 1);
                v87 = I32(v81 + 8);
                v88 = a3 + v87 * 4 + 48;
                W32(v88 + 4, I32(v88 + 4) - 1);
                v89 = I32(v81 + 12);
                W32(a3 + v84 + 4, v85);
                W32(a3 + v82 + 4, v87);
                W32(a3 + v83 + 4, v89);
                W32(a3, v77);
                v90 = a3 + v89 * 4 + 48;
                W32(v90 + 4, I32(v90 + 4) - 1);
                n8 = n8 - 1;
            } while (n8 != 0);
        }
        v91 = a3 + 440;
        v92 = (int)I64(sp + 976);
        do
        {
            v93 = v92;
            v92 = v92 + 4;
            WF32(v91, (float)(F32(v91) + F32(v93)));
            v91 = v91 + 4;
        } while (v92 != sp + 664);
        if (v14 >= 0) goto L_E3824;
        goto L_E3820;
        L_E4098:;
        v36 = 3;
        goto L_E3A80;
        L_E40A0:;
        v36 = v36 - 1;
        goto L_E3BAC;
        L_E40A8:;
        v36 = v36 - 1;
        v29 = v37;
        goto L_E3B1C;
        L_E40D0:;
        if ((cr5 & 2) == 0) goto L_E3BD0;
        L_E40D4:;
        W32(a3 + 576, v19);
        v95 = a3 + v19 * 4 + 48;
        W32(v95 + 4, I32(v95 + 4) - 2);
        goto L_E3BD0;
    }

    public static int ai_react_to_discard(int a1, int g, int a3, int a4)
    {
        int v1 = 0, v2 = 0, v3 = 0, n1 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, n2 = 0, v8 = 0, cr1 = 0, v9 = 0, v10 = 0, v11 = 0;
        int v12 = 0, n3 = 0, v13 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, n4 = 0, v23 = 0;
        int v24 = 0, v25 = 0, cr2 = 0, v26 = 0, v27 = 0, n5 = 0, v28 = 0, v29 = 0, cr3 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0;
        int v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0;
        int v49 = 0, v50 = 0, v51 = 0, v52 = 0, v53 = 0, v54 = 0, v55 = 0, v56 = 0, v57 = 0, v58 = 0, n6 = 0, v59 = 0, v60 = 0, v61 = 0;
        int v62 = 0, v63 = 0, v64 = 0, v65 = 0, v66 = 0, v67 = 0, v68 = 0, n7 = 0, v69 = 0, v70 = 0, n8 = 0, v71 = 0, n9 = 0, v72 = 0;
        int v73 = 0, v74 = 0, v75 = 0, v76 = 0, v77 = 0, n10 = 0, v78 = 0, v79 = 0, v80 = 0, v81 = 0, v82 = 0, n11 = 0, v83 = 0, v84 = 0;
        int v85 = 0, cr4 = 0, cr5 = 0, v86 = 0, v87 = 0, v88 = 0, v89 = 0, v90 = 0, v91 = 0, v92 = 0, v93 = 0, v94 = 0, v95 = 0;
        int sp = Enter(1504);
        v1 = g + 3592;
        v2 = 0;
        do
        {
            v3 = v2 * 400;
            n1 = 100;
            v4 = g + v3 + 320;
            do
            {
                v5 = v4;
                v4 = v4 + 4;
                v6 = I32(v5);
                W32(v5 + 3200, v6);
                W32(v5, v6 & 0xFF);
                n1 = n1 - 1;
            } while (n1 != 0);
            v7 = g + v3 + 480;
            n2 = 24;
            W32(v1 - 3200, I32(v1));
        L_E41C8:;
            do
            {
                v8 = v7;
                v7 = v7 + 4;
                if (I32(v8) == 254)
                {
                    W32(v8, 255);
                    n2 = n2 - 1;
                    if (n2 != 0) goto L_E41C8;
                    goto L_E41E0;
                }
                n2 = n2 - 1;
            } while (n2 != 0);
        L_E41E0:;
            cr1 = Cmp(v2, 7);
            v1 = v1 + 400;
            v2 = v2 + 1;
        } while ((cr1 & 2) == 0);
        v9 = U8(g + 11211);
        if (v9 > 127)
        {
            v9 = v9 - 128;
        }
        W64(sp + 1312, (long)a4);
        hand_count_kinds(g, a4, 0);
        v10 = I32(g + 10860);
        if (v10 <= 0)
        {
            v16 = -1;
            v15 = -1;
            v13 = -1;
            goto L_E4450;
        }
        v11 = g + 10864;
        v12 = 0;
        n3 = v10;
        v13 = -1;
        v14 = -1;
        v15 = -1;
        v16 = -1;
        goto L_E4270;
        L_E4250:;
        if (v17 == 2)
        {
            v13 = v12;
            goto L_E4264;
        }
        if (v17 == 3)
        {
            v16 = v12;
            goto L_E4264;
        }
        if (v17 == 4)
        {
            v15 = v12;
        }
        L_E4264:;
        v12 = v12 + 1;
        v11 = v11 + 4;
        n3 = n3 - 1;
        if (n3 == 0) goto L_E4290;
        L_E4270:;
        do
        {
            v17 = I32(v11);
            if (v17 != 1) goto L_E4250;
            v14 = v12;
            v11 = v11 + 4;
            v12 = v12 + 1;
            n3 = n3 - 1;
        } while (n3 != 0);
        L_E4290:;
        if (v14 == -1) goto L_E4450;
        if (I32(g + a4 * 48 + 7040) != 1)
        {
            v18 = I32(g + 7812);
            if (v18 == 7) goto L_E438C;
            if (v18 == 15)
            {
                if (I32(g + 12048) != 2) goto L_E42D0;
                goto L_E4398;
            }
        }
        L_E42D0:;
        v19 = 1;
        W32(g + 14648, 0);
        W32(g + 10904, v14);
        W32(g + 14640, 6);
        L_E42E8:;
        memcpy(g + 320, g + 3520, 3200);
        return Leave(1504, v19);
        L_E438C:;
        if (I32(g + 12048) != 0) goto L_E42D0;
        L_E4398:;
        v20 = a4 + 1;
        v21 = 0;
        v22 = 0;
        do
        {
            if (v20 > 3)
            {
                v20 = 0;
            }
            if (v20 == a4)
            {
                v20 = -1;
                goto L_E440C;
            }
            n4 = 24;
            v23 = g + v20 * 400 + 480;
            do
            {
                v24 = v23;
                v23 = v23 + 4;
                v25 = I32(v24);
                if (v25 != 255)
                {
                    v22 = v25;
                }
                n4 = n4 - 1;
            } while (n4 != 0);
            if (v22 > 127)
            {
                v22 = v22 - 128;
            }
            if (v22 == v9) goto L_E4414;
            cr2 = Cmp(v21, 3);
            v20 = v20 + 1;
            v21 = v21 + 1;
        } while ((cr2 & 2) == 0);
        L_E440C:;
        if (v20 == a4) goto L_E42D0;
        L_E4414:;
        if (I32(g + 10916) != 0) goto L_E42D0;
        v26 = ai_win_changes_place(g, (int)I64(sp + 1312), v20, I32(g + 11200), I32(g + 11204), 1);
        if ((v26 & 0xFF) != 0) goto L_E42D0;
        L_E4450:;
        v27 = 0;
        W64(sp + 1328, (long)(sp + 316));
        n5 = 34;
        do
        {
            v28 = v27 + g;
            v29 = v27 + (int)I64(sp + 1328);
            v27 = v27 + 4;
            W32(v29, I32(v28 + 6760));
            n5 = n5 - 1;
        } while (n5 != 0);
        W64(sp + 1336, (long)(sp + 452));
        W64(sp + 1344, (long)(sp + 180));
        cr3 = Cmp(v9, 255);
        v30 = ai_seat_wind_tile(g, I32(g + a4 * 4 + 7224));
        v31 = ai_round_wind_tile(g);
        ai_count_own_discards(g, sp + 452);
        ai_shanten(g, (int)I64(sp + 1312), sp + 588, sp + 452, v30, v31);
        ai_unseen_tiles(g, (int)I64(sp + 1312), sp + 180, sp + 452);
        if (v9 == 255)
        {
            WF32(sp + 1200, (float)(F32(sp + 1200) + 1.0));
        }
        v32 = I32(sp + 888);
        if (v32 == 0) goto L_E4534;
        L_E452C:;
        v19 = 0;
        goto L_E42E8;
        L_E4534:;
        v33 = (int)I64(sp + 1312);
        W32(sp + 160, v32);
        W32(sp + 176, -1);
        v34 = v9;
        W32(sp + 172, v15);
        W32(sp + 168, v16);
        W32(sp + 164, v13);
        ai_call_decide(g, v33, a3, v30, v31, sp + 180, sp + 588, v9, sp + 168, sp + 164, sp + 172, sp + 176, sp + 160);
        if (I32(sp + 884) == 1) goto L_E45D8;
        v35 = dealer_seat(g);
        if (a4 != v35) goto L_E4BEC;
        if (I32(g + 7244) <= 49) goto L_E4BEC;
        L_E45C8:;
        W32(sp + 168, v16);
        W32(sp + 160, 0);
        W32(sp + 164, v13);
        L_E45D8:;
        v36 = I32(sp + 164);
        if (v36 != -1)
        {
            if (v13 != -1)
            {
                if (I32(sp + 160 + v9 * 4 + 156) <= 2)
                {
                    v37 = 0;
                    if (v36 != 255)
                    {
                        v37 = ai_best_shape_after_call(g, (int)I64(sp + 1312), sp + 588, v34, v34, 255, sp + 180);
                    }
                    if (I32(sp + 884) > v37)
                    {
                        v38 = (int)I64(sp + 1312);
                        W32(g + 14648, 0);
                        W32(g + 10904, v13);
                        W32(g + 14640, 7);
                        W32(g + 14644, 2);
                        v19 = 1;
                        reaction_flags_record(g, v38, v34, 2);
                        goto L_E42E8;
                    }
                }
            }
        }
        v39 = I32(sp + 168);
        if (v39 == -1) goto L_E4B30;
        if (v16 == -1) goto L_E4B30;
        if (v39 == 255) goto L_E4AFC;
        v40 = I32(a3 + 68);
        if (v40 != 255)
        {
            v41 = I32(sp + 160);
            if (v41 != 0)
            {
                if ((v41 & 1) == 0) goto L_E4720;
            }
            v42 = a4 * 100;
            v43 = I32(g + (v42 + v40) * 4 + 320);
            if (I32(sp + 160 + v43 * 4 + 480) != 0)
            {
                v44 = I32(g + (v42 + I32(a3 + 72)) * 4 + 320);
                if (I32(sp + 160 + v44 * 4 + 480) != 0)
                {
                    v45 = 0;
                    v91 = ai_best_shape_after_call(g, (int)I64(sp + 1312), sp + 588, v43, v44, 255, sp + 180);
                    if (I32(sp + 884) > v91) goto L_E4724;
                }
            }
        }
        L_E4720:;
        v45 = -1;
        L_E4724:;
        v46 = I32(a3 + 76);
        if (v46 != 255)
        {
            v47 = I32(sp + 160);
            if (v47 != 0)
            {
                if ((v47 & 2) == 0) goto L_E47F0;
            }
            v48 = a4 * 100;
            v49 = I32(g + (v48 + v46) * 4 + 320);
            if (I32(sp + 160 + v49 * 4 + 480) != 0)
            {
                v50 = I32(g + (v48 + I32(a3 + 80)) * 4 + 320);
                if (I32(sp + 160 + v50 * 4 + 480) != 0)
                {
                    v51 = 0;
                    if (I32(sp + 168) != 255)
                    {
                        v51 = ai_best_shape_after_call(g, (int)I64(sp + 1312), sp + 588, v49, v50, 255, sp + 180);
                    }
                    if (I32(sp + 884) > v51)
                    {
                        v45 = 1;
                    }
                }
            }
        }
        L_E47F0:;
        v52 = I32(a3 + 84);
        if (v52 == 255) goto L_E4BC8;
        v53 = I32(sp + 160);
        if (v53 != 0)
        {
            if ((v53 & 4) == 0) goto L_E4BC8;
        }
        v54 = a4 * 100;
        v55 = I32(g + (v54 + v52) * 4 + 320);
        if (I32(sp + 160 + v55 * 4 + 480) == 0) goto L_E4BC8;
        v56 = I32(g + (v54 + I32(a3 + 88)) * 4 + 320);
        if (I32(sp + 160 + v56 * 4 + 480) == 0) goto L_E4BC8;
        v57 = 0;
        if (I32(sp + 168) != 255)
        {
            v57 = ai_best_shape_after_call(g, (int)I64(sp + 1312), sp + 588, v55, v56, 255, sp + 180);
        }
        if (I32(sp + 884) <= v57) goto L_E4BC8;
        L_E48B8:;
        v45 = 2;
        L_E48BC:;
        v58 = 0;
        n6 = 34;
        do
        {
            v59 = v58 + (int)I64(sp + 1336);
            v58 = v58 + 4;
            W32(v59, 0);
            n6 = n6 - 1;
        } while (n6 != 0);
        if ((cr3 & 2) != 0)
        {
            v60 = v9 * 4;
            goto L_E4900;
        }
        v60 = v9 * 4;
        v61 = sp + 160 + v60;
        W32(v61 + 292, I32(v61 + 292) + 1);
        L_E4900:;
        if (v45 != 0)
        {
            if (v45 != 1)
            {
                v92 = I32(g + (v54 + I32(a3 + 84)) * 4 + 320);
                if (v92 != 255)
                {
                    v93 = sp + 160 + v92 * 4;
                    W32(v93 + 292, I32(v93 + 292) + 1);
                }
                v64 = I32(a3 + 88);
                goto L_E4944;
            }
            v94 = I32(g + (v54 + I32(a3 + 76)) * 4 + 320);
            if (v94 != 255)
            {
                v95 = sp + 160 + v94 * 4;
                W32(v95 + 292, I32(v95 + 292) + 1);
            }
            v64 = I32(a3 + 80);
            goto L_E4944;
        }
        v62 = I32(g + (v54 + I32(a3 + 68)) * 4 + 320);
        if (v62 != 255)
        {
            v63 = sp + 160 + v62 * 4;
            W32(v63 + 292, I32(v63 + 292) + 1);
        }
        v64 = I32(a3 + 72);
        L_E4944:;
        v65 = I32(g + (v54 + v64) * 4 + 320);
        if (v65 != 255)
        {
            v66 = sp + 160 + v65 * 4;
            W32(v66 + 292, I32(v66 + 292) + 1);
        }
        v67 = 0;
        v68 = (int)I64(sp + 1336);
        n7 = 34;
        goto L_E4998;
        L_E4990:;
        v67 = v67 + 1;
        n7 = n7 - 1;
        if (n7 == 0) goto L_E49B0;
        L_E4998:;
        v69 = v68;
        v68 = v68 + 4;
        if (I32(v69) <= 0) goto L_E4990;
        W32(a1 + 4, v67);
        L_E49B0:;
        v70 = 0;
        n8 = 34;
        do
        {
            v71 = v70 + (int)I64(sp + 1328);
            v70 = v70 + 4;
            W32(v71, 0);
            n8 = n8 - 1;
        } while (n8 != 0);
        n9 = 14;
        v72 = g + a4 * 400 + 320;
        do
        {
            v73 = v72;
            v72 = v72 + 4;
            v74 = I32(v73);
            v75 = sp + 160 + v74 * 4;
            if (v74 != 255)
            {
                W32(v75 + 156, I32(v75 + 156) + 1);
            }
            n9 = n9 - 1;
        } while (n9 != 0);
        v76 = sp + 160 + v60;
        v77 = 0;
        n10 = 27;
        W32(v76 + 156, I32(v76 + 156) + 1);
        do
        {
            v78 = v77 + (int)I64(sp + 1336);
            v79 = v77 + (int)I64(sp + 1328);
            v77 = v77 + 4;
            if (I32(v78) != 0)
            {
                W32(v79, I32(v79) - 1);
            }
            n10 = n10 - 1;
        } while (n10 != 0);
        v80 = I32(a1 + 4);
        v81 = 0;
        v82 = (int)I64(sp + 1328);
        n11 = 27;
        v83 = v80 / 9;
        v84 = v80 - v83 * 9;
        do
        {
            v85 = v82;
            v82 = v82 + 4;
            if (I32(v85) != 0)
            {
                cr4 = Cmp(v80 + 3, v81);
                cr5 = Cmp(v80 - 1, v81);
                if (v84 > 0)
                {
                    if ((cr5 & 2) != 0) goto L_E4AEC;
                }
                if (v84 > 5) goto L_E4C10;
                if ((cr4 & 2) == 0) goto L_E4C10;
            }
        L_E4AEC:;
            v81 = v81 + 1;
            n11 = n11 - 1;
        } while (n11 != 0);
        v19 = 0;
        goto L_E42E8;
        L_E4AFC:;
        v86 = I32(sp + 160);
        v45 = 0;
        v54 = a4 * 100;
        if ((v86 & 1) != 0) goto L_E48BC;
        v45 = 1;
        if ((v86 & 2) != 0) goto L_E48BC;
        if ((v86 & 3) != 0) goto L_E48B8;
        L_E4B30:;
        v87 = I32(sp + 172);
        if (v87 == -1) goto L_E452C;
        if (v15 == -1) goto L_E452C;
        if (v87 != 255)
        {
            v88 = ai_place_and_kan_gate(g, (int)I64(sp + 1312), sp + 588, v34);
            if ((v88 & 0xFF) == 0) goto L_E452C;
        }
        v89 = (int)I64(sp + 1312);
        W32(g + 14640, 9);
        W32(g + 14644, 2);
        W32(g + 14648, 0);
        v19 = 1;
        reaction_flags_record(g, v89, v34, 2);
        W32(g + 10904, v15);
        goto L_E42E8;
        L_E4BC8:;
        v54 = a4 * 100;
        if (v45 != -1) goto L_E48BC;
        goto L_E4B30;
        L_E4BEC:;
        v90 = dealer_seat(g);
        if (a4 == v90) goto L_E45D8;
        if (I32(g + 7244) > 61) goto L_E45C8;
        goto L_E45D8;
        L_E4C10:;
        W32(g + 14648, 0);
        v19 = 1;
        W32(g + 10908, v45);
        W32(g + 14640, 8);
        W32(g + 14644, 2);
        goto L_E42E8;
    }

    public static int ai_own_turn(int a1, int g, int a3)
    {
        int v1 = 0, v2 = 0, v3 = 0, n1 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, n2 = 0, v8 = 0, cr1 = 0, v9 = 0, v10 = 0, v11 = 0;
        int n3 = 0, v12 = 0, v13 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, n4 = 0, v22 = 0, v23 = 0;
        int v24 = 0, n5 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0, cr2 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0;
        int v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, n6 = 0, v41 = 0, v42 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0;
        int v49 = 0, v50 = 0, v51 = 0, v52 = 0, v53 = 0, v54 = 0, v55 = 0, v56 = 0, n7 = 0, v57 = 0, v58 = 0, v59 = 0, v60 = 0, v61 = 0;
        int cr3 = 0, v62 = 0, v63 = 0, v64 = 0, v65 = 0, v66 = 0, v67 = 0, n8 = 0, v68 = 0, v69 = 0, v70 = 0, v71 = 0, n9 = 0, v72 = 0;
        int v73 = 0, v74 = 0, v75 = 0, v76 = 0, v77 = 0, v78 = 0, v79 = 0, v80 = 0, v81 = 0, v82 = 0, v83 = 0, n10 = 0, v84 = 0, v85 = 0;
        int v86 = 0, v87 = 0, v88 = 0, n11 = 0, v89 = 0, v90 = 0, n12 = 0, v91 = 0, v92 = 0, v93 = 0, v94 = 0, v95 = 0, v96 = 0, v97 = 0;
        int v98 = 0, v99 = 0, n13 = 0, v100 = 0, v101 = 0, v102 = 0, v103 = 0, v104 = 0, v105 = 0, n14 = 0, v106 = 0, v107 = 0, v108 = 0, v109 = 0;
        int v110 = 0, n15 = 0, v111 = 0, v112 = 0, cr4 = 0, v113 = 0, n16 = 0, v114 = 0, v115 = 0, v116 = 0, n17 = 0, v117 = 0, v118 = 0, cr5 = 0;
        int v119 = 0, n18 = 0, v120 = 0, v121 = 0, cr6 = 0, v122 = 0, n19 = 0, v123 = 0, v124 = 0, v125 = 0, n20 = 0, v126 = 0, v127 = 0, v128 = 0;
        int v129 = 0, v130 = 0, v131 = 0, v132 = 0, v133 = 0, n21 = 0, v134 = 0, v135 = 0, v136 = 0, v137 = 0, v138 = 0, v139 = 0, cr7 = 0, v140 = 0;
        int n22 = 0, v141 = 0, v142 = 0, v143 = 0, v144 = 0, n23 = 0, v145 = 0, v146 = 0, v147 = 0, v148 = 0, v149 = 0, v150 = 0, v151 = 0, v152 = 0;
        int v153 = 0, v154 = 0, v155 = 0, v156 = 0, v157 = 0, n24 = 0, v158 = 0, cr8 = 0, v159 = 0, v160 = 0, n25 = 0, v161 = 0, v162 = 0, v163 = 0;
        int v164 = 0, v165 = 0, v166 = 0, cr9 = 0, v167 = 0, v168 = 0, n26 = 0, v169 = 0, v170 = 0, v171 = 0, v172 = 0, n27 = 0, v173 = 0, v174 = 0;
        int v175 = 0, v176 = 0, v177 = 0, v178 = 0, v179 = 0, v180 = 0, v181 = 0, v182 = 0, v183 = 0, v184 = 0, v185 = 0, v186 = 0, cr10 = 0, cr11 = 0;
        int cr12 = 0, cr13 = 0, v187 = 0, v188 = 0, v189 = 0, v190 = 0, v191 = 0, v192 = 0, n28 = 0, v193 = 0, v194 = 0, v195 = 0, v196 = 0, v197 = 0;
        int v198 = 0, v199 = 0, v200 = 0, v201 = 0, v202 = 0, v203 = 0, v204 = 0, v205 = 0, v206 = 0, v207 = 0, n29 = 0, v208 = 0, v209 = 0, v210 = 0;
        int v211 = 0, v212 = 0, v213 = 0, v214 = 0, v215 = 0, v216 = 0, v217 = 0, v218 = 0;
        double x1 = 0;
        int sp = Enter(2512);
        v1 = g + 3592;
        v2 = 0;
        do
        {
            v3 = v2 * 400;
            n1 = 100;
            v4 = g + v3 + 320;
            do
            {
                v5 = v4;
                v4 = v4 + 4;
                v6 = I32(v5);
                W32(v5 + 3200, v6);
                W32(v5, v6 & 0xFF);
                n1 = n1 - 1;
            } while (n1 != 0);
            v7 = g + v3 + 480;
            n2 = 24;
            W32(v1 - 3200, I32(v1));
            goto L_E4DD8;
        L_E4DD0:;
            v7 = v7 + 4;
            n2 = n2 - 1;
            if (n2 == 0) goto L_E4DF4;
        L_E4DD8:;
            do
            {
                v8 = v7;
                if (I32(v7) != 254) goto L_E4DD0;
                W32(v8, 255);
                v7 = v7 + 4;
                n2 = n2 - 1;
            } while (n2 != 0);
        L_E4DF4:;
            cr1 = Cmp(v2, 7);
            v1 = v1 + 400;
            v2 = v2 + 1;
        } while ((cr1 & 2) == 0);
        v9 = I32(g + 10860);
        v10 = I32(g + 10848);
        W32(g + 14644, 0);
        W32(g + 14640, 0);
        if (v9 <= 0) goto L_E5534;
        v11 = 0;
        n3 = v9;
        v12 = -1;
        v13 = g + 10864;
        v14 = -1;
        v15 = -1;
        v16 = -1;
        goto L_E4E54;
        L_E4E44:;
        v12 = v11;
        L_E4E48:;
        v11 = v11 + 1;
        v13 = v13 + 4;
        n3 = n3 - 1;
        if (n3 == 0) goto L_E4E88;
        L_E4E54:;
        do
        {
            v17 = I32(v13);
            if (v17 == 0) goto L_E4E44;
            if (v17 == 5)
            {
                v14 = v11;
                goto L_E4E48;
            }
            if (v17 == 6)
            {
                v15 = v11;
                goto L_E4E48;
            }
            if (v17 != 9) goto L_E4E48;
            v16 = v11;
            v13 = v13 + 4;
            v11 = v11 + 1;
            n3 = n3 - 1;
        } while (n3 != 0);
        L_E4E88:;
        if (v14 == -1) goto L_E4FB4;
        if (I32(g + v10 * 48 + 7040) != 1)
        {
            v18 = I32(g + 7812);
            if (v18 == 7) goto L_E4F6C;
            if (v18 == 15)
            {
                if (I32(g + 12048) != 2) goto L_E4ECC;
                goto L_E4F78;
            }
        }
        L_E4ECC:;
        v19 = 1;
        W32(g + 14640, 1);
        W32(g + 10904, v14);
        L_E4EDC:;
        memcpy(g + 320, g + 3520, 3200);
        return Leave(2512, v19);
        L_E4F6C:;
        if (I32(g + 12048) != 0) goto L_E4ECC;
        L_E4F78:;
        if (I32(g + 10916) != 0) goto L_E4ECC;
        v20 = ai_win_changes_place(g, v10, -1, I32(g + 11200), I32(g + 11204), 1);
        if ((v20 & 0xFF) != 0) goto L_E4ECC;
        L_E4FB4:;
        if (v12 == -1) goto L_E52BC;
        W64(sp + 2312, (long)v10);
        W64(sp + 2336, (long)(sp + 528));
        hand_count_kinds(g, v10, 1);
        v21 = 0;
        n4 = 34;
        do
        {
            v22 = g + v21;
            v23 = v21 + (int)I64(sp + 2336);
            v21 = v21 + 4;
            W32(v23, I32(v22 + 6760));
            n4 = n4 - 1;
        } while (n4 != 0);
        v24 = 0;
        n5 = 13;
        v25 = v10 * 400;
        W32(sp + 2308, v25);
        v26 = g + v25 + 320;
        do
        {
            v27 = v24 + (sp + 200);
            v28 = v26;
            v26 = v26 + 4;
            v24 = v24 + 4;
            W32(v27, I32(v28));
            n5 = n5 - 1;
        } while (n5 != 0);
        v29 = 0;
        v30 = sp + 200;
        W32(sp + 252, I32(g + I32(sp + 2308) + 396));
        goto L_E5088;
        L_E5078:;
        cr2 = Cmp(v29, 13);
        v30 = v30 + 4;
        v29 = v29 + 1;
        if ((cr2 & 2) != 0) goto L_E511C;
        L_E5088:;
        v31 = I32(v30);
        if (v31 == 255) goto L_E5078;
        v32 = sp + 160 + v31 * 4;
        W32(v32 + 368, I32(v32 + 368) - 1);
        ai_plan_clear(sp + 1256);
        v33 = (int)I64(sp + 2336);
        v34 = (int)I64(sp + 2312);
        W8(sp + 160, 0);
        ai_wait_value(g, v34, v33, sp + 1256, sp + 160, v31);
        v35 = I32(sp + 1348);
        W32(v32 + 368, I32(v32 + 368) + 1);
        if (v35 == -1) goto L_E5078;
        if (U8(sp + 160) != 0) goto L_E52BC;
        W32(sp + 1344, v29);
        if (v29 == 13)
        {
            W32(sp + 1344, 19);
        }
        L_E511C:;
        v36 = (int)I64(sp + 2312);
        W64(sp + 2344, (long)(sp + 256));
        v37 = ai_open_riichi_seats(g, v36, sp + 184);
        if (v37 != 0)
        {
            W64(sp + 2344, (long)(sp + 256));
            ai_open_hand_waits(g, sp + 256, sp + 184);
            if (I32(sp + 1344) != 255) goto L_E52BC;
            if (I32(sp + I32(g + I32(sp + 2308) + 1340) * 4 + 256) != 0) goto L_E52BC;
        }
        v38 = (int)I64(sp + 2344);
        ai_count_own_discards(g, v38);
        ai_unseen_tiles(g, (int)I64(sp + 2312), sp + 392, v38);
        if (I32(sp + 1348) == -1) goto L_E57FC;
        if (I32(sp + 1572) == 2) goto L_E52BC;
        if (I32(g + 7244) > 60) goto L_E52BC;
        if (F32(sp + I32(sp + 1356) * 4 + 392) <= 1.0) goto L_E52BC;
        v39 = I32(sp + 1256);
        if (v39 <= 0) goto L_E5C14;
        v40 = 0;
        n6 = v39;
        v41 = 0;
        v42 = 0;
        v43 = 0;
        v44 = 0;
        goto L_E5244;
        L_E5238:;
        v43 = v43 + 1;
        L_E523C:;
        v44 = v44 + 12;
        n6 = n6 - 1;
        if (n6 == 0) goto L_E5BF0;
        L_E5244:;
        v45 = I32(sp + 1256 + v44 + 4);
        if (v45 > 26) goto L_E5238;
        v40 = v45 / 9;
        if (v40 != 0)
        {
            if (v40 != 1)
            {
                v42 = v42 + (v40 == 2 ? 1 : 0);
                goto L_E523C;
            }
            v41 = v41 + 1;
            goto L_E523C;
        }
        v40 = 1;
        goto L_E523C;
        L_E5278:;
        if (v46 <= 29) goto L_E67FC;
        L_E5280:;
        v47 = v48 * v49;
        L_E5284:;
        if (v50 > 5)
        {
            if (v50 != 7)
            {
                if (v50 != 10)
                {
                    if (v50 != 12) goto L_E52BC;
                }
            }
        }
        if (v49 * v51 < v47)
        {
            rng_next(g);
        }
        L_E52BC:;
        if (v15 == -1) goto L_E55E8;
        if (I32(g + 12056) == 1) goto L_E554C;
        L_E52D4:;
        W64(sp + 2312, (long)v10);
        hand_count_kinds(g, v10, 1);
        v52 = ai_seat_wind_tile(g, I32(g + v10 * 4 + 7224));
        v53 = ai_round_wind_tile(g);
        ai_count_own_discards(g, sp + 664);
        ai_shanten(g, (int)I64(sp + 2312), sp + 1576, sp + 664, v52, v53);
        ai_unseen_tiles(g, (int)I64(sp + 2312), sp + 800, sp + 664);
        v54 = I32(sp + 1876);
        if (v54 != 0) goto L_E5534;
        v55 = g + 6760;
        v56 = v55;
        n7 = 34;
        v57 = 0;
        v58 = 0;
        W32(sp + 172, -1);
        W32(sp + 164, v54);
        W32(sp + 180, -1);
        W32(sp + 176, -1);
        W32(sp + 168, v15);
        goto L_E53BC;
        L_E53B0:;
        v58 = v58 + 1;
        v56 = v56 + 4;
        n7 = n7 - 1;
        if (n7 == 0) goto L_E53D8;
        L_E53BC:;
        do
        {
            if (I32(v56) != 4) goto L_E53B0;
            v57 = v58;
            v56 = v56 + 4;
            v58 = v58 + 1;
            n7 = n7 - 1;
        } while (n7 != 0);
        L_E53D8:;
        ai_call_decide(g, (int)I64(sp + 2312), a3, v52, v53, sp + 800, sp + 1576, v57, sp + 176, sp + 172, sp + 180, sp + 168, sp + 164);
        v59 = I32(sp + 168);
        if (v59 == 255) goto L_E5CF0;
        if (v59 == -1) goto L_E5534;
        v60 = v55;
        v61 = 0;
        goto L_E5454;
        L_E5444:;
        cr3 = Cmp(v61, 33);
        v60 = v60 + 4;
        v61 = v61 + 1;
        if ((cr3 & 2) != 0) goto L_E55E8;
        L_E5454:;
        v62 = I32(v60);
        if (v62 == 0) goto L_E5444;
        if (v62 != 4) goto L_E5444;
        v63 = ai_place_and_kan_gate(g, (int)I64(sp + 2312), sp + 1576, v61);
        if ((v63 & 0xFF) == 0) goto L_E5444;
        v64 = I32(sp + 2292);
        W32(g + 10912, v61);
        v65 = (int)I64(sp + 2312);
        W32(g + 10904, v15);
        W32(g + 14640, 5);
        v19 = 1;
        reaction_flags_record(g, v65, I32(sp + v64 * 12 + 1580), 2);
        goto L_E4EDC;
        L_E54D4:;
        if (I32(g + 12048) != 2) goto L_E5604;
        L_E54E0:;
        v66 = g + 392;
        v67 = 0;
        n8 = 4;
        v68 = 0;
        do
        {
            if (v10 != v68)
            {
                if (I32(v66) <= I32(g + v10 * 400 + 392))
                {
                    v67 = v67 + 1;
                }
            }
            v68 = v68 + 1;
            v66 = v66 + 400;
            n8 = n8 - 1;
        } while (n8 != 0);
        if (v67 == 3) goto L_E570C;
        L_E5534:;
        v19 = 0;
        goto L_E4EDC;
        L_E554C:;
        if (I32(g + v10 * 48 + 7040) != 1) goto L_E52D4;
        v69 = I32(g + v10 * 400 + 396);
        if (v69 == 255) goto L_E5534;
        if (I32(a3 + 32) != 255) goto L_E5CE4;
        if (I32(a3 + 36) != 255) goto L_E5CE4;
        if (I32(a3 + 40) != 255) goto L_E5CE4;
        L_E55AC:;
        if (I32(g + 10912) == 255) goto L_E5534;
        W32(g + 10904, v15);
        W32(g + 14640, 5);
        v19 = 1;
        reaction_flags_record(g, v10, I32(a3 + 32), 2);
        goto L_E4EDC;
        L_E55E8:;
        if (v16 == -1) goto L_E5534;
        v70 = I32(g + 7812);
        if (v70 == 7)
        {
            if (I32(g + 12048) == 0) goto L_E54E0;
            goto L_E5604;
        }
        if (v70 == 15) goto L_E54D4;
        L_E5604:;
        hand_count_kinds(g, v10, 1);
        v71 = 0;
        n9 = 7;
        v72 = 0;
        do
        {
            v73 = g + v72;
            v72 = v72 + 4;
            v71 = v71 + (I32(v73 + 6868) != 0 ? 1 : 0);
            n9 = n9 - 1;
        } while (n9 != 0);
        v74 = I32(g + 6792);
        v75 = I32(g + 6796);
        v76 = v71 + (I32(g + 6760) != 0 ? 1 : 0);
        v77 = I32(g + 6828);
        v78 = I32(g + 6832);
        v79 = I32(g + 6864);
        if (v76 + (v74 != 0 ? 1 : 0) + (v75 != 0 ? 1 : 0) + (v77 != 0 ? 1 : 0) + (v78 != 0 ? 1 : 0) + (v79 != 0 ? 1 : 0) <= 11)
        {
            v81 = g + 392;
            v82 = 0;
            v83 = v81;
            n10 = 4;
            v84 = 0;
            do
            {
                if (v10 != v84)
                {
                    v85 = I32(v83);
                    v86 = I32(g + v10 * 400 + 392);
                    if (v85 <= v86)
                    {
                        if (v86 - v85 > 29999)
                        {
                            v82 = v82 + 1;
                        }
                    }
                }
                v84 = v84 + 1;
                v83 = v83 + 400;
                n10 = n10 - 1;
            } while (n10 != 0);
            v87 = v81;
            v88 = 0;
            n11 = 4;
            v89 = 0;
            do
            {
                if (v10 != v89)
                {
                    if (I32(v87) - I32(g + v10 * 400 + 392) <= 9999)
                    {
                        v88 = v88 + 1;
                    }
                }
                v89 = v89 + 1;
                v87 = v87 + 400;
                n11 = n11 - 1;
            } while (n11 != 0);
            v80 = 1;
            if (v88 == 3) goto L_E56F0;
            v80 = v82 == 3 ? 1 : 0;
            goto L_E56F0;
        }
        v80 = 0;
        L_E56F0:;
        if (I32(g + 7812) <= 3)
        {
            if (v76 + (v74 != 0 ? 1 : 0) + (v75 != 0 ? 1 : 0) + (v77 != 0 ? 1 : 0) + (v78 != 0 ? 1 : 0) + (v79 != 0 ? 1 : 0) <= 11) goto L_E570C;
        }
        if ((v80 & 0xFF) == 0) goto L_E5534;
        L_E570C:;
        v19 = 1;
        W32(g + 14640, 0);
        W32(g + 10904, v16);
        goto L_E4EDC;
        L_E57FC:;
        W64(sp + 2352, (long)(sp + 936));
        ai_plan_clear(sp + 936);
        v90 = 0;
        n12 = 13;
        v91 = g + I32(sp + 2308) + 320;
        do
        {
            v92 = v90 + (sp + 200);
            v93 = v91;
            v91 = v91 + 4;
            v90 = v90 + 4;
            W32(v92, I32(v93));
            n12 = n12 - 1;
        } while (n12 != 0);
        v94 = I32(sp + 2308);
        v95 = (int)I64(sp + 2352);
        v96 = (int)I64(sp + 2312);
        W32(sp + 2320, sp + 200);
        v97 = 0;
        W32(sp + 252, I32(g + v94 + 396));
        hand_count_kinds(g, v96, 1);
        do
        {
            v98 = I32(I32(sp + 2320));
            if (v98 != 255)
            {
                v99 = 0;
                n13 = 34;
                do
                {
                    v100 = v99 + g;
                    v101 = v99 + (int)I64(sp + 2336);
                    v99 = v99 + 4;
                    W32(v101, I32(v100 + 6760));
                    n13 = n13 - 1;
                } while (n13 != 0);
                v102 = sp + 160 + v98 * 4;
                W8(sp + 160, 0);
                W32(v102 + 368, I32(v102 + 368) - 1);
                ai_plan_clear(v95);
                ai_hand_plan(g, (int)I64(sp + 2312), (int)I64(sp + 2336), (long)(uint)v95, (long)(sp + 160), v97);
                if (U8(sp + 160) == 0)
                {
                    if (I32(sp + 1028) != -1)
                    {
                        v103 = I32(sp + 1032);
                        if (v103 <= 0)
                        {
                            v104 = 0;
                            goto L_E5984;
                        }
                        v104 = 0;
                        v105 = sp + 1036;
                        n14 = v103;
                        do
                        {
                            v106 = v105;
                            v105 = v105 + 4;
                            v107 = I32(v106 + 156);
                            W32(sp + 2304, F2I(F32(sp + 160 + I32(v106) * 4 + 232)));
                            v104 = v104 + I32(sp + 2304) * v107;
                            n14 = n14 - 1;
                        } while (n14 != 0);
                    L_E5984:;
                        v108 = I32(sp + 1352);
                        if (v108 <= 0)
                        {
                            v109 = 0;
                            goto L_E59DC;
                        }
                        v109 = 0;
                        v110 = sp + 1356;
                        n15 = v108;
                        do
                        {
                            v111 = v110;
                            v110 = v110 + 4;
                            v112 = I32(v111 + 156);
                            W32(sp + 2304, F2I(F32(sp + 160 + I32(v111) * 4 + 232)));
                            v109 = v109 + I32(sp + 2304) * v112;
                            n15 = n15 - 1;
                        } while (n15 != 0);
                    L_E59DC:;
                        cr4 = Cmp(v104, v109);
                        if (v104 > v109)
                        {
                            memcpy(sp + 1256, (int)I64(sp + 2352), 320);
                            goto L_E5A88;
                        }
                        if ((cr4 & 2) != 0)
                        {
                            if (v103 <= 0)
                            {
                                v115 = 0;
                                goto L_E5A28;
                            }
                            v113 = sp + 1036;
                            n16 = v103;
                            do
                            {
                                v114 = v113;
                                v113 = v113 + 4;
                                W32(sp + 2304, F2I(F32(sp + 160 + I32(v114) * 4 + 232)));
                                v115 = I32(sp + 2304);
                                n16 = n16 - 1;
                            } while (n16 != 0);
                        L_E5A28:;
                            if (v108 <= 0)
                            {
                                v118 = 0;
                                goto L_E5A68;
                            }
                            v116 = sp + 1356;
                            n17 = v108;
                            do
                            {
                                v117 = v116;
                                v116 = v116 + 4;
                                W32(sp + 2304, F2I(F32(sp + 160 + I32(v117) * 4 + 232)));
                                v118 = I32(sp + 2304);
                                n17 = n17 - 1;
                            } while (n17 != 0);
                        L_E5A68:;
                            if (v115 > v118)
                            {
                                memcpy(sp + 1256, (int)I64(sp + 2352), 320);
                            }
                        }
                    }
                }
            }
        L_E5A88:;
            cr5 = Cmp(v97, 13);
            v97 = v97 + 1;
            W32(sp + 2320, I32(sp + 2320) + 4);
        } while ((cr5 & 2) == 0);
        if (I32(sp + 1344) == 13)
        {
            W32(sp + 1344, 19);
        }
        v119 = 0;
        n18 = 34;
        do
        {
            v120 = v119 + (int)I64(sp + 2344);
            v119 = v119 + 4;
            W32(v120, 0);
            n18 = n18 - 1;
        } while (n18 != 0);
        v121 = I32(sp + 1352);
        cr6 = Cmp(v121, 0);
        if (v121 > 0)
        {
            v122 = sp + 1356;
            n19 = v121;
            do
            {
                v123 = v122;
                v122 = v122 + 4;
                v124 = sp + 160 + I32(v123) * 4;
                W32(v124 + 96, I32(v124 + 96) + 1);
                n19 = n19 - 1;
            } while (n19 != 0);
            cr6 = Cmp(v121, 0);
        }
        if ((cr6 & 2) != 0) goto L_E52BC;
        if (I32(sp + 1348) == -1) goto L_E52BC;
        hand_count_kinds(g, (int)I64(sp + 2312), 1);
        v125 = 0;
        n20 = 34;
        do
        {
            v126 = v125 + g;
            v127 = v125 + (int)I64(sp + 2336);
            v125 = v125 + 4;
            W32(v127, I32(v126 + 6760));
            n20 = n20 - 1;
        } while (n20 != 0);
        v128 = ai_open_riichi_seats(g, (int)I64(sp + 2312), sp + 184);
        if (v128 != 0)
        {
            ai_open_hand_waits(g, sp + 256, sp + 184);
            v146 = I32(sp + 1344);
            if (v146 == 255) goto L_E5B94;
            if (I32(sp + I32(g + (v10 * 100 + v146) * 4 + 320) * 4 + 256) != 0) goto L_E52BC;
        }
        L_E5B94:;
        v129 = 0;
        v130 = 4;
        v131 = I32(g + I32(sp + 2308) + 400);
        L_E5BB4:;
        if (v131 == 255) goto L_E5DB0;
        if (v131 <= 15) goto L_E5D90;
        v132 = v131 - 16;
        v133 = v131;
        n21 = (int)((uint)v132 >> 4) + 1;
        if (v132 < 0)
        {
            n21 = 1;
        }
        do
        {
            v133 = v133 - 16;
            n21 = n21 - 1;
        } while (n21 != 0);
        goto L_E5D94;
        L_E5BF0:;
        if (v43 + v40 > 4) goto L_E52BC;
        v134 = v42 + v43;
        if (v41 + v43 > 4) goto L_E52BC;
        if (v134 > 4) goto L_E52BC;
        L_E5C14:;
        v135 = I32(sp + 2308);
        W32(a1, I32(sp + 1344));
        W32(g + 10904, v12);
        if (I32(g + v135 + 392) > 0x9C3F)
        {
            v137 = rank_of_seat(g, (int)I64(sp + 2312), 0);
            if (v137 != 1) goto L_E5C40;
            W32(g + 14640, 2);
            goto L_E5C60;
        }
        L_E5C40:;
        v136 = other_riichi_exists(g, (int)I64(sp + 2312));
        if (v136 == 1)
        {
            W32(g + 14640, 3);
            goto L_E5C60;
        }
        W32(g + 14640, 4);
        L_E5C60:;
        v19 = 1;
        reaction_flags_record(g, (int)I64(sp + 2312), -1, 1);
        goto L_E4EDC;
        L_E5CE4:;
        W32(g + 10912, v69 & 0xFF);
        goto L_E55AC;
        L_E5CF0:;
        v138 = I32(a3 + 32);
        if (v138 != 255) goto L_E5D54;
        v138 = I32(a3 + 36);
        if (v138 != 255) goto L_E5D54;
        v138 = I32(a3 + 40);
        if (v138 != 255) goto L_E5D54;
        v138 = I32(g + 10912);
        if (v138 == 255) goto L_E5534;
        L_E5D20:;
        v139 = (int)I64(sp + 2312);
        W32(g + 14640, 5);
        W32(g + 10904, v15);
        v19 = 1;
        reaction_flags_record(g, v139, v138, 2);
        goto L_E4EDC;
        L_E5D54:;
        W32(g + 10912, v138);
        goto L_E5D20;
        L_E5D90:;
        v133 = v131;
        L_E5D94:;
        v130 = v130 + (v133 == 3 ? 1 : 0);
        L_E5DB0:;
        cr7 = Cmp(v129, 3);
        v129 = v129 + 1;
        if ((cr7 & 2) == 0) goto L_E5BB4;
        if (I32(g + 7244) < v130) goto L_E5C14;
        hand_count_kinds(g, (int)I64(sp + 2312), 1);
        v140 = 0;
        n22 = 34;
        do
        {
            v141 = v140 + g;
            v142 = v140 + (int)I64(sp + 2336);
            v140 = v140 + 4;
            W32(v142, I32(v141 + 6760));
            n22 = n22 - 1;
        } while (n22 != 0);
        v143 = I32(sp + 1352);
        if (v143 > 0)
        {
            v51 = 0;
            v144 = sp + 1356;
            n23 = v143;
            do
            {
                v145 = v144;
                v144 = v144 + 4;
                W32(sp + 2304, F2I(F32(sp + 160 + I32(v145) * 4 + 232)));
                v51 = v51 + I32(sp + 2304);
                n23 = n23 - 1;
            } while (n23 != 0);
        }
        else
        {
            v51 = 0;
        }
        v147 = I32(g + 7812);
        if (v147 == 7)
        {
            v187 = I32(g + 12048);
            if (v187 == 0) goto L_E63F8;
            goto L_E5ECC;
        }
        if (v147 == 15) goto L_E63EC;
        L_E5ECC:;
        v148 = 0;
        L_E5ED0:;
        v149 = dealer_seat(g);
        if (v10 != v149)
        {
            v150 = I32(sp + 1352);
            v151 = I32(g + 7244);
            if (v150 > 1)
            {
                v152 = I32(sp + 1408);
                v153 = I32(sp + 1412);
                if (v152 <= v153)
                {
                    v154 = v153;
                    v153 = v152;
                    v152 = v154;
                }
                if (v152 - v153 > 2) goto L_E52BC;
            }
            v48 = 5;
            v49 = (70 - v151) / 4;
            if (v49 > 7)
            {
                v48 = 4;
                if (v49 > 10)
                {
                    v48 = 3;
                    if (v49 > 14)
                    {
                        v48 = 2;
                        if (v49 > 17)
                        {
                            v48 = 0;
                        }
                    }
                }
            }
            v155 = 0;
            v156 = 0;
            if (v150 > 0)
            {
                v157 = sp + 1408;
                n24 = v150;
                do
                {
                    v158 = v157;
                    v157 = v157 + 4;
                    v156 = v156 + I32(v158 + 52);
                    v155 = v155 + I32(v158);
                    n24 = n24 - 1;
                } while (n24 != 0);
            }
            v47 = v48 * v49;
            v46 = Div(v156, v150);
            v50 = Div(v155, v150);
            if ((uint)v50 > 4U) goto L_E5284;
            switch (v50)
            {
                case 0: case 1:
                    goto L_E6560;
                case 2:
                    goto L_E680C;
                case 3:
                    goto L_E6838;
                case 4:
                    goto L_E5278;
            }
            Leave(2512); return 0;
        }
        cr8 = Cmp(v51, 3);
        if (v51 > 3)
        {
            v159 = g + 7040;
            v160 = 0;
            n25 = 4;
            do
            {
                if (v10 != v160)
                {
                    if (I32(v159) == 1) goto L_E52BC;
                }
                v160 = v160 + 1;
                v159 = v159 + 48;
                n25 = n25 - 1;
            } while (n25 != 0);
        }
        v161 = I32(sp + 1348);
        if (v161 == 3) goto L_E6310;
        if (v161 == 4)
        {
            v180 = I32(sp + 1356);
            if (v180 > 26) goto L_E602C;
            v181 = I32(sp + 1360);
            if (v181 > 26) goto L_E602C;
            v182 = v180 / 9;
            v183 = v181 / 9;
            v184 = v180 - v182 * 9;
            v185 = v181 - v183 * 9;
            if (v184 <= v185)
            {
                v186 = v184;
                v184 = v185;
                v185 = v186;
            }
            if ((uint)v185 > 6U) goto L_E6310;
            switch (v185)
            {
                case 0:
                    goto L_E62E4;
                case 1:
                    goto L_E62F8;
                case 2:
                    cr13 = Cmp(v184, 6);
                    if (v184 > 6) goto L_E62F0;
                    if ((cr13 & 2) != 0) goto L_E6204;
                    cr12 = Cmp(v184, 2);
                    if (v184 > 2) goto L_E52BC;
                    goto L_E63CC;
                case 3:
                    if (v184 == 8) goto L_E62F0;
                    if (v184 == 7) goto L_E6318;
                    if (v184 > 2) goto L_E52BC;
                    goto L_E6310;
                case 4:
                    if (v184 == 8) goto L_E62F0;
                    if (v184 == 7) goto L_E6318;
                    if (v184 > 3) goto L_E52BC;
                    goto L_E6310;
                case 5:
                    if (v184 == 8) goto L_E62F0;
                    if (v184 == 7) goto L_E6318;
                    if (v184 > 4) goto L_E52BC;
                    goto L_E6310;
                case 6:
                    goto L_E63C4;
            }
            Leave(2512); return 0;
        }
        if (v161 == 2) goto L_E61C0;
        L_E602C:;
        v162 = 1;
        v163 = I32(g + I32(sp + 2308) + 392);
        if (I32(g + 392) <= v163)
        {
            v162 = 0;
        }
        v164 = v162;
        if (I32(g + 792) > v163)
        {
            v164 = v162 + 1;
        }
        if (I32(g + 1192) > v163)
        {
            v164 = v164 + 1;
        }
        if (I32(g + 1592) > v163)
        {
            v164 = v164 + 1;
        }
        if (v164 == 0)
        {
            if ((cr8 & 4) == 0)
            {
                if ((uint)(I32(g + 7812) - 4) <= 3U) goto L_E52BC;
            }
        }
        if (v51 == 0) goto L_E52BC;
        L_E60A8:;
        if (I32(g + 12044) != 1) goto L_E5C14;
        v165 = I32(g + 7812);
        if (v165 != 7)
        {
            v166 = I32(sp + 1352);
            if (v166 > 3) goto L_E60DC;
        }
        if ((v148 & 0xFF) == 0) goto L_E5C14;
        v166 = I32(sp + 1352);
        L_E60DC:;
        cr9 = Cmp(v166, 0);
        if (v166 > 0)
        {
            v167 = 0;
            v168 = sp + 1356;
            n26 = v166;
            do
            {
                v169 = I32(v168);
                if (v169 != 255)
                {
                    W32(sp + 2304, F2I(F32(sp + 160 + v169 * 4 + 232)));
                    v167 = v167 + I32(sp + 2304);
                }
                v168 = v168 + 4;
                n26 = n26 - 1;
            } while (n26 != 0);
        }
        else
        {
            v167 = 0;
        }
        if (v165 == 7)
        {
            if (I32(g + 12048) == 0) goto L_E6344;
            goto L_E6148;
        }
        if (v165 == 15) goto L_E6338;
        L_E6148:;
        v170 = 8;
        L_E614C:;
        if (v170 > v167)
        {
            if ((v148 & 0xFF) != 0) goto L_E6154;
            goto L_E5C14;
        }
        L_E6154:;
        if ((cr9 & 4) == 0)
        {
            v171 = 0;
            goto L_E617C;
        }
        v171 = 0;
        v172 = sp + 1408;
        n27 = v166;
        do
        {
            v173 = v172;
            v172 = v172 + 4;
            v171 = v171 + I32(v173);
            n27 = n27 - 1;
        } while (n27 != 0);
        L_E617C:;
        v174 = Div(v171, v166);
        if (v174 != 1)
        {
            if (v174 != 3)
            {
                if ((v148 & 0xFF) == 0) goto L_E5C14;
            }
        }
        W32(g + v10 * 48 + 7072, 1);
        goto L_E5C14;
        L_E61C0:;
        v175 = I32(sp + 1356);
        v176 = v175 / 9;
        v177 = v175 - v176 * 9;
        if ((uint)(v177 - 1) <= 1U) goto L_E6310;
        if (v177 == 6) goto L_E6310;
        if (v177 == 7) goto L_E6310;
        L_E6204:;
        v178 = 33;
        L_E6208:;
        v179 = rng_next(g);
        if (v179 - (int)((uint)MulHiU(v179, 0x51EB851F) >> 5) * 100 > v178) goto L_E52BC;
        goto L_E602C;
        L_E62E4:;
        if ((uint)(v184 - 2) > 4U) goto L_E6310;
        L_E62F0:;
        v178 = 66;
        goto L_E6208;
        L_E62F8:;
        cr10 = Cmp(v184, 6);
        if (v184 <= 6)
        {
            if ((cr10 & 2) != 0) goto L_E62F0;
            cr11 = Cmp(v184, 2);
            if (v184 > 2) goto L_E6318;
            if ((cr11 & 2) != 0) goto L_E62F0;
        }
        L_E6310:;
        v178 = 100;
        goto L_E6208;
        L_E6318:;
        v178 = 50;
        goto L_E6208;
        L_E6338:;
        if (I32(g + 12048) != 2) goto L_E6148;
        L_E6344:;
        v170 = 4;
        if (v166 == 2) goto L_E614C;
        v170 = 5;
        if (v166 != 3) goto L_E6148;
        goto L_E614C;
        L_E63C4:;
        cr12 = Cmp(v184, 6);
        if (v184 > 6) goto L_E62F0;
        L_E63CC:;
        if ((cr12 & 2) == 0) goto L_E6310;
        goto L_E6204;
        L_E63EC:;
        v187 = I32(g + 12048);
        if (v187 != 2) goto L_E5ECC;
        L_E63F8:;
        v188 = 1;
        v189 = I32(g + I32(sp + 2308) + 392);
        if (I32(g + 392) <= v189)
        {
            v188 = 0;
        }
        v190 = v188;
        if (I32(g + 792) > v189)
        {
            v190 = v188 + 1;
        }
        if (I32(g + 1192) > v189)
        {
            v190 = v190 + 1;
        }
        if (I32(g + 1592) > v189)
        {
            v190 = v190 + 1;
        }
        if (v190 == 0)
        {
            if (U8(sp + 1564) != 0) goto L_E52BC;
        }
        if (v147 == 7)
        {
            if (v187 != 0) goto L_E5ECC;
            goto L_E6478;
        }
        if (v147 != 15) goto L_E5ECC;
        if (v187 != 2) goto L_E5ECC;
        L_E6478:;
        if (v143 <= 0)
        {
            v191 = 0;
            v192 = 0;
            goto L_E64B0;
        }
        v191 = 0;
        v192 = 0;
        n28 = v143;
        v193 = sp + 1408;
        do
        {
            v194 = v193;
            v193 = v193 + 4;
            v192 = v192 + I32(v194 + 52);
            v191 = v191 + I32(v194) + 1;
            n28 = n28 - 1;
        } while (n28 != 0);
        L_E64B0:;
        v195 = Div(v191, v143);
        v196 = Div(v192, v143);
        v197 = ai_win_changes_place(g, (int)I64(sp + 2312), -1, v195, v196, 0);
        if ((v197 & 0xFF) != 0) goto L_E5ECC;
        if (I32(g + 12044) != 1) goto L_E52BC;
        v198 = I32(sp + 1352);
        v199 = 5;
        if (v198 != 2)
        {
            if (v198 == 3)
            {
                v199 = 6;
                goto L_E6514;
            }
            if (v198 <= 1) goto L_E52BC;
            v199 = 8;
        }
        L_E6514:;
        if (v51 < v199) goto L_E52BC;
        v148 = 1;
        v200 = ai_win_changes_place(g, (int)I64(sp + 2312), -1, v195 + 2, v196, 0);
        if ((v200 & 0xFF) != 0) goto L_E5ED0;
        goto L_E52BC;
        L_E6560:;
        if (v46 > 59) goto L_E682C;
        if (v46 <= 39) goto L_E67FC;
        L_E6570:;
        v201 = 50;
        v202 = v48 * v49 + 10;
        L_E657C:;
        v203 = v49 * v51;
        if (v202 <= v203) goto L_E6670;
        v204 = I32(g + 7812);
        if (v204 > 3) goto L_E672C;
        if (I32(g + I32(sp + 2308) + 392) > 16999) goto L_E673C;
        v201 = v201 + 30;
        v205 = U8(sp + 1564);
        L_E65B4:;
        v206 = 0;
        v207 = 0;
        n29 = 5;
        do
        {
            v208 = v207 + g;
            v207 = v207 + 4;
            v206 = v206 + (-(U8(v208 + 6723) ^ 255) < 0 ? 1 : 0);
            n29 = n29 - 1;
        } while (n29 != 0);
        if (v206 > 1)
        {
            v201 = v201 + 30;
        }
        if ((v205 & 0xFF) == 0)
        {
            v201 = v201 + 30;
        }
        v209 = rng_next(g);
        W64(sp + 2360, (long)v202);
        x1 = F64(sp + 2360);
        W64(sp + 2360, (long)(v201 * v203));
        W32(sp + 2304, F2I((float)((float)(double)I64(sp + 2360) / (float)(double)Bits(x1))));
        if (I32(sp + 2304) < v209 - (int)((uint)MulHiU(v209, 0x51EB851F) >> 5) * 100) goto L_E52BC;
        L_E6670:;
        if (I32(sp + 1348) != 1) goto L_E60A8;
        if (U8(sp + 1564) != 0)
        {
            v210 = I32(sp + 1356);
            goto L_E66C8;
        }
        v210 = I32(sp + 1356);
        if (v210 <= 26)
        {
            v211 = v210 / 9;
            v212 = v210 - v211 * 9;
            if (v212 != 0)
            {
                if (v212 != 8) goto L_E52BC;
            }
        }
        L_E66C8:;
        v213 = ai_seat_wind_tile(g, I32(g + v10 * 4 + 7224));
        if (v210 == v213) goto L_E52BC;
        v214 = I32(sp + 1356);
        v215 = ai_round_wind_tile(g);
        if (v214 != v215) goto L_E52BC;
        if (I32(sp + 1356) <= 26) goto L_E60A8;
        if (v51 != 1) goto L_E60A8;
        goto L_E52BC;
        L_E672C:;
        if (v204 == 7)
        {
            if (I32(g + 12048) == 0) goto L_E6750;
            goto L_E673C;
        }
        if (v204 == 15) goto L_E6744;
        L_E673C:;
        v205 = U8(sp + 1564);
        goto L_E65B4;
        L_E6744:;
        if (I32(g + 12048) != 2) goto L_E673C;
        L_E6750:;
        v216 = 1;
        v217 = I32(g + I32(sp + 2308) + 392);
        if (I32(g + 392) <= v217)
        {
            v216 = 0;
        }
        v218 = v216;
        if (I32(g + 792) > v217)
        {
            v218 = v216 + 1;
        }
        if (I32(g + 1192) > v217)
        {
            v218 = v218 + 1;
        }
        if (I32(g + 1592) > v217)
        {
            v218 = v218 + 1;
        }
        if (v218 != 0)
        {
            if (v218 == 2)
            {
                v201 = v201 + 20;
                v205 = U8(sp + 1564);
                goto L_E65B4;
            }
            if (v218 != 3) goto L_E673C;
            v201 = v201 + 50;
            v205 = U8(sp + 1564);
            goto L_E65B4;
        }
        v205 = U8(sp + 1564);
        v201 = v201 - 20;
        if (v205 != 0) goto L_E65B4;
        if (v51 > 3) goto L_E65B4;
        v201 = v201 - 50;
        goto L_E65B4;
        L_E67FC:;
        v201 = 30;
        v202 = v48 * v49 + 20;
        goto L_E657C;
        L_E680C:;
        if (v46 > 79) goto L_E67FC;
        if (v46 <= 69)
        {
            if (v46 > 59) goto L_E6864;
            if (v46 <= 29) goto L_E6570;
        }
        L_E682C:;
        v201 = 80;
        v202 = v48 * v49;
        goto L_E657C;
        L_E6838:;
        if (v46 > 59) goto L_E5280;
        v201 = 10;
        v202 = v48 * v49 + 25;
        if (v46 > 49) goto L_E657C;
        if (v46 > 39) goto L_E67FC;
        if (v46 <= 29) goto L_E682C;
        L_E6864:;
        v201 = 100;
        v202 = v48 * v49 - 5;
        goto L_E657C;
    }

    public static int ai_danger_final(long a1, int g, int a3, int a4, int a5, int a6, int a7, int a8)
    {
        int v1 = 0, v2 = 0, v3 = 0, n1 = 0, v4 = 0, v5 = 0, n2 = 0, v6 = 0, v7 = 0, v8 = 0, n3 = 0, v9 = 0, v10 = 0, n4 = 0;
        int v11 = 0, v12 = 0, n5 = 0, v13 = 0, n6 = 0, v14 = 0, v15 = 0, v16 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0;
        int v24 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0, v29 = 0, cr1 = 0, v30 = 0, v31 = 0, v32 = 0, n7 = 0, v33 = 0, v34 = 0, cr2 = 0;
        int v35 = 0, v36 = 0, cr3 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, n8 = 0, v41 = 0, v42 = 0, v43 = 0, v44 = 0, v45 = 0, n9 = 0;
        int v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0, v51 = 0, v52 = 0, v53 = 0, v54 = 0, v55 = 0, v56 = 0, v57 = 0, v58 = 0, v59 = 0;
        int v60 = 0, v61 = 0, v62 = 0, v63 = 0, n10 = 0, v64 = 0, v65 = 0, v67 = 0, cr4 = 0, v68 = 0, n11 = 0, v69 = 0, v70 = 0, v71 = 0;
        int v72 = 0, v73 = 0, v74 = 0, v75 = 0, v76 = 0, v77 = 0, v78 = 0;
        long v17 = 0, v66 = 0;
        double x1 = 0;
        int sp = Enter(1360);
        v1 = I32(a8 + 300);
        W64(sp + 1152, a1);
        if (v1 == 0)
        {
            v2 = 0;
            v3 = 0;
            n1 = 4;
            do
            {
                if (a3 != v2)
                {
                    if (U8(v3 + a7) != 0) goto L_E6964;
                }
                v2 = v2 + 1;
                v3 = v3 + 148;
                n1 = n1 - 1;
            } while (n1 != 0);
            if (I32(a8 + 296) > 2)
            {
                W64(sp + 1184, (long)(sp + 460));
                ai_unseen_tiles(g, a3, sp + 460, a6);
                v5 = 0;
                n2 = 34;
                do
                {
                    v6 = v5 + (sp + 868);
                    v7 = v5 + (sp + 732);
                    v5 = v5 + 4;
                    WF32(v6, 1.0);
                    W32(v7, 0);
                    n2 = n2 - 1;
                } while (n2 != 0);
                W32(sp + 128, 0);
                ai_yaku_discard_cost(g, a3, a4, a5, sp + 460, sp + 868, a8, sp + 128, sp + 732);
                v8 = 0;
                n3 = 34;
                do
                {
                    v9 = I32(v8 + (sp + 732));
                    if (v9 != 0)
                    {
                        if (v9 != 64)
                        {
                            if (!(F32(v8 + (sp + 868)) == 1.0)) goto L_E6964;
                        }
                    }
                    v8 = v8 + 4;
                    n3 = n3 - 1;
                } while (n3 != 0);
                v10 = 0;
                n4 = 34;
                do
                {
                    v11 = v10 + (sp + 188);
                    v10 = v10 + 4;
                    WF32(v11, 1.0);
                    n4 = n4 - 1;
                } while (n4 != 0);
                ai_yaku_tile_weights(g, a3, sp + 460, a8, sp + 188);
                v12 = 0;
                n5 = 34;
                goto L_E6AF4;
            }
        }
        L_E6964:;
        v4 = 255;
        L_E6968:;
        return Leave(1360, v4);
        L_E6AEC:;
        v12 = v12 + 4;
        n5 = n5 - 1;
        if (n5 == 0)
        {
            v13 = 0;
            n6 = 34;
            do
            {
                v14 = v13 + (sp + 596);
                v15 = v13 + g;
                v16 = v13 + (sp + 1004);
                v13 = v13 + 4;
                W32(v14, 0);
                W32(v16, I32(v15 + 6760));
                n6 = n6 - 1;
            } while (n6 != 0);
            v17 = 0;
            v18 = 0;
            v19 = -3;
            v20 = sp + 1016;
            W64(sp + 1160, (long)(sp + 128) + (long)(a5 * 4));
            W64(sp + 1168, (long)(sp + 1004));
            goto L_E6B94;
        }
        L_E6AF4:;
        if (F32(v12 + (sp + 188)) == 1.0) goto L_E6AEC;
        goto L_E6964;
        L_E6B7C:;
        v17 = v17 + 1;
        v18 = v18 + 4;
        v19 = v19 + 1;
        v20 = v20 + 4;
        if (v17 == 34) goto L_E6CD0;
        L_E6B94:;
        v21 = (int)v17;
        v22 = (int)v17;
        v23 = I32(v18 + (sp + 1004));
        if (v23 == 0) goto L_E6B7C;
        if (v23 > 1) goto L_E6B7C;
        if ((uint)(int)v17 > 26U)
        {
            if ((uint)((int)v17 - 27) > 3U)
            {
                W32(v18 + (sp + 596), 3);
                goto L_E6B7C;
            }
            if (a4 == (int)v17)
            {
                if (a4 != a5) goto L_E7384;
                W32((int)I64(sp + 1160) + 468, 1);
                goto L_E6B7C;
            }
            if (a5 == (int)v17) goto L_E7384;
            W32(v18 + (sp + 596), 5);
            goto L_E6B7C;
        }
        if ((int)v17 == 0) goto L_E6C58;
        if ((int)v17 == 9) goto L_E6C58;
        if ((int)v17 == 18) goto L_E6C58;
        if ((int)v17 != 8)
        {
            if ((int)v17 != 17)
            {
                if ((int)v17 != 26) goto L_E6B7C;
            }
        }
        v24 = sequence_possible((int)I64(sp + 1168), v22, 1);
        if (v24 > 1) goto L_E6B7C;
        v25 = v21 * 4;
        if (I32(sp + 128 + v25 + 868) == 0) goto L_E7470;
        if (I32(sp + 128 + v19 * 4 + 876) == 0) goto L_E6B7C;
        L_E6C44:;
        W32(v18 + (sp + 596), 6);
        goto L_E6B7C;
        L_E6C58:;
        v26 = sequence_possible(sp + 1004, v22, 0);
        if (v26 > 1) goto L_E6B7C;
        v27 = v18 + (sp + 1004);
        if (I32(v27 + 8) == 0) goto L_E73E4;
        if (I32(v20) == 0) goto L_E6B7C;
        goto L_E6C44;
        L_E6CD0:;
        v28 = 255;
        v29 = 1;
        cr1 = Cmp(255, 255);
        v30 = I32(g + a3 * 4 + 7224) - 1;
        do
        {
            v31 = v30;
            if (v30 < 0)
            {
                v31 = v30 + 4;
            }
            v32 = 255;
            n7 = 24;
            v33 = g + v31 * 400 + 480;
            goto L_E6D38;
        L_E6D20:;
            if (v34 <= 26)
            {
                v34 = 255;
            }
            v33 = v33 + 4;
            n7 = n7 - 1;
            if (n7 == 0) goto L_E6D4C;
            v32 = v34;
        L_E6D38:;
            v34 = I32(v33);
            if (v34 != 255) goto L_E6D20;
            v34 = v32;
        L_E6D4C:;
            cr2 = Cmp(v34, 255);
            if (v34 != 255)
            {
                v35 = sp + 128 + v34 * 4;
                v36 = I32(v35 + 468);
                if (v36 != 0)
                {
                    x1 = F32(v35 + 332);
                    if (x1 > 2.0 || x1 == 2.0)
                    {
                        if ((cr1 & 2) == 0)
                        {
                            if (I32(sp + 128 + v28 * 4 + 468) <= v36) goto L_E6DA0;
                        }
                        v28 = v34;
                        cr1 = cr2;
                    }
                }
            }
        L_E6DA0:;
            cr3 = Cmp(v29, 3);
            v30 = v30 - 1;
            v29 = v29 + 1;
        } while ((cr3 & 2) == 0);
        v37 = v28;
        if ((cr1 & 2) != 0) goto L_E6E40;
        L_E6DB8:;
        v38 = ai_open_riichi_seats(g, a3, sp + 132);
        if (v38 != 0)
        {
            ai_open_hand_waits(g, sp + 324, sp + 132);
            if (I32(sp + 128 + v28 * 4 + 196) != 0) goto L_E6964;
        }
        L_E6E00:;
        v39 = I32((int)I64(sp + 1152) + 4);
        if (v39 != 255)
        {
            v75 = v39 / 9;
            v76 = v39 - v75 * 9;
            if (v76 > 0)
            {
                if (v39 - 1 == v28) goto L_E6964;
            }
            if (v76 > 5) goto L_E6E10;
            if (v39 + 3 != v28) goto L_E6E10;
            goto L_E6964;
        }
        L_E6E10:;
        if (v28 == 255) goto L_E6964;
        v4 = ai_hand_slot_of_tile(g, a3, v28);
        goto L_E6968;
        L_E6E40:;
        v40 = 0;
        n8 = 34;
        v41 = 0;
        v42 = 0;
        do
        {
            v43 = I32(v42 + (sp + 596));
            if (v43 != 0)
            {
                if ((uint)v43 <= 7U)
                {
                    v44 = Shl(1, v43);
                    if (((long)v44 & 222) != 0)
                    {
                        v40 = v40 | 2;
                        goto L_E6EB4;
                    }
                    if (((long)v44 & 32) != 0)
                    {
                        if (a4 != a5)
                        {
                            if (I32(a6 + a5 * 4) <= 1)
                            {
                                v40 = v40 | 5;
                            }
                        }
                    }
                }
            L_E6EB4:;
                v41 = v41 + 1;
            }
            v42 = v42 + 4;
            n8 = n8 - 1;
        } while (n8 != 0);
        if (v41 <= 1) goto L_E7088;
        v45 = 0;
        W32(sp + 184, 0);
        W32(sp + 168, 10);
        W32(sp + 148, 8);
        W32(sp + 172, 0);
        W32(sp + 176, 0);
        W32(sp + 180, 0);
        if ((v40 & 2) == 0) goto L_E7398;
        n9 = 13;
        do
        {
            if (I32(v45 + (sp + 1004)) == 3) goto L_E7398;
            v45 = v45 + 4;
            n9 = n9 - 1;
        } while (n9 != 0);
        v46 = 20;
        v47 = 2;
        W32(sp + 172, 20);
        W32(sp + 152, 2);
        L_E6F34:;
        v48 = 0;
        if ((v40 & 1) != 0)
        {
            v49 = I32(g + 792);
            v50 = Max0(I32(g + 392));
            if (v49 < v50)
            {
                v49 = v50;
            }
            v51 = I32(g + 1192);
            if (v51 < v49)
            {
                v51 = v49;
            }
            v52 = I32(g + 1592);
            v53 = v51;
            if (v51 < v52)
            {
                v53 = v52;
            }
            if (v53 == I32(g + a5 * 400 + 392))
            {
                v46 = v46 + 20;
                v48 = 1;
                goto L_E6FA8;
            }
            v46 = v46 + 10;
            v48 = 0;
        L_E6FA8:;
            v54 = v47 * 4;
            v47 = v47 + 1;
            v55 = sp + 128 + v54;
            W32(v55 + 20, 1);
            W32(v55 + 40, v46);
        }
        if ((v40 & 4) != 0)
        {
            v56 = v46 + 20;
            if ((v48 & 0xFF) == 0)
            {
                v56 = v46 + 10;
            }
            v57 = v47 * 4;
            v47 = v47 + 1;
            v58 = sp + 128 + v57;
            W32(v58 + 20, 1);
            W32(v58 + 40, v56);
        }
        v59 = rng_next(g);
        if (v47 > -1)
        {
            v60 = v47 * 4;
            v61 = 0;
            W32(sp + 128 + v60 + 40, 100);
            v62 = v59 - (int)((uint)MulHiU(v59, 0x51EB851F) >> 5) * 100;
            if (I32(sp + 168) > v62) goto L_E73BC;
            v63 = 0;
            n10 = v47 + 1;
            goto L_E7080;
        L_E7064:;
            v61 = v63 * 4;
            if (I32(v61 + (sp + 168)) > v62) goto L_E73BC;
        L_E7080:;
            v63 = v63 + 1;
            n10 = n10 - 1;
            if (n10 != 0) goto L_E7064;
        }
        L_E7088:;
        v64 = 0;
        L_E708C:;
        v65 = 0;
        v66 = 34;
        L_E7094:;
        if ((uint)v64 <= 8U)
        {
            switch (v64)
            {
                case 0: case 1:
                    v67 = I32(v65 + (sp + 596));
                    if ((uint)v67 > 7U) goto L_E7144;
                    switch (v67)
                    {
                        case 0:
                            goto L_E7144;
                        case 1:
                            goto L_E732C;
                        case 2: case 3:
                            goto L_E7134;
                        case 4:
                            goto L_E72F0;
                        case 5:
                            goto L_E7304;
                        case 6:
                            goto L_E7318;
                        case 7:
                            goto L_E7340;
                    }
                    Leave(1360); return 0;
                case 2:
                    v73 = I32(v65 + (sp + 596));
                    if ((uint)v73 > 7U) goto L_E7144;
                    switch (v73)
                    {
                        case 0:
                            goto L_E7144;
                        case 1:
                            goto L_E7318;
                        case 2: case 3:
                            goto L_E7340;
                        case 4:
                            goto L_E7134;
                        case 5:
                            goto L_E7354;
                        case 6:
                            goto L_E72F0;
                        case 7:
                            goto L_E7304;
                    }
                    Leave(1360); return 0;
                case 3: case 5: case 6: case 7:
                    goto L_E7144;
                case 4:
                    v74 = I32(v65 + (sp + 596));
                    if ((uint)v74 > 7U) goto L_E7144;
                    switch (v74)
                    {
                        case 0:
                            goto L_E7144;
                        case 1:
                            goto L_E732C;
                        case 2: case 3:
                            goto L_E7318;
                        case 4:
                            goto L_E7134;
                        case 5:
                            goto L_E7354;
                        case 6:
                            goto L_E72F0;
                        case 7:
                            goto L_E7304;
                    }
                    Leave(1360); return 0;
                case 8:
                    v72 = I32(v65 + (sp + 596));
                    if ((uint)v72 > 7U) goto L_E7144;
                    switch (v72)
                    {
                        case 0:
                            goto L_E7144;
                        case 1:
                            goto L_E7354;
                        case 2:
                            goto L_E72F0;
                        case 3:
                            goto L_E7304;
                        case 4:
                            goto L_E7318;
                        case 5:
                            goto L_E7134;
                        case 6:
                            goto L_E7340;
                        case 7:
                            goto L_E732C;
                    }
                    Leave(1360); return 0;
            }
            Leave(1360); return 0;
        L_E7134:;
            W32(v65 + (sp + 596), 1);
        }
        L_E7144:;
        v66 = v66 + -1;
        v65 = v65 + 4;
        if (v66 != 0) goto L_E7094;
        cr4 = Cmp(v28, 255);
        v68 = 0;
        n11 = 34;
        v69 = 0;
        v70 = 0;
        goto L_E71AC;
        L_E716C:;
        if (!(F32(v70 + (int)I64(sp + 1184)) < F32(sp + 128 + v37 * 4 + 332))) goto L_E71A0;
        L_E7194:;
        v37 = v68;
        v69 = v71;
        cr4 = Cmp(v68, 255);
        L_E71A0:;
        v68 = v68 + 1;
        v70 = v70 + 4;
        n11 = n11 - 1;
        if (n11 == 0)
        {
            if ((cr4 & 2) != 0)
            {
                v28 = 255;
                goto L_E6E00;
            }
            v28 = v37;
            goto L_E6DB8;
        }
        L_E71AC:;
        v71 = I32(v70 + (sp + 596));
        if (v71 == 0) goto L_E71A0;
        if (v71 < v69) goto L_E71A0;
        if ((cr4 & 2) != 0) goto L_E7194;
        if (v68 <= 26) goto L_E716C;
        if (!(F32(v70 + (int)I64(sp + 1184)) > F32(sp + 128 + v37 * 4 + 332))) goto L_E71A0;
        goto L_E7194;
        L_E72F0:;
        W32(v65 + (sp + 596), 3);
        goto L_E7144;
        L_E7304:;
        W32(v65 + (sp + 596), 4);
        goto L_E7144;
        L_E7318:;
        W32(v65 + (sp + 596), 5);
        goto L_E7144;
        L_E732C:;
        W32(v65 + (sp + 596), 7);
        goto L_E7144;
        L_E7340:;
        W32(v65 + (sp + 596), 6);
        goto L_E7144;
        L_E7354:;
        W32(v65 + (sp + 596), 2);
        goto L_E7144;
        L_E7384:;
        W32(v18 + (sp + 596), 2);
        goto L_E6B7C;
        L_E7398:;
        v46 = 10;
        v47 = 1;
        goto L_E6F34;
        L_E73BC:;
        W32(sp + 128 + v60 + 20, 0);
        v64 = I32(sp + 128 + v61 + 20);
        goto L_E708C;
        L_E73E4:;
        if (I32(v20) == 0)
        {
            v77 = ai_find_isolated(sp + 1004, v22, 0);
            if (v77 > 4) goto L_E6C44;
            if (v77 != -1) goto L_E6B7C;
            goto L_E6C44;
        }
        if (I32(v27 + 16) != 0) goto L_E74A0;
        L_E7400:;
        W32(v18 + (sp + 596), 7);
        goto L_E6B7C;
        L_E7470:;
        if (I32(sp + 128 + v19 * 4 + 876) == 0)
        {
            v78 = ai_find_isolated((int)I64(sp + 1168), v22, 1);
            if (v78 > 3) goto L_E6B7C;
            goto L_E6C44;
        }
        if (I32(sp + 128 + v25 + 860) == 0) goto L_E7400;
        L_E74A0:;
        W32(v18 + (sp + 596), 6);
        goto L_E6B7C;
    }

    public static int ai_choose_discard(long a1, long g, int a3)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, n1 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, n2 = 0;
        int v13 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, n3 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0;
        int v26 = 0, v27 = 0, v28 = 0, v29 = 0, cr1 = 0, v30 = 0, v31 = 0, cr2 = 0, cr3 = 0, v32 = 0, n4 = 0, v33 = 0, v34 = 0, v35 = 0;
        int v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0, v43 = 0, v44 = 0, n5 = 0, cr4 = 0, v45 = 0, v46 = 0, v47 = 0;
        int v48 = 0, cr5 = 0, v49 = 0, n6 = 0, v50 = 0, v51 = 0, v52 = 0, v53 = 0, v54 = 0, v55 = 0, v56 = 0, v57 = 0, v58 = 0, v59 = 0;
        int cr6 = 0, v60 = 0, cr7 = 0, v61 = 0, cr8 = 0, v62 = 0, v63 = 0, v64 = 0, v65 = 0, v66 = 0, v67 = 0, v68 = 0, v69 = 0, v70 = 0;
        int v71 = 0, v72 = 0, v73 = 0, v74 = 0, v75 = 0, v76 = 0, cr9 = 0, v77 = 0, n7 = 0, v78 = 0, v79 = 0, v80 = 0, v81 = 0, cr10 = 0;
        int v82 = 0, cr11 = 0, v83 = 0, v84 = 0, v85 = 0, v86 = 0, cr12 = 0, v87 = 0, v88 = 0, v89 = 0, v90 = 0, v91 = 0, v92 = 0, n8 = 0;
        int v93 = 0, v94 = 0, v95 = 0, v96 = 0, v97 = 0, cr13 = 0, cr14 = 0, v98 = 0, v99 = 0, v100 = 0, v101 = 0, v102 = 0, v103 = 0, n9 = 0;
        int v104 = 0, v105 = 0, v106 = 0, v107 = 0, v108 = 0, v109 = 0, v110 = 0, v111 = 0, v112 = 0, v113 = 0, v114 = 0, v115 = 0, v116 = 0, v117 = 0;
        int v118 = 0, v119 = 0, v120 = 0, cr15 = 0, v121 = 0, v122 = 0, v123 = 0, v124 = 0, n10 = 0, v125 = 0, v126 = 0, n11 = 0, v127 = 0, v128 = 0;
        int v129 = 0, v130 = 0, v131 = 0, v132 = 0, v133 = 0, v134 = 0, v135 = 0, v136 = 0, n12 = 0, v137 = 0, v138 = 0, v139 = 0, v140 = 0, v141 = 0;
        int v142 = 0, n13 = 0, cr16 = 0, v143 = 0, v144 = 0, v145 = 0, v146 = 0, v147 = 0, v148 = 0, n14 = 0, v149 = 0, v150 = 0, cr17 = 0, v151 = 0;
        int n15 = 0, v152 = 0, v153 = 0, v154 = 0, v155 = 0, v156 = 0, v157 = 0, v158 = 0, v159 = 0, n16 = 0, cr18 = 0, v160 = 0, v161 = 0, n17 = 0;
        int v162 = 0, v163 = 0, v164 = 0, v165 = 0, n18 = 0, v166 = 0, v167 = 0, v168 = 0, n19 = 0, v169 = 0, v170 = 0, v171 = 0, v172 = 0, v173 = 0;
        int v174 = 0, v175 = 0, cr19 = 0, v176 = 0, cr20 = 0, v177 = 0, v178 = 0, v179 = 0, v180 = 0, cr21 = 0, n20 = 0, v181 = 0, v182 = 0, v183 = 0;
        int cr22 = 0, v184 = 0, v185 = 0, v186 = 0, v187 = 0, v188 = 0, n21 = 0, v189 = 0, v190 = 0, v191 = 0, cr23 = 0, cr24 = 0, v192 = 0, n22 = 0;
        int v193 = 0, v194 = 0, v195 = 0, n23 = 0, v196 = 0, v197 = 0, v198 = 0, cr25 = 0, v199 = 0, v200 = 0, v201 = 0, v202 = 0, n24 = 0, v203 = 0;
        int v204 = 0, v205 = 0, v206 = 0, v207 = 0, v208 = 0, v209 = 0, v210 = 0, v211 = 0, v212 = 0, cr26 = 0, cr27 = 0, v213 = 0, v214 = 0, v215 = 0;
        int n25 = 0, v216 = 0, v217 = 0, v218 = 0, cr28 = 0, cr29 = 0, v219 = 0, v220 = 0, v221 = 0, v222 = 0, v223 = 0, v224 = 0, v225 = 0, v226 = 0;
        int v227 = 0, v228 = 0, v229 = 0, v230 = 0, v231 = 0, v232 = 0, v233 = 0, v234 = 0, v235 = 0, v236 = 0, v237 = 0, v238 = 0, v239 = 0, v240 = 0;
        int v241 = 0, v242 = 0, n26 = 0, v243 = 0, v244 = 0, n27 = 0, v245 = 0, v246 = 0, v247 = 0, v248 = 0, n28 = 0, cr30 = 0, v249 = 0, v250 = 0;
        int v251 = 0, n29 = 0, v252 = 0, v253 = 0, v254 = 0, v255 = 0, v256 = 0, n30 = 0, v257 = 0, v258 = 0, v259 = 0, v260 = 0, n31 = 0, v261 = 0;
        int v262 = 0, v263 = 0, v264 = 0, v265 = 0, v266 = 0, v267 = 0, v268 = 0, cr31 = 0, v269 = 0, v270 = 0, v271 = 0, v272 = 0, v273 = 0, v274 = 0;
        int v275 = 0, v276 = 0, v277 = 0, v278 = 0, v279 = 0, n32 = 0, v280 = 0, v281 = 0, v282 = 0, v283 = 0, v284 = 0, v285 = 0, v286 = 0, v287 = 0;
        int n33 = 0, v288 = 0, v289 = 0, v290 = 0, v291 = 0, v292 = 0, cr32 = 0, cr33 = 0, v293 = 0, v294 = 0, v295 = 0, v296 = 0, v297 = 0, v298 = 0;
        int v299 = 0, n34 = 0, v300 = 0, v301 = 0, v302 = 0, n35 = 0, v303 = 0, v304 = 0, v305 = 0, n36 = 0, v306 = 0, v307 = 0, v308 = 0, v309 = 0;
        int v310 = 0, v311 = 0, n37 = 0, v312 = 0, v313 = 0, v314 = 0, v315 = 0, v316 = 0, n38 = 0, v317 = 0, v318 = 0, v319 = 0, cr34 = 0, v320 = 0;
        int v321 = 0, v322 = 0, v323 = 0, v324 = 0, v325 = 0, v326 = 0, v327 = 0, v328 = 0, cr35 = 0, v329 = 0, v330 = 0, n39 = 0, v331 = 0, v332 = 0;
        int v333 = 0, v334 = 0, v335 = 0, v336 = 0, n40 = 0, v337 = 0, v338 = 0, v339 = 0, v340 = 0, v341 = 0, n41 = 0, v342 = 0, v343 = 0, v344 = 0;
        int v345 = 0, v346 = 0, v347 = 0, v348 = 0, v349 = 0, v350 = 0, n42 = 0, v351 = 0, v352 = 0, v353 = 0, v354 = 0, v355 = 0, v356 = 0, v357 = 0;
        int v358 = 0, v359 = 0, v360 = 0, v361 = 0, v362 = 0, v363 = 0, v364 = 0, n43 = 0, v365 = 0, v366 = 0, v367 = 0, v368 = 0, v369 = 0, cr36 = 0;
        int v370 = 0, v371 = 0, v372 = 0, v373 = 0, n44 = 0, v374 = 0, v375 = 0, v376 = 0, v377 = 0, v378 = 0, v379 = 0, v380 = 0, cr37 = 0, v381 = 0;
        int v382 = 0, v383 = 0, v384 = 0, v385 = 0, n45 = 0, v386 = 0, v387 = 0, v388 = 0, v389 = 0, v390 = 0, v391 = 0, v392 = 0, v393 = 0, v394 = 0;
        int v395 = 0, cr38 = 0, v396 = 0, v397 = 0, n46 = 0, v398 = 0, v399 = 0, v400 = 0, v401 = 0;
        double x1 = 0, x2 = 0, x3 = 0, x4 = 0, x5 = 0, x6 = 0, x7 = 0, x8 = 0, x9 = 0, x10 = 0, x11 = 0, x12 = 0, x13 = 0, x14 = 0;
        double x15 = 0, x16 = 0, x17 = 0, x18 = 0, x19 = 0, x20 = 0, x21 = 0, x22 = 0, x23 = 0, x24 = 0, x25 = 0, x26 = 0, x27 = 0, x28 = 0;
        double x29 = 0, x30 = 0, x31 = 0, x32 = 0, x33 = 0, x34 = 0;
        int sp = Enter(4208);
        v1 = a3 * 16;
        W64(sp + 3784, g);
        W64(sp + 3776, a1);
        hand_count_kinds((int)g, a3, 1);
        v2 = a3 * 64;
        ai_count_own_discards((int)g, sp + 924);
        W32(sp + 3772, (int)I64(sp + 3776));
        v3 = (int)g + (v2 - v1) + 7024;
        v4 = I32(v3 + 16);
        if (v4 == 1) goto L_E8BA8;
        if (v4 == 2) goto L_E8794;
        v5 = ai_seat_wind_tile((int)g, I32((int)g + a3 * 4 + 7224));
        W32(sp + 3768, v5);
        v6 = ai_round_wind_tile((int)g);
        v7 = 0;
        W32(sp + 3764, v6);
        n1 = 34;
        do
        {
            v8 = v7 + (sp + 1468);
            v7 = v7 + 4;
            WF32(v8, 1.0);
            n1 = n1 - 1;
        } while (n1 != 0);
        WF32(sp + 1604, 0.0);
        WF32(sp + 1608, 0.0);
        W32(sp + 1344, 0);
        W32(sp + 1332, 0);
        W32(sp + 1336, 0);
        W32(sp + 1340, 0);
        W32(sp + 1060, -1);
        W32(sp + 1064, -1);
        W32(sp + 1068, -1);
        WF32(sp + 1612, 0.0);
        W32(sp + 1072, -1);
        WF32(sp + 1616, 0.0);
        v9 = dealer_seat((int)g);
        v10 = v9 * 4;
        W32(sp + 3832, v10);
        v11 = I32(sp + 128 + v10 + 1204);
        W32(sp + 144, -1);
        W32(sp + 132, -1);
        W32(sp + 3760, v11 + 20);
        W32(sp + 136, -1);
        W32(sp + 140, -1);
        ai_unseen_tiles((int)g, a3, sp + 1604, sp + 924);
        v12 = 0;
        n2 = 34;
        do
        {
            v13 = (int)g + v12;
            v14 = v12 + (sp + 2284);
            v15 = v12 + (sp + 1468);
            v12 = v12 + 4;
            v16 = I32(v13 + 6760);
            WF32(v15, 0.0);
            W32(v14, v16);
            n2 = n2 - 1;
        } while (n2 != 0);
        v17 = 0;
        v18 = 0;
        W64(sp + 3856, (long)(sp + 132));
        L_E772C:;
        W32(v18 + (int)I64(sp + 3856), -1);
        if (a3 == v17) goto L_E7A08;
        melds_parse((int)g, v17, sp + 272);
        v19 = ai_seat_wind_tile((int)g, I32(v18 + (int)g + 7224));
        W32(sp + 3752, v19);
        v20 = ai_round_wind_tile((int)g);
        v21 = 0;
        n3 = 34;
        W32(sp + 3756, v20);
        do
        {
            v22 = v21 + (sp + 1876);
            v21 = v21 + 4;
            W32(v22, 0);
            n3 = n3 - 1;
        } while (n3 != 0);
        v23 = 0;
        v24 = 40;
        v25 = 0;
        v26 = 0;
        v27 = (int)g + v17 * 400 + 480;
        L_E77C8:;
        v28 = v27;
        v27 = v27 + 4;
        v29 = I32(v28);
        cr1 = Cmp(v29, 127);
        if ((uint)(v29 - 254) <= 1U) goto L_E783C;
        v25 = v25 + 1;
        if ((cr1 & 4) != 0)
        {
            v29 = v29 - 128;
            v23 = 1;
        }
        v30 = ai_is_dora((int)g, v29);
        v31 = sp + 128 + v29 * 4;
        cr2 = Cmp(v23, 1);
        if ((v30 & 0xFF) != 0) goto L_E878C;
        if ((I32(v28 + 3200) & 256) != 0) goto L_E878C;
        L_E782C:;
        W32(v31 + 1748, I32(v31 + 1748) + 1);
        if ((cr2 & 2) != 0) goto L_E7848;
        L_E783C:;
        cr3 = Cmp(v24, 63);
        v24 = v24 + 1;
        if ((cr3 & 2) == 0) goto L_E77C8;
        L_E7848:;
        if (U8(sp + 272) == 0)
        {
            if (v25 <= 7)
            {
                if ((v26 & 0xFF) != 0) goto L_E785C;
                goto L_E7A08;
            }
        }
        L_E785C:;
        v32 = I32(sp + 376);
        n4 = v32;
        v33 = 0;
        v34 = -1;
        v35 = sp + 296;
        if (v32 <= 0)
        {
            v33 = 0;
            v34 = -1;
            goto L_E78EC;
        }
        L_E788C:;
        v36 = v35;
        v37 = I32(v35);
        if (v37 == 255) goto L_E78E4;
        if (v37 > 26) goto L_E78E4;
        if ((uint)(v37 + 8) <= 16U) goto L_E88AC;
        v38 = v37 >> 31;
        if ((uint)(I32(v36 + 8) - 72) <= 8U) goto L_E88AC;
        L_E78C4:;
        v33 = 1;
        v39 = (MulHi(v37, 0x38E38E39) >> 1) - v38;
        if (v34 == -1) goto L_E88DC;
        L_E78DC:;
        if (v34 != v39) goto L_E7A08;
        L_E78E4:;
        v35 = v35 + 16;
        n4 = n4 - 1;
        if (n4 != 0) goto L_E788C;
        L_E78EC:;
        if (v32 <= 2) goto L_E88E4;
        if (v34 == -1) goto L_E88E4;
        v40 = v34;
        if (v33 != 1) goto L_E88E4;
        L_E7908:;
        v41 = a3 - 1;
        if (v41 < 0)
        {
            v41 = 3;
        }
        v42 = v40 * 9;
        v43 = 0;
        v44 = 0;
        n5 = 34;
        cr4 = Cmp(v41, v17);
        L_E7964:;
        v45 = I32(v44 + (sp + 2284));
        if (v45 != 0)
        {
            if (v43 > 26)
            {
                x17 = F32(v44 + (sp + 1604));
                if (x17 > 0.0)
                {
                    if (v43 > 30) goto L_E8E64;
                    if (v43 == I32(sp + 3756)) goto L_E8E64;
                    if (v43 == I32(sp + 3752)) goto L_E8E1C;
                }
                W32(sp + 3744, F2I(x17));
                v227 = 4 - (v45 + I32(sp + 3744));
                if (v227 != 0) goto L_E8E3C;
                v228 = v44 + (sp + 1468);
                WF32(v228, (float)(F32(v228) + 3.0));
                goto L_E79FC;
            }
            if (v43 >= v42)
            {
                if (v43 <= v42 + 8)
                {
                    if ((cr4 & 2) == 0) goto L_E8EE4;
                    v46 = v43 / 9;
                    x1 = F32(v44 + (sp + 1604));
                    v47 = v43 - v46 * 9;
                    if (v47 != 2)
                    {
                        if (v47 != 6)
                        {
                            W32(sp + 3744, F2I(x1));
                            if (v45 + I32(sp + 3744) != 4) goto L_E9010;
                        }
                    }
                    v48 = v44 + (sp + 1468);
                    WF32(v48, (float)(F32(v48) + 3.5));
                }
            }
        }
        L_E79FC:;
        v43 = v43 + 1;
        v44 = v44 + 4;
        n5 = n5 - 1;
        if (n5 != 0) goto L_E7964;
        L_E7A08:;
        cr5 = Cmp(v17, 3);
        v18 = v18 + 4;
        v17 = v17 + 1;
        if ((cr5 & 2) == 0) goto L_E772C;
        v49 = 0;
        n6 = 34;
        do
        {
            v50 = v49 + (sp + 1468);
            v49 = v49 + 4;
            if (F32(v50) == 0.0)
            {
                WF32(v50, 1.0);
            }
            n6 = n6 - 1;
        } while (n6 != 0);
        v51 = 0;
        v52 = 0;
        v53 = 0;
        W32(sp + 128 + I32(sp + 3832) + 1204, I32(sp + 3760));
        L_E7A6C:;
        v54 = v51;
        v55 = 40;
        v56 = 0;
        v57 = (int)g + v52 * 400 + 480;
        L_E7A84:;
        do
        {
            v58 = v57;
            v51 = I32(v57);
            v59 = v51;
            cr6 = Cmp(v51, 127);
            if (v51 == 255)
            {
                cr27 = Cmp(v55, 63);
                v51 = v54;
                v57 = v57 + 4;
                v54 = v54;
                v55 = v55 + 1;
                if ((cr27 & 2) == 0) goto L_E7A84;
                goto L_E7AD8;
            }
            if ((cr6 & 4) != 0) goto L_E8A50;
            v60 = ai_is_dora((int)g, v59);
            if ((v60 & 0xFF) != 0) goto L_E89F4;
            if ((I32(v58 + 3200) & 256) != 0) goto L_E89F4;
            cr7 = Cmp(v55, 63);
            v54 = v51;
            v57 = v57 + 4;
            v55 = v55 + 1;
        } while ((cr7 & 2) == 0);
        L_E7AD8:;
        if (v56 == 1) goto L_E8AA8;
        L_E7AE0:;
        if (I32(v53 + (int)I64(sp + 3856)) != -1)
        {
            v61 = v53 + (sp + 1332);
            W32(v61, I32(v61) + 40);
        }
        cr8 = Cmp(v52, 3);
        v53 = v53 + 4;
        v52 = v52 + 1;
        if ((cr8 & 2) == 0) goto L_E7A6C;
        v62 = 0;
        v63 = 0;
        v64 = 0;
        v65 = 400;
        W64(sp + 3880, (long)(sp + 1332));
        do
        {
            melds_parse((int)g, v62, sp + 164);
            if (U8(sp + 164) != 0)
            {
                v66 = I32(sp + 268);
                if (v66 > 0)
                {
                    v67 = 1;
                    v68 = sp + 252;
                    v69 = v64 + (int)I64(sp + 3856);
                    v70 = sp + 180;
                    do
                    {
                        v71 = v70;
                        if (I32(v68) != 1)
                        {
                            v72 = I32(v71 + 8);
                            W64(sp + 3872, (long)(sp + 1332));
                            v73 = ai_is_dora((int)g, v72);
                            v74 = v64 + (int)I64(sp + 3872);
                            if ((v73 & 0xFF) == 0)
                            {
                                v66 = I32(sp + 268);
                                goto L_E7BD4;
                            }
                            v66 = I32(sp + 268);
                            W32(v74, I32(v74) + 80);
                        }
                    L_E7BD4:;
                        v75 = v67;
                        v76 = v64 + (sp + 1332);
                        v70 = v70 + 16;
                        v68 = v68 + 4;
                        v67 = v67 + 1;
                        cr9 = Cmp(v75, v66);
                        if (I32(v69) != -1)
                        {
                            W32(v76, I32(v76) + 20);
                        }
                    } while ((cr9 & 8) != 0);
                }
                v77 = (int)g + v65;
                n7 = 20;
                v78 = 20;
                goto L_E7C44;
            L_E7C2C:;
                v51 = 1;
                v63 = 0;
                if (v79 % 16 == 1)
                {
                    v51 = 0;
                }
            L_E7C38:;
                v78 = v78 + 1;
                v77 = v77 + 4;
                n7 = n7 - 1;
                if (n7 == 0) goto L_E7CD0;
            L_E7C44:;
                do
                {
                    v80 = v77;
                    v81 = v78 >> 31;
                    v79 = I32(v77);
                    if (v79 == 255) goto L_E7C38;
                    cr10 = Cmp(v51, 1);
                    v82 = (MulHi(v78, 0x66666667) >> 1) - v81;
                    if (v78 == v82 * 5) goto L_E7C2C;
                    if ((cr10 & 2) == 0) goto L_E7C38;
                    cr11 = Cmp(v63, 2);
                    if ((I32(v80 + 3200) & 256) == 0) goto L_E7C38;
                    v63 = v63 + 1;
                    v83 = v64 + (int)I64(sp + 3880);
                    if ((cr11 & 2) == 0) goto L_E7C38;
                    v78 = v78 + 1;
                    v77 = v77 + 4;
                    W32(v83, I32(v83) + 80);
                    n7 = n7 - 1;
                } while (n7 != 0);
            L_E7CD0:;
                v84 = I32(sp + 168);
                if (v84 > 1)
                {
                    if (v66 == v84)
                    {
                        W64(sp + 3872, (long)(sp + 1332));
                        v232 = v64 + (sp + 1332);
                        W32(v232, I32(v232) + 40);
                    }
                }
                v51 = v84 + (I32(sp + 176) + I32(sp + 172));
                if (v51 == 4)
                {
                    v225 = v64 + (sp + 1332);
                    W32(v225, I32(v225) - 30);
                    goto L_E7D1C;
                }
                if (v51 > 0)
                {
                    v85 = v64 + (sp + 1332);
                    W32(v85, I32(v85) + 20);
                }
            }
        L_E7D1C:;
            if (I32(v64 + (sp + 1060)) != -1)
            {
                v86 = v64 + (sp + 1332);
                W32(v86, I32(v86) + 90);
            }
            cr12 = Cmp(v62, 3);
            v65 = v65 + 400;
            v64 = v64 + 4;
            v62 = v62 + 1;
        } while ((cr12 & 2) == 0);
        v87 = 0;
        v88 = I32(sp + 1336);
        v89 = 0;
        W32(sp + 148, I32(sp + 1332));
        W32(sp + 152, v88);
        v90 = I32(sp + 1344);
        W32(sp + 156, I32(sp + 1340));
        W32(sp + 160, v90);
        L_E7D8C:;
        v91 = I32(v89 + (sp + 1060));
        if (v91 == -1) goto L_E7E20;
        if (I32(v89 + (sp + 148)) <= 99) goto L_E7E20;
        v92 = 0;
        n8 = 34;
        do
        {
            v93 = v92 + (sp + 1740);
            v92 = v92 + 4;
            W32(v93, 0);
            n8 = n8 - 1;
        } while (n8 != 0);
        ai_safety_from_discards((int)g, v87, sp + 1740);
        v94 = 0;
        v95 = 0;
        v96 = 0;
        v97 = 0;
        L_E7DF8:;
        if (I32(v96 + (sp + 1060)) == -1)
        {
            v215 = v91 + 1;
            if (v215 > 63) goto L_E7E0C;
            n25 = 64 - v215;
            v216 = (int)g + (v97 + v215) * 4 + 320;
            goto L_E8B10;
        }
        L_E7E0C:;
        cr13 = Cmp(v94, 3);
        v97 = v97 + 100;
        v96 = v96 + 4;
        v94 = v94 + 1;
        if ((cr13 & 2) == 0) goto L_E7DF8;
        L_E7E20:;
        cr14 = Cmp(v87, 3);
        v89 = v89 + 4;
        v87 = v87 + 1;
        if ((cr14 & 2) == 0) goto L_E7D8C;
        v98 = (int)g + 392;
        v99 = 0;
        v100 = sp + 2424;
        L_E7E40:;
        v101 = v100 - 4;
        v102 = v100;
        v103 = 0;
        n9 = 34;
        WF32(v100, 100.0);
        W8(v101, 0);
        WF32(v100 + 4, 0.0);
        do
        {
            v104 = v101 + v103;
            v103 = v103 + 4;
            WF32(v104 + 12, 0.0);
            n9 = n9 - 1;
        } while (n9 != 0);
        if (a3 == v99) goto L_E801C;
        x2 = 0.0;
        x3 = 100.0;
        v105 = I32(v99 * 4 + (sp + 1332));
        if (v105 <= 79) goto L_E8000;
        if (v105 <= 119)
        {
            if (v105 > 109)
            {
                v106 = I32(0x326674);
                goto L_E7EC0;
            }
            if (v105 <= 99)
            {
                if (v105 > 89)
                {
                    v106 = I32(0x32667C);
                    goto L_E7EC0;
                }
                v106 = I32(3303040);
                goto L_E7EC0;
            }
            v106 = I32(0x326678);
            goto L_E7EC0;
        }
        v106 = I32(0x326670);
        L_E7EC0:;
        v107 = 0;
        v108 = a3 * 400;
        v109 = I32((int)g + v108 + 392);
        v110 = v109 / 1000;
        if (v110 >= 0)
        {
            v107 = 150;
            if (v110 <= 49)
            {
                v107 = v110 * 3;
            }
        }
        v111 = v106 + v107;
        v112 = I32(v98);
        v113 = (sbyte)U8(v111 + 2);
        v114 = (sbyte)U8(v111);
        v115 = (sbyte)U8(v111 + 1);
        if (v112 - 3000 < v109)
        {
            if (v109 < v112)
            {
                v226 = v114 + v113;
                W64(sp + 3864, (long)v226);
                W32(sp + 3744, F2I((float)((float)(double)I64(sp + 3864) * 0.5)));
                v114 = v226 + I32(sp + 3744);
                if (v114 > 100)
                {
                    v114 = 100;
                }
                v113 = 0;
                v115 = v115 - (v114 - v226);
                if (v115 >= 0) goto L_E7F40;
                v115 = 0;
            }
        }
        L_E7F40:;
        if (v109 - 3000 < v112) goto L_E8BB0;
        W64(sp + 3864, (long)v115);
        x4 = (float)(double)I64(sp + 3864);
        L_E7F60:;
        v116 = dealer_seat((int)g);
        if (v116 == v99) goto L_E8C38;
        L_E7F74:;
        v117 = I32(v98);
        v118 = I32((int)g + v108 + 392);
        if (v118 - 10000 >= v117) goto L_E8A3C;
        if (v118 - 8100 <= v117) goto L_E8A3C;
        x5 = 0.20000000298023224;
        L_E7FA0:;
        W32(sp + 3744, F2I((float)(x5 * x4)));
        v119 = v115 + I32(sp + 3744);
        if (v119 > 100)
        {
            v119 = 100;
        }
        v120 = v114 + v113 - (v119 - v115);
        if (v120 < 0)
        {
            x3 = 0.0;
            W64(sp + 3864, (long)v119);
            x2 = (float)(double)I64(sp + 3864);
            goto L_E8000;
        }
        W64(sp + 3864, (long)v120);
        x6 = F64(sp + 3864);
        W64(sp + 3864, (long)v119);
        x3 = (float)(double)Bits(x6);
        x2 = (float)(double)I64(sp + 3864);
        L_E8000:;
        WF32(v102 + 4, x2);
        WF32(v102, x3);
        if (!(x3 == 100.0))
        {
            W8(v101, 1);
            goto L_E801C;
        }
        W8(v101, 0);
        L_E801C:;
        cr15 = Cmp(v99, 3);
        v100 = v100 + 148;
        v98 = v98 + 400;
        v99 = v99 + 1;
        if ((cr15 & 2) == 0) goto L_E7E40;
        v121 = I32((int)I64(sp + 3776));
        if (v121 != 255) goto L_E87BC;
        v122 = I32(sp + 3768);
        v123 = I32(sp + 3764);
        W64(sp + 3824, (long)v122);
        W64(sp + 3888, (long)(sp + 3012));
        W64(sp + 3816, (long)v123);
        ai_shanten((int)g, a3, sp + 3012, sp + 924, v122, v123);
        v124 = 0;
        n10 = 34;
        do
        {
            v125 = v124 + (sp + 1468);
            v126 = v124 + (sp + 3012);
            v124 = v124 + 4;
            WF32(v126 + 580, F32(v125));
            n10 = n10 - 1;
        } while (n10 != 0);
        if (I32((int)I64(sp + 3784) + 7244) <= 23)
        {
            if (I32(sp + 3312) == 0)
            {
                v121 = ai_danger_final((long)(uint)I32(sp + 3772), (int)g, a3, (int)I64(sp + 3824), (int)I64(sp + 3816), sp + 924, sp + 2420, sp + 3012);
                if (v121 != 255) goto L_E87BC;
            }
        }
        W64(sp + 3896, (long)(sp + 1740));
        ai_unseen_tiles((int)g, a3, sp + 1740, sp + 924);
        W64(sp + 3872, (long)(sp + 1332));
        n11 = 34;
        v127 = 0;
        do
        {
            v128 = v127 + (sp + 652);
            v129 = v127 + (int)I64(sp + 3872);
            v130 = v127 + (sp + 2012);
            v131 = v127 + (sp + 516);
            WF32(v127 + (sp + 1604), 1.0);
            v127 = v127 + 4;
            W32(v128, 0);
            WF32(v130, 1.0);
            W32(v129, 0);
            W32(v131, 0);
            n11 = n11 - 1;
        } while (n11 != 0);
        v132 = I32(sp + 3312);
        if (v132 == 1) goto L_E96F8;
        if (v132 == 2)
        {
            v350 = 0;
            n42 = 34;
            do
            {
                v351 = v350 + (int)g;
                v352 = v350 + (sp + 2012);
                v353 = v350 + (int)I64(sp + 3872);
                v350 = v350 + 4;
                v354 = I32(v351 + 6760);
                WF32(v352, 1.0);
                W32(v353, v354);
                n42 = n42 - 1;
            } while (n42 != 0);
            if (I32(sp + 3012) > 0)
            {
                v355 = (int)I64(sp + 3888);
                v356 = 0;
                v357 = 0;
                do
                {
                    v358 = v355 + v357;
                    v359 = (int)I64(sp + 3872);
                    v360 = (int)I64(sp + 3872);
                    v356 = v356 + 1;
                    v357 = v357 + 12;
                    v361 = I32(v358 + 4);
                    W32(v361 * 4 + v359, I32(v361 * 4 + v359) - 1);
                    v362 = I32(v358 + 8);
                    W32(v362 * 4 + v360, I32(v362 * 4 + v360) - 1);
                    v363 = I32(v358 + 12);
                    W32(v363 * 4 + v360, I32(v363 * 4 + v360) - 1);
                } while (I32(sp + 3012) > v356);
            }
            v364 = 0;
            n43 = 34;
            v365 = 0;
            goto L_E9CC4;
        }
        if (v132 != 0)
        {
            x7 = 15.0;
            W64(sp + 3800, (long)(sp + 380));
            goto L_E81C0;
        }
        v133 = dealer_seat((int)g);
        if (a3 != v133) goto L_E9914;
        if (I32((int)I64(sp + 3784) + 7244) <= 49) goto L_E9914;
        L_E8194:;
        v134 = (int)I64(sp + 3824);
        v135 = (int)I64(sp + 3816);
        W64(sp + 3800, (long)(sp + 380));
        ai_discard_values_all(a3, sp + 1332, sp + 2012, sp + 1740, v134, v135, sp + 3012);
        x7 = 15.0;
        L_E81C0:;
        v136 = 0;
        n12 = 34;
        do
        {
            v137 = v136 + (int)g;
            v138 = v136 + (sp + 652);
            v139 = v136 + (sp + 1060);
            v136 = v136 + 4;
            v140 = I32(v137 + 6760);
            WF32(v138, 0.0);
            W32(v139, v140);
            n12 = n12 - 1;
        } while (n12 != 0);
        x8 = 0.0;
        v141 = 0;
        v142 = 0;
        n13 = 4;
        do
        {
            cr16 = Cmp(a3, v141);
            v143 = sp + 2420 + v142;
            v141 = v141 + 1;
            v142 = v142 + 148;
            if ((cr16 & 2) == 0)
            {
                x8 = (float)(x8 + F32(v143 + 8));
            }
            n13 = n13 - 1;
        } while (n13 != 0);
        v144 = 0;
        W32(sp + 3748, 0);
        W64(sp + 3904, (long)(sp + 2420));
        W64(sp + 3912, (long)(sp + 1304));
        W64(sp + 3792, (long)(sp + 2148));
        W64(sp + 3920, (long)(sp + 1876));
        W32(sp + 3836, (int)g);
        W32(sp + 3840, 0);
        W32(sp + 3844, 0);
        L_E829C:;
        if (a3 == I32(sp + 3748)) goto L_E9040;
        if (U8(v144 + (int)I64(sp + 3904)) == 0) goto L_E9040;
        v145 = 40;
        v146 = -1;
        v147 = -1;
        v148 = (int)g + I32(sp + 3844) + 480;
        n14 = 24;
        do
        {
            v149 = v148;
            v148 = v148 + 4;
            v150 = I32(v149);
            if (v150 != 255)
            {
                v147 = v145;
                if (v150 > 127)
                {
                    v146 = v145;
                }
            }
            v145 = v145 + 1;
            n14 = n14 - 1;
        } while (n14 != 0);
        cr17 = Cmp(v146, -1);
        if (v146 != -1)
        {
            v147 = v146;
        }
        v151 = 0;
        n15 = 34;
        do
        {
            v152 = v151 + (sp + 1196);
            v151 = v151 + 4;
            W32(v152, 0);
            n15 = n15 - 1;
        } while (n15 != 0);
        v153 = 0;
        L_E8344:;
        do
        {
            v154 = v147 - v153;
            if (v154 > 39)
            {
                v155 = I32((int)g + (I32(sp + 3840) + v154) * 4 + 320);
                if (v155 != 255)
                {
                    if (v155 > 127)
                    {
                        v155 = v155 - 128;
                    }
                    if (v155 <= 26)
                    {
                        ai_suit_neighbours(v155, sp + 1196, 6.0);
                        goto L_E83E8;
                    }
                    v156 = v155 * 4;
                    v157 = (int)I64(sp + 3896);
                    if (F32(v156 + v157) == 3.0)
                    {
                        v158 = 27;
                        v159 = (int)I64(sp + 3912);
                        n16 = 7;
                        do
                        {
                            cr18 = Cmp(v155, v158);
                            v158 = v158 + 1;
                            if ((cr18 & 2) == 0)
                            {
                                v160 = v159;
                                if (F32(v156 + v157) == 4.0)
                                {
                                    WF32(v160, (float)(F32(v160) + 3.0));
                                }
                            }
                            v159 = v159 + 4;
                            n16 = n16 - 1;
                        } while (n16 != 0);
                    }
                L_E83E8:;
                    if (v153 == 0)
                    {
                        v153 = 1;
                        ai_safety_suji(v155, sp + 1196, 3.0);
                        goto L_E8344;
                    }
                }
            }
            v153 = v153 + 1;
        } while (v153 <= 2);
        v161 = 0;
        n17 = 34;
        do
        {
            v162 = v161 + (sp + 2148);
            v161 = v161 + 4;
            WF32(v162, 0.0);
            n17 = n17 - 1;
        } while (n17 != 0);
        v163 = (int)I64(sp + 3896);
        v164 = (int)I64(sp + 3792);
        W64(sp + 3808, (long)I32(sp + 3748));
        ai_threat_scan((int)g, a3, v163, sp + 1060, v164);
        ai_safety_from_discards((int)g, (int)I64(sp + 3808), (int)I64(sp + 3792));
        v165 = 0;
        n18 = 27;
        do
        {
            v166 = v165 + (sp + 2148);
            v167 = v165 + (sp + 1196);
            v165 = v165 + 4;
            if (F32(v166) == 0.0)
            {
                x9 = F32(v167);
                if (x9 == 0.0)
                {
                    WF32(v167, (float)(x9 + 4.0));
                }
            }
            n18 = n18 - 1;
        } while (n18 != 0);
        v168 = 0;
        n19 = 5;
        do
        {
            v169 = v168 + (int)g;
            v168 = v168 + 4;
            v170 = U8(v169 + 6723);
            v171 = sp + 128 + (v170 & 255) * 4;
            if (v170 != 255)
            {
                WF32(v171 + 1068, (float)(F32(v171 + 1068) + 5.0));
            }
            n19 = n19 - 1;
        } while (n19 != 0);
        if (v147 > 40)
        {
            v172 = 40;
            v173 = v147 - 3;
            v174 = (int)g + I32(sp + 3844) + 480;
            do
            {
                v175 = v172 - 39;
                cr19 = Cmp(v173, v172);
                v172 = v172 + 1;
                v176 = I32(v174);
                v174 = v174 + 4;
                cr20 = Cmp(v176, 127);
                if (v176 != 255)
                {
                    if ((cr19 & 2) != 0) goto L_E8560;
                    W64(sp + 3864, (long)v175);
                    x10 = F64(sp + 3864);
                    if ((cr20 & 4) != 0)
                    {
                        v176 = v176 - 128;
                    }
                    ai_suit_neighbours(v176, sp + 1196, (float)((float)(double)Bits(x10) * 0.4000000059604645));
                }
            } while (v147 != v172);
        }
        L_E8560:;
        v177 = sp + 1848;
        v178 = (int)I64(sp + 3912);
        do
        {
            v179 = v177;
            v180 = v178;
            v177 = v177 + 4;
            v178 = v178 + 4;
            x11 = F32(v179);
            cr21 = Cmp(v177, (int)I64(sp + 3920));
            if (x11 == 3.0)
            {
                WF32(v180, (float)(F32(v180) + 1.5));
                x11 = F32(v179);
            }
            if (x11 < 2.0 || x11 == 2.0)
            {
                WF32(v180, (float)(F32(v180) + 0.800000011920929));
            }
        } while ((cr21 & 2) == 0);
        n20 = 24;
        v181 = (int)g + I32(sp + 3844) + 480;
        do
        {
            v182 = v181;
            v181 = v181 + 4;
            v183 = I32(v182);
            cr22 = Cmp(v183, 127);
            if (v183 != 255)
            {
                if ((cr22 & 4) != 0)
                {
                    v183 = v183 - 128;
                }
                W32(sp + 128 + v183 * 4 + 1068, 0);
            }
            n20 = n20 - 1;
        } while (n20 != 0);
        if ((cr17 & 2) == 0)
        {
            v184 = 0;
            v185 = I32(sp + 3836);
            v186 = 0;
            v187 = (int)g;
            do
            {
                if (I32(sp + 3748) != v184)
                {
                    v188 = v146;
                    if (I32(v185 + 7224) >= I32(v187 + 7224))
                    {
                        v188 = v146 + 1;
                    }
                    if (v188 <= 63)
                    {
                        n21 = 64 - v188;
                        v189 = (int)g + (v186 + v188) * 4 + 320;
                        do
                        {
                            v190 = v189;
                            v189 = v189 + 4;
                            v191 = I32(v190);
                            cr23 = Cmp(v191, 127);
                            if (v191 != 255)
                            {
                                if ((cr23 & 4) != 0)
                                {
                                    v191 = v191 - 128;
                                }
                                W32(sp + 128 + v191 * 4 + 1068, 0);
                            }
                            n21 = n21 - 1;
                        } while (n21 != 0);
                    }
                }
                cr24 = Cmp(v184, 3);
                v187 = v187 + 4;
                v186 = v186 + 100;
                v184 = v184 + 1;
            } while ((cr24 & 2) == 0);
        }
        v192 = 0;
        n22 = 34;
        do
        {
            v193 = v192 + (sp + 2148);
            v192 = v192 + 4;
            WF32(v193, 0.0);
            n22 = n22 - 1;
        } while (n22 != 0);
        ai_safety_from_discards((int)g, (int)I64(sp + 3808), sp + 2148);
        v194 = v144 + (int)I64(sp + 3904);
        v195 = 0;
        n23 = 34;
        goto L_E8740;
        L_E871C:;
        WF32(v196, (float)((float)(x12 / 100.0) * (float)((float)(F32(v197) * F32(v194 + 8)) / x8) + F32(v196)));
        n23 = n23 - 1;
        if (n23 == 0) goto L_E9040;
        L_E8740:;
        v198 = v195 + (sp + 2148);
        cr25 = CmpF(x8, 0.0);
        v197 = v195 + (sp + 1196);
        v196 = v195 + (sp + 652);
        v195 = v195 + 4;
        x13 = F32(v198);
        if (x13 > 100.0 || x13 == 100.0)
        {
            x13 = 100.0;
            WF32(v198, 100.0);
        }
        x12 = (float)(100.0 - x13);
        if ((cr25 & 8) == 0 && (cr25 & 2) == 0) goto L_E871C;
        x8 = 1.0;
        goto L_E871C;
        L_E878C:;
        v26 = 1;
        goto L_E782C;
        L_E8794:;
        v121 = I32((int)I64(sp + 3776));
        if (v121 == 255)
        {
            W32(v3 + 16, 0);
            riichi_options((int)g, a3);
            v121 = I32((int)I64(sp + 3784) + 7240);
            if ((v121 ^ -65536) != -1) goto L_E87A4;
            v121 = 19;
        }
        L_E87A4:;
        W32((int)g + (v2 - v1) + 7040, 1);
        L_E87BC:;
        if (I32((int)g + (a3 * 100 + v121) * 4 + 320) != 255)
        {
            if (v121 != 13) goto L_E87FC;
        }
        v121 = 19;
        if (I32((int)g + a3 * 400 + 396) == 255)
        {
            v121 = 0;
        }
        L_E87FC:;
        v199 = (int)I64(sp + 3776);
        W32(v199 + 4, 255);
        W32(v199, 255);
        return Leave(4208, v121);
        L_E88AC:;
        v38 = v37 >> 31;
        v200 = MulHi(v37, 0x55555556) - v38;
        if (v37 != v200 * 3) goto L_E78C4;
        v39 = (MulHi(v37, 0x38E38E39) >> 1) - v38;
        if (v34 != -1) goto L_E78DC;
        L_E88DC:;
        v34 = v39;
        goto L_E78E4;
        L_E88E4:;
        if (v25 <= 4) goto L_E7A08;
        v201 = 0;
        v202 = 0;
        n24 = 9;
        v203 = 0;
        v204 = 0;
        W32(sp + 788, 0);
        W32(sp + 796, 0);
        W32(sp + 792, 0);
        W32(sp + 800, 0);
        do
        {
            v205 = v202 + (sp + 1876);
            v202 = v202 + 4;
            v206 = v201 + I32(v205 + 72);
            v207 = v203 + I32(v205);
            v208 = v204 + I32(v205 + 36);
            v203 = v207;
            v204 = v208;
            v201 = v206;
            n24 = n24 - 1;
        } while (n24 != 0);
        v209 = I32(sp + 800);
        v210 = sp + 1984;
        W32(sp + 796, v206);
        W32(sp + 792, v208);
        W32(sp + 788, v207);
        do
        {
            v211 = v210;
            v210 = v210 + 4;
            v209 = v209 + I32(v211);
        } while (v210 != sp + 2012);
        W32(sp + 800, v209);
        v212 = v208;
        v40 = 1;
        if (v208 >= v207)
        {
            v212 = v207;
            v40 = 0;
            if (v207 <= v206) goto L_E8998;
            goto L_E8D88;
        }
        if (v212 > v206) goto L_E8D88;
        L_E8998:;
        if (v34 == -1) goto L_E89A8;
        L_E89A0:;
        if (v40 != v34) goto L_E7A08;
        L_E89A8:;
        W64(sp + 3864, (long)(v212 + v209));
        x14 = F64(sp + 3864);
        W64(sp + 3864, (long)(v209 + (v208 + v207 + v206)));
        if (!((float)((float)(double)Bits(x14) / (float)(double)I64(sp + 3864)) < 0.17)) goto L_E7A08;
        goto L_E7908;
        L_E89F4:;
        cr26 = Cmp(v55, 63);
        v56 = 1;
        v54 = v51;
        v57 = v57 + 4;
        v55 = v55 + 1;
        if ((cr26 & 2) == 0) goto L_E7A84;
        goto L_E7AD8;
        L_E8A3C:;
        if (v118 - 16100 <= v117)
        {
            W64(sp + 3864, (long)v115);
            x16 = F64(sp + 3864);
            W64(sp + 3864, (long)(v114 + v113));
            x2 = (float)(double)Bits(x16);
            x3 = (float)(double)I64(sp + 3864);
            goto L_E8000;
        }
        x5 = 0.5;
        goto L_E7FA0;
        L_E8A50:;
        v51 = v51 - 128;
        W32(v53 + (sp + 1060), v55);
        if (v55 > 62) goto L_E7AD8;
        if (I32((int)g + (v52 * 100 + v55) * 4 + 324) != 255) goto L_E7AD8;
        v213 = v53 + (sp + 1332);
        W32(v213, I32(v213) + 20);
        if (v56 != 1) goto L_E7AE0;
        L_E8AA8:;
        v214 = v53 + (sp + 1332);
        W32(v214, I32(v214) + 40);
        goto L_E7AE0;
        L_E8AF0:;
        v217 = v96 + (sp + 1332);
        v95 = 1;
        W32(v217, I32(v217) + 60);
        L_E8B08:;
        v216 = v216 + 4;
        n25 = n25 - 1;
        if (n25 == 0) goto L_E7E0C;
        L_E8B10:;
        v218 = I32(v216);
        cr28 = Cmp(v218, 127);
        if (v218 == 255) goto L_E8B08;
        cr29 = Cmp(v95, 0);
        if ((cr28 & 4) != 0)
        {
            v218 = v218 - 128;
        }
        W32(sp + 3744, F2I(F32(sp + 128 + v218 * 4 + 1612)));
        if (I32(sp + 3744) != 0) goto L_E8B08;
        W64(sp + 3872, (long)(sp + 1332));
        if ((cr29 & 2) != 0) goto L_E8AF0;
        v219 = v96 + (sp + 1332);
        W32(v219, I32(v219) + 10);
        goto L_E8B08;
        L_E8B90:;
        v121 = ai_hand_slot_of_tile((int)g, a3, v220);
        if (v121 != 255) goto L_E87BC;
        L_E8BA8:;
        v121 = 19;
        goto L_E87BC;
        L_E8BB0:;
        if (v109 + 3000 <= v112)
        {
            W64(sp + 3864, (long)v115);
            x4 = (float)(double)I64(sp + 3864);
            goto L_E7F60;
        }
        v221 = v114 + v113;
        W64(sp + 3864, (long)v221);
        W32(sp + 3744, F2I((float)((float)(double)I64(sp + 3864) * 0.5)));
        v114 = v221 + I32(sp + 3744);
        if (v114 > 100)
        {
            v114 = 100;
        }
        v115 = v115 - (v114 - v221);
        if (v115 < 0)
        {
            v115 = 0;
            x4 = 0.0;
            v113 = 0;
            goto L_E7F60;
        }
        W64(sp + 3864, (long)v115);
        v113 = 0;
        x4 = (float)(double)I64(sp + 3864);
        v222 = dealer_seat((int)g);
        if (v222 != v99) goto L_E7F74;
        L_E8C38:;
        v223 = I32((int)g + v108 + 392);
        v224 = I32((int)g + v99 * 400 + 392);
        if (v223 - 16000 < v224)
        {
            if (v223 - 12100 <= v224)
            {
                W64(sp + 3864, (long)v115);
                x18 = F64(sp + 3864);
                W64(sp + 3864, (long)(v114 + v113));
                x2 = (float)(double)Bits(x18);
                x3 = (float)(double)I64(sp + 3864);
                goto L_E8000;
            }
            x5 = 0.30000001192092896;
            goto L_E7FA0;
        }
        W64(sp + 3864, (long)v115);
        x15 = F64(sp + 3864);
        W64(sp + 3864, (long)(v114 + v113));
        x2 = (float)(double)Bits(x15);
        x3 = (float)(double)I64(sp + 3864);
        goto L_E8000;
        L_E8D88:;
        v212 = v206;
        v40 = 2;
        if (v34 != -1) goto L_E89A0;
        goto L_E89A8;
        L_E8E1C:;
        W32(sp + 3744, F2I(x17));
        v227 = 4 - (v45 + I32(sp + 3744));
        if (v227 == 0)
        {
            v238 = v44 + (sp + 1468);
            WF32(v238, (float)(F32(v238) + 4.0));
            goto L_E79FC;
        }
        L_E8E3C:;
        if (v227 == 1)
        {
            v236 = v44 + (sp + 1468);
            WF32(v236, (float)(F32(v236) + 1.5));
            goto L_E79FC;
        }
        if (v227 != 2) goto L_E79FC;
        v229 = v44 + (sp + 1468);
        WF32(v229, (float)(F32(v229) + 1.100000023841858));
        goto L_E79FC;
        L_E8E64:;
        W32(sp + 3744, F2I(x17));
        v230 = 4 - (v45 + I32(sp + 3744));
        if (v230 != 0)
        {
            if (v230 == 1) goto L_E8F20;
            if (v230 != 2) goto L_E79FC;
            v233 = v44 + (sp + 1468);
            WF32(v233, (float)(F32(v233) + 1.2999999523162842));
            goto L_E79FC;
        }
        v231 = v44 + (sp + 1468);
        WF32(v231, (float)(F32(v231) + 6.0));
        goto L_E79FC;
        L_E8EE4:;
        W32(sp + 3744, F2I(F32(v44 + (sp + 1604))));
        v234 = 4 - (v45 + I32(sp + 3744));
        if (v234 > 1) goto L_E79FC;
        if (v45 > 2) goto L_E79FC;
        if (v234 == 0) goto L_E9010;
        L_E8F20:;
        v235 = v44 + (sp + 1468);
        WF32(v235, (float)(F32(v235) + 2.0));
        goto L_E79FC;
        L_E9010:;
        v237 = v44 + (sp + 1468);
        WF32(v237, (float)(F32(v237) + 2.5));
        goto L_E79FC;
        L_E9040:;
        v239 = I32(sp + 3748);
        v144 = v144 + 148;
        v240 = I32(sp + 3840);
        v241 = I32(sp + 3836);
        W32(sp + 3844, I32(sp + 3844) + 400);
        W32(sp + 3840, v240 + 100);
        W32(sp + 3836, v241 + 4);
        W32(sp + 3748, v239 + 1);
        if (v239 != 3) goto L_E829C;
        v242 = 0;
        n26 = 34;
        do
        {
            v243 = v242 + (sp + 2148);
            v242 = v242 + 4;
            W32(v243, 0);
            n26 = n26 - 1;
        } while (n26 != 0);
        ai_threat_scan((int)g, a3, sp + 1740, sp + 1060, sp + 2148);
        v244 = 0;
        n27 = 34;
        do
        {
            v245 = v244 + (sp + 2148);
            v246 = v244 + (sp + 652);
            v244 = v244 + 4;
            x19 = F32(v245);
            if (x19 > 100.0 || x19 == 100.0)
            {
                x19 = 100.0;
                WF32(v245, 100.0);
            }
            WF32(v246, (float)(F32(v246) * (float)((float)(100.0 - x19) / 100.0)));
            n27 = n27 - 1;
        } while (n27 != 0);
        x20 = 0.0;
        v247 = 0;
        v248 = 0;
        n28 = 4;
        do
        {
            cr30 = Cmp(a3, v247);
            v249 = sp + 2420 + v248;
            v247 = v247 + 1;
            v248 = v248 + 148;
            if ((cr30 & 2) == 0)
            {
                x21 = F32(v249 + 8);
                if (x21 > x20)
                {
                    x20 = x21;
                }
            }
            n28 = n28 - 1;
        } while (n28 != 0);
        x22 = (float)(100.0 - x20);
        x23 = (float)(x20 / 100.0);
        ai_yaku_tile_weights((int)g, a3, sp + 1740, sp + 3012, (int)I64(sp + 3800));
        v250 = 0;
        v251 = 0;
        n29 = 34;
        v252 = sp + 3592;
        goto L_E91C4;
        L_E9190:;
        x24 = F32(v253);
        if (!(x24 == 1.0)) goto L_E91F8;
        x25 = F32(v254);
        if (x25 == 1.0) goto L_E91B8;
        L_E91A8:;
        v250 = 1;
        WF32(v255, (float)(F32(v255) + x25));
        L_E91B8:;
        v251 = v251 + 4;
        v252 = v252 + 4;
        n29 = n29 - 1;
        if (n29 == 0) goto L_E9214;
        L_E91C4:;
        v255 = v251 + (sp + 1604);
        v254 = v252;
        v253 = v251 + (int)I64(sp + 3800);
        x26 = F32(v255);
        if (x26 == 1.0) goto L_E9190;
        x24 = F32(v253);
        if (x24 == 1.0) goto L_E9200;
        L_E91F8:;
        WF32(v255, (float)(x26 + x24));
        L_E9200:;
        x25 = F32(v254);
        v250 = 1;
        if (x25 == 1.0) goto L_E91B8;
        goto L_E91A8;
        L_E9214:;
        x27 = 1.0;
        v256 = 0;
        x28 = 0.0;
        n30 = 34;
        do
        {
            v257 = v256 + (sp + 1604);
            v258 = v256 + (int)I64(sp + 3872);
            v259 = v256 + (sp + 2012);
            v256 = v256 + 4;
            if (I32(v258) != 0)
            {
                x29 = F32(v257);
                if (x29 > x27)
                {
                    x27 = x29;
                }
                x30 = F32(v259);
                if (x30 > x28)
                {
                    x28 = x30;
                }
            }
            n30 = n30 - 1;
        } while (n30 != 0);
        if (x28 > x7)
        {
            v260 = 0;
            n31 = 34;
            do
            {
                v261 = v260 + (sp + 2012);
                v262 = v260 + (int)I64(sp + 3872);
                v260 = v260 + 4;
                if (I32(v262) != 0)
                {
                    WF32(v261, (float)((float)(F32(v261) * x7) / x28));
                }
                n31 = n31 - 1;
            } while (n31 != 0);
        }
        if (!(x23 >= 80.0))
        {
            if ((v250 & 0xFF) == 0) goto L_E93A4;
        }
        v263 = I32(sp + 3012);
        v264 = 0;
        v265 = (int)I64(sp + 3888);
        if (v263 > 0)
        {
            do
            {
                v266 = v265 + 4;
                v267 = 0;
                do
                {
                    v268 = v266;
                    cr31 = Cmp(v267, 2);
                    v266 = v266 + 4;
                    v267 = v267 + 1;
                    v269 = I32(v268);
                    v270 = v269 * 4;
                    v271 = sp + 128 + v270;
                    if (v269 != 255)
                    {
                        v272 = I32(sp + 128 + v270 + 2936);
                        W32(v271 + 1204, I32(v271 + 1204) + 1);
                        if (v272 == 0)
                        {
                            WF32(v271 + 1884, x7);
                        }
                    }
                } while ((cr31 & 2) == 0);
                v264 = v264 + 1;
                v265 = v265 + 12;
            } while (v263 > v264);
        }
        v273 = I32(sp + 3588);
        if (v273 != 255)
        {
            v274 = v273 * 4;
            v275 = sp + 128 + v274;
            v276 = I32(sp + 128 + v274 + 2936);
            W32(v275 + 1204, I32(v275 + 1204) + 2);
            if (v276 == 0)
            {
                WF32(v275 + 1884, x7);
            }
        }
        L_E93A4:;
        v277 = ai_open_riichi_seats((int)g, a3, sp + 148);
        if (v277 != 0)
        {
            ai_open_hand_waits((int)g, sp + 788, sp + 148);
            v302 = 0;
            n35 = 34;
            do
            {
                v303 = v302 + (sp + 788);
                v304 = v302 + (int)I64(sp + 3872);
                v302 = v302 + 4;
                if (I32(v304) != 0)
                {
                    if (I32(v303) != 0)
                    {
                        W32(v304, 0);
                    }
                }
                n35 = n35 - 1;
            } while (n35 != 0);
        }
        v278 = 0;
        v279 = 0;
        n32 = 34;
        v280 = 0;
        goto L_E93EC;
        L_E93E0:;
        v278 = 1;
        L_E93E4:;
        v280 = v280 + 4;
        n32 = n32 - 1;
        if (n32 == 0) goto L_E9424;
        L_E93EC:;
        v281 = v280 + (int)I64(sp + 3800);
        if (I32(v280 + (int)I64(sp + 3872)) == 0) goto L_E93E4;
        if (!(F32(v281) < 0.0)) goto L_E93E0;
        v279 = 1;
        goto L_E93E4;
        L_E9424:;
        if (v278 == 1)
        {
            if (v279 != 1) goto L_E942C;
            v299 = 0;
            n34 = 34;
            do
            {
                do
                {
                    v300 = v299 + (int)I64(sp + 3872);
                    v301 = v299 + (int)I64(sp + 3800);
                    v299 = v299 + 4;
                    if (I32(v300) != 0)
                    {
                        if (F32(v301) < 0.0) goto L_E968C;
                    }
                    n34 = n34 - 1;
                } while (n34 != 0);
                goto L_E942C;
            L_E968C:;
                W32(v300, 0);
                n34 = n34 - 1;
            } while (n34 != 0);
        }
        L_E942C:;
        v282 = I32((int)I64(sp + 3776) + 4);
        if (v282 != 255)
        {
            v283 = v282 / 9;
            v284 = v282 - v283 * 9;
            if (v284 > 0)
            {
                v285 = sp + 128 + v282 * 4 - 4;
                if (I32(v285 + 1204) != 0)
                {
                    W32(v285 + 1204, 0);
                }
            }
            if (v284 <= 5)
            {
                v286 = sp + 128 + v282 * 4 + 12;
                if (I32(v286 + 1204) != 0)
                {
                    W32(v286 + 1204, 0);
                }
            }
        }
        v287 = 0;
        n33 = 34;
        do
        {
            v288 = v287 + (sp + 652);
            v289 = v287 + (sp + 2012);
            if (I32(v287 + (int)I64(sp + 3872)) != 0)
            {
                v290 = v287 + (sp + 1604);
                if (x27 > 1.0)
                {
                    WF32(v289, (float)((float)(F32(v289) * F32(v290)) / x27));
                }
                WF32(v289, (float)((float)(x22 / 100.0) * F32(v289) + (float)(x23 * F32(v288))));
            }
            v287 = v287 + 4;
            n33 = n33 - 1;
        } while (n33 != 0);
        x31 = 999.0;
        v291 = 0;
        x32 = 999.0;
        v220 = 255;
        v292 = 0;
        goto L_E957C;
        L_E9548:;
        cr32 = CmpF(x33, x32);
        if (!(x33 < x32))
        {
            if ((cr32 & 2) == 0) goto L_E956C;
            if (!(x34 < x31) && !(x34 == x31)) goto L_E956C;
        }
        x32 = x33;
        v220 = v291;
        x31 = x34;
        L_E956C:;
        cr33 = Cmp(v291, 33);
        v292 = v292 + 4;
        v291 = v291 + 1;
        if ((cr33 & 2) != 0) goto L_E8B90;
        L_E957C:;
        v293 = v292 + (sp + 2012);
        if (I32(v292 + (int)I64(sp + 3872)) == 0) goto L_E956C;
        x33 = F32(v293);
        v294 = v292 + (sp + 3012);
        if (!(x33 < x32) && !(x33 == x32)) goto L_E956C;
        x34 = F32(v294 + 304);
        v295 = v291;
        v296 = (int)I64(sp + 3896);
        v297 = (int)I64(sp + 3824);
        v298 = (int)I64(sp + 3816);
        if (!(x34 == 0.0)) goto L_E9548;
        x34 = ai_keep_values(a3, v295, v296, v297, v298);
        x33 = F32(v293);
        goto L_E9548;
        L_E96F8:;
        v305 = 0;
        n36 = 34;
        do
        {
            v306 = v305 + (int)I64(sp + 3872);
            v307 = v305 + (sp + 2012);
            v308 = I32(v305 + (int)g + 6760);
            v305 = v305 + 4;
            W32(v306, v308);
            WF32(v307, 1.0);
            n36 = n36 - 1;
        } while (n36 != 0);
        if (I32(sp + 3308) <= 2) goto L_EA000;
        v309 = I32(sp + 3012);
        if (v309 <= 0) goto L_EA000;
        v310 = (int)I64(sp + 3888);
        v311 = 0;
        x7 = 15.0;
        n37 = v309;
        do
        {
            v312 = v311 + v310;
            v311 = v311 + 12;
            v313 = I32(v312 + 12);
            v314 = I32(v312 + 8);
            WF32(I32(v312 + 4) * 4 + (sp + 2012), x7);
            WF32(v314 * 4 + (sp + 2012), x7);
            WF32(v313 * 4 + (sp + 2012), x7);
            n37 = n37 - 1;
        } while (n37 != 0);
        L_E97B0:;
        v315 = 0;
        v316 = 0;
        n38 = 34;
        goto L_E97D4;
        L_E97CC:;
        v316 = v316 + 4;
        n38 = n38 - 1;
        if (n38 == 0)
        {
            cr34 = Cmp(v315, 6);
            v320 = 0;
            v321 = 0;
            v322 = 0;
            goto L_E9864;
        }
        L_E97D4:;
        v317 = v316 + (int)I64(sp + 3872);
        v318 = I32(v317);
        if (v318 == 0) goto L_E97CC;
        v319 = v316 + (sp + 2012);
        if (v318 != 2) goto L_E97CC;
        W32(v317, 0);
        v315 = v315 + 1;
        if (F32(v319) == 0.0) goto L_E97CC;
        WF32(v319, 1.0);
        goto L_E97CC;
        L_E982C:;
        ai_discard_value(a3, v323, v324, sp + 2012, v325, v326, v327);
        v328 = v322 + (sp + 2012);
        WF32(v328, (float)(F32(v328) + F32(v322 + (int)I64(sp + 3896))));
        L_E9854:;
        cr35 = Cmp(v320, 33);
        v322 = v322 + 4;
        v320 = v320 + 1;
        if ((cr35 & 2) != 0)
        {
            W64(sp + 3800, (long)(sp + 380));
            if ((v321 & 0xFF) == 0) goto L_E81C0;
            v330 = 0;
            n39 = 34;
            goto L_E98E4;
        }
        L_E9864:;
        v324 = (int)I64(sp + 3872);
        v323 = v320;
        v325 = (int)I64(sp + 3896);
        v326 = (int)I64(sp + 3824);
        v327 = (int)I64(sp + 3816);
        v329 = I32(v322 + v324);
        if (v329 == 0) goto L_E9854;
        if (v329 != 3) goto L_E982C;
        if ((cr34 & 2) == 0) goto L_E982C;
        v321 = 1;
        goto L_E982C;
        L_E98D8:;
        WF32(v331, 1.0);
        L_E98DC:;
        v330 = v330 + 4;
        n39 = n39 - 1;
        if (n39 == 0)
        {
            W64(sp + 3800, (long)(sp + 380));
            goto L_E81C0;
        }
        L_E98E4:;
        v332 = I32(v330 + (int)I64(sp + 3872));
        if (v332 == 0) goto L_E98DC;
        v331 = v330 + (sp + 2012);
        if (v332 > 2) goto L_E98D8;
        WF32(v331, 2.0);
        goto L_E98DC;
        L_E9914:;
        v333 = dealer_seat((int)g);
        if (a3 != v333)
        {
            if (I32((int)I64(sp + 3784) + 7244) > 61) goto L_E8194;
        }
        v334 = (int)I64(sp + 3824);
        v335 = (int)I64(sp + 3816);
        W32(sp + 128, 0);
        ai_yaku_discard_cost((int)g, a3, v334, v335, sp + 1740, sp + 1604, sp + 3012, sp + 128, sp + 516);
        v336 = 0;
        W64(sp + 3800, (long)(sp + 380));
        n40 = 34;
        do
        {
            v337 = v336 + (int)I64(sp + 3896);
            v338 = v336 + (int)I64(sp + 3800);
            v336 = v336 + 4;
            WF32(v338, F32(v337));
            n40 = n40 - 1;
        } while (n40 != 0);
        v339 = I32(sp + 128);
        if ((v339 & 2) == 0) goto L_E9F94;
        W32(sp + 1864, 0);
        W32(sp + 1844, 0);
        W32(sp + 1812, 0);
        W32(sp + 1808, 0);
        W32(sp + 1776, 0);
        W32(sp + 1772, 0);
        W32(sp + 1740, 0);
        W32(sp + 1860, 0);
        W32(sp + 1856, 0);
        W32(sp + 1852, 0);
        W32(sp + 1848, 0);
        W32(sp + 1872, 0);
        W32(sp + 1868, 0);
        L_E99EC:;
        ai_discard_values_all(a3, sp + 1332, sp + 2012, sp + 1740, (int)I64(sp + 3824), (int)I64(sp + 3816), sp + 3012);
        v340 = I32(sp + 128);
        v341 = 0;
        n41 = 34;
        v342 = 0;
        goto L_E9AC8;
        L_E9A30:;
        if ((v340 & 0x10000) == 0) goto L_E9A84;
        v343 = v341 / 9;
        v344 = v341 - v343 * 9;
        if ((uint)v344 <= 2U) goto L_E9B3C;
        if (v344 == 6) goto L_E9B3C;
        if (v344 == 7) goto L_E9B3C;
        if (v344 == 8) goto L_E9B3C;
        L_E9A78:;
        WF32(v342 + (sp + 2012), 1.0);
        L_E9A84:;
        if ((v340 & 0x100000) != 0)
        {
            if ((I32(v342 + (sp + 516)) & 0x100000) == 0)
            {
                WF32(v342 + (sp + 2012), 1.0);
                goto L_E9ABC;
            }
            v345 = v342 + (sp + 2012);
            WF32(v345, (float)(F32(v345) + 2.0));
        }
        L_E9ABC:;
        v341 = v341 + 1;
        v342 = v342 + 4;
        n41 = n41 - 1;
        if (n41 == 0) goto L_E9E1C;
        L_E9AC8:;
        v346 = I32(v342 + (int)I64(sp + 3872));
        WF32(v342 + (int)I64(sp + 3896), F32(v342 + (int)I64(sp + 3800)));
        if (v346 == 0) goto L_E9ABC;
        if (v340 != 2) goto L_E9A30;
        if (v341 > 26) goto L_E9A78;
        v347 = v341 / 9;
        v348 = v341 - v347 * 9;
        if (v348 == 0) goto L_E9A78;
        if (v348 == 8) goto L_E9A78;
        L_E9B3C:;
        v349 = v342 + (sp + 2012);
        WF32(v349, (float)(F32(v349) + 2.0));
        goto L_E9A84;
        L_E9C94:;
        v366 = (MulHi(v364, 0x38E38E39) >> 1) - v367;
        v368 = v364 - v366 * 9;
        if (v368 == 0) goto L_E9CF4;
        if (v368 == 8) goto L_E9CF4;
        L_E9CBC:;
        v364 = v364 + 1;
        n43 = n43 - 1;
        if (n43 == 0) goto L_E9CFC;
        L_E9CC4:;
        v369 = (int)I64(sp + 3872);
        cr36 = Cmp(v364, 26);
        v370 = v365 + v369;
        v371 = v365 + v369;
        v365 = v365 + 4;
        if (I32(v370) == 0) goto L_E9CBC;
        v367 = v364 >> 31;
        if ((cr36 & 4) == 0) goto L_E9C94;
        L_E9CF4:;
        W32(v371, 0);
        goto L_E9CBC;
        L_E9CFC:;
        v372 = 1;
        v373 = 0;
        n44 = 34;
        do
        {
            v374 = v373 + (int)I64(sp + 3872);
            v373 = v373 + 4;
            v372 = Abs(I32(v374)) - 1 >> 31 & v372;
            n44 = n44 - 1;
        } while (n44 != 0);
        if ((v372 & 0xFF) == 0)
        {
            v390 = 0;
            x7 = 15.0;
            v391 = 0;
            v392 = (int)I64(sp + 3896) - 4;
            v393 = sp + 1744;
            goto L_E9F30;
        }
        v375 = 0;
        v376 = 0;
        v377 = (int)I64(sp + 3888);
        if (I32(sp + 3012) <= 0) goto L_E9E24;
        do
        {
            v378 = v377 + 4;
            v379 = 0;
            do
            {
                v380 = v378;
                cr37 = Cmp(v379, 2);
                v378 = v378 + 4;
                v379 = v379 + 1;
                v381 = I32(v380);
                if (v381 <= 26)
                {
                    v382 = v381 / 9;
                    v383 = v381 - v382 * 9;
                    if (v383 != 0)
                    {
                        if (v383 != 8)
                        {
                            v384 = (int)I64(sp + 3872);
                            v375 = v372;
                            W32(v381 * 4 + v384, I32(v381 * 4 + v384) + 1);
                            WF32(I32(v380) * 4 + (sp + 2012), 1.0);
                        }
                    }
                }
            } while ((cr37 & 2) == 0);
            v376 = v376 + 1;
            v377 = v377 + 12;
        } while (I32(sp + 3012) > v376);
        if ((v375 & 0xFF) == 0) goto L_E9E24;
        W64(sp + 3800, (long)(sp + 380));
        L_E9E1C:;
        x7 = 15.0;
        goto L_E81C0;
        L_E9E24:;
        v385 = 0;
        n45 = 34;
        do
        {
            v386 = v385 + (int)I64(sp + 3872);
            v387 = I32(v385 + (int)g + 6760);
            v388 = v387 - 1;
            W32(v386, v387);
            if (v387 != 0)
            {
                v389 = v385 + (sp + 2012);
                W32(v386, v388);
                if (v388 != 0)
                {
                    WF32(v389, 1.0);
                }
            }
            v385 = v385 + 4;
            n45 = n45 - 1;
        } while (n45 != 0);
        x7 = 15.0;
        W64(sp + 3800, (long)(sp + 380));
        goto L_E81C0;
        L_E9EB4:;
        v394 = v390 / 9;
        v395 = v390 - v394 * 9;
        if (v395 == 1) goto L_E9F60;
        if (v395 == 2) goto L_E9F74;
        if (v395 == 6) goto L_E9F60;
        if (v395 == 7) goto L_E9F74;
        L_E9EF0:;
        ai_discard_value(a3, v390, (int)I64(sp + 3872), sp + 2012, (int)I64(sp + 3896), (int)I64(sp + 3824), (int)I64(sp + 3816));
        L_E9F18:;
        cr38 = Cmp(v390, 33);
        v391 = v391 + 4;
        v392 = v392 + 4;
        v393 = v393 + 4;
        v390 = v390 + 1;
        if ((cr38 & 2) != 0)
        {
            W64(sp + 3800, (long)(sp + 380));
            goto L_E81C0;
        }
        L_E9F30:;
        v396 = I32(v391 + (int)I64(sp + 3872));
        if (v396 == 0) goto L_E9F18;
        if (v396 != 2) goto L_E9EB4;
        L_E9F50:;
        WF32(v391 + (sp + 2012), x7);
        goto L_E9F18;
        L_E9F60:;
        if (F32(v393) == 0.0) goto L_E9EF0;
        goto L_E9F50;
        L_E9F74:;
        if (F32(v392) == 0.0) goto L_E9EF0;
        goto L_E9F50;
        L_E9F94:;
        v397 = 1;
        n46 = 26;
        v398 = (int)I64(sp + 3896) + 4;
        if ((v339 & 0x10000) == 0) goto L_E99EC;
        while (true)
        {
            do
            {
                v397 = v397 + 1;
                v398 = v398 + 4;
                v399 = v397 >> 31;
                v400 = v398;
                n46 = n46 - 1;
                if (n46 == 0) goto L_E99EC;
                v401 = (MulHi(v397, 0x38E38E39) >> 1) - v399;
            } while ((uint)(v397 - v401 * 9 - 3) > 2U);
            W32(v400, 0);
        }
        L_EA000:;
        x7 = 15.0;
        goto L_E97B0;
    }

    public static void ai_weights_free()
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0;
        mem_free(I32(3303040));
        v1 = I32(0x32667C);
        W32(3303040, 0);
        mem_free(v1);
        v2 = I32(0x326678);
        W32(0x32667C, 0);
        mem_free(v2);
        v3 = I32(0x326674);
        W32(0x326678, 0);
        mem_free(v3);
        v4 = I32(0x326670);
        W32(0x326674, 0);
        mem_free(v4);
        W32(0x326670, 0);
    }

    public static void ai_weights_build()
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0;
        int v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0;
        int v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0, v51 = 0, v52 = 0, v53 = 0, v54 = 0, v55 = 0, v56 = 0;
        int v57 = 0, v58 = 0, v59 = 0, v60 = 0, v61 = 0;
        v1 = mem_alloc(153);
        W32(3303040, v1);
        v2 = mem_alloc(153);
        W32(0x32667C, v2);
        v3 = mem_alloc(153);
        W32(0x326678, v3);
        v4 = mem_alloc(153);
        W32(0x326674, v4);
        v5 = mem_alloc(153);
        v6 = I32(3303040);
        W32(0x326670, v5);
        W8(v6 + 2, 0);
        W8(v6, 100);
        W8(v6 + 1, 0);
        W8(v6 + 5, 0);
        W8(v6 + 3, 98);
        W8(v6 + 4, 2);
        W8(v6 + 8, 0);
        W8(v6 + 6, 96);
        W8(v6 + 7, 4);
        W8(v6 + 11, 0);
        W8(v6 + 9, 94);
        W8(v6 + 10, 6);
        W8(v6 + 14, 0);
        W8(v6 + 12, 92);
        W8(v6 + 13, 8);
        W8(v6 + 17, 0);
        W8(v6 + 16, 10);
        W8(v6 + 15, 90);
        W8(v6 + 20, 0);
        W8(v6 + 18, 88);
        W8(v6 + 19, 12);
        W8(v6 + 23, 0);
        W8(v6 + 21, 86);
        W8(v6 + 22, 14);
        W8(v6 + 26, 0);
        W8(v6 + 24, 84);
        W8(v6 + 25, 16);
        W8(v6 + 29, 0);
        W8(v6 + 27, 82);
        W8(v6 + 28, 18);
        W8(v6 + 30, 80);
        W8(v6 + 31, 20);
        W8(v6 + 32, 0);
        W8(v6 + 35, 1);
        W8(v6 + 33, 80);
        W8(v6 + 34, 19);
        W8(v6 + 38, 2);
        W8(v6 + 36, 80);
        W8(v6 + 37, 18);
        W8(v6 + 41, 3);
        W8(v6 + 39, 80);
        W8(v6 + 40, 17);
        W8(v6 + 44, 4);
        W8(v6 + 42, 80);
        W8(v6 + 43, 16);
        W8(v6 + 45, 80);
        W8(v6 + 47, 5);
        W8(v6 + 46, 15);
        W8(v6 + 48, 80);
        W8(v6 + 49, 14);
        W8(v6 + 50, 6);
        W8(v6 + 53, 7);
        W8(v6 + 51, 80);
        W8(v6 + 52, 13);
        W8(v6 + 56, 8);
        W8(v6 + 54, 80);
        W8(v6 + 55, 12);
        W8(v6 + 59, 9);
        W8(v6 + 57, 80);
        W8(v6 + 58, 11);
        W8(v6 + 62, 10);
        W8(v6 + 61, 10);
        W8(v6 + 60, 80);
        W8(v6 + 64, 12);
        W8(v6 + 63, 78);
        W8(v6 + 65, 10);
        W8(v6 + 68, 10);
        W8(v6 + 66, 76);
        W8(v6 + 67, 14);
        W8(v6 + 71, 10);
        W8(v6 + 69, 74);
        W8(v6 + 70, 16);
        W8(v6 + 74, 10);
        W8(v6 + 72, 72);
        W8(v6 + 73, 18);
        W8(v6 + 75, 70);
        W8(v6 + 76, 20);
        W8(v6 + 77, 10);
        W8(v6 + 80, 12);
        W8(v6 + 78, 68);
        W8(v6 + 79, 20);
        W8(v6 + 83, 14);
        W8(v6 + 81, 66);
        W8(v6 + 82, 20);
        W8(v6 + 86, 16);
        W8(v6 + 84, 64);
        W8(v6 + 85, 20);
        W8(v6 + 89, 18);
        W8(v6 + 87, 62);
        W8(v6 + 88, 20);
        W8(v6 + 92, 20);
        W8(v6 + 90, 60);
        W8(v6 + 91, 20);
        W8(v6 + 93, 60);
        W8(v6 + 94, 22);
        W8(v6 + 95, 18);
        W8(v6 + 96, 60);
        W8(v6 + 97, 24);
        W8(v6 + 98, 16);
        W8(v6 + 99, 60);
        W8(v6 + 100, 26);
        W8(v6 + 101, 14);
        W8(v6 + 102, 60);
        W8(v6 + 103, 28);
        W8(v6 + 104, 12);
        W8(v6 + 107, 10);
        W8(v6 + 105, 60);
        W8(v6 + 106, 30);
        W8(v6 + 110, 8);
        W8(v6 + 108, 62);
        W8(v6 + 109, 30);
        W8(v6 + 113, 6);
        W8(v6 + 111, 64);
        W8(v6 + 112, 30);
        W8(v6 + 116, 4);
        W8(v6 + 114, 66);
        W8(v6 + 115, 30);
        W8(v6 + 119, 2);
        W8(v6 + 117, 68);
        W8(v6 + 118, 30);
        W8(v6 + 122, 0);
        W8(v6 + 120, 70);
        W8(v6 + 121, 30);
        W8(v6 + 123, 71);
        W8(v6 + 125, 0);
        W8(v6 + 124, 29);
        W8(v6 + 128, 0);
        W8(v6 + 126, 72);
        W8(v6 + 127, 28);
        W8(v6 + 129, 73);
        W8(v6 + 131, 0);
        W8(v6 + 130, 27);
        W8(v6 + 132, 74);
        W8(v6 + 133, 26);
        W8(v6 + 134, 0);
        W8(v6 + 135, 75);
        W8(v6 + 137, 0);
        W8(v6 + 136, 25);
        W8(v6 + 140, 0);
        W8(v6 + 138, 76);
        W8(v6 + 139, 24);
        W8(v6 + 141, 77);
        W8(v6 + 142, 23);
        W8(v6 + 143, 0);
        W8(v6 + 144, 78);
        W8(v6 + 145, 22);
        W8(v6 + 146, 0);
        W8(v6 + 147, 79);
        W8(v6 + 149, 0);
        W8(v6 + 148, 21);
        W8(v6 + 152, 0);
        W8(v6 + 150, 80);
        W8(v6 + 151, 20);
        v7 = I32(0x32667C);
        W8(v7 + 2, 0);
        W8(v7, 100);
        W8(v7 + 1, 0);
        W8(v7 + 3, 98);
        W8(v7 + 4, 2);
        W8(v7 + 5, 0);
        W8(v7 + 6, 96);
        W8(v7 + 7, 4);
        W8(v7 + 8, 0);
        W8(v7 + 9, 94);
        W8(v7 + 10, 6);
        W8(v7 + 11, 0);
        W8(v7 + 12, 92);
        W8(v7 + 13, 8);
        W8(v7 + 14, 0);
        W8(v7 + 17, 0);
        W8(v7 + 15, 90);
        W8(v7 + 16, 10);
        W8(v7 + 18, 88);
        W8(v7 + 20, 0);
        W8(v7 + 19, 12);
        W8(v7 + 21, 86);
        W8(v7 + 23, 0);
        W8(v7 + 22, 14);
        W8(v7 + 24, 84);
        W8(v7 + 26, 0);
        W8(v7 + 25, 16);
        W8(v7 + 29, 0);
        W8(v7 + 27, 82);
        W8(v7 + 28, 18);
        W8(v7 + 30, 80);
        W8(v7 + 32, 5);
        W8(v7 + 31, 15);
        W8(v7 + 35, 7);
        W8(v7 + 33, 78);
        W8(v7 + 34, 15);
        W8(v7 + 38, 9);
        W8(v7 + 36, 76);
        W8(v7 + 37, 15);
        W8(v7 + 39, 74);
        W8(v7 + 41, 11);
        W8(v7 + 40, 15);
        W8(v7 + 42, 72);
        W8(v7 + 44, 13);
        W8(v7 + 43, 15);
        W8(v7 + 45, 70);
        W8(v7 + 46, 15);
        W8(v7 + 47, 15);
        W8(v7 + 50, 17);
        W8(v7 + 48, 68);
        W8(v7 + 49, 15);
        W8(v7 + 53, 19);
        W8(v7 + 51, 66);
        W8(v7 + 52, 15);
        W8(v7 + 56, 21);
        W8(v7 + 54, 64);
        W8(v7 + 55, 15);
        W8(v7 + 59, 23);
        W8(v7 + 58, 15);
        W8(v7 + 57, 62);
        W8(v7 + 62, 25);
        W8(v7 + 60, 60);
        W8(v7 + 61, 15);
        W8(v7 + 65, 24);
        W8(v7 + 63, 58);
        W8(v7 + 64, 18);
        W8(v7 + 68, 23);
        W8(v7 + 66, 56);
        W8(v7 + 67, 21);
        W8(v7 + 71, 22);
        W8(v7 + 69, 54);
        W8(v7 + 70, 24);
        W8(v7 + 74, 21);
        W8(v7 + 72, 52);
        W8(v7 + 73, 27);
        W8(v7 + 77, 20);
        W8(v7 + 75, 50);
        W8(v7 + 76, 30);
        W8(v7 + 80, 20);
        W8(v7 + 78, 48);
        W8(v7 + 79, 32);
        W8(v7 + 81, 46);
        W8(v7 + 83, 20);
        W8(v7 + 82, 34);
        W8(v7 + 86, 20);
        W8(v7 + 85, 36);
        W8(v7 + 84, 44);
        W8(v7 + 89, 20);
        W8(v7 + 88, 38);
        W8(v7 + 87, 42);
        W8(v7 + 92, 20);
        W8(v7 + 90, 40);
        W8(v7 + 91, 40);
        W8(v7 + 93, 41);
        W8(v7 + 94, 40);
        W8(v7 + 95, 19);
        W8(v7 + 98, 18);
        W8(v7 + 96, 42);
        W8(v7 + 97, 40);
        W8(v7 + 101, 17);
        W8(v7 + 99, 43);
        W8(v7 + 100, 40);
        W8(v7 + 104, 16);
        W8(v7 + 102, 44);
        W8(v7 + 103, 40);
        W8(v7 + 107, 15);
        W8(v7 + 105, 45);
        W8(v7 + 106, 40);
        W8(v7 + 110, 14);
        W8(v7 + 109, 40);
        W8(v7 + 108, 46);
        W8(v7 + 113, 13);
        W8(v7 + 112, 40);
        W8(v7 + 111, 47);
        W8(v7 + 114, 48);
        W8(v7 + 116, 12);
        W8(v7 + 115, 40);
        W8(v7 + 117, 49);
        W8(v7 + 119, 11);
        W8(v7 + 118, 40);
        W8(v7 + 122, 10);
        W8(v7 + 120, 50);
        W8(v7 + 121, 40);
        W8(v7 + 125, 10);
        W8(v7 + 123, 52);
        W8(v7 + 124, 38);
        W8(v7 + 128, 10);
        W8(v7 + 126, 54);
        W8(v7 + 127, 36);
        W8(v7 + 131, 10);
        W8(v7 + 129, 56);
        W8(v7 + 130, 34);
        W8(v7 + 134, 10);
        W8(v7 + 132, 58);
        W8(v7 + 133, 32);
        W8(v7 + 137, 10);
        W8(v7 + 135, 60);
        W8(v7 + 136, 30);
        W8(v7 + 138, 62);
        W8(v7 + 140, 10);
        W8(v7 + 139, 28);
        W8(v7 + 141, 64);
        W8(v7 + 143, 10);
        W8(v7 + 142, 26);
        W8(v7 + 144, 66);
        W8(v7 + 146, 10);
        W8(v7 + 145, 24);
        W8(v7 + 147, 68);
        W8(v7 + 148, 22);
        W8(v7 + 149, 10);
        W8(v7 + 152, 10);
        W8(v7 + 150, 70);
        W8(v7 + 151, 20);
        v8 = I32(0x326678);
        W8(v8 + 2, 0);
        W8(v8, 100);
        W8(v8 + 1, 0);
        W8(v8 + 5, 5);
        W8(v8 + 3, 95);
        W8(v8 + 4, 0);
        W8(v8 + 7, 0);
        W8(v8 + 8, 10);
        W8(v8 + 6, 90);
        W8(v8 + 11, 10);
        W8(v8 + 9, 40);
        W8(v8 + 10, 50);
        W8(v8 + 14, 10);
        W8(v8 + 12, 44);
        W8(v8 + 13, 46);
        W8(v8 + 17, 10);
        W8(v8 + 15, 45);
        W8(v8 + 16, 45);
        W8(v8 + 20, 10);
        W8(v8 + 18, 46);
        W8(v8 + 19, 44);
        W8(v8 + 23, 10);
        W8(v8 + 22, 43);
        W8(v8 + 21, 47);
        W8(v8 + 26, 10);
        W8(v8 + 24, 48);
        W8(v8 + 25, 42);
        W8(v8 + 28, 41);
        W8(v8 + 27, 49);
        W8(v8 + 29, 10);
        W8(v8 + 32, 10);
        W8(v8 + 30, 50);
        W8(v8 + 31, 40);
        W8(v8 + 35, 13);
        W8(v8 + 33, 47);
        W8(v8 + 34, 40);
        W8(v8 + 38, 16);
        W8(v8 + 36, 44);
        W8(v8 + 37, 40);
        W8(v8 + 41, 19);
        W8(v8 + 39, 41);
        W8(v8 + 40, 40);
        W8(v8 + 42, 38);
        W8(v8 + 43, 40);
        W8(v8 + 44, 22);
        W8(v8 + 46, 40);
        W8(v8 + 47, 25);
        W8(v8 + 45, 35);
        W8(v8 + 50, 28);
        W8(v8 + 48, 32);
        W8(v8 + 49, 40);
        W8(v8 + 53, 31);
        W8(v8 + 51, 29);
        W8(v8 + 52, 40);
        W8(v8 + 56, 34);
        W8(v8 + 54, 26);
        W8(v8 + 55, 40);
        W8(v8 + 59, 37);
        W8(v8 + 57, 23);
        W8(v8 + 58, 40);
        W8(v8 + 62, 40);
        W8(v8 + 60, 20);
        W8(v8 + 61, 40);
        W8(v8 + 63, 18);
        W8(v8 + 64, 44);
        W8(v8 + 65, 38);
        W8(v8 + 68, 36);
        W8(v8 + 67, 48);
        W8(v8 + 66, 16);
        W8(v8 + 71, 34);
        W8(v8 + 69, 14);
        W8(v8 + 70, 52);
        W8(v8 + 74, 32);
        W8(v8 + 72, 12);
        W8(v8 + 73, 56);
        W8(v8 + 77, 30);
        W8(v8 + 75, 10);
        W8(v8 + 76, 60);
        W8(v8 + 80, 30);
        W8(v8 + 78, 10);
        W8(v8 + 79, 60);
        W8(v8 + 83, 30);
        W8(v8 + 81, 10);
        W8(v8 + 82, 60);
        W8(v8 + 86, 30);
        W8(v8 + 84, 10);
        W8(v8 + 85, 60);
        W8(v8 + 89, 30);
        W8(v8 + 87, 10);
        W8(v8 + 88, 60);
        W8(v8 + 92, 30);
        W8(v8 + 90, 10);
        W8(v8 + 91, 60);
        W8(v8 + 94, 59);
        W8(v8 + 95, 29);
        W8(v8 + 93, 12);
        W8(v8 + 96, 14);
        W8(v8 + 97, 58);
        W8(v8 + 98, 28);
        W8(v8 + 101, 27);
        W8(v8 + 99, 16);
        W8(v8 + 100, 57);
        W8(v8 + 103, 56);
        W8(v8 + 104, 26);
        W8(v8 + 102, 18);
        W8(v8 + 107, 25);
        W8(v8 + 106, 55);
        W8(v8 + 105, 20);
        W8(v8 + 110, 24);
        W8(v8 + 108, 22);
        W8(v8 + 109, 54);
        W8(v8 + 112, 53);
        W8(v8 + 111, 24);
        W8(v8 + 113, 23);
        W8(v8 + 116, 22);
        W8(v8 + 115, 52);
        W8(v8 + 114, 26);
        W8(v8 + 117, 28);
        W8(v8 + 119, 21);
        W8(v8 + 118, 51);
        W8(v8 + 122, 20);
        W8(v8 + 121, 50);
        W8(v8 + 120, 30);
        W8(v8 + 123, 33);
        W8(v8 + 125, 20);
        W8(v8 + 124, 47);
        W8(v8 + 127, 44);
        W8(v8 + 128, 20);
        W8(v8 + 126, 36);
        W8(v8 + 129, 39);
        W8(v8 + 130, 41);
        W8(v8 + 131, 20);
        W8(v8 + 134, 20);
        W8(v8 + 133, 38);
        W8(v8 + 132, 42);
        W8(v8 + 135, 45);
        W8(v8 + 136, 35);
        W8(v8 + 137, 20);
        W8(v8 + 138, 48);
        W8(v8 + 140, 20);
        W8(v8 + 139, 32);
        W8(v8 + 141, 51);
        W8(v8 + 142, 29);
        W8(v8 + 143, 20);
        W8(v8 + 146, 20);
        W8(v8 + 144, 54);
        W8(v8 + 145, 26);
        W8(v8 + 149, 20);
        W8(v8 + 148, 23);
        W8(v8 + 147, 57);
        W8(v8 + 150, 60);
        W8(v8 + 152, 20);
        W8(v8 + 151, 20);
        v9 = I32(0x326674);
        v10 = v9 + 105;
        v11 = v9 + 120;
        W8(v9, 100);
        W8(v9 + 2, 0);
        W8(v9 + 1, 0);
        W8(v9 + 3, 90);
        W8(v9 + 5, 10);
        W8(v9 + 4, 0);
        W8(v9 + 8, 30);
        W8(v9 + 6, 50);
        W8(v9 + 7, 20);
        W8(v9 + 9, 10);
        W8(v9 + 10, 70);
        W8(v9 + 11, 20);
        W8(v9 + 12, 10);
        W8(v9 + 13, 70);
        W8(v9 + 14, 20);
        W8(v9 + 15, 10);
        W8(v9 + 16, 70);
        W8(v9 + 17, 20);
        W8(v9 + 19, 70);
        W8(v9 + 20, 20);
        W8(v9 + 18, 10);
        W8(v9 + 21, 10);
        W8(v9 + 23, 40);
        W8(v9 + 22, 50);
        W8(v9 + 24, 40);
        W8(v9 + 25, 40);
        W8(v9 + 26, 20);
        W8(v9 + 27, 40);
        W8(v9 + 28, 40);
        W8(v9 + 29, 20);
        W8(v9 + 30, 40);
        W8(v9 + 32, 30);
        W8(v9 + 31, 30);
        W8(v9 + 33, 36);
        W8(v9 + 35, 30);
        W8(v9 + 34, 34);
        W8(v9 + 36, 32);
        W8(v9 + 38, 30);
        W8(v9 + 37, 38);
        W8(v9 + 40, 42);
        W8(v9 + 41, 30);
        W8(v9 + 39, 28);
        W8(v9 + 44, 30);
        W8(v9 + 43, 46);
        W8(v9 + 42, 24);
        W8(v9 + 47, 30);
        W8(v9 + 46, 50);
        W8(v9 + 45, 20);
        W8(v9 + 50, 28);
        W8(v9 + 48, 18);
        W8(v9 + 49, 54);
        W8(v9 + 53, 26);
        W8(v9 + 52, 58);
        W8(v9 + 51, 16);
        W8(v9 + 54, 14);
        W8(v9 + 56, 24);
        W8(v9 + 55, 62);
        W8(v9 + 59, 22);
        W8(v9 + 57, 12);
        W8(v9 + 58, 66);
        W8(v9 + 60, 10);
        W8(v9 + 61, 70);
        W8(v9 + 62, 20);
        W8(v9 + 63, 10);
        W8(v9 + 64, 72);
        W8(v9 + 65, 18);
        W8(v9 + 68, 16);
        W8(v9 + 66, 10);
        W8(v9 + 67, 74);
        W8(v9 + 71, 14);
        W8(v9 + 69, 10);
        W8(v9 + 70, 76);
        W8(v9 + 74, 12);
        W8(v9 + 72, 10);
        W8(v9 + 73, 78);
        W8(v9 + 77, 10);
        W8(v9 + 75, 10);
        W8(v9 + 76, 80);
        W8(v9 + 78, 12);
        W8(v9 + 79, 78);
        W8(v9 + 80, 10);
        W8(v9 + 82, 76);
        W8(v9 + 81, 14);
        W8(v9 + 83, 10);
        W8(v9 + 84, 16);
        W8(v9 + 86, 10);
        W8(v9 + 85, 74);
        W8(v9 + 88, 72);
        W8(v9 + 89, 10);
        W8(v9 + 87, 18);
        W8(v9 + 91, 70);
        W8(v9 + 92, 10);
        W8(v9 + 90, 20);
        W8(v9 + 93, 21);
        W8(v9 + 95, 10);
        W8(v9 + 94, 69);
        W8(v9 + 96, 22);
        W8(v9 + 97, 68);
        W8(v9 + 98, 10);
        W8(v9 + 99, 23);
        W8(v9 + 100, 67);
        W8(v9 + 101, 10);
        W8(v9 + 102, 24);
        W8(v9 + 103, 66);
        W8(v9 + 104, 10);
        W8(v10, 25);
        W8(v10 + 1, 65);
        W8(v10 + 2, 10);
        W8(v9 + 108, 26);
        W8(v9 + 109, 64);
        W8(v9 + 110, 10);
        W8(v9 + 111, 27);
        W8(v9 + 112, 63);
        W8(v9 + 113, 10);
        W8(v9 + 114, 28);
        W8(v9 + 116, 10);
        W8(v9 + 115, 62);
        W8(v9 + 117, 29);
        W8(v9 + 118, 61);
        W8(v9 + 119, 10);
        W8(v11 + 2, 10);
        W8(v11, 30);
        W8(v11 + 1, 60);
        W8(v9 + 123, 32);
        W8(v9 + 124, 57);
        W8(v9 + 125, 11);
        W8(v9 + 126, 34);
        W8(v9 + 127, 54);
        W8(v9 + 128, 12);
        W8(v9 + 130, 51);
        W8(v9 + 129, 36);
        W8(v9 + 131, 13);
        W8(v9 + 132, 38);
        W8(v9 + 133, 48);
        W8(v9 + 134, 14);
        W8(v9 + 136, 45);
        W8(v9 + 135, 40);
        W8(v9 + 137, 15);
        W8(v9 + 139, 42);
        W8(v9 + 138, 42);
        W8(v9 + 140, 16);
        W8(v9 + 142, 39);
        W8(v9 + 143, 17);
        W8(v9 + 141, 44);
        W8(v9 + 144, 46);
        W8(v9 + 145, 36);
        W8(v9 + 146, 18);
        W8(v9 + 147, 48);
        W8(v9 + 148, 33);
        W8(v9 + 149, 19);
        W8(v9 + 150, 50);
        W8(v9 + 151, 30);
        W8(v9 + 152, 20);
        W8(v5 + 3, 70);
        v12 = v5 + 3;
        W8(v5, 100);
        W8(v5 + 2, 0);
        W8(v5 + 1, 0);
        W8(v12 + 1, 10);
        W8(v12 + 2, 20);
        W8(v5 + 6, 10);
        v13 = v5 + 6;
        W8(v13 + 2, 20);
        W8(v13 + 1, 70);
        W8(v5 + 9, 10);
        v14 = v5 + 9;
        W8(v14 + 1, 70);
        W8(v14 + 2, 20);
        W8(v5 + 12, 10);
        v15 = v5 + 12;
        W8(v15 + 2, 20);
        W8(v15 + 1, 70);
        W8(v5 + 15, 10);
        v16 = v5 + 15;
        W8(v16 + 1, 70);
        W8(v16 + 2, 20);
        W8(v5 + 18, 10);
        v17 = v5 + 18;
        W8(v17 + 2, 20);
        W8(v17 + 1, 70);
        W8(v5 + 21, 10);
        v18 = v5 + 21;
        W8(v18 + 1, 70);
        W8(v18 + 2, 20);
        W8(v5 + 24, 30);
        v19 = v5 + 24;
        W8(v19 + 2, 20);
        W8(v19 + 1, 50);
        W8(v5 + 27, 30);
        v20 = v5 + 27;
        W8(v20 + 1, 50);
        W8(v20 + 2, 20);
        W8(v5 + 30, 30);
        v21 = v5 + 30;
        W8(v21 + 1, 50);
        W8(v21 + 2, 20);
        W8(v5 + 33, 28);
        v22 = v5 + 33;
        W8(v22 + 2, 20);
        W8(v22 + 1, 52);
        W8(v5 + 36, 26);
        v23 = v5 + 36;
        W8(v23 + 2, 20);
        W8(v23 + 1, 54);
        W8(v5 + 39, 24);
        v24 = v5 + 39;
        W8(v24 + 1, 56);
        W8(v24 + 2, 20);
        W8(v5 + 42, 22);
        v25 = v5 + 42;
        W8(v25 + 1, 58);
        W8(v25 + 2, 20);
        W8(v5 + 45, 20);
        v26 = v5 + 45;
        W8(v26 + 1, 60);
        W8(v26 + 2, 20);
        W8(v5 + 48, 19);
        v27 = v5 + 48;
        W8(v27 + 2, 21);
        W8(v27 + 1, 60);
        W8(v5 + 51, 18);
        v28 = v5 + 51;
        W8(v28 + 2, 22);
        W8(v28 + 1, 60);
        W8(v5 + 54, 17);
        v29 = v5 + 54;
        W8(v29 + 1, 60);
        W8(v29 + 2, 23);
        W8(v5 + 57, 16);
        v30 = v5 + 57;
        W8(v30 + 2, 24);
        W8(v30 + 1, 60);
        W8(v5 + 60, 15);
        v31 = v5 + 60;
        W8(v31 + 1, 60);
        W8(v31 + 2, 25);
        W8(v5 + 63, 14);
        v32 = v5 + 63;
        W8(v32 + 2, 24);
        W8(v32 + 1, 62);
        W8(v5 + 66, 13);
        v33 = v5 + 66;
        W8(v33 + 1, 64);
        W8(v33 + 2, 23);
        W8(v5 + 69, 12);
        v34 = v5 + 69;
        W8(v34 + 1, 66);
        W8(v34 + 2, 22);
        W8(v5 + 72, 11);
        v35 = v5 + 72;
        W8(v35 + 2, 21);
        W8(v35 + 1, 68);
        W8(v5 + 75, 10);
        v36 = v5 + 75;
        W8(v36 + 1, 70);
        W8(v36 + 2, 20);
        W8(v5 + 78, 10);
        v37 = v5 + 78;
        W8(v37 + 2, 18);
        W8(v37 + 1, 72);
        W8(v5 + 81, 10);
        v38 = v5 + 81;
        W8(v38 + 1, 74);
        W8(v38 + 2, 16);
        W8(v5 + 84, 10);
        v39 = v5 + 84;
        W8(v39 + 2, 14);
        W8(v39 + 1, 76);
        W8(v5 + 87, 10);
        v40 = v5 + 87;
        W8(v40 + 2, 12);
        W8(v40 + 1, 78);
        W8(v5 + 90, 10);
        v41 = v5 + 90;
        W8(v41 + 2, 10);
        W8(v41 + 1, 80);
        W8(v5 + 93, 10);
        v42 = v5 + 93;
        W8(v42 + 2, 10);
        W8(v42 + 1, 80);
        W8(v5 + 96, 10);
        v43 = v5 + 96;
        W8(v43 + 2, 10);
        W8(v43 + 1, 80);
        W8(v5 + 99, 10);
        v44 = v5 + 99;
        W8(v44 + 2, 10);
        W8(v44 + 1, 80);
        W8(v5 + 102, 10);
        v45 = v5 + 102;
        W8(v45 + 2, 10);
        W8(v45 + 1, 80);
        W8(v5 + 105, 10);
        v46 = v5 + 105;
        W8(v46 + 2, 10);
        W8(v46 + 1, 80);
        W8(v5 + 108, 10);
        v47 = v5 + 108;
        W8(v47 + 2, 10);
        W8(v47 + 1, 80);
        W8(v5 + 111, 10);
        v48 = v5 + 111;
        W8(v48 + 2, 10);
        W8(v48 + 1, 80);
        W8(v5 + 114, 10);
        v49 = v5 + 114;
        W8(v49 + 2, 10);
        W8(v49 + 1, 80);
        W8(v5 + 117, 10);
        v50 = v5 + 117;
        W8(v50 + 2, 10);
        W8(v50 + 1, 80);
        W8(v5 + 120, 10);
        v51 = v5 + 120;
        W8(v51 + 2, 10);
        W8(v51 + 1, 80);
        W8(v5 + 123, 13);
        v52 = v5 + 123;
        W8(v52 + 2, 11);
        W8(v52 + 1, 76);
        W8(v5 + 126, 16);
        v53 = v5 + 126;
        W8(v53 + 2, 12);
        W8(v53 + 1, 72);
        W8(v5 + 129, 19);
        v54 = v5 + 129;
        W8(v54 + 2, 13);
        W8(v54 + 1, 68);
        W8(v5 + 132, 22);
        v55 = v5 + 132;
        W8(v55 + 2, 14);
        W8(v55 + 1, 64);
        W8(v5 + 135, 25);
        v56 = v5 + 135;
        W8(v56 + 2, 15);
        W8(v56 + 1, 60);
        W8(v5 + 138, 28);
        v57 = v5 + 138;
        W8(v57 + 2, 16);
        W8(v57 + 1, 56);
        W8(v5 + 141, 31);
        v58 = v5 + 141;
        W8(v58 + 2, 17);
        W8(v58 + 1, 52);
        W8(v5 + 144, 34);
        v59 = v5 + 144;
        W8(v59 + 2, 18);
        W8(v59 + 1, 48);
        W8(v5 + 147, 37);
        v60 = v5 + 147;
        W8(v60 + 2, 19);
        W8(v60 + 1, 44);
        W8(v5 + 150, 40);
        v61 = v5 + 150;
        W8(v61 + 2, 20);
        W8(v61 + 1, 40);
    }
}
