#pragma warning disable CS0162, CS0164, CS0168, CS0219
namespace MajikoiRPlus.CardBattle;

public static partial class Kt
{
    static int kt_state()
    {
        return I32(0x306300);
    }

    static int kt_game()
    {
        int v1 = 0, v2 = 0;
        v1 = 0;
        v2 = I32(0x306300);
        if (v2 != 0)
        {
            v1 = v2 + 524;
        }
        return v1;
    }

    static void kt_set_state(int a1, int a2, int a3)
    {
        int v1 = 0;
        v1 = kt_state();
        if (a1 >= 0)
        {
            W32(v1, a1);
        }
        if (a2 >= 0)
        {
            W32(v1 + 4, a2);
        }
        if (a3 >= 0)
        {
            W32(v1 + 8, a3);
        }
    }

    static void kt_reset_ptr()
    {
        W32(0x306300, 0);
    }

    static void kt_is_active()
    {
    }

    static int kt_difficulty()
    {
        int v1 = 0;
        v1 = kt_state();
        return I32(v1 + 24);
    }

    static int cutin_state()
    {
        int v1 = 0;
        v1 = kt_game();
        return I32(v1 + 3084);
    }

    static void kt_exit()
    {
        int v1 = 0;
        v1 = kt_state();
        snd_unload(0x254B60, 3);
        snd_unload(0x254B70, 3);
        snd_unload(0x254B80, 3);
        snd_unload(0x254B90, 3);
        if (v1 != 0)
        {
            mem_free(v1);
        }
        kt_set_state(0, 0, 0);
        title_set_substate(2);
        title_set_timer(120);
        W32(0x306300, 0);
    }

