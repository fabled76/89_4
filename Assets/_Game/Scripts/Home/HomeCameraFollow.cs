using UnityEngine;

namespace Game894
{
    [RequireComponent(typeof(Camera))]
    public sealed class HomeCameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector2 roomHorizontalLimits = new Vector2(-3.68f, 3.68f);
        [SerializeField, Min(0)] private float deadZoneHalfWidth = .7f;
        [SerializeField, Min(.01f)] private float smoothTime = .25f;
        private Camera view;
        private float velocity;
        public Vector2 CameraLimits
        {
            get
            {
                if (view == null) view = GetComponent<Camera>();
                float min = Mathf.Min(roomHorizontalLimits.x, roomHorizontalLimits.y);
                float max = Mathf.Max(roomHorizontalLimits.x, roomHorizontalLimits.y);
                float extent = view.orthographicSize * view.aspect;
                if (max - min <= extent * 2) return Vector2.one * ((min + max) * .5f);
                return new Vector2(min + extent, max - extent);
            }
        }
        private void OnEnable() { view = GetComponent<Camera>(); Snap(); }
        private void LateUpdate() => Follow(false);
        public void Snap() { velocity = 0; Follow(true); }
        private void Follow(bool snap)
        {
            if (target == null || !view.orthographic) return;
            var p = transform.position;
            float delta = target.position.x - p.x;
            float desired = Mathf.Abs(delta) > deadZoneHalfWidth
                ? target.position.x - Mathf.Sign(delta) * deadZoneHalfWidth : p.x;
            var limits = CameraLimits;
            desired = Mathf.Clamp(desired, limits.x, limits.y);
            p.x = snap ? desired : Mathf.SmoothDamp(p.x, desired, ref velocity, smoothTime);
            p.x = Mathf.Clamp(p.x, limits.x, limits.y);
            transform.position = p; // Preserve owner height/depth/rotation, including while the gait bobs.
        }
    }
}
