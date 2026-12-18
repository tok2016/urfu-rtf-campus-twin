using System;
using UnityEngine;

/// <summary>
/// Поведение для объектов, которыми можно физически управлять.
/// </summary>
public interface ITransformable
{
    public event Action<Vector3> Moving;
    public event Action<Quaternion> Rotating;
    public event Action<float> Scaling;

    public SceneObject Object { get; }

    /// <value>Позиция объекта.</value>
    public Vector3 Position { get; }

    /// <value>Ориентация объекта.</value>
    public Quaternion Rotation { get; }

    /// <value>Размер объекта.</value>
    public float Scale {  get; }

    public void OnHandleStop();

    public void Enable();
    public void Disable();

    /// <summary>
    /// Перемещает объект на переданную позицию.
    /// </summary>
    /// <param name="targetPosition">Позиция, на которую нужно переместить объект.</param>
    public void MoveTo(Vector3 targetPosition);

    /// <summary>
    /// Поворачивает объект к переданному углу.
    /// </summary>
    /// <param name="eulerAngles">Угол, к которому нужно повернуть объект.</param>
    public void RotateTo(Vector3 eulerAngles);

    /// <summary>
    /// Масштабирует объект в переданное число раз.
    /// </summary>
    /// <param name="mult">Во солько раз нужно увеличить объект.</param>
    public void ScaleTo(float mult);

    /// <summary>
    /// Масштабирует объект в заданное значение.
    /// </summary>
    /// <param name="targetScale">Целевой размер объекта.</param>
    public void ScaleTo(Vector3 targetScale);

    /// <summary>
    /// Меняет позицию, вращение и масштаб объекта на переданные значения.
    /// </summary>
    /// <param name="transformValue">Новые позиция, вращение и масштаб.</param>
    public void SetTransformValue(TransformValue transformValue);

    /// <summary>
    /// Создаёт команду трансформации для буфера.
    /// </summary>
    /// <returns>Команда трансформации для буфера.</returns>
    public Command FormTransformCommand();
}
