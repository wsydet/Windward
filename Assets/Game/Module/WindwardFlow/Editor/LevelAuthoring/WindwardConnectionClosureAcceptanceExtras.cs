using System;
using System.Collections.Generic;
using System.Linq;
using Game.Player;
using Game.WindwardPlayer;
using UnityEngine;
using InputKey=UnityEngine.InputSystem.Key;

namespace Game.WindwardFlow.Editor
{
    public static partial class WindwardConnectionClosureAcceptance
    {
        private static WindwardRoomChapterParticipant _crossingOwner;
        private static WindwardRoomCrossing? _crossing;
        private static int _canonicalCount;
        private static bool _rodeCloud,_windCloud;
        private static float _cloudDisplacement;
        private static IEnumerable<Case> ExtraCases()
        {
            const string w="wwr-forest-ed582e94a0975415",e="wwr-forest-fdaecf5e5fc11fc2";
            foreach(bool upper in new[]{false,true})
            {
                yield return new Case{id="Wide-WindToEnd-"+(upper?"Upper":"Middle"),kind="Wide",chapter="Forest",room=w,target=e,port="opening-east-passage",targetPort="opening-west-passage",x=upper?282.9f:281,y=upper?177.73f:177.66f,upper=upper,adjacent=true};
                yield return new Case{id="Wide-EndToWind-"+(upper?"Upper":"Middle"),kind="Wide",chapter="Forest",room=e,target=w,port="opening-west-passage",targetPort="opening-east-passage",x=upper?286.25f:285.75f,y=177.66f,upper=upper,adjacent=true};
            }
            yield return new Case{id="Cloud-MoveWithCloud",kind="Cloud",chapter="Summit",room="wwr-summit-395565921bbd0ba2",actor="summit/396141561/cloud-6456879110428914513",x=-12.25f,y=-6.339982f,adjacent=true};
            yield return new Case{id="Cloud-FollowCloud",kind="Cloud",chapter="Summit",room="wwr-summit-926e0f0c9931741e",actor="summit/76595666/cloud-6456879110428914513",x=142,y=30.66f,adjacent=true};
        }
        private static void ResetExtras(){_crossing=null;_canonicalCount=0;_rodeCloud=_windCloud=false;_cloudDisplacement=0;}
        private static void ObserveExtras()
        {
            if(Current.kind!="Wide")return;
            _crossingOwner=UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();
            _crossingOwner.Crossed+=CrossingObserved;
        }
        private static void ReleaseExtras(){if(_crossingOwner!=null)_crossingOwner.Crossed-=CrossingObserved;_crossingOwner=null;}
        private static void CrossingObserved(WindwardRoomCrossing crossing)
        {
            _canonicalCount++;_crossing=crossing;var p=crossing.Position;var box=crossing.Body;
            Events.Add(new{kind="canonical-crossing",crossing.FromRoom,crossing.ToRoom,crossing.Port,crossing.Ordinal,position=new[]{p.x,p.y},body=new[]{box.min.x,box.min.y,box.max.x,box.max.y},crossing.Grounded,crossing.FixedTime});
        }
        private static InputKey[] Wide(Case c,PlayerController player,WindwardLife life,WindwardRoomChapterParticipant chapter)
        {
            var p=player.Context.Motor.Position;bool ground=player.Context.JumpWindow.HasGroundSupport;
            int direction=c.room=="wwr-forest-ed582e94a0975415"?1:-1;var toward=direction>0?InputKey.D:InputKey.A;var opposite=direction>0?InputKey.A:InputKey.D;
            var flag=player.GetComponent<WindwardFlagActor>().Session;
            if(_crossing.HasValue&&_phase!="wide-land")
            {
                var cross=_crossing.Value;const float split=190.75f-23f/3f;
                bool height=c.upper?cross.Position.y>=split:cross.Position.y<split;
                if(cross.FromRoom!=c.room||cross.ToRoom!=c.target||cross.Port!=c.port||cross.Grounded||cross.Body.min.y<176.74f||cross.Body.max.y>190.76f||!height)
                    throw new InvalidOperationException("Canonical crossing did not satisfy the selected reachable height and whole physical aperture.");
                Phase("wide-land");
            }
            if(_phase=="observe"){Phase(c.upper?"wide-face":"wide-jump");return Keys();}
            if(_phase=="wide-face")
            {
                if(player.Context.Facing.FacesRight==(direction<0)){Phase(direction>0?"wide-align":"wide-jump");return Keys();}
                if(T>1)throw new TimeoutException("Facing did not settle on safe original support");return Keys(opposite);
            }
            if(_phase=="wide-align")
            {
                InputKey[] aligned;
                if(Settle(player,279.8f,out aligned)){Phase("wide-jump");return Keys();}
                if(T>5)throw new TimeoutException("Upper aperture launch support did not settle");
                return aligned;
            }
            if(_phase=="wide-jump")
            {
                if(c.upper)
                {
                    if(p.y>181.3f&&flag.CanWave){Phase("wide-wave");return Keys(opposite,InputKey.J);}
                    if(T>2)throw new TimeoutException("Upper aperture takeoff did not reach wave height");return direction>0&&T<.08?Keys(opposite,InputKey.Space):T<.32?Keys(InputKey.Space):Keys();
                }
                if(T>2)throw new TimeoutException("Middle aperture crossing not reached");return T<.32?Keys(toward,InputKey.Space):Keys(toward);
            }
            if(_phase=="wide-wave"){if(flag.GeneratedCount>0){Phase("wide-cross");return Keys(toward);}if(T>.7)throw new TimeoutException("Air-wave was not generated");return Keys(opposite,InputKey.J);}
            if(_phase=="wide-cross"){if(T>2)throw new TimeoutException("Upper aperture crossing not reached");return Keys(toward);}
            if(_phase=="wide-land")
            {
                float x=direction>0?285.75f:281;InputKey[] keys;
                if(Settle(player,x,out keys)&&T>.4&&Expected(chapter,life).SetEquals(chapter.LoadedRoomIds)){bool pass=_canonicalCount==1&&chapter.Crossings==1;Finish(pass,pass?null:"Wide crossing counted more than once");}
                if(T>5)throw new TimeoutException("Wide destination did not settle");return keys;
            }
            return Keys();
        }
        private static InputKey[] Cloud(Case c,PlayerController player,WindwardLife life,WindwardRoomChapterParticipant chapter)
        {
            var cloud=UnityEngine.Object.FindObjectsByType<WindwardCarrierMotion>().Single(m=>m.Kind==WindwardCarrierKind.Cloud&&m.name==c.actor);
            var view=cloud.GetComponent<WindwardCarrierPresentation>();var p=player.Context.Motor.Position;
            _rodeCloud|=cloud.HasRider;_windCloud|=cloud.StrongBits!=0||cloud.WeakBits!=0;
            _cloudDisplacement=Mathf.Max(_cloudDisplacement,Mathf.Abs(cloud.transform.position.x-view.Origin.x));
            if(_phase=="observe"){Phase("cloud-board");return Keys();}
            if(_phase=="cloud-board")
            {
                if(cloud.HasRider){Events.Add(new{kind="cloud-board",c.actor,x=p.x,y=p.y});Phase("cloud-wave");return Keys();}
                if(T>4)throw new TimeoutException("Original cloud could not be boarded by this input plan");
                if(T<.3)return Keys(InputKey.D,InputKey.Space);int direction=cloud.transform.position.x>p.x?1:-1;return Time.timeAsDouble<_jumpUntil||BlockedInput(player,direction)?Jump(player,direction,.28f):Aim(player,cloud.transform.position.x);
            }
            if(_phase=="cloud-wave")
            {
                if(T<.2)return Keys(InputKey.D,InputKey.J);
                if(_windCloud&&_cloudDisplacement>.2f){Events.Add(new{kind="cloud-wind",c.actor,cloud.StrongBits,cloud.WeakBits,_cloudDisplacement});Phase("cloud-leave");return Keys();}
                if(T>3)throw new TimeoutException("No actual cloud wind response/displacement observed");return Aim(player,cloud.transform.position.x);
            }
            if(_phase=="cloud-leave")
            {
                if(!cloud.HasRider&&player.Context.JumpWindow.HasGroundSupport&&Mathf.Abs(p.x-c.x)<.4){Phase("cloud-return");return Keys();}
                if(T>4)throw new TimeoutException("Cloud dismount did not reach original safe support");
                int direction=p.x>c.x?-1:1;return cloud.HasRider?Jump(player,direction):Aim(player,c.x);
            }
            if(_phase=="cloud-return")
            {
                if(view.ReturnCount>0&&!cloud.Returning&&!cloud.CloudStarted&&player.Context.JumpWindow.HasGroundSupport){bool pass=_rodeCloud&&_windCloud&&_cloudDisplacement>.2f&&Expected(chapter,life).SetEquals(chapter.LoadedRoomIds);Events.Add(new{kind="cloud-returned",view.ReturnCount,view.OriginEventCount,_rodeCloud,_windCloud,_cloudDisplacement});Finish(pass,pass?null:"Cloud ownership/return mismatch");return Keys();}
                if(T>10)throw new TimeoutException("Original cloud return animation did not complete");return Aim(player,c.x);
            }
            return Keys();
        }
    }
}
