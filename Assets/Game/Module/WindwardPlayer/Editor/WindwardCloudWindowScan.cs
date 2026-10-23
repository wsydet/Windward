using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
namespace Game.WindwardPlayer.Editor
{
 public static partial class WindwardFlagAcceptance
 {
  private static async UniTask CloudKeyboardWindow(float startX,int holdSteps,bool boardFirst=false,bool flagJump=false,int direction=1,bool onward=false,bool viaWall=false,bool fullChain=false,bool roomExit=false,bool presentation=false)
  {
   var p=await Enter(presentation?PresentationScene(WindwardCarrierKind.Cloud):roomExit?CLOUD_EXIT_SCENE:CarrierRoomPath(WindwardCarrierKind.Cloud),presentation?PresentationConfig(WindwardCarrierKind.Cloud):CARRIER_FOLDER+(roomExit?"/WindwardCloudRoomExitConfig.asset":"/WindwardCarrierRoomCloudConfig.asset"),true,fullChain?new Vector2(142,31):new Vector2(148.6f,31.65f));
   var c=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardCarrierMotion>()).Single(x=>x!=null);
   var s=p.GetComponent<WindwardFlagActor>().Session;string id=flagJump?"board-flagjump-h"+holdSteps:boardFirst?"board-first":FormattableString.Invariant($"x{startX:F1}-hold{holdSteps}");
   if(direction<0)id+="-left";if(onward)id+="-landing";if(viaWall)id+="-wall-chain";if(fullChain)id+="-checkpoint-collapse-upper";if(roomExit)id+="-room-exit";if(presentation)id+="-presentation";int moveSign=1;float firstFixed=Time.fixedTime;
   var rows=new List<string>{"step\ttime\tframe\tphase\tinput\tpX\tpY\tpVX\tpVY\tfeet\thead\tcX\tcY\tcVX\tcloudTop\triding\tground\trightWall\tfieldBottom\twaving\tjumpRequestedAt\tjumpEffectiveAt"};
   int step=0,jumpAt=-1,effective=-1;string phase="entry",keys="none";bool windMoved=false,boarded=false;float generatedAt=-1;
   void Send(bool right,bool jump,bool flag=false){keys=(right?(moveSign>0?"D":"A"):"")+(jump?"+Space":"")+(flag?"+J":"");if(flag)Keys(moveSign>0?Key.D:Key.A,Key.J);else if(jump)Keys(moveSign>0?Key.D:Key.A,Key.Space);else if(right)Keys(moveSign>0?Key.D:Key.A);else Keys();}
   async UniTask Tick()
   {
    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);step=(int)Math.Round((Time.fixedTime-firstFixed)/Time.fixedDeltaTime);if(flagJump&&phase.StartsWith("flag",StringComparison.Ordinal)&&jumpAt<0&&_keyboard.spaceKey.isPressed)jumpAt=step;if(flagJump&&effective<0&&s.FlagJumpCount==1)effective=step;
    if(generatedAt<0&&s.SelfField!=null)generatedAt=Time.fixedTime;
    windMoved|=s.SelfField!=null&&c.Support.Velocity.x*direction>0;
    rows.Add(FormattableString.Invariant($"{step}\t{Time.fixedTime:F6}\t{Time.frameCount}\t{phase}\t{keys}\t{p.transform.position.x:F6}\t{p.transform.position.y:F6}\t{p.Context.Motor.Velocity.x:F6}\t{p.Context.Motor.Velocity.y:F6}\t{p.Context.Sensors.Shape.bounds.min.y:F6}\t{p.Context.Sensors.Shape.bounds.max.y:F6}\t{c.transform.position.x:F6}\t{c.transform.position.y:F6}\t{c.Support.Velocity.x:F6}\t{c.GetComponents<BoxCollider2D>().Max(x=>x.bounds.max.y):F6}\t{p.Context.Support.Source==c.Support}\t{p.Context.JumpWindow.HasGroundSupport}\t{p.Context.Sensors.RightWall!=null}\t{(s.SelfField==null?0:s.SelfField.GetComponent<BoxCollider2D>().bounds.min.y):F6}\t{s.InAction}\t{jumpAt}\t{effective}"));
   }
   async UniTask Until(Func<bool> done,string label,float seconds=6)
   {double end=Time.realtimeSinceStartupAsDouble+seconds;while(!done()){await Tick();if(Time.realtimeSinceStartupAsDouble>end)throw new TimeoutException(label+" p="+p.transform.position);}}
   try
   {
    Evidence.Add("CLOUD WINDOW "+id+" frozen feel/source geometry; sole PlayerModule; actual keyboard wave; no injected wind/motor placement; wall jumps only in explicitly named wall-chain");
    if(boardFirst)
    {
     if(fullChain)
     {
      phase="source checkpoint approach";Send(true,false);
      await Until(()=>p.transform.position.x>=143,"original checkpoint to first step");
      Send(true,true);await Until(()=>p.transform.position.x>=145.3f,"keyboard jump onto original step");
      Send(true,false);await Until(()=>p.transform.position.x>=148,"original generated support approach");
      Send(false,false);await Until(()=>p.Context.JumpWindow.HasGroundSupport,"settle on original boarding ledge");
      Evidence.Add("CHAIN source checkpoint approach "+p.transform.position);
     }
     phase="initial boarding";Send(false,false);Keys(Key.Space);keys="Space";
     await Until(()=>p.Context.Sensors.Shape.bounds.min.y>c.GetComponents<BoxCollider2D>().Max(x=>x.bounds.max.y)+.05f&&p.Context.Motor.Velocity.y>0,"control first jump clears cloud");
     Send(true,false);await Until(()=>p.transform.position.x>=c.transform.position.x-.15f,"control side boarding");Send(false,false);await Until(()=>p.Context.Support.Source==c.Support,"control actual boarding");
     for(int i=0;i<8;i++)await Tick();
     Evidence.Add("BOARD FIRST contact feet="+p.Context.Sensors.Shape.bounds.min.y+" cloudTop="+c.GetComponents<BoxCollider2D>().Max(x=>x.bounds.max.y));
    }
    moveSign=direction;phase="wave";Send(true,false,true);await Until(()=>s.InAction&&s.ActionElapsed>=.06f,"actual keyboard wave entered");Send(false,false);
    if(flagJump){phase="flag jump window";var enqueue=QueueRegressionFlagJump(s,"cloud original flag jump "+id);await Until(()=>s.FlagJumpCount==1,"actual cloud flag jump accepted");await enqueue;phase="flag jump hold";Send(true,true);for(int i=0;i<holdSteps;i++)await Tick();Send(true,false);Evidence.Add("FLAG JUMP accepted="+s.FlagJumpCount+" position="+p.transform.position);}
    await Until(()=>windMoved,"real wave drives cloud");
    Evidence.Add("WIND MOVED "+id+" generated="+generatedAt+" c="+c.transform.position);
    phase="approach";double deadline=Time.realtimeSinceStartupAsDouble+6;bool sent=false,wallSent=false,topReached=false;int wallAt=-1;
    while(!boarded)
    {
     if(viaWall&&!s.InAction&&!wallSent&&p.Context.Sensors.RightWall!=null&&p.Context.Motor.Velocity.y<4){wallSent=true;wallAt=step;phase="wall jump";Send(true,true);Evidence.Add("CHAIN wall jump "+p.transform.position);}
     else if(viaWall&&wallSent&&step-wallAt<12&&p.Context.Sensors.Shape.bounds.min.y<38.85f){Send(true,true);}
     else if(viaWall&&wallSent){if(p.Context.JumpWindow.HasGroundSupport&&p.transform.position.x>153&&p.Context.Sensors.Shape.bounds.min.y>38.6f){topReached=true;phase="wall top";}if(topReached&&p.transform.position.x>155.3f){float predicted=p.transform.position.x+p.Context.Motor.Velocity.x*.12f;moveSign=predicted<c.transform.position.x?1:-1;Send(Mathf.Abs(predicted-c.transform.position.x)>.2f,false);}else Send(true,false);}
     else if(boardFirst&&s.InAction){Send(true,false);}
     else if(!sent&&!s.InAction&&p.Context.JumpWindow.HasGroundSupport&&p.transform.position.x>=startX)
     {sent=true;jumpAt=step;Send(true,true);phase="jump pending";}
     else if(sent&&effective<0){Send(true,true);if(p.Context.Motor.Velocity.y>1){effective=step;phase="jump holding";}}
     else if(sent&&step-effective<holdSteps){Send(true,true);}
     else Send(true,false);
     await Tick();
     // Require actual post-wave reboarding, not the initial support before wave recoil.
     boarded=s.GeneratedCount==1&&!s.InAction&&p.Context.Support.Source==c.Support&&Time.fixedTime-generatedAt>.35f;
     if(c.CloudExpired||p.transform.position.y<28||Time.realtimeSinceStartupAsDouble>deadline)break;
    }
    Evidence.Add("WINDOW RESULT "+id+" windMoved="+windMoved+" boarded="+boarded+" requested="+jumpAt+" effective="+effective+" p="+p.transform.position+" c="+c.transform.position+" expired="+c.CloudExpired);
    Check(windMoved,"scan real wave drive "+id);Check(boarded,"scan same-session cloud boarding "+id);
    phase="ride";Send(false,false);for(int i=0;i<8;i++){await Tick();Check(p.Context.Support.Source==c.Support,"scan sustained cloud support "+id+" "+i);}
    if(fullChain)
    {
     phase="ride toward original collapse";
     await Until(()=>c.transform.position.x>=164.5f,"cloud approaches original collapse");
     phase="cloud to collapse jump";moveSign=1;Send(true,true);
     await Until(()=>p.Context.Support.Source!=c.Support&&p.Context.Motor.Velocity.y>0,"actual keyboard jump off cloud");
     await Until(()=>p.Context.Sensors.Shape.bounds.min.y>35.85f,"jump clears original collapse top");
     Send(true,false);double end=Time.realtimeSinceStartupAsDouble+5;
     while(!(p.Context.JumpWindow.HasGroundSupport&&p.transform.position.x>167.8f&&p.Context.Sensors.Shape.bounds.min.y>35.5f))
     {
      float predicted=p.transform.position.x+p.Context.Motor.Velocity.x*.12f;moveSign=predicted<169?1:-1;Send(Mathf.Abs(predicted-169)>.15f,false);
      await Tick();if(Time.realtimeSinceStartupAsDouble>end)throw new TimeoutException("original collapse landing "+p.transform.position);
     }
     Evidence.Add("CHAIN original collapse landing "+p.transform.position);Check(true,"continuous cloud to original collapse landing");
     phase="collapse to upper terrain";moveSign=1;Send(true,true);int begin=step;bool wall=false;
     end=Time.realtimeSinceStartupAsDouble+6;
     while(!(p.Context.JumpWindow.HasGroundSupport&&p.transform.position.x>=173.4f&&p.Context.Sensors.Shape.bounds.min.y>39.5f))
     {
      if(!wall&&step-begin>14&&p.Context.Sensors.RightWall!=null&&p.Context.Motor.Velocity.y<4){Send(true,true);wall=true;begin=step;Evidence.Add("CHAIN final original wall jump "+p.transform.position);}
      else if(step-begin<12)Send(true,true);else Send(true,false);
      await Tick();if(Time.realtimeSinceStartupAsDouble>end)throw new TimeoutException("original upper terrain landing "+p.transform.position);
     }
     Send(false,false);Evidence.Add("CHAIN original upper terrain landing "+p.transform.position);Check(true,"original checkpoint cloud collapse upper-terrain continuous keyboard chain");
    }
    if(roomExit)
    {
     phase="original exit stair jump";moveSign=1;Send(true,true);
     await Until(()=>!p.Context.JumpWindow.HasGroundSupport&&p.Context.Motor.Velocity.y>0,"fresh jump onto exit stair");
     for(int i=0;i<10;i++)await Tick();
     double end=Time.realtimeSinceStartupAsDouble+6;
     while(!(p.Context.JumpWindow.HasGroundSupport&&p.transform.position.x>176.5f&&p.Context.Sensors.Shape.bounds.min.y>40.5f))
     {
      float predicted=p.transform.position.x+p.Context.Motor.Velocity.x*.12f;moveSign=predicted<177.8f?1:-1;Send(Mathf.Abs(predicted-177.8f)>.15f,false);
      await Tick();if(Time.realtimeSinceStartupAsDouble>end)throw new TimeoutException("original exit stair landing "+p.transform.position);
     }
     Send(false,false);for(int i=0;i<4;i++)await Tick();
     Evidence.Add("EXIT original approach landing "+p.transform.position);
     phase="physical room seam crossing";moveSign=1;Send(true,true);
     await Until(()=>!p.Context.JumpWindow.HasGroundSupport&&p.Context.Motor.Velocity.y>0,"fresh seam jump");
     for(int i=0;i<10;i++)await Tick();
     bool crossed=false;end=Time.realtimeSinceStartupAsDouble+6;
     while(!(crossed&&p.Context.JumpWindow.HasGroundSupport&&p.Context.Sensors.Ground!=null&&p.Context.Sensors.Ground.name.StartsWith("SourceCloudExitAdjacentGrid",StringComparison.Ordinal)))
     {
      if(!crossed&&p.transform.position.x>180){crossed=true;Evidence.Add("EXIT crossed original seam X180 "+p.transform.position);}
      float predicted=p.transform.position.x+p.Context.Motor.Velocity.x*.12f;moveSign=predicted<182.5f?1:-1;Send(Mathf.Abs(predicted-182.5f)>.15f,false);
      await Tick();if(Time.realtimeSinceStartupAsDouble>end)throw new TimeoutException("adjacent original terrain landing "+p.transform.position);
     }
     phase="adjacent landing stable";Send(false,false);
     for(int i=0;i<8;i++){await Tick();Check(p.Context.JumpWindow.HasGroundSupport&&p.Context.Sensors.Ground!=null&&p.Context.Sensors.Ground.name.StartsWith("SourceCloudExitAdjacentGrid",StringComparison.Ordinal),"adjacent original landing stable "+i);}
     Evidence.Add("EXIT adjacent landing "+p.transform.position+" collider="+p.Context.Sensors.Ground.name+" actor="+p.GetEntityId()+"; same session from checkpoint; no placement/respawn; physical passage only, not S4 transition");
     Check(crossed&&p.transform.position.x>180,"checkpoint cloud collapse upper exit adjacent continuous keyboard route");
    }
    if(presentation)
    {
     var view=c.GetComponent<WindwardCarrierPresentation>();
     await Until(()=>view.ReturnCount==1,"cloud source animation-event return cycle",8);
     Check(view.OriginEventCount==1&&!c.Returning&&!c.CloudExpired&&c.GetComponents<Collider2D>().All(x=>x.enabled),"cloud source return restores original colliders once");
     Check(Vector2.Distance(c.transform.position,view.Origin)<.3f,"cloud returns to original origin");
     Evidence.Add("PRESENTATION cloud returns="+view.ReturnCount+" originEvents="+view.OriginEventCount+" c="+c.transform.position+" source="+view.Origin);
    }
    if(onward)
    {
     phase="leave cloud";moveSign=-1;Send(true,false);
     await Until(()=>p.Context.Support.Source!=c.Support,"actual walk off moving cloud");
     Send(false,false);phase="original static landing";
     await Until(()=>p.Context.JumpWindow.HasGroundSupport&&p.Context.Support.Source!=c.Support,"original left terrain landing");
     Check(p.transform.position.x<144,"cloud continuous chain lands on original adjacent terrain");
     Evidence.Add("CHAIN original static landing "+p.transform.position);
    }
   }
   finally{Send(false,false);File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("cloud-window-"+id)+".tsv",rows);await Leave(p,s.SelfField);}
  }
 }
}
