namespace MajikoiRPlus.CardBattle;

public static partial class Kt
{
    public const int PadUp = 0x10, PadRight = 0x20, PadDown = 0x40, PadLeft = 0x80;
    public const int PadL1 = 0x400, PadR1 = 0x800;
    public const int PadTriangle = 0x1000, PadCircle = 0x2000, PadCross = 0x4000, PadSquare = 0x8000;

    static int padHeld, padPressed, padRepeat, padTimer;

    static void PadUpdate(int held)
    {
        padPressed = held & ~padHeld;
        padRepeat = padPressed;
        if (held != 0 && held == padHeld)
        {
            padTimer++;
            if (padTimer > 24 && padTimer % 5 == 0) padRepeat = held;
        }
        else padTimer = 0;
        padHeld = held;
    }

    static int pad_pressed(int port) { return padPressed; }
    static int pad_repeat(int port, int a) { return padRepeat; }
    static int pad_confirm_mask() { return PadCircle; }
    static int pad_cancel_mask() { return PadCross; }

    public const int WhiteTexture = 1000, ClipTexture = 1001;

    public const int MaxSprites = 1024;
    public static readonly int[] SprUsed = new int[MaxSprites];
    public static readonly int[] SprTex = new int[MaxSprites];
    public static readonly int[] SprLayer = new int[MaxSprites];
    public static readonly int[] SprHidden = new int[MaxSprites];
    public static readonly int[] SprOrder = new int[MaxSprites];
    public static readonly int[] SprX = new int[MaxSprites];
    public static readonly int[] SprY = new int[MaxSprites];
    public static readonly int[] SprW = new int[MaxSprites];
    public static readonly int[] SprH = new int[MaxSprites];
    public static readonly int[] SprU = new int[MaxSprites];
    public static readonly int[] SprV = new int[MaxSprites];
    public static readonly int[] SprUW = new int[MaxSprites];
    public static readonly int[] SprVH = new int[MaxSprites];
    public static readonly int[] SprFlip = new int[MaxSprites];
    public static readonly int[] SprPivotX = new int[MaxSprites];
    public static readonly int[] SprPivotY = new int[MaxSprites];
    public static readonly double[] SprScaleX = new double[MaxSprites];
    public static readonly double[] SprScaleY = new double[MaxSprites];
    public static readonly double[] SprTilt = new double[MaxSprites];
    public static readonly int[] SprColour = new int[MaxSprites * 4];
    public static readonly int[] SprQuad = new int[MaxSprites];
    public static readonly int[] SprCorner = new int[MaxSprites * 8];
    static int nextOrder;

    const int AnimKinds = 3, AnimMove = 0, AnimAlpha = 1, AnimScale = 2;
    static readonly int[] animOn = new int[MaxSprites * AnimKinds];
    static readonly int[] animDelay = new int[MaxSprites * AnimKinds];
    static readonly int[] animCount = new int[MaxSprites * AnimKinds];
    static readonly int[] animFrames = new int[MaxSprites * AnimKinds];
    static readonly double[] animFromA = new double[MaxSprites * AnimKinds];
    static readonly double[] animFromB = new double[MaxSprites * AnimKinds];
    static readonly double[] animToA = new double[MaxSprites * AnimKinds];
    static readonly double[] animToB = new double[MaxSprites * AnimKinds];

    const int SpriteMemory = 0x200000, SpriteBytes = 64;
    static int Handle(int index) { return SpriteMemory + index * SpriteBytes; }
    static bool Find(ref int h)
    {
        h = h - SpriteMemory;
        if (h <= 0 || h >= MaxSprites * SpriteBytes) return false;
        h = h / SpriteBytes;
        return SprUsed[h] != 0;
    }
    static int Rgba(int r, int g, int b, int a) { return (r & 255) << 24 | (g & 255) << 16 | (b & 255) << 8 | (a & 255); }

