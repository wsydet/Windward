using System;
using System.IO;
using System.Linq;
using System.Text;
using Cysharp.Threading.Tasks;
using Game.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        private static PlayerScheme _feelComparisonScheme;
        private const string RESTORE_SCHEME = "Assets/GameResource/Resources/Config/WindwardPlayer/WindwardRestoreFeelCandidate.asset";

        public static void LaunchFeelComparison()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardFeelAcceptance.LaunchFeelComparison");

            SessionState.SetBool("Windward.S2.NoCapture", true);
            SessionState.SetBool("Windward.S2.FeelCompare", true);
            SessionState.SetBool("Windward.S2.FeelCompareReport", true);
            Launch();
        }

        private static void FeelTrace(PlayerController player, string label)
        {
            var trace = player.Context.MotionTrace;
            var text = new StringBuilder("time\tx\ty\tvx\tvy\tstate\n");
            for (int i = 0; i < trace.Count; i++)
            {
                var s = trace[i];
                text.AppendLine(FormattableString.Invariant($"{s.Time:F6}\t{s.Position.x:F6}\t{s.Position.y:F6}\t{s.Velocity.x:F6}\t{s.Velocity.y:F6}\t{s.State}"));
            }
            Directory.CreateDirectory("docs/implementation/evidence/restore-feel");
            File.WriteAllText("docs/implementation/evidence/restore-feel/" + label + ".tsv", text.ToString());
        }

        private static async UniTask VerifyFeelComparison()
        {
            bool candidateOnly = SessionState.GetBool("Windward.S2.FeelCandidateOnly", false);
            SessionState.EraseBool("Windward.S2.FeelCandidateOnly");
            foreach (string label in candidateOnly ? new[] { "candidate" } : new[] { "baseline", "candidate" })
            {
                _feelComparisonScheme = label == "candidate" ? AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(RESTORE_SCHEME)) : null;
                if (SessionState.GetBool("Windward.S2.FeelRouteResume", false))
                {
                    SessionState.EraseBool("Windward.S2.FeelRouteResume");
                    Evidence.Add("OBS prior A/B and candidate air/special evidence retained; resume candidate route only");
                    await VerifyRestoreRoute(label);
                    continue;
                }
                if (label == "baseline" && SessionState.GetBool("Windward.S2.FeelResume", false))
                {
                    SessionState.EraseBool("Windward.S2.FeelResume");
                    Evidence.Add("OBS baseline measurements retained in s2-restore-feel-gap-setup-failed.txt; rerun only route");
                    await VerifyRestoreRoute(label);
                    continue;
                }
                PlayerController player;
                if (SessionState.GetBool("Windward.S2.FeelResumeAir", false))
                {
                    SessionState.EraseBool("Windward.S2.FeelResumeAir");
                    Evidence.Add("OBS movement/jump results retained in previous comparison reports; resume free-air and route only");
                    goto AirAndSpecial;
                }
                player = await Enter();
                try
                {
                    Check(Mathf.Approximately(player.Context.Feel.MoveSpeed, label == "candidate" ? 10 : 5), label + " frozen speed");
                    double start = player.Context.MotionTrace.Time;
                    await HoldKeys(.3f, Key.D);
                    float speed = player.Context.Motor.Velocity.x;
                    float x = player.transform.position.x;
                    Keys(); await UniTask.Delay(300);
                    Evidence.Add(FormattableString.Invariant($"OBS {label} ground speed={speed:F3} stoppingDistance={player.transform.position.x-x:F4} start={start:F3}"));
                    Check(Mathf.Abs(speed - player.Context.Feel.MoveSpeed) < .01f && Mathf.Abs(player.Context.Motor.Velocity.x) < .01f, label + " reaches speed and stops");
                    await HoldKeys(.25f, Key.A); await HoldKeys(.25f, Key.D); Keys(); await UniTask.Delay(250);
                    Check(Mathf.Abs(player.Context.Motor.Velocity.x) < .01f, label + " reverse and stop");
                }
                finally { FeelTrace(player, label + "-move"); }
                await Leave(player, null);

                foreach (int hold in new[] { 40, 600 })
                {
                    player = await Enter();
                    try
                    {
                        float y = player.transform.position.y, peak = y;
                        double start = Time.timeAsDouble;
                        Keys(Key.Space);
                        await Wait(() => !player.Context.JumpWindow.HasGroundSupport, "normal jump leaves ground");
                        double release = start + hold / 1000.0;
                        while (!player.Context.JumpWindow.HasGroundSupport)
                        {
                            peak = Mathf.Max(peak, player.transform.position.y);
                            if (Time.timeAsDouble >= release) Keys();
                            if (Time.timeAsDouble - start > 3) throw new TimeoutException("jump landing");
                            await UniTask.Yield();
                        }
                        Keys();
                        float height = peak - y;
                        Evidence.Add(FormattableString.Invariant($"OBS {label} holdRequestMs={hold} height={height:F4} airtime={Time.timeAsDouble-start:F4}"));
                        Check(height > (hold == 40 ? .3f : 3f), label + " normal jump " + hold);
                        if (label == "candidate") Check(hold == 40 ? height > 1 && height < 2.1f : height > 3.7f && height < 4.3f, "candidate old-reference height envelope " + hold);
                    }
                    finally { FeelTrace(player, label + "-jump-" + hold); }
                    await Leave(player, null);
                }

                AirAndSpecial:
                player = await Enter();
                try
                {
                    Keys(Key.Space); await UniTask.Delay(100);
                    Keys(Key.Space, Key.D); await UniTask.Delay(120);
                    var airTrace = player.Context.MotionTrace;
                    float speed = airTrace[airTrace.Count - 1].Velocity.x;
                    Keys(Key.Space); await UniTask.Delay(40);
                    float after = airTrace[airTrace.Count - 1].Velocity.x;
                    Check(player.Context.Sensors.LeftWall == null && player.Context.Sensors.RightWall == null, label + " air probe has no wall contact");
                    Evidence.Add(FormattableString.Invariant($"OBS {label} airBeforeRelease={speed:F3} after40ms={after:F3}"));
                    Check(label == "candidate" ? after > 0 && after < speed : Mathf.Abs(after) < .01f, label + " air braking mode");
                    Keys(); await Wait(() => player.Context.JumpWindow.HasGroundSupport, "air braking lands");
                }
                finally { FeelTrace(player, label + "-air"); }
                await Leave(player, null);

                player = await Enter();
                var session = player.GetComponent<WindwardFlagActor>().Session;
                try
                {
                    await Press(Key.J); await Wait(() => session.ActionElapsed >= .12f, "flag jump preparation");
                    Keys(Key.Space); await Wait(() => session.FlagJumpCount == 1, "special jump accepted");
                    var trace = player.Context.MotionTrace;
                    float maxY = 0;
                    for (int i = 0; i < trace.Count; i++) maxY = Mathf.Max(maxY, trace[i].Velocity.y);
                    Evidence.Add("OBS " + label + " special launch maxY=" + maxY);
                    Check(maxY >= 13.3f && maxY <= 14.01f, label + " special launch preserved at 14");
                    Keys(); await Wait(() => player.Context.JumpWindow.HasGroundSupport, "special lands");
                    Check(session.GeneratedCount == 1 && session.SoundCount == 1, label + " special single wind and audio");
                }
                finally { FeelTrace(player, label + "-special"); }
                await Leave(player, session.SelfField);
                await VerifyRestoreRoute(label);
            }
        }

        private static async UniTask VerifyRestoreRoute(string label, string traceLabel = null)
        {
            var p = await Enter("Assets/Game/Development/Windward/WindwardFlagRoute.unity", "Assets/Game/Development/Windward/WindwardFlagRouteConfig.asset");
            var session = p.GetComponent<WindwardFlagActor>().Session;
            try
            {
                Keys(Key.D); await Wait(() => p.transform.position.x >= -12, "first stair approach");
                await RouteJumpUntil(p, -8.5f, "first stair cross");
                await Wait(() => p.Context.JumpWindow.HasGroundSupport, "first stair landing");
                Check(p.Context.Sensors.Shape.bounds.min.y >= -5.3f, label + " original stair 1");
                await UniTask.Delay(100);
                await RouteJumpUntil(p, -4.5f, "second stair cross");
                await Wait(() => p.Context.JumpWindow.HasGroundSupport, "second stair landing");
                Check(p.Context.Sensors.Shape.bounds.min.y >= -4.3f, label + " original stair 2");
                float brakingDistance = p.Context.Feel.Accelerated ? p.Context.Feel.MoveSpeed * p.Context.Feel.MoveSpeed / (2 * p.Context.Feel.Braking) : 0;
                Keys(Key.D); await Wait(() => p.transform.position.x >= -1.7f - brakingDistance, "gap approach with braking distance"); Keys(); await UniTask.Delay(200);
                await Press(Key.A); await Press(Key.J);
                Check(p.Context.JumpWindow.HasGroundSupport, label + " gap flag supported");
                if (SessionState.GetBool("Windward.S2.OrdinaryRegressionReport", false)) await QueueRegressionFlagJump(session, "route flag");
                else { await Wait(() => session.ActionElapsed >= .12f, "gap flag window"); Keys(Key.Space); }
                await Wait(() => session.FlagJumpCount == 1, "gap flag jump");
                Keys(Key.D, Key.Space); await Wait(() => p.transform.position.x >= 3.2f, "gap crosses"); Keys();
                await Wait(() => p.Context.JumpWindow.HasGroundSupport, "gap landing");
                Check(p.Context.Sensors.Shape.bounds.min.y >= -3.3f, label + " original flag gap");
                Keys(Key.D); await Wait(() => p.transform.position.x >= 4.7f, "wall approach");
                await HoldKeys(label == "candidate" ? .1f : .2f, Key.D, Key.Space); Keys(Key.D);
                await Wait(() => p.CurrentStateId == "wall-slide", "original wall contact");
                Keys(Key.D, Key.Space); await Wait(() => p.CurrentStateId == "wall-jump", "real wall jump");
                await Wait(() => p.transform.position.x >= 6.5f && p.Context.Sensors.Shape.bounds.min.y >= -.3f, "wall top reached", 4);
                Keys(); await Wait(() => p.Context.JumpWindow.HasGroundSupport, "wall top landing");
                Check(p.transform.position.x >= 6 && p.transform.position.x <= 8.5f && p.Context.Sensors.Shape.bounds.min.y >= -.3f, label + " original wall top");
            }
            finally { FeelTrace(p, traceLabel ?? label + "-route"); }
            await Leave(p, session.SelfField);
        }

        // Queue release at the next actual input update, without another render-frame
        // continuation delay. This changes only the synthetic driver, never physics or rules.
        private static async UniTask RouteJumpUntil(PlayerController p, float boundary, string label)
        {
            bool released = false;
            Action before = () =>
            {
                if (UnityEngine.InputSystem.LowLevel.InputState.currentUpdateType !=
                    UnityEngine.InputSystem.LowLevel.InputUpdateType.Dynamic || released || p.transform.position.x <= boundary) return;
                Evidence.Add(FormattableString.Invariant($"INPUT {label} releaseAtX={p.transform.position.x:F5} boundary={boundary:F5} physicsTime={p.Context.MotionTrace.Time:F5}"));
                Keys(); released = true;
            };
            InputSystem.onBeforeUpdate += before;
            try { Keys(Key.D, Key.Space); await Wait(() => released, label); }
            finally { InputSystem.onBeforeUpdate -= before; Keys(); }
        }
    }
}
