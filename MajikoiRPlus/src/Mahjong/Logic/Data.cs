using System.Collections.Generic;

namespace MajikoiRPlus.Mahjong;

public static partial class Mj
{
    const int fn_mj_stub_noop_b = 0x286EF0;
    const int fn_mj_update_cb = 0x286F20;
    const int fn_mj_draw_cb = 0x286F28;
    const int fn_mj_init_cb = 0x286F30;
    const int fn_scene0_phase6 = 0x286F70;
    const int fn_scene0_phase4 = 0x286F78;
    const int fn_scene0_begin = 0x286F80;
    const int fn_scene0_init = 0x286F88;
    const int fn_scene1_phase6 = 0x286F90;
    const int fn_scene1_phase4 = 0x286F98;
    const int fn_scene1_begin = 0x286FA0;
    const int fn_scene1_init = 0x286FA8;
    const int fn_scene2_phase6 = 0x286FB0;
    const int fn_scene2_phase4 = 0x286FB8;
    const int fn_scene2_begin = 0x286FC0;
    const int fn_scene2_init = 0x286FC8;
    const int fn_scene4_phase6 = 0x286FD0;
    const int fn_scene4_phase4 = 0x286FD8;
    const int fn_scene4_begin = 0x286FE0;
    const int fn_scene4_init = 0x286FE8;
    const int fn_scene5_phase6 = 0x286FF0;
    const int fn_scene5_phase4 = 0x286FF8;
    const int fn_scene5_begin = 0x287000;
    const int fn_scene5_init = 0x287008;
    const int fn_scene6_phase6 = 0x287010;
    const int fn_scene6_phase4 = 0x287018;
    const int fn_scene6_begin = 0x287020;
    const int fn_scene6_init = 0x287028;
    const int fn_scene7_phase6 = 0x287030;
    const int fn_scene7_phase4 = 0x287038;
    const int fn_scene7_begin = 0x287040;
    const int fn_scene7_init = 0x287048;
    const int fn_scene8_phase6 = 0x287050;
    const int fn_scene8_phase4 = 0x287058;
    const int fn_scene8_begin = 0x287060;
    const int fn_scene8_init = 0x287068;
    const int fn_scene9_phase6 = 0x287070;
    const int fn_scene9_phase4 = 0x287078;
    const int fn_scene9_begin = 0x287080;
    const int fn_scene9_init = 0x287088;
    const int fn_scene12_phase6 = 0x287090;
    const int fn_scene12_phase4 = 0x287098;
    const int fn_scene12_begin = 0x2870A0;
    const int fn_scene12_init = 0x2870A8;
    const int fn_scene13_phase6 = 0x2870B0;
    const int fn_scene13_phase4 = 0x2870B8;
    const int fn_scene13_begin = 0x2870C0;
    const int fn_scene13_init = 0x2870C8;
    const int fn_scene14_phase6 = 0x2870D0;
    const int fn_scene14_phase4 = 0x2870D8;
    const int fn_scene14_begin = 0x2870E0;
    const int fn_scene14_init = 0x2870E8;
    const int fn_scene15_phase6 = 0x2870F0;
    const int fn_scene15_phase4 = 0x2870F8;
    const int fn_scene15_begin = 0x287100;
    const int fn_scene15_init = 0x287108;
    const int fn_scene16_phase6 = 0x287110;
    const int fn_scene16_phase4 = 0x287118;
    const int fn_scene16_begin = 0x287120;
    const int fn_scene16_init = 0x287128;
    const int fn_scene25_phase6 = 0x287130;
    const int fn_scene25_phase4 = 0x287138;
    const int fn_scene25_begin = 0x287140;
    const int fn_scene25_init = 0x287148;
    const int fn_scene16_update = 0x287160;
    const int fn_scene15_update = 0x287168;
    const int fn_scene14_update = 0x287170;
    const int fn_scene13_update = 0x287178;
    const int fn_scene4_update = 0x287180;
    const int fn_scene1_update = 0x287188;
    const int fn_scene25_update = 0x2871D0;
    const int fn_scene9_update = 0x2871D8;
    const int fn_scene8_update = 0x2871E0;
    const int fn_scene7_update = 0x2871E8;
    const int fn_scene5_update = 0x2871F0;
    const int fn_scene2_update = 0x2871F8;
    const int fn_scene12_update = 0x287200;
    const int fn_scene6_update = 0x287208;
    const int fn_scene0_update = 0x287210;
    const int fn_texlist_add_request = 0x287560;
    const int fn_sprite_delete2 = 0x2877A8;
    const int fn_sprite_load_if = 0x287AF8;
    const int fn_texture_release = 0x287BA8;
    const int fn_texture_file_load = 0x287BB8;

