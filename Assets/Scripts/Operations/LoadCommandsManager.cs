using System;
using System.Collections.Generic;
using UnityEngine;

public static class LoadCommandsManager
{
    private static readonly Queue<LoadCommand> s_Commands = new();
    public static LoadCommand Current {  get; private set; }

    public static event Action Finished;

    private static bool _isBusy;
    public static bool IsBusy
    {
        get => _isBusy;
        set
        {
            _isBusy = value;
            if (!value)
                ExecuteNext();
        }
    }

    public static void AddCommand(LoadCommand command)
    {
        s_Commands.Enqueue(command);
        if (!IsBusy) ExecuteNext();
    }

    private static void ExecuteNext()
    {
        if (s_Commands.Count > 0)
        {
            IsBusy = true;
            var command = s_Commands.Dequeue();
            Current = command;
            command.Execute();
        }
        else
            Finished?.Invoke();
    }
}
