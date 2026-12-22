using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.WindwardFlow
{
    [Serializable] public sealed class WindwardRoomNode
    {
        public WindwardRoomDefinition room;
        public Vector2 graphPosition;
        // 源制作坐标的历史 min；排版不改它，Blueprint 使用 ConnectionBoundary.center 解算。
        public Vector2 authoredWorldOrigin;
    }
    [Serializable] public sealed class WindwardRoomConnection
    {
        public string fromRoom, fromPort, toRoom, toPort;
        public bool bidirectional = true;
        public enum Form { Original, Middle }
        public Form fromForm, toForm;

        public WindwardRoomPort Endpoint(WindwardRoomDefinition room)
        {
            bool from = room.RoomId == fromRoom;
            if (!from && room.RoomId != toRoom) throw new InvalidOperationException("房间不属于此连线。");
            string key = from ? fromPort : toPort;
            return (from ? fromForm : toForm) switch
            {
                Form.Original => room.Port(key),
                Form.Middle => room.MiddlePort(key),
                _ => throw new InvalidOperationException("未知接口形态。")
            };
        }

        public static WindwardRoomPort Match(WindwardRoomDefinition room, WindwardRoomPort port, WindwardRoomPort peer)
            => port.IsOpening && !peer.IsOpening && room.AllowsMiddle(port.Key) ? room.MiddlePort(port.Key) : port;

        public static WindwardRoomConnection Create(WindwardRoomDefinition a, WindwardRoomPort ap,
            WindwardRoomDefinition b, WindwardRoomPort bp, bool both) => new()
        {
            fromRoom = a.RoomId, fromPort = ap.Key, toRoom = b.RoomId, toPort = bp.Key, bidirectional = both,
            fromForm = ap.variantKey != null ? Form.Middle : Form.Original,
            toForm = bp.variantKey != null ? Form.Middle : Form.Original
        };

        public static WindwardRoomPort DisplayPort(WindwardRoomDefinition room, WindwardRoomPort port,
            IEnumerable<WindwardRoomConnection> edges)
        {
            if (!port.IsOpening || !room.AllowsMiddle(port.Key)) return port;
            var edge = edges?.FirstOrDefault(c => c.fromRoom == room.RoomId && c.fromPort == port.Key ||
                c.toRoom == room.RoomId && c.toPort == port.Key);
            return edge?.Endpoint(room) ?? port;
        }
    }
    [CreateAssetMenu(menuName = "Windward/Room Graph")]
    public sealed class WindwardRoomGraph : ScriptableObject
    {
        public string graphId;
        public bool IsWindpathPilot => graphId == WindpathPilot.RouteId;
        public WindwardRoomLayoutMode layoutMode;
        public WindwardRoomLayoutRoot[] layoutRoots = Array.Empty<WindwardRoomLayoutRoot>();
        public WindwardRoomNode[] nodes = Array.Empty<WindwardRoomNode>();
        public WindwardRoomConnection[] connections = Array.Empty<WindwardRoomConnection>();
        public string[] abilityEntrances = Array.Empty<string>();
        public bool HasAbilityRules => nodes.Any(n => n.room != null && (n.room.AbilityProfile != null ||
            n.room.unlockAfterProfile != null || n.room.grantProfile != null || !string.IsNullOrEmpty(n.room.grantEventId)));
        public int ValidateAbilityEntrances()
        {
            Validate();
            if (!HasAbilityRules || abilityEntrances == null || abilityEntrances.Length == 0 ||
                abilityEntrances.Any(string.IsNullOrWhiteSpace) || abilityEntrances.Distinct().Count() != abilityEntrances.Length)
                throw new InvalidOperationException("请配置明确且不重复的正式能力路线入口；未配置不能宣称进度通过。");
            var routes = WindwardRoomAbilityRoute.Capture(this); int states = 0;
            foreach (string start in abilityEntrances)
                states += WindwardRoomAbilityRoute.Analyze(this, routes, start, initialOwned: Array.Empty<string>());
            return states;
        }
        public WindwardRoomDefinition Room(string id) => nodes.Single(n => n.room.RoomId == id).room;
        public IEnumerable<string> Neighbors(string id) => connections.Where(c => c.fromRoom == id || c.bidirectional && c.toRoom == id)
            .Select(c => c.fromRoom == id ? c.toRoom : c.fromRoom).Distinct();
        /// <summary>物理相邻不受通行方向或能力门禁影响；只供预加载，不替代 Target。</summary>
        public IEnumerable<string> PhysicalNeighbors(string id) => connections.Where(c=>c.fromRoom==id||c.toRoom==id)
            .Select(c=>c.fromRoom==id?c.toRoom:c.fromRoom).Distinct();
        /// <summary>One physical hop plus explicit retention, followed by dependency closure. Call on the frozen graph.</summary>
        public HashSet<string> ResidencyRooms(string current, string checkpoint, bool neighbors, IEnumerable<string> retained)
        {
            var result = new HashSet<string> { current };
            if (neighbors) result.UnionWith(PhysicalNeighbors(current));
            if (!string.IsNullOrEmpty(checkpoint)) { result.Add(checkpoint); if (neighbors) result.UnionWith(PhysicalNeighbors(checkpoint)); }
            result.UnionWith(retained ?? Array.Empty<string>());
            var queue = new Queue<string>(result);
            while (queue.Count > 0) foreach (var dependency in Room(queue.Dequeue()).RequiredRoomIds)
                if (result.Add(dependency)) queue.Enqueue(dependency);
            return result;
        }
        public string Target(string id, string port) => connections.Where(c => c.fromRoom == id && c.fromPort == port ||
            c.bidirectional && c.toRoom == id && c.toPort == port).Select(c => c.fromRoom == id ? c.toRoom : c.fromRoom).SingleOrDefault();
        public static string OpeningProblem(WindwardRoomDefinition a, WindwardRoomPort ap, WindwardRoomDefinition b, WindwardRoomPort bp, bool alignByTranslation = false)
        {
            string standardProblem = WindwardRoomPuzzleStandard.MatchProblem(a, ap, b, bp);
            if (standardProblem != null) return standardProblem;
            if (!ap.IsOpening && !bp.IsOpening) return null;
            if (!ap.IsOpening || !bp.IsOpening || ap.CoveredSlotCount != bp.CoveredSlotCount ||
                (ap.side, bp.side) is not ((WindwardRoomSide.Left, WindwardRoomSide.Right) or
                    (WindwardRoomSide.Right, WindwardRoomSide.Left) or (WindwardRoomSide.Top, WindwardRoomSide.Bottom) or
                    (WindwardRoomSide.Bottom, WindwardRoomSide.Top)))
                return "连续通道口必须以同宽槽组对接相对边，不能静默接窄口。";
            var ao = a.Openings.Single(o => o.id == ap.Key);var bo = b.Openings.Single(o => o.id == bp.Key);
            float shift = alignByTranslation ? (ap.side is WindwardRoomSide.Left or WindwardRoomSide.Right ? a.Anchor(ap).y - b.Anchor(bp).y : a.Anchor(ap).x - b.Anchor(bp).x) : 0;
            return Mathf.Abs(ao.min - bo.min - shift) > .01f || Mathf.Abs(ao.max - bo.max - shift) > .01f ? "连续通道口实际可通行范围未对齐。" : null;
        }
        public void Validate()
        {
            if (!Enum.IsDefined(typeof(WindwardRoomLayoutMode), layoutMode)) throw new InvalidOperationException("未知空间布局模式。");
            if (layoutMode == WindwardRoomLayoutMode.Blueprint)
            {
                foreach (var n in nodes) { if (n?.room == null) throw new InvalidOperationException("蓝图节点缺失。"); n.room.Validate(); }
                var layout = WindwardRoomLayout.Solve(this);
                var probe = Instantiate(this); probe.layoutMode = WindwardRoomLayoutMode.AuthoredWorld;
                probe.nodes = Array.Empty<WindwardRoomNode>();
                try
                {
                    probe.nodes = nodes.Select(n => new WindwardRoomNode { room = Instantiate(n.room), graphPosition = n.graphPosition, authoredWorldOrigin = n.authoredWorldOrigin }).ToArray();
                    foreach (var n in probe.nodes) n.room.ApplyPlacement(layout[n.room.RoomId]);
                    probe.Validate();
                }
                finally { foreach (var n in probe.nodes) if (n.room != null) DestroyImmediate(n.room); DestroyImmediate(probe); }
                return;
            }
            if (nodes.Length == 0 || nodes.Any(n => n.room == null) || nodes.Select(n => n.room.RoomId).Distinct().Count() != nodes.Length ||
                nodes.Select(n => n.room.ContentScenePath).Distinct().Count() != nodes.Length)
                throw new InvalidOperationException("编排节点缺失、roomId或内容场景重复。");
            foreach (var node in nodes) node.room.Validate();
            for(int i=0;i<nodes.Length;i++)for(int j=i+1;j<nodes.Length;j++)
            {
                string overlap=WindwardRoomPuzzleStandard.OverlapProblem(nodes[i].room,nodes[j].room);
                if(overlap!=null)throw new InvalidOperationException(nodes[i].room.name+" / "+nodes[j].room.name+"："+overlap);
            }
            foreach (var dependency in nodes.SelectMany(n => n.room.RequiredRoomIds)) Room(dependency);
            if (nodes.SelectMany(n => n.room.CheckpointIds).GroupBy(id => id).Any(g => g.Count() > 1))
                throw new InvalidOperationException("检查点不能登记到多个内容小关。");
            var used = new HashSet<string>();
            foreach (var c in connections)
            {
                var a = Room(c.fromRoom); var b = Room(c.toRoom); var ap = c.Endpoint(a); var bp = c.Endpoint(b);
                if (a == b || !ap.exit || !bp.entrance || c.bidirectional && (!bp.exit || !ap.entrance) ||
                    !used.Add(c.fromRoom + ":" + c.fromPort) || !used.Add(c.toRoom + ":" + c.toPort))
                    throw new InvalidOperationException("连线方向、端口占用或房间引用非法。");
                string openingProblem = OpeningProblem(a, ap, b, bp);
                if (openingProblem != null) throw new InvalidOperationException(openingProblem);
                if (Vector2.Distance(a.Anchor(ap), b.Anchor(bp)) > .01f)
                    throw new InvalidOperationException("连接锚点未在实际内容坐标对齐：" + c.fromRoom + " → " + c.toRoom);
            }
            if (HasAbilityRules) WindwardRoomAbilityRoute.Capture(this);
        }
    }
}
