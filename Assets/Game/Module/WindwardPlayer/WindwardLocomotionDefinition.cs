using System.Collections.Generic;
using System.Linq;
using Ember.Core.Fsm;
using Game.Player;
using UnityEngine;

namespace Game.WindwardPlayer
{
    public sealed class WindwardLocomotionDefinition : PlayerDashCombatLocomotionStateDefinition, IPlayerConfigurationCapture, IPlayerLifeRootDefinition
    {
        [SerializeField] private EmberFsmStateDefinition _baseDefinition;
        [SerializeField] private PlayerLifeLocomotionStateDefinition _lifeDefinition;
        private static readonly EmberFsmTransition<PlayerContext, PlayerLocomotionState> Ground = new(
            "windward-flag-ground", "windward-flag-ground", sites: new[] {
                new EmberFsmRequestSite<PlayerContext, PlayerLocomotionState>("flag-ground", EmberFsmTriggerPhase.FixedUpdate,
                    "project-action", 0, (s,c) => c.Actions.CanEnter && c.JumpWindow.HasGroundSupport && c.Entity.GetComponent<WindwardFlagActor>()?.Session?.Requested == true,
                    "地面且已取得本次挥旗请求", EmberFsmContinuation.UntilChanged) });
        private static readonly EmberFsmTransition<PlayerContext, PlayerLocomotionState> Air = new(
            "windward-flag-air", "windward-flag-air", sites: new[] {
                new EmberFsmRequestSite<PlayerContext, PlayerLocomotionState>("flag-air", EmberFsmTriggerPhase.FixedUpdate,
                    "project-action", 1, (s,c) => c.Actions.CanEnter && !c.JumpWindow.HasGroundSupport && c.Entity.GetComponent<WindwardFlagActor>()?.Session?.Requested == true,
                    "空中且已取得本次挥旗请求", EmberFsmContinuation.UntilChanged) });
        public override PlayerLocomotionState CreateState() => new(true);
        public override IReadOnlyList<EmberFsmTransition> GetTransitions() => _baseDefinition.GetTransitions()
            .Concat(_lifeDefinition == null ? System.Array.Empty<EmberFsmTransition>() : _lifeDefinition.GetTransitions().Where(t => t.Id.StartsWith("life-")))
            .Concat(new[] { Ground, Air }).ToArray();
        public void CapturePlayerConfiguration(PlayerConfigurationCapture capture)
        {
            _baseDefinition = capture.Capture(_baseDefinition);
            if (_lifeDefinition != null) _lifeDefinition = capture.Capture(_lifeDefinition);
        }
    }
}
