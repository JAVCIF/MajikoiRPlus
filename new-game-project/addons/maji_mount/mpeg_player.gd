@tool
extends AcceptDialog
## Editor window that plays an MPEG-1 movie, decoded by src/Nexas/Video/Mpeg1Decoder.cs.
##
## A background thread decodes frames and keeps each one zstd-packed in memory. The
## window steps through them at the movie's frame rate; while the decoder is behind it
## shows frames as they arrive (slow motion), and once everything is decoded it loops
## at full speed. Picture only: the MP2 audio track is not decoded.

## Needs the project's C# assembly (Build button in the editor).
const CSHARP_DECODER := "res://src/Nexas/Video/Mpeg1Decoder.cs"

## Packed frames kept in memory, at most. Past this the movie is cut short.
const CACHE_LIMIT := 1024 * 1024 * 1024

const SHADER := """
shader_type canvas_item;
uniform sampler2D cb_tex : filter_linear;
uniform sampler2D cr_tex : filter_linear;
void fragment() {
	// ITU-R BT.601, studio range.
	float l = (texture(TEXTURE, UV).r * 255.0 - 16.0) * 1.164383;
	float u = texture(cb_tex, UV).r * 255.0 - 128.0;
	float v = texture(cr_tex, UV).r * 255.0 - 128.0;
	vec3 rgb = vec3(l + 1.596027 * v, l - 0.391762 * u - 0.812968 * v, l + 2.017232 * u);
	COLOR = vec4(clamp(rgb / 255.0, 0.0, 1.0), 1.0);
}
"""

var _view: TextureRect
var _status: Label
var _y_tex: ImageTexture
var _cb_tex: ImageTexture
var _cr_tex: ImageTexture

var _thread: Thread
var _mutex := Mutex.new()
var _stop := false
var _done := false
var _cut_short := false
var _frames: Array = []  # [y, cb, cr] zstd-packed, cropped to the picture size
var _cache_bytes := 0
var _damaged := 0
var _error := ""

var _title := ""
var _width := 0
var _height := 0
var _fps := 30.0
var _shown := -1
var _next_due := 0
var _started := 0


func _init() -> void:
	ok_button_text = "Close"
	min_size = Vector2i(640, 520)
	exclusive = false
	confirmed.connect(stop)
	canceled.connect(stop)
	close_requested.connect(stop)

	var box := VBoxContainer.new()
	add_child(box)

	var stage := Panel.new()
	stage.size_flags_vertical = Control.SIZE_EXPAND_FILL
	var background := StyleBoxFlat.new()
	background.bg_color = Color.BLACK
	stage.add_theme_stylebox_override("panel", background)
	box.add_child(stage)

	_view = TextureRect.new()
	_view.set_anchors_preset(Control.PRESET_FULL_RECT)
	_view.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
	_view.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
	var shader := Shader.new()
	shader.code = SHADER
	var material := ShaderMaterial.new()
	material.shader = shader
	_view.material = material
	stage.add_child(_view)

	_status = Label.new()
	_status.clip_text = true
	box.add_child(_status)

	set_process(false)


## Starts decoding and playing data (the bytes of an .mpg file).
func play(data: PackedByteArray, label: String) -> void:
	stop()
	var video = _make_decoder()
	if video == null:
		push_error("[maji_mount] %s: the C# MPEG-1 decoder is not available. Build the C# project "
			% label + "(hammer button, top right), then turn the plugin off and on.")
		return
	if not video.open(data):
		push_warning("[maji_mount] %s: %s" % [label, video.error])
		return

	_title = label
	_width = video.width
	_height = video.height
	_fps = video.fps if video.fps > 0.0 else 30.0
	_frames = []
	_cache_bytes = 0
	_damaged = 0
	_error = ""
	_stop = false
	_done = false
	_cut_short = false
	_shown = -1
	_y_tex = null
	_cb_tex = null
	_cr_tex = null
	_view.texture = null
	_started = Time.get_ticks_msec()
	_next_due = _started
	title = "%s — %d×%d, %.2f fps" % [_title, _width, _height, _fps]
	_status.text = "Decoding…"

	_thread = Thread.new()
	_thread.start(_decode.bind(video), Thread.PRIORITY_LOW)
	set_process(true)
	popup_centered_ratio(0.6)


func _make_decoder():
	var script = load(CSHARP_DECODER)
	if script == null or not script.can_instantiate():
		return null
	return script.new()


