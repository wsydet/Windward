using System;
using System.Linq;
using UnityEngine;

namespace Game.WindwardFlow
{
    public enum WindwardRoomSide { Top, Bottom, Left, Right }
    public enum WindwardRoomPortLayout { LegacyTwelve, ScreenPerimeter }
    [Serializable]
    public sealed class WindwardRoomEdgeSpan
    {
        public WindwardRoomSide side;
        // Legacy spans cover the whole side. Screen-perimeter spans belong to one outer unit edge.
        public int unit = -1;
        public float min, max;
    }
    [Serializable]
    public sealed class WindwardRoomPort
    {
        // 单槽形态仍沿用原开口身份，供存档、能力和通道查找使用。
        [NonSerialized] internal string variantKey;
        [NonSerialized] internal string openingId;
        [NonSerialized] internal int openingSlots = 1;
        public WindwardRoomSide side;
        [Min(0)] public int slot;
        public bool enabled;
        public bool entrance = true, exit = true;
        public WindwardRoomPassage passage;
        // 0继承房间版本（旧房间仍为0）；逐口规范化只显式登记实际完成的口。
        public int geometryVersion;
        public float bottomExitGapOffset;
        public Vector2 spawn;
        public Vector2 triggerSize = new(1, 4);
        public string Key => variantKey ?? (string.IsNullOrEmpty(openingId) ? side + "/" + slot : openingId);
        public bool IsOpening => !string.IsNullOrEmpty(openingId);
        public int CoveredSlotCount => IsOpening ? openingSlots : 1;
        public Vector2 Anchor(Rect boundary)
        {
            float t = (slot + .5f) / 3;
            return side switch {
                WindwardRoomSide.Top => new(Mathf.Lerp(boundary.xMin, boundary.xMax, t), boundary.yMax),
                WindwardRoomSide.Bottom => new(Mathf.Lerp(boundary.xMin, boundary.xMax, t), boundary.yMin),
                WindwardRoomSide.Left => new(boundary.xMin, Mathf.Lerp(boundary.yMax, boundary.yMin, t)),
                _ => new(boundary.xMax, Mathf.Lerp(boundary.yMax, boundary.yMin, t)) };
        }
    }

    [Serializable]
    public sealed class WindwardRoomOpening
    {
        public string id;
        public WindwardRoomSide side;
        [Min(0)] public int firstSlot;
        [Min(1)] public int slotCount = 1;
        public bool entrance = true, exit = true;
        public WindwardRoomPassage passage;
        // 0继承房间版本（旧房间仍为0）；逐口规范化只显式登记实际完成的口。
        public int geometryVersion;
        public float min, max;
        [Tooltip("专用标准尺寸口：位置显式指定，只允许与登记的房间/端口配对，不是旧口兼容豁免。")]
        public bool dedicated;
        [Tooltip("允许标准侧边上、中双槽在蓝图中仅启用中槽。")]
        public bool allowMiddleOnly;
        public string pairedRoomId, pairedPort;
        [Min(.01f)] public float thickness = 1;
        public float bottomExitGapOffset;
        public Vector2 spawn;
        public bool Contains(WindwardRoomPort slot) => slot.side == side && slot.slot >= firstSlot && slot.slot < firstSlot + slotCount;
        internal WindwardRoomPort Endpoint() => new() {
            openingId = id, openingSlots = slotCount, side = side, slot = firstSlot, enabled = true,
            entrance = entrance, exit = exit, passage = passage, geometryVersion = geometryVersion, spawn = spawn, bottomExitGapOffset = bottomExitGapOffset,
            triggerSize = side is WindwardRoomSide.Left or WindwardRoomSide.Right ? new(thickness, max - min) : new(max - min, thickness) };
    }

