using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MajiRemake.Ryouken;

/// <summary>Settings and progress the original keeps in its registry entry and s_ variables.</summary>
internal sealed class RyoukenSystem
{
    public int TextSpeed { get; set; } = 80;
    public bool PointWait { get; set; }
    public bool ReadInstant { get; set; } = true;
    public int AutoWait { get; set; } = 80;
    public bool AutoStopAtChoice { get; set; } = true;
    public bool AutoWaitVoice { get; set; }
    public bool SkipAll { get; set; }
    public bool SkipStopAtChoice { get; set; } = true;
    public bool AutoSkipRead { get; set; }
    public bool FontBold { get; set; }
    public bool FontShadow { get; set; } = true;
    public bool FontOutline { get; set; } = true;
    public bool FontGradation { get; set; }
    public bool IconView { get; set; } = true;
    public bool ModeView { get; set; } = true;
    public int WindowAlpha { get; set; } = 80;
    public bool SimpleWindow { get; set; } = true;
    public bool FaceView { get; set; } = true;
    public int[] Volume { get; set; } = { 80, 80, 80, 80, 80, 80 };
    public bool[] Mute { get; set; } = new bool[6];
    public bool BgmDown { get; set; }
    public bool SeDown { get; set; }
    public bool VoiceCancel { get; set; } = true;
    public Dictionary<string, int> CharaVolume { get; set; } = new();
    public Dictionary<string, bool> CharaMute { get; set; } = new();
    public bool Fullscreen { get; set; }
    public int Aspect { get; set; }
    public int Wall { get; set; }
    public int Cursor { get; set; }
    public bool[] Effects { get; set; } = { true, true, true };
    public bool[] Confirm { get; set; } = { true, true, true, true, true, true, true, true, true, true, true, true };
    public int ConfigPage { get; set; }
    public int SavePage { get; set; }
    public bool MenuLocked { get; set; } = true;
    public int AutoSave { get; set; }
    public int QuickSave { get; set; } = -1;

    public HashSet<string> Seen { get; set; } = new();
    public HashSet<int> Read { get; set; } = new();
    public HashSet<int> Protected { get; set; } = new();
    public double PlaySeconds { get; set; }

    public static readonly string[] VoiceGroups = { "001", "002", "003", "004", "005", "006", "300", "600" };

    public void ResetConfig()
    {
        var fresh = new RyoukenSystem();
        TextSpeed = fresh.TextSpeed; PointWait = fresh.PointWait; ReadInstant = fresh.ReadInstant;
        AutoWait = fresh.AutoWait; AutoStopAtChoice = fresh.AutoStopAtChoice; AutoWaitVoice = fresh.AutoWaitVoice;
        SkipAll = fresh.SkipAll; SkipStopAtChoice = fresh.SkipStopAtChoice; AutoSkipRead = fresh.AutoSkipRead;
        FontBold = fresh.FontBold; FontShadow = fresh.FontShadow; FontOutline = fresh.FontOutline; FontGradation = fresh.FontGradation;
        IconView = fresh.IconView; ModeView = fresh.ModeView; WindowAlpha = fresh.WindowAlpha;
        SimpleWindow = fresh.SimpleWindow; FaceView = fresh.FaceView;
        Volume = fresh.Volume; Mute = fresh.Mute; BgmDown = fresh.BgmDown; SeDown = fresh.SeDown; VoiceCancel = fresh.VoiceCancel;
        CharaVolume.Clear(); CharaMute.Clear();
        Fullscreen = fresh.Fullscreen; Aspect = fresh.Aspect; Wall = fresh.Wall; Cursor = fresh.Cursor;
        Effects = fresh.Effects; Confirm = fresh.Confirm;
    }

    /// <summary>The voice group of a voice file the way *VO picks s_v###: named heroines, otherwise 3xx-5xx men and 6xx+ women.</summary>
    public static string VoiceGroup(string path)
    {
        int slash = path.LastIndexOf('/');
        string name = slash >= 0 ? path[(slash + 1)..] : path;
        if (name.Length < 4 || !int.TryParse(name.AsSpan(1, 3), out int id)) return "";
        if (id is >= 1 and <= 6) return $"{id:000}";
        return id / 300 >= 2 ? "600" : "300";
    }
}

internal sealed class SaveSlot
{
    public RouteState State { get; set; } = new();
    public string Date { get; set; } = "";
    public string Text { get; set; } = "";
}

[JsonSerializable(typeof(RouteState))]
[JsonSerializable(typeof(RyoukenSystem))]
[JsonSerializable(typeof(SaveSlot))]
internal partial class RouteJson : JsonSerializerContext { }
