using System;
using System.IO;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
namespace Game.WindwardPlayer.Editor
{
 public static partial class WindwardFlagAcceptance
 {
  private static async UniTask ProductDescentIsolation()
  {
   var p=await Enter(S3_PROBE_SCENE,S3_PROBE_CONFIG);WindwardCarrierPostPhysicsProbe post=null;var rows=new List<string>{"step\ttime\tallowedY\tsupportY\tcommandY\tselfY\tgrounded\tonCarrier\tfeet\ttop"};
   try
   {
    var d=ProbeCarrier(p,new Vector2(p.transform.position.x,p.Context.Sensors.Shape.bounds.min.y+.5f),new Vector2(12,.5f),false);d.Support.ConfigureMotion(true,1<<d.gameObject.layer,.025f);
    Keys(Key.Space);await Wait(()=>p.Context.Motor.Velocity.y>3,"isolation keyboard boarding");Keys();await Wait(()=>p.Context.Support.Source==d.Support&&Mathf.Abs(p.Context.Motor.Velocity.y)<.1f,"isolation settled");
    post=p.gameObject.AddComponent<WindwardCarrierPostPhysicsProbe>();post.Player=p;post.Support=d.Support;
    d.BeforeSubmit=()=>{float y=d.Steps<=11?20:20-(d.Steps-11)*2.4f;if(d.Steps>=23)y=-4;d.Desired=new Vector2(0,y);};d.Drive=true;bool mismatch=false;
    for(int i=0;i<25;i++){await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);float v=d.Support.Velocity.y;post.ObserveSubmission(d.Steps);rows.Add(FormattableString.Invariant($"{d.Steps}\t{Time.fixedTime:F5}\t{v:F5}\t{p.Context.Support.Velocity.y:F5}\t{p.Context.Motor.CommandVelocity.y:F5}\t{p.Context.ExternalMotion.SelfVelocity.y:F5}\t{p.Context.Sensors.IsGrounded}\t{p.Context.Support.Source==d.Support}\t{p.Context.Sensors.Shape.bounds.min.y:F5}\t{d.GetComponent<BoxCollider2D>().bounds.max.y:F5}"));mismatch|=p.Context.Support.Source==d.Support&&Mathf.Abs(v-p.Context.Motor.CommandVelocity.y)>.03f;}
    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);Check(post.Samples==25&&!post.Mismatch,"isolated source descent real physics velocity and displacement");Evidence.Add("POST PHYSICS isolation samples="+post.Samples+" mismatch="+post.Mismatch);
    Evidence.Add("ISOLATION observed mismatch="+mismatch+"; generic official support and prescribed source descent; no Mantis/wind/mushroom/action implementation");Check(!mismatch,"isolated source descent rider same-step Y");
   }
   finally{Keys();if(post!=null)File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("descent-isolation-postphysics")+".tsv",post.Rows);File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("descent-isolation")+".tsv",rows);await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
  }
 }
}
