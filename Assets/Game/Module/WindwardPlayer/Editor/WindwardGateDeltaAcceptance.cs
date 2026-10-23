using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Game.Entity;
using Game.Player;
using Game.WindwardWind;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        public static void LaunchGateDelta()
        {
            SessionState.SetBool("Windward.S2.NoCapture", true);
            SessionState.SetBool("Windward.S2.GateDelta", true);
            SessionState.SetBool("Windward.S2.GateDeltaReport", true);
            Launch();
        }

        private static async UniTask VerifyGateDelta(bool inputOnly = false)
        {
            var player = await Enter();
            var session = player.GetComponent<WindwardFlagActor>().Session;
            Keys(Key.J);
            await Wait(() => session.GeneratedCount == 1, "held flag generates first field");
            await Wait(() => !session.InAction && player.Context.JumpWindow.HasGroundSupport, "held flag lands");
            await Wait(() => session.SelfField == null || !session.SelfField.IsAlive, "held flag wind expires", 4);
            await UniTask.Delay(300);
            Check(session.GeneratedCount == 1 && session.SoundCount == 1 && !session.InAction, "G01 held J never repeats across landing and expiry");
            Keys(); await UniTask.Delay(60);
            await Press(Key.J); await Wait(() => session.GeneratedCount == 2, "new edge after held input");
            Check(true, "G01 release and new J edge still accepted");
            await Wait(() => !session.InAction && player.Context.JumpWindow.HasGroundSupport, "prepare input pause");
            Check(EmberModuleCollector.Instance.TryGetModule<PlayerModule>(out var module), "incremental pause module available");
            using (module.Pause())
            {
                Keys(Key.J); await UniTask.Delay(100, ignoreTimeScale: true);
                Keys(); await UniTask.Delay(100, ignoreTimeScale: true);
            }
            await UniTask.Delay(300);
            Check(session.GeneratedCount == 2 && !session.InAction, "G02 press entirely inside pause is not replayed on resume");
            await Leave(player, session.SelfField);
            if (inputOnly) return;

            player = await Enter(); session = player.GetComponent<WindwardFlagActor>().Session;
            var field = Field(session, player, 1, true);
            field.Weaken();
            Check(field.GetComponentsInChildren<AudioSource>(true).Length == 0, "G03 live wind hierarchy has no optional audio source");
            int audioBefore = GameLauncher.Instance.AudioHost.GetComponents<AudioSource>().Length;
            using (module.Pause())
            {
                float lifetime = field.Remaining;
                await UniTask.Delay(250, ignoreTimeScale: true);
                Check(field.Remaining == lifetime && field.IsAlive, "G03 whole-game pause freezes weak wind lifetime");
            }
            float before = field.Remaining;
            await UniTask.Delay(120);
            Check(field.Remaining < before, "G03 resumed world advances weak wind lifetime");
            field.Expire(); await UniTask.Yield();
            Check(GameLauncher.Instance.AudioHost.GetComponents<AudioSource>().Length == audioBefore, "G03 weaken and expire create no extra AudioHost source");
            await VerifyCompoundWindContact(player, session);
            await Leave(player, session.SelfField);

            foreach (string interruption in new[] { "launch-before", "launch-during", "disable-during", "exit-during" })
            {
                player = await Enter(); session = player.GetComponent<WindwardFlagActor>().Session;
                await Press(Key.J); await Wait(() => session.InAction, "incremental interruption entry " + interruption);
                if (interruption == "launch-before")
                {
                    Check(session.ActionElapsed < session.Tuning.GenerateTime && session.GeneratedCount == 0 && session.SoundCount == 0,
                        "G04 early launch test precedes wind and audio");
                }
                else await Wait(() => FlagSource(session) != null && FlagSource(session).isPlaying, "actual playing audio before " + interruption);
                var audio = FlagSource(session);
                var current = session.CurrentAction;
                if (interruption.StartsWith("launch"))
                {
                    var result = player.GetComponent<PlayerLaunchTarget2D>().TryLaunch(player.GetComponent<WindwardFlagActor>(),
                        new LaunchRequest2D("s2-gate-audio-interrupt", new Vector2(0, 1)));
                    Check(result == LaunchResult2D.Accepted, "G04 launch accepted " + interruption);
                }
                else if (interruption == "disable-during") player.enabled = false;
                else await Leave(player, session.SelfField);
                await UniTask.Delay(600);
                Check(audio == null || (!audio.isPlaying && audio.clip == null), "G04 interrupted owned sound is stopped and released " + interruption);
                Check(!current.IsActive && !session.InAction, "G04 interrupted action does not retain lease " + interruption);
                Check(session.GeneratedCount == (interruption == "launch-before" ? 0 : 1) && session.SoundCount == (interruption == "launch-before" ? 0 : 1),
                    "G04 no delayed generation or sound after interruption " + interruption);
                if (interruption != "exit-during") await Leave(player, session.SelfField);
            }
        }

        private static async UniTask VerifyCompoundWindContact(PlayerController player, WindwardFlagSession session)
        {
            var root = new GameObject("S2CompoundWindProbe");
            SceneManager.MoveGameObjectToScene(root, player.gameObject.scene);
            root.transform.position = new Vector3(100, 100);
            root.layer = player.gameObject.layer;
            var body = root.AddComponent<Rigidbody2D>(); body.bodyType = RigidbodyType2D.Kinematic;
            var receiver = root.AddComponent<WindwardWindReceiver>(); receiver.Bind(player.Context);
            var first = root.AddComponent<BoxCollider2D>(); first.size = Vector2.one;
            var child = new GameObject("SecondCollider"); child.layer = root.layer; child.transform.SetParent(root.transform, false);
            child.transform.localPosition = new Vector3(2, 0);
            var second = child.AddComponent<BoxCollider2D>(); second.size = Vector2.one;
            var wind = UnityEngine.Object.Instantiate(session.Tuning.Field, root.transform.position, Quaternion.identity);
            SceneManager.MoveGameObjectToScene(wind.gameObject, player.gameObject.scene);
            wind.Initialize(1, 10); wind.Weaken(); Physics2D.SyncTransforms();
            try
            {
                await Wait(() => receiver.ContactCount == 1, "compound probe contact");
                await UniTask.Delay(80);
                Check(receiver.Velocity == 5, "G05 two colliders on one receiver do not double wind");
                first.enabled = false;
                await UniTask.Delay(80);
                Check(receiver.ContactCount == 1 && receiver.Velocity == 5, "G05 removing one collider preserves other contact");
                child.transform.localPosition = new Vector3(20, 0); Physics2D.SyncTransforms();
                await Wait(() => receiver.ContactCount == 0, "last collider physically exits");
                Check(receiver.Velocity == 0, "G05 final physical exit clears wind");
                first.enabled = true; Physics2D.SyncTransforms();
                await Wait(() => receiver.ContactCount == 1, "compound collider reentry");
                UnityEngine.Object.Destroy(first);
                await Wait(() => receiver.ContactCount == 0, "destroyed collider pruned");
                Check(receiver.Velocity == 0, "G05 destroyed last collider leaves no stale source");
            }
            finally { wind.Expire(); UnityEngine.Object.Destroy(root); }
        }
    }
}
