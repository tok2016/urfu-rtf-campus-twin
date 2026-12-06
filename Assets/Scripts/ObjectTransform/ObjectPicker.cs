using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class ObjectPicker : MonoBehaviour
{
    [SerializeField] private float _rayMaxDistance = 1000;
    [SerializeField] private float _minShiftToStop = 0.1f;
    private bool _wasHoveredOnHandler = false;

    public static event Action<ITransformable> ObjectSelected;
    public static event Action ObjectReleased;

    [Header("Pick input")]
    [SerializeField] private InputActionReference _selectAction;
    [SerializeField] private InputActionReference _dragAction, _contextAction;
    [SerializeField] private UIPointer _uiPointer;

    [Header("Pick layers")]
    [SerializeField] private LayerMask _handlersMask;

    private Vector2 _startMousePosition;

    private ITransformable _transformable;
    private ITransformable Transformable 
    { 
        get 
        {
            return _transformable;
        }
        
        set 
        {
            _transformable = value;
        } 
    }

    void Update()
    {
        if (IsInteractingWithHandlers()) return;

        CheckSelectDragging();
        CheckSelection();
        CheckSelectionRelease();
    }

    private void OnEnable()
    {
        ObjectBuffer.ObjectPasted += OnObjectPasted;
        ObjectBuffer.ObjectDeleted += OnObjectDeleted;
    }

    /// <summary>
    /// Проверяет, взаимодействует ли игрок с гизмо трансформации.
    /// </summary>
    /// <returns>True, если было наведение на гизмо и его зажатие.</returns>
    private bool IsInteractingWithHandlers()
    {
        if(!_selectAction.action.IsPressed())
            _wasHoveredOnHandler = Physics.Raycast(
                Camera.main.ScreenPointToRay(_dragAction.action.ReadValue<Vector2>()),
                _rayMaxDistance,
                _handlersMask
            );

        return _selectAction.action.IsPressed() && _wasHoveredOnHandler;
    }

    /// <summary>
    /// Проверяет, было ли наведение на поверхность, с которой может взаимодействовать выбранный объект, при удержании нажатия.
    /// Если да, переносит объект в точку пересечения с поверхностью и прикрепляет его е ней.
    /// </summary>
    private void CheckSelectDragging()
    {
        if (_selectAction.action.IsPressed())
        {
            if (Transformable?.ObjectToDrag != null)
            {
                RaycastHit hit;
                var hitted = Physics.Raycast(
                    Camera.main.ScreenPointToRay(_dragAction.action.ReadValue<Vector2>()),
                    out hit,
                    _rayMaxDistance,
                    Transformable.ObjectToDrag.SurfaceLayers | _handlersMask);

                if (hitted 
                    && Constants.Instance.DoesHaveTheLayer(
                        Transformable.ObjectToDrag.SurfaceLayers, 
                        hit.transform.gameObject.layer)
                    )
                    Transformable.ObjectToDrag.Drag(hit.point, new Surface(hit.normal, hit.transform));
            }
        }
    }

    /// <summary>
    /// Проверяет, было ли нажатие на какой-нибудь объект, который можно выбрать.
    /// </summary>
    private void CheckSelection()
    {
        if (_selectAction.action.WasPerformedThisFrame() || _contextAction.action.WasPerformedThisFrame())
        {
            if (_uiPointer && _uiPointer.IsPointingToUI(_dragAction.action.ReadValue<Vector2>()))
                return;

            RaycastHit hit;
            var hitted = Physics.Raycast(
                Camera.main.ScreenPointToRay(_dragAction.action.ReadValue<Vector2>()),
                out hit,
                _rayMaxDistance);
            
            ReleaseCurrentObject();

            if (hitted)
            {
                var handleable = hit.transform.GetComponent<IHandleable>();
                Transformable = handleable?.ObjectToTransform;
                _startMousePosition = _dragAction.action.ReadValue<Vector2>();
            }
        }
    }

    /// <summary>
    /// Проверяет, было ли снятие нажатия. Если да, прекращает перетаскивание объекта.
    /// </summary>
    private void CheckSelectionRelease()
    {
        if (_selectAction.action.WasCompletedThisFrame() || _contextAction.action.WasPerformedThisFrame())
            SelectCurrentObject();   
    }

    /// <summary>
    /// Выбирает объект и удаляет ссылку на него, чтобы его не перетаскивали.
    /// Вызывает остановку объекта, если курсор мыши был значительно перемещён.
    /// </summary>
    private void SelectCurrentObject()
    {
        if (Transformable != null)
        {
            var currentMousePosition = _dragAction.action.ReadValue<Vector2>();

            Transformable.ObjectToDrag?.OnDragStop();
            if((_startMousePosition - currentMousePosition).magnitude > _minShiftToStop)
                Transformable.OnTransformStop();

            ObjectSelected?.Invoke(Transformable);
        }

        Transformable = null;
    }

    /// <summary>
    /// Отпускает выбранный объект и удаляет ссылку на него.
    /// </summary>
    private void ReleaseCurrentObject()
    {
        Transformable = null;
        ObjectReleased?.Invoke();
    }

    /// <summary>
    /// Выбирает только что вставленный объект.
    /// </summary>
    /// <param name="newObject">Новый объект, который нужно выбрать.</param>
    private void OnObjectPasted(ITransformable newObject)
    {
        Transformable = newObject;
        SelectCurrentObject();
        _startMousePosition = _dragAction.action.ReadValue<Vector2>();
    }

    /// <summary>
    /// Отпускает текущий объект.
    /// </summary>
    private void OnObjectDeleted()
    {
        ReleaseCurrentObject();
    }

    private void OnDisable()
    {
        ObjectBuffer.ObjectPasted -= OnObjectPasted;
        ObjectBuffer.ObjectDeleted -= OnObjectDeleted;
    }
}
