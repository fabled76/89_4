using UnityEngine;

namespace DeadAir
{
    [ExecuteAlways, RequireComponent(typeof(MeshRenderer))]
    public sealed class HomeBoundaryFade : MonoBehaviour
    {
        [SerializeField] private Camera view;
        [SerializeField] private Bounds roomBounds = new Bounds(new Vector3(0, 1.35f, -.05f), new Vector3(7.36f, 2.7f, 3.1f));
        [SerializeField] private Color exteriorTint = new Color(41f / 255, 35f / 255, 61f / 255, 1);
        [SerializeField, Min(.01f)] private float featherWidth = .22f;
        [SerializeField, Min(0), Tooltip("Top feather in world metres; zero inherits Feather Width.")] private float topFeatherWidth;
        [SerializeField, Min(0), Tooltip("Front floor feather in projected world metres; zero inherits Feather Width. Keep clear of feet.")] private float floorFeatherWidth;
        [SerializeField, Range(0, 1)] private float opacity = 1;
        private MaterialPropertyBlock properties;
        private void OnEnable() => Apply();
        private void LateUpdate() => Apply();
        private void OnValidate() => Apply();
        public void Apply()
        {
            if (view == null) return;
            var renderer = GetComponent<MeshRenderer>();
            if (renderer == null) return;
            var up = view.transform.up;
            float low = float.PositiveInfinity, high = float.NegativeInfinity;
            for (int i = 0; i < 8; i++)
            {
                var corner = roomBounds.center + Vector3.Scale(roomBounds.extents,
                    new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                float projected = Vector3.Dot(corner, up); low = Mathf.Min(low, projected); high = Mathf.Max(high, projected);
            }
            if (properties == null) properties = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(properties);
            properties.SetVector("_RoomRect", new Vector4(roomBounds.min.x, roomBounds.max.x, low, high));
            properties.SetVector("_RoomUp", up);
            Color linear = exteriorTint.linear;
            properties.SetVector("_ExteriorTint", new Vector4(linear.r, linear.g, linear.b, opacity));
            properties.SetVector("_FeatherWidths", new Vector4(Mathf.Max(.01f, featherWidth),
                topFeatherWidth > 0 ? topFeatherWidth : featherWidth,
                floorFeatherWidth > 0 ? floorFeatherWidth : featherWidth, 0));
            renderer.SetPropertyBlock(properties);
            view.backgroundColor = exteriorTint;
        }
    }
}