    static int SprNew(int tex, int layer)
    {
        for (int h = 1; h < MaxSprites; h++)
        {
            if (SprUsed[h] != 0) continue;
            SprUsed[h] = 1; SprTex[h] = tex; SprLayer[h] = layer; SprHidden[h] = 0;
            nextOrder++;
            SprOrder[h] = nextOrder;
            SprX[h] = 0; SprY[h] = 0; SprW[h] = 0; SprH[h] = 0;
            SprU[h] = 0; SprV[h] = 0; SprUW[h] = 0; SprVH[h] = 0;
            SprFlip[h] = 0; SprPivotX[h] = 0; SprPivotY[h] = 0; SprQuad[h] = 0;
            SprScaleX[h] = 1.0; SprScaleY[h] = 1.0; SprTilt[h] = 0.0;
            for (int i = 0; i < 4; i++) SprColour[h * 4 + i] = -1;
            for (int i = 0; i < AnimKinds; i++) animOn[h * AnimKinds + i] = 0;
            return Handle(h);
        }
        return 0;
    }

    static int spr_create_from_tex(int tex, int layer, int flags)
    {
        int n = SprNew(tex, layer);
        if (flags == 0) spr_hide(n);
        return n;
    }
    static int spr_create(int tex, int layer, int flags, int wrapU, int wrapV, int x, int y, int w, int h,
        int u, int v, int uw, int vh, int r, int g, int b, int a)
    {
        int n = spr_create_from_tex(tex, layer, flags);
        spr_set_rect(n, x, y, w, h);
        spr_set_src(n, u, v, uw, vh);
        spr_set_colour(n, r, g, b, a);
        return n;
    }
    static int spr_create_plain(int callback, int layer) { return SprNew(ClipTexture, layer); }
    static void spr_delete(int h) { if (Find(ref h)) SprUsed[h] = 0; }
    static void spr_show(int h) { if (Find(ref h)) SprHidden[h] = 0; }
    static void spr_hide(int h) { if (Find(ref h)) SprHidden[h] = 1; }
    static int spr_is_visible(int h) { return Find(ref h) && SprHidden[h] == 0 ? 1 : 0; }
    static void spr_set_layer(int h, int layer) { if (Find(ref h)) SprLayer[h] = layer; }
    static void spr_set_rect(int h, int x, int y, int w, int hh)
    {
        if (!Find(ref h)) return;
        SprX[h] = (short)x; SprY[h] = (short)y; SprW[h] = (short)w; SprH[h] = (short)hh;
    }
    static void spr_set_pos(int h, int x, int y) { if (Find(ref h)) { SprX[h] = (short)x; SprY[h] = (short)y; } }
    static void spr_get_pos(int h, int x, int y) { if (Find(ref h)) { W16(x, SprX[h]); W16(y, SprY[h]); } }
    static void spr_set_src(int h, int u, int v, int w, int hh)
    {
        if (!Find(ref h)) return;
        SprU[h] = (short)u; SprV[h] = (short)v; SprUW[h] = (short)w; SprVH[h] = (short)hh;
    }
    static void spr_get_src(int h, int u, int v, int w, int hh)
    {
        if (!Find(ref h)) return;
        W16(u, SprU[h]); W16(v, SprV[h]); W16(w, SprUW[h]); W16(hh, SprVH[h]);
    }
    static void spr_set_colour(int h, int r, int g, int b, int a)
    {
        if (Find(ref h)) for (int i = 0; i < 4; i++) SprColour[h * 4 + i] = Rgba(r, g, b, a);
    }
    static void spr_set_corner_colour(int h, int corner, int r, int g, int b, int a)
    {
        if (Find(ref h)) SprColour[h * 4 + (corner & 3)] = Rgba(r, g, b, a);
    }
    static void spr_set_alpha(int h, int a)
    {
        if (Find(ref h)) for (int i = 0; i < 4; i++) SprColour[h * 4 + i] = SprColour[h * 4 + i] & ~255 | a & 255;
    }
    static void SetCorner(int h, int corner, int x, int y)
    {
        if (!Find(ref h)) return;
        SprQuad[h] = 1;
        SprCorner[h * 8 + corner * 2] = (short)x;
        SprCorner[h * 8 + corner * 2 + 1] = (short)y;
        W16(Handle(h) + 16 + corner * 2, x);
        W16(Handle(h) + 24 + corner * 2, y);
    }
    static void spr_set_corner0(int h, int x, int y) { SetCorner(h, 0, x, y); }
    static void spr_set_corner1(int h, int x, int y) { SetCorner(h, 1, x, y); }
    static void spr_set_corner2(int h, int x, int y) { SetCorner(h, 2, x, y); }
    static void spr_set_corner3(int h, int x, int y) { SetCorner(h, 3, x, y); }
    static void spr_set_pivot(int h, int x, int y) { if (Find(ref h)) { SprPivotX[h] = (short)x; SprPivotY[h] = (short)y; } }
    static void spr_centre_pivot(int h, int a) { if (Find(ref h)) { SprPivotX[h] = SprW[h] / 2; SprPivotY[h] = SprH[h] / 2; } }
    static void spr_set_scale(int h, double x, double y) { if (Find(ref h)) { SprScaleX[h] = x; SprScaleY[h] = y; } }
    static void spr_set_rotation(int h, double x, double y, double z) { if (Find(ref h)) SprTilt[h] = x; }
    static void spr_set_blend(int h, int flip) { if (Find(ref h)) SprFlip[h] = flip; }
    static void spr_set_wrap_u(int h, int a) { }
    static void spr_set_wrap_v(int h, int a) { }

