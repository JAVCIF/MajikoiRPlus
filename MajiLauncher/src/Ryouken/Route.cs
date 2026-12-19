using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace MajiRemake.Ryouken;

internal sealed record Layer(string Path, int X, int Y, int AX = 1, int AY = 1);
internal sealed record Option(string Text, string Label, string Image = "", int X = 0, int Y = 0);
internal sealed record Line(string Speaker, string Text, string[] Voices, int Index = -1);

internal enum Stop { Text, Choice, Credits, Title, Exit, ReplayEnd }

internal sealed class RouteState
{
    public int Position { get; set; }

    public int Key { get; set; } = -1;
    public string Music { get; set; } = "";
    public string Chapter { get; set; } = "";
    public Dictionary<string, int> Flags { get; set; } = new();
    public Dictionary<int, Layer> Layers { get; set; } = new();
    public List<Option> Choices { get; set; } = new();
    public List<Line> History { get; set; } = new();

    public RouteState Snapshot() => new()
    {
        Position = Position, Key = Key, Music = Music, Chapter = Chapter,
        Flags = new Dictionary<string, int>(Flags), Layers = new Dictionary<int, Layer>(Layers),
        Choices = new List<Option>(Choices), History = History,
    };
}

internal sealed class Route
{
    private readonly List<string> _lines = new();
    private readonly Dictionary<string, int> _labels = new();
    public RouteState State { get; set; } = new();
    public Dictionary<int, (string Path, bool Loop)> Sounds { get; } = new();

    public Action<string>? Unlock { get; set; }

    public (char Kind, int Index)? Replay { get; set; }

    public int LastLine { get; private set; } = -1;

    public Route(RyoukenData data)
    {
        foreach (string script in data.Scripts())
        {
            string text = script.Trim();
            if (!text.StartsWith("*A1_") && !text.StartsWith("*Y1_") && !text.StartsWith("*start")) continue;
            foreach (string line in text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (line.StartsWith("//")) continue;
                if (line[0] == '*') _labels.TryAdd(line, _lines.Count);
                else _lines.Add(line);
            }
        }
    }

    public bool HasLabel(string label) => _labels.ContainsKey(label);

    private const int KeySpan = 100000;
    private string[]? _names;
    private (int Position, int Ordinal)[]? _anchors;

    public int Key(int position)
    {
        if (_anchors == null)
        {
            _names = _labels.Keys.OrderBy(name => name, StringComparer.Ordinal).ToArray();
            _anchors = _names.Select((name, ordinal) => (_labels[name], ordinal)).OrderBy(a => a.Item1).ThenBy(a => a.ordinal).ToArray();
        }
        int found = -1;
        for (int i = 0; i < _anchors.Length && _anchors[i].Position <= position; i++)
            if (found < 0 || _anchors[i].Position > _anchors[found].Position) found = i;
        return found < 0 ? position : _anchors[found].Ordinal * KeySpan + position - _anchors[found].Position;
    }

    public int Resolve(int key)
    {
        Key(0);
        int ordinal = key / KeySpan, offset = key % KeySpan;
        if (ordinal >= _names!.Length) return Math.Clamp(key, 0, _lines.Count);
        int start = _labels[_names[ordinal]];
        int next = _anchors!.Select(a => a.Position).Where(p => p > start).DefaultIfEmpty(_lines.Count).Min();
        return Math.Min(start + offset, next - 1 >= start ? next - 1 : start);
    }

    public void Start(string start = "*A1_0000_0")
    {
        State = new RouteState { Position = _labels[start] };
        Sounds.Clear();
        LastLine = -1;
    }

    private int Value(string s) => int.TryParse(s, out int n) ? n : State.Flags.GetValueOrDefault(s);

    private bool Test(string expr)
    {
        var m = Regex.Match(expr.Replace("(", "").Replace(")", "").Replace(" ", ""), @"^([%\w]+)(==|!=|<=|>=|<|>)([%\w]+)$");
        if (!m.Success) throw new InvalidDataException(expr);
        int a = Value(m.Groups[1].Value), b = Value(m.Groups[3].Value);
        return m.Groups[2].Value switch
        {
            "==" => a == b, "!=" => a != b, "<" => a < b, ">" => a > b, "<=" => a <= b, _ => a >= b,
        };
    }

    private void Calculate(string expr)
    {
        foreach (string part in expr.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            var m = Regex.Match(part, @"^(%\w+)(\+=|-=|\|=|=)([%\w]+)$");
            if (!m.Success) throw new InvalidDataException(part);
            string key = m.Groups[1].Value;
            int n = Value(m.Groups[3].Value);
            State.Flags[key] = m.Groups[2].Value switch
            {
                "+=" => Value(key) + n, "-=" => Value(key) - n, "|=" => Value(key) | n, _ => n,
            };
        }
    }

    private static List<Option> Options(string args)
    {
        var list = new List<Option>();
        foreach (Match m in Regex.Matches(args, "\"([^\"]*)\""))
        {
            string[] f = m.Groups[1].Value.Split(',');
            if (f.Length < 2 || !f[1].StartsWith('*')) continue;
            string image = f.Length > 3 ? f[3] : "";
            int x = f.Length > 4 && int.TryParse(f[4], out int px) ? px : 0;
            int y = f.Length > 5 && int.TryParse(f[5], out int py) ? py : 0;
            list.Add(new Option(f[0], f[1], image, x, y));
        }
        return list;
    }

