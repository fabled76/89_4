using UnityEngine;

namespace Game894
{
    // A local floor patch, carried by the furniture's FootAnchor; no light or physics simulation.
    [ExecuteAlways, RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class HomeFurnitureContactShadow : MonoBehaviour
    {
        [Min(.01f)] public float radius = 1;
        [Min(.01f)] public float depthRadius = .45f;
        [Range(0, .6f)] public float opacity = .38f;
        public Vector3 localFloorOffset = new Vector3(0, .008f, 0);
        private MaterialPropertyBlock properties;

        private void OnEnable() => Apply();
        private void OnValidate() => Apply();
        private void LateUpdate() => Apply();

        public void Apply()
        {
            transform.localPosition = localFloorOffset;
            transform.localRotation = Quaternion.identity;
            transform.localScale = new Vector3(Mathf.Max(.01f, radius), 1, Mathf.Max(.01f, depthRadius));
            if (properties == null) properties = new MaterialPropertyBlock();
            var renderer = GetComponent<MeshRenderer>();
            renderer.GetPropertyBlock(properties);
            properties.SetFloat("_Opacity", Mathf.Clamp(opacity, 0, .6f));
            renderer.SetPropertyBlock(properties);
        }
    }
}
