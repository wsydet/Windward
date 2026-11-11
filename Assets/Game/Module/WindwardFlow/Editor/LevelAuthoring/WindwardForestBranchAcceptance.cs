using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.Camera;
using Ember.LevelAuthoring.Editor;
using Game.Player;
using Game.Player.Editor;
using Game.WindwardPlayer;
using Game.WindwardStickers;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Game.WindwardFlow.Editor
{
    /// <summary>明确授权的四节点观察器；正式入口、真实输入和保存继续，不修改运行位置/能力/机关/相机。</summary>
    [InitializeOnLoad]
    public static class WindwardForestBranchAcceptance
    {
        private const string Key="Windward.ForestBranch.Tests";
        public static readonly string[] States=new[]{"FirstStep","BrokenRoad","BrokenRoad_Top","JumpMushroom","JumpMushroom_Bottom","MushroomForest"}.SelectMany(p=>new[]{"_Locked","_Ready","_Spent"}.Select(s=>p+"_Single"+s)).ToArray();
        private static readonly string[] Allowed=States.Concat(new[]{"F-B","B-J","J-M","J-Death","M-Death","J-Launch","M-Follow","Pickup-10","Pickup-5","CP-J-1","CP-J-2","CP-J-3","CP-M-1","CP-M-2","Cancel"}).ToArray();
        private static readonly List<object> Frames=new(),Launches=new();
        private static readonly List<(WindwardMushroom source,Action<PlayerLaunchTarget2D> callback)> Subscriptions=new();
        private static Keyboard _keyboard;private static InputActionAsset _actions;private static InputDevice[] _previous;
        private static bool _observing,_reloadDone,_duplicateRejected,_recovered;
        private static string _failure,_reloadError,_phase,_initialPlayer,_initialRun,_storage;
        private static double _at,_phaseAt,_sampleAt;
        private static int _generated,_crossings,_recoveries,_loads,_unloads,_mismatch,_maxPlayers,_launchCount;
        private static float _cameraMin,_cameraMax;
        private static WindwardRoomChapterParticipant _chapter;private static WindwardRoomPresentation _presentation;
        [Serializable]private sealed class CaseList{public string[] cases;}
        private static string Output=>SessionState.GetString(Key+".Output","");
        private static string[] Cases=>JsonUtility.FromJson<CaseList>(SessionState.GetString(Key+".Cases","{}"))?.cases;
        static WindwardForestBranchAcceptance()=>EditorApplication.update+=Tick;
        public static string Start(string[] cases)
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||EmberLevelTrialSession.Active||!string.IsNullOrEmpty(SessionState.GetString(Key,"")))throw new InvalidOperationException("已有试玩/观察器。");
            if(cases==null||cases.Length==0||cases.Any(c=>!Allowed.Contains(c)))throw new ArgumentException("需显式选择已声明用例。");
            var output=WindwardForestBranchBuilder.Evidence+"/editor-"+Guid.NewGuid().ToString("N")+"/";Directory.CreateDirectory(output);SessionState.SetString(Key+".Output",output);SessionState.SetString(Key+".Cases",JsonUtility.ToJson(new CaseList{cases=cases}));SessionState.SetString(Key,"0");
            try{Begin(cases[0]);}catch(Exception e){File.WriteAllText(output+"start-failure.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{failure=e.ToString(),playStarted=false},Newtonsoft.Json.Formatting.Indented));SessionState.EraseString(Key);throw;}return output;
        }
        private static string LevelName(string name)=>States.Contains(name)?name:name switch{
            "F-B" or "Cancel"=>"FirstStep_Adjacent_Ready","B-J"=>"BrokenRoad_Top_Adjacent_Ready","J-M"=>"JumpMushroom_Adjacent_Ready",
            "J-Death" or "J-Launch" or "Pickup-10" or "CP-J-1" or "CP-J-2" or "CP-J-3"=>"JumpMushroom_Single_Ready",_=>"MushroomForest_Single_Ready"};
        private static string Checkpoint(string name)=>name switch{
            "CP-J-1"=>"forest/75565365/6271823670815076622/checkpoint-9025530827235013759","CP-J-2"=>"forest/172335416/checkpoint-9025530827235013759","CP-J-3"=>"forest/1486690034/checkpoint-9025530827235013759",
            "CP-M-1"=>"forest/7665112017050687200/4419733978027437411/checkpoint-9025530827235013759","CP-M-2"=>"forest/315962002/checkpoint-9025530827235013759",_=>null};
        private static void Begin(string name)
        {
            _observing=_reloadDone=_duplicateRejected=_recovered=false;_failure=_reloadError=_phase=null;Frames.Clear();Launches.Clear();
            _generated=_crossings=_recoveries=_loads=_unloads=_mismatch=_maxPlayers=_launchCount=0;_initialPlayer=_initialRun=_storage=null;_cameraMin=float.PositiveInfinity;_cameraMax=float.NegativeInfinity;
            SessionState.SetBool(Key+".Stopping",false);SessionState.SetString(Key+".Since",EditorApplication.timeSinceStartup.ToString("R",System.Globalization.CultureInfo.InvariantCulture));
            var level=AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardForestBranchBuilder.Root+"/"+LevelName(name)+"_Level.asset"));var descriptor=WindwardLevelAuthoringAdapter.Instance.Discover().Single(d=>d.configuration==level);
            var point=name switch{"J-Launch"=>new Vector2(33.5f,26.66f),"Pickup-10"=>new Vector2(24.25f,36.66f),"Pickup-5"=>new Vector2(94,33.66f),_=>level.PlayerConfig.Spawn};
            if(name.StartsWith("CP-"))EmberLevelTrialSession.Start(descriptor,EmberLevelStartMode.Checkpoint,Vector2.zero,Checkpoint(name));else EmberLevelTrialSession.Start(descriptor,EmberLevelStartMode.Position,point);
        }
        private static void RestrictInput()
        {
            if(_keyboard!=null)return;_actions=Game.Input.GameInputModule.Instance.Service.GetChannel("gameplay").GetAction("Direction").actionMap.asset;_previous=_actions.devices?.ToArray();_keyboard=InputSystem.AddDevice<Keyboard>("ForestBranchInput");_actions.devices=new InputDevice[]{_keyboard};
        }
        private static void ReleaseInput()
        {if(_actions!=null)_actions.devices=_previous==null?null:new UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>(_previous);if(_keyboard!=null&&_keyboard.added)InputSystem.RemoveDevice(_keyboard);_keyboard=null;_actions=null;_previous=null;}
        private static void ReleaseMushrooms(){foreach(var sub in Subscriptions)if(sub.source!=null)sub.source.Launched-=sub.callback;Subscriptions.Clear();}
        private static void ObserveMushrooms()
        {
            ReleaseMushrooms();foreach(var mushroom in UnityEngine.Object.FindObjectsByType<WindwardMushroom>())
            {var source=mushroom;Action<PlayerLaunchTarget2D> callback=target=>{_launchCount++;Launches.Add(new{elapsed=EditorApplication.timeSinceStartup-_at,source=source.name,target=target.name});};source.Launched+=callback;Subscriptions.Add((source,callback));}
        }
        private static void Phase(string value,double now){_phase=value;_phaseAt=now;}
        private static string ExpectedCamera(string room)=>room switch{"wwr-forest-0af5b60b7abb823f"=>"forest/6271823672192556911/","wwr-forest-c91a320f94ea770a"=>"forest/518576824/","wwr-forest-ddcf6fc698203d14"=>"forest/75565365/",_=>"forest/7665112017050687200/"};
        private static int ExpectedSingle(WindwardLevel level)
        {var ids=new HashSet<string>{level.RoomTrial.startRoom};var queue=new Queue<string>(ids);while(queue.Count>0)foreach(var id in level.RoomTrial.graph.Room(queue.Dequeue()).RequiredRoomIds)if(ids.Add(id))queue.Enqueue(id);return ids.Count;}
        private static void Tick()
        {
            string cursor=SessionState.GetString(Key,"");if(string.IsNullOrEmpty(cursor))return;int index=int.Parse(cursor);string name=Cases[index];double now=EditorApplication.timeSinceStartup;
            try
            {
                if(SessionState.GetBool(Key+".Stopping",false))
                {
                    if(EditorApplication.isPlayingOrWillChangePlaymode||EmberLevelTrialSession.Active||WindwardLevelAuthoringAdapter.Instance.IsCleaning)return;
                    File.WriteAllText(Output+name+"-cleanup.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{play=false,trial=false,cleaning=false,EmberLevelTrialSession.LastError,scenes=Enumerable.Range(0,UnityEngine.SceneManagement.SceneManager.sceneCount).Select(i=>{var s=UnityEngine.SceneManagement.SceneManager.GetSceneAt(i);return new{s.path,s.isDirty};}).ToArray()},Newtonsoft.Json.Formatting.Indented));
                    if(++index==Cases.Length){File.WriteAllText(Output+"complete.json",JsonUtility.ToJson(new CaseList{cases=Cases}));SessionState.EraseString(Key);return;}SessionState.SetString(Key,index.ToString());try{Begin(Cases[index]);}catch(Exception nextError){_failure=nextError.ToString();Finish(Cases[index],false);}return;
                }
                if(name=="Cancel"&&EditorApplication.isPlaying&&UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>()!=null&&!WindwardLevelAuthoringAdapter.Instance.TrialReady){File.WriteAllText(Output+name+".json","{\"cancelBeforeReady\":true}");Stop();return;}
                if(!WindwardLevelAuthoringAdapter.Instance.TrialReady)
                {double since=double.Parse(SessionState.GetString(Key+".Since","0"),System.Globalization.CultureInfo.InvariantCulture);if(now-since>55)throw new TimeoutException("正式入口超时："+EmberLevelTrialSession.Status);return;}
                var flow=WindwardFlowModule.Instance;var player=PlayerModule.Instance.Controller;var life=flow.Active;var flag=player.GetComponent<WindwardFlagActor>().Session;var p=player.Context.Motor.Position;bool ground=player.Context.JumpWindow.HasGroundSupport;
                if(!_observing)
                {
                    _observing=true;_at=now;_sampleAt=0;RestrictInput();ObserveMushrooms();_initialPlayer=player.GetEntityId().ToString();_initialRun=flow.RunId;_storage=PlayerDevelopmentEnvironment.StorageRoot;
                    _chapter=UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();_presentation=UnityEngine.Object.FindAnyObjectByType<WindwardRoomPresentation>();
                    Phase(States.Contains(name)?"ability":name.StartsWith("CP-")?"checkpoint":name.StartsWith("Pickup-")?"pickup":name=="F-B"?"forward":name=="B-J"?"up":name=="J-M"?"to-follow":name.EndsWith("Death")?"fall":name=="J-Launch"?"launch-jump":"follow-approach",now);
                }
                if(_chapter==null)_chapter=UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();if(_presentation==null)_presentation=UnityEngine.Object.FindAnyObjectByType<WindwardRoomPresentation>();
                _generated=Math.Max(_generated,flag.GeneratedCount);_crossings=Math.Max(_crossings,_chapter.Crossings);_recoveries=Math.Max(_recoveries,life.CompletedRecoveries);_loads=Math.Max(_loads,_chapter.LoadCount);_unloads=Math.Max(_unloads,_chapter.UnloadCount);
                var camera=EmberCameraManager.Instance.MainCamera;bool follows=_presentation.Current!=null&&_presentation.Current.Camera.Follow==player.transform;
                if(_phase=="follow-rise"&&_launchCount>0&&!life.IsDying&&!life.IsRebirthing){_cameraMin=Mathf.Min(_cameraMin,camera.transform.position.y);_cameraMax=Mathf.Max(_cameraMax,camera.transform.position.y);}
                if(now>=_sampleAt)
                {
                    _sampleAt=now+.025;int players=UnityEngine.Object.FindObjectsByType<PlayerController>().Length;_maxPlayers=Math.Max(_maxPlayers,players);
                    if(!life.IsDying&&!life.IsRebirthing&&(_presentation.Current==null||!_presentation.Current.SourceId.StartsWith(ExpectedCamera(_chapter.CurrentRoom),StringComparison.Ordinal)))_mismatch++;
                    Frames.Add(new{elapsed=now-_at,phase=_phase,x=p.x,y=p.y,vx=player.Context.Motor.Velocity.x,vy=player.Context.Motor.Velocity.y,ground,room=_chapter.CurrentRoom,checkpointRoom=_chapter.CheckpointRoom,loaded=_chapter.LoadedRoomIds,_chapter.Crossings,_chapter.LoadCount,_chapter.UnloadCount,error=_chapter.LastError,camera=_presentation.Current?.SourceId,cameraY=camera.transform.position.y,followsPlayer=follows,_presentation.MusicStarts,player=player.GetEntityId().ToString(),players,run=flow.RunId,checkpoint=life.Recovery.Checkpoint?.CheckpointId,life.IsDying,life.IsRebirthing,life.CompletedRecoveries,life.DeathImpulses,health=player.Context.Health.Current,flag.WaveUnlocked,flag.RemainingUses,flag.CanWave,flag.GeneratedCount,launches=_launchCount,wall=player.Context.ContactWall,state=player.CurrentStateId});
                }
                if(_chapter.LastError!=null)throw new InvalidOperationException(_chapter.LastError);
                var keys=Array.Empty<UnityEngine.InputSystem.Key>();double t=now-_phaseAt;
                if(_phase=="ability")
                {if(t>.15&&t<.3)keys=new[]{UnityEngine.InputSystem.Key.J};if(t>2.2){var room=flow.Level.RoomTrial.graph.Room(flow.Level.RoomTrial.startRoom);Finish(name,flag.WaveUnlocked==!name.EndsWith("Locked")&&(_generated>0)==name.EndsWith("Ready")&&ground&&room.ConnectionBoundary.Contains(p)&&_chapter.LoadedRoomIds.Length==ExpectedSingle(flow.Level));return;}}
                else if(_phase=="forward"){keys=new[]{UnityEngine.InputSystem.Key.D};if(p.x>=23.3f)Phase("settle-target",now);}
                else if(_phase=="settle-target"){if(t>.8)Phase("back",now);}
                else if(_phase=="back"){keys=new[]{UnityEngine.InputSystem.Key.A};if(p.x<=17.5f)Phase("settle-source",now);}
                else if(_phase=="settle-source"){if(t>.8){Finish(name,_crossings>=2);return;}}
                else if(_phase=="up")
                {
                    keys=t%.55<.16?new[]{UnityEngine.InputSystem.Key.A,UnityEngine.InputSystem.Key.Space}:new[]{UnityEngine.InputSystem.Key.A};
                    if(t>1.2&&flag.CanWave&&_generated==0)keys=new[]{UnityEngine.InputSystem.Key.A,UnityEngine.InputSystem.Key.J,UnityEngine.InputSystem.Key.Space};
                    if(_chapter.CurrentRoom=="wwr-forest-ddcf6fc698203d14"&&ground&&p.y>22.5f)Phase("up-settle",now);
                }
                else if(_phase=="up-settle")
                {if(p.x<25.4f)keys=new[]{UnityEngine.InputSystem.Key.D};if(t>.7&&ground)Phase("down-left",now);}
                else if(_phase=="down-left")
                {keys=new[]{UnityEngine.InputSystem.Key.A};if(_chapter.CurrentRoom=="wwr-forest-c91a320f94ea770a"&&ground){Finish(name,_crossings>=2);return;}if(p.x<=23.7f&&ground&&p.y<23)Phase("down-right",now);}
                else if(_phase=="down-right")
                {keys=p.x<26?new[]{UnityEngine.InputSystem.Key.D}:Array.Empty<UnityEngine.InputSystem.Key>();if(_chapter.CurrentRoom=="wwr-forest-c91a320f94ea770a"&&ground){Finish(name,_crossings>=2);return;}}
                else if(_phase=="to-follow")
                {if(p.x<69.3f)keys=new[]{UnityEngine.InputSystem.Key.D};if(p.x>=69.3f&&ground&&_chapter.CheckpointRoom=="wwr-forest-9ce2e49aa8757c03")Phase("follow-settle",now);}
                else if(_phase=="follow-settle"){if(t>.8)Phase("return-jump",now);}
                else if(_phase=="return-jump")
                {keys=new[]{UnityEngine.InputSystem.Key.A,UnityEngine.InputSystem.Key.Space};if(p.x<=66.5f&&!ground)Phase("return-wave",now);}
                else if(_phase=="return-wave")
                {keys=t<.1?new[]{UnityEngine.InputSystem.Key.D,UnityEngine.InputSystem.Key.J,UnityEngine.InputSystem.Key.Space}:new[]{UnityEngine.InputSystem.Key.A,UnityEngine.InputSystem.Key.Space};if(t>.4)Phase("return-fly",now);}
                else if(_phase=="return-fly")
                {keys=p.x>64.5f?new[]{UnityEngine.InputSystem.Key.A,UnityEngine.InputSystem.Key.Space}:Array.Empty<UnityEngine.InputSystem.Key>();if(ground&&p.x<65)Phase("return-ledge",now);}
                else if(_phase=="return-ledge")
                {keys=t%.85<.25?new[]{UnityEngine.InputSystem.Key.A,UnityEngine.InputSystem.Key.Space}:new[]{UnityEngine.InputSystem.Key.A};if(_chapter.CurrentRoom=="wwr-forest-ddcf6fc698203d14"&&p.x<58.5f&&ground){Finish(name,_crossings>=2&&_unloads>=2&&_loads>=6);return;}}
                else if(_phase=="fall")
                {if(t>.3){if(name=="J-Death"&&p.x>45.5f)keys=t%.8<.2?new[]{UnityEngine.InputSystem.Key.A,UnityEngine.InputSystem.Key.Space}:new[]{UnityEngine.InputSystem.Key.A};if(name=="M-Death"&&p.x<74)keys=new[]{UnityEngine.InputSystem.Key.D};}if(life.IsDying)Phase("recover",now);}
                else if(_phase=="recover")
                {if(life.CompletedRecoveries>0&&!life.IsDying&&!life.IsRebirthing&&ground){_recovered=true;ReleaseInput();ReleaseMushrooms();Phase("reload",now);Reload(flow.Level).Forget();return;}}
                else if(_phase=="checkpoint")
                {if(t>.6&&ground&&life.Recovery.Checkpoint?.CheckpointId==Checkpoint(name)){ReleaseInput();ReleaseMushrooms();Phase("reload",now);Reload(flow.Level).Forget();return;}}
                else if(_phase=="pickup")
                {if(t<.4)keys=name=="Pickup-10"?new[]{UnityEngine.InputSystem.Key.Space}:new[]{UnityEngine.InputSystem.Key.D};var pickup=UnityEngine.Object.FindObjectsByType<WindwardStickerPickup>().Single(c=>c.PickupId==(name=="Pickup-10"?"forest-sticker-10":"forest-sticker-5"));if(pickup.Collected&&pickup.LastSaveSucceeded&&!pickup.Saving){_duplicateRejected=!pickup.TryCollect(life)&&pickup.Commits==1;ReleaseInput();ReleaseMushrooms();Phase("reload",now);Reload(flow.Level).Forget();return;}}
                else if(_phase=="reload"){if(_reloadError!=null)throw new InvalidOperationException(_reloadError);if(_reloadDone){RestrictInput();Phase("after-reload",now);}}
                else if(_phase=="after-reload")
                {
                    if(!name.StartsWith("Pickup-")&&t<.1)keys=new[]{UnityEngine.InputSystem.Key.D};
                    if(t>.7){bool passed=(_recovered||name.StartsWith("CP-")&&life.Recovery.Checkpoint?.CheckpointId==Checkpoint(name))&&ground&&flow.RunId==_initialRun;
                        if(name.StartsWith("Pickup-")){string id=name=="Pickup-10"?"forest-sticker-10":"forest-sticker-5";var pickup=UnityEngine.Object.FindObjectsByType<WindwardStickerPickup>().Single(c=>c.PickupId==id);var progress=flow.ReadProgressSnapshot().Progress;passed=pickup.Ready&&pickup.Collected&&pickup.Commits==0&&_duplicateRejected&&progress.collectedPickupIds.Count(p=>p==id)==1&&progress.bag.Count(p=>p.instanceId=="pickup:"+id)==1&&flow.RunId==_initialRun;}Finish(name,passed);return;}
                }
                else if(_phase=="launch-jump")
                {keys=t<.22?new[]{UnityEngine.InputSystem.Key.D,UnityEngine.InputSystem.Key.Space}:p.x<35.4f?new[]{UnityEngine.InputSystem.Key.D}:Array.Empty<UnityEngine.InputSystem.Key>();if(_launchCount>0)Phase("launch-land",now);}
                else if(_phase=="launch-land")
                {keys=new[]{UnityEngine.InputSystem.Key.D};if(p.x>=38&&flag.CanWave&&_generated==0)Phase("launch-turn",now);}
                else if(_phase=="launch-turn")
                {keys=t<.08?new[]{UnityEngine.InputSystem.Key.A}:new[]{UnityEngine.InputSystem.Key.A,UnityEngine.InputSystem.Key.J,UnityEngine.InputSystem.Key.Space};if(_generated>0)Phase("launch-finish",now);}
                else if(_phase=="launch-finish")
                {if(p.x<50)keys=new[]{UnityEngine.InputSystem.Key.D};if(t>1&&ground&&p.x>47){Finish(name,_launchCount>0&&!life.IsDying&&life.CompletedRecoveries==0);return;}}
                else if(_phase=="follow-approach")
                {if(p.x<69)keys=new[]{UnityEngine.InputSystem.Key.D};if(p.x>=69&&ground)Phase("follow-jump",now);}
                else if(_phase=="follow-jump")
                {keys=new[]{UnityEngine.InputSystem.Key.D,UnityEngine.InputSystem.Key.Space};if(p.x>=74&&!ground)Phase("follow-wave",now);}
                else if(_phase=="follow-wave")
                {keys=t<.1?new[]{UnityEngine.InputSystem.Key.A,UnityEngine.InputSystem.Key.J,UnityEngine.InputSystem.Key.Space}:new[]{UnityEngine.InputSystem.Key.D,UnityEngine.InputSystem.Key.Space};if(t>.4)Phase("follow-fly",now);}
                else if(_phase=="follow-fly")
                {keys=p.x<78?new[]{UnityEngine.InputSystem.Key.D,UnityEngine.InputSystem.Key.Space}:Array.Empty<UnityEngine.InputSystem.Key>();if(_launchCount>0){_cameraMin=camera.transform.position.y;_cameraMax=_cameraMin;Phase("follow-rise",now);}}
                else if(_phase=="follow-rise")
                {if(t>1&&_cameraMax-_cameraMin>1){Finish(name,_launchCount>0&&follows&&_crossings==0&&life.DeathImpulses==0&&life.CompletedRecoveries==0);return;}}
                if((name=="B-J"||name=="J-M"||name=="J-Launch"||name=="M-Follow")&&(life.IsDying||p.y< -15))throw new InvalidOperationException("连续输入尝试进入原危险区或越界，保留轨迹。");
                if(now-_at>(name.StartsWith("CP-")||name.StartsWith("Pickup-")||name.EndsWith("Death")?35:States.Contains(name)?15:40))throw new TimeoutException(name+" / "+_phase);
                if(_keyboard!=null)InputSystem.QueueStateEvent(_keyboard,new KeyboardState(keys));
            }
            catch(Exception error){_failure=error.ToString();Finish(name,false);}
        }
        private static async UniTaskVoid Reload(WindwardLevel level)
        {try{var flow=WindwardFlowModule.Instance;if(!await flow.RequestReturnAsync())throw new InvalidOperationException(flow.LastError);if(!await flow.ContinueAsync(level))throw new InvalidOperationException(flow.LastError);_chapter=null;_presentation=null;_reloadDone=true;}catch(Exception e){_reloadError=e.ToString();}}
        private static void Finish(string name,bool passed)
        {
            passed&=_mismatch==0&&_maxPlayers==1;
            File.WriteAllText(Output+name+".json",Newtonsoft.Json.JsonConvert.SerializeObject(new{scope="Explicitly authorized four forest candidates",name,passed,failure=_failure??(passed?null:"Assertions failed: "+_phase),phase=_phase,initialPlayer=_initialPlayer,initialRun=_initialRun,storage=_storage,generated=_generated,crossings=_crossings,recoveries=_recoveries,loads=_loads,unloads=_unloads,cameraMismatchSamples=_mismatch,maxPlayers=_maxPlayers,duplicateRejected=_duplicateRejected,launches=_launchCount,cameraSpan=float.IsInfinity(_cameraMin)?0:_cameraMax-_cameraMin,launchEvents=Launches.ToArray(),frames=Frames.ToArray()},Newtonsoft.Json.Formatting.Indented));Stop();
        }
        private static void Stop(){ReleaseInput();ReleaseMushrooms();_observing=false;SessionState.SetBool(Key+".Stopping",true);EmberLevelTrialSession.Stop();}
    }
}
