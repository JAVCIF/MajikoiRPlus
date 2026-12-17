using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Nexas.Formats;

namespace MajiRemake.Player;

public partial class ScenePlayer
{
    private Control? _phoneMenu;
    private int _phoneSaveTab;
    private bool _phoneDeleteMode;

    private float PhoneUnit
    {
        get
        {
            Vector2 size = GetViewportRect().Size;
            return Math.Min(size.X, size.Y) / 600f;
        }
    }

    private bool PhoneMenuOpen => _phoneMenu != null && IsInstanceValid(_phoneMenu);

    private VBoxContainer OpenPhoneMenu(string title, Action? onClosed, out HBoxContainer tools, out ScrollContainer scroll,
        Texture2D? titleArt = null, bool allowTitle = true)
    {
        Control stageMenu = OpenMenu(onClosed);
        stageMenu.Visible = false;

        float u = PhoneUnit;
        Rect2 safe = MobileSafeRect();
        Vector2 size = GetViewportRect().Size;
        var root = new Control { MouseFilter = MouseFilterEnum.Stop };
        root.SetAnchorsPreset(LayoutPreset.FullRect);
        _mobileRoot?.AddChild(root);
        _phoneMenu = root;
        stageMenu.TreeExiting += () =>
        {
            if (IsInstanceValid(root))
            {
                root.QueueFree();
            }

            if (_phoneMenu == root)
            {
                _phoneMenu = null;
            }
        };

        var background = new ColorRect { Color = new Color(_mobileTint.Darkened(0.55f), 0.97f), MouseFilter = MouseFilterEnum.Ignore };
        background.SetAnchorsPreset(LayoutPreset.FullRect);
        root.AddChild(background);

        float pad = 10 * u;
        var column = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        column.SetAnchorsPreset(LayoutPreset.FullRect);
        column.OffsetLeft = safe.Position.X + pad;
        column.OffsetTop = safe.Position.Y + pad;
        column.OffsetRight = -(size.X - safe.End.X) - pad;
        column.OffsetBottom = -(size.Y - safe.End.Y) - pad;
        column.AddThemeConstantOverride("separation", (int)(8 * u));
        root.AddChild(column);

        var header = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        header.AddThemeConstantOverride("separation", (int)(8 * u));
        column.AddChild(header);
        if (titleArt != null)
        {
            header.AddChild(new TextureRect
            {
                Texture = titleArt,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspect,
                CustomMinimumSize = new Vector2(0, 40 * u),
                SizeFlagsHorizontal = SizeFlags.ExpandFill,
                MouseFilter = MouseFilterEnum.Ignore,
            });
        }
        else
        {
            Label heading = PhoneLabel(title, 26 * u);
            heading.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            header.AddChild(heading);
        }

        if (allowTitle && _vm != null && !IsSystemScript(_vm.ScriptName))
        {
            Button toTitle = PhoneArtButton(PhoneRowArt(UiRow(37)), MobileText("Title", "タイトル"), u);
            toTitle.Pressed += () => Confirm(26, ReturnToTitle);
            header.AddChild(toTitle);
        }

        Button quit = PhoneArtButton(PhoneRowArt(UiRow(38)), MobileText("Quit", "終了"), u);
        quit.Pressed += () => Confirm(27, QuitGame);
        header.AddChild(quit);

        Button close = PhoneArtButton(PhoneRowArt(UiRow(39)), MobileText("Close", "閉じる"), u);
        close.Pressed += CloseMenu;
        header.AddChild(close);

        tools = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        tools.AddThemeConstantOverride("separation", (int)(6 * u));
        column.AddChild(tools);

        scroll = new ScrollContainer
        {
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            SizeFlagsVertical = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Pass,
        };
        column.AddChild(scroll);
        var body = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        body.AddThemeConstantOverride("separation", (int)(8 * u));
        scroll.AddChild(body);
        return body;
    }

    private Rect2 MobileSafeRect()
    {
        Vector2 size = GetViewportRect().Size;
        var window = new Rect2(Vector2.Zero, size);
        if (OS.HasFeature("mobile"))
        {
            Rect2I area = DisplayServer.GetDisplaySafeArea();
            if (area.Size.X > 0 && area.Size.Y > 0)
            {
                return window.Intersection(new Rect2(area.Position, area.Size));
            }
        }

        return window;
    }

