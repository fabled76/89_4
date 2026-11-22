using UnityEngine;

namespace Game894
{
    public sealed class HomeLightReceiver : MonoBehaviour
    {
        public bool receivesLight = true;
        public bool receivesShadows = true;
        [Tooltip("Allow the selected static prop's bounded cast shadow on this renderer.")]
        public bool floorReceiver;
        private Renderer cachedRenderer;
        public Renderer Target => cachedRenderer != null ? cachedRenderer : cachedRenderer = GetComponent<Renderer>();
    }
}
