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
    /// <summary>Extends the accepted ten-room sample in a separate twelve-room candidate workspace.</summary>
    public static class WindwardForestHubBuilder
    {
        public const string Root = "Assets/Game/Development/Windward/LevelAuthoring/ForestHub20261029";
        public const string Evidence = "docs/implementation/evidence/stage2-forest-hub-20261029";
        private static readonly string[] Names = { "FirstStep", "BrokenRoad", "JumpMushroom", "MushroomForest", "StandOnMantis", "BounceOtherWay", "StickerBehind", "FlyingMantis", "LonelySticker", "DandelionBounce", "Rest", "Crossroad" };
        private static readonly string[] Blocks = { "forest/572031565/", "forest/1658144489/" };
        private static readonly string[] NewIds = { "wwr-forest-d25d19083cfa2aee", "wwr-forest-ace469229fdc7fa9" };
        private static readonly string[][] Extras = {
            Array.Empty<string>(),
            new[]{"forest/476195035/dandelion-5119023265160500952","forest/1861572191/dandelion-5119023265160500952","forest/84070461/collapsing-platform-2576857570966069325","forest/755032477/collapsing-platform-3726028958213126783","forest-sticker-12"}
        };
        private static IEnumerable<T> Components<T>(Scene s) where T : Component => WindwardLevelAuthoringAdapter.Components<T>(s);
        private static void Text(UnityEngine.Object target, string field, string value)
        { using var so = new SerializedObject(target); so.FindProperty(field).stringValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
        private static void Reference(UnityEngine.Object target, string field, UnityEngine.Object value)
        { using var so = new SerializedObject(target); so.FindProperty(field).objectReferenceValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
        private static bool Belongs(string name, int i) => name.StartsWith(Blocks[i], StringComparison.Ordinal) || Extras[i].Contains(name);
        private static void RequireIdle()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorUtility.scriptCompilationFailed) throw new InvalidOperationException("Compiled idle editor required.");
            for (int i = 0; i < SceneManager.sceneCount; i++) if (SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("Preserve unsaved scenes.");
            var reason = Ember.Core.Editor.EmberProjectSetup.GetTemplateSkillExecutionBlockReason("ember-level-add-mechanism");
            if (reason != null) throw new InvalidOperationException(reason);
        }
        public static string CreateContent()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardForestHubBuilder.CreateContent");

            RequireIdle();
            if (AssetDatabase.IsValidFolder(Root)) throw new InvalidOperationException("Candidate exists; refuse overwrite.");
            var active = SceneManager.GetActiveScene();
            var source = SceneManager.GetSceneByPath("Assets/Game/Levels/Windward/forest.unity"); bool opened = !source.IsValid() || !source.isLoaded;
            if (opened) source = EditorSceneManager.OpenScene("Assets/Game/Levels/Windward/forest.unity", OpenSceneMode.Additive);
            try
            {
                var roots = source.GetRootGameObjects();
                foreach (string name in Extras.SelectMany(x => x)) if (roots.Count(r => r.name == name) != 1) throw new InvalidOperationException("Source root not unique: " + name);
                if (roots.Any(r => Belongs(r.name, 0) && Belongs(r.name, 1))) throw new InvalidOperationException("Duplicate source ownership.");
                AssetDatabase.CreateFolder(Path.GetDirectoryName(Root).Replace('\\', '/'), Path.GetFileName(Root));
                var mapping = new List<object>(); var checkpointMoves = new List<object>();
                for (int i = 0; i < Names.Length; i++)
                {
                    string path = Root + "/" + Names[i] + "_Content.unity";
                    string from = i < 10 ? WindwardForestForkBuilder.Root + "/" + Names[i] + "_Content.unity" : source.path;
                    if (!AssetDatabase.CopyAsset(from, path)) throw new IOException("Content copy failed: " + path);
                    WindwardRoomDefinition room;
                    if (i < 10) room = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardForestForkBuilder.Root + "/" + Names[i] + ".asset")));
                    else
                    {
                        var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                        try
                        {
                            SceneManager.SetActiveScene(scene);
                            foreach (var root in scene.GetRootGameObjects()) if (!Belongs(root.name, i - 10)) UnityEngine.Object.DestroyImmediate(root);
                            var original = Components<WindwardRoomCameraTrigger>(source).Single(t => t.SourceId.StartsWith(Blocks[i - 10], StringComparison.Ordinal) && t.isActiveAndEnabled);
                            var content = new GameObject("WindwardRoomContent").AddComponent<WindwardRoomContent>(); content.roomId = NewIds[i - 10];
                            var camera = UnityEngine.Object.Instantiate(original.Registration.gameObject); camera.name = original.Registration.name;
                            SceneManager.MoveGameObjectToScene(camera, scene); camera.transform.SetParent(content.transform, true);
                            var trigger = UnityEngine.Object.Instantiate(original.gameObject); trigger.name = original.name;
                            SceneManager.MoveGameObjectToScene(trigger, scene); trigger.transform.SetParent(content.transform, true);
                            content.cameraTrigger = trigger.GetComponent<WindwardRoomCameraTrigger>();
                            Reference(content.cameraTrigger, "_owner", null); Reference(content.cameraTrigger, "_registration", camera.GetComponent<Ember.Camera.EmberCameraRegistration>());
                            var confiner=camera.GetComponent<Unity.Cinemachine.CinemachineConfiner2D>();
                            if(confiner!=null){var originalShape=original.Registration.GetComponent<Unity.Cinemachine.CinemachineConfiner2D>().BoundingShape2D;
                                if(originalShape==null)throw new InvalidOperationException("Source follow boundary missing");
                                if(confiner.BoundingShape2D==null||!confiner.BoundingShape2D.transform.IsChildOf(content.transform)){
                                    var shape=UnityEngine.Object.Instantiate(originalShape.gameObject);shape.name=originalShape.name;
                                    SceneManager.MoveGameObjectToScene(shape,scene);shape.transform.SetParent(content.transform,true);confiner.BoundingShape2D=shape.GetComponents<Collider2D>().Single();
                                }
                            }

                            room = ScriptableObject.CreateInstance<WindwardRoomDefinition>(); Text(room, "_roomId", NewIds[i - 10]);
                            Text(room, "_sourceSceneGuid", AssetDatabase.AssetPathToGUID(source.path)); Text(room, "_sourceCameraKey", original.Registration.CameraKey); Text(room, "_legacyLevelId", "forest");
                            Text(room, "_authoringTitle", i == 10 ? "休息处 · Rest" : "岔路长段 · Crossroad");
                            Text(room, "_validationStatus", "独立内容与规范化候选制作；正式运行待验，未评级");
                            Text(room, "_challengeEvidence", i == 10 ? "原秘密墙、检查点及单向平台；安全区由唯一宿主持有，独立路线及恢复待验，未评级。" : "原同一跟随镜头长段、两蒲公英/两塌陷平台/贴纸12/检查点；安全区由唯一宿主持有，挑战依据待实际输入，不评级。");
                            var checkpoints = Components<WindwardCheckpoint>(scene).ToArray();
                            foreach (var cp in checkpoints)
                            {
                                var before = cp.RecoveryPosition;
                                var after = new Vector2(i == 10 ? 207.5f : before.x, i == 10 ? 96.66f : 120.66f);
                                using var cs = new SerializedObject(cp); cs.FindProperty("_recoveryPosition").vector2Value = after; cs.ApplyModifiedPropertiesWithoutUndo();
                                checkpointMoves.Add(new { cp.CheckpointId, before = new[] { before.x, before.y }, after = new[] { after.x, after.y }, triggerMoved = false });
                            }
                            using (var so = new SerializedObject(room))
                            {
                                so.FindProperty("_authoringSize").vector2IntValue = new Vector2Int(1,i == 10 ? 1 : 3);
                                so.FindProperty("_connectionBoundary").rectValue = i == 10 ? new Rect(203, 94.75f, 40, 23) : new Rect(203, 117.75f, 40, 60);
                                var ports = so.FindProperty("_ports"); ports.arraySize = 12; int pindex = 0;
                                foreach (WindwardRoomSide side in Enum.GetValues(typeof(WindwardRoomSide))) for (int slot = 0; slot < 3; slot++)
                                { var p = ports.GetArrayElementAtIndex(pindex++); p.FindPropertyRelative("side").enumValueIndex = (int)side; p.FindPropertyRelative("slot").intValue = slot; p.FindPropertyRelative("enabled").boolValue = false; p.FindPropertyRelative("entrance").boolValue = p.FindPropertyRelative("exit").boolValue = true; p.FindPropertyRelative("triggerSize").vector2Value = new Vector2(1, 3); }
                                var ids = so.FindProperty("_checkpointIds"); ids.arraySize = checkpoints.Length; for (int c = 0; c < checkpoints.Length; c++) ids.GetArrayElementAtIndex(c).stringValue = checkpoints[c].CheckpointId;
                                so.ApplyModifiedPropertiesWithoutUndo();
                            }
                            EditorSceneManager.SaveScene(scene);
                            mapping.Add(new { room.RoomId, path, source = from, roots = scene.GetRootGameObjects().Where(r => r.GetComponent<WindwardRoomContent>() == null).Select(r => r.name).ToArray(), camera = original.SourceId });
                        }
                        finally { EditorSceneManager.CloseScene(scene, true); }
                    }
                    room.name = Names[i]; Text(room, "_contentScenePath", path); Text(room, "_contentSceneGuid", AssetDatabase.AssetPathToGUID(path)); Reference(room, "_contentScene", AssetDatabase.LoadAssetAtPath<SceneAsset>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path)));
                    room.Validate(); AssetDatabase.CreateAsset(room, Root + "/" + Names[i] + ".asset");
                }
                if (!AssetDatabase.CopyAsset(WindwardForestForkBuilder.Root + "/ForestForkHost.unity", Root + "/ForestHubHost.unity")) throw new IOException("Host copy failed.");
                File.WriteAllText(Evidence + "/content-created.json", Newtonsoft.Json.JsonConvert.SerializeObject(new { mapping, checkpointMoves, status = "Content created; wiring/runtime pending" }, Newtonsoft.Json.Formatting.Indented));
                return Root;
            }
            finally { if (opened) EditorSceneManager.CloseScene(source, true); if (active.IsValid() && active.isLoaded) SceneManager.SetActiveScene(active); }
        }
        private static void Span(WindwardRoomDefinition room, WindwardRoomSide side, float min, float max)
        {
            using var so = new SerializedObject(room); var spans = so.FindProperty("_edgeSpans");
            int index = -1;
            for (int i = 0; i < spans.arraySize; i++) if (spans.GetArrayElementAtIndex(i).FindPropertyRelative("side").enumValueIndex == (int)side) { index = i; break; }
            if (index < 0) { index = spans.arraySize; spans.arraySize++; }
            var p = spans.GetArrayElementAtIndex(index); p.FindPropertyRelative("side").enumValueIndex = (int)side; p.FindPropertyRelative("min").floatValue = min; p.FindPropertyRelative("max").floatValue = max; so.ApplyModifiedPropertiesWithoutUndo();
        }
        private static void Port(WindwardRoomDefinition room, WindwardRoomSide side, Vector2 spawn, Vector2 size)
        {
            using var so = new SerializedObject(room); var ports = so.FindProperty("_ports");
            for (int i = 0; i < ports.arraySize; i++)
            {
                var p = ports.GetArrayElementAtIndex(i);
                if (p.FindPropertyRelative("side").enumValueIndex != (int)side || p.FindPropertyRelative("slot").intValue != 1) continue;
                p.FindPropertyRelative("enabled").boolValue = p.FindPropertyRelative("entrance").boolValue = p.FindPropertyRelative("exit").boolValue = true;
                p.FindPropertyRelative("spawn").vector2Value = spawn; p.FindPropertyRelative("triggerSize").vector2Value = size;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        private static object Sync(WindwardRoomDefinition room, int i)
        {
            var scene = EditorSceneManager.OpenScene(room.ContentScenePath, OpenSceneMode.Additive);
            try
            {
                var content = Components<WindwardRoomContent>(scene).Single();
                var box = content.cameraTrigger.GetComponent<BoxCollider2D>(); Physics2D.SyncTransforms(); var before = box.bounds;
                var min = before.min; var max = before.max;
                if(i==9)max.y=94.75f;
                if(i==10){min.y=94.75f;max.y=117.75f;}
                if(i==11)min.y=117.75f;
                box.transform.position = new Vector3((min.x+max.x)/2,(min.y+max.y)/2,box.transform.position.z);
                box.offset=Vector2.zero;box.size=new Vector2(max.x-min.x,max.y-min.y);
                foreach(var port in room.Ports.Where(p=>p.enabled))
                {
                    var portal=Components<WindwardRoomPortal>(scene).SingleOrDefault(p=>p.portKey==port.Key);
                    if(portal==null){portal=new GameObject("Port_"+port.Key.Replace('/','_')).AddComponent<WindwardRoomPortal>();portal.transform.SetParent(content.transform,false);}
                    portal.transform.position=room.Anchor(port);portal.content=content;portal.portKey=port.Key;portal.side=port.side;portal.anchor=room.Anchor(port);
                    portal.GetComponent<BoxCollider2D>().isTrigger=true;portal.GetComponent<BoxCollider2D>().size=port.triggerSize;
                }
                EditorSceneManager.SaveScene(scene);
                return new{path=scene.path,before=new[]{before.min.x,before.min.y,before.max.x,before.max.y},after=new[]{min.x,min.y,max.x,max.y},cameraPoseMoved=false};
            }
            finally{EditorSceneManager.CloseScene(scene,true);}
        }
        private static void NormalizeReturnSeams()
        {
            var backup=".utmp/stage2-forest-hub-20261029/seams-before";
            if(Directory.Exists(backup)||File.Exists(Evidence+"/return-seams.json"))throw new InvalidOperationException("Preserve previous seam normalization.");
            Directory.CreateDirectory(backup);var changes=new List<object>();
            for(int i=10;i<12;i++)
            {
                var path=Root+"/"+Names[i]+"_Content.unity";File.Copy(path,backup+"/"+Names[i]+"_Content.unity");
                var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
                try
                {
                    var mapRoot=i==10?"forest/572031565/tilemap-6271823671007955331":"forest/1658144489/tilemap-4419733978505663982";
                    var map=scene.GetRootGameObjects().Single(r=>r.name==mapRoot).GetComponentsInChildren<UnityEngine.Tilemaps.Tilemap>(true).Single();
                    foreach(var cell in i==10?new[]{new Vector3Int(-18,-11,0),new Vector3Int(-17,-11,0)}:new[]{new Vector3Int(0,-10,0),new Vector3Int(1,-10,0)})
                    {
                        var support=scene.GetRootGameObjects().Single(r=>r.name==mapRoot+"/spawn-"+cell.x+","+cell.y+",0");
                        var tile=map.GetTile(cell);if(tile==null||!support.activeSelf)throw new InvalidOperationException("Unexpected source seam.");
                        var shape=support.GetComponent<BoxCollider2D>();Physics2D.SyncTransforms();
                        changes.Add(new{room=Names[i],root=support.name,cell=new[]{cell.x,cell.y,cell.z},tile=AssetDatabase.GetAssetPath(tile),tileGuid=AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(tile)),beforeActive=true,afterActive=false,worldBounds=new[]{shape.bounds.min.x,shape.bounds.min.y,shape.bounds.max.x,shape.bounds.max.y},gap=i==10?new[]{205,207}:new[]{223,225}});
                        map.SetTile(cell,null);support.SetActive(false);
                    }
                    EditorSceneManager.SaveScene(scene);
                }
                finally{EditorSceneManager.CloseScene(scene,true);}
            }
            File.WriteAllText(Evidence+"/return-seams.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{reason="Original one-way supports cover each entire vertical mouth; reserve two-cell return gaps only in new candidate, retaining checkpoint/safe platforms. Physical reciprocal passage remains unaccepted until runtime.",changes,sourceRootIdentitiesRetained=true},Newtonsoft.Json.Formatting.Indented));
        }
        public static string CreateWiring()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardForestHubBuilder.CreateWiring");

            RequireIdle();
            if(!AssetDatabase.IsValidFolder(Root)||AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root+"/ForestHub_Graph.asset"))!=null)throw new InvalidOperationException("Missing content or existing wiring.");
            var rooms=Names.Select(n=>AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root+"/"+n+".asset"))).ToArray();
            if(rooms.Any(r=>r==null))throw new InvalidOperationException("Incomplete content.");
            NormalizeReturnSeams();
            Span(rooms[9],WindwardRoomSide.Top,205,209);Span(rooms[10],WindwardRoomSide.Bottom,205,209);
            Span(rooms[10],WindwardRoomSide.Top,223,229);Span(rooms[11],WindwardRoomSide.Bottom,223,229);
            Port(rooms[9],WindwardRoomSide.Top,new Vector2(207.5f,86.66f),new Vector2(4,1));
            Port(rooms[10],WindwardRoomSide.Bottom,new Vector2(211.5f,97.66f),new Vector2(4,1));
            Port(rooms[10],WindwardRoomSide.Top,new Vector2(228.5f,113.66f),new Vector2(6,1));
            Port(rooms[11],WindwardRoomSide.Bottom,new Vector2(226,120.66f),new Vector2(6,1));
            Text(rooms[9],"_normalization",new SerializedObject(rooms[9]).FindProperty("_normalization").stringValue+"；本Hub副本新增Top/1(207,94.75)，固定区段x[205,209]，合法出生(207.5,86.66)在原右上支撑；检测上边93→94.75。原内部内容/左口保持，新的上下组合待验。");
            Text(rooms[9],"_validationStatus","十节点限定证据保持；仅本Hub副本Top新口、Rest邻接与新返回方向待验，未评级。");
            Text(rooms[10],"_normalization","原底口x[205,209]→Bottom/1(207,94.75)，出生(211.5,97.66)在原右侧地面并留原挥旗反冲余量；顶口x[223,229]→Top/1(226,117.75)，出生(228.5,113.66)在原上行支撑。检测下沿96→94.75/上沿116→117.75。恢复(207,100.75)→(207.5,96.66)落在保留原平台且位于原安全区；源触发不动。仅清除(-18,-11)/(-17,-11)两Tile并停用对应支撑，回落x[205,207]，其余原内容保持，真实往返待验。");
            Text(rooms[11],"_normalization","原底口x[223,229]→Bottom/1(226,117.75)，出生(226,120.66)在保留原平台/安全区；检测下沿119.000244→117.75。恢复(226,120.75)→(226,120.66)，源触发不动。仅清除(0,-10)/(1,-10)两Tile并停用对应支撑，回落x[223,225]。同一跟随镜头完整60单位高内容保留，以1×3制作版型表达，不拆为多关；其余侧路/顶部尚未接线、未评级。");
            var active=SceneManager.GetActiveScene();var mapping=new List<object>();
            try
            {
                for(int i=9;i<12;i++)
                {
                    rooms[i].Validate();mapping.Add(new{rooms[i].RoomId,scene=Sync(rooms[i],i),ports=rooms[i].Ports.Where(p=>p.enabled).Select(p=>new{p.Key,anchor=new[]{rooms[i].Anchor(p).x,rooms[i].Anchor(p).y},spawn=new[]{p.spawn.x,p.spawn.y},size=new[]{p.triggerSize.x,p.triggerSize.y}}).ToArray(),spans=rooms[i].EdgeSpans});AssetDatabase.SaveAssetIfDirty(rooms[i]);
                }
                var old=AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardForestForkBuilder.Root+"/ForestFork_Graph.asset"));var graph=ScriptableObject.CreateInstance<WindwardRoomGraph>();
                graph.nodes=rooms.Select(r=>new WindwardRoomNode{room=r,authoredWorldOrigin=Vector2.zero}).ToArray();
                graph.connections=old.connections.Select(c=>new WindwardRoomConnection{fromRoom=c.fromRoom,fromPort=c.fromPort,toRoom=c.toRoom,toPort=c.toPort,bidirectional=c.bidirectional}).Concat(new[]{
                    new WindwardRoomConnection{fromRoom=rooms[9].RoomId,fromPort="Top/1",toRoom=rooms[10].RoomId,toPort="Bottom/1"},
                    new WindwardRoomConnection{fromRoom=rooms[10].RoomId,fromPort="Top/1",toRoom=rooms[11].RoomId,toPort="Bottom/1"}}).ToArray();
                graph.Validate();AssetDatabase.CreateAsset(graph,Root+"/ForestHub_Graph.asset");WindwardRoomBoard.Arrange(graph);AssetDatabase.SaveAssetIfDirty(graph);
                var source=AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Levels/Windward/forestLevel.asset"));int count=0;
                for(int i=0;i<rooms.Length;i++)foreach(var port in rooms[i].Ports.Where(p=>p.enabled))foreach(bool neighbors in new[]{false,true})foreach(int state in new[]{0,1,2})
                {
                    string label=Names[i]+"_"+port.side+(neighbors?"_Adjacent":"_Single")+new[]{"_Locked","_Ready","_Spent"}[state];string path=Root+"/"+label;
                    var trial=ScriptableObject.CreateInstance<WindwardRoomTrial>();trial.graph=graph;trial.startRoom=rooms[i].RoomId;trial.startPort=port.Key;trial.includeNeighbors=neighbors;trial.waveUnlocked=state!=0;trial.waveUses=state==1?1:0;trial.initialHealth=source.PlayerConfig.Scheme.Life.Initial;AssetDatabase.CreateAsset(trial,path+"_Trial.asset");
                    var config=UnityEngine.Object.Instantiate(source.PlayerConfig);Text(config,"_scene","ForestHubHost");config.Configure(config.Graph,port.spawn);AssetDatabase.CreateAsset(config,path+"_Config.asset");
                    var level=UnityEngine.Object.Instantiate(source);level.name="森林枢纽 "+label;Text(level,"_levelId","windward-forest-hub-"+label.ToLowerInvariant());Text(level,"_scenePath",Root+"/ForestHubHost.unity");Reference(level,"_playerConfig",config);Reference(level,"_roomTrial",trial);Reference(level,"_next",null);AssetDatabase.CreateAsset(level,path+"_Level.asset");count++;
                }
                File.WriteAllText(Evidence+"/interface-wiring.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{status="Candidate only; reciprocal passage, safe-region timing, long follow-camera route and recovery require runtime acceptance",presets=count,mapping},Newtonsoft.Json.Formatting.Indented));return Root+"/ForestHub_Graph.asset";
            }
            finally{if(active.IsValid()&&active.isLoaded)SceneManager.SetActiveScene(active);}
        }
    }
}
