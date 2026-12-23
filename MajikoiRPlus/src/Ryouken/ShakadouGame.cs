using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using MajikoiRPlus.Game;
using Nexas.Formats;

namespace MajikoiRPlus.Ryouken;

public partial class RyoukenPlayer
{
    public const string ShakadouPortrait = "st/043M/S043_1AA1AA_000_M.tlg";

    private readonly bool _shakadou = Game == GameId.Shakadou;
    private ShakadouStage? _scene;
    private double _wait;
    private bool _resume, _waitClick, _held, _event, _faceAlways;
    private string _face = "";
    private int _lineSize;
    private Shake? _windowShake;
    private TextureRect _frame = null!, _plate = null!, _plateFrame = null!, _faceArt = null!;
    private Control _faceBox = null!;
    private readonly Dictionary<string, Task<Movie?>> _movies = new();
    private readonly Fade _musicFade = new();
    private readonly Fade[] _effectFades = { new(), new(), new() };
    private static Shader? _gradientShader, _faceShader;

    private static readonly int[] StandIds = { 43, 0, 21, 88, 52 };
    private static readonly int[] StandX = { 480, 240, 720, -480, 1440, 360, 600, 120, 840, 0, 960, -720, 1680, -120, 1080 };
    private static readonly Vector2[] SlideFrom =
    {
        new(0, 0), new(-50, 0), new(50, 0), new(0, 50), new(-50, 50), new(50, 50), new(0, -50), new(-50, -50), new(50, -50),
    };
    private static readonly string[] ShakadouVoices = { "043", "000", "021", "088", "052", "309", "632" };

    private sealed class Fade
    {
        public float Gain = 1;
        public double Left, Length, Delay;
        public string Pending = "";
        public bool Loop;
    }

    private string VoiceGroup(string path)
    {
        if (!_shakadou) return RyoukenSystem.VoiceGroup(path);
        string name = path[(path.LastIndexOf('/') + 1)..];
        if (name.Length < 4 || !int.TryParse(name.AsSpan(1, 3), out int id)) return "";
        return StandIds.Contains(id) ? $"{id:000}" : id >= 600 ? "632" : "309";
    }

    private void BuildScene()
    {
        _scene = new ShakadouStage(Tex, LoadMovie, name =>
        {
            if (_data.Read($"mask/{name}.png") is not byte[] bytes) return null;
            var image = new Image();
            return image.LoadPngFromBuffer(bytes) == Error.Ok ? image : null;
        });
        _stage.AddChild(_scene);
        _stage.MoveChild(_scene, _art.GetIndex());
    }

    private Movie? LoadMovie(string name)
    {
        PrefetchMovie(name);
        try { return _movies[name].Result; }
        catch (AggregateException error)
        {
            GD.PushWarning(error.GetBaseException().Message);
            return null;
        }
    }

    private void PrefetchMovie(string name)
    {
        if (_movies.ContainsKey(name)) return;
        if (_movies.Count >= 3)
            foreach (string old in _movies.Where(m => m.Value.IsCompleted).Select(m => m.Key).Take(_movies.Count - 2).ToArray()) _movies.Remove(old);
        var data = _data;
        _movies[name] = Task.Run(() => Movie.Decode(data.Read($"an/{name}.dat")));
    }

    private bool Fast => _skip || _jump || _held || !_sys.Effects[0];

    private bool Hold(double time, bool click, bool hide)
    {
        if (Fast || time <= 0) return false;
        _wait = time;
        _waitClick = click;
        if (hide) _ui.Visible = false;
        _name.Text = _text.Text = "";
        _faceBox.Visible = _plate.Visible = _plateFrame.Visible = false;
        _clickIcon.Visible = _readIcon.Visible = false;
        return true;
    }

    private void EndWait()
    {
        _wait = 0;
        _resume = true;
        _scene!.EndWipe();
        Step();
    }

