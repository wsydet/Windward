using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Game.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
namespace Game.WindwardPlayer.Editor {
 public static partial class WindwardFlagAcceptance {
 const string FLYING_SCENE=CARRIER_FOLDER+"/WindwardFlyingMantis.unity", FLYING_CONFIG=CARRIER_FOLDER+"/WindwardFlyingMantisConfig.asset";
 public static string PrepareFlyingMantis(){
  if(EditorApplication.isPlayingOrWillChangePlaymode||EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved Edit required");
  string previous=EditorSceneManager.GetActiveScene().path;
  try{
   if(!File.Exists(FLYING_SCENE)){
    if(!AssetDatabase.CopyAsset(FLYING_COLLAPSE,FLYING_SCENE))throw new IOException("copy failed");
    var scene=EditorSceneManager.OpenScene(FLYING_SCENE);
    var c=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(CARRIER_FOLDER+"/WindwardMantisOriginalPresentation.prefab")),scene);
    c.name="forest/282293835/wind-machine-7338410049439587099";c.transform.position=new Vector3(144.5f,90.75f);
    string[] kinds={"Left","Up","Right"};string[] ids={"forest/279250985/directional-mushroom-4205716329157744143","forest/792353620/directional-mushroom-7376168520802427316","forest/948052429/directional-mushroom-9037270167134032688"};
    Vector2[] at={new Vector2(161,81.7500005f),new Vector2(156,74.75f),new Vector2(143,84.7500005f)};
    for(int i=0;i<3;i++){var g=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Development/Windward/Mushrooms/WindwardMushroom"+kinds[i]+".prefab")),scene);g.name=ids[i];g.transform.position=at[i];var m=g.GetComponent<WindwardMushroom>();m.Configure(ids[i],i==1,i-1,20,i==1?0:20,i==1?0:10,12);PrefabUtility.RecordPrefabInstancePropertyModifications(m);}
    EditorSceneManager.SaveScene(scene);
   }
   if(!File.Exists(FLYING_CONFIG)){AssetDatabase.CopyAsset(FLYING_COLLAPSE_CONFIG,FLYING_CONFIG);var cfg=AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(FLYING_CONFIG));using(var so=new SerializedObject(cfg)){so.FindProperty("_scene").stringValue="WindwardFlyingMantis";so.ApplyModifiedPropertiesWithoutUndo();}AssetDatabase.SaveAssetIfDirty(cfg);}
   return "Independent source-room carrier/three mushrooms/collapse/secret candidate ready";
  }finally{EditorSceneManager.OpenScene(previous);}
 }
 static async UniTask FlyingMantisRoute(bool exitRoute=false){
  var p=await Enter(FLYING_SCENE,FLYING_CONFIG,true,new Vector2(133,88.75f));
  if(exitRoute){var neighbor=JsonUtility.FromJson<DandelionRoomData>(File.ReadAllText("Migration/Mountain/s3-dandelion-room-1547666139.json"));foreach(var b in neighbor.boxes.Where(b=>b.x-b.w*.5f<=175))Obstacle(p,"OriginalBounceExitBoundary",new Vector2(b.x,b.y),new Vector2(b.w,b.h));}
  var c=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardCarrierMotion>()).Single(x=>x!=null);
  var session=p.GetComponent<WindwardFlagActor>().Session;
  var rows=new List<string>{"time\tx\ty\tvx\tvy\tcx\tcy\trider\twaves\tlaunches\tstate\tleft\tright\tinputH\tkeyA\tkeyD"};
  async UniTask Tick(){await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);rows.Add(FormattableString.Invariant($"{Time.fixedTime:F6}\t{p.transform.position.x:F6}\t{p.transform.position.y:F6}\t{p.Context.Motor.Velocity.x:F6}\t{p.Context.Motor.Velocity.y:F6}\t{c.transform.position.x:F6}\t{c.transform.position.y:F6}\t{c.HasRider}\t{session.GeneratedCount}\t{c.LaunchCount}\t{p.CurrentStateId}\t{p.Context.Sensors.LeftWall!=null}\t{p.Context.Sensors.RightWall!=null}\t{p.Context.Input.Horizontal}\t{_keyboard.aKey.isPressed}\t{_keyboard.dKey.isPressed}"));}
  try{
   Evidence.Add("FLYING original checkpoint Transform133,88.75; no S4 restore or post-entry placement");
   int hold=0,gap=0;bool waved=false;bool collapseApproach=false;bool descended=false;bool lowerPass=false;double deadline=Time.realtimeSinceStartupAsDouble+22;
   while(p.Context.Support.Source!=c.Support){
    if(p.transform.position.x>139.7f)collapseApproach=true;
    if(collapseApproach&&p.transform.position.y<88.3f)descended=true;
    if(collapseApproach&&!descended){float dx=140.5f-p.transform.position.x-p.Context.Motor.Velocity.x*.2f;if(dx>.12f)Keys(Key.D);else if(dx<-.12f)Keys(Key.A);else Keys();hold=0;gap=3;}
    else if(descended&&!lowerPass){
     if(p.transform.position.y<81.5f)lowerPass=true;
     float dx=139.0f-p.transform.position.x-p.Context.Motor.Velocity.x*.2f;
     if(dx>.12f)Keys(Key.D);else if(dx<-.12f)Keys(Key.A);else Keys();hold=0;gap=3;
    }
    else if(lowerPass&&p.transform.position.x<143.6f){
     if(hold>0){Keys(Key.D,Key.Space);hold--;if(hold==0)gap=3;}
     else if(gap>0){Keys(Key.D);gap--;}
     else if(p.transform.position.y<79&&(p.Context.JumpWindow.HasGroundSupport||p.Context.Sensors.RightWall!=null)){hold=16;Keys(Key.D,Key.Space);}
     else Keys(Key.D);
    }
    else if(!waved&&descended&&p.transform.position.x>143&&session.CanWave){Keys(Key.D,Key.J);await Tick();if(session.InAction)waved=true;}
    else if(waved){bool below=p.Context.Sensors.Shape.bounds.min.y<c.transform.position.y+.65f;float target=c.transform.position.x+(below?(p.transform.position.x<c.transform.position.x?-2.4f:2.4f):0);float dx=target-p.transform.position.x-p.Context.Motor.Velocity.x*.2f;Key direction=dx>.12f?Key.D:dx<-.12f?Key.A:Key.None;
     if(p.Context.JumpWindow.HasGroundSupport&&below&&Mathf.Abs(p.transform.position.x-c.transform.position.x)>2.1f)hold=16;
     if(hold>0){hold--;if(direction==Key.None)Keys(Key.Space);else Keys(direction,Key.Space);}else if(direction==Key.None)Keys();else Keys(direction);
    }
    else if(hold>0){Keys(Key.D,Key.Space);hold--;if(hold==0)gap=3;}
    else if(gap>0){Keys(Key.D);gap--;}
    else if(!session.InAction&&(p.Context.JumpWindow.HasGroundSupport||p.Context.Sensors.RightWall!=null)){hold=16;Keys(Key.D,Key.Space);}
    else Keys(Key.D);
    await Tick();if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("Flying boarding p="+p.transform.position+" carrier="+c.transform.position+" waves="+session.GeneratedCount);
   }
   Check(session.GeneratedCount>0,"actual wave before carrier support");Evidence.Add("FLYING actual boarding "+p.transform.position);
   Keys();for(int stable=0;stable<8;stable++){float dx=c.transform.position.x-p.transform.position.x-p.Context.Motor.Velocity.x*.2f;if(dx>.12f)Keys(Key.D);else if(dx<-.12f)Keys(Key.A);else Keys();await Tick();Check(p.Context.Support.Source==c.Support,"Flying stable rider "+stable);}
   bool upAccepted=false;var up=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardMushroom>()).Single(m=>m!=null&&m.name.Contains("792353620"));up.Launched+=_=>{upAccepted=true;Evidence.Add("FLYING real original up mushroom "+p.transform.position);};
   hold=0;gap=0;deadline=Time.realtimeSinceStartupAsDouble+10;
   while(!upAccepted){
    float dx=156-p.transform.position.x-p.Context.Motor.Velocity.x*.2f;Key dir=dx>.12f?Key.D:dx<-.12f?Key.A:Key.None;
    if(hold>0){hold--;if(dir==Key.None)Keys(Key.Space);else Keys(dir,Key.Space);if(hold==0)gap=3;}
    else if(gap>0){gap--;if(dir==Key.None)Keys();else Keys(dir);}
    else if(p.Context.JumpWindow.HasGroundSupport&&Mathf.Abs(p.transform.position.x-156)>1.6f){hold=12;if(dir==Key.None)Keys(Key.Space);else Keys(dir,Key.Space);}
    else if(dir==Key.None)Keys();else Keys(dir);
    await Tick();if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("Flying original up mushroom approach "+p.transform.position);
   }
   bool onwardWave=true;hold=0;gap=3;deadline=Time.realtimeSinceStartupAsDouble+18;
   while(!(p.transform.position.x>162&&p.transform.position.x<166&&p.transform.position.y>85&&p.transform.position.y<86.5f&&p.Context.JumpWindow.HasGroundSupport)){
    if(!onwardWave&&session.CanWave&&p.transform.position.x>152&&p.Context.Sensors.Shape.bounds.min.y>82.3f&&p.Context.Motor.Velocity.y>0){
     Evidence.Add("FLYING onward high left wave "+p.transform.position+" v="+p.Context.Motor.Velocity);Keys(Key.A);await Tick();await Tick();Keys(Key.A,Key.J);double waveEnd=Time.realtimeSinceStartupAsDouble+3;while(!session.InAction){await Tick();if(Time.realtimeSinceStartupAsDouble>waveEnd)throw new TimeoutException("Flying high left wave input");}int beforeWave=session.GeneratedCount;Keys(Key.A);while(session.GeneratedCount==beforeWave){await Tick();if(Time.realtimeSinceStartupAsDouble>waveEnd)throw new TimeoutException("Flying high left generation");}Check(session.SelfField.Direction==-1,"Flying high wave actual left direction");onwardWave=true;Keys(Key.D);hold=0;gap=3;
    }
    else if(p.transform.position.x>162&&p.transform.position.y>85){float dx=164-p.transform.position.x-p.Context.Motor.Velocity.x*.2f;if(dx>.12f)Keys(Key.D);else if(dx<-.12f)Keys(Key.A);else Keys();hold=0;}
    else if(hold>0){Keys(Key.D,Key.Space);hold--;if(hold==0)gap=3;}
    else if(gap>0){Keys(Key.D);gap--;}
    else if(!session.InAction&&(p.Context.JumpWindow.HasGroundSupport||(p.Context.Sensors.RightWall!=null&&p.Context.Motor.Velocity.y<2))){hold=24;Keys(Key.D,Key.Space);}
    else Keys(Key.D);
    await Tick();if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("Flying onward checkpoint "+p.transform.position);
   }
   Keys();for(int stable=0;stable<8;stable++){await Tick();Check(p.Context.JumpWindow.HasGroundSupport,"Flying right checkpoint stable "+stable);}
   Evidence.Add("FLYING original checkpoint terrain "+p.transform.position+"; S4 remains separate");
   if(exitRoute){
    hold=0;gap=3;deadline=Time.realtimeSinceStartupAsDouble+12;
    while(!(p.transform.position.x>172&&p.transform.position.y>88&&p.Context.JumpWindow.HasGroundSupport)){
     if(p.transform.position.x>171.5f){float dx=173-p.transform.position.x-p.Context.Motor.Velocity.x*.2f;if(dx>.12f)Keys(Key.D);else if(dx<-.12f)Keys(Key.A);else Keys();hold=0;}
     else if(hold>0){Keys(Key.D,Key.Space);hold--;if(hold==0)gap=3;}
     else if(gap>0){Keys(Key.D);gap--;}
     else if(p.Context.JumpWindow.HasGroundSupport||(p.Context.Sensors.RightWall!=null&&p.Context.Motor.Velocity.y<2)){hold=16;Keys(Key.D,Key.Space);}
     else Keys(Key.D);
     await Tick();if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("Flying original exit "+p.transform.position);
    }
    Keys();for(int stable=0;stable<8;stable++){await Tick();Check(p.Context.JumpWindow.HasGroundSupport&&p.transform.position.x>171,"Flying original neighbor stable "+stable);}
    Evidence.Add("FLYING original exit and Bounce neighbor PASS "+p.transform.position+"; physical route only, no S4 transition");
   }
  }finally{Keys();File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("flying-route")+".tsv",rows);await Leave(p,session.SelfField);}
 }
 }
}
