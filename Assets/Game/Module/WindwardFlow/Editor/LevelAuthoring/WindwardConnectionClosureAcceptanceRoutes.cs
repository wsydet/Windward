using System;
using System.Collections.Generic;
using Game.Player;
using Game.WindwardPlayer;
using UnityEngine;
using InputKey = UnityEngine.InputSystem.Key;

namespace Game.WindwardFlow.Editor
{
    public static partial class WindwardConnectionClosureAcceptance
    {
        private static IEnumerable<Case> ClosureCases()
        {
            var edge = Graph("Summit").connections[0];
            yield return new Case { id = "Walk-Summit-00", kind = "Connection", chapter = "Summit", room = edge.fromRoom, target = edge.toRoom, port = edge.fromPort, targetPort = edge.toPort, adjacent = true };
            foreach (string id in new[] { WindwardConnectionClosureBuilder.P, WindwardConnectionClosureBuilder.W })
            {
                var room = Graph("Forest").Room(id); string port = id == WindwardConnectionClosureBuilder.P ? "Top/1" : "Bottom/1";
                foreach (string state in new[] { "Locked", "Ready", "Spent" }) yield return new Case { id = "PortState-" + room.name + "-" + state, kind = "State", chapter = "Forest", room = id, port = port, state = state };
                yield return new Case { id = "Death-Forest-" + room.name, kind = "Death", chapter = "Forest", room = id, checkpoint = room.CheckpointIds[0], adjacent = true };
            }
        }
        private static InputKey[] WalkSeam(Case c, PlayerController player, WindwardLife life, WindwardRoomChapterParticipant chapter)
        {
            var p = player.Context.Motor.Position;
            if (Mathf.Abs(p.y - 2.66f) > .16f || player.CurrentStateId.Contains("jump")) throw new InvalidOperationException("Pure walking case left the small authored bevel or entered a jump state.");
            string expected = _phase is "back" or "returned" ? c.room : c.target;
            if (_phase is "out" or "back")
            {
                if (chapter.CurrentRoom == expected) { Phase(_phase == "back" ? "returned" : "arrived"); return Keys(); }
                if (T > 8) throw new TimeoutException("Walking-only seam blocked.");
                return Keys(_phase == "back" ? InputKey.A : InputKey.D);
            }
            float goal = _phase == "returned" ? 18 : 22;
            if (Settle(player, goal, out var keys) && T > .3 && Expected(chapter, life).SetEquals(chapter.LoadedRoomIds))
            {
                if (_phase == "arrived") Phase("back");
                else Finish(chapter.Crossings == 2, chapter.Crossings == 2 ? null : "Exactly two walking crossings required");
                return Keys();
            }
            if (T > 6) throw new TimeoutException("Walking-only arrival did not settle.");
            return keys;
        }
        private static bool ClosureVertical(Case c, PlayerController player, WindwardRoomChapterParticipant chapter, out InputKey[] keys)
        {
            keys = Keys(); if (_phase is "arrived" or "returned") return false;
            var p = player.Context.Motor.Position; bool ground = player.Context.JumpWindow.HasGroundSupport;
            var flag = player.GetComponent<WindwardFlagActor>().Session;
            bool back = _phase == "back" || _phase.StartsWith("closure-return");
            if (back && chapter.CurrentRoom == c.room && ground) { Phase("returned"); return true; }
            if (!back && chapter.CurrentRoom == c.target && ground && p.y > 172.9f) { Phase("arrived"); return true; }
            if (T > 9) throw new TimeoutException("New vertical opening input phase did not complete: " + _phase);
            if (_phase == "out") { keys = Keys(InputKey.D, InputKey.Space); if (p.y > 169 && flag.CanWave) { Phase("closure-wave"); keys = Keys(InputKey.A, InputKey.J, InputKey.Space); } }
            else if (_phase == "closure-wave") { keys = Keys(InputKey.A, InputKey.J, InputKey.Space); if (flag.GeneratedCount > 0) Phase("closure-rise"); }
            else if (_phase == "closure-rise") { keys = Aim(player, p.y < 174 ? 267 : 264); }
            else if (_phase == "back") { keys = Aim(player, 267); if (p.y < 170.5f) Phase("closure-return-lip"); }
            else if (_phase == "closure-return-lip") keys = Aim(player, 265);
            return true;
        }
    }
}
