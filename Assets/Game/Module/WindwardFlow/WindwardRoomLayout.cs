using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using UnityEngine;

namespace Game.WindwardFlow
{
    public enum WindwardRoomLayoutMode { AuthoredWorld, Blueprint }
    [Serializable] public sealed class WindwardRoomLayoutRoot
    {
        public string roomId;
        public Vector2 center;
    }
    public readonly struct WindwardRoomPlacement
    {
        public readonly Vector2 SourceCenter, Center;
        public Vector2 Delta => Center - SourceCenter;
        public WindwardRoomPlacement(Vector2 source, Vector2 center) { SourceCenter = source; Center = center; }
        public Vector2 Place(Vector2 point) => point + Delta;
        public Vector2 Source(Vector2 point) => point - Delta;
    }
    /// <summary>Pure translation constraints. Every edge, including reverse-only and parallel edges, is checked.</summary>
    public sealed class WindwardRoomLayout
    {
        public IReadOnlyDictionary<string, WindwardRoomPlacement> Rooms { get; }
        private WindwardRoomLayout(Dictionary<string, WindwardRoomPlacement> rooms)
            => Rooms = new ReadOnlyDictionary<string, WindwardRoomPlacement>(rooms);
        public WindwardRoomPlacement this[string id] => Rooms[id];
        public static WindwardRoomLayout Solve(WindwardRoomGraph graph)
        {
            if (!Enum.IsDefined(typeof(WindwardRoomLayoutMode), graph.layoutMode)) throw new InvalidOperationException("未知空间布局模式。");
            var rooms = graph.nodes.ToDictionary(n => n.room.RoomId, n => n.room);
            var result = new Dictionary<string, WindwardRoomPlacement>(StringComparer.Ordinal);
            if (graph.layoutMode == WindwardRoomLayoutMode.AuthoredWorld)
            {
                foreach (var pair in rooms) result.Add(pair.Key, new(pair.Value.ConnectionBoundary.center, pair.Value.ConnectionBoundary.center));
                return new WindwardRoomLayout(result);
            }
            var paths = new Dictionary<string, string>();
            var queue = new Queue<string>();
            foreach (var root in graph.layoutRoots ?? Array.Empty<WindwardRoomLayoutRoot>())
            {
                if (root == null || !rooms.ContainsKey(root.roomId ?? "") || !float.IsFinite(root.center.x) || !float.IsFinite(root.center.y) || result.ContainsKey(root.roomId))
                    throw new InvalidOperationException("蓝图空间根缺失、重复或坐标非法。");
                result.Add(root.roomId, new(rooms[root.roomId].ConnectionBoundary.center, root.center));
                paths.Add(root.roomId, root.roomId); queue.Enqueue(root.roomId);
            }
            while (queue.Count > 0)
            {
                string id = queue.Dequeue(); var a = rooms[id];
                foreach (var edge in graph.connections.Where(c => c.fromRoom == id || c.toRoom == id))
                {
                    bool forward = edge.fromRoom == id;
                    string target = forward ? edge.toRoom : edge.fromRoom;
                    var b = rooms[target]; var ap = a.Port(forward ? edge.fromPort : edge.toPort); var bp = b.Port(forward ? edge.toPort : edge.fromPort);
                    var candidate = result[id].Center + (a.Anchor(ap) - a.ConnectionBoundary.center) - (b.Anchor(bp) - b.ConnectionBoundary.center);
                    string path = paths[id] + " / " + ap.Key + " → " + target + "/" + bp.Key;
                    if (!float.IsFinite(candidate.x) || !float.IsFinite(candidate.y)) throw new InvalidOperationException("蓝图求解产生非有限中心：" + path);
                    if (result.TryGetValue(target, out var existing))
                    {
                        float residual = Vector2.Distance(candidate, existing.Center);
                        if (residual > WindwardRoomPuzzleStandard.Tolerance)
                            throw new InvalidOperationException($"蓝图空间约束冲突 {path}；中心 {existing.Center:F4} / {candidate:F4}；残差 {residual:F4}；原路径 {paths[target]}");
                    }
                    else { result.Add(target, new(b.ConnectionBoundary.center, candidate)); paths.Add(target, path); queue.Enqueue(target); }
                }
            }
            var missing = rooms.Keys.Except(result.Keys).OrderBy(x => x, StringComparer.Ordinal).ToArray();
            if (missing.Length > 0) throw new InvalidOperationException("断开分量未配置空间根：" + string.Join(", ", missing));
            return new WindwardRoomLayout(result);
        }
    }
}
