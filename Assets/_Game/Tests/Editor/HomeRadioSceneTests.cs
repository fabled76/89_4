using System.Linq;
using Game894.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game894.Tests
{
    public sealed class HomeRadioSceneTests
    {
        [Test] public void SavedHomeAndRepeatConfigurationKeepRadioUnavailable()
        {
            var scene=EditorSceneManager.OpenScene(JournalistHomeIntegration.ScenePath);
            var roots=scene.GetRootGameObjects();
            var radio=roots.SelectMany(r=>r.GetComponentsInChildren<RadioController>(true)).Single();
            Assert.That(radio.enabled || radio.GetComponent<RadioInput>().enabled,Is.False);
            Assert.That(new SerializedObject(radio).FindProperty("startPoweredOn").boolValue,Is.False);
            var definition=AssetDatabase.LoadAssetAtPath<PrologueDefinition>("Assets/_Game/Data/JournalistHome/Integration/HomeDefinition.asset");
            Assert.That(definition.PortableRadioAvailable,Is.False);
            var historical=AssetDatabase.LoadAssetAtPath<PrologueDefinition>("Assets/_Game/Data/CurrentPlayable/CurrentPrologue.asset");
            Assert.That(historical.PortableRadioAvailable,Is.True,"Historical and future radio defaults remain intact.");
            int count=roots.SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).Count();
            var camera=Camera.main;var position=camera.transform.position;float zoom=camera.orthographicSize;
            HomePrologueRadioSetup.Configure(scene);HomePrologueRadioSetup.Configure(scene);
            Assert.That(scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).Count(),Is.EqualTo(count));
            Assert.That(camera.transform.position,Is.EqualTo(position));Assert.That(camera.orthographicSize,Is.EqualTo(zoom));
            foreach(var item in roots.SelectMany(r=>r.GetComponentsInChildren<PrologueInteractable>(true)))
            {
                if(new SerializedObject(item).FindProperty("interaction").enumValueIndex!=(int)PrologueInteraction.Radio)continue;
                Assert.That(item.enabled || item.GetComponent<BoxCollider2D>().enabled,Is.False);
            }
            var audio=roots.SelectMany(r=>r.GetComponentsInChildren<PrologueAudio>(true)).Single();
            foreach(string name in new[]{"broadcast","switchSource"})
            {
                var source=(AudioSource)new SerializedObject(audio).FindProperty(name).objectReferenceValue;
                Assert.That(source.enabled || source.playOnAwake,Is.False);
            }
        }
    }
}
