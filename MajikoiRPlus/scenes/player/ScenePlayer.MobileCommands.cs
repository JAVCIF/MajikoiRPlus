using System;
using System.Collections.Generic;
using Godot;
using MajikoiRPlus.Game;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private enum CommandIcon
    {
        Save, Load, QuickSave, QuickLoad, Config, Previous, History,
        Auto, Skip, Next, Voice, Hide, Back, Pin
    }

    private readonly Dictionary<(int Width, bool Selected), Texture2D> _commandFrames = new();

    private static Texture2D CommandTexture(string svg)
    {
        using var image = new Image();
        image.LoadSvgFromString(svg);
        image.GenerateMipmaps();
        return ImageTexture.CreateFromImage(image);
    }

    private static Texture2D CommandSymbol(CommandIcon icon)
    {
        string path = icon switch
        {
            CommandIcon.Save => "M4 3h12l5 5v12a1 1 0 0 1-1 1H4a1 1 0 0 1-1-1V4a1 1 0 0 1 1-1ZM8 3v6h7V3M7 21v-7h10v7",
            CommandIcon.Load => "M3 19V5a1 1 0 0 1 1-1h5l3 3h7a1 1 0 0 1 1 1v3M3 19l3-8h16l-3 9H4Z",
            CommandIcon.QuickSave => "M4 14v5a1 1 0 0 0 1 1h14a1 1 0 0 0 1-1v-5M12 3v12m-5-5 5 5 5-5",
            CommandIcon.QuickLoad => "M4 14v5a1 1 0 0 0 1 1h14a1 1 0 0 0 1-1v-5M12 15V3M7 8l5-5 5 5",
            CommandIcon.Config => "M3 6h4m4 0h10M3 12h10m4 0h4M3 18h4m4 0h10M7 6a2 2 0 1 0 4 0 2 2 0 1 0-4 0M13 12a2 2 0 1 0 4 0 2 2 0 1 0-4 0M7 18a2 2 0 1 0 4 0 2 2 0 1 0-4 0",
            CommandIcon.Previous => "M5 4v16M19 5 9 12l10 7Z",
            CommandIcon.History => "M3 12a9 9 0 1 1 2 6M3 6v6h5M12 7v5l3 2",
            CommandIcon.Auto => "M6 4v16l13-8Z",
            CommandIcon.Skip => "M3 5v14l9-7ZM12 5v14l9-7Z",
            CommandIcon.Next => "M19 4v16M5 5l10 7-10 7Z",
            CommandIcon.Voice => "M3 9h4l5-4v14l-5-4H3ZM16 9a5 5 0 0 1 0 6M19 6a9 9 0 0 1 0 12",
            CommandIcon.Hide => "M3 3l18 18M9 6a11 11 0 0 1 13 6l-3 4M5 8l-3 4q5 9 14 6M10 10a3 3 0 0 0 4 4",
            CommandIcon.Back => "M10 5l-7 7 7 7M3 12h18",
            CommandIcon.Pin => "M8 3h8M9 3v6l-4 5v1h14v-1l-4-5V3M12 15v6",
            _ => throw new ArgumentOutOfRangeException(nameof(icon)),
        };
        return CommandTexture($"<svg xmlns='http://www.w3.org/2000/svg' width='192' height='192' viewBox='0 0 24 24'><path d='{path}' stroke='white' stroke-width='1.9' stroke-linejoin='round' stroke-linecap='round' fill='none'/></svg>");
    }

    private Texture2D CommandFrame(float ratio, bool selected)
    {
        int width = Math.Clamp(Mathf.RoundToInt(ratio * 20) * 5, 100, 460);
        if (_commandFrames.TryGetValue((width, selected), out var cached))
        {
            return cached;
        }

        var (top, middle, bottom, rim) = selected ? ("fff6d0", "ffd371", "f4a142", "ffcb69")
            : _originalGame ? ("fffef0", "c8f3e7", "74cabb", "63afa7")
            : _a1Game ? ("fffdf6", "f4ead5", "d8c8a9", "b89f6d")
            : ("f5fdff", "d1ecff", "8cbce8", "93bce6");
        int corner = _originalGame ? 30 : _a1Game ? 12 : 17;
        string svg = $"""
            <svg xmlns="http://www.w3.org/2000/svg" width="{width * 2}" height="200" viewBox="0 0 {width} 100">
              <defs>
                <linearGradient id="face" x2="0" y2="1">
                  <stop stop-color="#{top}"/><stop offset=".54" stop-color="#{middle}"/><stop offset="1" stop-color="#{bottom}"/>
                </linearGradient>
                <linearGradient id="edge" x2="0" y2="1">
                  <stop stop-color="#ffffff"/><stop offset=".35" stop-color="#{rim}"/><stop offset="1" stop-color="#{rim}"/>
                </linearGradient>
              </defs>
              <rect x="1" y="1" width="{width - 2}" height="98" rx="{corner}" fill="url(#edge)"/>
              <rect x="3" y="3" width="{width - 6}" height="94" rx="{corner - 2}" fill="#{PhoneInk.ToHtml(false)}"/>
              <rect x="5" y="5" width="{width - 10}" height="89" rx="{corner - 4}" fill="url(#face)" stroke="#{top}" stroke-width="1.4"/>
            </svg>
            """;
        return _commandFrames[(width, selected)] = CommandTexture(svg);
    }

    private Button CommandButton(CommandIcon icon, string caption)
    {
        var button = new Button
        {
            FocusMode = FocusModeEnum.None,
            MouseFilter = MouseFilterEnum.Ignore,
            ToggleMode = true,
            TooltipText = caption,
            ClipContents = true,
            TextureFilter = TextureFilterEnum.LinearWithMipmaps,
        };
        var empty = new StyleBoxEmpty();
        foreach (string state in new[] { "normal", "pressed", "hover", "hover_pressed", "disabled", "focus" })
        {
            button.AddThemeStyleboxOverride(state, empty);
        }

        Texture2D symbol = CommandSymbol(icon);
        Font font = _system.Language == LanguagePacks.Japanese ? JapaneseUiFont : PhoneSettingsFont;
        button.Draw += () =>
        {
            Vector2 size = button.Size;
            if (size.X < 1 || size.Y < 1)
            {
                return;
            }

            bool active = button.ButtonPressed;
            float ratio = size.X / size.Y;
            button.DrawTextureRect(CommandFrame(ratio, active), new Rect2(Vector2.Zero, size), false);
            Color ink = active ? new Color("683410") : PhoneInk;
            bool pin = icon == CommandIcon.Pin;
            bool wide = ratio >= 2.25f;
            float side = Mathf.Round(size.Y * (pin ? 0.58f : wide ? 0.40f : 0.37f));
            Vector2 centre = pin ? size * 0.5f : wide ? new Vector2(size.X * 0.17f, size.Y * 0.49f) : new Vector2(size.X * 0.5f, size.Y * 0.32f);
            button.DrawTextureRect(symbol, new Rect2((centre - Vector2.One * side / 2).Round(), Vector2.One * side), false, ink);
            if (pin)
            {
                return;
            }

            float available = size.X * (wide ? 0.62f : 0.88f);
            int points = Math.Max(8, Mathf.RoundToInt(size.Y * (wide ? 0.28f : 0.245f)));
            float measured = font.GetStringSize(caption, fontSize: points).X;
            if (measured > available)
            {
                points = Math.Max(7, Mathf.FloorToInt(points * available / measured));
            }

            float x = wide ? size.X * 0.29f : 0;
            float y = size.Y * (wide ? 0.48f : 0.71f) + (font.GetAscent(points) - font.GetDescent(points)) * 0.5f;
            button.DrawString(font, new Vector2(x, y).Round(), caption, wide ? HorizontalAlignment.Left : HorizontalAlignment.Center,
                wide ? available : size.X, points, ink);
        };
        return button;
    }
}
