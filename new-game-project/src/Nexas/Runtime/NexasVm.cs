using System;
using System.Collections.Generic;
using Nexas.Formats;

namespace Nexas.Runtime;

/// <summary>A value passed to or returned from a built-in: an int or a string.</summary>
public readonly record struct ScriptValue(bool IsString, int Int, string Text)
{
    public static ScriptValue Of(int value) => new(false, value, "");
    public static ScriptValue Of(string value) => new(true, 0, value);
    public static readonly ScriptValue Zero = Of(0);

    public override string ToString() => IsString ? "\"" + Text + "\"" : Int.ToString();
}

/// <summary>What a built-in asks of the VM after it runs.</summary>
public readonly record struct BuiltinResult(ScriptValue Value, bool Pause)
{
    public static readonly BuiltinResult Continue = new(ScriptValue.Zero, false);
    public static BuiltinResult Return(int value) => new(ScriptValue.Of(value), false);
    public static BuiltinResult Return(string value) => new(ScriptValue.Of(value), false);

    /// <summary>Stop running until <see cref="NexasVm.Resume"/> is called (click, choice, wait).</summary>
    public static readonly BuiltinResult Wait = new(ScriptValue.Zero, true);
}

/// <summary>The engine side: built-ins and script loading.</summary>
public interface INexasHost
{
    BuiltinResult Call(NexasVm vm, int id, IReadOnlyList<ScriptValue> args);
}

/// <summary>
/// The NeXAS script interpreter, ported from MajikoiS.exe (sub_4E5920).
///
/// Two registers r0 and r1, a value stack (PUSH/POP), an argument list for calls, int
/// variables and string variables. Binary ops compute r0 = r1 OP r0. String operands are
/// references: a value &gt;= 0 is a string constant; a negative value v names
/// (v ^ 0x80000000): a string variable, or one of the three rotating temporary strings
/// (0x7FFFFFFC..0x7FFFFFFF). Bit 0x40000000 marks globals, shared by every script.
/// Jumps set ip to the target and then step past it, as the original does.
///
/// Built-ins are called through <see cref="INexasHost"/>; one that returns
/// <see cref="BuiltinResult.Wait"/> pauses the VM until <see cref="Resume"/>.
/// </summary>
public sealed class NexasVm
{
    private const uint GlobalFlag = 0x40000000;

    private readonly INexasHost _host;
    private readonly int[] _r = new int[2];
    private readonly Stack<int> _stack = new();
    private readonly List<ScriptValue> _args = new();
    private readonly Dictionary<uint, int> _ints = new();
    private readonly Dictionary<uint, string> _strings = new();
    private readonly string[] _temps = { "", "", "", "" };
    private int _tempSlot = 1;

    private NexasScript? _script;
    private int[] _code = Array.Empty<int>();
    private int _ip;
    private bool _paused;

    public NexasVm(INexasHost host)
    {
        _host = host;
        _curInts = _ints;
        _curStrings = _strings;
    }

    // Script functions run in frames: their own code, string constants and locals.
    private sealed record Frame(int[] Code, List<string>? Constants, Dictionary<uint, int> Ints,
        Dictionary<uint, string> Strings, int ReturnIp);

    private readonly Stack<Frame> _frames = new();
    private Dictionary<uint, int> _curInts;
    private Dictionary<uint, string> _curStrings;
    private List<string>? _curConstants;

    /// <summary>True while a script function runs (saving is not offered then).</summary>
    public bool InFunction => _frames.Count > 0;

    /// <summary>Label n's argument variables (from the label records), or none.</summary>
    public int[] LabelParameters(int label)
    {
        if (_script != null)
        {
            foreach (NexasScript.Label record in _script.Labels)
            {
                if (record.Id == label)
                {
                    return record.Parameters;
                }
            }
        }

        return Array.Empty<int>();
    }

    /// <summary>Puts call arguments into a label's parameter variables (99999 = not given).</summary>
    public void SetLabelArguments(int label, IReadOnlyList<ScriptValue> args, int firstArgument)
    {
        int[] parameters = LabelParameters(label);
        for (int i = 0; i < parameters.Length && firstArgument + i < args.Count; i++)
        {
            ScriptValue value = args[firstArgument + i];
            if (!value.IsString && value.Int != 99999)
            {
                SetInt(parameters[i], value.Int);
            }
        }
    }

