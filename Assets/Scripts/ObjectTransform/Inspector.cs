using System;
using UnityEngine;

/// <summary>
/// Управляет панью настройки объекта, аналогичной Inspector в Unity.
/// </summary>
public class Inspector : MonoBehaviour
{
    [SerializeField] private GameObject _form;
    [SerializeField] private GameObject _emptyMessage;

    public static event Action<SceneObject> Enabled;
    public static event Action Disabled;

    private void Start()
    {
        _form.SetActive(false);
        _emptyMessage.SetActive(true);
    }

    private void OnEnable()
    {
        ObjectPicker.ObjectSelected += EnableFields;
        ObjectPicker.ObjectReleased += DisableFields;
    }

    /// <summary>
    /// Включает поля настройки при выборе объекта.
    /// </summary>
    /// <param name="selectedObject">Выбранный объект.</param>
    private void EnableFields(SceneObject selectedObject)
    {
        _emptyMessage.SetActive(false);
        _form.SetActive(true);

        Enabled?.Invoke(selectedObject);
    }

    /// <summary>
    /// Выключает поля настройки при снятии фокуса с объекта.
    /// </summary>
    private void DisableFields()
    {
        _form.SetActive(false);
        _emptyMessage.SetActive(true);

        Disabled?.Invoke();
    }

    private void OnDisable()
    {
        ObjectPicker.ObjectSelected -= EnableFields;
        ObjectPicker.ObjectReleased -= DisableFields;
    }
}
