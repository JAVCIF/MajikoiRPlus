using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text.RegularExpressions;
using Godot;
using Nexas.Formats;
using Nexas.Runtime;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private const int SManualSlots = 99;
    private const int SAutosaveFiles = 21;
    private const int SThumbWidth = 144, SThumbHeight = 108;

    private sealed class SVarMap
    {
        public int Lead;
        public readonly List<KeyValuePair<string, int>> Ints = new();
        public readonly List<KeyValuePair<string, string>> Strings = new();
        public readonly List<KeyValuePair<string, int[]>> Arrays = new();
        public readonly List<KeyValuePair<string, SVarMap>> Groups = new();

        public int Int(string name, int fallback)
        {
            foreach (var (key, value) in Ints)
            {
                if (key == name)
                {
                    return value;
                }
            }

            return fallback;
        }

        public bool Has(string name)
        {
            foreach (var (key, _) in Ints)
            {
                if (key == name)
                {
                    return true;
                }
            }

            return false;
        }

        public string Str(string name)
        {
            foreach (var (key, value) in Strings)
            {
                if (key == name)
                {
                    return value;
                }
            }

            return "";
        }

        public int[] Array(string name)
        {
            foreach (var (key, value) in Arrays)
            {
                if (key == name)
                {
                    return value;
                }
            }

            return System.Array.Empty<int>();
        }

        public SVarMap? Group(string name)
        {
            foreach (var (key, value) in Groups)
            {
                if (key == name)
                {
                    return value;
                }
            }

            return null;
        }
    }

    private sealed class SVarReader
    {
        private readonly byte[] _data;
        private int _p;

        public SVarReader(byte[] data) => _data = data;

        public bool AtEnd => _p == _data.Length;

        private int I32()
        {
            int value = BitConverter.ToInt32(_data, _p);
            _p += 4;
            return value;
        }

        private string Name()
        {
            int end = System.Array.IndexOf(_data, (byte)0, _p);
            string value = ShiftJis.Instance.GetString(_data, _p, end - _p);
            _p = end + 1;
            return value;
        }

        public SVarMap Map()
        {
            var map = new SVarMap { Lead = I32() };
            for (int n = I32(); n > 0; n--)
            {
                string key = Name();
                map.Ints.Add(new(key, I32()));
            }

            for (int n = I32(); n > 0; n--)
            {
                string key = Name();
                map.Strings.Add(new(key, Name()));
            }

            for (int n = I32(); n > 0; n--)
            {
                string key = Name();
                int bytes = I32();
                var values = new int[bytes / 4];
                Buffer.BlockCopy(_data, _p, values, 0, values.Length * 4);
                _p += bytes;
                map.Arrays.Add(new(key, values));
            }

            for (int n = I32(); n > 0; n--)
            {
                string key = Name();
                map.Groups.Add(new(key, Map()));
            }

            return map;
        }
    }

    private sealed class SSlotFile
    {
        public SVarMap Info = new();
        public byte[] Thumbnail = System.Array.Empty<byte>();
        public SVarMap State = new();
    }

    private static byte[] InflateExact(byte[] data, int at, int length, int size)
    {
        var output = new byte[size];
        using var input = new MemoryStream(data, at, length);
        using var zlib = new ZLibStream(input, CompressionMode.Decompress);
        int done = 0;
        while (done < size)
        {
            int read = zlib.Read(output, done, size - done);
            if (read <= 0)
            {
                break;
            }

            done += read;
        }

        return output;
    }

    private static SSlotFile? ReadSSlotFile(string path)
    {
        try
        {
            byte[] data = File.ReadAllBytes(path);
            int p = 0;
            byte[] Block()
            {
                int raw = BitConverter.ToInt32(data, p);
                p += 4;
                if (raw <= 0)
                {
                    return System.Array.Empty<byte>();
                }

                int packed = BitConverter.ToInt32(data, p);
                p += 4;
                byte[] block = InflateExact(data, p, Math.Min(packed, data.Length - p), raw);
                p += packed;
                return block;
            }

            byte[] info = Block();
            Block();
            byte[] thumbnail = Block();
            byte[] state = Block();
            var infoReader = new SVarReader(info);
            var stateReader = new SVarReader(state);
            var slot = new SSlotFile { Info = infoReader.Map(), Thumbnail = thumbnail, State = stateReader.Map() };
            return infoReader.AtEnd && stateReader.AtEnd ? slot : null;
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static readonly Regex STextCodes = new(@"@v\S+?(?=「|$)|@v[A-Za-z0-9_]+|@n|@k|@r", RegexOptions.Compiled);

    private SaveData? ReadSSlot(string path)
    {
        if (ReadSSlotFile(path) is not SSlotFile slot)
        {
            return null;
        }

        SVarMap info = slot.Info;
        string text = STextCodes.Replace(info.Str("メッセージ"), "").Trim();
        return new SaveData
        {
            OgFile = path,
            Vm = new NexasVm.State { Script = slot.State.Str("スクリプトファイル名") },
            Name = slot.State.Str("名前"),
            Text = text,
            Comment = info.Str("セーブタグ").Trim(),
            Date = $"{info.Int("セーブ年", 0):0000}/{info.Int("セーブ月", 0):00}/{info.Int("セーブ日", 0):00} " +
                   $"{info.Int("セーブ時", 0):00}:{info.Int("セーブ分", 0):00}",
        };
    }

    private static Image? SSlotThumbnail(string path)
    {
        if (ReadSSlotFile(path) is not SSlotFile slot || slot.Thumbnail.Length < SThumbWidth * SThumbHeight * 4)
        {
            return null;
        }

        var pixels = new byte[SThumbWidth * SThumbHeight * 4];
        for (int i = 0; i < pixels.Length; i += 4)
        {
            pixels[i] = slot.Thumbnail[i + 2];
            pixels[i + 1] = slot.Thumbnail[i + 1];
            pixels[i + 2] = slot.Thumbnail[i];
            pixels[i + 3] = 255;
        }

        return Image.CreateFromData(SThumbWidth, SThumbHeight, false, Image.Format.Rgba8, pixels);
    }

    private void RestoreSSlot(string path)
    {
        if (ReadSSlotFile(path) is not SSlotFile slot || _game == null)
        {
            Log($"Couldn't read the original save {path}");
            return;
        }

        SVarMap state = slot.State;
        string scriptName = state.Str("スクリプトファイル名");
        NexasScript? script = _game.LoadScript(scriptName);
        if (script == null)
        {
            Log($"cannot load script {scriptName}");
            return;
        }

        int checkpoint = state.Int("スクリプトラベル", -1);
        int ip = Math.Max(0, FindCheckpoint(script, checkpoint));

        CloseAllMenus();
        SetAutoMode(false);
        SetSkipMode(false);
        ResetScreen();
        LoadScript(scriptName);
        if (_vm == null)
        {
            return;
        }

        var vmState = new NexasVm.State { Script = _vm.ScriptName, Ip = ip, Checkpoint = checkpoint };
        int[] numbers = state.Array("数値変数");
        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] != 0)
            {
                vmState.Ints[(uint)i] = numbers[i];
            }
        }

        if (state.Group("文字列変数") is SVarMap strings)
        {
            int variables = script.StringVars.Count;
            foreach (var (key, value) in strings.Strings)
            {
                if (!int.TryParse(key, out int index) || index < 0)
                {
                    continue;
                }

                if (index < variables)
                {
                    if (value.Length > 0)
                    {
                        vmState.Strings[(uint)index] = value;
                    }
                }
                else if (index - variables < vmState.Temps.Length)
                {
                    vmState.Temps[index - variables] = value;
                }
            }
        }

        _vm.Restore(vmState);

        if (state.Group("オブジェクト") is SVarMap objects)
        {
            var found = new List<KeyValuePair<string, SVarMap>>();
            foreach (var (key, group) in objects.Groups)
            {
                if (group.Str("ファイル名") is { Length: > 0 })
                {
                    found.Add(new(key, group));
                }
                else
                {
                    found.AddRange(group.Groups);
                }
            }

            foreach (var (key, layer) in found)
            {
                if (!int.TryParse(key, out int id) || layer.Str("ファイル名") is not { Length: > 0 } file)
                {
                    continue;
                }

                int x = layer.Int("X座標", 0), y = layer.Int("Y座標", 0), flags = layer.Int("属性", 0);
                if (file.EndsWith(".nmv", StringComparison.OrdinalIgnoreCase))
                {
                    LayerLoadNmv(id, file, x, y, flags);
                }
                else
                {
                    LayerLoadImage(id, file, x, y, flags);
                }

                if (_layerSprites.TryGetValue(id, out Sprite2D? sprite))
                {
                    int scaleX = layer.Int("X軸拡大率", 256), scaleY = layer.Int("Y軸拡大率", 256);
                    if (scaleX > 0 && scaleY > 0 && (scaleX != 256 || scaleY != 256))
                    {
                        sprite.Scale = new Vector2(scaleX, scaleY) / 256f;
                    }

                    if (layer.Int("描画モード", 0) == 128)
                    {
                        sprite.Modulate = Colors.White with { A = Math.Clamp(layer.Int("描画パラメータ", 256), 0, 256) / 256f };
                    }
                }
            }
        }

        if (state.Group("立ちキャラ") is SVarMap stands)
        {
            // Fork: en la serie A las stands van un nivel más adentro (plano 0 → espacio → stand), como las capas.
            var standGroups = new List<KeyValuePair<string, SVarMap>>();
            foreach (var (key, group) in stands.Groups)
            {
                if (group.Has("番号"))
                {
                    standGroups.Add(new(key, group));
                }
                else
                {
                    standGroups.AddRange(group.Groups);
                }
            }

            foreach (var (key, stand) in standGroups)
            {
                if (int.TryParse(key, out int standSlot) && stand.Int("番号", -1) is int standId and >= 0)
                {
                    StandShow(standSlot, standId, 0);
                }
            }
        }

        if (state.Has("BGM番号") && state.Int("BGM番号", -1) >= 0)
        {
            PlayBgm(state.Int("BGM番号", -1));
        }

        _lastMessagePoint = null;
        _waitingClick = false;
        // Fork: guardado en una elección: las opciones van en el guardado (選択肢) y el punto cae justo antes del ChoiceShow.
        if (state.Group("選択肢") is SVarMap savedChoices)
        {
            _choices.Clear();
            foreach (var (key, text) in savedChoices.Strings)
            {
                if (int.TryParse(key, out int index) && index >= 0)
                {
                    AddChoice(index, text);
                }
            }
        }
        // Fork: el punto de control cae después del BeginMessage de la línea guardada; sin esto la primera línea
        // salía como texto libre (grande, centrado y sin caja) en la serie A.
        _messageBegun = true;
        Trace($"## original save {Path.GetFileName(path)}: {scriptName} checkpoint {checkpoint} -> {ip}");
        // Fork: el original vuelve a mostrar la línea guardada (メッセージ) y sigue desde el punto de control al
        // hacer clic. A veces ese punto ya está después de la línea (Save007 de la A-3: la narración salía
        // saltada y se pasaba directo a Margit). Si la primera línea del script es la misma, no se repite.
        string savedLine = state.Str("メッセージ");
        if (AStyleText && savedLine.Length > 0)
        {
            _restoredLine = savedLine;
            SetSpeakerName(state.Str("名前"));
            _restoring = true;
            ShowMessage(-1, savedLine, 0);
            _restoring = false;
            FinishTyping();
            _waitingClick = true;
            return;
        }

        _vm.Resume(ScriptValue.Zero);
    }
}

