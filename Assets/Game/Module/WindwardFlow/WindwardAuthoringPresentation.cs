using System;
using Cysharp.Threading.Tasks;
using Ember.Camera;
using Ember.LevelAuthoring;
using Game.Player;
using Game.SceneFlow;
using UnityEngine;

namespace Game.WindwardFlow
{
    /// <summary>仅绑定新增背景层；既有房间镜头和背景仍由原表现参与者拥有。</summary>
    public sealed class WindwardAuthoringPresentation : GameSceneParticipant
    {
        [SerializeField] private EmberParallaxLayer[] _layers = Array.Empty<EmberParallaxLayer>();
        private sealed class Prepared : IGameScenePreparedParticipant
        {
            private readonly WindwardAuthoringPresentation _owner;
            public Prepared(WindwardAuthoringPresentation owner) { _owner = owner; }
            private void Rebase(PlayerController player) { foreach (var layer in _owner._layers) if (layer != null) layer.RebaseCamera(); }
            public void Start()
            {
                foreach (var layer in _owner._layers) if (layer != null) layer.BindRuntimeCamera(EmberCameraManager.Instance.MainCamera);
                PlayerModule.Instance.SessionCommitted += Rebase;
            }
            public void Dispose()
            {
                if (PlayerModule.IsValid) PlayerModule.Instance.SessionCommitted -= Rebase;
                if (_owner != null) foreach (var layer in _owner._layers) if (layer != null) layer.BindRuntimeCamera(null);
            }
        }
        public void Configure(EmberParallaxLayer[] layers) => _layers = layers ?? Array.Empty<EmberParallaxLayer>();
        public override UniTask<IGameScenePreparedParticipant> PrepareAsync(GameScenePreparationContext context)
        { context.Cancellation.ThrowIfCancellationRequested(); return UniTask.FromResult<IGameScenePreparedParticipant>(new Prepared(this)); }
    }
}
