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

    /// <summary>fn 350 / 351: Majikoi.exe's work registers (dword_6311BC), not saved.</summary>
    private readonly int[] _originalRegisters = new int[256];

    /// <summary>The background layer: below every numbered layer (LayerZ clamps it to 0).</summary>
    private const int OriginalBackground = -2;

    /// <summary>Script calls into other scripts (fn 365 / 367): where to come back to.</summary>
    private readonly List<NexasVm.State> _originalCalls = new();

    private static ScriptValue V(int value) => ScriptValue.Of(value);

    private static ScriptValue V(string value) => ScriptValue.Of(value);

    /// <summary>
    /// Majikoi S Interface.spm animation numbers used in the UI code, as the original's
    /// Interface.spm numbers them (same pictures, older list). Others pass through.
    /// </summary>
    private static int UiAnim(int s) => !_originalGame ? (_a1Game ? A1Anim(s) : s) : s switch
    {
        10 => 5, 11 => 6, 12 => 7, 13 => 8, 28 => 18, 41 => 25,
        18 => 9, 19 => 10, 20 => 11, 21 => 12, 22 => 13, 23 => 14, 24 => 15, 25 => 15, 26 => 16, 27 => 17,
        46 => 32, 47 => 33, 48 => 34, 49 => 35, 50 => 36, 51 => 37, 52 => 38, 55 => 41, 56 => 42, 57 => 43,
        78 => 64, 79 => 65, 80 => 66, 81 => 67, 84 => 68, 85 => 69, 86 => 70, 87 => 71,
        88 => 72, 89 => 73, 90 => 74, 91 => 75, 92 => 76, 93 => 77, 94 => 78,
        96 => 80, 97 => 81, 98 => 82, 99 => 83, 100 => 84, 101 => 85,
        >= 58 and <= 67 => s - 14, // quick-slot digits 0-9 (セーブ番号・通常 44-53)
        >= 256 and <= 261 => s - 25, // extras: CG / replay thumbnail + frame, music / event buttons (231-236)
        53 => 39,                  // sound bar
        >= 253 and <= 255 => s - 25, // slider knob, left / right arrows (228-230)
        128 => 30, 129 => 31,      // scroll arrows up / down
        83 => -1,                  // S's save-info frame: the original has none
        _ => s,
    };

    /// <summary>Majikoi S button.dat rows used in the UI code, as the original numbers them.</summary>
    private static int UiRow(int s) => !_originalGame ? s : s switch
    {
        35 => 25, 36 => 26, 37 => 27, 38 => 28, 39 => 29, 85 => 65, 86 => 66, 87 => 67,
        >= 80 and <= 83 => s - 20, // extra-mode bar: CG / music / replay / event (60-63)
        41 => 31, 42 => 32,        // auto mode bar: close, speed
        44 => 34, 45 => 35,        // skip mode bar: close, speed
        >= 70 and <= 74 => s - 20, // sound bar: previous / play / next / stop / back (50-54)
        _ => s,
    };

    /// <summary>Majikoi S System.dat fields used in the UI code, as the original numbers them.</summary>
    private static int UiField(int s) => !_originalGame ? (_a1Game ? A1Field(s) : s) : s switch
    {
        342 => 163, 343 => 164,
        _ => s,
    };

    private Tween? _originalBackgroundTween;

    /// <summary>What the original keeps outside the shared screen state: the colour cover,
    /// the background zoom, cross-script calls, the face picture.</summary>
    private void ResetOriginalScreen()
    {
        if (_originalCover != null && IsInstanceValid(_originalCover))
        {
            EffectTween(_originalCover, "color:a", 0);
            _originalCover.Visible = false;
        }

        _originalBackgroundTween?.Kill();
        _originalBackgroundTween = null;
        _originalCalls.Clear();
        _ogAutosavePending = false;
        ShowOriginalFace(-1);
    }

    /// <summary>
    /// Runs file at label as a call: 367 there comes back here. Arguments are the call's
    /// (file, label, then the label's parameters).
    /// </summary>
    private BuiltinResult CallOriginalScript(NexasVm vm, string file, int label, List<ScriptValue> arguments)
    {
        NexasVm.State back = vm.Capture();
        back.Ip += 1;
        _originalCalls.Add(back);
        Callable.From(() =>
        {
            LoadScript(file, label, keepScreen: true);
            _vm?.SetLabelArguments(label, arguments, 2);
        }).CallDeferred();
        return BuiltinResult.Wait;
    }

    /// <summary>112-127: wait until a layer's running effects end, or end them at once.</summary>
    private BuiltinResult WaitForLayerEffects(int layer, bool finish) =>
        Layer(layer) is Sprite2D sprite ? WaitForLayerEffectsOn(sprite, finish) : BuiltinResult.Continue;

    private BuiltinResult WaitForLayerEffectsOn(Node node, bool finish = false)
    {
        ulong id = node.GetInstanceId();
        bool waiting = false;
        foreach (var (key, tween) in new List<KeyValuePair<(ulong, string), Tween>>(_effectTweens))
        {
            if (key.Item1 != id || !tween.IsValid() || !tween.IsRunning())
            {
                continue;
            }

            if (finish || Skipping)
            {
                tween.CustomStep(1000);
            }
            else
            {
                _waitTweens.Add(tween);
                waiting = true;
            }
        }

        if (!waiting)
        {
            return BuiltinResult.Continue;
        }

        _waitingEffects = true;
        return BuiltinResult.Wait;
    }

    // --- Autosave (44 / 45) -----------------------------------------------------------------
    //
    // The original keeps nineteen autosaves, Save100 (newest) to Save118, and lists them
    // under AUTO in the save menu. Here they are slots 100-118.

    private const int OgAutosaveFirst = 100;
    private const int OgAutosaveCount = 19;
    private bool _ogAutosavePending;

    private void OriginalAutosave()
    {
        if (_vm == null || IsSystemScript(_vm.ScriptName))
        {
            return;
        }

        for (int slot = OgAutosaveFirst + OgAutosaveCount - 2; slot >= OgAutosaveFirst; slot--)
        {
            foreach (string extension in new[] { "json", "png" })
            {
                string from = ProjectSettings.GlobalizePath(SlotPath(slot, extension));
                string to = ProjectSettings.GlobalizePath(SlotPath(slot + 1, extension));
                if (FileAccess.FileExists(SlotPath(slot, extension)))
                {
                    DirAccess.RemoveAbsolute(to);
                    DirAccess.RenameAbsolute(from, to);
                }
            }
        }

        WriteSlot(OgAutosaveFirst, TakeThumbnail());
        Log("autosave completed.");
    }

    /// <summary>A pending autosave (45) is written once the next line is showing.</summary>
    private void RunPendingAutosave()
    {
        if (_ogAutosavePending && _waitingClick)
        {
            _ogAutosavePending = false;
            OriginalAutosave();
        }
    }
    private readonly Dictionary<int, Vector2> _ogScaleCenter = new();
    private readonly Dictionary<int, Vector2> _ogRotateCenter = new();

    /// <summary>
    /// The original's layer scale: about the layer's scale centre (130; the middle of the
    /// picture unless set), not its corner. Over time/100 s; wait holds the script.
    /// </summary>
    private BuiltinResult OriginalLayerScale(int layer, int time, int sx, int sy, int wait)
    {
        if (Layer(layer) is not Sprite2D sprite)
        {
            return BuiltinResult.Continue;
        }

        Vector2 size = sprite.Texture?.GetSize() ?? Vector2.Zero;
        Vector2 anchor = size / 2;
        if (_ogScaleCenter.TryGetValue(layer, out Vector2 set))
        {
            anchor = new Vector2(set.X == -999999 ? size.X / 2 : set.X, set.Y == -999999 ? size.Y / 2 : set.Y);
        }

        Vector2 corner = sprite.Position - size * sprite.Scale / 2;
        Vector2 point = corner + anchor * sprite.Scale;
        var scale = new Vector2(Math.Max(sx, 0), Math.Max(sy, 0)) / 100f;
        Vector2 position = point - anchor * scale + size * scale / 2;

        Tween? tween = EffectTween(sprite, "scale", time);
        if (tween == null)
        {
            sprite.Scale = scale;
            sprite.Position = position;
            return BuiltinResult.Continue;
        }

        tween.SetParallel();
        tween.TweenProperty(sprite, "scale", scale, time / 100.0);
        tween.TweenProperty(sprite, "position", position, time / 100.0);
        if (wait != 0)
        {
            _waitTweens.Add(tween);
            _waitingEffects = true;
            return BuiltinResult.Wait;
        }

        return BuiltinResult.Continue;
    }

    /// <summary>
    /// 176: zooms the background picture to x %, y % keeping the screen point (cx, cy) in
    /// place (-999999 = the middle). Over time/100 s; wait holds the script until done.
    /// </summary>
    private BuiltinResult BackgroundZoom(int time, int sx, int sy, int cx, int cy, int wait)
    {
        if (Layer(OriginalBackground) is not Sprite2D sprite)
        {
            return BuiltinResult.Continue;
        }

        Vector2 size = sprite.Texture?.GetSize() ?? Vector2.Zero;
        var center = new Vector2(cx == -999999 ? size.X / 2 : cx, cy == -999999 ? size.Y / 2 : cy);
        var scale = new Vector2(Math.Max(sx, 1), Math.Max(sy, 1)) / 100f;
        Vector2 position = center - center * scale + size * scale / 2;
        _originalBackgroundTween?.Kill();
        _originalBackgroundTween = null;
        if (time <= 0 || Skipping)
        {
            sprite.Scale = scale;
            sprite.Position = position;
            return BuiltinResult.Continue;
        }

        Tween tween = CreateTween().SetParallel();
        tween.TweenProperty(sprite, "scale", scale, time / 100.0);
        tween.TweenProperty(sprite, "position", position, time / 100.0);
        _originalBackgroundTween = tween;
        if (wait != 0)
        {
            _waitTweens.Add(tween);
            _waitingEffects = true;
            return BuiltinResult.Wait;
        }

        return BuiltinResult.Continue;
    }

    private BuiltinResult CallOriginal(NexasVm vm, int id, IReadOnlyList<ScriptValue> a)
    {
        Trace($"{vm.ScriptName}:{vm.InstructionPointer} og_{id}({string.Join(", ", a)})");
        switch (id)
        {
            // --- Messages ---------------------------------------------------------------------
            case 345: // (window, face stand, name, text): sub_445600 -> sub_43A500
                SetSpeakerName(Str(a, 2));
                ShowOriginalFace(Int(a, 1));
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
            case 289: // StandShow with more settings (slot, stand id, ?, ?, ?, ?, time, ...)
                return CallS(vm, Builtins.StandShow, new[] { V(Int(a, 0)), V(Int(a, 1)), V(0), V(Int(a, 6)) });
            case 291: // StandSwap (slot, slot, time, wait): sub_44B920
                return CallS(vm, Builtins.StandSwap, a);
            case 294: // stand off at once (slot, ?)
                StandHide(Int(a, 0), 0);
                return BuiltinResult.Continue;
            case 305: // StandQuake (slot, time, ...)
                return CallS(vm, Builtins.StandQuake, a);
            case 314: // StandFade (slot, time, curve, alpha %, ?, wait)
                return CallS(vm, Builtins.StandFade, a);
            case 299: // StandRotate (slot, time, degrees, ?, wait)
            case 302:
                return CallS(vm, Builtins.StandRotate, a);
            case 245: // ScreenShake (time, ?, power, ?, wait): sub_443F70
                return CallS(vm, Builtins.ScreenShake, a);
            case 346: // more text for the message on screen (text)
                return CallS(vm, Builtins.ShowMessage, new[] { V(0), V(-1), V(""), V(Str(a, 0)) });
            case 398: // music off (sub_47EF40)
                FadeOut(_bgm, 0);
                return BuiltinResult.Continue;
            case 52: // replay flags
                return BuiltinResult.Return(0);

            // --- Background (sub_4500D0 / 450310, then a transition applies it) -------------------
            case 174: // background = visual.dat row (row, ?, r, g, b): shown by the next transition
                // sub_4500D0 also puts the background zoom (176) and effect (178) back to normal.
                _originalBackgroundTween?.Kill();
                _originalBackgroundTween = null;
                LayerLoadImage(OriginalBackground, VisualPrefix + Int(a, 0), 0, 0, 0);
                if (Layer(OriginalBackground) is Sprite2D background)
                {
                    background.Scale = Vector2.One;
                    background.Position = (background.Texture?.GetSize() ?? Vector2.Zero) / 2;
                }

                MarkVisualSeen(Int(a, 0));
                return BuiltinResult.Continue;
            case 175: // background off
                ClearLayer(OriginalBackground);
                return BuiltinResult.Continue;

            // --- Transitions 186-239 (sub_431CE0 ... sub_4334E0): each either reveals what the
            // script has drawn since (a new background, pictures), or turns the screen to a solid
            // colour that stays until the next reveal. Time first; the last argument 0 = wait.
            case >= 186 and <= 239 when OriginalTransition(id) is { } colour:
                return colour.A > 0
                    ? CoverWithColour(colour, Int(a, 0), Int(a, a.Count - 1) == 0)
                    : Reveal(Int(a, 0), Int(a, a.Count - 1) == 0);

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
            case >= 112 and <= 127: // (layer, finish): wait for the layer's effect to end
                return WaitForLayerEffects(Int(a, 0), Int(a, 1) != 0); // (sub_449020 ... sub_4494A0)

            case 14: // movie (file, volume, ?): sub_44F440, the endings
                return CallS(vm, Builtins.PlayMovie, new[] { V(Str(a, 0)), V(Int(a, 1)), V(0), V(1) });

            case 44: // autosave: Save100-118 move down one, the new one is Save100 (sub_4540F0).
                     // Written once the next line is showing, so loading it lands on a line.
                _ogAutosavePending = true;
                return BuiltinResult.Continue;
            case 45: // autosave at the next message (dword_6324AC)
                _ogAutosavePending = true;
                return BuiltinResult.Continue;

            case 86: // LayerRotate (layer, time, degrees, animate, wait): sub_4477F0
                return CallS(vm, Builtins.LayerRotate, new[] { V(Int(a, 0)), V(Int(a, 3) != 0 ? Int(a, 1) & 0xFFFF : 0), V(Int(a, 2)), V(0), V(Int(a, 4)) });
            case 87: // LayerRotate from-to (layer, time, from, to, wait): sub_4478F0
                if (Layer(Int(a, 0)) is Sprite2D turning)
                {
                    turning.RotationDegrees = Int(a, 2);
                }

                return CallS(vm, Builtins.LayerRotate, new[] { V(Int(a, 0)), V(Int(a, 1) & 0xFFFF), V(Int(a, 3)), V(0), V(Int(a, 4)) });

            case 134: // layer x (layer): dword_57F1E0
            case 135: // layer y
                if (Layer(Int(a, 0)) is Sprite2D placed)
                {
                    Vector2 corner = placed.Position - (placed.Texture?.GetSize() ?? Vector2.Zero) * placed.Scale / 2;
                    return BuiltinResult.Return((int)Math.Round(id == 134 ? corner.X : corner.Y));
                }

                return BuiltinResult.Return(0);
            case 142: // layer in use (layer) -> 1 / 0
                return BuiltinResult.Return(_layerSprites.ContainsKey(Int(a, 0)) ? 1 : 0);

            case >= 267 and <= 284: // wait for a screen effect (kind = id - 266) to end
                return WaitForLayerEffectsOn(_layers);

            case 255: // screen zoom (time, x %, y %, cx, cy, wait): sub_4441A0
                return CallS(vm, Builtins.CameraZoom, a);
            case 258: // screen zoom back to normal (time, wait)
                return CallS(vm, Builtins.CameraZoom, new[] { V(Int(a, 0)), V(100), V(100), V(400), V(300), V(Int(a, 1)) });

            case 363: // event.dat row (row, 8 arguments): runs its script at its label, then comes back
            {
                object[]? row = _game?.Events != null && Int(a, 0) >= 0 && Int(a, 0) < _game.Events.Rows.Count ? _game.Events.Rows[Int(a, 0)] : null;
                if (row == null || row[4] is not string eventFile || row[5] is not int eventLabel)
                {
                    return BuiltinResult.Continue;
                }

                var eventArguments = new List<ScriptValue> { V(eventFile), V(eventLabel) };
                for (int i = 1; i < a.Count; i++)
                {
                    eventArguments.Add(a[i]);
                }

                return CallOriginalScript(vm, eventFile, eventLabel, eventArguments);
            }

            case 365: // call another script (file, label, 8 arguments); 367 comes back
                return CallOriginalScript(vm, Str(a, 0), Int(a, 1), new List<ScriptValue>(a));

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

            // --- Picture layers (452-byte records at unk_57F148) --------------------------------
            case 68: // LayerLoadImage (layer, file, x, y, mode, ?, r, g, b): sub_445A50
                LayerLoadImage(Int(a, 0), Str(a, 1), Int(a, 2), Int(a, 3), Int(a, 4));
                return BuiltinResult.Continue;
            case 69: // LayerLoadSpm (layer, file.spm, animation, x, y, mode): sub_445C20
                ShowSpmLayer(Int(a, 0), Str(a, 1), Int(a, 2), Int(a, 3), Int(a, 4), Int(a, 5));
                return BuiltinResult.Continue;
            case 78: // LayerClear (layer or -1, ?): sub_446D80. -1 clears the picture layers;
                     // the background (174) is a separate object in Majikoi.exe and stays.
                if (Int(a, 0) < 0)
                {
                    foreach (int layer in new List<int>(_layerSprites.Keys))
                    {
                        if (layer != OriginalBackground)
                        {
                            ClearLayer(layer);
                        }
                    }
                }
                else
                {
                    ClearLayer(Int(a, 0));
                }

                return BuiltinResult.Continue;
            case 100: // LayerFade (layer, time, curve, alpha %, ?, wait): sub_448940
                return CallS(vm, Builtins.LayerFade, a);
            case 83: // LayerScale (layer, mode<<16 | time, x %, y %, animate, wait): sub_447460
                return OriginalLayerScale(Int(a, 0), Int(a, 4) != 0 ? Int(a, 1) & 0xFFFF : 0, Int(a, 2), Int(a, 3), Int(a, 5));
            case 84: // LayerScale from-to (layer, time, x0 %, y0 %, x1 %, y1 %, wait): sub_447580
                OriginalLayerScale(Int(a, 0), 0, Int(a, 2), Int(a, 3), 0);
                return OriginalLayerScale(Int(a, 0), Int(a, 1) & 0xFFFF, Int(a, 4), Int(a, 5), Int(a, 6));
            case 129: // rotation centre (layer, x, y): sub_4499B0
                _ogRotateCenter[Int(a, 0)] = new Vector2(Int(a, 1), Int(a, 2));
                return BuiltinResult.Continue;
            case 130: // scale centre (layer, x, y; -999999 = middle): sub_4499F0
                _ogScaleCenter[Int(a, 0)] = new Vector2(Int(a, 1), Int(a, 2));
                return BuiltinResult.Continue;
            case 79: // LayerMove (layer, time, x, y, ?, wait)
                return CallS(vm, Builtins.LayerMove, a);

            case 132: // spm layer: show another animation (layer, animation, ?)
                if (_originalSpmLayers.TryGetValue(Int(a, 0), out var spmLayer))
                {
                    ShowSpmLayer(Int(a, 0), spmLayer.File, Int(a, 1), spmLayer.X, spmLayer.Y, spmLayer.Mode);
                }

                return BuiltinResult.Continue;
            case 85: // LayerRotate (layer, time, degrees, ?, wait)
            case 88:
                return CallS(vm, Builtins.LayerRotate, a);
            case 176: // background zoom (time, x %, y %, cx, cy, wait): sub_450340 scales the
                      // background picture only (not the whole screen); the next 174 resets it.
                return BackgroundZoom(Int(a, 0), Int(a, 1), Int(a, 2), Int(a, 3), Int(a, 4), Int(a, 5));
            case 177: // background zoom, other argument order (time, y %, x %, cx, cy, wait)
                return BackgroundZoom(Int(a, 0), Int(a, 2), Int(a, 1), Int(a, 3), Int(a, 4), Int(a, 5));
            case 178: // background effect (strength %, ?, wait): sub_450510; not drawn yet
            case 179:
                return BuiltinResult.Continue;
            case 180: // waits for the background effect of kind N (180 + N) to finish
            case 181:
            case 182:
            case 183:
            case 184:
                if (_originalBackgroundTween != null && _originalBackgroundTween.IsValid() && _originalBackgroundTween.IsRunning() && !Skipping)
                {
                    _waitTweens.Add(_originalBackgroundTween);
                    _waitingEffects = true;
                    return BuiltinResult.Wait;
                }

                return BuiltinResult.Continue;

            // --- Buttons: layers marked clickable, then a wait that returns the clicked layer ----
            case 108: // (layer, ?, clickable, ?, ?): sub_448E10 sets the layer's button flag
                return CallS(vm, Builtins.MakeButton, new[] { V(Int(a, 0)), V(0), V(Int(a, 2)) });
            case 171: // CSelectButtonManager: waits for a click on a button layer, returns its number
                return CallS(vm, Builtins.WaitButton, Array.Empty<ScriptValue>());
            case 110: // wait for a layer's animation (layer, nowait): pictures here are still
                return BuiltinResult.Continue;

            // --- Values ---------------------------------------------------------------------
            case 12: // Random (n)
                return BuiltinResult.Return(Int(a, 0) > 0 ? (int)GD.RandRange(0, Int(a, 0) - 1) : 0);
            case 350: // work register = value (dword_6311BC)
                _originalRegisters[Int(a, 0) & 255] = Int(a, 1);
                return BuiltinResult.Continue;
            case 351: // work register
                return BuiltinResult.Return(_originalRegisters[Int(a, 0) & 255]);
            case 352: // persistent flag = value (dword_64B45C, saved)
            case 354:
            case 356:
            case 358:
            case 360:
                SetScriptArray(1000 + id, Int(a, 0), Int(a, 1));
                return BuiltinResult.Continue;
            case 353: // persistent flag
            case 355:
            case 357:
            case 359:
            case 361:
                return BuiltinResult.Return(ScriptArray(1000 + id - 1, Int(a, 0)));

            // --- Music --------------------------------------------------------------------------
            case 382: // BgmPlay (bgm.dat row, volume, ?, ?, ?): sub_442320, also marks it heard
                PlayBgm(Int(a, 0));
                return BuiltinResult.Continue;

            // --- Menus from the title (sub_44EC00 / 44EE70 / 44EEB0 / 44EF90 / 44F070 / 44F1A0) ---
            case 3: // load menu
                OpenSaveLoad(false, () => vm.Resume(ScriptValue.Zero));
                return BuiltinResult.Wait;
            case 4: // config
                OpenConfig(() => vm.Resume(ScriptValue.Zero));
                return BuiltinResult.Wait;
            case 5: // extra modes: 0x1000 CG, 0x2000 music, 0x4000 replay, 0x8000 event
                return CallS(vm, 21, new[] { V(1), V(0) });
            case 6:
                return CallS(vm, 21, new[] { V(2), V(0) });
            case 7:
                return CallS(vm, 21, new[] { V(4), V(0) });
            case 8:
                return CallS(vm, 21, new[] { V(8), V(0) });
            case 10: // quit (1 = ask first)
                if (Int(a, 0) != 0)
                {
                    Confirm(27, QuitGame);
                }
                else
                {
                    QuitGame();
                }

                return BuiltinResult.Continue;

            // --- Quietly ignored: bookkeeping with no visible effect -----------------------------
            case 1:   // reset message / backlog state
            case 17:  // sound system calls
            case 18:
            case 19:  // flags for the next scene
            case 20:
            case 37:
            case 145:
            case 240:
            case 379: // text layers off
            case 402:
            case 35:  // menu-state flags
            case 36:
            case 38:
            case 39:
            case 109: // layer draw mode
            case 105:
            case 106:
            case 107:
            case 111: // wait for layer animations (pictures here are still)
            case 33:  // timed-choice caption
            case 91:
            case 380:
            case 0:   // load System.dat
                return BuiltinResult.Continue;
            case 30: // system voice (situation, character): SystemVoice<character><situation+1>.ogg,
            {        // character -1 = the one chosen in config (sub_4095D0)
                int character = Int(a, 1) >= 0 ? Int(a, 1) : 0;
                PlayVoice($"SystemVoice{character:00}{Int(a, 0) + 1:00}");
                return BuiltinResult.Continue;
            }

            case 46: // date and time into work registers (year, month, day, hour, minute, second
            {        // register numbers; -1 = skip): sub_44F700, used for the greeting voice
                DateTime now = DateTime.Now;
                int[] values = { now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second };
                for (int i = 0; i < 6 && i < a.Count; i++)
                {
                    if (Int(a, i) >= 0)
                    {
                        _originalRegisters[Int(a, i) & 255] = values[i];
                    }
                }

                return BuiltinResult.Continue;
            }
        }

        if (_originalUnknown.Add(id))
        {
            Log($"## original built-in {id} not handled yet ({string.Join(", ", a)})");
        }

        return BuiltinResult.Continue;
    }

    // --- Choosing the game, and a chapter list for the original (until its title works) ---------

    private void ShowGamePicker(List<(string Name, string Directory)> games)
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
        // Buttons 240 wide, 20 apart, up to three to a row, each row centred.
        for (int i = 0; i < games.Count; i++)
        {
            int row = i / 3;
            int inRow = Math.Min(3, games.Count - row * 3);
            float left = (800 - (inRow * 240 + (inRow - 1) * 20)) / 2f;
            string directory = games[i].Directory;
            PickerButton(picker, games[i].Name, new Vector2(left + i % 3 * 260, 250 + row * 100), () =>
            {
                picker.QueueFree();
                BeginGame(directory);
            });
        }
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

    // --- Original transitions and spm layers ---------------------------------------------------

    /// <summary>
    /// Clear for a reveal, black or white for a fade to colour (from Majikoi.exe: the to-colour
    /// handlers set byte_6311B8 = 1 and dword_632160 to the colour). Null for other ids.
    /// </summary>
    private static Color? OriginalTransition(int id) => id switch
    {
        187 or 194 or 201 or 208 or 215 or 225 or 227 or 232 or 234 or 236 => Colors.Black,
        189 or 191 or 196 or 198 or 203 or 205 or 210 or 212 or 217 or 219 or 222 or 229 or 238 => Colors.White,
        >= 186 and <= 239 => Colors.Transparent,
        _ => null,
    };

    private ColorRect? _originalCover;

    private BuiltinResult CoverWithColour(Color colour, int time, bool wait)
    {
        if (_originalCover == null || !IsInstanceValid(_originalCover))
        {
            // Under the message window (z 0): text still shows over a black or white screen.
            _originalCover = new ColorRect { Size = Screen, ZIndex = -1, MouseFilter = MouseFilterEnum.Ignore };
            _stage.AddChild(_originalCover);
        }

        _originalCover.Color = colour with { A = _originalCover.Visible ? _originalCover.Color.A : 0 };
        _originalCover.Visible = true;
        return Animate(_originalCover, "color:a", 1f, time, wait ? 1 : 0);
    }

    private BuiltinResult Reveal(int time, bool wait)
    {
        BuiltinResult result = Transition(time, wait);
        if (_originalCover != null && IsInstanceValid(_originalCover))
        {
            EffectTween(_originalCover, "color:a", 0);
            _originalCover.Visible = false;
            _originalCover.Color = _originalCover.Color with { A = 0 };
        }

        return result;
    }

    private readonly Dictionary<int, (string File, int X, int Y, int Mode)> _originalSpmLayers = new();

    private void ShowSpmLayer(int layer, string file, int animation, int x, int y, int mode)
    {
        Sprite2D? old = Layer(layer);
        float alpha = old?.Modulate.A ?? 1f;
        bool keep = old != null && _originalSpmLayers.ContainsKey(layer);
        LayerLoadImage(layer, $"{SpmPrefix}{file}:{animation}", x, y, mode);
        _originalSpmLayers[layer] = (file, x, y, mode);
        if (keep && Layer(layer) is Sprite2D sprite)
        {
            sprite.Modulate = sprite.Modulate with { A = alpha };
        }
    }
}
