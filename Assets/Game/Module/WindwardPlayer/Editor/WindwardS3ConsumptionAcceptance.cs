using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Game.Entity;
using Game.Player;
using Game.WindwardWind;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        public static void LaunchS3Consumption(string filter = "")
        {
            LaunchOrdinaryRegression("s3-consume:" + filter);
            SessionState.SetString("Windward.S2.OrdinaryRegressionRun", "s3-t03-consume-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        }

        private static async UniTask VerifyS3Consumption(string filter)
        {
            _feelComparisonScheme = AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WAVE_TRAJECTORY_SCHEME));
            Application.targetFrameRate = 120; QualitySettings.vSyncCount = 0;
            Evidence.Add("CONSUMPTION Ember0.20.4/template0.9.0; frozen scheme=" + WAVE_TRAJECTORY_SCHEME);
            Evidence.Add("Independent request wiring only; not formal S3 mechanisms or stage signoff. Real InputSystem synthetic keyboard.");
            int passed = 0, failed = 0;
            async UniTask Case(string name, Func<UniTask> run)
            {
                if (filter.Length != 0 && !filter.Split(',').Any(name.StartsWith)) return;
                Evidence.Add("CASE BEGIN " + name);
                try { await run(); passed++; Evidence.Add("CASE PASS " + name); }
                catch (Exception e) { failed++; Evidence.Add("CASE FAIL " + name + "\n" + e); }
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
                foreach (int input in new[] { -1, 0, 1 })
                    foreach (int speed in new[] { 15, 20 })
                        await Case($"axis-{side}-{input}-{speed}", () => ConsumeAxis(side, input, speed, 0, false));
                foreach (int wind in new[] { 1, 2, 3 })
                    await Case($"wind-{side}-{wind}", () => ConsumeAxis(side, -1, 20, wind, false));
                await Case("stop-" + side, () => ConsumeAxis(side, -1, 20, 0, true));
                foreach (bool sideways in new[] { false, true })
                    await Case($"qualification-{side}-{sideways}", () => ConsumeQualification(side, sideways));
            }
            await Case("default-axis", () => ProbeLaunchAxis(1, "constant"));
            await Case("default-qualification", () => ProbeLaunchQualification(1));
            foreach (string mode in new[] { "input-pause", "owner", "death", "ceiling" })
                await Case("lifecycle-" + mode, () => ConsumeLaunchLifecycle(mode));
            Evidence.Add("OBS consumption selected passed=" + passed + " failed=" + failed);
            Check(passed > 0 && failed == 0, "selected consumption cases complete");
        }

        // input=-1 reverses, 0 releases, 1 holds the initial direction.
        private static async UniTask ConsumeAxis(int side, int input, int speed, int windMode, bool stop)
        {
            var p = await Enter(S3_PROBE_SCENE, S3_PROBE_CONFIG);
            var actor = p.GetComponent<WindwardFlagActor>();
            var target = p.GetComponent<PlayerLaunchTarget2D>();
            var receiver = p.GetComponent<WindwardWindReceiver>();
            var fields = new List<WindwardWindField>();
            string name = $"axis-{side}-{input}-{speed}-wind{windMode}-stop{stop}";
            var rows = new List<string> { PROBE_HEADER + "\tselfX\tselfY\tenvironmentX\twindX" };
            double rt = Time.realtimeSinceStartupAsDouble; int frames = Time.frameCount;
            try
            {
                Keys(SideKey(side), Key.Space);
                await Wait(() => !p.Context.JumpWindow.HasGroundSupport && p.Context.ExternalMotion.SelfVelocity.x*side >= 9.9f, name + " running jump");
                void AddWind(int direction, bool strong)
                {
                    var field = Field(actor.Session, p, direction, strong);
                    field.GetComponent<BoxCollider2D>().size = new Vector2(80, 80);
                    fields.Add(field);
                }
                if (windMode > 0)
                {
                    AddWind(side, true);
                    if (windMode >= 2) AddWind(-side, windMode == 2);
                    if (windMode == 3) AddWind(side, false);
                    Physics2D.SyncTransforms();
                    await Wait(() => receiver.ContactCount == fields.Count, name + " real wind contacts");
                }
                float expectedX = p.Context.ExternalMotion.SelfVelocity.x;
                float duration = (speed == 15 ? 11f : 13f) / 60;
                var request = WindwardMechanismLaunch.ForPlayer(name, new Vector2(123, speed), duration, true,
                    stop ? LaunchEnd2D.StopVertical : LaunchEnd2D.ContinueVelocity);
                Check(request.Horizontal == LaunchHorizontal2D.PreserveControl && request.Velocity.x == 0
                    && request.WallQualification == LaunchWallQualification2D.RefreshFirstVertical, name + " product request mapping");
                Check(target.TryLaunch(actor, request) == LaunchResult2D.Accepted, name + " accepted");
                double start = p.Context.MotionTrace.Time, last = start;
                Keys(input == 0 ? Array.Empty<Key>() : new[] { SideKey(side*input) });
                int checkedSteps = 0, directedSteps = 0; bool stopped = false;
                double deadline = Time.realtimeSinceStartupAsDouble + 5;
                while (p.Context.MotionTrace.Time < start + .32)
                {
                    if (Time.realtimeSinceStartupAsDouble > deadline) throw new TimeoutException(name + " fixed-step progress");
                    // Observe the adapter before the sole player fixed driver. EndStep can clear
                    // its public value on expiry, so a post-step value is not the input used.
                    await UniTask.Yield(PlayerLoopTiming.FixedUpdate);
                    float usedInput = p.Context.Input.Horizontal;
                    expectedX = Mathf.MoveTowards(p.Context.ExternalMotion.SelfVelocity.x, usedInput*10, 60*Time.fixedDeltaTime);
                    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                    double now = p.Context.MotionTrace.Time;
                    if (now <= last + .001) continue;
                    var self = p.Context.ExternalMotion.SelfVelocity;
                    float dt = (float)(now-last); last = now;
                    // Approved air control: speed10, acceleration/braking60. The entire sampled
                    // curve is checked, not just the final sign; no command is written to Motor.
                    rows.Add(ProbeRow(p, target, start) + FormattableString.Invariant(
                        $"\t{self.x:F5}\t{self.y:F5}\t{p.Context.ExternalMotion.EnvironmentVelocity.x:F5}\t{receiver.Velocity:F5}"));
                    float commandedSelfX = p.Context.Motor.CommandVelocity.x-p.Context.ExternalMotion.EnvironmentVelocity.x;
                    Check(Mathf.Abs(commandedSelfX-expectedX) < .03f, name + " frozen horizontal command curve " + (now-start).ToString("F2"));
                    if (Mathf.Abs(usedInput-input*side) < .01f) directedSteps++;
                    if (now-start > .06 && now-start < duration-.02)
                        Check(Mathf.Abs(usedInput-input*side) < .01f, name + " requested input reaches fixed driver");
                    Check(Mathf.Abs(p.Context.Motor.Velocity.x-self.x-receiver.Velocity) < .03f, name + " wind composed once");
                    if (target.IsLaunching)
                    {
                        checkedSteps++;
                        Check(Mathf.Abs(self.y-speed) < .02f, name + " self Y held");
                        Check(!p.Context.Input.JumpHeld && !p.Context.Input.JumpRequested, name + " jump suppressed");
                    }
                    else if (Mathf.Abs(p.Context.Motor.CommandVelocity.y) < .01f) stopped = true;
                }
                Check(checkedSteps >= 7 && directedSteps >= 10 && !target.IsLaunching, name + " sustained then expired");
                if (input == -1) Check(p.Context.ExternalMotion.SelfVelocity.x*side < 0, name + " actually reversed");
                if (stop) Check(stopped, name + " StopVertical committed");
                Check(actor.Session.GeneratedCount == 0 && actor.Session.FlagJumpCount == 0, name + " no unsolicited project action");
                Evidence.Add(FormattableString.Invariant($"CURVE {name} checkedSteps={checkedSteps} duration={duration:F6} fixedDt={Time.fixedDeltaTime:F6} actualFPS={(Time.frameCount-frames)/(Time.realtimeSinceStartupAsDouble-rt):F2} wind={receiver.Velocity:F2}"));
            }
            finally
            {
                File.WriteAllLines("docs/implementation/evidence/" + RegressionTraceName(name) + ".tsv", rows);
                SaveShortTrace(p, name);
                foreach (var field in fields) if (field != null) field.Expire();
                await Leave(p, actor.Session.SelfField);
            }
        }

        private static async UniTask ConsumeLaunchLifecycle(string mode)
        {
            var p = await Enter(S3_PROBE_SCENE, S3_PROBE_CONFIG);
            var actor = p.GetComponent<WindwardFlagActor>();
            var target = p.GetComponent<PlayerLaunchTarget2D>();
            var a = new GameObject("T03ProbeOwnerA").AddComponent<AudioSource>();
            var b = new GameObject("T03ProbeOwnerB").AddComponent<AudioSource>();
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(a.gameObject, p.gameObject.scene);
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(b.gameObject, p.gameObject.scene);
            BoxCollider2D roof = null;
            string name = "lifecycle-" + mode;
            Check(EmberModuleCollector.Instance.TryGetModule<PlayerModule>(out var module), name+" player module");
            try
            {
                if (mode == "ceiling")
                    roof = Obstacle(p, "LaunchCeiling", new Vector2(p.transform.position.x,
                        p.Context.Sensors.Shape.bounds.max.y+1.3f), new Vector2(6, 1));
                Physics2D.SyncTransforms();
                var request = WindwardMechanismLaunch.ForPlayer(name, Vector2.up*20, 13f/60, true);
                Check(target.TryLaunch(a, request) == LaunchResult2D.Accepted, name+" accepted");
                RejectCapture(p, "外部运动", name+" active grounded launch rejects snapshot before physics");
                if (mode == "input-pause")
                {
                    using (module.Pause())
                    {
                        double time = p.Context.MotionTrace.Time; var position = p.transform.position;
                        await UniTask.Delay(250, ignoreTimeScale:true);
                        Check(target.IsLaunching && time == p.Context.MotionTrace.Time && position == p.transform.position, name+" pause freezes launch and position");
                    }
                    Keys(Key.D, Key.W, Key.Space, Key.J, Key.LeftShift);
                    await Wait(() => p.Context.Input.Horizontal > .5f, name+" horizontal open with normalized D+W");
                    Check(target.IsLaunching && p.Context.Input.Vertical == 0 && !p.Context.Input.JumpHeld
                        && !p.Context.Input.JumpRequested && !p.Context.Input.DashRequested && !p.Context.Input.AttackRequested,
                        name+" other action inputs suppressed");
                    await UniTask.Delay(60); Keys(Key.D);
                    await Wait(() => !target.IsLaunching, name+" expiry");
                    await UniTask.Delay(120);
                    Check(actor.Session.GeneratedCount == 0 && actor.Session.FlagJumpCount == 0
                        && !p.Context.Dash.IsActive && !p.Context.Input.JumpRequested && !p.Context.Input.AttackRequested,
                        name+" no buffered action replay");
                }
                else if (mode == "owner")
                {
                    Check(target.TryLaunch(b, WindwardMechanismLaunch.ForPlayer(name+"-replace", Vector2.up*15, 11f/60, true))
                        == LaunchResult2D.Accepted, name+" same-frame replacement");
                    a.enabled = false;
                    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                    Check(target.IsLaunching, name+" old owner cannot clear replacement");
                    UnityEngine.Object.Destroy(b.gameObject);
                    await Wait(() => !target.IsLaunching, name+" destroyed current owner releases");
                    Keys(Key.D); await Wait(() => p.Context.Input.Horizontal > .9f, name+" horizontal unlocked");
                }
                else if (mode == "death")
                {
                    p.Context.Health.Restore(0);
                    await Wait(() => p.CurrentStateId == "life.dead", name+" death committed");
                    Check(!target.IsLaunching && !p.Context.ExternalMotion.HasTransientMotion, name+" death releases external motion");
                    var result = await module.Recover(GameLauncher.Instance.Fsm).Completion;
                    Check(result.Status == EmberTransitionStatus.Completed, name+" in-place recovery only; not S4");
                    p = module.Controller; actor = p.GetComponent<WindwardFlagActor>(); target = p.GetComponent<PlayerLaunchTarget2D>();
                    await Wait(() => p.Context.JumpWindow.HasGroundSupport, name+" recovered support");
                    Check(!target.IsLaunching && !p.Context.ExternalMotion.HasTransientMotion, name+" no old launch restored");
                    Keys(Key.D); await Wait(() => p.Context.Input.Horizontal > .9f, name+" recovered input");
                }
                else
                {
                    await Wait(() => !target.IsLaunching, name+" launch terminates at roof");
                    Check(p.Context.Sensors.Shape.bounds.max.y <= roof.bounds.min.y+.04f, name+" no roof penetration");
                    Check(p.Context.Motor.Velocity.y <= .01f, name+" upward velocity stopped");
                    roof.enabled = false;
                }
                Keys();
                await Wait(() => p.Context.JumpWindow.HasGroundSupport && p.CurrentStateId == "idle"
                    && p.Context.Sensors.Ground != null && p.Context.Sensors.Shape.IsTouching(p.Context.Sensors.Ground)
                    && Mathf.Abs(p.Context.Motor.Velocity.y) < .01f && !target.IsLaunching
                    && !p.Context.VerticalMotion.HasFlightPolicy, name+" physical landing and stable baseline");
                Check(p.Capture("WindwardS3ContractProbe") != null, name+" stable snapshot available");
            }
            finally
            {
                SaveShortTrace(p, name);
                if (roof) roof.enabled = false;
                await Leave(p, actor.Session.SelfField);
            }
        }

        private static async UniTask ConsumeQualification(int side, bool sideways)
        {
            var p = await Enter(S3_PROBE_SCENE, S3_PROBE_CONFIG);
            var actor = p.GetComponent<WindwardFlagActor>();
            var target = p.GetComponent<PlayerLaunchTarget2D>();
            string name = $"qualification-{side}-{sideways}";
            var wall = Obstacle(p, name+"-wall", new Vector2(p.transform.position.x+side*2, 50), new Vector2(1, 104));
            Physics2D.SyncTransforms();
            var rows = new List<string> { PROBE_HEADER };
            double start = p.Context.MotionTrace.Time;
            int accepted = 0; bool callbackSawQualification = true, grounded = false, monitor = false;
            Action<LaunchRequest2D> onAccepted = _ => { accepted++; callbackSawQualification &= p.Context.Wall.VerticalAvailable; };
            target.Accepted += onAccepted;
            async UniTask Record()
            {
                double last = -1;
                while (monitor)
                {
                    if (last != p.Context.MotionTrace.Time)
                    {
                        last = p.Context.MotionTrace.Time;
                        grounded |= p.Context.JumpWindow.HasGroundSupport;
                        rows.Add(ProbeRow(p, target, start));
                    }
                    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                }
            }
            UniTask recording = UniTask.CompletedTask;
            try
            {
                Keys(SideKey(side), Key.Space); await Wait(() => p.CurrentStateId == "wall-slide", name+" first contact");
                Keys(SideKey(side)); await UniTask.Delay(60);
                Keys(SideKey(side), Key.Space);
                await Wait(() => p.Context.Wall.VerticalBranch && !p.Context.Wall.VerticalAvailable, name+" first consumption");
                monitor = true; recording = Record();
                for (int cycle = 0; cycle < 3; cycle++)
                {
                    await UniTask.Delay(40); Keys(SideKey(side));
                    await Wait(() => p.CurrentStateId == "wall-slide", name+" repeat contact "+cycle);
                    Keys(); await Wait(() => p.CurrentStateId == "fall", name+" free air "+cycle);
                    Check(!p.Context.Wall.VerticalAvailable && !grounded, name+" consumed before launch "+cycle);
                    var request = WindwardMechanismLaunch.ForPlayer(name+"-"+cycle,
                        sideways ? new Vector2(side*20, 10) : Vector2.up*20, 13f/60, !sideways);
                    Check(target.TryLaunch(null, request) == LaunchResult2D.Inactive
                        && !p.Context.Wall.VerticalAvailable && accepted == cycle, name+" inactive grants nothing "+cycle);
                    Check(target.TryLaunch(actor, request) == LaunchResult2D.Accepted
                        && p.Context.Wall.VerticalAvailable && callbackSawQualification && accepted == cycle+1,
                        name+" refresh visible before callback and return "+cycle);
                    Keys(SideKey(side));
                    await Wait(() => !target.IsLaunching && p.CurrentStateId == "wall-slide", name+" after launch "+cycle);
                    Keys(SideKey(side), Key.Space);
                    await Wait(() => p.Context.Wall.VerticalBranch && !p.Context.Wall.VerticalAvailable, name+" renewed vertical jump "+cycle);
                    Check(Mathf.Abs(p.Context.Motor.Velocity.x) < .01f && !grounded, name+" real vertical branch without landing "+cycle);
                }
                Evidence.Add($"OBS {name} cycles=3 accepted={accepted} callbackQualification={callbackSawQualification} interveningGround={grounded}");
                monitor = false; Keys(); wall.enabled = false;
                await Wait(() => p.Context.JumpWindow.HasGroundSupport && p.Context.Wall.VerticalAvailable, name+" landing control", 12);
            }
            finally
            {
                monitor = false; await recording; target.Accepted -= onAccepted;
                File.WriteAllLines("docs/implementation/evidence/" + RegressionTraceName(name) + ".tsv", rows);
                SaveShortTrace(p, name); wall.gameObject.SetActive(false);
                await Leave(p, actor.Session.SelfField);
            }
        }
    }
}
