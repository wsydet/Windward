using System;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Ember.Core.Fsm;
using Ember.Audio;
using Ember.UI;
using Unity.Cinemachine;
using Game.Entity;
using Game.Player;
using Game.WindwardPlayer;
using UnityEngine;

namespace Game.WindwardFlow
{
    [RequireComponent(typeof(PlayerController), typeof(PlayerCheckpointRecovery), typeof(PlayerRegionTracker2D))]
    public sealed class WindwardLife : MonoBehaviour, IPlayerDeathHandler
    {
        [SerializeField] private WindwardCarrierPresentation[] _carriers = Array.Empty<WindwardCarrierPresentation>();
        [SerializeField] private float _beforePlacement = 1.3333334f;
        private PlayerController _player;
        private PlayerCheckpointRecord _entry;
        private bool _dying;
        private bool _rebirthAborted;
        private CancellationTokenSource _sessionLifetime;
        public bool SessionReleased { get; private set; }
        private EmberAudioPlayback _deathAudio, _rebirthAudio;
        private EUICurtainSession _deathCurtain;
        public EUICurtainSession DeathCurtain => _deathCurtain;
        public void SetUserPaused(bool paused) => _deathCurtain?.SetPaused(paused);
        private CinemachineImpulseManager.ImpulseEvent _deathImpulse;
        private float _impulseExpires;
        public bool IsDying => _dying;
        public float DeathElapsed { get; private set; }
        public int DeathImpulses { get; private set; }
        public Vector3 LastDeathImpulse { get; private set; }
        public bool PresentationReady => Flow != null && EUIManager.IsValid;
        // Retained for historical acceptance sources; legacy curtain is no longer opened.
        public Game.UI.EUIWindwardRebirthPage Presentation => null;
        public void AdvancePresentation(float deltaTime)
        {
            if (_dying && !IsWorldRecovery && Flow?.UserPaused != true &&
                _player.FsmStatus != EmberFsmStatus.Paused) DeathElapsed += deltaTime;
            foreach (var carrier in _carriers)
                if (carrier != null) carrier.ObservePlayerDeath(_dying && !RebirthPending && !IsWorldRecovery);
        }
        private void CancelImpulse()
        {
            float now = CinemachineImpulseManager.Instance.CurrentTime;
            if (_deathImpulse != null && now < _impulseExpires) _deathImpulse.Cancel(now, true);
            _deathImpulse = null;
        }
        public bool RebirthPending { get; private set; }
        public bool IsRebirthing { get; private set; }
        public float RebirthElapsed { get; internal set; }
        public int DeathSounds { get; private set; }
        public int RebirthSounds { get; private set; }
        public void RebirthEntered() { IsRebirthing = true; RebirthElapsed = 0; _rebirthAborted = false; }
        public void PlayRebirthSound()
        { _rebirthAudio?.Dispose(); _rebirthAudio = EmberAudioManager.Instance.PlayOwnedSFX(Resources.Load<AudioClip>("Audio/WindwardPlayer/Rebirth"), 1); RebirthSounds++; }
        public void PausePresentation(bool paused)
        { _deathAudio?.SetPaused(paused); _rebirthAudio?.SetPaused(paused); }
        public void RebirthExited(bool completed)
        {
            IsRebirthing = false;
            if (completed) RebirthPending = false;
            else { _rebirthAborted = true; _rebirthAudio?.Dispose(); _rebirthAudio = null; }
        }
        public string HandlerId => "windward-death";
        public string LastError { get; private set; }
        public int CompletedRecoveries { get; private set; }
        public bool IsWorldRecovery { get; private set; }
        private bool RecoverySessionEnded => _player.FsmStatus != EmberFsmStatus.Running &&
            _player.FsmStatus != EmberFsmStatus.Paused;
        public WindwardFlowModule Flow { get; private set; }
        public PlayerCheckpointRecovery Recovery => GetComponent<PlayerCheckpointRecovery>();
        public bool CanActivateCheckpoint => Flow != null && !_dying && _player.IsRunning &&
            _player.Context.Health is { Current: > 0 } && Flow.Clock.Phase == WindwardRunPhase.Playing;

