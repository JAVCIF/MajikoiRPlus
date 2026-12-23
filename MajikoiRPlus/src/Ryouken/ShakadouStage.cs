using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace MajikoiRPlus.Ryouken;

internal sealed class SpriteState
{
    public int Id { get; set; }
    public string Path { get; set; } = "";
    public float[] Values { get; set; } = Array.Empty<float>();
    public float AX { get; set; } = 1;
    public float AY { get; set; } = 1;
    public int Order { get; set; } = 5;
    public int Blend { get; set; } = 1;
    public int Flip { get; set; }
    public int Loops { get; set; }
    public float[] Shake { get; set; } = Array.Empty<float>();
}

internal sealed class SceneState
{
    public List<SpriteState> Sprites { get; set; } = new();
    public Dictionary<int, int> Blur { get; set; } = new();
    public string Tone { get; set; } = "";
    public bool Event { get; set; }
    public bool FaceShown { get; set; }
    public string Face { get; set; } = "";
    public int TextSize { get; set; }
    public float[] Shake { get; set; } = Array.Empty<float>();
}

internal static class Easing
{
    public static float At(int type, float p)
    {
        p = Math.Clamp(p, 0, 1);
        if (type == 0 || p is 0 or 1) return p;
        int kind = Math.Abs(type);
        if (kind <= 10) return type < 0 ? In(kind, p) : 1 - In(kind, 1 - p);
        kind -= 10;
        if (type > 0) return p < 0.5f ? In(kind, p * 2) / 2 : 1 - In(kind, 2 - p * 2) / 2;
        return p < 0.5f ? (1 - In(kind, 1 - p * 2)) / 2 : 0.5f + In(kind, p * 2 - 1) / 2;
    }

    private static float In(int kind, float p) => kind switch
    {
        1 => 1 - MathF.Cos(p * MathF.PI / 2),
        <= 5 => MathF.Pow(p, kind),
        6 => p <= 0 ? 0 : MathF.Pow(2, 10 * (p - 1)),
        7 => 1 - MathF.Sqrt(1 - p * p),
        8 => p is <= 0 or >= 1 ? p : -MathF.Pow(2, 10 * (p - 1)) * MathF.Sin((p - 1.075f) * MathF.Tau / 0.3f),
        9 => p * p * (2.70158f * p - 1.70158f),
        _ => 1 - Bounce(1 - p),
    };

    private static float Bounce(float p) => p switch
    {
        < 1 / 2.75f => 7.5625f * p * p,
        < 2 / 2.75f => 7.5625f * (p -= 1.5f / 2.75f) * p + 0.75f,
        < 2.5f / 2.75f => 7.5625f * (p -= 2.25f / 2.75f) * p + 0.9375f,
        _ => 7.5625f * (p -= 2.625f / 2.75f) * p + 0.984375f,
    };
}

internal sealed class Shake
{
    public float X, Y, Period, Delay;
    public int Ease, Count, Mode;
    public double Time;

    public Vector2 Offset
    {
        get
        {
            double t = Time - Delay;
            if (t < 0 || Period <= 0) return Vector2.Zero;
            return new Vector2(X * Wave(t, Mode is 1 or 5 ? 0.5 : 1, Mode is 3 or 6), Y * Wave(t, Mode is 0 or 4 ? 0.5 : 1, Mode is 3 or 4 or 6));
        }
    }

    public bool Done => Period <= 0 || Count > 0 && Time - Delay >= Period * Count;

    private float Wave(double t, double scale, bool oneWay)
    {
        double period = Math.Max(1, Period * scale);
        float p = (float)(t % period / period);
        if (oneWay) return p < 0.5f ? Easing.At(Ease, p * 2) : Easing.At(Ease, 2 - p * 2);
        float side = p < 0.5f ? 1 : -1;
        p = p < 0.5f ? p * 2 : p * 2 - 1;
        return side * (p < 0.5f ? Easing.At(Ease, p * 2) : Easing.At(Ease, 2 - p * 2));
    }
}

internal enum Channel { X, Y, Alpha, W, H, RX, RY, RZ }

internal sealed class StageSprite
{
    private readonly record struct Step(float To, float Time, int Ease, bool Delete);

