using System;
using System.Collections.Generic;
using Godot;
using MajiRemake.Game;

namespace MajiRemake.Achievements;

/// <summary>Colours, fonts and drawing helpers, matched to the launcher (navy panels, white outlined buttons).</summary>
public static class AchievementStyle
{
    // Launcher colours
    public static readonly Color Navy = new("#0d2152");        // settings / credits panel
    public static readonly Color NavyDark = new("#0a1f4a");    // background top
    public static readonly Color NavyLight = new("#1c4f98");   // background bottom
    public static readonly Color ButtonText = new("#0c1a40");  // text on a pressed button
    public static readonly Color Link = new("#9cc8ff");        // link blue

    public static readonly Color Text = Colors.White;
    public static readonly Color TextDim = new(1, 1, 1, 0.75f);
    public static readonly Color TextFaint = new(1, 1, 1, 0.5f);
    public static readonly Color Line = new(1, 1, 1, 0.18f);

    // Button states, as in GameLauncher.MakeButton
    public static readonly Color Fill = new(1, 1, 1, 0.1f);
    public static readonly Color FillHover = new(1, 1, 1, 0.22f);
    public static readonly Color FillOn = new(1, 1, 1, 0.92f);
    public static readonly Color Border = new(1, 1, 1, 0.45f);
    public static readonly Color BorderHover = new(1, 1, 1, 0.85f);

    public static Color GradeColor(AchievementGrade g) => g switch
    {
        AchievementGrade.Platinum => new Color(0.78f, 0.9f, 1.0f),
        AchievementGrade.Gold => new Color(1.0f, 0.8f, 0.32f),
        AchievementGrade.Silver => new Color(0.84f, 0.87f, 0.93f),
        _ => new Color(0.9f, 0.6f, 0.38f),
    };

    public static string GradeLabel(AchievementGrade g, AchievementLanguage lang) => lang == AchievementLanguage.Japanese
        ? g switch { AchievementGrade.Platinum => "プラチナ", AchievementGrade.Gold => "ゴールド", AchievementGrade.Silver => "シルバー", _ => "ブロンズ" }
        : g switch { AchievementGrade.Platinum => "PLATINUM", AchievementGrade.Gold => "GOLD", AchievementGrade.Silver => "SILVER", _ => "BRONZE" };

    public static string T(AchievementLanguage lang, string en, string ja) => lang == AchievementLanguage.Japanese ? ja : en;

    // Launcher fonts: Segoe UI for Latin, Yu Gothic for Japanese.
    static readonly string[] Latin = { "Segoe UI", "Helvetica Neue", "Arial", "Noto Sans", "DejaVu Sans" };
    static readonly string[] Japanese = { "Yu Gothic UI", "Yu Gothic", "Meiryo", "MS Gothic", "Hiragino Sans", "Noto Sans CJK JP", "Noto Sans JP" };
    static Font? bold, regular, jp;

    public static Font Jp => jp ??= FontFallback.Cjk(new SystemFont { FontNames = Japanese, FontWeight = 700 });
    public static Font Bold => bold ??= Make(700);
    public static Font Regular => regular ??= Make(400);

    static Font Make(int weight)
    {
        var f = new SystemFont { FontNames = Latin, FontWeight = weight };
        f.Fallbacks = new Godot.Collections.Array<Font> { Jp };
        return FontFallback.Cjk(f);
    }

    /// <summary>Shortens text with "…" so it fits in the width.</summary>
    public static string Fit(string text, Font font, int size, float width)
    {
        if (width <= 0 || font.GetStringSize(text, HorizontalAlignment.Left, -1, size).X <= width) return text;
        int n = text.Length;
        while (n > 1 && font.GetStringSize(text[..n].TrimEnd() + "…", HorizontalAlignment.Left, -1, size).X > width) n--;
        return text[..n].TrimEnd() + "…";
    }

