using TMPro;
using UnityEngine;

public class RotationPresenter : TransformPresenter
{
    [SerializeField] private TMP_InputField _rotationInput;

    private bool _isFocused = false;
    private float _prevAngle = 0;

    protected override void Enable(ITransformable selectedObject)
    {
        base.Enable(selectedObject);

        _rotationInput.text = GetLocalYAngle(selectedObject.Transform.rotation).ToString();

        _rotationInput.onSelect.AddListener(OnFocus);
        _rotationInput.onDeselect.AddListener(OnBlur);
        _rotationInput.onValueChanged.AddListener(OnRotationInput);
        _rotationInput.onEndEdit.AddListener(OnRotationInputEnd);

        if (_transformable != null)
            _transformable.Rotating += OnRotationChanged;

        _prevAngle = 0;
    }

    protected override void Disable()
    {
        base.Disable();

        _rotationInput.onSelect.RemoveListener(OnFocus);
        _rotationInput.onDeselect.RemoveListener(OnBlur);
        _rotationInput.onValueChanged.RemoveListener(OnRotationInput);
        _rotationInput.onEndEdit.RemoveListener(OnRotationInputEnd);

        if (_transformable != null)
            _transformable.Rotating -= OnRotationChanged;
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
        if (!_isFocused || _transformable == null) return;

        var yAngle = Constants.Instance.TryParseFloat(_rotationInput.text);
        _transformable.Transform.Rotate(0, yAngle - _prevAngle, 0);

        _transformable?.RotateTo(_transformable.Transform.eulerAngles);
        _prevAngle = yAngle;
    }

    private void OnRotationInputEnd(string value)
    {
        _transformable?.OnTransformStop();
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
