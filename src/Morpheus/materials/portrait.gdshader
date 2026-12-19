shader_type canvas_item;

varying vec4 tint;

void vertex() {
	tint = COLOR;
}

void fragment() {
	// 以屏幕像素在原图上覆盖的区域为准，缩小和旋转手牌时平滑细线。
	vec2 dx = dFdx(UV);
	vec2 dy = dFdy(UV);
	if (max(length(dx / TEXTURE_PIXEL_SIZE), length(dy / TEXTURE_PIXEL_SIZE)) > 1.5) {
		vec4 total = vec4(0.0);
		for (int y = -1; y <= 1; y++) {
			for (int x = -1; x <= 1; x++) {
				total += texture(TEXTURE, UV + (float(x) * dx + float(y) * dy) / 3.0);
			}
		}
		COLOR = tint * total / 9.0;
	}
}
