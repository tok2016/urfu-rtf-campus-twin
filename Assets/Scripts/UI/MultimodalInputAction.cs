using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Мультимодальный ввод для одного действия. Содержит горячую клавишу и UI-кнопку.
/// </summary>
[Serializable]
public struct MultimodalInputAction
{
    /// <value>Горячая клавиша.</value>
    [field: SerializeField] public InputActionReference HotKey { get; private set; }

    /// <value>Кнопка на UI.</value>
    [field: SerializeField] public Button Button { get; private set; }

    private bool _isAttached;

    /// <summary>
    /// Добавляет обработчик события всем системам ввода.
    /// </summary>
    /// <param name="newAction">Обработчик, который нужно добавить.</param>
    public void AddListener(UnityAction newAction)
    {
        Button.onClick.AddListener(newAction);

        if (!_isAttached)
        {
            HotKey.action.performed += OnHotKeyPerform;
            _isAttached = true;
        }
    }

    /// <summary>
    /// Обработчик нажатия на горячую клавишу.
    /// </summary>
    /// <param name="context"></param>
    private readonly void OnHotKeyPerform(InputAction.CallbackContext context) => Button.onClick?.Invoke();

    /// <summary>
    /// Убирает обработчик события со всех систем ввода.
    /// </summary>
    /// <param name="actionToRemove">Обработчик, который нужно убарть.</param>
    public readonly void RemoveListener(UnityAction actionToRemove)
    {
        Button.onClick.RemoveListener(actionToRemove);
    }

    /// <summary>
    /// Убирает со всех систем ввода все обработчики события.
    /// </summary>
    public void RemoveAllListeners()
    {
        Button.onClick.RemoveAllListeners();

        if (_isAttached)
        {
            HotKey.action.performed -= OnHotKeyPerform;
            _isAttached = false;
        }
    }
}
