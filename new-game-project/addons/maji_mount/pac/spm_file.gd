@tool
extends RefCounted
## A NeXAS sprite map (.spm, "SPM VER-2.00"): named sheets of pictures cut out of PNGs.
##
##   "SPM VER-2.00\0"
## Layout as MajikoiS.exe reads it (sub_5347F0):
##   u32 pattern count, then per pattern:
##     u32 part count, u32 width, u32 height, i32 left, top, right, bottom, 3 × u32,
##     u32 extra-data mask (0 in every Majikoi S file; other values are not supported)
##     per part (14 × i32): image index, destination left, top, right, bottom,
##       width, height, source left, top, right, bottom, then three flags (usually 0, 256, 0)
##   u32 image count, zero-ended file names (Shift-JIS), e.g. "MessageWindow.png"
##   u32 layers per frame, u32 animation count, then per animation:
##     zero-ended name (Shift-JIS, often empty), u32 frame count, 2 × u32,
##     per frame: u32 duration (engine frames, 1/60 s), layers × i32 pattern index
## Some files repeat the animation table after the first; the engine reads only one.
##
## A pattern is drawn by copying each part's source rectangle from its image to the
## destination rectangle; destinations are relative to the pattern's origin, so the
## top-left of the pattern is (left, top).

const PacArchive := preload("res://addons/maji_mount/pac/pac_archive.gd")
const MAGIC := "SPM VER-2.00"

## [{ "size": Vector2i, "bounds": Rect2i, "parts": [{ "image", "destination", "source" }] }]
var patterns: Array[Dictionary] = []
var images := PackedStringArray()
## Patterns drawn per animation frame (1 in every Majikoi S file).
var layers := 1
## [{ "name": String, "frames": [{ "duration": int, "patterns": PackedInt32Array }] }]
var animations: Array[Dictionary] = []
var error := ""

var _bytes := PackedByteArray()
var _p := 0


func parse(bytes: PackedByteArray) -> bool:
	_bytes = bytes
	_p = 13
	patterns = []
	images = PackedStringArray()
	animations = []
	layers = 1
	error = ""
	if bytes.size() < 17 or bytes.slice(0, 12).get_string_from_ascii() != MAGIC:
		error = "not an SPM VER-2.00 file"
		return false

	var count := _i32()
	if count < 0 or count > 100000:
		error = "bad pattern count"
		return false
	for i in count:
		var part_count := _i32()
		var width := _i32()
		var height := _i32()
		var left := _i32()
		var top := _i32()
		var right := _i32()
		var bottom := _i32()
		_p += 12
		var mask := _i32()
		if mask != 0:
			error = "pattern %d uses extra data this viewer does not read" % i
			return false
		if part_count < 0 or part_count > 10000 or _p > bytes.size():
			error = "pattern %d is damaged" % i
			return false
		var parts: Array[Dictionary] = []
		for j in part_count:
			var v := PackedInt32Array()
			for k in 14:
				v.append(_i32())
			parts.append({
				"image": v[0],
				"destination": Rect2i(v[1], v[2], v[3] - v[1], v[4] - v[2]),
				"source": Rect2i(v[7], v[8], v[9] - v[7], v[10] - v[8]),
			})
		patterns.append({
			"size": Vector2i(width, height),
			"bounds": Rect2i(left, top, right - left, bottom - top),
			"parts": parts,
		})

	var image_count := _i32()
	for i in image_count:
		if _p >= bytes.size():
			break
		var end := bytes.find(0, _p)
		if end < 0:
			end = bytes.size()
		images.append(PacArchive.shift_jis_to_string(bytes.slice(_p, end)))
		_p = end + 1

	_read_animations()
	return true


## Animations are optional extras: a damaged table just leaves the list short.
func _read_animations() -> void:
	var size := _bytes.size()
	if _p + 8 > size:
		return
	layers = _i32()
	var count := _i32()
	if layers < 1 or layers > 64 or count < 0 or count > 100000:
		layers = 1
		return
	for i in count:
		if _p >= size:
			return
		var end := _bytes.find(0, _p)
		if end < 0:
			return
		var name := PacArchive.shift_jis_to_string(_bytes.slice(_p, end))
		_p = end + 1
		var frame_count := _i32()
		_i32()
		_i32()
		if frame_count < 0 or _p + frame_count * 4 * (1 + layers) > size:
			return
		var frames: Array[Dictionary] = []
		for j in frame_count:
			var duration := _i32()
			var indexes := PackedInt32Array()
			for k in layers:
				indexes.append(_i32())
			frames.append({ "duration": duration, "patterns": indexes })
		animations.append({ "name": name, "frames": frames })


## Draws one animation frame: its layers stacked on one canvas, aligned on their origins.
func render_frame(frame: Dictionary, rendered: Array) -> Image:
	var indexes: PackedInt32Array = frame["patterns"]
	var area := Rect2i()
	var first := true
	for index in indexes:
		if index < 0 or index >= patterns.size():
			continue
		var bounds: Rect2i = patterns[index]["bounds"]
		area = bounds if first else area.merge(bounds)
		first = false
	if first:
		return Image.create_empty(1, 1, false, Image.FORMAT_RGBA8)
	if indexes.size() == 1:
		return rendered[indexes[0]]
	var canvas := Image.create_empty(maxi(area.size.x, 1), maxi(area.size.y, 1), false,
		Image.FORMAT_RGBA8)
	for index in indexes:
		if index < 0 or index >= patterns.size():
			continue
		var image: Image = rendered[index]
		var bounds: Rect2i = patterns[index]["bounds"]
		canvas.blend_rect(image, Rect2i(Vector2i.ZERO, image.get_size()), bounds.position - area.position)
	return canvas


## Draws pattern index onto a transparent image. sources holds one Image (or null)
## per entry of images.
func render(index: int, sources: Array) -> Image:
	var pattern: Dictionary = patterns[index]
	var size: Vector2i = pattern["size"]
	var bounds: Rect2i = pattern["bounds"]
	var canvas := Image.create_empty(maxi(size.x, 1), maxi(size.y, 1), false, Image.FORMAT_RGBA8)
	for part in pattern["parts"]:
		var image_index: int = part["image"]
		if image_index < 0 or image_index >= sources.size() or sources[image_index] == null:
			continue
		var source: Image = sources[image_index]
		var destination: Rect2i = part["destination"]
		canvas.blend_rect(source, part["source"], destination.position - bounds.position)
	return canvas


func _i32() -> int:
	if _p + 4 > _bytes.size():
		_p = _bytes.size() + 1
		return 0
	var value := _bytes.decode_s32(_p)
	_p += 4
	return value
