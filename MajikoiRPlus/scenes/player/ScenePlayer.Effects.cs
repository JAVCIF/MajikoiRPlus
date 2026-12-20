using System;
using System.Collections.Generic;
using Godot;
using Nexas.Runtime;

namespace MajikoiRPlus.Player;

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

    private void BuildEffects()
    {
        _shaker = new Node2D();
        _stage.AddChild(_shaker);
        _stage.MoveChild(_shaker, _layers.GetIndex());
        _layers.Reparent(_shaker, false);

        // Fork: ScreenTintB suma un color a la pantalla (255,255,255 = destello blanco; 0,0,0 = nada).
        _flash = new ColorRect
        {
            Size = Screen, ZIndex = 450, MouseFilter = MouseFilterEnum.Ignore, Color = new Color(0, 0, 0, 1),
            Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add },
        };
        _stage.AddChild(_flash);
    }

    private const int VisualBackground = -3;

    private void ScreenColor(int visual)
    {
        object[]? row = _game?.VisualRow(visual);
        if (row == null || row[0] is not int r || row[1] is not int g || row[2] is not int b)
        {
            return;
        }

        LayerLoadImage(VisualBackground, VisualPrefix + visual, (int)row[3], (int)row[4], 0);
        MarkVisualSeen(visual);
        _layers.Modulate = new Color(r / 255f, g / 255f, b / 255f);
    }

    // Fork: el último argumento es "esperar", no "encender": ScreenTintB(10, 255,255,255, 1) sube a
    // blanco y espera; ScreenTintB(10, 0,0,0, 0) vuelve. Antes el segundo cortaba al primero al instante.
    private BuiltinResult Flash(int time, int r, int g, int b, bool wait)
    {
        var target = new Color(r / 255f, g / 255f, b / 255f, 1);
        Tween? tween = EffectTween(_flash, "color", time);
        if (tween == null)
        {
            _flash.Color = target;
            return BuiltinResult.Continue;
        }

        tween.TweenProperty(_flash, "color", target, time / 100.0);
        if (wait)
        {
            _waitTweens.Add(tween);
            _waitingEffects = true;
            return BuiltinResult.Wait;
        }

        return BuiltinResult.Continue;
    }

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
