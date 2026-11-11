using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using Game.Player;
using Game.Player.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        public const string ORDINARY_SCHEME = "Assets/GameResource/Resources/Config/WindwardPlayer/WindwardOrdinaryJumpCandidate.asset";

        public static void LaunchOrdinaryCandidate()
        {
            SessionState.SetString("Windward.S2.OrdinaryRun", "s2-ordinary-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
            SessionState.SetBool("Windward.S2.NoCapture", true);
            SessionState.SetBool("Windward.S2.Ordinary", true);
            SessionState.SetBool("Windward.S2.OrdinaryReport", true);
            Launch();
        }

        private static string OrdinaryLabel(string label) => SessionState.GetString("Windward.S2.OrdinaryRun", "ordinary") + "-" + label;

        [MenuItem("Windward/Acceptance/S2 Ordinary Jump Keyboard Manual")]
        public static void LaunchOrdinaryKeyboard()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("请先结束当前试跑。");
            PlayerSchemeWorkflow.Validate(AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(ORDINARY_SCHEME)));
            SessionState.SetBool("Windward.S2.ManualOrdinaryFeel", true);
            LaunchKeyboard();
        }

        private static async UniTask VerifyOrdinaryCandidate()
        {
            int rate = Application.targetFrameRate, vsync = QualitySettings.vSyncCount;
            float fixedStep = Time.fixedDeltaTime;
            Vector4 retainedMove = default, retainedFlag = default, retainedWall = default;
            try
            {
                QualitySettings.vSyncCount = 0; Application.targetFrameRate = 120;
                var retained = AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(RESTORE_SCHEME));
                var candidate = AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(ORDINARY_SCHEME));
                PlayerSchemeWorkflow.Validate(candidate);
                var differences = PlayerSchemeWorkflow.Compare(retained, candidate);
                Check(differences.Count > 0 && differences.All(s => s.Contains("/_ordinaryJump.")), "formal diff contains ordinary-jump fields only");
                var sourceClosure = PlayerSchemeWorkflow.Configuration(retained).Values;
                Check(!PlayerSchemeWorkflow.Configuration(candidate).Values.Any(sourceClosure.Contains), "complete candidate has independent configuration closure");
                Evidence.Add("OBS ordinary spec=" + JsonUtility.ToJson(candidate.Feel.Jump.OrdinaryJump));
                string subset = SessionState.GetString("Windward.S2.OrdinarySubset", "");
                SessionState.EraseString("Windward.S2.OrdinarySubset");
                if (!string.IsNullOrEmpty(subset))
                {
                    _feelComparisonScheme = candidate;
                    Evidence.Add("OBS incremental subset=" + subset + "; retained A/B remains in 20261019-160543 report");
                    foreach (int target in subset == "rates" ? new[] { 30, 240 } : new[] { 120 })
                    {
                        Application.targetFrameRate = target;
                        foreach (int hold in new[] { 40, 120, 600 }) await OrdinaryFlight("candidate-" + target + "-" + hold, hold, true);
                    }
                    if (subset != "rates")
                    {
                        await OrdinaryFlight("candidate-final-flag", -1, true);
                        await VerifyRestoreRoute("candidate", OrdinaryLabel("route"));
                    }
                    Check(Time.fixedDeltaTime == fixedStep, "candidate leaves physics timestep unchanged");
                    return;
                }
                foreach (bool changed in new[] { false, true })
                {
                    string label = changed ? "candidate" : "retained";
                    _feelComparisonScheme = changed ? candidate : retained;
                    var movement = await OrdinaryMovement(label);
                    var flag = await OrdinaryFlight(label + "-flag", -1, changed);
                    var wall = await OrdinaryWall(label);
                    if (!changed) { retainedMove = movement; retainedFlag = flag; retainedWall = wall; }
                    else
                    {
                        Check((movement - retainedMove).magnitude < .25f, "ground and airborne inertia preserved versus retained scheme");
                        Check(Mathf.Abs(flag.x - retainedFlag.x) < .08f && Mathf.Abs(flag.y - retainedFlag.y) < .04f && Mathf.Abs(flag.z - retainedFlag.z) < .04f, "flag trajectory height/rise/fall preserved");
                        Check(Mathf.Abs(wall.x-retainedWall.x) < .03f && Mathf.Abs(wall.y-retainedWall.y) < .03f && Mathf.Abs(wall.z-retainedWall.z) < .08f, "wall launch and ascent preserved");
                    }
                    foreach (int hold in new[] { 40, 600 }) await OrdinaryFlight(label + "-" + hold, hold, changed);
                }
                await VerifyRestoreRoute("candidate", OrdinaryLabel("route"));
                Check(Time.fixedDeltaTime == fixedStep, "candidate leaves physics timestep unchanged");
            }
            finally
            {
                Keys(); Application.targetFrameRate = rate; QualitySettings.vSyncCount = vsync;
                // Even a failed route must return through the formal session teardown.
                if (Ember.Core.GameLauncher.IsValid && !Ember.Core.GameLauncher.Instance.Fsm.Is<Ember.Core.MainState>())
                    await Ember.Core.GameLauncher.Instance.Fsm.RequestTransitionTo<Ember.Core.MainState>().Completion;
            }
        }

        private static async UniTask<Vector4> OrdinaryMovement(string label)
        {
            var p = await Enter();
            var session = p.GetComponent<WindwardFlagActor>().Session;
            try
            {
                await HoldKeys(.3f, Key.D);
                float speed = p.Context.Motor.Velocity.x, x = p.transform.position.x;
                Keys(); await UniTask.Delay(300);
                float stop = p.transform.position.x - x;
                Check(Mathf.Abs(speed-10) < .01f && Mathf.Abs(p.Context.Motor.Velocity.x) < .01f, label + " ground speed10 and stop");
                await Press(Key.J); await QueueRegressionFlagJump(session, label + " inertia flag setup");
                await Wait(() => session.FlagJumpCount == 1, label + " inertia special airborne");
                Keys(Key.D); await UniTask.Delay(120);
                float before = p.Context.Motor.Velocity.x;
                double beforeTime = p.Context.MotionTrace.Time;
                Keys(); await UniTask.Delay(40);
                float after = p.Context.Motor.Velocity.x;
                double physicsElapsed = p.Context.MotionTrace.Time - beforeTime;
                float measuredBraking = (float)((Mathf.Abs(before) - Mathf.Abs(after)) / physicsElapsed);
                Evidence.Add(FormattableString.Invariant($"OBS {label} movement speed={speed:F5} stop={stop:F5} airBefore={before:F5} airAfterRequested40={after:F5} actualPhysicsSeconds={physicsElapsed:F5} measuredBraking={measuredBraking:F5}"));
                Check(!p.Context.JumpWindow.HasGroundSupport && before*after > 0 && Mathf.Abs(after) < Mathf.Abs(before), label + " airborne recoil brakes without instant stop");
                Check(physicsElapsed > 0 && Mathf.Abs(measuredBraking - 60) < .05f, label + " actual fixed-step airborne braking is 60");
                return new Vector4(speed, stop, measuredBraking, 0);
            }
            finally { FeelTrace(p, OrdinaryLabel(label+"-movement")); await Leave(p, session.SelfField); }
        }

        private static async UniTask<Vector4> OrdinaryFlight(string label, int hold, bool changed)
        {
            var p = await Enter();
            var session = p.GetComponent<WindwardFlagActor>().Session;
            try
            {
                if (hold < 0) { await Press(Key.J); await Wait(() => session.ActionElapsed >= .12f, label+" flag preparation"); }
                float y = p.transform.position.y, peak = y;
                double request = Time.timeAsDouble, apex = request;
                double traceStart = p.Context.MotionTrace.Time;
                float frameSum = 0, maxFrame = 0; int frames = 0;
                Keys(Key.Space);
                await Wait(() => !p.Context.JumpWindow.HasGroundSupport, label+" airborne");
                double airborne = Time.timeAsDouble;
                Check(hold < 0 ? !p.Context.VerticalMotion.OrdinaryActive : p.Context.VerticalMotion.OrdinaryActive == changed, label+" flight source isolated");
                Evidence.Add("OBS " + label + " origin=" + p.Context.VerticalMotion.Origin);
                while (!p.Context.JumpWindow.HasGroundSupport)
                {
                    if (p.transform.position.y > peak) { peak = p.transform.position.y; apex = Time.timeAsDouble; }
                    if (hold < 0 || Time.timeAsDouble >= request + hold/1000.0) Keys();
                    if (Time.timeAsDouble-request > 3) throw new TimeoutException(label+" landing");
                    await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
                    frameSum += Time.unscaledDeltaTime; maxFrame = Mathf.Max(maxFrame, Time.unscaledDeltaTime); frames++;
                }
                Keys();
                float height = peak-y, rise = (float)(apex-airborne), fall = (float)(Time.timeAsDouble-apex);
                Evidence.Add(FormattableString.Invariant($"OBS {label} holdMs={hold} height={height:F5} rise={rise:F5} fall={fall:F5} air={rise+fall:F5} inputToAir={airborne-request:F5} fixedDt={Time.fixedDeltaTime:F5} fps={frames/frameSum:F2} maxFrameMs={maxFrame*1000:F2}"));
                var trace = p.Context.MotionTrace;
                var flight = Enumerable.Range(0,trace.Count).Select(i=>trace[i]).Where(s=>s.Time >= traceStart).SkipWhile(s=>s.Velocity.y <= 0).ToArray();
                Check(flight.Length > 2 && flight.Last().State == "idle", label + " full fixed-step flight captured");
                var peakSample = flight.OrderByDescending(s=>s.Position.y).First();
                var landingSample = flight.Skip(1).First(s => s.State == "idle");
                height = peakSample.Position.y-y;
                rise = (float)(peakSample.Time-flight[0].Time);
                fall = (float)(landingSample.Time-peakSample.Time);
                Evidence.Add(FormattableString.Invariant($"PHYS {label} height={height:F5} rise={rise:F5} fall={fall:F5} air={rise+fall:F5} start={flight[0].Time:F5} apex={peakSample.Time:F5} land={landingSample.Time:F5}"));
                if (hold < 0) Check(session.FlagJumpCount == 1 && session.GeneratedCount == 1 && session.SoundCount == 1, label+" single flag jump wind and sound");
                else if (changed)
                {
                    Check(height > (hold == 40 ? 1.3f : hold == 120 ? 1.8f : 3.7f) && height < (hold == 40 ? 1.95f : hold == 120 ? 3.4f : 4.3f), label+" original-reference height envelope");
                    Check(rise > (hold == 40 ? .10f : hold == 120 ? .16f : .30f) && rise < (hold == 40 ? .23f : hold == 120 ? .35f : .43f), label+" original-reference ascent envelope");
                    Check(fall > (hold == 40 ? .11f : hold == 120 ? .16f : .27f) && fall < (hold == 40 ? .23f : hold == 120 ? .35f : .40f), label+" original-reference descent envelope");
                }
                return new Vector4(height,rise,fall,0);
            }
            finally { FeelTrace(p, OrdinaryLabel(label)); await Leave(p, session.SelfField); }
        }

        private static async UniTask<Vector4> OrdinaryWall(string label)
        {
            var p = await Enter();
            var wall = Obstacle(p, "OrdinaryIsolationWall", new Vector2(-10,5),new Vector2(1,10));
            Physics2D.SyncTransforms();
            try
            {
                Keys(Key.A,Key.Space); await Wait(() => p.CurrentStateId == "wall-slide",label+" wall contact");
                Keys(Key.A); await UniTask.Delay(30);
                Keys(Key.Space); await Wait(() => p.CurrentStateId == "wall-jump",label+" wall launch");
                Check(!p.Context.VerticalMotion.OrdinaryActive && p.Context.VerticalMotion.Origin == PlayerFlightOrigin.WallJump,label+" wall clears ordinary source");
                double sampleTime = p.Context.MotionTrace.Time;
                await UniTask.Delay(40); Keys(); await UniTask.Delay(160);
                var trace = p.Context.MotionTrace;
                await Wait(() => trace.Count > 0 && trace[trace.Count - 1].Time >= sampleTime + .24,
                    label + " wall physics sample coverage");
                var samples = Enumerable.Range(0, trace.Count).Select(i => trace[i]).Where(s => s.Time >= sampleTime - .001f).ToArray();
                var first = samples.First();
                var end = samples.OrderBy(s => Math.Abs(s.Time - first.Time - .2)).First();
                float vx = first.Velocity.x, vy = first.Velocity.y, ascent = end.Position.y - first.Position.y;
                Check(Math.Abs(end.Time - first.Time - .2) < .001, label + " wall comparison uses exactly 200ms of physics samples");
                Evidence.Add(FormattableString.Invariant($"OBS {label} wall vx={vx:F5} vy={vy:F5} ascent200={ascent:F5}"));
                Check(vx > 0 && vy > 0 && ascent > 0,label+" outward upward wall jump");
                return new Vector4(vx,vy,ascent,0);
            }
            finally { FeelTrace(p,OrdinaryLabel(label+"-wall")); wall.gameObject.SetActive(false); await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField); }
        }
    }
}
