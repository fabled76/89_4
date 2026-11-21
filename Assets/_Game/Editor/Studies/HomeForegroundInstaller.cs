using System;
using System.IO;
using System.Linq;
using DeadAir.Studies;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.ProBuilder;
using Object = UnityEngine.Object;

namespace DeadAir.Editor.Studies
{
    // Explicit task integration only; never runs on scene open or Play.
    public static class HomeForegroundInstaller
    {
        const string Scene = "Assets/_Game/Scenes/JournalistHome.unity";
        const string Data = "Assets/_Game/Data/JournalistHome/Foreground01/";
        [Serializable] private sealed class Manifest { public ForegroundAsset[] assets; }
        [Serializable] private sealed class ForegroundAsset
        {
            public string file;
            public float pixels_per_unit;
            public float[] pivot, world_anchor, rotation_degrees;
            public int sorting_order;
        }
        public static void ImportReadyForeground()
        {
            const string art = "Assets/_Game/Art/JournalistHome/Foreground01/";
            if (!File.Exists(art + "source_READY.json")) throw new InvalidOperationException("Pinned READY required.");
            var entry = JsonUtility.FromJson<Manifest>(File.ReadAllText(art + "source_manifest.json")).assets.Single();
            string path = art + Path.GetFileName(entry.file);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite; importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = entry.pixels_per_unit; importer.sRGBTexture = true; importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false; importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.filterMode = FilterMode.Bilinear; importer.wrapMode = TextureWrapMode.Clamp; importer.maxTextureSize = 2048;
            var settings = new TextureImporterSettings(); importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.Custom; settings.spritePivot = new Vector2(entry.pivot[0], entry.pivot[1]);
            settings.spriteMeshType = SpriteMeshType.FullRect; importer.SetTextureSettings(settings); importer.SaveAndReimport();
            var scene = EditorSceneManager.OpenScene(Scene); var foreground = GameObject.Find("Foreground").transform;
            if (foreground.Find("CabinetEdge_Foreground01") != null) throw new InvalidOperationException("Foreground already integrated; preserve saved edits.");
            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (shader == null) throw new InvalidOperationException("Official URP sprite-unlit shader required.");
            var material = new Material(shader); material.name = "CabinetEdge_PrivateUnlit01";
            AssetDatabase.CreateAsset(material, Data + "CabinetEdge_PrivateUnlit01.mat");
            var item = new GameObject("CabinetEdge_Foreground01"); item.transform.SetParent(foreground, false);
            item.transform.position = new Vector3(entry.world_anchor[0], entry.world_anchor[1], entry.world_anchor[2]);
            item.transform.rotation = Quaternion.Euler(entry.rotation_degrees[0], entry.rotation_degrees[1], entry.rotation_degrees[2]);
            var renderer = item.AddComponent<SpriteRenderer>(); renderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            renderer.sharedMaterial = material; renderer.color = Color.white; renderer.sortingOrder = entry.sorting_order;
            if (renderer.bounds.min.x < 3.42f || renderer.sprite == null) throw new InvalidOperationException("Foreground enters the protected traversal margin.");
            // Retain the source experiments, disabled only after a ready, registered replacement exists.
            foreach (Transform child in foreground) if (child != item.transform) child.gameObject.SetActive(false);
            var field = Object.FindFirstObjectByType<LabLightField>();
            field.targets = field.targets.Where(r => r != null && !r.transform.IsChildOf(foreground)).ToArray();
            field.Apply(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
            Debug.Log("HOME_FOREGROUND_READY_IMPORTED_WITH_SAFE_MARGIN");
        }
        public static void InstallCeilingAndBoundary()
        {
            var scene = EditorSceneManager.OpenScene(Scene);
            if (GameObject.Find("Ceiling_RearReveal01") != null) throw new InvalidOperationException("Saved ceiling exists; preserve manual edits.");
            Directory.CreateDirectory(Data); AssetDatabase.Refresh();
            var source = GameObject.Find("Home_LeftBay_Plaster").GetComponent<MeshRenderer>().sharedMaterial;
            var material = new Material(source); material.name = "Ceiling_Home01";
            var tint = source.GetColor("_Tint"); tint.r *= .82f; tint.g *= .82f; tint.b *= .82f;
            material.SetColor("_Tint", tint); AssetDatabase.CreateAsset(material, Data + "Ceiling_Home01.mat");
            var position = new Vector3(0, 2.73f, 1.35f);
            var ceiling = ShapeGenerator.GenerateCube(PivotLocation.Center, new Vector3(7.36f, .06f, .6f));
            ceiling.name = "Ceiling_RearReveal01"; ceiling.transform.SetParent(GameObject.Find("Architecture").transform, false); ceiling.transform.position = position;
            var uv = ceiling.textures.ToArray();
            foreach (var face in ceiling.faces)
            {
                face.manualUV = true;
                foreach (int i in face.distinctIndexes) { var p = ceiling.positions[i] + position; uv[i] = new Vector2(p.x, p.z) / 2; }
            }
            ceiling.textures = uv; ceiling.ToMesh(); ceiling.Refresh(); ceiling.preserveMeshAssetOnDestroy = true;
            var mesh = ceiling.GetComponent<MeshFilter>().sharedMesh; mesh.hideFlags = HideFlags.None; AssetDatabase.CreateAsset(mesh, Data + "Ceiling_RearReveal01.asset");
            var pb = new SerializedObject(ceiling); pb.FindProperty("assetGuid").stringValue = AssetDatabase.AssetPathToGUID(Data + "Ceiling_RearReveal01.asset"); pb.ApplyModifiedPropertiesWithoutUndo();
            var renderer = ceiling.GetComponent<MeshRenderer>(); renderer.sharedMaterial = material; renderer.sortingOrder = -30;
            var field = Object.FindFirstObjectByType<LabLightField>(); field.targets = field.targets.Concat(new Renderer[] { renderer }).ToArray();
            var fade = Object.FindFirstObjectByType<HomeBoundaryFade>(); var serialized = new SerializedObject(fade);
            serialized.FindProperty("roomBounds").boundsValue = new Bounds(new Vector3(0, 1.38f, .025f), new Vector3(7.36f, 2.76f, 3.25f));
            serialized.FindProperty("featherWidth").floatValue = .30f; serialized.FindProperty("topFeatherWidth").floatValue = .38f;
            serialized.FindProperty("floorFeatherWidth").floatValue = .12f; serialized.FindProperty("opacity").floatValue = .70f;
            serialized.ApplyModifiedPropertiesWithoutUndo(); fade.Apply(); field.Apply();
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
            Debug.Log("HOME_CEILING_BOUNDARY_SAVED_WITH_OWNER_FRAMING");
        }
    }
}
