using UnityEngine;

namespace GraphicsHelper
{
    public static class UnlitDecalRenderingHelper
    {
        public static void RenderMeshAsDecalReceiver(Mesh mesh, Matrix4x4 localToWorld)
        {
#if GRAPHICS_HELPER_DEBUG_API
            APIDebugHelper.CheckInitialized();
#endif
            GraphicsHelperData.UnlitDecalRenderingData.DecalReceiverData.AddReceiver(mesh, localToWorld);
        }
        public static void RenderDecal(Material material, Matrix4x4 localToWorld)
        {
#if GRAPHICS_HELPER_DEBUG_API
            APIDebugHelper.CheckInitialized();
#endif
            GraphicsHelperData.UnlitDecalRenderingData.DecalData.AddDecal(material, localToWorld);
        }
        public static void RenderDecalAsSDF(Material material, Matrix4x4 localToWorld)
        {
#if GRAPHICS_HELPER_DEBUG_API
            APIDebugHelper.CheckInitialized();
#endif
            GraphicsHelperData.UnlitDecalRenderingData.DecalSdfData.AddDecal(material, localToWorld);
        }
        public static void SetMaterialSDFColor(Material mat, Color color)
        {
#if GRAPHICS_HELPER_DEBUG_API
            APIDebugHelper.CheckInitialized();
#endif
            mat.SetColor("_SDFColor", color);
        }
        public static void SetMaterialBaseMap(Material mat, Texture2D baseMap)
        {
#if GRAPHICS_HELPER_DEBUG_API
            APIDebugHelper.CheckInitialized();
#endif
            mat.SetTexture("_BaseMap", baseMap);
        }
        public static void ClearRenderingData()
        {
#if GRAPHICS_HELPER_DEBUG_API
            APIDebugHelper.CheckInitialized();
#endif
            GraphicsHelperData.UnlitDecalRenderingData.DecalData.Clear();
            GraphicsHelperData.UnlitDecalRenderingData.DecalSdfData.Clear();
            GraphicsHelperData.UnlitDecalRenderingData.DecalReceiverData.Clear();
        }
    }

}