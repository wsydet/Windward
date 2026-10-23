using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Game.Entity;
using Game.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        private static Key SideKey(int side) => side < 0 ? Key.A : Key.D;
        private static bool HasWallSample(PlayerController p, double after) => Enumerable.Range(0,p.Context.MotionTrace.Count)
            .Any(i=>p.Context.MotionTrace[i].Time >= after-.001 && p.Context.MotionTrace[i].State=="wall-jump");

        private static async UniTask FlightWallMatrix(int side, int direction, string mode)
        {
            var p=await Enter();
            var wall=Obstacle(p,"FlightMatrixWall",new Vector2(p.transform.position.x+side*2,10),new Vector2(1,24));
            BoxCollider2D roof=null;
            Physics2D.SyncTransforms();
            string label="matrix-"+side+"-"+direction+"-"+mode+"-"+Application.targetFrameRate;
            try
            {
                Keys(SideKey(side),Key.Space); await Wait(()=>p.CurrentStateId=="wall-slide",label+" slide");
                Keys(SideKey(side)); await UniTask.Delay(60);
                if(mode=="ceiling")
                {
                    var shape=p.Context.Sensors.Shape.bounds;
                    roof=Obstacle(p,"FlightMatrixCeiling",new Vector2(shape.center.x,shape.max.y+1.1f),new Vector2(4,1));
                    Physics2D.SyncTransforms();
                }
                double start=p.Context.MotionTrace.Time, realtime=Time.realtimeSinceStartupAsDouble;
                int frames=Time.frameCount;
                Keys(direction==0 ? new[]{Key.Space} : new[]{SideKey(direction),Key.Space});
                await Wait(()=>HasWallSample(p,start),label+" launch recorded");
                var t=p.Context.MotionTrace;
                var first=Enumerable.Range(0,t.Count).Select(i=>t[i]).First(s=>s.Time>=start-.001 && s.State=="wall-jump");
                bool straight=direction==side;
                Check(Mathf.Abs(first.Velocity.x-(straight ? 0 : -side*15))<.01f,label+" direction branch");
                Check(p.Context.Wall.VerticalAvailable==!straight,label+" qualification state");
                RejectCapture(p,"飞行",label+" airborne snapshot forbidden");
                if(mode=="lost") { wall.enabled=false; }
                await UniTask.Delay(mode=="ceiling" ? 450 : 40);
                Keys(mode=="repeat" ? new[]{SideKey(side)} : Array.Empty<Key>());
                if(mode=="repeat")
                {
                    await Wait(()=>p.CurrentStateId=="wall-slide",label+" second contact");
                    Check(!p.Context.JumpWindow.HasGroundSupport && !p.Context.Wall.VerticalAvailable,label+" no airborne qualification refill");
                    double second=p.Context.MotionTrace.Time;
                    Keys(SideKey(side),Key.Space); await Wait(()=>HasWallSample(p,second),label+" second jump");
                    t=p.Context.MotionTrace;
                    var again=Enumerable.Range(0,t.Count).Select(i=>t[i]).First(s=>s.Time>=second-.001 && s.State=="wall-jump");
                    Check(Mathf.Abs(again.Velocity.x+side*15)<.01f,label+" exhausted branch outward15");
                    Keys();
                }
                if(mode=="ceiling")
                {
                    Check(p.Context.Sensors.Shape.bounds.max.y<=roof.bounds.min.y+.04f,label+" no ceiling penetration");
                    Check(p.Context.Motor.Velocity.y<=.01f,label+" held jump stopped by ceiling");
                    roof.enabled=false;
                }
                wall.enabled=false;
                await Wait(()=>p.Context.JumpWindow.HasGroundSupport && p.CurrentStateId=="idle",label+" landing");
                Check(p.Context.Wall.VerticalAvailable && !p.Context.VerticalMotion.HasFlightPolicy,label+" landing resets qualification and flight");
                Check(p.Capture("WindwardFlagWhitebox")!=null,label+" ground snapshot allowed");
                Evidence.Add(FormattableString.Invariant($"OBS {label} actualFPS={(Time.frameCount-frames)/(Time.realtimeSinceStartupAsDouble-realtime):F2} fixedDt={Time.fixedDeltaTime:F5} launch=({first.Velocity.x:F5},{first.Velocity.y:F5})"));
            }
            finally
            {
                FeelTrace(p,RegressionTraceName(label));
                wall.gameObject.SetActive(false); if(roof) roof.gameObject.SetActive(false);
                await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);
            }
        }

        private static async UniTask FlightLifecycle(string mode)
        {
            var p=await Enter(); var actor=p.GetComponent<WindwardFlagActor>(); var session=actor.Session;
            string label="lifecycle-"+mode+"-"+Application.targetFrameRate;
            try
            {
                Keys(Key.J);
                if(session.Tuning.Trajectory.Enabled && (mode=="held" || mode=="pause"))
                {
                    await Wait(()=>session.InAction && session.ActionElapsed>=session.Tuning.ReboundTime,label+" past flag jump window");
                    Keys(Key.Space); await Wait(()=>p.Context.Input.JumpHeld,label+" held input observed before descent handoff");
                }
                await Wait(()=>p.Context.VerticalMotion.Flight!=null,label+" rebound policy");
                Keys(mode=="held" || mode=="pause" ? new[]{Key.Space} : Array.Empty<Key>());
                var old=p.Context.VerticalMotion.Flight;
                Check(old.IsActive && old.SourceId==(session.Tuning.Trajectory.Enabled ? "windward-wave-tail" : "windward-flag-ground/rebound"),label+" explicit source and owner");
                await Wait(()=>!session.InAction,label+" action ended");
                Check(old.IsActive && !session.CurrentAction.IsActive,label+" flight survives action end");
                RejectCapture(p,"飞行",label+" flight snapshot rejected after action");
                Check(EmberModuleCollector.Instance.TryGetModule<PlayerModule>(out var module),label+" module");
                if(mode=="pause")
                {
                    using(module.Pause())
                    {
                        var position=p.transform.position; double time=p.Context.MotionTrace.Time;
                        await UniTask.Delay(200,ignoreTimeScale:true);
                        Check(old.IsActive && p.transform.position==position && p.Context.MotionTrace.Time==time,label+" pause freezes flight without replacing it");
                    }
                    Keys();
                }
                if(mode=="replace")
                {
                    // Public source registration tests provenance, not a product launch mechanism.
                    var request=p.Context.ExternalMotion.Register(actor,new PlayerExternalMotionRequest("s2-flight-replacement-probe",
                        PlayerExternalMotionMode.InitialVelocity,Vector2.up*14,flight:new PlayerFlightSpec(120,20)));
                    await Wait(()=>request.Flight!=null,label+" next flight committed");
                    var next=request.Flight; old.Dispose();
                    Check(!old.IsActive && next.IsActive && ReferenceEquals(p.Context.VerticalMotion.Flight,next),label+" stale lease cannot clear replacement");
                }
                else if(mode=="owner")
                {
                    actor.enabled=false;
                    await Wait(()=>p.Context.VerticalMotion.Flight==null,label+" disabled owner pruned");
                    Check(!old.IsActive,label+" old owner inactive");
                    return;
                }
                else if(mode=="death")
                {
                    p.Context.Health.Restore(0);
                    await Wait(()=>p.CurrentStateId=="life.dead",label+" dead");
                    Check(!old.IsActive && p.Context.VerticalMotion.Flight==null,label+" death clears flight");
                    var result=await module.Recover(GameLauncher.Instance.Fsm).Completion;
                    Check(result.Status==EmberTransitionStatus.Completed,label+" in-place recovery only");
                    p=module.Controller; actor=p.GetComponent<WindwardFlagActor>(); session=actor.Session;
                    await Wait(()=>p.Context.JumpWindow.HasGroundSupport,label+" recovered support");
                    Keys(); await UniTask.Delay(60); Keys(Key.J);
                    await Wait(()=>p.Context.VerticalMotion.Flight!=null,label+" recovered new flight"); Keys();
                    var next=p.Context.VerticalMotion.Flight; old.Dispose();
                    Check(next.IsActive && !ReferenceEquals(next,old),label+" old lease isolated from recovered owner");
                }
                else if(mode=="launch")
                {
                    var result=p.GetComponent<PlayerLaunchTarget2D>().TryLaunch(actor,new LaunchRequest2D("s2-flight-launch-probe",Vector2.up*10));
                    Check(result==LaunchResult2D.Accepted,label+" public launch accepted");
                    await Wait(()=>!old.IsActive,label+" launch cancels previous flight");
                    Check(p.Context.VerticalMotion.Flight==null,label+" unconfigured launch does not inherit descent");
                }
                else if(mode=="exit")
                {
                    await Leave(p,session.SelfField);
                    Check(!old.IsActive,label+" transition releases flight");
                    p=await Enter(); actor=p.GetComponent<WindwardFlagActor>(); session=actor.Session;
                    Keys(Key.J); await Wait(()=>p.Context.VerticalMotion.Flight!=null,label+" new session flight"); Keys();
                    var next=p.Context.VerticalMotion.Flight; old.Dispose();
                    Check(next.IsActive,label+" previous session lease cannot release new session flight");
                }
                if(mode=="ground" || mode=="held" || mode=="pause")
                {
                    bool slow=false, fast=false; int frames=Time.frameCount; double rt=Time.realtimeSinceStartupAsDouble;
                    while(!p.Context.JumpWindow.HasGroundSupport)
                    {
                        float vy=p.Context.Motor.Velocity.y, gravity=p.Context.VerticalMotion.EffectiveGravityScale;
                        if(vy<-.1f)
                        {
                            slow |= Mathf.Abs(gravity-60/-Physics2D.gravity.y)<.02f;
                            fast |= Mathf.Abs(gravity-120/-Physics2D.gravity.y)<.02f;
                            Check(vy>=-20.01f,label+" terminal speed bounded");
                        }
                        await UniTask.Yield();
                        if(Time.realtimeSinceStartupAsDouble-rt>6) throw new TimeoutException(label+" fall");
                    }
                    Check(fast && (mode=="held" ? slow : !slow),label+" held-slow policy isolation");
                    Evidence.Add(FormattableString.Invariant($"OBS {label} slow60={slow} fast120={fast} actualFPS={(Time.frameCount-frames)/(Time.realtimeSinceStartupAsDouble-rt):F2} fixedDt={Time.fixedDeltaTime:F5}"));
                }
                Keys(); await Wait(()=>p.Context.JumpWindow.HasGroundSupport && p.CurrentStateId=="idle" && !session.InAction,label+" final landing");
                // Support casts can enter Idle before the collider physically touches the floor.
                // The flight contract clears on actual contact in the next owner physics step.
                await Wait(()=>p.Context.Sensors.Ground!=null && p.Context.Sensors.Shape.IsTouching(p.Context.Sensors.Ground)
                    && Mathf.Abs(p.Context.Motor.Velocity.y)<.01f,label+" physical ground contact");
                double contact=p.Context.MotionTrace.Time;
                await Wait(()=>p.Context.MotionTrace.Time>contact+.001,label+" contact observed by owner");
                Check(p.Context.VerticalMotion.Flight==null,label+" landing clears policy");
                if(session.SelfField!=null) session.SelfField.Expire(); await UniTask.Delay(60);
                Check(p.Capture("WindwardFlagWhitebox")!=null,label+" stable snapshot restored");
            }
            finally
            {
                if(p!=null && p.Context!=null) FeelTrace(p,RegressionTraceName(label));
                if(GameLauncher.IsValid && !GameLauncher.Instance.Fsm.Is<MainState>()) await Leave(p,session.SelfField);
            }
        }
    }
}
