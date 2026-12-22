using UnityEngine;
using UnityEngine.InputSystem;

public class ObjectsHierarchyPresenter : MonoBehaviour
{
    [SerializeField] private Transform _hierarchyContent;
    [SerializeField] private ObjectHierarchyPanel _panelPrefab;
    [SerializeField] private InputActionReference _click;

    private void Awake()
    {
        ObjectsHierarchy.Presenter = this;
    }

    private void Update()
    {
        if (_click.action.WasPerformedThisFrame())
        {
            SceneObjectsLoader.InstantiateObject(SceneObjectsLoader.TestObject);
        }
    }

    private void OnEnable()
    {
        ObjectPicker.ObjectReleased += ObjectsHierarchy.DeselectObject;
        ObjectPicker.ObjectSelected += ObjectsHierarchy.SelectObject;
    }

    public ObjectHierarchyPanel InstantiatePanel(SceneObject objectForPanel)
    {
        var panel = Instantiate(_panelPrefab, _hierarchyContent);
        panel.AssignObject(objectForPanel);
        return panel;
    }

    public void DestroyPanel(ObjectHierarchyPanel panelToDestroy)
    {
        Destroy(panelToDestroy.gameObject);
    }

    private void OnDisable()
    {
        ObjectPicker.ObjectReleased -= ObjectsHierarchy.DeselectObject;
        ObjectPicker.ObjectSelected -= ObjectsHierarchy.SelectObject;
    }
}
