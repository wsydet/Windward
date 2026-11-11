using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Ember.Camera;
using Ember.LevelAuthoring.Editor;
using Game.Entity;
using Game.Player;
using Game.Player.Editor;
using Game.WindwardPlayer;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using InputKey = UnityEngine.InputSystem.Key;

namespace Game.WindwardFlow.Editor
{
    /// <summary>Four-node follow-up only: formal legal starts, real input and original contacts.</summary>
    [InitializeOnLoad]
    public static partial class WindwardForestRouteAcceptance
    {
        private const string Key = "Windward.ForestRoutes.Tests";
        public const string Evidence = "docs/implementation/evidence/stage2-forest-routes-20261029";
        private static readonly string[] Allowed = { "M-UpperChain", "M-Lower86", "J-Hazard180", "M-Hazard526", "J-Hazard519", "M-Hazard187", "J-MainSingle", "J-MainAdjacent", "M-MainSingle" };
        private static readonly List<object> Frames = new(), LaunchEvents = new();
        private static readonly HashSet<string> Launched = new(), DeathContacts = new();
        private static readonly List<(WindwardMushroom source, Action<PlayerLaunchTarget2D> callback)> Subscriptions = new();
        private static Keyboard _keyboard;
        private static InputActionAsset _actions;
        private static InputDevice[] _previous;
        private static PlayerController _player;
        private static Action<float, float> _healthChanged;
        private static string _phase, _initialRun, _initialPlayer;
        private static double _at, _phaseAt, _sampleAt;
        private static int _maxPlayers, _mismatch, _recoveries, _deathImpulses;
        private static bool _observing;
        [Serializable] private sealed class Cases { public string[] values; }
        private static string Output => SessionState.GetString(Key + ".Output", "");
        private static string[] Selected => JsonUtility.FromJson<Cases>(SessionState.GetString(Key + ".Cases", "{}"))?.values;
        static WindwardForestRouteAcceptance() => EditorApplication.update += Tick;
        public static string Start(string[] cases)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EmberLevelTrialSession.Active || !string.IsNullOrEmpty(SessionState.GetString(Key, ""))) throw new InvalidOperationException("Another trial is active.");
            if (cases == null || cases.Length == 0 || cases.Any(c => !Allowed.Contains(c))) throw new ArgumentException("Select named cases explicitly.");
            string output = Evidence + "/editor-" + Guid.NewGuid().ToString("N") + "/";
            Directory.CreateDirectory(output);
            SessionState.SetString(Key + ".Output", output);
            SessionState.SetString(Key + ".Cases", JsonUtility.ToJson(new Cases { values = cases }));
            SessionState.SetString(Key, "0");
            Begin(cases[0]);
            return output;
        }
        private static void Begin(string name)
        {
            _observing = false; _phase = null; _initialRun = _initialPlayer = null;
            _maxPlayers = _mismatch = _recoveries = _deathImpulses = 0;
            Frames.Clear(); LaunchEvents.Clear(); Launched.Clear(); DeathContacts.Clear();
            SessionState.SetBool(Key + ".Stopping", false);
            SessionState.SetString(Key + ".Since", EditorApplication.timeSinceStartup.ToString("R", System.Globalization.CultureInfo.InvariantCulture));
            string prefix = name.StartsWith("J-") ? "JumpMushroom" : "MushroomForest";
            string label = name == "J-MainAdjacent" ? "JumpMushroom_Bottom_Adjacent_Ready" : name == "J-MainSingle" ? "JumpMushroom_Bottom_Single_Ready" : prefix + "_Single_Ready";
            var level = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardForestBranchBuilder.Root + "/" + label + "_Level.asset"));
            var descriptor = WindwardLevelAuthoringAdapter.Instance.Discover().Single(d => d.configuration == level);
            if (name == "M-UpperChain" || name == "M-Lower86" || name == "M-Hazard526") EmberLevelTrialSession.Start(descriptor, EmberLevelStartMode.Checkpoint, Vector2.zero, "forest/315962002/checkpoint-9025530827235013759");
            else EmberLevelTrialSession.Start(descriptor, EmberLevelStartMode.Position, name == "J-Hazard180" ? new Vector2(33.5f, 26.66f) : level.PlayerConfig.Spawn);
        }
        private static void Phase(string phase, double now) { _phase = phase; _phaseAt = now; }
        private static void Contacts()
        {
            if (_player == null) return;
            var shape = _player.GetComponent<BoxCollider2D>();
            foreach (var trap in UnityEngine.Object.FindObjectsByType<EntityContactTrap>())
                if (trap.Shape != null && trap.Shape.Distance(shape).isOverlapped) DeathContacts.Add(trap.StableId);
        }
        private static void Observe()
        {
            _player = PlayerModule.Instance.Controller;
            _actions = Game.Input.GameInputModule.Instance.Service.GetChannel("gameplay").GetAction("Direction").actionMap.asset;
            _previous = _actions.devices?.ToArray();
            _keyboard = InputSystem.AddDevice<Keyboard>("Forest routes input"); _actions.devices = new InputDevice[] { _keyboard };
            foreach (var mushroom in UnityEngine.Object.FindObjectsByType<WindwardMushroom>())
            {
                var source = mushroom;
                Action<PlayerLaunchTarget2D> callback = target => { Launched.Add(source.name); LaunchEvents.Add(new { source = source.name, elapsed = EditorApplication.timeSinceStartup - _at, x = target.transform.position.x, y = target.transform.position.y }); };
                source.Launched += callback; Subscriptions.Add((source, callback));
            }
            _healthChanged = (before, after) => { if (after <= 0) Contacts(); };
            _player.Context.Health.Changed += _healthChanged;
        }
        private static object Snapshot()
        {
            if (_player == null || !PlayerModule.IsValid || WindwardFlowModule.Instance.Active == null) return null;
            var flow = WindwardFlowModule.Instance; var life = flow.Active; var p = _player.Context.Motor.Position;
            var chapter = UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();
            var presentation = UnityEngine.Object.FindAnyObjectByType<WindwardRoomPresentation>();
            var flag = _player.GetComponent<WindwardFlagActor>().Session;
            return new { elapsed = EditorApplication.timeSinceStartup - _at, phase = _phase, x = p.x, y = p.y, vx = _player.Context.Motor.Velocity.x, vy = _player.Context.Motor.Velocity.y, ground = _player.Context.JumpWindow.HasGroundSupport, state = _player.CurrentStateId,
                run = flow.RunId, player = _player.GetEntityId().ToString(), health = _player.Context.Health.Current, life.IsDying, life.IsRebirthing, life.CompletedRecoveries, life.DeathImpulses, checkpoint = life.Recovery.Checkpoint?.CheckpointId,
                room = chapter?.CurrentRoom, loaded = chapter?.LoadedRoomIds, crossings = chapter?.Crossings, error = chapter?.LastError, camera = presentation?.Current?.SourceId, cameraY = EmberCameraManager.Instance.MainCamera.transform.position.y,
                followsPlayer = presentation?.Current?.Camera.Follow == _player.transform, musicStarts = presentation?.MusicStarts, flag.GeneratedCount, flag.RemainingUses, flag.CanWave };
        }
        private static void Tick()
        {
            string cursor = SessionState.GetString(Key, ""); if (string.IsNullOrEmpty(cursor)) return;
            int index = int.Parse(cursor); string name = Selected[index]; double now = EditorApplication.timeSinceStartup;
            try
            {
                if (SessionState.GetBool(Key + ".Stopping", false))
                {
                    if (EditorApplication.isPlayingOrWillChangePlaymode || EmberLevelTrialSession.Active || WindwardLevelAuthoringAdapter.Instance.IsCleaning) return;
                    File.WriteAllText(Output + name + "-cleanup.json", Newtonsoft.Json.JsonConvert.SerializeObject(new { play = false, trial = false, cleaning = false, EmberLevelTrialSession.LastError, scenes = Enumerable.Range(0, UnityEngine.SceneManagement.SceneManager.sceneCount).Select(i => { var s = UnityEngine.SceneManagement.SceneManager.GetSceneAt(i); return new { s.path, s.isDirty }; }).ToArray() }, Newtonsoft.Json.Formatting.Indented));
                    if (++index == Selected.Length) { File.WriteAllText(Output + "complete.json", JsonUtility.ToJson(new Cases { values = Selected })); SessionState.EraseString(Key); return; }
                    SessionState.SetString(Key, index.ToString());
                    try { Begin(Selected[index]); } catch (Exception error) { Finish(Selected[index], false, error.ToString()); }
                    return;
                }
                if (!WindwardLevelAuthoringAdapter.Instance.TrialReady)
                {
                    double since = double.Parse(SessionState.GetString(Key + ".Since", "0"), System.Globalization.CultureInfo.InvariantCulture);
                    if (now - since > 55) throw new TimeoutException(EmberLevelTrialSession.Status); return;
                }
                var flow = WindwardFlowModule.Instance; var life = flow.Active; var player = PlayerModule.Instance.Controller;
                var p = player.Context.Motor.Position; bool ground = player.Context.JumpWindow.HasGroundSupport;
                if (!_observing)
                {
                    _observing = true; _at = now; _sampleAt = 0; Observe(); _initialRun = flow.RunId; _initialPlayer = player.GetEntityId().ToString();
                    Phase(name == "J-MainSingle" || name == "J-MainAdjacent" ? "j-approach" : name == "M-MainSingle" ? "m-approach" : name == "M-UpperChain" || name == "M-Hazard526" ? "upper-approach" : name == "M-Lower86" ? "lower-approach" : name == "J-Hazard180" ? "jump-cap" : name == "J-Hazard519" ? "floor-left" : "floor-right", now);
                }
                var chapter = UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();
                var presentation = UnityEngine.Object.FindAnyObjectByType<WindwardRoomPresentation>();
                _maxPlayers = Math.Max(_maxPlayers, UnityEngine.Object.FindObjectsByType<PlayerController>().Length);
                if (chapter.LastError != null) throw new InvalidOperationException(chapter.LastError);
                if (!life.IsDying && !life.IsRebirthing && !presentation.Current.SourceId.StartsWith(chapter.CurrentRoom == "wwr-forest-ddcf6fc698203d14" ? "forest/75565365/" : "forest/7665112017050687200/", StringComparison.Ordinal)) _mismatch++;
                _recoveries = Math.Max(_recoveries, life.CompletedRecoveries); _deathImpulses = Math.Max(_deathImpulses, life.DeathImpulses);
                if (now >= _sampleAt) { _sampleAt = now + .025; Frames.Add(Snapshot()); }
                double t = now - _phaseAt; var keys = Array.Empty<InputKey>();
                if (name.Contains("-Main")) { var result = MainRoute(name, now, p, ground, flow, life, player); if (result.finished) return; keys = result.keys; }
                else if (_phase == "upper-approach") { keys = new[] { InputKey.A }; if (p.x <= 91.2f && ground) Phase("upper-jump", now); }
                else if (_phase == "upper-jump") { keys = t < .28 ? new[] { InputKey.A, InputKey.Space } : p.x > 82.7f ? new[] { InputKey.A } : Array.Empty<InputKey>(); if (Launched.Any(x => x.Contains("/334431509/"))) Phase("upper-to76", now); }
                else if (_phase == "upper-to76") { if (p.x > 76.7f) keys = new[] { InputKey.A }; if (Launched.Any(x => x.Contains("/56593674/"))) Phase(name == "M-Hazard526" ? "wall-left" : "upper-rise", now); }
                else if (_phase == "upper-rise") { if (p.y > 28.5f) { Finish(name, Launched.Count >= 2 && _recoveries == 0 && _deathImpulses == 0, null); return; } }
                else if (_phase == "lower-approach") { if (p.x > 86.7f) keys = new[] { InputKey.A }; if (Launched.Any(x => x.Contains("/812767135/"))) Phase("lower-rise", now); }
                else if (_phase == "lower-rise") { if (p.y > 22) { Finish(name, _recoveries == 0 && _deathImpulses == 0, null); return; } }
                else if (_phase == "jump-cap") { keys = t < .22 ? new[] { InputKey.D, InputKey.Space } : p.x < 35.4f ? new[] { InputKey.D } : Array.Empty<InputKey>(); if (Launched.Count > 0) Phase("hit-pillar", now); }
                else if (_phase == "hit-pillar") keys = new[] { InputKey.D };
                else if (_phase == "wall-left") keys = new[] { InputKey.A };
                else if (_phase == "floor-right") { if (t > .3 && p.x < 74) keys = new[] { InputKey.D }; }
                else if (_phase == "floor-left") { if (t > .3 && p.x > 46.6f) keys = t % .8 < .2 ? new[] { InputKey.A, InputKey.Space } : new[] { InputKey.A }; }
                else if (_phase == "recover")
                {
                    if (life.CompletedRecoveries > 0 && !life.IsDying && !life.IsRebirthing && ground) Phase("stable", now);
                }
                else if (_phase == "stable")
                {
                    if (t < .08) keys = new[] { InputKey.D };
                    string expected = name switch { "J-Hazard180" => "/1803962457/", "J-Hazard519" => "/519045362/", "M-Hazard526" => "/526585501/", _ => "/1879551495/" };
                    if (t > .8 && ground) { Finish(name, DeathContacts.Any(x => x.Contains(expected)) && _recoveries > 0 && flow.RunId == _initialRun && player.GetEntityId().ToString() == _initialPlayer, null); return; }
                }
                if (life.IsDying && _phase != "recover")
                {
                    Contacts();
                    if (!name.Contains("Hazard")) throw new InvalidOperationException("Original hazard hit during mushroom route.");
                    keys = Array.Empty<InputKey>(); Phase("recover", now);
                }
                if (now - _at > (name.Contains("-Main") ? 60 : 35)) throw new TimeoutException(name + " / " + _phase);
                InputSystem.QueueStateEvent(_keyboard, new KeyboardState(keys));
            }
            catch (Exception error) { Finish(name, false, error.ToString()); }
        }
        private static void Finish(string name, bool passed, string failure)
        {
            passed &= _mismatch == 0 && _maxPlayers == 1;
            File.WriteAllText(Output + name + ".json", Newtonsoft.Json.JsonConvert.SerializeObject(new { name, passed, failure = failure ?? (passed ? null : "Completion assertions failed"), phase = _phase, initialRun = _initialRun, initialPlayer = _initialPlayer,
                storage = PlayerDevelopmentEnvironment.StorageRoot, maxPlayers = _maxPlayers, cameraMismatch = _mismatch, recoveries = _recoveries, deathImpulses = _deathImpulses, launched = Launched.ToArray(), deathContacts = DeathContacts.ToArray(), launchEvents = LaunchEvents.ToArray(), terminal = Snapshot(), frames = Frames.ToArray() }, Newtonsoft.Json.Formatting.Indented));
            if (_player != null && _healthChanged != null) _player.Context.Health.Changed -= _healthChanged;
            foreach (var sub in Subscriptions) if (sub.source != null) sub.source.Launched -= sub.callback;
            Subscriptions.Clear(); _healthChanged = null; _player = null;
            if (_actions != null) _actions.devices = _previous == null ? null : new UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>(_previous);
            if (_keyboard != null && _keyboard.added) InputSystem.RemoveDevice(_keyboard);
            _keyboard = null; _actions = null; _previous = null;
            SessionState.SetBool(Key + ".Stopping", true); EmberLevelTrialSession.Stop();
        }
    }
}
