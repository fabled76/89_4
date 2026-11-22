using System.Collections.Generic;
using UnityEngine;

namespace Game894
{
    [ExecuteAlways, DefaultExecutionOrder(100)]
    public sealed class HomeLightField : MonoBehaviour
    {
        public const int MaxLights = 8, MaxBlockers = 32;
        [ColorUsage(false)] public Color ambientColor = Color.white;
        [Range(0, 2)] public float ambient = .22f;
        public Transform sourceRoot, blockerRoot;
        [Tooltip("Game camera used to register grounded billboards; null uses Camera.main. Scene-view orbit does not change this projection.")]
        public Camera billboardProjectionCamera;
        public HomeLightReceiver[] receivers = new HomeLightReceiver[0];
        public int ActiveLightCount { get; private set; }
        public int ActiveBlockerCount { get; private set; }
        public int SourceSampleCount { get; private set; }
        public bool OverCapacity { get; private set; }
        private readonly List<HomeLightSource> sources = new List<HomeLightSource>();
        private readonly List<HomeLightBlocker> blockers = new List<HomeLightBlocker>();
        private readonly Vector4[] positions = new Vector4[MaxLights], colors = new Vector4[MaxLights], directions = new Vector4[MaxLights], rights = new Vector4[MaxLights], ups = new Vector4[MaxLights], settings = new Vector4[MaxLights];
        private readonly Matrix4x4[] inverseBoxes = new Matrix4x4[MaxBlockers];
        private readonly Vector4[] blockerInfo = new Vector4[MaxBlockers];
        private readonly Vector4[] blockerLimits = new Vector4[MaxBlockers];
        private readonly Vector4[] blockerOwnSurface = new Vector4[MaxBlockers];
        private readonly Vector4[] blockerCategories = new Vector4[MaxBlockers];
        private MaterialPropertyBlock properties;
        private bool warned;
        private void OnEnable() => Apply();
        private void LateUpdate() => Apply();
        private void OnDisable() => WriteReceivers(0, 0);
        [ContextMenu("Log Lighting Capacity")]
        private void LogLightingCapacity()
        {
            Apply();
            Debug.Log($"Home lighting: {ActiveLightCount}/{MaxLights} lights, {ActiveBlockerCount}/{MaxBlockers} blockers evaluated; overflow={OverCapacity}.", this);
        }