    static int CallPtr(int id, int a1, int a2, int a3, int a4)
    {
        switch (id)
        {
            case fn_mj_stub_noop_b: mj_stub_noop_b(); return 0;
            case fn_mj_update_cb: mj_update_cb(a1); return 0;
            case fn_mj_draw_cb: mj_draw_cb(); return 0;
            case fn_mj_init_cb: return mj_init_cb(a1);
            case fn_scene0_phase6: scene0_phase6(a1); return 0;
            case fn_scene0_phase4: scene0_phase4(a1); return 0;
            case fn_scene0_begin: scene0_begin(a1); return 0;
            case fn_scene0_init: scene0_init(a1); return 0;
            case fn_scene1_phase6: scene1_phase6(a1); return 0;
            case fn_scene1_phase4: scene1_phase4(a1); return 0;
            case fn_scene1_begin: scene1_begin(a1); return 0;
            case fn_scene1_init: scene1_init(a1); return 0;
            case fn_scene2_phase6: scene2_phase6(a1); return 0;
            case fn_scene2_phase4: scene2_phase4(a1); return 0;
            case fn_scene2_begin: scene2_begin(a1); return 0;
            case fn_scene2_init: scene2_init(a1); return 0;
            case fn_scene4_phase6: scene4_phase6(a1); return 0;
            case fn_scene4_phase4: scene4_phase4(a1); return 0;
            case fn_scene4_begin: scene4_begin(a1); return 0;
            case fn_scene4_init: scene4_init(a1); return 0;
            case fn_scene5_phase6: scene5_phase6(a1); return 0;
            case fn_scene5_phase4: scene5_phase4(a1); return 0;
            case fn_scene5_begin: scene5_begin(a1); return 0;
            case fn_scene5_init: scene5_init(a1); return 0;
            case fn_scene6_phase6: scene6_phase6(a1); return 0;
            case fn_scene6_phase4: scene6_phase4(a1); return 0;
            case fn_scene6_begin: scene6_begin(a1); return 0;
            case fn_scene6_init: scene6_init(a1); return 0;
            case fn_scene7_phase6: scene7_phase6(a1); return 0;
            case fn_scene7_phase4: scene7_phase4(a1); return 0;
            case fn_scene7_begin: scene7_begin(a1); return 0;
            case fn_scene7_init: scene7_init(a1); return 0;
            case fn_scene8_phase6: scene8_phase6(a1); return 0;
            case fn_scene8_phase4: scene8_phase4(a1); return 0;
            case fn_scene8_begin: scene8_begin(a1); return 0;
            case fn_scene8_init: scene8_init(a1); return 0;
            case fn_scene9_phase6: scene9_phase6(a1); return 0;
            case fn_scene9_phase4: scene9_phase4(a1); return 0;
            case fn_scene9_begin: scene9_begin(a1); return 0;
            case fn_scene9_init: scene9_init(a1); return 0;
            case fn_scene12_phase6: scene12_phase6(a1); return 0;
            case fn_scene12_phase4: scene12_phase4(a1); return 0;
            case fn_scene12_begin: scene12_begin(a1); return 0;
            case fn_scene12_init: scene12_init(a1); return 0;
            case fn_scene13_phase6: scene13_phase6(a1); return 0;
            case fn_scene13_phase4: scene13_phase4(a1); return 0;
            case fn_scene13_begin: scene13_begin(a1); return 0;
            case fn_scene13_init: scene13_init(a1); return 0;
            case fn_scene14_phase6: scene14_phase6(a1); return 0;
            case fn_scene14_phase4: scene14_phase4(a1); return 0;
            case fn_scene14_begin: scene14_begin(a1); return 0;
            case fn_scene14_init: scene14_init(a1); return 0;
            case fn_scene15_phase6: scene15_phase6(a1); return 0;
            case fn_scene15_phase4: scene15_phase4(a1); return 0;
            case fn_scene15_begin: scene15_begin(a1); return 0;
            case fn_scene15_init: scene15_init(a1); return 0;
            case fn_scene16_phase6: scene16_phase6(a1); return 0;
            case fn_scene16_phase4: scene16_phase4(a1); return 0;
            case fn_scene16_begin: scene16_begin(a1); return 0;
            case fn_scene16_init: scene16_init(a1); return 0;
            case fn_scene25_phase6: scene25_phase6(a1); return 0;
            case fn_scene25_phase4: scene25_phase4(a1); return 0;
            case fn_scene25_begin: scene25_begin(a1); return 0;
            case fn_scene25_init: scene25_init(a1); return 0;
            case fn_scene16_update: scene16_update(a1); return 0;
            case fn_scene15_update: scene15_update(a1); return 0;
            case fn_scene14_update: scene14_update(a1); return 0;
            case fn_scene13_update: scene13_update(a1); return 0;
            case fn_scene4_update: scene4_update(a1); return 0;
            case fn_scene1_update: scene1_update(a1); return 0;
            case fn_scene25_update: scene25_update(a1); return 0;
            case fn_scene9_update: scene9_update(a1); return 0;
            case fn_scene8_update: scene8_update(a1); return 0;
            case fn_scene7_update: scene7_update(a1); return 0;
            case fn_scene5_update: scene5_update(a1); return 0;
            case fn_scene2_update: scene2_update(a1); return 0;
            case fn_scene12_update: scene12_update(a1); return 0;
            case fn_scene6_update: scene6_update(a1); return 0;
            case fn_scene0_update: scene0_update(a1); return 0;
            case fn_texlist_add_request: return texlist_add_request(a2, a3);
            case fn_sprite_delete2: return sprite_delete2(a1);
            case fn_sprite_load_if: return sprite_load_if(a1, a2, a3, a4);
            case fn_texture_release: return texture_release(a1, a2);
            case fn_texture_file_load: return texture_file_load(a1, a2, a3);
        }
        return 0;
    }

