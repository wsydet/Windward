using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace Game.WindwardFlow.Editor
{
    public static class WindwardConnectionClosureBuilder
    {
        public const string Root = WindwardAuthoringAssets.Root + "/ConnectionClosure20261031";
        public const string Evidence = "docs/implementation/evidence/stage2-connection-closure-20261031";
        public const string P = "wwr-forest-f832ece3672dc63f", W = "wwr-forest-ed582e94a0975415";
        private static void Idle()
        {
            if (Application.dataPath != "C:/Users/wuyu/My/Windward/Assets" || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorUtility.scriptCompilationFailed)
                throw new InvalidOperationException("需要已编译的目标Windward编辑模式。");
            for (int i = 0; i < SceneManager.sceneCount; i++) if (SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("保留未保存场景。");
        }
        private static void Text(UnityEngine.Object target, string field, string value)
        { using var so = new SerializedObject(target); so.FindProperty(field).stringValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
        private static void Ref(UnityEngine.Object target, string field, UnityEngine.Object value)
        { using var so = new SerializedObject(target); so.FindProperty(field).objectReferenceValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
        private static void Write(string name, object value)
        { string path = Evidence + "/" + name; if (File.Exists(path)) throw new IOException("保留旧回执：" + path); File.WriteAllText(path, Newtonsoft.Json.JsonConvert.SerializeObject(value, Newtonsoft.Json.Formatting.Indented)); }
        public static WindwardRoomGraph Graph(string theme) => AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root + "/" + theme + "/" + theme + "_Graph.asset"));
        private static T[] Components<T>(Scene scene) where T : Component => WindwardLevelAuthoringAdapter.Components<T>(scene).ToArray();
        public static string Wire()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardConnectionClosureBuilder.Wire");

            Idle(); if (File.Exists(Evidence + "/wiring-complete.json")) throw new InvalidOperationException("候选已接线，不重放。");
            if (!File.Exists(Evidence + "/copy-request.json")) throw new InvalidOperationException("缺少保护与复制回执。");
            foreach (string theme in new[] { "Prologue", "Forest", "Summit" })
            {
                var graph = Graph(theme); graph.Validate();
                if (graph.nodes.Any(n => !n.room.ContentScenePath.StartsWith(Root + "/", StringComparison.Ordinal))) throw new InvalidOperationException("副本仍引用旧内容。");
            }
            Forest(); Summit(); Chapters();
            Write("wiring-complete.json", new { root = Root, forestConnections = Graph("Forest").connections.Length, summitConnections = Graph("Summit").connections.Length, status = "制作接线完成；短Edit和运行验收待完成，不采用正式路线" });
            return Evidence + "/wiring-complete.json";
        }
        private static void ConfigurePort(WindwardRoomDefinition room, WindwardRoomSide side, Vector2 spawn)
        {
            using var so = new SerializedObject(room); var ports = so.FindProperty("_ports");
            int i = Array.FindIndex(room.Ports, p => p.side == side && p.slot == 1); var p = ports.GetArrayElementAtIndex(i);
            p.FindPropertyRelative("enabled").boolValue = true; p.FindPropertyRelative("entrance").boolValue = p.FindPropertyRelative("exit").boolValue = true;
            p.FindPropertyRelative("spawn").vector2Value = spawn; p.FindPropertyRelative("triggerSize").vector2Value = new Vector2(2, 5);
            var spans = so.FindProperty("_edgeSpans"); int at = spans.arraySize; spans.arraySize++;
            var span = spans.GetArrayElementAtIndex(at); span.FindPropertyRelative("side").enumValueIndex = (int)side; span.FindPropertyRelative("unit").intValue = 0;
            span.FindPropertyRelative("min").floatValue = 264; span.FindPropertyRelative("max").floatValue = 270;
            var rect = room.ConnectionBoundary; so.FindProperty("_connectionBoundary").rectValue = side == WindwardRoomSide.Top ? new Rect(rect.x, rect.y, rect.width, 166.75f - rect.y) : new Rect(rect.x, 166.75f, rect.width, rect.yMax - 166.75f);
            so.ApplyModifiedPropertiesWithoutUndo(); room.Validate();
        }
        private static void Forest()
        {
            var graph = Graph("Forest"); var a = graph.Room(P); var b = graph.Room(W);
            ConfigurePort(a, WindwardRoomSide.Top, new Vector2(265, 166.66f)); ConfigurePort(b, WindwardRoomSide.Bottom, new Vector2(264, 173.66f));
            graph.connections = graph.connections.Concat(new[] { new WindwardRoomConnection { fromRoom = P, fromPort = "Top/1", toRoom = W, toPort = "Bottom/1", bidirectional = true } }).ToArray();
            var rows = new List<object>(); var active = SceneManager.GetActiveScene();
            foreach (var room in new[] { a, b })
            {
                var scene = EditorSceneManager.OpenScene(room.ContentScenePath, OpenSceneMode.Additive);
                try
                {
                    foreach (var map in Components<Tilemap>(scene))
                    {
                        var cells = map.cellBounds.allPositionsWithin; var clear = new List<Vector3Int>();
                        foreach (var cell in cells) if (map.HasTile(cell))
                        {
                            var p = map.GetCellCenterWorld(cell);
                            if (p.x > 266 && p.x < 268 && p.y > 163.75f && p.y < 172.75f)
                            { rows.Add(new { room = room.RoomId, root = map.transform.root.name, cell = new[] { cell.x, cell.y, cell.z }, world = new[] { p.x, p.y }, oldTile = AssetDatabase.GetAssetPath(map.GetTile(cell)), oldCollision = map.GetColliderType(cell).ToString(), target = "two-unit vertical passage; no hazard/mechanism changes" }); clear.Add(cell); }
                        }
                        foreach (var cell in clear) map.SetTile(cell, null);
                    }
                    foreach (var c in Components<TilemapCollider2D>(scene)) c.ProcessTilemapChanges();
                    foreach (var c in Components<CompositeCollider2D>(scene)) c.GenerateGeometry();
                    var content = Components<WindwardRoomContent>(scene).Single(); var box = content.cameraTrigger.GetComponent<BoxCollider2D>();
                    box.transform.position = room.ConnectionBoundary.center; box.offset = Vector2.zero; box.size = room.ConnectionBoundary.size;
                    WindwardRoomAuthoring.SyncEndpoints(room); EditorSceneManager.SaveScene(scene);
                }
                finally { EditorSceneManager.CloseScene(scene, true); SceneManager.SetActiveScene(active); }
                Text(room, "_validationStatus", "2026-10-31新竖口候选：仅制作接线，实际通行/恢复待验；未评级"); AssetDatabase.SaveAssetIfDirty(room);
            }
            graph.Validate(); EditorUtility.SetDirty(graph); AssetDatabase.SaveAssetIfDirty(graph);
            Write("forest-port-mapping-r1.json", new { from = P, to = W, portA = "Top/1", portB = "Bottom/1", oldPlanes = new[] { 165.75f, 167.75f }, newPlane = 166.75f, span = new[] { 264, 270 }, anchor = new[] { 267, 166.75f }, shaft = new[] { 266, 268, 163.75f, 172.75f }, spawnA = new[] { 265, 166.66f }, spawnB = new[] { 264, 173.66f }, tileEdits = rows, scope = "Fresh closure candidate only. Local roof/floor opening; unchanged hazards, mushrooms, CPs and camera poses. Old content and evidence retained. Runtime and affected neighbors pending." });
        }
        private static void Summit()
        {
            var graph = Graph("Summit"); var room = graph.nodes[0].room; var active = SceneManager.GetActiveScene(); var scene = EditorSceneManager.OpenScene(room.ContentScenePath, OpenSceneMode.Additive);
            try
            {
                if (scene.GetRootGameObjects().Any(g => g.name == "__WindwardSummitWalkSeam")) throw new InvalidOperationException("接缝已存在。");
                var floor = Components<CompositeCollider2D>(scene).Single(c => c.transform.root.name == "summit/1873305656/tilemap-6271823670962273789");
                var seam = new GameObject("__WindwardSummitWalkSeam"); SceneManager.MoveGameObjectToScene(seam, scene); seam.layer = floor.gameObject.layer;
                var polygon = seam.AddComponent<PolygonCollider2D>(); polygon.sharedMaterial = floor.sharedMaterial;
                polygon.points = new[] { new Vector2(17.5f, 1.5f), new Vector2(22.5f, 1.5f), new Vector2(22.5f, 1.73f), new Vector2(21, 1.79f), new Vector2(19, 1.79f), new Vector2(17.5f, 1.73f) };
                EditorSceneManager.SaveScene(scene);
                Write("summit-walk-seam-r1.json", new { room = room.RoomId, scene = scene.path, sourceContour = new[] { 19.9999714f, 1.75f, 20, 1.74997091f }, polygon = polygon.points.Select(p => new[] { p.x, p.y }).ToArray(), layer = seam.layer, reason = "Local authored bevel cap covers two separate Composite end faces; max floor rise0.04, ends0.02 below original support. No player movement/feel/collider edits, no original tile or prefab changes.", runtime = "Pending pure walking both ways; ordinary jump evidence remains historical" });
            }
            finally { EditorSceneManager.CloseScene(scene, true); SceneManager.SetActiveScene(active); }
        }
        private static WindwardLevel Entry(string theme, bool local)
        {
            var graph = Graph(theme); var room = graph.nodes[local ? graph.nodes.Length - 1 : 0].room;
            var original = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root + "/" + theme + "/Trials/" + room.name + "/Adjacent_Ready_Level.asset"));
            var trial = UnityEngine.Object.Instantiate(original.RoomTrial); var config = UnityEngine.Object.Instantiate(original.PlayerConfig); var level = UnityEngine.Object.Instantiate(original);
            string name = theme + (local ? "ExitLocal" : "Chapter"); trial.name = name + "Trial"; config.name = name + "Config"; level.name = name;
            AssetDatabase.CreateAsset(trial, Root + "/Chapters/" + name + "Trial.asset"); AssetDatabase.CreateAsset(config, Root + "/Chapters/" + name + "Config.asset");
            Text(level, "_levelId", "windward-closure-route-" + name.ToLowerInvariant()); Text(level, "_entrySpawnId", level.LevelId + ".entry"); Ref(level, "_roomTrial", trial); Ref(level, "_playerConfig", config); Ref(level, "_next", null);
            AssetDatabase.CreateAsset(level, Root + "/Chapters/" + name + ".asset"); return level;
        }
        private static void Chapters()
        {
            WindwardAuthoringAssets.EnsureFolder(Root + "/Chapters"); var themes = new[] { "Prologue", "Forest", "Summit" };
            var entries = themes.Select(t => Entry(t, false)).ToArray(); var locals = themes.Select(t => Entry(t, true)).ToArray();
            for (int i = 0; i < 3; i++) { Ref(entries[i], "_next", i == 2 ? null : entries[i + 1]); Ref(locals[i], "_next", i == 2 ? null : entries[i + 1]); AssetDatabase.SaveAssetIfDirty(entries[i]); AssetDatabase.SaveAssetIfDirty(locals[i]); }
            var route = ScriptableObject.CreateInstance<WindwardChapterRoute>(); route.first = entries[0];
            route.links = themes.Select((t, i) => new WindwardChapterLink { id = t.ToLowerInvariant() + (i == 2 ? "-ending" : "-" + themes[i + 1].ToLowerInvariant()), sourceRoom = Graph(t).nodes.Last().room.RoomId, source = entries[i], destination = i == 2 ? null : entries[i + 1], ending = i == 2, localTestSources = new[] { locals[i] } }).ToArray();
            route.Validate(); AssetDatabase.CreateAsset(route, Root + "/Chapters/ThreeThemeRoute.asset"); AssetDatabase.SaveAssetIfDirty(route);
            foreach (var level in entries.Concat(locals)) { Ref(level, "_chapterRoute", route); AssetDatabase.SaveAssetIfDirty(level); }
            var active = SceneManager.GetActiveScene(); var rows = new List<object>();
            for (int i = 0; i < 3; i++)
            {
                var room = Graph(themes[i]).nodes.Last().room; var scene = EditorSceneManager.OpenScene(room.ContentScenePath, OpenSceneMode.Additive);
                try
                {
                    var content = Components<WindwardRoomContent>(scene).Single(); var legacy = Components<WindwardExit>(scene).SingleOrDefault(); GameObject holder;
                    if (legacy != null) { if (legacy.enabled) throw new InvalidOperationException("保留正式旧出口启用状态，停止接线。"); holder = legacy.gameObject; }
                    else { holder = new GameObject("__WindwardChapterExit_PrologueForest"); SceneManager.MoveGameObjectToScene(holder, scene); holder.transform.position = new Vector3(142.007477f, 21.68597f); var box = holder.AddComponent<BoxCollider2D>(); box.isTrigger = true; box.size = new Vector2(1, 15.5f); }
                    var gate = holder.AddComponent<WindwardChapterExit>(); gate.route = route; gate.content = content; EditorSceneManager.SaveScene(scene);
                    rows.Add(new { theme = themes[i], room = room.RoomId, scene = scene.path, sourceLevel = entries[i].LevelId, localLevel = locals[i].LevelId, next = i == 2 ? "ending" : entries[i + 1].LevelId, originalExit = legacy != null ? legacy.name : "original prologue host exit remains disabled; same geometry used in D content", position = new[] { holder.transform.position.x, holder.transform.position.y }, bounds = holder.GetComponent<BoxCollider2D>().bounds.ToString("R") });
                }
                finally { EditorSceneManager.CloseScene(scene, true); SceneManager.SetActiveScene(active); }
            }
            Write("chapter-route-r1.json", new { route = AssetDatabase.GetAssetPath(route), rows, policy = "Explicit chapter transaction using existing TransferExitAsync/EnterAsync/ending. Same run/product progress; host/player session replaced by existing chapter lifecycle, never simultaneous duplicate owners. Ordinary room crossings remain in same player session. Trial Ready arrival states are explicit test fixtures, not formal ability unlock/persistence. No formal route adoption." });
        }
    }
}
