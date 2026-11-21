using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace DeadAir.Tests
{
    public sealed class HomeCharacterShadowTests
    {
        [UnityTest] public IEnumerator CharacterCastsSourceDependentBoundedFloorShadow()
        {
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/_Game/Scenes/JournalistHome.unity",new LoadSceneParameters(LoadSceneMode.Single));
#endif
            yield return LocalizationSettings.InitializationOperation;yield return null;
            Camera.main.aspect=16f/9;
            var field=Object.FindFirstObjectByType<HomeLightField>();
            var actor=Object.FindFirstObjectByType<HomeCharacterController>();actor.enabled=false;
            var body=actor.GetComponent<Rigidbody2D>();body.position=new Vector2(.6f,body.position.y);
            yield return new WaitForFixedUpdate();yield return new WaitForSeconds(.1f);
            Camera.main.GetComponent<HomeCameraFollow>().Snap();
            var proxy=field.blockerRoot.Find("Character_DynamicFloorShadow").GetComponent<HomeLightBlocker>();
            var follower=proxy.GetComponent<HomeShadowProxyAnchor>();follower.Apply();field.Apply();
            Assert.That(proxy.volume,Is.EqualTo(HomeLightBlocker.Volume.Ellipsoid));Assert.That(proxy.floorShadowOnly,Is.True);
            Assert.That(proxy.onlySource,Is.Null);Assert.That(field.ActiveBlockerCount,Is.InRange(16,HomeLightField.MaxBlockers));Assert.That(field.OverCapacity,Is.False);
            Assert.That(Object.FindObjectsByType<DeadAir.Studies.LabContactOval>(FindObjectsSortMode.None).Length,Is.EqualTo(1));
            Assert.That(Object.FindObjectsByType<HomeFurnitureContactShadow>(FindObjectsSortMode.None).Length,Is.EqualTo(3));
            var lights=field.sourceRoot.GetComponentsInChildren<HomeLightSource>();
            foreach(var light in lights)light.isOn=false;
            var point=lights.Single(l=>l.shape==HomeLightSource.Shape.Point);point.isOn=true;point.range=5.5f;
            foreach(var position in new[]{new Vector3(-1.2f,1.9f,.8f),new Vector3(2.4f,1.9f,.8f),new Vector3(-1.2f,2.5f,.8f)})
            {
                point.transform.position=position;
                string name=position.x>0?"right":position.y>2?"high":"left";
                proxy.enabled=false;field.Apply();yield return CurrentRouteCapture.Save("character-shadow-"+name+"-off",960);
                proxy.enabled=true;field.Apply();yield return CurrentRouteCapture.Save("character-shadow-"+name+"-on",960);
            }
            point.isOn=false;proxy.enabled=false;field.Apply();yield return CurrentRouteCapture.Save("character-shadow-light-off-caster-off",960);
            proxy.enabled=true;field.Apply();yield return CurrentRouteCapture.Save("character-shadow-light-off-caster-on",960);
            var previous=proxy.UnitToWorld.MultiplyPoint3x4(Vector3.zero);
            body.position+=Vector2.right*.5f;yield return new WaitForFixedUpdate();yield return null;follower.Apply();field.Apply();
            Assert.That((proxy.UnitToWorld.MultiplyPoint3x4(Vector3.zero)-previous-Vector3.right*.5f).magnitude,Is.LessThan(.005f));
            Assert.That(proxy.GetComponent<Renderer>(),Is.Null,"Hidden analytic volume, not a visible second character.");
            Directory.CreateDirectory("TestResults/HomeCharacterShadow");
            var foot=Camera.main.WorldToViewportPoint(follower.anchor.position);
            File.WriteAllText("TestResults/HomeCharacterShadow/knobs.txt",$"Opacity={proxy.shadowOpacity},reach={proxy.maximumFloorReach},volume={proxy.localSize}; foot after0.5m move viewport={foot}; max{HomeLightField.MaxBlockers}blocks; original actor/furniture contacts retained.");
            LogAssert.NoUnexpectedReceived();
        }
    }
}
