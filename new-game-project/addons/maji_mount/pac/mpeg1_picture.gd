@tool
extends RefCounted
## Decodes one MPEG-1 picture (all of its slices) into Y, Cb and Cr planes.
##
## A port of the decoding loop of pl_mpeg (Dominic Szablewski, MIT licence), checked
## against ffmpeg's output on Majikoi S's Effect.pac movies.
##
## Fill in the inputs, call decode(), read y / cb / cr. Each picture owns its output
## planes and only reads the reference planes, so B pictures can be decoded on worker
## threads while the next reference picture is decoded.

const PICTURE_I := 1
const PICTURE_P := 2
const PICTURE_B := 3

# --- Inputs -----------------------------------------------------------------

## The whole elementary stream; padded with zero bytes at the end. Read only.
var bytes := PackedByteArray()
## Byte offsets of this picture's slice start codes.
var slices := PackedInt32Array()
var type := 0
var mb_width := 0
var mb_height := 0
var intra_quant := PackedInt32Array()
var non_intra_quant := PackedInt32Array()
var forward_full := false
var forward_r := 0
var backward_full := false
var backward_r := 0
## Reference planes: [y, cb, cr]. Forward is used by P and B, backward by B.
var forward: Array = []
var backward: Array = []

# --- Outputs ----------------------------------------------------------------

var y := PackedByteArray()
var cb := PackedByteArray()
var cr := PackedByteArray()
## True when a slice held an invalid code; the picture is still usable.
var damaged := false

# --- State ------------------------------------------------------------------

var _pos := 0
var _end := 0
var _bad := false
var _luma_width := 0
var _chroma_width := 0
var _quant := 1
var _dc0 := 128
var _dc1 := 128
var _dc2 := 128
var _fw_h := 0
var _fw_v := 0
var _bw_h := 0
var _bw_v := 0
var _fw_set := false
var _bw_set := false
var _row := 0
var _col := 0
var _block := PackedInt32Array()

var _zig_zag := PackedInt32Array()
var _premultiplier := PackedInt32Array()
var _t_increment := PackedInt32Array()
var _t_type := PackedInt32Array()
var _t_cbp := PackedInt32Array()
var _t_motion := PackedInt32Array()
var _t_dc_luma := PackedInt32Array()
var _t_dc_chroma := PackedInt32Array()
var _t_dct := PackedInt32Array()


func decode() -> void:
	_zig_zag = PackedInt32Array(ZIG_ZAG)
	_premultiplier = PackedInt32Array(PREMULTIPLIER)
	_t_increment = PackedInt32Array(TREE_MB_ADDRESS_INCREMENT)
	if type == PICTURE_I:
		_t_type = PackedInt32Array(TREE_MB_TYPE_I)
	elif type == PICTURE_P:
		_t_type = PackedInt32Array(TREE_MB_TYPE_P)
	else:
		_t_type = PackedInt32Array(TREE_MB_TYPE_B)
	_t_cbp = PackedInt32Array(TREE_CODED_BLOCK_PATTERN)
	_t_motion = PackedInt32Array(TREE_MOTION_CODE)
	_t_dc_luma = PackedInt32Array(TREE_DC_SIZE_LUMA)
	_t_dc_chroma = PackedInt32Array(TREE_DC_SIZE_CHROMA)
	_t_dct = PackedInt32Array(TREE_DCT_COEFF)
	_block.resize(64)
	_block.fill(0)

	_luma_width = mb_width * 16
	_chroma_width = mb_width * 8
	y.resize(_luma_width * mb_height * 16)
	cb.resize(_chroma_width * mb_height * 8)
	cr.resize(_chroma_width * mb_height * 8)
	y.fill(0)
	cb.fill(128)
	cr.fill(128)

	# Leave room for the 4-byte reads near the end; the stream carries 16 bytes of padding.
	_end = bytes.size() - 8
	for offset in slices:
		_decode_slice(offset)
		if _bad:
			damaged = true
			_bad = false


# --- Bits -------------------------------------------------------------------

