using System;
using System.Collections.Generic;
using System.Linq;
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
    public sealed partial class WindwardFlowModule : EmberSingleton<WindwardFlowModule>, IEmberModule, IEmberUpdate
    {
        public const string DATA_TYPE = "windward.checkpoint.v1";
        private readonly Dictionary<PlayerEntryRequest, CheckpointProgress<WindwardProgress>> _pending = new();
        private CheckpointSaveSession<WindwardProgress> _writes;
        private readonly CheckpointProgressCodec<WindwardProgress> _codec = new(DATA_TYPE, new WindwardProgressCodec());
        private WindwardProgress _progress = new();
        private long _progressRevision;
        private bool _transitioning;
        // Isolated storage belongs to this GameLifetime, including checkpoint re-entry.
        private bool _isolatedAuthoringSession;
        private PlayerPauseRequest _entryPause;
        public bool EntryLoadingHeld => _entryPause != null;
        private void ReleaseEntryPause()
        {
            var pause = _entryPause; _entryPause = null;
            pause?.Dispose();
        }
        private EmberLifetime _frameworkLifetime;
        private IDisposable _frameworkAbort;
        private bool OwnsSession(EmberLifetime lifetime) => lifetime != null && ReferenceEquals(lifetime, _frameworkLifetime) && lifetime.IsReady;
        public bool FrameworkReady => _frameworkLifetime != null && _frameworkLifetime.IsReady;
        private void AbortFrameworkSession()
        {
            _transitioning = true;
            ReleaseEntryPause();
            if (Active != null)
            {
                var editor = Active.GetComponent<Game.WindwardStickers.WindwardFlagEditor>();
                if (editor != null) editor.enabled = false;
                Active.ReleaseSession();
            }
            DisposeEnding(); DisposeRunCommands();
            Active = null; _pending.Clear(); _roomAbilityRun = null;
        }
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

        private bool CanEditProgress => FrameworkReady && Active != null && !Active.SessionReleased && _writes != null &&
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
                var next = new WindwardProgress { schemaVersion = _progress.schemaVersion,
                    roomAbilities = _progress.roomAbilities, checkpointRoomId = _progress.checkpointRoomId, checkpointSourcePosition = _progress.checkpointSourcePosition,
                    collectedPickupIds = snapshot.Progress.collectedPickupIds,
                    bag = snapshot.Progress.bag, flag = snapshot.Progress.flag,
                    lastCompleted = _progress.lastCompleted, endingPrevious = _progress.endingPrevious,
                    completedRunId = _progress.completedRunId }.Copy();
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
            var lifetime = _frameworkLifetime;
            if (!OwnsSession(lifetime)) return false;
            if (Active == null || _transitioning || Level == null ||
                !string.IsNullOrEmpty(sourceId) && sourceId != Level.LevelId) return false;
            if (destinationId == "ending")
            {
                
                return await (EndingHandler != null ? EndingHandler() : CompleteRunAsync());
            }
            if (Level.Next == null || !string.IsNullOrEmpty(destinationId) && Level.Next.LevelId != destinationId)
            { LastError = "Explicit exit destination does not match the level table."; return false; }
            return await EnterAsync(Level.Next);
        }
        private double Now => Time.realtimeSinceStartupAsDouble;

        void IEmberModule.OnInit()
        {
            WindwardFramePacing.Apply();
            Clock = new WindwardRunClock();
            _frameworkLifetime = GameLauncher.CurrentLifetime;
            _frameworkAbort = _frameworkLifetime.RegisterAbort(AbortFrameworkSession);
            _quitApproved = false;
            _applicationQuitScheduled = false;
            Application.wantsToQuit -= OnApplicationWantsToQuit;
            Application.wantsToQuit += OnApplicationWantsToQuit;
        }
        void IEmberModule.ResetModuleData() { ReleaseEntryPause(); DisposeEnding(); DisposeRunCommands(); UserPaused = false; Active = null; Level = null; _writes = null; _isolatedAuthoringSession = false; _roomAbilityRun = null; _pending.Clear(); _failedSaveRequests.Clear(); LastSaveFailure = null; Clock = new(); }
        void IEmberModule.OnDestroy() { Application.wantsToQuit -= OnApplicationWantsToQuit; AbortFrameworkSession(); _frameworkAbort?.Dispose(); _frameworkAbort = null; }
        void IEmberUpdate.Update()
        {
            if (!FrameworkReady) return;
            UpdateRunCommands();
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
            if (_restarting) _restartPause = PlayerModule.Instance.Pause();
            else if (_transitioning) _entryPause = PlayerModule.Instance.Pause();
            if (actor.GetComponent<Game.WindwardStickers.WindwardFlagEditor>() == null)
                actor.gameObject.AddComponent<Game.WindwardStickers.WindwardFlagEditor>();
        }
        public void Release(WindwardLife actor) { if (Active == actor) { actor.GetComponent<Game.WindwardStickers.WindwardFlagEditor>()?.Close(); Active = null; _progressRevision++; } }
        public async UniTask<bool> StartNewAsync(WindwardLevel first)
            => await StartNewCore(first, null);

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        /// <summary>工作台专用；调用方须在 Init 前安装隔离存储，入口仍经过产品事务。</summary>
        public UniTask<bool> StartAuthoringAsync(WindwardLevel level, PlayerEntryRequest frozenEntry)
        {
            if (frozenEntry == null) throw new ArgumentNullException(nameof(frozenEntry));
            frozenEntry.DeclareIsolatedAuthoring();
            _isolatedAuthoringSession = true;
            return StartNewCore(level, frozenEntry);
        }
