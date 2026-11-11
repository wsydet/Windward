using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.LevelAuthoring.Editor;
using Game.Player;
using Game.Player.Editor;
using Game.WindwardPlayer;
using Game.WindwardWind;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using InputKey = UnityEngine.InputSystem.Key;

namespace Game.WindwardFlow.Editor
{
    /// <summary>Explicit new-forest-candidate input diagnostic; never edits runtime pose or grants.</summary>
    [InitializeOnLoad]
    public static class WindwardForestFlagAcceptance
    {
        public const string Root = WindwardAuthoringAssets.Root + "/ForestFlagPath20261031";
        private const string Key = "Windward.ForestFlagAcceptance";
        private const string Evidence = "docs/implementation/evidence/forest-flag-path-20261031";
        private static Keyboard _keyboard;
        private static InputActionAsset _actions;
        private static InputDevice[] _devices;
        private static bool _running;
        private static double _waiting = -1, _sample;
        private static string _phase;
        private static InputKey[] _keys = Array.Empty<InputKey>();
        private static readonly List<object> Frames = new(), Checks = new();
        private static PlayerController Player => PlayerModule.Instance.Controller;
        private static WindwardLife Life => WindwardFlowModule.Instance.Active;
        private static WindwardRoomChapterParticipant Chapter => Player.gameObject.scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<WindwardRoomChapterParticipant>(true)).Single();
        private static WindwardFlagSession Flag => Player.GetComponent<WindwardFlagActor>().Session;
        private static Vector2 Position => Player.Context.Motor.Position;
        private static WindwardLevel Level => AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root + "/FlagPath/DefaultTrials/Adjacent_Ready_Level.asset"));
        static WindwardForestFlagAcceptance() => EditorApplication.update += () => { if (!EditorApplication.isPlaying) Tick(); };
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        { if (SessionState.GetBool(Key, false)) PlayerLoopHelper.AddAction(PlayerLoopTiming.Update, new Driver()); }
        private sealed class Driver : IPlayerLoopItem
        { public bool MoveNext() { if (!EditorApplication.isPlaying) return false; Tick(); return SessionState.GetBool(Key, false); } }
        public static string Start(bool captureOnly = false)
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardForestFlagAcceptance.Start");

            WindwardRoomProduction.RequireExecution();
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorUtility.scriptCompilationFailed || EmberLevelTrialSession.Active || SessionState.GetBool(Key, false)) throw new InvalidOperationException("Finish compilation and prior trials first.");
            _running = false; _waiting = -1; _sample = 0; Frames.Clear(); Checks.Clear();
            Directory.CreateDirectory(Evidence); SessionState.SetString(Key + ".Output", Evidence + "/forest-input-" + DateTime.UtcNow.ToString("yyyyMMddTHHmmssfffffffZ"));
            SessionState.SetBool(Key, true); SessionState.SetBool(Key + ".Stopping", false);
            SessionState.SetBool(Key + ".CaptureOnly", captureOnly);
            try { WindwardRoomGraphWindow.Start(Level); } catch { SessionState.EraseBool(Key); throw; }
            return SessionState.GetString(Key + ".Output", "");
        }
        private static void Input(params InputKey[] keys)
        { _keys = keys; if (_keyboard != null) InputSystem.QueueStateEvent(_keyboard, new KeyboardState(keys)); }
        private static void Verify(bool ok, string name)
        { Checks.Add(new { passed = ok, name }); if (!ok) throw new InvalidOperationException(name); }
        private static void Observe()
        {
            if (!PlayerModule.IsValid || PlayerModule.Instance.Controller?.Context == null || Life == null) return;
            var wind = Player.GetComponent<WindwardWindReceiver>();
            var presentation = WindwardLevelAuthoringAdapter.Components<WindwardRoomPresentation>(Player.gameObject.scene).Single();
            Frames.Add(new { phase = _phase, time = Time.realtimeSinceStartupAsDouble, x = Position.x, y = Position.y,
                vx = Player.Context.Motor.Velocity.x, vy = Player.Context.Motor.Velocity.y, ground = Player.Context.JumpWindow.HasGroundSupport,
                state = Player.CurrentStateId, health = Player.Context.Health.Current, keys = _keys.Select(k => k.ToString()).ToArray(),
                generated = Flag?.GeneratedCount, windContacts = wind.ContactCount, windVelocity = wind.AppliedVelocity,
                currentRoom = Chapter.CurrentRoom, checkpointRoom = Chapter.CheckpointRoom, crossings = Chapter.Crossings,
                error = Chapter.LastError, expected = Chapter.ExpectedAllowedAbilities, actual = Chapter.ActualAllowedAbilities,
                presentationReleased = presentation.Released, backgroundEnabled = presentation.Background.enabled,
                backgroundActive = presentation.Background.gameObject.activeInHierarchy });
        }
        private static async UniTask Wait(Func<bool> ready, string phase, double seconds = 12)
        {
            _phase = phase; double end = Time.realtimeSinceStartupAsDouble + seconds;
            while (!ready())
            {
                if (!EditorApplication.isPlaying || !SessionState.GetBool(Key, false) || Time.realtimeSinceStartupAsDouble > end) throw new TimeoutException(phase);
                Input(_keys); await UniTask.Yield();
            }
            Observe();
        }
        private static async UniTask Walk(float x, float tolerance = .65f)
        {
            double end = Time.realtimeSinceStartupAsDouble + 12; _phase = "walk to " + x;
            while (true)
            {
                float toward = Mathf.Sign(x - Position.x) * Player.Context.Motor.Velocity.x;
                float releaseDistance = Mathf.Max(tolerance, Mathf.Max(0, toward) * (Mathf.Max(Time.deltaTime, .1f) + .08f));
                if (Mathf.Abs(Position.x - x) <= releaseDistance) break;
                if (Time.realtimeSinceStartupAsDouble > end) throw new TimeoutException(_phase);
                Input(Position.x < x ? InputKey.D : InputKey.A); await UniTask.Yield();
            }
            Input(); await UniTask.Delay(TimeSpan.FromSeconds(.25)); Observe();
        }
        private static async UniTask JumpTo(float x, float floor)
        {
            _phase = "jump to " + x; Input(InputKey.D, InputKey.Space);
            await Wait(() => !Player.Context.JumpWindow.HasGroundSupport, _phase + " airborne", 2);
            Input(InputKey.D); double end = Time.realtimeSinceStartupAsDouble + 6;
            while (!(Player.Context.JumpWindow.HasGroundSupport && Mathf.Abs(Position.y - (floor + .89f)) < .3f && Mathf.Abs(Position.x - x) < 2))
            {
                if (Time.realtimeSinceStartupAsDouble > end || Player.Context.Health.Current <= 0) throw new TimeoutException(_phase + " landing");
                // Allow one input-update latency plus braking at the observed render interval.
                float releaseDistance = Mathf.Max(.8f, Mathf.Abs(Player.Context.Motor.Velocity.x) * (Mathf.Max(Time.deltaTime, .1f) + .08f));
                Input(Position.x < x - releaseDistance ? new[] { InputKey.D } : Array.Empty<InputKey>()); await UniTask.Yield();
            }
            Input(); Verify(true, "landed via actual jump at " + x); await UniTask.Delay(TimeSpan.FromSeconds(.15));
        }
        private static async UniTask Capture(string suffix)
        {
            string path = Path.GetFullPath(SessionState.GetString(Key + ".Output", "") + suffix + ".png");
            ScreenCapture.CaptureScreenshot(path);
            // Stop releases presentation synchronously; wait for the scheduled frame to be captured first.
            await Wait(() => File.Exists(path) && new FileInfo(path).Length > 0, "rendered screenshot " + suffix, 10);
        }
        private static async UniTask Run()
        {
            try
            {
                var room = Level.RoomTrial.graph.Room(Level.RoomTrial.startRoom); var controller = Player;
                Verify(Life.Recovery.Checkpoint.CheckpointId == room.RoomId + ".default" && Chapter.CheckpointRoom == room.RoomId, "actual declared default checkpoint and owner");
                Verify(Chapter.ActualAllowedAbilities.SequenceEqual(new[] { WindwardAbilityPlan.FlagWave }), "exact actual flag-only managed whitelist");
                if (SessionState.GetBool(Key + ".CaptureOnly", false))
                {
                    await Capture("-entry");
                    int recovered = Life.CompletedRecoveries;
                    Input(InputKey.D); await Wait(() => Player.Context.Health.Current <= 0, "capture case actual fall to trap", 15); Input();
                    await Wait(() => Life.CompletedRecoveries > recovered && Player.IsRunning && !Life.IsDying && !Life.IsRebirthing, "capture case actual default recovery", 35);
                    Verify(Vector2.Distance(Position, room.DefaultSpawn) < .3f && Chapter.CurrentRoom == room.RoomId && Chapter.CheckpointRoom == room.RoomId, "capture case restores actual default pose and ownership");
                    await Capture("-after-death");
                    Finish(true, null); return;
                }
                await Walk(406.7f); await JumpTo(411.5f, -1.75f);
                await Walk(412.4f); await JumpTo(417, -.25f);
                await Walk(417.9f); await JumpTo(422.5f, 1.25f);
                await Walk(423.4f); await JumpTo(428, 2.75f);
                await Walk(428.9f); await JumpTo(433.5f, 4.25f);
                await Walk(434.4f); await JumpTo(438.5f, 5.75f);
                int before = Chapter.Crossings; await Walk(443);
                string rest = AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root + "/HighRest/Room.asset")).RoomId;
                Verify(Chapter.CurrentRoom == rest && Chapter.Crossings == before + 1, "actual high exit crossing to rest");
                await Capture("-high");
                await Walk(438); Verify(Chapter.CurrentRoom == room.RoomId && Chapter.Crossings == before + 2, "actual return across same high opening");
                Verify(ReferenceEquals(Player, controller), "same player across bidirectional opening");
                await Walk(428); await Wait(() => Player.Context.JumpWindow.HasGroundSupport && Position.y < 4, "descend to fourth landing");
                int deaths = Life.CompletedRecoveries; _phase = "actual fall to trap"; Input(InputKey.D);
                await Wait(() => Player.Context.Health.Current <= 0, "actual fall touches trap", 12); Input();
                await Wait(() => Life.CompletedRecoveries > deaths, "actual trap death and default recovery", 35);
                await Wait(() => Player.IsRunning && !Life.IsDying && !Life.IsRebirthing, "post-trap interactive");
                Verify(Vector2.Distance(Position, room.DefaultSpawn) < .3f && Chapter.CurrentRoom == room.RoomId && Chapter.CheckpointRoom == room.RoomId, "real fall hazard restores default location and ownership");
                await Walk(406.7f); await JumpTo(411.5f, -1.75f); await Walk(412.4f); await JumpTo(417, -.25f); await Walk(417.9f);
                int generated = Flag.GeneratedCount; Input(InputKey.D, InputKey.Space);
                await Wait(() => !Player.Context.JumpWindow.HasGroundSupport, "shortcut initial jump", 2);
                Input(InputKey.A, InputKey.J); await Wait(() => Flag.GeneratedCount > generated, "actual air flag generation", 3);
                Input(InputKey.D); // Generation has frozen flag direction; release the aim key before locomotion resumes.
                await Wait(() => Position.x >= 426 && Position.y >= 3.4f, "flag shortcut reaches upper landing", 6); Input();
                await Wait(() => Player.Context.JumpWindow.HasGroundSupport && Position.x >= 426 && Position.x <= 430 && Mathf.Abs(Position.y - 3.64f) < .3f, "shortcut lands above skipped step", 5);
                Verify(Flag.GeneratedCount > generated, "actual air-flag rebound crosses a step and generates its field");
                await Capture("-shortcut");
                Finish(true, null);
            }
            catch (Exception error) { Finish(false, error.ToString()); }
        }
        private static void Finish(bool passed, string error)
        {
            Input(); Observe();
            File.WriteAllText(SessionState.GetString(Key + ".Output", "") + ".json", Newtonsoft.Json.JsonConvert.SerializeObject(new { passed, error, checks = Checks.ToArray(), frames = Frames.ToArray(), storage = PlayerDevelopmentEnvironment.StorageRoot,
                runtimeMvid = typeof(WindwardLevel).Assembly.ManifestModule.ModuleVersionId, editorMvid = typeof(WindwardForestFlagAcceptance).Assembly.ManifestModule.ModuleVersionId,
                captureOnly = SessionState.GetBool(Key + ".CaptureOnly", false),
                scope = SessionState.GetBool(Key + ".CaptureOnly", false) ? "Actual right-input fall/default recovery and rendered images only; not a full route rerun" : "New forest candidate actual input only; no pose writes, direct grants, health writes or formal adoption" }, Newtonsoft.Json.Formatting.Indented));
            if (_actions != null) _actions.devices = _devices == null ? null : new UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>(_devices);
            if (_keyboard != null && _keyboard.added) InputSystem.RemoveDevice(_keyboard); _keyboard = null; _actions = null;
            if (SessionState.GetBool(Key + ".Pacing", false))
            {
                Application.runInBackground = SessionState.GetBool(Key + ".Background", false); Application.targetFrameRate = SessionState.GetInt(Key + ".Fps", -1);
                InputSystem.settings.backgroundBehavior = (InputSettings.BackgroundBehavior)SessionState.GetInt(Key + ".InputBackground", 0);
                InputSystem.settings.editorInputBehaviorInPlayMode = (InputSettings.EditorInputBehaviorInPlayMode)SessionState.GetInt(Key + ".EditorInput", 0); SessionState.EraseBool(Key + ".Pacing");
            }
            SessionState.SetBool(Key + ".Stopping", true); EmberLevelTrialSession.Stop();
        }
        private static void Tick()
        {
            if (!SessionState.GetBool(Key, false)) return;
            try
            {
                if (SessionState.GetBool(Key + ".Stopping", false))
                {
                    if (EditorApplication.isPlayingOrWillChangePlaymode || EmberLevelTrialSession.Active || WindwardLevelAuthoringAdapter.Instance.IsCleaning) return;
                    File.WriteAllText(SessionState.GetString(Key + ".Output", "") + ".cleanup.json", Newtonsoft.Json.JsonConvert.SerializeObject(new { play = false, trial = false, scenes = Enumerable.Range(0, UnityEngine.SceneManagement.SceneManager.sceneCount).Select(i => { var s = UnityEngine.SceneManagement.SceneManager.GetSceneAt(i); return new { s.path, s.isDirty }; }).ToArray() }, Newtonsoft.Json.Formatting.Indented));
                    SessionState.EraseBool(Key); SessionState.SetBool(Key + ".Stopping", false); return;
                }
                if (!EditorApplication.isPlaying)
                {
                    if (!EditorApplication.isPlayingOrWillChangePlaymode && !EmberLevelTrialSession.Active && !string.IsNullOrEmpty(EmberLevelTrialSession.LastError)) Finish(false, EmberLevelTrialSession.LastError);
                    return;
                }
                if (!SessionState.GetBool(Key + ".Pacing", false))
                {
                    SessionState.SetBool(Key + ".Background", Application.runInBackground); SessionState.SetInt(Key + ".Fps", Application.targetFrameRate);
                    SessionState.SetInt(Key + ".InputBackground", (int)InputSystem.settings.backgroundBehavior); SessionState.SetInt(Key + ".EditorInput", (int)InputSystem.settings.editorInputBehaviorInPlayMode);
                    SessionState.SetBool(Key + ".Pacing", true); Application.runInBackground = true; Application.targetFrameRate = 60;
                    InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                    EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView")).Focus();
                }
                if (!_running && !WindwardLevelAuthoringAdapter.Instance.TrialReady)
                { if (_waiting < 0) _waiting = EditorApplication.timeSinceStartup; if (EditorApplication.timeSinceStartup - _waiting > 180) throw new TimeoutException(EmberLevelTrialSession.Status); return; }
                if (!_running)
                {
                    _running = true; _actions = Game.Input.GameInputModule.Instance.Service.GetChannel("gameplay").GetAction("Direction").actionMap.asset; _devices = _actions.devices?.ToArray();
                    _keyboard = InputSystem.AddDevice<Keyboard>("Forest candidate input"); _actions.devices = new InputDevice[] { _keyboard }; if (!_keyboard.enabled) InputSystem.EnableDevice(_keyboard); Run().Forget();
                }
                if (Time.realtimeSinceStartupAsDouble >= _sample) { _sample = Time.realtimeSinceStartupAsDouble + .1; Observe(); }
            }
            catch (Exception error) { Finish(false, error.ToString()); }
        }
    }
}
