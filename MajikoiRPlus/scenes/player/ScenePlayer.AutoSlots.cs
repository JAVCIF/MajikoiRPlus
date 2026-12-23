using System;
using System.Text.Json;
using Godot;

namespace MajikoiRPlus.Player;

// Fork: autoguardado como el original (fuera del Majikoi original, que tiene el suyo), según las tres
// opciones de "Autoguardado" de la configuración:
//   fila 161: en decisiones (activado por defecto), guarda el último mensaje antes de la opción;
//   fila 163: antes de cargar partida, guarda dónde estabas;
//   fila 165: antes de sobrescribir partida, guarda una copia de la partida que se pisa.
// Los espacios AUTO se llenan en orden y, cuando están todos ocupados, se sobrescribe el más viejo
// (del primero al último, en rotación).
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

    // Escribe una copia del punto en el siguiente espacio AUTO, con la fecha de ahora.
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
        Log($"autoguardado en AUTO {slot - AutoFirst + 1:00}");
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
