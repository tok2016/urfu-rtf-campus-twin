using UnityEngine;

public class SceneTransform : ITransformable
{
    private readonly Transform _transform;
    public SceneObject Object { get; private set; }
    private readonly Binding _binding;


    public Vector3 Position => _transform.position;
    public Quaternion Rotation => _transform.rotation;
    public float Scale => _transform.localScale.x;


    private Vector3 _prevPosition;
    private Quaternion _prevRotation;
    private Vector3 _prevScale;
    private readonly Vector3 _startScale;


    public SceneTransform(Transform transform, SceneObject sceneObject, Binding binding)
    {
        Object = sceneObject;
        _transform = transform;
        _binding = binding;

        _startScale = transform.localScale;

        Object.Enabled += Enable;
        Object.Disabled += Disable;
    }

    public void Enable()
    {
        _prevScale = _transform.localScale;
        _prevPosition = _transform.position;
        _prevRotation = _transform.rotation;

        Object.CheckStability();
    }

    public void Disable() { }

    /// <summary>
    /// Совершает действия, когда объект перестаёт трансформироваться.
    /// </summary>
    public void OnHandleStop()
    {
        if (!Object.IsStable)
        {
            _transform.position = _prevPosition;
            _transform.rotation = _prevRotation;
            _transform.localScale = _prevScale;
        }
        else
        {
            var command = FormTransformCommand();
            CommandBuffer.ExecuteCommand(command);
        }

        _binding.OnHandleStop();
    }

    /// <summary>
    /// Перемещает объект на переданную позицию.
    /// </summary>
    /// <param name="targetPosition">Позиция, на которую нужно переместить объект.</param>
    public void MoveTo(Vector3 targetPosition)
    {
        _transform.position = targetPosition;
        Object.CheckStability();
    }

    /// <summary>
    /// Поворачивает объект к переданному углу.
    /// </summary>
    /// <param name="eulerAngles">Угол, к которому нужно повернуть объект.</param>
    public void RotateTo(Vector3 eulerAngles)
    {
        _transform.rotation = Quaternion.Euler(eulerAngles);
        Object.CheckStability();
    }

    /// <summary>
    /// Масштабирует объект в переданное число раз.
    /// </summary>
    /// <param name="mult">Во солько раз нужно увеличить объект.</param>
    public void ScaleTo(float mult)
    {
        _transform.localScale = Vector3.one * Mathf.Clamp(mult, Constants.Instance.MinObjectScale, Constants.Instance.MaxObjectScale);
        Object.CheckStability();
    }

    /// <summary>
    /// Масштабирует объект в заданное значение.
    /// </summary>
    /// <param name="targetScale">Целевой размер объекта.</param>
    public void ScaleTo(Vector3 targetScale)
    {
        //RealtimeTransformHandle при изменении масштаба вдоль одной оси сохраняет первоначальне значения масштаба других осей.
        var scaleDiff = new Vector3(
            targetScale.x / _prevScale.x,
            targetScale.y / _prevScale.y,
            targetScale.z / _prevScale.z);

        var scaleDiffMult = Mathf.Max(scaleDiff.x, scaleDiff.y, scaleDiff.z);
        if (scaleDiffMult == 1)
            scaleDiffMult = Mathf.Min(scaleDiff.x, scaleDiff.y, scaleDiff.z);

        _transform.localScale = new Vector3(
            ClampAxisScale(targetScale.x * scaleDiffMult / scaleDiff.x, _startScale.x),
            ClampAxisScale(targetScale.y * scaleDiffMult / scaleDiff.y, _startScale.y),
            ClampAxisScale(targetScale.z * scaleDiffMult / scaleDiff.z, _startScale.z)
        );

        Object.CheckStability();
    }

    /// <summary>
    /// Вычисляет случайную позицию рядом с объектом на той же поверхности.
    /// </summary>
    /// <param name="direction">
    /// Направление от центра объекта в двумерной плоскость.
    /// Определяет, в какую сторону от центра объекта найти точку.
    /// </param>
    /// <returns>Случайная позиция рядом с объектом на той же поверхности.</returns>
    public Vector3 GetNeighbourPosition(Vector2 direction)
    {
        var bindingSize = _binding.WorldScale;
        var localPosition = new Vector3(bindingSize.x * direction.x, 0, bindingSize.z * direction.y);

        return _transform.TransformPoint(localPosition);
    }


    public Command FormTransformCommand()
    {
        var bindingCommand = _binding.FormTransformCommand();

        var prevTransform = new TransformValue(
            _prevPosition,
            _transform.localPosition,
            _prevRotation,
            _transform.localRotation,
            _prevScale
        );

        var targetTransform = new TransformValue(_transform);

        var command = new TransformCommand(this, prevTransform, targetTransform);

        bindingCommand.Executed += command.Execute;
        bindingCommand.Undone += command.Undo;

        return bindingCommand;
    }

    public void SetTransformValue(TransformValue transformValue)
    {
        _transform.position = transformValue.position;
        _transform.rotation = transformValue.rotation;
        _transform.localScale = transformValue.localScale;

        _prevPosition = _transform.position;
        _prevRotation = _transform.rotation;
        _prevScale = _transform.localScale;

        Object.CheckStability();
    }

    /// <summary>
    /// Ограничивает размер измерения размера объекта.
    /// </summary>
    /// <param name="axisScale">Значение размера измерения / оси размера.</param>
    /// <param name="startAxisScale">Изначальное значение размера измерения / оси размера.</param>
    /// <returns></returns>
    private float ClampAxisScale(float axisScale, float startAxisScale) => Mathf.Clamp(
            axisScale,
            startAxisScale * Constants.Instance.MinObjectScale,
            startAxisScale * Constants.Instance.MaxObjectScale
        );
}
