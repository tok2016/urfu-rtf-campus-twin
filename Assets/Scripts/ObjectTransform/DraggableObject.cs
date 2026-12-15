using System;
using System.Linq;
using UnityEngine;

/// <summary>
/// Представляет поверхность (плоскость) с нормалью и Transform.
/// </summary>
public struct Surface
{
    public Surface(Vector3 normal, Transform transform)
    {
        this.normal = normal;
        this.transform = transform;
    }

    public Vector3 normal;
    public Transform transform;
}

/// <summary>
/// Представляет объект, который можно перетаскивать и трансформировать.
/// </summary>
public class DraggableObject : MonoBehaviour, IDraggable
{
    private Material[] _materials;

    [SerializeField] private LayerMask _surfaceLayers;

    public LayerMask SurfaceLayers
    {
        get
        {
            return _surfaceLayers;
        }
        set
        {
            _surfaceLayers = value;
            CheckStability();
        }
    }

    [SerializeField] private BindableObject _binding;
    private Surface _surface;

    private Vector3? _prevTarget;
    private Vector3 _startScale;
    private Vector3 _prevScale, _prevPosition;
    private Quaternion _prevRotation;

    private bool _isStable = false;
    public bool IsStable
    {
        get
        {
            return _isStable;
        }
        private set
        {
            _isStable = value;
            foreach (var material in _materials)
                material.SetColor("_EmissionColor", value ? Color.black : Constants.Instance.ObjectWarningHighlight);
        }
    }

    public Transform Transform => transform;

    public ITransformable ObjectToTransform => this;
    public IDraggable ObjectToDrag => this;

    public string Name
    {
        get
        {
            return gameObject.name;
        }
        set
        {
            gameObject.name = value;
        }
    }

    //Нужна ссылка на модель.
    public GameObject Asset => gameObject;

    public event Action<Vector3> Moving;
    public event Action<Vector3> Rotating;
    public event Action<Vector3> RotatingInner;
    public event Action<float> Scaling;

    private void Awake()
    {
        Initialize(_binding);
    }

    private void Start()
    {
        _surface = new Surface(Vector3.zero, null);
        _startScale = transform.localScale;

        CheckStability();
    }

    public void Initialize(BindableObject bindable)
    {
        _binding = bindable;
        var renderers = GetComponentsInChildren<MeshRenderer>();
        _materials = renderers.Select(x => x.material).ToArray();
    }

    private void OnEnable()
    {
        _prevScale = transform.localScale;
        _prevPosition = transform.position;
        _prevRotation = transform.rotation;

        CheckStability();
    }

    /// <summary>
    /// Размещает объект в указанной точке переданной поверхности.
    /// Поворачивает объект так, чтобы он прикрепился нижней гранью к поверхности.
    /// </summary>
    /// <param name="target">Точка размещения объекта на поверхности.</param>
    /// <param name="surface">Поверхность, на которую нужно разместить объект.</param>
    public void Drag(Vector3 target, Surface surface)
    {
        Vector3 forward = Vector3.ProjectOnPlane(transform.forward, surface.normal);
        if (forward.sqrMagnitude < 0.001f)
            forward = Vector3.ProjectOnPlane(transform.right, surface.normal);

        transform.rotation = Quaternion.LookRotation(forward, surface.normal);

        var worldDiff = target - (_prevTarget ?? target);
        var localDiff = transform.InverseTransformDirection(worldDiff);
        localDiff.y = 0;

        transform.Translate(localDiff, Space.Self);

        var currentToTarget = transform.position - target;
        var offset = Vector3.ProjectOnPlane(currentToTarget, surface.normal);
        transform.position = target + offset;

        _prevTarget = target;
        _surface = surface;

        IsStable = !_binding.CheckIntersection(_surface, transform.localScale);
    }

    public void OnDragStop()
    {
        _prevTarget = null;
    }

    /// <summary>
    /// Отменяет трансформацию, если объект был отпущен, когда он пересекается с другими или не размещён на поверхности.
    /// </summary>
    public void OnTransformStop()
    {
        OnDragStop();

        if (!IsStable)
        {
            transform.position = _prevPosition;
            transform.rotation = _prevRotation;
            transform.localScale = _prevScale;
        }
        else
        {
            var command = FormTransformCommand();
            CommandBuffer.ExecuteCommand(command);
        }

        _binding.OnRelease(IsStable);
        IsStable = !_binding.CheckIntersection(_surface, transform.localScale);
    }

    public void OnSelect()
    {
        CheckStability();
    }

    public void MoveTo(Vector3 targetPosition)
    {
        transform.position = targetPosition;
        CheckStability();
    }

