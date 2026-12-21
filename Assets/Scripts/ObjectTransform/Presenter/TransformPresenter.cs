using UnityEngine;

/// <summary>
/// Посредник между меню настройки и объектом сцены для управления объектом и UI.
/// </summary>
public abstract class TransformPresenter : MonoBehaviour
{
    protected SceneObject _object;
    private GameObject _menuObject;

    private void Awake()
    {
        var child = transform.GetChild(0);
        if (child)
            _menuObject = child.gameObject;
    }

    private void OnEnable()
    {
        Inspector.Enabled += Enable;
        Inspector.Disabled += Disable;
    }

    /// <summary>
    /// Включает меню настройки, назначает объект, назначает обработчики событий UI-элементам и их начальное значение.
    /// </summary>
    /// <param name="selectedObject"></param>
    protected virtual void Enable(SceneObject selectedObject)
    {
        _object = selectedObject;
        if(_menuObject)
            _menuObject.SetActive(true);
    }

    /// <summary>
    /// Выключает меню настройки, обнуляет ссылку на объект, убирает обработчики событий с UI-элементов.
    /// </summary>
    protected virtual void Disable()
    {
        if (_menuObject)
            _menuObject.SetActive(false);
        _object = null;
    }

    private void OnDisable()
    {
        Inspector.Enabled -= Enable;
        Inspector.Disabled -= Disable;
    }
}
