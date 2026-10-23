using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Ember.Core.Fsm;
using Game.Player;
using Game.WindwardWind;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        private static void RejectCapture(PlayerController player, string expected, string label)
        {
            string message = null;
            try { player.Capture("WindwardFlagWhitebox"); }
            catch (InvalidOperationException error) { message = error.Message; }
            Check(message != null && message.Contains(expected), label);
        }

        private static async UniTask VerifyLifeImpulseAndCapture()
        {
            // 全部从正式入口创建，使用实际项目叶状态与真实键盘；不直接构造 FSM。
            foreach (int direction in new[] { 1, -1 })
            {
                var player = await Enter();
                var actor = player.GetComponent<WindwardFlagActor>();
                var session = actor.Session;
                Check(player.Context.Health != null, "S2 explicit life configuration installed");
                Check(player.Capture("WindwardFlagWhitebox").Life.Health > 0, "stable snapshot accepted before wave");
                await Press(direction > 0 ? Key.D : Key.A);
                await Press(Key.J); await Wait(() => session.InAction, "boundary wave entered");
                RejectCapture(player, "项目动作", "active wave rejects instantaneous snapshot");
                var oldLease = session.CurrentAction;
                await Wait(() => session.ImpulseCount == 1, "CM3 impulse emitted");
                Check(session.LastImpulseVelocity == new Vector3(direction * .5f, 0, 0), "CM3 request follows facing " + direction);
                var camera = player.gameObject.scene.GetRootGameObjects()
                    .SelectMany(g => g.GetComponentsInChildren<CinemachineCamera>(true)).Single();
                var listener = camera.GetComponent<CinemachineImpulseListener>();
                Check(listener != null && listener.enabled && listener.ChannelMask == 1 && !listener.UseCameraSpace,
                    "CM3 listener uses world direction and matching channel");
                Vector3 signal = Vector3.zero; Quaternion rotation;
                await Wait(() => CinemachineImpulseManager.Instance.GetImpulseAt(player.transform.position, true, 1, out signal, out rotation)
                    && Mathf.Abs(signal.x) > .00001f, "nonzero CM3 signal");
                Check(Mathf.Abs(signal.y) < .00001f, "CM3 horizontal impulse has no vertical component");
                await Wait(() => Mathf.Abs(camera.State.PositionCorrection.x) > .00001f, "actual camera receives impulse");
                Evidence.Add("OBS facing=" + direction + " CM3 signal=" + signal + " camera correction=" + camera.State.PositionCorrection);
                await Wait(() => session.ActionElapsed >= .30f, "snapshot tail window");
                RejectCapture(player, "项目动作", "controllable tail still rejects instantaneous snapshot");
                await Wait(() => !session.InAction, "wave completes before owner test");
                var wind = session.SelfField; wind.Weaken();
                await Press(Key.J); await Wait(() => session.InAction, "new action owner entered");
                var currentLease = session.CurrentAction;
                oldLease.Dispose();
                Check(!oldLease.SetHorizontal(100) && !oldLease.Release(PlayerActionChannels.All), "stale lease cannot write or release");
                Check(currentLease.IsActive && session.InAction, "new action survives stale lease disposal");
                await Wait(() => session.GeneratedCount == 2, "new wind before death");
                var oldField = session.SelfField;
                Check(EmberModuleCollector.Instance.TryGetModule<PlayerModule>(out var module), "module available for death recovery");
                int deaths = 0;
                Action<PlayerController> onDeath = p => { if (p == player) deaths++; };
                module.DeathAwaitingConfirmation += onDeath;
                try
                {
                    // 公共生命入口模拟致死结果；危险区/伤害接收者组合留到 S4。
                    player.Context.Health.Restore(0);
                    await Wait(() => player.CurrentStateId == "life.dead" && deaths == 1, "death committed once");
                    Check(session.LastEnd == PlayerActionEndReason.Death && !currentLease.IsActive, "death interrupts FlagWave with Death reason");
                    Check(oldField == null || !oldField.IsAlive, "death removes self wind");
                    Check(player.GetComponent<WindwardWindReceiver>().ContactCount == 0, "death clears contacts");
                    RejectCapture(player, "死亡", "dead player rejects instantaneous snapshot");
                    player.Context.Health.Restore(0); await UniTask.Delay(80);
                    Check(deaths == 1, "repeated zero health does not recommit death");
                    var result = await module.Recover(GameLauncher.Instance.Fsm).Completion;
                    Check(result.Status == EmberTransitionStatus.Completed, "formal in-place death recovery completes");
                    player = module.Controller; var restored = player.GetComponent<WindwardFlagActor>().Session;
                    Check(!ReferenceEquals(session, restored) && player.Context.Health.Current > 0, "recovery installs fresh project session and health");
                    await Wait(() => player.Context.JumpWindow.HasGroundSupport, "recovered ground support");
                    Check(!restored.InAction && restored.SelfField == null && restored.GeneratedCount == 0, "recovery does not restore transient action or wind");
                    Check(player.Capture("WindwardFlagWhitebox").Life.Health > 0, "snapshot accepted again after recovery");
                    await Press(Key.J); await Wait(() => restored.InAction, "wave after recovery");
                    session.Dispose(); currentLease.Dispose();
                    Check(restored.CurrentAction.IsActive && ReferenceEquals(actor.Session, restored), "old session and lease cannot release recovered owner");
                    await Wait(() => !restored.InAction, "recovered action finishes");
                    if (restored.SelfField != null) restored.SelfField.Expire();
                    var external = Field(restored, player, 1, true);
                    await Wait(() => player.GetComponent<WindwardWindReceiver>().ContactCount == 1, "external field touches restored host");
                    RejectCapture(player, "外部运动", "active environmental wind rejects instantaneous snapshot");
                    external.Expire(); await UniTask.Yield();
                    Check(player.Capture("WindwardFlagWhitebox") != null, "removing final wind restores snapshot eligibility");
                    await Leave(player, restored.SelfField);
                }
                finally { module.DeathAwaitingConfirmation -= onDeath; }
            }
        }
    }
}