    /// <summary>
    /// Проверяет при перемещении, есть ли под объектом (в локальном пространстве) поверхность и пересекается ли он с другими.
    /// </summary>
    public void OnMove()
    {
        CheckStability();
    }

    public void RotateTo(Vector3 eulerAngles)
    {
        transform.rotation = Quaternion.Euler(eulerAngles);
        IsStable = !_binding.CheckIntersection(_surface, transform.localScale);
    }

    public void RotateInnerTo(Vector3 eulerAngles)
    {
        _binding.RotateTo(eulerAngles, _surface.normal);
        IsStable = !_binding.CheckIntersection(_surface, transform.localScale);
    }

    /// <summary>
    /// Вращает дочерний объект и проверяет пересечение с другими при вращении.
    /// </summary>
    public void OnRotate()
    {
        _binding.AdjustPosition(_surface.normal);
        IsStable = !_binding.CheckIntersection(_surface, transform.localScale);
    }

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

        transform.localScale = new Vector3(
            ClampAxisScale(targetScale.x * scaleDiffMult / scaleDiff.x, _startScale.x),
            ClampAxisScale(targetScale.y * scaleDiffMult / scaleDiff.y, _startScale.y),
            ClampAxisScale(targetScale.z * scaleDiffMult / scaleDiff.z, _startScale.z)
        );

        IsStable = !_binding.CheckIntersection(_surface, transform.localScale);
    }

    public void ScaleTo(float mult)
    {
        transform.localScale = Vector3.one * Mathf.Clamp(mult, Constants.Instance.MinObjectScale, Constants.Instance.MaxObjectScale);

        IsStable = !_binding.CheckIntersection(_surface, transform.localScale);
    }

    /// <summary>
    /// Пропорционально увеличивает все измерения объекта при увеличении одной из них. Проверяет пересечение с другими объектами.
    /// </summary>
    public void OnScale()
    {
        //RealtimeTransformHandle при изменении масштаба вдоль одной оси сохраняет первоначальне значения масштаба других осей.
        var scaleDiff = new Vector3(
            transform.localScale.x / _prevScale.x,
            transform.localScale.y / _prevScale.y,
            transform.localScale.z / _prevScale.z);

        var scaleMult = Mathf.Max(scaleDiff.x, scaleDiff.y, scaleDiff.z);
        if (scaleMult == 1)
            scaleMult = Mathf.Min(scaleDiff.x, scaleDiff.y, scaleDiff.z);

        transform.localScale = new Vector3(
            ClampAxisScale(transform.localScale.x * scaleMult / scaleDiff.x, _startScale.x),
            ClampAxisScale(transform.localScale.y * scaleMult / scaleDiff.y, _startScale.y),
            ClampAxisScale(transform.localScale.z * scaleMult / scaleDiff.z, _startScale.z)
        );

        IsStable = !_binding.CheckIntersection(_surface, transform.localScale);
    }

    public Vector3 GetNeighbourPosition(Vector2 direction)
    {
        var bindingSize = _binding.GetCurrentGlobalScale(transform.localScale);
        var localPosition = new Vector3(bindingSize.x * direction.x, 0, bindingSize.z * direction.y);

        return transform.TransformPoint(localPosition);
    }

    public void SetTransformValue(TransformValue transformValue)
    {
        transform.position = transformValue.position;
        transform.rotation = transformValue.rotation;
        transform.localScale = transformValue.localScale;

        _prevPosition = transform.position;
        _prevRotation = transform.rotation;
        _prevScale = transform.localScale;

        CheckStability();
    }

    public Command FormTransformCommand()
    {
        var bindingCommand = _binding.FormTransformCommand();

        var prevTransform = new TransformValue(
            _prevPosition,
            transform.localPosition,
            _prevRotation,
            transform.localRotation,
            _prevScale
        );

        var targetTransform = new TransformValue(transform);

        var command = new TransformCommand(this, prevTransform, targetTransform);

        bindingCommand.Executed += command.Execute;
        bindingCommand.Undone += command.Undo;

        return bindingCommand;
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

    /// <summary>
    /// Проверяет стабильность положения объекта.
    /// </summary>
    private void CheckStability()
    {
        if (!_binding)
        {
            IsStable = false;
            return;
        }

        Moving?.Invoke(transform.position);
        Rotating?.Invoke(transform.eulerAngles);
        RotatingInner?.Invoke(_binding.Transform.localEulerAngles);
        Scaling?.Invoke(transform.localScale.x);

        var surface = _binding.GetNearestSurface(transform, SurfaceLayers);

        if (surface.transform)
        {
            _surface.normal = surface.normal;
            _surface.transform = surface.transform;
        }
        else
        {
            _surface.normal = Vector3.zero;
            _surface.transform = null;
        }

        IsStable = !_binding.CheckIntersection(surface, transform.localScale);
    }
}
