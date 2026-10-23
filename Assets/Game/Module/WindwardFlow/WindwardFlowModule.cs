using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Ember.Basic;
using Ember.Core;
using Game.Module;
using Game.Player;
using Game.PlayerData;
using Game.State;
using UnityEngine;

namespace Game.WindwardFlow
{
    /// <summary>Windward 单轮进度协调；仅显式进入 WindwardLevel 时启动产品会话。</summary>
    [EmberModule(ModulePhase.Global, Enabled = true)]
    public sealed class WindwardFlowModule : EmberSingleton<WindwardFlowModule>, IEmberModule, IEmberUpdate
    {
        public const string DATA_TYPE = "windward.checkpoint.v1";
        private readonly Dictionary<PlayerEntryRequest, CheckpointProgress<WindwardProgress>> _pending = new();
        private CheckpointSaveSession<WindwardProgress> _writes;
        private readonly CheckpointProgressCodec<WindwardProgress> _codec = new(DATA_TYPE, new WindwardProgressCodec());
        private WindwardProgress _progress = new();
        private long _progressRevision;
        private bool _transitioning;
        private readonly List<long> _failedSaveRequests = new();
        public string LastSaveFailure { get; private set; }
        public WindwardRunClock Clock { get; private set; } = new();
        public WindwardLife Active { get; private set; }
        public WindwardLevel Level { get; private set; }
        public string RunId => _writes?.RunId;
        public string LastError { get; private set; }
        public bool LastSaveSucceeded { get; private set; }
        public int SuccessfulSaves { get; private set; }
        public bool IsTransitioning => _transitioning;
        public bool UserPaused { get; private set; }
        public void SetUserPaused(bool paused)
        {
            UserPaused = paused; Active?.SetUserPaused(paused);
            Clock.SetUserPaused(paused, Now);
        }

        private bool CanEditProgress => Active != null && !Active.SessionReleased && _writes != null &&
            Level != null && !_transitioning && Clock.Phase == WindwardRunPhase.Playing &&
            !Active.IsDying && !Active.IsRebirthing && !Active.IsWorldRecovery;

        /// <summary>仅主线程；返回可编辑深拷贝，不暴露已提交状态。</summary>
        public WindwardProgressSnapshot ReadProgressSnapshot()
        {
            if (!CanEditProgress) throw new InvalidOperationException("当前没有可编辑的 Windward 产品会话。");
            Clock.Advance(Now);
            var copy = _progress.Copy();
            copy.challengeSeconds = Clock.Seconds; copy.deaths = Clock.Deaths;
            return new WindwardProgressSnapshot(RunId, _progressRevision, copy);
        }

        /// <summary>仅主线程；整份产品数据原子提交，不自动落盘。成功后调用 SaveAsync；失败可重试保存。</summary>
        public bool TryCommitProgress(WindwardProgressSnapshot snapshot, out string error)
        {
            error = null;
            if (!CanEditProgress) { error = "当前产品会话不可提交。"; return false; }
            if (snapshot == null || snapshot.RunId != RunId || snapshot.Revision != _progressRevision)
            { error = "产品副本已过期或不属于当前轮次。"; return false; }
            try
            {
                // Validate before publishing; caller statistics never replace the authoritative clock.
                var next = new WindwardProgress { schemaVersion = snapshot.Progress.schemaVersion,
                    collectedPickupIds = snapshot.Progress.collectedPickupIds,
                    bag = snapshot.Progress.bag, flag = snapshot.Progress.flag }.Copy();
                var collected = new HashSet<string>(next.collectedPickupIds, StringComparer.Ordinal);
                foreach (string id in _progress.collectedPickupIds)
                    if (!collected.Contains(id)) throw new ArgumentException("产品提交不能撤销已收集成果。");
                Clock.Advance(Now);
                next.challengeSeconds = Clock.Seconds; next.deaths = Clock.Deaths;
                _progress = next; _progressRevision++;
                return true;
            }
            catch (ArgumentException invalid) { error = invalid.Message; return false; }
        }
        /// <summary>S6 owns the ending transaction; S4 routes explicitly and never invents a next level.</summary>
        public Func<UniTask<bool>> EndingHandler { get; set; }
        public async UniTask<bool> TransferExitAsync(string sourceId, string destinationId)
        {
            if (Active == null || _transitioning || Level == null ||
                !string.IsNullOrEmpty(sourceId) && sourceId != Level.LevelId) return false;
            if (destinationId == "ending")
            {
                if (EndingHandler == null) { LastError = "S6 ending transaction is not installed; summit exit was not committed."; return false; }
                return await EndingHandler();
            }
            if (Level.Next == null || !string.IsNullOrEmpty(destinationId) && Level.Next.LevelId != destinationId)
            { LastError = "Explicit exit destination does not match the level table."; return false; }
            return await EnterAsync(Level.Next);
        }
        private double Now => Time.realtimeSinceStartupAsDouble;

