using System;
using Godot;
using MajikoiRPlus.Game;

namespace MajikoiRPlus.Player;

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

    // Fork: reproduce en bucle una animación de Interface.spm (duraciones en fotogramas a 60 fps).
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
        float textWidth = UiTexture(layout.TextTop)?.Texture.GetWidth() ?? 635;
        float rowWidth = layout.X + textWidth;
        var scroll = new ScrollContainer
        {
            Position = Vector2.Zero,
            // Fork: como el original, la lista termina donde acaba la barra (570) y los botones
            // TITLE/EXIT/BACK quedan en su propio bloque debajo, sin tapar las filas.
            Size = new Vector2(rowWidth, ABacklogListHeight),
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.ShowNever,
        };
        menu.AddChild(scroll);
        var list = new VBoxContainer { CustomMinimumSize = new Vector2(rowWidth, ABacklogListHeight) };
        Control? markedVoice = null, markedVoiceNormal = null;
        list.AddThemeConstantOverride("separation", 0);
        list.Alignment = BoxContainer.AlignmentMode.End;
        scroll.AddChild(list);

        foreach (LogEntry entry in _backlog)
        {
            var text = new Label
            {
                Text = (entry.Name.Length > 0 ? $"【{entry.Name}】\n" : "") + entry.Text,
                AutowrapMode = TextServer.AutowrapMode.WordSmart,
                Position = new Vector2(layout.X + layout.TextOffset, layout.Padding),
                Size = new Vector2(textWidth - layout.TextOffset * 2, 0),
                MouseFilter = MouseFilterEnum.Ignore,
            };
            StyleText(text);
            if (entry.Color is Color speakerColor)
            {
                text.AddThemeColorOverride("font_color", speakerColor);
            }

            float textHeight = text.GetMinimumSize().Y;
            if (textHeight <= 0)
            {
                textHeight = 30;
            }

            int height = (int)Math.Ceiling(textHeight) + layout.Padding * 2;
            var row = new Control { CustomMinimumSize = new Vector2(rowWidth, height), MouseFilter = MouseFilterEnum.Pass };
            list.AddChild(row);
            Control voiceNormal = ABacklogPanel(layout.VoiceTop, layout.X, height, 0);
            Control voiceHover = ABacklogPanel(layout.VoiceTop + 3, layout.X, height, 0);
            Control textNormal = ABacklogPanel(layout.TextTop, (int)textWidth, height, layout.X);
            Control textHover = ABacklogPanel(layout.TextTop + 3, (int)textWidth, height, layout.X);
            voiceHover.Visible = textHover.Visible = false;
            row.AddChild(voiceNormal);
            row.AddChild(voiceHover);
            row.AddChild(textNormal);
            row.AddChild(textHover);
            row.AddChild(text);

            if (entry.Voice.Length > 0 && UiTexture(layout.Icon) is { } icon)
            {
                string voice = entry.Voice;
                Vector2 size = icon.Texture.GetSize();
                TextureRect iconRect = UiButton(row, layout.Icon, new Vector2((layout.X - size.X) / 2, (height - size.Y) / 2) - icon.Origin, () => PlayVoice(voice));
                AnimateUi(iconRect, layout.Icon);
            }

            // Fork: cada celda se marca por separado (voz o texto), como en el original; la voz que
            // se está reproduciendo queda marcada.
            int hoverColumn = layout.X;
            void MarkCells(bool voiceOn, bool textOn)
            {
                bool keepVoice = ReferenceEquals(markedVoice, voiceHover);
                voiceHover.Visible = voiceOn || keepVoice;
                voiceNormal.Visible = !voiceHover.Visible;
                textHover.Visible = textOn;
                textNormal.Visible = !textOn;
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

            // Fork: toda la columna de la voz reproduce la voz; el resto de la fila salta a la línea.
            LogEntry clicked = entry;
            int voiceColumn = layout.X;
            if (entry.Point != null)
            {
                row.TooltipText = _system.Language == MajikoiRPlus.Game.LanguagePacks.Japanese ? "この行に戻る" : "Go back to this line";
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
                        if (markedVoice != null && IsInstanceValid(markedVoice) && !ReferenceEquals(markedVoice, voiceHover))
                        {
                            markedVoice.Visible = false;
                            if (markedVoiceNormal != null && IsInstanceValid(markedVoiceNormal))
                            {
                                markedVoiceNormal.Visible = true;
                            }
                        }

                        markedVoice = voiceHover;
                        markedVoiceNormal = voiceNormal;
                        voiceHover.Visible = true;
                        voiceNormal.Visible = false;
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
            thumb.Position = new Vector2(barX, top);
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
