using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Text;

namespace Nexas.Formats;

public sealed class NexasScript
{
    public const int CallSpeaker = 425;
    public const int CallMessage = 93;

    private static readonly Dictionary<int, string> OpNames = new()
    {
        [0] = "LOAD", [4] = "PUSH", [5] = "ARG", [6] = "POP", [7] = "CALL", [8] = "GETVAR",
        [9] = "ADD", [10] = "SUB", [11] = "MUL", [12] = "DIV", [13] = "MOD", [14] = "SETVAR",
        [15] = "LOR", [16] = "LAND", [17] = "OR", [18] = "AND", [19] = "XOR", [20] = "NOT",
        [21] = "LE", [22] = "GE", [23] = "LT", [24] = "GT", [25] = "EQ", [26] = "NE",
        [27] = "SCOPE", [28] = "WAIT", [29] = "MSG", [34] = "INC", [35] = "DEC", [43] = "LNOT",
        [44] = "LINE", [45] = "SHR", [46] = "SHL", [47] = "ADDSET", [48] = "SUBSET",
        [49] = "MULSET", [50] = "DIVSET", [51] = "MODSET", [52] = "ORSET", [53] = "ANDSET",
        [54] = "XORSET", [55] = "SHRSET", [56] = "SHLSET", [61] = "OP61", [62] = "RET",
        [63] = "JMP", [64] = "JZ", [65] = "JNZ", [66] = "TOINT",
    };

    private static readonly HashSet<int> StringOps = new() { 5, 9, 25, 26, 47, 62 };

    private byte[] _bytes = Array.Empty<byte>();
    private int _p;

    public bool Legacy { get; private set; }

    public int[] InitCode { get; private set; } = Array.Empty<int>();

    public int[] Code { get; private set; } = Array.Empty<int>();
    public List<string> Strings { get; private set; } = new();
    public List<string> IntVars { get; private set; } = new();
    public List<string> StringVars { get; private set; } = new();
    public int RecordCount { get; private set; }
    public List<Function> Functions { get; } = new();
    public bool Truncated { get; private set; }
    public string Error { get; private set; } = "";

    public int InstructionCount => Code.Length / 2;

    public sealed record Function(int Id, int[] Code, List<string> Strings, int IntLocals, int StringLocals);

    public sealed record Label(int Id, int[] Parameters, int[]? Defaults = null);

    public List<Label> Labels { get; } = new();

    public sealed record Message(string Speaker, string Voice, string Text, string Raw);

    public bool Parse(byte[] bytes)
    {
        _bytes = bytes;
        Error = "";
        if (bytes.Length < 12)
        {
            Error = "too small for a script";
            return false;
        }

        if (ParseEngine())
        {
            Legacy = false;
            return true;
        }

        if (ParseLegacy())
        {
            Legacy = true;
            return true;
        }

        Error = "not a NeXAS script";
        return false;
    }

    private bool ParseEngine()
    {
        Reset();
        long size = _bytes.Length;
        long n = U32();
        if (8 + n * 8 > size)
        {
            return false;
        }

        InitCode = ReadCode(n);
        n = U32();
        if (n <= 0 || _p + n * 8 > size)
        {
            return false;
        }

        Code = ReadCode(n);
        if (!PlausibleTable())
        {
            return false;
        }

        Strings = ReadStrings();
        ReadTail();
        return true;
    }

    private bool ParseLegacy()
    {
        Reset();
        long n = U32();
        if (n <= 0 || 4 + n * 8 > _bytes.Length)
        {
            return false;
        }

        Code = ReadCode(n);
        if (!PlausibleTable())
        {
            return false;
        }

        Strings = ReadStrings();
        IntVars = ReadStrings();
        long records = U32();
        RecordCount = (int)Math.Min(records, int.MaxValue);
        for (long r = 0; r < records && _p + 68 <= _bytes.Length; r++)
        {
            int id = (int)U32();
            var parameters = new int[8];
            var defaults = new int[8];
            for (int k = 0; k < 8; k++)
            {
                parameters[k] = (int)U32();
            }

            for (int k = 0; k < 8; k++)
            {
                defaults[k] = (int)U32();
            }

            int count = Array.IndexOf(parameters, -1);
            count = count < 0 ? 8 : count;
            Labels.Add(new Label(id, parameters[..count], defaults[..count]));
        }

        return true;
    }

    private void ReadTail()
    {
        IntVars = ReadStrings();
        StringVars = ReadStrings();
        long records = U32();
        RecordCount = (int)Math.Min(records, int.MaxValue);
        for (long r = 0; r < records && _p + 68 <= _bytes.Length; r++)
        {
            int id = (int)U32();
            var parameters = new List<int>();
            for (int k = 0; k < 16; k++)
            {
                int v = (int)U32();
                if (k < 8 && v != -1)
                {
                    parameters.Add(v);
                }
            }

            Labels.Add(new Label(id, parameters.ToArray()));
        }

        while (_p + 12 <= _bytes.Length && Functions.Count < 4096)
        {
            int id = (int)U32();
            Skip(U32() * 8);
            int[] code = ReadCode(U32());
            List<string> strings = ReadStrings();
            int intLocals = ReadStrings().Count;
            int stringLocals = ReadStrings().Count;
            Skip(U32() * 68);
            Functions.Add(new Function(id, code, strings, intLocals, stringLocals));
        }
    }

