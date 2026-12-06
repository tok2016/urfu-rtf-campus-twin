using UnityEngine;

/// <summary>
/// Пользовательский интерфейс для управления буфером команд.
/// Требует назначения несольких Input Actions, т. к. традиционные горячие клавиши отмены и возврата пересекаются с самим Unity.
/// </summary>
public class CommandBufferMenu : MonoBehaviour
{
    [SerializeField] private MultimodalInputAction _undoAction, _redoAction, _undoEditorAction, _redoEditorAction;

    private void Start()
    {
#if UNITY_EDITOR
        _undoEditorAction.Button.interactable = false;
        _redoEditorAction.Button.interactable = false;
#else
        _undoAction.Button.interactable = false;
        _redoAction.Button.interactable = false;
#endif
    }

    private void OnEnable()
    {
        CommandBuffer.CommandExecuted += OnUndoBufferFilled;
        CommandBuffer.CommandUndone += OnRedoBufferFilled;
        CommandBuffer.CommandRedone += OnUndoBufferFilled;
        CommandBuffer.UndoBufferCleared += OnUndoBufferEmptied;
        CommandBuffer.RedoBufferCleared += OnRedoBufferEmptied;

#if UNITY_EDITOR
        _undoEditorAction.AddListener(CommandBuffer.UndoCommand);
        _redoEditorAction.AddListener(CommandBuffer.RedoCommand);
#else
        _undoAction.AddListener(CommandBuffer.UndoCommand);
        _redoAction.AddListener(CommandBuffer.RedoCommand);
#endif
    }

    /// <summary>
    /// Отключает кнопку отмены, когда буфер отмены пуст.
    /// </summary>
    private void OnUndoBufferEmptied()
    {
#if UNITY_EDITOR
        _undoEditorAction.Button.interactable = false;
#else
        _undoAction.Button.interactable = false;
#endif
    }

    /// <summary>
    /// Включает кнопку отмены, когда буфер отмены пополнен.
    /// </summary>
    private void OnUndoBufferFilled()
    {
#if UNITY_EDITOR
        _undoEditorAction.Button.interactable = true;
#else
        _undoAction.Button.interactable = true;
#endif
    }

    /// <summary>
    /// Отключает кнопку возврата, когда буфер возврата пуст.
    /// </summary>
    private void OnRedoBufferEmptied()
    {
#if UNITY_EDITOR
        _redoEditorAction.Button.interactable = false;
#else
        _redoAction.Button.interactable = false;
#endif
    }

    /// <summary>
    /// Включает кнопку возврата, когда буфер возврата пополнен.
    /// </summary>
    private void OnRedoBufferFilled()
    {
#if UNITY_EDITOR
        _redoEditorAction.Button.interactable = true;
#else
        _redoAction.Button.interactable = true;
#endif
    }


    private void OnDisable()
    {
        CommandBuffer.CommandExecuted -= OnUndoBufferFilled;
        CommandBuffer.CommandUndone -= OnRedoBufferFilled;
        CommandBuffer.CommandRedone -= OnUndoBufferFilled;
        CommandBuffer.UndoBufferCleared -= OnUndoBufferEmptied;
        CommandBuffer.RedoBufferCleared -= OnRedoBufferEmptied;

#if UNITY_EDITOR
        _undoEditorAction.RemoveListener(CommandBuffer.UndoCommand);
        _redoEditorAction.RemoveListener(CommandBuffer.RedoCommand);
#else
        _undoAction.RemoveListener(CommandBuffer.UndoCommand);
        _redoAction.RemoveListener(CommandBuffer.RedoCommand);
#endif
    }

    private void OnDestroy()
    {
        CommandBuffer.ClearBuffer();
    }
}
