#if UNITY_EDITOR
using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using Game.Module;
using Game.Player;
using UnityEngine;
namespace Game.WindwardFlow
{
    public sealed partial class WindwardS4AcceptanceRunner
    {
        private async UniTask S6MenuRemaining()
        {
            var flow = WindwardFlowModule.Instance;
            var first = Resources.Load<WindwardMenuCatalog>("Config/WindwardFlow/MenuCatalog").First;
            var saved = await flow.ReadAsync();
            await Wait(() => UnityEngine.Object.FindObjectsByType<UnityEngine.UI.Button>()
                .Any(b => b.name == "m_Btn_Continue" && b.gameObject.activeInHierarchy && b.interactable), "main continue button ready");
            UnityEngine.Object.FindObjectsByType<UnityEngine.UI.Button>()
                .Single(b => b.name == "m_Btn_Continue" && b.gameObject.activeInHierarchy).onClick.Invoke();
            await Wait(() => flow.Active != null && !flow.IsTransitioning, "actual main menu continues Windward composite record");
            Check(flow.RunId == saved.RunId && flow.Level == first, "actual menu Continue restores saved run and formal level");
            Check(saved.Checkpoint.Player.Position == flow.Active.Recovery.Checkpoint.Player.Position &&
                (saved.Checkpoint.CheckpointId == first.EntrySpawnId || PlayerModule.Instance.Controller.gameObject.scene.GetRootGameObjects()
                    .SelectMany(g => g.GetComponentsInChildren<WindwardCheckpoint>()).Any(c => c.CheckpointId == saved.Checkpoint.CheckpointId && c.RecoveryPosition == saved.Checkpoint.Player.Position)),
                "new run continue uses declared entry or subsequently activated original checkpoint, never live pose");
            var stale = new WindwardProgressSnapshot("previous-run", 0, new WindwardProgress());
            Check(!flow.TryCommitProgress(stale, out _), "old run product snapshot cannot overwrite new run");
            await Wait(() => PlayerModule.Instance.Controller.Context.JumpWindow.HasGroundSupport && Time.timeScale > 0, "death return setup landing");
            var player = PlayerModule.Instance.Controller; var life = flow.Active;
            var trap = Find<Game.Entity.EntityContactTrap>(player.gameObject.scene); var original = trap.transform.position;
            trap.transform.position = player.Context.Motor.Position; Physics2D.SyncTransforms();
            await Wait(() => life.IsDying, "S6 lethal contact before return");
            trap.transform.position = original; Physics2D.SyncTransforms();
            int deaths = flow.Clock.Deaths;
            Check(await flow.RequestReturnAsync(), "return during death saves legal baseline and exits: " + flow.LastError);
            var deathSaved = await flow.ReadAsync();
            Check(deathSaved.Project.deaths == deaths && deathSaved.Checkpoint.Player.Life.Health > 0 && flow.Active == null,
                "death return stores death count with live checkpoint health, not dead pose");
            Check(_errors.Count == 0, "no remaining S6 runtime errors");
        }
        private async UniTask S6MenuAcceptance()
        {
            if (UnityEditor.SessionState.GetBool("WindwardS6.Remaining", false)) { await S6MenuRemaining(); return; }
            bool tail = UnityEditor.SessionState.GetBool("WindwardS6.Tail", false);
            if (!tail)
            {
            var hold = new WindwardReturnHold();
            Check(!hold.Sample(true, true, 0) && !hold.Sample(true, true, .9) && !hold.Sample(false, true, .95), "short R and release never submit");
            Check(!hold.Sample(true, true, 1) && hold.Sample(true, true, 2.01) && !hold.Sample(true, true, 3), "one second hold submits once per press");
            hold.Sample(false, true, 4); hold.Sample(true, true, 5); hold.Sample(true, false, 5.5);
            Check(!hold.Sample(true, true, 7), "lost eligibility requires release and fresh hold");
            }
            var flow = WindwardFlowModule.Instance;
            var first = Resources.Load<WindwardMenuCatalog>("Config/WindwardFlow/MenuCatalog").First;
            if (!(tail ? await flow.ContinueAsync(first) : await flow.StartNewAsync(first)))
                throw new InvalidOperationException("S6 setup entry failed: " + flow.LastError);
            await Wait(() => PlayerModule.Instance.Controller.Context.JumpWindow.HasGroundSupport, "S6 entry landing");
            string oldRun = flow.RunId;
            var baseline = flow.Active.Recovery.Checkpoint;
            var copy = flow.ReadProgressSnapshot();
            copy.Progress.collectedPickupIds = new[] { "s6-transaction-fixture" };
            copy.Progress.bag = new[] { new WindwardBagItem { instanceId = "s6-bag", typeId = 1 } };
            if (!flow.TryCommitProgress(copy, out var error)) throw new InvalidOperationException("Fixture setup: " + error);
            var data = PlayerDataModule.Instance;
            var drain = data.BeginDrain();
            try
            {
                Check(!await flow.RequestReturnAsync(), "rejected write does not leave scene");
                await Wait(() => flow.RunDialogReady, "return failure EUI");
                double frozen = flow.Clock.Seconds;
                await UniTask.Delay(100, ignoreTimeScale: true);
                flow.Clock.Advance(Time.realtimeSinceStartupAsDouble);
                Check(flow.ReturnPending && flow.Active != null && flow.Clock.Seconds == frozen && flow.Clock.Phase == WindwardRunPhase.Exiting,
                    "save failure retains actor and frozen exit clock");
                Check(!await flow.RequestReturnAsync(), "duplicate return rejected while pending");
                Check(flow.CancelReturn() && flow.Clock.Phase == WindwardRunPhase.Playing && !flow.IsTransitioning,
                    "cancel return restores control phase without deleting committed progress");
                Check(flow.ReadProgressSnapshot().Progress.bag.Length == 1, "cancel keeps committed bag");
                Check(!await flow.RequestReturnAsync(), "second return failure retained for retry");
            }
            finally { data.ResumeRequests(drain); }
            Check(await flow.RetryReturnAsync(), "retry saves successfully before menu exit: " + flow.LastError);
            var saved = await flow.ReadAsync();
            Check(saved.RunId == oldRun && saved.Checkpoint.Player.Position == baseline.Player.Position && saved.Project.bag.Length == 1,
                "return persisted checkpoint baseline plus committed product, same run");
            Check(flow.Active == null && flow.Clock.Phase == WindwardRunPhase.Menu, "successful exit releases gameplay and reaches menu");
            Check(flow.RequestRestartConfirmation() && flow.CancelRestart(), "restart confirmation can cancel");
            Check((await flow.ReadAsync()).RunId == oldRun, "restart cancel leaves slot untouched");
            Check(flow.RequestRestartConfirmation(), "restart confirmation reopened");
            drain = data.BeginDrain();
            try { Check(!await flow.RestartConfirmedAsync(first), "restart drain failure refuses replacement"); }
            finally { data.ResumeRequests(drain); }
            Check((await flow.ReadAsync()).RunId == oldRun && flow.Active == null, "failed restart preserves old slot and menu");
            string index = System.IO.Path.Combine(_root, "EmberProgress/WindwardS4/index.json");
            using (var locked = new System.IO.FileStream(index, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.Read))
                Check(!await flow.RestartConfirmedAsync(first), "failed atomic index replacement refuses new run");
            Check((await flow.ReadAsync()).RunId == oldRun && flow.Active == null, "write failure preserves old slot and releases prepared candidate");
            Check(await flow.RestartConfirmedAsync(first), "confirmed restart prepares and saves real entry: " + flow.LastError);
            saved = await flow.ReadAsync();
            Check(saved.RunId != oldRun && saved.LevelId == "prologue" && saved.Project.bag.Length == 0 && saved.Project.flag.Length == 0 &&
                saved.Project.collectedPickupIds.Length == 0 && saved.Project.deaths == 0 && saved.Project.challengeSeconds == 0,
                "new run atomically resets only current run progress and statistics");
            Check(saved.Checkpoint.Player.Position == flow.Active.Recovery.Checkpoint.Player.Position &&
                (saved.Checkpoint.CheckpointId == first.EntrySpawnId || PlayerModule.Instance.Controller.gameObject.scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<WindwardCheckpoint>()).Any(c => c.CheckpointId == saved.Checkpoint.CheckpointId && c.RecoveryPosition == saved.Checkpoint.Player.Position)),
                "new run stores original entry checkpoint, not a captured live pose");
            Check(!flow.TryCommitProgress(copy, out _), "old run product snapshot cannot overwrite new run");
            Check(await flow.RequestReturnAsync(), "new run can save back to menu");
            Check(await flow.ContinueAsync(first), "menu checkpoint continue restores new run");
            Check(flow.RunId == saved.RunId, "continue keeps new run identity");
            await Wait(() => PlayerModule.Instance.Controller.Context.JumpWindow.HasGroundSupport && Time.timeScale > 0, "death return setup landing");
            var player = PlayerModule.Instance.Controller; var life = flow.Active;
            var trap = Find<Game.Entity.EntityContactTrap>(player.gameObject.scene); var original = trap.transform.position;
            trap.transform.position = player.Context.Motor.Position; Physics2D.SyncTransforms();
            await Wait(() => life.IsDying, "S6 lethal contact before return");
            trap.transform.position = original; Physics2D.SyncTransforms();
            int deaths = flow.Clock.Deaths;
            Check(await flow.RequestReturnAsync(), "return during death saves legal baseline and exits: " + flow.LastError);
            var deathSaved = await flow.ReadAsync();
            Check(deathSaved.Project.deaths == deaths && deathSaved.Checkpoint.Player.Life.Health > 0 && flow.Active == null,
                "death return stores death count with live checkpoint health, not dead pose");
            Check(_errors.Count == 0, "no S6 runtime errors");
        }
    }
}
#endif
