using UnityEngine;

/// <summary>
/// Поведение для объектов, которыми можно физически управлять.
/// </summary>
public interface IHandleable
{
    /// <value>Объект, который нужно трансформировать.</value>
    public ITransformable ObjectToTransform { get; }

    /// <value>Transform объекта.</value>
    public Transform ObjectTransform { get; }

    /// <summary>
    /// Меняет позицию, вращение и масштаб объекта на переданные значения.
    /// </summary>
    /// <param name="transformValue">Новые позиция, вращение и масштаб.</param>
    public void SetTransformValue(TransformValue transformValue);

    /// <summary>
    /// Создаёт команду трансформации для буфера.
    /// </summary>
    /// <returns>Команда трансформации для буфера.</returns>
    public TransformCommand FormTransformCommand();
}
