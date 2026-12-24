/// <summary>
/// Команда для управления действием трансформации объекта.
/// </summary>
public class TransformCommand : Command
{
    private ITransformable _objectToTransform;
    private TransformValue _prevTransform, _targetTransform;

    public TransformCommand(ITransformable objectToTransform, TransformValue prevTransformValue, TransformValue targetTransformValue)
    {
        _objectToTransform = objectToTransform;
        _prevTransform = prevTransformValue;
        _targetTransform = targetTransformValue;
    }

    /// <summary>
    /// Применяет новые позицию, вращение и размер.
    /// </summary>
    public override void Execute()
    {
        _objectToTransform.SetTransformValue(_targetTransform);
        base.Execute();
    }

    /// <summary>
    /// Возвращает предыдущие позицию, вращение и размер.
    /// </summary>
    public override void Undo()
    {
        _objectToTransform.SetTransformValue(_prevTransform);
        base.Undo();
    }
}
