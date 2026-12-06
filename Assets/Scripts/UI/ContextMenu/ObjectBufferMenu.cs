using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Внутреннее контекстное меню для управления буфером объектов.
/// </summary>
public class ObjectBufferMenu : MonoBehaviour, IContextSubmenu
{
    [Header("Buffer inputs")]
    [SerializeField] private MultimodalInputAction _copyInput;
    [SerializeField] private MultimodalInputAction _pasteInput, _duplicateInput, _deleteInput;

    private Vector2 _mousePosition;

    private void Start()
    {
        _copyInput.Button.interactable = false;
        _pasteInput.Button.interactable = false;
        _duplicateInput.Button.interactable = false;
        _deleteInput.Button.interactable = false;
    }

    private void OnEnable()
    {
        _copyInput.AddListener(ObjectBuffer.Copy);
        _pasteInput.Button.onClick.AddListener(OnPasteClick);
        _pasteInput.HotKey.action.performed += OnPasteDown;
        _duplicateInput.AddListener(ObjectBuffer.Duplicate);
        _deleteInput.AddListener(ObjectBuffer.Delete);

        ObjectBuffer.BufferCleared += OnBufferCleared;
        ObjectBuffer.ObjectCopied += OnObjectCopied;

        ObjectPicker.ObjectSelected += OnObjectSelected;
        ObjectPicker.ObjectReleased += OnObjectReleased;

        ContextMenu.Opened += OnOpen;
        ContextMenu.Closed += OnClose;
    }

    /// <summary>
    /// Вызывает вставку объекта на позицию курсора.
    /// </summary>
    private void OnPasteClick()
    {
        ObjectBuffer.PasteToPlace(_mousePosition);
    }

    /// <summary>
    /// Вызывает вставку объекта по умолчанию.
    /// </summary>
    /// <param name="context"></param>
    private void OnPasteDown(InputAction.CallbackContext context)
    {
        ObjectBuffer.Paste();
    }

    /// <summary>
    /// Отключает кнопку вставки при пустом буфере объектов.
    /// </summary>
    private void OnBufferCleared()
    {
        _pasteInput.Button.interactable = false;
    }

    /// <summary>
    /// Включает кнопку вставки при копировании объекта.
    /// </summary>
    private void OnObjectCopied()
    {
        _pasteInput.Button.interactable = true;
    }

    /// <summary>
    /// Включает кнопки копирования, дублирования и удаления при выборе объекта.
    /// </summary>
    /// <param name="transformable">Выбранный объект.</param>
    private void OnObjectSelected(ITransformable transformable)
    {
        _copyInput.Button.interactable = true;
        _duplicateInput.Button.interactable = true;
        _deleteInput.Button.interactable = true;

        ObjectBuffer.OnObjectSelected(transformable);
    }

    /// <summary>
    /// Выключает кнопки копирования, дублирования и удаления, когда объект отпускают.
    /// </summary>
    private void OnObjectReleased()
    {
        _copyInput.Button.interactable = false;
        _duplicateInput.Button.interactable = false;
        _deleteInput.Button.interactable = false;

        ObjectBuffer.OnObjectReleased();
    }

    public void OnOpen(Vector2 mousePosition)
    {
        _mousePosition = mousePosition;
    }

    public void OnClose(Vector2 mousePosition) { }

    private void OnDisable()
    {
        _copyInput.RemoveListener(ObjectBuffer.Copy);
        _pasteInput.Button.onClick.RemoveListener(OnPasteClick);
        _pasteInput.HotKey.action.performed -= OnPasteDown;
        _duplicateInput.RemoveListener(ObjectBuffer.Duplicate);
        _deleteInput.RemoveListener(ObjectBuffer.Delete);

        ObjectBuffer.BufferCleared -= OnBufferCleared;
        ObjectBuffer.ObjectCopied -= OnObjectCopied;

        ObjectPicker.ObjectSelected -= OnObjectSelected;
        ObjectPicker.ObjectReleased -= OnObjectReleased;

        ContextMenu.Opened -= OnOpen;
        ContextMenu.Closed -= OnClose;
    }
}