#endif

#if UNITY_EDITOR
        internal async UniTask<bool> StartPilotRoomAsync(WindwardLevel level, string checkpoint)
        {
            if (!WindpathPilot.Active || level != WindpathPilot.Level)
                throw new InvalidOperationException("试点直达只允许使用隔离试点。");
            var room = level.RoomTrial.graph.nodes.Single(n => n.room.CheckpointIds.Contains(checkpoint)).room;
            if (!room.HasDefaultSpawn) throw new InvalidOperationException("试点房间缺少默认出生点。");
            var routes = level.RoomTrial.CaptureRoutes(level.PlayerConfig.Powers);
            var seed = new WindwardAbilityRun(Guid.NewGuid().ToString("N"), Array.Empty<string>());
            seed.Grant(routes.Values.Single(r => r.IsUnlock && r.GrantId == "windpath.p2.flag"));
            if (checkpoint is "windpath.f6" or "windpath.s1" or "windpath.s4" or "windpath.s7")
                seed.Grant(routes.Values.Single(r => r.IsUnlock && r.GrantId == "windpath.f2.wall"));
            if (checkpoint is "windpath.s1" or "windpath.s4" or "windpath.s7")
                seed.Grant(routes.Values.Single(r => r.IsUnlock && r.GrantId == "windpath.f8.glide"));
            if (checkpoint is "windpath.s4" or "windpath.s7")
                seed.Grant(routes.Values.Single(r => r.IsUnlock && r.GrantId == "windpath.s1.dash"));
            seed.BindRoute(level.RoomTrial.graph, routes);
            using var entry = level.CreatePilotEntry(room.RoomId, seed);
            return await StartNewCore(level, entry, seed);
        }
