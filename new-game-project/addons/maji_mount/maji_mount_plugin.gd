@tool
extends EditorPlugin
## Mounts the Majikoi S .pac archives under one "game://" root in the FileSystem dock,
## above res://, with each archive as a subfolder: game://System, game://Se, ...
## Modelled on The-Ham-Sandwich's wildstar_mount plugin, in GDScript so it needs no build.

const PacFileSystem := preload("res://addons/maji_mount/pac/pac_file_system.gd")
const PacResourceLoader := preload("res://addons/maji_mount/pac_resource_loader.gd")
const SignalBridge := preload("res://addons/maji_mount/maji_signal_bridge.gd")
const DatTable := preload("res://addons/maji_mount/pac/dat_table.gd")
const NmvFile := preload("res://addons/maji_mount/pac/nmv_file.gd")
const MpegPlayer := preload("res://addons/maji_mount/mpeg_player.gd")
const NexasScript := preload("res://addons/maji_mount/pac/nexas_script.gd")
const SpmFile := preload("res://addons/maji_mount/pac/spm_file.gd")

## Joins an .nmv frame's JPEG colour with its separate alpha plane on the GPU.
const NMV_SHADER := """
shader_type canvas_item;
uniform sampler2D alpha_tex : filter_linear;
uniform bool use_alpha = true;
void fragment() {
	vec4 c = texture(TEXTURE, UV);
	COLOR = vec4(c.rgb, use_alpha ? texture(alpha_tex, UV).r : 1.0);
}
"""

const GAME_DIRECTORY_SETTING := "maji/paths/game_directory"
const EXTRACT_DIRECTORY_SETTING := "maji/paths/extract_directory"
const IGNORE_EXTRACTED_SETTING := "maji/paths/ignore_extracted"
const DEFAULT_EXTRACT_DIRECTORY := "res://extracted"

const PLACEHOLDER_META := "__maji_placeholder__"
const GAME_ROOT_META := "__maji_game_root__"
const ARCHIVE_PREFIX := "pacdir:"

const WATCHDOG_SECONDS := 0.5
const ARCHIVE_COLOR := Color(1.0, 0.62, 0.78)

const PICKER_HINT := "\n\nClick to pick the Majikoi S folder (the one with the .pac files). " + \
	"Every .pac in it is mounted as a folder under game://."

enum { MENU_EXTRACT, MENU_EXTRACT_ARCHIVE, MENU_COPY_PATH, MENU_INFO, MENU_REMOUNT,
	MENU_PLAY, MENU_STOP, MENU_OPEN, MENU_OPEN_TABLE, MENU_EXPORT_CSV, MENU_PLAY_NMV, MENU_PLAY_MPEG, MENU_OPEN_SCRIPT, MENU_EXPORT_DIALOGUE, MENU_OPEN_SPM, MENU_EXPORT_SPM,
	MENU_EXPORT_NMV }

const ICONS_BY_EXTENSION := {
	"png": ["ImageTexture", "Texture2D", "Image"],
	"bmp": ["ImageTexture", "Texture2D", "Image"],
	"jpg": ["ImageTexture", "Texture2D", "Image"],
	"ogg": ["AudioStreamOggVorbis", "AudioStream"],
	"bin": ["Script", "TextFile", "File"],
	"dat": ["PackedDataContainer", "ItemList", "File"],
	"spm": ["SpriteFrames", "AnimatedSprite2D", "File"],
	"fil": ["Shader", "File"],
	"fnt": ["FontFile", "Font"],
	"mpg": ["VideoStreamPlayer", "File"],
	"nmv": ["AnimatedTexture", "VideoStreamPlayer", "File"],
}

var _filesystem = null
var _tree: Tree = null
var _hooked_tree: Tree = null
var _bridge = null
var _root_item: TreeItem = null
var _pending: Array[TreeItem] = []
var _expanded := {}
var _menu: PopupMenu = null
var _confirm: ConfirmationDialog = null
var _confirmed: Callable
var _picker: Button = null
var _picking: EditorFileDialog = null
var _preview: AudioStreamPlayer = null
var _table_window: AcceptDialog = null
var _table_tree: Tree = null
var _nmv_window: AcceptDialog = null
var _mpeg_player = null
var _script_window: AcceptDialog = null
var _script_tabs: TabContainer = null
var _script_views: Array[TextEdit] = []
var _script = null
var _spm_window: AcceptDialog = null
var _spm_list: ItemList = null
var _spm_preview: TextureRect = null
var _spm_info: Label = null
var _spm_images: Array[Image] = []
var _spm_file = null
var _spm_mode: OptionButton = null
var _spm_timer: Timer = null
var _spm_animation := 0
var _spm_frame := -1
var _nmv_view: TextureRect = null
var _nmv_label: Label = null
var _nmv_timer: Timer = null
var _nmv_audio: AudioStreamPlayer = null
var _nmv = null
var _nmv_color: ImageTexture = null
var _nmv_alpha: ImageTexture = null
var _nmv_frame := -1
var _nmv_started := 0
var _loader = null
var _since_check := 0.0
var _reinjected := false


func _enter_tree() -> void:
	_ensure_setting(GAME_DIRECTORY_SETTING, "")
	_ensure_setting(EXTRACT_DIRECTORY_SETTING, DEFAULT_EXTRACT_DIRECTORY)
	_ensure_setting(IGNORE_EXTRACTED_SETTING, true)

	_loader = PacResourceLoader.new()
	_loader.resolver = _read_archive_path
	ResourceLoader.add_resource_format_loader(_loader)

	EditorInterface.get_resource_filesystem().filesystem_changed.connect(_on_filesystem_changed)

	_mount()
	_ensure_picker.call_deferred()
	_inject.call_deferred()
	set_process(true)


func _exit_tree() -> void:
	set_process(false)

	var resources := EditorInterface.get_resource_filesystem()
	if resources.filesystem_changed.is_connected(_on_filesystem_changed):
		resources.filesystem_changed.disconnect(_on_filesystem_changed)

	if _loader != null:
		ResourceLoader.remove_resource_format_loader(_loader)
		_loader = null

	_stop_preview()
	_unhook()
	_remove_root()
	_stop_nmv()
	for control in [_menu, _confirm, _picker, _picking, _preview, _table_window, _nmv_window,
			_mpeg_player, _script_window, _spm_window]:
		if is_instance_valid(control):
			control.queue_free()
	_table_window = null
	_table_tree = null
	_nmv_window = null
	_mpeg_player = null
	_script_window = null
	_script = null
	_spm_window = null
	_spm_images = []
	_menu = null
	_confirm = null
	_picker = null
	_picking = null
	_preview = null
	_filesystem = null


