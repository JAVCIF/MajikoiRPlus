#pragma warning disable CS0162, CS0164, CS0168, CS0219
namespace MajikoiRPlus.Mahjong;

public static partial class Mj
{
    public static int mj_get_task()
    {
        return I32(3170960);
    }

    public static void mj_reset_task_ptr()
    {
        W32(3170960, 0);
    }

    public static void mj_is_task_active()
    {
    }

    public static void mj_task_noop()
    {
    }

    public static void mj_free_task()
    {
        int v1 = 0;
        v1 = mj_get_task();
        if (v1 != 0)
        {
            mem_free(v1);
        }
        W32(v1 + 8, 0);
        W32(v1, 0);
        W32(v1 + 4, 0);
        W32(3170960, 0);
    }

    public static void mj_task_step()
    {
        int v1 = 0, v2 = 0, v3 = 0;
        v1 = mj_get_task();
        if (v1 != 0)
        {
            v2 = I32(v1);
            if (v2 == 2)
            {
                mj_free_task();
                W32(v1, 0);
                return;
            }
            if (v2 == 3)
            {
                v3 = mj_is_alive();
                if ((v3 & 0xFF) != 0) goto L_74D34;
                W32(v1, 2);
                return;
            }
            if (v2 == 1)
            {
                mj_activate();
                W32(v1, 3);
                return;
            }
        }
        L_74D34:;
    }

    public static void mj_task_exit()
    {
        if (I32(3170960) == 0)
        {
            return;
        }
        mj_free_task();
    }

    public static void mj_create_task()
    {
        int v1 = 0, v2 = 0;
        v1 = mem_alloc(360);
        W32(3170960, v1);
        v2 = mj_get_task();
        scr_fade_colour(0, 0, 0, 255);
        scr_fade_out(350);
        W32(v2 + 8, 0);
        W32(v2, 1);
        W32(v2 + 4, 0);
        mj_create_object();
    }

    public static int mj_is_alive()
    {
        return I32(3302920) == 1 ? 1 : 0;
    }

    public static void mj_stub_ret0_a()
    {
    }

    public static void mj_stub_noop_a()
    {
    }

    public static void mj_saveui_stub_noop()
    {
    }

    public static int mj_saveui_stub_busy()
    {
        return 0;
    }

    public static int mj_saveui_stub_result()
    {
        return 0;
    }

    public static void mj_stub_ret0_b()
    {
    }

    public static void mj_stub_noop_b()
    {
    }

    public static void mj_activate()
    {
        int v1 = 0, v2 = 0, v3 = 0;
        v1 = obj_find(0x255988);
        obj_set_update(v1, 1);
        obj_set_draw(v1, 1);
        v2 = obj_find(0x255988);
        v3 = obj_get_work(v2);
        W32(v3, 1);
    }

    public static void mj_activate_pending()
    {
        int v1 = 0;
        if (I32(3302920) != 0)
        {
            v1 = I32(0x32660C);
            if (v1 != 0)
            {
                if (v1 != 1) goto L_93FE4;
                mj_activate();
                W32(0x32660C, 2);
                goto L_93FE4;
            }
            W32(0x32660C, 1);
        }
        L_93FE4:;
    }

    public static void mj_destroy()
    {
        int v1 = 0;
        workarea_free();
        mj_module_exit_noop();
        W32(0x32660C, 0);
        W32(3302920, 0);
        v1 = obj_find(0x255988);
        obj_delete(v1);
        mj_free_task();
    }

    public static void mj_exit_to_title()
    {
        mj_destroy();
        title_set_substate(2);
        title_set_timer(120);
    }

