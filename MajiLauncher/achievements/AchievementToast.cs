using System;
using System.Collections.Generic;
using Godot;

namespace MajiRemake.Achievements;

/// <summary>
/// The "achievement unlocked" popup. A medal with the trophy picture pops in, a capsule opens out of it
/// with the name, light sweeps across, and it folds away again. Popups that arrive together queue up.
/// AchievementService makes one of these for you.
/// </summary>
public partial class AchievementToast : Control
{
    /// <summary>Show at the top of the screen instead of the bottom.</summary>
    [Export] public bool AtTop = false;
    /// <summary>Seconds the popup stays fully open.</summary>
    [Export] public float HoldSeconds = 4.2f;
    [Export] public float VolumeDb = -4f;

    readonly Queue<AchievementDef> queue = new();
    AchievementDef? current;
    Texture2D? icon;
    float t;
    AudioStreamPlayer player = null!;
    readonly List<(Vector2 Dir, float Speed, float Size, float Spin)> sparks = new();
    readonly Random rng = new();

    const float Pop = 0.40f, Open = 0.50f, TextIn = 0.35f, Sweep = 0.75f, Close = 0.45f, Gap = 0.35f;
    float OpenEnd => 0.25f + Open;
    float HoldEnd => OpenEnd + 0.2f + HoldSeconds;
    float End => HoldEnd + 0.25f + Close + 0.35f;

