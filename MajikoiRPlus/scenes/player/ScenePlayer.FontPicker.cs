using System;
using System.Collections.Generic;
using System.IO;
using Godot;
using MajikoiRPlus.Game;

namespace MajikoiRPlus.Player;

// Fork: fuente del texto (serie A y S). Como el original, "Font Type" abre una ventana con las fuentes
// disponibles y las flechas pasan a la anterior/siguiente sin abrirla.
// - Japonés: como el original, solo fuentes japonesas (Shift-JIS); por defecto, la del juego.
// - Inglés y español: las que NO son japonesas, más GrisaiaCustom (hecha sobre el japonés, por
//   compatibilidad), que es la de por defecto.
// Además de las instaladas se leen los .ttf/.otf/.ttc de una carpeta "fonts" (junto a los .pac del
// juego, junto al ejecutable o en user://fonts). En Android es la forma de usar fuentes propias, porque
// el sistema trae muy pocas y no deja instalar más. Cada idioma guarda su elección por separado.
public partial class ScenePlayer
{
    private const string GrisaiaName = "GrisaiaCustom";
    private static List<string>? _latinFonts;
    private static List<string>? _japaneseFonts;
    private static readonly Dictionary<string, string> FolderFonts = new(StringComparer.OrdinalIgnoreCase);
    private Font? _userFont;
    private string _userFontName = "";

    private bool CanPickFont => AStyleText;

    private bool JapaneseFonts => !UseGrisaia;

    private string JapaneseDefaultName =>
        _game?.SystemTable?.Rows.Count > 0 && _game.SystemTable.Rows[0].Length > 163 &&
        _game.SystemTable.Rows[0][163] is string own && own.Length > 0 ? own : "MS Gothic";

    private string DefaultFontName => JapaneseFonts ? JapaneseDefaultName : GrisaiaName;

    private string StoredFontName => JapaneseFonts ? _system.MessageFontNameJa : _system.MessageFontName;

    private string ChosenFontName => CanPickFont && StoredFontName.Length > 0 ? StoredFontName : DefaultFontName;

    private Font? UserFont
    {
        get
        {
            string name = ChosenFontName;
            if (!CanPickFont || name == DefaultFontName)
            {
                return null;
            }

            if (_userFont != null && _userFontName == name)
            {
                return _userFont;
            }

            _userFont = PickerFont(name);
            _userFontName = name;
            Trace($"## message font: {name}");
            return _userFont;
        }
    }

    private Font PickerFont(string name)
    {
        if (name == GrisaiaName && GrisaiaFont is Font grisaia)
        {
            return grisaia;
        }

        if (JapaneseFonts && name == JapaneseDefaultName)
        {
            return _font;
        }

        Font font;
        if (FolderFonts.TryGetValue(name, out string? path))
        {
            var file = new FontFile { Antialiasing = TextServer.FontAntialiasing.Gray };
            font = file.LoadDynamicFont(path) == Error.Ok ? file : _font;
            if (font != file)
            {
                return font;
            }
        }
        else
        {
            font = new SystemFont { FontNames = new[] { name }, Antialiasing = TextServer.FontAntialiasing.Gray };
        }

        var fallbacks = new Godot.Collections.Array<Font>();
        if (!JapaneseFonts && GrisaiaFont is Font backup)
        {
            fallbacks.Add(backup);
        }

        fallbacks.Add(_font);
        font.Fallbacks = fallbacks;
        return font;
    }

    private IEnumerable<string> FontFolders()
    {
        if (_game?.Files.GameDirectory is string game && game.Length > 0)
        {
            yield return System.IO.Path.Combine(game, "fonts");
        }

        yield return System.IO.Path.Combine(System.IO.Path.GetDirectoryName(OS.GetExecutablePath()) ?? "", "fonts");
        yield return ProjectSettings.GlobalizePath("user://fonts");
    }

    private List<string> FontList()
    {
        if ((JapaneseFonts ? _japaneseFonts : _latinFonts) is List<string> cached)
        {
            return cached;
        }

        var latin = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        var japanese = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string name in OS.GetSystemFonts())
        {
            if (name.Length == 0 || name.StartsWith('@') || name == GrisaiaName)
            {
                continue;
            }

            string path = OS.GetSystemFontPath(name);
            if (path.Length > 0)
            {
                (IsJapaneseFont(path) ? japanese : latin).Add(name);
            }
        }

