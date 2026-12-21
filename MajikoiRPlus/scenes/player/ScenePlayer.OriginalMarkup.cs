using System;
using System.Collections.Generic;
using System.Text;
using Godot;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private RichTextLabel? _ogRich;
    private bool _ogRichActive;
    private bool _autoContinue;
    private readonly List<(int At, int Wait)> _typeStops = new();
    private double _stopWait;
    private bool _stopReached;
    private bool _continueLine;
    private int _continueWait;
    private bool _messageContinues;
    private string _shownRaw = "";

    private sealed class OriginalMarkup
    {
        public readonly StringBuilder Code = new();
        public readonly List<(string Prefix, int Wait)> Stops = new();
        public bool Styled;
        public bool Auto;
        public bool Continue;
        public int ContinueWait;
        public int Size = 22;
    }

    private static char OriginalSymbol(char c) => c switch { 'ｲ' => '♪', 'ｩ' => '♥', _ => c };

    private static int Digits(string raw, ref int i, int max)
    {
        int start = i, value = 0;
        while (i < raw.Length && i - start < max && char.IsAsciiDigit(raw[i]))
        {
            value = value * 10 + raw[i] - '0';
            i++;
        }

        return i > start ? value : -1;
    }

    // Fork: el motor original pone las líneas en una rejilla fija y la letra grande crece hacia arriba;
    // la etiqueta de Godot, en cambio, hace más alta la línea y empuja el texto hacia abajo (BEGIN!!! se
    // salía del cuadro). Si justo antes hay una línea vacía (@n@n), se encoge lo que crece la grande.
    private void ShrinkLineBeforeLarge(StringBuilder code, int size, int baseSize)
    {
        // Fork: se saltan las etiquetas ([font_size=22] de un @s2222 en el renglón vacío).
        int SkipBack(int at)
        {
            while (at >= 0)
            {
                if (code[at] == ' ')
                {
                    at--;
                    continue;
                }

                if (code[at] == ']')
                {
                    int open = at;
                    while (open >= 0 && code[open] != '[')
                    {
                        open--;
                    }

                    if (open >= 0 && code.ToString(open, at - open + 1) != "[lb]")
                    {
                        at = open - 1;
                        continue;
                    }
                }

                break;
            }

            return at;
        }

        int end = SkipBack(code.Length - 1);
        if (end < 1 || code[end] != '\n')
        {
            return;
        }

        int previous = SkipBack(end - 1);

        if (previous >= 0 && code[previous] != '\n')
        {
            return;
        }

        Font font = _messageText.GetThemeFont("font");
        int normal = _messageText.GetThemeFontSize("font_size");
        int large = Math.Max(6, (int)Math.Round(size * normal / (float)baseSize));
        float lineHeight = font.GetHeight(normal) + _messageText.GetThemeConstant("line_spacing");
        float wanted = lineHeight - (font.GetHeight(large) - font.GetHeight(normal));
        int small = 1;
        while (small < normal && font.GetHeight(small + 1) + _messageText.GetThemeConstant("line_spacing") <= wanted)
        {
            small++;
        }

        int start = previous + 1;
        string blank = code.ToString(start, end - start + 1);
        string cleared = System.Text.RegularExpressions.Regex.Replace(blank, @"\[font_size=\d+\]", "");
        code.Remove(start, blank.Length).Insert(start, $"[font_size={small}]{cleared}[/font_size]");
    }

    private OriginalMarkup ParseOriginalMarkup(string raw)
    {
        var markup = new OriginalMarkup();
        StringBuilder code = markup.Code;
        bool sized = false;
        bool started = false;
        int i = 0;
        while (i < raw.Length)
        {
            char c = raw[i];
            if (c == '@' && i + 1 < raw.Length)
            {
                char tag = raw[i + 1];
                int at = i + 2;
                switch (tag)
                {
                    case 'n':
                        code.Append('\n');
                        i = at;
                        continue;
                    case 'k':
                        i = at;
                        if (raw.AsSpan(i).Trim().Length > 0)
                        {
                            markup.Stops.Add((code + (sized ? "[/font_size]" : ""), -1));
                        }
                        else
                        {
                            markup.Continue = true;
                        }

                        continue;
                    case 'w':
                    case 't':
                    {
                        int wait = Digits(raw, ref at, 4);
                        if (wait < 0)
                        {
                            break;
                        }

                        i = at;
                        string rest = raw[i..].Trim();
                        if (rest.Length == 0 || rest == "@k")
                        {
                            markup.ContinueWait = wait;
                        }
                        else if (wait > 0)
                        {
                            markup.Stops.Add((code + (sized ? "[/font_size]" : ""), wait));
                        }

                        continue;
                    }
                    case 's':
                    {
                        int value = Digits(raw, ref at, 4);
                        if (value < 0)
                        {
                            break;
                        }

                        i = at;
                        // Fork: @sWWHH es ancho y alto; el tamaño de la letra es el alto (BEGIN!!! con @s4455 va a 55).
                        int size = value >= 100 ? (value % 100 > 0 ? value % 100 : value / 100) : value;
                        if (sized)
                        {
                            code.Append("[/font_size]");
                            sized = false;
                        }

                        int baseSize = _originalGame ? 22 : 24;
                        if (size != baseSize && size > 0)
                        {
                            if (_originalGame && size > baseSize)
                            {
                                ShrinkLineBeforeLarge(code, size, baseSize);
                            }

                            code.Append($"[font_size={Math.Max(6, (int)Math.Round(size * _messageText.GetThemeFontSize("font_size") / (float)baseSize))}]");
                            sized = true;
                            markup.Styled = true;
                            if (!started)
                            {
                                markup.Size = size;
                            }
                        }

                        continue;
                    }
                    case 'i':
                    {
                        int indent = Digits(raw, ref at, 3);
                        if (indent < 0)
                        {
                            break;
                        }

                        i = at;
                        float space = OriginalTextFont.GetStringSize(" ", HorizontalAlignment.Left, -1, OriginalTextSize).X;
                        code.Append(' ', Math.Max(1, (int)Math.Round(indent * TextScale / Math.Max(1, space))));
                        markup.Styled = true;
                        continue;
                    }
                    case 'v':
                    case 'h':
                    case 'H':
                        while (at < raw.Length && (char.IsAsciiLetterOrDigit(raw[at]) || raw[at] == '_'))
                        {
                            at++;
                        }

                        i = at;
                        continue;
                    case 'a':
                    case 'e':
                        markup.Auto = true;
                        i = at;
                        continue;
                    case 'm':
                    {
                        if (Digits(raw, ref at, 4) < 0)
                        {
                            break;
                        }

                        i = at;
                        continue;
                    }
                }
            }

            if (!char.IsWhiteSpace(c))
            {
                started = true;
            }

            code.Append(c == '[' ? "[lb]" : sized && _originalGame ? OriginalSymbol(c).ToString() : c.ToString());
            i++;
        }

        if (sized)
        {
            code.Append("[/font_size]");
        }

        return markup;
    }

    private void ApplyOriginalMarkup(string raw)
    {
        _typeStops.Clear();
        _stopWait = 0;
        _stopReached = false;
        _autoContinue = false;
        _continueLine = false;
        _continueWait = 0;
        _ogRichActive = false;
        _messageText.SelfModulate = Colors.White;
        if (_ogRich != null)
        {
            _ogRich.Visible = false;
        }

        if (raw.IndexOf('@') < 0)
        {
            return;
        }

        OriginalMarkup markup = ParseOriginalMarkup(raw);
        _autoContinue = markup.Auto;
        _continueLine = markup.Continue;
        _continueWait = markup.ContinueWait;
        // Fork: el texto estilo serie A (A-4/A-5 con GrisaiaCustom) ya maneja @s, el texto libre y el
        // estrechado; la etiqueta enriquecida lo taparía sin centrado ni posición (la carta de A-4).
        if (AStyleText)
        {
            return;
        }

        if (!markup.Styled && markup.Stops.Count == 0)
        {
            return;
        }

        RichTextLabel rich = OriginalRich();
        rich.Size = _messageText.Size;
        rich.Material = _messageText.Material;
        rich.AddThemeFontOverride("normal_font", _messageText.GetThemeFont("font"));
        rich.AddThemeFontSizeOverride("normal_font_size", _messageText.GetThemeFontSize("font_size"));
        rich.AddThemeColorOverride("default_color", _messageText.GetThemeColor("font_color"));
        rich.AddThemeColorOverride("font_outline_color", _messageText.GetThemeColor("font_outline_color"));
        rich.AddThemeColorOverride("font_shadow_color", _messageText.GetThemeColor("font_shadow_color"));
        rich.AddThemeConstantOverride("outline_size", _messageText.GetThemeConstant("outline_size"));
        rich.AddThemeConstantOverride("shadow_offset_x", _messageText.GetThemeConstant("shadow_offset_x"));
        rich.AddThemeConstantOverride("shadow_offset_y", _messageText.GetThemeConstant("shadow_offset_y"));
        rich.AddThemeConstantOverride("line_separation", _messageText.GetThemeConstant("line_spacing"));
        foreach ((string prefix, int wait) in markup.Stops)
        {
            rich.Text = prefix;
            _typeStops.Add((rich.GetTotalCharacterCount(), wait));
        }

        rich.Text = markup.Code.ToString();
        rich.VisibleCharacters = _typing ? 0 : -1;
        rich.Visible = true;
        _ogRichActive = true;
        _messageText.SelfModulate = Colors.Transparent;
    }

    private RichTextLabel OriginalRich()
    {
        if (_ogRich != null && IsInstanceValid(_ogRich))
        {
            return _ogRich;
        }

        _ogRich = new RichTextLabel
        {
            BbcodeEnabled = true,
            ScrollActive = false,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = Control.MouseFilterEnum.Ignore,
            ClipContents = false,
            Visible = false,
        };
        _messageText.AddChild(_ogRich);
        return _ogRich;
    }

    private ulong _messageStartMs;

    // Fork: en la serie A, @tNNNN@k es un instante de la voz en centésimas (@t0500 = 5,00 s): el texto
    // que sigue aparece cuando la voz llega ahí (Benkei: "...perfectly." y a los 5 s "Hm...?"). Sin voz,
    // cuenta desde que salió el mensaje.
    private bool UpdateContinueLine(double delta)
    {
        if (!_continueLine || _typing || _skipMode || _skipToChoice)
        {
            return false;
        }

        if (AStyleText)
        {
            double at = _voice.Playing ? _voice.GetPlaybackPosition() : (Time.GetTicksMsec() - _messageStartMs) / 1000.0;
            if (at * 100 >= _continueWait)
            {
                _messageContinues = true;
                Advance();
            }

            return true;
        }

        _autoWait += delta;
        if (_autoWait * 1000 >= _continueWait)
        {
            _messageContinues = true;
            Advance();
        }

        return true;
    }

    private void SetTypedCharacters(int count)
    {
        _messageText.VisibleCharacters = count;
        if (_screenTextActive && _screenText != null)
        {
            _screenText.VisibleCharacters = count;
        }
        if (_ogRichActive && _ogRich != null)
        {
            _ogRich.VisibleCharacters = count;
        }
    }

    private int TypedTotal => _ogRichActive && _ogRich != null ? _ogRich.GetTotalCharacterCount() : _messageText.GetTotalCharacterCount();

    private int TypeLimit => _typeStops.Count > 0 ? _typeStops[0].At : TypedTotal;

    private void UpdateTypeStop(double delta)
    {
        if (!_stopReached || _typeStops.Count == 0)
        {
            return;
        }

        int wait = _typeStops[0].Wait;
        if (wait < 0)
        {
            return;
        }

        _stopWait += delta * 1000;
        if (_stopWait >= wait)
        {
            PassTypeStop();
        }
    }

    private void PassTypeStop()
    {
        if (_typeStops.Count > 0)
        {
            _typed = _typeStops[0].At;
            _typeStops.RemoveAt(0);
        }

        _stopWait = 0;
        _stopReached = false;
        _clickIcon.Visible = false;
    }

    private void TypingClick()
    {
        if (_typeStops.Count == 0)
        {
            FinishTyping();
            return;
        }

        if (_stopReached)
        {
            PassTypeStop();
            return;
        }

        _typed = _typeStops[0].At;
        SetTypedCharacters((int)_typed);
        _stopReached = true;
        _stopWait = 0;
        if (_typeStops[0].Wait < 0)
        {
            _clickIcon.Visible = true;
        }
    }
}
