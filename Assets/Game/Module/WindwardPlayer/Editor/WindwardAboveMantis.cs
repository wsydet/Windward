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
  const string ABOVE_SCENE=CARRIER_FOLDER+"/WindwardAboveMantis.unity",ABOVE_CONFIG=CARRIER_FOLDER+"/WindwardAboveMantisConfig.asset";
  public static string PrepareAboveMantis()
  {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardAboveMantis.PrepareAboveMantis");

   if(EditorApplication.isPlayingOrWillChangePlaymode||EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved Edit required");
   string old=EditorSceneManager.GetActiveScene().path;
   try{
    if(!File.Exists(ABOVE_SCENE)){
     if(!AssetDatabase.CopyAsset(FlowerScene("1490415776"),ABOVE_SCENE))throw new IOException("copy");
     var scene=EditorSceneManager.OpenScene(ABOVE_SCENE);
     var c=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(CARRIER_FOLDER+"/WindwardMantisOriginalPresentation.prefab")),scene);c.name="forest/105719513/wind-machine-7338410049439587099";c.transform.position=new Vector3(254.5f,180.5f);
     var m=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Development/Windward/Mushrooms/WindwardMushroomUp.prefab")),scene);m.name="forest/1368918420/directional-mushroom-7376168520802427316";m.transform.position=new Vector3(265,172.75f);
     foreach(float x in new[]{247.5f,248.5f,249.5f,250.5f,277.5f,278.5f}){var g=new GameObject("SourceAboveOneWay");g.transform.position=new Vector3(x,176.25f);var b=g.AddComponent<BoxCollider2D>();b.size=new Vector2(1,.3f);b.offset=new Vector2(0,.35f);b.usedByEffector=true;var e=g.AddComponent<PlatformEffector2D>();e.useOneWay=true;e.surfaceArc=179.5f;e.sideArc=1;e.useSideFriction=false;e.useSideBounce=false;}
     EditorSceneManager.SaveScene(scene);
    }
    if(!File.Exists(ABOVE_CONFIG)){AssetDatabase.CopyAsset(FlowerConfig("1490415776"),ABOVE_CONFIG);var cfg=AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(ABOVE_CONFIG));using(var so=new SerializedObject(cfg)){so.FindProperty("_scene").stringValue="WindwardAboveMantis";so.ApplyModifiedPropertiesWithoutUndo();}AssetDatabase.SaveAssetIfDirty(cfg);}
    return "New original-room carrier/two flowers/up mushroom/six one-way candidate; no source changes";
   }finally{EditorSceneManager.OpenScene(old);}
  }
  static async UniTask AboveMantisRoute(float waveHeight=999, bool coverageOnly=false)
  {
   var p=await Enter(ABOVE_SCENE,ABOVE_CONFIG,true,new Vector2(249.5f,178.5f));var roots=p.gameObject.scene.GetRootGameObjects();var c=roots.Select(g=>g.GetComponent<WindwardCarrierMotion>()).Single(x=>x!=null);var s=p.GetComponent<WindwardFlagActor>().Session;
   var observedFlowers=roots.Select(g=>g.GetComponent<WindwardDandelion>()).Where(x=>x!=null).OrderBy(x=>x.transform.position.y).ToArray();
   int flowers=0;foreach(var f in observedFlowers)f.Launched+=_=>{flowers++;Evidence.Add("ABOVE flower="+f.name+" p="+p.transform.position);};
   bool probesCovered=false;
   var rows=new List<string>{"time\tpX\tpY\tvX\tvY\tcX\tcY\trider\twaves\tlaunches\tflowers\tstate\tfacesRight\tlaunchActive\taction\tactionElapsed\tcanWave\tfieldX\tfieldY\tfieldDir\tfieldStrong\tfieldMinX\tfieldMaxX\tfieldMinY\tfieldMaxY\tlowerWind\tlowerEnabled\tlowerOccupied\tupperWind\tupperEnabled\tupperOccupied"};
   async UniTask Tick(){await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);probesCovered|=s.GeneratedCount>=3&&observedFlowers.All(f=>f.InWind&&!f.LaunchEnabled);var field=s.SelfField;var bounds=field!=null?field.GetComponent<BoxCollider2D>().bounds:default(Bounds);rows.Add(FormattableString.Invariant($"{Time.fixedTime:F6}\t{p.transform.position.x:F6}\t{p.transform.position.y:F6}\t{p.Context.Motor.Velocity.x:F6}\t{p.Context.Motor.Velocity.y:F6}\t{c.transform.position.x:F6}\t{c.transform.position.y:F6}\t{c.HasRider}\t{s.GeneratedCount}\t{c.LaunchCount}\t{flowers}\t{p.CurrentStateId}\t{p.Context.Facing.FacesRight}\t{p.GetComponent<PlayerLaunchTarget2D>().IsLaunching}\t{s.InAction}\t{s.ActionElapsed:F6}\t{s.CanWave}\t{(field!=null?field.transform.position.x:float.NaN):F6}\t{(field!=null?field.transform.position.y:float.NaN):F6}\t{(field!=null?field.Direction:0)}\t{(field!=null&&field.Strong)}\t{bounds.min.x:F6}\t{bounds.max.x:F6}\t{bounds.min.y:F6}\t{bounds.max.y:F6}\t{observedFlowers[0].InWind}\t{observedFlowers[0].LaunchEnabled}\t{observedFlowers[0].Occupied}\t{observedFlowers[1].InWind}\t{observedFlowers[1].LaunchEnabled}\t{observedFlowers[1].Occupied}"));}
   async UniTask Until(Func<bool> condition,string label,float seconds=8){double end=Time.realtimeSinceStartupAsDouble+seconds;while(!condition()){await Tick();if(Time.realtimeSinceStartupAsDouble>end)throw new TimeoutException(label+" p="+p.transform.position+" c="+c.transform.position);}}
   void Track(float x){float predicted=p.transform.position.x+p.Context.Motor.Velocity.x*.12f;if(predicted<x-.12f)Keys(Key.D);else if(predicted>x+.12f)Keys(Key.A);else Keys();}
   try{
    Evidence.Add("ABOVE original checkpoint initial249.5,178.5; no checkpoint restore; real keyboard route, no injected wind/direct launch/teleport");
    Keys(Key.D,Key.Space);for(int n=0;n<16;n++)await Tick();Keys(Key.D);
    await Until(()=>p.Context.Sensors.RightWall!=null||p.Context.Support.Source==c.Support,"original left pillar approach");
    if(p.Context.Support.Source!=c.Support){Keys();await Tick();Keys(Key.D,Key.Space);for(int n=0;n<16;n++)await Tick();}
    double end=Time.realtimeSinceStartupAsDouble+8;while(p.Context.Support.Source!=c.Support){Track(c.transform.position.x);await Tick();if(Time.realtimeSinceStartupAsDouble>end)throw new TimeoutException("above actual boarding "+p.transform.position);}
    Keys();for(int n=0;n<10;n++)await Tick();Evidence.Add("ABOVE boarded "+p.transform.position);
    Keys(Key.D,Key.J);await Until(()=>s.InAction&&s.ActionElapsed>.06f,"onboard actual wave");Keys();await Until(()=>c.transform.position.x>256,"wind moves original carrier");
    int hold=0,gap=0;end=Time.realtimeSinceStartupAsDouble+16;
    while(s.GeneratedCount<2||s.InAction){
     if(!s.InAction&&s.CanWave&&Mathf.Abs(c.Support.Velocity.x)<.1f&&p.Context.Support.Source==c.Support){Keys(Key.D,Key.J);await Until(()=>s.InAction&&s.ActionElapsed>.06f,"renew carrier wave");Keys();}
     else if(p.Context.Support.Source!=c.Support&&!s.InAction){
      if(gap>0){Keys(Key.D);gap--;}
      else if(hold>0){Keys(Key.D,Key.Space);hold--;if(hold==0)gap=3;}
      else if(p.Context.JumpWindow.HasGroundSupport||(p.Context.Sensors.RightWall!=null&&p.Context.Motor.Velocity.y<2)){hold=16;Keys(Key.D,Key.Space);}
      else Track(c.transform.position.x);
     }else Track(c.transform.position.x);
     await Tick();if(Time.realtimeSinceStartupAsDouble>end)throw new TimeoutException("above wind ride/reboard p="+p.transform.position+" c="+c.transform.position);
    }
    Check(s.GeneratedCount==2,"second onboard wave naturally departs carrier");
    Evidence.Add("ABOVE original wind ride reached "+p.transform.position);
    hold=0;gap=0;end=Time.realtimeSinceStartupAsDouble+10;
    while(flowers==0){
     if(gap>0){Keys(Key.D);gap--;}
     else if(hold>0){Keys(Key.D,Key.Space);hold--;if(hold==0)gap=3;}
     else if(p.Context.JumpWindow.HasGroundSupport||(p.Context.Sensors.RightWall!=null&&p.Context.Motor.Velocity.y<2)){hold=16;Keys(Key.D,Key.Space);}
     else Keys(Key.D);
     await Tick();if(Time.realtimeSinceStartupAsDouble>end)throw new TimeoutException("original mushroom/wall to flower "+p.transform.position);
    }
    Keys(Key.D);await Until(()=>!p.GetComponent<Game.Player.PlayerLaunchTarget2D>().IsLaunching&&s.CanWave&&!s.InAction,"flower launch releases action lock");
    if(waveHeight<999){
     Evidence.Add("SCAN ready height="+waveHeight+" t="+Time.fixedTime+" p="+p.transform.position+" v="+p.Context.Motor.Velocity);
     await Until(()=>p.transform.position.y<=waveHeight&&p.Context.Motor.Velocity.y<=0&&s.CanWave,"lower descending wave window");
     Evidence.Add("SCAN press t="+Time.fixedTime+" p="+p.transform.position+" v="+p.Context.Motor.Velocity);
    }
    Keys(Key.D);await Tick();Keys(Key.D,Key.J);await Until(()=>s.InAction&&s.ActionElapsed>.06f,"original flower right field suppresses probe");Keys(Key.D);
    if(coverageOnly){
     bool both=false;for(int scan=0;scan<100;scan++){await Tick();both|=observedFlowers.All(f=>f.InWind&&!f.LaunchEnabled);}
     Evidence.Add("SCAN height="+waveHeight+" bothCovered="+both+" p="+p.transform.position);
     Check(both,"both original probes actually covered and disabled; diagnostic only");return;
    }
    hold=0;gap=0;end=Time.realtimeSinceStartupAsDouble+12;
    while(!(p.transform.position.x>279&&p.Context.JumpWindow.HasGroundSupport)){
     if(p.transform.position.x>276){hold=0;gap=0;Track(280.5f);}
     else if(gap>0){Keys(Key.D);gap--;}
     else if(hold>0){Keys(Key.D,Key.Space);hold--;if(hold==0)gap=3;}
     else if(!s.InAction&&(p.Context.JumpWindow.HasGroundSupport||(p.Context.Sensors.RightWall!=null&&p.Context.Motor.Velocity.y<2))){hold=16;Keys(Key.D,Key.Space);}
     else Keys(Key.D);
     await Tick();if(Time.realtimeSinceStartupAsDouble>end)throw new TimeoutException("original right checkpoint terrain "+p.transform.position);
    }Keys();for(int n=0;n<8;n++){await Tick();Check(p.Context.JumpWindow.HasGroundSupport,"above final stable terrain "+n);}
    if(waveHeight<999)Check(probesCovered,"both probes covered in full route");
    Check(s.GeneratedCount>0&&flowers>0,"actual carrier wind plus flower continuous combination");Evidence.Add("ABOVE PASS original right landing "+p.transform.position+" flowers="+flowers+"; physical room segment only, adjacent room/S4 exit excluded");
   }finally{Keys();File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName(coverageOnly?"above-scan-"+waveHeight.ToString(System.Globalization.CultureInfo.InvariantCulture):"above-mantis-route")+".tsv",rows);await Leave(p,s.SelfField);}
  }
 }
}
