using System;
using UnityEngine;

/// <summary>
/// Поведение для объектов, которыми можно физически управлять.
/// </summary>
public interface ITransformable : ISceneComponent
{
    public event Action<Vector3> Moving;
    public event Action<Quaternion> Rotating;
    public event Action<float> Scaling;

    /// <value>Стабильность положения объекта.</value>
    public bool IsStable { get; }

    /// <value>Позиция объекта.</value>
    public Vector3 Position { get; }

    /// <value>Ориентация объекта.</value>
    public Quaternion Rotation { get; }

    /// <value>Размер объекта.</value>
    public float Scale {  get; }

    /// <summary>
    /// Останавливает трансформацию объекта.
    /// </summary>
    public void Stop();

    /// <summary>
    /// Перетаскивает объект относительно переданной позиции мыши на экране.
    /// </summary>
    /// <param name="screenPosition">Текущая позиция мыши на экране.</param>
    public void Drag(Vector2 screenPosition);

    /// <summary>
    /// Размещает объект на точку под переданной позицией мыши на экране.
    /// </summary>
    /// <param name="screenPosition">Позиция на экране, под которой будет размещён объект.</param>
    public void PlaceAt(Vector2 screenPosition);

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

    /// <summary>
    /// Вычисляет случайную позицию рядом с объектом на той же поверхности.
    /// </summary>
    /// <param name="direction">
    /// Направление от центра объекта в двумерной плоскость.
    /// Определяет, в какую сторону от центра объекта найти точку.
    /// </param>
    /// <returns>Случайная позиция рядом с объектом на той же поверхности.</returns>
    public Vector3 GetNeighbourPosition(Vector2 direction);
}
