using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.WindwardFlow.Editor
{
    /// <summary>A separate upper-mouth revision. The fourteen other accepted content scenes are shared read-only.</summary>
    [InitializeOnLoad]
    public static class WindwardTravelUpperBuilder
    {
        public const string Source=WindwardSizedPortsCandidate.Root;
        public const string Root="Assets/Game/Development/Windward/LevelAuthoring/ForestTravelUpper20261030";
        public const string Evidence="docs/implementation/evidence/stage2-travel-upper-20261030";
        public const string GraphPath=Root+"/ForestTravelUpper_Graph.asset";
        private const string Key="Windward.TravelUpper.Builder";
        private const string C="wwr-forest-ace469229fdc7fa9",T="wwr-forest-dfbe1907e814fd54";
        static WindwardTravelUpperBuilder()=>EditorApplication.update+=Tick;
        private static void Write(string file,object value)=>File.WriteAllText(Evidence+"/"+file,Newtonsoft.Json.JsonConvert.SerializeObject(value,Newtonsoft.Json.Formatting.Indented));
        private static void Text(UnityEngine.Object o,string field,string value){using var so=new SerializedObject(o);so.FindProperty(field).stringValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
        private static void Ref(UnityEngine.Object o,string field,UnityEngine.Object value){using var so=new SerializedObject(o);so.FindProperty(field).objectReferenceValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
        private static void RequireIdle()
        {
            if(Application.dataPath.Replace('\\','/')!="C:/Users/wuyu/My/Windward/Assets"||EditorApplication.isPlayingOrWillChangePlaymode||EditorUtility.scriptCompilationFailed)throw new InvalidOperationException("Compiled Windward editor required.");
            for(int i=0;i<SceneManager.sceneCount;i++)if(SceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Preserve unsaved scenes.");
        }
        public static string Begin()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardTravelUpperBuilder.Begin");

            RequireIdle();if(AssetDatabase.IsValidFolder(Root)||SessionState.GetInt(Key,-1)>=0)throw new InvalidOperationException("Keep existing candidate/request.");
            Directory.CreateDirectory(Evidence);
            var levels=AssetDatabase.FindAssets("t:WindwardLevel",new[]{Source}).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p=>p).ToArray();
            if(levels.Length!=180)throw new InvalidOperationException("Expected accepted 180-preset source.");
            Write("builder-request.json",new{source=Source,target=Root,profiles=levels.Length,scope="Two cloned content scenes; fourteen accepted scenes and room definitions shared without saving."});
            SessionState.SetString(Key+".Levels",string.Join("\n",levels));SessionState.SetInt(Key+".Index",0);SessionState.SetInt(Key,0);return Evidence+"/builder-request.json";
        }
        private static WindwardRoomGraph Graph()=>AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(GraphPath));
        private static void Tick()
        {
            int stage=SessionState.GetInt(Key,-1);if(stage<0||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            try
            {
                RequireIdle();
                if(stage==0){CreateBase();SessionState.SetInt(Key,1);}
                else if(stage==1){Sync(Graph().Room(C));SessionState.SetInt(Key,2);}
                else if(stage==2){Sync(Graph().Room(T));SessionState.SetInt(Key,3);}
                else if(stage==3)
                {
                    var sources=SessionState.GetString(Key+".Levels","").Split('\n');int index=SessionState.GetInt(Key+".Index",0);
                    if(index<sources.Length)
                    {
                        var source=AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(sources[index]));var trial=UnityEngine.Object.Instantiate(source.RoomTrial);
                        trial.graph=Graph();if(trial.startRoom==T&&trial.startPort=="Right/1")trial.startPort="Right/2";
                        CreatePreset(Path.GetFileNameWithoutExtension(sources[index]).Replace("_Level",""),source,trial);
                        SessionState.SetInt(Key+".Index",++index);if(index%12==0)Write("builder-progress.json",new{stage,index,total=sources.Length});
                    }
                    else {SessionState.SetInt(Key+".Index",0);SessionState.SetInt(Key,4);}
                }
                else if(stage==4)
                {
                    int index=SessionState.GetInt(Key+".Index",0);
                    if(index<12)
                    {
                        bool crossroad=index<6;int local=index%6;bool neighbors=local>=3;int state=local%3;
                        var source=AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Source+"/TravelWithMantis_Right_Single_Ready_Level.asset"));
                        var trial=UnityEngine.Object.Instantiate(source.RoomTrial);trial.graph=Graph();trial.startRoom=crossroad?C:T;trial.startPort=crossroad?"Left/4":"Right/0";
                        trial.includeNeighbors=neighbors;trial.waveUnlocked=state!=0;trial.waveUses=state==1?1:0;
                        var label=(crossroad?"Crossroad_LeftSlot4":"TravelWithMantis_RightSlot0")+(neighbors?"_Adjacent":"_Single")+new[]{"_Locked","_Ready","_Spent"}[state];
                        CreatePreset(label,source,trial);SessionState.SetInt(Key+".Index",index+1);
                    }
                    else SessionState.SetInt(Key,5);
                }
                else {Finish();SessionState.SetInt(Key,-1);}
            }
            catch(Exception error){SessionState.SetInt(Key,-1);Write("builder-failure-"+DateTime.UtcNow.Ticks+".json",new{stage,error=error.ToString()});}
        }
        private static WindwardRoomDefinition CloneRoom(string name)
        {
            var path=Root+"/"+name+"_Content.unity";
            if(!AssetDatabase.CopyAsset(Source+"/"+name+"_Content.unity",path))throw new InvalidOperationException("Content copy failed.");
            var room=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Source+"/"+name+".asset")));room.name=name;
            Text(room,"_contentScenePath",path);Text(room,"_contentSceneGuid",AssetDatabase.AssetPathToGUID(path));Ref(room,"_contentScene",AssetDatabase.LoadAssetAtPath<SceneAsset>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path)));
            AssetDatabase.CreateAsset(room,Root+"/"+name+".asset");return room;
        }
        private static void Spans(WindwardRoomDefinition room,WindwardRoomSide side,int unit,float min,float max)
        {
            using var so=new SerializedObject(room);var ps=so.FindProperty("_edgeSpans");int index=-1;
            for(int i=0;i<ps.arraySize;i++)if(ps.GetArrayElementAtIndex(i).FindPropertyRelative("side").enumValueIndex==(int)side&&ps.GetArrayElementAtIndex(i).FindPropertyRelative("unit").intValue==unit){index=i;break;}
            if(index<0){index=ps.arraySize;ps.arraySize++;}var p=ps.GetArrayElementAtIndex(index);
            p.FindPropertyRelative("side").enumValueIndex=(int)side;p.FindPropertyRelative("unit").intValue=unit;p.FindPropertyRelative("min").floatValue=min;p.FindPropertyRelative("max").floatValue=max;so.ApplyModifiedPropertiesWithoutUndo();
        }
        private static void Enable(WindwardRoomDefinition room,WindwardRoomSide side,int slot,Vector2 spawn)
        {var p=room.Ports.Single(p=>p.side==side&&p.slot==slot);p.enabled=p.entrance=p.exit=true;p.spawn=spawn;p.triggerSize=new Vector2(1,3);EditorUtility.SetDirty(room);}
        private static void CreateBase()
        {
            AssetDatabase.CreateFolder(Path.GetDirectoryName(Root).Replace('\\','/'),Path.GetFileName(Root));
            if(!AssetDatabase.CopyAsset(Source+"/ForestWestHost.unity",Root+"/ForestTravelUpperHost.unity"))throw new InvalidOperationException("Host copy failed.");
            if(!AssetDatabase.CopyAsset(Source+"/ForestWestBuildBoot.unity",Root+"/ForestTravelUpperBuildBoot.unity"))throw new InvalidOperationException("Boot copy failed.");
            var c=CloneRoom("Crossroad");var t=CloneRoom("TravelWithMantis");
            Spans(c,WindwardRoomSide.Left,1,143.25f,149.25f);Enable(c,WindwardRoomSide.Left,4,new Vector2(204.5f,145.66f));
            var lower=t.Port("Right/1");var spare=t.Ports.Single(p=>p.side==WindwardRoomSide.Right&&p.slot==2);lower.slot=2;spare.slot=1;
            Spans(t,WindwardRoomSide.Right,0,133.125f,148.875f);Enable(t,WindwardRoomSide.Right,0,new Vector2(201.5f,145.66f));
            Text(c,"_normalization",new SerializedObject(c).FindProperty("_normalization").stringValue+"；本Upper候选新增Left/4，unit1区段y[143.25,149.25]，锚点(203,146.25)，出生(204.5,145.66)，1×3触发。原Left/0、Left/6及全部既有接口/出生/地形保持。");
            Text(t,"_normalization",new SerializedObject(t).FindProperty("_normalization").stringValue+"；本Upper候选Right区段改y[133.125,148.875]：原下口Right/1→Right/2仍(203,135.75)，原出生/1×6触发保持；新增上口Right/0(203,146.25)，出生(201.5,145.66)，1×3触发。原地形/危险区/载具/检查点保持。");
            c.Validate();t.Validate();AssetDatabase.SaveAssetIfDirty(c);AssetDatabase.SaveAssetIfDirty(t);
            var source=AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Source+"/ForestWest_Graph.asset"));var graph=UnityEngine.Object.Instantiate(source);graph.name="ForestTravelUpper_Graph";
            foreach(var n in graph.nodes){if(n.room.RoomId==C)n.room=c;else if(n.room.RoomId==T)n.room=t;}
            foreach(var edge in graph.connections){if(edge.fromRoom==T&&edge.fromPort=="Right/1")edge.fromPort="Right/2";if(edge.toRoom==T&&edge.toPort=="Right/1")edge.toPort="Right/2";}
            graph.connections=graph.connections.Append(new WindwardRoomConnection{fromRoom=C,fromPort="Left/4",toRoom=T,toPort="Right/0",bidirectional=true}).ToArray();graph.Validate();AssetDatabase.CreateAsset(graph,GraphPath);
            WindwardRoomBoard.Arrange(graph);AssetDatabase.SaveAssetIfDirty(graph);
        }
        private static void Sync(WindwardRoomDefinition room)
        {
            var active=SceneManager.GetActiveScene();var scene=EditorSceneManager.OpenScene(room.ContentScenePath,OpenSceneMode.Additive);
            try
            {
                var content=WindwardLevelAuthoringAdapter.Components<WindwardRoomContent>(scene).Single();
                if(room.RoomId==T)foreach(var portal in WindwardLevelAuthoringAdapter.Components<WindwardRoomPortal>(scene).Where(p=>p.portKey=="Right/1")){portal.portKey="Right/2";EditorUtility.SetDirty(portal);}
                foreach(var port in room.Ports.Where(p=>p.enabled))
                {
                    var portal=WindwardLevelAuthoringAdapter.Components<WindwardRoomPortal>(scene).SingleOrDefault(p=>p.portKey==port.Key);
                    if(portal==null){var go=new GameObject("__RoomPortal_"+port.Key.Replace('/','_'));SceneManager.MoveGameObjectToScene(go,scene);portal=go.AddComponent<WindwardRoomPortal>();}
                    portal.content=content;portal.portKey=port.Key;portal.side=port.side;portal.anchor=room.Anchor(port);portal.transform.position=portal.anchor;
                    var shape=portal.GetComponent<BoxCollider2D>();shape.isTrigger=true;shape.size=port.triggerSize;EditorUtility.SetDirty(portal);
                }
                EditorSceneManager.SaveScene(scene);
            }
            finally{EditorSceneManager.CloseScene(scene,true);if(active.IsValid()&&active.isLoaded)SceneManager.SetActiveScene(active);}
        }
        private static void CreatePreset(string label,WindwardLevel source,WindwardRoomTrial trial)
        {
            var path=Root+"/"+label;if(AssetDatabase.LoadMainAssetAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path+"_Level.asset"))!=null)throw new InvalidOperationException("Keep existing preset "+label);
            AssetDatabase.CreateAsset(trial,path+"_Trial.asset");
            var config=UnityEngine.Object.Instantiate(source.PlayerConfig);Text(config,"_scene","ForestTravelUpperHost");config.Configure(config.Graph,trial.graph.Room(trial.startRoom).Port(trial.startPort).spawn);AssetDatabase.CreateAsset(config,path+"_Config.asset");
            var level=UnityEngine.Object.Instantiate(source);level.name="Travel上口 "+label;Text(level,"_levelId","windward-travel-upper-"+label.ToLowerInvariant());Text(level,"_scenePath",Root+"/ForestTravelUpperHost.unity");Ref(level,"_playerConfig",config);Ref(level,"_roomTrial",trial);Ref(level,"_next",null);AssetDatabase.CreateAsset(level,path+"_Level.asset");
        }
        private static void Finish()
        {
            var graph=Graph();graph.Validate();var trials=AssetDatabase.FindAssets("t:WindwardRoomTrial",new[]{Root}).Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<WindwardRoomTrial>).ToArray();
            if(trials.Length!=192)throw new InvalidOperationException("Incomplete presets.");foreach(var trial in trials){using var plan=trial.Capture();plan.Graph.Validate();}
            var active=SceneManager.GetActiveScene();var scene=EditorSceneManager.OpenScene(Root+"/ForestTravelUpperBuildBoot.unity",OpenSceneMode.Additive);
            try{var probe=WindwardLevelAuthoringAdapter.Components<WindwardAuthoringBuildProbe>(scene).Single();Ref(probe,"_level",AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root+"/Crossroad_LeftSlot2_Adjacent_Ready_Level.asset")));EditorSceneManager.SaveScene(scene);}
            finally{EditorSceneManager.CloseScene(scene,true);if(active.IsValid()&&active.isLoaded)SceneManager.SetActiveScene(active);}
            Write("builder-complete.json",new{nodes=graph.nodes.Length,connections=graph.connections.Length,presets=trials.Length,sharedAcceptedRooms=14,
                ports=graph.nodes.Where(n=>n.room.RoomId==C||n.room.RoomId==T).Select(n=>new{n.room.RoomId,path=n.room.ContentScenePath,slots=n.room.Ports.Length,ports=n.room.Ports.Where(p=>p.enabled).Select(p=>new{p.Key,anchor=new[]{n.room.Anchor(p).x,n.room.Anchor(p).y},spawn=new[]{p.spawn.x,p.spawn.y},trigger=new[]{p.triggerSize.x,p.triggerSize.y}}).ToArray()}).ToArray(),
                status="Authoring and capture complete; formal preflight/physical passage/routes still pending."});
        }
    }
}
