using System;
using Godot;
using MajikoiRPlus.Game;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private Color PhoneAccent => new(_originalGame ? "075955" : _a1Game ? "755735" : "15569f");
    private Color PhoneInk => new(_originalGame ? "093c3b" : _a1Game ? "392d20" : "163562");
    private Font? _phoneSettingsFont;
    private Font PhoneSettingsFont => _phoneSettingsFont ??= GD.Load<Font>("res://assets/ui/poppins/Poppins-Medium.ttf") ?? PhoneUiFont;

    private Label PhoneSettingLabel(string text, float u, int size = 20)
    {
        var label = new Label { Text = text, MouseFilter = MouseFilterEnum.Ignore, VerticalAlignment = VerticalAlignment.Center };
        label.AddThemeFontOverride("font", _system.Language == LanguagePacks.Japanese ? JapaneseUiFont : PhoneSettingsFont);
        label.AddThemeFontSizeOverride("font_size", Mathf.RoundToInt(size * u));
        label.AddThemeColorOverride("font_color", _originalGame ? new Color("fff8df") : _a1Game ? PhoneInk : Colors.White);
        label.AddThemeColorOverride("font_outline_color", _a1Game ? new Color("fffdf4") : _originalGame ? new Color("112a29") : PhoneInk);
        label.AddThemeConstantOverride("outline_size", Math.Max(1, Mathf.RoundToInt(3 * u)));
        return label;
    }

    private Button PhoneConfigArt(int row, string title, float u, float width)
    {
        var art = PhoneRowArt(row);
        var button = new Button
        {
            Text = art == null ? title : "",
            TooltipText = title,
            CustomMinimumSize = new Vector2(width * u, 56 * u),
            FocusMode = FocusModeEnum.None,
            MouseFilter = MouseFilterEnum.Pass,
            Flat = true,
        };
        if (art != null)
        {
            var icon = new TextureRect
            {
                Texture = art,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                MouseFilter = MouseFilterEnum.Ignore,
            };
            button.AddChild(icon);
            icon.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
            button.ButtonDown += () => icon.SelfModulate = new Color(1.3f, 1.3f, 1.3f);
            button.ButtonUp += () => icon.SelfModulate = Colors.White;
        }

        return button;
    }

    private Button PhoneSettingButton(string text, float u)
    {
        var button = new Button
        {
            Text = text,
            FocusMode = FocusModeEnum.None,
            MouseFilter = MouseFilterEnum.Pass,
        };
        button.AddThemeFontOverride("font", text == "日本語" || _system.Language == LanguagePacks.Japanese ? JapaneseUiFont : PhoneSettingsFont);
        button.AddThemeFontSizeOverride("font_size", Mathf.RoundToInt(20 * u));
        StyleBoxTexture Skin(int animation) => new()
        {
            Texture = BlankButton(animation),
            ContentMarginLeft = 4 * u,
            ContentMarginRight = 4 * u,
        };
        var idle = Skin(_originalGame ? 187 : 200);
        var lit = Skin(_originalGame ? 186 : 199);
        button.AddThemeStyleboxOverride("normal", idle);
        button.AddThemeStyleboxOverride("hover", idle);
        button.AddThemeStyleboxOverride("pressed", lit);
        button.AddThemeStyleboxOverride("hover_pressed", lit);
        Color on = _originalGame || _a1Game ? PhoneInk : Colors.White;
        Color off = _originalGame ? new Color("c2ede6") : _a1Game ? new Color("534838") : new Color("deedff");
        button.AddThemeColorOverride("font_color", off);
        button.AddThemeColorOverride("font_hover_color", off);
        button.AddThemeColorOverride("font_pressed_color", on);
        button.AddThemeColorOverride("font_hover_pressed_color", on);
        return button;
    }

    private Texture2D? _phoneRowSheet;

    private Texture2D? PhoneRowSheet()
    {
        if (_phoneRowSheet != null)
        {
            return _phoneRowSheet;
        }

        if (!_originalGame && (_system.Language == LanguagePacks.English || _system.Language == LanguagePacks.Spanish && LanguagePacks.IsSGame(_gameDirectory)) && SystemAtlas() is Texture2D clean)
        {
            return _phoneRowSheet = clean;
        }

        var source = PhoneArt(_originalGame ? SystemInt(233, 68) : 84);
        if (source == null || source.GetWidth() != 770 || source.GetHeight() < 350)
        {
            return null;
        }

        using Image image = source.GetImage();
        if (image.GetSize() != source.GetSize())
        {
            image.Resize(770, source.GetHeight());
        }
        using Image blank = image.GetRegion(new Rect2I(390, 90, 190, 120));
        image.BlitRect(blank, new Rect2I(0, 0, 190, 120), new Vector2I(120, 90));
        return _phoneRowSheet = ImageTexture.CreateFromImage(image);
    }

    private PanelContainer PhoneSettingRow(VBoxContainer body, float u)
    {
        var panel = new PanelContainer { MouseFilter = MouseFilterEnum.Pass };
        var style = new StyleBoxEmpty
        {
            ContentMarginLeft = 20 * u,
            ContentMarginRight = 20 * u,
            ContentMarginTop = 5 * u,
            ContentMarginBottom = 5 * u,
        };
        panel.AddThemeStyleboxOverride("panel", style);
        body.AddChild(panel);
        if (PhoneRowSheet() is Texture2D atlas)
        {
            body.AddChild(new TextureRect
            {
                Texture = new AtlasTexture { Atlas = atlas, Region = new Rect2(10, 129, 750, 1), FilterClip = true },
                CustomMinimumSize = new Vector2(0, Math.Max(1, u)),
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                MouseFilter = MouseFilterEnum.Ignore,
            });
        }
        return panel;
    }

    private void PhoneChoices(VBoxContainer body, float u, string title, string[] options, int current, Action<int> select)
    {
        var line = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        line.AddThemeConstantOverride("separation", (int)(7 * u));
        PhoneSettingRow(body, u).AddChild(line);
        Label label = PhoneSettingLabel(title, u);
        label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        line.AddChild(label);
        bool wide = MobileSafeRect().Size.X > 820 * u;
        if (wide)
        {
            label.HorizontalAlignment = HorizontalAlignment.Right;
            line.AddChild(new Control { CustomMinimumSize = new Vector2(16 * u, 0), MouseFilter = MouseFilterEnum.Ignore });
        }

        var group = new ButtonGroup();
        for (int i = 0; i < options.Length; i++)
        {
            int index = i;
            Button button = PhoneSettingButton(options[i], u);
            button.CustomMinimumSize = new Vector2((options.Length > 2 ? 74 : wide ? 170 : 126) * u, 56 * u);
            button.ToggleMode = true;
            button.ButtonGroup = group;
            button.ButtonPressed = i == current;
            button.Pressed += () => select(index);
            line.AddChild(button);
        }
        if (wide)
        {
            line.AddChild(new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsStretchRatio = 0.65f, MouseFilter = MouseFilterEnum.Ignore });
        }
    }

    private void PhoneSection(VBoxContainer body, float u, string text)
    {
        var panel = new PanelContainer { MouseFilter = MouseFilterEnum.Ignore };
        var bar = new StyleBoxTexture
        {
            Texture = PhoneRowSheet(),
            RegionRect = _originalGame ? new Rect2(315, 60, 438, 20) : new Rect2(315, 53, 447, 35),
            ContentMarginLeft = 20 * u,
        };
        panel.AddThemeStyleboxOverride("panel", bar);
        Label title = PhoneSettingLabel(text, u, 21);
        title.CustomMinimumSize = new Vector2(0, 44 * u);
        title.AddThemeColorOverride("font_color", Colors.White);
        title.AddThemeConstantOverride("outline_size", Mathf.RoundToInt(3 * u));
        title.AddThemeColorOverride("font_outline_color", PhoneAccent);
        panel.AddChild(title);
        body.AddChild(panel);
    }

    private void PhoneSettingsBackground(Control root)
    {
        var background = new ColorRect
        {
            Color = new Color(_originalGame ? "236c68" : _a1Game ? "ead9b3" : "76b8ec"),
            MouseFilter = MouseFilterEnum.Ignore,
        };
        root.AddChild(background);
        background.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        if (PhoneRowSheet() is not Texture2D atlas)
        {
            return;
        }

        if (_phonePattern == null)
        {
            using Image source = atlas.GetImage();
            if (source.GetSize() != atlas.GetSize())
            {
                source.Resize(atlas.GetWidth(), atlas.GetHeight());
            }
            int height = _originalGame || _system.Language == LanguagePacks.Japanese ? 100 : 220;
            using Image pattern = source.GetRegion(new Rect2I(0, 110, 770, height));

            if (!_originalGame)
            {
                pattern.BlitRect(source, new Rect2I(360, 110, 192, height), new Vector2I(120, 0));
                for (int y = 0; y < height; y++)
                {
                    for (int x = 72; x < 120; x++)
                    {
                        Color paper = source.GetPixel(x + 240, 110 + y);
                        pattern.SetPixel(x, y, pattern.GetPixel(x, y).Lerp(paper, Mathf.SmoothStep(72, 120, x)));
                    }
                }
            }

            for (int line = 19; line < height; line += 20)
            {
                using Image strip = pattern.GetRegion(new Rect2I(0, line - 1, 770, 1));
                pattern.BlitRect(strip, new Rect2I(0, 0, 770, 1), new Vector2I(0, line));
            }
            _phonePattern = ImageTexture.CreateFromImage(pattern);
        }

        Vector2 size = GetViewportRect().Size;
        float tileHeight = Math.Max(1, size.X * _phonePattern.GetHeight() / 770);
        for (int i = 0; i * tileHeight < size.Y; i++)
        {
            background.AddChild(new TextureRect
            {
                Texture = _phonePattern,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                Position = new Vector2(0, Mathf.Round(i * tileHeight)),
                Size = new Vector2(size.X, Mathf.Round((i + 1) * tileHeight) - Mathf.Round(i * tileHeight)),
                FlipV = i % 2 == 1,
                MouseFilter = MouseFilterEnum.Ignore,
            });
        }
    }

    private Texture2D? _phonePattern;

    private void OpenPhoneConfig(Action? onClosed)
    {
        Control root = PhoneMenuRoot(onClosed);
        PhoneSettingsBackground(root);
        Rect2 safe = MobileSafeRect();
        float u = PhoneUnit;
        float width = Math.Min(1000 * u, safe.Size.X - 36 * u);
        var column = new VBoxContainer
        {
            Position = safe.Position + new Vector2((safe.Size.X - width) / 2, 12 * u),
            Size = new Vector2(width, safe.Size.Y - 24 * u),
            MouseFilter = MouseFilterEnum.Ignore,
        };
        column.AddThemeConstantOverride("separation", Mathf.RoundToInt(10 * u));
        root.AddChild(column);
        void Reopen() => OpenConfig(onClosed);
        Vector2 initialSize = GetViewportRect().Size;
        root.Resized += () =>
        {
            if (_phoneMenu == root && !ConfirmShowing() && GetViewportRect().Size != initialSize)
            {
                Callable.From(() =>
                {
                    if (_phoneMenu == root && _menuOpen)
                    {
                        Reopen();
                    }
                }).CallDeferred();
            }
        };

        HBoxContainer Bar()
        {
            var bar = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
            bar.AddThemeConstantOverride("separation", Mathf.RoundToInt(8 * u));
            column.AddChild(bar);
            return bar;
        }

        var header = Bar();
        Control heading = PhoneArt(_originalGame ? UiAnim(90) : 90) is Texture2D art
            ? new TextureRect
            {
                Texture = art,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspect,
                MouseFilter = MouseFilterEnum.Ignore,
            }
            : PhoneSettingLabel(MobileText("Config", "設定"), u, 32);
        heading.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        header.AddChild(heading);
        void ActionButton(int row, string title, Action action)
        {
            var button = PhoneConfigArt(UiRow(row), title, u, 112);
            button.Pressed += action;
            header.AddChild(button);
        }

        if (_vm != null && !IsSystemScript(_vm.ScriptName))
        {
            ActionButton(37, MobileText("Title", "タイトル"), () => Confirm(26, ReturnToTitle));
        }
        ActionButton(38, MobileText("Quit", "終了"), () => Confirm(27, QuitGame));
        ActionButton(39, MobileText("Close", "閉じる"), CloseMenu);

        var tabs = Bar();
        string[] titles = { MobileText("System", "システム"), MobileText("Text", "テキスト"), MobileText("Sound", "サウンド") };
        for (int i = 0; i < titles.Length; i++)
        {
            int tab = i;
            Button button = PhoneConfigArt((_originalGame ? 44 : 64) + i, titles[i], u, 100);
            if (_phoneConfigTab != i)
            {
                button.Modulate = new Color(0.77f, 0.79f, 0.82f);
            }
            button.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            button.Pressed += () =>
            {
                _phoneConfigTab = tab;
                Reopen();
            };
            tabs.AddChild(button);
        }

        if (!_originalGame)
        {
            Button reset = PhoneConfigArt(68, MobileText("Reset", "初期化"), u, Mathf.Clamp(width / u * 0.32f, 154, 290));
            reset.Pressed += () => Confirm(22, () =>
            {
                _system.Config.Clear();
                MarkSystemDirty();
                ApplyConfig();
                Reopen();
            });
            tabs.AddChild(reset);
        }

        var scroll = new ScrollContainer
        {
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            SizeFlagsVertical = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Pass,
        };
        column.AddChild(scroll);
        var body = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        body.AddThemeConstantOverride("separation", 0);
        scroll.AddChild(body);

        switch (_phoneConfigTab)
        {
            case 1:
                PhoneSection(body, u, MobileText("Dialogue", "メッセージ"));
                PhoneChoices(body, u, MobileText("Text size", "文字サイズ"), Array.ConvertAll(TextSizes, entry => entry.Short),
                    Array.FindIndex(TextSizes, entry => Mathf.IsEqualApprox(TextScale * 100, entry.Percent)),
                    index => SetTextSize(TextSizes[index].Percent));
                PhoneChoices(body, u, MobileText("Skip", "スキップ"), new[] { MobileText("Read only", "既読のみ"), MobileText("All", "すべて") },
                    SkipReadOnly ? 0 : 1, index => SetConfig(RowSkipMode, index == 0 ? 169 : 168));
                PhoneSlider(body, u, MobileText("Text speed", "文字速度"), RowTextSpeed, 70);
                PhoneSlider(body, u, MobileText("Auto speed", "オート速度"), RowAutoSpeed, 50);
                PhoneSlider(body, u, MobileText("Skip speed", "スキップ速度"), RowSkipSpeed, 80);
                PhoneSlider(body, u, MobileText("Window opacity", "ウィンドウ透明度"), RowWindowAlpha, 100);
                break;
            case 2:
                PhoneSection(body, u, MobileText("Volume", "音量"));
                PhoneSlider(body, u, MobileText("Master volume", "全体音量"), RowMasterVolume, 100);
                PhoneSlider(body, u, MobileText("Music", "BGM"), RowBgmVolume, 100);
                PhoneSlider(body, u, MobileText("Sound effects", "効果音"), RowSeVolume, 100);
                PhoneSlider(body, u, MobileText("Voices", "ボイス"), RowVoiceVolume, 100);
                PhoneSlider(body, u, MobileText("System voice", "システムボイス"), RowSystemVoiceVolume, 100);
                PhoneSection(body, u, MobileText("Character voices", "キャラクター別音声"));
                PhoneVoiceToggles(body, u);
                break;
            default:
                PhoneSystemSettings(body, u);
                break;
        }
    }

    private void PhoneSystemSettings(VBoxContainer body, float u)
    {
        string[] switches = { MobileText("On", "オン"), MobileText("Off", "オフ") };
        PhoneSection(body, u, MobileText("General", "一般"));
        PhoneChoices(body, u, MobileText("Touch effect", "タッチエフェクト"), switches, TouchSparkles.Enabled ? 0 : 1,
            index => TouchSparkles.Enabled = index == 0);
        PhoneChoices(body, u, MobileText("Exit skit", "終了時の寸劇"), switches, ExitSkitEnabled ? 0 : 1,
            index => ExitSkitEnabled = index == 0);
        if (!_originalGame || DramaCdConfig)
        {
            PhoneChoices(body, u, MobileText("Language", "言語"), new[] { "English", "日本語" },
                _system.Language == LanguagePacks.Japanese ? 1 : 0,
                index => Callable.From(() => SwitchLanguage(index == 0 ? LanguagePacks.English : LanguagePacks.Japanese)).CallDeferred());
        }

        PhoneSection(body, u, MobileText("Ask for confirmation", "確認メッセージ"));
        void Prompt(int kind, string title)
        {
            int row = 137 + kind * 2;
            PhoneChoices(body, u, title, switches, ShouldAsk(kind) ? 0 : 1, index => SetConfig(row, row + index));
        }

        Prompt(AskSave, MobileText("Overwrite a save", "上書きセーブ"));
        Prompt(AskLoad, MobileText("Load a save", "ロード"));
        Prompt(AskQuickSave, MobileText("Quick save", "クイックセーブ"));
        Prompt(AskQuickLoad, MobileText("Quick load", "クイックロード"));
        Prompt(AskDelete, MobileText("Delete a save", "セーブデータ削除"));
        Prompt(AskPreviousChoice, MobileText("Previous choice", "前の選択肢へ"));
        Prompt(AskTitle, MobileText("Return to title", "タイトルへ戻る"));
        Prompt(AskQuit, MobileText("Quit game", "ゲーム終了"));
    }
}
