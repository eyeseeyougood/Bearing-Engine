using OpenTK.Mathematics;
using Bearing;

public class Mask : SpriteRenderer
{
    public GameObject? maskingObject;

    public Mask() : base() {}
    public Mask(string embeddedTexture) : base(embeddedTexture) {}
    public Mask(Resource texture) : base(texture) {}

    public override void OnLoad()
    {
        material = new Material()
        {
            shader = new Shader("eng/mask2D.vert", "eng/mask2D.frag"),

            parameters = new List<ShaderParam>()
            {
                new ShaderParam() { name = "mainColour", value = new List<object> {1.0f, 1.0f, 1.0f, 1.0f} },
            },
        };

        base.OnLoad();
    }

    protected override void BeforeRender()
    {
        HandleMasking();

        base.BeforeRender();
    }

    private void HandleMasking()
    {
        if (maskingObject is null)
            return;
        
        SpriteRenderer? maskObjectRender = maskingObject.GetComponent<SpriteRenderer>();
        
        if (maskObjectRender is null)
            return;

        Texture? maskTexture = maskObjectRender.sprite.Peak();

        if (maskTexture is null)
            return;

        maskTexture.Use(Silk.NET.OpenGL.TextureUnit.Texture1);
        material.PassValue("mask", 1);

        material.PassValue("maskPosition", maskingObject.Transform2D().worldPosition);
        material.PassValue("maskScale", maskingObject.Transform2D().worldScale);
    }

    public override void Cleanup() { base.Cleanup(); }
}