    /// <summary>运行与制作共用的小关身份。地图唯一数据仍是独立 Unity 内容场景。</summary>
    [CreateAssetMenu(menuName = "Windward/Room Definition")]
    public sealed class WindwardRoomDefinition : ScriptableObject
    {
        [SerializeField] private string _roomId, _contentScenePath, _contentSceneGuid;
        [SerializeField] private WindwardRoomPortLayout _portLayout;
        [SerializeField] private Vector2Int _portGridSize = Vector2Int.one;
        [SerializeField, Tooltip("0保留旧接口；1为每边三槽；2为顶底五槽、左右三槽；3为旧逐屏保护边；4为旧40×21核心累加；5按42×23.625步长，底部外延0.375，左/右/上1、底2。6按42×24整数步长，外框不重叠，核心(42w-2)×(24h-3)。几何符合不代表实际通行已验收。")]
        private int _puzzleGeometryVersion;
        public int PuzzleGeometryVersion => _puzzleGeometryVersion;
#if UNITY_EDITOR
        [SerializeField] private UnityEditor.SceneAsset _contentScene;
        [SerializeField] private string _authoringTitle;
        [SerializeField] private string _authoringTheme;
        [SerializeField, TextArea] private string _unlockTriggerPlan;
        public string AuthoringTheme => _authoringTheme;
        public string UnlockTriggerPlan => _unlockTriggerPlan;
        [SerializeField] private Vector2Int _authoringSize = Vector2Int.one;
        [SerializeField] private Texture2D _authoringScreenshot;
        [SerializeField] private WindwardRoomDefinition _authoringCameraTemplate;
        [SerializeField] private WindwardLevel _authoringGameplayTemplate;
        public string AuthoringTitle => string.IsNullOrWhiteSpace(_authoringTitle) ? name : _authoringTitle;
        public Vector2Int AuthoringSize => UsesScreenPerimeter ? PortGridSize : new(Mathf.Max(1, _authoringSize.x), Mathf.Max(1, _authoringSize.y));
        public Texture2D AuthoringScreenshot => _authoringScreenshot;
        public WindwardRoomDefinition AuthoringCameraTemplate => _authoringCameraTemplate;
        public WindwardLevel AuthoringGameplayTemplate => _authoringGameplayTemplate;
#endif
        // Runtime geometry validation uses the same footprint as the authoring tools.
        [SerializeField] private Vector2 _authoringFootprint = new(1, 1.75f);
        public Vector2 AuthoringFootprint => _authoringFootprint;
        [SerializeField] private string _sourceSceneGuid, _sourceCameraKey, _legacyLevelId;
        [SerializeField] private Rect _connectionBoundary;
        [SerializeField] private WindwardRoomPort[] _ports = Array.Empty<WindwardRoomPort>();
        [SerializeField] private WindwardRoomEdgeSpan[] _edgeSpans = Array.Empty<WindwardRoomEdgeSpan>();
        [SerializeField] private WindwardRoomOpening[] _openings = Array.Empty<WindwardRoomOpening>();
        [SerializeField, Tooltip("专用配对组；普通房留空。专用口只与同组且互相登记的端口连接。")]
        private string _dedicatedConnectionGroup;
        public string DedicatedConnectionGroup => _dedicatedConnectionGroup;
        public bool HasDedicatedOpenings => Openings.Any(o => o != null && o.dedicated);
        [SerializeField, Tooltip("竖向接口等待完整玩家越过边界，避免攀升贴边时提前往返切镜。旧候选默认保持中心点规则。")]
        private bool _wholeBodyVerticalCrossing;
        [SerializeField] private bool _hasDefaultSpawn;
        [SerializeField] private Vector2 _defaultSpawn;
        [SerializeField, TextArea] private string _challengeEvidence, _normalization;
        [SerializeField] private string[] _requiredAbilities = Array.Empty<string>();
        [SerializeField] private string[] _checkpointIds = Array.Empty<string>();
        [SerializeField] private string[] _requiredRoomIds = Array.Empty<string>();
        [SerializeField] private string _grade;
        [SerializeField, TextArea] private string _validationStatus = "待验";
        public string RoomId => _roomId;
        public string ContentScenePath => _contentScenePath;
        public string ContentSceneGuid => _contentSceneGuid;
        public bool HasContentScene => !string.IsNullOrEmpty(_contentSceneGuid);
        public bool WholeBodyVerticalCrossing => _wholeBodyVerticalCrossing;
        public bool HasDefaultSpawn => _hasDefaultSpawn;
        public Vector2 DefaultSpawn => _defaultSpawn;
        /// <summary>声明隔离试玩的默认点或端口到达基线；不冒用内容检查点身份。</summary>
        public string TrialEntryCheckpointId(string port = null)
        {
            if (string.IsNullOrEmpty(port))
            {
                if (!HasDefaultSpawn) throw new InvalidOperationException("尚未声明默认出生点。");
                return RoomId + ".default";
            }
            if (!Port(port).entrance) throw new InvalidOperationException("试玩到达端口不是入口。");
            return RoomId + ".arrival." + port;
        }
        public Rect ConnectionBoundary => _connectionBoundary;
        public WindwardRoomPort[] Ports => _ports;
        public bool UsesScreenPerimeter => _portLayout == WindwardRoomPortLayout.ScreenPerimeter;
        // Runtime data: a Player build must resolve the same ports without editor-only metadata.
        public Vector2Int PortGridSize => _portGridSize;
        public int UnitCount(WindwardRoomSide side) => UsesScreenPerimeter ?
            (side is WindwardRoomSide.Top or WindwardRoomSide.Bottom ? _portGridSize.x : _portGridSize.y) : 1;
        public int SlotsPerUnit(WindwardRoomSide side) => UsesScreenPerimeter ? WindwardRoomPuzzleStandard.SlotsPerUnit(side,_puzzleGeometryVersion) : 3;
        public int SlotCount(WindwardRoomSide side) => checked(SlotsPerUnit(side) * UnitCount(side));
        public int ExpectedPortCount => UsesScreenPerimeter ? checked(2 * (SlotsPerUnit(WindwardRoomSide.Top)*_portGridSize.x + SlotsPerUnit(WindwardRoomSide.Left)*_portGridSize.y)) : 12;
        public WindwardRoomEdgeSpan[] EdgeSpans => _edgeSpans ?? Array.Empty<WindwardRoomEdgeSpan>();
        public WindwardRoomOpening[] Openings => _openings ?? Array.Empty<WindwardRoomOpening>();
        public WindwardRoomOpening OpeningForSlot(WindwardRoomPort slot) => Openings.SingleOrDefault(o => o.Contains(slot));
        public System.Collections.Generic.IEnumerable<WindwardRoomPort> ActiveEndpoints =>
            _ports.Where(p => p.enabled).Concat(Openings.Select(o => o.Endpoint()));
        public string Grade => string.IsNullOrEmpty(_grade) ? "未评级" : _grade;
        public string ChallengeEvidence => _challengeEvidence;
        [SerializeField] private WindwardAbilityProfile _abilityProfile;
        public WindwardAbilityProfile AbilityProfile => _abilityProfile;
        [Tooltip("解锁房间的after；普通房间留空。")]
        public WindwardAbilityProfile unlockAfterProfile;
        public WindwardAbilityProfile grantProfile;
        public string grantEventId;
        public string[] afterAbilityPorts = Array.Empty<string>();
        public string[] RequiredAbilities => _requiredAbilities;
        public string[] CheckpointIds => _checkpointIds;
        public string[] RequiredRoomIds => _requiredRoomIds;
        public string LegacyLevelId => _legacyLevelId;
        public string ValidationStatus => _validationStatus;
        public bool AllowsMiddle(string key) => Openings.Any(o => o.id == key && o.allowMiddleOnly);

