#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Game.Module;
using Game.Player;
using Game.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.WindwardFlow
{
    public sealed partial class WindwardS4AcceptanceRunner
    {
        private static Transform EndingRoot() => UnityEngine.Object.FindObjectsByType<Transform>()
            .First(t => t.name == "EUIWindwardEndingPanel");
        private static void EndingClick(string name) => EndingRoot().GetComponentsInChildren<Button>(true)
            .Single(b => b.name == name).onClick.Invoke();
        private async UniTask EndingFixture(string id, int type)
        {
            var flow = WindwardFlowModule.Instance;
            var p = flow.ReadProgressSnapshot(); p.Progress.collectedPickupIds = new[] { id };
            p.Progress.flag = new[] { new WindwardFlagPlacement { instanceId = id, typeId = type, layer = 5, x = .5f, y = .5f } };
            if (!flow.TryCommitProgress(p, out var error) || !await flow.SaveAsync()) throw new InvalidOperationException("fixture: " + error);
        }
        private async UniTask S6EndingAcceptance()
        {
            if (UnityEditor.SessionState.GetBool("WindwardS6.EndingViewOnly", false)) { await S6EndingViewOnly(); return; }
            var flow = WindwardFlowModule.Instance;
            var catalog = Resources.Load<WindwardMenuCatalog>("Config/WindwardFlow/MenuCatalog");
            var summit = catalog.Find("summit");
            if (!await flow.StartNewAsync(summit)) throw new InvalidOperationException("summit setup: " + flow.LastError);
            await Wait(() => flow.Active != null && flow.Active.CanActivateCheckpoint && !flow.IsTransitioning, "summit ready");
            await EndingFixture("ending-first", 13);
            string firstRun = flow.RunId;
            var exit = Find<WindwardExit>(PlayerModule.Instance.Controller.gameObject.scene);
            Check(exit.SourceLevelId == "summit" && exit.DestinationId == "ending", "formal summit exit explicit route");
            Place(PlayerModule.Instance.Controller, exit.GetComponent<Collider2D>().bounds.center);
            await Wait(() => flow.EndingCommitted && flow.EndingPageReady, "physical summit exit saves first completion and opens EUI");
            var first = await flow.ReadAsync();
            Check(first.Project.completedRunId == firstRun && first.Project.endingPrevious == null,
                "first completion uses same run and has no invented previous flag");
            Check(EndingRoot().GetComponentsInChildren<Transform>().Count(t => t.name.StartsWith("EUIWindwardFlagSnapshotItem")) == 1,
                "first ending owns only current readonly flag");
            double frozen = flow.Clock.Seconds;
            await UniTask.Delay(100, ignoreTimeScale: true); flow.Clock.Advance(Time.realtimeSinceStartupAsDouble);
            Check(flow.Clock.Seconds == frozen && !await flow.TransferExitAsync("summit", "ending") && !await flow.SaveAsync(),
                "completed clock frozen and duplicate exit/autosave rejected");
            EndingClick("Confirm");
            await Wait(() => !flow.EndingPending && flow.Active == null && !GameLauncher.Instance.Fsm.IsTransitioning, "ending button returns menu");
            Check(flow.RequestRestartConfirmation() && await flow.ConfirmRestartAsync(), "real restart command starts prologue after completed run");
            var restarted = flow.ReadProgressSnapshot().Progress;
            Check(flow.Level.LevelId == "prologue" && restarted.flag.Length == 0 && restarted.lastCompleted.runId == firstRun,
                "real restart retains nonempty history and clears current flag");
            if (!await flow.EnterAsync(summit)) throw new InvalidOperationException("second summit setup");
            await EndingFixture("ending-second", 1);
            string secondRun = flow.RunId;
            exit = Find<WindwardExit>(PlayerModule.Instance.Controller.gameObject.scene);
            using (var locked = new FileStream(Path.Combine(_root, "EmberProgress/WindwardS4/index.json"), FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                Place(PlayerModule.Instance.Controller, exit.GetComponent<Collider2D>().bounds.center);
                await Wait(() => flow.EndingPending && !flow.EndingBusy && flow.EndingPageReady, "failed ending retains EUI");
                var before = await flow.ReadAsync();
                Check(!flow.EndingCommitted && before.Project.lastCompleted.runId == firstRun && string.IsNullOrEmpty(before.Project.completedRunId),
                    "actual write failure preserves previous history and unfinished current slot");
                frozen = flow.Clock.Seconds;
                await UniTask.Delay(100, ignoreTimeScale: true); flow.Clock.Advance(Time.realtimeSinceStartupAsDouble);
                Check(flow.Clock.Seconds == frozen && flow.Active != null && !await flow.RequestReturnAsync(),
                    "failure retains actor frozen statistics and excludes return transaction");
                EndingClick("Cancel");
                await Wait(() => !flow.EndingPending && Time.timeScale > 0 && flow.Active.CanActivateCheckpoint, "cancel releases ending pause and player");
                Check(flow.Clock.Phase == WindwardRunPhase.Playing, "cancel restores playing phase without clearing saved history");
                // Move out of the exit before testing a fresh physical trigger.
                Place(PlayerModule.Instance.Controller, flow.Active.Recovery.Checkpoint.Player.Position);
                await UniTask.Delay(100, ignoreTimeScale: true);
                Place(PlayerModule.Instance.Controller, exit.GetComponent<Collider2D>().bounds.center);
                await Wait(() => flow.EndingPending && !flow.EndingBusy && flow.EndingPageReady, "second failed completion after cancel");
            }
            var pending = flow.ReadEndingSnapshot(); frozen = pending.challengeSeconds;
            EndingClick("Confirm");
            await Wait(() => flow.EndingCommitted && !flow.EndingBusy, "EUI retry saves same frozen completion");
            var completed = await flow.ReadAsync();
            Check(completed.RunId == secondRun && completed.Project.lastCompleted.runId == secondRun &&
                completed.Project.endingPrevious.runId == firstRun && completed.Project.challengeSeconds == frozen,
                "retry commits both distinct flags and same frozen score atomically");
            var root = EndingRoot();
            Check(root.GetComponentsInChildren<Transform>().Count(t => t.name.StartsWith("EUIWindwardFlagSnapshotItem")) == 2,
                "second ending owns two readonly snapshot Items");
            Check(root.GetComponentsInChildren<TMPro.TextMeshProUGUI>().Single(t => t.name == "Stats").text ==
                EUIWindwardEndingPage.Format(frozen, completed.Project.deaths), "EUI displays exact frozen score");
            Check(completed.Project.endingPrevious.flag[0].instanceId == "ending-first" && completed.Project.lastCompleted.flag[0].instanceId == "ending-second",
                "history flag does not alias current flag");
            ScreenCapture.CaptureScreenshot(Path.ChangeExtension(_report, ".png"));
            await UniTask.DelayFrame(3);
            EndingClick("Confirm");
            await Wait(() => !flow.EndingPending && flow.Active == null && !GameLauncher.Instance.Fsm.IsTransitioning, "second ending leaves");
            await UniTask.Delay(250, ignoreTimeScale: true);
            Check(UnityEngine.Object.FindObjectsByType<Transform>().All(t => !t.name.StartsWith("EUIWindwardFlagSnapshotItem")), "close releases both host-owned snapshot Items");
            int saves = flow.SuccessfulSaves;
            Check(await flow.ContinueAsync(summit), "completed record continues to ending");
            await Wait(() => flow.EndingPageReady, "reopened ending ready");
            Check(flow.Active == null && flow.Clock.Seconds == frozen && flow.SuccessfulSaves == saves && flow.EndingCommitted,
                "completed continue does not spawn player, tick score or replace previous history");
            EndingClick("Confirm");
            await Wait(() => !flow.EndingPending, "reopened page releases");
            Check(_errors.Count == 0, "no ending runtime errors");
        }
        private async UniTask S6EndingViewOnly()
        {
            var flow = WindwardFlowModule.Instance;
            var saved = await flow.ReadAsync();
            // Isolated completed-record fixture only; original passing report/root are not changed.
            var score = saved.Project.Copy(); score.challengeSeconds = 3723.75; score.deaths = 7;
            score.lastCompleted.challengeSeconds = score.challengeSeconds; score.lastCompleted.deaths = score.deaths;
            var codec = new CheckpointProgressCodec<WindwardProgress>(WindwardFlowModule.DATA_TYPE, new WindwardProgressCodec());
            var write = await PlayerDataModule.Instance.SaveAsync(0,
                new CheckpointProgress<WindwardProgress>(saved.RunId, saved.LevelId, saved.Checkpoint, score),
                new Game.PlayerData.SaveSummary("isolated nonzero ending fixture"), codec).Completion;
            if (!write.Succeeded) throw new InvalidOperationException("Fixture write failed.");
            if (!await flow.ContinueAsync(Resources.Load<WindwardMenuCatalog>("Config/WindwardFlow/MenuCatalog").Find("summit")))
                throw new InvalidOperationException("Completed continue failed.");
            await Wait(() => flow.EndingPageReady, "view-only ending ready");
            var root = EndingRoot();
            bool tail = UnityEditor.SessionState.GetBool("WindwardS6.EndingViewTail", false);
            if (!tail) Check(root.GetComponentsInChildren<TMPro.TextMeshProUGUI>().Single(t => t.name == "Stats").text.Contains("01:02:03") &&
                root.GetComponentsInChildren<TMPro.TextMeshProUGUI>().Single(t => t.name == "Stats").text.EndsWith("7"),
                "nonzero frozen hours minutes seconds and deaths displayed");
            await UniTask.Delay(150, ignoreTimeScale: true); flow.Clock.Advance(Time.realtimeSinceStartupAsDouble);
            if (!tail) Check(flow.Clock.Seconds == 3723.75 && flow.Clock.Deaths == 7 && flow.Active == null,
                "completed presentation leaves nonzero score frozen without player");
            Canvas.ForceUpdateCanvases();
            var bg = (RectTransform)root.Find("Background");
            Check(bg.parent == root && bg.anchorMin == Vector2.zero && bg.anchorMax == Vector2.one &&
                bg.offsetMin == Vector2.zero && bg.offsetMax == Vector2.zero && bg.GetComponent<Image>().raycastTarget,
                "ending background stretches full page and owns pointer raycasts");
            var pointer = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current) { position = new Vector2(15, 15) };
            var hits = new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();
            UnityEngine.EventSystems.EventSystem.current.RaycastAll(pointer, hits);
            Check(hits.Count > 0 && hits[0].gameObject.transform.IsChildOf(root), "screen corner cannot click underlying gameplay or menu UI");
            ScreenCapture.CaptureScreenshot(Path.ChangeExtension(_report, ".png"));
            await UniTask.DelayFrame(3);
            EndingClick("Confirm"); await Wait(() => !flow.EndingPending, "view-only close");
            Check(_errors.Count == 0, "no view-only errors");
        }
    }
}
#endif
