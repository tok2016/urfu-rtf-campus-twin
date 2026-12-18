using System;
using UnityEngine;

public class SceneTransform : ITransformable
{
    public event Action<Vector3> Moving;
    public event Action<Quaternion> Rotating;
    public event Action<float> Scaling;


    private readonly Transform _transform;
    public SceneObject Object { get; private set; }
    private readonly Binding _binding;


    public Vector3 Position
    {
        get => _transform.position;
        private set
        {
            _transform.position = value;
            Moving?.Invoke(value);
        }
    }

    public Quaternion Rotation
    {
        get => _transform.rotation;
        private set
        {
            _transform.rotation = value;
            Rotating?.Invoke(value);
        }
    }

    public float Scale
    {
        get => _transform.localScale.x;
        private set
        {
            var clamped = Mathf.Clamp(value, Constants.Instance.MinObjectScale, Constants.Instance.MaxObjectScale);
            _transform.localScale = Vector3.one * clamped;
            Scaling?.Invoke(clamped);
        }
    }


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

        _binding.Binded += OnBind;

        Object.CheckStability(true);
    }

    public void Disable() 
    {
        _binding.Binded -= OnBind;
    }

    public void OnBind(Vector3 position, Quaternion rotating)
    {
        Moving?.Invoke(position);
        Rotating?.Invoke(rotating);
    }

    /// <summary>
    /// Совершает действия, когда объект перестаёт трансформироваться.
    /// </summary>
    public void OnHandleStop()
    {
        if (!Object.IsStable)
        {
            Position = _prevPosition;
            Rotation = _prevRotation;
            _transform.localScale = _prevScale;
            Scaling?.Invoke(_transform.localScale.x);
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
        Position = targetPosition;
        Object.CheckStability(true);
    }

    /// <summary>
    /// Поворачивает объект к переданному углу.
    /// </summary>
    /// <param name="eulerAngles">Угол, к которому нужно повернуть объект.</param>
    public void RotateTo(Vector3 eulerAngles)
    {
        Rotation = Quaternion.Euler(eulerAngles);
        Object.CheckStability(false);
    }

    public void RotateLocaly(Vector3 eulerAngles)
    {
        _transform.Rotate(eulerAngles, Space.Self);
        Rotation = _transform.rotation;
        Object.CheckStability(false);
    }

    /// <summary>
    /// Масштабирует объект в переданное число раз.
    /// </summary>
    /// <param name="mult">Во солько раз нужно увеличить объект.</param>
    public void ScaleTo(float mult)
    {
        Scale = mult;
        Object.CheckStability(false);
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

        Scaling?.Invoke(_transform.localScale.x);
        Object.CheckStability(false);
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
        Position = transformValue.position;
        Rotation = transformValue.rotation;

        _transform.localScale = transformValue.localScale;
        Scaling?.Invoke(_transform.localScale.x);

        _prevPosition = _transform.position;
        _prevRotation = _transform.rotation;
        _prevScale = _transform.localScale;

        Object.CheckStability(true);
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
