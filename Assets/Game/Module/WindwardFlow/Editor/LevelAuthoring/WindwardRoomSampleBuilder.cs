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
    /// <summary>仅建立隔离A/B产品候选；拒绝覆盖，不重放正式装配，不登记发行路线。</summary>
    public static class WindwardRoomSampleBuilder
    {
        public const string Root = "Assets/Game/Development/Windward/LevelAuthoring/RoomProduct20261028";
        private static void Set(UnityEngine.Object target, string field, UnityEngine.Object value)
        { using var so = new SerializedObject(target); so.FindProperty(field).objectReferenceValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
        private static void Text(UnityEngine.Object target, string field, string value)
        { using var so = new SerializedObject(target); so.FindProperty(field).stringValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
        public static string Create()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardRoomSampleBuilder.Create");

            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)
                throw new InvalidOperationException("需要已编译的空闲编辑模式。");
            for (int i = 0; i < SceneManager.sceneCount; i++) if (SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("请保留未保存编辑现场。");
            var block = Ember.Core.Editor.EmberProjectSetup.GetTemplateSkillExecutionBlockReason("ember-level-add-mechanism");
            if (!string.IsNullOrEmpty(block)) throw new InvalidOperationException(block);
            if (AssetDatabase.IsValidFolder(Root)) throw new InvalidOperationException("样板目录已存在；禁止覆盖。");
            AssetDatabase.CreateFolder(Path.GetDirectoryName(Root).Replace('\\', '/'), Path.GetFileName(Root));
            var sourceLevel = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Levels/Windward/prologueLevel.asset"));
            var source = EditorSceneManager.OpenScene(sourceLevel.ScenePath, OpenSceneMode.Additive);
            var definitions = new List<WindwardRoomDefinition>();
            var report = new List<object>();
            try
            {
                for (int index = 0; index < 2; index++)
                {
                    string letter = index == 0 ? "A" : "B";
                    string sourceBlock = index == 0 ? "prologue/690271518/" : "prologue/15945071/";
                    string roomId = index == 0 ? "wwr-prologue-e918f1e550fd598f" : "wwr-prologue-80db955d83d136f9";
                    string path = Root + "/Prologue" + letter + "_Content.unity";
                    string draft = "Assets/Game/Development/Windward/LevelAuthoring/CameraRoomPreflight20261028/Prologue" + letter + "_ContentDraft.unity";
                    if (!AssetDatabase.CopyAsset(draft, path)) throw new IOException("候选复制失败。");
                    var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                    try
                    {
                        SceneManager.SetActiveScene(scene);
                        var definition = ScriptableObject.CreateInstance<WindwardRoomDefinition>();
                        definition.name = "Prologue" + letter;
                        Text(definition, "_roomId", roomId); Text(definition, "_contentScenePath", path);
                        Text(definition, "_contentSceneGuid", AssetDatabase.AssetPathToGUID(path));
                        Set(definition, "_contentScene", AssetDatabase.LoadAssetAtPath<SceneAsset>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path)));
                        Text(definition, "_sourceSceneGuid", AssetDatabase.AssetPathToGUID(sourceLevel.ScenePath));
                        Text(definition, "_legacyLevelId", "prologue");
                        var originalCamera = WindwardLevelAuthoringAdapter.Components<WindwardRoomCameraTrigger>(source).Single(c => c.SourceId.StartsWith(sourceBlock, StringComparison.Ordinal));
                        Text(definition, "_sourceCameraKey", originalCamera.Registration.CameraKey);
                        var boundary = new Rect(index * 40 - 20, -12.25f, 40, 22);
                        var ports = Enum.GetValues(typeof(WindwardRoomSide)).Cast<WindwardRoomSide>()
                            .SelectMany(side => Enumerable.Range(0, 3).Select(slot => new WindwardRoomPort { side = side, slot = slot })).ToArray();
                        var enabled = ports.Single(p => p.side == (index == 0 ? WindwardRoomSide.Right : WindwardRoomSide.Left) && p.slot == 1);
                        enabled.enabled = true; enabled.spawn = new Vector2(index == 0 ? 18.75f : 21.25f, -2.34f);
                        enabled.triggerSize = new Vector2(1, 4);
                        using (var so = new SerializedObject(definition))
                        {
                            so.FindProperty("_connectionBoundary").rectValue = boundary;
                            so.FindProperty("_ports").arraySize = ports.Length;
                            for (int p = 0; p < ports.Length; p++)
                            {
                                var element = so.FindProperty("_ports").GetArrayElementAtIndex(p); var value = ports[p];
                                element.FindPropertyRelative("side").enumValueIndex = (int)value.side;
                                element.FindPropertyRelative("slot").intValue = value.slot;
                                element.FindPropertyRelative("enabled").boolValue = value.enabled;
                                element.FindPropertyRelative("entrance").boolValue = element.FindPropertyRelative("exit").boolValue = true;
                                element.FindPropertyRelative("spawn").vector2Value = value.spawn;
                                element.FindPropertyRelative("triggerSize").vector2Value = value.triggerSize;
                            }
                            so.ApplyModifiedPropertiesWithoutUndo();
                        }
                        Text(definition, "_challengeEvidence", "源接缝存在台阶，需普通跳跃连续越过并回返；保留原危险区、秘密墙及检查点。完整内部路线待验，未评级。");
                        Text(definition, "_normalization", "源相机触发边缘A=19.25/B=20.75 → 固定连接平面x=20；右中/左中锚点(20,-1.25)；关内出生A(18.75,-2.34)/B(21.25,-2.34)。地图与Grid零位移、零重铺。B检查点触发x[20,24]→[21,24]、y[-7,3]→[-4.375,-.375]，恢复(22,-2)→(22.5,-2.34)，保持ID。");
                        var holder = new GameObject("WindwardRoomContent").AddComponent<WindwardRoomContent>(); holder.roomId = roomId;
                        // 原相机与触发器是独立对象，仅在候选制作时复制；运行时保持各自场景身份。
                        var camera = UnityEngine.Object.Instantiate(originalCamera.Registration.gameObject);
                        SceneManager.MoveGameObjectToScene(camera, scene); camera.transform.SetParent(holder.transform, true);
                        var trigger = UnityEngine.Object.Instantiate(originalCamera.gameObject);
                        SceneManager.MoveGameObjectToScene(trigger, scene); trigger.transform.SetParent(holder.transform, true);
                        holder.cameraTrigger = trigger.GetComponent<WindwardRoomCameraTrigger>();
                        Set(holder.cameraTrigger, "_owner", null); Set(holder.cameraTrigger, "_registration", camera.GetComponent<Ember.Camera.EmberCameraRegistration>());
                        var box = trigger.GetComponent<BoxCollider2D>();
                        float cameraY = originalCamera.GetComponent<BoxCollider2D>().bounds.center.y;
                        box.size = new Vector2(40, box.size.y); box.offset = Vector2.zero;
                        box.transform.position = new Vector3(index * 40, cameraY, box.transform.position.z);
                        var portal = new GameObject("Port_" + enabled.Key.Replace('/', '_')).AddComponent<WindwardRoomPortal>();
                        portal.transform.SetParent(holder.transform, false); portal.transform.position = enabled.Anchor(boundary);
                        portal.content = holder; portal.portKey = enabled.Key; portal.side = enabled.side; portal.anchor = enabled.Anchor(boundary);
                        portal.GetComponent<BoxCollider2D>().isTrigger = true; portal.GetComponent<BoxCollider2D>().size = enabled.triggerSize;
                        if (index == 1)
                        {
                            var checkpoint = WindwardLevelAuthoringAdapter.Components<WindwardCheckpoint>(scene).Single();
                            checkpoint.transform.position = new Vector3(22.5f, -2.34f, 0);
                            checkpoint.GetComponent<BoxCollider2D>().size = new Vector2(3, 4);
                            using var so = new SerializedObject(checkpoint); so.FindProperty("_recoveryPosition").vector2Value = checkpoint.transform.position; so.ApplyModifiedPropertiesWithoutUndo();
                        }
                        definition.Validate(); AssetDatabase.CreateAsset(definition, Root + "/Prologue" + letter + ".asset");
                        definitions.Add(definition); EditorSceneManager.SaveScene(scene);
                        report.Add(new { roomId, path, boundary = boundary.ToString(), port = enabled.Key, anchor = enabled.Anchor(boundary).ToString(), spawn = enabled.spawn.ToString(), roots = scene.GetRootGameObjects().Length });
                    }
                    finally { EditorSceneManager.CloseScene(scene, true); }
                }
                var graph = ScriptableObject.CreateInstance<WindwardRoomGraph>();
                graph.nodes = definitions.Select((d, i) => new WindwardRoomNode { room = d, graphPosition = new Vector2(40 + 440 * i, 100), authoredWorldOrigin = new Vector2(i * 40, 0) }).ToArray();
                graph.connections = new[] { new WindwardRoomConnection { fromRoom = definitions[0].RoomId, fromPort = "Right/1", toRoom = definitions[1].RoomId, toPort = "Left/1", bidirectional = true } };
                graph.Validate(); AssetDatabase.CreateAsset(graph, Root + "/PrologueAB_Graph.asset");
                string hostPath = Root + "/PrologueRoomHost.unity";
                if (!AssetDatabase.CopyAsset(sourceLevel.ScenePath, hostPath)) throw new IOException("宿主候选复制失败。");
                var host = EditorSceneManager.OpenScene(hostPath, OpenSceneMode.Additive);
                try
                {
                    var player = WindwardLevelAuthoringAdapter.Components<PlayerController>(host).Single();
                    var scope = WindwardLevelAuthoringAdapter.Components<GameSceneScope>(host).Single();
                    var presentation = scope.GetComponent<WindwardRoomPresentation>();
                    var cameraParticipant = scope.GetComponent<Game.PlayerCamera.PlayerCameraParticipant>();
                    var cameraSo = new SerializedObject(cameraParticipant);
                    var fallbackRoot = ((Component)cameraSo.FindProperty("_camera").objectReferenceValue).transform.root.gameObject;
                    foreach (var root in host.GetRootGameObjects())
                        if (root != player.gameObject && root != scope.gameObject && root != fallbackRoot &&
                            root.name != "WindwardOriginalPresentation" && root.GetComponent<Game.Entity.EntityRegion2D>() == null)
                            UnityEngine.Object.DestroyImmediate(root);
                    var originalPresentation = host.GetRootGameObjects().Single(r => r.name == "WindwardOriginalPresentation");
                    foreach (Transform child in originalPresentation.transform.Cast<Transform>().ToArray())
                        if (child.GetComponent<SpriteRenderer>() == null && child.GetComponent<AudioSource>() == null) UnityEngine.Object.DestroyImmediate(child.gameObject);
                    using (var so = new SerializedObject(presentation)) { so.FindProperty("_rooms").arraySize = 0; so.ApplyModifiedPropertiesWithoutUndo(); }
                    var chapter = scope.gameObject.AddComponent<WindwardRoomChapterParticipant>();
                    Set(chapter, "_presentation", presentation); Set(chapter, "_life", player.GetComponent<WindwardLife>());
                    using (var so = new SerializedObject(scope))
                    {
                        var p = so.FindProperty("_participants"); var old = Enumerable.Range(0, p.arraySize).Select(i => p.GetArrayElementAtIndex(i).objectReferenceValue).ToArray();
                        p.arraySize = old.Length + 1; p.GetArrayElementAtIndex(0).objectReferenceValue = chapter;
                        for (int i = 0; i < old.Length; i++) p.GetArrayElementAtIndex(i + 1).objectReferenceValue = old[i];
                        so.ApplyModifiedPropertiesWithoutUndo();
                    }
                    EditorSceneManager.SaveScene(host);
                }
                finally { EditorSceneManager.CloseScene(host, true); }
                foreach (int start in new[] { 0, 1 }) foreach (bool neighbors in new[] { false, true }) foreach (int state in new[] { 0, 1, 2 })
                {
                    string label = (start == 0 ? "A" : "B") + (neighbors ? "_Adjacent" : "_Single") + new[] { "_Locked", "_Ready", "_Spent" }[state];
                    var preset = ScriptableObject.CreateInstance<WindwardRoomTrial>(); preset.graph = graph;
                    preset.startRoom = definitions[start].RoomId; preset.startPort = start == 0 ? "Right/1" : "Left/1";
                    preset.includeNeighbors = neighbors; preset.waveUnlocked = state != 0; preset.waveUses = state == 1 ? 1 : 0;
                    preset.initialHealth = sourceLevel.PlayerConfig.Scheme.Life.Initial;
                    AssetDatabase.CreateAsset(preset, Root + "/" + label + "_Trial.asset");
                    var config = UnityEngine.Object.Instantiate(sourceLevel.PlayerConfig); config.name = label + "_Config";
                    Text(config, "_scene", "PrologueRoomHost"); config.Configure(config.Graph, definitions[start].Port(preset.startPort).spawn);
                    AssetDatabase.CreateAsset(config, Root + "/" + label + "_Config.asset");
                    var level = UnityEngine.Object.Instantiate(sourceLevel); level.name = label;
                    Text(level, "_levelId", "windward-room-sample-" + label.ToLowerInvariant()); Text(level, "_scenePath", hostPath);
                    Text(level, "_entrySpawnId", "room-port/" + preset.startRoom + "/" + preset.startPort);
                    Set(level, "_playerConfig", config); Set(level, "_next", null); Set(level, "_roomTrial", preset);
                    AssetDatabase.CreateAsset(level, Root + "/" + label + "_Level.asset");
                }
                File.WriteAllText("docs/implementation/evidence/stage2-room-product-20261028/candidate-creation.json", Newtonsoft.Json.JsonConvert.SerializeObject(report, Newtonsoft.Json.Formatting.Indented));
                return Root;
            }
            finally { EditorSceneManager.CloseScene(source, true); }
        }
    }
}
