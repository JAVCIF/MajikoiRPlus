@tool
extends RefCounted
## Every .pac in a game folder, mounted together under "game://".
##
## Files can be addressed two ways:
##   "game://System/movie04.png"  a file in one specific archive
##   "movie04.png"                resolved the way the game does it: the first archive in
##                                SEARCH_ORDER that has the name wins, so the Update*.pac
##                                patches override the base archives. A loose file in the
##                                game folder (e.g. "Movie/OP.mpg") is the last fallback.

const PacArchive := preload("res://addons/maji_mount/pac/pac_archive.gd")

const SCHEME := "game://"

## Archive search order, as listed in Majikoi S's system.dat. Earlier names win.
## "Movie" is a loose folder in this game, not an archive.
const SEARCH_ORDER: Array[String] = [
	"Update8", "Update7", "Update6", "Update5", "Update4", "Update3", "Update2", "Update",
	"Config", "System", "Script", "Voice", "Stand", "Face", "Thumbnail", "Bgm", "Visual",
	"Se", "Movie", "Effect",
]

const PROBE_PATHS: Array[String] = [
	"C:/Program Files (x86)/MinatoSoft/Majikoi S",
	"C:/Program Files/MinatoSoft/Majikoi S",
]

var game_directory := ""
var warnings: Array[String] = []

## Mounted archives, sorted by name.
var archives: Array = []

var _by_name := {}
var _search: Array = []


func mount(directory: String) -> void:
	game_directory = directory
	archives.clear()
	_by_name.clear()
	_search.clear()
	warnings.clear()

	if not DirAccess.dir_exists_absolute(directory):
		warnings.append("No such directory: " + directory)
		return

	for file_name in _pac_files(directory):
		var archive := PacArchive.new()
		var error := archive.open(directory.path_join(file_name))
		if error != OK:
			warnings.append(file_name + ": " + archive.last_error())
			continue
		archives.append(archive)
		_by_name[archive.name.to_lower()] = archive

	archives.sort_custom(func(a, b): return a.name.naturalnocasecmp_to(b.name) < 0)

	_search = archives.duplicate()
	_search.sort_custom(func(a, b):
		var ra := _rank(a.name)
		var rb := _rank(b.name)
		return ra < rb if ra != rb else a.name.naturalnocasecmp_to(b.name) < 0)


func get_archive(archive_name: String):
	return _by_name.get(archive_name.to_lower())


## Splits "game://System/movie04.png" into ["System", "movie04.png"]; [] if it isn't one.
static func split(qualified: String) -> PackedStringArray:
	if not qualified.begins_with(SCHEME):
		return PackedStringArray()
	var rest := qualified.substr(SCHEME.length()).replace("\\", "/")
	var slash := rest.find("/")
	if slash <= 0 or slash == rest.length() - 1:
		return PackedStringArray()
	return PackedStringArray([rest.substr(0, slash), rest.substr(slash + 1)])


## Finds "game://Archive/name" in that archive only. Returns {} when missing.
func find_entry(qualified: String) -> Dictionary:
	var parts := split(qualified)
	if parts.is_empty():
		return {}
	var archive = get_archive(parts[0])
	return {} if archive == null else archive.get_entry(parts[1])


## Finds a bare file name the way the game does: first archive in search order.
func resolve(file_name: String) -> Dictionary:
	for archive in _search:
		var entry: Dictionary = archive.get_entry(file_name)
		if not entry.is_empty():
			return entry
	return {}


func read_entry(entry: Dictionary) -> PackedByteArray:
	var archive = get_archive(String(entry["archive"]))
	if archive == null:
		return PackedByteArray()
	var bytes: PackedByteArray = archive.read_entry(entry)
	if bytes.is_empty() and int(entry["size"]) != 0:
		push_error("[maji_mount] " + archive.qualified_path(entry) + ": " + archive.last_error())
	return bytes


## Reads "game://Archive/name", a bare name (resolved like the game), or a path relative to
## the game folder for loose files. Returns an empty array when nothing matches.
func read_file(path: String) -> PackedByteArray:
	if path.begins_with(SCHEME):
		var qualified := find_entry(path)
		return PackedByteArray() if qualified.is_empty() else read_entry(qualified)

	var relative := path.replace("\\", "/")
	var entry := resolve(relative.get_file())
	if not entry.is_empty():
		return read_entry(entry)

	var loose := game_directory.path_join(relative)
	if FileAccess.file_exists(loose):
		return FileAccess.get_file_as_bytes(loose)
	return PackedByteArray()


static func has_archives(directory: String) -> bool:
	return DirAccess.dir_exists_absolute(directory) and not _pac_files(directory).is_empty()


## The folder from maji_path.cfg next to the project, else a standard install location.
static func auto_detect(repository_root: String) -> String:
	var config := repository_root.path_join("maji_path.cfg")
	if FileAccess.file_exists(config):
		var configured := FileAccess.get_file_as_string(config).strip_edges()
		if configured != "" and has_archives(configured):
			return configured

	for candidate in PROBE_PATHS:
		if has_archives(candidate):
			return candidate
	return ""


static func _pac_files(directory: String) -> PackedStringArray:
	var found := PackedStringArray()
	for file_name in DirAccess.get_files_at(directory):
		if file_name.get_extension().to_lower() == "pac":
			found.append(file_name)
	return found


static func _rank(archive_name: String) -> int:
	for i in SEARCH_ORDER.size():
		if SEARCH_ORDER[i].to_lower() == archive_name.to_lower():
			return i
	return SEARCH_ORDER.size()
