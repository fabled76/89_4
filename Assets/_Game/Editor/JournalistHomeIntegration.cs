using System;
using System.IO;
using System.Linq;
using DeadAir.Studies;
using TMPro;
using UnityEditor;
using UnityEditor.Localization;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Localization.Tables;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace DeadAir.Editor
{
    // Explicit one-time integration. Opening or playing the saved scene never regenerates it.
    public static class JournalistHomeIntegration
    {
        public const string ScenePath = "Assets/_Game/Scenes/JournalistHome.unity";
        const string Data = "Assets/_Game/Data/JournalistHome/Integration/";
        [Serializable] class Import { public string delivery; public float ppu; public float[] pivot; public Clip[] clips; }
        [Serializable] class Clip { public string role; public float endRootMetres; public Frame[] frames; }
        [Serializable] class Frame { public string asset; public float seconds, rootMetres; }

        [MenuItem("89.4/Play Current Game")]
        public static void Play()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(ScenePath); EditorApplication.isPlaying = true;
        }

        public static void SetHomeEntry()
        {
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        public static void Integrate()
        {
            if (!File.Exists("output/journalist_home/SHELL_READY.json")) throw new InvalidOperationException("Shell release required.");
            var home = EditorSceneManager.OpenScene(ScenePath);
            if (home.GetRootGameObjects().Any(r => r.name == "HomeGameplay")) throw new InvalidOperationException("Already integrated; saved home is never regenerated.");
            var camera = Root(home, "Architecture").GetComponentInChildren<Camera>();
            if (camera.GetComponent<AudioListener>() == null) camera.gameObject.AddComponent<AudioListener>();
            var motion = ImportMotion();
            var actorRoot = Root(home, "Actor").transform;
            var foot = actorRoot.Find("Hero_FootAnchor_Static_R09");
            var visual = foot.GetComponentInChildren<SpriteRenderer>();
            var player = new GameObject("PlayerBody"); player.transform.SetParent(actorRoot, false);
            player.transform.position = foot.position + Vector3.up * .91f;
            foot.SetParent(player.transform, true);
            var body = player.AddComponent<Rigidbody2D>(); body.gravityScale = 3;
            body.constraints = RigidbodyConstraints2D.FreezeRotation; body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            var box = player.AddComponent<BoxCollider2D>(); box.size = new Vector2(.64f, 1.8f);
            box.sharedMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>("Assets/_Game/Data/CorridorPlayer.physicsMaterial2D");
            var movement = player.AddComponent<PlayerController2D>(); Number(movement, "moveSpeed", 2f);
            var interaction = player.AddComponent<InteractionController>(); Number(interaction, "radius", .55f);
            var animated = player.AddComponent<HomeCharacterController>(); Ref(animated, "motion", motion); Ref(animated, "visual", visual);
            visual.sortingOrder = 100;
            foreach (float x in new[] { -3.45f, 3.45f })
            {
                var boundary = new GameObject("WalkBoundary"); boundary.transform.SetParent(Root(home, "Interaction").transform, false);
                boundary.transform.position = new Vector3(x, 1.4f, -.2f); boundary.AddComponent<BoxCollider2D>().size = new Vector2(.1f, 3);
            }

            // Clone the existing UI/audio/controller together, preserving their cross-references.
            var source = EditorSceneManager.OpenScene(CurrentPlayableInstaller.Entry, OpenSceneMode.Additive);
            var bundle = new GameObject("HomeGameplay"); SceneManager.MoveGameObjectToScene(bundle, source);
            Root(source, "PrologueUI").transform.SetParent(bundle.transform, true);
            Root(source, "Prologue").transform.SetParent(bundle.transform, true);
            Root(source, "Player").GetComponentInChildren<RadioController>().transform.SetParent(bundle.transform, true);
            var runtime = Object.Instantiate(bundle); runtime.name = "HomeGameplay";
            SceneManager.MoveGameObjectToScene(runtime, home);
            EditorSceneManager.CloseScene(source, true); SceneManager.SetActiveScene(home);
            var controller = runtime.GetComponentInChildren<PrologueController>(true);
            var reader = runtime.GetComponentInChildren<PrologueReadingPanel>(true);
            var radio = runtime.GetComponentInChildren<RadioController>(true);
            radio.transform.SetParent(player.transform, false); radio.transform.localPosition = Vector3.zero;
            var radioInput = radio.GetComponent<RadioInput>();
            Ref(controller, "movement", movement); Ref(controller, "interactor", interaction);
            Ref(controller, "radio", radio); Ref(controller, "radioInput", radioInput); Ref(controller, "reader", reader);
            Ref(controller, "journeyPrefab", null); Bool(controller, "tintPackedBag", false);
            Ref(reader, "movement", movement); Ref(reader, "interactor", interaction);
            var props = Root(home, "Props").transform;
            Ref(controller, "deskRadio", props.Find("DeskRadio_Base_LegacyPrelit").GetComponentInChildren<SpriteRenderer>());
            Ref(controller, "caseFolder", props.Find("CaseFolder_Base_LegacyPrelit").GetComponentInChildren<SpriteRenderer>());
            Ref(controller, "bag", props.Find("TravelBag_FootAnchor_LegacyPrelit").GetComponentInChildren<SpriteRenderer>());
            var audio = runtime.GetComponentInChildren<PrologueAudio>(true);
            Ref(audio, "radio", radio); Ref(audio, "reader", reader); Ref(audio, "controller", controller);
            if (!AssetDatabase.CopyAsset("Assets/_Game/Data/CurrentPlayable/CurrentPrologue.asset", Data + "HomeDefinition.asset")) throw new IOException("Home definition copy failed.");
            var definition = AssetDatabase.LoadAssetAtPath<PrologueDefinition>(Data + "HomeDefinition.asset");
            var definitionData = new SerializedObject(definition); definitionData.FindProperty("targetScenePath").stringValue = ScenePath; definitionData.ApplyModifiedPropertiesWithoutUndo();
            Ref(controller, "definition", definition); Ref(reader, "definition", definition); Ref(audio, "definition", definition);
            runtime.transform.Find("Prologue").SetParent(Root(home, "Audio").transform, true);

            foreach (var pair in new[] { ("Telephone", PrologueInteraction.Phone), ("CaseFolder", PrologueInteraction.Case),
                ("DeskRadio", PrologueInteraction.Radio), ("TravelBag", PrologueInteraction.Bag), ("Exit", PrologueInteraction.Exit) })
            {
                var anchor = Root(home, "Interaction").transform.Find(pair.Item1 + "_InteractionAnchor_UNCONFIGURED");
                anchor.name = pair.Item1 + "_Interaction";
                // Detection lives in the horizontal body band; the visual remains at its authored height/depth.
                var p = anchor.position; p.y = .9f; anchor.position = p;
                anchor.gameObject.AddComponent<BoxCollider2D>().isTrigger = true;
                anchor.GetComponent<BoxCollider2D>().size = new Vector2(.16f, .4f);
                var item = anchor.gameObject.AddComponent<PrologueInteractable>(); Ref(item, "controller", controller);
                var so = new SerializedObject(item); so.FindProperty("interaction").enumValueIndex = (int)pair.Item2;
                so.FindProperty("promptKey").stringValue = "prologue.prompt." + pair.Item2.ToString().ToLowerInvariant(); so.ApplyModifiedPropertiesWithoutUndo();
            }
            Endpoint(runtime, controller, reader);
            Light(home, visual);
            HomePrologueRadioSetup.Configure(home);
            EditorSceneManager.MarkSceneDirty(home); EditorSceneManager.SaveScene(home);
            AssetDatabase.SaveAssets();
            Debug.Log("HOME_INTEGRATION_SAVED: " + ScenePath);
        }

        static HomeCharacterMotion ImportMotion()
        {
            var import = JsonUtility.FromJson<Import>(File.ReadAllText(Data + "Character_R09/import.json"));
            foreach (var frame in import.clips.SelectMany(c => c.frames))
            {
                var t = (TextureImporter)AssetImporter.GetAtPath(frame.asset);
                t.textureType = TextureImporterType.Sprite; t.spriteImportMode = SpriteImportMode.Single;
                t.spritePixelsPerUnit = import.ppu; t.mipmapEnabled = false; t.alphaIsTransparency = true;
                t.textureCompression = TextureImporterCompression.Uncompressed;
                var settings = new TextureImporterSettings(); t.ReadTextureSettings(settings);
                settings.spriteAlignment = (int)SpriteAlignment.Custom; settings.spritePivot = new Vector2(import.pivot[0], import.pivot[1]);
                t.SetTextureSettings(settings); t.SaveAndReimport();
            }
            var motion = ScriptableObject.CreateInstance<HomeCharacterMotion>(); motion.pinnedDelivery = import.delivery; motion.allowMirroredLeft = true;
            foreach (var clip in import.clips)
            {
                var value = new HomeCharacterMotion.Clip { endRootMetres = clip.endRootMetres,
                    frames = clip.frames.Select(f => new HomeCharacterMotion.Frame { sprite = AssetDatabase.LoadAssetAtPath<Sprite>(f.asset), seconds = f.seconds, rootMetres = f.rootMetres }).ToArray() };
                switch (clip.role) { case "idle": motion.idle = value; break; case "walk": motion.walk = value; break;
                    case "entry_turn": motion.entryTurn = value; break; case "entry_step": motion.entryStep = value; break;
                    case "exit_turn": motion.exitTurn = value; break; case "exit_step": motion.exitStep = value; break; }
            }
            AssetDatabase.CreateAsset(motion, Data + "HomeCharacterMotion.asset"); return motion;
        }

        static void Endpoint(GameObject root, PrologueController controller, PrologueReadingPanel reader)
        {
            var canvas = root.GetComponentInChildren<Canvas>(true);
            var panel = new GameObject("HomeEndpointPanel", typeof(RectTransform), typeof(Image)); panel.transform.SetParent(canvas.transform, false);
            var rect = panel.GetComponent<RectTransform>(); rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero;
            panel.GetComponent<Image>().color = new Color(.025f, .035f, .05f, .98f);
            var font = root.GetComponentsInChildren<TMP_Text>(true).First().font;
            TMP_Text Label(string name, float y, float size)
            {
                var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI)); go.transform.SetParent(panel.transform, false);
                var r = go.GetComponent<RectTransform>(); r.anchorMin = r.anchorMax = new Vector2(.5f, .5f); r.sizeDelta = new Vector2(1040, 150); r.anchoredPosition = new Vector2(0, y);
                var text = go.GetComponent<TextMeshProUGUI>(); text.font = font; text.fontSize = size; text.alignment = TextAlignmentOptions.Center; text.raycastTarget = false; return text;
            }
            var endpoint = root.AddComponent<HomeMilestoneEndpoint>(); Ref(endpoint, "panel", panel); Ref(endpoint, "heading", Label("Heading", 100, 32)); Ref(endpoint, "body", Label("Body", -70, 26));
            Ref(controller, "homeEndpoint", endpoint); panel.SetActive(false);
            var collection = LocalizationEditorSettings.GetStringTableCollection(PrototypeText.TableName);
            foreach (string code in new[] { "en", "ru" })
            {
                var table = (StringTable)collection.GetTable(code);
                table.AddEntry("home.endpoint.title", code == "ru" ? "Прототип домашнего пролога завершён" : "Home prologue prototype complete");
                table.AddEntry("home.endpoint.body", code == "ru" ? "Вы ответили на звонок, изучили дело и собрались в путь.\nR — начать заново    F1 — язык" : "You answered the call, reviewed the case and packed for departure.\nR — restart    F1 — language");
                EditorUtility.SetDirty(table);
            }
            EditorUtility.SetDirty(collection.SharedData);
        }

        static void Light(Scene home, SpriteRenderer hero)
        {
            var root = Root(home, "Lighting").transform;
            var warm = root.Find("WarmLamp_SourceAnchor_NotIntegrated").gameObject.AddComponent<LabLightSource>(); warm.gameObject.name = "WarmLamp_Source";
            warm.color = new Color(1, .88f, .74f); warm.intensity = 1.1f; warm.range = 3; warm.directionality = .7f;
            var fill = root.Find("WindowFill_SourceAnchor_NotIntegrated").gameObject.AddComponent<LabLightSource>(); fill.gameObject.name = "WindowFill_Source";
            fill.color = new Color(.88f, .93f, 1); fill.intensity = .4f; fill.range = 4.5f; fill.directionality = .4f;
            var field = root.gameObject.AddComponent<LabLightField>(); field.warm = warm; field.neon = fill; field.ambient = .58f;
            Ref(root.gameObject.AddComponent<HomeLightControls>(), "field", field);
            var shader = Shader.Find("DeadAir/Studies/SpriteLightLab/SharedLightField");
            if (shader == null) throw new InvalidOperationException("Existing shared light shader missing.");
            var sprites = new Material(shader); sprites.SetFloat("_IsSprite", 1); sprites.SetFloat("_ZWrite", 0); sprites.SetFloat("_ZTest", 8); sprites.renderQueue = 3000;
            AssetDatabase.CreateAsset(sprites, Data + "HomeSprites.mat");
            var actorMat = new Material(sprites); actorMat.SetFloat("_Curvature", 1.25f); AssetDatabase.CreateAsset(actorMat, Data + "HomeActor.mat");
            var targets = home.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Renderer>(true))
                .Where(r => !r.name.Contains("ContactShadow") && !r.name.Contains("FloorOval")).ToArray();
            foreach (var renderer in targets)
            {
                if (renderer is SpriteRenderer) { renderer.sharedMaterial = renderer == hero ? actorMat : sprites; continue; }
                foreach (var mat in renderer.sharedMaterials.Where(m => m != null).Distinct())
                {
                    if (!AssetDatabase.GetAssetPath(mat).StartsWith("Assets/_Game/Data/JournalistHome/Materials/")) continue;
                    if (mat.shader == shader) continue;
                    var texture = mat.GetTexture("_BaseMap"); var tint = mat.GetColor("_BaseColor");
                    var scale = mat.GetTextureScale("_BaseMap"); var offset = mat.GetTextureOffset("_BaseMap");
                    mat.shader = shader; mat.SetTexture("_MainTex", texture); mat.SetColor("_Tint", tint);
                    mat.SetVector("_UvTransform", new Vector4(scale.x, scale.y, offset.x, offset.y)); EditorUtility.SetDirty(mat);
                }
            }
            field.targets = targets; field.Apply();
        }
        static GameObject Root(Scene scene, string name) => scene.GetRootGameObjects().Single(r => r.name == name);
        static void Ref(Object target, string field, Object value) { var s = new SerializedObject(target); s.FindProperty(field).objectReferenceValue = value; s.ApplyModifiedPropertiesWithoutUndo(); }
        static void Number(Object target, string field, float value) { var s = new SerializedObject(target); s.FindProperty(field).floatValue = value; s.ApplyModifiedPropertiesWithoutUndo(); }
        static void Bool(Object target, string field, bool value) { var s = new SerializedObject(target); s.FindProperty(field).boolValue = value; s.ApplyModifiedPropertiesWithoutUndo(); }
    }
}