    /// <summary>Text with the launcher's soft drop shadow.</summary>
    public static void Shadowed(CanvasItem ci, Font font, Vector2 pos, string text, HorizontalAlignment align, float width, int size, Color color)
    {
        ci.DrawString(font, pos + new Vector2(2, 2), text, align, width, size, new Color(0, 0, 0, 0.6f * color.A));
        ci.DrawString(font, pos, text, align, width, size, color);
    }

    // ------------------------------------------------------------------ shapes

    /// <summary>Outline of a rounded rectangle, clockwise.</summary>
    public static Vector2[] RoundRect(Rect2 r, float radius, int steps = 6)
    {
        radius = Mathf.Min(radius, Mathf.Min(r.Size.X, r.Size.Y) / 2);
        var pts = new List<Vector2>();
        Vector2[] centres =
        {
            new(r.End.X - radius, r.Position.Y + radius), new(r.End.X - radius, r.End.Y - radius),
            new(r.Position.X + radius, r.End.Y - radius), new(r.Position.X + radius, r.Position.Y + radius),
        };
        for (int c = 0; c < 4; c++)
        {
            float start = -Mathf.Pi / 2 + c * Mathf.Pi / 2;
            for (int i = 0; i <= steps; i++)
            {
                float a = start + i * (Mathf.Pi / 2) / steps;
                Vector2 v = centres[c] + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius;
                if (pts.Count == 0 || pts[^1].DistanceSquaredTo(v) > 0.01f) pts.Add(v);
            }
        }
        if (pts.Count > 1 && pts[0].DistanceSquaredTo(pts[^1]) <= 0.01f) pts.RemoveAt(pts.Count - 1);
        return pts.ToArray();
    }

    /// <summary>A filled, outlined rounded box (the launcher's StyleBoxFlat look).</summary>
    public static void Box(CanvasItem ci, Rect2 r, Color fill, Color border, float radius = 6, float width = 2)
    {
        Vector2[] s = RoundRect(r, radius);
        if (fill.A > 0) ci.DrawColoredPolygon(s, fill);
        if (border.A > 0 && width > 0) Outline(ci, RoundRect(r.Grow(-width / 2), Mathf.Max(radius - width / 2, 0)), border, width);
    }

    /// <summary>Fills a polygon with a vertical gradient from top to bottom.</summary>
    public static void FillGradient(CanvasItem ci, Vector2[] pts, Rect2 bounds, Color top, Color bottom)
    {
        var cols = new Color[pts.Length];
        for (int i = 0; i < pts.Length; i++)
            cols[i] = top.Lerp(bottom, Mathf.Clamp((pts[i].Y - bounds.Position.Y) / Mathf.Max(bounds.Size.Y, 1), 0, 1));
        ci.DrawPolygon(pts, cols);
    }

    /// <summary>Fills a polygon with a diagonal gradient, like the launcher's game cards.</summary>
    public static void FillDiagonal(CanvasItem ci, Vector2[] pts, Rect2 bounds, Color from, Color to)
    {
        var cols = new Color[pts.Length];
        for (int i = 0; i < pts.Length; i++)
        {
            Vector2 f = (pts[i] - bounds.Position) / bounds.Size;
            cols[i] = from.Lerp(to, Mathf.Clamp((f.X + f.Y) / 2, 0, 1));
        }
        ci.DrawPolygon(pts, cols);
    }

    public static void Outline(CanvasItem ci, Vector2[] pts, Color c, float width)
    {
        var closed = new Vector2[pts.Length + 1];
        pts.CopyTo(closed, 0);
        closed[^1] = pts[0];
        ci.DrawPolyline(closed, c, width, true);
    }

    /// <summary>Draws a texture inside a circle.</summary>
    public static void TextureCircle(CanvasItem ci, Texture2D tex, Vector2 centre, float radius, Color modulate, float inset = 0.06f)
    {
        const int n = 64;
        var pts = new Vector2[n];
        var uvs = new Vector2[n];
        var cols = new Color[n];
        for (int i = 0; i < n; i++)
        {
            float a = i * Mathf.Tau / n;
            var d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            pts[i] = centre + d * radius;
            // Trophy icons have a frame round the edge, so sample slightly inside it.
            uvs[i] = new Vector2(0.5f, 0.5f) + d * (0.5f - inset);
            cols[i] = modulate;
        }
        ci.DrawPolygon(pts, cols, uvs, tex);
    }

