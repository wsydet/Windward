using System;
using System.Collections.Generic;
using System.Linq;
using Game.WindwardFlow;

namespace Game.WindwardStickers
{
    /// <summary>Detached, immutable display input for current or completed flags. No live run/service ownership.</summary>
    public sealed class WindwardFlagViewSnapshot
    {
        private readonly WindwardFlagPlacement[] _placements;
        public int Count => _placements.Length;
        public WindwardFlagViewSnapshot(IEnumerable<WindwardFlagPlacement> placements)
        {
            if (placements == null) throw new ArgumentNullException(nameof(placements));
            var ids = new HashSet<string>(StringComparer.Ordinal);
            var layers = new HashSet<int>();
            _placements = placements.Select(p =>
            {
                if (p == null || string.IsNullOrWhiteSpace(p.instanceId) || !ids.Add(p.instanceId) ||
                    !layers.Add(p.layer) || p.typeId < 1 || p.typeId > 13 || p.typeId == 2 || p.typeId == 3 ||
                    !float.IsFinite(p.x) || !float.IsFinite(p.y) || p.x < 0 || p.x > 1 || p.y < 0 || p.y > 1)
                    throw new ArgumentException("Invalid flag display snapshot.", nameof(placements));
                return new WindwardFlagPlacement { instanceId = p.instanceId, typeId = p.typeId,
                    layer = p.layer, x = p.x, y = p.y };
            }).OrderBy(p => p.layer).ToArray();
        }
        internal WindwardFlagPlacement[] CopyPlacements() => _placements.Select(p =>
            new WindwardFlagPlacement { instanceId = p.instanceId, typeId = p.typeId,
                layer = p.layer, x = p.x, y = p.y }).ToArray();
    }
}
