#version 330 core
in vec2 aPosition;
in vec2 aTexCoord;

uniform float zValue;
uniform vec2 position;
uniform float rot;
uniform vec2 scale;
uniform mat4 view;
uniform mat4 projection;

uniform vec2 maskPosition;
uniform vec2 maskScale;

out vec2 pos;
out vec2 texCoord;
out vec2 maskTexCoord;

void main()
{
    vec2 newPos = aPosition;
    
    mat2 rotMat = mat2(
        cos(rot), -sin(rot),
        sin(rot), cos(rot)
    );

    newPos = newPos * scale;
    newPos = newPos * rotMat;
    newPos = newPos + position;

    pos = newPos;

    vec3 final = vec3(newPos, zValue);

    gl_Position = vec4(final, 1.0) * view * projection;



    vec2 diffPos = position - maskPosition;

    texCoord = aTexCoord;
    maskTexCoord = aTexCoord;

    maskTexCoord = maskTexCoord + diffPos * (maskScale / scale);
    maskTexCoord *= scale;
    maskTexCoord += (vec2(1.0) - scale) / 2.0;
}