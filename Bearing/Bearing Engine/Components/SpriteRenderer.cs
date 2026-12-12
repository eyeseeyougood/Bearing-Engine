using Silk.NET.OpenGL;
using OpenTK.Mathematics;

namespace Bearing;

public class SpriteRenderer : Renderable
{
    protected static Mesh2D? quad;

    public Sprite sprite = new Sprite();
    public bool renderBackface = false;
    public bool playingAnim { get; private set; } = false;
    public float fps = 5;

    public float zValue { get; set; } = 0.0f;

    public bool visible { get; set; } = true;

    private bool _flipY;
    public bool flipY
    {
        get{
            return _flipY;
        }
        set{
            _flipY = value;
        }
    }

    private bool _flipX;
    public bool flipX
    {
        get{
            return _flipX;
        }
        set{
            _flipX = value;
        }
    }

    protected uint ebo;
    protected uint vao;
    protected uint vbo;

    public SpriteRenderer() : base()
    {
        if (quad == null)
            quad = new Mesh2D(EmbeddedResource.GetModel("eng/Quad.obj"));

        mesh = quad;
        material = new Material()
        {
            shader = new Shader("eng/default2D.vert", "eng/texture.frag"),

            parameters = new List<ShaderParam>()
            {
                new ShaderParam() { name = "mainColour", value = new List<object> {1.0f, 1.0f, 1.0f, 1.0f} },
            },
        };
    }

    public SpriteRenderer(Resource texture)
    {
        if (quad == null)
            quad = new Mesh2D(EmbeddedResource.GetModel("eng/Quad.obj"));

        mesh = quad;
        material = new Material()
        {
            shader = new Shader("eng/default2D.vert", "eng/texture.frag"),

            parameters = new List<ShaderParam>()
            {
                new ShaderParam() { name = "mainColour", value = new List<object> {1.0f, 1.0f, 1.0f, 1.0f} },
            },
        };

        sprite.SetTexture(Texture.LoadFromResource(texture));
    }

    public SpriteRenderer(string embeddedTexture)
    {
        if (quad == null)
            quad = new Mesh2D(EmbeddedResource.GetModel("eng/Quad.obj"));

        mesh = quad;
        material = new Material()
        {
            shader = new Shader("eng/default2D.vert", "eng/texture.frag"),

            parameters = new List<ShaderParam>()
            {
                new ShaderParam() { name = "mainColour", value = new List<object> {1.0f, 1.0f, 1.0f, 1.0f} },
            },
        };

        sprite.SetTexture(embeddedTexture);
    }

    public override void OnLoad()
    {
        GL GL = GLContext.gl;

        if (mesh is null)
            return;

        float[] vertexData = mesh.GetVertexData();

        vao = GL.GenVertexArray();
        GL.BindVertexArray(vao);

        vbo = GL.GenBuffer();
        GL.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);
        GL.BufferData(BufferTargetARB.ArrayBuffer, (nuint)(vertexData.Length * sizeof(float)), new ReadOnlySpan<float>(vertexData), BufferUsageARB.StaticDraw);

        ebo = GL.GenBuffer();
        GL.BindBuffer(BufferTargetARB.ElementArrayBuffer, ebo);
        GL.BufferData(BufferTargetARB.ElementArrayBuffer, (nuint)(mesh.indices.Length * sizeof(uint)), new ReadOnlySpan<uint>(mesh.indices), BufferUsageARB.StaticDraw);

        base.OnLoad();

        AnimLoop();
    }

    protected virtual void AnimLoop()
    {
        if (playingAnim)
        {
            if ((int)Game.instance.GetFPS() != 0)
            {
                int cycleCount = (int)fps / (int)Game.instance.GetFPS();
                if (cycleCount <= 0) cycleCount = 1;

                for (int i = 0; i < cycleCount; i++)
                    sprite.Cycle();
            }
        }

        Delay(AnimLoop, 1.0f / fps);
    }

    public virtual void Play()
    {
        playingAnim = true;
    }

    public virtual void Stop()
    {
        playingAnim = false;
    }

    public override void OnTick(float dt) { base.OnTick(dt); }
 
    public override unsafe void Render()
    {
        if (!visible)
            return;

        GL GL = GLContext.gl;

        material.Use();

        GL.BindVertexArray(vao);
        GL.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);
        GL.BindBuffer(BufferTargetARB.ElementArrayBuffer, ebo);

        Transform2D transform = ((Transform2D)gameObject.transform);
        material.PassValue("zValue", zValue);
        material.PassValue("position", transform.worldPosition);
        material.PassValue("rot", transform.worldRotation * -MathHelper.DegToRad);
        material.PassValue("scale", transform.worldScale * new Vector2(flipX?-1:1,flipY?-1:1));
        material.PassValue("view", Game.instance.camera.GetViewMatrix());
        material.PassValue("projection", Game.instance.camera.GetProjectionMatrix());

        material.LoadParameters();

        LightManager.AddLightingInfo(material);

        Texture? t = sprite.Peak();

        if (t != null)
            t.Use(TextureUnit.Texture0);

        if (renderBackface)
            GL.Disable(GLEnum.CullFace);
        else
            GL.Enable(GLEnum.CullFace);

        if (flipY || flipX)
        {
            GL.Disable(GLEnum.CullFace);
        }
        
        BeforeRender();

        material.Use();

        if (mesh is not null)
            GL.DrawElements(PrimitiveType.Triangles, (uint)mesh.indices.Length, DrawElementsType.UnsignedInt, (void*)0);

        AfterRender();
    }

    protected virtual void BeforeRender() { }

    protected virtual void AfterRender() { }

    public override void Cleanup()
    {
        GL GL = GLContext.gl;
        
        GL.DeleteBuffer(ebo);
        GL.DeleteBuffer(vbo);
        GL.DeleteVertexArray(vao);

        if (sprite != null)
            sprite.Cleanup();

        material.Cleanup();

        base.Cleanup();
    }
}