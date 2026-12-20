namespace MajikoiRPlus.Mahjong;

public static partial class Mj
{
    public const int PadUp = 0x10, PadRight = 0x20, PadDown = 0x40, PadLeft = 0x80;
    public const int PadL1 = 0x400, PadR1 = 0x800;
    public const int PadTriangle = 0x1000, PadCircle = 0x2000, PadCross = 0x4000, PadSquare = 0x8000;

    static int padHeld, padPressed, padRepeat, padTimer;
    public static int ConfirmSwap = 0;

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

    static int pad_held(int port) { return padHeld; }
    static int pad_pressed(int port) { return padPressed; }
    static int pad_repeat(int port, int a) { return padRepeat; }
    static int pad_confirm_swap() { return ConfirmSwap; }
    static int pad_confirm_mask() { return ConfirmSwap != 0 ? PadCross : PadCircle; }
    static int pad_cancel_mask() { return ConfirmSwap != 0 ? PadCircle : PadCross; }

    public const int MaxSprites = 2048;
    public static readonly int[] SprUsed = new int[MaxSprites];
    public static readonly int[] SprTex = new int[MaxSprites];
    public static readonly int[] SprLayer = new int[MaxSprites];
    public static readonly int[] SprHidden = new int[MaxSprites];
    public static readonly int[] SprX = new int[MaxSprites];
    public static readonly int[] SprY = new int[MaxSprites];
    public static readonly int[] SprW = new int[MaxSprites];
    public static readonly int[] SprH = new int[MaxSprites];
    public static readonly int[] SprU = new int[MaxSprites];
    public static readonly int[] SprV = new int[MaxSprites];
    public static readonly int[] SprUW = new int[MaxSprites];
    public static readonly int[] SprVH = new int[MaxSprites];
    public static readonly int[] SprColour = new int[MaxSprites];
    public static readonly int[] SprCentre = new int[MaxSprites];
    public static readonly double[] SprScaleX = new double[MaxSprites];
    public static readonly double[] SprScaleY = new double[MaxSprites];

    static bool SprOk(int h) { return h > 0 && h < MaxSprites && SprUsed[h] != 0; }
    static int Rgba(int r, int g, int b, int a) { return (r & 255) << 24 | (g & 255) << 16 | (b & 255) << 8 | (a & 255); }

    static int SprNew(int tex, int layer)
    {
        for (int h = 1; h < MaxSprites; h++)
        {
            if (SprUsed[h] != 0) continue;
            SprUsed[h] = 1; SprTex[h] = tex; SprLayer[h] = layer; SprHidden[h] = 0;
            SprX[h] = 0; SprY[h] = 0; SprW[h] = 0; SprH[h] = 0;
            SprU[h] = 0; SprV[h] = 0; SprUW[h] = 0; SprVH[h] = 0;
            SprColour[h] = -1; SprCentre[h] = 0; SprScaleX[h] = 1.0; SprScaleY[h] = 1.0;
            return h;
        }
        return 0;
    }

    static int spr_create_from_tex(int tex, int layer, int flags) { return SprNew(tex, layer); }
    static int spr_create(int tex, int layer, int flags, int sx, int sy, int x, int y, int w, int h,
        int u, int v, int uw, int vh, int r, int g, int b, int a)
    {
        int n = SprNew(tex, layer);
        spr_set_rect(n, x, y, w, h);
        spr_set_src(n, u, v, uw, vh);
        spr_set_colour(n, r, g, b, a);
        if (flags == 0) spr_hide(n);
        return n;
    }
    static void spr_delete(int h) { if (SprOk(h)) SprUsed[h] = 0; }
    static int spr_flags(int h) { return SprOk(h) ? 1 : 2; }
    static void spr_show(int h) { if (SprOk(h)) SprHidden[h] = 0; }
    static void spr_hide(int h) { if (SprOk(h)) SprHidden[h] = 1; }
    static int spr_is_hidden(int h) { return SprOk(h) ? SprHidden[h] : 1; }
    static int spr_get_layer(int h) { return SprOk(h) ? SprLayer[h] : 0; }
    static void spr_set_layer(int h, int layer) { if (SprOk(h)) SprLayer[h] = layer; }
    static void spr_set_pos(int h, int x, int y) { if (SprOk(h)) { SprX[h] = (short)x; SprY[h] = (short)y; } }
    static void spr_set_rect(int h, int x, int y, int w, int hh)
    {
        if (!SprOk(h)) return;
        SprX[h] = (short)x; SprY[h] = (short)y; SprW[h] = (short)w; SprH[h] = (short)hh;
    }
    static void spr_set_src(int h, int u, int v, int w, int hh)
    {
        if (!SprOk(h)) return;
        SprU[h] = (short)u; SprV[h] = (short)v; SprUW[h] = (short)w; SprVH[h] = (short)hh;
    }
    static void spr_set_colour(int h, int r, int g, int b, int a) { if (SprOk(h)) SprColour[h] = Rgba(r, g, b, a); }
    static void spr_set_alpha(int h, int a) { if (SprOk(h)) SprColour[h] = SprColour[h] & ~255 | a & 255; }
    static void spr_centre_pivot(int h, int a) { if (SprOk(h)) SprCentre[h] = 1; }
    static void spr_set_scale(int h, double x, double y) { if (SprOk(h)) { SprScaleX[h] = x; SprScaleY[h] = y; } }

