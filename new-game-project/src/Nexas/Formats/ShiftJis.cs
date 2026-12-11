using System.Text;

namespace Nexas.Formats;

/// <summary>Shift-JIS (code page 932), the encoding of every name and string in the game files.</summary>
public static class ShiftJis
{
    public static readonly Encoding Instance;

    static ShiftJis()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        Instance = Encoding.GetEncoding(932);
    }

    public static string Decode(byte[] bytes, int start, int length) =>
        Instance.GetString(bytes, start, length);
}
