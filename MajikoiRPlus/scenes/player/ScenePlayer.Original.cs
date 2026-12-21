using System;
using System.Collections.Generic;
using Godot;
using Nexas.Runtime;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private readonly HashSet<int> _originalUnknown = new();

    private readonly int[] _originalRegisters = new int[256];

    private const int OriginalBackground = -2;

    private readonly List<NexasVm.State> _originalCalls = new();

    private static ScriptValue V(int value) => ScriptValue.Of(value);

    private static ScriptValue V(string value) => ScriptValue.Of(value);

    private static int UiAnim(int s) => !_originalGame ? (_a1Game ? A1Anim(s) : s) : s switch
    {
        10 => 5, 11 => 6, 12 => 7, 13 => 8, 28 => 18, 41 => 25,
        18 => 9, 19 => 10, 20 => 11, 21 => 12, 22 => 13, 23 => 14, 24 => 15, 25 => 15, 26 => 16, 27 => 17,
        46 => 32, 47 => 33, 48 => 34, 49 => 35, 50 => 36, 51 => 37, 52 => 38, 55 => 41, 56 => 42, 57 => 43,
        78 => 64, 79 => 65, 80 => 66, 81 => 67, 84 => 68, 85 => 69, 86 => 70, 87 => 71,
        88 => 72, 89 => 73, 90 => 74, 91 => 75, 92 => 76, 93 => 77, 94 => 78,
        96 => 80, 97 => 81, 98 => 82, 99 => 83, 100 => 84, 101 => 85,
        >= 58 and <= 67 => s - 14,
        >= 256 and <= 261 => s - 25,
        53 => 39,
        >= 253 and <= 255 => s - 25,
        128 => 30, 129 => 31,
        83 => -1,
        _ => s,
    };

    private static int UiRow(int s) => !_originalGame ? s : s switch
    {
        35 => 25, 36 => 26, 37 => 27, 38 => 28, 39 => 29, 85 => 65, 86 => 66, 87 => 67,
        >= 80 and <= 83 => s - 20,
        41 => 31, 42 => 32,
        44 => 34, 45 => 35,
        >= 69 and <= 74 => s - 20,
        _ => s,
    };

    private static int UiField(int s) => !_originalGame ? (_a1Game ? A1Field(s) : s) : s switch
    {
        342 => 163, 343 => 164,
        _ => s,
    };

    private Tween? _originalBackgroundTween;

    private bool _ogExiting;

    private bool StartOriginalExitSkit()
    {
        if (_vm == null || _game == null || OgConfig(118, 118) != 118 || _game.SystemTable?.Rows.Count is not > 0)
        {
            return false;
        }

        object[] system = _game.SystemTable.Rows[0];
        if (system.Length <= 70 || system[69] is not string { Length: > 0 } script || _game.LoadScript(script) == null)
        {
            return false;
        }

        int label = system[70] is int value ? value : 0;
        SaveSystemData();
        _ogExiting = true;
        CloseAllMenus();
        SetAutoMode(false);
        SetSkipMode(false);
        Callable.From(() =>
        {
            ResetScreen();
            ResetOriginalScreen();
            FadeOut(_bgm, 0);
            LoadScript(script, label);
        }).CallDeferred();
        return true;
    }

    private void ShowOriginalBackground(int row)
    {
        _originalBackgroundTween?.Kill();
        _originalBackgroundTween = null;
        LayerLoadImage(OriginalBackground, VisualPrefix + row, 0, 0, 0);
        _ogBackgroundRow = row;
        if (Layer(OriginalBackground) is Sprite2D background)
        {
            background.Scale = Vector2.One;
            background.Position = (background.Texture?.GetSize() ?? Vector2.Zero) / 2;
        }

        MarkVisualSeen(row);
    }

    private void StopOriginalChannels(int time)
    {
        foreach (var (id, player) in _se)
        {
            if (id >= 0 && id != 99)
            {
                FadeOut(player, time);
            }
        }
    }

    private void ResetOriginalScreen()
    {
        StopOriginalChannels(0);
        CancelOriginalEffect();
        if (_originalCover != null && IsInstanceValid(_originalCover))
        {
            EffectTween(_originalCover, "color:a", 0);
            _originalCover.Visible = false;
        }

        _originalBackgroundTween?.Kill();
        _originalBackgroundTween = null;
        _originalCalls.Clear();
        _ogAutosavePending = false;
        ResetOriginalSlotState();
        ResetOriginalButtons();
        ShowOriginalFace(-1);
    }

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

    private BuiltinResult WaitForLayerEffects(int layer, bool finish)
    {
        if (Og(layer) is not OgLayer one)
        {
            return BuiltinResult.Continue;
        }

        if (!finish)
        {
            return WaitOriginalLayers(layer, false);
        }

        FinishOriginalLayer(one);
        return BuiltinResult.Continue;
    }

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

    private const int OgAutosaveFirst = 99;
    private const int OgAutosaveCount = 20;
    private bool _ogAutosavePending;

    private void OriginalAutosave()
    {
        if (_vm == null || IsSystemScript(_vm.ScriptName))
        {
            return;
        }

        for (int slot = OgAutosaveFirst + OgAutosaveCount - 2; slot >= OgAutosaveFirst; slot--)
        {
            RotateOriginalSlotFile(slot);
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
            case 345:
                RememberOriginalLine(Int(a, 0), Int(a, 1), Str(a, 2), Str(a, 3));
                _ogColorChar = Int(a, 0);
                SetSpeakerName(Str(a, 2));
                ShowOriginalFace(Int(a, 1));
                return CallS(vm, Builtins.ShowMessage, new[] { a.Count > 0 ? a[0] : V(0), V(Int(a, 1) < 0 ? -1 : Int(a, 1)), V(""), V(Str(a, 3)) });
            case 343:
                return BuiltinResult.Continue;
            case 344:
                return CallS(vm, Builtins.CloseMessage, Array.Empty<ScriptValue>());

            case 288:
                return CallS(vm, Builtins.StandShow, a);
            case 290:
                StandHide(Int(a, 0), Int(a, 2));
                return BuiltinResult.Continue;
            case 316:
            case 320:
            case 322:
            case 324:
                return WaitOriginalStand(Int(a, 0));
            case 111:
            case 115:
            case 116:
            case 126:
                return WaitOriginalLayers(Int(a, 0), true);
            case 295:
                return CallS(vm, Builtins.StandMotion, a);
            case 289:
                return CallS(vm, Builtins.StandShow, new[] { V(Int(a, 0)), V(Int(a, 1)), V(0), V(Int(a, 6)) });
            case 291:
                return CallS(vm, Builtins.StandSwap, a);
            case 294:
                StandHide(Int(a, 0), 0);
                return BuiltinResult.Continue;
            case 305:
                return CallS(vm, Builtins.StandQuake, a);
            case 314:
                return CallS(vm, Builtins.StandFade, a);
            case 299:
            case 302:
                return CallS(vm, Builtins.StandRotate, a);
            case 245:
                return CallS(vm, Builtins.ScreenShake, a);
            case 241:
                return ScreenFadeMode(1, Int(a, 0), Int(a, 1), Int(a, 2));
            case 242:
                return ScreenFadeMode(2, Int(a, 0), Int(a, 1), Int(a, 2));
            case 257:
                return ScreenTurn(Int(a, 0), Int(a, 1), Int(a, 2), Int(a, 3));
            case 261:
                return ScreenPan(Int(a, 0), Int(a, 1), Int(a, 2), Int(a, 4));
            case 240:
                return WaitScreenEffects();
            case 248:
                return WaveEffect(ScreenWarp(), _warpScreen!, Int(a, 0), Int(a, 1), Int(a, 2), Int(a, 3), Int(a, 4));
            case 252:
                return GhostEffect(Int(a, 0), Int(a, 1), Int(a, 2), Int(a, 3), Int(a, 4), Int(a, 5));
            case 92:
            case 308:
            {
                Sprite2D? target = id == 92 ? Layer(Int(a, 0)) : Stand(Int(a, 0));
                return WaveEffect(SpriteWarp(target), target ?? (Node)this, Int(a, 1), Int(a, 2), Int(a, 4), Int(a, 3), Int(a, 6));
            }
            case 304:
                return Animate(Stand(Int(a, 0)), "rotation_degrees", (float)Int(a, 4), Int(a, 1), Int(a, 6));
            case 246:
                return OriginalWave(true, Int(a, 0), Int(a, 1), Int(a, 2), Int(a, 3), Int(a, 4) != 0);
            case 247:
                return OriginalWave(false, Int(a, 0), Int(a, 1), Int(a, 2), Int(a, 3), Int(a, 4) != 0);
            case 346:
            {
                // Fork: og_346 añade texto al mensaje abierto (tras un @k), sin nombre y con la cara de @hNOMBRE,
                // como en Steam ("Stand tall and fight fair!" y luego BEGIN!!! con la cara de Tesshin).
                int face = FaceFromHTag(Str(a, 0));
                RememberOriginalLine(-1, face, "", Str(a, 0));
                if (OgClassic)
                {
                    SetSpeakerName("");
                    _ogAppendNoName = true;
                }

                if (face >= 0)
                {
                    ShowOriginalFace(face);
                }

                return CallS(vm, Builtins.ShowMessage, new[] { V(0), V(face), V(""), V(Str(a, 0)) });
            }
            case 398:
                _ogBgmRow = -1;
                FadeOut(_bgm, 0);
                return BuiltinResult.Continue;
            case 52:
                return BuiltinResult.Return(0);

            case 174:
                ShowOriginalBackground(Int(a, 0));
                return BuiltinResult.Continue;
            case 175:
                ClearLayer(OriginalBackground);
                _ogBackgroundRow = -1;
                return BuiltinResult.Continue;

            case >= 186 and <= 239 when OriginalTransition(id) is { } colour:
                if (OriginalEffect(id) != null)
                {
                    return OriginalTransitionEffect(id, a, colour.A > 0 ? colour : null);
                }

                return colour.A > 0
                    ? CoverWithColour(colour, Int(a, 0), Int(a, a.Count - 1) == 0)
                    : Reveal(Int(a, 0), Int(a, a.Count - 1) == 0);

            case 15:
                _ogHardWait = Int(a, 0) > 0 && Int(a, 1) != 0;
                return WaitTime(Int(a, 0));

            case 384:
                PlayBgm(Int(a, 0));
                _ogBgmRow = Int(a, 0);
                return BuiltinResult.Continue;
            case 386:
                _ogBgmRow = -1;
                FadeOut(_bgm, Int(a, 0));
                return BuiltinResult.Continue;
            case 372:
                PlaySe(99, Str(a, 0), false);
                return BuiltinResult.Continue;
            case 373:
                PlaySe(Int(a, 0), Str(a, 1), Int(a, 5) == 0);
                return BuiltinResult.Continue;
            case 374:
                PlaySe(Int(a, 0), Str(a, 1), Int(a, 7) == 0);
                if (_se.TryGetValue(Int(a, 0), out AudioStreamPlayer? started))
                {
                    started.VolumeDb = OriginalVolumeDb(Int(a, 3));
                    if (EffectTween(started, "volume_db", Int(a, 2)) is { } fadeIn)
                    {
                        float target = started.VolumeDb;
                        started.VolumeDb = -60;
                        fadeIn.TweenProperty(started, "volume_db", target, Int(a, 2) / 100.0);
                    }
                }

                return BuiltinResult.Continue;
            case 376:
                if (_se.TryGetValue(Int(a, 0), out AudioStreamPlayer? faded))
                {
                    FadeVolume(faded, Int(a, 1), Int(a, 2));
                }

                return BuiltinResult.Continue;
            case 388:
                FadeVolume(_bgm, Int(a, 0), Int(a, 1));
                return BuiltinResult.Continue;
            case 375:
                if (Int(a, 0) < 0)
                {
                    StopOriginalChannels(Int(a, 1));
                }
                else if (_se.TryGetValue(Int(a, 0), out AudioStreamPlayer? se))
                {
                    FadeOut(se, Int(a, 1));
                }

                return BuiltinResult.Continue;

            case 379:
                if (Int(a, 0) >= 0 && _se.TryGetValue(Int(a, 0), out AudioStreamPlayer? cut))
                {
                    FadeOut(cut, 0);
                }

                return BuiltinResult.Continue;

            case 168:
                AddChoice(Int(a, 0), Str(a, 1));
                return BuiltinResult.Continue;
            case 169:
                // Las normales llevan og_169(0, 0, 0, 1): el 1 corresponde al de las normales de S/A, un lugar antes.
                // Con tiempo límite se espera el tiempo un lugar después (0 en su lugar y el tiempo en el quinto);
                // sin un script del original que lo use está deducido de S, por eso solo cuando el quinto es > 1.
                return ShowChoices(a.Count > 4 && Int(a, 3) == 0 && Int(a, 4) > 1 ? Int(a, 4) : 0);

            case 362:
                return CallS(vm, Builtins.JumpScript, a);
            case 364:
                AchievementScene(vm.ScriptName, Int(a, 0));
                return CallS(vm, Builtins.CallSystem, a);
            case 366:
                return CallS(vm, Builtins.CallLabelA, a);
            case >= 112 and <= 127:
                return WaitForLayerEffects(Int(a, 0), Int(a, 1) != 0);

            case 14:
                return CallS(vm, Builtins.PlayMovie, new[] { V(Str(a, 0)), V(Int(a, 1)), V(0), V(1) });

            case 44:
                _ogAutosavePending = true;
                return BuiltinResult.Continue;
            case 45:
                _ogAutosavePending = true;
                return BuiltinResult.Continue;

            case 86:
                return CallS(vm, Builtins.LayerRotate, new[] { V(Int(a, 0)), V(Int(a, 1) & 0xFFFF), V(Int(a, 2)), V(0), V(Int(a, 4)) });
            case 87:
                if (Layer(Int(a, 0)) is Sprite2D turning)
                {
                    turning.RotationDegrees = Int(a, 2);
                }

                return CallS(vm, Builtins.LayerRotate, new[] { V(Int(a, 0)), V(Int(a, 1) & 0xFFFF), V(Int(a, 3)), V(0), V(Int(a, 4)) });

            case 134:
                return BuiltinResult.Return(Og(Int(a, 0))?.X ?? 0);
            case 135:
                return BuiltinResult.Return(Og(Int(a, 0))?.Y ?? 0);
            case 140:
            case 141:
            {
                Vector2 size = Layer(Int(a, 0))?.Texture?.GetSize() ?? Vector2.Zero;
                return BuiltinResult.Return((int)(id == 140 ? size.X : size.Y));
            }
            case 142:
                return BuiltinResult.Return(_layerSprites.ContainsKey(Int(a, 0)) ? 1 : 0);

            case >= 267 and <= 284:
                return WaitScreenEffects();

            case 255:
                return CallS(vm, Builtins.CameraZoom, a);
            case 258:
                return CallS(vm, Builtins.CameraZoom, new[] { V(Int(a, 0)), V(100), V(100), V(400), V(300), V(Int(a, 1)) });

            case 363:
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

            case 365:
                return CallOriginalScript(vm, Str(a, 0), Int(a, 1), new List<ScriptValue>(a));

            case 367:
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

            case 68:
                OriginalImageLayer(Int(a, 0), Str(a, 1), Int(a, 2), Int(a, 3), Int(a, 4));
                return BuiltinResult.Continue;
            case 69:
                OriginalSpmLayer(Int(a, 0), Str(a, 1), Int(a, 2), Int(a, 3), Int(a, 4), Int(a, 5));
                return BuiltinResult.Continue;
            case 78:
                RemoveOriginalLayers(Int(a, 0), Int(a, 1) != 0);
                return BuiltinResult.Continue;
            case 100:
                return OriginalFade(Int(a, 0), Int(a, 1), Int(a, 2), Int(a, 3), Int(a, 4) != 0, Int(a, 5) != 0);
            case 101:
                return OriginalPulse(Int(a, 0), Int(a, 1), Int(a, 2), Int(a, 3), Int(a, 4) != 0);
            case 83:
                return OriginalScale(Int(a, 0), Int(a, 1), Int(a, 2), Int(a, 3), Int(a, 4) != 0, Int(a, 5) != 0);
            case 84:
                OriginalScale(Int(a, 0), 0, Int(a, 2), Int(a, 3), false, false);
                return OriginalScale(Int(a, 0), Int(a, 1), Int(a, 4), Int(a, 5), false, Int(a, 6) != 0);
            case 109:
                SetOriginalLayerMode(Int(a, 0), Int(a, 1));
                return BuiltinResult.Continue;
            case 129:
                _ogRotateCenter[Int(a, 0)] = new Vector2(Int(a, 1), Int(a, 2));
                return BuiltinResult.Continue;
            case 130:
                _ogScaleCenter[Int(a, 0)] = new Vector2(Int(a, 1), Int(a, 2));
                return BuiltinResult.Continue;
            case 79:
                return OriginalMove(Int(a, 0), Int(a, 1), Int(a, 2), Int(a, 3), Int(a, 4) != 0, Int(a, 5) != 0);

            case 132:
                SetOriginalAnimation(Int(a, 0), Int(a, 1), Int(a, 2));
                return BuiltinResult.Continue;
            case 85:
            case 88:
                return CallS(vm, Builtins.LayerRotate, a);
            case 176:
                return BackgroundZoom(Int(a, 0), Int(a, 1), Int(a, 2), Int(a, 3), Int(a, 4), Int(a, 5));
            case 177:
                return BackgroundZoom(Int(a, 0), Int(a, 2), Int(a, 1), Int(a, 3), Int(a, 4), Int(a, 5));
            case 178:
            case 179:
                return BuiltinResult.Continue;
            case 180:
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

            case 108:
                MakeOriginalButton(Int(a, 0), Int(a, 1) != 0, Int(a, 2) != 0, Int(a, 3) != 0, Int(a, 4) != 0);
                return BuiltinResult.Continue;
            case 171:
                return WaitOriginalButton(Int(a, 0), Int(a, 1), Int(a, 2) != 0, Int(a, 3), Int(a, 4) != 0);
            case 110:
                return WaitOriginalLayers(Int(a, 0), true);
            case 380:
                return WaitOriginalSound(Int(a, 0));

            case 19:
            case 20:
                _ogAutosaveAllowed = id == 19;
                return BuiltinResult.Continue;
            case 35:
                SetAutoMode(false);
                return BuiltinResult.Continue;
            case 36:
                SetSkipMode(false);
                return BuiltinResult.Continue;
            case 38:
                _ogInputOff = false;
                return BuiltinResult.Continue;
            case 39:
                _ogInputOff = true;
                _ogInputLabel = Int(a, 0);
                _ogInputLeft = Int(a, 1) != 0;
                return BuiltinResult.Continue;
            case 40:
            case 41:
                _ogSkipOff = id == 41;
                return BuiltinResult.Continue;

            case 12:
                return BuiltinResult.Return(Int(a, 0) > 0 ? (int)GD.RandRange(0, Int(a, 0) - 1) : 0);
            case 350:
                _originalRegisters[Int(a, 0) & 255] = Int(a, 1);
                return BuiltinResult.Continue;
            case 351:
                return BuiltinResult.Return(_originalRegisters[Int(a, 0) & 255]);
            case 352:
            case 354:
            case 356:
            case 358:
            case 360:
                SetScriptArray(1000 + id, Int(a, 0), Int(a, 1));
                return BuiltinResult.Continue;
            case 353:
            case 355:
            case 357:
            case 359:
            case 361:
                return BuiltinResult.Return(ScriptArray(1000 + id - 1, Int(a, 0)));

            case 382:
                PlayBgm(Int(a, 0));
                return BuiltinResult.Continue;

            case 3:
                OpenSaveLoad(false, () => vm.Resume(ScriptValue.Zero));
                return BuiltinResult.Wait;
            case 4:
                OpenConfig(() => vm.Resume(ScriptValue.Zero));
                return BuiltinResult.Wait;
            case 5:
                return CallS(vm, 21, new[] { V(1), V(0) });
            case 6:
                return CallS(vm, 21, new[] { V(2), V(0) });
            case 7:
                return CallS(vm, 21, new[] { V(4), V(0) });
            case 8:
                return CallS(vm, 21, new[] { V(8), V(0) });
            case 10:
                if (Int(a, 0) != 0 && !_ogExiting)
                {
                    Confirm(27, QuitGame);
                }
                else
                {
                    QuitGame();
                }

                return BuiltinResult.Continue;

            case 1:
            case 17:
            case 18:
            case 37:
            case 145:
            case 402:
            case 105:
            case 106:
            case 107:
            case 33:
            case 91:
            case 0:
                return BuiltinResult.Continue;
            case 30:
            {
                int character = Int(a, 1) >= 0 ? Int(a, 1) : 0;
                PlayVoice($"SystemVoice{character:00}{Int(a, 0) + 1:00}");
                return BuiltinResult.Continue;
            }

            case 46:
            {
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
        _padPicker = panel;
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

    private static float OriginalVolumeDb(int volume) =>
        volume <= 0 ? -60f : Mathf.LinearToDb(Math.Min(volume, 100) / 100f);

    private void FadeVolume(AudioStreamPlayer player, int time, int volume)
    {
        float target = OriginalVolumeDb(volume);
        if (EffectTween(player, "volume_db", time) is { } tween)
        {
            tween.TweenProperty(player, "volume_db", target, (time & 0xFFFF) / 100.0);
        }
        else
        {
            player.VolumeDb = target;
        }
    }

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
