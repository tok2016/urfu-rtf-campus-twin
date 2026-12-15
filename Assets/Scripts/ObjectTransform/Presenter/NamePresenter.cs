using TMPro;
using UnityEngine;

public class NamePresenter : TransformPresenter
{
    [SerializeField] private TMP_InputField _nameInput;

    protected override void Enable(ITransformable selectedObject)
    {
        base.Enable(selectedObject);
        UpdateNameValue();
        _nameInput.onEndEdit.AddListener(OnNameInputEnd);
    }

    protected override void Disable()
    {
        base.Disable();
        _nameInput.onEndEdit.RemoveListener(OnNameInputEnd);
    }

    private void OnNameInputEnd(string value)
    {
        //Проверить, есть ли на сцене объект с таким же именем.
        if (_transformable != null)
        {
            var command = new NameCommand(_transformable, value);
            command.Executed += UpdateNameValue;
            command.Undone += UpdateNameValue;
            CommandBuffer.ExecuteCommand(command);
        }
    }

    private void UpdateNameValue()
    {
        if(_transformable != null)
            _nameInput.text = _transformable.Name;
    }
}
