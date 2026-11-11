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
namespace Game.WindwardPlayer.Editor
{
 public static partial class WindwardFlagAcceptance
 {
  const string FALLING_SCENE=CARRIER_FOLDER+"/WindwardFallingMantis.unity",FALLING_CONFIG=CARRIER_FOLDER+"/WindwardFallingMantisConfig.asset";
  public static string PrepareFallingMantis()
  {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardFallingMantis.PrepareFallingMantis");

   if(EditorApplication.isPlayingOrWillChangePlaymode||EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved Edit required");
   string old=EditorSceneManager.GetActiveScene().path;
   try{
    if(!File.Exists(FALLING_SCENE)){
     if(!AssetDatabase.CopyAsset(FlowerScene("608916339"),FALLING_SCENE))throw new IOException("copy");
     var scene=EditorSceneManager.OpenScene(FALLING_SCENE);
     var c=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(CARRIER_FOLDER+"/WindwardMantisOriginalPresentation.prefab")),scene);c.name="forest/1851599756/wind-machine-7338410049439587099";c.transform.position=new Vector3(180.5f,172.5f);
     var m=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Development/Windward/Mushrooms/WindwardMushroomRight.prefab")),scene);m.name="forest/61974402/directional-mushroom-9037270167134032688";m.transform.position=new Vector3(173,163.75000048f);
     foreach(float x in new[]{196.5f,197.5f,198.5f,199.5f,179.5f,180.5f,181.5f}){var g=new GameObject("SourceFallingOneWay");g.transform.position=new Vector3(x,x>190?167.25f:171.25f);var b=g.AddComponent<BoxCollider2D>();b.size=new Vector2(1,.3f);b.offset=new Vector2(0,.35f);b.usedByEffector=true;var e=g.AddComponent<PlatformEffector2D>();e.useOneWay=true;e.surfaceArc=179.5f;e.sideArc=1;e.useSideFriction=false;e.useSideBounce=false;}
     EditorSceneManager.SaveScene(scene);
    }
    if(!File.Exists(FALLING_CONFIG)){AssetDatabase.CopyAsset(FlowerConfig("608916339"),FALLING_CONFIG);var cfg=AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(FALLING_CONFIG));using(var so=new SerializedObject(cfg)){so.FindProperty("_scene").stringValue="WindwardFallingMantis";so.ApplyModifiedPropertiesWithoutUndo();}AssetDatabase.SaveAssetIfDirty(cfg);}
    return "New original-room carrier/three flowers/right mushroom/seven one-way candidate; no source changes";
   }finally{EditorSceneManager.OpenScene(old);}
  }
  static async UniTask FallingMantisApproach(float brake=-1, float clearance=0, bool onward=false, float flowerWaveHeight=0, bool steerLedge=false, float ledgeTurnX=0, bool ledgeWave=false, bool exitRoute=false)
  {
   var p=await Enter(FALLING_SCENE,FALLING_CONFIG,true,new Vector2(193,167));
   if(exitRoute){
    // Source: s3-dandelion-room-1658144489.json, adjacent original column x203..205.
    foreach(float y in new[]{160.25f,161.25f,162.25f,163.25f,164.25f,165.25f,166.25f,167.25f,172.25f,173.25f,174.25f,175.25f})Obstacle(p,"SourceCrossroadBoundary-"+y,new Vector2(204,y),new Vector2(2,1));
   }
   var c=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardCarrierMotion>()).Single(x=>x!=null);
   var session=p.GetComponent<WindwardFlagActor>().Session;
   var rightFlowers=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardDandelion>()).Where(f=>f!=null&&f.transform.position.x>186).OrderBy(f=>f.transform.position.y).ToArray();
   var rows=new List<string>{"time\tpX\tpY\tvX\tvY\tcX\tcY\trider\twaves\tstate\twindTarget\tfieldX\tfieldY\tfieldMinY\tfieldMaxY\tlowerWind\tupperWind\tlowerEnabled\tupperEnabled\tfacesRight\tfeetY\tleftWall\trightWall\tground"};
   async UniTask Tick(){await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);rows.Add(FormattableString.Invariant($"{Time.fixedTime:F6}\t{p.transform.position.x:F6}\t{p.transform.position.y:F6}\t{p.Context.Motor.Velocity.x:F6}\t{p.Context.Motor.Velocity.y:F6}\t{c.transform.position.x:F6}\t{c.transform.position.y:F6}\t{c.HasRider}\t{session.GeneratedCount}\t{p.CurrentStateId}\t{c.WindTarget}\t{(session.SelfField!=null?session.SelfField.transform.position.x:float.NaN)}\t{(session.SelfField!=null?session.SelfField.transform.position.y:float.NaN)}\t{(session.SelfField!=null?session.SelfField.GetComponent<BoxCollider2D>().bounds.min.y:float.NaN)}\t{(session.SelfField!=null?session.SelfField.GetComponent<BoxCollider2D>().bounds.max.y:float.NaN)}\t{rightFlowers[0].InWind}\t{rightFlowers[1].InWind}\t{rightFlowers[0].LaunchEnabled}\t{rightFlowers[1].LaunchEnabled}\t{p.Context.Facing.FacesRight}\t{p.Context.Sensors.Shape.bounds.min.y}\t{(p.Context.Sensors.LeftWall!=null)}\t{(p.Context.Sensors.RightWall!=null)}\t{p.Context.JumpWindow.HasGroundSupport}"));}
   try{
    Evidence.Add("FALLING original checkpoint Transform193,167; no S4 restore; independent approach only");
    Keys(Key.A,Key.Space);for(int i=0;i<16;i++)await Tick();Keys(Key.A);
    // Wave near ordinary-jump apex; previous twelve-step delay missed the upper carrier.
    Keys(Key.A);await Tick();Keys(Key.A,Key.J);
    double deadline=Time.realtimeSinceStartupAsDouble+8;
    while(!session.InAction){await Tick();if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("falling real wave "+p.transform.position);}
    Keys(Key.A);int hold=0,gap=0;deadline=Time.realtimeSinceStartupAsDouble+12;
    while(p.Context.Support.Source!=c.Support){
     if(brake>=0){
      float projected=p.transform.position.x+p.Context.Motor.Velocity.x*brake;
      float target=c.transform.position.x;
      if(clearance>0&&p.Context.Sensors.Shape.bounds.min.y<c.transform.position.y+.65f)target+=clearance;
      Key direction=projected>target+.15f?Key.A:projected<target-.15f?Key.D:Key.None;
      if(gap>0)gap--;
      else if(hold>0){hold--;if(hold==0)gap=3;}
      else if(!session.InAction&&p.Context.JumpWindow.HasGroundSupport&&p.Context.Sensors.Shape.bounds.min.y<c.transform.position.y+.7f&&(clearance<=0||p.transform.position.x>c.transform.position.x+clearance-.3f))hold=12;
      if(hold>0){if(direction==Key.None)Keys(Key.Space);else Keys(direction,Key.Space);}
      else if(direction==Key.None)Keys();else Keys(direction);
     }
     else if(gap>0){Keys(Key.A);gap--;}
     else if(hold>0){Keys(Key.A,Key.Space);hold--;if(hold==0)gap=3;}
     else if(!session.InAction&&(p.Context.JumpWindow.HasGroundSupport||p.Context.Sensors.LeftWall!=null)){hold=16;Keys(Key.A,Key.Space);}
     else{float target=c.transform.position.x;float projected=p.transform.position.x+p.Context.Motor.Velocity.x*.12f;if(projected>target+.15f)Keys(Key.A);else if(projected<target-.15f)Keys(Key.D);else Keys();}
     await Tick();if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("falling boarding p="+p.transform.position+" carrier="+c.transform.position);
    }
    if(brake>=0){for(int stable=0;stable<8;stable++){float dx=c.transform.position.x-p.transform.position.x-p.Context.Motor.Velocity.x*brake;if(dx>.15f)Keys(Key.D);else if(dx<-.15f)Keys(Key.A);else Keys();await Tick();Check(p.Context.Support.Source==c.Support,"actual carrier stable support "+stable);}}
    Check(session.GeneratedCount>0,"Falling actual wave and actual boarding");Evidence.Add("FALLING approach PASS "+p.transform.position+"; not whole-room exit");
    if(onward){
     int flowerHits=0;foreach(var flower in p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardDandelion>()).Where(f=>f!=null))flower.Launched+=_=>{flowerHits++;Evidence.Add("FALLING onward flower="+flower.name+" p="+p.transform.position);};
     Keys(Key.D,Key.Space);for(int i=0;i<(flowerWaveHeight<0?-(int)flowerWaveHeight:16);i++)await Tick();Keys(Key.D);
     bool ledgeWaved=false;bool climbGate=false;bool turnLatched=false;bool waveTried=false;hold=0;gap=3;deadline=Time.realtimeSinceStartupAsDouble+18;
     while(!(p.transform.position.x>191&&p.transform.position.x<195&&p.transform.position.y>166&&p.transform.position.y<167.2f&&p.Context.JumpWindow.HasGroundSupport)){
      if(ledgeTurnX>0&&p.transform.position.x>=ledgeTurnX)turnLatched=true;
      Key onwardDirection=ledgeTurnX>0?(turnLatched?Key.A:Key.D):(steerLedge&&p.transform.position.x>195?Key.A:Key.D);
      if(ledgeWave&&turnLatched&&!ledgeWaved){
       float feet=p.Context.Sensors.Shape.bounds.min.y;
       if(feet>159.95f)climbGate=true;
       if(feet<159.8f&&p.Context.Sensors.LeftWall==null)climbGate=false;
       if(!climbGate){float dx=197.0f-p.transform.position.x-p.Context.Motor.Velocity.x*.2f;onwardDirection=dx>.12f?Key.D:dx<-.12f?Key.A:Key.None;}
      }
      if(flowerWaveHeight>0&&!waveTried&&flowerHits>0&&session.CanWave&&p.Context.Motor.Velocity.y<=0&&p.transform.position.y<=flowerWaveHeight){
       waveTried=true;Evidence.Add("FLOWER scan press height="+flowerWaveHeight+" p="+p.transform.position+" v="+p.Context.Motor.Velocity);
       Keys(Key.D);await Tick();Keys(Key.D,Key.J);double waveDeadline=Time.realtimeSinceStartupAsDouble+3;
       while(!session.InAction){await Tick();if(Time.realtimeSinceStartupAsDouble>waveDeadline)throw new TimeoutException("flower wave input not accepted");}
       Keys(Key.D);hold=0;gap=3;
      }
      else if(ledgeWave&&!ledgeWaved&&turnLatched&&session.CanWave&&p.transform.position.x>196&&p.Context.Sensors.Shape.bounds.min.y>165.3f&&p.Context.Motor.Velocity.y>0){
       ledgeWaved=true;Evidence.Add("LEDGE high wave p="+p.transform.position+" feet="+p.Context.Sensors.Shape.bounds.min.y+" v="+p.Context.Motor.Velocity);
       Keys(Key.D);for(int face=0;face<2;face++)await Tick();Keys(Key.D,Key.J);double until=Time.realtimeSinceStartupAsDouble+3;
       while(!session.InAction){await Tick();if(Time.realtimeSinceStartupAsDouble>until)throw new TimeoutException("ledge wave not accepted");}
       Keys(Key.A);hold=0;gap=3;
      }
      else if(p.transform.position.x>191&&p.transform.position.y>166){float dx=193-p.transform.position.x-p.Context.Motor.Velocity.x*.2f;if(dx>.15f)Keys(Key.D);else if(dx<-.15f)Keys(Key.A);else Keys();hold=0;}
      else if(gap>0){if(onwardDirection==Key.None)Keys();else Keys(onwardDirection);gap--;}
      else if(hold>0){if(onwardDirection==Key.None)Keys(Key.Space);else Keys(onwardDirection,Key.Space);hold--;if(hold==0)gap=3;}
      else if(!session.InAction&&(p.Context.JumpWindow.HasGroundSupport||((onwardDirection==Key.D?p.Context.Sensors.RightWall:p.Context.Sensors.LeftWall)!=null&&p.Context.Motor.Velocity.y<2))){hold=ledgeWave?24:16;if(onwardDirection==Key.None)Keys(Key.Space);else Keys(onwardDirection,Key.Space);}
      else if(onwardDirection==Key.None)Keys();else Keys(onwardDirection);
      await Tick();if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("falling onward checkpoint ledge p="+p.transform.position+" flowers="+flowerHits);
     }
     Keys();for(int i=0;i<8;i++){await Tick();Check(p.Context.JumpWindow.HasGroundSupport,"Falling checkpoint terrain stable "+i);}
     Check(flowerHits>0,"Falling actual flower after rider");Evidence.Add("FALLING onward original checkpoint terrain reached "+p.transform.position+"; physical exit remains separate");
     if(exitRoute){
      Evidence.Add("FALLING exit original Crossroad boundary columns added from source data; physical opening only");
      hold=0;gap=3;deadline=Time.realtimeSinceStartupAsDouble+12;
      while(!(p.transform.position.x>203.2f&&p.Context.JumpWindow.HasGroundSupport)){
       if(p.transform.position.x>202.5f){float dx=204-p.transform.position.x-p.Context.Motor.Velocity.x*.2f;if(dx>.15f)Keys(Key.D);else if(dx<-.15f)Keys(Key.A);else Keys();hold=0;}
       else if(gap>0){Keys(Key.D);gap--;}
       else if(hold>0){Keys(Key.D,Key.Space);hold--;if(hold==0)gap=3;}
       else if(p.Context.JumpWindow.HasGroundSupport||(p.Context.Sensors.RightWall!=null&&p.Context.Motor.Velocity.y<2)){hold=16;Keys(Key.D,Key.Space);}
       else Keys(Key.D);
       await Tick();if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("Falling exit p="+p.transform.position);
      }
      Keys();for(int n=0;n<8;n++){await Tick();Check(p.Context.JumpWindow.HasGroundSupport&&p.transform.position.x>203,"Falling original neighbor stable "+n);}
      Evidence.Add("FALLING EXIT PASS "+p.transform.position+" original opening and adjacent original terrain; S4 transition excluded");
     }

    }

   }finally{Keys();File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName(onward?"falling-onward-h"+flowerWaveHeight.ToString(System.Globalization.CultureInfo.InvariantCulture)+(steerLedge?"-ledge":"")+"-turn"+ledgeTurnX.ToString(System.Globalization.CultureInfo.InvariantCulture)+(ledgeWave?"-wave":"")+(exitRoute?"-exit":""):brake<0?"falling-approach":"falling-scan-"+brake.ToString(System.Globalization.CultureInfo.InvariantCulture)+"-clear"+clearance.ToString(System.Globalization.CultureInfo.InvariantCulture))+".tsv",rows);await Leave(p,session.SelfField);}
  }
 }
}
