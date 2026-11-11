using System;
using System.Linq;
using Game.Player;
using Game.WindwardPlayer;
using UnityEngine;
using InputKey=UnityEngine.InputSystem.Key;

namespace Game.WindwardFlow.Editor
{
    public static partial class WindwardConnectionClosureAcceptance
    {
        private static int _routeWall;
        // The original accepted input recipes are kept local to their actual source seams.
        // They do not change physics, grant abilities, move actors or replace default-start evidence.
        private static bool SpecialConnection(Case c,PlayerController player,WindwardRoomChapterParticipant chapter,out InputKey[] keys)
        {
            keys=null;if(c.id=="Edge-Forest-18")return ClosureVertical(c,player,chapter,out keys);if(c.id=="Edge-Summit-07")return SummitVertical(c,player,chapter,out keys);if(c.chapter!="Forest")return false;
            int edge=int.Parse(c.id.Substring(c.id.Length-2));if(!new[]{1,2,3,5,7,9,10}.Contains(edge))return false;
            if(_phase is "arrived" or "returned")return false;
            var p=player.Context.Motor.Position;bool ground=player.Context.JumpWindow.HasGroundSupport;var flag=player.GetComponent<WindwardFlagActor>().Session;
            bool back=_phase=="back"||_phase.StartsWith("return-");
            if(back&&chapter.CurrentRoom==c.room&&ground){Phase("returned");keys=Keys();return true;}
            if(!back&&edge!=7&&(edge!=5||p.y>81.3f)&&chapter.CurrentRoom==c.target&&ground){Phase("arrived");keys=Keys();return true;}
            if(T>8)throw new TimeoutException("Source seam input phase did not complete: "+_phase);
            keys=Keys();
            if(edge==1)
            {
                if(_phase=="out"){Phase("teaching-jump");keys=Keys(InputKey.A,InputKey.Space);}
                else if(_phase=="teaching-jump")
                {
                    keys=Jump(player,-1,.28f);
                    if(player.Context.ContactWall!=0&&player.Context.Motor.Velocity.y<4){_routeWall=player.Context.ContactWall;Phase("teaching-release");}
                }
                else if(_phase=="teaching-release"){keys=Keys(_routeWall>0?InputKey.D:InputKey.A);if(T>.08)Phase("teaching-wall");}
                else if(_phase=="teaching-wall")
                {
                    int direction=T<.12?_routeWall:-_routeWall;
                    keys=T<.28?Keys(direction>0?InputKey.D:InputKey.A,InputKey.Space):Keys(direction>0?InputKey.D:InputKey.A);
                    if(p.y>25.4f)Phase("teaching-land");
                    else if(T>.28&&player.Context.ContactWall!=0&&player.Context.Motor.Velocity.y<4){_routeWall=player.Context.ContactWall;Phase("teaching-release");}
                    else if(T>1.2&&ground)Phase("teaching-jump");
                }
                else if(_phase=="teaching-land")keys=Aim(player,25.5f);
                else if(_phase=="back"){keys=Keys(InputKey.A);if(p.x<=23.7f&&ground&&p.y<23)Phase("return-bottom");}
                else if(_phase=="return-bottom")keys=Aim(player,26);
                return true;
            }
            if(edge==2)
            {
                if(_phase=="out")keys=p.x<69.3f?Keys(InputKey.D):Keys();
                else if(_phase=="back"){keys=Keys(InputKey.A,InputKey.Space);if(p.x<=66.5f&&!ground)Phase("return-wave");}
                else if(_phase=="return-wave"){keys=T<.1?Keys(InputKey.D,InputKey.J,InputKey.Space):Keys(InputKey.A,InputKey.Space);if(T>.4)Phase("return-fly");}
                else if(_phase=="return-fly"){keys=p.x>64.5f?Keys(InputKey.A,InputKey.Space):Keys();if(ground&&p.x<65)Phase("return-ledge");}
                else if(_phase=="return-ledge")keys=T%.85<.25?Keys(InputKey.A,InputKey.Space):Keys(InputKey.A);
                return true;
            }
            if(edge==3)
            {
                if(_phase=="out")keys=T<.3?Keys(InputKey.Space):T<.5?Keys(InputKey.Space,InputKey.J):p.y>44.8f&&p.x>77.6f?Keys(InputKey.A):Keys();
                else if(_phase=="back")keys=p.x<79.9f?Keys(InputKey.D):Keys();
                return true;
            }
            if(edge==5)
            {
                if(_phase=="out")Phase("shaft-boost");
                if(_phase=="shaft-boost"){keys=T<.25?Keys(InputKey.Space):T<.6?Keys(InputKey.D,InputKey.J,InputKey.Space):Keys(InputKey.A);if(!flag.InAction&&player.Context.ContactWall!=0&&p.y>70){_routeWall=player.Context.ContactWall;Phase("shaft-release");}}
                else if(_phase=="shaft-release"){keys=Keys(_routeWall>0?InputKey.D:InputKey.A);if(T>.06)Phase("shaft-jump");}
                else if(_phase=="shaft-jump"){keys=Keys((T<.12?_routeWall:-_routeWall)>0?InputKey.D:InputKey.A,InputKey.Space);if(p.y>82.1f)Phase("shaft-top");else if(T>.14&&player.Context.ContactWall!=0&&player.Context.ContactWall!=_routeWall){_routeWall=player.Context.ContactWall;Phase("shaft-release");}}
                else if(_phase=="shaft-top")keys=Aim(player,97.5f);
                else if(_phase=="back"){keys=Aim(player,95);if(p.y<76)Phase("return-bottom");}
                else if(_phase=="return-bottom")keys=Aim(player,96.5f);
                return true;
            }
            if(edge==7)
            {
                if(_phase=="out"){keys=Aim(player,158.2f);if(ground&&p.x>157.8f)Phase("lonely-jump");}
                else if(_phase=="lonely-jump"){keys=T<.3?Keys(InputKey.D,InputKey.Space):Keys(InputKey.D);if(T>.32&&player.Context.ContactWall>0)Phase("lonely-release");if(p.y>96.8f)Phase("lonely-land");}
                else if(_phase=="lonely-release"){keys=Keys(InputKey.D);if(T>.06)Phase("lonely-wall");}
                else if(_phase=="lonely-wall"){keys=T<.35?Keys(InputKey.D,InputKey.Space):Aim(player,159.5f);if(p.y>96.8f)Phase("lonely-land");}
                else if(_phase=="lonely-land"){keys=Aim(player,159.5f);if(ground&&chapter.CurrentRoom==c.target)Phase("lonely-left");}
                else if(_phase=="lonely-left"){keys=Keys(InputKey.A);if(T>.08)Phase("lonely-hop");}
                else if(_phase=="lonely-hop"){keys=Aim(player,154.64f).Concat(T<.45?Keys(InputKey.Space):Keys()).ToArray();if(ground&&p.x<155.5f)Phase("arrived");}
                else if(_phase=="back"){keys=Aim(player,158);if(p.y<94)Phase("return-bottom");}
                else if(_phase=="return-bottom")keys=Aim(player,155);
                return true;
            }
            bool dr=edge==9;float align=dr?207.5f:228.3f,baseY=dr?86.6f:113.6f,landY=dr?96.8f:120.8f,border=dr?94.75f:117.75f,landing=dr?207.7f:226;
            if(_phase=="out"){if(Settle(player,align,out keys))Phase("vertical-jump");}
            else if(_phase=="vertical-jump"){keys=p.y<baseY+2.7f?Keys(InputKey.Space):Keys(InputKey.D);if(player.Context.ContactWall!=0&&player.Context.Motor.Velocity.y<4){_routeWall=player.Context.ContactWall;Phase("vertical-release");}}
            else if(_phase=="vertical-release"){keys=Keys(_routeWall>0?InputKey.D:InputKey.A);if(T>.08)Phase("vertical-wall");}
            else if(_phase=="vertical-wall"){
                int direction=dr&&T>.12?-_routeWall:_routeWall;keys=T<.26?Keys(direction>0?InputKey.D:InputKey.A,InputKey.Space):Keys(direction>0?InputKey.D:InputKey.A);
                if(p.y>landY)Phase("vertical-land");else if(T>.28&&player.Context.ContactWall!=0&&player.Context.Motor.Velocity.y<4){_routeWall=player.Context.ContactWall;Phase("vertical-release");}
            }
            else if(_phase=="vertical-land")keys=Aim(player,landing);
            else if(_phase=="back"){keys=Aim(player,dr?206:224);if(p.y<border-.6f)Phase("return-bottom");}
            else if(_phase=="return-bottom")keys=Aim(player,dr?207.5f:228.5f);
            return true;
        }

