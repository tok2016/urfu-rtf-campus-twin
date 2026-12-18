using TMPro;
using UnityEngine;

public class PositionPresenter : TransformPresenter
{
    [SerializeField] private TMP_InputField _xInput, _yInput, _zInput;
    private bool _isFocused = false;

    protected override void Enable(SceneObject selectedObject)
    {
        _xInput.SetTextWithoutNotify(selectedObject.Transform.Position.x.ToString());
        _yInput.SetTextWithoutNotify(selectedObject.Transform.Position.y.ToString());
        _zInput.SetTextWithoutNotify(selectedObject.Transform.Position.z.ToString());

        AttachInputHandlers(_xInput);
        AttachInputHandlers(_yInput);
        AttachInputHandlers(_zInput);

        selectedObject.Transform.Moving += OnPositionChanged;

        base.Enable(selectedObject);
    }

    protected override void Disable()
    {
        DetachInputHandlers(_xInput);
        DetachInputHandlers(_yInput);
        DetachInputHandlers(_zInput);

        if(_object)
            _object.Transform.Moving -= OnPositionChanged;

        base.Disable();
    }

    private void OnPositionInput(string value)
    {
        if (_object)
        {
            var newPosition = new Vector3(
                Constants.Instance.TryParseFloat(_xInput.text),
                Constants.Instance.TryParseFloat(_yInput.text),
                Constants.Instance.TryParseFloat(_zInput.text)
            );

            _object.Transform.MoveTo(newPosition);
        }

        _isFocused = true;
    }

    private void OnPositionInputEnd(string value)
    {
        if(_object)
            _object.Transform.OnHandleStop();

        Debug.Log("end");
        _isFocused = false;
    }

    private void OnPositionChanged(Vector3 position)
    {
        if (!_isFocused)
        {
            _xInput.SetTextWithoutNotify(position.x.ToString());
            _yInput.SetTextWithoutNotify(position.y.ToString());
            _zInput.SetTextWithoutNotify(position.z.ToString());
        }
    }

    private void AttachInputHandlers(TMP_InputField input)
    {
        input.onValueChanged.AddListener(OnPositionInput);
        input.onEndEdit.AddListener(OnPositionInputEnd);
    }

    private void DetachInputHandlers(TMP_InputField input)
    {
        input.onValueChanged.RemoveListener(OnPositionInput);
        input.onEndEdit.RemoveListener(OnPositionInputEnd);
    }
}
