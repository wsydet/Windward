using System;
using System.IO;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Game.Entity;
using Game.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        private const string MUSHROOM_TAIL_FOLDER = "Assets/Game/Development/Windward/MushroomTailCandidate";
        private static bool _mushroomTailCandidate;
        private static LaunchTailSpec2D MushroomLegacyTail => new(120, 120, 20, true, 5, 60, true);

        public static string PrepareMushroomTailCandidate()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardMushroomTailAcceptance.PrepareMushroomTailCandidate");

            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Edit mode required.");
            var reason = Ember.Core.Editor.EmberProjectSetup.GetTemplateSkillExecutionBlockReason("ember-platformer-tune-feel");
            if (reason != null) throw new InvalidOperationException(reason);
            if (!AssetDatabase.IsValidFolder(MUSHROOM_TAIL_FOLDER))
                AssetDatabase.CreateFolder("Assets/Game/Development/Windward", "MushroomTailCandidate");
            var rows = new List<string>();
            foreach (string variant in new[] { "Up", "Right", "Left" })
            {
                string file = "/WindwardMushroom" + variant + ".prefab";
                string dest = MUSHROOM_TAIL_FOLDER + file;
                if (!File.Exists(dest))
                {
                    if (!AssetDatabase.CopyAsset("Assets/Game/Development/Windward/Mushrooms" + file, dest))
                        throw new InvalidOperationException("Candidate copy failed: " + dest);
                    var go = PrefabUtility.LoadPrefabContents(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(dest));
                    try
                    {
                        go.GetComponent<WindwardMushroom>().ConfigureTail(MushroomLegacyTail);
                        PrefabUtility.SaveAsPrefabAsset(go, dest);
                    }
                    finally { PrefabUtility.UnloadPrefabContents(go); }
                }
                var request = AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(dest)).GetComponent<WindwardMushroom>().PlayerRequest;
                if (!request.Tail.Enabled || request.Tail.RiseAcceleration != 120 ||
                    request.Tail.FallAcceleration != 120 || request.Tail.SlowAcceleration != 60 ||
                    request.Tail.SlowSpeed != 5 || request.Tail.FallLimit != 20 || !request.Tail.LatchSlowUntilDescending)
                    throw new InvalidOperationException("Candidate policy differs: " + dest);
                rows.Add(dest + " guid=" + AssetDatabase.AssetPathToGUID(dest) + " tail=" + JsonUtility.ToJson(request.Tail));
            }
            File.WriteAllLines("docs/implementation/evidence/p06-candidate-assets.txt", rows);
            return string.Join("\n", rows);
        }

        private static async UniTask MushroomTailMotion(bool up, int side, int rate, float dt)
        {
            float previousDt = Time.fixedDeltaTime;
            int previousRate = Application.targetFrameRate;
            Time.fixedDeltaTime = dt; Application.targetFrameRate = rate;
            PlayerController p = null; WindwardMushroom zone = null;
            string name = $"p06-{up}-{side}-{rate}-{dt:F6}";
            var rows = new List<string> { "time\tlaunching\ttail\tlatched\tselfX\tselfY\tworldX\tworldY\tjumpHeld\tgravity" };
            var contacts = new List<ContactPoint2D>(8);
            try
            {
                p = await Enter(S3_PROBE_SCENE, S3_PROBE_CONFIG);
                zone = MushroomPrefab(p, up, side);
                var target = p.GetComponent<PlayerLaunchTarget2D>();
                int accepted = 0; zone.Launched += _ => accepted++;
                Keys(SideKey(side));
                await Wait(() => accepted == 1, name + " original size trigger");
                // The accepted request must keep its captured 120/60/20 policy.
                zone.ConfigureTail(new LaunchTailSpec2D(80, 80, 12));
                double start = p.Context.MotionTrace.Time, last = -1, rt = Time.realtimeSinceStartupAsDouble;
                int frame = Time.frameCount, steps = 0, slowSteps = 0, fastSteps = 0;
                float priorY = 0; bool previousTail = false, sawTail = false, sawUnlatch = false, terminal = false;
                double deadline = rt + 7;
                while (true)
                {
                    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                    if (p.Context.MotionTrace.Time == last) continue;
                    last = p.Context.MotionTrace.Time;
                    if (Time.realtimeSinceStartupAsDouble > deadline) throw new TimeoutException(name);
                    var lease = p.Context.VerticalMotion.LaunchTail;
                    bool active = lease != null && lease.IsActive;
                    Vector2 self = p.Context.ExternalMotion.SelfVelocity;
                    rows.Add(FormattableString.Invariant($"{last-start:F6}\t{target.IsLaunching}\t{active}\t{lease?.SlowPermissionLatched ?? false}\t{self.x:F5}\t{self.y:F5}\t{p.transform.position.x:F5}\t{p.transform.position.y:F5}\t{p.Context.Input.JumpHeld}\t{p.Context.Motor.Body.gravityScale:F6}"));
                    // LastFixedUpdate precedes the next physical integration. The lease is created at
                    // the last hold boundary; compare only consecutive active tail samples.
                    if (active)
                    {
                        sawTail = true;
                        Check(!target.IsLaunching, name + " tail does not extend hold");
                        p.Context.Motor.Body.GetContacts(contacts);
                        // Physics contact is already resolved here; the ground sensor belongs to
                        // the earlier player phase and can still be null on the first contact step.
                        bool contact = contacts.Exists(c => c.normal.y > .5f);
                        if (previousTail && !contact)
                        {
                            float accel = priorY >= -5.0001f && priorY <= 5.0001f ? 60 : 120;
                            float expected = Mathf.Max(-20, priorY - accel * dt);
                            Check(Mathf.Abs(self.y - expected) < .035f,
                                name + $" tail step prior={priorY:F4} actual={self.y:F4} expected={expected:F4}");
                            if (accel == 60) slowSteps++; else fastSteps++;
                        }
                        else if (previousTail && contact)
                            Check(Mathf.Abs(self.y) < .01f, name + " physical landing stops descent; next update clears lease");
                        if (!lease.SlowPermissionLatched) sawUnlatch = true;
                        if (self.y <= -19.99f) terminal = true;
                        if (steps++ == 2) RejectCapture(p, "飞行", name + " tail snapshot blocked");
                    }
                    if (sawTail && !active && p.Context.JumpWindow.HasGroundSupport) break;
                    previousTail = active; priorY = self.y;
                    // Keep below the stage wall; both source directions retain their original trajectory.
                    if (last - start > .27) Keys();
                }
                Check(sawTail && slowSteps >= 2 && fastSteps >= 2 && sawUnlatch && terminal,
                    name + " full rise/slow band/unlatch/terminal captured");
                Check(accepted == 1 && !p.Context.VerticalMotion.HasFlightPolicy, name + " landing clears tail");
                Evidence.Add(FormattableString.Invariant($"OBS {name} targetFPS={rate} actualFPS={(Time.frameCount-frame)/(Time.realtimeSinceStartupAsDouble-rt):F3} fixedDt={dt:F7} tailSteps={steps} slow={slowSteps} fast={fastSteps}; SYNTHETIC keyboard"));
            }
            finally
            {
                File.WriteAllLines("docs/implementation/evidence/" + RegressionTraceName(name) + ".tsv", rows);
                if (p != null)
                {
                    SaveShortTrace(p, name);
                    if (zone) zone.gameObject.SetActive(false);
                    await Leave(p, p.GetComponent<WindwardFlagActor>().Session.SelfField);
                }
                Time.fixedDeltaTime = previousDt; Application.targetFrameRate = previousRate;
            }
        }

        private static async UniTask MushroomTailLife(string mode)
        {
            var p = await Enter(S3_PROBE_SCENE, S3_PROBE_CONFIG);
            var a = Mushroom(p, "tail-life-a", true, 1);
            var b = Mushroom(p, "tail-life-b", true, 1);
            var target = p.GetComponent<PlayerLaunchTarget2D>();
            BoxCollider2D roof = null;
            PlayerPauseRequest pause = null;
            try
            {
                if (mode == "ceiling")
                    roof = Obstacle(p, "p06-roof", new Vector2(p.transform.position.x, p.Context.Sensors.Shape.bounds.max.y + 2), new Vector2(8, .5f));
                Physics2D.SyncTransforms();
                Check(a.TryEnter(p.Context.Sensors.Shape), mode + " accepted");
                await Wait(() => p.Context.VerticalMotion.LaunchTail?.IsActive == true, mode + " tail acquired");
                var old = p.Context.VerticalMotion.LaunchTail;
                RejectCapture(p, "飞行", mode + " snapshot forbidden");
                EmberModuleCollector.Instance.TryGetModule<PlayerModule>(out var module);
                if (mode == "pause")
                {
                    pause = module.Pause();
                    var pos = p.transform.position; double clock = p.Context.MotionTrace.Time;
                    await UniTask.Delay(150, ignoreTimeScale: true);
                    Check(old.IsActive && p.transform.position == pos && p.Context.MotionTrace.Time == clock,
                        "tail pause freezes position/time/ownership");
                    pause.Dispose(); pause = null;
                }
                else if (mode == "owner")
                {
                    a.enabled = false;
                    // IsActive becomes false immediately. Pruning is explicitly next-player-update.
                    await Wait(() => p.Context.VerticalMotion.LaunchTail == null, "disabled owner pruned at next update");
                    a.enabled = true;
                    Check(p.Context.VerticalMotion.LaunchTail == null, "reenable never resurrects tail");
                }
                else if (mode == "replace")
                {
                    Check(b.TryEnter(p.Context.Sensors.Shape), "tail replacement accepted");
                    await Wait(() => p.Context.VerticalMotion.LaunchTail?.IsActive == true &&
                        p.Context.VerticalMotion.LaunchTail != old, "replacement hands off");
                    var next = p.Context.VerticalMotion.LaunchTail;
                    old.Dispose(); a.gameObject.SetActive(false);
                    Check(next.IsActive && p.Context.VerticalMotion.LaunchTail == next, "old owner/lease cannot erase replacement");
                    b.enabled = false;
                    await Wait(() => !next.IsActive, "new owner releases new tail");
                }
                else if (mode == "death")
                {
                    p.Context.Health.Restore(0);
                    await Wait(() => p.CurrentStateId == "life.dead", "tail death committed");
                    Check(!old.IsActive && !target.IsLaunching && !p.Context.VerticalMotion.HasFlightPolicy, "death clears tail");
                    var result = await module.Recover(GameLauncher.Instance.Fsm).Completion;
                    Check(result.Status == EmberTransitionStatus.Completed, "in-place recovery only, not S4");
                    p = module.Controller;
                    Check(!p.Context.VerticalMotion.HasFlightPolicy, "recovery excludes old tail");
                }
                else
                {
                    Check(p.Context.Sensors.Shape.bounds.max.y <= roof.bounds.min.y + .05f &&
                        p.Context.Motor.Velocity.y <= .01f, "ceiling handoff takes real stopped Y, no relaunch");
                    roof.enabled = false;
                }
                Keys();
                await Wait(() => p.Context.JumpWindow.HasGroundSupport && p.CurrentStateId == "idle" &&
                    !p.Context.VerticalMotion.HasFlightPolicy && Mathf.Abs(p.Context.Motor.Velocity.y) < .01f,
                    mode + " stable landing");
                Check(p.Capture("WindwardS3ContractProbe") != null, mode + " stable snapshot available");
            }
            finally
            {
                pause?.Dispose(); if (roof) roof.enabled = false;
                if (a) a.gameObject.SetActive(false); if (b) b.gameObject.SetActive(false);
                SaveShortTrace(p, "p06-life-" + mode);
                await Leave(p, p.GetComponent<WindwardFlagActor>().Session.SelfField);
            }
        }
    }
}
