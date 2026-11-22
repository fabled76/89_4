using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace Game894.Tests
{
    public sealed class HomeDeskOcclusionTests
    {
        [UnityTest] public IEnumerator TabletopBlocksDeskSpotWithoutDarkeningOwnBillboard()
        {
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/_Game/Scenes/JournalistHome.unity",new LoadSceneParameters(LoadSceneMode.Single));
#endif
            yield return LocalizationSettings.InitializationOperation;yield return null;
            Camera.main.aspect=16f/9;
            var actor=Object.FindFirstObjectByType<HomeCharacterController>();actor.enabled=false;
            var body=actor.GetComponent<Rigidbody2D>();body.position=new Vector2(2.7f,body.position.y);
            yield return new WaitForFixedUpdate();yield return new WaitForSeconds(.1f);Camera.main.GetComponent<HomeCameraFollow>().Snap();
            var field=Object.FindFirstObjectByType<HomeLightField>();
            var lights=field.sourceRoot.GetComponentsInChildren<HomeLightSource>();foreach(var light in lights)light.isOn=false;
            var spot=lights.Single(l=>l.shape==HomeLightSource.Shape.Spot);spot.isOn=true;
            var point=lights.Single(l=>l.shape==HomeLightSource.Shape.Point);
            var tabletop=field.blockerRoot.Find("Desk_Tabletop_Blocker").GetComponent<HomeLightBlocker>();
            var ownRenderer=tabletop.ignoreReceiver;
            Assert.That(tabletop.onlySource,Is.Null);Assert.That(tabletop.floorShadowOnly,Is.False);
            field.Apply();Assert.That(field.OverCapacity,Is.False);
            yield return CurrentRouteCapture.Save("desk-spot-fixed-default",960);
            tabletop.onlySource=point;tabletop.floorShadowOnly=true;tabletop.localCentre=new Vector3(0,.45f,0);tabletop.localSize=new Vector3(1.35f,.84f,.42f);tabletop.ignoreReceiver=null;
            field.Apply();yield return CurrentRouteCapture.Save("desk-spot-before-default",960);
            // Aim straight down only in this diagnostic, so the ray must cross the actual tabletop footprint.
            spot.transform.rotation=Quaternion.LookRotation(Vector3.down,Vector3.forward);
            field.Apply();yield return CurrentRouteCapture.Save("desk-spot-before-down",960);
            tabletop.onlySource=null;tabletop.floorShadowOnly=false;tabletop.localCentre=new Vector3(0,.82f,0);tabletop.localSize=new Vector3(1.35f,.10f,.90f);tabletop.ignoreReceiver=ownRenderer;
            field.Apply();yield return CurrentRouteCapture.Save("desk-spot-fixed-down",960);
            var properties=new MaterialPropertyBlock();ownRenderer.GetPropertyBlock(properties);
            float index=properties.GetFloat("_HomeReceiverIndex");Assert.That(index,Is.GreaterThan(0));
            Assert.That(properties.GetVectorArray("_HomeOcclusionMetadata").Any(b=>Mathf.Abs(b.w-index)<.1f),Is.True,"Own billboard has an explicit exemption, not a global shadow disable.");
            // Other receivers still evaluate the tabletop blocker; the same moving FootAnchor carries it.
            var follower=tabletop.GetComponent<HomeShadowProxyAnchor>();var initial=follower.anchor.position;
            follower.anchor.position+=Vector3.right*.2f;follower.Apply();
            Assert.That(tabletop.transform.position.x,Is.EqualTo(initial.x+.2f).Within(.001f));follower.anchor.position=initial;follower.Apply();
            LogAssert.NoUnexpectedReceived();
        }
    }
}
