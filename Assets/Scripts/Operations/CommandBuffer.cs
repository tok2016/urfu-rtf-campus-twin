using System;
using System.Collections.Generic;
using System.Diagnostics;

/// <summary>
/// Буфер команд действий, отменяющий и возвращающий их.
/// Состоит из двух структур: буфера отмены и буфера возврата.
/// </summary>
public static class CommandBuffer
{
    private readonly static float s_MaxBufferSize = 25;

    private static readonly LinkedList<Command> s_UndoBuffer = new LinkedList<Command>();
    private static readonly Stack<Command> s_RedoBuffer = new Stack<Command>();

    public static event Action CommandExecuted, CommandUndone, CommandRedone;
    public static event Action UndoBufferCleared, RedoBufferCleared;

    /// <summary>
    /// Выполняет переданную команду и вносит её в буфер отмены. Буфер возврата очищается.
    /// </summary>
    /// <param name="command"></param>
    public static void ExecuteCommand(Command command)
    {
        command.Execute();

        s_UndoBuffer.AddLast(command);

        //Удаляет первые команды при переполнении буфера отмены.
        while (s_UndoBuffer.Count > s_MaxBufferSize)
        {
            var firstCommand = s_UndoBuffer.First.Value;
            firstCommand.OnDelete();
            s_UndoBuffer.RemoveFirst();
        }

        CommandExecuted?.Invoke();
        ClearRedoBuffer();
    }

    /// <summary>
    /// Отменяет последнюю команду, удаляя её из буфера отмены и добавляя в буфер возврата.
    /// </summary>
    public static void UndoCommand()
    {
        if (s_UndoBuffer.Count > 0)
        {
            var command = s_UndoBuffer.Last.Value;
            command.Undo();
            s_UndoBuffer.RemoveLast();
            s_RedoBuffer.Push(command);

            CommandUndone?.Invoke();

            if (s_UndoBuffer.Count == 0)
                UndoBufferCleared?.Invoke();
        }
    }

    /// <summary>
    /// Повторно выполняет команду, удаляя её из буфера возврата и добавляя в буфер отмены.
    /// </summary>
    public static void RedoCommand()
    {
        if (s_RedoBuffer.Count > 0)
        {
            var command = s_RedoBuffer.Pop();
            command.Execute();
            s_UndoBuffer.AddLast(command);

            CommandRedone?.Invoke();

            if(s_RedoBuffer.Count == 0)
                RedoBufferCleared?.Invoke();
        }
    }

    /// <summary>
    /// Очищает весь буфер команд.
    /// </summary>
    public static void ClearBuffer()
    {
        while(s_UndoBuffer.Count > 0)
        {
            var lastCommand = s_UndoBuffer.Last.Value;
            lastCommand.OnDelete();
            s_UndoBuffer.RemoveLast();
        }

        UndoBufferCleared?.Invoke();
        ClearRedoBuffer();
    }

    /// <summary>
    /// Очищает буфер возврата.
    /// </summary>
    private static void ClearRedoBuffer()
    {
        while (s_RedoBuffer.Count > 0)
        {
            var command = s_RedoBuffer.Pop();
            command.OnDelete();
        }

        RedoBufferCleared?.Invoke();
    }
}