    static void LoadData()
    {
        W32(fn_mj_stub_noop_b, fn_mj_stub_noop_b);
        W32(fn_mj_update_cb, fn_mj_update_cb);
        W32(fn_mj_draw_cb, fn_mj_draw_cb);
        W32(fn_mj_init_cb, fn_mj_init_cb);
        W32(fn_scene0_phase6, fn_scene0_phase6);
        W32(fn_scene0_phase4, fn_scene0_phase4);
        W32(fn_scene0_begin, fn_scene0_begin);
        W32(fn_scene0_init, fn_scene0_init);
        W32(fn_scene1_phase6, fn_scene1_phase6);
        W32(fn_scene1_phase4, fn_scene1_phase4);
        W32(fn_scene1_begin, fn_scene1_begin);
        W32(fn_scene1_init, fn_scene1_init);
        W32(fn_scene2_phase6, fn_scene2_phase6);
        W32(fn_scene2_phase4, fn_scene2_phase4);
        W32(fn_scene2_begin, fn_scene2_begin);
        W32(fn_scene2_init, fn_scene2_init);
        W32(fn_scene4_phase6, fn_scene4_phase6);
        W32(fn_scene4_phase4, fn_scene4_phase4);
        W32(fn_scene4_begin, fn_scene4_begin);
        W32(fn_scene4_init, fn_scene4_init);
        W32(fn_scene5_phase6, fn_scene5_phase6);
        W32(fn_scene5_phase4, fn_scene5_phase4);
        W32(fn_scene5_begin, fn_scene5_begin);
        W32(fn_scene5_init, fn_scene5_init);
        W32(fn_scene6_phase6, fn_scene6_phase6);
        W32(fn_scene6_phase4, fn_scene6_phase4);
        W32(fn_scene6_begin, fn_scene6_begin);
        W32(fn_scene6_init, fn_scene6_init);
        W32(fn_scene7_phase6, fn_scene7_phase6);
        W32(fn_scene7_phase4, fn_scene7_phase4);
        W32(fn_scene7_begin, fn_scene7_begin);
        W32(fn_scene7_init, fn_scene7_init);
        W32(fn_scene8_phase6, fn_scene8_phase6);
        W32(fn_scene8_phase4, fn_scene8_phase4);
        W32(fn_scene8_begin, fn_scene8_begin);
        W32(fn_scene8_init, fn_scene8_init);
        W32(fn_scene9_phase6, fn_scene9_phase6);
        W32(fn_scene9_phase4, fn_scene9_phase4);
        W32(fn_scene9_begin, fn_scene9_begin);
        W32(fn_scene9_init, fn_scene9_init);
        W32(fn_scene12_phase6, fn_scene12_phase6);
        W32(fn_scene12_phase4, fn_scene12_phase4);
        W32(fn_scene12_begin, fn_scene12_begin);
        W32(fn_scene12_init, fn_scene12_init);
        W32(fn_scene13_phase6, fn_scene13_phase6);
        W32(fn_scene13_phase4, fn_scene13_phase4);
        W32(fn_scene13_begin, fn_scene13_begin);
        W32(fn_scene13_init, fn_scene13_init);
        W32(fn_scene14_phase6, fn_scene14_phase6);
        W32(fn_scene14_phase4, fn_scene14_phase4);
        W32(fn_scene14_begin, fn_scene14_begin);
        W32(fn_scene14_init, fn_scene14_init);
        W32(fn_scene15_phase6, fn_scene15_phase6);
        W32(fn_scene15_phase4, fn_scene15_phase4);
        W32(fn_scene15_begin, fn_scene15_begin);
        W32(fn_scene15_init, fn_scene15_init);
        W32(fn_scene16_phase6, fn_scene16_phase6);
        W32(fn_scene16_phase4, fn_scene16_phase4);
        W32(fn_scene16_begin, fn_scene16_begin);
        W32(fn_scene16_init, fn_scene16_init);
        W32(fn_scene25_phase6, fn_scene25_phase6);
        W32(fn_scene25_phase4, fn_scene25_phase4);
        W32(fn_scene25_begin, fn_scene25_begin);
        W32(fn_scene25_init, fn_scene25_init);
        W32(fn_scene16_update, fn_scene16_update);
        W32(fn_scene15_update, fn_scene15_update);
        W32(fn_scene14_update, fn_scene14_update);
        W32(fn_scene13_update, fn_scene13_update);
        W32(fn_scene4_update, fn_scene4_update);
        W32(fn_scene1_update, fn_scene1_update);
        W32(fn_scene25_update, fn_scene25_update);
        W32(fn_scene9_update, fn_scene9_update);
        W32(fn_scene8_update, fn_scene8_update);
        W32(fn_scene7_update, fn_scene7_update);
        W32(fn_scene5_update, fn_scene5_update);
        W32(fn_scene2_update, fn_scene2_update);
        W32(fn_scene12_update, fn_scene12_update);
        W32(fn_scene6_update, fn_scene6_update);
        W32(fn_scene0_update, fn_scene0_update);
        W32(fn_texlist_add_request, fn_texlist_add_request);
        W32(fn_sprite_delete2, fn_sprite_delete2);
        W32(fn_sprite_load_if, fn_sprite_load_if);
        W32(fn_texture_release, fn_texture_release);
        W32(fn_texture_file_load, fn_texture_file_load);
        Table(0x24DB20, 0, 1, 2, 3, 16, 17, 18, 19);
        Table(0x24DB40, 32, 33, 34, 35, 48, 49, 4, 5);
        Table(0x24DB60, 6, 7, 20, 21, 22, 23, 36, 37);
        Table(0x24DB80, 38, 39, 50, 53, 8, 9, 10, 11);
        Table(0x24DBA0, 24, 25, 26, 27, 40, 41, 42, 43);
        Table(0x24DBC0, 51, 54, 12, 13, 14, 15, 28, 29);
        Table(0x24DBE0, 30, 31, 44, 45, 46, 47, 52, 55);
        Table(0x24DC00, 0, 18743892, 0, 14090759, 0, 19202583, 0, 13566442);
        Table(0x24DC20, 0, 36176416, 0, 19988971, 0, 17891835, 0, 19530293);
        Table(0x24DC40, 0, 18809449, 949, 976, 1002, 1030, 1058, 1087);
        Table(0x24DC60, 1116, 1143, 1172, 1200, 260, 290, 320, 351);
        Table(0x24DC80, 386, 420, 453, 486, 520, 554, 20, 57);
        Table(0x24DCA0, 90, 128, 166, 205, 244, 281, 320, 359);
        foreach (var s in Strings) PutString(s.Address, s.Text);
    }

    static void Table(int address, params int[] values)
    {
        for (int i = 0; i < values.Length; i++) W32(address + i * 4, values[i]);
    }

    static void PutString(int address, string text)
    {
        foreach (char c in text)
        {
            int code = c < 128 ? c : CharCodes[SjisChars.IndexOf(c)];
            if (code > 255) W8(address++, code >> 8);
            W8(address++, code);
        }
        W8(address, 0);
    }

    public static char CharOf(int code)
    {
        if (code < 128) return (char)code;
        if (code == 0x8140) return '\u3000';
        int i = System.Array.IndexOf(CharCodes, code);
        return i < 0 ? '?' : SjisChars[i];
    }

