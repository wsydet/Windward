using Ember.Core.Fsm;
using Game.Player;
using UnityEngine;

namespace Game.WindwardPlayer
{
    public sealed class WindwardSessionDefinition : EmberFsmStateDefinition<PlayerContext, WindwardSessionState>, IPlayerConfigurationCapture, IPlayerLifeRootDefinition
    {
        [SerializeField] private WindwardFlagSettings _settings;
        [SerializeField] private bool _enableLife;
        public WindwardFlagSettings Settings => _settings;
        public void ConfigureSettings(WindwardFlagSettings settings) => _settings = settings;
        public override WindwardSessionState CreateState() => new(_settings.Capture());
        public override System.Collections.Generic.IReadOnlyList<EmberFsmTransition> GetTransitions() => !_enableLife
            ? System.Array.Empty<EmberFsmTransition>() : new EmberFsmTransition[]
        {
            WindwardSessionState.Death,
            new EmberFsmTransition<PlayerContext, WindwardSessionState>("life-hit", "life-hit")
        };
        public void CapturePlayerConfiguration(PlayerConfigurationCapture capture)
        {
            _settings = capture.Capture(_settings);
            _settings.Capture();
        }
    }
    /// <summary>项目会话根只管理输入和风生命周期；原 Locomotion 仍负责全部通用移动。</summary>
    public sealed class WindwardSessionState : EmberFsmState<PlayerContext>
    {
        private readonly WindwardFlagTuning _tuning;
        private WindwardFlagSession _session;
        private bool _deathCommitted;
        public static readonly EmberFsmTransition<PlayerContext, WindwardSessionState> Death = new("life-death", "life-death", sites: new[]
        {
            new EmberFsmRequestSite<PlayerContext, WindwardSessionState>("death", EmberFsmTriggerPhase.FixedUpdate,
                "windward-life", 0, (s, c) => !s._deathCommitted && c.Health != null && c.Health.Current <= 0,
                "死亡优先中断子动作；模板死亡节点提交生命事务", EmberFsmContinuation.UntilChanged)
        });
        public WindwardSessionState(WindwardFlagTuning tuning) => _tuning = tuning;
        public override void Enter(EmberFsmActivation activation)
        {
            base.Enter(activation);
            var actor = Context.Entity.GetComponent<WindwardFlagActor>();
            if (actor == null || !actor.isActiveAndEnabled) throw new System.InvalidOperationException("Windward 玩家缺少启用的 FlagActor。");
            _session = new WindwardFlagSession(actor, Context, _tuning);
        }
        public override void FixedUpdate(float deltaTime)
        {
            if (Context.Health != null)
            {
                var result = Activation.AttemptGroup("windward-life");
                if (result.ShouldStop) { _deathCommitted = true; return; }
            }
            _session.Step();
        }
        public override void Update(float deltaTime) => _session?.TickAudio();
        public override void Pause() => _session?.Pause(true);
        public override void Resume() => _session?.Pause(false);
        public override void Exit() { _session?.Dispose(); _session = null; }
        public override void Dispose() => Exit();
    }
}
