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
 static string OtherCloudScene(string id)=>CARRIER_FOLDER+"/WindwardCloud"+id+".unity";
 static string OtherCloudConfig(string id)=>CARRIER_FOLDER+"/WindwardCloud"+id+"Config.asset";
 public static string PrepareRemainingClouds(){
  if(EditorApplication.isPlayingOrWillChangePlaymode||EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved Edit required");
  string[] ids={"1873305656","572574749","1352656841","811923621"};
  Vector2[][] positions={new[]{new Vector2(-8.75f,-6.55f)},new[]{new Vector2(76.75f,16.25f)},new[]{new Vector2(113.25f,16.75f),new Vector2(127.75f,24)},new[]{new Vector2(230.5f,46.75f)}};
  string[][] owners={new[]{"396141561"},new[]{"385420183"},new[]{"613322934","1576456167"},new[]{"1208950963"}};
  for(int n=0;n<ids.Length;n++){
   string id=ids[n],scenePath=OtherCloudScene(id);
   string data="Migration/Mountain/s3-remaining-cloud-"+id+".json";PrepareDandelionRoom(data,scenePath,OtherCloudConfig(id));string previous=EditorSceneManager.GetActiveScene().path;
   try{var scene=EditorSceneManager.OpenScene(scenePath);if(scene.GetRootGameObjects().Any(g=>g.GetComponent<WindwardCarrierMotion>()!=null))continue;
    for(int i=0;i<positions[n].Length;i++){var g=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(CARRIER_FOLDER+"/WindwardCloudOriginalPresentation.prefab")),scene);g.name="summit/"+owners[n][i]+"/cloud-6456879110428914513";g.transform.position=positions[n][i];}
    var input=JsonUtility.FromJson<RestInput>(File.ReadAllText(data));foreach(var platform in input.platforms){var g=new GameObject(platform.id);g.transform.position=platform.worldOrigin;var c=g.AddComponent<BoxCollider2D>();c.offset=new Vector2(0,.35f);c.size=new Vector2(1,.3f);c.usedByEffector=true;var e=g.AddComponent<PlatformEffector2D>();e.useOneWay=true;e.surfaceArc=179.5f;e.sideArc=1;e.useSideFriction=false;e.useSideBounce=false;}
    var wall=AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Development/Windward/SecretWalls/summit_"+id+"_secret-wall-6758363641896236044.prefab"));if(wall==null)throw new InvalidOperationException("Source wall missing");PrefabUtility.InstantiatePrefab(wall,scene);EditorSceneManager.SaveScene(scene);
   }finally{EditorSceneManager.OpenScene(previous);}
  }
  return "Four original cloud room candidates; runtime acceptance separate";
 }
 static async UniTask MoveWithCloudRoute(){
  var p=await Enter(OtherCloudScene("1873305656"),OtherCloudConfig("1873305656"),true,new Vector2(-15,-5));
  var c=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardCarrierMotion>()).Single(x=>x!=null);var s=p.GetComponent<WindwardFlagActor>().Session;
  var rows=new List<string>{"time\tx\ty\tvx\tvy\tcx\tcy\tcvx\trider\twaves\twindTarget\tstate\tinputH"};bool driven=false;string phase="initial";
  async UniTask Tick(){await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);driven|=s.SelfField!=null&&c.Support.Velocity.x>.1f;rows.Add(FormattableString.Invariant($"{Time.fixedTime:F6}\t{p.transform.position.x:F6}\t{p.transform.position.y:F6}\t{p.Context.Motor.Velocity.x:F6}\t{p.Context.Motor.Velocity.y:F6}\t{c.transform.position.x:F6}\t{c.transform.position.y:F6}\t{c.Support.Velocity.x:F6}\t{p.Context.Support.Source==c.Support}\t{s.GeneratedCount}\t{c.WindTarget}\t{phase}:{p.CurrentStateId}\t{p.Context.Input.Horizontal}"));}
  async UniTask Until(Func<bool> done,string label,float seconds=8){double end=Time.realtimeSinceStartupAsDouble+seconds;while(!done()){await Tick();if(Time.realtimeSinceStartupAsDouble>end)throw new TimeoutException(label+" p="+p.transform.position+" cloud="+c.transform.position);}}
  void Track(){float dx=c.transform.position.x-p.transform.position.x-p.Context.Motor.Velocity.x*.15f;if(dx>.12f)Keys(Key.D);else if(dx<-.12f)Keys(Key.A);else Keys();}
  try{
   var neighbor=JsonUtility.FromJson<DandelionRoomData>(File.ReadAllText("Migration/Mountain/s3-move-cloud-neighbor.json"));int ni=0;foreach(var b in neighbor.boxes)Obstacle(p,"Wall and Jump original neighbor "+ni++,new Vector2(b.x,b.y),new Vector2(b.w,b.h));
   Evidence.Add("MOVE CLOUD original checkpoint -15,-5; no post-entry placement; original geometry, frozen scheme");
   Keys(Key.D);await Until(()=>p.transform.position.x>-13.1f,"original ledge approach");Keys(Key.D,Key.Space);for(int i=0;i<16;i++)await Tick();
   double end=Time.realtimeSinceStartupAsDouble+8;while(p.Context.Support.Source!=c.Support){Track();await Tick();if(Time.realtimeSinceStartupAsDouble>end)throw new TimeoutException("Move cloud initial boarding "+p.transform.position);}
   for(int i=0;i<8;i++){Track();await Tick();Check(p.Context.Support.Source==c.Support,"Move cloud initial stable "+i);}
   phase="warmup";for(int i=0;i<50;i++){Track();await Tick();}
   phase="wave";var queued=QueueRegressionFlagJump(s,"Move with Cloud actual flag jump");Keys(Key.D,Key.J);await Until(()=>s.FlagJumpCount>0,"Move cloud flag jump");await queued;
   phase="follow";end=Time.realtimeSinceStartupAsDouble+12;
   while(!(driven&&c.transform.position.x>5.5f&&p.Context.Support.Source==c.Support)){
    Track();await Tick();if(Time.realtimeSinceStartupAsDouble>end)throw new TimeoutException("Move cloud wind follow "+p.transform.position+" cloud="+c.transform.position);
   }
   Evidence.Add("MOVE CLOUD actual driven rider "+p.transform.position+" cloud="+c.transform.position);phase="right landing";
   Keys(Key.D);await Until(()=>p.transform.position.x>7.6f,"Move cloud leave under original hanging wall",2);
   Keys(Key.D,Key.Space);for(int i=0;i<24;i++)await Tick();Keys(Key.D);await Until(()=>p.Context.Sensors.RightWall,"Move cloud right wall contact");for(int i=0;i<3;i++)await Tick();phase="right wall jump";Keys(Key.D,Key.Space);for(int i=0;i<24;i++)await Tick();Keys(Key.D);await Until(()=>p.transform.position.x>12.5f,"Move cloud original right ledge");Keys();await Until(()=>p.Context.JumpWindow.HasGroundSupport,"Move cloud original right landing");
   for(int i=0;i<8;i++){Keys();await Tick();Check(p.Context.JumpWindow.HasGroundSupport,"Move cloud stable right "+i);}
   Check(driven,"Move cloud actual own wind motion");Evidence.Add("MOVE CLOUD right original terrain PASS "+p.transform.position);
   phase="original exit";Keys(Key.D,Key.Space);for(int i=0;i<24;i++)await Tick();Keys(Key.D);await Until(()=>p.transform.position.x>21.5f,"Move cloud original x20 exit");Keys();await Until(()=>p.Context.JumpWindow.HasGroundSupport,"Wall and Jump original adjacent landing");for(int i=0;i<8;i++){await Tick();Check(p.Context.JumpWindow.HasGroundSupport&&p.transform.position.x>20,"Move cloud adjacent stable "+i);}
   Evidence.Add("MOVE CLOUD full physical exit and adjacent original landing PASS "+p.transform.position+"; no S4 transition acceptance");
  }finally{Keys();File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("move-cloud-route")+".tsv",rows);await Leave(p,s.SelfField);}
 }

 static async UniTask FromWallCloudRoute(){
  var p=await Enter(OtherCloudScene("572574749"),OtherCloudConfig("572574749"),true,new Vector2(62,6.5f));
  var c=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardCarrierMotion>()).Single(x=>x!=null);var session=p.GetComponent<WindwardFlagActor>().Session;
  string phase="approach";var rows=new List<string>{"time\tx\ty\tvx\tvy\tcx\tcy\trider\trightWall\tstate"};
  async UniTask Tick(){await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);rows.Add(FormattableString.Invariant($"{Time.fixedTime:F6}\t{p.transform.position.x:F6}\t{p.transform.position.y:F6}\t{p.Context.Motor.Velocity.x:F6}\t{p.Context.Motor.Velocity.y:F6}\t{c.transform.position.x:F6}\t{c.transform.position.y:F6}\t{p.Context.Support.Source==c.Support}\t{p.Context.Sensors.RightWall!=null}\t{phase}:{p.CurrentStateId}"));}
  async UniTask Until(Func<bool> done,string label,float seconds=6){double end=Time.realtimeSinceStartupAsDouble+seconds;while(!done()){await Tick();if(Time.realtimeSinceStartupAsDouble>end)throw new TimeoutException(label+" p="+p.transform.position);}}
  try{
   var neighbor=JsonUtility.FromJson<DandelionRoomData>(File.ReadAllText("Migration/Mountain/s3-from-wall-cloud-neighbor.json"));int ni=0;foreach(var b in neighbor.boxes)Obstacle(p,"Two Cloud original neighbor "+ni++,new Vector2(b.x,b.y),new Vector2(b.w,b.h));
   Evidence.Add("FROM WALL CLOUD original checkpoint 62,6.5; original terrain and frozen scheme; no post-entry placement");
   Keys(Key.D);await Until(()=>p.transform.position.x>63.8f,"original left step approach");Keys(Key.D,Key.Space);for(int i=0;i<18;i++)await Tick();Keys();await Until(()=>p.Context.JumpWindow.HasGroundSupport,"original left step landing");
   phase="wall approach";Keys(Key.D);await Until(()=>p.transform.position.x>67.8f,"left ledge edge");Keys(Key.D,Key.Space);for(int i=0;i<24;i++)await Tick();Keys(Key.D);await Until(()=>p.Context.Sensors.RightWall!=null,"original middle wall");for(int i=0;i<3;i++)await Tick();
   phase="first wall jump";Keys(Key.D,Key.Space);for(int i=0;i<19;i++)await Tick();Keys(Key.D);for(int i=0;i<3;i++)await Tick();
   phase="second wall jump";Keys(Key.D,Key.Space);await Until(()=>p.Context.Sensors.LeftWall!=null,"original upper left wall",3);Keys(Key.A);for(int i=0;i<3;i++)await Tick();
   phase="upper left wall jump";Keys(Key.D,Key.Space);for(int i=0;i<24;i++)await Tick();Keys(Key.D);await Until(()=>p.transform.position.x>76&&p.transform.position.y>15.6f,"original cloud approach",4);Keys();await Until(()=>p.Context.JumpWindow.HasGroundSupport,"original middle support",4);
   if(p.Context.Support.Source!=c.Support){phase="cloud jump";Keys(Key.Space);for(int i=0;i<20;i++)await Tick();Keys();}
   await Until(()=>p.Context.Support.Source==c.Support,"original cloud boarding");for(int i=0;i<8;i++){await Tick();Check(p.Context.Support.Source==c.Support,"From wall cloud stable "+i);}
   Evidence.Add("FROM WALL CLOUD boarding PASS "+p.transform.position);
   phase="cloud wave";for(int i=0;i<50;i++)await Tick();var queued=QueueRegressionFlagJump(session,"From wall cloud actual flag jump");Keys(Key.D,Key.J);await Until(()=>session.FlagJumpCount>0,"from wall cloud flag jump");await queued;
   phase="cloud follow";double deadline=Time.realtimeSinceStartupAsDouble+12;bool driven=false;while(!(driven&&c.transform.position.x>89&&p.Context.Support.Source==c.Support)){
    driven|=session.SelfField!=null&&c.Support.Velocity.x>.1f;float dx=c.transform.position.x-p.transform.position.x-p.Context.Motor.Velocity.x*.15f;if(dx>.12f)Keys(Key.D);else if(dx<-.12f)Keys(Key.A);else Keys();await Tick();if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("From wall cloud driven follow p="+p.transform.position+" c="+c.transform.position);
   }
   Evidence.Add("FROM WALL CLOUD driven rider "+p.transform.position+" cloud="+c.transform.position);phase="right landing";Keys(Key.D,Key.Space);for(int i=0;i<24;i++)await Tick();Keys(Key.D);await Until(()=>p.transform.position.x>95.5f,"original right ledge");Keys();await Until(()=>p.Context.JumpWindow.HasGroundSupport,"original right landing");for(int i=0;i<8;i++){await Tick();Check(p.Context.JumpWindow.HasGroundSupport,"From wall cloud right stable "+i);}
   Evidence.Add("FROM WALL CLOUD continuous right landing PASS "+p.transform.position);
   phase="original exit";Keys(Key.D);await Until(()=>p.transform.position.x>101.5f,"From wall original x100 exit");Keys();await Until(()=>p.Context.JumpWindow.HasGroundSupport,"Two Cloud adjacent landing");for(int i=0;i<8;i++){await Tick();Check(p.Context.JumpWindow.HasGroundSupport&&p.transform.position.x>100,"From wall adjacent stable "+i);}Evidence.Add("FROM WALL CLOUD full physical exit and original adjacent landing PASS "+p.transform.position+"; not S4");
  }finally{Keys();File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("from-wall-cloud-route")+".tsv",rows);await Leave(p,session.SelfField);}
 }

 static async UniTask TwoCloudRoute(){
  var p=await Enter(OtherCloudScene("1352656841"),OtherCloudConfig("1352656841"),true,new Vector2(106,18));
  var clouds=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardCarrierMotion>()).Where(x=>x!=null).OrderBy(x=>x.transform.position.x).ToArray();var c=clouds[0];var upper=clouds[1];var session=p.GetComponent<WindwardFlagActor>().Session;
  string phase="approach";var rows=new List<string>{"time\tx\ty\tvx\tvy\tcx\tcy\tupperX\tupperY\tlowerRider\tupperRider\trightWall\tstate"};
  async UniTask Tick(){await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);rows.Add(FormattableString.Invariant($"{Time.fixedTime:F6}\t{p.transform.position.x:F6}\t{p.transform.position.y:F6}\t{p.Context.Motor.Velocity.x:F6}\t{p.Context.Motor.Velocity.y:F6}\t{c.transform.position.x:F6}\t{c.transform.position.y:F6}\t{upper.transform.position.x:F6}\t{upper.transform.position.y:F6}\t{p.Context.Support.Source==c.Support}\t{p.Context.Support.Source==upper.Support}\t{p.Context.Sensors.RightWall!=null}\t{phase}:{p.CurrentStateId}"));}
  async UniTask Until(Func<bool> done,string label,float seconds=6){double end=Time.realtimeSinceStartupAsDouble+seconds;while(!done()){await Tick();if(Time.realtimeSinceStartupAsDouble>end)throw new TimeoutException(label+" p="+p.transform.position);}}
  void Track(WindwardCarrierMotion target){float dx=target.transform.position.x-p.transform.position.x-p.Context.Motor.Velocity.x*.15f;if(dx>.12f)Keys(Key.D);else if(dx<-.12f)Keys(Key.A);else Keys();}
  try{
   var neighbor=JsonUtility.FromJson<DandelionRoomData>(File.ReadAllText("Migration/Mountain/s3-two-cloud-neighbor.json"));int ni=0;foreach(var b in neighbor.boxes)Obstacle(p,"Follow Cloud original neighbor "+ni++,new Vector2(b.x,b.y),new Vector2(b.w,b.h));
   Evidence.Add("TWO CLOUD original checkpoint 106,18; frozen scheme and source geometry; no post-entry placement");
   Keys(Key.D);await Until(()=>p.transform.position.x>107.8f,"original generated support approach");Keys(Key.D,Key.Space);for(int i=0;i<20;i++)await Tick();double deadline=Time.realtimeSinceStartupAsDouble+6;while(p.Context.Support.Source!=c.Support){Track(c);await Tick();if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("Two cloud first boarding p="+p.transform.position);}
   for(int i=0;i<8;i++){Track(c);await Tick();Check(p.Context.Support.Source==c.Support,"Two cloud first stable "+i);}
   phase="lower wave";for(int i=0;i<50;i++){Track(c);await Tick();}var queued=QueueRegressionFlagJump(session,"Two cloud actual flag jump");Keys(Key.D,Key.J);await Until(()=>session.FlagJumpCount>0,"Two cloud flag jump");await queued;
   phase="lower drive";deadline=Time.realtimeSinceStartupAsDouble+12;bool driven=false;while(!(driven&&c.transform.position.x>128&&p.Context.Support.Source==c.Support)){driven|=session.SelfField!=null&&c.Support.Velocity.x>.1f;Track(c);await Tick();if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("Two cloud lower follow p="+p.transform.position+" c="+c.transform.position);}
   Evidence.Add("TWO CLOUD lower driven rider "+p.transform.position+" cloud="+c.transform.position);phase="right wall";Keys(Key.D,Key.Space);for(int i=0;i<24;i++)await Tick();Keys(Key.D);await Until(()=>p.Context.Sensors.RightWall!=null&&p.transform.position.y>20,"Two cloud original upper right wall");for(int i=0;i<3;i++)await Tick();Keys(Key.D,Key.Space);for(int i=0;i<19;i++)await Tick();Keys(Key.D);for(int i=0;i<3;i++)await Tick();phase="right second wall jump";Keys(Key.A,Key.Space);for(int i=0;i<18;i++)await Tick();
   phase="upper boarding";deadline=Time.realtimeSinceStartupAsDouble+6;while(p.Context.Support.Source!=upper.Support){Track(upper);await Tick();if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("Two cloud upper boarding p="+p.transform.position);}
   for(int i=0;i<8;i++){Track(upper);await Tick();Check(p.Context.Support.Source==upper.Support,"Two cloud upper stable "+i);}Evidence.Add("TWO CLOUD continuous upper boarding PASS "+p.transform.position);
   phase="upper gap align";float gapX=SessionState.GetFloat("Windward.TwoCloudGapX",126.65f);deadline=Time.realtimeSinceStartupAsDouble+3;while(Mathf.Abs(p.transform.position.x-gapX)>.12f||Mathf.Abs(p.Context.Motor.Velocity.x)>.5f){float dx=gapX-p.transform.position.x-p.Context.Motor.Velocity.x*.15f;if(dx>.12f)Keys(Key.D);else if(dx<-.12f)Keys(Key.A);else Keys();await Tick();if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("Two cloud gap align "+p.transform.position);}Keys();for(int i=0;i<8;i++)await Tick();Evidence.Add("TWO CLOUD gap aligned target="+gapX+" p="+p.transform.position);
   phase="upper gap jump";Keys(Key.Space);for(int i=0;i<20;i++)await Tick();Keys(Key.A);for(int i=0;i<2;i++)await Tick();Evidence.Add("TWO CLOUD upper left wave p="+p.transform.position+" v="+p.Context.Motor.Velocity);Keys(Key.A,Key.J);await Until(()=>session.InAction,"upper wave accepted",3);Keys(Key.A);await Until(()=>session.ActionElapsed>=session.Tuning.GenerateTime,"upper left wave generated",3);Check(!p.Context.Facing.FacesRight,"Two cloud upper wave locks left");Keys(Key.D);await Until(()=>!session.InAction&&p.Context.Sensors.RightWall!=null&&p.transform.position.y>29,"upper gap right wall",4);for(int i=0;i<3;i++)await Tick();
   phase="upper gap wall jump";Keys(Key.D,Key.Space);for(int i=0;i<24;i++)await Tick();Keys(Key.D);await Until(()=>p.transform.position.x>134&&p.transform.position.y>30,"original upper right terrain",4);Keys();await Until(()=>p.Context.JumpWindow.HasGroundSupport,"upper right stable landing");for(int i=0;i<8;i++){await Tick();Check(p.Context.JumpWindow.HasGroundSupport,"Two cloud upper terrain stable "+i);}
   phase="original exit";Keys(Key.D);await Until(()=>p.transform.position.x>141.5f,"Two cloud original x140 exit");Keys();await Until(()=>p.Context.JumpWindow.HasGroundSupport,"Follow Cloud original adjacent landing");for(int i=0;i<8;i++){await Tick();Check(p.Context.JumpWindow.HasGroundSupport&&p.transform.position.x>140,"Two cloud adjacent stable "+i);}Evidence.Add("TWO CLOUD full physical exit and adjacent landing PASS "+p.transform.position+"; not S4");
  }finally{Keys();File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("two-cloud-route")+".tsv",rows);await Leave(p,session.SelfField);}
 }

 static async UniTask FollowOtherCloudRoute(int targetRate=120){
  Application.targetFrameRate=targetRate;QualitySettings.vSyncCount=0;
  var p=await Enter(OtherCloudScene("811923621"),OtherCloudConfig("811923621"),true,new Vector2(226,47));
  var c=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardCarrierMotion>()).Single(x=>x!=null);var session=p.GetComponent<WindwardFlagActor>().Session;
  string phase="approach";var rows=new List<string>{"time\tx\ty\tvx\tvy\tcx\tcy\trider\trightWall\tstate"};
  async UniTask Tick(){await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);if(Application.targetFrameRate!=targetRate)throw new InvalidOperationException("Requested rate changed during cloud route");rows.Add(FormattableString.Invariant($"{Time.fixedTime:F6}\t{p.transform.position.x:F6}\t{p.transform.position.y:F6}\t{p.Context.Motor.Velocity.x:F6}\t{p.Context.Motor.Velocity.y:F6}\t{c.transform.position.x:F6}\t{c.transform.position.y:F6}\t{p.Context.Support.Source==c.Support}\t{p.Context.Sensors.RightWall!=null}\t{phase}:{p.CurrentStateId}"));}
  async UniTask Until(Func<bool> done,string label,float seconds=6){double end=Time.realtimeSinceStartupAsDouble+seconds;while(!done()){await Tick();if(Time.realtimeSinceStartupAsDouble>end)throw new TimeoutException(label+" p="+p.transform.position);}}
  void Track(){float dx=c.transform.position.x-p.transform.position.x-p.Context.Motor.Velocity.x*.15f;if(dx>.12f)Keys(Key.D);else if(dx<-.12f)Keys(Key.A);else Keys();}
  async UniTask Stable(string label){Keys();await Until(()=>p.Context.JumpWindow.HasGroundSupport,label);for(int i=0;i<8;i++){await Tick();Check(p.Context.JumpWindow.HasGroundSupport,label+" stable "+i);}Evidence.Add(label+" "+p.transform.position);}
  try{
   var neighbor=JsonUtility.FromJson<DandelionRoomData>(File.ReadAllText("Migration/Mountain/s3-follow-other-cloud-neighbor.json"));int ni=0;foreach(var b in neighbor.boxes)Obstacle(p,"Near top original neighbor "+ni++,new Vector2(b.x,b.y),new Vector2(b.w,b.h));
   Evidence.Add("CLOSEOUT RATE target="+targetRate+" applied before Enter; asserted every sampled physical step; actual FPS reported separately");
   Evidence.Add("FOLLOW OTHER CLOUD original checkpoint 226,47; frozen scheme, original geometry and supports; no post-entry placement");
   Keys(Key.D);await Until(()=>p.transform.position.x>227,"original support edge");Keys(Key.D,Key.Space);for(int i=0;i<16;i++)await Tick();double deadline=Time.realtimeSinceStartupAsDouble+6;while(p.Context.Support.Source!=c.Support){Track();await Tick();if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("Follow other cloud boarding "+p.transform.position);}
   for(int i=0;i<8;i++){Track();await Tick();Check(p.Context.Support.Source==c.Support,"Follow other first rider "+i);}
   phase="wave";for(int i=0;i<50;i++){Track();await Tick();}var queued=QueueRegressionFlagJump(session,"Follow other cloud actual flag jump");Keys(Key.D,Key.J);await Until(()=>session.FlagJumpCount>0,"Follow other flag jump");await queued;
   phase="cloud drive";deadline=Time.realtimeSinceStartupAsDouble+10;bool driven=false;while(!(driven&&c.transform.position.x>237.5f&&p.Context.Support.Source==c.Support)){driven|=session.SelfField!=null&&c.Support.Velocity.x>.1f;Track();await Tick();if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("Follow other driven rider p="+p.transform.position+" cloud="+c.transform.position);}
   Evidence.Add("FOLLOW OTHER CLOUD driven rider "+p.transform.position+" cloud="+c.transform.position);
   phase="first pillar";Keys(Key.D,Key.Space);for(int i=0;i<24;i++)await Tick();Keys(Key.D);await Until(()=>p.Context.Sensors.RightWall!=null,"first original pillar contact");for(int i=0;i<3;i++)await Tick();Keys(Key.D,Key.Space);await Until(()=>p.transform.position.x>240.7f&&p.transform.position.y>52.6f,"first original pillar top");await Stable("Follow other first pillar");
   phase="second pillar";Keys(Key.D);await Until(()=>p.transform.position.x>241.5f,"first pillar edge");Keys(Key.D,Key.Space);for(int i=0;i<24;i++)await Tick();Keys(Key.D);await Until(()=>p.Context.Sensors.RightWall!=null,"second original pillar contact");for(int i=0;i<3;i++)await Tick();Keys(Key.D,Key.Space);await Until(()=>p.transform.position.x>249.7f&&p.transform.position.y>53.6f,"second original pillar top");await Stable("Follow other second pillar");
   phase="right bank";Keys(Key.D,Key.Space);for(int i=0;i<24;i++)await Tick();Keys(Key.D);await Until(()=>p.transform.position.x>257.5f,"original right bank");await Stable("Follow other original right bank");
   phase="original exit";Keys(Key.D);await Until(()=>p.transform.position.x>261.5f,"original x260 exit");await Stable("Follow other Near top adjacent");Check(p.transform.position.x>260,"Follow other crossed original exit");Evidence.Add("FOLLOW OTHER CLOUD full physical exit and adjacent landing PASS "+p.transform.position+"; not S4");
  }finally{Keys();File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("follow-other-cloud-route")+".tsv",rows);await Leave(p,session.SelfField);}
 }
 }
}