func _process(delta: float) -> void:
	_since_check += delta
	if _since_check < WATCHDOG_SECONDS:
		return
	_since_check = 0.0

	_keep_picker_on_top()

	if _filesystem == null or _filesystem.archives.is_empty():
		return

	# The dock rebuilds its tree on every filesystem rescan, which drops our root.
	if _root_item == null or not is_instance_valid(_root_item):
		if not _reinjected:
			_reinjected = true
			print("[maji_mount] dock rebuilt its tree; restoring game:// " +
				"(this is expected and will not be logged again)")
		_inject()


# --- Mounting --------------------------------------------------------------

func _mount() -> void:
	var configured := String(ProjectSettings.get_setting(GAME_DIRECTORY_SETTING, "")).strip_edges()
	var repository_root := ProjectSettings.globalize_path("res://").path_join("..").simplify_path()

	var directory := ProjectSettings.globalize_path(configured) if configured != "" \
		else PacFileSystem.auto_detect(repository_root)

	if directory == "":
		_filesystem = null
		print("[maji_mount] no Majikoi S folder set yet. Click \"Select game folder…\" at the " +
			"top of the FileSystem dock.")
		_update_picker()
		return

	var mounted = PacFileSystem.new()
	mounted.mount(directory)
	_filesystem = mounted

	print("[maji_mount] mounted %d archive(s) from %s" % [mounted.archives.size(), directory])
	for warning in mounted.warnings:
		push_warning("[maji_mount] " + warning)
	_update_picker()


func _remount() -> void:
	_expanded.clear()
	_remove_root()
	_mount()
	_inject()


func _read_archive_path(path: String) -> PackedByteArray:
	return PackedByteArray() if _filesystem == null else _filesystem.read_file(path)


func _on_filesystem_changed() -> void:
	_inject.call_deferred()


# --- Dock tree -------------------------------------------------------------

func _resolve_tree() -> Tree:
	if _tree != null and is_instance_valid(_tree):
		return _tree
	var dock := EditorInterface.get_file_system_dock()
	_tree = (_find_by_class(dock, "Tree", 0) as Tree) if dock != null else null
	return _tree


func _inject() -> void:
	if _filesystem == null:
		return

	var tree := _resolve_tree()
	var root: TreeItem = tree.get_root() if tree != null else null
	if tree == null or root == null:
		return

	if _hooked_tree == null or not is_instance_valid(_hooked_tree) or _hooked_tree != tree:
		_unhook()
		_hooked_tree = tree
		tree.item_collapsed.connect(_on_item_collapsed)
		_bridge = SignalBridge.new()
		_bridge.install(tree, _is_ours, _on_activated, _on_mouse_selected, _on_selected)

	_remove_root()

	if _filesystem.archives.is_empty():
		print("[maji_mount] no .pac archives in " + _filesystem.game_directory)
		return

	var game := tree.create_item(root)
	game.set_text(0, PacFileSystem.SCHEME)
	game.set_metadata(0, GAME_ROOT_META)
	game.set_selectable(0, false)
	game.set_icon(0, _folder_icon())
	game.set_icon_modulate(0, ARCHIVE_COLOR)
	game.set_tooltip_text(0, "%s\n%d archive(s)" % [_filesystem.game_directory, _filesystem.archives.size()])
	_add_placeholder(tree, game)
	game.collapsed = true
	_root_item = game

	var res_root := _find_res_root(root)
	if res_root != null:
		game.move_before(res_root)

	_restore_expansion(game)


func _unhook() -> void:
	if _bridge != null:
		_bridge.uninstall()
	_bridge = null
	if _hooked_tree != null and is_instance_valid(_hooked_tree):
		if _hooked_tree.item_collapsed.is_connected(_on_item_collapsed):
			_hooked_tree.item_collapsed.disconnect(_on_item_collapsed)
	_hooked_tree = null


func _remove_root() -> void:
	if _root_item != null and is_instance_valid(_root_item):
		var parent := _root_item.get_parent()
		if parent != null:
			parent.remove_child(_root_item)
		_root_item.free()
	_root_item = null
	_pending.clear()


func _restore_expansion(item: TreeItem) -> void:
	if not _expanded.has(String(item.get_metadata(0))):
		return
	_ensure_populated(item)
	item.collapsed = false
	var child := item.get_first_child()
	while child != null:
		if String(child.get_metadata(0)).begins_with(ARCHIVE_PREFIX):
			_restore_expansion(child)
		child = child.get_next()


func _on_item_collapsed(item: TreeItem) -> void:
	if not _is_ours(item):
		return
	var meta := String(item.get_metadata(0))
	if item.collapsed:
		_expanded.erase(meta)
	else:
		_expanded[meta] = true

	if item.collapsed or _filesystem == null or not _has_placeholder(item):
		return
	_pending.append(item)
	_flush_pending.call_deferred()


func _flush_pending() -> void:
	var work := _pending.duplicate()
	_pending.clear()
	for item in work:
		if is_instance_valid(item):
			_ensure_populated(item)


func _ensure_populated(item: TreeItem) -> void:
	if not _has_placeholder(item) or _filesystem == null:
		return
	var placeholder := item.get_child(0)
	item.remove_child(placeholder)
	placeholder.free()

	var meta := String(item.get_metadata(0))
	if meta == GAME_ROOT_META:
		_populate_game(item)
	elif meta.begins_with(ARCHIVE_PREFIX):
		var archive = _filesystem.get_archive(meta.substr(ARCHIVE_PREFIX.length()))
		if archive != null:
			_populate_archive(item, archive)


## game:// holds one folder per .pac.
func _populate_game(parent: TreeItem) -> void:
	var tree := _resolve_tree()
	if tree == null:
		return
	for archive in _filesystem.archives:
		var item := tree.create_item(parent)
		item.set_text(0, archive.name)
		item.set_metadata(0, ARCHIVE_PREFIX + archive.name)
		item.set_icon(0, _folder_icon())
		item.set_icon_modulate(0, ARCHIVE_COLOR)
		item.set_tooltip_text(0, "%s\n%d files · pack type %d · %s" % [archive.path, archive.count,
			archive.pack_type, String.humanize_size(archive.file_length)])
		_add_placeholder(tree, item)
		item.collapsed = true


