using System;
using Godot;
using MajiRemake.Game;

namespace MajiRemake.Player;

public partial class ScenePlayer
{
    private (int TextTop, int VoiceTop, int Icon, int ScrollBase, int X, int TextOffset, int Padding) ABacklogLayout()
    {
        object[]? row = _game?.SystemTable is { Rows.Count: > 0 } table ? table.Rows[0] : null;
        if (row != null)
        {
            for (int i = 3; i + 9 < row.Length; i++)
            {
                if (row[i - 1] is -1 && row[i - 2] is -1 && row[i - 3] is -1 && row[i] is int first && first > 0 &&
                    row[i + 5] is int last && last == first + 5 && row[i + 6] is int x && row[i + 7] is int offset &&
                    row[i + 8] is int padding)
                {
                    return (first, first - 6, first + 6, first + 7, x, offset, padding);
                }
            }
        }

        return (35, 29, 41, 42, 135, 10, 12);
    }

    private const float ABacklogListHeight = 570;

    // Loops an Interface.spm animation (durations are in frames at 60 fps).
    private void AnimateUi(TextureRect rect, int animation)
    {
        var frames = _game?.InterfaceAnimation(animation);
        if (frames == null || frames.Count < 2)
        {
            return;
        }

        Vector2 basePosition = rect.Position - (UiTexture(animation)?.Origin ?? Vector2.Zero);
        Tween tween = rect.CreateTween().SetLoops();
        foreach (var frame in frames)
        {
            var pattern = _game!.InterfacePattern(frame.Pattern);
            if (pattern == null)
            {
                continue;
            }

            Texture2D texture = Upscaler.Texture(pattern.Value.Image);
            Vector2 origin = pattern.Value.Origin;
            tween.TweenCallback(Callable.From(() =>
            {
                rect.Texture = texture;
                rect.Position = basePosition + origin;
                rect.Size = texture.GetSize();
            }));
            tween.TweenInterval(Math.Max(frame.Duration, 1) / 60.0);
        }
    }

    private Control ABacklogPanel(int top, int width, int height, int x)
    {
        var panel = new Control { Position = new Vector2(x, 0), Size = new Vector2(width, height), MouseFilter = MouseFilterEnum.Ignore };
        var upper = UiTexture(top);
        var middle = UiTexture(top + 1);
        var lower = UiTexture(top + 2);
        float topHeight = upper?.Texture.GetHeight() ?? 0;
        float bottomHeight = lower?.Texture.GetHeight() ?? 0;
        if (upper is { } u)
        {
            panel.AddChild(new TextureRect { Texture = u.Texture, Position = Vector2.Zero, MouseFilter = MouseFilterEnum.Ignore });
        }

        if (middle is { } m)
        {
            panel.AddChild(new TextureRect
            {
                Texture = m.Texture,
                Position = new Vector2(0, topHeight),
                Size = new Vector2(m.Texture.GetWidth(), Math.Max(0, height - topHeight - bottomHeight)),
                StretchMode = TextureRect.StretchModeEnum.Tile,
                MouseFilter = MouseFilterEnum.Ignore,
            });
        }

        if (lower is { } l)
        {
            panel.AddChild(new TextureRect { Texture = l.Texture, Position = new Vector2(0, height - bottomHeight), MouseFilter = MouseFilterEnum.Ignore });
        }

        return panel;
    }

