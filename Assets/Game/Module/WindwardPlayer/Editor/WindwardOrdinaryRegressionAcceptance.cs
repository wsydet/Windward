using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Game.Player;
using Game.Player.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        public static void LaunchOrdinaryRegression(string only = "")
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Regression needs edit mode");
            PlayerSchemeWorkflow.Validate(AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(ORDINARY_SCHEME)));
            SessionState.SetString("Windward.S2.OrdinaryRegressionRun", "s2-ordinary-regression-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
            SessionState.SetString("Windward.S2.OrdinaryRegressionOnly", only);
            SessionState.SetBool("Windward.S2.NoCapture", true);
            SessionState.SetBool("Windward.S2.OrdinaryRegression", true);
            SessionState.SetBool("Windward.S2.OrdinaryRegressionReport", true);
            Launch();
        }

        private static string RegressionTraceName(string name) => SessionState.GetBool("Windward.S2.OrdinaryRegressionReport", false)
            ? SessionState.GetString("Windward.S2.OrdinaryRegressionRun", "ordinary-regression") + "-" + name : name;

        private static async UniTask VerifyOrdinaryRegression()
        {
            int oldRate = Application.targetFrameRate, oldSync = QualitySettings.vSyncCount;
            float step = Time.fixedDeltaTime;
            int failures = 0, completed = 0;
            string only = SessionState.GetString("Windward.S2.OrdinaryRegressionOnly", "");
            _feelComparisonScheme = AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(ORDINARY_SCHEME));
            Evidence.Add("OBS candidate=" + ((only.StartsWith("s3-mushroom:", StringComparison.Ordinal)||only.StartsWith("s3-carrier:", StringComparison.Ordinal))
                ? WAVE_TRAJECTORY_SCHEME : ORDINARY_SCHEME) + "; filter=" + only + "; fixedStep=" + step);
            async UniTask Case(string name, Func<UniTask> run)
            {
                if (!string.IsNullOrEmpty(only) && !only.Split(',').Any(filter => name.StartsWith(filter, StringComparison.Ordinal))) return;
                Evidence.Add("CASE BEGIN " + name);
                try { await run(); completed++; Evidence.Add("CASE PASS " + name); }
                catch (Exception error) { failures++; Evidence.Add("CASE FAIL " + name + "\n" + error); }
                finally
                {
                    Keys();
                    if (GameLauncher.IsValid && !GameLauncher.Instance.Fsm.Is<MainState>())
                    {
                        var cleanup = await GameLauncher.Instance.Fsm.RequestTransitionTo<MainState>().Completion;
                        Check(cleanup.Status == EmberTransitionStatus.Completed, "failed-case formal cleanup " + name);
                    }
                    File.WriteAllLines("docs/implementation/evidence/" + RegressionTraceName("progress") + ".txt", Evidence);
                }
            }
            try
            {
                if (only.StartsWith("s3-mushroom:", StringComparison.Ordinal))
                { await VerifyS3Mushrooms(only.Substring("s3-mushroom:".Length)); return; }
                if (only.StartsWith("s3-carrier:", StringComparison.Ordinal))
                { await VerifyS3CarrierProbes(only.Substring("s3-carrier:".Length)); return; }
                if (only.StartsWith("s3-consume:", StringComparison.Ordinal))
                { await VerifyS3Consumption(only.Substring("s3-consume:".Length)); return; }
                if (only.StartsWith("s3-contract:", StringComparison.Ordinal))
                { await VerifyS3ContractProbes(only.Substring("s3-contract:".Length)); return; }
                if (only.StartsWith("wave-trajectory:", StringComparison.Ordinal))
                { await VerifyWaveTrajectory(only); return; }
                if (only.StartsWith("flight-restore", StringComparison.Ordinal))
                {
                    await VerifyFlightRestoreCandidate(only);
                    return;
                }
                if (only.StartsWith("wall-restore", StringComparison.Ordinal))
                {
                    await VerifyWallRestoreCandidate(only);
                    return;
                }
                QualitySettings.vSyncCount = 0;
                foreach (int rate in new[] { 30, 120 })
                {
                    Application.targetFrameRate = rate;
                    foreach (int facing in new[] { -1, 1 })
                    foreach (int action in new[] { 0, 1, 2 })
                    {
                        string label = "corner-" + rate + "-" + facing + "-" + action;
                        await Case(label, () => CandidateCorner(label, facing, action));
                    }
                }
                foreach (int rate in new[] { 120, 240 })
                {
                    Application.targetFrameRate = rate;
                    foreach (bool toward in new[] { true, false })
                        await Case("wall-" + rate + "-" + toward, () => ShortWallCase(rate, 40, toward));
                    foreach (int mode in new[] { 0, 1, 2 })
                        await Case("edge-" + rate + "-" + mode, () => EdgeFlagCase(rate, mode));
                }
                foreach (int rate in new[] { 30, 240 })
                {
                    Application.targetFrameRate = rate;
                    await Case("route-" + rate, () => VerifyRestoreRoute("candidate", RegressionTraceName("route-" + rate)));
                }
                Application.targetFrameRate = 120;
                if (only == "manual-observer") await Case("manual-observer", VerifyManualObserverAudit);
                await Case("presentation", VerifyPresentation);
                foreach (int direction in new[] { -1, 1 })
                    await Case("base-visual-" + direction, () => CandidateBaseVisual(direction));
                if (only.Split(',').Any(filter => filter.StartsWith("timing", StringComparison.Ordinal)))
                {
                    Application.targetFrameRate = 30;
                    foreach (int direction in new[] { -1, 1 })
                    for (int repetition = 0; repetition < 3; repetition++)
                    {
                        string name = "timing-30-" + direction + "-" + repetition;
                        await Case(name, () => CandidateCorner(name,direction,1));
                    }
                }
                Check(Time.fixedDeltaTime == step, "regression keeps fixed timestep");
                Evidence.Add("OBS caseSummary passed=" + completed + " failed=" + failures);
                Check(completed > 0 && failures == 0, "all selected candidate regression cases pass");
            }
            finally { Keys(); Application.targetFrameRate = oldRate; QualitySettings.vSyncCount = oldSync; }
        }

        // action: ground wave, grounded flag jump, ordinary jump interrupted by air wave.
        private static async UniTask CandidateCorner(string label, int facing, int action)
        {
            var p = await Enter();
            var session = p.GetComponent<WindwardFlagActor>().Session;
            BoxCollider2D wall = null, roof = null;
            try
            {
                await Press(facing > 0 ? Key.D : Key.A); await UniTask.Delay(120);
                var bounds = p.Context.Sensors.Shape.bounds;
                float wallEdge = facing > 0 ? bounds.min.x - .05f : bounds.max.x + .05f;
                float roofBottom = bounds.max.y + (action == 2 ? .8f : .2f);
                wall = Obstacle(p, "CandidateRecoilWall", new Vector2(wallEdge-facing*.5f,bounds.center.y+2),new Vector2(1,8));
                roof = Obstacle(p,"CandidateCeiling",new Vector2(bounds.center.x,roofBottom+.5f),new Vector2(6,1));
                Physics2D.SyncTransforms();
                if (action == 2)
                {
                    Keys(Key.Space); await Wait(() => !p.Context.JumpWindow.HasGroundSupport,label+" ordinary airborne");
                    Check(p.Context.VerticalMotion.OrdinaryActive,label+" ordinary policy active before air action"); Keys();
                }
                Keys(Key.J); await Wait(() => session.InAction,label+" action entry"); Keys();
                Check(p.CurrentStateId == (action == 2 ? "windward-flag-air" : "windward-flag-ground"),label+" correct action leaf");
                Check(!p.Context.VerticalMotion.OrdinaryActive,label+" action cancels ordinary policy");
                if (action == 1) await QueueRegressionFlagJump(session,label);
                float top = float.MinValue, penetration = 0, dt = 0, maxDt = 0; int count = 0;
                double end = Time.realtimeSinceStartupAsDouble + 1;
                while (Time.realtimeSinceStartupAsDouble < end)
                {
                    await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
                    bounds = p.Context.Sensors.Shape.bounds;
                    top = Mathf.Max(top,bounds.max.y);
                    penetration = Mathf.Max(penetration,facing > 0 ? wallEdge-bounds.min.x : bounds.max.x-wallEdge);
                    dt += Time.unscaledDeltaTime; maxDt = Mathf.Max(maxDt,Time.unscaledDeltaTime); count++;
                }
                Keys();
                Evidence.Add(FormattableString.Invariant($"OBS {label} measuredFPS={count/dt:F2} maxFrameMs={maxDt*1000:F2} topMargin={roofBottom-top:F5} penetration={penetration:F5} origin={p.Context.VerticalMotion.Origin} state={p.CurrentStateId} winds={session.GeneratedCount} sounds={session.SoundCount} flagJumps={session.FlagJumpCount}"));
                Check(top <= roofBottom+.04f && penetration <= .04f,label+" no ceiling or recoil-wall penetration");
                Check(session.GeneratedCount == 1 && session.SoundCount == 1 && session.FlagJumpCount == (action == 1 ? 1 : 0),label+" one wind/sound and qualified flag jump");
                Check(!session.InAction && !session.CurrentAction.IsActive && !p.Context.VerticalMotion.OrdinaryActive,label+" no action or ordinary policy residue");
                wall.gameObject.SetActive(false); roof.gameObject.SetActive(false);
                await Wait(() => p.Context.JumpWindow.HasGroundSupport,label+" returns to ground");
                Keys(facing > 0 ? Key.D : Key.A); await UniTask.Delay(200);
                Check(p.Context.Motor.Velocity.x*facing > 0,label+" movement restored"); Keys();
            }
            finally
            {
                SaveShortTrace(p,label);
                if (wall) wall.gameObject.SetActive(false); if (roof) roof.gameObject.SetActive(false);
            }
            await Leave(p,session.SelfField);
        }

        // Feed the next real input update without another render-frame delay.
        // Never advances physics or changes gameplay eligibility/time windows.
        private static async UniTask QueueRegressionFlagJump(WindwardFlagSession session, string label)
        {
            bool queued = false, processed = false;
            float queuedElapsed = -1, processedElapsed = -1;
            Action before = () =>
            {
                if (InputState.currentUpdateType != InputUpdateType.Dynamic || queued || !session.InAction || session.ActionElapsed < session.Tuning.GenerateTime-Time.fixedDeltaTime*.5f) return;
                queuedElapsed = session.ActionElapsed; Keys(Key.Space); queued = true;
            };
            Action after = () =>
            {
                if (!queued || processed || !_keyboard.spaceKey.isPressed) return;
                processed = true; processedElapsed = session.ActionElapsed;
            };
            InputSystem.onBeforeUpdate += before; InputSystem.onAfterUpdate += after;
            try { await Wait(() => processed, label + " input processed", 2); }
            finally
            {
                InputSystem.onBeforeUpdate -= before; InputSystem.onAfterUpdate -= after;
                Evidence.Add(FormattableString.Invariant($"INPUT {label} queueActionTime={queuedElapsed:F5} processedActionTime={processedElapsed:F5} generate={session.Tuning.GenerateTime:F5} rebound={session.Tuning.ReboundTime:F5} freshness={session.Tuning.JumpInputAge:F5}"));
            }
        }

        private static async UniTask CandidateBaseVisual(int direction)
        {
            var p = await Enter();
            var view = p.GetComponentInChildren<PlayerAnimationView>();
            var seen = new HashSet<string>();
            var clips = _feelComparisonScheme.Animation.Slots.Where(s=>s.Clip != null).ToDictionary(s=>s.NodeId,
                s=>AnimationUtility.GetObjectReferenceCurveBindings(s.Clip).Where(b=>b.propertyName=="m_Sprite")
                    .SelectMany(b=>AnimationUtility.GetObjectReferenceCurve(s.Clip,b)).Select(f=>f.value).ToHashSet());
            int samples = 0; string last = null;
            async UniTask Observe(float seconds)
            {
                double until = Time.timeAsDouble + seconds;
                while (Time.timeAsDouble < until)
                {
                    string before = p.CurrentStateId;
                    await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
                    string state = p.CurrentStateId;
                    if (state != before) continue;
                    if (!clips.TryGetValue(state,out var frames) || !frames.Contains(view.Sprite.sprite))
                        throw new InvalidOperationException("Base visual mismatch state="+state+" sprite="+view.Sprite.sprite);
                    if (Mathf.Sign(view.VisualRoot.localScale.x) != (p.Context.Facing.FacesRight ? 1 : -1)
                        || p.transform.localScale.x != 1 || !view.Sprite.enabled || view.Sprite.color.a <= 0)
                        throw new InvalidOperationException("Base visual facing/renderer mismatch " + state);
                    if (Vector3.Distance(view.Sprite.transform.localPosition,new Vector3(-.4f,.425f,0)) > .001f)
                        throw new InvalidOperationException("Base sprite anchor mismatch " + state);
                    seen.Add(state); samples++;
                    string observed = state+"/"+view.Sprite.sprite.name;
                    if (last != observed) { last = observed; Evidence.Add("VISUAL direction="+direction+" "+observed+" anchor="+view.Sprite.transform.localPosition); }
                }
            }
            try
            {
                await Observe(.1f);
                Keys(direction > 0 ? Key.D : Key.A); await Observe(.2f); Keys(); await Observe(.25f);
                Keys(Key.Space); await Observe(.6f); Keys(); await Observe(.4f);
                Check(seen.Contains("jump") && seen.Contains("fall") && seen.Contains("idle"),"new ordinary jump rise/fall/idle rendered direction="+direction);
                Check(samples > 20,"base sprite mapping/facing/root/anchor valid samples="+samples+" direction="+direction);
            }
            finally { SaveShortTrace(p,"base-visual-"+direction); }
            await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);
        }
    }
}
