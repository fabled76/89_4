using System.Collections;
using System.IO;
using System.Linq;
using DeadAir.Studies;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

namespace DeadAir.Tests
{
    public sealed class HomeCameraSurfaceTests
    {
        const string Home = "Assets/_Game/Scenes/JournalistHome.unity";
        Keyboard keyboard;
        InputSettings original, settings;
        [SetUp] public void InputSetup()
        {
            original = InputSystem.settings; settings = Object.Instantiate(original);
            settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            InputSystem.settings = settings; keyboard = InputSystem.AddDevice<Keyboard>();
        }
        [TearDown] public void InputCleanup()
        {
            if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
            InputSystem.settings = original; Object.Destroy(settings);
        }
        IEnumerator Press(Key key)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(key)); yield return null; yield return null;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState()); yield return null; yield return null;
        }
        [UnityTest] public IEnumerator CaptureSavedHomeBeforePolish()
        {
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Home, new LoadSceneParameters(LoadSceneMode.Single));
#endif
            yield return LocalizationSettings.InitializationOperation; yield return null;
            var actor = Object.FindFirstObjectByType<HomeCharacterController>();
            var body = actor.GetComponent<Rigidbody2D>();
            foreach (float x in new[] { -2.8f, 0, 2.8f })
            {
                body.position = new Vector2(x, body.position.y); yield return new WaitForFixedUpdate(); yield return null;
                yield return CurrentRouteCapture.Save("camera-before-" + x.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture), 960);
            }
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest] public IEnumerator CameraEdgesAndHomeAccessRemainStable()
        {
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Home, new LoadSceneParameters(LoadSceneMode.Single));
#endif
            yield return LocalizationSettings.InitializationOperation; yield return null;
            var camera = Camera.main; camera.aspect = 16f / 9;
            var follow = camera.GetComponent<HomeCameraFollow>(); Assert.That(follow, Is.Not.Null);
            float height = camera.transform.position.y, depth = camera.transform.position.z, size = camera.orthographicSize;
            var rotation = camera.transform.rotation;
            var actor = Object.FindFirstObjectByType<HomeCharacterController>(); var body = actor.GetComponent<Rigidbody2D>();
            actor.enabled = false;
            foreach (float x in new[] { -2.8f, 0, 2.8f })
            {
                body.position = new Vector2(x, body.position.y); yield return new WaitForFixedUpdate(); yield return null; follow.Snap(); yield return null;
                var foot = actor.transform.Find("Hero_FootAnchor_Static_R10");
                Assert.That(foot, Is.Not.Null, "Preserve selected R10 foot anchor.");
                Assert.That(camera.WorldToViewportPoint(foot.position).x, Is.InRange(.03f, .97f));
                yield return CurrentRouteCapture.Save("camera-after-" + x.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture), 960);
                Assert.That(camera.transform.position.y, Is.EqualTo(height)); Assert.That(camera.transform.position.z, Is.EqualTo(depth));
                Assert.That(camera.transform.rotation, Is.EqualTo(rotation)); Assert.That(camera.orthographicSize, Is.EqualTo(size));
            }
            body.position = new Vector2(0, body.position.y); follow.enabled = false;
            var centre = camera.transform.position; centre.x = 0; camera.transform.position = centre;
            yield return CurrentRouteCapture.Save("camera-static-centre", 960);
            follow.enabled = true;
            // No movement inside the central dead zone, and a centred fallback for wider viewports.
            body.position = new Vector2(.3f, body.position.y); yield return new WaitForFixedUpdate(); yield return null; follow.Snap(); Assert.That(camera.transform.position.x, Is.Zero.Within(.001f));
            camera.orthographicSize = 2.25f; body.position = new Vector2(2.8f, body.position.y); follow.Snap();
            Assert.That(follow.CameraLimits, Is.EqualTo(Vector2.zero)); Assert.That(camera.transform.position.x, Is.Zero.Within(.001f));
            camera.orthographicSize = size;
            body.position = new Vector2(-2.8f, body.position.y); yield return new WaitForFixedUpdate(); yield return null; follow.Snap(); actor.enabled = true;
            var csv = new System.Text.StringBuilder("frame,actorX,cameraX,cameraY\n");
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D));
            for (int i = 0; i < 9; i++)
            {
                yield return new WaitForSeconds(.4f);
                var limits = follow.CameraLimits;
                Assert.That(camera.transform.position.x, Is.InRange(limits.x - .001f, limits.y + .001f));
                Assert.That(camera.transform.position.y, Is.EqualTo(height));
                csv.AppendLine(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0},{1},{2},{3}", i, body.position.x, camera.transform.position.x, height));
                yield return CurrentRouteCapture.Save("camera-traverse-" + i.ToString("00"), 960);
            }
            InputSystem.QueueStateEvent(keyboard, new KeyboardState()); yield return new WaitForSeconds(.5f);
            Assert.That(body.position.x, Is.LessThan(3.12f)); Assert.That(actor.Phase, Is.EqualTo(HomeCharacterController.MotionPhase.Idle));
            float rightX = body.position.x;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.A));
            for (int i = 0; i < 3; i++)
            {
                yield return new WaitForSeconds(.4f);
                yield return CurrentRouteCapture.Save("camera-traverse-left-" + i.ToString("00"), 960);
            }
            Assert.That(body.position.x, Is.LessThan(rightX - .5f), "Actual A input traverses the new lighting in reverse.");
            var actorVisual = actor.transform.GetComponentsInChildren<SpriteRenderer>().Single(r => r.name == "Visual_StaticIdle_ReplaceWithPinnedClips");
            Assert.That(actorVisual.transform.localScale.x, Is.LessThan(0), "Left-facing R10 mirrors once.");
            InputSystem.QueueStateEvent(keyboard, new KeyboardState()); yield return new WaitForSeconds(.3f);
            Directory.CreateDirectory("TestResults/HomeCamera"); File.WriteAllText("TestResults/HomeCamera/traversal.csv", csv.ToString());
            var interactor = actor.GetComponent<InteractionController>(); var controller = Object.FindFirstObjectByType<PrologueController>();
            foreach (var pair in new[] { (-1.25f, "Telephone_Interaction"), (-.65f, "DeskRadio_Interaction"), (.22f, "CaseFolder_Interaction"), (1.1f, "TravelBag_Interaction"), (2.45f, "Exit_Interaction") })
            {
                body.position = new Vector2(pair.Item1, body.position.y); yield return new WaitForFixedUpdate(); yield return null;
                Assert.That(((Component)interactor.FindNearest()).name, Is.EqualTo(pair.Item2));
                yield return Press(Key.E); Assert.That(controller.Reader.IsOpen, Is.True); yield return Press(Key.Escape);
                Assert.That(controller.Reader.IsOpen, Is.False);
            }
            body.position = new Vector2(0, body.position.y); follow.Snap();
            yield return Press(Key.F5); yield return Press(Key.F6);
            yield return CurrentRouteCapture.Save("camera-lights-off", 960);
            yield return Press(Key.F5); yield return Press(Key.F6);
            controller.Interact(PrologueInteraction.Phone); controller.Reader.Dismiss(true);
            controller.Interact(PrologueInteraction.Case); controller.Reader.Dismiss(true);
            controller.Interact(PrologueInteraction.Bag); controller.Reader.Dismiss(true);
            controller.Interact(PrologueInteraction.Exit); yield return null;
            Assert.That(Object.FindFirstObjectByType<HomeMilestoneEndpoint>().IsOpen, Is.True);
            yield return CurrentRouteCapture.Save("camera-endpoint", 960);
            yield return Press(Key.R); yield return new WaitForSeconds(.2f);
            Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(Home));
            Assert.That(Mathf.Abs(Camera.main.transform.position.x), Is.LessThan(.1f), "Restart snaps to the starting dead zone without a catch-up pan.");
            LogAssert.NoUnexpectedReceived();
        }

        [System.Serializable] private sealed class SurfaceScaleExpectation
        {
            public float[] floor_UvTransform, lower_wall_UvTransform, wall_UvTransform;
            public float[] floor_repeat_m, lower_wall_repeat_m;
            public float floor_board_width_m, lower_wall_board_height_m;
            public int board_courses;
        }
        [UnityTest] public IEnumerator ProcessedSurfacesKeepPublishedTintAndScale()
        {
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Home, new LoadSceneParameters(LoadSceneMode.Single));
            var expected = JsonUtility.FromJson<SurfaceScaleExpectation>(File.ReadAllText("Assets/_Game/Art/JournalistHome/Surfaces/Polish02/settings.json"));
            foreach (string name in new[] { "Warm_Plaster", "Wood_Floor", "Wood_LowerWall" })
            {
                const string folder = "Assets/_Game/Data/JournalistHome/Materials/";
                var original = AssetDatabase.LoadAssetAtPath<Material>(folder + "SurfacePolish01/" + name + "_Polish01.mat");
                var processed = AssetDatabase.LoadAssetAtPath<Material>(folder + "SurfacePolish02/" + name + "_Polish02.mat");
                Assert.That(processed.shader, Is.EqualTo(original.shader));
                Assert.That(processed.GetColor("_Tint"), Is.EqualTo(original.GetColor("_Tint")));
                var uv = name == "Warm_Plaster" ? expected.wall_UvTransform : name == "Wood_Floor" ? expected.floor_UvTransform : expected.lower_wall_UvTransform;
                Assert.That(processed.GetVector("_UvTransform"), Is.EqualTo(new Vector4(uv[0], uv[1], uv[2], uv[3])));
                var texture = (Texture2D)processed.GetTexture("_MainTex"); Assert.That(texture.width, Is.EqualTo(2048)); Assert.That(texture.height, Is.EqualTo(2048));
                var importer = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(texture));
                Assert.That(importer.sRGBTexture && importer.mipmapEnabled, Is.True); Assert.That(importer.wrapMode, Is.EqualTo(TextureWrapMode.Repeat));
                bool used = false;
                foreach (var renderer in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
                foreach (var material in renderer.sharedMaterials) { Assert.That(material, Is.Not.EqualTo(original)); used |= material == processed; }
                Assert.That(used, Is.True, name + " replacement is assigned to actual room renderers.");
            }
            Assert.That(2 / expected.floor_UvTransform[1], Is.EqualTo(expected.floor_repeat_m[1]).Within(.0001f));
            Assert.That(expected.floor_repeat_m[1] / expected.board_courses, Is.EqualTo(expected.floor_board_width_m).Within(.0001f));
            Assert.That(2 / expected.lower_wall_UvTransform[1], Is.EqualTo(expected.lower_wall_repeat_m[1]).Within(.0001f));
            Assert.That(expected.lower_wall_repeat_m[1] / expected.board_courses, Is.EqualTo(expected.lower_wall_board_height_m).Within(.0001f));
