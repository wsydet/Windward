using System;
using Cysharp.Threading.Tasks;
using Game.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        public static void LaunchJumpRhythm()
        {
            SessionState.SetBool("Windward.S2.NoCapture", true);
            SessionState.SetBool("Windward.S2.Rhythm", true);
            SessionState.SetBool("Windward.S2.RhythmReport", true);
            Launch();
        }

        private static async UniTask VerifyJumpRhythm()
        {
            double retainedSpecialHeight = 0, retainedSpecialAir = 0;
            foreach (bool diagnostic in new[] { false, true })
            {
                string label = diagnostic ? "rhythm-diagnostic" : "rhythm-retained";
                _feelComparisonScheme = AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(diagnostic
                    ? "Assets/GameResource/Resources/Config/WindwardPlayer/WindwardJumpRhythmDiagnostic.asset" : RESTORE_SCHEME));
                Check(_feelComparisonScheme != null, label + " explicit scheme");
                foreach (int hold in new[] { 40, 600, -1 })
                {
                    var p = await Enter();
                    var session = p.GetComponent<WindwardFlagActor>().Session;
                    try
                    {
                        Check(Mathf.Approximately(p.Context.Feel.MoveSpeed, 10), label + " retains movement speed");
                        if (hold == -1)
                        {
                            await Press(Key.J);
                            await Wait(() => session.ActionElapsed >= .12f, "rhythm flag preparation");
                        }
                        float origin = p.transform.position.y, peak = origin;
                        double request = Time.timeAsDouble, airborne = request, apex = request;
                        Keys(Key.Space);
                        await Wait(() => !p.Context.JumpWindow.HasGroundSupport, "rhythm airborne");
                        airborne = Time.timeAsDouble;
                        while (!p.Context.JumpWindow.HasGroundSupport)
                        {
                            if (p.transform.position.y > peak) { peak = p.transform.position.y; apex = Time.timeAsDouble; }
                            if (hold == -1 || Time.timeAsDouble >= request + hold / 1000.0) Keys();
                            if (Time.timeAsDouble - request > 3) throw new TimeoutException("rhythm landing");
                            await UniTask.Yield();
                        }
                        Keys();
                        double duration = Time.timeAsDouble - airborne;
                        Evidence.Add(FormattableString.Invariant($"OBS {label} hold={hold} height={peak-origin:F5} rise={apex-airborne:F5} fall={Time.timeAsDouble-apex:F5} air={duration:F5} inputToAir={airborne-request:F5} dt={Time.fixedDeltaTime:F5} gravity={p.Context.Feel.GravityScale:F5}"));
                        if (hold == -1)
                        {
                            Check(session.FlagJumpCount == 1 && session.GeneratedCount == 1 && session.SoundCount == 1, label + " special accepted once");
                            if (!diagnostic) { retainedSpecialHeight = peak-origin; retainedSpecialAir = duration; }
                            else
                            {
                                bool preserved = Math.Abs(peak-origin-retainedSpecialHeight) < .1 && Math.Abs(duration-retainedSpecialAir) < .05;
                                Evidence.Add((preserved ? "PASS " : "FAIL ") + "candidate special trajectory preservation; retainedHeight=" + retainedSpecialHeight + " retainedAir=" + retainedSpecialAir);
                            }
                        }
                    }
                    finally { FeelTrace(p, label + "-" + hold); }
                    await Leave(p, session.SelfField);
                }
                // Same inherited original-route input as the retained candidate; failures are evidence, not acceptance.
                if (diagnostic)
                {
                    try { await VerifyRestoreRoute("candidate", "rhythm-diagnostic-route"); Evidence.Add("PASS rhythm diagnostic original local route"); }
                    catch (Exception error) { Evidence.Add("FAIL rhythm diagnostic original local route: " + error.Message); Keys(); }
                }
            }
        }
    }
}
