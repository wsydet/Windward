using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Game.Entity;
using Game.Player;
using Game.Player.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    // Contract diagnostics only. No S3 trigger, platform or production prefab is installed.
    public static partial class WindwardFlagAcceptance
    {
        public const string S3_PROBE_SCENE = "Assets/Game/Development/Windward/WindwardS3ContractProbe.unity";
        public const string S3_PROBE_CONFIG = "Assets/Game/Development/Windward/WindwardS3ContractProbeConfig.asset";

        public static void PrepareS3ContractProbe()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS3ContractProbe.PrepareS3ContractProbe");

            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)
                throw new InvalidOperationException("Saved edit scene required");
            string reason = Ember.Core.Editor.EmberProjectSetup.GetTemplateSkillExecutionBlockReason("ember-platformer-tune-feel");
            if (reason != null) throw new InvalidOperationException(reason);
            if (File.Exists(S3_PROBE_SCENE) || File.Exists(S3_PROBE_CONFIG))
                throw new InvalidOperationException("Preserve existing diagnostic assets");
            string previous = EditorSceneManager.GetActiveScene().path;
            if (!AssetDatabase.CopyAsset(WindwardFlagPreparation.SCENE, S3_PROBE_SCENE))
                throw new IOException("Scene copy failed");
            try
            {
                var scene = EditorSceneManager.OpenScene(S3_PROBE_SCENE);
                var surfaces = scene.GetRootGameObjects().Where(g => g.name.StartsWith("WhiteboxSurface")).ToArray();
                int layer = surfaces.First().layer;
                foreach (var surface in surfaces) UnityEngine.Object.DestroyImmediate(surface);
                var ground = new GameObject("WhiteboxSurface0") { layer = layer };
                ground.transform.position = new Vector3(0, -.5f);
                ground.AddComponent<BoxCollider2D>().size = new Vector2(100, 1);
                var renderer = ground.AddComponent<SpriteRenderer>();
                renderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/GameResource/Player/Windward/S2/WindWhite.png"));
                renderer.drawMode = SpriteDrawMode.Sliced; renderer.size = new Vector2(100, 1);
                if (!EditorSceneManager.SaveScene(scene)) throw new IOException("Scene save failed");
                if (!AssetDatabase.CopyAsset(WindwardFlagPreparation.CONFIG, S3_PROBE_CONFIG))
                    throw new IOException("Config copy failed");
                var config = AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(S3_PROBE_CONFIG));
                PlayerSchemeConversion.SelectScheme(config, AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WAVE_TRAJECTORY_SCHEME)), false);
                config.Configure(config.Graph, new Vector2(-8, 1));
                using var so = new SerializedObject(config);
                so.FindProperty("_scene").stringValue = "WindwardS3ContractProbe";
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(config); AssetDatabase.SaveAssetIfDirty(config);
            }
            finally { EditorSceneManager.OpenScene(previous); }
        }

        [MenuItem("Windward/Diagnostics/S3 T03 Contract Probes")]
        private static void LaunchS3ContractProbeMenu() => LaunchS3ContractProbe();

        public static void LaunchS3ContractProbe(string filter = "")
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS3ContractProbe.LaunchS3ContractProbe");

            LaunchOrdinaryRegression("s3-contract:" + filter);
            SessionState.SetString("Windward.S2.OrdinaryRegressionRun", "s3-t03-probe-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        }

        private static async UniTask VerifyS3ContractProbes(string filter)
        {
            _feelComparisonScheme = AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WAVE_TRAJECTORY_SCHEME));
            Application.targetFrameRate = 120; QualitySettings.vSyncCount = 0;
            Evidence.Add("DIAGNOSTIC approved scheme=" + WAVE_TRAJECTORY_SCHEME + "; fixedDt=" + Time.fixedDeltaTime);
            Evidence.Add("No production integration. REPRODUCED means a missing contract, not acceptance.");
            int failures = 0, executed = 0;
            async UniTask Probe(string name, Func<UniTask> run)
            {
                if (filter.Length != 0 && !filter.Split(',').Any(name.StartsWith)) return;
                Evidence.Add("PROBE BEGIN " + name);
                try { await run(); executed++; Evidence.Add("PROBE EXECUTED " + name); }
                catch (Exception e) { failures++; Evidence.Add("PROBE ERROR " + name + "\n" + e); }
                finally
                {
                    Keys();
                    if (!GameLauncher.Instance.Fsm.Is<MainState>())
                        await GameLauncher.Instance.Fsm.RequestTransitionTo<MainState>().Completion;
                    File.WriteAllLines("docs/implementation/evidence/" + RegressionTraceName("progress") + ".txt", Evidence);
                }
            }
            foreach (int side in new[] { -1, 1 })
            {
                foreach (string mode in new[] { "baseline", "constant", "initial" })
                    await Probe("P02-" + side + "-" + mode, () => ProbeLaunchAxis(side, mode));
                await Probe("P03-" + side, () => ProbeLaunchQualification(side));
            }
            Check(executed > 0 && failures == 0, "diagnostic harness completed without inconclusive errors");
        }

        private static string ProbeRow(PlayerController p, PlayerLaunchTarget2D target, double start)
        {
            var v = p.Context.Motor.Velocity;
            return FormattableString.Invariant($"{p.Context.MotionTrace.Time-start:F5}\t{p.transform.position.x:F5}\t{p.transform.position.y:F5}\t{v.x:F5}\t{v.y:F5}\t{_keyboard.aKey.isPressed}\t{_keyboard.dKey.isPressed}\t{p.Context.Input.Horizontal:F2}\t{target.IsLaunching}\t{p.Context.Wall.VerticalAvailable}\t{p.Context.Wall.VerticalBranch}\t{p.Context.JumpWindow.HasGroundSupport}\t{p.CurrentStateId}");
        }
        private const string PROBE_HEADER = "t\tx\ty\tvx\tvy\trawA\trawD\tadapterX\tlaunching\tverticalAvailable\tverticalBranch\tground\tstate";

        private static async UniTask ProbeLaunchAxis(int side, string mode)
        {
            var p = await Enter(S3_PROBE_SCENE, S3_PROBE_CONFIG);
            var actor = p.GetComponent<WindwardFlagActor>();
            var target = p.GetComponent<PlayerLaunchTarget2D>();
            string label = "P02-" + side + "-" + mode;
            var rows = new List<string> { PROBE_HEADER };
            try
            {
                Keys(SideKey(side), Key.Space);
                await Wait(() => !p.Context.JumpWindow.HasGroundSupport && p.Context.Motor.Velocity.x * side >= 9.9f, label + " running jump");
                float initialX = p.Context.Motor.Velocity.x;
                double start = p.Context.MotionTrace.Time;
                if (mode != "baseline")
                    Check(target.TryLaunch(actor, new LaunchRequest2D(label, new Vector2(initialX, 20),
                        mode == "constant" ? LaunchMode2D.ConstantRise : LaunchMode2D.InitialVelocity, 13f/60)) == LaunchResult2D.Accepted,
                        label + " request accepted");
                Keys(SideKey(-side));
                double last = -1;
                int active = 0, rawReverse = 0, locked = 0;
                float minX = initialX * side, minY = 20, maxY = -100;
                while (p.Context.MotionTrace.Time < start + .30)
                {
                    if (last != p.Context.MotionTrace.Time)
                    {
                        last = p.Context.MotionTrace.Time; rows.Add(ProbeRow(p, target, start));
                        if (last > start + .001 && last <= start + .20)
                        {
                            float x = p.Context.Motor.Velocity.x * side, y = p.Context.Motor.Velocity.y;
                            minX = Mathf.Min(minX, x); minY = Mathf.Min(minY, y); maxY = Mathf.Max(maxY, y);
                            if (target.IsLaunching) active++;
                            if (_keyboard[SideKey(-side)].isPressed) rawReverse++;
                            if (Mathf.Abs(p.Context.Input.Horizontal) < .01f) locked++;
                        }
                    }
                    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                }
                Evidence.Add(FormattableString.Invariant($"OBS {label} initialX={initialX:F3} orientedMinX={minX:F3} yRange=[{minY:F3},{maxY:F3}] activeSteps={active} reverseRawSteps={rawReverse} zeroAdapterSteps={locked}"));
                Check(rawReverse >= 7, label + " reverse input observed");
                if (mode == "constant")
                {
                    Check(active >= 7 && locked >= 7 && minX > 9.9f && Mathf.Abs(minY - 20) < .01f, label + " current behavior measured");
                    Evidence.Add("REPRODUCED P02 side=" + side + ": sustained Y20 retains initial X10 and suppresses horizontal reversal.");
                }
                else
                    Check(minX < 0 && maxY - minY > 1, label + " horizontal reversal works but Y is not sustained");
            }
            finally
            {
                File.WriteAllLines("docs/implementation/evidence/" + RegressionTraceName(label) + ".tsv", rows);
                SaveShortTrace(p, label);
                await Leave(p, actor.Session.SelfField);
            }
        }

        private static async UniTask ProbeLaunchQualification(int side)
        {
            var p = await Enter(S3_PROBE_SCENE, S3_PROBE_CONFIG);
            var actor = p.GetComponent<WindwardFlagActor>();
            var target = p.GetComponent<PlayerLaunchTarget2D>();
            string label = "P03-" + side;
            var wall = Obstacle(p, label + "-temporary-wall", new Vector2(p.transform.position.x + side*2, 20), new Vector2(1, 44));
            Physics2D.SyncTransforms();
            var rows = new List<string> { PROBE_HEADER };
            double start = p.Context.MotionTrace.Time;
            int accepted = 0;
            Action<LaunchRequest2D> accept = _ => accepted++;
            target.Accepted += accept;
            bool touchedGround = false, monitor = false;
            Action record = () =>
            {
                if (!monitor || p == null || p.Context == null) return;
                touchedGround |= p.Context.JumpWindow.HasGroundSupport;
                rows.Add(ProbeRow(p, target, start));
            };
            async UniTask RecordPhysics()
            {
                double last = -1;
                while (monitor)
                {
                    if (last != p.Context.MotionTrace.Time) { last = p.Context.MotionTrace.Time; record(); }
                    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                }
            }
            UniTask recording = UniTask.CompletedTask;
            try
            {
                Keys(SideKey(side), Key.Space);
                await Wait(() => p.CurrentStateId == "wall-slide", label + " first contact");
                Keys(SideKey(side)); await UniTask.Delay(60);
                Keys(SideKey(side), Key.Space);
                await Wait(() => p.Context.Wall.VerticalBranch && !p.Context.Wall.VerticalAvailable, label + " consumes first vertical");
                monitor = true; recording = RecordPhysics();
                await UniTask.Delay(40); Keys(SideKey(side));
                await Wait(() => p.CurrentStateId == "wall-slide", label + " second contact");
                Keys(); await Wait(() => p.CurrentStateId == "fall", label + " free air before launch");
                Check(!p.Context.Wall.VerticalAvailable, label + " remains consumed in free air");
                Check(target.TryLaunch(null, new LaunchRequest2D(label + "-inactive", Vector2.up*20)) == LaunchResult2D.Inactive
                    && !p.Context.Wall.VerticalAvailable && accepted == 0, label + " inactive does not refresh or notify");
                Check(target.TryLaunch(actor, new LaunchRequest2D(label, Vector2.up*20, LaunchMode2D.ConstantRise, 13f/60)) == LaunchResult2D.Accepted,
                    label + " airborne launch accepted");
                record();
                Check(accepted == 1 && !p.Context.Wall.VerticalAvailable, label + " accepted notification but qualification still consumed");
                Check(target.TryLaunch(actor, new LaunchRequest2D(label + "-busy", Vector2.up*20,
                    interrupt: LaunchInterrupt2D.RejectWhileBusy)) == LaunchResult2D.Busy && accepted == 1
                    && !p.Context.Wall.VerticalAvailable, label + " busy does not refresh or notify");
                Keys(SideKey(side));
                await Wait(() => !target.IsLaunching && p.CurrentStateId == "wall-slide", label + " post-launch wall contact");
                Check(!touchedGround && !p.Context.Wall.VerticalAvailable, label + " no landing between first jump and launch");
                double second = p.Context.MotionTrace.Time;
                Keys(SideKey(side), Key.Space);
                await Wait(() => HasWallSample(p, second), label + " post-launch wall jump");
                var trace = p.Context.MotionTrace;
                var jump = Enumerable.Range(0, trace.Count).Select(i => trace[i]).First(s => s.Time >= second-.001 && s.State == "wall-jump");
                Check(Mathf.Abs(jump.Velocity.x + side*15) < .01f && !touchedGround, label + " post-launch branch is outward15");
                Evidence.Add(FormattableString.Invariant($"REPRODUCED P03 side={side}: accepted={accepted}, interveningGround={touchedGround}, nextWallJump=({jump.Velocity.x:F3},{jump.Velocity.y:F3}), expected first-toward vertical X0."));
                monitor = false; Keys(); wall.enabled = false;
                await Wait(() => p.Context.JumpWindow.HasGroundSupport && p.Context.Wall.VerticalAvailable, label + " landing restores qualification control");
                Check(p.Context.Wall.VerticalAvailable, label + " landing restores qualification control");
            }
            finally
            {
                monitor = false; await recording; target.Accepted -= accept;
                File.WriteAllLines("docs/implementation/evidence/" + RegressionTraceName(label) + ".tsv", rows);
                SaveShortTrace(p, label); wall.gameObject.SetActive(false);
                await Leave(p, actor.Session.SelfField);
            }
        }
    }
}
