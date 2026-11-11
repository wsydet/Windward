using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Game.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        public static void LaunchPresentation()
        {
            SessionState.SetBool("Windward.S2.Presentation", true);
            SessionState.SetBool("Windward.S2.PresentationReport", true);
            Launch();
        }

        private static AudioSource FlagSource(WindwardFlagSession session) =>
            GameLauncher.Instance.AudioHost.GetComponents<AudioSource>().FirstOrDefault(s => s.clip == session.Tuning.Sound);

        private static async UniTask VerifyPresentation()
        {
            string only = SessionState.GetString("Windward.S2.PresentationOnly", "");
            SessionState.EraseString("Windward.S2.PresentationOnly");
            foreach (bool air in new[] { false, true })
            foreach (int direction in new[] { 1, -1 })
            {
                string label = (air ? "air" : "ground") + " facing=" + direction;
                if (only.Length > 0 && !only.Split(',').Contains(label)) continue;
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/GameResource/Player/Windward/S2/Windward" + (air ? "Air" : "Ground") + "Flag.anim"));
                var binding = AnimationUtility.GetObjectReferenceCurveBindings(clip).Single(b => b.propertyName == "m_Sprite");
                var frames = AnimationUtility.GetObjectReferenceCurve(clip, binding);
                Check(frames.Length == (air ? 3 : 7) && !clip.isLooping && clip.events.Length == 0, "clip frames/nonloop/no gameplay events " + label);
                var player = await Enter();
                var session = player.GetComponent<WindwardFlagActor>().Session;
                var view = player.GetComponentInChildren<PlayerAnimationView>();
                await Press(direction > 0 ? Key.D : Key.A);
                if (air) { await Press(Key.Space); await UniTask.Delay(70); }
                var seen = new List<string>();
                Keys(Key.J);
                bool played = false, entered = false;
                float maximumFrame = 0;
                double deadline = Time.realtimeSinceStartupAsDouble + 3;
                while (Time.realtimeSinceStartupAsDouble < deadline)
                {
                    await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
                    maximumFrame = Mathf.Max(maximumFrame, Time.unscaledDeltaTime);
                    if (!entered)
                    {
                        if (!session.InAction) continue;
                        entered = true; Keys();
                    }
                    string sprite = view.Sprite.sprite == null ? "null" : view.Sprite.sprite.name;
                    if (seen.Count == 0 || seen[seen.Count - 1] != sprite)
                    { seen.Add(sprite); Evidence.Add("OBS " + label + " elapsed=" + session.ActionElapsed.ToString("F4") + " sprite=" + sprite); }
                    var source = FlagSource(session);
                    if (!played && source && source.isPlaying)
                    {
                        played = true;
                        Check(!source.loop && source.spatialBlend == 0 && source.volume > 0, "owned nonzero-volume 2D one-shot source " + label);
                    }
                    if (!session.InAction) break;
                }
                Evidence.Add("OBS " + label + " maximumRenderFrameMs=" + (maximumFrame*1000).ToString("F3"));
                Check(!session.InAction && played && session.SoundCount == 1, "normal completion and actual audio playback " + label);
                var expected = frames.Select(f => f.value.name).ToArray();
                Check(expected.All(seen.Contains), "all rendered animation frames " + label + " observed=" + string.Join(",", seen));
                await Wait(() => FlagSource(session) == null, "natural audio release", 5);
                Check(true, "natural audio source released " + label);
                await Leave(player, session.SelfField);
            }

            if (only.Length > 0 && !only.Split(',').Contains("pause")) return;

            var pausedPlayer = await Enter();
            var pausedSession = pausedPlayer.GetComponent<WindwardFlagActor>().Session;
            var pausedView = pausedPlayer.GetComponentInChildren<PlayerAnimationView>();
            await Press(Key.J);
            await Wait(() => FlagSource(pausedSession) != null && FlagSource(pausedSession).isPlaying, "source started for pause");
            var audio = FlagSource(pausedSession);
            Check(EmberModuleCollector.Instance.TryGetModule<PlayerModule>(out var module), "pause module available");
            using (module.Pause())
            {
                await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
                int sample = audio.timeSamples; var sprite = pausedView.Sprite.sprite;
                float elapsed = pausedSession.ActionElapsed;
                await UniTask.Delay(250, ignoreTimeScale: true);
                Check(audio && !audio.isPlaying && audio.timeSamples == sample, "pause freezes owned audio sample");
                Check(pausedView.Sprite.sprite == sprite && pausedSession.ActionElapsed == elapsed, "pause freezes sprite and action time");
            }
            await Wait(() => audio && audio.isPlaying, "resume audio");
            Check(true, "audio resumes after pause");
            // 无声测试源只检测生命周期隔离，不增加产品声音。
            var probeClip = AudioClip.Create("S2 unrelated lifecycle probe", 44100 * 3, 1, 44100, false);
            var probe = GameLauncher.Instance.AudioHost.AddComponent<AudioSource>();
            try
            {
                probe.clip = probeClip; probe.volume = 0; probe.Play();
                pausedPlayer.Context.Health.Restore(0);
                await Wait(() => FlagSource(pausedSession) == null && !pausedSession.InAction, "death releases audio and commits FSM exit");
                Check(!pausedSession.InAction, "death interrupts animation action and owned sound");
                Check(probe && probe.isPlaying, "death does not stop unrelated audio source");
            }
            finally { UnityEngine.Object.Destroy(probe); UnityEngine.Object.Destroy(probeClip); }
            await Leave(pausedPlayer, pausedSession.SelfField);
        }
    }
}
