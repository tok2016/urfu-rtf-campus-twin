using UnityEngine;

/// <summary>
/// Поверхность, на которых объекты могут находиться.
/// </summary>
[CreateAssetMenu(fileName = "SurfaceLayer", menuName = "Scriptable Objects/SurfaceLayer")]
public class SurfaceLayer : ScriptableObject
{
    public int Layer;
    public string Name;
}
