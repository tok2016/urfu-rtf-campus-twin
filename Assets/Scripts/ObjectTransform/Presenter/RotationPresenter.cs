using TMPro;
using UnityEngine;

public class RotationPresenter : TransformPresenter
{
    [SerializeField] private TMP_InputField _rotationInput;

    private float _prevAngle = 0;
    private bool _isFocused = false;
    private BindableTransform _bindTransform;

    protected override void Enable(SceneObject selectedObject)
    {
        if (selectedObject.Transform is BindableTransform bindTransform)
            _bindTransform = bindTransform;
        else
        {
            Disable();
            return;
        }

        _rotationInput.SetTextWithoutNotify(GetLocalYAngle(bindTransform.Rotation).ToString());

        _rotationInput.onValueChanged.AddListener(OnRotationInput);
        _rotationInput.onEndEdit.AddListener(OnRotationInputEnd);

        bindTransform.Rotating += OnRotationChanged;
        _prevAngle = 0;

        base.Enable(selectedObject);
    }

    protected override void Disable()
    {
        _rotationInput.onValueChanged.RemoveListener(OnRotationInput);
        _rotationInput.onEndEdit.RemoveListener(OnRotationInputEnd);

        if (_bindTransform != null)
            _bindTransform.Rotating -= OnRotationChanged;

        _bindTransform = null;
        base.Disable();
    }

    private void OnRotationInput(string value)
    {
        if (_bindTransform == null) return;

        var yAngle = Constants.Instance.TryParseFloat(_rotationInput.text);
        _bindTransform.RotateLocaly(new Vector3(0, yAngle - _prevAngle, 0));

        _prevAngle = yAngle;
        _isFocused = true;
    }

    private void OnRotationInputEnd(string value)
    {
        _bindTransform?.OnHandleStop();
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
