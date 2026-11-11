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
        private static string[] OpeningCases=>new[]{"Opening-W-E-Mid","Opening-E-W-Mid","Opening-W-E-Upper","Opening-E-W-Upper","Opening-Default-W","Opening-Default-E"};
        private static bool _openingAirObserved;
        private static void ConfigureOpening(string name,out WindwardLevel level,out EmberLevelStartMode mode,out Vector2 point,out string checkpoint)
        {
            if(!OpeningCandidate)throw new InvalidOperationException("Explicit multislot candidate required.");
            if(name.StartsWith("Opening-Default-"))
            {
                string start=name.EndsWith("-W")?"WindAboveMantis_Right_Single_Ready":"EndOfForest_Left_Single_Ready";
                level=AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(CandidateRoot+"/"+start+"_Level.asset"));
                // Same formal Position request as the graph's default-spawn button; the preset's entrance remains unchanged.
                mode=EmberLevelStartMode.Position;point=level.RoomTrial.graph.Room(level.RoomTrial.startRoom).StartSpawn(null);checkpoint=null;return;
            }
            string label=name.StartsWith("Opening-W-E")?"WindAboveMantis_Right_Adjacent_Ready":"EndOfForest_Left_Adjacent_Ready";
            level=AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(CandidateRoot+"/"+label+"_Level.asset"));mode=EmberLevelStartMode.Entrance;point=level.PlayerConfig.Spawn;checkpoint=null;
        }
        private static (bool finished,InputKey[] keys) OpeningRoute(string name,double now,Vector2 p,bool ground,WindwardLife life,PlayerController player)
        {
            bool fromW=name.StartsWith("Opening-W-E"),upper=name.EndsWith("Upper");int direction=fromW?1:-1;
            var travel=direction>0?InputKey.D:InputKey.A;var face=direction>0?InputKey.A:InputKey.D;
            var chapter=UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();var flag=player.GetComponent<WindwardFlagActor>().Session;
            double t=Time.timeAsDouble-_phaseGameAt;var keys=Keys();
            if(name.StartsWith("Opening-Default-"))
            {
                var room=WindwardFlowModule.Instance.Level.RoomTrial.graph.Room(name.EndsWith("-W")?W:E);
                if(t>.5)
                {
                    var planned=room.DefaultSpawn;
                    bool atDefault=Mathf.Abs(p.x-planned.x)<.04f&&Mathf.Abs(p.y-planned.y)<.12f;
                    LaunchEvents.Add(new{kind="room-default-spawn",expected=new[]{planned.x,planned.y},actual=new[]{p.x,p.y},ground,chapter.CurrentRoom,chapter.Crossings});
                    Finish(name,atDefault&&ground&&chapter.CurrentRoom==room.RoomId&&chapter.Crossings==0&&chapter.LoadedRoomIds.Length==1&&life.CompletedRecoveries==0&&life.DeathImpulses==0&&flag.WaveUnlocked&&flag.GeneratedCount==0,null);return(true,keys);
                }
                return(false,keys);
            }
            if(life.DeathImpulses>0||life.CompletedRecoveries>0)throw new InvalidOperationException("Wide aperture route must remain continuous and alive.");
            if(chapter.CurrentRoom==(fromW?E:W)&&chapter.Crossings>0&&!_openingAirObserved)
            {
                var box=player.Context.Sensors.Shape.bounds;float split=190.75f-23f/3;
                bool inBand=upper?box.min.y>=split-.02f:box.max.y<=split+.02f;
                LaunchEvents.Add(new{kind="wide-aperture-crossing",band=upper?"upper":"middle",room=chapter.CurrentRoom,chapter.Crossings,x=p.x,y=p.y,bodyMin=box.min.y,bodyMax=box.max.y,split,ground});
                if(!inBand||ground||chapter.Crossings!=1)throw new InvalidOperationException("Crossing did not keep the complete player inside the selected aperture band exactly once.");
                _openingAirObserved=true;Phase("opening-arrive",now);
            }
            if(_phase=="opening-approach")
            {
                float at=fromW?(upper?277.5f:281):upper?289:285.75f;
                if(Settle(player,at,out keys))
                {
                    if(upper){Phase("opening-jump-face",now);keys=Keys(face);}
                    else if(!fromW)Phase("opening-edge",now);
                    else{Phase("opening-jump",now);keys=Keys(travel,InputKey.Space);}
                }
                else if(t>8)throw new InvalidOperationException("Original support for the wide opening was not reached.");
            }
            else if(_phase=="opening-edge")
            {
                keys=Keys(travel);if(p.x<284.5f&&player.Context.JumpWindow.CanJump){Phase("opening-jump",now);keys=Keys(travel,InputKey.Space);}
                else if(t>4)throw new InvalidOperationException("Original middle-band edge not reached.");
            }
            else if(_phase=="opening-jump-face")
            {
                keys=Keys(face);if(Time.fixedTimeAsDouble-_fixedAt>=2*Time.fixedDeltaTime&&player.Context.Facing.FacesRight==!fromW){Phase("opening-jump",now);keys=Keys(InputKey.Space);}
                else if(t>2)throw new InvalidOperationException("Original ground facing for upper jump not selected.");
            }
            else if(_phase=="opening-jump")
            {
                bool hold=Time.fixedTimeAsDouble-_fixedAt<16*Time.fixedDeltaTime;
                keys=upper?(hold?Keys(InputKey.Space):Keys()):(hold?Keys(travel,InputKey.Space):Keys(travel));
                if(upper&&p.y>(fromW?180f:181f)&&flag.CanWave){_waveMark=flag.GeneratedCount;Phase("opening-wave",now);keys=Keys(face,InputKey.J);}
                else if(t>4)throw new InvalidOperationException("Actual jump did not reach the selected opening band.");
            }
            else if(_phase=="opening-face")
            {
                keys=Keys(face);if(Time.fixedTimeAsDouble-_fixedAt>=2*Time.fixedDeltaTime&&player.Context.Facing.FacesRight==!fromW){_waveMark=flag.GeneratedCount;Phase("opening-wave",now);keys=Keys(face,InputKey.J);}
                else if(t>2)throw new InvalidOperationException("Original air-wave facing not selected.");
            }
            else if(_phase=="opening-wave")
            {
                keys=Keys(face,InputKey.J);if(flag.InAction&&flag.ActionElapsed>.06f){Phase("opening-fly",now);keys=Keys(travel);}
                else if(t>3)throw new InvalidOperationException("Original air-wave input not accepted.");
            }
            else if(_phase=="opening-fly")
            {
                keys=Keys(travel);if(t>6)throw new InvalidOperationException("Wide upper-band border not crossed.");
            }
            else if(_phase=="opening-arrive")
            {
                bool settled=Settle(player,fromW?285.75f:281,out keys);
                var expected=WindwardFlowModule.Instance.Level.RoomTrial.graph.PhysicalNeighbors(fromW?E:W).Append(fromW?E:W).ToHashSet();
                if(settled&&_openingAirObserved&&expected.SetEquals(chapter.LoadedRoomIds))
                {Finish(name,chapter.Crossings==1&&(!upper||flag.GeneratedCount==_waveMark+1),null);return(true,keys);}
                if(t>9)throw new InvalidOperationException("Wide opening arrival or neighbor leases did not settle.");
            }
            return(false,keys);
        }
    }
}
