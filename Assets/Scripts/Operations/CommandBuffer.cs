using System.Collections.Generic;

public static class CommandBuffer
{
    private readonly static float s_MaxBufferSize = 25;

    private static readonly LinkedList<Command> s_UndoBuffer = new LinkedList<Command>();
    private static readonly Stack<Command> s_RedoBuffer = new Stack<Command>();

    public static void ExecuteCommand(Command command)
    {
        command.Execute();

        s_UndoBuffer.AddLast(command);
        while (s_UndoBuffer.Count > s_MaxBufferSize)
        {
            var firstCommand = s_UndoBuffer.First.Value;
            firstCommand.OnDelete();
            s_UndoBuffer.RemoveFirst();
        }

        ClearRedoBuffer();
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

    public static void RedoCommand()
    {
        if (s_RedoBuffer.Count > 0)
        {
            var command = s_RedoBuffer.Pop();
            command.Execute();
            s_UndoBuffer.AddLast(command);
        }
    }

    public static void ClearBuffer()
    {
        while(s_UndoBuffer.Count > 0)
        {
            var lastCommand = s_UndoBuffer.Last.Value;
            lastCommand.OnDelete();
            s_UndoBuffer.RemoveLast();
        }

        ClearRedoBuffer();
    }

    private static void ClearRedoBuffer()
    {
        while (s_RedoBuffer.Count > 0)
        {
            var command = s_RedoBuffer.Pop();
            command.OnDelete();
        }
    }
}
