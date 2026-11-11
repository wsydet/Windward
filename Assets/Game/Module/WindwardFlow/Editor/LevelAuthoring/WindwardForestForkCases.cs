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
    public static partial class WindwardForestForkAcceptance
    {
        private const string F="wwr-forest-11dbc64b059c3201",L="wwr-forest-ec85df5390f4b76a",D="wwr-forest-9e2f1d664212f5a5";
        private const string LCheckpoint="forest/521500712/6271823670815076622/checkpoint-9025530827235013759",DCheckpoint="forest/1547666139/6271823670815076622/checkpoint-9025530827235013759";
        public static readonly Dictionary<string,Vector2> LocalPoints=new(){
            {"Platform-D",new(180,89.66f)},{"D-178",new(175.5f,89.66f)},{"D-192",new(185.5f,77.66f)},
            {"D-203L",new(200.5f,78.66f)},{"D-203R",new(207.5f,86.66f)},{"D-203Low",new(200.5f,78.66f)},{"D-205",new(207.5f,78.66f)},
            {"Wind-D",new(207.5f,78.66f)},{"Pickup-L",new(171,110.66f)}
        };
        private static double _stepSettledAt=-1;
        private static readonly Dictionary<string,string> DandelionSources=new(){
            {"D-178","forest/1225952782/"},{"D-192","forest/1202079908/"},{"D-203L","forest/584422933/"},
            {"D-203R","forest/313498079/"},{"D-203Low","forest/1070059494/"},{"D-205","forest/1332977773/"}
        };
        private static readonly List<(CollapsingPlatform2D source,Action<CollapsingPlatformPhase> callback)> PlatformSubs=new();
        private static readonly List<(WindwardDandelion source,Action<PlayerLaunchTarget2D> callback)> DandelionSubs=new();
        private static readonly Dictionary<string,int> Cycles=new();
        private static readonly List<object> PlatformEvents=new();
        private static readonly HashSet<string> WindAffected=new();
        private static bool _rode,_windOccupied,_duplicateRejected,_reloadDone;
        private static string _reloadError;
        private static void ResetMain(){_stepSettledAt=-1;_rode=_windOccupied=_duplicateRejected=_reloadDone=false;_reloadError=null;Cycles.Clear();PlatformEvents.Clear();WindAffected.Clear();}
        private static InputKey[] Keys(params InputKey[] keys)=>keys;
        private static InputKey[] Aim(PlayerController player,float x){float stop=player.Context.Motor.Position.x+player.Context.Motor.Velocity.x*.12f;return stop>x+.1f?Keys(InputKey.A):stop<x-.1f?Keys(InputKey.D):Keys();}
        private static string ExpectedCamera(string room)=>room switch{F=>"forest/237546509/",L=>"forest/521500712/",D=>"forest/1547666139/",_=>"forest/"};
        private static string InitialPhase(string name)=>States.Contains(name)?"ability-wait":name.StartsWith("Death-")?"hazard":name=="Platform-D"?"platform":DandelionSources.ContainsKey(name)?"dandelion":name=="Wind-D"?"wind-face":name=="Pickup-L"?"pickup":name=="F-D"?"seam-east":name=="F-L"||name=="F-L-MainAdjacent"?"up-approach":name=="L-MainSingle"?"l-cross-approach":"d-first";
        private static void ConfigureStart(string name,out WindwardLevel level,out EmberLevelStartMode mode,out Vector2 point,out string checkpoint)
        {
            string label=States.Contains(name)?name:name switch{
                "F-L" or "F-L-MainAdjacent"=>"FlyingMantis_Top_Adjacent_Ready","F-D"=>"FlyingMantis_Right_Adjacent_Ready",
                "Death-L"=>"LonelySticker_Bottom_Adjacent_Ready","L-MainSingle" or "Pickup-L"=>"LonelySticker_Bottom_Single_Ready",
                _=>"DandelionBounce_Left_Single_Ready"};
            level=AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardForestForkBuilder.Root+"/"+label+"_Level.asset"));
            if(level==null)throw new InvalidOperationException("Missing preset "+label);
            point=LocalPoints.TryGetValue(name,out var p)?p:level.PlayerConfig.Spawn;
            mode=LocalPoints.ContainsKey(name)?EmberLevelStartMode.Position:EmberLevelStartMode.Entrance;checkpoint=null;
            if(name.StartsWith("Death-")){mode=EmberLevelStartMode.Checkpoint;checkpoint=name=="Death-L"?LCheckpoint:DCheckpoint;}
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
        private static object MechanismResult()=>new{cycles=Cycles,platformEvents=PlatformEvents.ToArray(),windAffected=WindAffected.ToArray(),windOccupied=_windOccupied,duplicateRejected=_duplicateRejected,reloadError=_reloadError};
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
            foreach(var d in UnityEngine.Object.FindObjectsByType<WindwardDandelion>())if(d.InWind)WindAffected.Add(d.name);
            if(_phase=="ability-wait"){if(ground&&t>.3)Phase("ability",now);}
            else if(_phase=="ability"){
                if(t>.2&&t<.4)keys=Keys(InputKey.J);
                if(t>2.3){Finish(name,flag.WaveUnlocked==!name.EndsWith("Locked")&&(flag.GeneratedCount>0)==name.EndsWith("Ready")&&ground&&chapter.LoadedRoomIds.Length==1&&life.CompletedRecoveries==0,null);return(true,keys);}
            }
            else if(_phase=="platform"){
                if(Cycles.Any(c=>c.Key.StartsWith("forest/880314573/")&&c.Value==4)){Finish(name,!life.IsDying&&life.CompletedRecoveries==0,null);return(true,keys);}
                if(Cycles.Any(c=>c.Key.StartsWith("forest/880314573/")&&c.Value>=2))keys=Aim(player,185.5f);
            }
            else if(_phase=="dandelion"){
                if(name=="D-178")keys=Aim(player,178.75f);
                if(name=="D-192")keys=t<.3?Keys(InputKey.D,InputKey.Space):Aim(player,192);
                if(name=="D-203L")keys=t<.15?Keys(InputKey.D,InputKey.Space):Aim(player,202).Concat(t<.35?Keys(InputKey.Space):Keys()).ToArray();
                if(name=="D-203R")keys=Aim(player,205.6f);
                if(name=="D-203Low")keys=Keys(InputKey.D);
                if(name=="D-205")keys=Keys(InputKey.A);
                if(Launched.Any(x=>x.StartsWith(DandelionSources[name])))Phase("launched",now);
                else if(Launched.Any())throw new InvalidOperationException("A different original launch source was contacted: "+string.Join(",",Launched));
            }
            else if(_phase=="launched"){if(t>.08){Finish(name,!life.IsDying&&life.CompletedRecoveries==0&&player.Context.Motor.Velocity.y>0,null);return(true,keys);}}
            else if(_phase.StartsWith("wind-")){
                var target=UnityEngine.Object.FindObjectsByType<WindwardDandelion>().Single(d=>d.name.StartsWith("forest/1332977773/"));
                if(_phase=="wind-face"){if(t<.08)keys=Keys(InputKey.A);else if(ground)Phase("wind-generate",now);}
                else if(_phase=="wind-generate"){keys=Keys(InputKey.J);if(flag.GeneratedCount>0)Phase("wind-enter",now);}
                else if(_phase=="wind-enter"){keys=Aim(player,205.7f);if(target.Occupied&&!target.LaunchEnabled)Phase("wind-occupied",now);}
                else if(_phase=="wind-occupied"){keys=Aim(player,205.7f);if(!target.InWind&&target.Occupied&&!target.LaunchEnabled){_windOccupied=true;Phase("wind-exit",now);}}
                else if(_phase=="wind-exit"){keys=Aim(player,207.5f);if(p.x>207.1f&&!target.Occupied&&target.LaunchEnabled){Finish(name,_windOccupied&&WindAffected.Contains(target.name)&&life.CompletedRecoveries==0,null);return(true,keys);}}
            }
            else if(_phase=="pickup"){
                var pickup=UnityEngine.Object.FindObjectsByType<WindwardStickerPickup>().Single(x=>x.PickupId=="forest-sticker-7");
                if(pickup.Collected&&pickup.LastSaveSucceeded){_duplicateRejected=!pickup.TryCollect(life);Phase("reload",now);Reload(flow.Level).Forget();}
            }
            else if(_phase=="reload"){if(_reloadError!=null)throw new InvalidOperationException(_reloadError);if(_reloadDone)Phase("continued",now);}
            else if(_phase=="continued"){
                if(t<.06)keys=Keys(InputKey.D);
                if(t>1&&ground){bool pass=flow.RunId==_initialRun;
                    if(name.StartsWith("Death-"))pass&=DeathContacts.Count>0&&_recoveries==1&&_deathImpulses==1&&life.Recovery.Checkpoint?.CheckpointId==(name=="Death-L"?LCheckpoint:DCheckpoint);
                    if(name=="Pickup-L"){var progress=flow.ReadProgressSnapshot().Progress;pass&=_duplicateRejected&&progress.collectedPickupIds.Count(x=>x=="forest-sticker-7")==1&&progress.bag.Count(x=>x.instanceId=="pickup:forest-sticker-7")==1;}
                    Finish(name,pass,null);return(true,keys);}
            }
            else if(_phase=="hazard"){
                if(name=="Death-L"){keys=Aim(player,158);if(p.y<94)Phase("hazard-f-upper",now);}
                else{keys=Keys(InputKey.D);if(player.Context.ContactWall!=0&&t%1<.3)keys=Keys(InputKey.D,InputKey.Space);if(p.x>176.5f)keys=Aim(player,177.1f);}
                if(life.IsDying)Phase("recover",now);
            }
            else if(_phase=="hazard-f-upper"){keys=Aim(player,148.7f);if(life.IsDying)Phase("recover",now);}
            else if(_phase=="recover"){if(life.CompletedRecoveries>0&&!life.IsDying&&!life.IsRebirthing&&ground){Phase("reload",now);Reload(flow.Level).Forget();}}
            else if(_phase=="seam-east"){keys=Keys(InputKey.D);if(p.x>170.1f&&p.x<171.7f&&t%1<.4)keys=Keys(InputKey.D,InputKey.Space);if(p.x>172.5f&&ground)Phase("seam-east-settle",now);}
            else if(_phase=="seam-east-settle"){if(t>.5)Phase("seam-west",now);}
            else if(_phase=="seam-west"){keys=Keys(InputKey.A);if(p.x<171.8f&&p.x>170.2f&&t%1<.4)keys=Keys(InputKey.A,InputKey.Space);if(p.x<170.2f&&ground)Phase("seam-west-settle",now);}
            else if(_phase=="seam-west-settle"){if(t>.5){Finish(name,chapter.Crossings>=2&&chapter.CurrentRoom==F&&chapter.UnloadCount>=1,null);return(true,keys);}}
            else if(_phase.StartsWith("up-")||_phase.StartsWith("return-"))return VerticalRoute(name,now,p,ground,flow,life,player,chapter);
            else if(name=="L-MainSingle"||name=="F-L-MainAdjacent")return LonelyRoute(name,now,p,ground,flow,life,player,chapter);
            else if(name=="D-MainSingle")return DandelionRoute(name,now,p,ground,flow,life,player,chapter);
            return(false,keys);
        }
        private static (bool finished,InputKey[] keys) VerticalRoute(string name,double now,Vector2 p,bool ground,WindwardFlowModule flow,WindwardLife life,PlayerController player,WindwardRoomChapterParticipant chapter)
        {
            double t=Time.timeAsDouble-_phaseGameAt;var keys=Keys();
            if(_phase=="up-approach"){keys=Aim(player,158.2f);if(ground&&p.x>157.8f){Phase("up-jump",now);keys=Keys(InputKey.D,InputKey.Space);}}
            else if(_phase=="up-jump"){
                keys=t<.3?Keys(InputKey.D,InputKey.Space):Keys(InputKey.D);
                if(t>.32&&player.Context.ContactWall>0)Phase("up-release",now);
                if(p.y>96.8f)Phase("up-land",now);
            }
            else if(_phase=="up-release"){keys=Keys(InputKey.D);if(t>.06){Phase("up-wall",now);keys=Keys(InputKey.D,InputKey.Space);}}
            else if(_phase=="up-wall"){keys=t<.35?Keys(InputKey.D,InputKey.Space):Aim(player,159.5f);if(p.y>96.8f)Phase("up-land",now);else if(t>2)throw new InvalidOperationException("Original upper wall jump did not cross portal");}
            else if(_phase=="up-land"){keys=Aim(player,159.5f);if(ground&&chapter.CurrentRoom==L)Phase("up-left-release",now);}
            else if(_phase=="up-left-release"){keys=Keys(InputKey.A);if(t>.08)Phase("up-left-jump",now);}
            else if(_phase=="up-left-jump"){keys=Aim(player,154.64f).Concat(t<.45?Keys(InputKey.Space):Keys()).ToArray();if(ground&&p.x<155.5f&&life.Recovery.Checkpoint?.CheckpointId==LCheckpoint)Phase("up-settle",now);}
            else if(_phase=="up-settle"){if(t>.4)Phase(name=="F-L"?"return-gap":"l-cross-approach",now);}
            else if(_phase=="return-gap"){keys=Aim(player,158);if(p.y<94)Phase("return-land",now);else if(t>2&&ground&&p.x>157.4f&&p.x<158.6f)throw new InvalidOperationException("Original one-way bridge blocks the declared return gap; record a candidate seam normalization before retrying.");}
            else if(_phase=="return-land"){keys=Aim(player,155);if(ground&&chapter.CurrentRoom==F&&p.y<92){Finish(name,chapter.Crossings>=2&&chapter.UnloadCount>=1,null);return(true,keys);}}
            return(false,keys);
        }
        private static (bool finished,InputKey[] keys) LonelyRoute(string name,double now,Vector2 p,bool ground,WindwardFlowModule flow,WindwardLife life,PlayerController player,WindwardRoomChapterParticipant chapter)
        {
            double t=Time.timeAsDouble-_phaseGameAt;double game=Time.timeAsDouble;var keys=Keys();
            if(_phase=="l-cross-approach"){keys=Aim(player,156);if(ground&&p.x>155.6f)Phase("l-cross-jump",now);}
            else if(_phase=="l-cross-jump"){keys=Aim(player,164).Concat(t<.4?Keys(InputKey.Space):Keys()).ToArray();if(ground&&p.x>162.5f)Phase("l-step-release",now);}
            else if(_phase=="l-step-release"){if(t>.1)Phase("l-pillar-jump",now);}
            else if(_phase=="l-pillar-jump"){
                keys=Aim(player,168.5f).Concat(t<.35?Keys(InputKey.Space):Keys()).ToArray();
                if(t>.38&&player.Context.ContactWall>0)Phase("l-wall-release",now);else if(t>.6&&ground&&p.x>167.5f)Phase("l-step2-release",now);
            }
            else if(_phase=="l-step2-release"){keys=Aim(player,168.1f);if(t>.12&&ground&&Mathf.Abs(p.x-168.1f)<.16f&&Mathf.Abs(player.Context.Motor.Velocity.x)<.6f){Phase("l-step2-jump",now);keys=Keys(InputKey.Space);}else if(t>6)throw new InvalidOperationException("Could not settle to the original pillar approach");}
            else if(_phase=="l-step2-jump"){
                keys=p.y<102.9f?Keys(InputKey.Space):Keys(InputKey.D,InputKey.Space);
                if(player.Context.ContactWall>0&&p.y>102)Phase("l-wall-release",now);
                else if(t>1)throw new InvalidOperationException("Fresh step jump did not contact original pillar");
            }
            else if(_phase=="l-wall-release"){keys=Keys(InputKey.D);if(t>.08)Phase("l-wall-jump",now);}
            else if(_phase=="l-wall-jump"){
                keys=t<.32?Keys(InputKey.D,InputKey.Space):Aim(player,168.5f);
                if(p.y>105.5f&&player.Context.Motor.Velocity.y<5)Phase("l-wall-release2",now);
                else if(t>1.5)throw new InvalidOperationException("Original wall jump did not reach the planned air flag height");
            }
            else if(_phase=="l-wall-release2"){keys=Keys(InputKey.D);if(t>.08)Phase("l-wall-jump2",now);}
            else if(_phase=="l-wall-jump2"){
                keys=Keys(InputKey.D,InputKey.Space);
                if(p.y>109.5f&&player.Context.Motor.Velocity.y<4&&player.GetComponent<WindwardFlagActor>().Session.CanWave)Phase("l-flag-face",now);
                else if(p.y>110.8f)Phase("l-collect",now);
                else if(t>1)throw new InvalidOperationException("Second original wall jump did not clear pillar top");
            }
            else if(_phase=="l-flag-face"){keys=Keys(InputKey.A);if(t>.06)Phase("l-flag-rise",now);}
            else if(_phase=="l-flag-rise"){
                keys=Keys(InputKey.A,InputKey.J);
                if(player.GetComponent<WindwardFlagActor>().Session.GeneratedCount>0)Phase("l-flag-land",now);
                else if(t>.8)throw new InvalidOperationException("Existing air flag field was not generated");
            }
            else if(_phase=="l-flag-land"){
                keys=Aim(player,171);if(p.y>110.8f)Phase("l-collect",now);
                else if(t>2)throw new InvalidOperationException("Existing air flag did not clear the original pillar");
            }
            else if(_phase=="l-collect"){
                keys=Aim(player,171);var pickup=UnityEngine.Object.FindObjectsByType<WindwardStickerPickup>().Single(x=>x.PickupId=="forest-sticker-7");
                if(ground&&p.y>110&&pickup.Collected&&pickup.LastSaveSucceeded){Finish(name,chapter.CurrentRoom==L&&life.CompletedRecoveries==0&&(name=="L-MainSingle"||chapter.Crossings>=1),null);return(true,keys);}
            }
            return(false,keys);
        }
        private static (bool finished,InputKey[] keys) DandelionRoute(string name,double now,Vector2 p,bool ground,WindwardFlowModule flow,WindwardLife life,PlayerController player,WindwardRoomChapterParticipant chapter)
        {
            double t=Time.timeAsDouble-_phaseGameAt;var keys=Keys();var flag=player.GetComponent<WindwardFlagActor>().Session;
            if(_phase=="d-first"){keys=Aim(player,178.75f);if(Launched.Any(x=>x.StartsWith("forest/1225952782/")))Phase("d-middle-ground",now);}
            else if(_phase=="d-middle-ground"){
                keys=Aim(player,187.1f);if(ground&&p.x>186.6f)Phase("d-middle-release",now);
                else if(ground&&p.x>184&&player.Context.ContactWall>0){Phase("d-middle-step",now);keys=Keys(InputKey.D,InputKey.Space);}
            }
            else if(_phase=="d-middle-step"){
                keys=Aim(player,187.1f).Concat(t<.3?Keys(InputKey.Space):Keys()).ToArray();
                if(ground&&p.x>185.5f&&t>.35)Phase("d-middle-release",now);
                else if(t>3)throw new InvalidOperationException("Original middle step was not reached");
            }
            else if(_phase=="d-middle-release"){
                float distance=187.1f-p.x;float vx=player.Context.Motor.Velocity.x;
                keys=Mathf.Abs(distance)<.13f||Mathf.Abs(distance)<.6f&&Mathf.Abs(vx)>1.5f?Keys():distance>0?Keys(InputKey.D):Keys(InputKey.A);
                bool settled=ground&&Mathf.Abs(distance)<.18f&&Mathf.Abs(vx)<.5f&&Mathf.Abs(player.Context.Input.Horizontal)<.01f;
                if(!settled)_stepSettledAt=-1;else if(_stepSettledAt<0)_stepSettledAt=Time.timeAsDouble;
                else if(Time.timeAsDouble-_stepSettledAt>.2){Phase("d-middle-jump",now);keys=Keys(InputKey.D,InputKey.Space);}
                if(t>8)throw new InvalidOperationException("Original launch step did not settle");
            }
            else if(_phase=="d-middle-jump"){keys=(p.x<191.6f?Keys(InputKey.D):Aim(player,192)).Concat(t<.4?Keys(InputKey.Space):Keys()).ToArray();if(Launched.Any(x=>x.StartsWith("forest/1202079908/")))Phase("d-right-ground",now);}
            else if(_phase=="d-right-ground"){
                keys=Aim(player,200.5f);
                if(t>.1&&p.x<191&&player.Context.Motor.Velocity.x < -5)throw new InvalidOperationException("Original middle dandelion launched left; central approach not reached");
                if(p.x>193.5f&&p.x<197&&p.y>80&&player.Context.Motor.Velocity.y<5&&flag.CanWave)Phase("d-midflag-face",now);
                if(ground&&p.x>199.8f&&p.y<80)Phase("d-right-face",now);
            }
            else if(_phase=="d-midflag-face"){keys=Keys(InputKey.A);if(t>.06)Phase("d-midflag",now);}
            else if(_phase=="d-midflag"){
                keys=Keys(InputKey.A,InputKey.J);if(flag.GeneratedCount>0)Phase("d-midflag-land",now);
                else if(t>.8)throw new InvalidOperationException("Middle gap air flag did not start");
            }
            else if(_phase=="d-midflag-land"){keys=Aim(player,200.5f);if(ground&&p.x>199.8f&&p.y<80)Phase("d-right-face",now);}
            else if(_phase=="d-right-face"){keys=Keys(InputKey.D);if(t>.06)Phase("d-right-wave",now);}
            else if(_phase=="d-right-wave"){keys=Keys(InputKey.J);if(flag.GeneratedCount>1&&!flag.InAction)Phase("d-cross-cluster",now);}
            else if(_phase=="d-cross-cluster"){keys=Aim(player,207.5f);if(ground&&p.x>207&&p.y<80)Phase("d-rise-release",now);}
            else if(_phase=="d-rise-release"){
                keys=Aim(player,208.2f);
                if(t>.15&&ground&&Mathf.Abs(p.x-208.2f)<.18f&&Mathf.Abs(player.Context.Motor.Velocity.x)<.6f){Phase("d-right-jump",now);keys=Keys(InputKey.D,InputKey.Space);}
                else if(t>6)throw new InvalidOperationException("Could not settle by original right wall");
            }
            else if(_phase=="d-right-jump"){
                keys=Keys(InputKey.D,InputKey.Space);
                if(player.Context.ContactWall>0&&p.y>81.5f)Phase("d-right-wall-release",now);
                else if(t>1.2)throw new InvalidOperationException("Original right wall was not reached");
            }
            else if(_phase=="d-right-wall-release"){keys=Keys(InputKey.D);if(t>.08){Phase("d-right-wall-jump",now);keys=Keys(InputKey.D,InputKey.Space);}}
            else if(_phase=="d-right-wall-jump"){
                keys=t<.32?Keys(InputKey.D,InputKey.Space):Aim(player,207.5f);
                if(p.y>85&&player.Context.Motor.Velocity.y<5&&flag.CanWave)Phase("d-right-flag-face",now);
                else if(t>1.5)throw new InvalidOperationException("Original right wall jump did not reach air flag height");
            }
            else if(_phase=="d-right-flag-face"){keys=Keys(InputKey.A);if(t>.06)Phase("d-right-flag",now);}
            else if(_phase=="d-right-flag"){
                keys=Keys(InputKey.A,InputKey.J);if(flag.GeneratedCount>2)Phase("d-right-final-land",now);
                else if(t>.8)throw new InvalidOperationException("Final original air flag did not generate");
            }
            else if(_phase=="d-right-final-land"){
                keys=Aim(player,207.5f);
                if(ground&&p.x>207&&p.y>86){Finish(name,chapter.CurrentRoom==D&&life.CompletedRecoveries==0&&Launched.Any(x=>x.StartsWith("forest/1225952782/"))&&Launched.Any(x=>x.StartsWith("forest/1202079908/")),null);return(true,keys);}
                else if(t>3)throw new InvalidOperationException("Did not land on original right upper support");
            }
            return(false,keys);
        }
    }
}
