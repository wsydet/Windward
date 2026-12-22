using System;
using System.Collections.Generic;
using System.Linq;
using Game.Player;

namespace Game.WindwardFlow
{
    /// <summary>冻结端口阶段与事件身份，不再读取制作Profile。</summary>
    public sealed class WindwardRoomAbilityRoute
    {
        public readonly WindwardAbilityPlan Before, After;
        public readonly string GrantId;
        private readonly HashSet<string> _grants, _afterPorts;
        public bool IsUnlock => GrantId != null;
        public string[] Grants => _grants.OrderBy(x => x, StringComparer.Ordinal).ToArray();
        // 试玩冻结为同一允许集合；无需训练牌事件，房间制作数据保留原样。
        internal WindwardRoomAbilityRoute(WindwardAbilityPlan playtest)
        {
            Before = After = playtest ?? throw new ArgumentNullException(nameof(playtest));
            _grants = new HashSet<string>(StringComparer.Ordinal);
            _afterPorts = new HashSet<string>(StringComparer.Ordinal);
        }
        public WindwardRoomAbilityRoute(WindwardRoomDefinition room, PlayerPowerConfig config = null)
        {
            WindwardAbilityPlan Capture(WindwardAbilityProfile p) => config == null ? p.Describe() : p.Capture(config);
            if (room.AbilityProfile == null) throw new InvalidOperationException(room.name + "：能力集合尚未迁移。");
            Before = Capture(room.AbilityProfile);
            _afterPorts = new HashSet<string>(room.afterAbilityPorts ?? Array.Empty<string>(), StringComparer.Ordinal);
            _grants = new HashSet<string>(StringComparer.Ordinal);
            if (room.unlockAfterProfile == null && room.grantProfile == null && string.IsNullOrEmpty(room.grantEventId))
            {
                After = Before;
                if (_afterPorts.Count != 0) throw new InvalidOperationException("普通关不能声明解锁后端口。");
                return;
            }
            if (room.unlockAfterProfile == null || room.grantProfile == null || string.IsNullOrWhiteSpace(room.grantEventId) ||
                room.grantEventId.Any(char.IsWhiteSpace) || room.grantEventId.Any(char.IsControl) || _afterPorts.Count == 0 || room.afterAbilityPorts == null ||
                _afterPorts.Count != room.afterAbilityPorts.Length || _afterPorts.Any(p => !room.ActiveEndpoints.Any(e => e.Key == p)))
                throw new InvalidOperationException(room.name + "：解锁事件、前后集合或端口阶段缺失/重复。");
            if (!room.ActiveEndpoints.Any(p => !_afterPorts.Contains(p.Key)))
                throw new InvalidOperationException("解锁关至少需要一个解锁前端口。");
            GrantId = room.grantEventId; After = Capture(room.unlockAfterProfile);
            _grants.UnionWith(Capture(room.grantProfile).AllowedIds);
            var before = new HashSet<string>(Before.AllowedIds, StringComparer.Ordinal);
            if (_grants.Count == 0 || before.Overlaps(_grants)) throw new InvalidOperationException("授予集合必须为非空且与before不相交的差集。");
            before.UnionWith(_grants);
            if (!before.SetEquals(After.AllowedIds)) throw new InvalidOperationException("after必须恰好等于before加grants，不能删除或替换能力。");
        }
        public bool IsAfterPort(string key) => key != null && _afterPorts.Contains(key);
        public WindwardAbilityPlan AtPort(string key) => IsAfterPort(key) ? After : Before;
        public WindwardAbilityPlan Effective(WindwardAbilityRun run)
            => (IsUnlock && run.HasEvent(GrantId) ? After : Before).Intersect(run.Owned);
        public bool CanUsePort(string key, WindwardAbilityRun run)
            => (!IsAfterPort(key) || run.HasEvent(GrantId)) && AtPort(key).IsSubsetOf(run.Owned);

