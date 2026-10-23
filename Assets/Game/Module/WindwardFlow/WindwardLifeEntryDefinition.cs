using System;
using System.Collections.Generic;
using Ember.Core.Fsm;
using Game.Player;

namespace Game.WindwardFlow
{
    /// <summary>仅死亡恢复请求进入复生；首次进入和磁盘续玩仍直接进入原运动图。</summary>
    public sealed class WindwardLifeEntryDefinition : EmberFsmStateDefinition<PlayerContext, WindwardLifeEntryState>
    {
        public override WindwardLifeEntryState CreateState() => new();
        public override IReadOnlyList<EmberFsmTransition> GetTransitions() => Array.Empty<EmberFsmTransition>();
        public override IReadOnlyList<string> GetRedirectSlots() => new[] { "rebirth", "normal" };
    }
    public sealed class WindwardLifeEntryState : EmberFsmState<PlayerContext>
    {
        public override EmberFsmEntryDecision CanEnter() => EmberFsmEntryDecision.Redirect(
            Context.Entity.GetComponent<WindwardLife>()?.RebirthPending == true ? "rebirth" : "normal");
        public override void Enter(EmberFsmActivation activation) => throw new InvalidOperationException("复活入口只能预检路由。");
    }
}
