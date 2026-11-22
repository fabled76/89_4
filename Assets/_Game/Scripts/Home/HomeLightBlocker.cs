using UnityEngine;

namespace Game894
{
    [System.Flags]
    public enum HomeShadowCategory { None = 0, Architecture = 1, Furniture = 2, Character = 4, All = Architecture | Furniture | Character }

    [ExecuteAlways]
    public sealed class HomeLightBlocker : MonoBehaviour
    {
        public enum Volume { Box, Ellipsoid }
        public Volume volume;
        public HomeShadowCategory category = HomeShadowCategory.Architecture;
        [Tooltip("Live mesh bounds/transform of ONE solid architectural segment. Leave null for a manual proxy volume. Never span an opening.")]
        public MeshFilter geometry;
        public Vector3 localCentre = Vector3.zero;
        public Vector3 localSize = Vector3.one;
        public bool floorShadowOnly;
        [Tooltip("Optional single source for this prop proxy. Null blocks every source.")]
        public HomeLightSource onlySource;
        [Tooltip("Own billboard whose upper surface band is exempt from false self-shadow. Lower parts and other receivers still get occlusion.")]
        public Renderer ignoreReceiver;
        [Min(0), Tooltip("Metres below proxy top exempted on its own billboard; keep this band around the painted tabletop, not the legs.")]
        public float ownSurfaceBandDepth = .2f;
        [Range(0, 1)] public float shadowOpacity = 1;
        [Min(0), Tooltip("Floor shadow reach from volume foot in metres; zero is unlimited. Final quarter fades out.")]
        public float maximumFloorReach;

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
            if (volume == Volume.Ellipsoid) Gizmos.DrawWireSphere(Vector3.zero, .5f);
            else Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
            Gizmos.matrix = old;
        }
    }
}
