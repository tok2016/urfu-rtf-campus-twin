using System;
using UnityEngine;

public class TrackingTransform
{
    private Transform _transform;

    public event Action<Vector3> Moved;
    public event Action<Quaternion> Rotated;
    public event Action<float> Scaled;

    public TrackingTransform(Transform transform)
    {
        _transform = transform;
    }

    public Vector3 Position
    {
        get
        {
            return _transform.position;
        }
        set
        {
            _transform.position = value;
            Moved?.Invoke(value);
        }
    }

    public Quaternion Rotation
    {
        get
        {
            return _transform.rotation;
        }
        set
        {
            _transform.rotation = value;
            Rotated?.Invoke(value);
        }
    }

    public float Scale
    {
        get
        {
            var scaleMult = Mathf.Max(_transform.localScale.x, _transform.localScale.y, _transform.localScale.z);
            if (scaleMult == 1)
                scaleMult = Mathf.Min(_transform.localScale.x, _transform.localScale.y, _transform.localScale.z);

            return scaleMult;
        }
        set
        {
            _transform.localScale = Vector3.one * value;
            Scaled?.Invoke(value);
        }
    }
}
