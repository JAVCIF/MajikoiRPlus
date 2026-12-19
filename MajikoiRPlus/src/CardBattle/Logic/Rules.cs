#pragma warning disable CS0162, CS0164, CS0168, CS0219
namespace MajikoiRPlus.CardBattle;

public static partial class Kt
{
    static void capture_queue_clear()
    {
        int v1 = 0, v2 = 0, n1 = 0, v3 = 0;
        v1 = kt_state();
        v2 = 0;
        n1 = 20;
        do
        {
            v3 = v1 + v2;
            v2 = v2 + 4;
            W32(v3 + 180, -1);
            n1 = n1 - 1;
        } while (n1 != 0);
    }

    static void capture_queue_push(int a1)
    {
        int v1 = 0, v2 = 0, n1 = 0, v3 = 0, v4 = 0, v5 = 0, n2 = 0, v6 = 0, v7 = 0;
        v1 = kt_state();
        v2 = 0;
        n1 = 20;
        goto L_80BDC;
        L_80BD8:;
        n1 = n1 - 1;
        if (n1 == 0)
        {
            v4 = v1 + 180;
            v5 = v1 + 180;
            n2 = 20;
            v6 = v4 + 4;
            if (I32(v4) >= 0)
            {
                do
                {
                    v5 = v5 + 4;
                    n2 = n2 - 1;
                    if (n2 == 0) goto L_80BF4;
                    v7 = I32(v6);
                    v6 = v6 + 4;
                } while (v7 >= 0);
            }
            W32(v5, a1);
            return;
        }
        L_80BDC:;
        v3 = v1 + v2;
        v2 = v2 + 4;
        if (I32(v3 + 180) != a1) goto L_80BD8;
        L_80BF4:;
    }

    static int capture_queue_pop()
    {
        int v1 = 0, v2 = 0, n1 = 0, v3 = 0, v4 = 0;
        v1 = kt_state();
        v2 = v1 + 180;
        n1 = 20;
        v3 = v1 + 180;
        goto L_80C8C;
        L_80C84:;
        v3 = v3 + 4;
        n1 = n1 - 1;
        if (n1 == 0)
        {
            return -1;
        }
        L_80C8C:;
        v4 = I32(v2);
        v2 = v2 + 4;
        if (v4 < 0) goto L_80C84;
        W32(v3, -1);
        return v4;
    }

    static int capture_queue_count()
    {
        int v1 = 0, v2 = 0, n1 = 0, v3 = 0, v4 = 0;
        v1 = kt_state();
        v2 = 0;
        n1 = 20;
        v3 = 0;
        do
        {
            v4 = v1 + v2;
            v2 = v2 + 4;
            v3 = v3 + (I32(v4 + 180) >= 0 ? 1 : 0);
            n1 = n1 - 1;
        } while (n1 != 0);
        return v3;
    }

