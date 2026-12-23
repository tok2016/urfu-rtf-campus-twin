using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class SceneObjectConverter : MonoBehaviour
{
    private BoxCollider _collider;
    [SerializeField] private LayerMask _surfaceLayers;

    private void Awake()
    {
        _collider = GetComponent<BoxCollider>();
    }

    private void Start()
    {
        BuiltInObjectsManager.AddConverter(this);
    }

    public void ConvertToSceneObject(ObjectsDatabase.ObjectData objectData)
    {
        if (_collider == null) return;

        var worldPosition = transform.position;
        var worldBoxCenter = transform.TransformPoint(_collider.center);

        var root = new GameObject(gameObject.name);
        root.transform.SetParent(transform.parent, true);
        root.transform.position = new Vector3(worldBoxCenter.x, 0, worldBoxCenter.z);
        root.layer = Constants.Instance.StableLayer;
        root.SetActive(false);

        var bindingObject = new GameObject("Binding");
        bindingObject.transform.SetParent(root.transform, false);
        bindingObject.transform.localPosition = Vector3.zero;
        bindingObject.layer = Constants.Instance.StableLayer;

        var content = new GameObject("Content");
        content.transform.SetParent(bindingObject.transform, false);
        content.transform.localPosition = new Vector3(0, worldBoxCenter.y, 0);
        content.layer = Constants.Instance.StableLayer;

        transform.SetParent(content.transform, false);
        transform.position = worldPosition;
        gameObject.layer = Constants.Instance.StableLayer;

        BoxCollider collider;

        try
        {
            collider = MoveToParent(_collider, transform, bindingObject.transform);
        }
        catch
        {
            collider = bindingObject.AddComponent<BoxCollider>();
        }

        _collider.enabled = false;
        collider.size = new Vector3(collider.size.x * 0.95f, collider.size.y, collider.size.z * 0.95f);

        var sceneObject = root.AddComponent<SceneObject>();

        if (objectData != null)
        {
            sceneObject.transform.position = objectData.GlobalPosition;
            sceneObject.transform.eulerAngles = objectData.GlobalRotation;
            sceneObject.transform.localScale = Vector3.one * objectData.Scale;

            sceneObject.Name = objectData.Name;

            bindingObject.transform.localEulerAngles = objectData.InnerRotation;
            content.transform.localPosition = objectData.ModelPosition;

            sceneObject.Initialize(collider, objectData.SurfaceLayersMask, -_collider.center, "");
        }
        else
        {
            sceneObject.Initialize(collider, _surfaceLayers, -_collider.center, "");
        }

        sceneObject.BuiltInName = gameObject.name;
        sceneObject.gameObject.SetActive(true);
    }

    private BoxCollider MoveToParent(BoxCollider source, Transform child, Transform parent)
    {
        // Перевод из локальных координат дочернего объекта
        // в локальные координаты родителя.
        Matrix4x4 matrix =
            parent.worldToLocalMatrix * child.localToWorldMatrix;

        // BoxCollider нельзя повернуть отдельно от объекта.
        // Проверяем, что каждая ось дочернего коллайдера
        // совпадает ровно с одной осью родителя.
        const float tolerance = 0.0001f;
        int usedAxes = 0;

        for (int column = 0; column < 3; column++)
        {
            float max = Mathf.Max(
                Mathf.Abs(matrix[0, column]),
                Mathf.Abs(matrix[1, column]),
                Mathf.Abs(matrix[2, column]));

            if (max < tolerance)
                throw new System.InvalidOperationException("Масштаб по одной из осей равен нулю.");

            int axis = -1;
            for (int row = 0; row < 3; row++)
            {
                if (Mathf.Abs(matrix[row, column]) <= max * tolerance)
                    continue;

                if (axis != -1)
                    throw new System.InvalidOperationException(
                        "Коллайдер повёрнут относительно родителя: " +
                        "точный перенос в BoxCollider родителя невозможен.");

                axis = row;
            }

            if ((usedAxes & (1 << axis)) != 0)
                throw new System.InvalidOperationException(
                    "Оси коллайдера не совпадают с осями родителя.");

            usedAxes |= 1 << axis;
        }

        Vector3 oldSize = source.size;

        Vector3 newCenter = matrix.MultiplyPoint3x4(source.center);
        Vector3 newSize = new Vector3(
            Mathf.Abs(matrix[0, 0]) * oldSize.x +
            Mathf.Abs(matrix[0, 1]) * oldSize.y +
            Mathf.Abs(matrix[0, 2]) * oldSize.z,

            Mathf.Abs(matrix[1, 0]) * oldSize.x +
            Mathf.Abs(matrix[1, 1]) * oldSize.y +
            Mathf.Abs(matrix[1, 2]) * oldSize.z,

            Mathf.Abs(matrix[2, 0]) * oldSize.x +
            Mathf.Abs(matrix[2, 1]) * oldSize.y +
            Mathf.Abs(matrix[2, 2]) * oldSize.z
        );

        BoxCollider target = parent.gameObject.AddComponent<BoxCollider>();
        target.center = newCenter;
        target.size = newSize;
        target.isTrigger = source.isTrigger;
        target.sharedMaterial = source.sharedMaterial;
        target.enabled = source.enabled;

        return target;
    }
}
