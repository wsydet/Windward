using System;
using System.Collections.Generic;
using System.Text;
using Game.PlayerData;
using UnityEngine;

namespace Game.WindwardFlow
{
    public enum WindwardRunPhase { Menu, Loading, Playing, Dying, Paused, Exiting, Finished, Faulted }
    public enum WindwardRegionKind { Unknown, Challenge, Safe }

    /// <summary>已提交产品数据。组合记录外层拥有 RunId、LevelId 与检查点；不保存临时动作。</summary>
    [Serializable]
    public sealed class WindwardProgress
    {
        public int schemaVersion = 2;
        public double challengeSeconds;
        public int deaths;
        public string[] collectedPickupIds = Array.Empty<string>();
        public WindwardBagItem[] bag = Array.Empty<WindwardBagItem>();
        public WindwardFlagPlacement[] flag = Array.Empty<WindwardFlagPlacement>();
        public WindwardCompletionRecord lastCompleted;
        public WindwardCompletionRecord endingPrevious;
        public string completedRunId;
        public WindwardAbilityProgress roomAbilities;
        public string checkpointRoomId;
        public Vector2 checkpointSourcePosition;
        public bool AbilityMigrationPending => schemaVersion < 3 || roomAbilities == null;

        public WindwardProgress Copy()
        {
            Validate();
            var copy = new WindwardProgress
            {
                schemaVersion = schemaVersion, checkpointRoomId = checkpointRoomId, checkpointSourcePosition = checkpointSourcePosition, challengeSeconds = challengeSeconds, deaths = deaths,
                collectedPickupIds = (string[])collectedPickupIds.Clone(),
                bag = new WindwardBagItem[bag.Length], flag = new WindwardFlagPlacement[flag.Length],
                lastCompleted = lastCompleted?.Copy(), endingPrevious = endingPrevious?.Copy(), completedRunId = completedRunId,
                roomAbilities = roomAbilities?.Copy()
            };
            for (int i = 0; i < bag.Length; i++)
                copy.bag[i] = new WindwardBagItem { instanceId = bag[i].instanceId, typeId = bag[i].typeId };
            for (int i = 0; i < flag.Length; i++)
                copy.flag[i] = new WindwardFlagPlacement { instanceId = flag[i].instanceId, typeId = flag[i].typeId,
                    layer = flag[i].layer, x = flag[i].x, y = flag[i].y };
            return copy;
        }

        public void Validate()
        {
            if (schemaVersion is not (2 or 3 or 4) || !double.IsFinite(challengeSeconds) || challengeSeconds < 0 || deaths < 0 ||
                collectedPickupIds == null || bag == null || flag == null)
                throw new ArgumentException("Windward 进度格式或统计无效。");
            if (schemaVersion == 3 && roomAbilities == null || schemaVersion == 2 && roomAbilities != null)
                throw new ArgumentException("能力进度与schema声明不一致；不能隐式迁移旧档。");
            if (schemaVersion == 4 && (string.IsNullOrWhiteSpace(checkpointRoomId) || !float.IsFinite(checkpointSourcePosition.x) || !float.IsFinite(checkpointSourcePosition.y)))
                throw new ArgumentException("布局存档缺少检查点源空间身份。");
            roomAbilities?.Validate();
            lastCompleted?.Copy(); endingPrevious?.Copy();
            if (!string.IsNullOrEmpty(completedRunId))
            {
                if (lastCompleted == null || lastCompleted.runId != completedRunId || endingPrevious?.runId == completedRunId ||
                    lastCompleted.challengeSeconds != challengeSeconds || lastCompleted.deaths != deaths)
                    throw new ArgumentException("完成标记与冻结记录不一致。");
            }
            else if (endingPrevious != null) throw new ArgumentException("未完成轮次不能携带结尾对比记录。");
            var pickups = new HashSet<string>(StringComparer.Ordinal);
            foreach (var id in collectedPickupIds)
                if (string.IsNullOrWhiteSpace(id) || !pickups.Add(id)) throw new ArgumentException("拾取ID无效或重复。");
            var instances = new HashSet<string>(StringComparer.Ordinal);
            foreach (var item in bag)
                if (item == null || string.IsNullOrWhiteSpace(item.instanceId) || !instances.Add(item.instanceId) ||
                    item.typeId < 1 || item.typeId > 13 || item.typeId == 2 || item.typeId == 3)
                    throw new ArgumentException("背包实例无效。");
            var layers = new HashSet<int>();
            foreach (var item in flag)
                if (item == null || string.IsNullOrWhiteSpace(item.instanceId) || !instances.Add(item.instanceId) ||
                    item.typeId < 1 || item.typeId > 13 || item.typeId == 2 || item.typeId == 3 || !layers.Add(item.layer) ||
                    !float.IsFinite(item.x) || !float.IsFinite(item.y)) throw new ArgumentException("旗面实例无效。");
        }
    }

    [Serializable] public sealed class WindwardBagItem { public string instanceId; public int typeId; }

