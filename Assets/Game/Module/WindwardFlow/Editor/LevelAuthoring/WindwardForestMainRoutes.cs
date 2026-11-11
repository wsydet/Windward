using System;
using System.Linq;
using Game.Player;
using Game.WindwardPlayer;
using UnityEngine;
using InputKey = UnityEngine.InputSystem.Key;

namespace Game.WindwardFlow.Editor
{
    public static partial class WindwardForestRouteAcceptance
    {
        private static int _waveMark;
        private static (InputKey[] keys, bool finished) MainRoute(string name, double now, Vector2 p, bool ground, WindwardFlowModule flow, WindwardLife life, PlayerController player)
        {
            var flag = player.GetComponent<WindwardFlagActor>().Session;
            double t = now - _phaseAt; var keys = Array.Empty<InputKey>();
            bool Has(string id) => Launched.Any(x => x.Contains("/" + id + "/"));
            if (_phase == "j-approach")
            {
                if (p.x < 32.5f) keys = t % .55 < .22 ? new[] { InputKey.D, InputKey.Space } : new[] { InputKey.D };
                if (p.x >= 32.5f && ground && p.y > 26.5f) Phase("j-settle", now);
            }
            else if (_phase == "j-settle") { if (t > .35) Phase("j-cap", now); }
            else if (_phase == "j-cap")
            {
                keys = t < .22 ? new[] { InputKey.D, InputKey.Space } : p.x < 35.4f ? new[] { InputKey.D } : Array.Empty<InputKey>();
                if (Has("1215955169")) Phase("j-launch", now);
            }
            else if (_phase == "j-launch")
            {
                keys = new[] { InputKey.D };
                if (p.x >= 38 && flag.CanWave) { _waveMark = flag.GeneratedCount; Phase("j-turn", now); }
            }
            else if (_phase == "j-turn")
            {
                keys = t < .08 ? new[] { InputKey.A } : new[] { InputKey.A, InputKey.J, InputKey.Space };
                if (flag.GeneratedCount > _waveMark) Phase("j-flight", now);
            }
            else if (_phase == "j-flight")
            {
                if (p.x < 50) keys = new[] { InputKey.D };
                if (p.x > 47 && ground) Phase("j-exit", now);
            }
            else if (_phase == "j-exit")
            {
                keys = new[] { InputKey.D };
                if (p.x >= 58 && ground)
                {
                    if (name == "J-MainSingle") { Phase("j-finish", now); keys = Array.Empty<InputKey>(); }
                    else Phase("j-to-m", now);
                }
            }
            else if (_phase == "j-finish")
            {
                if (t > .6 && ground) { Finish(name, MainValid(flow, life, player) && Has("1215955169") && flag.GeneratedCount > 0 && p.x >= 58 && p.x < 60, null); return (keys, true); }
            }
            else if (_phase == "j-to-m")
            {
                if (p.x < 69.3f) keys = new[] { InputKey.D };
                var chapter = UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();
                if (p.x >= 69.3f && ground && chapter.CheckpointRoom == "wwr-forest-9ce2e49aa8757c03") Phase("j-m-finish", now);
            }
            else if (_phase == "j-m-finish")
            {
                if (t > .8 && ground)
                {
                    var chapter = UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();
                    Finish(name, MainValid(flow, life, player) && Has("1215955169") && flag.GeneratedCount > 0 && chapter.CurrentRoom == "wwr-forest-9ce2e49aa8757c03" && chapter.Crossings >= 1 && chapter.LoadedRoomIds.Length == 2 && chapter.UnloadCount >= 2, null);
                    return (keys, true);
                }
            }
            else if (_phase == "m-approach")
            {
                if (p.x < 69) keys = new[] { InputKey.D };
                if (p.x >= 69 && ground) Phase("m-jump", now);
            }
            else if (_phase == "m-jump")
            {
                keys = new[] { InputKey.D, InputKey.Space };
                if (p.x >= 74 && !ground) { _waveMark = flag.GeneratedCount; Phase("m-entry-turn", now); }
            }
            else if (_phase == "m-entry-turn")
            {
                keys = t < .08 ? new[] { InputKey.A } : new[] { InputKey.A, InputKey.J, InputKey.Space };
                if (flag.GeneratedCount > _waveMark) Phase("m-entry-fly", now);
            }
            else if (_phase == "m-entry-fly")
            {
                if (p.x < 78) keys = new[] { InputKey.D, InputKey.Space };
                if (Has("1951360969")) Phase("m-bottom-to86", now);
            }
            else if (_phase == "m-bottom-to86")
            {
                keys = new[] { InputKey.D };
                if (t > .23 && flag.CanWave) { _waveMark = flag.GeneratedCount; Phase("m-bottom-turn", now); }
            }
            else if (_phase == "m-bottom-turn")
            {
                keys = t < .08 ? new[] { InputKey.A } : new[] { InputKey.A, InputKey.J, InputKey.Space };
                if (flag.GeneratedCount > _waveMark) Phase("m-bottom-fly", now);
            }
            else if (_phase == "m-bottom-fly")
            {
                if (p.x < 85.2f) keys = new[] { InputKey.D };
                if (Has("812767135")) Phase("m86-left", now);
            }
            else if (_phase == "m86-left")
            {
                keys = new[] { InputKey.A };
                if (t > .36 && flag.CanWave) { _waveMark = flag.GeneratedCount; Phase("m86-turn", now); }
            }
            else if (_phase == "m86-turn")
            {
                keys = t < .08 ? new[] { InputKey.D } : new[] { InputKey.D, InputKey.J, InputKey.Space };
                if (flag.GeneratedCount > _waveMark) Phase("m-to76", now);
            }
            else if (_phase == "m-to76")
            {
                if (p.x > 76.7f) keys = new[] { InputKey.A };
                if (Has("56593674")) Phase("m-to82", now);
                else if (player.Context.ContactWall != 0 && p.y > 22 && t > .25) Phase("m76-walljump", now);
            }
            else if (_phase == "m76-walljump")
            {
                keys = t < .16 ? new[] { InputKey.A, InputKey.Space } : new[] { InputKey.A };
                if (Has("56593674")) Phase("m-to82", now);
                else if (t > .8) Phase("m-to76", now);
            }
            else if (_phase == "m-to82")
            {
                if (p.x < 82) keys = new[] { InputKey.D };
                if (Has("334431509")) Phase("m82-right", now);
                else if (player.Context.ContactWall != 0 && p.x > 79 && p.y > 27 && t > .25) Phase("m82-walljump", now);
            }
            else if (_phase == "m82-walljump")
            {
                keys = t < .16 ? new[] { InputKey.D, InputKey.Space } : new[] { InputKey.D };
                if (Has("334431509")) Phase("m82-right", now);
                else if (t > .8) Phase("m-to82", now);
            }
            else if (_phase == "m82-right")
            {
                keys = new[] { InputKey.D };
                if (t > .23 && flag.CanWave) { _waveMark = flag.GeneratedCount; Phase("m82-turn", now); }
            }
            else if (_phase == "m82-turn")
            {
                keys = t < .08 ? new[] { InputKey.A } : new[] { InputKey.A, InputKey.J, InputKey.Space };
                if (flag.GeneratedCount > _waveMark) Phase("m-right", now);
            }
            else if (_phase == "m-right")
            {
                if (p.x < 94.7f) keys = new[] { InputKey.D };
                if (p.x >= 94.7f && ground && life.Recovery.Checkpoint?.CheckpointId == "forest/315962002/checkpoint-9025530827235013759") Phase("m-finish", now);
            }
            else if (_phase == "m-finish")
            {
                if (t > .8 && ground) { Finish(name, MainValid(flow, life, player) && new[] { "1951360969", "812767135", "56593674", "334431509" }.All(Has) && p.x >= 94 && p.x < 99, null); return (keys, true); }
            }
            return (keys, false);
        }
        private static bool MainValid(WindwardFlowModule flow, WindwardLife life, PlayerController player)
        {
            var presentation = UnityEngine.Object.FindAnyObjectByType<WindwardRoomPresentation>();
            return _deathImpulses == 0 && _recoveries == 0 && !life.IsDying && !life.IsRebirthing && flow.RunId == _initialRun && player.GetEntityId().ToString() == _initialPlayer && presentation.MusicStarts == 1;
        }
    }
}
