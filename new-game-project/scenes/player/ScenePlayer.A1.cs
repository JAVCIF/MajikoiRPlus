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
        if (_a5Game)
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

        if (_a4Game)
        {
            if (!_a5Game && id >= 11 && id <= 14)
            {
                return CallA4CodeCheck(vm, id, a);
            }

            id = A4ToA3(id);
            if (id < 0)
            {
                return BuiltinResult.Continue;
            }
        }

        if (_a3Game)
        {
            if (id == 76 || id == 77)
            {
                // A-3 only: the place (1-based, 0 if none) of the current entry of an engine
                // list (dword_68A740), and how many it holds. Only the event-mode script reads
                // them, once each; the port keeps no such list, so: none.
                Trace($"{vm.ScriptName}:{vm.InstructionPointer} a3_{id}() = 0");
                return BuiltinResult.Return(0);
            }

            id = A3ToA2(id);
            if (id < 0)
            {
                return BuiltinResult.Continue;
            }
        }

        if (_a2Game || _a3Game)
        {
            if (id == 38)
            {
                // A-2 only, sub_580390 (n): 0 the running program's file name
                // (GetModuleFileName, folder stripped): main.bin, which A-2's loader starts;
                // 1-4 the names in System.dat fields 1-4 (StartUpTool.exe, Filechk.exe,
                // AutoUpdate.exe, Uninstall.exe). The scripts check the CRC-32 of field 1's file
                // and, when the program is main.bin, of main.bin.
                int n = Int(a, 0);
                string text = n == 0 ? "main.bin"
                    : n >= 1 && n <= 4 && _game?.SystemTable?.Rows.Count > 0 && _game.SystemTable.Rows[0][n] is string field ? field
                    : "";
                Trace($"{vm.ScriptName}:{vm.InstructionPointer} a2_38({n}) = {text}");
                return BuiltinResult.Return(text);
            }

            if (id == 111)
            {
                // A-2 only, sub_5161D0: an engine flag (byte_642724) that is set only while the
                // engine replays recorded input; never set in normal play.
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
            case 359:
            case 360:
                // sub_58C4F0 / sub_58C400 in Majikoi S: a layer's picture width / height (the
                // scripts centre pictures with (800 - width) / 2, (600 - height) / 2).
                Vector2 size = Layer(Int(a, 0))?.Texture?.GetSize() ?? Vector2.Zero;
                Trace($"{vm.ScriptName}:{vm.InstructionPointer} Layer{(s == 359 ? "Width" : "Height")}({Int(a, 0)}) = {(s == 359 ? size.X : size.Y)}");
                return BuiltinResult.Return((int)(s == 359 ? size.X : size.Y));
        }

        if (s == Builtins.WaitButton)
        {
            // (sound, hover label, ...): the label is run on each hover change, see A1Hover.
            // A new wait starts with nothing hovered: the button the pointer was on in the last
            // wait (the title's "Start", say) is not a button of this screen, and "leaving" it
            // here would run this screen's label on another layer (layer 100's + 3 is the
            // route select's third panel, which it would throw to x 580).
            _a1HoverLabel = Int(a, 1);
            _hoverButton = -1;
        }

        if (s == 285)
        {
            // LayerLoadSpm (layer, file.spm, animation, x, y, mode): sub_58BE30 in Majikoi S
            // (the animation goes in its own field, then x, y and the mode like LayerLoadImage).
            Trace($"{vm.ScriptName}:{vm.InstructionPointer} LayerLoadSpm({string.Join(", ", a)})");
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
        // A-2's System.dat lists the same fields 59 earlier (its archive list moved out to
        // packlist.dat), A-3's 46 earlier.
        int d = _a3Game ? -46 : _a2Game ? -59 : 0;
        var window = new Vector2(0, SystemInt(299 + d, 436));
        _window.Position = window;
        _messageText.Position = window + new Vector2(SystemInt(300 + d, 170), SystemInt(301 + d, 34));
        _nameText.Position = window + new Vector2(SystemInt(332 + d, 108) - 150, SystemInt(333 + d, 24) - 15);
        _clickIcon.Position = window + new Vector2(SystemInt(307 + d, 760), SystemInt(308 + d, 130));
    }

    /// <summary>
    /// Majikoi S System.dat fields used in the shared UI code, as A-1 and A-2 number them
    /// (only the confirm window's place, 342 / 343, is read by number).
    /// </summary>
    private static int A1Field(int s) => s switch
    {
        342 => _a3Game ? 308 : _a2Game ? 295 : 354,
        343 => _a3Game ? 309 : _a2Game ? 296 : 355,
        _ => s,
    };

    // --- A-2 ---------------------------------------------------------------------------------
    //
    // A-2's dispatcher (main.bin sub_584740, 443 cases) is A-1's with two built-ins slotted in:
    // 38 (a file name) and 111 (an engine flag). Checked case by case against A-1's handlers
    // (instruction fingerprints): the numbers agree up to 37, are one higher from 39 to 110 and
    // two higher from 112 on, as the scripts' arguments also show.

    /// <summary>The A-1 built-in for an A-2 one; -1 for the ones only A-2 has.</summary>
    private static int A2ToA1(int id) => id switch
    {
        >= 0 and <= 37 => id,
        >= 39 and <= 110 => id - 1,
        >= 112 and <= 442 => id - 2,
        _ => -1,
    };

    // --- Button hover --------------------------------------------------------------------
    //
    // WaitButton's second argument is a label in the running script that the engine calls
    // whenever the pointer moves onto or off a button, with (nAction, nObjectNo): 0 and the
    // button's layer on entering, 1 on leaving. System.bin's label 98 grows a title button to
    // 120% on hover; label 99 slides in the character picture (button + 3) and her name
    // (button + 6) on the route select. The label ends at op 28; the script then carries on
    // waiting for the click.

    private int _a1HoverLabel = -1;

    /// <summary>True when the hover is handled by the script's own label.</summary>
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
        vm.Run(20000); // stops at the label's op 28
        vm.Restore(state);
    }

    // --- Interface pictures and config rows ---------------------------------------------------
    //
    // A-1's Interface.spm has Majikoi S's animations, same names and pictures, with 12
    // window-size buttons added after 244 and character voice buttons after 366 and 410.
    // Its button.dat likewise has S's rows with new ones slotted in (window sizes, a Program
    // option, new text-colour and voice rows). Both maps were found by lining the two files
    // up (animation names; row x, width and pictures).

    /// <summary>A Majikoi S Interface.spm animation number as A-1 numbers it.</summary>
    private static int A1Anim(int s) => s switch
    {
        < 245 => s,
        <= 366 => s + 12,
        <= 410 => s + 14,
        _ => s + 16,
    };

    /// <summary>Config rows only A-1 has are stored under this plus their A-1 row.</summary>
    private const int A1ConfigRow = 100000;

    /// <summary>A-1's per-character voice switches (Majikoi S: 309-384); A-2 has more.</summary>
    private const int A1VoiceFirst = 335;

    private static int A1VoiceLast => _plusGame ? 395 : _a5Game ? 397 : _a4Game ? 395 : _a3Game ? 403 : _a2Game ? 401 : 393;

    /// <summary>A-1's rows on each config tab (Majikoi S: ConfigRows).</summary>
    private static (int First, int Last)[][] A1ConfigRanges => new[]
    {
        new[] { (88, 175) },
        new[] { (176, 224), (275, 334) },
        new[] { (225, 235), (A1VoiceFirst, A1VoiceLast) },
        new[] { (236, 274) },
    };

    /// <summary>A Majikoi S button.dat row as A-1 numbers it; -1 where A-1 has no such row.</summary>
    private static int SRowToA1(int s) => s switch
    {
        >= 0 and <= 90 => s,
        >= 91 and <= 110 => s + 8,
        >= 111 and <= 166 => s + 9,
        >= 167 and <= 208 => s + 13,
        >= 209 and <= 308 => s + 14,
        >= 385 and <= 441 => s + (_plusGame ? 11 : _a5Game ? 13 : _a4Game ? 11 : _a3Game ? 19 : _a2Game ? 17 : 9),
        _ => -1,
    };

    /// <summary>The row the port stores an A-1 config row under (see A1ConfigRow).</summary>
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

    // --- A-3 ---------------------------------------------------------------------------------
    //
    // A-3's dispatcher (main.bin sub_586C50, 445 cases) is A-2's with two built-ins slotted in
    // at 76 and 77 (an engine list's current place and size); the rest is A-2's, two higher from
    // 78 on. Checked case by case against A-2's handlers (instruction fingerprints), and by the
    // scripts: A-3's messages use 443 / 441 / 442 / 94 / 97, A-2's 441 / 439 / 440 / 92 / 95.

    /// <summary>The A-2 built-in for an A-3 one; -1 for the ones only A-3 has.</summary>
    private static int A3ToA2(int id) => id switch
    {
        >= 0 and <= 75 => id,
        >= 78 and <= 444 => id - 2,
        _ => -1,
    };

    // --- A-4 ---------------------------------------------------------------------------------
    //
    // A-4's dispatcher (main.bin sub_49C090, 449 cases) is A-3's with four built-ins slotted in
    // at 11-14; the rest is A-3's, four higher from 15 on. Checked against A-3's handlers
    // (instruction fingerprints) and by the scripts: A-4's messages use 447 / 445 / 446 / 98 /
    // 101, A-3's 443 / 441 / 442 / 94 / 97.

    /// <summary>The A-3 built-in for an A-4 one; -1 for the ones only A-4 has.</summary>
    private static int A4ToA3(int id) => id switch
    {
        >= 0 and <= 10 => id,
        >= 15 and <= 448 => id - 4,
        _ => -1,
    };

    // A-4's 11-14 let a script check the engine's own code is unaltered. Three engine functions
    // (0x498440, 0x498570, 0x498590 in main.bin) are numbered 0-2:
    //   11 (a, b, offset, length)  CRC-32 of the bytes from function a + offset, up to function
    //                              b (at most length when it is not negative; 1 byte if none)
    //   12 (a, b)                  the distance from function a to function b
    //   13 (a, offset)             one byte at function a + offset
    //   14 (n)                     entry n of the CRC-32 table
    // The story scripts (54 of them) sum 0..2 byte by byte with 13 and 14, check the total
    // against 11's and against a fixed value, and stop the game for good when either differs.
    // The port runs no such code, so it has nothing that could have been altered; it answers as
    // an unaltered engine does. The region it reads is a stand-in of the same size whose CRC-32
    // is the value the scripts expect (0xFF2C3731), so all three answers agree with each other.

    //
    // A-5 (main.bin sub_49CC50, same numbers) hides the addresses behind an XOR, numbers ten
    // places: 0-5 are engine functions (0x480600, 0x480880, 0x480B60, 0x498FF0, 0x4991A0,
    // 0x4991D0) and 6-9 addresses its loader fills in at run time. Its scripts (107 of them)
    // sum four ranges, 0..1, 1..2, 6..7 and 8..9, each against its own fixed value, and stop
    // the game for good when any differs. Same stand-in: each range ends in four bytes that
    // give its expected CRC-32 (0..1 and 1..2 have the real functions' sizes).

    /// <summary>Where each numbered place starts in the stand-in region.</summary>
    private static int[] CodePlaces => _a5Game
        ? new[] { 0, 0x280, 0x560, 0x560, 0x560, 0x560, 0x600, 0x700, 0x800, 0x900 }
        : new[] { 0, 0x130, 0x150 };

    private static byte[]? _a4Code;
    private static byte[]? _a5Code;

    private static byte[] A4Code()
    {
        if (_a5Game)
        {
            // Ranges end at 0x280, 0x560, 0x700 and 0x900 with these four bytes each.
            return _a5Code ??= StandIn(0x900,
                (0x280, new byte[] { 0x11, 0xD3, 0x74, 0xE1 }),  // CRC-32 -1337736363
                (0x560, new byte[] { 0x3B, 0x25, 0x08, 0x2A }),  //         1351780403
                (0x700, new byte[] { 0x39, 0x30, 0xFE, 0x95 }),  //        -1367049189
                (0x900, new byte[] { 0x07, 0xA8, 0xA2, 0xBA })); //         -256952896
        }

        // The last four bytes set the CRC-32 of the whole 0x150 to 0xFF2C3731.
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

    // --- A-5 ---------------------------------------------------------------------------------
    //
    // A-5's dispatcher (main.bin sub_49CC50, 451 cases) is A-4's with two built-ins slotted in
    // at 373 and 374 (an object's draw mode, and a value from it; no script uses either); the
    // rest is A-4's, two higher from 375 on. Its op numbering is A-4's. Checked against A-4's
    // handlers (instruction fingerprints) and by the scripts: A-5's messages use 449 / 447 /
    // 448 / 98 / 101, A-4's 447 / 445 / 446 / 98 / 101.

    /// <summary>The A-4 built-in for an A-5 one; -1 for the ones only A-5 has.</summary>
    private static int A5ToA4(int id) => id switch
    {
        >= 0 and <= 372 => id,
        >= 375 and <= 450 => id - 2,
        _ => -1,
    };
}
