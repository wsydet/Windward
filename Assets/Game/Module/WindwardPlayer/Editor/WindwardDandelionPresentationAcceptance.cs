using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Game.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        public static string PrepareDandelionPresentation()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||EditorSceneManager.GetActiveScene().isDirty) throw new InvalidOperationException("Saved edit scene required");
            var gate=Ember.Core.Editor.EmberProjectSetup.GetTemplateSkillExecutionBlockReason("ember-platformer-tune-feel");
            if(gate!=null) throw new InvalidOperationException(gate);
            const string art="Assets/GameResource/Windward/Art/Mechanisms/Dandelion/";
            var controller=AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(art+"Dandelion.controller"));
            var audit=new List<string>();
            foreach(var clip in controller.animationClips.Distinct())
            {
                foreach(var b in AnimationUtility.GetObjectReferenceCurveBindings(clip))
                    Check(AnimationUtility.GetObjectReferenceCurve(clip,b).All(k=>k.value!=null),"dandelion sprite references "+clip.name);
                audit.Add(clip.name+" length="+clip.length+" events="+string.Join(",",AnimationUtility.GetAnimationEvents(clip).Select(e=>e.functionName+"@"+e.time)));
            }
            var root=PrefabUtility.LoadPrefabContents(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(DANDELION_PREFAB));
            try
            {
                var old=root.GetComponent<SpriteRenderer>(); if(old!=null) old.enabled=false;
                var child=root.transform.Find("OriginalVisual");
                if(child==null) { var g=new GameObject("OriginalVisual"); g.transform.SetParent(root.transform,false); child=g.transform; }
                var renderer=child.GetComponent<SpriteRenderer>(); if(renderer==null) renderer=child.gameObject.AddComponent<SpriteRenderer>();
                renderer.sprite=AssetDatabase.LoadAllAssetsAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(art+"pugy-idle.png")).OfType<Sprite>().OrderBy(s=>s.name).First();
                var anim=child.GetComponent<Animator>(); if(anim==null) anim=child.gameObject.AddComponent<Animator>();
                anim.runtimeAnimatorController=controller; anim.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                if(child.GetComponent<WindwardDandelionPresentation>()==null) child.gameObject.AddComponent<WindwardDandelionPresentation>();
                PrefabUtility.SaveAsPrefabAsset(root,DANDELION_PREFAB);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
            File.WriteAllLines("docs/implementation/evidence/dandelion-animation-bindings.txt",audit);
            return string.Join("\n",audit);
        }

        private static WindwardDandelion PresentedDandelion(PlayerController p)
        {
            var go=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(DANDELION_PREFAB)));
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go,p.gameObject.scene);
            go.transform.position=p.transform.position+new Vector3(0,20);
            return go.GetComponent<WindwardDandelion>();
        }
        private static async UniTask DandelionPresentationMotion(int side)
        {
            var p=await Enter(S3_PROBE_SCENE,S3_PROBE_CONFIG); var d=PresentedDandelion(p);
            d.transform.position=p.transform.position-new Vector3(side*.8f,20);
            var view=d.GetComponentInChildren<WindwardDandelionPresentation>(); var anim=view.GetComponent<Animator>();
            var sprites=new HashSet<string>(); var states=new HashSet<string>(); var origin=d.transform.position;
            var camera=p.gameObject.scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Unity.Cinemachine.CinemachineCamera>(true)).Single();
            float correction=0; double rt=Time.realtimeSinceStartupAsDouble;
            try
            {
                Check(d.TryEnter(p.Context.Sensors.Shape),"presented dandelion accepted");
                Check(!d.TryEnter(p.Context.Sensors.Shape),"presentation duplicate rejected");
                string expected=side==0?"pugy-boomUp":side>0?"pugy-boomRight":"pugy-boom";
                bool saw=false;
                for(int i=0;i<50;i++)
                {
                    await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
                    var sprite=view.GetComponent<SpriteRenderer>().sprite; if(sprite!=null) sprites.Add(sprite.name);
                    saw|=anim.GetCurrentAnimatorStateInfo(0).IsName(expected);
                    correction=Mathf.Max(correction,camera.State.PositionCorrection.magnitude);
                    Check(d.transform.position==origin,"original animation cannot move trigger root");
                }
                Check(saw && sprites.Count>1,"original directional clip and sprite sequence "+expected);
                Check(view.AcceptedCount==1 && view.ImpulseCount==1 && view.LastImpulse==(side==0?new Vector3(0,.5f):new Vector3(side*.5f,0)),"one source-signed CM3 impulse");
                Check(correction>0,"CM3 listener actually receives impulse");
                Evidence.Add("OBS dandelion presentation side="+side+" sprites="+string.Join(",",sprites)+" cameraCorrection="+correction+" elapsed="+(Time.realtimeSinceStartupAsDouble-rt));
            }
            finally { d.gameObject.SetActive(false); await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField); }
        }
        private static async UniTask DandelionPresentationComponentLife()
        {
            var p=await Enter(S3_PROBE_SCENE,S3_PROBE_CONFIG); var d=PresentedDandelion(p);
            var session=p.GetComponent<WindwardFlagActor>().Session;
            var view=d.GetComponentInChildren<WindwardDandelionPresentation>(); var anim=view.GetComponent<Animator>();
            var field=Field(session,p,-1,true);
            try
            {
                field.transform.position=d.transform.position;
                field.GetComponent<BoxCollider2D>().size=Vector2.one*2;
                Physics2D.SyncTransforms();
                await Wait(()=>d.InWind && anim.GetCurrentAnimatorStateInfo(0).IsName("pugy-disIdle"),"negative wind hides original visual");
                Check(view.transform.localScale.x==-1,"negative wind flips visual only");
                d.enabled=false;
                await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
                await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
                Check(!anim.GetBool("isDis") && view.transform.localScale==Vector3.one,"component disable clears stale wind presentation");
                field.Expire(); d.enabled=true;
                await Wait(()=>d.LaunchEnabled && anim.GetCurrentAnimatorStateInfo(0).IsName("pugy-idle"),"component reenable without wind restores idle");
                Check(d.TryEnter(p.Context.Sensors.Shape),"component reenable accepts new launch");
                Check(view.AcceptedCount==1 && view.ImpulseCount==1,"component cycle retains single subscription");
            }
            finally { if(field!=null) field.Expire(); d.gameObject.SetActive(false); await Leave(p,session.SelfField); }
        }

        private static async UniTask DandelionPresentationLife()
        {
            var p=await Enter(S3_PROBE_SCENE,S3_PROBE_CONFIG); var d=PresentedDandelion(p);
            var view=d.GetComponentInChildren<WindwardDandelionPresentation>(); var anim=view.GetComponent<Animator>();
            var child=new GameObject("DandelionSecondPlayerCollider"); child.transform.SetParent(p.transform,false);
            var second=child.AddComponent<BoxCollider2D>(); second.isTrigger=true;
            try
            {
                Check(d.TryEnter(p.Context.Sensors.Shape),"multi first accepted");
                Check(!d.TryEnter(second),"multi second collider not new entry");
                d.Exit(p.Context.Sensors.Shape);
                Check(!d.TryEnter(p.Context.Sensors.Shape) && view.AcceptedCount==1,"partial exit retains contact");
                d.Exit(p.Context.Sensors.Shape); second.enabled=false;
                Check(d.TryEnter(p.Context.Sensors.Shape) && view.AcceptedCount==2,"disabled final collider pruned");
                await UniTask.Delay(40);
                Time.timeScale=0; await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
                float phase=anim.GetCurrentAnimatorStateInfo(0).normalizedTime;
                await UniTask.Delay(180,ignoreTimeScale:true);
                Check(Mathf.Abs(anim.GetCurrentAnimatorStateInfo(0).normalizedTime-phase)<.001f,"pause freezes original animation");
                Time.timeScale=1;
                d.gameObject.SetActive(false);
                await Wait(()=>!p.GetComponent<PlayerLaunchTarget2D>().IsLaunching && !p.Context.VerticalMotion.HasFlightPolicy,"disable clears hold and tail");
                d.gameObject.SetActive(true); await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                Check(d.TryEnter(p.Context.Sensors.Shape) && view.AcceptedCount==3 && view.ImpulseCount==3,"reenable accepts once without duplicate subscription");
                UnityEngine.Object.Destroy(d.gameObject);
                await Wait(()=>!p.Context.VerticalMotion.HasFlightPolicy,"destroy clears active owner policy");
            }
            finally { Time.timeScale=1; if(child!=null) child.SetActive(false); if(d!=null) d.gameObject.SetActive(false); await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField); }
        }
    }
}
