using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Godot;
using Nexas.Pac;

namespace MajiRemake.Mahjong;

public partial class MahjongGame
{
    PacArchive? pack;
    PacArchive? english;

    static byte[]? ReadFile(PacArchive? pack, string name) =>
        pack != null && pack.TryGetEntry(name, out PacEntry entry) ? pack.Read(entry) : null;

    readonly List<Texture2D> textures = new();
    readonly Dictionary<string, int> textureIds = new();

    public int LoadTexture(string name)
    {
        if (textureIds.TryGetValue(name, out int id)) return id;
        string stem = Path.GetFileNameWithoutExtension(name);
        byte[]? data = ReadFile(english, stem + "_en.png");
        data ??= name.EndsWith(".gtf") ? ReadFile(pack, stem + "_gtf.png") : null;
        data ??= ReadFile(pack, stem + ".png");
        var image = new Image();
        if (data == null || image.LoadPngFromBuffer(data) != Error.Ok)
        {
            GD.PushWarning("[mahjong] picture not found: " + name);
            image = Image.CreateEmpty(4, 4, false, Image.Format.Rgba8);
        }
        textures.Add(ImageTexture.CreateFromImage(image));
        textureIds[name] = textures.Count;
        return textures.Count;
    }

    AudioStreamPlayer music = null!, voice = null!;
    readonly AudioStreamPlayer[] effects = new AudioStreamPlayer[8];
    readonly Dictionary<string, AudioStream?> effectCache = new();
    int nextEffect;
    float musicLevel = 1, musicFade = 1;
    bool musicStopping;
    string musicName = "";
    Task<AudioStream?>? musicLoading;

    void MakePlayers()
    {
        music = new AudioStreamPlayer();
        voice = new AudioStreamPlayer();
        AddChild(music);
        AddChild(voice);
        for (int i = 0; i < effects.Length; i++) AddChild(effects[i] = new AudioStreamPlayer());
    }

    static AudioStream? LoadStream(PacArchive? pack, int kind, string name, bool loop)
    {
        string file = Path.GetFileNameWithoutExtension(name) + (kind == 2 ? ".wav" : ".ogg");
        byte[]? data = ReadFile(pack, file);
        if (data == null) { GD.PushWarning("[mahjong] sound not found: " + file); return null; }
        if (kind == 2) return AudioStreamWav.LoadFromBuffer(data);
        AudioStreamOggVorbis? ogg = AudioStreamOggVorbis.LoadFromBuffer(data);
        if (ogg != null) ogg.Loop = loop;
        return ogg;
    }

    AudioStream? Effect(string name)
    {
        if (!effectCache.TryGetValue(name, out AudioStream? s)) effectCache[name] = s = LoadStream(pack, 2, name, false);
        return s;
    }

    public void PreloadSound(string name) => Effect(name);

    public void PlaySound(int kind, string name, bool loop)
    {
        switch (kind)
        {
            case 1:
                musicName = name;
                musicStopping = false;
                music.Stop();
                PacArchive? source = pack;
                musicLoading = Task.Run(() => LoadStream(source, 1, name, loop));
                break;
            case 3:
                voice.Stream = LoadStream(pack, 3, name, false);
                if (voice.Stream != null) voice.Play();
                break;
            default:
                AudioStreamPlayer p = effects[nextEffect];
                nextEffect = (nextEffect + 1) % effects.Length;
                p.Stream = Effect(name);
                if (p.Stream != null) p.Play();
                break;
        }
    }

    public void StopSound(int kind)
    {
        if (kind == 1) musicStopping = true;
        else if (kind == 3) voice.Stop();
        else foreach (AudioStreamPlayer p in effects) p.Stop();
    }

    public bool IsPlaying(int kind) => kind switch
    {
        1 => musicLoading != null || music.Playing,
        3 => voice.Playing,
        _ => false,
    };

    public void SetVolumes(int musicVolume, int effectVolume, int voiceVolume)
    {
        musicLevel = musicVolume / 20f;
        voice.VolumeDb = Mathf.LinearToDb(Mathf.Max(voiceVolume / 20f, 0.0001f));
        foreach (AudioStreamPlayer p in effects) p.VolumeDb = Mathf.LinearToDb(Mathf.Max(effectVolume / 20f, 0.0001f));
    }

    void UpdateMusic(float delta)
    {
        if (musicStopping)
        {
            musicFade -= delta / 0.4f;
            if (musicFade <= 0 || !music.Playing)
            {
                music.Stop();
                musicLoading = null;
                musicStopping = false;
                musicName = "";
            }
        }
        else if (musicLoading is { IsCompleted: true } done)
        {
            musicLoading = null;
            musicFade = 1;
            if (done.IsCompletedSuccessfully && done.Result != null)
            {
                music.Stream = done.Result;
                music.Play();
            }
            else GD.PushWarning("[mahjong] music did not load: " + musicName);
        }
        music.VolumeDb = Mathf.LinearToDb(Mathf.Max(musicLevel * Mathf.Clamp(musicFade, 0, 1), 0.0001f));
    }
}
