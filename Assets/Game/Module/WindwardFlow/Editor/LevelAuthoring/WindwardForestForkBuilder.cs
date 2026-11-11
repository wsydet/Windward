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
    /// <summary>Extends the accepted eight-room sample in a separate ten-room candidate workspace.</summary>
    public static class WindwardForestForkBuilder
    {
        public const string Root = "Assets/Game/Development/Windward/LevelAuthoring/ForestFork20261029";
        public const string Evidence = "docs/implementation/evidence/stage2-forest-fork-20261029";
        private static readonly string[] Names = { "FirstStep", "BrokenRoad", "JumpMushroom", "MushroomForest", "StandOnMantis", "BounceOtherWay", "StickerBehind", "FlyingMantis", "LonelySticker", "DandelionBounce" };
        private static readonly string[] Blocks = { "forest/521500712/", "forest/1547666139/" };
        private static readonly string[] NewIds = { "wwr-forest-ec85df5390f4b76a", "wwr-forest-9e2f1d664212f5a5" };
        private static readonly string[][] Extras = {
            new[] { "forest-sticker-7" },
            new[] { "forest/313498079/dandelion-5119023265160500952", "forest/584422933/dandelion-5119023265160500952", "forest/1070059494/dandelion-5119023265160500952", "forest/1202079908/dandelion-5119023265160500952", "forest/1225952782/dandelion-5119023265160500952", "forest/1332977773/dandelion-5119023265160500952", "forest/880314573/collapsing-platform-3726028958213126783", "forest/828393676/danger-9159914072777334422", "forest/1260924241/danger-9159914072777334422", "forest/2007632137/danger-9159914072777334422" }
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
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardForestForkBuilder.CreateContent");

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
                    string from = i < 8 ? WindwardForestRidgeBuilder.Root + "/" + Names[i] + "_Content.unity" : source.path;
                    if (!AssetDatabase.CopyAsset(from, path)) throw new IOException("Content copy failed: " + path);
                    WindwardRoomDefinition room;
                    if (i < 8) room = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardForestRidgeBuilder.Root + "/" + Names[i] + ".asset")));
                    else
                    {
                        var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                        try
                        {
                            SceneManager.SetActiveScene(scene);
                            foreach (var root in scene.GetRootGameObjects()) if (!Belongs(root.name, i - 8)) UnityEngine.Object.DestroyImmediate(root);
                            var original = Components<WindwardRoomCameraTrigger>(source).Single(t => t.SourceId.StartsWith(Blocks[i - 8], StringComparison.Ordinal) && t.isActiveAndEnabled);
                            var content = new GameObject("WindwardRoomContent").AddComponent<WindwardRoomContent>(); content.roomId = NewIds[i - 8];
                            var camera = UnityEngine.Object.Instantiate(original.Registration.gameObject); camera.name = original.Registration.name;
                            SceneManager.MoveGameObjectToScene(camera, scene); camera.transform.SetParent(content.transform, true);
                            var trigger = UnityEngine.Object.Instantiate(original.gameObject); trigger.name = original.name;
                            SceneManager.MoveGameObjectToScene(trigger, scene); trigger.transform.SetParent(content.transform, true);
                            content.cameraTrigger = trigger.GetComponent<WindwardRoomCameraTrigger>();
                            Reference(content.cameraTrigger, "_owner", null); Reference(content.cameraTrigger, "_registration", camera.GetComponent<Ember.Camera.EmberCameraRegistration>());
                            room = ScriptableObject.CreateInstance<WindwardRoomDefinition>(); Text(room, "_roomId", NewIds[i - 8]);
                            Text(room, "_sourceSceneGuid", AssetDatabase.AssetPathToGUID(source.path)); Text(room, "_sourceCameraKey", original.Registration.CameraKey); Text(room, "_legacyLevelId", "forest");
                            Text(room, "_authoringTitle", i == 8 ? "孤独的贴纸 · Lonely Sticker" : "蒲公英接力 · Dandelion Bounce");
                            Text(room, "_validationStatus", "独立内容与规范化候选制作；正式运行待验，未评级");
                            Text(room, "_challengeEvidence", i == 8 ? "原秘密墙、上行单向支撑、检查点及forest-sticker-7保持；内部攀登和实际返回待验，未评级。" : "原六蒲公英及独立探头、塌陷平台、秘密墙、三完整危险区与检查点保持；风中禁用/净空恢复及连续路线待验，未评级。");
                            var checkpoints = Components<WindwardCheckpoint>(scene).ToArray();
                            foreach (var cp in checkpoints)
                            {
                                var before = cp.RecoveryPosition;
                                var after = new Vector2(before.x, i == 8 ? 97.66f : 88.66f);
                                using var cs = new SerializedObject(cp); cs.FindProperty("_recoveryPosition").vector2Value = after; cs.ApplyModifiedPropertiesWithoutUndo();
                                checkpointMoves.Add(new { cp.CheckpointId, before = new[] { before.x, before.y }, after = new[] { after.x, after.y }, triggerMoved = false });
                            }
                            using (var so = new SerializedObject(room))
                            {
                                so.FindProperty("_connectionBoundary").rectValue = i == 8 ? new Rect(151, 94.75f, 40, 23) : new Rect(171, 71.75f, 40, 23);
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
                if (!AssetDatabase.CopyAsset(WindwardForestRidgeBuilder.Root + "/ForestRidgeHost.unity", Root + "/ForestForkHost.unity")) throw new IOException("Host copy failed.");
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
                if (i == 7) { max.x = 171; max.y = 94.75f; }
                if (i == 8) min.y = 94.75f;
                if (i == 9) min.x = 171;
                box.transform.position = new Vector3((min.x + max.x) / 2, (min.y + max.y) / 2, box.transform.position.z);
                box.offset = Vector2.zero; box.size = new Vector2(max.x - min.x, max.y - min.y);
                foreach (var port in room.Ports.Where(p => p.enabled))
                {
                    var portal = Components<WindwardRoomPortal>(scene).SingleOrDefault(p => p.portKey == port.Key);
                    if (portal == null) { portal = new GameObject("Port_" + port.Key.Replace('/', '_')).AddComponent<WindwardRoomPortal>(); portal.transform.SetParent(content.transform, false); }
                    portal.transform.position = room.Anchor(port); portal.content = content; portal.portKey = port.Key; portal.side = port.side; portal.anchor = room.Anchor(port);
                    portal.GetComponent<BoxCollider2D>().isTrigger = true; portal.GetComponent<BoxCollider2D>().size = port.triggerSize;
                }
                EditorSceneManager.SaveScene(scene);
                return new { path = scene.path, before = new[] { before.min.x, before.min.y, before.max.x, before.max.y }, after = new[] { min.x, min.y, max.x, max.y }, cameraPoseMoved = false };
            }
            finally { EditorSceneManager.CloseScene(scene, true); }
        }
        public static string CreateWiring()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardForestForkBuilder.CreateWiring");

            RequireIdle();
            if (!AssetDatabase.IsValidFolder(Root) || AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root + "/ForestFork_Graph.asset")) != null) throw new InvalidOperationException("Missing content or existing wiring.");
            var rooms = Names.Select(n => AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root + "/" + n + ".asset"))).ToArray();
            if (rooms.Any(r => r == null)) throw new InvalidOperationException("Incomplete content.");
            Span(rooms[7], WindwardRoomSide.Top, 157, 161); Span(rooms[8], WindwardRoomSide.Bottom, 157, 161);
            Span(rooms[7], WindwardRoomSide.Right, 87.75f, 91.75f); Span(rooms[9], WindwardRoomSide.Left, 87.75f, 91.75f);
            Port(rooms[7], WindwardRoomSide.Top, new Vector2(155, 90.66f), new Vector2(4, 1));
            Port(rooms[7], WindwardRoomSide.Right, new Vector2(169.5f, 88.66f), new Vector2(1, 4));
            Port(rooms[8], WindwardRoomSide.Bottom, new Vector2(154.64f, 97.66f), new Vector2(4, 1));
            Port(rooms[9], WindwardRoomSide.Left, new Vector2(175.5f, 89.66f), new Vector2(1, 4));
            using (var so = new SerializedObject(rooms[7]))
            {
                so.FindProperty("_normalization").stringValue += "；仅新Fork副本增加Top/1(159,94.75)、Right/1(171,89.75)，固定区段分别[157,161]/[87.75,91.75]，出生(155,90.66)/(169.5,88.66)；检测上边93→94.75、右边170.25→171；原地图/旧左口/检查点/机关保持，新连接待验。";
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            Text(rooms[7], "_validationStatus", "旧八节点限定证据保持；仅新副本上口/右口及两新邻居待验，未评级");
            Text(rooms[8], "_normalization", "原上行开口x[157,161]；Bottom/1(159,94.75)，出生(154.64,97.66)。检测下沿96→94.75，检查点恢复(154.64,98.5)→(154.64,97.66)，触发器不动。原四单向支撑和内部内容保持，实际返回方向待验；不把右侧未通过下行口接到Dandelion。");
            Text(rooms[9], "_normalization", "原左开口y[87.75,91.75]；Left/1(171,89.75)，出生(175.5,89.66)选在原上一级台阶并保留已有地面挥旗向左反冲余量。检测左边171.75→171；原检查点恢复(172.99,88.46)→(172.99,88.66)，触发器不动；原地形/平台/六蒲公英与三危险区保持，实际通行待验。");
            var active = SceneManager.GetActiveScene(); var mapping = new List<object>();
            try
            {
                for (int i = 7; i < 10; i++)
                {
                    rooms[i].Validate();
                    mapping.Add(new { rooms[i].RoomId, scene = Sync(rooms[i], i), ports = rooms[i].Ports.Where(p => p.enabled).Select(p => new { p.Key, anchor = new[] { rooms[i].Anchor(p).x, rooms[i].Anchor(p).y }, spawn = new[] { p.spawn.x, p.spawn.y }, size = new[] { p.triggerSize.x, p.triggerSize.y } }).ToArray(), spans = rooms[i].EdgeSpans });
                    AssetDatabase.SaveAssetIfDirty(rooms[i]);
                }
                var old = AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardForestRidgeBuilder.Root + "/ForestRidge_Graph.asset"));
                var graph = ScriptableObject.CreateInstance<WindwardRoomGraph>();
                graph.nodes = rooms.Select(r => new WindwardRoomNode { room = r, authoredWorldOrigin = Vector2.zero }).ToArray();
                graph.connections = old.connections.Select(c => new WindwardRoomConnection { fromRoom = c.fromRoom, fromPort = c.fromPort, toRoom = c.toRoom, toPort = c.toPort, bidirectional = c.bidirectional }).Concat(new[] {
                    new WindwardRoomConnection { fromRoom = rooms[7].RoomId, fromPort = "Top/1", toRoom = rooms[8].RoomId, toPort = "Bottom/1" },
                    new WindwardRoomConnection { fromRoom = rooms[7].RoomId, fromPort = "Right/1", toRoom = rooms[9].RoomId, toPort = "Left/1" } }).ToArray();
                graph.Validate(); AssetDatabase.CreateAsset(graph, Root + "/ForestFork_Graph.asset"); WindwardRoomBoard.Arrange(graph); AssetDatabase.SaveAssetIfDirty(graph);
                var source = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Levels/Windward/forestLevel.asset")); int count = 0;
                for (int i = 0; i < rooms.Length; i++) foreach (var port in rooms[i].Ports.Where(p => p.enabled)) foreach (bool neighbors in new[] { false, true }) foreach (int state in new[] { 0, 1, 2 })
                {
                    string label = Names[i] + "_" + port.side + (neighbors ? "_Adjacent" : "_Single") + new[] { "_Locked", "_Ready", "_Spent" }[state]; string path = Root + "/" + label;
                    var trial = ScriptableObject.CreateInstance<WindwardRoomTrial>(); trial.graph = graph; trial.startRoom = rooms[i].RoomId; trial.startPort = port.Key; trial.includeNeighbors = neighbors; trial.waveUnlocked = state != 0; trial.waveUses = state == 1 ? 1 : 0; trial.initialHealth = source.PlayerConfig.Scheme.Life.Initial; AssetDatabase.CreateAsset(trial, path + "_Trial.asset");
                    var config = UnityEngine.Object.Instantiate(source.PlayerConfig); Text(config, "_scene", "ForestForkHost"); config.Configure(config.Graph, port.spawn); AssetDatabase.CreateAsset(config, path + "_Config.asset");
                    var level = UnityEngine.Object.Instantiate(source); level.name = "森林分岔 " + label; Text(level, "_levelId", "windward-forest-fork-" + label.ToLowerInvariant()); Text(level, "_scenePath", Root + "/ForestForkHost.unity"); Reference(level, "_playerConfig", config); Reference(level, "_roomTrial", trial); Reference(level, "_next", null); AssetDatabase.CreateAsset(level, path + "_Level.asset"); count++;
                }
                File.WriteAllText(Evidence + "/interface-wiring.json", Newtonsoft.Json.JsonConvert.SerializeObject(new { status = "Candidate only; new reciprocal passage and source platform return direction not accepted until runtime", presets = count, mapping }, Newtonsoft.Json.Formatting.Indented));
                return Root + "/ForestFork_Graph.asset";
            }
            finally { if (active.IsValid() && active.isLoaded) SceneManager.SetActiveScene(active); }
        }
    }
}
