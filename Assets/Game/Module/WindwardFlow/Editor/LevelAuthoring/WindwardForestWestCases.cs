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
    public static partial class WindwardForestWestAcceptance
    {
        private const string C="wwr-forest-ace469229fdc7fa9",T="wwr-forest-dfbe1907e814fd54",F="wwr-forest-27d45be2ec25626f";
        private const string TCheckpoint="forest/1128353692/6271823670815076622/checkpoint-9025530827235013759",FCheckpoint="forest/608916339/6271823670815076622/checkpoint-9025530827235013759";
        public static readonly Dictionary<string,Vector2> LocalPoints=new(){
            {"Carrier-T",new(195.5f,135.66f)},{"Carrier-F",new(195.5f,168.66f)},
            {"Mushroom-F",new(171.5f,165.66f)},
            {"Wind-F",new(191.5f,155.66f)},{"Dandelion-FLeft",new(172.5f,156.66f)},{"Dandelion-FLow",new(191.5f,155.66f)},{"Dandelion-FHigh",new(191.5f,155.66f)},
            {"Pickup-T1",new(196.5f,144.66f)},{"Pickup-T11",new(168.5f,144.66f)},{"Pickup-F9",new(196.5f,157.66f)}
        };
        private static readonly Dictionary<string,string> LaunchSources=new(){
            {"Mushroom-T","forest/31322592/"},{"Mushroom-F","forest/61974402/"},
            {"Dandelion-FLeft","forest/432494100/"},{"Dandelion-FLow","forest/645529785/"},{"Dandelion-FHigh","forest/916617620/"}
        };
        private static readonly List<(WindwardDandelion source,Action<PlayerLaunchTarget2D> callback)> DandelionSubs=new();
        private static readonly List<(WindwardMushroom source,Action<WindwardCarrierMotion> callback)> CarrierSubs=new();
        private static readonly HashSet<string> WindAffected=new(),CarrierLaunches=new(),WindDisabled=new(),WindCleared=new();
        private static Action _flagInputBefore;private static bool _flagJumpQueued;private static int _flagJumpMark;
        private static bool _carrierDisplaced,_deathResetObserved,_rode,_duplicateRejected,_reloadDone;private static string _reloadError;private static double _jumpUntil,_releaseUntil,_settledAt=-1;private static int _waveMark;private static float _carrierOriginalX;
        private static void ResetMain(){ResetCrown();_flagJumpQueued=false;_flagJumpMark=0;_carrierDisplaced=_deathResetObserved=_rode=_duplicateRejected=_reloadDone=false;_reloadError=null;_jumpUntil=_releaseUntil=0;_settledAt=-1;_waveMark=0;_carrierOriginalX=0;WindAffected.Clear();CarrierLaunches.Clear();WindDisabled.Clear();WindCleared.Clear();}
        private static InputKey[] Keys(params InputKey[] keys)=>keys;
        private static InputKey[] Aim(PlayerController player,float x,float lookahead=.12f){float stop=player.Context.Motor.Position.x+player.Context.Motor.Velocity.x*lookahead;return stop>x+.1f?Keys(InputKey.A):stop<x-.1f?Keys(InputKey.D):Keys();}
        private static InputKey[] BrakeAim(PlayerController player,float x){float vx=player.Context.Motor.Velocity.x;float stop=player.Context.Motor.Position.x+vx*Mathf.Abs(vx)/120f;return stop>x+.12f?Keys(InputKey.A):stop<x-.12f?Keys(InputKey.D):Keys();}
        private static bool Settle(PlayerController player,float x,out InputKey[] keys){float delta=x-player.Context.Motor.Position.x,vx=player.Context.Motor.Velocity.x;keys=Mathf.Abs(delta)<.13f||Mathf.Abs(delta)<Mathf.Max(.6f,Mathf.Abs(vx)*.45f)&&Mathf.Abs(vx)>1.5f?Keys():delta>0?Keys(InputKey.D):Keys(InputKey.A);bool stable=player.Context.JumpWindow.HasGroundSupport&&Mathf.Abs(delta)<.18f&&Mathf.Abs(vx)<.5f&&Mathf.Abs(player.Context.Input.Horizontal)<.01f;if(!stable)_settledAt=-1;else if(_settledAt<0)_settledAt=Time.timeAsDouble;return stable&&Time.timeAsDouble-_settledAt>.16;}
        private static InputKey[] AutoJump(PlayerController player,int direction,float hold=.24f){double game=Time.timeAsDouble;bool jump=game<_jumpUntil;if(!jump&&game>=_releaseUntil&&(player.Context.JumpWindow.HasGroundSupport||player.Context.ContactWall==direction&&player.Context.Motor.Velocity.y<3)){_jumpUntil=game+hold;_releaseUntil=_jumpUntil+.08;jump=true;}return jump?Keys(direction>0?InputKey.D:InputKey.A,InputKey.Space):Keys(direction>0?InputKey.D:InputKey.A);}


        private static void QueueOriginalFlagJump(WindwardFlagSession flag)
        {
            if(_flagInputBefore!=null)UnityEngine.InputSystem.InputSystem.onBeforeUpdate-=_flagInputBefore;
            _flagJumpQueued=false;_flagJumpMark=flag.FlagJumpCount;int generation=_caseGeneration;
            _flagInputBefore=()=>{
                if(generation!=_caseGeneration||_flagJumpQueued||_keyboard==null||!_keyboard.added||!flag.InAction||
                    UnityEngine.InputSystem.LowLevel.InputState.currentUpdateType!=UnityEngine.InputSystem.LowLevel.InputUpdateType.Dynamic||
                    flag.ActionElapsed<flag.Tuning.GenerateTime-Time.fixedDeltaTime*.5f)return;
                _flagJumpQueued=true;
                LaunchEvents.Add(new{kind="existing-flag-jump-input",elapsed=EditorApplication.timeSinceStartup-_at,flag.ActionElapsed,flag.Tuning.GenerateTime,flag.Tuning.ReboundTime});
                UnityEngine.InputSystem.InputSystem.QueueStateEvent(_keyboard,new UnityEngine.InputSystem.LowLevel.KeyboardState(InputKey.A,InputKey.J,InputKey.Space));
            };
            UnityEngine.InputSystem.InputSystem.onBeforeUpdate+=_flagInputBefore;
        }
        private static bool Has(string source)=>Launched.Any(x=>x.StartsWith(source,StringComparison.Ordinal));
        private static string ExpectedCamera(string room)=>room switch{C=>"forest/1658144489/",T=>"forest/1128353692/",F=>"forest/608916339/",W=>"forest/1490415776/",E=>"forest/1443000665/",_=>throw new InvalidOperationException("Unexpected room "+room)};
        private static string InitialPhase(string name)=>CrownCandidate?CrownInitial(name):UpperCandidate&&name=="T-MainSingle"?"travel-main-prefix":name.StartsWith("Upper-")?"upper-edge-out":name=="T-MainSingle"||name=="Mushroom-T"?"t-low-approach":name=="F-MainSingle"?"f-upper-approach":name=="Carrier-F"||name=="F-MainSingle"?"f-entry":name=="Wind-F"?"wind-face":States.Contains(name)?"ability-wait":name.StartsWith("Save-")?"save-wait":name.StartsWith("Death-")?"death-approach":name.StartsWith("Pickup-")?"pickup":name.StartsWith("Dandelion-")||name.StartsWith("Mushroom-")?"launch-approach":name.StartsWith("C-")?"edge-out":name.StartsWith("Carrier-")?"carrier-approach":name.StartsWith("T-")?"travel-approach":"falling-approach";
        private static bool Travel(string name)=>name.EndsWith("-T")||name.StartsWith("T-")||name.StartsWith("Pickup-T")||name=="C-T-MainAdjacent";
        private static void ConfigureStart(string name,out WindwardLevel level,out EmberLevelStartMode mode,out Vector2 point,out string checkpoint)
        {
            if(CrownCandidate){ConfigureCrown(name,out level,out mode,out point,out checkpoint);return;}
            string label=States.Contains(name)?name:name=="Upper-C-T"?"Crossroad_LeftSlot4_Adjacent_Ready":name=="Upper-T-C"?"TravelWithMantis_RightSlot0_Adjacent_Ready":name.StartsWith("C-T")?"Crossroad_LeftSlot2_Adjacent_Ready":name=="C-F"?"Crossroad_LeftSlot0_Adjacent_Ready":(Travel(name)?"TravelWithMantis":"FallingMantis")+"_Right_Single_Ready";
            level=AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(CandidateRoot+"/"+label+"_Level.asset"));if(level==null)throw new InvalidOperationException("Missing "+label);
            point=LocalPoints.TryGetValue(name,out var local)?local:level.PlayerConfig.Spawn;mode=LocalPoints.ContainsKey(name)?EmberLevelStartMode.Position:EmberLevelStartMode.Entrance;checkpoint=null;
            if(name.StartsWith("Save-")||name.StartsWith("Death-")){mode=EmberLevelStartMode.Checkpoint;checkpoint=Travel(name)?TCheckpoint:FCheckpoint;}
        }
        private static void ObserveMechanisms()
        {
            foreach(var d in UnityEngine.Object.FindObjectsByType<WindwardDandelion>()){var source=d;Action<PlayerLaunchTarget2D> cb=target=>{Launched.Add(source.name);LaunchEvents.Add(new{source=source.name,elapsed=EditorApplication.timeSinceStartup-_at,x=target.transform.position.x,y=target.transform.position.y});};d.Launched+=cb;DandelionSubs.Add((d,cb));}
            foreach(var m in UnityEngine.Object.FindObjectsByType<WindwardMushroom>()){var source=m;Action<WindwardCarrierMotion> cb=target=>{CarrierLaunches.Add(source.name);LaunchEvents.Add(new{source=source.name,carrier=target.name,elapsed=EditorApplication.timeSinceStartup-_at,x=target.transform.position.x,y=target.transform.position.y});};m.CarrierLaunched+=cb;CarrierSubs.Add((m,cb));}
        }
        private static void ReleaseMechanisms(){if(_flagInputBefore!=null){UnityEngine.InputSystem.InputSystem.onBeforeUpdate-=_flagInputBefore;_flagInputBefore=null;}foreach(var d in DandelionSubs)if(d.source!=null)d.source.Launched-=d.callback;DandelionSubs.Clear();foreach(var m in CarrierSubs)if(m.source!=null)m.source.CarrierLaunched-=m.callback;CarrierSubs.Clear();}
        private static object MechanismResult()=>new{windAffected=WindAffected.ToArray(),carrierLaunches=CarrierLaunches.ToArray(),windDisabled=WindDisabled.ToArray(),windCleared=WindCleared.ToArray(),deathResetObserved=_deathResetObserved,carrierDisplaced=_carrierDisplaced,duplicateRejected=_duplicateRejected,reloadError=_reloadError};
        private static async UniTaskVoid Reload(WindwardLevel level)
        {
            int generation=_caseGeneration;Func<bool> owns=()=>generation==_caseGeneration&&EditorApplication.isPlaying&&!SessionState.GetBool(Key+".Stopping",false);
            try{
                ReleaseMechanisms();foreach(var s in Subscriptions)if(s.source!=null)s.source.Launched-=s.callback;Subscriptions.Clear();
                ReleaseHealth();
                if(_actions!=null)_actions.devices=_previous==null?null:new UnityEngine.InputSystem.Utilities.ReadOnlyArray<UnityEngine.InputSystem.InputDevice>(_previous);
                if(_keyboard!=null&&_keyboard.added)UnityEngine.InputSystem.InputSystem.RemoveDevice(_keyboard);_keyboard=null;_actions=null;_player=null;
                var flow=WindwardFlowModule.Instance;if(!await flow.RequestReturnAsync())throw new InvalidOperationException(flow.LastError);if(!owns())return;
                if(!await flow.ContinueAsync(level))throw new InvalidOperationException(flow.LastError);if(!owns())return;Observe();_reloadDone=true;
            }catch(Exception e){if(owns())_reloadError=e.ToString();}
        }


        private static string PickupId(string name)=>name=="Pickup-T1"?"forest-sticker-1":name=="Pickup-T11"?"forest-sticker-11":"forest-sticker-9";
        private static (bool finished,InputKey[] keys) MainRoute(string name,double now,Vector2 p,bool ground,WindwardFlowModule flow,WindwardLife life,PlayerController player)
        {
            if(CrownCandidate)return CrownRoute(name,now,p,ground,flow,life,player);
            double t=Time.timeAsDouble-_phaseGameAt;var keys=Keys();var flag=player.GetComponent<WindwardFlagActor>().Session;var chapter=UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();
            foreach(var d in UnityEngine.Object.FindObjectsByType<WindwardDandelion>())if(d.InWind)WindAffected.Add(d.name);
            if(UpperCandidate&&_phase.StartsWith("travel-main-"))return TravelMain(name,now,p,ground,life,player);
            if(_phase.StartsWith("upper-edge-"))return UpperEdge(name,now,p,ground,life,player);
            if(_phase=="main-warmup"){if(ground&&t>.75)Phase(InitialPhase(name),now);return(false,keys);}
            if(_phase=="ability-wait"){if(name.StartsWith("Crossroad_LeftSlot4")&&t<.06)keys=Keys(InputKey.A);if(ground&&t>.3)Phase("ability",now);}
            else if(_phase=="ability"){if(t>.2&&t<.4)keys=Keys(InputKey.J);if(t>2.3){Finish(name,flag.WaveUnlocked==!name.EndsWith("Locked")&&(flag.GeneratedCount>0)==name.EndsWith("Ready")&&ground&&chapter.LoadedRoomIds.Length==1&&life.CompletedRecoveries==0,null);return(true,keys);}}
            else if(_phase=="save-wait"){if(ground&&t>.6&&life.Recovery.Checkpoint?.CheckpointId==(Travel(name)?TCheckpoint:FCheckpoint)){Phase("reload",now);Reload(flow.Level).Forget();}}
            else if(_phase=="reload"){if(_reloadError!=null)throw new InvalidOperationException(_reloadError);if(_reloadDone)Phase("continued",now);}
            else if(_phase=="continued"){
                if(t<.06)keys=Keys(InputKey.D);if(t>1&&ground){bool pass=flow.RunId==_initialRun;
                    if(name.StartsWith("Death-"))pass&=DeathContacts.Count>0&&_recoveries==1&&_deathImpulses==1&&_deathResetObserved;
                    if(name.StartsWith("Death-")||name.StartsWith("Save-"))pass&=life.Recovery.Checkpoint?.CheckpointId==(Travel(name)?TCheckpoint:FCheckpoint)&&chapter.CurrentRoom==(Travel(name)?T:F);
                    if(name.StartsWith("Pickup-")){string id=PickupId(name);var progress=flow.ReadProgressSnapshot().Progress;pass&=_duplicateRejected&&progress.collectedPickupIds.Count(x=>x==id)==1&&progress.bag.Count(x=>x.instanceId=="pickup:"+id)==1;}
                    Finish(name,pass,null);return(true,keys);
                }
            }
            else if(_phase=="pickup"){
                keys=name=="Pickup-T11"?Keys(InputKey.A):Keys(InputKey.D);
                var pickup=UnityEngine.Object.FindObjectsByType<WindwardStickerPickup>().Single(x=>x.PickupId==PickupId(name));if(pickup.Collected&&pickup.LastSaveSucceeded){_duplicateRejected=!pickup.TryCollect(life);Phase("reload",now);Reload(flow.Level).Forget();}
            }
            else if(_phase=="death-approach"){keys=Travel(name)?AutoJump(player,-1):Keys(InputKey.A);if(life.IsDying)Phase("recover",now);}
            else if(_phase=="recover"){if(life.CompletedRecoveries>0&&!life.IsDying&&!life.IsRebirthing&&ground){var carrier=UnityEngine.Object.FindObjectsByType<WindwardCarrierMotion>().Single(c=>c.name.StartsWith(Travel(name)?"forest/1682250494/":"forest/1851599756/"));var view=carrier.GetComponent<WindwardCarrierPresentation>();_deathResetObserved=view.DeathReturnRequests>0&&view.ReturnCount>0&&view.OriginEventCount>0&&!carrier.Returning&&carrier.GetComponents<Collider2D>().All(c=>c.enabled);if(_deathResetObserved){Phase("reload",now);Reload(flow.Level).Forget();}else if(t>15)throw new InvalidOperationException("Original carrier death return was not observed");}}
            else if(_phase.StartsWith("edge-"))return Edge(name,now,p,ground,life,player,chapter);
            else if(_phase.StartsWith("wind-")){
                var flowers=UnityEngine.Object.FindObjectsByType<WindwardDandelion>();
                foreach(var d in flowers){if(d.InWind&&!d.LaunchEnabled)WindDisabled.Add(d.name);if(WindDisabled.Contains(d.name)&&!d.InWind&&!d.Occupied&&d.LaunchEnabled)WindCleared.Add(d.name);}
                if(_phase=="wind-face"){if(t<.08)keys=Keys(InputKey.A);else if(ground)Phase("wind-generate",now);}
                else if(_phase=="wind-generate"){keys=Keys(InputKey.J);if(flag.GeneratedCount>0)Phase("wind-wait",now);}
                else if(WindDisabled.Count==3&&WindCleared.Count==3){Finish(name,flag.GeneratedCount==1&&life.CompletedRecoveries==0,null);return(true,keys);}
                if(t>8)throw new InvalidOperationException("Selected three original flowers did not disable and recover from actual wind");
            }
            else if(name=="Mushroom-T")return CarrierRoute(name,now,p,ground,life,player);
            else if(name.StartsWith("Dandelion-")||name.StartsWith("Mushroom-"))return LaunchCase(name,now,p,ground,life,player);
            else return CarrierRoute(name,now,p,ground,life,player);
            return(false,keys);
        }
        private static (bool finished,InputKey[] keys) Edge(string name,double now,Vector2 p,bool ground,WindwardLife life,PlayerController player,WindwardRoomChapterParticipant chapter)
        {
            double t=Time.timeAsDouble-_phaseGameAt;bool travel=name!="C-F";var keys=Keys();float target=travel?201:193;
            if(_phase=="edge-out"){keys=Keys(InputKey.A);if(chapter.CurrentRoom==(travel?T:F)&&ground&&p.x<202.2f){if(name=="C-T-MainAdjacent")Phase(UpperCandidate?"travel-main-prefix":"t-low-approach",now);else Phase("edge-settle",now);}else if(t>6)throw new InvalidOperationException("Declared left portal was not traversed");}
            else if(_phase=="edge-settle"){if(Settle(player,target,out keys))Phase("edge-arrived",now);}
            else if(_phase=="edge-arrived"){if(t>.3)Phase(travel?"edge-back":"edge-back-lift",now);}
            else if(_phase=="edge-back-lift"){keys=p.x<197.5f?AutoJump(player,1,.22f):Aim(player,198.5f);if(ground&&p.x>197.5f)Phase("edge-back",now);else if(t>6)throw new InvalidOperationException("Original Falling right support not regained");}
            else if(_phase=="edge-back"){keys=Keys(InputKey.D);if(chapter.CurrentRoom==C&&ground&&p.x>204.3f){Phase("edge-return-stable",now);keys=Keys();}else if(t>6)throw new InvalidOperationException("Declared right return portal was not traversed");}
            else if(_phase=="edge-return-stable"){bool settled=Settle(player,204.5f,out keys);var expected=WindwardFlowModule.Instance.Level.RoomTrial.graph.PhysicalNeighbors(C).Append(C).ToHashSet();if(settled&&t>.8&&expected.SetEquals(chapter.LoadedRoomIds)){Finish(name,chapter.Crossings>=2&&chapter.UnloadCount>=4&&chapter.LoadCount>=10&&life.CompletedRecoveries==0,null);return(true,keys);}else if(t>8)throw new InvalidOperationException("Returned neighbor set did not completely reload");}
            return(false,keys);
        }
        private static (bool finished,InputKey[] keys) LaunchCase(string name,double now,Vector2 p,bool ground,WindwardLife life,PlayerController player)
        {
            double t=Time.timeAsDouble-_phaseGameAt;var keys=Keys();string source=LaunchSources[name];
            if(Has(source)){Finish(name,!life.IsDying&&life.CompletedRecoveries==0,null);return(true,keys);}
            if(name=="Mushroom-T"){
                if(_phase=="launch-approach"){if(ground&&t>.1){Phase("mush-short-jump",now);keys=Keys(InputKey.D,InputKey.Space);}}
                else if(_phase=="mush-short-jump"){keys=t<.16?Keys(InputKey.D,InputKey.Space):Keys(InputKey.D);if(p.x>171.2f&&p.y>145.2f&&p.y<147.8f){_waveMark=player.GetComponent<WindwardFlagActor>().Session.GeneratedCount;Phase("mushroom-wave",now);keys=Keys(InputKey.A,InputKey.J);}}
                else if(_phase=="mushroom-wave"){keys=Keys(InputKey.A,InputKey.J);if(t>.3&&player.GetComponent<WindwardFlagActor>().Session.GeneratedCount>_waveMark)Phase("launch-aim",now);}
                else keys=BrakeAim(player,184);
            }else if(name=="Mushroom-F"){
                keys=Keys(InputKey.D);if(p.x>173.4f)keys=Keys(InputKey.A);
            }else{
                bool left=name=="Dandelion-FLeft";float target=left?177.25f:187;
                if(_phase=="launch-approach"){keys=Keys(left?InputKey.D:InputKey.A);if(left?p.x>173.1f:p.x<190.9f)Phase("flower-jump",now);}
                else if(_phase=="flower-jump"){keys=t<.24?Keys(left?InputKey.D:InputKey.A,InputKey.Space):Aim(player,target);if(t>.24)Phase("launch-aim",now);}
                else keys=Aim(player,target);
            }
            if(t>10)throw new InvalidOperationException("Original launch not reached: "+name+" / "+_phase);return(false,keys);
        }
        private static (bool finished,InputKey[] keys) CarrierRoute(string name,double now,Vector2 p,bool ground,WindwardLife life,PlayerController player)
        {
            double t=Time.timeAsDouble-_phaseGameAt;bool travel=Travel(name);var keys=Keys();var flag=player.GetComponent<WindwardFlagActor>().Session;
            var carrier=UnityEngine.Object.FindObjectsByType<WindwardCarrierMotion>().Single(c=>c.name.StartsWith(travel?"forest/1682250494/":"forest/1851599756/"));
            if(carrier.StrongBits!=0||carrier.WeakBits!=0)WindAffected.Add(carrier.name);
            if(name=="Mushroom-T"&&carrier.LaunchCount>0&&carrier.Support.Velocity.y>5&&CarrierLaunches.Any(x=>x.StartsWith("forest/31322592/"))){Finish(name,WindAffected.Contains(carrier.name)&&life.CompletedRecoveries==0,null);return(true,keys);}
            if(_carrierOriginalX!=0&&Mathf.Abs(carrier.transform.position.x-_carrierOriginalX)>.3f)_carrierDisplaced=true;
            if(_phase=="t-low-approach"){keys=BrakeAim(player,200.6f);if(ground&&Mathf.Abs(p.x-200.6f)<.15f&&Mathf.Abs(player.Context.Motor.Velocity.x)<.5f)Phase("t-low-face",now);}
            else if(_phase=="t-low-face"){keys=Keys(InputKey.A);if(t>.06){_waveMark=flag.GeneratedCount;QueueOriginalFlagJump(flag);Phase("t-low-wave",now);keys=Keys(InputKey.A,InputKey.J);}}
            else if(_phase=="t-low-wave"){keys=_flagJumpQueued?Keys(InputKey.A,InputKey.J,InputKey.Space):Keys(InputKey.A,InputKey.J);if(flag.FlagJumpCount>_flagJumpMark){UnityEngine.InputSystem.InputSystem.onBeforeUpdate-=_flagInputBefore;_flagInputBefore=null;Phase("t-low-flight",now);}else if(t>1)throw new InvalidOperationException("Existing grounded flag-jump input window was not accepted");}
            else if(_phase=="t-low-flight"){keys=t<.23?Keys(InputKey.A,InputKey.Space):p.x>196.2f?AutoJump(player,-1,.3f):Aim(player,carrier.transform.position.x);if(carrier.HasRider)Phase("t-low-ride",now);else if(p.x<196.5f&&p.y>138.3f&&flag.CanWave){_waveMark=flag.GeneratedCount;Phase("t-bridge-wave",now);keys=Keys(InputKey.D,InputKey.J);}}
            else if(_phase=="t-bridge-wave"){keys=flag.InAction&&flag.ActionElapsed>.06f?Keys(InputKey.A,InputKey.J):Keys(InputKey.D,InputKey.J);if(t>.3&&flag.GeneratedCount>_waveMark)Phase("t-bridge-board",now);else if(t>1)throw new InvalidOperationException("Existing air wave from original right step not accepted");}
            else if(_phase=="t-bridge-board"){keys=Aim(player,carrier.transform.position.x);if(carrier.HasRider)Phase("t-low-ride",now);}
            else if(_phase=="t-low-ride"){keys=Keys();if(carrier.LaunchCount>0&&p.y>136&&ground&&player.Context.JumpWindow.CanJump){Phase("t-low-depart",now);keys=Keys(InputKey.A,InputKey.Space);}else if(t>8)throw new InvalidOperationException("Original carrier did not reach original up mushroom from low source wind");}
            else if(_phase=="t-low-depart"){keys=t<.22?Keys(InputKey.A,InputKey.Space):Keys(InputKey.A);if(t>.22&&p.y>139&&p.x<180&&flag.CanWave){_waveMark=flag.GeneratedCount;Phase("travel-exit-wave",now);keys=Keys(InputKey.D,InputKey.J);}}
            else if(_phase=="f-upper-approach"){keys=AutoJump(player,-1,.22f);if(p.x<196.2f)Phase("f-upper-catch",now);}
            else if(_phase=="f-upper-catch"){keys=BrakeAim(player,195.5f);if(ground&&Mathf.Abs(p.x-195.5f)<.25f&&Mathf.Abs(player.Context.Motor.Velocity.x)<.5f)Phase("f-entry",now);}
            else if(_phase=="f-entry"){keys=p.x>192.8f?AutoJump(player,-1,.22f):BrakeAim(player,193);if(ground&&p.y<167&&Mathf.Abs(p.x-193)<.3f&&Mathf.Abs(player.Context.Motor.Velocity.x)<.5f)Phase("f-wind-face",now);}
            else if(_phase=="f-wind-face"){if(ground&&t>.2){_carrierOriginalX=carrier.transform.position.x;_waveMark=flag.GeneratedCount;Phase("f-wind-jump",now);keys=Keys(InputKey.Space);}}
            else if(_phase=="f-wind-jump"){keys=Keys(InputKey.Space);if(p.y>167.1f){Phase("f-wind-generate",now);keys=Keys(InputKey.A,InputKey.J);}}
            else if(_phase=="f-wind-generate"){keys=Keys(InputKey.A,InputKey.J);if(t>.3&&flag.GeneratedCount>_waveMark)Phase("f-wind-land",now);}
            else if(_phase=="f-wind-land"){keys=BrakeAim(player,193);if(ground&&flag.CanWave&&Mathf.Abs(p.x-193)<.3f&&t>.25){Phase("f-gap",now);keys=Keys(InputKey.A);}}
            else if(_phase=="f-gap"){keys=Keys(InputKey.A);if(p.x<190.75f&&player.Context.JumpWindow.CanJump){Phase("f-gap-jump",now);keys=Keys(InputKey.A,InputKey.Space);}else if(p.x<190.2f)throw new InvalidOperationException("Original edge jump opportunity unavailable; do not substitute air jump");}
            else if(_phase=="f-gap-jump"){keys=t<.22?Keys(InputKey.A,InputKey.Space):Keys(InputKey.A);if(p.x<181.4f&&p.y>163.8f){_waveMark=flag.GeneratedCount;Phase("f-gap-wave",now);keys=Keys(InputKey.D,InputKey.J);}}
            else if(_phase=="f-gap-wave"){keys=Keys(InputKey.D,InputKey.J);if(t>.3&&flag.GeneratedCount>_waveMark)Phase("f-flight",now);else if(t>1)throw new InvalidOperationException("Formal Falling gap air wave not accepted");}
            else if(_phase=="f-flight"){keys=BrakeAim(player,carrier.transform.position.x);if(carrier.HasRider)Phase("f-ridden",now);else if(ground&&p.y>165.4f&&p.y<166.1f&&p.x>170.2f&&p.x<173.1f)Phase("f-carrier-wait",now);}
            else if(_phase=="f-carrier-wait"){keys=BrakeAim(player,172.5f);if(carrier.transform.position.y<167&&carrier.Support.Velocity.sqrMagnitude<.03f&&ground&&t>.2)Phase("f-board",now);}
            else if(_phase=="f-board"){int d=carrier.transform.position.x>p.x?1:-1;keys=t<.24?Keys(d>0?InputKey.D:InputKey.A,InputKey.Space):BrakeAim(player,carrier.transform.position.x);if(carrier.HasRider)Phase("f-ridden",now);}
            else if(_phase=="f-ridden"){if(t>.06&&carrier.HasRider){if(name=="Carrier-F"){Finish(name,_rode&&_carrierDisplaced&&WindAffected.Contains(carrier.name)&&life.CompletedRecoveries==0,null);return(true,keys);}Phase("f-depart",now);keys=Keys(InputKey.A,InputKey.Space);}}
            else if(_phase=="f-depart"){keys=t<.24?Keys(InputKey.A,InputKey.Space):BrakeAim(player,171.5f);if(t>.3&&ground&&player.Context.Support.Source!=carrier.Support&&Mathf.Abs(p.x-171.5f)<.3f&&Mathf.Abs(p.y-165.66f)<.15f){Finish(name,_rode&&_carrierDisplaced&&WindAffected.Contains(carrier.name)&&life.CompletedRecoveries==0,null);return(true,keys);}}
            else if(_phase=="f-cycle"){keys=t<.22?Keys(InputKey.Space):BrakeAim(player,carrier.transform.position.x);if(carrier.Returning)Phase("f-goal",now);else if(ground&&t>.6)Phase("f-ridden",now);}
            else if(_phase=="f-goal"){keys=BrakeAim(player,171.5f);var view=carrier.GetComponent<WindwardCarrierPresentation>();if(t>.3&&view.ReturnCount>0&&view.OriginEventCount>0&&!carrier.Returning&&ground&&player.Context.Support.Source!=carrier.Support&&Mathf.Abs(p.x-171.5f)<.3f&&Mathf.Abs(p.y-165.66f)<.15f){Finish(name,_rode&&_carrierDisplaced&&WindAffected.Contains(carrier.name)&&life.CompletedRecoveries==0,null);return(true,keys);}}
            else if(_phase=="travel-approach"){keys=AutoJump(player,-1);if(p.x<196.2f){Phase("travel-settle",now);keys=Keys();}}
            else if(_phase=="travel-settle"){keys=BrakeAim(player,195.5f);if(ground&&Mathf.Abs(p.x-195.5f)<.25f&&Mathf.Abs(player.Context.Motor.Velocity.x)<.5f&&t>.2)Phase("carrier-approach",now);}
            else if(_phase=="falling-approach"){keys=AutoJump(player,-1,.4f);if(p.x<196.5f&&p.y>170){_waveMark=flag.GeneratedCount;Phase("falling-wave",now);}}
            else if(_phase=="falling-wave"){keys=Keys(InputKey.D,InputKey.J);if(t>.3&&flag.GeneratedCount>_waveMark)Phase("carrier-board",now);else if(t>1)throw new InvalidOperationException("Formal Falling air wave not accepted");}
            else if(_phase=="carrier-approach"){
                if(ground&&t>.2){_waveMark=flag.GeneratedCount;_carrierOriginalX=carrier.transform.position.x;Phase(travel?"carrier-wave":"carrier-rise",now);keys=travel?Keys(InputKey.A,InputKey.J):Keys(InputKey.D,InputKey.Space);}
            }
            else if(_phase=="carrier-rise"){keys=Keys(InputKey.D,InputKey.Space);if(p.y>167.2f)Phase("carrier-wave",now);else if(t>2)throw new InvalidOperationException("Original left ledge jump did not reach carrier wind height");}
            else if(_phase=="carrier-wave"){keys=Keys(travel?InputKey.A:InputKey.D,InputKey.J);if(t>.3&&flag.GeneratedCount>_waveMark)Phase("carrier-board",now);else if(t>1)throw new InvalidOperationException("Formal wave not accepted");}
            else if(_phase=="carrier-board"){
                int direction=carrier.transform.position.x>p.x?1:-1;keys=ground?AutoJump(player,direction,.4f):Aim(player,carrier.transform.position.x);
                if(carrier.HasRider){_rode=true;Phase("carrier-ride",now);keys=Keys();}
            }
            else if(_phase=="carrier-ride"){
                keys=Keys();
                if(name.StartsWith("Carrier-")){if(t>.35&&WindAffected.Contains(carrier.name)&&Mathf.Abs(carrier.transform.position.x-_carrierOriginalX)>.3f){Finish(name,_rode&&life.CompletedRecoveries==0,null);return(true,keys);}}
                else if(travel){if(p.x<188.5f&&t>.35){Phase("travel-mushroom",now);keys=Keys(InputKey.A,InputKey.Space);}}
                else {if(p.x<181&&p.y>166){Phase("falling-depart",now);keys=Keys(InputKey.A,InputKey.Space);}}
            }
            else if(_phase=="travel-refresh"){keys=Keys(InputKey.A,InputKey.J);if(t>.3&&flag.GeneratedCount>_waveMark)Phase("travel-refresh-ride",now);}
            else if(_phase=="travel-refresh-ride"){keys=BrakeAim(player,carrier.transform.position.x);if(carrier.LaunchCount>0&&p.y>136){Phase("travel-rise-jump",now);keys=Keys(InputKey.A,InputKey.Space);}else if(t>7)throw new InvalidOperationException("Actual aboard wave did not bring original carrier onto original up mushroom");}
            else if(_phase=="travel-rise-jump"){keys=t<.22?Keys(InputKey.A,InputKey.Space):Keys(InputKey.A);if(t>.22&&p.y>140&&flag.CanWave){_waveMark=flag.GeneratedCount;Phase("travel-exit-wave",now);keys=Keys(InputKey.D,InputKey.J);}}
            else if(_phase=="travel-mushroom"){keys=t<.16?Keys(InputKey.A,InputKey.Space):BrakeAim(player,184);if(Has("forest/31322592/")){Phase("travel-launch-exit",now);keys=Keys(InputKey.A);}}
            else if(_phase=="travel-launch-exit"){keys=Keys(InputKey.A);if(p.y>136.4f&&p.x<177.3f&&flag.CanWave){_waveMark=flag.GeneratedCount;Phase("travel-exit-wave",now);keys=Keys(InputKey.D,InputKey.J);}}
            else if(_phase=="travel-exit-wave"){keys=flag.InAction&&flag.ActionElapsed>.06f?Keys(InputKey.A,InputKey.J):Keys(InputKey.D,InputKey.J);if(t>.3&&flag.GeneratedCount>_waveMark)Phase("route-left",now);else if(t>1)throw new InvalidOperationException("Formal Travel exit air wave was not accepted");}
            else if(_phase=="falling-depart"){keys=t<.22?Keys(InputKey.A,InputKey.Space):Aim(player,171.5f);if(t>.22)Phase("route-left",now);}
            else if(_phase=="route-left"){
                float target=travel?166.5f:171.5f;keys=travel&&p.x<170.0f&&p.y<144.7f?AutoJump(player,-1,.24f):Aim(player,target);if(ground&&Mathf.Abs(p.x-target)<.65f&&p.y>(travel?144:165)&&t>.3){Finish(name,_rode&&life.CompletedRecoveries==0&&(!travel||Has("forest/31322592/")||CarrierLaunches.Any(x=>x.StartsWith("forest/31322592/"))),null);return(true,keys);}
            }
            if(t>18)throw new InvalidOperationException("Carrier route phase not completed: "+_phase);return(false,keys);
        }
        private static bool UpperCandidate=>CandidateRoot==WindwardTravelUpperBuilder.Root;
        private static double _fixedAt;
        private static (bool finished,InputKey[] keys) UpperEdge(string name,double now,Vector2 p,bool ground,WindwardLife life,PlayerController player)
        {
            bool fromC=name=="Upper-C-T";double t=Time.timeAsDouble-_phaseGameAt;var keys=Keys();
            var chapter=UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();string start=fromC?C:T,target=fromC?T:C;
            if(_phase=="upper-edge-out")
            {keys=Keys(fromC?InputKey.A:InputKey.D);if(chapter.CurrentRoom==target&&ground)Phase("upper-edge-settle",now);else if(t>6)throw new InvalidOperationException("Original upper mouth not crossed.");}
            else if(_phase=="upper-edge-settle")
            {if(Settle(player,fromC?201.5f:204.5f,out keys))Phase("upper-edge-arrived",now);else if(t>7)throw new InvalidOperationException("Upper destination not settled on original floor.");}
            else if(_phase=="upper-edge-arrived"){if(t>.3)Phase("upper-edge-back",now);}
            else if(_phase=="upper-edge-back")
            {keys=Keys(fromC?InputKey.D:InputKey.A);if(chapter.CurrentRoom==start&&ground)Phase("upper-edge-stable",now);else if(t>6)throw new InvalidOperationException("Original upper return not crossed.");}
            else if(_phase=="upper-edge-stable")
            {
                bool settled=Settle(player,fromC?204.5f:201.5f,out keys);var expected=WindwardFlowModule.Instance.Level.RoomTrial.graph.PhysicalNeighbors(start).Append(start).ToHashSet();
                if(settled&&t>.8&&expected.SetEquals(chapter.LoadedRoomIds))
                {Finish(name,chapter.Crossings>=2&&life.CompletedRecoveries==0&&life.DeathImpulses==0&&(fromC||chapter.LoadCount>=6&&chapter.UnloadCount>=4),null);return(true,keys);}
                if(t>10)throw new InvalidOperationException("Upper return neighbor/initial recovery lease set not stable.");
            }
            return(false,keys);
        }
        private static (bool finished,InputKey[] keys) TravelMain(string name,double now,Vector2 p,bool ground,WindwardLife life,PlayerController player)
        {
            double t=Time.timeAsDouble-_phaseGameAt,fixedTime=Time.fixedTimeAsDouble-_fixedAt,dt=Time.fixedDeltaTime;var keys=Keys();
            var flag=player.GetComponent<WindwardFlagActor>().Session;
            var carrier=UnityEngine.Object.FindObjectsByType<WindwardCarrierMotion>().Single(c=>c.name.StartsWith("forest/1682250494/"));
            bool riding=player.Context.Support.Source==carrier.Support&&carrier.HasRider;
            if(_phase=="travel-main-prefix")
            {if(Settle(player,201,out keys)&&ground){Phase("travel-main-prefix-jump",now);keys=Keys(InputKey.A,InputKey.Space);}}
            else if(_phase=="travel-main-prefix-jump")
            {
                keys=fixedTime<18*dt?Keys(InputKey.A,InputKey.Space):Keys(InputKey.A);
                if(p.x<196.5f){Phase("travel-main-prefix-land",now);keys=BrakeAim(player,195.35f);}
                else if(t>5)throw new InvalidOperationException("Original checkpoint approach did not clear right pillar.");
            }
            else if(_phase=="travel-main-prefix-land")
            {
                keys=BrakeAim(player,195.35f);
                if(ground&&Mathf.Abs(p.y-135.66f)<.12f&&Mathf.Abs(p.x-195.35f)<.13f&&Mathf.Abs(player.Context.Motor.Velocity.x)<.5f&&player.Context.Support.Source!=carrier.Support&&t>.12)
                {_carrierOriginalX=carrier.transform.position.x;Phase("travel-main-first-face",now);keys=Keys(InputKey.A);}
                else if(t>5)throw new InvalidOperationException("Original right ledge did not settle before real first wave.");
            }
            else if(_phase=="travel-main-first-face")
            {keys=Keys(InputKey.A);if(fixedTime>=2*dt&&!player.Context.Facing.FacesRight){_waveMark=flag.GeneratedCount;Phase("travel-main-wave1",now);keys=Keys(InputKey.A,InputKey.J);}else if(t>.3)throw new InvalidOperationException("Original left wave facing was not established by input.");}
            else if(_phase=="travel-main-wave1")
            {keys=Keys(InputKey.A,InputKey.J);if(flag.InAction&&flag.ActionElapsed>=.06f){Phase("travel-main-wave1-end",now);keys=Keys();}else if(t>1)throw new InvalidOperationException("First source left wave did not begin.");}
            else if(_phase=="travel-main-wave1-end")
            {if(!flag.InAction&&flag.GeneratedCount==_waveMark+1){Phase("travel-main-board-jump",now);keys=Keys(InputKey.A,InputKey.Space);}else if(t>2)throw new InvalidOperationException("First source wave count/end invalid.");}
            else if(_phase=="travel-main-board-jump")
            {keys=Keys(InputKey.A,InputKey.Space);if(fixedTime>=16*dt){Phase("travel-main-board-track",now);keys=Aim(player,carrier.transform.position.x,.1f);}}
            else if(_phase=="travel-main-board-track")
            {keys=Aim(player,carrier.transform.position.x,.1f);if(riding){_rode=true;Phase("travel-main-board-stable",now);keys=Keys();}else if(t>6)throw new InvalidOperationException("Original carrier not boarded after source wave.");}
            else if(_phase=="travel-main-board-stable")
            {if(fixedTime>=6*dt)Phase("travel-main-ride1",now);}
            else if(_phase=="travel-main-ride1")
            {
                keys=Aim(player,carrier.transform.position.x,.1f);
                if(carrier.LaunchCount>0&&riding){Phase("travel-main-launch",now);keys=Keys();}
                else if(riding&&flag.GeneratedCount==1&&!flag.InAction&&carrier.transform.position.x<188.8f&&Mathf.Abs(carrier.Support.Velocity.x)<.2f&&flag.CanWave)
                {_waveMark=flag.GeneratedCount;Phase("travel-main-wave2",now);keys=Keys(InputKey.A,InputKey.J);}
                else if(t>12)throw new InvalidOperationException("Source first wind did not reach stationary renewal opportunity with rider.");
            }
            else if(_phase=="travel-main-wave2")
            {keys=Keys(InputKey.A,InputKey.J);if(flag.InAction&&flag.ActionElapsed>=.06f){Phase("travel-main-ride2",now);keys=Keys();}else if(t>1)throw new InvalidOperationException("Second source left wave did not begin.");}
            else if(_phase=="travel-main-ride2")
            {keys=Aim(player,carrier.transform.position.x,.1f);if(carrier.LaunchCount>0&&riding){Phase("travel-main-launch",now);keys=Keys();}else if(t>10)throw new InvalidOperationException("Renewed real wind did not carry rider onto original up mushroom.");}
            else if(_phase=="travel-main-launch")
            {
                if(fixedTime>=20*dt&&carrier.transform.position.x<179.5f&&riding&&ground&&player.Context.JumpWindow.CanJump)
                {Phase("travel-main-depart",now);keys=Keys(InputKey.A,InputKey.Space);}
                else if(t>7)throw new InvalidOperationException("Original launched rider did not reach leftward departure position.");
            }
            else if(_phase=="travel-main-depart")
            {
                keys=fixedTime<16*dt?Keys(InputKey.A,InputKey.Space):Keys(InputKey.A);
                if(p.y>137&&p.x<176.5f&&flag.CanWave){_waveMark=flag.GeneratedCount;Phase("travel-main-exit-face",now);keys=Keys(InputKey.D);}
                else if(t>4)throw new InvalidOperationException("Source rider departure did not reach existing air-wave window.");
            }
            else if(_phase=="travel-main-exit-face")
            {keys=Keys(InputKey.D);if(fixedTime>=dt&&player.Context.Facing.FacesRight){Phase("travel-main-exit-wave",now);keys=Keys(InputKey.D,InputKey.J);}}
            else if(_phase=="travel-main-exit-wave")
            {keys=flag.InAction&&flag.ActionElapsed>=.06f?Keys(InputKey.A):Keys(InputKey.D,InputKey.J);if(t>.3&&flag.GeneratedCount>_waveMark)Phase("travel-main-goal",now);else if(t>1)throw new InvalidOperationException("Existing departure air wave did not generate.");}
            else if(_phase=="travel-main-goal")
            {
                keys=p.x<170&&p.y<144.7f?AutoJump(player,-1,.24f):BrakeAim(player,166.5f);
                if(ground&&p.y>144&&Settle(player,166.5f,out keys))
                {Finish(name,_rode&&carrier.LaunchCount>0&&CarrierLaunches.Any(x=>x.StartsWith("forest/31322592/"))&&life.CompletedRecoveries==0&&life.DeathImpulses==0,null);return(true,keys);}
                if(t>12)throw new InvalidOperationException("Original left upper support not reached and stabilized.");
            }
            return(false,keys);
        }

    }
}
