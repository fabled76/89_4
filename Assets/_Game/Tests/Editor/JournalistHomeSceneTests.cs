using System.Linq;
using DeadAir.Editor;
using DeadAir.Studies;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DeadAir.Tests
{
    public sealed class JournalistHomeSceneTests
    {
        [Test] public void SavedHomeReopensWithPinnedMotionLightAndAudio()
        {
            var scene = EditorSceneManager.OpenScene(JournalistHomeIntegration.ScenePath);
            var roots = scene.GetRootGameObjects();
            var objects = roots.SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToArray();
            foreach (var item in objects) Assert.That(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(item.gameObject), Is.Zero, item.name);
            var camera = roots.SelectMany(r => r.GetComponentsInChildren<Camera>(true)).Single();
            Assert.That(camera.orthographicSize, Is.GreaterThan(0), "Preserve the owner's editable zoom.");
            Assert.That(camera.GetComponent<HomeCameraFollow>(), Is.Not.Null);
            Assert.That(camera.transform.eulerAngles.x, Is.EqualTo(12).Within(.001f));
            Assert.That(roots.SelectMany(r => r.GetComponentsInChildren<AudioListener>(true)).Count(), Is.EqualTo(1));
            var motion = AssetDatabase.LoadAssetAtPath<HomeCharacterMotion>("Assets/_Game/Data/JournalistHome/Integration/HomeCharacterMotion.asset");
            Assert.That(motion.pinnedDelivery, Is.EqualTo("CHARACTER_HOME_R09_V1"));
            var frames = new[] { motion.idle, motion.walk, motion.entryStep, motion.entryTurn, motion.exitStep, motion.exitTurn }.SelectMany(c => c.frames).ToArray();
            Assert.That(frames.Length, Is.EqualTo(32)); // 34 imported PNGs include two non-clip reference poses.
            foreach (var frame in frames)
            {
                Assert.That(frame.sprite, Is.Not.Null);
                Assert.That(frame.sprite.pixelsPerUnit, Is.EqualTo(331.034472f).Within(.001f));
            }
            Assert.That(motion.walk.endRootMetres / motion.walk.Duration, Is.EqualTo(.72f).Within(.0001f));
            var field = roots.SelectMany(r => r.GetComponentsInChildren<LabLightField>(true)).Single();
            Assert.That(field.warm != null && field.neon != null, Is.True);
            foreach (var target in field.targets)
            {
                // The owner's outside photograph intentionally stays unlit; room and actor use the field.
                string shader = target.sharedMaterial.shader.name;
                if (target.name == "OutsideView_NeutralPlane_NoGeography")
                    Assert.That(shader, Is.EqualTo("DeadAir/Studies/SpriteLightLab/SharedLightField").Or.EqualTo("Universal Render Pipeline/Unlit"), target.name);
                else Assert.That(shader, Is.EqualTo("DeadAir/Studies/SpriteLightLab/SharedLightField"), target.name);
            }
            Assert.That(roots.SelectMany(r => r.GetComponentsInChildren<LabContactOval>(true)).Count(), Is.EqualTo(1));
            var audio = roots.SelectMany(r => r.GetComponentsInChildren<PrologueAudio>(true)).Single();
            foreach (string name in new[] { "ambience", "broadcast", "ring", "receiver", "switchSource", "hangupSource" })
                Assert.That(new SerializedObject(audio).FindProperty(name).objectReferenceValue, Is.Not.Null, name);
            Assert.That(audio.Broadcast.clip, Is.Not.Null);
            Assert.That(roots.SelectMany(r => r.GetComponentsInChildren<HomeMilestoneEndpoint>(true)).Count(), Is.EqualTo(1));
            Assert.That(EditorBuildSettings.scenes.Select(s => s.path), Is.EqualTo(new[] { JournalistHomeIntegration.ScenePath }));
            Assert.That(EditorBuildSettings.scenes[0].enabled, Is.True);
        }
    }
}
