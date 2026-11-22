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

namespace Game894.Tests
{
    public sealed class HomeShadowReceiverTests
    {
        [UnityTest] public IEnumerator FurnitureMaskAndGroundedBagReceiveCorrectShadows()
        {
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/_Game/Scenes/JournalistHome.unity",new LoadSceneParameters(LoadSceneMode.Single));
#endif
            yield return LocalizationSettings.InitializationOperation;yield return null;Camera.main.aspect=16f/9;
            var field=Object.FindFirstObjectByType<HomeLightField>();
            var actor=Object.FindFirstObjectByType<HomeCharacterController>();actor.enabled=false;var body=actor.GetComponent<Rigidbody2D>();
            var hero=actor.GetComponentInChildren<SpriteRenderer>().GetComponent<HomeLightReceiver>();
            var bag=GameObject.Find("Props/TravelBag_FootAnchor_LegacyPrelit/Visual_CompatibilityPending").GetComponent<HomeLightReceiver>();
            var chair=field.blockerRoot.Find("Chair_Blocker").GetComponent<HomeLightBlocker>();
            var table=field.blockerRoot.Find("Desk_Tabletop_Blocker").GetComponent<HomeLightBlocker>();
            Assert.That(hero.shadowMask,Is.EqualTo(HomeShadowCategory.Architecture));Assert.That(chair.category,Is.EqualTo(HomeShadowCategory.Furniture));
            Assert.That(bag.groundedBillboard,Is.True);Assert.That(bag.floorReceiver,Is.False);
            body.position=new Vector2(-.1f,body.position.y);yield return new WaitForFixedUpdate();yield return new WaitForSeconds(.1f);Camera.main.GetComponent<HomeCameraFollow>().Snap();
            hero.shadowMask=HomeShadowCategory.All;chair.enabled=true;field.Apply();yield return CurrentRouteCapture.Save("receiver-hero-before-chair-on",960);
            chair.enabled=false;field.Apply();yield return CurrentRouteCapture.Save("receiver-hero-before-chair-off",960);
            hero.shadowMask=HomeShadowCategory.Architecture;chair.enabled=true;field.Apply();yield return CurrentRouteCapture.Save("receiver-hero-fixed-chair-on",960);
            chair.enabled=false;field.Apply();yield return CurrentRouteCapture.Save("receiver-hero-fixed-chair-off",960);
            chair.category=HomeShadowCategory.Architecture;chair.enabled=true;field.Apply();
            yield return CurrentRouteCapture.Save("receiver-hero-architecture-control",960);
            chair.category=HomeShadowCategory.Furniture;
            var heroRegion=Region(hero.Target.bounds);
            body.position=new Vector2(-2.7f,body.position.y);yield return new WaitForFixedUpdate();yield return new WaitForSeconds(.1f);
            var lights=field.sourceRoot.GetComponentsInChildren<HomeLightSource>();foreach(var light in lights)light.isOn=light.shape==HomeLightSource.Shape.Spot;
            bag.groundedBillboard=false;bag.floorReceiver=true;table.enabled=true;field.Apply();yield return CurrentRouteCapture.Save("receiver-bag-before-table-on",960);
            table.enabled=false;field.Apply();yield return CurrentRouteCapture.Save("receiver-bag-before-table-off",960);
            bag.groundedBillboard=true;bag.floorReceiver=false;table.enabled=true;field.Apply();yield return CurrentRouteCapture.Save("receiver-bag-fixed-table-on",960);
            table.enabled=false;field.Apply();yield return CurrentRouteCapture.Save("receiver-bag-fixed-table-off",960);table.enabled=true;field.Apply();
            var properties=new MaterialPropertyBlock();bag.Target.GetPropertyBlock(properties);
            var foot=properties.GetVector("_HomeShadowFoot");var ground=properties.GetVector("_HomeShadowGround");
            Assert.That(foot.w,Is.EqualTo(1));Assert.That(ground.y,Is.EqualTo(0).Within(.0001f));
            var fp=Camera.main.WorldToViewportPoint(foot);var gp=Camera.main.WorldToViewportPoint(ground);
            Assert.That(Vector2.Distance(fp,gp),Is.LessThan(.0001f),"Virtual floor point shares the drawn foot's screen position.");
            var cameraPosition=Camera.main.transform.position;Camera.main.transform.position+=Vector3.right*.25f;field.Apply();bag.Target.GetPropertyBlock(properties);
            Assert.That(Vector3.Distance(ground,properties.GetVector("_HomeShadowGround")),Is.LessThan(.0001f),"Horizontal camera following cannot drag the bag's world sampling point.");
            Camera.main.transform.position=cameraPosition;
            Directory.CreateDirectory("TestResults/HomeShadowReceivers");
            File.WriteAllText("TestResults/HomeShadowReceivers/regions.json",JsonUtility.ToJson(new Regions{hero=heroRegion,bag=Region(bag.Target.bounds),drawnFoot=foot,groundFoot=ground},true));
            LogAssert.NoUnexpectedReceived();
        }
        [System.Serializable] private sealed class Regions { public Rect hero,bag;public Vector4 drawnFoot,groundFoot; }
        private static Rect Region(Bounds bounds)
        {
            Vector2 min=Vector2.one*10000,max=-Vector2.one*10000;
            for(int i=0;i<8;i++)
            {
                var p=Camera.main.WorldToViewportPoint(bounds.center+Vector3.Scale(bounds.extents,new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1)));
                var pixel=new Vector2(p.x*960,(1-p.y)*540);min=Vector2.Min(min,pixel);max=Vector2.Max(max,pixel);
            }
            return Rect.MinMaxRect(min.x,min.y,max.x,max.y);
        }
    }
}
