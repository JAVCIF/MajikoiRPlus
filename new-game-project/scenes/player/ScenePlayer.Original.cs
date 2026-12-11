using System;
using System.Collections.Generic;
using Godot;
using Nexas.Runtime;

namespace MajiRemake.Player;

// The original Majikoi! Love Me Seriously (Majikoi.exe, MangaGamer English release).
// Same engine family as Majikoi S, older build: the scripts use their own built-in numbers.
// Each one is identified from Majikoi.exe's dispatcher (sub_43D620, jump table 0x440CF0) and
// translated here to the Majikoi S built-in that does the same thing, so everything S already
// does (messages, characters, pictures, menus, saves) is reused unchanged.
// Unidentified ones are logged once and skipped.
public partial class ScenePlayer
{
    private readonly HashSet<int> _originalUnknown = new();

    /// <summary>The background layer: below every numbered layer (LayerZ clamps it to 0).</summary>
    private const int OriginalBackground = -2;

    /// <summary>Script calls into other scripts (fn 365 / 367): where to come back to.</summary>
    private readonly List<NexasVm.State> _originalCalls = new();

    private static ScriptValue V(int value) => ScriptValue.Of(value);

    private static ScriptValue V(string value) => ScriptValue.Of(value);

    private BuiltinResult CallOriginal(NexasVm vm, int id, IReadOnlyList<ScriptValue> a)
    {
        Trace($"{vm.ScriptName}:{vm.InstructionPointer} og_{id}({string.Join(", ", a)})");
        switch (id)
        {
            // --- Messages ---------------------------------------------------------------------
            case 345: // (window, face stand, name, text): sub_445600
                SetSpeakerName(Str(a, 2));
                return CallS(vm, Builtins.ShowMessage, new[] { a.Count > 0 ? a[0] : V(0), V(Int(a, 1) < 0 ? -1 : Int(a, 1)), V(""), V(Str(a, 3)) });
            case 343: // message window open (0, 0)
                return BuiltinResult.Continue;
            case 344: // message window close (0)
                return CallS(vm, Builtins.CloseMessage, Array.Empty<ScriptValue>());

            // --- Characters (stand pictures; 228-byte slot records at dword_6286A8) ----------------
            case 288: // StandShow (slot, stand id, transition, time, ?, ?, r, g, b): sub_44B1E0
                return CallS(vm, Builtins.StandShow, a);
            case 290: // StandHide (slot, ?, time, wait): sub_44B610
                StandHide(Int(a, 0), Int(a, 2));
                return BuiltinResult.Continue;
            case 316: // StandsClear (slot or -1, ?)
                StandHide(Int(a, 0), 0);
                return BuiltinResult.Continue;
            case 295: // StandMotion (slot, mode<<16 | time, dx, dy, ?, wait)
                return CallS(vm, Builtins.StandMotion, a);

            // --- Background (sub_4500D0 / 450310, then a transition applies it) -------------------
            case 174: // background = visual.dat row (row, ?, r, g, b): shown by the next transition
                LayerLoadImage(OriginalBackground, VisualPrefix + Int(a, 0), 0, 0, 0);
                MarkVisualSeen(Int(a, 0));
                return BuiltinResult.Continue;
            case 175: // background off
                ClearLayer(OriginalBackground);
                return BuiltinResult.Continue;
            // The second argument 0 means "wait for it" (the exe sets its effect-wait state).
            case 186: // transition: cross-fade (time, nowait) sub_431CE0
            case 192:
                return Transition(Int(a, 0), Int(a, 1) == 0);
            case 188: // transition through black (time, nowait) sub_431E40
                return Transition(Int(a, 0), Int(a, 1) == 0, Colors.Black);
            case 189: // transition through white (time, nowait) sub_431EF0 (colour 0xFFFFFF)
                return Transition(Int(a, 0), Int(a, 1) == 0, Colors.White);

            // --- Waiting ------------------------------------------------------------------------
            case 15: // Wait (time, ?)
                return WaitTime(Int(a, 0));

            // --- Sound --------------------------------------------------------------------------
            case 384: // BgmPlay (bgm.dat row, fade, volume, ...)
                PlayBgm(Int(a, 0));
                return BuiltinResult.Continue;
            case 386: // BgmFadeOut (time, wait)
                FadeOut(_bgm, Int(a, 0));
                return BuiltinResult.Continue;
            case 372: // SePlay (name, volume, ?, ?, ?)
                PlaySe(99, Str(a, 0), false);
                return BuiltinResult.Continue;
            case 373: // SePlay on a channel (channel, name, volume, ?, ?, loop)
                PlaySe(Int(a, 0), Str(a, 1), Int(a, 5) != 0);
                return BuiltinResult.Continue;
            case 375: // SeStop (channel, time, ?)
                if (_se.TryGetValue(Int(a, 0), out AudioStreamPlayer? se))
                {
                    FadeOut(se, Int(a, 1));
                }

                return BuiltinResult.Continue;

            // --- Choices ------------------------------------------------------------------------
            case 168: // ChoiceAdd (index, text, ?)
                AddChoice(Int(a, 0), Str(a, 1));
                return BuiltinResult.Continue;
            case 169: // ChoiceShow (...)
                return ShowChoices();

            // --- Script flow (sub_44A390 / 44A520 / 44A590 / 44A690 / 44A770) --------------------
            case 362: // JumpScript (file, label, 8 label arguments)
                return CallS(vm, Builtins.JumpScript, a);
            case 364: // goto label (label, 8 arguments)
                return CallS(vm, Builtins.CallSystem, a);
            case 366: // gosub label (label, 8 arguments); 367 comes back
                return CallS(vm, Builtins.CallLabelA, a);
            case 365: // call another script (file, label, 8 arguments); 367 comes back
            {
                NexasVm.State back = vm.Capture();
                back.Ip += 1;
                _originalCalls.Add(back);
                string file = Str(a, 0);
                int label = Int(a, 1);
                var arguments = new List<ScriptValue>(a);
                Callable.From(() =>
                {
                    LoadScript(file, label, keepScreen: true);
                    _vm?.SetLabelArguments(label, arguments, 2);
                }).CallDeferred();
                return BuiltinResult.Wait;
            }

            case 367: // return from 366 (same script) or 365 (another script): one stack in the exe
                if (vm.ReturnFromLabel())
                {
                    return BuiltinResult.Continue;
                }

                if (_originalCalls.Count > 0)
                {
                    NexasVm.State back = _originalCalls[^1];
                    _originalCalls.RemoveAt(_originalCalls.Count - 1);
                    Callable.From(() =>
                    {
                        LoadScript(back.Script, -1, keepScreen: true);
                        _vm?.Restore(back);
                        _vm?.Resume(ScriptValue.Zero);
                    }).CallDeferred();
                    return BuiltinResult.Wait;
                }

                Log("og_367: return with nothing to return to");
                return BuiltinResult.Continue;

            // --- Quietly ignored: bookkeeping with no visible effect -----------------------------
            case 0:   // load System.dat
            case 46:  // current date and time into variables
            case 350: // set a system table entry
                return BuiltinResult.Continue;
        }

        if (_originalUnknown.Add(id))
        {
            Log($"## original built-in {id} not handled yet ({string.Join(", ", a)})");
        }

        return BuiltinResult.Continue;
    }

