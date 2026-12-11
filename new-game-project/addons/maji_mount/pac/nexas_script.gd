@tool
extends RefCounted
## A NeXAS compiled script (.bin in Script.pac and the Update*.pac archives).
##
## Layout read by MajikoiS.exe (sub_4E67E0), all little-endian:
##   u32 n, n × (u32 op, u32 arg)    shared start-up code (the same in every scene)
##   u32 n, n × (u32 op, u32 arg)    main code
##   u32 n, n × zero-ended string    string constants (Shift-JIS)
##   u32 n, names                    int variables
##   u32 n, names                    string variables
##   u32 n, n × 68 bytes             records
##   then functions until the end:  u32 id, u32 n + n × 8 bytes, u32 n + code,
##                                   two string tables, u32 n + n × 68 bytes
## The engine stops quietly at the end of the file, so tables may be cut short.
##
## Older scripts (the ACT_*.bin set) have no start-up block, so the main code comes
## first and op 29 pushes a string. Both are read; `legacy` tells which.
##
## The VM (sub_4E5920) has two registers, r0 and r1. The ops that matter for reading:
##   0 LOAD n       r0 = n          (an index into strings when the next op takes a string)
##   5 ARG k        push r0 as a call argument; k = 1 pushes strings[r0]
##   7 CALL x       call function x & 0xFFFF with x >> 16 arguments (bit 15: script function)
##   29 MSG n       start of message n (for the read-text flags)
##   44 LINE n      source line
##   63 JMP / 64 JZ / 65 JNZ  jump to instruction n
## In Majikoi S, function 425 sets the speaker name and function 93 shows a message.

const PacArchive := preload("res://addons/maji_mount/pac/pac_archive.gd")

const CALL_SPEAKER := 425
const CALL_MESSAGE := 93

const OP_NAMES := {
	0: "LOAD", 4: "PUSH", 5: "ARG", 6: "POP", 7: "CALL", 8: "GETVAR", 9: "ADD", 10: "SUB",
	11: "MUL", 12: "DIV", 13: "MOD", 14: "SETVAR", 15: "LOR", 16: "LAND", 17: "OR", 18: "AND",
	19: "XOR", 20: "NOT", 21: "LE", 22: "GE", 23: "LT", 24: "GT", 25: "EQ", 26: "NE",
	27: "SCOPE", 28: "WAIT", 29: "MSG", 34: "INC", 35: "DEC", 43: "LNOT", 44: "LINE",
	45: "SHR", 46: "SHL", 47: "ADDSET", 48: "SUBSET", 49: "MULSET", 50: "DIVSET",
	51: "MODSET", 52: "ORSET", 53: "ANDSET", 54: "XORSET", 55: "SHRSET", 56: "SHLSET",
	61: "OP61", 62: "RET", 63: "JMP", 64: "JZ", 65: "JNZ", 66: "TOINT",
}
## Ops whose argument 1 means "use strings[r0]".
const STRING_OPS := [5, 9, 25, 26, 47, 62]

var legacy := false
## Interleaved op, arg pairs (args as signed 32-bit).
var init_code := PackedInt32Array()
var code := PackedInt32Array()
var strings := PackedStringArray()
var int_vars := PackedStringArray()
var string_vars := PackedStringArray()
var record_count := 0
## { "id": int, "code": PackedInt32Array, "strings": PackedStringArray }
var functions: Array[Dictionary] = []
var truncated := false
var error := ""

var _bytes := PackedByteArray()
var _p := 0


func parse(bytes: PackedByteArray) -> bool:
	_bytes = bytes
	error = ""
	if bytes.size() < 12:
		error = "too small for a script"
		return false
	if _parse_engine():
		legacy = false
		return true
	if _parse_legacy():
		legacy = true
		return true
	error = "not a NeXAS script"
	return false


func instruction_count() -> int:
	return code.size() / 2


# --- Reading -------------------------------------------------------------------

func _parse_engine() -> bool:
	_reset()
	var size := _bytes.size()
	var n := _u32()
	if n < 0 or 8 + n * 8 > size:
		return false
	init_code = _code(n)
	n = _u32()
	if n <= 0 or _p + n * 8 > size:
		return false
	code = _code(n)
	if not _plausible_table():
		return false
	strings = _strings()
	_read_tail()
	return true


