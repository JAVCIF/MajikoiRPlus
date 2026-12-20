namespace MajikoiRPlus.CardBattle;

public static partial class Kt
{
    const int RamSize = 0x800000;
    const int HeapStart = 0x340000;
    const int StackTop = 0x7FF000;

    static readonly byte[] Ram = new byte[RamSize];
    static int stackPointer = StackTop;
    static int heapNext = HeapStart;

    public static int U8(int a) { return Ram[a]; }
    public static int U16(int a) { return Ram[a] << 8 | Ram[a + 1]; }
    public static int S16(int a) { return (short)(Ram[a] << 8 | Ram[a + 1]); }
    public static int I32(int a) { return Ram[a] << 24 | Ram[a + 1] << 16 | Ram[a + 2] << 8 | Ram[a + 3]; }
    public static long I64(int a) { return (long)I32(a) << 32 | (long)(uint)I32(a + 4); }
    public static double F32(int a) { return FromBits32((long)I32(a)); }
    public static double F64(int a) { return FromBits(I64(a)); }

    public static void W8(int a, int v) { Ram[a] = (byte)v; }
    public static void W16(int a, int v) { Ram[a] = (byte)(v >> 8); Ram[a + 1] = (byte)v; }
    public static void W32(int a, int v)
    {
        Ram[a] = (byte)(v >> 24);
        Ram[a + 1] = (byte)(v >> 16);
        Ram[a + 2] = (byte)(v >> 8);
        Ram[a + 3] = (byte)v;
    }
    public static void W64(int a, long v) { W32(a, (int)(v >> 32)); W32(a + 4, (int)v); }
    public static void WF32(int a, double v) { W32(a, (int)Bits32(v)); }
    public static void WF64(int a, double v) { W64(a, Bits(v)); }

    static int Enter(int size) { stackPointer -= size; Zero(stackPointer, size); return stackPointer; }
    static void Leave(int size) { stackPointer += size; }
    static int Leave(int size, int result) { stackPointer += size; return result; }
    static double LeaveF(int size, double result) { stackPointer += size; return result; }

    static int Abs(int v) { return v < 0 ? -v : v; }
    static int Max0(int v) { return v < 0 ? 0 : v; }
    static double Fabs(double v) { return v < 0.0 ? -v : v; }
    static int Div(int a, int b) { if (b == 0) return 0; if (b == -1) return -a; return a / b; }
    static int DivU(int a, int b) { return b == 0 ? 0 : (int)((uint)a / (uint)b); }
    static int MulHi(int a, int b) { return (int)((long)a * (long)b >> 32); }
    static int MulHiU(int a, int b) { return (int)((ulong)(uint)a * (ulong)(uint)b >> 32); }
    static int Clz(int v) { int n = 0; while (n < 32 && (v & 1 << 31 - n) == 0) n++; return n; }
    static int RotL(int v, int n) { return n == 0 ? v : (int)((uint)v << n | (uint)v >> 32 - n); }
    static int Shl(int v, int n) { n = n & 127; return n > 31 ? 0 : v << n; }
    static int Slw(int v, int n) { return (n & 63) > 31 ? 0 : v << (n & 31); }
    static int Srw(int v, int n) { return (n & 63) > 31 ? 0 : (int)((uint)v >> (n & 31)); }
    static long ShlL(long v, int n) { n = n & 127; return n > 63 ? 0 : v << n; }

    static int Cmp(int a, int b) { return a < b ? 8 : a > b ? 4 : 2; }
    static int CmpU(int a, int b) { return (uint)a < (uint)b ? 8 : (uint)a > (uint)b ? 4 : 2; }
    static int CmpL(long a, long b) { return a < b ? 8 : a > b ? 4 : 2; }
    static int CmpF(double a, double b) { return a < b ? 8 : a > b ? 4 : a == b ? 2 : 1; }
    static int CrSet(int cr, int bit, bool on) { return on ? cr | bit : cr & ~bit; }

    static void Zero(int a, int n) { System.Array.Clear(Ram, a, n); }
    static double FromBits(long v) { return System.BitConverter.Int64BitsToDouble(v); }
    static long Bits(double v) { return System.BitConverter.DoubleToInt64Bits(v); }
    static double FromBits32(long v) { return System.BitConverter.Int32BitsToSingle((int)v); }
    static long Bits32(double v) { return System.BitConverter.SingleToInt32Bits((float)v); }
    static int F2I(double v) { return v >= 2147483647.0 ? int.MaxValue : v <= -2147483648.0 ? int.MinValue : double.IsNaN(v) ? int.MinValue : (int)v; }
}
