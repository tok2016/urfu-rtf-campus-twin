using System;
using UnityEngine;

namespace RuntimeModelImport
{
    [Serializable]
    public class AssetSettings
    {
        public string name = string.Empty;
        public string modelFile = string.Empty;
        public Vector3 rotation = Vector3.zero;
        public float scale = 1f;
        public Vector3 localPosition = Vector3.zero;

        public bool surfaceTable;
        public bool surfaceWall;
        public bool surfaceFloor = true;
        public bool surfaceCeiling;

        public LayerMask GetSurfaceLayers()
        {
            int mask = 0;
            if (surfaceFloor)
                mask |= SurfaceLayers.Floor;
            if (surfaceWall)
                mask |= SurfaceLayers.Wall;
            if (surfaceCeiling)
                mask |= SurfaceLayers.Ceiling;
            if (surfaceTable)
                mask |= SurfaceLayers.Tabletop | SurfaceLayers.Wall | SurfaceLayers.Floor;

            return mask;
        }
    }

    /// <summary>Маски слоёв для типов поверхностей из ТЗ.</summary>
    public static class SurfaceLayers
    {
        public static readonly int Floor = LayerBit("Floor", 14);
        public static readonly int Wall = LayerBit("Walls", 15);
        public static readonly int Ceiling = LayerBit("Ceiling", 16);
        public static readonly int Tabletop = LayerBit("Tabletop", 17);

        private static int LayerBit(string layerName, int fallbackIndex)
        {
            int index = LayerMask.NameToLayer(layerName);
            return 1 << (index >= 0 ? index : fallbackIndex);
        }
    }
}