func _parse_legacy() -> bool:
	_reset()
	var n := _u32()
	if n <= 0 or 4 + n * 8 > _bytes.size():
		return false
	code = _code(n)
	if not _plausible_table():
		return false
	strings = _strings()
	int_vars = _strings()
	record_count = _u32()
	return true


func _read_tail() -> void:
	int_vars = _strings()
	string_vars = _strings()
	record_count = _u32()
	_p += record_count * 68
	while _p + 4 <= _bytes.size():
		var id := _u32()
		_p += _u32() * 8
		var function_code := _code(_u32())
		var function_strings := _strings()
		_strings()
		_p += _u32() * 68
		functions.append({ "id": id, "code": function_code, "strings": function_strings })
		if functions.size() > 4096:
			break


func _reset() -> void:
	_p = 0
	init_code = PackedInt32Array()
	code = PackedInt32Array()
	strings = PackedStringArray()
	int_vars = PackedStringArray()
	string_vars = PackedStringArray()
	record_count = 0
	functions = []
	truncated = false


## A string table must fit in what is left of the file.
func _plausible_table() -> bool:
	if _p + 4 > _bytes.size():
		return false
	var n := _bytes.decode_u32(_p)
	return n <= _bytes.size() - _p - 4


func _u32() -> int:
	if _p + 4 > _bytes.size():
		_p = _bytes.size()
		truncated = true
		return 0
	var value := _bytes.decode_u32(_p)
	_p += 4
	return value


func _code(count: int) -> PackedInt32Array:
	var end := mini(_p + count * 8, _bytes.size())
	if end < _p + count * 8:
		truncated = true
	end -= (end - _p) % 8
	var out := _bytes.slice(_p, end).to_int32_array()
	_p = end
	return out


func _strings() -> PackedStringArray:
	var out := PackedStringArray()
	var count := _u32()
	var size := _bytes.size()
	for i in count:
		if _p >= size:
			truncated = true
			break
		var end := _bytes.find(0, _p)
		if end < 0:
			end = size
			truncated = true
		out.append(PacArchive.shift_jis_to_string(_bytes.slice(_p, end)))
		_p = end + 1
	return out


# --- Views ------------------------------------------------------------------------

## The script's messages in order: [{ "speaker", "voice", "text", "raw" }].
func dialogue() -> Array[Dictionary]:
	var out: Array[Dictionary] = []
	if legacy:
		_legacy_dialogue(out)
		return out

	var pending := PackedStringArray()  # string arguments since the last call
	var speaker := ""
	var n := code.size()
	var i := 0
	while i < n:
		var op := code[i]
		var arg := code[i + 1]
		if op == 5 and arg == 1 and i >= 2 and code[i - 2] == 0:
			var index := code[i - 1]
			if index >= 0 and index < strings.size():
				pending.append(strings[index])
		elif op == 7:
			var function := arg & 0xFFFF
			if function == CALL_SPEAKER and not pending.is_empty():
				speaker = pending[0].trim_prefix("@")
			elif function == CALL_MESSAGE and not pending.is_empty():
				out.append(_message(speaker, pending[0]))
				speaker = ""
			pending = PackedStringArray()
		i += 2

	if out.is_empty():
		_legacy_dialogue(out)
	return out


## Older layout, or no message calls: messages are the strings that look like text,
## in the order the code first uses them; a short plain string just before is the speaker.
func _legacy_dialogue(out: Array[Dictionary]) -> void:
	var seen := {}
	var previous := ""
	var n := code.size()
	var i := 0
	while i < n:
		var op := code[i]
		var arg := code[i + 1]
		var index := -1
		if legacy and op == 29:
			index = arg
		elif not legacy and op == 5 and arg == 1 and i >= 2 and code[i - 2] == 0:
			index = code[i - 1]
		if index >= 0 and index < strings.size():
			var text := strings[index]
			if _looks_like_message(text):
				if not seen.has(index):
					seen[index] = true
					out.append(_message(previous, text))
				previous = ""
			elif text.length() > 0 and text.length() <= 24 and not text.contains(".") \
					and not text.begins_with("@v"):
				previous = text.trim_prefix("@")
		i += 2


static func _looks_like_message(text: String) -> bool:
	return text.contains("「") or text.contains("『") or text.contains("\"") \
		or (text.begins_with("@v") and text.length() > 14)


