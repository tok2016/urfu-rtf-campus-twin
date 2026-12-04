using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ContextMenu : MonoBehaviour
{
    [Header("Command inputs")]
    [SerializeField] private CommandInputAction _copyInput;
    [SerializeField] private CommandInputAction _pasteInput, _duplicateInput, _deleteInput;
    public static Action<Vector2> PasteButtonClicked;
    public static Action PastePerformed;

    [Header("Control")]
    [SerializeField] private RectTransform _contextMenuObject;
    [SerializeField] private InputActionReference _openInput;
    [SerializeField] private InputActionReference _closeInput, _mousePositionInput;

    private Vector2 _startMousePosition;

    private void Start()
    {
        _contextMenuObject.gameObject.SetActive(false);

        _copyInput.uiButton.interactable = false;
        _pasteInput.uiButton.interactable = false;
        _duplicateInput.uiButton.interactable = false;
        _deleteInput.uiButton.interactable = false;

        StartCoroutine(RecalculateSize());
    }

    private void Update()
    {
        if (_openInput.action.WasReleasedThisFrame())
            Open();

        if (_closeInput.action.WasReleasedThisFrame())
            Close();
    }

    private IEnumerator RecalculateSize()
    {
        yield return new WaitForEndOfFrame();
        transform.position = new Vector2(-1000, -1000);
        _contextMenuObject.gameObject.SetActive(true);

        yield return new WaitForEndOfFrame();
        transform.position = Vector2.zero;
        _contextMenuObject.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        _copyInput.AddListener(ObjectBuffer.Copy);

        _pasteInput.uiButton.onClick.AddListener(OnPasteClick);
        _pasteInput.inputAction.action.performed += OnPasteDown;

        _duplicateInput.AddListener(ObjectBuffer.Duplicate);
        _deleteInput.AddListener(ObjectBuffer.Delete);

        PasteButtonClicked += ObjectBuffer.PasteToPlace;
        PastePerformed += ObjectBuffer.Paste;

        ObjectBuffer.BufferCleared += OnBufferCleared;
        ObjectBuffer.ObjectCopied += OnObjectCopied;

        ObjectPicker.ObjectSelected += OnObjectSelected;
        ObjectPicker.ObjectReleased += OnObjectReleased;
    }

    public void Open()
    {
        _startMousePosition = _mousePositionInput.action.ReadValue<Vector2>();
        var extents = _contextMenuObject.rect.size / 2;

        transform.position = new Vector2(
            Mathf.Clamp(_startMousePosition.x, extents.x, Screen.width - extents.x),
            Mathf.Clamp(_startMousePosition.y, extents.y, Screen.height - extents.y)
        );

        _contextMenuObject.gameObject.SetActive(true);
    }

    public void Close()
    {
        _contextMenuObject.gameObject.SetActive(false);
    }

    private void OnBufferCleared()
    {
        _pasteInput.uiButton.interactable = false;
    }

    private void OnObjectCopied()
    {
        _pasteInput.uiButton.interactable = true;
    }

    private void OnObjectSelected(ITransformable transformable)
    {
        _copyInput.uiButton.interactable = true;
        _duplicateInput.uiButton.interactable = true;
        _deleteInput.uiButton.interactable = true;
    }

    private void OnObjectReleased()
    {
        _copyInput.uiButton.interactable = false;
        _duplicateInput.uiButton.interactable = false;
        _deleteInput.uiButton.interactable = false;
    }

    private void OnPasteClick()
    {
        PasteButtonClicked?.Invoke(_startMousePosition);
    }

    private void OnPasteDown(InputAction.CallbackContext context)
    {
        PastePerformed?.Invoke();
    }

    private void OnDisable()
    {
        _copyInput.RemoveListener(ObjectBuffer.Copy);

        _pasteInput.uiButton.onClick.RemoveListener(OnPasteClick);
        _pasteInput.inputAction.action.performed -= OnPasteDown;

        _duplicateInput.RemoveListener(ObjectBuffer.Duplicate);
        _deleteInput.RemoveListener(ObjectBuffer.Delete);

        PasteButtonClicked -= ObjectBuffer.PasteToPlace;
        PastePerformed -= ObjectBuffer.Paste;

        ObjectBuffer.BufferCleared -= OnBufferCleared;
        ObjectBuffer.ObjectCopied -= OnObjectCopied;

        ObjectPicker.ObjectSelected -= OnObjectSelected;
        ObjectPicker.ObjectReleased -= OnObjectReleased;
    }
}
