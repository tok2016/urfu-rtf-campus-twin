using UnityEngine;

public abstract class TransformPresenter : MonoBehaviour
{
    protected ITransformable _transformable;

    private void OnEnable()
    {
        Inspector.Enabled += Enable;
        Inspector.Disabled += Disable;
    }

    protected virtual void Enable(ITransformable selectedObject)
    {
        _transformable = selectedObject;
    }
    protected virtual void Disable()
    {
        _transformable = null;
    }

    private void OnDisable()
    {
        Inspector.Enabled -= Enable;
        Inspector.Disabled -= Disable;
    }
}
