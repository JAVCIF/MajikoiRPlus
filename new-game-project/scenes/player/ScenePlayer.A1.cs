using System;
using System.Collections.Generic;
using Godot;
using MajiRemake.Game;
using Nexas.Runtime;

namespace MajiRemake.Player;

// Majikoi A-1 (majikoiA1.exe). Same engine as Majikoi S, a slightly newer build: its built-in
// dispatcher (sub_582E20, 441 cases, jump table 0x58E6C4) has the same functions in the same
// order as Majikoi S's (sub_570B70, 429 cases), with 12 new ones slotted in, so every later
// number is shifted. Each A-1 number is translated to the Majikoi S one and run by CallS, so
// everything S already does is reused unchanged.
//
// The ranges were found by matching each case's handler against Majikoi S's (instruction
// fingerprints, aligned in order) and checked against the argument types A-1's scripts pass:
// all 129 built-ins the scripts use that Majikoi S's scripts also use have the same arguments.
//
//   A-1      Majikoi S
//   0-36     0-36
//   37       new: CRC-32 of a file
//   38-121   37-120
//   122-123  new
//   124-256  121-253
//   257      new
//   258-384  254-380
//   385-391  new
//   392-418  381-407
//   419      new
//   420-440  408-428
public partial class ScenePlayer
{
    /// <summary>The Majikoi S built-in for an A-1 one; -1 for the ones only A-1 has.</summary>
    private static int A1ToS(int id) => id switch
    {
        >= 0 and <= 36 => id,
        >= 38 and <= 121 => id - 1,
        >= 124 and <= 256 => id - 3,
        >= 258 and <= 384 => id - 4,
        >= 392 and <= 418 => id - 11,
        >= 420 and <= 440 => id - 12,
        _ => -1,
    };

    private readonly HashSet<int> _a1Unknown = new();

    private BuiltinResult CallA1(NexasVm vm, int id, IReadOnlyList<ScriptValue> a)
    {
        int s = A1ToS(id);
        switch (s)
        {
            case 359:
            case 360:
                // sub_58C4F0 / sub_58C400 in Majikoi S: a layer's picture width / height (the
                // scripts centre pictures with (800 - width) / 2, (600 - height) / 2).
                Vector2 size = Layer(Int(a, 0))?.Texture?.GetSize() ?? Vector2.Zero;
                Trace($"{vm.ScriptName}:{vm.InstructionPointer} Layer{(s == 359 ? "Width" : "Height")}({Int(a, 0)}) = {(s == 359 ? size.X : size.Y)}");
                return BuiltinResult.Return((int)(s == 359 ? size.X : size.Y));
        }

        if (s >= 0)
        {
            return CallS(vm, s, a);
        }

        Trace($"{vm.ScriptName}:{vm.InstructionPointer} a1_{id}({string.Join(", ", a)})");
        switch (id)
        {
            case 37:
                // sub_57EBE0 (name, place): the CRC-32 of a file, 0 if it cannot be read.
                // Place 0: the archives; 1: the game folder; 2: Save\; 3: ScreenShot\.
                // Every story script checks the game's own StartUpTool.exe and まじこいＡ－１.exe
                // this way and stops with "the file is damaged" when the value is wrong.
                return BuiltinResult.Return(unchecked((int)FileCrc(Str(a, 0), Int(a, 1))));
        }

        if (_a1Unknown.Add(id))
        {
            Log($"A-1 built-in {id} not handled yet ({string.Join(", ", a)})");
        }

        return BuiltinResult.Continue;
    }

    private uint FileCrc(string name, int place)
    {
        byte[]? data = null;
        try
        {
            switch (place)
            {
                case 0:
                    data = _game?.Read(name);
                    break;
                case 1:
                    if (_gameDirectory != null)
                    {
                        string path = System.IO.Path.Combine(_gameDirectory, name);
                        data = System.IO.File.Exists(path) ? System.IO.File.ReadAllBytes(path) : null;
                    }

                    break;
                case 2:
                case 3:
                    string folder = ProjectSettings.GlobalizePath(place == 2 ? SaveDir : "user://screenshots");
                    string file = System.IO.Path.Combine(folder, name);
                    data = System.IO.File.Exists(file) ? System.IO.File.ReadAllBytes(file) : null;
                    break;
            }
        }
        catch (Exception exception)
        {
            GD.PushWarning($"[a1] {name}: {exception.Message}");
        }

        if (data == null)
        {
            return 0;
        }

        // sub_42F760: the usual CRC-32 (reflected, polynomial 0xEDB88320, start and end ~0).
        uint crc = 0xFFFFFFFF;
        foreach (byte b in data)
        {
            crc ^= b;
            for (int k = 0; k < 8; k++)
            {
                crc = (crc & 1) != 0 ? (crc >> 1) ^ 0xEDB88320 : crc >> 1;
            }
        }

        return ~crc;
    }

    /// <summary>
    /// A-1's message window, from its own System.dat (the same fields as Majikoi S's, 12
    /// further on: A-1 added 12 before them). Majikoi S's values are hard-wired in BuildUi;
    /// A-1 sits its window 11 px lower (F299 436 against 425) with the text 6 px higher in it
    /// (F301 34 against 40) and the click icon at 130 instead of 140 (F308).
    /// </summary>
    private void ApplyA1Layout()
    {
        var window = new Vector2(0, SystemInt(299, 436));
        _window.Position = window;
        _messageText.Position = window + new Vector2(SystemInt(300, 170), SystemInt(301, 34));
        _nameText.Position = window + new Vector2(SystemInt(332, 108) - 150, SystemInt(333, 24) - 15);
        _clickIcon.Position = window + new Vector2(SystemInt(307, 760), SystemInt(308, 130));
    }
}
