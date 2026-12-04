using System;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[Serializable]
public struct CommandInputAction
{
    public InputActionReference inputAction;
    public Button uiButton;

    private bool _isAttached;

    public void AddListener(UnityAction newAction)
    {
        uiButton.onClick.AddListener(newAction);

        if (!_isAttached)
        {
            inputAction.action.performed += OnInputPerform;
            _isAttached = true;
        }
    }

    private void OnInputPerform(InputAction.CallbackContext context) => uiButton.onClick?.Invoke();

    public void RemoveListener(UnityAction actionToRemove)
    {
        uiButton.onClick.RemoveListener(actionToRemove);
    }

    public void RemoveAllListeners()
    {
        uiButton.onClick.RemoveAllListeners();

        if (_isAttached)
        {
            inputAction.action.performed -= OnInputPerform;
            _isAttached = false;
        }
    }
}