        public void Apply()
        {
            sources.Clear(); blockers.Clear();
            (sourceRoot != null ? sourceRoot : transform).GetComponentsInChildren(false, sources);
            (blockerRoot != null ? blockerRoot : transform).GetComponentsInChildren(false, blockers);
            ActiveLightCount = 0; SourceSampleCount = 0; OverCapacity = false;
            // Keep hierarchy order stable, skipping off/inactive components without retaining stale slots.
            for (int i = sources.Count - 1; i >= 0; i--) if (sources[i].EffectiveIntensity <= 0) sources.RemoveAt(i);
            OverCapacity = sources.Count > MaxLights;
            ActiveLightCount = Mathf.Min(sources.Count, MaxLights);
            for (int i = 0; i < ActiveLightCount; i++)
            {
                var light = sources[i]; var p = light.transform.position; Color rgb = light.color.linear;
                positions[i] = new Vector4(p.x, p.y, p.z, Mathf.Max(.01f, light.range));
                colors[i] = new Vector4(rgb.r, rgb.g, rgb.b, light.EffectiveIntensity);
                var f = light.transform.forward; directions[i] = new Vector4(f.x, f.y, f.z, (float)light.shape);
                Vector3 right = light.transform.right * (light.shape == HomeLightSource.Shape.Rectangle ? Mathf.Abs(light.extent.x) * .3f : light.shadowSoftness * .5f);
                Vector3 up = light.transform.up * (light.shape == HomeLightSource.Shape.Rectangle ? Mathf.Abs(light.extent.y) * .3f : light.shadowSoftness * .5f);
                rights[i] = right; ups[i] = up;
                float inner = Mathf.Clamp(light.innerAngle, 1, 174), outer = Mathf.Clamp(light.outerAngle, inner + .1f, 175);
                int samples = light.shape == HomeLightSource.Shape.Rectangle || light.shadowSoftness > .001f ? 4 : 1;
                settings[i] = new Vector4(Mathf.Cos(inner * .5f * Mathf.Deg2Rad), Mathf.Cos(outer * .5f * Mathf.Deg2Rad), light.castsShadows ? 1 : 0, samples);
                SourceSampleCount += samples;
            }
            ActiveBlockerCount = 0;
            foreach (var blocker in blockers)
            {
                if (!blocker.isActiveAndEnabled) continue;
                int sourceIndex = blocker.onlySource != null ? sources.IndexOf(blocker.onlySource) : -1;
                if (blocker.onlySource != null && (sourceIndex < 0 || sourceIndex >= ActiveLightCount)) continue;
                if (ActiveBlockerCount == MaxBlockers) { OverCapacity = true; break; }
                var volume = blocker.UnitToWorld;
                inverseBoxes[ActiveBlockerCount] = volume.inverse;
                int ignoredReceiver = 0;
                if (blocker.ignoreReceiver != null && receivers != null)
                    for (int r = 0; r < receivers.Length; r++)
                        if (receivers[r] != null && receivers[r].Target == blocker.ignoreReceiver) { ignoredReceiver = r + 1; break; }
                blockerInfo[ActiveBlockerCount] = new Vector4(blocker.floorShadowOnly ? 1 : 0, sourceIndex, (float)blocker.volume, ignoredReceiver);
                var foot = volume.MultiplyPoint3x4(new Vector3(0, -.5f, 0));
                blockerLimits[ActiveBlockerCount] = new Vector4(foot.x, foot.z, Mathf.Max(0, blocker.maximumFloorReach), Mathf.Clamp01(blocker.shadowOpacity));
                var up = ((Vector3)volume.GetColumn(1)).normalized;
                var top = volume.MultiplyPoint3x4(new Vector3(0, .5f, 0));
                blockerOwnSurface[ActiveBlockerCount] = new Vector4(up.x, up.y, up.z, Vector3.Dot(top, up) - Mathf.Max(0, blocker.ownSurfaceBandDepth));
                blockerCategories[ActiveBlockerCount] = new Vector4((int)blocker.category,0,0,0);
                ActiveBlockerCount++;
            }
            if (OverCapacity && !warned) Debug.LogWarning($"Home lighting capacity exceeded: up to {MaxLights} active lights/{MaxBlockers} blockers are evaluated. Disable or consolidate excess volumes.", this);
            warned = OverCapacity;
            WriteReceivers(ActiveLightCount, ActiveBlockerCount);
        }
        private void WriteReceivers(int lightCount, int blockerCount)
        {
            if (receivers == null) return;
            if (properties == null) properties = new MaterialPropertyBlock();
            Color rgb = ambientColor.linear;
            var projectionCamera = billboardProjectionCamera != null ? billboardProjectionCamera : Camera.main;
            int receiverIndex = 0;
            foreach (var receiver in receivers)
            {
                receiverIndex++;
                if (receiver == null || receiver.Target == null) continue;
                var target = receiver.Target; target.GetPropertyBlock(properties);
                properties.SetVector("_HomeAmbient", new Vector4(rgb.r * ambient, rgb.g * ambient, rgb.b * ambient, 0));
                properties.SetFloat("_HomeLightCount", receiver.isActiveAndEnabled && receiver.receivesLight ? lightCount : 0);
                properties.SetFloat("_HomeBlockerCount", receiver.receivesShadows ? blockerCount : 0);
                properties.SetFloat("_HomeUnlit", receiver.isActiveAndEnabled && receiver.receivesLight ? 0 : 1);
                properties.SetFloat("_HomeFloor", receiver.floorReceiver ? 1 : 0);
                properties.SetFloat("_HomeReceiverIndex", receiverIndex);
                properties.SetFloat("_HomeShadowMask", (int)receiver.shadowMask);
                var sprite = target as SpriteRenderer;
                Vector4 shadowFoot = Vector4.zero, shadowGround = Vector4.zero, shadowUp = Vector4.zero;
                if (receiver.groundedBillboard && sprite != null && sprite.sprite != null && projectionCamera != null && projectionCamera.orthographic && Mathf.Abs(projectionCamera.transform.forward.y) > .001f)
                {
                    var bounds = sprite.sprite.bounds;
                    float bottom = sprite.flipY ? -bounds.max.y : bounds.min.y;
                    var foot = sprite.transform.TransformPoint(new Vector3(0,bottom,0));
                    var direction = projectionCamera.transform.forward;
                    var ground = foot + direction * ((receiver.shadowFloorY - foot.y) / direction.y);
                    shadowFoot = new Vector4(foot.x,foot.y,foot.z,1);
                    shadowGround = new Vector4(ground.x,receiver.shadowFloorY,ground.z,0);
                    shadowUp = sprite.transform.up;
                }
                properties.SetVector("_HomeShadowFoot", shadowFoot); properties.SetVector("_HomeShadowGround", shadowGround); properties.SetVector("_HomeShadowUp", shadowUp);
                properties.SetVector("_LabSpriteFlip", new Vector4(sprite != null && sprite.flipX ? -1 : 1, sprite != null && sprite.flipY ? -1 : 1, 0, 0));
                properties.SetVectorArray("_HomePositions", positions); properties.SetVectorArray("_HomeColors", colors);
                properties.SetVectorArray("_HomeDirections", directions); properties.SetVectorArray("_HomeRights", rights); properties.SetVectorArray("_HomeUps", ups); properties.SetVectorArray("_HomeSettings", settings);
                // Fresh keys avoid inheriting a fixed16-element MPB array across an Editor reload.
                properties.SetMatrixArray("_HomeOcclusionWorldToUnit", inverseBoxes); properties.SetVectorArray("_HomeOcclusionMetadata", blockerInfo);
                properties.SetVectorArray("_HomeOcclusionLimits", blockerLimits);
                properties.SetVectorArray("_HomeOcclusionSelfSurface", blockerOwnSurface);
                properties.SetVectorArray("_HomeOcclusionCategories", blockerCategories);
                target.SetPropertyBlock(properties);
            }
        }
    }
}
