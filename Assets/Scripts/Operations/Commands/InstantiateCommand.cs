using UnityEngine;

public class InstantiateCommand : Command
{
    private readonly ITransformable _instanitatedObject;

    public InstantiateCommand(ITransformable instanitatedObject)
    {
        _instanitatedObject = instanitatedObject;
    }

    public override void Execute()
    {
        if (_instanitatedObject != null)
            _instanitatedObject.ObjectTransform.gameObject.SetActive(true);

        base.Execute();
    }

    public override void Undo()
    {
        if (_instanitatedObject != null)
            _instanitatedObject.ObjectTransform.gameObject.SetActive(false);

        base.Undo();
    }

    public override void OnDelete()
    {
        try
        {
            if (_instanitatedObject != null
                && !_instanitatedObject.ObjectTransform.gameObject.activeInHierarchy)
                MonoBehaviour.Destroy(_instanitatedObject.ObjectTransform.gameObject);

            base.OnDelete();
        }
        catch
        {
            Debug.LogError("Object has already been deleted");
            ClearActions();
        }
    }
}
