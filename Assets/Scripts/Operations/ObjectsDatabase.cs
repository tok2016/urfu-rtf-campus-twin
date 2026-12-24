using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ObjectsDatabase", menuName = "Scriptable Objects/ObjectsDatabase")]
public class ObjectsDatabase : ScriptableObject
{
    [Serializable]
    public class ObjectData
    {
        public string Name;
        public string BuiltInName;
        public string ModelPath;
        public Vector3 GlobalPosition, ModelPosition;
        public Vector3 GlobalRotation, InnerRotation;
        public float Scale;
        public int SurfaceLayersMask;
    }

    public List<ObjectData> SceneObjects = new();
}
