using System.Collections;
using Game894.Studies;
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

namespace Game894.Tests
{
    public sealed class JournalistHomeTests
    {
        const string Scene = "Assets/_Game/Scenes/JournalistHome.unity";
        Keyboard keyboard;
        InputSettings original, settings;
        Rigidbody2D body;
        PrologueController controller;
        bool capturedWalk;
        bool hadLocale; string locale;
#if UNITY_EDITOR
        EditorBuildSettingsScene[] buildScenes;
#endif
        [UnitySetUp] public IEnumerator Setup()
        {
            hadLocale = PlayerPrefs.HasKey(PrototypeText.LocalePreferenceKey); locale = PlayerPrefs.GetString(PrototypeText.LocalePreferenceKey);
            original = InputSystem.settings; settings = Object.Instantiate(original);
            settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            InputSystem.settings = settings; keyboard = InputSystem.AddDevice<Keyboard>();
#if UNITY_EDITOR
            buildScenes = EditorBuildSettings.scenes; EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Scene, true) };
#endif
            yield return null;
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {
            if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
            InputSystem.settings = original; Object.Destroy(settings);
            if (hadLocale) PlayerPrefs.SetString(PrototypeText.LocalePreferenceKey, locale); else PlayerPrefs.DeleteKey(PrototypeText.LocalePreferenceKey);
            PlayerPrefs.Save();
#if UNITY_EDITOR
            EditorBuildSettings.scenes = buildScenes;
#endif
            yield return null;
        }
        IEnumerator Press(Key key)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(key)); yield return null; yield return null;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState()); yield return null; yield return null;
        }
        IEnumerator Walk(float x)
        {
            var direction = x > body.position.x ? Key.D : Key.A;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(direction));
            float timeout = Time.realtimeSinceStartup + 14;
            while ((x - body.position.x) * (direction == Key.D ? 1 : -1) > .035f && Time.realtimeSinceStartup < timeout)
            {
                if (!capturedWalk && body.GetComponent<HomeCharacterController>().Phase == HomeCharacterController.MotionPhase.Walk)
                { capturedWalk = true; yield return CurrentRouteCapture.Save("home-walk", 1600); }
                yield return null;
            }
            InputSystem.QueueStateEvent(keyboard, new KeyboardState()); yield return null;
            Assert.That(body.position.x, Is.EqualTo(x).Within(.12f), "A/D must actually walk to the object.");
            Assert.That(body.position.y - .91f, Is.InRange(-.025f, .04f), "Foot anchor stays on floorY0.");
        }
        IEnumerator Read()
        {
            yield return Press(Key.E); Assert.That(controller.Reader.IsOpen, Is.True);
            int pages = controller.Reader.ActiveDocument != null ? controller.Reader.ActiveDocument.PageCount : 1;
            for (int i = 0; i < pages; i++) yield return Press(Key.D);
            Assert.That(controller.Reader.IsOpen, Is.False);
        }
        [UnityTest] public IEnumerator HomeRadioStaysUnavailableBeforePackingAfterPackingAndReopen()
        {
            foreach(string code in new[]{"en","ru"})
            {
#if UNITY_EDITOR
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Scene,new LoadSceneParameters(LoadSceneMode.Single));
#endif
                yield return LocalizationSettings.InitializationOperation;yield return null;
                LocalizationSettings.SelectedLocale=LocalizationSettings.AvailableLocales.GetLocale(code);yield return null;yield return null;
                controller=Object.FindFirstObjectByType<PrologueController>();body=Object.FindFirstObjectByType<HomeCharacterController>().GetComponent<Rigidbody2D>();
                var radio=body.GetComponentInChildren<RadioController>();var battery=radio.GetComponent<BatteryComponent>();
                var audio=Object.FindFirstObjectByType<PrologueAudio>();
                float charge=battery.Charge;
                Assert.That(controller.PortableRadioAvailable,Is.False);
#if UNITY_EDITOR
                var data=new SerializedObject(controller);
                var text=(TMPro.TMP_Text)data.FindProperty("controls").objectReferenceValue;
                StringAssert.DoesNotContain("Shift",text.text);StringAssert.DoesNotContain("радио",text.text);StringAssert.DoesNotContain("radio",text.text);
                var audioData=new SerializedObject(audio);
                var switches=(AudioSource)audioData.FindProperty("switchSource").objectReferenceValue;
                Assert.That(switches.enabled,Is.False);Assert.That(switches.playOnAwake,Is.False);
#endif
                foreach(bool packed in new[]{false,true})
                {
                    if(packed)
                    {
                        yield return Walk(-1.25f);yield return Read();Assert.That(controller.CallCompleted,Is.True);
                        yield return Walk(.22f);yield return Read();Assert.That(controller.CaseReviewed,Is.True);
                        yield return Walk(1.1f);yield return Read();
                        Assert.That(controller.BagPrepared,Is.True);
                    }
                    Assert.That(radio.enabled || radio.GetComponent<RadioInput>().enabled,Is.False);
                    Assert.That(controller.CanUse(PrologueInteraction.Radio),Is.False);
                    controller.Interact(PrologueInteraction.Radio);Assert.That(controller.Reader.IsOpen,Is.False);
                    yield return Press(Key.LeftShift);yield return Press(Key.LeftShift);
                    radio.SetPower(true);Assert.That(radio.IsOn,Is.False,"Disabled home component must reject power requests.");
                    Assert.That(audio.Broadcast.isPlaying || audio.Broadcast.enabled,Is.False);
                    body.position=new Vector2(-.65f,body.position.y);yield return new WaitForFixedUpdate();yield return null;
                    var target=body.GetComponent<InteractionController>().FindNearest() as Component;
                    Assert.That(target==null || target.name!="DeskRadio_Interaction",Is.True);
                    yield return Press(Key.E);
                    if(controller.Reader.ActiveDocument!=null)
                    {
#if UNITY_EDITOR
                        var definition=(PrologueDefinition)new SerializedObject(controller).FindProperty("definition").objectReferenceValue;
                        Assert.That(controller.Reader.ActiveDocument,Is.Not.EqualTo(definition.RadioBeforeCase).And.Not.EqualTo(definition.RadioAfterCase));
#endif
                    }
                    controller.Reader.Dismiss(false);yield return null;
                    Assert.That(battery.Charge,Is.EqualTo(charge));
                }
                // Review lighting remains independent of removed radio controls.
#if UNITY_EDITOR
                var lightData=new SerializedObject(Object.FindFirstObjectByType<HomeLightControls>());
                var desk=(HomeLightSource)lightData.FindProperty("primary").objectReferenceValue;
                var window=(HomeLightSource)lightData.FindProperty("secondary").objectReferenceValue;
                bool deskOn=desk.isOn,windowOn=window.isOn;
                yield return Press(Key.F5);yield return Press(Key.F6);
                Assert.That(desk.isOn,Is.EqualTo(!deskOn));Assert.That(window.isOn,Is.EqualTo(!windowOn));
                yield return Press(Key.F5);yield return Press(Key.F6);
#endif
                yield return CurrentRouteCapture.Save("home-no-radio-"+code,960);
                LogAssert.NoUnexpectedReceived();
            }
        }
        [UnityTest] public IEnumerator CompleteHomeInBothLocalesAndRestart()
        {
            foreach (string code in new[] { "en", "ru" })
            {
#if UNITY_EDITOR
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Scene, new LoadSceneParameters(LoadSceneMode.Single));
#endif
                yield return LocalizationSettings.InitializationOperation;
                LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale(code); yield return null; yield return null;
                controller = Object.FindFirstObjectByType<PrologueController>();
                body = Object.FindFirstObjectByType<HomeCharacterController>().GetComponent<Rigidbody2D>();
                yield return new WaitForSeconds(.2f);
                Assert.That(Object.FindObjectsByType<LabContactOval>(FindObjectsSortMode.None).Length, Is.EqualTo(1));
                var audio = Object.FindFirstObjectByType<PrologueAudio>();
                Assert.That(audio.Broadcast.clip, Is.Not.Null); Assert.That(audio.Broadcast.isPlaying, Is.False);
                var radio = Object.FindFirstObjectByType<RadioController>(FindObjectsInactive.Include);
                yield return Press(Key.LeftShift); Assert.That(radio.IsOn, Is.False); Assert.That(audio.Broadcast.isPlaying, Is.False);
                yield return Press(Key.LeftShift); Assert.That(radio.IsOn, Is.False);
                var field = Object.FindFirstObjectByType<HomeLightField>();
                Assert.That(field.receivers.Length, Is.GreaterThan(20));
                yield return CurrentRouteCapture.Save("home-start-" + code, 1600);
                yield return Press(Key.F5); yield return Press(Key.F6); field.Apply();
                yield return CurrentRouteCapture.Save("home-lights-off-" + code, 1600);
                yield return Press(Key.F5); yield return Press(Key.F6); field.Apply();
                // Early departure is recoverable; then cancel and reopen the real phone.
                yield return Walk(2.45f); yield return Read(); Assert.That(controller.DepartureStarted, Is.False);
                yield return Walk(-1.25f); yield return Press(Key.E); Assert.That(controller.Reader.IsOpen, Is.True);
                yield return Press(Key.Escape); Assert.That(controller.CallCompleted, Is.False);
                yield return Read(); Assert.That(controller.CallCompleted, Is.True);
                yield return CurrentRouteCapture.Save("home-phone-" + code, 1600);
                yield return Walk(.22f); yield return Read(); Assert.That(controller.CaseReviewed, Is.True);
                yield return Walk(1.1f); yield return Read(); Assert.That(controller.BagPrepared, Is.True);
                // The packed bag retains access to mandatory case text.
                yield return Read();
                yield return Walk(2.45f); yield return Press(Key.E);
                Assert.That(controller.DepartureStarted, Is.True);
                Assert.That(Object.FindFirstObjectByType<HomeMilestoneEndpoint>().IsOpen, Is.True);
                Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(Scene));
                yield return CurrentRouteCapture.Save("home-endpoint-" + code, 1600);
                yield return Press(Key.R); yield return new WaitForSeconds(.5f);
                controller = Object.FindFirstObjectByType<PrologueController>();
                Assert.That(controller.DepartureStarted || controller.CallCompleted || controller.BagPrepared, Is.False);
                Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(Scene));
                LogAssert.NoUnexpectedReceived();
            }
            body = Object.FindFirstObjectByType<HomeCharacterController>().GetComponent<Rigidbody2D>();
            float start = body.position.x;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.RightArrow, Key.W, Key.S));
            yield return new WaitForSeconds(.3f); Assert.That(body.position.x, Is.EqualTo(start).Within(.01f));
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D)); yield return new WaitForSeconds(6);
            var rightWall=System.Linq.Enumerable.First(System.Linq.Enumerable.OrderByDescending(
                System.Linq.Enumerable.Where(Object.FindObjectsByType<BoxCollider2D>(FindObjectsSortMode.None),c=>c.name=="WalkBoundary"),c=>c.bounds.center.x));
            Assert.That(body.GetComponent<BoxCollider2D>().bounds.max.x, Is.LessThanOrEqualTo(rightWall.bounds.min.x+.03f), "Current owner-authored boundary blocks the actor.");
            Assert.That(body.GetComponent<HomeCharacterController>().Phase, Is.EqualTo(HomeCharacterController.MotionPhase.Idle), "Blocked body must not cycle walk frames.");
            yield return CurrentRouteCapture.Save("home-blocked", 1600);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest] public IEnumerator LanguageSettingsStayAboveHomeEndpoint()
        {
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Scene, new LoadSceneParameters(LoadSceneMode.Single));
#endif
            yield return LocalizationSettings.InitializationOperation; yield return null;
            controller = Object.FindFirstObjectByType<PrologueController>();
            controller.Interact(PrologueInteraction.Phone); controller.Reader.Dismiss(true);
            controller.Interact(PrologueInteraction.Case); controller.Reader.Dismiss(true);
            controller.Interact(PrologueInteraction.Bag); controller.Reader.Dismiss(true);
            controller.Interact(PrologueInteraction.Exit);
            yield return Press(Key.F1);
            var panel = GameObject.Find("LanguageSettingsPanel"); Assert.That(panel, Is.Not.Null);
            Assert.That(panel.transform.GetSiblingIndex(), Is.EqualTo(panel.transform.parent.childCount - 1));
            yield return Press(Key.Digit2); yield return null;
            Assert.That(LocalizationSettings.SelectedLocale.Identifier.Code, Is.EqualTo("ru"));
            Assert.That(PlayerPrefs.GetString(PrototypeText.LocalePreferenceKey), Is.EqualTo("ru"));
            yield return CurrentRouteCapture.Save("home-endpoint-language", 1600);
            yield return Press(Key.F1);
            Assert.That(Object.FindFirstObjectByType<HomeMilestoneEndpoint>().IsOpen, Is.True);
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest] public IEnumerator FacingMatchesActualHorizontalTravel()
        {
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Scene, new LoadSceneParameters(LoadSceneMode.Single));
#endif
            yield return LocalizationSettings.InitializationOperation; yield return null;
            var actor = Object.FindFirstObjectByType<HomeCharacterController>();
            var rigidbody = actor.GetComponent<Rigidbody2D>();
            var sprite = actor.GetComponentInChildren<SpriteRenderer>();
            rigidbody.position = new Vector2(.1f, .91f);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D)); yield return new WaitForSeconds(.3f);
            Assert.That(rigidbody.linearVelocity.x, Is.GreaterThan(.1f));
            Assert.That(sprite.transform.localScale.x, Is.GreaterThan(0)); Assert.That(sprite.flipX, Is.False);
            yield return CurrentRouteCapture.Save("home-facing-right", 1600);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState()); yield return new WaitForSeconds(2);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.A)); yield return new WaitForSeconds(.3f);
            Assert.That(rigidbody.linearVelocity.x, Is.LessThan(-.1f));
            Assert.That(sprite.transform.localScale.x, Is.LessThan(0)); Assert.That(sprite.flipX, Is.False);
            yield return CurrentRouteCapture.Save("home-facing-left", 1600);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest] public IEnumerator InspectorSpeedControlsVelocityAndReleaseStopsImmediately()
        {
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Scene, new LoadSceneParameters(LoadSceneMode.Single));
#endif
            yield return LocalizationSettings.InitializationOperation; yield return null;
            var actor = Object.FindFirstObjectByType<HomeCharacterController>();
            var movement = actor.GetComponent<PlayerController2D>();
            var rigidbody = actor.GetComponent<Rigidbody2D>();
            rigidbody.position = new Vector2(0, .91f);
            Assert.That(movement.MoveSpeed, Is.EqualTo(2), "Saved home must use the new usable default.");
