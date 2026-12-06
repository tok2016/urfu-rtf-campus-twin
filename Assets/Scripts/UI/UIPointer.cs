using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Обработчик нажатий и движений курсора по UI.
/// </summary>
public class UIPointer : MonoBehaviour
{
    private PointerEventData _pointerEventData;

    private void Start()
    {
        if (_pointerEventData == null)
            InitializePointer();
    }

    /// <summary>
    /// Проверяет, направлен ли курсор на какой-либо UI-элемент.
    /// </summary>
    /// <param name="mousePosition">Текущая позиция мыши на экране.</param>
    /// <returns>True, если курсор мыши направлен хотя бы на один UI-элемент.</returns>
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

    /// <summary>
    /// Инициализирует событие указателя.
    /// </summary>
    private void InitializePointer()
    {
        if(EventSystem.current != null)
        {
            _pointerEventData = new PointerEventData(EventSystem.current);
        }
    }
}
