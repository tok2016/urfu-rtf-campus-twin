using TMPro;
using UnityEngine;

public class ScalePresenter : TransformPresenter
{
    [SerializeField] private TMP_InputField _scaleInput;
    private bool _isFocused = false;

    protected override void Enable(ITransformable selectedObject)
    {
        base.Enable(selectedObject);

        _scaleInput.text = selectedObject.Transform.localScale.x.ToString();

        _scaleInput.onSelect.AddListener(OnFocus);
        _scaleInput.onDeselect.AddListener(OnBlur);
        _scaleInput.onValueChanged.AddListener(OnScaleInput);
        _scaleInput.onEndEdit.AddListener(OnScaleInputEnd);

        if (_transformable != null)
            _transformable.Scaling += OnScaleChanged;
    }

    protected override void Disable()
    {
        base.Disable();

        _scaleInput.onSelect.RemoveListener(OnFocus);
        _scaleInput.onDeselect.RemoveListener(OnBlur);
        _scaleInput.onValueChanged.RemoveListener(OnScaleInput);
        _scaleInput.onEndEdit.RemoveListener(OnScaleInputEnd);

        if (_transformable != null)
            _transformable.Scaling -= OnScaleChanged;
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
        if (_isFocused)
            _transformable?.ScaleTo(Constants.Instance.TryParseFloat(_scaleInput.text));
    }

    private void OnScaleInputEnd(string value)
    {
        _transformable?.OnTransformStop();
    }

    private void OnScaleChanged(float scale)
    {
        _scaleInput.text = scale.ToString();
    }
}
