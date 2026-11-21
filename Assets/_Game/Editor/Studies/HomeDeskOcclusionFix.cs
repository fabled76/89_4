using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DeadAir.Editor.Studies
{
    public static class HomeDeskOcclusionFix
    {
        public static void Apply()
        {
            var scene=EditorSceneManager.OpenScene("Assets/_Game/Scenes/JournalistHome.unity");
            var field=UnityEngine.Object.FindFirstObjectByType<HomeLightField>();
            var item=field.blockerRoot.Find("Desk_StaticProxy_FloorOnly");
            if(item==null)throw new InvalidOperationException("Original desk proxy required; already fixed or manually renamed.");
            var blocker=item.GetComponent<HomeLightBlocker>();
            item.name="Desk_Tabletop_Blocker";blocker.floorShadowOnly=false;blocker.onlySource=null;
            blocker.localCentre=new Vector3(0,.82f,0);blocker.localSize=new Vector3(1.35f,.10f,.90f);
            blocker.ignoreReceiver=GameObject.Find("Furniture/Desk_FootAnchor/Visual").GetComponent<Renderer>();
            field.Apply();if(field.OverCapacity)throw new InvalidOperationException("Unexpected blocker overflow.");
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        }
    }
}