func _populate_archive(parent: TreeItem, archive) -> void:
	var tree := _resolve_tree()
	if tree == null:
		return

	var entries: Array = archive.entries().duplicate()
	if entries.is_empty() and archive.last_error() != "":
		push_warning("[maji_mount] %s.pac: %s" % [archive.name, archive.last_error()])
	entries.sort_custom(func(a, b): return String(a["name"]).naturalnocasecmp_to(String(b["name"])) < 0)

	var file_icon := _file_icon()
	for entry in entries:
		var item := tree.create_item(parent)
		item.set_text(0, entry["name"])
		item.set_metadata(0, archive.qualified_path(entry))
		var icon := _icon_for(String(entry["name"]))
		item.set_icon(0, icon if icon != null else file_icon)
		item.set_tooltip_text(0, _describe(archive, entry))


func _has_placeholder(item: TreeItem) -> bool:
	return item.get_child_count() == 1 and String(item.get_child(0).get_metadata(0)) == PLACEHOLDER_META


func _add_placeholder(tree: Tree, parent: TreeItem) -> void:
	var placeholder := tree.create_item(parent)
	placeholder.set_text(0, "…")
	placeholder.set_selectable(0, false)
	placeholder.set_metadata(0, PLACEHOLDER_META)


func _find_res_root(root: TreeItem) -> TreeItem:
	var child := root.get_first_child()
	while child != null:
		if child.get_text(0).begins_with("res://"):
			return child
		child = child.get_next()
	return null


# --- Clicks and the context menu -------------------------------------------

func _is_ours(item: TreeItem) -> bool:
	if item == null or not is_instance_valid(item):
		return false
	var meta := String(item.get_metadata(0))
	return meta == PLACEHOLDER_META or meta == GAME_ROOT_META or \
		meta.begins_with(ARCHIVE_PREFIX) or not _entry_for(meta).is_empty()


func _entry_for(meta: String) -> Dictionary:
	if _filesystem == null or not meta.begins_with(PacFileSystem.SCHEME):
		return {}
	return _filesystem.find_entry(meta)


## Double-click or Enter.
func _on_activated(item: TreeItem) -> void:
	var entry := _entry_for(String(item.get_metadata(0)))
	if entry.is_empty():
		_ensure_populated(item)
		item.collapsed = not item.collapsed
		return
	var file_name := String(entry["name"])
	if _is_audio(file_name):
		_play_preview(entry)
	elif _is_image(file_name):
		_open_entry(entry)
	elif _is_table(file_name):
		_open_table(entry)
	elif _is_nmv(file_name):
		_play_nmv(entry)
	elif _is_mpeg(file_name):
		_play_mpeg(entry)
	elif _is_script(file_name):
		_open_script(entry)
	elif _is_spm(file_name):
		_open_spm(entry)
	else:
		_extract_entry(entry)


## Single click: show images and audio in the Inspector.
func _on_selected(item: TreeItem) -> void:
	var entry := _entry_for(String(item.get_metadata(0)))
	if entry.is_empty():
		return
	var file_name := String(entry["name"])
	if _is_image(file_name) or _is_audio(file_name):
		_open_entry(entry)


func _on_mouse_selected(item: TreeItem, _position: Vector2, button: int) -> void:
	if button != MOUSE_BUTTON_RIGHT:
		return

	var meta := String(item.get_metadata(0))
	var menu := _ensure_menu()
	menu.clear()

	var entry := _entry_for(meta)
	if not entry.is_empty():
		var file_name := String(entry["name"])
		if _is_audio(file_name):
			menu.add_item("Play", MENU_PLAY)
			menu.add_item("Stop", MENU_STOP)
			menu.add_separator()
		elif _is_image(file_name):
			menu.add_item("Open in Inspector", MENU_OPEN)
			menu.add_separator()
		elif _is_table(file_name):
			menu.add_item("Open table", MENU_OPEN_TABLE)
			menu.add_item("Export as CSV", MENU_EXPORT_CSV)
			menu.add_separator()
		elif _is_nmv(file_name):
			menu.add_item("Play", MENU_PLAY_NMV)
			menu.add_item("Export frames", MENU_EXPORT_NMV)
			menu.add_separator()
		elif _is_mpeg(file_name):
			menu.add_item("Play", MENU_PLAY_MPEG)
			menu.add_separator()
		elif _is_spm(file_name):
			menu.add_item("Open sprites", MENU_OPEN_SPM)
			menu.add_item("Export sprites as PNG", MENU_EXPORT_SPM)
			menu.add_separator()
		elif _is_script(file_name):
			menu.add_item("Open script", MENU_OPEN_SCRIPT)
			menu.add_item("Export dialogue", MENU_EXPORT_DIALOGUE)
			menu.add_separator()
		menu.add_item("Extract", MENU_EXTRACT)
	elif meta.begins_with(ARCHIVE_PREFIX):
		menu.add_item("Extract whole archive…", MENU_EXTRACT_ARCHIVE)

	menu.add_item("Copy path", MENU_COPY_PATH)
	menu.add_item("Print info", MENU_INFO)
	menu.add_separator()
	menu.add_item("Remount archives", MENU_REMOUNT)

	menu.reset_size()
	menu.position = DisplayServer.mouse_get_position()
	menu.popup()


func _on_menu_pressed(id: int) -> void:
	if id == MENU_REMOUNT:
		_remount()
		return
	if id == MENU_STOP:
		_stop_preview()
		return

	var tree := _resolve_tree()
	var item: TreeItem = tree.get_selected() if tree != null else null
	if item == null or _filesystem == null:
		return

	var meta := String(item.get_metadata(0))

	if id == MENU_COPY_PATH:
		var path := meta
		if meta == GAME_ROOT_META:
			path = PacFileSystem.SCHEME
		elif meta.begins_with(ARCHIVE_PREFIX):
			path = PacFileSystem.SCHEME + meta.substr(ARCHIVE_PREFIX.length()) + "/"
		DisplayServer.clipboard_set(path)
		print("[maji_mount] copied " + path)
		return

	var entry := _entry_for(meta)
	if not entry.is_empty():
		match id:
			MENU_PLAY:
				_play_preview(entry)
			MENU_OPEN:
				_open_entry(entry)
			MENU_OPEN_TABLE:
				_open_table(entry)
			MENU_EXPORT_CSV:
				_export_csv(entry)
			MENU_PLAY_NMV:
				_play_nmv(entry)
			MENU_PLAY_MPEG:
				_play_mpeg(entry)
			MENU_OPEN_SCRIPT:
				_open_script(entry)
			MENU_OPEN_SPM:
				_open_spm(entry)
			MENU_EXPORT_SPM:
				_export_spm(entry)
			MENU_EXPORT_DIALOGUE:
				_export_dialogue(entry)
			MENU_EXPORT_NMV:
				_export_nmv(entry)
			MENU_EXTRACT:
				_extract_entry(entry)
			MENU_INFO:
				var archive = _filesystem.get_archive(String(entry["archive"]))
				print("[maji_mount] " + _describe(archive, entry).replace("\n", "\n    "))
		return

	if meta == GAME_ROOT_META:
		if id == MENU_INFO:
			print("[maji_mount] game:// — %s\n    %d archive(s)" %
				[_filesystem.game_directory, _filesystem.archives.size()])
		return

	if meta.begins_with(ARCHIVE_PREFIX):
		var archive = _filesystem.get_archive(meta.substr(ARCHIVE_PREFIX.length()))
		if archive == null:
			return
		if id == MENU_EXTRACT_ARCHIVE:
			_confirm_extract_archive(archive)
		elif id == MENU_INFO:
			print("[maji_mount] game://%s — %s\n    %d files, pack type %d, %s" % [archive.name,
				archive.path, archive.count, archive.pack_type, String.humanize_size(archive.file_length)])


