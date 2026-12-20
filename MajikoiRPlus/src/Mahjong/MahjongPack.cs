using MajikoiRPlus.Game;

namespace MajikoiRPlus.Mahjong;

public static class MahjongPack
{
    public const string Folder = "res://mahjong";
    private const string Main = "Mahjong.pac";
    private const string English = "Mahjong_en.pac";
    private const string Input = "MahjongInput.pac";
    private static readonly object Gate = new();

    public static bool Exists => Godot.FileAccess.FileExists(Folder + "/" + Main);

    public static string? Locate() => Locate(Main);

    public static string? LocateEnglish() => Locate(English);

    public static string? LocateInput() => Locate(Input);

    private static string? Locate(string file)
    {
        lock (Gate)
        {
            return LanguagePacks.RealPath(Folder + "/" + file, "user://mahjong/" + file);
        }
    }
}