#if UNITY_EDITOR
            void Speed(float speed) { var s = new SerializedObject(movement); s.FindProperty("moveSpeed").floatValue = speed; s.ApplyModifiedPropertiesWithoutUndo(); }
            Speed(1);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D)); yield return null;
            for (int i = 0; i < 5; i++) yield return new WaitForFixedUpdate();
            Assert.That(rigidbody.linearVelocity.x, Is.EqualTo(1).Within(.01f));
            Speed(3);
            for (int i = 0; i < 5; i++) yield return new WaitForFixedUpdate();
            Assert.That(rigidbody.linearVelocity.x, Is.EqualTo(3).Within(.01f));
            InputSystem.QueueStateEvent(keyboard, new KeyboardState()); yield return null;
            yield return new WaitForFixedUpdate();
            Assert.That(rigidbody.linearVelocity.x, Is.Zero.Within(.001f));
            float stoppedX = rigidbody.position.x;
            yield return new WaitForSeconds(.6f);
            Assert.That(rigidbody.position.x, Is.EqualTo(stoppedX).Within(.002f), "Settling animation must never keep translating.");
            Assert.That(actor.Phase, Is.EqualTo(HomeCharacterController.MotionPhase.Idle));
            Speed(2);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.A)); yield return null; yield return new WaitForFixedUpdate();
            Assert.That(rigidbody.linearVelocity.x, Is.EqualTo(-2).Within(.01f), "Direction change responds on the next physics step.");
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
#endif
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest] public IEnumerator WalkCadenceCanSlowWithoutChangingMovementSpeed()
        {
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Scene, new LoadSceneParameters(LoadSceneMode.Single));
#endif
            yield return LocalizationSettings.InitializationOperation; yield return null;
            var actor = Object.FindFirstObjectByType<HomeCharacterController>();
            var rigidbody = actor.GetComponent<Rigidbody2D>();
            var sprite = actor.GetComponentInChildren<SpriteRenderer>();
            var frames = new System.Collections.Generic.HashSet<Sprite>();
            int normalChanges = 0, slowChanges = 0;
