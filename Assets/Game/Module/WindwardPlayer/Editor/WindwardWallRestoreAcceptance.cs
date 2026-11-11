using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Game.Player;
using Game.Player.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        public const string WALL_RESTORE_SCHEME = "Assets/GameResource/Resources/Config/WindwardPlayer/WindwardWallRestoreCandidate.asset";
        public const string SHARED_FALL_DIAGNOSTIC = "Assets/GameResource/Resources/Config/WindwardPlayer/WindwardSharedFallDiagnostic.asset";
        private static string _wallCandidateCase;

        public static void LaunchWallRestore(string only = "")
        {
            PlayerSchemeWorkflow.Validate(AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WALL_RESTORE_SCHEME)));
            LaunchOrdinaryRegression("wall-restore" + (only.Length == 0 ? "" : ":" + only));
            SessionState.SetString("Windward.S2.OrdinaryRun", SessionState.GetString("Windward.S2.OrdinaryRegressionRun", "wall"));
        }

        [MenuItem("Windward/Acceptance/S2 Wall Restore Partial Keyboard Manual")]
        public static void LaunchWallRestoreKeyboard()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("请先结束当前试跑。");
            PlayerSchemeWorkflow.Validate(AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WALL_RESTORE_SCHEME)));
            SessionState.SetBool("Windward.S2.ManualWallRestore", true);
            LaunchKeyboard();
        }

        private static async UniTask VerifyWallRestoreCandidate(string selection)
        {
            string only = selection.Contains(":") ? selection.Substring(selection.IndexOf(':') + 1) : "";
            QualitySettings.vSyncCount = 0; Application.targetFrameRate = 120;
            int failures = 0, completed = 0;
            var waveResults = new Dictionary<string, Vector4>();
            var wallResults = new Dictionary<string, Vector4>();
            var moves = new Dictionary<string, Vector4>();
            async UniTask Case(string name, string path, Func<UniTask> body)
            {
                if (only.Length > 0 && !only.Split(',').Any(s => name.StartsWith(s, StringComparison.Ordinal))) return;
                _feelComparisonScheme = AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));
                PlayerSchemeWorkflow.Validate(_feelComparisonScheme);
                _wallCandidateCase = "wall-restore-" + name;
                Evidence.Add("CASE BEGIN " + name + " scheme=" + path);
                try { await body(); completed++; Evidence.Add("CASE PASS " + name); }
                catch (Exception error) { failures++; Evidence.Add("CASE FAIL " + name + "\n" + error); }
                finally
                {
                    InputSystem.onAfterUpdate -= ObserveXbox; _manualPlayer = null; _wallCandidateCase = null; Keys();
                    if (GameLauncher.IsValid && !GameLauncher.Instance.Fsm.Is<MainState>())
                        await GameLauncher.Instance.Fsm.RequestTransitionTo<MainState>().Completion;
                    File.WriteAllLines("docs/implementation/evidence/" + RegressionTraceName("progress") + ".txt", Evidence);
                }
            }
            foreach (var setup in new[] { ("baseline", ORDINARY_SCHEME), ("candidate", WALL_RESTORE_SCHEME) })
            {
                string label = setup.Item1, path = setup.Item2;
                await Case(label + "-movement", path, async () => { moves[label] = await OrdinaryMovement("wall-" + label); });
                foreach (int hold in new[] { 40, 600 })
                {
                    await Case(label + "-wall-" + hold, path, async () => { wallResults[label + hold] = await WallRestoreFlight(label, hold); });
                }
                foreach (bool flagJump in new[] { false, true })
                {
                    string name = label + (flagJump ? "-flag" : "-air-wave");
                    await Case(name, path, async () => { waveResults[name] = await WallRestoreWave(name, flagJump); });
                }
            }
            foreach (bool flagJump in new[] { false, true })
            {
                string name = "shared-fall" + (flagJump ? "-flag" : "-air-wave");
                await Case(name, SHARED_FALL_DIAGNOSTIC, async () => { waveResults[name] = await WallRestoreWave(name, flagJump); });
            }
            foreach (int rate in new[] { 120, 30 })
            {
                Application.targetFrameRate = rate;
                await Case("route-" + rate, WALL_RESTORE_SCHEME, () => VerifyRestoreRoute("candidate", RegressionTraceName("wall-route-" + rate)));
            }
            Application.targetFrameRate = 120;
            foreach (int facing in new[] { -1, 1 })
                await Case("corner-" + facing, WALL_RESTORE_SCHEME, () => CandidateCorner("wall-candidate-" + facing, facing, 0));
            await Case("edge-offground", WALL_RESTORE_SCHEME, () => EdgeFlagCase(120, 2));
            if (moves.Count == 2) Check((moves["baseline"] - moves["candidate"]).magnitude < .25f, "wall candidate preserves ground and air movement");
            foreach (string suffix in new[] { "-flag", "-air-wave" })
                if (waveResults.ContainsKey("baseline" + suffix) && waveResults.ContainsKey("candidate" + suffix))
                    Check((waveResults["baseline" + suffix] - waveResults["candidate" + suffix]).magnitude < .08f,
                        "wall candidate preserves accepted complete special trajectory " + suffix);
            if (waveResults.ContainsKey("shared-fall-flag") && waveResults.ContainsKey("candidate-flag"))
            {
                float delta = waveResults["candidate-flag"].z - waveResults["shared-fall-flag"].z;
                Check(delta > .1f, "shared fall diagnostic reproduces unwanted flag-jump descent change");
                Evidence.Add("GAP shared fall config changes preserved flag-jump descent by " + delta.ToString("F5") + "s; diagnostic REJECTED");
            }
            if (wallResults.ContainsKey("candidate40") && wallResults.ContainsKey("candidate600"))
            {
                Check(Mathf.Abs(wallResults["candidate40"].x - wallResults["candidate600"].x) < .08f, "reproduced wall jump ignoring tap versus hold");
                Evidence.Add("GAP wall parameters cannot select old first straight-wall jump / later outward jump or held-rise policy; candidate remains partial");
            }
            Evidence.Add("OBS wallCandidateCases passed=" + completed + " failed=" + failures + "; GAP is not acceptance PASS");
            Check(failures == 0 && completed > 0, "selected wall candidate diagnostic execution complete");
        }

        private static async UniTask<Vector4> WallRestoreWave(string label, bool flagJump)
        {
            var p = await Enter(); var session = p.GetComponent<WindwardFlagActor>().Session;
            if (!flagJump)
            {
                Keys(Key.Space); await UniTask.Delay(120); Keys(); await UniTask.Delay(60);
                Check(!p.Context.JumpWindow.HasGroundSupport, label + " ordinary flight before air wave");
            }
            Keys(Key.J); await Wait(() => session.InAction, label + " action entry"); Keys();
            double start = p.Context.MotionTrace.Time;
            if (flagJump)
            {
                await QueueRegressionFlagJump(session, label);
                await Wait(() => session.FlagJumpCount == 1, label + " qualified flag jump"); Keys();
            }
            await Wait(() => !session.InAction && !p.Context.JumpWindow.HasGroundSupport, label + " airborne after action");
            await Wait(() => p.Context.JumpWindow.HasGroundSupport && p.CurrentStateId == "idle", label + " real landing");
            await UniTask.Delay(40);
            var trace = p.Context.MotionTrace;
            var flight = Enumerable.Range(0, trace.Count).Select(i => trace[i]).Where(s => s.Time >= start).SkipWhile(s => s.Velocity.y <= 0).ToArray();
            var peak = flight.OrderByDescending(s => s.Position.y).First();
            var landing = flight.Skip(1).First(s => s.State == "idle");
            var value = new Vector4(peak.Position.y-flight[0].Position.y, (float)(peak.Time-flight[0].Time), (float)(landing.Time-peak.Time), 0);
            var descent = flight.Where(s => s.Time >= peak.Time && s.Time < landing.Time && s.Velocity.y < 0).ToArray();
            Check(session.GeneratedCount == 1 && session.SoundCount == 1 && session.FlagJumpCount == (flagJump ? 1 : 0), label + " single wind/sound and expected flag count");
            Evidence.Add(FormattableString.Invariant($"CURVE {label} height={value.x:F5} rise={value.y:F5} fallToLanding={value.z:F5} minVy={descent.Min(s=>s.Velocity.y):F5} gravity={string.Join(",",descent.Select(s=>s.Gravity.ToString("F5")).Distinct())}; air-wave starts above ground, fallToLanding is not return-to-launch-height"));
            await Leave(p, session.SelfField); return value;
        }

        private static async UniTask<Vector4> WallRestoreFlight(string label, int hold)
        {
            var p = await Enter();
            var wall = Obstacle(p, "WallRestoreTestWall", new Vector2(-10, 5), new Vector2(1, 10));
            Physics2D.SyncTransforms();
            try
            {
                Keys(Key.A, Key.Space); await Wait(() => p.CurrentStateId == "wall-slide", label + " wall contact");
                Keys(Key.A); await UniTask.Delay(80);
                float slide = p.Context.Motor.Velocity.y;
                Keys(Key.A, Key.S); await UniTask.Delay(80); float fast = p.Context.Motor.Velocity.y;
                Keys(Key.A); await UniTask.Delay(40);
                if (label == "candidate") Check(Mathf.Abs(slide + 5) < .01f && Mathf.Abs(fast + 5) < .01f, "candidate wall slide 5 with no added fast-slide branch");
                double start = p.Context.MotionTrace.Time;
                Keys(Key.A, Key.Space); await Wait(() => p.CurrentStateId == "wall-jump", label + " wall jump entered");
                await UniTask.Delay(hold); Keys(Key.A);
                await UniTask.Delay(950 - hold); Keys(); await UniTask.Delay(40);
                var trace = p.Context.MotionTrace;
                var samples = Enumerable.Range(0, trace.Count).Select(i=>trace[i]).Where(s=>s.Time >= start).SkipWhile(s=>s.State != "wall-jump").ToArray();
                var first = samples.First(); var peak = samples.OrderByDescending(s=>s.Position.y).First();
                var value = new Vector4(peak.Position.y-first.Position.y, (float)(peak.Time-first.Time), first.Velocity.x, first.Velocity.y);
                if (label == "candidate")
                {
                    Check(Mathf.Abs(first.Velocity.x-15)<.01f && Mathf.Abs(first.Velocity.y-14)<.01f, "candidate commits configured wall launch");
                    Check(samples.Any(s=>s.Time-first.Time > .16 && s.Velocity.y > 5), "candidate no longer zeroes upward speed at old return window");
                }
                Evidence.Add(FormattableString.Invariant($"CURVE {label} wall holdRequested={hold} slide={slide:F5} downHeldSlide={fast:F5} launch=({first.Velocity.x:F5},{first.Velocity.y:F5}) observedPeakRise={value.x:F5} timeToPeak={value.y:F5}; collision/support recorded in observer trace"));
                return value;
            }
            finally { wall.gameObject.SetActive(false); await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField); }
        }
    }
}
