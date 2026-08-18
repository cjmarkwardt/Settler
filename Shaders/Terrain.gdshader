shader_type spatial;

uniform sampler2D grass_texture : source_color, repeat_enable, filter_linear_mipmap_anisotropic;
uniform sampler2D dirt_texture : source_color, repeat_enable, filter_linear_mipmap_anisotropic;
uniform sampler2D blend_map : hint_default_black, repeat_disable, filter_linear;
uniform float texture_tile_size = 3.0;
uniform float blend_map_world_size = 320.0;

varying vec3 world_position;
varying vec3 world_normal;

void vertex() {
	world_position = VERTEX;
	world_normal = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
}

float hash(vec2 p) {
	return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

// Smooth value noise, used to vary the ground texture sampling so it doesn't look uniformly
// repetitive across the terrain.
float value_noise(vec2 p) {
	vec2 i = floor(p);
	vec2 f = fract(p);
	f = f * f * (3.0 - 2.0 * f);

	float a = hash(i);
	float b = hash(i + vec2(1.0, 0.0));
	float c = hash(i + vec2(0.0, 1.0));
	float d = hash(i + vec2(1.0, 1.0));

	return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

// Blends two differently scaled and offset samples of the same tiling texture at the given UV,
// driven by smooth low-frequency noise, so the repeating pattern reads as varied rather than
// uniform.
//
// This deliberately avoids rotating either sample: rotating a copy of a texture with strong
// directional detail (like grass blade strokes) and blending it against the unrotated copy
// produces a moire interference pattern that reads as streaking, independent of mip selection.
vec3 sample_varied(sampler2D tex, vec2 uv, vec2 noise_uv) {
	float variance = value_noise(noise_uv / 5.0);
	vec2 offset = vec2(variance * 13.7, variance * 27.1);
	const float variant_scale = 1.3;

	vec3 color_a = texture(tex, uv).rgb;
	vec3 color_b = texture(tex, (uv * variant_scale) + offset).rgb;

	return mix(color_a, color_b, smoothstep(0.3, 0.7, variance));
}

// Samples a tiling texture with triplanar projection: separate reads along each world axis pair
// (top-down XZ, and the two side-on planes YZ/XY), blended by how much the surface normal faces
// each direction. A single top-down XZ projection stretches badly on steep slopes, since equal
// steps in XZ cover far more actual surface distance once the ground is closer to vertical; each
// triplanar plane instead stays well-behaved for the surface orientations it's weighted toward.
vec3 sample_ground(sampler2D tex, vec3 world_pos, vec3 blend_weights) {
	vec3 color_xz = sample_varied(tex, world_pos.xz / texture_tile_size, world_pos.xz / texture_tile_size);
	vec3 color_yz = sample_varied(tex, world_pos.zy / texture_tile_size, world_pos.xz / texture_tile_size);
	vec3 color_xy = sample_varied(tex, world_pos.xy / texture_tile_size, world_pos.xz / texture_tile_size);

	return (color_xz * blend_weights.y) + (color_yz * blend_weights.x) + (color_xy * blend_weights.z);
}

void fragment() {
	vec3 blend_weights = pow(abs(world_normal), vec3(4.0));
	blend_weights /= max(blend_weights.x + blend_weights.y + blend_weights.z, 0.0001);

	vec3 grass_color = sample_ground(grass_texture, world_position, blend_weights);
	vec3 dirt_color = sample_ground(dirt_texture, world_position, blend_weights);
	float blend = texture(blend_map, (world_position.xz / blend_map_world_size) + 0.5).r;

	ALBEDO = mix(grass_color, dirt_color, blend);
	ROUGHNESS = 0.9;
}
