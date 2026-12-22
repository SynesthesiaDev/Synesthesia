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
in vec4 v_color;
in vec2 v_size;
in float v_radius;
in vec2 v_localUV;

uniform sampler2D u_texture;
uniform int u_useTexture;

out vec4 FragColor;

void main()
{
    vec2 halfSize = v_size * 0.5;
    vec2 p = v_localUV * v_size - halfSize;
    float r = clamp(v_radius, 0.0, min(halfSize.x, halfSize.y));
    vec2 q = abs(p) - halfSize + r;
    float dist = length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - r;

    float coverage = clamp(0.5 - dist / fwidth(dist), 0.0, 1.0);
    if (coverage <= 0.0) discard;

    vec4 texColor = v_color;
    if (u_useTexture == 1) {
        texColor *= texture(u_texture, v_texCoord);
    }

    if (texColor.a <= 0.05) {
        discard;
    }

    FragColor = vec4(texColor.rgb, coverage);
}