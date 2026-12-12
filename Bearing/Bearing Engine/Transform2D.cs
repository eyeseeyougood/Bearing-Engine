using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenTK.Mathematics;

namespace Bearing;

public class Transform2D : Transform
{
    private Vector2 _position = Vector2.Zero;
    private float _rotation = 0;
    private Vector2 _scale = Vector2.One;

    public Vector2 position
    {
        get { return _position; }
        set
        {
            _position = value;
            InvokePositionChanged();
            InvokeTransformChanged();
        }
    }
    
    public float rotation
    {
        get { return _rotation * MathHelper.RadToDeg; }
        set
        {
            _rotation = MathHelper.DegToRad * value;
            InvokeRotationChanged();
            InvokeTransformChanged();
        }
    }

    public Vector2 scale
    {
        get { return _scale; }
        set
        {
            _scale = value;
            InvokeScaleChanged();
            InvokeTransformChanged();
        }
    }

    public Vector2 worldPosition
    {
        get {
            if (parent is not null)
            {
                Transform2D p = (Transform2D)parent;
                return p.worldPosition + _position * p.worldScale;
            }

            return _position;
        }
    }

    public float worldRotation
    {
        get {
            if (parent is not null)
            {
                Transform2D p = (Transform2D)parent;
                return (p.worldRotation + _rotation) * MathHelper.RadToDeg;
            }

            return _rotation * MathHelper.RadToDeg;
        }
    }

    public Vector2 worldScale
    {
        get {
            if (parent is not null)
            {
                Transform2D p = (Transform2D)parent;
                return p.worldScale * _scale;
            }

            return _scale;
        }
    }

    public Vector2 GetRight()
    {
        Vector2 result = new Vector2(
            MathF.Cos(worldRotation),
            MathF.Sin(worldRotation)
            );

        return result.Normalized();
    }

    public Vector2 GetUp()
    {
        Vector2 result = new Vector2(
            MathF.Cos(worldRotation+90),
            MathF.Sin(worldRotation+90)
            );

        return result.Normalized();
    }
}