using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Управляет контекстным меню.
/// </summary>
public class ContextMenu : MonoBehaviour
{
    [Header("Control")]
    [SerializeField] private RectTransform _contextMenuObject;
    [SerializeField] private InputActionReference _openInput;
    [SerializeField] private InputActionReference _closeInput, _mousePositionInput;

    public static event Action<Vector2> Opened, Closed;

    private float _timer = 0;
    private float _maxTimeToOpen = 1;

    private void Start()
    {
        transform.position = new Vector2(-1000, -1000);
        StartCoroutine(RecalculateSize());
    }

    private void Update()
    {
        if (_closeInput.action.WasReleasedThisFrame() || _openInput.action.WasPressedThisFrame())
            Close();

        if (_openInput.action.IsPressed())
            _timer += Time.deltaTime;

        if (_openInput.action.WasReleasedThisFrame())
        {
            if(_timer <= _maxTimeToOpen)
                Open();
            _timer = 0;
        }
    }

    /// <summary>
    /// Даёт время для перерасчёта размера контекстного меню.
    /// Unity для этого требуется один кадр во включённом состоянии объекта.
    /// </summary>
    /// <returns></returns>
    private IEnumerator RecalculateSize()
    {
        yield return new WaitForEndOfFrame();
        _contextMenuObject.localPosition = new Vector2(_contextMenuObject.rect.width / 2, -_contextMenuObject.rect.height / 2);
    }

    /// <summary>
    /// Открывает контекстное меню. Старается разместить его снизу справа относительно курсора.
    /// Корректирует позицию меню, если оно полностью не помещается в экран.
    /// </summary>
    public void Open()
    {
        var currenMousePosition = _mousePositionInput.action.ReadValue<Vector2>();

        transform.position = new Vector2(
            Mathf.Clamp(currenMousePosition.x, 0, Screen.width - _contextMenuObject.rect.width),
            Mathf.Clamp(currenMousePosition.y, _contextMenuObject.rect.height, Screen.height)
        );

        Opened?.Invoke(currenMousePosition);
    }

    /// <summary>
    /// Закрывает контекстное меню.
    /// </summary>
    public void Close()
    {
        transform.position = new Vector2(-1000, -1000);
        Closed?.Invoke(_mousePositionInput.action.ReadValue<Vector2>());
    }
}
