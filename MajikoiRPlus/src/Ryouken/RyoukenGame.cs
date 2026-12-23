using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace MajikoiRPlus.Ryouken;

public partial class RyoukenPlayer
{
    private sealed record ReplayInfo(char Kind, int Index, Action Done);
    private ReplayInfo? _replay;

    private TextureRect _window = null!;
    private Label _name = null!, _text = null!;
    private Control _bar = null!, _choiceLayer = null!;
    private TextureRect _clickIcon = null!, _readIcon = null!;
    private readonly TextureRect[] _modeIcons = new TextureRect[3];
    private readonly TextureButton[] _barButtons = new TextureButton[13];
    private readonly List<RouteState> _history = new();

    private bool _auto, _skip, _jump, _hidden, _typing, _lineRead;
    private double _charTimer, _waitTimer, _iconTimer;
    private int _iconFrame;
    private float _barOffset;
    private Image? _shot;

    private static readonly int[] BarX = { 450, 474, 498, 533, 568, 603, 638, 673, 726, 779, 832, 885, 940 };
    private static readonly int[] ShakadouBarX = { 0, 525, 549, 573, 597, 621, 645, 669, 721, 773, 825, 877, 929 };
    private static readonly string[] BarArt = { "lock", "voice", "back", "log", "auto", "skip", "next", "qsave", "qload", "save", "load", "config", "close" };