    public readonly Sprite2D Node = new() { Centered = false };
    public int Id;
    public string Path = "";
    public float AX = 1, AY = 1;
    public int Order = 5, Blend = 1, Flip, Loops;
    public Shake? Shake;
    public Movie? Movie;
    public Texture2D? Old;
    public float Mix = 1, MixTime;
    public bool Dead;

    private readonly float[] _now = { 480, 270, 255, 100, 100, 0, 0, 0 };
    private readonly float[] _from = new float[8];
    private readonly float[] _clock = new float[8];
    private readonly Queue<Step>[] _steps = Enumerable.Range(0, 8).Select(_ => new Queue<Step>()).ToArray();

    public float this[Channel c]
    {
        get => _now[(int)c];
        set
        {
            _steps[(int)c].Clear();
            _now[(int)c] = value;
        }
    }

    public float Target(Channel c) => _steps[(int)c].Count > 0 ? _steps[(int)c].Last().To : _now[(int)c];

    public bool Leaving => _steps[(int)Channel.Alpha].Any(s => s.Delete);

    public void Tween(Channel c, float to, float time, int ease, bool append = false, bool delete = false)
    {
        int i = (int)c;
        if (!append) _steps[i].Clear();
        if (_steps[i].Count == 0)
        {
            _from[i] = _now[i];
            _clock[i] = 0;
        }
        _steps[i].Enqueue(new Step(to, time, ease, delete));
    }

    public void Advance(float ms)
    {
        for (int i = 0; i < _steps.Length; i++)
        {
            if (_steps[i].Count == 0) continue;
            _clock[i] += ms;
            while (_steps[i].Count > 0)
            {
                var step = _steps[i].Peek();
                if (_clock[i] < step.Time)
                {
                    _now[i] = _from[i] + (step.To - _from[i]) * Easing.At(step.Ease, _clock[i] / step.Time);
                    break;
                }
                _now[i] = _from[i] = step.To;
                _clock[i] -= step.Time;
                Dead |= step.Delete;
                _steps[i].Dequeue();
            }
        }
        if (Shake != null)
        {
            Shake.Time += ms;
            if (Shake.Done) Shake = null;
        }
        if (Mix < 1) Mix = MixTime <= 0 ? 1 : Math.Min(1, Mix + ms / MixTime);
        if (Movie != null && !Movie.Advance(ms)) Dead = true;
    }

    public void Settle()
    {
        Advance(0);
        foreach (var steps in _steps)
            if (steps.Count > 0) Advance(1e7f);
        Mix = 1;
        if (Shake is { Count: > 0 }) Shake = null;
        if (Movie is { Loops: > 0 }) Dead = true;
    }
}

internal sealed partial class ShakadouStage : Control
{
    public const int Bg = 998, Cg = 900, Stand = 910, Emote = 880;
    private const int Wide = 960, High = 540;

    private readonly SubViewport _view = new()
    {
        Size = new Vector2I(Wide, High), Disable3D = true, TransparentBg = false,
        RenderTargetUpdateMode = SubViewport.UpdateMode.Always, HandleInputLocally = false, GuiDisableInput = true,
    };
    private readonly TextureRect _screen = new() { MouseFilter = MouseFilterEnum.Ignore };
    private readonly TextureRect _before = new() { MouseFilter = MouseFilterEnum.Ignore, Visible = false, Size = new Vector2(Wide, High) };
    private readonly ColorRect _flash = new() { MouseFilter = MouseFilterEnum.Ignore, Size = new Vector2(Wide, High), Color = Colors.Transparent };
    private readonly SortedDictionary<int, StageSprite> _sprites = new();
    private readonly Dictionary<int, int> _blur = new();
    private readonly Func<string, Texture2D?> _load;
    private readonly Func<string, Movie?> _movie;
    private readonly Func<string, Image?> _mask;
    private static Shader? _mixShader, _addShader, _wipeShader;

    private double _clock;
    private double _wipeAt, _wipeTime;
    private int _wipeEase;
    private Shake? _shake;
    private Color _flashColor;
    private double _flashAt, _flashTime;
    private int _flashCount, _flashEase;

    public string Tone { get; set; } = "";