func _read(count: int) -> int:
	var p := _pos
	var i := p >> 3
	var b := bytes
	var word := (b[i] << 24) | (b[i + 1] << 16) | (b[i + 2] << 8) | b[i + 3]
	_pos = p + count
	return (word >> (32 - (p & 7) - count)) & ((1 << count) - 1)


func _bit() -> int:
	var p := _pos
	_pos = p + 1
	return (bytes[p >> 3] >> (7 - (p & 7))) & 1


func _vlc(tree: PackedInt32Array) -> int:
	var b := bytes
	var p := _pos
	var node := 0
	while true:
		var e := tree[(node << 1) | ((b[p >> 3] >> (7 - (p & 7))) & 1)]
		p += 1
		if (e & 1) == 1:
			_pos = p
			return e >> 1
		if e == 0:
			_pos = p
			_bad = true
			return 0
		node = e >> 1
	return 0


## True when the next 23 bits are zero, i.e. a start code (or the end) follows.
func _at_start_code() -> bool:
	var p := _pos
	var i := p >> 3
	if i + 4 >= _end:
		return true
	var b := bytes
	var word := (b[i] << 24) | (b[i + 1] << 16) | (b[i + 2] << 8) | b[i + 3]
	return ((word >> (9 - (p & 7))) & 0x7FFFFF) == 0


# --- Slices and macroblocks -------------------------------------------------

@warning_ignore("integer_division")
func _decode_slice(offset: int) -> void:
	_pos = (offset + 4) * 8
	var slice_row: int = bytes[offset + 3] - 1
	_quant = _read(5)
	while _bit() == 1:
		_pos += 8
	_dc0 = 128
	_dc1 = 128
	_dc2 = 128
	_fw_h = 0
	_fw_v = 0
	_bw_h = 0
	_bw_v = 0
	_fw_set = false
	_bw_set = false

	var address := slice_row * mb_width - 1
	var count := mb_width * mb_height
	var begin := true
	while not _bad:
		if _at_start_code():
			return
		var increment := 0
		var t := _vlc(_t_increment)
		while t == 34 and not _bad:
			t = _vlc(_t_increment)
		while t == 35 and not _bad:
			increment += 33
			t = _vlc(_t_increment)
		if _bad:
			return
		increment += t

		if begin:
			begin = false
			address += increment
		else:
			if address + increment >= count:
				return
			if increment > 1:
				_dc0 = 128
				_dc1 = 128
				_dc2 = 128
				if type == PICTURE_P:
					_fw_h = 0
					_fw_v = 0
			while increment > 1:
				address += 1
				_row = address / mb_width
				_col = address % mb_width
				_predict()
				increment -= 1
			address += 1

		if address < 0 or address >= count:
			return
		_row = address / mb_width
		_col = address % mb_width
		_decode_macroblock()


func _decode_macroblock() -> void:
	var mb_type := _vlc(_t_type)
	if _bad:
		return
	var intra := (mb_type & 0x01) != 0
	_fw_set = (mb_type & 0x08) != 0
	_bw_set = (mb_type & 0x04) != 0
	if (mb_type & 0x10) != 0:
		_quant = _read(5)

	if intra:
		_fw_h = 0
		_fw_v = 0
		_bw_h = 0
		_bw_v = 0
	else:
		_dc0 = 128
		_dc1 = 128
		_dc2 = 128
		if _fw_set:
			_fw_h = _motion(forward_r, _fw_h)
			_fw_v = _motion(forward_r, _fw_v)
		elif type == PICTURE_P:
			_fw_h = 0
			_fw_v = 0
		if _bw_set:
			_bw_h = _motion(backward_r, _bw_h)
			_bw_v = _motion(backward_r, _bw_v)
		if _bad:
			return
		_predict()

	var cbp := 0
	if (mb_type & 0x02) != 0:
		cbp = _vlc(_t_cbp)
	elif intra:
		cbp = 0x3F
	var mask := 0x20
	for block in 6:
		if (cbp & mask) != 0:
			_decode_block(block, intra)
			if _bad:
				return
		mask >>= 1


