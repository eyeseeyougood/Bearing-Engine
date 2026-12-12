#version 330 core
out vec4 FragColor;

in vec2 texCoord;
in vec2 maskTexCoord;

uniform vec4 mainColour;

uniform sampler2D texture0;
uniform sampler2D mask;

void main()
{
    vec4 result = mainColour * texture(texture0, texCoord) * texture(mask, maskTexCoord).a;

    if (result.a < 0.001)
        discard;

    FragColor = result;
}