    private const string MixCode = @"
uniform sampler2D prev : filter_linear;
uniform float fade = 1.0;
uniform float blur = 0.0;
uniform vec4 multiply = vec4(1.0);
uniform vec4 add = vec4(0.0);

vec4 weigh(vec4 c) {
    return vec4(c.rgb * c.a, c.a);
}

void fragment() {
    vec4 c = vec4(0.0);
    int reach = blur < 0.5 ? 0 : 2;
    for (int y = -reach; y <= reach; y++)
        for (int x = -reach; x <= reach; x++) {
            vec2 at = UV + vec2(float(x), float(y)) * TEXTURE_PIXEL_SIZE * blur * 0.75;
            vec4 p = weigh(texture(TEXTURE, at));
            if (fade < 1.0) p = mix(weigh(texture(prev, at)), p, fade);
            c += p;
        }
    c /= float((reach * 2 + 1) * (reach * 2 + 1));
    vec3 rgb = c.a > 0.0 ? c.rgb / c.a : vec3(0.0);
    COLOR = vec4(rgb * multiply.rgb + add.rgb, c.a * COLOR.a);
}
";

    private const string WipeCode = @"shader_type canvas_item;
uniform sampler2D mask : filter_linear;
uniform bool masked = false;
uniform float progress = 0.0;
uniform float softness = 0.5;

void fragment() {
    vec4 c = texture(TEXTURE, UV);
    float shown = progress;
    if (masked) shown = clamp((progress * (1.0 + softness) - texture(mask, UV).r) / softness, 0.0, 1.0);
    COLOR = vec4(c.rgb, 1.0 - shown);
}
";

    public ShakadouStage(Func<string, Texture2D?> load, Func<string, Movie?> movie, Func<string, Image?> mask)
    {
        (_load, _movie, _mask) = (load, movie, mask);
        Size = new Vector2(Wide, High);
        MouseFilter = MouseFilterEnum.Ignore;
        ClipContents = true;
        _mixShader ??= new Shader { Code = "shader_type canvas_item;\n" + MixCode };
        _addShader ??= new Shader { Code = "shader_type canvas_item;\nrender_mode blend_add;\n" + MixCode };
        _wipeShader ??= new Shader { Code = WipeCode };
    }

    public override void _Ready()
    {
        AddChild(new ColorRect { Size = Size, Color = Colors.Black, MouseFilter = MouseFilterEnum.Ignore });
        AddChild(_view);
        _view.AddChild(new ColorRect { Size = Size, Color = Colors.Black, MouseFilter = MouseFilterEnum.Ignore });
        _screen.Texture = _view.GetTexture();
        AddChild(_screen);
        AddChild(_flash);
        AddChild(_before);
        _before.Material = new ShaderMaterial { Shader = _wipeShader };
    }

    public StageSprite? Find(int id) => _sprites.GetValueOrDefault(id);

    public bool Live(int id) => _sprites.TryGetValue(id, out var s) && !s.Leaving && !s.Dead;

    public StageSprite Put(int id, string path, bool fresh, float mix = 0)
    {
        if (!_sprites.TryGetValue(id, out var sprite))
        {
            sprite = new StageSprite { Id = id };
            sprite.Node.Material = new ShaderMaterial { Shader = _mixShader };
            _view.AddChild(sprite.Node);
            _sprites[id] = sprite;
            fresh = true;
        }
        if (fresh && id != Bg) Reset(sprite);
        var old = sprite.Node.Texture;
        var next = _load(path);
        sprite.Movie = null;
        sprite.Path = path;
        sprite.Old = !fresh && mix > 0 && old != null && old != next ? old : null;
        sprite.Mix = sprite.Old != null ? 0 : 1;
        sprite.MixTime = mix;
        sprite.Node.Texture = next;
        return sprite;
    }

    private static void Reset(StageSprite s)
    {
        s[Channel.X] = 480;
        s[Channel.Y] = 270;
        s[Channel.Alpha] = 255;
        s[Channel.W] = s[Channel.H] = 100;
        s[Channel.RX] = s[Channel.RY] = s[Channel.RZ] = 0;
        s.AX = s.AY = 1;
        s.Order = 5;
        s.Blend = 1;
        s.Flip = 0;
        s.Shake = null;
        s.Dead = false;
    }

    public StageSprite Play(int id, string name, int loops, double delay = 0)
    {
        var sprite = Put(id, "", true);
        sprite.Path = "an:" + name;
        sprite.Loops = loops;
        sprite.Movie = _movie(name) is { } movie ? movie.Start(loops, delay) : null;
        sprite.Node.Texture = sprite.Movie?.Frame;
        return sprite;
    }