func _ensure_menu() -> PopupMenu:
	if _menu != null and is_instance_valid(_menu):
		return _menu
	_menu = PopupMenu.new()
	_menu.id_pressed.connect(_on_menu_pressed)
	EditorInterface.get_base_control().add_child(_menu)
	return _menu


# --- Preview ---------------------------------------------------------------

static func _is_audio(file_name: String) -> bool:
	return file_name.get_extension().to_lower() == "ogg"


static func _is_image(file_name: String) -> bool:
	return file_name.get_extension().to_lower() in ["png", "bmp", "jpg", "jpeg"]


func _load_entry(entry: Dictionary) -> Resource:
	var archive = _filesystem.get_archive(String(entry["archive"]))
	var path: String = archive.qualified_path(entry)
	var bytes: PackedByteArray = _filesystem.read_entry(entry)
	if bytes.is_empty():
		return null
	var resource := PacResourceLoader.decode(path, bytes)
	if resource == null:
		push_error("[maji_mount] could not decode " + path)
	return resource


func _open_entry(entry: Dictionary) -> void:
	var resource := _load_entry(entry)
	if resource != null:
		EditorInterface.edit_resource(resource)


func _play_preview(entry: Dictionary) -> void:
	var stream := _load_entry(entry) as AudioStream
	if stream == null:
		return
	if _preview == null or not is_instance_valid(_preview):
		_preview = AudioStreamPlayer.new()
		EditorInterface.get_base_control().add_child(_preview)
	_preview.stream = stream
	_preview.play()
	print("[maji_mount] playing %s — %.2fs" % [stream.resource_name, stream.get_length()])


func _stop_preview() -> void:
	if _preview != null and is_instance_valid(_preview):
		_preview.stop()


# --- Tables (.dat) ----------------------------------------------------------

static func _is_table(file_name: String) -> bool:
	return file_name.get_extension().to_lower() == "dat"


func _read_table(entry: Dictionary):
	var bytes: PackedByteArray = _filesystem.read_entry(entry)
	if bytes.is_empty():
		return null
	var table = DatTable.new()
	if not table.parse(bytes):
		push_warning("[maji_mount] game://%s/%s: %s" % [entry["archive"], entry["name"], table.error])
		return null
	return table


func _open_table(entry: Dictionary) -> void:
	var table = _read_table(entry)
	if table == null:
		return

	if _table_window == null or not is_instance_valid(_table_window):
		_table_window = AcceptDialog.new()
		_table_window.ok_button_text = "Close"
		_table_window.min_size = Vector2i(900, 560)
		_table_tree = Tree.new()
		_table_tree.hide_root = true
		_table_tree.column_titles_visible = true
		_table_tree.select_mode = Tree.SELECT_ROW
		_table_tree.size_flags_vertical = Control.SIZE_EXPAND_FILL
		_table_window.add_child(_table_tree)
		EditorInterface.get_base_control().add_child(_table_window)

	var columns: int = table.column_count()
	var tree := _table_tree
	tree.clear()
	tree.columns = columns + 1
	tree.set_column_title(0, "#")
	tree.set_column_expand(0, false)
	tree.set_column_custom_minimum_width(0, 56)
	for c in columns:
		tree.set_column_title(c + 1, table.column_label(c))
		tree.set_column_expand(c + 1, true)
		tree.set_column_clip_content(c + 1, true)

	var root := tree.create_item()
	var index := 0
	for row in table.rows:
		var item := tree.create_item(root)
		item.set_text(0, str(index))
		for c in columns:
			item.set_text(c + 1, str(row[c]))
		index += 1

	_table_window.title = "game://%s/%s — %d rows × %d columns" % [entry["archive"], entry["name"],
		table.rows.size(), columns]
	_table_window.popup_centered_ratio(0.75)


func _export_csv(entry: Dictionary) -> void:
	var table = _read_table(entry)
	if table == null:
		return

	var folder := _ensure_extract_root().path_join(String(entry["archive"]))
	DirAccess.make_dir_recursive_absolute(folder)
	var destination := folder.path_join(String(entry["name"]).get_basename().validate_filename() + ".csv")

	var file := FileAccess.open(destination, FileAccess.WRITE)
	if file == null:
		push_error("[maji_mount] cannot write " + destination)
		return
	for line in table.to_csv_lines():
		file.store_csv_line(line)
	print("[maji_mount] game://%s/%s -> %s (%d rows)" % [entry["archive"], entry["name"],
		destination, table.rows.size()])


# --- Scripts (.bin) ----------------------------------------------------------

static func _is_script(file_name: String) -> bool:
	return file_name.get_extension().to_lower() == "bin"


func _read_script(entry: Dictionary):
	var bytes: PackedByteArray = _filesystem.read_entry(entry)
	if bytes.is_empty():
		return null
	var script_file = NexasScript.new()
	if not script_file.parse(bytes):
		push_warning("[maji_mount] game://%s/%s: %s" % [entry["archive"], entry["name"],
			script_file.error])
		return null
	return script_file


## Shows a script's dialogue, string constants and code listing in tabs.
func _open_script(entry: Dictionary) -> void:
	var script_file = _read_script(entry)
	if script_file == null:
		_extract_entry(entry)
		return
	_ensure_script_window()
	_script = script_file
	var messages: Array = script_file.dialogue()

	_script_views[0].text = script_file.dialogue_text()
	_script_views[1].text = script_file.strings_text()
	_script_views[2].text = ""
	_script_views[2].set_meta("filled", false)
	for view in _script_views:
		view.scroll_vertical = 0
	_script_tabs.current_tab = 0

	_script_window.title = "game://%s/%s — %d messages, %d strings, %d instructions%s" % [
		entry["archive"], entry["name"], messages.size(), script_file.strings.size(),
		script_file.instruction_count(), " (older layout)" if script_file.legacy else ""]
	_script_window.popup_centered_ratio(0.75)


