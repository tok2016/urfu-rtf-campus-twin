using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using System.Threading.Tasks;
using System.Linq;

public static class ObjectLoader
{
    [Serializable]
    private class ObjectsJsonData
    {
        public List<ObjectsDatabase.ObjectData> objects;
    }

    public static bool Editor { get; set; }
    private static string FilePath => Path.Combine(Application.persistentDataPath, "Scene.json");
    public static event Action<ObjectsDatabase.ObjectData> ImportedObjectDataLoaded;
    public static event Action Emptied;

    private readonly static Dictionary<string, ObjectsDatabase.ObjectData> s_BuiltInObjects = new();

    public static async Task Load()
    {
        if (File.Exists(FilePath))
        {
            //var empty = JsonUtility.ToJson(new ObjectsJsonData { objects = new List<ObjectsDatabase.ObjectData>() });
            //await File.WriteAllTextAsync(FilePath, empty);
            var sceneJson = await File.ReadAllTextAsync(FilePath);
            var objectsList = JsonUtility.FromJson<ObjectsJsonData>(sceneJson);

            Debug.Log(sceneJson);

            if (objectsList == null || objectsList.objects == null || objectsList.objects.Where(obj => !string.IsNullOrWhiteSpace(obj.ModelPath)).ToArray().Length == 0)
                Emptied?.Invoke();

            foreach (var objData in objectsList.objects)
            {
                if(!string.IsNullOrWhiteSpace(objData.ModelPath))
                    ImportedObjectDataLoaded?.Invoke(objData);
                else if(!string.IsNullOrWhiteSpace(objData.BuiltInName) && !s_BuiltInObjects.ContainsKey(objData.BuiltInName))
                    s_BuiltInObjects.Add(objData.BuiltInName, objData);
            }

            BuiltInObjectsManager.ConvertAll();
        }
    }

    public async static Task Save(List<SceneObject> sceneObjects)
    {
        var objectsData = new List<ObjectsDatabase.ObjectData>();

        foreach (var sceneObject in sceneObjects)
        {
            var bindingObject = sceneObject.AdditionalTransform;
            var model = bindingObject ? bindingObject.GetChild(0) : null;

            var surfaceLayers = 0;

            if (sceneObject.TransformOnScene is BindableTransform bindableTransform)
                surfaceLayers = bindableTransform.Binding.SurfaceLayers;

            var data = new ObjectsDatabase.ObjectData
            {
                Name = sceneObject.Name,
                BuiltInName = sceneObject.BuiltInName,
                ModelPath = sceneObject.ModelPath,
                GlobalPosition = sceneObject.TransformOnScene.Position,
                GlobalRotation = sceneObject.TransformOnScene.Rotation.eulerAngles,
                InnerRotation = bindingObject ? bindingObject.transform.localEulerAngles : Vector3.zero,
                ModelPosition = model ? model.transform.localPosition : Vector3.zero,
                Scale = sceneObject.transform.localScale.x,
                SurfaceLayersMask = surfaceLayers
            };

            objectsData.Add(data);
        }

        var sceneObjectsJson = new ObjectsJsonData { objects = objectsData };
        var json = JsonUtility.ToJson(sceneObjectsJson);
        await File.WriteAllTextAsync(FilePath, json);
    }

    public static ObjectsDatabase.ObjectData FindBuiltInObjectData(string builtInName)
    {
        if(s_BuiltInObjects.ContainsKey(builtInName))
            return s_BuiltInObjects[builtInName];
        return null;
    }
}