    /// <summary>主线程编辑副本。修改 Progress 后提交；统计字段只读语义，提交时由 Clock 重取。</summary>
    public sealed class WindwardProgressSnapshot
    {
        public string RunId { get; }
        public long Revision { get; }
        public WindwardProgress Progress { get; }
        internal WindwardProgressSnapshot(string runId, long revision, WindwardProgress progress)
        { RunId = runId; Revision = revision; Progress = progress; }
    }
    [Serializable] public sealed class WindwardFlagPlacement
    { public string instanceId; public int typeId, layer; public float x, y; }

    public sealed class WindwardProgressCodec : IProgressCodec<WindwardProgress>
    {
        [Serializable] private sealed class Envelope
        {
            public int version;
            public WindwardProgress progress;
            public bool hasLastCompleted, hasEndingPrevious, hasRoomAbilities;
        }
        public string DataTypeId => "windward.run.v1";
        public EncodedProgress Encode(WindwardProgress value)
        {
            if (value == null) throw new ArgumentNullException(nameof(value));
            value.Validate();
            return new EncodedProgress(Encoding.UTF8.GetBytes(JsonUtility.ToJson(new Envelope { version = value.schemaVersion, progress = value,
                hasLastCompleted = value.lastCompleted != null, hasEndingPrevious = value.endingPrevious != null,
                hasRoomAbilities = value.roomAbilities != null })), value.schemaVersion);
        }
        public DecodeResult<WindwardProgress> Decode(ReadOnlyMemory<byte> bytes, int version)
        {
            if (version != 1 && version != 2 && version != 3 && version != 4) return new DecodeResult<WindwardProgress>(DecodeStatus.DataVersionUnsupported);
            try
            {
                var envelope = JsonUtility.FromJson<Envelope>(new UTF8Encoding(false, true).GetString(bytes.Span));
                if (envelope == null || envelope.version != version || envelope.progress == null || envelope.progress.schemaVersion != version)
                    throw new ArgumentException("进度版本或内容缺失。");
                var value = envelope.progress;
                if (version < 3)
                {
                    if (envelope.hasRoomAbilities) throw new ArgumentException("旧schema不能声明能力进度。");
                    value.roomAbilities = null; // JsonUtility may create empty inline objects for missing fields.
                }
                else if (!envelope.hasRoomAbilities)
                {
                    if (version == 3) throw new ArgumentException("schema3缺少明确能力进度。");
                    value.roomAbilities = null; // Spatial schema4 preserves legacy diagnostic qualification explicitly.
                }
                if (version == 1)
                {
                    value.schemaVersion = 2; value.lastCompleted = value.endingPrevious = null; value.completedRunId = null;
                }
                else
                {
                    // JsonUtility serializes null inline classes as empty objects. Presence is explicit.
                    if (!envelope.hasLastCompleted) value.lastCompleted = null;
                    if (!envelope.hasEndingPrevious) value.endingPrevious = null;
                    if (string.IsNullOrEmpty(value.completedRunId)) value.completedRunId = null;
                }
                value.Validate();
                return new DecodeResult<WindwardProgress>(DecodeStatus.Decoded, value);
            }
            catch (Exception error) { return new DecodeResult<WindwardProgress>(DecodeStatus.DecodeFailed, error: error.Message); }
        }
    }

    /// <summary>使用显式时间边界；世界模拟、区域停表和菜单暂停互不代替。</summary>
    public sealed class WindwardRunClock
    {
        private double _last;
        private bool _started;
        private bool _userPaused;
        private WindwardRegionKind _deathRegion;
        public WindwardRunPhase Phase { get; private set; } = WindwardRunPhase.Menu;
        public WindwardRegionKind Region { get; private set; }
        public double Seconds { get; private set; }
        public int Deaths { get; private set; }
        public bool Counting => !_userPaused && ((Phase == WindwardRunPhase.Playing && Region == WindwardRegionKind.Challenge) ||
            (Phase == WindwardRunPhase.Dying && _deathRegion == WindwardRegionKind.Challenge));

        public void Advance(double now)
        {
            if (!double.IsFinite(now) || _started && now < _last) throw new ArgumentException("计时时钟必须单调。");
            if (_started && Counting) Seconds += now - _last;
            _last = now; _started = true;
        }
        public void SetPhase(WindwardRunPhase phase, double now) { Advance(now); Phase = phase; }
        public void SetRegion(WindwardRegionKind region, double now) { Advance(now); Region = region; }
        public void SetUserPaused(bool paused, double now) { Advance(now); _userPaused = paused; }
        public bool BeginDeath(double now)
        {
            Advance(now);
            if (Phase != WindwardRunPhase.Playing) return false;
            _deathRegion = Region; Deaths++; Phase = WindwardRunPhase.Dying; return true;
        }
        public void PlaceAfterDeath(WindwardRegionKind region, double now)
        { Advance(now); _deathRegion = region; Region = region; }
        public void Restore(double seconds, int deaths, double now)
        {
            if (!double.IsFinite(seconds) || seconds < 0 || deaths < 0) throw new ArgumentException("统计无效。");
            Seconds = seconds; Deaths = deaths; _last = now; _started = true;
        }
    }
}
