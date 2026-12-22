using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

public static class SceneObjectsLoader
{
    [Serializable]
    private class SceneObjectsJson
    {
        public List<SceneObjectsDatabase.SceneObjectData> objects;
    }

    private static string FilePath => Path.Combine(Application.persistentDataPath, "Scene.json");

    public static SceneObjectsDatabase.SceneObjectData TestObject
    {
        get
        {
            var data = new SceneObjectsDatabase.SceneObjectData
            {
                Name = "Test",
                ModelName = "Test",
                GlobalPosition = new Vector3(5, 0, 3),
                GlobalRotation = Vector3.zero,
                ModelPosition = new Vector3(0, 1, 0),
                InnerRotation = Vector3.zero,
                Scale = 1,
                SurfaceLayersMask = 49152
            };
            return data;
        }
    }

    public static async Task Load()
    {
        if (File.Exists(FilePath))
        {
            var sceneJson = await File.ReadAllTextAsync(FilePath);
            var objectsList = JsonUtility.FromJson<SceneObjectsJson>(sceneJson);

            foreach(var objData in objectsList.objects)
                InstantiateObject(objData);
        }
    }

    public static void InstantiateObject(SceneObjectsDatabase.SceneObjectData objectData)
    {
        var gameObject = new GameObject(objectData.Name);
        gameObject.SetActive(false);
        var sceneObject = gameObject.AddComponent<SceneObject>();
        sceneObject.transform.position = objectData.GlobalPosition;
        sceneObject.transform.rotation = Quaternion.Euler(objectData.GlobalRotation);
        sceneObject.transform.localScale = Vector3.one * objectData.Scale;

        var bindingObject = new GameObject("Binding");
        bindingObject.transform.parent = sceneObject.transform;
        bindingObject.transform.localPosition = Vector3.zero;
        bindingObject.transform.localRotation = Quaternion.Euler(objectData.InnerRotation);

        var model = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        model.transform.parent = bindingObject.transform;
        model.transform.localPosition = objectData.ModelPosition;
        model.transform.localRotation = Quaternion.identity;
        var modelColliders = model.GetComponents<Collider>();

        foreach (var col in modelColliders)
            GameObject.Destroy(col);

        var collider = bindingObject.AddComponent<BoxCollider>();

        var binding = new Binding(bindingObject.transform, sceneObject.transform, model.transform, collider, sceneObject, objectData.SurfaceLayersMask);
        var transform = new BindableTransform(sceneObject.transform, sceneObject, binding);

        sceneObject.Initialize(collider, transform, bindingObject.transform);
        gameObject.SetActive(true);
        sceneObject.StartCoroutine(binding.AdjustCollider(model.transform));
    }

    public async static Task Save(List<SceneObject> sceneObjects)
    {
        var objectsData = new List<SceneObjectsDatabase.SceneObjectData>();

        foreach(var sceneObject in sceneObjects)
        {
            var bindingObject = sceneObject.AdditionalTransform;
            var model = bindingObject ? bindingObject.GetChild(0) : null;

            var surfaceLayers = 0;

            if (sceneObject.TransformOnScene is BindableTransform bindableTransform)
                surfaceLayers = bindableTransform.Binding.SurfaceLayers;

            var data = new SceneObjectsDatabase.SceneObjectData
            {
                Name = sceneObject.Name,
                ModelName = "Cylinder",
                GlobalPosition = sceneObject.TransformOnScene.Position,
                GlobalRotation = sceneObject.TransformOnScene.Rotation.eulerAngles,
                InnerRotation = bindingObject ? bindingObject.transform.localEulerAngles : Vector3.zero,
                ModelPosition = model ? model.transform.localPosition : Vector3.zero,
                Scale = sceneObject.transform.localScale.x,
                SurfaceLayersMask = surfaceLayers
            };

            objectsData.Add(data);
        }

        var sceneObjectsJson = new SceneObjectsJson { objects = objectsData };
        var json = JsonUtility.ToJson(sceneObjectsJson);
        await File.WriteAllTextAsync(FilePath, json);
    }
}
