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
            public bool Valid => problem == null && added.Length > 0;
            public string Message => problem ?? $"松手拼接：{added.Length}个接口，断开{removed.Length}条旧连接；可撤销";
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
            string problem = WindwardRoomGraph.OpeningProblem(a, ap, b, bp, graph.layoutMode == WindwardRoomLayoutMode.Blueprint);
            if (problem != null) return problem;
            if (Used(edges, a.RoomId, ap.Key) || Used(edges, b.RoomId, bp.Key)) return "此接口已被其他连接占用。";
            if (graph.HasAbilityRules && !new WindwardRoomAbilityRoute(a).AtPort(ap.Key).SameAs(new WindwardRoomAbilityRoute(b).AtPort(bp.Key)))
                return "接口能力阶段不兼容；需经过对应的解锁房间。";
            if (graph.layoutMode == WindwardRoomLayoutMode.AuthoredWorld && Vector2.Distance(a.Anchor(ap), b.Anchor(bp)) > WindwardRoomPuzzleStandard.Tolerance)
                return "真实接口锚点未对齐；请先按标准规范接口。图上吸附不会搬动内容场景。";
            return null;
        }
        public static Preview Calculate(WindwardRoomGraph graph, string id, Vector2 proposed, float zoom, bool both)
        {
            var result = new Preview { roomId = id, position = proposed };
            try
            {
                if (graph == null || !float.IsFinite(proposed.x) || !float.IsFinite(proposed.y)) throw new ArgumentException("请选择有效编排与有限位置。");
                result.fingerprint = Fingerprint(graph);
                var moving = graph.nodes.Single(n => n.room.RoomId == id);
                result.removed = graph.connections.Where(c => Incident(c, id)).ToArray();
                var kept = graph.connections.Except(result.removed).ToList();
                var candidates = new List<(WindwardRoomNode node, WindwardRoomPort a, WindwardRoomPort b, Vector2 position, float distance)>();
                foreach (var other in graph.nodes.Where(n => n.room != moving.room))
                foreach (var a in moving.room.ActiveEndpoints)
                foreach (var b in other.room.ActiveEndpoints)
                {
                    if ((a.side, b.side) is not ((WindwardRoomSide.Left, WindwardRoomSide.Right) or
                        (WindwardRoomSide.Right, WindwardRoomSide.Left) or (WindwardRoomSide.Top, WindwardRoomSide.Bottom) or
                        (WindwardRoomSide.Bottom, WindwardRoomSide.Top))) continue;
                    var target = other.graphPosition + WindwardRoomBoard.LocalAnchor(other.room, b) - WindwardRoomBoard.LocalAnchor(moving.room, a);
                    float distance = Vector2.Distance(target, proposed) * Mathf.Max(.05f, zoom);
                    if (distance <= 24) candidates.Add((other, a, b, target, distance));
                }
                if (candidates.Count == 0) throw new InvalidOperationException("靠近相对接口以预览拼接；松手取消本次拼接。自由排版请切换“布局”。");
                var nearest = candidates.OrderBy(c => c.distance).ThenBy(c => c.node.room.RoomId).ThenBy(c => c.a.Key).First();
                result.position = nearest.position;
                if (!WindwardRoomPuzzleStandard.IsStandardVersion(WindwardRoomPuzzleStandard.VersionFor(moving.room, nearest.a)) ||
                    !WindwardRoomPuzzleStandard.IsStandardVersion(WindwardRoomPuzzleStandard.VersionFor(nearest.node.room, nearest.b)))
                    throw new InvalidOperationException("此接口尚未规范化；先完成标准接口映射。可在“布局”模式整理旧图。");
                var added = new List<WindwardRoomConnection>();
                foreach (var candidate in candidates.Where(c => Vector2.Distance(c.position, result.position) < .1f).OrderBy(c => c.distance))
                {
                    var a = moving.room; var ap = candidate.a; var b = candidate.node.room; var bp = candidate.b;
                    // 双向模式严格要求双方双向；单向模式允许从固定块向移动块进入。
                    if (!both && (!ap.exit || !bp.entrance)) { (a, b) = (b, a); (ap, bp) = (bp, ap); }
                    string problem = PairProblem(graph, a, ap, b, bp, both, kept.Concat(added));
                    if (problem != null) throw new InvalidOperationException(problem);
                    added.Add(new WindwardRoomConnection { fromRoom = a.RoomId, fromPort = ap.Key, toRoom = b.RoomId, toPort = bp.Key, bidirectional = both });
                }
                result.added = added.ToArray();
                var effective=kept.Concat(result.added).ToArray();
                var outline=WindwardRoomPuzzleContour.Build(moving.room,graph,effective);
                foreach(var node in graph.nodes.Where(n=>n!=moving))
                    if(WindwardRoomPuzzleContour.InteriorsOverlap(outline,result.position,
                        WindwardRoomPuzzleContour.Build(node.room,graph,effective),node.graphPosition))
                        throw new InvalidOperationException("房块实体轮廓重叠；凸块必须完整嵌入兼容凹槽。");
                var probe = UnityEngine.Object.Instantiate(graph);
                try { probe.connections = kept.Concat(result.added).ToArray(); probe.Validate(); }
                finally { UnityEngine.Object.DestroyImmediate(probe); }
            }
            catch (Exception error) { result.problem = error.Message; }
            return result;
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
                    problem = PairProblem(graph, graph.Room(c.fromRoom), graph.Room(c.fromRoom).Port(c.fromPort),
                        graph.Room(c.toRoom), graph.Room(c.toRoom).Port(c.toPort), c.bidirectional, kept);
                    if (problem != null) return false;
                }
                var effective=kept.Concat(preview.added).ToArray();
                var outline=WindwardRoomPuzzleContour.Build(node.room,graph,effective);
                foreach(var other in graph.nodes.Where(n=>n!=node))
                    if(WindwardRoomPuzzleContour.InteriorsOverlap(outline,preview.position,
                        WindwardRoomPuzzleContour.Build(other.room,graph,effective),other.graphPosition))
                    { problem="房块轮廓已变化或重叠，请重新预览。";return false; }
                Undo.RecordObject(graph, "拼接小关与连接");
                graph.connections = kept.Concat(preview.added).ToArray(); node.graphPosition = preview.position;
                graph.Validate(); EditorUtility.SetDirty(graph); return true;
            }
            catch (Exception error) { graph.connections = old; node.graphPosition = position; problem = error.Message; return false; }
        }
    }
}
