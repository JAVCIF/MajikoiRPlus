@tool
extends RefCounted
## MPEG-1 movie reader for the .mpg files in Effect.pac (and any MPEG-1 program or
## video stream). Video only: the MP2 audio track is skipped.
##
##   var video = Mpeg1Video.new()
##   if video.open(bytes):
##       var planes := video.next_frame()   # [y, cb, cr] in display order, [] at the end
##
## Planes are stride × padded height (whole macroblocks): luma stride is mb_width * 16,
## chroma stride mb_width * 8. Call close() when stopping early, so worker tasks finish.
##
## B pictures only read the two reference pictures, so they are decoded on the
## WorkerThreadPool while the next reference picture is decoded on the calling thread.

const Picture := preload("res://addons/maji_mount/pac/mpeg1_picture.gd")

const FRAME_RATES := [0.0, 23.976, 24.0, 25.0, 29.97, 30.0, 50.0, 59.94, 60.0]
## How many pictures may wait in the output queue before the oldest is waited on.
const MAX_PENDING := 8

var width := 0
var height := 0
var mb_width := 0
var mb_height := 0
var fps := 30.0
var error := ""
## Decode B pictures on worker threads.
var parallel := true
## Pictures that held invalid codes (shown anyway).
var damaged_pictures := 0

var _es := PackedByteArray()
var _next := 0
var _finished := false
var _intra_quant := PackedInt32Array()
var _non_intra_quant := PackedInt32Array()
var _forward: Array = []
var _backward: Array = []
var _has_reference := false
## Output in display order: { "planes": [y, cb, cr] } or { "task": id, "picture": Picture }.
var _queue: Array[Dictionary] = []


## Opens a program stream (.mpg) or a bare video stream (.m1v).
func open(data: PackedByteArray) -> bool:
	error = ""
	_es = demux(data)
	if _es.is_empty() and data.size() >= 4 and data[0] == 0 and data[1] == 0 and data[2] == 1 \
			and data[3] == 0xB3:
		_es = data.duplicate()
	if _es.is_empty():
		error = "no MPEG-1 video stream found"
		return false

	# Sequence end code plus zero padding, so bit reads never run off the end.
	_es.append_array(PackedByteArray([0, 0, 1, 0xB7]))
	var padding := PackedByteArray()
	padding.resize(16)
	_es.append_array(padding)

	var header := _find_code(0, 0xB3)
	if header < 0:
		error = "no sequence header"
		return false
	_sequence_header(header)
	if width == 0 or height == 0:
		error = "bad sequence header"
		return false
	_next = header
	return true


## The next frame in display order as [y, cb, cr], or [] when the movie has ended.
func next_frame() -> Array:
	while true:
		if not _queue.is_empty():
			var head: Dictionary = _queue[0]
			if head.has("planes"):
				_queue.pop_front()
				return head["planes"]
			var task: int = head["task"]
			if _finished or _queue.size() >= MAX_PENDING or WorkerThreadPool.is_task_completed(task):
				WorkerThreadPool.wait_for_task_completion(task)
				_queue.pop_front()
				var picture = head["picture"]
				if picture.damaged:
					damaged_pictures += 1
				return [picture.y, picture.cb, picture.cr]
		if _finished:
			return []
		_step()
	return []


## Waits for any pictures still decoding on worker threads.
func close() -> void:
	for item in _queue:
		if item.has("task"):
			WorkerThreadPool.wait_for_task_completion(int(item["task"]))
	_queue.clear()
	_finished = true


# --- Stream ------------------------------------------------------------------

## Decodes up to the next picture and queues what it produces.
func _step() -> void:
	var p := _next_start(_next)
	while p >= 0:
		var code := _es[p + 3]
		if code == 0xB3:
			_sequence_header(p)
		elif code == 0x00:
			_next = _picture(p)
			return
		elif code == 0xB7:
			break
		p = _next_start(p + 4)
	# End of stream: the last reference picture is still waiting to be shown.
	_finished = true
	if _has_reference:
		_queue.append({ "planes": _backward })
		_has_reference = false


func _sequence_header(p: int) -> void:
	var b := _es
	width = (b[p + 4] << 4) | (b[p + 5] >> 4)
	height = ((b[p + 5] & 0x0F) << 8) | b[p + 6]
	var rate := b[p + 7] & 0x0F
	fps = FRAME_RATES[rate] if rate > 0 and rate < FRAME_RATES.size() else 30.0
	mb_width = (width + 15) >> 4
	mb_height = (height + 15) >> 4

	# bit_rate 18, marker 1, vbv_buffer_size 10, constrained 1, then the matrix flags.
	var bit := (p + 8) * 8 + 30
	var intra := PackedInt32Array(Picture.INTRA_QUANT)
	var non_intra := PackedInt32Array()
	non_intra.resize(64)
	non_intra.fill(16)
	if _bits(bit, 1) == 1:
		bit += 1
		for i in 64:
			intra[Picture.ZIG_ZAG[i]] = _bits(bit, 8)
			bit += 8
	else:
		bit += 1
	if _bits(bit, 1) == 1:
		bit += 1
		for i in 64:
			non_intra[Picture.ZIG_ZAG[i]] = _bits(bit, 8)
			bit += 8
	# New arrays every time: pictures still decoding keep the matrices they started with.
	_intra_quant = intra
	_non_intra_quant = non_intra


