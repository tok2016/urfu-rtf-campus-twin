using System;
using UnityEngine;

/// <summary>
/// Реализует буффер объектов: копирование, вставка, дублирование, удаление.
/// </summary>
public static class ObjectBuffer
{
    public static Action<ITransformable> ObjectPasted, ObjectPasteCanceled;
    public static Action ObjectDeleted, BufferCleared, ObjectCopied;

    private static ITransformable _objectToCopy, _objectToPaste;

    private static ITransformable ObjectToPaste
    {
        get
        {
            return _objectToPaste;
        }
        set
        {
            _objectToPaste = value;

            if (value == null)
                BufferCleared?.Invoke();
            else
                ObjectCopied?.Invoke();
        }
    }

    private static float s_NeighbourAngle = 0;
    private static int s_StartAnglesPerCircle, s_AnglesPerCircle = 3;

    /// <summary>
    /// Сохраняет ссылку на объект, который можно скопировать, когда он выбран.
    /// </summary>
    /// <param name="objectToCopy">Объект, который можно скопировать.</param>
    public static void OnObjectSelect(ITransformable objectToCopy)
    {
        _objectToCopy = objectToCopy;
    }

    /// <summary>
    /// Сбрасывает ссылку на объект, делая невозможным его копирование при отпускании.
    /// </summary>
    public static void OnObjectRelease()
    {
        _objectToCopy = null;
        s_AnglesPerCircle = s_StartAnglesPerCircle;
        s_NeighbourAngle = 0;
    }

    /// <summary>
    /// Копирует выбранный объект и мохраняет ссылку на него, чтобы потом его вставить.
    /// </summary>
    public static void Copy()
    {
        ObjectToPaste = _objectToCopy;
    }

    /// <summary>
    /// Вставляет скопированный объект.
    /// </summary>
    public static void Paste()
    {
        PasteObject(ObjectToPaste);
    }

    public static void PasteToPlace(Vector2 mousePosition)
    {
        PasteObject(ObjectToPaste, mousePosition);
    }

    /// <summary>
    /// Дублирует выбранный объект.
    /// </summary>
    public static void Duplicate()
    {
        PasteObject(_objectToCopy);
    }

    /// <summary>
    /// Вставляет копию переданного объекта рядом с ним в разных направлениях относительно оригинала.
    /// </summary>
    /// <param name="objectToPaste">Объект, чья копия будет создана и размещена.</param>
    private static void PasteObject(ITransformable objectToPaste)
    {
        if (objectToPaste != null)
        {
            var direction = new Vector2(Mathf.Cos(s_NeighbourAngle), Mathf.Sin(s_NeighbourAngle));
            var targetPosition = objectToPaste.GetNeighbourPosition(direction);

            InstantiatePastedObject(objectToPaste, targetPosition);

            s_AnglesPerCircle += s_NeighbourAngle % 360 == 0 ? 1 : 0;
            s_NeighbourAngle += 360 / s_AnglesPerCircle;
        }
    }

    private static void PasteObject(ITransformable objectToPaste, Vector2 mousePosition)
    {
        if(objectToPaste != null)
        {
            if (objectToPaste.ObjectToDrag != null)
            {
                RaycastHit hit;
                var hitted = Physics.Raycast(
                    Camera.main.ScreenPointToRay(mousePosition),
                    out hit,
                    1000,
                    objectToPaste.ObjectToDrag.SurfaceLayers
                );

                if (hitted)
                {
                    var transformable = InstantiatePastedObject(objectToPaste, hit.point);
                    transformable.ObjectToDrag.Drag(hit.point, new Surface(hit.normal, hit.transform));
                    transformable.ObjectToDrag.OnTransformStop();
                }
                else
                    PasteObject(objectToPaste);
            }
            else
                PasteObject(objectToPaste);
        }
    }

    private static ITransformable InstantiatePastedObject(ITransformable objectToPaste, Vector3 targetPosition)
    {
        if (objectToPaste == null) return null;

        var objectToInstantiate = objectToPaste.ObjectTransform;
        var copy = MonoBehaviour.Instantiate(objectToInstantiate, targetPosition, objectToInstantiate.rotation);
        var transformable = copy.GetComponent<ITransformable>();

        var command = new InstantiateCommand(transformable);
        command.Undone += () => OnPasteCancel(transformable);
        CommandBuffer.ExecuteCommand(command);

        ObjectPasted?.Invoke(transformable);

        return transformable;
    }

    /// <summary>
    /// Удаляет выбранный объект.
    /// </summary>
    public static void Delete()
    {
        if (_objectToCopy != null)
        {
            if (ObjectToPaste == _objectToCopy)
                ObjectToPaste = null;

            var command = new DeleteCommand(_objectToCopy);
            command.Executed += () => OnPasteCancel(_objectToCopy);
            CommandBuffer.ExecuteCommand(command);

            ObjectDeleted?.Invoke();
            _objectToCopy = null;
        }
    }

    private static void OnPasteCancel(ITransformable pastedObject)
    {
        if (pastedObject == _objectToCopy)
            _objectToCopy = null;

        if (pastedObject == ObjectToPaste)
            ObjectToPaste = null;

        ObjectPasteCanceled?.Invoke(pastedObject);
    }
}