    // --- Choosing the game, and a chapter list for the original (until its title works) ---------

    private void ShowGamePicker(string sDirectory, string originalDirectory)
    {
        var picker = new Control { Size = Screen, MouseFilter = MouseFilterEnum.Stop, ZIndex = 4000 };
        _stage.AddChild(picker);
        picker.AddChild(new ColorRect { Size = Screen, Color = new Color(0.03f, 0.06f, 0.14f), MouseFilter = MouseFilterEnum.Ignore });
        var title = new Label
        {
            Text = "Which game?",
            HorizontalAlignment = HorizontalAlignment.Center,
            Position = new Vector2(0, 170),
            Size = new Vector2(800, 50),
            MouseFilter = MouseFilterEnum.Ignore,
        };
        title.AddThemeFontOverride("font", _font);
        title.AddThemeFontSizeOverride("font_size", 26);
        picker.AddChild(title);
        PickerButton(picker, "Majikoi! S", new Vector2(130, 270), () =>
        {
            picker.QueueFree();
            BeginGame(sDirectory);
        });
        PickerButton(picker, "Majikoi!", new Vector2(430, 270), () =>
        {
            picker.QueueFree();
            BeginGame(originalDirectory);
        });
    }

    /// <summary>
    /// Temporary, for testing the original while its title menu is being translated: every
    /// script in its Script.pac (the ACT_* routes start at the top), plus the real title.
    /// </summary>
    private void ShowOriginalLauncher()
    {
        var names = new List<string>();
        if (_game != null && _game.Files.TryGetArchive("Script", out Nexas.Pac.PacArchive archive))
        {
            foreach (Nexas.Pac.PacEntry entry in archive.Entries)
            {
                names.Add(entry.Name);
            }
        }

        names.Sort(StringComparer.OrdinalIgnoreCase);
        var panel = new Control { Size = Screen, MouseFilter = MouseFilterEnum.Stop, ZIndex = 4000 };
        _stage.AddChild(panel);
        panel.AddChild(new ColorRect { Size = Screen, Color = new Color(0.03f, 0.06f, 0.14f), MouseFilter = MouseFilterEnum.Ignore });
        var heading = new Label { Text = "Majikoi! (original) — test launcher: title menu not translated yet", Position = new Vector2(20, 12), MouseFilter = MouseFilterEnum.Ignore };
        heading.AddThemeFontOverride("font", _font);
        heading.AddThemeFontSizeOverride("font_size", 16);
        panel.AddChild(heading);

        var scroll = new ScrollContainer { Position = new Vector2(20, 44), Size = new Vector2(760, 540) };
        panel.AddChild(scroll);
        var list = new VBoxContainer { CustomMinimumSize = new Vector2(740, 0) };
        scroll.AddChild(list);
        void Add(string text, Action run)
        {
            var button = new Button { Text = text, Alignment = HorizontalAlignment.Left, FocusMode = FocusModeEnum.None };
            button.AddThemeFontOverride("font", _font);
            button.AddThemeFontSizeOverride("font_size", 15);
            button.Pressed += () =>
            {
                panel.QueueFree();
                run();
            };
            list.AddChild(button);
        }

        Add("Title screen (System.bin — experimental)", () => LoadScript(BootScript, 0));
        foreach (string name in names)
        {
            if (name.StartsWith("act_", StringComparison.OrdinalIgnoreCase))
            {
                string file = name;
                Add(file, () => LoadScript(file));
            }
        }
    }
}