    public static void mj_create_object()
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0;
        int sp = Enter(288);
        v1 = U8(0x25598C);
        v2 = U8(0x25598D);
        v3 = U8(0x25598E);
        v4 = U8(0x25598B);
        v5 = U8(0x25598F);
        v6 = U8(2447760);
        v7 = U8(0x255991);
        v8 = U8(0x255992);
        v9 = U8(0x255993);
        v10 = U8(0x255994);
        v11 = U8(0x255995);
        v12 = U8(0x255996);
        v13 = U8(0x255997);
        v14 = U8(0x255989);
        v15 = U8(0x25598A);
        v16 = U8(0x255998);
        W8(sp + 112, U8(0x255988));
        W8(sp + 113, v14);
        W8(sp + 114, v15);
        W8(sp + 116, v1);
        W8(sp + 117, v2);
        W8(sp + 118, v3);
        W8(sp + 115, v4);
        W8(sp + 119, v5);
        W8(sp + 120, v6);
        W8(sp + 121, v7);
        W8(sp + 122, v8);
        W8(sp + 123, v9);
        W8(sp + 124, v10);
        W8(sp + 125, v11);
        W8(sp + 126, v12);
        W8(sp + 127, v13);
        W8(sp + 129, U8(0x255999));
        W32(sp + 164, fn_mj_update_cb);
        W32(sp + 168, fn_mj_stub_noop_b);
        W32(sp + 152, 26328);
        W32(sp + 156, fn_mj_init_cb);
        W32(sp + 160, fn_mj_draw_cb);
        W8(sp + 128, v16);
        W32(sp + 148, 128);
        W32(sp + 144, 128);
        v17 = obj_create(sp + 112, 0);
        obj_set_update(v17, 0);
        obj_set_draw(v17, 0);
        W32(0x32660C, 0);
        W32(3302920, 1);
        mj_module_init_noop();
        workarea_alloc();
        Leave(288);
    }

    public static void mj_update_cb(int a1)
    {
        mj_main(a1);
    }

    public static void mj_draw_cb()
    {
        mj_draw_noop();
    }

    public static int mj_init_cb(int a1)
    {
        mj_init(a1);
        return 1;
    }

    public static void mj_draw_noop()
    {
    }

    public static void scene_queue_transition(int a1, int a2, int a3, int a4, int a5, int a6, int a7, int a8, int a9, int a10, int a11)
    {
        W32(a1 + 20, a7);
        W32(a1 + 36, a11);
        W32(a1, a2);
        W32(a1 + 4, a3);
        W32(a1 + 8, a4);
        W32(a1 + 12, a5);
        W32(a1 + 16, a6);
        W32(a1 + 24, a8);
        W32(a1 + 28, a9);
        W32(a1 + 32, a10);
    }

    public static void scene_select(int obj, int a2, int a3, int a4, int a5)
    {
        int v1 = 0;
        W32(a2 + 4, 0);
        W32(a2 + 12, -1);
        W32(a2 + 8, 0);
        W32(a2 + 36, 0);
        W32(a2, 0);
        if ((uint)a3 > 26U)
        {
            return;
        }
        W32(a2 + 4, a4);
        W32(a2 + 8, 1);
        W32(a2 + 12, a3);
        W32(a2, a4);
        v1 = a3 * 92 + obj + 23000;
        W32(a2 + 36, v1);
        W32(v1 + 4, a5);
        switch (a3)
        {
            case 0:
                W32(a2 + 32, fn_scene0_phase6);
                W32(a2 + 16, fn_scene0_init);
                W32(a2 + 20, fn_scene0_begin);
                W32(a2 + 28, fn_scene0_phase4);
                W32(a2 + 24, fn_scene0_update);
                return;
            case 1:
                W32(a2 + 32, fn_scene1_phase6);
                W32(a2 + 16, fn_scene1_init);
                W32(a2 + 20, fn_scene1_begin);
                W32(a2 + 28, fn_scene1_phase4);
                W32(a2 + 24, fn_scene1_update);
                return;
            case 2:
                W32(a2 + 32, fn_scene2_phase6);
                W32(a2 + 16, fn_scene2_init);
                W32(a2 + 20, fn_scene2_begin);
                W32(a2 + 28, fn_scene2_phase4);
                W32(a2 + 24, fn_scene2_update);
                return;
            case 3: case 11: case 17: case 18: case 19: case 20: case 21: case 22: case 23: case 24:
                goto L_943E4;
            case 4:
                W32(a2 + 32, fn_scene4_phase6);
                W32(a2 + 16, fn_scene4_init);
                W32(a2 + 20, fn_scene4_begin);
                W32(a2 + 28, fn_scene4_phase4);
                W32(a2 + 24, fn_scene4_update);
                return;
            case 5:
                W32(a2 + 32, fn_scene5_phase6);
                W32(a2 + 16, fn_scene5_init);
                W32(a2 + 20, fn_scene5_begin);
                W32(a2 + 28, fn_scene5_phase4);
                W32(a2 + 24, fn_scene5_update);
                return;
            case 6:
                W32(a2 + 32, fn_scene6_phase6);
                W32(a2 + 16, fn_scene6_init);
                W32(a2 + 20, fn_scene6_begin);
                W32(a2 + 28, fn_scene6_phase4);
                W32(a2 + 24, fn_scene6_update);
                return;
            case 7:
                W32(a2 + 32, fn_scene7_phase6);
                W32(a2 + 16, fn_scene7_init);
                W32(a2 + 20, fn_scene7_begin);
                W32(a2 + 28, fn_scene7_phase4);
                W32(a2 + 24, fn_scene7_update);
                return;
            case 8:
                W32(a2 + 32, fn_scene8_phase6);
                W32(a2 + 16, fn_scene8_init);
                W32(a2 + 20, fn_scene8_begin);
                W32(a2 + 28, fn_scene8_phase4);
                W32(a2 + 24, fn_scene8_update);
                return;
            case 9:
                W32(a2 + 32, fn_scene9_phase6);
                W32(a2 + 16, fn_scene9_init);
                W32(a2 + 20, fn_scene9_begin);
                W32(a2 + 28, fn_scene9_phase4);
                W32(a2 + 24, fn_scene9_update);
                return;
            case 10:
                W32(obj + 936, 1);
                W32(a2 + 32, fn_scene13_phase6);
                W32(a2 + 16, fn_scene13_init);
                W32(a2 + 20, fn_scene13_begin);
                W32(a2 + 28, fn_scene13_phase4);
                W32(a2 + 24, fn_scene13_update);
                return;
            case 12:
                W32(a2 + 32, fn_scene12_phase6);
                W32(a2 + 16, fn_scene12_init);
                W32(a2 + 20, fn_scene12_begin);
                W32(a2 + 28, fn_scene12_phase4);
                W32(a2 + 24, fn_scene12_update);
                return;
            case 13:
                W32(a2 + 32, fn_scene13_phase6);
                W32(a2 + 16, fn_scene13_init);
                W32(a2 + 20, fn_scene13_begin);
                W32(a2 + 28, fn_scene13_phase4);
                W32(a2 + 24, fn_scene13_update);
                return;
            case 14:
                W32(a2 + 32, fn_scene14_phase6);
                W32(a2 + 16, fn_scene14_init);
                W32(a2 + 20, fn_scene14_begin);
                W32(a2 + 28, fn_scene14_phase4);
                W32(a2 + 24, fn_scene14_update);
                return;
            case 15:
                W32(a2 + 32, fn_scene15_phase6);
                W32(a2 + 16, fn_scene15_init);
                W32(a2 + 20, fn_scene15_begin);
                W32(a2 + 28, fn_scene15_phase4);
                W32(a2 + 24, fn_scene15_update);
                return;
            case 16:
                W32(a2 + 32, fn_scene16_phase6);
                W32(a2 + 16, fn_scene16_init);
                W32(a2 + 20, fn_scene16_begin);
                W32(a2 + 28, fn_scene16_phase4);
                W32(a2 + 24, fn_scene16_update);
                return;
            case 25: case 26:
                goto L_943BC;
        }
        return;
        L_943BC:;
        W32(a2 + 32, fn_scene25_phase6);
        W32(a2 + 16, fn_scene25_init);
        W32(a2 + 20, fn_scene25_begin);
        W32(a2 + 24, fn_scene25_update);
        W32(a2 + 28, fn_scene25_phase4);
        L_943E4:;
    }

    public static int timer_wait_frames(int obj, int a2)
    {
        int v1 = 0;
        if (U8(obj + 860) != 0)
        {
            W8(obj + 860, 0);
            W32(obj + 856, 0);
        }
        v1 = I32(obj + 856);
        if (v1 >= a2)
        {
            W32(obj + 856, 0);
            W8(obj + 860, 1);
            return 1;
        }
        W32(obj + 856, v1 + 1);
        return 0;
    }

    public static int ui_update_hand_playable(int obj, int a2, int a3, int a4)
    {
        int v1 = 0, v2 = 0, n1 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, n2 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0;
        int cr1 = 0, v13 = 0, n3 = 0, v14 = 0, v15 = 0, v16 = 0, n4 = 0, v17 = 0, v18 = 0;
        int sp = Enter(0);
        v1 = 1;
        if (I32(obj + 12976) == 0) goto L_94754;
        v2 = 0;
        n1 = 14;
        do
        {
            v3 = obj + v2;
            v4 = v2 + (sp + -112);
            v2 = v2 + 4;
            W32(v4, I32(v3 + 792));
            n1 = n1 - 1;
        } while (n1 != 0);
        if (a3 == 4) goto L_947A4;
        L_94744:;
        v5 = 1;
        L_94748:;
        if (a4 != 0)
        {
            v6 = 0;
            n2 = 14;
            do
            {
                v7 = v6 + (sp + -112);
                v8 = v6 + obj;
                v6 = v6 + 4;
                W32(v8 + 792, I32(v7));
                n2 = n2 - 1;
            } while (n2 != 0);
        }
        v1 = v5 & 0xFF;
        L_94754:;
        return Leave(0, v1);
        L_947A4:;
        v9 = obj + 8004;
        v10 = 0;
        v11 = 0;
        v12 = a2 * 400;
        L_947BC:;
        if (a2 != v10)
        {
            if (I32(v9) == 1) goto L_94814;
        }
        L_947D0:;
        cr1 = Cmp(v10, 3);
        v11 = v11 + 100;
        v9 = v9 + 48;
        v10 = v10 + 1;
        if ((cr1 & 2) == 0) goto L_947BC;
        v13 = 0;
        n3 = 14;
        do
        {
            v14 = v13 + (sp + -112);
            v13 = v13 + 4;
            if (I32(v14) != 0) goto L_94744;
            n3 = n3 - 1;
        } while (n3 != 0);
        v5 = 0;
        goto L_94748;
        L_94814:;
        v15 = 0;
        v16 = v12 + obj + 1252;
        n4 = 13;
        L_9482C:;
        do
        {
            v17 = v16;
            v18 = v15 + (sp + -112);
            v16 = v16 + 4;
            v15 = v15 + 4;
            if (I32(obj + (v11 + U8(v17 + 3)) * 4 + 1516) == 1)
            {
                W32(v18, 0);
                n4 = n4 - 1;
                if (n4 != 0) goto L_9482C;
                goto L_94868;
            }
            n4 = n4 - 1;
        } while (n4 != 0);
        L_94868:;
        if (I32(obj + (v11 + U8(obj + v12 + 1331)) * 4 + 1516) != 1) goto L_947D0;
        W32(sp + -60, 0);
        goto L_947D0;
    }

    public static void turn_advance_counters(int obj)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0;
        v1 = I32(obj + 15380);
        v2 = I32(obj + 760);
        W32(obj + 7976, 0);
        v3 = obj + v1 * 4 + 752;
        W32(obj + 760, v2 + 1);
        W32(obj + 8120, 0);
        W32(obj + 8072, 0);
        W32(obj + 8024, 0);
        if (v1 != -1)
        {
            v4 = I32(v3 + 12);
            W32(obj + 15380, -1);
            W32(v3 + 12, v4 + 1);
        }
        W32(obj + 12840, 1);
    }

    public static void save_update_progress(int obj, int a2)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0;
        if ((a2 & 1) != 0)
        {
            if (I32(obj + 932) == 2)
            {
                v4 = I32(obj + 936);
                if (v4 != 0)
                {
                    if (v4 != 1) goto L_94948;
                    v5 = I32(obj + 15808) + 1;
                    W32(obj + 15808, v5);
                    if (v5 > 0xFFFF)
                    {
                        W32(obj + 15808, 0xFFFF);
                    }
                    if (I32(obj + 972) != 0) goto L_94948;
                    v6 = I32(obj + 15800) + 1;
                    W32(obj + 15800, v6);
                    if (v6 <= 0xFFFF) goto L_94948;
                    W32(obj + 15800, 0xFFFF);
                    goto L_94948;
                }
                v7 = I32(obj + 15804) + 1;
                W32(obj + 15804, v7);
                if (v7 > 0xFFFF)
                {
                    W32(obj + 15804, 0xFFFF);
                }
                if (I32(obj + 972) != 0) goto L_94948;
                v8 = I32(obj + 15796) + 1;
                W32(obj + 15796, v8);
                if (v8 <= 0xFFFF) goto L_94948;
                W32(obj + 15796, 0xFFFF);
            }
        }
        L_94948:;
        if ((a2 & 2) != 0)
        {
            W32(obj + 15812, U8(obj + 15760));
            W8(obj + 15760, 0);
        }
        if ((a2 & 16) != 0)
        {
            W8(obj + 15760, I32(obj + 15812));
        }
        if ((a2 & 4) != 0)
        {
            rules_apply_menu(obj + 932);
        }
        if ((a2 & 8) != 0)
        {
            v1 = I32(obj + 15812);
            if (U8(obj + 15761) < v1)
            {
                W8(obj + 15761, v1);
                W32(obj + 15820, 1);
            }
        }
        if ((a2 & 32) == 0) goto L_949E8;
        if ((uint)U8(obj + 15761) <= 9U)
        {
            v3 = U8(obj + 15763) + 1;
            W8(obj + 15761, 10);
            W8(obj + 15763, v3);
            if ((uint)(v3 & 0xFF) <= 2U) goto L_949D0;
            goto L_94A6C;
        }
        v2 = U8(obj + 15763) + 1;
        W8(obj + 15763, v2);
        if ((uint)(v2 & 0xFF) > 2U) goto L_94A6C;
        L_949D0:;
        W8(obj + 15762, 0);
        W32(obj + 15820, 0);
        W8(obj + 15760, 0);
        W32(obj + 15812, 0);
        L_949E8:;
        if ((a2 & 64) != 0)
        {
            if ((uint)U8(obj + 15761) <= 99U)
            {
                W8(obj + 15761, 100);
            }
            W8(obj + 15762, 0);
            W32(obj + 15820, 0);
            W8(obj + 15760, 0);
            W32(obj + 15812, 0);
        }
        if ((a2 & 256) != 0)
        {
            W32(obj + 15824, U8(obj + 15762));
            over50000_flag_write(obj + 932, 0);
        }
        return;
        L_94A6C:;
        W8(obj + 15763, 2);
        goto L_949D0;
    }

    public static void scene0_phase6(int obj)
    {
        scene0_title(obj + 15836, obj + 932, obj + 23000, 6);
    }

    public static void scene0_phase4(int obj)
    {
        scene0_title(obj + 15836, obj + 932, obj + 23000, 4);
    }

    public static void scene0_begin(int obj)
    {
        scene0_title(obj + 15836, obj + 932, obj + 23000, 1);
    }

    public static void scene0_init(int obj)
    {
        scene0_title(obj + 15836, obj + 932, obj + 23000, 0);
    }

    public static void scene1_phase6(int obj)
    {
        scene1_config(obj + 15836, obj + 932, obj + 23092, 6);
    }

    public static void scene1_phase4(int obj)
    {
        scene1_config(obj + 15836, obj + 932, obj + 23092, 4);
    }

    public static void scene1_begin(int obj)
    {
        scene1_config(obj + 15836, obj + 932, obj + 23092, 1);
    }

    public static void scene1_init(int obj)
    {
        scene1_config(obj + 15836, obj + 932, obj + 23092, 0);
    }

    public static void scene2_phase6(int obj)
    {
        int v1 = 0;
        v1 = obj + 23184;
        scene2_save_stub(obj + 15836, v1, 6, I32(v1 + 4));
    }

    public static void scene2_phase4(int obj)
    {
        int v1 = 0;
        v1 = obj + 23184;
        scene2_save_stub(obj + 15836, v1, 4, I32(v1 + 4));
    }

    public static void scene2_begin(int obj)
    {
        int v1 = 0;
        v1 = obj + 23184;
        scene2_save_stub(obj + 15836, v1, 1, I32(v1 + 4));
    }

    public static void scene2_init(int obj)
    {
        int v1 = 0;
        v1 = obj + 23184;
        scene2_save_stub(obj + 15836, v1, 0, I32(v1 + 4));
    }

    public static void scene4_phase6(int obj)
    {
        scene4_load_stub(obj + 15836, obj + 932, obj + 23368, 6);
    }

    public static void scene4_phase4(int obj)
    {
        scene4_load_stub(obj + 15836, obj + 932, obj + 23368, 4);
    }

    public static void scene4_begin(int obj)
    {
        scene4_load_stub(obj + 15836, obj + 932, obj + 23368, 1);
    }

    public static void scene4_init(int obj)
    {
        scene4_load_stub(obj + 15836, obj + 932, obj + 23368, 0);
    }

    public static void scene5_phase6(int obj)
    {
        scene5_save_stub(obj + 15836, obj + 23460, 6);
    }

    public static void scene5_phase4(int obj)
    {
        scene5_save_stub(obj + 15836, obj + 23460, 4);
    }

    public static void scene5_begin(int obj)
    {
        scene5_save_stub(obj + 15836, obj + 23460, 1);
    }

    public static void scene5_init(int obj)
    {
        scene5_save_stub(obj + 15836, obj + 23460, 0);
    }

    public static void scene6_phase6(int obj)
    {
        scene6_trial_select(obj + 15836, obj + 932, obj + 23552, 6);
    }

    public static void scene6_phase4(int obj)
    {
        scene6_trial_select(obj + 15836, obj + 932, obj + 23552, 4);
    }

    public static void scene6_begin(int obj)
    {
        scene6_trial_select(obj + 15836, obj + 932, obj + 23552, 1);
    }

    public static void scene6_init(int obj)
    {
        scene6_trial_select(obj + 15836, obj + 932, obj + 23552, 0);
    }

    public static void scene7_phase6(int obj)
    {
        scene7_stage_result(obj + 15836, obj + 932, obj + 23644, 6);
    }

    public static void scene7_phase4(int obj)
    {
        scene7_stage_result(obj + 15836, obj + 932, obj + 23644, 4);
    }

    public static void scene7_begin(int obj)
    {
        scene7_stage_result(obj + 15836, obj + 932, obj + 23644, 1);
    }

    public static void scene7_init(int obj)
    {
        scene7_stage_result(obj + 15836, obj + 932, obj + 23644, 0);
    }

    public static void scene8_phase6(int obj)
    {
        scene8_clear_hint(obj + 15836, obj + 932, obj + 23736, 6);
    }

    public static void scene8_phase4(int obj)
    {
        scene8_clear_hint(obj + 15836, obj + 932, obj + 23736, 4);
    }

    public static void scene8_begin(int obj)
    {
        scene8_clear_hint(obj + 15836, obj + 932, obj + 23736, 1);
    }

    public static void scene8_init(int obj)
    {
        scene8_clear_hint(obj + 15836, obj + 932, obj + 23736, 0);
    }

    public static void scene9_phase6(int obj)
    {
        scene9_all_clear(obj + 15836, obj + 23828, 6);
    }

    public static void scene9_phase4(int obj)
    {
        scene9_all_clear(obj + 15836, obj + 23828, 4);
    }

    public static void scene9_begin(int obj)
    {
        scene9_all_clear(obj + 15836, obj + 23828, 1);
    }

    public static void scene9_init(int obj)
    {
        scene9_all_clear(obj + 15836, obj + 23828, 0);
    }

    public static void scene12_phase6(int obj)
    {
        scene12_char_select(obj + 15836, obj + 932, obj + 24104, 6);
    }

    public static void scene12_phase4(int obj)
    {
        scene12_char_select(obj + 15836, obj + 932, obj + 24104, 4);
    }

    public static void scene12_begin(int obj)
    {
        scene12_char_select(obj + 15836, obj + 932, obj + 24104, 1);
    }

    public static void scene12_init(int obj)
    {
        scene12_char_select(obj + 15836, obj + 932, obj + 24104, 0);
    }

    public static void scene13_phase6(int obj)
    {
        scene13_rules(obj + 15836, obj + 932, obj + 24196, 6);
    }

    public static void scene13_phase4(int obj)
    {
        scene13_rules(obj + 15836, obj + 932, obj + 24196, 4);
    }

    public static void scene13_begin(int obj)
    {
        scene13_rules(obj + 15836, obj + 932, obj + 24196, 1);
    }

    public static void scene13_init(int obj)
    {
        scene13_rules(obj + 15836, obj + 932, obj + 24196, 0);
    }

    public static void scene14_phase6(int obj)
    {
        scene14_rules_confirm(obj + 15836, obj + 932, obj + 24288, 6);
    }

    public static void scene14_phase4(int obj)
    {
        scene14_rules_confirm(obj + 15836, obj + 932, obj + 24288, 4);
    }

    public static void scene14_begin(int obj)
    {
        scene14_rules_confirm(obj + 15836, obj + 932, obj + 24288, 1);
    }

    public static void scene14_init(int obj)
    {
        scene14_rules_confirm(obj + 15836, obj + 932, obj + 24288, 0);
    }

    public static void scene15_phase6(int obj)
    {
        scene15_lineup(obj + 15836, obj + 932, obj + 24380, 6);
    }

    public static void scene15_phase4(int obj)
    {
        scene15_lineup(obj + 15836, obj + 932, obj + 24380, 4);
    }

    public static void scene15_begin(int obj)
    {
        scene15_lineup(obj + 15836, obj + 932, obj + 24380, 1);
    }

    public static void scene15_init(int obj)
    {
        scene15_lineup(obj + 15836, obj + 932, obj + 24380, 0);
    }

    public static void scene16_phase6(int obj)
    {
        scene16_standings(obj + 15836, obj + 932, obj + 24472, 6);
    }

    public static void scene16_phase4(int obj)
    {
        scene16_standings(obj + 15836, obj + 932, obj + 24472, 4);
    }

    public static void scene16_begin(int obj)
    {
        scene16_standings(obj + 15836, obj + 932, obj + 24472, 1);
    }

    public static void scene16_init(int obj)
    {
        scene16_standings(obj + 15836, obj + 932, obj + 24472, 0);
    }

    public static void scene25_phase6(int obj)
    {
        int v1 = 0;
        v1 = obj + 25300;
        scene25_fade_plate(obj + 15836, v1, 6, I32(v1 + 4));
    }

    public static void scene25_phase4(int obj)
    {
        int v1 = 0;
        v1 = obj + 25300;
        scene25_fade_plate(obj + 15836, v1, 4, I32(v1 + 4));
    }

    public static void scene25_begin(int obj)
    {
        int v1 = 0;
        v1 = obj + 25300;
        scene25_fade_plate(obj + 15836, v1, 1, I32(v1 + 4));
    }

    public static void scene25_init(int obj)
    {
        int v1 = 0;
        v1 = obj + 25300;
        scene25_fade_plate(obj + 15836, v1, 0, I32(v1 + 4));
    }

    public static void announce_step(int obj)
    {
        int v1 = 0, v2 = 0;
        v1 = call_banner_step(obj + 15836, obj + 932, obj + 904, I32(obj + 924));
        if (v1 != 10)
        {
            return;
        }
        v2 = I32(obj + 924);
        if (v2 != 1)
        {
            if (v2 != 5)
            {
                W32(obj + 700, I32(obj + 920));
                return;
            }
        }
        W32(obj + 700, 8100);
    }

    public static void scene_transition(int obj, int a2, int a3, int a4, int a5, int a6, int a7, int a8, int a9)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0;
        if (I32(obj + 12) != 1)
        {
            v1 = obj + 24;
            W32(obj + 12, 1);
            W32(obj + 8, a2);
            W32(obj + 16, a3);
            W32(obj + 20, 0);
            scene_select(obj, v1, a4, a5, a6);
            v2 = obj + 64;
            scene_select(obj, v2, a7, a8, a9);
            sprites_snapshot(obj + 15836);
            v3 = I32(obj + 8);
            if (v3 != 0)
            {
                if (v3 != 1) goto L_95EB8;
                if (I32(v1 + 8) == 1)
                {
                    v9 = I32(v1 + 36);
                    W32(v9 + 16, 20);
                    W32(v9 + 72, 605);
                    W32(v9 + 12, 255);
                    W32(v9 + 60, 452);
                    W32(v9 + 64, 189);
                    W32(v9 + 68, 601);
                    W32(v9 + 80, 332);
                    W32(v9 + 84, 354);
                    W32(v9 + 88, 474);
                    W32(v9 + 76, 0);
                }
                if (I32(v2 + 8) != 1) goto L_95EB8;
                CallPtr(I32(I32(v2 + 16)), obj, 0, 0, 0);
                v4 = I32(v2 + 36);
                W32(v4 + 72, 606);
                W32(v4 + 16, 100);
                W32(v4 + 60, 463);
                W32(v4 + 64, 253);
                W32(v4 + 68, 602);
                W32(v4 + 76, 3);
                W32(v4 + 80, 337);
                W32(v4 + 12, 0);
                W32(v4 + 84, 403);
                W32(v4 + 88, 485);
                goto L_95EBC;
            }
            if (I32(v1 + 8) == 1)
            {
                v6 = I32(v1 + 36);
                v7 = I32(v1 + 32);
                W32(v6 + 16, 100);
                W32(v6 + 12, 255);
                CallPtr(I32(v7), obj, 0, 0, 0);
                v8 = I32(v1 + 36);
                W32(v8 + 60, 452);
                W32(v8 + 72, 605);
                W32(v8 + 64, 189);
                W32(v8 + 68, 601);
                W32(v8 + 80, 332);
                W32(v8 + 76, 0);
                W32(v8 + 84, 354);
                W32(v8 + 88, 474);
            }
            if (I32(v2 + 8) == 1)
            {
                CallPtr(I32(I32(v2 + 16)), obj, 0, 0, 0);
                v5 = I32(v2 + 36);
                W32(v5 + 72, 606);
                W32(v5 + 16, 20);
                W32(v5 + 12, 255);
                W32(v5 + 60, 463);
                W32(v5 + 64, 253);
                W32(v5 + 68, 602);
                W32(v5 + 76, 3);
                W32(v5 + 80, 337);
                W32(v5 + 84, 403);
                W32(v5 + 88, 485);
            }
        L_95EB8:;
        }
        L_95EBC:;
    }

    public static void scene16_update(int obj)
    {
        int v1 = 0;
        v1 = scene16_standings(obj + 15836, obj + 932, obj + 24472, 2);
        if (v1 != 11)
        {
            return;
        }
        scene_transition(obj, 1, 0, 16, 0, 0, 25, 10, 2);
    }

    public static void scene15_update(int obj)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0;
        v1 = scene15_lineup(obj + 15836, obj + 932, obj + 24380, 2);
        v2 = 0;
        v3 = obj;
        v4 = 0;
        v5 = 15;
        v6 = 1;
        v7 = 0;
        v8 = 16;
        v9 = 0;
        if (v1 != 11)
        {
            if (v1 == 12) goto L_96204;
        L_961E8:;
            return;
        L_96204:;
            v10 = I32(obj + 932);
            v2 = 0;
            v4 = 0;
            v5 = 15;
            v6 = 5;
            v7 = 0;
            v8 = 14;
            v9 = 0;
            v3 = obj;
            if (v10 != 1)
            {
                if (v10 != 2) goto L_961E8;
                v2 = 0;
                v4 = 0;
                v5 = 15;
                v6 = 5;
                v7 = 0;
                v8 = 12;
                v9 = 0;
                if (I32(obj + 936) != 0) goto L_961E8;
            }
        }
        scene_transition(v3, v2, v4, v5, v6, v7, v8, v9, 0);
    }

    public static void scene14_update(int obj)
    {
        int v1 = 0;
        v1 = scene14_rules_confirm(obj + 15836, obj + 932, obj + 24288, 2);
        if (v1 != 11)
        {
            return;
        }
        scene_transition(obj, 0, 0, 14, 5, 0, 15, 0, 0);
    }

    public static void scene13_update(int obj)
    {
        int v1 = 0;
        v1 = scene13_rules(obj + 15836, obj + 932, obj + 24196, 2);
        if (v1 != 11)
        {
            if (v1 == 12)
            {
                scene_transition(obj, 0, 0, 13, 5, 0, 0, 0, 0);
                return;
            }
            return;
        }
        save_update_progress(obj, 4);
        scene_transition(obj, 0, 0, 13, 20, 0, 12, 0, 0);
    }

    public static void scene4_update(int obj)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0;
        v1 = scene4_load_stub(obj + 15836, obj + 932, obj + 23368, 2);
        v2 = 0;
        v3 = 0;
        v4 = obj;
        v5 = 4;
        v6 = 5;
        v7 = 0;
        v8 = 6;
        v9 = 0;
        if (v1 != 11)
        {
            if (v1 != 12)
            {
                return;
            }
            v4 = obj;
            v2 = 0;
            v3 = 0;
            v5 = 4;
            v6 = 5;
            v7 = 0;
            v8 = 0;
            v9 = 0;
        }
        scene_transition(v4, v2, v3, v5, v6, v7, v8, v9, 0);
    }

    public static void scene1_update(int obj)
    {
        int v1 = 0;
        v1 = scene1_config(obj + 15836, obj + 932, obj + 23092, 2);
        if (v1 != 28)
        {
            if (v1 == 29)
            {
                scene_transition(obj, 0, 0, 1, 5, 0, 0, 0, 0);
                return;
            }
            return;
        }
        scene_transition(obj, 0, 0, 1, 5, 0, 2, 0, 1);
    }

    public static int check_abort_four_kans(int obj)
    {
        int v1 = 0, v2 = 0;
        v1 = 1;
        if (I32(obj + 13060) != 0)
        {
            v2 = I32(obj + 13076);
            if (v2 != 0)
            {
                if (I32(obj + 760) > 3)
                {
                    if (v2 == 1)
                    {
                        win_type_set(obj + 932, 0);
                        v1 = 0;
                        W32(obj + 700, 500);
                        W32(obj + 12860, v2);
                        goto L_966D8;
                    }
                    if ((I32(obj + 764) != 0 ? 1 : 0) + (I32(obj + 768) != 0 ? 1 : 0) + (I32(obj + 772) != 0 ? 1 : 0) + (I32(obj + 776) != 0 ? 1 : 0) > 1)
                    {
                        win_type_set(obj + 932, 0);
                        v1 = 0;
                        W32(obj + 700, 500);
                        W32(obj + 12860, 1);
                    }
                }
            }
        }
        L_966D8:;
        return v1;
    }

    public static void turn_apply_own_action(int obj)
    {
        int v1 = 0, n1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0;
        int n2 = 0, v14 = 0, v15 = 0, n3 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, n4 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0;
        int v25 = 0, v26 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, n5 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0;
        int v38 = 0, v39 = 0, n6 = 0, v40 = 0, v41 = 0, n7 = 0, v42 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, n8 = 0, v48 = 0;
        int v49 = 0, v50 = 0, v51 = 0, v52 = 0, v53 = 0, v54 = 0;
        int sp = Enter(192);
        v1 = I32(obj + 784);
        if ((v1 & 1) != 0)
        {
            v4 = I32(obj + 11780);
            v5 = obj + v4 * 48 + 7952;
            if (I32(v5 + 20) != 2) goto L_9675C;
            W32(v5 + 20, 1);
            goto L_9675C;
        }
        if ((v1 & 4) == 0) goto L_96804;
        L_9675C:;
        W32(obj + 12836, I32(obj + 788));
        W32(obj + 756, -1);
        W32(obj + 700, 255);
        L_96774:;
        n1 = 14;
        v2 = 0;
        W32(obj + 784, 16);
        W32(obj + 788, -1);
        do
        {
            v3 = v2 + obj;
            v2 = v2 + 4;
            W32(v3 + 792, 1);
            n1 = n1 - 1;
        } while (n1 != 0);
        Leave(192);
        return;
        L_96804:;
        if ((I32(obj + 784) & 34) == 0)
        {
            if ((v1 & 8) == 0) goto L_96774;
            v10 = 2;
            v11 = I32(obj + I32(obj + 788) * 4 + 792);
            if ((v11 & 2) == 0)
            {
                v10 = 4;
                if ((v11 & 4) == 0)
                {
                    v10 = v11 & 1;
                }
            }
            W32(obj + 22288, v10);
            W32(obj + 700, 300);
            goto L_96774;
        }
        v6 = I32(obj + 788);
        if (v6 == 13)
        {
            v6 = 19;
        }
        v7 = I32(obj + 11780);
        v8 = I32(obj + 780);
        v9 = U8(obj + (v7 * 100 + v6) * 4 + 1255);
        W32(obj + 11844, v9);
        if (v8 == 1) goto L_968D0;
        L_96854:;
        memset(obj + 152, 0, 108);
        W32(obj + 780, 0);
        goto L_96774;
        L_968D0:;
        v12 = I32(obj + 184);
        W32(obj + 780, 0);
        if (v12 == v9) goto L_96B68;
        v12 = I32(obj + 188);
        if (v12 == v9) goto L_96B68;
        v12 = I32(obj + 192);
        v13 = 0;
        n2 = 4;
        if (v12 == v9) goto L_96B68;
        do
        {
            v14 = obj + v13;
            v13 = v13 + 4;
            if (I32(v14 + 200) == v9) goto L_96924;
            n2 = n2 - 1;
        } while (n2 != 0);
        L_96924:;
        v15 = 0;
        n3 = 5;
        v16 = v7 * 400 + obj + 1332;
        do
        {
            v17 = v16;
            v18 = v15;
            v16 = v16 + 20;
            v15 = v15 + 5;
            v19 = v18 + 20;
            if ((I32(v17) & 0xF) == 0)
            {
                if (I32(v17 + 4) == v9) goto L_96978;
            }
            n3 = n3 - 1;
        } while (n3 != 0);
        v18 = 25;
        v19 = 45;
        L_96978:;
        v20 = I32(obj + 11844);
        n4 = 13;
        v21 = v7 * 100;
        v22 = obj + (v21 + v19) * 4 + 1248;
        v23 = v7 * 400 + 1248;
        W32(v22 + 4, (I32(v22 + 4) & 240) + 2);
        W32(obj + (v21 + v18) * 4 + 1348, v20);
        do
        {
            v24 = v23;
            v23 = v23 + 4;
            v25 = obj + v24;
            if (U8(v25 + 7) == v20)
            {
                W32(v25 + 4, 255);
            }
            n4 = n4 - 1;
        } while (n4 != 0);
        v26 = obj + v7 * 400 + 1324;
        if (U8(v26 + 7) == v20)
        {
            W32(v26 + 4, 255);
        }
        v27 = 2;
        v28 = obj + 932;
        W32(obj + 8760, v20);
        W32(obj + 8764, 180);
        W32(obj + 8768, 32);
        W32(obj + 8756, v7);
        L_96A28:;
        v29 = v7 * 400;
        v30 = I32(obj + v29 + 1328);
        if (v30 != 255)
        {
            v31 = 0;
            v32 = v29 + obj + 1252;
            n5 = 13;
            do
            {
                v33 = v32;
                v32 = v32 + 4;
                v34 = I32(v33);
                if (v34 == 255)
                {
                    W32(obj + (v7 * 100 + v31) * 4 + 1252, v30);
                    W32(obj + v7 * 400 + 1328, v34);
                    goto L_96A74;
                }
                v31 = v31 + 1;
                n5 = n5 - 1;
            } while (n5 != 0);
        }
        L_96A74:;
        kandora_on_kan(v28, v27, v7);
        v35 = I32(obj + 11780);
        W32(obj + 12852, 1);
        hand_sort(v28, v35);
        v36 = I32(obj + 11780);
        v37 = wall_draw(v28, 2);
        v38 = I32(obj + 11780);
        W32(obj + 700, 1100);
        W32(obj + 916, -1);
        W32(obj + 904, -1);
        W32(obj + 908, -1);
        W32(obj + 912, -1);
        W32(obj + 920, 180);
        W32(obj + 924, 6);
        W32(obj + v38 * 4 + 904, 1);
        W32(obj + v36 * 400 + 1328, v37);
        goto L_96854;
        L_96B68:;
        v39 = 0;
        n6 = 20;
        do
        {
            v40 = v39 + (sp + 112);
            v39 = v39 + 1;
            W8(v40, 0);
            n6 = n6 - 1;
        } while (n6 != 0);
        v41 = 0;
        n7 = 13;
        v42 = v7 * 400;
        v43 = v42 + obj + 1252;
        do
        {
            v44 = v43;
            v45 = v41 + (sp + 112);
            v43 = v43 + 4;
            v41 = v41 + 1;
            if (U8(v44 + 3) == v12)
            {
                W8(v45, 1);
            }
            n7 = n7 - 1;
        } while (n7 != 0);
        if (U8(obj + v42 + 1331) == v12)
        {
            W8(sp + 131, 1);
        }
        v28 = obj + 932;
        v46 = meld_count(v28, v7);
        v7 = I32(obj + 11780);
        v47 = 0;
        n8 = 20;
        v48 = v7 * 400 + 1248;
        v49 = (v7 * 100 + v46 * 5) * 4 + 80;
        v50 = v49 + 1252;
        W32(obj + v49 + 1252, v7 * 16 + 3);
        do
        {
            v51 = v47 + (sp + 112);
            v52 = obj + v48;
            v53 = v50;
            v47 = v47 + 1;
            v48 = v48 + 4;
            if (U8(v51) != 0)
            {
                v50 = v50 + 4;
                W32(obj + v53 + 4, I32(v52 + 4));
                W32(v52 + 4, 255);
            }
            n8 = n8 - 1;
        } while (n8 != 0);
        v27 = 1;
        if (I32(obj + 13028) == 0) goto L_96A28;
        v54 = I32(obj + 11844);
        W32(obj + 8756, v7);
        W32(obj + 8760, v54);
        W32(obj + 8764, 180);
        W32(obj + 8768, 2);
        goto L_96A28;
    }

    public static void reaction_collect(int obj)
    {
        int n1 = 0, v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0;
        int v14 = 0, v15 = 0, v16 = 0, n2 = 0, v17 = 0, v18 = 0, cr1 = 0, v19 = 0, n3 = 0, v20 = 0, v21 = 0, cr2 = 0, v22 = 0, n4 = 0;
        int v23 = 0, v24 = 0, cr3 = 0, cr4 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0, n5 = 0, v31 = 0, cr5 = 0, v32 = 0;
        int v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, cr6 = 0, v41 = 0, v42 = 0, v43 = 0, v44 = 0, v45 = 0;
        int v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0, v51 = 0, v52 = 0, v53 = 0, v54 = 0, v55 = 0, v56 = 0, v57 = 0, v58 = 0, v59 = 0;
        int v60 = 0, v61 = 0, cr7 = 0, v62 = 0, v63 = 0, v64 = 0, v65 = 0, v66 = 0, v67 = 0, v68 = 0, v69 = 0, v70 = 0, v71 = 0, v72 = 0;
        int v73 = 0, v74 = 0, n6 = 0, v75 = 0, n7 = 0, v76 = 0, v77 = 0, v78 = 0, v79 = 0, v80 = 0, v81 = 0, v82 = 0, v83 = 0, v84 = 0;
        int v85 = 0;
        int sp = Enter(304);
        n1 = 4;
        v1 = 0;
        W32(obj + 736, 0);
        W32(obj + 11792, 0);
        do
        {
            v2 = v1 + obj;
            v1 = v1 + 4;
            W32(v2 + 720, -1);
            W32(v2 + 704, -1);
            n1 = n1 - 1;
        } while (n1 != 0);
        v3 = I32(obj + 8756);
        if (v3 == -1)
        {
            W32(obj + 864, v3);
        }
        v4 = 1;
        v5 = 0;
        do
        {
            v6 = v4 + I32(obj + 11780);
            W32(obj + 740, v6 % 4);
            memset(obj + 152, 0, 108);
            v7 = win_possible(obj + 932, I32(obj + 740), 1);
            if ((v7 & 0xFF) == 0)
            {
                v8 = I32(obj + 740);
                goto L_97024;
            }
            v8 = I32(obj + 740);
            v9 = obj + 13196;
            v10 = v8 * 16;
            v11 = v8 * 64;
            v12 = v11 - v10;
            if (I32(obj + v12 + 7988) == 1) goto L_97018;
            if (I32(obj + v12 + 8008) == 1) goto L_97018;
            v13 = 0;
            v14 = v9;
            v15 = v8 * 400;
            do
            {
                if (I32(v14) != 0)
                {
                    v16 = obj + v15 + 1412;
                    n2 = 26;
                    do
                    {
                        v17 = v16;
                        v16 = v16 + 4;
                        v18 = U8(v17 + 3);
                        cr1 = Cmp(v18, 127);
                        if (v18 != 255)
                        {
                            if ((cr1 & 4) != 0)
                            {
                                v18 = v18 - 128;
                            }
                            if (v18 == v13) goto L_97014;
                        }
                        n2 = n2 - 1;
                    } while (n2 != 0);
                    v19 = obj + v11 + 14912;
                    n3 = 16;
                    do
                    {
                        v20 = v19;
                        v19 = v19 + 4;
                        v21 = U8(v20 + 3);
                        cr2 = Cmp(v21, 127);
                        if (v21 != 255)
                        {
                            if ((cr2 & 4) != 0)
                            {
                                v21 = v21 - 128;
                            }
                            if (v21 == v13) goto L_97014;
                        }
                        n3 = n3 - 1;
                    } while (n3 != 0);
                    passed_tile_clear(obj + 932, I32(obj + 11780));
                    v22 = obj + v12 + 15168;
                    n4 = 12;
                    do
                    {
                        v23 = v22;
                        v22 = v22 + 4;
                        v24 = U8(v23 + 3);
                        cr3 = Cmp(v24, 127);
                        if (v24 != 255)
                        {
                            if ((cr3 & 4) != 0)
                            {
                                v24 = v24 - 128;
                            }
                            if (v24 == v13) goto L_97014;
                        }
                        n4 = n4 - 1;
                    } while (n4 != 0);
                }
                cr4 = Cmp(v13, 33);
                v14 = v14 + 4;
                v13 = v13 + 1;
            } while ((cr4 & 2) == 0);
            if (I32(obj + (v11 - v10) + 7972) != 0)
            {
                v25 = v8 * 4;
                v26 = v8 * 384;
                v27 = v9;
                v28 = 0;
                do
                {
                    if (I32(v27) != 0)
                    {
                        v29 = I32(obj + v25 + 14896);
                        if (v29 > 1)
                        {
                            if (I32(obj + v26 + 13360) == v28) goto L_97014;
                            v30 = v26 + obj + 13364;
                            n5 = v29 - 1;
                            goto L_96FB8;
                        L_96FAC:;
                            if (I32(v31) == v28) goto L_97014;
                        L_96FB8:;
                            v31 = v30;
                            v30 = v30 + 4;
                            n5 = n5 - 1;
                            if (n5 != 0) goto L_96FAC;
                        }
                    }
                    cr5 = Cmp(v28, 33);
                    v27 = v27 + 4;
                    v28 = v28 + 1;
                } while ((cr5 & 2) == 0);
            }
            v8 = I32(obj + 740);
            W32(obj + 248, 1);
        L_96FE0:;
            if (I32(obj + 15384) != 0) goto L_97024;
            W32(obj + v8 * 48 + 7988, 1);
            v8 = I32(obj + 740);
            goto L_97024;
        L_97014:;
            v8 = I32(obj + 740);
        L_97018:;
            if (I32(obj + 248) == 1) goto L_96FE0;
        L_97024:;
            call_options(obj + 932, I32(obj + 11780), v8, obj + 152);
            v32 = I32(obj + 248);
            W32(obj + 11792, 0);
            if (v32 != 0)
            {
                W32(obj + 11792, 1);
                W32(obj + 11796, 1);
            }
            if (I32(obj + 152) == 0)
            {
                v34 = I32(obj + 11792);
                goto L_97094;
            }
            v33 = I32(obj + 11792);
            v34 = v33 + 1;
            W32(obj + 11792, v34);
            W32(obj + v33 * 4 + 11796, 2);
        L_97094:;
            if (I32(obj + 216) != 0)
            {
                v35 = v34 * 4;
                v34 = v34 + 1;
                W32(obj + 11792, v34);
                W32(obj + v35 + 11796, 3);
            }
            if (I32(obj + 164) != 0)
            {
                if (I32(obj + 760) <= 3)
                {
                    v36 = v34 * 4;
                    v34 = v34 + 1;
                    W32(obj + 11792, v34);
                    W32(obj + v36 + 11796, 4);
                }
            }
            if (v34 <= 0)
            {
                v39 = I32(obj + 740);
                goto L_97168;
            }
            v37 = I32(obj + 740);
            W32(obj + 11840, 0);
            W32(obj + 11836, 0);
            if (v37 == 0)
            {
                v62 = obj + 11796;
                v63 = I32(v62);
                W32(obj + 864, v37);
                v64 = I32(v62 + 4);
                v5 = v34;
                v65 = I32(v62 + 8);
                v66 = I32(v62 + 12);
                W32(sp + 116, v63);
                W32(sp + 120, v64);
                W32(sp + 124, v65);
                W32(sp + 128, v66);
                v67 = I32(v62 + 20);
                v68 = I32(v62 + 24);
                v69 = I32(v62 + 28);
                W32(sp + 132, I32(v62 + 16));
                W32(sp + 136, v67);
                W32(sp + 140, v68);
                W32(sp + 144, v69);
                v70 = I32(v62 + 32);
                W32(sp + 152, I32(v62 + 36));
                W32(sp + 148, v70);
                W32(obj + 15584, I32(obj + 11780));
                goto L_9713C;
            }
            v38 = ai_react_to_discard(obj + 26320, obj + 932, obj + 152, v37);
            if (v38 == 1)
            {
                v39 = I32(obj + 740);
                v71 = I32(obj + 11840);
                v72 = v39 * 4;
                v73 = I32(obj + 11780);
                W32(obj + v72 + 704, I32(obj + I32(obj + 11836) * 4 + 11796));
                W32(obj + v72 + 720, v71);
                W32(obj + 15584, v73);
                goto L_97168;
            }
        L_9713C:;
            v39 = I32(obj + 740);
            v40 = v39 * 4;
            W32(obj + v40 + 720, -1);
            W32(obj + v40 + 704, -1);
        L_97168:;
            memcpy(v39 * 108 + obj + 260, obj + 152, 108);
            cr6 = Cmp(v4, 3);
            v4 = v4 + 1;
        } while ((cr6 & 2) == 0);
        v41 = 0;
        v42 = 0;
        v43 = obj + 260;
        if (I32(obj + 8756) == -1) goto L_9729C;
        L_971AC:;
        v44 = obj + v41 * 108 + 336;
        v45 = I32(v44 + 20);
        memset(v43, 0, 108);
        W32(v44 + 20, v45);
        if (v45 != 0)
        {
            do
            {
                if (I32(obj + 13028) == 1)
                {
                    if (I32(obj + 8768) != 2) goto L_971EC;
                    v74 = 0;
                    n6 = 34;
                    W8(sp + 113, 0);
                    W8(sp + 112, 0);
                    do
                    {
                        v75 = obj + v74;
                        v74 = v74 + 4;
                        W32(v75 + 7692, 0);
                        n6 = n6 - 1;
                    } while (n6 != 0);
                    n7 = 13;
                    v76 = v41 * 400 + obj + 1252;
                    do
                    {
                        v77 = v76;
                        v76 = v76 + 4;
                        v78 = I32(v77);
                        if (v78 != 255)
                        {
                            v79 = obj + (v78 & 255) * 4 + 7680;
                            W32(v79 + 12, I32(v79 + 12) + 1);
                        }
                        n7 = n7 - 1;
                    } while (n7 != 0);
                    v80 = I32(obj + 12140);
                    v81 = v80 & 0xFF;
                    if (v81 > 127)
                    {
                        v81 = v81 - 128;
                    }
                    v82 = obj + v81 * 4 + 7680;
                    W32(v82 + 12, I32(v82 + 12) + 1);
                    v83 = win_check_special(obj + 932, v41, obj + 7692, v80, sp + 112, sp + 113, 0, 0);
                    if (v83 != 1) goto L_97260;
                    v84 = v41 * 4;
                    W32(obj + v84 + 720, v83);
                    W32(obj + v84 + 704, v83);
                    if (v41 != 0) goto L_97460;
                    W32(sp + 116, v83);
                    goto L_97220;
                }
            L_971EC:;
                v46 = v41 * 4;
                W32(obj + v46 + 720, 1);
                W32(obj + v46 + 704, 1);
                if (v41 != 0) goto L_97460;
                W32(sp + 116, 1);
            L_97220:;
                v41 = 1;
                v42 = 1;
                v5 = 1;
                v47 = obj + 444;
                v48 = I32(v47 + 20);
                memset(v43, 0, 108);
                W32(v47 + 20, v48);
            } while (v48 != 0);
        }
        L_97260:;
        v49 = v41 * 4;
        W32(obj + v49 + 720, -1);
        W32(obj + v49 + 704, -1);
        L_97288:;
        v41 = v41 + 1;
        if (v41 <= 3) goto L_971AC;
        if (v42 == 0)
        {
            v85 = kandora_reveal_pending(obj + 932, 1);
            if ((v85 & 0xFF) != 0)
            {
                turn_advance_counters(obj);
            }
            W32(obj + 8756, -1);
            W8(obj + 861, 1);
            W32(obj + 700, 150);
            goto L_97380;
        }
        L_9729C:;
        v50 = I32(obj + 864);
        if (v50 == -1)
        {
            W32(obj + 700, 262);
            goto L_97340;
        }
        W32(obj + 784, 256);
        W32(obj + 700, 181);
        memcpy(obj + 152, v50 * 108 + obj + 260, 108);
        v51 = I32(obj + 864);
        W32(obj + 11792, v5);
        v52 = I32(sp + 120);
        v53 = I32(sp + 124);
        v54 = I32(sp + 128);
        W32(obj + 11796, I32(sp + 116));
        v55 = obj + 11796;
        W32(v55 + 4, v52);
        W32(v55 + 8, v53);
        W32(v55 + 12, v54);
        v56 = I32(sp + 136);
        v57 = I32(sp + 140);
        v58 = I32(sp + 144);
        W32(v55 + 16, I32(sp + 132));
        W32(v55 + 20, v56);
        W32(v55 + 24, v57);
        W32(v55 + 28, v58);
        v59 = I32(sp + 148);
        W32(v55 + 36, I32(sp + 152));
        W32(v55 + 32, v59);
        W32(obj + 740, v51);
        L_97340:;
        v60 = 1;
        do
        {
            v61 = v60 + I32(obj + 11780);
            passed_tile_push(obj + 932, v61 % 4, I32(obj + 12140));
            cr7 = Cmp(v60, 3);
            v60 = v60 + 1;
        } while ((cr7 & 2) == 0);
        L_97380:;
        Leave(304);
        return;
        L_97460:;
        v42 = 1;
        goto L_97288;
    }

    public static void reaction_resolve(int obj)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0, n1 = 0;
        int v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, n2 = 0, v39 = 0, v40 = 0;
        int v41 = 0, v42 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0, v51 = 0, v52 = 0, v53 = 0, v54 = 0;
        int v55 = 0, v56 = 0, v57 = 0, v58 = 0, v59 = 0, v60 = 0, v61 = 0, v62 = 0, v63 = 0, v64 = 0, v65 = 0, cr1 = 0, v66 = 0, v67 = 0;
        int v68 = 0, v69 = 0, v70 = 0, v71 = 0, v72 = 0, v73 = 0, v74 = 0, v75 = 0, v76 = 0;
        v1 = I32(obj + 744);
        if (v1 == 2)
        {
            discard_mark_called(obj + 932, I32(obj + 11780));
            v15 = meld_count(obj + 932, I32(obj + 740));
            called_tile_push(obj + 932, I32(obj + 11780), I32(obj + 12140));
            v16 = I32(obj + 11780);
            v17 = I32(obj + 12140);
            v18 = v16 * 16;
            v19 = v17 & 0xFF;
            v20 = I32(obj + 740) * 100;
            v21 = (v20 + v15 * 5) * 4;
            v22 = obj + (v20 + I32(obj + 156)) * 4 + 1248;
            v23 = obj + (v20 + I32(obj + 160)) * 4 + 1248;
            W32(obj + v21 + 1332, v18);
            W32(obj + v21 + 1336, v17);
            W32(obj + v21 + 1340, I32(v22 + 4));
            W32(v22 + 4, 255);
            v24 = I32(v23 + 4);
            W32(obj + 756, v19);
            W32(obj + v21 + 1344, v24);
            W32(v23 + 4, 255);
            W32(obj + v21 + 1348, 255);
            if (v19 > 127)
            {
                W32(obj + 756, v19 - 128);
            }
            W32(obj + 736, 1);
            W32(obj + 12840, 1);
            W32(obj + 7976, 0);
            W32(obj + 8120, 0);
            W32(obj + 8072, 0);
            W32(obj + (v16 * 64 - v18) + 7984, 1);
            v25 = I32(obj + 740);
            W32(obj + 8024, 0);
            W32(obj + v25 * 48 + 7984, 1);
            hand_sort(obj + 932, I32(obj + 740));
            v26 = I32(obj + 740);
            W32(obj + 700, 1100);
            W32(obj + 924, v1);
            W32(obj + 916, -1);
            W32(obj + 904, -1);
            W32(obj + 908, -1);
            W32(obj + 912, -1);
            W32(obj + 920, 400);
            W32(obj + v26 * 4 + 904, 1);
            return;
        }
        if (v1 > 2)
        {
            if (v1 == 3) goto L_97AE8;
            if (v1 != 4) goto L_978A8;
            discard_mark_called(obj + 932, I32(obj + 11780));
            v2 = meld_count(obj + 932, I32(obj + 740));
            called_tile_push(obj + 932, I32(obj + 11780), I32(obj + 12140));
            v3 = I32(obj + 740);
            v4 = I32(obj + 176);
            v5 = I32(obj + 12140);
            v6 = v3 * 100;
            v7 = (v6 + v2 * 5) * 4;
            v8 = obj + (v6 + I32(obj + 168)) * 4 + 1248;
            v9 = obj + (v6 + I32(obj + 172)) * 4 + 1248;
            W32(obj + v7 + 1332, I32(obj + 11780) * 16 + 2);
            W32(obj + v7 + 1340, v5);
            v10 = obj + (v6 + v4) * 4 + 1248;
            W32(obj + v7 + 1336, I32(v8 + 4));
            W32(v8 + 4, 255);
            W32(obj + v7 + 1344, I32(v9 + 4));
            W32(v9 + 4, 255);
            W32(obj + v7 + 1348, I32(v10 + 4));
            W32(v10 + 4, 255);
            kandora_on_kan(obj + 932, 3, v3);
            v11 = kandora_reveal_pending(obj + 932, 1);
            if ((v11 & 0xFF) != 0)
            {
                turn_advance_counters(obj);
            }
            v12 = I32(obj + 11780);
            W32(obj + 12852, 2);
            W32(obj + 736, 2);
            W32(obj + v12 * 48 + 7984, 1);
            v13 = I32(obj + 740);
            W32(obj + v13 * 48 + 7984, 1);
            hand_sort(obj + 932, I32(obj + 740));
            v14 = I32(obj + 740);
            W32(obj + 8768, 64);
            W32(obj + 904, -1);
            W32(obj + 908, -1);
            W32(obj + 912, -1);
            W32(obj + 916, -1);
            W32(obj + 700, 1100);
            W32(obj + 920, 400);
            W32(obj + 924, v1);
            W32(obj + 8756, -1);
            W32(obj + v14 * 4 + 904, 1);
            W32(obj + 748, 1);
        }
        else
        {
            if (v1 == 1) goto L_97F4C;
        }
        L_978A8:;
        return;
        L_97AE8:;
        if (I32(obj + 740) == 0)
        {
            v27 = 0;
            n1 = 14;
            do
            {
                v28 = v27 + obj;
                v27 = v27 + 4;
                W32(v28 + 792, 0);
                n1 = n1 - 1;
            } while (n1 != 0);
            v29 = I32(obj + 220);
            if (v29 != 255)
            {
                v30 = obj + v29 * 4 + 784;
                v31 = obj + I32(obj + 224) * 4 + 784;
                W32(v30 + 8, I32(v30 + 8) | 1);
                W32(v31 + 8, I32(v31 + 8) | 1);
            }
            v32 = I32(obj + 228);
            if (v32 != 255)
            {
                v33 = obj + v32 * 4 + 784;
                v34 = obj + I32(obj + 232) * 4 + 784;
                W32(v33 + 8, I32(v33 + 8) | 2);
                W32(v34 + 8, I32(v34 + 8) | 2);
            }
            v35 = I32(obj + 236);
            if (v35 != 255)
            {
                v36 = obj + v35 * 4 + 784;
                v37 = obj + I32(obj + 240) * 4 + 784;
                W32(v36 + 8, I32(v36 + 8) | 4);
                W32(v37 + 8, I32(v37 + 8) | 4);
            }
            v38 = 0;
            n2 = 34;
            do
            {
                v39 = v38 + obj;
                v38 = v38 + 4;
                W32(v39 + 7692, 0);
                n2 = n2 - 1;
            } while (n2 != 0);
            v40 = U8(obj + 12143);
            if (v40 > 127)
            {
                v40 = v40 - 128;
            }
            v41 = I32(obj + 22288);
            if ((v41 & 2) == 0)
            {
                if ((v41 & 4) == 0)
                {
                    if ((v41 & 1) == 0) goto L_97C74;
                    v75 = v40 + 1;
                    v76 = v40 * 4;
                    W32(obj + v76 + 7692, 1);
                    W32(obj + 756, (v75 & 0xFF) + 4096);
                    W32(obj + v75 * 4 + 7692, 1);
                    W32(obj + v76 + 7700, 1);
                    goto L_97C74;
                }
                v69 = v40 - 1;
                v70 = v40 * 4;
                W32(obj + v70 + 7684, 1);
                W32(obj + 756, (v69 & 0xFF) + 12288);
                W32(obj + v69 * 4 + 7692, 1);
                W32(obj + v70 + 7692, 1);
                goto L_97C74;
            }
            v42 = v40 * 4;
            W32(obj + v42 + 7688, 1);
            W32(obj + 756, (v40 & 0xFF) + 8192);
            W32(obj + v42 + 7692, 1);
            W32(obj + v42 + 7696, 1);
        L_97C74:;
            W32(obj + 11840, -1);
            if (v29 == 255) goto L_980CC;
            if (I32(obj + U8(obj + v29 * 4 + 1255) * 4 + 7692) == 0) goto L_980CC;
            if (I32(obj + U8(obj + I32(obj + 224) * 4 + 1255) * 4 + 7692) == 0) goto L_980CC;
            W32(obj + 11840, 0);
        }
        L_97CF0:;
        v43 = 3;
        v44 = 2;
        discard_mark_called(obj + 932, I32(obj + 11780));
        v45 = meld_count(obj + 932, I32(obj + 740));
        v46 = I32(obj + 11780);
        v47 = I32(obj + 11840);
        v48 = v45 * 5;
        v49 = v48 + 20;
        W32(obj + (I32(obj + 740) * 100 + v49) * 4 + 1252, v46 * 16 + 1);
        if (v47 != 2)
        {
            v43 = 2;
            v44 = 3;
        }
        called_tile_push(obj + 932, v46, I32(obj + 12140));
        v50 = I32(obj + 740);
        v51 = I32(obj + 11840) * 8;
        v52 = I32(obj + 11780);
        v53 = I32(obj + 12140);
        W32(obj + 736, 1);
        v54 = I32(obj + v51 + 220);
        v55 = I32(obj + v51 + 224);
        W32(obj + 12840, 1);
        v56 = v50 * 100;
        v57 = (v56 + v48) * 4;
        v58 = obj + (v56 + v54) * 4 + 1248;
        v59 = obj + (v56 + v55) * 4 + 1248;
        W32(obj + v57 + 1336, v53);
        W32(obj + (v56 + v43 + v49) * 4 + 1252, I32(v58 + 4));
        W32(v58 + 4, 255);
        W32(obj + (v56 + v44 + v49) * 4 + 1252, I32(v59 + 4));
        W32(v59 + 4, 255);
        W32(obj + v57 + 1348, 255);
        W32(obj + v52 * 48 + 7984, 1);
        v60 = I32(obj + 740);
        W32(obj + 7976, 0);
        W32(obj + 8120, 0);
        W32(obj + 8072, 0);
        W32(obj + 8024, 0);
        W32(obj + v60 * 48 + 7984, 1);
        hand_sort(obj + 932, I32(obj + 740));
        v61 = I32(obj + 740);
        W32(obj + 924, 3);
        W32(obj + 700, 1100);
        W32(obj + 916, -1);
        W32(obj + 904, -1);
        W32(obj + 908, -1);
        W32(obj + 912, -1);
        W32(obj + 920, 400);
        W32(obj + v61 * 4 + 904, 1);
        return;
        L_97F4C:;
        v62 = I32(obj + 11780);
        v63 = v62 % 4;
        if (I32(obj + v63 * 4 + 868) == 0) goto L_98240;
        v64 = 1;
        do
        {
            v65 = v64 + v62;
            cr1 = Cmp(v64, 3);
            v64 = v64 + 1;
            v63 = v65 % 4;
            if (I32(obj + v63 * 4 + 868) == 0) goto L_98240;
        } while ((cr1 & 2) == 0);
        L_97FBC:;
        v66 = I32(obj + 884);
        if (v66 != 1)
        {
            if (v66 == 2)
            {
                v67 = I32(obj + 13004);
                goto L_97FD4;
            }
            v67 = I32(obj + 13112);
        L_97FD4:;
            if (v67 == 2)
            {
                v71 = I32(obj + 868);
                v72 = I32(obj + 872);
                v73 = I32(obj + 876);
                v74 = I32(obj + 880);
                W32(obj + 700, 1100);
                W32(obj + 904, v71);
                W32(obj + 920, 500);
                W32(obj + 908, v72);
                W32(obj + 912, v73);
                W32(obj + 916, v74);
                W32(obj + 924, 1);
                win_type_set(obj + 932, 0);
                W32(obj + 12860, 1);
                W32(obj + 884, 0);
                W32(obj + 880, -1);
                W32(obj + 868, -1);
                W32(obj + 872, -1);
                W32(obj + 876, -1);
                goto L_978A8;
            }
            if (v67 == 0)
            {
                v68 = I32(obj + 740);
                W32(obj + 884, 1);
                if (v68 != 0)
                {
                    W32(obj + 868, -1);
                    if (v68 == 1) goto L_98018;
                }
                W32(obj + 872, -1);
                if (v68 == 2) goto L_98028;
            L_98018:;
                W32(obj + 876, -1);
                if (v68 == 3) goto L_98038;
            L_98028:;
                W32(obj + 880, -1);
                goto L_98038;
            }
        }
        v68 = I32(obj + 740);
        L_98038:;
        W32(obj + 11784, v62);
        W32(obj + 11780, v68);
        W32(obj + 752, v68);
        W32(obj + 11788, v68);
        win_type_set(obj + 932, 2);
        W32(obj + 700, 500);
        goto L_978A8;
        L_980CC:;
        if (v32 != 255)
        {
            if (I32(obj + U8(obj + v32 * 4 + 1255) * 4 + 7692) != 0)
            {
                if (I32(obj + U8(obj + I32(obj + 232) * 4 + 1255) * 4 + 7692) != 0)
                {
                    W32(obj + 11840, 1);
                    goto L_97CF0;
                }
            }
        }
        if (v35 == 255) goto L_97CF0;
        if (I32(obj + U8(obj + v35 * 4 + 1255) * 4 + 7692) == 0) goto L_97CF0;
        if (I32(obj + U8(obj + I32(obj + 240) * 4 + 1255) * 4 + 7692) == 0) goto L_97CF0;
        W32(obj + 11840, 2);
        goto L_97CF0;
        L_98240:;
        W32(obj + 740, v63);
        goto L_97FBC;
    }

    public static void hand_finish(int obj)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, cr1 = 0, v12 = 0, v13 = 0;
        int v14 = 0, n1 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0;
        int v27 = 0, v28 = 0, v29 = 0, v30 = 0, n2 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, cr2 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0;
        int n3 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0, v51 = 0;
        int v52 = 0, v53 = 0, v54 = 0, v55 = 0, v56 = 0, v57 = 0, v58 = 0, v59 = 0, v60 = 0, v61 = 0, cr3 = 0, v62 = 0, cr4 = 0, v63 = 0;
        int v64 = 0, n4 = 0, v65 = 0, v66 = 0, v67 = 0, v68 = 0, v69 = 0, n5 = 0, v70 = 0, v71 = 0, v72 = 0, v73 = 0, v74 = 0, v75 = 0;
        int v76 = 0, v77 = 0, v78 = 0, v79 = 0, v80 = 0, v81 = 0, v82 = 0, v83 = 0, v84 = 0, v85 = 0, v86 = 0, v87 = 0, v88 = 0, v89 = 0;
        int v90 = 0, v91 = 0, v92 = 0, v93 = 0, v94 = 0, v95 = 0, v96 = 0, v97 = 0, v98 = 0, v99 = 0, v100 = 0, v101 = 0, v102 = 0, v103 = 0;
        int v104 = 0, v105 = 0, v106 = 0, cr5 = 0, v107 = 0, v108 = 0, v109 = 0, v110 = 0, v111 = 0, v112 = 0, v113 = 0, v114 = 0, v115 = 0, v116 = 0;
        int v117 = 0, v118 = 0, cr6 = 0, v119 = 0, v120 = 0, v121 = 0, v122 = 0, v123 = 0, v124 = 0, v125 = 0, v126 = 0, v127 = 0, cr7 = 0, v128 = 0;
        int v129 = 0, n6 = 0, v130 = 0, v131 = 0, v132 = 0, v133 = 0, v134 = 0, v135 = 0, v136 = 0, v137 = 0, v138 = 0, v139 = 0, v140 = 0, v141 = 0;
        int n7 = 0, v142 = 0, v143 = 0, v144 = 0, v145 = 0, v146 = 0, cr8 = 0, cr9 = 0, v147 = 0, v148 = 0, v149 = 0, v150 = 0, v151 = 0, v152 = 0;
        int v153 = 0, cr10 = 0, v154 = 0, v155 = 0, v156 = 0, v157 = 0, v158 = 0, v159 = 0, cr11 = 0, v160 = 0, v161 = 0, v162 = 0, v163 = 0, v164 = 0;
        int v165 = 0, v166 = 0, cr12 = 0, v167 = 0, v168 = 0, v169 = 0, v170 = 0, v171 = 0;
        int sp = Enter(1056);
        if (I32(obj + 12896) == 1) goto L_986CC;
        L_98310:;
        v1 = 0;
        v2 = obj + 932;
        W8(sp + 896, 0);
        L_98320:;
        v3 = I32(obj + 12856);
        if (v3 != 0) goto L_986F0;
        v4 = obj + 1328;
        v5 = obj + 8884;
        v6 = 0;
        v7 = v2;
        v8 = obj + 8772;
        W32(obj + 8144, v3);
        W32(obj + 8000, v3);
        W32(obj + 8048, v3);
        W32(obj + 8096, v3);
        do
        {
            v9 = v6;
            v10 = I32(v4);
            W32(v4, 255);
            hand_count_kinds(v7, v6, 0);
            win_result_clear(v8);
            v8 = v8 + 752;
            v11 = win_check_special(v7, v6, obj + 7692, 255, sp + 129, sp + 128, 0, 0);
            if (v11 == -1)
            {
                v63 = win_check_standard(v7, v9, obj + 7692, 255, sp + 129, sp + 128, 0, 0, 0, 0);
                if (v63 != -1) goto L_983F4;
                goto L_983F8;
            }
        L_983F4:;
            W32(v5, 9);
        L_983F8:;
            cr1 = Cmp(v6, 3);
            W32(v4, v10);
            v5 = v5 + 752;
            v4 = v4 + 400;
            v6 = v6 + 1;
        } while ((cr1 & 2) == 0);
        if (I32(obj + 12932) == 1) goto L_9908C;
        L_9841C:;
        W32(obj + 2520, 0);
        W32(obj + 1320, 0);
        W32(obj + 1720, 0);
        W32(obj + 2120, 0);
        L_98430:;
        v12 = v2;
        W32(obj + 1180, I32(obj + 8744));
        v13 = dealer_seat(v2);
        v14 = I32(obj + 8752);
        W32(obj + 1192, I32(obj + 12144));
        n1 = 4;
        v15 = obj + 1324;
        v16 = obj + 1196;
        v17 = obj + 7992;
        v18 = 0;
        W32(obj + 1184, v13);
        W32(obj + 1244, v14);
        W32(obj + 1188, 90);
        do
        {
            v19 = v15 - 4;
            v20 = I32(v15);
            v21 = v18 + obj;
            v22 = I32(v16 + 6960);
            v15 = v15 + 400;
            v18 = v18 + 752;
            W32(v16, v20 + I32(v19));
            v23 = I32(v17);
            v17 = v17 + 48;
            W32(v16 + 16, v23);
            v24 = I32(v21 + 9516);
            W32(v16 + 32, v22);
            W32(v16 + 16, v23 + v24);
            v16 = v16 + 4;
            n1 = n1 - 1;
        } while (n1 != 0);
        v25 = I32(obj + 12860);
        if (v25 == 1)
        {
            if (I32(obj + 13060) != 3) goto L_984DC;
            v36 = 2;
            W32(obj + 1188, 90);
            goto L_98630;
        }
        L_984DC:;
        v26 = I32(obj + 12856);
        if (v26 != 0)
        {
            W32(obj + 1192, 0);
        }
        v27 = I32(obj + 1244) + 1;
        W32(obj + 1244, v27);
        if (v27 > 99)
        {
            W32(obj + 1244, 99);
        }
        v28 = I32(obj + 13020);
        if ((uint)(I32(obj + 1180) - 4) <= 3U)
        {
            if (I32(obj + 12980) == 0)
            {
                v28 = I32(obj + 12936);
            }
        }
        if (v26 != 0) goto L_989A4;
        if (v28 == 0)
        {
            v121 = first_int(obj + 1228);
            if (I32(obj + v121 * 752 + 8884) != 0) goto L_989D4;
            v25 = I32(obj + 12860);
            goto L_98548;
        }
        if (v28 == 1) goto L_989D8;
        L_98548:;
        v29 = 1;
        L_9854C:;
        if (v25 == 1) goto L_989E4;
        L_98554:;
        if ((v29 & 0xFF) == 0) goto L_985A8;
        L_98560:;
        if (I32(obj + 12948) != 0)
        {
            W32(obj + 1180, I32(obj + 1180) + 1);
            goto L_98578;
        }
        W32(obj + 1180, I32(obj + 1180) + 2);
        L_98578:;
        v30 = obj + 1228;
        n2 = 4;
        do
        {
            v31 = I32(v30) + 1;
            W32(v30, v31 % 4);
            v30 = v30 + 4;
            n2 = n2 - 1;
        } while (n2 != 0);
        L_985A8:;
        if (I32(obj + 12940) != 0)
        {
            if (I32(obj + 1196) < 0) goto L_98B5C;
            if (I32(obj + 1200) < 0) goto L_98B5C;
            if (I32(obj + 1204) < 0) goto L_98B5C;
            if (I32(obj + 1208) < 0) goto L_98B5C;
        }
        v32 = I32(obj + 12980);
        if (v32 != 0) goto L_98940;
        v33 = I32(obj + 1180);
        v34 = 8;
        if (v33 <= 8) goto L_98950;
        if (I32(obj + 12944) == 1)
        {
            v34 = v33;
            if ((v33 & 3) == 0) goto L_9895C;
        }
        v34 = 8;
        cr2 = Cmp(8, v33);
        L_98614:;
        if ((cr2 & 4) == 0) goto L_98B5C;
        L_98618:;
        v35 = I32(obj + 13008);
        W8(obj + 896, 0);
        if (v35 != 0)
        {
            if (v34 - 1 != v33) goto L_9862C;
            v113 = first_int(obj + 1228);
            if (v13 != v113) goto L_9862C;
            v114 = I32(obj + 13008);
            if (v114 != 3)
            {
                v115 = obj + v13 * 752 + 8864;
                if (I32(v115 + 16) + I32(v115 + 12) == 0) goto L_9862C;
            }
            v116 = 1;
            v117 = I32(obj + v13 * 4 + 1196);
            do
            {
                v118 = v13 + v116;
                cr6 = Cmp(v116, 3);
                v116 = v116 + 1;
                if (I32(obj + v118 % 4 * 4 + 1196) >= v117) goto L_9862C;
            } while ((cr6 & 2) == 0);
            if (v114 == 1) goto L_98B5C;
            if (v13 != 0) goto L_98B5C;
            v36 = 0;
            W8(obj + 1248, 1);
            W32(obj + 1188, 181);
            goto L_98630;
        }
        L_9862C:;
        v36 = 1;
        L_98630:;
        if (I32(obj + 13144) == 1)
        {
            if (v36 != 0) goto L_9863C;
            v37 = I32(obj + 12856);
            if (v37 != 0) goto L_98640;
            v68 = I32(obj + 1228);
            v69 = 0;
            n5 = 4;
            v70 = I32(obj + v68 * 4 + 1196);
            do
            {
                v71 = v69 + v68;
                v69 = v69 + 1;
                v72 = v71 % 4;
                v73 = I32(obj + v72 * 4 + 1196);
                if (v73 > v70)
                {
                    v68 = v72;
                    v70 = v73;
                }
                n5 = n5 - 1;
            } while (n5 != 0);
            v74 = obj + v68 * 4 + 1184;
            v75 = obj + v68 * 400 + 1316;
            v76 = I32(obj + 12144) * 1000;
            v77 = I32(v75 + 4);
            W32(v74 + 12, I32(v74 + 12) + v76);
            W32(v75 + 4, v77 + v76);
            goto L_98650;
        }
        L_9863C:;
        v37 = I32(obj + 12856);
        L_98640:;
        if (v37 == 1)
        {
            if (U8(sp + 896) != 0) goto L_98650;
            v40 = I32(obj + 11780);
            W32(obj + 700, 1100);
            W32(obj + 916, -1);
            W32(obj + 904, -1);
            W32(obj + 908, -1);
            W32(obj + 912, -1);
            W32(obj + 920, 2000);
            W32(obj + 924, 5);
            W32(obj + v40 * 4 + 904, v37);
            goto L_98AE8;
        }
        if (v37 == 2)
        {
            v122 = I32(obj + 868);
            v123 = I32(obj + 872);
            v124 = I32(obj + 876);
            v125 = I32(obj + 880);
            W32(obj + 700, 1100);
            W32(obj + 904, v122);
            v40 = I32(obj + 11780);
            W32(obj + 908, v123);
            W32(obj + 912, v124);
            W32(obj + 916, v125);
            W32(obj + 920, 2000);
            W32(obj + 924, 1);
            goto L_98AE8;
        }
        L_98650:;
        if (I32(obj + 12860) != 0) goto L_98AB8;
        if (v37 != 0) goto L_98AB8;
        if (U8(sp + 896) != 0) goto L_98AB8;
        v38 = obj + 904;
        n3 = 4;
        v39 = 0;
        W32(obj + 700, 1100);
        do
        {
            if (I32(v39 + obj + 8884) == 9)
            {
                W32(v38, 1);
                goto L_986A8;
            }
            W32(v38, 0);
        L_986A8:;
            v39 = v39 + 752;
            v38 = v38 + 4;
            n3 = n3 - 1;
        } while (n3 != 0);
        v40 = I32(obj + 11780);
        W32(obj + 920, 2000);
        W32(obj + 924, 9);
        goto L_98AE8;
        L_986CC:;
        v41 = I32(obj + 12860);
        if (v41 != 0) goto L_98310;
        v3 = I32(obj + 12856);
        v1 = 0;
        W8(sp + 896, v41);
        v2 = obj + 932;
        if (v3 == 0)
        {
            v136 = score_nagashi_mangan(v2, obj + 8772);
            v1 = v136;
            if (v136 == -1) goto L_98320;
            W8(sp + 896, 1);
            W32(obj + 12856, 1);
            W32(obj + 11784, -1);
            W32(obj + 11780, v136);
            W32(obj + v136 * 400 + 1328, 255);
            goto L_98320;
        }
        L_986F0:;
        v42 = I32(obj + 11784);
        W32(obj + 2520, 0);
        W32(obj + 1320, 0);
        W32(obj + 1720, 0);
        W32(obj + 2120, 0);
        if (v42 == -1) goto L_98CB0;
        v43 = I32(obj + 11780);
        v44 = obj + 8000;
        v45 = obj + 1328;
        v46 = 0;
        v47 = v2;
        v48 = obj + 8772;
        v49 = obj;
        do
        {
            if (I32(v49 + 868) == -1)
            {
                win_result_clear(v48);
                W32(v44, 0);
                goto L_988D4;
            }
            v50 = I32(obj + 12856);
            W32(obj + 740, v46);
            W32(obj + 11780, v46);
            if (v50 == 1)
            {
                v51 = U8(v45 + 3);
                goto L_9877C;
            }
            v51 = U8(obj + 12143);
            if (v51 > 127)
            {
                v51 = v51 - 128;
            }
        L_9877C:;
            hand_count_kinds(v47, v46, 0);
            v52 = v51;
            v53 = obj + v51 * 4 + 7680;
            W32(v53 + 12, I32(v53 + 12) + 1);
            win_result_clear(sp + 132);
            v54 = win_check_special(v47, I32(obj + 11780), obj + 7692, v51, sp + 129, sp + 128, sp + 132, 0);
            v1 = v54;
            if (v54 != 1)
            {
                v55 = win_check_standard(v47, I32(obj + 11780), obj + 7692, v52, sp + 129, sp + 128, sp + 132, 0, 0, 0);
                v1 = v55;
            }
            v56 = I32(obj + 11780);
            if (v56 == v43)
            {
                v82 = obj + v56 * 400 + 1316;
                W32(v82 + 4, I32(v82 + 4) + I32(obj + 12144) * 1000);
            }
            v57 = I32(obj + 13000);
            v58 = I32(sp + 248);
            W32(sp + 880, 0);
            if (v57 == 1)
            {
                v81 = I32(obj + 8196);
                if (v56 == v81)
                {
                    v59 = I32(obj + 11784);
                    v58 = v58 * 2;
                    goto L_98858;
                }
                v59 = I32(obj + 11784);
                if (v59 != v81) goto L_98858;
                v58 = v58 * 2;
                goto L_98858;
            }
            v59 = I32(obj + 11784);
        L_98858:;
            if (v43 == v56)
            {
                v78 = I32(obj + 8752) * I32(obj + 13188);
                v79 = obj + v59 * 400 + 1316;
                v80 = obj + v56 * 400 + 1316;
                W32(v80 + 4, v58 + (v78 + I32(v80 + 4)));
                W32(v79 + 4, I32(v79 + 4) - (v58 + v78));
                W32(sp + 880, I32(sp + 880) + v58);
                goto L_988A4;
            }
            v60 = obj + v59 * 400 + 1316;
            v61 = obj + v56 * 400 + 1316;
            W32(v61 + 4, v58 + I32(v61 + 4));
            W32(v60 + 4, I32(v60 + 4) - v58);
            W32(sp + 880, I32(sp + 880) + v58);
        L_988A4:;
            W32(v44, I32(v44) + 1);
            memcpy(I32(obj + 11780) * 752 + obj + 8772, sp + 132, 752);
        L_988D4:;
            cr3 = Cmp(v46, 3);
            v49 = v49 + 4;
            v48 = v48 + 752;
            v44 = v44 + 48;
            v45 = v45 + 400;
            v46 = v46 + 1;
        } while ((cr3 & 2) == 0);
        if (I32(obj + 13032) == 1) goto L_990F4;
        L_988FC:;
        if (v1 == -1)
        {
            v112 = obj + 11852;
            if (I32(v112 + 100) != 0) goto L_98904;
            if (I32(v112 + 172) == 0) goto L_98430;
        }
        L_98904:;
        v62 = 0;
        do
        {
            dealer_seat(v2);
            cr4 = Cmp(v62, 3);
            v62 = v62 + 1;
        } while ((cr4 & 2) == 0);
        goto L_98430;
        L_98940:;
        if (v32 == 2)
        {
            v34 = 16;
            v33 = I32(obj + 1180);
            goto L_98950;
        }
        v34 = 4;
        v33 = I32(obj + 1180);
        L_98950:;
        cr2 = Cmp(v34, v33);
        if (v34 != v33) goto L_98614;
        if (v32 != 0) goto L_98B5C;
        L_9895C:;
        if (v34 > 15) goto L_98B5C;
        if (I32(obj + 12944) != 1) goto L_98B5C;
        v64 = 0;
        n4 = 4;
        do
        {
            v65 = v64 + obj;
            v64 = v64 + 4;
            if (I32(v65 + 1196) > 29999) goto L_98B5C;
            n4 = n4 - 1;
        } while (n4 != 0);
        W32(obj + 12864, 1);
        goto L_98618;
        L_989A4:;
        v66 = first_int(obj + 1228);
        if (I32(obj + v66 * 752 + 8880) == 0)
        {
            v119 = first_int(obj + 1228);
            v120 = I32(obj + v119 * 752 + 8876);
            if (v120 != 0) goto L_989D4;
            v29 = 1;
            v25 = I32(obj + 12860);
            W32(obj + 1244, v120);
            goto L_9854C;
        }
        L_989D4:;
        v25 = I32(obj + 12860);
        L_989D8:;
        v29 = 0;
        if (v25 != 1) goto L_98554;
        L_989E4:;
        v67 = I32(obj + 13060);
        if (v67 == 1) goto L_98560;
        if (v67 != 2) goto L_98554;
        goto L_985A8;
        L_98AB8:;
        v40 = I32(obj + 11780);
        W32(obj + 700, 1100);
        W32(obj + 916, -1);
        W32(obj + 920, 2000);
        W32(obj + 924, 9);
        W32(obj + 904, -1);
        W32(obj + 908, -1);
        W32(obj + 912, -1);
        L_98AE8:;
        face_result_update(v12, v40, I32(obj + 11784), v37);
        Leave(1056);
        return;
        L_98B5C:;
        v36 = 0;
        W32(obj + 1188, 5000);
        goto L_98630;
        L_98CB0:;
        if (U8(sp + 896) != 0)
        {
            v86 = sp + 132;
            memcpy(sp + 132, I32(obj + 11780) * 752 + obj + 8772, 752);
            goto L_98DB0;
        }
        if (v3 == 1)
        {
            v84 = I32(obj + 11780);
            v83 = U8(obj + v84 * 400 + 1331);
            goto L_98CD8;
        }
        v83 = U8(obj + 12143);
        if (v83 <= 127)
        {
            v84 = I32(obj + 11780);
            goto L_98CD8;
        }
        v83 = v83 - 128;
        v84 = I32(obj + 11780);
        L_98CD8:;
        v85 = v2;
        v86 = sp + 132;
        hand_count_kinds(v2, v84, 0);
        v87 = obj + v83 * 4 + 7680;
        v88 = v83;
        W32(v87 + 12, I32(v87 + 12) + 1);
        win_result_clear(sp + 132);
        v89 = win_check_special(v2, I32(obj + 11780), obj + 7692, v83, sp + 129, sp + 128, sp + 132, 0);
        v1 = v89;
        if (v89 != 1)
        {
            v90 = win_check_standard(v85, I32(obj + 11780), obj + 7692, v88, sp + 129, sp + 128, sp + 132, 0, 0, 0);
            v1 = v90;
        }
        L_98DB0:;
        v91 = I32(obj + 11780);
        v92 = I32(obj + 13000);
        v93 = obj + v91 * 400 + 1316;
        W32(v93 + 4, I32(v93 + 4) + I32(obj + 12144) * 1000);
        v94 = I32(sp + 248);
        if (v92 == 1)
        {
            if (v91 != I32(obj + 8196)) goto L_98DE8;
            v94 = v94 * 2;
        }
        L_98DE8:;
        v95 = v2;
        W32(sp + 880, 0);
        v96 = dealer_seat(v2);
        v97 = I32(obj + 11780);
        v98 = v94 < 0 && (v94 & 3) != 0 ? 1 : 0;
        v99 = v94 >> 2;
        v100 = v94 < 0 && (v94 & 1) != 0 ? 1 : 0;
        v101 = v94 >> 1;
        v102 = 1;
        v103 = 0;
        if (v97 == v96) goto L_995B4;
        while (true)
        {
            v104 = v102 + v97;
            v105 = v104 % 4;
            if (v97 == v105) goto L_99370;
            v106 = dealer_seat(v95);
            cr5 = Cmp(v102, 3);
            v102 = v102 + 1;
            v107 = v99 + v98;
            if (v105 == v106)
            {
                v107 = v101 + v100;
            }
            v108 = obj + v105 * 400 + 1316;
            v109 = v107 / 100 * 100;
            if (v107 != v109)
            {
                v107 = v109 + 100;
            }
            v110 = I32(obj + 13000);
            v111 = v107 + I32(obj + 8752) * I32(obj + 13188) / 3;
            v103 = v103 + v111;
            W32(v108 + 4, I32(v108 + 4) - v111);
            W32(sp + 880, I32(sp + 880) + v107);
            if (v110 == 1)
            {
                if (I32(obj + 8196) != v105) goto L_98EE4;
                v103 = v103 + v107;
                W32(v108 + 4, I32(v108 + 4) - v107);
                W32(sp + 880, I32(sp + 880) + v107);
            }
        L_98EE4:;
            if ((cr5 & 2) != 0) goto L_9936C;
            v97 = I32(obj + 11780);
        }
        L_9908C:;
        if (I32(obj + 12860) != 0) goto L_9841C;
        if (I32(obj + 12948) == 1)
        {
            v137 = 1500;
            v138 = -1500;
            v139 = ((I32(obj + 8884) == 0 ? 1 : 0) ^ 1) + (I32(obj + 9636) != 0 ? 1 : 0) + (I32(obj + 10388) != 0 ? 1 : 0) + (I32(obj + 11140) != 0 ? 1 : 0);
            if (v139 != 2)
            {
                v137 = 1000;
                v138 = -3000;
                if (v139 != 3)
                {
                    v137 = 0;
                    v138 = 0;
                    if (v139 == 1)
                    {
                        v137 = 3000;
                        v138 = -1000;
                    }
                }
            }
            v140 = obj + 1320;
            v141 = 0;
            n7 = 4;
            do
            {
                if (I32(v141 + obj + 8884) != 0)
                {
                    W32(v140, v137);
                    goto L_9935C;
                }
                W32(v140, v138);
            L_9935C:;
                v141 = v141 + 752;
                v140 = v140 + 400;
                n7 = n7 - 1;
            } while (n7 != 0);
            goto L_990D4;
        }
        if (I32(obj + 8884) != 0)
        {
            if (I32(obj + 10388) != 0) goto L_990D4;
            v171 = I32(obj + 2120);
            W32(obj + 1320, I32(obj + 1320) + 1000);
            W32(obj + 2120, v171 - 1000);
            goto L_990D4;
        }
        if (I32(obj + 10388) != 0)
        {
            v126 = I32(obj + 2120);
            W32(obj + 1320, I32(obj + 1320) - 1000);
            W32(obj + 2120, v126 + 1000);
        }
        L_990D4:;
        v127 = 0;
        do
        {
            dealer_seat(v7);
            cr7 = Cmp(v127, 3);
            v127 = v127 + 1;
        } while ((cr7 & 2) == 0);
        goto L_98430;
        L_990F4:;
        v128 = obj + 868;
        v129 = obj + 9516;
        n6 = 4;
        v130 = 0;
        L_99108:;
        if (I32(v128) != -1)
        {
            if (I32(obj + 12892) == 2)
            {
                if (I32(v129 - 228) == 0) goto L_99120;
                W32(v129, I32(v129) + 1);
                v134 = obj + I32(obj + 11784) * 752 + 9504;
                W32(v134 + 12, I32(v134 + 12) - 1);
            }
        L_99120:;
            v131 = v129 - 136;
            v132 = I32(v131);
            if (v132 != 0)
            {
                v133 = I32(obj + 13052);
                if (v133 == 1) goto L_991DC;
                if (v133 == 2) goto L_991C8;
                if (v133 == 3) goto L_991DC;
            }
        }
        L_99150:;
        v128 = v128 + 4;
        v130 = v130 + 400;
        v129 = v129 + 752;
        n6 = n6 - 1;
        if (n6 != 0) goto L_99108;
        goto L_988FC;
        L_991C8:;
        if (I32(v130 + obj + 1332) != 255) goto L_99150;
        L_991DC:;
        W32(v129, v132 + I32(v129));
        v135 = obj + I32(obj + 11784) * 752 + 9504;
        W32(v135 + 12, I32(v135 + 12) - I32(v131));
        goto L_99150;
        L_9936C:;
        v97 = I32(obj + 11780);
        L_99370:;
        v142 = 0;
        v143 = obj + 8000;
        v144 = 752;
        v145 = v86;
        v146 = obj + v97 * 400 + 1316;
        W32(v146 + 4, v103 + I32(v146 + 4));
        if (v97 == 0) goto L_993E8;
        L_993A4:;
        W32(v143, 0);
        v143 = v143 + 48;
        win_result_clear(v142 * 752 + obj + 8772);
        cr8 = Cmp(v142, 3);
        v142 = v142 + 1;
        if ((cr8 & 2) != 0) goto L_99420;
        L_993D4:;
        v144 = 752;
        v145 = v86;
        if (I32(obj + 11780) != v142) goto L_993A4;
        L_993E8:;
        W32(v143, I32(v143) + 1);
        v143 = v143 + 48;
        memcpy(I32(obj + 11780) * 752 + obj + 8772, v145, v144);
        cr9 = Cmp(v142, 3);
        v142 = v142 + 1;
        if ((cr9 & 2) == 0) goto L_993D4;
        L_99420:;
        if (I32(obj + 13032) != 1) goto L_988FC;
        if (I32(obj + 12892) == 2)
        {
            v147 = I32(obj + 11780);
            v157 = v147 * 752;
            if (I32(obj + v157 + 9288) == 0) goto L_9943C;
            v158 = 1;
            v159 = obj + v157 + 9504;
            W32(v159 + 12, I32(v159 + 12) + 3);
            do
            {
                v147 = I32(obj + 11780);
                cr11 = Cmp(v158, 3);
                v160 = v158 + v147;
                v158 = v158 + 1;
                v161 = v160 % 4;
                if (v147 == v161) goto L_9943C;
                v162 = obj + v161 * 752 + 9504;
                W32(v162 + 12, I32(v162 + 12) - 1);
            } while ((cr11 & 2) == 0);
        }
        v147 = I32(obj + 11780);
        L_9943C:;
        v148 = v147 * 752;
        v149 = I32(obj + v148 + 9380);
        if (v149 == 0) goto L_988FC;
        v150 = I32(obj + 13052);
        if (v150 != 1)
        {
            if (v150 == 2)
            {
                if (I32(obj + v147 * 400 + 1332) != 255) goto L_988FC;
                goto L_99474;
            }
            if (v150 != 3) goto L_988FC;
        }
        L_99474:;
        v151 = obj + v148 + 9504;
        v152 = 1;
        W32(v151 + 12, I32(v151 + 12) + v149 * 3);
        do
        {
            v153 = I32(obj + 11780);
            cr10 = Cmp(v152, 3);
            v154 = v152 + v153;
            v152 = v152 + 1;
            v155 = v154 % 4;
            if (v153 == v155) goto L_988FC;
            v156 = obj + v155 * 752 + 9504;
            W32(v156 + 12, I32(v156 + 12) - I32(obj + v153 * 752 + 9380));
        } while ((cr10 & 2) == 0);
        goto L_988FC;
        L_995B4:;
        v163 = v94 / 3;
        v164 = v163 / 100 * 100;
        if (v163 != v164)
        {
            v163 = v164 + 100;
        }
        v165 = 1;
        v103 = 0;
        L_995FC:;
        do
        {
            v166 = v165 + v97;
            cr12 = Cmp(v165, 3);
            v165 = v165 + 1;
            v167 = v166 % 4;
            if (v97 == v167) goto L_99370;
            v168 = I32(obj + 13000);
            v169 = obj + v167 * 400 + 1316;
            v170 = I32(obj + 8752) * I32(obj + 13188) / 3;
            v103 = v163 + (v103 + v170);
            W32(v169 + 4, I32(v169 + 4) - (v163 + v170));
            W32(sp + 880, I32(sp + 880) + v163);
            if (v168 == 1) goto L_99680;
        L_99678:;
            if ((cr12 & 2) == 0) goto L_995FC;
            goto L_99370;
        L_99680:;
            if (I32(obj + 8196) != v167) goto L_99678;
            v103 = v103 + v163;
            W32(v169 + 4, I32(v169 + 4) - v163);
            W32(sp + 880, I32(sp + 880) + v163);
        } while ((cr12 & 2) == 0);
        goto L_99370;
    }

    public static void ui_clear_bgm_flag(int obj)
    {
        ui_flag_clear(obj + 15836);
    }

    public static void mj_set_mode(int obj, int a2, int a3)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0;
        if ((uint)a2 > 5U) goto L_99854;
        switch (a2)
        {
            case 0:
                W32(obj + 700, a3);
                W32(obj, 2);
                goto L_99854;
            case 1:
                W32(obj, 100);
                goto L_99854;
            case 2:
                W32(obj, 110);
                goto L_99854;
            case 3:
                AchGameEnd(obj);
                goto L_998D8;
            case 4:
                ui_set_phase(obj + 15836, 2);
                v2 = I32(obj + 932);
                if (v2 == 1)
                {
                    rank_unset(obj + 932);
                    save_update_progress(obj, 8);
                    mj_set_mode(obj, 1, 0);
                    scene_transition(obj, 1, 1, -1, 0, 0, 7, 20, 3);
                    goto L_99854;
                }
                if (v2 != 2) goto L_99854;
                mj_set_mode(obj, 1, 0);
                v3 = obj;
                goto L_99904;
            case 5:
                W32(obj, 300);
                goto L_99854;
        }
        return;
        L_997D8:;
        over50000_flag_set(obj + 932);
        v1 = trial_next_kind(obj + 932);
        AchTrial(obj, v1);
        W32(obj + 15828, v1);
        if (v1 == 1)
        {
            ui_set_phase(obj + 15836, 5);
            trial_stage_next(obj + 932, 0);
            save_update_progress(obj, 8);
            goto L_99818;
        }
        if (v1 <= 1)
        {
            if (v1 != 0) goto L_99818;
            ui_set_phase(obj + 15836, 2);
            save_update_progress(obj, 8);
            goto L_99818;
        }
        if (v1 == 2)
        {
            ui_set_phase(obj + 15836, 5);
            save_update_progress(obj, 32);
            goto L_99818;
        }
        if (v1 == 3)
        {
            ui_set_phase(obj + 15836, 5);
            save_update_progress(obj, 512);
            save_update_progress(obj, 64);
        }
        L_99818:;
        mj_set_mode(obj, 1, 0);
        scene_transition(obj, 1, 1, -1, 0, 0, 2, 10, 3);
        L_99854:;
        return;
        L_998D8:;
        v4 = I32(obj + 932);
        if (v4 == 1) goto L_997D8;
        if (v4 != 2) goto L_99854;
        mj_set_mode(obj, 1, 0);
        v3 = obj;
        L_99904:;
        scene_transition(v3, 1, 1, -1, 0, 0, 0, 20, 0);
        goto L_99854;
    }

    public static void ingame_main(int obj)
    {
        int v1 = 0, v2 = 0, v3 = 0, n1 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0;
        int v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0;
        int v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0;
        int v42 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, n2 = 0, v49 = 0, v50 = 0, v51 = 0, v52 = 0, v53 = 0, v54 = 0;
        int v55 = 0, n3 = 0, v56 = 0, v57 = 0, v58 = 0, v59 = 0, v60 = 0, v61 = 0, v62 = 0, v63 = 0, n4 = 0, v64 = 0, v65 = 0, v66 = 0;
        int n5 = 0, v67 = 0, v68 = 0, v69 = 0, v70 = 0, v71 = 0, v72 = 0, v73 = 0, v74 = 0, v75 = 0, v76 = 0, v77 = 0, v78 = 0, v79 = 0;
        int v80 = 0, v81 = 0, v82 = 0, n6 = 0, v83 = 0, v84 = 0, v85 = 0, v86 = 0, v87 = 0, v88 = 0, v89 = 0, v90 = 0, v91 = 0, v92 = 0;
        int v93 = 0, v94 = 0, v95 = 0, v96 = 0, n7 = 0, v97 = 0, v98 = 0, v99 = 0, v100 = 0, n8 = 0, v101 = 0, v102 = 0, v103 = 0, v104 = 0;
        int v105 = 0, v106 = 0, v107 = 0, v108 = 0, v109 = 0, v110 = 0, v111 = 0, v112 = 0, v113 = 0, v114 = 0, v115 = 0, v116 = 0, v117 = 0, v118 = 0;
        int v119 = 0, v120 = 0, v121 = 0, v122 = 0, v123 = 0, v124 = 0, v125 = 0, v126 = 0, v127 = 0, v128 = 0, v129 = 0, v130 = 0, v131 = 0, v132 = 0;
        int n9 = 0, v133 = 0, v134 = 0, v135 = 0, v136 = 0, v137 = 0, v138 = 0, v139 = 0, v140 = 0, v141 = 0, v142 = 0, v144 = 0, v145 = 0, v146 = 0;
        int v147 = 0, v148 = 0, v149 = 0, n10 = 0, v150 = 0, v151 = 0, v152 = 0, n11 = 0, v153 = 0, v154 = 0, v155 = 0, v156 = 0, v157 = 0, v158 = 0;
        int v159 = 0, v160 = 0, v161 = 0, v162 = 0, n12 = 0, v163 = 0, v164 = 0, v165 = 0, v166 = 0, v167 = 0, v168 = 0, n13 = 0, v169 = 0, v170 = 0;
        int v171 = 0, v172 = 0, v173 = 0, n14 = 0, v174 = 0, v175 = 0, v176 = 0, v177 = 0, v178 = 0, v179 = 0, v180 = 0, v181 = 0, v182 = 0, v183 = 0;
        int v184 = 0, v185 = 0, v186 = 0, v187 = 0, v188 = 0, v189 = 0, v190 = 0, v191 = 0, v192 = 0, v193 = 0, n15 = 0, v194 = 0, v195 = 0, v196 = 0;
        int n16 = 0, v197 = 0, v198 = 0, v199 = 0, v200 = 0, v201 = 0, v202 = 0, v203 = 0, cr1 = 0, v204 = 0, v205 = 0, v206 = 0, v207 = 0, v208 = 0;
        int v209 = 0, v210 = 0, v211 = 0, v212 = 0, v213 = 0, v214 = 0, v215 = 0, v216 = 0, v217 = 0, v218 = 0, v219 = 0, v220 = 0, v221 = 0, v222 = 0;
        int v223 = 0, v224 = 0, v225 = 0, v226 = 0, v227 = 0, v228 = 0, v229 = 0, v230 = 0, v231 = 0, v232 = 0, v233 = 0, v234 = 0, v235 = 0, v236 = 0;
        int v237 = 0, v238 = 0, n17 = 0, v239 = 0, v240 = 0, v241 = 0, v242 = 0, v243 = 0, v244 = 0, v245 = 0, v246 = 0, v247 = 0, v248 = 0, v249 = 0;
        int v250 = 0, v251 = 0, v252 = 0, v253 = 0, v254 = 0, v255 = 0, v256 = 0, v257 = 0, v258 = 0, v259 = 0, v260 = 0, v261 = 0, v262 = 0, v263 = 0;
        int v264 = 0, n18 = 0, v265 = 0, v266 = 0, v267 = 0, v268 = 0, v269 = 0, v270 = 0, n19 = 0, v271 = 0, v272 = 0, v273 = 0, v274 = 0, v275 = 0;
        int v276 = 0, v277 = 0, v278 = 0, v279 = 0, n20 = 0, v280 = 0, v281 = 0, v282 = 0, v283 = 0, v284 = 0, v285 = 0, v286 = 0, v287 = 0, v288 = 0;
        int v289 = 0, v290 = 0, v291 = 0, v292 = 0, n21 = 0, v293 = 0, v294 = 0, v295 = 0, v296 = 0, v297 = 0, v298 = 0, cr2 = 0, v299 = 0, v300 = 0;
        int v301 = 0, v302 = 0, v303 = 0, v304 = 0, cr3 = 0, v305 = 0, n22 = 0, v306 = 0, v307 = 0, v308 = 0, v309 = 0, v310 = 0, v311 = 0, v312 = 0;
        int v313 = 0, v314 = 0, v315 = 0, n23 = 0, v316 = 0, v317 = 0, v318 = 0, v319 = 0, v320 = 0, n24 = 0, v321 = 0, cr4 = 0, v322 = 0, v323 = 0;
        int v324 = 0, v325 = 0, n25 = 0, v326 = 0, cr5 = 0, v327 = 0, v328 = 0, v329 = 0, v330 = 0, v331 = 0, v332 = 0, v333 = 0, v334 = 0, v335 = 0;
        int v336 = 0, v337 = 0, v338 = 0, v339 = 0, v340 = 0, v341 = 0, v342 = 0, v343 = 0, v344 = 0, v345 = 0, v346 = 0, v347 = 0, v348 = 0, v349 = 0;
        int v350 = 0, v351 = 0, v352 = 0, v353 = 0, v354 = 0, v355 = 0, v356 = 0, v357 = 0, v358 = 0, v359 = 0, v360 = 0, v361 = 0, v362 = 0, n26 = 0;
        int v363 = 0, v364 = 0, v365 = 0, v366 = 0, v367 = 0, v368 = 0, v369 = 0, v370 = 0, v371 = 0;
        long v143 = 0;
        double x1 = 0, x2 = 0, x3 = 0;
        int sp = Enter(272);
        v1 = I32(obj + 900);
        if (v1 != 0)
        {
            W32(obj + 928, (-U8(obj + 15764) >> 31 & 3) * v1);
            W32(obj + 900, 0);
        }
        v2 = I32(obj + 928);
        if (v2 <= 0)
        {
            v3 = I32(obj + 700);
            if (v3 != 3002)
            {
                if (v3 > 3002)
                {
                    if (v3 == 8106)
                    {
                        W32(obj + 692, I32(obj + 692) | 8);
                        v14 = call_banner_step(obj + 15836, obj + 932, obj + 904, 20);
                        if (v14 != 10) goto L_99C64;
                        W32(obj + 700, I32(obj + 920));
                        goto L_99AD8;
                    }
                    if (v3 > 8106)
                    {
                        if (v3 == 9104)
                        {
                            v39 = rule_window_step(obj + 15836, obj + 932, 2);
                            if (v39 != 12) goto L_9A230;
                            W32(obj + 700, 9106);
                            sprites_show_group(obj + 15836, 1, 1);
                            goto L_9A230;
                        }
                        if (v3 > 9104) goto L_9A1E8;
                        if (v3 == 9006) goto L_9AAC0;
                        if (v3 > 9006) goto L_9A4AC;
                        if (v3 == 9002)
                        {
                            v221 = score_table_step(obj + 15836, obj + 932, 1);
                            if (v221 != 10) goto L_9AAEC;
                            W32(obj + 700, 9004);
                            sprites_show_group(obj + 15836, 1, 0);
                            goto L_9AAEC;
                        }
                        if (v3 == 9004)
                        {
                            v230 = score_table_step(obj + 15836, obj + 932, 2);
                            if (v230 == 12)
                            {
                                W32(obj + 700, 9006);
                                sprites_show_group(obj + 15836, 1, 1);
                                goto L_9AAEC;
                            }
                            if (v230 != 13) goto L_9AAEC;
                            W32(obj + 700, 9006);
                            goto L_9AAEC;
                        }
                        if (v3 != 9000) goto L_99C64;
                        sprites_snapshot(obj + 15836);
                        score_table_step(obj + 15836, obj + 932, 0);
                        W32(obj + 692, I32(obj + 692) | 4096);
                        W32(obj + 700, 9002);
                        goto L_99AD8;
                    }
                    if (v3 == 6500) goto L_9A25C;
                    if (v3 > 6500) goto L_9A188;
                    if (v3 == 5002)
                    {
                        mj_stub_noop_e();
                        W32(obj + 692, I32(obj + 692) | 128);
                        W32(obj + 700, 6000);
                        goto L_99AD8;
                    }
                    if (v3 > 5002) goto L_9A244;
                    if (v3 == 5000) goto L_9B204;
                    if (v3 > 5000)
                    {
                        v111 = match_end_step(obj + 15836, obj + 932);
                        if (v111 == 10)
                        {
                            W32(obj + 700, 5002);
                        }
                        W32(obj + 692, I32(obj + 692) | 32);
                        goto L_99AD8;
                    }
                    if (v3 != 3004) goto L_99C64;
                    W32(obj + 692, I32(obj + 692) | 0x10000);
                    v11 = timer_wait_frames(obj, 60);
                    if ((v11 & 0xFF) == 0) goto L_99C64;
                    v12 = I32(obj + 692);
                    W32(obj + 700, I32(obj + 1188));
                    W32(obj + 692, v12 | 16);
                    goto L_99AD8;
                }
                if (v3 == 187) goto L_99E28;
                if (v3 > 187)
                {
                    if (v3 == 300)
                    {
                        reaction_resolve(obj);
                        goto L_99AD8;
                    }
                    if (v3 > 300) goto L_99F28;
                    if (v3 == 255) goto L_9A95C;
                    if (v3 > 255)
                    {
                        if (v3 == 262) goto L_9B920;
                        if (v3 == 263)
                        {
                            v238 = 0;
                            n17 = 14;
                            W32(obj + 784, 8);
                            do
                            {
                                v239 = v238 + obj;
                                v238 = v238 + 4;
                                W32(v239 + 792, 0);
                                n17 = n17 - 1;
                            } while (n17 != 0);
                            v240 = I32(obj + 220);
                            if (v240 != 255)
                            {
                                v241 = obj + v240 * 4 + 784;
                                v242 = obj + I32(obj + 224) * 4 + 784;
                                W32(v241 + 8, I32(v241 + 8) | 1);
                                W32(v242 + 8, I32(v242 + 8) | 1);
                            }
                            v243 = I32(obj + 228);
                            if (v243 != 255)
                            {
                                v244 = obj + v243 * 4 + 784;
                                v245 = obj + I32(obj + 232) * 4 + 784;
                                W32(v244 + 8, I32(v244 + 8) | 2);
                                W32(v245 + 8, I32(v245 + 8) | 2);
                            }
                            v246 = I32(obj + 236);
                            if (v246 != 255)
                            {
                                v247 = obj + v246 * 4 + 784;
                                v248 = obj + I32(obj + 240) * 4 + 784;
                                W32(v247 + 8, I32(v247 + 8) | 4);
                                W32(v248 + 8, I32(v248 + 8) | 4);
                            }
                            W32(obj + 700, 186);
                            goto L_99AD8;
                        }
                        if (v3 != 261) goto L_99C64;
                        reaction_collect(obj);
                        W32(obj + 692, I32(obj + 692) | 1024);
                        goto L_99AD8;
                    }
                    if (v3 == 192)
                    {
                        v204 = I32(obj + I32(obj + 11836) * 4 + 11796);
                        if (v204 == 0) goto L_9C26C;
                        if (v204 == 7) goto L_9C248;
                        if (v204 == 5)
                        {
                            kandora_reveal_pending(obj + 932, 2);
                            win_type_set(obj + 932, 1);
                            v327 = I32(obj + 11780);
                            W32(obj + 700, 500);
                            W32(obj + 11788, v327);
                            W32(obj + 11784, -1);
                            W32(obj + 752, v327);
                            goto L_99AD8;
                        }
                        if (v204 == 6)
                        {
                            W32(obj + 700, 195);
                            W32(obj + 780, 1);
                            goto L_99AD8;
                        }
                        if (v204 != 9) goto L_99C64;
                        win_type_set(obj + 932, 0);
                        v205 = I32(obj + 11780);
                        W32(obj + 12860, 1);
                        if (I32(obj + v205 * 48 + 7968) == 1)
                        {
                            snd_play_auto(0x2559A0, 2, 2, 0, 1);
                            v205 = I32(obj + 11780);
                        }
                        W32(obj + v205 * 48 + 7968, 2);
                        W32(obj + 700, 500);
                        goto L_99AD8;
                    }
                    if (v3 == 195) goto L_9C020;
                    if (v3 != 188) goto L_99C64;
                    draw_action_menu(obj + 15836, 2);
                    turn_apply_own_action(obj);
                    ui_drawn_tile_place(obj + 15836, obj + 932);
                    v13 = I32(obj + 692);
                    W32(obj + 900, 1);
                    W32(obj + 692, v13 | 0x1C0000 | 1024);
                    goto L_99AD8;
                }
                if (v3 == 100) goto L_9A30C;
                if (v3 > 100) goto L_99FC0;
                if (v3 == 90)
                {
                    hand_start(obj + 932);
                    ui_deal_positions(obj + 15836, obj + 932);
                    win_type_set(obj + 932, 0);
                    v66 = 0;
                    n5 = 14;
                    W8(obj + 861, 0);
                    W32(obj + 880, -1);
                    W8(obj + 896, 0);
                    W32(obj + 784, 16);
                    W32(obj + 788, -1);
                    W32(obj + 736, 0);
                    W32(obj + 748, 0);
                    W32(obj + 756, -1);
                    W32(obj + 760, 0);
                    W32(obj + 764, 0);
                    W32(obj + 768, 0);
                    W32(obj + 772, 0);
                    W32(obj + 776, 0);
                    W32(obj + 780, 0);
                    W32(obj + 856, 0);
                    W8(obj + 860, 0);
                    W32(obj + 868, -1);
                    W32(obj + 872, -1);
                    W32(obj + 876, -1);
                    W32(obj + 884, 0);
                    W8(obj + 888, 0);
                    do
                    {
                        v67 = v66 + obj;
                        v66 = v66 + 4;
                        W32(v67 + 792, 1);
                        n5 = n5 - 1;
                    } while (n5 != 0);
                    v68 = I32(obj + 692);
                    W32(obj + 700, 91);
                    W32(obj + 692, v68 | 1966080 | 3072);
                    draw_action_menu(obj + 15836, 2);
                    goto L_99AD8;
                }
                if (v3 > 90)
                {
                    if (v3 == 93) goto L_9BB70;
                    if (v3 == 95)
                    {
                        v233 = U8(obj + 860);
                        W32(obj + 692, I32(obj + 692) | 0x180001);
                        if (v233 != 0)
                        {
                            W8(obj + 860, 0);
                            W32(obj + 856, 0);
                        }
                        W32(obj + 856, I32(obj + 856) + 1);
                        v234 = deal_animation_step(obj + 15836, obj + 932, obj + 856, obj + 760, obj + 861);
                        if ((v234 & 0xFF) == 0) goto L_99C64;
                        W32(obj + 700, 100);
                        W32(obj + 900, 2);
                        goto L_99AD8;
                    }
                    if (v3 != 91) goto L_99C64;
                    v58 = timer_wait_frames(obj, 10);
                    if ((v58 & 0xFF) == 0) goto L_99C64;
                    W32(obj + 700, 93);
                    goto L_99AD8;
                }
                if (v3 == 2)
                {
                    load_begin(obj + 15836, 3, obj + 932);
                    W32(obj + 692, I32(obj + 692) | 128);
                    W32(obj + 700, 4);
                    goto L_99AD8;
                }
                if (v3 == 4)
                {
                    loading_spinner();
                    v229 = load_queue_step(obj + 15836);
                    if (v229 != 2) goto L_9B1B8;
                    load_finish(obj + 15836);
                    W32(obj + 700, 90);
                    goto L_9B1B8;
                }
                if (v3 != 0) goto L_99C64;
                sprites_hide_all(obj + 15836);
                sprites_reset_colour(obj + 15836);
                n1 = 14;
                v4 = 0;
                W32(obj + 700, 90);
                W32(obj + 11780, 0);
                W32(obj + 784, 16);
                W32(obj + 788, -1);
                do
                {
                    v5 = obj + v4;
                    v4 = v4 + 4;
                    W32(v5 + 792, 1);
                    n1 = n1 - 1;
                } while (n1 != 0);
                ui_state_hand_reset(obj + 15836);
                v6 = I32(obj + 692);
                W32(obj + 700, 2);
                W32(obj + 692, v6 | 128);
                goto L_99AD8;
            }
            W32(obj + 692, I32(obj + 692) | 0x8000);
            v7 = fade_step(obj + 15836);
            if ((v7 & 0xFF) == 0) goto L_99C64;
            v8 = I32(obj + 692);
            W32(obj + 700, 3004);
            W32(obj + 692, v8 | 0x10000);
            goto L_99AD8;
        }
        W32(obj + 928, v2 - 1);
        L_99AD8:;
        Leave(272);
        return;
        L_99C2C:;
        v9 = chatter_start(obj + 932, obj + 15400, v10, 5, 95);
        W32(obj + 700, v9);
        reaction_target_clear(obj + 15400);
        L_99C64:;
        goto L_99AD8;
        L_99E28:;
        v15 = obj + 792;
        v16 = action_menu_own(obj + 15836, obj + 932, obj + 788, I32(obj + 784), v15);
        v17 = I32(obj + 13164);
        v18 = v16;
        if (v17 > 300) goto L_99EF8;
        v19 = I32(obj + 892);
        if (v17 * 60 >= v19) goto L_99EF0;
        v20 = I32(obj + 844);
        W32(obj + 788, 0);
        if (v20 == 0) goto L_9A448;
        if (I32(obj + 1328) == 255) goto L_9A448;
        v18 = 10;
        W32(obj + 788, 19);
        L_99EB4:;
        draw_action_menu(obj + 15836, 2);
        W32(obj + 700, 188);
        L_99ECC:;
        if (v18 == 21)
        {
            ingame_state_swap(obj + 932, obj + 700, 0, 9100);
            goto L_99EDC;
        }
        if (v18 == 22)
        {
            ingame_state_swap(obj + 932, obj + 700, 0, 9200);
        }
        L_99EDC:;
        W32(obj + 692, I32(obj + 692) | 0x100000);
        goto L_99AD8;
        L_99EF0:;
        W32(obj + 892, v19 + 1);
        L_99EF8:;
        if (v18 == 10) goto L_9A29C;
        if (v18 != 20) goto L_99ECC;
        ingame_state_swap(obj + 932, obj + 700, 0, 9000);
        goto L_99EDC;
        L_99F28:;
        if (v3 == 1102)
        {
            v88 = ui_win_wait_step(obj + 15836);
            if ((v88 & 0xFF) == 0) goto L_99C64;
            announce_step(obj);
            W32(obj + 692, I32(obj + 692) | 0x1C0000 | 2056);
            goto L_99AD8;
        }
        if (v3 > 1102)
        {
            if (v3 == 2001)
            {
                v206 = win_result_step(obj + 15836, obj + 932);
                if (v206 == 10)
                {
                    W32(obj + 700, 2002);
                }
                W32(obj + 692, I32(obj + 692) | 4);
                goto L_99AD8;
            }
            if (v3 > 2001)
            {
                if (v3 == 2002)
                {
                    se_stop_channel5();
                    W32(obj + 692, I32(obj + 692) | 4);
                    W32(obj + 700, 3000);
                    goto L_99AD8;
                }
                if (v3 != 3000) goto L_99C64;
                hand_advance(obj + 932);
                v112 = U8(obj + 1248);
                W32(obj + 12856, 0);
                W32(obj + 2520, 0);
                W32(obj + 2120, 0);
                W32(obj + 1720, 0);
                W32(obj + 1320, 0);
                if (v112 != 0)
                {
                    W32(obj + 11796, 10);
                    W32(obj + 11800, 11);
                    W32(obj + 784, 512);
                    W32(obj + 11792, 2);
                }
                v113 = I32(obj + 1188);
                v114 = I32(obj + 1192);
                v115 = I32(obj + 1244);
                v116 = I32(obj + 1196);
                v117 = I32(obj + 1212);
                v118 = I32(obj + 1228);
                v119 = I32(obj + 1200);
                v120 = I32(obj + 1216);
                v121 = I32(obj + 1232);
                v122 = I32(obj + 1204);
                v123 = I32(obj + 1220);
                v124 = I32(obj + 1236);
                v125 = I32(obj + 1208);
                v126 = I32(obj + 1224);
                v127 = I32(obj + 1240);
                W32(obj + 8744, I32(obj + 1180));
                W8(obj + 896, v112);
                W32(obj + 12144, v114);
                W32(obj + 8752, v115);
                W32(obj + 1324, v116);
                W32(obj + 7992, v117);
                W32(obj + 8156, v118);
                W32(obj + 1724, v119);
                W32(obj + 8040, v120);
                W32(obj + 8160, v121);
                W32(obj + 2124, v122);
                W32(obj + 8088, v123);
                W32(obj + 8164, v124);
                W32(obj + 2524, v125);
                W32(obj + 8136, v126);
                W32(obj + 8168, v127);
                W32(obj + 700, v113);
                W32(obj + 22940, 1);
                if (v113 == 5000) goto L_9B1B8;
                fade_start(obj + 15836, 10, 1);
                W32(obj + 692, I32(obj + 692) | 0x8000);
                W32(obj + 700, 3002);
                snd_play_auto(0x2559B0, 2, 2, 0, 1);
                goto L_99AD8;
            }
            if (v3 != 2000) goto L_99C64;
            ui_result_reset(obj + 15836, obj + 932);
            W32(obj + 692, I32(obj + 692) | 4);
            W32(obj + 700, 2001);
            goto L_99AD8;
        }
        if (v3 == 500)
        {
            draw_action_menu(obj + 15836, 2);
            hand_finish(obj);
            goto L_99AD8;
        }
        if (v3 == 1100)
        {
            v232 = ui_win_wait_set(obj + 15836, obj + 904, I32(obj + 924));
            if ((v232 & 0xFF) == 0)
            {
                announce_step(obj);
                W32(obj + 692, I32(obj + 692) | 0x1C0000 | 8);
                goto L_99AD8;
            }
            W32(obj + 700, 1102);
            goto L_99AD8;
        }
        if (v3 != 400) goto L_99C64;
        v21 = I32(obj + 12948);
        if (v21 != 0)
        {
            if (I32(obj + 8176) <= 69) goto L_99F64;
            win_type_set(obj + 932, 0);
            W32(obj + 12860, 0);
            W32(obj + 700, 500);
            goto L_9C8EC;
        }
        if (I32(obj + 8176) > 34)
        {
            win_type_set(obj + 932, 0);
            W32(obj + 12860, v21);
            W32(obj + 700, 500);
            goto L_9C8EC;
        }
        L_99F64:;
        v22 = I32(obj + 736);
        if (v22 == 1)
        {
            v281 = obj + 932;
            W32(obj + 11780, I32(obj + 740));
            goto L_9C888;
        }
        if (v22 == 2)
        {
            v349 = I32(obj + 740);
            v281 = obj + 932;
            W32(obj + 11780, v349);
            hand_sort(v281, v349);
            W32(obj + 736, 0);
            goto L_9C888;
        }
        v23 = I32(obj + 11780);
        goto L_99FA4;
        L_99F80:;
        if (I32(obj + v23 * 48 + 7964) != 255) goto L_9C884;
        L_99FA4:;
        v23 = v23 + 1;
        W32(obj + 11780, v23);
        if (v23 != 4) goto L_99F80;
        v23 = 0;
        W32(obj + 11780, 0);
        goto L_99F80;
        L_99FC0:;
        if (v3 == 182) goto L_9A89C;
        if (v3 > 182) goto L_9A520;
        if (v3 == 180)
        {
            v222 = check_abort_four_kans(obj);
            if ((v222 & 0xFF) == 0) goto L_99C64;
            v223 = I32(obj + 8756);
            if (v223 == -1) goto L_9CC38;
            v224 = I32(obj + 8760);
            W32(obj + 700, 261);
            W32(obj + 12140, v224);
            W32(obj + 11780, v223);
            goto L_99AD8;
        }
        if (v3 > 180)
        {
            v96 = 0;
            n7 = 14;
            do
            {
                v97 = obj + v96;
                v96 = v96 + 4;
                W32(v97 + 792, -1);
                n7 = n7 - 1;
            } while (n7 != 0);
            v98 = I32(obj + 11792);
            v99 = 0;
            v100 = 0;
            if (v98 <= 0) goto L_9AF34;
            n8 = v98;
            v101 = obj + 11796;
            goto L_9AE64;
        }
        if (v3 != 150) goto L_99C64;
        memset(obj + 152, 0, 108);
        v24 = I32(obj + 736);
        if (v24 != 0)
        {
            W32(obj + 700, 185);
            goto L_9A16C;
        }
        if (U8(obj + 861) != 0)
        {
            v26 = obj + 932;
            W8(obj + 861, v24);
            goto L_9A05C;
        }
        v25 = I32(obj + 12852);
        if (v25 != 0)
        {
            W32(obj + 12852, v25 - 1);
        }
        if (I32(obj + 748) == 1)
        {
            v26 = obj + 932;
            v27 = I32(obj + 11780);
            v28 = wall_draw(v26, 2);
            W32(obj + 748, v24);
            goto L_9A048;
        }
        v26 = obj + 932;
        v27 = I32(obj + 11780);
        v28 = wall_draw(v26, 1);
        L_9A048:;
        W32(obj + v27 * 400 + 1328, v28);
        L_9A05C:;
        v29 = I32(obj + 11780);
        v30 = v26;
        W32(obj + 8756, -1);
        v31 = win_possible(v26, v29, 0);
        if ((v31 & 0xFF) != 0)
        {
            W32(obj + 252, 1);
        }
        v32 = riichi_options(v30, I32(obj + 11780));
        if (v32 == 1)
        {
            W32(obj + 244, v32);
        }
        v33 = I32(obj + 13096);
        if (v33 == 0)
        {
            if (I32(obj + 8176) > 66)
            {
                W32(obj + 244, v33);
            }
        }
        v34 = I32(obj + 11780);
        if (I32(obj + v34 * 48 + 7972) != 0)
        {
            tenpai_furiten_update(v30, v34);
            v34 = I32(obj + 11780);
            if (v34 == 255) goto L_9A0F4;
            v328 = I32(obj + (v34 * 100 + (I32(obj + v34 * 400 + 1328) + 66 & 0xFF)) * 4 + 1252);
            if (v328 != 1) goto L_9A0F4;
            W32(obj + 252, v328);
        }
        L_9A0F4:;
        if (I32(obj + 13060) != 0)
        {
            if (I32(obj + 13072) != 0)
            {
                if (I32(obj + v34 * 400 + 1412) == 255) goto L_9D478;
            }
        }
        L_9A128:;
        W32(obj + 700, 1100);
        W32(obj + 924, 8);
        W32(obj + 916, -1);
        W32(obj + 904, -1);
        W32(obj + 908, -1);
        W32(obj + 912, -1);
        W32(obj + 920, 180);
        W32(obj + v34 * 4 + 904, 1);
        L_9A16C:;
        v35 = I32(obj + 692);
        W32(obj + 900, 1);
        W32(obj + 692, v35 | 1024);
        goto L_99AD8;
        L_9A188:;
        if (v3 == 8000)
        {
            if ((uint)(I32(obj + 15572) - 7) <= 2U)
            {
                v94 = chatter_start(obj + 932, obj + 15400, I32(obj + 15584), 15, 100);
                W32(obj + 700, v94);
                goto L_99AD8;
            }
            reaction_flags_reset(obj + 15400);
            W32(obj + 700, 100);
            goto L_99AD8;
        }
        if (v3 > 8000)
        {
            if (v3 == 8102) goto L_9B804;
            if (v3 == 8104)
            {
                ui_banner_seats_clear(obj + 15836, obj + 904);
                W32(obj + 700, 8106);
                goto L_99AD8;
            }
            if (v3 != 8100) goto L_99C64;
            v59 = I32(obj + 924);
            v60 = v59 ^ 5;
            v61 = ((v60 >> 31) - (v60 >> 31 ^ v60) >> 31 & -18) + 18;
            if (v59 == 1)
            {
                v61 = 17;
            }
            v62 = obj + 22312;
            v63 = obj + 8884;
            n4 = 4;
            v64 = 0;
            do
            {
                if (I32(v62) != -1)
                {
                    v65 = I32(v63);
                    if (v65 != 0)
                    {
                        if (v65 != 9)
                        {
                            if (v65 != 10)
                            {
                                W32(obj + 15584, v64);
                                v371 = chatter_start(obj + 932, obj + 15400, v64, v61, 8102);
                                W32(obj + 700, v371);
                                goto L_99AD8;
                            }
                        }
                    }
                }
                v64 = v64 + 1;
                v62 = v62 + 4;
                v63 = v63 + 752;
                n4 = n4 - 1;
            } while (n4 != 0);
            W32(obj + 700, 8104);
            goto L_99AD8;
        }
        if (v3 == 6504)
        {
            loading_spinner();
            v207 = load_queue_step(obj + 15836);
            if (v207 != 2) goto L_9B1B8;
            load_finish(obj + 15836);
            mj_set_mode(obj, 4, 0);
            goto L_9B1B8;
        }
        if (v3 == 7000) goto L_9C068;
        if (v3 != 6502) goto L_99C64;
        L_9A1AC:;
        load_begin(obj + 15836, 2, obj + 932);
        v36 = I32(obj + 700);
        W32(obj + 692, I32(obj + 692) | 128);
        W32(obj + 700, v36 + 2);
        goto L_99AD8;
        L_9A1E8:;
        if (v3 == 9202)
        {
            v89 = config_window_step(obj + 15836, obj + 932, 1);
            if (v89 != 10) goto L_9A648;
            W32(obj + 700, 9204);
            sprites_show_group(obj + 15836, 1, 0);
            goto L_9A648;
        }
        if (v3 > 9202) goto L_9A60C;
        if (v3 == 9108)
        {
            v49 = obj + 15836;
            v50 = obj + 932;
            rule_window_step(v49, v50, 4);
            goto L_9A4E8;
        }
        if (v3 == 9200)
        {
            sprites_snapshot(obj + 15836);
            config_window_step(obj + 15836, obj + 932, 0);
            W32(obj + 692, I32(obj + 692) | 16384);
            W32(obj + 700, 9202);
            goto L_99AD8;
        }
        if (v3 != 9106) goto L_99C64;
        v37 = rule_window_step(obj + 15836, obj + 932, 3);
        if (v37 == 10)
        {
            W32(obj + 700, 9108);
        }
        L_9A230:;
        W32(obj + 692, I32(obj + 692) | 8192);
        goto L_99AD8;
        L_9A244:;
        if (v3 == 6002) goto L_9A1AC;
        if (v3 == 6004) goto L_9B178;
        if (v3 != 6000) goto L_99C64;
        L_9A25C:;
        sprites_hide_all(obj + 15836);
        W32(obj + 692, I32(obj + 692) | 128);
        ui_clear_bgm_flag(obj);
        W32(obj + 700, I32(obj + 700) + 2);
        goto L_99AD8;
        L_9A294:;
        v18 = 10;
        W32(obj + 788, v38);
        L_9A29C:;
        if (I32(obj + 788) != 13) goto L_99EB4;
        W32(obj + 788, 19);
        goto L_99EB4;
        L_9A30C:;
        reaction_flags_shift(obj + 15400);
        if (I32(obj + 13060) != 0)
        {
            v40 = I32(obj + 13068);
            if (v40 == 1)
            {
                v90 = I32(obj + 1412);
                if (v90 == 255) goto L_9A334;
                v91 = v90 & 0xFF;
                if (v91 <= 26) goto L_9A334;
                if (v91 > 30) goto L_9A334;
                v92 = I32(obj + 1812);
                if (v92 != v90) goto L_9A334;
                v93 = I32(obj + 2212);
                if (v93 != v92) goto L_9A334;
                if (I32(obj + 2612) != v93) goto L_9A334;
                if (I32(obj + 12840) != 0) goto L_9A334;
                win_type_set(obj + 932, 0);
                W32(obj + 12860, v40);
                W32(obj + 700, 500);
                goto L_9A42C;
            }
        L_9A334:;
            v41 = I32(obj + 13064);
            if (v41 == 1)
            {
                if (I32(obj + 7972) == 0) goto L_9A340;
                if (I32(obj + 8020) == 0) goto L_9A340;
                if (I32(obj + 8068) == 0) goto L_9A340;
                if (I32(obj + 8116) == 0) goto L_9A340;
                win_type_set(obj + 932, 0);
                W32(obj + 7968, 2);
                W32(obj + 8112, 2);
                W32(obj + 8064, 2);
                W32(obj + 8016, 2);
                W32(obj + 12860, v41);
                snd_play_auto(0x2559A0, 2, 2, 0, 1);
                W32(obj + 700, 500);
                goto L_9A42C;
            }
        }
        L_9A340:;
        v42 = check_abort_four_kans(obj);
        if ((v42 & 0xFF) != 0)
        {
            v43 = I32(obj + 11780);
            v44 = obj + v43 * 48 + 7952;
            v45 = I32(v44 + 20);
            if (v45 == 1)
            {
                if (I32(v44 + 24) != 2) goto L_9A37C;
                W32(v44 + 24, v45);
                v43 = I32(obj + 11780);
            }
        L_9A37C:;
            if (v43 != 0)
            {
                if (I32(obj + 7972) == 1)
                {
                    if (I32(obj + 7976) != 1) goto L_9A390;
                    W32(obj + 7976, 0);
                }
            L_9A390:;
                if (v43 == 1) goto L_9A3AC;
            }
            if (I32(obj + 8020) == 1)
            {
                if (I32(obj + 8024) != 1) goto L_9A3A4;
                W32(obj + 8024, 0);
            }
        L_9A3A4:;
            if (v43 == 2) goto L_9A3C0;
        L_9A3AC:;
            if (I32(obj + 8068) == 1)
            {
                if (I32(obj + 8072) != 1) goto L_9A3B8;
                W32(obj + 8072, 0);
            }
        L_9A3B8:;
            if (v43 == 3) goto L_9A3CC;
        L_9A3C0:;
            if (I32(obj + 8116) == 1)
            {
                if (I32(obj + 8120) != 1) goto L_9A3CC;
                W32(obj + 8120, 0);
            }
        L_9A3CC:;
            W32(obj + v43 * 48 + 7988, 0);
            v46 = I32(obj + 11780);
            W32(obj + v46 * 48 + 8008, 0);
            passed_tile_clear(obj + 932, I32(obj + 11780));
            W32(obj + 700, 150);
        }
        L_9A42C:;
        v47 = I32(obj + 692);
        W32(obj + 900, 1);
        W32(obj + 692, v47 | 0x180000);
        goto L_99AD8;
        L_9A448:;
        v48 = v15;
        v38 = 0;
        n2 = 14;
        do
        {
            if (I32(v48) != 0) goto L_9A294;
            v38 = v38 + 1;
            v48 = v48 + 4;
            n2 = n2 - 1;
        } while (n2 != 0);
        v18 = 10;
        goto L_9A29C;
        L_9A4AC:;
        if (v3 == 9100)
        {
            sprites_snapshot(obj + 15836);
            rule_window_step(obj + 15836, obj + 932, 0);
            W32(obj + 692, I32(obj + 692) | 8192);
            W32(obj + 700, 9102);
            goto L_99AD8;
        }
        if (v3 == 9102)
        {
            v231 = rule_window_step(obj + 15836, obj + 932, 1);
            if (v231 != 10) goto L_9A230;
            W32(obj + 700, 9104);
            sprites_show_group(obj + 15836, 1, 0);
            goto L_9A230;
        }
        if (v3 != 9008) goto L_99C64;
        v49 = obj + 15836;
        v50 = obj + 932;
        score_table_step(v49, v50, 4);
        L_9A4E8:;
        ingame_state_swap(v50, obj + 700, 1, 0);
        sprites_show_group(v49, 0, 0);
        goto L_99AD8;
        L_9A520:;
        if (v3 == 185)
        {
            v192 = I32(obj + 11780);
            if (v192 != 0) goto L_9C55C;
            v193 = 0;
            n15 = 14;
            if (I32(obj + 7972) == 2)
            {
                v292 = 0;
                n21 = 13;
                goto L_9C9E0;
            }
            do
            {
                v194 = obj + v193;
                v193 = v193 + 4;
                W32(v194 + 792, 1);
                n15 = n15 - 1;
            } while (n15 != 0);
            v195 = I32(obj + 756);
            if (v195 == -1) goto L_9C3D0;
            if (v195 > 4095) goto L_9C784;
            v196 = 0;
            n16 = 13;
            goto L_9B8F4;
        }
        if (v3 > 185) goto L_9AD40;
        if (v3 != 183) goto L_99C64;
        draw_action_menu(obj + 15836, 2);
        v51 = obj + I32(obj + 788) * 4 + 784;
        v52 = I32(v51 + 8);
        v53 = v52 & 0x800000;
        if (v53 == 0)
        {
            v287 = v52 & 0xFFFF;
            W32(v51 + 8, v287);
            if (v287 > 15)
            {
                W32(v51 + 8, v287 - 16);
                W32(obj + 8004, 1);
            }
            v288 = I32(obj + 784);
            v289 = I32(v51 + 8);
            W32(obj + 11836, v289);
            if (v288 == 128)
            {
                W32(obj + 700, 192);
                goto L_9A5B0;
            }
            if (v288 == 256)
            {
                v350 = I32(obj + 11840);
                v351 = I32(obj + 740) * 4;
                v352 = I32(obj + v289 * 4 + 11796);
                W32(obj + 15576, 2);
                W32(obj + 15580, v53);
                W32(obj + v351 + 704, v352);
                W32(obj + v351 + 720, v350);
                W32(obj + 15572, 7);
                W32(obj + 700, 262);
                goto L_9A5B0;
            }
            if (I32(obj + v289 * 4 + 11796) == 10)
            {
                W32(obj + 700, 5000);
                goto L_9A5B0;
            }
            W32(obj + 700, 90);
            goto L_9A5B0;
        }
        v54 = I32(obj + 784);
        W32(v51 + 8, v52 & 0xFFFF);
        if (v54 == 128)
        {
            W32(obj + 700, 185);
            goto L_9A594;
        }
        if (v54 == 256)
        {
            W32(obj + 700, 262);
            goto L_9A594;
        }
        W32(obj + 700, 90);
        L_9A594:;
        W32(obj + 720, -1);
        W32(obj + 704, -1);
        draw_action_menu(obj + 15836, 2);
        L_9A5B0:;
        v55 = 0;
        n3 = 14;
        W32(obj + 788, -1);
        W32(obj + 784, 16);
        do
        {
            v56 = v55 + obj;
            v55 = v55 + 4;
            W32(v56 + 792, 1);
            n3 = n3 - 1;
        } while (n3 != 0);
        ui_hide_action_menu(obj + 15836);
        W32(obj + 900, 1);
        W32(obj + 692, 1835010);
        goto L_99AD8;
        L_9A60C:;
        if (v3 == 9206)
        {
            v187 = config_window_step(obj + 15836, obj + 932, 3);
            if (v187 != 10) goto L_9A648;
            W32(obj + 700, 9208);
            goto L_9A648;
        }
        if (v3 > 9206)
        {
            if (v3 == 9208)
            {
                v49 = obj + 15836;
                v50 = obj + 932;
                config_window_step(v49, v50, 4);
                goto L_9A4E8;
            }
            if (v3 != 9300) goto L_99C64;
            v10 = I32(obj + 15568);
            if (v10 != -1) goto L_99C2C;
            W32(obj + 700, 95);
            goto L_99AD8;
        }
        if (v3 != 9204) goto L_99C64;
        v57 = config_window_step(obj + 15836, obj + 932, 2);
        if (v57 == 12)
        {
            W32(obj + 700, 9206);
            sprites_show_group(obj + 15836, 1, 1);
        }
        L_9A648:;
        W32(obj + 692, I32(obj + 692) | 16384);
        goto L_99AD8;
        L_9A89C:;
        v69 = action_menu_call(obj + 15836, obj + 932, obj + 788, I32(obj + 784), obj + 792);
        v70 = I32(obj + 13164);
        if (v70 > 300) goto L_9AC08;
        v71 = I32(obj + 892);
        if (v70 * 60 >= v71) goto L_9AC00;
        v72 = I32(obj + 792);
        if (v72 != -1)
        {
            v73 = 0;
            if ((v72 & 0x800000) != 0) goto L_9C750;
            v74 = obj + 796;
            v73 = 0;
            goto L_9A928;
        L_9A918:;
            v74 = v74 + 4;
            if ((v75 & 0x800000) != 0) goto L_9C750;
        L_9A928:;
            v75 = I32(v74);
            v73 = v73 + 1;
            if (v75 != -1) goto L_9A918;
        }
        W32(obj + 788, 0);
        L_9A940:;
        W32(obj + 700, 183);
        L_9A948:;
        W32(obj + 692, 0x40002);
        goto L_99AD8;
        L_9A95C:;
        kandora_reveal_pending(obj + 932, 2);
        v76 = I32(obj + 12836);
        if (v76 == 255)
        {
            v77 = I32(obj + 11780);
            v226 = obj + v77 * 400 + 1324;
            v227 = I32(v226 + 4);
            W32(v226 + 4, v3);
            W32(obj + 12140, v227);
            goto L_9A9C0;
        }
        v77 = I32(obj + 11780);
        v78 = obj + v77 * 400 + 1324;
        v79 = obj + (v77 * 100 + v76) * 4 + 1248;
        v80 = I32(v79 + 4);
        W32(v79 + 4, I32(v78 + 4));
        W32(obj + 12140, v80);
        W32(v78 + 4, v3);
        L_9A9C0:;
        v81 = obj + 14896;
        v82 = obj + 7972;
        n6 = 4;
        v83 = 0;
        do
        {
            if (I32(v82) != 0)
            {
                v84 = I32(v81);
                v85 = I32(obj + 12140);
                W32(v81, v84 + 1);
                W32(obj + (v83 + v84) * 4 + 13360, v85 % 256);
            }
            v83 = v83 + 96;
            v82 = v82 + 48;
            v81 = v81 + 4;
            n6 = n6 - 1;
        } while (n6 != 0);
        hand_sort(obj + 932, v77);
        discard_push(obj + 932, I32(obj + 11780));
        tenpai_furiten_update(obj + 932, I32(obj + 11780));
        if (I32(obj + 12976) == 1)
        {
            v86 = I32(obj + 11780);
            v228 = v86 * 48;
            if (I32(obj + v228 + 8004) != 1) goto L_9AA70;
            if (I32(obj + v228 + 7968) == 1)
            {
                snd_play_auto(0x2559A0, 2, 2, 0, 1);
                v86 = I32(obj + 11780);
            }
            W32(obj + v86 * 48 + 7968, 2);
            v86 = I32(obj + 11780);
            goto L_9AA70;
        }
        v86 = I32(obj + 11780);
        L_9AA70:;
        W32(obj + 700, 1100);
        W32(obj + 916, -1);
        W32(obj + 904, -1);
        W32(obj + 908, -1);
        W32(obj + 912, -1);
        W32(obj + 900, 1);
        W32(obj + 920, 261);
        W32(obj + 924, 10);
        W32(obj + v86 * 4 + 904, 1);
        goto L_99AD8;
        L_9AAC0:;
        v87 = score_table_step(obj + 15836, obj + 932, 3);
        if (v87 == 10)
        {
            W32(obj + 700, 9008);
            goto L_9AAEC;
        }
        if (v87 == 13)
        {
            v256 = I32(obj + 692);
            W32(obj + 700, 6500);
            W32(obj + 692, v256 | 128);
            goto L_99AD8;
        }
        L_9AAEC:;
        W32(obj + 692, I32(obj + 692) | 4096);
        goto L_99AD8;
        L_9AC00:;
        W32(obj + 892, v71 + 1);
        L_9AC08:;
        if (v69 != 10) goto L_9A948;
        goto L_9A940;
        L_9AD40:;
        v95 = I32(obj + 784);
        W32(obj + 892, 0);
        ui_action_menu_build(obj + 15836, obj + 932, obj + 788, v95, obj + 792);
        W32(obj + 700, 187);
        draw_action_menu(obj + 15836, 2);
        draw_action_menu(obj + 15836, 0);
        if (I32(obj + 7972) == 1)
        {
            if (I32(obj + 784) != 4) goto L_9ADB0;
            draw_action_menu(obj + 15836, 2);
        }
        L_9ADB0:;
        if (U8(obj + 22950) == 0) goto L_99C64;
        if ((I32(obj + 784) & 42) == 0) goto L_99C64;
        draw_action_menu(obj + 15836, 2);
        goto L_99AD8;
        L_9AE30:;
        v102 = v100 * 4;
        v103 = I32(obj + 12976);
        v100 = v100 + 1;
        W32(obj + v102 + 792, v99 + 0x10000);
        if (v103 == 1)
        {
            v108 = v100 * 4;
            W32(obj + 796, v99 + 16);
            v100 = v100 + 1;
            v109 = obj + v108 + 784;
            W32(v109 + 8, I32(v109 + 8) + 0x20000);
        }
        L_9AE58:;
        v99 = v99 + 1;
        v101 = v101 + 4;
        n8 = n8 - 1;
        if (n8 == 0) goto L_9AF34;
        L_9AE64:;
        v104 = I32(v101);
        if (v104 == 0) goto L_9AE30;
        if (v104 != 5)
        {
            if (v104 == 6) goto L_9AEC8;
            if (v104 == 4) goto L_9AEC8;
        L_9AE88:;
            if (v104 == 1)
            {
                v129 = v100 * 4;
                v100 = v100 + 1;
                W32(obj + v129 + 792, v99 + 0x100000);
                goto L_9AE58;
            }
            if (v104 == 2)
            {
                v225 = v100 * 4;
                v100 = v100 + 1;
                W32(obj + v225 + 792, v99 + 0x200000);
                goto L_9AE58;
            }
            if (v104 == 3)
            {
                v257 = v100 * 4;
                v100 = v100 + 1;
                W32(obj + v257 + 792, v99 + 0x400000);
                goto L_9AE58;
            }
            if (v104 != 9) goto L_9AE58;
            v105 = v100 * 4;
            v100 = v100 + 1;
            W32(obj + v105 + 792, v99 + 0x1000000);
            goto L_9AE58;
        L_9AEC8:;
            v106 = v100 * 4;
            v100 = v100 + 1;
            W32(obj + v106 + 792, v99 + 0x80000);
            goto L_9AE88;
        }
        v107 = v100 * 4;
        v100 = v100 + 1;
        W32(obj + v107 + 792, v99 + 0x40000);
        goto L_9AE58;
        L_9AF34:;
        v110 = I32(obj + 784);
        if (v110 == 512)
        {
            v267 = v100 * 4;
            W32(obj + v267 + 792, v99 + 0x4000000);
            W32(obj + v267 + 796, v99 + 0x2000000);
            goto L_9AF5C;
        }
        W32(obj + v100 * 4 + 792, 0x8000FF);
        L_9AF5C:;
        ui_hand_cursor_set(obj + 15836, obj + 788, v110, obj + 792);
        W32(obj + 700, 182);
        W32(obj + 692, 1835010);
        draw_action_menu(obj + 15836, 2);
        draw_action_menu(obj + 15836, 1);
        W32(obj + 900, 1);
        W32(obj + 892, 0);
        goto L_99AD8;
        L_9B178:;
        loading_spinner();
        v128 = load_queue_step(obj + 15836);
        if (v128 == 2)
        {
            load_finish(obj + 15836);
            mj_set_mode(obj, 3, 0);
        }
        L_9B1B8:;
        W32(obj + 692, I32(obj + 692) | 128);
        goto L_99AD8;
        L_9B204:;
        v130 = obj + 1324;
        v131 = obj + 940;
        v132 = obj + 9516;
        n9 = 4;
        v133 = obj + 968;
        v134 = v130;
        v135 = 0;
        v136 = obj;
        do
        {
            v137 = v133;
            v138 = v136;
            v133 = v133 + 60;
            v136 = v136 + 4;
            W32(v137, 0);
            W32(v137 + 8, 0);
            W32(v137 + 28, 0);
            W32(v137 + 16, 0);
            W32(v137 + 4, -1);
            W32(v137 + 12, 0);
            W32(v137 + 20, 0);
            v139 = I32(v132);
            v132 = v132 + 752;
            W32(v137 + 24, 0);
            W32(v137, v139);
            v140 = I32(v134);
            v134 = v134 + 400;
            W32(v137 + 8, v140);
            W32(v137 + 28, I32(v138 + 13344));
            v141 = I32(obj + 13192);
            v142 = v141 + v135;
            W32(sp + 112 + v142 % 4 * 4 + 16, v135);
            v135 = v135 + 1;
            n9 = n9 - 1;
        } while (n9 != 0);
        v143 = 0;
        L_9B2C0:;
        v144 = v141 + (int)v143;
        v145 = v130;
        v146 = 0;
        v147 = 0;
        v148 = v144 % 4;
        v149 = v148 * 4;
        n10 = 4;
        v150 = sp + 128;
        L_9B308:;
        if (v148 != v146)
        {
            v151 = I32(obj + v148 * 400 + 1324);
            v152 = I32(v145);
            if (v151 < v152) goto L_9B714;
            if (v151 == v152) goto L_9B6F4;
        }
        L_9B324:;
        v146 = v146 + 1;
        v150 = v150 + 4;
        v145 = v145 + 400;
        n10 = n10 - 1;
        if (n10 != 0) goto L_9B308;
        v143 = v143 + 1;
        W32(sp + 112 + v149 + 32, v147);
        if (v143 != 4) goto L_9B2C0;
        n11 = 4;
        v153 = v131 + 32;
        v154 = 0;
        L_9B378:;
        v155 = v153;
        v156 = 0;
        v157 = I32(v153 + 4);
        W32(v153, I32(v154 + (sp + 144)));
        if (v157 < 0)
        {
            v157 = -v157;
            v156 = 1;
        }
        v158 = I32(obj + 13160);
        if (v158 == 1) goto L_9B750;
        if (v158 <= 1)
        {
            if (v158 != 0) goto L_9B3BC;
            v184 = v157 >> 31;
            v249 = (MulHi(v157, 0x51EB851F) >> 5) - v184;
            v250 = v249 / 10;
            if (v249 - v250 * 10 <= 4) goto L_9B794;
            goto L_9B788;
        }
        if (v158 == 2)
        {
            W32(v155 + 8, I32(v155 + 8) + v157 / 1000);
            goto L_9B3BC;
        }
        if (v158 == 3)
        {
            v184 = v157 >> 31;
            v262 = (MulHi(v157, 0x51EB851F) >> 5) - v184;
            v263 = v262 / 10;
            if (v262 - v263 * 10 > 0) goto L_9B788;
            goto L_9B794;
        }
        L_9B3BC:;
        if ((v156 & 0xFF) != 0)
        {
            W32(v155 + 8, -I32(v155 + 8));
        }
        v154 = v154 + 4;
        v153 = v153 + 60;
        W32(v155 + 16, I32(v155 + 8) - 30);
        n11 = n11 - 1;
        if (n11 != 0) goto L_9B378;
        v159 = I32(sp + 144);
        v160 = I32(sp + 148);
        v161 = I32(sp + 152);
        v162 = I32(sp + 156);
        n12 = 4;
        v163 = 0;
        v164 = -1;
        W32(sp + 140, -1);
        W32(sp + 128, -1);
        W32(sp + 132, -1);
        W32(sp + 136, -1);
        W32(sp + 112 + v159 * 4 + 16, v159);
        W32(sp + 112 + v160 * 4 + 16, v160);
        W32(sp + 112 + v161 * 4 + 16, v161);
        W32(sp + 112 + v162 * 4 + 16, v162);
        do
        {
            v165 = v163 + (sp + 128);
            if (I32(v165) == -1)
            {
                W32(v165, I32(sp + 112 + v164 * 4 + 16));
            }
            v163 = v163 + 4;
            v164 = v164 + 1;
            n12 = n12 - 1;
        } while (n12 != 0);
        v166 = I32(obj + 13012);
        if ((uint)v166 <= 4U)
        {
            switch (v166)
            {
                case 0:
                    goto L_9B4BC;
                case 1:
                    v174 = I32(sp + 128);
                    v175 = I32(sp + 132);
                    if (v174 == v175)
                    {
                        v366 = I32(sp + 136);
                        if (v174 == v366)
                        {
                            if (I32(sp + 140) == v174) goto L_9D5C4;
                            W32(sp + 120, 5);
                            W32(sp + 124, -15);
                            W32(sp + 112, 5);
                            W32(sp + 116, 5);
                            goto L_9B4D0;
                        }
                        if (I32(sp + 140) == v366) goto L_9B4D0;
                        W32(sp + 116, 15);
                        W32(sp + 120, -10);
                        W32(sp + 124, -20);
                        W32(sp + 112, 15);
                        goto L_9B4D0;
                    }
                    v176 = I32(sp + 136);
                    if (v175 == v176)
                    {
                        if (I32(sp + 140) == v175)
                        {
                            W32(sp + 124, -5);
                            W32(sp + 112, 15);
                            W32(sp + 116, -5);
                            W32(sp + 120, -5);
                            goto L_9B4D0;
                        }
                        W32(sp + 112, 20);
                        W32(sp + 120, 0);
                        W32(sp + 124, -20);
                        W32(sp + 116, 0);
                        goto L_9B4D0;
                    }
                    if (I32(sp + 140) == v176) goto L_9D1E4;
                    W32(sp + 112, 20);
                    W32(sp + 116, 10);
                    W32(sp + 120, -10);
                    W32(sp + 124, -20);
                    goto L_9B4D0;
                case 2:
                    v177 = I32(sp + 128);
                    v178 = I32(sp + 132);
                    if (v177 == v178)
                    {
                        v367 = I32(sp + 136);
                        if (v177 == v367)
                        {
                            if (I32(sp + 140) == v177) goto L_9D5C4;
                            W32(sp + 120, 10);
                            W32(sp + 124, -30);
                            W32(sp + 112, 10);
                            W32(sp + 116, 10);
                            goto L_9B4D0;
                        }
                        if (I32(sp + 140) == v367) goto L_9B4D0;
                        W32(sp + 116, 20);
                        W32(sp + 120, -10);
                        W32(sp + 124, -30);
                        W32(sp + 112, 20);
                        goto L_9B4D0;
                    }
                    v179 = I32(sp + 136);
                    if (v178 == v179)
                    {
                        if (I32(sp + 140) == v178)
                        {
                            W32(sp + 124, -10);
                            W32(sp + 112, 30);
                            W32(sp + 116, -10);
                            W32(sp + 120, -10);
                            goto L_9B4D0;
                        }
                        W32(sp + 112, 30);
                        W32(sp + 120, 0);
                        W32(sp + 124, -30);
                        W32(sp + 116, 0);
                        goto L_9B4D0;
                    }
                    if (I32(sp + 140) == v179)
                    {
                        v344 = -20;
                        v345 = 30;
                        goto L_9D1EC;
                    }
                    W32(sp + 112, 30);
                    W32(sp + 116, 10);
                    W32(sp + 120, -10);
                    W32(sp + 124, -30);
                    goto L_9B4D0;
                case 3:
                    v180 = I32(sp + 128);
                    v181 = I32(sp + 132);
                    if (v180 == v181)
                    {
                        v353 = I32(sp + 136);
                        if (v180 == v353) goto L_9D450;
                        if (I32(sp + 140) == v353) goto L_9B4D0;
                        W32(sp + 116, 30);
                        W32(sp + 120, -10);
                        W32(sp + 124, -50);
                        W32(sp + 112, 30);
                        goto L_9B4D0;
                    }
                    v182 = I32(sp + 136);
                    if (v181 == v182) goto L_9D3D0;
                    if (I32(sp + 140) == v182)
                    {
                        v344 = -30;
                        v345 = 50;
                        goto L_9D1EC;
                    }
                    W32(sp + 112, 50);
                    W32(sp + 116, 10);
                    W32(sp + 120, -10);
                    W32(sp + 124, -50);
                    goto L_9B4D0;
                case 4:
                    v180 = I32(sp + 128);
                    v181 = I32(sp + 132);
                    if (v180 == v181)
                    {
                        v365 = I32(sp + 136);
                        if (v180 == v365) goto L_9D450;
                        if (I32(sp + 140) == v365) goto L_9B4D0;
                        W32(sp + 116, 35);
                        W32(sp + 120, -20);
                        W32(sp + 124, -50);
                        W32(sp + 112, 35);
                        goto L_9B4D0;
                    }
                    v183 = I32(sp + 136);
                    if (v181 == v183) goto L_9D3D0;
                    if (I32(sp + 140) == v183)
                    {
                        W32(sp + 112, 50);
                        W32(sp + 116, 20);
                        W32(sp + 124, -35);
                        W32(sp + 120, -35);
                        goto L_9B4D0;
                    }
                    W32(sp + 112, 50);
                    W32(sp + 116, 20);
                    W32(sp + 120, -20);
                    W32(sp + 124, -50);
                    goto L_9B4D0;
            }
            Leave(272); return;
        L_9B4BC:;
            W32(sp + 112, 0);
            W32(sp + 124, 0);
            W32(sp + 120, 0);
            W32(sp + 116, 0);
        }
        L_9B4D0:;
        x1 = 0.0;
        x2 = 0.0;
        v167 = v131 + 44;
        v168 = 0;
        n13 = 4;
        do
        {
            v169 = I32(v167 + 4);
            v170 = I32(v167 - 12);
            v171 = I32(sp + I32(v168 + (sp + 144)) * 4 + 112);
            W32(v167, v171);
            W64(sp + 176, (long)(v171 + v169));
            x3 = (float)(double)I64(sp + 176);
            WF32(v168 + (sp + 160), x3);
            if (v170 == 0)
            {
                x2 = (float)(x2 + 1.0);
                goto L_9B554;
            }
            x1 = (float)(x1 - x3);
        L_9B554:;
            v168 = v168 + 4;
            v167 = v167 + 60;
            n13 = n13 - 1;
        } while (n13 != 0);
        v172 = v131 + 52;
        v173 = 0;
        n14 = 4;
        do
        {
            if (I32(v172 - 20) != 0)
            {
                WF32(v172, F32(v173 + (sp + 160)));
                goto L_9B58C;
            }
            WF32(v172, (float)(x1 / x2));
        L_9B58C:;
            v172 = v172 + 60;
            v173 = v173 + 4;
            n14 = n14 - 1;
        } while (n14 != 0);
        match_end_skip(obj + 15836);
        W32(obj + 692, I32(obj + 692) | 32);
        W32(obj + 700, 5001);
        goto L_99AD8;
        L_9B6F4:;
        if (I32(obj + 13036) != 0) goto L_9B324;
        if (I32(sp + 112 + v149 + 16) <= I32(v150)) goto L_9B324;
        L_9B714:;
        v147 = v147 + 1;
        goto L_9B324;
        L_9B750:;
        v184 = v157 >> 31;
        v185 = (MulHi(v157, 0x51EB851F) >> 5) - v184;
        v186 = v185 / 10;
        if (v185 - v186 * 10 <= 5) goto L_9B794;
        L_9B788:;
        W32(v155 + 8, I32(v155 + 8) + 1);
        L_9B794:;
        W32(v155 + 8, I32(v155 + 8) + ((MulHi(v157, 0x10624DD3) >> 6) - v184));
        goto L_9B3BC;
        L_9B804:;
        v188 = I32(obj + 924);
        if (v188 == 1)
        {
            v190 = I32(obj + 11784);
            v189 = 19;
            goto L_9B820;
        }
        v189 = 0;
        v190 = 0;
        if (v188 == 5)
        {
            v280 = random_other_seat(I32(obj + 15584));
            v189 = 20;
            v190 = v280;
        }
        L_9B820:;
        v191 = chatter_start(obj + 932, obj + 15400, v190, v189, 8104);
        W32(obj + 700, v191);
        goto L_99AD8;
        L_9B8EC:;
        v196 = v196 + 1;
        n16 = n16 - 1;
        if (n16 == 0)
        {
            if (U8(obj + 1331) != v195) goto L_9C3D0;
            goto L_9C3C8;
        }
        L_9B8F4:;
        v197 = v196 * 4;
        if (U8(obj + v197 + 1255) != v195) goto L_9B8EC;
        W32(v197 + obj + 792, 0);
        goto L_9B8EC;
        L_9B920:;
        v198 = I32(obj + 11780);
        v199 = 0;
        v200 = 1;
        W32(obj + 880, -1);
        W32(obj + 884, 0);
        W32(obj + 868, -1);
        W32(obj + 872, -1);
        W32(obj + 876, -1);
        do
        {
            v201 = v200 + v198;
            v202 = v201 % 4;
            v203 = v202 * 4;
            W32(obj + 740, v202);
            if (I32(obj + v203 + 704) == 1)
            {
                W32(obj + v203 + 868, v199);
                v199 = v199 + 1;
                W32(obj + 884, v199);
            }
            cr1 = Cmp(v200, 3);
            v200 = v200 + 1;
        } while ((cr1 & 2) == 0);
        if (v199 <= 0)
        {
            v290 = kandora_reveal_pending(obj + 932, 1);
            if ((v290 & 0xFF) != 0)
            {
                turn_advance_counters(obj);
            }
            riichi_pending_commit(obj + 932, 1);
            v291 = I32(obj + 8756);
            if (v291 == -1)
            {
                v296 = 1;
                v297 = I32(obj + 11780);
                v298 = -1;
                cr2 = Cmp(v291, -1);
                v299 = -1;
                v300 = -1;
                do
                {
                    v301 = v296 + v297;
                    v302 = v301 % 4;
                    v303 = v302 * 4;
                    W32(obj + 740, v302);
                    v304 = I32(obj + v303 + 704);
                    if (v304 != -1)
                    {
                        if ((cr2 & 2) != 0)
                        {
                            cr2 = Cmp(v302, -1);
                            v298 = v302;
                            v299 = v304;
                            v300 = I32(obj + v303 + 720);
                            goto L_9CB08;
                        }
                        if (v299 == 4)
                        {
                            if (v304 != 3) goto L_9CAE4;
                            goto L_9CB08;
                        }
                        if (v299 == 3)
                        {
                            if (v304 != 4) goto L_9CAE4;
                            cr2 = Cmp(v302, -1);
                            v298 = v302;
                            v299 = 4;
                            v300 = I32(obj + v303 + 720);
                            goto L_9CB08;
                        }
                    L_9CAE4:;
                        if (v304 < v299)
                        {
                            v298 = v302;
                            v299 = v304;
                            cr2 = Cmp(v302, -1);
                            v300 = I32(obj + v303 + 720);
                        }
                    }
                L_9CB08:;
                    cr3 = Cmp(v296, 3);
                    v296 = v296 + 1;
                } while ((cr3 & 2) == 0);
                if ((cr2 & 2) == 0) goto L_9D884;
                W32(obj + 700, 400);
                goto L_9B9C0;
            }
            W32(obj + 8756, -1);
            W32(obj + 700, 180);
            goto L_9B9C0;
        }
        W32(obj + 744, 1);
        W32(obj + 11840, -1);
        W32(obj + 740, -1);
        memcpy(obj + 152, obj + 152, 108);
        W32(obj + 700, 300);
        L_9B9C0:;
        W32(obj + 692, I32(obj + 692) | 1024);
        goto L_99AD8;
        L_9BB70:;
        v208 = U8(obj + 860);
        v209 = I32(obj + 692);
        W32(obj + 900, 2);
        W32(obj + 692, v209 | 1025);
        if (v208 != 0)
        {
            W8(obj + 860, 0);
            W32(obj + 856, 0);
        }
        v210 = rng_next(obj + 932);
        v211 = (int)((uint)MulHiU(v210, -1431655765) >> 2);
        W32(obj + 848, v210 - v211 * 6);
        v212 = rng_next(obj + 932);
        v213 = I32(obj + 848);
        v214 = I32(obj + 8156);
        W32(obj + 8188, v214);
        v215 = (int)((uint)MulHiU(v212, -1431655765) >> 2);
        v216 = v212 - v215 * 6;
        v217 = v216 + v213 + 2;
        W32(obj + 852, v216);
        W32(obj + 8192, v217);
        if (v217 <= 1)
        {
            v214 = I32(obj + 8188);
            v217 = I32(obj + 8192);
            goto L_9BC4C;
        }
        v218 = 1;
        v219 = v217 - 1;
        do
        {
            v214 = v214 + 1;
            W32(obj + 8188, v214);
            if (v214 > 3)
            {
                v214 = 0;
                W32(obj + 8188, 0);
            }
            v218 = v218 + 1;
        } while (v219 >= v218);
        L_9BC4C:;
        v220 = v217 * 2;
        W32(obj + 700, 9300);
        W32(obj + 856, 0);
        W8(obj + 860, 1);
        W32(obj + 8180, v214);
        W32(obj + 8184, v220);
        W32(obj + 8192, v220);
        goto L_99AD8;
        L_9C020:;
        v235 = I32(obj + 11780);
        if (v235 != 0) goto L_9C47C;
        if (I32(obj + 7972) == 2)
        {
            v305 = 0;
            n22 = 13;
            goto L_9CB70;
        }
        v236 = 0;
        if (I32(obj + 780) == 1)
        {
            v315 = 0;
            n23 = 14;
            do
            {
                v316 = v315 + obj;
                v315 = v315 + 4;
                W32(v316 + 792, 0);
                n23 = n23 - 1;
            } while (n23 != 0);
            v236 = 0;
            if (I32(obj + 180) != 0)
            {
                v317 = obj + 184;
                v318 = 1;
                do
                {
                    v319 = I32(v317);
                    if (v319 != 255)
                    {
                        v320 = 0;
                        n24 = 13;
                        goto L_9CE10;
                    L_9CE08:;
                        v320 = v320 + 1;
                        n24 = n24 - 1;
                        if (n24 == 0) goto L_9CE3C;
                    L_9CE10:;
                        v321 = v320 * 4;
                        if (v319 != U8(obj + v321 + 1255)) goto L_9CE08;
                        W32(obj + v321 + 792, 1);
                        goto L_9CE08;
                    L_9CE3C:;
                        if (v319 == U8(obj + 1331))
                        {
                            W32(obj + 844, 1);
                        }
                    }
                    cr4 = Cmp(v318, 3);
                    v317 = v317 + 4;
                    v318 = v318 + 1;
                } while ((cr4 & 2) == 0);
                v236 = 2;
            }
            if (I32(obj + 196) == 0) goto L_9C048;
            v322 = obj + 200;
            v323 = 1;
            do
            {
                v324 = I32(v322);
                if (v324 != 255)
                {
                    v325 = 0;
                    n25 = 13;
                    goto L_9CEA4;
                L_9CE9C:;
                    v325 = v325 + 1;
                    n25 = n25 - 1;
                    if (n25 == 0) goto L_9CED0;
                L_9CEA4:;
                    v326 = v325 * 4;
                    if (v324 != U8(obj + v326 + 1255)) goto L_9CE9C;
                    W32(obj + v326 + 792, 1);
                    goto L_9CE9C;
                L_9CED0:;
                    if (v324 == U8(obj + 1331))
                    {
                        W32(obj + 844, 1);
                    }
                }
                cr5 = Cmp(v323, 4);
                v322 = v322 + 4;
                v323 = v323 + 1;
            } while ((cr5 & 2) == 0);
            v236 = v236 | 32;
        }
        L_9C048:;
        W32(obj + 784, v236);
        W32(obj + 700, 186);
        L_9C054:;
        W32(obj + 692, I32(obj + 692) | 0x1C0000);
        goto L_99AD8;
        L_9C068:;
        v237 = chatter_step(obj + 15836, obj + 932);
        if (v237 == 0)
        {
            draw_action_menu(obj + 15836, 2);
            goto L_9C0A4;
        }
        W32(obj + 700, v237);
        draw_action_menu(obj + 15836, 2);
        L_9C0A4:;
        W32(obj + 692, I32(obj + 692) | 2560);
        goto L_99AD8;
        L_9C248:;
        v251 = I32(obj + 11780);
        W32(obj + v251 * 48 + 8004, 1);
        L_9C26C:;
        if (I32(obj + 12948) != 0)
        {
            if (I32(obj + 8176) > 4) goto L_9C2B4;
            goto L_9C284;
        }
        if (I32(obj + 8176) > 2) goto L_9C2B4;
        L_9C284:;
        if (I32(obj + 12840) == 0)
        {
            v252 = I32(obj + 11780);
            W32(obj + v252 * 48 + 7980, 1);
        }
        L_9C2B4:;
        v253 = I32(obj + 11780);
        W32(obj + v253 * 48 + 7972, 2);
        v254 = I32(obj + 11780);
        W32(obj + v254 * 48 + 7976, 2);
        riichi_pending_set(obj + 932, I32(obj + 11780), 1);
        v255 = I32(obj + 11780);
        W32(obj + 924, 0);
        W32(obj + 700, 1100);
        W32(obj + 916, -1);
        W32(obj + 904, -1);
        W32(obj + 908, -1);
        W32(obj + 912, -1);
        W32(obj + 920, 185);
        W32(obj + v255 * 4 + 904, 1);
        goto L_99AD8;
        L_9C3A0:;
        if (v258 != 255)
        {
            if (U8(obj + 1331) == v258)
            {
                W32(obj + 844, 0);
            }
        }
        if (v259 == 255) goto L_9C3D0;
        if (U8(obj + 1331) != v259) goto L_9C3D0;
        L_9C3C8:;
        W32(obj + 844, 0);
        L_9C3D0:;
        if (I32(obj + 12976) == 1)
        {
            v261 = ui_update_hand_playable(obj, 0, 4, 0);
            if ((v261 & 0xFF) == 0) goto L_9C3DC;
            ui_update_hand_playable(obj, 0, 4, 1);
            v260 = 4;
            goto L_9C3E0;
        }
        L_9C3DC:;
        v260 = 4;
        L_9C3E0:;
        W32(obj + 784, v260);
        W32(obj + 700, 186);
        L_9C3EC:;
        W32(obj + 692, 0x1C0000);
        W32(obj + 900, 1);
        goto L_99AD8;
        L_9C47C:;
        if (I32(obj + 780) != 1) goto L_9C054;
        v264 = I32(obj + 11844);
        W32(obj + 784, 2);
        n18 = 13;
        v265 = 0;
        W32(obj + 700, 186);
        v266 = v235 * 400 + obj + 1252;
        do
        {
            if (U8(v266 + 3) == (v264 & 0xFF))
            {
                W32(obj + 788, v265);
                goto L_9C4D4;
            }
            v265 = v265 + 1;
            v266 = v266 + 4;
            n18 = n18 - 1;
        } while (n18 != 0);
        L_9C4D4:;
        if ((v264 & 0xFF) == U8(obj + v235 * 400 + 1331))
        {
            W32(obj + 788, 13);
        }
        turn_apply_own_action(obj);
        goto L_9C054;
        L_9C55C:;
        v268 = ai_choose_discard((long)(uint)(obj + 26320), (long)(uint)(obj + 932), v192);
        v269 = I32(obj + 11780);
        W32(obj + 12836, v268);
        if (I32(obj + v269 * 20 + 15448) == 0)
        {
            if (I32(obj + 15576) == 0)
            {
                v270 = 0;
                n19 = 5;
                do
                {
                    v271 = I32(v270 + obj + 7652);
                    if (v271 != 255)
                    {
                        if (I32(obj + (v269 * 100 + v268) * 4 + 1252) == v271)
                        {
                            W32(obj + 15576, 1);
                            goto L_9C600;
                        }
                    }
                    v270 = v270 + 4;
                    n19 = n19 - 1;
                } while (n19 != 0);
            }
        }
        L_9C600:;
        reaction_flags_record(obj + 932, v269, I32(obj + (v269 * 100 + I32(obj + 12836)) * 4 + 1252), 3);
        v272 = I32(obj + 8176);
        W32(obj + 756, -1);
        if (v272 == 1) goto L_9D014;
        if (v272 <= 69)
        {
            v329 = I32(obj + 15572);
            if ((uint)v329 > 10U) goto L_9D0A0;
            switch (v329)
            {
                case 0: case 1: case 6: case 7: case 8: case 9:
                    goto L_9D0A0;
                case 2:
                    v334 = obj + 15400;
                    v335 = 6;
                    goto L_9D0EC;
                case 3:
                    v334 = obj + 15400;
                    v335 = 7;
                    goto L_9D0EC;
                case 4:
                    v334 = obj + 15400;
                    v335 = 8;
                    goto L_9D0EC;
                case 5:
                    v337 = I32(obj + 15576);
                    if (v337 != 3) goto L_9D0A4;
                    v334 = obj + 15400;
                    reaction_flags_reset(v334);
                    v335 = 13;
                    goto L_9D0EC;
                case 10:
                    goto L_9D0E4;
            }
            Leave(272); return;
        }
        v273 = I32(obj + 11780);
        v274 = chatter_start(obj + 932, obj + 15400, v273, ~(Abs(I32(obj + v273 * 48 + 7972)) - 1 >> 31) & 11, 255);
        W32(obj + 700, v274);
        goto L_9C3EC;
        L_9C750:;
        W32(obj + 788, v73);
        goto L_9A940;
        L_9C784:;
        W32(sp + 116, 255);
        W32(sp + 112, 255);
        if (v195 <= 12287)
        {
            if (v195 <= 8191)
            {
                v368 = I32(obj + 13084);
                v369 = v195 - 4097;
                W32(sp + 112, v369);
                if (v368 != 0) goto L_9C7E0;
                v370 = v369 / 9;
                if (v369 - v370 * 9 > 5) goto L_9C7E0;
                W32(sp + 116, v195 - 4094);
                goto L_9C7E0;
            }
            W32(sp + 112, v195 - 8192);
            goto L_9C7E0;
        }
        v275 = I32(obj + 13084);
        v276 = v195 - 12287;
        W32(sp + 112, v276);
        if (v275 == 0)
        {
            v277 = v276 / 9;
            if (v276 - v277 * 9 > 2)
            {
                W32(sp + 116, v195 - 12290);
            }
        }
        L_9C7E0:;
        v278 = obj + 792;
        v279 = 0;
        n20 = 13;
        goto L_9C828;
        L_9C7F4:;
        v259 = I32(sp + 116);
        if (v259 != 255)
        {
            if (U8(obj + v279 * 4 + 1255) == v259)
            {
                W32(v278, 0);
            }
        }
        v279 = v279 + 1;
        v278 = v278 + 4;
        n20 = n20 - 1;
        if (n20 == 0) goto L_9C3A0;
        L_9C828:;
        v258 = I32(sp + 112);
        if (v258 == 255) goto L_9C7F4;
        if (U8(obj + v279 * 4 + 1255) != v258) goto L_9C7F4;
        W32(v278, 0);
        goto L_9C7F4;
        L_9C884:;
        v281 = obj + 932;
        L_9C888:;
        v282 = random_other_seat(I32(obj + 15564));
        v283 = I32(obj + 15580);
        if (v283 == 1)
        {
            v285 = 9;
            goto L_9C8C8;
        }
        if (v283 == 2)
        {
            v285 = 10;
            goto L_9C8C8;
        }
        v284 = I32(obj + 15576);
        if (v284 == 2)
        {
            v347 = chatter_start(v281, obj + 15400, I32(obj + 11780), 16, 8000);
            W32(obj + 700, v347);
            goto L_9C8EC;
        }
        v285 = 0;
        if (v284 == 3)
        {
            v346 = chatter_start(v281, obj + 15400, I32(obj + 11780), 13, 8000);
            W32(obj + 700, v346);
            goto L_9C8EC;
        }
        L_9C8C8:;
        v286 = chatter_start(v281, obj + 15400, v282, v285, 100);
        W32(obj + 700, v286);
        L_9C8EC:;
        W32(obj + 692, I32(obj + 692) | 2048);
        goto L_99AD8;
        L_9C9D4:;
        W32(v293 + 792, 1);
        L_9C9D8:;
        v292 = v292 + 4;
        n21 = n21 - 1;
        if (n21 == 0)
        {
            v295 = I32(obj + U8(obj + 1331) * 4 + 7828);
            if (v295 == 0)
            {
                v260 = 1;
                W32(obj + 844, v295);
                goto L_9C3E0;
            }
            v260 = 1;
            W32(obj + 844, 1);
            goto L_9C3E0;
        }
        L_9C9E0:;
        v293 = v292 + obj;
        v294 = I32(obj + U8(v293 + 1255) * 4 + 7828);
        if (v294 != 0) goto L_9C9D4;
        W32(v293 + 792, v294);
        goto L_9C9D8;
        L_9CB64:;
        W32(v306 + 792, 1);
        L_9CB68:;
        v305 = v305 + 4;
        n22 = n22 - 1;
        if (n22 == 0)
        {
            v308 = I32(obj + U8(obj + 1331) * 4 + 7828);
            if (v308 == 0)
            {
                v236 = 1;
                W32(obj + 844, v308);
                goto L_9C048;
            }
            v236 = 1;
            W32(obj + 844, 1);
            goto L_9C048;
        }
        L_9CB70:;
        v306 = v305 + obj;
        v307 = I32(obj + U8(v306 + 1255) * 4 + 7828);
        if (v307 != 0) goto L_9CB64;
        W32(v306 + 792, v307);
        goto L_9CB68;
        L_9CC38:;
        v309 = I32(obj + 11780);
        W32(obj + 700, 185);
        W32(obj + 780, 0);
        v310 = own_turn_options(obj + 932, v309, obj + 152, obj + 764);
        if (v310 != 1) goto L_99C64;
        v311 = I32(obj + 244);
        W32(obj + 11792, 0);
        W32(obj + 11844, 255);
        if (v311 != 0)
        {
            W32(obj + 11796, 0);
            W32(obj + 11792, 1);
        }
        if (I32(obj + 252) != 0)
        {
            v312 = I32(obj + 11792);
            W32(obj + 11792, v312 + 1);
            W32(obj + v312 * 4 + 11796, 5);
        }
        if (I32(obj + 180) == 0)
        {
            if (I32(obj + 196) == 0) goto L_9CD24;
        }
        if (I32(obj + 760) <= 3)
        {
            v313 = I32(obj + 11792);
            W32(obj + 11792, v313 + 1);
            W32(obj + v313 * 4 + 11796, 6);
        }
        L_9CD24:;
        if (I32(obj + 256) != 0)
        {
            v314 = I32(obj + 11792);
            W32(obj + 11792, v314 + 1);
            W32(obj + v314 * 4 + 11796, 9);
        }
        if (I32(obj + 11780) != 0)
        {
            v348 = ai_own_turn(obj + 26320, obj + 932, obj + 152);
            if (v348 != 1) goto L_99C64;
            W32(obj + 700, 192);
            goto L_99AD8;
        }
        W32(obj + 784, 128);
        W32(obj + 700, 181);
        goto L_99AD8;
        L_9D014:;
        v330 = I32(obj + 11780);
        v331 = I32(obj + v330 * 400 + 1324);
        if (v331 > 0x9C3F)
        {
            v341 = chatter_start(obj + 932, obj + 15400, v330, 1, 255);
            W32(obj + 700, v341);
            goto L_9C3EC;
        }
        if (v331 <= 15000)
        {
            v340 = chatter_start(obj + 932, obj + 15400, v330, 2, 255);
            W32(obj + 700, v340);
            goto L_9C3EC;
        }
        if (I32(obj + 8744) > 3) goto L_9D19C;
        v332 = dealer_seat(obj + 932);
        v333 = I32(obj + 11780);
        if (v333 == v332)
        {
            v339 = chatter_start(obj + 932, obj + 15400, v333, 3, 255);
            W32(obj + 700, v339);
            goto L_9C3EC;
        }
        if (I32(obj + 8744) > 3) goto L_9D19C;
        L_9D074:;
        v334 = obj + 15400;
        v335 = 0;
        L_9D07C:;
        v336 = chatter_start(obj + 932, v334, v333, v335, 255);
        W32(obj + 700, v336);
        goto L_9C3EC;
        L_9D0A0:;
        v337 = I32(obj + 15576);
        L_9D0A4:;
        if (v337 == 1)
        {
            v338 = I32(obj + 15588);
            if (v338 != 0)
            {
                v333 = I32(obj + 11780);
                goto L_9D074;
            }
            v334 = obj + 15400;
            v333 = I32(obj + 11780);
            v335 = 14;
            W32(obj + 15576, v338);
            goto L_9D07C;
        }
        if (v337 == 3)
        {
            v334 = obj + 15400;
            v333 = I32(obj + 11780);
            v335 = 13;
            goto L_9D07C;
        }
        v334 = obj + 15400;
        v335 = 0;
        if (I32(obj + 15588) != 0) goto L_9D0EC;
        v335 = 21;
        v333 = I32(obj + 11780);
        goto L_9D07C;
        L_9D0E4:;
        v334 = obj + 15400;
        v335 = 12;
        L_9D0EC:;
        v333 = I32(obj + 11780);
        goto L_9D07C;
        L_9D19C:;
        v342 = dealer_seat(obj + 932);
        v333 = I32(obj + 11780);
        if (v333 != v342) goto L_9D074;
        v343 = chatter_start(obj + 932, obj + 15400, v333, 4, 255);
        W32(obj + 700, v343);
        goto L_9C3EC;
        L_9D1E4:;
        v344 = -15;
        v345 = 20;
        L_9D1EC:;
        W32(sp + 112, v345);
        W32(sp + 116, 10);
        W32(sp + 124, v344);
        W32(sp + 120, v344);
        goto L_9B4D0;
        L_9D3D0:;
        if (I32(sp + 140) == v181)
        {
            W32(sp + 124, -15);
            W32(sp + 112, 45);
            W32(sp + 116, -15);
            W32(sp + 120, -15);
            goto L_9B4D0;
        }
        W32(sp + 112, 50);
        W32(sp + 120, 0);
        W32(sp + 124, -50);
        W32(sp + 116, 0);
        goto L_9B4D0;
        L_9D450:;
        if (I32(sp + 140) == v180) goto L_9D5C4;
        W32(sp + 120, 15);
        W32(sp + 124, -45);
        W32(sp + 112, 15);
        W32(sp + 116, 15);
        goto L_9B4D0;
        L_9D478:;
        if (I32(obj + 1332) != 255) goto L_9A128;
        if (I32(obj + 1732) != 255) goto L_9A128;
        if (I32(obj + 2132) != 255) goto L_9A128;
        if (I32(obj + 2532) != 255) goto L_9A128;
        hand_count_kinds(v30, v34, 1);
        v354 = I32(obj + 7692);
        v355 = I32(obj + 7724);
        v356 = v354 >> 31;
        v357 = v356 - (v356 ^ v354) < 0 ? 1 : 0;
        if (v355 != 0)
        {
            v354 = v354 + v355;
            v357 = v357 + 1;
        }
        v358 = I32(obj + 7728);
        if (v358 != 0)
        {
            v354 = v354 + v358;
            v357 = v357 + 1;
        }
        v359 = I32(obj + 7760);
        if (v359 != 0)
        {
            v354 = v354 + v359;
            v357 = v357 + 1;
        }
        v360 = I32(obj + 7764);
        if (v360 != 0)
        {
            v354 = v354 + v360;
            v357 = v357 + 1;
        }
        v361 = I32(obj + 7796);
        if (v361 != 0)
        {
            v354 = v354 + v361;
            v357 = v357 + 1;
        }
        v362 = 0;
        n26 = 7;
        do
        {
            v363 = I32(v362 + obj + 7800);
            if (v363 != 0)
            {
                v354 = v354 + v363;
                v357 = v357 + 1;
            }
            v362 = v362 + 4;
            n26 = n26 - 1;
        } while (n26 != 0);
        v364 = I32(obj + 13072);
        if (v364 == 1)
        {
            if (v357 <= 8) goto L_9D578;
            if (v354 <= 8) goto L_9D578;
            v34 = I32(obj + 11780);
            W32(obj + 256, v364);
            goto L_9A128;
        }
        if (v364 == 2)
        {
            if (v357 <= 7) goto L_9D578;
            if (v354 <= 8) goto L_9D578;
            v34 = I32(obj + 11780);
            W32(obj + 256, 1);
            goto L_9A128;
        }
        L_9D578:;
        v34 = I32(obj + 11780);
        goto L_9A128;
        L_9D5C4:;
        W32(sp + 124, 0);
        W32(sp + 112, 0);
        W32(sp + 116, 0);
        W32(sp + 120, 0);
        goto L_9B4D0;
        L_9D884:;
        W32(obj + 740, v298);
        W32(obj + 744, v299);
        W32(obj + 11840, v300);
        memcpy(obj + 152, v298 * 108 + obj + 260, 108);
        if (I32(obj + 744) == 3)
        {
            if (I32(obj + 740) != 0) goto L_9D8C0;
            W32(obj + 700, 263);
            goto L_9B9C0;
        }
        L_9D8C0:;
        W32(obj + 700, 300);
        goto L_9B9C0;
    }

    public static void scene25_update(int obj)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0;
        v1 = obj + 25300;
        v2 = scene25_fade_plate(obj + 15836, v1, 2, I32(v1 + 4));
        v3 = v2 & 0xFFFF;
        if (v3 != 2)
        {
            if (v3 == 3)
            {
                scene_transition(obj, 0, 0, 25, 60, 0, 0, 0, 0);
                return;
            }
            if (v3 == 1)
            {
                mj_set_mode(obj, 2, 0);
                return;
            }
            v4 = v2 >> 16;
            if (v3 > 4095)
            {
                scene_transition(obj, 0, 0, 25, v4 & 0xFF, 0, v2 & 0xEFFF, 0, v4 >> 8 & 0xFF);
                return;
            }
            return;
        }
        mj_set_mode(obj, 0, 0);
    }

    public static void scene9_update(int obj)
    {
        int v1 = 0;
        v1 = scene9_all_clear(obj + 15836, obj + 23828, 2);
        if (v1 != 11)
        {
            return;
        }
        ui_set_phase(obj + 15836, 4);
        mj_set_mode(obj, 5, 0);
        scene_queue_transition(obj + 104, 1, 0, 1, 0, 9, 0, 0, 25, 20, 0x141000);
    }

    public static void scene8_update(int obj)
    {
        int v1 = 0;
        v1 = scene8_clear_hint(obj + 15836, obj + 932, obj + 23736, 2);
        if (v1 != 11)
        {
            return;
        }
        ui_set_phase(obj + 15836, 4);
        mj_set_mode(obj, 5, 0);
        scene_queue_transition(obj + 104, 1, 0, 1, 0, 8, 0, 0, 25, 20, 0x141000);
    }

    public static void scene7_update(int obj)
    {
        int v1 = 0;
        v1 = scene7_stage_result(obj + 15836, obj + 932, obj + 23644, 2);
        if (v1 != 11)
        {
            return;
        }
        mj_set_mode(obj, 1, 0);
        scene_transition(obj, 1, 0, 7, 0, 0, 25, 20, 0x141000);
    }

    public static void scene5_update(int obj)
    {
        int v1 = 0;
        v1 = scene5_save_stub(obj + 15836, obj + 23460, 2);
        if (v1 != 30)
        {
            if (v1 == 31)
            {
                mj_set_mode(obj, 5, 0);
                scene_queue_transition(obj + 104, 1, 0, 1, 0, 5, 0, 0, 25, 10, 0x141000);
                return;
            }
            return;
        }
        save_update_progress(obj, 256);
        scene_transition(obj, 1, 0, 5, 0, 0, 25, 10, 0xA1006);
    }

    public static void scene2_update(int obj)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0;
        v1 = obj + 23184;
        v2 = scene2_save_stub(obj + 15836, v1, 2, I32(v1 + 4));
        v3 = v2 - 22;
        if ((uint)v3 <= 14U)
        {
            switch (v3)
            {
                case 0: case 2: case 13:
                    goto L_9DEE8;
                case 1: case 3:
                    scene_transition(obj, 0, 0, 2, 5, 0, 0, 0, 0);
                    return;
                case 4:
                    mj_set_mode(obj, 5, 0);
                    v10 = I32(obj + 932);
                    if (v10 == 1)
                    {
                        v12 = I32(obj + 15828);
                        if (v12 == 1)
                        {
                            v4 = obj + 104;
                            v5 = 0xA1005;
                            goto L_9DF08;
                        }
                        if (v12 <= 1)
                        {
                            if (v12 != 0) goto L_9DF3C;
                            v4 = obj + 104;
                            v5 = 0xA1007;
                            goto L_9DF08;
                        }
                        if (v12 == 2)
                        {
                            v4 = obj + 104;
                            v5 = 0xA1008;
                            goto L_9DF08;
                        }
                        if (v12 != 3) goto L_9DF3C;
                        v4 = obj + 104;
                        v5 = 0xA1009;
                        goto L_9DF08;
                    }
                    if (v10 != 2) goto L_9DF3C;
                    goto L_9DEF8;
                case 5:
                    v9 = I32(obj + 932);
                    if (v9 == 1)
                    {
                        v11 = I32(obj + 15828);
                        if (v11 == 1)
                        {
                            v7 = obj;
                            v8 = 0xA1005;
                            goto L_9DFAC;
                        }
                        if (v11 <= 1)
                        {
                            if (v11 != 0) goto L_9DF3C;
                            v7 = obj;
                            v8 = 0xA1007;
                            goto L_9DFAC;
                        }
                        if (v11 == 2)
                        {
                            v7 = obj;
                            v8 = 0xA1008;
                            goto L_9DFAC;
                        }
                        if (v11 != 3) goto L_9DF3C;
                        v7 = obj;
                        v8 = 0xA1009;
                        goto L_9DFAC;
                    }
                    if (v9 != 2) goto L_9DF3C;
                    v6 = 1310720;
                    v7 = obj;
                    goto L_9DFA8;
                case 6: case 7: case 8: case 9: case 10: case 11: case 12:
                    goto L_9DF3C;
                case 14:
                    goto L_9DFA0;
            }
            return;
        L_9DEE8:;
            mj_set_mode(obj, 5, 0);
        L_9DEF8:;
            v4 = obj + 104;
            v5 = 0x141000;
        L_9DF08:;
            scene_queue_transition(v4, 1, 0, 1, 0, 2, 0, 0, 25, 10, v5);
        }
        L_9DF3C:;
        return;
        L_9DFA0:;
        v6 = 1310720;
        v7 = obj;
        L_9DFA8:;
        v8 = v6 | 4096;
        L_9DFAC:;
        scene_transition(v7, 1, 0, 2, 0, 0, 25, 10, v8);
        goto L_9DF3C;
    }

    public static void scene12_update(int obj)
    {
        int v1 = 0;
        v1 = scene12_char_select(obj + 15836, obj + 932, obj + 24104, 2);
        if (v1 != 12)
        {
            if (v1 == 21)
            {
                match_init(obj + 932);
                seats_shuffle(obj + 932);
                scene_transition(obj, 1, 0, 12, 0, 0, 25, 10, 2);
                return;
            }
            return;
        }
        scene_transition(obj, 0, 0, 12, 5, 0, 13, 0, 0);
    }

    public static void scene6_update(int obj)
    {
        int v1 = 0;
        v1 = scene6_trial_select(obj + 15836, obj + 932, obj + 23552, 2);
        if (v1 != 11)
        {
            if (v1 == 12)
            {
                scene_transition(obj, 0, 0, 6, 5, 0, 0, 0, 0);
                return;
            }
            return;
        }
        rules_trial_preset(obj + 932, I32(obj + 15816));
        match_init(obj + 932);
        seats_shuffle(obj + 932);
        rank_seats(obj + 15836, obj + 932);
        scene_transition(obj, 0, 0, 6, 10, 0, 14, 0, 0);
    }

    public static void scene0_update(int obj)
    {
        int v1 = 0, v2 = 0;
        v1 = scene0_title(obj + 15836, obj + 932, obj + 23000, 2);
        if (v1 != 15)
        {
            if (v1 > 15)
            {
                if (v1 == 16)
                {
                    W32(obj + 932, 2);
                    scene_transition(obj, 0, 0, 0, 5, 0, 13, 0, 0);
                    return;
                }
                if (v1 != 18) goto L_9E44C;
                scene_transition(obj, 0, 0, 0, 5, 0, 1, 0, 0);
            }
            else
            {
                if (v1 == 13)
                {
                    bgm_stop(obj + 15836, 30);
                    scene_transition(obj, 1, 0, 0, 0, 0, 25, 30, 1);
                    return;
                }
            }
        L_9E44C:;
            return;
        }
        W32(obj + 932, 1);
        W32(obj + 936, 0);
        v2 = trial_best_stage(obj + 932);
        if (v2 != 0)
        {
            scene_transition(obj, 0, 0, 0, 5, 0, 4, 0, 0);
            return;
        }
        W32(obj + 15812, v2);
        scene_transition(obj, 0, 0, 0, 10, 0, 6, 0, 0);
    }

    public static void mj_main(int obj)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0;
        int v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0, v27 = 0, v28 = 0;
        int v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0, v40 = 0, v41 = 0, v42 = 0;
        int v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0;
        v1 = I32(obj + 68);
        bgm_update(v1 + 15836, v1 + 932);
        v2 = I32(v1);
        if (v2 != 100)
        {
            if (v2 > 100)
            {
                if (v2 == 130)
                {
                    W32(v1 + 692, 128);
                    W32(v1, 10);
                    return;
                }
                if (v2 <= 130)
                {
                    if (v2 == 110)
                    {
                        sprites_hide_all(v1 + 15836);
                        W32(v1, 120);
                        goto L_9EBF4;
                    }
                    if (v2 != 120) goto L_9EBF4;
                    texset_sprites_free(v1 + 15836, 4);
                    texset_free(v1 + 15836, 4, 0);
                    mj_unload_noop();
                    loadlist_free();
                    ai_weights_free();
                    W32(v1, 130);
                    goto L_9EBF4;
                }
                if (v2 == 300)
                {
                    W32(v1, 320);
                    goto L_9EBF4;
                }
                if (v2 == 320)
                {
                    mj_set_mode(v1, I32(v1 + 104), I32(v1 + 108));
                    scene_transition(v1, I32(v1 + 112), I32(v1 + 116), I32(v1 + 120), I32(v1 + 124), I32(v1 + 128), I32(v1 + 132), I32(v1 + 136), I32(v1 + 140));
                    goto L_9EBF4;
                }
                if (v2 != 200) goto L_9EBF4;
                mj_set_mode(v1, 1, 0);
                scene_transition(v1, 1, 1, -1, 0, 0, 0, 60, 0);
                goto L_9EBF4;
            }
            if (v2 == 10)
            {
                W32(v1, 11);
                vol_set(47, I32(0x326624));
                vol_set(48, I32(0x326628));
                vol_set(49, I32(0x32662C));
                vol_set(50, I32(3302960));
                snd_apply_volumes();
                mj_exit_to_title();
                return;
            }
            if (v2 <= 10) goto L_9EC34;
            if (v2 == 70)
            {
                loading_spinner();
                v30 = load_queue_step(v1 + 15836);
                if (v30 != 2) goto L_9EBF4;
                load_finish(v1 + 15836);
                sprites_hide_all(v1 + 15836);
                sprites_reset_colour(v1 + 15836);
                W32(v1, 90);
                goto L_9EBF4;
            }
            if (v2 != 90) goto L_9EBF4;
            v3 = I32(0x326610);
            W8(v1 + 15764, v3);
            v4 = I32(0x326614);
            W8(v1 + 15765, v4);
            v5 = I32(0x326618);
            W8(v1 + 15766, v5);
            v6 = I32(3302940);
            W8(v1 + 15767, v6);
            v7 = I32(0x326620);
            W8(v1 + 15712, v3);
            W8(v1 + 15713, v4);
            W8(v1 + 15714, v5);
            W8(v1 + 15715, v6);
            W8(v1 + 15716, v7);
            W8(v1 + 15768, v7);
            free_rules_load(v1 + 932);
            config_apply_all(v1 + 932);
            ui_set_phase(v1 + 15836, 1);
            mj_set_mode(v1, 1, 0);
            scene_transition(v1, 1, 1, -1, 0, 1, 25, 1, 3);
            goto L_9EBF4;
        }
        if (I32(v1 + 12) == 0) goto L_9EAFC;
        v8 = I32(v1 + 8);
        v9 = v1 + 24;
        v10 = v1 + 64;
        if (v8 == 0) goto L_9EFC8;
        v11 = v9;
        if (v8 == 1) goto L_9F408;
        L_9E7B4:;
        if (I32(v11 + 8) == 0)
        {
            v12 = I32(v10 + 8);
            if (v12 == 0)
            {
                v13 = I32(v10 + 36);
                if (v13 != 0)
                {
                    W32(v13, 1);
                }
                v14 = I32(v11 + 36);
                if (v14 != 0)
                {
                    W32(v14, v12);
                }
                sprites_show_group(v1 + 15836, 1, 0);
                sprites_hide_n(v1 + 17776, 11);
                sprites_hide_n(v1 + 17820, 11);
                sprites_hide_n(v1 + 16724, 56);
                sprites_hide_n(v1 + 16980, 56);
                sprites_hide_n(v1 + 18372, 1);
                sprites_hide_n(v1 + 18376, 1);
                sprites_hide_n(v1 + 18388, 1);
                sprites_hide_n(v1 + 18392, 1);
                sprites_hide_n(v1 + 17976, 6);
                sprites_hide_n(v1 + 18004, 6);
                sprites_hide_n(v1 + 18032, 6);
                sprites_hide_n(v1 + 18060, 6);
                sprites_hide_n(v1 + 18088, 6);
                sprites_hide_n(v1 + 18116, 6);
                sprites_hide_n(v1 + 18144, 6);
                sprites_hide_n(v1 + 18172, 6);
                sprites_hide_n(v1 + 18768, 6);
                sprites_hide_n(v1 + 17296, 5);
                sprites_hide_n(v1 + 17316, 5);
                sprites_hide_n(v1 + 17384, 49);
                sprites_hide_n(v1 + 17580, 49);
                sprites_hide_n(v1 + 17864, 11);
                sprites_hide_n(v1 + 17908, 11);
                sprites_reset_colour(v1 + 15836);
                if ((uint)I32(v11 + 12) <= 26U)
                {
                    v15 = I32(v11 + 36);
                    W32(v15 + 60, 463);
                    W32(v15 + 72, 606);
                    W32(v15 + 64, 253);
                    W32(v15 + 68, 602);
                    W32(v15 + 76, 3);
                    W32(v15 + 80, 337);
                    W32(v15 + 84, 403);
                    W32(v15 + 88, 485);
                }
                if ((uint)I32(v10 + 12) <= 26U)
                {
                    v16 = I32(v10 + 36);
                    W32(v16 + 60, 452);
                    W32(v16 + 72, 605);
                    W32(v16 + 64, 189);
                    W32(v16 + 68, 601);
                    W32(v16 + 80, 332);
                    W32(v16 + 84, 354);
                    W32(v16 + 88, 474);
                    W32(v16 + 76, v12);
                }
                v17 = I32(v11 + 28);
                if (v17 != 0)
                {
                    CallPtr(I32(v17), v1, 0, 0, 0);
                }
                v18 = I32(v10 + 20);
                if (v18 != 0)
                {
                    CallPtr(I32(v18), v1, 0, 0, 0);
                }
                v19 = I32(v10 + 24);
                W32(v1 + 12, v12);
                W32(v1 + 148, v19);
                W32(v1 + 20, 1);
            }
        }
        if (I32(v1 + 12) == 1) goto L_9EB34;
        L_9EAFC:;
        if (I32(v1 + 20) == 1)
        {
            W32(v1 + 20, 0);
            goto L_9EB34;
        }
        v20 = I32(v1 + 148);
        if (v20 != 0)
        {
            CallPtr(I32(v20), v1, 0, 0, 0);
        }
        L_9EB34:;
        if (I32(v1 + 23000) == 1)
        {
            scene0_title(v1 + 15836, v1 + 932, v1 + 23000, 5);
            W32(v1 + 23000, 0);
        }
        if (I32(v1 + 23092) == 1)
        {
            scene1_config(v1 + 15836, v1 + 932, v1 + 23092, 5);
            W32(v1 + 23092, 0);
        }
        if (I32(v1 + 23184) == 1)
        {
            scene2_save_stub(v1 + 15836, v1 + 23184, 5, I32(v1 + 23188));
            W32(v1 + 23184, 0);
        }
        if (I32(v1 + 23368) == 1)
        {
            scene4_load_stub(v1 + 15836, v1 + 932, v1 + 23368, 5);
            W32(v1 + 23368, 0);
        }
        if (I32(v1 + 23460) == 1)
        {
            scene5_save_stub(v1 + 15836, v1 + 23460, 5);
            W32(v1 + 23460, 0);
        }
        if (I32(v1 + 23552) == 1)
        {
            scene6_trial_select(v1 + 15836, v1 + 932, v1 + 23552, 5);
            W32(v1 + 23552, 0);
        }
        if (I32(v1 + 23644) == 1)
        {
            scene7_stage_result(v1 + 15836, v1 + 932, v1 + 23644, 5);
            W32(v1 + 23644, 0);
        }
        if (I32(v1 + 23736) == 1)
        {
            scene8_clear_hint(v1 + 15836, v1 + 932, v1 + 23736, 5);
            W32(v1 + 23736, 0);
        }
        if (I32(v1 + 23828) == 1)
        {
            scene9_all_clear(v1 + 15836, v1 + 23828, 5);
            W32(v1 + 23828, 0);
        }
        if (I32(v1 + 23920) == 1)
        {
            scene10_two_choice(v1 + 15836, v1 + 932, v1 + 23920, 5);
            W32(v1 + 23920, 0);
        }
        if (I32(v1 + 24104) == 1)
        {
            scene12_char_select(v1 + 15836, v1 + 932, v1 + 24104, 5);
            W32(v1 + 24104, 0);
        }
        if (I32(v1 + 24196) == 1)
        {
            scene13_rules(v1 + 15836, v1 + 932, v1 + 24196, 5);
            W32(v1 + 24196, 0);
        }
        if (I32(v1 + 24288) == 1)
        {
            scene14_rules_confirm(v1 + 15836, v1 + 932, v1 + 24288, 5);
            W32(v1 + 24288, 0);
        }
        if (I32(v1 + 24380) == 1)
        {
            scene15_lineup(v1 + 15836, v1 + 932, v1 + 24380, 5);
            W32(v1 + 24380, 0);
        }
        if (I32(v1 + 24472) == 1)
        {
            scene16_standings(v1 + 15836, v1 + 932, v1 + 24472, 5);
            W32(v1 + 24472, 0);
        }
        if (I32(v1 + 25300) == 1)
        {
            scene25_fade_plate(v1 + 15836, v1 + 25300, 5, I32(v1 + 25304));
            W32(v1 + 25300, 0);
        }
        L_9EBF4:;
        return;
        L_9EC34:;
        if (v2 == 1)
        {
            W32(v1, 70);
            load_begin(v1 + 15836, 1, 0);
            goto L_9EBF4;
        }
        if (v2 != 2) goto L_9EBF4;
        ingame_main(v1);
        v21 = I32(v1 + 692);
        if ((v21 & 128) == 0)
        {
            if ((v21 & 64) != 0)
            {
                sprites_hide_all(v1 + 15836);
                goto L_9EE34;
            }
            if ((v21 & 4) != 0)
            {
                win_panel_step(v1 + 15836, v1 + 932);
                goto L_9EE34;
            }
            if ((v21 & 32) != 0)
            {
                points_move_step(v1 + 15836, v1 + 932);
                goto L_9EE34;
            }
            if ((v21 & 16) != 0)
            {
                sprites_hide_all_thunk(v1 + 15836);
                goto L_9EE34;
            }
            if ((v21 & 4096) != 0)
            {
                score_table_step(v1 + 15836, v1 + 932, 5);
                goto L_9EE34;
            }
            if ((v21 & 8192) != 0)
            {
                rule_window_step(v1 + 15836, v1 + 932, 5);
                goto L_9EE34;
            }
            if ((v21 & 16384) != 0)
            {
                config_window_step(v1 + 15836, v1 + 932, 5);
                goto L_9EE34;
            }
            if ((v21 & 0x8000) != 0)
            {
                ui_show_black(v1 + 15836);
                goto L_9EE34;
            }
            if ((v21 & 0x10000) != 0)
            {
                draw_black_full(v1 + 15836);
                goto L_9EE34;
            }
            if ((v21 & 0x20000) != 0)
            {
                ui_show_table(v1 + 15836);
            }
            v22 = I32(v1 + 692);
            if ((v22 & 0x40000) != 0)
            {
                draw_discards(v1 + 15836, v1 + 932);
                v22 = I32(v1 + 692);
            }
            if ((v22 & 0x80000) != 0)
            {
                draw_opponent_hands(v1 + 15836, v1 + 932);
                v22 = I32(v1 + 692);
            }
            if ((v22 & 0x100000) != 0)
            {
                draw_player_hand(v1 + 15836, (long)(uint)(v1 + 932), I32(v1 + 788), I32(v1 + 784), v1 + 792);
                v22 = I32(v1 + 692);
            }
            if ((v22 & 2) != 0)
            {
                draw_hand_overlay(v1 + 15836, v1 + 932, v1 + 792, I32(v1 + 788), I32(v1 + 784));
                v22 = I32(v1 + 692);
            }
            if ((v22 & 8) != 0)
            {
                draw_call_banner(v1 + 15836, v1 + 932, v1 + 904, I32(v1 + 924));
                v22 = I32(v1 + 692);
            }
            if ((v22 & 2048) != 0)
            {
                draw_cutin(v1 + 15836, v1 + 932, 980, I32(v1 + 736), I32(v1 + 740));
                v22 = I32(v1 + 692);
            }
            if ((v22 & 512) != 0)
            {
                draw_chatter(v1 + 15836, v1 + 932);
                v22 = I32(v1 + 692);
            }
            if ((v22 & 1024) != 0)
            {
                draw_table_centre(v1 + 15836, v1 + 932);
            }
        }
        L_9EE34:;
        W32(v1 + 692, 0);
        goto L_9EBF4;
        L_9EFC8:;
        v11 = v9;
        v23 = I32(v9 + 8);
        if (v23 == 1) goto L_9F474;
        L_9EFD8:;
        v24 = I32(v10 + 8);
        if (v24 != 1) goto L_9E7B4;
        v25 = I32(v10 + 36);
        W32(v25, v24);
        W32(v10 + 8, 0);
        W32(v25 + 16, 20);
        v26 = I32(v1 + 16);
        if (v26 != 1) goto L_9E7B4;
        v27 = pad_pressed(0);
        v28 = pad_confirm_mask();
        if ((v27 & v28) == 0) goto L_9E7B4;
        v29 = I32(v10 + 36);
        W32(v29, v26);
        W32(v10 + 8, 0);
        W32(v29 + 16, 20);
        goto L_9E7B4;
        L_9F408:;
        v11 = v9;
        v31 = I32(v9 + 8);
        if (v31 == 1)
        {
            v40 = I32(v11 + 36);
            W32(v40, v31);
            W32(v11 + 8, 0);
            W32(v40 + 16, 10);
            v41 = I32(v1 + 16);
            if (v41 != 1) goto L_9F418;
            v42 = pad_pressed(0);
            v43 = pad_confirm_mask();
            if ((v42 & v43) == 0) goto L_9F418;
            v44 = I32(v11 + 36);
            W32(v44, v41);
            W32(v11 + 8, 0);
            W32(v44 + 16, 10);
        }
        L_9F418:;
        v32 = I32(v10 + 8);
        if (v32 != 1) goto L_9E7B4;
        v33 = I32(v10 + 36);
        W32(v33, v32);
        v34 = I32(v10 + 4) - 1;
        W32(v10 + 4, v34);
        if (v34 < 0)
        {
            W32(v10 + 8, 0);
            W32(v10 + 4, 0);
            W32(v33 + 16, 20);
        }
        if (I32(v1 + 16) == 1)
        {
            v48 = pad_pressed(0);
            v49 = pad_confirm_mask();
            if ((v48 & v49) == 0) goto L_9F450;
            v50 = I32(v10 + 36);
            W32(v10 + 8, 0);
            W32(v10 + 4, 0);
            W32(v50 + 16, 20);
        }
        L_9F450:;
        v35 = I32(v10);
        v36 = v35 - I32(v10 + 4);
        W32(I32(v10 + 36) + 12, Div(v36 * 255, v35));
        goto L_9E7B4;
        L_9F474:;
        v37 = I32(v11 + 36);
        W32(v37, v23);
        v38 = I32(v11 + 4) - 1;
        W32(v11 + 4, v38);
        if (v38 < 0)
        {
            W32(v11 + 4, v8);
            W32(v11 + 8, v8);
            W32(v37 + 16, 10);
        }
        if (I32(v1 + 16) == 1)
        {
            v45 = pad_pressed(0);
            v46 = pad_confirm_mask();
            if ((v45 & v46) == 0) goto L_9F49C;
            v47 = I32(v11 + 36);
            W32(v11 + 8, v8);
            W32(v11 + 4, v8);
            W32(v47 + 16, 10);
        }
        L_9F49C:;
        v39 = I32(v11 + 4);
        W32(I32(v11 + 36) + 12, Div(v39 * 255, I32(v11)));
        goto L_9EFD8;
    }

    public static void mj_init(int obj)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, cr1 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0;
        v1 = I32(obj + 68);
        v2 = v1 + 23000;
        memset(v1, 0, 26328);
        v3 = 0;
        rules_defaults(v1 + 932);
        W32(v1 + 900, 0);
        W32(v1, 0);
        W32(v1 + 692, 0);
        do
        {
            v4 = v2;
            v2 = v2 + 92;
            ui_state_clear(v4);
            cr1 = Cmp(v3, 26);
            v3 = v3 + 1;
        } while ((cr1 & 2) == 0);
        loadlist_alloc();
        ai_weights_build();
        v5 = vol_get(47);
        W32(0x326624, v5);
        v6 = vol_get(48);
        W32(0x326628, v6);
        v7 = vol_get(49);
        W32(0x32662C, v7);
        v8 = vol_get(50);
        W32(3302960, v8);
        v9 = cfg_get(69);
        W32(0x326610, v9);
        v10 = cfg_get(70);
        W32(0x326614, v10);
        v11 = cfg_get(71);
        W32(0x326618, v11);
        v12 = cfg_get(72);
        W32(3302940, v12);
        v13 = cfg_get(73);
        W32(0x326620, v13);
    }

    public static void mj_unload_noop()
    {
    }
}
