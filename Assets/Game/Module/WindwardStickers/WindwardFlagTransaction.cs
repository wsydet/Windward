using System;
using System.Linq;
using Game.WindwardFlow;
using UnityEngine;

namespace Game.WindwardStickers
{
    /// <summary>预览不改进度；确认基于同一 Run/Revision 一次提交背包消耗与旗面追加。</summary>
    public sealed class WindwardFlagTransaction : IDisposable
    {
        private readonly WindwardFlowModule _flow;
        private readonly WindwardFlagLayout _layout;
        private readonly WindwardProgressSnapshot _draft;
        public string InstanceId { get; }
        public int TypeId { get; }
        public Vector2 Position { get; private set; } = new(.5f, .5f);
        public bool Finished { get; private set; }
        public bool IsValid => !Finished && _layout.CanPlace(TypeId, Position);
        public WindwardFlagTransaction(WindwardFlowModule flow, WindwardFlagLayout layout, string instanceId)
        {
            _flow = flow; _layout = layout; _draft = flow.ReadProgressSnapshot();
            var item = _draft.Progress.bag.SingleOrDefault(i => i.instanceId == instanceId);
            if (item == null || layout.Find(item.typeId) == null) throw new ArgumentException("背包实例不存在。");
            InstanceId = item.instanceId; TypeId = item.typeId;
        }
        public void Move(Vector2 normalized) { if (!Finished) Position = normalized; }
        public bool TryCommit(out string error)
        {
            error = null;
            if (Finished) { error = "放置事务已结束。"; return false; }
            if (_flow.Clock.Region != WindwardRegionKind.Safe || _flow.UserPaused)
            { error = "当前区域或会话不允许旗面放置。"; return false; }
            if (!IsValid) { error = "贴纸必须完整位于旗面内。"; return false; }
            var progress = _draft.Progress;
            int layer = progress.flag.Length == 0 ? 5 : progress.flag.Max(p => p.layer) + 1;
            if (layer < 5) { error = "旗面层级已满。"; return false; }
            progress.bag = progress.bag.Where(i => i.instanceId != InstanceId).ToArray();
            progress.flag = progress.flag.Append(new WindwardFlagPlacement { instanceId = InstanceId, typeId = TypeId,
                layer = layer, x = Position.x, y = Position.y }).ToArray();
            Finished = true; // stale attempts terminate; they never silently overwrite a newer revision.
            return _flow.TryCommitProgress(_draft, out error);
        }
        public void Dispose() => Finished = true;
    }
}
