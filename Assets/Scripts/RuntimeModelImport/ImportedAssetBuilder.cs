using System.Reflection;
using UnityEngine;

namespace RuntimeModelImport
{
    /// <summary>
    /// Собирает объект сцены из загруженной модели по структуре проекта:
    /// SceneObject -> Binding (BoxCollider) -> Content (модель).
    /// </summary>
    public static class ImportedAssetBuilder
    {
        private const string DraggableLayerName = "Draggable";
        private const int FallbackDraggableLayer = 9;
        private const BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;

        /// <summary>
        /// Оборачивает загруженную модель в SceneObject/Binding, центрирует её
        /// в Content. Активирует объект только после применения настроек.
        /// </summary>
        public static SceneObject Wrap(GameObject loadedModel, string assetName, LayerMask surfaceLayers, out string error, string path)
        {
            error = null;

            if (loadedModel == null)
            {
                error = "нет загруженной модели";
                return null;
            }

            Renderer[] renderers = loadedModel.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
            {
                error = "в модели нет рендереров";
                return null;
            }

            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);

            Vector3 size = bounds.size;
            size.x = Mathf.Max(size.x, 0.0001f);
            size.y = Mathf.Max(size.y, 0.0001f);
            size.z = Mathf.Max(size.z, 0.0001f);
            Vector3 centerWorld = bounds.center;

            // У модели может быть собственный MeshCollider (OBJ/AsImpL). Он не должен участвовать
            // в проверке пересечений и мешать BoxCollider на Binding.
            foreach (Collider collider in loadedModel.GetComponentsInChildren<Collider>(true))
            {
                collider.enabled = false;
                Object.Destroy(collider);
            }

            int draggableLayer = LayerMask.NameToLayer(DraggableLayerName);
            if (draggableLayer < 0)
                draggableLayer = FallbackDraggableLayer;

            GameObject root = new GameObject(string.IsNullOrWhiteSpace(assetName) ? loadedModel.name : assetName);
            root.SetActive(false);
            root.layer = draggableLayer;

            SceneObject sceneObject = root.AddComponent<SceneObject>();

            GameObject bindingObject = new GameObject("Binding");
            bindingObject.transform.SetParent(root.transform, false);
            bindingObject.layer = draggableLayer;

            BoxCollider boxCollider = bindingObject.AddComponent<BoxCollider>();
            boxCollider.size = size;

            GameObject content = new GameObject("Content");
            content.transform.SetParent(bindingObject.transform, false);

            loadedModel.transform.SetParent(content.transform, false);
            // Сдвигаем содержимое так, чтобы центр bounds оказался в начале координат Content.
            loadedModel.transform.position -= centerWorld;

            SetPrivateField(sceneObject, "_surfaceLayers", surfaceLayers);
            SetPrivateField(sceneObject, "_collider", boxCollider);
            SetPrivateField(sceneObject, "_modelPath", path);
            SetPrivateField(sceneObject, "_additionalTransform", bindingObject.transform);

            return sceneObject;
        }

        /// <summary>
        /// Применяет настройки ассета к уже собранному объекту: имя, поворот, размер,
        /// локальное положение и типы поверхностей. Пересчитывает BoxCollider.
        /// При первом вызове активирует объект, чтобы SceneObject.Awake собрал привязку
        /// с уже готовыми размерами.
        /// </summary>
        public static bool ApplySettings(GameObject root, AssetSettings settings)
        {
            if (root == null || settings == null)
                return false;

            SceneObject sceneObject = root.GetComponent<SceneObject>();
            if (sceneObject == null || root.transform.childCount == 0)
                return false;

            Transform bindingTransform = root.transform.GetChild(0);
            BoxCollider boxCollider = bindingTransform.GetComponent<BoxCollider>();
            if (boxCollider == null || bindingTransform.childCount == 0)
                return false;

            Transform content = bindingTransform.GetChild(0);

            if (!string.IsNullOrWhiteSpace(settings.name))
                root.name = settings.name;

            content.localRotation = Quaternion.Euler(settings.rotation);
            content.localScale = Vector3.one * Mathf.Max(0.001f, settings.scale);
            content.localPosition = Vector3.zero;

            // Возвращаем нижнюю грань на Y = 0 в пространстве Binding.
            if (TryGetLocalBounds(root, bindingTransform, out Bounds restingBounds))
                content.localPosition = new Vector3(0f, -restingBounds.min.y, 0f);

            // Затем применяем пользовательское локальное смещение.
            content.localPosition += settings.localPosition;

            if (TryGetLocalBounds(root, bindingTransform, out Bounds bounds))
            {
                boxCollider.size = new Vector3(
                    Mathf.Max(bounds.size.x, 0.0001f),
                    Mathf.Max(bounds.size.y, 0.0001f),
                    Mathf.Max(bounds.size.z, 0.0001f));
                boxCollider.center = bounds.center;
            }

            LayerMask layers = settings.GetSurfaceLayers();
            SetPrivateField(sceneObject, "_surfaceLayers", layers);
            SetPrivateField(sceneObject, "_collider", boxCollider);

            if (!root.activeSelf)
            {
                root.SetActive(true);
                return true;
            }

            // Объект уже активен (размещённый экземпляр): обновляем кэш размеров
            // и слои существующей привязки, чтобы не пересоздавать подписки на события.
            if (sceneObject.TransformOnScene is BindableTransform bindableTransform)
            {
                Binding binding = bindableTransform.Binding;
                if (binding != null)
                {
                    SetPrivateField(binding, "_startModelScale", boxCollider.bounds.size);
                    SetPrivateField(binding, "_collider", boxCollider);
                    SetPrivateField(binding, "_prevModelPosition", content.localPosition);
                    binding.SurfaceLayers = layers;
                }
            }

            return true;
        }

        private static bool TryGetLocalBounds(GameObject root, Transform space, out Bounds bounds)
        {
            bounds = new Bounds();
            bool hasBounds = false;

            foreach (MeshFilter filter in root.GetComponentsInChildren<MeshFilter>(true))
            {
                Mesh mesh = filter.sharedMesh;
                if (mesh == null)
                    continue;

                Bounds meshBounds = mesh.bounds;
                Vector3 min = meshBounds.min;
                Vector3 max = meshBounds.max;
                Transform filterTransform = filter.transform;

                for (int i = 0; i < 8; i++)
                {
                    Vector3 corner = new Vector3(
                        (i & 1) == 0 ? min.x : max.x,
                        (i & 2) == 0 ? min.y : max.y,
                        (i & 4) == 0 ? min.z : max.z);
                    Vector3 local = space.InverseTransformPoint(filterTransform.TransformPoint(corner));

                    if (!hasBounds)
                    {
                        bounds = new Bounds(local, Vector3.zero);
                        hasBounds = true;
                    }
                    else
                    {
                        bounds.Encapsulate(local);
                    }
                }
            }

            return hasBounds;
        }

        private static bool SetPrivateField(object target, string fieldName, object value)
        {
            try
            {
                FieldInfo field = target.GetType().GetField(fieldName, PrivateInstance);
                if (field == null)
                    return false;

                field.SetValue(target, value);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
