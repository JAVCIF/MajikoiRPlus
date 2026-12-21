using Godot;
using MajiRemake.Game;

namespace MajiRemake.Player;

// Engine notices like the original (red text on a dark box, bottom left), using the texts from the
// engine message table (EngineMessages). They follow the "Error messages" (row 101) and "Save/load
// notifications" (row 109) options.
public partial class ScenePlayer
{
    private enum NoticeKind
    {
        Error,
        Save,
    }

    private const int RowErrorNotices = 101;
    private const int RowSaveNotices = 109;

    private PanelContainer? _notice;
    private Label? _noticeLabel;
    private Tween? _noticeTween;

    private bool NoticeEnabled(NoticeKind kind) => kind == NoticeKind.Save
        ? ConfigValue(RowSaveNotices, RowSaveNotices) == RowSaveNotices
        : ConfigValue(RowErrorNotices, RowErrorNotices) == RowErrorNotices;

    // japanese: the text exactly as the exe has it (the table key); args fill %d / %s.
    // Notice text colour. The original paints negative ones red (…できません,
    // …ありません) and informative ones green (…しました, …戻りました); decided by the ending
    // of the Japanese message.
    private static readonly Color NoticeRed = new(1f, 0.16f, 0.16f);
    private static readonly Color NoticeGreen = new(0.3f, 1f, 0.3f);
    private static bool InformativeNotice(string japanese) => japanese.TrimEnd().EndsWith("ました", System.StringComparison.Ordinal);

    private void Notice(string japanese, NoticeKind kind = NoticeKind.Error, params object[] args)
    {
        string text = EngineMessages.Format(EngineMessages.Text(japanese, _system.Language), args)
            .Replace("@c", "").Replace("@n", "\n");
        Log(text);
        if (!NoticeEnabled(kind) || _ui == null)
        {
            return;
        }

        if (_notice == null || !IsInstanceValid(_notice))
        {
            _notice = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Ignore, ZIndex = 900 };
            _notice.AddThemeStyleboxOverride("panel", new StyleBoxFlat
            {
                BgColor = new Color(0.02f, 0.05f, 0.14f, 0.88f),
                ContentMarginLeft = 6, ContentMarginRight = 8, ContentMarginTop = 1, ContentMarginBottom = 2,
            });
            _noticeLabel = new Label { MouseFilter = Control.MouseFilterEnum.Ignore };
            _noticeLabel.AddThemeColorOverride("font_color", new Color(1f, 0.16f, 0.16f));
            _noticeLabel.AddThemeColorOverride("font_outline_color", new Color(0.15f, 0f, 0f));
            _noticeLabel.AddThemeConstantOverride("outline_size", 2);
            _noticeLabel.AddThemeFontSizeOverride("font_size", 16);
            _notice.AddChild(_noticeLabel);
            _ui.AddChild(_notice);
        }

        _noticeLabel!.AddThemeFontOverride("font", MessageFont);
        bool informative = InformativeNotice(japanese);
        _noticeLabel.AddThemeColorOverride("font_color", informative ? NoticeGreen : NoticeRed);
        _noticeLabel.AddThemeColorOverride("font_outline_color", informative ? new Color(0f, 0.12f, 0f) : new Color(0.15f, 0f, 0f));
        _noticeLabel.Text = text;
        _notice.ResetSize();
        _notice.Position = new Vector2(0, Screen.Y - _notice.Size.Y);
        _notice.Modulate = Colors.White;
        _notice.Visible = true;
        _noticeTween?.Kill();
        _noticeTween = _notice.CreateTween();
        _noticeTween.TweenInterval(2.0);
        _noticeTween.TweenProperty(_notice, "modulate:a", 0.0f, 0.4);
        PanelContainer shown = _notice;
        _noticeTween.TweenCallback(Callable.From(() => shown.Visible = false));
    }

    // Number the player sees: No.001.., AUTO 01.., and 1.. on the quick-save bar.
    private static int SlotNumber(int slot) => slot >= 200 ? slot - 199 : slot >= 100 ? slot - 99 : slot + 1;

    private void SavedNotice(int slot)
    {
        if (slot is >= 100 and < 200)
        {
            Notice("オートセーブしました", NoticeKind.Save);
        }
        else
        {
            Notice("%d番にセーブしました", NoticeKind.Save, SlotNumber(slot));
        }
    }

    private void LoadedNotice(int slot) => Notice("%d番をロードしました", NoticeKind.Save, SlotNumber(slot));

    private void NoVoiceNotice() => Notice("ボイスがありません");
}
