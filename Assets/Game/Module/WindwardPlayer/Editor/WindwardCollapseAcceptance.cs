using System;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Game.Entity;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        private const string COLLAPSE_PREFAB="Assets/Game/Development/Windward/WindwardCollapseCandidate.prefab";
        public static string PrepareCollapsePresentation()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardCollapseAcceptance.PrepareCollapsePresentation");

            if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Edit mode required");
            const string art="Assets/GameResource/Windward/Art/Mechanisms/Collapse/";
            var controller=AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(art+"BrokenRock_0.controller"));
            if(controller==null) throw new InvalidOperationException("Original controller missing");
            var audit=new System.Collections.Generic.List<string>();
            foreach(var clip in controller.animationClips.Distinct())
            {
                foreach(var binding in AnimationUtility.GetObjectReferenceCurveBindings(clip))
                    if(AnimationUtility.GetObjectReferenceCurve(clip,binding).Any(k=>k.value==null)) throw new InvalidOperationException("Missing sprite "+clip.name);
                audit.Add(clip.name+" length="+clip.length+" events="+string.Join(",",AnimationUtility.GetAnimationEvents(clip).Select(e=>e.functionName+"@"+e.time)));
            }
            var root=PrefabUtility.LoadPrefabContents(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(COLLAPSE_PREFAB));
            try
            {
                for(int i=-1;i<=1;i++)
                {
                    if(root.transform.Find("OriginalTile"+i)!=null) continue;
                    var anchor=new GameObject("OriginalTile"+i); anchor.transform.SetParent(root.transform,false); anchor.transform.localPosition=new Vector3(i,0);
                    var visual=new GameObject("OriginalVisual"); visual.transform.SetParent(anchor.transform,false);
                    visual.AddComponent<SpriteRenderer>().sprite=AssetDatabase.LoadAllAssetsAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(art+"BrokenRock.png")).OfType<Sprite>().OrderBy(s=>s.name).First();
                    var animator=visual.AddComponent<Animator>(); animator.runtimeAnimatorController=controller; animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                    var audio=visual.AddComponent<AudioSource>(); audio.playOnAwake=false; audio.pitch=.8f; audio.volume=i==1?.5f:0;
                    audio.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(AssetDatabase.GUIDToAssetPath("878d5025b3b73b74e9b643b2e1b3c3bf")));
                    visual.AddComponent<WindwardCollapsePresentation>();
                }
                PrefabUtility.SaveAsPrefabAsset(root,COLLAPSE_PREFAB);
            }
            finally {PrefabUtility.UnloadPrefabContents(root);}
            File.WriteAllLines("docs/implementation/evidence/collapse-animation-bindings.txt",audit);
            return string.Join("\n",audit);
        }
        public static string PrepareCollapseCandidate()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardCollapseAcceptance.PrepareCollapseCandidate");

            if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Edit mode required");
            if(File.Exists(COLLAPSE_PREFAB)) return "Existing candidate preserved";
            var go=new GameObject("WindwardCollapseCandidate"); go.SetActive(false);
            try
            {
                var solid=go.AddComponent<BoxCollider2D>(); solid.size=new Vector2(3,1);
                var standing=go.AddComponent<BoxCollider2D>(); standing.isTrigger=true;
                standing.size=new Vector2(2.9f,.16f); standing.offset=new Vector2(0,.55f);
                var clearance=go.AddComponent<BoxCollider2D>(); clearance.isTrigger=true;
                clearance.size=new Vector2(3.04f,1.04f);
                var component=go.AddComponent<CollapsingPlatform2D>();
                // Inspector authoring of a new asset, never reflection/runtime state mutation.
                using(var so=new SerializedObject(component))
                {
                    so.FindProperty("_stableId").stringValue="windward-collapse-independent";
                    so.FindProperty("_solid").objectReferenceValue=solid;
                    so.FindProperty("_standingProbe").objectReferenceValue=standing;
                    so.FindProperty("_clearanceProbe").objectReferenceValue=clearance;
                    so.FindProperty("_occupants").intValue=~0;
                    so.FindProperty("_collapseDelay").floatValue=40f/60;
                    so.FindProperty("_recoveryDelay").floatValue=120f/60;
                    so.FindProperty("_collapseOnLeave").boolValue=true;
                    so.FindProperty("_canRecover").boolValue=true;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
                go.SetActive(true);
                PrefabUtility.SaveAsPrefabAsset(go,COLLAPSE_PREFAB);
            }
            finally { UnityEngine.Object.DestroyImmediate(go); }
            return COLLAPSE_PREFAB+" source 3x1, 40/60 seconds, 120/60 seconds; diagnostic probes";
        }
        private static async UniTask CollapseOccupancyLifecycle(bool presentation = false)
        {
            var p=await Enter(S3_PROBE_SCENE,S3_PROBE_CONFIG);
            var go=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(COLLAPSE_PREFAB)));
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go,p.gameObject.scene);
            go.transform.position=p.transform.position+Vector3.up*12;
            var platform=go.GetComponent<CollapsingPlatform2D>(); var solid=go.GetComponent<BoxCollider2D>();
            var occupant=new GameObject("CollapseDiagnosticMultipleColliders");
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(occupant,p.gameObject.scene);
            occupant.transform.position=go.transform.position+Vector3.up*.55f;
            var a=occupant.AddComponent<BoxCollider2D>(); a.size=Vector2.one*.2f;
            var b=occupant.AddComponent<BoxCollider2D>(); b.size=Vector2.one*.2f; b.offset=new Vector2(.4f,0);
            occupant.SetActive(false);
            try
            {
                await Wait(()=>platform.Phase==CollapsingPlatformPhase.Ready,"occupancy candidate starts clear");
                occupant.SetActive(true); Physics2D.SyncTransforms();
                await Wait(()=>platform.Phase==CollapsingPlatformPhase.Counting,"diagnostic physical colliders start countdown");
                if(presentation)
                {
                    Time.timeScale=0; await UniTask.NextFrame(PlayerLoopTiming.LastPostLateUpdate);
                    var animators=go.GetComponentsInChildren<Animator>();
                    var phases=animators.Select(a=>a.GetCurrentAnimatorStateInfo(0).normalizedTime).ToArray();
                    await UniTask.Delay(180,ignoreTimeScale:true);
                    Check(animators.Select((a,i)=>Mathf.Abs(a.GetCurrentAnimatorStateInfo(0).normalizedTime-phases[i])<.001f).All(v=>v),"global pause freezes all three original animators");
                    Time.timeScale=1;
                }
                platform.SetPaused(true); float remaining=platform.RemainingSeconds;
                await UniTask.Delay(180);
                Check(platform.Phase==CollapsingPlatformPhase.Counting && platform.RemainingSeconds==remaining,"public pause freezes countdown");
                platform.SetPaused(false);
                await Wait(()=>platform.Phase==CollapsingPlatformPhase.Hidden,"resume completes countdown",2);
                if(presentation)
                {
                    var sound=go.GetComponentsInChildren<AudioSource>().Single(s=>s.volume>0);
                    await Wait(()=>sound.isPlaying,"original collapse source actually playing");
                    platform.enabled=false;
                    await UniTask.NextFrame(PlayerLoopTiming.LastPostLateUpdate);
                    Check(!sound.isPlaying,"component disable stops owned collapse audio");
                    platform.enabled=true;
                }
                occupant.transform.position=go.transform.position; Physics2D.SyncTransforms();
                await Wait(()=>platform.Phase==CollapsingPlatformPhase.WaitingForClearance,"elapsed recovery waits for occupied volume",3);
                Check(!solid.enabled,"occupied clearance never restores solid");
                a.enabled=false; await UniTask.Delay(80);
                Check(!solid.enabled && platform.Phase==CollapsingPlatformPhase.WaitingForClearance,"second collider preserves occupancy after first disabled");
                UnityEngine.Object.Destroy(b); await UniTask.Delay(80);
                Check(solid.enabled && platform.Phase==CollapsingPlatformPhase.Ready,"destroy final collider restores without Exit dependency");
                a.enabled=true; Physics2D.SyncTransforms(); platform.RequestReset();
                await UniTask.Delay(80);
                Check(!solid.enabled && platform.Phase==CollapsingPlatformPhase.WaitingForClearance,"explicit reset cannot restore into occupied space");
                go.SetActive(false); Check(!solid.enabled,"owner disable closes solid");
                go.SetActive(true); await UniTask.Delay(80);
                Check(!solid.enabled,"reenable still waits for occupied clearance");
                occupant.SetActive(false); await Wait(()=>platform.Phase==CollapsingPlatformPhase.Ready,"disabled occupant releases recovery");
                Check(solid.enabled,"clear recovery restores real collider");
                Evidence.Add("OBS collapse occupancy uses two diagnostic non-trigger colliders, not player/vehicle acceptance; public Pause/RequestReset; fixedDt="+Time.fixedDeltaTime);
            }
            finally {Time.timeScale=1; platform.SetPaused(false); occupant.SetActive(false); go.SetActive(false); await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
        }
        private static async UniTask CollapseRealPlayer(bool earlyLeave)
        {
            var p=await Enter(S3_PROBE_SCENE,S3_PROBE_CONFIG);
            var go=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(COLLAPSE_PREFAB)));
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go,p.gameObject.scene);
            go.transform.position=p.transform.position+Vector3.up*8;
            var sourcePosition=go.transform.position;
            var platform=go.GetComponent<CollapsingPlatform2D>();
            var solid=go.GetComponent<BoxCollider2D>();
            try
            {
                await Wait(()=>platform.Phase==CollapsingPlatformPhase.Ready,"collapse candidate clear startup");
                var motor=p.GetComponent<EntityMotor2D>();
                float half=p.Context.Sensors.Shape.bounds.extents.y;
                var pos=(Vector2)go.transform.position+Vector2.up*(.5f+half+.02f);
                motor.Freeze(); try {motor.Apply(pos,Vector2.zero,p.Context.Feel.GravityScale);} finally {motor.Resume();}
                Physics2D.SyncTransforms();
                await Wait(()=>platform.Phase==CollapsingPlatformPhase.Counting,"real player starts collapse countdown");
                double started=Time.fixedTimeAsDouble;
                if(earlyLeave) {Keys(Key.Space); await Wait(()=>!p.Context.JumpWindow.HasGroundSupport,"jump off counting platform"); Keys();}
                await Wait(()=>platform.Phase==CollapsingPlatformPhase.Hidden,"platform collapses",2);
                float elapsed=(float)(Time.fixedTimeAsDouble-started);
                Check(!solid.enabled,"collapse disables actual solid");
                Check(earlyLeave?elapsed<.5f:Mathf.Abs(elapsed-40f/60)<.05f,"source delay or immediate early leave");
                double hidden=Time.fixedTimeAsDouble;
                await Wait(()=>platform.Phase==CollapsingPlatformPhase.Ready,"platform recovers after real player clears",5);
                Check(solid.enabled && Time.fixedTimeAsDouble-hidden>=2,"recovery keeps source minimum two seconds");
                var views=go.GetComponentsInChildren<WindwardCollapsePresentation>();
                if(views.Length>0)
                {
                    Check(views.Length==3 && views.Sum(v=>v.AudibleEventCount)==1,"original three tiles emit one audible break event");
                    Check(go.transform.position==sourcePosition && solid.size==new Vector2(3,1),"original solid position and dimensions retained");
                }
                Evidence.Add("OBS collapse earlyLeave="+earlyLeave+" collapseSeconds="+elapsed+" recoverySeconds="+(Time.fixedTimeAsDouble-hidden)+" fixedDt="+Time.fixedDeltaTime+"; public motor diagnostic placement, real player probes, no private Advance calls");
            }
            finally {Keys(); go.SetActive(false); await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
        }
    }
}
