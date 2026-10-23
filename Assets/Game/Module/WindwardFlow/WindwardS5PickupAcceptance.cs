#if UNITY_EDITOR
using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using Game.Module;
using Game.Player;
using Game.WindwardStickers;
using UnityEngine;

namespace Game.WindwardFlow
{
    public sealed partial class WindwardS4AcceptanceRunner
    {
        private const string PICKUP_ID = "prologue-sticker-13";
        private static bool OneFormalSticker(WindwardProgress progress) =>
            progress.collectedPickupIds.SequenceEqual(new[] { PICKUP_ID }) && progress.bag.Length == 1 &&
            progress.bag[0].instanceId == "pickup:" + PICKUP_ID && progress.bag[0].typeId == 13 && progress.flag.Length == 0;
        private async UniTask StickerPickupAcceptance()
        {
            var flow = WindwardFlowModule.Instance;
            var level = UnityEditor.AssetDatabase.LoadAssetAtPath<WindwardLevel>("Assets/Game/Levels/Windward/prologueLevel.asset");
            if (UnityEditor.SessionState.GetBool("WindwardS4.ResumeOnly", false))
            {
                Check(flow.Active == null && flow.RunId == null && !PlayerModule.Instance.HasSession, "fresh Play has no in-memory run");
                var disk = await flow.ReadAsync();
                Check(disk.LevelId == "prologue" && OneFormalSticker(disk.Project), "existing slot restores formal pickup identity and one bag instance");
                Vector2 committed = new Vector2(float.NaN, float.NaN);
                Action<PlayerController> observe = p => committed = p.Context.Motor.Position;
                PlayerModule.Instance.SessionCommitted += observe;
                try { Check(await flow.ContinueAsync(level), "continue formal prologue through existing S4 flow"); }
                finally { PlayerModule.Instance.SessionCommitted -= observe; }
                Check(Vector2.Distance(committed, disk.Checkpoint.Player.Position) < .02f && flow.RunId == disk.RunId,
                    "same saved run commits at checkpoint, not pickup: " + committed);
                var resumed = PlayerModule.Instance.Controller;
                var sourceCheckpoint = resumed.gameObject.scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<WindwardCheckpoint>(true))
                    .SingleOrDefault(c => c.CheckpointId == disk.Checkpoint.CheckpointId);
                Check(sourceCheckpoint != null && sourceCheckpoint.RecoveryPosition == disk.Checkpoint.Player.Position,
                    "stored checkpoint matches original authored checkpoint: " + disk.Checkpoint.CheckpointId + "; position=" + disk.Checkpoint.Player.Position);
                var restored = Find<WindwardStickerPickup>(resumed.gameObject.scene);
                await Wait(() => restored.Ready && resumed.Context.JumpWindow.HasGroundSupport, "resumed pickup reconcile and checkpoint landing");
                Check(restored.Collected && !restored.GetComponent<Collider2D>().enabled && !restored.GetComponent<SpriteRenderer>().enabled && restored.Commits == 0,
                    "collected world pickup hidden before interaction without granting again");
                Check(resumed.IsRunning && resumed.Context.Health.Current > 0 && OneFormalSticker(flow.ReadProgressSnapshot().Progress),
                    "landing restores control and exact formal bag data");
                int saves = flow.SuccessfulSaves;
                Check(!restored.TryCollect(flow.Active) && flow.SuccessfulSaves == saves && OneFormalSticker(flow.ReadProgressSnapshot().Progress),
                    "restored pickup rejects duplicate grant and duplicate save");
                Check(await flow.SaveAndReturnAsync(), "continued formal pickup progress saves and exits");
                Check(_errors.Count == 0, "no new-Play pickup errors");
                return;
            }
            Check(await flow.StartNewAsync(level), "formal prologue entry with fresh isolated slot");
            var player = PlayerModule.Instance.Controller;
            var pickup = Find<WindwardStickerPickup>(player.gameObject.scene);
            await Wait(() => pickup.Ready && player.Context.JumpWindow.HasGroundSupport, "formal pickup readiness and entry landing");
            var empty = flow.ReadProgressSnapshot().Progress;
            Check(empty.bag.Length == 0 && empty.flag.Length == 0 && empty.collectedPickupIds.Length == 0, "new run starts without gifted items");
            Check(pickup.PickupId == PICKUP_ID && pickup.transform.position == new Vector3(131, 6.75f, 0) &&
                pickup.GetComponent<BoxCollider2D>().size == new Vector2(2, 2) && pickup.GetComponent<Collider2D>().isTrigger,
                "one formal source pickup retains world origin and 2x2 trigger");
            var catalog = UnityEditor.AssetDatabase.LoadAssetAtPath<WindwardStickerCatalog>("Assets/GameResource/Resources/Config/WindwardStickers/Content.asset");
            catalog.Validate();
            Check(catalog.DefinitionCount == 13 && catalog.PickupCount == 11 &&
                !catalog.TryResolve("unknown", out _, out _, out _), "catalog keeps 13 definitions and 11 stable IDs; unknown lookup rejected");
            Check(!pickup.TryCollect(null) && !pickup.Collected, "non-player contact cannot grant");
            var baseline = flow.Active.Recovery.Checkpoint;
            int deaths = flow.Clock.Deaths;
            var data = PlayerDataModule.Instance;
            var drain = data.BeginDrain();
            try
            {
                await data.DrainAsync(drain);
                // Only arrange the player for contact; this is not an original-route reachability claim.
                Place(player, pickup.transform.position);
                await Wait(() => pickup.Collected && !pickup.Saving, "actual trigger contact commits then observes rejected save");
                Place(player, baseline.Player.Position);
                Check(!pickup.LastSaveSucceeded && !string.IsNullOrEmpty(pickup.LastError) && OneFormalSticker(flow.ReadProgressSnapshot().Progress),
                    "failed automatic save retains atomically committed pickup and bag");
                Check(pickup.Commits == 1 && !pickup.TryCollect(flow.Active) && !pickup.GetComponent<Collider2D>().enabled &&
                    !pickup.GetComponent<SpriteRenderer>().enabled, "duplicate contacts are idempotent and world pickup is hidden");
            }
            finally { Check(data.ResumeRequests(drain), "resume isolated save service"); }
            Check((await flow.ReadAsync()).Project.collectedPickupIds.Length == 0, "rejected pickup write preserves previous disk record");
            Check(await pickup.SaveCommittedAsync(), "retry saves committed formal pickup without another grant");
            var saved = await flow.ReadAsync();
            Check(OneFormalSticker(saved.Project) && pickup.Commits == 1, "single-slot read contains exactly one correct item after retry");
            var latestBaseline = flow.Active.Recovery.Checkpoint; // Returning to the entry area may legitimately activate its original checkpoint.
            Check(saved.Checkpoint.CheckpointId == latestBaseline.CheckpointId && saved.Checkpoint.Player.Position == latestBaseline.Player.Position &&
                Vector2.Distance(saved.Checkpoint.Player.Position, pickup.transform.position) > 10, "pickup save keeps legal checkpoint baseline, not current airborne contact pose");
            await Wait(() => player.Context.JumpWindow.HasGroundSupport, "return to baseline landing");
            Check(flow.Clock.Deaths == deaths && player.IsRunning, "arranged pickup contact did not enter death or alter control");
            Check(await flow.SaveAndReturnAsync(), "formal pickup evidence store ready for separate new Play resume");
            Check(_errors.Count == 0, "no formal pickup runtime errors");
        }
    }
}
#endif
