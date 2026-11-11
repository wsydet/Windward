using System;
using Game.Player;

namespace Game.WindwardFlow
{
    public sealed partial class WindwardFlowModule
    {
        private WindwardAbilityRun _roomAbilityRun;
        public WindwardAbilityRun ReadRoomAbilityProgress() => _roomAbilityRun?.RunId == RunId ? _roomAbilityRun?.Copy() : null;
        internal WindwardAbilityRun PrepareRoomAbilities(WindwardRoomPlan plan, PlayerEntryRequest entry)
        {
            if(plan.AuthoringReview&&!entry.IsIsolatedAuthoring)
                throw new InvalidOperationException("效果查看入口仅用于隔离制作会话，不能作为正式路线或存档入口。");
            if (plan.Routes == null) return null;
            var saved = Pending(entry);
            WindwardAbilityRun candidate = _roomAbilityRun;
            if (saved != null)
            {
                if (saved.Project.AbilityMigrationPending)
                    throw new InvalidOperationException("此旧档的能力进度待迁移；原文件保留，禁止按房间自动解锁。");
                candidate = saved.Project.roomAbilities.Restore(RunId);
            }
            else if (candidate == null || candidate.RunId != RunId)
            {
                var start = plan.Routes[plan.StartRoom];
                // Formal initial ownership is frozen from the explicit route loadout, never inferred from a room whitelist.
                var owned = entry.IsIsolatedAuthoring ? plan.Abilities.AllowedIds : plan.InitialAbilities?.AllowedIds ?? Array.Empty<string>();
                candidate = new WindwardAbilityRun(RunId, owned,
                    entry.IsIsolatedAuthoring && plan.AfterUnlockDiagnostic && start.IsUnlock ? new[] { start.GrantId } : Array.Empty<string>());
            }
            candidate.BindRoute(plan.Graph, plan.Routes);
            if (!plan.Routes[plan.StartRoom].CanUsePort(plan.StartPort, candidate))
                throw new InvalidOperationException("当前轮次尚未取得起点阶段资格；不能从关卡白名单推导永久解锁。");
            return _roomAbilityRun = candidate;
        }
        private void SyncRoomAbilityProgress()
        {
            if (_roomAbilityRun?.RunId != RunId) return;
            _progress.roomAbilities = _roomAbilityRun.CaptureProgress(); _progress.schemaVersion = 3;
        }
        internal bool TryCommitRoomUnlock(WindwardRoomChapterParticipant owner, string eventId, out bool changed, out string error)
        {
            changed = false; error = null;
            if (!CanEditProgress || owner == null || !owner.OwnsAbilitySession(Active, _roomAbilityRun) ||
                _roomAbilityRun == null || _roomAbilityRun.RunId != RunId)
            { error = "解锁回调不属于当前可提交的产品会话。"; return false; }
            var route = owner.ActiveAbilityRoute;
            if (route == null || !route.IsUnlock || route.GrantId != eventId)
            { error = "解锁事件与当前冻结小关不匹配。"; return false; }
            try
            {
                var candidate = _roomAbilityRun.Copy(); changed = candidate.Grant(route);
                var projected = candidate.CaptureProgress();
                if (changed)
                {
                    _roomAbilityRun.Grant(route); // Publish to the same instance held by the live chapter.
                    _progress.roomAbilities = projected; _progress.schemaVersion = 3; _progressRevision++;
                }
                return true;
            }
            catch (Exception invalid) when (invalid is InvalidOperationException or ArgumentException) { error = invalid.Message; return false; }
        }
    }
}
