using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace Game894.Editor
{
    // Authored home snapshot, never a reconstruction from a historical route.
    public static class JournalistHomeIntegration
    {
        public const string ScenePath="Assets/_Game/Scenes/JournalistHome.unity";
        public const string Baseline="SourceArt/JournalistHome/Setup/JournalistHome.unity";
        [MenuItem("89.4/Play Current Game")]
        public static void Play()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            EditorSceneManager.OpenScene(ScenePath);EditorApplication.isPlaying=true;
        }
        public static void SetHomeEntry() => EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
        [MenuItem("89.4/Reset Language Preference")]
        public static void ResetLanguagePreference()
        {
            UnityEngine.PlayerPrefs.DeleteKey(PrototypeText.LocalePreferenceKey);UnityEngine.PlayerPrefs.Save();
        }
        [MenuItem("89.4/Journalist Home/Restore Missing Scene From Kept Baseline")]
        public static void Integrate()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)
                throw new InvalidOperationException("Save authoring changes and exit Play first.");
            if(File.Exists(ScenePath))throw new InvalidOperationException("Current home exists; it will never be overwritten or rebuilt.");
            if(!File.Exists(Baseline) || !File.Exists(Baseline+".meta"))throw new FileNotFoundException("Kept current-home baseline required.");
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));File.Copy(Baseline,ScenePath);
            if(!File.Exists(ScenePath+".meta"))File.Copy(Baseline+".meta",ScenePath+".meta");
            AssetDatabase.Refresh();SetHomeEntry();EditorSceneManager.OpenScene(ScenePath);
        }
    }
}