    private void Reset()
    {
        _p = 0;
        InitCode = Array.Empty<int>();
        Code = Array.Empty<int>();
        Strings = new List<string>();
        IntVars = new List<string>();
        StringVars = new List<string>();
        RecordCount = 0;
        Functions.Clear();
        Labels.Clear();
        Truncated = false;
    }

    private bool PlausibleTable() =>
        _p + 4 <= _bytes.Length &&
        BinaryPrimitives.ReadUInt32LittleEndian(_bytes.AsSpan(_p)) <= _bytes.Length - _p - 4;

    private long U32()
    {
        if (_p + 4 > _bytes.Length)
        {
            _p = _bytes.Length;
            Truncated = true;
            return 0;
        }

        uint value = BinaryPrimitives.ReadUInt32LittleEndian(_bytes.AsSpan(_p));
        _p += 4;
        return value;
    }

    private void Skip(long count)
    {
        long target = _p + count;
        if (target > _bytes.Length)
        {
            Truncated = true;
            target = _bytes.Length;
        }

        _p = (int)target;
    }

    private int[] ReadCode(long count)
    {
        long wanted = _p + count * 8;
        long end = Math.Min(wanted, _bytes.Length);
        if (end < wanted)
        {
            Truncated = true;
        }

        end -= (end - _p) % 8;
        var code = new int[(end - _p) / 4];
        for (int i = 0; i < code.Length; i++)
        {
            code[i] = BinaryPrimitives.ReadInt32LittleEndian(_bytes.AsSpan(_p + i * 4));
        }

        _p = (int)end;
        return code;
    }

    private List<string> ReadStrings()
    {
        var output = new List<string>();
        long count = U32();
        for (long i = 0; i < count; i++)
        {
            if (_p >= _bytes.Length)
            {
                Truncated = true;
                break;
            }

            int end = Array.IndexOf(_bytes, (byte)0, _p);
            if (end < 0)
            {
                end = _bytes.Length;
                Truncated = true;
            }

            output.Add(ShiftJis.Decode(_bytes, _p, end - _p));
            _p = end + 1;
        }

        return output;
    }

    public List<Message> Dialogue()
    {
        var output = new List<Message>();
        if (Legacy)
        {
            LegacyDialogue(output);
            return output;
        }

        var pending = new List<string>();
        string speaker = "";
        for (int i = 0; i + 1 < Code.Length; i += 2)
        {
            int op = Code[i];
            int arg = Code[i + 1];
            if (op == 5 && arg == 1 && i >= 2 && Code[i - 2] == 0)
            {
                int index = Code[i - 1];
                if (index >= 0 && index < Strings.Count)
                {
                    pending.Add(Strings[index]);
                }
            }
            else if (op == 7)
            {
                int function = arg & 0xFFFF;
                if (function == CallSpeaker && pending.Count > 0)
                {
                    speaker = pending[0].TrimStart('@');
                }
                else if (function == CallMessage && pending.Count > 0)
                {
                    output.Add(MakeMessage(speaker, pending[0]));
                    speaker = "";
                }

                pending.Clear();
            }
        }

        if (output.Count == 0)
        {
            LegacyDialogue(output);
        }

        return output;
    }

    private void LegacyDialogue(List<Message> output)
    {
        var seen = new HashSet<int>();
        string previous = "";
        for (int i = 0; i + 1 < Code.Length; i += 2)
        {
            int op = Code[i];
            int arg = Code[i + 1];
            int index = -1;
            if (Legacy && op == 29)
            {
                index = arg;
            }
            else if (!Legacy && op == 5 && arg == 1 && i >= 2 && Code[i - 2] == 0)
            {
                index = Code[i - 1];
            }

            if (index < 0 || index >= Strings.Count)
            {
                continue;
            }

            string text = Strings[index];
            if (LooksLikeMessage(text))
            {
                if (seen.Add(index))
                {
                    output.Add(MakeMessage(previous, text));
                }

                previous = "";
            }
            else if (text.Length > 0 && text.Length <= 24 && !text.Contains('.') &&
                     !text.StartsWith("@v", StringComparison.Ordinal))
            {
                previous = text.TrimStart('@');
            }
        }
    }

    private static bool LooksLikeMessage(string text) =>
        text.Contains('「') || text.Contains('『') || text.Contains('"') ||
        (text.StartsWith("@v", StringComparison.Ordinal) && text.Length > 14);

    private static Message MakeMessage(string speaker, string raw)
    {
        string voice = "";
        string text = raw;
        int at = text.IndexOf("@v", StringComparison.Ordinal);
        if (at >= 0)
        {
            int end = at + 2;
            while (end < text.Length && IsIdChar(text[end]))
            {
                end++;
            }

            voice = text.Substring(at + 2, end - at - 2);
            text = text[..at] + text[end..];
        }

        return new Message(speaker, voice, CleanText(text), raw);
    }

