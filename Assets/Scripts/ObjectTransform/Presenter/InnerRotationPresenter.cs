using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InnerRotationPresenter : TransformPresenter
{
    [SerializeField] private TMP_Dropdown _xInput, _yInput, _zInput;

    [SerializeField, Min(1)] private int _anglesCount = 4;
    [SerializeField] private int _startAngle = -90;

    private List<TMP_Dropdown.OptionData> _angles;

    private void Awake()
    {
        _angles = new List<TMP_Dropdown.OptionData>();
        for (int i = 0; i < _anglesCount; i++)
        {
            var angle = _startAngle + i * 360 / _anglesCount;
            var option = new TMP_Dropdown.OptionData(angle.ToString());
            _angles.Add(option);
        }

        _xInput.options = _angles;
        _yInput.options = _angles;
        _zInput.options = _angles;
    }

    protected override void Enable(SceneObject selectedObject)
    {
        if (selectedObject.Binding != null)
        {
            _xInput.SetValueWithoutNotify(SelectValueByAngle(selectedObject.Binding.Rotation.eulerAngles.x));
            _yInput.SetValueWithoutNotify(SelectValueByAngle(selectedObject.Binding.Rotation.eulerAngles.y));
            _zInput.SetValueWithoutNotify(SelectValueByAngle(selectedObject.Binding.Rotation.eulerAngles.z));
        }

        AttachInputHandlers(_xInput);
        AttachInputHandlers(_yInput);
        AttachInputHandlers(_zInput);

        selectedObject.Binding.Rotating += OnRotationChanged;
        base.Enable(selectedObject);
    }

    protected override void Disable()
    {
        DetachInputHandlers(_xInput);
        DetachInputHandlers(_yInput);
        DetachInputHandlers(_zInput);

        if (_object)
            _object.Binding.Rotating -= OnRotationChanged;

        base.Disable();
    }

    private void OnRotationChanged(Quaternion rotation)
    {
        _xInput.SetValueWithoutNotify(SelectValueByAngle(rotation.eulerAngles.x));
        _yInput.SetValueWithoutNotify(SelectValueByAngle(rotation.eulerAngles.y));
        _zInput.SetValueWithoutNotify(SelectValueByAngle(rotation.eulerAngles.z));
    }

    private int SelectValueByAngle(float angle)
    {
        var clamped = (Mathf.Repeat(angle + 180, 360) - 180).ToString();
        var index = 0;

        for(int i = 0; i < _angles.Count; ++i)
        {
            if (clamped == _angles[i].text)
            {
                index = i;
                break;
            }
        }

        return index;
    }

    private void OnRotationSelect(int valueIndex)
    {
        var newRotation = new Vector3(
            Constants.Instance.TryParseFloat(_xInput.options[_xInput.value].text),
            Constants.Instance.TryParseFloat(_yInput.options[_yInput.value].text),
            Constants.Instance.TryParseFloat(_zInput.options[_zInput.value].text)
        );

        _object.Binding.RotateTo(newRotation);
        _object.Binding.OnHandleStop();
    }

    private void AttachInputHandlers(TMP_Dropdown dropdown)
    {
        dropdown.onValueChanged.AddListener(OnRotationSelect);
    }

    private void DetachInputHandlers(TMP_Dropdown input)
    {
        input.onValueChanged.RemoveListener(OnRotationSelect);
    }
}
