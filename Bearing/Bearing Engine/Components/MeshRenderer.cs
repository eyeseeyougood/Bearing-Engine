using System.Text;
using Silk.NET.OpenGL;

namespace Bearing;

public class MeshRenderer : Renderable, IBSTSerialisable
{
    protected bool setup3DMatrices = true;

    public bool drawOnTop { get; set; } = false;
    public bool renderBackFaces { get; set; } = false;

    [DontSerialise, HideFromInspector]
    public Texture? texture0 { get; set; }
    [DontSerialise, HideFromInspector]
    public Texture? texture1 { get; set; }
    [DontSerialise, HideFromInspector]
    public Texture? texture2 { get; set; }

    private Resource? _texture0Resource;
    [ExpectResource(".png",".jpg",".jpeg")] // others work too, these are just the ones I have tested
    public Resource? texture0Resource
    {
        get{
            return _texture0Resource;
        }
        set{
            _texture0Resource = value;
            
            if (value is null)
                return;

            if (texture0 is not null)
                texture0.Dispose();

            texture0 = Texture.LoadFromResource(value);
        }
    }

    [DontSerialise, ExpectResource(".obj")]
    public Resource? meshResource {
        get{
            return mesh?.resource;
        }
        set{
            if (value is null)
                return;

            SetMesh(new Mesh3D(value));
        }
    }

    protected uint ebo;
    protected uint vao;
    protected uint vbo;

    public MeshRenderer(string embeddedMesh)
    {
        mesh = new Mesh3D(EmbeddedResource.GetModel(embeddedMesh));
    }

    public MeshRenderer(Resource mesh)
    {
        this.mesh = new Mesh3D(mesh);
    }

    public MeshRenderer(Mesh3D mesh)
    {
        this.mesh = mesh;
    }

    public MeshRenderer()
    {
        mesh = new Mesh3D(EmbeddedResource.GetModel("eng/Cube.obj"));
    }

    public override void OnLoad()
    {
        if (mesh is null)
            return;

        GL GL = GLContext.gl;

        float[] vertexData = mesh.GetVertexData();

        vao = GL.GenVertexArray();
        GL.BindVertexArray(vao);

        vbo = GL.GenBuffer();
        GL.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);
        GL.BufferData(BufferTargetARB.ArrayBuffer, (nuint)(vertexData.Length * sizeof(float)), new ReadOnlySpan<float>(vertexData), BufferUsageARB.StaticDraw);

        ebo = GL.GenBuffer();
        GL.BindBuffer(BufferTargetARB.ElementArrayBuffer, ebo);
        GL.BufferData(BufferTargetARB.ElementArrayBuffer, (nuint)(mesh.indices.Length * sizeof(uint)), new ReadOnlySpan<uint>(mesh.indices), BufferUsageARB.StaticDraw);

        material.Use();

        base.OnLoad();
    }

    public void Serialise(StringBuilder sb, object value)
    {
        MeshRenderer mr = (MeshRenderer)value;

        sb.Append("(MeshRenderer:");
        if (mr.GetMesh() is null)
            Logger.Log("Warning: Attempt to serialise MeshRenderer with null mesh! This might not be what you want.");
        else if (mr.GetMesh().resource is null)
            Logger.Log("Warning: Attempt to serialise MeshRenderer with null resource for mesh! This might not be what you want.");
        SceneLoader.SerialiseValue(sb, mr.GetMesh().resource);
        sb.Append("){");
        SceneLoader.SerialiseProperties(sb, mr);
        sb.Append("}");
    }

    public override void OnTick(float dt)
    {
        base.OnTick(dt);
    }

    public override unsafe void Render()
    {
        GL GL = GLContext.gl;

        if (drawOnTop)
            GL.Disable(GLEnum.DepthTest);
        else
            GL.Enable(GLEnum.DepthTest);

        if (renderBackFaces)
            GL.Disable(GLEnum.CullFace);
        else
            GL.Enable(GLEnum.CullFace);

        material.Use();

        GL.BindVertexArray(vao);
        GL.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);
        GL.BindBuffer(BufferTargetARB.ElementArrayBuffer, ebo);

        if (setup3DMatrices)
        {
            material.PassValue("model", ((Transform3D)gameObject.transform).GetModelMatrix());
            material.PassValue("view", Game.instance.camera.GetViewMatrix());
            material.PassValue("projection", Game.instance.camera.GetProjectionMatrix());
        }

        material.LoadParameters();

        LightManager.AddLightingInfo(material);

        if (texture0 != null)
            texture0.Use(TextureUnit.Texture0);

        if (texture1 != null)
            texture1.Use(TextureUnit.Texture1);

        if (texture2 != null)
            texture2.Use(TextureUnit.Texture2);

        // TODO: FIX, these lines must be added somehow into here for the other textures to work
        //material.PassValue("texture0", 0);
        //material.PassValue("texture1", 1);
        //material.PassValue("texture2", 2);

        BeforeRender();

        material.Use();

        GL.DrawElements(PrimitiveType.Triangles, (uint)mesh.indices.Length, DrawElementsType.UnsignedInt, (void*)0);

        AfterRender();
    }

    protected virtual void BeforeRender() { }

    protected virtual void AfterRender() { }

    protected void SetMesh(Mesh nMesh)
    {
        mesh = nMesh;

        GL GL = GLContext.gl;

        GL.DeleteBuffer(ebo);
        GL.DeleteBuffer(vbo);
        GL.DeleteVertexArray(vao);

        Game.instance.RemoveRenderable(this); // remove to prevent duplicates

        OnLoad();
    }

    public override void Cleanup()
    {
        GL GL = GLContext.gl;

        GL.DeleteBuffer(ebo);
        GL.DeleteBuffer(vbo);
        GL.DeleteVertexArray(vao);

        if (texture0 != null)
            texture0.Dispose();
        
        if (texture1 != null)
            texture1.Dispose();

        if (texture2 != null)
            texture2.Dispose();

        material.Cleanup();

        base.Cleanup();
    }
}