func stop() -> void:
	set_process(false)
	if _thread != null:
		_mutex.lock()
		_stop = true
		_mutex.unlock()
		_thread.wait_to_finish()
		_thread = null
	_mutex.lock()
	_frames = []
	_cache_bytes = 0
	_mutex.unlock()


func _exit_tree() -> void:
	stop()


# --- Decoding thread ----------------------------------------------------------

func _decode(video) -> void:
	var w := _width
	var h := _height
	var cw := (w + 1) >> 1
	var ch := (h + 1) >> 1
	var stride: int = video.mb_width * 16
	while true:
		_mutex.lock()
		var stop_now := _stop
		_mutex.unlock()
		if stop_now:
			break
		var planes: Array = video.next_frame()
		if planes.is_empty():
			break
		var frame := [
			_crop(planes[0], stride, w, h).compress(FileAccess.COMPRESSION_ZSTD),
			_crop(planes[1], stride >> 1, cw, ch).compress(FileAccess.COMPRESSION_ZSTD),
			_crop(planes[2], stride >> 1, cw, ch).compress(FileAccess.COMPRESSION_ZSTD),
		]
		var size: int = frame[0].size() + frame[1].size() + frame[2].size()
		_mutex.lock()
		var full := _cache_bytes + size > CACHE_LIMIT
		if not full:
			_frames.append(frame)
			_cache_bytes += size
		_damaged = video.damaged_pictures
		_mutex.unlock()
		if full:
			_mutex.lock()
			_cut_short = true
			_mutex.unlock()
			break
	video.close()
	_mutex.lock()
	_done = true
	_error = video.error
	_mutex.unlock()


static func _crop(plane: PackedByteArray, stride: int, w: int, h: int) -> PackedByteArray:
	if stride == w:
		return plane.slice(0, w * h)
	var out := PackedByteArray()
	for row in h:
		out.append_array(plane.slice(row * stride, row * stride + w))
	return out


# --- Playback -------------------------------------------------------------------

func _process(_delta: float) -> void:
	if not visible:
		stop()
		return

	_mutex.lock()
	var count := _frames.size()
	var done := _done
	var cut_short := _cut_short
	var damaged := _damaged
	var cached := _cache_bytes
	_mutex.unlock()

	var now := Time.get_ticks_msec()
	if count > 0 and now >= _next_due:
		var index := _shown + 1
		if index >= count:
			index = 0 if done else -1  # loop once everything is decoded, else wait
		if index >= 0:
			_show(index)
			_next_due = now + int(1000.0 / _fps)

	var state := ""
	if not done:
		var seconds := maxf((now - _started) / 1000.0, 0.001)
		state = "decoding %d frames (%.1f fps)" % [count, count / seconds]
	elif cut_short:
		state = "stopped at %d frames: memory limit" % count
	else:
		state = "%d frames, %.1f s" % [count, count / _fps]
	if damaged > 0:
		state += " · %d damaged" % damaged
	_status.text = "frame %d · %s · %s cached · no audio" % [_shown + 1, state,
		String.humanize_size(cached)]


func _show(index: int) -> void:
	_mutex.lock()
	var frame: Array = _frames[index] if index < _frames.size() else []
	_mutex.unlock()
	if frame.is_empty():
		return
	var cw := (_width + 1) >> 1
	var ch := (_height + 1) >> 1
	var y_image := Image.create_from_data(_width, _height, false, Image.FORMAT_L8,
		(frame[0] as PackedByteArray).decompress(_width * _height, FileAccess.COMPRESSION_ZSTD))
	var cb_image := Image.create_from_data(cw, ch, false, Image.FORMAT_L8,
		(frame[1] as PackedByteArray).decompress(cw * ch, FileAccess.COMPRESSION_ZSTD))
	var cr_image := Image.create_from_data(cw, ch, false, Image.FORMAT_L8,
		(frame[2] as PackedByteArray).decompress(cw * ch, FileAccess.COMPRESSION_ZSTD))

	var material := _view.material as ShaderMaterial
	if _y_tex == null:
		_y_tex = ImageTexture.create_from_image(y_image)
		_cb_tex = ImageTexture.create_from_image(cb_image)
		_cr_tex = ImageTexture.create_from_image(cr_image)
		_view.texture = _y_tex
		material.set_shader_parameter("cb_tex", _cb_tex)
		material.set_shader_parameter("cr_tex", _cr_tex)
	else:
		_y_tex.update(y_image)
		_cb_tex.update(cb_image)
		_cr_tex.update(cr_image)
	_shown = index
