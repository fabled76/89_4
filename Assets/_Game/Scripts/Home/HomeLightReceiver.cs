using UnityEngine;

namespace Game894
{
    public sealed class HomeLightReceiver : MonoBehaviour
    {
        public bool receivesLight = true;
        public bool receivesShadows = true;
        public HomeShadowCategory shadowMask = HomeShadowCategory.All;
        [Tooltip("Reconstruct an upright sampling plane above the visible sprite foot projected onto the floor. Rendering/alpha/position stay unchanged.")]
        public bool groundedBillboard;
        public float shadowFloorY;
        [Tooltip("Accept floor-only caster volumes. Use for actual floor receivers, not raised prop sprites.")]
        public bool floorReceiver;
        private Renderer cachedRenderer;
        public Renderer Target => cachedRenderer != null ? cachedRenderer : cachedRenderer = GetComponent<Renderer>();
    }
}
