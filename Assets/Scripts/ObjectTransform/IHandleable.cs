using UnityEngine;

/// <summary>
/// Поведение для объектов, которыми можно физически управлять.
/// </summary>
public interface IHandleable
{
    /// <value>Объект, который нужно трансформировать.</value>
    public ITransformable2 ObjectToTransform { get; }

    /// <summary>
    /// Масштабирует объект в заданное значение.
    /// </summary>
    /// <param name="targetScale">Целевой размер объекта.</param>
    public void ScaleTo(Vector3 targetScale);
}
