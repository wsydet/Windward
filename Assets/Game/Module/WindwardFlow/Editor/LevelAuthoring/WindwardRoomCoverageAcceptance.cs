using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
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
    /// <summary>显式授权的序章增量观察器；仅真实输入与正式保存/继续，不驱动物理或改运行位置。</summary>
    [InitializeOnLoad]
    public static class WindwardRoomCoverageAcceptance
    {
        private const string Key = "Windward.RoomCoverage.Tests";
        private static readonly string[] DefaultCases = { "C_Single_Locked", "C_Single_Ready", "C_Single_Spent", "D_Single_Locked", "D_Single_Ready", "D_Single_Spent", "B-C", "C-D", "D-Pickup", "C-Route", "Cancel" };
        private static readonly string[] AllowedCases = DefaultCases.Concat(new[]{"C-Route-Adjacent"}).ToArray();
        private static bool IsRoute(string name) => name.StartsWith("C-Route", StringComparison.Ordinal);
        private static readonly List<object> Frames = new();
        private static Keyboard _keyboard;
        private static InputActionAsset _actions;
        private static InputDevice[] _previousDevices;
        private static bool _observing, _reloading, _reloadDone;
        private static string _reloadError, _phase, _failure;
        private static double _at, _phaseAt, _sampleAt;
        private static int _generated, _crossings, _recoveries, _unloads, _loads, _mismatch, _maxPlayers, _initialGenerated, _initialFlagJumps;
        private static bool _duplicateRejected;
        private static string _initialPlayer, _initialRun, _storage;
        private static WindwardRoomChapterParticipant _chapter;
        private static WindwardRoomPresentation _presentation;
        static WindwardRoomCoverageAcceptance() => EditorApplication.update += Tick;
        [Serializable] private sealed class CaseList { public string[] cases; }
        private static string[] Cases => JsonUtility.FromJson<CaseList>(SessionState.GetString(Key + ".Cases", "{}"))?.cases;
        public static string Start(string[] cases = null)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EmberLevelTrialSession.Active || !string.IsNullOrEmpty(SessionState.GetString(Key, "")))
                throw new InvalidOperationException("已有试玩或观察器。");
            cases ??= DefaultCases;
            if (cases.Length == 0 || cases.Any(c => !AllowedCases.Contains(c))) throw new ArgumentException("未声明的用例。");
            string output = "docs/implementation/evidence/stage2-room-routes-20261028/editor-" + Guid.NewGuid().ToString("N") + "/";
            Directory.CreateDirectory(output); SessionState.SetString(Key + ".Output", output);
            SessionState.SetString(Key + ".Cases", JsonUtility.ToJson(new CaseList { cases = cases }));
            SessionState.SetString(Key, "0"); Begin(cases[0]); return output;
        }
        private static string Output => SessionState.GetString(Key + ".Output", "");
        private static string LevelName(string name) => name switch { "B-C" => "B_Adjacent_Ready", "C-D" => "C_Adjacent_Ready", "C-Route" => "C_Single_Ready", "C-Route-Adjacent" => "C_Adjacent_Ready", "D-Pickup" => "D_Single_Ready", "Cancel" => "B_Adjacent_Ready", _ => name };
        private static void Begin(string name)
        {
            _observing = _reloading = _reloadDone = false; _failure = _reloadError = null;
            SessionState.SetBool(Key + ".Stopping", false);
            SessionState.SetString(Key + ".Since", EditorApplication.timeSinceStartup.ToString("R", System.Globalization.CultureInfo.InvariantCulture));
            var level = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardRoomCoverageBuilder.Root + "/" + LevelName(name) + "_Level.asset"));
            var descriptor = WindwardLevelAuthoringAdapter.Instance.Discover().Single(d => d.configuration == level);
            Vector2 point = name == "D-Pickup" ? new Vector2(129,5.66f) : IsRoute(name) ? new Vector2(61.25f,5.66f) : level.PlayerConfig.Spawn;
            EmberLevelTrialSession.Start(descriptor, EmberLevelStartMode.Position, point);
        }
        private static void RestrictInput()
        {
            if (_keyboard != null) return;
            _actions = Game.Input.GameInputModule.Instance.Service.GetChannel("gameplay").GetAction("Direction").actionMap.asset;
            _previousDevices = _actions.devices?.ToArray(); _keyboard = InputSystem.AddDevice<Keyboard>("RoomCoverageInput");
            _actions.devices = new InputDevice[] { _keyboard };
        }
        private static void ReleaseInput()
        {
            if (_actions != null) _actions.devices = _previousDevices == null ? null : new UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>(_previousDevices);
            if (_keyboard != null && _keyboard.added) InputSystem.RemoveDevice(_keyboard);
            _keyboard = null; _actions = null; _previousDevices = null;
        }
        private static void Phase(string value, double now) { _phase = value; _phaseAt = now; }
        private static string ExpectedCamera(string room) => room switch {
            "wwr-prologue-e918f1e550fd598f" => "prologue/690271518/", "wwr-prologue-80db955d83d136f9" => "prologue/15945071/",
            "wwr-prologue-4731e58e3d55a12c" => "prologue/1194812985/", _ => "prologue/1791416312/" };
        private static void Tick()
        {
            string cursor = SessionState.GetString(Key, ""); if (string.IsNullOrEmpty(cursor)) return;
            int index = int.Parse(cursor); string name = Cases[index]; double now = EditorApplication.timeSinceStartup;
            try
            {
                if (SessionState.GetBool(Key + ".Stopping",false))
                {
                    if (EditorApplication.isPlayingOrWillChangePlaymode || EmberLevelTrialSession.Active || WindwardLevelAuthoringAdapter.Instance.IsCleaning) return;
                    File.WriteAllText(Output + name + "-cleanup.json", Newtonsoft.Json.JsonConvert.SerializeObject(new {
                        play = false, trial = false, cleaning = false, EmberLevelTrialSession.LastError,
                        scenes = Enumerable.Range(0, UnityEngine.SceneManagement.SceneManager.sceneCount).Select(i => { var s=UnityEngine.SceneManagement.SceneManager.GetSceneAt(i); return new{s.path,s.isDirty}; }).ToArray() }, Newtonsoft.Json.Formatting.Indented));
                    if (++index == Cases.Length) { File.WriteAllText(Output+"complete.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{cases=Cases}));SessionState.EraseString(Key);return; }
                    SessionState.SetString(Key,index.ToString());Begin(Cases[index]);return;
                }
                if (name == "Cancel" && EditorApplication.isPlaying && UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>() != null && !WindwardLevelAuthoringAdapter.Instance.TrialReady)
                { File.WriteAllText(Output+name+".json","{\"cancelBeforeReady\":true}");Stop();return; }
                if (!WindwardLevelAuthoringAdapter.Instance.TrialReady)
                {
                    double since=double.Parse(SessionState.GetString(Key+".Since","0"),System.Globalization.CultureInfo.InvariantCulture);
                    if (now-since>55)throw new TimeoutException("正式入口超时/失效："+EmberLevelTrialSession.Status);
                    return;
                }
                var flow=WindwardFlowModule.Instance;var player=PlayerModule.Instance.Controller;var life=flow.Active;
                var flag=player.GetComponent<WindwardFlagActor>().Session;var p=player.Context.Motor.Position;
                if (!_observing)
                {
                    _observing=true;_at=now;_sampleAt=0;Frames.Clear();RestrictInput();
                    _generated=_crossings=_recoveries=_unloads=_loads=_mismatch=_maxPlayers=0;_duplicateRejected=false;
                    _initialPlayer=player.GetEntityId().ToString();_initialRun=flow.RunId;_storage=PlayerDevelopmentEnvironment.StorageRoot;
                    _chapter=UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();_presentation=UnityEngine.Object.FindAnyObjectByType<WindwardRoomPresentation>();
                    Phase(IsRoute(name)?"entry-approach":name=="D-Pickup"?"pickup":name.Contains("Single")?"ability":"forward",now);
                }
                if (_chapter==null) _chapter=UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();
                if (_presentation==null) _presentation=UnityEngine.Object.FindAnyObjectByType<WindwardRoomPresentation>();
                _generated=Math.Max(_generated,flag.GeneratedCount);_crossings=Math.Max(_crossings,_chapter.Crossings);_recoveries=Math.Max(_recoveries,life.CompletedRecoveries);
                _unloads=Math.Max(_unloads,_chapter.UnloadCount);_loads=Math.Max(_loads,_chapter.LoadCount);
                if (now>=_sampleAt)
                {
                    _sampleAt=now+.025;int players=UnityEngine.Object.FindObjectsByType<PlayerController>().Length;_maxPlayers=Math.Max(_maxPlayers,players);
                    bool mismatch=!life.IsDying&&!life.IsRebirthing&&(_presentation.Current==null||!_presentation.Current.SourceId.StartsWith(ExpectedCamera(_chapter.CurrentRoom),StringComparison.Ordinal));
                    if(mismatch)_mismatch++;
                    Frames.Add(new{elapsed=now-_at,phase=_phase,x=p.x,y=p.y,vx=player.Context.Motor.Velocity.x,vy=player.Context.Motor.Velocity.y,
                        room=_chapter.CurrentRoom,checkpointRoom=_chapter.CheckpointRoom,loaded=_chapter.LoadedRoomIds,_chapter.LoadCount,_chapter.UnloadCount,_chapter.Crossings,error=_chapter.LastError,
                        camera=_presentation.Current?.SourceId,_presentation.MusicStarts,player=player.GetEntityId().ToString(),players,run=flow.RunId,
                        checkpoint=life.Recovery.Checkpoint?.CheckpointId,life.IsDying,life.IsRebirthing,life.CompletedRecoveries,health=player.Context.Health.Current,
                        ground=player.Context.JumpWindow.HasGroundSupport,flag.WaveUnlocked,flag.RemainingUses,flag.CanWave,flag.GeneratedCount,flag.FlagJumpCount,flag.ActionElapsed,flag.InAction,facesRight=player.Context.Facing.FacesRight,trajectory=flag.Tuning.Trajectory.Enabled});
                }
                if(_chapter.LastError!=null)throw new InvalidOperationException(_chapter.LastError);
                var keys=Array.Empty<UnityEngine.InputSystem.Key>();double t=now-_phaseAt;
                if(_phase=="ability")
                {
                    if(t>.15&&t<.3)keys=new[]{UnityEngine.InputSystem.Key.J};
                    if(t>2.2){bool unlocked=!name.EndsWith("Locked"),generate=name.EndsWith("Ready");Finish(name,flag.WaveUnlocked==unlocked&&(_generated>0)==generate&&_chapter.LoadedRoomIds.Length==1&&_mismatch==0&&player.Context.JumpWindow.HasGroundSupport&&p.y>0);return;}
                }
                else if(_phase=="forward")
                {
                    keys=t<.25?new[]{UnityEngine.InputSystem.Key.D,UnityEngine.InputSystem.Key.Space}:new[]{UnityEngine.InputSystem.Key.D};
                    if(p.x>=(name=="B-C"?65.3f:105.1f))Phase("settle-target",now);
                }
                else if(_phase=="settle-target") { if(t>.9)Phase("back",now); }
                else if(_phase=="back")
                {
                    keys=t%.85<.25?new[]{UnityEngine.InputSystem.Key.A,UnityEngine.InputSystem.Key.Space}:new[]{UnityEngine.InputSystem.Key.A};
                    if(p.x<=(name=="B-C"?58.3f:98.3f))Phase("settle-source",now);
                }
                else if(_phase=="settle-source")
                {
                    if(t>.8){if(name=="B-C"){Finish(name,_crossings>=2&&_unloads>=1&&_loads>=4&&_mismatch==0&&_maxPlayers==1);return;}Phase("fall",now);}
                }
                else if(_phase=="fall")
                {
                    if(p.x>90)keys=t%.85<.25?new[]{UnityEngine.InputSystem.Key.A,UnityEngine.InputSystem.Key.Space}:new[]{UnityEngine.InputSystem.Key.A};
                    if(life.IsDying)Phase("recover",now);
                }
                else if(_phase=="recover") { if(life.CompletedRecoveries>0&&!life.IsDying&&!life.IsRebirthing)Phase("post-recovery",now); }
                else if(_phase=="post-recovery")
                {
                    if(t<.3)keys=new[]{UnityEngine.InputSystem.Key.D};
                    if(t>.5){Finish(name,_crossings>=2&&_recoveries>=1&&_unloads>=1&&_mismatch==0&&_chapter.CurrentRoom.EndsWith("51717eda4b6b2efa")&&_maxPlayers==1);return;}
                }
                else if(_phase=="pickup")
                {
                    keys=new[]{UnityEngine.InputSystem.Key.D};
                    var pickup=UnityEngine.Object.FindAnyObjectByType<WindwardStickerPickup>();
                    if(pickup!=null&&pickup.Collected&&pickup.LastSaveSucceeded&&!pickup.Saving)
                    {
                        _duplicateRejected=!pickup.TryCollect(life)&&pickup.Commits==1;
                        ReleaseInput();Phase("reload",now);Reload(flow.Level).Forget();return;
                    }
                }
                else if(_phase=="reload")
                {
                    if(_reloadError!=null)throw new InvalidOperationException(_reloadError);
                    if(_reloadDone){RestrictInput();Phase("after-reload",now);}
                }
                else if(_phase=="after-reload")
                {
                    var pickup=UnityEngine.Object.FindAnyObjectByType<WindwardStickerPickup>();
                    if(t>.5&&pickup!=null&&pickup.Ready)
                    {
                        var progress=flow.ReadProgressSnapshot().Progress;
                        Finish(name,pickup.Collected&&pickup.Commits==0&&progress.collectedPickupIds.Count(id=>id=="prologue-sticker-13")==1&&
                            progress.bag.Count(item=>item.instanceId=="pickup:prologue-sticker-13")==1&&_duplicateRejected&&flow.RunId==_initialRun&&_maxPlayers==1);return;
                    }
                }
                else if(_phase=="entry-approach")
                {
                    if(p.x<65.1f)keys=new[]{UnityEngine.InputSystem.Key.D};
                    if(p.x>=65.1f&&player.Context.JumpWindow.HasGroundSupport&&Mathf.Abs(player.Context.Motor.Velocity.x)<.05f)Phase("route-ground",now);
                }
                else if(_phase=="route-ground")
                {
                    if(player.Context.JumpWindow.HasGroundSupport&&flag.CanWave&&t>.25){_initialGenerated=flag.GeneratedCount;_initialFlagJumps=flag.FlagJumpCount;Phase("route-jump-one",now);}
                }
                else if(_phase=="route-jump-one"||_phase=="route-jump-two")
                {
                    keys=new[]{UnityEngine.InputSystem.Key.D,UnityEngine.InputSystem.Key.Space};
                    if(p.x>=(_phase=="route-jump-one"?70.4f:84.1f)&&!player.Context.JumpWindow.HasGroundSupport)Phase(_phase=="route-jump-one"?"wave-one":"wave-two",now);
                }
                else if(_phase=="wave-one"||_phase=="wave-two")
                {
                    // 朝左挥旗让既有反冲向右；按住跳跃，不对Motor/生命或动作参数赋值。
                    keys=t<.10?new[]{UnityEngine.InputSystem.Key.J,UnityEngine.InputSystem.Key.A,UnityEngine.InputSystem.Key.Space}:new[]{UnityEngine.InputSystem.Key.D,UnityEngine.InputSystem.Key.Space};
                    if(t>.4)Phase(_phase=="wave-one"?"fly-one":"fly-two",now);
                }
                else if(_phase=="fly-one"||_phase=="fly-two")
                {
                    float target=_phase=="fly-one"?78.7f:93.1f;
                    keys=p.x<target?new[]{UnityEngine.InputSystem.Key.D,UnityEngine.InputSystem.Key.Space}:new[]{UnityEngine.InputSystem.Key.Space};
                    if(player.Context.JumpWindow.HasGroundSupport&&p.x>=target-.2f)
                    {if(_phase=="fly-one")Phase("middle-ground",now);else Phase("last-jump",now);}
                }
                else if(_phase=="middle-ground")
                {
                    if(p.x<79.5f)keys=new[]{UnityEngine.InputSystem.Key.D};
                    if(p.x>=79.5f&&flag.CanWave&&t>.15){_initialGenerated=flag.GeneratedCount;Phase("route-jump-two",now);}
                }
                else if(_phase=="last-jump")
                {
                    keys=t%.85<.25?new[]{UnityEngine.InputSystem.Key.D,UnityEngine.InputSystem.Key.Space}:new[]{UnityEngine.InputSystem.Key.D};
                    if(name=="C-Route"&&p.x>=98.0f)keys=Array.Empty<UnityEngine.InputSystem.Key>();
                    float goal=name=="C-Route-Adjacent"?105.1f:98.2f;
                    if(p.x>=goal&&player.Context.JumpWindow.HasGroundSupport)
                    {Finish(name,_generated>=2&&_mismatch==0&&_maxPlayers==1&&(name!="C-Route-Adjacent"||_chapter.CurrentRoom.EndsWith("51717eda4b6b2efa")&&_crossings>=1));return;}
                }
                if(name=="C-Route"&&(p.x>101||p.y< -15))throw new InvalidOperationException("单关路线走出未加载边界，验收失败。");
                if(IsRoute(name)&&life.IsDying)throw new InvalidOperationException("C连续输入尝试进入原危险区，未完成路线；保留轨迹。");
                if(now-_at>(name=="C-D"?30:IsRoute(name)?30:name=="D-Pickup"?35:15))throw new TimeoutException("用例超时："+name+" / "+_phase);
                if(_keyboard!=null)InputSystem.QueueStateEvent(_keyboard,new KeyboardState(keys));
            }
            catch(Exception error){_failure=error.ToString();Finish(name,false);}
        }
        private static async UniTaskVoid Reload(WindwardLevel level)
        {
            _reloading=true;
            try
            {var flow=WindwardFlowModule.Instance;if(!await flow.RequestReturnAsync())throw new InvalidOperationException(flow.LastError);if(!await flow.ContinueAsync(level))throw new InvalidOperationException(flow.LastError);_chapter=null;_presentation=null;_reloadDone=true;}
            catch(Exception error){_reloadError=error.ToString();}
            finally{_reloading=false;}
        }
        private static void Finish(string name,bool passed)
        {
            File.WriteAllText(Output+name+".json",Newtonsoft.Json.JsonConvert.SerializeObject(new{scope="Independent prologue content, real input and formal progress APIs",name,passed,failure=_failure,phase=_phase,initialPlayer=_initialPlayer,initialRun=_initialRun,storage=_storage,
                generated=_generated,crossings=_crossings,recoveries=_recoveries,loads=_loads,unloads=_unloads,cameraMismatchSamples=_mismatch,maxPlayers=_maxPlayers,duplicateRejected=_duplicateRejected,frames=Frames.ToArray()},Newtonsoft.Json.Formatting.Indented));
            Stop();
        }
        private static void Stop(){ReleaseInput();_observing=false;SessionState.SetBool(Key+".Stopping",true);EmberLevelTrialSession.Stop();}
    }
}
