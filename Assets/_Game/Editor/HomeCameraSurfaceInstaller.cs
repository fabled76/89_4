using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace DeadAir.Editor
{
    public static class HomeCameraSurfaceInstaller
    {
        [Serializable] private sealed class SurfaceScaleSettings
        {
            public string delivery_id;
            public float[] floor_UvTransform, lower_wall_UvTransform, wall_UvTransform;
            public bool keep_existing_material_tints;
        }
        [Serializable] private sealed class ReadyMetadata { public string status, delivery_id; }

        public static void ImportSurfaceRevision02()
        {
            const string art = "Assets/_Game/Art/JournalistHome/Surfaces/Polish02/";
            const string folder = "Assets/_Game/Data/JournalistHome/Materials/";
            var ready = JsonUtility.FromJson<ReadyMetadata>(File.ReadAllText(art + "source_READY.json"));
            var settings = JsonUtility.FromJson<SurfaceScaleSettings>(File.ReadAllText(art + "settings.json"));
            if (ready.delivery_id != "HOME_SURFACES_02" || !ready.status.StartsWith("READY") || settings.delivery_id != ready.delivery_id || !settings.keep_existing_material_tints)
                throw new InvalidOperationException("Published R02 contract with preserved material tints required.");
            Directory.CreateDirectory(folder + "SurfacePolish02"); AssetDatabase.Refresh();
            foreach (string name in new[] { "Stucco_HomeR02", "Wood_WideBoardsR02" })
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(art + name + ".png");
                importer.textureType = TextureImporterType.Default; importer.sRGBTexture = true;
                importer.wrapMode = TextureWrapMode.Repeat; importer.mipmapEnabled = true;
                importer.filterMode = FilterMode.Trilinear; importer.maxTextureSize = 2048;
                importer.textureCompression = TextureImporterCompression.Uncompressed; importer.SaveAndReimport();
            }
            var scene = EditorSceneManager.OpenScene(JournalistHomeIntegration.ScenePath);
            foreach (string name in new[] { "Warm_Plaster", "Wood_Floor", "Wood_LowerWall" })
            {
                var source = AssetDatabase.LoadAssetAtPath<Material>(folder + name + ".mat");
                var firstRevision = AssetDatabase.LoadAssetAtPath<Material>(folder + "SurfacePolish01/" + name + "_Polish01.mat");
                Material previous = null;
                foreach (var root in scene.GetRootGameObjects())
                foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
                foreach (var assigned in renderer.sharedMaterials)
                {
                    if (!renderer.enabled || !renderer.gameObject.activeInHierarchy || (assigned != source && assigned != firstRevision)) continue;
                    if (previous != null && previous != assigned) throw new InvalidOperationException("Mixed active source materials require review: " + name);
                    previous = assigned;
                }
                if (previous == null) throw new InvalidOperationException("No active source surface found: " + name);
                string destination = folder + "SurfacePolish02/" + name + "_Polish02.mat";
                if (File.Exists(destination)) throw new InvalidOperationException("Preserve saved R02 material edits: " + destination);
                var copy = new Material(previous);
                var uv = name == "Warm_Plaster" ? settings.wall_UvTransform : name == "Wood_Floor" ? settings.floor_UvTransform : settings.lower_wall_UvTransform;
                if (uv == null || uv.Length != 4 || uv[0] <= 0 || uv[1] <= 0) throw new InvalidOperationException("Explicit positive per-surface UV contract required.");
                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(art + (name == "Warm_Plaster" ? "Stucco_HomeR02" : "Wood_WideBoardsR02") + ".png");
                copy.name = name + "_Polish02";
                copy.SetTexture("_MainTex", texture); SetLegacyBaseMap(copy, texture);
                copy.SetVector("_UvTransform", new Vector4(uv[0], uv[1], uv[2], uv[3]));
                AssetDatabase.CreateAsset(copy, destination);
                if (copy.GetColor("_Tint") != previous.GetColor("_Tint")) throw new InvalidOperationException("Current owner material tint changed.");
                foreach (var root in scene.GetRootGameObjects())
                foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
                {
                    var assigned = renderer.sharedMaterials; bool changed = false;
                    for (int i = 0; i < assigned.Length; i++) if (assigned[i] == source || assigned[i] == firstRevision) { assigned[i] = copy; changed = true; }
                    if (changed) renderer.sharedMaterials = assigned;
                }
            }
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
            Debug.Log("HOME_SURFACES_R02_IMPORTED_WITH_PUBLISHED_SCALE_AND_OWNER_TINTS");
        }
        public static void RebindImportedSurfaces()
        {
            ConfigureTextures();
            var scene = EditorSceneManager.OpenScene(JournalistHomeIntegration.ScenePath);
            foreach (string name in new[] { "Warm_Plaster", "Wood_Floor", "Wood_LowerWall" })
            {
                const string folder = "Assets/_Game/Data/JournalistHome/Materials/";
                var original = AssetDatabase.LoadAssetAtPath<Material>(folder + name + ".mat");
                var copy = AssetDatabase.LoadAssetAtPath<Material>(folder + "SurfacePolish01/" + name + "_Polish01.mat");
                if (copy == null || copy.GetColor("_Tint") != original.GetColor("_Tint") || copy.GetVector("_UvTransform") != original.GetVector("_UvTransform")) throw new InvalidOperationException("Owner tint or UV changed; preserve and review before rebinding.");
                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Game/Art/JournalistHome/Surfaces/Polish01/" + (name == "Warm_Plaster" ? "Stucco" : "Wood") + "_HomePolish01.png");
                copy.SetTexture("_MainTex", texture); SetLegacyBaseMap(copy, texture); EditorUtility.SetDirty(copy);
                foreach (var root in scene.GetRootGameObjects())
                foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
                {
                    var assigned = renderer.sharedMaterials; bool changed = false;
                    for (int i = 0; i < assigned.Length; i++) if (assigned[i] == original) { assigned[i] = copy; changed = true; }
                    if (changed) renderer.sharedMaterials = assigned;
                }
            }
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
        }
        public static void ImportSurfaces()
        {
            const string art = "Assets/_Game/Art/JournalistHome/Surfaces/Polish01/";
            const string materials = "Assets/_Game/Data/JournalistHome/Materials/";
            Directory.CreateDirectory(materials + "SurfacePolish01"); AssetDatabase.Refresh();
            foreach (string name in new[] { "Stucco_HomePolish01", "Wood_HomePolish01" })
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(art + name + ".png");
                importer.textureType = TextureImporterType.Default; importer.sRGBTexture = true;
                importer.wrapMode = TextureWrapMode.Repeat; importer.mipmapEnabled = true;
                importer.filterMode = FilterMode.Trilinear; importer.maxTextureSize = 2048;
                importer.textureCompression = TextureImporterCompression.Uncompressed; importer.SaveAndReimport();
            }
            var scene = EditorSceneManager.OpenScene(JournalistHomeIntegration.ScenePath);
            foreach (string name in new[] { "Warm_Plaster", "Wood_Floor", "Wood_LowerWall" })
            {
                var original = AssetDatabase.LoadAssetAtPath<Material>(materials + name + ".mat");
                string destination = materials + "SurfacePolish01/" + name + "_Polish01.mat";
                if (File.Exists(destination)) throw new InvalidOperationException("Preserve existing surface material: " + destination);
                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(art + (name == "Warm_Plaster" ? "Stucco" : "Wood") + "_HomePolish01.png");
                var copy = new Material(original); copy.name = name + "_Polish01"; copy.SetTexture("_MainTex", texture);
                // Keep a serialized legacy BaseMap slot in sync without pretending it is a live shader control.
                var data = new SerializedObject(copy); var slots = data.FindProperty("m_SavedProperties.m_TexEnvs");
                for (int i = 0; i < slots.arraySize; i++)
                {
                    var slot = slots.GetArrayElementAtIndex(i);
                    if (slot.FindPropertyRelative("first").stringValue == "_BaseMap") slot.FindPropertyRelative("second.m_Texture").objectReferenceValue = texture;
                }
                data.ApplyModifiedPropertiesWithoutUndo(); AssetDatabase.CreateAsset(copy, destination);
                if (copy.GetColor("_Tint") != original.GetColor("_Tint") || copy.GetVector("_UvTransform") != original.GetVector("_UvTransform")) throw new InvalidOperationException("Tint/UV changed.");
                foreach (var root in scene.GetRootGameObjects())
                foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
                {
                    var assigned = renderer.sharedMaterials; bool changed = false;
                    for (int i = 0; i < assigned.Length; i++) if (assigned[i] == original) { assigned[i] = copy; changed = true; }
                    if (changed) renderer.sharedMaterials = assigned;
                }
            }
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
            Debug.Log("HOME_SURFACES_IMPORTED_WITH_OWNER_TINTS_AND_UVS");
        }
        private static void ConfigureTextures()
        {
            foreach (string name in new[] { "Stucco", "Wood" })
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath("Assets/_Game/Art/JournalistHome/Surfaces/Polish01/" + name + "_HomePolish01.png");
                importer.textureType = TextureImporterType.Default; importer.sRGBTexture = true;
                importer.wrapMode = TextureWrapMode.Repeat; importer.mipmapEnabled = true;
                importer.filterMode = FilterMode.Trilinear; importer.maxTextureSize = 2048;
                importer.textureCompression = TextureImporterCompression.Uncompressed; importer.SaveAndReimport();
            }
        }
        private static void SetLegacyBaseMap(Material material, Texture texture)
        {
            var data = new SerializedObject(material); var slots = data.FindProperty("m_SavedProperties.m_TexEnvs");
            for (int i = 0; i < slots.arraySize; i++)
            {
                var slot = slots.GetArrayElementAtIndex(i);
                if (slot.FindPropertyRelative("first").stringValue == "_BaseMap") slot.FindPropertyRelative("second.m_Texture").objectReferenceValue = texture;
            }
            data.ApplyModifiedPropertiesWithoutUndo();
        }
        public static void InstallCamera()
        {
            var scene = EditorSceneManager.OpenScene(JournalistHomeIntegration.ScenePath);
            var camera = Object.FindFirstObjectByType<Camera>();
            if (camera.GetComponent<HomeCameraFollow>() != null) throw new InvalidOperationException("Camera already configured; preserve saved owner adjustments.");
            var follow = camera.gameObject.AddComponent<HomeCameraFollow>();
            Assign(follow, "target", Object.FindFirstObjectByType<HomeCharacterController>().transform);
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad); quad.name = "BoundaryTransition_WorldAnchored";
            quad.transform.SetParent(camera.transform.parent.parent, false);
            quad.transform.SetPositionAndRotation(camera.transform.position + camera.transform.forward * 2, camera.transform.rotation);
            quad.transform.localScale = new Vector3(18, 12, 1);
            Object.DestroyImmediate(quad.GetComponent<Collider>());
            var shader = Shader.Find("DeadAir/Home/BoundaryFade");
            if (shader == null) throw new InvalidOperationException("Boundary shader missing.");
            var material = new Material(shader); AssetDatabase.CreateAsset(material, "Assets/_Game/Data/JournalistHome/Integration/HomeBoundaryFade.mat");
            var renderer = quad.GetComponent<MeshRenderer>(); renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off; renderer.receiveShadows = false; renderer.sortingOrder = 250;
            var fade = quad.AddComponent<HomeBoundaryFade>(); Assign(fade, "view", camera); fade.Apply();
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
            Debug.Log("HOME_CAMERA_BOUNDARY_SAVED");
        }
        private static void Assign(Object target, string field, Object value)
        {
            var data = new SerializedObject(target); data.FindProperty(field).objectReferenceValue = value; data.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
