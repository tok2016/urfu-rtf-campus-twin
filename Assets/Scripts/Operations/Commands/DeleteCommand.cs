using UnityEngine;

public class DeleteCommand : Command
{
    private ITransformable _objectToDelete;

    public DeleteCommand(ITransformable objectToDelete)
    {
        _objectToDelete = objectToDelete;
    }

    public override void Execute()
    {
        if(_objectToDelete != null)
            _objectToDelete.ObjectTransform.gameObject.SetActive(false);

        base.Execute();
    }

    public override void Undo()
    {
        if (_objectToDelete != null)
            _objectToDelete.ObjectTransform.gameObject.SetActive(true);

        base.Undo();
    }

    public override void OnDelete()
    {
        try
        {
            if (_objectToDelete != null
                && !_objectToDelete.ObjectTransform.gameObject.activeInHierarchy)
                MonoBehaviour.Destroy(_objectToDelete.ObjectTransform.gameObject);

            base.OnDelete();
        }
        catch
        {
            Debug.LogError("Object has already been deleted");
            ClearActions();
        }
    }
}