public partial class ScenePlayer
{
    private static readonly (string Name, int Value)[] SSystemInts =
    {
        ("振動周期", 1), ("スキップ無効", 0), ("選択肢オートセーブ", 0), ("X軸拡大率", 256), ("視点X軸中心座標", 400),
        ("ウィンドウタイプ", 0), ("フィルタタイプ", 1), ("回転角度", 0), ("スクロールY座標", 0), ("振動タイプ", 12289),
        ("CGピンボケ値", 0), ("スクリプト内関数用数値変数サイズ", 0), ("セーブ無効", 0), ("スクリプトフラグ", 4), ("メニュー表示", 1),
        ("CG描画モード", 0), ("グローバル文字列変数サイズ", 0), ("スクリプト呼び出しカウンター", 0), ("選択肢タイムリミット", 0),
        ("CGピンボケ数", 0), ("数値変数サイズ", 0), ("前の選択肢データ追加", 0), ("BGMループ開始", 0), ("BGM音量", 100),
        ("選択用バンク番号", 98), ("振動値", 0), ("CG番号", 1), ("BGMパン", 0), ("演出速度変更無効", 0), ("視点拡大率", 256),
        ("Y回転角度", 0), ("スクリプトラベル", 0), ("クイックジャンプID", 1), ("選択メニューキャンセル可能", 0), ("スクリプト行数", 0),
        ("キャラクター番号", 0), ("BGMループ終了", 0), ("CGY軸拡大率", 256), ("CG描画パラメータ", 256), ("CGフィルタタイプ", 0),
        ("残像レベル", 256), ("デフォルト選択肢", -1), ("X回転角度", 0), ("BGM番号", -1), ("フィル描画", 0), ("表情番号", -1),
        ("BGM速度", 100), ("ボイス音量", 100), ("入力無効", 0), ("CGフィルタパラメータ3", 100), ("CGフィルタパラメータ2", 100),
        ("バンク番号", 0), ("CGフィルタパラメータ1", 100), ("文字列変数サイズ", 0), ("フィルタパラメータ3", 0), ("CGX軸拡大率", 256),
        ("CGピンボケ距離", 0), ("スクロールX座標", 0), ("X軸中心座標", 400), ("グローバル数値変数サイズ", 0), ("Y軸拡大率", 256),
        ("視点Y軸中心座標", 150), ("CGY軸中心座標", 300), ("CGX軸中心座標", 400), ("フィルタパラメータ2", 0), ("Y軸中心座標", 300),
        ("フィルタパラメータ1", 256), ("既読チェック無効", 0), ("クイックジャンプカウンター", 0), ("顔グラ非表示", 0),
        ("スクリプト内関数用文字列変数サイズ", 0), ("イベント番号", 0),
    };