        foreach (string folder in FontFolders())
        {
            if (!Directory.Exists(folder))
            {
                continue;
            }

            foreach (string path in Directory.EnumerateFiles(folder))
            {
                string extension = System.IO.Path.GetExtension(path).ToLowerInvariant();
                string name = System.IO.Path.GetFileNameWithoutExtension(path);
                if (extension is not (".ttf" or ".otf" or ".ttc") || name == GrisaiaName || FolderFonts.ContainsKey(name))
                {
                    continue;
                }

                FolderFonts[name] = path;
                (IsJapaneseFont(path) ? japanese : latin).Add(name);
            }
        }

        _latinFonts = new List<string> { GrisaiaName };
        _latinFonts.AddRange(latin);
        _japaneseFonts = new List<string> { JapaneseDefaultName };
        japanese.Remove(JapaneseDefaultName);
        _japaneseFonts.AddRange(japanese);
        Trace($"## fuentes: {_latinFonts.Count} latinas, {_japaneseFonts.Count} japonesas, {FolderFonts.Count} de carpeta");
        return JapaneseFonts ? _japaneseFonts : _latinFonts;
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
        string stored = name == DefaultFontName ? "" : name;
        if (JapaneseFonts)
        {
            _system.MessageFontNameJa = stored;
        }
        else
        {
            _system.MessageFontName = stored;
        }

        MarkSystemDirty();
        _userFont = null;
        _aFonts.Clear();
        RefreshALook();
        refresh();
    }

    private void StepMessageFont(int step, Action refresh)
    {
        List<string> fonts = FontList();
        int at = Math.Max(0, fonts.IndexOf(ChosenFontName));
        SetMessageFont(fonts[(at + step + fonts.Count) % fonts.Count], refresh);
    }

    private static void OnLeftClick(Control control, Action action)
    {
        control.MouseFilter = Control.MouseFilterEnum.Stop;
        control.MouseDefaultCursorShape = Control.CursorShape.PointingHand;
        control.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } or InputEventScreenTouch { Pressed: true })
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

        string language = _system.Language;
        string Text(string ja, string en, string es) =>
            language == LanguagePacks.Spanish ? es : language == LanguagePacks.English ? en : ja;
        List<string> fonts = FontList();
        string selected = ChosenFontName;
        var window = new Window
        {
            Title = Text("フォント選択", "Font selection", "Selección de fuente"),
            Size = new Vector2I(460, 620),
            MinSize = new Vector2I(320, 320),
            ForceNative = !_mobile,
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
        var search = new LineEdit { PlaceholderText = Text("検索…", "Search…", "Buscar…"), ClearButtonEnabled = true };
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
        StyleBoxFlat Row(Color color) => new() { BgColor = color, ContentMarginLeft = 8, ContentMarginTop = 2, ContentMarginBottom = 2 };
        StyleBoxFlat normal = Row(new Color(1, 1, 1, 0)), hover = Row(new Color(0.9f, 0.93f, 0.98f)), chosen = Row(new Color(0.78f, 0.86f, 0.98f));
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
            Text = Text("※フォントによっては正常に表示されない場合があります", "※Some fonts may not display correctly", "※Algunas fuentes pueden no verse bien"),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, VerticalAlignment = VerticalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
        };
        note.AddThemeFontOverride("font", uiFont);
        note.AddThemeFontSizeOverride("font_size", 12);
        note.AddThemeColorOverride("font_color", new Color(0.3f, 0.3f, 0.35f));
        bottom.AddChild(note);
        var ok = new Button { Text = Text("決定", "OK", "Aceptar"), CustomMinimumSize = new Vector2(90, 30) };
        var cancel = new Button { Text = Text("キャンセル", "Cancel", "Cancelar"), CustomMinimumSize = new Vector2(90, 30) };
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
        if (_mobile)
        {
            window.Size = main.Size * 9 / 10;
            window.Position = (main.Size - window.Size) / 2;
        }
        else
        {
            window.Position = main.Position + (main.Size - window.Size) / 2;
        }

        window.Show();
        if (!_mobile)
        {
            search.GrabFocus();
        }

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
