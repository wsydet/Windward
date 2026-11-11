using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Game.Entity;
using Game.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        private static async UniTask VerifyCarrierAcceptance(string filter)
        {
            _feelComparisonScheme=UnityEditor.AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WAVE_TRAJECTORY_SCHEME));
            Application.targetFrameRate=120;QualitySettings.vSyncCount=0;
            Evidence.Add("BEHAVIOR ACCEPTANCE Ember0.21.1 / platformer-2d0.11.0; sole PlayerModule; synthetic keyboard; no manual physics; no S3 signoff");
            int passed=0,failed=0;
            async UniTask Case(string name,Func<UniTask> run)
            {
                if(!filter.Split(',').Any(f=>name.StartsWith(f,StringComparison.Ordinal)))return;
                Evidence.Add("CASE BEGIN "+name);
                try{await run();passed++;Evidence.Add("CASE PASS "+name);}
                catch(Exception e){failed++;Evidence.Add("CASE FAIL "+name+"\n"+e);}
                finally{Keys();if(GameLauncher.IsValid&&!GameLauncher.Instance.Fsm.Is<MainState>())await GameLauncher.Instance.Fsm.RequestTransitionTo<MainState>().Completion;File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("progress")+".txt",Evidence);}
            }
            foreach(int side in new[]{-1,1})
            {
                await Case("accept-p01-floor-"+side,()=>AcceptCarrierCollision(new Vector2(side*4,-4),Vector2.down,"floor-"+side));
                await Case("accept-p01-wall-"+side,()=>AcceptCarrierCollision(new Vector2(side*4,-4),new Vector2(side,0),"wall-"+side));
                await Case("accept-p01-roof-"+side,()=>AcceptCarrierCollision(new Vector2(side*4,4),Vector2.up,"roof-"+side));
                await Case("accept-p01-horizontal-"+side,()=>AcceptCarrierCollision(new Vector2(side*4,0),new Vector2(side,0),"horizontal-"+side));
            }
            await Case("accept-p01-down",()=>AcceptCarrierCollision(new Vector2(0,-4),Vector2.down,"down"));
            await Case("accept-p01-up",()=>AcceptCarrierCollision(new Vector2(0,4),Vector2.up,"up"));
            foreach(int side in new[]{-1,1})foreach(var end in new[]{LaunchEnd2D.StopVertical,LaunchEnd2D.ContinueVelocity})foreach(bool roof in new[]{false,true})
                await Case($"accept-p04-{side}-{end}-{roof}",()=>AcceptCarrierExpiry(side,end,roof));
            foreach(int side in new[]{-1,1})
            {
                await Case("accept-extra-oneway-carrier-"+side,()=>AcceptCarrierOneWay(side));
                await Case("accept-extra-oneway-rider-"+side,()=>AcceptCarrierExpiry(side,LaunchEnd2D.ContinueVelocity,false,true));
            }
            foreach(var end in new[]{LaunchEnd2D.StopVertical,LaunchEnd2D.ContinueVelocity})
                await Case("accept-extra-life-"+end,()=>AcceptCarrierLife(end));
            foreach(int side in new[]{-1,1})foreach(var end in new[]{LaunchEnd2D.StopVertical,LaunchEnd2D.ContinueVelocity})
                await Case($"accept-edge-expiry-roof-{side}-{end}",()=>AcceptCarrierExpiry(side,end,false,false,true));
            Evidence.Add($"RESULT behavior passed={passed} failed={failed}; framework repair not product-route signoff");
            Check(passed>0&&failed==0,"selected P01/P04 behavior acceptance complete");
        }

        private static async UniTask AcceptCarrierCollision(Vector2 desired,Vector2 normal,string label)
        {
            var p=await Enter(S3_PROBE_SCENE,S3_PROBE_CONFIG);
            var rows=new List<string>{"step\tfixedTime\tdt\thostX\thostY\ttargetX\ttargetY\tallowedX\tallowedY\tx\ty"};
            double rt=Time.realtimeSinceStartupAsDouble;int frames=Time.frameCount;
            try
            {
                var origin=new Vector2(25,25);var d=ProbeCarrier(p,origin,Vector2.one,false);
                d.Support.ConfigureMotion(true,1<<d.gameObject.layer,.025f);
                var barrier=Obstacle(p,"AcceptanceSolidBarrier",origin+normal*2,normal.x==0?new Vector2(12,.5f):new Vector2(.5f,12));
                Check(d.Support.ConstrainsMotion&&!barrier.isTrigger&&!Physics2D.GetIgnoreLayerCollision(d.gameObject.layer,barrier.gameObject.layer),"P01 actual solid layers and optional sweep enabled "+label);
                d.Desired=desired;d.Drive=true;int last=0;
                while(d.Steps<41)
                {
                    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);if(last==d.Steps)continue;last=d.Steps;
                    var a=d.Support.Velocity;var target=d.Support.TargetVelocity;var pos=d.Support.Body.position;
                    rows.Add(FormattableString.Invariant($"{d.Steps}\t{Time.fixedTime:F5}\t{Time.fixedDeltaTime:F8}\t{desired.x:F5}\t{desired.y:F5}\t{target.x:F5}\t{target.y:F5}\t{a.x:F5}\t{a.y:F5}\t{pos.x:F5}\t{pos.y:F5}"));
                    if(Time.realtimeSinceStartupAsDouble-rt>10)throw new TimeoutException("P01 clock "+label);
                }
                var delta=d.Support.Body.position-origin;float travel=Vector2.Dot(delta,normal);float tangent=normal.x==0?delta.x:delta.y;float expectedTangent=normal.x==0?desired.x:desired.y;
                Check(travel>1.1f&&travel<1.26f,"P01 blocks normal penetration "+label);
                Check(Mathf.Abs(Vector2.Dot(d.Support.Velocity,normal))<.01f,"P01 normal final velocity zero "+label);
                if(expectedTangent!=0){Check(Mathf.Abs(tangent)>2.9f&&Mathf.Sign(tangent)==Mathf.Sign(expectedTangent),"P01 tangential travel retained "+label);Check(Mathf.Abs((normal.x==0?d.Support.Velocity.x:d.Support.Velocity.y)-expectedTangent)<.01f,"P01 tangential final velocity retained "+label);}
                Evidence.Add(FormattableString.Invariant($"P01 {label} desired={desired} delta={delta} allowed={d.Support.Velocity} steps={d.Steps} actualFPS={(Time.frameCount-frames)/(Time.realtimeSinceStartupAsDouble-rt):F3} targetFPS=120 fixedDt={Time.fixedDeltaTime}"));
                d.Drive=false;
            }
            finally{File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("accept-p01-"+label)+".tsv",rows);await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
        }

        private static void AcceptanceOneWayCell(PlayerController p,Vector2 position)
        {
            var g=new GameObject("OriginalOneWayCell");UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(g,p.gameObject.scene);g.layer=p.Context.Sensors.Ground.gameObject.layer;g.transform.position=position;
            var c=g.AddComponent<BoxCollider2D>();c.size=new Vector2(1,.3f);c.offset=new Vector2(0,.35f);c.usedByEffector=true;
            var e=g.AddComponent<PlatformEffector2D>();e.useColliderMask=true;e.colliderMask=~0;e.useOneWay=true;e.useOneWayGrouping=false;e.surfaceArc=179.5f;e.sideArc=1;e.useSideBounce=false;e.useSideFriction=false;
        }
        private static async UniTask AcceptCarrierOneWay(int side)
        {
            var p=await Enter(S3_PROBE_SCENE,S3_PROBE_CONFIG);string label="accept-extra-oneway-carrier-"+side;
            var rows=new List<string>{"phase\tstep\tx\ty\tallowedX\tallowedY"};
            try
            {
                var d=ProbeCarrier(p,new Vector2(25,25),Vector2.one,false);d.Support.ConfigureMotion(true,1<<d.gameObject.layer,.025f);
                for(int i=-4;i<=4;i++)AcceptanceOneWayCell(p,new Vector2(25+i,27));Physics2D.SyncTransforms();
                async UniTask Phase(Vector2 desired,int steps,string phase)
                {
                    int begin=d.Steps,last=begin;double deadline=Time.realtimeSinceStartupAsDouble+6;d.Desired=desired;d.Drive=true;
                    while(d.Steps-begin<steps){await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);if(last==d.Steps)continue;last=d.Steps;var v=d.Support.Velocity;rows.Add(FormattableString.Invariant($"{phase}\t{d.Steps}\t{d.Support.Body.position.x:F5}\t{d.Support.Body.position.y:F5}\t{v.x:F5}\t{v.y:F5}"));if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException(label+phase);}
                }
                await Phase(new Vector2(0,4),41,"up-through");Check(d.Support.Body.position.y>28.1f&&d.Support.Velocity.y==4,"source one-way permits upward carrier");
                await Phase(new Vector2(0,-4),41,"land");Check(Mathf.Abs(d.Support.Body.position.y-28.025f)<.04f&&Mathf.Abs(d.Support.Velocity.y)<.01f,"source one-way blocks downward carrier at original top");
                float x=d.Support.Body.position.x;await Phase(new Vector2(side*4,-4),41,"tangent-seams");
                Check((d.Support.Body.position.x-x)*side>2.9f&&Mathf.Abs(d.Support.Body.position.y-28.025f)<.04f&&Mathf.Abs(d.Support.Velocity.x-side*4)<.01f,"source separate one-way cell seams preserve horizontal travel");d.Drive=false;
            }
            finally{File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName(label)+".tsv",rows);await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
        }
        private static async UniTask AcceptCarrierLife(LaunchEnd2D end)
        {
            var p=await Enter(S3_PROBE_SCENE,S3_PROBE_CONFIG);string label="accept-extra-life-"+end;
            var rows=new List<string>{"stage\tstep\tlaunching\tallowedX\tallowedY\trevision"};
            try
            {
                var d=ProbeCarrier(p,new Vector2(25,25),Vector2.one,false);d.Support.ConfigureMotion(true,1<<d.gameObject.layer,.025f);
                var a=d.gameObject.AddComponent<AudioSource>();var go=new GameObject("NewCarrierOwner");UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go,p.gameObject.scene);var b=go.AddComponent<AudioSource>();
                var request=new LaunchRequest2D(label,new Vector2(0,20),LaunchMode2D.ConstantRise,13f/60,end,horizontal:LaunchHorizontal2D.PreserveControl);
                async UniTask Steps(int n,string stage){int start=d.Steps;double deadline=Time.realtimeSinceStartupAsDouble+5;while(d.Steps-start<n){await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);rows.Add($"{stage}\t{d.Steps}\t{d.Launch.IsLaunching}\t{d.Support.Velocity.x}\t{d.Support.Velocity.y}\t{d.Support.Revision}");if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException(label+stage);}}
                d.Desired=new Vector2(2,0);d.DuringLaunch=d.Drive=true;
                Check(d.Launch.TryLaunch(a,request)==LaunchResult2D.Accepted,"life initial accepted");await Steps(2,"old");
                Check(d.Launch.TryLaunch(b,request)==LaunchResult2D.Accepted,"life same-step replacement accepted");a.enabled=false;await Steps(2,"old-disabled");Check(d.Launch.IsLaunching&&d.Support.Velocity.y==20,"old owner cannot clear new request");
                b.enabled=false;await Steps(1,"new-disabled");Check(!d.Launch.IsLaunching&&d.Support.Velocity.y==(end==LaunchEnd2D.StopVertical?0:20),"invalid current owner obeys requested end policy");
                b.enabled=true;Check(d.Launch.TryLaunch(b,request)==LaunchResult2D.Accepted,"life restart for pause");d.Support.Body.simulated=false;await Steps(15,"paused-simulated-false");Check(d.Launch.IsLaunching,"paused body does not advance duration");d.Support.Body.simulated=true;await Steps(2,"resume");Check(d.Launch.IsLaunching&&d.Support.Velocity.y==20,"resume preserves unexpired launch");
                uint rev=d.Support.Revision;d.Support.Teleport(d.Support.Body.position+Vector2.right);Check(!d.Launch.IsLaunching&&d.Support.Velocity==Vector2.zero&&d.Support.Revision!=rev,"Teleport cancels launch clears velocity and changes revision");
                Check(d.Launch.TryLaunch(b,request)==LaunchResult2D.Accepted,"life restart before support disable");d.Support.enabled=false;Check(!d.Launch.IsLaunching&&d.Support.Body.linearVelocity==Vector2.zero,"support disable clears ownership and motion");d.Support.enabled=true;await Steps(1,"reenabled");Check(!d.Launch.IsLaunching&&d.Support.Velocity==Vector2.zero,"reenable cannot resurrect old request");d.Drive=false;
            }
            finally{File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName(label)+".tsv",rows);await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
        }
        private static async UniTask AcceptCarrierExpiry(int side,LaunchEnd2D end,bool ceiling,bool oneWay=false,bool expiryRoof=false)
        {
            var p=await Enter(S3_PROBE_SCENE,S3_PROBE_CONFIG);string label=expiryRoof?$"accept-edge-expiry-roof-{side}-{end}":oneWay?"accept-extra-oneway-rider-"+side:$"accept-p04-{side}-{end}-{ceiling}";
            var rows=new List<string>{"step\tfixedTime\tdt\thostX\thostY\ttargetX\ttargetY\tallowedX\tallowedY\tplatformX\tplatformY\tplayerX\tplayerY\tsupportX\tsupportY\tcommandX\tcommandY\tonCarrier\tlaunching"};
            try
            {
                var d=ProbeCarrier(p,new Vector2(p.transform.position.x,p.Context.Sensors.Shape.bounds.min.y+.5f),new Vector2(12,.5f),false);
                d.Support.ConfigureMotion(true,1<<d.gameObject.layer,.025f);
                Keys(Key.Space);await Wait(()=>p.Context.Motor.Velocity.y>3,"P04 real keyboard boarding jump");Keys();
                await Wait(()=>p.Context.Support.Source==d.Support&&Mathf.Abs(p.Context.Motor.Velocity.y)<.1f,"P04 settled on carrier via sole PlayerModule");
                BoxCollider2D roof=null;if(ceiling)roof=Obstacle(p,"AcceptanceRiderRoof",new Vector2(p.transform.position.x,p.Context.Sensors.Shape.bounds.max.y+1.25f),new Vector2(20,.5f));
                if(oneWay)for(int i=-4;i<=4;i++)AcceptanceOneWayCell(p,new Vector2(p.transform.position.x+i,p.Context.Sensors.Shape.bounds.max.y+.8f));
                if(expiryRoof)d.BeforeSubmit=()=>{if(d.Steps==11){roof=Obstacle(p,"SameExpiryStepRoof",new Vector2(p.transform.position.x,p.Context.Sensors.Shape.bounds.max.y+.27f),new Vector2(20,.5f));Physics2D.SyncTransforms();Evidence.Add("P04 roof introduced in host -1000 at step11 "+label);}};
                Physics2D.SyncTransforms();
                Check(d.Launch.TryLaunch(d,new LaunchRequest2D(label,new Vector2(999,20),LaunchMode2D.ConstantRise,13f/60,end,horizontal:LaunchHorizontal2D.PreserveControl))==LaunchResult2D.Accepted,"P04 accepted original timing and Y20");
                d.Desired=new Vector2(side*2,0);d.DuringLaunch=d.Drive=true;
                double rt=Time.realtimeSinceStartupAsDouble;int frames=Time.frameCount,last=0,samples=0;bool step11=false,rose=false;float firstZero=-1;
                while(d.Steps<22)
                {
                    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);if(last==d.Steps)continue;last=d.Steps;samples++;
                    var a=d.Support.Velocity;var t=d.Support.TargetVelocity;var support=p.Context.Support.Velocity;var cmd=p.Context.Motor.CommandVelocity;bool riding=p.Context.Support.Source==d.Support;
                    rows.Add(FormattableString.Invariant($"{d.Steps}\t{Time.fixedTime:F5}\t{Time.fixedDeltaTime:F8}\t{d.Desired.x:F5}\t0\t{t.x:F5}\t{t.y:F5}\t{a.x:F5}\t{a.y:F5}\t{d.Support.Body.position.x:F5}\t{d.Support.Body.position.y:F5}\t{p.Context.Motor.Position.x:F5}\t{p.Context.Motor.Position.y:F5}\t{support.x:F5}\t{support.y:F5}\t{cmd.x:F5}\t{cmd.y:F5}\t{riding}\t{d.Launch.IsLaunching}"));
                    Check(riding,"P04 support source retained step "+d.Steps);
                    Check(Mathf.Abs(a.y-support.y)<.01f&&Mathf.Abs(a.y-cmd.y)<.01f,"P04 same-step allowed/support/command Y step "+d.Steps);
                    Check(Mathf.Abs(a.x-side*2)<.01f&&Mathf.Abs(support.x-side*2)<.01f&&Mathf.Abs(cmd.x-side*2)<.01f,"P04 horizontal composed once step "+d.Steps);
                    rose|=a.y>5;if(a.y<.01f&&firstZero<0)firstZero=d.Steps*Time.fixedDeltaTime;
                    if(roof!=null)Check(p.Context.Sensors.Shape.bounds.max.y<=roof.bounds.min.y+.04f,"P04 rider headroom");
                    if(d.Steps==11){step11=true;float expected=end==LaunchEnd2D.StopVertical||ceiling||expiryRoof?0:20;Check(!d.Launch.IsLaunching&&Mathf.Abs(a.y-expected)<.01f&&Mathf.Abs(support.y-expected)<.01f&&Mathf.Abs(cmd.y-expected)<.01f,"P04 exact step11 expiry expected "+expected);Evidence.Add($"P04 STEP11 {label} allowed={a.y} support={support.y} command={cmd.y}");}
                    if(Time.realtimeSinceStartupAsDouble-rt>8)throw new TimeoutException("P04 clock "+label);
                }
                Check(step11&&samples==22&&rose,"P04 captured all22 steps including expiry step11");
                if(ceiling)Check(firstZero>0&&firstZero<.18f,"P04 headroom stops before expiry and host does not restore Y");
                if(expiryRoof)Check(Mathf.Abs(firstZero-11*Time.fixedDeltaTime)<.001f,"P04 expiry and headroom first stop occur same step11");
                Evidence.Add(FormattableString.Invariant($"P04 {label} samples={samples} actualFPS={(Time.frameCount-frames)/(Time.realtimeSinceStartupAsDouble-rt):F3} targetFPS=120 fixedDt={Time.fixedDeltaTime} uniqueDriver=PlayerModule"));d.Drive=false;
            }
            finally{Keys();File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName(label)+".tsv",rows);await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
        }
    }
}
