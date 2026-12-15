using System;
using UnityEngine;

public class Inspector : MonoBehaviour
{
    [SerializeField] private GameObject _form;
    [SerializeField] private GameObject _emptyMessage;

    public static event Action<ITransformable> Enabled;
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

    private void EnableFields(ITransformable selectedObject)
    {
        _emptyMessage.SetActive(false);
        _form.SetActive(true);

        Enabled?.Invoke(selectedObject);
    }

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
