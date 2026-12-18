using System;
using UnityEngine;

/// <summary>
/// Поведение для классов, чьи объекты могут быть трансформированы в реальном времени.
/// </summary>
public interface ITransformable2 : IHandleable
{
    public event Action<Vector3> Moving;
    public event Action<Vector3> Rotating;
    public event Action<Vector3> RotatingInner;
    public event Action<float> Scaling;

    public SceneObject Object { get; }

    /// <value>Объект, который можно перетаскивать.</value>
    public IDraggable ObjectToDrag { get; }

    /// <value>True, если положение объекта стабильно: он не пересекается с другими и стоит на поверхности.</value>
    public bool IsStable { get; }

    /// <summary>
    /// Совершает действия, когда объект перестаёт трансформироваться.
    /// </summary>
    public void OnTransformStop();

    /// <summary>
    /// Поворачивает внутреннее пространство объекта к переданному углу.
    /// </summary>
    /// <param name="eulerAngles">Угол, к которому нужно повернуть все объекты внутри.</param>
    public void RotateInnerTo(Vector3 eulerAngles);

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
