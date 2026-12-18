using System.Linq;
using UnityEngine;

/// <summary>
/// Представляет объект, способный привязываться к поверхности.
/// </summary>
[RequireComponent(typeof(BoxCollider))]
public class BindableObject : MonoBehaviour, IBindable
{
    private BoxCollider _collider;
    private Quaternion _prevRotation;

    private Transform _child;
    private Vector3 _startChildScale;
    private Vector3 _prevChildPosition;

    public Transform Transform => transform;
    public ITransformable2 ObjectToTransform {  get; private set; }

    public Vector3 Position => transform.localPosition;
    public Quaternion Rotation => transform.localRotation;
    public float Scale => transform.localScale.x;

    private void Awake()
    {
        Initialize(GetComponent<BoxCollider>(), transform.GetComponentInParent<ITransformable2>());
    }

    public void Initialize(BoxCollider collider, ITransformable2 objectToTransform)
    {
        _collider = collider;
        ObjectToTransform = objectToTransform;
        _startChildScale = _collider.bounds.size;
    }

    private void OnEnable()
    {
        _child = transform.GetChild(0);
        _prevRotation = transform.localRotation;
        _prevChildPosition = _child?.localPosition ?? Vector3.zero;
    }

    /// <summary>
    /// Возвращает объекту предыдущее значение угла поворота, если при прикращении вращения он пересекается с другими объектам.
    /// </summary>
    /// <param name="isStable">Стабильно ли положение объекта.</param>
    public void OnRelease(bool isStable)
    {
        if(!isStable)
        {
            transform.localRotation = _prevRotation;
            if(_child) _child.localPosition = _prevChildPosition;
        }
        else
        {
            _prevRotation = transform.localRotation;
            _prevChildPosition = _child?.localPosition ?? Vector3.zero;
        }
    }

    public bool CheckIntersection(Surface surface, Vector3 localScale)
    {
        if (surface.transform == null || !_collider)
            return true;

        var objectsHits = Physics.OverlapBox(
            _collider.bounds.center,
            GetCurrentGlobalScale(localScale) / 2,
            transform.rotation,
            Constants.Instance.ObjectsIntersectionLayers);

        return objectsHits.Any(hit =>
            hit.transform != surface.transform && hit.transform != transform);
    }

    public Surface GetNearestSurface(Transform parent, LayerMask surfaceLayers)
    {
        if (!parent || !_collider)
            return new Surface(Vector3.zero, null);

        RaycastHit wallBoxHit;
        Physics.Raycast(
            transform.TransformPoint(_collider.center), 
            -parent.up, 
            out wallBoxHit,
            _startChildScale.y * parent.localScale.y,
            surfaceLayers);

        return new Surface(wallBoxHit.normal, wallBoxHit.transform);
    }

    public void RotateTo(Vector3 eulerAngles, Vector3 surfaceNormal)
    {
        transform.localRotation = Quaternion.Euler(eulerAngles);
        AdjustPosition(surfaceNormal);
    }

    /// <summary>
    /// Меняет локальное положение объекта внутри так, чтобы его нижняя граница находилась на поверхности.
    /// </summary>
    /// <param name="surfaceNormal">Поверхность, на которой размещён объект.</param>
    public void AdjustPosition(Vector3 surfaceNormal)
    {
        if (!_child) return;

        var extents = _startChildScale / 2;
        var localNormal = transform.InverseTransformDirection(surfaceNormal);

        _child.localPosition = new Vector3(
            extents.x * localNormal.x,
            extents.y * localNormal.y,
            extents.z * localNormal.z);

        _collider.center = _child.localPosition;
    }

    //public void SetTransformValue(TransformValue transformValue)
    //{
    //    transform.localRotation = transformValue.localRotation;

    //    if (_child != null)
    //    {
    //        _child.localPosition = transformValue.localPosition;
    //        _collider.center = _child.localPosition;
    //    }

    //    _prevRotation = transform.localRotation;
    //    _prevChildPosition = _child?.localPosition ?? Vector3.zero;
    //}

    //public Command FormTransformCommand()
    //{
    //    var prevTransform = new TransformValue(
    //        transform.position, 
    //        _prevChildPosition, 
    //        transform.rotation,
    //        _prevRotation, 
    //        transform.localScale
    //    );

    //    var targetTransform = new TransformValue(
    //        transform.position,
    //        _child?.localPosition ?? _prevChildPosition,
    //        transform.rotation,
    //        transform.localRotation,
    //        transform.localScale
    //    );

    //    return new TransformCommand(this, prevTransform, targetTransform);
    //}

    public Vector3 GetCurrentGlobalScale(Vector3 parentLocalScale) =>
        new Vector3(_startChildScale.x * parentLocalScale.x,
            _startChildScale.y * parentLocalScale.y,
            _startChildScale.z * parentLocalScale.z);

    public void ScaleTo(Vector3 targetScale)
    {
        throw new System.NotImplementedException();
    }
}