func _motion(r_size: int, value: int) -> int:
	var fscale := 1 << r_size
	var code := _vlc(_t_motion)
	var delta := code
	if code != 0 and fscale != 1:
		var r := _read(r_size)
		delta = ((absi(code) - 1) << r_size) + r + 1
		if code < 0:
			delta = -delta
	value += delta
	if value > (fscale << 4) - 1:
		value -= fscale << 5
	elif value < -(fscale << 4):
		value += fscale << 5
	return value


func _predict() -> void:
	var fh := _fw_h
	var fv := _fw_v
	if forward_full:
		fh <<= 1
		fv <<= 1
	if type == PICTURE_B:
		var bh := _bw_h
		var bv := _bw_v
		if backward_full:
			bh <<= 1
			bv <<= 1
		if _fw_set:
			_copy_macroblock(forward, fh, fv, false)
			if _bw_set:
				_copy_macroblock(backward, bh, bv, true)
		else:
			_copy_macroblock(backward, bh, bv, false)
	else:
		_copy_macroblock(forward, fh, fv, false)


@warning_ignore("integer_division")
func _copy_macroblock(source: Array, h: int, v: int, average: bool) -> void:
	_copy_block(source[0], y, _luma_width, 16, h, v, average)
	# C division: truncates toward zero, like GDScript's.
	var ch := h / 2
	var cv := v / 2
	_copy_block(source[1], cb, _chroma_width, 8, ch, cv, average)
	_copy_block(source[2], cr, _chroma_width, 8, ch, cv, average)


func _copy_block(s: PackedByteArray, d: PackedByteArray, dw: int, size: int, h: int, v: int,
		average: bool) -> void:
	var si := ((_row * size) + (v >> 1)) * dw + (_col * size) + (h >> 1)
	var di := (_row * dw + _col) * size
	var max_address := dw * (mb_height * size - size + 1) - size
	if si < 0 or si > max_address or di > max_address:
		return
	var skip := dw - size
	var mode := ((h & 1) << 1) | (v & 1)
	var p := 0
	for _row_index in size:
		var row_end := di + size
		if mode == 0:
			if average:
				while di < row_end:
					d[di] = (d[di] + s[si] + 1) >> 1
					si += 1
					di += 1
			else:
				while di < row_end:
					d[di] = s[si]
					si += 1
					di += 1
		elif mode == 1:
			while di < row_end:
				p = (s[si] + s[si + dw] + 1) >> 1
				d[di] = (d[di] + p + 1) >> 1 if average else p
				si += 1
				di += 1
		elif mode == 2:
			while di < row_end:
				p = (s[si] + s[si + 1] + 1) >> 1
				d[di] = (d[di] + p + 1) >> 1 if average else p
				si += 1
				di += 1
		else:
			while di < row_end:
				p = (s[si] + s[si + 1] + s[si + dw] + s[si + dw + 1] + 2) >> 2
				d[di] = (d[di] + p + 1) >> 1 if average else p
				si += 1
				di += 1
		si += skip
		di += skip


# --- Blocks -----------------------------------------------------------------