#endif
            yield return null; LogAssert.NoUnexpectedReceived();
        }

        [UnityTest] public IEnumerator CaptureCurrentSurfaceComparison()
        {
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Home, new LoadSceneParameters(LoadSceneMode.Single));
#endif
            yield return LocalizationSettings.InitializationOperation; yield return null;
            var actor = Object.FindFirstObjectByType<HomeCharacterController>(); actor.enabled = false;
            var body = actor.GetComponent<Rigidbody2D>(); var camera = Camera.main;
            var follow = camera.GetComponent<HomeCameraFollow>(); follow.enabled = false; camera.aspect = 16f / 9;
            bool polished = false;
            foreach (var renderer in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            foreach (var material in renderer.sharedMaterials) if (material != null && (material.name.EndsWith("_Polish01") || material.name.EndsWith("_Polish02"))) polished = true;
            foreach (float x in new[] { -2.8f, 0, 2.8f })
            {
                body.position = new Vector2(x, body.position.y); yield return new WaitForFixedUpdate(); yield return null;
                var p = camera.transform.position; var limits = follow.CameraLimits; p.x = Mathf.Clamp(x, limits.x, limits.y); camera.transform.position = p;
                yield return CurrentRouteCapture.Save("surface-" + (polished ? "after-" : "before-") + x.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture), 960);
                if (x == 0)
                {
                    var field = Object.FindFirstObjectByType<LabLightField>();
                    bool warm = field.warm.isOn, fill = field.neon.isOn; float ambient = field.ambient;
                    field.warm.isOn = false; field.neon.isOn = false; field.Apply();
                    yield return CurrentRouteCapture.Save("surface-ambient-only-reference", 960);
                    field.ambient = 1; field.Apply();
                    yield return CurrentRouteCapture.Save("surface-neutral-reference", 960);
                    field.ambient = ambient; field.warm.isOn = warm; field.neon.isOn = fill; field.Apply();
                }
            }
            LogAssert.NoUnexpectedReceived();
        }
    }
}
