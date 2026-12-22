using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace RuntimeModelImport
{
    /// <summary>
    /// Переводит материалы glTFast на URP Lit: шейдеры glTFast не имеют свойства _EmissionColor,
    /// через которое DraggableObject подсвечивает нестабильное положение объекта.
    /// </summary>
    public static class GltfMaterialConverter
    {
        private const string UrpLitShader = "Universal Render Pipeline/Lit";

        public static void Convert(GameObject root)
        {
            Shader lit = Shader.Find(UrpLitShader);
            if (lit == null)
            {
                Debug.LogWarning($"[{nameof(GltfMaterialConverter)}] Shader '{UrpLitShader}' not found — " +
                                 "подсветка нестабильности может не работать");
                return;
            }

            var cache = new Dictionary<Material, Material>();
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                Material[] materials = renderer.sharedMaterials;
                bool changed = false;

                for (int i = 0; i < materials.Length; i++)
                {
                    Material source = materials[i];
                    if (source == null || source.shader == lit)
                        continue;

                    if (!cache.TryGetValue(source, out Material converted))
                    {
                        converted = ConvertMaterial(source, lit);
                        cache[source] = converted;
                    }

                    materials[i] = converted;
                    changed = true;
                }

                if (changed)
                    renderer.sharedMaterials = materials;
            }
        }

        private static Material ConvertMaterial(Material source, Shader lit)
        {
            var target = new Material(lit) { name = source.name + " (URP)" };

            if (source.HasProperty("baseColorFactor"))
                target.SetColor("_BaseColor", source.GetColor("baseColorFactor"));

            if (source.HasProperty("baseColorTexture"))
            {
                Texture baseMap = source.GetTexture("baseColorTexture");
                if (baseMap != null)
                    target.SetTexture("_BaseMap", baseMap);
            }

            if (source.HasProperty("baseColorTexture_ST"))
            {
                Vector4 st = source.GetVector("baseColorTexture_ST");
                target.SetTextureScale("_BaseMap", new Vector2(st.x, st.y));
                target.SetTextureOffset("_BaseMap", new Vector2(st.z, st.w));
            }

            float metallic = source.HasProperty("metallicFactor") ? source.GetFloat("metallicFactor") : 0f;
            target.SetFloat("_Metallic", Mathf.Clamp01(metallic));

            float roughness = source.HasProperty("roughnessFactor") ? source.GetFloat("roughnessFactor") : 1f;
            target.SetFloat("_Smoothness", Mathf.Clamp01(1f - roughness));

            if (source.HasProperty("normalTexture"))
            {
                Texture normalMap = source.GetTexture("normalTexture");
                if (normalMap != null)
                {
                    target.SetTexture("_BumpMap", normalMap);
                    target.EnableKeyword("_NORMALMAP");
                }
            }

            if (source.HasProperty("normalTexture_scale"))
                target.SetFloat("_BumpScale", source.GetFloat("normalTexture_scale"));

            if (source.HasProperty("occlusionTexture"))
            {
                Texture occlusionMap = source.GetTexture("occlusionTexture");
                if (occlusionMap != null)
                {
                    target.SetTexture("_OcclusionMap", occlusionMap);
                    target.EnableKeyword("_OCCLUSIONMAP");
                }
            }

            if (source.HasProperty("occlusionTexture_strength"))
                target.SetFloat("_OcclusionStrength", source.GetFloat("occlusionTexture_strength"));

            Texture emissiveMap = source.HasProperty("emissiveTexture") ? source.GetTexture("emissiveTexture") : null;
            Color emissive = source.HasProperty("emissiveFactor") ? source.GetColor("emissiveFactor") : Color.black;
            if (emissiveMap != null || emissive.maxColorComponent > 0f)
            {
                if (emissiveMap != null)
                    target.SetTexture("_EmissionMap", emissiveMap);
                target.SetColor("_EmissionColor", emissive);
                target.EnableKeyword("_EMISSION");
                target.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }

            bool transparent = source.renderQueue > (int)RenderQueue.GeometryLast
                               || source.IsKeywordEnabled("_ALPHABLEND_ON")
                               || source.IsKeywordEnabled("_SURFACE_TYPE_TRANSPARENT");
            if (transparent)
            {
                target.SetFloat("_Surface", 1f);
                target.SetFloat("_Blend", 0f);
                target.SetFloat("_ZWrite", 0f);
                target.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
                target.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                target.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                target.SetOverrideTag("RenderType", "Transparent");
                target.renderQueue = (int)RenderQueue.Transparent;
            }

            if (source.IsKeywordEnabled("_ALPHATEST_ON"))
            {
                target.SetFloat("_AlphaClip", 1f);
                target.EnableKeyword("_ALPHATEST_ON");
                if (source.HasProperty("alphaCutoff"))
                    target.SetFloat("_Cutoff", source.GetFloat("alphaCutoff"));
            }

            return target;
        }
    }
}
