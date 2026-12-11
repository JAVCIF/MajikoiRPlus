@tool
extends RefCounted
## A NeXAS .nmv animation ("CWaveDecodeNMV" in the engine).
##
## Layout:
##   u8 version (3)  u8 mode (0 = pictures only, 2 = pictures with Ogg Vorbis audio)
##   then chunks, each starting with a 4-byte tag:
##     "GraF"  u32 width, u32 height, u8 bytes per pixel, u32 size, data[size]   frame at 0 ms
##     "GraK"  u32 time in ms,                            u32 size, data[size]   later frames
##     "OggS"  a standard Ogg page (the audio track, interleaved)
##
## Every frame is complete (no deltas). Its data is zlib; unpacked it is
## width × height alpha bytes, stored bottom-up like a Windows DIB, followed by a
## top-down JPEG holding the colour. Without an alpha plane the data is the JPEG alone.
##
## The engine converts frame times to samples at 44.1 kHz; with no audio it runs on a
## silent clock, so the times alone drive playback.

const TAG_FULL := 0x46617247  # "GraF"
const TAG_KEY := 0x4B617247   # "GraK"
const TAG_OGG := 0x5367674F   # "OggS"

var version := 0
var mode := 0
var width := 0
var height := 0
var bytes_per_pixel := 0
## Each frame: { time (ms), offset, size } into the file bytes.
var frames: Array[Dictionary] = []
## The Ogg pages, concatenated: a playable Ogg Vorbis stream (empty without audio).
var audio := PackedByteArray()
var error := ""

var _bytes := PackedByteArray()


func parse(bytes: PackedByteArray) -> bool:
	_bytes = bytes
	frames.clear()
	audio = PackedByteArray()
	error = ""

	if bytes.size() < 6:
		error = "too small to be an .nmv"
		return false

	version = bytes[0]
	mode = bytes[1]
	var p := 2
	var size := bytes.size()

	while p + 4 <= size:
		var tag := bytes.decode_u32(p)
		if tag == TAG_FULL:
			if p + 17 > size:
				break
			width = bytes.decode_u32(p + 4)
			height = bytes.decode_u32(p + 8)
			bytes_per_pixel = bytes[p + 12]
			var length := bytes.decode_u32(p + 13)
			frames.append({ "time": 0, "offset": p + 17, "size": length })
			p += 17 + length
		elif tag == TAG_KEY:
			if p + 12 > size:
				break
			var length := bytes.decode_u32(p + 8)
			frames.append({ "time": bytes.decode_u32(p + 4), "offset": p + 12, "size": length })
			p += 12 + length
		elif tag == TAG_OGG:
			if p + 27 > size:
				break
			var segments := bytes[p + 26]
			var length := 27 + segments
			for i in segments:
				length += bytes[p + 27 + i]
			audio.append_array(bytes.slice(p, p + length))
			p += length
		else:
			# The engine resyncs by scanning forward a byte at a time.
			p += 1

	if frames.is_empty() or width == 0 or height == 0:
		error = "no GraF frame found"
		return false
	for frame in frames:
		if int(frame["offset"]) + int(frame["size"]) > size:
			error = "frame data runs past the end of the file"
			return false
	return true


func frame_count() -> int:
	return frames.size()


## Length in ms: the last frame's time plus one frame interval.
func duration_ms() -> int:
	if frames.size() < 2:
		return 1000
	var last: int = frames[-1]["time"]
	var step: int = last - int(frames[-2]["time"])
	return last + maxi(step, 1)


func frames_per_second() -> float:
	return 0.0 if frames.size() < 2 else (frames.size() - 1) * 1000.0 / float(frames[-1]["time"])


## Index of the frame shown at the given time.
func frame_at(time_ms: int) -> int:
	var low := 0
	var high := frames.size() - 1
	while low < high:
		var mid := (low + high + 1) / 2
		if int(frames[mid]["time"]) <= time_ms:
			low = mid
		else:
			high = mid - 1
	return low


## The unpacked frame data, or an empty array on failure.
func frame_data(index: int) -> PackedByteArray:
	var frame: Dictionary = frames[index]
	var stored := _bytes.slice(int(frame["offset"]), int(frame["offset"]) + int(frame["size"]))
	return stored.decompress_dynamic(-1, FileAccess.COMPRESSION_DEFLATE)


## Splits a frame into { color: Image (RGB8), alpha: Image (L8, top-down) or null, jpeg }.
## Returns {} on failure.
func decode_frame(index: int) -> Dictionary:
	var data := frame_data(index)
	if data.is_empty():
		error = "frame %d did not unpack" % index
		return {}

	var plane := width * height
	var has_alpha := data.size() > plane + 2 and data[plane] == 0xFF and data[plane + 1] == 0xD8
	var jpeg_start := plane if has_alpha else 0
	if data.size() < jpeg_start + 2 or data[jpeg_start] != 0xFF or data[jpeg_start + 1] != 0xD8:
		error = "frame %d holds no JPEG" % index
		return {}

	var jpeg := data.slice(jpeg_start)
	var color := Image.new()
	if color.load_jpg_from_buffer(jpeg) != OK:
		error = "frame %d: JPEG did not decode" % index
		return {}

	var alpha: Image = null
	if has_alpha:
		alpha = Image.create_from_data(width, height, false, Image.FORMAT_L8, data.slice(0, plane))
		alpha.flip_y()

	return { "color": color, "alpha": alpha, "jpeg": jpeg }
