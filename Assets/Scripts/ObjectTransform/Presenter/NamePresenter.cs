using TMPro;
using UnityEngine;

public class NamePresenter : TransformPresenter
{
    [SerializeField] private TMP_InputField _nameInput;

    protected override void Enable(SceneObject selectedObject)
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
        if (_object != null)
        {
            var command = new NameCommand(_object, value);
            command.Executed += UpdateNameValue;
            command.Undone += UpdateNameValue;
            CommandBuffer.ExecuteCommand(command);
        }
    }

    private void UpdateNameValue()
    {
        if(_object != null)
            _nameInput.text = _object.Name;
    }
}
