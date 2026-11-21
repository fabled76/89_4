using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace DeadAir.Editor.Studies
{
    public static class HomeFurnitureShadowInstaller
    {
        // Explicit migration only. Never called by scene open, Play or the room builder.
        public static void Install()
        {
            const string data = "Assets/_Game/Data/JournalistHome/ContactShadows01/";
            var scene = EditorSceneManager.OpenScene("Assets/_Game/Scenes/JournalistHome.unity");
            string[] names = { "Desk", "Chair", "Bed" };
            foreach (string name in names)
                if (GameObject.Find("Furniture/" + name + "_FootAnchor/ContactShadow_Procedural") != null)
                    throw new InvalidOperationException("Saved furniture shadows already exist; preserve Inspector edits.");
            var shader = Shader.Find("DeadAir/Studies/SpriteLightLab/ContactOval");
            if (shader == null) throw new InvalidOperationException("Existing contact-oval shader required.");
            Directory.CreateDirectory(data); AssetDatabase.Refresh();
            var source = GameObject.Find("SingleSoftFloorOval_ReusedMethod").GetComponent<MeshFilter>().sharedMesh;
            var mesh = UnityEngine.Object.Instantiate(source); mesh.name = "FurnitureContactFloorQuad";
            AssetDatabase.CreateAsset(mesh, data + "FurnitureContactFloorQuad.asset");
            float[] radii = { 1, .48f, 1.14f }, depths = { .48f, .34f, .55f }, alphas = { .38f, .30f, .36f };
            for (int i = 0; i < names.Length; i++)
            {
                var root = GameObject.Find("Furniture/" + names[i] + "_FootAnchor").transform;
                var old = root.Find("ContactShadow_Local").GetComponent<SpriteRenderer>();
                var material = new Material(shader) { name = names[i] + "_ContactShadow01" };
                material.SetFloat("_Opacity", alphas[i]); AssetDatabase.CreateAsset(material, data + material.name + ".mat");
                var item = new GameObject("ContactShadow_Procedural"); item.transform.SetParent(root, false);
                item.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = item.AddComponent<MeshRenderer>(); renderer.sharedMaterial = material;
                renderer.sortingLayerID = old.sortingLayerID; renderer.sortingOrder = old.sortingOrder;
                renderer.shadowCastingMode = ShadowCastingMode.Off; renderer.receiveShadows = false;
                var shadow = item.AddComponent<HomeFurnitureContactShadow>();
                shadow.radius = radii[i]; shadow.depthRadius = depths[i]; shadow.opacity = alphas[i]; shadow.Apply();
                old.enabled = false; // Keep the source and its registration, with no double shadow.
            }
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
            Debug.Log("HOME_FURNITURE_CONTACT_SHADOWS_INSTALLED");
        }
    }
}
