using System;
using System.Collections.Generic;

public static class ObjectsHierarchy
{
    public static ObjectsHierarchyPresenter Presenter { private get; set; }

    public static event Action<SceneObject> ObjectSelected;

    private readonly static Dictionary<SceneObject, ObjectHierarchyPanel> s_ObjectsList = new();
    private static SceneObject _currentObject;


    public static void AddObject(SceneObject newObject)
    {
        if (!s_ObjectsList.ContainsKey(newObject) && Presenter)
        {
            var panel = Presenter.InstantiatePanel(newObject);
            panel.AssignObject(newObject);

            s_ObjectsList.Add(newObject, panel);
        }
    }

    public static void RemoveObject(SceneObject objectToRemove)
    {
        if (s_ObjectsList.ContainsKey(objectToRemove) && Presenter)
        {
            var panel = s_ObjectsList[objectToRemove];
            s_ObjectsList.Remove(objectToRemove);
            Presenter.DestroyPanel(panel);
        }
    }

    public static void UpdatePanel(SceneObject sceneObject)
    {
        if (s_ObjectsList.ContainsKey(sceneObject))
        {
            var panel = s_ObjectsList[sceneObject];
            panel.UpdatePanel();
        }
    }

    public static void SelectObject(SceneObject selectedObject)
    {
        if (_currentObject == selectedObject) return;

        DeselectObject();

        if(s_ObjectsList.ContainsKey(selectedObject))
        {
            _currentObject = selectedObject;
            s_ObjectsList[selectedObject].Select();
        }

        ObjectSelected?.Invoke(selectedObject);
    }

    public static List<SceneObject> GetAllActiveObjects() => new List<SceneObject>(s_ObjectsList.Keys);

    public static void DeselectObject()
    {
        if (_currentObject && s_ObjectsList.ContainsKey(_currentObject))
            s_ObjectsList[_currentObject].Deselect();

        _currentObject = null;
    }
}