    private void OpenABacklog()
    {
        var layout = ABacklogLayout();
        Control menu = OpenMenu(null);
        // The original does not show the track title in the backlog.
        HideBgmTitle();
        float textWidth = UiTexture(layout.TextTop)?.Texture.GetWidth() ?? 635;
        float rowWidth = layout.X + textWidth;
        var scroll = new ScrollContainer
        {
            Position = Vector2.Zero,
            // Like the original, the list ends where the scrollbar ends (570) and the
            // TITLE/EXIT/BACK buttons sit in their own block below, without covering the rows.
            Size = new Vector2(rowWidth, ABacklogListHeight),
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.ShowNever,
        };
        menu.AddChild(scroll);
        var list = new VBoxContainer { CustomMinimumSize = new Vector2(rowWidth, ABacklogListHeight) };
        list.AddThemeConstantOverride("separation", 0);
        list.Alignment = BoxContainer.AlignmentMode.End;
        scroll.AddChild(list);

        foreach (LogEntry entry in _backlog)
        {
            // Like the original: lines are not re-wrapped (the patch already breaks them),
            // continuation lines are indented after 「 and a line that does not fit is condensed
            // horizontally. The @s size of the message is kept (large free text, small notes).
            float available = textWidth - layout.TextOffset * 2;
            int fontSize = entry.TextSize > 0 ? entry.TextSize : (int)Math.Round(22 * TextScale);
            int pitch = (int)Math.Round(fontSize * 30f / 22f);
            string body = HangingIndentFull(entry.Text);
            var text = new Label
            {
                Text = (entry.Name.Length > 0 ? $"【{entry.Name}】\n" : "") + body,
                AutowrapMode = TextServer.AutowrapMode.Off,
                Position = new Vector2(layout.X + layout.TextOffset, layout.Padding),
                MouseFilter = MouseFilterEnum.Ignore,
            };
            StyleText(text);
            Font logFont = text.GetThemeFont("font");
            text.AddThemeFontSizeOverride("font_size", fontSize);
            text.AddThemeConstantOverride("line_spacing", Math.Max(0, pitch - (int)logFont.GetHeight(fontSize)));
            if (entry.Color is Color speakerColor)
            {
                text.AddThemeColorOverride("font_color", speakerColor);
            }

            string[] lines = text.Text.Split('\n');
            float longest = 0;
            foreach (string line in lines)
            {
                longest = Math.Max(longest, logFont.GetStringSize(line, HorizontalAlignment.Left, -1, fontSize).X);
            }

            float condense = longest > available ? Math.Max(0.6f, available / longest) : 1f;
            text.Scale = new Vector2(condense, 1f);
            float textHeight = lines.Length * pitch;
            text.Size = new Vector2(available / condense + 2, textHeight);

            // Minimum height: the top and bottom pieces of the cell (otherwise they overlap and
            // draw a stripe across one-line rows).
            float panelMin = (UiTexture(layout.TextTop)?.Texture.GetHeight() ?? 0) + (UiTexture(layout.TextTop + 2)?.Texture.GetHeight() ?? 0);
            int height = (int)Math.Ceiling(Math.Max(textHeight + layout.Padding * 2, panelMin));
            var row = new Control { CustomMinimumSize = new Vector2(rowWidth, height), MouseFilter = MouseFilterEnum.Pass };
            list.AddChild(row);
            // No voice: the voice cell stays empty (the background shows), like the original.
            Control voiceNormal = entry.Voice.Length > 0
                ? ABacklogPanel(layout.VoiceTop, layout.X, height, 0)
                : new Control { Size = new Vector2(layout.X, height), MouseFilter = MouseFilterEnum.Ignore };
            Control textNormal = ABacklogPanel(layout.TextTop, (int)textWidth, height, layout.X);
            row.AddChild(voiceNormal);
            row.AddChild(textNormal);
            row.AddChild(text);

            if (entry.Voice.Length > 0 && UiTexture(layout.Icon) is { } icon)
            {
                string voice = entry.Voice;
                Vector2 size = icon.Texture.GetSize();
                TextureRect iconRect = UiButton(row, layout.Icon, new Vector2((layout.X - size.X) / 2, (height - size.Y) / 2) - icon.Origin, () => PlayVoice(voice));
                AnimateUi(iconRect, layout.Icon);
            }

            // Each cell (voice or text) is highlighted on its own in white, like the original, only
            // while the mouse is over it.
            int hoverColumn = layout.X;
            Color lit = new(1.45f, 1.45f, 1.45f);
            void MarkCells(bool voiceOn, bool textOn)
            {
                voiceNormal.Modulate = voiceOn ? lit : Colors.White;
                textNormal.Modulate = textOn ? lit : Colors.White;
            }

            row.GuiInput += @event =>
            {
                if (@event is InputEventMouseMotion motion)
                {
                    bool inVoice = motion.Position.X < hoverColumn;
                    MarkCells(inVoice && entry.Voice.Length > 0, !inVoice);
                }
            };
            row.MouseExited += () => MarkCells(false, false);

            // The whole voice column plays the voice; the rest of the row jumps to the line.
            LogEntry clicked = entry;
            int voiceColumn = layout.X;
            if (entry.Point != null)
            {
                row.TooltipText = _system.Language == MajiRemake.Game.LanguagePacks.Japanese ? "この行に戻る" : "Go back to this line";
            }

            if (entry.Point != null || entry.Voice.Length > 0)
            {
                row.GuiInput += @event =>
                {
                    if (@event is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click)
                    {
                        return;
                    }

                    if (click.Position.X < voiceColumn && clicked.Voice.Length > 0)
                    {
                        row.AcceptEvent();
                        PlayVoice(clicked.Voice);
                    }
                    else if (clicked.Point != null)
                    {
                        row.AcceptEvent();
                        Callable.From(() => JumpToBacklogLine(clicked)).CallDeferred();
                    }
                };
            }
        }

        float barX = rowWidth;
        if (UiTexture(layout.ScrollBase) is { } bar)
        {
            menu.AddChild(new TextureRect { Texture = bar.Texture, Position = new Vector2(barX, 0) + bar.Origin, MouseFilter = MouseFilterEnum.Ignore });
        }

        float arrowHeight = UiTexture(128)?.Texture.GetHeight() ?? 35;
        float trackTop = arrowHeight;
        float trackHeight = ABacklogListHeight - arrowHeight * 2;
        var thumb = new Control { MouseFilter = MouseFilterEnum.Ignore };
        // Centre of the rail: the thumb is centred on it.
        float ThumbX()
        {
            var rail = UiTexture(layout.ScrollBase);
            var piece = UiTexture(layout.ScrollBase + 1);
            if (rail == null || piece == null)
            {
                return barX;
            }

            float centre = barX + rail.Value.Origin.X + rail.Value.Texture.GetWidth() / 2f;
            return Mathf.Round(centre - piece.Value.Texture.GetWidth() / 2f);
        }

        menu.AddChild(thumb);
        void UpdateThumb()
        {
            foreach (Node child in thumb.GetChildren())
            {
                child.QueueFree();
            }

            VScrollBar vbar = scroll.GetVScrollBar();
            double total = Math.Max(vbar.MaxValue, 1);
            float height = (float)Math.Clamp(trackHeight * vbar.Page / total, 20, trackHeight);
            float top = trackTop + (float)((trackHeight - height) * (total - vbar.Page <= 0 ? 1 : vbar.Value / (total - vbar.Page)));
            Control piece = ABacklogPanel(layout.ScrollBase + 1, 30, (int)height, 0);
            // Align with the rail using the pieces' origin.
            thumb.Position = new Vector2(ThumbX(), top);
            thumb.AddChild(piece);
        }

        scroll.GetVScrollBar().ValueChanged += _ => UpdateThumb();
        scroll.GetVScrollBar().Changed += UpdateThumb;
        Callable.From(() =>
        {
            scroll.ScrollVertical = (int)scroll.GetVScrollBar().MaxValue;
            UpdateThumb();
        }).CallDeferred();
        UiButton(menu, 128, new Vector2(barX, 0), () => scroll.ScrollVertical = Math.Max(0, scroll.ScrollVertical - 120));
        UiButton(menu, 129, new Vector2(barX, ABacklogListHeight - arrowHeight), () => scroll.ScrollVertical += 120);
        scroll.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelDown })
            {
                VScrollBar vbar = scroll.GetVScrollBar();
                if (scroll.ScrollVertical >= vbar.MaxValue - vbar.Page - 1)
                {
                    scroll.AcceptEvent();
                    Callable.From(CloseMenu).CallDeferred();
                }
            }
        };
        AddSystemBar(menu);
    }
}
