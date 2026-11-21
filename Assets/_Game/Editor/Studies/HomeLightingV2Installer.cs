using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DeadAir.Studies;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DeadAir.Editor.Studies
{
    public static class HomeLightingV2Installer
    {
        const string Scene = "Assets/_Game/Scenes/JournalistHome.unity";
        const string Data = "Assets/_Game/Data/JournalistHome/LightingV2/";
        public static void Install()
        {
            var scene = EditorSceneManager.OpenScene(Scene);
            if (Object.FindFirstObjectByType<HomeLightField>() != null) throw new InvalidOperationException("V2 already installed. Preserve current Inspector edits.");
            var shader = Shader.Find("DeadAir/Home/LightingV2");
            if (shader == null) throw new InvalidOperationException("Home LightingV2 shader missing.");
            Directory.CreateDirectory(Data); AssetDatabase.Refresh();
            var legacy = Object.FindObjectsByType<LabLightField>(FindObjectsSortMode.None);
            var targets = legacy.SelectMany(f => f.targets).Where(r => r != null && r.sharedMaterial.shader.name == "DeadAir/Studies/SpriteLightLab/SharedLightField").Distinct().ToArray();
            var root = new GameObject("HomeLightingV2"); root.transform.SetParent(GameObject.Find("Lighting").transform, false);
            var sources = new GameObject("Sources").transform; sources.SetParent(root.transform, false);
            var blockers = new GameObject("Blockers").transform; blockers.SetParent(root.transform, false);
            var field = root.AddComponent<HomeLightField>(); field.sourceRoot = sources; field.blockerRoot = blockers;
            field.ambient = .22f;
            var window = Light(sources, "Window_Rectangle", HomeLightSource.Shape.Rectangle, new Vector3(-.2f, 1.8f, 2.35f), Vector3.back, new Color(.72f,.83f,1), 2.2f, 5.8f);
            window.extent = new Vector2(1.05f,.65f);
            var spot = Light(sources, "Desk_Spot", HomeLightSource.Shape.Spot, new Vector3(-.5f,1.45f,.6f), new Vector3(.25f,-1,-.35f), new Color(1,.88f,.74f), 2.3f,3.6f);
            spot.innerAngle = 45; spot.outerAngle = 85;
            var point = Light(sources, "Movable_Point", HomeLightSource.Shape.Point, new Vector3(-1.5f,1.8f,1.25f), Vector3.down, new Color(1,.58f,.65f), 1.25f,4.4f);
            var materials = new Dictionary<Material, Material>(); var receivers = new List<HomeLightReceiver>();
            foreach (var target in targets)
            {
                var original = target.sharedMaterial;
                if (!materials.TryGetValue(original, out var material))
                {
                    material = new Material(original) { shader = shader, name = original.name + "_HomeV2" };
                    AssetDatabase.CreateAsset(material, Data + material.name + "_" + AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(original)).Substring(0,8) + ".mat");
                    materials.Add(original,material);
                }
                target.sharedMaterial = material;
                var receiver = target.gameObject.AddComponent<HomeLightReceiver>();
                receiver.floorReceiver = target.name.StartsWith("Floor_Room_"); receivers.Add(receiver);
                // Every solid architectural segment uses LIVE mesh bounds/transform, not a baked screen mask.
                bool solid = target.name.StartsWith("Home_") || target.name.StartsWith("Window_BelowSill_") || target.name == "Window_Header" || target.name == "Exit_Header" || target.name.StartsWith("Ceiling_") || target.name == "WallCeiling";
                if (solid && target.GetComponent<MeshFilter>() != null && target.transform.IsChildOf(GameObject.Find("Architecture").transform))
                {
                    var blocker = new GameObject("Solid_" + target.name).AddComponent<HomeLightBlocker>();
                    blocker.transform.SetParent(blockers,false); blocker.geometry = target.GetComponent<MeshFilter>();
                }
            }
            field.receivers = receivers.ToArray();
            var caster = new GameObject("Desk_Tabletop_Blocker").AddComponent<HomeLightBlocker>();
            caster.transform.SetParent(blockers,false);
            // One thin tabletop proxy, not a solid volume filling the open space between legs.
            caster.geometry = null; caster.floorShadowOnly = false;
            caster.localSize = new Vector3(1.35f,.10f,.90f);
            var anchor = GameObject.Find("Furniture/Desk_FootAnchor").transform;
            caster.transform.SetParent(anchor,false); caster.localCentre = new Vector3(0,.82f,0);
            caster.ignoreReceiver = anchor.Find("Visual").GetComponent<Renderer>();
            // Keep proxy discovery under Blockers while following the anchor through an explicit live reference.
            var follower = caster.gameObject.AddComponent<HomeShadowProxyAnchor>(); follower.anchor = anchor;
            caster.transform.SetParent(blockers,true); follower.Apply();
            foreach (var old in legacy) old.enabled = false;
            var controls = Object.FindFirstObjectByType<HomeLightControls>();
            var settings = new SerializedObject(controls);
            settings.FindProperty("primary").objectReferenceValue = spot;
            settings.FindProperty("secondary").objectReferenceValue = window;
            settings.FindProperty("tertiary").objectReferenceValue = point;
            settings.ApplyModifiedPropertiesWithoutUndo();
            field.Apply(); if (field.OverCapacity) throw new InvalidOperationException("Home exceeds V2 capacity; simplify mapped blockers before saving.");
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
            Debug.Log($"HOME_LIGHT_V2_INSTALLED sources={field.ActiveLightCount} samples={field.SourceSampleCount} blockers={field.ActiveBlockerCount} receivers={receivers.Count}");
        }
        static HomeLightSource Light(Transform parent, string name, HomeLightSource.Shape shape, Vector3 position, Vector3 forward, Color color, float intensity, float range)
        {
            var item = new GameObject(name); item.transform.SetParent(parent,false); item.transform.position = position;
            item.transform.rotation = Quaternion.LookRotation(forward, Mathf.Abs(Vector3.Dot(forward.normalized,Vector3.up)) > .98f ? Vector3.forward : Vector3.up);
            var source = item.AddComponent<HomeLightSource>(); source.shape = shape; source.color = color; source.intensity = intensity; source.range = range; return source;
        }
    }
}