    static int board_can_capture(int a1)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0;
        int sp = Enter(192);
        v1 = kt_game();
        v2 = I32(v1 + 16);
        v3 = I32(v1 + 20);
        v4 = I32(v1 + (v3 * 40 + v2 * 200) + 316);
        if (v4 != 0)
        {
            if (v4 != 5)
            {
                if (v4 == 6)
                {
                    if (a1 != 1) goto L_814CC;
                    goto L_81518;
                }
            L_814CC:;
                if (a1 == 0)
                {
                    if ((uint)v4 > 6U) goto L_816F8;
                    switch (v4)
                    {
                        case 0: case 5:
                            goto L_816F8;
                        case 1:
                            goto L_8182C;
                        case 2:
                            goto L_81834;
                        case 3:
                            goto L_8183C;
                        case 4:
                            goto L_81844;
                        case 6:
                            goto L_816F0;
                    }
                    Leave(192); return 0;
                }
                if ((uint)v4 > 5U) goto L_816F8;
                switch (v4)
                {
                    case 0:
                        goto L_816F8;
                    case 1:
                        goto L_8183C;
                    case 2:
                        goto L_81844;
                    case 3:
                        goto L_8182C;
                    case 4:
                        goto L_81834;
                    case 5:
                        goto L_816F0;
                }
                Leave(192); return 0;
            }
            if (a1 != 0) goto L_816F0;
        }
        L_81518:;
        v5 = I32(v1 + 12);
        if ((uint)(I32(v5 * 20 + a1 * 124 + v1 + 88) - 117) <= 8U) goto L_81650;
        v6 = I32(v5 * 20 + a1 * 124 + v1 + 92);
        v7 = 0;
        v8 = 0;
        v9 = 0;
        v10 = v6 * 20 + 2811800;
        if (I32(v10) <= 0) goto L_81650;
        if (a1 != 0) goto L_81614;
        L_81590:;
        v11 = v10 + v7;
        v12 = (sbyte)U8(v11 + 4) + v3;
        v13 = (sbyte)U8(v11 + 12) + v2;
        L_815B0:;
        if ((uint)v13 <= 4U)
        {
            if ((uint)v12 <= 4U)
            {
                v14 = v12 * 40 + v13 * 200 + v1 + 316;
                if (a1 != 0) goto L_81690;
                v15 = I32(v14);
                if (v15 == 3) goto L_817A0;
                if (v15 == 4) goto L_816A8;
            }
        }
        L_815F8:;
        v7 = v7 + 1;
        if (I32(v10) <= v7) goto L_81638;
        v3 = I32(v1 + 20);
        v2 = I32(v1 + 16);
        if (a1 == 0) goto L_81590;
        L_81614:;
        v16 = v10 + v7;
        v12 = v3 - (sbyte)U8(v16 + 4);
        v13 = v2 - (sbyte)U8(v16 + 12);
        goto L_815B0;
        L_81638:;
        v17 = 1;
        if (v8 == 1) goto L_81654;
        v17 = 2;
        if (v9 == 1) goto L_81654;
        L_81650:;
        v17 = 0;
        L_81654:;
        return Leave(192, v17);
        L_81690:;
        v18 = I32(v14);
        if (v18 == 1) goto L_81744;
        if (v18 != 2) goto L_815F8;
        L_816A8:;
        v9 = 1;
        goto L_815F8;
        L_816F0:;
        v17 = -5;
        goto L_81654;
        L_816F8:;
        Leave(192);
        return -9;
        L_81744:;
        card_slot_to_record(I32(v5 * 20 + a1 * 124 + v1 + 88), sp + 112, sp + 120);
        card_slot_to_record(I32(v14 + 4), sp + 116, sp + 124);
        v19 = I32(sp + 120);
        if ((v19 & 1) != 0)
        {
            if ((I32(sp + 124) & 2) != 0) goto L_817F4;
            v8 = 0;
            goto L_815F8;
        }
        if ((v19 & 2) == 0)
        {
            if ((v19 & 4) == 0) goto L_817F4;
            if ((I32(sp + 124) & 1) != 0) goto L_817F4;
            v8 = 0;
            goto L_815F8;
        }
        if ((I32(sp + 124) & 4) != 0) goto L_817F4;
        L_81798:;
        v8 = 0;
        goto L_815F8;
        L_817A0:;
        card_slot_to_record(I32(v5 * 20 + a1 * 124 + v1 + 88), sp + 120, sp + 112);
        card_slot_to_record(I32(v14 + 4), sp + 124, sp + 116);
        v20 = I32(sp + 112);
        if ((v20 & 1) != 0)
        {
            if ((I32(sp + 116) & 2) != 0) goto L_817F4;
            v8 = 0;
            goto L_815F8;
        }
        if ((v20 & 2) == 0)
        {
            if ((v20 & 4) == 0) goto L_817F4;
            if ((I32(sp + 116) & 1) != 0) goto L_817F4;
            v8 = 0;
            goto L_815F8;
        }
        if ((I32(sp + 116) & 4) == 0) goto L_81798;
        L_817F4:;
        v8 = 1;
        goto L_815F8;
        L_8182C:;
        v17 = -1;
        goto L_81654;
        L_81834:;
        v17 = -2;
        goto L_81654;
        L_8183C:;
        v17 = -3;
        goto L_81654;
        L_81844:;
        v17 = -4;
        goto L_81654;
    }

    static int board_count_side(int a1)
    {
        int v1 = 0, v2 = 0, v3 = 0, n1 = 0, v4 = 0, v5 = 0, v6 = 0, cr1 = 0;
        v1 = kt_game();
        v2 = 0;
        v3 = 0;
        do
        {
            n1 = 5;
            v4 = v2 * 200 + v1 + 316;
            goto L_818EC;
        L_818D4:;
            if ((uint)(I32(v5) - 1) <= 1U) goto L_81910;
        L_818E4:;
            v4 = v4 + 40;
            n1 = n1 - 1;
            if (n1 == 0) goto L_8191C;
        L_818EC:;
            v5 = v4;
            if (a1 == 0) goto L_818D4;
            v6 = v4;
            if (a1 != 1) goto L_818E4;
            if ((uint)(I32(v6) - 3) > 1U) goto L_818E4;
        L_81910:;
            v3 = v3 + 1;
            v4 = v4 + 40;
            n1 = n1 - 1;
            if (n1 != 0) goto L_818EC;
        L_8191C:;
            cr1 = Cmp(v2, 4);
            v2 = v2 + 1;
        } while ((cr1 & 2) == 0);
        return v3;
    }

    static int board_count_free()
    {
        int v1 = 0, v2 = 0, v3 = 0, n1 = 0, v4 = 0, v5 = 0, v6 = 0, cr1 = 0;
        v1 = kt_game();
        v2 = 0;
        v3 = 0;
        L_8195C:;
        n1 = 5;
        v4 = v2 * 200 + v1 + 316;
        L_81970:;
        do
        {
            v5 = v4;
            v4 = v4 + 40;
            v6 = I32(v5);
            if (v6 == 0) goto L_819B8;
            if (v6 == 5) goto L_819B8;
            if (v6 == 6) goto L_819B8;
            n1 = n1 - 1;
        } while (n1 != 0);
        L_81998:;
        cr1 = Cmp(v2, 4);
        v2 = v2 + 1;
        if ((cr1 & 2) == 0) goto L_8195C;
        return v3;
        L_819B8:;
        v3 = v3 + 1;
        n1 = n1 - 1;
        if (n1 != 0) goto L_81970;
        goto L_81998;
    }

    static void board_clear(int a1)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, cr1 = 0, cr2 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, cr3 = 0, cr4 = 0;
        int v25 = 0;
        v1 = 0;
        v2 = kt_game();
        v3 = v2 + 2320;
        v4 = v2 + 312;
        v5 = v2 + 1316;
        do
        {
            v6 = 0;
            v7 = v1 * 200;
            v8 = v7 + 16;
            v9 = v4 + v7 + 4;
            v10 = v4 + v8 + 8;
            v11 = v5 + v7 + 4;
            v12 = v5 + v8 + 4;
            do
            {
                v13 = v10;
                v14 = v12;
                v12 = v12 + 40;
                v15 = I32(v10);
                if (v15 != 0)
                {
                    spr_delete(v15);
                }
                v16 = v10 - 4;
                W32(v13, 0);
                v17 = v9;
                v18 = I32(v14 + 4);
                v10 = v10 + 40;
                v9 = v9 + 40;
                W32(v17 + 4, -1);
                W32(v17 + 12, 0);
                W32(v16, 0);
                W32(v17, 0);
                if (v18 != 0)
                {
                    spr_delete(v18);
                }
                v19 = v11;
                cr1 = Cmp(v6, 4);
                W32(v14 + 4, 0);
                W32(v14, 0);
                v11 = v11 + 40;
                W32(v19 + 12, 0);
                W32(v19, 0);
                W32(v19 + 4, 0);
                v6 = v6 + 1;
            } while ((cr1 & 2) == 0);
            cr2 = Cmp(v1, 4);
            v1 = v1 + 1;
        } while ((cr2 & 2) == 0);
        v20 = 0;
        do
        {
            v21 = 0;
            v22 = v3 + v20 * 36 + 4;
            do
            {
                v23 = v22;
                if (a1 != 0)
                {
                    v25 = I32(v23);
                    if (v25 == 0) goto L_829A8;
                    spr_hide(v25);
                    goto L_829A8;
                }
                v24 = I32(v23);
                if (v24 != 0)
                {
                    spr_delete(v24);
                }
                W32(v23, a1);
            L_829A8:;
                cr3 = Cmp(v21, 8);
                v22 = v22 + 4;
                v21 = v21 + 1;
            } while ((cr3 & 2) == 0);
            cr4 = Cmp(v20, 8);
            v20 = v20 + 1;
        } while ((cr4 & 2) == 0);
        W32(v4, 0);
        W32(v5, 0);
        W32(v3, 0);
    }

    static void board_free(int a1)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, cr1 = 0, cr2 = 0, cr3 = 0;
        board_clear(a1);
        v1 = kt_game();
        v2 = 0;
        do
        {
            v3 = 0;
            v4 = v2 * 200;
            do
            {
                v5 = 0;
                v6 = v3 * 40 + v4 + v1 + 340;
                do
                {
                    v7 = v6;
                    v6 = v6 + 4;
                    v8 = I32(v7);
                    if (v8 != 0)
                    {
                        spr_delete(v8);
                    }
                    cr1 = Cmp(v5, 3);
                    W32(v7, 0);
                    v5 = v5 + 1;
                } while ((cr1 & 2) == 0);
                cr2 = Cmp(v3, 4);
                v3 = v3 + 1;
            } while ((cr2 & 2) == 0);
            cr3 = Cmp(v2, 4);
            v2 = v2 + 1;
        } while ((cr3 & 2) == 0);
    }

    static void board_reset_all()
    {
        board_clear(1);
        hand_clear(0);
        hand_clear(1);
    }

    static void board_random_free_cell()
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0;
        v1 = kt_game();
        v2 = I32(0x3065E0);
        if (v2 >= 0)
        {
            v3 = I32(0x3065E4);
            v4 = v1;
            if (v3 < 0) goto L_830C0;
            v5 = I32(v1 + 24);
            if (v5 > 2)
            {
                if (v5 == 3) goto L_83090;
                return;
            }
            if (v5 < 1)
            {
                if (v5 == 0) goto L_83090;
                goto L_83098;
            }
        L_83090:;
            W32(v1 + 20, v3);
            W32(v1 + 16, v2);
        L_83098:;
            return;
        }
        v4 = v1;
        L_830C0:;
        do
        {
            v6 = rand();
            v7 = v6 / 5;
            v8 = v6 - v7 * 5;
            v9 = rand();
            v10 = v9 / 5;
            v11 = v9 - v10 * 5;
            v12 = I32(v4 + (v11 * 40 + v8 * 200) + 316);
            if (v12 == 0) goto L_8314C;
            if (v12 == 5) goto L_8314C;
        } while (v12 != 6);
        L_8314C:;
        W32(0x3065E4, v11);
        W32(0x3065E0, v8);
        W32(v1 + 20, v11);
        W32(v1 + 16, v8);
    }

    static void board_place_card(int a1)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, cr1 = 0, cr2 = 0, v11 = 0, v12 = 0;
        int v13 = 0, v14 = 0, v15 = 0, cr3 = 0, cr4 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0;
        int v25 = 0, v26 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0;
        int v39 = 0, v40 = 0, v41 = 0, v42 = 0, v43 = 0, v44 = 0, cr5 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0, v51 = 0;
        int n1 = 0, v52 = 0, v53 = 0, v54 = 0, v55 = 0, v56 = 0, v57 = 0, v58 = 0, v59 = 0, v60 = 0, v61 = 0, v62 = 0, v63 = 0, v64 = 0;
        int v65 = 0, v66 = 0, v67 = 0, cr6 = 0, cr7 = 0, v68 = 0, v69 = 0, v70 = 0, v71 = 0, cr8 = 0, v72 = 0, v73 = 0, v74 = 0, v75 = 0;
        int v76 = 0, v77 = 0, v78 = 0, v79 = 0, v80 = 0, v81 = 0, v82 = 0, v83 = 0, cr9 = 0, cr10 = 0, v84 = 0, v85 = 0, v86 = 0, v87 = 0;
        int cr11 = 0, v88 = 0, v89 = 0, v90 = 0, v91 = 0, v92 = 0, v93 = 0, v94 = 0, v95 = 0, v96 = 0, v97 = 0, v98 = 0, v99 = 0, v100 = 0;
        int v101 = 0, v102 = 0, v103 = 0, v104 = 0, v105 = 0, v106 = 0, v107 = 0, v108 = 0, n2 = 0, v109 = 0, v110 = 0, v111 = 0, v112 = 0, v113 = 0;
        int v114 = 0, v115 = 0, v116 = 0;
        int sp = Enter(336);
        AchPlaceBegin(a1);
        v1 = 0;
        v2 = kt_game();
        v3 = v2 + 312;
        do
        {
            v4 = 0;
            v5 = v1 * 200 + v2 + 1340;
            do
            {
                v6 = v5;
                v7 = I32(v5);
                if (v7 != 0)
                {
                    spr_delete(v7);
                }
                v8 = v5 - 4;
                v9 = v5 - 20;
                v10 = v5 - 8;
                cr1 = Cmp(v4, 4);
                v5 = v5 + 40;
                W32(v6, 0);
                W32(v10, 0);
                W32(v8, 0);
                W32(v9, 0);
                v4 = v4 + 1;
            } while ((cr1 & 2) == 0);
            cr2 = Cmp(v1, 4);
            v1 = v1 + 1;
        } while ((cr2 & 2) == 0);
        v11 = 0;
        do
        {
            v12 = 0;
            v13 = v11 * 36 + v2 + 2324;
            do
            {
                v14 = v13;
                v13 = v13 + 4;
                v15 = I32(v14);
                if (v15 != 0)
                {
                    spr_hide(v15);
                }
                cr3 = Cmp(v12, 8);
                v12 = v12 + 1;
            } while ((cr3 & 2) == 0);
            cr4 = Cmp(v11, 8);
            v11 = v11 + 1;
        } while ((cr4 & 2) == 0);
        v16 = I32(v2 + 12);
        v17 = a1 * 4;
        v18 = a1 * 128;
        W32(sp + 184, v17);
        W32(sp + 188, v18);
        v19 = I32(v16 * 20 + (v18 - v17) + v2 + 88);
        if (a1 == 0)
        {
            v20 = 1;
            v21 = 2;
            v22 = -64;
            goto L_86148;
        }
        v20 = 3;
        v21 = 4;
        v22 = -1;
        L_86148:;
        v23 = I32(v2 + 16);
        v24 = I32(v2 + 20);
        v25 = I32(v3 + (v24 * 40 + v23 * 200) + 4);
        if (v25 != 0)
        {
            if (v25 != 5)
            {
                v26 = 0;
                if (v25 != 6) goto L_86284;
            }
        }
        if (a1 != 0)
        {
            v26 = v25 == 6 ? 1 : 0;
            goto L_861AC;
        }
        v26 = v25 == 5 ? 1 : 0;
        L_861AC:;
        spr_get_src(I32(v16 * 20 + (v18 - v17) + v2 + 100), sp + 112, sp + 114, sp + 116, sp + 118);
        W32(v3 + (v24 * 40 + v23 * 200) + 4, v20);
        v27 = I32(v16 * 20 + (v18 - v17) + v2 + 96);
        W32(v3 + (v24 * 40 + v23 * 200) + 8, I32(v16 * 20 + (v18 - v17) + v2 + 88));
        v28 = I32(v16 * 20 + (v18 - v17) + v2 + 92);
        W32(v3 + (v24 * 40 + v23 * 200) + 16, I32(v16 * 20 + (v18 - v17) + v2 + 104));
        W32(v3 + (v24 * 40 + v23 * 200) + 12, v28);
        W32(v3 + (v24 * 40 + v23 * 200) + 20, v27);
        v29 = spr_create_from_tex(v27, 480, 1);
        W32(v3 + (v24 * 40 + v23 * 200) + 24, v29);
        spr_set_wrap_u(v29, 1);
        spr_set_wrap_v(I32(v3 + (v24 * 40 + v23 * 200) + 24), 1);
        spr_set_rect(I32(v3 + (v24 * 40 + v23 * 200) + 24), 0, 0, 150, 211);
        spr_set_src(I32(v3 + (v24 * 40 + v23 * 200) + 24), U16(sp + 112), U16(sp + 114), 150, 211);
        spr_set_colour(I32(v3 + (v24 * 40 + v23 * 200) + 24), 255, v22 & 0xFF, 192, 255);
        if (a1 == 1)
        {
            spr_set_blend(I32(v3 + (v24 * 40 + v23 * 200) + 24), 3);
        }
        L_86284:;
        if ((uint)(v19 - 117) <= 8U) goto L_86608;
        v30 = I32(v16 * 20 + (v18 - v17) + v2 + 92);
        v31 = v30 * 20 + 2811800;
        if (I32(v31) <= 0) goto L_8643C;
        v32 = 0;
        L_862BC:;
        if (a1 != 0)
        {
            v48 = v32 + v31;
            v34 = I32(v2 + 20) - (sbyte)U8(v48 + 4);
            v35 = I32(v2 + 16) - (sbyte)U8(v48 + 12);
            goto L_862E8;
        }
        v33 = v32 + v31;
        v34 = (sbyte)U8(v33 + 4) + I32(v2 + 20);
        v35 = (sbyte)U8(v33 + 12) + I32(v2 + 16);
        L_862E8:;
        if ((uint)v35 <= 4U)
        {
            if ((uint)v34 <= 4U)
            {
                v36 = v34 * 8;
                v37 = v34 * 32;
                v38 = v35 * 200;
                v39 = I32(v3 + (v36 + v37 + v38) + 4);
                if (v39 != 0)
                {
                    if (a1 != 0)
                    {
                        if ((uint)(v39 - 3) <= 1U) goto L_8642C;
                        if (v39 == 5) goto L_8642C;
                        if (v39 == 6) goto L_8642C;
                        if (v39 == 1) goto L_86C98;
                        if (v39 != 2) goto L_8642C;
                        if ((uint)(I32(v16 * 20 + (v18 - v17) + v2 + 88) - 117) > 8U) goto L_86364;
                        v49 = I32(v3 + (v36 + v37 + v38) + 24);
                        W32(v3 + (v36 + v37 + v38) + 4, 0);
                        W32(v3 + (v36 + v37 + v38) + 8, 0);
                        W32(v3 + (v36 + v37 + v38) + 12, 0);
                        W32(v3 + (v36 + v37 + v38) + 16, 0);
                        W32(v3 + (v36 + v37 + v38) + 20, 0);
                        if (v49 == 0) goto L_8642C;
                        spr_delete(v49);
                        W32(v3 + (v36 + v37 + v38) + 24, 0);
                        goto L_8642C;
                    }
                    if ((uint)(v39 - 1) <= 1U) goto L_8642C;
                    if (v39 == 5) goto L_8642C;
                    if (v39 == 6) goto L_8642C;
                    if (v39 == 3) goto L_86BC8;
                    if (v39 != 4) goto L_8642C;
                    if ((uint)(I32(v16 * 20 + (v18 - v17) + v2 + 88) - 117) <= 8U)
                    {
                        v112 = I32(v3 + (v36 + v37 + v38) + 24);
                        W32(v3 + (v36 + v37 + v38) + 4, a1);
                        W32(v3 + (v36 + v37 + v38) + 8, a1);
                        W32(v3 + (v36 + v37 + v38) + 12, a1);
                        W32(v3 + (v36 + v37 + v38) + 16, a1);
                        W32(v3 + (v36 + v37 + v38) + 20, a1);
                        if (v112 == 0) goto L_8642C;
                        spr_delete(v112);
                        W32(v3 + (v36 + v37 + v38) + 24, a1);
                        goto L_8642C;
                    }
                }
            L_86364:;
                W32(v3 + (v36 + v37 + v38) + 4, v21);
                W32(v3 + (v36 + v37 + v38) + 16, 0);
                W32(v3 + (v36 + v37 + v38) + 8, 0);
                W32(v3 + (v36 + v37 + v38) + 12, 0);
                v40 = scr_get_white_tex();
                v41 = I32(v3 + (v36 + v37 + v38) + 24);
                W32(v3 + (v36 + v37 + v38) + 20, v40);
                if (v41 != 0)
                {
                    spr_delete(v41);
                }
                v42 = spr_create_from_tex(I32(v3 + (v36 + v37 + v38) + 20), 480, 1);
                W32(v3 + (v36 + v37 + v38) + 24, v42);
                spr_set_wrap_u(v42, 1);
                spr_set_wrap_v(I32(v3 + (v36 + v37 + v38) + 24), 1);
                spr_set_rect(I32(v3 + (v36 + v37 + v38) + 24), 0, 0, 150, 211);
                spr_set_src(I32(v3 + (v36 + v37 + v38) + 24), 0, 0, 32, 32);
                spr_set_colour(I32(v3 + (v36 + v37 + v38) + 24), 255, v22 & 0xFF, 192, 128);
            }
        }
        L_8642C:;
        v32 = v32 + 1;
        if (I32(v31) > v32) goto L_862BC;
        L_8643C:;
        if (a1 != 0) goto L_86480;
        L_86440:;
        v43 = 0;
        do
        {
            v44 = I32(v2 + v43 + 100);
            if (v44 != 0)
            {
                spr_set_colour(v44, 255, 255, 255, 255);
            }
            cr5 = Cmp(v43, 80);
            v43 = v43 + 20;
        } while ((cr5 & 2) == 0);
        L_86480:;
        v45 = I32(v16 * 20 + (v18 - v17) + v2 + 100);
        if (v45 != 0)
        {
            spr_delete(v45);
            W32(v16 * 20 + (v18 - v17) + v2 + 100, 0);
        }
        v46 = I32(sp + 188);
        v47 = I32(sp + 184);
        W32(v16 * 20 + (v18 - v17) + v2 + 88, -1);
        W32(v16 * 20 + (v18 - v17) + v2 + 92, 0);
        W32(v16 * 20 + (v18 - v17) + v2 + 104, 0);
        W32(v16 * 20 + (v18 - v17) + v2 + 96, 0);
        W32(v2 + (v46 - v47) + 64, 1);
        W32(v16 * 20 + (v18 - v17) + v2 + 100, 0);
        AchPlaceEnd(a1);
        Leave(336);
        return;
        L_86608:;
        v50 = I32(v2 + 16);
        v51 = 0;
        n1 = 4;
        W32(sp + 144, v50 - 1);
        v52 = I32(v2 + 20);
        W32(sp + 148, v50 + 1);
        W32(sp + 136, v52 - 1);
        W32(sp + 156, v50);
        W32(sp + 140, v52 + 1);
        W32(sp + 128, v52);
        W32(sp + 132, v52);
        W32(sp + 152, v50);
        do
        {
            v53 = v51 + (sp + 144);
            v54 = v51 + (sp + 128);
            v51 = v51 + 4;
            if ((uint)I32(v53) <= 4U)
            {
                v55 = I32(v54);
                if (v55 >= 0)
                {
                    if (v55 <= 4) goto L_8669C;
                }
            }
            W32(v54, -1);
            W32(v53, -1);
        L_8669C:;
            n1 = n1 - 1;
        } while (n1 != 0);
        if (a1 != 0) goto L_86788;
        v56 = 0;
        v57 = I32(sp + 132);
        v58 = I32(sp + 128);
        v59 = I32(sp + 144);
        v60 = I32(sp + 148);
        v61 = I32(sp + 152);
        v62 = I32(sp + 156);
        v63 = I32(sp + 140);
        W32(sp + 160, I32(sp + 136));
        W32(sp + 164, v57);
        W32(sp + 168, v58);
        L_866D4:;
        v64 = 0;
        v65 = v56 * 200;
        L_866DC:;
        v66 = v64 * 32;
        v67 = v64 * 8;
        if (I32(v3 + (v67 + v66 + v65) + 4) == 3)
        {
            card_slot_to_record(I32(v3 + (v67 + v66 + v65) + 8), sp + 124, sp + 120);
            if ((I32(sp + 120) & 8) == 0) goto L_86704;
            if (I32(2811880) <= 0) goto L_86704;
            v88 = 0;
            v89 = 0x2AE7F4;
            goto L_868C0;
        }
        L_86704:;
        cr6 = Cmp(v64, 4);
        v64 = v64 + 1;
        if ((cr6 & 2) == 0) goto L_866DC;
        cr7 = Cmp(v56, 4);
        v56 = v56 + 1;
        if ((cr7 & 2) == 0) goto L_866D4;
        v68 = 0;
        do
        {
            v69 = v68 + (sp + 128);
            v70 = I32(v68 + (sp + 144));
            if (v70 >= 0)
            {
                v71 = I32(v69);
                if (v71 >= 0)
                {
                    if (I32(v3 + (v71 * 40 + v70 * 200) + 4) == 4)
                    {
                        v103 = I32(v3 + (v71 * 40 + v70 * 200) + 24);
                        W32(v3 + (v71 * 40 + v70 * 200) + 4, 0);
                        W32(v3 + (v71 * 40 + v70 * 200) + 8, 0);
                        W32(v3 + (v71 * 40 + v70 * 200) + 12, 0);
                        W32(v3 + (v71 * 40 + v70 * 200) + 16, 0);
                        W32(v3 + (v71 * 40 + v70 * 200) + 20, 0);
                        if (v103 == 0) goto L_86778;
                        spr_delete(v103);
                        W32(v3 + (v71 * 40 + v70 * 200) + 24, 0);
                    }
                }
            }
        L_86778:;
            cr8 = Cmp(v68, 12);
            v68 = v68 + 4;
        } while ((cr8 & 2) == 0);
        goto L_86440;
        L_86788:;
        v72 = 0;
        v73 = I32(sp + 148);
        v74 = I32(sp + 128);
        v75 = I32(sp + 152);
        v76 = I32(sp + 156);
        v77 = I32(sp + 140);
        v78 = I32(sp + 136);
        v79 = I32(sp + 132);
        W32(sp + 180, I32(sp + 144));
        W32(sp + 172, v73);
        W32(sp + 176, v74);
        L_867B8:;
        v80 = 0;
        v81 = v72 * 200;
        L_867C0:;
        v82 = v80 * 32;
        v83 = v80 * 8;
        if (I32(v3 + (v83 + v82 + v81) + 4) == 1)
        {
            card_slot_to_record(I32(v3 + (v83 + v82 + v81) + 8), sp + 124, sp + 120);
            if ((I32(sp + 120) & 8) == 0) goto L_867E8;
            if (I32(2811880) <= 0) goto L_867E8;
            v95 = 0;
            v96 = 0x2AE7F4;
            goto L_869DC;
        }
        L_867E8:;
        cr9 = Cmp(v80, 4);
        v80 = v80 + 1;
        if ((cr9 & 2) == 0) goto L_867C0;
        cr10 = Cmp(v72, 4);
        v72 = v72 + 1;
        if ((cr10 & 2) == 0) goto L_867B8;
        v84 = 0;
        do
        {
            v85 = v84 + (sp + 128);
            v86 = I32(v84 + (sp + 144));
            if (v86 >= 0)
            {
                v87 = I32(v85);
                if (v87 >= 0)
                {
                    if (I32(v3 + (v87 * 40 + v86 * 200) + 4) == 2)
                    {
                        v102 = I32(v3 + (v87 * 40 + v86 * 200) + 24);
                        W32(v3 + (v87 * 40 + v86 * 200) + 4, 0);
                        W32(v3 + (v87 * 40 + v86 * 200) + 8, 0);
                        W32(v3 + (v87 * 40 + v86 * 200) + 12, 0);
                        W32(v3 + (v87 * 40 + v86 * 200) + 16, 0);
                        W32(v3 + (v87 * 40 + v86 * 200) + 20, 0);
                        if (v102 == 0) goto L_8685C;
                        spr_delete(v102);
                        W32(v3 + (v87 * 40 + v86 * 200) + 24, 0);
                    }
                }
            }
        L_8685C:;
            cr11 = Cmp(v84, 12);
            v84 = v84 + 4;
        } while ((cr11 & 2) == 0);
        goto L_86480;
        L_868AC:;
        v88 = v88 + 1;
        v89 = v89 + 1;
        if (I32(2811880) <= v88) goto L_86704;
        L_868C0:;
        v90 = U8(v89 - 8);
        v91 = (sbyte)U8(v89) + v56;
        if ((uint)v91 > 4U) goto L_868AC;
        v92 = (sbyte)v90 + v64;
        if ((uint)v92 > 4U) goto L_868AC;
        if (I32(v3 + (v92 * 40 + v91 * 200) + 4) != 4) goto L_868AC;
        v93 = 0;
        if (v91 == v59)
        {
            v93 = v92 == I32(sp + 168) ? 1 : 0;
        }
        if (v91 == v60)
        {
            if (v92 != I32(sp + 164)) goto L_86934;
            v93 = 1;
        }
        L_86934:;
        if (v91 == v61)
        {
            if (v92 != I32(sp + 160)) goto L_8693C;
            v93 = 1;
        }
        L_8693C:;
        if (v91 == v62)
        {
            if (v92 != v63) goto L_86944;
            goto L_8694C;
        }
        L_86944:;
        if (v93 != 1) goto L_868AC;
        L_8694C:;
        v94 = I32(v3 + (v92 * 40 + v91 * 200) + 24);
        W32(v3 + (v92 * 40 + v91 * 200) + 4, 5);
        W32(v3 + (v92 * 40 + v91 * 200) + 8, 0);
        W32(v3 + (v92 * 40 + v91 * 200) + 12, 0);
        W32(v3 + (v92 * 40 + v91 * 200) + 16, 0);
        W32(v3 + (v92 * 40 + v91 * 200) + 20, 0);
        if (v94 == 0) goto L_868AC;
        spr_delete(v94);
        W32(v3 + (v92 * 40 + v91 * 200) + 24, 0);
        goto L_868AC;
        L_869C8:;
        v95 = v95 + 1;
        v96 = v96 + 1;
        if (I32(2811880) <= v95) goto L_867E8;
        L_869DC:;
        v97 = U8(v96 - 8);
        v98 = v72 - (sbyte)U8(v96);
        if ((uint)v98 > 4U) goto L_869C8;
        v99 = v80 - (sbyte)v97;
        if ((uint)v99 > 4U) goto L_869C8;
        if (I32(v3 + (v99 * 40 + v98 * 200) + 4) != 2) goto L_869C8;
        v100 = 0;
        if (v98 == I32(sp + 180))
        {
            v100 = v99 == I32(sp + 176) ? 1 : 0;
        }
        if (v98 == I32(sp + 172))
        {
            if (v99 != v79) goto L_86A58;
            v100 = 1;
        }
        L_86A58:;
        if (v98 == v75)
        {
            if (v99 != v78) goto L_86A60;
            v100 = 1;
        }
        L_86A60:;
        if (v98 == v76)
        {
            if (v99 != v77) goto L_86A68;
            goto L_86A70;
        }
        L_86A68:;
        if (v100 != 1) goto L_869C8;
        L_86A70:;
        v101 = I32(v3 + (v99 * 40 + v98 * 200) + 24);
        W32(v3 + (v99 * 40 + v98 * 200) + 4, 6);
        W32(v3 + (v99 * 40 + v98 * 200) + 8, 0);
        W32(v3 + (v99 * 40 + v98 * 200) + 12, 0);
        W32(v3 + (v99 * 40 + v98 * 200) + 16, 0);
        W32(v3 + (v99 * 40 + v98 * 200) + 20, 0);
        if (v101 == 0) goto L_869C8;
        spr_delete(v101);
        W32(v3 + (v99 * 40 + v98 * 200) + 24, 0);
        goto L_869C8;
        L_86BC8:;
        card_slot_to_record(I32(v16 * 20 + (v18 - v17) + v2 + 88), sp + 128, sp + 144);
        card_slot_to_record(I32(v3 + (v36 + v37 + v38) + 8), sp + 132, sp + 148);
        v104 = I32(sp + 144);
        if ((v104 & 1) == 0)
        {
            if ((v104 & 2) == 0)
            {
                if ((v104 & 4) == 0)
                {
                    v105 = 0;
                    if ((v104 & 8) == 0) goto L_86C08;
                    v105 = (I32(sp + 148) ^ 8) >> 3 & 1;
                    goto L_86C08;
                }
                v105 = I32(sp + 148) & 1;
                goto L_86C08;
            }
            v105 = I32(sp + 148) >> 2 & 1;
            goto L_86C08;
        }
        v105 = I32(sp + 148) >> 1 & 1;
        L_86C08:;
        if (v26 == 1)
        {
            if ((I32(sp + 148) & 8) == 0) goto L_86C10;
            v105 = 1;
            W32(0x3065E8, I32(0x3065E8) + 4);
            goto L_86C1C;
        }
        L_86C10:;
        if ((v105 & 0xFF) == 0) goto L_8642C;
        L_86C1C:;
        if (a1 == 0)
        {
            v116 = card_owned(I32(v3 + (v36 + v37 + v38) + 8));
            if ((v116 & 0xFF) != 0) goto L_86C20;
            capture_queue_push(I32(v3 + (v36 + v37 + v38) + 8));
        }
        L_86C20:;
        v106 = kt_state();
        v107 = 0;
        v108 = v106 + 3624;
        n2 = 8;
        do
        {
            v109 = I32(v108);
            v108 = v108 + 24;
            if (v109 == 0)
            {
                v113 = v107 * 24 + v106 + 3624;
                if (v113 != 0)
                {
                    W32(v113, 1);
                    v114 = I32(v36 + v37 + v38 + v106 + 852);
                    W32(v113 + 4, I32(v36 + v37 + v38 + v106 + 844));
                    W32(v113 + 20, v114);
                    W32(v113 + 8, v35);
                    W32(v113 + 12, v34);
                    W32(v113 + 16, a1);
                }
                W32(v3 + (v36 + v37 + v38) + 4, v21);
                W32(v3 + (v36 + v37 + v38) + 16, 0);
                W32(v3 + (v36 + v37 + v38) + 8, 0);
                W32(v3 + (v36 + v37 + v38) + 12, 0);
                v115 = scr_get_white_tex();
                W32(v3 + (v36 + v37 + v38) + 20, v115);
                goto L_86C78;
            }
            v107 = v107 + 1;
            n2 = n2 - 1;
        } while (n2 != 0);
        W32(v3 + (v36 + v37 + v38) + 4, v21);
        W32(v3 + (v36 + v37 + v38) + 16, 0);
        W32(v3 + (v36 + v37 + v38) + 8, 0);
        W32(v3 + (v36 + v37 + v38) + 12, 0);
        v110 = scr_get_white_tex();
        W32(v3 + (v36 + v37 + v38) + 20, v110);
        if ((v105 & 0xFF) == 0) goto L_8642C;
        L_86C78:;
        spr_set_colour(I32(v3 + (v36 + v37 + v38) + 24), 255, v22 & 0xFF, 192, 255);
        goto L_8642C;
        L_86C98:;
        card_slot_to_record(I32(v16 * 20 + (v18 - v17) + v2 + 88), sp + 144, sp + 128);
        card_slot_to_record(I32(v3 + (v36 + v37 + v38) + 8), sp + 148, sp + 132);
        v111 = I32(sp + 128);
        if ((v111 & 1) == 0)
        {
            if ((v111 & 2) == 0)
            {
                if ((v111 & 4) == 0)
                {
                    v105 = 0;
                    if ((v111 & 8) == 0) goto L_86CD8;
                    v105 = (I32(sp + 132) ^ 8) >> 3 & 1;
                    goto L_86CD8;
                }
                v105 = I32(sp + 132) & 1;
                goto L_86CD8;
            }
            v105 = I32(sp + 132) >> 2 & 1;
            goto L_86CD8;
        }
        v105 = I32(sp + 132) >> 1 & 1;
        L_86CD8:;
        if (v26 != 1) goto L_86C10;
        if ((I32(sp + 132) & 8) == 0) goto L_86C10;
        v105 = 1;
        W32(3171820, I32(3171820) + 4);
        goto L_86C1C;
    }
}
