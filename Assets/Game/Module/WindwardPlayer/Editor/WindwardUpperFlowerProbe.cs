using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        private static async UniTask UpperFlowerProbe(bool continuous, float spawnY=126.1f, float initialVX=0, bool removeWind=false, string sample="", float normalizedY=0, bool keepReturnInput=false, int waveStep=-1, float returnX=260f, bool selfBrake=false, bool landingPrediction=false)
        {
            int previous=Application.targetFrameRate;Application.targetFrameRate=30;
            var p=await Enter("Assets/Game/Development/Windward/WindwardBetweenRightExit.unity","Assets/Game/Development/Windward/WindwardBetweenRightExitConfig.asset",false,new Vector2(257.5f,129f));
            var flag=p.GetComponent<WindwardFlagActor>().Session;
            var flowers=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardDandelion>()).Where(f=>f!=null).ToArray();
            var lower=flowers.Single(f=>f.name.Contains("/555435747/"));int lowerAccepted=0;float lowerY=0;lower.Launched+=_=>{lowerAccepted++;lowerY=p.transform.position.y;Evidence.Add("LOWER accepted="+lowerAccepted+" pos="+p.transform.position);};
            var upper=flowers.Single(f=>f.name.Contains("/283921825/"));int accepted=0;float entryY=0;double entryFixed=0;
            upper.Launched+=_=>{accepted++;if(accepted==1)entryFixed=Time.fixedTimeAsDouble;entryY=p.transform.position.y;Evidence.Add(FormattableString.Invariant($"ENTRY sample={sample} x={p.transform.position.x:F5} y={entryY:F5} vx={p.Context.Motor.Velocity.x:F5} vy={p.Context.Motor.Velocity.y:F5} state={p.CurrentStateId} field={(flag.SelfField==null?Vector3.zero:flag.SelfField.transform.position)} remaining={(flag.SelfField==null?0:flag.SelfField.Remaining):F5}"));Evidence.Add("OBS minimal upper accepted="+accepted+" pos="+p.transform.position);if(normalizedY>0 && accepted==1){
var target=new Vector2(258.85f,normalizedY);
var corrected=p.Context.Motor.TryCorrectPosition(target-p.Context.Motor.Position,.001f);
entryY=p.Context.Motor.Position.y;if(!corrected)throw new InvalidOperationException("diagnostic position correction rejected");
if(flag.SelfField!=null)flag.SelfField.transform.position=new Vector3(248.32f,128.998f,0);
Evidence.Add(FormattableString.Invariant($"NORMALIZED corrected={corrected} x={p.Context.Motor.Position.x:F5} y={entryY:F5} vx={p.Context.Motor.Velocity.x:F5} vy={p.Context.Motor.Velocity.y:F5}; diagnostic post-acceptance position only; launch velocity remains contract-owned"));
}};
            var receiver=p.GetComponent<Game.WindwardWind.WindwardWindReceiver>();
            var contacts=new ContactPoint2D[16]; int Step()=>accepted==0?-1:(int)Math.Round((Time.fixedTimeAsDouble-entryFixed)/Time.fixedDeltaTime);
            var rows=new List<string>{"phase\ttime\tframe\tx\ty\tvx\tvy\tstate\tD\tJ\tfacingRight\tactionTime\twaves\twindVX\tbodyX\tbodyY\tfeetY\tupperStep\tceilingContacts\tselfVX\tA"};
            void Sample(string phase){int ceiling=0;int n=p.Context.Sensors.Shape.GetContacts(contacts);for(int i=0;i<n;i++)if(contacts[i].normal.y<-.5f)ceiling++;var v=p.Context.Motor.Velocity;rows.Add(FormattableString.Invariant($"{phase}\t{Time.timeAsDouble:F5}\t{Time.frameCount}\t{p.transform.position.x:F5}\t{p.transform.position.y:F5}\t{v.x:F5}\t{v.y:F5}\t{p.CurrentStateId}\t{_keyboard.dKey.isPressed}\t{_keyboard.jKey.isPressed}\t{p.Context.Facing.FacesRight}\t{flag.ActionElapsed:F5}\t{flag.GeneratedCount}\t{receiver.Velocity:F5}\t{p.Context.Motor.Position.x:F5}\t{p.Context.Motor.Position.y:F5}\t{p.Context.Sensors.Shape.bounds.min.y:F5}\t{Step()}\t{ceiling}\t{p.Context.ExternalMotion.SelfVelocity.x:F5}\t{_keyboard.aKey.isPressed}"));}
            Action input=()=>Sample("input-after");InputSystem.onAfterUpdate+=input;
            bool recording=true;async UniTask Record(){while(recording){Sample("fixed");await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);}}var recorder=Record();
            double rt=Time.realtimeSinceStartupAsDouble;int frames=Time.frameCount;
            try
            {
                var motor=p.Context.Motor;motor.Freeze();try{motor.Apply(new Vector2(258.4f,spawnY),new Vector2(initialVX,0),p.Context.Feel.GravityScale);}finally{motor.Resume();}
                Evidence.Add("OBS minimal one diagnostic Motor.Apply after entry; real upper trigger; not full route; continuous="+continuous);
                foreach(var c in upper.GetComponentsInChildren<BoxCollider2D>())Evidence.Add("GEOMETRY upper "+c.name+" center="+c.bounds.center+" size="+c.bounds.size+" trigger="+c.isTrigger);
                Keys(Key.D);await Wait(()=>lowerAccepted==1,"minimal precursor lower physical entry",3);
                await Wait(()=>p.transform.position.y>lowerY+1f&&p.Context.Motor.Velocity.y<2,"minimal precursor apex",3);Keys(Key.A,Key.J);await Wait(()=>flag.InAction&&flag.ActionElapsed>=.06f,"minimal precursor wave",2);Keys(Key.D);await Wait(()=>accepted==1,"minimal upper physical entry",3);
                if(removeWind){Evidence.Add("COUNTERFACTUAL expire previous self wind after upper acceptance; diagnostic only");flag.SelfField?.Expire();}
                if(!continuous){Keys();await UniTask.Delay(60);}Keys(continuous?Key.A:Key.D);
                if(waveStep>=0)
                {
                    bool sent=false;Action before=()=>{if(UnityEngine.InputSystem.LowLevel.InputState.currentUpdateType!=UnityEngine.InputSystem.LowLevel.InputUpdateType.Dynamic||sent||Step()<waveStep)return;Sample("queue-step-wave");Keys(Key.D,Key.J);sent=true;Evidence.Add("WINDOW requested="+waveStep+" queuedAt="+Step());};
                    InputSystem.onBeforeUpdate+=before;try{await Wait(()=>sent,"step scan queued wave",3);}finally{InputSystem.onBeforeUpdate-=before;}
                }
                else if(continuous)
                {
                    bool sent=false;Action before=()=>{if(UnityEngine.InputSystem.LowLevel.InputState.currentUpdateType!=UnityEngine.InputSystem.LowLevel.InputUpdateType.Dynamic||sent)return;if(p.transform.position.x<=255.8f&&p.transform.position.y>entryY+.9f&&p.Context.Motor.Velocity.y<2){Sample("queue-wave-before-input");Keys(Key.D,Key.J);sent=true;}};
                    InputSystem.onBeforeUpdate+=before;try{await Wait(()=>sent,"minimal phase-aligned wave",3);}finally{InputSystem.onBeforeUpdate-=before;}
                }
                else {await Wait(()=>p.transform.position.y>entryY+.9f&&p.Context.Motor.Velocity.y<2,"minimal legacy apex",3);Sample("queue-wave");Keys(Key.D,Key.J);}
                await Wait(()=>flag.InAction&&flag.ActionElapsed>=.06f,"minimal air wave",2);
                Keys(Key.D);
                if(!continuous&&!keepReturnInput){Sample("queue-release-gap");Keys();await UniTask.Delay(60);}
                double deadline=Time.realtimeSinceStartupAsDouble+6;
                while(!p.Context.JumpWindow.HasGroundSupport)
                {
                    var v=p.Context.Motor.Velocity;float brakeVX=selfBrake?p.Context.ExternalMotion.SelfVelocity.x:v.x;float e=returnX-(p.transform.position.x+brakeVX*Mathf.Abs(brakeVX)/120f);
                    if(landingPrediction){float predicted=p.Context.Motor.Position.x+p.Context.ExternalMotion.SelfVelocity.x*Mathf.Max(0,p.Context.Motor.Position.y-123.64f)/Mathf.Max(1,-v.y);if(v.y>-18f||predicted<returnX)Keys(Key.D);else Keys(Key.A);}
                    else if(continuous&&p.transform.position.x<259.2f)Keys(Key.D);
                    else if(e>.1f)Keys(Key.D);else if(e<-.1f)Keys(Key.A);else Keys();
                    if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("minimal landing "+p.transform.position);
                    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                }
                if(flag.SelfField!=null){var b=flag.SelfField.GetComponent<BoxCollider2D>().bounds;Evidence.Add("GEOMETRY generated field="+b.center+" size="+b.size);}
                Evidence.Add("OBS minimal landing="+p.transform.position+" waves="+flag.GeneratedCount+" accepted="+accepted+" lowerAccepted="+lowerAccepted);
                Check(Mathf.Abs(p.transform.position.y-123.64f)<.25f,"minimal original pedestal top landing");
                Check(accepted==1&&flag.GeneratedCount==2&&flag.SoundCount==2,"minimal one upper launch and two real waves including precursor");
            }
            finally
            {
                Evidence.Add(FormattableString.Invariant($"OBS minimal actualFPS={(Time.frameCount-frames)/(Time.realtimeSinceStartupAsDouble-rt):F3} target=30 fixedDt={Time.fixedDeltaTime}"));
                InputSystem.onAfterUpdate-=input;recording=false;await recorder;Keys();
                File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName(string.IsNullOrEmpty(sample)?(continuous?"upper-min-continuous":"upper-min-legacy"):sample)+".tsv",rows);
                await Leave(p,flag.SelfField);Application.targetFrameRate=previous;
            }
        }
    }
}
