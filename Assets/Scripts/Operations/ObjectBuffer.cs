using System;
using UnityEngine;

/// <summary>
/// Реализует буффер объектов: копирование, вставка, дублирование, удаление.
/// </summary>
public static class ObjectBuffer
{
    public static event Action<ITransformable> ObjectPasted, ObjectPasteCanceled;
    public static event Action ObjectDeleted, BufferCleared, ObjectCopied;

    private static ITransformable _objectToCopy, _objectToPaste;

    /// <value>Скопированный объект.</value>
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
    public static void OnObjectSelected(ITransformable objectToCopy)
    {
        _objectToCopy = objectToCopy;
    }

    /// <summary>
    /// Сбрасывает ссылку на объект, делая невозможным его копирование при отпускании.
    /// </summary>
    public static void OnObjectReleased()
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
    /// Вставляет скопированный объект рядом с оригиналом.
    /// </summary>
    public static void Paste()
    {
        PasteObject(ObjectToPaste);
    }

    /// <summary>
    /// Вставляет скопированный объект в переданное место экрана, на ту же поверхность, на какой оригинал может быть размещён.
    /// </summary>
    /// <param name="mousePosition">Позиция мыши на экране, куда будет вставлен скопированный объект.</param>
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

    /// <summary>
    /// Вставляет копию переданного объекта в указанное место экрана.
    /// Размещает объект на поверхность, на которой оригинал может стоять.
    /// Автоматически привязывает объект к ближайшей поверхности.
    /// Если поверхность не обнаружена, размещает рядом с оригиналом.
    /// </summary>
    /// <param name="objectToPaste">Объект, чья копия будет создана и размещена.</param>
    /// <param name="mousePosition">Позиция на экране, под которой будет размещён объект.</param>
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

    /// <summary>
    /// Создаёт копию переданного объекта и размещает её в указанное место.
    /// </summary>
    /// <param name="objectToPaste">Объект, чья копия будет создана.</param>
    /// <param name="targetPosition">Позиция, где объект будет создан.</param>
    /// <returns>Копия переданного объекта.</returns>
    private static ITransformable InstantiatePastedObject(ITransformable objectToPaste, Vector3 targetPosition)
    {
        if (objectToPaste == null) return null;

        var objectToInstantiate = objectToPaste.Transform;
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

    /// <summary>
    /// Очищает буфер, если создание объекта, который есть в буфере, отменяется. 
    /// </summary>
    /// <param name="pastedObject">Отменённый объект.</param>
    private static void OnPasteCancel(ITransformable pastedObject)
    {
        if (pastedObject == _objectToCopy)
            _objectToCopy = null;

        if (pastedObject == ObjectToPaste)
            ObjectToPaste = null;

        ObjectPasteCanceled?.Invoke(pastedObject);
    }
}
