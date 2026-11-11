using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.LevelAuthoring.Editor;
using Game.Entity;
using Game.Player;
using Game.WindwardPlayer;
using Game.WindwardStickers;
using UnityEditor;
using UnityEngine;
using InputKey=UnityEngine.InputSystem.Key;

namespace Game.WindwardFlow.Editor
{
    public static partial class WindwardForestHubAcceptance
    {
        private const string D="wwr-forest-9e2f1d664212f5a5",R="wwr-forest-d25d19083cfa2aee",C="wwr-forest-ace469229fdc7fa9";
        private const string RCheckpoint="forest/572031565/6271823670815076622/checkpoint-9025530827235013759",CCheckpoint="forest/1658144489/4419733978027437411/checkpoint-9025530827235013759";
        public static readonly Dictionary<string,Vector2> LocalPoints=new(){
            {"Platform-Lower",new(231.5f,145.66f)},{"Platform-Upper",new(237,159.66f)},
            {"Dandelion-Middle",new(218.5f,145.66f)},{"Dandelion-Upper",new(210.5f,155.66f)},{"Pickup-C",new(237,159.66f)}
        };
        private static readonly List<(CollapsingPlatform2D source,Action<CollapsingPlatformPhase> callback)> PlatformSubs=new();
        private static readonly List<(WindwardDandelion source,Action<PlayerLaunchTarget2D> callback)> DandelionSubs=new();
        private static readonly Dictionary<string,int> Cycles=new();private static readonly List<object> PlatformEvents=new();private static readonly HashSet<string> WindAffected=new();
        private static bool _rode,_windOccupied,_duplicateRejected,_reloadDone,_safePause,_safeResume;
        private static string _reloadError;private static double _jumpUntil,_releaseUntil,_settledAt=-1,_clockBefore;private static int _wallSide;private static float _followMin,_followMax,_followPlayerMin,_followPlayerMax;private static double _followRoomSince=-1;
        private static void ResetMain(){_rode=_windOccupied=_duplicateRejected=_reloadDone=_safePause=_safeResume=false;_reloadError=null;_jumpUntil=_releaseUntil=0;_settledAt=-1;_followMin=_followPlayerMin=float.PositiveInfinity;_followMax=_followPlayerMax=float.NegativeInfinity;_followRoomSince=-1;Cycles.Clear();PlatformEvents.Clear();WindAffected.Clear();}
        private static InputKey[] Keys(params InputKey[] keys)=>keys;
        private static InputKey[] Aim(PlayerController player,float x){float stop=player.Context.Motor.Position.x+player.Context.Motor.Velocity.x*.12f;return stop>x+.1f?Keys(InputKey.A):stop<x-.1f?Keys(InputKey.D):Keys();}
        private static bool Settle(PlayerController player,float x,out InputKey[] keys){float delta=x-player.Context.Motor.Position.x,vx=player.Context.Motor.Velocity.x;keys=Mathf.Abs(delta)<.13f||Mathf.Abs(delta)<.6f&&Mathf.Abs(vx)>1.5f?Keys():delta>0?Keys(InputKey.D):Keys(InputKey.A);bool stable=player.Context.JumpWindow.HasGroundSupport&&Mathf.Abs(delta)<.18f&&Mathf.Abs(vx)<.5f&&Mathf.Abs(player.Context.Input.Horizontal)<.01f;if(!stable)_settledAt=-1;else if(_settledAt<0)_settledAt=Time.timeAsDouble;return stable&&Time.timeAsDouble-_settledAt>.16;}
        private static InputKey[] AutoJump(PlayerController player,int direction){double game=Time.timeAsDouble;bool jump=game<_jumpUntil;if(!jump&&game>=_releaseUntil&&(player.Context.JumpWindow.HasGroundSupport||player.Context.ContactWall==direction&&player.Context.Motor.Velocity.y<3)){_jumpUntil=game+.24;_releaseUntil=_jumpUntil+.08;jump=true;}return jump?Keys(direction>0?InputKey.D:InputKey.A,InputKey.Space):Keys(direction>0?InputKey.D:InputKey.A);}
        private static string ExpectedCamera(string room)=>room switch{D=>"forest/1547666139/",R=>"forest/572031565/",C=>"forest/1658144489/",_=>throw new InvalidOperationException("Unexpected current room "+room)};
        private static string InitialPhase(string name)=>States.Contains(name)?"ability-wait":name.StartsWith("Save-")?"save-wait":name.StartsWith("Safe-")?"safe-in":name.StartsWith("Platform-")?"platform":name=="Dandelion-Middle"?"dandelion-middle":name=="Dandelion-Upper"?"dandelion-upper-out":name=="Pickup-C"?"pickup":name=="Death-R"?"hazard-drop":name=="D-R"?"dr-align":name=="R-C"?"rc-align":name=="C-MainSingle"?"cl-align":"r-low";
        private static void ConfigureStart(string name,out WindwardLevel level,out EmberLevelStartMode mode,out Vector2 point,out string checkpoint)
        {
            string label=States.Contains(name)?name:name switch{
                "D-R"=>"DandelionBounce_Top_Adjacent_Ready","R-C"=>"Rest_Top_Adjacent_Ready",
                "Death-R"=>"Rest_Bottom_Adjacent_Ready","Save-R" or "Safe-R" or "R-MainSingle"=>"Rest_Bottom_Single_Ready","R-C-MainAdjacent"=>"Rest_Bottom_Adjacent_Ready",
                _=>"Crossroad_Bottom_Single_Ready"};
            level=AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardForestHubBuilder.Root+"/"+label+"_Level.asset"));if(level==null)throw new InvalidOperationException("Missing "+label);
            point=LocalPoints.TryGetValue(name,out var local)?local:level.PlayerConfig.Spawn;mode=LocalPoints.ContainsKey(name)?EmberLevelStartMode.Position:EmberLevelStartMode.Entrance;checkpoint=null;
            if(name.StartsWith("Save-")||name.StartsWith("Safe-")||name=="Death-R"){mode=EmberLevelStartMode.Checkpoint;checkpoint=name.EndsWith("-R")?RCheckpoint:CCheckpoint;}
        }

        private static void ObserveMechanisms()
        {
            foreach(var p in UnityEngine.Object.FindObjectsByType<CollapsingPlatform2D>()){
                var source=p;string id=p.StableId;Cycles[id]=p.Phase==CollapsingPlatformPhase.Counting?1:0;
                Action<CollapsingPlatformPhase> cb=phase=>{if(phase==CollapsingPlatformPhase.Counting)Cycles[id]=1;else if(phase==CollapsingPlatformPhase.Hidden&&Cycles[id]==1)Cycles[id]=2;else if(phase==CollapsingPlatformPhase.WaitingForClearance&&Cycles[id]==2)Cycles[id]=3;else if(phase==CollapsingPlatformPhase.Ready&&Cycles[id]==3)Cycles[id]=4;PlatformEvents.Add(new{elapsed=EditorApplication.timeSinceStartup-_at,id,phase=phase.ToString(),cycle=Cycles[id]});};p.PhaseChanged+=cb;PlatformSubs.Add((p,cb));
            }
            foreach(var d in UnityEngine.Object.FindObjectsByType<WindwardDandelion>()){
                var source=d;Action<PlayerLaunchTarget2D> cb=target=>{Launched.Add(source.name);LaunchEvents.Add(new{source=source.name,elapsed=EditorApplication.timeSinceStartup-_at,x=target.transform.position.x,y=target.transform.position.y});};d.Launched+=cb;DandelionSubs.Add((d,cb));
            }
        }
        private static void ReleaseMechanisms(){foreach(var p in PlatformSubs)if(p.source!=null)p.source.PhaseChanged-=p.callback;PlatformSubs.Clear();foreach(var d in DandelionSubs)if(d.source!=null)d.source.Launched-=d.callback;DandelionSubs.Clear();}
        private static object MechanismResult()=>new{safePauseObserved=_safePause,safeResumeObserved=_safeResume,followPlayerMinY=float.IsFinite(_followPlayerMin)?(float?)_followPlayerMin:null,followPlayerMaxY=float.IsFinite(_followPlayerMax)?(float?)_followPlayerMax:null,followMinY=float.IsFinite(_followMin)?(float?)_followMin:null,followMaxY=float.IsFinite(_followMax)?(float?)_followMax:null,cycles=Cycles,platformEvents=PlatformEvents.ToArray(),windAffected=WindAffected.ToArray(),windOccupied=_windOccupied,duplicateRejected=_duplicateRejected,reloadError=_reloadError};
        private static async UniTaskVoid Reload(WindwardLevel level)
        {
            int generation=_caseGeneration;Func<bool> owns=()=>generation==_caseGeneration&&EditorApplication.isPlaying&&!SessionState.GetBool(Key+".Stopping",false);
            try{
                ReleaseMechanisms();foreach(var s in Subscriptions)if(s.source!=null)s.source.Launched-=s.callback;Subscriptions.Clear();
                if(_player!=null&&_healthChanged!=null)_player.Context.Health.Changed-=_healthChanged;
                if(_actions!=null)_actions.devices=_previous==null?null:new UnityEngine.InputSystem.Utilities.ReadOnlyArray<UnityEngine.InputSystem.InputDevice>(_previous);
                if(_keyboard!=null&&_keyboard.added)UnityEngine.InputSystem.InputSystem.RemoveDevice(_keyboard);_keyboard=null;_actions=null;_player=null;
                var flow=WindwardFlowModule.Instance;if(!await flow.RequestReturnAsync())throw new InvalidOperationException(flow.LastError);if(!owns())return;
                if(!await flow.ContinueAsync(level))throw new InvalidOperationException(flow.LastError);if(!owns())return;Observe();_reloadDone=true;
            }catch(Exception e){if(owns())_reloadError=e.ToString();}
        }
        private static (bool finished,InputKey[] keys) MainRoute(string name,double now,Vector2 p,bool ground,WindwardFlowModule flow,WindwardLife life,PlayerController player)
        {
            double t=Time.timeAsDouble-_phaseGameAt;var keys=Keys();var flag=player.GetComponent<WindwardFlagActor>().Session;
            var chapter=UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();
            if(chapter.CurrentRoom==C){
                if(_followRoomSince<0)_followRoomSince=Time.timeAsDouble;
                var presentation=UnityEngine.Object.FindAnyObjectByType<WindwardRoomPresentation>();
                if(Time.timeAsDouble-_followRoomSince>.75&&!life.IsDying&&!life.IsRebirthing&&presentation.Current?.FollowPlayer==true&&presentation.Current.Camera.Follow==player.transform){
                    float y=Ember.Camera.EmberCameraManager.Instance.MainCamera.transform.position.y;_followMin=Mathf.Min(_followMin,y);_followMax=Mathf.Max(_followMax,y);_followPlayerMin=Mathf.Min(_followPlayerMin,p.y);_followPlayerMax=Mathf.Max(_followPlayerMax,p.y);
                }
            }else _followRoomSince=-1;
            foreach(var d in UnityEngine.Object.FindObjectsByType<WindwardDandelion>())if(d.InWind)WindAffected.Add(d.name);
            if(_phase=="ability-wait"){if(ground&&t>.3)Phase("ability",now);}
            else if(_phase=="ability"){
                if(t>.2&&t<.4)keys=Keys(InputKey.J);
                if(t>2.3){Finish(name,flag.WaveUnlocked==!name.EndsWith("Locked")&&(flag.GeneratedCount>0)==name.EndsWith("Ready")&&ground&&chapter.LoadedRoomIds.Length==1&&life.CompletedRecoveries==0,null);return(true,keys);}
            }
            else if(_phase=="save-wait"){if(ground&&t>.6&&life.Recovery.Checkpoint?.CheckpointId==(name=="Save-R"?RCheckpoint:CCheckpoint)){Phase("reload",now);Reload(flow.Level).Forget();}}
            else if(_phase=="reload"){if(_reloadError!=null)throw new InvalidOperationException(_reloadError);if(_reloadDone)Phase("continued",now);}
            else if(_phase=="continued"){
                if(t<.06)keys=Keys(InputKey.D);
                if(t>1&&ground){bool pass=flow.RunId==_initialRun;
                    if(name=="Death-R")pass&=DeathContacts.Count>0&&_recoveries==1&&_deathImpulses==1&&life.Recovery.Checkpoint?.CheckpointId==RCheckpoint&&chapter.CurrentRoom==R;
                    if(name.StartsWith("Save-"))pass&=life.Recovery.Checkpoint?.CheckpointId==(name=="Save-R"?RCheckpoint:CCheckpoint);
                    if(name=="Pickup-C"){var progress=flow.ReadProgressSnapshot().Progress;pass&=_duplicateRejected&&progress.collectedPickupIds.Count(x=>x=="forest-sticker-12")==1&&progress.bag.Count(x=>x.instanceId=="pickup:forest-sticker-12")==1;}
                    Finish(name,pass,null);return(true,keys);}
            }
            else if(_phase.StartsWith("safe-")){
                float home=name=="Safe-R"?207.5f:226,away=name=="Safe-R"?211.5f:228;
                if(_phase=="safe-in"){if(ground&&flow.Clock.Region==WindwardRegionKind.Safe&&!flow.Clock.Counting){_clockBefore=flow.Clock.Seconds;Phase("safe-hold",now);}}
                else if(_phase=="safe-hold"){if(t>.6){if(flow.Clock.Counting||Math.Abs(flow.Clock.Seconds-_clockBefore)>.04)throw new InvalidOperationException("Safe region did not pause challenge clock");_safePause=true;Phase("safe-exit",now);}}
                else if(_phase=="safe-exit"){
                    bool stable=Settle(player,away,out keys);keys=keys.Concat(name=="Safe-R"&&t<.3?Keys(InputKey.Space):Keys()).ToArray();
                    if(stable&&ground&&flow.Clock.Counting){_clockBefore=flow.Clock.Seconds;Phase("safe-out-hold",now);}
                }
                else if(_phase=="safe-out-hold"){if(t>.6){if(!ground||!flow.Clock.Counting||flow.Clock.Seconds-_clockBefore<.4)throw new InvalidOperationException("Challenge clock did not resume outside safe area");_safeResume=true;Phase("safe-return",now);}}
                else if(_phase=="safe-return"){if(Settle(player,home,out keys)&&ground&&flow.Clock.Region==WindwardRegionKind.Safe&&!flow.Clock.Counting){_clockBefore=flow.Clock.Seconds;Phase("safe-final",now);}}
                else if(_phase=="safe-final"){if(t>.6){Finish(name,_safePause&&_safeResume&&ground&&!flow.Clock.Counting&&flow.Clock.Region==WindwardRegionKind.Safe&&Math.Abs(flow.Clock.Seconds-_clockBefore)<.04&&life.CompletedRecoveries==0,null);return(true,keys);}}
            }
            else if(_phase=="platform"){
                string id=name=="Platform-Lower"?"forest/84070461/":"forest/755032477/";
                if(ground&&Cycles.Any(c=>c.Key.StartsWith(id)&&c.Value==4)){Finish(name,!life.IsDying&&life.CompletedRecoveries==0,null);return(true,keys);}
            }
            else if(_phase.StartsWith("dandelion-")){
                if(_phase=="dandelion-middle")keys=t<.3?Keys(InputKey.D,InputKey.Space):Aim(player,225);
                else if(_phase=="dandelion-upper-out"){Settle(player,211.85f,out keys);if(p.x>211.55f){Phase("dandelion-upper-drop",now);keys=Keys();}}
                else if(_phase=="dandelion-upper-drop"){if(p.y<154.9f)Phase("dandelion-upper-in",now);}
                else if(_phase=="dandelion-upper-in")keys=Aim(player,210.25f);
                string source=name=="Dandelion-Middle"?"forest/1861572191/":"forest/476195035/";
                if(Launched.Any(x=>x.StartsWith(source)))Phase("launched",now);else if(Launched.Any())throw new InvalidOperationException("Different original dandelion launched");
            }
            else if(_phase=="launched"){if(t>.08){Finish(name,!life.IsDying&&life.CompletedRecoveries==0&&player.Context.Motor.Velocity.y>0,null);return(true,keys);}}
            else if(_phase=="pickup"){
                if(ground||t<.35)keys=Keys(InputKey.Space);
                var pickup=UnityEngine.Object.FindObjectsByType<WindwardStickerPickup>().Single(x=>x.PickupId=="forest-sticker-12");
                if(pickup.Collected&&pickup.LastSaveSucceeded){_duplicateRejected=!pickup.TryCollect(life);Phase("reload",now);Reload(flow.Level).Forget();}
            }
            else if(_phase.StartsWith("hazard-")){
                if(_phase=="hazard-drop"){keys=Aim(player,206);if(p.y<94)Phase("hazard-floor",now);}
                else if(_phase=="hazard-floor"){keys=Aim(player,206);if(ground&&p.y<80&&chapter.CurrentRoom==D)Phase("hazard-wave",now);}
                else if(_phase=="hazard-wave"){keys=t%.5<.2?Keys(InputKey.A,InputKey.J):Keys(InputKey.A);if(flag.GeneratedCount>0)Phase("hazard-wave-free",now);else if(t>4)throw new InvalidOperationException("Existing flag wind not generated before original dandelion approach");}
                else if(_phase=="hazard-wave-free"){keys=Keys(InputKey.A);if(!flag.InAction)Phase("hazard-approach",now);}
                else if(_phase=="hazard-approach"){keys=AutoJump(player,-1);if(p.x<203.8f&&p.y>83.3f)Phase("hazard-target",now);}
                else if(_phase=="hazard-jump"){keys=Keys(InputKey.A,InputKey.Space);if(player.Context.ContactWall<0&&p.y>81.5f)Phase("hazard-release",now);}
                else if(_phase=="hazard-release"){keys=Keys(InputKey.A);if(t>.08){Phase("hazard-wall",now);keys=Keys(InputKey.A,InputKey.Space);}}
                else if(_phase=="hazard-wall"){keys=t<.28?Keys(InputKey.A,InputKey.Space):Aim(player,195);if(p.y>83.3f)Phase("hazard-target",now);}
                else if(_phase=="hazard-target")keys=Aim(player,195);
                if(life.IsDying)Phase("recover",now);
            }
            else if(_phase=="recover"){if(life.CompletedRecoveries>0&&!life.IsDying&&!life.IsRebirthing&&ground){Phase("reload",now);Reload(flow.Level).Forget();}}
            else if(_phase.StartsWith("dr-")||_phase.StartsWith("rc-")||_phase.StartsWith("cl-"))return Vertical(name,now,p,ground,life,player,chapter);
            else if(_phase.StartsWith("r-"))return RestMain(name,now,p,ground,life,player,chapter);
            else if(_phase.StartsWith("c-"))return CrossroadMain(name,now,p,ground,life,player,chapter);
            return(false,keys);
        }
        private static (bool finished,InputKey[] keys) Vertical(string name,double now,Vector2 p,bool ground,WindwardLife life,PlayerController player,WindwardRoomChapterParticipant chapter)
        {
            bool dr=_phase.StartsWith("dr-"),cl=_phase.StartsWith("cl-");string prefix=dr?"dr-":cl?"cl-":"rc-",phase=_phase.Substring(3);double t=Time.timeAsDouble-_phaseGameAt;
            float align=dr?207.5f:228.3f,baseY=dr?86.6f:cl?120.6f:113.6f,landY=dr?96.8f:cl?130.8f:120.8f,border=dr?94.75f:117.75f,landing=dr?207.7f:cl?231.5f:226;
            var keys=Keys();
            if(phase=="align"){if(Settle(player,align,out keys)){Phase(prefix+"jump",now);keys=Keys(InputKey.Space);}}
            else if(phase=="jump"){
                keys=p.y<baseY+2.7f?Keys(InputKey.Space):Keys(InputKey.D);
                if(player.Context.ContactWall!=0&&player.Context.Motor.Velocity.y<4){_wallSide=player.Context.ContactWall;Phase(prefix+"release",now);}
                else if(t>1.5)throw new InvalidOperationException("Original first portal wall not contacted");
            }
            else if(phase=="release"){keys=Keys(_wallSide>0?InputKey.D:InputKey.A);if(t>.08){Phase(prefix+"wall",now);keys=Keys(_wallSide>0?InputKey.D:InputKey.A,InputKey.Space);}}
            else if(phase=="wall"){
                int direction=dr&&t>.12?-_wallSide:_wallSide;keys=t<.26?Keys(direction>0?InputKey.D:InputKey.A,InputKey.Space):Keys(direction>0?InputKey.D:InputKey.A);
                if(cl&&p.y>129.3f){Phase(prefix+"boost",now);keys=Keys(InputKey.A,InputKey.J);}
                else if(p.y>landY)Phase(prefix+"land",now);
                else if(t>.28&&player.Context.ContactWall!=0&&player.Context.Motor.Velocity.y<4){_wallSide=player.Context.ContactWall;Phase(prefix+"release",now);}
                else if(t>2)throw new InvalidOperationException("Original portal climb did not reach landing height");
            }
            else if(phase=="boost"){keys=Keys(InputKey.A,InputKey.J);var flag=player.GetComponent<WindwardFlagActor>().Session;if(t>.32&&flag.GeneratedCount>0)Phase(prefix+"land",now);else if(t>.8)throw new InvalidOperationException("Existing air flag did not bridge original lower wall height");}
            else if(phase=="land"){keys=Aim(player,landing);if(ground&&chapter.CurrentRoom==(dr?R:C)&&life.Recovery.Checkpoint?.CheckpointId==(dr?RCheckpoint:CCheckpoint))Phase(prefix+"arrived",now);else if(t>4)throw new InvalidOperationException("Portal upper landing or checkpoint not reached");}
            else if(phase=="arrived"){
                if(t>.4){if(cl){Phase("c-low-upper",now);return(false,keys);}if(name=="R-C-MainAdjacent"){Finish(name,chapter.CurrentRoom==C&&chapter.Crossings>=1&&life.CompletedRecoveries==0,null);return(true,keys);}Phase(prefix+"return",now);}
            }
            else if(phase=="return"){keys=Aim(player,dr?206:224);if(p.y<border-.6f)Phase(prefix+"bottom",now);else if(t>4)throw new InvalidOperationException("Declared two-cell return gap was not traversed");}
            else if(phase=="bottom"){keys=Aim(player,dr?207.5f:228.5f);if(ground&&chapter.CurrentRoom==(dr?D:R)&&p.y<border){Finish(name,chapter.Crossings>=2&&chapter.UnloadCount>=1&&life.CompletedRecoveries==0,null);return(true,keys);}else if(t>5)throw new InvalidOperationException("Portal lower return landing not reached");}
            return(false,keys);
        }
        private static (bool finished,InputKey[] keys) RestMain(string name,double now,Vector2 p,bool ground,WindwardLife life,PlayerController player,WindwardRoomChapterParticipant chapter)
        {
            double t=Time.timeAsDouble-_phaseGameAt;var keys=Keys();var flag=player.GetComponent<WindwardFlagActor>().Session;
            if(_phase=="r-low"){keys=AutoJump(player,1);if(p.x>227.5f&&p.y>104.2f)Phase("r-drop",now);}
            else if(_phase=="r-drop"){keys=Aim(player,231.4f);if(ground&&p.x>231&&p.y>102&&p.y<104)Phase("r-settle",now);}
            else if(_phase=="r-settle"){if(Settle(player,231.4f,out keys)){Phase("r-around",now);keys=Keys(InputKey.D,InputKey.Space);}}
            else if(_phase=="r-around"){keys=Keys(InputKey.D,InputKey.Space);if(p.x>235.6f){Phase("r-wave",now);keys=Keys(InputKey.D,InputKey.J);}else if(t>1)throw new InvalidOperationException("Original overhang not cleared");}
            else if(_phase=="r-wave"){keys=Keys(InputKey.D,InputKey.J);if(t>.32&&flag.GeneratedCount>0)Phase("r-wave-free",now);else if(t>.8)throw new InvalidOperationException("Rest air flag did not generate");}
            else if(_phase=="r-wave-free"){keys=Keys(InputKey.A);if(!flag.InAction&&player.Context.ContactWall<0&&p.y>106.5f){Phase("r-corner-wall",now);keys=Keys(InputKey.A,InputKey.Space);}else if(t>2)throw new InvalidOperationException("Original overhang wall was not available after flag");}
            else if(_phase=="r-corner-wall"){keys=t<.32?Keys(InputKey.A,InputKey.Space):Aim(player,231.5f);if(ground&&p.y>109.3f&&p.x<232.5f)Phase("r-upper-settle",now);else if(t>3)throw new InvalidOperationException("Original upper stair not landed");}
            else if(_phase=="r-upper-settle"){if(Settle(player,231.5f,out keys)){Phase("r-upper-jump",now);keys=Keys(InputKey.A,InputKey.Space);}}
            else if(_phase=="r-upper-jump"){keys=Aim(player,228.5f).Concat(t<.4?Keys(InputKey.Space):Keys()).ToArray();if(ground&&p.x<229.2f&&p.y>110.3f)Phase("r-final-settle",now);else if(t>3)throw new InvalidOperationException("Upper original step not reached");}
            else if(_phase=="r-final-settle"){if(Settle(player,228.5f,out keys)){if(p.y>113.3f)Phase("r-done",now);else{Phase("r-final-jump",now);keys=Keys(InputKey.Space);}}}
            else if(_phase=="r-final-jump"){keys=Aim(player,228.5f).Concat(t<.35?Keys(InputKey.Space):Keys()).ToArray();if(ground&&p.y>113.3f)Phase("r-done",now);else if(t>3)throw new InvalidOperationException("Original two-cell upper support not reached");}
            else if(_phase=="r-done"){if(t>.2){if(name=="R-MainSingle"){Finish(name,chapter.CurrentRoom==R&&life.CompletedRecoveries==0,null);return(true,keys);}Phase("rc-align",now);}}
            return(false,keys);
        }
        private static (bool finished,InputKey[] keys) CrossroadMain(string name,double now,Vector2 p,bool ground,WindwardLife life,PlayerController player,WindwardRoomChapterParticipant chapter)
        {
            double t=Time.timeAsDouble-_phaseGameAt;var keys=Keys();var flag=player.GetComponent<WindwardFlagActor>().Session;
            if(_phase=="c-low-upper"){keys=AutoJump(player,1);if(p.y>135.3f&&p.x>238.5f)Phase("c-settle",now);else if(t>6)throw new InvalidOperationException("Original upper approach did not reach right ledge");}
            else if(_phase=="c-settle"){if(Settle(player,239f,out keys)){Phase("c-outward",now);keys=Keys(InputKey.A,InputKey.Space);}}
            else if(_phase=="c-outward"){keys=Keys(InputKey.A,InputKey.Space);if(p.x<235.1f){Phase("c-wave",now);keys=Keys(InputKey.A,InputKey.J);}else if(t>1)throw new InvalidOperationException("Crossroad original overhang was not cleared");}
            else if(_phase=="c-wave"){keys=Keys(InputKey.A,InputKey.J);if(t>.32&&flag.GeneratedCount>1)Phase("c-free",now);else if(t>.8)throw new InvalidOperationException("Crossroad air flag did not generate");}
            else if(_phase=="c-free"){keys=Keys(InputKey.D);if(!flag.InAction)Phase("c-wall",now);}
            else if(_phase=="c-wall"){keys=AutoJump(player,1);if(p.y>147.5f)Phase("c-platform",now);else if(t>6)throw new InvalidOperationException("Original right wall climb did not reach platform height");}
            else if(_phase=="c-platform"){keys=Aim(player,231.5f);if(ground&&p.y>145.3f&&p.y<146.5f&&p.x<232.7f)Phase("c-platform-release",now);else if(t>4)throw new InvalidOperationException("Original lower collapsing platform not landed");}
            else if(_phase=="c-platform-release"){if(t>.1){Phase("c-branch-jump",now);keys=Keys(InputKey.D,InputKey.Space);}}
            else if(_phase=="c-branch-jump"){keys=Keys(InputKey.D,InputKey.Space);if(t>.28){Phase("c-branch-wave",now);keys=Keys(InputKey.A,InputKey.J);}}
            else if(_phase=="c-branch-wave"){keys=Keys(InputKey.A,InputKey.J);if(t>.32&&flag.GeneratedCount>2)Phase("c-land",now);else if(t>.8)throw new InvalidOperationException("Final branch flag did not generate");}
            else if(_phase=="c-land"){
                keys=Aim(player,239.4f);if(ground&&p.x>239&&p.y>147.3f&&p.y<148.8f){var camera=UnityEngine.Object.FindAnyObjectByType<WindwardRoomPresentation>().Current;Finish(name,chapter.CurrentRoom==C&&life.CompletedRecoveries==0&&_followMax-_followMin>8&&_followPlayerMax-_followPlayerMin>10&&camera.FollowPlayer&&camera.Camera.Follow==player.transform,null);return(true,keys);}else if(t>4)throw new InvalidOperationException("Original right branch support not landed");
            }
            return(false,keys);
        }
    }
}