    public const int MaxTexts = 64, MaxChars = 128;
    public static readonly int[] TxtUsed = new int[MaxTexts];
    public static readonly int[] TxtHidden = new int[MaxTexts];
    public static readonly int[] TxtLayer = new int[MaxTexts];
    public static readonly int[] TxtColour = new int[MaxTexts];
    public static readonly int[] TxtLength = new int[MaxTexts];
    public static readonly int[] TxtCodes = new int[MaxTexts * MaxChars];
    public static readonly double[] TxtX = new double[MaxTexts];
    public static readonly double[] TxtY = new double[MaxTexts];
    public static readonly double[] TxtW = new double[MaxTexts];
    public static readonly double[] TxtH = new double[MaxTexts];
    public static readonly double[] TxtGapX = new double[MaxTexts];
    public static readonly double[] TxtGapY = new double[MaxTexts];
    static double nextW = 24.0, nextH = 24.0, nextGapX, nextGapY;
    static int nextColour = -1;

    static bool TxtOk(int h) { return h > 0 && h < MaxTexts && TxtUsed[h] != 0; }
    static void txt_set_scale(double w, double h) { nextW = w; nextH = h; }
    static void txt_set_spacing(double x, double y) { nextGapX = x; nextGapY = y; }
    static void txt_set_colour(int n, int r, int g, int b, int a) { if (n == 0) nextColour = Rgba(r, g, b, a); }
    static int txt_create(int kind, double x, double y, int layer, int str)
    {
        int h = 1;
        while (h < MaxTexts && TxtUsed[h] != 0) h++;
        if (h == MaxTexts) return 0;
        TxtUsed[h] = 1; TxtHidden[h] = 0; TxtLayer[h] = layer; TxtColour[h] = nextColour;
        TxtX[h] = x; TxtY[h] = y; TxtW[h] = nextW; TxtH[h] = nextH; TxtGapX[h] = nextGapX; TxtGapY[h] = nextGapY;
        int n = 0;
        while (n < MaxChars && U8(str) != 0)
        {
            int c = U8(str);
            if (c == 37 && U8(str + 1) == 99) { str += U8(str + 2) == 45 ? 4 : 10; continue; }
            bool two = c >= 0x81 && c <= 0x9F || c >= 0xE0 && c <= 0xFC;
            if (two) { c = c << 8 | U8(str + 1); str++; }
            TxtCodes[h * MaxChars + n] = c;
            n++; str++;
        }
        TxtLength[h] = n;
        return h;
    }
    static void txt_delete(int h) { if (TxtOk(h)) TxtUsed[h] = 0; }
    static void txt_show(int h) { if (TxtOk(h)) TxtHidden[h] = 0; }
    static void txt_hide(int h) { if (TxtOk(h)) TxtHidden[h] = 1; }
    static void txt_set_pos(int h, int x, int y) { if (TxtOk(h)) { TxtX[h] = (double)x; TxtY[h] = (double)y; } }
    static void txt_obj_colour(int h, int n, int r, int g, int b, int a) { if (TxtOk(h)) TxtColour[h] = Rgba(r, g, b, a); }

    static int tex_load(int name, int flags) { return Plat_TexLoad(name); }
    static void tex_load_start(int a) { }
    static int tex_is_ready(int h) { return 1; }
    static int tex_is_valid(int h) { return h != 0 ? 1 : 0; }
    static void tex_release(int h) { }
    static int sysPrxForUser_import() { return 0; }
    static void scr_text_system_start() { }
    static void scr_text_system_reset() { }
    static void scr_fade_colour(int r, int g, int b, int a) { }
    static void scr_fade_out(int ms) { }
    public static int Loading;
    static void load_spinner_open(int a) { Loading = 1; }
    static void load_spinner_step() { }
    static void load_spinner_close() { Loading = 0; }