    const string SjisChars = "×‐―…□△○　、。々「」ぁあいぅうぇえぉおかがきぎくぐけげこごさざしじすずせぜそぞただちっつてでとどなにぬねのはばぱひふぶへべほまみむめもゃやゆょよらりるれろわをんァアィイウェエオカガキクグコシジスズセゾタダチッツテデトドナバパピフブボマメャユラリルレロワンー一上不中乗乳予事二人今仕代企似位何使係俺倒僕冒処出分切別利到前剣力加劣勇動勝勢十単危厳参取受口向吹味命回困士大失女好始嫌子宇宙実容対少展川巻広度引張往待後得必怖思恨息悔悟悩悪惜想意感慌慢慣我戒所手打抜拘持挑振挽捨掛接掴攻敗教敬断方日早時暇暴来松板柄柔棒極楽構様欲死気況泣流清減火点烈無父牌物特状狙献獲理用画留番痛白百皮盛目真神私突等筋簡精糸系終経結絶続締美者耐胆脳腕自良苦行装要覚親言許試誰調謝警負費赦足躇躊転込返迷追逃逆通速進運達違邁開間関限険隙雀離難面響頂頑頭願風首馬騎高鬼鳴鹿麻！０１２？ＬＲ～､";
    static readonly int[] CharCodes =
    {
        0x817E, 0x815D, 0x815C, 0x8163, 0x81A0, 0x81A2, 0x819B, 0x8140, 0x8141, 0x8142, 0x8158, 0x8175,
        0x8176, 0x829F, 0x82A0, 0x82A2, 0x82A3, 0x82A4, 0x82A5, 0x82A6, 0x82A7, 0x82A8, 0x82A9, 0x82AA,
        0x82AB, 0x82AC, 0x82AD, 0x82AE, 0x82AF, 0x82B0, 0x82B1, 0x82B2, 0x82B3, 0x82B4, 0x82B5, 0x82B6,
        0x82B7, 0x82B8, 0x82B9, 0x82BA, 0x82BB, 0x82BC, 0x82BD, 0x82BE, 0x82BF, 0x82C1, 0x82C2, 0x82C4,
        0x82C5, 0x82C6, 0x82C7, 0x82C8, 0x82C9, 0x82CA, 0x82CB, 0x82CC, 0x82CD, 0x82CE, 0x82CF, 0x82D0,
        0x82D3, 0x82D4, 0x82D6, 0x82D7, 0x82D9, 0x82DC, 0x82DD, 0x82DE, 0x82DF, 0x82E0, 0x82E1, 0x82E2,
        0x82E4, 0x82E5, 0x82E6, 0x82E7, 0x82E8, 0x82E9, 0x82EA, 0x82EB, 0x82ED, 0x82F0, 0x82F1, 0x8340,
        0x8341, 0x8342, 0x8343, 0x8345, 0x8346, 0x8347, 0x8349, 0x834A, 0x834B, 0x834C, 0x834E, 0x834F,
        0x8352, 0x8356, 0x8357, 0x8358, 0x8359, 0x835A, 0x835D, 0x835E, 0x835F, 0x8360, 0x8362, 0x8363,
        0x8365, 0x8366, 0x8367, 0x8368, 0x8369, 0x836F, 0x8370, 0x8373, 0x8374, 0x8375, 0x837B, 0x837D,
        0x8381, 0x8383, 0x8386, 0x8389, 0x838A, 0x838B, 0x838C, 0x838D, 0x838F, 0x8393, 0x815B, 0x88EA,
        0x8FE3, 0x9573, 0x9286, 0x8FE6, 0x93FB, 0x975C, 0x8E96, 0x93F1, 0x906C, 0x8DA1, 0x8E64, 0x91E3,
        0x8AE9, 0x8E97, 0x88CA, 0x89BD, 0x8E67, 0x8C57, 0x89B4, 0x937C, 0x966C, 0x9660, 0x8F88, 0x8F6F,
        0x95AA, 0x90D8, 0x95CA, 0x9798, 0x939E, 0x914F, 0x8C95, 0x97CD, 0x89C1, 0x97F2, 0x9745, 0x93AE,
        0x8F9F, 0x90A8, 0x8F5C, 0x9250, 0x8AEB, 0x8CB5, 0x8E51, 0x8EE6, 0x8EF3, 0x8CFB, 0x8CFC, 0x9081,
        0x96A1, 0x96BD, 0x89F1, 0x8DA2, 0x8E6D, 0x91E5, 0x8EB8, 0x8F97, 0x8D44, 0x8E6E, 0x8C99, 0x8E71,
        0x8946, 0x9288, 0x8EC0, 0x9765, 0x91CE, 0x8FAD, 0x9357, 0x90EC, 0x8AAA, 0x8D4C, 0x9378, 0x88F8,
        0x92A3, 0x899D, 0x91D2, 0x8CE3, 0x93BE, 0x954B, 0x957C, 0x8E76, 0x8DA6, 0x91A7, 0x89F7, 0x8CE5,
        0x9459, 0x88AB, 0x90C9, 0x917A, 0x88D3, 0x8AB4, 0x8D51, 0x969D, 0x8AB5, 0x89E4, 0x89FA, 0x8F8A,
        0x8EE8, 0x91C5, 0x94B2, 0x8D53, 0x8E9D, 0x92A7, 0x9055, 0x94D2, 0x8ECC, 0x8A7C, 0x90DA, 0x92CD,
        0x8D55, 0x9473, 0x8BB3, 0x8C68, 0x9266, 0x95FB, 0x93FA, 0x9181, 0x8E9E, 0x89C9, 0x965C, 0x9788,
        0x8FBC, 0x94C2, 0x95BF, 0x8F5F, 0x965F, 0x8BC9, 0x8A79, 0x8D5C, 0x976C, 0x977E, 0x8E80, 0x8B43,
        0x8BB5, 0x8B83, 0x97AC, 0x90B4, 0x8CB8, 0x89CE, 0x935F, 0x97F3, 0x96B3, 0x9583, 0x9476, 0x95A8,
        0x93C1, 0x8FF3, 0x915F, 0x8CA3, 0x8A6C, 0x979D, 0x9770, 0x89E6, 0x97AF, 0x94D4, 0x92C9, 0x9492,
        0x9553, 0x94E7, 0x90B7, 0x96DA, 0x905E, 0x905F, 0x8E84, 0x93CB, 0x9399, 0x8BD8, 0x8AC8, 0x90B8,
        0x8E85, 0x8C6E, 0x8F49, 0x8C6F, 0x8C8B, 0x90E2, 0x91B1, 0x92F7, 0x94FC, 0x8ED2, 0x91CF, 0x925F,
        0x945D, 0x9872, 0x8EA9, 0x97C7, 0x8BEA, 0x8D73, 0x9195, 0x9776, 0x8A6F, 0x9065, 0x8CBE, 0x8B96,
        0x8E8E, 0x924E, 0x92B2, 0x8ED3, 0x8C78, 0x9589, 0x94EF, 0x8ECD, 0x91AB, 0xE74F, 0xE753, 0x935D,
        0x8D9E, 0x95D4, 0x96C0, 0x92C7, 0x93A6, 0x8B74, 0x92CA, 0x91AC, 0x9069, 0x895E, 0x9242, 0x88E1,
        0xE7B0, 0x8A4A, 0x8AD4, 0x8AD6, 0x8CC0, 0x8CAF, 0x8C84, 0x909D, 0x97A3, 0x93EF, 0x96CA, 0x8BBF,
        0x92B8, 0x8AE6, 0x93AA, 0x8AE8, 0x9597, 0x8EF1, 0x946E, 0x8B52, 0x8D82, 0x8B53, 0x96C2, 0x8EAD,
        0x9683, 0x8149, 0x824F, 0x8250, 0x8251, 0x8148, 0x826B, 0x8271, 0x8160, 0xA4,
    };