func _ensure_script_window() -> void:
	if _script_window != null and is_instance_valid(_script_window):
		return
	_script_window = AcceptDialog.new()
	_script_window.ok_button_text = "Close"
	_script_window.min_size = Vector2i(900, 600)
	_script_window.exclusive = false

	_script_tabs = TabContainer.new()
	_script_tabs.size_flags_vertical = Control.SIZE_EXPAND_FILL
	_script_window.add_child(_script_tabs)

	_script_views = []
	for title in ["Dialogue", "Strings", "Code"]:
		var view := TextEdit.new()
		view.name = title
		view.editable = false
		view.wrap_mode = TextEdit.LINE_WRAPPING_BOUNDARY if title == "Dialogue" \
			else TextEdit.LINE_WRAPPING_NONE
		view.size_flags_vertical = Control.SIZE_EXPAND_FILL
		_script_tabs.add_child(view)
		_script_views.append(view)
	# The listing can run to hundreds of thousands of lines: build it when first shown.
	_script_tabs.tab_changed.connect(func(tab: int):
		if tab == 2 and _script != null and not bool(_script_views[2].get_meta("filled", false)):
			_script_views[2].text = _script.disassembly()
			_script_views[2].set_meta("filled", true))
	EditorInterface.get_base_control().add_child(_script_window)


## Writes the dialogue to extracted/<archive>/<name>.txt.
func _export_dialogue(entry: Dictionary) -> void:
	var script_file = _read_script(entry)
	if script_file == null:
		return
	var folder := _ensure_extract_root().path_join(String(entry["archive"]))
	DirAccess.make_dir_recursive_absolute(folder)
	var destination := folder.path_join(String(entry["name"]).get_basename().validate_filename() + ".txt")
	var file := FileAccess.open(destination, FileAccess.WRITE)
	if file == null:
		push_error("[maji_mount] cannot write " + destination)
		return
	file.store_string(script_file.dialogue_text())
	print("[maji_mount] game://%s/%s -> %s (%d messages)" % [entry["archive"], entry["name"],
		destination, script_file.dialogue().size()])


# --- Sprite maps (.spm) ------------------------------------------------------

static func _is_spm(file_name: String) -> bool:
	return file_name.get_extension().to_lower() == "spm"


## Reads an .spm and renders every pattern: returns [spm, images] or [].
func _render_spm(entry: Dictionary) -> Array:
	var bytes: PackedByteArray = _filesystem.read_entry(entry)
	if bytes.is_empty():
		return []
	var spm = SpmFile.new()
	if not spm.parse(bytes):
		push_warning("[maji_mount] game://%s/%s: %s" % [entry["archive"], entry["name"], spm.error])
		return []

	# The PNGs live next to the .spm (System.pac); fall back to the game's search order.
	var sources: Array = []
	for image_name in spm.images:
		var image_entry: Dictionary = _filesystem.find_entry("%s%s/%s" % [PacFileSystem.SCHEME,
			entry["archive"], image_name])
		if image_entry.is_empty():
			image_entry = _filesystem.resolve(image_name)
		var image: Image = null
		if not image_entry.is_empty():
			var resource = PacResourceLoader.decode(image_name, _filesystem.read_entry(image_entry))
			if resource is Texture2D:
				image = (resource as Texture2D).get_image()
				image.convert(Image.FORMAT_RGBA8)
		if image == null:
			push_warning("[maji_mount] %s: image %s not found" % [entry["name"], image_name])
		sources.append(image)

	var rendered: Array[Image] = []
	for i in spm.patterns.size():
		rendered.append(spm.render(i, sources))
	return [spm, rendered]


## Shows a sprite map's animations (or its raw patterns) as thumbnails; selecting one shows
## it full size and plays it if it has several frames.
func _open_spm(entry: Dictionary) -> void:
	var result := _render_spm(entry)
	if result.is_empty():
		_extract_entry(entry)
		return
	_spm_file = result[0]
	_spm_images = result[1]
	_ensure_spm_window()
	_spm_mode.clear()
	if not _spm_file.animations.is_empty():
		_spm_mode.add_item("Animations (%d)" % _spm_file.animations.size(), 0)
	_spm_mode.add_item("Patterns (%d)" % _spm_images.size(), 1)
	_spm_mode.select(0)
	_fill_spm_list()

	_spm_window.title = "game://%s/%s — %d patterns, %d animations" % [entry["archive"],
		entry["name"], _spm_images.size(), _spm_file.animations.size()]
	_spm_window.popup_centered_ratio(0.75)


func _spm_showing_animations() -> bool:
	return _spm_mode.get_selected_id() == 0


func _fill_spm_list() -> void:
	_spm_timer.stop()
	_spm_list.clear()
	_spm_preview.texture = null
	var animations := _spm_showing_animations()
	var count: int = _spm_file.animations.size() if animations else _spm_images.size()
	for i in count:
		var image: Image
		var label := ""
		var tooltip := ""
		if animations:
			var animation: Dictionary = _spm_file.animations[i]
			var frames: Array = animation["frames"]
			image = _spm_file.render_frame(frames[0], _spm_images) if not frames.is_empty() \
				else Image.create_empty(1, 1, false, Image.FORMAT_RGBA8)
			var animation_name := String(animation["name"])
			label = "%d %s" % [i, animation_name] if animation_name != "" else str(i)
			if frames.size() > 1:
				label += " ▶"
			var indexes := PackedStringArray()
			for frame in frames:
				var layer_indexes := PackedStringArray()
				for value in frame["patterns"]:
					layer_indexes.append(str(value))
				indexes.append(",".join(layer_indexes))
			tooltip = "animation %d%s · %d frame(s) · patterns %s" % [i,
				(" · " + animation_name) if animation_name != "" else "", frames.size(),
				" ".join(indexes)]
		else:
			image = _spm_images[i]
			label = "%d\n%d×%d" % [i, image.get_width(), image.get_height()]
			tooltip = "pattern %d · %d×%d · %s" % [i, image.get_width(), image.get_height(),
				", ".join(_spm_part_images(_spm_file, i))]
		var index := _spm_list.add_item(label, ImageTexture.create_from_image(_spm_thumbnail(image)))
		_spm_list.set_item_tooltip(index, tooltip)
	_spm_info.text = "%d patterns from %s" % [_spm_images.size(), ", ".join(_spm_file.images)]
	if count > 0:
		_spm_list.select(0)
		_on_spm_selected(0)


