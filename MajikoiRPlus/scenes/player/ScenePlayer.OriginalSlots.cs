using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Godot;
using MajikoiRPlus.Game;
using Nexas.Formats;
using Nexas.Runtime;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private const int OgInfoSize = 54328;
    private const int OgStateSize = 734396;
    private const int OgStateBase = 0x57F148;
    private const int OgThumbWidth = 133, OgThumbHeight = 100;
    private const int OgInfoText = 53200, OgInfoTextSize = 1024, OgInfoDate = 13576;

    private const int OgScriptName = 0x630878;
    private const int OgCheckpoint = 0x632168, OgSavePoint = 0x63216C, OgLocals = 0x632170, OgLocalCount = 64;
    private const int OgRegisters = 0x6311BC;
    private const int OgSprites = 0x6286A8, OgSpriteSize = 228, OgSpriteCount = 100;
    private const int OgBackground = 0x632280, OgBgm = 0x6322BC;
    private const int OgMessage = 0x630D78, OgMessageSize = 1024, OgSpeaker = 0x631178;

    private const int OgMode = 0x63215C, OgModeMessage = 4;
    private const int OgSpeakerChar = 0x632278, OgFace = 0x63227C, OgMessageWindow = 0x6323C8;
    private const int OgInfoSpeaker = 13574, OgInfoFace = 13575;

    private static readonly (int Address, int Stride, int Count, int Value)[] OgStateDefaults =
    {
        (0x57F1A8, 0x1C4, 1000, -1), (0x5ED728, 0xAC, 1000, -1), (0x6176E8, 0x128, 101, -1),
        (0x61EAB0, 0x28, 999, -1), (OgSprites, OgSpriteSize, OgSpriteCount, -1),
        (0x632168, 4, 1, -1), (0x632270, 4, 1, -1), (OgBackground, 4, 1, -1), (OgBgm, 4, 1, -1),
        (0x6322CC, 4, 1, -1), (OgMessageWindow, 4, 1, -1), (0x6323D8, 4, 1, -1), (0x632400, 4, 1, -1),
        (0x632288, 4, 3, 100), (0x6322C0, 8, 2, 100), (0x6323F4, 4, 1, 100),
        (0x632294, 4, 2, 256), (0x6322B8, 4, 1, 256), (0x632354, 4, 1, 256), (0x632360, 4, 2, 256), (0x63237C, 4, 1, 256),
        (0x63229C, 4, 1, 400), (0x632358, 4, 1, 400), (0x632368, 4, 1, 400),
        (0x6322A0, 4, 1, 300), (0x63236C, 4, 1, 300), (0x63235C, 4, 1, 150),
    };

    private int _ogBackgroundRow = -1, _ogBgmRow = -1, _ogSpeakerChar = -1, _ogFaceStand = -1;
    private string _ogLineName = "", _ogLineText = "";

    private void ResetOriginalSlotState()
    {
        _ogBackgroundRow = _ogBgmRow = _ogSpeakerChar = _ogFaceStand = -1;
        _ogLineName = _ogLineText = "";
    }

    private void RememberOriginalLine(int speaker, int face, string name, string text)
    {
        _ogSpeakerChar = speaker;
        _ogFaceStand = face;
        _ogLineName = name;
        _ogLineText = text;
        AchievementLine(text);
    }

    private void RestoreOriginalSlotState(SaveData data)
    {
        foreach (LayerState layer in data.Layers)
        {
            if (layer.Id == OriginalBackground && layer.File.StartsWith(VisualPrefix, StringComparison.Ordinal) &&
                int.TryParse(layer.File.AsSpan(VisualPrefix.Length), out int row))
            {
                _ogBackgroundRow = row;
            }
        }

        _ogBgmRow = data.Bgm;
        _ogLineName = data.Name;
        _ogLineText = data.OriginalLine.Length > 0 ? data.OriginalLine : data.Text;
    }

    private static void SetStateInt(byte[] state, int address, int value) =>
        BitConverter.TryWriteBytes(state.AsSpan(address - OgStateBase), value);

    private static void PutOgText(byte[] block, int at, int size, string text)
    {
        byte[] bytes = ShiftJis.Instance.GetBytes(text);
        Array.Clear(block, at, size);
        Array.Copy(bytes, 0, block, at, Math.Min(bytes.Length, size - 1));
    }

    private static byte[] OgDefaultState()
    {
        var state = new byte[OgStateSize];
        foreach (var (address, stride, count, value) in OgStateDefaults)
        {
            for (int i = 0; i < count; i++)
            {
                SetStateInt(state, address + i * stride, value);
            }
        }

        PutOgText(state, 0x630838 - OgStateBase, 64, "System.dat");
        return state;
    }

    private bool WriteOriginalSlot(int slot, Image? thumbnail, string? pathOverride = null)
    {
        if (SFormatGame && pathOverride == null)
        {
            return WriteSSlot(slot, thumbnail);
        }

        if (!_originalGame || _vm == null || _game == null || slot < ExtraSlotFirst && slot >= OgAutosaveFirst + OgAutosaveCount)
        {
            return false;
        }

        if ((pathOverride ?? OriginalSlotPath(slot)) is not string path)
        {
            Log("Original save folder not found; saved in the remake's format.");
            return false;
        }

        if (_originalCalls.Count > 0)
        {
            Log("Inside a script call; saved in the remake's format.");
            return false;
        }

        NexasScript? script = _game.LoadScript(_vm.ScriptName);
        int checkpoint = _vm.LastCheckpoint;
        if (script == null || !script.Legacy || checkpoint < 0 || FindCheckpoint(script, checkpoint) < 0)
        {
            Log($"No checkpoint for this line ({_vm.ScriptName} {checkpoint}); saved in the remake's format.");
            return false;
        }

        var info = new byte[OgInfoSize];
        if (thumbnail != null && thumbnail.Duplicate() is Image small)
        {
            small.Convert(Image.Format.Rgba8);
            small.Resize(OgThumbWidth, OgThumbHeight, Image.Interpolation.Bilinear);
            byte[] pixels = small.GetData();
            for (int i = 0; i + 3 < pixels.Length && i + 3 < OgInfoText; i += 4)
            {
                info[i] = pixels[i + 2];
                info[i + 1] = pixels[i + 1];
                info[i + 2] = pixels[i];
                info[i + 3] = 0xFF;
            }
        }

        PutOgText(info, OgInfoText, OgInfoTextSize, _ogLineText);
        SetOgInt(info, OgInfoSpeaker, _ogSpeakerChar);
        SetOgInt(info, OgInfoFace, -1);
        DateTime now = DateTime.Now;
        int[] date = { now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second };
        for (int i = 0; i < date.Length; i++)
        {
            SetOgInt(info, OgInfoDate + i, date[i]);
        }

        byte[] state = OgDefaultState();
        PutOgText(state, OgScriptName - OgStateBase, 64, _vm.ScriptName);
        SetStateInt(state, OgMode, OgModeMessage);
        SetStateInt(state, OgCheckpoint, checkpoint);
        SetStateInt(state, OgSavePoint, checkpoint);
        foreach (var (key, value) in _vm.Capture().Ints)
        {
            if (key < OgLocalCount)
            {
                SetStateInt(state, OgLocals + (int)key * 4, value);
            }
        }

        for (int i = 0; i < _originalRegisters.Length; i++)
        {
            SetStateInt(state, OgRegisters + i * 4, _originalRegisters[i]);
        }

        foreach (var (standSlot, standId) in _standIds)
        {
            if (standSlot < 0 || standSlot >= OgSpriteCount)
            {
                continue;
            }

            int at = OgSprites + standSlot * OgSpriteSize;
            SetStateInt(state, at, standId);
            for (int k = 0; k < 3; k++)
            {
                SetStateInt(state, at + 0x10 + k * 4, 100);
            }

            SetStateInt(state, at + 0x1C, 128);
            SetStateInt(state, at + 0x20, 256);
            SetStateInt(state, at + 0x30, 256);
            SetStateInt(state, at + 0x34, 256);
            float alpha = _stands.TryGetValue(standSlot, out Sprite2D? sprite) ? sprite.Modulate.A : 1;
            SetStateInt(state, at + 0x4C, (int)Math.Round(Math.Clamp(alpha, 0, 1) * 256));
        }

        SetStateInt(state, OgBackground, _ogBackgroundRow);
        SetStateInt(state, OgBgm, _ogBgmRow);
        PutOgText(state, OgMessage - OgStateBase, OgMessageSize, _ogLineText);
        PutOgText(state, OgSpeaker - OgStateBase, 64, _ogLineName);
        SetStateInt(state, OgSpeakerChar, _ogSpeakerChar);
        SetStateInt(state, OgFace, _ogFaceStand);
        if (_ogLineText.Length > 0)
        {
            SetStateInt(state, OgMessageWindow, 0);
        }

        try
        {
            using var output = new MemoryStream();
            output.Write(BitConverter.GetBytes(OgSaveVersion));
            output.Write(BitConverter.GetBytes(OgInfoSize + OgStateSize));
            foreach (byte[] block in new[] { info, state })
            {
                byte[] packed = Deflate(block);
                output.Write(BitConverter.GetBytes(block.Length));
                output.Write(BitConverter.GetBytes(packed.Length));
                output.Write(packed);
            }

            output.Write(new byte[4 * 1000 + 4 + 4]);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            string temp = path + ".tmp";
            File.WriteAllBytes(temp, output.ToArray());
            File.Move(temp, path, true);
            Trace($"## wrote original save {Path.GetFileName(path)}: {_vm.ScriptName} checkpoint {checkpoint}");
            return true;
        }
        catch (Exception exception)
        {
            Log("Couldn't write the original save: " + exception.Message);
            return false;
        }
    }

    private void RotateOriginalSlotFile(int slot)
    {
        if (!_originalGame || OriginalSlotPath(slot) is not string source || OriginalSlotPath(slot + 1) is not string target ||
            !File.Exists(source))
        {
            return;
        }

        try
        {
            File.Move(source, target, true);
        }
        catch (Exception exception)
        {
            Log("Couldn't rotate the original autosaves: " + exception.Message);
        }
    }

    private sealed class OgSlotFile
    {
        public byte[] Info = Array.Empty<byte>();
        public byte[] State = Array.Empty<byte>();
    }

    private bool SFormatGame => !_originalGame && _game != null;

    private GameId CurrentGameId =>
        _originalGame && GameData.DramaCdNumber(_gameDirectory) is > 0 and var cd ? GameId.DramaCd1 + cd - 1
        : _originalGame ? GameId.Original
        : _plusGame ? GameId.Plus
        : _sparkGame ? GameId.Spark
        : _a5Game ? GameId.A5
        : _a4Game ? GameId.A4
        : _a3Game ? GameId.A3
        : _a2Game ? GameId.A2
        : _a1Game ? GameId.A1
        : GameId.S;

    private string? OriginalSlotPath(int slot) => OriginalSlotPath(slot, OriginalSaveFolder());

    private string? OriginalSlotPath(int slot, string? folder)
    {
        if (folder == null || slot < 0)
        {
            return null;
        }

        if (slot >= ExtraSlotFirst)
        {
            return Path.Combine(ProjectSettings.GlobalizePath(SaveDir), $"Save{slot}.dat");
        }

        if (_originalGame)
        {
            return slot < OgAutosaveFirst + OgAutosaveCount ? Path.Combine(folder, $"Save{slot + 1:000}.dat") : null;
        }

        int file = slot < SManualSlots ? slot + 1 : slot >= 100 && slot < 100 + SAutosaveFiles ? slot : -1;
        return file > 0 ? Path.Combine(folder, $"Save{file:000}.dat") : null;
    }

    private string? OriginalSlotWins(int slot)
    {
        if (!(_originalGame || SFormatGame) || OriginalSlotPath(slot) is not string original || !File.Exists(original))
        {
            return null;
        }

        string own = ProjectSettings.GlobalizePath(SlotPath(slot, "json"));
        return !File.Exists(own) || File.GetLastWriteTimeUtc(original) > File.GetLastWriteTimeUtc(own) ? original : null;
    }

    private void DeleteOriginalSlotFile(int slot)
    {
        if (!(_originalGame || SFormatGame) || OriginalSlotPath(slot) is not string path || !File.Exists(path))
        {
            return;
        }

        try
        {
            File.Move(path, path + ".deleted", true);
        }
        catch (Exception exception)
        {
            Log("Couldn't remove the original save: " + exception.Message);
        }
    }

    private void MoveOriginalSlotFile(int from, int to)
    {
        if (!(_originalGame || SFormatGame) || OriginalSlotPath(from) is not string source || OriginalSlotPath(to) is not string target ||
            !File.Exists(source))
        {
            return;
        }

        try
        {
            if (File.Exists(target))
            {
                File.Move(target, target + ".deleted", true);
            }

            File.Move(source, target);
        }
        catch (Exception exception)
        {
            Log("Couldn't move the original save: " + exception.Message);
        }
    }

    private static OgSlotFile? ReadOgSlotFile(string path)
    {
        try
        {
            byte[] data = File.ReadAllBytes(path);
            if (data.Length < 8 || BitConverter.ToInt32(data, 0) != OgSaveVersion)
            {
                return null;
            }

            int p = 8;
            byte[]? Block(int expected)
            {
                if (p + 8 > data.Length)
                {
                    return null;
                }

                int raw = BitConverter.ToInt32(data, p);
                int packed = BitConverter.ToInt32(data, p + 4);
                p += 8;
                if (raw != expected || packed <= 0 || p + packed > data.Length)
                {
                    return null;
                }

                byte[] block = Inflate(data, p, packed);
                p += packed;
                return block.Length == expected ? block : null;
            }

            byte[]? info = Block(OgInfoSize);
            byte[]? state = info != null ? Block(OgStateSize) : null;
            return info != null && state != null ? new OgSlotFile { Info = info, State = state } : null;
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static int OgStateInt(byte[] state, int address) =>
        BitConverter.ToInt32(state, address - OgStateBase);

    private static string OgText(byte[] block, int at, int size)
    {
        int end = Array.IndexOf(block, (byte)0, at, size);
        return ShiftJis.Instance.GetString(block, at, (end < 0 ? at + size : end) - at);
    }

    private static string OgStateText(byte[] state, int address, int size) => OgText(state, address - OgStateBase, size);

    private static readonly Regex OgTextCodes = new(@"@v[A-Za-z0-9_]+|@n|@k|@r", RegexOptions.Compiled);

    private SaveData? ReadOriginalSlot(string path)
    {
        if (!_originalGame)
        {
            return ReadSSlot(path);
        }

        if (ReadOgSlotFile(path) is not OgSlotFile slot)
        {
            return null;
        }

        string text = OgText(slot.Info, OgInfoText, OgInfoTextSize);
        int Date(int i) => OgInt(slot.Info, OgInfoDate + i);
        return new SaveData
        {
            OgFile = path,
            Vm = new NexasVm.State { Script = OgStateText(slot.State, OgScriptName, 64) },
            Name = OgStateText(slot.State, OgSpeaker, 64),
            Text = OgTextCodes.Replace(text, "").Replace(" |", " /").Trim().TrimEnd('/').Trim(),
            Date = $"{Date(0):0000}/{Date(1):00}/{Date(2):00} {Date(3):00}:{Date(4):00}",
            OgSlotText = OgTextCodes.Replace(text, ""),
            OgSpeaker = OgInt(slot.Info, OgInfoSpeaker),
            OgDate = $"{Date(0):0000}/{Date(1):00}/{Date(2):00} {Date(3):00}:{Date(4):00}:{Date(5):00}",
        };
    }

    private Image? OriginalSlotThumbnail(string path)
    {
        if (!_originalGame)
        {
            return SSlotThumbnail(path);
        }

        if (ReadOgSlotFile(path) is not OgSlotFile slot)
        {
            return null;
        }

        var pixels = new byte[OgThumbWidth * OgThumbHeight * 4];
        for (int i = 0; i < pixels.Length; i += 4)
        {
            pixels[i] = slot.Info[i + 2];
            pixels[i + 1] = slot.Info[i + 1];
            pixels[i + 2] = slot.Info[i];
            pixels[i + 3] = 255;
        }

        return Image.CreateFromData(OgThumbWidth, OgThumbHeight, false, Image.Format.Rgba8, pixels);
    }

    // Fork: Steam guarda en una elección con el punto de control justo antes de og_169 (mostrar opciones),
    // después de los og_168 que las registran. Si se reanuda ahí, og_169 sale sin opciones y el juego se
    // queda parado; se retrocede hasta el primer og_168 del bloque para volver a registrarlas.
    private static int BackToChoiceStart(NexasScript script, int ip)
    {
        int[] code = script.Code;
        int count = code.Length / 2;
        int next = ip;
        while (next < count && code[next * 2] != 7)
        {
            next++;
        }

        if (next >= count || code[next * 2 + 1] != 169)
        {
            return ip;
        }

        int start = ip;
        for (int i = ip - 1; i >= 0; i--)
        {
            if (code[i * 2] != 7)
            {
                continue;
            }

            if (code[i * 2 + 1] != 168)
            {
                break;
            }

            start = i;
        }

        if (start == ip)
        {
            return ip;
        }

        for (int i = start - 1; i >= 0; i--)
        {
            int op = code[i * 2];
            if (op is 7 or 29 or 62 or 63 or 64 or 65)
            {
                return i + 1;
            }
        }

        return start;
    }

    private static int FindCheckpoint(NexasScript script, int checkpoint)
    {
        int[] code = script.Code;
        for (int i = 0; i + 1 < code.Length; i += 2)
        {
            if (code[i] == 29 && code[i + 1] == checkpoint)
            {
                return i / 2;
            }
        }

        return -1;
    }

    private void IncompatibleOriginalSave()
    {
        if (_vm?.ScriptName == "") LoadScript(BootScript, TitleLabel);
        var dialog = new AcceptDialog
        {
            DialogText = MobileText("This position could not be matched. Select the installation used to make this save.",
                "セーブ位置が見つかりません。セーブ時に使用したゲームフォルダーを選択してください。"),
        };
        AddChild(dialog);
        dialog.CloseRequested += dialog.QueueFree;
        dialog.Confirmed += dialog.QueueFree;
        dialog.PopupCentered();
    }

    private bool PrepareOriginalSave(SaveData data)
    {
        if (_game == null || _game.Edition == OriginalEdition.Unknown || data.Edition == _game.Edition) return true;
        var state = data.Vm;
        string name = state.Script;
        int checkpoint = state.Checkpoint;
        int ip = state.Ip;
        bool translate = data.Edition != OriginalEdition.Unknown;
        if (data.OgSelect == null && data.Text.Length > 0 && checkpoint >= 0 && !IsSystemScript(name))
        {
            var script = _game.LoadScript(name);
            if (script == null) return false;
            string message = data.OriginalLine.Length > 0 ? data.OriginalLine : data.Text;
            var match = OriginalScripts.Locate(script, name, checkpoint, message, data.Edition, _game.Edition);
            if (match is not { } line) return false;
            translate |= checkpoint != line.Checkpoint || ip != line.Ip + 1;
            checkpoint = line.Checkpoint;
            ip = line.Ip + 1;
            data.OriginalLine = line.Raw;
            data.Text = NexasScript.CleanText(line.Raw);
            data.ReadKey = $"{name}:{line.Ip}";
        }
        else if (translate)
        {
            ip = OriginalScripts.Translate(name, ip, _game.Edition);
            if (checkpoint >= 0) checkpoint = OriginalScripts.Translate(name, checkpoint, _game.Edition, true);
            if (ip < 0 || (state.Checkpoint >= 0 && checkpoint < 0)) return false;
        }

        if (translate)
        {
            var calls = state.Calls.ConvertAll(at => OriginalScripts.Translate(name, at, _game.Edition));
            if (calls.Exists(at => at < 0)) return false;
            state.Calls = calls;
        }
        state.Checkpoint = checkpoint;
        state.Ip = ip;
        data.Edition = _game.Edition;
        return true;
    }

    private void RestoreOriginalSlot(string path)
    {
        if (!_originalGame)
        {
            RestoreSSlot(path);
            return;
        }

        if (ReadOgSlotFile(path) is not OgSlotFile slot || _game == null)
        {
            Log($"Couldn't read the original save {path}");
            return;
        }

        byte[] state = slot.State;
        string scriptName = OgStateText(state, OgScriptName, 64);
        NexasScript? script = _game.LoadScript(scriptName);
        if (script == null)
        {
            Log($"cannot load script {scriptName}");
            return;
        }

        int checkpoint = OgStateInt(state, OgCheckpoint);
        string message = OgStateText(state, OgMessage, OgMessageSize);
        if (_game.Edition != OriginalEdition.Unknown && message.Length > 0 && OgStateInt(state, OgMode) == OgModeMessage)
        {
            var line = OriginalScripts.Locate(script, scriptName, checkpoint, message, OriginalEdition.Unknown, _game.Edition);
            if (line == null)
            {
                IncompatibleOriginalSave();
                return;
            }
            checkpoint = line.Value.Checkpoint;
        }
        int ip = FindCheckpoint(script, checkpoint);
        if (ip < 0) ip = FindCheckpoint(script, OgStateInt(state, OgSavePoint));
        if (ip < 0)
        {
            IncompatibleOriginalSave();
            return;
        }

        ip = BackToChoiceStart(script, ip);

        CloseAllMenus();
        SetAutoMode(false);
        SetSkipMode(false);
        ResetScreen();
        ResetOriginalScreen();
        LoadScript(scriptName);
        if (_vm == null)
        {
            return;
        }

        var vmState = new NexasVm.State { Script = _vm.ScriptName, Ip = ip };
        for (int i = 0; i < OgLocalCount; i++)
        {
            int value = OgStateInt(state, OgLocals + i * 4);
            if (value != 0)
            {
                vmState.Ints[(uint)i] = value;
            }
        }

        _vm.Restore(vmState);
        var registers = new int[_originalRegisters.Length];
        for (int i = 0; i < registers.Length; i++)
        {
            registers[i] = OgStateInt(state, OgRegisters + i * 4);
        }

        RestoreOriginalRegisters(registers);

        int background = OgStateInt(state, OgBackground);
        if (background >= 0)
        {
            ShowOriginalBackground(background);
        }

        for (int i = 0; i < OgSpriteCount; i++)
        {
            int at = OgSprites + i * OgSpriteSize;
            int standId = OgStateInt(state, at);
            if (standId < 0)
            {
                continue;
            }

            StandShow(i, standId, 0);
            if (_stands.TryGetValue(i, out Sprite2D? sprite))
            {
                sprite.Position += new Vector2(OgStateInt(state, at + 4), OgStateInt(state, at + 8));
                int scaleX = OgStateInt(state, at + 0x30), scaleY = OgStateInt(state, at + 0x34);
                if (scaleX > 0 && scaleY > 0)
                {
                    sprite.Scale *= new Vector2(scaleX, scaleY) / 256f;
                }
                sprite.Modulate = new Color(1, 1, 1, Math.Clamp(OgStateInt(state, at + 0x4C) / 256f, 0, 1));
            }
        }

        int bgm = OgStateInt(state, OgBgm);
        if (bgm >= 0)
        {
            PlayBgm(bgm);
            _ogBgmRow = bgm;
        }

        _lastMessagePoint = null;
        _waitingClick = false;
        _vm.Resume(ScriptValue.Zero);
        Trace($"## original save {Path.GetFileName(path)}: {scriptName} checkpoint {OgStateInt(state, OgCheckpoint)} -> {ip}");
    }
}
