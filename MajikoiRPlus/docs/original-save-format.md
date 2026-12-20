# Original Majikoi! (Majikoi.exe) save format

Worked out from `Majikoi.exe` in IDA and the saves in `Documents\Minato Soft\Majikoi\Save`.
The save base is My Documents + `System.dat` field 13 (`Minato Soft\Majikoi`) + `Save\`.

All files start with a u32 version, `100`. "Block" below means `u32 raw size, u32 packed size, zlib data`
(written by `sub_524A70`, read back by `sub_5248D0`).

## Config.dat (load `sub_4083F0`, save `sub_408930`)

Ten blocks, in this order:

| # | Size | Engine | Meaning |
|---|---|---|---|
| 0 | 0x6D8 (438 ints) | `dword_632608` | Settings struct. Defaults: `sub_407FD0` + `sub_4083F0`. Bound to the config menu in `sub_4026A0` (56-byte item records holding field pointers). Not mapped to button rows yet. |
| 1 | 1000 ints | `dword_64B450` | Script array, builtins 352 set / 353 get (remake: `Arrays[1352]`) |
| 2 | 58 ints | `dword_64B498` | One per `bgm.dat` row: music heard. Builtins 356/357 (`Arrays[1356]`) |
| 3 | 961 ints | `dword_64B468` | One per `visual.dat` row: CG seen. Builtins 354/355 (`Arrays[1354]`) |
| 4 | 20 ints | `dword_64B480` | One per `scene.dat` row: replays. Builtins 358/359 (`Arrays[1358]`) |
| 5 | 477 ints | `dword_64B4C8` | One per `char.dat` row: voice on/off (checked in `sub_4506D0`) |
| 6 | 477 ints | `dword_64B4E0` | One per `char.dat` row: name colour, packed RGB, built by `sub_408CD0` |
| 7 | 11 x 3 ints | `dword_64B4F8` | `fontcolor.dat` rows: R,G,B in 0..16 (x16 = 0..255) |
| 8 | 156 ints | `dword_64B510` | One per `event.dat` row: events seen. Builtins 360/361 (`Arrays[1360]`) |
| 9 | 37 ints | `dword_64B4B0` | One per `mascot.dat` row |

## Script.dat (save `sub_43C220`, load `sub_43C520`)

Repeated until end of file: `name\0` (Shift-JIS, e.g. `ACT_A_OP.bin`), then two blobs, each
`u32 raw` followed, only if raw > 0, by `u32 packed` + zlib data.

- Blob 1: one byte per script instruction, 1 = that instruction has run (read text / skip).
  Same indexing as the remake's read key `"{script}:{ip}"`.
- Blob 2: 20-byte records (choice history; not used by the remake yet).

## SaveNNN.dat (save `sub_450A80`, load `sub_451530`, swap `sub_453150`)

`NNN` = slot + 1. Slots >= 119 skip the info block.

1. u32 `100`, u32 `788724`.
2. Block, 54328 bytes (13582 ints): thumbnail pixels (ints 0..13299), title/location text
   from int 13300, a string from int 13556, ints 13572..13575, then the date and time in
   13576..13581 (year, month, day, hour, minute, second).
3. Block, 734396 bytes (0xB34BC): a raw copy of the engine's global state, `0x57F148 .. 0x632604`.
   The load path does `memcpy(&unk_57F148, data, 0xB34BC)`. Fields still to be mapped: script, IP, stack, variables,
   layers, stands, BGM.
4. Further blocks: the backlog (name, `@n`, voice id, text), and more.

### SaveNNN.dat, full layout (from `sub_451530`)

1. u32 `100`, u32 `788724`.
2. Info block (54328 bytes, see above). The loader skips it (`sub_458390`).
3. State block (734396 bytes), copied straight into `0x57F148`.
4. 1000 small blobs, one per `0x632DD0 + 24*i` vector (`sub_40E3B0`); each is `u32 raw` (0 = empty) followed,
   only if raw > 0, by `u32 packed` + zlib data. All empty in the saves seen so far.
5. Backlog block: 1032-byte records (`int`, `int`, then text such as `Kosugi@n@vT00440001 This is …`).
6. u32 count, then that many rewind snapshots, each holding a state block, the 1000 blobs and a backlog block
   (`sub_454550`).

### Known fields in the state block (address = engine address; file offset = address - 0x57F148)

| Address | Meaning | Seen |
|---|---|---|
| `0x630838` | Current system script name (`sub_44E700` copies it here) | `System.dat` |
| `0x630878` | Current story script name | `ACT_A_OP.bin`, `ACT_T_チュートリアル.bin` |
| `0x63215C` | Copy of `dword_57EEEC` | 131072, 4 |
| `0x632164` | ? | 200, 10, 10000 |
| `0x632168` | Script object +524: instruction position | 410, 5195, 4951 |
| `0x63216C` | Script object +528: last save-point position | 394, 4536, 4306 |
| `0x632170` | Script object's int vector (+44..+48), copied in | 1, 2, 3 … |

Regions that are mostly a fixed template (1000 records with one field set): `0x57F1A8-0x5ED708`,
`0x5ED708-0x6176E8`, `0x6176E8-0x61EA68`, `0x61EA68-0x6286A8`. The parts that change with the scene
are `0x6286A8-0x62DFB8` (probably layers and sprites), `0x630838-0x6311B8` (strings) and `0x63215C-0x632604`.

### Sprite table: `0x6286A8`, 100 records of 0xE4 (228) bytes

Written by `sub_44B1E0` (create/replace) and the `sub_44BFE0 … sub_44DAF0` family (one setter per field).
Record = `0x6286A8 + 228 * slot`.

| Offset | Meaning |
|---|---|
| +0x00 | id (stand row; -1 = empty slot). Seen: 16572, 16541, 13271, 13643 |
| +0x04, +0x08 | x, y (`sub_44BFE0`) |
| +0x0C | mode / flag |
| +0x10..+0x18 | three values, 100 by default (colour %, ×?) |
| +0x1C | blend kind, from {0,16,32,128,256,512,0x100000} (`sub_44D970`) |
| +0x20 | blend amount, value·256/100 |
| +0x24..+0x2C | rotation group (`sub_44DAF0`) |
| +0x30, +0x34 | scale x, y, value·256/100 (`sub_44C1D0`) |
| +0x38..+0xE0 | further effect groups (`sub_44C320`, `sub_44C6E0`, `sub_44C810`, …) |
| +0x4C | alpha, value·256/100 (`sub_44C0A0`) |

### Other fields that differ between saves

| Address | Guess |
|---|---|
| `0x62F438`, `+4` | sound/BGM channel record; `+4` = 57 (a `bgm.dat` row) while music plays |
| `0x62F47C..0x62F484` | volume-like values 100, 0, 100 |
| `0x6308B8 …` (64-byte strings up to `0x630CB8`) | chapter/location titles, used for the save's title text |
| `0x630D78` | current message text |
| `0x6311D0 …` | a date/time (year, month, day, …) |
| `0x632278` | a stand id (current speaker?) |
| `0x632280` | ? (720, 758, 829) |

## Slot files, resolved (Majikoi.exe)

Numbering: `Save%03d.dat` with the engine index + 1.
Manual slots are indices 0–98 (Save001–Save099).
Autosaves are indices 99–118 (Save100–Save119): `sub_4540F0` shifts Save118→Save119 … Save100→Save101, then writes index 99.

File: `u32 100`, `u32 788724` (sum of the two raw sizes), then the info block and state block (each `u32 raw`, `u32 packed`, zlib), 1000 `u32 0` (empty vectors), the backlog block, `u32` rewind count.

Info block (54328 bytes):
- `[0, 53200)` thumbnail, 133×100, BGRX, top-down
- `[53200, 54224)` message text
- int 13574 speaker `char.dat` row, int 13575 face stand
- ints 13576..13581 year, month, day, hour, minute, second

State block (raw copy of `0x57F148..0x632604`; `sub_451F40` rebuilds the scene from it):

| Address | Meaning |
|---|---|
| `0x630878` | script name (Shift-JIS, 64 bytes) |
| `0x632168` | checkpoint of the current line. Load finds the `op 29, arg == value` instruction and resumes there (`sub_51F410`). |
| `0x63216C` | previous checkpoint |
| `0x632170` | script local variables (the VM's int vector, one int per `IntVars` name) |
| `0x632164` | value passed to the script loader, kept as is |
| `0x63215C` | engine mode (`dword_57EEEC`) |
| `0x62F438` | 64 sound channels of 80 bytes: name[64], flag, volume +0x44, +0x4C. A stopped channel has its first byte zeroed. |
| `0x6286A8` | 100 sprite records (see above). Record index = stand slot. |
| `0x632280` | background `visual.dat` row (-1 none), then 4 ints; `0x632294..0x6322B8` camera |
| `0x6322BC` | BGM `bgm.dat` row (-1 none), volume, ?, volume |
| `0x6322CC` | second music channel, same layout |
| `0x630D78` | message text (1024), `0x631178` speaker name (64) |
| `0x632278`, `0x63227C` | speaker `char.dat` row, face stand |

Defaults in a fresh state (everything else 0), from `sub_438430` and real saves:
- -1 at `0x57F1A8` (stride 0x1C4) ×1000, `0x5ED728` (stride 0xAC) ×1000, `0x6176E8` (stride 0x128) ×101, `0x61EAB0` (stride 0x28) ×999, `0x6286A8` (stride 0xE4) ×100
- -1 at `0x632270`, `0x632280`, `0x6322BC`, `0x6322CC`, `0x6323C8`, `0x6323D8`, `0x632400`, `0x632168`
- 100 at `0x632288..0x632290`, `0x6322C0`, `0x6322C8`, `0x6323F4`
- 256 at `0x632294`, `0x632298`, `0x6322B8`, `0x632354`, `0x632360`, `0x632364`, `0x63237C`
- 400 at `0x63229C`, `0x632358`, `0x632368`; 300 at `0x6322A0`, `0x63236C`; 150 at `0x63235C`
- `0x630838` = "System.dat"

### Writing slots (remake → original)

`ScenePlayer.OriginalSlots.cs` `WriteOriginalSlot` builds the state from the defaults above, then sets:
- script name, mode 4 (`0x63215C`), checkpoint (`0x632168`, `0x63216C`) = the VM's last `op 29`
- locals, stands (id, colour 100×3, 128, 256, scale 256, alpha)
- background row, BGM row, message text, speaker name/char/face
- `0x6323C8` = 0 (message window open; `sub_450930` sets -1 when it closes, load opens it when ≥ 0)

The tail is 1000 × `u32 0` (empty vectors, `sub_40E5A0`), `u32 0` (empty backlog, `sub_457910`), `u32 0` (no rewind snapshots).
A slot falls back to the remake's JSON when the line has no checkpoint or a nested script call is active (`0x632270` call frames of 82 ints at `0x62DFB8` are not written yet).

Not written yet: `0x632164` (entry label), sound-effect channels, `0x61EA68` effect layers, `0x6322E8` transition parameters, choice strings at `0x6308B8`.

## Original Steam editions

The two English installs share the executable and native slot layout. The small
`ReplaySeen.bin` placeholder has 11,187 bytes and the full script has 1,508,059.
The launcher checks the script archive and the player checks the mounted entry.

The embedded `src/Game/OriginalPositions.json` maps script names to three arrays.
The first contains the unpatched and patched instruction counts followed by
the unpatched and patched checkpoint counts. The next two arrays describe
checkpoint and instruction ranges respectively. Each triple gives the
unpatched start, patched start and run length. Equal instruction counts mark
unchanged scripts. A gap in a changed script has no established equivalent.

The mapping was built from these SHA-256 hashes of `Script.pac`.

| Edition | SHA-256 |
| --- | --- |
| Unpatched | `D6753F289927C15732602A15A09A5EF722F3C80B69BD5169E1BCF5FB9F64492C` |
| Patched | `A2C36F6CD761E53CB2D4A1A006748B4506CCE50A5C337D5D809F62A7B5F7854E` |

Dialogue was aligned in script order by voice ID or raw text. Between matching
lines, checkpoint blocks were compared using their instructions and resolved
strings, ignoring source line numbers. Instruction offsets carry across only
for blocks of equal length. Native dialogue slots have no edition marker, so
the saved message is checked against the active script before resuming.
A position without a match requires the installation it came from.

Native `Script.dat` can mix checkpoint and instruction arrays. Array length
identifies the indexing scheme per script. The launcher keeps the existing
length on write and stores separate read histories for the two editions.
