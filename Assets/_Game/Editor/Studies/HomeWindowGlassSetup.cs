using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace DeadAir.Editor.Studies
{
    public static class HomeWindowGlassSetup
    {
        private const string Data="Assets/_Game/Data/JournalistHome/WindowGlass";

        [MenuItem("89.4/Home Lighting/Add Window Glass")]
        public static void Apply()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Exit Play mode before adding window glass.");
            var scene=EditorSceneManager.GetActiveScene();
            if(scene.path!="Assets/_Game/Scenes/JournalistHome.unity")
                throw new InvalidOperationException("Open JournalistHome. This operation never reloads the scene.");
            var frame=GameObject.Find("Props/Window_SeparateFrameAndCurtains_MISSING_ART/WindowFrame_Artwork_V02");
            if(frame==null)throw new InvalidOperationException("Existing V02 window frame is required.");
            var existing=frame.transform.Find("WindowGlass");
            if(existing!=null){Selection.activeGameObject=existing.gameObject;return;}
            var shader=Shader.Find("DeadAir/Home/WindowGlass");
            if(shader==null || !shader.isSupported)throw new InvalidOperationException("WindowGlass shader is not ready.");
            if(!AssetDatabase.IsValidFolder(Data))AssetDatabase.CreateFolder("Assets/_Game/Data/JournalistHome","WindowGlass");
            var material=AssetDatabase.LoadAssetAtPath<Material>(Data+"/WindowGlass.mat");
            if(material==null)
            {
                material=new Material(shader){name="WindowGlass"};
                AssetDatabase.CreateAsset(material,Data+"/WindowGlass.mat");
            }
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(Data+"/WindowPane.asset");
            if(mesh==null)
            {
                mesh=new Mesh {name="WindowPane"};
                mesh.vertices=new[]{new Vector3(-.5f,-.5f,0),new Vector3(.5f,-.5f,0),new Vector3(.5f,.5f,0),new Vector3(-.5f,.5f,0)};
                mesh.uv=new[]{Vector2.zero,Vector2.right,Vector2.one,Vector2.up};
                mesh.triangles=new[]{0,2,1,0,3,2};mesh.RecalculateNormals();mesh.RecalculateBounds();
                AssetDatabase.CreateAsset(mesh,Data+"/WindowPane.asset");
            }
            var root=new GameObject("WindowGlass");Undo.RegisterCreatedObjectUndo(root,"Add window glass");
            root.transform.SetParent(frame.transform,false);
            // Two panes stop short of the existing centre mullion; the frame and curtains draw in front.
            foreach(float side in new[]{-1f,1f})
            {
                var pane=new GameObject(side<0?"Pane_Left":"Pane_Right");
                pane.transform.SetParent(root.transform,false);
                pane.transform.localPosition=new Vector3(side*.41f,0,.035f);
                pane.transform.localScale=new Vector3(.77f,1.10f,1);
                pane.AddComponent<MeshFilter>().sharedMesh=mesh;
                var renderer=pane.AddComponent<MeshRenderer>();renderer.sharedMaterial=material;
                var frameRenderer=frame.GetComponent<SpriteRenderer>();
                renderer.sortingLayerID=frameRenderer.sortingLayerID;renderer.sortingOrder=frameRenderer.sortingOrder-1;
                renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
            }
            Undo.FlushUndoRecordObjects();EditorSceneManager.MarkSceneDirty(scene);
            AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene);Selection.activeGameObject=root;
            Debug.Log("Two transparent window panes added and saved. Existing window, lights and camera preserved.",root);
        }
    }
}
