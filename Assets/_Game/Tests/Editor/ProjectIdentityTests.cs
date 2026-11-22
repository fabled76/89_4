using System;
using System.Linq;
using System.IO;
using Game894.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game894.Tests
{
    public sealed class ProjectIdentityTests
    {
        [Test] public void KeptHomeBaselineCannotOverwriteTheAuthoredScene()
        {
            EditorSceneManager.OpenScene(JournalistHomeIntegration.ScenePath);
            var before=File.ReadAllBytes(JournalistHomeIntegration.ScenePath);
            Assert.That(File.Exists(JournalistHomeIntegration.Baseline),Is.True);
            Assert.That(File.ReadAllText(JournalistHomeIntegration.Baseline).Replace("\r\n","\n"),
                Is.EqualTo(File.ReadAllText(JournalistHomeIntegration.ScenePath).Replace("\r\n","\n")));
            Assert.Throws<InvalidOperationException>(()=>JournalistHomeIntegration.Integrate());
            Assert.That(File.ReadAllBytes(JournalistHomeIntegration.ScenePath),Is.EqualTo(before));
        }

        [Test] public void RenamedAssembliesAndSavedScenesResolveTheirReferences()
        {
            Assert.That(PlayerSettings.productName,Is.EqualTo("89.4"));
            Assert.That(PlayerSettings.companyName,Is.EqualTo("89.4"));
            foreach(string assembly in new[]{"Game894.Runtime","Game894.Editor","Game894.Blockout.Editor","Game894.PlayModeTests","Game894.EditModeTests"})
                Assert.That(AppDomain.CurrentDomain.GetAssemblies().Any(a=>a.GetName().Name==assembly),Is.True,assembly);
            Assert.That(typeof(PrologueController).Assembly.GetName().Name,Is.EqualTo("Game894.Runtime"));
            foreach(string path in AssetDatabase.FindAssets("t:Scene",new[]{"Assets/_Game/Scenes"}).Select(AssetDatabase.GUIDToAssetPath))
            {
                var scene=EditorSceneManager.OpenScene(path);
                foreach(var root in scene.GetRootGameObjects())
                foreach(var item in root.GetComponentsInChildren<Transform>(true))
                {
                    Assert.That(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(item.gameObject),Is.Zero,path+"/"+item.name);
                    foreach(var script in item.GetComponents<MonoBehaviour>())
                    {
                        if(script==null || script.GetType().Namespace==null || !script.GetType().Namespace.StartsWith("Game894"))continue;
                        CheckReferences(script,path+"/"+item.name);
                    }
                }
            }
            foreach(string path in AssetDatabase.FindAssets("t:ScriptableObject",new[]{"Assets/_Game/Data"}).Select(AssetDatabase.GUIDToAssetPath))
            {
                var asset=AssetDatabase.LoadMainAssetAtPath(path);
                Assert.That(asset,Is.Not.Null,path);
                if(asset.GetType().Namespace=="Game894")CheckReferences(asset,path);
            }
            foreach(string shader in new[]{"89.4/Home/WindowGlass","89.4/Home/LightingV2","89.4/Home/BoundaryFade","89.4/Studies/SpriteLightLab/ContactOval","89.4/Studies/SpriteLightLab/SharedLightField"})
                Assert.That(Shader.Find(shader),Is.Not.Null,shader);
            EditorSceneManager.OpenScene("Assets/_Game/Scenes/JournalistHome.unity");
            Assert.That(UnityEngine.Object.FindFirstObjectByType<PrologueController>().PortableRadioAvailable,Is.False);
        }

        private static void CheckReferences(UnityEngine.Object target,string context)
        {
            var iterator=new SerializedObject(target).GetIterator();
            while(iterator.Next(true))
                if(iterator.propertyType==SerializedPropertyType.ObjectReference && iterator.objectReferenceValue==null)
                    Assert.That(iterator.objectReferenceInstanceIDValue,Is.Zero,context+"/"+iterator.propertyPath);
        }
    }
}
