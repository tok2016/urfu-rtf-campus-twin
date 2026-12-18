using TMPro;
using UnityEngine;

public class ScalePresenter : TransformPresenter
{
    [SerializeField] private TMP_InputField _scaleInput;
    private bool _isFocused = false;

    protected override void Enable(SceneObject selectedObject)
    {
        _scaleInput.SetTextWithoutNotify(selectedObject.Transform.Scale.ToString());

        _scaleInput.onValueChanged.AddListener(OnScaleInput);
        _scaleInput.onEndEdit.AddListener(OnScaleInputEnd);

        selectedObject.Transform.Scaling += OnScaleChanged;
        base.Enable(selectedObject);
    }

    protected override void Disable()
    {
        _scaleInput.onValueChanged.RemoveListener(OnScaleInput);
        _scaleInput.onEndEdit.RemoveListener(OnScaleInputEnd);

        if (_object != null)
            _object.Transform.Scaling -= OnScaleChanged;

        base.Disable();
    }

    private void OnScaleInput(string value)
    {
        if (_object)
            _object.Transform.ScaleTo(Constants.Instance.TryParseFloat(_scaleInput.text));

        _isFocused = true;
    }

    private void OnScaleInputEnd(string value)
    {
        if(_object)
            _object.Transform.OnHandleStop();

        _isFocused = false;
    }

    private void OnScaleChanged(float scale)
    {
        if(!_isFocused)
            _scaleInput.SetTextWithoutNotify(scale.ToString());
    }
}
