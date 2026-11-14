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
        // 内容已保存于这套世界坐标；排版操作不能修改它或运行时搬动根对象。
        public Vector2 authoredWorldOrigin;
    }
    [Serializable] public sealed class WindwardRoomConnection
    {
        public string fromRoom, fromPort, toRoom, toPort;
        public bool bidirectional = true;
    }
    [CreateAssetMenu(menuName = "Windward/Room Graph")]
    public sealed class WindwardRoomGraph : ScriptableObject
    {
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
        public string Target(string id, string port) => connections.Where(c => c.fromRoom == id && c.fromPort == port ||
            c.bidirectional && c.toRoom == id && c.toPort == port).Select(c => c.fromRoom == id ? c.toRoom : c.fromRoom).SingleOrDefault();
        public static string OpeningProblem(WindwardRoomDefinition a, WindwardRoomPort ap, WindwardRoomDefinition b, WindwardRoomPort bp)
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
            return Mathf.Abs(ao.min - bo.min) > .01f || Mathf.Abs(ao.max - bo.max) > .01f ? "连续通道口实际可通行范围未对齐。" : null;
        }
        public void Validate()
        {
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
                var a = Room(c.fromRoom); var b = Room(c.toRoom); var ap = a.Port(c.fromPort); var bp = b.Port(c.toPort);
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
