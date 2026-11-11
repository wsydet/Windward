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
    /// <summary>Extends the immutable six-room sample in a separate eight-room workspace.</summary>
    public static class WindwardForestRidgeBuilder
    {
        public const string Root = "Assets/Game/Development/Windward/LevelAuthoring/ForestRidge20261029";
        public const string Evidence = "docs/implementation/evidence/stage2-forest-ridge-20261029";
        private static readonly string[] Names = { "FirstStep", "BrokenRoad", "JumpMushroom", "MushroomForest", "StandOnMantis", "BounceOtherWay", "StickerBehind", "FlyingMantis" };
        private static readonly string[] Blocks = { "forest/754588450/", "forest/237546509/" };
        private static readonly string[] NewIds = { "wwr-forest-bec59908c3ed3e6f", "wwr-forest-11dbc64b059c3201" };
        private static readonly string[][] Extras = {
            new[] { "forest/106561083/collapsing-platform-2576857570966069325", "forest/294689761/collapsing-platform-2576857570966069325", "forest/329732681/directional-mushroom-7376168520802427316", "forest/1325978952/directional-mushroom-7376168520802427316", "forest/149414978/checkpoint-9025530827235013759", "forest/1418723937/danger-9159914072777334422", "forest/1455500168/danger-9159914072777334422", "forest/1631207098/danger-9159914072777334422", "forest/1746667992/danger-9159914072777334422", "forest/1933921395/danger-9159914072777334422", "forest-sticker-6" },
            new[] { "forest/177000620/collapsing-platform-2576857570966069325", "forest/282293835/wind-machine-7338410049439587099", "forest/279250985/directional-mushroom-4205716329157744143", "forest/792353620/directional-mushroom-7376168520802427316", "forest/948052429/directional-mushroom-9037270167134032688", "forest/624774542/checkpoint-9025530827235013759", "forest/781594088/danger-9159914072777334422", "forest/1656452803/danger-9159914072777334422", "forest/1846579254/danger-9159914072777334422", "forest/1853423430/danger-9159914072777334422", "forest/1897817612/danger-9159914072777334422" }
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
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardForestRidgeBuilder.CreateContent");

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
                    string from = i < 6 ? WindwardForestCanopyBuilder.Root + "/" + Names[i] + "_Content.unity" : source.path;
                    if (!AssetDatabase.CopyAsset(from, path)) throw new IOException("Content copy failed: " + path);
                    WindwardRoomDefinition room;
                    if (i < 6) room = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardForestCanopyBuilder.Root + "/" + Names[i] + ".asset")));
                    else
                    {
                        var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                        try
                        {
                            SceneManager.SetActiveScene(scene);
                            foreach (var root in scene.GetRootGameObjects()) if (!Belongs(root.name, i - 6)) UnityEngine.Object.DestroyImmediate(root);
                            var original = Components<WindwardRoomCameraTrigger>(source).Single(t => t.SourceId.StartsWith(Blocks[i - 6], StringComparison.Ordinal) && t.isActiveAndEnabled);
                            var content = new GameObject("WindwardRoomContent").AddComponent<WindwardRoomContent>(); content.roomId = NewIds[i - 6];
                            var camera = UnityEngine.Object.Instantiate(original.Registration.gameObject); camera.name = original.Registration.name;
                            SceneManager.MoveGameObjectToScene(camera, scene); camera.transform.SetParent(content.transform, true);
                            var trigger = UnityEngine.Object.Instantiate(original.gameObject); trigger.name = original.name;
                            SceneManager.MoveGameObjectToScene(trigger, scene); trigger.transform.SetParent(content.transform, true);
                            content.cameraTrigger = trigger.GetComponent<WindwardRoomCameraTrigger>();
                            Reference(content.cameraTrigger, "_owner", null); Reference(content.cameraTrigger, "_registration", camera.GetComponent<Ember.Camera.EmberCameraRegistration>());
                            room = ScriptableObject.CreateInstance<WindwardRoomDefinition>(); Text(room, "_roomId", NewIds[i - 6]);
                            Text(room, "_sourceSceneGuid", AssetDatabase.AssetPathToGUID(source.path)); Text(room, "_sourceCameraKey", original.Registration.CameraKey); Text(room, "_legacyLevelId", "forest");
                            Text(room, "_authoringTitle", i == 6 ? "背后的贴纸 · Sticker behind" : "飞行螳螂 · Flying Mantis");
                            Text(room, "_validationStatus", "独立内容与规范化候选制作；正式运行待验，未评级");
                            Text(room, "_challengeEvidence", i == 6 ? "原两塌陷平台、两方向蘑菇、两检查点、五条完整危险区、秘密墙与原贴纸保持；待验证连续上行/横向出口，未评级。" : "原螳螂及完整七格塌陷平台、三方向蘑菇、两检查点、五条完整危险区与秘密墙保持；未评级。");
                            var checkpoints = Components<WindwardCheckpoint>(scene).ToArray();
                            foreach (var cp in checkpoints)
                            {
                                var before = cp.RecoveryPosition;
                                var after = new Vector2(before.x, i == 6 ? (before.x < 110 ? 81.66f : 84.66f) : (before.x < 150 ? 88.66f : 85.66f));
                                using var cs = new SerializedObject(cp); cs.FindProperty("_recoveryPosition").vector2Value = after; cs.ApplyModifiedPropertiesWithoutUndo();
                                checkpointMoves.Add(new { cp.CheckpointId, before = new[] { before.x, before.y }, after = new[] { after.x, after.y }, triggerMoved = false });
                            }
                            using (var so = new SerializedObject(room))
                            {
                                so.FindProperty("_connectionBoundary").rectValue = i == 6 ? new Rect(91, 77.75f, 40, 23) : new Rect(131, 71.75f, 40, 23);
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
                if (!AssetDatabase.CopyAsset(WindwardForestCanopyBuilder.Root + "/ForestCanopyHost.unity", Root + "/ForestRidgeHost.unity")) throw new IOException("Host copy failed.");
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
                var content = Components<WindwardRoomContent>(scene).Single(); var box = content.cameraTrigger.GetComponent<BoxCollider2D>(); Physics2D.SyncTransforms(); var before = box.bounds;
                var min = before.min; var max = before.max;
                if (i == 5) max.y = 77.75f;
                if (i == 6) { min.y = 77.75f; max.x = 131; }
                if (i == 7) min.x = 131;
                box.transform.position = new Vector3((min.x + max.x) / 2, (min.y + max.y) / 2, box.transform.position.z); box.offset = Vector2.zero; box.size = new Vector2(max.x - min.x, max.y - min.y);
                foreach (var port in room.Ports.Where(p => p.enabled))
                {
                    var portal = Components<WindwardRoomPortal>(scene).SingleOrDefault(p => p.portKey == port.Key);
                    if (portal == null) { portal = new GameObject("Port_" + port.Key.Replace('/', '_')).AddComponent<WindwardRoomPortal>(); portal.transform.SetParent(content.transform, false); }
                    portal.transform.position = room.Anchor(port); portal.content = content; portal.portKey = port.Key; portal.side = port.side; portal.anchor = room.Anchor(port); portal.GetComponent<BoxCollider2D>().isTrigger = true; portal.GetComponent<BoxCollider2D>().size = port.triggerSize;
                }
                EditorSceneManager.SaveScene(scene);
                return new { path = scene.path, before = new[] { before.min.x, before.min.y, before.max.x, before.max.y }, after = new[] { min.x, min.y, max.x, max.y }, cameraPoseMoved = false };
            }
            finally { EditorSceneManager.CloseScene(scene, true); }
        }
        public static string CreateWiring()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardForestRidgeBuilder.CreateWiring");

            RequireIdle();
            if (!AssetDatabase.IsValidFolder(Root) || AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root + "/ForestRidge_Graph.asset")) != null) throw new InvalidOperationException("Missing content or existing wiring.");
            var rooms = Names.Select(n => AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root + "/" + n + ".asset"))).ToArray();
            if (rooms.Any(r => r == null)) throw new InvalidOperationException("Incomplete content.");
            Span(rooms[5], WindwardRoomSide.Top, 94, 99); Span(rooms[6], WindwardRoomSide.Bottom, 94, 99);
            Span(rooms[6], WindwardRoomSide.Right, 88.75f, 91.75f); Span(rooms[7], WindwardRoomSide.Left, 88.75f, 91.75f);
            Port(rooms[5], WindwardRoomSide.Top, new Vector2(96.5f, 69.66f), new Vector2(5, 1));
            Port(rooms[6], WindwardRoomSide.Bottom, new Vector2(100.5f, 81.66f), new Vector2(5, 1));
            Port(rooms[6], WindwardRoomSide.Right, new Vector2(130, 88.66f), new Vector2(1, 3));
            Port(rooms[7], WindwardRoomSide.Left, new Vector2(135.5f, 88.66f), new Vector2(1, 3));
            string oldNormalization;
            using (var previous = new SerializedObject(rooms[5])) oldNormalization = previous.FindProperty("_normalization").stringValue;
            Text(rooms[5], "_normalization", oldNormalization + "；旧左口保持；新Top/1固定段[94,99]，锚点(96.5,77.75)，合法关内出生(96.5,69.66)。相机检测上沿76→77.75；源地图/原机关保持，新通行待验。");
            Text(rooms[5], "_validationStatus", "旧入口/完整主路证据保持；新上口与相邻组合待验，未评级");
            Text(rooms[6], "_normalization", "原下口x94—99；R6实际返回被单向支撑阻挡，仅候选清除(-17,-9)/(-16,-9)两格并停用对应源根，形成x[94,96]回落口；Bottom/1(96.5,77.75)，出生(97.5,81.66)→(100.5,81.66)以保留原挥旗反冲余量；Right固定段[88.75,91.75]，Right/1(131,90.25)，出生(130,88.66)。检测下边79→77.75、右边130.25→131。两检查点仅恢复y81.75→81.66、84.75→84.66，原触发形状/地图/平台/蘑菇/贴纸保持，实际通行待验。");
            Text(rooms[7], "_normalization", "原左通道y88.75—91.75；Left/1(131,90.25)，出生(135.5,88.66)：首轮(133,88.66)在单关Ready原地面挥旗反冲时离开支撑，实测候选向内+2.5x。检测左边131.75→131；两检查点仅恢复y88.75→88.66、85.5→85.66。内部地图/七格平台/原螳螂/蘑菇不变；未接下一节点，实际通行待验。");
            var active = SceneManager.GetActiveScene(); var mapping = new List<object>();
            try
            {
                for (int i = 5; i < 8; i++) { rooms[i].Validate(); mapping.Add(new { rooms[i].RoomId, scene = Sync(rooms[i], i), ports = rooms[i].Ports.Where(p => p.enabled).Select(p => new { p.Key, anchor = new[] { rooms[i].Anchor(p).x, rooms[i].Anchor(p).y }, spawn = new[] { p.spawn.x, p.spawn.y }, size = new[] { p.triggerSize.x, p.triggerSize.y } }).ToArray(), spans = rooms[i].EdgeSpans }); AssetDatabase.SaveAssetIfDirty(rooms[i]); }
                var old = AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardForestCanopyBuilder.Root + "/ForestCanopy_Graph.asset"));
                var graph = ScriptableObject.CreateInstance<WindwardRoomGraph>(); graph.nodes = rooms.Select(r => new WindwardRoomNode { room = r, authoredWorldOrigin = Vector2.zero }).ToArray();
                graph.connections = old.connections.Select(c => new WindwardRoomConnection { fromRoom = c.fromRoom, fromPort = c.fromPort, toRoom = c.toRoom, toPort = c.toPort, bidirectional = c.bidirectional }).Concat(new[] {
                    new WindwardRoomConnection { fromRoom = rooms[5].RoomId, fromPort = "Top/1", toRoom = rooms[6].RoomId, toPort = "Bottom/1" },
                    new WindwardRoomConnection { fromRoom = rooms[6].RoomId, fromPort = "Right/1", toRoom = rooms[7].RoomId, toPort = "Left/1" } }).ToArray();
                graph.Validate(); AssetDatabase.CreateAsset(graph, Root + "/ForestRidge_Graph.asset"); WindwardRoomBoard.Arrange(graph); AssetDatabase.SaveAssetIfDirty(graph);
                var source = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Levels/Windward/forestLevel.asset")); int count = 0;
                for (int i = 0; i < rooms.Length; i++) foreach (var port in rooms[i].Ports.Where(p => p.enabled)) foreach (bool neighbors in new[] { false, true }) foreach (int state in new[] { 0, 1, 2 })
                {
                    string label = Names[i] + "_" + port.side + (neighbors ? "_Adjacent" : "_Single") + new[] { "_Locked", "_Ready", "_Spent" }[state]; string path = Root + "/" + label;
                    var trial = ScriptableObject.CreateInstance<WindwardRoomTrial>(); trial.graph = graph; trial.startRoom = rooms[i].RoomId; trial.startPort = port.Key; trial.includeNeighbors = neighbors; trial.waveUnlocked = state != 0; trial.waveUses = state == 1 ? 1 : 0; trial.initialHealth = source.PlayerConfig.Scheme.Life.Initial; AssetDatabase.CreateAsset(trial, path + "_Trial.asset");
                    var config = UnityEngine.Object.Instantiate(source.PlayerConfig); Text(config, "_scene", "ForestRidgeHost"); config.Configure(config.Graph, port.spawn); AssetDatabase.CreateAsset(config, path + "_Config.asset");
                    var level = UnityEngine.Object.Instantiate(source); level.name = "森林上行 " + label; Text(level, "_levelId", "windward-forest-ridge-" + label.ToLowerInvariant()); Text(level, "_scenePath", Root + "/ForestRidgeHost.unity"); Reference(level, "_playerConfig", config); Reference(level, "_roomTrial", trial); Reference(level, "_next", null); AssetDatabase.CreateAsset(level, path + "_Level.asset"); count++;
                }
                File.WriteAllText(Evidence + "/interface-wiring.json", Newtonsoft.Json.JsonConvert.SerializeObject(new { status = "Fixed spans candidate; runtime pending", presets = count, mapping }, Newtonsoft.Json.Formatting.Indented));
                return Root + "/ForestRidge_Graph.asset";
            }
            finally { if (active.IsValid() && active.isLoaded) SceneManager.SetActiveScene(active); }
        }
    }
}
