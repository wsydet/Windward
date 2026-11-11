using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.WindwardFlow.Editor
{
    [InitializeOnLoad]
    public static class WindwardForestOpeningBuilder
    {
        public const string Root="Assets/Game/Development/Windward/LevelAuthoring/ForestCrownOpenings20261030";
        public const string Evidence="docs/implementation/evidence/stage2-forest-openings-20261030";
        public const string GraphPath=Root+"/ForestOpenings_Graph.asset";
        public const string East="opening-east-passage",West="opening-west-passage";
        private const string Key="Windward.ForestOpenings.Builder",Source=WindwardForestCrownBuilder.Root;
        private static void Set(UnityEngine.Object asset,string field,string value)
        {var so=new SerializedObject(asset);so.FindProperty(field).stringValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
        private static void Ref(UnityEngine.Object asset,string field,UnityEngine.Object value)
        {var so=new SerializedObject(asset);so.FindProperty(field).objectReferenceValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
        private static void Write(string name,object value)=>File.WriteAllText(Evidence+"/"+name,Newtonsoft.Json.JsonConvert.SerializeObject(value,Newtonsoft.Json.Formatting.Indented));
        private static WindwardRoomGraph Graph()=>AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(GraphPath));
        static WindwardForestOpeningBuilder()=>EditorApplication.update+=Tick;
        private static void RequireIdle()
        {
            if(Application.dataPath!="C:/Users/wuyu/My/Windward/Assets"||EditorApplication.isPlayingOrWillChangePlaymode||
               EditorApplication.isCompiling||EditorApplication.isUpdating||EditorUtility.scriptCompilationFailed)
                throw new InvalidOperationException("Compiled idle Windward required.");
            for(int i=0;i<SceneManager.sceneCount;i++)if(SceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Preserve unsaved scenes.");
        }
        public static string Begin()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardForestOpeningBuilder.Begin");

            RequireIdle();if(AssetDatabase.IsValidFolder(Root)||!string.IsNullOrEmpty(SessionState.GetString(Key,"")))throw new InvalidOperationException("Preserve prior candidate or request.");
            Directory.CreateDirectory(Evidence);var sources=AssetDatabase.FindAssets("t:WindwardLevel",new[]{Source}).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p=>p).ToArray();
            if(sources.Length!=216)throw new InvalidOperationException("Expected frozen Crown source presets.");
            Write("builder-request.json",new{source=Source,target=Root,presets=sources.Length,scope="Two new content copies; sixteen accepted room references read-only; one dual-slot connection and two single-owner apertures"});
            SessionState.SetInt(Key+".Index",0);SessionState.SetString(Key,"rooms");return Root;
        }
        private static void Tick()
        {
            string stage=SessionState.GetString(Key,"");if(stage!="rooms"&&stage!="presets"&&stage!="finish")return;
            if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            try
            {
                if(stage=="rooms"){CreateRooms();SessionState.SetString(Key,"presets");}
                else if(stage=="presets")
                {
                    var paths=AssetDatabase.FindAssets("t:WindwardLevel",new[]{Source}).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p=>p).ToArray();
                    int index=SessionState.GetInt(Key+".Index",0);AssetDatabase.StartAssetEditing();
                    try{for(int stop=Math.Min(index+12,paths.Length);index<stop;){Preset(paths[index]);SessionState.SetInt(Key+".Index",++index);}}
                    finally{AssetDatabase.StopAssetEditing();}
                    Write("builder-progress.json",new{stage,index,total=paths.Length});if(index==paths.Length)SessionState.SetString(Key,"finish");
                }
                else{Finish();SessionState.SetString(Key,"done");}
            }
            catch(Exception error){SessionState.SetString(Key,"failed");Write("builder-failure.json",new{stage,index=SessionState.GetInt(Key+".Index",0),error=error.ToString()});EditorWindow.GetWindow<WindwardRoomGraphWindow>().Report(error.Message,true);}
        }
        private static void CreateRooms()
        {
            string parent=Path.GetDirectoryName(Root).Replace('\\','/');AssetDatabase.CreateFolder(parent,Path.GetFileName(Root));
            foreach(string name in new[]{"Host","BuildBoot"})if(!AssetDatabase.CopyAsset(Source+"/ForestCrown"+name+".unity",Root+"/ForestOpenings"+name+".unity"))throw new IOException("Copy host/boot failed.");
            var graph=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardForestCrownBuilder.GraphPath)));graph.name="ForestOpenings_Graph";
            var rows=new System.Collections.Generic.List<object>();
            foreach(string name in new[]{"WindAboveMantis","EndOfForest"})
            {
                bool wind=name=="WindAboveMantis";var source=graph.Room(wind?WindwardForestCrownBuilder.W:WindwardForestCrownBuilder.E);
                string scenePath=Root+"/"+name+"_Content.unity";if(!AssetDatabase.CopyAsset(source.ContentScenePath,scenePath))throw new IOException("Copy content failed.");
                var room=UnityEngine.Object.Instantiate(source);room.name=name;var side=wind?WindwardRoomSide.Right:WindwardRoomSide.Left;
                foreach(var port in room.Ports.Where(p=>p.side==side))port.enabled=false;
                var so=new SerializedObject(room);so.FindProperty("_contentScenePath").stringValue=scenePath;so.FindProperty("_contentSceneGuid").stringValue=AssetDatabase.AssetPathToGUID(scenePath);
                so.FindProperty("_contentScene").objectReferenceValue=AssetDatabase.LoadAssetAtPath<SceneAsset>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(scenePath));
                if(!wind)so.FindProperty("_connectionBoundary").rectValue=new Rect(283,167.75f,44,23);
                var openings=so.FindProperty("_openings");openings.arraySize=1;var opening=openings.GetArrayElementAtIndex(0);
                opening.FindPropertyRelative("id").stringValue=wind?East:West;opening.FindPropertyRelative("side").enumValueIndex=(int)side;
                opening.FindPropertyRelative("firstSlot").intValue=0;opening.FindPropertyRelative("slotCount").intValue=2;
                opening.FindPropertyRelative("entrance").boolValue=opening.FindPropertyRelative("exit").boolValue=true;
                opening.FindPropertyRelative("min").floatValue=176.75f;opening.FindPropertyRelative("max").floatValue=190.75f;
                opening.FindPropertyRelative("thickness").floatValue=1;opening.FindPropertyRelative("spawn").vector2Value=wind?new Vector2(281,177.66f):new Vector2(289,178.66f);
                so.FindProperty("_normalization").stringValue+="；多槽新候选："+(wind?"Right/1→Right[0..1]":"Left/2→Left[0..1]，连接框Y170.75..196.75→167.75..190.75（仅对接框，原内容/镜头不裁切、不移动）")+"；稳定通道口一条连接/一个Portal，实际开口X283/Y176.75..190.75，触发厚1；合法出生单独保留，原地形/检查点/危险区不改。";
                so.FindProperty("_validationStatus").stringValue="多槽通道口新副本已制作；物理调查已有，正式运行/宽口全形状通行/恢复/构建待验，未评级。";
                so.ApplyModifiedPropertiesWithoutUndo();room.Validate();AssetDatabase.CreateAsset(room,Root+"/"+name+".asset");
                foreach(var node in graph.nodes)if(node.room.RoomId==room.RoomId)node.room=room;
                Sync(room,wind?"Right/1":"Left/2",wind?East:West);
                rows.Add(new{room.RoomId,oldScene=source.ContentScenePath,newScene=scenePath,oldGuid=source.ContentSceneGuid,newGuid=room.ContentSceneGuid,oldBoundary=source.ConnectionBoundary.ToString(),newBoundary=room.ConnectionBoundary.ToString(),opening=room.Openings.Single().id});
            }
            foreach(var edge in graph.connections)
            {
                if(edge.fromRoom==WindwardForestCrownBuilder.W&&edge.fromPort=="Right/1")edge.fromPort=East;
                if(edge.toRoom==WindwardForestCrownBuilder.E&&edge.toPort=="Left/2")edge.toPort=West;
            }
            graph.Validate();AssetDatabase.CreateAsset(graph,GraphPath);WindwardRoomBoard.Arrange(graph);AssetDatabase.SaveAssetIfDirty(graph);
            Write("content-mapping.json",new{rows,sharedRooms=16,logicalSlots="Each endpoint covers top+middle side slots; physical bounds and safe spawn independent"});
        }
        private static void Sync(WindwardRoomDefinition room,string previous,string key)
        {
            var active=SceneManager.GetActiveScene();var scene=EditorSceneManager.OpenScene(room.ContentScenePath,OpenSceneMode.Additive);
            try
            {
                var portal=WindwardLevelAuthoringAdapter.Components<WindwardRoomPortal>(scene).Single(p=>p.portKey==previous);var opening=room.Openings.Single();var endpoint=room.Port(key);
                portal.name="__RoomOpening_"+key;portal.portKey=key;portal.side=endpoint.side;portal.anchor=room.Anchor(endpoint);portal.transform.position=portal.anchor;
                portal.constrainAperture=true;portal.apertureMin=opening.min;portal.apertureMax=opening.max;portal.GetComponent<BoxCollider2D>().size=endpoint.triggerSize;
                EditorUtility.SetDirty(portal);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            }
            finally{EditorSceneManager.CloseScene(scene,true);SceneManager.SetActiveScene(active);}
        }
        private static void Preset(string sourcePath)
        {
            var source=AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(sourcePath));string label=Path.GetFileNameWithoutExtension(sourcePath).Replace("_Level","");string path=Root+"/"+label;
            var trial=UnityEngine.Object.Instantiate(source.RoomTrial);trial.graph=Graph();
            if(trial.startRoom==WindwardForestCrownBuilder.W&&trial.startPort=="Right/1")trial.startPort=East;
            if(trial.startRoom==WindwardForestCrownBuilder.E&&trial.startPort=="Left/2")trial.startPort=West;
            AssetDatabase.CreateAsset(trial,path+"_Trial.asset");var config=UnityEngine.Object.Instantiate(source.PlayerConfig);
            Set(config,"_scene","ForestOpeningsHost");config.Configure(config.Graph,trial.graph.Room(trial.startRoom).Port(trial.startPort).spawn);AssetDatabase.CreateAsset(config,path+"_Config.asset");
            var level=UnityEngine.Object.Instantiate(source);level.name="森林多槽 "+label;Set(level,"_levelId","windward-forest-openings-"+label.ToLowerInvariant());Set(level,"_scenePath",Root+"/ForestOpeningsHost.unity");
            Ref(level,"_playerConfig",config);Ref(level,"_roomTrial",trial);Ref(level,"_next",null);AssetDatabase.CreateAsset(level,path+"_Level.asset");
        }
        private static void Finish()
        {
            var paths=AssetDatabase.FindAssets("t:WindwardLevel",new[]{Root}).Select(AssetDatabase.GUIDToAssetPath).ToArray();if(paths.Length!=216)throw new InvalidOperationException("Incomplete presets.");
            foreach(string path in paths){using var plan=AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path)).RoomTrial.Capture();plan.Graph.Validate();}
            var active=SceneManager.GetActiveScene();var scene=EditorSceneManager.OpenScene(Root+"/ForestOpeningsBuildBoot.unity",OpenSceneMode.Additive);
            try{Ref(WindwardLevelAuthoringAdapter.Components<WindwardAuthoringBuildProbe>(scene).Single(),"_level",AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root+"/EndOfForest_Left_Adjacent_Ready_Level.asset")));EditorSceneManager.SaveScene(scene);}
            finally{EditorSceneManager.CloseScene(scene,true);SceneManager.SetActiveScene(active);}
            var graph=Graph();Write("builder-complete.json",new{nodes=graph.nodes.Length,connections=graph.connections.Length,presets=paths.Length,openings=graph.nodes.Sum(n=>n.room.Openings.Length),sharedRooms=16,status="Candidate only; runtime/wide aperture routes not accepted"});
            var window=EditorWindow.GetWindow<WindwardRoomGraphWindow>();window.SelectGraph(graph);window.SelectRoom(WindwardForestCrownBuilder.W);
        }
    }
}
