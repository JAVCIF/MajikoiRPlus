using System;
using Godot;
using MajikoiRPlus.Game;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private void ShotDebugSetup()
    {
        string game = OS.GetEnvironment("MAJI_SHOT");
        string folder = OS.GetEnvironment("MAJI_SHOT_DIR");
        if (string.IsNullOrEmpty(game) || string.IsNullOrEmpty(folder))
        {
            return;
        }

        LaunchDirectory = game switch
        {
            "og" => GameData.FindOriginalDirectory(),
            "s" => GameData.FindSDirectory(),
            "aplus" => GameData.FindPlusDirectory(),
            "a1" => GameData.FindA1Directory(),
            "dramacd" => GameData.FindDramaCdDirectory(1),
            _ => null,
        };
        GD.Print($"SHOT game={game} dir={LaunchDirectory}");
        bool resize = OS.GetEnvironment("MAJI_SHOT_RESIZE") == "1";
        SceneTree tree = GetTree();
        tree.CreateTimer(8).Timeout += () =>
        {
            _configTab = 0;
            OpenConfig(null);
            tree.CreateTimer(1.5).Timeout += () =>
            {
                ShotSave(System.IO.Path.Combine(folder, $"{game}_config.png"));
                if (!resize)
                {
                    tree.Quit();
                    return;
                }

                ChooseWindowSize(new Vector2I(1920, 1080), () => OpenConfig(null));
                tree.CreateTimer(2).Timeout += () =>
                {
                    GD.Print($"SHOT window={GetWindow().Size} viewport={GetViewport().GetVisibleRect().Size}");
                    ShotSave(System.IO.Path.Combine(folder, "resize_1920.png"));
                    ChooseWindowSize(DefaultWindowSize, () => OpenConfig(null));
                    tree.CreateTimer(1.5).Timeout += () =>
                    {
                        GD.Print($"SHOT window={GetWindow().Size}");
                        ShotSave(System.IO.Path.Combine(folder, $"{game}_config_800.png"));
                        tree.Quit();
                    };
                };
            };
        };
    }

    private void ShotSave(string path)
    {
        Image image = GetWindow().GetTexture().GetImage();
        image.SavePng(path);
        GD.Print($"SHOT saved {path} {image.GetSize()}");
    }
}
