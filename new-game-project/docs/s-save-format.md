# Majikoi S save format (MajikoiS.exe)

Folder: My Documents + `system.dat` row 0 column 6 (`みなとそふと\真剣で私に恋しなさい！Ｓ\`) + `Save\`.
S is a non-Unicode program, so on a non-Japanese Windows the folder names are the Shift-JIS bytes read in the
system ANSI code page (on cp1252: `‚Ý‚È‚Æ‚»‚Ó‚Æ\<U+0090>^Œ•‚ÅŽ„‚É—ö‚µ‚È‚³‚¢<U+0081>I‚r\Save`).

Files: `Config.dat` (u32 110, …), `Script.dat` (u32 100, like the original), `ScriptSupoprt.dat`, `SaveNNN.dat`.
Slot numbering as in the original: `Save%03d.dat` = index + 1; autosaves from Save100.

## SaveNNN.dat (writer `sub_555950`)

No version header. Blocks are `u32 raw, u32 packed, zlib` (`raw == 0` → no data), in this order:

1. info variable map (186 bytes here): ints セーブ年/月/日/時/分/秒, イベント番号; strings イベント名, セーブタグ, メッセージ
2. small thumbnail 48×36 BGRA (6912)
3. thumbnail 144×108 BGRA (62208)
4. main state variable map (`dword_83FE38`, `sub_4E42D0`)
5. backlog: records of 1040 bytes (4160 = 4 lines; text at +16, Shift-JIS, then stale memory)
6. `u32` count of choice snapshots (`dword_83A4F8`), then per snapshot: state variable map, backlog block, int vector block
7. (tail in the samples: raw-0 block, then a 4-byte int vector)

### Variable map (`sub_4E42D0`)

```
u32 0
u32 n; n × (name\0, i32)                 integers
u32 n; n × (name\0, value\0)             strings
u32 n; n × (name\0, u32 bytes, i32[])    int arrays (レジスタ, 数値変数)
u32 n; groups: name\0, entries keyed by index, each with its own int/string property maps
```

Groups seen: 選択肢無効, オブジェクト (layers: ファイル名, X座標, Y座標, X軸拡大率 …), 文字列変数 (script string
variables by index), 立ちキャラ (stands: 番号 = stand row, X座標, Y座標, 描画モード …), スクリプト呼び出し (call
stack), フラグ, 選択肢 (current choices).

### Fields that matter for resuming

| Field | Meaning |
|---|---|
| strings スクリプトファイル名 | current script (e.g. `X2_0001_0.bin`) |
| ints スクリプトラベル | checkpoint: the `op 29` argument to resume at (43156 → the ChoiceShow line) |
| ints スクリプト行数 | source line (`op 44`), informational |
| array 数値変数 | script number variables (数値変数サイズ = 298) |
| group 文字列変数 | script string variables (文字列変数サイズ = 6) |
| ints BGM番号, BGM音量 | music |
| ints CG番号 | CG |
| ints 表情番号, キャラクター番号; strings 名前 | face, speaker |

## Remake support (ScenePlayer.SSlots.cs)

- Folder: `system.dat` name under My Documents; tries the Unicode name and the ANSI-code-page spelling the game
  creates on non-Japanese Windows (Shift-JIS bytes read as the ANSI code page, undefined bytes kept as U+0080–U+009F).
- Slot mapping: remake manual slot n ↔ `Save(n+1).dat` (n < 99); remake autosave 100+k ↔ `Save(100+k).dat`
  (the game's autosaves are indices 99..119, rotated by `sub_5564A0`).
- Blocks with a small int vector store `packed = 2 × raw` and omit the zlib checksum; read them by length.
- 文字列変数 holds the script's string variables first (`NAME`, …), then the engine's 4 temporary strings.
- Reading resumes at the `op 29` checkpoint スクリプトラベル, restores 数値変数 / 文字列変数, layers (オブジェクト:
  ファイル名, X座標, Y座標, 属性 = load flags, X/Y軸拡大率), stands (立ちキャラ: slot → 番号) and BGM番号.
- Writing builds the state from the engine defaults seen in real saves (76 system ints), with checkpoint, source line
  (`op 44` before the checkpoint), variables, layers, stands, BGM, message and speaker from the remake; no backlog
  and no choice snapshots.

## A-series (A-1 to Plus)

Same file layout and variable maps as S (checked against original A-4 saves). Differences in the state map:

- System ints: a different set of about 50 keys (see `ASystemInts`), e.g. `プレーン番号`, `表情番号` = -2, `選択用バンク番号` = 99.
- Arrays: `ボイスキャラ番号リスト` (empty) before `レジスタ` and `数値変数`.
- Groups: `SE`, `ビジュアルCG` (`<0>` with CG draw settings), `オブジェクト`, `文字列変数`, `立ちキャラ`, `スクリプト呼び出し`, `フラグ`, `プレーン` (`<0>`: `スクロールX座標`, `表示中か`, `スクロールY座標`).
- `オブジェクト` nests layers under a plane: `オブジェクト/<plane>/<layer>`.
- Layers can carry `描画モード` = 128 with `描画パラメータ` as alpha (0-256).
- Save folder: `Documents\みなとそふと\真剣で私に恋しなさい！Ａ－N\Save`. The `－` in that name is bytes 81 7C, which only form a valid folder name on a Japanese locale; elsewhere the original can't save.
