using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Game.Entity;
using Game.Player;
using Game.WindwardPlayer;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using InputKey = UnityEngine.InputSystem.Key;

namespace Game.WindwardFlow.Editor
{
    public static partial class WindwardForestCanopyAcceptance
    {
        private static readonly List<object> ExtraFrames = new(), PlatformEvents = new();
        private static readonly HashSet<string> DeathContacts = new();
        private static readonly Dictionary<string,int> Cycles = new();
        private static readonly List<(CollapsingPlatform2D source,Action<CollapsingPlatformPhase> callback)> PlatformSubs = new();
        private static PlayerController _healthPlayer;
        private static Action<float,float> _healthCallback;
        private static bool _rode,_wind,_returnRequested,_returned;
        private static void ResetExtra(){ExtraFrames.Clear();PlatformEvents.Clear();DeathContacts.Clear();Cycles.Clear();_rode=_wind=_returnRequested=_returned=false;}
        private static void ReleaseExtra()
        {
            if(_healthPlayer!=null&&_healthCallback!=null)_healthPlayer.Context.Health.Changed-=_healthCallback;
            _healthPlayer=null;_healthCallback=null;
            foreach(var s in PlatformSubs)if(s.source!=null)s.source.PhaseChanged-=s.callback;
            PlatformSubs.Clear();
        }
        private static void ObserveExtra(PlayerController player)
        {
            _healthPlayer=player;_healthCallback=(before,after)=>{if(after>0)return;var shape=player.GetComponent<BoxCollider2D>();foreach(var trap in UnityEngine.Object.FindObjectsByType<EntityContactTrap>())if(trap.Shape!=null&&trap.Shape.Distance(shape).isOverlapped)DeathContacts.Add(trap.StableId);};
            player.Context.Health.Changed+=_healthCallback;
            foreach(var platform in UnityEngine.Object.FindObjectsByType<CollapsingPlatform2D>())
            {
                string id=platform.StableId;Cycles[id]=platform.Phase==CollapsingPlatformPhase.Counting?1:0;PlatformEvents.Add(new{elapsed=0d,id,phase=platform.Phase.ToString(),cycle=Cycles[id],initialObservation=true});Action<CollapsingPlatformPhase> callback=phase=>{int c=Cycles[id];if(c<4){if(phase==CollapsingPlatformPhase.Counting)c=1;else if(phase==CollapsingPlatformPhase.Hidden&&c==1)c=2;else if(phase==CollapsingPlatformPhase.WaitingForClearance&&c==2)c=3;else if(phase==CollapsingPlatformPhase.Ready&&c==3)c=4;Cycles[id]=c;}PlatformEvents.Add(new{elapsed=EditorApplication.timeSinceStartup-_at,id,phase=phase.ToString(),cycle=c});};
                platform.PhaseChanged+=callback;PlatformSubs.Add((platform,callback));
            }
        }
        private static void SampleExtra(PlayerController player)
        {
            var carriers=UnityEngine.Object.FindObjectsByType<WindwardCarrierMotion>();
            foreach(var c in carriers){var view=c.GetComponent<WindwardCarrierPresentation>();_rode|=c.HasRider;_wind|=c.StrongBits!=0||c.WeakBits!=0;_returnRequested|=view.DeathReturnRequests>0;_returned|=view.ReturnCount>0;}
            if(ExtraFrames.Count==0||EditorApplication.timeSinceStartup-_at-(double)((Newtonsoft.Json.Linq.JObject)Newtonsoft.Json.Linq.JObject.FromObject(ExtraFrames.Last()))["elapsed"]>.05)
                ExtraFrames.Add(new{elapsed=EditorApplication.timeSinceStartup-_at,carriers=carriers.Select(c=>{var v=c.GetComponent<WindwardCarrierPresentation>();return new{c.name,x=c.transform.position.x,y=c.transform.position.y,c.HasRider,c.StrongBits,c.WeakBits,c.WindTarget,c.Returning,v.ReturnCount,v.OriginEventCount,v.DeathReturnRequests,origin=new[]{v.Origin.x,v.Origin.y}};}).ToArray(),platforms=UnityEngine.Object.FindObjectsByType<CollapsingPlatform2D>().Select(c=>new{c.StableId,phase=c.Phase.ToString()}).ToArray()});
        }
        private static object ExtraResult()=>new{rode=_rode,wind=_wind,returnRequested=_returnRequested,returned=_returned,deathContacts=DeathContacts.ToArray(),platformEvents=PlatformEvents.ToArray(),cycles=Cycles,observations=ExtraFrames.ToArray()};
        private static object Terminal()
        {
            var player=PlayerModule.Instance?.Controller;var flow=WindwardFlowModule.Instance;if(player==null||flow?.Active==null)return null;
            var p=player.Context.Motor.Position;return new{x=p.x,y=p.y,ground=player.Context.JumpWindow.HasGroundSupport,state=player.CurrentStateId,health=player.Context.Health.Current,player=player.GetEntityId().ToString(),run=flow.RunId,room=_chapter?.CurrentRoom,loaded=_chapter?.LoadedRoomIds,checkpoint=flow.Active.Recovery.Checkpoint?.CheckpointId,flow.Active.IsDying,flow.Active.IsRebirthing,flow.Active.CompletedRecoveries,music=_presentation?.MusicStarts};
        }
        private static string InitialPhase(string name)=>name switch{"M-S"=>"rise","S-O"=>"east","S-Death" or "O-Death"=>"hazard","S-Platform" or "O-Platform"=>"platform","S-Carrier"=>"carrier",_=>"mushroom"};
        private static (bool finished,InputKey[] keys) Drive(string name,double now,PlayerController player,WindwardFlowModule flow)
        {
            var life=flow.Active;var p=player.Context.Motor.Position;bool ground=player.Context.JumpWindow.HasGroundSupport;var flag=player.GetComponent<WindwardFlagActor>().Session;
            double t=now-_phaseAt;var keys=Array.Empty<InputKey>();
            if(_phase=="checkpoint")
            {if(t>.6&&ground&&life.Recovery.Checkpoint?.CheckpointId==Checkpoint(name)){ReleaseInput();ReleaseMushrooms();ReleaseExtra();Phase("reload",now);Reload(flow.Level).Forget();return(false,keys);}}
            else if(_phase=="reload"){if(_reloadError!=null)throw new InvalidOperationException(_reloadError);if(_reloadDone){RestrictInput();Phase("continued",now);}}
            else if(_phase=="continued")
            {if(t<.08)keys=new[]{InputKey.D};if(t>.8&&ground){Finish(name,flow.RunId==_initialRun&&life.Recovery.Checkpoint?.CheckpointId==Checkpoint(name)&&(!name.EndsWith("Death")||_recovered&&DeathContacts.Count>0));return(true,keys);}}
            else if(_phase=="hazard")
            {keys=name=="O-Death"&&t<.25?new[]{InputKey.D,InputKey.Space}:new[]{InputKey.D};if(name=="S-Death"&&p.x>=68)keys=Array.Empty<InputKey>();if(name=="O-Death"&&p.x>=105)keys=Array.Empty<InputKey>();if(life.IsDying)Phase("recovery",now);}
            else if(_phase=="recovery")
            {if(life.CompletedRecoveries>0&&!life.IsDying&&!life.IsRebirthing&&ground){_recovered=true;ReleaseInput();ReleaseMushrooms();ReleaseExtra();Phase("reload",now);Reload(flow.Level).Forget();return(false,keys);}}
            else if(_phase=="rise")
            {keys=t<.3?new[]{InputKey.Space}:t<.5?new[]{InputKey.Space,InputKey.J}:p.y>44.8f&&p.x>77.6f?new[]{InputKey.A}:Array.Empty<InputKey>();if(_chapter.CurrentRoom=="wwr-forest-7553d1e6c32e272b"&&ground&&p.y>45)Phase("top-settle",now);}
            else if(_phase=="top-settle"){if(t>.7)Phase("return-left",now);}
            else if(_phase=="return-left")
            {keys=p.x<79.9f?new[]{InputKey.D}:Array.Empty<InputKey>();if(_chapter.CurrentRoom=="wwr-forest-9ce2e49aa8757c03"&&ground&&p.y<43){Finish(name,_crossings>=2&&_unloads>0&&_loads>=4&&life.CompletedRecoveries==0);return(true,keys);}}
            else if(_phase=="east")
            {keys=new[]{InputKey.D};if(p.x>96.7f&&ground)Phase("east-settle",now);}
            else if(_phase=="east-settle"){if(t>.8)Phase("west",now);}
            else if(_phase=="west")
            {keys=new[]{InputKey.A};if(p.x<89.3f&&ground)Phase("west-settle",now);}
            else if(_phase=="west-settle"){if(t>.8){Finish(name,_crossings>=2&&_unloads>0&&_loads>=4&&life.CompletedRecoveries==0);return(true,keys);}}
            else if(_phase=="platform")
            {
                float x=name=="S-Platform"?65:115.5f;if(p.x<x-.1f)keys=new[]{InputKey.D};
                if(name=="O-Platform"){keys=new[]{InputKey.D,InputKey.Space};if(_launchCount>0)Phase("o-platform-flight",now);}
                string prefix=name=="S-Platform"?"forest/1137387767/":"forest/578296993/";
                if(Cycles.Any(c=>c.Key.StartsWith(prefix)&&c.Value==4)){Finish(name,true);return(true,keys);}
            }
            else if(_phase=="o-platform-flight")
            {keys=t<.26?new[]{InputKey.D}:new[]{InputKey.D,InputKey.J,InputKey.Space};if(_generated>0)Phase("o-platform-landing",now);}
            else if(_phase=="o-platform-landing")
            {keys=p.x>116.5f?new[]{InputKey.A}:p.x<114.8f?new[]{InputKey.D}:Array.Empty<InputKey>();if(Cycles.Any(c=>c.Key.StartsWith("forest/578296993/")&&c.Value==4)){Finish(name,true);return(true,keys);}}
            else if(_phase=="mushroom")
            {
                float x=name=="O-Mushroom98"?98:126;
                keys=t<.25?new[]{InputKey.D,InputKey.Space}:p.x<x?new[]{InputKey.D}:Array.Empty<InputKey>();
                if(name=="O-Mushroom98"){keys=new[]{InputKey.D};if(p.x>=99.6f&&ground)Phase("mushroom98-settle",now);}
                string prefix=name=="O-Mushroom98"?"forest/334394813/":"forest/449786399/";
                if(Launches.Any(o=>Newtonsoft.Json.JsonConvert.SerializeObject(o).Contains(prefix)))Phase("launch-observe",now);
            }
            else if(_phase=="mushroom98-settle"){if(t>.25)Phase("mushroom98-jump",now);}
            else if(_phase=="mushroom98-jump")
            {keys=t<.3?new[]{InputKey.Space}:t<.5?new[]{InputKey.J,InputKey.Space}:p.y>62.7f&&p.x>98.8f?new[]{InputKey.A}:Array.Empty<InputKey>();if(_launchCount>0)Phase("launch-observe",now);}
            else if(_phase=="launch-observe")
            {if(t>.12){var v=player.Context.Motor.Velocity;Finish(name,!life.IsDying&&life.CompletedRecoveries==0&&v.y>0&&(name=="O-Mushroom98"?v.x>3:v.x< -3));return(true,keys);}}
            else if(_phase=="carrier")
            {
                if(!_rode){var approach=new List<InputKey>();if(p.x<64.8f)approach.Add(InputKey.D);else if(p.x>65.2f)approach.Add(InputKey.A);if(ground&&t%1<.25)approach.Add(InputKey.Space);keys=approach.ToArray();}
                else if(!_wind)keys=t%.5<.2?new[]{InputKey.J}:Array.Empty<InputKey>();
                else if(!_returnRequested)keys=t%.8<.2?new[]{InputKey.D,InputKey.Space}:new[]{InputKey.D};
                if(_rode&&_wind&&_returnRequested&&_returned&&life.CompletedRecoveries>0&&!life.IsDying&&!life.IsRebirthing&&ground){var c=UnityEngine.Object.FindAnyObjectByType<WindwardCarrierPresentation>();Finish(name,life.DeathImpulses==1&&c.DeathReturnRequests==1&&c.ReturnCount==1);return(true,keys);}
            }
            if((name=="M-S"||name=="S-O"||name.Contains("Mushroom"))&&life.IsDying)throw new InvalidOperationException("Original hazard hit during continuous passage/launch; preserve trajectory.");
            return(false,keys);
        }
    }
}
