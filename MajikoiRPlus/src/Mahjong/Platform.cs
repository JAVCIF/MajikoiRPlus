using System.Text;

namespace MajikoiRPlus.Mahjong;

public interface IMahjongHost
{
    int LoadTexture(string name);
    void PlaySound(int kind, string name, bool loop);
    void PreloadSound(string name);
    void StopSound(int kind);
    bool IsPlaying(int kind);
    void SetVolumes(int music, int effects, int voice);
    void Achievement(string id);
}

public static partial class Mj
{
    public static IMahjongHost? Host;

    static string ReadString(int address)
    {
        var text = new StringBuilder();
        while (U8(address) != 0) text.Append((char)U8(address++));
        return text.ToString();
    }

    static int Plat_TexLoad(int name) { return Host?.LoadTexture(ReadString(name)) ?? 0; }
    static void Plat_Play(int kind, int name, int once) { Host?.PlaySound(kind, ReadString(name), once == 0); }
    static void Plat_Preload(int name) { Host?.PreloadSound(ReadString(name)); }
    static void Plat_Stop(int kind) { Host?.StopSound(kind); }
    static int Plat_Playing(int kind) { return Host != null && Host.IsPlaying(kind) ? 1 : 0; }
    static void Plat_Volumes(int music, int effects, int voice) { Host?.SetVolumes(music, effects, voice); }
    static int Plat_Time() { return (int)System.DateTimeOffset.UtcNow.ToUnixTimeSeconds(); }
}
