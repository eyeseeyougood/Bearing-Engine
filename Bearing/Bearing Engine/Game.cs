using Silk.NET.Input;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;
using Bearing.Multiplayer;
using OpenTK.Mathematics;

namespace Bearing;

public class Game
{
    public static Game instance = null;

    public GameObject root;

    private List<Renderable> renderables = new List<Renderable>();
    // this code is currently undergoing a refactor, and so doesn't make loads of sense
    // to sum this up, it is going to be split into opaque and transparent objects
    // with the transparent list being sorted, and the opaque one being unsorted
    // for the time being, the renderables list is unused and so transparent objects do not render

    public int renderPasses = 3;

    public event Action rootLoaded = () => {};
    public event Action gameTick = () => {};
    ///<summary>Runs at the start of each render pass</summary>
    public event Action beforeRender = () => {};
    public event Action afterRender = () => {};
    public event Action onTitleChangeableChanged = () => {};

    public bool titleChangeable { get; private set; } = false;

    public bool allowFullscreen = true;

    public Vector2 ClientSize;

    public Camera camera;

    public void AddRenderable(Renderable renderable)
    {
        if (!renderables.Contains(renderable))
        // TODO: Handle transparent renderables
            renderables.Add(renderable);
    }

    public void RemoveRenderable(Renderable renderable)
    {
        if (renderables.Contains(renderable))
            renderables.Remove(renderable);
    }

    private int currentRenderableID = -1;
    public int GetUniqueRenderableID()
    {
        currentRenderableID++;
        return currentRenderableID;
    }

    private int currentGameObjectID = -1;
    public int GetUniqueGameObjectID()
    {
        currentGameObjectID++;
        return currentGameObjectID;
    }

    public List<Renderable> GetRenderables()
    {
        return renderables;
    }

    public Game()
    {
        instance = this;

        LoadSettings();

        ClientSize = Program.GetClientSize();

        camera = new Camera(new Vector3(0,2,4f), ClientSize.X / ClientSize.Y);

        // init stuff 
        Time.Init();

        Gizmos.Init();

        AudioManager.Init();

        MultiplayerManager.Init();
        PhysicsManager.Init();

        PhysicsManager.tps = 60;

        Physics2D.Physics2DManager.Init();

        GameObject go = SceneLoader.Load(EmbeddedResource.FromPath(@"./Resources/Scene/main.bst"));
        root = go;
        go.Load();

        rootLoaded.Invoke();

        UIManager.Init();
    }

    private void LoadSettings()
    {
        if (SceneSettingsManager.SettingsExist("General"))
        {
            Dictionary<string, string>? settings = SceneSettingsManager.GetSettings("General");

            if (settings is not null)
            {
                if (settings.ContainsKey("windowTitle"))
                    allowFullscreen = settings["allowFullscreen"] == "True";
            }
        }
    }

    public void OnTextInput(IKeyboard keyboard, char c)
    {
        Input.UpdateKeyPress(char.ConvertToUtf32(c.ToString(),0));
    }

    public void SetClearColour(BearingColour colour)
    {
        float r,g,b,a;
        colour.GetZeroTo255A().Deconstruct(out r, out g, out b, out a);
        GLContext.gl.ClearColor(System.Drawing.Color.FromArgb((int)a,(int)r,(int)g,(int)b));
    }

    public void Cleanup()
    {
        root.Cleanup();
        AudioManager.Cleanup();
        MultiplayerManager.Cleanup();
    }

    public void OnTick(double dt)
    {
        MultiplayerManager.Tick((float)dt);

        SceneLoader.Tick();
        gameTick.Invoke();
        root.Tick((float)dt);

        HandleFullscreen();

        Input.Tick((float)dt);
    }

    private void HandleFullscreen()
    {
        if (Input.GetKeyDown(Key.F11) && Program.window is not null && allowFullscreen)
        {
            Program.window.WindowState = Program.window.WindowState == WindowState.Fullscreen ? WindowState.Normal
                                                                                              : WindowState.Fullscreen;
        }
    }

    public void OnRender(double dt)
    {
        GL GL = GLContext.gl;

        beforeRender.Invoke();

        GL.Enable(EnableCap.CullFace);
        GL.Enable(EnableCap.DepthTest);
        GL.Enable(EnableCap.Blend);
        GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

        GL.DepthFunc(DepthFunction.Lequal);

        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

        for (int rp = 0; rp < renderPasses; rp++)
        {
            // TODO: OPTIMISATION
            // this could somehow be optimised to only go over the renderables which haven't already been gone over
            // unless I decide that I want renderables to be able to be drawn in multiple passes ¯\_(ツ)_/¯
            foreach (Renderable renderable in renderables)
            {
                if (renderable.renderPass == rp)
                    renderable.Render();
            }
        }

        Gizmos.Render();
        
        afterRender.Invoke();

        GL.Disable(EnableCap.DepthTest);
        UIManager.RenderUI();
    }

    public void OnResize(Vector2 newSize)
    {
        if (camera.fitAspectToScreen)
            camera.AspectRatio = newSize.X / newSize.Y;

        ClientSize = newSize;

        GLContext.gl.Viewport(new System.Drawing.Size((int)newSize.X, (int)newSize.Y));
    }

    public void SetTitleChangeable(bool newState)
    {
        titleChangeable = newState;
        onTitleChangeableChanged.Invoke();
    }

    public void CloseGame()
    {
        Program.Close();
    }

    public void SetTitle(string title)
    {
        Program.Retitle(title);
    }

    public void SetClipboard(string text)
    {
        Program.SetClipboard(text);
    }

    public string? GetClipboard()
    {
        return Program.GetClipboard();
    }

    public double GetFPS()
    {
        return Program.GetFPS();
    }
}