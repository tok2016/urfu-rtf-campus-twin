using System;
using UnityEngine;

/// <summary>
/// Поведение для классов, чьи объекты могут быть трансформированы в реальном времени.
/// </summary>
public interface ITransformable : IHandleable, IAssetInstance
{
    public event Action<Vector3> Moving;
    public event Action<Vector3> Rotating;
    public event Action<Vector3> RotatingInner;
    public event Action<float> Scaling;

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
    /// Перемещает объект на переданную позицию.
    /// </summary>
    /// <param name="targetPosition">Позиция, на которую нужно переместить объект.</param>
    public void MoveTo(Vector3 targetPosition);

    /// <summary>
    /// Совершает действия при перемещении объекта.
    /// </summary>
    public void OnMove();

    /// <summary>
    /// Поворачивает объект к переданному углу.
    /// </summary>
    /// <param name="eulerAngles">Угол, к которому нужно повернуть объект.</param>
    public void RotateTo(Vector3 eulerAngles);

    /// <summary>
    /// Поворачивает внутреннее пространство объекта к переданному углу.
    /// </summary>
    /// <param name="eulerAngles">Угол, к которому нужно повернуть все объекты внутри.</param>
    public void RotateInnerTo(Vector3 eulerAngles);

    /// <summary>
    /// Совершает действия при вращении объекта.
    /// </summary>
    public void OnRotate();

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
