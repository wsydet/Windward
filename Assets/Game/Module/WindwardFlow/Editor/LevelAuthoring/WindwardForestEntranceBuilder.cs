using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Player;
using Game.SceneFlow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.WindwardFlow.Editor
{
    /// <summary>按核对后的源根清单制作森林入口双节点候选；不覆盖旧候选、不采用正式章节路线。</summary>
    public static class WindwardForestEntranceBuilder
    {
        public const string Root = "Assets/Game/Development/Windward/LevelAuthoring/ForestEntrance20261028";
        public const string Evidence = "docs/implementation/evidence/stage2-forest-entrance-20261028";
        private static readonly string[] Ids = { "wwr-forest-0af5b60b7abb823f", "wwr-forest-c91a320f94ea770a" };
        private static readonly string[] Names = { "FirstStep", "BrokenRoad" };
        private static readonly string[] Blocks = { "forest/6271823672192556911/", "forest/518576824/" };
        private static readonly string[][] Extras = {
            new[] { "forest/1057989052/checkpoint-9025530827235013759", "forest/1107830734/danger-9159914072777334422", "forest/1607925380/danger-9159914072777334422", "forest/351540712/danger-9159914072777334422" },
            new[] { "forest/427226069/checkpoint-9025530827235013759", "forest/510565179/collapsing-platform-3726028958213126783", "forest/1550652704/collapsing-platform-2576857570966069325", "forest/1517040715414756448/collapsing-platform-2576857570966069325", "forest/1900450275/danger-9159914072777334422", "forest-sticker-4" }
        };
        private static readonly string[] Shared = { "WindwardPlayer", "WindwardSceneScope", "WindwardCamera", "WhiteboxLight", "WindwardPlayerOccupancyPolicy", "forest-challenge", "forest-safe-rest", "forest-safe-crossroad", "forest-exit", "WindwardOriginalPresentation" };
        private static IEnumerable<T> Components<T>(Scene scene) where T : Component => WindwardLevelAuthoringAdapter.Components<T>(scene);
        private static void Set(UnityEngine.Object target, string field, UnityEngine.Object value)
        { using var so = new SerializedObject(target); so.FindProperty(field).objectReferenceValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
        private static void Text(UnityEngine.Object target, string field, string value)
        { using var so = new SerializedObject(target); so.FindProperty(field).stringValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
        private static bool Belongs(string root, int index) => root.StartsWith(Blocks[index], StringComparison.Ordinal) || Extras[index].Contains(root);

        public static string Create()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardForestEntranceBuilder.Create");

            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorUtility.scriptCompilationFailed)
                throw new InvalidOperationException("需要最新编译完成的编辑模式。");
            for (int i = 0; i < SceneManager.sceneCount; i++) if (SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("保留未保存场景，拒绝制作。");
            string block = Ember.Core.Editor.EmberProjectSetup.GetTemplateSkillExecutionBlockReason("ember-level-add-mechanism");
            if (!string.IsNullOrEmpty(block)) throw new InvalidOperationException(block);
            if (AssetDatabase.IsValidFolder(Root)) throw new InvalidOperationException("候选目录已存在，拒绝覆盖。");
            var original = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Levels/Windward/forestLevel.asset"));
            var active = SceneManager.GetActiveScene();
            var source = SceneManager.GetSceneByPath(original.ScenePath); bool opened = !source.IsValid() || !source.isLoaded;
            if (opened) source = EditorSceneManager.OpenScene(original.ScenePath, OpenSceneMode.Additive);
            try
            {
                var sourceNames = source.GetRootGameObjects().Select(r => r.name).ToArray();
                foreach (string key in Extras.SelectMany(x => x).Concat(Shared))
                    if (sourceNames.Count(n => n == key) != 1) throw new InvalidOperationException("源根缺失或不唯一：" + key);
                if (sourceNames.Any(n => Belongs(n, 0) && Belongs(n, 1))) throw new InvalidOperationException("源归属重复。");
                AssetDatabase.CreateFolder(Path.GetDirectoryName(Root).Replace('\\', '/'), Path.GetFileName(Root));
                Directory.CreateDirectory(Evidence);
                var rooms = new List<WindwardRoomDefinition>(); var mappings = new List<object>();
                for (int index = 0; index < 2; index++)
                {
                    string path = Root + "/" + Names[index] + "_Content.unity";
                    if (!AssetDatabase.CopyAsset(original.ScenePath, path)) throw new IOException("内容复制失败。");
                    var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                    try
                    {
                        SceneManager.SetActiveScene(scene);
                        foreach (var root in scene.GetRootGameObjects()) if (!Belongs(root.name, index)) UnityEngine.Object.DestroyImmediate(root);
                        var triggerSource = Components<WindwardRoomCameraTrigger>(source).Single(t => t.SourceId.StartsWith(Blocks[index], StringComparison.Ordinal));
                        var content = new GameObject("WindwardRoomContent").AddComponent<WindwardRoomContent>(); content.roomId = Ids[index];
                        var camera = UnityEngine.Object.Instantiate(triggerSource.Registration.gameObject); camera.name = triggerSource.Registration.name;
                        SceneManager.MoveGameObjectToScene(camera, scene); camera.transform.SetParent(content.transform, true);
                        var trigger = UnityEngine.Object.Instantiate(triggerSource.gameObject); trigger.name = triggerSource.name;
                        SceneManager.MoveGameObjectToScene(trigger, scene); trigger.transform.SetParent(content.transform, true);
                        content.cameraTrigger = trigger.GetComponent<WindwardRoomCameraTrigger>();
                        Set(content.cameraTrigger, "_owner", null); Set(content.cameraTrigger, "_registration", camera.GetComponent<Ember.Camera.EmberCameraRegistration>());
                        var cameraBox = trigger.GetComponent<BoxCollider2D>(); cameraBox.offset = Vector2.zero;
                        cameraBox.size = new Vector2(40, cameraBox.size.y); cameraBox.transform.position = new Vector3(index * 40, index == 0 ? 0 : 9, 0);
                        // 边界只决定连接槽位；原地图、Grid、Anchor、相机姿态均保持源坐标。
                        var boundary = new Rect(index * 40 - 20, index == 0 ? -8.25f : -.9166667f, 40, 22);
                        var ports = Enum.GetValues(typeof(WindwardRoomSide)).Cast<WindwardRoomSide>().SelectMany(side => Enumerable.Range(0, 3)
                            .Select(slot => new WindwardRoomPort { side = side, slot = slot })).ToArray();
                        var port = ports.Single(p => p.side == (index == 0 ? WindwardRoomSide.Right : WindwardRoomSide.Left) && p.slot == (index == 0 ? 1 : 2));
                        port.enabled = true; port.spawn = new Vector2(index == 0 ? 18.75f : 25f, 2.66f); port.triggerSize = new Vector2(1, 4);
                        var portal = new GameObject("Port_" + port.Key.Replace('/', '_')).AddComponent<WindwardRoomPortal>();
                        portal.transform.SetParent(content.transform, false); portal.transform.position = port.Anchor(boundary);
                        portal.content = content; portal.portKey = port.Key; portal.side = port.side; portal.anchor = port.Anchor(boundary);
                        portal.GetComponent<BoxCollider2D>().isTrigger = true; portal.GetComponent<BoxCollider2D>().size = port.triggerSize;
                        var checkpoint = Components<WindwardCheckpoint>(scene).Single(c => c.CheckpointId == (index == 0 ? Extras[0][0] : Blocks[1] + "6271823670815076622/checkpoint-9025530827235013759"));
                        var oldCheckpoint = checkpoint.RecoveryPosition;
                        checkpoint.transform.position = new Vector3(index == 0 ? 16.25f : 22.5f, 2.66f, 0);
                        using (var so = new SerializedObject(checkpoint)) { so.FindProperty("_recoveryPosition").vector2Value = checkpoint.transform.position; so.ApplyModifiedPropertiesWithoutUndo(); }
                        var otherCheckpoint = Components<WindwardCheckpoint>(scene).Single(c => c != checkpoint);
                        var otherOld = otherCheckpoint.RecoveryPosition;
                        var otherTarget = index == 0 ? new Vector2(-16.5f, -6.34f) : new Vector2(26, 12.66f);
                        // 原触发区覆盖地面，保留其Transform与范围；只修正浮空保存点，允许正式检查点试玩。
                        using (var so = new SerializedObject(otherCheckpoint)) { so.FindProperty("_recoveryPosition").vector2Value = otherTarget; so.ApplyModifiedPropertiesWithoutUndo(); }
                        var room = ScriptableObject.CreateInstance<WindwardRoomDefinition>(); room.name = Names[index];
                        Text(room, "_roomId", Ids[index]); Text(room, "_contentScenePath", path); Text(room, "_contentSceneGuid", AssetDatabase.AssetPathToGUID(path));
                        Set(room, "_contentScene", AssetDatabase.LoadAssetAtPath<SceneAsset>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path))); Text(room, "_sourceSceneGuid", AssetDatabase.AssetPathToGUID(original.ScenePath));
                        Text(room, "_sourceCameraKey", triggerSource.Registration.CameraKey); Text(room, "_legacyLevelId", "forest");
                        Text(room, "_authoringTitle", index == 0 ? "森林入口 · First Step" : "断路 · Broken Road");
                        Text(room, "_validationStatus", "独立候选已制作；接口/三态/连续路线/死亡恢复/构建待定向实测，未评级");
                        Text(room, "_challengeEvidence", index == 0 ? "原入口台阶、单向支撑、秘密墙与三条完整危险区；普通跳跃/已有挥旗的路线需求待实测，不自动授予能力。" : "原断路、三组既有塌陷平台及其探头、秘密墙和原贴纸；下层与上层路线均保留，未据名称评级。");
                        Text(room, "_normalization", "原镜头检测框横边±19.25扩至±20，端口在实际接缝(20,2.75)，地面y=1.75；" + port.Key + "出生" + port.spawn + "。接缝检查点" + oldCheckpoint + "→" + checkpoint.RecoveryPosition + "，Collider范围和ID保持；另一检查点仅保存点" + otherOld + "→" + otherTarget + "，原触发几何保持；地图不移动。" + (index == 1 ? "跨边界危险区351540712整体归FirstStep，显式依赖该内容，Single也加载此依赖。" : "危险区351540712原范围x[.995630264,25.45897]完整保留，不切片或复制身份。"));
                        using (var so = new SerializedObject(room))
                        {
                            so.FindProperty("_connectionBoundary").rectValue = boundary;
                            var array = so.FindProperty("_ports"); array.arraySize = 12;
                            for (int i = 0; i < 12; i++)
                            {
                                var p = array.GetArrayElementAtIndex(i); var value = ports[i]; p.FindPropertyRelative("side").enumValueIndex = (int)value.side;
                                p.FindPropertyRelative("slot").intValue = value.slot; p.FindPropertyRelative("enabled").boolValue = value.enabled;
                                p.FindPropertyRelative("entrance").boolValue = p.FindPropertyRelative("exit").boolValue = true;
                                p.FindPropertyRelative("spawn").vector2Value = value.spawn; p.FindPropertyRelative("triggerSize").vector2Value = value.triggerSize;
                            }
                            var cps = Components<WindwardCheckpoint>(scene).Select(c => c.CheckpointId).ToArray(); array = so.FindProperty("_checkpointIds"); array.arraySize = cps.Length;
                            for (int i = 0; i < cps.Length; i++) array.GetArrayElementAtIndex(i).stringValue = cps[i];
                            array = so.FindProperty("_requiredRoomIds"); array.arraySize = index; if (index == 1) array.GetArrayElementAtIndex(0).stringValue = Ids[0];
                            so.ApplyModifiedPropertiesWithoutUndo();
                        }
                        room.Validate(); AssetDatabase.CreateAsset(room, Root + "/" + Names[index] + ".asset"); rooms.Add(room);
                        EditorSceneManager.SaveScene(scene);
                        mappings.Add(new { roomId = room.RoomId, sourceBlock = Blocks[index], path, boundary = new[] { boundary.x, boundary.y, boundary.width, boundary.height }, port = new { port.Key, anchor = new[] { portal.anchor.x, portal.anchor.y }, spawn = new[] { port.spawn.x, port.spawn.y }, trigger = new[] { port.triggerSize.x, port.triggerSize.y } }, checkpoint = new { checkpoint.CheckpointId, before = new[] { oldCheckpoint.x, oldCheckpoint.y }, after = new[] { checkpoint.RecoveryPosition.x, checkpoint.RecoveryPosition.y }, collider = checkpoint.GetComponent<BoxCollider2D>().size.ToString() }, additionalCheckpoint = new { otherCheckpoint.CheckpointId, before = new[] { otherOld.x, otherOld.y }, after = new[] { otherTarget.x, otherTarget.y }, triggerMoved = false }, sourceRoots = sourceNames.Where(n => Belongs(n, index)).ToArray(), dependencies = room.RequiredRoomIds });
                    }
                    finally { EditorSceneManager.CloseScene(scene, true); }
                }
                var graph = ScriptableObject.CreateInstance<WindwardRoomGraph>();
                graph.nodes = rooms.Select((room, i) => new WindwardRoomNode { room = room, graphPosition = new Vector2(40 + i * 330, 140 - i * 85), authoredWorldOrigin = Vector2.zero }).ToArray();
                graph.connections = new[] { new WindwardRoomConnection { fromRoom = Ids[0], fromPort = "Right/1", toRoom = Ids[1], toPort = "Left/2" } };
                graph.Validate(); AssetDatabase.CreateAsset(graph, Root + "/ForestEntrance_Graph.asset");
                string hostPath = Root + "/ForestEntranceHost.unity";
                if (!AssetDatabase.CopyAsset(original.ScenePath, hostPath)) throw new IOException("宿主复制失败。");
                var host = EditorSceneManager.OpenScene(hostPath, OpenSceneMode.Additive);
                try
                {
                    foreach (var root in host.GetRootGameObjects()) if (!Shared.Contains(root.name)) UnityEngine.Object.DestroyImmediate(root);
                    var presentationRoot = host.GetRootGameObjects().Single(r => r.name == "WindwardOriginalPresentation");
                    foreach (Transform child in presentationRoot.transform.Cast<Transform>().ToArray())
                        if (child.GetComponent<SpriteRenderer>() == null && child.GetComponent<AudioSource>() == null) UnityEngine.Object.DestroyImmediate(child.gameObject);
                    foreach (var exit in Components<WindwardExit>(host)) exit.enabled = false;
                    var scope = Components<GameSceneScope>(host).Single(); var presentation = scope.GetComponent<WindwardRoomPresentation>(); var life = Components<WindwardLife>(host).Single();
                    using (var so = new SerializedObject(presentation)) { so.FindProperty("_rooms").arraySize = 0; so.ApplyModifiedPropertiesWithoutUndo(); }
                    // 本对候选没有载具。原宿主跨内容引用清空，仅在新宿主；以后由正式内容租约登记实际载具。
                    using (var so = new SerializedObject(life)) { so.FindProperty("_carriers").arraySize = 0; so.ApplyModifiedPropertiesWithoutUndo(); }
                    var chapter = scope.gameObject.AddComponent<WindwardRoomChapterParticipant>(); Set(chapter, "_presentation", presentation); Set(chapter, "_life", life);
                    using (var so = new SerializedObject(scope))
                    {
                        var list = so.FindProperty("_participants"); var before = Enumerable.Range(0, list.arraySize).Select(i => list.GetArrayElementAtIndex(i).objectReferenceValue).ToArray();
                        list.arraySize = before.Length + 1; list.GetArrayElementAtIndex(0).objectReferenceValue = chapter;
                        for (int i = 0; i < before.Length; i++) list.GetArrayElementAtIndex(i + 1).objectReferenceValue = before[i]; so.ApplyModifiedPropertiesWithoutUndo();
                    }
                    EditorSceneManager.SaveScene(host);
                }
                finally { EditorSceneManager.CloseScene(host, true); }
                for (int index = 0; index < 2; index++) foreach (bool neighbors in new[] { false, true }) foreach (int state in new[] { 0, 1, 2 })
                {
                    string label = Names[index] + (neighbors ? "_Adjacent" : "_Single") + new[] { "_Locked", "_Ready", "_Spent" }[state];
                    var trial = ScriptableObject.CreateInstance<WindwardRoomTrial>(); trial.graph = graph; trial.startRoom = Ids[index]; trial.startPort = index == 0 ? "Right/1" : "Left/2";
                    trial.includeNeighbors = neighbors; trial.waveUnlocked = state != 0; trial.waveUses = state == 1 ? 1 : 0; trial.initialHealth = original.PlayerConfig.Scheme.Life.Initial;
                    AssetDatabase.CreateAsset(trial, Root + "/" + label + "_Trial.asset");
                    var config = UnityEngine.Object.Instantiate(original.PlayerConfig); Text(config, "_scene", "ForestEntranceHost"); config.Configure(config.Graph, rooms[index].Port(trial.startPort).spawn);
                    AssetDatabase.CreateAsset(config, Root + "/" + label + "_Config.asset");
                    var level = UnityEngine.Object.Instantiate(original); level.name = "森林入口 " + label; Text(level, "_levelId", "windward-forest-entrance-" + label.ToLowerInvariant());
                    Text(level, "_scenePath", hostPath); Set(level, "_playerConfig", config); Set(level, "_roomTrial", trial); Set(level, "_next", null); AssetDatabase.CreateAsset(level, Root + "/" + label + "_Level.asset");
                }
                File.WriteAllText(Evidence + "/candidate-mapping.json", Newtonsoft.Json.JsonConvert.SerializeObject(new { source = original.ScenePath, shared = Shared, rooms = mappings }, Newtonsoft.Json.Formatting.Indented));
                return Root;
            }
            finally { if (opened) EditorSceneManager.CloseScene(source, true); if (active.IsValid() && active.isLoaded) SceneManager.SetActiveScene(active); }
        }
    }
}
