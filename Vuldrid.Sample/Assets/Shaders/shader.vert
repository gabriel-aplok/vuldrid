#version 450

layout(location = 0) in vec3 Position;
layout(location = 1) in vec4 Color;

layout(location = 0) out vec4 fsin_Color;

void main() {
    fsin_Color = Color;

    vec3 pos = Position;

    // fake camera offset
    pos.z += 2.5;

    // simple perspective
    float perspective = 1.0 / pos.z;

    gl_Position = vec4(pos.x * perspective, pos.y * perspective, pos.z * 0.1, 1.0);
}