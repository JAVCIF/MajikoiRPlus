using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace MajikoiRPlus.Achievements;

public partial class AchievementsScreen : Control
{
    [Signal] public delegate void ClosedEventHandler();

    [Export] public bool DebugTools = false;

    [Export] public string StartGroup = "";
    internal HashSet<string> AvailableGroups { get; init; } = new();

    public enum Filter { All, Unlocked, Locked }

    AchievementService Svc => AchievementService.Instance;
    AchievementLanguage Lang => Svc.Language;

    AchievementGroup? group;
    AchievementDef? selected;
    Filter filter = Filter.All;

    VBoxContainer sidebarList = null!;
    GroupHeader header = null!;
    GridContainer grid = null!;
    ScrollContainer scroll = null!;
    Label empty = null!;
    DetailPanel detail = null!;
    TitleBar titleBar = null!;
    readonly List<Pill> pills = new();
    readonly List<AchievementCard> cards = new();
    readonly Queue<AchievementCard> pendingPictures = new();

    public override void _Process(double delta)
    {
        while (pendingPictures.TryDequeue(out var card))
        {
            if (!IsInstanceValid(card) || !card.IsInsideTree()) continue;
            Svc.Texture(card.Def.Icon);
            card.QueueRedraw();
            if (selected == card.Def) detail.QueueRedraw();
            break;
        }
    }

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        TextureFilter = TextureFilterEnum.LinearWithMipmaps;
        MouseFilter = MouseFilterEnum.Stop;
        Build();
        Resized += QueueRedraw;
        Svc.Changed += Refresh;
        var available = Svc.Catalog.Groups.Where(g => AvailableGroups.Contains(g.Id));
        group = available.FirstOrDefault(g => g.Id == StartGroup) ?? available.FirstOrDefault();
        RebuildSidebar();
        ShowGroup(group);
    }

    public override void _ExitTree()
    {
        if (AchievementService.Instance != null) Svc.Changed -= Refresh;
    }

    public override void _GuiInput(InputEvent e)
    {
        if (e is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Right }) { AcceptEvent(); EmitSignal(SignalName.Closed); }
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (e.IsActionPressed("ui_cancel")) { GetViewport().SetInputAsHandled(); EmitSignal(SignalName.Closed); }
    }

    public override void _Draw()
    {
        AchievementStyle.Box(this, new Rect2(Vector2.Zero, Size), AchievementStyle.Navy, new Color(1, 1, 1, 0.55f), 12, 2);
    }

    void Build()
    {
        var margin = new MarginContainer();
        margin.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        foreach (string side in new[] { "left", "right", "top", "bottom" }) margin.AddThemeConstantOverride("margin_" + side, 24);
        AddChild(margin);

        var outer = new VBoxContainer();
        outer.AddThemeConstantOverride("separation", 14);
        margin.AddChild(outer);

        var top = new HBoxContainer();
        top.AddThemeConstantOverride("separation", 10);
        outer.AddChild(top);
        top.AddChild(titleBar = new TitleBar { SizeFlagsHorizontal = SizeFlags.ExpandFill });
        var close = new Pill(this, () => AchievementStyle.T(Lang, "Close", "閉じる"), () => false, () => EmitSignal(SignalName.Closed), 110, 40);
        pills.Add(close);
        top.AddChild(close);

        var row = new HBoxContainer { SizeFlagsVertical = SizeFlags.ExpandFill };
        row.AddThemeConstantOverride("separation", 16);
        outer.AddChild(row);

        var sideScroll = new ScrollContainer
        {
            CustomMinimumSize = new Vector2(236, 0),
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
        };
        row.AddChild(sideScroll);
        sidebarList = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        sidebarList.AddThemeConstantOverride("separation", 4);
        sideScroll.AddChild(sidebarList);

        var mid = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        mid.AddThemeConstantOverride("separation", 12);
        row.AddChild(mid);
        mid.AddChild(header = new GroupHeader(this));

        var bar = new HBoxContainer();
        bar.AddThemeConstantOverride("separation", 10);
        mid.AddChild(bar);
        foreach (Filter f in Enum.GetValues<Filter>())
        {
            Filter ff = f;
            var p = new Pill(this, () => FilterName(ff), () => filter == ff, () => { filter = ff; ShowGroup(group); }, 0, 36);
            pills.Add(p);
            bar.AddChild(p);
        }

        var stack = new Control { SizeFlagsVertical = SizeFlags.ExpandFill };
        mid.AddChild(stack);
        scroll = new ScrollContainer { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        scroll.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        stack.AddChild(scroll);
        grid = new GridContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, Columns = 2 };
        grid.AddThemeConstantOverride("h_separation", 10);
        grid.AddThemeConstantOverride("v_separation", 10);
        scroll.AddChild(grid);
        scroll.Resized += FitColumns;
        empty = new Label
        {
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart, Visible = false,
        };
        empty.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        empty.AddThemeFontOverride("font", AchievementStyle.Regular);
        empty.AddThemeFontSizeOverride("font_size", 17);
        empty.AddThemeColorOverride("font_color", AchievementStyle.TextFaint);
        stack.AddChild(empty);

        row.AddChild(detail = new DetailPanel(this) { CustomMinimumSize = new Vector2(300, 0) });
    }

    void FitColumns()
    {
        int cols = Mathf.Max(1, (int)((scroll.Size.X + 10) / 250));
        if (grid.Columns != cols) grid.Columns = cols;
    }

    string FilterName(Filter f) => f switch
    {
        Filter.Unlocked => AchievementStyle.T(Lang, "Unlocked", "解除済み"),
        Filter.Locked => AchievementStyle.T(Lang, "Locked", "未解除"),
        _ => AchievementStyle.T(Lang, "All", "すべて"),
    };

    void RebuildSidebar()
    {
        foreach (Node n in sidebarList.GetChildren()) n.QueueFree();
        foreach (AchievementCategory cat in Svc.Catalog.Categories)
        {
            var groups = Svc.Catalog.GroupsIn(cat.Id).ToList();
            if (groups.Count == 0) continue;
            sidebarList.AddChild(new CategoryLabel(cat));
            foreach (AchievementGroup g in groups) sidebarList.AddChild(new GroupRow(this, g));
        }
    }

    internal void ShowGroup(AchievementGroup? g)
    {
        if (g != null && !AvailableGroups.Contains(g.Id)) return;
        group = g;
        foreach (AchievementCard c in cards) c.QueueFree();
        cards.Clear();
        pendingPictures.Clear();
        IEnumerable<AchievementDef> list = g?.Achievements ?? new List<AchievementDef>();
        if (filter == Filter.Unlocked) list = list.Where(a => Svc.IsUnlocked(a.Id));
        if (filter == Filter.Locked) list = list.Where(a => !Svc.IsUnlocked(a.Id));
        foreach (AchievementDef a in list)
        {
            var c = new AchievementCard(this, a);
            cards.Add(c);
            grid.AddChild(c);
        }
        if (selected == null || selected.Group != g || !cards.Any(c => c.Def == selected)) selected = cards.FirstOrDefault()?.Def;
        empty.Visible = cards.Count == 0;
        UpdateEmptyText();
        scroll.ScrollVertical = 0;
        FitColumns();
        Refresh();
    }

    void UpdateEmptyText()
    {
        empty.Text = group == null || group.Achievements.Count == 0
            ? AchievementStyle.T(Lang, "No achievements here yet.", "まだ実績はありません。")
            : AchievementStyle.T(Lang, "Nothing matches this filter.", "該当する実績はありません。");
    }

    internal void Select(AchievementDef a)
    {
        selected = a;
        Refresh();
    }

    internal AchievementGroup? Group => group;
    internal AchievementDef? Selected => selected;

    void Refresh()
    {
        QueueRedraw();
        titleBar.QueueRedraw();
        header.QueueRedraw();
        foreach (Node n in sidebarList.GetChildren()) (n as CanvasItem)?.QueueRedraw();
        foreach (AchievementCard c in cards) c.QueueRedraw();
        foreach (Pill p in pills) p.Refresh();
        UpdateEmptyText();
        detail.Refresh();
    }

    public abstract partial class Clickable : Control
    {
        protected readonly AchievementsScreen Screen;
        protected bool Hover;
        protected Clickable(AchievementsScreen screen)
        {
            Screen = screen;
            FocusMode = FocusModeEnum.All;
            MouseDefaultCursorShape = CursorShape.PointingHand;
            MouseEntered += () => { Hover = true; QueueRedraw(); };
            MouseExited += () => { Hover = false; QueueRedraw(); };
            FocusEntered += () => { OnFocus(); QueueRedraw(); };
            FocusExited += QueueRedraw;
        }
        internal void ActivateFromPad() => Activate();
        protected abstract void Activate();
        protected virtual void OnFocus() { }
        public override void _GuiInput(InputEvent e)
        {
            if (e is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } || e.IsActionPressed("ui_accept"))
            {
                AcceptEvent();
                Activate();
            }
        }
        protected AchievementService Svc => AchievementService.Instance;
        protected AchievementLanguage Lang => Svc.Language;
    }

    public partial class Pill : Clickable
    {
        readonly Func<string> text;
        readonly Func<bool> on;
        readonly Action click;
        readonly float minWidth;
        public Pill(AchievementsScreen s, Func<string> text, Func<bool> on, Action click, float minWidth, float height) : base(s)
        {
            this.text = text; this.on = on; this.click = click; this.minWidth = minWidth;
            FocusMode = FocusModeEnum.None;
            CustomMinimumSize = new Vector2(minWidth, height);
            Refresh();
        }
        public void Refresh()
        {
            float w = Mathf.Max(minWidth, AchievementStyle.Regular.GetStringSize(text(), HorizontalAlignment.Left, -1, 16).X + 30);
            CustomMinimumSize = new Vector2(w, CustomMinimumSize.Y);
            QueueRedraw();
        }
        protected override void Activate() { click(); Screen.Refresh(); }
        public override void _Draw()
        {
            bool active = on();
            var r = new Rect2(Vector2.Zero, Size);
            AchievementStyle.Box(this, r,
                active ? AchievementStyle.FillOn : Hover ? AchievementStyle.FillHover : AchievementStyle.Fill,
                active ? Colors.White : Hover ? AchievementStyle.BorderHover : AchievementStyle.Border);
            Font f = AchievementStyle.Regular;
            DrawString(f, new Vector2(0, Size.Y / 2 + 6), text(), HorizontalAlignment.Center, Size.X, 16,
                active ? AchievementStyle.ButtonText : Colors.White);
        }
    }

    partial class TitleBar : Control
    {
        public TitleBar() { CustomMinimumSize = new Vector2(0, 40); }
        public override void _Draw()
        {
            var svc = AchievementService.Instance;
            var l = svc.Language;
            var (u, t) = svc.CountAll();
            float p = t == 0 ? 0 : (float)u / t;
            string title = AchievementStyle.T(l, "Achievements", "実績");
            DrawString(AchievementStyle.Bold, new Vector2(0, 32), title, HorizontalAlignment.Left, -1, 30, AchievementStyle.Text);
            float x = AchievementStyle.Bold.GetStringSize(title, HorizontalAlignment.Left, -1, 30).X + 14;
            DrawString(AchievementStyle.Jp, new Vector2(x, 32), AchievementStyle.T(l, "実績", "Achievements"), HorizontalAlignment.Left, -1, 17, AchievementStyle.TextFaint);

            float bw = 220, bx = Size.X - bw - 14;
            string stat = $"{u} / {t}  ・  {Mathf.RoundToInt(p * 100)}%";
            DrawString(AchievementStyle.Bold, new Vector2(bx, 18), stat, HorizontalAlignment.Right, bw, 15, AchievementStyle.TextDim);
            ProgressBar(this, new Rect2(bx, 26, bw, 8), p);
        }
    }

    internal static void ProgressBar(CanvasItem ci, Rect2 bar, float p)
    {
        AchievementStyle.Box(ci, bar, new Color(0, 0, 0, 0.3f), new Color(1, 1, 1, 0.3f), bar.Size.Y / 2, 1);
        if (p <= 0) return;
        var fill = new Rect2(bar.Position, new Vector2(Mathf.Max(bar.Size.X * p, bar.Size.Y), bar.Size.Y));
        Vector2[] fs = AchievementStyle.RoundRect(fill, bar.Size.Y / 2, 4);
        var cols = fs.Select(v => AchievementStyle.Link.Lerp(Colors.White, (v.X - bar.Position.X) / bar.Size.X)).ToArray();
        ci.DrawPolygon(fs, cols);
    }

    partial class CategoryLabel : Control
    {
        readonly AchievementCategory cat;
        public CategoryLabel(AchievementCategory cat) { this.cat = cat; CustomMinimumSize = new Vector2(0, 30); }
        public override void _Draw()
        {
            var l = AchievementService.Instance.Language;
            string t = cat.Title.Get(l);
            if (l == AchievementLanguage.English) t = t.ToUpperInvariant();
            DrawString(AchievementStyle.Bold, new Vector2(2, 22), t, HorizontalAlignment.Left, Size.X - 2, 13, AchievementStyle.TextFaint);
            float w = AchievementStyle.Bold.GetStringSize(t, HorizontalAlignment.Left, -1, 13).X + 10;
            if (w < Size.X) DrawLine(new Vector2(w, 17), new Vector2(Size.X - 4, 17), AchievementStyle.Line, 1);
        }
    }

    partial class GroupRow : Clickable
    {
        readonly AchievementGroup g;
        public GroupRow(AchievementsScreen s, AchievementGroup g) : base(s)
        {
            this.g = g;
            FocusMode = FocusModeEnum.None;
            CustomMinimumSize = new Vector2(0, 42);
            if (!s.AvailableGroups.Contains(g.Id))
            {
                MouseFilter = MouseFilterEnum.Ignore;
                MouseDefaultCursorShape = CursorShape.Arrow;
                Modulate = new Color(1, 1, 1, 0.4f);
            }
        }
        protected override void Activate() => Screen.ShowGroup(g);
        public override void _Draw()
        {
            bool sel = Screen.Group == g;
            var r = new Rect2(Vector2.Zero, Size);
            var (u, t) = Svc.Count(g);
            bool none = t == 0;
            AchievementStyle.Box(this, r,
                sel ? AchievementStyle.FillOn : Hover ? AchievementStyle.FillHover : AchievementStyle.Fill,
                sel ? Colors.White : Hover ? AchievementStyle.BorderHover : new Color(1, 1, 1, 0.25f));

            var sw = new Rect2(8, 9, 24, 24);
            Vector2[] sws = AchievementStyle.RoundRect(sw, 4, 3);
            AchievementStyle.FillDiagonal(this, sws, sw, g.Deep, g.Light);
            AchievementStyle.Outline(this, sws, new Color(1, 1, 1, sel ? 1 : 0.7f), 1.5f);

            Color tc = sel ? AchievementStyle.ButtonText : none ? AchievementStyle.TextFaint : Colors.White;
            string title = (g.Short ?? g.Title).Get(Lang);
            DrawString(AchievementStyle.Regular, new Vector2(42, 27), AchievementStyle.Fit(title, AchievementStyle.Regular, 16, Size.X - 100), HorizontalAlignment.Left, -1, 16, tc);
            string right = none ? AchievementStyle.T(Lang, "Soon", "準備中") : $"{u}/{t}";
            Color rc = sel ? new Color(AchievementStyle.ButtonText, 0.7f) : AchievementStyle.TextFaint;
            DrawString(AchievementStyle.Bold, new Vector2(Size.X - 70, 27), right, HorizontalAlignment.Right, 60, 13, rc);
        }
    }

    partial class GroupHeader : Control
    {
        readonly AchievementsScreen s;
        public GroupHeader(AchievementsScreen s) { this.s = s; CustomMinimumSize = new Vector2(0, 124); ClipContents = true; }
        public override void _Draw()
        {
            var svc = AchievementService.Instance;
            AchievementGroup? g = s.Group;
            if (g == null) return;
            var r = new Rect2(Vector2.Zero, Size);
            DrawRect(new Rect2(r.Position + new Vector2(5, 6), r.Size - new Vector2(5, 6)), new Color(0, 0, 0, 0.35f));
            DrawRect(new Rect2(Vector2.Zero, Size - new Vector2(5, 6)), new Color(0.96f, 0.96f, 0.98f));
            var inner = new Rect2(3, 3, Size.X - 11, Size.Y - 12);
            DrawPolygon(new[] { inner.Position, new Vector2(inner.End.X, inner.Position.Y), inner.End, new Vector2(inner.Position.X, inner.End.Y) },
                new[] { g.Deep, g.Light, g.Light.Darkened(0.15f), g.Deep });

            DrawPolygon(new[] { new Vector2(inner.Position.X, inner.GetCenter().Y), new Vector2(inner.End.X, inner.GetCenter().Y), inner.End, new Vector2(inner.Position.X, inner.End.Y) },
                new[] { new Color(0, 0, 0, 0), new Color(0, 0, 0, 0), new Color(0, 0, 0, 0.35f), new Color(0, 0, 0, 0.35f) });

            Texture2D? cover = svc.Texture(g.Cover);
            var cr = new Rect2(inner.Position + new Vector2(12, 12), new Vector2(inner.Size.Y - 24, inner.Size.Y - 24));
            if (cover != null)
            {
                DrawRect(cr.Grow(2), Colors.White);
                DrawTextureRect(cover, cr, false);
            }
            else
            {
                DrawRect(cr, new Color(0, 0, 0, 0.25f));
                DrawRect(cr, new Color(1, 1, 1, 0.5f), false, 2);
                AchievementStyle.Cup(this, cr.GetCenter() + new Vector2(0, -2), cr.Size.X * 0.42f, new Color(1, 1, 1, 0.4f));
            }

            var l = svc.Language;
            float x = cr.End.X + 18, w = inner.End.X - x - 16;
            AchievementStyle.Shadowed(this, l == AchievementLanguage.Japanese ? AchievementStyle.Jp : AchievementStyle.Bold, new Vector2(x, 42),
                AchievementStyle.Fit(g.Title.Get(l), AchievementStyle.Bold, 28, w), HorizontalAlignment.Left, w, 28, Colors.White);
            string sub = g.Subtitle != "" ? g.Subtitle : g.Title.Secondary(l);
            AchievementStyle.Shadowed(this, AchievementStyle.Jp, new Vector2(x, 66), AchievementStyle.Fit(sub, AchievementStyle.Jp, 15, w),
                HorizontalAlignment.Left, w, 15, new Color(1, 1, 1, 0.85f));

            var (u, t) = svc.Count(g);
            float p = t == 0 ? 0 : (float)u / t;
            float bw = Mathf.Min(w - 230, 300);
            if (t == 0)
            {
                AchievementStyle.Shadowed(this, AchievementStyle.Bold, new Vector2(x, 98), AchievementStyle.T(l, "COMING SOON", "準備中"),
                    HorizontalAlignment.Left, -1, 15, new Color(1, 1, 1, 0.8f));
                return;
            }
            ProgressBar(this, new Rect2(x, 86, bw, 8), p);
            AchievementStyle.Shadowed(this, AchievementStyle.Bold, new Vector2(x, 112), $"{u} / {t}  ・  {Mathf.RoundToInt(p * 100)}%",
                HorizontalAlignment.Left, -1, 13, new Color(1, 1, 1, 0.9f));

            float gx = x + bw + 22;
            foreach (AchievementGrade gr in new[] { AchievementGrade.Platinum, AchievementGrade.Gold, AchievementGrade.Silver, AchievementGrade.Bronze })
            {
                var list = g.Achievements.Where(a => a.Grade == gr).ToList();
                if (list.Count == 0) continue;
                var (gu, gt) = svc.Count(list);
                AchievementStyle.Gem(this, new Vector2(gx + 7, 90), 8, gr);
                AchievementStyle.Shadowed(this, AchievementStyle.Bold, new Vector2(gx + 18, 95), $"{gu}/{gt}", HorizontalAlignment.Left, -1, 13, Colors.White);
                gx += 54;
            }
        }
    }

    partial class AchievementCard : Clickable
    {
        public readonly AchievementDef Def;
        public AchievementCard(AchievementsScreen s, AchievementDef a) : base(s)
        {
            Def = a;
            CustomMinimumSize = new Vector2(240, 84);
            SizeFlagsHorizontal = SizeFlags.ExpandFill;
        }
        protected override void Activate() => Screen.Select(Def);
        protected override void OnFocus() => Screen.Select(Def);
        public override void _Draw()
        {
            bool sel = Screen.Selected == Def;
            bool got = Svc.IsUnlocked(Def.Id);
            bool vis = Svc.IsVisible(Def);
            Color grade = AchievementStyle.GradeColor(Def.Grade);
            var r = new Rect2(Vector2.Zero, Size);
            AchievementStyle.Box(this, r,
                sel ? new Color(1, 1, 1, 0.2f) : Hover ? new Color(1, 1, 1, 0.14f) : new Color(1, 1, 1, got ? 0.09f : 0.05f),
                sel ? Colors.White : Hover || HasFocus() ? AchievementStyle.BorderHover : got ? new Color(1, 1, 1, 0.4f) : new Color(1, 1, 1, 0.2f));

            var ir = new Rect2(10, 10, Size.Y - 20, Size.Y - 20);
            if (vis || got)
            {
                Texture2D? tex = null;
                if (Svc.IconLoaded(Def.Icon))
                    tex = got ? Svc.Texture(Def.Icon) : Svc.GreyTexture(Def.Icon);
                else if (!Screen.pendingPictures.Contains(this))
                    Screen.pendingPictures.Enqueue(this);
                if (tex != null)
                {
                    AchievementStyle.TextureRound(this, tex, ir, 6, got ? Colors.White : new Color(1, 1, 1, 0.75f));
                    AchievementStyle.Box(this, ir, Colors.Transparent, got ? grade : Colors.Gray);
                }
                else NoPicture(this, ir, 6, got);
            }
            else HiddenTile(this, ir, 6, 28);
            if (!got) Lock(this, ir.End - new Vector2(10, 10));

            float x = ir.End.X + 12, w = Size.X - x - 10;
            var l = Lang;
            string name = vis ? Def.Name.Get(l) : AchievementStyle.T(l, "Hidden achievement", "隠し実績");
            string sub = vis ? Def.Name.Secondary(l) : AchievementStyle.T(l, "隠し実績", "Hidden achievement");
            DrawString(AchievementStyle.Bold, new Vector2(x, 28), AchievementStyle.Fit(name, AchievementStyle.Bold, 14, w), HorizontalAlignment.Left, -1, 14,
                got ? Colors.White : AchievementStyle.TextDim);
            DrawString(AchievementStyle.Regular, new Vector2(x, 46), AchievementStyle.Fit(sub, AchievementStyle.Regular, 12, w), HorizontalAlignment.Left, -1, 12, AchievementStyle.TextFaint);

            AchievementStyle.Gem(this, new Vector2(x + 6, Size.Y - 17), 7, Def.Grade, got ? 1 : 0.5f);
            DrawString(AchievementStyle.Bold, new Vector2(x + 18, Size.Y - 12), AchievementStyle.GradeLabel(Def.Grade, l), HorizontalAlignment.Left, -1, 11,
                got ? grade : AchievementStyle.TextFaint);
            if (got && Svc.UnlockedAt(Def.Id) is DateTime when)
                DrawString(AchievementStyle.Regular, new Vector2(x, Size.Y - 12), when.ToLocalTime().ToString("yyyy-MM-dd"),
                    HorizontalAlignment.Right, w, 11, AchievementStyle.TextFaint);
        }
    }

    static void NoPicture(CanvasItem ci, Rect2 r, float radius, bool got)
    {
        AchievementStyle.Box(ci, r, new Color(0, 0, 0, 0.25f), new Color(1, 1, 1, got ? 0.45f : 0.3f), radius, 1.5f);
        AchievementStyle.Cup(ci, r.GetCenter() + new Vector2(0, -r.Size.Y * 0.02f), r.Size.X * 0.42f,
            got ? new Color(1f, 0.84f, 0.35f) : new Color(1, 1, 1, 0.35f));
    }
    internal static void HiddenTile(CanvasItem ci, Rect2 r, float radius, int fontSize)
    {
        AchievementStyle.Box(ci, r, new Color(0, 0, 0, 0.25f), new Color(1, 1, 1, 0.3f), radius, 1.5f);
        ci.DrawString(AchievementStyle.Bold, new Vector2(r.Position.X, r.GetCenter().Y + fontSize * 0.36f), "?",
            HorizontalAlignment.Center, r.Size.X, fontSize, AchievementStyle.TextFaint);
    }

    internal static void Lock(CanvasItem ci, Vector2 c, float k = 1)
    {
        ci.DrawCircle(c, 11 * k, AchievementStyle.Navy);
        ci.DrawArc(c, 11 * k, 0, Mathf.Tau, 24, new Color(1, 1, 1, 0.6f), 1.5f, true);
        ci.DrawArc(c + new Vector2(0, -2) * k, 3.6f * k, Mathf.Pi, Mathf.Tau, 12, Colors.White, 1.8f * k, true);
        ci.DrawRect(new Rect2(c + new Vector2(-5, -2) * k, new Vector2(10, 7.5f) * k), Colors.White);
    }

    partial class DetailPanel : Control
    {
        readonly AchievementsScreen s;
        readonly Pill reveal, unlock;
        float condBottom;

        public DetailPanel(AchievementsScreen s)
        {
            this.s = s;
            reveal = new Pill(s, () => AchievementStyle.T(L, "Show unlock condition", "解除条件を見る"), () => false, () =>
            {
                if (s.Selected != null) AchievementService.Instance.Reveal(s.Selected.Id);
            }, 0, 36);
            unlock = new Pill(s, () => s.Selected != null && AchievementService.Instance.IsUnlocked(s.Selected.Id) ? "Lock (test)" : "Unlock (test)", () => false, () =>
            {
                if (s.Selected == null) return;
                var svc = AchievementService.Instance;
                if (svc.IsUnlocked(s.Selected.Id)) svc.Lock(s.Selected.Id); else svc.Unlock(s.Selected.Id);
            }, 0, 36);
            AddChild(reveal);
            AddChild(unlock);
        }

        static AchievementLanguage L => AchievementService.Instance.Language;

        public void Refresh()
        {
            var a = s.Selected;
            var svc = AchievementService.Instance;
            reveal.Visible = a != null && !svc.IsVisible(a);
            unlock.Visible = a != null && s.DebugTools;
            reveal.Refresh();
            unlock.Refresh();
            QueueRedraw();
        }

        public override void _Draw()
        {
            var svc = AchievementService.Instance;
            var r = new Rect2(Vector2.Zero, Size);
            AchievementStyle.Box(this, r, new Color(0, 0, 0, 0.18f), new Color(1, 1, 1, 0.3f), 8, 1.5f);
            AchievementDef? a = s.Selected;
            if (a == null) return;

            bool got = svc.IsUnlocked(a.Id), vis = svc.IsVisible(a);
            Color grade = AchievementStyle.GradeColor(a.Grade);
            var l = svc.Language;
            float pad = 22, w = Size.X - pad * 2;

            float side = Mathf.Min(168, w);
            var ir = new Rect2((Size.X - side) / 2, 22, side, side);
            if (got) for (int i = 5; i >= 1; i--) DrawCircle(ir.GetCenter(), side * 0.45f + i * 8, new Color(grade, 0.04f));
            if (vis || got)
            {
                Texture2D? tex = got ? svc.Texture(a.Icon) : svc.GreyTexture(a.Icon);
                if (tex != null)
                {
                    AchievementStyle.TextureRound(this, tex, ir, 10, Colors.White, 0.02f);
                    AchievementStyle.Box(this, ir, Colors.Transparent, got ? grade : Colors.Gray, 10, 4);
                }
                else NoPicture(this, ir, 10, got);
            }
            else HiddenTile(this, ir, 10, 64);
            if (!got) Lock(this, ir.End - new Vector2(14, 14), 1.5f);

            float y = ir.End.Y + 28;
            string gl = AchievementStyle.GradeLabel(a.Grade, l);
            float glw = AchievementStyle.Bold.GetStringSize(gl, HorizontalAlignment.Left, -1, 12).X;
            float gx = (Size.X - glw - 20) / 2;
            AchievementStyle.Gem(this, new Vector2(gx + 6, y - 4), 8, a.Grade);
            DrawString(AchievementStyle.Bold, new Vector2(gx + 20, y), gl, HorizontalAlignment.Left, -1, 12, grade);
            y += 14;

            string name = vis ? a.Name.Get(l) : AchievementStyle.T(l, "Hidden achievement", "隠し実績");
            y = Wrapped(name, AchievementStyle.Bold, 21, y, w, pad, Colors.White, HorizontalAlignment.Center);
            string sub = vis ? a.Name.Secondary(l) : AchievementStyle.T(l, "隠し実績", "Hidden achievement");
            if (sub != "") y = Wrapped(sub, AchievementStyle.Regular, 14, y + 2, w, pad, AchievementStyle.TextDim, HorizontalAlignment.Center);

            y += 14;
            DrawLine(new Vector2(pad, y), new Vector2(Size.X - pad, y), AchievementStyle.Line, 1);
            y += 24;
            DrawString(AchievementStyle.Bold, new Vector2(pad, y), AchievementStyle.T(l, "HOW TO UNLOCK  ・  解除条件", "解除条件  ・  HOW TO UNLOCK"),
                HorizontalAlignment.Left, w, 12, AchievementStyle.TextFaint);
            y += 8;
            if (vis)
            {
                y = Wrapped(a.Description.Get(l), AchievementStyle.Regular, 16, y + 4, w, pad, Colors.White, HorizontalAlignment.Left);
                string d2 = a.Description.Secondary(l);
                if (d2 != "") y = Wrapped(d2, AchievementStyle.Regular, 14, y + 2, w, pad, AchievementStyle.TextDim, HorizontalAlignment.Left);
            }
            else
            {
                y = Wrapped(AchievementStyle.T(l, "This is a hidden achievement. Its condition may spoil the story.",
                    "隠し実績です。条件にはネタバレが含まれる場合があります。"), AchievementStyle.Regular, 15, y + 4, w, pad, AchievementStyle.TextDim, HorizontalAlignment.Left);
            }
            condBottom = y;

            string status;
            if (got && svc.UnlockedAt(a.Id) is DateTime when)
                status = AchievementStyle.T(l, "Unlocked ", "解除日 ") + when.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
            else status = AchievementStyle.T(l, "Not unlocked yet", "未解除");
            var sr = new Rect2(pad, Size.Y - 52, w, 34);
            AchievementStyle.Box(this, sr, got ? new Color(grade, 0.18f) : new Color(1, 1, 1, 0.06f), got ? new Color(grade, 0.7f) : new Color(1, 1, 1, 0.2f), 6, 1.5f);
            DrawString(AchievementStyle.Bold, new Vector2(pad, sr.GetCenter().Y + 5), status, HorizontalAlignment.Center, w, 14, got ? grade : AchievementStyle.TextFaint);
            PlaceButtons(sr.Position.Y);
        }

        void PlaceButtons(float statusTop)
        {
            float y = condBottom + 14;
            foreach (Pill p in new[] { reveal, unlock })
            {
                if (!p.Visible) continue;
                p.Size = new Vector2(p.CustomMinimumSize.X, 36);
                p.Position = new Vector2((Size.X - p.Size.X) / 2, Mathf.Min(y, statusTop - 46));
                y += 44;
            }
        }

        float Wrapped(string text, Font f, int size, float y, float w, float x, Color c, HorizontalAlignment align)
        {
            const TextServer.LineBreakFlag Flags = TextServer.LineBreakFlag.WordBound | TextServer.LineBreakFlag.Adaptive | TextServer.LineBreakFlag.Mandatory;
            Vector2 sz = f.GetMultilineStringSize(text, align, w, size, -1, Flags);
            DrawMultilineString(f, new Vector2(x, y + f.GetAscent(size)), text, align, w, size, -1, c, Flags);
            return y + Mathf.Max(sz.Y, f.GetHeight(size));
        }
    }
}
