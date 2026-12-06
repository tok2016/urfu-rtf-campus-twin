using UnityEngine;

/// <summary>
/// Данные о трансформации объекта: его глобальных и локальных позиции, вращения и размера.
/// </summary>
public struct TransformValue
{
    public TransformValue(Transform transform)
    {
        position = transform.position;
        localPosition = transform.localPosition;
        rotation = transform.rotation;
        localRotation = transform.localRotation;
        localScale = transform.localScale;
    }

    public TransformValue(Vector3 position, Vector3 localPosition, Quaternion rotation, Quaternion localRotation, Vector3 localScale)
    {
        this.position = position;
        this.localPosition = localPosition;
        this.rotation = rotation;
        this.localRotation = localRotation;
        this.localScale = localScale;
    }

    public Vector3 position, localPosition;
    public Quaternion rotation, localRotation;
    public Vector3 localScale;
}
