@tool
extends ResourceFormatLoader
## Lets Godot load files straight out of the mounted archives:
##   load("game://System/movie04.png")  -> ImageTexture
##   load("game://Se/se_455.ogg")       -> AudioStreamOggVorbis

const EXTENSIONS := ["png", "bmp", "jpg", "jpeg", "ogg"]
const SCHEME := "game://"

## func(path: String) -> PackedByteArray, set by the plugin.
var resolver: Callable


static func recognises(path: String) -> bool:
	return path.begins_with(SCHEME) and path.get_extension().to_lower() in EXTENSIONS


## Turns file bytes into a texture or an audio stream, chosen by extension.
## Returns null on failure.
static func decode(path: String, bytes: PackedByteArray) -> Resource:
	var extension := path.get_extension().to_lower()

	if extension == "ogg":
		var stream := AudioStreamOggVorbis.load_from_buffer(bytes)
		if stream != null:
			stream.resource_name = path.get_file()
		return stream

	var image := Image.new()
	var error := ERR_FILE_UNRECOGNIZED
	match extension:
		"png":
			error = image.load_png_from_buffer(bytes)
		"bmp":
			error = image.load_bmp_from_buffer(bytes)
		"jpg", "jpeg":
			error = image.load_jpg_from_buffer(bytes)
	if error != OK:
		return null

	var texture := ImageTexture.create_from_image(image)
	texture.resource_name = path.get_file()
	return texture


func _get_recognized_extensions() -> PackedStringArray:
	return PackedStringArray(EXTENSIONS)


func _recognize_path(path: String, _type: StringName) -> bool:
	return recognises(path)


func _exists(path: String) -> bool:
	return recognises(path)


func _handles_type(type: StringName) -> bool:
	return type in [&"Texture2D", &"ImageTexture", &"Texture", &"AudioStream",
		&"AudioStreamOggVorbis", &"Resource"]


func _get_resource_type(path: String) -> String:
	if not recognises(path):
		return ""
	return "AudioStreamOggVorbis" if path.get_extension().to_lower() == "ogg" else "ImageTexture"


func _load(path: String, _original_path: String, _use_sub_threads: bool, _cache_mode: int) -> Variant:
	if not recognises(path):
		return ERR_FILE_UNRECOGNIZED

	var bytes: PackedByteArray = resolver.call(path) if resolver.is_valid() else PackedByteArray()
	if bytes.is_empty():
		push_warning("[maji_mount] not found in the mounted archives: " + path)
		return ERR_FILE_NOT_FOUND

	var resource := decode(path, bytes)
	if resource == null:
		push_warning("[maji_mount] could not decode " + path)
		return ERR_FILE_CORRUPT

	resource.resource_path = path
	return resource