func _decode_block(block: int, intra: bool) -> void:
	var bd := _block
	var zig_zag := _zig_zag
	var premultiplier := _premultiplier
	var tree := _t_dct
	var b := bytes
	var n := 0
	var quant_matrix: PackedInt32Array

	if intra:
		var predictor := _dc0
		var size := 0
		if block < 4:
			size = _vlc(_t_dc_luma)
		else:
			predictor = _dc1 if block == 4 else _dc2
			size = _vlc(_t_dc_chroma)
		var dc := predictor
		if size > 0:
			var differential := _read(size)
			if (differential & (1 << (size - 1))) != 0:
				dc = predictor + differential
			else:
				dc = predictor + ((-(1 << size)) | (differential + 1))
		if block < 4:
			_dc0 = dc
		elif block == 4:
			_dc1 = dc
		else:
			_dc2 = dc
		bd[0] = dc << 8
		quant_matrix = intra_quant
		n = 1
	else:
		quant_matrix = non_intra_quant

	var quant := _quant
	while true:
		# DCT coefficient VLC, inlined.
		var p := _pos
		var node := 0
		var coeff := 0
		while true:
			var e := tree[(node << 1) | ((b[p >> 3] >> (7 - (p & 7))) & 1)]
			p += 1
			if (e & 1) == 1:
				coeff = e >> 1
				break
			if e == 0:
				_pos = p
				_bad = true
				bd.fill(0)
				return
			node = e >> 1
		_pos = p

		var run := 0
		var level := 0
		if coeff == 1 and n > 0:
			# "10" ends the block; "11" is run 0, level 1.
			if ((b[p >> 3] >> (7 - (p & 7))) & 1) == 0:
				_pos = p + 1
				break
			_pos = p + 1
		if coeff == -1:
			run = _read(6)
			level = _read(8)
			if level == 0:
				level = _read(8)
			elif level == 128:
				level = _read(8) - 256
			elif level > 128:
				level -= 256
		else:
			run = coeff >> 8
			level = coeff & 0xFF
			if _bit() == 1:
				level = -level

		n += run
		if n < 0 or n >= 64:
			_bad = true
			bd.fill(0)
			return
		var z := zig_zag[n]
		n += 1

		level <<= 1
		if not intra:
			level += -1 if level < 0 else 1
		level = (level * quant * quant_matrix[z]) >> 4
		if (level & 1) == 0:
			level -= 1 if level > 0 else -1
		if level > 2047:
			level = 2047
		elif level < -2048:
			level = -2048
		bd[z] = level * premultiplier[z]

	# Place the block.
	var d: PackedByteArray
	var dw := 0
	var di := 0
	if block < 4:
		d = y
		dw = _luma_width
		di = (_row * dw + _col) << 4
		if (block & 1) != 0:
			di += 8
		if (block & 2) != 0:
			di += dw << 3
	else:
		d = cb if block == 4 else cr
		dw = _chroma_width
		di = (_row * dw + _col) << 3
	var skip := dw - 8
	var value := 0

	if n == 1:
		var dc_value := (bd[0] + 128) >> 8
		bd[0] = 0
		for _r in 8:
			var row_end := di + 8
			while di < row_end:
				value = dc_value if intra else d[di] + dc_value
				d[di] = 0 if value < 0 else (255 if value > 255 else value)
				di += 1
			di += skip
	else:
		_idct(bd)
		var si := 0
		for _r in 8:
			var row_end := di + 8
			while di < row_end:
				value = bd[si] if intra else d[di] + bd[si]
				d[di] = 0 if value < 0 else (255 if value > 255 else value)
				bd[si] = 0
				si += 1
				di += 1
			di += skip


static func _idct(b: PackedInt32Array) -> void:
	var b1 := 0
	var b3 := 0
	var b4 := 0
	var b6 := 0
	var b7 := 0
	var t1 := 0
	var t2 := 0
	var m0 := 0
	var x0 := 0
	var x1 := 0
	var x2 := 0
	var x3 := 0
	var x4 := 0
	var y3 := 0
	var y4 := 0
	var y5 := 0
	var y6 := 0
	var y7 := 0
	for i in 8:
		b1 = b[32 + i]
		b3 = b[16 + i] + b[48 + i]
		b4 = b[40 + i] - b[24 + i]
		t1 = b[8 + i] + b[56 + i]
		t2 = b[24 + i] + b[40 + i]
		b6 = b[8 + i] - b[56 + i]
		b7 = t1 + t2
		m0 = b[i]
		x4 = ((b6 * 473 - b4 * 196 + 128) >> 8) - b7
		x0 = x4 - (((t1 - t2) * 362 + 128) >> 8)
		x1 = m0 - b1
		x2 = (((b[16 + i] - b[48 + i]) * 362 + 128) >> 8) - b3
		x3 = m0 + b1
		y3 = x1 + x2
		y4 = x3 + b3
		y5 = x1 - x2
		y6 = x3 - b3
		y7 = -x0 - ((b4 * 473 + b6 * 196 + 128) >> 8)
		b[i] = b7 + y4
		b[8 + i] = x4 + y3
		b[16 + i] = y5 - x0
		b[24 + i] = y6 - y7
		b[32 + i] = y6 + y7
		b[40 + i] = x0 + y5
		b[48 + i] = y3 - x4
		b[56 + i] = y4 - b7
	var i := 0
	while i < 64:
		b1 = b[4 + i]
		b3 = b[2 + i] + b[6 + i]
		b4 = b[5 + i] - b[3 + i]
		t1 = b[1 + i] + b[7 + i]
		t2 = b[3 + i] + b[5 + i]
		b6 = b[1 + i] - b[7 + i]
		b7 = t1 + t2
		m0 = b[i]
		x4 = ((b6 * 473 - b4 * 196 + 128) >> 8) - b7
		x0 = x4 - (((t1 - t2) * 362 + 128) >> 8)
		x1 = m0 - b1
		x2 = (((b[2 + i] - b[6 + i]) * 362 + 128) >> 8) - b3
		x3 = m0 + b1
		y3 = x1 + x2
		y4 = x3 + b3
		y5 = x1 - x2
		y6 = x3 - b3
		y7 = -x0 - ((b4 * 473 + b6 * 196 + 128) >> 8)
		b[i] = (b7 + y4 + 128) >> 8
		b[1 + i] = (x4 + y3 + 128) >> 8
		b[2 + i] = (y5 - x0 + 128) >> 8
		b[3 + i] = (y6 - y7 + 128) >> 8
		b[4 + i] = (y6 + y7 + 128) >> 8
		b[5 + i] = (x0 + y5 + 128) >> 8
		b[6 + i] = (y3 - x4 + 128) >> 8
		b[7 + i] = (y4 - b7 + 128) >> 8
		i += 8


