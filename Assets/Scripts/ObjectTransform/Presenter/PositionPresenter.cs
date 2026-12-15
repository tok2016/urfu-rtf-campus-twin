using TMPro;
using UnityEngine;

public class PositionPresenter : TransformPresenter
{
    [SerializeField] private TMP_InputField _xInput, _yInput, _zInput;
    private bool _isFocused = false;

    protected override void Enable(ITransformable selectedObject)
    {
        base.Enable(selectedObject);

        _xInput.text = selectedObject.Transform.position.x.ToString();
        _yInput.text = selectedObject.Transform.position.y.ToString();
        _zInput.text = selectedObject.Transform.position.z.ToString();

        AttachInputHandlers(_xInput);
        AttachInputHandlers(_yInput);
        AttachInputHandlers(_zInput);
    }

    protected override void Disable()
    {
        base.Disable();

        DetachInputHandlers(_xInput);
        DetachInputHandlers(_yInput);
        DetachInputHandlers(_zInput);
    }

    private void OnFocus(string selected)
    {
        _isFocused = true;
    }

    private void OnBlur(string selected)
    {
        _isFocused = false;
    }

    private void OnPositionInput(string value)
    {
        if (_isFocused)
        {
            var newPosition = new Vector3(
                Constants.Instance.TryParseFloat(_xInput.text),
                Constants.Instance.TryParseFloat(_yInput.text),
                Constants.Instance.TryParseFloat(_zInput.text)
            );

            _transformable?.MoveTo(newPosition);
        }
    }

    private void OnPositionInputEnd(string value)
    {
        _transformable?.OnTransformStop();
    }

    private void OnPositionChanged(Vector3 position)
    {
        _xInput.text = position.x.ToString();
        _yInput.text = position.y.ToString();
        _zInput.text = position.z.ToString();
    }

    private void AttachInputHandlers(TMP_InputField input)
    {
        input.onSelect.AddListener(OnFocus);
        input.onDeselect.AddListener(OnBlur);
        input.onValueChanged.AddListener(OnPositionInput);
        input.onEndEdit.AddListener(OnPositionInputEnd);

        if (_transformable != null)
            _transformable.Moving += OnPositionChanged;
    }

    private void DetachInputHandlers(TMP_InputField input)
    {
        input.onSelect.RemoveListener(OnFocus);
        input.onDeselect.RemoveListener(OnBlur);
        input.onValueChanged.RemoveListener(OnPositionInput);
        input.onEndEdit.RemoveListener(OnPositionInputEnd);

        if (_transformable != null)
            _transformable.Moving -= OnPositionChanged;
    }
}
