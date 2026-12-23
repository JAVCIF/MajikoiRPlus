using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Godot;
using MajikoiRPlus.Game;
using Nexas.Runtime;

namespace MajikoiRPlus.Player;

// Fork (Majikoi R+): texto de la serie A reproducido como el motor original.
// Medidas tomadas de capturas de Majikoi! A-4 en inglés (ventana 800×600):
//   · letra de 22 px, área de texto de 576 px (system.dat), una línea cada 34 px;
//   · si una línea no cabe, el mensaje entero se estrecha en horizontal (no se achica la letra);
//   · sangría colgante de una celda completa tras 「 『 （;
//   · nombre alineado a la izquierda con el texto;
//   · renglones (claro + oscuro) bajo cada línea, de x 170 a 756.
// Modo de texto libre (ShowMessage con modo 112, p. ej. la carta de A-4): texto centrado
// en pantalla, sin ventana ni nombre, con el tamaño indicado por @sNN.
public partial class ScenePlayer
{
    // Versión del fork: sale en la primera línea del trace para saber con qué build se generó.
    private const string ForkBuild = "2026-12-21 #164 (al día con upstream: guardados sin límite, Spark y Shakadou)";

    private const int FreeTextMode = 112;
    private const float ATextWidth = 576f;
    private const float ALinePitch = 34f;
    private const float AMinCondense = 0.7f;
    // Altura del texto desde el borde superior de la ventana: el 34 de system.dat más 9 px
    // medidos en capturas, para que cada línea quede apoyada sobre su renglón.
    private const float ATextTop = 43f;
    private static readonly float[] ARuleOffsets = { 70f, 104f, 138f };
    private const int ARuleMax = 6;
    private const float ALineFirstRule = 27f; // el primer renglón queda 27 px bajo el inicio del texto
    private const float ARuleLeft = 170f;
    private const float ARuleRight = 756f;
    private static readonly Color ARuleLight = new(1f, 0.988f, 0.808f);
    private static readonly Color ARuleDark = new(0.475f, 0.459f, 0.416f);
    private static readonly Regex FreeTextSize = new(@"^@s(\d{2})", RegexOptions.Compiled);
    private static readonly Regex BacklogSizeTag = new(@"@s(\d{2})\d{2}", RegexOptions.Compiled);
    private static readonly Regex ASizeTag = new(@"@s(\d{2})(\d{2})", RegexOptions.Compiled);

    // ── Escritura segura (fork) ──────────────────────────────────────────────────────────
    // Se escribe a un .tmp y se reemplaza el original dejando una copia .bak, para que un
    // cierre a mitad de escritura no deje system.json o un slot corruptos.
    private static void WriteTextSafely(string godotPath, string content)
    {
        string path = ProjectSettings.GlobalizePath(godotPath);
        string temp = path + ".tmp";
        System.IO.File.WriteAllText(temp, content);
        if (System.IO.File.Exists(path))
        {
            System.IO.File.Replace(temp, path, path + ".bak", ignoreMetadataErrors: true);
        }
        else
        {
            System.IO.File.Move(temp, path);
        }
    }

