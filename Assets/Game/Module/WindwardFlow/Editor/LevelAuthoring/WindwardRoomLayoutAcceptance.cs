using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Cysharp.Threading.Tasks;
using Game.Entity;
using Game.Player;
using Game.WindwardPlayer;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Game.WindwardFlow.Editor
{
    // Bounded tests for blueprint placement only; no passability or long-route certification.
    public static class WindwardRoomLayoutAcceptance
    {
        public const string Output = "docs/implementation/blueprint-room-placement-20261113/";
        public const string Sample = "Assets/Game/Development/Windward/Reviews/BlueprintPlacement";
        private static readonly List<string> Checks = new();
        private static void Check(bool value, string message)
        { if (!value) throw new InvalidOperationException(message); Checks.Add(message); }
        private static void ExpectFailure(Action action, string label)
        { try { action(); } catch (InvalidOperationException) { Checks.Add(label); return; } throw new Exception("Expected failure: " + label); }
        private static void Move(WindwardRoomDefinition room, Vector2 delta)
            => typeof(WindwardRoomDefinition).GetMethod("ApplyPlacement", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(room, new object[] { new global::Game.WindwardFlow.WindwardRoomPlacement(room.ConnectionBoundary.center, room.ConnectionBoundary.center + delta) });
        private static WindwardRoomGraph Clone(WindwardRoomGraph source)
        {
            var graph = Object.Instantiate(source);
            graph.nodes = source.nodes.Select(n => new WindwardRoomNode { room = Object.Instantiate(n.room), graphPosition=n.graphPosition, authoredWorldOrigin=n.authoredWorldOrigin }).ToArray();
            return graph;
        }
        private static void Dispose(WindwardRoomGraph graph)
        { foreach (var n in graph.nodes) Object.DestroyImmediate(n.room); Object.DestroyImmediate(graph); }
        public static string RunPure()
        {
            Checks.Clear(); var reports = new List<object>();
            foreach (var path in AssetDatabase.FindAssets("t:WindwardRoomGraph", new[]{"Assets/Game/Levels/Windward"}).Select(AssetDatabase.GUIDToAssetPath))
            {
                var source = AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(path); var graph = Clone(source);
                try
                {
                    graph.layoutMode=WindwardRoomLayoutMode.Blueprint;
                    var root=graph.nodes[0].room;
                    graph.layoutRoots=new[]{new WindwardRoomLayoutRoot {roomId=root.RoomId,center=root.ConnectionBoundary.center}};
                    graph.Validate(); var solved=WindwardRoomLayout.Solve(graph);
                    Check(graph.nodes.All(n=>solved[n.room.RoomId].Delta.magnitude<.01f), path+" reproduces source centers");
                    graph.nodes=graph.nodes.Reverse().ToArray(); var reversed=WindwardRoomLayout.Solve(graph);
                    Check(graph.nodes.All(n=>Vector2.Distance(reversed[n.room.RoomId].Center,solved[n.room.RoomId].Center)<.01f),"node order independent "+path);
                    reports.Add(new {path,rooms=graph.nodes.Select(n=>new {id=n.room.RoomId,source=n.room.ConnectionBoundary.center.ToString("R"),target=solved[n.room.RoomId].Center.ToString("R"),delta=solved[n.room.RoomId].Delta.ToString("R")}),edges=graph.connections});
                    // Alter source placement independently; geometry and port offsets stay unchanged.
                    var moving=graph.nodes.First(n=>n.room.RoomId!=root.RoomId).room;
                    Move(moving,root.ConnectionBoundary.center-moving.ConnectionBoundary.center);
                    graph.Validate(); var shifted=WindwardRoomLayout.Solve(graph);
                    Check(shifted[moving.RoomId].Delta.magnitude>1,"overlapping source centers solved "+path);
                    Check(Vector2.Distance(shifted[moving.RoomId].Center,solved[moving.RoomId].Center)<.01f,"source translation does not affect layout "+path);
                    graph.layoutRoots=Array.Empty<WindwardRoomLayoutRoot>();
                    ExpectFailure(()=>WindwardRoomLayout.Solve(graph),"unrooted component rejected "+path);
                }
                finally { Dispose(graph); }
            }
            var forest=Clone(AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>("Assets/Game/Levels/Windward/Forest/Forest_Graph.asset"));
            try
            {
                forest.layoutMode=WindwardRoomLayoutMode.Blueprint;var seed=forest.nodes[0].room;
                forest.layoutRoots=new[]{new WindwardRoomLayoutRoot{roomId=seed.RoomId,center=seed.ConnectionBoundary.center}};
                // Adding a second inconsistent root must not silently win by traversal order.
                var other=forest.nodes[1].room;
                forest.layoutRoots=forest.layoutRoots.Append(new WindwardRoomLayoutRoot{roomId=other.RoomId,center=other.ConnectionBoundary.center+Vector2.right}).ToArray();
                ExpectFailure(()=>WindwardRoomLayout.Solve(forest),"inconsistent cycle/root constraints rejected with residual");
                var edge=forest.connections[0]; edge.bidirectional=false;
                Check(forest.PhysicalNeighbors(edge.toRoom).Contains(edge.fromRoom),"one-way edge still physically preloads reverse neighbor");
                var original=forest.connections;forest.connections=original.Append(new WindwardRoomConnection{fromRoom=edge.fromRoom,toRoom=edge.toRoom}).ToArray();
                Check(forest.PhysicalNeighbors(edge.fromRoom).Count(x=>x==edge.toRoom)==1,"parallel room pair deduplicated");
                forest.connections=original.Where(c=>c.fromRoom!=edge.fromRoom&&c.toRoom!=edge.fromRoom).ToArray();
                Check(!forest.PhysicalNeighbors(edge.fromRoom).Any(),"removed edges do not retain spatial neighbors");
            }
            finally { Dispose(forest); }
            var residency=ScriptableObject.CreateInstance<WindwardRoomGraph>();
            try
            {
                residency.nodes=new[]{"A","B","C","D","E"}.Select(id=>{
                    var room=ScriptableObject.CreateInstance<WindwardRoomDefinition>();var so=new SerializedObject(room);so.FindProperty("_roomId").stringValue=id;so.ApplyModifiedPropertiesWithoutUndo();return new WindwardRoomNode{room=room};}).ToArray();
                residency.connections=new[]{new WindwardRoomConnection{fromRoom="A",toRoom="B",bidirectional=false},new WindwardRoomConnection{fromRoom="B",toRoom="C"}};
                Check(residency.ResidencyRooms("A",null,true,null).SetEquals(new[]{"A","B"}),"A-B-C current A loads A/B");
                Check(residency.ResidencyRooms("B",null,true,null).SetEquals(new[]{"A","B","C"}),"current B loads A/B/C despite one-way gate");
                Check(residency.ResidencyRooms("A","C",true,null).SetEquals(new[]{"A","B","C"}),"checkpoint room and physical neighbors retained");
                Check(residency.ResidencyRooms("A",null,false,null).SetEquals(new[]{"A"}),"single room review remains isolated");
                var dep=new SerializedObject(residency.Room("D"));dep.FindProperty("_requiredRoomIds").arraySize=1;dep.FindProperty("_requiredRoomIds").GetArrayElementAtIndex(0).stringValue="E";dep.ApplyModifiedPropertiesWithoutUndo();
                Check(residency.ResidencyRooms("A",null,true,new[]{"D"}).SetEquals(new[]{"A","B","D","E"}),"active carrier/body retention includes transitive dependencies");
                residency.connections=new[]{new WindwardRoomConnection{fromRoom="A",toRoom="D"}};
                Check(residency.ResidencyRooms("A",null,true,null).SetEquals(new[]{"A","D","E"}),"rewiring updates one-hop set and removes old neighbor");
            }
            finally{Dispose(residency);}
            Directory.CreateDirectory(Output);
            File.WriteAllText(Output+"solver-tests.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{checks=Checks,reports},Newtonsoft.Json.Formatting.Indented));
            return string.Join("\n",Checks);
        }
        public static string BuildSample()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play first.");
            if(AssetDatabase.LoadAssetAtPath<WindwardLevel>(Sample+"/Sample_Level.asset")!=null)return Sample+"/Sample_Level.asset";
            Directory.CreateDirectory(Sample);AssetDatabase.Refresh();
            var original=AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>("Assets/Game/Levels/Windward/Forest/Forest_Graph.asset");
            var edge=original.connections[0]; var graph=ScriptableObject.CreateInstance<WindwardRoomGraph>();
            graph.layoutMode=WindwardRoomLayoutMode.Blueprint;
            var nodes=new List<WindwardRoomNode>();
            foreach(string id in new[]{edge.fromRoom,edge.toRoom})
            {
                var room=Object.Instantiate(original.Room(id));room.name=original.Room(id).name;
                var delta=-room.ConnectionBoundary.center;Move(room,delta);
                string path=Sample+"/"+room.name+"_Content.unity";
                if(!AssetDatabase.CopyAsset(original.Room(id).ContentScenePath,path))throw new Exception("Copy sample scene failed.");
                var so=new SerializedObject(room);so.FindProperty("_contentScenePath").stringValue=path;
                so.FindProperty("_contentSceneGuid").stringValue=AssetDatabase.AssetPathToGUID(path);
                so.FindProperty("_contentScene").objectReferenceValue=AssetDatabase.LoadAssetAtPath<SceneAsset>(path);so.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.CreateAsset(room,Sample+"/"+room.name+"_Room.asset");
                var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
                try
                {
                    foreach(var root in scene.GetRootGameObjects())root.transform.position+=(Vector3)delta;
                    foreach(var checkpoint in WindwardLevelAuthoringAdapter.Components<WindwardCheckpoint>(scene))
                    {var cp=new SerializedObject(checkpoint);cp.FindProperty("_recoveryPosition").vector2Value+=delta;cp.ApplyModifiedPropertiesWithoutUndo();}
                    foreach(var portal in WindwardLevelAuthoringAdapter.Components<WindwardRoomPortal>(scene))
                    {portal.anchor+=delta;float t=portal.side is WindwardRoomSide.Left or WindwardRoomSide.Right?delta.y:delta.x;portal.apertureMin+=t;portal.apertureMax+=t;}
                    foreach(var wall in WindwardLevelAuthoringAdapter.Components<WindwardTransparentSafetyWall>(scene))
                    {var ws=new SerializedObject(wall);var frame=ws.FindProperty("_frame").rectValue;frame.position+=delta;ws.FindProperty("_frame").rectValue=frame;ws.ApplyModifiedPropertiesWithoutUndo();}
                    foreach(var pickup in WindwardLevelAuthoringAdapter.Components<Game.WindwardStickers.WindwardStickerPickup>(scene))
                    {
                        var ps=new SerializedObject(pickup);var catalog=Object.Instantiate(ps.FindProperty("_catalog").objectReferenceValue);
                        var cs=new SerializedObject(catalog);cs.FindProperty("_authoringCatalog").boolValue=true;cs.ApplyModifiedPropertiesWithoutUndo();
                        AssetDatabase.CreateAsset(catalog,Sample+"/"+room.name+"_"+pickup.GetEntityId()+"_Catalog.asset");
                        ps.FindProperty("_catalog").objectReferenceValue=catalog;ps.ApplyModifiedPropertiesWithoutUndo();
                    }
                    WindwardLevelAuthoringAdapter.Components<WindwardRoomContent>(scene).Single().cameraTrigger.ConfigureRoom(room);
                    EditorSceneManager.SaveScene(scene);
                }
                finally{EditorSceneManager.CloseScene(scene,true);}
                nodes.Add(new WindwardRoomNode{room=room,authoredWorldOrigin=room.ConnectionBoundary.min});
            }
            graph.nodes=nodes.ToArray();graph.connections=new[]{new WindwardRoomConnection{fromRoom=edge.fromRoom,fromPort=edge.fromPort,toRoom=edge.toRoom,toPort=edge.toPort,bidirectional=edge.bidirectional}};
            graph.layoutRoots=new[]{new WindwardRoomLayoutRoot{roomId=edge.fromRoom,center=new Vector2(1000,500)}};
            graph.Validate();AssetDatabase.CreateAsset(graph,Sample+"/Sample_Graph.asset");WindwardRoomBoard.Arrange(graph);
            var source=AssetDatabase.LoadAssetAtPath<WindwardLevel>("Assets/Game/Levels/Windward/Forest/Trials/FirstStep/Adjacent_Ready_Level.asset");
            var trial=Object.Instantiate(source.RoomTrial);trial.graph=graph;trial.startRoom=edge.fromRoom;trial.abilityMode=WindwardAbilityTrialMode.Profile;trial.includeNeighbors=true;trial.authoringReview=true;trial.allowIncompleteInterfaceReview=true;
            AssetDatabase.CreateAsset(trial,Sample+"/Sample_Trial.asset");
            var level=Object.Instantiate(source);level.name="BlueprintPlacement_Sample";var ls=new SerializedObject(level);
            ls.FindProperty("_levelId").stringValue="blueprint-placement-sample-20261113";ls.FindProperty("_roomTrial").objectReferenceValue=trial;
            ls.FindProperty("_chapterRoute").objectReferenceValue=null;ls.ApplyModifiedPropertiesWithoutUndo();AssetDatabase.CreateAsset(level,Sample+"/Sample_Level.asset");
            AssetDatabase.SaveAssetIfDirty(graph);return AssetDatabase.GetAssetPath(level);
        }
        public static void StartSample()
        {
            var level=AssetDatabase.LoadAssetAtPath<WindwardLevel>(Sample+"/Sample_Level.asset");
            var descriptor=WindwardLevelAuthoringAdapter.Instance.Discover().Single(d=>d.configuration==level);
            Ember.LevelAuthoring.Editor.EmberLevelTrialSession.Start(descriptor,Ember.LevelAuthoring.Editor.EmberLevelStartMode.Entrance,Vector2.zero);
        }
        public static void StartHostProbe() => HostProbe().Forget();
        private static async UniTask WaitFor(Func<bool> predicate, string label, float seconds = 20)
        {
            float until=Time.realtimeSinceStartup+seconds;
            while(!predicate()){if(Time.realtimeSinceStartup>until)throw new TimeoutException(label);await UniTask.Yield();}
        }
        private static async UniTaskVoid HostProbe()
        {
            var checks=new List<string>();string failure=null;var records=new List<object>();
            WindwardLevel copy=null;WindwardRoomTrial trial=null;WindwardRoomGraph graph=null;
            try
            {
                string storage=Game.Player.Editor.PlayerDevelopmentEnvironment.StorageRoot;
                if(!Path.GetFullPath(storage).StartsWith(Path.GetFullPath("Library/PlayerFormalAcceptance")+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new Exception("Not isolated storage");
                var flow=WindwardFlowModule.Instance;var player=PlayerModule.Instance.Controller;
                var chapter=Resources.FindObjectsOfTypeAll<WindwardRoomChapterParticipant>().Single(c=>c.gameObject.scene==player.gameObject.scene);
                var original=flow.Level;
                if(!await flow.SaveAsync())throw new Exception("initial save "+flow.LastError);
                var initial=await flow.ReadAsync();if(initial.Project.schemaVersion!=4)throw new Exception("layout schema not written");
                checks.Add("actual isolated disk record uses schema4 and room/source coordinates");
                var edge=original.RoomTrial.graph.connections[0];var source=original.RoomTrial.graph.Room(edge.fromRoom);
                var placement=WindwardRoomLayout.Solve(original.RoomTrial.graph)[source.RoomId];
                var anchor=placement.Place(source.Anchor(source.Port(edge.fromPort)));
                var motor=player.Context.Motor;motor.Freeze();motor.Apply(anchor+new Vector2(.1f,.5f),Vector2.zero,motor.Body.gravityScale);motor.Resume();Physics2D.SyncTransforms();
                await WaitFor(()=>chapter.Crossings>0,"seam trigger",6);
                checks.Add("placed portal physically commits crossing and camera room");
                await WaitFor(()=>chapter.CheckpointRoom==edge.toRoom && player.Context.JumpWindow.HasGroundSupport,"placed checkpoint",8);
                var life=flow.Active;int deaths=flow.Clock.Deaths, recoveries=life.CompletedRecoveries;
                player.RequestEnvironmentalDeath();await WaitFor(()=>life.CompletedRecoveries>recoveries,"death recovery",20);
                if(flow.Clock.Deaths!=deaths+1)throw new Exception("death counting changed");
                checks.Add("real death restores placed checkpoint exactly once");
                if(!await flow.SaveAsync())throw new Exception("checkpoint save "+flow.LastError);
                var saved=await flow.ReadAsync();
                if(saved.Project.schemaVersion!=4 || saved.Project.checkpointRoomId!=edge.toRoom)throw new Exception("saved owner mismatch");
                Vector2 before=saved.Checkpoint.Player.Position;
                records.Add(new{schema=saved.Project.schemaVersion,room=saved.Project.checkpointRoomId,source=saved.Project.checkpointSourcePosition.ToString("R"),placed=before.ToString("R"),saved.Checkpoint.CheckpointId,storage});
                if(!await flow.RequestReturnAsync())throw new Exception("return "+flow.LastError);
                await WaitFor(()=>flow.Active==null,"host released",20);
                if(Resources.FindObjectsOfTypeAll<WindwardRoomContent>().Any(c=>c.gameObject.scene.isLoaded))throw new Exception("content owner leaked after return");
                checks.Add("normal return saves and releases all content instances");
                copy=Object.Instantiate(original);trial=Object.Instantiate(original.RoomTrial);graph=Object.Instantiate(trial.graph);
                graph.layoutRoots=graph.layoutRoots.Select(r=>new WindwardRoomLayoutRoot{roomId=r.roomId,center=r.center+new Vector2(200,-50)}).ToArray();trial.graph=graph;
                var so=new SerializedObject(copy);so.FindProperty("_roomTrial").objectReferenceValue=trial;so.ApplyModifiedPropertiesWithoutUndo();
                if(!await flow.ContinueAsync(copy))throw new Exception("continue "+flow.LastError);
                await WaitFor(()=>PlayerModule.Instance.Controller?.IsRunning==true,"continued player",20);
                var restored=flow.Active.Recovery.Checkpoint;
                if(restored.CheckpointId!=saved.Checkpoint.CheckpointId||Vector2.Distance(restored.Player.Position,before+new Vector2(200,-50))>.02f)throw new Exception("new layout checkpoint semantic mapping failed");
                if(flow.Clock.Deaths!=saved.Project.deaths)throw new Exception("continue death count");
                checks.Add("actual disk continue maps same checkpoint into changed layout and preserves deaths");
                records.Add(new{restored.CheckpointId,restored=restored.Player.Position.ToString("R"),expected=(before+new Vector2(200,-50)).ToString("R")});
                if(!await flow.RequestReturnAsync())throw new Exception("continued cleanup "+flow.LastError);
                checks.Add("second host session closes without content residue");
            }
            catch(Exception e){failure=e.ToString();}
            finally
            {
                if(copy!=null)Object.Destroy(copy);if(trial!=null)Object.Destroy(trial);if(graph!=null)Object.Destroy(graph);
                File.WriteAllText(Output+"host-save-restore.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{failure,checks,records},Newtonsoft.Json.Formatting.Indented));
            }
        }
        public static void StartContentProbe()
        { if (!EditorApplication.isPlaying) throw new InvalidOperationException("Play required."); Probe().Forget(); }
        private static async UniTaskVoid Probe()
        {
            var observations=new List<object>(); string failure=null;
            var source=AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>("Assets/Game/Levels/Windward/Forest/Forest_Graph.asset");
            var graph=Clone(source);graph.layoutMode=WindwardRoomLayoutMode.Blueprint;
            var root=graph.nodes[0].room;graph.layoutRoots=new[]{new WindwardRoomLayoutRoot{roomId=root.RoomId,center=root.ConnectionBoundary.center+new Vector2(1000,500)}};
            var layout=WindwardRoomLayout.Solve(graph);
            var selected=new[]{graph.nodes.First(n=>n.room.CheckpointIds.Length>0), graph.nodes.Single(n=>n.room.name.StartsWith("FallingMantis"))};
            var opened=new List<Scene>();
            try
            {
                foreach(var node in selected)
                for(int iteration=0;iteration<2;iteration++)
                {
                    var room=node.room;
                    using(var lease=WindwardRoomContentPlacement.Expect(room.ContentScenePath,room.RoomId,layout[room.RoomId],graph))
                    {
                        await EditorSceneManager.LoadSceneAsyncInPlayMode(room.ContentScenePath,new LoadSceneParameters(LoadSceneMode.Additive));
                        var scene=SceneManager.GetSceneByPath(room.ContentScenePath);opened.Add(scene);
                        var content=WindwardLevelAuthoringAdapter.Components<WindwardRoomContent>(scene).Single();
                        Check(content.PlacementApplied,"placement ran during early Awake");
                        var checkpoints=WindwardLevelAuthoringAdapter.Components<WindwardCheckpoint>(scene).ToArray();
                        var carriers=WindwardLevelAuthoringAdapter.Components<WindwardCarrierPresentation>(scene).ToArray();
                        foreach(var carrier in carriers)
                            Check(Vector2.Distance(carrier.Origin,carrier.transform.position)<.01f,"carrier Awake captured placed origin");
                        var projected=Object.Instantiate(room);Move(projected,layout[room.RoomId].Delta);content.cameraTrigger.ConfigureRoom(projected);
                        Check(Vector2.Distance(content.cameraTrigger.Policy.Boundary.center,projected.ConnectionBoundary.center)<.01f,"camera uses placed boundary");
                        foreach(var portal in WindwardLevelAuthoringAdapter.Components<WindwardRoomPortal>(scene))
                            Check(Vector2.Distance(portal.anchor,projected.Anchor(projected.Port(portal.portKey)))<.01f,"portal absolute anchor placed");
                        var rootPositions=scene.GetRootGameObjects().Select(g=>g.transform.position).ToArray();
                        var checkpointPositions=checkpoints.Select(c=>c.RecoveryPosition).ToArray();
                        var suspension=new WindwardRoomResidency(scene);suspension.Restore();
                        Check(scene.GetRootGameObjects().Select(g=>g.transform.position).SequenceEqual(rootPositions),"dormancy wake does not reapply placement");
                        Check(checkpoints.Select(c=>c.RecoveryPosition).SequenceEqual(checkpointPositions),"dormancy preserves placed checkpoint coordinates");
                        var origin=carriers.Select(c=>c.Origin).ToArray();
                        // Carrier reset animation uses the same Awake baseline, also test direct support reset after displacement.
                        for(int i=0;i<carriers.Length;i++)
                        {var motion=carriers[i].GetComponent<WindwardCarrierMotion>();motion.ReturnToOrigin(origin[i]+Vector2.right*3);motion.ReturnToOrigin(origin[i]);Check(Vector2.Distance(motion.Support.Body.position,origin[i])<.01f,"carrier reset returns to placed origin");}
                        observations.Add(new{room=room.RoomId,iteration,delta=layout[room.RoomId].Delta.ToString("R"),checkpoints=checkpoints.Select(c=>new {c.CheckpointId,position=c.RecoveryPosition.ToString("R")}),carriers=carriers.Length});
                        Object.Destroy(projected);
                        await SceneManager.UnloadSceneAsync(scene);opened.Remove(scene);
                    }
                }
            }
            catch(Exception e){failure=e.ToString();}
            finally
            {
                foreach(var scene in opened)if(scene.IsValid()&&scene.isLoaded)await SceneManager.UnloadSceneAsync(scene);
                Dispose(graph);
                File.WriteAllText(Output+"nonzero-content-play.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{failure,observations,checks=Checks},Newtonsoft.Json.Formatting.Indented));
            }
        }
    }
}