    private static bool IsIdChar(char c) =>
        c is >= '0' and <= '9' or >= 'A' and <= 'Z' or >= 'a' and <= 'z' or '_';

    public static string CleanText(string text)
    {
        var output = new StringBuilder(text.Length);
        int i = 0;
        while (i < text.Length)
        {
            char c = text[i];
            if (c == '@' && i + 1 < text.Length)
            {
                char code = text[i + 1];
                if (code == 'n')
                {
                    output.Append('\n');
                    i += 2;
                    continue;
                }

                if (code == 'k')
                {
                    i += 2;
                    continue;
                }

                if (code is 'a' or 'e')
                {
                    i += 2;
                    continue;
                }

                if (code is 's' or 't' or 'w' or 'm' or 'i')
                {
                    int j = i + 2;
                    while (j < text.Length && j < i + 6 && char.IsAsciiDigit(text[j]))
                    {
                        j++;
                    }

                    if (j > i + 2)
                    {
                        if (code == 's' && j - i == 6 && text[(i + 2)..j] == "4040" && j < text.Length && text[j] is 'ｲ' or 'ｩ')
                        {
                            output.Append(text[j] == 'ｲ' ? '♪' : '♥');
                            j++;
                        }

                        i = j;
                        continue;
                    }
                }

                if (code is 'h' or 'v' or 'H')
                {
                    int j = i + 2;
                    while (j < text.Length && IsIdChar(text[j]))
                    {
                        j++;
                    }

                    i = j;
                    continue;
                }
            }

            output.Append(c);
            i++;
        }

        return output.ToString().Trim();
    }

    public string DialogueText()
    {
        var text = new StringBuilder();
        foreach (Message message in Dialogue())
        {
            string head = message.Speaker;
            if (message.Voice.Length > 0)
            {
                head += $"  [{message.Voice}]";
            }

            head = head.Trim();
            if (head.Length > 0)
            {
                text.Append(head).Append('\n');
            }

            text.Append(message.Text).Append("\n\n");
        }

        return text.ToString();
    }

    public string StringsText()
    {
        var text = new StringBuilder();
        for (int i = 0; i < Strings.Count; i++)
        {
            text.Append($"{i,5}  {Strings[i].Replace("\n", "\\n")}\n");
        }

        return text.ToString();
    }

    public string Disassembly(int limit = 400_000)
    {
        var text = new StringBuilder();
        int lines = 0;
        text.Append($"; {(Legacy ? "older" : "engine")} layout · {InstructionCount} instructions · " +
                    $"{Strings.Count} strings · {IntVars.Count} int vars · {StringVars.Count} string vars\n");
        if (Truncated)
        {
            text.Append("; the file ends early; the engine reads the missing tables as empty\n");
        }

        text.Append('\n');
        Disassemble(Code, Strings, text, ref lines, limit);
        foreach (Function function in Functions)
        {
            text.Append($"\nfunction {function.Id}:\n");
            Disassemble(function.Code, function.Strings, text, ref lines, limit);
        }

        return text.ToString();
    }

    private void Disassemble(int[] program, List<string> table, StringBuilder text, ref int lines,
        int limit)
    {
        int i = 0;
        for (; i + 1 < program.Length && lines < limit; i += 2, lines++)
        {
            int op = program[i];
            int arg = program[i + 1];
            string name = Legacy ? $"OP{op}" : OpNames.GetValueOrDefault(op, $"OP{op}");
            string note = "";
            if (!Legacy)
            {
                if (op == 0 && i + 3 < program.Length && StringOps.Contains(program[i + 2]) &&
                    program[i + 3] == 1 && arg >= 0 && arg < table.Count)
                {
                    note = "  ; " + Quote(table[arg]);
                }
                else if (op == 7)
                {
                    int function = arg & 0xFFFF;
                    int argc = (arg >> 16) & 0xFFFF;
                    note = (function & 0x8000) != 0
                        ? $"  ; script function {function ^ 0x8000}, {argc} args"
                        : $"  ; fn_{function:000}, {argc} args{CallLabel(function)}";
                }
                else if (op is 63 or 64 or 65)
                {
                    note = $"  ; -> {arg}";
                }
            }
            else if (op == 29 && arg >= 0 && arg < table.Count)
            {
                note = "  ; " + Quote(table[arg]);
            }

            text.Append($"{i / 2,6}  {name,-7} {arg}{note}\n");
        }

        if (i + 1 < program.Length)
        {
            text.Append($"; … listing cut at {limit} lines\n");
        }
    }

    private static string CallLabel(int function) => function switch
    {
        CallMessage => " (message)",
        CallSpeaker => " (speaker)",
        _ => "",
    };

    private static string Quote(string text)
    {
        string shown = text.Replace("\n", "\\n");
        if (shown.Length > 120)
        {
            shown = shown[..117] + "…";
        }

        return "\"" + shown + "\"";
    }
}
