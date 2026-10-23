#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.UI;
using Ember.UIExtension;
using Game.Entity;
using Game.Player;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game.WindwardFlow
{
    public sealed partial class WindwardS4AcceptanceRunner
    {
        private EUITransitionBlock CurtainBlock() => UnityEngine.Object.FindObjectsByType<EUITransitionBlock>()
            .Single(b => b.HasActiveBlocks);
        private async UniTask PauseCurtain(WindwardLife life, string label)
        {
            var flow = WindwardFlowModule.Instance;
            var block = CurtainBlock();
            var images = block.GetComponentsInChildren<RawImage>();
            Vector2[] positions;
            var phase = life.DeathCurtain.State;
            flow.SetUserPaused(true);
            using (PlayerModule.Instance.Pause())
            {
                // Reveal changes pool ordering on its first layout; sample after that paused render frame.
                await UniTask.NextFrame(this.GetCancellationTokenOnDestroy());
                await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate, this.GetCancellationTokenOnDestroy());
                positions = images.Select(i => i.rectTransform.anchoredPosition).ToArray();
                double clock = flow.Clock.Seconds;
                float death = life.DeathElapsed, rebirth = life.RebirthElapsed;
                await UniTask.Delay(180, ignoreTimeScale: true, cancellationToken: this.GetCancellationTokenOnDestroy());
                Check(life.DeathCurtain.IsPaused && life.DeathCurtain.State == phase &&
                    images.Select((im, i) => Vector2.Distance(im.rectTransform.anchoredPosition, positions[i]) < .01f).All(x => x), label + " pauses owned curtain geometry after phase layout; state=" + phase + "->" + life.DeathCurtain.State + "; maxDelta=" + images.Select((im, i) => Vector2.Distance(im.rectTransform.anchoredPosition, positions[i])).Max());
                Check(Math.Abs(flow.Clock.Seconds - clock) < .02 && Mathf.Approximately(death, life.DeathElapsed) && Mathf.Approximately(rebirth, life.RebirthElapsed), label + " freezes user clock and life cadence: clock=" + clock + "->" + flow.Clock.Seconds + "; death=" + death + "->" + life.DeathElapsed + "; rebirth=" + rebirth + "->" + life.RebirthElapsed);
            }
            flow.SetUserPaused(false);
        }
        private async UniTask CurtainAcceptance()
        {
            var flow = WindwardFlowModule.Instance;
            var level = UnityEditor.AssetDatabase.LoadAssetAtPath<WindwardLevel>("Assets/Game/Levels/Windward/prologueLevel.asset");
            Check(await flow.StartNewAsync(level), "formal prologue entry with configured automatic Loading");
            var player = PlayerModule.Instance.Controller;
            var life = flow.Active;
            await Wait(() => player.Context.JumpWindow.HasGroundSupport, "curtain entry landing");
            var scene = player.gameObject.scene;
            int unloads = 0;
            UnityEngine.Events.UnityAction<Scene> unloaded = s => { if (s.handle == scene.handle) unloads++; };
            SceneManager.sceneUnloaded += unloaded;
            var trap = Find<EntityContactTrap>(scene);
            Vector3 trapOrigin = trap.transform.position;
            try
            {
                Place(player, player.Context.Motor.Position + Vector2.right * 5);
                life.RefreshRegion();
                Check(flow.Clock.Region == WindwardRegionKind.Challenge, "arranged challenge death uses real region");
                double before = flow.Clock.Seconds; int deaths = flow.Clock.Deaths;
                trap.transform.position = player.Context.Motor.Position; Physics2D.SyncTransforms();
                await Wait(() => life.IsDying, "real contact death");
                trap.transform.position = trapOrigin; Physics2D.SyncTransforms();
                await Wait(() => life.DeathCurtain != null && UnityEngine.Object.FindObjectsByType<EUITransitionBlock>().Any(b => b.HasActiveBlocks), "curtain begins after death lead-in");
                Check(life.DeathElapsed >= .5333333f && flow.Clock.Seconds > before && life.DeathSounds == 1 && life.DeathImpulses == 1, "death lead-in, challenge timer, sound and impulse retained");
                Check(UnityEngine.Object.FindObjectsByType<EUITransitionBlock>().Count(b => b.HasActiveBlocks) == 1 && life.Presentation == null,
                    "one framework curtain and no legacy death page");
                await PauseCurtain(life, "cover");
                var block = CurtainBlock();
                Check(!block.transform.root.GetComponentsInChildren<Transform>(true).Any(t =>
                    (t.name == "m_Img_ProgressBar" || t.name == "m_Txt_ProgressNum") && t.gameObject.activeInHierarchy), "no progress bar or percent");
                ScreenCapture.CaptureScreenshot(Path.ChangeExtension(_report, ".cover.png"));
                await Wait(() => life.IsRebirthing && !life.IsWorldRecovery && !life.Recovery.IsBlocked, "external curtain permits internal recovery completion");
                Check(life.DeathCurtain.State == EUICurtainState.Covered && life.DeathElapsed >= 1.3333333f && Time.timeScale == 1,
                    "covered through placement; internal pause released without deadlock");
                Check(unloads == 0 && player.gameObject.scene.handle == scene.handle, "same scene retained during recovery");
                await Wait(() => life.DeathCurtain.State == EUICurtainState.Revealing, "rebirth reveal permission");
                Check(life.RebirthElapsed >= .2f && life.RebirthElapsed < .5f, "reveal starts during hidden rebirth hold");
                await PauseCurtain(life, "reveal");
                ScreenCapture.CaptureScreenshot(Path.ChangeExtension(_report, ".reveal.png"));
                await Wait(() => life.CompletedRecoveries == 1 && life.DeathCurtain == null, "curtain and rebirth complete");
                Check(life.RebirthElapsed >= WindwardRebirthState.Duration && life.RebirthSounds == 1 && flow.Clock.Deaths == deaths + 1 && life.LastError == null,
                    "owned rebirth duration, sound, single death and successful release");
                await Wait(() => player.Context.JumpWindow.HasGroundSupport, "post-curtain landing");
                double safe = flow.Clock.Seconds;
                await UniTask.Delay(180, ignoreTimeScale: true);
                Check(flow.Clock.Region == WindwardRegionKind.Safe && Math.Abs(flow.Clock.Seconds-safe)<.02, "restored safe entry remains untimed");
                // New boundary: session release while a death curtain is entering.
                trap.transform.position = player.Context.Motor.Position; Physics2D.SyncTransforms();
                await Wait(() => life.DeathCurtain != null, "second death curtain before release");
                trap.transform.position = trapOrigin; Physics2D.SyncTransforms();
                var owned = life.DeathCurtain;
                life.ReleaseSession();
                Check(owned.State == EUICurtainState.Released && life.DeathCurtain == null, "session cancellation releases only its curtain");
                var forest = UnityEditor.AssetDatabase.LoadAssetAtPath<WindwardLevel>("Assets/Game/Levels/Windward/forestLevel.asset");
                Check(await flow.EnterAsync(forest), "ordinary scene Loading still works after death curtain cancellation");
                Check(flow.Active != null && flow.Active != life && Time.timeScale == 1, "new level owns active player without pause leak");
                Check(_errors.Count == 0, "no incremental curtain runtime errors");
            }
            finally
            {
                SceneManager.sceneUnloaded -= unloaded;
                flow.SetUserPaused(false);
                if (trap != null) { trap.transform.position = trapOrigin; Physics2D.SyncTransforms(); }
            }
        }
    }
}
#endif

