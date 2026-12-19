using MajikoiRPlus.Game;

namespace MajikoiRPlus.CardBattle;

public static class CardBattlePack
{
    public const string Folder = "res://cardbattle";
    private const string Main = "CardBattle.pac";
    private const string English = "CardBattle_en.pac";
    private static readonly object Gate = new();

    public static bool Exists => Godot.FileAccess.FileExists(Folder + "/" + Main);

    public static string? Locate() => Locate(Main);

    public static string? LocateEnglish() => Locate(English);

    private static string? Locate(string file)
    {
        lock (Gate)
        {
            return LanguagePacks.RealPath(Folder + "/" + file, "user://cardbattle/" + file);
        }
    }
}
