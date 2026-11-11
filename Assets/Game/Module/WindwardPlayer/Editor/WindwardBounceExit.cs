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
        private const string BOUNCE_EXIT="Assets/Game/Development/Windward/WindwardBounceExit.unity";
        private const string BOUNCE_EXIT_CONFIG="Assets/Game/Development/Windward/WindwardBounceExitConfig.asset";
        [Serializable] private sealed class BounceExtension {public RestPlatform[] platforms;public BounceBox[] boxes;}
        [Serializable] private sealed class BounceBox {public float x,y,width,height;}
        public static string PrepareBounceExit()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardBounceExit.PrepareBounceExit");

            if(EditorApplication.isPlayingOrWillChangePlaymode||EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved Edit required");
            if(File.Exists(BOUNCE_EXIT)||File.Exists(BOUNCE_EXIT_CONFIG))throw new InvalidOperationException("Existing candidate protected");
            string previous=EditorSceneManager.GetActiveScene().path;
            if(!AssetDatabase.CopyAsset(BOUNCE_COLLAPSE,BOUNCE_EXIT))throw new IOException("Copy failed");
            try
            {
                var scene=EditorSceneManager.OpenScene(BOUNCE_EXIT);
                var input=JsonUtility.FromJson<BounceExtension>(File.ReadAllText("Migration/Mountain/s3-bounce-exit-extension.json"));
                foreach(var platform in input.platforms)
                {
                    var g=new GameObject(platform.id);g.transform.position=platform.worldOrigin;
                    var b=g.AddComponent<BoxCollider2D>();b.offset=new Vector2(0,.35f);b.size=new Vector2(1,.3f);b.usedByEffector=true;
                    var e=g.AddComponent<PlatformEffector2D>();e.useColliderMask=true;e.colliderMask=~0;e.useOneWay=true;e.useOneWayGrouping=false;e.surfaceArc=179.5f;e.sideArc=1;e.useSideBounce=false;e.useSideFriction=false;
                }
                foreach(var box in input.boxes){var g=new GameObject("SourceRestExitGrid");g.transform.position=new Vector3(box.x,box.y);g.AddComponent<BoxCollider2D>().size=new Vector2(box.width,box.height);}
                if(!EditorSceneManager.SaveScene(scene))throw new IOException("Save failed");
                if(!AssetDatabase.CopyAsset(BOUNCE_COLLAPSE_CONFIG,BOUNCE_EXIT_CONFIG))throw new IOException("Config copy failed");
                var config=AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(BOUNCE_EXIT_CONFIG));
                using(var so=new SerializedObject(config)){so.FindProperty("_scene").stringValue="WindwardBounceExit";so.ApplyModifiedPropertiesWithoutUndo();}
                AssetDatabase.SaveAssetIfDirty(config);
            }
            finally{EditorSceneManager.OpenScene(previous);}
            return "Independent Bounce exit with six source one-way cells and original Rest entrance crop";
        }
        private static async UniTask BounceRelayExit(bool full=false)
        {
            var p=await Enter(BOUNCE_EXIT,BOUNCE_EXIT_CONFIG,true,full?new Vector2(182.5f,89.7f):new Vector2(184,77));
            var flag=p.GetComponent<WindwardFlagActor>().Session;var id=p.GetEntityId();
            var roots=p.gameObject.scene.GetRootGameObjects();
            var platform=roots.Select(g=>g.GetComponent<CollapsingPlatform2D>()).Single(c=>c!=null);
            var wall=roots.SelectMany(g=>g.GetComponentsInChildren<WindwardSecretWall>()).Single();
            var collapseViews=platform.GetComponentsInChildren<WindwardCollapsePresentation>();
            var flowers=p.gameObject.scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<WindwardDandelion>()).ToArray();
            var originalSolids=p.gameObject.scene.GetRootGameObjects().SelectMany(g=>g.GetComponents<BoxCollider2D>()).Where(c=>c.name=="SourceDandelionRoomGrid"||c.name=="SourceRestExitGrid").ToArray();
            var geometry=originalSolids.Select(c=>(c,c.size,c.offset,c.transform.position)).ToArray();
            var counts=flowers.ToDictionary(f=>f.name,f=>0);
            foreach(var f in flowers)f.Launched+=_=>{counts[f.name]++;Evidence.Add("RELAY flower="+f.name+" pos="+p.transform.position+" request="+f.RequestAt(p.transform.position.x).Velocity);};
            int Count(string source)=>counts.Single(k=>k.Key.Contains("/"+source+"/")).Value;
            var rows=new System.Collections.Generic.List<string>{"time\tx\ty\tvx\tvy\tstate\tground\tcentral\tlower\tleft\tupper\tright\twaves\tplayerId\topeningFlower\tplatform\twallAlpha\twallReveals\tcollapseSounds\tflagSounds\tfieldRemaining\tkeyA\tkeyD\tkeySpace\tkeyJ"};
            bool recording=true;double start=Time.realtimeSinceStartupAsDouble;int frames=Time.frameCount;
            async UniTask Record(){while(recording){var v=p.Context.Motor.Velocity;rows.Add(FormattableString.Invariant($"{Time.timeAsDouble:F5}\t{p.transform.position.x:F5}\t{p.transform.position.y:F5}\t{v.x:F5}\t{v.y:F5}\t{p.CurrentStateId}\t{p.Context.JumpWindow.HasGroundSupport}\t{Count("1202079908")}\t{Count("1070059494")}\t{Count("584422933")}\t{Count("313498079")}\t{Count("1332977773")}\t{flag.GeneratedCount}\t{p.GetEntityId()}\t{Count("1225952782")}\t{platform.Phase}\t{wall.Alpha:F5}\t{wall.RevealCount}\t{collapseViews.Sum(x=>x.AudibleEventCount)}\t{flag.SoundCount}\t{(flag.SelfField==null?0:flag.SelfField.Remaining):F5}\t{_keyboard.aKey.isPressed}\t{_keyboard.dKey.isPressed}\t{_keyboard.spaceKey.isPressed}\t{_keyboard.jKey.isPressed}"));await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);}}
            var recorder=Record();
            async UniTask Move(float x,bool jump,Func<bool> finish,string label)
            {
                if(jump&&p.CurrentStateId=="wall-slide"){Keys(x>p.transform.position.x?Key.D:Key.A);await UniTask.NextFrame();}else{Keys();await UniTask.Delay(60);}bool air=!jump;double deadline=Time.realtimeSinceStartupAsDouble+8;
                while(true){if(!p.Context.JumpWindow.HasGroundSupport)air=true;if(air&&finish())break;var v=p.Context.Motor.Velocity;float e=x-(p.transform.position.x+v.x*Mathf.Abs(v.x)/120f);
                    if(e>.1f){if(jump)Keys(Key.D,Key.Space);else Keys(Key.D);}else if(e<-.1f){if(jump)Keys(Key.A,Key.Space);else Keys(Key.A);}else{if(jump)Keys(Key.Space);else Keys();}
                    if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException(label+" pos="+p.transform.position+" state="+p.CurrentStateId);await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);}
                Keys();Evidence.Add("RELAY "+label+" pos="+p.transform.position);
            }
            bool Ground(float y)=>p.Context.JumpWindow.HasGroundSupport&&Mathf.Abs(p.transform.position.y-y)<.25f;
            bool ExitGround()=>Ground(96.64f)||Ground(97.64f);
            try
            {
                if(full)
                {
                    Check(platform.transform.position==new Vector3(180,88.25f)&&platform.GetComponent<BoxCollider2D>().size==new Vector2(2,1),"full source upper collapse geometry");
                    Keys(Key.A);await Wait(()=>p.transform.position.x<180.6f,"full walk original upper ledge");Keys();
                    await Wait(()=>platform.Phase==CollapsingPlatformPhase.Counting&&p.Context.JumpWindow.HasGroundSupport,"full upper collapse occupied");
                    Evidence.Add("FULL upper collapse counting="+p.transform.position);
                    await Wait(()=>platform.Phase==CollapsingPlatformPhase.Hidden,"full upper collapse hidden");
                    await Wait(()=>p.transform.position.y<87,"full original gap descent");
                    Keys(Key.D);await Wait(()=>p.transform.position.x>183.5f,"full descend toward original lower floor");Keys();
                    await Wait(()=>p.Context.JumpWindow.HasGroundSupport,"full original lower support");
                    await Wait(()=>platform.Phase==CollapsingPlatformPhase.Ready,"full upper collapse recovery");
                    Check(counts.Values.Sum()==0&&collapseViews.Sum(v=>v.AudibleEventCount)==1,"full collapse descent one audible event and no flower launch");
                    Evidence.Add("FULL natural hidden wall revealed="+wall.Revealed+" alpha="+wall.Alpha+" pos="+p.transform.position);
                    await BounceFlowerContinuation(p,wall,()=>counts.Values.Sum());
                    Check(Count("1225952782")==1&&counts.Values.Sum()==1&&flag.GeneratedCount==1&&flag.SoundCount==1,"full opening flower and real wave once");
                    Check(wall.Revealed&&wall.Alpha==0&&wall.RevealCount==1,"full hidden wall natural fade exactly once");
                    Evidence.Add("FULL continuity boundary="+p.transform.position+" field="+(flag.SelfField==null?"none":flag.SelfField.Remaining.ToString())+"; no reset or extra entry");
                }
                await Move(190,true,()=>Ground(75.64f)&&p.transform.position.x>189.8f,"clear original step and land before central flower");
                await Move(192,false,()=>Ground(75.64f)&&Mathf.Abs(p.transform.position.x-192)<.1f&&Mathf.Abs(p.Context.Motor.Velocity.x)<.3f,"walk under central flower and brake");
                await Move(192,true,()=>Count("1202079908")>0,"central original flower");
                await Move(196.4f,false,()=>p.transform.position.y>79&&p.Context.Motor.Velocity.y<2,"central vertical apex toward original column");
                Keys(Key.A,Key.J);await Wait(()=>flag.InAction&&flag.ActionElapsed>=.06f,"central real wave",2);Keys(Key.D);
                await Move(198,false,()=>p.CurrentStateId=="wall-slide","middle original column wall contact");
                await Move(198,true,()=>Ground(82.64f),"middle original column wall jump landing");
                await Move(201.5f,false,()=>Ground(78.64f),"right chamber floor");
                await Move(203.5f,false,()=>Count("1070059494")>0,"lower cluster flower");
                await Move(203.5f,false,()=>p.transform.position.y>79.7f&&p.Context.Motor.Velocity.y<2,"lower cluster side apex");
                Keys(Key.A,Key.J);await Wait(()=>flag.InAction&&flag.ActionElapsed>=.06f,"lower cluster real wave",2);Keys(Key.D);
                await Move(203.5f,false,()=>Count("584422933")>0,"left cluster flower");
                await Move(200.5f,false,()=>Ground(78.64f),"left cluster return to original floor");
                await Move(201,false,()=>Ground(78.64f)&&Mathf.Abs(p.transform.position.x-201)<.15f&&Mathf.Abs(p.Context.Motor.Velocity.x)<.3f,"original floor below cluster for rightward wind");
                Keys(Key.D,Key.J);await Wait(()=>flag.InAction&&flag.ActionElapsed>=.06f,"left cluster rightward real wave",2);Keys(Key.D);
                await Wait(()=>flowers.Any(f=>f.InWind&&!f.LaunchEnabled),"original flower probe folds in rightward wind",2);
                Evidence.Add("RELAY folded="+string.Join(",",flowers.Where(f=>f.InWind&&!f.LaunchEnabled).Select(f=>f.name)));
                await Move(206.6f,false,()=>Ground(78.64f)&&p.transform.position.x>206.3f,"cross original underside while flowers folded");
                Keys();await Wait(()=>flag.SelfField==null||!flag.SelfField.IsAlive,"landing weakens and expires original self wind",4);
                await Wait(()=>flowers.All(f=>f.LaunchEnabled),"unoccupied original flowers reopen",2);
                Evidence.Add("RELAY natural wind expiry and all six flowers reopened pos="+p.transform.position);
                await Move(205.5f,false,()=>Count("1332977773")>0,"right cluster flower from original right side");
                await Move(208.6f,false,()=>p.CurrentStateId=="wall-slide"&&p.transform.position.x>208,"right flower to original wall");
                await Move(205.55f,true,()=>Count("313498079")>0,"wall jump and descend to original upper flower");
                await Move(208.5f,false,()=>p.transform.position.y>80&&p.Context.Motor.Velocity.y<2,"right cluster side apex");
                await Move(208.6f,false,()=>p.CurrentStateId=="wall-slide"&&p.transform.position.x>208,"right original wall contact");
                await Move(207.8f,true,()=>Ground(86.64f),"original intermediate one-way landing");
                await Move(208.8f,true,()=>p.CurrentStateId=="wall-slide","exit shaft wall");
                for(int step=0;step<5&&!ExitGround();step++)
                {
                    float y=p.transform.position.y;
                    if(y>98){await Move(207.5f,false,()=>ExitGround(),"descend onto original Rest entrance");break;}
                    await Move(p.transform.position.x>207?205.2f:208.8f,true,()=>ExitGround()||(p.CurrentStateId=="wall-slide"&&p.transform.position.y>y+.3f),"exit shaft keyboard wall jump "+step);
                }
                Check(ExitGround(),"original Rest entrance landing after continuous shaft climb");
                if(Ground(96.64f))await Move(210,true,()=>Ground(97.64f)&&p.transform.position.x>209.6f,"jump from original one-way onto adjacent original solid ledge");
                else await Move(210,false,()=>Ground(97.64f)&&p.transform.position.x>209.6f,"walk fully onto adjacent original solid ledge");
                Keys();await UniTask.Delay(300);
                Check(Ground(97.64f)&&p.transform.position.x>209.5f&&p.transform.position.x<213&&p.Context.Sensors.Shape.bounds.min.y>96.7f,"stable landing beyond room boundary on original Rest terrain");
                Evidence.Add("RELAY final adjacent original support="+p.transform.position+" feet="+p.Context.Sensors.Shape.bounds.min.y);
                Check(new[]{"1202079908","1070059494","584422933","313498079","1332977773"}.All(s=>Count(s)>0),"all remaining flowers real trigger");
                Check(p.GetEntityId()==id&&ReferenceEquals(flag,p.GetComponent<WindwardFlagActor>().Session),"same player and flag session through exit");
                Check(originalSolids.Length==111&&geometry.All(s=>s.c.enabled&&!s.c.isTrigger&&s.c.size==s.size&&s.c.offset==s.offset&&s.c.transform.position==s.position),"74 original room boxes and 37 adjacent source cells unchanged");
                if(full)
                {
                    Check(counts.Values.All(n=>n==1),"full all six original flowers accepted exactly once");
                    Check(flag.GeneratedCount==4&&flag.SoundCount==4,"full four real waves and sound events");
                    Check(platform.Phase==CollapsingPlatformPhase.Ready&&platform.GetComponent<BoxCollider2D>().enabled&&collapseViews.Sum(v=>v.AudibleEventCount)==1,"full original upper collapse recovered with one audible event through exit");
                    Check(wall.Alpha==0&&wall.RevealCount==1,"full hidden visual remains faded with original solids intact through exit");
                }
            }
            finally{Keys();recording=false;await recorder;Evidence.Add(FormattableString.Invariant($"RELAY full={full} targetFPS={Application.targetFrameRate} actualFPS={(Time.frameCount-frames)/(Time.realtimeSinceStartupAsDouble-start):F3} fixedDt={Time.fixedDeltaTime}; synthetic keyboard; no motor placement; geometric exit only"));File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName(full?"bounce-full-room":"bounce-relay-exit")+".tsv",rows);await Leave(p,flag.SelfField);}
        }
    }
}