static func _spm_thumbnail(image: Image) -> Image:
	var thumbnail := image.duplicate() as Image
	var longest := maxi(thumbnail.get_width(), thumbnail.get_height())
	if longest > 96:
		var factor := 96.0 / longest
		thumbnail.resize(maxi(1, int(thumbnail.get_width() * factor)),
			maxi(1, int(thumbnail.get_height() * factor)), Image.INTERPOLATE_BILINEAR)
	return thumbnail


static func _spm_part_images(spm, index: int) -> PackedStringArray:
	var names := PackedStringArray()
	for part in spm.patterns[index]["parts"]:
		var image_index: int = part["image"]
		if image_index >= 0 and image_index < spm.images.size() \
				and not names.has(spm.images[image_index]):
			names.append(spm.images[image_index])
	return names


func _on_spm_selected(index: int) -> void:
	_spm_timer.stop()
	if not _spm_showing_animations():
		if index >= 0 and index < _spm_images.size():
			_spm_preview.texture = ImageTexture.create_from_image(_spm_images[index])
		return
	if index < 0 or index >= _spm_file.animations.size():
		return
	_spm_animation = index
	_spm_frame = -1
	_step_spm_animation()


## Shows the next frame of the selected animation and waits for its duration.
func _step_spm_animation() -> void:
	var frames: Array = _spm_file.animations[_spm_animation]["frames"]
	if frames.is_empty():
		_spm_preview.texture = null
		return
	_spm_frame = (_spm_frame + 1) % frames.size()
	var frame: Dictionary = frames[_spm_frame]
	_spm_preview.texture = ImageTexture.create_from_image(_spm_file.render_frame(frame, _spm_images))
	if frames.size() > 1:
		_spm_timer.start(maxf(int(frame["duration"]), 1) / 60.0)


func _ensure_spm_window() -> void:
	if _spm_window != null and is_instance_valid(_spm_window):
		return
	_spm_window = AcceptDialog.new()
	_spm_window.ok_button_text = "Close"
	_spm_window.min_size = Vector2i(1000, 640)
	_spm_window.exclusive = false

	var box := VBoxContainer.new()
	_spm_window.add_child(box)
	_spm_mode = OptionButton.new()
	_spm_mode.item_selected.connect(func(_i): _fill_spm_list())
	box.add_child(_spm_mode)
	var split := HSplitContainer.new()
	split.size_flags_vertical = Control.SIZE_EXPAND_FILL
	box.add_child(split)

	_spm_list = ItemList.new()
	_spm_list.custom_minimum_size = Vector2(360, 0)
	_spm_list.max_columns = 0
	_spm_list.icon_mode = ItemList.ICON_MODE_TOP
	_spm_list.fixed_column_width = 110
	_spm_list.same_column_width = true
	_spm_list.item_selected.connect(_on_spm_selected)
	split.add_child(_spm_list)

	var stage := Panel.new()
	stage.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	var background := StyleBoxFlat.new()
	background.bg_color = Color(0.22, 0.22, 0.26)
	stage.add_theme_stylebox_override("panel", background)
	split.add_child(stage)
	_spm_preview = TextureRect.new()
	_spm_preview.set_anchors_preset(Control.PRESET_FULL_RECT)
	_spm_preview.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
	_spm_preview.stretch_mode = TextureRect.STRETCH_KEEP_CENTERED
	stage.add_child(_spm_preview)

	_spm_info = Label.new()
	_spm_info.clip_text = true
	box.add_child(_spm_info)

	_spm_timer = Timer.new()
	_spm_timer.one_shot = true
	_spm_timer.timeout.connect(_step_spm_animation)
	_spm_window.add_child(_spm_timer)
	_spm_window.visibility_changed.connect(func():
		if not _spm_window.visible:
			_spm_timer.stop())
	EditorInterface.get_base_control().add_child(_spm_window)


## Writes every pattern to extracted/<archive>/<name>/NNN.png.
func _export_spm(entry: Dictionary) -> void:
	var result := _render_spm(entry)
	if result.is_empty():
		return
	var images: Array[Image] = result[1]
	var folder := _ensure_extract_root().path_join(String(entry["archive"])) \
		.path_join(String(entry["name"]).get_basename().validate_filename())
	DirAccess.make_dir_recursive_absolute(folder)
	for i in images.size():
		images[i].save_png(folder.path_join("%03d.png" % i))
	print("[maji_mount] game://%s/%s -> %s (%d patterns)" % [entry["archive"], entry["name"],
		folder, images.size()])


# --- Animations (.nmv) -------------------------------------------------------

static func _is_mpeg(file_name: String) -> bool:
	return file_name.get_extension().to_lower() in ["mpg", "mpeg", "m1v"]


## Decodes the movie in GDScript (picture only) and plays it in its own window.
func _play_mpeg(entry: Dictionary) -> void:
	var bytes: PackedByteArray = _filesystem.read_entry(entry)
	if bytes.is_empty():
		return
	if _mpeg_player == null or not is_instance_valid(_mpeg_player):
		_mpeg_player = MpegPlayer.new()
		EditorInterface.get_base_control().add_child(_mpeg_player)
	_stop_nmv()
	_mpeg_player.play(bytes, "game://%s/%s" % [entry["archive"], entry["name"]])


static func _is_nmv(file_name: String) -> bool:
	return file_name.get_extension().to_lower() == "nmv"


func _read_nmv(entry: Dictionary):
	var bytes: PackedByteArray = _filesystem.read_entry(entry)
	if bytes.is_empty():
		return null
	var nmv = NmvFile.new()
	if not nmv.parse(bytes):
		push_warning("[maji_mount] game://%s/%s: %s" % [entry["archive"], entry["name"], nmv.error])
		return null
	return nmv


func _play_nmv(entry: Dictionary) -> void:
	var nmv = _read_nmv(entry)
	if nmv == null:
		return
	_stop_nmv()
	_ensure_nmv_window()
	_nmv = nmv
	_nmv_frame = -1
	_nmv_color = null
	_nmv_alpha = null

	var title := "game://%s/%s — %d×%d, %d frames, %.1f fps, %.2fs%s" % [entry["archive"],
		entry["name"], nmv.width, nmv.height, nmv.frame_count(), nmv.frames_per_second(),
		nmv.duration_ms() / 1000.0, ", with audio" if not nmv.audio.is_empty() else ""]
	_nmv_window.title = title
	_nmv_label.text = title

	if not nmv.audio.is_empty():
		var stream := AudioStreamOggVorbis.load_from_buffer(nmv.audio)
		if stream != null:
			stream.loop = true
			_nmv_audio.stream = stream
			_nmv_audio.play()

	_nmv_started = Time.get_ticks_msec()
	_show_nmv_frame(0)
	_nmv_timer.start()
	_nmv_window.popup_centered_ratio(0.6)