        public void Bind(WindwardFlowModule flow)
        {
            if (_sessionLifetime != null) throw new InvalidOperationException("死亡恢复会话不能重复绑定。");
            _sessionLifetime = new CancellationTokenSource(); SessionReleased = false;
            Flow = flow; _player = GetComponent<PlayerController>();
            _entry = Recovery.Checkpoint ?? throw new InvalidOperationException("入口基线未初始化。");
            GetComponent<PlayerRegionTracker2D>().Changed += RegionChanged;
            RefreshRegion();

        }
        private void OnDestroy() => ReleaseSession();
        public void ReleaseSession()
        {
            if (SessionReleased) return;
            SessionReleased = true;
            _deathCurtain?.Dispose(); _deathCurtain = null;
            _sessionLifetime?.Cancel(); _sessionLifetime?.Dispose(); _sessionLifetime = null;
            GetComponent<PlayerRegionTracker2D>().Changed -= RegionChanged;
            _deathAudio?.Dispose(); _rebirthAudio?.Dispose(); CancelImpulse();
            _deathAudio = null; _rebirthAudio = null;
            _dying = false; RebirthPending = false; IsRebirthing = false;
            Flow = null;
        }
        private void RegionChanged(EntityRegion2D previous, EntityRegion2D current)
        {
            if (Flow == null || _dying) return;
            Flow.Clock.SetRegion(Classify(current), Time.realtimeSinceStartupAsDouble);
        }
        private WindwardRegionKind Classify(EntityRegion2D region)
        {
            var kind = region == null ? WindwardRegionKind.Unknown : region.GetComponent<WindwardRegion>()?.Kind ?? WindwardRegionKind.Unknown;
            if (kind == WindwardRegionKind.Unknown) LastError = "玩家未归属有效产品区域。";
            return kind;
        }
        public void RefreshRegion()
        {
            var tracker = GetComponent<PlayerRegionTracker2D>(); tracker.Reevaluate();
            var region = Classify(tracker.Current);
            if (_dying) Flow.Clock.PlaceAfterDeath(region, Time.realtimeSinceStartupAsDouble);
            else Flow.Clock.SetRegion(region, Time.realtimeSinceStartupAsDouble);
        }
        public void ActivateCheckpoint(WindwardCheckpoint checkpoint)
        {
            if (!CanActivateCheckpoint || Recovery.Checkpoint.CheckpointId == checkpoint.CheckpointId) return;
            Recovery.SetBaseline(checkpoint.Build(_entry));
            Flow.SaveAsync().Forget();
        }
        public void OnDeath(PlayerModule module, PlayerController player)
        {
            if (_dying || Flow == null || player != _player) return;
            if (!Flow.Clock.BeginDeath(Time.realtimeSinceStartupAsDouble)) return;
            _dying = true; LastError = null;
            DeathElapsed = 0;
            CancelImpulse(); LastDeathImpulse = new Vector3(.5f, .5f, 0);
            var impulse = new CinemachineImpulseDefinition { ImpulseChannel = 1,
                ImpulseType = CinemachineImpulseDefinition.ImpulseTypes.Uniform,
                ImpulseShape = CinemachineImpulseDefinition.ImpulseShapes.Explosion, ImpulseDuration = .1f };
            _deathImpulse = impulse.CreateAndReturnEvent(transform.position, LastDeathImpulse);
            _impulseExpires = CinemachineImpulseManager.Instance.CurrentTime + .1f; DeathImpulses++;
            _deathAudio?.Dispose();
            _deathAudio = EmberAudioManager.Instance.PlayOwnedSFX(Resources.Load<AudioClip>("Audio/WindwardPlayer/Death"), 1); DeathSounds++;
            foreach (var carrier in _carriers) if (carrier != null) carrier.ObservePlayerDeath(true);
            Recover(module, _sessionLifetime.Token).Forget();
        }
        private async UniTaskVoid Recover(PlayerModule module, CancellationToken cancellation)
        {
            EUICurtainSession curtain = null;
            var flow = Flow; // 退出会话可能清空 Flow；捕获本次拥有者。
            try
            {
                // DeathElapsed 仍由 WindwardFlowModule.Update -> AdvancePresentation 推进。
                await UniTask.WaitUntil(() => DeathElapsed >= 0.53333336f,
                    cancellationToken: cancellation);
                curtain = EUIManager.Instance.BeginCurtain(Game.UI.GamePages.EUILoadingPage,
                    options: new EUICurtainOptions {
                        EnterDuration = 0.75f, ExitDuration = 0.6666667f,
                        UseScaledTime = false, InitiallyPaused = flow.UserPaused,
                        SkipFakeProgress = true, SkipCustomTransition = true
                    }, cancellationToken: cancellation);
                _deathCurtain = curtain;
                await curtain.Covered;
                await UniTask.WaitUntil(() => DeathElapsed >= _beforePlacement,
                    cancellationToken: cancellation);
                cancellation.ThrowIfCancellationRequested();
        
                IsWorldRecovery = true;
                RebirthPending = _player.ObservationGraph.Nodes.Any(n => n.Id == "windward-rebirth");
                try
                {
                    bool restored = await Recovery.RecoverAsync(module, GameLauncher.Instance.Fsm,
                        WorldResetReason2D.Death, cancellation);
                    if (!restored) throw new InvalidOperationException(Recovery.LastError);
                }
                finally { IsWorldRecovery = false; }
                cancellation.ThrowIfCancellationRequested();
                RefreshRegion();
        
                // Recovery 已等到内层 Completion，并释放成功事务的 Pause。
                // 只等复生时钟的展开门槛；不能等待整个 Recover 或 WhenInteractive。
                if (RebirthPending)
                {
                    await UniTask.WaitUntil(() => RebirthElapsed >= 0.2f || !RebirthPending ||
                        _rebirthAborted || RecoverySessionEnded, cancellationToken: cancellation);
                    if (_rebirthAborted || RecoverySessionEnded)
                        throw new InvalidOperationException("复生阶段被中断或玩家已停止。");
                }
                var reveal = curtain.RevealAsync(cancellation);
                if (RebirthPending)
                {
                    await UniTask.WaitUntil(() => !RebirthPending || _rebirthAborted || RecoverySessionEnded,
                        cancellationToken: cancellation);
                    if (_rebirthAborted || RecoverySessionEnded)
                        throw new InvalidOperationException("复生阶段被中断或玩家已停止。");
                }
                await reveal;
                await UniTask.WaitUntil(() => !flow.ReturnPending, cancellationToken: cancellation);
                _dying = false; CompletedRecoveries++;
                flow.Clock.SetPhase(WindwardRunPhase.Playing, Time.realtimeSinceStartupAsDouble);
                await flow.SaveAsync();
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested) { }
            catch (Exception error)
            {
                // 生命周期取消由 ReleaseSession/宿主退出负责；没有承诺回滚已复位世界。
                if (!SessionReleased)
                {
                    LastError = error.ToString();
                    flow.Clock.SetPhase(WindwardRunPhase.Faulted, Time.realtimeSinceStartupAsDouble);
                    // 采用明确的终止策略：不在半恢复状态恢复输入，不伪装成功复生。
                    // RecoverAsync 返回 false 会保留 Pause；禁用组件调用它现有 OnDisable，
                    // 该路径 StopSession 并释放 _pause。没有调用私有 ReleasePause。
                    var recovery = Recovery;
                    recovery.enabled = false;
                    module.StopSession();
                    // 项目错误提示/回主菜单应接在此 Faulted 路径；不可保存失败快照。
                }
            }
            finally
            {
                curtain?.Dispose();
                if (ReferenceEquals(_deathCurtain, curtain)) _deathCurtain = null;
            }
        }
    }
}