    private bool TryLoadSystemBackup()
    {
        string backup = ProjectSettings.GlobalizePath(SystemFile) + ".bak";
        try
        {
            if (!System.IO.File.Exists(backup))
            {
                return false;
            }

            SystemData? data = System.Text.Json.JsonSerializer.Deserialize(System.IO.File.ReadAllText(backup), SaveJson.Default.SystemData);
            if (data == null)
            {
                return false;
            }

            _system = data;
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    // ── Cara en el cuadro de diálogo (fork) ──────────────────────────────────────────────
    // ShowMessage(modo, cara, ...) trae el id de stand de la cara; -1/-2 = sin cara.
    // Posición relativa a la ventana: la misma convención que usa el OG (-24, -46).
    // Fork: desplazamiento del rostro respecto a la caja; ApplyA1Layout lo lee de system.dat
    // (en la SE: -10, -35). El -24, -46 fijo de antes era el del Majikoi original.
    private static Vector2 AFaceOffset = new(-10, -35);
    private Sprite2D? _aFace;
    private int _aFaceStand = -1;
    private readonly System.Collections.Generic.Dictionary<int, ImageTexture?> _aFaceTextures = new();

    private void ShowAFace(int face)
    {
        _aFaceStand = face;
        RememberFace(face);
        if (!AStyleText || face < 0 || _game == null)
        {
            if (_aFace != null)
            {
                _aFace.Visible = false;
            }

            return;
        }

        if (!_aFaceTextures.TryGetValue(face, out ImageTexture? texture))
        {
            Image? image = _game.LoadFace(face);
            texture = image != null ? ImageTexture.CreateFromImage(image) : null;
            _aFaceTextures[face] = texture;
            string faceName = _game.Stands != null && face < _game.Stands.Rows.Count ? _game.Stands.Rows[face][2]?.ToString() ?? "" : "(fila fuera de Stand.dat)";
            Trace(texture != null ? $"## cara {face}: {image!.GetWidth()}x{image.GetHeight()} ({faceName})" : $"## cara {face}: sin imagen ({faceName})");
        }

        if (_aFace == null)
        {
            _aFace = new Sprite2D { Centered = false, ZIndex = 1 };
            _stage.AddChild(_aFace);
            // Como en el original: las caras anchas (335 px de Ukita) quedan debajo del texto y el
            // nombre, que van en el mismo ZIndex pero se dibujan después.
            _stage.MoveChild(_aFace, Math.Min(_messageText.GetIndex(), _nameText.GetIndex()));
        }

        _aFace.Texture = texture;
        _aFace.Position = _window.Position + AFaceOffset;
        _aFace.Visible = texture != null && _window.Visible && !_freeText;
    }

    private static readonly Regex VoiceCharacter = new(@"@v(S\d{3})_", RegexOptions.Compiled);

    // Serie A: el script pasa la stand en pantalla también en narración y en líneas de otro personaje
    // ("I also waved my hand." con la de Benkei). El original solo pone la cara si es de quien habla.
    private int FaceForSpeaker(int face, string raw)
    {
        if (face < 0 || !AStyleText || SStyleGame || _game?.Stands == null || face >= _game.Stands.Rows.Count)
        {
            return face;
        }

        if (_speakerKey.Length == 0)
        {
            return -1;
        }

        string faceName = _game.Stands.Rows[face].Length > 2 ? _game.Stands.Rows[face][2]?.ToString() ?? "" : "";
        Match faceCode = FaceCharacter.Match(faceName);
        string? speaker = SpeakerCode(raw);
        return faceCode.Success && speaker != null && !faceCode.Groups[1].Value.Equals(speaker, StringComparison.OrdinalIgnoreCase) ? -1 : face;
    }

    private static readonly Regex FaceCharacter = new(@"_(S\d{3})_", RegexOptions.Compiled);

    // Código del personaje que habla (S065…): por la voz o, sin voz, por su nombre en Char.dat.
    private string? SpeakerCode(string raw)
    {
        Match voice = VoiceCharacter.Match(raw);
        if (voice.Success)
        {
            return voice.Groups[1].Value;
        }

        if (_game?.Characters is not { } characters)
        {
            return null;
        }

        string? original = BaseImageName(_speakerKey);
        for (int i = 0; i < characters.Rows.Count; i++)
        {
            if (characters.Rows[i].Length > 0 && characters.Rows[i][0] is string name &&
                (name == _speakerKey || (original != null && name == original)))
            {
                return $"S{i:000}";
            }
        }

        return null;
    }

    // Fork: ShowMessage con rostro -1 (p. ej. las líneas con 120, -1 de la SE): el original pone el
    // rostro del personaje que habla si su stand está en pantalla. El personaje sale del código de la
    // voz (@vS067_...) y la stand es la que tiene un rostro F_S067_... en Stand.dat.
    private int SpeakerFace(string raw)
    {
        Match voice = VoiceCharacter.Match(raw);
        if (!voice.Success || _game?.Stands == null)
        {
            return -1;
        }

        string key = "_" + voice.Groups[1].Value + "_";
        int found = -1;
        foreach (var (_, standId) in _standIds)
        {
            if (standId >= 0 && standId < _game.Stands.Rows.Count &&
                (_game.Stands.Rows[standId][2]?.ToString() ?? "").Contains(key, StringComparison.OrdinalIgnoreCase))
            {
                found = standId;
            }
        }

        string source = "stand en pantalla";
        if (found < 0 && NmvPoseFace(key) is int pose and >= 0)
        {
            // Fork: Zhui-Zhui (A-2) habla sin stand y con su animación encima de la cara: con la de atrás
            // (特殊・スイスイ号背面2.nmv, las luces del tablero) el juego pone la cara del tablero (pose 1AA2AA);
            // con la de frente (正面), la de frente (1AA1AA).
            found = pose;
            source = "pose de la animación en pantalla";
        }

        if (found < 0 && _lastFaceByVoice.TryGetValue(key, out int last))
        {
            // Personajes sin stand en escena (108IS en los avances, etc.): la última cara que usó.
            found = last;
            source = "última cara usada";
        }

        if (found < 0)
        {
            found = DefaultFace(key);
            source = "cara base de Stand.dat";
        }

        if (source != "stand en pantalla" && _tracedFaceLists.Add(key))
        {
            var rows = new System.Collections.Generic.List<string>();
            for (int i = 0; i < _game.Stands.Rows.Count; i++)
            {
                string face = _game.Stands.Rows[i].Length > 2 ? _game.Stands.Rows[i][2]?.ToString() ?? "" : "";
                if (face.Contains(key, StringComparison.OrdinalIgnoreCase))
                {
                    rows.Add($"{i}={face}");
                }
            }

            Trace($"## caras de {voice.Groups[1].Value} en Stand.dat: {string.Join(", ", rows)}");
        }

        Trace($"## cara automática {voice.Groups[1].Value}: {(found >= 0 ? $"{found} ({source})" : "sin cara en Stand.dat")}");
        return found;
    }

    private int NmvPoseFace(string key)
    {
        if (_game?.Stands == null)
        {
            return -1;
        }

        // Solo si la animación es del propio personaje (Char.dat: S074 -> スイスイ号).
        string name = int.TryParse(key.Trim('_').TrimStart('S', 's'), out int character) &&
            _game.Characters != null && character < _game.Characters.Rows.Count
            ? _game.Characters.Rows[character][0]?.ToString() ?? ""
            : "";
        if (name.Length == 0)
        {
            return -1;
        }

        string pose = "";
        foreach (var (id, _) in _nmvLayers)
        {
            if (_leavingLayers.Contains(id) || !_layerFiles.TryGetValue(id, out var file))
            {
                continue;
            }

            if (!file.File.Contains(name))
            {
                continue;
            }

            if (file.File.Contains("背面"))
            {
                pose = "_1AA2AA_000_N";
            }
            else if (file.File.Contains("正面"))
            {
                pose = "_1AA1AA_000_N";
            }
        }

        if (pose.Length == 0)
        {
            return -1;
        }

        string wanted = "F" + key.TrimEnd('_') + pose;
        for (int i = 0; i < _game.Stands.Rows.Count; i++)
        {
            string face = _game.Stands.Rows[i].Length > 2 ? _game.Stands.Rows[i][2]?.ToString() ?? "" : "";
            if (System.IO.Path.GetFileNameWithoutExtension(face).Equals(wanted, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        return -1;
    }

    private readonly System.Collections.Generic.HashSet<string> _tracedFaceLists = new(StringComparer.OrdinalIgnoreCase);

    // Personaje (_S099_) -> última fila de Stand.dat que se usó como cara para él.
    private readonly System.Collections.Generic.Dictionary<string, int> _lastFaceByVoice = new(StringComparer.OrdinalIgnoreCase);

    private void RememberFace(int standId)
    {
        if (standId < 0 || _game?.Stands == null || standId >= _game.Stands.Rows.Count)
        {
            return;
        }

        Match character = Regex.Match(_game.Stands.Rows[standId][2]?.ToString() ?? "", @"_(S\d{3})_");
        if (character.Success)
        {
            _lastFaceByVoice["_" + character.Groups[1].Value + "_"] = standId;
        }
    }

    // Primera fila de Stand.dat con cara de ese personaje; si hay, la de expresión neutra (_000_N).
    // Cara de una etiqueta @hNOMBRE (p. ej. @hS065_1AA1BA_060_N): la fila de Stand.dat cuyo rostro es
    // F_NOMBRE; -1 si no hay etiqueta o no se encuentra.
    private static readonly Regex HFaceTag = new(@"@h([A-Za-z0-9_]+)", RegexOptions.Compiled);

    private int FaceFromHTag(string raw)
    {
        if (_game?.Stands == null || HFaceTag.Match(raw) is not { Success: true } tag)
        {
            return -1;
        }

        string wanted = "F_" + tag.Groups[1].Value;
        for (int i = 0; i < _game.Stands.Rows.Count; i++)
        {
            string face = _game.Stands.Rows[i].Length > 2 ? _game.Stands.Rows[i][2]?.ToString() ?? "" : "";
            string bare = System.IO.Path.GetFileNameWithoutExtension(face);
            if (bare.Equals(wanted, StringComparison.OrdinalIgnoreCase) ||
                bare.Equals(tag.Groups[1].Value, StringComparison.OrdinalIgnoreCase))
            {
                Trace($"## @h{tag.Groups[1].Value}: cara {i}");
                return i;
            }
        }

        Trace($"## @h{tag.Groups[1].Value}: sin cara en Stand.dat");
        return -1;
    }

    private int DefaultFace(string key)
    {
        if (_game?.Stands == null)
        {
            return -1;
        }

        int first = -1;
        for (int i = 0; i < _game.Stands.Rows.Count; i++)
        {
            string face = _game.Stands.Rows[i][2]?.ToString() ?? "";
            if (!face.Contains(key, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (face.Contains("_000_N", StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }

            if (first < 0)
            {
                first = i;
            }
        }

        return first;
    }

    private void UpdateAFace(bool windowVisible)
    {
        if (_aFace != null)
        {
            _aFace.Visible = windowVisible && _aFaceStand >= 0 && _aFace.Texture != null && AStyleText && !_freeText && _window.Visible;
        }
    }

    // ── fn_319: brillo de una capa (fork) ────────────────────────────────────────────────
    // En los menús del título y de la selección de personaje: fn_319(capa, 100, 0, 50, 0) al
    // pasar el ratón y fn_319(capa, 0, 0, 0, 0) al salir. Se interpreta como realce de brillo.
    private BuiltinResult LayerGlow(int layer, int amount)
    {
        if (_layerSprites.TryGetValue(layer, out Sprite2D? sprite))
        {
            float k = 1f + Math.Clamp(amount, 0, 100) / 100f * 0.35f;
            sprite.SelfModulate = new Color(k, k, k, 1f);
        }

        return BuiltinResult.Continue;
    }

    // ── Imágenes con nombre traducido por error (fork) ───────────────────────────────────
    // El parche inglés de A-4 tradujo algunos nombres de archivo dentro del script
    // (p. ej. "Jiao Ting.png" en vez de "焦挺.png"), así que esas imágenes no existen.
    // Si falta una imagen, se busca el mismo script en el PAC japonés original (el último que
    // lo contiene), se recorren los dos a la vez y se usa el nombre que pide el japonés en la
    // misma instrucción. El texto sigue en el idioma elegido; lo visual queda como el juego base.
    private readonly System.Collections.Generic.Dictionary<string, System.Collections.Generic.Dictionary<string, string>?> _baseImageNames =
        new(StringComparer.OrdinalIgnoreCase);

    // Texto equivalente del script original (misma posición en la tabla de cadenas).
    private string? BaseText(string text)
    {
        string? script = _vm?.ScriptName;
        if (_game == null || string.IsNullOrEmpty(script) || text.Length == 0)
        {
            return null;
        }

        if (!_baseImageNames.TryGetValue(script, out var map))
        {
            map = BuildBaseImageMap(script);
            _baseImageNames[script] = map;
        }

        return map != null && map.TryGetValue(text, out string? original) ? original : null;
    }

    // Con --trace, copia cada .nmv a debug_run/nmv para poder analizar su formato.
    private readonly System.Collections.Generic.HashSet<string> _dumpedNmv = new(StringComparer.OrdinalIgnoreCase);

    private void DumpNmv(string file, byte[] bytes)
    {
        if (_trace == null || !_dumpedNmv.Add(file))
        {
            return;
        }

        try
        {
            string dir = ProjectSettings.GlobalizePath(DebugDir).PathJoin("nmv");
            System.IO.Directory.CreateDirectory(dir);
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(dir, file), bytes);
        }
        catch (Exception exception)
        {
            Trace($"## nmv {file}: no se pudo copiar ({exception.Message})");
        }
    }

    private string? BaseImageName(string missing)
    {
        string? script = _vm?.ScriptName;
        if (_game == null || string.IsNullOrEmpty(script))
        {
            return null;
        }

        if (!_baseImageNames.TryGetValue(script, out var map))
        {
            map = BuildBaseImageMap(script);
            _baseImageNames[script] = map;
        }

        if (map == null)
        {
            return null;
        }

        if (map.TryGetValue(missing, out string? original))
        {
            return original;
        }

        // El script arma el nombre concatenando: nombre ("Jiao Ting") + ".png".
        string extension = System.IO.Path.GetExtension(missing);
        string stem = extension.Length > 0 ? missing[..^extension.Length] : missing;
        return map.TryGetValue(stem, out original) ? original + extension : null;
    }

    // Cadenas con el mismo índice en ambas tablas (mismo tamaño): traducida -> original.
    private static void AddIndexPairs(System.Collections.Generic.List<string> patched,
        System.Collections.Generic.List<string> original, System.Collections.Generic.Dictionary<string, string> map)
    {
        if (patched.Count != original.Count)
        {
            return;
        }

        for (int i = 0; i < patched.Count; i++)
        {
            string from = patched[i], to = original[i];
            if (from != to && from.Length is > 0 and < 64 && to.Length is > 0 and < 64 &&
                from.IndexOf('@') < 0 && to.IndexOf('@') < 0 && from.IndexOf('\n') < 0)
            {
                map.TryAdd(from, to);
            }
        }
    }

    private System.Collections.Generic.Dictionary<string, string>? BuildBaseImageMap(string script)
    {
        Nexas.Pac.PacArchive? top = null, bottom = null;
        Nexas.Pac.PacEntry? topEntry = null, bottomEntry = null;
        foreach (Nexas.Pac.PacArchive archive in _game!.Files.Archives)
        {
            if (archive.TryGetEntry(script, out Nexas.Pac.PacEntry entry))
            {
                // El original es el primer archivo base (no Update) después del que gana; no el
                // último de la lista, que puede ser el de otro juego (Script de A-1, Script1 de la SE).
                if (top == null)
                {
                    top = archive;
                    topEntry = entry;
                }
                else if (!archive.Name.StartsWith("Update", System.StringComparison.OrdinalIgnoreCase))
                {
                    bottom = archive;
                    bottomEntry = entry;
                    break;
                }
            }
        }

        if (top == null || bottom == null)
        {
            return null;
        }

        var patched = new Nexas.Formats.NexasScript();
        var original = new Nexas.Formats.NexasScript();
        try
        {
            if (!patched.Parse(top.Read(topEntry!)) || !original.Parse(bottom.Read(bottomEntry!)))
            {
                return null;
            }
        }
        catch (Exception exception)
        {
            Trace($"## nombres de imagen: no se pudo leer {script} ({exception.Message})");
            return null;
        }

        var map = new System.Collections.Generic.Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        int pairs = AddImagePairs(patched.Code, patched.Strings, original.Code, original.Strings, map) ? 1 : 0;
        AddIndexPairs(patched.Strings, original.Strings, map);
        int functions = Math.Min(patched.Functions.Count, original.Functions.Count);
        for (int i = 0; i < functions; i++)
        {
            pairs += AddImagePairs(patched.Functions[i].Code, patched.Functions[i].Strings,
                original.Functions[i].Code, original.Functions[i].Strings, map) ? 1 : 0;
            AddIndexPairs(patched.Functions[i].Strings, original.Functions[i].Strings, map);
        }

        Trace($"## nombres de imagen {script}: {map.Count} pares desde {bottom.Name} ({pairs} bloques alineados; " +
              $"cadenas {patched.Strings.Count}/{original.Strings.Count}, código {patched.Code.Length}/{original.Code.Length})");
        int shown = 0;
        foreach (var (from, to) in map)
        {
            if (shown++ >= 8)
            {
                break;
            }

            Trace($"##   {from} -> {to}");
        }

        if (map.Count == 0)
        {
            // Para diagnosticar: qué cadenas con nombre de imagen tiene cada lado.
            Trace("##   imágenes del parche: " + string.Join(" | ", patched.Strings.FindAll(LooksLikeImage).GetRange(0, Math.Min(8, patched.Strings.FindAll(LooksLikeImage).Count))));
            Trace("##   imágenes del original: " + string.Join(" | ", original.Strings.FindAll(LooksLikeImage).GetRange(0, Math.Min(8, original.Strings.FindAll(LooksLikeImage).Count))));
        }
        return map;
    }

    // Empareja nombres de imagen entre el script parcheado y el original sin depender de los
    // códigos de instrucción (A-4 usa los suyos):
    //  1) si las tablas de cadenas tienen el mismo tamaño, por posición;
    //  2) además, instrucción por instrucción: mismo código, argumentos distintos que apuntan
    //     a cadenas con nombre de imagen en ambos scripts.
    // Devuelve false si el código no tiene la misma longitud (no se alinea con seguridad).
    private static bool AddImagePairs(int[] patchedCode, System.Collections.Generic.List<string> patchedStrings,
        int[] originalCode, System.Collections.Generic.List<string> originalStrings,
        System.Collections.Generic.Dictionary<string, string> map)
    {
        if (patchedStrings.Count == originalStrings.Count)
        {
            for (int i = 0; i < patchedStrings.Count; i++)
            {
                AddPair(patchedStrings[i], originalStrings[i], map);
            }
        }

        if (patchedCode.Length != originalCode.Length)
        {
            return false;
        }

        for (int i = 0; i + 1 < patchedCode.Length; i += 2)
        {
            int a = patchedCode[i + 1], b = originalCode[i + 1];
            // Ojo: el índice puede ser el mismo en los dos y apuntar a textos distintos.
            if (patchedCode[i] != originalCode[i] ||
                a < 0 || a >= patchedStrings.Count || b < 0 || b >= originalStrings.Count)
            {
                continue;
            }

            AddPair(patchedStrings[a], originalStrings[b], map);
        }

        return true;
    }

    private static void AddPair(string translated, string source, System.Collections.Generic.Dictionary<string, string> map)
    {
        // El original puede no llevar extensión (p. ej. "焦挺"); se prueba al cargar con y sin ".png".
        if (translated != source && LooksLikeImage(translated) && source.Length is > 0 and < 64 &&
            source.IndexOf('\n') < 0 && source.IndexOf('@') < 0)
        {
            map.TryAdd(translated, source);
        }
    }

    private static bool LooksLikeImage(string name) =>
        name.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
        name.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase) ||
        name.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase);

    // ── Diagnóstico de animaciones NMV (fork) ────────────────────────────────────────────
    // Los efectos .nmv no se ven en A-4. Si un fotograma no se decodifica, la capa queda sin
    // textura sin ningún aviso; esto lo deja en el trace junto con el alfa del primer fotograma.
    private void TraceNmv(string file, Nexas.Formats.NmvFile nmv, Sprite2D sprite, int flags)
    {
        if (_trace == null)
        {
            return;
        }

        string alpha = "sin plano alfa";
        string decode = "ok";
        Nexas.Formats.NmvFile.DecodedFrame? frame = nmv.DecodeFrame(0);
        if (frame == null)
        {
            decode = "FALLÓ: " + nmv.Error;
        }
        else if (frame.Alpha != null)
        {
            byte[] a = frame.Alpha.GetData();
            int visible = 0;
            foreach (byte value in a)
            {
                if (value > 8)
                {
                    visible++;
                }
            }

            alpha = $"alfa visible {(a.Length == 0 ? 0 : visible * 100 / a.Length)}%";
        }

        Trace($"## nmv {file}: códec {nmv.BytesPerPixel}, variante {nmv.Variant}, {nmv.Width}x{nmv.Height}, {nmv.Frames.Count} fotogramas, {nmv.DurationMs} ms, " +
              $"flags 0x{flags:X}, z {sprite.ZIndex}, pos {sprite.Position}, textura {(sprite.Texture == null ? "NINGUNA" : "ok")}, " +
              $"fotograma 0 {decode}, {alpha}{(frame != null ? $", jpeg {frame.Color.GetWidth()}x{frame.Color.GetHeight()}" : "")}");
    }

    private bool _freeText;
    private bool _messageBegun;
    private Control? _aRules;

    // SE en bucle activos por canal, para restaurarlos al cargar o saltar a un punto anterior.
    private readonly System.Collections.Generic.Dictionary<int, string> _loopSe = new();

    private void TrackLoopSe(int channel, string name, bool loop)
    {
        if (loop && name.Length > 0)
        {
            _loopSe[channel] = name;
        }
        else
        {
            _loopSe.Remove(channel);
        }
    }

    private System.Collections.Generic.Dictionary<string, string>? CaptureLoopSe()
    {
        if (_loopSe.Count == 0)
        {
            return null;
        }

        var copy = new System.Collections.Generic.Dictionary<string, string>();
        foreach (var (channel, name) in _loopSe)
        {
            copy[channel.ToString(System.Globalization.CultureInfo.InvariantCulture)] = name;
        }

        return copy;
    }

    private void RestoreLoopSe(System.Collections.Generic.Dictionary<string, string>? saved)
    {
        foreach (AudioStreamPlayer player in _se.Values)
        {
            EffectTween(player, "volume_db", 0);
            player.Stop();
        }

        _loopSe.Clear();
        if (saved == null)
        {
            return;
        }

        foreach (var (key, name) in saved)
        {
            if (int.TryParse(key, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out int channel))
            {
                PlaySe(channel, name, true);
                _loopSe[channel] = name;
            }
        }
    }

    // Diseño "A-4" en inglés/español: A-4, A-5 (no A-Plus, que tiene su propio ajuste).
    // Fork: toda la serie A (A-1 a A-5) usa la misma caja que A-4 (mismas medidas en system.dat).
    // Todos los A, A Plus incluido, y en cualquier idioma: los parches se construyeron sobre el japonés,
    // así que el cuadro es el del original (cara abajo a la izquierda, texto grande, renglones, color).
    // Majikoi S también: su system.dat tiene la misma caja que los A (campos 12 posiciones antes) y el
    // original la dibuja igual (nombre, texto grande con color del personaje, renglones, @s).
    private bool SStyleGame => !_originalGame && !_a1Game && _game != null;
    private bool AStyleText => !_originalGame && (_a1Game || SStyleGame);

    private static string HangingIndentFull(string text)
    {
        if (text.Length == 0 || text.IndexOf('\n') < 0 || text[0] is not ('「' or '『' or '（'))
        {
            return text;
        }

        string[] lines = text.Split('\n');
        for (int i = 1; i < lines.Length; i++)
        {
            if (lines[i].Length > 0 && !char.IsWhiteSpace(lines[i][0]) && lines[i][0] != '\u3000')
            {
                lines[i] = "\u3000" + lines[i];
            }
        }

        return string.Join('\n', lines);
    }

    // Etiqueta @sWWHH del mensaje: WW = ancho de letra y HH = alto (22 es el normal). Medido contra el
    // original (capturas de @s1823 y @s5050 de A-2): la letra va a HH de alto y comprimida a WW de
    // ancho y el interlineado sigue al ancho (≈27 px con 18).
    private int _aTagW, _aTagH;
    private bool ATagged => _aTagW > 0 && _aTagH > 0;
    private float AWidthScale => ATagged ? _aTagW / 22f : 1f;
    private float AHeightScale => ATagged ? _aTagH / 22f : 1f;
    private float APitch => ALinePitch * AWidthScale;
    // Subida del texto con etiqueta y primer renglón, medidos contra el original: 12 px con 23 de alto
    // (@s1823) y nada con 50 (@s5050); el renglón queda pegado al pie de la letra.
    private float ATop => ATagged ? ATextTop - Math.Clamp(12f * (50 - _aTagH) / 27f, 0f, 16f) : ATextTop;
    private float AFirstRule => ATagged ? 0.85f * 22 * AHeightScale + 5 : ALineFirstRule;

    private void FitAStyleLines()
    {
        _messageText.Text = HangingIndentFull(_messageText.Text);
        Font font = AFont;
        int size = (int)Math.Round(22 * AHeightScale * TextScale);
        float longest = 0;
        foreach (string line in _messageText.Text.Split('\n'))
        {
            longest = Math.Max(longest, font.GetStringSize(line, HorizontalAlignment.Left, -1, size).X);
        }

        float squeeze = ATagged ? (float)_aTagW / _aTagH : 1f;
        float wide = longest * squeeze;
        float condense = wide > ATextWidth ? Math.Max(AMinCondense, ATextWidth / wide) : 1f;
        _messageText.AddThemeFontSizeOverride("font_size", size);
        _messageText.AddThemeConstantOverride("line_spacing",
            Math.Max(0, (int)Math.Round(APitch * TextScale) - (int)font.GetHeight(size)));
        _messageText.Scale = new Vector2(squeeze * condense, 1f);
        _messageText.Position = new Vector2(_messageText.Position.X, _window.Position.Y + ATop);
        Trace($"## texto serie A: estrechado {condense:0.00}, línea más larga {longest:0} px" +
            (ATagged ? $", @s{_aTagW:00}{_aTagH:00}: alto {size}, ancho x{squeeze:0.00}, cada {APitch:0.#} px" : ""));
        _messageText.Size = new Vector2(ATextWidth / (squeeze * condense) + 2, _messageText.Size.Y);

        _nameText.HorizontalAlignment = HorizontalAlignment.Left;
        _nameText.Position = new Vector2(_messageText.Position.X, _nameText.Position.Y);
        _nameText.Size = new Vector2(ATextWidth, _nameText.Size.Y);

        ApplyALook(_messageText, (int)APitch);
        ApplyALook(_nameText, (int)_nameText.Size.Y);
    }

    // Menú de la serie A (A-4), filas obtenidas del trace: el valor guardado es el id del botón.
    //   Gradient 191–194 (Disable, Light, Medium, Heavy)   Bold    195–197 (Disable, Light, Heavy)
    //   Outline  198–200 (Disable, Light, Heavy)           Shadow  201–203 (Disable, Light, Heavy)
    // Por defecto, la configuración de la copia base de Jav: Medium / Disable / Light / Light.
    private const int AConfigFirst = 191, AConfigLast = 203;
    private const int AGradientRow = 191, ABoldRow = 195, AOutlineRow = 198, AShadowRow = 201;

    // El motor original dibuja el trazo más grueso que FreeType con la misma fuente;
    // este engrosado base imita su "Bold: Disable".
    private const float ABaseEmbolden = 0.6f;
    private static readonly (float Top, float Bottom)[] AGradients = { (0f, 0f), (0.1f, 0.08f), (0.2f, 0.15f), (0.32f, 0.25f) };
    private static readonly float[] ABold = { 0f, 0.45f, 0.9f };
    private static readonly int[] AOutlines = { 0, 4, 7 };
    private static readonly int[] AShadows = { 0, 2, 3 };
    private static readonly Color AEdge = new(0.1f, 0.08f, 0.06f);

    private readonly System.Collections.Generic.Dictionary<int, Font> _aFonts = new();

    private int AOption(int row, int count, int fallback) =>
        Math.Clamp(ConfigValue(row, row + fallback) - row, 0, count - 1);

    private Font AFont
    {
        get
        {
            int bold = AOption(ABoldRow, 3, 0);
            if (_aFonts.TryGetValue(bold, out Font? cached))
            {
                return cached;
            }

            Font baseFont = MessageFont;
            Font font = new FontVariation { BaseFont = baseFont, VariationEmbolden = ABaseEmbolden + ABold[bold] };
            _aFonts[bold] = font;
            return font;
        }
    }

    // Color del texto del mensaje: en la serie A el diálogo usa el mismo color que el nombre
    // del personaje (configurable por personaje); narración y texto libre, blanco.
    private Color _aTextColor = Colors.White;

    private void SetATextColor(Color? speaker)
    {
        _aTextColor = speaker ?? Colors.White;
        _messageText.AddThemeColorOverride("font_color", _aTextColor);
    }

    private void ApplyALook(Label label, int lineHeight)
    {
        label.AddThemeFontOverride("font", AFont);
        label.AddThemeColorOverride("font_color", label == _nameText
            ? label.GetThemeColor("font_color") : _aTextColor);
        label.AddThemeColorOverride("font_outline_color", AEdge);
        label.AddThemeConstantOverride("outline_size", AOutlines[AOption(AOutlineRow, 3, 1)]);
        int shadow = AShadows[AOption(AShadowRow, 3, 1)];
        label.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, shadow == 0 ? 0f : 0.55f));
        label.AddThemeConstantOverride("shadow_offset_x", shadow);
        label.AddThemeConstantOverride("shadow_offset_y", shadow);
        var (top, bottom) = AGradients[AOption(AGradientRow, 4, 2)];
        label.Material = GradationMaterial(lineHeight, top, bottom);
    }

    // Texto de prueba del tab MESSAGE, como el original: en la barra ancha se escriben los dos textos
    // de prueba de system.dat a la velocidad de mensajes, con la pausa del modo auto entre uno y otro, y
    // con el aspecto elegido (negrita, borde, sombra, degradado). La configuración se lee en cada vuelta,
    // así que los cambios se ven al momento. La barra viene dibujada en el fondo del tab (no es una fila
    // de Button.dat); su recuadro sale de la captura del original.
    private static readonly Rect2 AConfigSampleBox = new(24, 256, 708, 34);

    private void AddAConfigSample(Control page, TextureRect bar) =>
        AddAConfigSample(page, new Rect2(bar.Position, bar.Texture!.GetSize()));

    private static bool IsSampleText(string text) =>
        text.Trim().Length > 3 && !int.TryParse(text.Trim(), out _);

    private void AddAConfigSample(Control page, Rect2 box)
    {
        if (page.HasMeta("a_sample"))
        {
            return;
        }

        page.SetMeta("a_sample", true);
        // Los dos textos van seguidos en system.dat (410/411 en los A y en la SE); se buscan por
        // contenido para no depender del desplazamiento de campos de cada juego.
        object[]? fields = _game?.SystemTable?.Rows.Count > 0 ? _game.SystemTable.Rows[0] : null;
        var texts = new List<string>();
        for (int field = 300; fields != null && field + 1 < Math.Min(fields.Length, 520); field++)
        {
            if (fields[field] is string first && IsSampleText(first) && fields[field + 1] is string second && IsSampleText(second))
            {
                texts.Add(first.Trim());
                texts.Add(second.Trim());
                Trace($"## texto de prueba: campos {field}-{field + 1}, barra {box.Position} {box.Size}");
                break;
            }
        }

        if (texts.Count == 0)
        {
            Trace("## texto de prueba: no se encontraron los textos en system.dat");
            return;
        }

        Vector2 size = box.Size;
        int fontSize = (int)Math.Round(22 * TextScale);
        var label = new Label
        {
            Position = box.Position + new Vector2(14, 0),
            Size = new Vector2(size.X - 28, size.Y),
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore,
            ClipText = true,
        };
        page.AddChild(label);
        int index = 0;

        void Show()
        {
            if (!GodotObject.IsInstanceValid(label) || !label.IsInsideTree())
            {
                return;
            }

            string text = texts[index];
            index = (index + 1) % texts.Count;
            label.Text = text;
            ApplyALook(label, (int)size.Y);
            label.AddThemeFontSizeOverride("font_size", fontSize);
            label.AddThemeColorOverride("font_color", Colors.White);
            float width = AFont.GetStringSize(text, HorizontalAlignment.Left, -1, fontSize).X;
            float condense = width > label.Size.X ? Math.Max(AMinCondense, label.Size.X / width) : 1f;
            label.Scale = new Vector2(condense, 1f);
            label.Size = new Vector2((size.X - 28) / condense, size.Y);

            double speed = TypeSpeed;
            double typing = speed >= double.MaxValue ? 0 : text.Length / speed;
            label.VisibleRatio = typing > 0 ? 0 : 1;
            Tween tween = label.CreateTween();
            if (typing > 0)
            {
                tween.TweenProperty(label, "visible_ratio", 1.0, typing);
            }

            tween.TweenInterval(AutoWaitSeconds(text.Length));
            tween.TweenCallback(Callable.From(Show));
        }

        Show();
    }

    // Al cambiar una opción de fuente en el menú, re-aplicar al mensaje visible.
    private void RefreshALook()
    {
        if (!AStyleText)
        {
            return;
        }

        if (_freeText)
        {
            ApplyALook(_messageText, (int)Math.Round(ALinePitch * 1.12f));
        }
        else if (_messageText.Text.Length > 0)
        {
            FitAStyleLines();
        }
    }

    // Nombre de la fuente entre las flechas de "Font Type" (pestaña MESSAGE), donde el
    // launcher original ponía los botones de tamaño.
    private void AddFontNameRowA(Control page, Action refresh)
    {
        string name = CanPickFont ? ChosenFontName : UseGrisaia ? GrisaiaName : JapaneseDefaultName;
        var label = new Label
        {
            Text = name,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Position = new Vector2(348, 640 - 12),
            Size = new Vector2(260, 24),
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        label.AddThemeFontOverride("font", MessageFont);
        label.AddThemeFontSizeOverride("font_size", 16);
        label.AddThemeColorOverride("font_color", Colors.White);
        label.AddThemeColorOverride("font_outline_color", AEdge);
        label.AddThemeConstantOverride("outline_size", 3);
        page.AddChild(label);
        if (CanPickFont)
        {
            label.TooltipText = "Font Type";
            OnLeftClick(label, () => OpenFontPicker(refresh));
        }
    }

    private void EnsureARules()
    {
        if (_aRules != null)
        {
            return;
        }

        _aRules = new Control { MouseFilter = Control.MouseFilterEnum.Ignore, Visible = false };
        for (int rule = 0; rule < ARuleMax; rule++)
        {
            float y = ARuleOffsets[0] + rule * ALinePitch;
            _aRules.AddChild(new ColorRect
            {
                Color = ARuleLight, Position = new Vector2(ARuleLeft, y), Size = new Vector2(ARuleRight - ARuleLeft, 1),
                MouseFilter = Control.MouseFilterEnum.Ignore,
            });
            _aRules.AddChild(new ColorRect
            {
                Color = ARuleDark, Position = new Vector2(ARuleLeft, y + 1), Size = new Vector2(ARuleRight - ARuleLeft, 1),
                MouseFilter = Control.MouseFilterEnum.Ignore,
            });
        }

        _stage.AddChild(_aRules);
        _stage.MoveChild(_aRules, _messageText.GetIndex());
    }

    // Al principio de ShowMessage, antes de ajustar el texto: si veníamos de texto libre,
    // volver al cuadro normal.
    private void PrepareMessageMode(int mode)
    {
        if (_freeText && mode != FreeTextMode)
        {
            RestoreMessageLayout();
            _freeText = false;
        }
    }

    // Al final de ShowMessage, después de SetWindowVisible(true).
    private void ApplyMessageMode(int mode, string raw)
    {
        if (mode == FreeTextMode && !_originalGame)
        {
            ApplyFreeText(raw);
            _freeText = true;
        }

        UpdateARules(true);
    }

    private void UpdateARules(bool windowVisible)
    {
        if (AStyleText)
        {
            EnsureARules();
        }

        if (_aRules != null)
        {
            _aRules.Position = _window.Position;
            _aRules.Visible = windowVisible && AStyleText && !_freeText && _window.Visible;
            // Fork: un renglón por cada línea del mensaje, como el original (antes siempre tres).
            // Con @s los renglones siguen el interlineado del mensaje (y pueden ser más de tres).
            int lines = Math.Clamp(_messageText.Text.TrimEnd('\n').Split('\n').Length, 1, APitch < ALinePitch ? ARuleMax : ARuleOffsets.Length);
            float first = ATop + AFirstRule;
            for (int i = 0; i < _aRules.GetChildCount(); i++)
            {
                var rule = (Control)_aRules.GetChild(i);
                rule.Position = new Vector2(rule.Position.X, first + (i / 2) * APitch + i % 2);
                rule.Visible = i / 2 < lines;
            }
        }
    }

    private void ApplyFreeText(string raw)
    {
        Match match = FreeTextSize.Match(raw);
        int size = match.Success ? int.Parse(match.Groups[1].Value) : 34;
        Font font = MessageFont;
        _messageText.Scale = Vector2.One;
        _messageText.Position = Vector2.Zero;
        _messageText.Size = Screen;
        _messageText.HorizontalAlignment = HorizontalAlignment.Center;
        _messageText.VerticalAlignment = VerticalAlignment.Center;
        _messageText.AddThemeFontSizeOverride("font_size", size);
        _messageText.AddThemeConstantOverride("line_spacing", Math.Max(0, (int)Math.Round(size * 1.12f) - (int)font.GetHeight(size)));
        ApplyALook(_messageText, (int)Math.Round(size * 1.12f));
        _window.Visible = false;
        _nameText.Visible = false;
        _clickIcon.Visible = false;
        Trace($"## texto libre: tamaño {size}");
    }

    private void RestoreMessageLayout()
    {
        _messageText.HorizontalAlignment = HorizontalAlignment.Left;
        _messageText.VerticalAlignment = VerticalAlignment.Top;
        _messageText.Scale = Vector2.One;
        ApplyTextSize();
        if (_originalGame)
        {
            ApplyOriginalLayout();
        }
        else if (_a1Game || SStyleGame)
        {
            ApplyA1Layout();
        }
        else
        {
            _messageText.Position = WindowAnchor + new Vector2(170, 40);
        }
    }
}
