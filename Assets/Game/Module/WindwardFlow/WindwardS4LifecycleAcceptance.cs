#if UNITY_EDITOR
using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Game.Entity;
using Game.Player;
using UnityEngine;

namespace Game.WindwardFlow
{
    public sealed partial class WindwardS4AcceptanceRunner
    {
        private async UniTask Lifecycle()
        {
            var flow = WindwardFlowModule.Instance;
            Check(await flow.StartNewAsync(_levelA), "lifecycle formal entry: " + flow.LastError);
            var player = PlayerModule.Instance.Controller;
            var life = flow.Active;
            await Wait(() => life.PresentationReady && player.Context.JumpWindow.HasGroundSupport, "lifecycle entry ready");
            var saved = await flow.ReadAsync();
            var scene = player.gameObject.scene;
            var data = Game.Module.PlayerDataModule.Instance;
            var ticket = data.BeginDrain();
            try
            {
                await data.DrainAsync(ticket);
                Check(!await flow.SaveAndReturnAsync(), "rejected save prevents menu exit");
                Check(flow.Active == life && scene.isLoaded && player.IsRunning && Time.timeScale == 1 &&
                    !flow.IsTransitioning && flow.Clock.Phase == WindwardRunPhase.Playing,
                    "save failure preserves live session and releases pause/transition gate");
                Check(!flow.LastSaveSucceeded && !string.IsNullOrEmpty(flow.LastSaveFailure), "save failure remains observable");
            }
            finally { Check(data.ResumeRequests(ticket), "storage resumes through public drain ticket"); }
            var afterFailure = await flow.ReadAsync();
            Check(afterFailure.RunId == saved.RunId && afterFailure.Checkpoint.CheckpointId == saved.Checkpoint.CheckpointId,
                "failed save preserves prior committed checkpoint");
            Check(await flow.SaveAsync(), "replacement save succeeds: " + flow.LastError);
            Check(data.GetUnacknowledgedSaveResults().All(r => r.SaveStatus == Game.PlayerData.SaveStatus.Committed),
                "successful replacement acknowledges only handled failed writes");

            var checkpoint = Find<WindwardCheckpoint>(scene);
            Place(player, checkpoint.RecoveryPosition);
            await Wait(() => player.Context.JumpWindow.HasGroundSupport &&
                life.Recovery.Checkpoint.CheckpointId == checkpoint.CheckpointId, "lifecycle checkpoint ready");
            var trap = Find<EntityContactTrap>(scene);
            trap.transform.position = player.Context.Motor.Position; Physics2D.SyncTransforms();
            await Wait(() => life.IsDying, "lifecycle real lethal trigger");
            Check(life.CompletedRecoveries == 0 && !life.IsWorldRecovery, "exit starts during pre-placement death delay");
            var context = player.Context;
            var firstExit = flow.SaveAndReturnAsync();
            Check(!await flow.SaveAndReturnAsync(), "concurrent exit rejected without second transition");
            Check(await firstExit, "pre-placement death save and exit: " + flow.LastError);
            Check(life.SessionReleased && !life.IsDying && !life.RebirthPending && !life.PresentationReady &&
                context.Effects.IsDisposed && !context.Actions.IsActive && flow.Active == null,
                "scene release cancels recovery and releases owned presentation/effects");
            Check(flow.Clock.Phase == WindwardRunPhase.Menu && Time.timeScale == 1, "menu has no stale recovery pause");
            Check(await flow.ContinueAsync(_levelA), "continue after interrupted death: " + flow.LastError);
            var resumed = flow.Active;
            await UniTask.Delay(TimeSpan.FromSeconds(1.6), cancellationToken: this.GetCancellationTokenOnDestroy());
            Check(flow.Active == resumed && flow.Clock.Phase == WindwardRunPhase.Playing &&
                !resumed.IsDying && resumed.CompletedRecoveries == 0 && flow.Clock.Deaths == 1,
                "old death delay cannot recover or fault the continued session");
            var resumedPlayer = PlayerModule.Instance.Controller;
            var resumedTrap = Find<EntityContactTrap>(resumedPlayer.gameObject.scene);
            resumedTrap.transform.position = resumedPlayer.Context.Motor.Position; Physics2D.SyncTransforms();
            await Wait(() => resumed.IsRebirthing && !resumed.IsWorldRecovery && !resumed.Recovery.IsBlocked,
                "affected rebirth exit boundary");
            var resumedContext = resumedPlayer.Context;
            Check(await flow.SaveAndReturnAsync(), "final exit succeeds after failure and retry history: " + flow.LastError);
            Check(resumed.SessionReleased && !resumedContext.Actions.IsActive && resumedContext.Effects.IsDisposed &&
                !resumed.PresentationReady && flow.Active == null && flow.Clock.Phase == WindwardRunPhase.Menu && Time.timeScale == 1,
                "affected rebirth release still clears action/effects/page and pause");
            Check(_errors.Count == 0, "no lifecycle runtime errors");
        }
    }
}
#endif
