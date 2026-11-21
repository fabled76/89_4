using UnityEngine;

namespace DeadAir
{
    [ExecuteAlways]
    public sealed class HomeLightBlocker : MonoBehaviour
    {
        [Tooltip("Live mesh bounds/transform of ONE solid architectural segment. Leave null for a manual proxy box. Never span an opening.")]
        public MeshFilter geometry;
        public Vector3 localCentre = Vector3.zero;
        public Vector3 localSize = Vector3.one;
        public bool floorShadowOnly;
        [Tooltip("Optional single source for this prop proxy. Null blocks every source.")]
        public HomeLightSource onlySource;

        public Matrix4x4 UnitToWorld
        {
            get
            {
                var bounds = geometry != null && geometry.sharedMesh != null ? geometry.sharedMesh.bounds : new Bounds(localCentre, localSize);
                var size = bounds.size;
                size = new Vector3(Mathf.Max(.001f, Mathf.Abs(size.x)), Mathf.Max(.001f, Mathf.Abs(size.y)), Mathf.Max(.001f, Mathf.Abs(size.z)));
                return (geometry != null ? geometry.transform.localToWorldMatrix : transform.localToWorldMatrix) * Matrix4x4.TRS(bounds.center, Quaternion.identity, size);
            }
        }
        private void OnDrawGizmosSelected()
        {
            var old = Gizmos.matrix; Gizmos.matrix = UnitToWorld;
            Gizmos.color = floorShadowOnly ? Color.yellow : Color.cyan;
            Gizmos.DrawWireCube(Vector3.zero, Vector3.one); Gizmos.matrix = old;
        }
    }
}