    private static readonly (string Name, int Value)[] ASystemInts =
    {
        ("表情番号", -2), ("数値変数サイズ", 0), ("BGMパン", 0), ("スクリプト呼び出しカウンター", 0), ("BGM番号", -1),
        ("顔グラ非表示", 0), ("プレーン番号", 0), ("選択肢タイムリミット", 0), ("X回転角度", 0), ("前の選択肢データ追加", 0),
        ("クイックジャンプカウンター", 0), ("既読チェック無効", 0), ("キャラクター番号", 0), ("選択メニューキャンセル可能", 1),
        ("選択肢オートセーブ", 0), ("デフォルト選択肢", -1), ("BGMループ開始", 0), ("ボイス音量", 100), ("残像レベル", 256),
        ("Y回転角度", 0), ("Y軸中心座標", 300), ("文字列変数サイズ", 0), ("クイックジャンプID", 1), ("入力無効", 0),
        ("演出速度変更無効", 0), ("BGMループ終了", 0), ("回転角度", 0), ("スクリプト内関数用数値変数サイズ", 0),
        ("選択用バンク番号", 99), ("イベント番号", 0), ("視点X軸中心座標", 400), ("フィルタタイプ", 0), ("X軸拡大率", 256),
        ("Y軸拡大率", 256), ("BGM音量", 100), ("グローバル文字列変数サイズ", 0), ("グローバル数値変数サイズ", 0), ("バンク番号", 0),
        ("フィル描画", 0), ("ウィンドウタイプ", 0), ("セーブ無効", 0), ("X軸中心座標", 400), ("BGM速度", 100), ("スクリプト行数", 0),
        ("視点拡大率", 256), ("メニュー表示", 1), ("スクリプト内関数用文字列変数サイズ", 0), ("スクリプトラベル", 0),
        ("スクリプトフラグ", 4), ("視点Y軸中心座標", 150),
    };

