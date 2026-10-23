using System;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using Game.Entity;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        private static async UniTask BetweenFullExitAt30()
        {
            int previous=Application.targetFrameRate;
            try { Application.targetFrameRate=30; await BetweenRightExit(true); }
            finally { Application.targetFrameRate=previous; }
        }

        private static async UniTask BetweenWindowExitAt30(){int old=Application.targetFrameRate;try{Application.targetFrameRate=30;await BetweenRightExit(true,true);}finally{Application.targetFrameRate=old;}}

        private static async UniTask BetweenRightExit(bool full=false, bool windowCandidate=false)
        {
            var p=await Enter("Assets/Game/Development/Windward/WindwardBetweenRightExit.unity","Assets/Game/Development/Windward/WindwardBetweenRightExitConfig.asset",true,full?new Vector2(246.45f,128.65f):new Vector2(268,125.65f));
            var playerId=p.GetEntityId();var flag=p.GetComponent<WindwardFlagActor>().Session;
            var roots=p.gameObject.scene.GetRootGameObjects();
            var collapse=roots.Select(g=>g.GetComponent<CollapsingPlatform2D>()).Single(c=>c!=null);
            int mushrooms=0;roots.Select(g=>g.GetComponent<WindwardMushroom>()).Single(m=>m!=null).Launched+=_=>mushrooms++;
            var flowers=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardDandelion>()).Where(f=>f!=null).ToArray();
            var counts=flowers.ToDictionary(f=>f.name,f=>0);
            var lower=flowers.Single(f=>f.name.Contains("/516585867/"));
            var upper=flowers.Single(f=>f.name.Contains("/2032080436/"));
            float upperEntryY=0,lowerEntryY=0;
            foreach(var f in flowers){var captured=f;captured.Launched+=_=>{counts[captured.name]++;if(captured==upper)upperEntryY=p.transform.position.y;if(captured==lower)lowerEntryY=p.transform.position.y;Evidence.Add("OBS right flower="+captured.name+" pos="+p.transform.position+" request="+captured.RequestAt(p.transform.position.x).Velocity);};}
            var leftLower=flowers.Single(f=>f.name.Contains("/555435747/"));var leftUpper=flowers.Single(f=>f.name.Contains("/283921825/"));
            double leftEntryTime=0;float leftEntryY=0;leftUpper.Launched+=_=>{leftEntryTime=Time.fixedTimeAsDouble;leftEntryY=p.Context.Motor.Position.y;};
            var receiver=p.GetComponent<Game.WindwardWind.WindwardWindReceiver>();
            var rows=new System.Collections.Generic.List<string>{"time\tx\ty\tvx\tvy\tstate\tground\tlower\tupper\tleftLower\tleftUpper\tcollapse\twaves\tsounds\tplayerId\twindVX\tfieldRemaining"};
            double rt=Time.realtimeSinceStartupAsDouble;int frames=Time.frameCount;
            bool recording=true;
            async UniTask Record()
            {
                while(recording)
                {
                    var v=p.Context.Motor.Velocity;
                    rows.Add(FormattableString.Invariant($"{Time.timeAsDouble:F5}\t{p.transform.position.x:F5}\t{p.transform.position.y:F5}\t{v.x:F5}\t{v.y:F5}\t{p.CurrentStateId}\t{p.Context.JumpWindow.HasGroundSupport}\t{counts[lower.name]}\t{counts[upper.name]}\t{counts[leftLower.name]}\t{counts[leftUpper.name]}\t{collapse.Phase}\t{flag.GeneratedCount}\t{flag.SoundCount}\t{p.GetEntityId()}\t{receiver.Velocity:F5}\t{(flag.SelfField==null?0:flag.SelfField.Remaining):F5}"));
                    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                }
            }
            var recorder=Record();
            async UniTask Move(float x,bool jump,Func<bool> finish,string label)
            {
                if(jump&&p.CurrentStateId=="wall-slide"){Keys(x>p.transform.position.x?Key.D:Key.A);await UniTask.NextFrame();}else{Keys();await UniTask.Delay(60);}
                bool air=!jump;double deadline=Time.realtimeSinceStartupAsDouble+8;
                while(true)
                {
                    var v=p.Context.Motor.Velocity;if(!p.Context.JumpWindow.HasGroundSupport)air=true;
                    if(air&&finish())break;
                    float e=x-(p.transform.position.x+v.x*Mathf.Abs(v.x)/120f);
                    if(e>.1f){if(jump)Keys(Key.D,Key.Space);else Keys(Key.D);}
                    else if(e<-.1f){if(jump)Keys(Key.A,Key.Space);else Keys(Key.A);}
                    else {if(jump)Keys(Key.Space);else Keys();}
                    if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException(label+" pos="+p.transform.position+" state="+p.CurrentStateId);
                    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                }
                Keys();Evidence.Add("OBS "+label+" pos="+p.transform.position);
            }
            bool Ground(float y)=>p.Context.JumpWindow.HasGroundSupport&&Mathf.Abs(p.transform.position.y-y)<.25f;
            try
            {
                if(full)
                {
                    await Move(248f,false,()=>collapse.Phase==CollapsingPlatformPhase.Counting&&Ground(126.65f)&&Mathf.Abs(p.transform.position.x-248)<.6f,"full original collapse landing");
                    await Wait(()=>collapse.Phase==CollapsingPlatformPhase.Hidden,"full original collapse countdown",2);
                    await Wait(()=>Ground(120.65f),"full original lower floor",4);
                    await Move(252.4f,false,()=>p.transform.position.x>252.2f&&Ground(120.65f),"full clear mushroom underside");
                    await Move(251.8f,true,()=>mushrooms==1,"full original mushroom trigger");
                    await Move(260f,false,()=>counts[leftLower.name]==1,"full left lower flower");
                    await Move(260f,false,()=>p.transform.position.y>126&&p.Context.Motor.Velocity.y<2,"full left lower side apex");
                    Keys(Key.A,Key.J);await Wait(()=>flag.InAction&&flag.ActionElapsed>=.06f,"full first wave",2);Keys(Key.D);
                    await Move(260f,false,()=>counts[leftUpper.name]==1,"full left upper flower");
                    if(windowCandidate)
                    {
                        int requested=Mathf.Clamp(Mathf.RoundToInt(10+4*(leftEntryY-128.30f)),9,13);
                        bool sent=false;Action before=()=>{int step=(int)Math.Round((Time.fixedTimeAsDouble-leftEntryTime)/Time.fixedDeltaTime);if(sent||UnityEngine.InputSystem.LowLevel.InputState.currentUpdateType!=UnityEngine.InputSystem.LowLevel.InputUpdateType.Dynamic||step<requested)return;Keys(Key.D,Key.J);sent=true;Evidence.Add("FULL WINDOW entryY="+leftEntryY+" requested="+requested+" actual="+step);};
                        InputSystem.onBeforeUpdate+=before;try{await Wait(()=>sent,"full height-aware wave input",3);}finally{InputSystem.onBeforeUpdate-=before;}
                        await Wait(()=>flag.InAction&&flag.ActionElapsed>=.06f,"full window second wave",2);Keys(Key.D);Keys();await UniTask.Delay(60);
                        double deadline=Time.realtimeSinceStartupAsDouble+7;
                        while(!p.Context.JumpWindow.HasGroundSupport){var v=p.Context.Motor.Velocity;float predicted=p.Context.Motor.Position.x+p.Context.ExternalMotion.SelfVelocity.x*Mathf.Max(0,p.Context.Motor.Position.y-123.64f)/Mathf.Max(1,-v.y);if(v.y>-18f||predicted<258.65f)Keys(Key.D);else Keys(Key.A);if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("full predicted pedestal landing");await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);}
                        Keys();Evidence.Add("FULL WINDOW landing="+p.transform.position+" lower="+counts[leftLower.name]);
                        Check(Ground(123.65f)&&counts[leftLower.name]==1,"full window direct pedestal without lower re-entry");
                        await Move(260f,false,()=>Ground(123.65f)&&Mathf.Abs(p.transform.position.x-260)<.12f&&Mathf.Abs(p.Context.Motor.Velocity.x)<.2f,"full walk and brake on pedestal after edge landing");
                    }
                    else
                    {
                    await Move(260f,false,()=>p.transform.position.y>129&&p.Context.Motor.Velocity.y<2,"full left upper side apex");
                    Keys(Key.D,Key.J);await Wait(()=>flag.InAction&&flag.ActionElapsed>=.06f,"full second wave",2);Keys(Key.D);
                    await Move(260f,false,()=>Ground(123.65f)||Ground(116.65f),"full left pedestal landing or original foot");
                    }
                    if(Ground(116.65f)){await Move(260f,true,()=>p.CurrentStateId=="wall-slide","full left foot wall approach");await Move(260f,true,()=>Ground(123.65f),"full left foot real wall jump recovery");}
                    Keys(Key.D,Key.J);await QueueRegressionFlagJump(flag,"full bridge ground flag jump");
                    await Wait(()=>flag.FlagJumpCount==1,"full bridge real flag jump",2);Keys(Key.D);
                    await Move(268f,false,()=>Ground(125.65f)||p.CurrentStateId=="wall-slide","full left to middle bridge");
                    if(!Ground(125.65f))await Move(268f,true,()=>Ground(125.65f)||Ground(119.65f),"full bridge wall jump or original foot");
                    if(Ground(119.65f)){await Move(268f,true,()=>p.CurrentStateId=="wall-slide","full bridge foot ordinary jump");await Move(268f,true,()=>Ground(125.65f),"full bridge foot wall jump recovery");}
                    await Move(268f,false,()=>Ground(125.65f)&&Mathf.Abs(p.transform.position.x-268)<.12f&&Mathf.Abs(p.Context.Motor.Velocity.x)<.2f,"full bridge keyboard brake on original middle ledge");
                    Evidence.Add("OBS bridge residual field="+(flag.SelfField==null?"none":("strong="+flag.SelfField.Strong+" remaining="+flag.SelfField.Remaining))+" windVX="+receiver.Velocity);
                    await Move(268f,false,()=>Ground(125.65f)&&(flag.SelfField==null||!flag.SelfField.IsAlive)&&Mathf.Abs(p.Context.Motor.Velocity.x)<.2f,"full bridge natural self wind expiry on original ledge");
                    Check(p.GetEntityId()==playerId&&ReferenceEquals(flag,p.GetComponent<WindwardFlagActor>().Session),"same player and flag session across left-right bridge");
                }
                if(full){Keys(Key.D,Key.Space);await UniTask.Delay(Application.targetFrameRate==30?200:150);Keys(Key.D);}
                await Move(276f,false,()=>counts[upper.name]>0,"right upper original flower entry");
                await Move(276f,false,()=>p.transform.position.y>upperEntryY+.9f && p.Context.Motor.Velocity.y<2,"right upper side bounce apex");
                Keys(Key.D,Key.J);await Wait(()=>flag.InAction && flag.ActionElapsed>=.06f,"right flower air wave preparation",2);Keys(Key.D);
                await Move(276f,false,()=>counts[lower.name]>0,"right lower original flower entry");
                await Move(276f,false,()=>p.transform.position.y>lowerEntryY+.9f && p.Context.Motor.Velocity.y<2,"right lower side bounce apex");
                Keys(Key.A,Key.J);await Wait(()=>flag.InAction && flag.ActionElapsed>=.06f,"right lower flower air wave preparation",2);Keys(Key.D);
                await Move(276f,false,()=>counts[upper.name]==2,"right upper flower deliberate return relay");
                await Move(268f,false,()=>p.transform.position.y>upperEntryY+.9f && p.Context.Motor.Velocity.y<2,"right return relay apex");
                Keys(Key.D,Key.J);await Wait(()=>flag.InAction && flag.ActionElapsed>=.06f,"return relay air wave preparation",2);Keys(Key.A);
                await Move(268f,false,()=>p.CurrentStateId=="wall-slide","return original middle wall approach");
                Check(p.Context.Wall.VerticalAvailable,"right flower relay refreshes vertical wall qualification");
                await Move(268f,true,()=>Ground(125.65f),"return original middle ledge");
                await Move(260f,true,()=>p.transform.position.x<264 && p.transform.position.y<127 && p.Context.Motor.Velocity.y<0,"left pedestal wind approach");
                Keys(Key.A,Key.J);await Wait(()=>flag.InAction && flag.ActionElapsed>=.06f,"left pedestal wind preparation",2);Keys(Key.A);
                await Move(260f,false,()=>Ground(123.65f)||Ground(116.65f)||p.CurrentStateId=="wall-slide","return original left pedestal side");
                if(Ground(116.65f))await Move(260f,true,()=>p.CurrentStateId=="wall-slide","jump from original pedestal foot to wall");
                if(!Ground(123.65f))await Move(260f,true,()=>Ground(123.65f),"wall jump onto original left pedestal");
                await Move(252.4f,true,()=>Ground(120.65f),"return original lower floor");
                await Move(246f,false,()=>p.transform.position.x<246.2f&&Ground(120.65f),"approach original left opening");
                await Move(242.3f,true,()=>p.transform.position.x<242.45f&&p.transform.position.y>121&&p.transform.position.y<124,"cross original room opening");
                await Move(241.5f,false,()=>Ground(121.65f)&&Mathf.Abs(p.transform.position.x-241.5f)<.6f,"original adjacent Crossroad support landing");
                Check(counts[lower.name]==1&&counts[upper.name]==2,"right relay accepts lower once and upper twice");
                Check(counts[leftLower.name]==(full?1:0)&&counts[leftUpper.name]==(full?1:0),"left flower counts preserved on return");
                if(full)
                {
                    Check(mushrooms==1,"full original mushroom accepts once");
                    Check(collapse.Phase==CollapsingPlatformPhase.Ready&&collapse.GetComponent<BoxCollider2D>().enabled,"full collapse recovered at exit");
                    Check(collapse.GetComponentsInChildren<WindwardCollapsePresentation>().Sum(v=>v.AudibleEventCount)==1,"full collapse audio once");
                    Check(flag.GeneratedCount==7&&flag.SoundCount==7&&flag.FlagJumpCount==1,"full seven waves and sound events with one ground flag jump");
                    Check(p.GetEntityId()==playerId&&ReferenceEquals(flag,p.GetComponent<WindwardFlagActor>().Session),"same original player and flag session at exit");
                }
                Evidence.Add(FormattableString.Invariant($"OBS targetFPS={Application.targetFrameRate} actualFPS={(Time.frameCount-frames)/(Time.realtimeSinceStartupAsDouble-rt):F3} fixedDt={Time.fixedDeltaTime}; synthetic keyboard, full={full}, no motor placement; geometric room opening only, no scene transition or P01/P04 acceptance"));
            }
            finally{Evidence.Add(FormattableString.Invariant($"OBS route-final targetFPS={Application.targetFrameRate} actualFPS={(Time.frameCount-frames)/(Time.realtimeSinceStartupAsDouble-rt):F3} fixedDt={Time.fixedDeltaTime}"));Keys();recording=false;await recorder;File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName(windowCandidate?"between-window-full-30":full?(Application.targetFrameRate==30?"between-full-exit-30":"between-full-exit"):"between-right-exit")+".tsv",rows);await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
        }
    }
}
