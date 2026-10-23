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
        private static bool ProductMatches(WindwardProgress value) =>
            value.collectedPickupIds.SequenceEqual(new[] { "s4-probe-pickup-a", "s4-probe-pickup-b" }) &&
            value.bag.Length == 1 && value.bag[0].instanceId == "s4-probe-bag" && value.bag[0].typeId == 1 &&
            value.flag.Length == 1 && value.flag[0].instanceId == "s4-probe-flag" && value.flag[0].typeId == 4 &&
            value.flag[0].layer == 0 && value.flag[0].x == .25f && value.flag[0].y == .75f;

        private async UniTask ProductProgress()
        {
            var flow = WindwardFlowModule.Instance;
            if (UnityEditor.SessionState.GetBool("WindwardS4.ResumeOnly", false))
            {
                Check(flow.Active == null && flow.RunId == null, "new Play has no in-memory product session");
                var disk = await flow.ReadAsync();
                Check(ProductMatches(disk.Project), "new Play reads nonempty product payload from prior isolated disk");
                Check(await flow.ContinueAsync(_levelA), "new Play continues product checkpoint");
                Check(ProductMatches(flow.ReadProgressSnapshot().Progress) && flow.RunId == disk.RunId &&
                    flow.Clock.Deaths == disk.Project.deaths && flow.Clock.Seconds >= disk.Project.challengeSeconds,
                    "new Play restores product payload, run identity and authoritative statistics");
                Check(await flow.SaveAndReturnAsync(), "new Play product save and exit");
                Check(_errors.Count == 0, "no product resume runtime errors");
                return;
            }
            Check(await flow.StartNewAsync(_levelA), "product probe enters existing A with isolated storage");
            await Wait(() => PlayerModule.Instance.Controller.Context.JumpWindow.HasGroundSupport, "product entry landing");
            var draft = flow.ReadProgressSnapshot();
            Check(draft.Progress.bag.Length == 0 && draft.Progress.flag.Length == 0 && draft.Progress.collectedPickupIds.Length == 0,
                "new product run starts empty");
            draft.Progress.collectedPickupIds = new[] { "s4-probe-pickup-a", "s4-probe-pickup-b" };
            draft.Progress.bag = new[] { new WindwardBagItem { instanceId = "s4-probe-bag", typeId = 1 } };
            draft.Progress.flag = new[] { new WindwardFlagPlacement { instanceId = "s4-probe-flag", typeId = 4, layer = 0, x = .25f, y = .75f } };
            draft.Progress.deaths = 999; draft.Progress.challengeSeconds = 999999;
            string error;
            var stale = flow.ReadProgressSnapshot();
            Check(flow.TryCommitProgress(draft, out error), "nonempty product commit: " + error);
            var committed = flow.ReadProgressSnapshot();
            Check(ProductMatches(committed.Progress) && committed.Progress.deaths == flow.Clock.Deaths &&
                committed.Progress.challengeSeconds < 999999, "commit preserves clock authority");
            draft.Progress.bag[0].typeId = 5; draft.Progress.flag[0].x = .9f; draft.Progress.collectedPickupIds[0] = "changed";
            committed.Progress.flag[0].y = .1f;
            Check(ProductMatches(flow.ReadProgressSnapshot().Progress), "input and output nested copies cannot mutate committed content");
            Check(!flow.TryCommitProgress(stale, out error) && !string.IsNullOrEmpty(error), "stale revision rejected");
            var invalid = flow.ReadProgressSnapshot(); invalid.Progress.bag[0].instanceId = invalid.Progress.flag[0].instanceId;
            Check(!flow.TryCommitProgress(invalid, out error) && ProductMatches(flow.ReadProgressSnapshot().Progress),
                "duplicate ownership rejected without partial publish");
            invalid = flow.ReadProgressSnapshot(); invalid.Progress.collectedPickupIds = Array.Empty<string>();
            Check(!flow.TryCommitProgress(invalid, out error) && ProductMatches(flow.ReadProgressSnapshot().Progress),
                "collected achievement removal rejected");
            invalid = flow.ReadProgressSnapshot(); invalid.Progress.flag = null;
            Check(!flow.TryCommitProgress(invalid, out error) && ProductMatches(flow.ReadProgressSnapshot().Progress),
                "null content rejected without partial publish");

            // Failure is deliberately limited to this new nonempty payload; do not rerun lifecycle suite.
            var data = PlayerDataModule.Instance; var ticket = data.BeginDrain();
            try
            {
                await data.DrainAsync(ticket);
                Check(!await flow.SaveAsync() && ProductMatches(flow.ReadProgressSnapshot().Progress),
                    "rejected disk write retains newly committed product content");
            }
            finally { Check(data.ResumeRequests(ticket), "resume product save service"); }
            Check((await flow.ReadAsync()).Project.bag.Length == 0, "failed product write leaves prior disk payload intact");
            Check(await flow.SaveAsync(), "retry saves nonempty content through existing checkpoint service");
            var saved = await flow.ReadAsync();
            Check(ProductMatches(saved.Project), "disk read contains all nonempty arrays and placement values");
            saved.Project.bag[0].typeId = 6;
            Check(ProductMatches(flow.ReadProgressSnapshot().Progress), "disk read object cannot mutate live product content");
            var beforeExit = flow.ReadProgressSnapshot();
            var exit = flow.SaveAndReturnAsync();
            Check(!flow.TryCommitProgress(beforeExit, out error), "exit transition rejects product commit");
            Check(await exit, "product save and return");
            Check(!flow.TryCommitProgress(beforeExit, out error), "released session rejects product commit");
            Check(await flow.ContinueAsync(_levelA), "continue restores nonempty product content");
            Check(ProductMatches(flow.ReadProgressSnapshot().Progress), "restored content matches atomic commit");
            Check(!flow.TryCommitProgress(beforeExit, out error), "previous session snapshot rejected after same-run continue");
            Check(await flow.SaveAndReturnAsync(), "leave product evidence store ready for new Play resume");
            Check(_errors.Count == 0, "no product runtime errors");
        }
    }
}
#endif
