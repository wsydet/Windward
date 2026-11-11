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
    /// <summary>Opt-in migration in a separate candidate; source rooms, portals and receipts are never saved.</summary>
    public static class WindwardSizedPortsCandidate
    {
        public const string Source = WindwardForestWestBuilder.Root;
        public const string Root = "Assets/Game/Development/Windward/LevelAuthoring/ForestWestPorts20261030";
        public const string Evidence = "docs/implementation/evidence/stage2-room-sized-ports-20261030";
        private sealed class Migration
        {
            internal WindwardRoomDefinition Room;
            internal WindwardRoomPort[] Ports;
            internal WindwardRoomEdgeSpan[] Spans;
            internal Vector2Int Size;
            internal readonly Dictionary<string, string> Keys = new();
            internal readonly List<object> Moves = new();
        }
        private static void Write(string name, object value) => File.WriteAllText(Evidence + "/" + name,
            Newtonsoft.Json.JsonConvert.SerializeObject(value, Newtonsoft.Json.Formatting.Indented));
        private static void Idle()
        {
            if (Application.dataPath.Replace('\\','/') != "C:/Users/wuyu/My/Windward/Assets" ||
                EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorUtility.scriptCompilationFailed)
                throw new InvalidOperationException("Windward compiled idle editor required.");
            for (int i=0;i<SceneManager.sceneCount;i++) if (SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("Preserve unsaved scenes.");
        }
        private static string[] Paths<T>(string root) where T:UnityEngine.Object => AssetDatabase.FindAssets("t:"+typeof(T).Name,new[]{root}).Select(AssetDatabase.GUIDToAssetPath).ToArray();
        private static WindwardRoomPort Copy(WindwardRoomPort p, int slot) => new() { side=p.side,slot=slot,enabled=p.enabled,entrance=p.entrance,exit=p.exit,spawn=p.spawn,triggerSize=p.triggerSize };
        private static Migration Plan(WindwardRoomDefinition room)
        {
            room.Validate(); if(room.UsesScreenPerimeter)throw new InvalidOperationException("Already migrated.");
            var plan=new Migration{Room=room,Size=room.AuthoringSize};
            var ports=new List<WindwardRoomPort>();var spans=new List<WindwardRoomEdgeSpan>();var bounds=room.ConnectionBoundary;
            foreach(WindwardRoomSide side in Enum.GetValues(typeof(WindwardRoomSide)))
            {
                bool horizontal=side is WindwardRoomSide.Top or WindwardRoomSide.Bottom;
                int units=horizontal?plan.Size.x:plan.Size.y;
                float edgeMin=horizontal?bounds.xMin:bounds.yMin,edgeMax=horizontal?bounds.xMax:bounds.yMax,length=(edgeMax-edgeMin)/units;
                for(int i=0;i<units*3;i++)ports.Add(new WindwardRoomPort{side=side,slot=i});
                if(units==1)
                {
                    var span=room.EdgeSpans.FirstOrDefault(s=>s.side==side);
                    if(span!=null)spans.Add(new WindwardRoomEdgeSpan{side=side,unit=0,min=span.min,max=span.max});
                    foreach(var p in room.Ports.Where(p=>p.side==side&&p.enabled))
                    {ports.RemoveAll(q=>q.side==side&&q.slot==p.slot);ports.Add(Copy(p,p.slot));Record(p,p.slot);}
                    continue;
                }
                var enabled=room.Ports.Where(p=>p.side==side&&p.enabled).ToArray();
                for(int unit=0;unit<units;unit++)
                {
                    float lo=horizontal?edgeMin+unit*length:edgeMax-(unit+1)*length,hi=lo+length;
                    var group=enabled.Where(p=>{
                        var a=room.Anchor(p);float v=horizontal?a.x:a.y;
                        int u=Mathf.Clamp(Mathf.FloorToInt((horizontal?v-edgeMin:edgeMax-v)/length),0,units-1);return u==unit;
                    }).OrderBy(p=>{var a=room.Anchor(p);return horizontal?a.x:-a.y;}).ToArray();
                    if(group.Length==0)continue;
                    float[] positions=group.Select(p=>{var a=room.Anchor(p);return horizontal?a.x-lo:hi-a.y;}).ToArray();
                    int[] assigned=null;float selectedMin=0,selectedMax=0;
                    for(int mask=1;mask<8&&assigned==null;mask++)
                    {
                        var slots=Enumerable.Range(0,3).Where(s=>(mask&(1<<s))!=0).ToArray();if(slots.Length!=group.Length)continue;
                        var lengths=group.Length==1?new[]{length,Mathf.Min(6,length),Mathf.Min(3,length),Mathf.Min(1,length)}:
                            new[]{(positions[^1]-positions[0])*3/(slots[^1]-slots[0])};
                        foreach(float spanLength in lengths)
                        {
                            float start=positions[0]-(slots[0]+.5f)*spanLength/3;
                            if(spanLength<=0||start<-.001f||start+spanLength>length+.001f)continue;
                            if(positions.Where((v,i)=>Mathf.Abs(v-(start+(slots[i]+.5f)*spanLength/3))>.001f).Any())continue;
                            assigned=slots;selectedMin=horizontal?lo+start:hi-start-spanLength;selectedMax=selectedMin+spanLength;break;
                        }
                    }
                    if(assigned==null)throw new InvalidOperationException(room.name+" "+side+"/unit"+unit+": enabled anchors need explicit geometry review; no automatic movement.");
                    spans.Add(new WindwardRoomEdgeSpan{side=side,unit=unit,min=selectedMin,max=selectedMax});
                    for(int i=0;i<group.Length;i++)
                    {int slot=unit*3+assigned[i];ports.RemoveAll(p=>p.side==side&&p.slot==slot);ports.Add(Copy(group[i],slot));Record(group[i],slot);}
                }
                void Record(WindwardRoomPort old,int slot)
                {
                    string key=side+"/"+slot;plan.Keys.Add(old.Key,key);
                    var anchor=room.Anchor(old);
                    plan.Moves.Add(new{oldKey=old.Key,newKey=key,anchor=new[]{anchor.x,anchor.y},spawn=new[]{old.spawn.x,old.spawn.y},triggerSize=new[]{old.triggerSize.x,old.triggerSize.y},physicalDelta=new[]{0,0}});
                }
            }
            plan.Ports=ports.OrderBy(p=>p.side).ThenBy(p=>p.slot).ToArray();plan.Spans=spans.ToArray();return plan;
        }
        private static void Apply(Migration plan)
        {
            var room=plan.Room;
            using var so=new SerializedObject(room);
            so.FindProperty("_portLayout").enumValueIndex=(int)WindwardRoomPortLayout.ScreenPerimeter;
            so.FindProperty("_portGridSize").vector2IntValue=plan.Size;
            var ports=so.FindProperty("_ports");ports.arraySize=plan.Ports.Length;
            for(int i=0;i<plan.Ports.Length;i++)
            {
                var p=plan.Ports[i];var q=ports.GetArrayElementAtIndex(i);q.FindPropertyRelative("side").enumValueIndex=(int)p.side;q.FindPropertyRelative("slot").intValue=p.slot;
                q.FindPropertyRelative("enabled").boolValue=p.enabled;q.FindPropertyRelative("entrance").boolValue=p.entrance;q.FindPropertyRelative("exit").boolValue=p.exit;
                q.FindPropertyRelative("spawn").vector2Value=p.spawn;q.FindPropertyRelative("triggerSize").vector2Value=p.triggerSize;
            }
            var spans=so.FindProperty("_edgeSpans");spans.arraySize=plan.Spans.Length;
            for(int i=0;i<plan.Spans.Length;i++)
            {var p=plan.Spans[i];var q=spans.GetArrayElementAtIndex(i);q.FindPropertyRelative("side").enumValueIndex=(int)p.side;q.FindPropertyRelative("unit").intValue=p.unit;q.FindPropertyRelative("min").floatValue=p.min;q.FindPropertyRelative("max").floatValue=p.max;}
            string content=so.FindProperty("_contentScenePath").stringValue.Replace(Source,Root);
            so.FindProperty("_contentScenePath").stringValue=content;so.FindProperty("_contentSceneGuid").stringValue=AssetDatabase.AssetPathToGUID(content);
            so.FindProperty("_contentScene").objectReferenceValue=AssetDatabase.LoadAssetAtPath<SceneAsset>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(content));
            so.ApplyModifiedPropertiesWithoutUndo();room.Validate();AssetDatabase.SaveAssetIfDirty(room);
        }
        public static string Begin()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardSizedPortsCandidate.Begin");

            Idle();if(AssetDatabase.IsValidFolder(Root)||Directory.Exists(Evidence))throw new InvalidOperationException("Revision exists; refuse overwrite.");
            // Preflight every mapping against the source before creating or changing any assets.
            foreach(string p in Paths<WindwardRoomDefinition>(Source))Plan(AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(p)));
            Directory.CreateDirectory(Evidence);Write("request.json",new{source=Source,target=Root,utc=DateTime.UtcNow});
            EditorApplication.CallbackFunction callback=null;
            callback=()=>{EditorApplication.update-=callback;try{Create();}catch(Exception error){Write("failure.json",new{error=error.ToString()});}};
            EditorApplication.update+=callback;return Evidence+"/request.json";
        }
        public static string ResumeCopied()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardSizedPortsCandidate.ResumeCopied");

            Idle();if(!AssetDatabase.IsValidFolder(Root)||!File.Exists(Evidence+"/failure.json")||File.Exists(Evidence+"/migration.json"))
                throw new InvalidOperationException("Only the retained, incomplete copy may resume.");
            EditorApplication.CallbackFunction callback=null;
            callback=()=>{EditorApplication.update-=callback;try{WireCopy();}catch(Exception error){Write("resume-failure.json",new{error=error.ToString()});}};
            EditorApplication.update+=callback;return "Resume retained copy; no recopy.";
        }
        private static void Create()
        {
            Idle();if(!AssetDatabase.CopyAsset(Source,Root))throw new InvalidOperationException("Candidate copy failed.");
            WireCopy();
        }
        private static void Remap(UnityEngine.Object target)
        {
            using var so=new SerializedObject(target);var p=so.GetIterator();bool changed=false;
            while(p.Next(true))
            {
                if(p.propertyType!=SerializedPropertyType.ObjectReference||p.objectReferenceValue==null)continue;
                string old=AssetDatabase.GetAssetPath(p.objectReferenceValue);
                if(!old.StartsWith(Source+"/",StringComparison.Ordinal))continue;
                var replacement=AssetDatabase.LoadAssetAtPath(old.Replace(Source,Root),p.objectReferenceValue.GetType());
                if(replacement==null)throw new InvalidOperationException("Missing copied dependency: "+old);
                p.objectReferenceValue=replacement;changed=true;
            }
            if(changed){so.ApplyModifiedPropertiesWithoutUndo();EditorUtility.SetDirty(target);}
        }
        private static void WireCopy()
        {
            Idle();
            foreach(string path in AssetDatabase.FindAssets("",new[]{Root}).Select(AssetDatabase.GUIDToAssetPath).Where(p=>p.EndsWith(".asset",StringComparison.Ordinal)))
                foreach(var asset in AssetDatabase.LoadAllAssetsAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path))) {Remap(asset);AssetDatabase.SaveAssetIfDirty(asset);}
            var graph=AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root+"/ForestWest_Graph.asset"));
            // Directory copies can retain source references: explicitly rebind and then assert ownership.
            if(graph==null||graph.nodes.Any(n=>!AssetDatabase.GetAssetPath(n.room).StartsWith(Root+"/",StringComparison.Ordinal)))
                throw new InvalidOperationException("Copied graph still references source rooms.");
            var plans=graph.nodes.Select(n=>Plan(n.room)).ToArray();var byId=plans.ToDictionary(p=>p.Room.RoomId);
            foreach(var plan in plans)Apply(plan);
            foreach(var connection in graph.connections)
            {connection.fromPort=byId[connection.fromRoom].Keys[connection.fromPort];connection.toPort=byId[connection.toRoom].Keys[connection.toPort];}
            graph.Validate();EditorUtility.SetDirty(graph);AssetDatabase.SaveAssetIfDirty(graph);
            var active=SceneManager.GetActiveScene();int scenes=0,presets=0;
            try
            {
                foreach(var plan in plans)
                {
                    var room=plan.Room;var scene=EditorSceneManager.OpenScene(room.ContentScenePath,OpenSceneMode.Additive);
                    try
                    {
                        foreach(var portal in WindwardLevelAuthoringAdapter.Components<WindwardRoomPortal>(scene))
                        {
                            var old=portal.portKey;portal.portKey=plan.Keys[old];
                            if(Vector2.Distance(portal.anchor,room.Anchor(room.Port(portal.portKey)))>.001f||Vector2.Distance(portal.transform.position,portal.anchor)>.001f)
                                throw new InvalidOperationException(room.name+": physical anchor changed.");
                            EditorUtility.SetDirty(portal);
                        }
                        foreach(var component in scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Component>(true)).Where(c=>c!=null))Remap(component);
                        EditorSceneManager.SaveScene(scene);scenes++;
                    }
                    finally{EditorSceneManager.CloseScene(scene,true);}
                }
                foreach(string path in Paths<WindwardRoomTrial>(Root))
                {
                    var trial=AssetDatabase.LoadAssetAtPath<WindwardRoomTrial>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));if(trial.graph!=graph)throw new InvalidOperationException("Trial references old graph.");
                    trial.startPort=byId[trial.startRoom].Keys[trial.startPort];EditorUtility.SetDirty(trial);AssetDatabase.SaveAssetIfDirty(trial);
                    using var captured=trial.Capture();captured.Graph.Validate();presets++;
                }
                foreach(string path in Paths<WindwardLevel>(Root))
                {
                    var level=AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));using var so=new SerializedObject(level);
                    var p=so.FindProperty("_scenePath");p.stringValue=p.stringValue.Replace(Source,Root);
                    var id=so.FindProperty("_levelId");id.stringValue=id.stringValue.Replace("windward-forest-west-","windward-forest-west-ports-");
                    so.ApplyModifiedPropertiesWithoutUndo();AssetDatabase.SaveAssetIfDirty(level);
                }
            }
            finally{if(active.IsValid()&&active.isLoaded)SceneManager.SetActiveScene(active);}
            Write("migration.json",new{source=Source,target=Root,scenes,presets,connections=graph.connections.Length,
                rooms=plans.Select(p=>new{p.Room.RoomId,p.Room.name,size=new[]{p.Size.x,p.Size.y},slots=p.Room.Ports.Length,enabled=p.Room.Ports.Count(x=>x.enabled),spans=p.Spans,mapping=p.Moves}).ToArray(),
                status="Data/portal-key migration only. Source unchanged; actual revised runtime/build verification pending."});
        }
        public static object VerifyAndReceipt()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardSizedPortsCandidate.VerifyAndReceipt");

            Idle();if(File.Exists(Evidence+"/migration-verified.json"))throw new InvalidOperationException("Preserve verified receipt.");
            var graph=AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root+"/ForestWest_Graph.asset"));graph.Validate();
            var sourceGraph=AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Source+"/ForestWest_Graph.asset"));
            var plans=sourceGraph.nodes.Select(n=>Plan(n.room)).ToArray();
            foreach(var plan in plans)
            {
                var room=graph.Room(plan.Room.RoomId);room.Validate();
                if(!room.UsesScreenPerimeter||room.PortGridSize!=plan.Size||room.Ports.Length!=plan.Ports.Length)throw new InvalidOperationException("Size mismatch.");
                foreach(var old in plan.Room.Ports.Where(p=>p.enabled))
                {
                    var current=room.Port(plan.Keys[old.Key]);
                    if(current.spawn!=old.spawn||current.triggerSize!=old.triggerSize||current.entrance!=old.entrance||current.exit!=old.exit||Vector2.Distance(room.Anchor(current),plan.Room.Anchor(old))>.001f)
                        throw new InvalidOperationException("Physical interface changed: "+room.name+" "+old.Key);
                }
                foreach(var old in sourceGraph.connections.Where(c=>c.fromRoom==room.RoomId))
                    if(!graph.connections.Any(c=>c.fromRoom==old.fromRoom&&c.toRoom==old.toRoom&&c.bidirectional==old.bidirectional&&
                        c.fromPort==plan.Keys[old.fromPort]&&c.toPort==plans.Single(p=>p.Room.RoomId==c.toRoom).Keys[old.toPort]))throw new InvalidOperationException("Connection mapping mismatch.");
            }
            int presets=0;
            foreach(string path in Paths<WindwardRoomTrial>(Root))
            {
                var trial=AssetDatabase.LoadAssetAtPath<WindwardRoomTrial>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));if(trial.graph!=graph)throw new InvalidOperationException("Source graph reference remains.");
                using var captured=trial.Capture();captured.Graph.Validate();foreach(var n in captured.Graph.nodes)captured.ValidateContentUnchanged(n.room);presets++;
            }
            var active=SceneManager.GetActiveScene();
            try
            {
                foreach(string name in new[]{"ForestWestHost","ForestWestBuildBoot"})
                {
                    var scene=EditorSceneManager.OpenScene(Root+"/"+name+".unity",OpenSceneMode.Additive);
                    try{foreach(var c in scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Component>(true)).Where(c=>c!=null))Remap(c);if(scene.isDirty)EditorSceneManager.SaveScene(scene);}
                    finally{EditorSceneManager.CloseScene(scene,true);}
                }
            }
            finally{if(active.IsValid()&&active.isLoaded)SceneManager.SetActiveScene(active);}
            var receipt=new{source=Source,target=Root,nodes=graph.nodes.Length,connections=graph.connections.Length,presets,
                rooms=plans.Select(p=>new{p.Room.RoomId,p.Room.name,size=new[]{p.Size.x,p.Size.y},slots=graph.Room(p.Room.RoomId).Ports.Length,spans=graph.Room(p.Room.RoomId).EdgeSpans,mapping=p.Moves}).ToArray(),
                status="Source-derived mapping, physical interface values and frozen presets verified; revised runtime/build still pending."};
            Write("migration-verified.json",receipt);return new{nodes=graph.nodes.Length,presets,connections=graph.connections.Length};
        }
    }
}