    private void EnterFunction(NexasScript.Function function, IReadOnlyList<ScriptValue> args)
    {
        _frames.Push(new Frame(_code, _curConstants, _curInts, _curStrings, _ip));
        _code = function.Code;
        _curConstants = function.Strings;
        _curInts = new Dictionary<uint, int>();
        _curStrings = new Dictionary<uint, string>();
        for (int i = 0; i < args.Count; i++)
        {
            if (args[i].IsString)
            {
                _curStrings[(uint)i] = args[i].Text;
            }
            else
            {
                _curInts[(uint)i] = args[i].Int;
            }
        }

        _ip = -1; // the step that made the call moves on to instruction 0
    }

    private void LeaveFunction()
    {
        Frame frame = _frames.Pop();
        _code = frame.Code;
        _curConstants = frame.Constants;
        _curInts = frame.Ints;
        _curStrings = frame.Strings;
        _ip = frame.ReturnIp + 1;
        _r[0] = 0;
    }

    /// <summary>Globals (0x40000000 variables) live on across scripts.</summary>
    public Dictionary<uint, int> Globals { get; } = new();

    public Dictionary<uint, string> GlobalStrings { get; } = new();

    public NexasScript? Script => _script;
    public string ScriptName { get; private set; } = "";
    public bool Finished { get; private set; } = true;
    public bool Paused => _paused;
    public int InstructionPointer => _ip;

    /// <summary>Written for every call the host does not handle, and for VM problems.</summary>
    public Action<string>? Log { get; set; }

    private readonly Stack<int> _calls = new();

    /// <summary>
    /// Finds LABEL n (op 27, arg n) in the main code. System.bin's entry points are labels:
    /// System.dat names them as "System.bin", 0 / 1 / 2 / ... Returns -1 if absent.
    /// </summary>
    public int FindLabel(int label)
    {
        int[] code = _frames.Count > 0 ? _frames.ToArray()[^1].Code : _code;
        for (int i = 0; i + 1 < code.Length; i += 2)
        {
            if (code[i] == 27 && code[i + 1] == label)
            {
                return i / 2;
            }
        }

        return -1;
    }

    /// <summary>
    /// fn 65: runs the code at a label as a subroutine; fn 66 (<see cref="ReturnFromLabel"/>)
    /// comes back to the instruction after the call. Both use one call-depth counter in
    /// MajikoiS.exe (sub_58F320 / sub_58F060). Returns false when the label does not exist.
    /// </summary>
    public bool CallLabel(int label)
    {
        int at = FindLabel(label);
        if (at < 0)
        {
            return false;
        }

        _calls.Push(_ip + 1);
        _ip = at - 1; // the step after this call lands on the label itself
        return true;
    }

    /// <summary>fn 63: continues at a label (no return).</summary>
    public bool JumpLabel(int label)
    {
        int at = FindLabel(label);
        if (at < 0)
        {
            return false;
        }

        _ip = at - 1;
        return true;
    }

    /// <summary>fn 66: back to the instruction after the last fn 65; false if none is pending.</summary>
    public bool ReturnFromLabel()
    {
        if (_calls.Count == 0)
        {
            return false;
        }

        _ip = _calls.Pop() - 1;
        return true;
    }

    /// <summary>Loads a script: runs its start-up block at once, then prepares the main code.</summary>
    public void Load(NexasScript script, string name, int label = -1)
    {
        _script = script;
        ScriptName = name;
        _frames.Clear();
        _curInts = _ints;
        _curStrings = _strings;
        _curConstants = null;
        _ints.Clear();
        _strings.Clear();
        _stack.Clear();
        _args.Clear();
        _r[0] = _r[1] = 0;
        _paused = false;

        _code = script.InitCode;
        _ip = 0;
        Finished = false;
        Run(2_000_000, ignoreWaits: true);

        _code = script.Code;
        _ip = 0;
        _calls.Clear();
        _paused = false;
        Finished = _code.Length == 0;
        if (label >= 0)
        {
            int at = FindLabel(label);
            if (at >= 0)
            {
                _ip = at;
            }
            else
            {
                Log?.Invoke($"{name}: no label {label}; starting at the top");
            }
        }
    }

    /// <summary>Everything needed to continue a script later (save files).</summary>
    public sealed class State
    {
        public string Script { get; set; } = "";
        public int Ip { get; set; }
        public int R0 { get; set; }
        public int R1 { get; set; }
        public List<int> Stack { get; set; } = new();
        public Dictionary<uint, int> Ints { get; set; } = new();
        public Dictionary<uint, string> Strings { get; set; } = new();
        public string[] Temps { get; set; } = { "", "", "", "" };
        public int TempSlot { get; set; } = 1;
        public List<int> Calls { get; set; } = new();
    }

