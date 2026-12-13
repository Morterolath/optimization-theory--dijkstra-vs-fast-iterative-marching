using UnityEngine;

namespace GraphicsHelper.Config
{
    internal class GraphicsHelperSettings : MonoBehaviour
    {
        [SerializeField] internal Material DecalReceiverMaterial;
        [SerializeField] internal Material OverlayMaterial;
        [SerializeField] internal Material OverlayVertColoredMaterial;
        [SerializeField] internal Material ProceduralOverlayMaterial;
        [SerializeField] internal Material TextOverlayMaterial;
        [SerializeField] internal Material TextMaterial;
        [SerializeField] internal Material DecalMaterial_AxisAligned;
    }
}
