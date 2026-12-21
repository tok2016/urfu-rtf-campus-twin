using TMPro;
using UnityEngine;

/// <summary>
/// Посредник между меню настройки имени объекта и самим объектом.
/// </summary>
public class NamePresenter : TransformPresenter
{
    [SerializeField] private TMP_InputField _nameInput;

    protected override void Enable(SceneObject selectedObject)
    {
        _nameInput.SetTextWithoutNotify(selectedObject.Name);
        _nameInput.onEndEdit.AddListener(OnNameInputEnd);

        selectedObject.NameChanged += OnNameChanged;
        base.Enable(selectedObject);
    }

    protected override void Disable()
    {
        _nameInput.onEndEdit.RemoveListener(OnNameInputEnd);

        if(_object)
            _object.NameChanged -= OnNameChanged;

        base.Disable();
    }

    /// <summary>
    /// Выполняет команду переименования объекта, когда ввод останавливается.
    /// </summary>
    /// <param name="value">Новое имя объекта.</param>
    private void OnNameInputEnd(string value)
    {
        //Проверить, есть ли на сцене объект с таким же именем.
        if (_object)
        {
            var command = new NameCommand(_object, value);
            CommandBuffer.ExecuteCommand(command);
        }
    }

    /// <summary>
    /// Обновляет значение поля ввода объекта при обновлении имени объекта.
    /// </summary>
    /// <param name="value">Новое имя объекта.</param>
    private void OnNameChanged(string value)
    {
        _nameInput.SetTextWithoutNotify(value);
    }
}
