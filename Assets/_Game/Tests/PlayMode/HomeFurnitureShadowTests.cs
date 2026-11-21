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
    public sealed class HomeFurnitureShadowTests
    {
        [UnityTest] public IEnumerator FurnitureShadowsRenderAndFollowAnchors()
        {
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/_Game/Scenes/JournalistHome.unity", new LoadSceneParameters(LoadSceneMode.Single));
#endif
            yield return LocalizationSettings.InitializationOperation;
            var actor = Object.FindFirstObjectByType<HomeCharacterController>(); actor.enabled = false;
            var body = actor.GetComponent<Rigidbody2D>(); body.position = new Vector2(2.7f, body.position.y);
            yield return new WaitForFixedUpdate(); yield return null;
            Camera.main.GetComponent<HomeCameraFollow>().Snap();
            var shadows = Object.FindObjectsByType<HomeFurnitureContactShadow>(FindObjectsSortMode.None);
            Assert.That(shadows.Length, Is.EqualTo(3));
            foreach (var shadow in shadows)
            {
                var old = shadow.transform.parent.Find("ContactShadow_Local").GetComponent<SpriteRenderer>();
                Assert.That(old.enabled, Is.False, "No doubled original PNG shadow.");
                Assert.That(shadow.GetComponent<MeshRenderer>().sharedMaterial.shader.isSupported, Is.True);
                Assert.That(shadow.transform.position.y, Is.EqualTo(.008f).Within(.001f));
                Assert.That(shadow.GetComponent<MeshRenderer>().sortingOrder, Is.LessThan(shadow.transform.parent.Find("Visual").GetComponent<SpriteRenderer>().sortingOrder));
                shadow.GetComponent<MeshRenderer>().enabled = false;
            }
            yield return CurrentRouteCapture.Save("furniture-shadow-off", 960);
            foreach (var shadow in shadows) shadow.GetComponent<MeshRenderer>().enabled = true;
            yield return CurrentRouteCapture.Save("furniture-shadow-on", 960);
            var desk = GameObject.Find("Furniture/Desk_FootAnchor").transform;
            var contact = desk.GetComponentInChildren<HomeFurnitureContactShadow>();
            var initial = desk.position; var shadowPosition = contact.transform.position;
            desk.position += Vector3.right * .25f; yield return null;
            Assert.That((contact.transform.position - shadowPosition - Vector3.right * .25f).magnitude, Is.LessThan(.0001f));
            yield return CurrentRouteCapture.Save("furniture-shadow-anchor-moved", 960);
            desk.position = initial;
            foreach (var shadow in shadows) { shadow.GetComponent<MeshRenderer>().enabled = false; shadow.transform.parent.Find("ContactShadow_Local").GetComponent<SpriteRenderer>().enabled = true; }
            yield return CurrentRouteCapture.Save("furniture-shadow-original-png", 960);
            LogAssert.NoUnexpectedReceived();
        }
    }
}
