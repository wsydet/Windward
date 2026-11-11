using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.SceneFlow;
using Game.WindwardPlayer;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.WindwardFlow.Editor
{
    /// <summary>原三主题批量候选制作。源、旧候选和已通过回执只读；不启动Play或自动采用正式路线。</summary>
    [InitializeOnLoad]
    public static class WindwardAllThemeBatchBuilder
    {
        public const string Root=WindwardAuthoringAssets.Root+"/AllThemes20261030";
        public const string Evidence="docs/implementation/evidence/stage2-all-theme-migration-20261030";
        private const string Key="Windward.AllTheme.Batch",Summit=Root+"/Summit";
        private static JObject Plan()=>JObject.Parse(File.ReadAllText(Evidence+"/summit-conversion-plan.json"));
        private static void Write(string name,object value)=>File.WriteAllText(Evidence+"/"+name,Newtonsoft.Json.JsonConvert.SerializeObject(value,Newtonsoft.Json.Formatting.Indented));
        private static IEnumerable<T> Components<T>(Scene scene) where T:Component=>WindwardLevelAuthoringAdapter.Components<T>(scene);
        private static void Text(UnityEngine.Object target,string field,string value){using var so=new SerializedObject(target);so.FindProperty(field).stringValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
        private static void Ref(UnityEngine.Object target,string field,UnityEngine.Object value){using var so=new SerializedObject(target);so.FindProperty(field).objectReferenceValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
        private static void RequireIdle()
        {
            if(Application.dataPath!="C:/Users/wuyu/My/Windward/Assets"||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating||EditorUtility.scriptCompilationFailed)
                throw new InvalidOperationException("需要目标Windward已编译的编辑模式。");
            for(int i=0;i<SceneManager.sceneCount;i++)if(SceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("保留未保存场景；停止批量制作。");
        }
        static WindwardAllThemeBatchBuilder()=>EditorApplication.update+=Tick;
        public static string BeginSummit()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardAllThemeBatchBuilder.BeginSummit");

            RequireIdle();if(AssetDatabase.IsValidFolder(Root)||!string.IsNullOrEmpty(SessionState.GetString(Key,"")))throw new InvalidOperationException("保留已有候选或未完成请求。");
            var plan=Plan();if(plan["rooms"].Count()!=10||plan["roots"].Count()!=164)throw new InvalidOperationException("山顶源归属清单不完整。");
            if(!File.Exists(".utmp/stage2-all-theme-batch-20261030/before.json"))throw new InvalidOperationException("缺少工作区保护基线。");
            Write("batch-request.json",new{scope="Ten summit independent content scenes first; then three-theme normalization; no runtime tests",source=(string)plan["source"],target=Root});
            SessionState.SetInt(Key+".Index",0);SessionState.SetString(Key,"summit-rooms");return Evidence+"/batch-request.json";
        }
        private static void Tick()
        {
            string stage=SessionState.GetString(Key,"");if(stage!="summit-rooms"&&stage!="summit-host")return;
            if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            try
            {
                RequireIdle();
                if(stage=="summit-rooms")
                {
                    int index=SessionState.GetInt(Key+".Index",0);if(index==0)WindwardAuthoringAssets.EnsureFolder(Summit);
                    CreateSummitRoom(index);SessionState.SetInt(Key+".Index",index+1);Write("batch-progress.json",new{stage,completed=index+1,total=10});
                    if(index==9)SessionState.SetString(Key,"summit-host");
                }
                else{CreateSummitHost();SessionState.SetString(Key,"summit-converted");Write("summit-conversion-complete.json",new{rooms=10,sourceRoots=164,sharedHostRoots=8,contentRoots=156,maps=100,scope="Independent content conversion; interfaces/defaults/graph edges/preflight and runtime still pending"});}
            }
            catch(Exception error){SessionState.SetString(Key,"failed");Write("batch-failure-"+DateTime.UtcNow.Ticks+".json",new{stage,index=SessionState.GetInt(Key+".Index",0),error=error.ToString()});}
        }
        private static void CreateSummitRoom(int index)
        {
            var plan=Plan();var row=plan["rooms"][index];string name=(string)row["name"],id=(string)row["roomId"],sourcePath=(string)plan["source"],path=Summit+"/"+name+"_Content.unity";
            if(File.Exists(path))throw new InvalidOperationException("保留已有内容："+path);
            var names=row["roots"].Values<string>().ToHashSet();var active=SceneManager.GetActiveScene();var source=EditorSceneManager.OpenScene(sourcePath,OpenSceneMode.Additive);
            try
            {
                foreach(string root in names)if(source.GetRootGameObjects().Count(g=>g.name==root)!=1)throw new InvalidOperationException("源根缺失或重复："+root);
                var original=Components<WindwardRoomCameraTrigger>(source).Single(t=>t.Registration.CameraKey==(string)row["cameraKey"]);
                if(!AssetDatabase.CopyAsset(sourcePath,path))throw new IOException("内容复制失败。");var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
                try
                {
                    SceneManager.SetActiveScene(scene);foreach(var root in scene.GetRootGameObjects())if(!names.Contains(root.name))UnityEngine.Object.DestroyImmediate(root);
                    var holder=new GameObject("WindwardRoomContent");SceneManager.MoveGameObjectToScene(holder,scene);var content=holder.AddComponent<WindwardRoomContent>();content.roomId=id;
                    var camera=UnityEngine.Object.Instantiate(original.Registration.gameObject);camera.name=original.Registration.name;SceneManager.MoveGameObjectToScene(camera,scene);camera.transform.SetParent(holder.transform,true);
                    var trigger=UnityEngine.Object.Instantiate(original.gameObject);trigger.name=original.name;SceneManager.MoveGameObjectToScene(trigger,scene);trigger.transform.SetParent(holder.transform,true);
                    content.cameraTrigger=trigger.GetComponent<WindwardRoomCameraTrigger>();Ref(content.cameraTrigger,"_owner",null);Ref(content.cameraTrigger,"_registration",camera.GetComponent<Ember.Camera.EmberCameraRegistration>());
                    foreach(var exit in Components<WindwardExit>(scene))exit.enabled=false;
                    var room=ScriptableObject.CreateInstance<WindwardRoomDefinition>();room.name=name;Text(room,"_roomId",id);Text(room,"_contentScenePath",path);Text(room,"_contentSceneGuid",AssetDatabase.AssetPathToGUID(path));Ref(room,"_contentScene",AssetDatabase.LoadAssetAtPath<SceneAsset>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path)));
                    Text(room,"_sourceSceneGuid",AssetDatabase.AssetPathToGUID(sourcePath));Text(room,"_sourceCameraKey",original.Registration.CameraKey);Text(room,"_legacyLevelId","summit");Text(room,"_authoringTitle",(string)row["title"]);
                    Text(room,"_challengeEvidence","原地形、秘密墙、检查点及显式源根中的机关/危险区完整保留；挑战依据继续核对，未评级。源块："+(string)row["block"]);
                    Text(room,"_validationStatus","山顶批量独立内容已转换；接口/出生规范与连接集中验证待完成");
                    using(var so=new SerializedObject(room))
                    {
                        so.FindProperty("_portLayout").enumValueIndex=(int)WindwardRoomPortLayout.ScreenPerimeter;so.FindProperty("_portGridSize").vector2IntValue=Vector2Int.one;
                        var pos=original.Camera.transform.position;so.FindProperty("_connectionBoundary").rectValue=new Rect(pos.x-20,pos.y-11.5f,40,23);
                        var ports=so.FindProperty("_ports");ports.arraySize=12;int i=0;foreach(WindwardRoomSide side in Enum.GetValues(typeof(WindwardRoomSide)))for(int slot=0;slot<3;slot++)
                        {var p=ports.GetArrayElementAtIndex(i++);p.FindPropertyRelative("side").enumValueIndex=(int)side;p.FindPropertyRelative("slot").intValue=slot;p.FindPropertyRelative("enabled").boolValue=false;p.FindPropertyRelative("entrance").boolValue=p.FindPropertyRelative("exit").boolValue=true;p.FindPropertyRelative("triggerSize").vector2Value=side is WindwardRoomSide.Top or WindwardRoomSide.Bottom?new Vector2(3,1):new Vector2(1,3);}
                        var cps=Components<WindwardCheckpoint>(scene).Select(c=>c.CheckpointId).ToArray();var a=so.FindProperty("_checkpointIds");a.arraySize=cps.Length;for(i=0;i<cps.Length;i++)a.GetArrayElementAtIndex(i).stringValue=cps[i];
                        var deps=plan["dependencies"].Where(d=>(string)d["room"]==id).Select(d=>(string)d["requires"]).ToArray();a=so.FindProperty("_requiredRoomIds");a.arraySize=deps.Length;for(i=0;i<deps.Length;i++)a.GetArrayElementAtIndex(i).stringValue=deps[i];
                        so.ApplyModifiedPropertiesWithoutUndo();
                    }
                    room.Validate();AssetDatabase.CreateAsset(room,Summit+"/"+name+".asset");EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssetIfDirty(room);
                    Write("summit-conversion-"+index.ToString("D2")+".json",new{index,name,roomId=id,scene=path,guid=room.ContentSceneGuid,sourceRoots=names.OrderBy(n=>n).ToArray(),maps=Components<UnityEngine.Tilemaps.Tilemap>(scene).Count(),hazards=Components<Game.Entity.EntityContactTrap>(scene).Count(),carriers=Components<WindwardCarrierMotion>(scene).Count(),checkpointIds=room.CheckpointIds,dependencies=room.RequiredRoomIds});
                }
                finally{EditorSceneManager.CloseScene(scene,true);}
            }
            finally{EditorSceneManager.CloseScene(source,true);SceneManager.SetActiveScene(active);}
        }
        private static void CreateSummitHost()
        {
            var plan=Plan();string path=Summit+"/SummitHost.unity";if(File.Exists(path)||!AssetDatabase.CopyAsset((string)plan["source"],path))throw new IOException("宿主已存在或复制失败。");
            var active=SceneManager.GetActiveScene();var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            try
            {
                var shared=plan["shared"].Values<string>().ToHashSet();foreach(var root in scene.GetRootGameObjects())if(!shared.Contains(root.name))UnityEngine.Object.DestroyImmediate(root);
                var presentationRoot=scene.GetRootGameObjects().Single(r=>r.name=="WindwardOriginalPresentation");foreach(Transform child in presentationRoot.transform.Cast<Transform>().ToArray())if(child.GetComponent<SpriteRenderer>()==null&&child.GetComponent<AudioSource>()==null)UnityEngine.Object.DestroyImmediate(child.gameObject);
                var scope=Components<GameSceneScope>(scene).Single();var presentation=scope.GetComponent<WindwardRoomPresentation>();var life=Components<WindwardLife>(scene).Single();
                using(var so=new SerializedObject(presentation)){so.FindProperty("_rooms").arraySize=0;so.ApplyModifiedPropertiesWithoutUndo();}
                using(var so=new SerializedObject(life)){so.FindProperty("_carriers").arraySize=0;so.ApplyModifiedPropertiesWithoutUndo();}
                var chapter=scope.gameObject.AddComponent<WindwardRoomChapterParticipant>();Ref(chapter,"_presentation",presentation);Ref(chapter,"_life",life);
                using(var so=new SerializedObject(scope)){var list=so.FindProperty("_participants");var before=Enumerable.Range(0,list.arraySize).Select(i=>list.GetArrayElementAtIndex(i).objectReferenceValue).ToArray();list.arraySize=before.Length+1;for(int i=0;i<before.Length;i++)list.GetArrayElementAtIndex(i+1).objectReferenceValue=before[i];list.GetArrayElementAtIndex(0).objectReferenceValue=chapter;so.ApplyModifiedPropertiesWithoutUndo();}
                EditorSceneManager.SaveScene(scene);
            }
            finally{EditorSceneManager.CloseScene(scene,true);SceneManager.SetActiveScene(active);}
            var graph=ScriptableObject.CreateInstance<WindwardRoomGraph>();graph.name="Summit_Graph";graph.nodes=plan["rooms"].Select((r,i)=>new WindwardRoomNode{room=AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Summit+"/"+(string)r["name"]+".asset")),graphPosition=new Vector2(i*340,140-i*100)}).ToArray();graph.Validate();AssetDatabase.CreateAsset(graph,Summit+"/Summit_Graph.asset");AssetDatabase.SaveAssetIfDirty(graph);
        }
    }
}
