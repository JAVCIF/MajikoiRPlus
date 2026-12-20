using System;
using System.Collections.Generic;
using Godot;
using Nexas.Formats;
using Nexas.Runtime;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private const int OgSystemSound = -100;
    private const int OgGallery = 20;
    private const int OgHoverOn = 0, OgHoverOff = 1, OgClicked = 2, OgCancelled = 3, OgTimedOut = 4, OgWheelUp = 5, OgWheelDown = 6;
    private const double OgMouseIdle = 128 / 60.0;

    private sealed record OgButton(bool Clickable, bool PerPixel, bool SaveOnClick);

    private sealed class SelectState
    {
        public int Label { get; set; } = -1;
        public int Default { get; set; }
        public bool Cancel { get; set; }
        public double Limit { get; set; }
        public bool Autosave { get; set; }
        public int Focus { get; set; } = -1;
    }

    private readonly Dictionary<int, OgButton> _ogButtons = new();
    private SelectState? _ogSelect;
    private bool _ogSelectAutosave, _ogAutosaveAllowed;
    private bool _ogSkipOff, _ogInputOff, _ogInputLeft;
    private int _ogInputLabel = -1;
    private bool _ogMouse = true;
    private double _ogMouseStill;

    private bool OgSelecting => _originalGame && _waitingButton && _ogSelect != null;

    private bool SkipBlocked => _originalGame && (_ogSkipOff || _ogInputOff);

    private const int OgFirstCount = 10, OgMomoyoCount = 10, OgKazukoCount = 11;
    private static readonly int[] OgStartCounts = { 7, 6, 2, 5, 10, 4, 4, 3, 3, 3, 4, 5, 22 };

    private void RestoreOriginalRegisters(int[]? saved)
    {
        if (saved != null && Array.Exists(saved, value => value != 0))
        {
            saved.CopyTo(_originalRegisters, 0);
        }
        else
        {
            Array.Clear(_originalRegisters);
            OgStartCounts.CopyTo(_originalRegisters, OgFirstCount);
        }

        RepairOriginalCounts(_vm?.ScriptName ?? "");
    }

    private void RepairOriginalCounts(string script)
    {
        if (!script.Equals("CharSelect.bin", StringComparison.OrdinalIgnoreCase) || _originalRegisters[OgKazukoCount] > 0)
        {
            return;
        }

        _originalRegisters[OgKazukoCount] = OgStartCounts[OgKazukoCount - OgFirstCount];
        _originalRegisters[OgMomoyoCount] = OgStartCounts[OgMomoyoCount - OgFirstCount];
        Log("The save had no character counts: Momoyo and Kazuko start from full.");
    }

    private void ResetOriginalButtons()
    {
        _ogSelect = null;
        _ogSelectAutosave = _ogAutosaveAllowed = false;
        _ogSkipOff = _ogInputOff = _ogInputLeft = false;
        _ogInputLabel = -1;
        _hoverButton = -1;
    }

    private void MakeOriginalButton(int id, bool selectable, bool clickable, bool perPixel, bool saveOnClick)
    {
        if (selectable)
        {
            _ogButtons[id] = new OgButton(clickable, perPixel, saveOnClick);
            if (id == 19) AddTitleGallery();
        }
        else
        {
            _ogButtons.Remove(id);
        }
    }

    private BuiltinResult WaitOriginalButton(int label, int first, bool cancel, int limit, bool autosave)
    {
        _ogSelect = new SelectState { Label = label, Default = first, Cancel = cancel, Limit = limit / 100.0, Autosave = autosave };
        AddTitleGallery();
        _ogSelectAutosave = autosave && _ogAutosaveAllowed;
        _hoverButton = -1;
        _skipToChoice = false;
        _waitingButton = true;
        return BuiltinResult.Wait;
    }

    private MajikoiRPlus.Game.OriginalEdition? _titleGalleryEdition;

    private bool TitleGallery => _ogLayers.GetValueOrDefault(OgGallery)?.TitleQuitX != null;

    private void AddTitleGallery()
    {
        if (TitleGallery)
        {
            if (!_ogButtons.ContainsKey(OgGallery)) MakeOriginalButton(OgGallery, true, true, false, false);
            return;
        }

        _titleGalleryEdition ??= MajikoiRPlus.Game.OriginalScripts.Identify(_gameDirectory);
        if (_titleGalleryEdition != MajikoiRPlus.Game.OriginalEdition.Unpatched ||
            _game?.CgMode?.Rows.Count is not > 0 || _layerSprites.ContainsKey(OgGallery) ||
            !_ogButtons.ContainsKey(14) || !_ogButtons.ContainsKey(19) ||
            Og(14) is not { Pattern: 0 } start || Og(16) is not OgLayer tutorial ||
            Og(19) is not { Pattern: 5, Spm.Patterns.Count: > 6 } quit ||
            !quit.File.Equals("TitleMenu.spm", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        int x = _ogButtons.ContainsKey(18) ? (start.X + tutorial.X) / 2 : start.X;
        OriginalSpmLayer(OgGallery, quit.File, 6, x, quit.Y, quit.Mode);
        if (Og(OgGallery) is not { Pattern: 6 } gallery)
        {
            ClearLayer(OgGallery);
            return;
        }

        Image lettering = (Image)gallery.Patterns[6].Image.Duplicate();
        var extras = new Basis(new Vector3(172, 116, 90), Vector3.One * 253, new Vector3(255, 246, 192));
        var title = new Basis(new Vector3(246, 64, 137), Vector3.One * 253, new Vector3(250, 204, 213));
        Basis palette = title * extras.Inverse();
        for (int y = 0; y < lettering.GetHeight(); y++)
        {
            for (int i = 0; i < lettering.GetWidth(); i++)
            {
                Color pixel = lettering.GetPixel(i, y);
                Vector3 rgb = palette * new Vector3(pixel.R, pixel.G, pixel.B);
                lettering.SetPixel(i, y, new Color(rgb.X, rgb.Y, rgb.Z, pixel.A).Clamp());
            }
        }
        gallery.Sprite.Texture = MajikoiRPlus.Game.Upscaler.Texture(lettering);
        gallery.TitleQuitX = quit.X;
        gallery.Sprite.Modulate = quit.Sprite.Modulate;
        quit.X = tutorial.X;
        quit.Sprite.Position = new Vector2(quit.X, quit.Y);
        MakeOriginalButton(OgGallery, true, true, false, false);
    }

    private void UpdateOriginalButtons(double delta)
    {
        if (_ogSelect is not SelectState select || !_waitingButton)
        {
            return;
        }

        if (_ogSelectAutosave)
        {
            _ogSelectAutosave = false;
            OriginalAutosave();
        }

        if (select.Limit > 0)
        {
            select.Limit -= delta;
            if (select.Limit <= 0)
            {
                FinishOriginalSelect(OgTimedOut, -2, "");
                return;
            }
        }

        _ogMouseStill += delta;
        if (_ogMouseStill >= OgMouseIdle)
        {
            _ogMouse = false;
        }

        if (_hoverButton >= 0 && !_ogButtons.ContainsKey(_hoverButton))
        {
            _hoverButton = -1;
        }

        if (_pad.Active) return;
        Vector2I step = Vector2I.Zero;
        if (Input.IsActionJustPressed("ui_left"))
        {
            step = Vector2I.Left;
        }
        else if (Input.IsActionJustPressed("ui_up"))
        {
            step = Vector2I.Up;
        }
        else if (Input.IsActionJustPressed("ui_right"))
        {
            step = Vector2I.Right;
        }
        else if (Input.IsActionJustPressed("ui_down"))
        {
            step = Vector2I.Down;
        }

        if (step != Vector2I.Zero)
        {
            _ogMouse = false;
            MoveOriginalFocus(step);
        }
        else if (_ogMouse)
        {
            FocusOriginalButton(OriginalButtonAt());
        }
    }

    private bool OriginalButtonInput(InputEvent @event)
    {
        if (@event is InputEventMouseMotion { Relative: var moved } && moved != Vector2.Zero || @event is InputEventMouseButton { Pressed: true })
        {
            _ogMouse = true;
            _ogMouseStill = 0;
        }

        if (@event is InputEventKey { Pressed: true } or InputEventJoypadButton { Pressed: true })
        {
            _ogMouse = false;
        }

        if (_ogInputOff)
        {
            return OriginalBlockedInput(@event);
        }

        if (!OgSelecting)
        {
            return false;
        }

        bool confirm = IsButtonA(@event);
        if (@event is InputEventMouseButton { Pressed: true } mouse)
        {
            switch (mouse.ButtonIndex)
            {
                case MouseButton.Left:
                    int hit = OriginalButtonAt();
                    if (MobileFirstTap(hit))
                    {
                        return true;
                    }

                    FocusOriginalButton(hit);
                    confirm = true;
                    break;
                case MouseButton.Right:
                    CancelOriginalSelect();
                    return true;
                case MouseButton.WheelUp:
                    RunOriginalLabel(OgWheelUp, _hoverButton);
                    return true;
                case MouseButton.WheelDown:
                    RunOriginalLabel(OgWheelDown, _hoverButton);
                    return true;
            }
        }

        if (IsButtonB(@event))
        {
            CancelOriginalSelect();
            return true;
        }

        if (!confirm)
        {
            return false;
        }

        if (!_ogButtons.TryGetValue(_hoverButton, out OgButton? button))
        {
            return true;
        }

        if (!button.Clickable)
        {
            PlayOriginalSystemSound("Fail");
            return true;
        }

        if (TitleGallery && _hoverButton == OgGallery)
        {
            PlayOriginalSystemSound("Select");
            OpenExtraMode(1, null);
            return true;
        }

        if (button.SaveOnClick && !IsSystemScript(_vm!.ScriptName))
        {
            RememberChoicePoint();
        }

        FinishOriginalSelect(OgClicked, _hoverButton, "Select");
        return true;
    }

    private bool OriginalBlockedInput(InputEvent @event)
    {
        bool right = @event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Right } || IsButtonB(@event);
        bool left = @event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } || IsButtonA(@event);
        if (_ogInputLabel >= 0 && (right || (left && _ogInputLeft)) && _vm!.Paused && _vm.JumpLabel(_ogInputLabel))
        {
            _waitTweens.Clear();
            _waitingClick = _waitingButton = _waitingVoice = _waitingEffects = false;
            _ogSelect = null;
            EndOriginalWait();
            _vm.Resume(ScriptValue.Zero);
            return true;
        }

        return right || @event is InputEventMouseButton
        {
            Pressed: true, ButtonIndex: MouseButton.Middle or MouseButton.WheelUp or MouseButton.WheelDown,
        };
    }

    private void CancelOriginalSelect()
    {
        if (_ogSelect is { Cancel: true })
        {
            FinishOriginalSelect(OgCancelled, -1, "Cancel");
        }
    }

    private void FinishOriginalSelect(int action, int result, string sound)
    {
        int focus = _hoverButton;
        if (focus >= 0)
        {
            RunOriginalLabel(OgHoverOff, focus);
        }

        RunOriginalLabel(action, focus);
        if (_ogLayers.GetValueOrDefault(OgGallery)?.TitleQuitX is int x)
        {
            ClearLayer(OgGallery);
            if (Og(19) is OgLayer quit)
            {
                quit.X = x;
                quit.Sprite.Position = new Vector2(x, quit.Y);
            }
        }
        PlayOriginalSystemSound(sound);
        _hoverButton = -1;
        _ogSelect = null;
        _waitingButton = false;
        Trace($"-- button {result}");
        _vm!.Resume(ScriptValue.Of(result));
    }

    private void PlayOriginalSystemSound(string name)
    {
        if (name.Length > 0)
        {
            PlaySe(OgSystemSound, "SystemSE_" + name, false);
        }
    }

    private void FocusOriginalButton(int id)
    {
        if (id == _hoverButton)
        {
            return;
        }

        int old = _hoverButton;
        _hoverButton = id;
        if (id >= 0)
        {
            PlayOriginalSystemSound("Cursor");
        }

        if (old >= 0)
        {
            RunOriginalLabel(OgHoverOff, old);
        }

        if (id >= 0)
        {
            RunOriginalLabel(OgHoverOn, id);
        }
    }

    private void MoveOriginalFocus(Vector2I step)
    {
        if (_hoverButton < 0)
        {
            int first = -1;
            foreach (int id in _ogButtons.Keys)
            {
                if (id == _ogSelect!.Default)
                {
                    first = id;
                    break;
                }

                first = first < 0 ? id : Math.Min(first, id);
            }

            FocusOriginalButton(first);
            return;
        }

        if (Og(_hoverButton) is not OgLayer from)
        {
            return;
        }

        int best = -1;
        (int Along, int Across) nearest = (int.MaxValue, int.MaxValue);
        foreach (int id in _ogButtons.Keys)
        {
            if (Og(id) is not OgLayer to)
            {
                continue;
            }

            var away = new Vector2I(to.X - from.X, to.Y - from.Y);
            int along = away.X * step.X + away.Y * step.Y;
            int across = Math.Abs(step.X != 0 ? away.Y : away.X);
            if (along > 0 && ((along, across).CompareTo(nearest) < 0 || ((along, across) == nearest && id < best)))
            {
                best = id;
                nearest = (along, across);
            }
        }

        if (best >= 0) FocusOriginalButton(best);
    }

    private int OriginalButtonAt()
    {
        int best = -1;
        Vector2 mouse = _layers.GetLocalMousePosition();
        foreach (var (id, button) in _ogButtons)
        {
            if (id > best && Og(id) is OgLayer layer && HitsOriginalLayer(id, layer, button.PerPixel, mouse))
            {
                best = id;
            }
        }

        return best;
    }

    private bool HitsOriginalLayer(int id, OgLayer layer, bool perPixel, Vector2 mouse)
    {
        Sprite2D sprite = layer.Sprite;
        if (sprite.Texture == null)
        {
            return false;
        }

        Vector2 size = sprite.Texture.GetSize();
        Vector2 corner = layer.Spm != null ? sprite.Position + sprite.Offset : sprite.Position - size / 2;
        bool inside = new Rect2(corner, size).HasPoint(mouse);
        if (perPixel)
        {
            Image? image = layer.Spm != null ? layer.Patterns[layer.Pattern].Image : _layerImages.GetValueOrDefault(id);
            return inside && image != null &&
                   image.GetPixelv(((Vector2I)(mouse - corner)).Clamp(Vector2I.Zero, image.GetSize() - Vector2I.One)).A > 0;
        }

        if (layer.Spm?.Patterns[layer.Pattern].Hits is { Count: > 0 } hits)
        {
            return hits.Exists(hit => new Rect2(sprite.Position + hit.Position, hit.Size).HasPoint(mouse));
        }

        return inside;
    }

    private void RunOriginalLabel(int action, int layer)
    {
        int label = _ogSelect?.Label ?? -1;
        if (label < 0 || _vm == null)
        {
            return;
        }

        NexasVm.State state = _vm.Capture();
        _vm.SetLabelArguments(label, new List<ScriptValue> { V(label), V(action), V(layer) }, 1);
        if (_vm.JumpLabel(label))
        {
            Trace($"## button label {label} ({action}, {layer})");
            _vm.Resume(ScriptValue.Zero);
            _vm.Run(20000);
            _waitTweens.Clear();
            _waitingEffects = false;
            EndOriginalWait();
        }

        _vm.Restore(state);
    }
}
