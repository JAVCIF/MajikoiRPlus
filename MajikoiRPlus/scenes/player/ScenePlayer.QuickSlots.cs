using System;
using Godot;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private const int ExtraSlotFirst = 1000;
    private const int SlotGroup = 25;
    private const int SpareSlots = 10;
    private const int QuickPage = 10;
    private const int OldQuickFirst = 200, OldQuickEnd = 240;

    private static int BaseSlots => _originalGame ? OgAutosaveFirst : 100;

    private static int ManualSlot(int index) => index < BaseSlots ? index : ExtraSlotFirst + index - BaseSlots;

    private static int ManualIndex(int slot) => slot >= ExtraSlotFirst ? slot - ExtraSlotFirst + BaseSlots : slot;

    private static bool IsAutoSlot(int slot) => _originalGame
        ? slot >= OgAutosaveFirst && slot < OgAutosaveFirst + OgAutosaveCount
        : slot >= 100 && slot < 200;

    private static int SlotNumber(int slot) => IsAutoSlot(slot) ? slot - BaseSlots + 1 : ManualIndex(slot) + 1;

    private int UsedManualSlots()
    {
        int used = 0;
        string saves = ProjectSettings.GlobalizePath(SaveDir);
        if (System.IO.Directory.Exists(saves))
        {
            foreach (string path in System.IO.Directory.EnumerateFiles(saves))
            {
                string extension = System.IO.Path.GetExtension(path);
                string name = System.IO.Path.GetFileNameWithoutExtension(path);
                if (extension == ".dat" && name.StartsWith("Save", StringComparison.Ordinal))
                {
                    name = name[4..];
                }
                else if (extension != ".json")
                {
                    continue;
                }

                if (int.TryParse(name, out int slot) && slot >= ExtraSlotFirst)
                {
                    used = Math.Max(used, ManualIndex(slot) + 1);
                }
            }
        }

        if (used > 0)
        {
            return used;
        }

        string? folder = OriginalSaveFolder();
        for (int index = BaseSlots - 1; index >= 0; index--)
        {
            if (SlotUsed(index, folder))
            {
                return index + 1;
            }
        }

        return 0;
    }

    private int ManualSlotCount() =>
        Math.Max(BaseSlots, (UsedManualSlots() + SpareSlots + SlotGroup - 1) / SlotGroup * SlotGroup);

    private bool SlotUsed(int slot, string? folder) =>
        FileAccess.FileExists(SlotPath(slot, "json")) ||
        OriginalSlotPath(slot, folder) is string original && System.IO.File.Exists(original);

    private int FirstFreeSlot()
    {
        string? folder = OriginalSaveFolder();
        int index = 0;
        while (SlotUsed(ManualSlot(index), folder))
        {
            index++;
        }

        return ManualSlot(index);
    }

    private int NewestSlot()
    {
        int newest = -1;
        DateTime newestTime = DateTime.MinValue;
        string? folder = OriginalSaveFolder();
        int count = UsedManualSlots();
        for (int index = 0; index < count; index++)
        {
            int slot = ManualSlot(index);
            DateTime time = SlotTime(slot, folder);
            if (time > newestTime)
            {
                newestTime = time;
                newest = slot;
            }
        }

        return newest;
    }

    private void ScrollQuickBar(int direction)
    {
        int page = direction < 0 ? (_quickScroll + QuickPage - 1) / QuickPage - 1 : _quickScroll / QuickPage + 1;
        _quickScroll = Math.Clamp(page * QuickPage, 0, ManualSlotCount() - QuickPage);
        RefreshQuickBar();
    }

    private void MoveOldQuickSaves()
    {
        for (int old = OldQuickFirst; old < OldQuickEnd; old++)
        {
            if (!FileAccess.FileExists(SlotPath(old, "json")))
            {
                continue;
            }

            int slot = FirstFreeSlot();
            if (DirAccess.RenameAbsolute(ProjectSettings.GlobalizePath(SlotPath(old, "json")),
                    ProjectSettings.GlobalizePath(SlotPath(slot, "json"))) != Error.Ok)
            {
                continue;
            }

            string picture = ProjectSettings.GlobalizePath(SlotPath(slot, "png"));
            DirAccess.RemoveAbsolute(picture);
            DirAccess.RenameAbsolute(ProjectSettings.GlobalizePath(SlotPath(old, "png")), picture);
            Log($"Old quicksave {old - OldQuickFirst + 1} moved to save {SlotNumber(slot)}.");
        }
    }
}
