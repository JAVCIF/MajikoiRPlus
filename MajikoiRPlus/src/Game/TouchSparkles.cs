using System;
using Godot;

namespace MajikoiRPlus.Game;

public partial class TouchSparkles : CanvasLayer
{
    private const string Group = "touch_sparkles";
    private static Texture2D? _star;
    private static Texture2D? _glow;
    private static bool? _enabled;
    private static readonly Gradient Fade = MakeFade();

    public static bool Enabled
    {
        get => _enabled ??= GameIdentity.TouchEffect;
        set
        {
            _enabled = value;
            GameIdentity.TouchEffect = value;
        }
    }

    public static void Attach(Node parent)
    {
        if (!OS.HasFeature("mobile") || (parent.IsInsideTree() && parent.GetTree().GetNodeCountInGroup(Group) > 0))
        {
            return;
        }

        var layer = new TouchSparkles();
        layer.AddToGroup(Group);
        parent.AddChild(layer);
    }

    public override void _Ready()
    {
        Layer = 128;
        ProcessMode = ProcessModeEnum.Always;
    }

    private ulong _lastBurst;
    private Vector2 _lastAt = new(-1000, -1000);

    public override void _Input(InputEvent @event)
    {
        if (!Enabled)
        {
            return;
        }

        Vector2 at;
        if (@event is InputEventScreenTouch { Pressed: true } touch)
        {
            at = touch.Position;
        }
        else if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click)
        {
            at = click.Position;
        }
        else
        {
            return;
        }

        ulong now = Time.GetTicksMsec();
        if (now - _lastBurst < 80 && at.DistanceTo(_lastAt) < 24)
        {
            return;
        }

        _lastBurst = now;
        _lastAt = at;
        Burst(at);
    }

    private void Burst(Vector2 at)
    {
        float scale = Math.Max(GetViewport().GetVisibleRect().Size.Y / 600f, 0.5f);
        var holder = new Node2D { Position = at };
        AddChild(holder);

        var glow = new Sprite2D
        {
            Texture = _glow ??= MakeGlow(),
            Modulate = new Color(1f, 0.93f, 0.7f, 0.9f),
            Scale = Vector2.One * 0.3f * scale,
        };
        holder.AddChild(glow);
        Tween tween = holder.CreateTween().SetParallel();
        tween.TweenProperty(glow, "scale", Vector2.One * 1.4f * scale, 0.35).SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Cubic);
        tween.TweenProperty(glow, "modulate:a", 0f, 0.35);

        var sparks = new CpuParticles2D
        {
            Texture = _star ??= MakeStar(),
            Emitting = false,
            OneShot = true,
            Explosiveness = 1f,
            Amount = 16,
            Lifetime = 0.6,
            Direction = Vector2.Up,
            Spread = 180f,
            Gravity = new Vector2(0, 160 * scale),
            InitialVelocityMin = 90 * scale,
            InitialVelocityMax = 230 * scale,
            DampingMin = 80 * scale,
            DampingMax = 140 * scale,
            AngularVelocityMin = -360,
            AngularVelocityMax = 360,
            ScaleAmountMin = 0.35f * scale,
            ScaleAmountMax = 0.8f * scale,
            ColorRamp = Fade,
            HueVariationMin = -0.04f,
            HueVariationMax = 0.04f,
        };
        holder.AddChild(sparks);
        sparks.Restart();

        GetTree().CreateTimer(0.8, processAlways: true).Timeout += holder.QueueFree;
    }

    private static Gradient MakeFade()
    {
        var gradient = new Gradient();
        gradient.SetColor(0, new Color(1f, 1f, 1f, 1f));
        gradient.SetColor(1, new Color(1f, 0.75f, 0.35f, 0f));
        gradient.AddPoint(0.35f, new Color(1f, 0.9f, 0.55f, 1f));
        return gradient;
    }

    private static Texture2D MakeStar()
    {
        const int size = 32;
        Image image = Image.CreateEmpty(size, size, false, Image.Format.Rgba8);
        float c = (size - 1) / 2f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = Math.Abs(x - c) / c;
                float dy = Math.Abs(y - c) / c;
                float core = Math.Max(0, 1 - MathF.Sqrt(dx * dx + dy * dy) * 2.2f);
                float rays = Math.Max(Math.Max(0, 1 - dx) * Math.Max(0, 1 - dy * 7), Math.Max(0, 1 - dy) * Math.Max(0, 1 - dx * 7));
                float alpha = Math.Clamp(Math.Max(core, rays), 0, 1);
                image.SetPixel(x, y, new Color(1, 1, 1, alpha));
            }
        }

        return ImageTexture.CreateFromImage(image);
    }

    private static Texture2D MakeGlow()
    {
        const int size = 64;
        Image image = Image.CreateEmpty(size, size, false, Image.Format.Rgba8);
        float c = (size - 1) / 2f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = new Vector2(x - c, y - c).Length() / c;
                float ring = Math.Max(0, 1 - Math.Abs(d - 0.8f) * 6);
                float soft = Math.Max(0, 1 - d) * 0.35f;
                image.SetPixel(x, y, new Color(1, 1, 1, Math.Clamp(ring + soft, 0, 1)));
            }
        }

        return ImageTexture.CreateFromImage(image);
    }
}
