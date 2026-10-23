#if UNITY_EDITOR
using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using Game.Entity;
using Game.Player;
using Game.WindwardPlayer;
using Game.WindwardWind;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.WindwardFlow
{
    public sealed partial class WindwardS4AcceptanceRunner
    {
        private async UniTask WorldPolicy()
        {
            var flow = WindwardFlowModule.Instance;
            Check(await flow.StartNewAsync(_levelB), "world policy formal cloud entry");
            var player = PlayerModule.Instance.Controller; var life = flow.Active;
            var cloud = Find<WindwardCarrierPresentation>(player.gameObject.scene);
            var motion = cloud.GetComponent<WindwardCarrierMotion>();
            Check(motion.Kind == WindwardCarrierKind.Cloud && !motion.CloudStarted, "source cloud initially unstarted");
            var cp = Find<WindwardCheckpoint>(player.gameObject.scene);
            Place(player, cp.RecoveryPosition);
            await Wait(() => player.Context.JumpWindow.HasGroundSupport && life.Recovery.Checkpoint.CheckpointId == cp.CheckpointId, "cloud policy checkpoint");
            var trap = Find<EntityContactTrap>(player.gameObject.scene);
            trap.transform.position = player.Context.Motor.Position; Physics2D.SyncTransforms();
            await Wait(() => life.IsDying, "idle cloud death");
            trap.transform.position = new Vector2(-600, 0);
            await Wait(() => life.CompletedRecoveries == 1, "idle cloud recovery");
            Check(cloud.DeathReturnRequests == 0 && cloud.ReturnCount == 0 && !motion.Returning,
                "unstarted cloud retains original idle state through death");
            var windObject = new GameObject("S4WorldPolicyWind");
            SceneManager.MoveGameObjectToScene(windObject, player.gameObject.scene);
            windObject.transform.position = motion.Support.Body.position;
            var box = windObject.AddComponent<BoxCollider2D>(); box.isTrigger = true; box.size = Vector2.one * 8;
            var wind = windObject.AddComponent<WindwardWindField>(); wind.Initialize(1, 1);
            Physics2D.SyncTransforms();
            await Wait(() => motion.CloudStarted, "real wind starts source cloud");
            wind.Expire();
            trap.transform.position = player.Context.Motor.Position; Physics2D.SyncTransforms();
            await Wait(() => life.IsDying, "started cloud death");
            trap.transform.position = new Vector2(-600, 0);
            Check(cloud.DeathReturnPending && !motion.Returning, "started cloud schedules delayed rather than immediate return");
            await UniTask.Delay(TimeSpan.FromSeconds(.2), cancellationToken: this.GetCancellationTokenOnDestroy());
            Check(!motion.Returning, "cloud remains moving before original half-second death delay");
            await Wait(() => motion.Returning, "cloud delayed return begins");
            Check(cloud.DeathReturnRequests == 1, "death observation schedules cloud return once");
            await Wait(() => cloud.ReturnCount == 1 && life.CompletedRecoveries == 2, "cloud animation return and player recovery");
            Check(Mathf.Abs(motion.Support.Body.position.x - cloud.Origin.x) < .05f && !motion.Returning && !motion.CloudStarted,
                "cloud original animation events restore origin and reusable state");
            Check(await flow.EnterAsync(_levelA), "world policy formal mantis entry");
            player = PlayerModule.Instance.Controller; life = flow.Active;
            var mantis = Find<WindwardCarrierPresentation>(player.gameObject.scene);
            motion = mantis.GetComponent<WindwardCarrierMotion>();
            Check(motion.Kind == WindwardCarrierKind.Mantis && !motion.Returning, "free mantis ready");
            cp = Find<WindwardCheckpoint>(player.gameObject.scene); Place(player, cp.RecoveryPosition);
            await Wait(() => player.Context.JumpWindow.HasGroundSupport, "mantis policy landing");
            trap = Find<EntityContactTrap>(player.gameObject.scene);
            trap.transform.position = player.Context.Motor.Position; Physics2D.SyncTransforms();
            await Wait(() => life.IsDying, "mantis death");
            trap.transform.position = new Vector2(-600, 0);
            Check(motion.Returning && !motion.Launch.IsLaunching && mantis.DeathReturnRequests == 1,
                "free mantis begins original return and releases launch on death");
            mantis.ObservePlayerDeath(true);
            Check(mantis.DeathReturnRequests == 1, "returning mantis rejects repeated death notification");
            await Wait(() => mantis.ReturnCount >= 1 && life.CompletedRecoveries == 1, "mantis source animation completes");
            Check(await flow.SaveAndReturnAsync(), "world policy save and leave");
            Check(_errors.Count == 0, "no world policy runtime errors");
        }
    }
}
#endif

