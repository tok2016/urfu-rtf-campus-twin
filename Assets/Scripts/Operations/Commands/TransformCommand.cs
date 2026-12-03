public class TransformCommand : Command
{
    private IHandleable _objectToTransform;
    private TransformValue _prevTransform, _targetTransform;

    public TransformCommand(IHandleable objectToTransform, TransformValue prevTransformValue, TransformValue targetTransformValue)
    {
        _objectToTransform = objectToTransform;
        _prevTransform = prevTransformValue;
        _targetTransform = targetTransformValue;
    }

    public override void Execute()
    {
        _objectToTransform.SetTransformValue(_targetTransform);
        base.Execute();
    }

    public override void Undo()
    {
        _objectToTransform.SetTransformValue(_prevTransform);
        base.Undo();
    }
}
