#if UNITY_EDITOR
using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using Game.Player;
using Game.WindwardStickers;
using UnityEngine;

namespace Game.WindwardFlow
{
    public sealed partial class WindwardS4AcceptanceRunner
    {
        private async UniTask StableFlagActor(PlayerController p)
        {
            await Wait(()=>p.Context.JumpWindow.HasGroundSupport && Mathf.Abs(p.Context.Motor.Velocity.y)<.01f,"S5 initial ground");
            await UniTask.Delay(TimeSpan.FromSeconds(.3),cancellationToken:this.GetCancellationTokenOnDestroy());
            await Wait(()=>p.Context.JumpWindow.HasGroundSupport && !p.Context.Landing.IsActive && !p.Context.Actions.IsActive && !p.Context.DropThrough.IsActive && p.Context.Motor.Velocity.sqrMagnitude<.01f,"S5 stable actor");
        }
        private async UniTask S5PresentationAcceptance()
        {
            bool tail=UnityEditor.SessionState.GetBool("WindwardS5.PresentationTail",false);
            var flow=WindwardFlowModule.Instance;
            var level=UnityEditor.AssetDatabase.LoadAssetAtPath<WindwardLevel>("Assets/Game/Levels/Windward/prologueLevel.asset");
            if(!await flow.StartNewAsync(level))throw new InvalidOperationException(flow.LastError);
            var p=PlayerModule.Instance.Controller;var editor=p.GetComponent<WindwardFlagEditor>();
            Place(p,new Vector2(-18.25f,-6.3f));await StableFlagActor(p);flow.Active.RefreshRegion();
            var view=p.GetComponentInChildren<PlayerAnimationView>();var animator=view.GetComponent<Animator>();var controller=animator.runtimeAnimatorController;
            var music=UnityEngine.Object.FindObjectsByType<AudioSource>().Where(a=>a.isPlaying && a.loop && a.clip!=null).Select(a=>a.clip).ToArray();
            if(tail)
            {
                if(!editor.TryOpen())throw new InvalidOperationException("Tail setup: "+editor.LastError);
                await Wait(()=>editor.PageReady,"tail setup page");
            }
            else
            {
            Check(editor.Motion.putDown.Length==9 && editor.Motion.pickUp.Length==9,"nine existing S1 presentation slices per direction; source ID mapping remains unverified");
            Check(editor.TryOpen(),"begin putdown under owned interaction lock: "+editor.LastError);
            Check(editor.Phase==WindwardFlagEditPhase.PuttingDown && !editor.PageReady && !editor.RequestClose() && !editor.Select("unused"),"putdown gates page, early close and transactions");
            await Wait(()=>editor.PhaseElapsed>.15f,"putdown frame advance");
            await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
            Check(editor.Motion.putDown.Contains(view.Sprite.sprite) && animator.runtimeAnimatorController==controller,"actor renders putdown without replacing approved controller");
            await Wait(()=>editor.PageReady,"flag page after AnimDown threshold");
            Check(editor.Phase==WindwardFlagEditPhase.Opening && !editor.BagVisible && !editor.CursorVisible && editor.FlagY<0,"flag begins below screen with bag and cursor hidden");
            }
            await Wait(()=>editor.BagVisible,"source CanCursor binding activates Bag");
            await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
            _log.Add("Bag sample: time="+editor.PhaseElapsed+"; logicalBag="+editor.BagVisible+"; actualBag="+editor.Presentation.BagShown+"; logicalCursor="+editor.CursorVisible+"; actualCursor="+editor.Presentation.CursorShown);
            Check(!editor.CursorVisible && editor.PhaseElapsed>=1.3333334f && editor.Presentation.BagShown && !editor.Presentation.CursorShown,"serialized Bag appears before Cursor and hint");
            await Wait(()=>editor.ContentReady,"source CanBag binding activates Cursor and hint");
            await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
            Check(editor.PhaseElapsed>=1.8333334f && editor.CursorVisible && Mathf.Abs(editor.FlagY)<.01f && editor.BackgroundAlpha>.999f && editor.Presentation.CursorShown && editor.Presentation.RenderedBackgroundAlpha>.999f && Mathf.Abs(editor.Presentation.RenderedFlagY)<.01f,"complete entry timing and original curve end values");
            ScreenCapture.CaptureScreenshot(_report.Replace(".json",".png"));await UniTask.NextFrame();
            Check(editor.RequestClose() && p.Context.ExternalMotion.IsInteractionLocked,"pickup starts while owning control lock");
            await Wait(()=>editor.PhaseElapsed>.2f,"pickup frames");await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
            Check(editor.Motion.pickUp.Contains(view.Sprite.sprite) && editor.Opened && !editor.BagVisible && !editor.CursorVisible && editor.FlagY<0,"pickup animation and reverse curtain conceal editing controls");
            await Wait(()=>!editor.Opened,"AnimUp control release");
            Check(!p.Context.ExternalMotion.IsInteractionLocked && animator.runtimeAnimatorController==controller && Time.timeScale==1,"normal close releases only owned lock and preserves controller/world time");
            Check(music.Length>0 && music.All(c=>UnityEngine.Object.FindObjectsByType<AudioSource>().Any(a=>a.isPlaying && a.clip==c)),"original editing silence leaves active BGM playing");
            await StableFlagActor(p);Check(editor.TryOpen(),"reopen for interrupted putdown");editor.enabled=false;
            await UniTask.NextFrame();Check(!editor.Opened && !p.Context.ExternalMotion.IsInteractionLocked,"disable during putdown cancels before delayed page can open");editor.enabled=true;
            await StableFlagActor(p);Check(editor.TryOpen(),"reopen for death interruption");await Wait(()=>editor.ContentReady,"second entry ready");Check(editor.RequestClose(),"second pickup");
            var trap=Find<Game.Entity.EntityContactTrap>(p.gameObject.scene);var original=trap.transform.position;
            trap.transform.position=p.Context.Motor.Position;Physics2D.SyncTransforms();
            await Wait(()=>flow.Active.IsDying,"death interrupts pickup");trap.transform.position=original;Physics2D.SyncTransforms();
            await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
            Check(!editor.Opened && !p.Context.ExternalMotion.IsInteractionLocked && p.CurrentStateId=="life.dead","death cancels pickup; editor does not overwrite death presentation or retain input");
            Check(await flow.SaveAndReturnAsync(),"presentation exit retains checkpoint save");
            Check(_errors.Count==0,"no presentation runtime errors");
        }
        private async UniTask ForestPickupAcceptance()
        {
            var flow=WindwardFlowModule.Instance;
            var level=UnityEditor.AssetDatabase.LoadAssetAtPath<WindwardLevel>("Assets/Game/Levels/Windward/forestLevel.asset");
            Check(await flow.StartNewAsync(level),"forest formal entry in isolated slot");
            var p=PlayerModule.Instance.Controller;
            var pickups=p.gameObject.scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<WindwardStickerPickup>(true)).OrderBy(x=>x.PickupId).ToArray();
            Check(pickups.Length==10 && pickups.Select(x=>x.PickupId).Distinct().Count()==10,"ten distinct formal forest instances");
            await Wait(()=>pickups.All(x=>x.Ready),"forest pickup reconcile");
            var catalog=Resources.Load<WindwardStickerCatalog>("Config/WindwardStickers/Content");
            foreach(var pickup in pickups)
            {
                Check(catalog.TryResolve(pickup.PickupId,out var levelId,out var type,out var position) && levelId=="forest" && pickup.transform.position==position && pickup.GetComponent<BoxCollider2D>().size==new Vector2(2,2) && pickup.GetComponent<BoxCollider2D>().isTrigger && pickup.GetComponent<SpriteRenderer>().sprite!=null,
                    pickup.PickupId+" original origin, trigger and sprite wired");
                // Explicit whitebox contact API: this checks each authored identity, not all original physical routes.
                Check(pickup.TryCollect(flow.Active),pickup.PickupId+" grants its authored identity");
                await Wait(()=>!pickup.Saving,pickup.PickupId+" auto-save");
                Check(pickup.LastSaveSucceeded && pickup.Commits==1 && !pickup.GetComponent<Collider2D>().enabled && !pickup.GetComponent<SpriteRenderer>().enabled && flow.ReadProgressSnapshot().Progress.bag.Any(b=>b.instanceId=="pickup:"+pickup.PickupId && b.typeId==type),pickup.PickupId+" saved exact item and hidden");
            }
            var expected=pickups.Select(x=>x.PickupId).OrderBy(x=>x).ToArray();
            var disk=await flow.ReadAsync();
            Check(disk.Project.collectedPickupIds.OrderBy(x=>x).SequenceEqual(expected) && disk.Project.bag.Length==10 && disk.Project.flag.Length==0,"single slot holds all ten actual identities without gifts");
            Check(await flow.SaveAndReturnAsync() && await flow.ContinueAsync(level),"forest scene reload restores collected progress");
            var restored=PlayerModule.Instance.Controller.gameObject.scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<WindwardStickerPickup>(true)).ToArray();
            await Wait(()=>restored.All(x=>x.Ready),"all restored instances ready");
            Check(restored.Length==10 && restored.All(x=>x.Collected && x.Commits==0 && !x.GetComponent<Collider2D>().enabled && !x.GetComponent<SpriteRenderer>().enabled),"all ten restored hidden without granting again");
            Check(await flow.SaveAndReturnAsync(),"forest incremental evidence saved and exited");
            Check(_errors.Count==0,"no forest assembly runtime errors");
        }
    }
}
#endif
