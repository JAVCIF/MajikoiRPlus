using System;
using System.Collections.Generic;
using Godot;
using MajikoiRPlus.Game;
using Nexas.Runtime;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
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

    // Fork: el exe de la Special Edition usa la numeración de funciones de A-5 para los cinco
    // juegos (p. ej. SetSpeaker llega como 427 en vez de 425 en A-4); se baja por toda la cadena.
    private static bool _seEngine;

    private BuiltinResult CallA1(NexasVm vm, int id, IReadOnlyList<ScriptValue> a)
    {
        if (_a5Game || _seEngine)
        {
            if (id >= 11 && id <= 14)
            {
                return CallA4CodeCheck(vm, id, a);
            }

            id = A5ToA4(id);
            if (id < 0)
            {
                return BuiltinResult.Continue;
            }
        }

        if (_a4Game || _seEngine)
        {
            if (!_a5Game && !_seEngine && id >= 11 && id <= 14)
            {
                return CallA4CodeCheck(vm, id, a);
            }

            id = A4ToA3(id);
            if (id < 0)
            {
                return BuiltinResult.Continue;
            }
        }

        if (_a3Game || _seEngine)
        {
            if (id == 76 || id == 77)
            {
                Trace($"{vm.ScriptName}:{vm.InstructionPointer} a3_{id}() = 0");
                return BuiltinResult.Return(0);
            }

            id = A3ToA2(id);
            if (id < 0)
            {
                return BuiltinResult.Continue;
            }
        }

        if (_a2Game || _a3Game || _seEngine)
        {
            if (id == 38)
            {
                int n = Int(a, 0);
                string text = n == 0 ? "main.bin"
                    : n >= 1 && n <= 4 && _game?.SystemTable?.Rows.Count > 0 && _game.SystemTable.Rows[0][n] is string field ? field
                    : "";
                Trace($"{vm.ScriptName}:{vm.InstructionPointer} a2_38({n}) = {text}");
                return BuiltinResult.Return(text);
            }

            if (id == 111)
            {
                return BuiltinResult.Return(0);
            }

            int a1 = A2ToA1(id);
            if (a1 < 0)
            {
                if (_a1Unknown.Add(id + 1000))
                {
                    Log($"A-2 built-in {id} not handled yet ({string.Join(", ", a)})");
                }

                return BuiltinResult.Continue;
            }

            id = a1;
        }

        int s = A1ToS(id);
        switch (s)
        {
            case Builtins.FileExists:
                return BuiltinResult.Return(_game?.Files.TryResolve(Str(a, 0), out _) == true ? 1 : 0);
            case 359:
            case 360:
                Vector2 size = Layer(Int(a, 0))?.Texture?.GetSize() ?? Vector2.Zero;
                Trace($"{vm.ScriptName}:{vm.InstructionPointer} Layer{(s == 359 ? "Width" : "Height")}({Int(a, 0)}) = {(s == 359 ? size.X : size.Y)}");
                return BuiltinResult.Return((int)(s == 359 ? size.X : size.Y));
        }

        if (s == Builtins.WaitButton)
        {
            _a1HoverLabel = Int(a, 1);
            _hoverButton = -1;
        }

        if (s == 285)
        {
            Trace($"{vm.ScriptName}:{vm.InstructionPointer} LayerLoadSpm({string.Join(", ", a)})");
            StopSkipBeforeTimedChoice(Str(a, 1));
            ShowSpmLayer(Int(a, 0), Str(a, 1), Int(a, 2), Int(a, 3), Int(a, 4), Int(a, 5));
            return BuiltinResult.Continue;
        }

        if (s >= 0)
        {
            return CallS(vm, s, a);
        }

        Trace($"{vm.ScriptName}:{vm.InstructionPointer} a1_{id}({string.Join(", ", a)})");
        switch (id)
        {
            case 37:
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

    private void ApplyA1Layout()
    {
        // Fork: el system.dat de la Special Edition tiene la disposición de A-3/A-4 en los cinco juegos
        // (con el desfase de A-1 la caja de A-1 salía arriba, en y=19, y el nombre fuera de pantalla).
        int d = !_a1Game ? -12 : _seEngine || _a3Game ? -46 : _a2Game ? -59 : 0;
        var window = new Vector2(0, SystemInt(299 + d, 436));
        _window.Position = window;
        _messageText.Position = window + new Vector2(SystemInt(300 + d, 170), SystemInt(301 + d, 34));
        _nameText.Position = window + new Vector2(SystemInt(332 + d, 108) - 150, SystemInt(333 + d, 24) - 15);
        _clickIcon.Position = window + new Vector2(SystemInt(307 + d, 760), SystemInt(308 + d, 130));
        // Fork: en la serie A la x del rostro es el tercer campo del grupo (-10, -1, 0, -35 → x 0): el original
        // pone la cara pegada al borde izquierdo (el tablero de Zhui-Zhui en A-2 cuadra con sus luces así).
        var face = new Vector2(_a1Game ? SystemInt(313 + d, 0) : SystemInt(311 + d, -10), SystemInt(314 + d, -35));
        if (face != AFaceOffset)
        {
            AFaceOffset = face;
            Trace($"## caja serie A: ventana {window}, rostro {face}");
        }
    }

    private static int A1Field(int s) => s switch
    {
        342 => _seEngine || _a3Game ? 308 : _a2Game ? 295 : 354,
        343 => _seEngine || _a3Game ? 309 : _a2Game ? 296 : 355,
        _ => s,
    };

    private static int A2ToA1(int id) => id switch
    {
        >= 0 and <= 37 => id,
        >= 39 and <= 110 => id - 1,
        >= 112 and <= 442 => id - 2,
        _ => -1,
    };

    private int _a1HoverLabel = -1;

    private bool A1Hover(int left, int entered)
    {
        if (!_a1Game || _vm == null || _a1HoverLabel < 0 || !_waitingButton)
        {
            return false;
        }

        if (left >= 0 && _buttons.Contains(left))
        {
            RunA1HoverLabel(1, left);
        }

        if (entered >= 0)
        {
            RunA1HoverLabel(0, entered);
        }

        return true;
    }

    private void RunA1HoverLabel(int action, int button)
    {
        NexasVm vm = _vm!;
        NexasVm.State state = vm.Capture();
        vm.SetLabelArguments(_a1HoverLabel, new List<ScriptValue> { ScriptValue.Of(_a1HoverLabel), ScriptValue.Of(action), ScriptValue.Of(button) }, 1);
        if (!vm.JumpLabel(_a1HoverLabel))
        {
            vm.Restore(state);
            _a1HoverLabel = -1;
            return;
        }

        Trace($"## hover label {_a1HoverLabel} ({action}, {button})");
        vm.Resume(ScriptValue.Zero);
        vm.Run(20000);
        vm.Restore(state);
    }

    private static int A1Anim(int s) => s switch
    {
        < 245 => s,
        <= 366 => s + 12,
        <= 410 => s + 14,
        _ => s + 16,
    };

    private const int A1ConfigRow = 100000;

    private const int A1VoiceFirst = 335;

    private static int A1VoiceLast => _sparkGame ? 354 : _plusGame ? 395 : _a5Game ? 397 : _a4Game ? 395 : _a3Game ? 403 : _a2Game ? 401 : 393;

    private static (int First, int Last)[][] A1ConfigRanges => new[]
    {
        new[] { (88, 175) },
        new[] { (176, 224), (275, 334) },
        new[] { (225, 235), (A1VoiceFirst, A1VoiceLast) },
        new[] { (236, 274) },
    };

    private static int SRowToA1(int s) => s switch
    {
        >= 0 and <= 90 => s,
        >= 91 and <= 110 => s + 8,
        >= 111 and <= 166 => s + 9,
        >= 167 and <= 208 => s + 13,
        >= 209 and <= 308 => s + 14,
        >= 385 and <= 441 => s + (_sparkGame ? -30 : _plusGame ? 11 : _a5Game ? 13 : _a4Game ? 11 : _a3Game ? 19 : _a2Game ? 17 : 9),
        _ => -1,
    };

    private static int A1PortRow(int a1) => a1 switch
    {
        <= 90 => a1,
        >= 99 and <= 118 => a1 - 8,
        >= 120 and <= 175 => a1 - 9,
        >= 180 and <= 221 => a1 - 13,
        >= 223 and <= 322 => a1 - 14,
        >= 394 and <= 450 when !_a2Game && !_a3Game => a1 - 9,
        _ => A1ConfigRow + a1,
    };

    private static int A3ToA2(int id) => id switch
    {
        >= 0 and <= 75 => id,
        >= 78 and <= 444 => id - 2,
        _ => -1,
    };

    private static int A4ToA3(int id) => id switch
    {
        >= 0 and <= 10 => id,
        >= 15 and <= 448 => id - 4,
        _ => -1,
    };

    private static int[] CodePlaces => _a5Game
        ? new[] { 0, 0x280, 0x560, 0x560, 0x560, 0x560, 0x600, 0x700, 0x800, 0x900 }
        : new[] { 0, 0x130, 0x150 };

    private static byte[]? _a4Code;
    private static byte[]? _a5Code;

    private static byte[] A4Code()
    {
        if (_a5Game)
        {
            return _a5Code ??= StandIn(0x900,
                (0x280, new byte[] { 0x11, 0xD3, 0x74, 0xE1 }),
                (0x560, new byte[] { 0x3B, 0x25, 0x08, 0x2A }),
                (0x700, new byte[] { 0x39, 0x30, 0xFE, 0x95 }),
                (0x900, new byte[] { 0x07, 0xA8, 0xA2, 0xBA }));
        }

        return _a4Code ??= StandIn(0x150, (0x150, new byte[] { 0x6A, 0x6D, 0xC4, 0x93 }));
    }

    private static byte[] StandIn(int size, params (int End, byte[] Tail)[] ranges)
    {
        var code = new byte[size];
        foreach ((int end, byte[] tail) in ranges)
        {
            tail.CopyTo(code, end - tail.Length);
        }

        return code;
    }

    private static readonly uint[] CrcTable = BuildCrcTable();

    private static uint[] BuildCrcTable()
    {
        var table = new uint[256];
        for (uint n = 0; n < 256; n++)
        {
            uint c = n;
            for (int k = 0; k < 8; k++)
            {
                c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
            }

            table[n] = c;
        }

        return table;
    }

    private static int A4Function(int n)
    {
        int[] places = CodePlaces;
        return n >= 0 && n < places.Length ? places[n] : int.MinValue;
    }

    private BuiltinResult CallA4CodeCheck(NexasVm vm, int id, IReadOnlyList<ScriptValue> a)
    {
        byte[] code = A4Code();
        int result = 0;
        switch (id)
        {
            case 11:
            {
                int from = A4Function(Int(a, 0));
                int to = A4Function(Int(a, 1));
                int offset = Int(a, 2);
                int length = Int(a, 3);
                if (from == int.MinValue || to == int.MinValue || to < from)
                {
                    break;
                }

                int size = to - from - offset;
                if (length >= 0 && length < size)
                {
                    size = length;
                }

                if (size == 0)
                {
                    size = 1;
                }

                uint crc = 0xFFFFFFFFu;
                for (int i = 0; i < size; i++)
                {
                    int at = from + offset + i;
                    byte value = at >= 0 && at < code.Length ? code[at] : (byte)0;
                    crc = CrcTable[(crc ^ value) & 0xFF] ^ (crc >> 8);
                }

                result = unchecked((int)~crc);
                break;
            }
            case 12:
            {
                int from = A4Function(Int(a, 0));
                int to = A4Function(Int(a, 1));
                result = from == int.MinValue || to == int.MinValue ? 0 : to - from;
                break;
            }
            case 13:
            {
                int from = A4Function(Int(a, 0));
                int at = from == int.MinValue ? -1 : from + Int(a, 1);
                result = at >= 0 && at < code.Length ? code[at] : 0;
                break;
            }
            case 14:
                result = unchecked((int)CrcTable[Int(a, 0) & 0xFF]);
                break;
        }

        Trace($"{vm.ScriptName}:{vm.InstructionPointer} a4_{id}() = {result}");
        return BuiltinResult.Return(result);
    }

    private static int A5ToA4(int id) => id switch
    {
        >= 0 and <= 372 => id,
        >= 375 and <= 450 => id - 2,
        _ => -1,
    };
}
