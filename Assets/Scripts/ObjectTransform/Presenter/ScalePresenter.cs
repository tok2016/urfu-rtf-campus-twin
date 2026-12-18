using TMPro;
using UnityEngine;

public class ScalePresenter : TransformPresenter
{
    [SerializeField] private TMP_InputField _scaleInput;
    private bool _isFocused = false;

    protected override void Enable(SceneObject selectedObject)
    {
        base.Enable(selectedObject);

        _scaleInput.text = selectedObject.Transform.Scale.ToString();

        _scaleInput.onSelect.AddListener(OnFocus);
        _scaleInput.onDeselect.AddListener(OnBlur);
        _scaleInput.onValueChanged.AddListener(OnScaleInput);
        _scaleInput.onEndEdit.AddListener(OnScaleInputEnd);

        //if (_object != null)
        //    _object.Scaling += OnScaleChanged;
    }

    protected override void Disable()
    {
        base.Disable();

        _scaleInput.onSelect.RemoveListener(OnFocus);
        _scaleInput.onDeselect.RemoveListener(OnBlur);
        _scaleInput.onValueChanged.RemoveListener(OnScaleInput);
        _scaleInput.onEndEdit.RemoveListener(OnScaleInputEnd);

        //if (_object != null)
        //    _object.Scaling -= OnScaleChanged;
    }

    private void OnFocus(string selected)
    {
        _isFocused = true;
    }

    private void OnBlur(string selected)
    {
        _isFocused = false;
    }

    private void OnScaleInput(string value)
    {
        if (_isFocused && _object)
            _object.Transform.ScaleTo(Constants.Instance.TryParseFloat(_scaleInput.text));
    }

    private void OnScaleInputEnd(string value)
    {
        if(_object)
            _object.Transform.OnHandleStop();
    }

    private void OnScaleChanged(float scale)
    {
        _scaleInput.text = scale.ToString();
    }
}