static func _message(speaker: String, raw: String) -> Dictionary:
	var voice := ""
	var text := raw
	var at := text.find("@v")
	if at >= 0:
		var end := at + 2
		while end < text.length() and _is_id_char(text.unicode_at(end)):
			end += 1
		voice = text.substr(at + 2, end - at - 2)
		text = text.substr(0, at) + text.substr(end)
	return { "speaker": speaker, "voice": voice, "text": clean_text(text), "raw": raw }


static func _is_id_char(c: int) -> bool:
	return (c >= 48 and c <= 57) or (c >= 65 and c <= 90) or (c >= 97 and c <= 122) or c == 95


## Strips the engine's control codes: @n is a line break; @s, @t, @w and @m take digits,
## @h a face id, @k waits for a click.
static func clean_text(text: String) -> String:
	var out := ""
	var i := 0
	var n := text.length()
	while i < n:
		var c := text[i]
		if c == "@" and i + 1 < n:
			var code_char := text[i + 1]
			if code_char == "n":
				out += "\n"
				i += 2
				continue
			if code_char == "k":
				i += 2
				continue
			if code_char in ["s", "t", "w", "m"]:
				var j := i + 2
				while j < n and j < i + 6 and text.unicode_at(j) >= 48 and text.unicode_at(j) <= 57:
					j += 1
				if j > i + 2:
					i = j
					continue
			if code_char == "h" or code_char == "v":
				var j := i + 2
				while j < n and _is_id_char(text.unicode_at(j)):
					j += 1
				i = j
				continue
		out += c
		i += 1
	return out.strip_edges()


## Dialogue as plain text, one block per message.
func dialogue_text() -> String:
	var lines := PackedStringArray()
	for message in dialogue():
		var head := String(message["speaker"])
		if String(message["voice"]) != "":
			head += "  [%s]" % message["voice"]
		if head.strip_edges() != "":
			lines.append(head.strip_edges())
		lines.append(String(message["text"]))
		lines.append("")
	return "\n".join(lines)


## Every string constant, numbered.
func strings_text() -> String:
	var lines := PackedStringArray()
	for i in strings.size():
		lines.append("%5d  %s" % [i, strings[i].replace("\n", "\\n")])
	return "\n".join(lines)


## A listing of the main code (and functions), with string arguments shown.
func disassembly(limit: int = 400000) -> String:
	var lines := PackedStringArray()
	lines.append("; %s layout · %d instructions · %d strings · %d int vars · %d string vars" % [
		"older" if legacy else "engine", instruction_count(), strings.size(), int_vars.size(),
		string_vars.size()])
	if truncated:
		lines.append("; the file ends early; the engine reads the missing tables as empty")
	lines.append("")
	_disassemble(code, strings, lines, limit)
	for function in functions:
		lines.append("")
		lines.append("function %d:" % int(function["id"]))
		_disassemble(function["code"], function["strings"], lines, limit)
	return "\n".join(lines)


func _disassemble(program: PackedInt32Array, table: PackedStringArray, lines: PackedStringArray,
		limit: int) -> void:
	var n := program.size()
	var i := 0
	while i < n and lines.size() < limit:
		var op := program[i]
		var arg := program[i + 1]
		var name: String = OP_NAMES.get(op, "OP%d" % op) if not legacy else "OP%d" % op
		var note := ""
		if not legacy:
			if op == 0 and i + 3 < n and program[i + 2] in STRING_OPS and program[i + 3] == 1 \
					and arg >= 0 and arg < table.size():
				note = "  ; " + _quote(table[arg])
			elif op == 7:
				var function := arg & 0xFFFF
				var argc := (arg >> 16) & 0xFFFF
				if (function & 0x8000) != 0:
					note = "  ; script function %d, %d args" % [function ^ 0x8000, argc]
				else:
					note = "  ; fn_%03d, %d args%s" % [function, argc, _call_label(function)]
			elif op == 63 or op == 64 or op == 65:
				note = "  ; -> %d" % arg
		elif op == 29 and arg >= 0 and arg < table.size():
			note = "  ; " + _quote(table[arg])
		lines.append("%6d  %-7s %d%s" % [i / 2, name, arg, note])
		i += 2
	if i < n:
		lines.append("; … listing cut at %d lines" % limit)


static func _call_label(function: int) -> String:
	if function == CALL_MESSAGE:
		return " (message)"
	if function == CALL_SPEAKER:
		return " (speaker)"
	return ""


static func _quote(text: String) -> String:
	var shown := text.replace("\n", "\\n")
	if shown.length() > 120:
		shown = shown.substr(0, 117) + "…"
	return "\"" + shown + "\""
