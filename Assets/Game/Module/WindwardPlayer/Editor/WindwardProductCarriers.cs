using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Game.Entity;
using Game.Player;
using Game.WindwardWind;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        private const string CARRIER_FOLDER="Assets/Game/Development/Windward/Carriers";
        public static string BuildProductCarriers()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardProductCarriers.BuildProductCarriers");

            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Edit required");
            if(!AssetDatabase.IsValidFolder(CARRIER_FOLDER))AssetDatabase.CreateFolder("Assets/Game/Development/Windward","Carriers");
            foreach(var kind in new[]{WindwardCarrierKind.Mantis,WindwardCarrierKind.Cloud})
            {
                string path=CARRIER_FOLDER+"/Windward"+kind+"Candidate.prefab";if(File.Exists(path))continue;
                var g=new GameObject("Windward"+kind+"Candidate");
                try
                {
                    var body=g.AddComponent<Rigidbody2D>();body.bodyType=RigidbodyType2D.Kinematic;body.gravityScale=0;body.constraints=RigidbodyConstraints2D.FreezeRotation;body.useFullKinematicContacts=true;
                    var solid=g.AddComponent<BoxCollider2D>();solid.size=kind==WindwardCarrierKind.Mantis?new Vector2(2.7f,1.15f):new Vector2(3,1);solid.offset=kind==WindwardCarrierKind.Mantis?new Vector2(0,-.05f):Vector2.zero;
                    var top=g.AddComponent<BoxCollider2D>();top.size=kind==WindwardCarrierKind.Mantis?new Vector2(2.8f,.3f):new Vector2(3,1);top.offset=kind==WindwardCarrierKind.Mantis?new Vector2(0,.4f):Vector2.zero;top.usedByEffector=true;
                    var e=g.AddComponent<PlatformEffector2D>();e.useColliderMask=true;e.colliderMask=1<<LayerMask.NameToLayer("WindwardPlayer");e.useOneWay=true;e.useOneWayGrouping=false;e.surfaceArc=178;e.sideArc=1;e.useSideFriction=false;e.useSideBounce=false;
                    var support=g.AddComponent<EntityTranslationSupport2D>();using(var so=new SerializedObject(support)){so.FindProperty("_departure").enumValueIndex=(int)SupportDepartureVelocity.None;so.ApplyModifiedPropertiesWithoutUndo();}
                    g.AddComponent<TranslationSupportLaunchTarget2D>();g.AddComponent<WindwardCarrierMotion>().Configure(kind,~0);
                    var visual=new GameObject("CandidateVisual");visual.transform.SetParent(g.transform,false);var view=visual.AddComponent<SpriteRenderer>();view.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/GameResource/Player/Windward/S2/WindWhite.png"));visual.transform.localScale=new Vector3(3,1,1);view.color=kind==WindwardCarrierKind.Mantis?Color.green:Color.cyan;
                    PrefabUtility.SaveAsPrefabAsset(g,path);
                }
                finally{UnityEngine.Object.DestroyImmediate(g);}
            }
            return "Independent source-shape Mantis/Cloud prefabs; original art/presentation and return/death business remain separate gates";
        }
        private static WindwardCarrierMotion ProductCarrier(PlayerController p,WindwardCarrierKind kind,Vector2 at)
        {
            var g=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(CARRIER_FOLDER+"/Windward"+kind+"Candidate.prefab")));SceneManager.MoveGameObjectToScene(g,p.gameObject.scene);g.transform.position=at;g.layer=p.Context.Sensors.Ground.gameObject.layer;Physics2D.SyncTransforms();return g.GetComponent<WindwardCarrierMotion>();
        }
        private static WindwardWindField ProductField(PlayerController p,Vector2 at,int direction,bool strong)
        {
            var field=UnityEngine.Object.Instantiate(p.GetComponent<WindwardFlagActor>().Session.Tuning.Field,at,Quaternion.identity);SceneManager.MoveGameObjectToScene(field.gameObject,p.gameObject.scene);field.Initialize(direction,100);field.GetComponent<BoxCollider2D>().size=new Vector2(200,12);if(!strong)field.Weaken();Physics2D.SyncTransforms();return field;
        }
        private static async UniTask VerifyProductCarriers(string filter)
        {
            _feelComparisonScheme=AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WAVE_TRAJECTORY_SCHEME));Application.targetFrameRate=120;QualitySettings.vSyncCount=0;
            Evidence.Add("PRODUCT CARRIER independent candidates; source shapes and configured source parameters; frozen approved feel; P01/P04 framework gaps closed; S3 product acceptance pending");int pass=0,fail=0;
            async UniTask Case(string n,Func<UniTask> run){if(!filter.Split(',').Any(f=>n.StartsWith(f,StringComparison.Ordinal)))return;Evidence.Add("CASE BEGIN "+n);int firstFrame=Time.frameCount;double firstTime=Time.realtimeSinceStartupAsDouble;try{await run();pass++;Evidence.Add("CASE PASS "+n);}catch(Exception e){fail++;Evidence.Add("CASE FAIL "+n+"\n"+e);}finally{Evidence.Add(FormattableString.Invariant($"PERF {n} target={Application.targetFrameRate} actualFPS={(Time.frameCount-firstFrame)/Math.Max(.001,Time.realtimeSinceStartupAsDouble-firstTime):F3} fixedDelta={Time.fixedDeltaTime} input=synthetic-keyboard"));Keys();if(GameLauncher.IsValid&&!GameLauncher.Instance.Fsm.Is<MainState>())await GameLauncher.Instance.Fsm.RequestTransitionTo<MainState>().Completion;File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("progress")+".txt",Evidence);}}
            await Case("product-move-cloud-route",MoveWithCloudRoute);
            await Case("product-from-wall-cloud-route",FromWallCloudRoute);
            await Case("product-two-cloud-route",TwoCloudRoute);
            await Case("product-follow-other-cloud-route",()=>FollowOtherCloudRoute());
            await Case("product-closeout-cloud30",()=>FollowOtherCloudRoute(30));
            await Case("product-flying-exit",()=>FlyingMantisRoute(true));
            await Case("product-flying-route",()=>FlyingMantisRoute());
            await Case("product-falling-exit",()=>FallingMantisApproach(.2f,2.4f,true,157,true,196.6f,true,true));
            await Case("product-falling-highwave",()=>FallingMantisApproach(.2f,2.4f,true,157,true,196.6f,true));
            await Case("product-falling-turn1966",()=>FallingMantisApproach(.2f,2.4f,true,157,true,196.6f));
            await Case("product-falling-turn1973",()=>FallingMantisApproach(.2f,2.4f,true,157,true,197.3f));
            await Case("product-falling-upper24",()=>FallingMantisApproach(.2f,2.4f,true,-24,true));
            await Case("product-falling-upper32",()=>FallingMantisApproach(.2f,2.4f,true,-32,true));
            await Case("product-falling-ledge",()=>FallingMantisApproach(.2f,2.4f,true,157,true));
            await Case("product-falling-flower-158",()=>FallingMantisApproach(.2f,2.4f,true,158));
            await Case("product-falling-flower-157",()=>FallingMantisApproach(.2f,2.4f,true,157));
            await Case("product-falling-flower-156",()=>FallingMantisApproach(.2f,2.4f,true,156));
            await Case("product-falling-onward",()=>FallingMantisApproach(.2f,2.4f,true));
            await Case("product-falling-clear-2.4",()=>FallingMantisApproach(.2f,2.4f));
            await Case("product-falling-clear-3",()=>FallingMantisApproach(.2f,3f));
            await Case("product-falling-scan-0.08",()=>FallingMantisApproach(0.08f));
            await Case("product-falling-scan-0.2",()=>FallingMantisApproach(0.2f));
            await Case("product-falling-scan-0.35",()=>FallingMantisApproach(0.35f));
            await Case("product-falling-approach",()=>FallingMantisApproach());
            await Case("product-above-scan-183",()=>AboveMantisRoute(183,true));
            await Case("product-above-scan-182",()=>AboveMantisRoute(182,true));
            await Case("product-above-scan-181",()=>AboveMantisRoute(181,true));
            await Case("product-above-scan-180",()=>AboveMantisRoute(180,true));
            await Case("product-above-lower-route",()=>AboveMantisRoute(181));
            await Case("product-above-mantis-route",()=>AboveMantisRoute());
            await Case("product-wind-connected-Mantis",()=>CarrierNaturalCycles(WindwardCarrierKind.Mantis,true,true));
            await Case("product-wind-natural-Mantis",()=>CarrierNaturalCycles(WindwardCarrierKind.Mantis,true));
            await Case("product-mantis-wind-matrix",ProductWindMatrix);
            foreach(int side in new[]{-1,1})await Case("product-cloud-wind-"+side,()=>ProductCloudWind(side));
            foreach(var kind in new[]{WindwardCarrierKind.Mantis,WindwardCarrierKind.Cloud})await Case("product-rider-"+kind,()=>ProductRider(kind));
            foreach(int side in new[]{-1,0,1})await Case("product-mushroom-"+side,()=>ProductMechanism(side,false));
            foreach(int side in new[]{-1,0,1})await Case("product-dandelion-"+side,()=>ProductMechanism(side,true));
            foreach(var kind in new[]{WindwardCarrierKind.Mantis,WindwardCarrierKind.Cloud})await Case("product-room-"+kind,()=>ProductOriginalRoom(kind));
            foreach(var kind in new[]{WindwardCarrierKind.Mantis,WindwardCarrierKind.Cloud})await Case("product-wave-"+kind,()=>ProductWaveRoute(kind));
            foreach(int side in new[]{0,-1,1})await Case("product-sync-"+side,()=>ProductRiderMechanism(side));
            await Case("product-descent-trough",ProductDescentIsolation);
            await Case("product-onward-Mantis",()=>ProductWaveRoute(WindwardCarrierKind.Mantis,true));
            await Case("product-cloudscan-board-first",()=>CloudKeyboardWindow(148.6f,5,true));
            foreach(float x in new[]{147f,147.8f,148.6f})foreach(int hold in new[]{4,5,6,8})await Case(FormattableString.Invariant($"product-cloudscan-x{x:F1}-h{hold}"),()=>CloudKeyboardWindow(x,hold));
            foreach(int hold in new[]{4,8,12})await Case("product-cloudflag-h"+hold,()=>CloudKeyboardWindow(148.6f,hold,true,true));
            await Case("product-cloudleft-auto",()=>CloudKeyboardWindow(148.6f,5,true,false,-1));
            await Case("product-cloudleft-flag",()=>CloudKeyboardWindow(148.6f,8,true,true,-1));
            await Case("product-cloudchain-left-landing",()=>CloudKeyboardWindow(148.6f,8,true,true,-1,true));
            await Case("product-cloudchain-right-wall",()=>CloudKeyboardWindow(148.6f,8,true,true,1,false,true));
            await Case("product-cloud-original-combination",()=>CloudKeyboardWindow(148.6f,8,true,true,1,false,true,true));
            await Case("product-cloud-room-exit",()=>CloudKeyboardWindow(148.6f,8,true,true,1,false,true,true,true));
            await Case("product-mantis-right-stairs",()=>ProductWaveRoute(WindwardCarrierKind.Mantis,true,true));
            await Case("product-mantis-checkpoint-exit",()=>ProductWaveRoute(WindwardCarrierKind.Mantis,true,true,true));
            await Case("product-presentation-mantis",()=>ProductWaveRoute(WindwardCarrierKind.Mantis,true,true,true,true));
            await Case("product-presentation-cloud",()=>CloudKeyboardWindow(148.6f,8,true,true,1,false,true,true,true,true));
            foreach(int lifecycle in new[]{7,8,9})await Case("product-travel-session-"+lifecycle,()=>TravelMantisRiderLaunch(false,lifecycle:lifecycle));
            foreach(int lifecycle in new[]{3,4,5,6})await Case("product-travel-owner-"+lifecycle,()=>TravelMantisRiderLaunch(false,lifecycle:lifecycle));
            foreach(int lifecycle in new[]{1,2})await Case("product-travel-active-lifecycle-"+lifecycle,()=>TravelMantisRiderLaunch(false,lifecycle:lifecycle));
            await Case("product-travel-rider-launch",TravelMantisRiderLaunch);
            await Case("product-travel-checkpoint-chain",()=>TravelMantisRiderLaunch(true));
            await Case("product-travel-upper-approach",()=>TravelMantisRiderLaunch(true,true));
            await Case("product-travel-connected-crossroad",()=>TravelMantisRiderLaunch(true,true,20,24,2,true));
            foreach(int departure in new[]{12,20,28})foreach(int wave in new[]{-1,8,16,24})await Case($"product-travel-scan-d{departure}-w{wave}",()=>TravelMantisRiderLaunch(false,true,departure,wave,2));
            foreach(var kind in new[]{WindwardCarrierKind.Mantis,WindwardCarrierKind.Cloud})await Case("product-natural-cycles-"+kind,()=>CarrierNaturalCycles(kind));
            foreach(var kind in new[]{WindwardCarrierKind.Mantis,WindwardCarrierKind.Cloud})await Case("product-return-lifecycle-"+kind,()=>CarrierReturnLifecycle(kind));
            Evidence.Add($"RESULT product passed={pass} failed={fail}");Check(pass>0&&fail==0,"selected product carrier cases complete");
        }
        private static async UniTask ProductWindMatrix()
        {
            var p=await Enter(S3_PROBE_SCENE,S3_PROBE_CONFIG);var rows=new List<string>{"strong\tweak\ttime\tx\ty\twindTarget\trawX\trawY\tallowedX\tallowedY"};
            try
            {
                var c=ProductCarrier(p,WindwardCarrierKind.Mantis,new Vector2(25,25));Obstacle(p,"IndependentMantisSourceFloor",new Vector2(25,23.5f),new Vector2(200,.5f));
                int[,] expected={{0,-4,4,0},{-8,-8,-4,-8},{8,4,8,8},{0,-4,4,0}};
                for(int strong=0;strong<4;strong++)for(int weak=0;weak<4;weak++)
                {
                    var active=new List<WindwardWindField>();if((strong&1)!=0)active.Add(ProductField(p,new Vector2(25,25),-1,true));if((strong&2)!=0)active.Add(ProductField(p,new Vector2(25,25),1,true));if((weak&1)!=0)active.Add(ProductField(p,new Vector2(25,25),-1,false));if((weak&2)!=0)active.Add(ProductField(p,new Vector2(25,25),1,false));
                    for(int i=0;i<30;i++){await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);rows.Add(FormattableString.Invariant($"{strong}\t{weak}\t{Time.fixedTime:F5}\t{c.transform.position.x:F5}\t{c.transform.position.y:F5}\t{c.WindTarget:F5}\t{c.ProductTarget.x:F5}\t{c.ProductTarget.y:F5}\t{c.Support.Velocity.x:F5}\t{c.Support.Velocity.y:F5}"));}
                    Check(c.WindTarget==expected[strong,weak]&&Mathf.Abs(c.Support.Velocity.x-expected[strong,weak])<.01f,"original Mantis matrix "+strong+"/"+weak);Check(Mathf.Abs(c.Support.Velocity.y)<.01f,"Mantis grounded wind preserves horizontal drive");
                    foreach(var f in active)UnityEngine.Object.Destroy(f.gameObject);
                }
            }
            finally{File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("product-mantis-matrix")+".tsv",rows);await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
        }
        private static async UniTask ProductCloudWind(int side)
        {
            var p=await Enter(S3_PROBE_SCENE,S3_PROBE_CONFIG);var rows=new List<string>{"time\tx\ty\tdirection\trawX\trawY\tallowedX\tallowedY\texpired"};
            try
            {
                var c=ProductCarrier(p,WindwardCarrierKind.Cloud,new Vector2(25,25));ProductField(p,new Vector2(25,25),side,true);float y=c.transform.position.y;float start=Time.fixedTime;double deadline=Time.realtimeSinceStartupAsDouble+10;bool moved=false;
                while(!c.CloudExpired){await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);rows.Add(FormattableString.Invariant($"{Time.fixedTime:F5}\t{c.transform.position.x:F5}\t{c.transform.position.y:F5}\t{c.Direction}\t{c.ProductTarget.x:F5}\t{c.ProductTarget.y:F5}\t{c.Support.Velocity.x:F5}\t{c.Support.Velocity.y:F5}\t{c.CloudExpired}"));moved|=Mathf.Abs(c.Support.Velocity.x-side*4)<.01f;if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("cloud lifetime");}
                Check(moved&&c.Direction==side,"original cloud direction and speed4");Check(Mathf.Abs(c.transform.position.y-y-10f/60)<.03f,"original cloud initial one-source-tick bob displacement");Check(Time.fixedTime-start>=4&&Time.fixedTime-start<4.1f&&c.GetComponents<Collider2D>().All(x=>!x.enabled),"original cloud240-frame lifetime disables original shapes");
            }
            finally{File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("product-cloud-"+side)+".tsv",rows);await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
        }
        private static async UniTask ProductRider(WindwardCarrierKind kind)
        {
            var p=await Enter(S3_PROBE_SCENE,S3_PROBE_CONFIG);var rows=new List<string>{"time\tplatformX\tplatformY\tallowedX\tallowedY\tplayerX\tplayerY\tsupportX\tcommandX\trawPlayerWind\tappliedPlayerWind\triding"};
            try
            {
                var c=ProductCarrier(p,kind,new Vector2(p.transform.position.x+3,p.Context.Sensors.Shape.bounds.max.y+.8f));Keys(Key.Space);await Wait(()=>p.Context.Sensors.Shape.bounds.min.y>c.GetComponents<BoxCollider2D>().Max(x=>x.bounds.max.y)+.05f&&p.Context.Motor.Velocity.y>0,"real carrier boarding jump clears original top");Keys(Key.D);await Wait(()=>p.transform.position.x>=c.transform.position.x-.1f,"side boarding reaches real carrier top");Keys();await Wait(()=>p.Context.Support.Source==c.Support,"real source-shape boarding");await UniTask.Delay(150);
                ProductField(p,new Vector2(c.transform.position.x,c.transform.position.y),1,true);var receiver=p.GetComponent<WindwardWindReceiver>();
                for(int i=0;i<25;i++){await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);var v=c.Support.Velocity;bool riding=p.Context.Support.Source==c.Support;rows.Add(FormattableString.Invariant($"{Time.fixedTime:F5}\t{c.transform.position.x:F5}\t{c.transform.position.y:F5}\t{v.x:F5}\t{v.y:F5}\t{p.transform.position.x:F5}\t{p.transform.position.y:F5}\t{p.Context.Support.Velocity.x:F5}\t{p.Context.Motor.CommandVelocity.x:F5}\t{receiver.Velocity:F5}\t{receiver.AppliedVelocity:F5}\t{riding}"));Check(riding&&Mathf.Abs(p.Context.Motor.CommandVelocity.x-v.x)<.03f,"original carrier plus player wind composed once");}
                Check(receiver.Velocity!=0&&receiver.AppliedVelocity==0&&c.HasRider,"own wind contact retained but contribution cancelled on actual carrier");Check(Mathf.Abs(c.Support.Velocity.x-(kind==WindwardCarrierKind.Mantis?8:4))<.01f,"source host reached configured wind speed");
                Keys(Key.Space);await Wait(()=>p.Context.Support.Source==null&&p.Context.Motor.Velocity.y>0,"real jump off product carrier");Keys();await UniTask.Delay(60);Check(receiver.AppliedVelocity==receiver.Velocity&&receiver.Velocity!=0,"own wind restored after departure");
            }
            finally{Keys();File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("product-rider-"+kind)+".tsv",rows);await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
        }
        private static async UniTask ProductMechanism(int side,bool flower)
        {
            var p=await Enter(S3_PROBE_SCENE,S3_PROBE_CONFIG);var rows=new List<string>{"time\tx\ty\tallowedX\tallowedY\tlaunchCount\tlaunching"};
            try
            {
                var c=ProductCarrier(p,WindwardCarrierKind.Mantis,new Vector2(25+(flower?side:0),25));
                if(flower){var flowerObject=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Development/Windward/WindwardDandelionCandidate.prefab")));SceneManager.MoveGameObjectToScene(flowerObject,p.gameObject.scene);flowerObject.transform.position=new Vector2(25,24.8f);}
                else{var g=new GameObject("CarrierOriginalMushroom");SceneManager.MoveGameObjectToScene(g,p.gameObject.scene);g.transform.position=new Vector2(25,24.3f);var box=g.AddComponent<BoxCollider2D>();box.isTrigger=true;box.size=new Vector2(1.4f,.5f);box.offset=new Vector2(0,.25f);g.AddComponent<WindwardMushroom>().Configure("carrier-mushroom",side==0,side);}
                Physics2D.SyncTransforms();await Wait(()=>c.LaunchCount>0,"real original mechanism trigger on Mantis");
                var expected=flower?(side>=0?new Vector2(7.5f,8):new Vector2(-10.5f,5)):side==0?new Vector2(0,20):new Vector2(side*15,10);
                Check(c.LastLaunch.Velocity==expected,"original carrier mushroom/dandelion asymmetric velocity "+expected);Check(c.LastLaunch.End==LaunchEnd2D.ContinueVelocity,"carrier continues original launch velocity");
                for(int i=0;i<3;i++){await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);rows.Add($"{Time.fixedTime}\t{c.transform.position.x}\t{c.transform.position.y}\t{c.Support.Velocity.x}\t{c.Support.Velocity.y}\t{c.LaunchCount}\t{c.Launch.IsLaunching}");}
                Check(c.LaunchCount==1,"multiple original body shapes share one mechanism occupancy");
            }
            finally{File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("product-mechanism-"+flower+"-"+side)+".tsv",rows);await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
        }
    }
}
