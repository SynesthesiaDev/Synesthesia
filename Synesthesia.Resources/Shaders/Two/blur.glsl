#pragma kind Two

#pragma vertex
#version 330 core

layout (location = 0) in vec2 a_position;
layout (location = 1) in vec2 a_texCoord;
layout (location = 2) in vec2 a_size;
layout (location = 3) in vec4 a_color;
layout (location = 4) in float a_alpha;
layout (location = 5) in float a_radius;
layout (location = 6) in vec2 a_localUV;
layout (location = 7) in float a_mode;
layout (location = 8) in float a_borderThickness;
layout (location = 9) in float a_borderHasSingleColor;
layout (location = 10) in mat4 a_borderColor;

uniform mat4 u_transform;

out vec2 v_texCoord;
out vec4 v_color;
out vec2 v_size;
out float v_radius;
out vec2 v_localUV;
out float v_mode;
out float v_borderThickness;
out float v_borderHasSingleColor;
out mat4 v_borderColor;
out float v_alpha;

void main() {
    v_texCoord = a_texCoord;
    v_color = a_color;
    v_size = a_size;
    v_radius = a_radius;
    v_localUV = a_localUV;
    v_mode = a_mode;
    v_borderThickness = a_borderThickness;
    v_borderColor = a_borderColor;
    v_borderHasSingleColor = a_borderHasSingleColor;
    v_alpha = a_alpha;

    gl_Position = u_transform * vec4(a_position, 0.0, 1.0);
}

//-----------------------------------------------------------------------------------

#pragma fragment
#version 330 core

in vec2 v_texCoord;
in float v_alpha;

uniform sampler2D u_texture;
uniform int u_steps;
uniform int u_pass;
uniform float u_strength;

out vec4 FragColor;

float blurWeight(float x) {
    return exp(-0.5 * (x * x) / (0.3 * 0.3));
}

// https://www.youtube.com/watch?v=Gw_ZNHMGiBI
vec4 blur(vec2 direction) {
    vec4 total = vec4(0.0);
    float totalWeight = 0.0;
    vec2 texelSize = 1.0 / vec2(textureSize(u_texture, 0));
    for (int step = -u_steps; step <= u_steps; ++step) {
        float normalizedStep = float(step) / float(u_steps);
        vec2 texCoord = v_texCoord + direction * normalizedStep * u_strength * texelSize;
        float weight = blurWeight(normalizedStep);
        totalWeight += weight;
        total += weight * texture(u_texture, texCoord);
    }
    return total / totalWeight;
}

void main() {
    vec2 direction = u_pass == 1 ? vec2(0.0, 1.0) : vec2(1.0, 0.0);
    FragColor = blur(direction) * v_alpha;
}