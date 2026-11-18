using System;
using System.IO;
using System.Linq;
using Ember.LevelAuthoring.Editor;
using Game.Player;
using Game.Player.Editor;
using Game.WindwardPlayer;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Cysharp.Threading.Tasks;

namespace Game.WindwardFlow.Editor
{
    /// <summary>Explicit MCP play probe: real input only, isolated trial storage, bounded steps.</summary>
    [InitializeOnLoad]
    public static class WindwardPassabilityProbe
    {
        private const string Key = "Windward.Passability.20261107";
        private static Keyboard _keyboard;
        private static InputActionAsset _actions;
        private static InputDevice[] _devices;
        private static UnityEngine.InputSystem.Key[] _keys = Array.Empty<UnityEngine.InputSystem.Key>();
        private static double _until, _wallUntil, _sampleAt;
        private static bool _stepping, _bound;
        private static string _output;
        static WindwardPassabilityProbe() { EditorApplication.update += () => { if (!EditorApplication.isPlaying) Tick(); }; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InstallFrameDriver()
        {
            if (!string.IsNullOrEmpty(SessionState.GetString(Key, "")))
                PlayerLoopHelper.AddAction(PlayerLoopTiming.Update, new FrameDriver());
        }
        private sealed class FrameDriver : IPlayerLoopItem
        {
            public bool MoveNext()
            {
                if (!EditorApplication.isPlaying) return false;
                Tick();
                return !string.IsNullOrEmpty(SessionState.GetString(Key, ""));
            }
        }

        public static string Start(string levelPath, string output, Vector2? diagnosticPoint = null)
        {
            var guard = Ember.Core.Editor.EmberProjectSetup.GetTemplateSkillExecutionBlockReason("windward-create-room");
            if (!string.IsNullOrEmpty(guard)) throw new InvalidOperationException(guard);
            if (EditorApplication.isPlayingOrWillChangePlaymode || EmberLevelTrialSession.Active || WindwardLevelAuthoringAdapter.Instance.IsCleaning)
                throw new InvalidOperationException("Existing play/trial must finish first.");
            if (!Path.GetFullPath(output).StartsWith(Path.GetFullPath("docs/implementation/evidence/passability-20261107") + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Use this run's evidence directory.");
            var level = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(levelPath));
            bool interfaceReview = diagnosticPoint.HasValue && level != null && level.RoomTrial != null &&
                level.RoomTrial.authoringReview && level.RoomTrial.allowIncompleteInterfaceReview;
            if (level == null || level.RoomTrial == null || level.RoomTrial.authoringReview && !interfaceReview ||
                diagnosticPoint.HasValue && !interfaceReview || level.RoomTrial.abilityMode == WindwardAbilityTrialMode.AfterUnlockDiagnostic)
                throw new ArgumentException("Require explicit non-review trial without seeded events.");
            var descriptor = WindwardLevelAuthoringAdapter.Instance.Discover().Single(d => d.configuration == level);
            Directory.CreateDirectory(output);
            SessionState.SetString(Key, output);
            SessionState.SetString(Key + ".Since", EditorApplication.timeSinceStartup.ToString("R", System.Globalization.CultureInfo.InvariantCulture));
            File.WriteAllText(output + "/request.json", Newtonsoft.Json.JsonConvert.SerializeObject(new { levelPath, mode = level.RoomTrial.abilityMode.ToString(), level.RoomTrial.startRoom, level.RoomTrial.startPort, spawn = new[] { (diagnosticPoint ?? level.RoomTrial.StartSpawn).x, (diagnosticPoint ?? level.RoomTrial.StartSpawn).y }, interfaceReview, qualification = interfaceReview ? "interface diagnosis only; actual start still requires safe support" : "declared trial", level.RoomTrial.worldConditions }, Newtonsoft.Json.Formatting.Indented));
            try { EmberLevelTrialSession.Start(descriptor, interfaceReview ? EmberLevelStartMode.Position : EmberLevelStartMode.Entrance, diagnosticPoint ?? Vector2.zero); }
            catch { SessionState.EraseString(Key); throw; }
            return output;
        }

        public static object Sample()
        {
            var player = PlayerModule.IsValid ? PlayerModule.Instance.Controller : null;
            var flow = WindwardFlowModule.IsValid ? WindwardFlowModule.Instance : null;
            var chapter = UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();
            var flag = player != null ? player.GetComponent<WindwardFlagActor>()?.Session : null;
            var abilities = flow?.ReadRoomAbilityProgress();
            return new { time = Time.timeAsDouble, ready = WindwardLevelAuthoringAdapter.Instance.TrialReady, status = EmberLevelTrialSession.Status,
                position = player?.Context == null ? null : new[] { player.Context.Motor.Position.x, player.Context.Motor.Position.y },
                velocity = player?.Context == null ? null : new[] { player.Context.Motor.Velocity.x, player.Context.Motor.Velocity.y },
                ground = player?.Context?.JumpWindow.HasGroundSupport, players = UnityEngine.Object.FindObjectsByType<PlayerController>().Length,
                room = chapter?.CurrentRoom, loaded = chapter?.LoadedRoomIds, crossings = chapter?.Crossings, error = chapter?.LastError, denial = chapter?.LastAbilityDenial,
                allowed = chapter?.ExpectedAllowedAbilities, events = abilities?.Events, owned = abilities?.Owned,
                dying = flow?.Active?.IsDying, rebirthing = flow?.Active?.IsRebirthing, recoveries = flow?.Active?.CompletedRecoveries,
                checkpoint = flow?.Active?.Recovery?.Checkpoint?.CheckpointId, health = player?.Context?.Health?.Current,
                wave = flag?.WaveUnlocked, uses = flag?.RemainingUses, generated = flag?.GeneratedCount, storage = PlayerDevelopmentEnvironment.StorageRoot };
        }

        public static object Step(float seconds, string[] keys)
        {
            if (!_bound || !EditorApplication.isPlaying || !EditorApplication.isPaused || _stepping || seconds <= 0 || seconds > 5)
                throw new InvalidOperationException("Require ready paused trial and step in (0,5] seconds.");
            _keys = (keys ?? Array.Empty<string>()).Select(k => (UnityEngine.InputSystem.Key)Enum.Parse(typeof(UnityEngine.InputSystem.Key), k)).ToArray();
            File.AppendAllText(_output + "/commands.jsonl", Newtonsoft.Json.JsonConvert.SerializeObject(new { time = Time.timeAsDouble, seconds, keys }) + "\n");
            _until = Time.timeAsDouble + seconds; _wallUntil = EditorApplication.timeSinceStartup + 20; _stepping = true;
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(_keys)); EditorApplication.isPaused = false;
            return Sample();
        }

        private static void Bind()
        {
            _output = SessionState.GetString(Key, "");
            _actions = Game.Input.GameInputModule.Instance.Service.GetChannel("gameplay").GetAction("Direction").actionMap.asset;
            _devices = _actions.devices?.ToArray(); _keyboard = InputSystem.AddDevice<Keyboard>("Windward passability probe");
            _actions.devices = new InputDevice[] { _keyboard };
            SessionState.SetBool(Key + ".Background", Application.runInBackground);
            SessionState.SetInt(Key + ".Fps", Application.targetFrameRate);
            SessionState.SetInt(Key + ".VSync", QualitySettings.vSyncCount);
            SessionState.SetInt(Key + ".InputBackground", (int)InputSystem.settings.backgroundBehavior);
            SessionState.SetInt(Key + ".EditorInput", (int)InputSystem.settings.editorInputBehaviorInPlayMode);
            Application.runInBackground = true; QualitySettings.vSyncCount = 0; Application.targetFrameRate = 60;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            _bound = true; EditorApplication.isPaused = true;
            Record("ready");
        }

        private static void Record(string kind)
        {
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(new { kind, state = Sample() });
            File.AppendAllText(_output + "/frames.jsonl", json + "\n");
            File.WriteAllText(_output + "/latest.json", json);
        }

        private static void Release()
        {
            if (_actions != null) _actions.devices = _devices == null ? null : new UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>(_devices);
            if (_keyboard != null && _keyboard.added) InputSystem.RemoveDevice(_keyboard);
            if (_bound)
            {
                Application.runInBackground = SessionState.GetBool(Key + ".Background", false); Application.targetFrameRate = SessionState.GetInt(Key + ".Fps", -1);
                QualitySettings.vSyncCount = SessionState.GetInt(Key + ".VSync", 0);
                InputSystem.settings.backgroundBehavior = (InputSettings.BackgroundBehavior)SessionState.GetInt(Key + ".InputBackground", 0);
                InputSystem.settings.editorInputBehaviorInPlayMode = (InputSettings.EditorInputBehaviorInPlayMode)SessionState.GetInt(Key + ".EditorInput", 0);
            }
            _bound = _stepping = false; _keyboard = null; _actions = null; _devices = null; _keys = Array.Empty<UnityEngine.InputSystem.Key>();
        }

        public static void Stop()
        {
            if (_bound) Record("stop"); Release(); SessionState.EraseString(Key);
            EmberLevelTrialSession.Stop();
        }

        private static void Tick()
        {
            var output = SessionState.GetString(Key, ""); if (string.IsNullOrEmpty(output)) return;
            try
            {
                if (!_bound)
                {
                    if (WindwardLevelAuthoringAdapter.Instance.TrialReady) Bind();
                    else if (EditorApplication.timeSinceStartup - double.Parse(SessionState.GetString(Key + ".Since", "0"), System.Globalization.CultureInfo.InvariantCulture) > 65)
                        throw new TimeoutException(EmberLevelTrialSession.Status);
                    return;
                }
                if (!EditorApplication.isPlaying) { Release(); SessionState.EraseString(Key); return; }
                if (!_stepping) return;
                InputSystem.QueueStateEvent(_keyboard, new KeyboardState(_keys));
                if (Time.timeAsDouble >= _sampleAt) { _sampleAt = Time.timeAsDouble + .025; Record("frame"); }
                if (Time.timeAsDouble >= _until || EditorApplication.timeSinceStartup >= _wallUntil)
                {
                    InputSystem.QueueStateEvent(_keyboard, new KeyboardState()); _keys = Array.Empty<UnityEngine.InputSystem.Key>();
                    _stepping = false; EditorApplication.isPaused = true; Record("step-end");
                }
            }
            catch (Exception error)
            {
                File.AppendAllText(output + "/failure.txt", error + "\n"); Stop(); Ember.Basic.EmberDebug.LogError(nameof(WindwardPassabilityProbe), error.ToString());
            }
        }
    }
}