    static readonly (int Address, string Text)[] Strings =
    {
        (0x255988, "MAJAN_OBJECT_MAIN"),
        (0x2559A0, "mj10009007.msf"),
        (0x2559B0, "mj10000073.msf"),
        (0x2559C0, "‐"),
        (0x2559C8, "中断セーブしないでここまで来ると！？"),
        (0x2559F0, "トライアル１０には特別な力で挑んでみよう"),
        (0x255A20, "タイトル画面でＬ×△×Ｒ×○"),
        (0x255A40, "%02d_%04d.msf"),
        (0x255A50, "mj10009004.msf"),
        (0x255A60, "mj10009005.msf"),
        (0x255A70, "mj10009104.msf"),
        (0x255A80, "mj10001001.msf"),
        (0x255A90, "mj10009009.msf"),
        (0x255AA0, "mj10001002.msf"),
        (0x255AB0, "mj10001003.msf"),
        (0x255AC0, "mj10009007.msf"),
        (0x255AD0, "mj10000012.msf"),
        (0x255AE0, "mj10000073.msf"),
        (0x255AF0, "○"),
        (0x255AF8, "×"),
        (0x255B00, "△"),
        (0x255B08, "□"),
        (0x255B10, "Ｌ"),
        (0x255B18, "Ｒ"),
        (0x255B20, "mj10001005.msf"),
        (0x255B30, "mj10000058.msf"),
        (0x255B40, "mj10009008.msf"),
        (0x255B50, "mj10009010.msf"),
        (0x255B60, "Title alpha = %d , level = %d\n"),
        (0x255B80, "mj10009001.msf"),
        (0x255B90, "MAJAN_OBJECT_MAIN"),
        (0x255BA8, "MahjongYAMA.png"),
        (0x255BB8, "MahjongMOMO1.gtf"),
        (0x255BD0, "MahjongKAZU1.gtf"),
        (0x255BE8, "MahjongMIYA1.gtf"),
        (0x255C00, "MahjongYUKI1.gtf"),
        (0x255C18, "MahjongCHRI1.gtf"),
        (0x255C30, "MahjongSHOU1.gtf"),
        (0x255C48, "MahjongGACK1.gtf"),
        (0x255C60, "MahjongTAKU1.gtf"),
        (0x255C78, "MahjongGEN1.gtf"),
        (0x255C88, "MahjongMOMO2.png"),
        (0x255CA0, "MahjongKAZU2.png"),
        (0x255CB8, "MahjongMIYA2.png"),
        (0x255CD0, "MahjongYUKI2.png"),
        (0x255CE8, "MahjongCHRI2.png"),
        (0x255D00, "MahjongSHOU2.png"),
        (0x255D18, "MahjongGACK2.png"),
        (0x255D30, "MahjongTAKU2.png"),
        (0x255D48, "MahjongGEN2.png"),
        (0x255D58, "MahjongBan.png"),
        (0x255D68, "MahjongHai.png"),
        (0x255D78, "MahjongTitle.png"),
        (0x255D90, "MahjongSelect.gtf"),
        (0x255DA8, "MahjongConfig.gtf"),
        (0x255DC0, "MahjongPart1.gtf"),
        (0x255DD8, "MahjongPart2.gtf"),
        (0x255DF0, "MahjongPart3.gtf"),
        (0x255E08, "MahjongPart4.gtf"),
        (0x255E20, "MahjongPart5.gtf"),
        (0x255E38, "black128.gtf"),
        (0x255E48, "white128.gtf"),
        (0x255E58, "%08d.png"),
        (0x255E68, "美少女いじめて何が楽しい…グズン"),
        (0x255E90, "さぁ　私のターンだ"),
        (0x255EA8, "チャンスは逃さないぞ"),
        (0x255EC0, "よ～し、よしよし"),
        (0x255ED8, "この調子というやつだ"),
        (0x255EF0, "流れはこちらにあるな"),
        (0x255F08, "なんの、まだまだ"),
        (0x255F20, "麻雀だろうと負けたくはないな"),
        (0x255F40, "いやぁ、ゾクゾクしてきた"),
        (0x255F60, "ふっ…悪いな狙い通り"),
        (0x255F78, "きたぁああああああああ！！"),
        (0x255F98, "ちぇ、やってくれるなぁ"),
        (0x255FB0, "美少女を敬えよ～"),
        (0x255FC8, "んー、動くかな"),
        (0x255FD8, "鳴いていこうか"),
        (0x255FE8, "よし、張った！"),
        (0x255FF8, "いいとこ引いた！"),
        (0x256010, "よーし、追っかけだ"),
        (0x256028, "私も続いちゃうぞ"),
        (0x256040, "ほーう？　動くか"),
        (0x256058, "何を企んでいるやら"),
        (0x256070, "おい待ちを私にだけ教えろ"),
        (0x256090, "うーん、何待ちだろうな？"),
        (0x2560B0, "早いと嫌われちゃうぞ"),
        (0x2560C8, "さて、どうするかなぁ"),
        (0x2560E0, "むー、頭使うよなぁ麻雀って"),
        (0x256100, "どや！　このドラを捨てる胆力"),
        (0x256120, "ドラちゃんバイバーイ"),
        (0x256138, "これ、通るよな？　通らないと暴れる"),
        (0x256160, "なるようになれだ"),
        (0x256178, "このまま終わらせてくれよう"),
        (0x256198, "さーてここで、まくるぞ！"),
        (0x2561B8, "私は川神百代。麻雀も極めし者なり"),
        (0x2561E0, "あー…惜しい…悔しいなぁ"),
        (0x256200, "私は頭脳系じゃこんなものか…"),
        (0x256220, "う～頭使うの苦手なのよぅ"),
        (0x256240, "さぁ～て、アタシの親だわ"),
        (0x256260, "ここは大事よねぇ"),
        (0x256278, "アタシってば、ついてるわ"),
        (0x256298, "この勢いでいくわよっ"),
        (0x2562B0, "よっし、ぜっこーちょう～！"),
        (0x2562D0, "あわわわ…ど、どうしよう"),
        (0x2562F0, "や、やっぱり頭使うの苦手だわ"),
        (0x256310, "あぅぅ…許してぇ"),
        (0x256328, "わぁ～い、ありがと～！"),
        (0x256340, "隙アリ！　それよ、それなのよ！"),
        (0x256360, "はぁうっ！？　こ、これ…なの？"),
        (0x256380, "ひいいいっ、鬼よ鬼がいるわ"),
        (0x2563A0, "うってでるわ！"),
        (0x2563B0, "ガンガンいくわよ"),
        (0x2563C8, "きたきたきたー！"),
        (0x2563E0, "チャンス到来ね！"),
        (0x2563F8, "追っかけるわ！"),
        (0x256408, "負けてらんないわよねっ！"),
        (0x256428, "あら？　どうぞどうぞ"),
        (0x256440, "はーい"),
        (0x256448, "はうっ！"),
        (0x256458, "い、嫌な予感がするわ"),
        (0x256470, "はやっ！"),
        (0x256480, "えっとえとえっとぉ～"),
        (0x256498, "なに捨てればいいんだろう……"),
        (0x2564B8, "なんかもったいないわねぇ"),
        (0x2564D8, "これしかないんですもの"),
        (0x2564F0, "なんかよくわからないけど、コレ！"),
        (0x256518, "勇往邁進！"),
        (0x256528, "この流れで親が来たか…いけるわ！"),
        (0x256550, "巻き返してみせる！アタシはしぶといんだからね！"),
        (0x256580, "わ～～い、やったやったー！"),
        (0x2565A0, "な、なんとかなったわ…ふうっ"),
        (0x2565C0, "あぁぁ…なんかもう予想通りだわ"),
        (0x2565E0, "こんな日もあるさ"),
        (0x2565F8, "私が親だね"),
        (0x256608, "ん。また私の親ね。"),
        (0x256620, "今日は調子いいみたいなの"),
        (0x256640, "ツイてるね"),
        (0x256650, "いい感じ。ぶい"),
        (0x256660, "う～ん、困った"),
        (0x256670, "さて、どうするかな"),
        (0x256688, "このままじゃ負けちゃうね……"),
        (0x2566A8, "ごめんね。ちょっと大きいよ。"),
        (0x2566C8, "狙った獲物は逃がさないんだッ！"),
        (0x2566E8, "あ…あぁぁっ…"),
        (0x2566F8, "う～ん、大失敗"),
        (0x256708, "それ、もらうね"),
        (0x256718, "鳴いておこうっと"),
        (0x256730, "イッちゃおうかな"),
        (0x256748, "うん、いい感じ。"),
        (0x256760, "今度は私の番"),
        (0x256770, "追っかけるのは得意だよ"),
        (0x256788, "はい、どうぞ。"),
        (0x256798, "そんなに慌てなくてもいいのに"),
        (0x2567B8, "そう簡単には振り込まないよ"),
        (0x2567D8, "これは怖い。警戒しないとね"),
        (0x2567F8, "早いんだ"),
        (0x256808, "う～ん、どうしよう"),
        (0x256820, "ちょっと待ってね。う～～"),
        (0x256840, "今のうちに捨てておこう"),
        (0x256858, "危険なものは処理しておくに限る"),
        (0x256878, "だいじょうぶかな……？"),
        (0x256890, "これしかないんだけど……"),
        (0x2568B0, "手加減はしないよ。"),
        (0x2568C8, "頑張らないと"),
        (0x2568D8, "クク…私の勝ちだね。こういうのは得意だよ"),
        (0x256908, "我ながらなかなかの接待麻雀"),
        (0x256928, "う―……悔しいよ"),
        (0x256940, "うぅぅぅ…へたくそですみません"),
        (0x256960, "私が親ですね「覚悟するんだぜ」"),
        (0x256980, "二回目の親、頑張ります"),
        (0x256998, "結構いい感じです"),
        (0x2569B0, "「まゆっちこれ勝てんじゃね？」"),
        (0x2569D0, "調子良すぎて怖いくらいですね"),
        (0x2569F0, "どうしましょう……劣勢です"),
        (0x256A10, "「まゆっち、頑張れ…！」"),
        (0x256A30, "なかなかに厳しい状況ですね"),
        (0x256A50, "すみません…お覚悟"),
        (0x256A68, "高めがきました…すみません"),
        (0x256A88, "あ、あぁぁぁっ…"),
        (0x256AA0, "「ファァァッーーークス！！！」"),
        (0x256AC0, "鳴きましょう「そうしよう」"),
        (0x256AE0, "あ、欲しいですそれ"),
        (0x256AF8, "参ります"),
        (0x256B08, "「まーゆっち！　まーゆっち！」"),
        (0x256B28, "「おっと追っかけるぜい」"),
        (0x256B48, "逃げてばかりはいられません"),
        (0x256B68, "仕掛けてきますねぇ"),
        (0x256B80, "「そんなに鳴いていいのかい？」"),
        (0x256BA0, "何待ちでしょう…"),
        (0x256BB8, "「味な真似してくるやんけ…」"),
        (0x256BD8, "早い…！　やりますね"),
        (0x256BF0, "こういう時、何をきれば"),
        (0x256C08, "どっち捨てましょう"),
        (0x256C20, "「ドラ？いらねーよ今のオラには」"),
        (0x256C48, "もったいないですけど"),
        (0x256C60, "これ……だいじょうぶでしょうか"),
        (0x256C80, "「あえて危険牌っ…ざわざわ…」"),
        (0x256CA0, "引き離すチャンスです"),
        (0x256CB8, "よし、頑張って取り返しましょう"),
        (0x256CD8, "麻雀だろうと真剣勝負っ。勝たせて頂きました"),
        (0x256D08, "まだまだ精進が足りませんね"),
        (0x256D28, "なかなか勝てないですね、松風……\n「ま。そんな日もあるってことさ」"),
        (0x256D70, "も、もう１回だもう１回だもう１回なんだ～～～～っ"),
        (0x256DA8, "さあて自分の親だな。"),
        (0x256DC0, "ここが勝負所か。"),
        (0x256DD8, "悪くない"),
        (0x256DE8, "この調子で行けるといいのだが"),
        (0x256E08, "流れが来ているな。自分には分かる"),
        (0x256E30, "むむむ。なんとかしのがねば……"),
        (0x256E50, "ここは、我慢、我慢の時なのだ……"),
        (0x256E78, "う、うぐぐぐ……"),
        (0x256E90, "悪いがこれも勝負。それだぞ"),
        (0x256EB0, "仕留めたり！"),
        (0x256EC0, "えっ！？　ええっ？　そ、そんな"),
        (0x256EE0, "こ、これぐらい必要経費だ"),
        (0x256F00, "鳴くぞ"),
        (0x256F08, "騎士は攻めるものだ"),
        (0x256F20, "よし……これなら十分"),
        (0x256F38, "さぁ覚悟はいいか"),
        (0x256F50, "ここは、勝負、勝負の時なのだ"),
        (0x256F70, "後には引けないな"),
        (0x256F88, "ほぅ…？　面白いな"),
        (0x256FA0, "ええい、大人しくしていろ"),
        (0x256FC0, "むっ…気を引き締めねば"),
        (0x256FD8, "面白い！"),
        (0x256FE8, "速攻を仕掛けてきたか、受けてたつ"),
        (0x257010, "うーん、迷うなぁ"),
        (0x257028, "ちょっと待ってくれ。どうしよう"),
        (0x257048, "今の自分には必要ない！"),
        (0x257060, "騎士は、思いきりが良いんだ"),
        (0x257080, "運試しといこうではないか"),
        (0x2570A0, "さぁ、リードを広げるぞ"),
        (0x2570B8, "ここで挽回の糸口を掴まねば"),
        (0x2570D8, "どうだ！これが自分の実力だーっ"),
        (0x2570F8, "んー…２位か。まだまだだなぁ"),
        (0x257118, "うぐぐ…何がいけなかったんだ"),
        (0x257138, "はっはっは。ここまでボロ負けだと逆に清々しいぜ"),
        (0x257168, "俺の親だな"),
        (0x257178, "ここで勝利を掴むぜ"),
        (0x257190, "いい感じだぜー"),
        (0x2571A0, "運命は、たえず俺に味方する"),
        (0x2571C0, "俺に風が吹いてきたぜ"),
        (0x2571D8, "クッ……！　まずい……逆風か"),
        (0x2571F8, "流れがやばいな…盛り上がってきた"),
        (0x257220, "ピンチなのに､ワクワクしてくるぜ"),
        (0x257240, "それだ…ありがとよ"),
        (0x257258, "ちょっと痛いぜ、覚悟しな！"),
        (0x257278, "えーうっそ？　マジマジ？"),
        (0x257298, "あいって～　やるなぁ"),
        (0x2572B0, "それ、もらっとくぜ"),
        (0x2572C8, "ナイスパース"),
        (0x2572D8, "ほらお前らいくぜ！"),
        (0x2572F0, "さぁて誰がふりこんでくれるのかな"),
        (0x257318, "お前ばかりにカッコつけさせねーぞ"),
        (0x257340, "お前楽しそうでずるいぞう！\n俺もリーチしておいかけるもんね！"),
        (0x257380, "おっ、なんだなんだ"),
        (0x257398, "あいよもってきな"),
        (0x2573B0, "へへ、いいじゃん盛り上がってきたじゃん？"),
        (0x2573E0, "さーてどれがやべぇのかな～と"),
        (0x257400, "あっ、くそっ、なんか負けた気分"),
        (0x257420, "う～ん、どうしようかなぁ"),
        (0x257440, "あーもう、迷うなんてらしくねー"),
        (0x257460, "今の俺にドラなんぞ不要だぜ"),
        (0x257480, "ドラ息子は追い出すに限るってな"),
        (0x2574A0, "さぁ冒険のはじまりだぜぇ！"),
        (0x2574C0, "イチかバチか…くーっ、いい響きだ"),
        (0x2574E8, "ここで一気に勝負をつける！"),
        (0x257508, "さぁて、ひっくり返すけどいいな！"),
        (0x257530, "イェーイ、いっちばーーん！"),
        (0x257550, "あ～マジで悔しいわこういうの……"),
        (0x257578, "俺はもう…死んでいる…ぐふっ！"),
        (0x257598, "俺様は…間違っていたのか…"),
        (0x2575B8, "俺様が親だな。点棒の用意はいいか"),
        (0x2575E0, "もういっちょ、いくぜ！"),
        (0x2575F8, "おっ、来たな！　俺様の時代が！"),
        (0x257618, "おっしゃー　一気に行くぜ！\n俺様に出来る事を今やってやる！！"),
        (0x257658, "チャンスは必ず回ってくるもんだ…\nナイスガイですから！！"),
        (0x257698, "くそっ嫌な予感がするぜ。ツーンとしてくるぜ"),
        (0x2576C8, "待て待て待て、そりゃないぜ！"),
        (0x2576E8, "げっ！　マジかよ！？"),
        (0x257700, "フン！！それだ！！！"),
        (0x257718, "耐えられるもんなら耐えてみやがれ！"),
        (0x257740, "容赦ねー！　泣けるぜ…"),
        (0x257758, "あーーーっ、やっちまったー！！"),
        (0x257778, "それ、もらいー！"),
        (0x257790, "もらっておくぜ"),
        (0x2577A0, "覚悟しやがれ！お前は俺様が倒す！"),
        (0x2577C8, "俺様勝利へのカウントダウンだ！"),
        (0x2577E8, "おっと待ちな、俺様も行くぜ"),
        (0x257808, "俺様抜きじゃ、始まらないよな"),
        (0x257828, "ぬ……何だか悔しいぜ"),
        (0x257840, "しゃーねぇな、めぐんでやる"),
        (0x257860, "ぐあっ、来るんじゃねー！"),
        (0x257880, "調子に乗りやがって…まずい展開だ"),
        (0x2578A8, "げっ、もうかよ！"),
        (0x2578C0, "あーーっ、わかんねー！\n俺様の上腕二頭筋もわかんねーって言ってる！"),
        (0x257908, "ぬううっ、これは迷うぜ……"),
        (0x257928, "ぐああっ、もったいねぇ！"),
        (0x257948, "俺様にはドラなんて必要ねぇ！"),
        (0x257968, "躊躇なんかするか、行くぜオラー！"),
        (0x257990, "俺様が負けるわけがねぇ！"),
        (0x2579B0, "さぁワイルドに突き進むぜ！"),
        (0x2579D0, "まだまだ終わらねぇ、ここから逆転だ！\n烈火のごとく攻めてやるぜ！！"),
        (0x257A18, "俺様いちばーーん！　\n勝者の俺様にトロ乳首を献上すべし！！"),
        (0x257A58, "ぐっ、悔しいがまあいいだろう"),
        (0x257A78, "ば、馬鹿なこの俺様がっ！！！"),
        (0x257A98, "あーあ、やっぱり負けちゃったな。え、\n負けたから女装？　嫌だよ！"),
        (0x257AE0, "僕のターンだね"),
        (0x257AF0, "じゃあ続けるけど、いいよね"),
        (0x257B10, "いい感じかもっ"),
        (0x257B20, "チャンスだね、どんどん行くよ！"),
        (0x257B40, "僕にも運が向いて来たかな"),
        (0x257B60, "ちょっとまずいなぁ……"),
        (0x257B78, "うわっ、やばいやばい"),
        (0x257B90, "もう、どうしてこうなんだろう"),
        (0x257BB0, "あ、それ、ありがとね。まぁこれも勝負だから"),
        (0x257BE0, "ふっふっふ。悪いけど、それなんだ"),
        (0x257C08, "え！？　そりゃないよ！"),
        (0x257C20, "うわぁ……まいったなぁ"),
        (0x257C38, "うん、ここは鳴いておこう"),
        (0x257C58, "それそれ、もらうね"),
        (0x257C70, "よし行くよ！　アーユーレディ？　リーチ！！"),
        (0x257CA0, "宇宙キター！じゃなくてリーチキター！\nじゃあ、行かせてもらうね"),
        (0x257CE0, "僕も、行かせてもらうよ"),
        (0x257CF8, "あっ、待って僕も追いかけるよ"),
        (0x257D18, "あっ、ご、ごめん……なんで謝ったんだろう"),
        (0x257D48, "ああ、うん、いいよ"),
        (0x257D60, "うわぁ、調子よさそうだなぁ"),
        (0x257D80, "お手柔らかにね"),
        (0x257D90, "えぇっ！　もうなの？"),
        (0x257DA8, "うーん、悩むなぁ、どうしよう。"),
        (0x257DC8, "これ捨てたらまずいかなぁ、でも、\nこっちも怖いなぁ"),
        (0x257E00, "うん、思い切って捨てよう"),
        (0x257E20, "もったいないけど、持ってても、\nしょうがないからね"),
        (0x257E58, "あぁ、怖いなぁ"),
        (0x257E68, "お願い、通って！"),
        (0x257E80, "なんだか今日はいけそうだよ"),
        (0x257EA0, "無いや、もう無理だよこれ。絶対無理"),
        (0x257EC8, "僕が一番……なんだか悪いなぁ"),
        (0x257EE8, "うん、上出来上出来"),
        (0x257F00, "やるだけやったけど、しょうがないよね"),
        (0x257F28, "あー、もう好きにしやがれ"),
        (0x257F48, "俺が親か。いくぞコラ"),
        (0x257F60, "続けるぞ。いいなオイ"),
        (0x257F78, "おっ、悪くねぇな"),
        (0x257F90, "運が向いてきやがったか"),
        (0x257FA8, "いい流れだぜ"),
        (0x257FB8, "ちっ……ついてねぇな"),
        (0x257FD0, "ざけんな、なんだこの流れは"),
        (0x257FF0, "くそっ。こんな時親父ならどうする"),
        (0x258018, "フ、悪いな、それだ、でけぇぞ"),
        (0x258038, "恨むなよ、テメエの運が悪いんだ"),
        (0x258058, "ぐあっ、マジか！"),
        (0x258070, "っ、こんなでかいの振り込むとはな"),
        (0x258098, "それ、もらうぜ"),
        (0x2580A8, "まぁ、手ェ打っておくか"),
        (0x2580C0, "テメェら覚悟しろよ"),
        (0x2580D8, "フ、今回は俺がもらうぜ"),
        (0x2580F0, "まぁ、そう簡単には終わらせねぇよ"),
        (0x258118, "ちょっと待ちな、俺も行く"),
        (0x258138, "ちっ、勝手にしろ"),
        (0x258150, "好きに持ってきな"),
        (0x258168, "フン、上等だ、やってみやがれ"),
        (0x258188, "仕掛けて来やがったな、まぁいい"),
        (0x2581A8, "はっ、やるじゃねぇか"),
        (0x2581C0, "こいつぁ……ちょっと難しいか"),
        (0x2581E0, "ちっ……迷ってる暇はねぇか"),
        (0x258200, "まぁ、拘ってても仕方ねぇ"),
        (0x258220, "ドラがどうとか、関係ねぇな"),
        (0x258240, "危険だが、行くしかねぇか"),
        (0x258260, "攻めなきゃ勝てねぇ…通しやがれ！"),
        (0x258288, "ここで親か、こりゃあもらったな"),
        (0x2582A8, "苦しいがこのままじゃ終わらねぇよ"),
        (0x2582D0, "俺の勝ちだな。\nま、時々親父達とやってるから慣れてんのさ"),
        (0x258310, "ま、こんなもんか。\n仕事柄、接待が板についちまってるな"),
        (0x258348, "ちっ、いいツラの皮だぜ"),
        (0x258360, "BGM%02d.msf"),
    };
}
