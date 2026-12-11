using System;
using System.Collections.Generic;
using Godot;
using Nexas.Runtime;

namespace MajiRemake.Player;

/// <summary>
/// Screen effects the scenes use often: colour of the scene (fn 109), flashes (fn 179 / 180),
/// shakes of the screen (fn 181), a character (fn 243) or a layer (fn 309), and the 3-D
/// flip of a layer (fn 306). Times are 1/100 s, as everywhere in the scripts (the exe turns
/// them into frames as 3t/5 at 60 fps).
/// </summary>
public partial class ScenePlayer
{
    private Node2D _shaker = null!;
    private ColorRect _flash = null!;

    private sealed class Shake
    {
        public CanvasItem Target = null!;
        public double Left;
        public double Total;
        public float Amplitude;
        public Vector2 Applied;
    }

    private readonly List<Shake> _shakes = new();
    private readonly Random _random = new();

    /// <summary>Called from BuildUi: the shaker sits between the stage and the picture layers.</summary>
    private void BuildEffects()
    {
        _shaker = new Node2D();
        _stage.AddChild(_shaker);
        _stage.MoveChild(_shaker, _layers.GetIndex());
        _layers.Reparent(_shaker, false);

        // Flash colour: over pictures and characters, under the message window.
        _flash = new ColorRect { Size = Screen, ZIndex = 450, MouseFilter = MouseFilterEnum.Ignore, Color = new Color(1, 1, 1, 0) };
        _stage.AddChild(_flash);
    }

    /// <summary>fn 109 (visual.dat row, ...): the scene's colour, from the row's R, G, B.</summary>
    private void ScreenColor(int visual)
    {
        object[]? row = _game?.VisualRow(visual);
        if (row == null || row[0] is not int r || row[1] is not int g || row[2] is not int b)
        {
            return;
        }

        _layers.Modulate = new Color(r / 255f, g / 255f, b / 255f);
    }

    /// <summary>fn 180 / 179 (time, r, g, b, on): fades a colour in over the scene (on) or out.</summary>
    private BuiltinResult Flash(int time, int r, int g, int b, bool on)
    {
        var target = new Color(r / 255f, g / 255f, b / 255f, on ? 1 : 0);
        if (!on)
        {
            target = _flash.Color with { A = 0 };
        }

        Tween? tween = EffectTween(_flash, "color", time);
        if (tween == null)
        {
            _flash.Color = target;
            return BuiltinResult.Continue;
        }

        if (on && _flash.Color.A <= 0.001f)
        {
            _flash.Color = target with { A = 0 };
        }

        tween.TweenProperty(_flash, "color", target, time / 100.0);
        return BuiltinResult.Continue;
    }

    /// <summary>Starts shaking a node: amplitude in pixels for time/100 s, easing out.</summary>
    private BuiltinResult StartShake(CanvasItem? target, int time, float amplitude, bool wait)
    {
        if (target == null || time <= 0 || amplitude <= 0)
        {
            return BuiltinResult.Continue;
        }

        _shakes.RemoveAll(s =>
        {
            if (s.Target != target)
            {
                return false;
            }

            ApplyShake(s, Vector2.Zero);
            return true;
        });
        _shakes.Add(new Shake { Target = target, Left = time / 100.0, Total = time / 100.0, Amplitude = amplitude });
        if (wait)
        {
            Tween tween = CreateTween();
            tween.TweenInterval(time / 100.0);
            _waitTweens.Add(tween);
            _waitingEffects = true;
            return BuiltinResult.Wait;
        }

        return BuiltinResult.Continue;
    }

    private void UpdateShakes(double delta)
    {
        for (int i = _shakes.Count - 1; i >= 0; i--)
        {
            Shake shake = _shakes[i];
            if (!IsInstanceValid(shake.Target))
            {
                _shakes.RemoveAt(i);
                continue;
            }

            shake.Left -= delta;
            if (shake.Left <= 0)
            {
                ApplyShake(shake, Vector2.Zero);
                _shakes.RemoveAt(i);
                continue;
            }

            float strength = shake.Amplitude * (float)(shake.Left / shake.Total);
            var offset = new Vector2((float)(_random.NextDouble() * 2 - 1), (float)(_random.NextDouble() * 2 - 1)) * strength;
            ApplyShake(shake, offset);
        }
    }

    /// <summary>Moves a sprite's drawing offset (so tweens of its position are untouched).</summary>
    private static void ApplyShake(Shake shake, Vector2 offset)
    {
        switch (shake.Target)
        {
            case Sprite2D sprite:
                sprite.Offset += offset - shake.Applied;
                break;
            case Node2D node:
                node.Position += offset - shake.Applied;
                break;
        }

        shake.Applied = offset;
    }

    /// <summary>fn 306 (layer, time, x°, y°, ?, wait): turns a layer about its x / y axis.</summary>
    private BuiltinResult LayerFlip(int id, int time, int degreesX, int degreesY, int wait)
    {
        Sprite2D? sprite = Layer(id);
        if (sprite == null)
        {
            return BuiltinResult.Continue;
        }

        Vector2 baseScale = sprite.Scale.Abs();
        var target = new Vector2(
            baseScale.X * Mathf.Cos(Mathf.DegToRad(degreesY)),
            baseScale.Y * Mathf.Cos(Mathf.DegToRad(degreesX)));
        target = new Vector2(Mathf.Abs(target.X) < 0.001f ? 0.001f : target.X, Mathf.Abs(target.Y) < 0.001f ? 0.001f : target.Y);
        return Animate(sprite, "scale", target, time, wait);
    }
}
