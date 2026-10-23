using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Game.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        public static void LaunchShortEdge()
        {
            SessionState.SetBool("Windward.S2.NoCapture", true);
            SessionState.SetBool("Windward.S2.CameraRetest", true);
            SessionState.SetBool("Windward.S2.ShortEdge", true);
            SessionState.SetBool("Windward.S2.ShortEdgeReport", true);
            Launch();
        }

        private static void SaveShortTrace(PlayerController player, string name)
        {
            name = RegressionTraceName(name);
            var rows = new List<string> { "time\tx\ty\tvx\tvy\tgravity\tbuffer\tcoyote\tstate" };
            var trace = player.Context.MotionTrace;
            for (int i = 0; i < trace.Count; i++)
            {
                var s = trace[i];
                rows.Add(FormattableString.Invariant($"{s.Time:F4}\t{s.Position.x:F5}\t{s.Position.y:F5}\t{s.Velocity.x:F5}\t{s.Velocity.y:F5}\t{s.Gravity:F4}\t{s.Buffer:F5}\t{s.Coyote:F5}\t{s.State}"));
            }
            Directory.CreateDirectory("docs/implementation/evidence/short-edge");
            File.WriteAllLines("docs/implementation/evidence/short-edge/" + name + ".tsv", rows);
        }

        private static async UniTask VerifyShortWallAndEdge()
        {
            int rate = Application.targetFrameRate, vsync = QualitySettings.vSyncCount;
            float fixedStep = Time.fixedDeltaTime;
            try
            {
                QualitySettings.vSyncCount = 0;
                foreach (int target in new[] { 120, 240 })
                {
                    Application.targetFrameRate = target;
                    foreach (int holdMs in new[] { 40, 80, 160 })
                        await ShortWallCase(target, holdMs, true);
                    await ShortWallCase(target, 40, false);
                    foreach (int mode in new[] { 0, 1, 2 }) await EdgeFlagCase(target, mode);
                    Check(Time.fixedDeltaTime == fixedStep, "physics fixed step unchanged at target=" + target);
                }
            }
            finally { Keys(); Application.targetFrameRate = rate; QualitySettings.vSyncCount = vsync; }
        }

        private static async UniTask ShortWallCase(int target, int holdMs, bool toward)
        {
            string label = "wall-" + target + "-" + holdMs + (toward ? "-toward" : "-neutral");
            var player = await Enter();
            var wall = Obstacle(player, "S2ShortWall", new Vector2(-10, 5), new Vector2(1, 10));
            Physics2D.SyncTransforms();
            try
            {
                Keys(Key.A, Key.Space);
                await Wait(() => player.CurrentStateId == "wall-slide", "reach left test wall " + label);
                Keys(Key.A); await UniTask.Delay(30);
                Check(!player.Context.JumpWindow.HasGroundSupport, "wall test is airborne " + label);
                double beginTrace = player.Context.MotionTrace.Time;
                double press = -1, release = -1;
                Action observe = () =>
                {
                    if (_keyboard.spaceKey.isPressed && press < 0) press = Time.realtimeSinceStartupAsDouble;
                    if (!_keyboard.spaceKey.isPressed && press >= 0 && release < 0) release = Time.realtimeSinceStartupAsDouble;
                };
                InputSystem.onAfterUpdate += observe;
                float frameSum = 0, maxDt = 0; int count = 0;
                try
                {
                    Keys(toward ? new[] { Key.A, Key.Space } : new[] { Key.Space });
                    await Wait(() => press >= 0, "queued input event processed " + label);
                    await UniTask.Delay(holdMs);
                    Keys(toward ? new[] { Key.A } : Array.Empty<Key>());
                    await Wait(() => release >= 0, "release event processed " + label);
                    double until = Time.realtimeSinceStartupAsDouble + .65;
                    while (Time.realtimeSinceStartupAsDouble < until)
                    {
                        await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
                        frameSum += Time.unscaledDeltaTime; maxDt = Mathf.Max(maxDt, Time.unscaledDeltaTime); count++;
                    }
                }
                finally { InputSystem.onAfterUpdate -= observe; Keys(); }
                var trace = player.Context.MotionTrace;
                var samples = Enumerable.Range(0, trace.Count).Select(i => trace[i]).Where(s => s.Time >= beginTrace).ToArray();
                int entries = samples.Select((s, i) => s.State == "wall-jump" && (i == 0 || samples[i-1].State != "wall-jump") ? 1 : 0).Sum();
                Evidence.Add(FormattableString.Invariant($"OBS {label} requestedMs={holdMs} actualMs={(release-press)*1000:F2} measuredFPS={count/frameSum:F2} maxFrameMs={maxDt*1000:F2} entries={entries} peakY={samples.Max(s=>s.Position.y):F4} last={player.CurrentStateId} position={player.transform.position}"));
                Check(entries == 1, "one real wall jump for one short press " + label);
                Check(samples.Any(s => s.State == "wall-jump" && s.Velocity.x > 0 && s.Velocity.y > 0), "short press commits outward upward velocity " + label);
                Check(samples.All(s => s.Position.x >= -9.05f), "short wall jump never penetrates wall " + label);
                Check(!player.GetComponent<WindwardFlagActor>().Session.InAction, "wall test has no stale flag owner " + label);
                wall.gameObject.SetActive(false);
                Keys(Key.D); await UniTask.Delay(100);
                Check(player.Context.Motor.Velocity.x > 0, "input recovers after short wall jump " + label); Keys();
            }
            finally { SaveShortTrace(player, label); wall.gameObject.SetActive(false); }
            await Leave(player, player.GetComponent<WindwardFlagActor>().Session.SelfField);
        }

        private static async UniTask EdgeFlagCase(int target, int mode)
        {
            string label = "edge-" + target + "-" + mode;
            var player = await Enter();
            var session = player.GetComponent<WindwardFlagActor>().Session;
            try
            {
                Keys(Key.D); await Wait(() => player.transform.position.x >= (mode == 2 ? .25f : -1.1f), "edge approach " + label); Keys();
                if (mode == 2)
                {
                    // 利用正式准备期改向，避免额外行走把极窄边缘起点拉回平台内。
                    Keys(Key.A, Key.J);
                    await Wait(() => session.InAction && session.ActionElapsed >= .04f, "edge preparation captures left direction " + label);
                    Keys();
                }
                else { await Press(Key.A); await Press(Key.J); }
                await Wait(() => session.InAction, "edge flag entered " + label);
                Check(player.CurrentStateId == "windward-flag-ground", "edge starts as ground wave " + label);
                float startX = player.transform.position.x;
                if (mode == 2)
                {
                    await Wait(() => !player.Context.JumpWindow.HasGroundSupport, "edge actually loses ground before jump " + label, 2);
                    // Preparation drift can lose support much earlier in the restoration candidate.
                    // Request inside the actual flag-jump window, not an early press released before generation.
                    await Wait(() => session.ActionElapsed >= session.Tuning.GenerateTime, "offground reaches generated flag window " + label);
                }
                else await Wait(() => session.ActionElapsed >= (mode == 0 ? .12f : .16f), "edge timing " + label);
                bool grounded = player.Context.JumpWindow.HasGroundSupport;
                Evidence.Add(FormattableString.Invariant($"OBS {label} startX={startX:F5} pressX={player.transform.position.x:F5} elapsed={session.ActionElapsed:F4} grounded={grounded} frameMs={Time.unscaledDeltaTime*1000:F3}"));
                if (mode == 2) Check(session.InAction && session.ActionElapsed <= .18001f, "offground negative occurs inside flag jump window " + label);
                Keys(Key.Space);
                if (mode == 2)
                {
                    await Wait(() => player.Context.Input.JumpHeld && player.Context.Input.JumpRequested,
                        "offground jump buffered by actual adapter " + label);
                    Check(!player.Context.JumpWindow.HasGroundSupport && session.ActionElapsed < session.Tuning.ReboundTime,
                        "offground rejection tests live input before rebound " + label);
                    Evidence.Add("OBS " + label + " processedElapsed=" + session.ActionElapsed
                        + " buffer=" + player.Context.Input.BufferRemaining + " grounded=" + player.Context.JumpWindow.HasGroundSupport);
                }
                await UniTask.Delay(80); Keys();
                await UniTask.Delay(450);
                Check(session.FlagJumpCount == (mode == 2 ? 0 : 1), "edge jump obeys live ground qualification " + label);
                Check(session.GeneratedCount == 1 && session.SoundCount == 1, "edge emits one wind and one sound " + label);
                Check(session.SelfField != null && session.SelfField.Direction == -1, "edge wave faces left and recoils toward right edge " + label);
                Check(!session.InAction && !session.CurrentAction.IsActive, "edge action releases owner " + label);
                bool blockedRight = player.Context.Sensors.RightWall != null;
                int recoverDirection = blockedRight ? -1 : 1;
                Evidence.Add("OBS " + label + " recovery position=" + player.transform.position + " rightWall=" + blockedRight + " direction=" + recoverDirection);
                Keys(blockedRight ? Key.A : Key.D); await UniTask.Delay(100);
                Check(player.Context.Motor.Velocity.x * recoverDirection > 0, "edge restores movement away from obstruction " + label);
                Check(!player.Context.VerticalMotion.OrdinaryActive, "edge flag does not acquire ordinary jump policy " + label); Keys();
            }
            finally { SaveShortTrace(player, label); }
            await Leave(player, session.SelfField);
        }
    }
}