    /// <summary>Snapshot of the running script (globals are saved separately, per install).</summary>
    public State Capture()
    {
        var calls = new List<int>(_calls);
        calls.Reverse();
        var stack = new List<int>(_stack);
        stack.Reverse();
        return new State
        {
            Script = ScriptName,
            Ip = _ip,
            R0 = _r[0],
            R1 = _r[1],
            Stack = stack,
            Ints = new Dictionary<uint, int>(_ints),
            Strings = new Dictionary<uint, string>(_strings),
            Temps = (string[])_temps.Clone(),
            TempSlot = _tempSlot,
            Calls = calls,
        };
    }

    /// <summary>Puts a snapshot back into the loaded script and leaves the VM paused.</summary>
    public void Restore(State state)
    {
        _ip = state.Ip;
        _r[0] = state.R0;
        _r[1] = state.R1;
        _stack.Clear();
        foreach (int value in state.Stack)
        {
            _stack.Push(value);
        }

        _ints.Clear();
        foreach (var (key, value) in state.Ints)
        {
            _ints[key] = value;
        }

        _strings.Clear();
        foreach (var (key, value) in state.Strings)
        {
            _strings[key] = value;
        }

        for (int i = 0; i < _temps.Length && i < state.Temps.Length; i++)
        {
            _temps[i] = state.Temps[i] ?? "";
        }

        _tempSlot = Math.Clamp(state.TempSlot, 1, 3);
        _calls.Clear();
        foreach (int value in state.Calls)
        {
            _calls.Push(value);
        }

        Finished = false;
        _paused = true;
    }

    /// <summary>Continues after a pause; value becomes r0 (the paused built-in's result).</summary>
    public void Resume(ScriptValue value)
    {
        if (!_paused)
        {
            return;
        }

        _paused = false;
        _r[0] = value.IsString ? NewTemp(value.Text) : value.Int;
    }

    /// <summary>Runs until a pause, the end, or the step budget runs out. Returns steps taken.</summary>
    public int Run(int budget, bool ignoreWaits = false)
    {
        int steps = 0;
        while (!_paused && !Finished && steps < budget)
        {
            if (_ip < 0 || _ip >= _code.Length / 2)
            {
                if (_frames.Count > 0)
                {
                    LeaveFunction();
                    continue;
                }

                Finished = true;
                break;
            }

            steps++;
            Step(ignoreWaits);
        }

        return steps;
    }

    private void Step(bool ignoreWaits)
    {
        int op = _code[_ip * 2];
        int arg = _code[_ip * 2 + 1];
        int[] r = _r;

        switch (op)
        {
            case 0: r[0] = arg; break;
            case 4: _stack.Push(r[arg & 1]); break;
            case 5: _args.Add(arg != 0 ? ScriptValue.Of(StringAt(r[0])) : ScriptValue.Of(r[0])); break;
            case 6: r[arg & 1] = _stack.Count > 0 ? _stack.Pop() : 0; break;
            case 7: Call(arg, ignoreWaits); break;
            case 8: r[arg & 1] = GetInt(r[0]); break;
            case 9: r[0] = arg != 0 ? NewTemp(StringAt(r[1]) + StringAt(r[0])) : r[1] + r[0]; break;
            case 10: r[0] = r[1] - r[0]; break;
            case 11: r[0] = r[0] * r[1]; break;
            case 12: r[0] = r[0] != 0 ? r[1] / r[0] : r[0]; break;
            case 13: r[0] = r[0] != 0 ? r[1] % r[0] : r[0]; break;
            case 14:
            case >= 47 and <= 56:
                Assign(op, arg);
                break;
            case 15: r[0] = r[0] != 0 || r[1] != 0 ? 1 : 0; break;
            case 16: r[0] = r[0] != 0 && r[1] != 0 ? 1 : 0; break;
            case 17: r[0] |= r[1]; break;
            case 18: r[0] &= r[1]; break;
            case 19: r[0] ^= r[1]; break;
            case 20: r[0] = ~r[0]; break;
            case 21: r[0] = r[0] <= r[1] ? 1 : 0; break;
            case 22: r[0] = r[0] >= r[1] ? 1 : 0; break;
            case 23: r[0] = r[0] < r[1] ? 1 : 0; break;
            case 24: r[0] = r[0] > r[1] ? 1 : 0; break;
            case 25: r[0] = (arg != 0 ? StringAt(r[0]) == StringAt(r[1]) : r[0] == r[1]) ? 1 : 0; break;
            case 26: r[0] = (arg != 0 ? StringAt(r[0]) != StringAt(r[1]) : r[0] != r[1]) ? 1 : 0; break;
            case 28: if (!ignoreWaits) { _paused = true; } break;
            case 34: SetInt(arg, GetInt(arg) + 1); break;
            case 35: SetInt(arg, GetInt(arg) - 1); break;
            case 43: r[0] = r[0] == 0 ? 1 : 0; break;
            case 45: r[0] = r[1] >> (r[0] & 31); break;
            case 46: r[0] = r[1] << (r[0] & 31); break;
            case 61: r[arg & 1] = NewTemp(r[0].ToString()); break;
            case 62:
                if (_frames.Count > 0)
                {
                    LeaveFunction();
                    return;
                }

                Finished = true;
                return;
            case 63: _ip = arg; break;
            case 64: if (r[0] == 0) { _ip = arg; } break;
            case 65: if (r[0] != 0) { _ip = arg; } break;
            case 66: r[arg & 1] = int.TryParse(StringAt(r[0]), out int parsed) ? parsed : 0; break;
            default: break; // 27 SCOPE, 29 MSG, 44 LINE and unused ops do nothing here.
        }

        _ip++;
    }

