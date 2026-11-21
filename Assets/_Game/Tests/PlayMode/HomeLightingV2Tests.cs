using System;
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif
using Object = UnityEngine.Object;

namespace DeadAir.Tests
{
    public sealed class HomeLightingV2Tests
    {
        const string Scene = "Assets/_Game/Scenes/JournalistHome.unity";
        IEnumerator Load()
        {
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Scene, new LoadSceneParameters(LoadSceneMode.Single));
#endif
            yield return LocalizationSettings.InitializationOperation; yield return null;
            var actor = Object.FindFirstObjectByType<HomeCharacterController>(); actor.enabled = false;
            var body=actor.GetComponent<Rigidbody2D>(); body.position = new Vector2(2.7f, body.position.y);
            yield return new WaitForFixedUpdate(); yield return new WaitForSeconds(.1f);
            Camera.main.GetComponent<HomeCameraFollow>().Snap(); yield return null;
        }
        [UnityTest] public IEnumerator CaptureBaseline()
        {
            yield return Load(); yield return CurrentRouteCapture.Save("lighting-v2-before",960);
        }
        [UnityTest] public IEnumerator ShapesBlockingCastShadowAndLifecycle()
        {
            yield return Load();
            var field = Object.FindFirstObjectByType<HomeLightField>(); Assert.That(field, Is.Not.Null);
            var lights = field.sourceRoot.GetComponentsInChildren<HomeLightSource>(); Assert.That(lights.Length,Is.EqualTo(3));
            Assert.That(Object.FindObjectsByType<DeadAir.Studies.LabLightField>(FindObjectsSortMode.None).All(f => !f.enabled),Is.True);
            Assert.That(Object.FindObjectsByType<HomeFurnitureContactShadow>(FindObjectsSortMode.None).Length,Is.EqualTo(3));
            field.Apply(); Assert.That(field.OverCapacity,Is.False);
            yield return CurrentRouteCapture.Save("lighting-v2-default",960);
            foreach (var light in lights) light.isOn = false;
            field.Apply(); yield return CurrentRouteCapture.Save("lighting-v2-ambient",960);
            var window = lights.Single(l=>l.shape == HomeLightSource.Shape.Rectangle);
            window.isOn = true; field.Apply(); yield return CurrentRouteCapture.Save("lighting-v2-window-blocked",960);
            var blockers = field.blockerRoot.GetComponentsInChildren<HomeLightBlocker>();
            foreach (var blocker in blockers) if (!blocker.floorShadowOnly) blocker.enabled = false;
            field.Apply(); yield return CurrentRouteCapture.Save("lighting-v2-window-unblocked",960);
            Assert.That(Difference("lighting-v2-window-blocked","lighting-v2-window-unblocked"),Is.GreaterThan(.1f),"Actual architecture must remove direct illumination.");
            foreach (var blocker in blockers) blocker.enabled = true;
            // Moving a real solid segment changes the live matrix immediately, without rebaking a mask.
            var wall = blockers.First(b => b.geometry != null && b.geometry.name == "Home_LeftBay_Plaster");
            var wallPosition = wall.geometry.transform.position; wall.geometry.transform.position += Vector3.up*4;
            field.Apply(); yield return CurrentRouteCapture.Save("lighting-v2-live-wall-moved",960);
            wall.geometry.transform.position = wallPosition;
            window.isOn = false;
            var spot = lights.Single(l=>l.shape == HomeLightSource.Shape.Spot); spot.isOn=true;
            var originalRotation=spot.transform.rotation;
            spot.transform.rotation=Quaternion.LookRotation(new Vector3(-.8f,-1,-.45f));field.Apply();
            yield return CurrentRouteCapture.Save("lighting-v2-spot-left",960);
            spot.transform.rotation=Quaternion.LookRotation(new Vector3(.8f,-1,-.45f));field.Apply();
            yield return CurrentRouteCapture.Save("lighting-v2-spot-right",960);
            Assert.That(Difference("lighting-v2-spot-left","lighting-v2-spot-right"),Is.GreaterThan(.05f),"Rotating the spot must move the beam.");
            spot.transform.rotation=originalRotation;spot.isOn=false;
            var point=lights.Single(l=>l.shape==HomeLightSource.Shape.Point);point.isOn=true;
            var caster=field.blockerRoot.Find("Desk_Tabletop_Blocker").GetComponent<HomeLightBlocker>(); caster.enabled=false;field.Apply();
            yield return CurrentRouteCapture.Save("lighting-v2-cast-off",960);
            caster.enabled=true;field.Apply();yield return CurrentRouteCapture.Save("lighting-v2-cast-on",960);
            Assert.That(Difference("lighting-v2-cast-off","lighting-v2-cast-on"),Is.GreaterThan(.001f),"The selected prop must cast an actual source-dependent shadow.");
            var originalPoint=point.transform.position;point.transform.position+=Vector3.right*2.8f;field.Apply();
            yield return CurrentRouteCapture.Save("lighting-v2-source-moved",960);
            caster.enabled=false;field.Apply();yield return CurrentRouteCapture.Save("lighting-v2-source-moved-cast-off",960);
            Assert.That(Difference("lighting-v2-source-moved","lighting-v2-source-moved-cast-off"),Is.GreaterThan(.001f));
            caster.enabled=true;point.isOn=false;field.Apply();yield return CurrentRouteCapture.Save("lighting-v2-source-off",960);
            Assert.That(field.ActiveLightCount,Is.Zero);
            point.transform.position=originalPoint;
            var added=new GameObject("LifecycleLight").AddComponent<HomeLightSource>();added.transform.SetParent(field.sourceRoot,false);field.Apply();Assert.That(field.ActiveLightCount,Is.EqualTo(1));
            added.enabled=false;field.Apply();Assert.That(field.ActiveLightCount,Is.Zero);Object.Destroy(added.gameObject);yield return null;
            foreach(var light in lights)light.isOn=true;
            var actor=Object.FindFirstObjectByType<HomeCharacterController>();var body=actor.GetComponent<Rigidbody2D>();
            foreach(float x in new[]{-2.7f,-1.5f,-.3f,.9f,2.5f})
            {
                body.position=new Vector2(x,body.position.y);yield return new WaitForFixedUpdate();yield return null;Camera.main.GetComponent<HomeCameraFollow>().Snap();field.Apply();
                yield return CurrentRouteCapture.Save("lighting-v2-position-"+x.ToString("0.0",System.Globalization.CultureInfo.InvariantCulture),960);
                foreach(var receiver in field.receivers)Assert.That(receiver.Target.sharedMaterial.shader.isSupported,Is.True);
            }
            var camera=Camera.main;var cameraPosition=camera.transform.position;var follow=camera.GetComponent<HomeCameraFollow>();follow.enabled=false;
            camera.transform.position+=Vector3.right*.2f;field.Apply();yield return CurrentRouteCapture.Save("lighting-v2-camera-offset",960);
            camera.transform.position=cameraPosition;follow.enabled=true;
            Directory.CreateDirectory("TestResults/HomeLightingV2");
            var timer=System.Diagnostics.Stopwatch.StartNew(); for(int i=0;i<100;i++)field.Apply();timer.Stop();
            File.WriteAllText("TestResults/HomeLightingV2/counts.txt",$"lights={field.ActiveLightCount},samples={field.SourceSampleCount},blockers={field.ActiveBlockerCount},receivers={field.receivers.Length}; max{HomeLightField.MaxLights}lights/{HomeLightField.MaxBlockers}blockers;4samples per soft/rectangle source; CPU Apply mean over100 calls={timer.Elapsed.TotalMilliseconds/100:0.000}ms (Editor, not GPU/FPS)");
            LogAssert.NoUnexpectedReceived();
        }
        static float Difference(string first,string second)
        {
            var a=new Texture2D(2,2);var b=new Texture2D(2,2);
            try
            {
                a.LoadImage(File.ReadAllBytes("TestResults/CurrentPlayable/"+first+"-960.png"));b.LoadImage(File.ReadAllBytes("TestResults/CurrentPlayable/"+second+"-960.png"));
                var ap=a.GetPixels32();var bp=b.GetPixels32();double sum=0;
                for(int i=0;i<ap.Length;i++)sum+=Math.Abs(ap[i].r-bp[i].r)+Math.Abs(ap[i].g-bp[i].g)+Math.Abs(ap[i].b-bp[i].b);
                return(float)(sum/(ap.Length*3));
            }
            finally{Object.Destroy(a);Object.Destroy(b);}
        }
    }
}
