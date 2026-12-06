using UnityEngine;

/// <summary>
/// Команда для управления действием создания объекта.
/// </summary>
public class InstantiateCommand : Command
{
    private readonly ITransformable _instanitatedObject;

    /// <summary>
    /// Класс не создаёт новый объект и требует ссылку на уже созданный объект.
    /// </summary>
    /// <param name="instanitatedObject">Объект, создание которого управляется командой.</param>
    public InstantiateCommand(ITransformable instanitatedObject)
    {
        _instanitatedObject = instanitatedObject;
    }

    /// <summary>
    /// Включает созданный объект. Новый объект не создаётся.
    /// </summary>
    public override void Execute()
    {
        if (_instanitatedObject != null)
            _instanitatedObject.Transform.gameObject.SetActive(true);

        base.Execute();
    }

    /// <summary>
    /// Отключает созданные объект. Новый объект не удаляется.
    /// </summary>
    public override void Undo()
    {
        if (_instanitatedObject != null)
            _instanitatedObject.Transform.gameObject.SetActive(false);

        base.Undo();
    }

    /// <summary>
    /// Пытается удалить ранее созданный объект, если он неактивный.
    /// </summary>
    public override void OnDelete()
    {
        try
        {
            if (_instanitatedObject != null
                && !_instanitatedObject.Transform.gameObject.activeInHierarchy)
                MonoBehaviour.Destroy(_instanitatedObject.Transform.gameObject);

            base.OnDelete();
        }
        catch
        {
            Debug.LogError("Object has already been deleted");
            ClearActions();
        }
    }
}
