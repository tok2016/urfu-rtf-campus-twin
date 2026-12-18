using TMPro;
using UnityEngine;

public class RotationPresenter : TransformPresenter
{
    [SerializeField] private TMP_InputField _rotationInput;

    private float _prevAngle = 0;
    private bool _isFocused = false;

    protected override void Enable(SceneObject selectedObject)
    {
        _rotationInput.SetTextWithoutNotify(GetLocalYAngle(selectedObject.Transform.Rotation).ToString());

        _rotationInput.onValueChanged.AddListener(OnRotationInput);
        _rotationInput.onEndEdit.AddListener(OnRotationInputEnd);

        selectedObject.Transform.Rotating += OnRotationChanged;
        _prevAngle = 0;

        base.Enable(selectedObject);
    }

    protected override void Disable()
    {
        _rotationInput.onValueChanged.RemoveListener(OnRotationInput);
        _rotationInput.onEndEdit.RemoveListener(OnRotationInputEnd);

        if (_object != null)
            _object.Transform.Rotating -= OnRotationChanged;

        base.Disable();
    }

    private void OnRotationInput(string value)
    {
        if (!_object) return;

        var yAngle = Constants.Instance.TryParseFloat(_rotationInput.text);
        _object.Transform.RotateLocaly(new Vector3(0, yAngle - _prevAngle, 0));

        _prevAngle = yAngle;
        _isFocused = true;
    }

    private void OnRotationInputEnd(string value)
    {
        if(_object)
            _object.Transform.OnHandleStop();

        _isFocused = false;
    }

    private void OnRotationChanged(Quaternion rotation)
    {
        if(!_isFocused)
            _rotationInput.SetTextWithoutNotify(GetLocalYAngle(rotation).ToString());
    }

    public float GetLocalYAngle(Quaternion rotation)
    {
        var relative = Quaternion.Inverse(Quaternion.identity) * rotation;
        var angle = 2 * Mathf.Atan2(relative.y, relative.w) * Mathf.Rad2Deg;
        return angle;
    }
}
