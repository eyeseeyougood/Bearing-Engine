using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Bearing;

public class GameObject : IMetadata
{
    public string name { get; set; } = "";
    public string tag { get; set; } = "";

    [HideFromInspector]
    [DontSerialise]
    public int id { get; private set; }

    public object[] metadata { get; set; } = new object[0];

    [HideFromInspector]
    public Transform transform { get; set; }

    [HideFromInspector]
    public List<GameObject> immediateChildren { get; set; }

    [HideFromInspector]
    public List<Component> components { get; set; }

    private GameObject? _parent = null;

    public GameObject()
    {
        transform ??= new Transform3D();

        immediateChildren ??= new List<GameObject>();
        components ??= new List<Component>();
    }

    public GameObject(bool use3DTransform = true)
    {
        if (use3DTransform)
            transform ??= new Transform3D();
        else
            transform ??= new Transform2D();

        immediateChildren ??= new List<GameObject>();
        components ??= new List<Component>();
    }

    ~GameObject()
    {
        Cleanup();
    }

    public Transform2D Transform2D()
    {
        return (Transform2D)transform;
    }

    public Transform3D Transform3D()
    {
        return (Transform3D)transform;
    }

    public override string ToString()
    {
        return base.ToString() + " '" + name + "'";
    }

    public static GameObject? Find(int id)
    {
        GameObject? result = null;

        result = Game.instance.root.GetChildFromID(id);

        return result;
    }

    public static GameObject? Find(string name)
    {
        GameObject? result = null;

        result = Game.instance.root.GetChildFromName(name);

        return result;
    }

    public static GameObject? Find(int id, GameObject? searchFrom = null)
    {
        GameObject? result = null;

        if (searchFrom is null)
            result = Game.instance.root.GetChildFromID(id);
        else
            result = searchFrom.GetChildFromID(id);

        return result;
    }

    public static GameObject? Find(string name, GameObject? searchFrom = null)
    {
        GameObject? result = null;

        if (searchFrom is null)
            result = Game.instance.root.GetChildFromName(name);
        else
            result = searchFrom.GetChildFromName(name);

        return result;
    }

    /// <summary>
    /// This function gets tries to traverse recursively to find a child that has the given ID
    /// </summary>
    /// <param name="id">Requested ID</param>
    /// <returns>The object with matching id to the given ID. Null if not found.</returns>
    public GameObject? GetChildFromID(int uid)
    {
        GameObject? result = null;

        foreach (GameObject i in immediateChildren)
        {
            if (i.id == uid)
            {
                return i;
            }

            i.GetChildFromID(uid);
        }

        return result;
    }

    public GameObject? GetChildFromName(string name)
    {
        GameObject? result = null;

        foreach (GameObject i in immediateChildren)
        {
            if (i.name == name)
            {
                return i;
            }

            GameObject? obj = i.GetChildFromName(name);
            if (obj is not null && obj.name == name)
            {
                return i;
            }
        }

        return result;
    }

    ///<summary>
    ///This gets all of the immediate children of this object AND all of the sub children recursively
    ///</summary>
    public GameObject[] GetAllChildren()
    {
        List<GameObject> result = new List<GameObject>();

        result.AddRange(immediateChildren);

        foreach (GameObject child in immediateChildren)
        {
            result.AddRange(child.GetAllChildren());
        }

        return result.ToArray();
    }

    private int currentCompID = -1;
    private int GetUniqueCompID()
    {
        currentCompID++;
        return currentCompID;
    }

    [DontSerialise]
    public GameObject? parent
    {
        get { return _parent; }
        set {
            if (_parent != null)
                _parent.immediateChildren.Remove(this);
            _parent = value;
            if (value == null) { return; }
            _parent?.immediateChildren.Add(this);
            transform.parent = value.transform;
            OnParentChanged();
        }
    }

    public void Tick(float dt)
    {
        foreach (Component c in components.ToList())
        {
            c.OnTick(dt);
        }
        foreach (GameObject child in immediateChildren.ToList())
        {
            child.Tick(dt);
        }
    }

    public virtual void Load()
    {
        id = Game.instance.GetUniqueGameObjectID();

        transform.onTransformChanged += OnTransformChanged;

        foreach (GameObject child in immediateChildren.ToList())
        {
            child._parent = this;
            child.transform.parent = transform;
            child.OnParentChanged();
            child.Load();
        }
        foreach (Component c in components.ToList())
        {
            c.gameObject = this;
            if (c.id == -1)
                c.id = GetUniqueCompID();
            c.OnLoad();
        }
    }

    public T? GetComponent<T>() where T : Component
    {
        T? result = null;

        foreach (Component comp in components)
        {
            if (comp is T tC)
            {
                result = tC;
                break;
            }
        }

        return result;
    }

    public Component? GetComponent(Type type)
    {
        Component? result = null;

        foreach (Component comp in components)
        {
            if (comp.GetType() == type)
            {
                result = comp;
                break;
            }
        }

        return result;
    }

    public Component? GetComponent(int id)
    {
        Component? result = null;

        foreach (Component comp in components)
        {
            if (comp.id == id)
            {
                result = comp;
                break;
            }
        }

        return result;
    }

    public void AddComponent(Component component, bool load = true)
    {
        components.Add(component);
        component.id = GetUniqueCompID();

        if (!load)
            return;

        component.gameObject = this;
        component.OnLoad();
    }

    public void RemoveComponent(Component component, bool cleanup = true)
    {
        if (cleanup)
            component.Cleanup();

        components.Remove(component);
    }

    public bool HasComponent(Type type)
    {
        bool result = false;

        foreach (Component comp in components)
        {
            if (comp.GetType() == type)
            {
                result = true;
                break;
            }
        }

        return result;
    }

    public virtual void Cleanup()
    {
        transform.onTransformChanged -= OnTransformChanged;
        transform.Cleanup();
        foreach (Component c in components.ToList())
        {
            RemoveComponent(c);
        }
        foreach (GameObject child in immediateChildren.ToList())
        {
            child.Cleanup();
        }
        parent = null;
    }

    protected virtual void OnParentChanged() { }

    protected virtual void OnTransformChanged() { }
}