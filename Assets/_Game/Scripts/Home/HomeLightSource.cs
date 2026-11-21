using UnityEngine;

namespace DeadAir
{
    [ExecuteAlways]
    public sealed class HomeLightSource : MonoBehaviour
    {
        public enum Shape { Point, Spot, Rectangle }
        public Shape shape;
        public bool isOn = true;
        [ColorUsage(false)] public Color color = Color.white;
        [Min(0)] public float intensity = 1;
        [Min(.01f)] public float range = 4;
        [Range(1, 175)] public float innerAngle = 35;
        [Range(1, 175)] public float outerAngle = 65;
        [Tooltip("Full width/height in local X/Y. Height zero makes a strip.")]
        public Vector2 extent = new Vector2(1, .5f);
        public bool castsShadows = true;
        [Min(0), Tooltip("World-space emitter radius; four fixed samples when nonzero. Rectangle uses its extent.")]
        public float shadowSoftness = .035f;
        public float EffectiveIntensity => isActiveAndEnabled && isOn ? Mathf.Max(0, intensity) : 0;

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = color;
            var p = transform.position;
            if (shape == Shape.Point) { Gizmos.DrawWireSphere(p, range); return; }
            if (shape == Shape.Rectangle)
            {
                var previous = Gizmos.matrix; Gizmos.matrix = transform.localToWorldMatrix;
                Gizmos.DrawWireCube(Vector3.zero, new Vector3(extent.x, extent.y, .01f)); Gizmos.matrix = previous;
                Gizmos.DrawLine(p, p + transform.forward * range); return;
            }
            foreach (float angle in new[] { innerAngle, outerAngle })
            {
                float radius = Mathf.Tan(angle * .5f * Mathf.Deg2Rad) * range;
                Vector3 centre = p + transform.forward * range;
                for (int i = 0; i < 24; i++)
                {
                    float a = i * Mathf.PI / 12, b = (i + 1) * Mathf.PI / 12;
                    Vector3 first = centre + (transform.right * Mathf.Cos(a) + transform.up * Mathf.Sin(a)) * radius;
                    Vector3 next = centre + (transform.right * Mathf.Cos(b) + transform.up * Mathf.Sin(b)) * radius;
                    Gizmos.DrawLine(first, next); if (i % 6 == 0) Gizmos.DrawLine(p, first);
                }
            }
        }
    }
}
