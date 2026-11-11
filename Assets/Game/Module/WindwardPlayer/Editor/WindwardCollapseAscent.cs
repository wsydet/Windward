using System;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Game.Entity;
using Game.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        private const string ASCENT_ROOM="Assets/Game/Development/Windward/WindwardCrossroadCompleteGeometry.unity";
        private const string ASCENT_CONFIG="Assets/Game/Development/Windward/WindwardCrossroadCompleteGeometryConfig.asset";
        [Serializable] private sealed class GeneratedPlatformData { public RouteBox[] platforms; }
        public static string PrepareCrossroadGeneratedPlatforms()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardCollapseAscent.PrepareCrossroadGeneratedPlatforms");

            if(EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved Edit scene required");
            if(!File.Exists(ASCENT_ROOM))
            {
                string previous=EditorSceneManager.GetActiveScene().path;
                if(!AssetDatabase.CopyAsset(COLLAPSE_EXIT_ROOM,ASCENT_ROOM))throw new IOException("Scene copy failed");
                try
                {
                    var scene=EditorSceneManager.OpenScene(ASCENT_ROOM);
                    var data=JsonUtility.FromJson<GeneratedPlatformData>(File.ReadAllText("Migration/Mountain/s3-crossroad-generated-platforms.json"));
                    var white=AssetDatabase.LoadAssetAtPath<Sprite>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/GameResource/Player/Windward/S2/WindWhite.png"));
                    foreach(var b in data.platforms)
                    {
                        var g=new GameObject("SourceRuleTilePlatform");g.transform.position=new Vector3(b.x,b.y);
                        var c=g.AddComponent<BoxCollider2D>();c.offset=new Vector2(0,.35f);c.size=new Vector2(1,.3f);c.usedByEffector=true;
                        var e=g.AddComponent<PlatformEffector2D>();e.useColliderMask=true;e.colliderMask=~0;e.useOneWay=true;e.useOneWayGrouping=false;e.surfaceArc=179.5f;e.useSideFriction=false;e.useSideBounce=false;e.sideArc=1;
                        var visual=new GameObject("DiagnosticColliderVisual");visual.transform.SetParent(g.transform,false);visual.transform.localPosition=new Vector3(0,.35f);
                        var v=visual.AddComponent<SpriteRenderer>();v.sprite=white;v.drawMode=SpriteDrawMode.Sliced;v.size=c.size;v.color=new Color(.4f,.65f,.7f);
                    }
                    if(!EditorSceneManager.SaveScene(scene))throw new IOException("Scene save failed");
                }
                finally{EditorSceneManager.OpenScene(previous);}
            }
            if(!File.Exists(ASCENT_CONFIG))
            {
                if(!AssetDatabase.CopyAsset(COLLAPSE_EXIT_CONFIG,ASCENT_CONFIG))throw new IOException("Config copy failed");
                var config=AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(ASCENT_CONFIG));config.Configure(config.Graph,new Vector2(226,120.75f));
                using(var so=new SerializedObject(config)){so.FindProperty("_scene").stringValue="WindwardCrossroadCompleteGeometry";so.ApplyModifiedPropertiesWithoutUndo();}AssetDatabase.SaveAssetIfDirty(config);
            }
            return "18 original generated one-way colliders, original checkpoint origin226,120.75; independent scene/config";
        }
        private static async UniTask CollapseAscent(bool checkpoint=false,bool roundTrip=false)
        {
            var p=await Enter(ASCENT_ROOM,ASCENT_CONFIG,true,checkpoint?new Vector2(226,120.75f):new Vector2(240,148));
            var motor=p.GetComponent<EntityMotor2D>();var session=p.GetComponent<WindwardFlagActor>().Session;
            var platforms=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<CollapsingPlatform2D>()).Where(c=>c!=null).OrderBy(c=>c.transform.position.y).ToArray();
            var rows=new System.Collections.Generic.List<string>{PROBE_HEADER};var target=p.GetComponent<PlayerLaunchTarget2D>();
            double start=p.Context.MotionTrace.Time,rt=Time.realtimeSinceStartupAsDouble;int frame=Time.frameCount;
            async UniTask Until(Func<bool> condition,string label,float seconds=6)
            {
                double deadline=Time.realtimeSinceStartupAsDouble+seconds;
                while(!condition())
                {
                    if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException(label+" pos="+p.transform.position+" state="+p.CurrentStateId);
                    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);rows.Add(ProbeRow(p,target,start));
                }
                Evidence.Add("OBS ascent "+label+" pos="+p.transform.position);
            }
            try
            {
                if(checkpoint)
                {
                    Check(Mathf.Abs(p.transform.position.y-120.64f)<.1f && p.Context.Sensors.OneWayGround!=null,"original checkpoint settles on generated one-way support");
                    Keys(Key.D,Key.Space);await Until(()=>p.CurrentStateId=="wall-slide","checkpoint jump contacts right original wall");
                    Keys(Key.D);await UniTask.Delay(60);Keys(Key.D,Key.Space);await Until(()=>motor.Velocity.y>5,"checkpoint first wall jump");
                    await Until(()=>motor.Velocity.y<2,"checkpoint wall jump apex");Keys(Key.A,Key.J);
                    await Until(()=>session.InAction && session.ActionElapsed>=.06f,"checkpoint air wave direction locked left");Keys(Key.D);
                    await Until(()=>p.CurrentStateId=="wall-slide","wave finishes against original wall");
                    Keys(Key.D);await UniTask.Delay(60);Keys(Key.D,Key.Space);
                    await Until(()=>motor.Velocity.y>5,"second real wall jump uses diagonal branch");
                    await Until(()=>p.transform.position.y>130.8f,"reach first upper original ledge");Keys();
                    await Until(()=>p.Context.JumpWindow.HasGroundSupport,"checkpoint diagonal jump lands on left original ledge");
                    Check(p.transform.position.x>214 && p.transform.position.x<220 && p.transform.position.y>127,"left original ledge support verified");
                    Keys(Key.D);await Until(()=>p.transform.position.x>220.6f,"clear left ledge overhang");
                    Keys(Key.D,Key.Space);await Until(()=>p.transform.position.x>221.2f,"jump clear of overhang before reversing");Keys(Key.A,Key.Space);await Until(()=>p.CurrentStateId=="wall-slide" && p.transform.position.x>220,"contact left tall ledge");
                    Keys(Key.A);await UniTask.Delay(60);Keys(Key.A,Key.Space);
                    await Until(()=>motor.Velocity.y>5,"left ledge vertical wall jump");
                    await Until(()=>p.transform.position.y>134.8f,"above left ledge top");
                    await Until(()=>p.transform.position.x<219,"over left ledge");Keys();
                    await Until(()=>p.Context.JumpWindow.HasGroundSupport,"left ledge landing");
                    Keys(Key.A,Key.Space);await Until(()=>p.transform.position.x<215.7f,"jump toward narrow step");Keys();
                    await Until(()=>p.Context.JumpWindow.HasGroundSupport && p.transform.position.y>137,"narrow step landing");
                    Keys(Key.D);await Until(()=>p.transform.position.x>216.35f,"narrow step right edge");
                    Keys(Key.D,Key.Space);await Until(()=>p.transform.position.x>219.7f,"clear upper hanging ledge side");
                    Keys(Key.A,Key.J);await Until(()=>session.InAction && session.ActionElapsed>=.06f,"hanging ledge approach wave left");Keys(Key.A);
                    await Until(()=>p.CurrentStateId=="wall-slide" && p.transform.position.x>219 && p.transform.position.y>140,"upper hanging ledge wall contact");
                    Keys(Key.A,Key.Space);await Until(()=>motor.Velocity.y>5,"upper hanging ledge wall jump");
                    await Until(()=>p.transform.position.y>145.7f,"above hanging ledge");
                    await Until(()=>p.transform.position.x<218.5f,"over hanging ledge");Keys();
                    await Until(()=>p.Context.JumpWindow.HasGroundSupport && p.transform.position.y>145,"hanging ledge landing");
                    var flower=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardDandelion>()).Single(d=>d!=null && Mathf.Abs(d.transform.position.x-225)<.01f);
                    int accepted=0;flower.Launched+=_=>accepted++;
                    Keys(Key.D);await Until(()=>p.transform.position.x>218.6f,"hanging ledge edge before flower jump");
                    Keys(Key.D,Key.Space);await Until(()=>p.transform.position.x>224.3f,"approach original central flower");Keys();
                    await Until(()=>accepted==1,"original flower launches checkpoint route");
                    Keys(Key.D);await Until(()=>p.transform.position.x>231,"cross flower corridor toward first collapse");Keys();
                }
                else
                {
                Keys(Key.A);await Until(()=>p.transform.position.x<238.2f,"lower ledge edge");Keys(Key.A,Key.Space);
                await Until(()=>p.transform.position.x<232.3f,"approach lower collapse");Keys();
                }
                await Until(()=>platforms[0].Phase==CollapsingPlatformPhase.Counting && p.Context.JumpWindow.HasGroundSupport,"stand lower collapse");
                Keys(Key.D,Key.Space);await Until(()=>p.transform.position.x>236.3f,"jump onto restored one-way ledge");Keys();
                await Until(()=>p.Context.JumpWindow.HasGroundSupport && p.transform.position.y>147,"first one-way landing");
                if(checkpoint && !roundTrip)
                {
                    Keys(Key.D);await Until(()=>p.transform.position.x>245,"checkpoint route crosses lower original exit");Keys();
                    await Until(()=>p.Context.JumpWindow.HasGroundSupport && Mathf.Abs(motor.Velocity.x)<.05f,"checkpoint route stops on adjacent terrain");
                    Check(p.transform.position.x>243 && Mathf.Abs(p.transform.position.y-147.64f)<.1f,"original checkpoint-origin to lower exit continuous route");
                    Evidence.Add(FormattableString.Invariant($"OBS checkpoint-origin route targetFPS={Application.targetFrameRate} actualFPS={(Time.frameCount-frame)/(Time.realtimeSinceStartupAsDouble-rt):F3} fixedDt={Time.fixedDeltaTime:F7}; initial spawn original226,120.75; no midroute placement; no S4 death/restore signoff"));
                    return;
                }
                Keys(Key.D);await Until(()=>p.transform.position.x>247.1f,"cross lower opening toward adjacent step");
                Keys(Key.D,Key.Space);await Until(()=>p.transform.position.x>249.7f,"jump onto adjacent lower step");Keys();
                await Until(()=>p.Context.JumpWindow.HasGroundSupport && p.transform.position.y>148,"adjacent lower step landing");
                Keys(Key.D);await Until(()=>p.transform.position.x>251.6f,"clear adjacent upper overhang");
                Keys(Key.D,Key.Space);await Until(()=>p.transform.position.x>252.1f,"rise outside adjacent wall");Keys(Key.A,Key.Space);
                await Until(()=>p.CurrentStateId=="wall-slide" && p.transform.position.x>251,"adjacent upper wall contact");
                Keys(Key.A);await UniTask.Delay(60);Keys(Key.A,Key.Space);await Until(()=>motor.Velocity.y>5,"adjacent upper wall jump");
                await Until(()=>p.transform.position.x<250.4f,"over adjacent upper ledge");Keys();
                await Until(()=>p.Context.JumpWindow.HasGroundSupport && p.transform.position.y>155,"adjacent upper ledge landing");
                Keys(Key.A,Key.Space);await Until(()=>p.transform.position.x<246.8f,"jump onto adjacent high step");Keys();
                await Until(()=>p.Context.JumpWindow.HasGroundSupport && p.transform.position.y>158,"adjacent high step landing");
                Keys(Key.A,Key.Space);await Until(()=>p.transform.position.x<240.7f,"return through Crossroad upper side opening");Keys();
                await Until(()=>p.Context.JumpWindow.HasGroundSupport && p.transform.position.y>160,"upper opening landing");
                Keys(Key.A,Key.Space);await Until(()=>p.transform.position.x<239.2f,"hop onto upper shaft lip");Keys();
                await Until(()=>p.Context.JumpWindow.HasGroundSupport && p.transform.position.y>161,"upper ledge landing");
                Keys(Key.A);await Until(()=>p.transform.position.x<237.7f,"enter upper shaft");Keys();
                await Until(()=>platforms[1].Phase==CollapsingPlatformPhase.Counting && p.Context.JumpWindow.HasGroundSupport,"reverse ascent reaches second collapse");
                if(roundTrip)
                {
                    await Until(()=>platforms[1].Phase==CollapsingPlatformPhase.Hidden,"roundtrip upper platform collapses");
                    Keys(Key.A);await Until(()=>p.transform.position.x<232.3f,"roundtrip descend toward recovered lower platform");Keys();
                    await Until(()=>platforms[0].Phase==CollapsingPlatformPhase.Counting && p.Context.JumpWindow.HasGroundSupport,"roundtrip lower platform accepts second standing");
                    Keys(Key.D,Key.Space);await Until(()=>p.transform.position.x>236.3f,"roundtrip jump back onto one-way ledge");Keys();
                    await Until(()=>p.Context.JumpWindow.HasGroundSupport && p.transform.position.y>147,"roundtrip supported on restored one-way geometry");
                    Keys(Key.D);await Until(()=>p.transform.position.x>245,"roundtrip crosses original exit");Keys();
                    await Until(()=>p.Context.JumpWindow.HasGroundSupport && Mathf.Abs(motor.Velocity.x)<.05f,"roundtrip stops on adjacent original terrain");
                    Check(Mathf.Abs(p.transform.position.y-147.64f)<.1f,"roundtrip final original exit landing height");
                    await Until(()=>platforms.All(c=>c.Phase==CollapsingPlatformPhase.Ready && c.GetComponent<BoxCollider2D>().enabled),"roundtrip both platforms recover",4);
                    Check(platforms[0].GetComponentsInChildren<WindwardCollapsePresentation>().Sum(v=>v.AudibleEventCount)==2,"roundtrip lower platform exactly two audible collapse events");
                    Check(platforms[1].GetComponentsInChildren<WindwardCollapsePresentation>().Sum(v=>v.AudibleEventCount)==1,"roundtrip upper platform exactly one audible collapse event");
                    Evidence.Add("OBS original checkpoint -> lower collapse -> adjacent original ledges -> upper collapse -> lower collapse -> original lower exit; no midroute placement, no S4 revival or P01/P04 carrier signoff");
                }
                Evidence.Add(FormattableString.Invariant($"OBS ascent targetFPS={Application.targetFrameRate} actualFPS={(Time.frameCount-frame)/(Time.realtimeSinceStartupAsDouble-rt):F3} fixedDt={Time.fixedDeltaTime:F7}; keyboard only no midroute placement"));
            }
            finally
            {
                Keys();File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName(roundTrip?"collapse-checkpoint-roundtrip":checkpoint?"collapse-checkpoint":"collapse-ascent")+".tsv",rows);await Leave(p,session.SelfField);
            }
        }
    }
}
