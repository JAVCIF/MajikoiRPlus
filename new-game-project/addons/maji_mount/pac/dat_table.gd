@tool
extends RefCounted
## A NeXAS .dat table (the files in Config.pac: bgm.dat, char.dat, event.dat, stand.dat, ...).
##
## Layout:
##   u32 column count N
##   N × u32 column type: 1 = Shift-JIS string (zero-terminated), 2 = int32
##   rows until the end of the file, each holding N values in column order
##
## There is no row count; the file ends after the last row. system.dat is not a table
## (it is the engine's own settings block) and fails to parse here on purpose.

const PacArchive := preload("res://addons/maji_mount/pac/pac_archive.gd")

const TYPE_STRING := 1
const TYPE_INT := 2
const MAX_COLUMNS := 256

var column_types := PackedInt32Array()
## Each row is an Array of String / int, in column order.
var rows: Array = []
var error := ""


## Returns true when the bytes are a well-formed table that ends exactly at the last row.
func parse(bytes: PackedByteArray) -> bool:
	column_types = PackedInt32Array()
	rows = []
	error = ""

	if bytes.size() < 4:
		error = "too small to be a table"
		return false

	var columns := bytes.decode_u32(0)
	if columns == 0 or columns > MAX_COLUMNS or 4 + columns * 4 > bytes.size():
		error = "not a table (column count %d)" % columns
		return false

	for i in columns:
		var kind := bytes.decode_u32(4 + i * 4)
		if kind != TYPE_STRING and kind != TYPE_INT:
			error = "not a table (unknown column type %d)" % kind
			column_types = PackedInt32Array()
			return false
		column_types.append(kind)

	var p := 4 + columns * 4
	var size := bytes.size()
	while p < size:
		var row := []
		row.resize(columns)
		for c in columns:
			if column_types[c] == TYPE_INT:
				if p + 4 > size:
					error = "row %d ends early" % rows.size()
					return false
				row[c] = bytes.decode_s32(p)
				p += 4
			else:
				var end := bytes.find(0, p)
				if end < 0:
					error = "row %d has an unterminated string" % rows.size()
					return false
				row[c] = PacArchive.shift_jis_to_string(bytes.slice(p, end))
				p = end + 1
		rows.append(row)

	return true


func column_count() -> int:
	return column_types.size()


## "0 str", "1 int", ... for headers.
func column_label(index: int) -> String:
	return "%d %s" % [index, "str" if column_types[index] == TYPE_STRING else "int"]


func to_csv_lines() -> Array[PackedStringArray]:
	var lines: Array[PackedStringArray] = []
	var header := PackedStringArray()
	for c in column_count():
		header.append(column_label(c))
	lines.append(header)
	for row in rows:
		var line := PackedStringArray()
		for value in row:
			line.append(str(value))
		lines.append(line)
	return lines
