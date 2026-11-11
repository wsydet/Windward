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
    /// <summary>Extends the accepted fourteen-room sample in a separate sixteen-room candidate workspace.</summary>
    public static class WindwardForestWestBuilder
    {
        public const string Root = "Assets/Game/Development/Windward/LevelAuthoring/ForestWest20261030";
        public const string Evidence = "docs/implementation/evidence/stage2-forest-west-20261030";
        private static readonly string[] Names = { "FirstStep", "BrokenRoad", "JumpMushroom", "MushroomForest", "StandOnMantis", "BounceOtherWay", "StickerBehind", "FlyingMantis", "LonelySticker", "DandelionBounce", "Rest", "Crossroad", "BetweenWallDandelion", "PlatformlessJump", "TravelWithMantis", "FallingMantis" };
        private static readonly string[] Blocks = { "forest/1128353692/", "forest/608916339/" };
        private static readonly string[] NewIds = { "wwr-forest-dfbe1907e814fd54", "wwr-forest-27d45be2ec25626f" };
        private static readonly string[][] Extras = {
            new[]{"forest/1682250494/wind-machine-7338410049439587099","forest/31322592/directional-mushroom-7376168520802427316","forest-sticker-11","forest-sticker-1","forest/84680227/danger-9159914072777334422","forest/955509248/danger-9159914072777334422","forest/1706781410/danger-9159914072777334422"},
            new[]{"forest/432494100/dandelion-5119023265160500952","forest/645529785/dandelion-5119023265160500952","forest/916617620/dandelion-5119023265160500952","forest/1851599756/wind-machine-7338410049439587099","forest/61974402/directional-mushroom-9037270167134032688","forest-sticker-9","forest/154086438/danger-9159914072777334422","forest/485134522/danger-9159914072777334422","forest/1090900452/danger-9159914072777334422","forest/1817493789/danger-9159914072777334422"}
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
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardForestWestBuilder.CreateContent");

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
                    string from = i < 14 ? WindwardForestJunctionBuilder.Root + "/" + Names[i] + "_Content.unity" : source.path;
                    if (!AssetDatabase.CopyAsset(from, path)) throw new IOException("Content copy failed: " + path);
                    WindwardRoomDefinition room;
                    if (i < 14) room = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardForestJunctionBuilder.Root + "/" + Names[i] + ".asset")));
                    else
                    {
                        var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                        try
                        {
                            SceneManager.SetActiveScene(scene);
                            foreach (var root in scene.GetRootGameObjects()) if (!Belongs(root.name, i - 14)) UnityEngine.Object.DestroyImmediate(root);
                            var original = Components<WindwardRoomCameraTrigger>(source).Single(t => t.SourceId.StartsWith(Blocks[i - 14], StringComparison.Ordinal) && t.isActiveAndEnabled);
                            var content = new GameObject("WindwardRoomContent").AddComponent<WindwardRoomContent>(); content.roomId = NewIds[i - 14];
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

                            room = ScriptableObject.CreateInstance<WindwardRoomDefinition>(); Text(room, "_roomId", NewIds[i - 14]);
                            Text(room, "_sourceSceneGuid", AssetDatabase.AssetPathToGUID(source.path)); Text(room, "_sourceCameraKey", original.Registration.CameraKey); Text(room, "_legacyLevelId", "forest");
                            Text(room, "_authoringTitle", i == 14 ? "螳螂同行 · Travel with Mantis" : "下落螳螂 · Falling Mantis");
                            Text(room, "_validationStatus", "独立内容与规范化候选制作；正式运行待验，未评级");
                            Text(room, "_challengeEvidence", i == 14 ? "原螳螂承载/风响应、上弹蘑菇、三危险区、检查点、贴纸1/11及秘密墙保持；独立通行、恢复和连续路线待验，未评级。" : "原下落螳螂、三蒲公英、方向蘑菇、四危险区、检查点、贴纸9及秘密墙保持；独立通行、恢复和连续路线待验，未评级。");
                            var checkpoints = Components<WindwardCheckpoint>(scene).ToArray();
                            foreach (var cp in checkpoints)
                            {
                                var before = cp.RecoveryPosition;
                                var after = new Vector2(before.x, i == 14 ? 134.66f : 166.66f);
                                using var cs = new SerializedObject(cp); cs.FindProperty("_recoveryPosition").vector2Value = after; cs.ApplyModifiedPropertiesWithoutUndo();
                                checkpointMoves.Add(new { cp.CheckpointId, before = new[] { before.x, before.y }, after = new[] { after.x, after.y }, triggerMoved = false });
                            }
                            using (var so = new SerializedObject(room))
                            {
                                so.FindProperty("_authoringSize").vector2IntValue = new Vector2Int(1,1);
                                so.FindProperty("_connectionBoundary").rectValue = i == 14 ? new Rect(163, 128.75f, 40, 24) : new Rect(163, 152.75f, 40, 23);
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
                if (!AssetDatabase.CopyAsset(WindwardForestJunctionBuilder.Root + "/ForestJunctionHost.unity", Root + "/ForestWestHost.unity")) throw new IOException("Host copy failed.");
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
        private static void Port(WindwardRoomDefinition room, WindwardRoomSide side, Vector2 spawn, Vector2 size, int slot = 1)
        {
            using var so = new SerializedObject(room); var ports = so.FindProperty("_ports");
            for (int i = 0; i < ports.arraySize; i++)
            {
                var p = ports.GetArrayElementAtIndex(i);
                if (p.FindPropertyRelative("side").enumValueIndex != (int)side || p.FindPropertyRelative("slot").intValue != slot) continue;
                p.FindPropertyRelative("enabled").boolValue = p.FindPropertyRelative("entrance").boolValue = p.FindPropertyRelative("exit").boolValue = true;
                p.FindPropertyRelative("spawn").vector2Value = spawn; p.FindPropertyRelative("triggerSize").vector2Value = size;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        private static object Sync(WindwardRoomDefinition room, int index)
        {
            var scene=EditorSceneManager.OpenScene(room.ContentScenePath,OpenSceneMode.Additive);
            try{
                // West R2 upper wood seam: only these new copied support colliders.
                if(index==11)foreach(string id in new[]{"forest/1658144489/tilemap-4419733978505663982/spawn--18,38,0","forest/1658144489/tilemap-4419733978505663982/spawn--17,38,0"}){
                    var support=scene.GetRootGameObjects().Single(g=>g.name==id).GetComponent<BoxCollider2D>();Physics2D.SyncTransforms();
                    float top=support.bounds.max.y;if(Mathf.Abs(top-167.75f)<.0001f)support.offset+=Vector2.up*.03f;
                    else if(Mathf.Abs(top-167.78f)>.0001f)throw new InvalidOperationException("Unexpected upper wood support source");
                }
                var content=Components<WindwardRoomContent>(scene).Single();var box=content.cameraTrigger.GetComponent<BoxCollider2D>();Physics2D.SyncTransforms();var before=box.bounds;var min=before.min;var max=before.max;
                if(index==11)min.x=203;else max.x=203;
                box.transform.position=new Vector3((min.x+max.x)/2,(min.y+max.y)/2,box.transform.position.z);box.offset=Vector2.zero;box.size=new Vector2(max.x-min.x,max.y-min.y);
                foreach(var port in room.Ports.Where(p=>p.enabled)){
                    var portal=Components<WindwardRoomPortal>(scene).SingleOrDefault(p=>p.portKey==port.Key);
                    if(portal==null){portal=new GameObject("Port_"+port.Key.Replace('/','_')).AddComponent<WindwardRoomPortal>();portal.transform.SetParent(content.transform,false);}
                    portal.transform.position=room.Anchor(port);portal.content=content;portal.portKey=port.Key;portal.side=port.side;portal.anchor=room.Anchor(port);portal.GetComponent<BoxCollider2D>().isTrigger=true;portal.GetComponent<BoxCollider2D>().size=port.triggerSize;
                }
                EditorSceneManager.SaveScene(scene);return new{path=scene.path,before=new[]{before.min.x,before.min.y,before.max.x,before.max.y},after=new[]{min.x,min.y,max.x,max.y},cameraPoseMoved=false};
            }finally{EditorSceneManager.CloseScene(scene,true);}
        }
        public static string CreateWiring()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardForestWestBuilder.CreateWiring");

            RequireIdle();
            if(!AssetDatabase.IsValidFolder(Root)||AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root+"/ForestWest_Graph.asset"))!=null)throw new InvalidOperationException("Missing content or existing wiring.");
            var rooms=Names.Select(n=>AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root+"/"+n+".asset"))).ToArray();if(rooms.Any(r=>r==null))throw new InvalidOperationException("Incomplete content.");
            Span(rooms[11],WindwardRoomSide.Left,127.75f,175.75f);
            Span(rooms[14],WindwardRoomSide.Right,132.75f,138.75f);Span(rooms[15],WindwardRoomSide.Right,164.75f,170.75f);
            Port(rooms[11],WindwardRoomSide.Left,new Vector2(208.5f,136.66f),new Vector2(1,6),2);
            Port(rooms[11],WindwardRoomSide.Left,new Vector2(206.9f,168.69f),new Vector2(1,6),0);
            Port(rooms[14],WindwardRoomSide.Right,new Vector2(201f,134.66f),new Vector2(1,6));
            Port(rooms[15],WindwardRoomSide.Right,new Vector2(202f,168.66f),new Vector2(1,6));
            Text(rooms[11],"_normalization",new SerializedObject(rooms[11]).FindProperty("_normalization").stringValue+"；本West副本新增左侧固定区段y[127.75,175.75]：Left/2(203,135.75)接Travel，Left/0(203,167.75)接Falling；出生(208.5,136.66)/(206.9,168.69)。检测左边203.75到203，原底口/右口/地图/检查点/跟随镜头保持；两原上口木支撑BoxCollider.offset.y+0.03(顶167.75到167.78)，根位置/Prefab/单向关系不动；新往返及自身恢复待验。");
            Text(rooms[11],"_validationStatus","十四节点已通过范围保持；本West两个新左口、邻接和原Crossroad自身死亡恢复待验，未评级。");
            Text(rooms[14],"_normalization","原右口地面133.75，实际走廊对接x203；Right/1锚点(203,135.75)，固定区段y[132.75,138.75]，6高检测。原右地面出生(201,134.66)；恢复(201,135.25)到(201,134.66)，检查点触发区不动。镜头检测右边202.25到203。原内部地图/载具/危险区保持，其他出入口尚未登记，通行待验。");
            Text(rooms[15],"_normalization","原右口原地形/生成木支撑顶167.75；Right/1锚点(203,167.75)，固定区段y[164.75,170.75]，6高检测。出生(202,168.66)；恢复(193,167)到(193,166.66)，触发区不动。镜头检测右边202.25到203。原内部地图/载具/危险区保持，其他出入口尚未登记，通行待验。");
            var active=SceneManager.GetActiveScene();var mapping=new List<object>();
            try{
                foreach(int i in new[]{11,14,15}){rooms[i].Validate();mapping.Add(new{rooms[i].RoomId,scene=Sync(rooms[i],i),ports=rooms[i].Ports.Where(p=>p.enabled).Select(p=>new{p.Key,anchor=new[]{rooms[i].Anchor(p).x,rooms[i].Anchor(p).y},spawn=new[]{p.spawn.x,p.spawn.y},size=new[]{p.triggerSize.x,p.triggerSize.y}}).ToArray(),spans=rooms[i].EdgeSpans});AssetDatabase.SaveAssetIfDirty(rooms[i]);}
                var old=AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardForestJunctionBuilder.Root+"/ForestJunction_Graph.asset"));var graph=ScriptableObject.CreateInstance<WindwardRoomGraph>();graph.nodes=rooms.Select(r=>new WindwardRoomNode{room=r,authoredWorldOrigin=Vector2.zero}).ToArray();
                graph.connections=old.connections.Select(c=>new WindwardRoomConnection{fromRoom=c.fromRoom,fromPort=c.fromPort,toRoom=c.toRoom,toPort=c.toPort,bidirectional=c.bidirectional}).Concat(new[]{new WindwardRoomConnection{fromRoom=rooms[11].RoomId,fromPort="Left/2",toRoom=rooms[14].RoomId,toPort="Right/1"},new WindwardRoomConnection{fromRoom=rooms[11].RoomId,fromPort="Left/0",toRoom=rooms[15].RoomId,toPort="Right/1"}}).ToArray();graph.Validate();AssetDatabase.CreateAsset(graph,Root+"/ForestWest_Graph.asset");WindwardRoomBoard.Arrange(graph);AssetDatabase.SaveAssetIfDirty(graph);
                var source=AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Levels/Windward/forestLevel.asset"));int count=0;
                for(int i=0;i<rooms.Length;i++)foreach(var port in rooms[i].Ports.Where(p=>p.enabled))foreach(bool neighbors in new[]{false,true})foreach(int state in new[]{0,1,2}){
                    string portLabel=port.side.ToString()+(port.slot==1?"":"Slot"+port.slot);string label=Names[i]+"_"+portLabel+(neighbors?"_Adjacent":"_Single")+new[]{"_Locked","_Ready","_Spent"}[state];string path=Root+"/"+label;
                    var trial=ScriptableObject.CreateInstance<WindwardRoomTrial>();trial.graph=graph;trial.startRoom=rooms[i].RoomId;trial.startPort=port.Key;trial.includeNeighbors=neighbors;trial.waveUnlocked=state!=0;trial.waveUses=state==1?1:0;trial.initialHealth=source.PlayerConfig.Scheme.Life.Initial;AssetDatabase.CreateAsset(trial,path+"_Trial.asset");
                    var config=UnityEngine.Object.Instantiate(source.PlayerConfig);Text(config,"_scene","ForestWestHost");config.Configure(config.Graph,port.spawn);AssetDatabase.CreateAsset(config,path+"_Config.asset");
                    var level=UnityEngine.Object.Instantiate(source);level.name="森林西侧载具 "+label;Text(level,"_levelId","windward-forest-west-"+label.ToLowerInvariant());Text(level,"_scenePath",Root+"/ForestWestHost.unity");Reference(level,"_playerConfig",config);Reference(level,"_roomTrial",trial);Reference(level,"_next",null);AssetDatabase.CreateAsset(level,path+"_Level.asset");count++;
                }
                File.WriteAllText(Evidence+"/interface-wiring.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{status="Candidate only; new reciprocal passage, route, original hazard recovery and Player validation pending",presets=count,mapping},Newtonsoft.Json.Formatting.Indented));return Root+"/ForestWest_Graph.asset";
            }finally{if(active.IsValid()&&active.isLoaded)SceneManager.SetActiveScene(active);}
        }
    }
}