    private Label PhoneLabel(string text, float size, Color? colour = null, bool story = false)
    {
        var label = new Label { Text = text, MouseFilter = MouseFilterEnum.Ignore };
        label.AddThemeFontOverride("font", story ? PhoneTextFont : PhoneUiFont);
        label.AddThemeFontSizeOverride("font_size", (int)size);
        label.AddThemeColorOverride("font_color", colour ?? Colors.White);
        label.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, 0.8f));
        label.AddThemeConstantOverride("shadow_offset_x", 1);
        label.AddThemeConstantOverride("shadow_offset_y", 1);
        return label;
    }

    private Button PhoneButton(string text, float u, bool lit = false)
    {
        var button = new Button
        {
            Text = text,
            FocusMode = FocusModeEnum.None,
            CustomMinimumSize = new Vector2(70 * u, 40 * u),
        };
        button.AddThemeFontOverride("font", PhoneUiFont);
        button.AddThemeFontSizeOverride("font_size", (int)(17 * u));
        button.AddThemeColorOverride("font_color", Colors.White);
        button.AddThemeColorOverride("font_pressed_color", Colors.White);
        button.AddThemeColorOverride("font_hover_color", Colors.White);
        StyleBoxFlat normal = MobileBox(lit);
        button.AddThemeStyleboxOverride("normal", normal);
        button.AddThemeStyleboxOverride("hover", normal);
        button.AddThemeStyleboxOverride("pressed", MobileBox(true));
        button.AddThemeStyleboxOverride("focus", new StyleBoxEmpty());
        return button;
    }

    private Texture2D? PhoneArt(int animation, bool sOnly = false) =>
        (sOnly && _originalGame) || animation < 0 ? null : UiTexture(animation)?.Texture;

    private Texture2D? PhoneRowArt(int row, bool alternate = false, bool sOnly = false)
    {
        if (sOnly && _originalGame)
        {
            return null;
        }

        object[] data = ButtonRow(row);
        int animation = alternate && (int)data[4] >= 0 ? (int)data[4] : (int)data[3];
        return animation >= 0 ? UiTexture(animation)?.Texture : null;
    }

    private Button PhoneArtButton(Texture2D? art, string text, float u, bool lit = false)
    {
        Button button = PhoneButton(art == null ? text : "", u, lit);
        if (art == null)
        {
            return button;
        }

        button.TooltipText = text;
        float height = button.CustomMinimumSize.Y;
        float inner = height - 10 * u;
        float width = art.GetHeight() > 0 ? art.GetWidth() * inner / art.GetHeight() : inner;
        button.CustomMinimumSize = new Vector2(Math.Max(button.CustomMinimumSize.X, width + 16 * u), height);
        var picture = new TextureRect
        {
            Texture = art,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = MouseFilterEnum.Ignore,
            TextureFilter = TextureFilterEnum.Linear,
        };
        picture.SetAnchorsPreset(LayoutPreset.FullRect);
        picture.OffsetLeft = 8 * u;
        picture.OffsetRight = -8 * u;
        picture.OffsetTop = 5 * u;
        picture.OffsetBottom = -5 * u;
        button.AddChild(picture);
        return button;
    }

    private void PhoneConfirm(int windowAnimation, Action onYes, int kind)
    {
        float u = PhoneUnit;
        var overlay = new ColorRect { Color = new Color(0, 0, 0, 0.6f), MouseFilter = MouseFilterEnum.Stop };
        overlay.SetAnchorsPreset(LayoutPreset.FullRect);
        _padDialog = overlay;
        _phoneMenu!.AddChild(overlay);
        var center = new CenterContainer { MouseFilter = MouseFilterEnum.Ignore };
        center.SetAnchorsPreset(LayoutPreset.FullRect);
        overlay.AddChild(center);
        var column = new VBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        column.AddThemeConstantOverride("separation", (int)(12 * u));
        center.AddChild(column);

        bool dontAsk = false;
        var holder = new Control { MouseFilter = MouseFilterEnum.Ignore };
        column.AddChild(holder);
        var inner = new Control { Scale = new Vector2(u, u), MouseFilter = MouseFilterEnum.Ignore };
        holder.AddChild(inner);
        TextureRect window = UiPicture(inner, UiAnim(windowAnimation), Vector2.Zero);
        if (_originalGame && kind == AskBacklogJump && ResourceLoader.Exists(RewindWindowArt) &&
            GD.Load<Texture2D>(RewindWindowArt) is Texture2D rewind)
        {
            window.Texture = rewind;
        }

        inner.Position = -window.Position * u;
        holder.CustomMinimumSize = window.Size * u;

        if (kind >= 0)
        {
            object[] check = ButtonRow(UiRow(87));
            TextureRect mark = UiPicture(inner, (int)check[4], new Vector2((int)check[0], (int)check[1]));
            float pad = 14;
            var hit = new Control
            {
                Position = mark.Position - new Vector2(pad, pad),
                Size = mark.Size + new Vector2(pad * 2, pad * 2),
                MouseFilter = MouseFilterEnum.Stop,
            };
            inner.AddChild(hit);
            hit.GuiInput += @event =>
            {
                if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
                {
                    hit.AcceptEvent();
                    dontAsk = !dontAsk;
                    if (UiTexture(dontAsk ? (int)check[3] : (int)check[4]) is { } texture)
                    {
                        mark.Texture = texture.Texture;
                    }
                }
            };
        }

        var buttons = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        buttons.AddThemeConstantOverride("separation", (int)(16 * u));
        column.AddChild(buttons);
        Button yes = PhoneArtButton(PhoneRowArt(UiRow(85)), MobileText("Yes", "はい"), u);
        yes.Pressed += () =>
        {
            overlay.QueueFree();
            if (dontAsk)
            {
                StopAsking(kind);
            }

            onYes();
        };
        buttons.AddChild(yes);
        Button no = PhoneArtButton(PhoneRowArt(UiRow(86)), MobileText("No", "いいえ"), u);
        _padNo = no;
        no.Pressed += () => overlay.QueueFree();
        buttons.AddChild(no);
    }

    private PanelContainer PhoneCard(float u)
    {
        var card = new PanelContainer { MouseFilter = MouseFilterEnum.Pass, SizeFlagsHorizontal = SizeFlags.ExpandFill };
        StyleBoxFlat box = MobileBox(false);
        box.SetContentMarginAll(10 * u);
        card.AddThemeStyleboxOverride("panel", box);
        return card;
    }

    private static void OnTap(Control control, Action action)
    {
        Vector2 start = Vector2.Zero;
        bool down = false;
        control.GuiInput += @event =>
        {
            if (@event is not InputEventMouseButton { ButtonIndex: MouseButton.Left } click)
            {
                return;
            }

            if (click.Pressed)
            {
                down = true;
                start = click.GlobalPosition;
            }
            else if (down)
            {
                down = false;
                if (click.GlobalPosition.DistanceTo(start) < 24)
                {
                    Callable.From(action).CallDeferred();
                }
            }
        };
    }

    private void OpenPhoneBacklog()
    {
        float u = PhoneUnit;
        VBoxContainer body = OpenPhoneMenu(MobileText("Log", "バックログ"), null, out HBoxContainer tools, out ScrollContainer scroll);
        tools.Visible = false;
        float text = 22 * TextScale * u;
        foreach (LogEntry entry in _backlog)
        {
            PanelContainer card = PhoneCard(u);
            body.AddChild(card);
            var row = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
            row.AddThemeConstantOverride("separation", (int)(10 * u));
            card.AddChild(row);
            var lines = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore, SizeFlagsHorizontal = SizeFlags.ExpandFill };
            row.AddChild(lines);
            if (entry.Name.Length > 0)
            {
                lines.AddChild(PhoneLabel(entry.Name, text * 0.9f, SpeakerTextColor(entry.Name) ?? new Color(1f, 0.85f, 0.55f), story: true));
            }

            Label words = PhoneLabel(entry.Text, text, story: true);
            words.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            words.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            lines.AddChild(words);

            if (entry.Voice.Length > 0)
            {
                string voice = entry.Voice;
                Button play = PhoneButton("♪", u);
                play.CustomMinimumSize = new Vector2(48 * u, 48 * u);
                play.SizeFlagsVertical = SizeFlags.ShrinkCenter;
                play.Pressed += () => PlayVoice(voice);
                row.AddChild(play);
            }

            if (entry.Point != null)
            {
                LogEntry tapped = entry;
                OnTap(card, () => JumpToBacklogLine(tapped));
            }
        }

        Callable.From(() => scroll.ScrollVertical = (int)scroll.GetVScrollBar().MaxValue).CallDeferred();
    }

    private void OpenPhoneSaveLoad(bool save, Action? onClosed)
    {
        float u = PhoneUnit;
        VBoxContainer body = OpenPhoneMenu(save ? MobileText("Save", "セーブ") : MobileText("Load", "ロード"), onClosed,
            out HBoxContainer tools, out ScrollContainer _, PhoneArt(_originalGame ? UiAnim(save ? 88 : 89) : save ? 88 : 89));
        void Reopen() => OpenSaveLoad(save, onClosed);

        int autoFirst = _originalGame ? OgAutosaveFirst : 100;
        int autoCount = _originalGame ? OgAutosaveCount : 10;
        string[] tabNames = { "1–25", "26–50", "51–75", _originalGame ? $"76–{OgAutosaveFirst}" : "76–100", MobileText("Auto", "オート") };
        for (int i = 0; i < tabNames.Length; i++)
        {
            int tab = i;
            Button button = PhoneArtButton(PhoneRowArt(56 + i, sOnly: true), tabNames[i], u, _phoneSaveTab == i);
            button.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            button.CustomMinimumSize = new Vector2(0, 40 * u);
            button.Pressed += () =>
            {
                _phoneSaveTab = tab;
                Reopen();
            };
            tools.AddChild(button);
        }

        if (!save)
        {
            Button delete = PhoneArtButton(PhoneRowArt(62, alternate: !_phoneDeleteMode, sOnly: true), MobileText("Delete", "削除"), u, _phoneDeleteMode);
            delete.Pressed += () =>
            {
                _phoneDeleteMode = !_phoneDeleteMode;
                Reopen();
            };
            tools.AddChild(delete);
        }

        int first = _phoneSaveTab < 4 ? _phoneSaveTab * 25 : autoFirst;
        int count = _phoneSaveTab < 4 ? Math.Min(25, autoFirst - first) : autoCount;
        Vector2 thumbSize = new Vector2(144, 108) * (u * 0.75f);
        for (int index = 0; index < count; index++)
        {
            int slot = first + index;
            SaveData? data = ReadSlot(slot);
            PanelContainer card = PhoneCard(u);
            if (_phoneDeleteMode && !save)
            {
                card.SelfModulate = new Color(1.2f, 0.75f, 0.75f);
            }

            body.AddChild(card);
            var row = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
            row.AddThemeConstantOverride("separation", (int)(12 * u));
            card.AddChild(row);

            var thumb = new TextureRect
            {
                CustomMinimumSize = thumbSize,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                MouseFilter = MouseFilterEnum.Ignore,
            };
            if (data != null && SlotThumbnail(slot) is Image image)
            {
                thumb.Texture = ImageTexture.CreateFromImage(image);
            }

            var frame = new PanelContainer { MouseFilter = MouseFilterEnum.Ignore };
            frame.AddThemeStyleboxOverride("panel", new StyleBoxFlat { BgColor = new Color(0, 0, 0, 0.5f) });
            frame.AddChild(thumb);
            row.AddChild(frame);

            var lines = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore, SizeFlagsHorizontal = SizeFlags.ExpandFill };
            row.AddChild(lines);
            string number = slot >= autoFirst ? $"AUTO {slot - autoFirst + 1:00}" : $"No.{slot + 1:000}";
            lines.AddChild(PhoneLabel(data != null ? $"{number}   {data.Date}" : number, 17 * u, new Color(1f, 0.9f, 0.7f)));
            Label preview = PhoneLabel(data == null ? MobileText("NO DATA", "データなし")
                : (data.Name.Length > 0 ? $"【{data.Name}】" : "") + data.Text.Replace("\n", " "), 17 * u, story: data != null);
            preview.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            preview.MaxLinesVisible = 2;
            preview.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
            preview.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            lines.AddChild(preview);

            OnTap(card, () =>
            {
                if (_phoneDeleteMode && !save)
                {
                    if (data != null)
                    {
                        Confirm(21, () =>
                        {
                            DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath(SlotPath(slot, "json")));
                            DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath(SlotPath(slot, "png")));
                            DeleteOriginalSlotFile(slot);
                            Reopen();
                        });
                    }
                }
                else if (save)
                {
                    Image? picture = _menuThumbnail;
                    void Write()
                    {
                        WriteSlot(slot, picture);
                        Reopen();
                    }

                    if (data != null)
                    {
                        Confirm(18, Write);
                    }
                    else
                    {
                        Write();
                    }
                }
                else if (data != null)
                {
                    Confirm(19, () =>
                    {
                        _menuClosed = null;
                        RestoreSave(data);
                    });
                }
            });
        }
    }

    private int _phoneConfigTab;

    private void OpenPhoneConfig(Action? onClosed)
    {
        float u = PhoneUnit;
        VBoxContainer body = OpenPhoneMenu(MobileText("Config", "設定"), onClosed, out HBoxContainer tools, out ScrollContainer _, PhoneArt(_originalGame ? UiAnim(90) : 90));
        void Reopen() => OpenConfig(onClosed);

        _phoneConfigTab = Math.Clamp(_phoneConfigTab, 0, 1);
        (string Text, int Row)[] tabs = { (MobileText("Text", "テキスト"), 65), (MobileText("Sound", "サウンド"), 66) };
        for (int i = 0; i < tabs.Length; i++)
        {
            int tab = i;
            Button button = PhoneArtButton(PhoneRowArt(tabs[i].Row, sOnly: true), tabs[i].Text, u, _phoneConfigTab == i);
            button.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            button.Pressed += () =>
            {
                _phoneConfigTab = tab;
                Reopen();
            };
            tools.AddChild(button);
        }

        Button reset = PhoneArtButton(PhoneRowArt(68, sOnly: true), MobileText("Reset", "初期化"), u);
        reset.Pressed += () => Confirm(22, () =>
        {
            _system.Config.Clear();
            MarkSystemDirty();
            ApplyConfig();
            Reopen();
        });
        reset.Visible = !_originalGame;
        tools.AddChild(reset);

        switch (_phoneConfigTab)
        {
            case 1:
                PhoneSlider(body, u, MobileText("Master volume", "全体音量"), RowMasterVolume, 100);
                PhoneSlider(body, u, MobileText("Music", "BGM"), RowBgmVolume, 100);
                PhoneSlider(body, u, MobileText("Sound effects", "効果音"), RowSeVolume, 100);
                PhoneSlider(body, u, MobileText("Voices", "ボイス"), RowVoiceVolume, 100);
                PhoneSlider(body, u, MobileText("System voice", "システムボイス"), RowSystemVoiceVolume, 100);
                PhoneVoiceToggles(body, u);
                break;
            default:
                PhoneSlider(body, u, MobileText("Text speed", "文字速度"), RowTextSpeed, 70);
                PhoneSlider(body, u, MobileText("Auto speed", "オート速度"), RowAutoSpeed, 50);
                PhoneSlider(body, u, MobileText("Skip speed", "スキップ速度"), RowSkipSpeed, 80);
                PhoneSlider(body, u, MobileText("Window opacity", "ウィンドウ透明度"), RowWindowAlpha, 100);

                var sizes = new (string, bool, Action)[TextSizes.Length];
                for (int i = 0; i < TextSizes.Length; i++)
                {
                    int percent = TextSizes[i].Percent;
                    sizes[i] = (TextSizes[i].Short, Mathf.IsEqualApprox(TextScale * 100, percent), () =>
                    {
                        SetTextSize(percent);
                        Reopen();
                    });
                }

                PhoneChoiceRow(body, u, MobileText("Text size", "文字サイズ"), sizes);
                PhoneChoiceRow(body, u, MobileText("Skip", "スキップ"), new (string, bool, Action)[]
                {
                    (MobileText("Read only", "既読のみ"), SkipReadOnly, () =>
                    {
                        SetConfig(RowSkipMode, 169);
                        Reopen();
                    }),
                    (MobileText("All", "すべて"), !SkipReadOnly, () =>
                    {
                        SetConfig(RowSkipMode, 168);
                        Reopen();
                    }),
                });
                {
                    bool skit = ExitSkitEnabled;
                    PhoneChoiceRow(body, u, MobileText("Exit skit", "終了時の寸劇"), new (string, bool, Action)[]
                    {
                        (MobileText("On", "オン"), skit, () =>
                        {
                            ExitSkitEnabled = true;
                            Reopen();
                        }),
                        (MobileText("Off", "オフ"), !skit, () =>
                        {
                            ExitSkitEnabled = false;
                            Reopen();
                        }),
                    });
                }

                {
                    bool touch = MajiRemake.Game.TouchSparkles.Enabled;
                    PhoneChoiceRow(body, u, MobileText("Touch effect", "タッチエフェクト"), new (string, bool, Action)[]
                    {
                        (MobileText("On", "オン"), touch, () =>
                        {
                            MajiRemake.Game.TouchSparkles.Enabled = true;
                            Reopen();
                        }),
                        (MobileText("Off", "オフ"), !touch, () =>
                        {
                            MajiRemake.Game.TouchSparkles.Enabled = false;
                            Reopen();
                        }),
                    });
                }

                if (!_originalGame)
                {
                    string language = _system.Language;
                    PhoneChoiceRow(body, u, MobileText("Language", "言語"), new (string, bool, Action)[]
                    {
                        ("English", language == MajiRemake.Game.LanguagePacks.English,
                            () => SwitchLanguage(MajiRemake.Game.LanguagePacks.English)),
                        ("日本語", language == MajiRemake.Game.LanguagePacks.Japanese,
                            () => SwitchLanguage(MajiRemake.Game.LanguagePacks.Japanese)),
                    });
                }

                break;
        }
    }

    private void PhoneSlider(VBoxContainer body, float u, string title, int row, int fallback)
    {
        PanelContainer card = PhoneCard(u);
        body.AddChild(card);
        var lines = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        card.AddChild(lines);
        var top = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        lines.AddChild(top);
        Label name = PhoneLabel(title, 19 * u);
        name.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        top.AddChild(name);
        Label number = PhoneLabel(ConfigValue(row, fallback).ToString(), 19 * u, new Color(1f, 0.9f, 0.7f));
        top.AddChild(number);

        var slider = new HSlider
        {
            MinValue = 0,
            MaxValue = 100,
            Step = 1,
            Value = ConfigValue(row, fallback),
            FocusMode = FocusModeEnum.None,
            CustomMinimumSize = new Vector2(0, 40 * u),
            MouseFilter = MouseFilterEnum.Stop,
        };
        var track = new StyleBoxFlat { BgColor = new Color(0, 0, 0, 0.45f), ContentMarginTop = 6 * u, ContentMarginBottom = 6 * u };
        track.SetCornerRadiusAll((int)(6 * u));
        var fill = new StyleBoxFlat { BgColor = _mobileTint.Lightened(0.6f), ContentMarginTop = 6 * u, ContentMarginBottom = 6 * u };
        fill.SetCornerRadiusAll((int)(6 * u));
        slider.AddThemeStyleboxOverride("slider", track);
        slider.AddThemeStyleboxOverride("grabber_area", fill);
        slider.AddThemeStyleboxOverride("grabber_area_highlight", fill);
        Texture2D knob = PhoneKnob((int)(30 * u));
        slider.AddThemeIconOverride("grabber", knob);
        slider.AddThemeIconOverride("grabber_highlight", knob);
        slider.ValueChanged += value =>
        {
            SetConfig(row, (int)value);
            number.Text = ((int)value).ToString();
        };
        lines.AddChild(slider);
    }

    private static Texture2D PhoneKnob(int size)
    {
        var image = Image.CreateEmpty(size, size, false, Image.Format.Rgba8);
        float r = size / 2f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = new Vector2(x + 0.5f - r, y + 0.5f - r).Length();
                float a = Mathf.Clamp(r - d, 0, 1);
                Color c = d > r - 2.5f ? new Color(0.2f, 0.2f, 0.25f, a) : new Color(1, 1, 1, a);
                image.SetPixel(x, y, c);
            }
        }

        return ImageTexture.CreateFromImage(image);
    }

    private void PhoneChoiceRow(VBoxContainer body, float u, string title, (string Text, bool On, Action Pick)[] options)
    {
        PanelContainer card = PhoneCard(u);
        body.AddChild(card);
        var lines = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        lines.AddThemeConstantOverride("separation", (int)(6 * u));
        card.AddChild(lines);
        lines.AddChild(PhoneLabel(title, 19 * u));
        var row = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        row.AddThemeConstantOverride("separation", (int)(6 * u));
        lines.AddChild(row);
        foreach (var (text, on, pick) in options)
        {
            Button button = PhoneButton(text, u, on);
            button.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            if (on)
            {
                button.SelfModulate = new Color(1.5f, 1.4f, 0.9f);
            }

            Action chosen = pick;
            button.Pressed += () => chosen();
            row.AddChild(button);
        }
    }

    private void PhoneVoiceToggles(VBoxContainer body, float u)
    {
        var rows = new System.Collections.Generic.List<int>();
        if (_a1Game)
        {
            for (int at = A1VoiceFirst; at <= A1VoiceLast; at++)
            {
                rows.Add(A1PortRow(at));
            }
        }
        else if (_originalGame)
        {
            for (int row = 244; row <= 272; row++)
            {
                rows.Add(row);
            }
        }
        else
        {
            for (int row = 309; row <= 384; row++)
            {
                rows.Add(row);
            }
        }

        Func<int, bool> isOn = _originalGame ? r => OgConfig(r, 1) != 0 : r => ConfigValue(r, 1) != 0;
        Action<int, bool> setOn = _originalGame
            ? (r, v) => SetOgConfig(r, v ? 1 : 0)
            : (r, v) => SetConfig(r, v ? 1 : 0);

        var grid = new GridContainer
        {
            Columns = GetViewportRect().Size.X > GetViewportRect().Size.Y ? 4 : 2,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        grid.AddThemeConstantOverride("h_separation", (int)(6 * u));
        grid.AddThemeConstantOverride("v_separation", (int)(6 * u));
        body.AddChild(grid);
        foreach (int row in rows)
        {
            object[] data = ButtonRow(row);
            if ((int)data[3] < 0)
            {
                continue;
            }

            int toggle = row;
            bool on = isOn(toggle);
            Button button = PhoneButton("", u, on);
            button.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            button.CustomMinimumSize = new Vector2(0, 48 * u);
            button.TooltipText = (string)data[6];
            var art = UiTexture(on ? (int)data[3] : (int)data[4] >= 0 ? (int)data[4] : (int)data[3]);
            var picture = new TextureRect
            {
                Texture = art?.Texture,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                MouseFilter = MouseFilterEnum.Ignore,
                Modulate = on ? Colors.White : new Color(1, 1, 1, 0.45f),
            };
            picture.SetAnchorsPreset(LayoutPreset.FullRect);
            picture.OffsetLeft = 6 * u;
            picture.OffsetRight = -6 * u;
            picture.OffsetTop = 4 * u;
            picture.OffsetBottom = -4 * u;
            button.AddChild(picture);
            button.Pressed += () =>
            {
                bool now = !isOn(toggle);
                setOn(toggle, now);
                var texture = UiTexture(now ? (int)data[3] : (int)data[4] >= 0 ? (int)data[4] : (int)data[3]);
                picture.Texture = texture?.Texture;
                picture.Modulate = now ? Colors.White : new Color(1, 1, 1, 0.45f);
                StyleBoxFlat box = MobileBox(now);
                button.AddThemeStyleboxOverride("normal", box);
                button.AddThemeStyleboxOverride("hover", box);
            };
            grid.AddChild(button);
        }

        if (grid.GetChildCount() == 0)
        {
            grid.QueueFree();
            body.AddChild(PhoneLabel(MobileText("This game has no per-character voice settings here.",
                "このゲームにはキャラクター別のボイス設定がありません。"), 17 * u));
        }
    }

    private Control? _phoneViewer;

    private void OpenPhoneExtra(int mode)
    {
        float u = PhoneUnit;
        VBoxContainer body = OpenPhoneMenu(MobileText("Extras", "おまけ"), () =>
        {
            _extraMode = 0;
            Action? closed = _extraClosed;
            _extraClosed = null;
            closed?.Invoke();
        }, out HBoxContainer tools, out ScrollContainer _, PhoneArt(UiAnim(mode switch { 1 => 91, 2 => 92, 4 => 93, _ => 94 })), allowTitle: false);

        (string Text, int Mode)[] modes =
        {
            (MobileText("CG", "CG"), 1),
            (MobileText("Music", "音楽"), 2),
            (MobileText("Scenes", "回想"), 4),
            (MobileText("Events", "イベント"), 8),
        };
        for (int i = 0; i < modes.Length; i++)
        {
            var (text, target) = modes[i];
            Button button = PhoneArtButton(PhoneRowArt(UiRow(80 + i), alternate: target != mode), text, u, target == mode);
            button.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            button.Pressed += () =>
            {
                _extraPage = 0;
                ShowExtraMode(target);
            };
            tools.AddChild(button);
        }

        bool wide = GetViewportRect().Size.X > GetViewportRect().Size.Y;
        switch (mode)
        {
            case 1:
                PhoneCgGrid(body, u, wide);
                break;
            case 2:
                PhoneMusicList(body, u);
                break;
            case 4:
                PhoneReplayGrid(body, u, wide);
                break;
            default:
                PhoneEventList(body, u);
                break;
        }
    }

    private GridContainer PhoneGrid(VBoxContainer body, float u, bool wide)
    {
        var grid = new GridContainer
        {
            Columns = wide ? 4 : 2,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        grid.AddThemeConstantOverride("h_separation", (int)(8 * u));
        grid.AddThemeConstantOverride("v_separation", (int)(8 * u));
        body.AddChild(grid);
        return grid;
    }

    private PanelContainer PhoneTile(GridContainer grid, float u, Texture2D? picture, string caption)
    {
        PanelContainer card = PhoneCard(u);
        grid.AddChild(card);
        var lines = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        card.AddChild(lines);
        var image = new TextureRect
        {
            Texture = picture,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            CustomMinimumSize = new Vector2(0, 108 * u * 0.8f),
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        if (picture == null)
        {
            var locked = new ColorRect { Color = new Color(0, 0, 0, 0.55f), CustomMinimumSize = image.CustomMinimumSize, MouseFilter = MouseFilterEnum.Ignore };
            Label mark = PhoneLabel("？", 34 * u, new Color(1, 1, 1, 0.5f));
            mark.SetAnchorsPreset(LayoutPreset.FullRect);
            mark.HorizontalAlignment = HorizontalAlignment.Center;
            mark.VerticalAlignment = VerticalAlignment.Center;
            locked.AddChild(mark);
            lines.AddChild(locked);
        }
        else
        {
            lines.AddChild(image);
        }

        if (caption.Length > 0)
        {
            Label label = PhoneLabel(caption, 15 * u, new Color(1f, 0.9f, 0.7f));
            label.HorizontalAlignment = HorizontalAlignment.Center;
            lines.AddChild(label);
        }

        return card;
    }

    private void PhoneCgGrid(VBoxContainer body, float u, bool wide)
    {
        GridContainer grid = PhoneGrid(body, u, wide);
        int rows = _game?.CgMode?.Rows.Count ?? 0;
        for (int index = 0; index < rows; index++)
        {
            List<int> variants = CgVariants(index);
            List<int> open = variants.Where(VisualSeen).ToList();
            object[]? visual = open.Count > 0 ? _game?.VisualRow(open[0]) : null;
            PanelContainer tile = PhoneTile(grid, u, visual != null ? Thumbnail((string)visual[8]) : null, $"{open.Count}/{variants.Count}");
            if (open.Count > 0)
            {
                OnTap(tile, () => PhoneViewCg(open, 0));
            }
        }
    }

    private void PhoneViewCg(List<int> visuals, int index)
    {
        if (_phoneViewer != null && IsInstanceValid(_phoneViewer))
        {
            _phoneViewer.QueueFree();
        }

        var viewer = new Control { MouseFilter = MouseFilterEnum.Stop };
        viewer.SetAnchorsPreset(LayoutPreset.FullRect);
        var black = new ColorRect { Color = Colors.Black, MouseFilter = MouseFilterEnum.Ignore };
        black.SetAnchorsPreset(LayoutPreset.FullRect);
        viewer.AddChild(black);
        _mobileRoot?.AddChild(viewer);
        _phoneViewer = viewer;

        object[]? row = _game?.VisualRow(visuals[index]);
        if (row != null && _game!.LoadImage((string)row[8]) is Image baseImage)
        {
            Image picture = (Image)baseImage.Duplicate();
            if (row[9] is string overlayName && overlayName.Length > 0 && VisualOverlay(overlayName) is Image overlay)
            {
                if (picture.GetFormat() != overlay.GetFormat())
                {
                    picture.Convert(overlay.GetFormat());
                }

                picture.BlendRect(overlay, new Rect2I(Vector2I.Zero, overlay.GetSize()), new Vector2I((int)row[10], (int)row[11]));
            }

            var shown = new TextureRect
            {
                Texture = ImageTexture.CreateFromImage(picture),
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                MouseFilter = MouseFilterEnum.Ignore,
            };
            shown.SetAnchorsPreset(LayoutPreset.FullRect);
            viewer.AddChild(shown);
        }

        viewer.GuiInput += @event =>
        {
            if (@event is not InputEventMouseButton { Pressed: true } click)
            {
                return;
            }

            viewer.AcceptEvent();
            if (click.ButtonIndex == MouseButton.Left && index + 1 < visuals.Count)
            {
                Callable.From(() => PhoneViewCg(visuals, index + 1)).CallDeferred();
            }
            else
            {
                viewer.QueueFree();
                _phoneViewer = null;
            }
        };
    }

    private void PhoneMusicList(VBoxContainer body, float u)
    {
        PanelContainer controls = PhoneCard(u);
        body.AddChild(controls);
        var buttons = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        buttons.AddThemeConstantOverride("separation", (int)(6 * u));
        controls.AddChild(buttons);
        (string Text, int Row, Action Act)[] actions =
        {
            ("◀◀", 70, () => StepMusic(-1)),
            ("▶", 71, () => PlayMusicTrack(Math.Max(0, _musicTrack))),
            ("▶▶", 72, () => StepMusic(1)),
            ("■", 73, () => _bgm.Stop()),
        };
        foreach (var (text, row, act) in actions)
        {
            Button button = PhoneArtButton(PhoneRowArt(UiRow(row)), text, u);
            button.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            Action run = act;
            button.Pressed += () => run();
            buttons.AddChild(button);
        }

        DatTable? order = _game?.MusicMode;
        int count = order?.Rows.Count ?? 0;
        for (int index = 0; index < count; index++)
        {
            int bgm = order!.Rows[index][0] is int value ? value : index;
            bool open = _system.HeardBgm.Contains(bgm);
            PanelContainer card = PhoneCard(u);
            body.AddChild(card);
            card.AddChild(PhoneLabel($"{index + 1:00}   {(open ? _game!.BgmTitle(bgm) : "？？？")}", 19 * u,
                open ? Colors.White : new Color(1, 1, 1, 0.45f)));
            if (open)
            {
                int track = index;
                OnTap(card, () => PlayMusicTrack(track));
            }
        }
    }

    private void PhoneReplayGrid(VBoxContainer body, float u, bool wide)
    {
        GridContainer grid = PhoneGrid(body, u, wide);
        DatTable? scenes = _game?.Scenes;
        int count = scenes?.Rows.Count ?? 0;
        for (int index = 0; index < count; index++)
        {
            var visuals = scenes!.Rows[index].OfType<int>().Where(v => v >= 0).ToList();
            bool open = visuals.Count > 0 && (visuals.Any(VisualSeen) || ScriptArray(80, index) != 0);
            object[]? visual = open ? _game?.VisualRow(visuals[0]) : null;
            PanelContainer tile = PhoneTile(grid, u, visual != null ? Thumbnail((string)visual[8]) : null, $"{index + 1:00}");
            if (open)
            {
                int scene = index;
                OnTap(tile, () => StartModeScript("ReplayMode.bin", scene, 4));
            }
        }
    }

    private void PhoneEventList(VBoxContainer body, float u)
    {
        DatTable? events = _game?.Events;
        int count = events?.Rows.Count ?? 0;
        for (int index = 0; index < count; index++)
        {
            object[] row = events!.Rows[index];
            string script = row[4] as string ?? "";
            bool open = _system.PlayedScripts.Contains(script.ToLowerInvariant());
            string type = row[0] is int t ? _game!.EventTypeName(t) : "";
            PanelContainer card = PhoneCard(u);
            body.AddChild(card);
            Label label = PhoneLabel(open ? $"{row[1]}   {type}" : "？？？", 19 * u, open ? Colors.White : new Color(1, 1, 1, 0.45f));
            label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            card.AddChild(label);
            if (open)
            {
                int chosen = index;
                OnTap(card, () => StartModeScript("EventMode.bin", chosen, 8));
            }
        }
    }

    private bool ConfirmShowing()
    {
        foreach (Node child in _ui.GetChildren())
        {
            if (child is Control { ZIndex: 900 } box && !box.IsQueuedForDeletion())
            {
                return true;
            }
        }

        return false;
    }
}