    private bool Command(string op, string[] f)
    {
        var scene = _scene!;
        string S(int i, int j = 0) => f.ElementAtOrDefault(i)?.Split('@').ElementAtOrDefault(j)?.Trim() ?? "";
        int N(int i, int j = 0, int fallback = 0)
        {
            string s = S(i, j);
            if (s.StartsWith("0x") && int.TryParse(s.AsSpan(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int hex)) return hex;
            return int.TryParse(s, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int n) ? n : fallback;
        }
        bool wait = false;
        int dot = op.IndexOf('.');
        string kind = dot < 0 ? op : op[..dot], verb = dot < 0 ? "" : op[(dot + 1)..];
        switch (op)
        {
            case "BG": case "EV":
                wait = Background(op == "EV", S(0), S(2), S(4).Length + S(4, 1).Length > 0, N);
                break;
            case "EV.C": case "BG.C":
                scene.Put(ShakadouStage.Bg, $"{(op == "EV.C" ? "ev" : "bg")}/{S(0)}", false, N(1, 0, 250));
                break;
            case "ST": case "ST0": case "ST2":
            {
                int i = op == "ST0" ? 1 : 0;
                string name = S(i);
                if (name.Length < 5 || !int.TryParse(name.AsSpan(1, 3), out int id)) break;
                Stand(op == "ST2", i == 1 ? N(0) : id, name, i, (a, b, c) => N(a, b, c));
                break;
            }
            case "ST.EM": Emote(N(0), S(1), N(2), N(2, 1), N(3), N(3, 1)); break;
            case "CG":
            {
                int id = ShakadouStage.Cg + N(0);
                bool live = scene.Live(id);
                if (!live) scene.Drop(id);
                var cg = scene.Put(id, S(1), !live);
                int t = N(2, 0, 500), ease = N(2, 2, 2);
                cg.Flip = N(1, 1);
                cg.Blend = N(1, 2, 1);
                (cg.AX, cg.AY) = (N(5, 0, 1), N(5, 1, 1));
                float x = N(3, 0, 480), y = N(3, 1, 270), alpha = N(3, 2, 255);
                if (!live) cg.Order = N(4, 2, 5);
                if (live || t <= 1)
                {
                    (cg[Channel.X], cg[Channel.Y], cg[Channel.Alpha]) = (x, y, alpha);
                    break;
                }
                float move = N(3, 3, -1) < 0 ? t : N(3, 3);
                (cg[Channel.X], cg[Channel.Y], cg[Channel.Alpha]) = (x + N(4), y + N(4, 1), 0);
                cg.Tween(Channel.X, x, move, ease);
                cg.Tween(Channel.Y, y, move, ease);
                cg.Tween(Channel.Alpha, alpha, t, 0);
                break;
            }
            case "CG.AN":
            {
                int id = ShakadouStage.Cg + N(0), delay = N(2, 1);
                scene.Drop(id);
                var cg = scene.Play(id, S(1), N(4, 0, 1), delay);
                cg.Flip = N(1, 1);
                cg.Blend = N(1, 2, 1);
                (cg.AX, cg.AY) = (N(5, 0, 1), N(5, 1, 1));
                (cg[Channel.X], cg[Channel.Y], cg[Channel.Alpha]) = (N(3, 0, 480), N(3, 1, 270), 0);
                if (delay > 0) cg.Tween(Channel.Alpha, 0, delay, 0);
                cg.Tween(Channel.Alpha, N(3, 2, 255), N(2, 0, 1), 0, delay > 0);
                break;
            }
            case "SC.FL":
                scene.Flash(new Color((uint)N(0, 1, 0xFFFFFF) << 8 | 255), N(1), N(1, 1), N(1, 2, 2), N(2, 0, 1));
                break;
            case "SC.SK": scene.ShakeScreen(Shaking(0, N)); break;
            case "MW.SK": _windowShake = Shaking(0, N); break;
            case "SC.FD":
            {
                int t = N(0, 0, 1000);
                if (t <= 1 || Fast) break;
                scene.Wipe(t, N(0, 2), S(1), N(1, 1, 128));
                wait = Hold(t, _sys.Effects[2], true);
                break;
            }
            case "WA":
            {
                int click = N(2, 0, 1);
                wait = Hold(N(0), click != 0, N(1, 0, 1) != 0);
                break;
            }
            case "MW.FC": _face = S(0).Length > 0 ? FacePath(S(0)) : ""; break;
            case "MW.FM": _faceAlways = N(0) != 0; break;
            case "MW.TP": _lineSize = N(0); break;
            case "MW.SP": _event = N(0, 0, 1) != 0; break;
            case "BGM":
                if (S(0).Length > 0)
                {
                    _musicFade.Left = 0;
                    _musicFade.Gain = N(2, 0, 100) / 100f;
                    Music($"bgm/{S(0)}.ogg");
                }
                else FadeMusic(N(1));
                break;
            case "SE0": case "SE1": case "SE2": Effect(op[2] - '0', S(0), N(1), N(1, 1), N(2, 0, 100), N(3, 0, 1) == 0); break;
            case "ST.DEL": case "ST2.DEL": case "CG.DEL": Remove(op, S(0).Length == 0, N(0), N); break;
            default:
                if (kind is "ST" or "CG" or "BG" or "EV") Animate(kind, verb, N);
                break;
        }
        if (Fast) scene.Settle();
        return wait;
    }

    private delegate int Number(int field, int part = 0, int fallback = 0);

    private bool Background(bool story, string name, string mask, bool slide, Number n)
    {
        var scene = _scene!;
        int t = n(1, 0, 1000), ease = n(1, 2);
        float x = n(3, 0, 480), y = n(3, 1, 270);
        bool wipe = t > 1 && !Fast;
        if (wipe) scene.Wipe(t, ease, mask, n(2, 1, 128));
        _event = story;
        if (n(1, 1) == 0) scene.DropRange(ShakadouStage.Emote, 914);
        scene.Tone = story ? "" : name.Split('_').ElementAtOrDefault(2) ?? "";
        var bg = scene.Put(ShakadouStage.Bg, $"{(story ? "ev" : "bg")}/{name}", false);
        bg.Flip = n(0, 1);
        if (slide && t > 0)
        {
            float move = n(3, 3, -1) < 0 ? t : n(3, 3);
            (bg[Channel.X], bg[Channel.Y]) = (n(4, 0, 480), n(4, 1, 270));
            bg.Tween(Channel.X, x, move, ease);
            bg.Tween(Channel.Y, y, move, ease);
        }
        else (bg[Channel.X], bg[Channel.Y]) = (x, y);
        return wipe && Hold(t, _sys.Effects[2], true);
    }

    private static string FacePath(string name)
    {
        string[] p = name.Split('_');
        return p.Length < 3 ? "" : $"st/{p[0][1..]}S/{p[0]}_{p[1]}_{p[2]}_S";
    }

    private static int StandSlot(int id) => ShakadouStage.Stand + Math.Max(0, Array.IndexOf(StandIds, id));

    private void Stand(bool table, int id, string name, int shift, Number n)
    {
        var scene = _scene!;
        const int none = int.MinValue;
        int slot = StandSlot(id), at = shift + 1;
        _face = FacePath(name);
        int t = n(at, 0, 250), ease = n(at, 2, 2);
        bool live = scene.Live(slot);
        int x, y, alpha, move, order, dx = 0, dy = 0;
        if (table)
        {
            int way = n(at + 1), scale = n(at + 1, 1, 1);
            order = n(at + 1, 2, none);
            x = n(at + 2, 0, live ? none : 0);
            y = n(at + 2, 1, live ? none : 0);
            alpha = n(at + 2, 2, live ? none : 255);
            move = n(at + 2, 3, -1);
            if (live && way == 0) x = y = order = none;
            if (x != none) x = StandX[Math.Clamp(x, 0, StandX.Length - 1)];
            if (!live && way is > 0 and < 9)
            {
                dx = (int)SlideFrom[way].X * scale;
                dy = (int)SlideFrom[way].Y * scale;
            }
        }
        else
        {
            x = n(at + 1, 0, live ? none : 480);
            y = n(at + 1, 1, live ? none : 0);
            alpha = n(at + 1, 2, live ? none : 255);
            move = n(at + 1, 3, -1);
            (dx, dy, order) = (n(at + 2), n(at + 2, 1), n(at + 2, 2, none));
        }
        if (move < 0) move = t;
        EndEmote(slot, t);
        if (!live) scene.Drop(slot);
        var stand = scene.Put(slot, $"st/{name[1..4]}{name[^1]}/{name}", !live, t);
        if (order != none) stand.Order = order;
        else if (!live) stand.Order = 5;
        float ty = 206 + y;
        if (t == 0)
        {
            if (x != none) stand[Channel.X] = x;
            if (y != none) stand[Channel.Y] = ty;
            if (alpha != none) stand[Channel.Alpha] = alpha;
            return;
        }
        if (x != none && y != none)
            foreach (var other in scene.Range(ShakadouStage.Stand, 914))
                if (other != stand && !other.Leaving && Mathf.IsEqualApprox(other.Target(Channel.X), x) && Mathf.IsEqualApprox(other.Target(Channel.Y), ty))
                {
                    other.Tween(Channel.Alpha, 0, t, 0, false, true);
                    EndEmote(other.Id, t);
                    break;
                }
        if (!live)
        {
            (stand[Channel.X], stand[Channel.Y], stand[Channel.Alpha]) = (x + dx, ty + dy, 0);
            stand.Tween(Channel.Alpha, alpha, t, 0);
            if (dx == 0 && dy == 0) return;
        }
        if (x != none) stand.Tween(Channel.X, x, move, ease);
        if (y != none) stand.Tween(Channel.Y, ty, move, ease);
        if (live && alpha != none) stand.Tween(Channel.Alpha, alpha, move, 0);
    }

    private void Remove(string op, bool all, int number, Number n)
    {
        var scene = _scene!;
        bool cg = op == "CG.DEL";
        int from = cg ? ShakadouStage.Cg : ShakadouStage.Stand, to = cg ? 909 : 914;
        int slot = cg ? ShakadouStage.Cg + number : StandSlot(number);
        int t = n(1, 0, 250), ease = n(1, 2, -2);
        bool append = (n(1, 1) & 1) != 0;
        Vector2 shift = new(n(2), n(2, 1));
        if (op == "ST2.DEL") shift = n(2) is > 0 and < 9 ? SlideFrom[n(2)] * n(2, 1, 1) : Vector2.Zero;
        foreach (var sprite in all ? scene.Range(from, to) : scene.Range(slot, slot))
        {
            if (!cg) EndEmote(sprite.Id, t);
            if (t == 0)
            {
                scene.Drop(sprite.Id);
                continue;
            }
            if (shift != Vector2.Zero)
            {
                sprite.Tween(Channel.X, sprite[Channel.X] + shift.X, t, ease, append);
                sprite.Tween(Channel.Y, sprite[Channel.Y] + shift.Y, t, ease, append);
            }
            sprite.Tween(Channel.Alpha, n(2, 2), t, 0, append, true);
        }
    }

    private static Shake? Shaking(int i, Number n)
    {
        int mode = n(i) & 7;
        return Trembling(n(i + 2), n(i + 2, 1), n(i + 1, 0, 100), n(i + 1, 1), n(i + 1, 2, 2), n(i + 3, 0, 1), mode);
    }

    private static Shake? Trembling(int x, int y, int time, int delay, int ease, int count, int mode) => (x == 0 && y == 0) || time <= 0 ? null
        : new Shake { X = x, Y = y, Period = time, Delay = delay, Ease = ease, Count = count, Mode = mode };

    private void Animate(string kind, string verb, Number raw)
    {
        var scene = _scene!;
        bool back = kind is "BG" or "EV";
        int shift = back ? 1 : 0;
        int n(int i, int j = 0, int fallback = 0) => raw(i - shift, j, fallback);
        int slot = back ? ShakadouStage.Bg : kind == "ST" ? StandSlot(raw(0)) : ShakadouStage.Cg + raw(0);
        float lift = kind == "ST" ? 206 : 0;
        if (verb == "DF")
        {
            if (n(1) == 3) scene.Blur(slot, n(2));
            return;
        }
        if (scene.Find(slot) is not { } sprite) return;
        if (verb == "SK")
        {
            sprite.Shake = Shaking(1 - shift, raw);
            return;
        }
        int t = n(1, 0, 500), ease = n(1, 2, 2);
        bool append = (n(1, 1) & 1) != 0;
        void Go(Channel c, float to, int type)
        {
            if (t == 0) sprite[c] = to;
            else sprite.Tween(c, to, t, type, append);
        }
        switch (verb)
        {
            case "MOV":
                if (kind == "ST") EndEmote(slot, t);
                if (n(3, 0, 99) != 99) sprite.Order = n(3);
                if (n(2, 0, -999) != -999) Go(Channel.X, n(2), ease);
                if (n(2, 1, -999) != -999) Go(Channel.Y, n(2, 1) + lift, ease);
                if (n(2, 2, -1) >= 0) Go(Channel.Alpha, n(2, 2), 0);
                break;
            case "X": Go(Channel.X, n(2, 0, 480), ease); break;
            case "Y": Go(Channel.Y, n(2, 0, kind == "ST" ? 0 : 270) + lift, ease); break;
            case "XY":
                Go(Channel.X, n(2, 0, 480), ease);
                Go(Channel.Y, n(3, 0, kind == "ST" ? 0 : 270) + lift, ease);
                break;
            case "A": Go(Channel.Alpha, n(2), 0); break;
            case "WH":
                Go(Channel.W, n(2, 0, 100), ease);
                Go(Channel.H, n(3, 0, 100), ease);
                break;
            case "RX": Go(Channel.RX, n(2), ease); break;
            case "RY": Go(Channel.RY, n(2), ease); break;
            case "RZ": Go(Channel.RZ, n(2), ease); break;
            case "RXYZ":
                Go(Channel.RX, n(2), ease);
                Go(Channel.RY, n(3), ease);
                Go(Channel.RZ, n(4), ease);
                break;
            case "DU": sprite.Shake = Trembling(0, n(2, 0, 25), t, 0, ease, n(3, 0, 1), 3); break;
            case "RL": sprite.Shake = Trembling(n(2, 0, 25), 0, t, 0, ease, n(3, 0, 1), 3); break;
            case "DUD": sprite.Shake = Trembling(0, n(2, 0, 25), t, 0, n(1, 2, 1), n(3, 0, 1), 2); break;
            case "RLR": sprite.Shake = Trembling(n(2, 0, 25), 0, t, 0, n(1, 2, 1), n(3, 0, 1), 2); break;
        }
    }

    private void EndEmote(int slot, float time)
    {
        if (_scene!.Find(ShakadouStage.Emote + slot - ShakadouStage.Stand) is { Leaving: false } emote)
            emote.Tween(Channel.Alpha, 0, time, 0, false, true);
    }

    private void Emote(int stand, string name, int delay, int side, int x, int y)
    {
        var scene = _scene!;
        int slot = StandSlot(stand);
        if (Fast || scene.Find(slot) is not { } body) return;
        int id = ShakadouStage.Emote + slot - ShakadouStage.Stand;
        float flip = -Math.Max(1, side), turn = side == 2 ? 0 : 180;
        float bx = body[Channel.X] + x, by = body[Channel.Y] + y;
        scene.Drop(id);
        var e = scene.Put(id, name.StartsWith("音符") ? "em/音符1" : name.StartsWith("溜息") ? "em/溜息1" : "em/三線1", true);
        e.Order = body.Order;
        void Pose(float px, float py, float alpha, float angle, float size)
        {
            (e[Channel.X], e[Channel.Y], e[Channel.Alpha], e[Channel.RZ]) = (bx + px * flip, by + py, alpha, angle);
            e[Channel.W] = e[Channel.H] = size;
        }
        void To(Channel c, float to, float time, int ease = 0, bool last = false) => e.Tween(c, to, time, ease, true, last);
        void Still(float time)
        {
            foreach (var c in new[] { Channel.X, Channel.Y, Channel.Alpha, Channel.W, Channel.H, Channel.RZ }) To(c, e[c], time);
        }
        if (name.StartsWith("音符"))
        {
            Pose(20, 30, 0, -15 * flip, 100);
            Still(delay);
            (int X, int Y, int A, int R)[] path = { (0, 0, 255, -15), (-10, 20, 255, 15), (10, -10, 255, 15), (20, 10, 255, -15), (0, -20, 255, -15), (-10, 0, 0, 15) };
            for (int i = 0; i < path.Length; i++)
            {
                bool last = i == path.Length - 1;
                To(Channel.X, bx + path[i].X * flip, 250);
                To(Channel.Y, by + path[i].Y, 250);
                To(Channel.RZ, path[i].R * flip, 250);
                if (name.EndsWith("_3"))
                {
                    To(Channel.W, 90 - 10 * i, 250);
                    To(Channel.H, 90 - 10 * i, 250);
                }
                To(Channel.Alpha, path[i].A, 250, 0, last);
            }
        }
        else if (name.StartsWith("溜息"))
        {
            e[Channel.RY] = turn;
            Pose(0, 20, 0, -30, 50);
            Still(delay);
            foreach (var (px, py, alpha, size, angle, ease) in new[] { (-40, 40, 255, 90, 0, 1), (-50, 50, 0, 100, 5, -1) })
            {
                To(Channel.X, bx + px * flip, 500, ease);
                To(Channel.Y, by + py, 500, ease);
                To(Channel.RZ, angle, 500, ease);
                To(Channel.W, size, 500);
                To(Channel.H, size, 500);
                To(Channel.Alpha, alpha, 500, ease, alpha == 0);
            }
        }
        else
        {
            e[Channel.RY] = turn;
            Pose(0, 0, 0, 0, 100);
            Still(delay);
            foreach (var (alpha, time) in new[] { (255, 1), (255, 150), (0, 1), (0, 100), (255, 1), (255, 150), (0, 1), (0, 100), (255, 1), (255, 250) })
                To(Channel.Alpha, alpha, time);
            To(Channel.Alpha, 0, 250, 0, true);
        }
    }

    private void FadeMusic(double time)
    {
        _musicPath = "";
        if (time <= 0 || !_music.Playing) _music.Stop();
        else _musicFade.Left = _musicFade.Length = time;
    }

    private void Effect(int channel, string name, double time, double delay, int volume, bool loop)
    {
        var fade = _effectFades[channel];
        fade.Pending = "";
        if (name.Length == 0)
        {
            if (time <= 0 || !_effects[channel].Playing) _effects[channel].Stop();
            else fade.Left = fade.Length = time;
            return;
        }
        fade.Left = 0;
        if (Fast && !loop) return;
        fade.Gain = volume / 100f;
        (fade.Pending, fade.Loop, fade.Delay) = ($"se/{name}.ogg", loop, delay);
        if (delay <= 0) RunEffect(channel);
    }

    private void RunEffect(int channel)
    {
        var fade = _effectFades[channel];
        Play(_effects[channel], fade.Pending, fade.Loop);
        fade.Pending = "";
    }

    private static float Gain(Fade fade) => fade.Gain * (fade.Left > 0 ? (float)(fade.Left / fade.Length) : 1);

    private void StopShakadouSounds()
    {
        foreach (var fade in _effectFades)
        {
            fade.Pending = "";
            fade.Left = 0;
        }
    }

    private void ShakadouProcess(double delta)
    {
        double ms = delta * 1000;
        if (_cancel.Count == 0) _scene!.Advance(delta);
        for (int i = 0; i < _effectFades.Length; i++)
        {
            var fade = _effectFades[i];
            if (fade.Pending.Length > 0 && (fade.Delay -= ms) <= 0) RunEffect(i);
            if (fade.Left > 0 && (fade.Left -= ms) <= 0) _effects[i].Stop();
        }
        if (_musicFade.Left > 0 && (_musicFade.Left -= ms) <= 0) _music.Stop();
        if (_windowShake != null)
        {
            _windowShake.Time += ms;
            if (_windowShake.Done) _windowShake = null;
        }
        _ui.Position = _windowShake?.Offset ?? Vector2.Zero;
    }

    private SceneState CaptureScene()
    {
        var state = new SceneState { Event = _event, FaceShown = _faceAlways, Face = _face, TextSize = _lineSize };
        _scene!.Capture(state);
        return state;
    }

    private void RestoreScene(SceneState? state)
    {
        _wait = 0;
        _windowShake = null;
        state ??= new SceneState();
        (_event, _faceAlways, _face, _lineSize) = (state.Event, state.FaceShown, state.Face, state.TextSize);
        _scene!.Restore(state);
    }

    private void BuildShakadouWindow()
    {
        _frame = Sprite(_ui, "sys/window/window1", 4, 394);
        _window = Sprite(_ui, "sys/window/window2", 4, 394);
        _faceBox = new Control { ClipContents = true, MouseFilter = MouseFilterEnum.Ignore };
        _ui.AddChild(_faceBox);
        _faceArt = Sprite(_faceBox, "sys/window/name1", 0, 0);
        _plateFrame = Sprite(_ui, "sys/window/name1", 211, 385);
        _plate = Sprite(_ui, "sys/window/name2", 212, 385);
    }

    private void StyleShakadouWindow()
    {
        bool simple = _sys.SimpleWindow && _event;
        var glass = new Color(1, 1, 1, _sys.WindowAlpha / 100f);
        void Art(TextureRect rect, string path, Color tint)
        {
            rect.Texture = path.Length > 0 ? Tex(path) : null;
            rect.Size = rect.Texture?.GetSize() ?? Vector2.Zero;
            rect.SelfModulate = _window.Visible ? tint : Colors.Transparent;
        }
        Art(_frame, simple ? "" : "sys/window/window1", Colors.White);
        Art(_window, simple ? "sys/window/window3" : "sys/window/window2", glass);
        Art(_plateFrame, simple ? "" : "sys/window/name1", Colors.White);
        Art(_plate, simple ? "sys/window/name3" : "sys/window/name2", glass);
        var line = _route?.State.History.LastOrDefault();
        var tint = LineColor(line);
        _gradientShader ??= new Shader
        {
            Code = @"shader_type canvas_item;
uniform vec4 tint = vec4(1.0);
uniform float pitch = 37.0;
uniform float height = 28.0;
varying float at;

void vertex() {
    at = VERTEX.y;
}

void fragment() {
    COLOR.rgb *= mix(vec3(1.0), tint.rgb, clamp(mod(at, pitch) / height, 0.0, 1.0));
}
",
        };
        foreach (var label in new[] { _name, _text })
        {
            int size = label == _text && _lineSize > 0 ? _lineSize : 24;
            float height = _font.GetHeight(size), pitch = size == 24 ? 37 : size * 1.5f;
            label.AddThemeFontSizeOverride("font_size", size);
            label.AddThemeConstantOverride("line_spacing", (int)Math.Round(pitch - height));
            label.AddThemeColorOverride("font_color", Colors.White);
            label.AddThemeColorOverride("font_outline_color", Colors.Black);
            if (label.Material is not ShaderMaterial) label.Material = new ShaderMaterial { Shader = _gradientShader };
            var material = (ShaderMaterial)label.Material;
            material.SetShaderParameter("tint", _sys.FontGradation ? tint : Colors.White);
            material.SetShaderParameter("pitch", pitch);
            material.SetShaderParameter("height", height);
        }
    }

    private static Color LineColor(Line? line)
    {
        if (line == null || line.Who.Length + line.Voices.Length == 0) return Colors.White;
        string id = line.Voices.Length > 0 ? line.Voices[0][3..6] : "";
        return (id, line.Who) switch
        {
            ("043", _) or (_, "釈迦堂" or "Shakadou") => new Color("79c2ff"),
            ("000", _) or (_, "さくら" or "Sakura") => new Color("fff479"),
            ("021", _) or (_, "準" or "Jun") => new Color("ffc979"),
            ("088", _) or (_, "大村" or "Oomura") => new Color("95abe7"),
            ("052", _) or (_, "ヒューム" or "Hume") => new Color("c8da86"),
            _ => Colors.White,
        };
    }

    private void DressLine(Line? line, bool choosing)
    {
        bool named = line is { Speaker.Length: > 0 } && !choosing;
        _plate.Visible = _plateFrame.Visible = named;
        if (choosing) _name.Text = _text.Text = "";
        bool simple = _sys.SimpleWindow && _event;
        bool show = !choosing && !simple && _window.Visible && _face.Length > 0 && (_faceAlways || named && line!.Voices.Length > 0);
        var art = show ? Tex(_face) : null;
        _faceBox.Visible = art != null;
        if (art == null) return;
        Vector2 size = art.GetSize();
        float height = _face.Contains("S043_1AB2AA") ? 263 : 180;
        _faceBox.Position = new Vector2(-28, Height - height);
        _faceBox.Size = new Vector2(256, height);
        _faceArt.Texture = art;
        _faceArt.Size = size;
        _faceArt.Position = new Vector2(128 - size.X / 2, 0);
        var (multiply, add) = ShakadouStage.Tint(_scene!.Tone);
        _faceShader ??= new Shader { Code = "shader_type canvas_item;\nuniform vec4 multiply = vec4(1.0);\nuniform vec4 add = vec4(0.0);\nvoid fragment() { COLOR.rgb = COLOR.rgb * multiply.rgb + add.rgb; }\n" };
        if (_faceArt.Material is not ShaderMaterial material) _faceArt.Material = material = new ShaderMaterial { Shader = _faceShader };
        material.SetShaderParameter("multiply", multiply);
        material.SetShaderParameter("add", add);
    }

    private Texture2D? ShakadouIcon(int frame) => Tex($"sys/icon/{frame:00}");

    private void ShowShakadouCredits()
    {
        _creditsArt = Sprite(_art, "ev/EV_000_02_00", 0, 0);
        _creditsArt.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;
        _creditsArt.StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered;
        _creditsArt.Size = _stage.Size;
        _creditsShade = new ColorRect { Size = _stage.Size, Color = Colors.Transparent, MouseFilter = MouseFilterEnum.Ignore };
        _art.AddChild(_creditsShade);
        _creditsPair = Sprite(_art, "sys/ending/二人", Width, 344);
        _staff = Sprite(_art, "sys/ending/staff", 100, Height);
        _musicPath = "";
        _musicFade.Left = 0;
        _musicFade.Gain = 1;
        Play(_music, "bgm/VCL_01.ogg");
        PushCancel(EndCredits);
        _screenAccept = EndCredits;
        PlaceShakadouCredits();
    }

    private ColorRect? _creditsShade;
    private TextureRect? _creditsPair;

    private void PlaceShakadouCredits()
    {
        double t = _creditsTime;
        if (_creditsArt != null) _creditsArt.Modulate = new Color(1, 1, 1, (float)Math.Min(1, t / 2000));
        if (_creditsShade != null) _creditsShade.Color = new Color(0, 0, 0, (float)Math.Min(1, t / 120000));
        if (_staff != null) _staff.Position = new Vector2(100, (float)(Height - 3120 * Math.Min(1, t / 226000)));
        if (_creditsPair != null) _creditsPair.Position = new Vector2((float)(Width - 1060 * Math.Clamp((t - 120000) / 100000, 0, 1)), 344);
        if (t >= 230000) EndCredits();
    }

    private void EndShakadouCredits()
    {
        _creditsShade = null;
        _creditsPair = null;
        _scene!.Reset();
        _scene.Put(ShakadouStage.Bg, "bg/WHITE", true);
    }
}
