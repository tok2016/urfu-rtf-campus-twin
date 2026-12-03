using UnityEngine;

/// <summary>
/// Поведение для классов, чьи объекты могут быть трансформированы в реальном времени.
/// </summary>
public interface ITransformable : IHandleable
{
    /// <value>Объект, который можно перетаскивать.</value>
    public IDraggable ObjectToDrag { get; }

    /// <value>True, если положение объекта стабильно: он не пересекается с другими и стоит на поверхности.</value>
    public bool IsStable { get; }

    /// <summary>
    /// Совершает действия, когда объект перестаёт трансформироваться.
    /// </summary>
    public void OnTransformStop();

    /// <summary>
    /// Совершает действия при выборе объекта.
    /// </summary>
    public void OnSelect();

    /// <summary>
    /// Совершает действия при перемещении объекта.
    /// </summary>
    public void OnMove();

    /// <summary>
    /// Совершает действия при вращении объекта.
    /// </summary>
    public void OnRotate();

    /// <summary>
    /// Совершает действия при масштабировании объекта.
    /// </summary>
    public void OnScale();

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
