#pragma warning disable CS0162, CS0164, CS0168, CS0219
namespace MajikoiRPlus.Mahjong;

public static partial class Mj
{
    public static void text_set_scale()
    {
        txt_set_scale(30.0, 40.0);
        txt_set_spacing(0.0, 4.0);
    }

    public static void volume_set_49(int a1)
    {
        vol_set(49, a1 * 2);
        snd_apply_volumes();
    }

    public static void volume_set_48_50(int a1)
    {
        int v1 = 0;
        v1 = a1 * 2;
        vol_set(48, v1);
        vol_set(50, v1);
        snd_apply_volumes();
    }

    public static void volume_set_47(int a1)
    {
        vol_set(47, a1 * 2);
        snd_apply_volumes();
    }

    public static int voice_is_playing()
    {
        int v1 = 0;
        v1 = snd_voice_playing();
        return v1 & 0xFF;
    }

    public static int voice_finished()
    {
        int v1 = 0, v2 = 0, v3 = 0;
        v1 = voice_is_playing();
        v2 = 1;
        if ((v1 & 0xFF) != 0)
        {
            v3 = voice_wait_ok();
            v2 = v3 & 0xFF;
        }
        return v2;
    }

    public static int voice_play(int a1, int a2)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0;
        int sp = Enter(160);
        if ((a2 & 1) != 0)
        {
            v9 = voice_is_playing();
            v1 = 0;
            if ((v9 & 0xFF) == 0) goto L_AF544;
            goto L_AF594;
        }
        L_AF544:;
        v1 = 1;
        if ((uint)a1 > 1000000U) goto L_AF5B0;
        v2 = (int)((uint)MulHiU(a1, -776530087) >> 13);
        v3 = v2;
        v4 = a1 - v2 * 10000;
        v5 = v4;
        if (v4 <= 1310) goto L_AF5F0;
        L_AF594:;
        return Leave(160, v1);
        L_AF5B0:;
        v6 = (int)((uint)MulHiU(a1, 0x431BDE83) >> 18) * 10000 + (a1 - (int)((uint)MulHiU(a1, -776530087) >> 13) * 10000);
        v7 = (int)((uint)MulHiU(v6, -776530087) >> 13);
        v3 = v7;
        v8 = v6 - v7 * 10000;
        v5 = v8;
        if (v8 > 1310) goto L_AF594;
        L_AF5F0:;
        sprintf(sp + 112, 0x255A40, v3, v5);
        snd_play(0, sp + 112, 3, 3, 0, 1);
        Leave(160);
        return 1;
    }

    public static int call_banner_step(int s, int g, int a3, int a4)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, n1 = 0, v10 = 0, v11 = 0, v12 = 0, n2 = 0;
        int v13 = 0, v14 = 0, v15 = 0, v16 = 0, n3 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, n4 = 0, v21 = 0, v22 = 0;
        if ((uint)a4 <= 20U)
        {
            switch (a4)
            {
                case 0: case 2: case 3: case 4: case 6:
                    goto L_AF70C;
                case 1: case 5:
                    goto L_AF704;
                case 7:
                    goto L_AF77C;
                case 8:
                    goto L_AF790;
                case 9:
                    goto L_AF85C;
                case 10:
                    goto L_AF828;
                case 11: case 12: case 13: case 14: case 15: case 16: case 17: case 18: case 19:
                    goto L_AF744;
                case 20:
                    v4 = I32(s + 6464);
                    W8(s + 7112, 0);
                    if (v4 == 3) goto L_AF844;
                    if (v4 != 5) goto L_AF744;
                    goto L_AF844;
            }
            return 0;
        L_AF704:;
            W8(s + 7112, 0);
        L_AF70C:;
            v1 = I32(s + 6464);
            if (v1 != 0) goto L_AF780;
            v2 = a4 - 2;
            if ((uint)v2 <= 2U) goto L_AF894;
            if (a4 == 6) goto L_AF894;
            if (a4 == 0) goto L_AF894;
            if (a4 == 1) goto L_AF894;
            if (a4 == 5) goto L_AF894;
        }
        L_AF744:;
        v3 = 0;
        L_AF748:;
        return v3;
        L_AF77C:;
        v1 = I32(s + 6464);
        L_AF780:;
        if (v1 != 3)
        {
            if (v1 != 5) goto L_AF744;
        }
        L_AF790:;
        W32(s + 6472, 0);
        W32(s + 6464, -1);
        W32(s + 6468, 0);
        if (a4 == 1)
        {
            W32(s + 6456, -1);
        }
        L_AF7B4:;
        W32(s + 6492, -1);
        W32(s + 6488, 0);
        W32(s + 6476, 0);
        W32(s + 6480, 0);
        W32(s + 6484, 0);
        return 10;
        L_AF828:;
        snd_play_auto(0x255A50, 2, 2, 0, 1);
        L_AF844:;
        W32(s + 6472, 0);
        W32(s + 6464, -1);
        W32(s + 6468, 0);
        goto L_AF7B4;
        L_AF85C:;
        v5 = I32(s + 6472);
        W8(s + 7112, 0);
        if (v5 <= 30)
        {
            W32(s + 6472, v5 + 1);
        }
        v6 = I32(s + 6492);
        if (v6 == -1)
        {
            v7 = I32(s + 6464);
            if (v7 == 0)
            {
                W32(s + 6464, 10);
                v19 = dealer_seat(g);
                v20 = 0;
                n4 = 4;
                W32(s + 10332, v19);
                do
                {
                    v21 = v20 + a3;
                    v22 = s + v20;
                    v20 = v20 + 4;
                    W32(v22 + 6476, I32(v21));
                    W32(v21, -1);
                    n4 = n4 - 1;
                } while (n4 != 0);
                v3 = 0;
                W32(s + 6468, 30);
                goto L_AF748;
            }
            if (v7 != 11) goto L_AF880;
            v10 = I32(g + 11928);
            if (v10 != 0)
            {
                v3 = 0;
                W32(s + 6492, 4);
                W32(s + 6464, 4);
                goto L_AF748;
            }
            v11 = I32(s + 6476);
            v3 = 0;
            W32(s + 6492, v10);
            W32(a3, v11);
            W32(s + 6464, 0);
            goto L_AF748;
        }
        v7 = I32(s + 6464);
        L_AF880:;
        if (v7 == 3)
        {
            if (v6 <= 2)
            {
                v15 = I32(s + 10332) + 1;
                v16 = 0;
                n3 = 4;
                W32(s + 6492, v6 + 1);
                W32(s + 10332, v15 % 4);
                do
                {
                    v17 = v16 + a3;
                    v16 = v16 + 4;
                    W32(v17, -1);
                    n3 = n3 - 1;
                } while (n3 != 0);
                v18 = I32(s + 6492) * 4;
                v3 = 0;
                W32(v18 + a3, I32(s + v18 + 6476));
                W32(s + 6464, 0);
                goto L_AF748;
            }
            v12 = 0;
            n2 = 4;
            do
            {
                v13 = v12 + a3;
                v12 = v12 + 4;
                W32(v13, -1);
                n2 = n2 - 1;
            } while (n2 != 0);
            v3 = 0;
            W32(s + 6464, 4);
            W32(s + 6468, 0);
            goto L_AF748;
        }
        if (v7 != 5) goto L_AF744;
        goto L_AF844;
        L_AF894:;
        v8 = a3;
        v9 = g + 12;
        n1 = 4;
        do
        {
            if (I32(v8) != -1) goto L_AF9A8;
            v8 = v8 + 4;
            v9 = v9 + 60;
            n1 = n1 - 1;
        } while (n1 != 0);
        L_AF8E8:;
        if ((uint)v2 > 2U)
        {
            if (a4 != 6) goto L_AF77C;
        }
        snd_play_auto(0x255A60, 2, 2, 0, 1);
        v1 = I32(s + 6464);
        goto L_AF780;
        L_AF9A8:;
        v14 = I32(v9);
        if (v14 == -1) goto L_AF8E8;
        if (a4 == 2)
        {
            v14 = v14 + 10;
            goto L_AF9CC;
        }
        if (a4 == 3) goto L_AF9D4;
        if (a4 == 4) goto L_AFADC;
        if (a4 == 6) goto L_AFADC;
        if (a4 != 0)
        {
            if (a4 != 1)
            {
                if (((RotL(Cmp(a4, 5) << 0 << 28, 4) >> 0 & 15) & 2) == 0) goto L_AF8E8;
                v14 = v14 + 50;
                goto L_AF9CC;
            }
            v14 = v14 + 40;
            goto L_AF9CC;
        }
        v14 = v14 + 30;
        L_AF9CC:;
        if (v14 == -1) goto L_AF8E8;
        L_AF9D4:;
        voice_play(v14, 0);
        goto L_AF8E8;
        L_AFADC:;
        v14 = v14 + 20;
        goto L_AF9CC;
    }

    public static void voice_request_flush(int s)
    {
        int v1 = 0;
        if (I32(s + 9676) == 1)
        {
            v1 = voice_play(I32(s + 9668), I32(s + 9672));
            if ((v1 & 0xFF) == 0) goto L_AFB28;
            W32(s + 9676, 0);
            W32(s + 9668, 0);
            W32(s + 9672, 0);
            return;
        }
        L_AFB28:;
    }

    public static void se_stop_channel(int a1)
    {
        if (a1 != -1)
        {
            snd_stop_channel(a1, 2, 0);
            return;
        }
        snd_stop_kind(2, 0);
    }

    public static int win_result_step(int s, int g)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, n1 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0;
        int v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0;
        v1 = I32(s + 7080);
        if ((uint)v1 <= 10U)
        {
            switch (v1)
            {
                case 0:
                    W32(s + 7080, 1);
                    W32(s + 7084, 30);
                    goto L_AFC84;
                case 1:
                    if (I32(s + 7084) > 0) goto L_AFC84;
                    W32(s + 7080, 2);
                    W32(s + 7084, 20);
                    goto L_AFC84;
                case 2:
                    if (I32(s + 7084) > 0) goto L_AFC84;
                    W32(s + 7080, 3);
                    W32(s + 7084, 60);
                    goto L_AFC84;
                case 3:
                    if (I32(s + 7084) > 0) goto L_AFC84;
                    W32(s + 7080, 9);
                    W32(s + 7084, 1);
                    W32(s + 7088, 0);
                    goto L_AFC84;
                case 4:
                    if (I32(s + 7088) != 0)
                    {
                        W32(s + 7088, 0);
                    }
                    if (I32(s + 7084) > 0) goto L_AFC84;
                    v6 = I32(s + 7092);
                    v7 = v6 + 1;
                    W32(s + 7092, v7);
                    if (v7 <= 3)
                    {
                        v8 = g + v7 * 752 + 7936;
                        if (I32(v8 + 8) > 0) goto L_B0230;
                        n1 = 4 - v7;
                        v9 = v6 * 752 + g + 9452;
                        if (I32(v8 + 12) <= 0) goto L_AFE78;
                        goto L_B0230;
                    L_AFE50:;
                        if (I32(v9 - 4) > 0) goto L_B0230;
                        v10 = v9;
                        v9 = v9 + 752;
                        if (I32(v10) > 0) goto L_B0230;
                    L_AFE78:;
                        v7 = v7 + 1;
                        n1 = n1 - 1;
                        if (n1 != 0) goto L_AFE50;
                    }
                    W32(s + 7080, 5);
                    W32(s + 7084, 30);
                    goto L_AFC84;
                case 5:
                    if (I32(s + 7084) > 0) goto L_AFC84;
                    W32(s + 7080, 10);
                    W32(s + 7084, 1);
                    goto L_AFC84;
                case 6:
                    goto L_AFC60;
                case 7:
                    se_stop_channel(5);
                    if (I32(s + 7084) > 0) goto L_AFC84;
                    v4 = 10;
                    W32(s + 7084, 1);
                    W32(s + 7080, 8);
                    goto L_AFCB8;
                case 8:
                    goto L_AFC84;
                case 9:
                    goto L_AFEB4;
                case 10:
                    v4 = 555;
                    W32(s + 7084, 4);
                    W32(s + 7080, 6);
                    goto L_AFCB8;
            }
            return 0;
        L_AFC60:;
            if (I32(s + 7084) <= 0)
            {
                W32(s + 7080, 7);
                W32(s + 7084, 1);
                se_stop_channel(5);
            }
        }
        L_AFC84:;
        v2 = input_read(s, 200);
        if (v2 != -1)
        {
            v3 = I32(s + 7080);
            if (v3 == 6)
            {
                if (v2 != 20010) goto L_AFCB4;
                v5 = I32(s + 7084) - 2;
                W32(s + 7084, v5);
                if (v5 != 2) goto L_AFCB4;
                snd_play(5, 0x255A70, 2, 2, 0, 1);
                v4 = 0;
                goto L_AFCB8;
            }
            if (v3 == 9)
            {
                if (v2 != 20010) goto L_AFCB4;
                v4 = 0;
                W32(s + 7088, 1);
                W32(s + 7080, 4);
                W32(s + 7084, 1);
                goto L_AFCB8;
            }
            if (v2 == 20010)
            {
                W32(s + 7084, 0);
                return 0;
            }
        }
        L_AFCB4:;
        v4 = 0;
        L_AFCB8:;
        return v4;
        L_AFEB4:;
        v11 = I32(s + 7092);
        v12 = g + 14664;
        if (I32(g + v11 * 60 + 8) == 0)
        {
            W32(v12 + 100, 60);
        }
        v13 = pad_pressed(0);
        v14 = pad_confirm_mask();
        if ((v13 & v14) != 0)
        {
            voice_stop();
            W32(v12 + 100, 60);
        }
        v15 = voice_is_playing();
        if ((v15 & 0xFF) == 0)
        {
            v16 = I32(v12 + 100) - 10;
            if ((uint)v16 <= 50U)
            {
                switch (v16)
                {
                    case 0:
                        goto L_B008C;
                    case 1: case 2: case 3: case 4: case 5: case 6: case 7: case 8: case 9: case 11: case 12: case 13: case 14: case 15: case 16: case 17: case 18: case 19: case 21: case 22: case 23: case 24: case 25: case 26: case 27: case 28: case 29: case 31: case 32: case 33: case 34: case 35: case 36: case 37: case 38: case 39: case 41: case 42: case 43: case 44: case 45: case 46: case 47: case 48: case 49:
                        goto L_B00FC;
                    case 10:
                        v19 = I32(v12 + 104) - 1;
                        W32(v12 + 104, v19);
                        if (v19 >= 0) goto L_B00FC;
                        W32(v12 + 100, 10);
                        W32(v12 + 104, 0);
                        goto L_B00FC;
                    case 20:
                        v20 = I32(v12 + 104) - 1;
                        W32(v12 + 104, v20);
                        if (v20 >= 0) goto L_B00FC;
                        W32(v12 + 100, 40);
                        W32(v12 + 104, 0);
                        goto L_B00FC;
                    case 30:
                        v21 = I32(g + v11 * 752 + 7952);
                        if (v21 == 0) goto L_B0268;
                        if (v21 == 9) goto L_B0268;
                        if (v21 == 10) goto L_B0268;
                        if ((uint)v21 > 5U) goto L_B0248;
                        switch (v21)
                        {
                            case 0:
                                goto L_B0248;
                            case 1:
                                v22 = 100;
                                goto L_B024C;
                            case 2:
                                v22 = 60;
                                goto L_B024C;
                            case 3:
                                v22 = 70;
                                goto L_B024C;
                            case 4:
                                v22 = 80;
                                goto L_B024C;
                            case 5:
                                v22 = 90;
                                goto L_B024C;
                        }
                        return 0;
                    case 40:
                        v18 = I32(v12 + 104) - 1;
                        W32(v12 + 104, v18);
                        if (v18 >= 0) goto L_B00FC;
                        W32(v12 + 100, 60);
                        W32(v12 + 104, 0);
                        goto L_B00FC;
                    case 50:
                        voice_queue_clear(g);
                        W32(s + 7088, 0);
                        W32(s + 7084, 0);
                        goto L_B00FC;
                }
                return 0;
            L_B008C:;
                voice_play(I32(v12 + I32(v12 + 96) * 4) + I32(g + v11 * 60 + 12), 0);
                v17 = I32(v12 + 96) + 1;
                W32(v12 + 100, 20);
                W32(v12 + 104, 2);
                W32(v12 + 96, v17);
                if (v17 != 16)
                {
                    if (I32(v12 + v17 * 4) != -1) goto L_B00FC;
                }
                W32(v12 + 100, 30);
                W32(v12 + 104, 10);
            }
        }
        L_B00FC:;
        if (I32(s + 7084) > 0) goto L_AFC84;
        W32(s + 7088, 1);
        W32(s + 7080, 4);
        W32(s + 7084, 1);
        goto L_AFC84;
        L_B0230:;
        W32(s + 7092, v7);
        W32(s + 7080, 3);
        W32(s + 7084, 90);
        goto L_AFC84;
        L_B0248:;
        v22 = 110;
        L_B024C:;
        voice_play(v22 + I32(g + v11 * 60 + 12), 0);
        W32(v12 + 104, 2);
        L_B0268:;
        W32(v12 + 100, 50);
        goto L_B00FC;
    }

    public static void se_stop_channel5()
    {
        se_stop_channel(5);
    }

    public static void bgm_request(int s, int a2, int a3, int a4)
    {
        if (a2 != 0)
        {
            if (I32(s + 9648) != a2)
            {
                W32(s + 9648, a2);
                W32(s + 9660, 1);
                W32(s + 9652, a3);
                W32(s + 9656, a4);
            }
            return;
        }
        bgm_stop_fade();
        W32(s + 9660, a2);
        W32(s + 9648, a2);
        W32(s + 9652, a2);
        W32(s + 9656, a2);
    }

    public static void bgm_for_situation(int s, int g, int a3, int a4)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0;
        int sp = Enter(160);
        if ((uint)a4 <= 4U)
        {
            switch (a4)
            {
                case 0:
                    if (I32(s + 7104) == 0) goto L_B03EC;
                    v5 = I32(g + 792);
                    v6 = I32(g + 1192);
                    v7 = I32(g + 1592);
                    W32(sp + 112, I32(g + 392));
                    W32(sp + 116, v5);
                    W32(sp + 120, v6);
                    W32(sp + 124, v7);
                    sort_ints(sp + 116, 3, 1);
                    if (I32(sp + 112) >= I32(sp + 116) + 20000)
                    {
                        bgm_request(s, 11, 1, 0);
                        goto L_B03EC;
                    }
                    bgm_request(s, 19, 1, 0);
                    goto L_B03EC;
                case 1:
                    v9 = ui_seat_has_theme(s, g, a3);
                    if ((v9 & 0xFF) == 0) goto L_B03EC;
                    bgm_request(s, I32(g + a3 * 60 + 20), 1, 0);
                    goto L_B03EC;
                case 2:
                    if (I32(s + 7104) == 0) goto L_B03EC;
                    v8 = I32(g + a3 * 60 + 8);
                    if ((uint)v8 > 7U) goto L_B03EC;
                    switch (v8)
                    {
                        case 0: case 6: case 7:
                            goto L_B0564;
                        case 1: case 2: case 3: case 4: case 5:
                            if (I32(g + a3 * 752 + 8588) > 7999) goto L_B0564;
                            bgm_request(s, I32(g + a3 * 60 + 20), 0, 0);
                            goto L_B03EC;
                    }
                    Leave(160); return;
                case 3: case 4:
                    goto L_B0390;
            }
            Leave(160); return;
        L_B0390:;
            v1 = I32(g);
            v2 = I32(g + 40);
            if (v1 != 1)
            {
                if (v1 != 2) goto L_B03EC;
                if (v2 > 2)
                {
                    if (v2 != 3) goto L_B03EC;
                    bgm_request(s, 45, 0, 0);
                    goto L_B03EC;
                }
                if (v2 < 1) goto L_B0640;
                bgm_request(s, 9, 0, 0);
                goto L_B03EC;
            }
            v3 = I32(g + 14880);
            if (v2 != 0)
            {
                bgm_request(s, 17, 0, 0);
                goto L_B03EC;
            }
            v4 = v3 + 1;
            if (v3 == 9)
            {
                if ((v4 & 0xFF) != 0) goto L_B03D8;
                bgm_request(s, 19, 0, 0);
                goto L_B03EC;
            }
            if (v4 == 100) goto L_B0648;
            if (v4 == 9) goto L_B0604;
            if (v4 == 49) goto L_B0604;
            if (v4 == 99) goto L_B0604;
        L_B03D8:;
            bgm_request(s, 1, 1, 0);
        }
        L_B03EC:;
        Leave(160);
        return;
        L_B0564:;
        bgm_request(s, 41, 0, 0);
        goto L_B03EC;
        L_B0604:;
        bgm_request(s, 21, 1, 0);
        goto L_B03EC;
        L_B0640:;
        if (v2 != 0) goto L_B03EC;
        L_B0648:;
        bgm_request(s, 20, 0, 0);
        goto L_B03EC;
    }

    public static void bgm_stop(int s, int a2)
    {
        bgm_stop_fade();
        W32(s + 9660, 0);
        W32(s + 9648, 0);
        W32(s + 9652, 0);
        W32(s + 9656, 0);
    }

    public static int match_end_step(int s, int g)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, n1 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0;
        int v14 = 0, v15 = 0, v16 = 0, v17 = 0, n2 = 0, v18 = 0, v19 = 0, cr1 = 0, v20 = 0, v21 = 0, v22 = 0, cr2 = 0, cr3 = 0, v23 = 0;
        int v24 = 0, v25 = 0, v26 = 0, v27 = 0, cr4 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, n3 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0;
        int v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0, n4 = 0, v42 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, n5 = 0, v47 = 0;
        int v48 = 0, v49 = 0, v50 = 0, v51 = 0, v52 = 0, v53 = 0;
        int sp = Enter(208);
        v1 = I32(s + 7080);
        if (v1 != 200)
        {
            if (v1 > 200)
            {
                if (v1 == 222)
                {
                    v28 = pad_pressed(0);
                    v29 = pad_confirm_mask();
                    if ((v28 & v29) != 0) goto L_B0A70;
                    v30 = I32(s + 7084) - 1;
                    W32(s + 7084, v30);
                    if (v30 > 0) goto L_B07EC;
                    v31 = g + 8;
                    n3 = 4;
                    do
                    {
                        v32 = v31;
                        v31 = v31 + 60;
                        if (I32(v32 + 32) == 2)
                        {
                            if (I32(v32) != 0)
                            {
                                voice_play(I32(v32 + 4) + 1290, 0);
                            }
                            W32(s + 7080, 230);
                            goto L_B07EC;
                        }
                        n3 = n3 - 1;
                    } while (n3 != 0);
                    goto L_B07EC;
                }
                if (v1 > 222)
                {
                    if (v1 == 232)
                    {
                        v38 = pad_pressed(0);
                        v39 = pad_confirm_mask();
                        if ((v38 & v39) != 0) goto L_B0A70;
                        v40 = I32(s + 7084) - 1;
                        W32(s + 7084, v40);
                        if (v40 > 0) goto L_B07EC;
                        v41 = g + 8;
                        n4 = 4;
                        do
                        {
                            v42 = v41;
                            v41 = v41 + 60;
                            if (I32(v42 + 32) == 3)
                            {
                                if (I32(v42) != 0)
                                {
                                    voice_play(I32(v42 + 4) + 1300, 0);
                                }
                                W32(s + 7080, 240);
                                goto L_B07EC;
                            }
                            n4 = n4 - 1;
                        } while (n4 != 0);
                        goto L_B07EC;
                    }
                    if (v1 > 232)
                    {
                        if (v1 == 240)
                        {
                            v51 = pad_pressed(0);
                            v52 = pad_confirm_mask();
                            if ((v51 & v52) != 0) goto L_B0A70;
                            v53 = voice_is_playing();
                            if ((v53 & 0xFF) != 0) goto L_B07EC;
                            W32(s + 7084, 5);
                            W32(s + 7080, 242);
                            goto L_B07EC;
                        }
                        if (v1 != 242) goto L_B07EC;
                        v36 = I32(s + 7084) - 1;
                        W32(s + 7084, v36);
                        if (v36 > 0) goto L_B07EC;
                        v8 = 4;
                        goto L_B07D8;
                    }
                    if (v1 != 230) goto L_B07EC;
                    v12 = pad_pressed(0);
                    v13 = pad_confirm_mask();
                    if ((v12 & v13) != 0) goto L_B0A70;
                    v14 = voice_is_playing();
                    if ((v14 & 0xFF) != 0) goto L_B07EC;
                    W32(s + 7084, 5);
                    W32(s + 7080, 232);
                    goto L_B07EC;
                }
                if (v1 == 212)
                {
                    v43 = pad_pressed(0);
                    v44 = pad_confirm_mask();
                    if ((v43 & v44) != 0) goto L_B0A70;
                    v45 = I32(s + 7084) - 1;
                    W32(s + 7084, v45);
                    if (v45 > 0) goto L_B07EC;
                    v46 = g + 8;
                    n5 = 4;
                    do
                    {
                        v47 = v46;
                        v46 = v46 + 60;
                        if (I32(v47 + 32) == 1)
                        {
                            if (I32(v47) != 0)
                            {
                                voice_play(I32(v47 + 4) + 1280, 0);
                            }
                            W32(s + 7080, 220);
                            goto L_B07EC;
                        }
                        n5 = n5 - 1;
                    } while (n5 != 0);
                    goto L_B07EC;
                }
                if (v1 == 220)
                {
                    v48 = pad_pressed(0);
                    v49 = pad_confirm_mask();
                    if ((v48 & v49) != 0) goto L_B0A70;
                    v50 = voice_is_playing();
                    if ((v50 & 0xFF) != 0) goto L_B07EC;
                    W32(s + 7084, 5);
                    W32(s + 7080, 222);
                    goto L_B07EC;
                }
                if (v1 != 210) goto L_B07EC;
                v2 = pad_pressed(0);
                v3 = pad_confirm_mask();
                if ((v2 & v3) != 0) goto L_B0A70;
                v4 = voice_is_playing();
                if ((v4 & 0xFF) != 0) goto L_B07EC;
                W32(s + 7084, 5);
                W32(s + 7080, 212);
                goto L_B07EC;
            }
            if (v1 == 3) goto L_B0A78;
            if (v1 > 3) goto L_B08DC;
            if (v1 == 1)
            {
                if (I32(s + 7084) > 0) goto L_B07EC;
                W32(s + 7084, v1);
                W32(s + 7080, 8);
                goto L_B07EC;
            }
            if (v1 <= 1)
            {
                if (v1 != 0) goto L_B07EC;
                if (I32(s + 7084) > 0) goto L_B07EC;
                W32(s + 7080, 1);
                W32(s + 7084, 30);
                bgm_for_situation(s, g, 0, 3);
                goto L_B07EC;
            }
            if (I32(s + 7084) > 0) goto L_B07EC;
            W32(s + 7080, 3);
            W32(s + 7084, 5);
            goto L_B07EC;
        }
        v5 = pad_pressed(0);
        v6 = pad_confirm_mask();
        v7 = g + 8;
        v8 = 4;
        n1 = 4;
        if ((v5 & v6) == 0)
        {
            do
            {
                v11 = v7;
                v7 = v7 + 60;
                if (I32(v11 + 32) == 0)
                {
                    if (I32(v11) != 0)
                    {
                        voice_play(I32(v11 + 4) + 1270, 0);
                    }
                    W32(s + 7080, 210);
                    goto L_B07EC;
                }
                n1 = n1 - 1;
            } while (n1 != 0);
            goto L_B07EC;
        }
        L_B07D8:;
        W32(s + 7080, v8);
        W32(s + 7084, 1);
        W32(s + 7088, 0);
        L_B07EC:;
        v9 = input_read(s, 200);
        if (v9 != -1)
        {
            if (v9 == 20010)
            {
                v10 = 0;
                W32(s + 7084, 0);
                goto L_B080C;
            }
        }
        v10 = 0;
        L_B080C:;
        return Leave(208, v10);
        L_B08DC:;
        if (v1 == 5)
        {
            if (I32(s + 7084) > 0) goto L_B07EC;
            voice_stop();
            v10 = 10;
            if (I32(g) != 2) goto L_B080C;
            bgm_stop(s, 0);
            v10 = 10;
            goto L_B080C;
        }
        if (v1 >= 5)
        {
            if (v1 != 8) goto L_B07EC;
            v10 = 555;
            W32(s + 7084, 20);
            W32(s + 7080, 2);
            goto L_B080C;
        }
        v15 = 0;
        v16 = 0;
        do
        {
            v17 = 0;
            n2 = 4;
            do
            {
                v18 = v16 * 4;
                v19 = g + v17 * 60 + 8;
                v17 = v17 + 1;
                if (I32(v19 + 32) == v16)
                {
                    v35 = I32(v19);
                    W32(v18 + (sp + 112), v19);
                    if (v35 != 0) goto L_B0934;
                    v15 = v16;
                }
            L_B0934:;
                n2 = n2 - 1;
            } while (n2 != 0);
            cr1 = Cmp(v16, 3);
            v16 = v16 + 1;
        } while ((cr1 & 2) == 0);
        v20 = v15 * 4;
        v21 = 0;
        v22 = sp + 112;
        cr2 = Cmp(v15, 0);
        L_B095C:;
        cr3 = Cmp(v15, v21);
        if (v15 == v21) goto L_B09B0;
        v23 = I32(v22);
        v24 = I32(v23);
        unlock_record(v24 + 9);
        if ((cr3 & 8) != 0) goto L_B0B00;
        if ((cr2 & 2) != 0) goto L_B0B14;
        L_B0988:;
        if ((cr3 & 8) != 0)
        {
            v25 = I32(sp + v20 + 112);
            v26 = I32(v23 + 36);
            v27 = I32(v25 + 36);
            if (v27 - 10000 >= v26)
            {
                unlock_record(v24 + 39);
                v27 = I32(v25 + 36);
                v26 = I32(v23 + 36);
            }
            if (v27 - 20000 >= v26)
            {
                unlock_record(v24 + 49);
            }
        }
        L_B09B0:;
        cr4 = Cmp(v21, 3);
        v22 = v22 + 4;
        v21 = v21 + 1;
        if ((cr4 & 2) == 0) goto L_B095C;
        unlock_record(1);
        if (I32(s + 7084) > 0) goto L_B07EC;
        W32(s + 7080, 5);
        W32(s + 7084, 30);
        if (I32(g) != 2) goto L_B07EC;
        bgm_stop(s, 30);
        goto L_B07EC;
        L_B0A64:;
        if ((v33 & 0xFF) != 0) goto L_B0A94;
        L_B0A70:;
        v8 = 4;
        goto L_B07D8;
        L_B0A78:;
        if (I32(s + 7084) > 0) goto L_B07EC;
        v34 = I32(g + 40);
        if (I32(g) == 1)
        {
            v37 = I32(g + 14880);
            if (v34 != 0) goto L_B0A94;
            v33 = v37 + 1;
            if (v37 == 9) goto L_B0A64;
            if (v33 == 100) goto L_B0A70;
            v8 = 200;
            goto L_B07D8;
        }
        L_B0A94:;
        v8 = 200;
        goto L_B07D8;
        L_B0B00:;
        unlock_record(v24 + 19);
        if ((cr2 & 2) == 0) goto L_B0988;
        L_B0B14:;
        unlock_record(v24 + 29);
        goto L_B0988;
    }

    public static void match_end_skip(int s)
    {
        W32(s + 7080, 0);
        W32(s + 7084, 30);
        bgm_stop(s, 20);
    }

    public static void config_apply(int a1, int a2)
    {
        if ((uint)a1 <= 4U)
        {
            switch (a1)
            {
                case 0:
                    cfg_set(69, a2);
                    return;
                case 1:
                    cfg_set(70, a2);
                    return;
                case 2:
                    goto L_B0F34;
                case 3:
                    goto L_B0EF8;
                case 4:
                    if (a2 == 1)
                    {
                        volume_set_49(5);
                        goto L_B0E8C;
                    }
                    if (a2 == 2) goto L_B0E84;
                    if (a2 != 0) goto L_B0E8C;
                    volume_set_49(10);
                    goto L_B0E8C;
            }
            return;
        L_B0E84:;
            volume_set_49(0);
        L_B0E8C:;
            cfg_set(73, a2);
        }
        return;
        L_B0EF8:;
        if (a2 == 1)
        {
            volume_set_48_50(4);
            goto L_B0F10;
        }
        if (a2 == 2)
        {
            volume_set_48_50(0);
            goto L_B0F10;
        }
        if (a2 == 0)
        {
            volume_set_48_50(8);
        }
        L_B0F10:;
        cfg_set(72, a2);
        return;
        L_B0F34:;
        if (a2 == 1)
        {
            volume_set_47(3);
            goto L_B0F4C;
        }
        if (a2 == 2)
        {
            volume_set_47(0);
            goto L_B0F4C;
        }
        if (a2 == 0)
        {
            volume_set_47(6);
        }
        L_B0F4C:;
        cfg_set(71, a2);
    }

    public static void bgm_update(int a1, int a2)
    {
        int v1 = 0, v2 = 0;
        v1 = I32(a1 + 9660);
        if ((uint)v1 <= 7U)
        {
            switch (v1)
            {
                case 0:
                    goto L_B1070;
                case 1:
                    bgm_stop_fade();
                    W32(a1 + 9660, I32(a1 + 9660) + 1);
                    goto L_B1070;
                case 2:
                    v2 = snd_bgm_playing();
                    if ((v2 & 0xFF) == 0) goto L_B1064;
                    goto L_B1070;
                case 3: case 4: case 5:
                    W32(a1 + 9660, v1 + 1);
                    goto L_B1070;
                case 6:
                    goto L_B1044;
                case 7:
                    config_apply(2, U8(a2 + 14834));
                    W32(a1 + 9660, 0);
                    goto L_B1070;
            }
            return;
        L_B1044:;
            bgm_play(I32(a1 + 9648));
        L_B1064:;
            W32(a1 + 9660, I32(a1 + 9660) + 1);
        }
        L_B1070:;
    }

    public static void volumes_restore()
    {
        config_apply(2, 0);
        config_apply(3, 0);
        config_apply(4, 0);
    }

    public static void audio_state_clear(int a1)
    {
        W32(a1 + 9680, 0);
        W32(a1 + 9648, 0);
        W32(a1 + 9652, 0);
        W32(a1 + 9656, 0);
        W32(a1 + 9660, 0);
        W32(a1 + 9664, 0);
        W32(a1 + 9668, 0);
        W32(a1 + 9672, 0);
        W32(a1 + 9676, 0);
        volumes_restore();
    }

    public static void config_apply_all(int g)
    {
        config_apply(2, U8(g + 14834));
        config_apply(3, U8(g + 14835));
        config_apply(4, U8(g + 14836));
        cfg_set(69, U8(g + 14832));
        cfg_set(70, U8(g + 14833));
        cfg_set(71, U8(g + 14834));
        cfg_set(72, U8(g + 14835));
        cfg_set(73, U8(g + 14836));
    }

    public static int chatter_text(int a1, int a2)
    {
        int v1 = 0;
        v1 = chatter_line(a1, a2);
        return v1;
    }
}
