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
        private static Case[] Cases()
        {
            var cases=new List<Case>();
            foreach(string chapter in new[]{"Prologue","Forest","Summit"})
            {
                var graph=Graph(chapter);foreach(var node in graph.nodes)cases.Add(new Case{id="Default-"+chapter+"-"+node.room.name,kind="Default",chapter=chapter,room=node.room.RoomId});
                for(int i=0;i<graph.connections.Length;i++){var edge=graph.connections[i];cases.Add(new Case{id="Edge-"+chapter+"-"+i.ToString("D2"),kind="Connection",chapter=chapter,room=edge.fromRoom,target=edge.toRoom,port=edge.fromPort,targetPort=edge.toPort,adjacent=true});}
                string sample=chapter=="Prologue"?"wwr-prologue-4731e58e3d55a12c":chapter=="Forest"?"wwr-forest-ace469229fdc7fa9":"wwr-summit-b331ec1fdb078ccf";
                foreach(string state in new[]{"Locked","Ready","Spent"})cases.Add(new Case{id="State-"+chapter+"-"+state,kind="State",chapter=chapter,room=sample,state=state});
                cases.Add(new Case{id="Cancel-"+chapter,kind="Cancel",chapter=chapter,room=graph.nodes[0].room.RoomId,adjacent=true});
            }
            foreach(var node in Graph("Summit").nodes)cases.Add(new Case{id="Death-Summit-"+node.room.name,kind="Death",chapter="Summit",room=node.room.RoomId,checkpoint=node.room.CheckpointIds.Single(),trap=node.room.RoomId=="wwr-summit-d9dd906c0be05107"?"summit/671313029/danger-9159914072777334422":null,adjacent=true});
            cases.Add(new Case{id="Death-Prologue-A",kind="Death",chapter="Prologue",room="wwr-prologue-e918f1e550fd598f",checkpoint=Graph("Prologue").Room("wwr-prologue-e918f1e550fd598f").CheckpointIds.Single(),adjacent=true});
            cases.Add(new Case{id="Death-Forest-RestoredBetween",kind="Death",chapter="Forest",room="wwr-forest-76b24395fccdde01",checkpoint=Graph("Forest").Room("wwr-forest-76b24395fccdde01").CheckpointIds.First(),trap="forest/1837064306/danger-9159914072777334422",adjacent=true});
            cases.AddRange(ExtraCases());
            cases.AddRange(ClosureCases());
            return cases.ToArray();
        }
        private static InputKey[] Keys(params InputKey[] keys)=>keys;
        private static bool BlockedInput(PlayerController player,int direction)
        {
            if(player.Context.ContactWall==direction)return true;
            var contacts=new List<ContactPoint2D>();player.Context.Motor.Body.GetContacts(contacts);
            return contacts.Any(contact=>contact.enabled&&contact.normal.x*direction<-.9f);
        }
        private static InputKey[] Aim(PlayerController player,float x)
        {float vx=player.Context.Motor.Velocity.x;float stop=player.Context.Motor.Position.x+vx*Mathf.Abs(vx)/120;return stop>x+.12f?Keys(InputKey.A):stop<x-.12f?Keys(InputKey.D):Keys();}
        private static bool Settle(PlayerController player,float x,out InputKey[] keys)
        {keys=Aim(player,x);bool stable=player.Context.JumpWindow.HasGroundSupport&&Mathf.Abs(player.Context.Motor.Position.x-x)<.18f&&Mathf.Abs(player.Context.Motor.Velocity.x)<.5f;if(!stable)_settled=-1;else if(_settled<0)_settled=Time.timeAsDouble;return stable&&Time.timeAsDouble-_settled>.2;}
        private static InputKey[] Jump(PlayerController player,int direction,float hold=.24f)
        {
            double now=Time.timeAsDouble;if(now>=_releaseUntil&&(player.Context.JumpWindow.CanJump||player.Context.ContactWall==direction&&player.Context.Motor.Velocity.y<3)){_jumpUntil=now+hold;_releaseUntil=_jumpUntil+.09;}
            if(direction==0)return now<_jumpUntil?Keys(InputKey.Space):Keys();
            var key=direction>0?InputKey.D:InputKey.A;return now<_jumpUntil?Keys(key,InputKey.Space):Keys(key);
        }
        private static InputKey[] Route(Case c,PlayerController player,WindwardLife life,WindwardRoomChapterParticipant chapter)
        {
            var p=player.Context.Motor.Position;bool ground=player.Context.JumpWindow.HasGroundSupport;var flag=player.GetComponent<WindwardFlagActor>().Session;
            if(_phase=="warmup"){if(ground&&!life.IsRebirthing&&T>.75)Phase(c.kind=="Connection"?"out":c.kind=="Death"?"death-approach":"observe");return Keys();}
            if(c.kind=="Default")
            {
                var expected=WindwardFlowModule.Instance.Level.RoomTrial.StartSpawn;
                if(T>.6&&ground){bool pass=Mathf.Abs(p.x-expected.x)<.04f&&Mathf.Abs(p.y-expected.y)<.3f&&chapter.CurrentRoom==c.room&&chapter.Crossings==0&&Expected(chapter,life).SetEquals(chapter.LoadedRoomIds);Finish(pass,pass?null:"Default position/owner/retention did not match");}
                return Keys();
            }
            if(c.kind=="State")
            {
                if(T>.2&&T<.4)return Keys(InputKey.J);
                if(T>2.3&&ground){bool pass=flag.WaveUnlocked==(c.state!="Locked")&&(flag.GeneratedCount==1)==(c.state=="Ready")&&Expected(chapter,life).SetEquals(chapter.LoadedRoomIds);Finish(pass,pass?null:"State or stable support mismatch");}
                return Keys();
            }
            if(c.kind=="Cancel"){Finish(false,"Preparation cancellation milestone was not observed before Ready");return Keys();}
            if(c.kind=="Connection")return Connection(c,player,life,chapter);
            if(c.kind=="Death")return Death(c,player,life,chapter);
            if(c.kind=="Wide")return Wide(c,player,life,chapter);
            if(c.kind=="Cloud")return Cloud(c,player,life,chapter);
            throw new InvalidOperationException("Selected case handler is not implemented: "+c.kind);
        }
        private static InputKey[] Connection(Case c,PlayerController player,WindwardLife life,WindwardRoomChapterParticipant chapter)
        {
            if(c.id=="Walk-Summit-00")return WalkSeam(c,player,life,chapter);
            InputKey[] special;if(SpecialConnection(c,player,chapter,out special))return special;
            var graph=WindwardFlowModule.Instance.Level.RoomTrial.graph;bool returning=_phase is "back" or "returned";var room=graph.Room(returning?c.target:c.room);var port=room.Port(returning?c.targetPort:c.port);var destination=graph.Room(returning?c.room:c.target).Port(returning?c.port:c.targetPort);var p=player.Context.Motor.Position;var anchor=room.Anchor(port);InputKey[] keys;
            if(_phase is "out" or "back")
            {
                string goal=returning?c.room:c.target;if(chapter.CurrentRoom==goal){Events.Add(new{kind="crossing-observed",from=room.RoomId,to=goal,chapter.Crossings,x=p.x,y=p.y});Phase(returning?"returned":"arrived");return Keys();}
                if(T>14)throw new TimeoutException("Declared boundary was not crossed: "+port.Key);
                if(port.side==WindwardRoomSide.Right)return Time.timeAsDouble<_jumpUntil||BlockedInput(player,1)?Jump(player,1):Keys(InputKey.D);
                if(port.side==WindwardRoomSide.Left)return Time.timeAsDouble<_jumpUntil||BlockedInput(player,-1)?Jump(player,-1):Keys(InputKey.A);
                int direction=Mathf.Abs(p.x-anchor.x)<.15f?0:p.x<anchor.x?1:-1;
                if(port.side==WindwardRoomSide.Top)return Jump(player,direction);
                return Aim(player,anchor.x);
            }
            if(_phase is "arrived" or "returned")
            {
                if(c.id=="Edge-Forest-14"&&_phase=="returned"&&T<.28)return Keys(InputKey.D,InputKey.Space);
                bool stable=Settle(player,destination.spawn.x,out keys);
                if(stable&&Mathf.Abs(p.y-destination.spawn.y)<.35f&&T>.3&&Expected(chapter,life).SetEquals(chapter.LoadedRoomIds))
                {
                    if(_phase=="arrived"){Phase("back");return Keys();}
                    bool passed=chapter.Crossings==2;Finish(passed,passed?null:"Expected exactly one crossing each direction");return Keys();
                }
                if(T>10)throw new TimeoutException("Arrival support or complete neighbor set did not settle");
                int direction=keys.Contains(InputKey.D)?1:keys.Contains(InputKey.A)?-1:0;if(direction!=0&&(Time.timeAsDouble<_jumpUntil||BlockedInput(player,direction)))keys=Jump(player,direction,.24f);
                return keys;
            }
            return Keys();
        }
        private static InputKey[] Death(Case c,PlayerController player,WindwardLife life,WindwardRoomChapterParticipant chapter)
        {
            var p=player.Context.Motor.Position;
            if(_phase=="death-approach")
            {
                if(life.IsDying){Phase("death-recover");return Keys();}
                var traps=UnityEngine.Object.FindObjectsByType<Game.Entity.EntityContactTrap>().Where(t=>t.isActiveAndEnabled&&t.Shape!=null).ToArray();
                var trap=!string.IsNullOrEmpty(c.trap)?traps.Single(t=>t.StableId==c.trap):traps.OrderBy(t=>Vector2.Distance(t.Shape.bounds.center,p)).First();
                // Top has no own trap. Walk down the original left approach toward the already observed neighboring floor-hazard region.
                if(c.room=="wwr-summit-2b668dc9eac49684")trap=traps.Single(t=>t.StableId=="summit/1902879274/danger-9159914072777334422");
                // Aim into the original gaps, not the centers beneath solid terrain or intervening vines.
                float x=c.room=="wwr-prologue-e918f1e550fd598f"?.75f:c.room=="wwr-forest-76b24395fccdde01"?254.5f:trap.Shape.bounds.center.x;int direction=x>p.x?1:-1;
                if(T>18)throw new TimeoutException("Original hazard was not reached by input: "+trap.StableId);
                // VeryClose's original floor hazard starts beyond the first support gap; take off from the retained checkpoint ledge.
                if(c.room=="wwr-summit-acaa5d947858add3"&&(Time.timeAsDouble<_jumpUntil||player.Context.JumpWindow.HasGroundSupport&&p.x>298.5f))return Jump(player,1,.28f);
                return Time.timeAsDouble<_jumpUntil||BlockedInput(player,direction)?Jump(player,direction):c.room is "wwr-prologue-e918f1e550fd598f" or "wwr-forest-76b24395fccdde01"?Aim(player,x):Keys(direction>0?InputKey.D:InputKey.A);
            }
            if(_phase=="death-recover")
            {
                if(life.CompletedRecoveries>0&&!life.IsDying&&!life.IsRebirthing&&player.Context.JumpWindow.HasGroundSupport)
                {
                    bool contact=DeathContacts.Count>0&&(string.IsNullOrEmpty(c.trap)||DeathContacts.Contains(c.trap));
                    if(!contact||life.Recovery.Checkpoint?.CheckpointId!=c.checkpoint||chapter.CurrentRoom!=c.room)throw new InvalidOperationException("Real contact or restored checkpoint ownership mismatch");
                    Phase("death-continue");Reload(WindwardFlowModule.Instance.Level).Forget();
                }
                if(T>16)throw new TimeoutException("Original checkpoint recovery did not finish");return Keys();
            }
            if(_phase=="death-continue")
            {
                if(_reloadError!=null)throw new InvalidOperationException(_reloadError);
                if(_reloadDone&&T>1&&player.Context.JumpWindow.HasGroundSupport){bool pass=life.Recovery.Checkpoint?.CheckpointId==c.checkpoint&&chapter.CurrentRoom==c.room&&Expected(chapter,life).SetEquals(chapter.LoadedRoomIds);Finish(pass,pass?null:"Continue owner/neighbor mismatch");}
                if(T>20)throw new TimeoutException("Save/continue did not finish");return Keys();
            }
            return Keys();
        }
    }
}