    private static readonly (string Name, int Value)[] AVisualCgInts =
    {
        ("X軸拡大率", 256), ("描画モード", 0), ("フィルタ", 0), ("描画パラメータ", 256), ("X軸中心座標", 400), ("番号", 1),
        ("フィル描画", 0), ("パラメータ1", 100), ("ピンボケ距離", 0), ("ピンボケ値", 0), ("パラメータ2", 100), ("パラメータ3", 100),
        ("Y軸中心座標", 300), ("Y軸拡大率", 256), ("ピンボケ数", 0),
    };

    private static readonly string[] SImageLayerInts =
    {
        "X軸中心座標", "視点拡大率", "速度", "X座標", "X軸スクロール率", "Y軸スクロール率", "属性", "フィルタ", "Y軸回転中心点",
        "Y軸速度", "Y軸拡大率", "X軸回転中心点", "X軸拡大率", "X軸スクロール最大率", "X軸速度", "Y座標", "Y軸スクロール最大率",
        "パラメータ1", "パラメータ2", "Y軸中心座標", "パラメータ3",
    };

    private static readonly string[] SMovieLayerInts =
    {
        "X軸中心座標", "視点拡大率", "速度", "X座標", "X軸スクロール率", "Y軸スクロール率", "属性", "描画モード", "描画パラメータ",
        "Y軸回転中心点", "Y軸速度", "Y軸拡大率", "X軸回転中心点", "X軸拡大率", "X軸スクロール最大率", "X軸速度", "Y座標",
        "Y軸スクロール最大率", "Y軸中心座標",
    };

