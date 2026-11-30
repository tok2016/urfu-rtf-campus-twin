using System;
using UnityEngine;

public class TransformCommand : ICommand
{
    private IHandleable _objectToTransform;
    private TransformValue _prevTransform, _targetTransform;

    public Action Executed, Undone;

    public TransformCommand(IHandleable objectToTransform, TransformValue prevTransformValue, TransformValue targetTransformValue)
    {
        _objectToTransform = objectToTransform;
        _prevTransform = prevTransformValue;
        _targetTransform = targetTransformValue;
    }

    public void Execute()
    {
        _objectToTransform.SetTransformValue(_targetTransform);
        Executed?.Invoke();
    }

    public void Undo()
    {
        _objectToTransform.SetTransformValue(_prevTransform);
        Undone?.Invoke();
    }
}
