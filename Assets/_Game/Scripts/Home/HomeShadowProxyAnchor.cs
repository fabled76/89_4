using UnityEngine;

namespace DeadAir
{
    [ExecuteAlways, DefaultExecutionOrder(50)]
    public sealed class HomeShadowProxyAnchor : MonoBehaviour
    {
        public Transform anchor;
        private void OnEnable() => Apply();
        private void LateUpdate() => Apply();
        public void Apply()
        {
            if (anchor == null) return;
            transform.SetPositionAndRotation(anchor.position, anchor.rotation);
            transform.localScale = anchor.lossyScale;
        }
    }
}
