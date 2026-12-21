using System;
using System.Collections.Generic;
using System.IO;
using Godot;
using MajikoiRPlus.Game;

namespace MajikoiRPlus.Player;

// Fork: fuente del texto en inglés y español (serie A y S). Como el original, "Font Type" abre una
// ventana con las fuentes instaladas; las flechas cambian a la anterior/siguiente sin abrirla. El
// original japonés solo lista fuentes Shift-JIS; aquí, en inglés y español, se listan las que NO son
// japonesas, más GrisaiaCustom (hecha sobre el japonés, por compatibilidad), que es la de por defecto.
// En japonés no cambia nada.
public partial class ScenePlayer
{
    private const string GrisaiaName = "GrisaiaCustom";
    private static List<string>? _latinFonts;
    private Font? _userFont;
    private string _userFontName = "";

    private bool CanPickFont => UseGrisaia && AStyleText;

    private string ChosenFontName => CanPickFont && _system.MessageFontName.Length > 0 ? _system.MessageFontName : GrisaiaName;

    private Font? UserFont
    {
        get
        {
            string name = ChosenFontName;
            if (!CanPickFont || name == GrisaiaName)
            {
                return null;
            }

            if (_userFont != null && _userFontName == name)
            {
                return _userFont;
            }

            _userFont = PickerFont(name);
            _userFontName = name;
            Trace($"## message font: {name} (del sistema)");
            return _userFont;
        }
    }

    private Font PickerFont(string name)
    {
        if (name == GrisaiaName && GrisaiaFont is Font grisaia)
        {
            return grisaia;
        }

        var font = new SystemFont { FontNames = new[] { name }, Antialiasing = TextServer.FontAntialiasing.Gray };
        var fallbacks = new Godot.Collections.Array<Font>();
        if (GrisaiaFont is Font backup)
        {
            fallbacks.Add(backup);
        }

        fallbacks.Add(_font);
        font.Fallbacks = fallbacks;
        return font;
    }

    private static List<string> LatinFonts()
    {
        if (_latinFonts != null)
        {
            return _latinFonts;
        }

        var names = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string name in OS.GetSystemFonts())
        {
            if (name.Length == 0 || name.StartsWith('@') || name == GrisaiaName || names.Contains(name))
            {
                continue;
            }

            string path = OS.GetSystemFontPath(name);
            if (path.Length > 0 && !IsJapaneseFont(path))
            {
                names.Add(name);
            }
        }

