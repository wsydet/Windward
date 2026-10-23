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
  private static async UniTask CarrierNaturalCycles(WindwardCarrierKind kind,bool windCycles=false,bool connected=false)
  {
   var p=await Enter(PresentationScene(kind),PresentationConfig(kind),true,kind==WindwardCarrierKind.Mantis?(connected?new Vector2(59.96f,61.93f):new Vector2(62,53.65f)):new Vector2(148.6f,31.65f));
   var c=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardCarrierMotion>()).Single(x=>x!=null);var view=c.GetComponent<WindwardCarrierPresentation>();var s=p.GetComponent<WindwardFlagActor>().Session;
   var rows=new List<string>{"time\tcycle\tpX\tpY\tcX\tcY\trider\tsit\tstarted\texpired\treturning\toriginEvents\treturns\tgenerated\tcolliders"};int cycle=0;bool sawReturn=false,perturbed=false;float scale=Time.timeScale;
   async UniTask Tick()
   {
    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
    rows.Add(FormattableString.Invariant($"{Time.fixedTime:F6}\t{cycle}\t{p.transform.position.x:F6}\t{p.transform.position.y:F6}\t{c.transform.position.x:F6}\t{c.transform.position.y:F6}\t{c.HasRider}\t{view.SitCount}\t{c.CloudStarted}\t{c.CloudExpired}\t{c.Returning}\t{view.OriginEventCount}\t{view.ReturnCount}\t{s.GeneratedCount}\t{c.GetComponents<Collider2D>().Count(x=>x.enabled)}"));
    if(c.Returning)sawReturn=true;
    if(!windCycles&&!perturbed&&c.Returning&&((cycle==1)||(cycle==2&&view.OriginEventCount==cycle+1)))
    {
     perturbed=true;int origin=view.OriginEventCount,returns=view.ReturnCount;Vector2 pos=c.Support.Body.position;
     if(cycle==1){Time.timeScale=0;await UniTask.Delay(200,true);Check(view.OriginEventCount==origin&&view.ReturnCount==returns&&Vector2.Distance(pos,c.Support.Body.position)<.001f,"natural return pause freezes events and motion "+kind);Time.timeScale=scale;}
     else{c.gameObject.SetActive(false);await UniTask.Delay(200,true);Check(view.OriginEventCount==origin&&view.ReturnCount==returns,"natural post-origin disable has no late event "+kind);c.gameObject.SetActive(true);}
     Evidence.Add($"NATURAL {kind} lifecycle cycle={cycle} origin={origin} returns={returns}");
    }
   }
   async UniTask Until(Func<bool> condition,string label,float seconds=10){double end=Time.realtimeSinceStartupAsDouble+seconds;while(!condition()){await Tick();if(Time.realtimeSinceStartupAsDouble>end)throw new TimeoutException(label+" p="+p.transform.position+" c="+c.transform.position+" sit="+view.SitCount+" returns="+view.ReturnCount);}}
   void Steer(float target){float x=p.transform.position.x+p.Context.Motor.Velocity.x*.12f;if(x<target-.1f)Keys(Key.D);else if(x>target+.1f)Keys(Key.A);else Keys();}
   async UniTask Settle(float target){double end=Time.realtimeSinceStartupAsDouble+8;while(!(p.Context.JumpWindow.HasGroundSupport&&p.Context.Support.Source!=c.Support&&Mathf.Abs(p.transform.position.x-target)<.3f&&Mathf.Abs(p.Context.Motor.Velocity.x)<.3f)){if(windCycles&&p.Context.JumpWindow.HasGroundSupport&&p.transform.position.y<53.5f&&p.transform.position.x>target+2){Keys(Key.A,Key.Space);for(int n=0;n<16;n++)await Tick();}else Steer(target);await Tick();if(Time.realtimeSinceStartupAsDouble>end)throw new TimeoutException("natural ground settle "+p.transform.position);}Keys();}
   async UniTask Board()
   {
    if(windCycles)
    {
     int hold=0;double endMove=Time.realtimeSinceStartupAsDouble+10;
     while(p.Context.Support.Source!=c.Support)
     {
      float dx=c.transform.position.x-p.transform.position.x;
      if(!s.InAction&&p.Context.JumpWindow.HasGroundSupport&&hold==0)hold=16;
      if(hold>0){Keys(dx>=0?Key.D:Key.A,Key.Space);hold--;}else Steer(c.transform.position.x);
      await Tick();if(Time.realtimeSinceStartupAsDouble>endMove)throw new TimeoutException("moving wind carrier boarding "+p.transform.position);
     }
     Keys();for(int i=0;i<10;i++)await Tick();Check(c.HasRider,"wind cycle actual moving rider");return;
    }
    Keys(windCycles?new[]{Key.D,Key.Space}:new[]{Key.Space});await Until(()=>p.Context.Sensors.Shape.bounds.min.y>c.GetComponents<BoxCollider2D>().Max(x=>x.bounds.max.y)+.1f,"natural boarding clears actual top");
    double end=Time.realtimeSinceStartupAsDouble+8;while(p.Context.Support.Source!=c.Support){Steer(c.transform.position.x);await Tick();if(Time.realtimeSinceStartupAsDouble>end)throw new TimeoutException("natural keyboard boarding "+p.transform.position);}
    Keys();for(int i=0;i<10;i++)await Tick();Check(c.HasRider,"natural actual rider "+kind);
   }
   async UniTask Depart(){Keys(Key.A,Key.Space);for(int i=0;i<12;i++)await Tick();await Settle(62);for(int i=0;i<14;i++)await Tick();}
   try
   {
    Evidence.Add("NATURAL windCycles="+windCycles+" "+kind+" three cycles same session; real keyboard, no forced return or wind injection; windCycles=true perturbs active wind BEFORE reboarding; false perturbs return");
    if(connected)
    {
     Evidence.Add("CHECKPOINT source world origin (59.96,61.93); formal initial entry only; no S4 checkpoint restore claim");
     double deadline=Time.realtimeSinceStartupAsDouble+8;Keys(Key.D);
     while(p.transform.position.x<64.8f){await Tick();if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("checkpoint original shaft approach "+p.transform.position);}
     Keys();deadline=Time.realtimeSinceStartupAsDouble+8;
     while(!(p.Context.JumpWindow.HasGroundSupport&&p.transform.position.y<55.2f))
     {
      float predicted=p.transform.position.x+p.Context.Motor.Velocity.x*.12f;if(predicted<64.9f)Keys(Key.D);else if(predicted>65.15f)Keys(Key.A);else Keys();
      await Tick();if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("checkpoint original shaft descent "+p.transform.position);
     }
     Evidence.Add("CHECKPOINT descent support="+(p.Context.Support.Source==c.Support?"original mantis":"original terrain")+" p="+p.transform.position);
     Keys(Key.A);deadline=Time.realtimeSinceStartupAsDouble+6;
     while(p.transform.position.x>62.15f){await Tick();if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("original carrier approach ledge "+p.transform.position);}
     Keys();for(int i=0;i<6;i++){await Tick();}
     Evidence.Add("CHECKPOINT continuous arrival to carrier approach "+p.transform.position);
    }
    for(cycle=0;cycle<3;cycle++)
    {
     sawReturn=false;perturbed=false;Keys();for(int i=0;i<15;i++)await Tick();Check(view.ReturnCount==cycle&&view.OriginEventCount==cycle,"natural cycle starts with unique prior events");
     if(kind==WindwardCarrierKind.Mantis)
     {
      await Settle(62);if(view.SitCount==0)await Board();Check(view.SitCount==1,"natural first boarding counted once cycle "+cycle);await Depart();Check(view.ReturnCount==cycle,"first leave alone does not return");
      if(windCycles)
      {
       await Until(()=>s.CanWave&&!s.InAction,"wind cycle wave ready");int generated=s.GeneratedCount;float startX=c.transform.position.x;
       Keys(Key.D,Key.J);await Until(()=>s.InAction&&s.ActionElapsed>=.06f,"wind cycle actual wave");Keys();
       await Until(()=>c.StrongBits!=0||c.WeakBits!=0,"wind cycle actual field contact");
       Check(s.GeneratedCount==generated+1&&s.SelfField!=null,"one real field per cycle");
       await Until(()=>c.transform.position.x>startX+.3f,"wind cycle displacement");
       if(cycle==1){var at=c.Support.Body.position;Time.timeScale=0;await UniTask.Delay(200,true);Check(Vector2.Distance(at,c.Support.Body.position)<.001f,"active wind pause freezes carrier");Time.timeScale=scale;perturbed=true;}
       if(cycle==2){c.gameObject.SetActive(false);await UniTask.Delay(200,true);Check(!c.Launch.IsLaunching,"disabled wind carrier has no launch");c.gameObject.SetActive(true);perturbed=true;}
       Evidence.Add($"WIND CYCLE {cycle} generated={s.GeneratedCount} displacement={c.transform.position.x-startX} bits={c.StrongBits}/{c.WeakBits}");
      }
      await Board();Check(view.SitCount==2,"natural second boarding counted once cycle "+cycle);await Depart();
     }
     else
     {
      await Settle(148.6f);await Until(()=>s.CanWave&&!s.InAction,"next natural cloud wave ready");int generated=s.GeneratedCount;
      Keys(Key.D,Key.J);await Until(()=>s.InAction&&s.ActionElapsed>=.06f,"natural cloud actual wave");Keys();await Until(()=>c.CloudStarted,"natural cloud original wind trigger");Check(s.GeneratedCount==generated+1,"natural cloud new field generated");await Settle(148.6f);
     }
     await Until(()=>view.ReturnCount==cycle+1,"natural animation return completes",12);
     Check(sawReturn,"natural return observed cycle "+cycle);Check(view.OriginEventCount==cycle+1,"natural origin event exactly once cycle "+cycle);
     Check(!c.Returning&&!c.CloudStarted&&!c.CloudExpired&&!c.HasRider&&view.SitCount==0,"natural reset state clean cycle "+cycle);
     Check(c.GetComponents<Collider2D>().All(x=>x.enabled),"natural colliders restored cycle "+cycle);Check(Vector2.Distance(c.transform.position,view.Origin)<.3f,"natural original position restored cycle "+cycle);
     if(cycle>0)Check(perturbed,"natural lifecycle branch executed cycle "+cycle);
     Evidence.Add($"NATURAL PASS {kind} cycle={cycle} return={view.ReturnCount} origin={view.OriginEventCount} pos={c.transform.position} generated={s.GeneratedCount}");
    }
    if(connected){Keys(Key.D,Key.Space);for(int n=0;n<18;n++)await Tick();}
    double until;
    if(connected)
    {
     Evidence.Add("NEW COMBINATION right original stair ascent; no carrier launch/descent; original geometry retained");
     Keys(Key.D);until=Time.realtimeSinceStartupAsDouble+6;
     while(p.transform.position.x<82){await Tick();if(Time.realtimeSinceStartupAsDouble>until)throw new TimeoutException("original stair approach "+p.transform.position);}
     foreach(var target in new[]{new Vector2(85.3f,52.75f),new Vector2(87.8f,54.75f),new Vector2(90,57.75f)})
     {
      Keys();for(int i=0;i<3;i++){await Tick();}
      Keys(Key.D,Key.Space);int ticks=0;bool airborne=false;until=Time.realtimeSinceStartupAsDouble+6;
      do
      {
       await Tick();ticks++;airborne|=!p.Context.JumpWindow.HasGroundSupport;
       float predicted=p.transform.position.x+p.Context.Motor.Velocity.x*.12f;
       if(ticks<12)Keys(Key.D,Key.Space);else if(predicted<target.x-.15f)Keys(Key.D);else if(predicted>target.x+.15f)Keys(Key.A);else Keys();
       if(Time.realtimeSinceStartupAsDouble>until)throw new TimeoutException("original stair target "+target+" p="+p.transform.position);
      }while(!(airborne&&p.Context.JumpWindow.HasGroundSupport&&Mathf.Abs(p.transform.position.x-target.x)<1&&p.Context.Sensors.Shape.bounds.min.y>=target.y-.05f));
      Evidence.Add("STAIR original landing target="+target+" p="+p.transform.position+" collider="+p.Context.Sensors.Ground.name);
     }
     Keys();for(int i=0;i<8;i++){await Tick();Check(p.Context.JumpWindow.HasGroundSupport,"mantis right upper original terrain stable "+i);}
     Check(c.LaunchCount==0,"new stair route independent of P04-D01 launch descent");
     Evidence.Add("Same player session wave ride departure three original stairs; not original checkpoint/full exit acceptance");
    }
    if(connected)
    {
     Evidence.Add("EXIT original physical seam X91; neighboring source floor57.75 and ceiling61.75 retained");
     Keys(Key.D);double deadline=Time.realtimeSinceStartupAsDouble+6;bool crossed=false;
     while(!(p.transform.position.x>=93&&p.Context.JumpWindow.HasGroundSupport&&p.Context.Sensors.Ground!=null&&p.Context.Sensors.Ground.name.StartsWith("SourceMantisExitAdjacentGrid",StringComparison.Ordinal)))
     {
      await Tick();if(!crossed&&p.transform.position.x>91){crossed=true;Evidence.Add("EXIT crossed original seam "+p.transform.position);}
      if(connected&&p.Context.Input.Horizontal<.5f)Keys(Key.D);
      if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("mantis adjacent original exit landing "+p.transform.position+" input="+p.Context.Input.Horizontal+" key="+_keyboard.dKey.isPressed+" state="+p.CurrentStateId+" right="+(p.Context.Sensors.RightWall==null?"none":p.Context.Sensors.RightWall.name)+" ground="+(p.Context.Sensors.Ground==null?"none":p.Context.Sensors.Ground.name));
     }
     Keys();for(int i=0;i<8;i++){await Tick();Check(p.Context.JumpWindow.HasGroundSupport&&p.Context.Sensors.Ground.name.StartsWith("SourceMantisExitAdjacentGrid",StringComparison.Ordinal),"mantis adjacent source landing stable "+i);}
     Check(crossed&&c.LaunchCount==0,"checkpoint real carrier stairs original exit continuous keyboard route without launch descent");
     Evidence.Add("EXIT final "+p.transform.position+" collider="+p.Context.Sensors.Ground.name+" actor="+p.GetEntityId()+"; same player/session, no intermediate placement/restart");
    }
    Keys();for(int i=0;i<30;i++)await Tick();Check(view.ReturnCount==3&&view.OriginEventCount==3&&!c.Returning,"no late extra natural return "+kind);
   }
   finally{Time.timeScale=scale;Keys();if(c!=null&&!c.gameObject.activeSelf)c.gameObject.SetActive(true);File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName((connected?"wind-natural-connected-":windCycles?"wind-natural-cycles-":"natural-cycles-")+kind)+".tsv",rows);await Leave(p,s.SelfField);}
  }
 }
}