    static void AnimStart(int h, int kind, int delay, int frames, double fromA, double fromB, double toA, double toB)
    {
        int n = h * AnimKinds + kind;
        animOn[n] = 1; animDelay[n] = delay; animCount[n] = 0; animFrames[n] = frames;
        animFromA[n] = fromA; animFromB[n] = fromB; animToA[n] = toA; animToB[n] = toB;
    }
    static void anim_move(int h, int x, int y, int delay, int frames, int mode)
    {
        if (Find(ref h)) AnimStart(h, AnimMove, delay, frames, SprX[h], SprY[h], x, y);
    }
    static void anim_scale(int h, int alpha, int delay, int frames, int mode)
    {
        if (Find(ref h)) AnimStart(h, AnimAlpha, delay, frames, SprColour[h * 4] & 255, 0.0, alpha & 255, 0.0);
    }
    static void anim_fade(int h, int frames, double x, double y)
    {
        if (Find(ref h)) AnimStart(h, AnimScale, 0, frames, SprScaleX[h], SprScaleY[h], x, y);
    }
    static int AnimBusy(int h, int kind) { return Find(ref h) && animOn[h * AnimKinds + kind] != 0 ? 1 : 0; }
    static int anim_move_busy(int h) { return AnimBusy(h, AnimMove); }
    static int anim_fade_busy(int h) { return AnimBusy(h, AnimAlpha); }

    static void AnimApply(int h, int kind, double a, double b)
    {
        if (kind == AnimMove) spr_set_pos(h, (int)a, (int)b);
        else if (kind == AnimAlpha) spr_set_alpha(h, (int)a);
        else spr_set_scale(h, a, b);
    }
    static void AnimStep()
    {
        for (int h = 1; h < MaxSprites; h++)
        {
            if (SprUsed[h] == 0) continue;
            for (int k = 0; k < AnimKinds; k++)
            {
                int n = h * AnimKinds + k;
                if (animOn[n] == 0) continue;
                if (animDelay[n] > 0) { animDelay[n]--; continue; }
                animCount[n]++;
                if (animCount[n] >= animFrames[n])
                {
                    AnimApply(Handle(h), k, animToA[n], animToB[n]);
                    animOn[n] = 0;
                    continue;
                }
                double part = (double)animCount[n] / (double)animFrames[n];
                AnimApply(Handle(h), k, animFromA[n] + (animToA[n] - animFromA[n]) * part, animFromB[n] + (animToB[n] - animFromB[n]) * part);
            }
        }
    }

    public const int MaxTexts = 64, MaxChars = 128;
    public static readonly int[] TxtUsed = new int[MaxTexts];
    public static readonly int[] TxtHidden = new int[MaxTexts];
    public static readonly int[] TxtLayer = new int[MaxTexts];
    public static readonly int[] TxtTop = new int[MaxTexts];
    public static readonly int[] TxtBottom = new int[MaxTexts];
    public static readonly int[] TxtCentred = new int[MaxTexts];
    public static readonly int[] TxtLength = new int[MaxTexts];
    public static readonly int[] TxtCodes = new int[MaxTexts * MaxChars];
    public static readonly double[] TxtX = new double[MaxTexts];
    public static readonly double[] TxtY = new double[MaxTexts];
    public static readonly double[] TxtW = new double[MaxTexts];
    public static readonly double[] TxtH = new double[MaxTexts];
    static double nextW = 24.0, nextH = 24.0;
    static int nextTop = -1, nextBottom = -1;

