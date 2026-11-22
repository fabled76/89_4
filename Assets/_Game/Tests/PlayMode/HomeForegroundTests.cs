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
using UnityEditor.SceneManagement;
#endif
using Object = UnityEngine.Object;

namespace Game894.Tests
{
    public sealed class HomeForegroundTests
    {
        [UnityTest] public IEnumerator CeilingBoundaryAndFramingStayClear()
        {
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/_Game/Scenes/JournalistHome.unity", new LoadSceneParameters(LoadSceneMode.Single));
#endif
            yield return LocalizationSettings.InitializationOperation; yield return null;
            var camera = Camera.main; camera.aspect = 16f / 9; Assert.That(camera.orthographicSize, Is.GreaterThan(0));
            var baselinePosition = camera.transform.position; var baselineRotation = camera.transform.rotation;
            var ceiling = GameObject.Find("Ceiling_RearReveal01"); Assert.That(ceiling, Is.Not.Null);
            Assert.That(ceiling.GetComponents<MonoBehaviour>().Any(c => c.GetType().FullName == "UnityEngine.ProBuilder.ProBuilderMesh"), Is.True);
            var mesh = ceiling.GetComponent<MeshFilter>(); Assert.That(mesh.sharedMesh, Is.Not.Null);
            var bounds = ceiling.GetComponent<MeshRenderer>().bounds;
            Assert.That(bounds.min.y, Is.EqualTo(2.7f).Within(.001f)); Assert.That(bounds.size.y, Is.LessThan(.08f));
            float frontCeiling = camera.WorldToViewportPoint(new Vector3(0, bounds.min.y, bounds.min.z)).y;
            Assert.That(frontCeiling, Is.GreaterThan(camera.WorldToViewportPoint(new Vector3(0, 1.9f, -.2f)).y + .1f));
            Assert.That(frontCeiling, Is.GreaterThan(camera.WorldToViewportPoint(new Vector3(0, 2.45f, 1.5f)).y));
            var fade = Object.FindFirstObjectByType<HomeBoundaryFade>(); fade.Apply();
            var block = new MaterialPropertyBlock(); fade.GetComponent<MeshRenderer>().GetPropertyBlock(block);
            var rect = block.GetVector("_RoomRect"); var widths = block.GetVector("_FeatherWidths");
            float footHeight = Vector3.Dot(new Vector3(0, 0, -.2f), camera.transform.up);
            Assert.That(footHeight - rect.z, Is.GreaterThan(widths.z + .05f), "Floor feather must end before the contact/feet band.");
            Assert.That(rect.y - 3.3f, Is.GreaterThan(widths.x), "Side feather stays outside the walking silhouette margin.");
            Assert.That(Object.FindObjectsByType<Game894.Studies.LabContactOval>(FindObjectsSortMode.None).Length, Is.EqualTo(1));
            foreach (var canvas in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None)) Assert.That(canvas.renderMode, Is.EqualTo(RenderMode.ScreenSpaceOverlay));
            var actor = Object.FindFirstObjectByType<HomeCharacterController>(); actor.enabled = false;
            var body = actor.GetComponent<Rigidbody2D>(); var follow = camera.GetComponent<HomeCameraFollow>();
            foreach (float x in new[] { -2.8f, 0, 2.8f })
            {
                body.position = new Vector2(x, body.position.y); yield return new WaitForFixedUpdate(); yield return null; follow.Snap();
                yield return CurrentRouteCapture.Save("ceiling-after-" + x.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture), 960);
                Assert.That(camera.transform.position.y, Is.EqualTo(baselinePosition.y)); Assert.That(camera.transform.position.z, Is.EqualTo(baselinePosition.z));
                Assert.That(camera.transform.rotation, Is.EqualTo(baselineRotation));
            }
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest] public IEnumerator ReadyForegroundIsCroppedUnlitAndOutsideTraversal()
        {
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/_Game/Scenes/JournalistHome.unity", new LoadSceneParameters(LoadSceneMode.Single));
#endif
            yield return LocalizationSettings.InitializationOperation; yield return null;
            var camera = Camera.main; camera.aspect = 16f / 9;
            var root = GameObject.Find("Foreground"); var renderers = root.GetComponentsInChildren<Renderer>();
            Assert.That(renderers.Length, Is.EqualTo(1), "Only the verified asset is active, not the experiments.");
            var foreground = (SpriteRenderer)renderers[0]; Assert.That(foreground.name, Is.EqualTo("CabinetEdge_Foreground01"));
            Assert.That(foreground.color, Is.EqualTo(Color.white)); Assert.That(foreground.sortingOrder, Is.EqualTo(300));
            Assert.That(foreground.sharedMaterial.shader.name, Is.EqualTo("Universal Render Pipeline/2D/Sprite-Unlit-Default"));
            Assert.That(foreground.sprite.rect.size, Is.EqualTo(new Vector2(256, 1024)));
            Assert.That(foreground.sprite.pixelsPerUnit, Is.EqualTo(426.666667f).Within(.001f));
            Assert.That(foreground.bounds.min.x, Is.GreaterThanOrEqualTo(3.429f));
            Assert.That(foreground.bounds.min.x, Is.GreaterThan(3.08f + .33f), "Even the widest active R10 pose stays clear.");
            Assert.That(foreground.GetComponentsInChildren<Collider2D>().Length, Is.Zero);
            var field = Object.FindFirstObjectByType<Game894.Studies.LabLightField>();
            Assert.That(field.targets.Any(r => r != null && r.transform.IsChildOf(root.transform)), Is.False);
            var actor = Object.FindFirstObjectByType<HomeCharacterController>(); actor.enabled = false;
            Assert.That(foreground.sortingOrder, Is.GreaterThan(actor.GetComponentInChildren<SpriteRenderer>().sortingOrder));
            var body = actor.GetComponent<Rigidbody2D>(); var follow = camera.GetComponent<HomeCameraFollow>();
            foreach (float x in new[] { -2.8f, 0, 2.8f })
            {
                body.position = new Vector2(x, body.position.y); yield return new WaitForFixedUpdate(); yield return null; follow.Snap();
                yield return CurrentRouteCapture.Save("foreground-after-" + x.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture), 960);
                Assert.That(camera.orthographicSize, Is.GreaterThan(0));
                Assert.That(camera.WorldToViewportPoint(foreground.bounds.max).x, Is.GreaterThan(1), "Object remains intentionally cropped.");
            }
            LogAssert.NoUnexpectedReceived();
        }
    }
}