    static void kt_hint_screen(int a1)
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, cr1 = 0, v8 = 0, v9 = 0, cr2 = 0, v10 = 0, v11 = 0, v12 = 0;
        int cr3 = 0, v13 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0;
        int v26 = 0, v27 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0;
        int v40 = 0, v41 = 0, v42 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0;
        double x1 = 0;
        v1 = I32(a1 + 4);
        if (v1 == 2)
        {
            v2 = pad_pressed(0);
            v3 = pad_confirm_mask();
            v4 = pad_cancel_mask();
            if (((v3 | v4) & v2) == 0) goto L_8A268;
            v5 = a1 + 484;
            v6 = 0;
            spr_delete(I32(a1 + 364));
            spr_delete(I32(a1 + 368));
            spr_delete(I32(a1 + 372));
            W32(a1 + 372, 0);
            W32(a1 + 364, 0);
            W32(a1 + 368, 0);
            do
            {
                v7 = I32(v5);
                if (v7 != 0)
                {
                    txt_delete(v7);
                    W32(v5, 0);
                }
                cr1 = Cmp(v6, 9);
                v5 = v5 + 4;
                v6 = v6 + 1;
            } while ((cr1 & 2) == 0);
            kt_set_state(-1, 3, -1);
            return;
        }
        if (v1 == 3)
        {
            scr_fade_colour(0, 0, 0, 255);
            scr_fade_out(350);
            kt_set_state(-1, 4, -1);
            kt_exit();
            return;
        }
        if (v1 == 1) goto L_8A3E4;
        L_8A268:;
        return;
        L_8A3E4:;
        v8 = 0;
        do
        {
            v9 = I32(v8 + a1 + 260);
            if (v9 != 0)
            {
                tex_release(v9);
            }
            cr2 = Cmp(v8, 96);
            v8 = v8 + 4;
        } while ((cr2 & 2) == 0);
        v10 = a1 + 484;
        v11 = 0;
        do
        {
            v12 = I32(v10);
            if (v12 != 0)
            {
                txt_delete(v12);
            }
            cr3 = Cmp(v11, 9);
            W32(v10, 0);
            v11 = v11 + 1;
            v10 = v10 + 4;
        } while ((cr3 & 2) == 0);
        v13 = rand();
        v14 = scr_get_white_tex();
        v15 = spr_create(v14, 360, 1, 1, 1, 0, 100, 1280, 520, 0, 0, 16, 16, 0, 0, 0, 160);
        W32(a1 + 364, v15);
        v16 = scr_get_white_tex();
        v17 = spr_create(v16, 360, 1, 1, 1, 0, 102, 1280, 2, 0, 0, 16, 16, 255, 128, 64, 255);
        W32(a1 + 368, v17);
        v18 = scr_get_white_tex();
        v19 = spr_create(v18, 360, 1, 1, 1, 0, 616, 1280, 2, 0, 0, 16, 16, 255, 128, 64, 255);
        W32(a1 + 372, v19);
        txt_set_scale(24.0, 32.0);
        txt_set_colour(0, 255, 255, 255, 255);
        txt_set_colour(1, 255, 255, 255, 255);
        v20 = v13 % 16 / 4;
        if (v20 == 1)
        {
            v37 = txt_create(0, 240.0, 272.0, 358, 0x254E00);
            W32(a1 + 484, v37);
            v38 = txt_create(0, 240.0, 308.0, 358, 0x254E18);
            W32(a1 + 488, v38);
            v39 = txt_create(0, 240.0, 344.0, 358, 0x254E60);
            W32(a1 + 492, v39);
            v40 = txt_create(0, 240.0, 380.0, 358, 0x254EA8);
            x1 = 240.0;
            v25 = 0x254EE8;
            W32(a1 + 496, v40);
            goto L_8A684;
        }
        if (v20 == 2)
        {
            v41 = txt_create(0, 240.0, 218.0, 358, 0x254F20);
            W32(a1 + 484, v41);
            v42 = txt_create(0, 240.0, 254.0, 358, 0x254F38);
            W32(a1 + 488, v42);
            v43 = txt_create(0, 240.0, 290.0, 358, 0x254F78);
            W32(a1 + 492, v43);
            v44 = txt_create(0, 240.0, 326.0, 358, 0x254FB8);
            W32(a1 + 496, v44);
            v45 = txt_create(0, 240.0, 362.0, 358, 0x254FF8);
            W32(a1 + 500, v45);
            v46 = txt_create(0, 240.0, 398.0, 358, 0x255038);
            W32(a1 + 504, v46);
            v47 = txt_create(0, 240.0, 434.0, 358, 0x255078);
            W32(a1 + 508, v47);
            v48 = txt_create(0, 240.0, 470.0, 358, 0x2550B8);
            W32(a1 + 512, v48);
            goto L_8A7E4;
        }
        if (v20 == 0) goto L_8A6A0;
        v21 = txt_create(0, 240.0, 272.0, 358, 0x2550F0);
        W32(a1 + 484, v21);
        v22 = txt_create(0, 240.0, 308.0, 358, 0x255108);
        W32(a1 + 488, v22);
        v23 = txt_create(0, 240.0, 344.0, 358, 0x255148);
        W32(a1 + 492, v23);
        v24 = txt_create(0, 240.0, 380.0, 358, 0x255190);
        x1 = 240.0;
        v25 = 0x2551D8;
        W32(a1 + 496, v24);
        L_8A684:;
        v26 = txt_create(0, x1, 416.0, 358, v25);
        W32(a1 + 500, v26);
        goto L_8A7E4;
        L_8A6A0:;
        v27 = txt_create(0, 240.0, 200.0, 358, 0x254BA0);
        W32(a1 + 484, v27);
        v28 = txt_create(0, 240.0, 236.0, 358, 0x254BB8);
        W32(a1 + 488, v28);
        v29 = txt_create(0, 240.0, 272.0, 358, 0x254C00);
        W32(a1 + 492, v29);
        v30 = txt_create(0, 240.0, 308.0, 358, 0x254C48);
        W32(a1 + 496, v30);
        v31 = txt_create(0, 240.0, 344.0, 358, 0x254C90);
        W32(a1 + 500, v31);
        v32 = txt_create(0, 240.0, 380.0, 358, 0x254CD0);
        W32(a1 + 504, v32);
        v33 = txt_create(0, 240.0, 416.0, 358, 0x254D18);
        W32(a1 + 508, v33);
        v34 = txt_create(0, 240.0, 452.0, 358, 0x254D60);
        W32(a1 + 512, v34);
        v35 = txt_create(0, 240.0, 488.0, 358, 0x254D88);
        W32(a1 + 516, v35);
        v36 = txt_create(0, 240.0, 524.0, 358, 0x254DD0);
        W32(a1 + 520, v36);
        L_8A7E4:;
        scr_fade_hide();
        kt_set_state(-1, 2, -1);
    }

    static void kt_main()
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, cr1 = 0, v6 = 0, v7 = 0, v8 = 0, cr2 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0;
        int v13 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0, v19 = 0, v20 = 0, v21 = 0, v22 = 0, v23 = 0, v24 = 0, v25 = 0, v26 = 0;
        int v27 = 0, cr3 = 0, v28 = 0, v29 = 0, v30 = 0, v31 = 0, v32 = 0, v33 = 0, v34 = 0, v35 = 0, v36 = 0, v37 = 0, v38 = 0, v39 = 0;
        int v40 = 0, v41 = 0, v42 = 0, v43 = 0, v44 = 0, v45 = 0, v46 = 0, v47 = 0, v48 = 0, v49 = 0, v50 = 0, v51 = 0, v52 = 0, v53 = 0;
        int v54 = 0, v55 = 0, cr4 = 0, v56 = 0, v57 = 0, v58 = 0, v59 = 0, v60 = 0, v61 = 0, v62 = 0, v63 = 0, v64 = 0, v65 = 0, v66 = 0;
        int v67 = 0, v68 = 0, v69 = 0, v70 = 0, v71 = 0, v72 = 0, v73 = 0, v74 = 0, v75 = 0, v76 = 0, v77 = 0, v78 = 0, v79 = 0, v80 = 0;
        int v81 = 0, v82 = 0, v83 = 0, v84 = 0, v85 = 0, v86 = 0, v87 = 0, v88 = 0, v89 = 0, cr5 = 0, cr6 = 0, v90 = 0, v91 = 0, v92 = 0;
        int v93 = 0, v94 = 0, v95 = 0, cr7 = 0, cr8 = 0, v96 = 0, v97 = 0, v98 = 0, cr9 = 0, v99 = 0, cr10 = 0, v100 = 0, v101 = 0, v102 = 0;
        int v103 = 0, v104 = 0, v105 = 0, v106 = 0, v107 = 0, v108 = 0, v109 = 0, v110 = 0, v111 = 0, v112 = 0, v113 = 0, v114 = 0, v115 = 0, v116 = 0;
        int v117 = 0, v118 = 0, v119 = 0, v120 = 0, v121 = 0, cr11 = 0, cr12 = 0, v122 = 0, v123 = 0, v124 = 0, v125 = 0, cr13 = 0, v126 = 0, v127 = 0;
        int v128 = 0, v129 = 0, cr14 = 0, v130 = 0, v131 = 0, v132 = 0, v133 = 0, cr15 = 0, v134 = 0, v135 = 0, v136 = 0, v137 = 0, v138 = 0, v139 = 0;
        int v140 = 0, v141 = 0, v142 = 0, v143 = 0, v144 = 0, v145 = 0, v146 = 0, v147 = 0, v148 = 0, v149 = 0, v150 = 0, v151 = 0, v152 = 0, v153 = 0;
        int v154 = 0, v155 = 0, v156 = 0, v157 = 0, cr16 = 0, cr17 = 0, v158 = 0, v159 = 0, v160 = 0, v161 = 0, v162 = 0, v163 = 0, v164 = 0, v165 = 0;
        int v166 = 0, v167 = 0, v168 = 0, v169 = 0, v170 = 0, v171 = 0, v172 = 0, v173 = 0, v174 = 0, v175 = 0, v176 = 0, v177 = 0, v178 = 0, v179 = 0;
        int v180 = 0, v181 = 0, v182 = 0, v183 = 0, v184 = 0, v185 = 0, v186 = 0, v187 = 0, v188 = 0, v189 = 0, cr18 = 0, v190 = 0, v191 = 0, v192 = 0;
        int v193 = 0, v194 = 0, v195 = 0, cr19 = 0, v196 = 0, v197 = 0, v198 = 0, v199 = 0, v200 = 0, v201 = 0, v202 = 0, v203 = 0, v204 = 0, v205 = 0;
        int v206 = 0, cr20 = 0, v207 = 0, v208 = 0, v209 = 0, v210 = 0, v211 = 0, v212 = 0, v213 = 0, cr21 = 0, v214 = 0, v215 = 0, v216 = 0, v217 = 0;
        int v218 = 0, v219 = 0, v220 = 0, v221 = 0, v222 = 0, v223 = 0, v224 = 0, v225 = 0, v226 = 0, v227 = 0, v228 = 0, v229 = 0, v230 = 0, v231 = 0;
        int v232 = 0, v233 = 0, v234 = 0, v235 = 0, cr22 = 0, v236 = 0, v237 = 0, v238 = 0, v239 = 0, cr23 = 0, v240 = 0, v241 = 0, v242 = 0, v243 = 0;
        int v244 = 0, v245 = 0, v246 = 0, v247 = 0, v248 = 0, v249 = 0, v250 = 0, v251 = 0, v252 = 0, v253 = 0, v254 = 0, v255 = 0, v256 = 0, v257 = 0;
        int v258 = 0, v259 = 0, v260 = 0, v261 = 0, cr24 = 0, v262 = 0, v263 = 0, v264 = 0, v265 = 0, v266 = 0, v267 = 0, v268 = 0, cr25 = 0, cr26 = 0;
        int v269 = 0, v270 = 0, v271 = 0, cr27 = 0, cr28 = 0, v272 = 0, v273 = 0, v274 = 0, v275 = 0, v276 = 0, v277 = 0, v278 = 0, cr29 = 0, cr30 = 0;
        int v279 = 0, v280 = 0, v281 = 0, v282 = 0, v283 = 0, v284 = 0, cr31 = 0, cr32 = 0, v285 = 0, v286 = 0, v287 = 0, v288 = 0, v289 = 0, v290 = 0;
        int v291 = 0, v292 = 0, v293 = 0, v294 = 0, v295 = 0, cr33 = 0, v296 = 0, v297 = 0, v298 = 0, v299 = 0, v300 = 0, v301 = 0, v302 = 0, v303 = 0;
        int v304 = 0, v305 = 0, v306 = 0, v307 = 0, v308 = 0, v309 = 0, v310 = 0, v311 = 0, v312 = 0, v313 = 0, v314 = 0, v315 = 0, v316 = 0, v317 = 0;
        int v318 = 0, v319 = 0, v320 = 0, v321 = 0, v322 = 0, v323 = 0, v324 = 0, v325 = 0, v326 = 0, v327 = 0, v328 = 0, v329 = 0, v330 = 0, v331 = 0;
        int v332 = 0, v333 = 0, v334 = 0, v335 = 0, v336 = 0, v337 = 0, v338 = 0, v339 = 0, v340 = 0, v341 = 0, v342 = 0, v343 = 0, v344 = 0, v345 = 0;
        int v346 = 0, v347 = 0, v348 = 0, v349 = 0, v350 = 0, v351 = 0, v352 = 0, v353 = 0, v354 = 0, v355 = 0, v356 = 0, v357 = 0, v358 = 0, v359 = 0;
        int v360 = 0, v361 = 0, v362 = 0, v363 = 0, v364 = 0, v365 = 0, v366 = 0, v367 = 0, v368 = 0, v369 = 0, v370 = 0, v371 = 0, v372 = 0, v373 = 0;
        int v374 = 0, v375 = 0, v376 = 0, v377 = 0, v378 = 0, v379 = 0, v380 = 0, v381 = 0, v382 = 0, v383 = 0, cr34 = 0, v384 = 0, v385 = 0, v386 = 0;
        int v387 = 0, v388 = 0, v389 = 0, v390 = 0, v391 = 0, v392 = 0, v393 = 0, v394 = 0;
        double x1 = 0, x2 = 0, x3 = 0, x4 = 0, x5 = 0, x6 = 0, x7 = 0, x8 = 0;
        int sp = Enter(496);
        v1 = kt_state();
        v2 = I32(v1);
        if ((uint)v2 <= 6U)
        {
            switch (v2)
            {
                case 0:
                    goto L_8AAD4;
                case 1:
                    v7 = I32(v1 + 4);
                    if (v7 == 1)
                    {
                        v211 = v1 + 260;
                        v212 = 0;
                        v213 = 0x2B0D9C;
                        goto L_8D028;
                    }
                    if (v7 != 2) goto L_8AAD4;
                    v8 = 0;
                    goto L_8AB48;
                case 2:
                    kt_hint_screen(v1);
                    goto L_8AAD4;
                case 3:
                    v21 = I32(v1 + 4);
                    if ((uint)v21 > 5U) goto L_8AAD4;
                    switch (v21)
                    {
                        case 0:
                            goto L_8AAD4;
                        case 1:
                            v70 = v1 + 368;
                            v71 = 500;
                            tex_addref(I32(v1 + 260));
                            v72 = spr_create_from_tex(I32(v1 + 260), 500, 1);
                            spr_set_wrap_u(v72, 1);
                            spr_set_wrap_v(v72, 1);
                            spr_set_rect(v72, 0, 0, 1280, 720);
                            spr_set_src(v72, 0, 0, 1280, 720);
                            spr_set_colour(v72, 255, 255, 255, 255);
                            W32(v1 + 364, v72);
                            do
                            {
                                v73 = spr_create_from_tex(I32(v1 + 260), 499, 1);
                                spr_set_wrap_u(v73, 1);
                                spr_set_wrap_v(v73, 1);
                                spr_set_rect(v73, 450, (short)v71, 377, 49);
                                spr_set_src(v73, 0, v71 + 226 & 0xFFFF, 377, 49);
                                spr_set_colour(v73, 255, 255, 255, 255);
                                v74 = v71 + 49;
                                W32(v70, v73);
                                v70 = v70 + 4;
                                v71 = v74;
                            } while ((v74 & 0xFFFF) != 696);
                            v75 = v1 + 384;
                            v76 = 500;
                            do
                            {
                                v77 = spr_create_from_tex(I32(v1 + 260), 498, 1);
                                spr_set_wrap_u(v77, 1);
                                spr_set_wrap_v(v77, 1);
                                spr_set_rect(v77, 450, (short)v76, 377, 49);
                                spr_set_src(v77, 377, v76 + 226 & 0xFFFF, 377, 49);
                                spr_set_colour(v77, 255, 255, 255, 0);
                                v78 = v76 + 49;
                                W32(v75, v77);
                                v75 = v75 + 4;
                                v76 = v78;
                            } while ((v78 & 0xFFFF) != 696);
                            v79 = snd_bgm_is(0x255218);
                            if ((v79 & 0xFF) == 0)
                            {
                                snd_stop_kind(1, 0);
                            }
                            scr_fade_colour(0, 0, 0, 255);
                            scr_fade_b(350, 20);
                            kt_set_state(-1, 2, -1);
                            goto L_8AAD4;
                        case 2:
                            v63 = scr_fade_not_2();
                            if ((v63 & 0xFF) == 0) goto L_8AAD4;
                            v64 = I32(v1 + 16);
                            W32(v1 + 68, v64);
                            W32(v1 + 64, 0);
                            W32(v1 + 52, 0);
                            W32(v1 + 56, 0);
                            W32(v1 + 60, 0);
                            W32(v1 + v64 * 4 + 52, 255);
                            v65 = snd_bgm_is(0x255218);
                            if ((v65 & 0xFF) == 0)
                            {
                                snd_play(0, 0x255218, 1, 1, 0, 0);
                            }
                            kt_set_state(-1, 3, -1);
                            goto L_8AAD4;
                        case 3:
                            v66 = I32(v1 + 68);
                            v67 = pad_pressed(0);
                            v68 = pad_confirm_mask();
                            if ((v67 & v68) == 0) goto L_8DA84;
                            v69 = 0;
                            do
                            {
                                if (v66 != v69)
                                {
                                    v220 = v69 + 1;
                                    spr_hide(I32(v1 + v220 * 4 + 364));
                                    v221 = v69 * 4;
                                    v69 = v220;
                                    spr_hide(I32(v1 + v221 + 384));
                                    goto L_8B810;
                                }
                                v69 = v66 + 1;
                            L_8B810:;
                            } while (v69 <= 3);
                            W32(v1 + 16, I32(v1 + 68));
                            snd_play_auto(0x2548A8, 2, 4, 0, 1);
                            kt_set_state(-1, 4, -1);
                            goto L_8AAD4;
                        case 4:
                            goto L_8B6CC;
                        case 5:
                            goto L_8AA58;
                    }
                    Leave(496); return;
                case 4:
                    goto L_8AB84;
                case 5:
                    kt_rules_screen(v1);
                    goto L_8AAD4;
                case 6:
                    kt_card_list_screen(v1);
                    goto L_8AAD4;
            }
            Leave(496); return;
        L_8AA58:;
            v3 = scr_fade_not_3();
            if ((v3 & 0xFF) != 0)
            {
                v4 = v1 + 364;
                v5 = 0;
                do
                {
                    spr_delete(I32(v4));
                    cr1 = Cmp(v5, 8);
                    W32(v4, 0);
                    v5 = v5 + 1;
                    v4 = v4 + 4;
                } while ((cr1 & 2) == 0);
                tex_release_sub(I32(v1 + 260));
                v6 = I32(v1 + 16);
                if (v6 == 1)
                {
                    kt_set_state(5, 1, 0);
                    goto L_8AAD4;
                }
                if (v6 <= 1)
                {
                    if (v6 != 0) goto L_8AAD4;
                    kt_set_state(4, 1, 0);
                    goto L_8AAD4;
                }
                if (v6 == 2)
                {
                    kt_set_state(6, 1, 0);
                    goto L_8AAD4;
                }
                if (v6 == 3)
                {
                    kt_set_state(2, 1, 0);
                }
            }
        }
        L_8AAD4:;
        Leave(496);
        return;
        L_8AB3C:;
        cr2 = Cmp(v8, 96);
        v8 = v8 + 4;
        if ((cr2 & 2) != 0)
        {
            tex_unload(I32(v1 + 260));
            tex_unload(I32(v1 + 264));
            tex_unload(I32(v1 + 272));
            tex_unload(I32(v1 + 352));
            tex_unload(I32(v1 + 356));
            load_spinner_close();
            kt_set_state(3, 1, 0);
            goto L_8AAD4;
        }
        L_8AB48:;
        v9 = tex_is_ready(I32(v1 + v8 + 260));
        if ((v9 & 0xFF) != 0) goto L_8AB3C;
        goto L_8AAD4;
        L_8AB84:;
        v10 = kt_game();
        v11 = I32(v1 + 4);
        if ((uint)v11 <= 5U)
        {
            switch (v11)
            {
                case 0:
                    goto L_8AB9C;
                case 1:
                    goto L_8AD9C;
                case 2:
                    v59 = scr_fade_not_2();
                    if ((v59 & 0xFF) == 0) goto L_8AB9C;
                    W32(v1 + 44, 0);
                    W32(v1 + 52, 0);
                    W32(v10 + 8, 20);
                    W32(v10 + 4, 0);
                    v60 = I32(v1 + 24);
                    W32(v10 + 28, 0);
                    W32(v10 + 24, v60);
                    snd_play(0, 0x255228, 1, 1, 0, 0);
                    kt_set_state(-1, 3, 1);
                    goto L_8AB9C;
                case 3:
                    v61 = I32(v1 + 8);
                    if ((uint)v61 > 37U) goto L_8BF00;
                    switch (v61)
                    {
                        case 0: case 32:
                            goto L_8BF00;
                        case 1:
                            goto L_8C1F8;
                        case 2:
                            v202 = cutin_state();
                            if (v202 != 0) goto L_8BF00;
                            v203 = snd_voice_playing(v202);
                            if ((v203 & 0xFF) != 0) goto L_8BF00;
                            W32(v10 + 1316, 1);
                            draw_board();
                            dlg_set_title(2445880);
                            dlg_set_pos(40, 32);
                            dlg_set_colour(0, 255, 255, 255, 255);
                            dlg_set_colour(1, 255, 64, 64, 255);
                            dlg_open(4, 120);
                            kt_set_state(-1, -1, 3);
                            goto L_8BF00;
                        case 3:
                            v206 = dlg_state();
                            if (v206 != 0) goto L_8BF00;
                            goto L_8CF2C;
                        case 4:
                            v204 = pad_pressed(0);
                            if ((v204 & 0x8000) == 0) goto L_8E4FC;
                            dlg_set_title(0x255258);
                            dlg_set_line(1, 0x255288);
                            dlg_set_line(2, 0x255298);
                            dlg_open(2, 0);
                            kt_set_state(-1, -1, 5);
                            goto L_8BF00;
                        case 5:
                            goto L_8CF10;
                        case 6:
                            goto L_8C680;
                        case 7:
                            goto L_8CD24;
                        case 8:
                            v186 = voice_set_name(0x2552C8);
                            if (v186 < 0) goto L_8BF00;
                            v187 = 0;
                            W32(v1 + 44, I32(v1 + 44) + 1);
                            W32(3171820, 0);
                            W32(0x3065E8, 0);
                            AchMatchStart();
                            deck_build(0);
                            deck_build(1);
                            capture_queue_clear();
                            do
                            {
                                v188 = deck_draw(0);
                                hand_add(0, v188);
                                v189 = deck_draw(1);
                                hand_add(1, v189);
                                cr18 = Cmp(v187, 4);
                                v187 = v187 + 1;
                            } while ((cr18 & 2) == 0);
                            v190 = v10 + 88;
                            v191 = 0;
                            v192 = 325;
                            do
                            {
                                v193 = v190;
                                v194 = I32(v190 + 12);
                                if (v194 != 0)
                                {
                                    v195 = (short)v192;
                                    v192 = v192 + 160;
                                    spr_set_rect(v194, v195, 389, 150, 211);
                                    spr_set_alpha(I32(v193 + 12), 0);
                                    spr_centre_pivot(I32(v193 + 12), 0);
                                    spr_show(I32(v193 + 12));
                                }
                                cr19 = Cmp(v191, 4);
                                v190 = v190 + 20;
                                v191 = v191 + 1;
                            } while ((cr19 & 2) == 0);
                            W32(v1 + 12, 0);
                            kt_set_state(-1, -1, 9);
                            goto L_8BF00;
                        case 9:
                            v196 = voice_is_loading();
                            if ((v196 & 0xFF) != 0) goto L_8BF00;
                            kt_set_state(-1, -1, 10);
                            goto L_8BF00;
                        case 10:
                            v166 = I32(v1 + 12);
                            v167 = v166 / 5;
                            v168 = v167 * 4;
                            if (v166 == v168 + v167)
                            {
                                if (v167 <= 4)
                                {
                                    spr_get_pos(I32(v168 + v167 * 16 + v10 + 100), sp + 112, sp + 114);
                                    anim_move(I32(v168 + v167 * 16 + v10 + 100), (short)U16(sp + 112), (short)(U16(sp + 114) + 100), 0, 40, 0);
                                    anim_scale(I32(v168 + v167 * 16 + v10 + 100), 255, 0, 40, 0);
                                    v166 = I32(v1 + 12);
                                }
                            }
                            if (v166 > 150)
                            {
                                cutin_start(1);
                                W32(v1 + 12, 0);
                                kt_set_state(-1, -1, 11);
                                goto L_8BF00;
                            }
                            W32(v1 + 12, v166 + 1);
                            goto L_8BF00;
                        case 11:
                            v169 = I32(v1 + 12) + 1;
                            W32(v1 + 12, v169);
                            if (v169 <= 89) goto L_8BF00;
                            v170 = v10 + 64;
                            spr_set_layer(I32(v170 + 36), 435);
                            spr_set_layer(I32(v170 + 56), 436);
                            spr_set_layer(I32(v170 + 76), 437);
                            spr_set_layer(I32(v170 + 96), 438);
                            spr_set_layer(I32(v170 + 116), 439);
                            anim_move(I32(v170 + 36), 100, 520, 0, 30, 0);
                            anim_move(I32(v170 + 56), 140, 440, 0, 30, 0);
                            anim_move(I32(v170 + 76), 100, 360, 0, 30, 0);
                            anim_move(I32(v170 + 96), 140, 280, 0, 30, 0);
                            anim_move(I32(v170 + 116), 100, 200, 0, 30, 0);
                            anim_fade(I32(v170 + 36), 30, 0.5, 0.5);
                            anim_fade(I32(v170 + 56), 30, 0.5, 0.5);
                            anim_fade(I32(v170 + 76), 30, 0.5, 0.5);
                            anim_fade(I32(v170 + 96), 30, 0.5, 0.5);
                            anim_fade(I32(v170 + 116), 30, 0.5, 0.5);
                            kt_set_state(-1, -1, 12);
                            goto L_8BF00;
                        case 12:
                            v198 = v10 + 64;
                            v199 = anim_fade_busy(I32(v198 + 36));
                            if (v199 == 1) goto L_8BF00;
                            v200 = I32(v198 + 36);
                            W32(v10 + 12, 0);
                            W32(v10 + 4, 1);
                            spr_set_scale(v200, 0.75, 0.75);
                            title_set_timer(120);
                            kt_set_state(-1, -1, 2);
                            goto L_8BF00;
                        case 13:
                            v201 = pad_pressed(0);
                            if ((v201 & 0x8000) == 0)
                            {
                                v377 = pad_pressed(0);
                                v378 = pad_confirm_mask();
                                if ((v377 & v378) != 0)
                                {
                                    v379 = I32(v10 + 20);
                                    v380 = I32(v10 + (v379 * 40 + I32(v10 + 16) * 200) + 316);
                                    if (v380 == 0) goto L_8EF3C;
                                    if (v380 == 5) goto L_8EF3C;
                                    if (v380 == 6) goto L_8EF3C;
                                }
                                v381 = pad_pressed(0);
                                v382 = pad_cancel_mask();
                                if ((v381 & v382) == 0) goto L_8EFA4;
                                v383 = 0;
                                do
                                {
                                    spr_set_colour(I32(v383 + v10 + 100), 255, 255, 255, 255);
                                    cr34 = Cmp(v383, 80);
                                    v383 = v383 + 20;
                                } while ((cr34 & 2) == 0);
                                voice_stop();
                                draw_range_preview(0, 0, 0, 0, 0);
                                W32(v10 + 1316, 1);
                                draw_board();
                                draw_cursor_glow();
                                W32(v10 + 4, 1);
                                title_set_timer(120);
                                kt_set_state(-1, -1, 4);
                                snd_play_auto(0x254AE8, 2, 4, 0, 1);
                                goto L_8BF00;
                            }
                            dlg_set_title(0x255258);
                            dlg_set_line(1, 0x255288);
                            dlg_set_line(2, 0x255298);
                            dlg_open(2, 0);
                            kt_set_state(-1, -1, 14);
                            goto L_8BF00;
                        case 14:
                            v165 = dlg_result();
                            if (v165 == 0) goto L_8BF00;
                            cutin_clear();
                            v139 = dlg_result();
                            if (v139 != 1) goto L_8C300;
                            kt_set_state(-1, -1, 13);
                            goto L_8BF00;
                        case 15:
                            goto L_8CB28;
                        case 16:
                            goto L_8CAF4;
                        case 17:
                            v180 = voice_is_loading();
                            if ((v180 & 0xFF) != 0) goto L_8BF00;
                            goto L_8CB00;
                        case 18:
                            v171 = snd_voice_playing(v10);
                            if ((v171 & 0xFF) == 0) goto L_8E83C;
                            v172 = pad_pressed(0);
                            v173 = pad_cancel_mask();
                            if ((v172 & v173) == 0) goto L_8BF00;
                            voice_stop();
                            goto L_8BF00;
                        case 19:
                            v174 = cutin_state();
                            if (v174 != 0) goto L_8BF00;
                            v175 = capture_cutin_step();
                            if (v175 != 0) goto L_8BF00;
                            v176 = board_count_free();
                            if (v176 <= 0) goto L_8E908;
                            W32(v10 + 1316, 1);
                            draw_board();
                            dlg_set_title(2446040);
                            dlg_set_pos(40, 32);
                            dlg_set_colour(0, 255, 255, 255, 255);
                            dlg_set_colour(1, 255, 255, 64, 255);
                            dlg_open(3, 120);
                            kt_set_state(-1, -1, 20);
                            goto L_8BF00;
                        case 20:
                            W32(v10 + 1316, 1);
                            draw_board();
                            v177 = dlg_state();
                            if (v177 != 0) goto L_8BF00;
                            kt_set_state(-1, -1, 21);
                            goto L_8BF00;
                        case 21:
                            v178 = capture_cutin_step();
                            if (v178 != 0) goto L_8BF00;
                            v179 = board_count_free();
                            if (v179 <= 0) goto L_8E908;
                            ai_choose_move();
                            kt_set_state(-1, -1, 22);
                            goto L_8BF00;
                        case 22:
                            board_random_free_cell();
                            v140 = I32(v10 + 12);
                            v141 = board_can_capture(1);
                            if (v141 == 1)
                            {
                                card_voice_pick(I32(v10 + v140 * 20 + 212), 1);
                                cutin_start(3);
                            }
                            board_place_card(1);
                            W32(v10 + 312, 1);
                            draw_board();
                            draw_cell_overlays();
                            kt_set_state(-1, -1, 23);
                            goto L_8BF00;
                        case 23:
                            v142 = voice_is_playing();
                            if ((v142 & 0xFF) != 0) goto L_8BF00;
                            v143 = deck_draw(1);
                            if (v143 >= 0)
                            {
                                hand_add(1, v143);
                                W32(v10 + 188, 1);
                                hand_hide(1);
                            }
                            kt_set_state(-1, -1, 24);
                            goto L_8BF00;
                        case 24:
                            v144 = capture_cutin_step();
                            if (v144 != 0) goto L_8BF00;
                            v145 = board_count_free();
                            if (v145 <= 0) goto L_8E908;
                            v146 = I32(v10 + 100);
                            W32(v10 + 12, v144);
                            spr_set_scale(v146, 0.75, 0.75);
                            title_set_timer(120);
                            W32(v10 + 1316, 1);
                            draw_board();
                            kt_set_state(-1, -1, 2);
                            goto L_8BF00;
                        case 25:
                            v147 = voice_set_name(0x2552F8);
                            if (v147 < 0) goto L_8BF00;
                            kt_set_state(-1, -1, 26);
                            goto L_8BF00;
                        case 26:
                            goto L_8C4CC;
                        case 27:
                            goto L_8C54C;
                        case 28:
                            v161 = I32(v10 + 8) + 1;
                            W32(v10 + 8, v161);
                            if (v161 <= 120) goto L_8BF00;
                            goto L_8C2A8;
                        case 29:
                            v162 = capture_queue_count();
                            if (v162 != 0) goto L_8E9A0;
                            snd_play_auto(0x2548A8, 2, 4, 0, 1);
                            autosave_start(0);
                            kt_set_state(-1, -1, 31);
                            goto L_8BF00;
                        case 30:
                            goto L_8C29C;
                        case 31:
                            goto L_8C2BC;
                        case 33: case 34:
                            goto L_8BEEC;
                        case 35:
                            goto L_8C2E4;
                        case 36:
                            board_reset_all();
                            W32(v10 + 4, 0);
                            W32(v10 + 8, 20);
                            W32(v10 + 28, 1);
                            W32(v10 + 64, 1);
                            hand_hide(0);
                            W32(v10 + 312, 1);
                            draw_board();
                            draw_cell_overlays();
                            kt_set_state(-1, -1, 7);
                            goto L_8BF00;
                        case 37:
                            board_reset_all();
                            W32(v10 + 4, 0);
                            W32(v10 + 8, 20);
                            W32(v10 + 28, 1);
                            W32(v10 + 64, 1);
                            hand_hide(0);
                            W32(v10 + 312, 1);
                            draw_board();
                            draw_cell_overlays();
                            kt_set_state(-1, 4, 0);
                            goto L_8BF00;
                    }
                    Leave(496); return;
                case 4:
                    scr_fade_colour(0, 0, 0, 255);
                    scr_fade_a(350, 20);
                    kt_set_state(-1, 5, -1);
                    goto L_8AB9C;
                case 5:
                    v80 = scr_fade_not_3();
                    if ((v80 & 0xFF) == 0) goto L_8AB9C;
                    v81 = kt_game();
                    v82 = 0;
                    do
                    {
                        v83 = 0;
                        v84 = v82 * 20 + v81 + 2848;
                        do
                        {
                            v85 = v84;
                            v86 = I32(v84);
                            if (v86 != 0)
                            {
                                spr_delete(v86);
                                W32(v85, 0);
                            }
                            v87 = v84 - 100;
                            v88 = I32(v87);
                            if (v88 != 0)
                            {
                                txt_delete(v88);
                                W32(v87, 0);
                            }
                            v89 = v84 - 200;
                            cr5 = Cmp(v83, 4);
                            v84 = v84 + 4;
                            v83 = v83 + 1;
                            W32(v89, 0);
                        } while ((cr5 & 2) == 0);
                        cr6 = Cmp(v82, 4);
                        v82 = v82 + 1;
                    } while ((cr6 & 2) == 0);
                    v90 = kt_game();
                    v91 = 0;
                    do
                    {
                        v92 = 0;
                        v93 = v91 * 20 + v90 + 2948;
                        do
                        {
                            v94 = v93;
                            v95 = I32(v93);
                            if (v95 != 0)
                            {
                                spr_delete(v95);
                                W32(v94, 0);
                            }
                            cr7 = Cmp(v92, 4);
                            v93 = v93 + 4;
                            v92 = v92 + 1;
                        } while ((cr7 & 2) == 0);
                        cr8 = Cmp(v91, 4);
                        v91 = v91 + 1;
                    } while ((cr8 & 2) == 0);
                    v96 = v1 + 364;
                    hand_clear_thunk(0);
                    v97 = 0;
                    hand_clear_thunk(1);
                    board_free(0);
                    sprites_free();
                    do
                    {
                        v98 = I32(v96);
                        if (v98 != 0)
                        {
                            spr_delete(v98);
                            W32(v96, 0);
                        }
                        cr9 = Cmp(v97, 11);
                        v96 = v96 + 4;
                        v97 = v97 + 1;
                    } while ((cr9 & 2) == 0);
                    v99 = 0;
                    tex_release_sub(I32(v1 + 272));
                    tex_release_sub(I32(v1 + 276));
                    tex_release_sub(I32(v1 + 280));
                    tex_release_sub(I32(v1 + 288));
                    tex_release_sub(I32(v1 + 352));
                    tex_release_sub(I32(v1 + 356));
                    do
                    {
                        tex_release_sub(I32(v99 + v1 + 292));
                        cr10 = Cmp(v99, 56);
                        v99 = v99 + 4;
                    } while ((cr10 & 2) == 0);
                    kt_set_state(3, 1, 0);
                    goto L_8AB9C;
            }
            Leave(496); return;
        }
        L_8AB9C:;
        v12 = kt_game();
        if (U8(v12 + 32) != 0)
        {
            v207 = snd_play(0, v12 + 32, 3, 3, 0, 1);
            if (v207 < 0) goto L_8ABB0;
            W8(v12 + 32, 0);
        }
        L_8ABB0:;
        v13 = kt_game();
        v14 = v13 + 3048;
        v15 = I32(v14 + 4);
        if (v15 == 3)
        {
            v215 = voice_is_loading();
            if ((v215 & 0xFF) != 0) goto L_8AD20;
            W32(v14 + 4, 4);
            goto L_8AD20;
        }
        if (v15 > 3)
        {
            if (v15 == 5)
            {
                v222 = anim_fade_busy(I32(v14 + 16));
                if (v222 == 1) goto L_8AD20;
                W32(v14 + 4, 99);
                goto L_8AD20;
            }
            if (v15 < 5) goto L_8D0A4;
            if (v15 != 99) goto L_8AD20;
            v16 = I32(v14 + 16);
            if (v16 != 0)
            {
                spr_delete(v16);
            }
            v17 = I32(v14 + 12);
            if (v17 != 0)
            {
                tex_release_sub(v17);
                tex_release(I32(v14 + 12));
            }
            v18 = I32(v14 + 20);
            if (v18 != 0)
            {
                spr_delete(v18);
            }
            v19 = I32(v14 + 24);
            if (v19 != 0)
            {
                spr_delete(v19);
            }
            v20 = I32(v14 + 28);
            if (v20 != 0)
            {
                spr_delete(v20);
            }
            W32(v14 + 28, 0);
            W32(v14, 0);
            W32(v14 + 4, 0);
            W32(v14 + 8, 0);
            W32(v14 + 12, 0);
            W32(v14 + 16, 0);
            W32(v14 + 20, 0);
            W32(v14 + 24, 0);
            scr_fade_hide();
        }
        else
        {
            if (v15 == 1) goto L_8D18C;
            if (v15 == 2)
            {
                v240 = tex_is_ready(I32(v14 + 12));
                if ((v240 & 0xFF) == 0) goto L_8AD20;
                tex_addref(I32(v14 + 12));
                v241 = spr_create_from_tex(I32(v14 + 12), 408, 1);
                W32(v14 + 16, v241);
                spr_set_wrap_u(v241, 1);
                spr_set_wrap_v(I32(v14 + 16), 1);
                spr_set_colour(I32(v14 + 16), 255, 255, 255, 255);
                v242 = I32(v14);
                if ((uint)v242 > 9U) goto L_8D5B8;
                switch (v242)
                {
                    case 0:
                        goto L_8D5B8;
                    case 1:
                        goto L_8D54C;
                    case 2:
                        spr_set_rect(I32(v14 + 16), 540, 360, 960, 732);
                        spr_set_src(I32(v14 + 16), 0, 0, 960, 732);
                        spr_set_pivot(I32(v14 + 16), 434, 260);
                        anim_move(I32(v14 + 16), 640, 360, 0, 10, 0);
                        goto L_8D5B8;
                    case 3:
                        spr_set_rect(I32(v14 + 16), 140, 340, 960, 732);
                        spr_set_src(I32(v14 + 16), 0, 0, 960, 732);
                        spr_set_pivot(I32(v14 + 16), 477, 242);
                        anim_move(I32(v14 + 16), 640, 340, 0, 10, 0);
                        goto L_8D5B8;
                    case 4:
                        spr_set_rect(I32(v14 + 16), 540, 300, 960, 732);
                        spr_set_src(I32(v14 + 16), 0, 0, 960, 732);
                        v243 = I32(v14 + 16);
                        v244 = 475;
                        v245 = 190;
                        goto L_8D590;
                    case 5:
                        spr_set_rect(I32(v14 + 16), 240, 300, 960, 732);
                        spr_set_src(I32(v14 + 16), 0, 0, 960, 732);
                        v243 = I32(v14 + 16);
                        v244 = 477;
                        v245 = 243;
                        goto L_8D590;
                    case 6:
                        goto L_8D894;
                    case 7:
                        spr_set_rect(I32(v14 + 16), 590, 310, 960, 732);
                        spr_set_src(I32(v14 + 16), 0, 0, 960, 732);
                        v251 = I32(v14 + 16);
                        v252 = 492;
                        v253 = 185;
                        goto L_8D8D8;
                    case 8:
                        spr_set_rect(I32(v14 + 16), 240, 280, 960, 732);
                        spr_set_src(I32(v14 + 16), 0, 0, 960, 732);
                        spr_set_pivot(I32(v14 + 16), 503, 168);
                        anim_move(I32(v14 + 16), 640, 280, 0, 10, 0);
                        goto L_8D5B8;
                    case 9:
                        spr_set_rect(I32(v14 + 16), -560, 238, 710, 400);
                        spr_set_src(I32(v14 + 16), 288, 92, 604, 340);
                        spr_set_pivot(I32(v14 + 16), 150, 78);
                        anim_move(I32(v14 + 16), 150, 238, 0, 10, 0);
                        goto L_8D5B8;
                }
                Leave(496); return;
            }
        }
        L_8AD20:;
        v22 = kt_state();
        v23 = kt_game();
        v24 = v23 + 3080;
        v25 = I32(v24 + 4);
        if (v25 == 2) goto L_8CFBC;
        if (v25 == 3)
        {
            v216 = anim_fade_busy(I32(v24 + 12));
            if (v216 == 1) goto L_8AD4C;
            cutin_clear();
            goto L_8CFF8;
        }
        if (v25 == 1)
        {
            v26 = I32(v24);
            W32(v24 + 8, 0);
            if ((uint)v26 > 5U) goto L_8BCAC;
            switch (v26)
            {
                case 0:
                    goto L_8BCAC;
                case 1:
                    v100 = 244;
                    v94 = 0;
                    v101 = 0;
                    v102 = 512;
                    W32(v24 + 8, 90);
                    goto L_8BCAC;
                case 2:
                    v100 = 239;
                    v94 = 14;
                    v101 = 244;
                    v102 = 506;
                    W32(v24 + 8, 90);
                    goto L_8BCAC;
                case 3:
                    v100 = 238;
                    v94 = 15;
                    v101 = 483;
                    v102 = 506;
                    W32(v24 + 8, 90);
                    goto L_8BCAC;
                case 4:
                    goto L_8BC9C;
                case 5:
                    v100 = 238;
                    v94 = 520;
                    v101 = 249;
                    v102 = 495;
                    goto L_8BCAC;
            }
            Leave(496); return;
        }
        L_8AD4C:;
        dlg_step();
        goto L_8AAD4;
        L_8AD9C:;
        v27 = 0;
        tex_addref(I32(v1 + 272));
        tex_addref(I32(v1 + 276));
        tex_addref(I32(v1 + 280));
        tex_addref(I32(v1 + 288));
        tex_addref(I32(v1 + 352));
        tex_addref(I32(v1 + 356));
        do
        {
            tex_addref(I32(v27 + v1 + 292));
            cr3 = Cmp(v27, 56);
            v27 = v27 + 4;
        } while ((cr3 & 2) == 0);
        v28 = spr_create_from_tex(I32(v1 + 280), 500, 1);
        spr_set_wrap_u(v28, 1);
        spr_set_wrap_v(v28, 1);
        spr_set_rect(v28, 0, 0, 1280, 720);
        spr_set_src(v28, 0, 0, 1280, 720);
        spr_set_colour(v28, 255, 255, 255, 255);
        v29 = I32(v1 + 288);
        W32(v1 + 364, v28);
        v30 = spr_create_from_tex(v29, 490, 1);
        spr_set_wrap_u(v30, 1);
        spr_set_wrap_v(v30, 1);
        spr_set_rect(v30, 642, 360, 478, 720);
        spr_set_src(v30, 0, 0, 640, 964);
        spr_set_colour(v30, 255, 255, 255, 255);
        spr_set_scale(v30, 5.0, 5.0);
        spr_centre_pivot(v30, 0);
        v31 = I32(v1 + 272);
        W32(v1 + 368, v30);
        v32 = spr_create_from_tex(v31, 470, 0);
        spr_set_wrap_u(v32, 1);
        spr_set_wrap_v(v32, 1);
        spr_set_rect(v32, 105, 8, 1071, 136);
        spr_set_src(v32, 0, 0, 1071, 136);
        spr_set_colour(v32, 255, 255, 255, 255);
        v33 = I32(v1 + 272);
        W32(v1 + 372, v32);
        v34 = spr_create_from_tex(v33, 468, 0);
        spr_set_wrap_u(v34, 1);
        spr_set_wrap_v(v34, 0);
        spr_set_rect(v34, 193, 57, 375, 45);
        spr_set_src(v34, 570, 145, 153, 45);
        spr_set_colour(v34, 255, 255, 255, 255);
        v35 = I32(v1 + 272);
        W32(v1 + 376, v34);
        v36 = spr_create_from_tex(v35, 468, 0);
        spr_set_wrap_u(v36, 1);
        spr_set_wrap_v(v36, 0);
        spr_set_rect(v36, 713, 57, 375, 45);
        spr_set_src(v36, 570, 145, 153, 45);
        spr_set_colour(v36, 255, 255, 255, 255);
        v37 = I32(v1 + 272);
        W32(v1 + 380, v36);
        v38 = spr_create_from_tex(v37, 469, 0);
        spr_set_wrap_u(v38, 1);
        spr_set_wrap_v(v38, 0);
        spr_set_rect(v38, 183, 57, 20, 45);
        spr_set_src(v38, 534, 145, 20, 45);
        spr_set_colour(v38, 255, 255, 255, 255);
        v39 = I32(v1 + 272);
        W32(v1 + 384, v38);
        v40 = spr_create_from_tex(v39, 469, 0);
        spr_set_wrap_u(v40, 1);
        spr_set_wrap_v(v40, 0);
        spr_set_rect(v40, 1073, 57, 20, 45);
        spr_set_src(v40, 740, 145, 20, 45);
        spr_set_colour(v40, 255, 255, 255, 255);
        v41 = I32(v1 + 272);
        W32(v1 + 388, v40);
        v42 = spr_create_from_tex(v41, 469, 0);
        spr_set_wrap_u(v42, 1);
        spr_set_wrap_v(v42, 0);
        spr_set_rect(v42, 574, 44, 132, 66);
        v43 = kt_difficulty();
        if (v43 == 1)
        {
            spr_set_src(v42, 133, 136, 132, 66);
            goto L_8B2B0;
        }
        if (v43 <= 1)
        {
            if (v43 != 0) goto L_8B2B0;
            spr_set_src(v42, 0, 136, 132, 66);
            goto L_8B2B0;
        }
        if (v43 == 2)
        {
            spr_set_src(v42, 264, 136, 132, 66);
            goto L_8B2B0;
        }
        if (v43 == 3)
        {
            spr_set_src(v42, 396, 136, 132, 66);
        }
        L_8B2B0:;
        spr_set_colour(v42, 255, 255, 255, 255);
        v44 = I32(v1 + 272);
        W32(v1 + 392, v42);
        v45 = spr_create_from_tex(v44, 471, 0);
        spr_set_wrap_u(v45, 1);
        spr_set_wrap_v(v45, 1);
        spr_set_rect(v45, 558, 8, 164, 81);
        v46 = kt_difficulty();
        if (v46 == 1)
        {
            spr_set_src(v45, 447, 202, 164, 81);
            goto L_8B348;
        }
        if (v46 <= 1)
        {
            if (v46 != 0) goto L_8B348;
            spr_set_src(v45, 283, 202, 164, 81);
            goto L_8B348;
        }
        if (v46 == 2)
        {
            spr_set_src(v45, 611, 202, 164, 81);
            goto L_8B348;
        }
        if (v46 == 3)
        {
            spr_set_src(v45, 775, 202, 164, 81);
        }
        L_8B348:;
        v47 = 0;
        spr_set_colour(v45, 255, 255, 255, 255);
        v48 = I32(v1 + 272);
        W32(v1 + 396, v45);
        v49 = spr_create_from_tex(v48, 470, 0);
        v50 = 189;
        spr_set_wrap_u(v49, 1);
        spr_set_wrap_v(v49, 1);
        spr_set_rect(v49, 1100, 180, 135, 180);
        spr_set_src(v49, 140, 202, 135, 180);
        spr_set_colour(v49, 255, 255, 255, 255);
        v51 = I32(v1 + 272);
        W32(v1 + 400, v49);
        v52 = spr_create_from_tex(v51, 470, 0);
        spr_set_wrap_u(v52, 1);
        spr_set_wrap_v(v52, 1);
        spr_set_rect(v52, 1100, 375, 135, 180);
        spr_set_src(v52, 2, 202, 135, 180);
        spr_set_colour(v52, 255, 255, 255, 255);
        W32(v1 + 404, v52);
        W32(v1 + 408, 0);
        v53 = kt_game();
        L_8B4A8:;
        v54 = 1109;
        v55 = (short)v50;
        cr4 = Cmp(v47, 4);
        v56 = v47 * 20 + v53 + 2848;
        while (true)
        {
            v57 = scr_get_white_tex();
            v58 = spr_create_from_tex(v57, 469, 0);
            spr_set_wrap_u(v58, 1);
            spr_set_wrap_v(v58, 1);
            if ((cr4 & 2) != 0)
            {
                spr_set_rect(v58, (short)v54, v55, 22, 32);
                goto L_8B52C;
            }
            spr_set_rect(v58, (short)v54, v55, 22, 31);
        L_8B52C:;
            spr_set_src(v58, 0, 0, 8, 8);
            spr_set_colour(v58, 255, 255, 255, 255);
            W32(v56, v58);
            W32(v56 - 200, 0);
            W32(v56 - 100, 0);
            v56 = v56 + 4;
            if ((short)v54 == 1205)
            {
                cr20 = Cmp(v47, 4);
                v47 = v47 + 1;
                if ((cr20 & 2) != 0) goto L_8D320;
                v50 = v50 + 33;
                goto L_8B4A8;
            }
            v54 = v54 + 24;
        }
        L_8B6CC:;
        scr_fade_colour(0, 0, 0, 255);
        scr_fade_a(350, 20);
        v62 = I32(v1 + 16);
        if (v62 == 0) goto L_8DA2C;
        if (v62 == 3) goto L_8DA2C;
        L_8B708:;
        kt_set_state(-1, 5, -1);
        goto L_8AAD4;
        L_8BC9C:;
        v100 = 250;
        v94 = 517;
        v101 = 0;
        v102 = 516;
        L_8BCAC:;
        v103 = (short)v102;
        v104 = spr_create_from_tex(I32(v22 + 276), 380, 1);
        v105 = (short)v100;
        spr_set_wrap_u(v104, 1);
        v106 = v94 & 0xFFFF;
        spr_set_wrap_v(v104, 1);
        v107 = v101 & 0xFFFF;
        v108 = v102 & 0xFFFF;
        v109 = v100 & 0xFFFF;
        spr_set_rect(v104, 640, 360, v103, v105);
        spr_set_src(v104, v106, v107, v108, v109);
        spr_set_colour(v104, 255, 255, 255, 255);
        spr_centre_pivot(v104, 0);
        v110 = I32(v22 + 276);
        W32(v24 + 12, v104);
        v111 = spr_create_from_tex(v110, 379, 1);
        spr_set_wrap_u(v111, 1);
        spr_set_wrap_v(v111, 1);
        spr_set_rect(v111, 640, 360, v103, v105);
        spr_set_src(v111, v106, v107, v108, v109);
        spr_set_colour(v111, 255, 255, 255, 255);
        spr_centre_pivot(v111, 0);
        v112 = I32(v24);
        W32(v24 + 16, v111);
        if ((uint)(v112 - 1) <= 4U)
        {
            spr_set_alpha(v111, 255);
            anim_scale(I32(v24 + 16), 0, 0, 10, 0);
            spr_set_scale(I32(v24 + 16), 1.0, 1.0);
            anim_fade(I32(v24 + 16), 10, 2.0, 2.0);
        }
        W32(v24 + 4, 2);
        dlg_step();
        goto L_8AAD4;
        L_8BEEC:;
        v113 = I32(v10 + 8) + 1;
        W32(v10 + 8, v113);
        if (v113 > 120)
        {
            dlg_set_title(0x2553B0);
            dlg_set_line(1, 0x2553C8);
            dlg_set_line(2, 0x255298);
            dlg_open(2, 0);
            kt_set_state(-1, -1, 35);
        }
        L_8BF00:;
        v114 = kt_state();
        v115 = I32(v114 + 48) + 1;
        W32(v114 + 48, v115);
        if (v115 <= 240) goto L_8DA40;
        x1 = 0.800000011920929;
        W32(v114 + 48, 0);
        L_8BF24:;
        draw_board_quads(x1);
        v94 = 0;
        v116 = kt_game();
        v117 = v116 + 312;
        if (I32(v117 + 28) == 0) goto L_8AB9C;
        do
        {
            v118 = 0;
            v119 = v94 * 200;
            do
            {
                v120 = v117 + (v118 * 40 + v119) + 4;
                v121 = I32(v120);
                if ((uint)v121 <= 6U)
                {
                    switch (v121)
                    {
                        case 0:
                            goto L_8BFA8;
                        case 1: case 2:
                            v122 = v120 + 24;
                            v123 = 0;
                            do
                            {
                                v124 = v122;
                                v125 = I32(v122);
                                v122 = v122 + 4;
                                spr_set_corner_colour(v125, 0, 255, 192, 192, 0);
                                spr_set_corner_colour(I32(v124), 1, 255, 192, 192, 0);
                                spr_set_corner_colour(I32(v124), 2, 255, 192, 192, 192);
                                spr_set_corner_colour(I32(v124), 3, 255, 192, 192, 192);
                                spr_show(I32(v124));
                                cr13 = Cmp(v123, 3);
                                v123 = v123 + 1;
                            } while ((cr13 & 2) == 0);
                            goto L_8BFD8;
                        case 3: case 4:
                            v130 = v120 + 24;
                            v131 = 0;
                            do
                            {
                                v132 = v130;
                                v133 = I32(v130);
                                v130 = v130 + 4;
                                spr_set_corner_colour(v133, 0, 255, 255, 192, 0);
                                spr_set_corner_colour(I32(v132), 1, 255, 255, 192, 0);
                                spr_set_corner_colour(I32(v132), 2, 255, 255, 192, 192);
                                spr_set_corner_colour(I32(v132), 3, 255, 255, 192, 192);
                                spr_show(I32(v132));
                                cr15 = Cmp(v131, 3);
                                v131 = v131 + 1;
                            } while ((cr15 & 2) == 0);
                            goto L_8BFD8;
                        case 5: case 6:
                            v126 = v120 + 24;
                            v127 = 0;
                            do
                            {
                                v128 = v126;
                                v129 = I32(v126);
                                v126 = v126 + 4;
                                spr_set_corner_colour(v129, 0, 192, 192, 255, 0);
                                spr_set_corner_colour(I32(v128), 1, 192, 192, 255, 0);
                                spr_set_corner_colour(I32(v128), 2, 192, 192, 255, 192);
                                spr_set_corner_colour(I32(v128), 3, 192, 192, 255, 192);
                                spr_show(I32(v128));
                                cr14 = Cmp(v127, 3);
                                v127 = v127 + 1;
                            } while ((cr14 & 2) == 0);
                            goto L_8BFD8;
                    }
                    Leave(496); return;
                L_8BFA8:;
                    spr_hide(I32(v120 + 24));
                    spr_hide(I32(v120 + 28));
                    spr_hide(I32(v120 + 32));
                    spr_hide(I32(v120 + 36));
                }
            L_8BFD8:;
                cr11 = Cmp(v118, 4);
                v118 = v118 + 1;
            } while ((cr11 & 2) == 0);
            cr12 = Cmp(v94, 4);
            v94 = v94 + 1;
        } while ((cr12 & 2) == 0);
        goto L_8AB9C;
        L_8C1F8:;
        v134 = I32(v10 + 8) - 1;
        W32(v10 + 8, v134);
        if (v134 <= 0)
        {
            v264 = I32(v1 + 372);
            v265 = 0;
            W32(v10 + 8, 0);
            spr_show(v264);
            spr_show(I32(v1 + 376));
            spr_show(I32(v1 + 380));
            spr_show(I32(v1 + 384));
            spr_show(I32(v1 + 388));
            spr_show(I32(v1 + 392));
            spr_show(I32(v1 + 396));
            spr_show(I32(v1 + 400));
            spr_show(I32(v1 + 404));
            v266 = kt_game();
            v102 = v266;
            board_free(0);
            v267 = kt_game();
            v101 = v267 + 312;
            do
            {
                v268 = 0;
                cr25 = Cmp(v265, 4);
                cr26 = Cmp(v265, 0);
                v269 = v265 * 200 + v101 - 168;
                do
                {
                    if ((cr25 & 4) == 0)
                    {
                        v286 = scr_get_white_tex();
                        v287 = spr_create_from_tex(v286, 480, 0);
                        spr_set_wrap_u(v287, 1);
                        spr_set_wrap_v(v287, 1);
                        spr_set_src(v287, 0, 0, 32, 32);
                        spr_set_corner_colour(v287, 0, 192, 192, 255, 0);
                        spr_set_corner_colour(v287, 1, 192, 192, 255, 0);
                        spr_set_corner_colour(v287, 2, 192, 192, 255, 128);
                        spr_set_corner_colour(v287, 3, 192, 192, 255, 128);
                        W32(v269 + 196, v287);
                    }
                    if ((cr26 & 2) == 0)
                    {
                        v270 = scr_get_white_tex();
                        v271 = spr_create_from_tex(v270, 480, 0);
                        spr_set_wrap_u(v271, 1);
                        spr_set_wrap_v(v271, 1);
                        spr_set_src(v271, 0, 0, 32, 32);
                        spr_set_corner_colour(v271, 0, 192, 192, 255, 0);
                        spr_set_corner_colour(v271, 1, 192, 192, 255, 0);
                        spr_set_corner_colour(v271, 2, 192, 192, 255, 128);
                        spr_set_corner_colour(v271, 3, 192, 192, 255, 128);
                        W32(v269, v271);
                    }
                    cr27 = Cmp(v268, 4);
                    v269 = v269 + 40;
                    v268 = v268 + 1;
                } while ((cr27 & 2) == 0);
                cr28 = Cmp(v265, 5);
                v265 = v265 + 1;
            } while ((cr28 & 2) == 0);
            v272 = 0;
            do
            {
                v273 = 0;
                v100 = v272 * 200;
                do
                {
                    v274 = scr_get_white_tex();
                    v275 = spr_create_from_tex(v274, 480, 0);
                    v276 = v101 + (v273 * 40 + v100);
                    spr_set_wrap_u(v275, 1);
                    spr_set_wrap_v(v275, 1);
                    spr_set_src(v275, 0, 0, 32, 32);
                    spr_set_corner_colour(v275, 0, 192, 192, 255, 0);
                    spr_set_corner_colour(v275, 1, 192, 192, 255, 0);
                    spr_set_corner_colour(v275, 2, 192, 192, 255, 128);
                    spr_set_corner_colour(v275, 3, 192, 192, 255, 128);
                    W32(v276 + 36, v275);
                    v277 = scr_get_white_tex();
                    v278 = spr_create_from_tex(v277, 480, 0);
                    spr_set_wrap_u(v278, 1);
                    spr_set_wrap_v(v278, 1);
                    spr_set_src(v278, 0, 0, 32, 32);
                    spr_set_corner_colour(v278, 0, 192, 192, 255, 0);
                    spr_set_corner_colour(v278, 1, 192, 192, 255, 0);
                    spr_set_corner_colour(v278, 2, 192, 192, 255, 128);
                    spr_set_corner_colour(v278, 3, 192, 192, 255, 128);
                    cr29 = Cmp(v273, 4);
                    W32(v276 + 40, v278);
                    v273 = v273 + 1;
                } while ((cr29 & 2) == 0);
                cr30 = Cmp(v272, 4);
                v272 = v272 + 1;
            } while ((cr30 & 2) == 0);
            v279 = 0;
            draw_board_quads(1.0);
            do
            {
                v280 = 0;
                v281 = v279 * 36 + v102 + 2324;
                do
                {
                    v282 = scr_get_white_tex();
                    v283 = spr_create_from_tex(v282, 470, 0);
                    spr_set_wrap_u(v283, 1);
                    spr_set_wrap_v(v283, 1);
                    spr_set_rect(v283, 0, 0, 150, 211);
                    spr_set_src(v283, 0, 0, 32, 32);
                    spr_set_colour(v283, 255, 255, 255, 48);
                    v284 = v281;
                    cr31 = Cmp(v280, 8);
                    v281 = v281 + 4;
                    v280 = v280 + 1;
                    W32(v284, v283);
                } while ((cr31 & 2) == 0);
                cr32 = Cmp(v279, 8);
                v279 = v279 + 1;
            } while ((cr32 & 2) == 0);
            v285 = I32(v10 + 4);
            W32(v10 + 8, 0);
            if (v285 != 0)
            {
                kt_set_state(-1, -1, 2);
                v134 = I32(v10 + 8);
                x2 = 0.800000011920929;
                goto L_8C238;
            }
            W32(v10 + 28, 1);
            kt_set_state(-1, -1, 7);
            v134 = I32(v10 + 8);
            x2 = 0.800000011920929;
            goto L_8C238;
        }
        W64(sp + 384, (long)v134);
        x2 = (float)((float)((float)((float)(double)I64(sp + 384) * 4.199999809265137) / 20.0) + 0.800000011920929);
        L_8C238:;
        v135 = I32(v1 + 368);
        spr_set_pos(v135, 642, (short)((20 - v134) * 50 / 20 + 360));
        spr_set_scale(v135, x2, x2);
        spr_centre_pivot(v135, 0);
        goto L_8BF00;
        L_8C29C:;
        v136 = dlg_state();
        if (v136 != 0) goto L_8BF00;
        L_8C2A8:;
        kt_set_state(-1, -1, 29);
        goto L_8BF00;
        L_8C2BC:;
        v137 = autosave_busy();
        if ((v137 & 0xFF) != 0) goto L_8BF00;
        L_8C2D0:;
        kt_set_state(-1, -1, 33);
        goto L_8BF00;
        L_8C2E4:;
        v138 = dlg_result();
        if (v138 == 0) goto L_8BF00;
        cutin_clear();
        v139 = dlg_result();
        if (v139 == 1)
        {
            kt_set_state(-1, -1, 36);
            goto L_8BF00;
        }
        L_8C300:;
        if (v139 != 2) goto L_8BF00;
        kt_set_state(-1, -1, 37);
        goto L_8BF00;
        L_8C4CC:;
        v148 = voice_is_loading();
        if ((v148 & 0xFF) != 0) goto L_8BF00;
        v149 = kt_difficulty();
        if (v149 <= 1)
        {
            dlg_set_title(0x255328);
            goto L_8C4F0;
        }
        dlg_set_title(0x255308);
        L_8C4F0:;
        dlg_set_pos(32, 32);
        dlg_set_colour(0, 255, 255, 255, 255);
        dlg_set_colour(1, 255, 255, 255, 255);
        dlg_open(4, 120);
        kt_set_state(-1, -1, 27);
        goto L_8BF00;
        L_8C54C:;
        v150 = dlg_state();
        if (v150 != 0) goto L_8BF00;
        v151 = voice_is_playing();
        v152 = 0;
        v153 = 0;
        v154 = 0;
        if ((v151 & 0xFF) != 0) goto L_8BF00;
        L_8C574:;
        v155 = 0;
        v101 = v154 * 200;
        L_8C57C:;
        v156 = v155 * 40 + v101;
        v157 = I32(v156 + v10 + 316);
        if (v157 == 2) goto L_8DE80;
        if (v157 > 2) goto L_8DE68;
        if (v157 == 1)
        {
            v289 = kt_difficulty();
            if (v289 <= 1) goto L_8DE80;
            v152 = v152 + I32(I32(v156 + v10 + 328) + 4);
        }
        L_8C5B0:;
        cr16 = Cmp(v155, 4);
        v155 = v155 + 1;
        if ((cr16 & 2) == 0) goto L_8C57C;
        cr17 = Cmp(v154, 4);
        v154 = v154 + 1;
        if ((cr17 & 2) == 0) goto L_8C574;
        v158 = v152 + I32(0x3065E8);
        v159 = v153 + I32(3171820);
        AchMatchEnd(v158, v159);
        W32(3171820, 0);
        W32(0x3065E8, 0);
        W32(v10 + 8, 0);
        if (v158 <= v159)
        {
            cutin_start(5);
            kt_set_state(-1, -1, 34);
            goto L_8BF00;
        }
        MatchWon();
        cutin_start(4);
        v160 = capture_queue_count();
        if (v160 <= 0) goto L_8C2D0;
        kt_set_state(-1, -1, 28);
        goto L_8BF00;
        L_8C680:;
        v163 = I32(v10 + 8) - 1;
        W32(v10 + 8, v163);
        if (v163 <= 0) goto L_8E974;
        L_8C694:;
        v164 = I32(v1 + 368);
        W64(sp + 384, (long)v163);
        x3 = (float)(double)I64(sp + 384);
        spr_set_rect(v164, 642, (short)(410 - v163 * 6), 478, 720);
        spr_set_scale(v164, (float)((float)((float)(x3 * 0.699999988079071) / 20.0) + 0.800000011920929), 0.800000011920929);
        spr_set_rotation(v164, (float)((float)(x3 * -0.3700000047683716) / 20.0), 0.0, 0.0);
        spr_centre_pivot(v164, 0);
        W32(v10 + 312, 1);
        draw_board();
        goto L_8BF00;
        L_8CAF4:;
        if (I32(v10 + 3052) != 0) goto L_8BF00;
        L_8CB00:;
        kt_set_state(-1, -1, 18);
        goto L_8BF00;
        L_8CB28:;
        v181 = voice_is_loading();
        if ((v181 & 0xFF) != 0) goto L_8BF00;
        v182 = kt_game();
        v183 = I32(v10 + 20);
        v184 = v182 + 3048;
        v185 = I32(v10 + (v183 * 40 + I32(v10 + 16) * 200) + 320);
        if (v185 == 19)
        {
            W32(v184, 5);
            goto L_8CB98;
        }
        if (v185 > 19)
        {
            if (v185 == 90)
            {
                W32(v184, 7);
                goto L_8CB98;
            }
            if (v185 > 90)
            {
                if (v185 == 112)
                {
                    W32(v184, 8);
                    goto L_8CB98;
                }
                if (v185 != 116) goto L_8CB98;
                W32(v184, 9);
                goto L_8CB98;
            }
            if (v185 != 83) goto L_8CB98;
            W32(v184, 6);
            goto L_8CB98;
        }
        if (v185 == 7)
        {
            W32(v184, 2);
            goto L_8CB98;
        }
        if (v185 > 7)
        {
            if (v185 == 11)
            {
                W32(v184, 3);
                goto L_8CB98;
            }
            if (v185 != 15) goto L_8CB98;
            W32(v184, 4);
            goto L_8CB98;
        }
        if (v185 == 3)
        {
            W32(v184, 1);
        }
        L_8CB98:;
        W32(v184 + 28, 0);
        W32(v184 + 4, 1);
        W32(v184 + 8, 0);
        W32(v184 + 12, 0);
        W32(v184 + 16, 0);
        W32(v184 + 20, 0);
        W32(v184 + 24, 0);
        scr_fade_colour(0, 0, 0, 160);
        scr_fade_out(411);
        kt_set_state(-1, -1, 16);
        goto L_8BF00;
        L_8CD24:;
        v163 = I32(v10 + 8) + 1;
        W32(v10 + 8, v163);
        if (v163 <= 19) goto L_8C694;
        v197 = I32(v10 + 4);
        v163 = 20;
        W32(v10 + 8, 20);
        if (v197 == 1) goto L_8E988;
        L_8CD4C:;
        if (v197 == 2)
        {
            kt_set_state(-1, -1, 13);
            v163 = I32(v10 + 8);
            goto L_8C694;
        }
        if (v197 != 0) goto L_8C694;
        kt_set_state(-1, -1, 8);
        v163 = I32(v10 + 8);
        goto L_8C694;
        L_8CF10:;
        v205 = dlg_result();
        if (v205 == 0) goto L_8BF00;
        cutin_clear();
        v139 = dlg_result();
        if (v139 != 1) goto L_8C300;
        L_8CF2C:;
        kt_set_state(-1, -1, 4);
        goto L_8BF00;
        L_8CFBC:;
        v208 = I32(v24 + 8);
        if (v208 <= 0) goto L_8AD4C;
        v209 = v208 - 1;
        W32(v24 + 8, v209);
        if (v209 > 0) goto L_8AD4C;
        v210 = I32(v24);
        if (v210 == 2)
        {
            anim_move(I32(v24 + 12), 640, 160, 0, 20, 0);
            anim_scale(I32(v24 + 12), 0, 0, 20, 0);
            W32(v24 + 4, 3);
            dlg_step();
            goto L_8AAD4;
        }
        if (v210 == 3)
        {
            anim_move(I32(v24 + 12), 640, 560, 0, 20, 0);
            anim_scale(I32(v24 + 12), 0, 0, 20, 0);
            W32(v24 + 4, v210);
            dlg_step();
            goto L_8AAD4;
        }
        if (v210 != 1) goto L_8AD4C;
        cutin_clear();
        L_8CFF8:;
        dlg_step();
        goto L_8AAD4;
        L_8D014:;
        cr21 = Cmp(v212, 24);
        v213 = v213 + 36;
        v211 = v211 + 4;
        v212 = v212 + 1;
        if ((cr21 & 2) != 0)
        {
            load_spinner_open(0);
            kt_set_state(-1, 2, -1);
            goto L_8AAD4;
        }
        L_8D028:;
        if (I32(v211) != 0) goto L_8D014;
        v214 = tex_load(v213, 15);
        W32(v211, v214);
        goto L_8D014;
        L_8D0A4:;
        v217 = I32(v14 + 8) + 1;
        W32(v14 + 8, v217);
        if (v217 <= 119) goto L_8AD20;
        v218 = voice_is_playing();
        if ((v218 & 0xFF) != 0) goto L_8AD20;
        v219 = I32(v14);
        if (v219 == 8)
        {
            anim_move(I32(v14 + 16), 1040, 280, 0, 20, 0);
            anim_scale(I32(v14 + 16), 0, 0, 20, 0);
            goto L_8D114;
        }
        if (v219 > 8)
        {
            if (v219 != 9) goto L_8D114;
            anim_scale(I32(v14 + 16), 0, 0, 15, 0);
            anim_fade(I32(v14 + 16), 15, 5.0, 5.0);
            goto L_8D114;
        }
        if (v219 >= 1)
        {
            anim_scale(I32(v14 + 16), 0, 0, 15, 0);
            anim_fade(I32(v14 + 16), 15, 4.0, 4.0);
        }
        L_8D114:;
        W32(v14 + 8, 0);
        W32(v14 + 4, 5);
        goto L_8AD20;
        L_8D18C:;
        v223 = I32(v14);
        if ((uint)v223 <= 9U)
        {
            switch (v223)
            {
                case 0:
                    goto L_8D1F0;
                case 1:
                    v225 = tex_load(0x2553E0, 16);
                    W32(v14 + 12, v225);
                    goto L_8D1F0;
                case 2:
                    v226 = tex_load(0x255400, 16);
                    W32(v14 + 12, v226);
                    goto L_8D1F0;
                case 3:
                    v227 = tex_load(0x255420, 16);
                    W32(v14 + 12, v227);
                    goto L_8D1F0;
                case 4:
                    v228 = tex_load(0x255440, 16);
                    W32(v14 + 12, v228);
                    goto L_8D1F0;
                case 5:
                    v229 = tex_load(0x255460, 16);
                    W32(v14 + 12, v229);
                    goto L_8D1F0;
                case 6:
                    v230 = tex_load(0x255480, 16);
                    W32(v14 + 12, v230);
                    goto L_8D1F0;
                case 7:
                    v231 = tex_load(0x2554A0, 16);
                    W32(v14 + 12, v231);
                    goto L_8D1F0;
                case 8:
                    v232 = tex_load(0x2554C0, 16);
                    W32(v14 + 12, v232);
                    goto L_8D1F0;
                case 9:
                    goto L_8D1DC;
            }
            Leave(496); return;
        L_8D1DC:;
            v224 = tex_load(0x2554E0, 16);
            W32(v14 + 12, v224);
        }
        L_8D1F0:;
        if (I32(v14 + 12) == 0) goto L_8AD20;
        W32(v14 + 4, 2);
        goto L_8AD20;
        L_8D320:;
        v233 = kt_game();
        v94 = 0;
        v101 = 384;
        while (true)
        {
            v234 = 1109;
            v235 = (short)v101;
            cr22 = Cmp(v94, 4);
            v236 = v94 * 20 + v233 + 2948;
            while (true)
            {
                v237 = scr_get_white_tex();
                v238 = spr_create_from_tex(v237, 469, 0);
                spr_set_wrap_u(v238, 1);
                spr_set_wrap_v(v238, 1);
                if ((cr22 & 2) != 0)
                {
                    spr_set_rect(v238, (short)v234, v235, 22, 32);
                    goto L_8D3B4;
                }
                spr_set_rect(v238, (short)v234, v235, 22, 31);
            L_8D3B4:;
                spr_set_src(v238, 0, 0, 8, 8);
                spr_set_colour(v238, 255, 255, 255, 255);
                v239 = v236;
                v236 = v236 + 4;
                W32(v239, v238);
                if ((short)v234 == 1205) goto L_8D42C;
                v234 = v234 + 24;
            }
        L_8D42C:;
            cr23 = Cmp(v94, 4);
            v94 = v94 + 1;
            if ((cr23 & 2) != 0) goto L_8D440;
            v101 = v101 + 33;
        }
        L_8D440:;
        sprites_create();
        scr_fade_colour(0, 0, 0, 255);
        scr_fade_b(350, 20);
        kt_set_state(-1, 2, -1);
        goto L_8AB9C;
        L_8D54C:;
        spr_set_rect(I32(v14 + 16), 440, 300, 960, 732);
        spr_set_src(I32(v14 + 16), 0, 0, 960, 732);
        v243 = I32(v14 + 16);
        v244 = 472;
        v245 = 198;
        L_8D590:;
        spr_set_pivot(v243, v244, v245);
        anim_move(I32(v14 + 16), 640, 300, 0, 10, 0);
        L_8D5B8:;
        v246 = scr_get_white_tex();
        v247 = spr_create_from_tex(v246, 409, 1);
        W32(v14 + 20, v247);
        spr_set_wrap_u(v247, 1);
        spr_set_wrap_v(I32(v14 + 20), 1);
        spr_set_rect(I32(v14 + 20), 0, 160, 1280, 400);
        spr_set_src(I32(v14 + 20), 0, 0, 32, 32);
        spr_set_colour(I32(v14 + 20), 0, 0, 0, 255);
        v248 = scr_get_white_tex();
        v249 = spr_create_from_tex(v248, 407, 1);
        W32(v14 + 24, v249);
        spr_set_wrap_u(v249, 1);
        spr_set_wrap_v(I32(v14 + 24), 1);
        spr_set_rect(I32(v14 + 24), 0, 160, 1280, 400);
        spr_set_src(I32(v14 + 24), 0, 0, 32, 32);
        spr_set_colour(I32(v14 + 24), 255, 255, 255, 255);
        anim_scale(I32(v14 + 24), 0, 0, 8, 0);
        v250 = spr_create_plain(fn_kt_screen_clip, 410);
        W32(v14 + 28, v250);
        W32(v14 + 4, 3);
        goto L_8AD20;
        L_8D894:;
        spr_set_rect(I32(v14 + 16), 590, 310, 960, 732);
        spr_set_src(I32(v14 + 16), 160, 0, 960, 732);
        v251 = I32(v14 + 16);
        v252 = 481;
        v253 = 230;
        L_8D8D8:;
        spr_set_pivot(v251, v252, v253);
        anim_move(I32(v14 + 16), 640, 310, 0, 10, 0);
        goto L_8D5B8;
        L_8DA2C:;
        snd_stop_kind(1, 20);
        goto L_8B708;
        L_8DA40:;
        if (v115 > 119)
        {
            x4 = 80.0;
            x5 = 100.0;
            v254 = (240 - v115) / 3;
            goto L_8DA64;
        }
        x4 = 80.0;
        x5 = 100.0;
        v254 = v115 / 3;
        L_8DA64:;
        W64(sp + 384, (long)v254);
        x1 = (float)((float)((float)(double)I64(sp + 384) + x4) / x5);
        goto L_8BF24;
        L_8DA84:;
        v255 = pad_repeat(0, 0);
        if ((v255 & 16) == 0)
        {
            v262 = pad_repeat(0, 0);
            if ((v262 & 64) == 0) goto L_8DAB4;
            v263 = v66 + 1;
            v66 = v263 % 4;
            goto L_8DAB4;
        }
        v256 = v66 + 3;
        v66 = v256 % 4;
        L_8DAB4:;
        if (I32(v1 + 68) != v66)
        {
            W32(v1 + v66 * 4 + 52, 255);
            W32(v1 + 68, v66);
            snd_play_auto(0x2548C0, 2, 4, 0, 1);
        }
        v257 = v1 + 52;
        v258 = 0;
        do
        {
            v259 = I32(v257);
            if (v259 > 0)
            {
                if (I32(v1 + 68) != v258)
                {
                    v260 = v259 - 16;
                    W32(v257, v260);
                    v261 = v260;
                    if (v260 <= 0)
                    {
                        v261 = 0;
                        goto L_8DB3C;
                    }
                    if (v260 > 254)
                    {
                        v261 = 255;
                    }
                L_8DB3C:;
                    v259 = v261;
                    W32(v257, v261);
                }
                spr_set_alpha(I32(v257 + 332), v259 & 0xFF);
            }
            cr24 = Cmp(v258, 3);
            v257 = v257 + 4;
            v258 = v258 + 1;
        } while ((cr24 & 2) == 0);
        goto L_8AAD4;
        L_8DE68:;
        if (v157 == 3)
        {
            v288 = kt_difficulty();
            if (v288 <= 1) goto L_8DE78;
            v153 = v153 + I32(I32(v156 + v10 + 328) + 4);
            goto L_8C5B0;
        }
        if (v157 != 4) goto L_8C5B0;
        L_8DE78:;
        v153 = v153 + 1;
        goto L_8C5B0;
        L_8DE80:;
        v152 = v152 + 1;
        goto L_8C5B0;
        L_8E4FC:;
        v290 = v10 + 64;
        v291 = pad_pressed(0);
        v292 = pad_confirm_mask();
        if ((v291 & v292) != 0)
        {
            v293 = v10 + 100;
            v294 = I32(v10 + 12);
            v295 = 0;
            do
            {
                if (v294 != v295)
                {
                    spr_set_colour(I32(v293), 128, 128, 128, 255);
                    v294 = I32(v10 + 12);
                }
                cr33 = Cmp(v295, 4);
                v293 = v293 + 20;
                v295 = v295 + 1;
            } while ((cr33 & 2) == 0);
            spr_set_scale(I32(v290 + v294 * 20 + 36), 0.75, 0.75);
            v296 = I32(v10 + 12);
            card_voice_pick(I32(v290 + v296 * 20 + 24), 0);
            draw_range_preview(0, 2, I32(v10 + 12), 0, 0);
            draw_range_preview(0, 1, I32(v10 + 12), 4, 2);
            W32(v10 + 1316, 1);
            draw_board();
            draw_cursor_glow();
            W32(v10 + 4, 2);
            W32(v10 + 16, 4);
            W32(v10 + 20, 2);
            snd_play_auto(0x2552B0, 2, 4, 0, 1);
            kt_set_state(-1, -1, 13);
            goto L_8BF00;
        }
        v297 = I32(v10 + 12);
        v298 = pad_repeat(0, 0);
        v299 = 0x66660000;
        v300 = v297 + 1;
        if ((v298 & 16) == 0)
        {
            v309 = pad_repeat(0, 0);
            if ((v309 & 64) == 0) goto L_8E698;
            v299 = 0x66660000;
            v300 = v297 + 4;
        }
        v301 = (MulHi(v300, v299 | 26215) >> 1) - (v300 >> 31);
        v297 = v300 - v301 * 5;
        L_8E698:;
        v302 = I32(v10 + 12);
        if (v297 == v302)
        {
            v303 = v290;
            x6 = 0.75;
            goto L_8E78C;
        }
        v303 = v290;
        spr_set_layer(I32(v290 + v302 * 20 + 36), v302 + 435);
        v304 = I32(v10 + 12);
        spr_set_scale(I32(v290 + v304 * 20 + 36), 0.5, 0.5);
        W32(v10 + 12, v297);
        spr_set_layer(I32(v290 + v297 * 20 + 36), 435);
        v305 = I32(v10 + 12);
        x6 = 0.75;
        spr_set_scale(I32(v290 + v305 * 20 + 36), 0.75, 0.75);
        snd_play_auto(0x2548C0, 2, 4, 0, 1);
        title_set_timer(120);
        L_8E78C:;
        v306 = title_blink_counter();
        v307 = title_half_timer();
        W64(sp + 384, (long)v306);
        x7 = F64(sp + 384);
        W64(sp + 384, (long)v307);
        v308 = I32(v10 + 12);
        x8 = (float)(x6 - (float)((float)((float)(double)Bits(x7) * 0.10000000149011612) / (float)(double)I64(sp + 384)));
        spr_set_scale(I32(v303 + v308 * 20 + 36), x8, x8);
        goto L_8BF00;
        L_8E83C:;
        v310 = deck_draw(0);
        if (v310 < 0) goto L_8E8B4;
        if (v310 == 83) goto L_8F1DC;
        if (v310 > 83)
        {
            if (v310 == 116) goto L_8F1DC;
            if (v310 > 116)
            {
                if (v310 > 125) goto L_8E878;
                snd_play(-1, 0x254B70, 2, 2, 0, 1);
                goto L_8E898;
            }
            if (v310 == 90) goto L_8F1DC;
            if (v310 != 112) goto L_8E878;
            goto L_8F1DC;
        }
        if (v310 == 11) goto L_8F1DC;
        if (v310 > 11) goto L_8F1CC;
        if (v310 == 3) goto L_8F1DC;
        if (v310 == 7) goto L_8F1DC;
        L_8E878:;
        snd_play(-1, 0x254B80, 2, 2, 0, 1);
        L_8E898:;
        hand_add(0, v310);
        W32(v10 + 64, 1);
        hand_hide(0);
        L_8E8B4:;
        W32(v10 + 312, 1);
        draw_board();
        kt_set_state(-1, -1, 19);
        goto L_8BF00;
        L_8E908:;
        kt_set_state(-1, -1, 25);
        goto L_8BF00;
        L_8E974:;
        v197 = I32(v10 + 4);
        v163 = 0;
        W32(v10 + 8, 0);
        if (v197 != 1) goto L_8CD4C;
        L_8E988:;
        kt_set_state(-1, -1, 2);
        v163 = I32(v10 + 8);
        goto L_8C694;
        L_8E9A0:;
        v311 = capture_queue_pop();
        if (v311 < 0) goto L_8C2D0;
        card_owned_set(v311);
        AchSpoils();
        card_slot_to_record(v311, sp + 116, sp + 120);
        W8(sp + 128, -127);
        v312 = I32(sp + 116);
        W8(sp + 129, 121);
        W8(sp + 130, 0);
        v313 = v312 * 196 + 2812120;
        strcat(sp + 128, v313 + 36);
        v314 = I32(sp + 120);
        if ((v314 & 1) != 0)
        {
            v369 = strlen(sp + 128);
            v370 = 0x255338;
            goto L_8ED80;
        }
        if ((v314 & 2) != 0)
        {
            v369 = strlen(sp + 128);
            v370 = 0x255340;
            goto L_8ED80;
        }
        if ((v314 & 4) != 0)
        {
            v369 = strlen(sp + 128);
            v370 = 0x255348;
            goto L_8ED80;
        }
        if ((v314 & 8) != 0) goto L_8ED70;
        L_8EA44:;
        v315 = I32(v313 + 4);
        if (v315 == 1)
        {
            v362 = strlen(sp + 128);
            v363 = U8(0x255359);
            v364 = U8(2446170);
            v365 = U8(0x25535B);
            W8(v362 + (sp + 128), U8(0x255358));
            W8(v362 + (sp + 128) + 1, v363);
            W8(v362 + (sp + 128) + 2, v364);
            W8(v362 + (sp + 128) + 3, v365);
            v366 = U8(0x25535D);
            v367 = U8(0x25535E);
            v368 = U8(0x25535F);
            W8(v362 + (sp + 128) + 4, U8(0x25535C));
            W8(v362 + (sp + 128) + 5, v366);
            W8(v362 + (sp + 128) + 6, v367);
            W8(v362 + (sp + 128) + 7, v368);
            W8(v362 + (sp + 128) + 8, U8(0x255360));
            goto L_8EAFC;
        }
        if (v315 == 2)
        {
            v353 = strlen(sp + 128);
            v354 = U8(0x255369);
            v355 = U8(0x25536A);
            v356 = U8(0x25536B);
            W8(v353 + (sp + 128), U8(0x255368));
            W8(v353 + (sp + 128) + 1, v354);
            W8(v353 + (sp + 128) + 2, v355);
            W8(v353 + (sp + 128) + 3, v356);
            v357 = U8(0x25536D);
            v358 = U8(2446190);
            v359 = U8(0x25536F);
            W8(v353 + (sp + 128) + 4, U8(0x25536C));
            W8(v353 + (sp + 128) + 5, v357);
            W8(v353 + (sp + 128) + 6, v358);
            W8(v353 + (sp + 128) + 7, v359);
            v360 = U8(0x255370);
            v361 = U8(0x255371);
            W8(v353 + (sp + 128) + 10, U8(0x255372));
            W8(v353 + (sp + 128) + 8, v360);
            W8(v353 + (sp + 128) + 9, v361);
            goto L_8EAFC;
        }
        if (v315 == 3)
        {
            v343 = strlen(sp + 128);
            v344 = U8(0x255379);
            v345 = U8(0x25537A);
            v346 = U8(0x25537B);
            W8(v343 + (sp + 128), U8(0x255378));
            W8(v343 + (sp + 128) + 1, v344);
            W8(v343 + (sp + 128) + 2, v345);
            W8(v343 + (sp + 128) + 3, v346);
            v347 = U8(0x25537D);
            v348 = U8(0x25537E);
            v349 = U8(0x25537F);
            W8(v343 + (sp + 128) + 4, U8(0x25537C));
            W8(v343 + (sp + 128) + 5, v347);
            W8(v343 + (sp + 128) + 6, v348);
            W8(v343 + (sp + 128) + 7, v349);
            v350 = U8(0x255381);
            v351 = U8(2446210);
            v352 = U8(0x255383);
            W8(v343 + (sp + 128) + 8, U8(0x255380));
            W8(v343 + (sp + 128) + 9, v350);
            W8(v343 + (sp + 128) + 10, v351);
            W8(v343 + (sp + 128) + 11, v352);
            W8(v343 + (sp + 128) + 12, U8(0x255384));
            goto L_8EAFC;
        }
        if (v315 == 4)
        {
            v316 = strlen(sp + 128);
            v317 = U8(0x255389);
            v318 = U8(0x25538A);
            v319 = U8(0x25538B);
            W8(v316 + (sp + 128), U8(0x255388));
            W8(v316 + (sp + 128) + 1, v317);
            W8(v316 + (sp + 128) + 2, v318);
            W8(v316 + (sp + 128) + 3, v319);
            v320 = U8(0x25538D);
            v321 = U8(0x25538E);
            v322 = U8(0x25538F);
            W8(v316 + (sp + 128) + 4, U8(2446220));
            W8(v316 + (sp + 128) + 5, v320);
            W8(v316 + (sp + 128) + 6, v321);
            W8(v316 + (sp + 128) + 7, v322);
            v323 = U8(0x255391);
            v324 = U8(0x255392);
            v325 = U8(0x255393);
            W8(v316 + (sp + 128) + 8, U8(0x255390));
            W8(v316 + (sp + 128) + 9, v323);
            W8(v316 + (sp + 128) + 10, v324);
            W8(v316 + (sp + 128) + 11, v325);
            v326 = U8(0x255394);
            v327 = U8(0x255395);
            W8(v316 + (sp + 128) + 14, U8(2446230));
            W8(v316 + (sp + 128) + 12, v326);
            W8(v316 + (sp + 128) + 13, v327);
        }
        L_8EAFC:;
        v328 = strlen(sp + 128);
        v329 = U8(0x255399);
        v330 = U8(0x25539A);
        v331 = U8(0x25539B);
        W8(v328 + (sp + 128), U8(0x255398));
        W8(v328 + (sp + 128) + 1, v329);
        W8(v328 + (sp + 128) + 2, v330);
        W8(v328 + (sp + 128) + 3, v331);
        v332 = U8(0x25539D);
        v333 = U8(0x25539E);
        v334 = U8(0x25539F);
        W8(v328 + (sp + 128) + 4, U8(0x25539C));
        W8(v328 + (sp + 128) + 5, v332);
        W8(v328 + (sp + 128) + 6, v333);
        W8(v328 + (sp + 128) + 7, v334);
        v335 = U8(0x2553A1);
        v336 = U8(0x2553A2);
        v337 = U8(0x2553A3);
        W8(v328 + (sp + 128) + 8, U8(2446240));
        W8(v328 + (sp + 128) + 9, v335);
        W8(v328 + (sp + 128) + 10, v336);
        W8(v328 + (sp + 128) + 11, v337);
        v338 = U8(0x2553A5);
        v339 = U8(0x2553A6);
        v340 = U8(0x2553A7);
        W8(v328 + (sp + 128) + 12, U8(0x2553A4));
        W8(v328 + (sp + 128) + 15, v340);
        W8(v328 + (sp + 128) + 13, v338);
        W8(v328 + (sp + 128) + 14, v339);
        v341 = U8(2446250);
        v342 = U8(0x2553A9);
        W8(v328 + (sp + 128) + 16, U8(0x2553A8));
        W8(v328 + (sp + 128) + 18, v341);
        W8(v328 + (sp + 128) + 17, v342);
        dlg_set_title(sp + 128);
        dlg_set_pos(24, 32);
        dlg_set_colour(0, 255, 255, 255, 255);
        dlg_set_colour(1, 176, 176, 176, 255);
        dlg_open(4, 180);
        kt_set_state(-1, -1, 30);
        goto L_8BF00;
        L_8ED70:;
        v369 = strlen(sp + 128);
        v370 = 0x255350;
        L_8ED80:;
        v371 = v369 + (sp + 128);
        v372 = U8(v370 + 1);
        v373 = U8(v370 + 2);
        v374 = U8(v370 + 3);
        W8(v371, U8(v370));
        W8(v371 + 1, v372);
        W8(v371 + 2, v373);
        W8(v371 + 3, v374);
        v375 = U8(v370 + 4);
        v376 = U8(v370 + 5);
        W8(v371 + 6, U8(v370 + 6));
        W8(v371 + 4, v375);
        W8(v371 + 5, v376);
        goto L_8EA44;
        L_8EF3C:;
        v384 = I32(v10 + 12);
        v385 = board_can_capture(0);
        if (v385 == 1) goto L_8F0B0;
        board_place_card(0);
        W32(v10 + 312, 1);
        draw_board();
        draw_cell_overlays();
        draw_cursor_glow();
        kt_set_state(-1, -1, 18);
        L_8EF84:;
        snd_play_auto(0x2552B0, 2, 4, 0, 1);
        goto L_8BF00;
        L_8EFA4:;
        v386 = I32(v10 + 16);
        v387 = I32(v10 + 20);
        v388 = pad_pressed(0);
        if ((v388 & 16) == 0)
        {
            v392 = pad_pressed(0);
            if ((v392 & 64) == 0) goto L_8EFD0;
            if (v386 > 3) goto L_8EFD0;
            v386 = v386 + 1;
            goto L_8EFD0;
        }
        if (v386 > 0)
        {
            v386 = v386 - 1;
        }
        L_8EFD0:;
        v389 = pad_pressed(0);
        if ((v389 & 128) == 0)
        {
            v391 = pad_pressed(0);
            if ((v391 & 32) == 0) goto L_8EFF4;
            if (v387 > 3) goto L_8EFF4;
            v387 = v387 + 1;
            goto L_8EFF4;
        }
        if (v387 > 0)
        {
            v387 = v387 - 1;
        }
        L_8EFF4:;
        if (I32(v10 + 16) == v386)
        {
            if (I32(v10 + 20) == v387) goto L_8BF00;
        }
        snd_play_auto(0x2548C0, 2, 4, 0, 1);
        v390 = I32(v10 + 12);
        W32(v10 + 16, v386);
        W32(v10 + 20, v387);
        draw_range_preview(0, 1, v390, v386, v387);
        W32(v10 + 1316, 1);
        draw_board();
        draw_cursor_glow();
        goto L_8BF00;
        L_8F0B0:;
        card_voice_pick(I32(v384 * 20 + v10 + 88), 1);
        v393 = voice_enabled();
        if (v393 != 0)
        {
            cutin_start(2);
            board_place_card(0);
            W32(v10 + 312, v385);
            draw_board();
            draw_cell_overlays();
            draw_cursor_glow();
            goto L_8F130;
        }
        v394 = I32(v384 * 20 + v10 + 88);
        if (v394 == 19) goto L_8F230;
        if (v394 > 19)
        {
            if (v394 == 90) goto L_8F230;
            if (v394 > 90)
            {
                if (v394 == 112) goto L_8F230;
                if (v394 != 116) goto L_8F108;
                goto L_8F230;
            }
            if (v394 != 83) goto L_8F108;
            goto L_8F230;
        }
        if (v394 == 7) goto L_8F230;
        if (v394 > 7) goto L_8F220;
        if (v394 == 3) goto L_8F230;
        L_8F108:;
        cutin_start(2);
        board_place_card(0);
        W32(v10 + 312, 1);
        draw_board();
        draw_cell_overlays();
        draw_cursor_glow();
        L_8F130:;
        kt_set_state(-1, -1, 17);
        goto L_8EF84;
        L_8F1CC:;
        if (v310 != 15)
        {
            if (v310 != 19) goto L_8E878;
        }
        L_8F1DC:;
        snd_play(-1, 0x254B60, 2, 2, 0, 1);
        goto L_8E898;
        L_8F220:;
        if (v394 != 11)
        {
            if (v394 != 15) goto L_8F108;
        }
        L_8F230:;
        cutin_start(2);
        board_place_card(0);
        W32(v10 + 312, 1);
        draw_board();
        draw_cell_overlays();
        draw_cursor_glow();
        kt_set_state(-1, -1, 15);
        goto L_8EF84;
    }

    static void kt_exit_if_active()
    {
        if (I32(0x306300) == 0)
        {
            return;
        }
        kt_exit();
    }

    static void kt_create()
    {
        int v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0;
        v1 = mem_alloc(4824);
        W32(0x306300, v1);
        memset(v1, 0, 4824);
        v2 = kt_state();
        W32(v2 + 28, 2);
        W32(v2 + 16, 0);
        W32(v2 + 44, 0);
        v3 = flag_progress(12);
        if ((v3 & 0xFF) != 0)
        {
            W32(v2 + 28, 3);
        }
        v4 = cfg_get(74);
        W32(v2 + 24, v4);
        v5 = cfg_get(75);
        W32(v2 + 32, v5);
        W32(v2 + 48, 0);
        scr_fade_colour(0, 0, 0, 255);
        scr_fade_out(350);
        snd_preload(0x254B90, 3);
        snd_preload(0x254B80, 3);
        snd_preload(0x254B70, 3);
        snd_preload(0x254B60, 3);
        v6 = card_owned(0);
        if ((v6 & 0xFF) == 0)
        {
            cfg_set(76, 0x77777);
            cfg_set(77, 262080);
            cfg_set(78, 0x70000);
            cfg_set(79, 0);
        }
        kt_set_state(1, 1, 0);
    }
}