#endif
        private async UniTask<bool> StartNewCore(WindwardLevel first, PlayerEntryRequest frozenEntry, WindwardAbilityRun seed = null)
        {
            var lifetime = _frameworkLifetime;
            if (!OwnsSession(lifetime)) return false;
            if (_writes != null) throw new InvalidOperationException("当前轮次已存在；S6 重开入口负责覆盖确认。");
            if (first == null) throw new ArgumentNullException(nameof(first));
            if(first.RoomTrial?.authoringReview==true&&frozenEntry?.IsIsolatedAuthoring!=true&&!_isolatedAuthoringSession)
                throw new InvalidOperationException("效果查看入口仅用于隔离制作会话，不能创建正式存档或启动正式路线。");
            WindpathPilot.CheckRoute(first, _isolatedAuthoringSession);
            var existing = await PlayerDataModule.Instance.ReadAsync(0, _codec, lifetime.Cancellation).Completion;
            if (!OwnsSession(lifetime)) return false;
            if (existing.Status != ReadStatus.NotFound)
                throw new InvalidOperationException("当前槽存在或无法确认空槽；请继续游戏或使用 S6 的独立重开事务。状态：" + existing.Status);
            _progress = new(); _roomAbilityRun = seed; Clock = new();
            _writes = new CheckpointSaveSession<WindwardProgress>(PlayerDataModule.Instance, _codec, seed?.RunId ?? Guid.NewGuid().ToString("N"));
            return await EnterCore(first, null, frozenEntry);
        }
        public async UniTask<bool> EnterAsync(WindwardLevel target, CheckpointProgress<WindwardProgress> saved = null)
            => await EnterCore(target, saved, null);

        private async UniTask<bool> EnterCore(WindwardLevel target, CheckpointProgress<WindwardProgress> saved, PlayerEntryRequest frozenEntry)
        {
            var lifetime = _frameworkLifetime;
            if (!OwnsSession(lifetime)) return false;
            if (_transitioning || target == null || _writes == null) return false;
            if (target.RoomTrial?.authoringReview == true && !_isolatedAuthoringSession && frozenEntry?.IsIsolatedAuthoring != true)
                throw new InvalidOperationException("效果查看入口仅用于隔离制作会话，不能进入正式路线。");
            if (saved != null && (saved.RunId != RunId || saved.LevelId != target.LevelId))
                throw new InvalidOperationException("续玩目标与保存记录不一致。");
            if (saved != null) saved.Project.Validate();
            var previousPhase = Clock.Phase;
            var previousAbilities = _roomAbilityRun;
            _transitioning = true; Clock.SetPhase(WindwardRunPhase.Loading, Now);
            try
            {
                if (saved != null && target.RoomTrial != null) saved = WindwardRoomSavePlacement.Restore(saved, target.RoomTrial, target.EntrySpawnId);
                using var entry = frozenEntry ?? target.CreateEntry(saved?.Checkpoint.Player);
                if (_isolatedAuthoringSession) entry.DeclareIsolatedAuthoring();
                _pending.Add(entry, saved);
                try
                {
                    var fsm = GameLauncher.Instance.Fsm;
                    var result = await ((GameGameplayState)fsm.GetState<GameplayState>()).EnterLevel(fsm, entry, lifetime.Cancellation).Completion;
                    if (!OwnsSession(lifetime)) return false;
                    if (result.Status != EmberTransitionStatus.Completed) throw new InvalidOperationException(result.Status + ": " + result.Error);
                }
                finally { if (OwnsSession(lifetime)) _pending.Remove(entry); }
                Level = target;
                if (saved != null)
                {
                    _progress = saved.Project.Copy();
                    Clock.Restore(_progress.challengeSeconds, _progress.deaths, Now);
                }
                SyncRoomAbilityProgress();
                if (Active == null) throw new InvalidOperationException("目标场景未接入 Windward 参与者。");
                Active.RefreshRegion();
                Clock.SetPhase(_restarting ? WindwardRunPhase.Loading : WindwardRunPhase.Playing, Now);
                if (!_restarting) await SaveAsync();
                return OwnsSession(lifetime);
            }
            catch (Exception error)
            {
                if (!OwnsSession(lifetime)) return false;
                LastError = error.ToString();
                _roomAbilityRun = previousAbilities;
                Clock.SetPhase(Active != null ? previousPhase : WindwardRunPhase.Faulted, Now);
                return false;
            }
            finally
            {
                if (OwnsSession(lifetime))
                {
                    ReleaseEntryPause();
                    _transitioning = false;
                }
            }
        }
        private WindwardProgress CaptureLayoutProgress(WindwardProgress progress)
        {
            var copy = progress.Copy();
            if (Active != null)
                Active.gameObject.scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<WindwardRoomChapterParticipant>(true))
                    .SingleOrDefault()?.CaptureSavePlacement(copy, Active.Recovery.Checkpoint);
            return copy;
        }
        public async UniTask<bool> SaveAsync()
        {
            var lifetime = _frameworkLifetime;
            if (!OwnsSession(lifetime)) return false;
            if (_writes == null || Active == null || Level == null || EndingPending || ReturnPending || _restarting) return false;
            Clock.Advance(Now);
            _progress.challengeSeconds = Clock.Seconds; _progress.deaths = Clock.Deaths;
            LastSaveSucceeded = false;
            try
            {
                var result = await _writes.Save(RunId, 0, Level.LevelId, Active.Recovery.Checkpoint,
                    CaptureLayoutProgress(_progress), new SaveSummary("风径检查点续玩"), lifetime.Cancellation).Completion;
                if (!OwnsSession(lifetime)) return false;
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
            catch (Exception error) { if (OwnsSession(lifetime)) LastError = error.ToString(); return false; }
        }
        public async UniTask<CheckpointProgress<WindwardProgress>> ReadAsync()
        {
            var lifetime = _frameworkLifetime;
            if (!OwnsSession(lifetime)) throw new OperationCanceledException("Windward 会话已停止。");
            var result = await PlayerDataModule.Instance.ReadAsync(0, _codec, lifetime.Cancellation).Completion;
            if (!OwnsSession(lifetime)) throw new OperationCanceledException("Windward 会话已停止。");
            if (!result.Succeeded) throw new InvalidOperationException("读取组合记录失败：" + result.Status);
            result.Progress.Project.Validate();
            return result.Progress;
        }
        public async UniTask<bool> ContinueAsync(WindwardLevel target)
        {
            var lifetime = _frameworkLifetime;
            if (!OwnsSession(lifetime)) return false;
            if (Active != null || _transitioning) return false;
            if (target == null) throw new ArgumentNullException(nameof(target));
            WindpathPilot.CheckRoute(target, false);
            var saved = await ReadAsync();
            if (!OwnsSession(lifetime)) return false;
            if (WindpathPilot.Active) WindpathPilot.CheckSave(saved.Project);
            if (saved.LevelId != target.LevelId) throw new InvalidOperationException("指定关卡不匹配存档，禁止回退新游戏。");
            if (target.RoomTrial != null && target.RoomTrial.abilityMode != WindwardAbilityTrialMode.LegacyDiagnostic && saved.Project.AbilityMigrationPending)
                throw new InvalidOperationException("此旧档的能力进度待迁移；保留原文件，不自动采用Profile路线。");
            _writes = new CheckpointSaveSession<WindwardProgress>(PlayerDataModule.Instance, _codec, saved.RunId);
            if (!string.IsNullOrEmpty(saved.Project.completedRunId)) return RestoreEnding(saved, target);
            return await EnterAsync(target, saved);
        }
        public UniTask<bool> SaveAndReturnAsync() => RequestReturnAsync();
    }
}
