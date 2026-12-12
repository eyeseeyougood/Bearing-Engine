#version 330 core
out vec4 FragColor;

in vec2 texCoord;

void main()
{
    vec4 result = vec4(texCoord, 0, 1);

    FragColor = result;
}