using System;
using System.Collections.Generic;
using Ember.Core.Fsm;
using Game.Entity;
using Game.Player;
using Game.WindwardWind;

namespace Game.WindwardFlow
{
    /// <summary>原版 Back 到 Rebirth 的独立控制阶段；由玩家唯一驱动推进，不由动画事件推进。</summary>
    public sealed class WindwardRebirthDefinition : EmberFsmStateDefinition<PlayerContext, WindwardRebirthState>
    {
        public override WindwardRebirthState CreateState() => new();
        public override IReadOnlyList<EmberFsmTransition> GetTransitions() => new[] { WindwardRebirthState.Finish };
    }

    public sealed class WindwardRebirthState : PlayerActionState
    {
        public const float HiddenSeconds = .5f;
        public const float AnimationSeconds = .53333336f;
        public const float Duration = HiddenSeconds + AnimationSeconds;
        public static readonly EmberFsmTransition<PlayerContext, WindwardRebirthState> Finish =
            new("rebirth-finish", "return", (s, c) => s._elapsed >= Duration);
        private float _elapsed;
        private WindwardLife _life;
        private EntityEffectHandle _protection;
        private bool _sounded;
        public WindwardRebirthState() : base(Finish) { }
        protected override EmberFsmEntryDecision CanEnterAction() =>
            Context.Entity.GetComponent<WindwardLife>()?.RebirthPending == true && Context.Effects != null
                ? EmberFsmEntryDecision.Allow : EmberFsmEntryDecision.Reject;
        protected override void EnterAction(PlayerActionLease action)
        {
            _life = Context.Entity.GetComponent<WindwardLife>();
            action.BindOwner(_life);
            _elapsed = 0; _sounded = false;
            Context.Entity.GetComponent<WindwardWindReceiver>()?.Clear();
            _protection = Context.Effects.ApplyCaptured(new EntityEffectSpec("windward-rebirth", EntityEffectKind.Buff,
                EntityEffectLifetime.Owned, 0, new EntityEffectRules(new[] { "physical" }, true, 0),
                new EntityEffectAppearance(false, 0, 1, 0)), "windward-rebirth");
            Hold(); _life.RebirthEntered();
        }
        private void Hold()
        {
            Context.Input.Clear();
            Action.SetHorizontal(0); Action.SetVertical(0, 0);
        }
        public override void FixedUpdate(float deltaTime)
        {
            Hold(); _elapsed += deltaTime; _life.RebirthElapsed = _elapsed;
            if (!_sounded && _elapsed >= HiddenSeconds) { _sounded = true; _life.PlayRebirthSound(); }
            if (_elapsed >= Duration) Action.End();
        }
        public override void Pause() => _life?.PausePresentation(true);
        public override void Resume() => _life?.PausePresentation(false);
        protected override void ExitAction(PlayerActionEndReason reason)
        {
            _protection?.Dispose(); _protection = null;
            Context.Input.Clear();
            if (reason == PlayerActionEndReason.Completed) Context.Entity.GetComponent<WindwardWindReceiver>()?.Bind(Context);
            _life?.RebirthExited(reason == PlayerActionEndReason.Completed);
        }
    }
}
