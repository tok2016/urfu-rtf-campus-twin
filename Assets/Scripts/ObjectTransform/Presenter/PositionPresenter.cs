using TMPro;
using UnityEngine;

public class PositionPresenter : TransformPresenter
{
    [SerializeField] private TMP_InputField _xInput, _yInput, _zInput;
    private bool _isFocused = false;

    protected override void Enable(SceneObject selectedObject)
    {
        base.Enable(selectedObject);

        _xInput.text = selectedObject.Transform.Position.x.ToString();
        _yInput.text = selectedObject.Transform.Position.y.ToString();
        _zInput.text = selectedObject.Transform.Position.z.ToString();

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
        if (_isFocused && _object)
        {
            var newPosition = new Vector3(
                Constants.Instance.TryParseFloat(_xInput.text),
                Constants.Instance.TryParseFloat(_yInput.text),
                Constants.Instance.TryParseFloat(_zInput.text)
            );

            _object.Transform.MoveTo(newPosition);
        }
    }

    private void OnPositionInputEnd(string value)
    {
        if(_object)
            _object.Transform.OnHandleStop();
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

        //if (_object)
        //    _object.Moving += OnPositionChanged;
    }

    private void DetachInputHandlers(TMP_InputField input)
    {
        input.onSelect.RemoveListener(OnFocus);
        input.onDeselect.RemoveListener(OnBlur);
        input.onValueChanged.RemoveListener(OnPositionInput);
        input.onEndEdit.RemoveListener(OnPositionInputEnd);

        //if (_object != null)
        //    _object.Moving -= OnPositionChanged;
    }
}
