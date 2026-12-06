using UnityEngine;

/// <summary>
/// Команда для управления действием удаления объекта.
/// </summary>
public class DeleteCommand : Command
{
    private ITransformable _objectToDelete;

    public DeleteCommand(ITransformable objectToDelete)
    {
        _objectToDelete = objectToDelete;
    }

    /// <summary>
    /// Отключает удаляемый объект. Сам объект не удаляется.
    /// </summary>
    public override void Execute()
    {
        if(_objectToDelete != null)
            _objectToDelete.Transform.gameObject.SetActive(false);

        base.Execute();
    }

    /// <summary>
    /// Включает ранее удаляемый объект. Новый объект не создаётся.
    /// </summary>
    public override void Undo()
    {
        if (_objectToDelete != null)
            _objectToDelete.Transform.gameObject.SetActive(true);

        base.Undo();
    }

    /// <summary>
    /// Пытается удалить ранее переданный объект, если он отключён.
    /// </summary>
    public override void OnDelete()
    {
        try
        {
            if (_objectToDelete != null
                && !_objectToDelete.Transform.gameObject.activeInHierarchy)
                MonoBehaviour.Destroy(_objectToDelete.Transform.gameObject);

            base.OnDelete();
        }
        catch
        {
            Debug.LogError("Object has already been deleted");
            ClearActions();
        }
    }
}