        void IEmberModule.OnInit() { Clock = new WindwardRunClock(); }
        void IEmberModule.ResetModuleData() { UserPaused = false; Active = null; Level = null; _writes = null; _pending.Clear(); _failedSaveRequests.Clear(); LastSaveFailure = null; Clock = new(); }
        void IEmberModule.OnDestroy() { Active = null; _pending.Clear(); }
        void IEmberUpdate.Update()
        {
            if (Active == null) return;
            Active.PausePresentation(PlayerModule.Instance.State == PlayerSessionState.Paused);
            Active.AdvancePresentation(UnityEngine.Time.deltaTime);
            // T04 的短恢复事务暂停不等于用户菜单暂停；死亡时间仍归原区域。
            Clock.SetUserPaused(UserPaused, Now);
        }

        public CheckpointProgress<WindwardProgress> Pending(PlayerEntryRequest entry)
            => _pending.TryGetValue(entry, out var value) ? value : null;
        public void Bind(WindwardLife actor)
        {
            Active = actor; _progressRevision++; actor.Bind(this); actor.SetUserPaused(UserPaused);
            if (actor.GetComponent<Game.WindwardStickers.WindwardFlagEditor>() == null)
                actor.gameObject.AddComponent<Game.WindwardStickers.WindwardFlagEditor>();
        }
        public void Release(WindwardLife actor) { if (Active == actor) { actor.GetComponent<Game.WindwardStickers.WindwardFlagEditor>()?.Close(); Active = null; _progressRevision++; } }
        public async UniTask<bool> StartNewAsync(WindwardLevel first)
        {
            if (_writes != null) throw new InvalidOperationException("当前轮次已存在；S6 重开入口负责覆盖确认。");
            if (first == null) throw new ArgumentNullException(nameof(first));
            var existing = await PlayerDataModule.Instance.ReadAsync(0, _codec).Completion;
            if (existing.Status != ReadStatus.NotFound)
                throw new InvalidOperationException("当前槽存在或无法确认空槽；请继续游戏或使用 S6 的独立重开事务。状态：" + existing.Status);
            _progress = new(); Clock = new();
            _writes = new CheckpointSaveSession<WindwardProgress>(PlayerDataModule.Instance, _codec, Guid.NewGuid().ToString("N"));
            return await EnterAsync(first);
        }
        public async UniTask<bool> EnterAsync(WindwardLevel target, CheckpointProgress<WindwardProgress> saved = null)
        {
            if (_transitioning || target == null || _writes == null) return false;
            if (saved != null && (saved.RunId != RunId || saved.LevelId != target.LevelId))
                throw new InvalidOperationException("续玩目标与保存记录不一致。");
            if (saved != null) saved.Project.Validate();
            var previousPhase = Clock.Phase;
            _transitioning = true; Clock.SetPhase(WindwardRunPhase.Loading, Now);
            try
            {
                using var entry = target.CreateEntry(saved?.Checkpoint.Player);
                _pending.Add(entry, saved);
                try
                {
                    var fsm = GameLauncher.Instance.Fsm;
                    var result = await ((GameGameplayState)fsm.GetState<GameplayState>()).EnterLevel(fsm, entry).Completion;
                    if (result.Status != EmberTransitionStatus.Completed) throw new InvalidOperationException(result.Status + ": " + result.Error);
                }
                finally { _pending.Remove(entry); }
                Level = target;
                if (saved != null)
                {
                    _progress = saved.Project.Copy();
                    Clock.Restore(_progress.challengeSeconds, _progress.deaths, Now);
                }
                if (Active == null) throw new InvalidOperationException("目标场景未接入 Windward 参与者。");
                Active.RefreshRegion();
                Clock.SetPhase(WindwardRunPhase.Playing, Now);
                await SaveAsync();
                return true;
            }
            catch (Exception error)
            {
                LastError = error.ToString();
                Clock.SetPhase(Active != null ? previousPhase : WindwardRunPhase.Faulted, Now);
                return false;
            }
            finally { _transitioning = false; }
        }
        public async UniTask<bool> SaveAsync()
        {
            if (_writes == null || Active == null || Level == null) return false;
            Clock.Advance(Now);
            _progress.challengeSeconds = Clock.Seconds; _progress.deaths = Clock.Deaths;
            LastSaveSucceeded = false;
            try
            {
                var result = await _writes.Save(RunId, 0, Level.LevelId, Active.Recovery.Checkpoint,
                    _progress, new SaveSummary("风径检查点续玩")).Completion;
                LastSaveSucceeded = result.Succeeded;
                if (result.Succeeded)
                {
                    SuccessfulSaves++; LastError = null;
                    // Only a successful replacement from this run resolves our own previous failures.
                    PlayerDataModule.Instance.AcknowledgeResults(_failedSaveRequests.ToArray());
                    _failedSaveRequests.Clear();
                }
                else
                {
                    LastError = LastSaveFailure = result.Status + ": " + result.Error;
                    _failedSaveRequests.Add(result.Context.RequestId);
                }
                return result.Succeeded;
            }
            catch (Exception error) { LastError = error.ToString(); return false; }
        }
        public async UniTask<CheckpointProgress<WindwardProgress>> ReadAsync()
        {
            var result = await PlayerDataModule.Instance.ReadAsync(0, _codec).Completion;
            if (!result.Succeeded) throw new InvalidOperationException("读取组合记录失败：" + result.Status);
            result.Progress.Project.Validate();
            return result.Progress;
        }
        public async UniTask<bool> ContinueAsync(WindwardLevel target)
        {
            if (Active != null || _transitioning) return false;
            if (target == null) throw new ArgumentNullException(nameof(target));
            var saved = await ReadAsync();
            if (saved.LevelId != target.LevelId) throw new InvalidOperationException("指定关卡不匹配存档，禁止回退新游戏。");
            _writes = new CheckpointSaveSession<WindwardProgress>(PlayerDataModule.Instance, _codec, saved.RunId);
            return await EnterAsync(target, saved);
        }
        public async UniTask<bool> SaveAndReturnAsync()
        {
            if (Active == null || _transitioning) return false;
            _transitioning = true;
            var previous = Clock.Phase; Clock.SetPhase(WindwardRunPhase.Exiting, Now);
            try
            {
                using var pause = PlayerModule.Instance.Pause();
                if (!await SaveAsync()) { Clock.SetPhase(previous, Now); return false; }
                var result = await PlayerModule.Instance.ExitToMenuAsync(GameLauncher.Instance.Fsm, null);
                if (result.Status != PlayerExitStatus.Completed) throw new InvalidOperationException("离场失败：" + result.Status);
                Clock.SetPhase(WindwardRunPhase.Menu, Now); return true;
            }
            catch (Exception error) { LastError = error.ToString(); Clock.SetPhase(previous, Now); return false; }
            finally { _transitioning = false; }
        }
    }
}
