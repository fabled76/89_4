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
