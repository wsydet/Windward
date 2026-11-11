using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.LevelAuthoring.Editor;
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
    /// <summary>Explicitly started, isolated P3 creator diagnostic. Never adopts a formal route.</summary>
    [InitializeOnLoad]
    public static class WindwardProductionAcceptance
    {
        private const string Key = "Windward.ProductionAcceptance";
        public const string Root = WindwardAuthoringAssets.Root + "/SkillProduction20261031";
        private const string Evidence = "docs/implementation/evidence/level-skill-installation-20261031";
        private static Keyboard _keyboard;
        private static InputActionAsset _actions;
        private static InputDevice[] _devices;
        private static double _waiting = -1, _began = -1, _deathAt, _phaseAt;
        private static int _stage, _recoveries;
        private static float _initialX, _furthestX, _highestY;
        private static bool _jumped;
        private static readonly List<object> Frames = new(), Checks = new();
        static WindwardProductionAcceptance() => EditorApplication.update += () => { if (!EditorApplication.isPlaying) Tick(); };
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        { if (SessionState.GetInt(Key, -1) >= 0) PlayerLoopHelper.AddAction(PlayerLoopTiming.Update, new Driver()); }
        private sealed class Driver : IPlayerLoopItem
        { public bool MoveNext() { if (!EditorApplication.isPlaying) return false; Tick(); return SessionState.GetInt(Key, -1) >= 0; } }
        public static string Start()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardProductionAcceptance.Start");

            WindwardRoomProduction.RequireExecution();
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorUtility.scriptCompilationFailed || EmberLevelTrialSession.Active || SessionState.GetInt(Key, -1) >= 0)
                throw new InvalidOperationException("Compile and finish prior trials first.");
            Directory.CreateDirectory(Evidence);
            SessionState.SetString(Key + ".Output", Evidence + "/creator-input-" + DateTime.UtcNow.ToString("yyyyMMddTHHmmssfffffffZ"));
            SessionState.SetInt(Key, 0); SessionState.SetBool(Key + ".Stopping", false); SessionState.SetBool(Key + ".Failed", false);
            try { Begin(); } catch { SessionState.EraseInt(Key); throw; }
            return SessionState.GetString(Key + ".Output", "");
        }
        private static WindwardLevel Level => AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root + "/Room/DefaultTrials/Single_" + (SessionState.GetInt(Key, 0) == 0 ? "Ready" : "Spent") + "_Level.asset"));
        private static void Begin()
        {
            _waiting = _began = -1; _stage = 0; _jumped = false; Frames.Clear(); Checks.Clear();
            WindwardRoomGraphWindow.Start(Level);
        }
        private static void Verify(bool value, string message)
        { Checks.Add(new { passed = value, message }); if (!value) throw new InvalidOperationException(message); }
        private static void Pacing()
        {
            if (SessionState.GetBool(Key + ".Pacing", false)) return;
            SessionState.SetBool(Key + ".Background", Application.runInBackground); SessionState.SetInt(Key + ".Fps", Application.targetFrameRate);
            SessionState.SetInt(Key + ".InputBackground", (int)InputSystem.settings.backgroundBehavior);
            SessionState.SetInt(Key + ".EditorInput", (int)InputSystem.settings.editorInputBehaviorInPlayMode);
            SessionState.SetBool(Key + ".Pacing", true); Application.runInBackground = true; Application.targetFrameRate = 60;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView")).Focus();
        }
        private static void Finish(bool passed, string error)
        {
            File.WriteAllText(SessionState.GetString(Key + ".Output", "") + "-" + SessionState.GetInt(Key, 0) + ".json", Newtonsoft.Json.JsonConvert.SerializeObject(new {
                passed, error, checks = Checks.ToArray(), frames = Frames.ToArray(), storage = PlayerDevelopmentEnvironment.StorageRoot,
                runtimeMvid = typeof(WindwardLevel).Assembly.ManifestModule.ModuleVersionId,
                editorMvid = typeof(WindwardProductionAcceptance).Assembly.ManifestModule.ModuleVersionId,
                scope = "Actual direction/jump/flag input; Ready/Spent independent stores; Ready public health-depletion death, not trap collision or human sign-off"
            }, Newtonsoft.Json.Formatting.Indented));
            if (_actions != null) _actions.devices = _devices == null ? null : new UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>(_devices);
            if (_keyboard != null && _keyboard.added) InputSystem.RemoveDevice(_keyboard);
            _keyboard = null; _actions = null; _devices = null;
            if (SessionState.GetBool(Key + ".Pacing", false))
            {
                Application.runInBackground = SessionState.GetBool(Key + ".Background", false); Application.targetFrameRate = SessionState.GetInt(Key + ".Fps", -1);
                InputSystem.settings.backgroundBehavior = (InputSettings.BackgroundBehavior)SessionState.GetInt(Key + ".InputBackground", 0);
                InputSystem.settings.editorInputBehaviorInPlayMode = (InputSettings.EditorInputBehaviorInPlayMode)SessionState.GetInt(Key + ".EditorInput", 0);
                SessionState.EraseBool(Key + ".Pacing");
            }
            SessionState.SetBool(Key + ".Failed", !passed); SessionState.SetBool(Key + ".Stopping", true); EmberLevelTrialSession.Stop();
        }
        private static void Tick()
        {
            int index = SessionState.GetInt(Key, -1); if (index < 0) return;
            try
            {
                if (SessionState.GetBool(Key + ".Stopping", false))
                {
                    if (EditorApplication.isPlayingOrWillChangePlaymode || EmberLevelTrialSession.Active || WindwardLevelAuthoringAdapter.Instance.IsCleaning) return;
                    File.WriteAllText(SessionState.GetString(Key + ".Output", "") + "-" + index + "-cleanup.json", Newtonsoft.Json.JsonConvert.SerializeObject(new {
                        play = false, trial = false, scenes = Enumerable.Range(0, UnityEngine.SceneManagement.SceneManager.sceneCount).Select(i => { var s = UnityEngine.SceneManagement.SceneManager.GetSceneAt(i); return new { s.path, s.isDirty }; }).ToArray()
                    }, Newtonsoft.Json.Formatting.Indented));
                    SessionState.SetBool(Key + ".Stopping", false);
                    if (index == 1 || SessionState.GetBool(Key + ".Failed", false)) { SessionState.EraseInt(Key); return; }
                    SessionState.SetInt(Key, 1); Begin(); return;
                }
                if (!EditorApplication.isPlaying)
                {
                    if (!EditorApplication.isPlayingOrWillChangePlaymode && !EmberLevelTrialSession.Active && !string.IsNullOrEmpty(EmberLevelTrialSession.LastError)) Finish(false, EmberLevelTrialSession.LastError);
                    return;
                }
                Pacing();
                if (_stage < 2 && !WindwardLevelAuthoringAdapter.Instance.TrialReady)
                {
                    if (_waiting < 0) _waiting = EditorApplication.timeSinceStartup;
                    if (EditorApplication.timeSinceStartup - _waiting > 180) throw new TimeoutException(EmberLevelTrialSession.Status);
                    return;
                }
                var player = PlayerModule.Instance.Controller; var life = WindwardFlowModule.Instance.Active;
                var chapter = life.gameObject.scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<WindwardRoomChapterParticipant>(true)).Single();
                var flag = player.GetComponent<WindwardFlagActor>().Session;
                if (_began < 0)
                {
                    var room = Level.RoomTrial.graph.Room(Level.RoomTrial.startRoom);
                    Verify(life.Recovery.Checkpoint.CheckpointId == Level.EntrySpawnId && Level.EntrySpawnId == room.RoomId + ".default", "actual baseline uses frozen declared default ID");
                    Verify(chapter.CurrentRoom == room.RoomId && chapter.CheckpointRoom == room.RoomId, "default checkpoint belongs to actual new room");
                    Verify(Vector2.Distance(player.Context.Motor.Position, room.DefaultSpawn) < .25f, "actual default spawn position");
                    Verify(flag.WaveUnlocked && flag.RemainingUses == (index == 0 ? 1 : 0), "Ready/Spent actual arrival session");
                    Verify(chapter.ActualAllowedAbilities.SequenceEqual(new[] { WindwardAbilityPlan.FlagWave }), "exact actual managed whitelist");
                    _began = _phaseAt = Time.timeAsDouble; _initialX = _furthestX = player.Context.Motor.Position.x; _highestY = player.Context.Motor.Position.y;
                    _actions = Game.Input.GameInputModule.Instance.Service.GetChannel("gameplay").GetAction("Direction").actionMap.asset;
                    _devices = _actions.devices?.ToArray(); _keyboard = InputSystem.AddDevice<Keyboard>("Windward production input"); _actions.devices = new InputDevice[] { _keyboard };
                    if (!_keyboard.enabled) InputSystem.EnableDevice(_keyboard);
                }
                double t = Time.timeAsDouble - _began;
                if (_stage < 5)
                {
                    double elapsed = Time.timeAsDouble - _phaseAt;
                    if (elapsed > 10) throw new TimeoutException("actual input phase " + _stage);
                    var keys = new List<InputKey>();
                    if (_stage == 0) keys.Add(InputKey.D);
                    if (_stage == 1) keys.Add(InputKey.J);
                    if (_stage == 3) keys.Add(InputKey.Space);
                    InputSystem.QueueStateEvent(_keyboard, new KeyboardState(keys.ToArray()));
                    _highestY = Mathf.Max(_highestY, player.Context.Motor.Position.y); _furthestX = Mathf.Max(_furthestX, player.Context.Motor.Position.x); _jumped |= player.CurrentStateId == "jump";
                    Frames.Add(new { t, phase = _stage, x = player.Context.Motor.Position.x, y = player.Context.Motor.Position.y, state = player.CurrentStateId, flag.GeneratedCount, flag.RemainingUses, keys = keys.Select(k => k.ToString()).ToArray() });
                    if (_stage == 0 && _furthestX > _initialX + 2)
                    { Verify(true, "actual right movement observed before flag recoil"); _stage = 1; _phaseAt = Time.timeAsDouble; }
                    else if (_stage == 1 && (index == 0 ? flag.GeneratedCount > 0 : elapsed > .7))
                    {
                        Verify(flag.GeneratedCount == (index == 0 ? 1 : 0), "actual flag input obeys Ready/Spent count before any landing recharge");
                        _stage = 2; _phaseAt = Time.timeAsDouble;
                    }
                    else if (_stage == 2 && elapsed > .4 && !flag.InAction && player.Context.JumpWindow.HasGroundSupport)
                    { _stage = 3; _phaseAt = Time.timeAsDouble; _highestY = player.Context.Motor.Position.y; }
                    else if (_stage == 3 && _jumped && _highestY > Level.PlayerConfig.Spawn.y + .4f)
                    { Verify(true, "actual ground jump"); _stage = 4; _phaseAt = Time.timeAsDouble; }
                    else if (_stage == 4 && elapsed > .5 && player.Context.JumpWindow.HasGroundSupport)
                    {
                        ScreenCapture.CaptureScreenshot(Path.GetFullPath(SessionState.GetString(Key + ".Output", "") + "-" + index + ".png"));
                        if (index == 1) { Finish(true, null); return; }
                        _stage = 5; _recoveries = life.CompletedRecoveries; _deathAt = Time.timeAsDouble; player.Context.Health.Restore(0);
                    }
                    return;
                }
                InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
                if (Time.timeAsDouble - _deathAt > 30) throw new TimeoutException("default-ID death recovery");
                if (life.CompletedRecoveries <= _recoveries || life.IsDying || life.IsRebirthing || !player.IsRunning) return;
                var expected = Level.RoomTrial.graph.Room(Level.RoomTrial.startRoom);
                Verify(Vector2.Distance(player.Context.Motor.Position, expected.DefaultSpawn) < .3f, "death restores declared default position");
                Verify(chapter.CheckpointRoom == expected.RoomId && chapter.CurrentRoom == expected.RoomId, "death restores room ownership");
                Verify(life.Recovery.Checkpoint.CheckpointId == Level.EntrySpawnId, "death preserves declared checkpoint ID");
                Finish(true, null);
            }
            catch (Exception error) { Finish(false, error.ToString()); }
        }
    }
}
