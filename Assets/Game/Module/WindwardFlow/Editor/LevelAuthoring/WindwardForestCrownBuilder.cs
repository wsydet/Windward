using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.WindwardFlow.Editor
{
    /// <summary>New east canopy candidate; accepted sixteen-room assets remain read-only.</summary>
    [InitializeOnLoad]
    public static class WindwardForestCrownBuilder
    {
        public const string Root="Assets/Game/Development/Windward/LevelAuthoring/ForestCrown20261030";
        public const string Evidence="docs/implementation/evidence/stage2-forest-crown-20261030";
        public const string GraphPath=Root+"/ForestCrown_Graph.asset";
        public const string C="wwr-forest-ace469229fdc7fa9",W="wwr-forest-ed582e94a0975415",E="wwr-forest-fdaecf5e5fc11fc2";
        private const string Key="Windward.ForestCrown.Builder",Source=WindwardTravelUpperBuilder.Root;
        private static readonly string[] Names={"WindAboveMantis","EndOfForest"};
        private static readonly string[] Blocks={"forest/1490415776/","forest/1443000665/"};
        private static readonly string[][] Extras={
            new[]{"forest/105719513/wind-machine-7338410049439587099","forest/1286459600/dandelion-5119023265160500952","forest/1342380493/dandelion-5119023265160500952","forest/1368918420/directional-mushroom-7376168520802427316","forest/994004380/checkpoint-9025530827235013759","forest/82673512/danger-9159914072777334422","forest/511670469/danger-9159914072777334422","forest/560150249/danger-9159914072777334422","forest/624741312/danger-9159914072777334422","forest/1204602622/danger-9159914072777334422","forest/1673905961/danger-9159914072777334422","forest/1871275162/danger-9159914072777334422","forest/2120250592/danger-9159914072777334422"},
            new[]{"forest/1600178835/danger-9159914072777334422","forest-exit"}};
        private static IEnumerable<T> Components<T>(Scene scene) where T:Component=>WindwardLevelAuthoringAdapter.Components<T>(scene);
        private static void Text(UnityEngine.Object o,string field,string value){using var so=new SerializedObject(o);so.FindProperty(field).stringValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
        private static void Ref(UnityEngine.Object o,string field,UnityEngine.Object value){using var so=new SerializedObject(o);so.FindProperty(field).objectReferenceValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
        private static void Write(string file,object data)=>File.WriteAllText(Evidence+"/"+file,Newtonsoft.Json.JsonConvert.SerializeObject(data,Newtonsoft.Json.Formatting.Indented));
        private static void RequireIdle()
        {
            if(Application.dataPath.Replace('\\','/')!="C:/Users/wuyu/My/Windward/Assets"||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating||EditorUtility.scriptCompilationFailed)throw new InvalidOperationException("Compiled idle Windward required.");
            for(int i=0;i<SceneManager.sceneCount;i++)if(SceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Preserve unsaved scenes.");
        }
        static WindwardForestCrownBuilder()=>EditorApplication.update+=Tick;
        public static string Begin()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardForestCrownBuilder.Begin");

            RequireIdle();if(AssetDatabase.IsValidFolder(Root)||SessionState.GetInt(Key,-1)>=0)throw new InvalidOperationException("Keep existing candidate or in-flight request.");
            var sources=AssetDatabase.FindAssets("t:WindwardLevel",new[]{Source}).Select(AssetDatabase.GUIDToAssetPath).OrderBy(x=>x).ToArray();if(sources.Length!=192)throw new InvalidOperationException("Expected accepted 192 source presets.");
            Directory.CreateDirectory(Evidence);Write("builder-request.json",new{source=Source,target=Root,profiles=192,newProfiles=24,scope="Two independent east forest scenes and one Crossroad portal revision; fifteen accepted room/content references shared read-only."});
            SessionState.SetString(Key+".Sources",string.Join("\n",sources));SessionState.SetInt(Key+".Index",0);SessionState.SetInt(Key,0);return Evidence+"/builder-request.json";
        }
        private static WindwardRoomGraph Graph()=>AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(GraphPath));
        private static void Tick()
        {
            int stage=SessionState.GetInt(Key,-1);if(stage<0||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            try
            {
                RequireIdle();
                if(stage==0){AssetDatabase.CreateFolder(Path.GetDirectoryName(Root).Replace('\\','/'),Path.GetFileName(Root));CreateContent(0);SessionState.SetInt(Key,1);}
                else if(stage==1){CreateContent(1);SessionState.SetInt(Key,2);}
                else if(stage==2){CreateGraph();SessionState.SetInt(Key,3);}
                else if(stage==3){Sync(Graph().Room(C));Sync(Graph().Room(W));Sync(Graph().Room(E));SessionState.SetInt(Key,4);}
                else if(stage==4)
                {
                    var paths=SessionState.GetString(Key+".Sources","").Split('\n');int index=SessionState.GetInt(Key+".Index",0);
                    if(index<paths.Length)
                    {
                        AssetDatabase.StartAssetEditing();
                        try{int end=Math.Min(paths.Length,index+12);while(index<end){var source=AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(paths[index]));var trial=UnityEngine.Object.Instantiate(source.RoomTrial);trial.graph=Graph();Preset(Path.GetFileNameWithoutExtension(paths[index]).Replace("_Level",""),source,trial);SessionState.SetInt(Key+".Index",++index);}}
                        finally{AssetDatabase.StopAssetEditing();}
                        Write("builder-progress.json",new{stage,index,total=paths.Length});
                    }
                    else {SessionState.SetInt(Key+".Index",0);SessionState.SetInt(Key,5);}
                }
                else if(stage==5)
                {
                    int i=SessionState.GetInt(Key+".Index",0);
                    if(i<24){int pair=i/6,local=i%6;var ids=new[]{C,W,W,E};var ports=new[]{"Right/1","Left/1","Right/1","Left/1"};var labels=new[]{"Crossroad_RightSlot1","WindAboveMantis_Left","WindAboveMantis_Right","EndOfForest_Left"};var source=AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Source+"/TravelWithMantis_Right_Single_Ready_Level.asset"));var trial=ScriptableObject.CreateInstance<WindwardRoomTrial>();trial.graph=Graph();trial.startRoom=ids[pair];trial.startPort=ports[pair];trial.includeNeighbors=local>=3;trial.waveUnlocked=local%3!=0;trial.waveUses=local%3==1?1:0;trial.initialHealth=source.PlayerConfig.Scheme.Life.Initial;Preset(labels[pair]+(local>=3?"_Adjacent":"_Single")+new[]{"_Locked","_Ready","_Spent"}[local%3],source,trial);SessionState.SetInt(Key+".Index",i+1);}
                    else SessionState.SetInt(Key,6);
                }
                else{Finish();SessionState.SetInt(Key,-1);}
            }
            catch(Exception error){SessionState.SetInt(Key,-1);Write("builder-failure-"+DateTime.UtcNow.Ticks+".json",new{stage,error=error.ToString()});}
        }
        private static bool Belongs(string name,int i)=>name.StartsWith(Blocks[i],StringComparison.Ordinal)||Extras[i].Contains(name);
        private static void CreateContent(int i)
        {
            var active=SceneManager.GetActiveScene();var source=EditorSceneManager.OpenScene("Assets/Game/Levels/Windward/forest.unity",OpenSceneMode.Additive);
            try
            {
                foreach(string name in Extras[i])if(source.GetRootGameObjects().Count(g=>g.name==name)!=1)throw new InvalidOperationException("Source root not unique: "+name);
                var original=Components<WindwardRoomCameraTrigger>(source).Single(t=>t.SourceId.StartsWith(Blocks[i],StringComparison.Ordinal)&&t.isActiveAndEnabled);
                string path=Root+"/"+Names[i]+"_Content.unity";if(!AssetDatabase.CopyAsset(source.path,path))throw new IOException("Scene copy failed.");
                var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
                try
                {
                    SceneManager.SetActiveScene(scene);foreach(var go in scene.GetRootGameObjects())if(!Belongs(go.name,i))UnityEngine.Object.DestroyImmediate(go);
                    var content=new GameObject("WindwardRoomContent").AddComponent<WindwardRoomContent>();content.roomId=i==0?W:E;
                    var camera=UnityEngine.Object.Instantiate(original.Registration.gameObject);camera.name=original.Registration.name;SceneManager.MoveGameObjectToScene(camera,scene);camera.transform.SetParent(content.transform,true);
                    var trigger=UnityEngine.Object.Instantiate(original.gameObject);trigger.name=original.name;SceneManager.MoveGameObjectToScene(trigger,scene);trigger.transform.SetParent(content.transform,true);content.cameraTrigger=trigger.GetComponent<WindwardRoomCameraTrigger>();Ref(content.cameraTrigger,"_owner",null);Ref(content.cameraTrigger,"_registration",camera.GetComponent<Ember.Camera.EmberCameraRegistration>());
                    var cpMoves=new List<object>();foreach(var cp in Components<WindwardCheckpoint>(scene)){var before=cp.RecoveryPosition;using var so=new SerializedObject(cp);so.FindProperty("_recoveryPosition").vector2Value=new Vector2(before.x,177.66f);so.ApplyModifiedPropertiesWithoutUndo();cpMoves.Add(new{cp.CheckpointId,before=new[]{before.x,before.y},after=new[]{before.x,177.66f},triggerMoved=false});}
                    // Keep the original chapter exit as an explicit unadopted comparison, not a new summit route.
                    foreach(var exit in Components<WindwardExit>(scene))exit.enabled=false;
                    if(i==1)AddEndFill(source,scene);
                    var room=ScriptableObject.CreateInstance<WindwardRoomDefinition>();room.name=Names[i];Text(room,"_roomId",content.roomId);Text(room,"_contentScenePath",path);Text(room,"_contentSceneGuid",AssetDatabase.AssetPathToGUID(path));Ref(room,"_contentScene",AssetDatabase.LoadAssetAtPath<SceneAsset>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path)));Text(room,"_sourceSceneGuid",AssetDatabase.AssetPathToGUID(source.path));Text(room,"_sourceCameraKey",original.Registration.CameraKey);Text(room,"_legacyLevelId","forest");Text(room,"_authoringTitle",i==0?"螳螂上方的风 · Wind above Mantis":"森林尽头 · End of Forest");Text(room,"_challengeEvidence",i==0?"原螳螂承载/风响应、2蒲公英、上弹蘑菇、8原危险区及2检查点；原支持与秘密墙保持，连续路线待验，未评级。":"原地形/秘密墙/1危险区及检查点保持；原章节出口保留但本隔离候选未采用森林→山顶转换，连续路线待验，未评级。");Text(room,"_validationStatus","独立内容制作；预检/运行/连续路线待验，未评级");
                    using(var so=new SerializedObject(room))
                    {
                        so.FindProperty("_portLayout").enumValueIndex=(int)WindwardRoomPortLayout.ScreenPerimeter;so.FindProperty("_portGridSize").vector2IntValue=Vector2Int.one;so.FindProperty("_authoringSize").vector2IntValue=Vector2Int.one;so.FindProperty("_connectionBoundary").rectValue=i==0?new Rect(243,167.75f,40,23):new Rect(283,170.75f,44,26);
                        var ports=so.FindProperty("_ports");ports.arraySize=12;int index=0;foreach(WindwardRoomSide side in Enum.GetValues(typeof(WindwardRoomSide)))for(int slot=0;slot<3;slot++){var p=ports.GetArrayElementAtIndex(index++);p.FindPropertyRelative("side").enumValueIndex=(int)side;p.FindPropertyRelative("slot").intValue=slot;p.FindPropertyRelative("enabled").boolValue=false;p.FindPropertyRelative("entrance").boolValue=p.FindPropertyRelative("exit").boolValue=true;p.FindPropertyRelative("triggerSize").vector2Value=new Vector2(1,3);}
                        var cps=Components<WindwardCheckpoint>(scene).ToArray();var ids=so.FindProperty("_checkpointIds");ids.arraySize=cps.Length;for(int c=0;c<cps.Length;c++)ids.GetArrayElementAtIndex(c).stringValue=cps[c].CheckpointId;so.ApplyModifiedPropertiesWithoutUndo();
                    }
                    Span(room,WindwardRoomSide.Left,0,i==0?168.75f:174.75f,i==0?174.75f:180.75f);Enable(room,WindwardRoomSide.Left,1,new Vector2(i==0?249f:289f,i==0?171.66f:178.66f));if(i==0){Span(room,WindwardRoomSide.Right,0,174.75f,180.75f);Enable(room,WindwardRoomSide.Right,1,new Vector2(281,177.66f));}
                    Text(room,"_normalization",i==0?"原左通道x243/地面170.75→Left/1(243,171.75)，固定段[168.75,174.75]，出生(249,171.66)，由初版246.5内移以留原挥旗反冲余量；原右通道x283/地面176.75→Right/1(283,177.75)，固定段[174.75,180.75]，出生(281,177.66)，均1×3触发。两CP恢复Y178.5/177.75→177.66，CP触发及木支撑不动；镜头触发X243.75..282.25→243..283，镜头姿态不动。":"原左通道x283/地面176.75→Left/1(283,177.75)，固定段[174.75,180.75]，出生(289,178.66)，由初版(285.75,177.66)内移到原台阶以留反冲余量，1×3触发；CP恢复Y178→177.66，触发不动；镜头检测左边283.75→283，镜头姿态不动。内容框保留至x327以完整容纳原地形与章节出口，不按40米视口裁图；原forest-exit组件在隔离候选停用，保留源ID/目标，章节切换未采用。");
                    room.Validate();AssetDatabase.CreateAsset(room,Root+"/"+Names[i]+".asset");EditorSceneManager.SaveScene(scene);
                    Write("content-"+Names[i]+".json",new{room.RoomId,path,source=source.path,roots=scene.GetRootGameObjects().Where(g=>g.GetComponent<WindwardRoomContent>()==null).Select(g=>g.name).ToArray(),maps=Components<UnityEngine.Tilemaps.Tilemap>(scene).Count(),cpMoves,sourceCamera=original.SourceId,exitRetainedUnadopted=Components<WindwardExit>(scene).Select(x=>new{x.SourceLevelId,x.DestinationId,x.enabled}).ToArray()});
                }
                finally{EditorSceneManager.CloseScene(scene,true);}
            }
            finally{EditorSceneManager.CloseScene(source,true);SceneManager.SetActiveScene(active);}
        }

        private static void AddEndFill(Scene source,Scene target)
        {
            const string name="forest/tilemap-418277291";
            if(target.GetRootGameObjects().Any(g=>g.name==name))throw new InvalidOperationException("Keep existing End source-fill copy.");
            var original=source.GetRootGameObjects().Single(g=>g.name==name);if(original.GetComponentsInChildren<Collider2D>(true).Any())throw new InvalidOperationException("Source fill unexpectedly has collision.");
            SceneManager.SetActiveScene(target);var copy=UnityEngine.Object.Instantiate(original);copy.name=name;SceneManager.MoveGameObjectToScene(copy,target);
            var map=copy.GetComponentInChildren<UnityEngine.Tilemaps.Tilemap>();var from=original.GetComponentInChildren<UnityEngine.Tilemaps.Tilemap>();var remove=new List<Vector3Int>();var kept=new List<object>();var bounds=new Rect(283,170.75f,44,26);
            foreach(var cell in map.cellBounds.allPositionsWithin)if(map.HasTile(cell))
            {
                var world=map.CellToWorld(cell);if(!bounds.Contains(new Vector2(world.x,world.y))){remove.Add(cell);continue;}
                if(map.GetTile(cell)!=from.GetTile(cell)||map.GetColor(cell)!=from.GetColor(cell)||map.GetTransformMatrix(cell)!=from.GetTransformMatrix(cell))throw new InvalidOperationException("Source fill cell changed.");
                kept.Add(new{cell=new[]{cell.x,cell.y,cell.z},world=new[]{world.x,world.y},tile=AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(map.GetTile(cell))),color=map.GetColor(cell).ToString(),matrix=map.GetTransformMatrix(cell).ToString()});
            }
            if(kept.Count!=16)throw new InvalidOperationException("Expected exactly 16 original End fill cells.");map.SetTiles(remove.ToArray(),new UnityEngine.Tilemaps.TileBase[remove.Count]);
            Write("end-source-fill.json",new{source=source.path,target=target.path,root=name,kept=kept.Count,removedOutsideOwnership=remove.Count,hasCollision=false,originalTransformAnchorGridRendererPreserved=true,cells=kept});
        }
        public static string RepairAfterStatesR1()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardForestCrownBuilder.RepairAfterStatesR1");

            RequireIdle();var graph=Graph();var w=graph.Room(W);var e=graph.Room(E);
            if(w.Port("Left/1").spawn!=new Vector2(246.5f,171.66f)||e.Port("Left/1").spawn!=new Vector2(285.75f,177.66f))throw new InvalidOperationException("Expected unmodified first-state candidate; do not replay repair.");
            w.Port("Left/1").spawn=new Vector2(249,171.66f);e.Port("Left/1").spawn=new Vector2(289,178.66f);
            Text(w,"_normalization",new SerializedObject(w).FindProperty("_normalization").stringValue+"；首组Ready实测反冲离开未加载单关，Left/1出生(246.5,171.66)→原合法地面(249,171.66)，锚点/地图/CP/触发不动。");
            Text(e,"_normalization",new SerializedObject(e).FindProperty("_normalization").stringValue+"；首组Ready实测反冲离开未加载单关，Left/1出生(285.75,177.66)→原台阶(289,178.66)，锚点/地图/CP/触发不动；补入原森林根层无碰撞填充的End所属16格，保留原Grid/Anchor/Renderer与逐格tile/color/matrix。");
            AssetDatabase.SaveAssetIfDirty(w);AssetDatabase.SaveAssetIfDirty(e);int configs=0;
            foreach(string path in AssetDatabase.FindAssets("t:WindwardLevel",new[]{Root}).Select(AssetDatabase.GUIDToAssetPath))
            {
                var level=AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));var trial=level.RoomTrial;
                if((trial.startRoom==W||trial.startRoom==E)&&trial.startPort=="Left/1"){var config=level.PlayerConfig;config.Configure(config.Graph,graph.Room(trial.startRoom).Port(trial.startPort).spawn);AssetDatabase.SaveAssetIfDirty(config);configs++;}
            }
            if(configs!=12)throw new InvalidOperationException("Expected 12 affected new preset configs.");
            var active=SceneManager.GetActiveScene();var source=EditorSceneManager.OpenScene("Assets/Game/Levels/Windward/forest.unity",OpenSceneMode.Additive);var target=EditorSceneManager.OpenScene(e.ContentScenePath,OpenSceneMode.Additive);
            try{AddEndFill(source,target);EditorSceneManager.SaveScene(target);}finally{EditorSceneManager.CloseScene(target,true);EditorSceneManager.CloseScene(source,true);SceneManager.SetActiveScene(active);}
            Write("state-spawn-repair-r2.json",new{configs,windLeftBefore=new[]{246.5f,171.66f},windLeftAfter=new[]{249f,171.66f},endLeftBefore=new[]{285.75f,177.66f},endLeftAfter=new[]{289f,178.66f},physicalAnchorsAndPortalsUnchanged=true,acceptedSixteenAssetsUnchanged=true});return Evidence+"/state-spawn-repair-r2.json";
        }

        private static void Span(WindwardRoomDefinition room,WindwardRoomSide side,int unit,float min,float max)
        {
            using var so=new SerializedObject(room);var ps=so.FindProperty("_edgeSpans");int index=-1;for(int i=0;i<ps.arraySize;i++)if(ps.GetArrayElementAtIndex(i).FindPropertyRelative("side").enumValueIndex==(int)side&&ps.GetArrayElementAtIndex(i).FindPropertyRelative("unit").intValue==unit){index=i;break;}if(index<0){index=ps.arraySize;ps.arraySize++;}var p=ps.GetArrayElementAtIndex(index);p.FindPropertyRelative("side").enumValueIndex=(int)side;p.FindPropertyRelative("unit").intValue=unit;p.FindPropertyRelative("min").floatValue=min;p.FindPropertyRelative("max").floatValue=max;so.ApplyModifiedPropertiesWithoutUndo();
        }
        private static void Enable(WindwardRoomDefinition room,WindwardRoomSide side,int slot,Vector2 spawn){var p=room.Ports.Single(p=>p.side==side&&p.slot==slot);p.enabled=p.entrance=p.exit=true;p.spawn=spawn;p.triggerSize=new Vector2(1,3);EditorUtility.SetDirty(room);}
        private static void CreateGraph()
        {
            foreach(string name in new[]{"ForestTravelUpperHost.unity","ForestTravelUpperBuildBoot.unity"})if(!AssetDatabase.CopyAsset(Source+"/"+name,Root+"/"+name.Replace("ForestTravelUpper","ForestCrown")))throw new IOException("Host/boot copy failed.");
            var graph=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardTravelUpperBuilder.GraphPath)));graph.name="ForestCrown_Graph";var original=graph.Room(C);if(!AssetDatabase.CopyAsset(original.ContentScenePath,Root+"/Crossroad_Content.unity"))throw new IOException("Crossroad copy failed.");var c=UnityEngine.Object.Instantiate(original);c.name="Crossroad";Text(c,"_contentScenePath",Root+"/Crossroad_Content.unity");Text(c,"_contentSceneGuid",AssetDatabase.AssetPathToGUID(c.ContentScenePath));Ref(c,"_contentScene",AssetDatabase.LoadAssetAtPath<SceneAsset>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(c.ContentScenePath)));Span(c,WindwardRoomSide.Right,0,168.75f,174.75f);Enable(c,WindwardRoomSide.Right,1,new Vector2(240.5f,171.66f));Text(c,"_normalization",new SerializedObject(c).FindProperty("_normalization").stringValue+"；本Crown副本新增Right/1(243,171.75)，unit0固定段[168.75,174.75]，出生(240.5,171.66)，1×3触发；其他接口、镜头触发、CP及地形不变。");AssetDatabase.CreateAsset(c,Root+"/Crossroad.asset");foreach(var n in graph.nodes)if(n.room.RoomId==C)n.room=c;
            graph.nodes=graph.nodes.Concat(Names.Select(name=>new WindwardRoomNode{room=AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root+"/"+name+".asset")),authoredWorldOrigin=Vector2.zero})).ToArray();graph.connections=graph.connections.Concat(new[]{new WindwardRoomConnection{fromRoom=C,fromPort="Right/1",toRoom=W,toPort="Left/1",bidirectional=true},new WindwardRoomConnection{fromRoom=W,fromPort="Right/1",toRoom=E,toPort="Left/1",bidirectional=true}}).ToArray();graph.Validate();AssetDatabase.CreateAsset(graph,GraphPath);WindwardRoomBoard.Arrange(graph);AssetDatabase.SaveAssetIfDirty(graph);
        }
        private static void Sync(WindwardRoomDefinition room)
        {
            var active=SceneManager.GetActiveScene();var scene=EditorSceneManager.OpenScene(room.ContentScenePath,OpenSceneMode.Additive);
            try
            {
                var content=Components<WindwardRoomContent>(scene).Single();if(room.RoomId!=C){var b=content.cameraTrigger.GetComponent<BoxCollider2D>();Physics2D.SyncTransforms();var min=b.bounds.min;var max=b.bounds.max;min.x=room.ConnectionBoundary.xMin;if(room.RoomId==W)max.x=room.ConnectionBoundary.xMax;b.transform.position=new Vector3((min.x+max.x)/2,(min.y+max.y)/2,b.transform.position.z);b.offset=Vector2.zero;b.size=new Vector2(max.x-min.x,max.y-min.y);}
                foreach(var p in room.Ports.Where(p=>p.enabled)){var portal=Components<WindwardRoomPortal>(scene).SingleOrDefault(x=>x.portKey==p.Key);if(portal==null){var go=new GameObject("__RoomPortal_"+p.Key.Replace('/','_'));SceneManager.MoveGameObjectToScene(go,scene);portal=go.AddComponent<WindwardRoomPortal>();}portal.content=content;portal.portKey=p.Key;portal.side=p.side;portal.anchor=room.Anchor(p);portal.transform.position=portal.anchor;portal.GetComponent<BoxCollider2D>().isTrigger=true;portal.GetComponent<BoxCollider2D>().size=p.triggerSize;}
                EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssetIfDirty(room);
            }
            finally{EditorSceneManager.CloseScene(scene,true);SceneManager.SetActiveScene(active);}
        }
        private static void Preset(string label,WindwardLevel source,WindwardRoomTrial trial)
        {
            string path=Root+"/"+label;AssetDatabase.CreateAsset(trial,path+"_Trial.asset");var config=UnityEngine.Object.Instantiate(source.PlayerConfig);Text(config,"_scene","ForestCrownHost");config.Configure(config.Graph,trial.graph.Room(trial.startRoom).Port(trial.startPort).spawn);AssetDatabase.CreateAsset(config,path+"_Config.asset");var level=UnityEngine.Object.Instantiate(source);level.name="森林冠层 "+label;Text(level,"_levelId","windward-forest-crown-"+label.ToLowerInvariant());Text(level,"_scenePath",Root+"/ForestCrownHost.unity");Ref(level,"_playerConfig",config);Ref(level,"_roomTrial",trial);Ref(level,"_next",null);AssetDatabase.CreateAsset(level,path+"_Level.asset");
        }
        private static void Finish()
        {
            var graph=Graph();graph.Validate();var paths=AssetDatabase.FindAssets("t:WindwardRoomTrial",new[]{Root}).Select(AssetDatabase.GUIDToAssetPath).ToArray();if(paths.Length!=216)throw new InvalidOperationException("Incomplete presets");foreach(string path in paths){using var plan=AssetDatabase.LoadAssetAtPath<WindwardRoomTrial>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path)).Capture();plan.Graph.Validate();}
            var active=SceneManager.GetActiveScene();var scene=EditorSceneManager.OpenScene(Root+"/ForestCrownBuildBoot.unity",OpenSceneMode.Additive);try{Ref(Components<WindwardAuthoringBuildProbe>(scene).Single(),"_level",AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root+"/WindAboveMantis_Left_Adjacent_Ready_Level.asset")));EditorSceneManager.SaveScene(scene);}finally{EditorSceneManager.CloseScene(scene,true);SceneManager.SetActiveScene(active);}
            Write("builder-complete.json",new{nodes=graph.nodes.Length,connections=graph.connections.Length,presets=paths.Length,sharedAcceptedRooms=15,ports=graph.nodes.Where(n=>new[]{C,W,E}.Contains(n.room.RoomId)).Select(n=>new{n.room.RoomId,path=n.room.ContentScenePath,size=new[]{n.room.PortGridSize.x,n.room.PortGridSize.y},slots=n.room.Ports.Length,ports=n.room.Ports.Where(p=>p.enabled).Select(p=>new{p.Key,anchor=new[]{n.room.Anchor(p).x,n.room.Anchor(p).y},spawn=new[]{p.spawn.x,p.spawn.y},trigger=new[]{p.triggerSize.x,p.triggerSize.y}}).ToArray()}).ToArray(),status="Independent candidate authoring complete; preflight/runtime/full routes not yet accepted."});
        }
    }
}
