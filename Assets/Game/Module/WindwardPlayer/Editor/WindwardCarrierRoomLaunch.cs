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
  private const string TRAVEL_SCENE=CARRIER_FOLDER+"/WindwardTravelMantisLaunch.unity";
  private const string TRAVEL_CONFIG=CARRIER_FOLDER+"/WindwardTravelMantisLaunchConfig.asset";
  public static string PrepareTravelMantisLaunch()
  {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardCarrierRoomLaunch.PrepareTravelMantisLaunch");

   if(EditorApplication.isPlayingOrWillChangePlaymode||EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved Edit required");
   if(File.Exists(TRAVEL_SCENE))return "Existing travel candidate preserved";
   string previous=EditorSceneManager.GetActiveScene().path;
   try
   {
    if(!File.Exists(TRAVEL_CONFIG)){if(!AssetDatabase.CopyAsset(MantisSecretConfig("1128353692"),TRAVEL_CONFIG))throw new IOException(TRAVEL_CONFIG);var cfg=AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(TRAVEL_CONFIG));using(var so=new SerializedObject(cfg)){so.FindProperty("_scene").stringValue="WindwardTravelMantisLaunch";so.ApplyModifiedPropertiesWithoutUndo();}AssetDatabase.SaveAssetIfDirty(cfg);}
    // Copy the actual original-art carrier, not the old Mountain controller.
    var presentation=EditorSceneManager.OpenScene(PresentationScene(WindwardCarrierKind.Mantis));var source=presentation.GetRootGameObjects().Single(g=>g.GetComponent<WindwardCarrierMotion>()!=null);
    string prefab=CARRIER_FOLDER+"/WindwardMantisOriginalPresentation.prefab";if(!File.Exists(prefab))PrefabUtility.SaveAsPrefabAsset(source,prefab);
    if(!AssetDatabase.CopyAsset(MantisSecretScene("1128353692"),TRAVEL_SCENE))throw new IOException(TRAVEL_SCENE);
    var scene=EditorSceneManager.OpenScene(TRAVEL_SCENE);var carrier=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(prefab)),scene);carrier.name="forest/1682250494/wind-machine-7338410049439587099";carrier.transform.position=new Vector3(193.25f,135.5f,0);
    var mushroom=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Development/Windward/Mushrooms/WindwardMushroomUp.prefab")),scene);mushroom.name="forest/31322592/directional-mushroom-7376168520802427316";mushroom.transform.position=new Vector3(184,132.75f,0);
    EditorSceneManager.SaveScene(scene);return "Independent Travel with Mantis original terrain/wall/carrier and original-size Up mushroom candidate";
   }
   finally{EditorSceneManager.OpenScene(previous);}
  }
  private const string TRAVEL_EXIT_SCENE=CARRIER_FOLDER+"/WindwardTravelMantisExit.unity";
  private const string TRAVEL_EXIT_CONFIG=CARRIER_FOLDER+"/WindwardTravelMantisExitConfig.asset";
  public static string PrepareTravelMantisExit()
  {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardCarrierRoomLaunch.PrepareTravelMantisExit");

   if(EditorApplication.isPlayingOrWillChangePlaymode||EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved Edit required");
   if(File.Exists(TRAVEL_EXIT_SCENE))return "Existing exit candidate preserved";
   string previous=EditorSceneManager.GetActiveScene().path;
   try
   {
    if(!AssetDatabase.CopyAsset(TRAVEL_CONFIG,TRAVEL_EXIT_CONFIG))throw new IOException(TRAVEL_EXIT_CONFIG);
    var cfg=AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(TRAVEL_EXIT_CONFIG));using(var so=new SerializedObject(cfg)){so.FindProperty("_scene").stringValue="WindwardTravelMantisExit";so.ApplyModifiedPropertiesWithoutUndo();}AssetDatabase.SaveAssetIfDirty(cfg);
    if(!AssetDatabase.CopyAsset(TRAVEL_SCENE,TRAVEL_EXIT_SCENE))throw new IOException(TRAVEL_EXIT_SCENE);
    var scene=EditorSceneManager.OpenScene(TRAVEL_EXIT_SCENE);var input=JsonUtility.FromJson<DandelionRoomData>(File.ReadAllText("Migration/Mountain/s3-travel-mantis-exit-extension.json"));
    int layer=scene.GetRootGameObjects().First(g=>g.name=="SourceMantisSecretGrid").layer;
    foreach(var b in input.boxes){var g=new GameObject("SourceTravelExitCrossroadGrid");g.layer=layer;g.transform.position=new Vector3(b.x,b.y,0);g.AddComponent<BoxCollider2D>().size=new Vector2(b.w,b.h);}
    EditorSceneManager.SaveScene(scene);return "Crossroad original 142 boxes appended to independent candidate";
   }
   finally{EditorSceneManager.OpenScene(previous);}
  }
  private static async UniTask TravelMantisRiderLaunch() => await TravelMantisRiderLaunch(false);
  private static async UniTask TravelMantisRiderLaunch(bool checkpoint,bool upper=false,int departureSteps=24,int waveStep=-2,int facingLead=0,bool completeRoute=false,int lifecycle=0)
  {
   var p=await Enter(lifecycle==7?CARRIER_HIT_SCENE:upper?TRAVEL_EXIT_SCENE:TRAVEL_SCENE,lifecycle==7?CARRIER_HIT_CONFIG:upper?TRAVEL_EXIT_CONFIG:TRAVEL_CONFIG,true,checkpoint?new Vector2(201f,135.25f):new Vector2(195.5f,135.65f));var c=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardCarrierMotion>()).Single(x=>x!=null);var s=p.GetComponent<WindwardFlagActor>().Session;
   string scan=waveStep>=-1?$"-d{departureSteps}-w{waveStep}-l{facingLead}":"";int tick=0;float originalScale=Time.timeScale;
   if(lifecycle>0)scan+="-lifecycle"+lifecycle;
   var rows=new List<string>{"time\tpX\tpY\tcX\tcY\tcYVelocity\tcommandY\triding\tlaunchCount\tlaunching\tvx\tvy\tstate\tfacingRight\tinAction\tactionElapsed\tgenerated\tcanWave\trightWall\tleftWall\ttick"};WindwardCarrierPostPhysicsProbe post=null;
   async UniTask Tick(){await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);tick++;rows.Add(FormattableString.Invariant($"{Time.fixedTime:F6}\t{p.transform.position.x:F6}\t{p.transform.position.y:F6}\t{c.transform.position.x:F6}\t{c.transform.position.y:F6}\t{c.Support.Velocity.y:F6}\t{p.Context.Motor.CommandVelocity.y:F6}\t{p.Context.Support.Source==c.Support}\t{c.LaunchCount}\t{c.Launch.IsLaunching}\t{p.Context.Motor.Velocity.x:F6}\t{p.Context.Motor.Velocity.y:F6}\t{p.CurrentStateId}\t{p.Context.Facing.FacesRight}\t{s.InAction}\t{s.ActionElapsed:F6}\t{s.GeneratedCount}\t{s.CanWave}\t{(p.Context.Sensors.RightWall==null?"none":p.Context.Sensors.RightWall.bounds.ToString())}\t{(p.Context.Sensors.LeftWall==null?"none":p.Context.Sensors.LeftWall.bounds.ToString())}\t{tick}"));}
   void Track(){float x=p.transform.position.x+p.Context.Motor.Velocity.x*.1f;if(x<c.transform.position.x-.15f)Keys(Key.D);else if(x>c.transform.position.x+.15f)Keys(Key.A);else Keys();}
   async UniTask Until(Func<bool> condition,string label,float seconds=8){double end=Time.realtimeSinceStartupAsDouble+seconds;while(!condition()){await Tick();if(Time.realtimeSinceStartupAsDouble>end)throw new TimeoutException(label+" p="+p.transform.position+" c="+c.transform.position);}}
   try
   {
    if(checkpoint)
    {
     Evidence.Add("TRAVEL checkpoint Transform origin201,135.25; continuous keyboard approach, no mid-route teleport; S4 restore not tested");
     await Until(()=>p.Context.JumpWindow.HasGroundSupport,"checkpoint natural settling");
     Keys(Key.A,Key.Space);for(int i=0;i<18;i++)await Tick();Keys(Key.A);
     await Until(()=>p.transform.position.x<196.1f,"checkpoint clears original pillar");Keys();
     await Until(()=>p.Context.JumpWindow.HasGroundSupport,"checkpoint approach original ledge landing");
     Evidence.Add("TRAVEL checkpoint prefix reached "+p.transform.position);
    }
    Evidence.Add("TRAVEL original local ledge start195.5,135.65; not checkpoint/full exit; original carrier193.25,135.5 and Up mushroom184,132.75; real keyboard wave, no injected wind or direct launch");
    Keys(Key.A,Key.J);await Until(()=>s.InAction&&s.ActionElapsed>=.06f,"first actual left wave from original ledge");Keys();await Until(()=>!s.InAction&&s.GeneratedCount==1,"original ledge wave completes before first boarding");
    Keys(Key.A,Key.Space);for(int hold=0;hold<16;hold++)await Tick();
    Check(p.Context.Sensors.Shape.bounds.min.y>136.15f,"long keyboard boarding clears original mantis");
    double boardDeadline=Time.realtimeSinceStartupAsDouble+8;while(p.Context.Support.Source!=c.Support){Track();await Tick();if(Time.realtimeSinceStartupAsDouble>boardDeadline)throw new TimeoutException("original travel actual boarding p="+p.transform.position);}
    Keys();for(int i=0;i<6;i++)await Tick();
    double deadline=Time.realtimeSinceStartupAsDouble+10;
    bool renewed=false;
    while(c.LaunchCount==0)
    {
     if(!renewed&&s.GeneratedCount==1&&!s.InAction&&c.transform.position.x<188.8f&&Mathf.Abs(c.Support.Velocity.x)<.2f&&p.Context.Support.Source==c.Support)
     {
      renewed=true;Keys(Key.A,Key.J);await Until(()=>s.InAction&&s.ActionElapsed>=.06f,"second actual left wave at new carrier location");Keys();Evidence.Add("TRAVEL second actual wave at "+p.transform.position+" carrier="+c.transform.position);
     }
     else Track();
     await Tick();if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("original mushroom carrier contact p="+p.transform.position+" c="+c.transform.position+" generated="+s.GeneratedCount);
    }
    Check(p.Context.Support.Source==c.Support,"original mushroom accepted with actual rider");
    if(lifecycle>0)
    {
     Check(c.Launch.IsLaunching,"lifecycle enters during actual original mushroom launch");
     if(lifecycle==1){var cp=c.Support.Body.position;var pp=p.transform.position;Time.timeScale=0;await UniTask.Delay(200,true);Check(c.Launch.IsLaunching&&Vector2.Distance(cp,c.Support.Body.position)<.001f&&Vector3.Distance(pp,p.transform.position)<.001f,"active rider launch pause freezes both");Time.timeScale=originalScale;}
     else if(lifecycle==2)
     {
      var owner=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardMushroom>()).Single(x=>x!=null);
      owner.enabled=false;for(int n=0;n<2;n++)await Tick();Check(!c.Launch.IsLaunching,"original launch owner disable clears request");
      Check(p.Context.Support.Source==c.Support,"owner disable preserves actual rider");
      owner.enabled=true;
      for(int n=0;n<8;n++)await Tick();Check(!c.Launch.IsLaunching&&c.LaunchCount==1,"reenabled old owner cannot resume expired launch");
      Evidence.Add("LIFECYCLE owner disabled during actual room launch; rider retained; no stale reactivation; interrupted trajectory intentionally not an exit route");return;
     }
     else if(lifecycle>=7)
     {
      if(lifecycle==7)
      {
       var trap=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<Game.Entity.EntityContactTrap>()).Single(x=>x!=null);
       post=p.gameObject.AddComponent<WindwardCarrierPostPhysicsProbe>();post.Player=p;post.Support=c.Support;await Tick();
       float hp=p.Context.Health.Current;trap.transform.position=p.transform.position;trap.Shape.enabled=true;Physics2D.SyncTransforms();
       await Until(()=>p.Context.Health.Current<hp,"actual contact damage while riding launch",2);trap.Shape.enabled=false;
       Check(c.Launch.IsLaunching,"damage landed before carrier request expiry");
       Check(p.Context.Health.Current==hp-1&&p.CurrentStateId!="life.hit","approved damage-only scheme preserved");
       for(int n=0;n<24;n++){await Tick();post.ObserveSubmission(n);Check(p.Context.Support.Source==c.Support,"damage keeps actual rider "+n);}
       await Tick();Check(post.Samples==24&&!post.Mismatch,"damage rider physical displacement and velocity");
       Check(!c.Launch.IsLaunching&&c.LaunchCount==1,"damage does not restart or retain expired carrier launch");
       Evidence.Add("LIFECYCLE damage-only real contact; approved reaction disabled; 24 physical samples; no death/reaction-enabled claim");return;
      }
      var oldScene=p.gameObject.scene;var oldLaunch=c.Launch;var oldField=s.SelfField;var oldActor=p.GetEntityId();
      if(lifecycle==8)
      {
       var result=await PlayerModule.Instance.ExitToMenuAsync(Ember.Core.GameLauncher.Instance.Fsm,null);
       Check(result.Status==PlayerExitStatus.Completed,"formal no-save menu exit completed");
       Check(!PlayerModule.Instance.HasSession,"exit releases player session");
      }
      else
      {
       var next=await Enter(PresentationScene(WindwardCarrierKind.Cloud),PresentationConfig(WindwardCarrierKind.Cloud),true,new Vector2(148.6f,31.65f));
       Check(next.GetEntityId()!=oldActor,"cross scene commits new player owner");
       var nextCarrier=next.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardCarrierMotion>()).Single(x=>x!=null);
       for(int n=0;n<20;n++)await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
       Check(!nextCarrier.Launch.IsLaunching&&nextCarrier.LaunchCount==0,"old scene cannot launch new carrier");
       Check(next.GetComponent<WindwardFlagActor>().Session.GeneratedCount==0,"old self wind does not migrate");
       Keys(Key.D);await Wait(()=>next.Context.Motor.Velocity.x>1,"cross-scene new player input works");Keys();
      }
      Check(!oldScene.isLoaded&&p==null&&c==null,"old player and carrier scene released");
      Check(!oldLaunch.IsLaunching,"destroyed carrier managed request flag cleared by lifecycle");
      Check(oldField==null||!oldField.IsAlive,"old scene self field cleared");
      Check(Mathf.Approximately(Time.timeScale,originalScale),"transition restores time scale");
      Evidence.Add("LIFECYCLE transition="+lifecycle+" oldScene="+oldScene.path+" oldActor="+oldActor+" request cleared; no save/checkpoint completion claim");return;
     }
     else
     {
      var owner=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardMushroom>()).Single(x=>x!=null);
      post=p.gameObject.AddComponent<WindwardCarrierPostPhysicsProbe>();post.Player=p;post.Support=c.Support;Keys();
      await Tick(); // Prime the read-only pre-physics positions before lifecycle mutation.
      Check(c.Launch.IsLaunching,"owner lifecycle starts before original launch expiry");
      WindwardMushroom next=null;
      if(lifecycle>=4)
      {
       var g=new GameObject("IndependentReplacementMushroomOwner");UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(g,p.gameObject.scene);
       next=g.AddComponent<WindwardMushroom>();var r=owner.CarrierRequest;
       next.Configure("lifecycle-replacement",true,0,r.Velocity.y,sourceHoldFrames:Mathf.RoundToInt(r.Duration*60)-1);
       Check(next.TryEnter(c.GetComponent<BoxCollider2D>()),"replacement accepted through public product trigger entry");
       Check(c.LaunchCount==2&&c.LastLaunch.SourceId=="lifecycle-replacement","new owner replaces old request once");
      }
      UnityEngine.Object.Destroy(owner.gameObject);
      Evidence.Add("OWNER lifecycle="+lifecycle+" original contact real keyboard; replacement uses explicit product TryEnter diagnostic, original Y/duration, no teleport; old owner Destroy deferred");
      int observed=0;
      for(int n=0;n<24;n++)
      {
       await Tick();post.ObserveSubmission(observed++);
       Check(p.Context.Support.Source==c.Support,"owner lifecycle actual rider step "+n);
       if(n==2)
       {
        Check(owner==null,"old owner destruction completed");
        Check(c.Launch.IsLaunching==(lifecycle>=4),"old owner cleanup does not clear replacement");
       }
       if(n==3&&lifecycle==5){next.enabled=false;Evidence.Add("NEW OWNER disabled at fixed="+Time.fixedTime);}
       if(n==3&&lifecycle==6){UnityEngine.Object.Destroy(next.gameObject);Evidence.Add("NEW OWNER destroy requested at fixed="+Time.fixedTime);}
       if(n>=6&&lifecycle!=4)Check(!c.Launch.IsLaunching,"invalid owner request remains cleared step "+n);
       if(n==7&&lifecycle==5)next.enabled=true;
       if(n>=12)Check(!c.Launch.IsLaunching,"no stale launch after expiry or reenable step "+n);
      }
      await Tick();Check(post.Samples==24&&!post.Mismatch,"lifecycle physical displacement and postphysics velocity preserve rider");
      Check(c.LaunchCount==(lifecycle==3?1:2),"no late duplicate launch or old request resurrection");
      Evidence.Add("OWNER PASS lifecycle="+lifecycle+" samples="+post.Samples+" launchCount="+c.LaunchCount+" final="+p.transform.position+"; scope interrupted original-room lifecycle, not full exit");return;
     }
    }

    post=p.gameObject.AddComponent<WindwardCarrierPostPhysicsProbe>();post.Player=p;post.Support=c.Support;Keys();bool rose=false,expired=false;
    for(int i=0;i<departureSteps;i++){await Tick();post.ObserveSubmission(i);Check(p.Context.Support.Source==c.Support,"original room launch rider step "+i);Check(Mathf.Abs(c.Support.Velocity.y-p.Context.Motor.CommandVelocity.y)<.04f,"original room launch submitted Y "+i);rose|=c.Support.Velocity.y>5;expired|=!c.Launch.IsLaunching;}
    await Tick();Check(rose&&(expired||departureSteps<11)&&!post.Mismatch&&post.Samples==departureSteps,"original room launch physical rise expiry descent");
    Evidence.Add($"TRAVEL departure-request tick={tick} fixed={Time.fixedTime:F6} p={p.transform.position} v={p.Context.Motor.Velocity} carrier={c.transform.position} generated={s.GeneratedCount} canWave={s.CanWave}");
    Keys(upper?Key.D:Key.A,Key.Space);await Until(()=>p.Context.Support.Source!=c.Support&&p.Context.Motor.Velocity.y>0,"actual departure after original mushroom ride");
    if(waveStep>=-1)
    {
     int departed=tick;Evidence.Add($"SCAN departed tick={tick} p={p.transform.position} v={p.Context.Motor.Velocity} d={departureSteps} w={waveStep} lead={facingLead}");
     bool issued=false,actionSeen=false,contact=false;float maxY=p.transform.position.y,contactY=-999;int actionTick=-1,generatedBefore=s.GeneratedCount;
     for(int i=0;i<160;i++)
     {
      if(waveStep>=0&&i==waveStep-facingLead)Keys(Key.A);
      if(waveStep>=0&&i==waveStep){Keys(Key.A,Key.J);issued=true;Evidence.Add($"SCAN wave-request tick={tick} p={p.transform.position} faceRight={p.Context.Facing.FacesRight} canWave={s.CanWave}");}
      if(issued&&s.InAction&&!actionSeen){actionSeen=true;actionTick=tick;Evidence.Add($"SCAN action-start tick={tick} p={p.transform.position} faceRight={p.Context.Facing.FacesRight}");}
      if(actionSeen&&s.ActionElapsed>=.06f)Keys(Key.D);
      else if(!issued&&!(waveStep>=0&&i>=waveStep-facingLead))Keys(i<16?new[]{Key.D,Key.Space}:new[]{Key.D});
      await Tick();maxY=Mathf.Max(maxY,p.transform.position.y);
      if(p.Context.Sensors.RightWall!=null&&p.transform.position.x>191&&p.transform.position.x<193.1f){contactY=Mathf.Max(contactY,p.transform.position.y);if(p.transform.position.y>142.5f){contact=true;break;}}
      if(p.transform.position.y<132)break;
     }
     Evidence.Add($"SCAN outcome d={departureSteps} w={waveStep} lead={facingLead} departureTick={departed} actionTick={actionTick} maxY={maxY:F6} contactY={contactY:F6} generatedDelta={s.GeneratedCount-generatedBefore} highContact={contact}");
     Check(contact,"scan original high wall contact (diagnostic, not exit)");
     if(!completeRoute)return;
     Evidence.Add("ROUTE corrected geometry: original pillar joins ceiling; lower opening to Crossroad first, then upper approach; no pillar-top acceptance");
     int held=0;double routeDeadline=Time.realtimeSinceStartupAsDouble+12;
     while(!(p.transform.position.x>209&&p.Context.JumpWindow.HasGroundSupport))
     {
      if(held>0){Keys(Key.D,Key.Space);held--;}
      else if(p.Context.JumpWindow.HasGroundSupport&&p.Context.Sensors.RightWall!=null){held=15;Keys(Key.D,Key.Space);}
      else Keys(Key.D);
      await Tick();if(Time.realtimeSinceStartupAsDouble>routeDeadline)throw new TimeoutException("lower original exit and adjacent landing "+p.transform.position);
     }
     Keys();for(int i=0;i<8;i++){await Tick();Check(p.Context.JumpWindow.HasGroundSupport,"Crossroad adjacent landing stable "+i);}
     Evidence.Add("ROUTE lower original exit adjacent landing "+p.transform.position+" source="+p.Context.Sensors.Ground.name);
     // Only keyboard traversal: climb the actual Crossroad shaft, never the sealed Travel column.
     Keys(Key.A,Key.Space);await Until(()=>p.Context.Sensors.LeftWall!=null&&p.transform.position.y>138,"Crossroad left shaft contact");
     Keys(Key.A);for(int i=0;i<3;i++)await Tick();
     Keys(Key.A,Key.Space);await Until(()=>p.CurrentStateId=="wall-jump","shaft first vertical jump");for(int i=0;i<16;i++)await Tick();Keys(Key.A);for(int i=0;i<3;i++)await Tick();
     Keys(Key.A,Key.Space);await Until(()=>p.Context.Motor.Velocity.x>10&&p.Context.Motor.Velocity.y>0,"shaft outward second jump");Keys(Key.D,Key.Space);for(int i=0;i<16;i++)await Tick();Keys(Key.D);
     await Until(()=>p.transform.position.x>213,"original opposite platform reach");Keys();
     await Until(()=>p.Context.JumpWindow.HasGroundSupport&&p.Context.Sensors.Ground.name=="SourceTravelExitCrossroadGrid"&&p.Context.Sensors.Shape.bounds.min.y>143.7f,"original opposite platform actual landing");
     Evidence.Add("ROUTE opposite original platform landing "+p.transform.position);
     double edgeDeadline=Time.realtimeSinceStartupAsDouble+5;
     while(Mathf.Abs(p.transform.position.x-212.65f)>.08f||Mathf.Abs(p.Context.Motor.Velocity.x)>.2f){float predicted=p.transform.position.x+p.Context.Motor.Velocity.x*.12f;if(predicted<212.6f)Keys(Key.D);else if(predicted>212.7f)Keys(Key.A);else Keys();await Tick();if(Time.realtimeSinceStartupAsDouble>edgeDeadline)throw new TimeoutException("original platform edge approach "+p.transform.position);}
     Check(p.Context.JumpWindow.HasGroundSupport,"opposite platform edge still actual ground");
     Keys(Key.A,Key.Space);for(int i=0;i<16;i++)await Tick();Keys(Key.A);
     await Until(()=>p.Context.Sensors.LeftWall!=null&&Mathf.Abs(p.Context.Sensors.LeftWall.bounds.max.x-209)<.01f&&p.Context.Sensors.LeftWall.bounds.min.y>147&&p.transform.position.y>146,"upper left wall after real landing");
     Keys(Key.A);for(int i=0;i<3;i++)await Tick();Keys(Key.A,Key.Space);await Until(()=>p.CurrentStateId=="wall-jump","refreshed first vertical wall jump");for(int i=0;i<16;i++)await Tick();Keys(Key.A);
     await Until(()=>p.transform.position.x<206.5f&&p.Context.Sensors.Shape.bounds.min.y>149.75f,"Crossroad upper crossing");Keys();
     await Until(()=>p.transform.position.y<147&&p.transform.position.y>144,"Crossroad upper opening descent");Keys(Key.A);
     await Until(()=>p.transform.position.x<200&&p.Context.JumpWindow.HasGroundSupport,"Travel upper opening original adjacent landing");Keys();
     for(int i=0;i<8;i++){await Tick();Check(p.Context.JumpWindow.HasGroundSupport,"upper original landing stable "+i);}
     Evidence.Add("ROUTE upper opening reached from original Crossroad passage "+p.transform.position);return;
    }
    if(upper)
    {
     for(int i=0;i<16;i++)await Tick();Keys(Key.D);
     await Until(()=>p.transform.position.x>=186f,"upper wave window");
     Keys(Key.A,Key.J);await Until(()=>s.InAction&&s.ActionElapsed>=.06f,"upper actual wave preparation");Keys(Key.D);
     await Until(()=>p.Context.Sensors.RightWall!=null&&p.transform.position.x>191&&p.transform.position.y>142.5f,"original right upper column high contact",8);
     Evidence.Add("TRAVEL right wall contact "+p.transform.position);
     Keys(Key.D,Key.Space);await Until(()=>p.CurrentStateId=="wall-jump","upper original right wall jump");
     for(int i=0;i<18;i++)await Tick();Keys(Key.D);
     await Until(()=>p.Context.JumpWindow.HasGroundSupport&&p.transform.position.y>149,"upper original column landing",8);
     Evidence.Add("TRAVEL upper ledge "+p.transform.position);
     Evidence.Add("SCOPE upper ledge diagnostic only; original exit pending");return;
    }
    double landingDeadline=Time.realtimeSinceStartupAsDouble+10;
    while(!(p.Context.JumpWindow.HasGroundSupport&&p.Context.Support.Source!=c.Support&&p.transform.position.x>181&&p.transform.position.x<182.7f))
    {
     float predicted=p.transform.position.x+p.Context.Motor.Velocity.x*.12f;if(predicted<181.65f)Keys(Key.D);else if(predicted>181.95f)Keys(Key.A);else Keys();
     await Tick();if(Time.realtimeSinceStartupAsDouble>landingDeadline)throw new TimeoutException("original terrain beside carrier landing p="+p.transform.position+" c="+c.transform.position);
    }
    Keys();for(int i=0;i<8;i++){await Tick();Check(p.Context.JumpWindow.HasGroundSupport&&p.Context.Support.Source!=c.Support,"original static landing stable "+i);}
    Check(c.LaunchCount==1,"original room unique launch");Evidence.Add("TRAVEL final original terrain "+p.transform.position+" source="+p.Context.Sensors.Ground.name);
   }
   finally{Time.timeScale=originalScale;Keys();if(post!=null)File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("travel-launch-postphysics"+scan)+".tsv",post.Rows);File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("travel-launch"+scan)+".tsv",rows);if(!Ember.Core.GameLauncher.Instance.Fsm.Is<Ember.Core.MainState>())await Leave(p,s.SelfField);}
  }
  private static async UniTask CarrierReturnLifecycle(WindwardCarrierKind kind)
  {
   var p=await Enter(PresentationScene(kind),PresentationConfig(kind),true,kind==WindwardCarrierKind.Mantis?new Vector2(62,53.65f):new Vector2(148.6f,31.65f));var c=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardCarrierMotion>()).Single(x=>x!=null);var view=c.GetComponent<WindwardCarrierPresentation>();float oldScale=Time.timeScale;
   try
   {
    Evidence.Add("LIFECYCLE "+kind+" explicit owned RequestReturn diagnostics; not natural death/boarding/expiry route; three cycles normal/pause/whole-object-disable");
    for(int i=0;i<3;i++)
    {
     Check(view.RequestReturn(),"return request accepted cycle "+i);Check(!view.RequestReturn(),"duplicate return request rejected cycle "+i);
     if(i==1){Time.timeScale=0;Vector2 at=c.Support.Body.position;await UniTask.Delay(200,true);Check(c.Returning&&view.ReturnCount==i&&Vector2.Distance(c.Support.Body.position,at)<.001f,"pause freezes return and platform");Time.timeScale=oldScale;}
     if(i==2){c.gameObject.SetActive(false);await UniTask.Delay(200,true);Check(view.ReturnCount==i,"disabled return no late completion");c.gameObject.SetActive(true);}
     await Wait(()=>view.ReturnCount==i+1,"original animation event return cycle "+i);
     Check(view.OriginEventCount==i+1&&!c.Returning&&c.GetComponents<Collider2D>().All(x=>x.enabled),"return events unique and colliders restored cycle "+i);
     Check(Vector2.Distance(c.transform.position,view.Origin)<.3f,"return origin cycle "+i);
     Evidence.Add("LIFECYCLE "+kind+" cycle="+i+" return="+view.ReturnCount+" originEvents="+view.OriginEventCount+" pos="+c.transform.position);
    }
   }
   finally{Time.timeScale=oldScale;if(c!=null&&!c.gameObject.activeSelf)c.gameObject.SetActive(true);await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
  }
 }
}
