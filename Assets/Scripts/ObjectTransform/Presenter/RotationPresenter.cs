using TMPro;
using UnityEngine;

public class RotationPresenter : TransformPresenter
{
    [SerializeField] private TMP_InputField _rotationInput;

    private bool _isFocused = false;
    private float _prevAngle = 0;

    protected override void Enable(SceneObject selectedObject)
    {
        base.Enable(selectedObject);

        _rotationInput.text = GetLocalYAngle(selectedObject.Transform.Rotation).ToString();

        _rotationInput.onSelect.AddListener(OnFocus);
        _rotationInput.onDeselect.AddListener(OnBlur);
        _rotationInput.onValueChanged.AddListener(OnRotationInput);
        _rotationInput.onEndEdit.AddListener(OnRotationInputEnd);

        //if (_object != null)
        //    _object.Rotating += OnRotationChanged;

        _prevAngle = 0;
    }

    protected override void Disable()
    {
        base.Disable();

        _rotationInput.onSelect.RemoveListener(OnFocus);
        _rotationInput.onDeselect.RemoveListener(OnBlur);
        _rotationInput.onValueChanged.RemoveListener(OnRotationInput);
        _rotationInput.onEndEdit.RemoveListener(OnRotationInputEnd);

        //if (_object != null)
        //    _object.Rotating -= OnRotationChanged;
    }

    private void OnFocus(string selected)
    {
        _isFocused = true;
    }

    private void OnBlur(string selected)
    {
        _isFocused = false;
    }

    private void OnRotationInput(string value)
    {
        if (!_isFocused || !_object) return;

        var yAngle = Constants.Instance.TryParseFloat(_rotationInput.text);
        //_object.Transform.Rotate(0, yAngle - _prevAngle, 0);

        _object.Transform.RotateTo(_object.Transform.Rotation.eulerAngles);
        _prevAngle = yAngle;
    }

    private void OnRotationInputEnd(string value)
    {
        if(_object)
            _object.Transform.OnHandleStop();
    }

    private void OnRotationChanged(Vector3 rotation)
    {
        _rotationInput.text = GetLocalYAngle(Quaternion.Euler(rotation)).ToString();
    }

    public float GetLocalYAngle(Quaternion rotation)
    {
        var relative = Quaternion.Inverse(Quaternion.identity) * rotation;
        var angle = 2 * Mathf.Atan2(relative.y, relative.w) * Mathf.Rad2Deg;
        return angle;
    }
}
