using System.Collections.Generic;
using Ember.Core.Fsm;
using Ember.Audio;
using Game.Player;
using UnityEngine;

namespace Game.WindwardPlayer
{
    public sealed class WindwardFlagDefinition : EmberFsmStateDefinition<PlayerContext, WindwardFlagState>
    {
        public override WindwardFlagState CreateState() => new();
        public override IReadOnlyList<EmberFsmTransition> GetTransitions() => new[] { WindwardFlagState.Finish };
    }

    /// <summary>准备、发风、旗跳窗、回弹、可操作后段；时间由宿主推进，动画只表现。</summary>
    public sealed class WindwardFlagState : PlayerActionState
    {
        #region 内部参数
        public static readonly EmberFsmTransition<PlayerContext, WindwardFlagState> Finish = new("finish", "return");
        private WindwardFlagActor _actor;
        private WindwardFlagSession _session;
        private WindwardFlagTuning _tuning;
        private float _elapsed;
        private int _direction;
        private bool _generated, _sounded, _rebounded, _released;
        #endregion
        // --------------------------------------------------------
        #region 外部方法
        public WindwardFlagState() : base(Finish) { }
        protected override EmberFsmEntryDecision CanEnterAction() => Context.Entity.GetComponent<WindwardFlagActor>()?.Session?.CanWave == true
            ? EmberFsmEntryDecision.Allow : EmberFsmEntryDecision.Reject;
        protected override void EnterAction(PlayerActionLease action)
        {
            _actor = Context.Entity.GetComponent<WindwardFlagActor>(); _session = _actor.Session; _tuning = _session.Tuning;
            _session.Begin(); _elapsed = 0; _generated = _sounded = _rebounded = _released = false;
            _session.CurrentAction = action;
            _direction = Context.Facing.FacesRight ? 1 : -1;
            action.BindOwner(_actor);
            PrepareVelocity(Time.fixedDeltaTime);
            action.SetFacing(_direction > 0);
        }
        public override void FixedUpdate(float deltaTime)
        {
            float previous = _elapsed; _elapsed += deltaTime; _session.ActionElapsed = _elapsed;
            if (!_generated && _elapsed < _tuning.GenerateTime) PrepareVelocity(deltaTime);
            if (previous < _tuning.DirectionTime && Context.Input.Horizontal != 0)
            { _direction = Context.Input.Horizontal > 0 ? 1 : -1; Action.SetFacing(_direction > 0); }
            if (!_generated && _elapsed >= _tuning.GenerateTime)
            { _generated = true; _session.Generate(_direction); Action.SetHorizontal(-_direction * _tuning.RecoilSpeed); }
            if (!_sounded && _elapsed >= _tuning.SoundTime)
            { _sounded = true; _session.PlaySound(); }
            if (_generated && !_rebounded && _elapsed < _tuning.ReboundTime && Context.JumpWindow.HasGroundSupport &&
                Context.Input.JumpHeld && Context.Input.JumpRequested &&
                Context.Feel.BufferDuration - Context.Input.BufferRemaining <= _tuning.JumpInputAge + .000001f)
            {
                // 声明出口成功后提交一次初速度；不依赖已释放的动作凭证，也不通过刚体旁路写入。
                if (Action.End() == EmberFsmResult.Changed)
                {
                    if (!_sounded) { _sounded = true; _session.PlaySound(); }
                    Context.Input.ConsumeJump(); Context.JumpWindow.Consume(); _session.FlagJumpCount++;
                    Context.ExternalMotion.Register(_actor, new PlayerExternalMotionRequest("windward-flag-jump",
                        PlayerExternalMotionMode.InitialVelocity, new Vector2(-_direction * _tuning.RecoilSpeed, _tuning.ReboundSpeed)));
                }
                return;
            }
            if (!_rebounded && _elapsed >= _tuning.ReboundTime)
            {
                _rebounded = true; _session.Impulse(_direction);
                // 仅自动回弹拥有下降策略；上方地面旗跳出口保持原来的完整飞行。
                if (_tuning.Trajectory.Enabled)
                    // 一次设速后保持零重力；碰顶后的真实速度仍由物理决定，不反复向上推。
                    Action.SetVertical(_tuning.ReboundSpeed, 0, false);
                else Action.LaunchVertical(_tuning.ReboundSpeed, Context.Feel.GravityScale, _actor,
                        Action.NodeId + "/rebound", _tuning.ReboundFlight);
            }
            if (!_released && _elapsed >= _tuning.ReleaseTime)
            {
                _released = true;
                var channels = PlayerActionChannels.Horizontal | PlayerActionChannels.Facing |
                    PlayerActionChannels.Wall | PlayerActionChannels.Ledge | PlayerActionChannels.Correction;
                // 还原候选的回弹低速区在整个挥旗期间强制生效，与 JumpHeld 无关。
                if (!_tuning.Trajectory.Enabled) channels |= PlayerActionChannels.Vertical;
                Action.Release(channels);
            }
            if (_tuning.Trajectory.Enabled && _rebounded && _elapsed >= _tuning.ReleaseTime && _elapsed < _tuning.EndTime)
            {
                float speed = Context.ExternalMotion.SelfVelocity.y;
                var trajectory = _tuning.Trajectory;
                float acceleration = Mathf.Abs(speed) <= trajectory.SlowSpeed ? trajectory.SlowAcceleration : trajectory.Acceleration;
                float limit = _tuning.ReboundFlight.FallLimit;
                speed = Mathf.Max(speed, -limit);
                float gravity = Mathf.Min(acceleration, Mathf.Max(0, (speed + limit) / deltaTime)) / -Physics2D.gravity.y;
                Action.SetVertical(speed, gravity, false);
            }
            if (_elapsed >= _tuning.EndTime)
            {
                // 先成功退出，再将当前自身速度交给一次性飞行契约；不续留动作，不重发14，
                // 环境风仍由宿主合成。死亡/替换/外部弹射走 Exit，不会执行这个完成出口。
                var velocity = new Vector2(Context.Motor.CommandVelocity.x, Context.ExternalMotion.SelfVelocity.y);
                if (Action.End() == EmberFsmResult.Changed && _tuning.Trajectory.Enabled && !Context.JumpWindow.HasGroundSupport)
                    Context.ExternalMotion.Register(_actor, new PlayerExternalMotionRequest("windward-wave-tail",
                        PlayerExternalMotionMode.InitialVelocity, velocity, flight: _tuning.ReboundFlight));
            }
        }
        private void PrepareVelocity(float deltaTime)
        {
            // 动作拥有运动轴时，外部合成不会再叠加支撑速度。
            // 准备期间仍站在有效载具上时显式随行，避免下降载具离开脚底，
            // 把本应可用的地面旗跳变成空中回弹；发风后的原回弹阶段不变。
            // 通用动作入口已清除 Support 缓存；首次准备必须从真实接触重新解析，
            // 不能等下一步支撑观察（冻结一步就可能离开下降踏面）。
            var contact = Context.JumpWindow.Contact;
            var source = contact.HasContact && contact.Collider != null
                ? contact.Collider.GetComponentInParent<Game.Entity.EntityTranslationSupport2D>() : null;
            if (Context.JumpWindow.HasGroundSupport && source != null && source.IsAvailable && source.Owns(contact.Collider))
            {
                var support = source.Velocity;
                Action.SetHorizontal(support.x);
                Action.SetVertical(support.y, 0, false);
                return;
            }
            if (!_tuning.Trajectory.Enabled)
            {
                Action.SetHorizontal(0);
                Action.SetVertical(0, 0);
                return;
            }
            var velocity = Context.ExternalMotion.SelfVelocity;
            Action.SetHorizontal(Mathf.MoveTowards(velocity.x, 0, _tuning.Trajectory.PreparationHorizontal * deltaTime));
            Action.SetVertical(Mathf.MoveTowards(velocity.y, 0, _tuning.Trajectory.PreparationVertical * deltaTime), 0, false);
        }
        protected override void ExitAction(PlayerActionEndReason reason)
        { _session?.End(reason); }
        #endregion
    }
}
