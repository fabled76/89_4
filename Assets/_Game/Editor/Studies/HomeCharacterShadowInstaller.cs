using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DeadAir.Editor.Studies
{
    public static class HomeCharacterShadowInstaller
    {
        public static void Install()
        {
            var scene=EditorSceneManager.OpenScene("Assets/_Game/Scenes/JournalistHome.unity");
            var field=UnityEngine.Object.FindFirstObjectByType<HomeLightField>();
            if(field==null)throw new InvalidOperationException("Saved V2 lighting required.");
            if(field.blockerRoot.Find("Character_DynamicFloorShadow")!=null)throw new InvalidOperationException("Character shadow exists; preserve Inspector edits.");
            field.Apply();if(field.ActiveBlockerCount>=HomeLightField.MaxBlockers)throw new InvalidOperationException("No spare blocker slot for character shadow.");
            var actor=UnityEngine.Object.FindFirstObjectByType<HomeCharacterController>();
            var foot=actor.transform.Find("Hero_FootAnchor_Static_R10");
            if(foot==null)throw new InvalidOperationException("Existing R10 foot anchor required.");
            var item=new GameObject("Character_DynamicFloorShadow");item.transform.SetParent(field.blockerRoot,false);
            var blocker=item.AddComponent<HomeLightBlocker>();blocker.volume=HomeLightBlocker.Volume.Ellipsoid;
            blocker.localCentre=new Vector3(0,.85f,0);blocker.localSize=new Vector3(.42f,1.7f,.30f);
            blocker.floorShadowOnly=true;blocker.shadowOpacity=.8f;blocker.maximumFloorReach=2.2f;
            var follower=item.AddComponent<HomeShadowProxyAnchor>();follower.anchor=foot;follower.Apply();
            field.Apply();if(field.OverCapacity)throw new InvalidOperationException("Blocker capacity exceeded.");
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
            Debug.Log("HOME_CHARACTER_DYNAMIC_SHADOW_INSTALLED");
        }
    }
}
