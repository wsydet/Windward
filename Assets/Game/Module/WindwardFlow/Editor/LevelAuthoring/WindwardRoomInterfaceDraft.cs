using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Game.WindwardFlow.Editor
{
    /// <summary>创建和编辑共用的暂存参数；应用前不改房间、图或场景。</summary>
    [Serializable]
    public sealed class WindwardRoomInterfaceDraft
    {
        [Serializable] public sealed class Entry
        {
            public string id = "opening-" + Guid.NewGuid().ToString("N");
            public string singleKey;
            public string previousKey;
            public WindwardRoomSide side = WindwardRoomSide.Left;
            public int firstSlot = 1, slotCount = 1;
            public bool entrance = true, exit = true;
            public bool allowMiddleOnly;
            public WindwardRoomPassage passage = WindwardRoomPassage.Walk;
            public float bottomExitGapOffset;
            public Vector2 spawn;
        }
        public int geometryVersion = WindwardRoomPuzzleStandard.Version;
        public Vector2Int size = Vector2Int.one;
        public Vector2 origin;
        public bool dedicatedPair;
        public string dedicatedGroup;
        public List<Entry> entries = new();
        [NonSerialized] internal string confirmedProposal;
        public static WindwardRoomInterfaceDraft Capture(WindwardRoomDefinition room)
        {
            var draft = new WindwardRoomInterfaceDraft { size = room.AuthoringSize, origin = room.ConnectionBoundary.min, geometryVersion = room.PuzzleGeometryVersion > 0 ? room.PuzzleGeometryVersion : WindwardRoomPuzzleStandard.Version,
                dedicatedPair = room.HasDedicatedOpenings, dedicatedGroup = room.DedicatedConnectionGroup };
            draft.entries.AddRange(room.Openings.Select(o => new Entry { id = o.id, side = o.side, firstSlot = o.firstSlot,
                slotCount = o.slotCount, allowMiddleOnly = o.allowMiddleOnly, entrance = o.entrance, exit = o.exit, passage = o.passage, spawn = o.spawn, bottomExitGapOffset = o.bottomExitGapOffset }));
            draft.entries.AddRange(room.Ports.Where(p => p.enabled).Select(p => new Entry { id = p.Key, singleKey = p.Key,
                side = p.side, firstSlot = p.slot, entrance = p.entrance, exit = p.exit, passage = p.passage, spawn = p.spawn, bottomExitGapOffset = p.bottomExitGapOffset }));
            return draft;
        }
        public Rect Boundary => WindwardRoomPuzzleStandard.Boundary(origin, size, geometryVersion);
        public void Configure(WindwardRoomDefinition room)
        {
            if (dedicatedPair || room.HasDedicatedOpenings)
                throw new InvalidOperationException("专用配对积木须通过成对事务修改；普通接口编辑不能丢弃指定口位/对侧身份。");
            if (size.x < 1 || size.y < 1 || size.x > 64 || size.y > 64 || !float.IsFinite(origin.x) || !float.IsFinite(origin.y))
                throw new InvalidOperationException("宽高须为1—64的整数，世界原点须有限。");
            if (entries.Any(e => e == null || string.IsNullOrWhiteSpace(e.id)) || entries.Select(e => e.id).Distinct().Count() != entries.Count)
                throw new InvalidOperationException("接口身份不可缺失或重复。");
            var ports = new List<WindwardRoomPort>(); var openings = new List<WindwardRoomOpening>();
            foreach (WindwardRoomSide side in Enum.GetValues(typeof(WindwardRoomSide)))
                for (int slot = 0; slot < WindwardRoomPuzzleStandard.SlotsPerUnit(side,geometryVersion) * (side is WindwardRoomSide.Top or WindwardRoomSide.Bottom ? size.x : size.y); slot++)
                    ports.Add(new WindwardRoomPort { side = side, slot = slot, enabled = false });
            foreach (var entry in entries)
            {
                int count = WindwardRoomPuzzleStandard.SlotsPerUnit(entry.side,geometryVersion) * (entry.side is WindwardRoomSide.Top or WindwardRoomSide.Bottom ? size.x : size.y);
                if (!Enum.IsDefined(typeof(WindwardRoomSide), entry.side) || entry.firstSlot < 0 || entry.slotCount < 1 || entry.firstSlot + entry.slotCount > count || !entry.entrance && !entry.exit)
                    throw new InvalidOperationException(entry.id + "：槽组越界或方向为空。");
                bool horizontal = entry.side is WindwardRoomSide.Top or WindwardRoomSide.Bottom;
                var aperture=WindwardRoomPuzzleStandard.Aperture(Boundary,size,entry.side,entry.firstSlot,entry.slotCount,geometryVersion);
                float min=horizontal?aperture.xMin:aperture.yMin,max=horizontal?aperture.xMax:aperture.yMax;
                if (entry.entrance)
                {
                    var half = room.AuthoringFootprint * .5f;
                    if (!float.IsFinite(entry.spawn.x) || !float.IsFinite(entry.spawn.y) ||
                        entry.spawn.x - half.x < Boundary.xMin || entry.spawn.x + half.x > Boundary.xMax ||
                        entry.spawn.y - half.y < Boundary.yMin || entry.spawn.y + half.y > Boundary.yMax ||
                        (horizontal ? entry.spawn.x - half.x : entry.spawn.y - half.y) < min ||
                        (horizontal ? entry.spawn.x + half.x : entry.spawn.y + half.y) > max)
                        throw new InvalidOperationException(entry.id + "：入口到达点须在房内，完整玩家沿开口轴位于所占槽组内；支撑/危险区另由实际内容检查。");
                }
                if (!string.IsNullOrEmpty(entry.singleKey))
                {
                    var port = ports.Single(p => p.Key == entry.singleKey);
                    if (entry.slotCount != 1 || port.side != entry.side || port.slot != entry.firstSlot)
                        throw new InvalidOperationException(entry.id + "：旧单槽移动/扩宽须先单列身份映射，不能静默改ID。");
                    port.enabled = true; port.entrance = entry.entrance; port.exit = entry.exit; port.passage = entry.passage; port.spawn = entry.spawn; port.bottomExitGapOffset = entry.bottomExitGapOffset;
                    port.triggerSize = horizontal ? new Vector2(max - min, 1) : new Vector2(1, max - min);
                }
                else openings.Add(new WindwardRoomOpening { id = entry.id, side = entry.side, firstSlot = entry.firstSlot,
                    slotCount = entry.slotCount, allowMiddleOnly = entry.allowMiddleOnly, entrance = entry.entrance, exit = entry.exit, passage = entry.passage,
                    min = min, max = max, thickness = 1, spawn = entry.spawn, bottomExitGapOffset = entry.bottomExitGapOffset });
            }
            var so = new SerializedObject(room);
            so.FindProperty("_portLayout").enumValueIndex = (int)WindwardRoomPortLayout.ScreenPerimeter;
            so.FindProperty("_portGridSize").vector2IntValue = size; so.FindProperty("_authoringSize").vector2IntValue = size;
            so.FindProperty("_connectionBoundary").rectValue = Boundary;
            so.FindProperty("_puzzleGeometryVersion").intValue = geometryVersion;
            so.FindProperty("_edgeSpans").arraySize = 0;
            so.ApplyModifiedPropertiesWithoutUndo();
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(new Data { _ports = ports.ToArray(), _openings = openings.ToArray() }), room);
            room.afterAbilityPorts = (room.afterAbilityPorts ?? Array.Empty<string>()).Select(key => entries.FirstOrDefault(e => e.previousKey == key)?.id ?? key).ToArray();
        }
        [Serializable] private sealed class Data { public WindwardRoomPort[] _ports; public WindwardRoomOpening[] _openings; }
        public string[] Problems(WindwardRoomDefinition room)
        {
            var copy = UnityEngine.Object.Instantiate(room);
            try
            {
                Configure(copy); copy.Validate();
                if (copy.AbilityProfile != null) new WindwardRoomAbilityRoute(copy);
                if (copy.HasDefaultSpawn && !Boundary.Contains(copy.DefaultSpawn)) return new[] { "默认出生点位于新边界外；请先显式修改出生点。" };
                foreach (var p in copy.ActiveEndpoints.Where(p => p.entrance))
                    if (!Boundary.Contains(p.spawn)) return new[] { p.Key + "：入口出生点位于新边界外。" };
                return Array.Empty<string>();
            }
            catch (Exception error) { return new[] { error.Message }; }
            finally { UnityEngine.Object.DestroyImmediate(copy); }
        }
        public WindwardRoomConnection[] Affected(WindwardRoomGraph graph, WindwardRoomDefinition room)
        {
            if (graph == null) return Array.Empty<WindwardRoomConnection>();
            var probe = UnityEngine.Object.Instantiate(room);
            try
            {
                Configure(probe); probe.Validate();
                return graph.connections.Where(c => c.fromRoom == room.RoomId || c.toRoom == room.RoomId).Where(c => {
                    try {
                        var a = c.fromRoom == room.RoomId ? probe : graph.Room(c.fromRoom);
                        var b = c.toRoom == room.RoomId ? probe : graph.Room(c.toRoom);
                        return WindwardRoomPuzzleAssembly.PairProblem(graph, a, c.Endpoint(a), b, c.Endpoint(b), c.bidirectional, Array.Empty<WindwardRoomConnection>()) != null;
                    } catch { return true; }
                }).ToArray();
            }
            finally { UnityEngine.Object.DestroyImmediate(probe); }
        }
        public void Apply(WindwardRoomDefinition room, WindwardRoomGraph graph, bool detachAffected)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) throw new InvalidOperationException("请在编译完成的编辑模式应用。");
            var problems = Problems(room); if (problems.Length > 0) throw new InvalidOperationException(string.Join("\n", problems));
            if (origin != room.ConnectionBoundary.min) throw new InvalidOperationException("编辑接口不移动世界原点；整关放置变换须另列方案。");
            var affected = Affected(graph, room);
            if (affected.Length > 0 && !detachAffected) throw new InvalidOperationException("请明确确认断开预览列出的受影响连接。");
            int group = Undo.GetCurrentGroup(); Undo.IncrementCurrentGroup(); group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("修改尺寸与标准出入口");
            string old = EditorJsonUtility.ToJson(room);
            try
            {
                Undo.RegisterCompleteObjectUndo(room, "修改尺寸与出入口");
                Configure(room);
                var status = new SerializedObject(room);
                status.FindProperty("_validationStatus").stringValue = "尺寸/标准出入口已修改；旧几何验证不再直接适用，净空/支撑与统一运行验收待完成";
                status.ApplyModifiedPropertiesWithoutUndo();
                if (graph != null) { Undo.RecordObject(graph, "更新受影响连接"); graph.connections = graph.connections.Except(affected).ToArray(); EditorUtility.SetDirty(graph); }
                if (room.HasContentScene) WindwardRoomAuthoring.SyncEndpoints(room, keepOpen: true);
                EditorUtility.SetDirty(room); WindwardRoomSceneGuides.Invalidate(); SceneView.RepaintAll(); Undo.CollapseUndoOperations(group);
            }
            catch { Undo.RevertAllDownToGroup(group); EditorJsonUtility.FromJsonOverwrite(old, room); throw; }
        }
    }
}