#if UNITY_EDITOR
            var data = new SerializedObject(actor);
            Assert.That(data.FindProperty("walkAnimationSpeed").floatValue, Is.EqualTo(.5f));
            foreach (float cadence in new[] { 1f, .35f })
            {
                data.Update(); data.FindProperty("walkAnimationSpeed").floatValue = cadence; data.ApplyModifiedPropertiesWithoutUndo();
                rigidbody.position = new Vector2(-1, .91f);
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D)); yield return null;
                frames.Clear(); Sprite previous = null; int changes = 0;
                for (int i = 0; i < 22; i++)
                {
                    yield return new WaitForFixedUpdate(); yield return null;
                    Assert.That(rigidbody.linearVelocity.x, Is.EqualTo(2).Within(.01f));
                    frames.Add(sprite.sprite);
                    if (previous != null && sprite.sprite != previous) changes++;
                    previous = sprite.sprite;
                }
                Assert.That(frames.Count, Is.GreaterThan(1));
                if (cadence == 1) normalChanges = changes; else slowChanges = changes;
                InputSystem.QueueStateEvent(keyboard, new KeyboardState()); yield return null; yield return new WaitForSeconds(.4f);
            }
            Assert.That(slowChanges, Is.LessThan(normalChanges * .7f), "Lower cadence must visibly reduce sprite frame changes at the same body speed.");
#endif
            LogAssert.NoUnexpectedReceived();
        }
    }
}
