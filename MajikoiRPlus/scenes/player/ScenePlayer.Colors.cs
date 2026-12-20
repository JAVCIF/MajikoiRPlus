using System;
using System.Collections.Generic;
using Godot;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private const int RowAllOtherColor = 210;

    private readonly Dictionary<int, Label> _colorNames = new();

    private int ColorGroups => _game?.FontColors?.Rows.Count ?? 0;

    private static int ColorRow(int group, int part) =>
        _a1Game ? A1PortRow(275 + group * 4 + part) : 261 + group * 4 + part;

    private (int Group, int Part) ColorOf(int row)
    {
        for (int k = 0; k < ColorGroups; k++)
        {
            for (int c = 0; c < 4; c++)
            {
                if (ColorRow(k, c) == row)
                {
                    return (k, c);
                }
            }
        }

        return (-1, -1);
    }

    private int ColorDefault(int group, int part)
    {
        var table = _game?.FontColors;
        if (table == null || group < 0 || group >= table.Rows.Count || part > 2)
        {
            return 100;
        }

        object[] row = table.Rows[group];
        int first = row.Length >= 5 ? 2 : 1;
        return row.Length > first + part && row[first + part] is int value
            ? (int)Math.Round(Math.Clamp(value, 0, 16) * 100 / 16.0)
            : 100;
    }

    private Color GroupColor(int group)
    {
        float Part(int c) => Math.Clamp(ConfigValue(ColorRow(group, c), ColorDefault(group, c)), 0, 100) / 100f;
        return new Color(Part(0), Part(1), Part(2));
    }

    private Color? SpeakerTextColor(string key)
    {
        int groups = ColorGroups;
        if (groups == 0)
        {
            return _game?.SpeakerColor(key);
        }

        int other = groups - 1;
        if (ConfigValue(RowAllOtherColor, 0) != 0)
        {
            return GroupColor(other);
        }

        if (key.Length == 0)
        {
            return null;
        }

        if (_game?.Characters != null)
        {
            foreach (object[] row in _game.Characters.Rows)
            {
                if (row.Length > 1 && row[0] is string name && string.Equals(name, key, StringComparison.OrdinalIgnoreCase) &&
                    row[1] is int group && group >= 0 && group < groups)
                {
                    return GroupColor(group);
                }
            }
        }

        for (int k = 0; k < groups; k++)
        {
            if (_game!.FontColors!.Rows[k][0] is string name && string.Equals(name, key, StringComparison.OrdinalIgnoreCase))
            {
                return GroupColor(k);
            }
        }

        // Fork: Char.dat/FontColor.dat usan los nombres japoneses; el parche inglés cambia el
        // nombre que llega ("Lin Chong"), así que se busca el original ("林冲") en el script japonés.
        if (!_colorFromBase && BaseText(key) is string original && original != key)
        {
            _colorFromBase = true;
            try
            {
                return SpeakerTextColor(original);
            }
            finally
            {
                _colorFromBase = false;
            }
        }

        return GroupColor(other);
    }

    private bool _colorFromBase;

    private int? ColorSliderDefault(int row)
    {
        var (group, part) = ColorOf(row);
        return group >= 0 && part < 3 ? ColorDefault(group, part) : null;
    }

    private bool AddColorReset(Control page, int row, object[] data, Action refresh)
    {
        var (group, part) = ColorOf(row);
        if (group < 0 || part != 3)
        {
            return false;
        }

        UiButton(page, (int)data[3], new Vector2((int)data[0], (int)data[1]), () =>
        {
            for (int c = 0; c < 3; c++)
            {
                _system.Config.Remove(ColorRow(group, c));
            }

            MarkSystemDirty();
            refresh();
        }, (string)data[6]);
        return true;
    }

    private void AddColorNames(Control page)
    {
        _colorNames.Clear();
        var table = _game?.FontColors;
        if (table == null)
        {
            return;
        }

        for (int k = 0; k < table.Rows.Count; k++)
        {
            object[] slider = ButtonRow(ColorRow(k, 0));
            if ((int)slider[2] <= 0)
            {
                continue;
            }

            float y = (int)slider[1];
            string name = table.Rows[k][0] as string ?? "";
            int size = 13;
            while (size > 9 && LatinUiFont.GetStringSize(name, HorizontalAlignment.Left, -1, size).X > 112)
            {
                size--;
            }

            var label = new Label
            {
                Text = name,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Position = new Vector2(30, y - 10),
                Size = new Vector2(120, 18),
                MouseFilter = MouseFilterEnum.Ignore,
            };
            label.AddThemeFontOverride("font", LatinUiFont);
            label.AddThemeFontSizeOverride("font_size", size);
            label.AddThemeColorOverride("font_color", GroupColor(k));
            label.AddThemeColorOverride("font_outline_color", new Color(0.05f, 0.05f, 0.08f));
            label.AddThemeConstantOverride("outline_size", 3);
            page.AddChild(label);
            _colorNames[k] = label;
        }
    }

    private void ColorChanged(int row)
    {
        var (group, _) = ColorOf(row);
        if (group >= 0 && _colorNames.TryGetValue(group, out Label? label) && IsInstanceValid(label))
        {
            label.AddThemeColorOverride("font_color", GroupColor(group));
        }

        if (group >= 0 || row == RowAllOtherColor)
        {
            _nameText.AddThemeColorOverride("font_color", SpeakerTextColor(_shownNameKey) ?? Colors.White);
        }
    }
}
