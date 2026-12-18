using UnityEngine;

/// <summary>
/// Поведение для объектов, способных к привязке к поверхности.
/// </summary>
public interface IBindable : IHandleable
{

    /// <summary>
    /// Совершает действия при прекращении вращения.
    /// </summary>
    /// <param name="isIntersecting">Пересекается ли объект с другими или нет.</param>
    public void OnRelease(bool isIntersecting);

    /// <summary>
    /// Проверяет, пересекается ли объект с другими.
    /// </summary>
    /// <param name="surface">Поверхность, на которой размещён объект.</param>
    /// <param name="localScale">Масштаб родительского объекта.</param>
    /// <returns>True, если объект пересекается с хотя бы одним другим объектом или если переданная поверхность пуста.</returns>
    public bool CheckIntersection(Surface surface, Vector3 localScale);

    /// <summary>
    /// Находит под объектом (в направлении локального пространства) поверхность.
    /// </summary>
    /// <param name="parent">Родительский объект.</param>
    /// <param name="surfaceLayers">Слои поверхности, на которых объект может находиться.</param>
    /// <returns>
    /// Поверхность с нормалью и Transform.
    /// Если поверхность не найдена, возвращает пустой Transform и нулевой вектор нормали.
    /// </returns>
    public Surface GetNearestSurface(Transform parent, LayerMask surfaceLayers);

    /// <summary>
    /// Поворачивает объект к переданному углу.
    /// </summary>
    /// <param name="eulerAngles">Угол, к которому надо повернуть объект.</param>
    /// <param name="surfaceNormal">Поверхность, на которой размещён объект.</param>
    public void RotateTo(Vector3 eulerAngles, Vector3 surfaceNormal);

    /// <summary>
    /// Корректирует позицию объекта.
    /// </summary>
    /// <param name="surfaceNormal">Поверхность, на которой размещён объект.</param>
    public void AdjustPosition(Vector3 surfaceNormal);

    /// <summary>
    /// Назначает необходимые зависимости.
    /// </summary>
    /// <param name="collider">Кубический коллайдер для объекта.</param>
    /// <param name="objectToTransform">Объект, который будет перемещаться и масштабироваться.</param>
    public void Initialize(BoxCollider collider, ITransformable2 objectToTransform);

    /// <summary>
    /// Рассчитывает реальный текущий размер объекта в глобальном пространстве.
    /// </summary>
    /// <param name="parentLocalScale">Локальный масштаб родительского объекта.</param>
    /// <returns>Размер объекта в глобальном пространстве.</returns>
    public Vector3 GetCurrentGlobalScale(Vector3 parentLocalScale);
}
