using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Game.WindwardFlow
{
    /// <summary>原进度中的能力值；不保存次数、CD、临时动作或玩家引用。</summary>
    [Serializable]
    public sealed class WindwardAbilityProgress
    {
        public string[] owned = Array.Empty<string>();
        public string[] events = Array.Empty<string>();
        public WindwardAbilityRouteStamp[] routes = Array.Empty<WindwardAbilityRouteStamp>();
        public void Validate()
        {
            if (owned == null || events == null || routes == null || owned.Length > 4096 || events.Length > 4096 || routes.Length > 512)
                throw new ArgumentException("能力进度集合缺失或超出上限。");
            try { new WindwardAbilityRun("validation", owned, events); }
            catch (Exception error) when (error is ArgumentException or InvalidOperationException)
            { throw new ArgumentException("能力进度身份无效。", error); }
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var route in routes)
                if (route == null || !Hex(route.id) || !Hex(route.signature) || !ids.Add(route.id))
                    throw new ArgumentException("能力路线签名缺失、无效或重复。");
            if (routes.Length == 0) throw new ArgumentException("能力进度必须绑定已进入的路线规则。");
        }
        private static bool Hex(string value) => value?.Length == 64 && value.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');
        public WindwardAbilityProgress Copy()
        {
            Validate();
            return new WindwardAbilityProgress { owned = (string[])owned.Clone(), events = (string[])events.Clone(),
                routes = routes.Select(r => new WindwardAbilityRouteStamp { id = r.id, signature = r.signature }).ToArray() };
        }
        public WindwardAbilityRun Restore(string runId)
        {
            Validate(); var run = new WindwardAbilityRun(runId, owned, events);
            foreach (var route in routes) run.AcceptSavedRoute(route);
            return run;
        }
    }
    [Serializable]
    public sealed class WindwardAbilityRouteStamp
    {
        public string id, signature;
        /// <summary>只绑定业务能力规则和稳定身份；美术、排版与实例顺序不影响续玩。</summary>
        public static WindwardAbilityRouteStamp Capture(WindwardRoomGraph graph, IReadOnlyDictionary<string, WindwardRoomAbilityRoute> routes)
        {
            byte[] Bytes(Action<BinaryWriter> write)
            { using var stream = new MemoryStream(); using (var writer = new BinaryWriter(stream, Encoding.UTF8, true)) write(writer); return stream.ToArray(); }
            string Hash(byte[] data)
            { using var sha = SHA256.Create(); return BitConverter.ToString(sha.ComputeHash(data)).Replace("-", "").ToLowerInvariant(); }
            var nodes = graph.nodes.OrderBy(n => n.room.RoomId, StringComparer.Ordinal).ToArray();
            string id = Hash(Bytes(writer => { writer.Write("windward-room-set-v1"); foreach (var n in nodes) writer.Write(n.room.RoomId); }));
            string signature = Hash(Bytes(writer => {
                writer.Write("windward-ability-rules-v1");
                foreach (var n in nodes)
                {
                    var room = n.room; var route = routes[room.RoomId]; writer.Write(room.RoomId);
                    void Values(IEnumerable<string> values) { var a = values.OrderBy(v => v, StringComparer.Ordinal).ToArray(); writer.Write(a.Length); foreach (var v in a) writer.Write(v); }
                    Values(route.Before.AllowedIds); Values(route.After.AllowedIds); Values(route.Grants); writer.Write(route.GrantId ?? "");
                    var ports = room.ActiveEndpoints.OrderBy(p => p.Key, StringComparer.Ordinal).ToArray(); writer.Write(ports.Length);
                    foreach (var p in ports) { writer.Write(p.Key); writer.Write((int)p.side); writer.Write(p.entrance); writer.Write(p.exit); writer.Write(route.IsAfterPort(p.Key)); }
                }
                var edges = graph.connections.Select(e => new[] { e.fromRoom, e.fromPort, e.toRoom, e.toPort, e.bidirectional ? "1" : "0" })
                    .OrderBy(e => string.Join("\n", e), StringComparer.Ordinal).ToArray();
                writer.Write(edges.Length); foreach (var edge in edges) foreach (var v in edge) writer.Write(v);
            }));
            return new WindwardAbilityRouteStamp { id = id, signature = signature };
        }
    }
}
