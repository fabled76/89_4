using System.Collections;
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
    public sealed class HomeWindowGlassTests
    {
        [UnityTest]
        public IEnumerator SavedPanesRemainTransparentAndBehindFrame()
        {
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/_Game/Scenes/JournalistHome.unity",new LoadSceneParameters(LoadSceneMode.Single));
#endif
            yield return LocalizationSettings.InitializationOperation;yield return null;
            Camera.main.aspect=16f/9;
            var frame=GameObject.Find("Props/Window_SeparateFrameAndCurtains_MISSING_ART/WindowFrame_Artwork_V02");
            var glass=frame.transform.Find("WindowGlass");Assert.That(glass,Is.Not.Null);
            Assert.That(glass.childCount,Is.EqualTo(2));
            foreach(var renderer in glass.GetComponentsInChildren<MeshRenderer>())
            {
                Assert.That(renderer.sharedMaterial.shader.isSupported,Is.True);
                Assert.That(renderer.sharedMaterial.shader.name,Is.EqualTo("DeadAir/Home/WindowGlass"));
                Assert.That(renderer.sharedMaterial.GetColor("_Tint").a,Is.InRange(.01f,.2f));
                Assert.That(renderer.sortingOrder,Is.LessThan(frame.GetComponent<SpriteRenderer>().sortingOrder));
                Assert.That(renderer.GetComponent<HomeLightBlocker>(),Is.Null);
                Assert.That(renderer.GetComponent<Collider>(),Is.Null);
            }
            glass.gameObject.SetActive(false);yield return CurrentRouteCapture.Save("window-glass-before",960);
            glass.gameObject.SetActive(true);yield return CurrentRouteCapture.Save("window-glass-after",960);
        }
    }
}