func _ensure_nmv_window() -> void:
	if _nmv_window != null and is_instance_valid(_nmv_window):
		return

	_nmv_window = AcceptDialog.new()
	_nmv_window.ok_button_text = "Close"
	_nmv_window.min_size = Vector2i(640, 480)
	_nmv_window.confirmed.connect(_stop_nmv)
	_nmv_window.canceled.connect(_stop_nmv)
	_nmv_window.close_requested.connect(_stop_nmv)

	var box := VBoxContainer.new()
	_nmv_window.add_child(box)

	var stage := Panel.new()
	stage.size_flags_vertical = Control.SIZE_EXPAND_FILL
	var checker := StyleBoxFlat.new()
	checker.bg_color = Color(0.16, 0.16, 0.18)
	stage.add_theme_stylebox_override("panel", checker)
	box.add_child(stage)

	_nmv_view = TextureRect.new()
	_nmv_view.set_anchors_preset(Control.PRESET_FULL_RECT)
	_nmv_view.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
	_nmv_view.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
	var shader := Shader.new()
	shader.code = NMV_SHADER
	var material := ShaderMaterial.new()
	material.shader = shader
	_nmv_view.material = material
	stage.add_child(_nmv_view)

	_nmv_label = Label.new()
	_nmv_label.clip_text = true
	box.add_child(_nmv_label)

	_nmv_timer = Timer.new()
	_nmv_timer.wait_time = 1.0 / 120.0
	_nmv_timer.timeout.connect(_tick_nmv)
	_nmv_window.add_child(_nmv_timer)

	_nmv_audio = AudioStreamPlayer.new()
	_nmv_window.add_child(_nmv_audio)

	EditorInterface.get_base_control().add_child(_nmv_window)


func _tick_nmv() -> void:
	if _nmv == null or _nmv_window == null or not _nmv_window.visible:
		_stop_nmv()
		return
	var elapsed := (Time.get_ticks_msec() - _nmv_started) % maxi(_nmv.duration_ms(), 1)
	_show_nmv_frame(_nmv.frame_at(elapsed))


func _show_nmv_frame(index: int) -> void:
	if index == _nmv_frame:
		return
	var frame: Dictionary = _nmv.decode_frame(index)
	if frame.is_empty():
		push_warning("[maji_mount] " + _nmv.error)
		_stop_nmv()
		return
	_nmv_frame = index

	var color: Image = frame["color"]
	if _nmv_color == null or Vector2i(_nmv_color.get_size()) != color.get_size():
		_nmv_color = ImageTexture.create_from_image(color)
		_nmv_view.texture = _nmv_color
	else:
		_nmv_color.update(color)

	var material := _nmv_view.material as ShaderMaterial
	var alpha: Image = frame["alpha"]
	material.set_shader_parameter("use_alpha", alpha != null)
	if alpha != null:
		if _nmv_alpha == null or Vector2i(_nmv_alpha.get_size()) != alpha.get_size():
			_nmv_alpha = ImageTexture.create_from_image(alpha)
			material.set_shader_parameter("alpha_tex", _nmv_alpha)
		else:
			_nmv_alpha.update(alpha)


func _stop_nmv() -> void:
	if _nmv_timer != null and is_instance_valid(_nmv_timer):
		_nmv_timer.stop()
	if _nmv_audio != null and is_instance_valid(_nmv_audio):
		_nmv_audio.stop()
	_nmv = null


## Writes every frame as <n>.jpg (colour) and <n>_alpha.png (alpha) plus frames.csv with
## the timings, into extracted/<archive>/<name>/.
func _export_nmv(entry: Dictionary) -> void:
	var nmv = _read_nmv(entry)
	if nmv == null:
		return

	var folder := _ensure_extract_root().path_join(String(entry["archive"])) \
		.path_join(String(entry["name"]).get_basename().validate_filename())
	DirAccess.make_dir_recursive_absolute(folder)

	var timings := FileAccess.open(folder.path_join("frames.csv"), FileAccess.WRITE)
	if timings == null:
		push_error("[maji_mount] cannot write into " + folder)
		return
	timings.store_csv_line(PackedStringArray(["frame", "time_ms", "color", "alpha"]))

	var written := 0
	for i in nmv.frame_count():
		var frame: Dictionary = nmv.decode_frame(i)
		if frame.is_empty():
			push_warning("[maji_mount] " + nmv.error)
			continue
		var stem := "%04d" % i
		var jpeg := FileAccess.open(folder.path_join(stem + ".jpg"), FileAccess.WRITE)
		jpeg.store_buffer(frame["jpeg"])
		var alpha_name := ""
		if frame["alpha"] != null:
			alpha_name = stem + "_alpha.png"
			(frame["alpha"] as Image).save_png(folder.path_join(alpha_name))
		timings.store_csv_line(PackedStringArray([str(i), str(nmv.frames[i]["time"]),
			stem + ".jpg", alpha_name]))
		written += 1

	print("[maji_mount] game://%s/%s -> %s (%d frames)" % [entry["archive"], entry["name"],
		folder, written])
	if not nmv.audio.is_empty():
		var audio := FileAccess.open(folder.path_join("audio.ogg"), FileAccess.WRITE)
		audio.store_buffer(nmv.audio)


# --- Extracting ------------------------------------------------------------

func _extract_entry(entry: Dictionary) -> void:
	var destination := _write(entry)
	if destination != "":
		print("[maji_mount] game://%s/%s -> %s" % [entry["archive"], entry["name"], destination])


func _confirm_extract_archive(archive) -> void:
	var entries: Array = archive.entries()
	if entries.is_empty():
		print("[maji_mount] %s.pac holds no files" % archive.name)
		return
	var total := 0
	for entry in entries:
		total += int(entry["size"])

	if _confirm == null or not is_instance_valid(_confirm):
		_confirm = ConfirmationDialog.new()
		_confirm.title = "Extract from archive"
		_confirm.confirmed.connect(func():
			var action := _confirmed
			_confirmed = Callable()
			if action.is_valid():
				action.call())
		EditorInterface.get_base_control().add_child(_confirm)

	_confirm.dialog_text = "Extract game://%s\n\n%d files, %s unpacked\ninto %s" % [archive.name,
		entries.size(), String.humanize_size(total), _extract_root().path_join(archive.name)]
	_confirm.ok_button_text = "Extract"
	_confirmed = _extract_archive.bind(archive)
	_confirm.reset_size()
	_confirm.popup_centered()


