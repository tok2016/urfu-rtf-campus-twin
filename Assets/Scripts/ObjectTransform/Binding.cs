using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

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

public class Binding : ITransformable
{
    private readonly Transform _transform;
    private readonly Transform _objectToBind;
    private readonly Transform _model;


    private readonly SceneObject _object;
    public SceneObject Object => _object;
    private readonly BoxCollider _collider;


    private LayerMask _surfaceLayers;
    public LayerMask SurfaceLayers
    {
        get => _surfaceLayers;
        set
        {
            _surfaceLayers = value;
            Object.CheckStability();
        }
    }
    private Surface _surface;


    public Vector3 Position => _transform.localPosition;
    public Quaternion Rotation => _transform.localRotation;
    public float Scale => _transform.localScale.x;
    public Vector3 WorldScale
    {
        get
        {
            var parentScale = _objectToBind != null ? _objectToBind.localScale : Vector3.one;
            return new Vector3(_startModelScale.x * parentScale.x,
                _startModelScale.y * parentScale.y,
                _startModelScale.z * parentScale.z
            );
        }
    }


    private readonly Vector3 _startModelScale;
    private Vector3 _prevModelPosition, _prevScale;
    private Quaternion _prevRotation;
    private Vector3? _prevTarget;

    public Binding(Transform transform, Transform objectToBind, Transform model, BoxCollider collider, SceneObject sceneObject)
    {
        _transform = transform;
        _objectToBind = objectToBind;
        _model = model;
        _collider = collider;
        _object = sceneObject;

        _startModelScale = collider.bounds.size;

        Object.Enabled += Enable;
        Object.Disabled += Disable;
    }

    public void Enable()
    {
        _prevModelPosition = _model != null ? _model.localPosition : Vector3.zero;
        _prevRotation = _transform.localRotation;
        _prevScale = _transform.localScale;
    }

    public void Disable() { }

    public void MoveTo(Vector3 targetPosition)
    {
        _transform.localPosition = targetPosition;
        Object.CheckStability();
    }

    public void RotateTo(Vector3 eulerAngles)
    {
        _transform.localRotation = Quaternion.Euler(eulerAngles);
        Object.CheckStability();
    }

    public void ScaleTo(Vector3 targetScale)
    {
        var scaleDiff = new Vector3(
            targetScale.x / _prevScale.x,
            targetScale.y / _prevScale.y,
            targetScale.z / _prevScale.z);

        var scaleDiffMult = Mathf.Max(scaleDiff.x, scaleDiff.y, scaleDiff.z);
        if (scaleDiffMult == 1)
            scaleDiffMult = Mathf.Min(scaleDiff.x, scaleDiff.y, scaleDiff.z);

        _transform.localScale = new Vector3(
            Mathf.Clamp(targetScale.x * scaleDiffMult / scaleDiff.x, Constants.Instance.MinObjectScale, Constants.Instance.MaxObjectScale),
            Mathf.Clamp(targetScale.y * scaleDiffMult / scaleDiff.y, Constants.Instance.MinObjectScale, Constants.Instance.MaxObjectScale),
            Mathf.Clamp(targetScale.z * scaleDiffMult / scaleDiff.z, Constants.Instance.MinObjectScale, Constants.Instance.MaxObjectScale)
        );

        Object.CheckStability();
    }

    public void ScaleTo(float scaleMult)
    {
        _transform.localScale = Vector3.one * Mathf.Clamp(scaleMult, Constants.Instance.MinObjectScale, Constants.Instance.MaxObjectScale);
        Object.CheckStability();
    }

    /// <summary>
    /// Размещает объект в указанной точке переданной поверхности.
    /// Поворачивает объект так, чтобы он прикрепился нижней гранью к поверхности.
    /// </summary>
    /// <param name="target">Точка размещения объекта на поверхности.</param>
    /// <param name="surface">Поверхность, на которую нужно разместить объект.</param>
    public void Bind(Vector3 target, Surface surface)
    {
        Vector3 forward = Vector3.ProjectOnPlane(_objectToBind.forward, surface.normal);
        if (forward.sqrMagnitude < 0.001f)
            forward = Vector3.ProjectOnPlane(_objectToBind.right, surface.normal);

        _objectToBind.rotation = Quaternion.LookRotation(forward, surface.normal);

        var worldDiff = target - (_prevTarget ?? target);
        var localDiff = _objectToBind.InverseTransformDirection(worldDiff);
        localDiff.y = 0;

        _objectToBind.Translate(localDiff, Space.Self);

        var currentToTarget = _objectToBind.position - target;
        var offset = Vector3.ProjectOnPlane(currentToTarget, surface.normal);
        _objectToBind.position = target + offset;

        _prevTarget = target;
        _surface = surface;

        Object.CheckStability();
    }

    public void OnHandleStop()
    {
        _prevTarget = null;

        if (!Object.IsStable)
        {
            _transform.localRotation = _prevRotation;
            if (_model) _model.localPosition = _prevModelPosition;
        }
        else
        {
            _prevRotation = _transform.localRotation;
            _prevModelPosition = _model?.localPosition ?? Vector3.zero;
        }

        Object.CheckStability();
    }

    public Command FormTransformCommand()
    {
        var prevTransform = new TransformValue(
            _transform.position,
            _prevModelPosition,
            _transform.rotation,
            _prevRotation,
            _transform.localScale
        );

        var targetTransform = new TransformValue(
            _transform.position,
            _model?.localPosition ?? _prevModelPosition,
            _transform.rotation,
            _transform.localRotation,
            _transform.localScale
        );

        return new TransformCommand(this, prevTransform, targetTransform);
    }

    public void SetTransformValue(TransformValue transformValue)
    {
        _transform.localRotation = transformValue.localRotation;

        if (_model != null)
        {
            _model.localPosition = transformValue.localPosition;
            _collider.center = _model.localPosition;
        }

        _prevRotation = _transform.localRotation;
        _prevModelPosition = _model?.localPosition ?? Vector3.zero;
    }

    private Surface GetNearestSurface()
    {
        if (!_objectToBind || !_collider)
            return new Surface(Vector3.zero, null);

        var center = _transform.TransformPoint(_collider.center);
        var dir = -_objectToBind.up;

        Physics.Raycast(
            center,
            dir,
            out RaycastHit wallBoxHit,
            _startModelScale.y * _objectToBind.localScale.y,
            SurfaceLayers);

        return new Surface(wallBoxHit.normal, wallBoxHit.transform);
    }

    private bool CheckIntersection()
    {
        if (_surface.transform == null || !_collider)
            return true;

        var objectsHits = Physics.OverlapBox(
            _collider.bounds.center,
            WorldScale / 2,
            _transform.rotation,
            Constants.Instance.ObjectsIntersectionLayers);

        return objectsHits.Any(hit =>
            hit.transform != _surface.transform && hit.transform != _transform);
    }

    public bool IsStable()
    {
        AdjustPosition();
        _surface = GetNearestSurface();

        return _surface.transform != null && !CheckIntersection();
    }

    /// <summary>
    /// Меняет локальное положение объекта внутри так, чтобы его нижняя граница находилась на поверхности.
    /// </summary>
    public void AdjustPosition()
    {
        if (!_model) return;
        else if (_surface.normal.magnitude == 0)
            _surface = GetNearestSurface();

        var extents = _startModelScale / 2;
        var localNormal = _transform.InverseTransformDirection(_surface.normal);

        _model.localPosition = new Vector3(
            extents.x * localNormal.x,
            extents.y * localNormal.y,
            extents.z * localNormal.z);

        _collider.center = _model.localPosition;
    }
}
