using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DeadAir.Editor.Studies
{
    public static class HomeDeskOcclusionFix
    {
        [MenuItem("89.4/Home Lighting/Repair Desk Tabletop Blocker")]
        public static void Apply()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Repair the saved scene outside Play mode.");
            var scene=EditorSceneManager.GetActiveScene();
            if(scene.path!="Assets/_Game/Scenes/JournalistHome.unity")throw new InvalidOperationException("Open JournalistHome first. This repair never replaces the current scene.");
            var field=UnityEngine.Object.FindFirstObjectByType<HomeLightField>();
            if(field==null)throw new InvalidOperationException("Existing V2 field required.");
            var item=field.blockerRoot.Find("Desk_StaticProxy_FloorOnly") ?? field.blockerRoot.Find("Desk_Tabletop_Blocker");
            if(item==null)throw new InvalidOperationException("Existing desk proxy required; no duplicate will be created.");
            var blocker=item.GetComponent<HomeLightBlocker>();
            Undo.RecordObjects(new UnityEngine.Object[]{item.gameObject,blocker},"Repair desk tabletop light blocker");
            item.name="Desk_Tabletop_Blocker";blocker.floorShadowOnly=false;blocker.onlySource=null;
            blocker.localCentre=new Vector3(0,.82f,0);blocker.localSize=new Vector3(1.35f,.10f,.90f);
            blocker.ignoreReceiver=GameObject.Find("Furniture/Desk_FootAnchor/Visual").GetComponent<Renderer>();
            blocker.ownSurfaceBandDepth=.2f;
            field.Apply();if(field.OverCapacity)throw new InvalidOperationException("Unexpected blocker overflow.");
            Selection.activeGameObject=item.gameObject;
            Undo.FlushUndoRecordObjects();
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
            Debug.Log("Desk tabletop blocker repaired and saved in the current Editor scene. Other scene edits retained.",blocker);
        }
    }
}
