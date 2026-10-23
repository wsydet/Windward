using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Game.Entity;
using Game.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
namespace Game.WindwardPlayer.Editor
{
 public static partial class WindwardFlagAcceptance
 {
  private static async UniTask ProductWaveRoute(WindwardCarrierKind kind,bool onward=false,bool upperRoute=false,bool fullExit=false,bool presentation=false)
  {
   var spawn=fullExit?new Vector2(59.96f,61.93f):kind==WindwardCarrierKind.Mantis?new Vector2(62,53.65f):new Vector2(148.6f,31.65f);
   var p=await Enter(presentation?PresentationScene(kind):fullExit?MANTIS_EXIT_SCENE:CarrierRoomPath(kind),presentation?PresentationConfig(kind):fullExit?CARRIER_FOLDER+"/WindwardMantisRoomExitConfig.asset":CARRIER_FOLDER+"/"+CarrierRoomName(kind)+"Config.asset",true,spawn);
   var c=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardCarrierMotion>()).Single(x=>x!=null);
   var s=p.GetComponent<WindwardFlagActor>().Session;float originalX=c.transform.position.x;bool touched=false,rode=false;var rows=new List<string>{"time\tplayerX\tplayerY\tplayerVX\tplayerVY\tcarrierX\tcarrierY\tallowedX\tallowedY\tstrong\tweak\tonCarrier\tfieldX\tfieldY\twaving"};
   void Row(){rows.Add(FormattableString.Invariant($"{Time.fixedTime:F5}\t{p.transform.position.x:F5}\t{p.transform.position.y:F5}\t{p.Context.Motor.Velocity.x:F5}\t{p.Context.Motor.Velocity.y:F5}\t{c.transform.position.x:F5}\t{c.transform.position.y:F5}\t{c.Support.Velocity.x:F5}\t{c.Support.Velocity.y:F5}\t{c.StrongBits}\t{c.WeakBits}\t{p.Context.Support.Source==c.Support}\t{(s.SelfField==null?0:s.SelfField.transform.position.x):F5}\t{(s.SelfField==null?0:s.SelfField.transform.position.y):F5}\t{s.InAction}"));}
   try
   {
    Evidence.Add("REAL WAVE original room "+kind+" diagnostic ledge "+spawn+"; no injected wind, no motor placement, no direct wave invocation");
    if(fullExit)
    {
     Evidence.Add("CHECKPOINT source world origin (59.96,61.93); formal initial entry only; no S4 checkpoint restore claim");
     double deadline=Time.realtimeSinceStartupAsDouble+8;Keys(Key.D);
     while(p.transform.position.x<64.8f){await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);Row();if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("checkpoint original shaft approach "+p.transform.position);}
     Keys();deadline=Time.realtimeSinceStartupAsDouble+8;
     while(!(p.Context.JumpWindow.HasGroundSupport&&p.transform.position.y<55.2f))
     {
      float predicted=p.transform.position.x+p.Context.Motor.Velocity.x*.12f;if(predicted<64.9f)Keys(Key.D);else if(predicted>65.15f)Keys(Key.A);else Keys();
      await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);Row();if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("checkpoint original shaft descent "+p.transform.position);
     }
     Evidence.Add("CHECKPOINT descent support="+(p.Context.Support.Source==c.Support?"original mantis":"original terrain")+" p="+p.transform.position);
     Keys(Key.A);deadline=Time.realtimeSinceStartupAsDouble+6;
     while(p.transform.position.x>62.15f){await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);Row();if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("original carrier approach ledge "+p.transform.position);}
     Keys();for(int i=0;i<6;i++){await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);Row();}
     Evidence.Add("CHECKPOINT continuous arrival to carrier approach "+p.transform.position);
    }
    Keys(Key.D,Key.J);double until=Time.realtimeSinceStartupAsDouble+8;
    while(!touched){await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);Row();if(s.InAction&&s.ActionElapsed>=.06f)Keys();touched=c.StrongBits!=0||c.WeakBits!=0;if(Time.realtimeSinceStartupAsDouble>until)throw new TimeoutException("real self wind contact carrier "+kind);}
    Check(s.GeneratedCount==1&&s.SelfField!=null,"actual keyboard wave creates sole source field");
    await Wait(()=>c.Support.Velocity.x>0,"actual self wind submitted on following fixed step");Check(c.Support.Velocity.x>0,"actual self wind drives original carrier right");
    // One continuous session, steering only through keyboard. Jump when below the original carrier top.
    bool jumpHeld=false;double lastJump=-10;until=Time.realtimeSinceStartupAsDouble+10;
    while(!rode)
    {
     float dx=c.transform.position.x-p.transform.position.x;
     bool needJump=!s.InAction&&p.Context.JumpWindow.HasGroundSupport&&Time.fixedTime-lastJump>.4f&&(kind==WindwardCarrierKind.Cloud?p.transform.position.x>148.5f:dx<4.5f)&&p.Context.Sensors.Shape.bounds.min.y<c.GetComponents<BoxCollider2D>().Max(x=>x.bounds.max.y)+.05f;
     if(kind==WindwardCarrierKind.Cloud&&!s.InAction&&p.Context.Sensors.RightWall!=null&&p.Context.Motor.Velocity.y<2&&Time.fixedTime-lastJump>.25f){Keys(Key.D,Key.Space);jumpHeld=true;lastJump=Time.fixedTime;Evidence.Add("ROUTE original right wall jump "+p.transform.position);}
     else if(needJump){Keys(Key.D,Key.Space);jumpHeld=true;lastJump=Time.fixedTime;}
     else if(jumpHeld&&p.Context.Motor.Velocity.y>0&&(Time.fixedTime-lastJump<.14f||p.Context.Sensors.Shape.bounds.min.y<c.GetComponents<BoxCollider2D>().Max(x=>x.bounds.max.y)+.1f))Keys(Key.D,Key.Space);
     else if(dx>.35f){jumpHeld=false;Keys(Key.D);}else if(dx<-.35f)Keys(Key.A);else Keys();
     await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);Row();rode=p.Context.Support.Source==c.Support;
     if(Time.realtimeSinceStartupAsDouble>until)throw new TimeoutException("real wave carrier boarding "+kind+" p="+p.transform.position+" c="+c.transform.position);
    }
    Check(rode,"same-session real wave to carrier keyboard boarding");
    Keys();for(int i=0;i<8;i++){await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);Row();}
    Check(c.transform.position.x>originalX+.2f,"original carrier displacement after actual player wave");
    if(onward){Keys(Key.D,Key.Space);await Wait(()=>p.Context.Support.Source!=c.Support&&p.Context.Motor.Velocity.y>0,"continuous actual keyboard departure");Keys(Key.D);until=Time.realtimeSinceStartupAsDouble+6;while(!(p.transform.position.x>=74.5f&&p.Context.JumpWindow.HasGroundSupport&&p.Context.Support.Source!=c.Support)){await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);Row();if(p.transform.position.x>=75)Keys();if(Time.realtimeSinceStartupAsDouble>until)throw new TimeoutException("original adjacent landing "+p.transform.position);}Keys();Check(true,"same-session wave boarding departure original adjacent terrain landing");}
    if(upperRoute)
    {
     Evidence.Add("NEW COMBINATION right original stair ascent; no carrier launch/descent; original geometry retained");
     Keys(Key.D);until=Time.realtimeSinceStartupAsDouble+6;
     while(p.transform.position.x<82){await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);Row();if(Time.realtimeSinceStartupAsDouble>until)throw new TimeoutException("original stair approach "+p.transform.position);}
     foreach(var target in new[]{new Vector2(85.3f,52.75f),new Vector2(87.8f,54.75f),new Vector2(90,57.75f)})
     {
      Keys();for(int i=0;i<3;i++){await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);Row();}
      Keys(Key.D,Key.Space);int ticks=0;bool airborne=false;until=Time.realtimeSinceStartupAsDouble+6;
      do
      {
       await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);Row();ticks++;airborne|=!p.Context.JumpWindow.HasGroundSupport;
       float predicted=p.transform.position.x+p.Context.Motor.Velocity.x*.12f;
       if(ticks<12)Keys(Key.D,Key.Space);else if(predicted<target.x-.15f)Keys(Key.D);else if(predicted>target.x+.15f)Keys(Key.A);else Keys();
       if(Time.realtimeSinceStartupAsDouble>until)throw new TimeoutException("original stair target "+target+" p="+p.transform.position);
      }while(!(airborne&&p.Context.JumpWindow.HasGroundSupport&&Mathf.Abs(p.transform.position.x-target.x)<1&&p.Context.Sensors.Shape.bounds.min.y>=target.y-.05f));
      Evidence.Add("STAIR original landing target="+target+" p="+p.transform.position+" collider="+p.Context.Sensors.Ground.name);
     }
     Keys();for(int i=0;i<8;i++){await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);Row();Check(p.Context.JumpWindow.HasGroundSupport,"mantis right upper original terrain stable "+i);}
     Check(c.LaunchCount==0,"new stair route independent of P04-D01 launch descent");
     Evidence.Add("Same player session wave ride departure three original stairs; not original checkpoint/full exit acceptance");
    }
    if(fullExit)
    {
     Evidence.Add("EXIT original physical seam X91; neighboring source floor57.75 and ceiling61.75 retained");
     Keys(Key.D);double deadline=Time.realtimeSinceStartupAsDouble+6;bool crossed=false;
     while(!(p.transform.position.x>=93&&p.Context.JumpWindow.HasGroundSupport&&p.Context.Sensors.Ground!=null&&p.Context.Sensors.Ground.name.StartsWith("SourceMantisExitAdjacentGrid",StringComparison.Ordinal)))
     {
      await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);Row();if(!crossed&&p.transform.position.x>91){crossed=true;Evidence.Add("EXIT crossed original seam "+p.transform.position);}
      if(presentation&&p.Context.Input.Horizontal<.5f)Keys(Key.D);
      if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("mantis adjacent original exit landing "+p.transform.position+" input="+p.Context.Input.Horizontal+" key="+_keyboard.dKey.isPressed+" state="+p.CurrentStateId+" right="+(p.Context.Sensors.RightWall==null?"none":p.Context.Sensors.RightWall.name)+" ground="+(p.Context.Sensors.Ground==null?"none":p.Context.Sensors.Ground.name));
     }
     Keys();for(int i=0;i<8;i++){await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);Row();Check(p.Context.JumpWindow.HasGroundSupport&&p.Context.Sensors.Ground.name.StartsWith("SourceMantisExitAdjacentGrid",StringComparison.Ordinal),"mantis adjacent source landing stable "+i);}
     Check(crossed&&c.LaunchCount==0,"checkpoint real carrier stairs original exit continuous keyboard route without launch descent");
     Evidence.Add("EXIT final "+p.transform.position+" collider="+p.Context.Sensors.Ground.name+" actor="+p.GetEntityId()+"; same player/session, no intermediate placement/restart");
    }
    if(presentation)
    {
     var view=c.GetComponent<WindwardCarrierPresentation>();
     await Wait(()=>view.ReturnCount==1,"original mantis animation-event return completes");
     Check(view.OriginEventCount==1&&!c.Returning&&c.GetComponents<Collider2D>().All(x=>x.enabled),"mantis source return event and colliders restored once");
     Check(Vector2.Distance(c.transform.position,view.Origin)<.3f,"mantis returns to original origin");
     Check(c.GetComponent<SpriteRenderer>().sprite!=null&&c.GetComponent<Animator>().runtimeAnimatorController!=null,"mantis original sprite and animator active");
     Evidence.Add("PRESENTATION mantis returns="+view.ReturnCount+" originEvents="+view.OriginEventCount+" p="+c.transform.position+" source="+view.Origin);
    }
    if(!fullExit)Evidence.Add("Local continuous wave-to-board segment only; full original exit still pending");
   }
   finally{Keys();File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("real-wave-route-"+kind+(presentation?"-presentation":fullExit?"-checkpoint-exit":upperRoute?"-right-stairs":""))+".tsv",rows);await Leave(p,s.SelfField);}
  }
  private static async UniTask ProductRiderMechanism(int side)
  {
   var p=await Enter(S3_PROBE_SCENE,S3_PROBE_CONFIG);WindwardCarrierPostPhysicsProbe post=null;var rows=new List<string>{"step\ttime\tcarrierX\tcarrierY\tallowedX\tallowedY\tsupportX\tsupportY\tcommandX\tcommandY\tonCarrier\tlaunching\tlaunchCount\tgrounded\tselfY\tfeet\ttop"};
   try
   {
    var c=ProductCarrier(p,WindwardCarrierKind.Mantis,new Vector2(p.transform.position.x+3,p.Context.Sensors.Shape.bounds.max.y+.8f));
    Keys(Key.Space);await Wait(()=>p.Context.Sensors.Shape.bounds.min.y>c.GetComponents<BoxCollider2D>().Max(x=>x.bounds.max.y)+.05f&&p.Context.Motor.Velocity.y>0,"new combination boarding clears top");Keys(Key.D);await Wait(()=>p.transform.position.x>=c.transform.position.x-.1f,"new combination side boarding");Keys();await Wait(()=>p.Context.Support.Source==c.Support,"new combination settled rider");await UniTask.Delay(200);
    var g=new GameObject("OriginalSizeMushroomCarrierRiderFixture");SceneManager.MoveGameObjectToScene(g,p.gameObject.scene);g.transform.position=new Vector2(c.transform.position.x,c.GetComponents<BoxCollider2D>().Min(x=>x.bounds.min.y)-.4f);var box=g.AddComponent<BoxCollider2D>();box.isTrigger=true;box.size=new Vector2(1.4f,.5f);box.offset=new Vector2(0,.25f);g.AddComponent<WindwardMushroom>().Configure("rider-mechanism-"+side,side==0,side);Physics2D.SyncTransforms();
    await Wait(()=>c.LaunchCount==1,"actual mushroom contact while player aboard");bool rose=false,expired=false;
    post=p.gameObject.AddComponent<WindwardCarrierPostPhysicsProbe>();post.Player=p;post.Support=c.Support;
    for(int i=0;i<24;i++)
    {
     await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);var v=c.Support.Velocity;var sv=p.Context.Support.Velocity;var cmd=p.Context.Motor.CommandVelocity;post.ObserveSubmission(i);bool riding=p.Context.Support.Source==c.Support;
     rows.Add(FormattableString.Invariant($"{i}\t{Time.fixedTime:F5}\t{c.transform.position.x:F5}\t{c.transform.position.y:F5}\t{v.x:F5}\t{v.y:F5}\t{sv.x:F5}\t{sv.y:F5}\t{cmd.x:F5}\t{cmd.y:F5}\t{riding}\t{c.Launch.IsLaunching}\t{c.LaunchCount}\t{p.Context.Sensors.IsGrounded}\t{p.Context.ExternalMotion.SelfVelocity.y:F5}\t{p.Context.Sensors.Shape.bounds.min.y:F5}\t{c.GetComponents<BoxCollider2D>().Max(x=>x.bounds.max.y):F5}"));
     Check(riding,"real carrier launch retains rider step "+i);Check(Mathf.Abs(v.y-sv.y)<.03f&&Mathf.Abs(v.y-cmd.y)<.03f,"real carrier launch same-step rider Y "+i);Check(Mathf.Abs(v.x-cmd.x)<.03f,"real carrier launch horizontal composed once "+i);rose|=v.y>5;expired|=!c.Launch.IsLaunching;
    }
    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);Check(post.Samples==24&&!post.Mismatch,"real mushroom rider postphysics displacement and velocity");Evidence.Add("POST PHYSICS side="+side+" samples="+post.Samples+" mismatch="+post.Mismatch);
    Check(rose&&expired&&c.LaunchCount==1,"actual original mechanism rise expiry and unique acceptance");
   }
   finally{Keys();if(post!=null)File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("rider-real-mechanism-postphysics-"+side)+".tsv",post.Rows);File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("rider-real-mechanism-"+side)+".tsv",rows);await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
  }
 }
}
