using System;
using System.Collections.Generic;
using System.Linq;
using Game.Entity;
using Game.Player;
using Game.WindwardPlayer;
using UnityEditor;
using UnityEngine;
using InputKey=UnityEngine.InputSystem.Key;

namespace Game.WindwardFlow.Editor
{
    public static partial class WindwardForestCanopyMainAcceptance
    {
        private static bool _rode,_upper,_leftBoosted,_carrierDriven,_sawCarrierWind;
        private static int _waveMark,_shaftWall;
        private static readonly HashSet<string> Stepped=new();
        private static readonly List<object> PlatformEvents=new();
        private static readonly List<(CollapsingPlatform2D source,Action<CollapsingPlatformPhase> callback)> PlatformSubs=new();
        private static void ResetMain(){_rode=_upper=_leftBoosted=_carrierDriven=_sawCarrierWind=false;_waveMark=_shaftWall=0;Stepped.Clear();PlatformEvents.Clear();}
        private static void ObservePlatforms()
        {
            foreach(var platform in UnityEngine.Object.FindObjectsByType<CollapsingPlatform2D>())
            {var source=platform;Action<CollapsingPlatformPhase> callback=phase=>{if(phase==CollapsingPlatformPhase.Counting)Stepped.Add(source.StableId);PlatformEvents.Add(new{elapsed=EditorApplication.timeSinceStartup-_at,source=source.StableId,phase=phase.ToString()});};source.PhaseChanged+=callback;PlatformSubs.Add((source,callback));}
        }
        private static void ReleasePlatforms(){foreach(var s in PlatformSubs)if(s.source!=null)s.source.PhaseChanged-=s.callback;PlatformSubs.Clear();}
        private static InputKey[] Keys(params InputKey[] keys)=>keys;
        private static InputKey[] Aim(PlayerController player,float target)
        {float stop=player.Context.Motor.Position.x+player.Context.Motor.Velocity.x*.12f;return stop>target+.12f?Keys(InputKey.A):stop<target-.12f?Keys(InputKey.D):Keys();}
        private static InputKey[] FollowMantis(PlayerController player,WindwardCarrierMotion carrier,float offset=-.95f)
        {float stop=player.Context.Motor.Position.x-carrier.transform.position.x+(player.Context.Motor.Velocity.x-carrier.Support.Velocity.x)*.12f;return stop>offset+.1f?Keys(InputKey.A):stop<offset-.1f?Keys(InputKey.D):Keys();}
        private static (InputKey[] keys,bool finished) MainRoute(string name,double now,Vector2 p,bool ground,WindwardFlowModule flow,WindwardLife life,PlayerController player)
        {
            double t=Time.timeAsDouble-_phaseGameAt;var keys=Keys();var flag=player.GetComponent<WindwardFlagActor>().Session;
            bool Has(string id)=>Launched.Any(x=>x.Contains("/"+id+"/"));
            var mantis=UnityEngine.Object.FindObjectsByType<WindwardCarrierMotion>().FirstOrDefault(c=>c.Kind==WindwardCarrierKind.Mantis);
            bool onMantis=mantis!=null&&ground&&player.Context.Support.Source==mantis.Support;
            _sawCarrierWind|=mantis!=null&&(mantis.StrongBits!=0||mantis.WeakBits!=0);
            _carrierDriven|=_sawCarrierWind&&mantis!=null&&mantis.transform.position.x>68.5f;
            _upper|=life.Recovery.Checkpoint?.CheckpointId=="forest/1820702166/6271823670815076622/checkpoint-9025530827235013759";
            if(name.StartsWith("S-")&&_phase.StartsWith("s-upper")&&t>.6&&ground&&p.y>53&&p.y<57&&(mantis==null||!mantis.HasRider))
            {Finish(name,false,"Upper ascent returned to the original middle floor before clearing the collapse opening.");return(keys,true);}
            if(_phase=="s-low-left")
            {keys=ground&&t%.9<.18?Keys(InputKey.A,InputKey.Space):Keys(InputKey.A);if(p.x<=54.8f&&ground&&p.y>47)Phase("s-shaft-ready",now);}
            else if(_phase=="s-shaft-ready")
            {keys=Aim(player,54.5f);if(t>.25&&ground)Phase("s-shaft-jump",now);}
            else if(_phase=="s-shaft-jump")
            {keys=Keys(InputKey.D,InputKey.Space);if(player.Context.ContactWall!=0&&p.y>49){_shaftWall=player.Context.ContactWall;Phase("s-shaft-release",now);}}
            else if(_phase=="s-shaft-release")
            {keys=Keys(_shaftWall>0?InputKey.D:InputKey.A);if(t>.06)Phase("s-shaft-walljump",now);}
            else if(_phase=="s-shaft-walljump")
            {keys=Keys((t<.12?_shaftWall:-_shaftWall)>0?InputKey.D:InputKey.A,InputKey.Space);if(p.y>62.5f)Phase("s-shaft-over",now);else if(t>.14&&player.Context.ContactWall!=0&&player.Context.ContactWall!=_shaftWall){_shaftWall=player.Context.ContactWall;Phase("s-shaft-release",now);}}
            else if(_phase=="s-shaft-over")
            {keys=Aim(player,59.96f);if(ground&&p.y>61&&_upper&&Mathf.Abs(p.x-59.96f)<.6f)Phase("s-top-right",now);}
            else if(_phase=="s-platform-drop")
            {keys=Aim(player,65);if(mantis!=null&&mantis.HasRider&&ground)Phase("s-upper-ready",now);else if(ground&&p.y>53&&p.y<57)Phase("s-mantis",now);}
            else if(_phase=="s-mid-ready")
            {keys=Aim(player,69.55f);if(t>.25&&ground&&Mathf.Abs(p.x-69.55f)<.35f)Phase("s-mid-jump",now);}
            else if(_phase=="s-mid-jump")
            {keys=p.y<49.5f?Keys(InputKey.Space):Keys(InputKey.A,InputKey.Space);if(player.Context.ContactWall!=0&&p.y>49)Phase("s-mid-release",now);if(ground&&p.y>53)Phase("s-mid-position",now);else if(t>1.2&&ground)Phase("s-mid-ready",now);}
            else if(_phase=="s-mid-release"){keys=Keys(InputKey.A);if(t>.08)Phase("s-mid-walljump",now);}
            else if(_phase=="s-mid-walljump")
            {keys=t<.16?Keys(InputKey.A,InputKey.Space):Aim(player,62.5f);if(ground&&p.y>53)Phase("s-mid-position",now);else if(t>.8&&player.Context.ContactWall!=0)Phase("s-mid-release",now);else if(t>1.2&&ground)Phase("s-mid-ready",now);}
            else if(_phase=="s-mid-position")
            {keys=Aim(player,62.5f);if(t>.35&&ground&&Mathf.Abs(p.x-62.5f)<.6f)Phase("s-mantis",now);}
            else if(_phase=="s-mantis")
            {var list=Aim(player,65).ToList();if(ground&&t%1<.25)list.Add(InputKey.Space);keys=list.ToArray();if(mantis!=null&&mantis.HasRider&&ground)Phase("s-upper-ready",now);}
            else if(_phase=="s-upper-ready")
            {if(t>.1&&mantis!=null&&mantis.HasRider&&ground)Phase("s-upper-jump",now);else if(t>.3&&ground)Phase("s-mantis",now);}
            else if(_phase=="s-upper-jump")
            {keys=Keys(InputKey.Space);if(t>.28&&flag.CanWave){_waveMark=flag.GeneratedCount;Phase("s-upper-wave",now);}}
            else if(_phase=="s-upper-release"){keys=Keys(InputKey.A);if(t>.08)Phase("s-upper-walljump",now);}
            else if(_phase=="s-upper-walljump")
            {keys=t<.24?Keys(InputKey.A,InputKey.Space):Aim(player,59.96f);if(ground&&p.y>61)Phase("s-upper-fly",now);else if(t>.85&&player.Context.ContactWall!=0)Phase("s-upper-release",now);}
            else if(_phase=="s-upper-wave")
            {keys=t<.06?Keys(InputKey.D):Keys(InputKey.D,InputKey.J,InputKey.Space);if(flag.GeneratedCount>_waveMark)Phase("s-upper-fly",now);}
            else if(_phase=="s-upper-fly")
            {keys=Aim(player,59.96f);if(ground&&p.y>61&&_upper&&Mathf.Abs(p.x-59.96f)<.6f)Phase("s-top-right",now);else if(!flag.InAction&&player.Context.ContactWall!=0&&p.y>57.5f)Phase("s-upper-release",now);else if(ground&&p.y>53&&p.y<57)Phase("s-mantis",now);}
            else if(_phase=="s-top-right")
            {keys=Aim(player,65);if(ground&&p.y>61&&p.x>64.2f)Phase("s-exit-drop",now);}
            else if(_phase=="s-exit-drop")
            {keys=Aim(player,65);if(mantis!=null&&mantis.HasRider&&ground)Phase("s-carrier-drive",now);}
            else if(_phase=="s-carrier-drive")
            {keys=mantis==null?Keys():FollowMantis(player,mantis);if(onMantis&&mantis.transform.position.x>68.5f&&mantis.transform.position.y<52)Phase("s-mantis-exit-ready",now);else if(onMantis&&flag.CanWave&&p.x>mantis.transform.position.x-1.1f&&p.x<mantis.transform.position.x-.8f&&Mathf.Abs(player.Context.Motor.Velocity.x-mantis.Support.Velocity.x)<2){_waveMark=flag.GeneratedCount;Phase("s-carrier-wave",now);}else if(mantis!=null&&!onMantis&&ground&&t>.15)Phase("s-carrier-board-jump",now);}
            else if(_phase=="s-carrier-wave")
            {keys=t<.06?Keys(InputKey.D):flag.InAction&&flag.ActionElapsed>=flag.Tuning.GenerateTime-.02f?Keys(InputKey.J,InputKey.Space):Keys(InputKey.J);if(flag.GeneratedCount>_waveMark)Phase("s-carrier-air",now);}
            else if(_phase=="s-carrier-air")
            {keys=t<.24?Keys(InputKey.D,InputKey.Space):mantis==null?Keys():FollowMantis(player,mantis,0);if(t>.24&&ground)Phase("s-carrier-drive",now);}
            else if(_phase=="s-carrier-board-jump")
            {keys=t<.25?Keys(InputKey.D,InputKey.Space):mantis==null?Keys():FollowMantis(player,mantis,0);if(onMantis||t>.8&&ground)Phase("s-carrier-drive",now);}
            else if(_phase=="s-mantis-exit-ready")
            {keys=mantis==null?Keys():FollowMantis(player,mantis,.6f);if(t>.15&&onMantis&&p.x>mantis.transform.position.x+.35f&&Mathf.Abs(player.Context.Motor.Velocity.x-mantis.Support.Velocity.x)<2)Phase("s-exit-jump",now);}
            else if(_phase=="s-exit-stairs")
            {var move=Aim(player,89.4f).ToList();if(p.x<88.8f&&(t<.24||t%.9<.25))move.Add(InputKey.Space);keys=move.ToArray();if(p.x>88.8f&&p.y>58&&ground)Phase(name=="S-MainAdjacent"?"s-to-bounce":"s-finish",now);}
            else if(_phase=="s-exit-jump")
            {keys=t<.26?Keys(InputKey.D,InputKey.Space):Keys(InputKey.D);if(t>.4&&flag.CanWave){_waveMark=flag.GeneratedCount;Phase("s-exit-wave",now);}}
            else if(_phase=="s-exit-wave")
            {keys=Keys(InputKey.A,InputKey.J,InputKey.Space);if(flag.GeneratedCount>_waveMark)Phase("s-exit-fly",now);}
            else if(_phase=="s-exit-fly")
            {keys=!flag.InAction&&p.x>82.9f?Keys(InputKey.D,InputKey.Space):Keys(InputKey.D);if(ground&&p.x>83&&p.y>53)Phase("s-exit-stairs",now);else if(!flag.InAction&&player.Context.ContactWall!=0){keys=Keys(InputKey.D,InputKey.Space);Phase("s-exit-walljump",now);}}
            else if(_phase=="s-exit-wall-release")
            {keys=Keys(InputKey.D);if(t>.04)Phase("s-exit-walljump",now);}
            else if(_phase=="s-exit-walljump")
            {keys=t<.24?Keys(InputKey.D,InputKey.Space):Keys(InputKey.D);if(ground&&p.y>53)Phase("s-exit-stairs",now);else if(t>.7&&player.Context.ContactWall!=0)Phase("s-exit-wall-release",now);}
            else if(_phase=="s-to-bounce")
            {keys=p.x<95.2f?Keys(InputKey.D):Keys();if(ground&&life.Recovery.Checkpoint?.CheckpointId=="forest/828152402/6271823670815076622/checkpoint-9025530827235013759")Phase("s-finish",now);}
            else if(_phase=="s-finish")
            {var chapter=UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();bool adjacent=name=="S-MainAdjacent";if(t>.7&&ground&&(!adjacent||chapter.LoadedRoomIds.Length==2)){Finish(name,_rode&&_upper&&_carrierDriven&&Stepped.Any(x=>x.Contains("/1137387767/"))&&(!adjacent||chapter.Crossings>0&&chapter.UnloadCount>=2),null);return(keys,true);}}
            else if(_phase=="o-left-approach")
            {if(t>.15&&ground)Phase("o-left-settle",now);}
            else if(_phase=="o-left-settle"){if(t>.1)Phase("o-left-jump",now);}
            else if(_phase=="o-left-jump")
            {keys=Keys(InputKey.Space);if(t>.3&&flag.CanWave){_waveMark=flag.GeneratedCount;Phase("o-left-wave",now);}}
            else if(_phase=="o-left-wave")
            {keys=t<.04?Keys(InputKey.A):Keys(InputKey.A,InputKey.J,InputKey.Space);if(flag.GeneratedCount>_waveMark)Phase("o-left-align",now);if(Has("334394813"))Phase("o-mid-flight",now);}
            else if(_phase=="o-left-align")
            {keys=Aim(player,98.6f);if(Has("334394813"))Phase("o-mid-flight",now);else if(ground&&t>1)Phase("o-left-approach",now);}
            else if(_phase=="o-mid-flight")
            {keys=Aim(player,113.05f);if(ground&&p.y>63&&p.x>112&&p.x<115.5f)Phase("o-mid-edge",now);else if(ground&&p.y>60&&p.x>111)Phase("o-mid-step",now);else if(!_leftBoosted&&flag.CanWave&&!flag.InAction&&p.x>103.5f&&p.x<108&&p.y>61){_leftBoosted=true;_waveMark=flag.GeneratedCount;Phase("o-left-boost",now);}}
            else if(_phase=="o-left-boost")
            {keys=t<.06?Keys(InputKey.A):Keys(InputKey.A,InputKey.J,InputKey.Space);if(flag.GeneratedCount>_waveMark)Phase("o-mid-flight",now);}
            else if(_phase=="o-mid-step")
            {keys=t<.18?Keys(InputKey.D,InputKey.Space):Aim(player,113.05f);if(ground&&p.y>63)Phase("o-mid-edge",now);}
            else if(_phase=="o-mid-edge")
            {keys=Keys(InputKey.D);if(p.x>=114.8f&&ground)Phase("o-gap-jump",now);}
            else if(_phase=="o-gap-jump")
            {keys=Keys(InputKey.D,InputKey.Space);if(t>.06){_waveMark=flag.GeneratedCount;Phase("o-gap-wave",now);}}
            else if(_phase=="o-gap-wave")
            {keys=t<.04?Keys(InputKey.A):Keys(InputKey.A,InputKey.J,InputKey.Space);if(flag.GeneratedCount>_waveMark)Phase("o-right-floor",now);}
            else if(_phase=="o-right-floor")
            {keys=Aim(player,123.9f);if(p.x>122.8f&&ground&&p.y>64)Phase("o-right-mushroom",now);}
            else if(_phase=="o-right-mushroom")
            {keys=t<.25?Keys(InputKey.D,InputKey.Space):Keys(InputKey.D);if(Has("449786399"))Phase("o-right-launched",now);}
            else if(_phase=="o-right-launched")
            {keys=t<.26?Keys(InputKey.D):Keys(InputKey.D,InputKey.J,InputKey.Space);if(t<.1)_waveMark=flag.GeneratedCount;if(flag.GeneratedCount>_waveMark)Phase("o-platform-land",now);}
            else if(_phase=="o-platform-land")
            {keys=p.x>116.5f?Keys(InputKey.A):p.x<114.8f?Keys(InputKey.D):Keys();if(ground&&p.y>69&&Stepped.Any(x=>x.Contains("/578296993/")))Phase("o-upper-run-left",now);}
            else if(_phase=="o-upper-run-left")
            {keys=Keys(InputKey.A);if(p.x<114.4f&&ground)Phase("o-upper-jump",now);}
            else if(_phase=="o-upper-jump")
            {keys=t<.25?Keys(InputKey.A,InputKey.Space):Keys(InputKey.A);if(t>.38&&flag.CanWave){_waveMark=flag.GeneratedCount;Phase("o-upper-wave",now);}}
            else if(_phase=="o-upper-wave")
            {keys=t<.06?Keys(InputKey.D):Keys(InputKey.D,InputKey.J,InputKey.Space);if(flag.GeneratedCount>_waveMark)Phase("o-upper-fly",now);}
            else if(_phase=="o-upper-fly")
            {keys=Aim(player,100);if(ground&&p.y>69&&p.x<103.8f)Phase("o-finish",now);}
            else if(_phase=="o-finish")
            {if(t>.7&&ground){Finish(name,Has("334394813")&&Has("449786399")&&Stepped.Any(x=>x.Contains("/578296993/")),null);return(keys,true);}}
            return(keys,false);
        }
    }
}
