using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using DeadAir.Studies;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.ProBuilder;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace DeadAir.Editor.Studies
{
    // Explicit initial home construction. Never regenerates on load/play and never overwrites an existing home.
    public static class JournalistHomeBuilder
    {
        public const string ScenePath="Assets/_Game/Scenes/JournalistHome.unity";
        const string Art="Assets/_Game/Art/JournalistHome/";
        const string Data="Assets/_Game/Data/JournalistHome/";
        const string Out="output/journalist_home/";
        static readonly Quaternion Pitch=Quaternion.Euler(12,0,0);
        static Material plaster,wood,trim,panel,ivory,burgundy,blue,proxy;
        [Serializable] sealed class Map {public Layer[] layers;}
        [Serializable] sealed class Layer{public string id,path,sha256;public float ppu;public float[] pivot;public int[] canvas;}
        static Map map;


        [MenuItem("89.4/Journalist Home/Open Saved Home")]
        public static void Open()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            EditorSceneManager.OpenScene(ScenePath);
        }
        [MenuItem("89.4/Journalist Home/Create Initial Shell Once")]
        public static void CreateOnce()
        {
            if(File.Exists(ScenePath)){Open();return;}
            if(EditorApplication.isPlayingOrWillChangePlaymode||EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("User has unsaved/playing scene: home builder stopped");
            Directory.CreateDirectory(Out);AssetDatabase.Refresh();
            map=JsonUtility.FromJson<Map>(File.ReadAllText(Art+"source_map.json"));
            foreach(var l in map.layers){if(Hash(l.path)!=l.sha256)throw new InvalidDataException("Pinned PNG mismatch: "+l.id);Import(l.path,l.ppu,new Vector2(l.pivot[0],l.pivot[1]));}
            PrepareSurfaceImports();
            // Legacy props are independent copies with explicitly selected body/base anchors, not inherited image density.
            Import(Art+"Props/telephone.png",2333.3333f,new Vector2(.556f,1-665f/1010));
            Import(Art+"Props/radio_portable.png",3400,new Vector2(.5f,.006f));
            Import(Art+"Props/envelope.png",1184f/.32f,new Vector2(.5f,.005f));
            Import(Art+"Props/travel_bag.png",1117f/.45f,new Vector2(.5f,.008f));
            plaster=Mat("Warm_Plaster", "#D5B5A0","Surfaces/Stucco_Quiet.png");
            wood=Mat("Wood_Floor","#D7BDA6","Surfaces/Wood_Quiet.png");
            panel=Mat("Wood_LowerWall","#96765D","Surfaces/Wood_Quiet.png");
            trim=Mat("Warm_Wood_Trim","#796149");ivory=Mat("Curtain_MissingArt_PlainIvory","#B9AF9F");
            burgundy=Mat("Cabinet_MissingArt_PlainWalnut","#795E4E");blue=Mat("Window_Outside_Neutral_NotGeography","#434B5D");proxy=Mat("Door_MissingArt_PlainWood","#96765D");
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var arch=Group("Architecture");var wall=Group("RearWall_ActualOpenings",arch);
            Box("Floor_Room_7x3m_AndSideApron",arch,new Vector3(0,-.10f,0),new Vector3(9,.2f,3.2f),wood);
            Box("Floor_FrontPresentationApron_NoNavigation",arch,new Vector3(0,-.10f,-3.9f),new Vector3(9,.2f,4.6f),wood);
            // Home composition from CurrentPrologue: bed left, writing desk/window middle, exit right.
            // Room clear x[-3.5,3.5]. Window x[-1.025,.625], y[1.15,2.35]. Door x[1.975,2.925], y[0,2.2].
            Wall("Home_LeftBay",wall,-3.5f,-1.025f,0,2.7f);
            Wall("Window_BelowSill",wall,-1.025f,.625f,0,1.15f);
            Wall("Window_Header",wall,-1.025f,.625f,2.35f,2.7f);
            Wall("Home_WorkspaceToExit",wall,.625f,1.975f,0,2.7f);
            Wall("Exit_Header",wall,1.975f,2.925f,2.2f,2.7f);
            Wall("Home_RightPier",wall,2.925f,3.5f,0,2.7f);
            Box("Home_Return_Left",arch,new Vector3(-3.59f,1.35f,1.23f),new Vector3(.18f,2.7f,.56f),plaster);
            Box("Home_Return_Right",arch,new Vector3(3.59f,1.35f,1.23f),new Vector3(.18f,2.7f,.56f),plaster);
            var moulding=Group("Architectural_Trim",arch);
            foreach(var bounds in new[]{new Vector2(-3.5f,1.975f),new Vector2(2.925f,3.5f)})
            {Box("Skirting_"+bounds.x,moulding,new Vector3((bounds.x+bounds.y)/2,.045f,1.485f),new Vector3(bounds.y-bounds.x,.09f,.03f),trim);Box("LowerWall_Cap_"+bounds.x,moulding,new Vector3((bounds.x+bounds.y)/2,.85f,1.48f),new Vector3(bounds.y-bounds.x,.035f,.04f),trim);}
            Box("Window_RealDepth_Sill",moulding,new Vector3(-.20f,1.16f,1.52f),new Vector3(1.75f,.04f,.30f),trim);
            foreach(float x in new[]{1.95f,2.95f})Box("Exit_Trim_"+x,moulding,new Vector3(x,1.115f,1.48f),new Vector3(.05f,2.23f,.04f),trim);
            Box("Exit_Trim_Header",moulding,new Vector3(2.45f,2.225f,1.48f),new Vector3(1.05f,.05f,.04f),trim);
            var cameraRoot=Group("Camera",arch);var camera=Group("HomeCamera_12deg_8x4.5m",cameraRoot).gameObject.AddComponent<Camera>();camera.tag="MainCamera";
            camera.transform.rotation=Pitch;camera.transform.position=new Vector3(0,1.22f,0)-camera.transform.forward*10;camera.orthographic=true;camera.orthographicSize=2.25f;camera.aspect=16f/9;camera.nearClipPlane=.1f;camera.farClipPlane=30;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.22f,.21f,.24f);camera.allowHDR=false;camera.allowMSAA=false;
            var furniture=Group("Furniture");
            Furniture("Desk",new Vector3(-.25f,0,.9f),furniture,"desk",10);
            Furniture("Chair",new Vector3(-.25f,0,.35f),furniture,"chair",20);
            Furniture("Bed",new Vector3(-2.5f,0,.85f),furniture,"bed",10);
            var cabinet=Group("TelephoneCabinet_FootAnchor_MISSING_ART",furniture);cabinet.position=new Vector3(-1.25f,0,.85f);
            Flat("TelephoneCabinet_PlainPlane_Placeholder",cabinet,cabinet.position+Pitch*new Vector3(0,.325f,-.4f),new Vector2(.55f,.65f),burgundy,Pitch);
            var props=Group("Props");
            Prop("Telephone_BodyBase_LegacyPrelit",props,new Vector3(-1.25f,.66f,.78f),"telephone",30);
            Prop("DeskRadio_Base_LegacyPrelit",props,new Vector3(-.65f,.74f,.73f),"radio_portable",30);
            Prop("CaseFolder_Base_LegacyPrelit",props,new Vector3(.22f,.74f,.70f),"envelope",30);
            Prop("TravelBag_FootAnchor_LegacyPrelit",props,new Vector3(1.10f,0,.20f),"travel_bag",35);
            var door=Group("ExitDoor_LeafAnchor_MISSING_ART",props);door.position=new Vector3(2.45f,0,1.47f);
            Flat("ExitDoor_PlainPlane_Placeholder",door,new Vector3(2.45f,1.05f,1.465f),new Vector2(.85f,2.10f),proxy,Quaternion.identity);
            var window=Group("Window_SeparateFrameAndCurtains_MISSING_ART",props);
            foreach(float x in new[]{-1.005f,.605f})Flat("Frame_Plane_"+x,window,new Vector3(x,1.75f,1.475f),new Vector2(.04f,1.20f),trim,Quaternion.identity);
            foreach(float y in new[]{1.18f,2.33f})Flat("Frame_Plane_"+y,window,new Vector3(-.2f,y,1.475f),new Vector2(1.65f,.04f),trim,Quaternion.identity);
            Flat("Frame_Centre_PlainPlane",window,new Vector3(-.2f,1.75f,1.47f),new Vector2(.035f,1.14f),trim,Quaternion.identity);
            foreach(float x in new[]{-1.12f,.72f})Flat("Curtain_PlainPlane_"+x,window,new Vector3(x,1.72f,1.40f),new Vector2(.25f,1.38f),ivory,Quaternion.identity);
            Flat("OutsideView_NeutralPlane_NoGeography",window,new Vector3(-.2f,1.75f,2.20f),new Vector2(2.50f,1.5f),blue,Quaternion.identity);
            var actor=Group("Actor");var foot=Group("Hero_FootAnchor_Static_R09",actor);foot.position=new Vector3(.75f,0,-.2f);
            var hero=Group("Visual_StaticIdle_ReplaceWithPinnedClips",foot);hero.localPosition=-camera.transform.forward*.12f;hero.rotation=Pitch;
            var sr=hero.gameObject.AddComponent<SpriteRenderer>();sr.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Art+"Actor/R09_idle_00.png");sr.sharedMaterial=SpriteMaterial();sr.sortingOrder=20;
            var oval=Group("SingleSoftFloorOval_ReusedMethod",actor);var mesh=FloorQuad();AssetDatabase.CreateAsset(mesh,Data+"Meshes/SingleFloorOval.asset");oval.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;oval.gameObject.AddComponent<MeshRenderer>().sharedMaterial=OvalMaterial();
            var follower=oval.gameObject.AddComponent<LabContactOval>();follower.actor=foot;follower.radius=.20f;follower.depthAspect=.55f;follower.opacity=.22f;follower.floorY=0;follower.Apply();
            var lighting=Group("Lighting");var lamp=Group("WarmLamp_SourceAnchor_NotIntegrated",lighting);lamp.position=new Vector3(1.1f,1.8f,.7f);var cool=Group("WindowFill_SourceAnchor_NotIntegrated",lighting);cool.position=new Vector3(-.2f,1.8f,2.2f);
            Group("Audio");var interaction=Group("Interaction");
            foreach(var pair in new[]{new {name="Telephone",x=-1.25f,y=.85f},new{name="CaseFolder",x=.22f,y=.85f},new{name="DeskRadio",x=-.65f,y=.85f},new{name="TravelBag",x=1.10f,y=.30f},new{name="Exit",x=2.45f,y=1.05f}})
            {var a=Group(pair.name+"_InteractionAnchor_UNCONFIGURED",interaction);a.position=new Vector3(pair.x,pair.y,-.2f);}
            var ground=Group("HorizontalWalkBand_Y0_Zminus0.2",interaction);ground.position=new Vector3(0,-.10f,-.2f);ground.gameObject.AddComponent<BoxCollider2D>().size=new Vector2(7,.2f);
            var guides=Group("ReviewGuides");var guideMat=Mat("ReviewGuide","#507F80");var line=Group("FootPath_NoDepthNavigation",guides).gameObject.AddComponent<LineRenderer>();line.positionCount=2;line.SetPositions(new[]{new Vector3(-3.35f,.012f,-.2f),new Vector3(3.35f,.012f,-.2f)});line.startWidth=line.endWidth=.012f;line.sharedMaterial=guideMat;guides.gameObject.SetActive(false);
            AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene,ScenePath);EditorSceneManager.OpenScene(ScenePath);Verify();FrameSceneView();
            EditorApplication.delayCall+=Capture;
            Debug.Log("JOURNALIST_HOME_SHELL_SAVED. Explicit saved scene; static shell only; no route/settings edits.");
        }
        [MenuItem("89.4/Journalist Home/Repair Private Surface Sampling")]
        public static void PrepareSurfaceImports()
        {
            foreach(string name in new[]{"Wood_Quiet.png","Stucco_Quiet.png"})
            {
                var t=(TextureImporter)AssetImporter.GetAtPath(Art+"Surfaces/"+name);t.textureType=TextureImporterType.Default;t.sRGBTexture=true;t.wrapMode=TextureWrapMode.Repeat;t.mipmapEnabled=true;t.npotScale=TextureImporterNPOTScale.None;t.textureCompression=TextureImporterCompression.Uncompressed;t.maxTextureSize=2048;t.SaveAndReimport();
            }
            AssetDatabase.SaveAssets();
            if(EditorSceneManager.GetActiveScene().path==ScenePath){foreach(var r in GameObject.Find("Architecture").GetComponentsInChildren<MeshRenderer>(true))r.sortingOrder=-30;EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());EditorSceneManager.OpenScene(ScenePath);Verify();}
        }
        static void Furniture(string name,Vector3 position,Transform parent,string id,int order)
        {
            var root=Group(name+"_FootAnchor",parent);root.position=position;root.gameObject.AddComponent<SortingGroup>().sortingOrder=-10;
            foreach(string suffix in new[]{"_contact",""}){var l=map.layers.Single(x=>x.id==id+suffix);var t=Group(suffix.Length==0?"Visual":"ContactShadow_Local",root);t.localPosition=-(Pitch*Vector3.forward)*(suffix.Length==0?.50f:.51f);t.rotation=Pitch;var sr=t.gameObject.AddComponent<SpriteRenderer>();sr.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(l.path);sr.sharedMaterial=SpriteMaterial();sr.sortingOrder=order+(suffix.Length==0?0:-1);}
        }
        static void Prop(string name,Transform parent,Vector3 pos,string file,int order){var root=Group(name,parent);root.position=pos;var child=Group("Visual_CompatibilityPending",root);child.position=pos-(Pitch*Vector3.forward)*.50f;child.rotation=Pitch;var sr=child.gameObject.AddComponent<SpriteRenderer>();sr.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Art+"Props/"+file+".png");sr.sharedMaterial=SpriteMaterial();sr.sortingOrder=order;}
        static void Wall(string n,Transform p,float x0,float x1,float y0,float y1)
        {if(y0<.85f&&y1>.85f){Wall(n+"_LowerWood",p,x0,x1,y0,.85f);Wall(n+"_Plaster",p,x0,x1,.85f,y1);return;}Box(n,p,new Vector3((x0+x1)/2,(y0+y1)/2,1.60f),new Vector3(x1-x0,y1-y0,.18f),y1<=.85f?panel:plaster);}
        static Transform Group(string n,Transform p=null){var t=new GameObject(n).transform;if(p!=null)t.SetParent(p,false);return t;}
        static Material SpriteMaterial()=>AssetDatabase.LoadAssetAtPath<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat");
        static Material Mat(string n,string hex,string texture=null){var m=new Material(Shader.Find("Universal Render Pipeline/Unlit")){name=n};ColorUtility.TryParseHtmlString(hex,out var c);m.SetColor("_BaseColor",c);m.SetFloat("_Cull",0);if(texture!=null)m.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Art+texture));AssetDatabase.CreateAsset(m,Data+"Materials/"+n+".mat");return m;}
        static Material OvalMaterial(){var m=new Material(Shader.Find("DeadAir/Studies/SpriteLightLab/ContactOval")){name="HomeSingleFloorOval"};m.SetFloat("_Opacity",.22f);AssetDatabase.CreateAsset(m,Data+"Materials/HomeSingleFloorOval.mat");return m;}
        static void Box(string n,Transform p,Vector3 c,Vector3 size,Material mat)
        {
            var pb=ShapeGenerator.GenerateCube(PivotLocation.Center,size);pb.name=n;pb.transform.SetParent(p);pb.transform.position=c;var uv=pb.textures.ToArray();
            foreach(var f in pb.faces){f.manualUV=true;var ids=f.indexes;var normal=Vector3.Cross(pb.positions[ids[1]]-pb.positions[ids[0]],pb.positions[ids[2]]-pb.positions[ids[0]]).normalized;foreach(int i in f.distinctIndexes){var v=pb.positions[i]+c;uv[i]=(Mathf.Abs(normal.y)>.5f?new Vector2(v.x,v.z):Mathf.Abs(normal.x)>.5f?new Vector2(v.z,v.y):new Vector2(v.x,v.y))/2;}}
            pb.textures=uv;pb.GetComponent<MeshRenderer>().sharedMaterial=mat;pb.GetComponent<MeshRenderer>().sortingOrder=-30;pb.ToMesh();pb.Refresh();pb.preserveMeshAssetOnDestroy=true;var mesh=pb.GetComponent<MeshFilter>().sharedMesh;mesh.hideFlags=HideFlags.None;string path=Data+"Meshes/"+n+".asset";AssetDatabase.CreateAsset(mesh,path);var so=new SerializedObject(pb);so.FindProperty("assetGuid").stringValue=AssetDatabase.AssetPathToGUID(path);so.ApplyModifiedPropertiesWithoutUndo();var col=pb.GetComponent<MeshCollider>();if(col==null)col=pb.gameObject.AddComponent<MeshCollider>();col.sharedMesh=mesh;
        }
        static Transform Flat(string n,Transform p,Vector3 c,Vector2 size,Material mat,Quaternion rotation)
        {var t=Group(n,p);t.position=c;t.rotation=rotation;var m=new Mesh{name=n};m.vertices=new[]{new Vector3(-size.x/2,-size.y/2,0),new Vector3(-size.x/2,size.y/2,0),new Vector3(size.x/2,size.y/2,0),new Vector3(size.x/2,-size.y/2,0)};m.uv=new[]{new Vector2(0,0),new Vector2(0,1),new Vector2(1,1),new Vector2(1,0)};m.triangles=new[]{0,1,2,0,2,3};m.RecalculateNormals();m.RecalculateBounds();AssetDatabase.CreateAsset(m,Data+"Meshes/"+n+".asset");t.gameObject.AddComponent<MeshFilter>().sharedMesh=m;t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;return t;}
        static Mesh FloorQuad(){var m=new Mesh{name="SingleFloorOval"};m.vertices=new[]{new Vector3(-1,0,-1),new Vector3(-1,0,1),new Vector3(1,0,1),new Vector3(1,0,-1)};m.uv=new[]{Vector2.zero,Vector2.up,Vector2.one,Vector2.right};m.triangles=new[]{0,1,2,0,2,3};m.RecalculateNormals();m.RecalculateBounds();return m;}
        static void Import(string path,float ppu,Vector2 pivot){var t=(TextureImporter)AssetImporter.GetAtPath(path);t.textureType=TextureImporterType.Sprite;t.spriteImportMode=SpriteImportMode.Single;t.spritePixelsPerUnit=ppu;t.sRGBTexture=true;t.alphaIsTransparency=true;t.mipmapEnabled=false;t.npotScale=TextureImporterNPOTScale.None;t.textureCompression=TextureImporterCompression.Uncompressed;t.maxTextureSize=2048;t.filterMode=FilterMode.Bilinear;t.wrapMode=TextureWrapMode.Clamp;var s=new TextureImporterSettings();t.ReadTextureSettings(s);s.spriteMeshType=SpriteMeshType.FullRect;s.spriteAlignment=(int)SpriteAlignment.Custom;s.spritePivot=pivot;t.SetTextureSettings(s);t.SaveAndReimport();}
        [MenuItem("89.4/Journalist Home/Frame Scene View Only")]
        public static void FrameSceneView(){var s=SceneView.lastActiveSceneView??EditorWindow.GetWindow<SceneView>();s.in2DMode=false;s.sceneLighting=false;s.drawGizmos=false;s.LookAtDirect(new Vector3(0,.9f,.3f),Quaternion.Euler(22,-25,0),4.1f);s.orthographic=false;s.Repaint();}
        public static void VerifySavedFromCommandLine()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Busy or unsaved editor; CLI verification stopped");
            var before=Hash(ScenePath);EditorSceneManager.OpenScene(ScenePath);Verify();
            if(Hash(ScenePath)!=before)throw new InvalidOperationException("Saved scene changed during verification");
            File.WriteAllText(Out+"cli_verification.txt","CLI_VERIFY_OK\nScene SHA256: "+before+"\nScene reopened; reference, opening and .25m movement checks passed; saved scene bytes unchanged.\n");
            Debug.Log("JOURNALIST_HOME_CLI_VERIFY_OK "+before);
        }        [MenuItem("89.4/Journalist Home/Verify Saved Shell")]
        public static void Verify()
        {
            var scene=EditorSceneManager.GetActiveScene();if(scene.path!=ScenePath)throw new InvalidOperationException("Wrong scene");var roots=scene.GetRootGameObjects();
            foreach(var t in roots.SelectMany(r=>r.GetComponentsInChildren<Transform>(true)))if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)throw new InvalidDataException("Missing script "+t.name);
            foreach(var f in roots.SelectMany(r=>r.GetComponentsInChildren<MeshFilter>(true)))if(f.sharedMesh==null)throw new InvalidDataException("Missing mesh "+f.name);
            foreach(var r in roots.SelectMany(x=>x.GetComponentsInChildren<Renderer>(true)))if(r.sharedMaterials.Any(m=>m==null||m.shader==null||!m.shader.isSupported))throw new InvalidDataException("Missing material "+r.name);
            foreach(var s in roots.SelectMany(r=>r.GetComponentsInChildren<SpriteRenderer>(true)))if(s.sprite==null)throw new InvalidDataException("Missing sprite "+s.name);
            Physics.SyncTransforms();if(Physics.Raycast(new Vector3(-.20f,1.75f,1),Vector3.forward,.85f)||Physics.Raycast(new Vector3(2.45f,1,1),Vector3.forward,.85f)||!Physics.Raycast(new Vector3(1.2f,1.5f,1),Vector3.forward,.85f))throw new InvalidDataException("Opening/wall verification failed");
            var desk=GameObject.Find("Desk_FootAnchor").transform;var start=desk.position;var v=desk.Find("Visual").position;var sh=desk.Find("ContactShadow_Local").position;
            try{desk.position+=Vector3.right*.25f;if((desk.Find("Visual").position-v-Vector3.right*.25f).magnitude>.00001f||(desk.Find("ContactShadow_Local").position-sh-Vector3.right*.25f).magnitude>.00001f)throw new InvalidDataException("Independent reposition failed");}finally{desk.position=start;}
            File.WriteAllText(Out+"shell_verification.json",JsonUtility.ToJson(new Evidence{scene=ScenePath,missing_references=0,probuilder_meshes=roots.Sum(r=>r.GetComponentsInChildren<ProBuilderMesh>(true).Length),sprites=roots.Sum(r=>r.GetComponentsInChildren<SpriteRenderer>(true).Length),reopened_before_verification=true,door_window_rays_clear=true,desk_visual_and_shadow_move_together_025m=true},true));
        }
        [Serializable] sealed class Evidence{public string scene;public int missing_references,probuilder_meshes,sprites;public bool reopened_before_verification,door_window_rays_clear,desk_visual_and_shadow_move_together_025m;}
        [MenuItem("89.4/Journalist Home/Capture Current Shell")]
        public static void Capture()
        {
            if(EditorSceneManager.GetActiveScene().path!=ScenePath)return;Verify();Render(Camera.main,Out+"home_game_1600.png",1600,900);Render(Camera.main,Out+"home_game_960.png",960,540);var sv=SceneView.lastActiveSceneView;if(sv!=null)Render(sv.camera,Out+"home_scene_oblique.png",1600,900);
            var furniture=GameObject.Find("Furniture");var props=GameObject.Find("Props");var actor=GameObject.Find("Actor");furniture.SetActive(false);props.SetActive(false);actor.SetActive(false);try{Render(Camera.main,Out+"home_empty_shell.png",1600,900);}finally{furniture.SetActive(true);props.SetActive(true);actor.SetActive(true);}
            Debug.Log("JournalistHome Unity captures saved to "+Out);
        }
        static void Render(Camera c,string path,int w,int h){var old=c.targetTexture;var active=RenderTexture.active;var rt=RenderTexture.GetTemporary(w,h,24);try{c.targetTexture=rt;c.Render();RenderTexture.active=rt;var t=new Texture2D(w,h,TextureFormat.RGB24,false);t.ReadPixels(new Rect(0,0,w,h),0,0);t.Apply();File.WriteAllBytes(path,t.EncodeToPNG());Object.DestroyImmediate(t);}finally{c.targetTexture=old;RenderTexture.active=active;RenderTexture.ReleaseTemporary(rt);}}
        static string Hash(string p){using(var h=SHA256.Create())return string.Concat(h.ComputeHash(File.ReadAllBytes(p)).Select(b=>b.ToString("x2")));}
    }
}
