using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Player;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.WindwardFlow.Editor
{
    /// <summary>新候选中统一外围尺寸与显式出生数据。逐项记录几何调整，不修改旧候选或正式路线。</summary>
    [InitializeOnLoad]
    public static class WindwardAllThemeNormalizer
    {
        private const string Key="Windward.AllTheme.Normalize",Root=WindwardAllThemeBatchBuilder.Root,Evidence=WindwardAllThemeBatchBuilder.Evidence;
        private static JArray Items()=> (JArray)JObject.Parse(File.ReadAllText(Evidence+"/normalization-input.json"))["rooms"];
        private static string Chapter(JToken item)=>char.ToUpperInvariant(((string)item["chapter"])[0])+((string)item["chapter"])[1..];
        private static string Folder(string chapter)=>Root+"/"+chapter;
        private static string GraphPath(string chapter)=>Folder(chapter)+"/"+chapter+"_Graph.asset";
        private static WindwardRoomGraph Graph(string chapter)=>AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(GraphPath(chapter)));
        private static void Write(string name,object value)=>File.WriteAllText(Evidence+"/"+name,Newtonsoft.Json.JsonConvert.SerializeObject(value,Newtonsoft.Json.Formatting.Indented));
        private static void Text(UnityEngine.Object target,string field,string value){using var so=new SerializedObject(target);so.FindProperty(field).stringValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
        private static void Ref(UnityEngine.Object target,string field,UnityEngine.Object value){using var so=new SerializedObject(target);so.FindProperty(field).objectReferenceValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
        private static void Idle()
        {
            if(Application.dataPath!="C:/Users/wuyu/My/Windward/Assets"||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating||EditorUtility.scriptCompilationFailed)throw new InvalidOperationException("需要目标Windward已编译的编辑模式。");
            for(int i=0;i<SceneManager.sceneCount;i++)if(SceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("保留未保存场景，停止规范化。");
        }
        static WindwardAllThemeNormalizer()=>EditorApplication.update+=Tick;
        public static string Begin()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardAllThemeNormalizer.Begin");

            Idle();if(SessionState.GetString("Windward.AllTheme.Batch","")!="summit-converted"||!string.IsNullOrEmpty(SessionState.GetString(Key,"")))throw new InvalidOperationException("需完成山顶转换且无既有规范化请求。");
            if(AssetDatabase.IsValidFolder(Folder("Prologue"))||AssetDatabase.IsValidFolder(Folder("Forest")))throw new InvalidOperationException("保留已有副本。");
            Write("normalization-request.json",new{rooms=32,scope="New copies of existing22 content/definitions, preserve physical content, normalize screen perimeter/defaults and explicit summit seams; no Play"});SessionState.SetInt(Key+".Index",0);SessionState.SetString(Key,"copy");return Evidence+"/normalization-request.json";
        }
        private static void Tick()
        {
            string stage=SessionState.GetString(Key,"");if(stage is not ("copy" or "graphs" or "births" or "trials" or "finish"))return;
            if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            try
            {
                Idle();int index=SessionState.GetInt(Key+".Index",0);var items=Items();
                if(stage=="copy")
                {
                    if(index<22){Copy(items[index]);SessionState.SetInt(Key+".Index",++index);}
                    else{SessionState.SetString(Key,"graphs");SessionState.SetInt(Key+".Index",0);}
                }
                else if(stage=="graphs"){CopyGraphs();ConfigureSummit();SessionState.SetString(Key,"births");SessionState.SetInt(Key+".Index",0);}
                else if(stage=="births")
                {
                    if(index<items.Count){NormalizeBirth(items[index],index);SessionState.SetInt(Key+".Index",++index);}
                    else{SessionState.SetString(Key,"trials");SessionState.SetInt(Key+".Index",0);}
                }
                else if(stage=="trials")
                {
                    if(index<items.Count){Trials(items[index]);SessionState.SetInt(Key+".Index",++index);}
                    else SessionState.SetString(Key,"finish");
                }
                else{Finish();SessionState.SetString(Key,"done");}
                Write("normalization-progress.json",new{stage,index,total=items.Count});
            }
            catch(Exception error){SessionState.SetString(Key+".FailedStage",stage);SessionState.SetString(Key,"failed");Write("normalization-failure-"+DateTime.UtcNow.Ticks+".json",new{stage,index=SessionState.GetInt(Key+".Index",0),error=error.ToString()});}
        }
        private static WindwardRoomDefinition Room(JToken item)=>AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Folder(Chapter(item))+"/"+(string)item["name"]+".asset"));
        private static void Copy(JToken item)
        {
            string chapter=Chapter(item),folder=Folder(chapter),name=(string)item["name"],scene=folder+"/"+name+"_Content.unity";
            WindwardAuthoringAssets.EnsureFolder(folder);if(File.Exists(scene)||File.Exists(folder+"/"+name+".asset"))throw new IOException("目标已存在，保留副本。");
            if(!AssetDatabase.CopyAsset((string)item["content"],scene))throw new IOException("内容复制失败。");
            var source=AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve((string)item["description"]));var room=UnityEngine.Object.Instantiate(source);room.name=name;
            Text(room,"_contentScenePath",scene);Text(room,"_contentSceneGuid",AssetDatabase.AssetPathToGUID(scene));Ref(room,"_contentScene",AssetDatabase.LoadAssetAtPath<SceneAsset>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(scene)));
            if(!room.UsesScreenPerimeter)
            {
                if(room.AuthoringSize!=Vector2Int.one)throw new InvalidOperationException("旧长版型需显式逐单元迁移。");
                using var so=new SerializedObject(room);so.FindProperty("_portLayout").enumValueIndex=(int)WindwardRoomPortLayout.ScreenPerimeter;so.FindProperty("_portGridSize").vector2IntValue=Vector2Int.one;
                var spans=so.FindProperty("_edgeSpans");for(int i=0;i<spans.arraySize;i++)spans.GetArrayElementAtIndex(i).FindPropertyRelative("unit").intValue=0;so.ApplyModifiedPropertiesWithoutUndo();
                foreach(var p in source.ActiveEndpoints)if(Vector2.Distance(source.Anchor(p),room.Anchor(room.Port(p.Key)))>.001f)throw new InvalidOperationException("1×1迁移改变真实锚点。");
            }
            Text(room,"_validationStatus","全主题新副本：源内容保持，尺寸接口/出生规范制作中；集中运行待验证");room.Validate();AssetDatabase.CreateAsset(room,folder+"/"+name+".asset");AssetDatabase.SaveAssetIfDirty(room);
            Write("copy-"+chapter+"-"+name+".json",new{room.RoomId,source=(string)item["description"],oldScene=source.ContentScenePath,oldGuid=source.ContentSceneGuid,newScene=scene,newGuid=room.ContentSceneGuid,physicalContentUnchanged=true,screenSize=new[]{room.PortGridSize.x,room.PortGridSize.y},slots=room.Ports.Length});
        }
        private static void CopyGraphs()
        {
            foreach(string chapter in new[]{"Prologue","Forest"})
            {
                string sourceGraph=chapter=="Prologue"?WindwardRoomCoverageBuilder.Root+"/Prologue_Graph.asset":WindwardForestOpeningBuilder.GraphPath;
                string sourceHost=chapter=="Prologue"?WindwardRoomCoverageBuilder.Root+"/PrologueChapterHost.unity":WindwardForestOpeningBuilder.Root+"/ForestOpeningsHost.unity";
                if(!AssetDatabase.CopyAsset(sourceHost,Folder(chapter)+"/"+chapter+"Host.unity"))throw new IOException("宿主复制失败。");
                var graph=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(sourceGraph)));graph.name=chapter+"_Graph";
                var byId=Items().Where(i=>Chapter(i)==chapter).Select(Room).ToDictionary(r=>r.RoomId);
                foreach(var node in graph.nodes)node.room=byId[node.room.RoomId];graph.Validate();AssetDatabase.CreateAsset(graph,GraphPath(chapter));AssetDatabase.SaveAssetIfDirty(graph);
            }
        }
        private static void Boundary(WindwardRoomDefinition room,Rect rect)
        {using var so=new SerializedObject(room);so.FindProperty("_connectionBoundary").rectValue=rect;so.ApplyModifiedPropertiesWithoutUndo();}
        private static void Port(WindwardRoomDefinition room,WindwardRoomSide side,float axis,Vector2 spawn,Vector2 size)
        {
            bool horizontal=side is WindwardRoomSide.Top or WindwardRoomSide.Bottom;var b=room.ConnectionBoundary;
            float lo=horizontal?b.xMin:b.yMin,hi=horizontal?b.xMax:b.yMax;
            int slot=Mathf.Clamp(Mathf.FloorToInt((horizontal?axis-lo:hi-axis)/(hi-lo)*3),0,2);float t=(slot+.5f)/3;float length=Mathf.Min(6,hi-lo);
            float min=axis-(horizontal?t:1-t)*length,max=min+length;
            if(min<lo-.001f||max>hi+.001f)throw new InvalidOperationException("真实通道区段超出边界："+room.name+" "+side);
            using var so=new SerializedObject(room);var ports=so.FindProperty("_ports");int index=Array.FindIndex(room.Ports,p=>p.side==side&&p.slot==slot);var p=ports.GetArrayElementAtIndex(index);
            p.FindPropertyRelative("enabled").boolValue=p.FindPropertyRelative("entrance").boolValue=p.FindPropertyRelative("exit").boolValue=true;p.FindPropertyRelative("spawn").vector2Value=spawn;p.FindPropertyRelative("triggerSize").vector2Value=size;
            var spans=so.FindProperty("_edgeSpans");int at=spans.arraySize;spans.arraySize++;var span=spans.GetArrayElementAtIndex(at);span.FindPropertyRelative("side").enumValueIndex=(int)side;span.FindPropertyRelative("unit").intValue=0;span.FindPropertyRelative("min").floatValue=min;span.FindPropertyRelative("max").floatValue=max;so.ApplyModifiedPropertiesWithoutUndo();
        }
        private static void ConfigureSummit()
        {
            var graph=Graph("Summit");var rooms=graph.nodes.Select(n=>n.room).ToArray();var connections=new List<WindwardRoomConnection>();var rows=new List<object>();
            int[] from={0,1,2,3,4,5,6,7,8},to={1,2,3,4,5,6,7,8,9};float[] planes={20,60,100,140,180,220,260,70.5f,328};float[] axes={2.75f,5.75f,19.75f,30.75f,41.75f,48.75f,53.75f,293.5f,84.75f};
            for(int i=0;i<from.Length;i++)
            {
                bool vertical=i==7;var a=rooms[from[i]];var b=rooms[to[i]];var sa=vertical?WindwardRoomSide.Top:WindwardRoomSide.Right;var sb=vertical?WindwardRoomSide.Bottom:WindwardRoomSide.Left;
                Vector2 spawnA=vertical?new Vector2(293.5f,63.66f):new Vector2(planes[i]-2,axes[i]-.09f),spawnB=vertical?new Vector2(294,72.66f):new Vector2(planes[i]+2,axes[i]-.09f);
                Port(a,sa,axes[i],spawnA,vertical?new Vector2(3,4):new Vector2(1,3));Port(b,sb,axes[i],spawnB,vertical?new Vector2(3,4):new Vector2(1,3));
                var pa=a.ActiveEndpoints.Single(p=>p.side==sa);var pb=b.ActiveEndpoints.Single(p=>p.side==sb);
                if(Vector2.Distance(a.Anchor(pa),b.Anchor(pb))>.001f)throw new InvalidOperationException("山顶源接缝不对齐。");
                connections.Add(new WindwardRoomConnection{fromRoom=a.RoomId,fromPort=pa.Key,toRoom=b.RoomId,toPort=pb.Key,bidirectional=true});
                rows.Add(new{from=a.RoomId,to=b.RoomId,fromPort=pa.Key,toPort=pb.Key,anchor=new[]{a.Anchor(pa).x,a.Anchor(pa).y},spawnA=new[]{spawnA.x,spawnA.y},spawnB=new[]{spawnB.x,spawnB.y},source="Original terrain support seam survey; vertical overlap uses original one-way platforms, no new terrain",runtime="Pending"});
            }
            // Preserve original overlapping geometry and an original one-way support in the preceding camera segment.
            void Dependency(int owner,int required)
            {var room=rooms[owner];using var so=new SerializedObject(room);var deps=so.FindProperty("_requiredRoomIds");if(room.RequiredRoomIds.Contains(rooms[required].RoomId))return;int i=deps.arraySize;deps.arraySize++;deps.GetArrayElementAtIndex(i).stringValue=rooms[required].RoomId;so.ApplyModifiedPropertiesWithoutUndo();}
            Dependency(5,6);Dependency(7,8);Dependency(8,7);
            graph.connections=connections.ToArray();graph.Validate();EditorUtility.SetDirty(graph);AssetDatabase.SaveAssetIfDirty(graph);
            foreach(var room in rooms)
            {
                room.Validate();var active=SceneManager.GetActiveScene();var scene=EditorSceneManager.OpenScene(room.ContentScenePath,OpenSceneMode.Additive);
                try{var content=WindwardLevelAuthoringAdapter.Components<WindwardRoomContent>(scene).Single();var box=content.cameraTrigger.GetComponent<BoxCollider2D>();var rect=room.ConnectionBoundary;box.transform.position=rect.center;box.offset=Vector2.zero;box.size=rect.size;WindwardRoomAuthoring.SyncEndpoints(room);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssetIfDirty(room);}
                finally{EditorSceneManager.CloseScene(scene,true);SceneManager.SetActiveScene(active);}
            }
            WindwardRoomBoard.Arrange(graph);AssetDatabase.SaveAssetIfDirty(graph);Write("summit-interface-mapping.json",new{connections=rows,notes="Camera poses, original terrain and mechanisms unchanged. Detection rectangles normalized to explicit fixed connection frames. Physical passage and full routes require centralized runtime validation."});
        }
        private static Vector2 LegalNear(IEnumerable<Scene> scenes,Vector2 original,Vector2 footprint)
        {
            var array=scenes.ToArray();if(WindwardRoomPlacement.CheckPoint(array,original,footprint,Vector2.zero).Safe)return original;
            var candidates=new List<Vector2>();var set=array.ToHashSet();
            foreach(float dx in new[]{0,.25f,-.25f,.5f,-.5f,1,-1,1.5f,-1.5f,2,-2})
                foreach(var hit in Physics2D.RaycastAll(original+new Vector2(dx,.5f),Vector2.down,5.5f))
                {
                    if(hit.collider==null||hit.collider.isTrigger||!set.Contains(hit.collider.gameObject.scene))continue;
                    var point=new Vector2(original.x+dx,hit.point.y+footprint.y/2+.035f);
                    if(Vector2.Distance(point,original)>5||!WindwardRoomPlacement.CheckPoint(array,point,footprint,Vector2.zero).Safe)continue;candidates.Add(point);
                }
            if(candidates.Count==0)throw new InvalidOperationException("原位置附近没有合法落脚点，需显式几何审查："+original);
            return candidates.OrderBy(p=>Mathf.Abs(p.x-original.x)*4+Mathf.Abs(p.y-original.y)).First();
        }
        private static void NormalizeBirth(JToken item,int index)
        {
            string chapter=Chapter(item);var graph=Graph(chapter);var room=Room(item);var active=SceneManager.GetActiveScene();var opened=new List<Scene>();
            var ids=new HashSet<string>{room.RoomId};var queue=new Queue<string>(ids);while(queue.Count>0)foreach(string dep in graph.Room(queue.Dequeue()).RequiredRoomIds)if(ids.Add(dep))queue.Enqueue(dep);
            try
            {
                foreach(string id in ids)opened.Add(EditorSceneManager.OpenScene(graph.Room(id).ContentScenePath,OpenSceneMode.Additive));
                var own=opened.Single(s=>s.path==room.ContentScenePath);var changes=new List<object>();var footprint=room.AuthoringFootprint;
                foreach(var checkpoint in WindwardLevelAuthoringAdapter.Components<WindwardCheckpoint>(own))
                {
                    var old=checkpoint.RecoveryPosition;var next=LegalNear(opened,old,footprint);
                    if(next!=old){using var so=new SerializedObject(checkpoint);so.FindProperty("_recoveryPosition").vector2Value=next;so.ApplyModifiedPropertiesWithoutUndo();changes.Add(new{kind="checkpoint-recovery",id=checkpoint.CheckpointId,before=new[]{old.x,old.y},after=new[]{next.x,next.y},triggerUnchanged=true});}
                }
                foreach(var endpoint in room.ActiveEndpoints.Where(p=>p.entrance).ToArray())
                {
                    var old=endpoint.spawn;var next=LegalNear(opened,old,footprint);if(next==old)continue;
                    using var so=new SerializedObject(room);bool opening=endpoint.IsOpening;var list=so.FindProperty(opening?"_openings":"_ports");int i=opening?Array.FindIndex(room.Openings,o=>o.id==endpoint.Key):Array.FindIndex(room.Ports,p=>p.Key==endpoint.Key);list.GetArrayElementAtIndex(i).FindPropertyRelative("spawn").vector2Value=next;so.ApplyModifiedPropertiesWithoutUndo();changes.Add(new{kind="entrance-arrival",id=endpoint.Key,before=new[]{old.x,old.y},after=new[]{next.x,next.y}});
                }
                Vector2 planned;
                if(room.HasDefaultSpawn)planned=room.DefaultSpawn;
                else
                {
                    var checkpoint=WindwardLevelAuthoringAdapter.Components<WindwardCheckpoint>(own).FirstOrDefault();
                    planned=checkpoint!=null?checkpoint.RecoveryPosition:room.ActiveEndpoints.First(p=>p.entrance).spawn;
                }
                var result=LegalNear(opened,planned,footprint);using(var so=new SerializedObject(room)){so.FindProperty("_hasDefaultSpawn").boolValue=true;so.FindProperty("_defaultSpawn").vector2Value=result;so.FindProperty("_validationStatus").stringValue="独立内容/尺寸接口/默认与入口出生已制作；静态落脚检查通过，集中连接与恢复/构建待验；未评级";so.ApplyModifiedPropertiesWithoutUndo();}
                room.Validate();EditorSceneManager.SaveScene(own);AssetDatabase.SaveAssetIfDirty(room);
                Write("birth-"+index.ToString("D2")+".json",new{chapter,room.RoomId,room.ContentScenePath,defaultSpawn=new[]{result.x,result.y},defaultBasis="Preserve explicit default, otherwise original checkpoint recovery or existing entrance; bounded actual support survey, no runtime teleport",changes,scope="Static real collision/hazard/support checks only; no runtime acceptance",dependencies=room.RequiredRoomIds});
            }
            finally{foreach(var scene in opened.AsEnumerable().Reverse())EditorSceneManager.CloseScene(scene,true);SceneManager.SetActiveScene(active);}
        }
        private static void Trials(JToken item)
        {
            string chapter=Chapter(item);var room=Room(item);var graph=Graph(chapter);string folder=Folder(chapter)+"/Trials/"+(string)item["name"];WindwardAuthoringAssets.EnsureFolder(folder);
            var original=AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Levels/Windward/"+(string)item["chapter"]+"Level.asset"));
            foreach(bool adjacent in new[]{false,true})foreach(string state in new[]{"Locked","Ready","Spent"})
            {
                string prefix=folder+"/"+(adjacent?"Adjacent":"Single")+"_"+state;if(File.Exists(prefix+"_Level.asset"))throw new IOException("保留已有试玩预设。");
                var trial=ScriptableObject.CreateInstance<WindwardRoomTrial>();trial.graph=graph;trial.startRoom=room.RoomId;trial.startPort="";trial.includeNeighbors=adjacent;trial.waveUnlocked=state!="Locked";trial.waveUses=state=="Ready"?1:0;trial.initialHealth=original.PlayerConfig.Scheme.Life.Initial;
                trial.worldConditions="原已实现机关初态；默认/所选入口/检查点独立选择；无临时风、零初速、全新隔离存储。尚未通过集中运行验收。";AssetDatabase.CreateAsset(trial,prefix+"_Trial.asset");
                var config=UnityEngine.Object.Instantiate(original.PlayerConfig);Text(config,"_scene",chapter+"Host");config.Configure(config.Graph,room.DefaultSpawn);AssetDatabase.CreateAsset(config,prefix+"_Config.asset");
                var level=UnityEngine.Object.Instantiate(original);level.name=room.AuthoringTitle+" "+(adjacent?"邻接":"单关")+state;Text(level,"_levelId","windward-alltheme-"+room.RoomId+"-"+(adjacent?"adjacent":"single")+"-"+state.ToLowerInvariant());Text(level,"_entrySpawnId",room.RoomId+".default");Text(level,"_scenePath",Folder(chapter)+"/"+chapter+"Host.unity");Ref(level,"_playerConfig",config);Ref(level,"_roomTrial",trial);Ref(level,"_next",null);AssetDatabase.CreateAsset(level,prefix+"_Level.asset");
                AssetDatabase.SaveAssetIfDirty(trial);AssetDatabase.SaveAssetIfDirty(config);AssetDatabase.SaveAssetIfDirty(level);
            }
        }
        private static void Finish()
        {
            foreach(string chapter in new[]{"Prologue","Forest","Summit"})
            {var graph=Graph(chapter);graph.Validate();foreach(var node in graph.nodes)if(!node.room.HasDefaultSpawn||!node.room.UsesScreenPerimeter)throw new InvalidOperationException("仍有未统一小关。");}
            var paths=AssetDatabase.FindAssets("t:WindwardRoomTrial",new[]{Root}).Select(AssetDatabase.GUIDToAssetPath).ToArray();if(paths.Length!=192)throw new InvalidOperationException("32×6份预设不完整。");foreach(string path in paths){using var plan=AssetDatabase.LoadAssetAtPath<WindwardRoomTrial>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path)).Capture();plan.Graph.Validate();}
            var summaries=new[]{"Prologue","Forest","Summit"}.Select(chapter=>new{chapter,graph=GraphPath(chapter),rooms=Graph(chapter).nodes.Length,connections=Graph(chapter).connections.Length,defaultSpawns=Graph(chapter).nodes.Count(n=>n.room.HasDefaultSpawn),slots=Graph(chapter).nodes.Sum(n=>n.room.Ports.Length)}).ToArray();
            WindwardRoomSceneGuides.Invalidate();var window=EditorWindow.GetWindow<WindwardRoomGraphWindow>();window.SelectGraph(Graph("Summit"));
            Write("normalization-complete.json",new{chapters=summaries,trialPresets=paths.Length,scope="Authoring/static geometry prepared; centralized runtime connections/recovery/build NOT executed",unwired=new[]{"Forest Platformless↔Wind source edge remains pending explicit geometry review","Original chapter exits retained disabled; chapter transitions not silently adopted"}});
        }
    }
}
