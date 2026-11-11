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
    public static partial class WindwardForestCanopyBuilder
    {
        private static void SetSpans(WindwardRoomDefinition room, params WindwardRoomEdgeSpan[] spans)
        {
            using var so = new SerializedObject(room); var list = so.FindProperty("_edgeSpans"); list.arraySize = spans.Length;
            for (int i = 0; i < spans.Length; i++) { var p = list.GetArrayElementAtIndex(i); p.FindPropertyRelative("side").enumValueIndex = (int)spans[i].side; p.FindPropertyRelative("min").floatValue = spans[i].min; p.FindPropertyRelative("max").floatValue = spans[i].max; }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        private static void EnablePort(WindwardRoomDefinition room, WindwardRoomSide side, int slot, Vector2 spawn, Vector2 size)
        {
            using var so = new SerializedObject(room); var list = so.FindProperty("_ports");
            for (int i = 0; i < list.arraySize; i++)
            {
                var p = list.GetArrayElementAtIndex(i);
                if (p.FindPropertyRelative("side").enumValueIndex != (int)side || p.FindPropertyRelative("slot").intValue != slot) continue;
                p.FindPropertyRelative("enabled").boolValue = p.FindPropertyRelative("entrance").boolValue = p.FindPropertyRelative("exit").boolValue = true;
                p.FindPropertyRelative("spawn").vector2Value = spawn; p.FindPropertyRelative("triggerSize").vector2Value = size;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        private static object SyncScene(WindwardRoomDefinition room, int index)
        {
            var scene = EditorSceneManager.OpenScene(room.ContentScenePath, OpenSceneMode.Additive);
            try
            {
                var content = Components<WindwardRoomContent>(scene).Single(); var box = content.cameraTrigger.GetComponent<BoxCollider2D>(); Physics2D.SyncTransforms();
                var before = box.bounds; var min = before.min; var max = before.max;
                if (index == 3) max.y = 43.75f;
                else if (index == 4) { min.x = 51; max.x = 91; min.y = 43.75f; }
                else if (index == 5) min.x = 91;
                box.transform.position = new Vector3((min.x + max.x) / 2, (min.y + max.y) / 2, box.transform.position.z); box.offset = Vector2.zero; box.size = new Vector2(max.x - min.x, max.y - min.y);
                foreach (var port in room.Ports.Where(p => p.enabled))
                {
                    var portal = Components<WindwardRoomPortal>(scene).SingleOrDefault(p => p.portKey == port.Key);
                    if (portal == null) { portal = new GameObject("Port_" + port.Key.Replace('/', '_')).AddComponent<WindwardRoomPortal>(); portal.transform.SetParent(content.transform, false); }
                    portal.transform.position = room.Anchor(port); portal.content = content; portal.portKey = port.Key; portal.side = port.side; portal.anchor = room.Anchor(port);
                    portal.GetComponent<BoxCollider2D>().isTrigger = true; portal.GetComponent<BoxCollider2D>().size = port.triggerSize;
                }
                EditorSceneManager.SaveScene(scene);
                return new { path = room.ContentScenePath, before = new[] { before.min.x, before.min.y, before.max.x, before.max.y }, after = new[] { min.x, min.y, max.x, max.y }, cameraPoseMoved = false };
            }
            finally { EditorSceneManager.CloseScene(scene, true); }
        }
        private static string Alternate(int index, WindwardRoomPort port) => index switch {
            1 when port.side == WindwardRoomSide.Top => "_Top", 2 when port.side == WindwardRoomSide.Bottom => "_Bottom",
            3 when port.side == WindwardRoomSide.Top => "_Top", 4 when port.side == WindwardRoomSide.Right => "_Right", _ => "" };
        public static string CreateWiring()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardForestCanopyWiring.CreateWiring");

            RequireIdle();
            if (!AssetDatabase.IsValidFolder(Root) || AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root + "/ForestCanopy_Graph.asset")) != null) throw new InvalidOperationException("Missing content or wiring already exists.");
            var rooms = Names.Select(n => AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root + "/" + n + ".asset"))).ToArray();
            if (rooms.Any(r => r == null)) throw new InvalidOperationException("Incomplete content creation.");
            var active = SceneManager.GetActiveScene(); var mapping = new List<object>();
            try
            {
                var old = rooms[3].ConnectionBoundary;
                using (var so = new SerializedObject(rooms[3])) { so.FindProperty("_connectionBoundary").rectValue = new Rect(old.x, old.y, old.width, 43.75f - old.y); so.ApplyModifiedPropertiesWithoutUndo(); }
                SetSpans(rooms[3], new WindwardRoomEdgeSpan { side = WindwardRoomSide.Left, min = old.yMin, max = old.yMax });
                SetSpans(rooms[4], new WindwardRoomEdgeSpan { side = WindwardRoomSide.Bottom, min = 76.5f, max = 83.5f }, new WindwardRoomEdgeSpan { side = WindwardRoomSide.Right, min = 57.75f, max = 63.75f });
                SetSpans(rooms[5], new WindwardRoomEdgeSpan { side = WindwardRoomSide.Left, min = 57.75f, max = 63.75f });
                EnablePort(rooms[3], WindwardRoomSide.Top, 1, new Vector2(80, 40.66f), new Vector2(10, 1));
                EnablePort(rooms[4], WindwardRoomSide.Bottom, 1, new Vector2(80, 45.66f), new Vector2(10, 1));
                EnablePort(rooms[4], WindwardRoomSide.Right, 1, new Vector2(89.5f, 58.66f), new Vector2(1, 6));
                EnablePort(rooms[5], WindwardRoomSide.Left, 1, new Vector2(96.5f, 58.66f), new Vector2(1, 6));
                Text(rooms[3], "_validationStatus", "旧左口/主路证据保持；新上接口候选待本轮运行，未评级");
                Text(rooms[4], "_validationStatus", "下口/右口及原螳螂载具接线已制作，运行待验，未评级");
                Text(rooms[5], "_validationStatus", "左口及原反向蘑菇/塌陷平台已制作，运行待验，未评级");
                Text(rooms[3], "_normalization", rooms[3].Ports.Single(p => p.Key == "Left/1").spawn + "旧左口与实际锚点保持；连接框仅上沿41.416668→43.75，Left固定区段保留旧整边值；新增Top/1(80,43.75)，出生(80,40.66)，10×1覆盖原单向平台入口及回落余量。地图/限位形状不变。");
                Text(rooms[4], "_normalization", "原下方单向平台通道x76—83保持；Bottom固定区段[76.5,83.5]三等分，Bottom/1(80,43.75)，出生(80,45.66)。原右通道固定段y[57.75,63.75]，Right/1(91,60.75)，出生(89.5,58.66)，1×6覆盖真实台阶出口。相机检测下沿45→43.75、左右边51/91，静态镜头姿态不变；检查点只落地修正。");
                Text(rooms[5], "_normalization", "Left固定区段y[57.75,63.75]三等分，Left/1(91,60.75)，出生内移至(96.5,58.66)，1×6覆盖原左通道。镜头检测左边91.75→91；地形、静态镜头及原机关完整保持，检查点只修正恢复y59.75→58.66。");
                for (int i = 3; i < 6; i++) { rooms[i].Validate(); mapping.Add(new { rooms[i].RoomId, boundary = new[] { rooms[i].ConnectionBoundary.x, rooms[i].ConnectionBoundary.y, rooms[i].ConnectionBoundary.width, rooms[i].ConnectionBoundary.height }, spans = rooms[i].EdgeSpans, ports = rooms[i].Ports.Where(p => p.enabled).Select(p => new { p.Key, anchor = new[] { rooms[i].Anchor(p).x, rooms[i].Anchor(p).y }, spawn = new[] { p.spawn.x, p.spawn.y }, size = new[] { p.triggerSize.x, p.triggerSize.y } }).ToArray(), scene = SyncScene(rooms[i], i) }); AssetDatabase.SaveAssetIfDirty(rooms[i]); }
                var oldGraph = AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardForestBranchBuilder.Root + "/ForestBranch_Graph.asset"));
                var graph = ScriptableObject.CreateInstance<WindwardRoomGraph>(); graph.nodes = rooms.Select(r => new WindwardRoomNode { room = r, authoredWorldOrigin = Vector2.zero }).ToArray();
                graph.connections = oldGraph.connections.Select(c => new WindwardRoomConnection { fromRoom = c.fromRoom, fromPort = c.fromPort, toRoom = c.toRoom, toPort = c.toPort, bidirectional = c.bidirectional }).Concat(new[] {
                    new WindwardRoomConnection { fromRoom = Ids[3], fromPort = "Top/1", toRoom = Ids[4], toPort = "Bottom/1" },
                    new WindwardRoomConnection { fromRoom = Ids[4], fromPort = "Right/1", toRoom = Ids[5], toPort = "Left/1" } }).ToArray();
                graph.Validate(); AssetDatabase.CreateAsset(graph, Root + "/ForestCanopy_Graph.asset"); WindwardRoomBoard.Arrange(graph); AssetDatabase.SaveAssetIfDirty(graph);
                var source = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Levels/Windward/forestLevel.asset")); int count = 0;
                for (int i = 0; i < rooms.Length; i++) foreach (var port in rooms[i].Ports.Where(p => p.enabled)) foreach (bool neighbors in new[] { false, true }) foreach (int state in new[] { 0, 1, 2 })
                {
                    string label = Names[i] + Alternate(i, port) + (neighbors ? "_Adjacent" : "_Single") + new[] { "_Locked", "_Ready", "_Spent" }[state];
                    string path = Root + "/" + label;
                    if (AssetDatabase.LoadMainAssetAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path + "_Level.asset")) != null) throw new InvalidOperationException("Duplicate preset: " + label);
                    var trial = ScriptableObject.CreateInstance<WindwardRoomTrial>(); trial.graph = graph; trial.startRoom = Ids[i]; trial.startPort = port.Key; trial.includeNeighbors = neighbors; trial.waveUnlocked = state != 0; trial.waveUses = state == 1 ? 1 : 0; trial.initialHealth = source.PlayerConfig.Scheme.Life.Initial;
                    AssetDatabase.CreateAsset(trial, path + "_Trial.asset");
                    var config = UnityEngine.Object.Instantiate(source.PlayerConfig); Text(config, "_scene", "ForestCanopyHost"); config.Configure(config.Graph, port.spawn); AssetDatabase.CreateAsset(config, path + "_Config.asset");
                    var level = UnityEngine.Object.Instantiate(source); level.name = "森林上层 " + label; Text(level, "_levelId", "windward-forest-canopy-" + label.ToLowerInvariant()); Text(level, "_scenePath", Root + "/ForestCanopyHost.unity"); Reference(level, "_playerConfig", config); Reference(level, "_roomTrial", trial); Reference(level, "_next", null); AssetDatabase.CreateAsset(level, path + "_Level.asset"); count++;
                }
                File.WriteAllText(Evidence + "/interface-wiring.json", Newtonsoft.Json.JsonConvert.SerializeObject(new { status = "Fixed edge-span candidate; runtime verification pending", presets = count, mapping }, Newtonsoft.Json.Formatting.Indented));
                return Root + "/ForestCanopy_Graph.asset";
            }
            finally { if (active.IsValid() && active.isLoaded) SceneManager.SetActiveScene(active); }
        }
    }
}
