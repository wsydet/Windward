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
    public static partial class WindwardForestJunctionAcceptance
    {
        private const string C="wwr-forest-ace469229fdc7fa9",B="wwr-forest-76b24395fccdde01",P="wwr-forest-f832ece3672dc63f";
        private const string BCheckpoint="forest/1399359012/6271823670815076622/checkpoint-9025530827235013759",PCheckpoint="forest/1778836078/6271823670815076622/checkpoint-9025530827235013759";
        public static readonly Dictionary<string,Vector2> LocalPoints=new(){
            {"Platform-B",new(248,126.66f)},{"Platform-P1",new(266.5f,148.66f)},{"Platform-P2",new(274.5f,148.66f)},
            {"Dandelion-BLow",new(267.5f,125.66f)},{"Dandelion-BHigh",new(267.5f,125.66f)},
            {"Dandelion-BRightLow",new(279.5f,117.66f)},{"Dandelion-BRightHigh",new(279.5f,117.66f)},
            {"Dandelion-P1",new(248.5f,148.66f)},{"Dandelion-P2",new(266.5f,148.66f)},
            {"Mushroom-B",new(252.5f,120.66f)},{"Mushroom-P1",new(248.5f,148.66f)},{"Mushroom-P2",new(274.5f,148.66f)},{"Pickup-B",new(246,128.66f)}
        };
        private static readonly Dictionary<string,string> LaunchSources=new(){
            {"Dandelion-BLow","forest/555435747/"},{"Dandelion-BHigh","forest/283921825/"},{"Dandelion-BRightLow","forest/516585867/"},{"Dandelion-BRightHigh","forest/2032080436/"},
            {"Dandelion-P1","forest/24614580/"},{"Dandelion-P2","forest/1706001060/"},{"Mushroom-B","forest/548690551/"},{"Mushroom-P1","forest/1697807787/"},{"Mushroom-P2","forest/1009842111/"}
        };
        private static readonly List<(CollapsingPlatform2D source,Action<CollapsingPlatformPhase> callback)> PlatformSubs=new();
        private static readonly List<(WindwardDandelion source,Action<PlayerLaunchTarget2D> callback)> DandelionSubs=new();
        private static readonly Dictionary<string,int> Cycles=new();private static readonly HashSet<string> CompletedPlatforms=new();private static readonly List<object> PlatformEvents=new();private static readonly HashSet<string> WindAffected=new();
        private static bool _rode,_duplicateRejected,_reloadDone;private static string _reloadError;private static double _jumpUntil,_releaseUntil,_settledAt=-1;private static int _waveMark,_betweenMushroomLaunches;
        private static void ResetMain(){_rode=_duplicateRejected=_reloadDone=false;_reloadError=null;_jumpUntil=_releaseUntil=0;_settledAt=-1;_waveMark=_betweenMushroomLaunches=0;Cycles.Clear();CompletedPlatforms.Clear();PlatformEvents.Clear();WindAffected.Clear();}
        private static InputKey[] Keys(params InputKey[] keys)=>keys;
        private static InputKey[] Aim(PlayerController player,float x,float lookahead=.12f){float stop=player.Context.Motor.Position.x+player.Context.Motor.Velocity.x*lookahead;return stop>x+.1f?Keys(InputKey.A):stop<x-.1f?Keys(InputKey.D):Keys();}
        private static InputKey[] BrakeAim(PlayerController player,float x){float vx=player.Context.Motor.Velocity.x;float stop=player.Context.Motor.Position.x+vx*Mathf.Abs(vx)/120f;return stop>x+.12f?Keys(InputKey.A):stop<x-.12f?Keys(InputKey.D):Keys();}
        private static bool Settle(PlayerController player,float x,out InputKey[] keys){float delta=x-player.Context.Motor.Position.x,vx=player.Context.Motor.Velocity.x;keys=Mathf.Abs(delta)<.13f||Mathf.Abs(delta)<Mathf.Max(.6f,Mathf.Abs(vx)*.45f)&&Mathf.Abs(vx)>1.5f?Keys():delta>0?Keys(InputKey.D):Keys(InputKey.A);bool stable=player.Context.JumpWindow.HasGroundSupport&&Mathf.Abs(delta)<.18f&&Mathf.Abs(vx)<.5f&&Mathf.Abs(player.Context.Input.Horizontal)<.01f;if(!stable)_settledAt=-1;else if(_settledAt<0)_settledAt=Time.timeAsDouble;return stable&&Time.timeAsDouble-_settledAt>.16;}
        private static InputKey[] AutoJump(PlayerController player,int direction,float hold=.24f){double game=Time.timeAsDouble;bool jump=game<_jumpUntil;if(!jump&&game>=_releaseUntil&&(player.Context.JumpWindow.HasGroundSupport||player.Context.ContactWall==direction&&player.Context.Motor.Velocity.y<3)){_jumpUntil=game+hold;_releaseUntil=_jumpUntil+.08;jump=true;}return jump?Keys(direction>0?InputKey.D:InputKey.A,InputKey.Space):Keys(direction>0?InputKey.D:InputKey.A);}

        private static bool Has(string source)=>Launched.Any(x=>x.StartsWith(source,StringComparison.Ordinal));
        private static string ExpectedCamera(string room)=>room switch{C=>"forest/1658144489/",B=>"forest/1399359012/",P=>"forest/1778836078/",_=>throw new InvalidOperationException("Unexpected room "+room)};
        private static string InitialPhase(string name)=>States.Contains(name)?"ability-wait":name.StartsWith("Save-")?"save-wait":name.StartsWith("Death-")?"death-approach":name.StartsWith("Platform-")?"platform":name=="Pickup-B"?"pickup":name.StartsWith("Dandelion-")?"flower-start":name.StartsWith("Mushroom-")?"mushroom-start":name=="C-B"||name=="C-P"||name=="C-B-MainAdjacent"?"edge-out":name=="B-MainSingle"?"b-wall":"p-route-start";
        private static void ConfigureStart(string name,out WindwardLevel level,out EmberLevelStartMode mode,out Vector2 point,out string checkpoint)
        {
            bool between=name.Contains("-B")||name.StartsWith("B-");string label=States.Contains(name)?name:name=="C-B"||name=="C-B-MainAdjacent"?"Crossroad_RightSlot2_Adjacent_Ready":name=="C-P"?"Crossroad_RightSlot0_Adjacent_Ready":(between?"BetweenWallDandelion":"PlatformlessJump")+"_Left_Single_Ready";
            level=AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardForestJunctionBuilder.Root+"/"+label+"_Level.asset"));if(level==null)throw new InvalidOperationException("Missing "+label);
            point=LocalPoints.TryGetValue(name,out var local)?local:level.PlayerConfig.Spawn;mode=LocalPoints.ContainsKey(name)?EmberLevelStartMode.Position:EmberLevelStartMode.Entrance;checkpoint=null;
            if(name.StartsWith("Save-")||name.StartsWith("Death-")){mode=EmberLevelStartMode.Checkpoint;checkpoint=between?BCheckpoint:PCheckpoint;}
        }
        private static void ObserveMechanisms()
        {
            foreach(var p in UnityEngine.Object.FindObjectsByType<CollapsingPlatform2D>()){
                string id=p.StableId;Cycles[id]=p.Phase==CollapsingPlatformPhase.Counting?1:0;
                Action<CollapsingPlatformPhase> cb=phase=>{if(phase==CollapsingPlatformPhase.Counting)Cycles[id]=1;else if(phase==CollapsingPlatformPhase.Hidden&&Cycles[id]==1)Cycles[id]=2;else if(phase==CollapsingPlatformPhase.WaitingForClearance&&Cycles[id]==2)Cycles[id]=3;else if(phase==CollapsingPlatformPhase.Ready&&Cycles[id]==3){Cycles[id]=4;CompletedPlatforms.Add(id);}PlatformEvents.Add(new{elapsed=EditorApplication.timeSinceStartup-_at,id,phase=phase.ToString(),cycle=Cycles[id]});};p.PhaseChanged+=cb;PlatformSubs.Add((p,cb));
            }
            foreach(var d in UnityEngine.Object.FindObjectsByType<WindwardDandelion>()){var source=d;Action<PlayerLaunchTarget2D> cb=target=>{Launched.Add(source.name);LaunchEvents.Add(new{source=source.name,elapsed=EditorApplication.timeSinceStartup-_at,x=target.transform.position.x,y=target.transform.position.y});};d.Launched+=cb;DandelionSubs.Add((d,cb));}
        }
        private static void ReleaseMechanisms(){foreach(var p in PlatformSubs)if(p.source!=null)p.source.PhaseChanged-=p.callback;PlatformSubs.Clear();foreach(var d in DandelionSubs)if(d.source!=null)d.source.Launched-=d.callback;DandelionSubs.Clear();}
        private static object MechanismResult()=>new{cycles=Cycles,completedPlatforms=CompletedPlatforms.ToArray(),platformEvents=PlatformEvents.ToArray(),windAffected=WindAffected.ToArray(),duplicateRejected=_duplicateRejected,reloadError=_reloadError};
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

        private static (bool finished,InputKey[] keys) MainRoute(string name,double now,Vector2 p,bool ground,WindwardFlowModule flow,WindwardLife life,PlayerController player)
        {
            double t=Time.timeAsDouble-_phaseGameAt;var keys=Keys();var flag=player.GetComponent<WindwardFlagActor>().Session;var chapter=UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();
            if(_phase=="main-warmup"){if(ground&&t>.75)Phase(InitialPhase(name),now);return(false,keys);}
            foreach(var d in UnityEngine.Object.FindObjectsByType<WindwardDandelion>())if(d.InWind)WindAffected.Add(d.name);
            if(_phase=="ability-wait"){if(ground&&t>.3)Phase("ability",now);}
            else if(_phase=="ability"){if(t>.2&&t<.4)keys=Keys(InputKey.J);if(t>2.3){Finish(name,flag.WaveUnlocked==!name.EndsWith("Locked")&&(flag.GeneratedCount>0)==name.EndsWith("Ready")&&ground&&chapter.LoadedRoomIds.Length==1&&life.CompletedRecoveries==0,null);return(true,keys);}}
            else if(_phase=="save-wait"){if(ground&&t>.6&&life.Recovery.Checkpoint?.CheckpointId==(name.EndsWith("-B")?BCheckpoint:PCheckpoint)){Phase("reload",now);Reload(flow.Level).Forget();}}
            else if(_phase=="reload"){if(_reloadError!=null)throw new InvalidOperationException(_reloadError);if(_reloadDone)Phase("continued",now);}
            else if(_phase=="continued"){
                if(t<.06)keys=Keys(InputKey.D);if(t>1&&ground){bool pass=flow.RunId==_initialRun;
                    if(name.StartsWith("Death-"))pass&=DeathContacts.Count>0&&_recoveries==1&&_deathImpulses==1&&life.Recovery.Checkpoint?.CheckpointId==(name.EndsWith("-B")?BCheckpoint:PCheckpoint)&&chapter.CurrentRoom==(name.EndsWith("-B")?B:P);
                    if(name.StartsWith("Save-"))pass&=life.Recovery.Checkpoint?.CheckpointId==(name.EndsWith("-B")?BCheckpoint:PCheckpoint);
                    if(name=="Pickup-B"){var progress=flow.ReadProgressSnapshot().Progress;pass&=_duplicateRejected&&progress.collectedPickupIds.Count(x=>x=="forest-sticker-8")==1&&progress.bag.Count(x=>x.instanceId=="pickup:forest-sticker-8")==1;}
                    Finish(name,pass,null);return(true,keys);
                }
            }
            else if(name.StartsWith("Platform-"))return PlatformCase(name,now,p,ground,life,player);
            else if(_phase.StartsWith("pickup")){if(_phase=="pickup"){if(ground&&t>.2)Phase("pickup-jump",now);}else if(_phase=="pickup-jump"){keys=Keys(InputKey.Space);if(t>.45)Phase("pickup-release",now);}else if(ground&&t>.2)Phase("pickup",now);var pickup=UnityEngine.Object.FindObjectsByType<WindwardStickerPickup>().Single(x=>x.PickupId=="forest-sticker-8");if(pickup.Collected&&pickup.LastSaveSucceeded){_duplicateRejected=!pickup.TryCollect(life);Phase("reload",now);Reload(flow.Level).Forget();}}
            else if(_phase=="death-approach"){
                if(name=="Death-B")keys=Keys(InputKey.D);else keys=p.x<249.5f?AutoJump(player,1):Aim(player,254);
                if(life.IsDying)Phase("recover",now);
            }
            else if(_phase=="recover"){if(life.CompletedRecoveries>0&&!life.IsDying&&!life.IsRebirthing&&ground){Phase("reload",now);Reload(flow.Level).Forget();}}
            else if(_phase.StartsWith("edge-"))return Edge(name,now,p,ground,life,player,chapter);
            else if(name.StartsWith("Dandelion-")||name.StartsWith("Mushroom-"))return LaunchCase(name,now,p,ground,life,player);
            else if(_phase.StartsWith("b-"))return BetweenMain(name,now,p,ground,life,player,chapter);
            else if(_phase.StartsWith("p-"))return PlatformlessMain(name,now,p,ground,life,player,chapter);
            return(false,keys);
        }
        private static (bool finished,InputKey[] keys) Edge(string name,double now,Vector2 p,bool ground,WindwardLife life,PlayerController player,WindwardRoomChapterParticipant chapter)
        {
            double t=Time.timeAsDouble-_phaseGameAt;bool between=name!="C-P";var keys=Keys();float target=between?246.75f:246.5f;
            if(_phase=="edge-out"){keys=name=="C-B-MainAdjacent"?AutoJump(player,1):Keys(InputKey.D);if(chapter.CurrentRoom==(between?B:P)&&ground&&p.x>246.2f){if(name=="C-B-MainAdjacent"){Phase("b-wall",now);keys=Keys();}else Phase("edge-settle",now);}else if(t>4)throw new InvalidOperationException("Declared right portal was not traversed");}
            else if(_phase=="edge-settle"){if(Settle(player,target,out keys))Phase("edge-arrived",now);}
            else if(_phase=="edge-arrived"){if(t>.3){Phase("edge-back",now);keys=between?Keys(InputKey.A,InputKey.Space):Keys(InputKey.A);}}
            else if(_phase=="edge-back"){keys=between&&t<.22?Keys(InputKey.A,InputKey.Space):Keys(InputKey.A);if(chapter.CurrentRoom==C&&ground&&p.x<242){Finish(name,chapter.Crossings>=2&&chapter.UnloadCount>=1&&life.CompletedRecoveries==0,null);return(true,keys);}else if(t>4)throw new InvalidOperationException("Declared left return portal was not traversed");}
            return(false,keys);
        }
        private static (bool finished,InputKey[] keys) LaunchCase(string name,double now,Vector2 p,bool ground,WindwardLife life,PlayerController player)
        {
            double t=Time.timeAsDouble-_phaseGameAt;var keys=Keys();var flag=player.GetComponent<WindwardFlagActor>().Session;string source=LaunchSources[name];
            if(Has(source)){if(_phase!="launch-observed")Phase("launch-observed",now);else if(t>.08){Finish(name,!life.IsDying&&life.CompletedRecoveries==0&&player.Context.Motor.Velocity.y>0,null);return(true,keys);}return(false,keys);}
            if(name.StartsWith("Dandelion-")&&Launched.Any(x=>x.Contains("/dandelion-")&&!x.StartsWith(source)))throw new InvalidOperationException("Different original dandelion launched before selected source");
            if(name=="Dandelion-BRightLow")keys=Keys(InputKey.A);
            else if(name=="Dandelion-BRightHigh")keys=t<.22?Keys(InputKey.Space):Aim(player,276);
            else if(name=="Dandelion-BLow"||name=="Dandelion-BHigh"){
                if(_phase=="flower-start"){keys=Keys(InputKey.A);if(p.x<(name=="Dandelion-BHigh"?265.8f:264.8f)){Phase("flower-wave",now);_waveMark=flag.GeneratedCount;keys=Keys(InputKey.D,InputKey.J);}}
                else if(_phase=="flower-wave"){keys=Keys(InputKey.D,InputKey.J);if(t>.32&&flag.GeneratedCount>_waveMark)Phase("flower-aim",now);else if(t>.8)throw new InvalidOperationException("Existing flag approach not accepted");}
                else keys=Aim(player,260);
            }
            else if(name=="Dandelion-P2")keys=t<.2?Keys(InputKey.A,InputKey.Space):Aim(player,265);
            else if(name=="Mushroom-B"){
                if(_phase=="mushroom-start"){if(ground&&t>.2)Phase("mushroom-rise",now);}
                else if(_phase=="mushroom-rise"){keys=Keys(InputKey.Space);if(p.y>123.4f)Phase("mushroom-face",now);}
                else keys=Aim(player,251.7f).Concat(t<.3?Keys(InputKey.Space):Keys()).ToArray();
            }
            else if(name=="Mushroom-P2")keys=UpperMushroomApproach(now,p,ground,player);
            else{
                if(_phase=="flower-start"||_phase=="mushroom-start"){keys=AutoJump(player,1,.45f);if(p.x>253.3f&&p.y>152.3f){Phase("launch-wave",now);_waveMark=flag.GeneratedCount;keys=Keys(InputKey.A,InputKey.J);}}
                else if(_phase=="launch-wave"){keys=Keys(InputKey.A,InputKey.J);if(t>.32&&flag.GeneratedCount>_waveMark)Phase("launch-aim",now);else if(t>.8)throw new InvalidOperationException("Existing air flag approach not accepted");}
                else keys=Aim(player,name=="Mushroom-P1"?251.6f:258.5f);
            }
            if(t>7)throw new InvalidOperationException("Selected original launch was not reached in phase "+_phase);return(false,keys);
        }
        private static InputKey[] UpperMushroomApproach(double now,Vector2 p,bool ground,PlayerController player)
        {
            double t=Time.timeAsDouble-_phaseGameAt;var flag=player.GetComponent<WindwardFlagActor>().Session;
            if(_phase=="platform"||_phase=="mushroom-start"){Phase("upper-wait",now);return Keys();}
            if(_phase=="upper-wait"){if(ground&&t>.16)Phase("upper-wall",now);return Keys();}
            if(_phase=="upper-wall"){
                double game=Time.timeAsDouble;
                if(ground&&_jumpUntil==0){_jumpUntil=game+.24;_releaseUntil=_jumpUntil+.08;}
                if(game<_jumpUntil)return Keys(InputKey.D,InputKey.Space);
                if(player.Context.ContactWall==1&&game>=_releaseUntil&&!player.Context.Input.JumpHeld){Phase("upper-kick-left",now);return Keys(InputKey.A,InputKey.Space);}
                if(t>4)throw new InvalidOperationException("Upper mushroom wall approach not reached");return Keys(InputKey.D);
            }
            if(_phase=="upper-kick-left"){if(player.Context.ContactWall==-1&&player.Context.Motor.Velocity.y<3){Phase("upper-release",now);return Keys(InputKey.A);}if(t>3)throw new InvalidOperationException("Original hanging pillar not reached");return t<.3?Keys(InputKey.A,InputKey.Space):Keys(InputKey.A);}
            if(_phase=="upper-release"){if(t>.06&&!player.Context.Input.JumpHeld){Phase("upper-kick-right",now);return Keys(InputKey.D,InputKey.Space);}return Keys(InputKey.A);}
            if(_phase=="upper-kick-right"){if(t>3)throw new InvalidOperationException("Original upper mushroom not reached from pillar");return p.x>277?Keys(InputKey.Space):Keys(InputKey.D,InputKey.Space);}
            if(_phase=="upper-wave"){if(t>.32&&flag.GeneratedCount>_waveMark)Phase("upper-aim",now);else if(t>.9)throw new InvalidOperationException("Upper mushroom wave was not accepted");return Keys(InputKey.D,InputKey.J);}
            if(t>7)throw new InvalidOperationException("Upper original mushroom was not reached");return Aim(player,277.1f);
        }
        private static (bool finished,InputKey[] keys) PlatformCase(string name,double now,Vector2 p,bool ground,WindwardLife life,PlayerController player)
        {
            string id=name=="Platform-B"?"forest/1547821031/":name=="Platform-P1"?"forest/1055567370/":"forest/89930769/";
            bool complete=CompletedPlatforms.Any(c=>c.StartsWith(id));var keys=Keys();double t=Time.timeAsDouble-_phaseGameAt;
            if(name=="Platform-B"){if(ground&&complete){Finish(name,!life.IsDying&&life.CompletedRecoveries==0,null);return(true,keys);}return(false,keys);}
            float target=name=="Platform-P1"?267.5f:274.5f,other=name=="Platform-P1"?274.5f:266.5f;
            if(_phase=="platform"){if(ground){Phase("platform-run",now);keys=Keys(other>p.x?InputKey.D:InputKey.A);}}
            else if(_phase=="platform-run"){keys=Keys(other>target?InputKey.D:InputKey.A);if(t>.02){Phase("platform-other",now);keys=keys.Concat(Keys(InputKey.Space)).ToArray();}}
            else if(_phase=="platform-other"){keys=Keys(other>target?InputKey.D:InputKey.A,InputKey.Space);if(ground&&Mathf.Abs(p.x-other)<1.6f&&t>.4){Phase("platform-hold",now);keys=Keys();}}
            else if(_phase=="platform-hold"){keys=Aim(player,other,.25f);if(ground&&t>.4){Phase("platform-return-run",now);keys=Keys(target>other?InputKey.D:InputKey.A);}}
            else if(_phase=="platform-return-run"){keys=Keys(target>other?InputKey.D:InputKey.A);if(t>.02){Phase("platform-return",now);keys=keys.Concat(Keys(InputKey.Space)).ToArray();}}
            else if(_phase=="platform-return"){
                keys=Keys(target>other?InputKey.D:InputKey.A,InputKey.Space);var flag=player.GetComponent<WindwardFlagActor>().Session;
                if(Mathf.Abs(p.x-target)<4.5f&&p.y<(name=="Platform-P1"?153f:152.4f)&&player.Context.Motor.Velocity.y<0&&flag.CanWave){Phase("platform-return-wave",now);_waveMark=flag.GeneratedCount;keys=Keys(target>other?InputKey.A:InputKey.D,InputKey.J,InputKey.Space);}
            }
            else if(_phase=="platform-return-wave"){keys=Keys(target>other?InputKey.A:InputKey.D,InputKey.J,InputKey.Space);if(t>.32&&player.GetComponent<WindwardFlagActor>().Session.GeneratedCount>_waveMark)Phase("platform-final",now);else if(t>.9)throw new InvalidOperationException("Existing platform return wave not accepted");}
            else if(_phase=="platform-final")keys=Aim(player,target,name=="Platform-P1"?.12f:.25f).Concat(Keys(InputKey.Space)).ToArray();
            if(complete&&ground&&Mathf.Abs(p.x-target)<.85f&&p.y>148.3f&&p.y<149.2f){Finish(name,!life.IsDying&&life.CompletedRecoveries==0,null);return(true,keys);}
            if(t>12)throw new InvalidOperationException("Original platform return was not completed in "+_phase);return(false,keys);
        }
        private static (bool finished,InputKey[] keys) BetweenMain(string name,double now,Vector2 p,bool ground,WindwardLife life,PlayerController player,WindwardRoomChapterParticipant chapter)
        {
            double t=Time.timeAsDouble-_phaseGameAt;var keys=Keys();var flag=player.GetComponent<WindwardFlagActor>().Session;
            if(_phase=="b-wall"){if(Settle(player,252.5f,out keys))Phase("b-mush-rise",now);else if(t>8)throw new InvalidOperationException("Original mushroom approach floor not reached");}
            else if(_phase=="b-mush-rise"){keys=Keys(InputKey.Space);if(p.y>123.4f)Phase("b-mush-face",now);else if(t>2)throw new InvalidOperationException("Original mushroom jump not reached");}
            else if(_phase=="b-mush-face"){keys=Aim(player,251.7f).Concat(t<.3?Keys(InputKey.Space):Keys()).ToArray();if(Has("forest/548690551/"))Phase("b-flowers",now);else if(t>2)throw new InvalidOperationException("Original mushroom not triggered on main route");}
            else if(_phase=="b-flowers"){keys=Aim(player,260).Concat(Keys(InputKey.Space)).ToArray();if(Has("forest/555435747/")||Has("forest/283921825/"))Phase("b-first-ready",now);else if(t>3)throw new InvalidOperationException("Original left flower pair not reached");}
            else if(_phase=="b-first-ready"){keys=Keys(InputKey.D,InputKey.Space);if(flag.CanWave&&player.Context.Motor.Velocity.y<2&&p.x<256.1f){Phase("b-first-wave",now);_waveMark=flag.GeneratedCount;keys=Keys(InputKey.D,InputKey.J,InputKey.Space);}else if(t>2)throw new InvalidOperationException("Original upper flower apex not reached");}
            else if(_phase=="b-first-wave"){keys=Keys(InputKey.D,InputKey.J,InputKey.Space);if(t>.28&&flag.GeneratedCount>_waveMark)Phase("b-return-mush",now);else if(t>.9)throw new InvalidOperationException("Existing first right wind not generated");}
            else if(_phase=="b-return-mush"){keys=Aim(player,251.7f);if(_betweenMushroomLaunches>=2)Phase("b-wind-pass",now);else if(t>4)throw new InvalidOperationException("Original mushroom return was not triggered");}
            else if(_phase=="b-wind-pass"){keys=Keys(InputKey.D,InputKey.Space);if(p.x>261.8f&&flag.CanWave){Phase("b-middle-wave",now);_waveMark=flag.GeneratedCount;keys=Keys(InputKey.A,InputKey.J,InputKey.Space);}else if(t>4)throw new InvalidOperationException("Existing weakened wind passage not reached");}
            else if(_phase=="b-middle-wave"){keys=Keys(InputKey.A,InputKey.J,InputKey.Space);if(t>.32&&flag.GeneratedCount>_waveMark)Phase("b-middle",now);else if(t>.9)throw new InvalidOperationException("Existing middle approach wave not accepted");}
            else if(_phase=="b-middle"){keys=BrakeAim(player,268f).Concat(Keys(InputKey.Space)).ToArray();if(ground&&p.x>267.4f&&p.x<269&&p.y>125.2f&&p.y<126.2f)Phase("b-mid-ready",now);else if(t>5)throw new InvalidOperationException("Original middle pillar not landed");}
            else if(_phase=="b-mid-ready"){keys=Keys(InputKey.D);if(ground&&p.x>268.1f&&player.Context.Input.Horizontal>0&&player.Context.Motor.Velocity.x>1&&t>.02&&flag.CanWave&&!player.Context.Input.JumpHeld){Phase("b-right-drop",now);keys=Keys(InputKey.D);}else if(t>2)throw new InvalidOperationException("Original middle exit run-up not reached");}
            else if(_phase=="b-right-drop"){keys=p.x<269.6f&&ground?Keys(InputKey.D):Aim(player,269.55f,.12f);if(p.y<122.7f&&p.x>269.3f&&p.x<269.8f&&flag.CanWave){Phase("b-right-wave",now);_waveMark=flag.GeneratedCount;keys=Keys(InputKey.D,InputKey.J,InputKey.Space);}else if(t>4)throw new InvalidOperationException("Original middle pillar right-face wind position not reached");}
            else if(_phase=="b-right-wave"){keys=Keys(InputKey.D,InputKey.J,InputKey.Space);if(t>.32&&flag.GeneratedCount>_waveMark)Phase("b-right-land",now);else if(t>.9)throw new InvalidOperationException("Existing lower right approach wind not generated");}
            else if(_phase=="b-right-land"){keys=Aim(player,279.5f,.12f).Concat(Keys(InputKey.Space)).ToArray();if(ground&&p.x>278.8f&&p.y>117.3f&&p.y<118.2f){Finish(name,chapter.CurrentRoom==B&&life.CompletedRecoveries==0&&(name!="C-B-MainAdjacent"||chapter.Crossings>=1&&chapter.UnloadCount>=1),null);return(true,keys);}else if(t>6)throw new InvalidOperationException("Original right floor not landed");}
            return(false,keys);
        }
        private static (bool finished,InputKey[] keys) PlatformlessMain(string name,double now,Vector2 p,bool ground,WindwardLife life,PlayerController player,WindwardRoomChapterParticipant chapter)
        {
            double t=Time.timeAsDouble-_phaseGameAt;var keys=Keys();var flag=player.GetComponent<WindwardFlagActor>().Session;
            if(_phase=="p-route-start"){if(ground&&t>.2)Phase("p-route-jump",now);}
            else if(_phase=="p-route-jump"){keys=t<.2||t>.34&&(t-.34)%.14<.08?Keys(InputKey.D,InputKey.Space):Keys(InputKey.D);if(p.x>253.5f&&p.y>149.8f){Phase("p-wave-ready",now);keys=Aim(player,258.5f).Concat(Keys(InputKey.Space)).ToArray();}else if(t>5)throw new InvalidOperationException("Original left overhang not cleared");}
            else if(_phase=="p-wave-ready"){keys=Aim(player,258.5f).Concat(Keys(InputKey.Space)).ToArray();if(flag.CanWave){Phase("p-wave",now);_waveMark=flag.GeneratedCount;keys=Keys(InputKey.A,InputKey.J,InputKey.Space);}else if(t>1)throw new InvalidOperationException("Existing first approach flag gate did not open");}
            else if(_phase=="p-wave"){keys=Keys(InputKey.A,InputKey.J,InputKey.Space);if(Has("forest/24614580/")&&flag.GeneratedCount==_waveMark){Phase("p-second-ready",now);keys=Aim(player,265).Concat(Keys(InputKey.Space)).ToArray();}else if(t>.32&&flag.GeneratedCount>_waveMark)Phase("p-first",now);else if(t>.8)throw new InvalidOperationException("Existing route wave not accepted");}
            else if(_phase=="p-first"){keys=Aim(player,258.5f).Concat(Keys(InputKey.Space)).ToArray();if(Has("forest/24614580/"))Phase("p-second-ready",now);else if(t>4)throw new InvalidOperationException("First original flower not reached");}
            else if(_phase=="p-second-ready"||_phase=="p-right-ready"){keys=Aim(player,_phase=="p-second-ready"?(p.x>258.5f?259.5f:265):274.5f,.18f).Concat(Keys(InputKey.Space)).ToArray();if(t>.06&&flag.CanWave&&(_phase=="p-second-ready"?player.Context.Motor.Velocity.y<2:p.x>267.8f)){string next=_phase=="p-second-ready"?"p-second-wave":"p-right-wave";Phase(next,now);_waveMark=flag.GeneratedCount;keys=Keys(InputKey.A,InputKey.J,InputKey.Space);}else if(t>1.5)throw new InvalidOperationException("Original flower did not refresh existing flag availability");}
            else if(_phase=="p-second-wave"||_phase=="p-right-wave"){keys=Keys(InputKey.A,InputKey.J,InputKey.Space);if(t>.32&&flag.GeneratedCount>_waveMark)Phase(_phase=="p-second-wave"?"p-second":"p-right",now);else if(t>.9)throw new InvalidOperationException("Existing flower-to-flower flag not accepted");}
            else if(_phase=="p-second"){keys=Aim(player,265,.18f).Concat(Keys(InputKey.Space)).ToArray();if(Has("forest/1706001060/"))Phase("p-right-ready",now);else if(t>.15&&p.x<258&&player.Context.Motor.Velocity.x<-5&&flag.CanWave)Phase("p-second-ready",now);else if(t>4)throw new InvalidOperationException("Second original flower not reached");}
            else if(_phase=="p-right"){keys=(p.x<274.6f?Keys(InputKey.D):Aim(player,275.1f,.12f)).Concat(Keys(InputKey.Space)).ToArray();if(ground&&p.x>273.5f&&p.x<275.5f&&p.y>148.3f&&p.y<149.2f){Finish(name,chapter.CurrentRoom==P&&life.CompletedRecoveries==0&&Has("forest/24614580/")&&Has("forest/1706001060/")&&Cycles.Any(x=>x.Key.StartsWith("forest/89930769/")&&x.Value>=1),null);return(true,keys);}else if(t>5)throw new InvalidOperationException("Original right collapsing platform not landed");}
            return(false,keys);
        }
    }
}
