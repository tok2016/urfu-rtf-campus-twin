using RuntimeHandle;
using System.Collections;
using UnityEngine;

/// <summary>
/// Контролирует взаимодействие с RuntimeTransformHandle - внутриигровое гизмо для трансформации объектов.
/// </summary>
public class RuntimeTransformController : MonoBehaviour
{
    [SerializeField] private RuntimeTransformHandle _transformHandle;
    [SerializeField] private RuntimeTransformHandle _additionalHandle;

    private SceneObject _currentTarget;

    /// <value>Оси, которые можно трансформировать.</value>
    public HandleAxes Axes 
    { 
        get 
        { 
            return _transformHandle.axes; 
        } 
        private set
        {
            _transformHandle.axes = value;
            StartCoroutine(WaitForLayersToChange());
        }
    }

    private HandleAxes _movementAxes = HandleAxes.XZ;

    /// <value>Оси, вдоль которых можно перемещать объект.</value>
    public HandleAxes MovementAxes 
    {  
        get 
        { 
            return _movementAxes;
        } 
        set 
        {
            _movementAxes = value;
            //_additionalHandle.axes = value;
            Axes = value;
        } 
    }

    /// <value>Тип трансформации.</value>
    public HandleType TransformType
    {
        get 
        { 
            return _transformHandle.type; 
        }
        set
        {
            _transformHandle.type = value;
            if (value == HandleType.SCALE)
                Axes = HandleAxes.XYZ;
            else if (value == HandleType.ROTATION)
                Axes = HandleAxes.XYZ ^ MovementAxes;
            else
                Axes = MovementAxes;

            _additionalHandle.gameObject.SetActive(
                _transformHandle.gameObject.activeInHierarchy 
                && value == HandleType.ROTATION);
        }
    }

    void Start()
    {
        MovementAxes = Axes;
        _additionalHandle.type = HandleType.ROTATION;
        _additionalHandle.axes = HandleAxes.XYZ;
    }

    private void OnEnable()
    {
        ObjectPicker.ObjectSelected += AttachTarget;
        ObjectPicker.ObjectReleased += DetachTarget;
        ObjectBuffer.ObjectPasteCanceled += OnObjectPasteCancel;

        AttachHandleDragEvents();
    }

    /// <summary>
    /// Изменяет слои всех гизмо.
    /// RuntimeTransformHandle создаёт гизмо только в режиме игре и с дефолтным слоем,
    /// поэтому это единственный способ поменять всем гизмо слои.
    /// </summary>
    /// <param name="parent">Родительский объект, у дочерних объектов которого нужно поменять слои.</param>
    private void ChangeChildrenLayers(Transform parent)
    {
        foreach (Transform child in parent)
        {
            child.gameObject.layer = gameObject.layer;
            ChangeChildrenLayers(child);
        }
    }

    /// <summary>
    /// Назначает RuntimeTransformHandle переданный трансформируемый объект, чтобы отобразить гизмо.
    /// </summary>
    /// <param name="target">Объект, для которого нужно отобразить гизмо для трансформации.</param>
    public void AttachTarget(SceneObject target)
    {
        if (target == null)
            DetachTarget();
        else
        {
            _currentTarget = target;
            _transformHandle.target = _currentTarget.transform;
            _additionalHandle.target = _currentTarget.AdditionalTransform;

            _transformHandle.gameObject.SetActive(true);
            _additionalHandle.gameObject.SetActive(_transformHandle.gameObject.activeInHierarchy && TransformType == HandleType.ROTATION);

            StartCoroutine(WaitForLayersToChange());
        }
    }

    /// <summary>
    /// Снимает объект с RuntimeTransformHandle, чтобы спрятать гизмо.
    /// </summary>
    public void DetachTarget()
    {
        _transformHandle.gameObject.SetActive(false);
        _additionalHandle.gameObject.SetActive(false);

        _transformHandle.target = null;
        _additionalHandle.target = null;

        _currentTarget = null;
    }

