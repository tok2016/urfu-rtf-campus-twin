using UnityEngine;

public abstract class TransformPresenter : MonoBehaviour
{
    protected SceneObject _object;

    private void OnEnable()
    {
        Inspector.Enabled += Enable;
        Inspector.Disabled += Disable;
    }

    protected virtual void Enable(SceneObject selectedObject)
    {
        _object = selectedObject;
    }
    protected virtual void Disable()
    {
        _object = null;
    }

    private void OnDisable()
    {
        Inspector.Enabled -= Enable;
        Inspector.Disabled -= Disable;
    }
}
