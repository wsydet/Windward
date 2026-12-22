using System;
using Ember.Audio;
using Game.Entity;
using Game.Input;
using Game.Player;
using Game.WindwardWind;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;

namespace Game.WindwardPlayer
{
    /// <summary>显式绑定当前项目 FSM 会话；没有 Update 或 FixedUpdate，不重复驱动玩家。</summary>
    [DisallowMultipleComponent, RequireComponent(typeof(WindwardWindReceiver), typeof(PlayerLaunchTarget2D))]
    public sealed class WindwardFlagActor : MonoBehaviour
    {
        public WindwardFlagSession Session { get; internal set; }
        public bool? ArrivalUnlocked { get; private set; }
        public int ArrivalUses { get; private set; } = 1;
        public void ConfigureArrival(bool unlocked, int uses)
        {
            if (Session != null || uses < 0 || uses > 1) throw new InvalidOperationException("到达状态只能在玩家准备前装配，次数为0或1。");
            ArrivalUnlocked = unlocked; ArrivalUses = uses;
        }
        private void OnDisable() => Session?.Dispose();
        private void OnDestroy() => Session?.Dispose();
    }

    /// <summary>项目根状态拥有的每角色资源；候选及旧会话不能清理后来绑定的会话。</summary>
    public sealed class WindwardFlagSession : IDisposable
    {
        #region 内部参数
        private readonly WindwardFlagActor _actor;
        private readonly PlayerContext _context;
        private readonly GameInputButton _button;
        private readonly WindwardWindReceiver _receiver;
        private readonly PlayerLaunchTarget2D _launch;
        private bool _disposed, _spent;
        private bool _roomAllowed = true, _runtimeUnlocked;
        private readonly bool? _arrivalUnlocked;
        private int _arrivalUses;
        private bool _wasAirborne, _sawGround;
        public bool WaveUnlocked => _roomAllowed && ((_arrivalUnlocked ?? true) || _runtimeUnlocked);
        public int RemainingUses => _arrivalUnlocked.HasValue ? _arrivalUses : (_spent ? 0 : 1);
        private EmberAudioPlayback _audio;
        private CinemachineImpulseManager.ImpulseEvent _impulse;
        private float _impulseExpires;
        public WindwardFlagTuning Tuning { get; }
        public WindwardWindField SelfField { get; private set; }
        public bool Requested { get; private set; }
        public bool StaticRefillOnly { get; set; }
        public bool InAction { get; internal set; }
        public int GeneratedCount { get; private set; }
        public int SoundCount { get; internal set; }
        public int FlagJumpCount { get; internal set; }
        public int ImpulseCount { get; private set; }
        public Vector3 LastImpulseVelocity { get; private set; }
        // Flag owns an independent input button, so it must honor the public launch gate
        // explicitly. Step still consumes presses while blocked; they cannot replay later.
        public bool CanWave => WaveUnlocked && (!_arrivalUnlocked.HasValue || _arrivalUses > 0) && !_disposed && !_spent && !InAction && _launch?.IsLaunching != true && _context.Actions.CanEnter;
        public float ActionElapsed { get; internal set; }
        public PlayerActionEndReason LastEnd { get; internal set; }
        public PlayerActionLease CurrentAction { get; internal set; }
        #endregion
        // --------------------------------------------------------
        #region 内部方法
        public bool TryRefillFromRing()
        {
            if (_disposed || !StaticRefillOnly || !WaveUnlocked || RemainingUses != 0) return false;
            _arrivalUses = 1;
            _spent = false;
            return true;
        }

