using System;
using System.Collections.Generic;
using Nexas.Formats;

namespace Nexas.Runtime;

public readonly record struct ScriptValue(bool IsString, int Int, string Text)
{
    public static ScriptValue Of(int value) => new(false, value, "");
    public static ScriptValue Of(string value) => new(true, 0, value);
    public static readonly ScriptValue Zero = Of(0);

    public override string ToString() => IsString ? "\"" + Text + "\"" : Int.ToString();
}

public readonly record struct BuiltinResult(ScriptValue Value, bool Pause)
{
    public static readonly BuiltinResult Continue = new(ScriptValue.Zero, false);
    public static BuiltinResult Return(int value) => new(ScriptValue.Of(value), false);
    public static BuiltinResult Return(string value) => new(ScriptValue.Of(value), false);

    public static readonly BuiltinResult Wait = new(ScriptValue.Zero, true);
}

public interface INexasHost
{
    BuiltinResult Call(NexasVm vm, int id, IReadOnlyList<ScriptValue> args);
}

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

    private sealed record Frame(int[] Code, List<string>? Constants, Dictionary<uint, int> Ints,
        Dictionary<uint, string> Strings, int ReturnIp);

    private readonly Stack<Frame> _frames = new();
    private Dictionary<uint, int> _curInts;
    private Dictionary<uint, string> _curStrings;
    private List<string>? _curConstants;

    public bool InFunction => _frames.Count > 0;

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

    public void SetLabelArguments(int label, IReadOnlyList<ScriptValue> args, int firstArgument)
    {
        int[] parameters = LabelParameters(label);
        int[]? defaults = null;
        if (Legacy && _script != null)
        {
            foreach (NexasScript.Label record in _script.Labels)
            {
                if (record.Id == label)
                {
                    defaults = record.Defaults;
                    break;
                }
            }
        }

        for (int i = 0; i < parameters.Length && firstArgument + i < args.Count; i++)
        {
            ScriptValue value = args[firstArgument + i];
            if (!value.IsString && value.Int != 99999)
            {
                SetInt(parameters[i], value.Int);
            }
            else if (!value.IsString && defaults != null && i < defaults.Length)
            {
                SetInt(parameters[i], defaults[i]);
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

        _ip = -1;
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

    public Dictionary<uint, int> Globals { get; } = new();

    public Dictionary<uint, string> GlobalStrings { get; } = new();

    public NexasScript? Script => _script;
    public string ScriptName { get; private set; } = "";
    public bool Finished { get; private set; } = true;
    public bool Paused => _paused;
    public int InstructionPointer => _ip;

    public Action<string>? Log { get; set; }

    public bool PopOnlyCallArgs { get; set; }

    public bool A4Ops { get; set; }

    private readonly Stack<int> _calls = new();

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

    public bool CallLabel(int label)
    {
        int at = FindLabel(label);
        if (at < 0)
        {
            return false;
        }

        _calls.Push(_ip + 1);
        _ip = at - 1;
        return true;
    }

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

    public bool ReturnFromLabel()
    {
        if (_calls.Count == 0)
        {
            return false;
        }

        _ip = _calls.Pop() - 1;
        return true;
    }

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
        LastCheckpoint = -1;

        Legacy = script.Legacy;
        _code = script.InitCode;
        _ip = 0;
        Finished = false;
        if (!Legacy)
        {
            Run(2_000_000, ignoreWaits: true);
        }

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
        public int Checkpoint { get; set; } = -1;
    }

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
            Checkpoint = LastCheckpoint,
        };
    }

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

        if (state.Checkpoint >= 0)
        {
            LastCheckpoint = state.Checkpoint;
        }

        Finished = false;
        _paused = true;
    }

    public void Resume(ScriptValue value)
    {
        if (!_paused)
        {
            return;
        }

        _paused = false;
        _r[0] = value.IsString ? NewTemp(value.Text) : value.Int;
    }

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

    public bool Legacy { get; private set; }

    private void Step(bool ignoreWaits)
    {
        if (Legacy)
        {
            StepLegacy(ignoreWaits);
            return;
        }

        int op = _code[_ip * 2];
        int arg = _code[_ip * 2 + 1];
        int[] r = _r;
        if (A4Ops && op >= 47)
        {
            switch (op)
            {
                case 47:
                    r[0] = (int)((uint)r[1] >> (r[0] & 31));
                    _ip++;
                    return;
                case 58:
                {
                    int index = arg == -1 ? r[0] : arg;
                    int by = arg == -1 ? r[1] : r[0];
                    if (index >= 0)
                    {
                        SetInt(index, (int)((uint)GetInt(index) >> (by & 31)));
                    }

                    _ip++;
                    return;
                }
                case >= 48 and <= 57:
                    op--;
                    break;
                case >= 63 and <= 68:
                    op -= 2;
                    break;
                default:
                    _ip++;
                    return;
            }
        }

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
            default: break;
        }

        _ip++;
    }

    private void StepLegacy(bool ignoreWaits)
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
            case 7:
                Call(arg, ignoreWaits);
                break;
            case 8: r[arg & 1] = GetInt(r[arg & 1]); break;
            case 9: r[0] = r[0] + r[1]; break;
            case 10: r[0] = r[1] - r[0]; break;
            case 11: r[0] = r[0] * r[1]; break;
            case 12: r[0] = r[0] != 0 ? r[1] / r[0] : r[0]; break;
            case 13: r[0] = r[0] != 0 ? r[1] % r[0] : r[0]; break;
            case 14: SetInt(arg, r[0]); break;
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
            case 25: r[0] = r[0] == r[1] ? 1 : 0; break;
            case 26: r[0] = r[0] != r[1] ? 1 : 0; break;
            case 28: if (!ignoreWaits) { _paused = true; } break;
            case 29: LastCheckpoint = arg; break;
            case 34: SetInt(arg, GetInt(arg) + 1); break;
            case 35: SetInt(arg, GetInt(arg) - 1); break;
            case 43: r[0] = r[0] == 0 ? 1 : 0; break;
            case 45: r[0] = r[1] >> (r[0] & 31); break;
            case 46: r[0] = r[1] << (r[0] & 31); break;
            case >= 47 and <= 56:
            {
                int now = GetInt(arg);
                int v = r[0];
                SetInt(arg, op switch
                {
                    47 => now + v,
                    48 => now - v,
                    49 => now * v,
                    50 => v != 0 ? now / v : now,
                    51 => v != 0 ? now % v : now,
                    52 => now | v,
                    53 => now & v,
                    54 => now ^ v,
                    55 => now >> (v & 31),
                    _ => now << (v & 31),
                });
                break;
            }

            case 1: LegacyBlockJump(arg); break;
            case 2: if (r[0] == 0) { LegacyBlockJump(arg); } break;
            case 31: LegacyJumpFromTop(30, arg); break;
            case 33: if (r[0] == 0) { LegacyJumpForward(32, arg); } break;
            case 37: LegacyJumpFromTop(36, arg); break;
            case 39: if (r[0] == 0) { LegacyJumpForward(38, arg); } break;
            case 42: LegacyJumpFromTop(41, arg); break;
            case 58: LegacyJumpForward(57, arg); break;
            case 59: LegacyJumpForward(38, arg); break;
            default: break;
        }

        _ip++;
    }

    public int LastCheckpoint { get; private set; } = -1;

    private void LegacyBlockJump(int target)
    {
        int n = _code.Length / 2;
        for (int i = _ip - 1; i >= 0; i--)
        {
            if (_code[i * 2] != 3)
            {
                continue;
            }

            int value = _code[i * 2 + 1];
            if (value == target)
            {
                _ip = i - 1;
                return;
            }

            if (value == (target & unchecked((int)0xFFFF0000)))
            {
                break;
            }
        }

        for (int i = _ip + 1; i < n; i++)
        {
            if (_code[i * 2] != 3)
            {
                continue;
            }

            int value = _code[i * 2 + 1];
            if (value == target)
            {
                _ip = i - 1;
                return;
            }

            if (value == (target | 0xFFFF))
            {
                _ip = i;
                return;
            }
        }
    }

    private void LegacyJumpFromTop(int marker, int target)
    {
        int n = _code.Length / 2;
        for (int i = 0; i < n; i++)
        {
            if (_code[i * 2] == marker && _code[i * 2 + 1] == target)
            {
                _ip = i - 1;
                return;
            }
        }
    }

    private void LegacyJumpForward(int marker, int target)
    {
        int n = _code.Length / 2;
        for (int i = _ip + 1; i < n; i++)
        {
            if (_code[i * 2] == marker && _code[i * 2 + 1] == target)
            {
                _ip = i - 1;
                return;
            }
        }
    }

    public int FindCheckpoint(int id)
    {
        for (int i = 0; i + 1 < _code.Length; i += 2)
        {
            if (_code[i] == 29 && _code[i + 1] == id)
            {
                return i / 2;
            }
        }

        return -1;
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

        if (PopOnlyCallArgs)
        {
            _args.RemoveRange(first, _args.Count - first);
        }
        else
        {
            _args.Clear();
        }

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

        BuiltinResult result;
        try
        {
            result = _host.Call(this, function, args);
        }
        catch (Exception e)
        {
            // A failing built-in must not stop the instruction pointer moving on: the step
            // would run again next frame with its arguments already used up.
            Log?.Invoke($"{ScriptName}:{_ip} built-in {function} failed: {e}");
            result = BuiltinResult.Continue;
        }

        _r[0] = result.Value.IsString ? NewTemp(result.Value.Text) : result.Value.Int;
        if (result.Pause && !ignoreWaits)
        {
            _paused = true;
        }
    }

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

    private int NewTemp(string text)
    {
        int slot = _tempSlot;
        _tempSlot = slot % 3 + 1;
        _temps[slot] = text;
        return -slot;
    }
}
