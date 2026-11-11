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
    /// <summary>Extends the accepted twelve-room sample in a separate fourteen-room candidate workspace.</summary>
    public static class WindwardForestJunctionBuilder
    {
        public const string Root = "Assets/Game/Development/Windward/LevelAuthoring/ForestJunction20261029";
        public const string Evidence = "docs/implementation/evidence/stage2-forest-junction-20261029";
        private static readonly string[] Names = { "FirstStep", "BrokenRoad", "JumpMushroom", "MushroomForest", "StandOnMantis", "BounceOtherWay", "StickerBehind", "FlyingMantis", "LonelySticker", "DandelionBounce", "Rest", "Crossroad", "BetweenWallDandelion", "PlatformlessJump" };
        private static readonly string[] Blocks = { "forest/1399359012/", "forest/1778836078/" };
        private static readonly string[] NewIds = { "wwr-forest-76b24395fccdde01", "wwr-forest-f832ece3672dc63f" };
        private static readonly string[][] Extras = {
            new[]{"forest/1547821031/collapsing-platform-3726028958213126783","forest/283921825/dandelion-5119023265160500952","forest/516585867/dandelion-5119023265160500952","forest/555435747/dandelion-5119023265160500952","forest/2032080436/dandelion-5119023265160500952","forest/548690551/directional-mushroom-9037270167134032688","forest/627678824/danger-9159914072777334422","forest/1285957919/danger-9159914072777334422","forest/1539804840/danger-9159914072777334422","forest-sticker-8"},
            new[]{"forest/89930769/collapsing-platform-2576857570966069325","forest/1055567370/collapsing-platform-2576857570966069325","forest/24614580/dandelion-5119023265160500952","forest/1706001060/dandelion-5119023265160500952","forest/1697807787/directional-mushroom-9037270167134032688","forest/1009842111/directional-mushroom-4205716329157744143","forest/738074555/danger-9159914072777334422","forest/1157763275/danger-9159914072777334422","forest/1206357502/danger-9159914072777334422","forest/2125452871/danger-9159914072777334422"}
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
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardForestJunctionBuilder.CreateContent");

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
                    string from = i < 12 ? WindwardForestHubBuilder.Root + "/" + Names[i] + "_Content.unity" : source.path;
                    if (!AssetDatabase.CopyAsset(from, path)) throw new IOException("Content copy failed: " + path);
                    WindwardRoomDefinition room;
                    if (i < 12) room = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardForestHubBuilder.Root + "/" + Names[i] + ".asset")));
                    else
                    {
                        var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                        try
                        {
                            SceneManager.SetActiveScene(scene);
                            foreach (var root in scene.GetRootGameObjects()) if (!Belongs(root.name, i - 12)) UnityEngine.Object.DestroyImmediate(root);
                            var original = Components<WindwardRoomCameraTrigger>(source).Single(t => t.SourceId.StartsWith(Blocks[i - 12], StringComparison.Ordinal) && t.isActiveAndEnabled);
                            var content = new GameObject("WindwardRoomContent").AddComponent<WindwardRoomContent>(); content.roomId = NewIds[i - 12];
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

                            room = ScriptableObject.CreateInstance<WindwardRoomDefinition>(); Text(room, "_roomId", NewIds[i - 12]);
                            Text(room, "_sourceSceneGuid", AssetDatabase.AssetPathToGUID(source.path)); Text(room, "_sourceCameraKey", original.Registration.CameraKey); Text(room, "_legacyLevelId", "forest");
                            Text(room, "_authoringTitle", i == 12 ? "墙间蒲公英 · Between Wall and Dandelion" : "无平台跳跃 · Platformless Jump");
                            Text(room, "_validationStatus", "独立内容与规范化候选制作；正式运行待验，未评级");
                            Text(room, "_challengeEvidence", i == 12 ? "原秘密墙、塌陷平台、四蒲公英、方向蘑菇、贴纸8、三危险区与检查点保持；独立通行/路线/恢复待验，未评级。" : "原两塌陷平台、两蒲公英、两方向蘑菇、四危险区与检查点保持；独立通行/路线/恢复待验，未评级。");
                            var checkpoints = Components<WindwardCheckpoint>(scene).ToArray();
                            foreach (var cp in checkpoints)
                            {
                                var before = cp.RecoveryPosition;
                                var after = new Vector2(before.x, i == 12 ? 120.66f : 147.66f);
                                using var cs = new SerializedObject(cp); cs.FindProperty("_recoveryPosition").vector2Value = after; cs.ApplyModifiedPropertiesWithoutUndo();
                                checkpointMoves.Add(new { cp.CheckpointId, before = new[] { before.x, before.y }, after = new[] { after.x, after.y }, triggerMoved = false });
                            }
                            using (var so = new SerializedObject(room))
                            {
                                so.FindProperty("_authoringSize").vector2IntValue = new Vector2Int(1,1);
                                so.FindProperty("_connectionBoundary").rectValue = i == 12 ? new Rect(243, 113.75f, 40, 24) : new Rect(243, 142.75f, 40, 23);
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
                if (!AssetDatabase.CopyAsset(WindwardForestHubBuilder.Root + "/ForestHubHost.unity", Root + "/ForestJunctionHost.unity")) throw new IOException("Host copy failed.");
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
                var content=Components<WindwardRoomContent>(scene).Single();var box=content.cameraTrigger.GetComponent<BoxCollider2D>();Physics2D.SyncTransforms();var before=box.bounds;var min=before.min;var max=before.max;
                if(index==11)max.x=243;else min.x=243;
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
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardForestJunctionBuilder.CreateWiring");

            RequireIdle();
            if(!AssetDatabase.IsValidFolder(Root)||AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root+"/ForestJunction_Graph.asset"))!=null)throw new InvalidOperationException("Missing content or existing wiring.");
            var rooms=Names.Select(n=>AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root+"/"+n+".asset"))).ToArray();if(rooms.Any(r=>r==null))throw new InvalidOperationException("Incomplete content.");
            Span(rooms[11],WindwardRoomSide.Right,117.75f,153.75f);
            Span(rooms[12],WindwardRoomSide.Left,119.75f,127.75f);Span(rooms[13],WindwardRoomSide.Left,144.75f,150.75f);
            Port(rooms[11],WindwardRoomSide.Right,new Vector2(240.5f,121.66f),new Vector2(1,8),2);
            Port(rooms[11],WindwardRoomSide.Right,new Vector2(240.5f,147.66f),new Vector2(1,6),0);
            Port(rooms[12],WindwardRoomSide.Left,new Vector2(246.75f,120.66f),new Vector2(1,8));
            Port(rooms[13],WindwardRoomSide.Left,new Vector2(249.5f,148.66f),new Vector2(1,6));
            Text(rooms[11],"_normalization",new SerializedObject(rooms[11]).FindProperty("_normalization").stringValue+"；本Junction副本仅新增右侧固定区段y[117.75,153.75]：Right/2(243,123.75)接Between、Right/0(243,147.75)接Platformless；合法出生(240.5,121.66)/(240.5,147.66)。检测右边242.25→243，原底口/地图/检查点/同一跟随镜头保持；新往返与自身恢复待验。");
            Text(rooms[11],"_validationStatus","十二节点已通过范围保持；仅本Junction两个新右口/邻接、原Crossroad自身死亡恢复待验，未评级。");
            Text(rooms[12],"_normalization","原左开口由底部119.75/120.75地面至124.75顶沿；Left/1(243,123.75)，固定区段y[119.75,127.75]，8高检测覆盖实际通道，出生(246.75,120.66)在原地面。镜头检测左边243.75→243；检查点恢复(246.75,120.75)→(246.75,120.66)，触发器不动。保留原一步落差及回返所需跳跃，内部内容不重铺；实际通行待验。");
            Text(rooms[13],"_normalization","原左开口地面146.75、顶沿152.75；Left/1(243,147.75)，固定区段y[144.75,150.75]，出生(246.5,147.66)经正式Ready实测被反冲推至x242.37并跌落，修订为(249.5,148.66)的原左台阶；预留反冲回落至原下层左支撑的空间，三态及通行须重新实测。镜头检测左边243.75→243；检查点恢复(245.5,148)→(245.5,147.66)，触发器不动。原两平台/两蒲公英/两蘑菇/四危险区完整保持；实际通行待验。");
            var active=SceneManager.GetActiveScene();var mapping=new List<object>();
            try{
                for(int i=11;i<14;i++){rooms[i].Validate();mapping.Add(new{rooms[i].RoomId,scene=Sync(rooms[i],i),ports=rooms[i].Ports.Where(p=>p.enabled).Select(p=>new{p.Key,anchor=new[]{rooms[i].Anchor(p).x,rooms[i].Anchor(p).y},spawn=new[]{p.spawn.x,p.spawn.y},size=new[]{p.triggerSize.x,p.triggerSize.y}}).ToArray(),spans=rooms[i].EdgeSpans});AssetDatabase.SaveAssetIfDirty(rooms[i]);}
                var old=AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardForestHubBuilder.Root+"/ForestHub_Graph.asset"));var graph=ScriptableObject.CreateInstance<WindwardRoomGraph>();graph.nodes=rooms.Select(r=>new WindwardRoomNode{room=r,authoredWorldOrigin=Vector2.zero}).ToArray();
                graph.connections=old.connections.Select(c=>new WindwardRoomConnection{fromRoom=c.fromRoom,fromPort=c.fromPort,toRoom=c.toRoom,toPort=c.toPort,bidirectional=c.bidirectional}).Concat(new[]{new WindwardRoomConnection{fromRoom=rooms[11].RoomId,fromPort="Right/2",toRoom=rooms[12].RoomId,toPort="Left/1"},new WindwardRoomConnection{fromRoom=rooms[11].RoomId,fromPort="Right/0",toRoom=rooms[13].RoomId,toPort="Left/1"}}).ToArray();graph.Validate();AssetDatabase.CreateAsset(graph,Root+"/ForestJunction_Graph.asset");WindwardRoomBoard.Arrange(graph);AssetDatabase.SaveAssetIfDirty(graph);
                var source=AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Levels/Windward/forestLevel.asset"));int count=0;
                for(int i=0;i<rooms.Length;i++)foreach(var port in rooms[i].Ports.Where(p=>p.enabled))foreach(bool neighbors in new[]{false,true})foreach(int state in new[]{0,1,2}){
                    string portLabel=port.side.ToString()+(port.slot==1?"":"Slot"+port.slot);string label=Names[i]+"_"+portLabel+(neighbors?"_Adjacent":"_Single")+new[]{"_Locked","_Ready","_Spent"}[state];string path=Root+"/"+label;
                    var trial=ScriptableObject.CreateInstance<WindwardRoomTrial>();trial.graph=graph;trial.startRoom=rooms[i].RoomId;trial.startPort=port.Key;trial.includeNeighbors=neighbors;trial.waveUnlocked=state!=0;trial.waveUses=state==1?1:0;trial.initialHealth=source.PlayerConfig.Scheme.Life.Initial;AssetDatabase.CreateAsset(trial,path+"_Trial.asset");
                    var config=UnityEngine.Object.Instantiate(source.PlayerConfig);Text(config,"_scene","ForestJunctionHost");config.Configure(config.Graph,port.spawn);AssetDatabase.CreateAsset(config,path+"_Config.asset");
                    var level=UnityEngine.Object.Instantiate(source);level.name="森林双分支 "+label;Text(level,"_levelId","windward-forest-junction-"+label.ToLowerInvariant());Text(level,"_scenePath",Root+"/ForestJunctionHost.unity");Reference(level,"_playerConfig",config);Reference(level,"_roomTrial",trial);Reference(level,"_next",null);AssetDatabase.CreateAsset(level,path+"_Level.asset");count++;
                }
                File.WriteAllText(Evidence+"/interface-wiring.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{status="Candidate only; new reciprocal passage, route, original hazard recovery and Player validation pending",presets=count,mapping},Newtonsoft.Json.Formatting.Indented));return Root+"/ForestJunction_Graph.asset";
            }finally{if(active.IsValid()&&active.isLoaded)SceneManager.SetActiveScene(active);}
        }
    }
}
