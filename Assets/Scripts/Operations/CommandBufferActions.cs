using UnityEngine;

public class CommandBufferActions : MonoBehaviour
{
    [SerializeField] private CommandInputAction _undoAction, _redoAction, _undoEditorAction, _redoEditorAction;

    private void OnEnable()
    {
#if UNITY_EDITOR
        _undoEditorAction.AddListener(CommandBuffer.UndoCommand);
        _redoEditorAction.AddListener(CommandBuffer.RedoCommand);
#else
        _undoAction.AddListener(CommandBuffer.UndoCommand);
        _redoAction.AddListener(CommandBuffer.RedoCommand);
#endif
    }

    private void OnDisable()
    {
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