    private void Call(int arg, bool ignoreWaits)
    {
        int function = arg & 0xFFFF;
        int argc = (arg >> 16) & 0xFFFF;
        var args = new List<ScriptValue>(argc);
        int first = Math.Max(0, _args.Count - argc);
        for (int i = first; i < _args.Count; i++)
        {
            args.Add(_args[i]);
        }

        _args.Clear();

        if ((function & 0x8000) != 0)
        {
            int id = function & 0x7FFF;
            NexasScript.Function? target = _script?.Functions.Find(f => f.Id == id);
            if (target == null)
            {
                Log?.Invoke($"{ScriptName}:{_ip} script function {id} not in this script");
                _r[0] = 0;
                return;
            }

            EnterFunction(target, args);
            return;
        }

        BuiltinResult result = _host.Call(this, function, args);
        _r[0] = result.Value.IsString ? NewTemp(result.Value.Text) : result.Value.Int;
        if (result.Pause && !ignoreWaits)
        {
            _paused = true;
        }
    }

    // --- Variables and strings ------------------------------------------------------------

    private void Assign(int op, int arg)
    {
        int index = arg == -1 ? _r[0] : arg;
        int value = arg == -1 ? _r[1] : _r[0];
        if (index < 0)
        {
            uint key = (uint)index ^ 0x80000000;
            string text = StringAt(value);
            string current = op == 14 ? "" : GetString(key);
            SetString(key, current + text);
            return;
        }

        int now = GetInt(index);
        int result = op switch
        {
            14 => value,
            47 => now + value,
            48 => now - value,
            49 => now * value,
            50 => value != 0 ? now / value : now,
            51 => value != 0 ? now % value : now,
            52 => now | value,
            53 => now & value,
            54 => now ^ value,
            55 => now >> (value & 31),
            56 => now << (value & 31),
            _ => now,
        };
        SetInt(index, result);
    }

    public int GetInt(int index)
    {
        uint key = (uint)index;
        if ((key & GlobalFlag) != 0)
        {
            return Globals.TryGetValue(key ^ GlobalFlag, out int global) ? global : 0;
        }

        return _curInts.TryGetValue(key, out int value) ? value : 0;
    }

    public void SetInt(int index, int value)
    {
        uint key = (uint)index;
        if ((key & GlobalFlag) != 0)
        {
            Globals[key ^ GlobalFlag] = value;
        }
        else
        {
            _curInts[key] = value;
        }
    }

    private string GetString(uint key)
    {
        if ((key & GlobalFlag) != 0)
        {
            return GlobalStrings.TryGetValue(key ^ GlobalFlag, out string? global) ? global : "";
        }

        return _curStrings.TryGetValue(key, out string? value) ? value : "";
    }

    private void SetString(uint key, string value)
    {
        if (key >= 0x7FFFFFFC)
        {
            _temps[(int)(0x7FFFFFFF - key) + 1 & 3] = value;
        }
        else if ((key & GlobalFlag) != 0)
        {
            GlobalStrings[key ^ GlobalFlag] = value;
        }
        else
        {
            _curStrings[key] = value;
        }
    }

    /// <summary>The text a string operand refers to.</summary>
    public string StringAt(int value)
    {
        if (value >= 0)
        {
            List<string> constants = _curConstants ?? _script?.Strings ?? new List<string>();
            return value < constants.Count ? constants[value] : "";
        }

        uint key = (uint)value ^ 0x80000000;
        if (key >= 0x7FFFFFFC)
        {
            return _temps[(int)(0x7FFFFFFF - key) + 1 & 3];
        }

        return GetString(key);
    }

    /// <summary>Stores a string in the next temporary slot (1..3) and returns its operand.</summary>
    private int NewTemp(string text)
    {
        int slot = _tempSlot;
        _tempSlot = slot % 3 + 1;
        _temps[slot] = text;
        return -slot;
    }
}
