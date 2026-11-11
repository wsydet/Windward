using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Ember.LevelAuthoring.Editor;
using Game.Module;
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
    /// <summary>仅本次能力接线的两项短输入验证；沿用工作台隔离存储。</summary>
    [InitializeOnLoad]
    public static class WindwardAbilityAcceptance
    {
        public const string Root = WindwardAuthoringAssets.Root + "/Ability20261031";
        private const string Key = "Windward.AbilityAcceptance";
        private const string Evidence = "docs/implementation/evidence/level-ability-progression-20261031";
        private static Keyboard _keyboard;
        private static InputActionAsset _actions;
        private static InputDevice[] _devices;
        private static double _began = -1;
        private static double _waitingAt = -1;
        private static double _lastTrace = -1;
        private static readonly List<object> Frames = new();
        private static bool _airUsed;
        static WindwardAbilityAcceptance() => EditorApplication.update += () => { if (!EditorApplication.isPlaying) Tick(); };
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        { if (SessionState.GetInt(Key, -1) >= 0) PlayerLoopHelper.AddAction(PlayerLoopTiming.Update, new PlayTick()); }
        private sealed class PlayTick : IPlayerLoopItem
        { public bool MoveNext() { if (!EditorApplication.isPlaying) return false; Tick(); return SessionState.GetInt(Key, -1) >= 0; } }
        private static void Set(UnityEngine.Object target, string property, UnityEngine.Object value)
        { using var so = new SerializedObject(target); so.FindProperty(property).objectReferenceValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
        public static string CreateCandidates()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardAbilityAcceptance.CreateCandidates");

            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating || AssetDatabase.IsValidFolder(Root))
                throw new InvalidOperationException("需要空闲编辑模式和未占用的候选目录；不覆盖既有候选。");
            var source = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardRoomSampleBuilder.Root + "/A_Single_Ready_Level.asset"));
            if (source == null) throw new InvalidOperationException("原A单关候选缺失。");
            var original = source.RoomTrial.graph.Room(source.RoomTrial.startRoom);
            if (original.RequiredRoomIds.Length != 0) throw new InvalidOperationException("此短用例需要无跨关依赖的原样板。");
            WindwardAuthoringAssets.EnsureFolder(Root);
            var scheme = PlayerSchemeWorkflow.Copy(source.PlayerConfig.Scheme, Root + "/TestScheme.asset");
            using (var so = new SerializedObject(scheme.Powers))
            {
                var slots = so.FindProperty("_abilities");
                for (int i = 0; i < slots.arraySize; i++)
                {
                    var slot = slots.GetArrayElementAtIndex(i);
                    if (((Game.Entity.EntityAbilityDefinition)slot.FindPropertyRelative("_definition").objectReferenceValue).Id == "air-jump")
                        slot.FindPropertyRelative("_enabled").boolValue = true;
                }
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            var config = UnityEngine.Object.Instantiate(source.PlayerConfig);
            PlayerSchemeConversion.SelectScheme(config, scheme, false); AssetDatabase.CreateAsset(config, Root + "/TestConfig.asset");
            foreach (bool allow in new[] { false, true })
            {
                string prefix = Root + "/" + (allow ? "Allowed" : "Denied");
                var profile = ScriptableObject.CreateInstance<WindwardAbilityProfile>(); profile.allowFlagWave = allow;
                if (allow) profile.abilities = new[] { config.Powers.AbilitySlots.Single(s => s.Definition.Id == "air-jump").Definition };
                profile.Capture(config.Powers); AssetDatabase.CreateAsset(profile, prefix + "_Profile.asset");
                var room = UnityEngine.Object.Instantiate(original); Set(room, "_abilityProfile", profile); AssetDatabase.CreateAsset(room, prefix + "_Room.asset");
                var graph = ScriptableObject.CreateInstance<WindwardRoomGraph>();
                graph.nodes = new[] { new WindwardRoomNode { room = room } }; graph.Validate(); AssetDatabase.CreateAsset(graph, prefix + "_Graph.asset");
                var trial = UnityEngine.Object.Instantiate(source.RoomTrial); trial.graph = graph; trial.includeNeighbors = false;
                trial.abilityMode = WindwardAbilityTrialMode.Profile; trial.waveUses = 1;
                AssetDatabase.CreateAsset(trial, prefix + "_Trial.asset");
                var level = UnityEngine.Object.Instantiate(source); Set(level, "_roomTrial", trial); Set(level, "_next", null); Set(level, "_chapterRoute", null);
                Set(level, "_playerConfig", config);
                using (var so = new SerializedObject(level)) { so.FindProperty("_levelId").stringValue = "windward-ability-" + (allow ? "allowed" : "denied"); so.ApplyModifiedPropertiesWithoutUndo(); }
                AssetDatabase.CreateAsset(level, prefix + "_Level.asset");
            }
            AssetDatabase.SaveAssets(); return Root;
        }
        public static string Start(int firstCase = 0, int startupTimeoutSeconds = 180)
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardAbilityAcceptance.Start");

            if (firstCase is < 0 or > 1) throw new ArgumentOutOfRangeException(nameof(firstCase));
            if (startupTimeoutSeconds is < 15 or > 180) throw new ArgumentOutOfRangeException(nameof(startupTimeoutSeconds));
            if (EditorApplication.isPlayingOrWillChangePlaymode || EmberLevelTrialSession.Active || EditorUtility.scriptCompilationFailed || SessionState.GetInt(Key, -1) >= 0)
                throw new InvalidOperationException("已有运行或未完成编译。");
            Directory.CreateDirectory(Evidence); SessionState.SetInt(Key, firstCase);
            SessionState.SetInt(Key + ".StartupTimeout", startupTimeoutSeconds);
            SessionState.SetBool(Key + ".Stopping", false);
            SessionState.SetBool(Key + ".AbortSuite", false);
            try { Begin(); } catch { SessionState.EraseInt(Key); throw; }
            return Evidence;
        }
        private static void Begin()
        {
            _began = _waitingAt = _lastTrace = -1; _airUsed = false; Frames.Clear();
            SessionState.SetString(Key + ".Since", EditorApplication.timeSinceStartup.ToString("R", System.Globalization.CultureInfo.InvariantCulture));
            var level = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root + "/" + (SessionState.GetInt(Key, 0) == 1 ? "Allowed" : "Denied") + "_Level.asset"));
            WindwardRoomGraphWindow.Start(level);
            SessionState.SetString(Key + ".RequestId", EmberLevelTrialSession.Request?.requestId ?? "");
        }
        private static void ReleaseInput()
        {
            if (_actions != null) _actions.devices = _devices == null ? null : new UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>(_devices);
            if (_keyboard != null && _keyboard.added) InputSystem.RemoveDevice(_keyboard);
            _keyboard = null; _actions = null; _devices = null;
        }
        private static void Finish(bool passed, string error)
        {
            bool allow = SessionState.GetInt(Key, 0) == 1;
            File.WriteAllText(Evidence + "/" + (allow ? "allowed" : "denied") + ".json", Newtonsoft.Json.JsonConvert.SerializeObject(new
            { passed, error, storage = PlayerDevelopmentEnvironment.StorageRoot,
                requestId = SessionState.GetString(Key + ".RequestId", ""),
                runtimeMvid = typeof(WindwardLevel).Assembly.ManifestModule.ModuleVersionId.ToString(),
                playerMvid = typeof(PlayerEntryRequest).Assembly.ManifestModule.ModuleVersionId.ToString(),
                flagMvid = typeof(WindwardFlagActor).Assembly.ManifestModule.ModuleVersionId.ToString(),
                editorMvid = typeof(WindwardAbilityAcceptance).Assembly.ManifestModule.ModuleVersionId.ToString(),
                scope = "Real Primary/Flag input, optional air-jump and independent flag Session", frames = Frames.ToArray() }, Newtonsoft.Json.Formatting.Indented));
            ReleaseInput();
            if (SessionState.GetBool(Key + ".Pacing", false))
            {
                Application.runInBackground = SessionState.GetBool(Key + ".Background", false);
                Application.targetFrameRate = SessionState.GetInt(Key + ".Fps", -1);
                InputSystem.settings.backgroundBehavior = (InputSettings.BackgroundBehavior)SessionState.GetInt(Key + ".InputBackground", 0);
                InputSystem.settings.editorInputBehaviorInPlayMode = (InputSettings.EditorInputBehaviorInPlayMode)SessionState.GetInt(Key + ".EditorInput", 0);
                SessionState.EraseBool(Key + ".Pacing");
            }
            SessionState.SetBool(Key + ".AbortSuite", !passed);
            SessionState.SetBool(Key + ".Stopping", true); EmberLevelTrialSession.Stop();
        }
        private static void Tick()
        {
            int index = SessionState.GetInt(Key, -1); if (index < 0) return;
            try
            {
                if (SessionState.GetBool(Key + ".Stopping", false))
                {
                    if (EditorApplication.isPlayingOrWillChangePlaymode || EmberLevelTrialSession.Active || WindwardLevelAuthoringAdapter.Instance.IsCleaning) return;
                    SessionState.SetBool(Key + ".Stopping", false);
                    File.WriteAllText(Evidence + "/" + index + "-cleanup.json", Newtonsoft.Json.JsonConvert.SerializeObject(new { play = false, trial = false,
                        scenes = Enumerable.Range(0, UnityEngine.SceneManagement.SceneManager.sceneCount).Select(i => { var s = UnityEngine.SceneManagement.SceneManager.GetSceneAt(i); return new { s.path, s.isDirty }; }).ToArray() }));
                    if (index == 1 || SessionState.GetBool(Key + ".AbortSuite", false)) { SessionState.EraseInt(Key); return; }
                    SessionState.SetInt(Key, 1); Begin(); return;
                }
                if (!EditorApplication.isPlaying)
                {
                    if (!EditorApplication.isPlayingOrWillChangePlaymode && !EmberLevelTrialSession.Active && !string.IsNullOrEmpty(EmberLevelTrialSession.LastError))
                        Finish(false, EmberLevelTrialSession.LastError);
                    return;
                }
                if (!SessionState.GetBool(Key + ".Pacing", false))
                {
                    SessionState.SetBool(Key + ".Background", Application.runInBackground);
                    SessionState.SetInt(Key + ".Fps", Application.targetFrameRate);
                    SessionState.SetInt(Key + ".InputBackground", (int)InputSystem.settings.backgroundBehavior);
                    SessionState.SetInt(Key + ".EditorInput", (int)InputSystem.settings.editorInputBehaviorInPlayMode);
                    SessionState.SetBool(Key + ".Pacing", true);
                    Application.runInBackground = true; Application.targetFrameRate = 60;
                    InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                    InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                    EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView")).Focus();
                }
                if (!WindwardLevelAuthoringAdapter.Instance.TrialReady)
                {
                    if (_waitingAt < 0) _waitingAt = EditorApplication.timeSinceStartup;
                    if (EditorApplication.timeSinceStartup - _lastTrace > .5)
                    {
                        _lastTrace = EditorApplication.timeSinceStartup;
                        Frames.Add(new { phase = "waiting", elapsed = _lastTrace - _waitingAt,
                            framework = GameLauncher.CurrentLifetime?.IsReady,
                            main = GameLauncher.CurrentLifetime != null && GameLauncher.Instance.Fsm != null && GameLauncher.Instance.Fsm.Is<MainState>(),
                            transition = GameLauncher.CurrentLifetime != null && GameLauncher.Instance.Fsm != null && GameLauncher.Instance.Fsm.IsTransitioning,
                            storage = PlayerDataModule.IsValid ? PlayerDataModule.Instance.State.ToString() : null,
                            flow = WindwardFlowModule.IsValid ? WindwardFlowModule.Instance.Clock.Phase.ToString() : null,
                            flowError = WindwardFlowModule.IsValid ? WindwardFlowModule.Instance.LastError : null,
                            player = PlayerModule.IsValid ? PlayerModule.Instance.State.ToString() : null,
                            scenes = Enumerable.Range(0, UnityEngine.SceneManagement.SceneManager.sceneCount).Select(i => UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).path).ToArray() });
                    }
                    if (EditorApplication.timeSinceStartup - _waitingAt > SessionState.GetInt(Key + ".StartupTimeout", 180))
                        throw new TimeoutException(EmberLevelTrialSession.Status);
                    return;
                }
                var player = PlayerModule.Instance.Controller; var flag = player.GetComponent<WindwardFlagActor>().Session;
                if (_began < 0)
                {
                    _began = Time.timeAsDouble;
                    _actions = Game.Input.GameInputModule.Instance.Service.GetChannel("gameplay").GetAction("Direction").actionMap.asset;
                    _devices = _actions.devices?.ToArray(); _keyboard = InputSystem.AddDevice<Keyboard>("Windward ability input"); _actions.devices = new InputDevice[] { _keyboard };
                    if (!_keyboard.enabled) InputSystem.EnableDevice(_keyboard);
                    EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView")).Focus();
                }
                double t = Time.timeAsDouble - _began;
                var keys = new List<InputKey>(); if (t > .15 && t < .25 || t > .5 && t < .6) keys.Add(InputKey.Space);
                if (t > 1 && t < 1.15) keys.Add(InputKey.J);
                InputSystem.QueueStateEvent(_keyboard, new KeyboardState(keys.ToArray()));
                player.Context.Abilities.TryGet("air-jump", out var air);
                if (air?.RemainingUses == 0) _airUsed = true;
                Frames.Add(new { t, state = player.CurrentStateId, y = player.Context.Motor.Position.y, vy = player.Context.Motor.Velocity.y,
                    jump = player.Context.Input.JumpRequested, flag.WaveUnlocked, flag.GeneratedCount, airOpen = air?.IsOpen, uses = air?.RemainingUses });
                if (t < 2.2) return;
                bool allow = index == 1;
                Finish(flag.WaveUnlocked == allow && (flag.GeneratedCount > 0) == allow && _airUsed == allow, null);
            }
            catch (Exception error) { Finish(false, error.ToString()); }
        }
    }
}
