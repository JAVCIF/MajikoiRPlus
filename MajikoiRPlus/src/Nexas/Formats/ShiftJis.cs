using System.Text;

namespace Nexas.Formats;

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
