using System;
using System.Linq;
using Ember.LevelAuthoring.Editor;
using Game.Player;
using Game.WindwardPlayer;
using UnityEditor;
using UnityEngine;
using InputKey=UnityEngine.InputSystem.Key;
namespace Game.WindwardFlow.Editor
{
    public static partial class WindwardForestWestAcceptance
    {
        private const string W=WindwardForestCrownBuilder.W,E=WindwardForestCrownBuilder.E;
        private const string WLeftCP="forest/1490415776/6271823670815076622/checkpoint-9025530827235013759",WRightCP="forest/994004380/checkpoint-9025530827235013759",EndCP="forest/1443000665/6271823670815076622/checkpoint-9025530827235013759";
        private static bool OpeningCandidate=>CandidateRoot==WindwardForestOpeningBuilder.Root;
        private static bool CrownCandidate=>CandidateRoot==WindwardForestCrownBuilder.Root||OpeningCandidate;
        private static string[] CrownCases=>new[]{"C-W","W-C","W-E","E-W","Save-WLeft","Save-WRight","Save-E","Death-WLeft","Death-WRight","Death-E","Carrier-W","Wind-W","Mushroom-W","Flower-WLow","W-MainSingle","W-E-MainAdjacent","E-MainSingle"};
        private static string _edgeStart,_edgeTarget;private static float _edgeStartX,_edgeTargetX;private static int _edgeDirection;private static bool _crownBothFlowers;
        private static void ResetCrown(){_openingAirObserved=false;_edgeStart=_edgeTarget=null;_edgeStartX=_edgeTargetX=0;_edgeDirection=0;_crownBothFlowers=false;}
        private static string CrownCheckpoint(string name)=>name.EndsWith("WRight")?WRightCP:name.EndsWith("-E")?EndCP:WLeftCP;
        private static string CrownInitial(string name)=>OpeningCases.Contains(name)?"opening-approach":name=="Flower-WLow"?"crown-flower-low-approach":States.Contains(name)?"crown-ability-wait":name.StartsWith("Save-")?"crown-save":name.StartsWith("Death-")?"crown-death":new[]{"C-W","W-C","W-E","E-W"}.Contains(name)?"crown-edge-out":name=="Wind-W"?"crown-wind-approach":name=="E-MainSingle"?"crown-end-steps":name=="Mushroom-W"?"crown-mush-approach":name=="Carrier-W"?"crown-w-cast-approach":"crown-w-climb";
        private static void ConfigureCrown(string name,out WindwardLevel level,out EmberLevelStartMode mode,out Vector2 point,out string checkpoint)
        {
            if(OpeningCases.Contains(name)){ConfigureOpening(name,out level,out mode,out point,out checkpoint);return;}
            string label=States.Contains(name)?name:name=="C-W"?"Crossroad_RightSlot1_Adjacent_Ready":name=="W-C"?"WindAboveMantis_Left_Adjacent_Ready":name=="W-E"||name=="Wind-W"||name=="Flower-WLow"||name.EndsWith("WRight")?"WindAboveMantis_Right_"+(name=="W-E"?"Adjacent":"Single")+"_Ready":name=="E-W"?"EndOfForest_Left_Adjacent_Ready":name=="E-MainSingle"||name.EndsWith("-E")?"EndOfForest_Left_Single_Ready":name=="W-E-MainAdjacent"||name=="Cancel"?"WindAboveMantis_Left_Adjacent_Ready":"WindAboveMantis_Left_Single_Ready";
            level=AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(CandidateRoot+"/"+label+"_Level.asset"));if(level==null)throw new InvalidOperationException("Missing Crown preset "+label);point=level.PlayerConfig.Spawn;mode=EmberLevelStartMode.Entrance;checkpoint=null;
            if(name.StartsWith("Save-")||name.StartsWith("Death-")||name=="Carrier-W"||name=="Mushroom-W"||name=="Wind-W"||name=="Flower-WLow"){mode=EmberLevelStartMode.Checkpoint;checkpoint=CrownCheckpoint(name);if(name=="Wind-W"||name=="Flower-WLow")checkpoint=WRightCP;}
        }
        private static (bool finished,InputKey[] keys) CrownRoute(string name,double now,Vector2 p,bool ground,WindwardFlowModule flow,WindwardLife life,PlayerController player)
        {
            double t=Time.timeAsDouble-_phaseGameAt;var keys=Keys();var flag=player.GetComponent<WindwardFlagActor>().Session;var chapter=UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();
            var flowers=UnityEngine.Object.FindObjectsByType<WindwardDandelion>().Where(d=>d.name.StartsWith("forest/1286459600/")||d.name.StartsWith("forest/1342380493/")).ToArray();foreach(var d in flowers){if(d.InWind){WindAffected.Add(d.name);if(!d.LaunchEnabled)WindDisabled.Add(d.name);}if(WindDisabled.Contains(d.name)&&!d.InWind&&!d.Occupied&&d.LaunchEnabled)WindCleared.Add(d.name);}_crownBothFlowers|=flowers.Length==2&&flowers.All(d=>d.InWind&&!d.LaunchEnabled);
            if(_phase=="main-warmup"){if(ground&&t>.75)Phase(CrownInitial(name),now);return(false,keys);}
            if(OpeningCases.Contains(name))return OpeningRoute(name,now,p,ground,life,player);
            if(_phase=="crown-ability-wait"){if(ground&&t>.3)Phase("crown-ability",now);}
            else if(_phase=="crown-ability"){if(t>.2&&t<.4)keys=Keys(InputKey.J);if(t>2.3){Finish(name,flag.WaveUnlocked==!name.EndsWith("Locked")&&(flag.GeneratedCount>0)==name.EndsWith("Ready")&&ground&&chapter.LoadedRoomIds.Length==1&&life.CompletedRecoveries==0&&life.DeathImpulses==0,null);return(true,keys);}}
            else if(_phase.StartsWith("crown-edge-"))return CrownEdge(name,now,p,ground,life,player,chapter);
            else if(_phase=="crown-save"){if(ground&&t>.6&&life.Recovery.Checkpoint?.CheckpointId==CrownCheckpoint(name)){Phase("crown-reload",now);Reload(flow.Level).Forget();}}
            else if(_phase=="crown-reload"){if(_reloadError!=null)throw new InvalidOperationException(_reloadError);if(_reloadDone)Phase("crown-continued",now);}
            else if(_phase=="crown-continued"){if(t<.06)keys=Keys(InputKey.A);if(t>1&&ground){bool pass=flow.RunId==_initialRun&&life.Recovery.Checkpoint?.CheckpointId==CrownCheckpoint(name)&&chapter.CurrentRoom==(name.EndsWith("-E")?E:W);if(name.StartsWith("Death-"))pass&=DeathContacts.Count>0&&_recoveries==1&&_deathImpulses==1&&_deathResetObserved;Finish(name,pass,null);return(true,keys);}}
            else if(_phase=="crown-death")
            {
                keys=name=="Death-WRight"?Keys(InputKey.A):name=="Death-E"?(p.x<294?AutoJump(player,1,.24f):BrakeAim(player,296)):(p.x<256.8f?AutoJump(player,1,.24f):BrakeAim(player,257.25f));
                if(life.IsDying)Phase("crown-recover",now);else if(t>16)throw new InvalidOperationException("Original Crown hazard not reached by input.");
            }
            else if(_phase=="crown-recover")
            {
                if(life.CompletedRecoveries>0&&!life.IsDying&&!life.IsRebirthing&&ground)
                {
                    if(name=="Death-E")_deathResetObserved=true;
                    else{var c=UnityEngine.Object.FindObjectsByType<WindwardCarrierMotion>().Single(x=>x.name.StartsWith("forest/105719513/"));var v=c.GetComponent<WindwardCarrierPresentation>();_deathResetObserved=v.DeathReturnRequests>0&&v.ReturnCount>0&&v.OriginEventCount>0&&!c.Returning&&c.GetComponents<Collider2D>().All(x=>x.enabled);}
                    if(_deathResetObserved){Phase("crown-reload",now);Reload(flow.Level).Forget();}else if(t>15)throw new InvalidOperationException("Crown carrier death reset not complete.");
                }
            }
            else if(_phase.StartsWith("crown-wind-"))
            {
                if(_phase=="crown-wind-approach"){if(Settle(player,277.5f,out keys))Phase("crown-wind-face",now);else if(t>6)throw new InvalidOperationException("Original right wood approach not reached for real wind test.");}
                else if(_phase=="crown-wind-face"){keys=Keys(InputKey.A);if(t>.06&&ground){_waveMark=flag.GeneratedCount;Phase("crown-wind-generate",now);keys=Keys(InputKey.A,InputKey.J);}}
                else if(_phase=="crown-wind-generate"){keys=Keys(InputKey.J);if(flag.GeneratedCount>_waveMark)Phase("crown-wind-clear",now);else if(t>2)throw new InvalidOperationException("Original wind generation not accepted.");}
                else if(_crownBothFlowers&&WindCleared.Count>=2&&ground){Finish(name,flag.GeneratedCount==_waveMark+1&&life.CompletedRecoveries==0&&life.DeathImpulses==0,null);return(true,keys);}
                if(t>9)throw new InvalidOperationException("Both original Crown flower probes not covered/disabled and cleared.");
            }
            else if(_phase.StartsWith("crown-flower-low-"))
            {
                if(Has("forest/1286459600/")){Finish(name,life.CompletedRecoveries==0&&life.DeathImpulses==0,null);return(true,keys);}
                if(_phase=="crown-flower-low-approach"){if(Settle(player,277.6f,out keys))Phase("crown-flower-low-edge",now);else if(t>7)throw new InvalidOperationException("Original wood for lower flower not reached.");}
                else if(_phase=="crown-flower-low-edge"){keys=Keys(InputKey.A);if(p.x<277.1f&&player.Context.JumpWindow.CanJump){Phase("crown-flower-low-jump",now);keys=Keys(InputKey.A,InputKey.Space);}else if(t>4)throw new InvalidOperationException("Original wood edge jump not available.");}
                else{keys=Time.fixedTimeAsDouble-_fixedAt<16*Time.fixedDeltaTime?Keys(InputKey.A,InputKey.Space):BrakeAim(player,270.5f);if(t>7)throw new InvalidOperationException("Original lower flower not reached by real jump.");}
            }
            else if(_phase=="crown-mush-approach")
            {
                keys=p.x<264.5f?AutoJump(player,1,.24f):BrakeAim(player,265);
                if(Has("forest/1368918420/")){Finish(name,life.CompletedRecoveries==0&&life.DeathImpulses==0,null);return(true,keys);}
                if(t>14)throw new InvalidOperationException("Original up mushroom not reached from original checkpoint by input.");
            }
            else if(_phase.StartsWith("crown-w-"))return CrownWindMain(name,now,p,ground,flow,life,player);
            else if(_phase.StartsWith("crown-end-"))return CrownEndMain(name,now,p,ground,life,player);
            else throw new InvalidOperationException("Unrecognized Crown phase "+_phase);
            return(false,keys);
        }
        private static (bool finished,InputKey[] keys) CrownEdge(string name,double now,Vector2 p,bool ground,WindwardLife life,PlayerController player,WindwardRoomChapterParticipant chapter)
        {
            double t=Time.timeAsDouble-_phaseGameAt;var keys=Keys();if(_edgeStart==null){_edgeStart=name=="C-W"?C:name=="E-W"?E:W;_edgeTarget=name=="W-C"?C:name=="W-E"?E:W;_edgeStartX=name=="C-W"?240.5f:name=="W-C"?249f:name=="W-E"?281:285.75f;_edgeTargetX=name=="C-W"?249f:name=="W-C"?240.5f:name=="W-E"?285.75f:281;_edgeDirection=_edgeTargetX>_edgeStartX?1:-1;}
            if(_phase=="crown-edge-out"){keys=Keys(_edgeDirection>0?InputKey.D:InputKey.A);if(chapter.CurrentRoom==_edgeTarget&&ground)Phase("crown-edge-arrive",now);else if(t>7)throw new InvalidOperationException("Crown outward portal not traversed.");}
            else if(_phase=="crown-edge-arrive"){if(Settle(player,_edgeTargetX,out keys))Phase("crown-edge-hold",now);else if(t>8)throw new InvalidOperationException("Crown destination did not settle.");}
            else if(_phase=="crown-edge-hold"){if(t>.5)Phase("crown-edge-back",now);}
            else if(_phase=="crown-edge-back"){keys=Keys(_edgeDirection>0?InputKey.A:InputKey.D);if(chapter.CurrentRoom==_edgeStart&&ground)Phase("crown-edge-stable",now);else if(t>7)throw new InvalidOperationException("Crown return portal not traversed.");}
            else{bool settled=Settle(player,_edgeStartX,out keys);var expected=WindwardFlowModule.Instance.Level.RoomTrial.graph.PhysicalNeighbors(_edgeStart).Append(_edgeStart).ToHashSet();if(settled&&t>.8&&expected.SetEquals(chapter.LoadedRoomIds)){Finish(name,chapter.Crossings>=2&&life.CompletedRecoveries==0&&life.DeathImpulses==0,null);return(true,keys);}if(t>10)throw new InvalidOperationException("Crown return content leases did not settle to expected set.");}return(false,keys);
        }
        private static (bool finished,InputKey[] keys) CrownWindMain(string name,double now,Vector2 p,bool ground,WindwardFlowModule flow,WindwardLife life,PlayerController player)
        {
            double t=Time.timeAsDouble-_phaseGameAt,fixedTime=Time.fixedTimeAsDouble-_fixedAt;float dt=Time.fixedDeltaTime;var keys=Keys();var flag=player.GetComponent<WindwardFlagActor>().Session;var c=UnityEngine.Object.FindObjectsByType<WindwardCarrierMotion>().Single(x=>x.name.StartsWith("forest/105719513/"));bool riding=c.HasRider&&player.Context.Support.Source==c.Support;if(c.StrongBits!=0||c.WeakBits!=0)WindAffected.Add(c.name);if(_carrierOriginalX!=0&&Mathf.Abs(c.transform.position.x-_carrierOriginalX)>.3f)_carrierDisplaced=true;
            if(name=="Mushroom-W"&&(Has("forest/1368918420/")||CarrierLaunches.Any(x=>x.StartsWith("forest/1368918420/")))){Finish(name,life.CompletedRecoveries==0&&life.DeathImpulses==0,null);return(true,keys);}
            if(_phase=="crown-w-climb"){keys=AutoJump(player,1,.32f);if(p.y>177.9f){Phase("crown-w-ledge",now);keys=BrakeAim(player,249.5f);}else if(t>10)throw new InvalidOperationException("Original lower entrance to original left support not reached.");}
            else if(_phase=="crown-w-ledge"){if(Settle(player,249.5f,out keys)){_carrierOriginalX=c.transform.position.x;Phase("crown-w-cast-approach",now);}}
            else if(_phase=="crown-w-cast-approach")
            {
                if(_carrierOriginalX==0)_carrierOriginalX=c.transform.position.x;
                if(Settle(player,252,out keys)){_waveMark=flag.GeneratedCount;Phase("crown-w-cast-face",now);keys=Keys(InputKey.D);}
                else if(t>7)throw new InvalidOperationException("Original lower wind-casting ledge not reached.");
            }
            else if(_phase=="crown-w-cast-face"){keys=Keys(InputKey.D);if(fixedTime>=2*dt&&player.Context.Facing.FacesRight){Phase("crown-w-cast",now);keys=Keys(InputKey.D,InputKey.J);}}
            else if(_phase=="crown-w-cast"){keys=Keys(InputKey.D,InputKey.J);if(flag.InAction&&flag.ActionElapsed>.06f){Phase("crown-w-cast-finish",now);keys=Keys(InputKey.D);}else if(t>2)throw new InvalidOperationException("Original ledge wave not accepted.");}
            else if(_phase=="crown-w-cast-finish"){keys=Keys(InputKey.D);if(!flag.InAction&&flag.GeneratedCount==_waveMark+1)Phase("crown-w-board",now);else if(t>3)throw new InvalidOperationException("Original ledge wave did not complete.");}
            else if(_phase=="crown-w-board")
            {
                if(_carrierOriginalX==0)_carrierOriginalX=c.transform.position.x;
                if(riding){_rode=true;Phase("crown-w-boarded",now);keys=BrakeAim(player,c.transform.position.x);}
                else keys=p.x<c.transform.position.x-.5f&&(ground||player.Context.ContactWall==1)?AutoJump(player,1,.32f):BrakeAim(player,c.transform.position.x);
                if(t>10)throw new InvalidOperationException("Original Crown carrier boarding not reached.");
            }
            else if(_phase=="crown-w-boarded")
            {
                bool settled=Settle(player,c.transform.position.x,out keys);
                if(riding&&ground&&settled){Phase("crown-w-ride",now);keys=BrakeAim(player,c.transform.position.x);}
                else if(!riding&&t>.12){Phase("crown-w-board",now);keys=BrakeAim(player,c.transform.position.x);}
                else if(t>5)throw new InvalidOperationException("Actual Crown rider not centered and stable before wave.");
            }
            else if(_phase=="crown-w-first-face"){keys=Keys(InputKey.D);if(fixedTime>=2*dt&&player.Context.Facing.FacesRight){Phase("crown-w-wave1",now);keys=Keys(InputKey.D,InputKey.J);}}
            else if(_phase=="crown-w-wave1"){keys=Keys(InputKey.D,InputKey.J);if(flag.InAction&&flag.ActionElapsed>.06f){Phase("crown-w-ride",now);keys=Keys();}else if(t>2)throw new InvalidOperationException("Crown onboard wave not accepted.");}
            else if(_phase=="crown-w-ride")
            {
                if(name=="Carrier-W"&&_rode&&_carrierDisplaced&&WindAffected.Contains(c.name)&&t>.35){Finish(name,life.CompletedRecoveries==0&&life.DeathImpulses==0,null);return(true,keys);}
                keys=!riding&&!flag.InAction&&(ground||player.Context.ContactWall==1)?AutoJump(player,1,.32f):Aim(player,c.transform.position.x);
                if(c.LaunchCount>0&&riding&&p.y>180.5f){Phase("crown-w-flower-approach",now);keys=Keys(InputKey.D);}
                else if(t>17)throw new InvalidOperationException("Original carrier did not reach the original mushroom with its actual rider.");
            }
            else if(_phase=="crown-w-renew-face"){keys=Keys(InputKey.D);if(fixedTime>=2*dt&&player.Context.Facing.FacesRight){Phase("crown-w-wave2",now);keys=Keys(InputKey.D,InputKey.J);}}
            else if(_phase=="crown-w-wave2"){keys=Keys(InputKey.D,InputKey.J);if(flag.InAction&&flag.ActionElapsed>.06f){Phase("crown-w-flower-approach",now);keys=Keys(InputKey.D);}else if(t>2)throw new InvalidOperationException("Crown second wave not accepted.");}
            else if(_phase=="crown-w-flower-approach"){keys=AutoJump(player,1,.32f);if(Has("forest/1286459600/")||Has("forest/1342380493/"))Phase("crown-w-flower-release",now);else if(t>12)throw new InvalidOperationException("Original Crown flowers not reached.");}
            else if(_phase=="crown-w-flower-release"){keys=Keys(InputKey.D);if(!player.GetComponent<PlayerLaunchTarget2D>().IsLaunching&&flag.CanWave&&!flag.InAction)Phase("crown-w-flower-window",now);else if(t>7)throw new InvalidOperationException("Original flower launch/action did not release.");}
            else if(_phase=="crown-w-flower-window"){keys=Keys(InputKey.D);if(p.y<=184.5f&&player.Context.Motor.Velocity.y<=0&&flag.CanWave){_waveMark=flag.GeneratedCount;Phase("crown-w-flower-wave",now);keys=Keys(InputKey.D,InputKey.J);}else if(t>8)throw new InvalidOperationException("Original descending wind window not reached.");}
            else if(_phase=="crown-w-flower-wave"){keys=Keys(InputKey.D,InputKey.J);if(flag.InAction&&flag.ActionElapsed>.06f){Phase("crown-w-right",now);keys=Keys(InputKey.D);}else if(t>2)throw new InvalidOperationException("Original flower suppression wind not accepted.");}
            else if(_phase=="crown-w-right")
            {
                if(Has("forest/1286459600/")&&!_crownBothFlowers&&flag.CanWave&&!flag.InAction&&p.x<274&&p.y<183.4f){_waveMark=flag.GeneratedCount;Phase("crown-w-flower-wave",now);keys=Keys(InputKey.D,InputKey.J);return(false,keys);}
                keys=p.x>276?BrakeAim(player,280.5f):AutoJump(player,1,.32f);
                if(p.x>279&&ground&&Settle(player,280.5f,out keys))
                {
                    if(!_crownBothFlowers){Phase("crown-w-final-approach",now);keys=BrakeAim(player,277.5f);return(false,keys);}
                    bool pass=_rode&&WindAffected.Contains(c.name)&&_crownBothFlowers&&(Has("forest/1286459600/")||Has("forest/1342380493/"))&&life.CompletedRecoveries==0&&life.DeathImpulses==0;
                    if(!pass)throw new InvalidOperationException("Full original carrier/flower passage/both-wind coverage assertions missing.");
                    if(name=="W-E-MainAdjacent")Phase("crown-w-end",now);else{Finish(name,true,null);return(true,keys);}
                }else if(t>14)throw new InvalidOperationException("Original right checkpoint support not settled.");
            }
            else if(_phase=="crown-w-final-approach"){if(Settle(player,277.5f,out keys)&&flag.CanWave)Phase("crown-w-final-face",now);else if(t>8)throw new InvalidOperationException("Continuous final wood wind approach not settled.");}
            else if(_phase=="crown-w-final-face"){keys=Keys(InputKey.A);if(fixedTime>=3*dt&&!player.Context.Facing.FacesRight&&ground){_waveMark=flag.GeneratedCount;Phase("crown-w-final-wind",now);keys=Keys(InputKey.A,InputKey.J);}}
            else if(_phase=="crown-w-final-wind"){keys=Keys(InputKey.J);if(flag.GeneratedCount>_waveMark)Phase("crown-w-final-clear",now);else if(t>3)throw new InvalidOperationException("Continuous final left wind not generated.");}
            else if(_phase=="crown-w-final-clear"){if(_crownBothFlowers&&WindCleared.Count>=2&&ground&&!flag.InAction){Phase("crown-w-right",now);keys=BrakeAim(player,280.5f);}else if(t>10)throw new InvalidOperationException("Continuous final wind did not cover and release both original flowers.");}
            else if(_phase=="crown-w-end"){keys=Keys(InputKey.D);var ch=UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();if(ch.CurrentRoom==E&&ground&&p.x>284.8f){Phase("crown-w-end-stable",now);keys=Keys();}else if(t>8)throw new InvalidOperationException("Continuous original right mouth to End not reached.");}
            else if(_phase=="crown-w-end-stable"){if(Settle(player,285.75f,out keys)&&t>.5){Finish(name,life.CompletedRecoveries==0&&life.DeathImpulses==0,null);return(true,keys);}}
            return(false,keys);
        }
        private static (bool finished,InputKey[] keys) CrownEndMain(string name,double now,Vector2 p,bool ground,WindwardLife life,PlayerController player)
        {
            double t=Time.timeAsDouble-_phaseGameAt;var keys=Keys();var flag=player.GetComponent<WindwardFlagActor>().Session;
            if(_phase=="crown-end-steps"){keys=p.x<291?AutoJump(player,1,.24f):BrakeAim(player,292.5f);if(ground&&p.y>180.4f&&p.x>291){Phase("crown-end-first-edge",now);}else if(t>12)throw new InvalidOperationException("Original End two stairs not reached.");}
            else if(_phase=="crown-end-first-edge"){keys=Keys(InputKey.D);if(p.x>292.9f&&player.Context.JumpWindow.CanJump){Phase("crown-end-first-jump",now);keys=Keys(InputKey.D,InputKey.Space);}else if(t>5)throw new InvalidOperationException("Original first gap edge jump not reached.");}
            else if(_phase=="crown-end-first-jump"){keys=Time.fixedTimeAsDouble-_fixedAt<16*Time.fixedDeltaTime?Keys(InputKey.D,InputKey.Space):Keys(InputKey.D);if(p.x>295&&p.y>182&&flag.CanWave){Phase("crown-end-first-face",now);keys=Keys(InputKey.A);}}
            else if(_phase=="crown-end-first-face"){keys=Keys(InputKey.A);if(!player.Context.Facing.FacesRight){_waveMark=flag.GeneratedCount;Phase("crown-end-first-wave",now);keys=Keys(InputKey.A,InputKey.J);}}
            else if(_phase=="crown-end-first-wave"){keys=flag.InAction&&flag.ActionElapsed>.06?Keys(InputKey.D):Keys(InputKey.A,InputKey.J);if(t>.3&&flag.GeneratedCount>_waveMark)Phase("crown-end-first-land",now);}
            else if(_phase=="crown-end-first-land"){keys=BrakeAim(player,301.5f);if(ground&&p.y>183.4f&&Settle(player,301.5f,out keys))Phase("crown-end-second-edge",now);else if(t>8)throw new InvalidOperationException("Original first gap landing not reached.");}
            else if(_phase=="crown-end-second-edge"){keys=Keys(InputKey.D);if(p.x>310.9f&&player.Context.JumpWindow.CanJump){Phase("crown-end-second-jump",now);keys=Keys(InputKey.D,InputKey.Space);}else if(t>7)throw new InvalidOperationException("Original second gap edge jump not reached.");}
            else if(_phase=="crown-end-second-jump"){keys=Time.fixedTimeAsDouble-_fixedAt<16*Time.fixedDeltaTime?Keys(InputKey.D,InputKey.Space):Keys(InputKey.D);if(p.x>313.2f&&p.y>185&&flag.CanWave){Phase("crown-end-second-face",now);keys=Keys(InputKey.A);}}
            else if(_phase=="crown-end-second-face"){keys=Keys(InputKey.A);if(!player.Context.Facing.FacesRight){_waveMark=flag.GeneratedCount;Phase("crown-end-second-wave",now);keys=Keys(InputKey.A,InputKey.J);}}
            else if(_phase=="crown-end-second-wave"){keys=flag.InAction&&flag.ActionElapsed>.06?Keys(InputKey.D):Keys(InputKey.A,InputKey.J);if(t>.3&&flag.GeneratedCount>_waveMark)Phase("crown-end-goal",now);}
            else if(_phase=="crown-end-goal"){if(Settle(player,319.5f,out keys)&&p.y>187.4f){Finish(name,life.CompletedRecoveries==0&&life.DeathImpulses==0,null);return(true,keys);}if(t>10)throw new InvalidOperationException("Original End right upper support not reached.");}
            return(false,keys);
        }
    }
}