# --- Tables (ISO/IEC 11172-2 Annex B) ----------------------------------------
# Binary trees: node n's children are tree[2n] and tree[2n + 1]. An odd entry is a
# leaf holding value << 1 | 1; an even, non-zero entry is the next node << 1; 0 marks
# an invalid code. DCT values are run << 8 | level, -1 is the escape code.

const ZIG_ZAG := [
	0, 1, 8, 16, 9, 2, 3, 10, 17, 24, 32, 25, 18, 11, 4, 5, 12, 19, 26, 33, 40, 48, 41, 34,
	27, 20, 13, 6, 7, 14, 21, 28, 35, 42, 49, 56, 57, 50, 43, 36, 29, 22, 15, 23, 30, 37, 44, 51,
	58, 59, 52, 45, 38, 31, 39, 46, 53, 60, 61, 54, 47, 55, 62, 63,
]

const INTRA_QUANT := [
	8, 16, 19, 22, 26, 27, 29, 34, 16, 16, 22, 24, 27, 29, 34, 37, 19, 22, 26, 27, 29, 34, 34, 38,
	22, 22, 26, 27, 29, 34, 37, 40, 22, 26, 27, 29, 32, 35, 40, 48, 26, 27, 29, 32, 35, 40, 48, 58,
	26, 27, 29, 34, 38, 46, 56, 69, 27, 29, 35, 38, 46, 56, 69, 83,
]

const PREMULTIPLIER := [
	32, 44, 42, 38, 32, 25, 17, 9, 44, 62, 58, 52, 44, 35, 24, 12, 42, 58, 55, 49, 42, 33, 23, 12,
	38, 52, 49, 44, 38, 30, 20, 10, 32, 44, 42, 38, 32, 25, 17, 9, 25, 35, 33, 30, 25, 20, 14, 7,
	17, 24, 23, 20, 17, 14, 9, 5, 9, 12, 12, 10, 9, 7, 5, 2,
]

const TREE_MB_ADDRESS_INCREMENT := [
	2, 3, 6, 4, 7, 5, 10, 8, 11, 9, 14, 12, 15, 13, 26, 16, 20, 18, 19, 17, 24, 22, 23, 21,
	27, 25, 50, 28, 32, 30, 31, 29, 40, 34, 38, 36, 35, 33, 39, 37, 44, 42, 43, 41, 48, 46, 47, 45,
	51, 49, 68, 52, 0, 54, 62, 56, 60, 58, 55, 53, 59, 57, 66, 64, 63, 61, 67, 65, 0, 70, 76, 72,
	0, 74, 0, 69, 78, 0, 71, 0,
]

const TREE_MB_TYPE_I := [
	2, 3, 0, 35,
]

