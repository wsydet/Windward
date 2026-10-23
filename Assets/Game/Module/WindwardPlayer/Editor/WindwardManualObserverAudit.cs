using System;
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
        // An isolated synthetic diagnostic of the passive recorder, never a physical-input PASS.
        private static async UniTask VerifyManualObserverAudit()
        {
            string only = SessionState.GetString("Windward.S2.ObserverOnly", "");
            SessionState.EraseString("Windward.S2.ObserverOnly");
            foreach (string kind in new[] { "short", "long", "air-wave", "flag-jump", "wall-toward" })
            {
                if (only.Length > 0 && kind != only) continue;
                var p = await Enter();
                var session = p.GetComponent<WindwardFlagActor>().Session;
                string path = "docs/implementation/evidence/" + RegressionTraceName("observer-" + kind) + ".tsv";
                BoxCollider2D wall = null;
                StartManualObservation(p, path, true, "SYNTHETIC recorder diagnostic; not physical keyboard acceptance");
                double start = p.Context.MotionTrace.Time;
                try
                {
                    if (kind == "wall-toward")
                    {
                        wall = Obstacle(p, "ObserverAuditWall", new Vector2(-10, 5), new Vector2(1, 10));
                        Physics2D.SyncTransforms();
                        Keys(Key.A, Key.Space); await Wait(() => p.CurrentStateId == "wall-slide", "audit wall contact");
                        Keys(Key.A); await UniTask.Delay(80);
                        double wallRequest = p.Context.MotionTrace.Time;
                        Keys(Key.A, Key.Space);
                        await Wait(() => Enumerable.Range(0, p.Context.MotionTrace.Count)
                            .Any(i => p.Context.MotionTrace[i].Time >= wallRequest - .001
                                && p.Context.MotionTrace[i].State == "wall-jump"), "audit wall launch recorded");
                        await UniTask.Delay(50); Keys(Key.A); await UniTask.Delay(650); Keys();
                    }
                    else if (kind == "flag-jump")
                    {
                        Keys(Key.J); await Wait(() => session.InAction, "audit ground wave"); Keys();
                        await QueueRegressionFlagJump(session, "observer flag jump");
                        await Wait(() => session.FlagJumpCount == 1, "audit accepted flag jump"); Keys();
                    }
                    else
                    {
                        Keys(Key.Space); await Wait(() => _keyboard.spaceKey.isPressed, "audit jump press processed");
                        await UniTask.Delay(kind == "short" ? 40 : kind == "long" ? 600 : 120); Keys();
                        if (kind == "air-wave")
                        {
                            await UniTask.Delay(60); Keys(Key.J);
                            await Wait(() => session.InAction, "audit air wave"); Keys();
                        }
                    }
                    if (kind != "wall-toward")
                    {
                        await Wait(() => !p.Context.JumpWindow.HasGroundSupport || p.CurrentStateId == "fall", "audit airborne " + kind);
                        // Support may still reflect the departure step when external launch enters Fall.
                        // Require the actual landing leaf, not a one-step stale support flag.
                        await Wait(() => p.Context.JumpWindow.HasGroundSupport && p.CurrentStateId == "idle" && !session.InAction, "audit landing " + kind);
                    }
                    await UniTask.Delay(80);
                    var rows = File.ReadAllLines(path).Skip(2).Select(s => s.Split('\t')).ToArray();
                    Check(rows.Any(r => r[3] == "True") && rows.Any(r => r[3] == "False"), kind + " recorder captures press and release in gameplay input buffer");
                    Check(rows.All(r => r[12] == "Dynamic" || r[12] == "Fixed"), kind + " recorder excludes editor input buffer");
                    if (kind == "wall-toward") Check(rows.Any(r => r[2] == "-1"), "recorder captures held direction");
                    if (kind == "air-wave" || kind == "flag-jump")
                    {
                        Check(rows.Any(r => r[4] == "True"), kind + " recorder captures J");
                        Check(session.GeneratedCount == 1 && session.SoundCount == 1 && session.FlagJumpCount == (kind == "flag-jump" ? 1 : 0), kind + " one accepted wind/sound with correct flag jump count");
                    }
                    var trace = p.Context.MotionTrace;
                    var samples = Enumerable.Range(0, trace.Count).Select(i => trace[i]).Where(s => s.Time >= start).ToArray();
                    var falling = samples.Where(s => s.State == "fall" && s.Velocity.y < 0).ToArray();
                    if (kind != "wall-toward") Check(falling.Length > 0 && samples.Last().State == "idle", kind + " full descent and landing recorded");
                    Evidence.Add("DIAGNOSTIC " + kind + " rows=" + rows.Length + " samples=" + samples.Length
                        + " fallingGravityScales=" + string.Join(",", falling.Select(s => s.Gravity.ToString("F5")).Distinct())
                        + " minVy=" + samples.Min(s => s.Velocity.y).ToString("F5") + "; restoration feel NOT signed off");
                }
                finally
                {
                    InputSystem.onAfterUpdate -= ObserveXbox; _manualPlayer = null; Keys();
                    if (wall) wall.gameObject.SetActive(false);
                    await Leave(p, session.SelfField);
                }
            }
        }
    }
}