    private static readonly string[] SStandInts =
    {
        "描画モード", "X軸拡大率", "視点拡大率", "フィルタ", "描画パラメータ", "Y座標", "番号", "パラメータ1", "パラメータ2",
        "パラメータ3", "Y軸拡大率", "X座標",
    };

    private static int SDefault(string name) => name switch
    {
        "X軸中心座標" or "Y軸中心座標" or "X軸回転中心点" or "Y軸回転中心点" => -999999,
        "視点拡大率" or "X軸拡大率" or "Y軸拡大率" or "描画パラメータ" => 256,
        "X軸スクロール率" or "Y軸スクロール率" or "X軸スクロール最大率" or "Y軸スクロール最大率" => 100,
        "パラメータ1" or "パラメータ2" or "パラメータ3" => 100,
        "描画モード" => 128,
        _ => 0,
    };

    private sealed class SVarWriter
    {
        private readonly MemoryStream _out = new();

        public byte[] Bytes => _out.ToArray();

        private void I32(int value) => _out.Write(BitConverter.GetBytes(value));

        private void Name(string value)
        {
            _out.Write(ShiftJis.Instance.GetBytes(value));
            _out.WriteByte(0);
        }

        public void Map(SVarMap map)
        {
            I32(map.Lead);
            I32(map.Ints.Count);
            foreach (var (key, value) in map.Ints)
            {
                Name(key);
                I32(value);
            }

            I32(map.Strings.Count);
            foreach (var (key, value) in map.Strings)
            {
                Name(key);
                Name(value);
            }

            I32(map.Arrays.Count);
            foreach (var (key, value) in map.Arrays)
            {
                Name(key);
                I32(value.Length * 4);
                foreach (int item in value)
                {
                    I32(item);
                }
            }

            I32(map.Groups.Count);
            foreach (var (key, value) in map.Groups)
            {
                Name(key);
                Map(value);
            }
        }
    }

    private static byte[] SThumbnailBytes(Image? source, int width, int height)
    {
        var pixels = new byte[width * height * 4];
        if (source?.Duplicate() is Image image)
        {
            image.Convert(Image.Format.Rgba8);
            image.Resize(width, height, Image.Interpolation.Bilinear);
            byte[] rgba = image.GetData();
            for (int i = 0; i + 3 < pixels.Length && i + 3 < rgba.Length; i += 4)
            {
                pixels[i] = rgba[i + 2];
                pixels[i + 1] = rgba[i + 1];
                pixels[i + 2] = rgba[i];
                pixels[i + 3] = 0xFF;
            }
        }

        return pixels;
    }

