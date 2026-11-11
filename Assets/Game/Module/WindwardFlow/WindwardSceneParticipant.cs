using System;
using Cysharp.Threading.Tasks;
using Game.Entity;
using Game.Player;
using Game.SceneFlow;
using UnityEngine;

namespace Game.WindwardFlow
{
    public sealed class WindwardSceneParticipant : GameSceneParticipant
    {
        [SerializeField] private WindwardLife _life;
        [SerializeField] private WorldResetScope2D _world;
        private sealed class Prepared : IGameScenePreparedParticipant
        {
            private readonly WindwardLife _life;
            private readonly WindwardFlowModule _flow;
            private readonly WindwardRoomChapterParticipant _freshChapter;
            public Prepared(WindwardLife life, WindwardFlowModule flow, WindwardRoomChapterParticipant freshChapter)
            { _life = life; _flow = flow; _freshChapter = freshChapter; }
            public void Start()
            {
                _freshChapter?.InitializeDeclaredEntryBaseline();
                _flow.Bind(_life);
            }
            public void Dispose()
            {
                if (_life != null) _life.ReleaseSession();
                _flow.Release(_life);
            }
        }
        public override UniTask<IGameScenePreparedParticipant> PrepareAsync(GameScenePreparationContext context)
        {
            context.Cancellation.ThrowIfCancellationRequested();
            if (_life == null || _world == null || context.Args is not PlayerEntryRequest entry)
                throw new InvalidOperationException("Windward 场景接线或入口缺失。");
            var flow = WindwardFlowModule.Instance;
            var saved = flow.Pending(entry);
            if (saved != null)
            {
                if (saved.LevelId != entry.LevelId || saved.Checkpoint.Player.Scene != gameObject.scene.name)
                    throw new InvalidOperationException("恢复记录不属于目标场景。");
                _world.Restore(saved.Checkpoint.CopyWorld(), WorldResetReason2D.Load);
                _life.Recovery.SetBaseline(saved.Checkpoint);
            }
            return UniTask.FromResult<IGameScenePreparedParticipant>(new Prepared(_life, flow,
                saved == null ? GetComponent<WindwardRoomChapterParticipant>() : null));
        }
    }
}
