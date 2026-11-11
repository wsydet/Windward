using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Game.Module;
using Game.Player;
using Game.WindwardPlayer;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using InputKey = UnityEngine.InputSystem.Key;

namespace Game.WindwardFlow.Editor
{
    public static partial class WindwardProgressionAcceptance
    {
        private static bool _persistenceBusy;
        private static int _persistenceRound;
        private static readonly List<object> Lifecycle=new();
        private static void Verify(bool condition,string label)
        {
            var flow=WindwardFlowModule.IsValid?WindwardFlowModule.Instance:null;
            var progress=flow?.ReadRoomAbilityProgress();
            Lifecycle.Add(new{label,passed=condition,time=Time.realtimeSinceStartupAsDouble,
                runId=flow?.RunId,phase=flow?.Clock.Phase.ToString(),owned=progress?.Owned,events=progress?.Events,
                lastSaveSucceeded=flow?.LastSaveSucceeded,lastError=flow?.LastError});Require(condition,label);
        }
        private static bool OwnsWave(WindwardAbilityRun progress) => progress!=null&&progress.Owned.Contains(WindwardAbilityPlan.FlagWave)&&progress.Events.Contains("fixture-wave-contact");
        private static async UniTask WaitFor(Func<bool> ready,string label,double seconds=30)
        {
            double end=Time.realtimeSinceStartupAsDouble+seconds;
            while(!ready())
            {
                if(!EditorApplication.isPlaying||!SessionState.GetBool(Key,false))throw new OperationCanceledException("试玩已退出："+label);
                if(Time.realtimeSinceStartupAsDouble>end){Observe(label+" timeout");throw new TimeoutException(label);}
                await UniTask.Yield();
            }
        }
        private static void CurrentInput(params InputKey[] keys)
        {
            var current=Game.Input.GameInputModule.Instance.Service.GetChannel("gameplay").GetAction("Direction").actionMap.asset;
            if(_actions!=current)
            {
                if(_actions!=null)_actions.devices=_devices==null?null:new UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>(_devices);
                _actions=current;_devices=current.devices?.ToArray();
            }
            _actions.devices=new InputDevice[]{_keyboard};InputSystem.QueueStateEvent(_keyboard,new KeyboardState(keys));
        }
        private static async UniTask FlagInput()
        {CurrentInput(InputKey.J);await UniTask.Delay(TimeSpan.FromSeconds(.3));CurrentInput();await UniTask.Delay(TimeSpan.FromSeconds(.7));}
        private static void Observe(string label)
        {
            var player=PlayerModule.Instance.Controller;
            if(player?.Context==null){Lifecycle.Add(new{label,kind="no live player",phase=WindwardFlowModule.Instance.Clock.Phase.ToString()});return;}
            var chapter=player.gameObject.scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<WindwardRoomChapterParticipant>()).SingleOrDefault();
            var shapes=Enumerable.Range(0,UnityEngine.SceneManagement.SceneManager.sceneCount)
                .SelectMany(i=>UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).GetRootGameObjects())
                .SelectMany(g=>g.GetComponentsInChildren<BoxCollider2D>()).Where(c=>c.name.StartsWith("__RuntimeAbilityGate_"))
                .Select(c=>new{c.name,c.enabled,x=c.transform.position.x}).ToArray();
            var direction=Game.Input.GameInputModule.Instance.Service.GetChannel("gameplay").GetAction("Direction").ReadValue<Vector2>();
            Lifecycle.Add(new{label,kind="movement observation",x=player.Context.Motor.Position.x,y=player.Context.Motor.Position.y,
                vx=player.Context.Motor.Velocity.x,state=player.CurrentStateId,timeScale=Time.timeScale,
                directionX=direction.x,directionY=direction.y,
                currentRoom=chapter?.CurrentRoom,checkpointRoom=chapter?.CheckpointRoom,lastError=chapter?.LastError,lastDenial=chapter?.LastAbilityDenial,
                expected=chapter?.ExpectedAllowedAbilities,actual=chapter?.ActualAllowedAbilities,gates=shapes});
        }
        private static async UniTask MoveRightTo(string room,string label)
        {
            double end=Time.realtimeSinceStartupAsDouble+25,next=0;
            try
            {
                while(true)
                {
                    var player=PlayerModule.Instance.Controller;
                    var chapter=player.gameObject.scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<WindwardRoomChapterParticipant>()).Single();
                    if(player.Context.Motor.Position.x>63&&chapter.CurrentRoom==room)return;
                    CurrentInput(InputKey.D);
                    if(Time.realtimeSinceStartupAsDouble>=next){Observe(label);next=Time.realtimeSinceStartupAsDouble+.25;}
                    if(Time.realtimeSinceStartupAsDouble>end)throw new TimeoutException(label);
                    await UniTask.Yield();
                }
            }
            finally{CurrentInput();}
        }
        private static async UniTaskVoid RunPersistence()
        {
            try
            {
                var flow=WindwardFlowModule.Instance;var level=AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root+"/A/DefaultTrials/Adjacent_Ready_Level.asset"));
                string runId=flow.RunId;var data=PlayerDataModule.Instance;
                if(_persistenceRound==0)
                {
                    var previous=await flow.ReadAsync();
                    Verify(previous.Project.schemaVersion==3&&previous.Project.roomAbilities.owned.Length==0&&OwnsWave(flow.ReadRoomAbilityProgress()),"live unlock differs from last successful empty disk record");
                    var priorRequests=data.GetUnacknowledgedSaveResults().Select(result=>result.Context.RequestId).ToHashSet();
                    var ticket=data.BeginDrain();
                    try{await data.DrainAsync(ticket);Verify(!await flow.SaveAsync()&&!flow.LastSaveSucceeded&&OwnsWave(flow.ReadRoomAbilityProgress()),"rejected save keeps live unlock and reports failure");}
                    finally{Verify(data.ResumeRequests(ticket),"resume storage through the public drain ticket");}
                    var unchanged=await flow.ReadAsync();
                    Verify(unchanged.RunId==runId&&unchanged.Project.roomAbilities.owned.Length==0&&unchanged.Project.roomAbilities.events.Length==0,"failed save preserves last successful disk unlock set");
                    var injected=data.GetUnacknowledgedSaveResults().Where(result=>!priorRequests.Contains(result.Context.RequestId)&&result.SaveStatus==Game.PlayerData.SaveStatus.Draining).ToArray();
                    Verify(injected.Length==1,"identify only the deliberately rejected save request");
                    var blocked=await PlayerModule.Instance.ExitToMenuAsync(Ember.Core.GameLauncher.Instance.Fsm,null,Ember.Core.GameLauncher.CurrentLifetime.Cancellation);
                    Verify(blocked.Status==PlayerExitStatus.DrainFailed&&flow.Active!=null,"original exit refuses unresolved rejected save and preserves live ownership");
                    Lifecycle.Add(new{label="handled injected rejection before deliberate abandonment",exitStatus=blocked.Status.ToString(),requestIds=injected.Select(result=>result.Context.RequestId).ToArray(),statuses=injected.Select(result=>result.SaveStatus.ToString()).ToArray()});
                    data.AcknowledgeResults(injected.Select(result=>result.Context.RequestId).ToArray());
                    // Explicit abandonment inside this isolated test; no save-and-return call can accidentally commit the new unlock.
                    var exit=await PlayerModule.Instance.ExitToMenuAsync(Ember.Core.GameLauncher.Instance.Fsm,null,Ember.Core.GameLauncher.CurrentLifetime.Cancellation);
                    Verify(exit.Status==PlayerExitStatus.Completed&&flow.Active==null,"abandon unsaved isolated session to Main: "+exit.Status);
                    Verify(await flow.ContinueAsync(level),"continue last successful empty checkpoint");
                    await WaitFor(()=>flow.Active!=null&&!flow.IsTransitioning&&PlayerModule.Instance.Controller.IsRunning,"empty continue readiness");
                    Verify(flow.RunId==runId&&flow.ReadRoomAbilityProgress().Owned.Length==0&&flow.ReadRoomAbilityProgress().Events.Length==0,"disk restore overrides retained unsaved in-memory unlock");
                    _persistenceRound=1;_start=_wait=_sample=-1;_navigationHolding=false;_navigationEnd=_navigationSettle=0;_persistenceBusy=false;
                    return; // Repeat actual A-X-B input/contact/return to earn the unlock again.
                }
                var stale=flow.ReadProgressSnapshot();var draft=flow.ReadProgressSnapshot();
                draft.Progress.roomAbilities.owned=Array.Empty<string>();draft.Progress.roomAbilities.events=Array.Empty<string>();
                Verify(flow.TryCommitProgress(draft,out string error)&&OwnsWave(flow.ReadRoomAbilityProgress())&&flow.ReadProgressSnapshot().Progress.roomAbilities.owned.Contains(WindwardAbilityPlan.FlagWave),"ordinary product edit cannot remove authoritative unlocks: "+error);
                Verify(!flow.TryCommitProgress(stale,out _),"stale product revision cannot overwrite the updated state");
                Verify(await flow.SaveAsync(),"successful retry commits earned unlock through original checkpoint service");
                var saved=await flow.ReadAsync();
                Verify(saved.RunId==runId&&saved.Project.schemaVersion==3&&OwnsWave(saved.Project.roomAbilities.Restore(saved.RunId)),"disk round trip contains exact ability/event state");
                string a=AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root+"/A/Room.asset")).RoomId;
                string b=AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root+"/B/Room.asset")).RoomId;
                await MoveRightTo(b,"high room before death");await UniTask.Delay(TimeSpan.FromSeconds(.5));
                Verify(PlayerModule.Instance.Controller.GetComponent<WindwardFlagActor>().Session.WaveUnlocked,"death setup actually reaches qualified B");
                var life=flow.Active;int recoveries=life.CompletedRecoveries;int deaths=flow.Clock.Deaths;
                PlayerModule.Instance.Controller.Context.Health.Restore(0); // Public runtime health depletion, not a claim of trap-collision validation.
                await WaitFor(()=>life.CompletedRecoveries>recoveries&&!life.IsDying&&!life.IsRebirthing&&PlayerModule.Instance.Controller.IsRunning,"complete death recovery",30);
                Verify(flow.Clock.Deaths==deaths+1&&OwnsWave(flow.ReadRoomAbilityProgress())&&!PlayerModule.Instance.Controller.GetComponent<WindwardFlagActor>().Session.WaveUnlocked,"death retains U/event while respawn room applies local whitelist");
                var recovered=PlayerModule.Instance.Controller.gameObject.scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<WindwardRoomChapterParticipant>()).Single();
                var start=AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root+"/A/Room.asset")).DefaultSpawn;
                Verify(recovered.CurrentRoom==a&&recovered.CheckpointRoom==a&&Mathf.Abs(PlayerModule.Instance.Controller.Context.Motor.Position.x-start.x)<.2f,"default checkpoint identity restores physical A and its room policy after death in B");
                var beforeExit=flow.ReadProgressSnapshot();
                Verify(await flow.SaveAndReturnAsync()&&flow.Active==null,"save unlock and return through product transaction");
                Verify(await flow.ContinueAsync(level),"continue successful unlock checkpoint");
                await WaitFor(()=>flow.Active!=null&&!flow.IsTransitioning&&PlayerModule.Instance.Controller.IsRunning,"unlocked continue readiness");
                Verify(flow.RunId==runId&&OwnsWave(flow.ReadRoomAbilityProgress())&&!flow.TryCommitProgress(beforeExit,out _),"continued session restores run and rejects prior-session drafts");
                var restoredFlag=PlayerModule.Instance.Controller.GetComponent<WindwardFlagActor>().Session;
                await FlagInput();Verify(!restoredFlag.WaveUnlocked&&restoredFlag.GeneratedCount==0,"continued A rejects actual flag input despite owned unlock");
                await MoveRightTo(b,"continued high exit actual traversal");await UniTask.Delay(TimeSpan.FromSeconds(.5));
                var chapter=PlayerModule.Instance.Controller.gameObject.scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<WindwardRoomChapterParticipant>()).Single();
                await FlagInput();Verify(restoredFlag.WaveUnlocked&&restoredFlag.GeneratedCount==1&&chapter.UnlockCommits==0,"saved event opens high exit and actual flag without duplicate contact grant");
                Verify(await flow.SaveAndReturnAsync(),"return before isolated new-run replacement");
                Verify(flow.RequestRestartConfirmation(),"open existing restart confirmation");
                Verify(await flow.RestartConfirmedAsync(level),"existing atomic restart creates a new isolated run");
                await WaitFor(()=>flow.Active!=null&&!flow.IsTransitioning&&PlayerModule.Instance.Controller.IsRunning,"new run readiness");
                var fresh=await flow.ReadAsync();
                Verify(flow.RunId!=runId&&fresh.RunId==flow.RunId&&fresh.Project.roomAbilities.owned.Length==0&&fresh.Project.roomAbilities.events.Length==0,"new run clears only current unlock progress with new RunId");
                Verify(!PlayerModule.Instance.Controller.GetComponent<WindwardFlagActor>().Session.WaveUnlocked,"new run local room remains restricted");
                Verify(await flow.SaveAndReturnAsync(),"leave final isolated new-run record and Main cleanly");
                Finish(true,null);
            }
            catch(Exception error){Finish(false,error.ToString());}
        }
    }
}
