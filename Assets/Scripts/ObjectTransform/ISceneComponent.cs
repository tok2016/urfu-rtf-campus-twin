/// <summary>
/// Поведение для компонентов объектов сцены редактора.
/// </summary>
public interface ISceneComponent
{
    /// <value>Объект, который трансформируется.</value>
    public SceneObject Object { get; }

    /// <summary>
    /// Выполняет действия при включении объекта.
    /// </summary>
    public void OnEnable();

    /// <summary>
    /// Выполняет действия при выключении объекта.
    /// </summary>
    public void OnDisable();
}
