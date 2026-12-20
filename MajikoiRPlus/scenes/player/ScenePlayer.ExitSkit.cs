using System;
using System.Collections.Generic;
using Godot;
using Nexas.Formats;
using Nexas.Runtime;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private const int ExitBanterFlag = 2;
    private const int ExitSkitSetting = 100002;

    private NexasVm.State? _exitSkitReturn;

    private bool ExitSkitEnabled
    {
        get => _originalGame
            ? OgConfig(118, 118) == 118
            : !_system.Config.TryGetValue(ExitSkitSetting, out int value) || value != 0;
        set
        {
            if (_originalGame)
            {
                SetOgConfig(118, value ? 118 : 119);
                return;
            }

            _system.Config[ExitSkitSetting] = value ? 1 : 0;
            SetSystemFlag(ExitBanterFlag, value ? 1 : 0);
        }
    }

    private bool StartExitSkit()
    {
        if (_originalGame)
        {
            return StartOriginalExitSkit();
        }

        if (_vm == null || _game?.SystemTable is not DatTable table || table.Rows.Count == 0 || !ExitSkitEnabled)
        {
            return false;
        }

        var entries = new List<(string Script, int Label)>();
        object[] system = table.Rows[0];
        for (int i = 0; i + 1 < system.Length; i++)
        {
            if (system[i] is string { Length: > 0 } script && script.EndsWith(".bin", StringComparison.OrdinalIgnoreCase) &&
                system[i + 1] is int label)
            {
                entries.Add((script, label));
            }
        }

        if (entries.Count < 2 || _game.LoadScript(entries[1].Script) == null)
        {
            return false;
        }

        SetSystemFlag(ExitBanterFlag, 1);
        SaveSystemData();
        _ogExiting = true;
        CloseAllMenus();
        SetAutoMode(false);
        SetSkipMode(false);
        (string exitScript, int exitLabel) = entries[1];
        Callable.From(() =>
        {
            ResetScreen();
            FadeOut(_bgm, 0);
            LoadScript(exitScript, exitLabel);
        }).CallDeferred();
        return true;
    }

    // Fork: texto de ayuda de ButtonEx.dat para "Play end-game skits" (Sí / No).
    private string ExitSkitTip(bool show)
    {
        if (_game?.ButtonsEx is DatTable table)
        {
            foreach (object[] row in table.Rows)
            {
                if (row.Length >= 12 && row[2] is int flag && flag == ExitBanterFlag && row[3] is int value &&
                    (value != 0) == show && row[11] is string text && text.Length > 0)
                {
                    return text;
                }
            }
        }

        return L("Play a character skit when exiting the game.");
    }

    private void AddExitSkitRows(Control page, int tab, Action reopen)
    {
        if (_originalGame || _game?.ButtonsEx is not DatTable table)
        {
            return;
        }

        foreach (object[] row in table.Rows)
        {
            if (row.Length < 12 || row[0] is not int rowTab || rowTab != tab || row[2] is not int flag || flag != ExitBanterFlag ||
                row[3] is not int value || row[5] is not int x || row[6] is not int y || row[8] is not int on || row[9] is not int off)
            {
                continue;
            }

            bool show = value != 0;
            bool chosen = show == ExitSkitEnabled;
            UiButton(page, chosen ? on : off, new Vector2(x, y), () =>
            {
                ExitSkitEnabled = show;
                reopen();
            }, row[11] as string ?? "");
        }
    }
}
