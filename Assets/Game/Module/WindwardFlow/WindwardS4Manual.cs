#if UNITY_EDITOR
using System;
using System.IO;
using Cysharp.Threading.Tasks;
using Game.Entity;
using Game.Player;
using UnityEngine;

namespace Game.WindwardFlow
{
    public sealed partial class WindwardS4AcceptanceRunner
    {
        public string ManualStatus { get; private set; } = "Starting";
        public bool ManualBusy { get; private set; } = true;
        public string ManualLog => Path.ChangeExtension(_report, ".tsv");
        private void ManualEvent(string detail)
        {
            File.AppendAllText(ManualLog, DateTime.Now.ToString("O") + "\t" + detail.Replace('\n', ' ').Replace('\t', ' ') + "\n");
            ManualStatus = detail;
        }
        private async UniTaskVoid StartManual()
        {
            try
            {
                ManualEvent("MANUAL_PENDING; isolated storage=" + _root);
                await WaitForBoot();
                if (UnityEditor.SessionState.GetBool("WindwardS6.EndingManual", false)) await PrepareEndingManual();
                else await ManualLevelCore("prologue", true);
            }
            catch (Exception ex) { ManualEvent("ERROR " + ex); }
            finally { ManualBusy = false; }
        }
        private async UniTask ManualLevelCore(string id, bool first)
        {
            var level = UnityEditor.AssetDatabase.LoadAssetAtPath<WindwardLevel>("Assets/Game/Levels/Windward/" + id + "Level.asset");
            if (level == null) throw new InvalidOperationException("Missing formal level: " + id);
            var flow = WindwardFlowModule.Instance;
            if (!(first ? await flow.StartNewAsync(level) : await flow.EnterAsync(level)))
                throw new InvalidOperationException(flow.LastError);
            await Wait(() => flow.Active != null && flow.Active.PresentationReady, "manual presentation ready");
            ManualEvent("READY " + id + "; visual/audio verdict pending user");
        }
        private async UniTask PrepareEndingManual()
        {
            var flow = WindwardFlowModule.Instance;
            var saved = await flow.ReadAsync();
            var progress = saved.Project.Copy();
            if (progress.endingPrevious == null) throw new InvalidOperationException("Previous completed flag fixture required.");
            progress.lastCompleted = progress.endingPrevious.Copy();
            progress.endingPrevious = null; progress.completedRunId = null;
            progress.challengeSeconds = 3723; progress.deaths = 7;
            var codec = new Game.Player.CheckpointProgressCodec<WindwardProgress>(WindwardFlowModule.DATA_TYPE, new WindwardProgressCodec());
            var result = await Game.Module.PlayerDataModule.Instance.SaveAsync(0,
                new Game.Player.CheckpointProgress<WindwardProgress>(Guid.NewGuid().ToString("N"), saved.LevelId, saved.Checkpoint, progress),
                new Game.PlayerData.SaveSummary("isolated ending manual fixture"), codec).Completion;
            if (!result.Succeeded) throw new InvalidOperationException("Manual fixture save failed.");
            var summit = UnityEditor.AssetDatabase.LoadAssetAtPath<WindwardLevel>("Assets/Game/Levels/Windward/summitLevel.asset");
            if (!await flow.ContinueAsync(summit)) throw new InvalidOperationException(flow.LastError);
            await Wait(() => flow.Active != null && flow.Active.CanActivateCheckpoint && !flow.IsTransitioning, "ending manual ready");
            ManualEvent("READY S6 ending; isolated nonzero score and distinct previous/current flags; verdict pending user");
        }
        public async UniTaskVoid ManualEndingComplete()
        {
            if (ManualBusy || !UnityEditor.SessionState.GetBool("WindwardS6.EndingManual", false)) return;
            ManualBusy = true;
            try
            {
                ManualEvent("USER_REQUEST summit ending transaction");
                await WindwardFlowModule.Instance.TransferExitAsync("summit", "ending");
                ManualEvent("ENDING committed=" + WindwardFlowModule.Instance.EndingCommitted + "; " + WindwardFlowModule.Instance.EndingMessage);
            }
            catch (Exception ex) { ManualEvent("ERROR " + ex); }
            finally { ManualBusy = false; }
        }
        public async UniTaskVoid ManualLevel(string id)
        {
            if (ManualBusy) return;
            ManualBusy = true;
            try { await ManualLevelCore(id, false); }
            catch (Exception ex) { ManualEvent("ERROR " + ex); }
            finally { ManualBusy = false; }
        }
        public async UniTaskVoid ManualDeath()
        {
            if (ManualBusy) return;
            ManualBusy = true;
            EntityContactTrap trap = null;
            Vector3 original = default;
            try
            {
                var flow = WindwardFlowModule.Instance;
                var life = flow.Active;
                var player = PlayerModule.Instance.Controller;
                trap = Find<EntityContactTrap>(player.gameObject.scene);
                original = trap.transform.position;
                ManualEvent("USER_REQUEST death; checkpoint=" + life.Recovery.Checkpoint.CheckpointId);
                trap.transform.position = player.Context.Motor.Position;
                Physics2D.SyncTransforms();
                await Wait(() => life.IsDying, "manual lethal contact");
                trap.transform.position = original; Physics2D.SyncTransforms();
                await Wait(() => !life.IsDying && !life.IsRebirthing, "manual control restored");
                ManualEvent("READY death/rebirth completed; visual/audio verdict pending user");
            }
            catch (Exception ex) { ManualEvent("ERROR " + ex); }
            finally
            {
                if (trap != null) { trap.transform.position = original; Physics2D.SyncTransforms(); }
                ManualBusy = false;
            }
        }
    }
}
#endif
