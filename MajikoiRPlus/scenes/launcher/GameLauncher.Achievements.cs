using System.Linq;
using Godot;
using MajikoiRPlus.Achievements;
using MajikoiRPlus.Game;
using MajikoiRPlus.Mahjong;
using MajikoiRPlus.CardBattle;

namespace MajikoiRPlus.Launch;

public partial class GameLauncher
{
    private Button? _achievementsButton;
    private bool _achievementsOpen;
    private const float AchievementsWidth = 210;

    private bool HasAchievementGames => AllEntries.Any(entry => entry.CanStart);

    private static string AchievementGroupId(Entry entry) => entry.Game switch
    {
        GameId.Original => "majikoi",
        GameId.S => "majikoi-s",
        >= GameId.A1 and <= GameId.A5 => $"majikoi-a{entry.Game - GameId.A1 + 1}",
        GameId.Plus => "majikoi-a-plus",
        GameId.Ryouken => "ryouken-route-after",
        GameId.Spark => "majikoi-spark",
        GameId.Shakadou => "shakadou",
        >= GameId.DramaCd1 and <= GameId.DramaCd5 => $"drama-cd-{entry.Game - GameId.DramaCd1 + 1}",
        _ when entry.Scene == MahjongGame.ScenePath => "mahjong",
        _ when entry.Scene == CardBattleGame.ScenePath => "kawakami-taisen",
        _ => ""
    };

    private void AddAchievementsButton()
    {
        _achievementsButton = MakeButton("", new Vector2(AchievementsWidth, 36));
        _achievementsButton.Draw += DrawAchievementsButton;
        _achievementsButton.Pressed += ShowAchievements;
        _stage.AddChild(_achievementsButton);
        AchievementService.Instance.Changed += _achievementsButton.QueueRedraw;
        PlaceAchievementsButton();
    }

    private void PlaceAchievementsButton()
    {
        if (_achievementsButton == null || _gamesTab == null)
        {
            return;
        }

        _achievementsButton.Position = new Vector2(BandLeft + BandWidth - AchievementsWidth, _gamesTab.Position.Y);
        _achievementsButton.Disabled = !HasAchievementGames;
        _achievementsButton.Modulate = new Color(1, 1, 1, _achievementsButton.Disabled ? 0.45f : 1);
        _achievementsButton.MouseDefaultCursorShape = _achievementsButton.Disabled ? CursorShape.Arrow : CursorShape.PointingHand;
        _achievementsButton.TooltipText = T("Achievements", "実績");
        _achievementsButton.QueueRedraw();
    }

    private void DrawAchievementsButton()
    {
        Button button = _achievementsButton!;
        var (unlocked, total) = AchievementService.Instance.CountAll();
        Color text = button.IsHovered() ? Colors.White : new Color(1, 1, 1, 0.92f);
        float mid = button.Size.Y / 2;
        AchievementStyle.Cup(button, new Vector2(24, mid - 1), 13, AchievementStyle.GradeColor(AchievementGrade.Gold));
        Font font = _jp ? _japaneseFont : _latinLight;
        button.DrawString(font, new Vector2(44, mid + 6), T("Achievements", "実績"), HorizontalAlignment.Left, -1, 16, text);
        button.DrawString(_latin, new Vector2(0, mid + 5), $"{unlocked}/{total}", HorizontalAlignment.Right, button.Size.X - 14, 14, new Color(1, 1, 1, 0.65f));
    }

    private void ShowAchievements() => ShowAchievements(quiet: false);

    private void ShowAchievements(bool quiet)
    {
        if (_settings != null || !HasAchievementGames)
        {
            return;
        }

        if (!quiet)
        {
            PlaySound(_hoverSound);
        }

        var overlay = new Control { Size = Design, MouseFilter = MouseFilterEnum.Stop };
        overlay.AddChild(new ColorRect { Size = Design, Color = new Color(0, 0, 0, 0.6f), MouseFilter = MouseFilterEnum.Ignore });
        var frame = new Control { Position = new Vector2(BandLeft, 40), Size = new Vector2(BandWidth, Design.Y - 80) };
        overlay.AddChild(frame);
        var screen = new AchievementsScreen
        {
            AvailableGroups = AllEntries.Where(entry => entry.CanStart).Select(AchievementGroupId).ToHashSet()
        };
        screen.Closed += CloseSettings;
        frame.AddChild(screen);

        _settings = overlay;
        _achievementsOpen = true;
        _stage.AddChild(overlay);
        FitOverlay();
    }

    private void SyncAchievementLanguage()
    {
        if (AchievementService.Instance != null)
        {
            AchievementService.Instance.Language = _jp ? AchievementLanguage.Japanese : AchievementLanguage.English;
        }
    }
}
