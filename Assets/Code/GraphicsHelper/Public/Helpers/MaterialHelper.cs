using System.Collections.Generic;
using System.Text;
using Unity.Mathematics;
using UnityEngine;

namespace GraphicsHelper
{
    public static class MaterialHelper
    {
        public static Material CreateOverlayMaterial()
        {
#if GRAPHICS_HELPER_DEBUG_API
            APIDebugHelper.CheckInitialized();
#endif
            return new Material(GraphicsHelperData.MaterialCache.OverlayMaterial);
        }
        public static Material CreateProceduralOverlayMaterial()
        {
#if GRAPHICS_HELPER_DEBUG_API
            APIDebugHelper.CheckInitialized();
#endif
            return new Material(GraphicsHelperData.MaterialCache.ProceduralOverlayMaterial);
        }
        public static Material CreateTextMaterial()
        {
#if GRAPHICS_HELPER_DEBUG_API
            APIDebugHelper.CheckInitialized();
#endif
            return new Material(GraphicsHelperData.MaterialCache.TextMaterial);
        }
        public static Material CreateTextOverlayMaterial()
        {
#if GRAPHICS_HELPER_DEBUG_API
            APIDebugHelper.CheckInitialized();
#endif
            return new Material(GraphicsHelperData.MaterialCache.TextOverlayMaterial);
        }
        public static Material CreateDecalAxisAlignedBoxMaterial()
        {
#if GRAPHICS_HELPER_DEBUG_API
            APIDebugHelper.CheckInitialized();
#endif
            return new Material(GraphicsHelperData.MaterialCache.DecalMaterial_AxisAligned);
        }
        public static Material CreateDecalReceiverMaterial()
        {
#if GRAPHICS_HELPER_DEBUG_API
            APIDebugHelper.CheckInitialized();
#endif
            return new Material(GraphicsHelperData.MaterialCache.DecalReceiverMaterial);
        }
        public static void SetOverlayMaterialColor(Material mat, Color color)
        {
#if GRAPHICS_HELPER_DEBUG_API
            APIDebugHelper.CheckInitialized();
#endif
            mat.SetColor("_Color", color);
        }
        public static void SetProceduralOverlayMaterialData(Material mat, ComputeBuffer verticies, ComputeBuffer triangles, float4x4 objToWorld)
        {
#if GRAPHICS_HELPER_DEBUG_API
            APIDebugHelper.CheckInitialized();
#endif
            mat.SetMatrix("_ObjectToWorld", objToWorld);
            mat.SetBuffer("_Positions", verticies);
            mat.SetBuffer("_Triangles", triangles);
        }
        public static void SetProceduralOverlayMaterialColor(Material mat, Color color)
        {
#if GRAPHICS_HELPER_DEBUG_API
            APIDebugHelper.CheckInitialized();
#endif
            mat.SetColor("_Color", color);
        }
        public static void SetTextMaterialColor(Material mat, Color color)
        {
#if GRAPHICS_HELPER_DEBUG_API
            APIDebugHelper.CheckInitialized();
#endif
            mat.SetColor("_Color", color);
        }
        public static void SetTextOverlayMaterialColor(Material mat, Color color)
        {
#if GRAPHICS_HELPER_DEBUG_API
            APIDebugHelper.CheckInitialized();
#endif
            mat.SetColor("_Color", color);
        }
        public static Color GetOverlayMaterialColor(Material mat)
        {
#if GRAPHICS_HELPER_DEBUG_API
            APIDebugHelper.CheckInitialized();
#endif
            return mat.GetColor("_Color");
        }
        public static Color GetTextMaterialColor(Material mat)
        {
#if GRAPHICS_HELPER_DEBUG_API
            APIDebugHelper.CheckInitialized();
#endif
            return mat.GetColor("_Color");
        }
        public static Color GetTextOverlayMaterialColor(Material mat)
        {
#if GRAPHICS_HELPER_DEBUG_API
            APIDebugHelper.CheckInitialized();
#endif
            return mat.GetColor("_Color");
        }
    }
}