        public static Dictionary<string, WindwardRoomAbilityRoute> Capture(WindwardRoomGraph graph, PlayerPowerConfig config = null)
        {
            var routes = graph.nodes.ToDictionary(n => n.room.RoomId, n => new WindwardRoomAbilityRoute(n.room, config), StringComparer.Ordinal);
            ValidateEdges(graph, routes); return routes;
        }
        public static void ValidateEdges(WindwardRoomGraph graph, IReadOnlyDictionary<string, WindwardRoomAbilityRoute> rooms)
        {
            foreach (var edge in graph.connections)
                if (!rooms[edge.fromRoom].AtPort(edge.fromPort).SameAs(rooms[edge.toRoom].AtPort(edge.toPort)))
                    throw new InvalidOperationException("端口能力集合不同，必须经过正确的解锁差集：" + edge.fromRoom + " → " + edge.toRoom);
            var ids = rooms.Values.Where(p => p.IsUnlock).Select(p => p.GrantId).ToArray();
            if (ids.Distinct(StringComparer.Ordinal).Count() != ids.Length) throw new InvalidOperationException("解锁事件身份不能重复。");
        }
        /// <summary>逐状态遍历，不把分支进度求并集。锁门只阻止通行，不隐式授予。</summary>
        public static int Analyze(WindwardRoomGraph graph, IReadOnlyDictionary<string, WindwardRoomAbilityRoute> rooms,
            string start, string startPort = null, bool afterDiagnostic = false, IEnumerable<string> initialOwned = null, int maximumStates = 4096, WindwardAbilityRun seed = null)
        {
            ValidateEdges(graph, rooms);
            var first = rooms[start];
            if (first.IsAfterPort(startPort) && !afterDiagnostic) throw new InvalidOperationException("解锁后入口必须使用明确的解锁后诊断预设。");
            var initial = seed?.Copy() ?? new WindwardAbilityRun("analysis", initialOwned ?? (afterDiagnostic ? first.After : first.AtPort(startPort)).AllowedIds,
                afterDiagnostic && first.IsUnlock ? new[] { first.GrantId } : Array.Empty<string>());
            if (!first.AtPort(startPort).IsSubsetOf(initial.Owned)) throw new InvalidOperationException("起点要求尚未获得的能力。");
            var queue = new Queue<(string room, WindwardAbilityRun run)>(); queue.Enqueue((start, initial));
            var visited = new HashSet<string>(StringComparer.Ordinal); var reached = new HashSet<string>(StringComparer.Ordinal);
            while (queue.Count > 0)
            {
                var state = queue.Dequeue();
                string key = state.room + "\n" + state.run.StateKey;
                if (!visited.Add(key)) continue;
                if (visited.Count > maximumStates) throw new InvalidOperationException("能力路线分析达到状态上限，尚未验证。");
                reached.Add(state.room); var room = rooms[state.room];
                if (room.IsUnlock && !state.run.HasEvent(room.GrantId) && room.Before.IsSubsetOf(state.run.Owned))
                { var granted = state.run.Copy(); granted.Grant(room); queue.Enqueue((state.room, granted)); }
                foreach (var edge in graph.connections)
                {
                    string target = null, from = null, to = null;
                    if (edge.fromRoom == state.room) { target = edge.toRoom; from = edge.fromPort; to = edge.toPort; }
                    else if (edge.bidirectional && edge.toRoom == state.room) { target = edge.fromRoom; from = edge.toPort; to = edge.fromPort; }
                    if (target != null && room.CanUsePort(from, state.run) && rooms[target].CanUsePort(to, state.run))
                        queue.Enqueue((target, state.run));
                }
            }
            if (reached.Count != rooms.Count) throw new InvalidOperationException("此起点存在能力进度不可达小关：" + string.Join(", ", rooms.Keys.Except(reached)));
            return visited.Count;
        }
    }

    /// <summary>Flow拥有的本轮资格，次数/CD仍只属于原玩家Session。</summary>
    public sealed class WindwardAbilityRun
    {
        private readonly HashSet<string> _owned, _events;
        private readonly Dictionary<string, string> _routeSignatures = new(StringComparer.Ordinal);
        public string RunId { get; }
        public long Revision { get; private set; }
        public string[] Owned => _owned.OrderBy(x => x, StringComparer.Ordinal).ToArray();
        public string[] Events => _events.OrderBy(x => x, StringComparer.Ordinal).ToArray();
        internal string StateKey => string.Join("\n", Owned) + "\n--events--\n" + string.Join("\n", Events);
        public WindwardAbilityRun(string runId, IEnumerable<string> owned, IEnumerable<string> events = null)
        {
            if (string.IsNullOrWhiteSpace(runId)) throw new ArgumentException("缺少运行身份。");
            RunId = runId; _owned = new HashSet<string>(new WindwardAbilityPlan(owned).AllowedIds, StringComparer.Ordinal);
            _events = new HashSet<string>(StringComparer.Ordinal);
            foreach (string id in events ?? Array.Empty<string>())
                if (string.IsNullOrWhiteSpace(id) || id.Any(char.IsWhiteSpace) || id.Any(char.IsControl) || !_events.Add(id)) throw new ArgumentException("解锁事件身份缺失或重复。");
        }
        public bool HasEvent(string id) => id != null && _events.Contains(id);
        public bool Grant(WindwardRoomAbilityRoute route)
        {
            if (!route.IsUnlock) throw new InvalidOperationException("此房间没有解锁事件。");
            if (HasEvent(route.GrantId)) return false;
            if (!route.Before.IsSubsetOf(_owned)) throw new InvalidOperationException("尚未具备解锁前资格。");
            _owned.UnionWith(route.Grants); _events.Add(route.GrantId); Revision++; return true;
        }
        internal void AcceptSavedRoute(WindwardAbilityRouteStamp route) => _routeSignatures.Add(route.id, route.signature);
        public void BindRoute(WindwardRoomGraph graph, IReadOnlyDictionary<string, WindwardRoomAbilityRoute> routes)
        {
            var stamp = WindwardAbilityRouteStamp.Capture(graph, routes);
            if (_routeSignatures.TryGetValue(stamp.id, out string previous) && previous != stamp.signature)
                throw new InvalidOperationException("此路线能力规则已变化；原存档保留，需显式迁移后才能继续。");
            foreach (var route in routes.Values)
                if (route.IsUnlock && HasEvent(route.GrantId) && (!route.Before.IsSubsetOf(_owned) || !route.After.IsSubsetOf(_owned)))
                    throw new InvalidOperationException("已完成解锁事件与已获能力不一致。");
            _routeSignatures[stamp.id] = stamp.signature;
        }
        public WindwardAbilityProgress CaptureProgress()
        {
            var value = new WindwardAbilityProgress { owned = Owned, events = Events,
                routes = _routeSignatures.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => new WindwardAbilityRouteStamp { id = p.Key, signature = p.Value }).ToArray() };
            value.Validate(); return value;
        }
        public WindwardAbilityRun Copy()
        {
            var copy = new WindwardAbilityRun(RunId, Owned, Events) { Revision = Revision };
            foreach (var stamp in _routeSignatures) copy._routeSignatures.Add(stamp.Key, stamp.Value);
            return copy;
        }
    }
}
