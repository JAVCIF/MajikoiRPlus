using System;
using System.Text.Json;
using Godot;

namespace MajiRemake.Player;

// Autosave like the original (outside the original Majikoi, which has its own), following the three
// "Autosave" options in the config:
//   row 161: at choices (on by default), saves the last message before the choice;
//   row 163: before loading a save, saves where you were;
//   row 165: before overwriting a save, keeps a copy of the save being replaced.
// AUTO slots fill in order and, once all are used, the oldest is overwritten (first to last, in
// rotation).
public partial class ScenePlayer
{
    private const int RowAutosaveChoice = 161, RowAutosaveLoad = 163, RowAutosaveOverwrite = 165;
    private const int AutoFirst = 100;

    private bool AutosaveOn(int row) => !_originalGame && RadioValue(row) == row;

    private int NextAutoSlot()
    {
        int oldest = AutoFirst;
        DateTime oldestTime = DateTime.MaxValue;
        for (int slot = AutoFirst; slot < AutoFirst + AAutoSlots; slot++)
        {
            if (ReadSlot(slot) == null)
            {
                return slot;
            }

            DateTime time = AutoSlotTime(slot);
            if (time < oldestTime)
            {
                oldestTime = time;
                oldest = slot;
            }
        }

        return oldest;
    }

    private DateTime AutoSlotTime(int slot) => SlotTime(slot, OriginalSaveFolder());

    private DateTime SlotTime(int slot, string? folder)
    {
        DateTime time = DateTime.MinValue;
        string own = ProjectSettings.GlobalizePath(SlotPath(slot, "json"));
        if (System.IO.File.Exists(own))
        {
            time = System.IO.File.GetLastWriteTimeUtc(own);
        }

        if (OriginalSlotPath(slot, folder) is string original && System.IO.File.Exists(original))
        {
            DateTime other = System.IO.File.GetLastWriteTimeUtc(original);
            time = other > time ? other : time;
        }

        return time;
    }

    // Writes a copy of the point to the next AUTO slot, dated now.
    private void WriteAutoSlot(SaveData point, Image? thumbnail)
    {
        SaveData? copy = JsonSerializer.Deserialize(JsonSerializer.Serialize(point, SaveJson.Default.SaveData), SaveJson.Default.SaveData);
        if (copy == null)
        {
            return;
        }

        copy.Date = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        int slot = NextAutoSlot();
        DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath(SaveDir));
        WriteTextSafely(SlotPath(slot, "json"), JsonSerializer.Serialize(copy, SaveJson.Default.SaveData));
        string png = ProjectSettings.GlobalizePath(SlotPath(slot, "png"));
        DirAccess.RemoveAbsolute(png);
        thumbnail?.SavePng(png);
        Log($"autosaved to AUTO {slot - AutoFirst + 1:00}");
        SavedNotice(slot);
    }

    private void AutosaveAtChoice()
    {
        if (AutosaveOn(RowAutosaveChoice) && _lastMessagePoint is SaveData point)
        {
            WriteAutoSlot(point, TakeThumbnail());
        }
    }

    private void AutosaveBeforeLoad()
    {
        if (AutosaveOn(RowAutosaveLoad) && CanSave)
        {
            WriteAutoSlot(CaptureSave(), _menuThumbnail ?? TakeThumbnail());
        }
    }

    private void AutosaveBeforeOverwrite(int slot)
    {
        if (IsAutoSlot(slot) || !AutosaveOn(RowAutosaveOverwrite) || ReadSlot(slot) is not SaveData old)
        {
            return;
        }

        WriteAutoSlot(old, SlotThumbnail(slot));
    }
}