        _latinFonts = new List<string> { GrisaiaName };
        _latinFonts.AddRange(names);
        return _latinFonts;
    }

    // Japonesa = la tabla OS/2 marca la página de códigos JIS (bit 17 de ulCodePageRange1), que es
    // lo que usa Windows para listar fuentes Shift-JIS. Solo se lee la cabecera del archivo.
    private static bool IsJapaneseFont(string path)
    {
        try
        {
            using FileStream stream = File.OpenRead(path);
            var reader = new BinaryReader(stream);
            uint U32() => (uint)(reader.ReadByte() << 24 | reader.ReadByte() << 16 | reader.ReadByte() << 8 | reader.ReadByte());
            int U16() => reader.ReadByte() << 8 | reader.ReadByte();
            uint tag = U32();
            if (tag == 0x74746366)
            {
                U32();
                if (U32() == 0)
                {
                    return false;
                }

                stream.Position = U32();
                U32();
            }

            int tables = U16();
            stream.Position += 6;
            for (int i = 0; i < tables; i++)
            {
                uint name = U32();
                U32();
                uint offset = U32();
                uint length = U32();
                if (name != 0x4F532F32)
                {
                    continue;
                }

                stream.Position = offset;
                if (U16() < 1 || length < 86)
                {
                    return false;
                }

                stream.Position = offset + 78;
                return (U32() & (1u << 17)) != 0;
            }
        }
        catch (Exception)
        {
        }

        return false;
    }

    private void SetMessageFont(string name, Action refresh)
    {
        _system.MessageFontName = name == GrisaiaName ? "" : name;
        MarkSystemDirty();
        _userFont = null;
        _aFonts.Clear();
        RefreshALook();
        refresh();
    }

    private void StepMessageFont(int step, Action refresh)
    {
        List<string> fonts = LatinFonts();
        int at = Math.Max(0, fonts.IndexOf(ChosenFontName));
        SetMessageFont(fonts[(at + step + fonts.Count) % fonts.Count], refresh);
    }

    private static void OnLeftClick(Control control, Action action)
    {
        control.MouseFilter = Control.MouseFilterEnum.Stop;
        control.MouseDefaultCursorShape = Control.CursorShape.PointingHand;
        control.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
            {
                control.AcceptEvent();
                action();
            }
        };
    }

    private Window? _fontPicker;

    private void OpenFontPicker(Action refresh)
    {
        if (_fontPicker != null && GodotObject.IsInstanceValid(_fontPicker))
        {
            _fontPicker.GrabFocus();
            return;
        }

        bool spanish = _system.Language == LanguagePacks.Spanish;
        List<string> fonts = LatinFonts();
        string selected = ChosenFontName;
        var window = new Window
        {
            Title = spanish ? "Selección de fuente" : "Font selection",
            Size = new Vector2I(460, 620),
            MinSize = new Vector2I(320, 320),
            ForceNative = true,
            Transient = true,
            Exclusive = true,
        };
        _fontPicker = window;

        var background = new Panel();
        background.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        background.AddThemeStyleboxOverride("panel", new StyleBoxFlat { BgColor = new Color(0.95f, 0.96f, 0.98f) });
        window.AddChild(background);

        var margin = new MarginContainer();
        margin.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        foreach (string side in new[] { "left", "right", "top", "bottom" })
        {
            margin.AddThemeConstantOverride("margin_" + side, 8);
        }

        window.AddChild(margin);
        var column = new VBoxContainer();
        column.AddThemeConstantOverride("separation", 6);
        margin.AddChild(column);

        Font uiFont = ConfigFont;
        var search = new LineEdit { PlaceholderText = spanish ? "Buscar…" : "Search…", ClearButtonEnabled = true };
        search.AddThemeFontOverride("font", uiFont);
        search.AddThemeFontSizeOverride("font_size", 15);
        column.AddChild(search);

        var scroll = new ScrollContainer { SizeFlagsVertical = Control.SizeFlags.ExpandFill, HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        scroll.AddThemeStyleboxOverride("panel", new StyleBoxFlat
        {
            BgColor = Colors.White, BorderColor = new Color(0.7f, 0.74f, 0.8f),
            BorderWidthLeft = 1, BorderWidthRight = 1, BorderWidthTop = 1, BorderWidthBottom = 1,
        });
        column.AddChild(scroll);
        var list = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        list.AddThemeConstantOverride("separation", 0);
        scroll.AddChild(list);

        void Accept()
        {
            window.QueueFree();
            if (selected != ChosenFontName)
            {
                SetMessageFont(selected, refresh);
            }
        }

        var group = new ButtonGroup();
        var normal = new StyleBoxFlat { BgColor = new Color(1, 1, 1, 0), ContentMarginLeft = 8, ContentMarginTop = 2, ContentMarginBottom = 2 };
        var hover = new StyleBoxFlat { BgColor = new Color(0.9f, 0.93f, 0.98f), ContentMarginLeft = 8, ContentMarginTop = 2, ContentMarginBottom = 2 };
        var chosen = new StyleBoxFlat { BgColor = new Color(0.78f, 0.86f, 0.98f), ContentMarginLeft = 8, ContentMarginTop = 2, ContentMarginBottom = 2 };
        var buttons = new List<Button>();
        Button? current = null;
        foreach (string name in fonts)
        {
            string font = name;
            var button = new Button
            {
                Text = name, ToggleMode = true, ButtonGroup = group, Alignment = HorizontalAlignment.Left,
                ClipText = true, FocusMode = Control.FocusModeEnum.None, CustomMinimumSize = new Vector2(0, 34),
                ButtonPressed = name == selected,
            };
            button.AddThemeFontOverride("font", uiFont);
            button.AddThemeFontSizeOverride("font_size", 22);
            foreach (string state in new[] { "font_color", "font_hover_color", "font_pressed_color", "font_hover_pressed_color", "font_focus_color" })
            {
                button.AddThemeColorOverride(state, new Color(0.08f, 0.08f, 0.1f));
            }

            button.AddThemeStyleboxOverride("normal", normal);
            button.AddThemeStyleboxOverride("hover", hover);
            button.AddThemeStyleboxOverride("pressed", chosen);
            button.AddThemeStyleboxOverride("hover_pressed", chosen);
            button.Toggled += on =>
            {
                if (on)
                {
                    selected = font;
                }
            };
            button.GuiInput += @event =>
            {
                if (@event is InputEventMouseButton { Pressed: true, DoubleClick: true, ButtonIndex: MouseButton.Left })
                {
                    selected = font;
                    Accept();
                }
            };
            list.AddChild(button);
            buttons.Add(button);
            if (name == selected)
            {
                current = button;
            }
        }

        search.TextChanged += text =>
        {
            foreach (Button button in buttons)
            {
                button.Visible = text.Length == 0 || button.Text.Contains(text, StringComparison.OrdinalIgnoreCase);
            }
        };

        var bottom = new HBoxContainer();
        bottom.AddThemeConstantOverride("separation", 6);
        column.AddChild(bottom);
        var note = new Label
        {
            Text = spanish ? "※Algunas fuentes pueden no verse bien" : "※Some fonts may not display correctly",
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, VerticalAlignment = VerticalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
        };
        note.AddThemeFontOverride("font", uiFont);
        note.AddThemeFontSizeOverride("font_size", 12);
        note.AddThemeColorOverride("font_color", new Color(0.3f, 0.3f, 0.35f));
        bottom.AddChild(note);
        var ok = new Button { Text = spanish ? "Aceptar" : "OK", CustomMinimumSize = new Vector2(90, 30) };
        var cancel = new Button { Text = spanish ? "Cancelar" : "Cancel", CustomMinimumSize = new Vector2(90, 30) };
        foreach (Button button in new[] { ok, cancel })
        {
            button.AddThemeFontOverride("font", uiFont);
            button.AddThemeFontSizeOverride("font_size", 14);
            bottom.AddChild(button);
        }

        ok.Pressed += Accept;
        cancel.Pressed += () => window.QueueFree();
        window.CloseRequested += () => window.QueueFree();
        window.WindowInput += @event =>
        {
            if (@event is InputEventKey { Pressed: true } key)
            {
                if (key.Keycode is Key.Enter or Key.KpEnter)
                {
                    Accept();
                }
                else if (key.Keycode == Key.Escape)
                {
                    window.QueueFree();
                }
            }
        };

        AddChild(window);
        Window main = GetWindow();
        window.Position = main.Position + (main.Size - window.Size) / 2;
        window.Show();
        search.GrabFocus();
        if (current != null)
        {
            Callable.From(() => scroll.EnsureControlVisible(current)).CallDeferred();
        }

        // Cada nombre se escribe con su propia fuente, como el original; se cargan unas pocas por
        // fotograma para que la ventana abra al instante aunque haya cientos.
        int next = 0;
        void Feed()
        {
            if (!GodotObject.IsInstanceValid(window) || !window.IsInsideTree())
            {
                return;
            }

            for (int count = 0; count < 12 && next < buttons.Count; count++, next++)
            {
                buttons[next].AddThemeFontOverride("font", PickerFont(fonts[next]));
            }

            if (next < buttons.Count)
            {
                window.GetTree().CreateTimer(0).Timeout += Feed;
            }
        }

        Feed();
    }
}
