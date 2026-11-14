using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.LevelAuthoring.Editor;
using Game.Player;
using Game.Player.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Game.WindwardFlow.Editor
{
    /// <summary>Explicit short input check; review profile and formal isolated trial lifecycle are preserved.</summary>
    [InitializeOnLoad]
    public static class WindwardSafetyWallAcceptance
    {
        private const string Key = "Windward.SafetyWallAcceptance";
        private const string Evidence = "docs/implementation/transparent-safety-wall-20261111";
        private static Keyboard _keyboard;
        private static InputActionAsset _actions;
        private static InputDevice[] _devices;
        private static readonly List<object> Frames = new();
        private static double _began, _since;
        private static bool _bound;
        static WindwardSafetyWallAcceptance() => EditorApplication.update += () => { if (!EditorApplication.isPlaying) Tick(); };
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install() { if (SessionState.GetBool(Key, false)) PlayerLoopHelper.AddAction(PlayerLoopTiming.Update, new Driver()); }
        private sealed class Driver : IPlayerLoopItem
        { public bool MoveNext() { if (!EditorApplication.isPlaying) return false; Tick(); return SessionState.GetBool(Key, false); } }
        public static void Start(string theme, string name, Vector2 position, bool testExit = false)
        {
            WindwardSafetyWallAuthoring.RequireExecution();
            if (WindwardLevelAuthoringAdapter.Instance.IsCleaning) throw new InvalidOperationException("Previous trial is cleaning.");
            var level = AssetDatabase.LoadAssetAtPath<WindwardLevel>("Assets/Game/Development/Windward/Reviews/Visual/ReviewTrials/" + theme + "/" + name + "/Level.asset");
            if (level == null) throw new ArgumentException("Missing current review entry.");
            var descriptor = WindwardLevelAuthoringAdapter.Instance.Discover().Single(d => d.configuration == level);
            SessionState.SetBool(Key, true); SessionState.SetString(Key + ".Name", name + (testExit ? "-exit" : ""));
            SessionState.SetString(Key + ".StartRoom", level.RoomTrial.startRoom); SessionState.SetBool(Key + ".Exit", testExit);
            SessionState.SetFloat(Key + ".Since", (float)EditorApplication.timeSinceStartup);
            try { EmberLevelTrialSession.Start(descriptor, EmberLevelStartMode.Position, position); }
            catch { SessionState.EraseBool(Key); throw; }
        }
        public static void Stop() { Finish("Stopped explicitly"); }
        private static void Finish(string error)
        {
            string name = SessionState.GetString(Key + ".Name", "unknown");
            if (_actions != null) _actions.devices = _devices == null ? null : new UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>(_devices);
            if (_keyboard != null && _keyboard.added) InputSystem.RemoveDevice(_keyboard);
            if (_bound)
            {
                Application.runInBackground = SessionState.GetBool(Key + ".Background", false);
                InputSystem.settings.backgroundBehavior = (InputSettings.BackgroundBehavior)SessionState.GetInt(Key + ".InputBackground", 0);
                InputSystem.settings.editorInputBehaviorInPlayMode = (InputSettings.EditorInputBehaviorInPlayMode)SessionState.GetInt(Key + ".EditorInput", 0);
            }
            File.WriteAllText(Evidence + "/input-" + name + ".json", Newtonsoft.Json.JsonConvert.SerializeObject(new {
                error, frames = Frames.ToArray(), storage = PlayerDevelopmentEnvironment.StorageRoot,
                scope = "Short direction/jump/dash-key attempts using the existing review profile. Ability availability is recorded; disabled actions are not claimed as executed.",
                editorMvid = typeof(WindwardSafetyWallAcceptance).Assembly.ManifestModule.ModuleVersionId
            }, Newtonsoft.Json.Formatting.Indented));
            SessionState.EraseBool(Key); _bound = false; _keyboard = null; _actions = null; Frames.Clear();
            EmberLevelTrialSession.Stop();
        }
        private static void Tick()
        {
            if (!SessionState.GetBool(Key, false)) return;
            try
            {
                if (!_bound)
                {
                    if (!WindwardLevelAuthoringAdapter.Instance.TrialReady)
                    {
                        if (EditorApplication.timeSinceStartup - SessionState.GetFloat(Key + ".Since", 0) > 150) Finish("Startup timeout: " + EmberLevelTrialSession.Status);
                        return;
                    }
                    _actions = Game.Input.GameInputModule.Instance.Service.GetChannel("gameplay").GetAction("Direction").actionMap.asset;
                    _devices = _actions.devices?.ToArray(); _keyboard = InputSystem.AddDevice<Keyboard>("Safety wall short check");
                    _actions.devices = new InputDevice[] { _keyboard };
                    SessionState.SetBool(Key + ".Background", Application.runInBackground); Application.runInBackground = true;
                    SessionState.SetInt(Key + ".InputBackground", (int)InputSystem.settings.backgroundBehavior);
                    SessionState.SetInt(Key + ".EditorInput", (int)InputSystem.settings.editorInputBehaviorInPlayMode);
                    InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                    InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                    _began = Time.timeAsDouble; _since = EditorApplication.timeSinceStartup; _bound = true;
                }
                var player = PlayerModule.Instance.Controller; var context = player.Context;
                var chapter = UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();
                bool testExit = SessionState.GetBool(Key + ".Exit", false);
                double t = Time.timeAsDouble - _began;
                var keys = t < .65 ? new[] { UnityEngine.InputSystem.Key.A } : t < .85 ? new[] { UnityEngine.InputSystem.Key.A, UnityEngine.InputSystem.Key.Space } :
                    t < 1.55 ? new[] { UnityEngine.InputSystem.Key.A } : t < 1.75 ? new[] { UnityEngine.InputSystem.Key.A, UnityEngine.InputSystem.Key.Space, UnityEngine.InputSystem.Key.LeftShift } : new[] { UnityEngine.InputSystem.Key.A };
                if (testExit) keys = new[] { UnityEngine.InputSystem.Key.D };
                InputSystem.QueueStateEvent(_keyboard, new KeyboardState(keys));
                Frames.Add(new { t, x = context.Motor.Position.x, y = context.Motor.Position.y, vy = context.Motor.Velocity.y,
                    state = player.CurrentStateId, room = chapter?.CurrentRoom, leftWall = context.Sensors.LeftWall != null, rightWall = context.Sensors.RightWall != null,
                    ledge = context.Ledge.IsActive, wallJump = context.CanStartWallJump,
                    dashAvailability = context.Abilities.Query("ability/dash").ToString(), keys = keys.Select(k => k.ToString()).ToArray() });
                if (context.Motor.Position.x < -20.55f) { Finish("Player crossed safety wall"); return; }
                if (context.Ledge.IsActive || player.CurrentStateId.Contains("wall-slide") || player.CurrentStateId.Contains("wall-jump"))
                { Finish("Unexpected wall action"); return; }
                if (t >= 2.5 || EditorApplication.timeSinceStartup - _since > 25)
                    Finish(testExit && chapter?.CurrentRoom == SessionState.GetString(Key + ".StartRoom", "") ? "Exit did not cross into neighbor" : null);
            }
            catch (Exception error) { Finish(error.ToString()); }
        }
    }
}