    static int snd_play(int channel, int name, int kind, int group, int a, int once) { Plat_Play(kind, name, once); return kind; }
    static int snd_play_auto(int name, int kind, int group, int a, int once) { Plat_Play(kind, name, once); return kind; }
    static void snd_preload(int name, int a) { Plat_Preload(name); }
    static void snd_unload(int name, int a) { }
    static void snd_stop_kind(int kind, int a) { Plat_Stop(kind); }
    static void snd_stop_channel(int channel, int kind, int a) { Plat_Stop(kind); }
    static int snd_bgm_playing() { return Plat_Playing(1); }
    static int snd_voice_playing() { return Plat_Playing(3); }
    static void snd_stub(int h, int a) { }
    static void snd_pause(int h, int a) { }

    static readonly int[] volumes = new int[64];
    static int vol_get(int n) { return volumes[n]; }
    static void vol_set(int n, int v) { volumes[n] = v; }
    static void snd_apply_volumes() { Plat_Volumes(volumes[47], volumes[48], volumes[49]); }

    static readonly int[] config = new int[128];
    static int cfg_get(int n) { return config[n]; }
    static void cfg_set(int n, int v) { config[n] = v; }
    static void flag_set_table(int n, int v) { }
    static int flag_progress(int n) { return 0; }
    static int chr_config_value(int n) { return 0; }

    static int frame;
    static int title_half_timer() { return 30; }
    static int title_blink_counter() { int t = frame % 60; return t < 30 ? t : 60 - t; }
    static void title_set_substate(int a) { }
    static void title_set_timer(int a) { }

    static int taskObject, taskUpdate;
    static int obj_create(int param, int a)
    {
        taskObject = mem_alloc(256);
        W32(taskObject + 68, mem_alloc(I32(param + 40)));
        taskUpdate = 0;
        CallPtr(I32(param + 44), taskObject, 0, 0, 0);
        return taskObject;
    }
    static int obj_find(int name) { return taskObject; }
    static int obj_get_work(int obj) { return I32(obj + 68); }
    static void obj_set_update(int obj, int on) { taskUpdate = on; }
    static void obj_set_draw(int obj, int on) { }
    static void obj_delete(int obj) { taskObject = 0; taskUpdate = 0; }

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
    static void strcpy(int d, int s) { int i = 0; while (U8(s + i) != 0) { W8(d + i, U8(s + i)); i++; } W8(d + i, 0); }
    static int strncmp(int a, int b, int n)
    {
        for (int i = 0; i < n; i++)
        {
            int x = U8(a + i), y = U8(b + i);
            if (x != y) return x - y;
            if (x == 0) return 0;
        }
        return 0;
    }
    static void sprintf(int d, int f, int a, int b)
    {
        int used = 0;
        while (U8(f) != 0)
        {
            if (U8(f) != 37) { W8(d, U8(f)); d++; f++; continue; }
            f++;
            int width = 0;
            while (U8(f) >= 48 && U8(f) <= 57) { width = width * 10 + U8(f) - 48; f++; }
            f++;
            int v = used == 0 ? a : b, digits = 1, p = 1;
            used++;
            while (digits < width || digits < 10 && v / p >= 10) { digits++; p *= 10; }
            while (p > 0) { W8(d, 48 + v / p % 10); d++; p /= 10; }
        }
        W8(d, 0);
    }
    static void printf(int f, int a, int b) { }
    static uint randState = 1;
    static void srand(int seed) { randState = (uint)seed; }
    static int rand() { randState = randState * 1103515245u + 12345u; return (int)(randState >> 1 ^ randState >> 17) & 0x7FFFFFFF; }
    static int time(int a) { return Plat_Time(); }

    public static void Boot()
    {
        for (int i = 0; i < RamSize; i++) Ram[i] = 0;
        for (int i = 0; i < MaxSprites; i++) SprUsed[i] = 0;
        for (int i = 0; i < MaxTexts; i++) TxtUsed[i] = 0;
        heapNext = HeapStart;
        stackPointer = StackTop;
        padHeld = 0; padPressed = 0; padRepeat = 0; padTimer = 0; frame = 0;
        taskObject = 0; taskUpdate = 0; Loading = 0;
        LoadData();
        mj_create_task();
    }

    public static int Step(int held)
    {
        frame++;
        PadUpdate(held);
        mj_task_step();
        if (taskObject != 0 && taskUpdate != 0) CallPtr(fn_mj_update_cb, taskObject, 0, 0, 0);
        return taskObject != 0 ? 1 : 0;
    }

    public const int SaveCount = 67;
    public static int SaveGet(int i)
    {
        if (i < 5) return config[69 + i];
        int g = Obj() + 932;
        return i < 57 ? U8(g + 14828 + i - 5) : U8(g + 11941 + i - 57);
    }
    public static void SaveSet(int i, int v)
    {
        if (i < 5) { config[69 + i] = v; return; }
        int g = Obj() + 932;
        if (i < 57) W8(g + 14776 + i - 5, v); else W8(g + 11941 + i - 57, v);
    }

    public static int Obj() { return taskObject != 0 ? I32(taskObject + 68) : 0; }
}
