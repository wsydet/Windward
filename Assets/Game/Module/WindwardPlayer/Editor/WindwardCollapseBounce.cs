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
        private const string BOUNCE_COLLAPSE="Assets/Game/Development/Windward/WindwardCollapseBounce.unity";
        private const string BOUNCE_COLLAPSE_CONFIG="Assets/Game/Development/Windward/WindwardCollapseBounceConfig.asset";
        public static string PrepareBounceCollapse()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardCollapseBounce.PrepareBounceCollapse");

            if(EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved Edit required");
            if(File.Exists(BOUNCE_COLLAPSE) || File.Exists(BOUNCE_COLLAPSE_CONFIG))throw new InvalidOperationException("Existing candidate protected");
            string previous=EditorSceneManager.GetActiveScene().path;
            if(!AssetDatabase.CopyAsset("Assets/Game/Development/Windward/WindwardSecretDandelionBounce.unity",BOUNCE_COLLAPSE))throw new IOException("Copy failed");
            try
            {
                var scene=EditorSceneManager.OpenScene(BOUNCE_COLLAPSE);
                new GameObject("WindwardPlayerOccupancyPolicy").AddComponent<WindwardPlayerOccupancyLayer>();
                var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Development/Windward/WindwardCollapseTwoTileCandidate.prefab"));
                var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);
                go.name="forest/880314573/collapsing-platform-3726028958213126783";go.transform.position=new Vector3(180,88.25f);
                int layer=LayerMask.NameToLayer("WindwardPlayer");
                if(layer<0 || Physics2D.GetIgnoreLayerCollision(layer,0))throw new InvalidOperationException("Occupancy layer collision unavailable");
                using(var so=new SerializedObject(go.GetComponent<CollapsingPlatform2D>()))
                {
                    so.FindProperty("_stableId").stringValue=go.name;so.FindProperty("_occupants").intValue=1<<layer;so.ApplyModifiedPropertiesWithoutUndo();
                }
                foreach(var audio in go.GetComponentsInChildren<AudioSource>())
                {
                    audio.volume=audio.transform.position.x<180?.5f:0;audio.pitch=.8f;audio.playOnAwake=false;
                    audio.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(AssetDatabase.GUIDToAssetPath("878d5025b3b73b74e9b643b2e1b3c3bf")));
                }
                foreach(var c in go.GetComponentsInChildren<Component>())if(c!=null)PrefabUtility.RecordPrefabInstancePropertyModifications(c);
                if(!EditorSceneManager.SaveScene(scene))throw new IOException("Save failed");
                if(!AssetDatabase.CopyAsset("Assets/Game/Development/Windward/WindwardSecretDandelionBounceConfig.asset",BOUNCE_COLLAPSE_CONFIG))throw new IOException("Config copy failed");
                var config=AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(BOUNCE_COLLAPSE_CONFIG));
                using(var so=new SerializedObject(config)){so.FindProperty("_scene").stringValue="WindwardCollapseBounce";so.ApplyModifiedPropertiesWithoutUndo();}
                AssetDatabase.SaveAssetIfDirty(config);
            }
            finally{EditorSceneManager.OpenScene(previous);}
            return "Independent Bounce candidate: original 2x1 collapse, two audio overrides, six flowers, original wall and 74 static boxes retained";
        }
        private static async UniTask CollapseBounceRoute(bool early=false, bool chain=false)
        {
            var p=await Enter(BOUNCE_COLLAPSE,BOUNCE_COLLAPSE_CONFIG,true,new Vector2(182.5f,89.7f));
            var roots=p.gameObject.scene.GetRootGameObjects();
            var platform=roots.Select(g=>g.GetComponent<CollapsingPlatform2D>()).Single(c=>c!=null);
            var views=platform.GetComponentsInChildren<WindwardCollapsePresentation>();
            var wall=roots.SelectMany(g=>g.GetComponentsInChildren<WindwardSecretWall>()).Single();
            var solids=roots.SelectMany(g=>g.GetComponents<BoxCollider2D>()).Where(c=>c.name=="SourceDandelionRoomGrid").ToArray();
            var before=solids.Select(c=>(c,c.size,c.offset,c.transform.position)).ToArray();
            var rows=new System.Collections.Generic.List<string>{"time\tx\ty\tvx\tvy\tstate\tphase\talpha\taudio"};
            double start=Time.realtimeSinceStartupAsDouble;int frames=Time.frameCount;
            var session=p.GetComponent<WindwardFlagActor>().Session;var playerId=p.GetEntityId();
            int launches=0;
            foreach(var flower in roots.SelectMany(g=>g.GetComponentsInChildren<WindwardDandelion>()))
                flower.Launched+=_=>{launches++;Evidence.Add("CHAIN flower="+flower.name+" pos="+p.transform.position);};
            var continuousRows=new System.Collections.Generic.List<string>{"time\tx\ty\tvx\tvy\tstate\tplatform\talpha\tlaunches\twaves\tsounds\tcollapseSounds\tplayerId"};
            bool recording=chain;
            async UniTask Record(){while(recording){var v=p.Context.Motor.Velocity;continuousRows.Add(FormattableString.Invariant($"{Time.timeAsDouble:F5}\t{p.transform.position.x:F5}\t{p.transform.position.y:F5}\t{v.x:F5}\t{v.y:F5}\t{p.CurrentStateId}\t{platform.Phase}\t{wall.Alpha:F5}\t{launches}\t{session.GeneratedCount}\t{session.SoundCount}\t{views.Sum(x=>x.AudibleEventCount)}\t{p.GetEntityId()}"));await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);}}
            var recorder=Record();
            async UniTask Until(Func<bool> predicate,string label,float seconds=6)
            {
                double end=Time.realtimeSinceStartupAsDouble+seconds;
                while(!predicate())
                {
                    var v=p.Context.Motor.Velocity;
                    rows.Add(FormattableString.Invariant($"{Time.timeAsDouble:F5}\t{p.transform.position.x:F5}\t{p.transform.position.y:F5}\t{v.x:F5}\t{v.y:F5}\t{p.CurrentStateId}\t{platform.Phase}\t{wall.Alpha:F5}\t{views.Sum(x=>x.AudibleEventCount)}"));
                    if(Time.realtimeSinceStartupAsDouble>end)throw new TimeoutException(label+" pos="+p.transform.position+" state="+p.CurrentStateId);
                    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                }
                Evidence.Add("OBS "+label+" pos="+p.transform.position+" phase="+platform.Phase);
            }
            try
            {
                Check(solids.Length==74 && roots.SelectMany(g=>g.GetComponentsInChildren<WindwardDandelion>()).Count()==6,"74 original boxes and six flowers retained");
                Check(platform.GetComponent<BoxCollider2D>().size==new Vector2(2,1) && platform.transform.position==new Vector3(180,88.25f),"source two-tile geometry");
                Check(views.Length==2 && views.Single(v=>v.GetComponent<AudioSource>().volume>0).transform.position.x==179.5f,"original left audio source");
                Check(p.transform.position.x>181 && p.transform.position.y>89,"original right ledge start");
                Keys(Key.A);await Until(()=>p.transform.position.x<180.6f,"walk from original ledge");Keys();
                await Until(()=>platform.Phase==CollapsingPlatformPhase.Counting && p.Context.JumpWindow.HasGroundSupport,"stand on original collapse");
                double counting=Time.timeAsDouble;
                if(early){Keys(Key.Space);await Until(()=>!p.Context.JumpWindow.HasGroundSupport,"keyboard early jump");Keys();}
                await Until(()=>platform.Phase==CollapsingPlatformPhase.Hidden,"collapse");
                if(early)Check(Time.timeAsDouble-counting<.5,"early leave before full delay");
                await Until(()=>p.transform.position.y<87,"fall through original gap");
                Keys(Key.D);await Until(()=>p.transform.position.x>183.5f,"leave gap toward original lower floor");Keys();
                await Until(()=>p.Context.JumpWindow.HasGroundSupport,"land on original lower terrain");
                await Until(()=>platform.Phase==CollapsingPlatformPhase.Ready,"platform recovers");
                Check(views.Sum(v=>v.AudibleEventCount)==1,"one original audible collapse event");
                if(chain)
                {
                    Check(launches==0,"collapse descent did not pre-trigger lower flower");
                    Evidence.Add("CHAIN after descent wallRevealed="+wall.Revealed+" alpha="+wall.Alpha+" reveals="+wall.RevealCount+"; preserve natural reveal order, no reset");
                    await BounceFlowerContinuation(p,wall,()=>launches);
                    Check(launches==1&&session.GeneratedCount==1&&session.SoundCount==1,"one real flower launch and wave in combined route");
                    Check(platform.Phase==CollapsingPlatformPhase.Ready&&platform.GetComponent<BoxCollider2D>().enabled&&views.Sum(v=>v.AudibleEventCount)==1,"recovered upper collapse remains solid with no extra audio during lower combination");
                    Check(p.GetEntityId()==playerId&&ReferenceEquals(session,p.GetComponent<WindwardFlagActor>().Session),"same player and flag session from upper collapse through lower reveal");
                }
                Check(before.All(s=>s.c.enabled && s.c.size==s.size && s.c.offset==s.offset && s.c.transform.position==s.position),"all original solid geometry unchanged");
                Evidence.Add(FormattableString.Invariant($"OBS targetFPS={Application.targetFrameRate} actualFPS={(Time.frameCount-frames)/(Time.realtimeSinceStartupAsDouble-start):F3} fixedDt={Time.fixedDeltaTime}; synthetic keyboard, no motor placement; local original right ledge route; P01/P04 and listening pending"));
            }
            finally{Keys();recording=false;await recorder;File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName(chain?"collapse-bounce-chain":"collapse-bounce-"+early)+".tsv",chain?continuousRows:rows);await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
        }
        private static async UniTask BounceFlowerContinuation(PlayerController p,WindwardSecretWall wall,Func<int> launches)
        {
            var session=p.GetComponent<WindwardFlagActor>().Session;
            Keys(Key.A,Key.Space);bool waveQueued=false,waveEntered=false;
            double deadline=Time.realtimeSinceStartupAsDouble+8;
            while(!(waveEntered&&session.GeneratedCount==1))
            {
                var v=p.Context.Motor.Velocity;float target=launches()==0?178.75f:180.2f;
                float error=target-(p.transform.position.x+v.x*Mathf.Abs(v.x)/120f);
                if(!waveQueued&&launches()>0&&p.transform.position.y>81.8f){Keys(Key.A,Key.J);waveQueued=true;}
                else if(waveQueued&&!waveEntered&&!session.InAction)Keys(Key.A,Key.J);
                else if(waveQueued&&session.InAction&&session.ActionElapsed<.08f){Keys(Key.A);waveEntered=true;}
                else if(error>.15f)Keys(Key.D,Key.Space);
                else if(error<-.15f)Keys(Key.A,Key.Space);
                else Keys(Key.Space);
                if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("combined Bounce lower approach "+p.transform.position);
                await UniTask.Yield();
            }
            Keys();Evidence.Add("CHAIN lower wave generated="+p.transform.position);
            await UniTask.Delay(1200);
            Check(wall.Alpha==0&&wall.RevealCount==1,"combined lower wall fades exactly once");
            await Wait(()=>p.Context.JumpWindow.HasGroundSupport,"combined route final original terrain landing");
            Evidence.Add("CHAIN final original support="+p.transform.position);
        }
    }
}
