using System.Collections.Generic;
using UnityEngine;

public static class BuiltInObjectsManager
{
    private readonly static Stack<SceneObjectConverter> s_Converters = new();

    public static void AddConverter(SceneObjectConverter converter)
    {
        s_Converters.Push(converter);
    }

    public static void ConvertAll()
    {
        while(s_Converters.Count > 0)
        {
            var converter = s_Converters.Pop();
            var objectData = ObjectLoader.FindBuiltInObjectData(converter.name);
            converter.ConvertToSceneObject(objectData);
        }
    }
}