    public Stop Next(int choice = -1)
    {
        if (State.Choices.Count > 0)
        {
            if (choice < 0) return Stop.Choice;
            State.Position = _labels[State.Choices[choice].Label];
            State.History.Add(new Line("", "【選択肢】" + State.Choices[choice].Text, Array.Empty<string>()));
            State.Choices.Clear();
        }
        Sounds.Clear();
        for (int steps = 0; steps < 4096 && State.Position < _lines.Count; steps++)
        {
            int index = State.Position;
            string line = _lines[State.Position++];
            if (line.StartsWith("if("))
            {
                int close = line.IndexOf(')');
                if (!Test(line[3..close])) continue;
                line = line[(close + 1)..].Trim();
            }
            if (line.Length == 0) continue;
            if (!char.IsAsciiLetter(line[0]))
            {
                int end = line.StartsWith('【') ? line.IndexOf('】') : -1;
                string[] names = end < 0 ? new[] { "" } : line[1..end].Split(',');
                string speaker = names[0];
                int at = speaker.IndexOf('@');
                if (at >= 0) speaker = speaker[(at + 1)..];
                string[] voices = names.Skip(1).Where(v => v.Length >= 4).Select(v => $"vo/{v[1..4]}/{v}.ogg").ToArray();
                State.History.Add(new Line(speaker, line[(end + 1)..].Replace("[n]", "\n"), voices, Key(index)));
                if (State.History.Count > 150) State.History.RemoveAt(0);
                LastLine = index;
                return Stop.Text;
            }

            int space = line.IndexOf(' ');
            string op = space < 0 ? line : line[..space];
            string args = space < 0 ? "" : line[(space + 1)..].Trim();
            string[] fields = args.Split(',', StringSplitOptions.TrimEntries);
            string Part(int i, int j = 0) => fields.ElementAtOrDefault(i)?.Split('@').ElementAtOrDefault(j) ?? "";
            int Number(int i, int fallback = 0, int j = 0) => int.TryParse(Part(i, j), out int v) ? v : fallback;
            var layers = State.Layers;
            switch (op)
            {
                case "goto": State.Position = _labels[args]; break;
                case "cal": Calculate(args); break;
                case "rand": State.Flags[Part(0)] = Random.Shared.Next(Number(1), Number(2) + 1); break;
                case "CS": State.Chapter = args.Trim('"'); break;
                case "SELECT": case "SELECT_IMG":
                    State.Choices = Options(args);
                    if (State.Choices.Count == 0) throw new InvalidDataException(op);
                    return Stop.Choice;
                case "gosub" when args == "*ER":
                    layers.Clear();
                    State.Music = "";
                    return Stop.Credits;
                case "TL": return Stop.Title;
                case "ED": return Stop.Exit;
                case "RM.E": case "XM.E": case "ZM.E":
                {
                    char kind = op[0];
                    int n = Number(0);
                    Unlock?.Invoke((kind == 'R' ? "rp:" : kind == 'X' ? "ex:" : "ez:") + n);
                    if (Replay is { } replay && replay.Kind == kind && replay.Index == n) return Stop.ReplayEnd;
                    break;
                }
                case "BGM":
                    State.Music = Part(0) == "" ? "" : $"bgm/{Part(0)}.ogg";
                    if (Part(0) != "") Unlock?.Invoke(Part(0));
                    break;
                case "SE0": case "SE1": case "SE2":
                    Sounds[op[2] - '0'] = (Part(0) == "" ? "" : $"se/{Part(0)}.ogg", Number(3, 1) == 0);
                    break;
                case "BG": case "EV": case "EV.C": case "EV3": case "EV3.C":
                {
                    int i = op.StartsWith("EV3") ? 1 : 0;
                    if (i == 1 && !Test(fields[0])) break;
                    if (!op.EndsWith(".C") && Number(i + 1, 0, 1) == 0) layers.Clear();
                    string folder = op == "BG" ? "bg" : "ev";
                    if (folder == "bg" && Part(i).StartsWith("EV_")) folder = "ev";
                    layers[0] = new Layer($"{folder}/{Part(i)}.tlg", Number(i + 3, 480), Number(i + 3, 270, 1));
                    if (folder == "ev") Unlock?.Invoke(Part(i));
                    break;
                }
                case "ST": case "ST0":
                {
                    int i = op == "ST" ? 0 : 1;
                    string name = Part(i);
                    if (name.Length < 5) break;
                    string id = name[1..4];
                    int slot = 100 + (i == 0 ? int.Parse(id) : Number(0));
                    int x = Number(i + 2, layers.GetValueOrDefault(slot)?.X ?? 480);
                    layers.Remove(slot);
                    layers[slot] = new Layer($"st/{id}{name[^1]}/{name}.tlg", x, Number(i + 2, 0, 1));
                    break;
                }
                case "CG": case "CGS":
                {
                    string path = Part(1);
                    layers[1000 + Number(0)] = new Layer(path + ".tlg", Number(3, 480), Number(3, 270, 1), Number(6, 1), Number(6, 1, 1));
                    if (path.StartsWith("ev/")) Unlock?.Invoke(path[3..]);
                    break;
                }
                case "ST.XY": case "CG.XY": case "BG.XY":
                {
                    int slot = op == "ST.XY" ? 100 + Number(0) : op == "CG.XY" ? 1000 + Number(0) : 0;
                    int i = slot == 0 ? 1 : 2;
                    if (layers.TryGetValue(slot, out var l)) layers[slot] = l with { X = Number(i, l.X), Y = Number(i + 1, l.Y) };
                    break;
                }
                case "CG.DEL": case "ST2.DEL": case "ST.DEL":
                    bool cg = op == "CG.DEL";
                    if (Part(0) != "") layers.Remove((cg ? 1000 : 100) + Number(0));
                    else foreach (int k in layers.Keys.Where(k => k != 0 && (k >= 1000) == cg).ToArray()) layers.Remove(k);
                    break;
            }
        }
        return Stop.Title;
    }
}
