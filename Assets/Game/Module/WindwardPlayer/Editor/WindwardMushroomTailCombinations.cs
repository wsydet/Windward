using System;
using System.IO;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Game.Player;
using Game.WindwardWind;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        // Actual product wind fields/receiver and mushroom public entry; deliberately large
        // trigger bounds isolate composition. Original trigger geometry/routes have separate cases.
        private static async UniTask MushroomTailCombination(int side, int mode)
        {
            var p = await Enter(S3_PROBE_SCENE, S3_PROBE_CONFIG);
            var actor = p.GetComponent<WindwardFlagActor>();
            var target = p.GetComponent<PlayerLaunchTarget2D>();
            var receiver = p.GetComponent<WindwardWindReceiver>();
            var zone = Mushroom(p, "p06-combination", true, side);
            var fields = new List<WindwardWindField>();
            var contacts = new List<ContactPoint2D>();
            var rows = new List<string> { "time\tstate\thold\ttail\tlatch\tinputX\tjumpHeld\tselfX\tselfY\tworldVX\tworldVY\twind\tgravity\tcontacts" };
            string name = $"p06-combo-{side}-{mode}";
            BoxCollider2D roof = null;
            double rt = Time.realtimeSinceStartupAsDouble;
            int frames = Time.frameCount, checkedSteps = 0, holdSteps = 0, tailSteps = 0, heldTail = 0;
            try
            {
                Keys(SideKey(side), Key.Space);
                await Wait(() => !p.Context.JumpWindow.HasGroundSupport &&
                    p.Context.ExternalMotion.SelfVelocity.x * side >= 9.9f, name + " running ordinary jump");
                void Wind(int direction, bool strong)
                {
                    var field = Field(actor.Session, p, direction, strong);
                    field.GetComponent<BoxCollider2D>().size = new Vector2(80, 80);
                    fields.Add(field);
                }
                Wind(side, true);
                if (mode >= 2) Wind(-side, mode == 2);
                if (mode >= 3 && mode != 5) Wind(side, false);
                // Mountain PlayerControl.cs 273..315: both weak directions cancel;
                // one opposite weak direction alone reduces the strong source from 8 to 3.
                float expectedWind = mode == 2 ? 0 : mode == 5 ? side * 3 : side * 8;
                if (mode == 4)
                    roof = Obstacle(p, name + "-roof",
                        new Vector2(p.transform.position.x, p.Context.Sensors.Shape.bounds.max.y + 2),
                        new Vector2(50, .5f));
                Physics2D.SyncTransforms();
                await Wait(() => receiver.ContactCount == fields.Count, name + " actual product wind contacts");
                Check(Mathf.Abs(receiver.Velocity - expectedWind) < .001f, name + " old wind formula");
                Check(zone.TryEnter(p.Context.Sensors.Shape), name + " mushroom accepted in wind");
                double start = p.Context.MotionTrace.Time, last = start;
                bool sawLatchRelease = false, sawRoof = false, wasTail = false;
                float priorY = 0;
                int phase = -1;
                while (p.Context.MotionTrace.Time < start + .70)
                {
                    if (Time.realtimeSinceStartupAsDouble - rt > 9) throw new TimeoutException(name);
                    float elapsed = (float)(p.Context.MotionTrace.Time - start);
                    // Hold action keys during suppression, release, then make a fresh Space press
                    // in the tail. Horizontal reverse/release must still follow approved air control.
                    int next = elapsed < .24f ? 0 : elapsed < .30f ? 1 : elapsed < .52f ? 2 : 3;
                    if (next != phase)
                    {
                        phase = next;
                        if (phase == 0) Keys(SideKey(-side), Key.J, Key.Space);
                        else if (phase == 1) Keys(SideKey(-side));
                        else if (phase == 2) Keys(SideKey(-side), Key.Space);
                        else Keys();
                    }
                    await UniTask.Yield(PlayerLoopTiming.FixedUpdate);
                    float input = p.Context.Input.Horizontal;
                    float expectedX = Mathf.MoveTowards(p.Context.ExternalMotion.SelfVelocity.x, input * 10, 60 * Time.fixedDeltaTime);
                    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                    double now = p.Context.MotionTrace.Time;
                    if (now <= last) continue;
                    last = now;
                    var self = p.Context.ExternalMotion.SelfVelocity;
                    var lease = p.Context.VerticalMotion.LaunchTail;
                    bool tail = lease?.IsActive == true;
                    p.Context.Motor.Body.GetContacts(contacts);
                    bool ground = contacts.Exists(c => c.normal.y > .5f);
                    bool ceiling = contacts.Exists(c => c.normal.y < -.5f);
                    if (ceiling) sawRoof = true;
                    rows.Add(FormattableString.Invariant($"{now-start:F6}\t{p.CurrentStateId}\t{target.IsLaunching}\t{tail}\t{lease?.SlowPermissionLatched ?? false}\t{input:F5}\t{p.Context.Input.JumpHeld}\t{self.x:F5}\t{self.y:F5}\t{p.Context.Motor.Velocity.x:F5}\t{p.Context.Motor.Velocity.y:F5}\t{receiver.Velocity:F5}\t{p.Context.Motor.Body.gravityScale:F5}\t{contacts.Count}"));
                    if (ground) break;
                    checkedSteps++;
                    Check(Mathf.Abs(receiver.Velocity - expectedWind) < .01f, name + " wind source survives handoff");
                    Check(Mathf.Abs(p.Context.Motor.Velocity.x - self.x - receiver.Velocity) < .035f,
                        name + " wind composed once");
                    Check(Mathf.Abs(p.Context.Motor.CommandVelocity.x - p.Context.ExternalMotion.EnvironmentVelocity.x - expectedX) < .035f,
                        name + " approved horizontal curve");
                    if (target.IsLaunching)
                    {
                        holdSteps++;
                        Check(!p.Context.Input.JumpHeld && !p.Context.Input.JumpRequested, name + " hold suppresses jump");
                    }
                    if (tail)
                    {
                        tailSteps++;
                        if (p.Context.Input.JumpHeld) heldTail++;
                        if (!lease.SlowPermissionLatched) sawLatchRelease = true;
                        if (wasTail && !ceiling)
                        {
                            float accel = Mathf.Abs(priorY) <= 5.0001f ? 60 : 120;
                            Check(Mathf.Abs(self.y - Mathf.Max(-20, priorY - accel * Time.fixedDeltaTime)) < .04f,
                                name + " Y policy independent of horizontal wind/input");
                        }
                    }
                    wasTail = tail; priorY = self.y;
                }
                Keys();
                Check(checkedSteps >= 15 && holdSteps >= 2 && tailSteps >= 5 && heldTail >= 2,
                    name + " hold and fresh held/released tail input covered");
                Check(sawLatchRelease, name + " low-speed latch releases below minus5");
                Check(actor.Session.GeneratedCount == 0 && actor.Session.FlagJumpCount == 0,
                    name + " held actions never replay as wave/flag jump");
                if (roof)
                {
                    Check(sawRoof && !target.IsLaunching, name + " real ceiling ends hold");
                    Check(p.Context.Sensors.Shape.bounds.max.y <= roof.bounds.min.y + .05f, name + " no ceiling penetration");
                    roof.enabled = false;
                }
                Evidence.Add(FormattableString.Invariant($"OBS {name} targetFPS={Application.targetFrameRate} actualFPS={(Time.frameCount-frames)/(Time.realtimeSinceStartupAsDouble-rt):F3} fixedDt={Time.fixedDeltaTime:F7} heldSteps={holdSteps} tailSteps={tailSteps} heldTail={heldTail} expectedWind={expectedWind} world=self+wind; original wind assets enlarged only for isolated contact coverage"));
            }
            finally
            {
                Keys();
                File.WriteAllLines("docs/implementation/evidence/" + RegressionTraceName(name) + ".tsv", rows);
                SaveShortTrace(p, name);
                if (roof) roof.enabled = false;
                foreach (var field in fields) if (field != null) field.Expire();
                if (zone) zone.gameObject.SetActive(false);
                await Leave(p, actor.Session.SelfField);
            }
        }
    }
}
