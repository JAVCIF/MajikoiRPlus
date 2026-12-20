using System.Collections.Generic;
using Godot;
using Nexas.Runtime;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private readonly PadController _pad = new();
    private bool _padBar;
    private readonly Dictionary<Control, int> _padBarRows = new();
    private Label? _padCaption;
    private Polygon2D? _padPointer;
    private Control? _padDialog;
    private Control? _padNo;
    private Control? _padPicker;
    private Control? _padChoice;
    private Control? _pauseShade;
    private ulong _pausedAt;

    private void AttachController()
    {
        _pad.Pressed = PadPress;
        _pad.Navigate = PadNavigate;
        _pad.LayerFocus = SelectedLayerBounds;
        _pad.Pointer = ClosePadBar;
        _pad.Resume = input =>
        {
            if (_pauseShade == null) return false;
            if (input is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Enter or Key.Escape or Key.Space }
                or InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left or MouseButton.Right })
                ResumePlayer();
            return true;
        };
        AddChild(_pad);
    }

    internal void ReceivePad(InputEvent input) => _pad.Receive(input);

    private void PausePlayer()
    {
        ClosePadBar();
        _pad.ClearFocus();
        _pausedAt = Time.GetTicksMsec();
        _pauseShade = new ColorRect { Size = Screen, Color = new Color(0, 0, 0, 0.62f), ZIndex = 4095 };
        _stage.AddChild(_pauseShade);
        var text = UiLabel(_pauseShade, MobileText("Paused", "一時停止"), Vector2.Zero, 32, Screen);
        text.HorizontalAlignment = HorizontalAlignment.Center;
        text.VerticalAlignment = VerticalAlignment.Center;
        ProcessMode = ProcessModeEnum.Disabled;
    }

    private void ResumePlayer()
    {
        if (_pauseShade == null) return;
        if (_moviePlaying) _movieStartTicks += Time.GetTicksMsec() - _pausedAt;
        _pauseShade.QueueFree();
        _pauseShade = null;
        ProcessMode = ProcessModeEnum.Inherit;
    }

    private void ClosePadBar()
    {
        if (_padBar) _mobileRevealed = false;
        _padBar = false;
        _padCaption?.Hide();
        _padPointer?.Hide();
    }

    private void ShowToolbarFocus()
    {
        if (_pad.Focus is not Control button || !_padBarRows.TryGetValue(button, out int row)) return;
        if (_padCaption == null)
        {
            var box = new StyleBoxFlat
            {
                BgColor = new Color("#101b35"),
                BorderColor = PadMenu.Highlight,
                ShadowSize = 4,
                ShadowColor = new Color(0, 0, 0, 0.65f),
                ContentMarginLeft = 12, ContentMarginRight = 12,
                ContentMarginTop = 5, ContentMarginBottom = 5
            };
            box.SetBorderWidthAll(2);
            box.SetCornerRadiusAll(6);
            _padCaption = UiLabel(_controlBar, "", Vector2.Zero, 16);
            _padCaption.AddThemeStyleboxOverride("normal", box);
            _padPointer = new Polygon2D
            {
                Color = PadMenu.Highlight,
                Polygon = new[] { new Vector2(-8, 0), new Vector2(8, 0), new Vector2(0, 8) }
            };
            _controlBar.AddChild(_padPointer);
        }

        string text = row switch
        {
            3 => _barLocked ? MobileText("Unpin toolbar", "固定解除") : MobileText("Pin toolbar", "固定する"),
            4 => MobileText("Hide dialogue", "メッセージを隠す"),
            5 => MobileText("Replay voice", "ボイス再生"),
            6 => MobileText("Previous choice", "前の選択肢"),
            7 => MobileText("History", "バックログ"),
            8 => MobileText("Auto", "オート"),
            9 => MobileText("Skip", "スキップ"),
            10 => MobileText("Next choice", "次の選択肢"),
            11 => MobileText("Save", "セーブ"),
            12 => MobileText("Load", "ロード"),
            13 => MobileText("Settings", "設定"),
            _ => button.TooltipText
        };
        if (_padCaption.Visible && _padCaption.Text == text) return;
        _padCaption.Text = text;
        _padCaption.ResetSize();
        float x = button.Position.X + button.Size.X / 2;
        float y = button.Position.Y - 15;
        float left = Mathf.Clamp(x - _padCaption.Size.X / 2, 8 - _controlBar.Position.X,
            Screen.X - _controlBar.Position.X - _padCaption.Size.X - 8);
        _padCaption.Position = new Vector2(left, y - _padCaption.Size.Y);
        _padPointer!.Position = new Vector2(x, y - 1);
        _padCaption.Show();
        _padPointer.Show();
    }

    private Control? PadScope()
    {
        if (PadMenu.Alive(_padDialog)) return _padDialog;
        if (PadMenu.Alive(_padPicker)) return _padPicker;
        if (_menuOpen) return PhoneMenuOpen ? _phoneMenu : _menu;
        if (_choiceBox.Visible) return _choiceBox;
        if (_padBar) return _mobile ? _mobileRoot : _controlBar;
        return null;
    }

    private Control? InitialPadFocus(Control scope)
    {
        if (scope == _padDialog) return _padNo;
        if (scope == _choiceBox && PadMenu.Alive(_padChoice)) return _padChoice;
        return null;
    }

    private Image? _padLayerImage;
    private Rect2I _padLayerRegion;

    private Rect2? SelectedLayerBounds()
    {
        if (!_waitingButton || _hoverButton < 0 || _pauseShade != null || _moviePlaying || PadScope() != null ||
            !_layerSprites.TryGetValue(_hoverButton, out var sprite) || !sprite.IsVisibleInTree() || sprite.Texture == null)
        {
            _padLayerImage = null;
            return null;
        }

        var rect = sprite.GetRect();
        var image = _layerImages.GetValueOrDefault(_hoverButton);
        if (_ogLayers.TryGetValue(_hoverButton, out var layer) && layer.Spm != null &&
            layer.Patterns.TryGetValue(layer.Pattern, out var frame)) image = frame.Image;
        if (image != null)
        {
            if (image != _padLayerImage)
            {
                _padLayerImage = image;
                _padLayerRegion = image.GetUsedRect();
            }
            if (!_padLayerRegion.HasArea()) return null;
            rect = new Rect2(rect.Position + _padLayerRegion.Position, _padLayerRegion.Size);
        }

        var bounds = (sprite.GetGlobalTransform() * rect).Intersection(_stage.GetGlobalRect());
        return bounds.HasArea() ? bounds : null;
    }

    private void PadNavigate(Vector2I step, int scroll)
    {
        if (_pauseShade != null || _moviePlaying || _bindingRow >= 0 || _cgInput != null) return;
        if (_sizeDropdown != null)
        {
            if (step.Y != 0 || scroll != 0) _moveSize?.Invoke(step.Y != 0 ? step.Y : scroll);
            return;
        }
        if (_padBar && (_menuOpen || _choiceBox.Visible || _vm == null || IsSystemScript(_vm.ScriptName)))
            ClosePadBar();

        if (PadScope() is Control scope)
        {
            _pad.Move(scope, step, scroll, InitialPadFocus(scope));
            if (scope == _controlBar) ShowToolbarFocus();
            return;
        }

        if (_pad.Focus != null) _pad.ClearFocus();
        if (!_waitingButton || _vm == null) return;
        if (OgSelecting)
        {
            _ogMouse = false;
            if (step != Vector2I.Zero || _hoverButton < 0) MoveOriginalFocus(step);
            return;
        }
        if (step == Vector2I.Zero && _hoverButton >= 0 && _buttons.Contains(_hoverButton)) return;
        var ids = new List<int>();
        var places = new List<Rect2>();
        foreach (int id in _buttons)
        {
            if (!_layerSprites.TryGetValue(id, out var sprite) || !sprite.IsVisibleInTree()
                || sprite.Modulate.A <= 0.01f || sprite.Texture == null) continue;
            var rect = sprite.GetRect();
            if (_layerImages.TryGetValue(id, out var image))
            {
                var used = image.GetUsedRect();
                if (!used.HasArea()) continue;
                rect = new Rect2(rect.Position + used.Position, used.Size);
            }
            ids.Add(id);
            places.Add(sprite.GetGlobalTransform() * rect);
        }
        if (ids.Count == 0) return;
        int current = ids.IndexOf(_hoverButton);
        int target = current < 0 ? 0 : PadMenu.Next(places[current], step, places);
        if (current < 0)
        {
            for (int i = 1; i < ids.Count; i++)
                if (places[i].Position.Y < places[target].Position.Y ||
                    (places[i].Position.Y == places[target].Position.Y && places[i].Position.X < places[target].Position.X))
                    target = i;
        }
        if (target >= 0) SetHover(ids[target]);
    }

    private void PadPress(InputEventJoypadButton button)
    {
        bool accept = IsButtonA(button), cancel = IsButtonB(button);
        var key = button.ButtonIndex;
        if (_pauseShade != null)
        {
            if (key == JoyButton.Start || accept || cancel) ResumePlayer();
            return;
        }
        if (_sizeDropdown != null)
        {
            if (cancel || key == JoyButton.Back) CloseSizeDropdown();
            else if (accept) _acceptSize?.Invoke();
            return;
        }
        if (_cgInput != null)
        {
            if (accept || cancel || key == JoyButton.Back) _cgInput(accept);
            return;
        }
        if (_bindingRow >= 0 && key is JoyButton.Start or JoyButton.Back)
        {
            CaptureBinding(new InputEventMouseButton { ButtonIndex = MouseButton.Right, Pressed = true });
            return;
        }
        if (CaptureBinding(button)) return;
        if (_bindingRow >= 0)
        {
            if (cancel) CaptureBinding(new InputEventMouseButton { ButtonIndex = MouseButton.Right, Pressed = true });
            return;
        }
        if (key == JoyButton.Start && _vm != null && !_menuOpen && !PadMenu.Alive(_padDialog))
        {
            PausePlayer();
            return;
        }
        if ((accept || cancel) && SkipOpening()) return;
        if (_moviePlaying)
        {
            if ((accept || cancel) && _movieSkippable) EndMovie();
            return;
        }
        if (key == JoyButton.Back && !_menuOpen && !PadMenu.Alive(_padDialog) && _vm != null &&
            !IsSystemScript(_vm.ScriptName) && !_ogInputOff)
        {
            _padChoice = _choiceBox.Visible ? _pad.Focus : null;
            ClosePadBar();
            OpenBacklog();
            return;
        }
        if (PadScope() is Control scope)
        {
            if (cancel || key == JoyButton.Back || (_padBar && IsButtonD(button)))
            {
                _pad.ClearFocus();
                if (scope == _padDialog) scope.QueueFree();
                else if (_menuOpen) CloseMenu();
                else if (_padBar) ClosePadBar();
                return;
            }
            if (accept)
            {
                _pad.Move(scope, Vector2I.Zero, 0, InitialPadFocus(scope));
                if (_padBar) ClosePadBar();
                if (scope == _choiceBox) _padChoice = null;
                _pad.Accept();
            }
            else if (key is JoyButton.LeftShoulder or JoyButton.RightShoulder)
                _pad.Move(scope, Vector2I.Zero, key == JoyButton.LeftShoulder ? -3 : 3);
            return;
        }
        if (_vm == null) return;
        if (_originalGame && _ogInputOff && OriginalBlockedInput(button)) return;
        if (_waitingButton)
        {
            if (!accept && !cancel) return;
            if (accept && _hoverButton < 0) PadNavigate(Vector2I.Zero, 0);
            if (OgSelecting) OriginalButtonInput(button);
            else if (cancel || _buttons.Contains(_hoverButton))
            {
                int picked = cancel ? -1 : _hoverButton;
                _waitingButton = false;
                SetHover(-1);
                _vm.Resume(ScriptValue.Of(picked));
            }
            return;
        }
        if (!IsSystemScript(_vm.ScriptName))
        {
            if (_windowHidden && (accept || cancel))
            {
                SetMessageHidden(false);
                return;
            }
            if ((accept || cancel) && (_autoMode || _skipMode || _skipToChoice))
            {
                SetAutoMode(false);
                SetSkipMode(false);
                return;
            }
            if (IsButtonD(button))
            {
                SetMessageHidden(false);
                SetAutoMode(false);
                SetSkipMode(false);
                _padBar = true;
                if (_mobile) _mobileRevealed = true;
                return;
            }
            if (IsButtonC(button))
            {
                if (_lastVoice.Length > 0) PlayVoice(_lastVoice);
                else NoVoiceNotice();
                return;
            }
            if (_waitingClick && key == JoyButton.LeftShoulder)
            {
                SetAutoMode(false);
                SetSkipMode(false);
                JumpToPreviousChoice();
                return;
            }
            if (_waitingClick && key == JoyButton.RightShoulder) SetAutoMode(!_autoMode);
            if (accept && _waitingClick && _typing)
            {
                TypingClick();
                return;
            }
        }
        if (accept || cancel) HandlePlayerInput(button);
    }
}
