using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.WindwardFlow.Editor
{
    [InitializeOnLoad]
    public static class WindwardAllThemePreparation
    {
        private const string Root=WindwardAllThemeBatchBuilder.Root,Evidence=WindwardAllThemeBatchBuilder.Evidence,Key="Windward.AllTheme.Previews";
        private static void Write(string name,object value)=>File.WriteAllText(Evidence+"/"+name,Newtonsoft.Json.JsonConvert.SerializeObject(value,Newtonsoft.Json.Formatting.Indented));
        private static WindwardRoomGraph Graph(string chapter)=>AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root+"/"+chapter+"/"+chapter+"_Graph.asset"));
        private static WindwardRoomDefinition[] Rooms()=>new[]{"Prologue","Forest","Summit"}.SelectMany(c=>Graph(c).nodes.Select(n=>n.room)).ToArray();
        private static void Idle()
        {
            if(Application.dataPath!="C:/Users/wuyu/My/Windward/Assets"||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating||EditorUtility.scriptCompilationFailed)throw new InvalidOperationException("需要已编译的目标编辑模式。");
            for(int i=0;i<SceneManager.sceneCount;i++)if(SceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("保留未保存场景。");
        }
        public static string CloseForestSource()
        {
            Idle();if(!File.Exists(Evidence+"/normalization-complete.json")||File.Exists(Evidence+"/forest-source-closure.json"))throw new InvalidOperationException("需已完成批量规范化，且不重放已完成修订。");
            var graph=Graph("Forest");var mappings=new[]{
                ("forest/tilemap-234300258","wwr-forest-2df1548254742f3d"),("forest/tilemap-1047277201","wwr-forest-2df1548254742f3d"),
                ("forest/tilemap-262226469","wwr-forest-0af5b60b7abb823f"),("forest/tilemap-2138865872","wwr-forest-0af5b60b7abb823f"),
                ("forest/tilemap-1399253091","wwr-forest-ace469229fdc7fa9"),("forest/tilemap-1872666424","wwr-forest-ace469229fdc7fa9"),
                ("forest/tilemap-1410866134","wwr-forest-c91a320f94ea770a"),("forest/tilemap-1771214980","wwr-forest-c91a320f94ea770a"),
                ("forest/1837064306/danger-9159914072777334422","wwr-forest-76b24395fccdde01")};
            var active=SceneManager.GetActiveScene();var source=EditorSceneManager.OpenScene("Assets/Game/Levels/Windward/forest.unity",OpenSceneMode.Additive);var rows=new List<object>();
            try
            {
                foreach(var group in mappings.GroupBy(m=>m.Item2))
                {
                    var room=graph.Room(group.Key);var scene=EditorSceneManager.OpenScene(room.ContentScenePath,OpenSceneMode.Additive);
                    try
                    {
                        foreach(var mapping in group)
                        {
                            if(scene.GetRootGameObjects().Any(r=>r.name==mapping.Item1))throw new InvalidOperationException("保留已复制源根，拒绝重复："+mapping.Item1);
                            var root=source.GetRootGameObjects().Single(r=>r.name==mapping.Item1);var copy=UnityEngine.Object.Instantiate(root);copy.name=root.name;SceneManager.MoveGameObjectToScene(copy,scene);
                            rows.Add(new{root=root.name,roomId=room.RoomId,target=scene.path,reason=root.GetComponent<Game.Entity.EntityContactTrap>()!=null?"Original complete floor hazard X250..281.5/Y112.75..113.75 directly below BetweenWallDandelion terrain lower edge113.75; preserve original shape/enabled/id":"Original source map packet explicitly associates this decoration with the corresponding old block; complete layer retained"});
                        }
                        EditorSceneManager.SaveScene(scene);
                    }
                    finally{EditorSceneManager.CloseScene(scene,true);}
                }
                var end=graph.Room(WindwardForestCrownBuilder.E);var endScene=EditorSceneManager.OpenScene(end.ContentScenePath,OpenSceneMode.Additive);var host=EditorSceneManager.OpenScene(Root+"/Forest/ForestHost.unity",OpenSceneMode.Additive);
                try
                {
                    var edge=endScene.GetRootGameObjects().Single(r=>r.name=="forest/tilemap-418277291");
                    if(edge.GetComponentsInChildren<Component>(true).Any(c=>c is not (Transform or Grid or UnityEngine.Tilemaps.Tilemap or UnityEngine.Tilemaps.TilemapRenderer)))throw new InvalidOperationException("整章边缘图并非纯视觉，停止归属迁移。");
                    if(host.GetRootGameObjects().Any(r=>r.name==edge.name))throw new InvalidOperationException("共享边缘图已存在。");
                    SceneManager.MoveGameObjectToScene(edge,host);var presentation=WindwardLevelAuthoringAdapter.Components<WindwardRoomPresentation>(host).Single();
                    using(var so=new SerializedObject(presentation)){var array=so.FindProperty("_sharedContentVisuals");array.arraySize=1;array.GetArrayElementAtIndex(0).objectReferenceValue=edge;so.ApplyModifiedPropertiesWithoutUndo();}
                    var duplicate=host.GetRootGameObjects().Single(r=>r.name=="forest-exit");if(WindwardLevelAuthoringAdapter.Components<WindwardExit>(endScene).Count()!=1||duplicate.GetComponent<WindwardExit>().isActiveAndEnabled)throw new InvalidOperationException("章节出口状态不符，停止清理。");
                    UnityEngine.Object.DestroyImmediate(duplicate);EditorSceneManager.SaveScene(endScene);EditorSceneManager.SaveScene(host);
                    rows.Add(new{root=edge.name,from=end.ContentScenePath,target=host.path,reason="Chapter-wide original visual-only Edge map spans world(-29,-14.25)..(291,193.75), no room owner in source; moved as an unchanged whole to the unique host and declared shared visual"});
                    rows.Add(new{root="forest-exit",removed=host.path,retained=end.ContentScenePath,reason="Keep one original disabled chapter exit in End content; remove only the duplicate retained by copied host. Formal route remains unadopted."});
                }
                finally{EditorSceneManager.CloseScene(endScene,true);EditorSceneManager.CloseScene(host,true);}
            }
            finally{EditorSceneManager.CloseScene(source,true);SceneManager.SetActiveScene(active);}
            Write("forest-source-closure.json",new{rows,scope="New AllThemes candidate only; all old candidates/evidence unchanged; no runtime validation"});return Evidence+"/forest-source-closure.json";
        }
        static WindwardAllThemePreparation()=>EditorApplication.update+=Tick;
        public static string BeginPreviews()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardAllThemePreparation.BeginPreviews");

            Idle();if(!File.Exists(Evidence+"/forest-source-closure.json")||!string.IsNullOrEmpty(SessionState.GetString(Key,"")))throw new InvalidOperationException("需完成源归属修订且无重复预览请求。");
            SessionState.SetInt(Key+".Index",0);SessionState.SetString(Key,"running");return "32个新候选预览生成已提交；等比渲染共享背景与已声明的整章视觉层。";
        }
        public static string BeginCorrectedPreviews()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardAllThemePreparation.BeginCorrectedPreviews");

            Idle();if(!File.Exists(Evidence+"/forest-shared-edge-full-source.json")||SessionState.GetString(Key,"")!="done"||SessionState.GetInt(Key+".Revision",1)!=1)throw new InvalidOperationException("仅可在原32份预览完成、整章视觉原图补齐后生成R2；保留R1。");
            SessionState.SetInt(Key+".Revision",2);SessionState.SetInt(Key+".Index",0);SessionState.SetString(Key,"running");return "R2预览已提交；原R1图片与回执保留。";
        }
        private static void Tick()
        {
            if(SessionState.GetString(Key,"")!="running"||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            int index=SessionState.GetInt(Key+".Index",0);
            try
            {
                Idle();var rooms=Rooms();if(index==rooms.Length){BuildMatrix();SessionState.SetString(Key,"done");return;}
                var room=rooms[index];string chapter=room.LegacyLevelId;chapter=char.ToUpperInvariant(chapter[0])+chapter[1..];
                string path=WindwardRoomThumbnail.Capture(room,Graph(chapter));Undo.FlushUndoRecordObjects();AssetDatabase.SaveAssetIfDirty(room);
                string prefix=SessionState.GetInt(Key+".Revision",1)==1?"preview-":"preview-r2-";
                Write(prefix+index.ToString("D2")+".json",new{room.RoomId,path,aspect=room.ConnectionBoundary.width/room.ConnectionBoundary.height,scope="Static authoring preview, not runtime acceptance"});SessionState.SetInt(Key+".Index",index+1);Write("preview-progress.json",new{completed=index+1,total=rooms.Length,revision=SessionState.GetInt(Key+".Revision",1)});
            }
            catch(Exception error){SessionState.SetString(Key,"failed");Write("preview-failure-"+DateTime.UtcNow.Ticks+".json",new{index,error=error.ToString()});}
        }
        public static void BuildMatrix()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardAllThemePreparation.BuildMatrix");

            var connections=new List<object>();var checkpoints=new List<object>();var starts=new List<object>();var roomRows=new List<object>();
            foreach(string chapter in new[]{"Prologue","Forest","Summit"})
            {
                var graph=Graph(chapter);graph.Validate();
                foreach(var connection in graph.connections)
                {
                    var a=graph.Room(connection.fromRoom);var b=graph.Room(connection.toRoom);var ap=a.Port(connection.fromPort);var bp=b.Port(connection.toPort);
                    connections.Add(new{chapter,connection.fromRoom,connection.fromPort,connection.toRoom,connection.toPort,connection.bidirectional,anchor=new[]{a.Anchor(ap).x,a.Anchor(ap).y},startA=new[]{ap.spawn.x,ap.spawn.y},startB=new[]{bp.spawn.x,bp.spawn.y},apertureSlots=ap.CoveredSlotCount,status="Pending centralized actual input/camera/neighbor verification"});
                }
                foreach(var node in graph.nodes)
                {
                    var room=node.room;roomRows.Add(new{chapter,room.RoomId,room.ContentScenePath,room.ContentSceneGuid,size=new[]{room.PortGridSize.x,room.PortGridSize.y},slots=room.Ports.Length,defaultSpawn=new[]{room.DefaultSpawn.x,room.DefaultSpawn.y},dependencies=room.RequiredRoomIds});
                    starts.Add(new{chapter,room.RoomId,kind="default",key="",position=new[]{room.DefaultSpawn.x,room.DefaultSpawn.y}});
                    foreach(var port in room.ActiveEndpoints.Where(p=>p.entrance))starts.Add(new{chapter,room.RoomId,kind="entrance",key=port.Key,position=new[]{port.spawn.x,port.spawn.y}});
                    foreach(string checkpoint in room.CheckpointIds)checkpoints.Add(new{chapter,room.RoomId,checkpoint,status="Pending current-candidate real hazard/recovery/save-continue verification; previous receipts retained by source"});
                }
            }
            string matrix=SessionState.GetInt(Key+".Revision",1)==1?"centralized-connection-matrix.json":"centralized-connection-matrix-r2.json";
            Write(matrix,new{rooms=roomRows,connections,starts,checkpoints,trialPresets=192,worldConditions=new[]{"Locked","Ready","Spent"},scope="Prepared matrix only, no centralized Play or Windows build yet",pendingEdges=new[]{"Forest Platformless↔Wind explicit source passage still requires geometry review","Prologue→Forest and Forest→Summit chapter transitions remain unadopted; original formal route unchanged"},retainedOpenItems=new[]{"Wide Wind↔End upper-band input/measurement semantics","Wind complete main-route stability","Current-candidate stop/cancel/build/Player and final font-memory restoration","Difficulty scale/rating and mechanism X remain later scope"}});
        }
    }
}
