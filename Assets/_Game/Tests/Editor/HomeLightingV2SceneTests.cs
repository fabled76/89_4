using System.Linq;
using DeadAir.Studies;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DeadAir.Tests
{
    public sealed class HomeLightingV2SceneTests
    {
        [Test] public void SavedV2ReopensWithoutLegacyStackingOrMissingReferences()
        {
            var scene=EditorSceneManager.OpenScene("Assets/_Game/Scenes/JournalistHome.unity");
            var all=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).ToArray();
            foreach(var t in all)Assert.That(UnityEditor.GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject),Is.Zero,t.name);
            var field=Object.FindFirstObjectByType<HomeLightField>();Assert.That(field,Is.Not.Null);field.Apply();
            Assert.That(field.ActiveLightCount,Is.EqualTo(3));Assert.That(field.ActiveBlockerCount,Is.InRange(2,HomeLightField.MaxBlockers));Assert.That(field.OverCapacity,Is.False);
            Assert.That(Object.FindObjectsByType<LabLightField>(FindObjectsSortMode.None).All(f=>!f.enabled),Is.True);
            Assert.That(Object.FindObjectsByType<LabContactOval>(FindObjectsSortMode.None).Length,Is.EqualTo(1));
            Assert.That(Object.FindObjectsByType<HomeFurnitureContactShadow>(FindObjectsSortMode.None).Length,Is.EqualTo(3));
            foreach(var receiver in field.receivers)
            {
                Assert.That(receiver.Target,Is.Not.Null);Assert.That(receiver.Target.sharedMaterial.shader.name,Is.EqualTo("DeadAir/Home/LightingV2"));
                Assert.That(receiver.Target.sharedMaterial.HasProperty("_MainTex"),Is.True,receiver.name);
                // Plain-color trim legitimately uses the shader's default white texture.
                if(receiver.floorReceiver || receiver.name.EndsWith("_Plaster"))
                    Assert.That(receiver.Target.sharedMaterial.GetTexture("_MainTex"),Is.Not.Null,receiver.name);
                Assert.That(receiver.transform.IsChildOf(GameObject.Find("Foreground").transform),Is.False);
            }
            foreach(var blocker in field.blockerRoot.GetComponentsInChildren<HomeLightBlocker>())
            {
                Assert.That(Mathf.Abs(blocker.UnitToWorld.determinant),Is.GreaterThan(.0000001f),blocker.name);
                var follower=blocker.GetComponent<HomeShadowProxyAnchor>();
                if(follower!=null)Assert.That(follower.anchor,Is.Not.Null,blocker.name);
            }
            var tabletop=field.blockerRoot.Find("Desk_Tabletop_Blocker").GetComponent<HomeLightBlocker>();
            Assert.That(tabletop.onlySource,Is.Null);Assert.That(tabletop.floorShadowOnly,Is.False);Assert.That(tabletop.ignoreReceiver,Is.Not.Null);
            Assert.That(Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None).All(c=>c.renderMode==RenderMode.ScreenSpaceOverlay),Is.True);
        }
    }
}
