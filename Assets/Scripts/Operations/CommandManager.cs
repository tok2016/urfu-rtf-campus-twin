using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CommandManager : MonoBehaviour
{
    [SerializeField] private InputActionReference _undoAction, _redoAction, _undoEditorAction, _redoEditorAction;
    private static float s_MaxBufferSize = 25;

    private static readonly LinkedList<ICommand> s_UndoBuffer = new LinkedList<ICommand>();
    private static readonly Stack<ICommand> s_RedoBuffer = new Stack<ICommand>();

    private void OnEnable()
    {
#if UNITY_EDITOR
        _undoEditorAction.action.performed += UndoCommand;
        _redoEditorAction.action.performed += RedoCommand;
#else
        _undoAction.action.performed += UndoCommand;
        _redoAction.action.performed += RedoCommand;
#endif
    }

    public static void ExecuteCommand(ICommand command)
    {
        command.Execute();

        s_UndoBuffer.AddLast(command);
        while(s_UndoBuffer.Count > s_MaxBufferSize)
            s_UndoBuffer.RemoveFirst();

        if(s_RedoBuffer.Count > 0)
            s_RedoBuffer.Clear();
    }

    public static void UndoCommand()
    {
        if (s_UndoBuffer.Count > 0)
        {
            var command = s_UndoBuffer.Last.Value;
            command.Undo();
            s_UndoBuffer.RemoveLast();
            s_RedoBuffer.Push(command);
        }
    }

    public static void UndoCommand(InputAction.CallbackContext context) => UndoCommand();

    public static void RedoCommand()
    {
        if (s_RedoBuffer.Count > 0)
        {
            var command = s_RedoBuffer.Pop();
            command.Execute();
            s_UndoBuffer.AddLast(command);
        }
    }

    public static void RedoCommand(InputAction.CallbackContext context) => RedoCommand();

    private void OnDisable()
    {
#if UNITY_EDITOR
        _undoEditorAction.action.performed -= UndoCommand;
        _redoEditorAction.action.performed -= RedoCommand;
#else
        _undoAction.action.performed -= UndoCommand;
        _redoAction.action.performed -= RedoCommand;
#endif
    }
}
