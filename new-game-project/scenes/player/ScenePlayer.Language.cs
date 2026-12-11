using System;
using System.Text.Json;
using Godot;
using MajiRemake.Game;

namespace MajiRemake.Player;

// Language: the game ships in Japanese; English comes from the translation archives shipped in
// res://lang/en (see LanguagePacks). Chosen on first launch, changeable from Config (System tab).
public partial class ScenePlayer
{
    /// <summary>First launch: a plain two-button screen, before any game data is mounted.</summary>
    private void ShowLanguagePicker()
    {
        var picker = new Control { Size = Screen, MouseFilter = MouseFilterEnum.Stop, ZIndex = 4000 };
        _stage.AddChild(picker);
        picker.AddChild(new ColorRect { Size = Screen, Color = new Color(0.03f, 0.06f, 0.14f), MouseFilter = MouseFilterEnum.Ignore });

        var title = new Label
        {
            Text = "Select language\n言語を選択してください",
            HorizontalAlignment = HorizontalAlignment.Center,
            Position = new Vector2(0, 150),
            Size = new Vector2(800, 80),
            MouseFilter = MouseFilterEnum.Ignore,
        };
        title.AddThemeFontOverride("font", _font);
        title.AddThemeFontSizeOverride("font_size", 26);
        picker.AddChild(title);

        PickerButton(picker, "English", new Vector2(130, 290), () => ChooseFirstLanguage(picker, LanguagePacks.English));
        PickerButton(picker, "日本語", new Vector2(430, 290), () => ChooseFirstLanguage(picker, LanguagePacks.Japanese));

        var note = new Label
        {
            Text = "You can change this later in Config → System.\n後からコンフィグ（システム）で変更できます。",
            HorizontalAlignment = HorizontalAlignment.Center,
            Position = new Vector2(0, 430),
            Size = new Vector2(800, 50),
            MouseFilter = MouseFilterEnum.Ignore,
            Modulate = new Color(1, 1, 1, 0.6f),
        };
        note.AddThemeFontOverride("font", _font);
        note.AddThemeFontSizeOverride("font_size", 14);
        picker.AddChild(note);
    }

    private void PickerButton(Control parent, string text, Vector2 position, Action onPress)
    {
        var button = new Button { Text = text, Position = position, Size = new Vector2(240, 80), FocusMode = FocusModeEnum.None };
        button.AddThemeFontOverride("font", _font);
        button.AddThemeFontSizeOverride("font_size", 28);
        var normal = new StyleBoxFlat
        {
            BgColor = new Color(0.12f, 0.28f, 0.55f),
            BorderColor = new Color(0.75f, 0.85f, 1f),
            CornerRadiusTopLeft = 8,
            CornerRadiusTopRight = 8,
            CornerRadiusBottomLeft = 8,
            CornerRadiusBottomRight = 8,
        };
        normal.SetBorderWidthAll(2);
        var hover = (StyleBoxFlat)normal.Duplicate();
        hover.BgColor = new Color(0.2f, 0.4f, 0.75f);
        button.AddThemeStyleboxOverride("normal", normal);
        button.AddThemeStyleboxOverride("hover", hover);
        button.AddThemeStyleboxOverride("pressed", hover);
        button.Pressed += onPress;
        parent.AddChild(button);
    }

    private void ChooseFirstLanguage(Control picker, string language)
    {
        _system.Language = language;
        SaveSystemData();
        picker.QueueFree();
        StartGame();
    }

    /// <summary>
    /// Changes language while playing: remembers where the story is (or that it was at the
    /// title), then restarts the player scene so every picture and table is mounted afresh.
    /// The scripts' code is identical in both languages, so the saved position carries over.
    /// </summary>
    private void SwitchLanguage(string language)
    {
        if (_system.Language == language)
        {
            return;
        }

        string resume = "title";
        if (_vm != null && !IsSystemScript(_vm.ScriptName) && CanSave)
        {
            resume = JsonSerializer.Serialize(CaptureSave());
        }

        using (var file = FileAccess.Open(ResumeFile, FileAccess.ModeFlags.Write))
        {
            file?.StoreString(resume);
        }

        _system.Language = language;
        SaveSystemData();
        StopMovie();
        GetTree().ReloadCurrentScene();
    }

    /// <summary>The Language section added under the last row of the Config System tab.</summary>
    private float AddLanguageRow(Control page, float top)
    {
        var strip = new ColorRect
        {
            Position = new Vector2(55, top),
            Size = new Vector2(700, 34),
            Color = new Color(0.07f, 0.12f, 0.42f, 0.9f),
            MouseFilter = MouseFilterEnum.Ignore,
        };
        page.AddChild(strip);
        UiLabel(page, "Language / 言語", new Vector2(110, top + 4), 22);

        float y = top + 50;
        UiLabel(page, _system.Language == LanguagePacks.Japanese ? "言語" : "Language", new Vector2(160, y - 2), 15);
        LanguageOption(page, "English", LanguagePacks.English, new Vector2(360, y));
        LanguageOption(page, "日本語", LanguagePacks.Japanese, new Vector2(480, y));
        return y + 40;
    }

    private void LanguageOption(Control page, string text, string language, Vector2 at)
    {
        bool on = _system.Language == language;
        // Check button pictures from the confirm box: 180 on, 181 off (anchored at their centre).
        UiPicture(page, on ? 180 : 181, at + new Vector2(10, 10));
        Label label = UiLabel(page, text, at + new Vector2(26, 0), 15);
        var hit = new Control { Position = at, Size = new Vector2(110, 22), MouseFilter = MouseFilterEnum.Stop, TooltipText = text };
        page.AddChild(hit);
        hit.MouseEntered += () => label.Modulate = new Color(1.3f, 1.3f, 0.7f);
        hit.MouseExited += () => label.Modulate = Colors.White;
        hit.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
            {
                hit.AcceptEvent();
                Callable.From(() => SwitchLanguage(language)).CallDeferred();
            }
        };
    }
}