        private void Launched(LaunchRequest2D request)
        {
            if (_disposed) return;
            if (WaveUnlocked && _arrivalUnlocked.HasValue) _arrivalUses = 1;
            SelfField?.Weaken(); _spent = false; Requested = false; _button.ClearPending();
        }
        private void HealthChanged(float previous, float current) { if (current <= 0) ClearWorld(); }
        private void ClearWorld()
        {
            CancelImpulse();
            _audio?.Dispose(); _audio = null;
            if (SelfField != null) SelfField.Expire();
            SelfField = null; _receiver.Clear(); _button.ClearPending(); Requested = false;
        }
        #endregion
        // --------------------------------------------------------
        #region 外部方法
        internal WindwardFlagSession(WindwardFlagActor actor, PlayerContext context, WindwardFlagTuning tuning)
        {
            _actor = actor; _context = context; Tuning = tuning;
            _arrivalUnlocked = actor.ArrivalUnlocked; _arrivalUses = actor.ArrivalUses;
            if (!GameInputModule.IsValid || GameInputModule.Instance.Service == null) throw new InvalidOperationException("Windward 需要正式输入服务。");
            _button = new GameInputButton(GameInputModule.Instance.Service.GetChannel("gameplay"), "Flag");
            _receiver = actor.GetComponent<WindwardWindReceiver>(); _receiver.Bind(context);
            _launch = actor.GetComponent<PlayerLaunchTarget2D>(); _launch.Accepted += Launched;
            if (context.Health != null) context.Health.Changed += HealthChanged;
            actor.Session = this;
        }
        internal void Step()
        {
            if (_disposed) return;
            if (_context.Health != null && _context.Health.Current <= 0) { ClearWorld(); return; }
            bool floor = _context.JumpWindow.HasGroundSupport && (!StaticRefillOnly ||
                _context.Sensors.Ground && !_context.Sensors.Ground.attachedRigidbody);
            if (floor) _sawGround = true;
            if (!_context.JumpWindow.HasGroundSupport && _sawGround) _wasAirborne = true;
            else if (_wasAirborne && !InAction && floor) { _arrivalUses = 1; _wasAirborne = false; }
            if (!InAction && floor && !_context.Input.JumpRequested)
            { SelfField?.Weaken(); _spent = false; }
            if (SelfField != null && !SelfField.IsAlive) SelfField = null;
            if (!StaticRefillOnly && !InAction && (SelfField == null || !SelfField.Strong)) _spent = false;
            Requested = _button.ConsumePress() && CanWave;
            _receiver.Refresh();
        }
        /// <summary>同一会话内只改变资格，不补次数，不创建第二套输入或动作所有者。</summary>
        public void ApplyRoomEligibility(bool allowed)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(WindwardFlagSession));
            // 禁旗时 ClearWorld 解除了风场绑定，恢复资格时只重绑一次。
            if (allowed && !_roomAllowed) _receiver.Bind(_context);
            _roomAllowed = allowed; _runtimeUnlocked |= allowed;
            Requested = false; _button.ClearPending();
            if (!allowed) { CurrentAction?.End(); ClearWorld(); }
        }
        private int _lastCharge;
        public bool TryRechargeFromStrongWind()
        {
            if (_disposed || !WaveUnlocked || !_spent || GeneratedCount == _lastCharge ||
                _context.JumpWindow.HasGroundSupport || !SelfField || !SelfField.isActiveAndEnabled ||
                !SelfField.IsAlive || !SelfField.Strong) return false;
            _lastCharge = GeneratedCount;
            _spent = false;
            _arrivalUses = 1;
            return true;
        }
        internal void Begin() { Requested = false; _spent = true; if (_arrivalUnlocked.HasValue) _arrivalUses--; InAction = true; ActionElapsed = 0; }
        internal void Generate(int direction)
        {
            if (!WaveUnlocked) return;
            if (SelfField != null) SelfField.Expire();
            var feet = _context.Sensors.Shape.bounds.min.y;
            var position = new Vector3(_context.Motor.Position.x + direction * Tuning.Offset.x, feet + Tuning.Offset.y, 0);
            SelfField = UnityEngine.Object.Instantiate(Tuning.Field, position, Quaternion.identity);
            SceneManager.MoveGameObjectToScene(SelfField.gameObject, _actor.gameObject.scene);
            SelfField.Initialize(direction, Tuning.WeakLifetime); GeneratedCount++;
        }
        internal void PlaySound()
        {
            if (!WaveUnlocked) return;
            _audio?.Dispose();
            _audio = EmberAudioManager.Instance.PlayOwnedSFX(Tuning.Sound, Tuning.Volume); SoundCount++;
        }
        internal void Impulse(int direction)
        {
            if (!WaveUnlocked) return;
            LastImpulseVelocity = new Vector3(direction * Tuning.ImpulseStrength, 0, 0);
            var definition = new CinemachineImpulseDefinition
            {
                ImpulseChannel = 1, ImpulseType = CinemachineImpulseDefinition.ImpulseTypes.Uniform,
                ImpulseShape = CinemachineImpulseDefinition.ImpulseShapes.Bump, ImpulseDuration = Tuning.ImpulseDuration
            };
            CancelImpulse();
            _impulse = definition.CreateAndReturnEvent(_actor.transform.position, LastImpulseVelocity);
            _impulseExpires = CinemachineImpulseManager.Instance.CurrentTime + Tuning.ImpulseDuration;
            ImpulseCount++;
        }
        private void CancelImpulse()
        {
            // CM3 会回收事件；过期后绝不触碰旧引用，避免取消后来复用该对象的冲量。
            float now = CinemachineImpulseManager.Instance.CurrentTime;
            if (_impulse != null && now < _impulseExpires) _impulse.Cancel(now, true);
            _impulse = null;
        }
        internal void TickAudio() { if (_audio?.IsFinished == true) { _audio.Dispose(); _audio = null; } }
        internal void Pause(bool paused) { Requested = false; _button.ClearPending(); _audio?.SetPaused(paused); }
        internal void End(PlayerActionEndReason reason)
        {
            InAction = false; LastEnd = reason; Requested = false; _button.ClearPending();
            if (reason != PlayerActionEndReason.Completed) { _audio?.Dispose(); _audio = null; }
            if (reason == PlayerActionEndReason.Death || reason == PlayerActionEndReason.SessionEnded ||
                reason == PlayerActionEndReason.Disabled || reason == PlayerActionEndReason.Destroyed || reason == PlayerActionEndReason.PreparationFailed)
                ClearWorld();
        }
        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            if (_context.Health != null) _context.Health.Changed -= HealthChanged;
            if (_launch != null) _launch.Accepted -= Launched;
            if (ReferenceEquals(_actor.Session, this)) { ClearWorld(); _actor.Session = null; }
            else
            {
                if (SelfField != null) SelfField.Expire();
                _audio?.Dispose(); _audio = null;
                CancelImpulse();
            }
            _button.Dispose(); InAction = false;
        }
        #endregion
    }
}