func _extract_archive(archive) -> void:
	var entries: Array = archive.entries()
	var written := 0
	for entry in entries:
		if _write(entry) != "":
			written += 1
	print("[maji_mount] extracted %d of %d files from game://%s into %s" % [written,
		entries.size(), archive.name, _extract_root().path_join(archive.name)])


func _write(entry: Dictionary) -> String:
	var bytes: PackedByteArray = _filesystem.read_entry(entry)
	if bytes.is_empty() and int(entry["size"]) != 0:
		return ""

	var root := _ensure_extract_root()
	var folder := root.path_join(String(entry["archive"]))
	DirAccess.make_dir_recursive_absolute(folder)
	var destination := folder.path_join(String(entry["name"]).validate_filename())

	var file := FileAccess.open(destination, FileAccess.WRITE)
	if file == null:
		push_error("[maji_mount] cannot write " + destination)
		return ""
	file.store_buffer(bytes)
	return destination


func _extract_root() -> String:
	var configured := String(ProjectSettings.get_setting(EXTRACT_DIRECTORY_SETTING,
		DEFAULT_EXTRACT_DIRECTORY)).strip_edges()
	if configured == "":
		configured = DEFAULT_EXTRACT_DIRECTORY
	return ProjectSettings.globalize_path(configured)


## Creates the extract folder. Inside the project it gets a .gdignore, so Godot does not
## import thousands of extracted files.
func _ensure_extract_root() -> String:
	var root := _extract_root()
	DirAccess.make_dir_recursive_absolute(root)
	var project_root := ProjectSettings.globalize_path("res://")
	var marker := root.path_join(".gdignore")
	var inside := root.to_lower().begins_with(project_root.to_lower())
	if inside and bool(ProjectSettings.get_setting(IGNORE_EXTRACTED_SETTING, true)):
		if not FileAccess.file_exists(marker):
			FileAccess.open(marker, FileAccess.WRITE)
	return root


# --- Folder picker ---------------------------------------------------------

func _ensure_picker() -> void:
	if _picker != null and is_instance_valid(_picker):
		_update_picker()
		return

	var dock := EditorInterface.get_file_system_dock()
	if dock == null:
		return

	var host: Node = dock
	for child in dock.get_children():
		if child is VBoxContainer:
			host = child
			break

	_picker = Button.new()
	_picker.alignment = HORIZONTAL_ALIGNMENT_LEFT
	_picker.clip_text = true
	_picker.icon = _find_icon(["Load", "Folder", "File"])
	_picker.pressed.connect(_on_picker_pressed)
	host.add_child(_picker)
	host.move_child(_picker, 0)
	_update_picker()


func _keep_picker_on_top() -> void:
	if _picker == null or not is_instance_valid(_picker):
		_ensure_picker()
		return
	var host := _picker.get_parent()
	if host != null and _picker.get_index() != 0:
		host.move_child(_picker, 0)


func _update_picker() -> void:
	if _picker == null or not is_instance_valid(_picker):
		return

	if _filesystem == null or _filesystem.archives.is_empty():
		_picker.text = "Select game folder…"
		_picker.tooltip_text = ("No Majikoi S folder selected." if _filesystem == null
			else "No .pac archives in " + _filesystem.game_directory) + PICKER_HINT
		return

	var names := PackedStringArray()
	for archive in _filesystem.archives:
		names.append(archive.name)
	_picker.text = "Majikoi S: %d archive(s)" % _filesystem.archives.size()
	_picker.tooltip_text = _filesystem.game_directory + "\n" + ", ".join(names) + PICKER_HINT


func _on_picker_pressed() -> void:
	if _picking == null or not is_instance_valid(_picking):
		_picking = EditorFileDialog.new()
		_picking.title = "Select the Majikoi S folder"
		_picking.file_mode = EditorFileDialog.FILE_MODE_OPEN_DIR
		_picking.access = EditorFileDialog.ACCESS_FILESYSTEM
		_picking.dir_selected.connect(_on_directory_selected)
		EditorInterface.get_base_control().add_child(_picking)

	if _filesystem != null and DirAccess.dir_exists_absolute(_filesystem.game_directory):
		_picking.current_dir = _filesystem.game_directory
	_picking.popup_centered(Vector2i(900, 640))


func _on_directory_selected(path: String) -> void:
	var directory := ProjectSettings.globalize_path(path)
	if not PacFileSystem.has_archives(directory):
		push_warning(("[maji_mount] no .pac files in %s. Pick the folder that holds Script.pac, " +
			"System.pac and so on.") % directory)

	ProjectSettings.set_setting(GAME_DIRECTORY_SETTING, directory)
	var saved := ProjectSettings.save()
	if saved != OK:
		push_warning("[maji_mount] could not save %s (%s); the choice holds for this session only" %
			[GAME_DIRECTORY_SETTING, error_string(saved)])

	print("[maji_mount] mounting " + directory)
	_remount()


# --- Helpers ---------------------------------------------------------------

static func _find_by_class(node: Node, class_name_: String, depth: int) -> Node:
	if node == null or depth > 12:
		return null
	if node.get_class() == class_name_:
		return node
	for child in node.get_children():
		var found := _find_by_class(child, class_name_, depth + 1)
		if found != null:
			return found
	return null


static func _ensure_setting(setting: String, fallback: Variant) -> void:
	if not ProjectSettings.has_setting(setting):
		ProjectSettings.set_setting(setting, fallback)
	ProjectSettings.set_initial_value(setting, fallback)


static func _folder_icon() -> Texture2D:
	return EditorInterface.get_editor_theme().get_icon("Folder", "EditorIcons")


static func _file_icon() -> Texture2D:
	return EditorInterface.get_editor_theme().get_icon("File", "EditorIcons")


static func _icon_for(file_name: String) -> Texture2D:
	var candidates = ICONS_BY_EXTENSION.get(file_name.get_extension().to_lower())
	return null if candidates == null else _find_icon(candidates)


static func _find_icon(candidates: Array) -> Texture2D:
	var theme := EditorInterface.get_editor_theme()
	for icon_name in candidates:
		if theme.has_icon(icon_name, "EditorIcons"):
			return theme.get_icon(icon_name, "EditorIcons")
	return null


static func _describe(archive, entry: Dictionary) -> String:
	var stored := "stored" if int(archive.pack_type) == 0 \
		else "packed to " + String.humanize_size(int(entry["packed"]))
	return "%s\n%s  ·  %s  ·  table index %d" % [archive.qualified_path(entry),
		String.humanize_size(int(entry["size"])), stored, int(entry["index"])]