    private static int SourceLine(NexasScript script, int checkpointIndex)
    {
        int[] code = script.Code;
        for (int i = Math.Min(checkpointIndex + 1, code.Length / 2 - 1); i >= 0; i--)
        {
            if (code[i * 2] == 44)
            {
                return code[i * 2 + 1];
            }
        }

        return 0;
    }

    private bool WriteSSlot(int slot, Image? thumbnail)
    {
        if (!SFormatGame || _vm == null || _game == null || _vm.InFunction || OriginalSlotPath(slot) is not string path)
        {
            return false;
        }

        NexasScript? script = _game.LoadScript(_vm.ScriptName);
        int checkpoint = _vm.LastCheckpoint;
        int at = script != null && checkpoint >= 0 ? FindCheckpoint(script, checkpoint) : -1;
        if (script == null || script.Legacy || at < 0)
        {
            Log($"No checkpoint for this line ({_vm.ScriptName} {checkpoint}); saved in the remake's format.");
            return false;
        }

        NexasVm.State vm = _vm.Capture();
        int numberCount = Math.Max(script.IntVars.Count, 1);
        int stringCount = script.StringVars.Count + vm.Temps.Length;
        var state = new SVarMap();
        foreach (var (name, value) in _a1Game ? ASystemInts : SSystemInts)
        {
            int written = name switch
            {
                "スクリプトラベル" => checkpoint,
                "スクリプト行数" => SourceLine(script, at),
                "数値変数サイズ" => numberCount,
                "文字列変数サイズ" => stringCount,
                "BGM番号" => _bgmNumber,
                _ => value,
            };
            if (name == "BGM番号" && written < 0)
            {
                continue;
            }

            state.Ints.Add(new(name, written));
        }

        string message = _shownText;
        state.Strings.Add(new("イベント名", ""));
        state.Strings.Add(new("システムファイル名", "System.dat"));
        state.Strings.Add(new("スクリプトファイル名", _vm.ScriptName));
        state.Strings.Add(new("セーブタグ", ""));
        state.Strings.Add(new("メッセージ", message));
        state.Strings.Add(new("名前", _shownName));

        var numbers = new int[numberCount];
        foreach (var (key, value) in vm.Ints)
        {
            if (key < numbers.Length)
            {
                numbers[key] = value;
            }
        }

        if (_a1Game)
        {
            state.Arrays.Add(new("ボイスキャラ番号リスト", System.Array.Empty<int>()));
        }

        state.Arrays.Add(new("レジスタ", new[] { 0, -1 }));
        state.Arrays.Add(new("数値変数", numbers));

        state.Groups.Add(new("SE", new SVarMap()));
        if (_a1Game)
        {
            var cg = new SVarMap();
            foreach (var (name, value) in AVisualCgInts)
            {
                cg.Ints.Add(new(name, value));
            }

            var cgs = new SVarMap();
            cgs.Groups.Add(new("0", cg));
            state.Groups.Add(new("ビジュアルCG", cgs));
        }

        var layers = new SVarMap();
        foreach (var (id, sprite) in _layerSprites)
        {
            if (id < 0 || !_layerFiles.TryGetValue(id, out var file))
            {
                continue;
            }

            Vector2 corner = sprite.Position - (sprite.Texture?.GetSize() ?? Vector2.Zero) / 2;
            var layer = new SVarMap();
            foreach (string name in file.Nmv ? SMovieLayerInts : SImageLayerInts)
            {
                int value = name switch
                {
                    "X座標" => (int)Math.Round(corner.X),
                    "Y座標" => (int)Math.Round(corner.Y),
                    "属性" => file.Mode,
                    "X軸拡大率" => (int)Math.Round(sprite.Scale.X * 256),
                    "Y軸拡大率" => (int)Math.Round(sprite.Scale.Y * 256),
                    _ => SDefault(name),
                };
                layer.Ints.Add(new(name, value));
            }

            layer.Strings.Add(new("ファイル名", file.File));
            layers.Groups.Add(new(id.ToString(), layer));
        }

        if (_a1Game)
        {
            var planes = new SVarMap();
            planes.Groups.Add(new("0", layers));
            state.Groups.Add(new("オブジェクト", planes));
        }
        else
        {
            state.Groups.Add(new("オブジェクト", layers));
        }

        var strings = new SVarMap();
        for (int i = 0; i < stringCount; i++)
        {
            string text = i < script.StringVars.Count
                ? vm.Strings.TryGetValue((uint)i, out string? variable) ? variable : ""
                : vm.Temps[i - script.StringVars.Count] ?? "";
            strings.Strings.Add(new(i.ToString(), text));
        }

        state.Groups.Add(new("文字列変数", strings));

        if (_standIds.Count > 0)
        {
            var stands = new SVarMap();
            foreach (var (standSlot, standId) in _standIds)
            {
                var stand = new SVarMap();
                foreach (string name in SStandInts)
                {
                    stand.Ints.Add(new(name, name == "番号" ? standId : name is "X座標" or "Y座標" ? 0 : SDefault(name)));
                }

                stands.Groups.Add(new(standSlot.ToString(), stand));
            }

            state.Groups.Add(new("立ちキャラ", stands));
        }

        state.Groups.Add(new("スクリプト呼び出し", new SVarMap()));
        var flags = new SVarMap();
        flags.Ints.Add(new("0", 0));
        flags.Ints.Add(new("1", 0));
        state.Groups.Add(new("フラグ", flags));
        if (_a1Game)
        {
            var plane = new SVarMap();
            plane.Ints.Add(new("スクロールX座標", 0));
            plane.Ints.Add(new("表示中か", 1));
            plane.Ints.Add(new("スクロールY座標", 0));
            var planeList = new SVarMap();
            planeList.Groups.Add(new("0", plane));
            state.Groups.Add(new("プレーン", planeList));
        }

        DateTime now = DateTime.Now;
        var info = new SVarMap();
        info.Ints.Add(new("キャラクター番号", 0));
        info.Ints.Add(new("セーブ時", now.Hour));
        info.Ints.Add(new("イベント番号", 0));
        info.Ints.Add(new("セーブ分", now.Minute));
        info.Ints.Add(new("セーブ日", now.Day));
        info.Ints.Add(new("セーブ月", now.Month));
        info.Ints.Add(new("セーブ秒", now.Second));
        info.Ints.Add(new("セーブ年", now.Year));
        info.Strings.Add(new("イベント名", ""));
        info.Strings.Add(new("セーブタグ", ""));
        info.Strings.Add(new("メッセージ", STextCodes.Replace(message, "")));

        try
        {
            using var output = new MemoryStream();
            void Block(byte[] block)
            {
                output.Write(BitConverter.GetBytes(block.Length));
                if (block.Length == 0)
                {
                    return;
                }

                byte[] packed = Deflate(block);
                output.Write(BitConverter.GetBytes(packed.Length));
                output.Write(packed);
            }

            var infoWriter = new SVarWriter();
            infoWriter.Map(info);
            var stateWriter = new SVarWriter();
            stateWriter.Map(state);
            Block(infoWriter.Bytes);
            Block(SThumbnailBytes(thumbnail, 48, 36));
            Block(SThumbnailBytes(thumbnail, SThumbWidth, SThumbHeight));
            Block(stateWriter.Bytes);
            Block(System.Array.Empty<byte>());
            output.Write(BitConverter.GetBytes(0));
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            string temp = path + ".tmp";
            File.WriteAllBytes(temp, output.ToArray());
            File.Move(temp, path, true);
            Trace($"## wrote original save {Path.GetFileName(path)}: {_vm.ScriptName} checkpoint {checkpoint}");
            return true;
        }
        catch (Exception exception)
        {
            Log("Couldn't write the original save: " + exception.Message);
            return false;
        }
    }
}
