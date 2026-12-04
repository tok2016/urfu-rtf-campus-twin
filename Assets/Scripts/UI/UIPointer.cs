using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIPointer : MonoBehaviour
{
    private PointerEventData _pointerEventData;

    private void Start()
    {
        if (_pointerEventData == null)
            InitializePointer();
    }

    public bool IsPointingToUI(Vector2 mousePosition)
    {
        if (EventSystem.current == null) return false;
        if (_pointerEventData == null)
            InitializePointer();

        _pointerEventData.position = mousePosition;
        var results = new List<RaycastResult>();

        EventSystem.current.RaycastAll(_pointerEventData, results);

        return results.Count > 0;
    }

    private void InitializePointer()
    {
        if(EventSystem.current != null)
        {
            _pointerEventData = new PointerEventData(EventSystem.current);
        }
    }
}