    /// <summary>
    /// Меняет тип трансформации на перемещение.
    /// </summary>
    public void SetPositionType()
    {
        TransformType = HandleType.POSITION;
    }

    /// <summary>
    /// Меняет тип трансформации на вращение.
    /// </summary>
    public void SetRotationType()
    {
        TransformType = HandleType.ROTATION;
    }

    /// <summary>
    /// Меняет тип трансформации на масштабирование.
    /// </summary>
    public void SetScaleType()
    {
        TransformType = HandleType.SCALE;
    }

    private void OnDisable()
    {
        ObjectPicker.ObjectSelected -= AttachTarget;
        ObjectPicker.ObjectReleased -= DetachTarget;
        ObjectBuffer.ObjectPasteCanceled -= OnObjectPasteCancel;

        DetachHandleDragEvents();
    }

    /// <summary>
    /// Ждёт один кадр, чтобы поменять слои гизмо.
    /// </summary>
    /// <returns></returns>
    private IEnumerator WaitForLayersToChange()
    {
        yield return new WaitForSeconds(1);
        ChangeChildrenLayers(_transformHandle.transform);
        ChangeChildrenLayers(_additionalHandle.transform);
    }

    /// <summary>
    /// Назначает обработчики событий для RuntimeTransformHandle.
    /// </summary>
    private void AttachHandleDragEvents()
    {
        _transformHandle.isDraggingHandle.AddListener(OnMainGizmoDragging);
        _additionalHandle.isDraggingHandle.AddListener(OnTargetRotate);

        _transformHandle.endedDraggingHandle.AddListener(OnHandleGrabEnd);
        //_additionalHandle.endedDraggingHandle.AddListener(OnHandleGrabEnd);
    }

    /// <summary>
    /// Снимает все обработчики событий с RuntimeTransformHandle.
    /// </summary>
    private void DetachHandleDragEvents()
    {
        _transformHandle.isDraggingHandle.RemoveAllListeners();
        _additionalHandle.isDraggingHandle.RemoveAllListeners();

        _transformHandle.endedDraggingHandle.RemoveAllListeners();
        //_additionalHandle.endedDraggingHandle.RemoveAllListeners();
    }

    /// <summary>
    /// Передаёт прекрещение трансформирование целевому объекту.
    /// </summary>
    private void OnHandleGrabEnd()
    {
        if(_currentTarget)
            _currentTarget.TransformOnScene.Stop();
    }

    /// <summary>
    /// Вызывает разные обработчики событий в зависимости от типа гизмо.
    /// </summary>
    private void OnMainGizmoDragging()
    {
        switch (TransformType)
        {
            case HandleType.POSITION:
                OnTargetMove();
                break;
            case HandleType.SCALE:
                OnTargetScale();
                break;
        }
    }

    /// <summary>
    /// Убирает гизмо с объекта, вставка которого была отменена.
    /// </summary>
    /// <param name="pastedObject">Объект, вставка которого отменена.</param>
    private void OnObjectPasteCancel(SceneObject pastedObject) 
    {
        if (pastedObject == _currentTarget)
            DetachTarget();
    }

    /// <summary>
    /// Двигает текущий объект.
    /// </summary>
    private void OnTargetMove()
    {
        if(_currentTarget != null)
            _currentTarget.TransformOnScene.MoveTo(_currentTarget.TransformOnScene.Position);
    }

    /// <summary>
    /// Вращает текущий объект.
    /// </summary>
    private void OnTargetRotate()
    {
        if (_currentTarget != null)
        {
            _currentTarget.TransformOnScene.RotateTo(_currentTarget.TransformOnScene.Rotation.eulerAngles);
        }
    }

    /// <summary>
    /// Масштабирует текущий объект.
    /// </summary>
    private void OnTargetScale()
    {
        if (_currentTarget != null)
            _currentTarget.TransformOnScene.ScaleTo(_currentTarget.transform.localScale);
    }
}
