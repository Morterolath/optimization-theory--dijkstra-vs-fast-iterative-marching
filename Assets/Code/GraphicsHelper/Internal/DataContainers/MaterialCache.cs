using GraphicsHelper.Config;
using UnityEngine;

namespace GraphicsHelper
{
    internal struct MaterialCache
    {
        internal Material OverlayMaterial;
        internal Material ProceduralOverlayMaterial;
        internal Material TextOverlayMaterial;
        internal Material TextMaterial;
        internal Material DecalMaterial_AxisAligned;
        internal Material DecalReceiverMaterial;
        internal MaterialCache(int dummy)
        {
            GraphicsHelperSettings settings = Object.FindFirstObjectByType<GraphicsHelperSettings>(FindObjectsInactive.Include);

            OverlayMaterial = settings.OverlayMaterial;
            ProceduralOverlayMaterial = settings.ProceduralOverlayMaterial;
            TextOverlayMaterial = settings.TextOverlayMaterial;
            TextMaterial = settings.TextMaterial; 
            DecalMaterial_AxisAligned = settings.DecalMaterial_AxisAligned;
            DecalReceiverMaterial = settings.DecalReceiverMaterial;
        }
    }
}