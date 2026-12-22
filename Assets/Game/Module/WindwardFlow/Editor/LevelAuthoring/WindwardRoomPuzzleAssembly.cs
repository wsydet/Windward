using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Game.WindwardFlow.Editor
{
    /// <summary>图块拼接事务。只采用已对齐的真实接口；不搬动内容场景。</summary>
    public static class WindwardRoomPuzzleAssembly
    {
        public sealed class Preview
        {
            public string roomId, problem, fingerprint;
            public Vector2 position;
            public WindwardRoomConnection[] removed = Array.Empty<WindwardRoomConnection>();
            public WindwardRoomConnection[] added = Array.Empty<WindwardRoomConnection>();
            public HashSet<string> members = new();
            public bool Valid => problem == null && members.Count > 0;
            public string Message => problem ?? $"移动 {members.Count} 块，拼接 {added.Length}个接口{(added.Any(c => c.fromForm == WindwardRoomConnection.Form.Middle || c.toForm == WindwardRoomConnection.Form.Middle) ? "（仅中槽）" : "")}，断开{removed.Length}条旧连接；可撤销";
        }
        public static string Fingerprint(WindwardRoomGraph graph) => EditorJsonUtility.ToJson(graph) +
            string.Join("|", graph.nodes.Select(n => n.room == null ? "missing" : EditorJsonUtility.ToJson(n.room)));
        public static Vector2 Size(WindwardRoomDefinition room) => WindwardRoomBoard.Size(room);
        private static bool Incident(WindwardRoomConnection c, string id) => c.fromRoom == id || c.toRoom == id;
        private static bool Used(IEnumerable<WindwardRoomConnection> edges, string id, string port) => edges.Any(c =>
            c.fromRoom == id && c.fromPort == port || c.toRoom == id && c.toPort == port);
        public static string PairProblem(WindwardRoomGraph graph, WindwardRoomDefinition a, WindwardRoomPort ap,
            WindwardRoomDefinition b, WindwardRoomPort bp, bool both, IEnumerable<WindwardRoomConnection> edges)
        {
            if (a == b) return "不能将小关连接到自身。";
            if (!ap.exit || !bp.entrance || both && (!bp.exit || !ap.entrance)) return "入口/出口方向与连接模式不符。";
            if ((ap.side, bp.side) is not ((WindwardRoomSide.Left, WindwardRoomSide.Right) or
                (WindwardRoomSide.Right, WindwardRoomSide.Left) or (WindwardRoomSide.Top, WindwardRoomSide.Bottom) or
                (WindwardRoomSide.Bottom, WindwardRoomSide.Top))) return "接口必须位于相对边。";
            if (graph.IsWindpathPilot && a.AuthoringSize == Vector2Int.one && b.AuthoringSize == Vector2Int.one)
            {
                var frame = a.ConnectionBoundary;
                var other = b.ConnectionBoundary;
                if (frame.size != WindwardRoomPuzzleStandard.BlockSize || other.size != WindwardRoomPuzzleStandard.BlockSize)
                    return "风径试点单格房要求 42×24 的房框。";
                if (ap.slot != bp.slot) return "风径试点要求相对边使用相同槽位。";
                var step = ap.side switch
                {
                    WindwardRoomSide.Top => Vector2.up,
                    WindwardRoomSide.Bottom => Vector2.down,
                    WindwardRoomSide.Left => Vector2.left,
                    _ => Vector2.right
                };
                if (frame.position + Vector2.Scale(step, frame.size) != other.position)
                    return "风径试点要求整边对齐，请先调整真实房框与内容。";
            }
            string problem = WindwardRoomGraph.OpeningProblem(a, ap, b, bp, graph.layoutMode == WindwardRoomLayoutMode.Blueprint);
            if (problem != null) return problem;
            if (Used(edges, a.RoomId, ap.Key) || Used(edges, b.RoomId, bp.Key)) return "此接口已被其他连接占用。";
            if (graph.HasAbilityRules && !new WindwardRoomAbilityRoute(a).AtPort(ap.Key).SameAs(new WindwardRoomAbilityRoute(b).AtPort(bp.Key)))
                return "接口能力阶段不兼容；需经过对应的解锁房间。";
            if (graph.layoutMode == WindwardRoomLayoutMode.AuthoredWorld && Vector2.Distance(a.Anchor(ap), b.Anchor(bp)) > WindwardRoomPuzzleStandard.Tolerance)
                return "真实接口锚点未对齐；请先按标准规范接口。图上吸附不会搬动内容场景。";
            return null;
        }
        public static HashSet<string> Component(IEnumerable<WindwardRoomConnection> edges, string id)
        {
            var ids = new HashSet<string> { id };
            int count;
            do
            {
                count = ids.Count;
                foreach (var c in edges)
                    if (ids.Contains(c.fromRoom) || ids.Contains(c.toRoom))
                    { ids.Add(c.fromRoom); ids.Add(c.toRoom); }
            } while (ids.Count != count);
            return ids;
        }

        // 未落位的组只在副本中临时锚定，正式运行仍校验全图。
        public static void ValidateJoin(WindwardRoomGraph graph, WindwardRoomConnection[] edges, string id)
        {
            var probe = UnityEngine.Object.Instantiate(graph);
            try
            {
                probe.connections = edges;
                if (graph.layoutMode == WindwardRoomLayoutMode.Blueprint)
                {
                    var ids = Component(edges, id);
                    probe.nodes = probe.nodes.Where(n => ids.Contains(n.room.RoomId)).ToArray();
                    probe.connections = edges.Where(c => ids.Contains(c.fromRoom)).ToArray();
                    probe.layoutRoots = probe.layoutRoots.Where(r => ids.Contains(r.roomId)).ToArray();
                    if (probe.layoutRoots.Length == 0)
                        probe.layoutRoots = new[] { new WindwardRoomLayoutRoot { roomId = id, center = graph.Room(id).ConnectionBoundary.center } };
                }
                probe.Validate();
            }
            finally { UnityEngine.Object.DestroyImmediate(probe); }
        }

        public static Preview Calculate(WindwardRoomGraph graph, string id, Vector2 proposed, float zoom, bool both, bool group = true)
        {
            var result = new Preview { roomId = id, position = proposed };
            try
            {
                if (graph == null || !float.IsFinite(proposed.x) || !float.IsFinite(proposed.y)) throw new ArgumentException("请选择有效编排与有限位置。");
                result.fingerprint = Fingerprint(graph);
                var moving = graph.nodes.Single(n => n.room.RoomId == id);
                result.members = group ? Component(graph.connections, id) : new HashSet<string> { id };
                if (!group) result.removed = graph.connections.Where(c => Incident(c, id)).ToArray();
                var kept = graph.connections.Except(result.removed).ToList();
                var candidates = new List<(WindwardRoomNode node, WindwardRoomDefinition source, WindwardRoomPort a, WindwardRoomPort b, Vector2 position, float distance)>();
                foreach (var part in graph.nodes.Where(n => result.members.Contains(n.room.RoomId)))
                foreach (var other in graph.nodes.Where(n => !result.members.Contains(n.room.RoomId)))
                foreach (var source in part.room.ActiveEndpoints)
                foreach (var targetPort in other.room.ActiveEndpoints)
                {
                    var a = WindwardRoomConnection.Match(part.room, source, targetPort);
                    var b = WindwardRoomConnection.Match(other.room, targetPort, source);
                    if ((a.side, b.side) is not ((WindwardRoomSide.Left, WindwardRoomSide.Right) or
                        (WindwardRoomSide.Right, WindwardRoomSide.Left) or (WindwardRoomSide.Top, WindwardRoomSide.Bottom) or
                        (WindwardRoomSide.Bottom, WindwardRoomSide.Top))) continue;
                    var target = other.graphPosition + WindwardRoomBoard.LocalAnchor(other.room, b) - WindwardRoomBoard.LocalAnchor(part.room, a) + (moving.graphPosition - part.graphPosition);
                    float distance = Vector2.Distance(target, proposed) * Mathf.Max(.05f, zoom);
                    if (distance <= 24) candidates.Add((other, part.room, a, b, target, distance));
                }
                if (candidates.Count == 0) return result;
                var added = new List<WindwardRoomConnection>();
                string rejection = null;
                foreach (var candidate in candidates.OrderBy(c => c.distance))
                {
                    if (added.Count > 0 && Vector2.Distance(candidate.position, result.position) >= .1f) continue;
                    var a = candidate.source; var ap = candidate.a; var b = candidate.node.room; var bp = candidate.b;
                    if (!WindwardRoomPuzzleStandard.IsStandardVersion(WindwardRoomPuzzleStandard.VersionFor(a, ap)) ||
                        !WindwardRoomPuzzleStandard.IsStandardVersion(WindwardRoomPuzzleStandard.VersionFor(b, bp)))
                    { rejection ??= "此接口尚未规范化。"; continue; }
                    // 双向模式严格要求双方双向；单向模式允许从固定块向移动块进入。
                    if (!both && (!ap.exit || !bp.entrance)) { (a, b) = (b, a); (ap, bp) = (bp, ap); }
                    string problem = PairProblem(graph, a, ap, b, bp, both, kept.Concat(added));
                    if (problem != null)
                    {
                        rejection ??= $"{a.AuthoringTitle} {ap.Key}（{ap.CoveredSlotCount}槽）与 {b.AuthoringTitle} {bp.Key}（{bp.CoveredSlotCount}槽）：{problem}";
                        continue;
                    }
                    if (added.Count == 0) result.position = candidate.position;
                    added.Add(WindwardRoomConnection.Create(a, ap, b, bp, both));
                }
                if (added.Count == 0) throw new InvalidOperationException(rejection);
                result.added = added.ToArray();
                var effective=kept.Concat(result.added).ToArray();
                CheckOverlap(graph, result, effective);
                ValidateJoin(graph, effective, id);
            }
            catch (Exception error) { result.problem = error.Message; }
            return result;
        }
        private static void CheckOverlap(WindwardRoomGraph graph, Preview preview, WindwardRoomConnection[] edges)
        {
            var delta = preview.position - graph.nodes.Single(n => n.room.RoomId == preview.roomId).graphPosition;
            var fixedNodes = graph.nodes.Where(n => !preview.members.Contains(n.room.RoomId))
                .Select(n => (n.graphPosition, contour: WindwardRoomPuzzleContour.Build(n.room, graph, edges))).ToArray();
            foreach (var n in graph.nodes.Where(n => preview.members.Contains(n.room.RoomId)))
            {
                var outline = WindwardRoomPuzzleContour.Build(n.room, graph, edges);
                if (fixedNodes.Any(f => WindwardRoomPuzzleContour.InteriorsOverlap(outline, n.graphPosition + delta, f.contour, f.graphPosition)))
                    throw new InvalidOperationException("房块轮廓重叠，请调整位置。");
            }
        }

        public static bool Commit(WindwardRoomGraph graph, Preview preview, out string problem)
        {
            problem = preview?.problem;
            if (EditorApplication.isPlayingOrWillChangePlaymode) { problem = "请先停止试玩。"; return false; }
            if (graph == null || preview == null || !preview.Valid) { problem ??= "没有可提交的拼接。"; return false; }
            if (Fingerprint(graph) != preview.fingerprint) { problem = "编排已变化，请重新拖动以确认连接。"; return false; }
            var node = graph.nodes.Single(n => n.room.RoomId == preview.roomId);
            var old = graph.connections; var position = node.graphPosition;
            // 提交前再次验证，避免预览后接口资产变化。
            try
            {
                var kept = old.Except(preview.removed).ToArray();
                foreach (var c in preview.added)
                {
                    problem = PairProblem(graph, graph.Room(c.fromRoom), c.Endpoint(graph.Room(c.fromRoom)),
                        graph.Room(c.toRoom), c.Endpoint(graph.Room(c.toRoom)), c.bidirectional, kept);
                    if (problem != null) return false;
                }
                var effective=kept.Concat(preview.added).ToArray();
                if (preview.added.Length > 0)
                {
                    CheckOverlap(graph, preview, effective);
                    ValidateJoin(graph, effective, preview.roomId);
                }
                Undo.RecordObject(graph, "拼接小关与连接");
                graph.connections = effective;
                foreach (var part in graph.nodes.Where(n => preview.members.Contains(n.room.RoomId)))
                    part.graphPosition += preview.position - position;
                // 风径内容已按世界坐标制作，原点跟随实际房框，不能从画布像素反推。
                if (graph.IsWindpathPilot && preview.added.Length > 0)
                    foreach (var id in Component(effective, preview.roomId))
                    {
                        var joined = graph.nodes.Single(n => n.room.RoomId == id);
                        joined.authoredWorldOrigin = joined.room.ConnectionBoundary.position;
                    }
                EditorUtility.SetDirty(graph); return true;
            }
            catch (Exception error) { graph.connections = old; node.graphPosition = position; problem = error.Message; return false; }
        }
    }
}
