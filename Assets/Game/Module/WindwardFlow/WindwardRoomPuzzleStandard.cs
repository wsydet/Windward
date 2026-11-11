using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.WindwardFlow
{
    public enum WindwardRoomPassage { Unspecified, Walk, Vertical, Drop, Mechanism }

    /// <summary>版本化拼图几何契约；符合几何不代表净空、支撑或实际通行已验收。旧资产不自动采用。</summary>
    public static class WindwardRoomPuzzleStandard
    {
        public const int Version = 7;
        // Explicit opt-in for retained physical openings that do not use standard slots.
        // Zero continues to inherit the room version for all existing assets.
        public const int RetainedOpeningVersion = -1;
        public const float ProtectionSide = 1, ProtectionTop = 1, ProtectionBottom = 2;
        public static bool IsStandardVersion(int version) => version is 1 or 2 or 3 or 4 or 5 or 6 or 7;
        public static int SlotsPerUnit(WindwardRoomSide side, int version = Version) =>
            version >= 2 && side is (WindwardRoomSide.Top or WindwardRoomSide.Bottom) ? 5 : 3;
        // v4按核心模块拼接，整房只加一次外圈。旧版本保留40×23语义。
        public const float CoreWidth = 40, CoreHeight = 21;
        public const float BlockWidth = 42, BlockHeight = 24, Tolerance = .01f;
        public const float ViewWidth = 42, ViewHeight = 23.625f;
        public const float BottomOverhang = .375f;
        public static Vector2 PlacementStep => new(BlockWidth, BlockHeight);
        /// <summary>Unity向上坐标：v6完整外框按整数模块摆放；v5保留视界步长和保护边重叠的历史解释。</summary>
        public static Rect LogicalBoundary(Rect outer, int version) => version == 5
            ? new Rect(outer.xMin, outer.yMin + BottomOverhang, outer.width, outer.height - BottomOverhang) : outer;
        public static Rect PassageBoundary(Rect outer, int version) => version >= 5 ? LogicalBoundary(outer,version)
            : version >= 4 ? InnerBoundary(outer) : outer;
        /// <summary>仅v5允许上下保护区有0.375格共边；核心和任一方核心被覆盖始终非法。</summary>
        public static string OverlapProblem(WindwardRoomDefinition a, WindwardRoomDefinition b)
        {
            if(a.PuzzleGeometryVersion<5||b.PuzzleGeometryVersion<5)return null;
            var x=a.ConnectionBoundary;var y=b.ConnectionBoundary;
            bool Intersects(Rect p,Rect q)=>Mathf.Min(p.xMax,q.xMax)-Mathf.Max(p.xMin,q.xMin)>Tolerance &&
                Mathf.Min(p.yMax,q.yMax)-Mathf.Max(p.yMin,q.yMin)>Tolerance;
            if(!Intersects(x,y))return null;
            if(a.PuzzleGeometryVersion>=6||b.PuzzleGeometryVersion>=6)return "整数模块房间外框不得重叠。";
            if(Intersects(InnerBoundary(x),y)||Intersects(x,InnerBoundary(y)))return "房间保护边覆盖核心内容。";
            var lx=LogicalBoundary(x,5);var ly=LogicalBoundary(y,5);
            if(Intersects(lx,ly)||Mathf.Abs(Mathf.Min(x.yMax,y.yMax)-Mathf.Max(x.yMin,y.yMin)-BottomOverhang)>Tolerance)
                return "只允许上下逻辑接边的0.375格保护区重叠。";
            return null;
        }
        private const float LegacyWidth = 40, LegacyHeight = 23;
        public static int VersionFor(WindwardRoomDefinition room, WindwardRoomPort port) =>
            port.IsOpening && port.geometryVersion == RetainedOpeningVersion ? 0 :
            port.geometryVersion == 0 ? room.PuzzleGeometryVersion : port.geometryVersion;
        public static bool HasStandardEndpoints(WindwardRoomDefinition room) => room.PuzzleGeometryVersion != 0 || room.ActiveEndpoints.Any(p => VersionFor(room,p) != 0);
        public static Vector2 BlockSize => new(BlockWidth, BlockHeight);
        public static bool IsDedicated(WindwardRoomDefinition room, WindwardRoomPort port) =>
            port.IsOpening && room.Openings.Single(o => o.id == port.Key).dedicated;
        public static float SlotLength(WindwardRoomSide side, int version = Version) => version >= 4 ?
            (side is WindwardRoomSide.Top or WindwardRoomSide.Bottom ? CoreWidth / 5 : CoreHeight / 3) :
            (side is WindwardRoomSide.Top or WindwardRoomSide.Bottom ? LegacyWidth - (version >= 3 ? 2 * ProtectionSide : 0) : LegacyHeight - (version >= 3 ? ProtectionTop + ProtectionBottom : 0)) / SlotsPerUnit(side,version);
        public static Rect Boundary(Vector2 origin, Vector2Int size, int version = Version)
        {
            if (size.x < 1 || size.y < 1) throw new ArgumentException("拼图尺寸必须是正整数宽×高。");
            var extent = version >= 6 ? new Vector2(BlockWidth * size.x, BlockHeight * size.y) : version >= 5 ? new Vector2(ViewWidth * size.x, ViewHeight * size.y + BottomOverhang) : version >= 4 ? new Vector2(CoreWidth * size.x + 2 * ProtectionSide,
                CoreHeight * size.y + ProtectionTop + ProtectionBottom) : new Vector2(LegacyWidth * size.x, LegacyHeight * size.y);
            return new Rect(origin, extent);
        }
        /// <summary>只计算目标槽范围，不写入旧边界、世界原点、锚点或Opening。</summary>
        public static Rect Aperture(WindwardRoomDefinition room, WindwardRoomPort port)
        {
            if (port.IsOpening && (port.geometryVersion == RetainedOpeningVersion || IsDedicated(room, port)))
            {
                var opening = room.Openings.Single(o => o.id == port.Key);
                var boundary = room.ConnectionBoundary;
                float extent = opening.max - opening.min;
                return opening.side switch {
                    WindwardRoomSide.Top => new(opening.min, boundary.yMax, extent, 0),
                    WindwardRoomSide.Bottom => new(opening.min, boundary.yMin, extent, 0),
                    WindwardRoomSide.Left => new(boundary.xMin, opening.min, 0, extent),
                    _ => new(boundary.xMax, opening.min, 0, extent) };
            }
            int version=VersionFor(room,port);if(version==0)version=6;
            return Aperture(room.ConnectionBoundary, room.PortGridSize, port.side, port.slot, port.CoveredSlotCount, version);
        }
        public static Rect InnerBoundary(Rect outer) => new(outer.xMin + ProtectionSide, outer.yMin + ProtectionBottom,
            outer.width - 2 * ProtectionSide, outer.height - ProtectionTop - ProtectionBottom);
        public static Rect Aperture(Rect boundary, Vector2Int size, WindwardRoomSide side, int slot, int count, int version = Version)
        {
            int perUnit = SlotsPerUnit(side, version);
            bool horizontal = side is WindwardRoomSide.Top or WindwardRoomSide.Bottom;
            int slots = perUnit * (horizontal ? size.x : size.y);
            if (slot < 0 || count < 1 || slot + count > slots) throw new ArgumentException("连续槽组必须位于同一条外围边内。");
            float length = SlotLength(side, version);
            float Position(int index, bool end)
            {
                if (version < 3) return (index + (end ? 1 : 0)) * length;
                if (version >= 5) return index / perUnit * (horizontal ? BlockWidth : version >= 6 ? BlockHeight : ViewHeight) +
                    (horizontal ? ProtectionSide : ProtectionTop) + (index % perUnit + (end ? 1 : 0)) * length;
                if (version >= 4) return (horizontal ? ProtectionSide : ProtectionTop) + (index + (end ? 1 : 0)) * length;
                int unit = index / perUnit, member = index % perUnit;
                return unit * (horizontal ? LegacyWidth : LegacyHeight) + (horizontal ? ProtectionSide : ProtectionTop) +
                    (member + (end ? 1 : 0)) * length;
            }
            float inset = version >= 7 && horizontal ? 2 : 0;
            float start = Position(slot, false) + inset, finish = Position(slot + count - 1, true) - inset, extent = finish - start;
            // v4以内框边界为共同交接面，外保护圈可在邻房重叠；槽切向仍扣最外围保护边。
            var plane = PassageBoundary(boundary,version);
            return side switch {
                WindwardRoomSide.Top => new(boundary.xMin + start, plane.yMax, extent, 0),
                WindwardRoomSide.Bottom => new(boundary.xMin + start, plane.yMin, extent, 0),
                WindwardRoomSide.Left => new(plane.xMin, boundary.yMax - finish, 0, extent),
                _ => new(plane.xMax, boundary.yMax - finish, 0, extent) };
        }
        public static WindwardRoomPassage Passage(WindwardRoomDefinition room, WindwardRoomPort port) =>
            port.IsOpening ? room.Openings.Single(o => o.id == port.Key).passage : port.passage;
        public static string[] GeometryProblems(WindwardRoomDefinition room, IEnumerable<WindwardRoomPort> endpoints = null)
        {
            var problems = new List<string>();
            if (!room.UsesScreenPerimeter || room.PortGridSize.x < 1 || room.PortGridSize.y < 1)
                return new[] { "标准拼图需要正整数外围槽版型。" };
            var selected = (endpoints ?? room.ActiveEndpoints).ToArray();
            int version = room.PuzzleGeometryVersion != 0 ? room.PuzzleGeometryVersion : selected.Select(p => VersionFor(room,p)).FirstOrDefault(v => v != 0);
            var expected = Boundary(room.ConnectionBoundary.min, room.PortGridSize, version == 0 ? Version : version);
            if (Vector2.Distance(expected.size, room.ConnectionBoundary.size) > Tolerance)
                problems.Add($"连接边界须为 {expected.width:0.###}×{expected.height:0.###}；当前 {room.ConnectionBoundary.width:0.###}×{room.ConnectionBoundary.height:0.###}。");
            if (room.PuzzleGeometryVersion != 0 && room.EdgeSpans.Length != 0 || room.EdgeSpans.Any(span =>
                selected.Any(p => !p.IsOpening && span.side == p.side && span.unit == p.slot / room.SlotsPerUnit(p.side))))
                problems.Add("标准口不能使用旧固定区段；尚未迁移的其他口必须单列兼容映射。");
            foreach (var port in selected)
            {
                var aperture = Aperture(room, port);
                if (IsDedicated(room, port))
                {
                    var opening = room.Openings.Single(o => o.id == port.Key);
                    if (room.PuzzleGeometryVersion != Version || port.geometryVersion != Version ||
                        string.IsNullOrWhiteSpace(room.DedicatedConnectionGroup) ||
                        string.IsNullOrWhiteSpace(opening.pairedRoomId) || opening.pairedRoomId == room.RoomId ||
                        string.IsNullOrWhiteSpace(opening.pairedPort) || port.CoveredSlotCount != 1 ||
                        port.side is not (WindwardRoomSide.Left or WindwardRoomSide.Right) ||
                        Passage(room, port) != WindwardRoomPassage.Walk ||
                        Mathf.Abs(aperture.height - SlotLength(port.side, Version)) > Tolerance)
                        problems.Add(port.Key + "：专用口须为显式同组配对、单个7格侧向步行口，不能作为旧口豁免。");
                }
                if (Vector2.Distance(room.Anchor(port), aperture.center) > Tolerance)
                    problems.Add(port.Key + "：真实锚点未对齐标准槽组中心。");
                if (!Enum.IsDefined(typeof(WindwardRoomPassage), Passage(room, port)) || Passage(room, port) == WindwardRoomPassage.Unspecified)
                    problems.Add(port.Key + "：需明确步行/竖向/下落/机关通行类型。");
                bool horizontal = port.side is WindwardRoomSide.Top or WindwardRoomSide.Bottom;
                var passage = Passage(room, port);
                if (passage == WindwardRoomPassage.Walk && horizontal ||
                    passage is WindwardRoomPassage.Vertical or WindwardRoomPassage.Drop && !horizontal)
                    problems.Add(port.Key + "：步行接缝须为左/右边，竖向和下落通道须为上/下边。");
                if (passage == WindwardRoomPassage.Drop &&
                    (port.side == WindwardRoomSide.Top && (!port.entrance || port.exit) ||
                     port.side == WindwardRoomSide.Bottom && (port.entrance || !port.exit)))
                    problems.Add(port.Key + "：单向下落应从底边离开、从顶边进入；不能声明双向。");
                if (!port.entrance && !port.exit || !float.IsFinite(port.triggerSize.x) || !float.IsFinite(port.triggerSize.y))
                    problems.Add(port.Key + "：方向和触发区须有效且有限。");
                if (VersionFor(room,port)>=5&&port.side==WindwardRoomSide.Bottom&&port.entrance&&port.exit&&
                    (!float.IsFinite(port.bottomExitGapOffset)||port.bottomExitGapOffset<0||
                     port.bottomExitGapOffset+room.AuthoringFootprint.x+.25f>aperture.width-.5f))
                    problems.Add(port.Key+"：底口下行缝须位于开口内并保留至少0.5格平台。");
                float extent = horizontal ? aperture.width : aperture.height;
                if ((horizontal ? port.triggerSize.x : port.triggerSize.y) < extent - Tolerance)
                    problems.Add(port.Key + "：触发区未覆盖完整槽组。");
                if (port.IsOpening)
                {
                    var opening = room.Openings.Single(o => o.id == port.Key);
                    if (Mathf.Abs(opening.min - (horizontal ? aperture.xMin : aperture.yMin)) > Tolerance ||
                        Mathf.Abs(opening.max - (horizontal ? aperture.xMax : aperture.yMax)) > Tolerance)
                        problems.Add(port.Key + "：Opening真实范围未对齐固定长度连续槽组。");
                }
            }
            // 专用位置不以首槽编号代替占用检查；必须按实际范围排除重叠/分拆连续口。
            var active = room.ActiveEndpoints.ToArray();
            for (int i = 0; i < active.Length; i++) for (int j = i + 1; j < active.Length; j++)
            {
                var a = active[i]; var b = active[j];
                if (a.side != b.side || !IsDedicated(room, a) && !IsDedicated(room, b)) continue;
                var x = Aperture(room, a); var y = Aperture(room, b);
                if (Mathf.Min(x.yMax, y.yMax) - Mathf.Max(x.yMin, y.yMin) >= -Tolerance)
                    problems.Add(a.Key + " / " + b.Key + "：专用口实际占用重叠或相接；连续宽口不能分成独立触发器。");
            }
            return problems.ToArray();
        }
        public static string MatchProblem(WindwardRoomDefinition a, WindwardRoomPort ap, WindwardRoomDefinition b, WindwardRoomPort bp)
        {
            if (IsDedicated(a, ap) || IsDedicated(b, bp))
            {
                if (!IsDedicated(a, ap) || !IsDedicated(b, bp) || ap.geometryVersion != Version || bp.geometryVersion != Version ||
                    string.IsNullOrWhiteSpace(a.DedicatedConnectionGroup) || a.DedicatedConnectionGroup != b.DedicatedConnectionGroup)
                    return "专用积木只能与同组且互相登记的专用口配对。";
                var ao = a.Openings.Single(o => o.id == ap.Key); var bo = b.Openings.Single(o => o.id == bp.Key);
                if (ao.pairedRoomId != b.RoomId || ao.pairedPort != bp.Key || bo.pairedRoomId != a.RoomId || bo.pairedPort != ap.Key)
                    return "专用口的指定房间/端口不匹配，不能作为通用积木替换。";
            }
            if (VersionFor(a, ap) == 0 && VersionFor(b, bp) == 0) return null;
            if (!IsStandardVersion(VersionFor(a, ap)) || VersionFor(a, ap) != VersionFor(b, bp))
                return "标准拼图不能与未规范化旧接口混接；先完成样板兼容映射。";
            if ((ap.side, bp.side) is not ((WindwardRoomSide.Left, WindwardRoomSide.Right) or
                (WindwardRoomSide.Right, WindwardRoomSide.Left) or (WindwardRoomSide.Top, WindwardRoomSide.Bottom) or
                (WindwardRoomSide.Bottom, WindwardRoomSide.Top)) || ap.CoveredSlotCount != bp.CoveredSlotCount)
                return "标准拼图必须是相对边、相同连续槽数。";
            if (VersionFor(a, ap) >= 3)
            {
                var aa = Aperture(a, ap); var ba = Aperture(b, bp);
                if (Mathf.Abs(aa.width + aa.height - ba.width - ba.height) > Tolerance)
                    return "保护边接口实际净宽不同；不能跨模块墙段静默接成等宽口。";
            }
            if (Passage(a, ap) == WindwardRoomPassage.Unspecified || Passage(a, ap) != Passage(b, bp))
                return "标准接口通行类型不兼容。";
            return null;
        }
    }
}
