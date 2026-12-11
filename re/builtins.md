# NeXAS built-ins used by Majikoi S

Built-ins are called by `CALL` (op 7) with `id & 0xFFFF` and `id >> 16` arguments. Arguments are listed in push order (first pushed first). The dispatcher is `sub_570B70` in MajikoiS.exe; *handler* is the function each case calls.

Names marked **high** are backed by both the handler and how the scripts use them; **medium** by usage; **low** are placeholders.

| id | name | args (i=int, s=string) | calls | scripts | handler | confidence | notes / sample |
|---|---|---|---|---|---|---|---|
| 427 | TagValue | ss | 117068 | 260 | sub_56B1C0 | medium | text, tag — value of a tag such as @v (voice id) in a string — e.g. `('One day, the attraction name', '@v')` |
| 90 | BeginMessage | i | 58534 | 260 | sub_57CA60 | medium | mode — before each message — e.g. `(0)` |
| 426 | PrepareMessageText | sii | 58534 | 260 | sub_56B330 | low | text, ?, ? — message pre-processing — e.g. `('One day, the attraction name', 3, 3)` |
| 425 | SetSpeaker | sii | 58534 | 260 | sub_56B3A0 | high | name, ?, ? — speaker shown in the name box; 'JP@Display' shows the part after @ — e.g. `('', 0, 1)` |
| 93 | ShowMessage | iiss | 58534 | 260 | sub_50D610 | high | window, faceStandId, ?, text — shows a message (text carries @v voice id); waits for a click — e.g. `(0, -1, '', 'One day, the attraction name')` |
| 252 | StandFade | iiiiii | 25570 | 237 | sub_546880 | medium | slot, time, curve, alpha%, ?, wait — e.g. `(50, 25, 3, 100, 0, 0)` |
| 226 | StandShow | iiiiiiiii | 24150 | 237 | sub_549B80 | high | slot, standId (stand.dat row), transition, time, ?, ?, r, g, b — shows a character — e.g. `(15, 20204, 2, 25, 1, 0, 100, 100, 100)` |
| 91 | WaitEffects |  | 14212 | 263 | sub_57C910 | medium | — waits for running effects / transitions  |
| 296 | LayersResetA | ii | 11720 | 263 | sub_58ACB0 | low | layer, ? — e.g. `(-1, 0)` |
| 233 | StandMotion | iiiiii | 11530 | 229 | sub_548EC0 | medium | slot, (mode<<16)/time, dx, dy, ?, wait — moves/jumps a character — e.g. `(13, 131102, 0, 10, 1, 0)` |
| 127 | ScreenEffectB | ii | 10079 | 261 | sub_50F100 | low | ?, ? — e.g. `(24, 0)` |
| 155 | fn_155 | iiii | 10013 | 261 | sub_50F6F0 | — |   |
| 141 | fn_141 | iiiiiiiiiiii | 10013 | 261 | sub_50E880 | — |   |
| 165 | ScreenEffectA | iii | 10013 | 261 | sub_50F5D0 | low | ?, ?, ? — e.g. `(50, 25, 0)` |
| 297 | LayerMove | iiiiii | 9039 | 261 | sub_58AB50 | high | layer, time, x, y, curve, wait — moves a layer (time in 1/100 s) — e.g. `(300, 0, 0)` |
| 109 | ScreenColor | iiiii | 8630 | 261 | sub_50BDB0 | low | ?, time, r, g, b — e.g. `(1, 0, 100, 100, 100)` |
| 232 | StandsResetA | ii | 8545 | 261 | sub_545EC0 | low | ?, ? — e.g. `(-1, 0)` |
| 383 | BgmFadeOut | ii | 7913 | 263 | sub_5114A0 | medium | time, ? — e.g. `(100, 0)` |
| 181 | ScreenShake | iiiii | 7179 | 155 | sub_510390 | low | time, ?, power, ?, ? — e.g. `(0, 1, 0, 0, 0)` |
| 243 | StandQuake | iiiiiii | 6882 | 208 | sub_547C40 | low | slot, ... — e.g. `(48, 50, 1, 10, 0, 0, 0)` |
| 395 | SePlay | isiiiiii | 6643 | 241 | sub_56F040 | high | channel, name, loop, fadeIn, ?, ?, volume, ? — plays a sound effect — e.g. `(0, 'SE_001', 0, 100, 0, 0, 100, 1)` |
| 396 | SeStop | iii | 6484 | 241 | sub_56ED30 | medium | channel, time, ? — e.g. `(0, 100, 0)` |
| 284 | LayerLoadImage | isiiiiiii | 6416 | 261 | sub_58C040 | high | layer, file.png, x, y, origin, ?, r, g, b — loads a picture into a layer — e.g. `(0, 'BG_241_00_1_Z.png', 0, 0, 4, 0, 100, 100, 100)` |
| 397 | SeVolume | iii | 6325 | 237 | sub_56EFE0 | low | channel, volume, time  |
| 398 | SeWait | iii | 6325 | 237 | sub_56EF70 | low | channel, ?, ?  |
| 318 | LayerFade | iiiiii | 4674 | 198 | sub_588C80 | high | layer, time, curve, alpha%, ?, wait — fades a layer — e.g. `(100, 0, 3, 100, 0, 0)` |
| 359 | LayerReset | i | 4626 | 261 | sub_58C4F0 | low | layer — e.g. `(0)` |
| 360 | LayerResetB | i | 4626 | 261 | sub_58C400 | low | layer — e.g. `(0)` |
| 384 | BgmVolume | ii | 3960 | 261 | sub_511650 | low | volume, time — e.g. `(0, 0)` |
| 387 | BgmWait | ii | 3934 | 260 | sub_5115C0 | low | ?, ?  |
| 382 | BgmPlay | iiiiiii | 3934 | 260 | sub_5117F0 | medium | bgmNo, volume, ?, ?, fade, ?, ? — starts background music — e.g. `(8, 100, 100, 0, 0, 100, 0)` |
| 306 | LayerRotate3D | iiiiii | 3265 | 131 | sub_589F10 | low | layer, time, ax, ay, curve, wait — e.g. `(104, 0, 180, 0, 0, 0)` |
| 277 | StandStopMotionA | i | 3240 | 226 | sub_5465E0 | low | slot — e.g. `(13)` |
| 278 | StandStopMotionB | i | 3240 | 226 | sub_546540 | low | slot — e.g. `(13)` |
| 301 | LayerScale | iiiiii | 3034 | 228 | sub_58A620 | medium | layer, time, x%, y%, curve, wait — e.g. `(104, 0, 200, 200, 0, 0)` |
| 229 | StandSwap | iiii | 2386 | 191 | sub_548FE0 | low | slotA, slotB, (mode<<16)/time, ? — e.g. `(29, 30, 131122, 1)` |
| 228 | StandHide | iiii | 2107 | 218 | sub_546150 | medium | slot (-1 all), ?, time, ? — removes characters — e.g. `(-1, 0, 15, 1)` |
| 329 | LayerClear | ii | 2100 | 157 | sub_587D70 | low | layer (-1 all), ? — e.g. `(100, 0)` |
| 98 | DebugError | si | 1082 | 4 | sub_50D1A0 | high | text, ? — error print — e.g. `('BG_027_02_1.pngが存在しません', 0)` |
| 295 | LayerLoadNmv | isiii | 1067 | 127 | sub_58AF30 | high | layer, file.nmv, x, y, flags — animation in a layer — e.g. `(100, '2009年5月.nmv', 0, 0, 17409)` |
| 254 | fn_254 | ii | 921 | 162 | sub_545E50 | — |  — e.g. `(50, 0)` |
| 353 | LayerFreeze | i | 904 | 137 | sub_588400 | low | layer — e.g. `(101)` |
| 354 | LayerUnfreeze | i | 904 | 137 | sub_5883C0 | low | layer — e.g. `(101)` |
| 177 | ScreenFlashA | iii | 850 | 232 | sub_510FA0 | low | time, alpha, ? — e.g. `(0, 0, 1)` |
| 178 | ScreenFlashB | iii | 850 | 232 | sub_510C00 | low | time, alpha, ? — e.g. `(0, 0, 0)` |
| 179 | ScreenTintA | iiiii | 849 | 93 | sub_510820 | low | time, r, g, b, ? — e.g. `(1, 255, 0, 0, 1)` |
| 180 | ScreenTintB | iiiii | 849 | 93 | sub_510440 | low | time, r, g, b, ? — e.g. `(10, 255, 255, 255, 1)` |
| 86 | ChoiceAdd | isi | 737 | 51 | sub_5900F0 | high | index, text, ? — e.g. `(0, 'Yoshitsune looks cute.', 0)` |
| 12 | ChoiceClear |  | 698 | 180 | sub_58D960 | medium | — before a set of choices  |
| 230 | StandChange | iiiiii | 634 | 128 | sub_549F00 | medium | slot, standId, ?, r, g, b — swaps a shown character's picture — e.g. `(50, 20410, 0, 100, 100, 100)` |
| 61 | JumpScript | siiiiiiiii | 627 | 260 | sub_58EF70 | high | file.bin, entry, ... — continues in another script — e.g. `('System.bin', 21, 99999, 99999, 99999, 99999, 99999, 99999, 99999, 99999)` |
| 5 | fn_005 | ii | 606 | 199 | sub_56A000 | — |  — e.g. `(830, 0)` |
| 309 | fn_309 | iiiiiii | 598 | 48 | sub_589A20 | — |  — e.g. `(101, 400, 16, 10, 50, 0, 0)` |
| 75 | fn_075 | i | 588 | 193 | sub_57CBD0 | — |  — e.g. `(1)` |
| 285 | LayerLoadSpm | isiiii | 469 | 51 | sub_58BE30 | high | layer, file.spm, animation, x, y, ? — sprite animation in a layer — e.g. `(201, 'SelectMenuTimeLimit.spm', 1, 395, 425, 1)` |
| 270 | fn_270 | i | 455 | 3 | sub_545820 | — |  — e.g. `(19177)` |
| 85 | fn_085 | i | 397 | 224 | sub_57CAE0 | — |  — e.g. `(0)` |
| 84 | fn_084 | iii | 397 | 224 | sub_57CB30 | — |  — e.g. `(0, -1, 1)` |
| 303 | LayerRotate | iiiii | 374 | 72 | sub_58A310 | medium | layer, time, degrees, curve, wait — e.g. `(102, 0, 180, 1, 0)` |
| 13 | fn_013 |  | 362 | 191 | sub_58D940 | — |   |
| 125 | fn_125 | ii | 329 | 109 | sub_50F240 | — |  — e.g. `(25, 0)` |
| 159 | fn_159 | ii | 329 | 109 | sub_50E0B0 | — |  — e.g. `(50, 0)` |
| 149 | fn_149 | iii | 329 | 109 | sub_50E4F0 | — |   |
| 151 | fn_151 | iii | 329 | 109 | sub_50E3E0 | — |   |
| 153 | fn_153 | iii | 329 | 109 | sub_50E2D0 | — |   |
| 170 | fn_170 | iiii | 329 | 109 | sub_50DB70 | — |  — e.g. `(50, 20, 1, 0)` |
| 172 | fn_172 | iiii | 329 | 109 | sub_50DA60 | — |   |
| 142 | fn_142 | ii | 329 | 109 | sub_50E7F0 | — |   |
| 144 | fn_144 | ii | 329 | 109 | sub_50E6F0 | — |   |
| 146 | fn_146 | ii | 329 | 109 | sub_50E5F0 | — |   |
| 135 | fn_135 | iiiiiii | 329 | 109 | sub_50EC20 | — |   |
| 137 | fn_137 | iiiiiii | 329 | 109 | sub_50EAF0 | — |   |
| 139 | fn_139 | iiiiiii | 329 | 109 | sub_50E9C0 | — |   |
| 126 | fn_126 | ii | 322 | 108 | sub_50F1B0 | — |  — e.g. `(25, 0)` |
| 160 | fn_160 | ii | 322 | 108 | sub_50E040 | — |  — e.g. `(50, 0)` |
| 150 | fn_150 | iii | 322 | 108 | sub_50E470 | — |   |
| 152 | fn_152 | iii | 322 | 108 | sub_50E360 | — |   |
| 154 | fn_154 | iii | 322 | 108 | sub_50E250 | — |   |
| 171 | fn_171 | iiii | 322 | 108 | sub_50DAF0 | — |  — e.g. `(50, 20, 1, 0)` |
| 173 | fn_173 | iiii | 322 | 108 | sub_50D9E0 | — |   |
| 143 | fn_143 | ii | 322 | 108 | sub_50E780 | — |   |
| 145 | fn_145 | ii | 322 | 108 | sub_50E680 | — |   |
| 147 | fn_147 | ii | 322 | 108 | sub_50E580 | — |   |
| 136 | fn_136 | iiiiiii | 322 | 108 | sub_50EB90 | — |  — e.g. `(50, 25, 150, 150, 400, 300, 0)` |
| 138 | fn_138 | iiiiiii | 322 | 108 | sub_50EA60 | — |   |
| 140 | fn_140 | iiiiiii | 322 | 108 | sub_50E930 | — |   |
| 63 | CallSystem | iiiiiiiii | 234 | 64 | sub_58EDB0 | medium | function, ... — runs a routine from System.bin — e.g. `(12, 99999, 99999, 99999, 99999, 99999, 99999, 99999, 99999)` |
| 235 | StandScale | iiiiii | 228 | 64 | sub_548AF0 | medium | slot, time, x%, y%, curve, wait — e.g. `(50, 0, 150, 150, 1, 0)` |
| 66 | fn_066 |  | 210 | 3 | sub_401740 | — |   |
| 407 | fn_407 |  | 205 | 180 | sub_545650 | — |   |
| 121 | fn_121 | ii | 161 | 161 | sub_50F4A0 | — |  — e.g. `(100, 0)` |
| 122 | fn_122 | ii | 159 | 159 | sub_50F410 | — |  — e.g. `(0, 0)` |
| 106 | fn_106 | s | 124 | 76 | sub_50CA70 | — |  — e.g. `('次の選択肢まで進みました')` |
| 77 | fn_077 | i | 119 | 32 | sub_57CB20 | — |  — e.g. `(51)` |
| 29 | DebugNotice | is | 114 | 74 | sub_50C540 | medium | kind, text — on-screen notice (e.g. 'returned to start') — e.g. `(1, '最初に戻りました')` |
| 293 | fn_293 | iiiiiiiii | 110 | 31 | sub_58B130 | — |  — e.g. `(100, 90, -400, 0, 5, 0, 100, 100, 100)` |
| 83 | fn_083 | i | 107 | 51 | sub_57CAF0 | — |  — e.g. `(0)` |
| 82 | fn_082 | iii | 107 | 51 | sub_57CB50 | — |  — e.g. `(0, -1, 1)` |
| 35 | PreloadImage | s | 88 | 3 | sub_56AAE0 | low | file.png — e.g. `('BG_027_02_1.png')` |
| 237 | StandRotate | iiiii | 84 | 38 | sub_548740 | low | slot, time, degrees, curve, wait — e.g. `(50, 0, -15, 1, 0)` |
| 3 | PlayMovie | siii | 75 | 30 | sub_569B70 | high | file.mpg, volume, ?, skippable — e.g. `('A1_01.mpg', 100, 0, 1)` |
| 76 | fn_076 | iii | 68 | 31 | sub_57CBB0 | — |  — e.g. `(51, 1, 1)` |
| 27 | fn_027 | s | 67 | 51 | sub_50C510 | — |  — e.g. `('【I love you too, Miyako.】【Ma')` |
| 30 | fn_030 | i | 67 | 51 | ? | — |  — e.g. `(0)` |
| 24 | fn_024 | i | 67 | 51 | sub_50C790 | — |   |
| 101 | fn_101 |  | 67 | 51 | sub_50CCA0 | — |   |
| 87 | ChoiceShow | iiii | 67 | 51 | sub_5903D0 | high | ?, ?, ?, ? — shows the choices and returns the picked index — e.g. `(0, 0, 1, 0)` |
| 100 | fn_100 |  | 67 | 51 | sub_50CCC0 | — |   |
| 281 | fn_281 | i | 62 | 3 | sub_546520 | — |  — e.g. `(-1)` |
| 326 | fn_326 | isiii | 60 | 1 | sub_5885D0 | — |  — e.g. `(100, '', 1, 1, 2)` |
| 191 | fn_191 | iiiiii | 59 | 16 | sub_510010 | — |  — e.g. `(0, 200, 200, 400, 300, 0)` |
| 400 | fn_400 | i | 46 | 32 | sub_56EC50 | — |  — e.g. `(-1)` |
| 78 | fn_078 | iii | 46 | 25 | sub_57CB90 | — |  — e.g. `(2239, 1, 1)` |
| 194 | fn_194 | iii | 45 | 13 | sub_50FEE0 | — |  — e.g. `(0, 5, 0)` |
| 55 | fn_055 |  | 43 | 30 | sub_50C9E0 | — |   |
| 381 | fn_381 | iiiii | 43 | 1 | sub_511980 | — |  — e.g. `(55, 100, 0, 100, 0)` |
| 56 | fn_056 | ii | 42 | 29 | sub_50C990 | — |  — e.g. `(-1, 0)` |
| 94 | fn_094 | s | 42 | 28 | sub_50D300 | — |  — e.g. `("But, I'll defeat you!」")` |
| 175 | fn_175 | ii | 41 | 34 | sub_50F860 | — |  — e.g. `(0, 1)` |
| 104 | fn_104 |  | 40 | 34 | sub_50CA20 | — |   |
| 251 | StandShake | iiiiiiiiiii | 39 | 9 | sub_546AB0 | low | slot, ... — e.g. `(33, 0, 8, 0, 25, 3, 100, 200, 100, 0, 0)` |
| 105 | fn_105 |  | 39 | 34 | sub_50CA00 | — |   |
| 74 | fn_074 | ii | 36 | 13 | sub_57CC40 | — |  — e.g. `(5, 0)` |
| 240 | fn_240 | iiiiii | 24 | 9 | sub_5481E0 | — |  — e.g. `(12, 15, -90, 0, 0, 0)` |
| 361 | fn_361 | i | 19 | 2 | sub_5881A0 | — |  — e.g. `(0)` |
| 80 | fn_080 | iii | 17 | 17 | sub_57CB70 | — |  — e.g. `(50, 1, 1)` |
| 195 | fn_195 | iiiii | 14 | 4 | sub_50FE90 | — |  — e.g. `(25, 0, 0, 0, 0)` |
| 196 | fn_196 | iiii | 13 | 5 | sub_50FE40 | — |  — e.g. `(0, 30, 30, 0)` |
| 65 | fn_065 | iiiiiiiii | 13 | 1 | sub_58F320 | — |  — e.g. `(19, 99999, 99999, 99999, 99999, 99999, 99999, 99999, 99999)` |
| 4 | fn_004 | i | 11 | 1 | sub_569B20 | — |  — e.g. `(10)` |
| 319 | fn_319 | iiiii | 10 | 1 | sub_588B20 | — |   |
| 197 | fn_197 | iiii- | 8 | 2 | sub_50FDF0 | — |  — e.g. `(50, 400, 0, 0, 0)` |
| 312 | fn_312 | iiiiiii | 8 | 6 | sub_589600 | — |  — e.g. `(100, 50, 10, 10, 10, 1, 0)` |
| 88 | fn_088 | siiiii | 7 | 1 | sub_5901C0 | — |  — e.g. `('', 98, -1, 0, 0, 0)` |
| 1 | fn_001 |  | 6 | 3 | sub_569D60 | — |   |
| 15 | fn_015 | s | 6 | 4 | sub_58DA00 | — |  — e.g. `('イベントモード中は使用できません')` |
| 21 | fn_021 | ii | 6 | 3 | sub_58EA10 | — |  — e.g. `(8, -1)` |
| 198 | fn_198 | iii | 5 | 2 | sub_50FDA0 | — |  — e.g. `(100, 5, 0)` |
| 421 | fn_421 |  | 5 | 1 | sub_50C1A0 | — |   |
| 393 | fn_393 | siiii | 5 | 1 | sub_56EBC0 | — |   |
| 2 | fn_002 | i | 4 | 1 | sub_569C50 | — |   |
| 64 | fn_064 | siiiiiiiii | 4 | 1 | sub_58F4C0 | — |   |
| 182 | fn_182 | iiiii | 3 | 2 | sub_510340 | — |  — e.g. `(0, 50, 50, 5, 0)` |
| 310 | fn_310 | iiiiiii | 3 | 2 | sub_5898C0 | — |  — e.g. `(100, 50, 10, 10, 10, 1, 0)` |
| 420 | fn_420 | s | 3 | 1 | sub_50C1D0 | — |  — e.g. `('S028_Z1_0001.ogg')` |
| 192 | fn_192 | iii | 2 | 1 | sub_50FFB0 | — |  — e.g. `(25, -25, 0)` |
| 110 | fn_110 |  | 2 | 2 | sub_50BD10 | — |   |
| 365 | fn_365 | i | 2 | 2 | sub_590600 | — |  — e.g. `(-1)` |
| 391 | fn_391 | ii | 2 | 2 | sub_511340 | — |  — e.g. `(-1, 0)` |
| 0 | fn_000 | s | 2 | 1 | sub_56A160 | — |  — e.g. `('System.dat')` |
| 53 | fn_053 |  | 2 | 1 | sub_50C980 | — |   |
| 422 | fn_422 |  | 2 | 1 | sub_50C180 | — |   |
| 9 | fn_009 | iiiiii | 2 | 1 | sub_569D80 | — |  — e.g. `(0, 1, 2, 3, 4, 5)` |
| 20 | fn_020 |  | 2 | 1 | sub_58DA80 | — |   |
| 34 | fn_034 | sss | 2 | 1 | sub_56A900 | — |   |
| 14 | fn_014 |  | 2 | 1 | sub_58D920 | — |   |
| 17 | fn_017 | s | 2 | 1 | sub_58D980 | — |   |
| 308 | fn_308 | iiiiiii | 1 | 1 | sub_589BF0 | — |  — e.g. `(101, 50, -30, 0, 30, 0, 0)` |
| 305 | fn_305 | iiiii | 1 | 1 | sub_58A090 | — |  — e.g. `(100, 200, -15, 15, 0)` |
| 62 | fn_062 | iiiiiiiii | 1 | 1 | sub_58EE60 | — |  — e.g. `(0, 99999, 99999, 99999, 99999, 99999, 99999, 99999, 99999)` |
| 31 | fn_031 | is | 1 | 1 | sub_56B090 | — |  — e.g. `(0, 'EventGroup.dat')` |
| 25 | fn_025 | i | 1 | 1 | sub_50C670 | — |  — e.g. `(1)` |
| 428 | fn_428 | s | 1 | 1 | sub_56B320 | — |  — e.g. `('0')` |
| 19 | fn_019 |  | 1 | 1 | sub_58DFB0 | — |   |
| 183 | fn_183 | iiiii | 1 | 1 | sub_5102F0 | — |   |
| 184 | fn_184 | iiiii | 1 | 1 | sub_5102A0 | — |   |
| 185 | fn_185 | iiiii | 1 | 1 | sub_510250 | — |   |
| 186 | fn_186 | iiii | 1 | 1 | sub_510200 | — |   |
| 187 | fn_187 | iiii | 1 | 1 | sub_5101B0 | — |   |
