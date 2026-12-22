using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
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
/// Компонент для привязки объекта к поверхности.
/// Объект размещается на поверхности так, чтобы его нижняя грань была параллельной плоскости поверхности и касалась её.
/// </summary>
public class Binding : ITransformable
{
    public event Action<Vector3> Moving;
    public event Action<Quaternion> Rotating;
    public event Action<float> Scaling;
    public event Action<LayerMask> SurfaceLayersChnaged;
    public event Action<Vector3, Quaternion> Binded;


    private readonly Transform _transform;
    private readonly Transform _objectToBind;
    private readonly Transform _model;


    private readonly SceneObject _object;
    public SceneObject Object => _object;
    private readonly BoxCollider _collider;


    /// <value>
    /// Стабильность привязки.
    /// Если объект с чем-то пересекается или под ним относительно локального пространства нет поверхности, привязка нестабильна. 
    /// </value>
    public bool IsStable => IsBindingStable();


    private LayerMask _surfaceLayers;

    /// <value>
    /// Слои поверхностей, на который объект может быть размещён.
    /// </value>
    public LayerMask SurfaceLayers
    {
        get => _surfaceLayers;
        set
        {
            _surfaceLayers = value;
            SurfaceLayersChnaged?.Invoke(value);
            Object.CheckStability();
        }
    }
    private Surface _surface;


    /// <value>Локальное положение привязки.</value>
    public Vector3 Position
    {
        get => _transform.localPosition;
        private set
        {
            _transform.localPosition = value;
            Moving?.Invoke(value);
        }
    }

    /// <value>Локальное вращение привязки.</value>
    public Quaternion Rotation
    {
        get => _transform.localRotation;
        private set
        {
            _transform.localRotation = value;
            Rotating?.Invoke(value);
        }
    }

    /// <value>Локальный размер привязки.</value>
    public float Scale
    {
        get => _transform.localScale.x;
        private set
        {
            var clamped = Mathf.Clamp(value, Constants.Instance.MinObjectScale, Constants.Instance.MaxObjectScale);
            _transform.localScale = Vector3.one * clamped;
        }
    }

    /// <value>Глобальный размер модели.</value>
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


    private Vector3 _startModelScale;
    private Vector3 _prevModelPosition, _prevScale;
    private Quaternion _prevRotation;
    private Vector3? _prevTarget;

    public Binding(Transform transform, Transform objectToBind, Transform model, BoxCollider collider, SceneObject sceneObject, LayerMask surfaceLayers)
    {
        _transform = transform;
        _objectToBind = objectToBind;
        _model = model;
        _collider = collider;
        _object = sceneObject;
        _surfaceLayers = surfaceLayers;

        Object.Enabled += OnEnable;
        Object.Disabled += OnDisable;
        Object.Selected += OnSelect;
    }

    public System.Collections.IEnumerator AdjustCollider(Transform model)
    {
        var tempCollider = model.AddComponent<BoxCollider>();
        yield return new WaitForSeconds(0.5f);
        _collider.size = tempCollider.bounds.size;
        _collider.center = _model.localPosition;

        _startModelScale = tempCollider.bounds.size;

        tempCollider.enabled = false;
        GameObject.Destroy(tempCollider);

        Object.CheckStability();
    }

    public void OnEnable()
    {
        _prevModelPosition = _model != null ? _model.localPosition : Vector3.zero;
        _prevRotation = _transform.localRotation;
        _prevScale = _transform.localScale;
    }

    public void OnDisable() { }

    public void MoveTo(Vector3 targetPosition)
    {
        Position = targetPosition;
        Object.CheckStability();
    }

    public void RotateTo(Vector3 eulerAngles)
    {
        Rotation = Quaternion.Euler(eulerAngles);
        AdjustPosition();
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

        Scaling?.Invoke(_transform.localScale.x);
        Object.CheckStability();
    }

    public void ScaleTo(float scaleMult)
    {
        Scale = scaleMult;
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

        Binded?.Invoke(_objectToBind.position, _objectToBind.rotation);
        Object.CheckStability();
    }

    public void Stop()
    {
        _prevTarget = null;

        if (!Object.IsStable)
        {
            Rotation = _prevRotation;
            if (_model) 
            {
                _model.localPosition = _prevModelPosition;
                _collider.center = _model.localPosition;
            }
        }
        else
        {
            _prevRotation = _transform.localRotation;
            _prevModelPosition = _model?.localPosition ?? Vector3.zero;
        }

        Object.CheckStability();
    }

    public void OnSelect()
    {
        _prevTarget = null;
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
            Rotation,
            _transform.localScale
        );

        return new TransformCommand(this, prevTransform, targetTransform);
    }

    public void SetTransformValue(TransformValue transformValue)
    {
        Rotation = transformValue.localRotation;

        if (_model != null)
        {
            _model.localPosition = transformValue.localPosition;
            _collider.center = _model.localPosition;
        }

        _prevRotation = Rotation;
        _prevModelPosition = _model?.localPosition ?? Vector3.zero;
    }

    /// <summary>
    /// Ищет под объектом относительно локального пространства подходящую поверхность.
    /// </summary>
    /// <returns>Поверхность под объектом.</returns>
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
            SurfaceLayers
        );

        return new Surface(wallBoxHit.normal, wallBoxHit.transform);
    }

    /// <summary>
    /// Проверяет пересечение объекта-привязки с другими объектами.
    /// </summary>
    /// <returns>True, если пересечение произошло хотя бы с одним объектом, кроме текущей поверхности и самого объекта.</returns>
    private bool CheckIntersection()
    {
        if (_surface.transform == null || !_collider)
            return true;

        var objectsHits = Physics.OverlapBox(
            _transform.TransformPoint(_collider.center),
            WorldScale / 2,
            _transform.rotation,
            Constants.Instance.ObjectsIntersectionLayers);

        return objectsHits.Any(hit =>
            hit.transform != _surface.transform && hit.transform != _transform);
    }


    /// <summary>
    /// Проверяет стабильность объекта-привязки.
    /// </summary>
    /// <returns>True, если объект ни с чем не пересекается и стоит на поверхности.</returns>
    public bool IsBindingStable()
    {
        _surface = GetNearestSurface();
        return _surface.transform != null && !CheckIntersection();
    }

    /// <summary>
    /// Меняет локальное положение модели внутри так, чтобы её нижняя граница находилась на поверхности.
    /// </summary>
    public void AdjustPosition()
    {
        if (!_model) return;

        var extents = _startModelScale / 2;
        var localNormal = _transform.InverseTransformDirection(_surface.normal);

        _model.localPosition = new Vector3(
            extents.x * localNormal.x,
            extents.y * localNormal.y,
            extents.z * localNormal.z
        );

        _collider.center = _model.localPosition;
    }

    public Vector3 GetNeighbourPosition(Vector2 direction)
    {
        var localPosition = new Vector3(WorldScale.x * direction.x, 0, WorldScale.z * direction.y);
        return _transform.TransformPoint(localPosition);
    }

    public void Drag(Vector2 screenPosition)
    {
        throw new NotImplementedException();
    }

    public void PlaceAt(Vector2 screenPosition)
    {
        throw new NotImplementedException();
    }
}
