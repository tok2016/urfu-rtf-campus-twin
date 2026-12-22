using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SceneObjectsDatabase", menuName = "Scriptable Objects/SceneObjectsDatabase")]
public class SceneObjectsDatabase : ScriptableObject
{
    [Serializable]
    public class SceneObjectData
    {
        public string Name;
        public string ModelName;
        public Vector3 GlobalPosition, ModelPosition;
        public Vector3 GlobalRotation, InnerRotation;
        public float Scale;
        public int SurfaceLayersMask;
    }

    public List<SceneObjectData> SceneObjects = new();
}