        public WindwardRoomPort MiddlePort(string key)
        {
            var o = Openings.Single(x => x.id == key);
            if (!o.allowMiddleOnly || o.dedicated || HasDedicatedOpenings ||
                o.side is not (WindwardRoomSide.Left or WindwardRoomSide.Right) ||
                o.slotCount != 2 || o.firstSlot % 3 != 0 ||
                WindwardRoomPuzzleStandard.VersionFor(this, o.Endpoint()) < 6)
                throw new InvalidOperationException(name + "：仅允许已声明的普通上、中双槽侧口切换为中槽。");
            var p = o.Endpoint();
            p.variantKey = key;
            p.openingId = null;
            p.slot++;
            var rect = WindwardRoomPuzzleStandard.Aperture(this, p);
            if (o.entrance && (o.spawn.y - AuthoringFootprint.y * .5f < rect.yMin ||
                o.spawn.y + AuthoringFootprint.y * .5f > rect.yMax))
                throw new InvalidOperationException(name + "：到达点不在可变接口的中槽内。");
            p.triggerSize = new Vector2(o.thickness, rect.height);
            return p;
        }

        public WindwardRoomPort Port(string key)
        {
            var opening = Openings.SingleOrDefault(o => o.id == key);
            return opening != null ? opening.Endpoint() : _ports.Single(p => p.Key == key && p.enabled);
        }
        public Vector2 StartSpawn(string key)
        {
            if(!string.IsNullOrEmpty(key))return Port(key).spawn;
            if(!HasDefaultSpawn)throw new InvalidOperationException(name+"：尚未定义小关默认出生点。");
            return DefaultSpawn;
        }
        public Vector2 NominalSlotAnchor(WindwardRoomPort port)
        {
            if (WindwardRoomPuzzleStandard.VersionFor(this,port) >= 3) return WindwardRoomPuzzleStandard.Aperture(this,port).center;
            float t=(port.slot+.5f)/SlotCount(port.side);
            return port.side switch {
                WindwardRoomSide.Left => new(_connectionBoundary.xMin,Mathf.Lerp(_connectionBoundary.yMax,_connectionBoundary.yMin,t)),
                WindwardRoomSide.Right => new(_connectionBoundary.xMax,Mathf.Lerp(_connectionBoundary.yMax,_connectionBoundary.yMin,t)),
                WindwardRoomSide.Top => new(Mathf.Lerp(_connectionBoundary.xMin,_connectionBoundary.xMax,t),_connectionBoundary.yMax),
                _ => new(Mathf.Lerp(_connectionBoundary.xMin,_connectionBoundary.xMax,t),_connectionBoundary.yMin) };
        }
        public Vector2 Anchor(WindwardRoomPort port)
        {
            if (port == null) throw new ArgumentNullException(nameof(port));
            if (WindwardRoomPuzzleStandard.VersionFor(this,port) >= 3) return WindwardRoomPuzzleStandard.Aperture(this,port).center;
            if (port.IsOpening)
            {
                var opening = Openings.Single(o => o.id == port.Key);float center = (opening.min + opening.max) * .5f;
                return opening.side switch {
                    WindwardRoomSide.Left => new(_connectionBoundary.xMin, center),
                    WindwardRoomSide.Right => new(_connectionBoundary.xMax, center),
                    WindwardRoomSide.Top => new(center, _connectionBoundary.yMax),
                    _ => new(center, _connectionBoundary.yMin) };
            }
            bool horizontal = port.side is WindwardRoomSide.Top or WindwardRoomSide.Bottom;
            int unit = UsesScreenPerimeter ? port.slot / SlotsPerUnit(port.side) : -1;
            float min = horizontal ? _connectionBoundary.xMin : _connectionBoundary.yMin;
            float max = horizontal ? _connectionBoundary.xMax : _connectionBoundary.yMax;
            if (UsesScreenPerimeter)
            {
                float length = (max - min) / UnitCount(port.side);
                if (horizontal) { min += unit * length; max = min + length; }
                else { max -= unit * length; min = max - length; }
            }
            var span = EdgeSpans.FirstOrDefault(s => s != null && s.side == port.side && (!UsesScreenPerimeter || s.unit == unit));
            if (span != null) { min = span.min; max = span.max; }
            float t = ((UsesScreenPerimeter ? port.slot % SlotsPerUnit(port.side) : port.slot) + .5f) / SlotsPerUnit(port.side);
            return port.side switch {
                WindwardRoomSide.Top => new(Mathf.Lerp(min, max, t), _connectionBoundary.yMax),
                WindwardRoomSide.Bottom => new(Mathf.Lerp(min, max, t), _connectionBoundary.yMin),
                WindwardRoomSide.Left => new(_connectionBoundary.xMin, Mathf.Lerp(max, min, t)),
                _ => new(_connectionBoundary.xMax, Mathf.Lerp(max, min, t)) };
        }
        // Only call on a session-owned clone. Source assets remain in authoring space.
        [NonSerialized] private bool _placementApplied;
        internal void ApplyPlacement(WindwardRoomPlacement placement)
        {
            if (_placementApplied) throw new InvalidOperationException("Room placement already applied.");
            _placementApplied = true;
            var delta = placement.Delta;
            _connectionBoundary.position += delta; _defaultSpawn += delta;
            foreach (var p in _ports) p.spawn += delta;
            foreach (var o in Openings)
            {
                o.spawn += delta; float tangent = o.side is WindwardRoomSide.Left or WindwardRoomSide.Right ? delta.y : delta.x;
                o.min += tangent; o.max += tangent;
            }
            foreach (var span in EdgeSpans)
            {
                float tangent = span.side is WindwardRoomSide.Left or WindwardRoomSide.Right ? delta.y : delta.x;
                span.min += tangent; span.max += tangent;
            }
        }
        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(_roomId) || string.IsNullOrWhiteSpace(_contentScenePath) ||
                string.IsNullOrWhiteSpace(_sourceCameraKey) || !float.IsFinite(_connectionBoundary.x) || !float.IsFinite(_connectionBoundary.y) ||
                !float.IsFinite(_connectionBoundary.width) || !float.IsFinite(_connectionBoundary.height) || _connectionBoundary.width <= 0 || _connectionBoundary.height <= 0)
                throw new InvalidOperationException(name + "：小关身份、来源、内容或连接边界缺失。");
            if (!Enum.IsDefined(typeof(WindwardRoomPortLayout), _portLayout) || UsesScreenPerimeter && (_portGridSize.x < 1 || _portGridSize.y < 1))
                throw new InvalidOperationException(name + "：外围接口版型必须为正整数宽×高。");
            if(HasDefaultSpawn&&(!float.IsFinite(_defaultSpawn.x)||!float.IsFinite(_defaultSpawn.y)))
                throw new InvalidOperationException(name+"：小关默认出生点必须为有限坐标。");
            if (_ports == null || _ports.Any(p => p == null) || _ports.Length != ExpectedPortCount || _ports.Select(p => p.Key).Distinct().Count() != ExpectedPortCount ||
                _ports.Any(p => !Enum.IsDefined(typeof(WindwardRoomSide), p.side) || p.slot < 0 || p.slot >= SlotCount(p.side)))
                throw new InvalidOperationException(name + $"：必须声明不重复的 {ExpectedPortCount} 个外围槽，未使用槽保持禁用。");
            if (EdgeSpans.Any(s => s == null || !Enum.IsDefined(typeof(WindwardRoomSide), s.side) || UsesScreenPerimeter && (s.unit < 0 || s.unit >= UnitCount(s.side))) ||
                EdgeSpans.Select(s => (s.side, UsesScreenPerimeter ? s.unit : -1)).Distinct().Count() != EdgeSpans.Length)
                throw new InvalidOperationException(name + "：固定对接区段的边/屏幕单元必须有效且不重复。");
            foreach (var span in EdgeSpans)
            {
                bool horizontal = span.side is WindwardRoomSide.Top or WindwardRoomSide.Bottom;
                float min = horizontal ? _connectionBoundary.xMin : _connectionBoundary.yMin;
                float max = horizontal ? _connectionBoundary.xMax : _connectionBoundary.yMax;
                if (UsesScreenPerimeter)
                {
                    float length = (max - min) / UnitCount(span.side);
                    if (horizontal) { min += span.unit * length; max = min + length; }
                    else { max -= span.unit * length; min = max - length; }
                }
                if (!float.IsFinite(span.min) || !float.IsFinite(span.max) || span.max <= span.min || span.min < min - .001f || span.max > max + .001f)
                    throw new InvalidOperationException(name + "：固定对接区段必须在对应外围单元边内，且为有限正长度。");
            }
            foreach (var port in _ports.Where(p => p.enabled))
                if (!float.IsFinite(port.spawn.x) || !float.IsFinite(port.spawn.y) || port.triggerSize.x <= 0 || port.triggerSize.y <= 0)
                    throw new InvalidOperationException(name + "：接口参数非法。");
            var occupied = new System.Collections.Generic.HashSet<string>();
            foreach (var opening in Openings)
            {
                if (opening != null && opening.dedicated && (opening.geometryVersion != WindwardRoomPuzzleStandard.Version ||
                    string.IsNullOrWhiteSpace(_dedicatedConnectionGroup) || string.IsNullOrWhiteSpace(opening.pairedRoomId) ||
                    string.IsNullOrWhiteSpace(opening.pairedPort)))
                    throw new InvalidOperationException(name + "：专用口必须显式登记当前版本、配对组和对侧身份。");
                if (opening == null || string.IsNullOrWhiteSpace(opening.id) || _ports.Any(p => p.Key == opening.id &&
                    (opening.geometryVersion != WindwardRoomPuzzleStandard.RetainedOpeningVersion && !opening.dedicated || p.enabled || !opening.Contains(p))) ||
                    Openings.Count(o => o != null && o.id == opening.id) != 1 || !Enum.IsDefined(typeof(WindwardRoomSide), opening.side) ||
                    opening.firstSlot < 0 || opening.slotCount < 1 || opening.firstSlot + opening.slotCount > SlotCount(opening.side) ||
                    !opening.entrance && !opening.exit || !float.IsFinite(opening.min) || !float.IsFinite(opening.max) || opening.max <= opening.min ||
                    !float.IsFinite(opening.thickness) || opening.thickness <= 0 || !float.IsFinite(opening.spawn.x) || !float.IsFinite(opening.spawn.y))
                    throw new InvalidOperationException(name + "：连续通道口身份、槽组、方向或参数非法。");
                bool horizontal = opening.side is WindwardRoomSide.Top or WindwardRoomSide.Bottom;
                if (opening.min < (horizontal ? _connectionBoundary.xMin : _connectionBoundary.yMin) - .001f ||
                    opening.max > (horizontal ? _connectionBoundary.xMax : _connectionBoundary.yMax) + .001f)
                    throw new InvalidOperationException(name + "：连续通道口超出实际连接边界。");
                if (opening.allowMiddleOnly) MiddlePort(opening.id);
                foreach (var member in _ports.Where(opening.Contains))
                {
                    if (member.enabled || !occupied.Add(member.Key))
                        throw new InvalidOperationException(name + "：连续通道口占用的槽不能重复启用或属于另一通道口。");
                    var at=NominalSlotAnchor(member);float axis=horizontal?at.x:at.y;
                    if(!opening.dedicated && (axis<opening.min-.001f||axis>opening.max+.001f))
                        throw new InvalidOperationException(name+"：连续开口实际范围未覆盖所占槽中心，请调整对接框或实际范围。");
                }
            }
            if (_checkpointIds.Any(string.IsNullOrWhiteSpace) || _checkpointIds.Distinct().Count() != _checkpointIds.Length ||
                _requiredRoomIds.Any(string.IsNullOrWhiteSpace) || _requiredRoomIds.Distinct().Count() != _requiredRoomIds.Length)
                throw new InvalidOperationException(name + "：检查点或内容依赖身份缺失/重复。");
            if (_puzzleGeometryVersion != 0 && !WindwardRoomPuzzleStandard.IsStandardVersion(_puzzleGeometryVersion) ||
                ActiveEndpoints.Any(p => p.geometryVersion < 0 &&
                    !(p.IsOpening && p.geometryVersion == WindwardRoomPuzzleStandard.RetainedOpeningVersion) ||
                    p.geometryVersion > WindwardRoomPuzzleStandard.Version))
                throw new InvalidOperationException(name + "：未知拼图几何契约版本。");
            var standard = ActiveEndpoints.Where(p => WindwardRoomPuzzleStandard.VersionFor(this, p) != 0).ToArray();
            if (standard.Length > 0 || _puzzleGeometryVersion != 0)
            {
                var problems = WindwardRoomPuzzleStandard.GeometryProblems(this, standard);
                if (problems.Length > 0) throw new InvalidOperationException(name + "：" + string.Join("\n", problems));
            }
        }
    }
}