        private static bool SummitVertical(Case c,PlayerController player,WindwardRoomChapterParticipant chapter,out InputKey[] keys)
        {
            keys=Keys();if(_phase is "arrived" or "returned")return false;
            var p=player.Context.Motor.Position;bool ground=player.Context.JumpWindow.HasGroundSupport;var flag=player.GetComponent<WindwardFlagActor>().Session;
            bool back=_phase=="back"||_phase.StartsWith("return-");
            if(back&&chapter.CurrentRoom==c.room&&ground){Phase("returned");return true;}
            if(!back&&chapter.CurrentRoom==c.target&&ground){Phase("arrived");return true;}
            if(T>8)throw new TimeoutException("Summit original vertical passage phase did not complete: "+_phase);
            if(_phase=="out")
            {
                keys=Jump(player,1,.28f);
                if(p.y>71.2f&&flag.CanWave){Phase("summit-air-wave");keys=Keys(InputKey.A,InputKey.J);}
            }
            else if(_phase=="summit-air-wave")
            {
                keys=Keys(InputKey.A,InputKey.J);
                if(flag.GeneratedCount>0)Phase("summit-upper-land");
            }
            else if(_phase=="summit-upper-land")keys=Aim(player,295);
            else if(_phase=="back")
            {
                // The actual Scheme slot for drop-through is disabled. Walk through the normalized two-cell return gap in the new content candidate.
                keys=Aim(player,293.25f);
                if(p.y<71.9f&&!ground)Phase("return-under-platform");
            }
            else if(_phase=="return-under-platform")keys=Aim(player,293.25f);
            return true;
        }
    }
}
