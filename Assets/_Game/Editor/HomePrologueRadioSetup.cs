using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Localization;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Localization.Tables;
using UnityEngine.SceneManagement;

namespace Game894.Editor
{
    public static class HomePrologueRadioSetup
    {
        public const string EnglishControls="A/D: walk   E: interact\nA: previous page   D: next   Esc: close   F1: language";
        public const string RussianControls="A/D: идти   E: действие\nA: назад   D: далее   Esc: закрыть   F1: язык";

        [MenuItem("89.4/Journalist Home/Disable Prologue Radio")]
        public static void Apply()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play mode first.");
            var scene=EditorSceneManager.GetActiveScene();
            if(scene.path!=JournalistHomeIntegration.ScenePath)throw new InvalidOperationException("Open JournalistHome; no scene is reloaded.");
            Configure(scene);Undo.FlushUndoRecordObjects();AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            Debug.Log("Home radio is now a packable prop only. Shift, radio reading and radio audio disabled; current scene saved without rebuilding.");
        }

        public static void ApplyToSavedScene()
        {
            EditorSceneManager.OpenScene(JournalistHomeIntegration.ScenePath);Apply();
        }

        // Used by the explicit home integration as well as the loaded-scene patch.
        public static void Configure(Scene scene)
        {
            var objects=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).ToArray();
            var controller=objects.Select(t=>t.GetComponent<PrologueController>()).Single(c=>c!=null);
            var data=new SerializedObject(controller);
            var definition=(PrologueDefinition)data.FindProperty("definition").objectReferenceValue;
            Undo.RecordObject(definition,"Disable home radio ability");
            var settings=new SerializedObject(definition);settings.FindProperty("portableRadioAvailable").boolValue=false;settings.ApplyModifiedProperties();
            foreach(var radio in objects.Select(t=>t.GetComponent<RadioController>()).Where(c=>c!=null))
            {
                Undo.RecordObject(radio,"Disable home radio");radio.enabled=false;
                var radioData=new SerializedObject(radio);radioData.FindProperty("startPoweredOn").boolValue=false;radioData.ApplyModifiedProperties();
                var input=radio.GetComponent<RadioInput>();if(input!=null){Undo.RecordObject(input,"Disable home Shift");input.enabled=false;}
            }
            foreach(var item in objects.Select(t=>t.GetComponent<PrologueInteractable>()).Where(c=>c!=null))
            {
                var itemData=new SerializedObject(item);
                if(itemData.FindProperty("interaction").enumValueIndex!=(int)PrologueInteraction.Radio)continue;
                Undo.RecordObject(item,"Disable home radio interaction");item.enabled=false;
                var collider=item.GetComponent<BoxCollider2D>();Undo.RecordObject(collider,"Disable home radio trigger");collider.enabled=false;
            }
            var audio=objects.Select(t=>t.GetComponent<PrologueAudio>()).Single(c=>c!=null);
            var audioData=new SerializedObject(audio);
            foreach(string field in new[]{"broadcast","switchSource"})
            {
                var source=(AudioSource)audioData.FindProperty(field).objectReferenceValue;
                Undo.RecordObject(source,"Disable home radio playback");source.Stop();source.playOnAwake=false;source.enabled=false;
            }
            var collection=LocalizationEditorSettings.GetStringTableCollection(PrototypeText.TableName);
            foreach(string code in new[]{"en","ru"})
            {
                var table=(StringTable)collection.GetTable(code);table.AddEntry("home.ui.controls",code=="en"?EnglishControls:RussianControls);EditorUtility.SetDirty(table);
            }
            EditorUtility.SetDirty(collection.SharedData);
            var controls=(TMP_Text)data.FindProperty("controls").objectReferenceValue;
            Undo.RecordObject(controls,"Remove stale radio controls");controls.text=RussianControls;
        }
    }
}