    static bool TxtOk(int h) { return h > 0 && h < MaxTexts && TxtUsed[h] != 0; }
    static void txt_set_scale(double w, double h) { nextW = w; nextH = h; }
    static void txt_set_colour(int n, int r, int g, int b, int a)
    {
        if (n == 0) nextTop = Rgba(r, g, b, a);
        if (n == 1) nextBottom = Rgba(r, g, b, a);
    }
    static int txt_create(int kind, double x, double y, int layer, int str)
    {
        int h = 1;
        while (h < MaxTexts && TxtUsed[h] != 0) h++;
        if (h == MaxTexts) return 0;
        TxtUsed[h] = 1; TxtHidden[h] = 0; TxtLayer[h] = layer; TxtTop[h] = nextTop; TxtBottom[h] = nextBottom;
        TxtCentred[h] = 0; TxtX[h] = x; TxtY[h] = y; TxtW[h] = nextW; TxtH[h] = nextH;
        int n = 0;
        while (n < MaxChars && U8(str) != 0)
        {
            int c = U8(str);
            bool two = c >= 0x81 && c <= 0x9F || c >= 0xE0 && c <= 0xFC;
            if (two) { c = c << 8 | U8(str + 1); str++; }
            TxtCodes[h * MaxChars + n] = c;
            n++; str++;
        }
        TxtLength[h] = n;
        return h;
    }
    static void txt_center_x(int h, int x, int y) { if (TxtOk(h)) { TxtCentred[h] = 1; TxtX[h] = (double)x; TxtY[h] = (double)y; } }
    static void txt_delete(int h) { if (TxtOk(h)) TxtUsed[h] = 0; }
    static void txt_show(int h) { if (TxtOk(h)) TxtHidden[h] = 0; }
    static void txt_hide(int h) { if (TxtOk(h)) TxtHidden[h] = 1; }

    public static int FadeState, FadeLayer, FadeColour;
    static int fadeFrom, fadeCount, fadeFrames;
    static void scr_fade_colour(int r, int g, int b, int a) { FadeColour = Rgba(r, g, b, a); }
    static void SetFadeAlpha(int a) { FadeColour = FadeColour & ~255 | a & 255; }
    static void FadeStart(int state, int layer, int frames)
    {
        FadeState = state; FadeLayer = layer < 0 ? 350 : layer;
        fadeFrom = FadeColour & 255; fadeCount = 0; fadeFrames = frames;
    }
    static void scr_fade_out(int layer) { FadeState = 1; FadeLayer = layer < 0 ? 350 : layer; }
    static void scr_fade_hide() { FadeState = 0; }
    static void scr_fade_a(int layer, int frames) { FadeStart(3, layer, frames); }
    static void scr_fade_b(int layer, int frames) { FadeStart(2, layer, frames); }
    static int scr_fade_not_2() { return FadeState != 2 ? 1 : 0; }
    static int scr_fade_not_3() { return FadeState != 3 ? 1 : 0; }
    static void FadeStep()
    {
        if (FadeState < 2) return;
        fadeCount++;
        bool done = fadeCount >= fadeFrames;
        if (FadeState == 2)
        {
            SetFadeAlpha(done ? 0 : (fadeFrames - fadeCount) * fadeFrom / fadeFrames);
            if (done) FadeState = 0;
        }
        else
        {
            SetFadeAlpha(done ? fadeFrom : fadeCount * fadeFrom / fadeFrames);
            if (done) FadeState = 1;
        }
    }
    static void scr_set_rect(int x, int y, int w, int h) { }

    static int scr_get_white_tex() { return WhiteTexture; }
    static int tex_load(int name, int flags) { return Plat_TexLoad(name); }
    static int tex_is_ready(int h) { return 1; }
    static void tex_addref(int h) { }
    static void tex_release(int h) { }
    static void tex_release_sub(int h) { }
    static void tex_unload(int h) { }
    static void load_spinner_open(int a) { }
    static void load_spinner_close() { }

