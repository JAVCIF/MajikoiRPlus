@tool
extends RefCounted
## A NeXAS (GIGA) .pac archive.
##
## Layout:
##   "PAC\0"  u32 file count  u32 pack type
##   file data …
##   file table, Huffman coded with every byte inverted
##   u32 size of the coded file table (last four bytes of the file)
##
## Each table record is 0x4C bytes: a 0x40-byte Shift-JIS name, then u32 offset,
## u32 unpacked size and u32 stored size.
##
## Pack types seen in Majikoi S: 0 (stored as is, the .ogg archives) and 3 and 4
## (every file zlib compressed, even when the stored and unpacked sizes match).
##
## Opening reads only the 12-byte header. The file table is decoded the first time
## the entries are needed, so mounting the whole game folder is instant.

const RECORD_SIZE := 0x4C
const NAME_SIZE := 0x40
const HEADER_SIZE := 12

## Above this many table bytes, decode a byte at a time through a lookup table
## instead of bit by bit (the Voice archive's table is several MB).
const TABLE_DECODE_THRESHOLD := 200000

const SJIS_TABLE_PATH := "res://addons/maji_mount/pac/sjis_table.bin"
const SJIS_TRAIL_COUNT := 189  # trail bytes 0x40..0xFC

static var _sjis_table: PackedByteArray

## Archive name without extension, e.g. "Update2".
var name := ""
var path := ""
var count := 0
var pack_type := 0
var file_length := 0

## Each entry: { name, index, offset, size, packed, archive }
var _entries: Array[Dictionary] = []
var _by_name := {}
var _loaded := false
var _error := ""


## Reads the header. Returns OK, or an error with the reason in last_error().
func open(file_path: String) -> Error:
	path = file_path
	name = file_path.get_file().get_basename()

	var file := FileAccess.open(file_path, FileAccess.READ)
	if file == null:
		_error = "cannot open (" + error_string(FileAccess.get_open_error()) + ")"
		return ERR_CANT_OPEN

	file_length = file.get_length()
	if file_length < HEADER_SIZE + 4:
		_error = "too small to be a PAC archive"
		return ERR_FILE_CORRUPT

	var header := file.get_buffer(HEADER_SIZE)
	if header[0] != 0x50 or header[1] != 0x41 or header[2] != 0x43 or header[3] != 0:
		_error = "missing PAC signature"
		return ERR_FILE_UNRECOGNIZED

	count = header.decode_u32(4)
	pack_type = header.decode_u32(8)
	if count > 1000000:
		_error = "implausible file count %d" % count
		return ERR_FILE_CORRUPT

	return OK


func last_error() -> String:
	return _error


func is_loaded() -> bool:
	return _loaded


## The file table, decoded on first use.
func entries() -> Array[Dictionary]:
	_ensure_table()
	return _entries


func get_entry(file_name: String) -> Dictionary:
	_ensure_table()
	return _by_name.get(file_name.to_lower(), {})


func qualified_path(entry: Dictionary) -> String:
	return "game://" + name + "/" + String(entry["name"])


## Reads and unpacks one file. Returns an empty array on failure (see last_error()).
func read_entry(entry: Dictionary) -> PackedByteArray:
	var file := FileAccess.open(path, FileAccess.READ)
	if file == null:
		_error = "cannot open " + path
		return PackedByteArray()

	file.seek(int(entry["offset"]))
	var stored := file.get_buffer(int(entry["packed"]))
	if stored.size() != int(entry["packed"]):
		_error = String(entry["name"]) + ": archive ended early"
		return PackedByteArray()

	match pack_type:
		0:
			return stored
		3, 4:
			if _is_zlib(stored):
				var unpacked := stored.decompress(int(entry["size"]), FileAccess.COMPRESSION_DEFLATE)
				if unpacked.size() != int(entry["size"]):
					_error = String(entry["name"]) + ": zlib data did not unpack"
					return PackedByteArray()
				return unpacked
			if stored.size() == int(entry["size"]):
				return stored
			_error = String(entry["name"]) + ": not zlib data"
			return PackedByteArray()
		_:
			_error = "%s.pac uses pack type %d, which is not supported yet" % [name, pack_type]
			return PackedByteArray()


func _ensure_table() -> void:
	if _loaded:
		return
	_loaded = true
	if count == 0:
		return

	var file := FileAccess.open(path, FileAccess.READ)
	if file == null:
		_error = "cannot open " + path
		return

	file.seek(file_length - 4)
	var packed_size := file.get_32()
	if packed_size == 0 or packed_size > file_length - HEADER_SIZE - 4:
		_error = "file table size %d does not fit in the archive" % packed_size
		push_warning("[maji_mount] %s.pac: %s" % [name, _error])
		return

	file.seek(file_length - 4 - packed_size)
	var packed := file.get_buffer(packed_size)

	var started := Time.get_ticks_msec()
	var table := _huffman_decode_inverted(packed, count * RECORD_SIZE)
	if table.size() != count * RECORD_SIZE:
		_error = "file table did not decode"
		push_warning("[maji_mount] %s.pac: %s" % [name, _error])
		return

	for i in count:
		var base := i * RECORD_SIZE
		var raw_name := table.slice(base, base + NAME_SIZE)
		var end := raw_name.find(0)
		if end >= 0:
			raw_name = raw_name.slice(0, end)

		var entry := {
			"name": _shift_jis_to_string(raw_name),
			"index": i,
			"offset": table.decode_u32(base + NAME_SIZE),
			"size": table.decode_u32(base + NAME_SIZE + 4),
			"packed": table.decode_u32(base + NAME_SIZE + 8),
			"archive": name,
		}

		if int(entry["offset"]) + int(entry["packed"]) > file_length:
			push_warning("[maji_mount] %s.pac: %s points past the end of the archive" %
				[name, entry["name"]])
			continue

		_entries.append(entry)
		var key := String(entry["name"]).to_lower()
		if not _by_name.has(key):
			_by_name[key] = entry

	var took := Time.get_ticks_msec() - started
	if took > 500:
		print("[maji_mount] %s.pac: %d files (table decoded in %.1fs)" % [name, count, took / 1000.0])