const TREE_MB_TYPE_P := [
	2, 21, 4, 5, 6, 17, 10, 8, 53, 3, 12, 37, 0, 35,
]

const TREE_MB_TYPE_B := [
	4, 2, 25, 29, 8, 6, 9, 13, 12, 10, 17, 21, 16, 14, 61, 3, 20, 18, 45, 53, 0, 35,
]

const TREE_CODED_BLOCK_PATTERN := [
	18, 2, 8, 4, 6, 121, 17, 9, 12, 10, 65, 33, 16, 14, 97, 25, 81, 41, 34, 20, 28, 22, 26, 24,
	89, 57, 113, 105, 32, 30, 123, 3, 125, 5, 58, 36, 44, 38, 42, 40, 73, 49, 127, 7, 52, 46, 50, 48,
	19, 11, 67, 35, 56, 54, 21, 13, 69, 37, 90, 60, 76, 62, 70, 64, 68, 66, 23, 15, 71, 39, 74, 72,
	99, 27, 83, 43, 84, 78, 82, 80, 101, 29, 85, 45, 88, 86, 103, 31, 87, 47, 106, 92, 100, 94, 98, 96,
	75, 51, 77, 53, 104, 102, 91, 59, 115, 107, 114, 108, 112, 110, 93, 61, 117, 109, 122, 116, 120, 118, 95, 63,
	119, 111, 0, 124, 79, 55,
]

const TREE_MOTION_CODE := [
	2, 1, 6, 4, 3, -1, 10, 8, 5, -3, 14, 12, 7, -5, 26, 16, 20, 18, 9, -7, 24, 22, 11, -9,
	13, -11, 50, 28, 32, 30, 15, -13, 40, 34, 38, 36, 17, -15, 19, -17, 44, 42, 21, -19, 48, 46, 23, -21,
	25, -23, 0, 52, 0, 54, 62, 56, 60, 58, 27, -25, 29, -27, 66, 64, 31, -29, 33, -31,
]

const TREE_DC_SIZE_LUMA := [
	6, 2, 4, 8, 1, 7, 3, 5, 9, 10, 11, 12, 13, 14, 15, 16, 17, 0,
]

const TREE_DC_SIZE_CHROMA := [
	2, 4, 1, 3, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 0,
]

const TREE_DCT_COEFF := [
	2, 3, 8, 4, 6, 515, 5, 1027, 16, 10, 12, 14, 32, 7, 2051, 1539, 24, 18, 22, 20, 517, 2563, 3587, 3075,
	46, 26, 30, 28, 9, 4099, 1029, 4611, 38, 34, 42, 36, 11, 5123, 40, 44, 6659, 13, 1541, 519, 6147, 5635, 48, -1,
	64, 50, 52, 56, 62, 54, 15, 1031, 58, 60, 521, 7683, 7171, 2053, 8195, 2565, 96, 66, 78, 68, 74, 70, 72, 92,
	1543, 17, 76, 86, 19, 9731, 80, 88, 84, 82, 2055, 21, 23, 4101, 9219, 523, 90, 94, 1033, 3589, 3077, 8707, 10755, 10243,
	128, 98, 108, 100, 102, 122, 106, 104, 25, 13315, 29, 27, 116, 110, 114, 112, 525, 31, 1035, 527, 120, 118, 2567, 1545,
	5125, 4613, 126, 124, 11779, 11267, 12803, 12291, 160, 130, 146, 132, 140, 134, 138, 136, 35, 33, 39, 37, 144, 142, 43, 41,
	47, 45, 154, 148, 152, 150, 51, 49, 55, 53, 158, 156, 59, 57, 63, 61, 192, 162, 170, 164, 166, 184, 168, 190,
	65, 541, 178, 172, 176, 174, 69, 67, 73, 71, 182, 180, 77, 75, 81, 79, 188, 186, 531, 529, 535, 533, 539, 537,
	0, 194, 196, 208, 198, 204, 202, 200, 545, 543, 549, 547, 206, 216, 3079, 8197, 210, 218, 214, 212, 5637, 15875, 6661, 6149,
	7685, 7173, 222, 220, 14339, 13827, 15363, 14851,
]
