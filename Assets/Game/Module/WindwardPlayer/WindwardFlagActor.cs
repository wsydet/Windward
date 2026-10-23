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
        private EmberAudioPlayback _audio;
        private CinemachineImpulseManager.ImpulseEvent _impulse;
        private float _impulseExpires;
        public WindwardFlagTuning Tuning { get; }
        public WindwardWindField SelfField { get; private set; }
        public bool Requested { get; private set; }
        public bool InAction { get; internal set; }
        public int GeneratedCount { get; private set; }
        public int SoundCount { get; internal set; }
        public int FlagJumpCount { get; internal set; }
        public int ImpulseCount { get; private set; }
        public Vector3 LastImpulseVelocity { get; private set; }
        // Flag owns an independent input button, so it must honor the public launch gate
        // explicitly. Step still consumes presses while blocked; they cannot replay later.
        public bool CanWave => !_disposed && !_spent && !InAction && _launch?.IsLaunching != true && _context.Actions.CanEnter;
        public float ActionElapsed { get; internal set; }
        public PlayerActionEndReason LastEnd { get; internal set; }
        public PlayerActionLease CurrentAction { get; internal set; }
        #endregion
        // --------------------------------------------------------
        #region 内部方法
        private void Launched(LaunchRequest2D request)
        {
            if (_disposed) return;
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
            if (!InAction && _context.JumpWindow.HasGroundSupport && !_context.Input.JumpRequested)
            { SelfField?.Weaken(); _spent = false; }
            if (SelfField != null && !SelfField.IsAlive) SelfField = null;
            if (SelfField == null && !InAction) _spent = false;
            if (SelfField != null && !SelfField.Strong && !InAction) _spent = false;
            Requested = _button.ConsumePress() && CanWave;
            _receiver.Refresh();
        }
        internal void Begin() { Requested = false; _spent = true; InAction = true; ActionElapsed = 0; }
        internal void Generate(int direction)
        {
            if (SelfField != null) SelfField.Expire();
            var feet = _context.Sensors.Shape.bounds.min.y;
            var position = new Vector3(_context.Motor.Position.x + direction * Tuning.Offset.x, feet + Tuning.Offset.y, 0);
            SelfField = UnityEngine.Object.Instantiate(Tuning.Field, position, Quaternion.identity);
            SceneManager.MoveGameObjectToScene(SelfField.gameObject, _actor.gameObject.scene);
            SelfField.Initialize(direction, Tuning.WeakLifetime); GeneratedCount++;
        }
        internal void PlaySound()
        {
            _audio?.Dispose();
            _audio = EmberAudioManager.Instance.PlayOwnedSFX(Tuning.Sound, Tuning.Volume); SoundCount++;
        }
        internal void Impulse(int direction)
        {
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
