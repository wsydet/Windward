using System;
using Game.Player;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.WindwardFlow
{
    [CreateAssetMenu(menuName = "Windward/Room Trial")]
    public sealed class WindwardRoomTrial : ScriptableObject
    {
        public WindwardRoomGraph graph;
        public string startRoom, startPort;
        [NonSerialized] internal WindwardAbilityRun AnalysisSeed;
        public bool includeNeighbors;
[Tooltip("仅供隔离逐房效果查看；保留真实能力和事件门禁，不判定整条路线可达资格。")]
        public bool authoringReview;
        [Tooltip("仅效果排查：既有默认点及接口的支撑/净空待修项作为提示，实际试玩起点仍必须安全。不代表接口通行验收。")]
        public bool allowIncompleteInterfaceReview;
        [Tooltip("旧资源保留历史诊断身份；新正式测试必须选Profile。")]
        public WindwardAbilityTrialMode abilityMode;
        public WindwardAbilityPlan CaptureAbilities(PlayerPowerConfig powers)
        {
            var routes = CaptureRoutes(powers);
            return routes == null ? null : abilityMode == WindwardAbilityTrialMode.AfterUnlockDiagnostic
                ? routes[startRoom].After : routes[startRoom].AtPort(startPort);
        }
        public Dictionary<string, WindwardRoomAbilityRoute> CaptureRoutes(PlayerPowerConfig powers)
        {
            if (!Enum.IsDefined(typeof(WindwardAbilityTrialMode), abilityMode))
                throw new InvalidOperationException("未知能力试玩模式。");
            if (graph?.IsWindpathPilot == true && abilityMode == WindwardAbilityTrialMode.LegacyDiagnostic)
                throw new InvalidOperationException("风径样房必须使用能力配置。");
            if (WindwardPlaytestAbilities.Enabled && graph?.IsWindpathPilot != true)
            {
                if (graph == null) throw new InvalidOperationException("缺少小关图。");
                var playtest = WindwardPlaytestAbilities.Capture(powers);
                return graph.nodes.ToDictionary(n => n.room.RoomId, n => new WindwardRoomAbilityRoute(playtest), StringComparer.Ordinal);
            }
            if (abilityMode == WindwardAbilityTrialMode.LegacyDiagnostic) return null;
            if (graph == null) throw new InvalidOperationException("缺少小关图。");
            if (powers == null) throw new InvalidOperationException("Profile试玩需要明确的实际玩家装配，不能仅按能力名称放行。");
            var routes = WindwardRoomAbilityRoute.Capture(graph, powers);
            if (abilityMode == WindwardAbilityTrialMode.AfterUnlockDiagnostic && !routes[startRoom].IsUnlock)
                throw new InvalidOperationException("解锁后诊断预设只能用于真实解锁关。");
            if (routes[startRoom].IsAfterPort(startPort) && abilityMode != WindwardAbilityTrialMode.AfterUnlockDiagnostic)
                throw new InvalidOperationException("解锁后入口必须使用明确的解锁后诊断预设。");
            return routes;
        }
        public bool waveUnlocked = true;
        [Range(0, 1)] public int waveUses = 1;
        [Min(.001f)] public float initialHealth = 1;
        [TextArea] public string worldConditions = "已有机关初始状态；无临时风；零初速";
        public Vector2 StartSpawn => WindwardRoomLayout.Solve(graph)[startRoom].Place(graph.Room(startRoom).StartSpawn(startPort));
        public WindwardRoomPlan Capture(PlayerPowerConfig powers = null, string entryCheckpointId = null, WindwardAbilityPlan initialAbilities = null)
        {
            if (graph == null) throw new InvalidOperationException("缺少小关图。");
            graph.Validate(); graph.Room(startRoom).StartSpawn(startPort);
            var active=new HashSet<string>{startRoom};if(includeNeighbors)active.UnionWith(graph.PhysicalNeighbors(startRoom));
            var queue=new Queue<string>(active);
            while(queue.Count>0)foreach(string dependency in graph.Room(queue.Dequeue()).RequiredRoomIds)if(active.Add(dependency))queue.Enqueue(dependency);
            foreach(string id in active)if(!graph.Room(id).HasContentScene)throw new InvalidOperationException(graph.Room(id).name+"：仍为接口方案，请先生成内容场景。");
            if (!float.IsFinite(initialHealth) || initialHealth <= 0 || waveUses < 0 || waveUses > 1)
                throw new InvalidOperationException("试玩生命/挥旗初态非法。");
            var routes = CaptureRoutes(powers);
            bool after = abilityMode == WindwardAbilityTrialMode.AfterUnlockDiagnostic;
            // Single trials close every external gate; they do not certify whole-route progress.
            // CaptureRoutes still validates every declared edge and the selected port stage;
            // runtime preparation independently checks the actual owned qualification.
            if (routes != null && includeNeighbors && !authoringReview) WindwardRoomAbilityRoute.Analyze(graph, routes, startRoom, startPort, after, seed: AnalysisSeed);
            var abilities = routes == null ? null : after ? routes[startRoom].After : routes[startRoom].AtPort(startPort);
            // Unity序列化复制可变字段；资源引用在下面逐个转换为独立副本。
            var layout = WindwardRoomLayout.Solve(graph);
            var copy = Instantiate(graph); copy.hideFlags = HideFlags.DontSave;
            copy.nodes = Array.ConvertAll(graph.nodes, n => new WindwardRoomNode {
                room = Instantiate(n.room), graphPosition = n.graphPosition, authoredWorldOrigin = n.authoredWorldOrigin });
            foreach (var n in copy.nodes) { n.room.hideFlags = HideFlags.DontSave; n.room.ApplyPlacement(layout[n.room.RoomId]); }
            copy.layoutMode = WindwardRoomLayoutMode.AuthoredWorld; // projected runtime view; never solve it twice
            return new WindwardRoomPlan(copy, startRoom, startPort, includeNeighbors,
                abilities?.WaveAllowed ?? waveUnlocked, waveUses, initialHealth, abilities, routes, after, entryCheckpointId, authoringReview, initialAbilities, layout);
        }
    }
    public enum WindwardAbilityTrialMode { LegacyDiagnostic, Profile, AfterUnlockDiagnostic }
    public sealed class WindwardRoomPlan : IDisposable
    {
        public readonly WindwardRoomGraph Graph;
        public readonly WindwardRoomLayout Layout;
        public readonly WindwardAbilityPlan Abilities;
        public readonly WindwardAbilityPlan InitialAbilities;
        public readonly IReadOnlyDictionary<string, WindwardRoomAbilityRoute> Routes;
        public readonly bool AfterUnlockDiagnostic;
        public readonly string StartRoom, StartPort;
        public readonly string EntryCheckpointId;
        public readonly bool IncludeNeighbors, WaveUnlocked, AuthoringReview;
        public readonly int WaveUses;
        public readonly float Health;
        public Vector2 StartSpawn => Graph.Room(StartRoom).StartSpawn(StartPort);
#if UNITY_EDITOR
        private readonly Dictionary<string, string> _contentHashes;
#endif
        internal WindwardRoomPlan(WindwardRoomGraph graph, string room, string port, bool neighbors, bool unlocked, int uses, float health,
            WindwardAbilityPlan abilities, IReadOnlyDictionary<string, WindwardRoomAbilityRoute> routes, bool after, string entryCheckpointId = null, bool authoringReview = false, WindwardAbilityPlan initialAbilities = null, WindwardRoomLayout layout = null)
        {
            Layout = layout ?? WindwardRoomLayout.Solve(graph);
            EntryCheckpointId = entryCheckpointId; AuthoringReview = authoringReview;
            InitialAbilities = initialAbilities;
            Routes = routes; AfterUnlockDiagnostic = after;
            Abilities = abilities; Graph = graph; StartRoom = room; StartPort = port; IncludeNeighbors = neighbors; WaveUnlocked = unlocked; WaveUses = uses; Health = health;
#if UNITY_EDITOR
            _contentHashes = graph.nodes.ToDictionary(n => n.room.RoomId,
                n => UnityEditor.AssetDatabase.GetAssetDependencyHash(n.room.ContentScenePath).ToString());
#endif
        }
        public void ValidateContentUnchanged(WindwardRoomDefinition room)
        {
            if(!room.HasContentScene)throw new InvalidOperationException(room.name+"：内容场景尚未生成。");
#if UNITY_EDITOR
            if (_contentHashes[room.RoomId] != UnityEditor.AssetDatabase.GetAssetDependencyHash(room.ContentScenePath).ToString())
                throw new InvalidOperationException("本次冻结后的内容场景依赖已变化，请停止并重新启动：" + room.RoomId);
#endif
        }
        private bool _disposed;
        public void Dispose()
        {
            if (_disposed) return; _disposed = true;
            foreach (var n in Graph.nodes) if (n.room != null) UnityEngine.Object.DestroyImmediate(n.room);
            UnityEngine.Object.DestroyImmediate(Graph);
        }
    }
}