    public void Drop(int id)
    {
        if (!_sprites.Remove(id, out var sprite)) return;
        _view.RemoveChild(sprite.Node);
        sprite.Node.QueueFree();
    }

    public void DropRange(int from, int to)
    {
        foreach (int id in _sprites.Keys.Where(k => k >= from && k <= to).ToArray()) Drop(id);
    }

    public IEnumerable<StageSprite> Range(int from, int to) => _sprites.Values.Where(s => s.Id >= from && s.Id <= to).ToArray();

    public void Blur(int id, int amount)
    {
        if (amount > 0) _blur[id] = amount;
        else _blur.Remove(id);
    }

    public void ShakeScreen(Shake? shake) => _shake = shake is { Period: > 0 } && (shake.X != 0 || shake.Y != 0) ? shake : null;

    public void Flash(Color color, float time, float delay, int ease, int count)
    {
        _flashColor = color;
        _flashAt = _clock + delay;
        _flashTime = time;
        _flashEase = ease;
        _flashCount = Math.Max(1, count);
    }

    public void Wipe(float time, int ease, string mask, float softness)
    {
        var image = _view.GetTexture().GetImage();
        if (image == null || image.IsEmpty()) return;
        _before.Texture = ImageTexture.CreateFromImage(image);
        var material = (ShaderMaterial)_before.Material;
        using var shape = mask.Length > 0 ? _mask(mask) : null;
        material.SetShaderParameter("masked", shape != null);
        if (shape != null) material.SetShaderParameter("mask", ImageTexture.CreateFromImage(shape));
        material.SetShaderParameter("softness", Math.Clamp(softness / 255f, 0.02f, 4f));
        material.SetShaderParameter("progress", 0f);
        _before.Position = _screen.Position;
        _before.Visible = true;
        _wipeAt = _clock;
        _wipeTime = Math.Max(1, time);
        _wipeEase = ease;
    }

    public void EndWipe()
    {
        _before.Visible = false;
        _before.Texture = null;
        _wipeTime = 0;
    }

    public void Settle()
    {
        foreach (var sprite in _sprites.Values) sprite.Settle();
        Sweep();
        if (_shake is { Count: > 0 }) _shake = null;
        _flashTime = 0;
        EndWipe();
        Refresh();
    }

    public void Reset()
    {
        DropRange(0, int.MaxValue);
        _blur.Clear();
        _shake = null;
        _flashTime = 0;
        Tone = "";
        EndWipe();
        Refresh();
    }

    public void Advance(double delta)
    {
        float ms = (float)Math.Min(100, delta * 1000);
        _clock += ms;
        foreach (var sprite in _sprites.Values) sprite.Advance(ms);
        Sweep();
        if (_shake != null)
        {
            _shake.Time += ms;
            if (_shake.Done) _shake = null;
        }
        if (_wipeTime > 0)
        {
            float p = (float)((_clock - _wipeAt) / _wipeTime);
            if (p >= 1) EndWipe();
            else ((ShaderMaterial)_before.Material).SetShaderParameter("progress", Easing.At(_wipeEase, p));
        }
        Refresh();
    }

    private void Sweep()
    {
        foreach (int id in _sprites.Values.Where(s => s.Dead).Select(s => s.Id).ToArray()) Drop(id);
    }

    public static (Color Multiply, Color Add) Tint(string tone) => tone switch
    {
        "02" => (Colors.White, new Color("190a00")),
        "04" or "09" or "10" => (new Color("a5beff"), Colors.Black),
        "06" or "07" => (new Color("efffff"), Colors.Black),
        _ => (Colors.White, Colors.Black),
    };