    static string musicName = "";
    static int snd_play(int channel, int name, int kind, int group, int a, int once)
    {
        if (kind == 1) musicName = ReadString(name);
        Plat_Play(kind, name, once);
        return kind;
    }
    static int snd_play_auto(int name, int kind, int group, int a, int once) { return snd_play(0, name, kind, group, a, once); }
    static void snd_preload(int name, int a) { Plat_Preload(name); }
    static void snd_unload(int name, int a) { }
    static void snd_stop_kind(int kind, int a) { if (kind == 1) musicName = ""; Plat_Stop(kind); }
    static int snd_voice_playing(int a) { return Plat_Playing(3); }
    static int snd_voice_starting(int a) { return 0; }
    static int snd_bgm_is(int name) { return musicName == ReadString(name) ? 1 : 0; }

    static readonly int[] config = new int[128];
    static int cfg_get(int n) { return config[n]; }
    static void cfg_set(int n, int v) { config[n] = v; }
    static readonly int[] flags = new int[4096];
    static int flag_test(int n) { return flags[n]; }
    static void flag_set(int n) { flags[n] = 1; }
    static void flag_clear(int n) { flags[n] = 0; }
    static void autosave_start(int a) { Plat_Save(); }
    static int autosave_busy() { return 0; }

    static int titleTimer = 60, titleCount;
    static int title_half_timer() { return titleTimer / 2; }
    static int title_blink_counter() { return titleCount <= titleTimer / 2 ? titleCount : titleTimer - titleCount; }
    static void title_set_substate(int a) { }
    static void title_set_timer(int a) { titleTimer = a; titleCount = 0; }

    static int mem_alloc(int size)
    {
        int a = heapNext;
        heapNext += size + 63 & ~15;
        return a;
    }
    static void mem_free(int a) { }
    static void memcpy(int d, int s, int n)
    {
        if (d < s) { for (int i = 0; i < n; i++) Ram[d + i] = Ram[s + i]; }
        else { for (int i = n - 1; i >= 0; i--) Ram[d + i] = Ram[s + i]; }
    }
    static void memset(int d, int v, int n) { for (int i = 0; i < n; i++) Ram[d + i] = (byte)v; }
    static int strlen(int s) { int n = 0; while (U8(s + n) != 0) n++; return n; }
    static void strcpy(int d, int s) { int i = 0; while (U8(s + i) != 0) { W8(d + i, U8(s + i)); i++; } W8(d + i, 0); }
    static void strcat(int d, int s) { strcpy(d + strlen(d), s); }
    static void sprintf(int d, int f, int a)
    {
        W8(d, 0);
        while (U8(f) != 0)
        {
            if (U8(f) == 37) { strcat(d, a); f += 2; continue; }
            int n = strlen(d);
            W8(d + n, U8(f)); W8(d + n + 1, 0);
            f++;
        }
    }
    static uint randState = 1;
    static void SeedRandom(int seed) { randState = (uint)seed; }
    static int rand() { randState = randState * 1103515245u + 12345u; return (int)(randState >> 1 ^ randState >> 17) & 0x7FFFFFFF; }

    static int State() { return I32(0x306300); }

    public static void Boot()
    {
        for (int i = 0; i < RamSize; i++) Ram[i] = 0;
        for (int i = 0; i < MaxSprites; i++) SprUsed[i] = 0;
        for (int i = 0; i < MaxTexts; i++) TxtUsed[i] = 0;
        heapNext = HeapStart;
        stackPointer = StackTop;
        padHeld = 0; padPressed = 0; padRepeat = 0; padTimer = 0;
        FadeState = 0; FadeLayer = 350; FadeColour = 255; nextOrder = 0;
        titleTimer = 60; titleCount = 0; musicName = ""; wantedCard = -1;
        SeedRandom(Plat_Time());
        LoadData();
        kt_create();
    }

    public static int Step(int held)
    {
        PadUpdate(AdjustPad(held));
        titleCount = titleTimer > 0 ? (titleCount + 1) % titleTimer : 0;
        kt_main();
        AnimStep();
        FadeStep();
        return State() != 0 ? 1 : 0;
    }
}
