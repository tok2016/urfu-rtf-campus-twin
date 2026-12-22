using UnityEngine;

namespace RuntimeModelImport
{
    /// <summary>
    /// Общие операции для обоих форматов: куда поставить модель и как посчитать статистику.
    /// </summary>
    public static class ModelSpawn
    {
        /// <summary>Ставит модель перед камерой: низ модели — на уровень "пола" под камерой.</summary>
        /// <param name="distance">Расстояние вперёд от камеры, м.</param>
        /// <param name="floorOffset">Насколько "пол" ниже камеры, м.</param>
        public static void PlaceInFrontOfCamera(GameObject model, float distance, float floorOffset)
        {
            Camera camera = Camera.main;
            if (camera == null)         // в тестовых сценах проекта Player-префаба с камерой нет
                return;

            Transform root = model.transform;
            root.position = camera.transform.position + camera.transform.forward * distance;

            Renderer firstRenderer = model.GetComponentInChildren<Renderer>();
            if (firstRenderer == null)
                return;

            float groundY = camera.transform.position.y - floorOffset;
            Vector3 position = root.position;
            position.y -= firstRenderer.bounds.min.y - groundY;
            root.position = position;
        }

        /// <summary>
        /// Ставит объект на поверхность под точкой перед камерой. Если поверхность не найдена,
        /// используется прежнее размещение на уровне «пола» под камерой.
        /// </summary>
        public static bool PlaceOnSurfaceOrInFront(GameObject root, float distance, float floorOffset, LayerMask surfaceLayers)
        {
            Camera camera = Camera.main;
            if (camera == null)
                return false;

            Vector3 origin = camera.transform.position + camera.transform.forward * distance;
            RaycastHit hit;
            bool found = Physics.Raycast(
                camera.transform.position,
                camera.transform.forward,
                out hit,
                1000f,
                surfaceLayers,
                QueryTriggerInteraction.Ignore);

            if (!found)
                found = Physics.Raycast(origin, Vector3.down, out hit, 100f, surfaceLayers, QueryTriggerInteraction.Ignore);

            if (found)
            {
                root.transform.position = hit.point;
                root.transform.rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);
                return true;
            }

            PlaceInFrontOfCamera(root, distance, floorOffset);
            return false;
        }

        public static int CountVertices(GameObject root)
        {
            int count = 0;
            foreach (MeshFilter filter in root.GetComponentsInChildren<MeshFilter>())
            {
                if (filter.sharedMesh != null)
                    count += filter.sharedMesh.vertexCount;
            }
            return count;
        }

        public static int CountTriangles(GameObject root)
        {
            int count = 0;
            foreach (MeshFilter filter in root.GetComponentsInChildren<MeshFilter>())
            {
                Mesh mesh = filter.sharedMesh;
                if (mesh == null)
                    continue;

                for (int i = 0; i < mesh.subMeshCount; i++)
                    count += (int)mesh.GetIndexCount(i) / 3;
            }
            return count;
        }
    }
}