    private void BuildGameUi()
    {
        if (_shakadou) BuildShakadouWindow();
        else _window = Sprite(_ui, "sys/window/window2", 0, 405);
        _name = Text(_ui, "", 200, Px(402, 404), Px(24, 19), Colors.White, Colors.Black);
        _text = Text(_ui, "", 180, Px(430, 429), Px(24, 19), Colors.White, Colors.Black);
        _text.Size = new Vector2(Px(720, 693), 100);
        _text.AutowrapMode = _english ? TextServer.AutowrapMode.WordSmart : TextServer.AutowrapMode.Arbitrary;
        _text.AddThemeConstantOverride("line_spacing", Px(4, 2));
        if (_shakadou)
        {
            _name.HorizontalAlignment = HorizontalAlignment.Center;
            _text.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            PlaceText();
        }
        _text.VisibleCharactersBehavior = TextServer.VisibleCharactersBehavior.CharsAfterShaping;
        for (int i = 0; i < 3; i++)
        {
            _modeIcons[i] = Sprite(_ui, $"sys/window/mode{i + 1}", _shakadou ? 870 : 908, _shakadou ? 448 : 470);
            _modeIcons[i].Visible = false;
        }
        _readIcon = Sprite(_ui, "sys/window/already", _shakadou ? 870 : 908, _shakadou ? 424 : 494);
        _readIcon.Visible = false;
        if (!Desktop)
        {
            foreach (var icon in _modeIcons.Append(_readIcon))
            {
                if (icon.Size.X > 52) icon.Scale = Vector2.One * (52 / icon.Size.X);
            }
        }
        _clickIcon = Sprite(_ui, _shakadou ? "sys/icon/00" : "sys/window/icon", _shakadou ? 889 : 883, _shakadou ? 509 : 491);
        _clickIcon.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;
        _clickIcon.Texture = IconFrame(0);
        _clickIcon.Size = new Vector2(22, 22);
        _clickIcon.Visible = false;

        _bar = new Control { Size = _stage.Size, MouseFilter = MouseFilterEnum.Ignore };
        _ui.AddChild(_bar);
        if (!_shakadou) Sprite(_bar, "sys/window/bar", 468, 513);
        Action[] actions =
        {
            ToggleLock, ReplayVoice, BackToChoice, ShowBacklog, ToggleAuto, ToggleSkip, JumpToChoice,
            QuickSave, QuickLoad, () => OpenSaves(true), () => OpenSaves(false), OpenConfig, HideWindow,
        };
        for (int i = 0; i < BarArt.Length; i++)
        {
            string art = i == 0 ? "lock" + (_sys.MenuLocked ? 1 : 0) : BarArt[i];
            _barButtons[i] = Button(_bar, "sys/window/" + art, (_shakadou ? ShakadouBarX : BarX)[i], _shakadou ? 393 : i == 12 ? 522 : 518, actions[i]);
            if (_shakadou && i == 0) _barButtons[i].Visible = false;
            _barButtons[i].FocusMode = FocusModeEnum.None;
        }
        if (_touch != null)
        {
            _bar.Visible = false;
            BuildTouchBar(actions);
        }
        _choiceLayer = new Control { Size = _stage.Size, MouseFilter = MouseFilterEnum.Ignore };
        _ui.AddChild(_choiceLayer);
        _window.MouseFilter = MouseFilterEnum.Stop;
        _window.GuiInput += e =>
        {
            if (e is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true } && _cancel.Count == 0 && GameInput(e))
                _window.AcceptEvent();
        };
    }

    private void PlaceText()
    {
        _name.Position = _shakadou ? new Vector2(212, 390) : new Vector2(200, Px(402, 404));
        _text.Position = _shakadou ? new Vector2(200, 431) : new Vector2(180, Px(430, 429));
        _text.Size = _shakadou ? new Vector2(655, 108) : new Vector2(Px(720, 693), 100);
        if (_shakadou) _name.Size = new Vector2(220, 28);
    }

    private Texture2D? IconFrame(int frame)
    {
        if (_shakadou) return ShakadouIcon(frame);
        var sheet = Tex("sys/window/icon");
        if (sheet == null) return null;
        Vector2 cell = sheet.GetSize() / new Vector2(3, 5);
        return new AtlasTexture { Atlas = sheet, Region = new Rect2(new Vector2(frame % 3, frame / 3) * cell, cell) };
    }

    private void ApplyWindowStyle()
    {
        if (_window == null) return;
        if (!_shakadou)
        {
            bool simple = _sys.SimpleWindow && _route?.State.Layers.GetValueOrDefault(0)?.Path.StartsWith("ev/") == true;
            _window.Texture = Tex(simple ? "sys/window/window3" : "sys/window/window2");
            _window.SelfModulate = new Color(1, 1, 1, _sys.WindowAlpha / 100f);
        }
        foreach (var label in new[] { _name, _text })
        {
            label.AddThemeConstantOverride("outline_size", _sys.FontOutline ? 5 : 0);
            label.AddThemeConstantOverride("shadow_offset_x", 2);
            label.AddThemeConstantOverride("shadow_offset_y", 2);
            label.AddThemeColorOverride("font_shadow_color", _sys.FontShadow ? new Color(0, 0, 0, 0.6f) : Colors.Transparent);
            label.AddThemeColorOverride("font_outline_color", new Color("#101324"));
            label.AddThemeColorOverride("font_color", _sys.FontGradation ? new Color("#f4f8ff") : Colors.White);
            Font font = _sys.FontBold ? new FontVariation { BaseFont = _font, VariationEmbolden = 0.6f } : _font;
            label.AddThemeFontOverride("font", font);
        }
        if (_shakadou) StyleShakadouWindow();
    }

    private void EnterGame(bool fresh)
    {
        _mode = Mode.Game;
        _cancel.Clear();
        _scroll = null;
        _screenAccept = null;
        _logoSkip = null;
        ClosePlayer();
        Clear(_screen);
        Clear(_top);
        _auto = _skip = _jump = _hidden = false;
        _ui.Visible = true;
        bool replay = _replay != null;
        foreach (int i in new[] { 7, 8, 9, 10 }) Dim(_barButtons[i], replay);
        _musicPath = "\0";
        if (_shakadou) RestoreScene(fresh ? null : _route.State.Scene);
        if (fresh)
        {
            Music("");
            Step();
        }
        else Render(false);
        UpdateModeIcons();
    }

    private void StopScene()
    {
        foreach (var v in _voices) v.Stop();
        foreach (var e in _effects) e.Stop();
        if (_shakadou) StopShakadouSounds();
        Clear(_choiceLayer);
    }

    private void Step(int choice = -1)
    {
        if (_shakadou && !_resume) (_face, _lineSize) = ("", 0);
        _resume = false;
        _wait = 0;
        if (choice >= 0 && _route.State.Choices.Count > 0) _history.Add(With(_route.State.Snapshot()));
        Stop stop;
        try { stop = _route.Next(choice); Callable.From(() => Prefetch(_route.Lookahead(60))).CallDeferred(); }
        catch (Exception e)
        {
            Failure(e);
            return;
        }
        switch (stop)
        {
            case Stop.Wait: break;
            case Stop.Text:
                Render(true);
                break;
            case Stop.Choice:
                if (_skip && _sys.SkipStopAtChoice) SetSkip(false);
                if (_jump) SetSkip(false);
                if (_auto && _sys.AutoStopAtChoice) SetAuto(false);
                if (_replay == null) AutoSave();
                Render(false);
                break;
            case Stop.Credits:
                Achieve(_shakadou ? "mjsk_001" : "mjrr_001");
                ShowCredits();
                break;
            default:
                Finish(stop);
                break;
        }
    }

    private static RouteState With(RouteState snap)
    {
        snap.History = new List<Line>(snap.History);
        return snap;
    }

    private void Finish(Stop stop)
    {
        StopScene();
        SetAuto(false);
        SetSkip(false);
        if (_replay is { } replay)
        {
            _replay = null;
            _route.Replay = null;
            replay.Done();
            return;
        }
        if (stop == Stop.Title && FileAccess.FileExists(SlotPath(ContinueSlot)))
            DirAccess.RemoveAbsolute(UserPath(SlotPath(ContinueSlot)));
        SaveSystem();
        ShowTitle(false, false);
    }

    private void AnimateCells(TextureRect rect, AtlasTexture cell, Layer layer)
    {
        int frames = Math.Min(layer.Frames, layer.Cols * layer.Rows);
        Vector2 size = cell.Region.Size;
        int frame = 0;
        var timer = new Timer { WaitTime = layer.FrameMs / 1000.0, Autostart = true };
        timer.Timeout += () =>
        {
            frame++;
            if (frame >= frames)
            {
                if (!layer.Loop) { timer.Stop(); return; }
                frame = 0;
            }
            cell.Region = new Rect2(new Vector2(frame % layer.Cols, frame / layer.Cols) * size, size);
        };
        rect.AddChild(timer);
    }

    private void Render(bool fresh)
    {
        var state = _route.State;
        Clear(_art);
        if (_shakadou && (fresh || state.Scene == null || state.Choices.Count > 0)) state.Scene = CaptureScene();
        foreach (var (id, layer) in state.Layers
            .OrderByDescending(item => item.Key == 0 ? 16 : item.Value.Order)
            .ThenByDescending(item => item.Key == 0 ? 998 : item.Key < 1000 ? 920 + item.Key - 100 : 900 + item.Key - 1000))
        {
            var texture = Tex(layer.Path);
            if (texture == null) continue;
            var scale = new Vector2(layer.W, layer.H) / 100f;
            if (scale.X <= 0 || scale.Y <= 0) scale = Vector2.One;
            Texture2D shown = texture;
            AtlasTexture? cell = null;
            if (layer.Cols * layer.Rows > 1)
            {
                Vector2 cellSize = texture.GetSize() / new Vector2(layer.Cols, layer.Rows);
                shown = cell = new AtlasTexture { Atlas = texture, Region = new Rect2(Vector2.Zero, cellSize) };
            }
            Vector2 size = shown.GetSize() * scale;
            Vector2 pos = new Vector2(layer.X, layer.Y) - size * new Vector2(layer.AX, layer.AY) / 2;
            if (id is >= 100 and < 1000) pos.Y = layer.Y;
            else if (id == 0)
            {
                Vector2 spare = size - _stage.Size;
                if (spare.X >= 0) pos.X = -spare.X * Math.Clamp(layer.X / 960f, 0, 1);
                if (spare.Y >= 0) pos.Y = -spare.Y * Math.Clamp(layer.Y / 540f, 0, 1);
            }
            var rect = new TextureRect { Texture = shown, Position = pos, Scale = scale, MouseFilter = MouseFilterEnum.Ignore };
            if (layer.Blend == 2) rect.Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add };
            _art.AddChild(rect);
            if (cell != null && layer.Frames > 1) AnimateCells(rect, cell, layer);
        }
        Music(state.Music);
        if (fresh) foreach (var (index, sound) in _route.Sounds) Play(_effects[index], sound.Path, sound.Loop);
        ApplyWindowStyle();

        Line? line = state.History.LastOrDefault();
        bool choosing = state.Choices.Count > 0;
        _name.Text = line?.Speaker ?? "";
        _text.Text = line?.Text ?? "";
        if (_shakadou) DressLine(line, choosing);
        _lineRead = line != null && line.Index >= 0 && _sys.Read.Contains(line.Index);
        _readIcon.Visible = _lineRead && _sys.ModeView && !choosing;
        bool instant = !fresh || _skip || (_lineRead && _sys.ReadInstant) || _sys.TextSpeed >= 100;
        _typing = !instant && !choosing;
        _text.VisibleCharacters = _typing ? 0 : -1;
        _charTimer = 0;
        if (fresh && !_skip) Speak(line);
        if (fresh) AchievementLine(line);
        if (line != null && line.Index >= 0) _sys.Read.Add(line.Index);
        _waitTimer = 0;
        _hidden = false;
        _ui.Visible = true;
        ShowChoices();
    }

    private void Speak(Line? line)
    {
        foreach (var channel in _voices) channel.Stop();
        if (line == null) return;
        for (int i = 0; i < Math.Min(_voices.Length, line.Voices.Length); i++)
        {
            _voiceGroups[i] = VoiceGroup(line.Voices[i]);
            Play(_voices[i], line.Voices[i]);
        }
        ApplyVolumes();
    }

    private void ShowChoices()
    {
        Clear(_choiceLayer);
        var choices = _route.State.Choices;
        if (UprightChoices() || choices.Count == 0) return;
        _clickIcon.Visible = false;
        bool images = choices.Any(c => c.Image.Length > 0);
        if (!images) Sprite(_choiceLayer, "sys/window/select", 480, 270, true);
        var bar = Tex("sys/window/selectbar");
        float barW = bar?.GetSize().X ?? 621, barH = (bar?.GetSize().Y ?? 150) / 3;
        int n = choices.Count;
        float top = (Height - 360) / 2f;
        TextureButton? first = null;
        for (int i = 0; i < n; i++)
        {
            int index = i;
            var option = choices[i];
            TextureButton button;
            if (images)
            {
                var art = Tex(option.Image);
                button = Button(_choiceLayer, option.Image, option.X - (art?.GetSize().X ?? 0) / 2, option.Y - (art?.GetSize().Y ?? 0) / 2,
                    () => Choose(index), 1);
            }
            else
            {
                float y = top + (360 - barH * n) / (n + 1) * (i + 1) + barH * i - 80 + (_shakadou ? 0 : 40);
                button = Button(_choiceLayer, "sys/window/selectbar", 480 - barW / 2, y, () => Choose(index));
                bool seen = _sys.Seen.Contains("choice:" + option.Label);
                int size = Px(28, 22);
                var label = Text(button, option.Text, 0, (barH - size) / 2 - 3, size, seen ? new Color(1f, 0.92f, 0.3f) : Colors.White,
                    Colors.Black, HorizontalAlignment.Center, barW);
                label.Position = new Vector2(0, label.Position.Y);
            }
            first ??= button;
        }
        first?.CallDeferred(Control.MethodName.GrabFocus);
    }

    private void Choose(int index)
    {
        var option = _route.State.Choices[index];
        _sys.Seen.Add("choice:" + option.Label);
        AchievementKey("choice:" + option.Label);
        Clear(_choiceLayer);
        Step(index);
    }

    private void Advance()
    {
        if (_mode != Mode.Game || _cancel.Count > 0) return;
        if (_hidden)
        {
            ShowWindow();
            return;
        }
        if (_route.State.Choices.Count > 0) return;
        if (_typing)
        {
            _typing = false;
            _text.VisibleCharacters = -1;
            return;
        }
        if (_sys.VoiceCancel) foreach (var v in _voices) v.Stop();
        Step();
    }

    private void HideWindow()
    {
        if (_route.State.Choices.Count > 0) return;
        _hidden = true;
        _ui.Visible = false;
        Se("se/sysse_03.ogg");
    }

    private void ShowWindow()
    {
        _hidden = false;
        _ui.Visible = true;
    }

    private bool GameInput(InputEvent e)
    {
        if (_route == null) return false;
        if (_wait > 0)
        {
            if (_waitClick && (IsAccept(e) || IsMouse(e, MouseButton.WheelDown))) EndWait();
            else if ((_skip || _auto) && IsBack(e)) StopModes();
            return true;
        }
        if (_touchOpen)
        {
            if (!IsBack(e) && !IsAccept(e)) return false;
            CloseTouchBar();
            return true;
        }
        bool choosing = _route.State.Choices.Count > 0;
        bool accept = IsAccept(e) || IsMouse(e, MouseButton.WheelDown);
        bool hide = IsBack(e) || IsMouse(e, MouseButton.Middle) || IsKey(e, Key.Space);
        if (_hidden && (accept || hide || e is InputEventMouseButton))
        {
            ShowWindow();
            return true;
        }
        if ((_skip || _auto || _jump) && (accept || hide || e is InputEventMouseButton))
        {
            StopModes();
            return true;
        }
        if (IsKey(e, Key.F2)) { OpenSaves(true); return true; }
        if (IsKey(e, Key.F3)) { OpenSaves(false); return true; }
        if (IsKey(e, Key.F4)) { OpenConfig(); return true; }
        if (IsMouse(e, MouseButton.WheelUp) || IsKey(e, Key.Backspace) || IsPad(e, JoyButton.Back))
        {
            ShowBacklog();
            return true;
        }
        if (IsPad(e, JoyButton.X)) { ReplayVoice(); return true; }
        if (IsPad(e, JoyButton.Y)) { ToggleLock(); return true; }
        if (IsPad(e, JoyButton.LeftShoulder)) { StopModes(); BackToChoice(); return true; }
        if (IsPad(e, JoyButton.RightShoulder)) { ToggleAuto(); return true; }
        if (hide)
        {
            HideWindow();
            return true;
        }
        if (choosing) return false;
        if (accept)
        {
            Advance();
            return true;
        }
        return false;
    }

    private void GameProcess(double delta)
    {
        if (_cancel.Count > 0 || _route == null) return;
        if (_replay == null) _sys.PlaySeconds += delta;
        bool focus = GetWindow().HasFocus();
        bool held = focus && (Input.IsKeyPressed(Key.Ctrl) || Input.IsKeyPressed(Key.Shift) || RightTrigger());
        bool heldAll = focus && Input.IsKeyPressed(Key.Ctrl);
        bool choosing = _route.State.Choices.Count > 0;
        _held = heldAll || held && _sys.SkipAll;
        if (_wait > 0)
        {
            _wait -= delta * 1000;
            if (_wait <= 0 || Fast) EndWait();
            return;
        }

        if (!_shakadou && !_sys.MenuLocked)
        {
            Vector2 mouse = _stage.GetLocalMousePosition();
            bool near = mouse.X >= 450 && mouse.Y >= Height - 40 && mouse.Y < Height;
            _barOffset = Mathf.MoveToward(_barOffset, near ? 0 : 30, (float)delta * 300);
        }
        else _barOffset = 0;
        _bar.Position = new Vector2(0, _barOffset);

        if (_typing)
        {
            _charTimer += delta * 1000;
            float perChar = Math.Max(1, 100 - _sys.TextSpeed);
            int total = _text.GetTotalCharacterCount();
            while (_typing && _charTimer >= perChar)
            {
                _charTimer -= perChar;
                int shown = _text.VisibleCharacters + 1;
                _text.VisibleCharacters = shown;
                if (_sys.PointWait && shown > 0 && shown <= _text.Text.Length && (_english ? ".,!?…" : "、。！？…").Contains(_text.Text[Math.Min(shown, _text.Text.Length) - 1]))
                    _charTimer -= perChar * 8;
                if (shown >= total) _typing = false;
            }
            if (!_typing) _text.VisibleCharacters = -1;
        }
        _clickIcon.Visible = !_typing && !choosing && _sys.IconView && !_skip;
        if ((_iconTimer += delta) >= (_shakadou ? 0.03 : 0.066))
        {
            _iconTimer = 0;
            _iconFrame = (_iconFrame + 1) % (_shakadou ? 30 : 15);
            _clickIcon.Texture = IconFrame(_iconFrame);
        }

        if (choosing || _hidden) return;
        if (_skip || _jump || held)
        {
            if (!_sys.SkipAll && !_lineRead && !heldAll)
            {
                SetSkip(false);
                return;
            }
            Step();
            return;
        }
        if (_auto && !_typing)
        {
            if (_sys.AutoWaitVoice && _voices.Any(v => v.Playing)) return;
            _waitTimer += delta * 1000;
            double wait = 300 + (100 - _sys.AutoWait) * 25 + _text.Text.Length * (100 - _sys.AutoWait) * 0.8;
            if (_waitTimer >= wait) Step();
        }
    }

    private static bool RightTrigger()
    {
        foreach (int pad in Input.GetConnectedJoypads())
            if (Input.GetJoyAxis(pad, JoyAxis.TriggerRight) > 0.5f) return true;
        return false;
    }

    private void ToggleLock()
    {
        _sys.MenuLocked = !_sys.MenuLocked;
        SetButtonArt(_barButtons[0], "sys/window/lock" + (_sys.MenuLocked ? 1 : 0));
    }

    private void ReplayVoice() => Speak(_route.State.History.LastOrDefault());

    private void SetAuto(bool on)
    {
        _auto = on;
        if (on) { _skip = _jump = false; _waitTimer = 0; }
        UpdateModeIcons();
    }

    private void SetSkip(bool on)
    {
        _skip = on;
        if (!on) _jump = false;
        if (on) _auto = false;
        UpdateModeIcons();
    }

    private void StopModes()
    {
        _auto = _skip = _jump = false;
        UpdateModeIcons();
    }

    private void ToggleAuto() => SetAuto(!_auto);

    private void ToggleSkip()
    {
        if (!_skip && _sys.VoiceCancel) foreach (var v in _voices) v.Stop();
        SetSkip(!_skip);
    }

    private void UpdateModeIcons()
    {
        if (_modeIcons[0] == null) return;
        RefreshTouchModes();
        _modeIcons[0].Visible = _auto && _sys.ModeView;
        _modeIcons[1].Visible = _skip && !_jump && _sys.ModeView;
        _modeIcons[2].Visible = _jump && _sys.ModeView;
        Select(_barButtons[4], false);
        Select(_barButtons[5], false);
        _barButtons[4].TextureNormal = Cell("sys/window/auto", 3, _auto ? 2 : 0);
        _barButtons[5].TextureNormal = Cell("sys/window/skip", 3, _skip ? 2 : 0);
    }

    private void BackToChoice()
    {
        if (_history.Count == 0) return;
        Confirm(6, 6, () =>
        {
            var state = _history[^1];
            _history.RemoveAt(_history.Count - 1);
            StopScene();
            StopModes();
            _route.State = With(state.Snapshot());
            if (_shakadou) RestoreScene(_route.State.Scene);
            Render(false);
            Speak(_route.State.History.LastOrDefault());
        });
    }

    private void JumpToChoice()
    {
        if (!_lineRead || _route.State.Choices.Count > 0) return;
        Confirm(7, 7, () =>
        {
            _jump = true;
            _skip = true;
            _auto = false;
            UpdateModeIcons();
        });
    }

    private void CaptureShot()
    {
        var image = GetViewport().GetTexture().GetImage();
        var transform = GetViewport().GetFinalTransform() * _stage.GetGlobalTransformWithCanvas();
        var rect = (Rect2I)(transform * new Rect2(Vector2.Zero, _stage.Size));
        rect = rect.Intersection(new Rect2I(Vector2I.Zero, image.GetSize()));
        if (rect.Size.X <= 0 || rect.Size.Y <= 0) { _shot = null; return; }
        _shot = image.GetRegion(rect);
        _shot.Resize(192, 108, Image.Interpolation.Bilinear);
    }

    private void QuickSave()
    {
        if (_replay != null) return;
        CaptureShot();
        Confirm(2, 2, () =>
        {
            _sys.QuickSave = (_sys.QuickSave + 1) % 10;
            WriteSlot(100 + _sys.QuickSave, _shot);
            SaveSystem();
        });
    }

    private void QuickLoad()
    {
        if (_replay != null || _sys.QuickSave < 0 || ReadSlot(100 + _sys.QuickSave) is not { } slot) return;
        Confirm(3, 3, () => LoadState(slot.State));
    }

    private void AutoSave()
    {
        CaptureShot();
        WriteSlot(110 + _sys.AutoSave, _shot);
        _sys.AutoSave = (_sys.AutoSave + 1) % 10;
    }

    private void LoadState(RouteState state)
    {
        _replay = null;
        _route.Replay = null;
        _route.Localize(state);
        _route.State = state;
        _route.Sounds.Clear();
        _history.Clear();
        StopScene();
        EnterGame(false);
    }

    private void OpenSaves(bool save)
    {
        if (_replay != null) return;
        CaptureShot();
        StopModes();
        ShowSaves(save, ReturnToGame);
    }

    private void OpenConfig()
    {
        CaptureShot();
        StopModes();
        ShowConfig(ReturnToGame);
    }

    private void ReturnToGame()
    {
        _cancel.Clear();
        _scroll = null;
        _screenAccept = null;
        Clear(_screen);
        Clear(_top);
        _mode = Mode.Game;
        _ui.Visible = !_hidden;
        ApplyWindowStyle();
        UpdateModeIcons();
        ShowChoices();
    }

    private void ReturnToTitle()
    {
        Confirm(10, 10, () =>
        {
            if (_replay is { } replay)
            {
                _replay = null;
                _route.Replay = null;
                StopScene();
                replay.Done();
                return;
            }
            WriteSlot(ContinueSlot, _shot);
            SaveSystem();
            StopScene();
            ShowTitle(false, false);
        });
    }

    private void ExitGame()
    {
        Confirm(11, 11, () =>
        {
            if (_mode == Mode.Game && _replay == null) WriteSlot(ContinueSlot, _shot);
            Exit();
        });
    }

    private double _creditsTime;
    private TextureRect? _staff;
    private TextureRect? _creditsArt;
    private int _creditsCue;

    private static readonly (double At, string Art)[] CreditCues =
    {
        (129729.0 * 1270 / 6200, "ev/EV_001_15_0A"), (129729.0 * 1820 / 6200 - 2000, "bg/BLACK"), (129729.0 * 1820 / 6200, "ev/EV_001_11_0A"),
        (129729.0 * 2370 / 6200 - 2000, "bg/BLACK"), (129729.0 * 2370 / 6200, "ev/EV_001_07_0A"),
        (129729.0 * 2920 / 6200 - 2000, "bg/BLACK"), (129729.0 * 2920 / 6200, "ev/EV_001_06_0A"),
        (129729.0 * 3470 / 6200 - 2000, "bg/BLACK"), (129729.0 * 3470 / 6200, "ev/EV_001_10_0A"),
        (129729.0 * 4020 / 6200 - 2000, "bg/BLACK"), (129729.0 * 4020 / 6200, "ev/EV_001_08_0A"),
        (129729.0 * 4570 / 6200 - 2000, "bg/BLACK"), (129729.0 * 5950 / 6200, "sys/title/logo"),
    };

    private void ShowCredits()
    {
        _mode = Mode.Credits;
        StopModes();
        StopScene();
        _ui.Visible = false;
        Clear(_art);
        _creditsTime = 0;
        _creditsCue = 0;
        if (_shakadou)
        {
            ShowShakadouCredits();
            return;
        }
        _art.AddChild(new ColorRect { Size = _stage.Size, Color = Colors.Black, MouseFilter = MouseFilterEnum.Ignore });
        _creditsArt = new TextureRect { Size = _stage.Size, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.Scale, MouseFilter = MouseFilterEnum.Ignore };
        _art.AddChild(_creditsArt);
        _staff = Sprite(_art, "sys/ending/staff", 0, Height);
        _musicPath = "";
        Play(_music, "bgm/BGM_42.ogg");
        _sys.Seen.Add("BGM_42");
        PushCancel(EndCredits);
    }

    private void CreditsProcess(double delta)
    {
        if (_cancel.Count > 1) return;
        _creditsTime += delta * 1000;
        if (_shakadou)
        {
            PlaceShakadouCredits();
            return;
        }
        if (_staff != null) _staff.Position = new Vector2(0, (float)(Height - _staff.Size.Y * _creditsTime / 129729.0));
        while (_creditsCue < CreditCues.Length && _creditsTime >= CreditCues[_creditsCue].At)
        {
            var (_, art) = CreditCues[_creditsCue++];
            if (_creditsArt == null) continue;
            _creditsArt.Texture = Tex(art);
            _creditsArt.Modulate = new Color(1, 1, 1, 0);
            _creditsArt.CreateTween().TweenProperty(_creditsArt, "modulate:a", 1f, 2.0);
        }
        if (_creditsTime >= 129729 + 2000) EndCredits();
    }

    private void EndCredits()
    {
        if (_mode != Mode.Credits) return;
        _cancel.Clear();
        _music.Stop();
        _staff = null;
        _creditsArt = null;
        _screenAccept = null;
        if (_shakadou) EndShakadouCredits();
        _mode = Mode.Game;
        Clear(_art);
        Step();
    }
}