# --- Huffman ---------------------------------------------------------------
# The tree comes first: a 1 bit is an inner node (left subtree, then right subtree),
# a 0 bit is a leaf followed by an 8-bit symbol. Bits are read most significant
# first; while decoding, 0 takes the left branch and 1 the right one. Every byte of
# the table is stored inverted, which is undone as it is read.

class InvertedBits:
	var data: PackedByteArray
	var pos := 0
	var bits_left := 0
	var current := 0

	func _init(bytes: PackedByteArray) -> void:
		data = bytes

	func bit() -> int:
		if bits_left == 0:
			if pos >= data.size():
				return -1
			current = data[pos] ^ 0xFF
			pos += 1
			bits_left = 8
		bits_left -= 1
		return (current >> bits_left) & 1

	func bits(n: int) -> int:
		var value := 0
		for i in n:
			value = (value << 1) | maxi(bit(), 0)
		return value


static func _read_tree(reader: InvertedBits, left: PackedInt32Array, right: PackedInt32Array,
		next: Array) -> int:
	if reader.bit() != 1:
		return reader.bits(8)

	var node: int = next[0]
	next[0] = node + 1
	if node >= 512:
		return 0
	left[node] = _read_tree(reader, left, right, next)
	right[node] = _read_tree(reader, left, right, next)
	return node


static func _huffman_decode_inverted(packed: PackedByteArray, out_length: int) -> PackedByteArray:
	var reader := InvertedBits.new(packed)
	var left := PackedInt32Array()
	var right := PackedInt32Array()
	left.resize(512)
	right.resize(512)
	var next := [256]
	var root := _read_tree(reader, left, right, next)

	var out := PackedByteArray()
	out.resize(out_length)

	if root < 256:
		out.fill(root)
		return out

	var o := 0

	if out_length < TABLE_DECODE_THRESHOLD:
		while o < out_length:
			var n := root
			while n >= 256:
				var b := reader.bit()
				if b < 0:
					return out.slice(0, o)
				n = right[n] if b == 1 else left[n]
			out[o] = n
			o += 1
		return out

	# Large table: finish the byte the tree ended in, then decode whole bytes through a
	# (node, byte) -> (symbols, next node) table.
	var node := root
	while reader.bits_left > 0 and o < out_length:
		node = right[node] if reader.bit() == 1 else left[node]
		if node < 256:
			out[o] = node
			o += 1
			node = root

	var inner_count: int = next[0] - 256
	var emits: Array[PackedByteArray] = []
	emits.resize(inner_count * 256)
	var ends := PackedInt32Array()
	ends.resize(inner_count * 256)

	for s in inner_count:
		for byte in 256:
			var n := s + 256
			var symbols := PackedByteArray()
			for k in 8:
				n = right[n] if ((byte >> (7 - k)) & 1) == 1 else left[n]
				if n < 256:
					symbols.append(n)
					n = root
			emits[s * 256 + byte] = symbols
			ends[s * 256 + byte] = n

	var data := reader.data
	var i := reader.pos
	var size := data.size()
	while i < size and o < out_length:
		var index := (node - 256) * 256 + (data[i] ^ 0xFF)
		for symbol in emits[index]:
			if o >= out_length:
				break
			out[o] = symbol
			o += 1
		node = ends[index]
		i += 1

	return out if o == out_length else out.slice(0, o)


static func _is_zlib(data: PackedByteArray) -> bool:
	return data.size() >= 2 and (data[0] & 0x0F) == 8 and ((data[0] << 8) | data[1]) % 31 == 0


# --- Shift-JIS file names --------------------------------------------------

## Decodes Shift-JIS (code page 932) bytes. Plain ASCII takes a fast path.
static func shift_jis_to_string(bytes: PackedByteArray) -> String:
	return _shift_jis_to_string(bytes)


static func _shift_jis_to_string(bytes: PackedByteArray) -> String:
	# Only call get_string_from_ascii on pure ASCII: Godot logs an error for every byte
	# above 0x7F it meets, which floods the Output panel with Shift-JIS names.
	var is_ascii := true
	for b in bytes:
		if b >= 0x80:
			is_ascii = false
			break
	if is_ascii:
		return bytes.get_string_from_ascii()

	if _sjis_table.is_empty():
		_sjis_table = FileAccess.get_file_as_bytes(SJIS_TABLE_PATH)

	var text := ""
	var i := 0
	while i < bytes.size():
		var b := bytes[i]
		if b < 0x80:
			text += String.chr(b)
			i += 1
		elif b >= 0xA1 and b <= 0xDF:
			text += String.chr(0xFF61 + b - 0xA1)
			i += 1
		elif i + 1 < bytes.size() and ((b >= 0x81 and b <= 0x9F) or (b >= 0xE0 and b <= 0xFC)):
			var lead := b - 0x81 if b <= 0x9F else b - 0xE0 + 31
			var trail := bytes[i + 1]
			var code := 0
			if trail >= 0x40 and trail <= 0xFC and not _sjis_table.is_empty():
				code = _sjis_table.decode_u16((lead * SJIS_TRAIL_COUNT + trail - 0x40) * 2)
			text += String.chr(code) if code != 0 else "?"
			i += 2
		else:
			text += "?"
			i += 1
	return text
