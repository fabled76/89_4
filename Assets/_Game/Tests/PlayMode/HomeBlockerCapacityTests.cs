using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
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
    public sealed class HomeBlockerCapacityTests
    {
        [UnityTest] public IEnumerator LastSupportedSlotBlocksWindowAndOverflowRecovers()
        {
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/_Game/Scenes/JournalistHome.unity",new LoadSceneParameters(LoadSceneMode.Single));
#endif
            yield return LocalizationSettings.InitializationOperation;yield return null;
            Camera.main.aspect=16f/9;
            var actor=Object.FindFirstObjectByType<HomeCharacterController>();actor.enabled=false;
            var field=Object.FindFirstObjectByType<HomeLightField>();field.Apply();Assert.That(field.OverCapacity,Is.False);
            // Simulate a live Editor renderer retaining the previous16-slot keys and unrelated user data.
            var floor=field.receivers.First(r=>r.floorReceiver).Target;var legacy=new MaterialPropertyBlock();
            legacy.SetMatrixArray("_HomeInverseBoxes",new Matrix4x4[16]);legacy.SetFloat("_OwnerProof",.37f);floor.SetPropertyBlock(legacy);
            field.Apply();floor.GetPropertyBlock(legacy);Assert.That(legacy.GetFloat("_OwnerProof"),Is.EqualTo(.37f));
            Assert.That(legacy.GetMatrixArray("_HomeOcclusionWorldToUnit").Length,Is.EqualTo(HomeLightField.MaxBlockers));
            int baseline=field.ActiveBlockerCount;var temporary=new List<GameObject>();
            while(field.ActiveBlockerCount<HomeLightField.MaxBlockers-1)
            {
                var far=new GameObject("Capacity_FarAway");far.transform.SetParent(field.blockerRoot,false);
                far.transform.position=new Vector3(100+temporary.Count,100,100);far.AddComponent<HomeLightBlocker>();temporary.Add(far);field.Apply();
            }
            var divider=new GameObject("Window_Mullion_LastSlot");divider.transform.SetParent(field.blockerRoot,false);
            divider.transform.position=new Vector3(-.2f,1.775f,1.6f);var blocker=divider.AddComponent<HomeLightBlocker>();
            blocker.localSize=new Vector3(.14f,1.15f,.22f);temporary.Add(divider);
            var sources=field.sourceRoot.GetComponentsInChildren<HomeLightSource>();foreach(var light in sources)light.isOn=false;
            sources.Single(l=>l.shape==HomeLightSource.Shape.Rectangle).isOn=true;
            blocker.enabled=false;field.Apply();yield return CurrentRouteCapture.Save("blocker32-window-divider-off",960);
            blocker.enabled=true;field.Apply();Assert.That(field.ActiveBlockerCount,Is.EqualTo(HomeLightField.MaxBlockers));Assert.That(field.OverCapacity,Is.False);
            var properties=new MaterialPropertyBlock();field.receivers[0].Target.GetPropertyBlock(properties);
            Assert.That(properties.GetMatrixArray("_HomeOcclusionWorldToUnit").Length,Is.EqualTo(HomeLightField.MaxBlockers));
            yield return CurrentRouteCapture.Save("blocker32-window-divider-on",960);
            var extra=new GameObject("Capacity_Overflow");extra.transform.SetParent(field.blockerRoot,false);extra.AddComponent<HomeLightBlocker>();
            LogAssert.Expect(LogType.Warning,new Regex("Home lighting capacity exceeded"));field.Apply();Assert.That(field.OverCapacity,Is.True);
            extra.SetActive(false);field.Apply();Assert.That(field.OverCapacity,Is.False);Object.Destroy(extra);
            foreach(var item in temporary)Object.Destroy(item);yield return null;field.Apply();
            Assert.That(field.ActiveBlockerCount,Is.EqualTo(baseline));Assert.That(field.OverCapacity,Is.False);
            Directory.CreateDirectory("TestResults/HomeBlockerCapacity");File.WriteAllText("TestResults/HomeBlockerCapacity/result.txt",$"baseline={baseline}, supported={HomeLightField.MaxBlockers}; last slot rendered; +1 warns; disabling/removing clears overflow. Only temporary test volumes; no scene edits.");
            LogAssert.NoUnexpectedReceived();
        }
    }
}
