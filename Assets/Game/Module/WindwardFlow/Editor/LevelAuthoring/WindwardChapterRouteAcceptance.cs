using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.Camera;
using Ember.Core;
using Ember.LevelAuthoring.Editor;
using Game.Player;
using Game.Player.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using InputKey = UnityEngine.InputSystem.Key;

namespace Game.WindwardFlow.Editor
{
    /// <summary>三条明确章节事务的局部输入验收；不移动玩家、不修改本次运行资源或关卡内容。</summary>
    [InitializeOnLoad]
    public static class WindwardChapterRouteAcceptance
    {
        private const string Key = "Windward.ChapterRoute.Acceptance", Root = WindwardConnectionClosureBuilder.Root, Evidence = WindwardConnectionClosureBuilder.Evidence;
        [Serializable] private sealed class Selection { public string[] themes; }
        private static string Output => SessionState.GetString(Key + ".Output", "");
        private static string Theme => JsonUtility.FromJson<Selection>(SessionState.GetString(Key + ".Selection", "")).themes[int.Parse(SessionState.GetString(Key, "0"))];
        private static readonly List<object> Frames = new();
        private static PlayerController _player; private static Keyboard _keyboard; private static InputActionAsset _actions; private static InputDevice[] _devices;
        private static string _phase, _run, _sourcePlayer, _targetPlayer, _error; private static double _at, _phaseAt, _sampleAt, _waiting = -1;
        private static bool _observing, _continued, _reloadRequested; private static int _runningPlayers, _rawPlayers, _generation;
        private static WindwardLevel _target; private static WindwardProgress _before; private static EmberLifetime _framework;
        private static string[] _sourceScenes; private static WindwardCompletionRecord _completion;
        static WindwardChapterRouteAcceptance() => EditorApplication.update += () => { if (!EditorApplication.isPlaying) Tick(); };
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] private static void Install()
        { if (!string.IsNullOrEmpty(SessionState.GetString(Key, ""))) PlayerLoopHelper.AddAction(PlayerLoopTiming.Update, new PlayTick()); }
        private sealed class PlayTick : IPlayerLoopItem { public bool MoveNext() { if (!EditorApplication.isPlaying) return false; Tick(); return !string.IsNullOrEmpty(SessionState.GetString(Key, "")); } }
        public static string Start(string[] themes)
        {
            if (Application.dataPath != "C:/Users/wuyu/My/Windward/Assets" || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating || EmberLevelTrialSession.Active || WindwardLevelAuthoringAdapter.Instance.IsCleaning || !string.IsNullOrEmpty(SessionState.GetString(Key, ""))) throw new InvalidOperationException("需要目标已编译且无活动试玩。");
            if (!File.Exists(Evidence + "/targeted-run-authorization.json")) throw new InvalidOperationException("缺少本组明确长测试授权。");
            if (themes == null || themes.Length == 0 || themes.Distinct().Count() != themes.Length || themes.Any(t => !new[] { "Prologue", "Forest", "Summit" }.Contains(t))) throw new ArgumentException("只允许明确章节选择。");
            string output = Evidence + "/chapter-batch-" + Guid.NewGuid().ToString("N") + "/"; Directory.CreateDirectory(output);
            File.Copy("Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardChapterRouteAcceptance.cs", output + "observer.cs.txt");
            SessionState.SetString(Key + ".Output", output); SessionState.SetString(Key + ".Selection", JsonUtility.ToJson(new Selection { themes = themes })); SessionState.SetString(Key, "0"); Begin(); return output;
        }
        private static void Begin()
        {
            _generation++; _observing = _continued = _reloadRequested = false; _waiting = -1; _phase = null; _error = null; Frames.Clear(); _runningPlayers = _rawPlayers = 0; _completion = null;
            SessionState.SetBool(Key + ".Stopping", false);
            var level = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root + "/Chapters/" + Theme + "ExitLocal.asset"));
            var point = Theme == "Prologue" ? new Vector2(140.5f, 15.66f) : Theme == "Forest" ? new Vector2(323, 187.66f) : new Vector2(366.65f, 85.66f);
            File.WriteAllText(Output + Theme + "-request.json", Newtonsoft.Json.JsonConvert.SerializeObject(new { theme = Theme, level = level.LevelId, path = AssetDatabase.GetAssetPath(level), position = new[] { point.x, point.y }, scope = "Local real input into original exit geometry; not complete chapter route" }, Newtonsoft.Json.Formatting.Indented));
            var descriptor = WindwardLevelAuthoringAdapter.Instance.Discover().Single(d => d.configuration == level); EmberLevelTrialSession.Start(descriptor, EmberLevelStartMode.Position, point);
        }
        private static void Pacing()
        {
            if (!SessionState.GetBool(Key + ".Pacing", false))
            {
                SessionState.SetBool(Key + ".Background", Application.runInBackground); SessionState.SetInt(Key + ".Fps", Application.targetFrameRate);
                SessionState.SetInt(Key + ".InputBackground", (int)InputSystem.settings.backgroundBehavior); SessionState.SetInt(Key + ".EditorInput", (int)InputSystem.settings.editorInputBehaviorInPlayMode); SessionState.SetBool(Key + ".Pacing", true);
            }
            Application.runInBackground = true; Application.targetFrameRate = 60; InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        }
        private static void BindInput()
        {
            ReleaseInput(); _player = PlayerModule.Instance.Controller;
            _actions = Game.Input.GameInputModule.Instance.Service.GetChannel("gameplay").GetAction("Direction").actionMap.asset; _devices = _actions.devices?.ToArray();
            _keyboard = InputSystem.AddDevice<Keyboard>("Chapter route acceptance input"); _actions.devices = new InputDevice[] { _keyboard }; InputSystem.EnableDevice(_keyboard);
        }
        private static void ReleaseInput()
        {
            if (_actions != null) _actions.devices = _devices == null ? null : new UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>(_devices);
            if (_keyboard != null && _keyboard.added) InputSystem.RemoveDevice(_keyboard); _actions = null; _devices = null; _keyboard = null; _player = null;
        }
        private static void Phase(string value) { _phase = value; _phaseAt = Time.realtimeSinceStartupAsDouble; }
        private static object Sample()
        {
            var flow = WindwardFlowModule.IsValid ? WindwardFlowModule.Instance : null; var player = PlayerModule.IsValid ? PlayerModule.Instance.Controller : null;
            var chapter = UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>(); var view = UnityEngine.Object.FindAnyObjectByType<WindwardRoomPresentation>();
            return new { phase = _phase, elapsed = EditorApplication.timeSinceStartup - _at, level = flow?.Level?.LevelId, run = flow?.RunId, transitioning = flow?.IsTransitioning, ending = flow?.EndingCommitted,
                player = player != null ? player.GetEntityId().ToString() : null, position = player?.Context == null ? null : new[] { player.Context.Motor.Position.x, player.Context.Motor.Position.y }, ground = player?.Context?.JumpWindow.HasGroundSupport,
                room = chapter?.CurrentRoom, loaded = chapter?.LoadedRoomIds, chapterError = chapter?.LastError, camera = view?.Current?.SourceId, music = view?.Music?.clip?.name, musicStarts = view?.MusicStarts,
                rawPlayers = UnityEngine.Object.FindObjectsByType<PlayerController>().Length, runningPlayers = UnityEngine.Object.FindObjectsByType<PlayerController>().Count(p => p.IsRunning), scenes = Enumerable.Range(0, UnityEngine.SceneManagement.SceneManager.sceneCount).Select(i => UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).path).ToArray() };
        }
        private static void Verify(WindwardFlowModule flow)
        {
            if (!ReferenceEquals(_framework, GameLauncher.CurrentLifetime) || flow.RunId != _run) throw new InvalidOperationException("Framework/run owner changed across chapter transaction.");
            if (_runningPlayers > 1) throw new InvalidOperationException("Multiple running player owners.");
            if (flow.Active != null && (flow.Active.DeathImpulses > 0 || flow.Active.CompletedRecoveries > 0)) throw new InvalidOperationException("Unexpected death/recovery in local chapter case.");
        }
        private static void Tick()
        {
            if (string.IsNullOrEmpty(SessionState.GetString(Key, ""))) return;
            try
            {
                if (SessionState.GetBool(Key + ".Stopping", false))
                {
                    if (EditorApplication.isPlayingOrWillChangePlaymode || EmberLevelTrialSession.Active || WindwardLevelAuthoringAdapter.Instance.IsCleaning) return;
                    File.WriteAllText(Output + Theme + "-cleanup.json", Newtonsoft.Json.JsonConvert.SerializeObject(new { theme = Theme, playing = false, trial = false, cleaning = false }));
                    var selection = JsonUtility.FromJson<Selection>(SessionState.GetString(Key + ".Selection", "")); int next = int.Parse(SessionState.GetString(Key, "0")) + 1;
                    if (next == selection.themes.Length) { File.WriteAllText(Output + "complete.json", JsonUtility.ToJson(selection)); SessionState.EraseString(Key); return; }
                    SessionState.SetString(Key, next.ToString()); Begin(); return;
                }
                if (!EditorApplication.isPlaying) return; Pacing();
                if (!_observing && !WindwardLevelAuthoringAdapter.Instance.TrialReady) { if (_waiting < 0) _waiting = EditorApplication.timeSinceStartup; if (EditorApplication.timeSinceStartup - _waiting > 75) throw new TimeoutException(EmberLevelTrialSession.Status); return; }
                var flow = WindwardFlowModule.Instance;
                if (!_observing)
                {
                    _observing = true; _at = EditorApplication.timeSinceStartup; _sampleAt = 0; _run = flow.RunId; _framework = GameLauncher.CurrentLifetime; _sourcePlayer = PlayerModule.Instance.Controller.GetEntityId().ToString();
                    _target = Theme == "Summit" ? flow.Level : flow.Level.Next; _sourceScenes = Enumerable.Range(0, UnityEngine.SceneManagement.SceneManager.sceneCount).Select(i => UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).path).Where(p => p.StartsWith(Root + "/" + Theme + "/", StringComparison.Ordinal)).ToArray(); BindInput(); Phase("warmup");
                }
                var all = UnityEngine.Object.FindObjectsByType<PlayerController>(); _runningPlayers = Math.Max(_runningPlayers, all.Count(p => p.IsRunning)); _rawPlayers = Math.Max(_rawPlayers, all.Length); Verify(flow);
                if (EditorApplication.timeSinceStartup >= _sampleAt) { _sampleAt = EditorApplication.timeSinceStartup + .05; Frames.Add(Sample()); }
                if (_error != null) throw new InvalidOperationException(_error); if (EditorApplication.timeSinceStartup - _at > 70) throw new TimeoutException(_phase);
                double t = Time.realtimeSinceStartupAsDouble - _phaseAt; var keys = Array.Empty<InputKey>();
                if (_phase == "warmup" && t > .6) { _before = flow.ReadProgressSnapshot().Progress.Copy(); Phase("exit-input"); }
                else if (_phase == "exit-input")
                {
                    if (flow.IsTransitioning) { Phase("transfer-wait"); }
                    else { keys = new[] { InputKey.D }; if (t > 10) throw new TimeoutException("Real chapter exit was not accepted."); }
                }
                else if (_phase == "transfer-wait")
                {
                    if (Theme == "Summit")
                    {
                        if (flow.EndingCommitted && flow.EndingPageReady) { _completion = flow.ReadEndingSnapshot().lastCompleted.Copy(); Phase("continue-wait"); Continue(flow, true).Forget(); }
                    }
                    else if (!flow.IsTransitioning && flow.Level == _target && PlayerModule.Instance.Controller?.IsRunning == true)
                    {
                        BindInput(); _targetPlayer = _player.GetEntityId().ToString(); var after = flow.ReadProgressSnapshot().Progress;
                        if (!_before.collectedPickupIds.OrderBy(x => x).SequenceEqual(after.collectedPickupIds.OrderBy(x => x)) || after.deaths != _before.deaths || after.challengeSeconds < _before.challengeSeconds) throw new InvalidOperationException("Committed progress did not carry across chapter.");
                        var paths = Enumerable.Range(0, UnityEngine.SceneManagement.SceneManager.sceneCount).Select(i => UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).path).ToArray(); if (_sourceScenes.Any(paths.Contains)) throw new InvalidOperationException("Source chapter contents/host leaked.");
                        var owner = UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>(); var view = UnityEngine.Object.FindAnyObjectByType<WindwardRoomPresentation>();
                        if (owner.CurrentRoom != _target.RoomTrial.startRoom || view.Current?.Camera != EmberCameraManager.Instance.ActiveCamera || view.MusicStarts != 1) throw new InvalidOperationException("Target room/camera/music owner mismatch.");
                        Phase("continue-wait"); Continue(flow, false).Forget();
                    }
                    if (t > 25) throw new TimeoutException("Chapter transaction did not settle.");
                }
                else if (_phase == "continue-wait" && _continued)
                {
                    if (Theme == "Summit")
                    {
                        if (flow.EndingCommitted && flow.EndingPageReady)
                        { var end = flow.ReadEndingSnapshot(); if (end.lastCompleted.runId != _run || end.completedRunId != _run || end.lastCompleted.deaths != _completion.deaths || end.lastCompleted.challengeSeconds != _completion.challengeSeconds) throw new InvalidOperationException("Completed continue duplicated/replaced the completion."); Finish(true, null); return; }
                    }
                    else if (!flow.IsTransitioning && PlayerModule.Instance.Controller?.IsRunning == true)
                    { var owner = UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>(); if (owner.CurrentRoom != _target.RoomTrial.startRoom || flow.Level != _target) throw new InvalidOperationException("Continue target mismatch."); Finish(true, null); return; }
                }
                if (_keyboard != null && _keyboard.added) InputSystem.QueueStateEvent(_keyboard, new KeyboardState(keys));
            }
            catch (Exception error) { Finish(false, error.ToString()); }
        }
        private static async UniTaskVoid Continue(WindwardFlowModule flow, bool ending)
        {
            if (_reloadRequested) return; _reloadRequested = true; int generation = _generation;
            try
            {
                ReleaseInput(); if (ending ? !await flow.LeaveEndingAsync() : !await flow.RequestReturnAsync()) throw new InvalidOperationException(flow.LastError);
                if (!EditorApplication.isPlaying || generation != _generation) return;
                if (!await flow.ContinueAsync(_target)) throw new InvalidOperationException(flow.LastError); _continued = true;
            }
            catch (Exception error) { if (EditorApplication.isPlaying && generation == _generation) _error = error.ToString(); }
        }
        private static void Finish(bool passed, string error)
        {
            if (SessionState.GetBool(Key + ".Stopping", false)) return;
            try { File.WriteAllText(Output + Theme + ".json", Newtonsoft.Json.JsonConvert.SerializeObject(new { id = "Chapter-" + Theme, passed, error, phase = _phase, run = _run, sourcePlayer = _sourcePlayer, targetPlayer = _targetPlayer, maxRunningPlayers = _runningPlayers, maxPlayerObjects = _rawPlayers, initialProgress = _before, terminal = Sample(), frames = Frames, scope = "Legal local exit approach; chapter lifecycle and save/continue only; no full chapter traversal or formal adoption" }, Newtonsoft.Json.Formatting.Indented)); }
            finally
            {
                ReleaseInput(); if (SessionState.GetBool(Key + ".Pacing", false))
                { Application.runInBackground = SessionState.GetBool(Key + ".Background", false); Application.targetFrameRate = SessionState.GetInt(Key + ".Fps", -1); InputSystem.settings.backgroundBehavior = (InputSettings.BackgroundBehavior)SessionState.GetInt(Key + ".InputBackground", 0); InputSystem.settings.editorInputBehaviorInPlayMode = (InputSettings.EditorInputBehaviorInPlayMode)SessionState.GetInt(Key + ".EditorInput", 0); SessionState.EraseBool(Key + ".Pacing"); }
                SessionState.SetBool(Key + ".Stopping", true); EmberLevelTrialSession.Stop();
            }
        }
    }
}