    /// <summary>Draws a texture inside a rounded square.</summary>
    public static void TextureRound(CanvasItem ci, Texture2D tex, Rect2 r, float radius, Color modulate, float inset = 0.03f)
    {
        Vector2[] pts = RoundRect(r, radius, 6);
        var uvs = new Vector2[pts.Length];
        var cols = new Color[pts.Length];
        for (int i = 0; i < pts.Length; i++)
        {
            Vector2 f = (pts[i] - r.Position) / r.Size;
            uvs[i] = new Vector2(inset, inset) + f * (1 - 2 * inset);
            cols[i] = modulate;
        }
        ci.DrawPolygon(pts, cols, uvs, tex);
    }

    /// <summary>A small cut gem in the grade colour.</summary>
    public static void Gem(CanvasItem ci, Vector2 c, float r, AchievementGrade g, float alpha = 1)
    {
        Color col = GradeColor(g);
        col.A = alpha;
        Vector2[] outer = { c + new Vector2(0, -r), c + new Vector2(r * 0.8f, 0), c + new Vector2(0, r), c + new Vector2(-r * 0.8f, 0) };
        ci.DrawColoredPolygon(outer, col.Darkened(0.25f));
        Vector2[] top = { c + new Vector2(0, -r), c + new Vector2(r * 0.8f, 0), c, c + new Vector2(-r * 0.8f, 0) };
        ci.DrawColoredPolygon(top, col);
        Vector2[] glint = { c + new Vector2(0, -r), c + new Vector2(r * 0.3f, -r * 0.35f), c + new Vector2(-r * 0.3f, -r * 0.35f) };
        ci.DrawColoredPolygon(glint, new Color(1, 1, 1, 0.65f * alpha));
    }

    /// <summary>A trophy cup, for the launcher button.</summary>
    public static void Cup(CanvasItem ci, Vector2 c, float s, Color col)
    {
        // bowl
        var bowl = new List<Vector2>();
        for (int i = 0; i <= 12; i++)
        {
            float a = Mathf.Pi * i / 12;
            bowl.Add(c + new Vector2(Mathf.Cos(a) * 0.62f * s, -0.42f * s + Mathf.Sin(a) * 0.62f * s));
        }
        bowl.Add(c + new Vector2(-0.62f * s, -0.62f * s));
        bowl.Add(c + new Vector2(0.62f * s, -0.62f * s));
        bowl.Reverse();
        ci.DrawColoredPolygon(bowl.ToArray(), col);
        // handles
        ci.DrawArc(c + new Vector2(-0.62f * s, -0.32f * s), 0.24f * s, Mathf.Pi * 0.5f, Mathf.Pi * 1.5f, 10, col, 0.12f * s, true);
        ci.DrawArc(c + new Vector2(0.62f * s, -0.32f * s), 0.24f * s, -Mathf.Pi * 0.5f, Mathf.Pi * 0.5f, 10, col, 0.12f * s, true);
        // stem and base
        ci.DrawRect(new Rect2(c + new Vector2(-0.1f * s, 0.18f * s), new Vector2(0.2f * s, 0.3f * s)), col);
        ci.DrawColoredPolygon(AchievementStyle.RoundRect(new Rect2(c + new Vector2(-0.42f * s, 0.46f * s), new Vector2(0.84f * s, 0.2f * s)), 0.06f * s, 2), col);
    }

    public static float Ease(float t) => 1 - MathF.Pow(1 - Mathf.Clamp(t, 0, 1), 3);
    public static float Back(float t)
    {
        t = Mathf.Clamp(t, 0, 1);
        const float s = 1.9f;
        float u = t - 1;
        return 1 + u * u * ((s + 1) * u + s);
    }
}
