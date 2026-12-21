using System;
using System.IO;
using Godot;
using MajikoiRPlus.Game;
using FileAccess = Godot.FileAccess;

namespace MajikoiRPlus.Player;

// Fork: mover (intercambiar) y renombrar guardados, como en el original. Los AUTO no se tocan.
public partial class ScenePlayer
{
    private bool _moveMode;
    private bool _renameMode;
    private int _moveFrom = -1;

    private void ResetSlotModes()
    {
        _deleteMode = false;
        _moveMode = false;
        _renameMode = false;
        _moveFrom = -1;
    }

    // Intercambia dos espacios (si uno está vacío, es mover): json, png y el archivo del juego original.
    private void SwapSaveSlots(int a, int b)
    {
        foreach (string extension in new[] { "json", "png" })
        {
            SwapFiles(ProjectSettings.GlobalizePath(SlotPath(a, extension)), ProjectSettings.GlobalizePath(SlotPath(b, extension)));
        }

        if ((_originalGame || SFormatGame) && OriginalSlotPath(a) is string first && OriginalSlotPath(b) is string second)
        {
            SwapFiles(first, second);
        }
    }

    private void SwapFiles(string first, string second)
    {
        try
        {
            bool hasFirst = File.Exists(first), hasSecond = File.Exists(second);
            if (!hasFirst && !hasSecond)
            {
                return;
            }

            string temp = first + ".swap";
            if (hasFirst)
            {
                File.Move(first, temp, true);
            }

            if (hasSecond)
            {
                File.Move(second, first, true);
            }

            if (hasFirst)
            {
                File.Move(temp, second, true);
            }
        }
        catch (Exception exception)
        {
            Log("Couldn't move the save: " + exception.Message);
        }
    }

    // Aviso fijo abajo a la izquierda mientras hay un modo activo, como el original (textos de la tabla de mensajes del motor).
    private void AddSlotModeHint(Control menu)
    {
        string japanese = _moveMode ? (_moveFrom >= 0 ? "移動（入れ替え）先のデータを選択してください" : "移動（入れ替え）するデータを選択してください")
            : _deleteMode ? "削除するデータを選択してください"
            : _renameMode ? "コメントを編集するデータを選択してください"
            : "";
        if (japanese.Length == 0)
        {
            return;
        }

        var panel = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Ignore, ZIndex = 10 };
        panel.AddThemeStyleboxOverride("panel", new StyleBoxFlat
        {
            BgColor = new Color(0.02f, 0.05f, 0.14f, 0.88f),
            ContentMarginLeft = 6, ContentMarginRight = 8, ContentMarginTop = 1, ContentMarginBottom = 2,
        });
        var label = new Label { Text = EngineMessages.Text(japanese, _system.Language), MouseFilter = Control.MouseFilterEnum.Ignore };
        label.AddThemeFontOverride("font", MessageFont);
        label.AddThemeFontSizeOverride("font_size", 16);
        label.AddThemeColorOverride("font_color", Colors.White);
        label.AddThemeColorOverride("font_outline_color", new Color(0f, 0f, 0.1f));
        label.AddThemeConstantOverride("outline_size", 2);
        panel.AddChild(label);
        menu.AddChild(panel);
        panel.ResetSize();
        panel.Position = new Vector2(0, Screen.Y - panel.Size.Y);
    }

    private void AskSlotComment(int slot, SaveData data, Action done)
    {
        var dialog = new ConfirmationDialog { Title = MobileText("Rename save", "コメント編集") };
        var edit = new LineEdit { Text = data.Comment.Length > 0 ? data.Comment : data.Text, CustomMinimumSize = new Vector2(380, 0) };
        dialog.AddChild(edit);
        dialog.RegisterTextEnter(edit);
        dialog.Confirmed += () =>
        {
            RenameSaveSlot(slot, edit.Text.Trim());
            dialog.QueueFree();
            done();
        };
        dialog.Canceled += dialog.QueueFree;
        AddChild(dialog);
        dialog.PopupCentered(new Vector2I(420, 100));
        edit.GrabFocus();
        edit.SelectAll();
    }

    // El nombre va en lugar del diálogo guardado; vacío vuelve a mostrar el diálogo.
    private void RenameSaveSlot(int slot, string comment)
    {
        if (OriginalSlotWins(slot) is string original)
        {
            RenameSSlotFile(original, comment);
            return;
        }

        string path = SlotPath(slot, "json");
        if (ReadSlot(slot) is SaveData data)
        {
            data.Comment = comment;
            WriteTextSafely(path, System.Text.Json.JsonSerializer.Serialize(data, SaveJson.Default.SaveData));
        }
    }

    // Reescribe solo el primer bloque (info) del guardado del original con la セーブタグ nueva.
    private void RenameSSlotFile(string path, string comment)
    {
        try
        {
            byte[] data = File.ReadAllBytes(path);
            if (ReadSSlotFile(path) is not SSlotFile slot)
            {
                return;
            }

            int raw = BitConverter.ToInt32(data, 0);
            int rest = raw > 0 ? 8 + BitConverter.ToInt32(data, 4) : 4;
            int at = slot.Info.Strings.FindIndex(pair => pair.Key == "セーブタグ");
            if (at >= 0)
            {
                slot.Info.Strings[at] = new("セーブタグ", comment);
            }
            else
            {
                slot.Info.Strings.Add(new("セーブタグ", comment));
            }

            var writer = new SVarWriter();
            writer.Map(slot.Info);
            byte[] info = writer.Bytes;
            byte[] packed = Deflate(info);
            using var output = new MemoryStream();
            output.Write(BitConverter.GetBytes(info.Length));
            output.Write(BitConverter.GetBytes(packed.Length));
            output.Write(packed);
            output.Write(data, rest, data.Length - rest);
            WriteAtomically(path, output.ToArray());
        }
        catch (Exception exception)
        {
            Log("Couldn't rename the original save: " + exception.Message);
        }
    }
}
