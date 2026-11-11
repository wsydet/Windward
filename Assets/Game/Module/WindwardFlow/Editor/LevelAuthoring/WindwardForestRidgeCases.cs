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
using InputKey = UnityEngine.InputSystem.Key;

namespace Game.WindwardFlow.Editor
{
    public static partial class WindwardForestRidgeAcceptance
    {
        private const string O="wwr-forest-2df1548254742f3d", K="wwr-forest-bec59908c3ed3e6f", F="wwr-forest-11dbc64b059c3201";
        private static readonly string[] Checkpoints={"forest/754588450/6271823670815076622/checkpoint-9025530827235013759","forest/149414978/checkpoint-9025530827235013759","forest/237546509/6271823670815076622/checkpoint-9025530827235013759","forest/624774542/checkpoint-9025530827235013759"};
        public static readonly Dictionary<string,Vector2> LocalPoints=new(){
            {"Platform-K0",new(97.5f,87.66f)},{"Platform-K1",new(109.5f,93.66f)},{"Platform-F",new(140.5f,90.66f)},
            {"Mushroom-K110",new(103.5f,83.66f)},{"Mushroom-K116",new(109.5f,93.66f)},
            {"Mushroom-F143",new(140.5f,90.66f)},{"Mushroom-F156",new(164,85.66f)},{"Mushroom-F161",new(164,85.66f)},
            {"Carrier-F",new(135.5f,88.66f)},{"Pickup-K",new(97.5f,87.66f)}
        };
        private static bool _rode,_carrierDriven,_duplicateRejected,_reloadDone;
        private static string _reloadError;
        private static int _wall;
        private static readonly HashSet<string> Stepped=new();
        private static readonly HashSet<string> CarrierLaunched=new();
        private static readonly Dictionary<string,int> Cycles=new();
        private static readonly List<object> PlatformEvents=new();
        private static readonly List<(CollapsingPlatform2D source,Action<CollapsingPlatformPhase> callback)> PlatformSubs=new();
        private static readonly List<(WindwardMushroom source,Action<WindwardCarrierMotion> callback)> CarrierSubs=new();
        private static void ResetMain(){_rode=_carrierDriven=_duplicateRejected=_reloadDone=false;_reloadError=null;_wall=0;Stepped.Clear();CarrierLaunched.Clear();Cycles.Clear();PlatformEvents.Clear();ResetFlyingRecipe();}
        private static void ObservePlatforms(){foreach(var p in UnityEngine.Object.FindObjectsByType<CollapsingPlatform2D>()){
            var source=p;string id=p.StableId;Cycles[id]=p.Phase==CollapsingPlatformPhase.Counting?1:0;
            Action<CollapsingPlatformPhase> cb=phase=>{if(phase==CollapsingPlatformPhase.Counting){Stepped.Add(id);Cycles[id]=1;}else if(phase==CollapsingPlatformPhase.Hidden&&Cycles[id]==1)Cycles[id]=2;else if(phase==CollapsingPlatformPhase.WaitingForClearance&&Cycles[id]==2)Cycles[id]=3;else if(phase==CollapsingPlatformPhase.Ready&&Cycles[id]==3)Cycles[id]=4;PlatformEvents.Add(new{elapsed=EditorApplication.timeSinceStartup-_at,id,phase=phase.ToString(),cycle=Cycles[id]});};p.PhaseChanged+=cb;PlatformSubs.Add((p,cb));}}
        private static void ReleasePlatforms(){foreach(var p in PlatformSubs)if(p.source!=null)p.source.PhaseChanged-=p.callback;PlatformSubs.Clear();}
        private static void ObserveCarriers(){foreach(var m in UnityEngine.Object.FindObjectsByType<WindwardMushroom>()){
            var source=m;Action<WindwardCarrierMotion> cb=c=>{CarrierLaunched.Add(source.name);LaunchEvents.Add(new{source=source.name,target="carrier",elapsed=EditorApplication.timeSinceStartup-_at,x=c.transform.position.x,y=c.transform.position.y});};m.CarrierLaunched+=cb;CarrierSubs.Add((m,cb));}}
        private static void ReleaseCarriers(){foreach(var m in CarrierSubs)if(m.source!=null)m.source.CarrierLaunched-=m.callback;CarrierSubs.Clear();}
        private static string ExpectedCamera(string id)=>id switch{O=>"forest/828152402/",K=>"forest/754588450/",F=>"forest/237546509/","wwr-forest-7553d1e6c32e272b"=>"forest/1820702166/",_=>"forest/"};
        private static InputKey[] Keys(params InputKey[] keys)=>keys;
        private static InputKey[] Aim(PlayerController player,float x){float stop=player.Context.Motor.Position.x+player.Context.Motor.Velocity.x*.12f;return stop>x+.12f?Keys(InputKey.A):stop<x-.12f?Keys(InputKey.D):Keys();}
        private static string InitialPhase(string name)=>States.Contains(name)?"ability-wait":name.StartsWith("Death-")?"hazard":name.StartsWith("Platform-")?"platform":name.StartsWith("Mushroom-")?"mushroom":name=="Carrier-F"?"carrier-approach":name=="Pickup-K"?"pickup-jump":name=="O-K"?"shaft-approach":name=="K-F"?"seam-east":name.StartsWith("K-Main")?"k-low-run":"f-low-run";
        private static void ConfigureStart(string name,out WindwardLevel level,out EmberLevelStartMode mode,out Vector2 point,out string cp)
        {
            string label=States.Contains(name)?name:name switch{"O-K"=>"BounceOtherWay_Top_Adjacent_Ready","K-F"=>"StickerBehind_Right_Adjacent_Ready","K-MainAdjacent"=>"StickerBehind_Bottom_Adjacent_Ready",_ when name.Contains("F")&&!name.Contains("K")=>"FlyingMantis_Left_Single_Ready",_=>"StickerBehind_Bottom_Single_Ready"};
            level=AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardForestRidgeBuilder.Root+"/"+label+"_Level.asset"));
            if(level==null)throw new InvalidOperationException("Missing preset "+label);
            point=LocalPoints.TryGetValue(name,out var local)?local:level.PlayerConfig.Spawn;mode=EmberLevelStartMode.Position;cp=null;
            if(name.StartsWith("Death-")){int index=name[6]=='K'?name[7]-'0':2+name[7]-'0';cp=Checkpoints[index];mode=EmberLevelStartMode.Checkpoint;}
        }
        private static async UniTaskVoid Reload(WindwardLevel level){int generation=_caseGeneration;Func<bool> owns=()=>generation==_caseGeneration&&EditorApplication.isPlaying&&!SessionState.GetBool(Key+".Stopping",false);try{
            ReleasePlatforms();ReleaseCarriers();foreach(var s in Subscriptions)if(s.source!=null)s.source.Launched-=s.callback;Subscriptions.Clear();
            if(_player!=null&&_healthChanged!=null)_player.Context.Health.Changed-=_healthChanged;
            if(_actions!=null)_actions.devices=_previous==null?null:new UnityEngine.InputSystem.Utilities.ReadOnlyArray<UnityEngine.InputSystem.InputDevice>(_previous);
            if(_keyboard!=null&&_keyboard.added)UnityEngine.InputSystem.InputSystem.RemoveDevice(_keyboard);_keyboard=null;_actions=null;_player=null;
            var flow=WindwardFlowModule.Instance;if(!await flow.RequestReturnAsync())throw new InvalidOperationException(flow.LastError);if(!owns())return;if(!await flow.ContinueAsync(level))throw new InvalidOperationException(flow.LastError);if(!owns())return;
            Observe();_reloadDone=true;
        }catch(Exception e){if(owns())_reloadError=e.ToString();}}
        private static (bool finished,InputKey[] keys) MainRoute(string name,double now,Vector2 p,bool ground,WindwardFlowModule flow,WindwardLife life,PlayerController player)
        {
            double t=Time.timeAsDouble-_phaseGameAt;var flag=player.GetComponent<WindwardFlagActor>().Session;var keys=Keys();
            var chapter=UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();
            var mantis=UnityEngine.Object.FindObjectsByType<WindwardCarrierMotion>().FirstOrDefault(c=>c.name.StartsWith("forest/282293835/"));
            ObserveCarrierWind(mantis);
            if(name=="Carrier-F")return FlyingRecipe(name,now,p,ground,flow,life,player,mantis);
            if(_phase=="ability-wait"){if(ground&&t>.4)Phase("ability",now);}
            else if(_phase=="ability"){
                if(t>.2&&t<.4)keys=Keys(InputKey.J);
                if(t>2.3){Finish(name,flag.WaveUnlocked==!name.EndsWith("Locked")&&(flag.GeneratedCount>0)==name.EndsWith("Ready")&&ground&&chapter.LoadedRoomIds.Length==1&&life.CompletedRecoveries==0,null);return(true,keys);}
            }
            else if(_phase=="platform"){
                string prefix=name=="Platform-K0"?"forest/106561083/":name=="Platform-K1"?"forest/294689761/":"forest/177000620/";
                if(Cycles.Any(c=>c.Key.StartsWith(prefix)&&c.Value==4)){Finish(name,true,null);return(true,keys);}
            }
            else if(_phase=="hazard"){
                bool left=name.EndsWith("1");keys=Keys(left?InputKey.A:InputKey.D);
                if(name=="Death-K0"&&t<.38)keys=Keys(InputKey.D,InputKey.Space);
                if(name=="Death-K0"&&player.Context.ContactWall!=0&&t%1<.3)keys=Keys(InputKey.D,InputKey.Space);
                if(name=="Death-K0"&&p.x>104.9f)keys=Aim(player,106);
                if(name=="Death-F0"){keys=p.y<85?Aim(player,139.3f):t<.5?Keys(InputKey.D,InputKey.Space):Keys(InputKey.D);}
                if(life.IsDying)Phase("recover",now);
            }
            else if(_phase=="recover"){
                if(life.CompletedRecoveries>0&&!life.IsDying&&!life.IsRebirthing&&ground){Phase("reload",now);Reload(flow.Level).Forget();}
            }
            else if(_phase=="reload"){if(_reloadError!=null)throw new InvalidOperationException(_reloadError);if(_reloadDone)Phase("continued",now);}
            else if(_phase=="continued"){
                if(t<.08)keys=Keys(InputKey.D);
                if(t>1&&ground){bool pass=flow.RunId==_initialRun;
                    if(name.StartsWith("Death-")){int index=name[6]=='K'?name[7]-'0':2+name[7]-'0';pass&=DeathContacts.Count>0&&_recoveries==1&&_deathImpulses==1&&life.Recovery.Checkpoint?.CheckpointId==Checkpoints[index];}
                    if(name=="Pickup-K")pass&=_duplicateRejected&&flow.ReadProgressSnapshot().Progress.collectedPickupIds.Count(x=>x=="forest-sticker-6")==1&&flow.ReadProgressSnapshot().Progress.bag.Count(x=>x.instanceId=="pickup:forest-sticker-6")==1;
                    Finish(name,pass,null);return(true,keys);}
            }
            else if(_phase=="seam-east"){keys=Keys(InputKey.D);if(p.x>133.2f&&ground)Phase("seam-east-settle",now);}
            else if(_phase=="seam-east-settle"){if(t>.8)Phase("seam-west",now);}
            else if(_phase=="seam-west"){keys=Keys(InputKey.A);if(p.x<130.1f&&ground)Phase("seam-west-settle",now);}
            else if(_phase=="seam-west-settle"){if(t>.8){Finish(name,chapter.Crossings>=2&&chapter.LoadCount>=4&&chapter.UnloadCount>=1&&chapter.CurrentRoom==K,null);return(true,keys);}}
            else if(_phase=="shaft-approach"){keys=Aim(player,96.5f);if(ground&&t>.3)Phase("shaft-boost",now);}
            else if(_phase=="shaft-boost"){
                keys=t<.25?Keys(InputKey.Space):t<.6?Keys(InputKey.D,InputKey.J,InputKey.Space):Keys(InputKey.A);
                if(!flag.InAction&&player.Context.ContactWall!=0&&p.y>70){_wall=player.Context.ContactWall;Phase("shaft-release",now);}
            }
            else if(_phase=="shaft-release"){keys=Keys(_wall>0?InputKey.D:InputKey.A);if(t>.06)Phase("shaft-jump",now);}
            else if(_phase=="shaft-jump"){
                keys=Keys((t<.12?_wall:-_wall)>0?InputKey.D:InputKey.A,InputKey.Space);
                if(p.y>82.1f)Phase("shaft-top",now);else if(t>.14&&player.Context.ContactWall!=0&&player.Context.ContactWall!=_wall){_wall=player.Context.ContactWall;Phase("shaft-release",now);}
            }
            else if(_phase=="shaft-top"){keys=Aim(player,97.5f);if(ground&&chapter.CurrentRoom==K)Phase("shaft-settle",now);}
            else if(_phase=="shaft-settle"){if(t>.8)Phase("shaft-down",now);}
            else if(_phase=="shaft-down"){keys=Aim(player,95);if(p.y<76)Phase("shaft-bottom",now);}
            else if(_phase=="shaft-bottom"){keys=Aim(player,96.5f);if(t>.8&&ground&&chapter.CurrentRoom==O){Finish(name,chapter.Crossings>=2&&chapter.UnloadCount>=1,null);return(true,keys);}}
            else if(_phase=="mushroom"){
                if(name=="Mushroom-K110")keys=t<.3?Keys(InputKey.D,InputKey.Space):t<.5?Keys(InputKey.A,InputKey.J,InputKey.Space):Aim(player,110);
                else if(name=="Mushroom-K116")keys=Aim(player,116);
                else if(name=="Mushroom-F156")keys=Aim(player,156);
                else if(name=="Mushroom-F143")keys=Keys();
                else if(name=="Mushroom-F161")keys=p.x>160.1f?Keys(InputKey.A):Aim(player,160.1f);
                else keys=Keys(InputKey.D);
                string prefix=name switch{"Mushroom-K110"=>"forest/1325978952/","Mushroom-K116"=>"forest/329732681/","Mushroom-F143"=>"forest/948052429/","Mushroom-F156"=>"forest/792353620/",_=>"forest/279250985/"};
                if(Launched.Any(x=>x.StartsWith(prefix))||CarrierLaunched.Any(x=>x.StartsWith(prefix)))Phase("mushroom-launched",now);
            }
            else if(_phase=="mushroom-launched"){if(t>.1){Finish(name,!life.IsDying&&life.CompletedRecoveries==0&&(name=="Mushroom-F143"?mantis!=null&&mantis.LaunchCount>0&&mantis.Support.Velocity.y>0:player.Context.Motor.Velocity.y>0),null);return(true,keys);}}
            else if(_phase=="pickup-jump"){
                keys=Keys();
                var pickup=UnityEngine.Object.FindObjectsByType<WindwardStickerPickup>().Single(x=>x.PickupId=="forest-sticker-6");
                if(pickup.Collected&&pickup.LastSaveSucceeded){_duplicateRejected=!pickup.TryCollect(life);Phase("reload",now);Reload(flow.Level).Forget();}
            }
            else return FullRoute(name,now,p,ground,flow,life,player);
            return(false,keys);
        }
        private static (bool finished,InputKey[] keys) FullRoute(string name,double now,Vector2 p,bool ground,WindwardFlowModule flow,WindwardLife life,PlayerController player)
        {
            double t=Time.timeAsDouble-_phaseGameAt;var flag=player.GetComponent<WindwardFlagActor>().Session;var keys=Keys();
            var chapter=UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();
            if(name=="F-MainSingle")return FlyingRecipe(name,now,p,ground,flow,life,player,UnityEngine.Object.FindObjectsByType<WindwardCarrierMotion>().First(c=>c.name.StartsWith("forest/282293835/")));
            if(_phase=="k-low-run"){
                keys=Aim(player,103.5f).Concat(t%1<.3?Keys(InputKey.Space):Keys()).ToArray();
                if(ground&&p.x>103.2f&&p.y>83)Phase("k-step-settle",now);
            }
            else if(_phase=="k-step-settle"){if(t>.2)Phase("k-low-jump",now);}
            else if(_phase=="k-low-jump"){keys=t<.3?Keys(InputKey.D,InputKey.Space):t<.5?Keys(InputKey.A,InputKey.J,InputKey.Space):Aim(player,110);if(Launched.Any(x=>x.StartsWith("forest/1325978952/")))Phase("k-upper-fly",now);}
            else if(_phase=="k-upper-fly"){
                keys=t<.3?Keys(InputKey.D):t<.5?Keys(InputKey.A,InputKey.J):Aim(player,116);
                if(Launched.Any(x=>x.StartsWith("forest/329732681/")))Phase("k-right-fly",now);
            }
            else if(_phase=="k-right-fly"){
                keys=t<.3?Keys(InputKey.D):t<.5?Keys(InputKey.A,InputKey.J):Aim(player,128);
                if(ground&&p.x>126&&p.y>84&&life.Recovery.Checkpoint?.CheckpointId==Checkpoints[1])Phase("k-right-steps",now);
            }
            else if(_phase=="k-right-steps"){
                keys=Aim(player,130).Concat(t%1<.3?Keys(InputKey.Space):Keys()).ToArray();
                if(ground&&p.x>129.3f&&p.y>88){if(name=="K-MainAdjacent")Phase("k-next",now);else{Finish(name,Launched.Count>0&&chapter.CurrentRoom==K,null);return(true,keys);}}
            }
            else if(_phase=="k-next"){keys=Keys(InputKey.D);if(ground&&p.x>132.5f&&chapter.CurrentRoom==F&&life.Recovery.Checkpoint?.CheckpointId==Checkpoints[2]){Finish(name,chapter.Crossings>=1,null);return(true,keys);}}
            return(false,keys);
        }
    }
}
