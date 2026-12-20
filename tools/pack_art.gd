extends SceneTree

const ROOT := "res://Morpheus/images/"
const REVIEW := "res://../res/ArtReview/"
const SOURCE := "res://../res/Artwork/"
const ANCIENT_CARDS := ["DeepSlumber", "SpectralWhispers"]
const APPROVED := {
	"Cards": ["StripSoul", "Craaash"],
	"Powers": ["SleepPower"],
	"Relics": ["WhiteRag"],
	"Potions": ["AlmondMilk"],
}
var failures := 0

func _initialize():
	if "--ancient" in OS.get_cmdline_user_args():
		for item in ANCIENT_CARDS:
			pack("Cards", item, ProjectSettings.globalize_path(SOURCE + "Cards/" + item + ".png"))
		quit(1 if failures else 0)
		return
	for category in APPROVED:
		if "--cards" in OS.get_cmdline_user_args() and category != "Cards":
			continue
		var input := ProjectSettings.globalize_path(SOURCE + category)
		var count := 0
		for item in APPROVED[category]:
			pack(category, item, ProjectSettings.globalize_path(REVIEW + item + ".png"))
			count += 1
		for file in DirAccess.get_files_at(input):
			if file.get_extension() == "png" and not file.get_basename() in APPROVED[category]:
				pack(category, file.get_basename(), input.path_join(file))
				count += 1
		print(category, " ", count)
	quit(1 if failures else 0)

func pack(category: String, item: String, source: String):
	var art := Image.load_from_file(source)
	if art == null or art.is_empty():
		push_error(source)
		failures += 1
		return
	var folder := ROOT + category.to_lower() + "/"
	if category == "Cards":
		var size := Vector2i(606, 852) if item in ANCIENT_CARDS else Vector2i(1000, 760)
		save_texture(art, folder + item + ".jpg", size.x, size.y)
		return

	if art.detect_alpha() == Image.ALPHA_NONE:
		push_error("图标缺少透明背景 " + source)
		failures += 1
		return
	var large := folder + "large/" + item + ".png"
	if category == "Potions":
		large = "res://images/potions/large/morpheus_potion_" + item.to_snake_case() + ".png"
	save_texture(art, large, 256, 256)
	match category:
		"Powers": save_texture(art, folder + item + ".png", 64, 64)
		"Relics": save_item(art, folder + item, 85)
		"Potions": save_item(art, folder + item, 80)

func save_texture(source: Image, path: String, width: int, height: int) -> Image:
	var result := source.duplicate() as Image
	result.resize(width, height, Image.INTERPOLATE_LANCZOS)
	DirAccess.make_dir_recursive_absolute(ProjectSettings.globalize_path(path.get_base_dir()))
	var error := result.save_jpg(path, 0.96) if path.ends_with(".jpg") else result.save_png(path)
	if error != OK:
		push_error(path)
		failures += 1
	return result

func save_item(image: Image, path: String, size: int):
	var icon := save_texture(image, path + ".png", size, size)
	# 物品栏悬浮描边和本体用同一份透明度轮廓。
	var mask := BitMap.new()
	mask.create_from_image_alpha(icon, 0.45)
	mask.grow_mask(2, Rect2i(0, 0, size, size))
	var outline := Image.create_empty(size, size, false, Image.FORMAT_RGBA8)
	for x in size:
		for y in size:
			if mask.get_bit(x, y):
				outline.set_pixel(x, y, Color("151a2c"))
	if outline.save_png(path + "_outline.png") != OK:
		push_error(path)
		failures += 1