    public bool Busy => current != null || queue.Count > 0;

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        ProcessMode = ProcessModeEnum.Always;
        AddChild(player = new AudioStreamPlayer { VolumeDb = VolumeDb });
    }

    public void Push(AchievementDef a)
    {
        queue.Enqueue(a);
        if (current == null) Next();
    }

    void Next()
    {
        if (queue.Count == 0) { current = null; QueueRedraw(); return; }
        current = queue.Dequeue();
        icon = AchievementService.Instance.Texture(current.Icon);
        t = 0;
        sparks.Clear();
        int n = current.Grade == AchievementGrade.Platinum ? 22 : 14;
        for (int i = 0; i < n; i++)
        {
            float a = (float)(rng.NextDouble() * Mathf.Tau);
            sparks.Add((new Vector2(Mathf.Cos(a), Mathf.Sin(a)), 60 + (float)rng.NextDouble() * 110,
                3 + (float)rng.NextDouble() * 4, (float)rng.NextDouble() * 6));
        }
        player.Stream = AchievementService.Instance.Sound(current.Grade == AchievementGrade.Platinum
            ? "achievement_unlock_platinum" : "achievement_unlock");
        player.VolumeDb = VolumeDb;
        if (player.Stream != null) player.Play();
    }

    public override void _Process(double delta)
    {
        if (current == null) return;
        t += (float)delta;
        if (t > End + Gap) Next();
        QueueRedraw();
    }

    // ------------------------------------------------------------------ drawing

    public override void _Draw()
    {
        if (current == null || t > End) return;
        var svc = AchievementService.Instance;
        AchievementLanguage lang = svc.Language;
        float s = Mathf.Clamp(Size.Y / 720f, 0.6f, 3f);
        Color grade = AchievementStyle.GradeColor(current.Grade);

        // Timeline
        float pop = AchievementStyle.Back(t / Pop);
        float open = AchievementStyle.Ease((t - 0.25f) / Open);
        float textA = AchievementStyle.Ease((t - OpenEnd + 0.15f) / TextIn);
        float sweep = (t - OpenEnd - 0.1f) / Sweep;
        float closing = t - HoldEnd;
        if (closing > 0)
        {
            textA = 1 - AchievementStyle.Ease(closing / 0.25f);
            open = 1 - AchievementStyle.Ease((closing - 0.15f) / Close);
            pop = 1 - AchievementStyle.Ease((closing - 0.15f - Close + 0.1f) / 0.3f);
        }

        // Text decides the width.
        Font bold = AchievementStyle.Bold, reg = AchievementStyle.Regular;
        string header = lang == AchievementLanguage.Japanese ? "実績解除 ・ ACHIEVEMENT UNLOCKED" : "ACHIEVEMENT UNLOCKED ・ 実績解除";
        string title = current.Name.Get(lang);
        string sub = current.Name.Secondary(lang);
        int fHead = 13, fTitle = 24, fSub = 15;
        float textW = Mathf.Max(bold.GetStringSize(title, HorizontalAlignment.Left, -1, fTitle).X,
            Mathf.Max(bold.GetStringSize(header, HorizontalAlignment.Left, -1, fHead).X, reg.GetStringSize(sub, HorizontalAlignment.Left, -1, fSub).X));

        const float H = 84, R = 50;
        float W = Mathf.Clamp(textW + H + 110, 500, 860);
        float w = Mathf.Lerp(H, W, open);

        DrawSetTransform(new Vector2(Size.X / 2, AtTop ? 70 * s : Size.Y - 92 * s), 0, Vector2.One * s);
        // From here on (0,0) is the middle of the capsule.
        float left = -w / 2;
        var cap = new Rect2(left, -H / 2, w, H);
        var disc = new Vector2(left + H / 2, 0);

        if (open > 0.001f)
        {
            float capA = Mathf.Clamp(open * 3, 0, 1);
            // shadow
            AchievementStyle.FillGradient(this, AchievementStyle.RoundRect(new Rect2(cap.Position + new Vector2(0, 7), cap.Size), H / 2),
                cap, new Color(0, 0, 0, 0.0f), new Color(0, 0, 0, 0.45f * capA));
            Vector2[] shape = AchievementStyle.RoundRect(cap, H / 2, 12);
            // launcher navy, lighter at the top, with a thin grade tint along the bottom
            AchievementStyle.FillGradient(this, shape, cap, new Color(AchievementStyle.NavyLight, capA), new Color(AchievementStyle.NavyDark, capA));
            AchievementStyle.FillGradient(this, shape, cap, new Color(grade, 0), new Color(grade, 0.14f * capA));
            AchievementStyle.Outline(this, shape, new Color(1, 1, 1, 0.85f * capA), 2f);
            // glass highlight on the top half
            var gloss = new Rect2(cap.Position + new Vector2(H * 0.45f, 4), new Vector2(Mathf.Max(w - H * 0.9f, 1), H * 0.42f));
            AchievementStyle.FillGradient(this, AchievementStyle.RoundRect(gloss, H * 0.2f), gloss, new Color(1, 1, 1, 0.06f * capA), new Color(1, 1, 1, 0));

            // light sweep
            if (sweep > 0 && sweep < 1 && closing <= 0)
            {
                float x0 = Mathf.Lerp(left + H * 0.6f, left + w - H * 0.4f, sweep);
                float bw = 46, sk = 26, lo = left + H * 0.55f, hi = left + w - H * 0.45f;
                Vector2[] band =
                {
                    new(Mathf.Clamp(x0 + sk, lo, hi), -H / 2 + 3), new(Mathf.Clamp(x0 + sk + bw, lo, hi), -H / 2 + 3),
                    new(Mathf.Clamp(x0 + bw, lo, hi), H / 2 - 3), new(Mathf.Clamp(x0, lo, hi), H / 2 - 3),
                };
                float a = Mathf.Sin(sweep * Mathf.Pi) * 0.22f;
                DrawPolygon(band, new[] { new Color(1, 1, 1, 0), new Color(1, 1, 1, a), new Color(1, 1, 1, a), new Color(1, 1, 1, 0) });
            }

            // text
            if (textA > 0)
            {
                float slide = (1 - textA) * 14;
                float tx = left + H + 22 + slide;
                float maxW = w - H - 110;
                bool two = sub != "";
                float y1 = two ? -13 : -8, y2 = two ? 14 : 22, y3 = 33;
                DrawString(bold, new Vector2(tx, y1), header, HorizontalAlignment.Left, maxW, fHead, new Color(grade, textA));
                AchievementStyle.Shadowed(this, bold, new Vector2(tx, y2), AchievementStyle.Fit(title, bold, fTitle, maxW), HorizontalAlignment.Left, maxW, fTitle, new Color(1, 1, 1, textA));
                if (two) DrawString(reg, new Vector2(tx, y3), sub, HorizontalAlignment.Left, maxW, fSub, new Color(1, 1, 1, 0.75f * textA));

                // grade gem and label on the right
                var gc = new Vector2(left + w - 46 - slide * 0.5f, -7);
                AchievementStyle.Gem(this, gc, 13, current.Grade, textA);
                string gl = AchievementStyle.GradeLabel(current.Grade, lang);
                float glw = bold.GetStringSize(gl, HorizontalAlignment.Left, -1, 10).X;
                DrawString(bold, gc + new Vector2(-glw / 2, 25), gl, HorizontalAlignment.Left, -1, 10, new Color(grade, 0.85f * textA));
            }
        }

        // medal
        if (pop > 0.001f)
        {
            float r = R * pop;
            // glow
            float glow = Mathf.Clamp(1 - Mathf.Abs(t - 0.45f) / 0.6f, 0, 1) * (closing > 0 ? 0 : 1);
            for (int i = 6; i >= 1; i--)
                DrawCircle(disc, r + i * 7, new Color(grade, 0.05f * glow));
            DrawCircle(disc + new Vector2(0, 5), r + 4, new Color(0, 0, 0, 0.35f));
            DrawCircle(disc, r + 5, Colors.White);
            DrawCircle(disc, r + 2, grade.Darkened(0.55f));
            if (icon != null) AchievementStyle.TextureCircle(this, icon, disc, r - 2, Colors.White);
            else DrawCircle(disc, r - 2, AchievementStyle.Navy);
            DrawArc(disc, r, 0, Mathf.Tau, 72, grade, 4, true);
            DrawArc(disc, r - 2, Mathf.Pi * 1.1f, Mathf.Pi * 1.9f, 32, new Color(1, 1, 1, 0.55f), 1.5f, true);
            if (current.Grade == AchievementGrade.Platinum)
            {
                float spin = t * 2.2f;
                DrawArc(disc, r + 1, spin, spin + 1.1f, 24, new Color(1, 1, 1, 0.9f), 4, true);
                DrawArc(disc, r + 1, spin + Mathf.Pi, spin + Mathf.Pi + 1.1f, 24, new Color(1, 0.8f, 0.95f, 0.8f), 4, true);
            }

            // sparks
            float st = t - 0.18f;
            if (st > 0 && st < 1.1f && closing <= 0)
                foreach (var (dir, speed, size, spin) in sparks)
                {
                    Vector2 p = disc + dir * (R + speed * AchievementStyle.Ease(st / 1.1f));
                    float a = 1 - st / 1.1f;
                    Star(p, size * (0.6f + 0.4f * a), spin + st * 4, new Color(grade.Lightened(0.4f), a));
                }
        }
        DrawSetTransform(Vector2.Zero, 0, Vector2.One);
    }

    void Star(Vector2 c, float r, float rot, Color col)
    {
        var pts = new Vector2[8];
        for (int i = 0; i < 8; i++)
        {
            float a = rot + i * Mathf.Pi / 4;
            float rr = i % 2 == 0 ? r : r * 0.28f;
            pts[i] = c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * rr;
        }
        DrawColoredPolygon(pts, col);
    }
}