    private void Refresh()
    {
        var (multiply, add) = Tint(Tone);
        foreach (var s in _sprites.Values)
        {
            var node = s.Node;
            if (s.Movie != null) node.Texture = s.Movie.Frame;
            node.Visible = node.Texture != null && s[Channel.Alpha] > 0;
            if (node.Texture == null) continue;
            Vector2 size = node.Texture.GetSize();
            bool stand = s.Id is >= Stand and < Stand + 10;
            node.Offset = stand ? new Vector2(-size.X / 2, 384 - size.Y) : -size * new Vector2(s.AX, s.AY) / 2;
            Vector2 at = new(s[Channel.X], s[Channel.Y]);
            if (s.Shake != null) at += s.Shake.Offset;
            node.Position = at;
            float sx = s[Channel.W] / 100 * MathF.Cos(Mathf.DegToRad(s[Channel.RY])) * ((s.Flip & 1) != 0 ? -1 : 1);
            float sy = s[Channel.H] / 100 * MathF.Cos(Mathf.DegToRad(s[Channel.RX])) * ((s.Flip & 2) != 0 ? -1 : 1);
            if (s.Id == Bg && s[Channel.RZ] != 0) (sx, sy) = (sx * 1.05f, sy * 1.05f);
            node.Scale = new Vector2(sx == 0 ? 0.0001f : sx, sy == 0 ? 0.0001f : sy);
            node.Rotation = Mathf.DegToRad(s[Channel.RZ]);
            node.Modulate = new Color(1, 1, 1, Math.Clamp(s[Channel.Alpha] / 255, 0, 1));
            node.ZIndex = (30 - Math.Clamp(s.Id == Bg ? 16 : s.Order, 0, 30)) * 130 + Math.Max(0, 1000 - s.Id);
            var material = (ShaderMaterial)node.Material;
            var shader = s.Blend == 2 ? _addShader : _mixShader;
            if (material.Shader != shader) material.Shader = shader;
            material.SetShaderParameter("fade", s.Old == null ? 1f : s.Mix);
            if (s.Old != null) material.SetShaderParameter("prev", s.Old);
            if (s.Mix >= 1) s.Old = null;
            material.SetShaderParameter("blur", (float)_blur.GetValueOrDefault(s.Id));
            material.SetShaderParameter("multiply", stand ? multiply : Colors.White);
            material.SetShaderParameter("add", stand ? add : Colors.Black);
        }
        _screen.Position = _shake?.Offset ?? Vector2.Zero;
        Color flash = Colors.Transparent;
        if (_flashTime > 0 && _clock >= _flashAt)
        {
            double t = (_clock - _flashAt) / _flashTime;
            if (t >= _flashCount) _flashTime = 0;
            else
            {
                float p = (float)(t % 1);
                flash = _flashColor with { A = p < 0.5f ? Easing.At(_flashEase, p * 2) : 1 - Easing.At(-_flashEase, p * 2 - 1) };
            }
        }
        _flash.Color = flash;
    }

    public void Capture(SceneState scene)
    {
        scene.Tone = Tone;
        scene.Blur = new Dictionary<int, int>(_blur);
        scene.Shake = _shake is { Count: 0 } ? Pack(_shake) : Array.Empty<float>();
        scene.Sprites = _sprites.Values.Where(s => !s.Leaving && !s.Dead && s.Id >= Cg && !(s.Movie is { Loops: > 0 })).Select(s => new SpriteState
        {
            Id = s.Id, Path = s.Path, AX = s.AX, AY = s.AY, Order = s.Order, Blend = s.Blend, Flip = s.Flip, Loops = s.Loops,
            Values = Enum.GetValues<Channel>().Select(s.Target).ToArray(),
            Shake = s.Shake is { Count: 0 } shake ? Pack(shake) : Array.Empty<float>(),
        }).ToList();
    }

    public void Restore(SceneState scene)
    {
        Reset();
        Tone = scene.Tone;
        foreach (var (id, blur) in scene.Blur) _blur[id] = blur;
        _shake = Unpack(scene.Shake);
        foreach (var saved in scene.Sprites)
        {
            var sprite = saved.Path.StartsWith("an:") ? Play(saved.Id, saved.Path[3..], saved.Loops) : Put(saved.Id, saved.Path, true);
            (sprite.AX, sprite.AY, sprite.Order, sprite.Blend, sprite.Flip) = (saved.AX, saved.AY, saved.Order, saved.Blend, saved.Flip);
            for (int i = 0; i < Math.Min(8, saved.Values.Length); i++) sprite[(Channel)i] = saved.Values[i];
            sprite.Shake = Unpack(saved.Shake);
        }
        Refresh();
    }

    private static float[] Pack(Shake s) => new[] { s.X, s.Y, s.Period, s.Ease, s.Mode };

    private static Shake? Unpack(float[] v) => v.Length < 5 ? null
        : new Shake { X = v[0], Y = v[1], Period = v[2], Ease = (int)v[3], Mode = (int)v[4] };
}
