using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game894.Editor.Studies
{
    public static class HomeShadowReceiverRepair
    {
        [MenuItem("89.4/Home Lighting/Repair Hero And Bag Shadow Receivers")]
        public static void Apply()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play mode before repairing the saved scene.");
            var scene=EditorSceneManager.GetActiveScene();
            if(scene.path!="Assets/_Game/Scenes/JournalistHome.unity")throw new InvalidOperationException("Open JournalistHome first; no scene will be reloaded.");
            var field=UnityEngine.Object.FindFirstObjectByType<HomeLightField>();
            var hero=GameObject.Find("Actor/PlayerBody/Hero_FootAnchor_Static_R10/Visual_StaticIdle_ReplaceWithPinnedClips");
            if(hero==null)hero=UnityEngine.Object.FindFirstObjectByType<HomeCharacterController>().GetComponentInChildren<SpriteRenderer>().gameObject;
            var heroReceiver=hero.GetComponent<HomeLightReceiver>();
            var bag=GameObject.Find("Props/TravelBag_FootAnchor_LegacyPrelit/Visual_CompatibilityPending");
            if(bag==null)throw new InvalidOperationException("Existing bag renderer required.");
            var bagReceiver=bag.GetComponent<HomeLightReceiver>();
            Undo.RecordObjects(new UnityEngine.Object[]{field,heroReceiver,bagReceiver},"Repair shadow receiver registration");
            heroReceiver.shadowMask=HomeShadowCategory.Architecture;
            bagReceiver.shadowMask=HomeShadowCategory.All;bagReceiver.receivesLight=true;bagReceiver.receivesShadows=true;
            bagReceiver.floorReceiver=false;bagReceiver.groundedBillboard=true;bagReceiver.shadowFloorY=0;
            field.billboardProjectionCamera=Camera.main;
            foreach(var blocker in field.blockerRoot.GetComponentsInChildren<HomeLightBlocker>(true))
            {
                if(blocker.name=="Desk_Tabletop_Blocker" || blocker.name=="Chair_Blocker" || blocker.name=="Bed_Blocker")
                {Undo.RecordObject(blocker,"Classify furniture shadow");blocker.category=HomeShadowCategory.Furniture;}
                else if(blocker.name=="Character_DynamicFloorShadow")
                {Undo.RecordObject(blocker,"Classify character shadow");blocker.category=HomeShadowCategory.Character;}
            }
            field.Apply();Undo.FlushUndoRecordObjects();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            Selection.activeGameObject=bag;Debug.Log("Hero furniture-shadow mask and grounded bag receiver repaired and saved.",bagReceiver);
        }
        public static void ApplyToSavedScene()
        {
            EditorSceneManager.OpenScene("Assets/_Game/Scenes/JournalistHome.unity");Apply();
        }
    }
}