## Decodes the picture whose start code is at p; returns where the next one starts.
func _picture(p: int) -> int:
	var bit := (p + 4) * 8 + 10  # skip temporal_reference
	var type := _bits(bit, 3)
	bit += 3 + 16  # vbv_delay
	var forward_full := false
	var forward_r := 0
	var backward_full := false
	var backward_r := 0
	if type == Picture.PICTURE_P or type == Picture.PICTURE_B:
		forward_full = _bits(bit, 1) == 1
		forward_r = _bits(bit + 1, 3) - 1
		bit += 4
	if type == Picture.PICTURE_B:
		backward_full = _bits(bit, 1) == 1
		backward_r = _bits(bit + 1, 3) - 1

	var slices := PackedInt32Array()
	var q := _next_start(p + 4)
	while q >= 0:
		var code := _es[q + 3]
		if code >= 0x01 and code <= 0xAF:
			slices.append(q)
		elif code == 0x00 or code == 0xB3 or code == 0xB8 or code == 0xB7:
			break
		q = _next_start(q + 4)
	var end := q if q >= 0 else _es.size()

	# Skip what cannot be decoded: unknown types, and P/B pictures without references
	# (the leading B pictures of an open GOP).
	if type < Picture.PICTURE_I or type > Picture.PICTURE_B or slices.is_empty():
		return end
	if type == Picture.PICTURE_P and _backward.is_empty():
		return end
	if type == Picture.PICTURE_B and (_forward.is_empty() or _backward.is_empty()):
		return end
	if forward_r < 0 or backward_r < 0:
		return end

	var picture = Picture.new()
	picture.bytes = _es
	picture.slices = slices
	picture.type = type
	picture.mb_width = mb_width
	picture.mb_height = mb_height
	picture.intra_quant = _intra_quant
	picture.non_intra_quant = _non_intra_quant
	picture.forward_full = forward_full
	picture.forward_r = forward_r
	picture.backward_full = backward_full
	picture.backward_r = backward_r

	if type == Picture.PICTURE_B:
		picture.forward = _forward
		picture.backward = _backward
		if parallel:
			_queue.append({ "task": WorkerThreadPool.add_task(picture.decode, false,
				"MPEG-1 B picture"), "picture": picture })
		else:
			picture.decode()
			_count_damage(picture)
			_queue.append({ "planes": [picture.y, picture.cb, picture.cr] })
		return end

	if type == Picture.PICTURE_P:
		picture.forward = _backward
	picture.decode()
	_count_damage(picture)
	if _has_reference:
		_queue.append({ "planes": _backward })
	_has_reference = true
	_forward = _backward
	_backward = [picture.y, picture.cb, picture.cr]
	return end


func _count_damage(picture) -> void:
	if picture.damaged:
		damaged_pictures += 1


# --- Helpers -----------------------------------------------------------------

## Reads count (≤ 24) bits at an absolute bit position.
func _bits(position: int, count: int) -> int:
	var i := position >> 3
	var b := _es
	var word := (b[i] << 24) | (b[i + 1] << 16) | (b[i + 2] << 8) | b[i + 3]
	return (word >> (32 - (position & 7) - count)) & ((1 << count) - 1)


## Offset of the next 00 00 01 start code at or after from, or -1.
func _next_start(from: int) -> int:
	var b := _es
	var limit := b.size() - 4
	var p := from
	while p < limit:
		var q := b.find(1, p + 2)
		if q < 0 or q - 2 >= limit:
			return -1
		if b[q - 1] == 0 and b[q - 2] == 0:
			return q - 2
		p = q - 1
	return -1


func _find_code(from: int, code: int) -> int:
	var p := _next_start(from)
	while p >= 0 and _es[p + 3] != code:
		p = _next_start(p + 4)
	return p


## Collects the payload of video stream 0xE0 from an MPEG-1 program stream.
## Returns [] when the data is not a program stream.
static func demux(data: PackedByteArray) -> PackedByteArray:
	var out := PackedByteArray()
	var n := data.size()
	if n < 4 or not (data[0] == 0 and data[1] == 0 and data[2] == 1 and data[3] == 0xBA):
		return out
	var p := 0
	while p + 6 <= n:
		if not (data[p] == 0 and data[p + 1] == 0 and data[p + 2] == 1):
			# Resync on the next start code.
			var q := data.find(1, p + 2)
			if q < 0:
				break
			p = q - 2
			if not (data[p] == 0 and data[p + 1] == 0):
				p += 3
			continue
		var code := data[p + 3]
		if code == 0xBA:
			if (data[p + 4] & 0xF0) == 0x20:
				p += 12  # MPEG-1 pack header
			elif p + 14 <= n:
				p += 14 + (data[p + 13] & 0x07)  # MPEG-2 pack header
			else:
				break
		elif code == 0xB9:
			break
		elif code >= 0xBB:
			var length := (data[p + 4] << 8) | data[p + 5]
			var start := p + 6
			var end := mini(start + length, n)
			if code == 0xE0:
				var q := start
				while q < end and data[q] == 0xFF:
					q += 1
				if q < end and (data[q] & 0xC0) == 0x40:
					q += 2  # STD buffer size
				if q < end:
					var marker := data[q] & 0xF0
					if marker == 0x20:
						q += 5  # PTS
					elif marker == 0x30:
						q += 10  # PTS + DTS
					else:
						q += 1
				if q < end:
					out.append_array(data.slice(q, end))
			p = end
		else:
			p += 4
	return out
