using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.LevelAuthoring.Editor;
using Game.Entity;
using Game.Player;
using Game.Player.Editor;
using Game.WindwardPlayer;
using Game.WindwardStickers;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Game.WindwardFlow.Editor
{
    /// <summary>仅显式启动已授权的森林入口验收；通过正式试玩/输入/保存继续，不写运行位置或玩法参数。</summary>
    [InitializeOnLoad]
    public static class WindwardForestEntranceAcceptance
    {
        private const string Key = "Windward.ForestEntrance.Tests";
        private static readonly string[] States = { "FirstStep_Single_Locked", "FirstStep_Single_Ready", "FirstStep_Single_Spent", "BrokenRoad_Single_Locked", "BrokenRoad_Single_Ready", "BrokenRoad_Single_Spent" };
        private static readonly string[] Allowed = States.Concat(new[] { "Pair", "FirstStep-Death", "BrokenRoad-Death", "FirstStep-Checkpoint", "BrokenRoad-Checkpoint", "Platform-35", "Platform-41", "Platform-48", "Pickup", "FirstStep-Route", "BrokenRoad-Route", "Cancel" }).ToArray();
        private static readonly List<object> Frames = new(), PlatformEvents = new();
        private static readonly List<(CollapsingPlatform2D platform, Action<CollapsingPlatformPhase> callback)> Subscriptions = new();
        private static readonly Dictionary<string, HashSet<CollapsingPlatformPhase>> PlatformStates = new();
        private static readonly Dictionary<string, int> PlatformCycles = new();
        private static Keyboard _keyboard;
        private static InputActionAsset _actions;
        private static InputDevice[] _previousDevices;
        private static bool _observing, _reloadDone, _duplicateRejected, _recovered;
        private static string _reloadError, _phase, _failure, _initialPlayer, _initialRun, _storage;
        private static double _at, _phaseAt, _sampleAt;
        private static int _generated, _crossings, _recoveries, _loads, _unloads, _mismatch, _maxPlayers, _step;
        private static WindwardRoomChapterParticipant _chapter;
        private static WindwardRoomPresentation _presentation;
        static WindwardForestEntranceAcceptance() => EditorApplication.update += Tick;
        [Serializable] private sealed class CaseList { public string[] cases; }
        private static string[] Cases => JsonUtility.FromJson<CaseList>(SessionState.GetString(Key + ".Cases", "{}"))?.cases;
        private static string Output => SessionState.GetString(Key + ".Output", "");
        public static string Start(string[] cases)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EmberLevelTrialSession.Active || !string.IsNullOrEmpty(SessionState.GetString(Key, ""))) throw new InvalidOperationException("已有试玩或验收。");
            if (cases == null || cases.Length == 0 || cases.Any(c => !Allowed.Contains(c))) throw new ArgumentException("需显式选择已声明用例。");
            string output = WindwardForestEntranceBuilder.Evidence + "/editor-" + Guid.NewGuid().ToString("N") + "/";
            Directory.CreateDirectory(output); SessionState.SetString(Key + ".Output", output); SessionState.SetString(Key + ".Cases", JsonUtility.ToJson(new CaseList { cases = cases }));
            SessionState.SetString(Key, "0");
            try { Begin(cases[0]); }
            catch (Exception error) { File.WriteAllText(output + "start-failure.json", Newtonsoft.Json.JsonConvert.SerializeObject(new { name = cases[0], failure = error.ToString(), playStarted = false }, Newtonsoft.Json.Formatting.Indented)); SessionState.EraseString(Key); throw; }
            return output;
        }
        private static void Begin(string name)
        {
            _observing = _reloadDone = _duplicateRejected = _recovered = false; _failure = _reloadError = null; _step = 0;
            SessionState.SetBool(Key + ".Stopping", false); SessionState.SetString(Key + ".Since", EditorApplication.timeSinceStartup.ToString("R", System.Globalization.CultureInfo.InvariantCulture));
            string label = States.Contains(name) ? name : name == "Pair" || name == "Cancel" ? "FirstStep_Adjacent_Ready" : name.StartsWith("FirstStep-") ? "FirstStep_Single_Ready" : "BrokenRoad_Single_Ready";
            var level = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardForestEntranceBuilder.Root + "/" + label + "_Level.asset"));
            var descriptor = WindwardLevelAuthoringAdapter.Instance.Discover().Single(d => d.configuration == level);
            Vector2 point = name switch { "FirstStep-Death" => new Vector2(16.25f,2.66f), "BrokenRoad-Death" => new Vector2(22.5f,2.66f),
                "Platform-35" => new Vector2(35,3.66f), "Platform-41" => new Vector2(41.5f,5.66f), "Platform-48" => new Vector2(48.5f,2.66f),
                "Pickup" => new Vector2(51.5f,12.66f), "FirstStep-Route" => new Vector2(-18.25f,-6.34f), _ => level.PlayerConfig.Spawn };
            if (name.EndsWith("Checkpoint")) EmberLevelTrialSession.Start(descriptor, EmberLevelStartMode.Checkpoint, Vector2.zero, ExpectedCheckpoint(name));
            else EmberLevelTrialSession.Start(descriptor, EmberLevelStartMode.Position, point);
        }
        private static void RestrictInput()
        {
            if (_keyboard != null) return;
            _actions = Game.Input.GameInputModule.Instance.Service.GetChannel("gameplay").GetAction("Direction").actionMap.asset;
            _previousDevices = _actions.devices?.ToArray(); _keyboard = InputSystem.AddDevice<Keyboard>("ForestEntranceInput"); _actions.devices = new InputDevice[] { _keyboard };
        }
        private static void ReleaseInput()
        {
            if (_actions != null) _actions.devices = _previousDevices == null ? null : new UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>(_previousDevices);
            if (_keyboard != null && _keyboard.added) InputSystem.RemoveDevice(_keyboard);
            _keyboard = null; _actions = null; _previousDevices = null;
        }
        private static void ReleasePlatforms()
        { foreach (var sub in Subscriptions) if (sub.platform != null) sub.platform.PhaseChanged -= sub.callback; Subscriptions.Clear(); }
        private static void ObservePlatforms()
        {
            ReleasePlatforms(); PlatformStates.Clear(); PlatformEvents.Clear(); PlatformCycles.Clear();
            foreach (var platform in UnityEngine.Object.FindObjectsByType<CollapsingPlatform2D>())
            {
                string id = platform.StableId; PlatformStates[id] = new HashSet<CollapsingPlatformPhase> { platform.Phase };
                PlatformCycles[id] = 0;
                Action<CollapsingPlatformPhase> callback = phase => {
                    PlatformStates[id].Add(phase); int cycle = PlatformCycles[id];
                    if (cycle < 4) {
                        if (phase == CollapsingPlatformPhase.Counting) cycle = 1;
                        else if (phase == CollapsingPlatformPhase.Hidden && cycle == 1) cycle = 2;
                        else if (phase == CollapsingPlatformPhase.WaitingForClearance && cycle == 2) cycle = 3;
                        else if (phase == CollapsingPlatformPhase.Ready && cycle == 3) cycle = 4;
                        PlatformCycles[id] = cycle;
                    }
                    PlatformEvents.Add(new { elapsed = EditorApplication.timeSinceStartup - _at, id, phase = phase.ToString(), cycle }); };
                platform.PhaseChanged += callback; Subscriptions.Add((platform, callback));
            }
        }
        private static void Phase(string phase, double now) { _phase = phase; _phaseAt = now; }
        private static string ExpectedCamera(string room) => room == "wwr-forest-0af5b60b7abb823f" ? "forest/6271823672192556911/" : "forest/518576824/";
        private static string ExpectedCheckpoint(string name) => name.StartsWith("FirstStep") ? "forest/6271823672192556911/6271823670815076622/checkpoint-9025530827235013759" : "forest/427226069/checkpoint-9025530827235013759";
        private static void Tick()
        {
            string cursor = SessionState.GetString(Key, ""); if (string.IsNullOrEmpty(cursor)) return;
            int index = int.Parse(cursor); string name = Cases[index]; double now = EditorApplication.timeSinceStartup;
            try
            {
                if (SessionState.GetBool(Key + ".Stopping", false))
                {
                    if (EditorApplication.isPlayingOrWillChangePlaymode || EmberLevelTrialSession.Active || WindwardLevelAuthoringAdapter.Instance.IsCleaning) return;
                    File.WriteAllText(Output + name + "-cleanup.json", Newtonsoft.Json.JsonConvert.SerializeObject(new { play = false, trial = false, cleaning = false, EmberLevelTrialSession.LastError,
                        scenes = Enumerable.Range(0, UnityEngine.SceneManagement.SceneManager.sceneCount).Select(i => { var s = UnityEngine.SceneManagement.SceneManager.GetSceneAt(i); return new { s.path, s.isDirty }; }).ToArray() }, Newtonsoft.Json.Formatting.Indented));
                    if (++index == Cases.Length) { File.WriteAllText(Output + "complete.json", JsonUtility.ToJson(new CaseList { cases = Cases })); SessionState.EraseString(Key); return; }
                    SessionState.SetString(Key, index.ToString()); Begin(Cases[index]); return;
                }
                if (name == "Cancel" && EditorApplication.isPlaying && UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>() != null && !WindwardLevelAuthoringAdapter.Instance.TrialReady)
                { File.WriteAllText(Output + name + ".json", "{\"cancelBeforeReady\":true}"); Stop(); return; }
                if (!WindwardLevelAuthoringAdapter.Instance.TrialReady)
                {
                    double since = double.Parse(SessionState.GetString(Key + ".Since", "0"), System.Globalization.CultureInfo.InvariantCulture);
                    if (now - since > 55) throw new TimeoutException("正式入口超时：" + EmberLevelTrialSession.Status); return;
                }
                var flow = WindwardFlowModule.Instance; var player = PlayerModule.Instance.Controller; var life = flow.Active; var flag = player.GetComponent<WindwardFlagActor>().Session;
                var p = player.Context.Motor.Position; bool ground = player.Context.JumpWindow.HasGroundSupport;
                if (!_observing)
                {
                    _observing = true; _at = now; _sampleAt = 0; Frames.Clear(); RestrictInput(); ObservePlatforms();
                    _generated = _crossings = _recoveries = _loads = _unloads = _mismatch = _maxPlayers = 0;
                    _initialPlayer = player.GetEntityId().ToString(); _initialRun = flow.RunId; _storage = PlayerDevelopmentEnvironment.StorageRoot;
                    _chapter = UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>(); _presentation = UnityEngine.Object.FindAnyObjectByType<WindwardRoomPresentation>();
                    Phase(States.Contains(name) ? "ability" : name == "Pair" ? "forward" : name.EndsWith("Death") ? "fall" : name.EndsWith("Checkpoint") ? "checkpoint" : name.StartsWith("Platform-") ? "platform" : name == "Pickup" ? "pickup" : "route-ground", now);
                }
                if (_chapter == null) _chapter = UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();
                if (_presentation == null) _presentation = UnityEngine.Object.FindAnyObjectByType<WindwardRoomPresentation>();
                _generated = Math.Max(_generated, flag.GeneratedCount); _crossings = Math.Max(_crossings, _chapter.Crossings); _recoveries = Math.Max(_recoveries, life.CompletedRecoveries);
                _loads = Math.Max(_loads, _chapter.LoadCount); _unloads = Math.Max(_unloads, _chapter.UnloadCount);
                if (now >= _sampleAt)
                {
                    _sampleAt = now + .025; int players = UnityEngine.Object.FindObjectsByType<PlayerController>().Length; _maxPlayers = Math.Max(_maxPlayers, players);
                    if (!life.IsDying && !life.IsRebirthing && (_presentation.Current == null || !_presentation.Current.SourceId.StartsWith(ExpectedCamera(_chapter.CurrentRoom), StringComparison.Ordinal))) _mismatch++;
                    Frames.Add(new { elapsed = now - _at, phase = _phase, step = _step, x = p.x, y = p.y, vx = player.Context.Motor.Velocity.x, vy = player.Context.Motor.Velocity.y,
                        room = _chapter.CurrentRoom, checkpointRoom = _chapter.CheckpointRoom, loaded = _chapter.LoadedRoomIds, _chapter.Crossings, _chapter.LoadCount, _chapter.UnloadCount, error = _chapter.LastError,
                        camera = _presentation.Current?.SourceId, _presentation.MusicStarts, player = player.GetEntityId().ToString(), players, run = flow.RunId, checkpoint = life.Recovery.Checkpoint?.CheckpointId,
                        life.IsDying, life.IsRebirthing, life.CompletedRecoveries, health = player.Context.Health.Current, ground, flag.WaveUnlocked, flag.RemainingUses, flag.CanWave, flag.GeneratedCount,
                        platforms = UnityEngine.Object.FindObjectsByType<CollapsingPlatform2D>().Select(c => new { c.StableId, phase = c.Phase.ToString() }).ToArray() });
                }
                if (_chapter.LastError != null) throw new InvalidOperationException(_chapter.LastError);
                var keys = Array.Empty<UnityEngine.InputSystem.Key>(); double t = now - _phaseAt;
                if (_phase == "ability")
                {
                    if (t > .15 && t < .3) keys = new[] { UnityEngine.InputSystem.Key.J };
                    if (t > 2.2) { var room = flow.Level.RoomTrial.graph.Room(flow.Level.RoomTrial.startRoom); Finish(name, flag.WaveUnlocked == !name.EndsWith("Locked") && (_generated > 0) == name.EndsWith("Ready") && ground && room.ConnectionBoundary.Contains(p) && _chapter.LoadedRoomIds.Length == (name.StartsWith("FirstStep") ? 1 : 2)); return; }
                }
                else if (_phase == "forward") { keys = new[] { UnityEngine.InputSystem.Key.D }; if (p.x >= 23.3f) Phase("settle-target", now); }
                else if (_phase == "settle-target") { if (t > .8) Phase("back", now); }
                else if (_phase == "back") { keys = new[] { UnityEngine.InputSystem.Key.A }; if (p.x <= 17.5f) Phase("settle-source", now); }
                else if (_phase == "settle-source") { if (t > .8) { Finish(name, _crossings >= 2 && _loads == 2); return; } }
                else if (_phase == "fall")
                {
                    if (t < .25) { } // 让原触发区先激活检查点。
                    else if (name.StartsWith("FirstStep")) { if (p.x > 10.5f) keys = new[] { UnityEngine.InputSystem.Key.A }; }
                    else if (p.x < 30.5f) keys = new[] { UnityEngine.InputSystem.Key.D };
                    if (life.IsDying) Phase("recover", now);
                }
                else if (_phase == "recover")
                { if (life.CompletedRecoveries > 0 && !life.IsDying && !life.IsRebirthing && ground) { _recovered = true; ReleaseInput(); ReleasePlatforms(); Phase("reload", now); Reload(flow.Level).Forget(); return; } }
                else if (_phase == "platform")
                {
                    string prefix = name == "Platform-35" ? "forest/510565179/" : name == "Platform-41" ? "forest/1517040715414756448/" : "forest/1550652704/";
                    if (PlatformCycles.Single(pair => pair.Key.StartsWith(prefix, StringComparison.Ordinal)).Value == 4) { Finish(name, true); return; }
                }
                else if (_phase == "checkpoint")
                { if (t > .6 && ground && life.Recovery.Checkpoint?.CheckpointId == ExpectedCheckpoint(name)) { ReleaseInput(); ReleasePlatforms(); Phase("reload", now); Reload(flow.Level).Forget(); return; } }
                else if (_phase == "pickup")
                {
                    if (t < .25) keys = new[] { UnityEngine.InputSystem.Key.D, UnityEngine.InputSystem.Key.Space };
                    var pickup = UnityEngine.Object.FindAnyObjectByType<WindwardStickerPickup>();
                    if (pickup != null && pickup.Collected && pickup.LastSaveSucceeded && !pickup.Saving)
                    { _duplicateRejected = !pickup.TryCollect(life) && pickup.Commits == 1; ReleaseInput(); ReleasePlatforms(); Phase("reload", now); Reload(flow.Level).Forget(); return; }
                }
                else if (_phase == "reload") { if (_reloadError != null) throw new InvalidOperationException(_reloadError); if (_reloadDone) { RestrictInput(); Phase("after-reload", now); } }
                else if (_phase == "after-reload")
                {
                    if (name != "Pickup" && t < .1) keys = new[] { name == "FirstStep-Checkpoint" ? UnityEngine.InputSystem.Key.A : UnityEngine.InputSystem.Key.D };
                    if (t > .7)
                    {
                        bool passed = (_recovered || name.EndsWith("Checkpoint") && life.Recovery.Checkpoint?.CheckpointId == ExpectedCheckpoint(name)) && ground && flow.RunId == _initialRun;
                        if (name == "Pickup") { var pickup = UnityEngine.Object.FindAnyObjectByType<WindwardStickerPickup>(); var progress = flow.ReadProgressSnapshot().Progress; passed = pickup != null && pickup.Ready && pickup.Collected && pickup.Commits == 0 && _duplicateRejected && progress.collectedPickupIds.Count(id => id == "forest-sticker-4") == 1 && progress.bag.Count(item => item.instanceId == "pickup:forest-sticker-4") == 1 && flow.RunId == _initialRun; }
                        Finish(name, passed); return;
                    }
                }
                else if (_phase.StartsWith("route-"))
                {
                    // 只描述输入目标；飞行完全交给原跳跃/挥旗动作和实际碰撞。
                    bool first = name.StartsWith("FirstStep"); float[] takeoff = first ? new[] { -16f, -8.25f, 2.5f } : new[] { 27f, 35f, 41.5f, 48.5f };
                    float[] waveAt = first ? new[] { -12.7f, -3.8f, 6.8f } : new[] { 30.4f, 37.5f, 44f, 52f };
                    float[] target = first ? new[] { -9.25f, 1.5f, 14.5f } : new[] { 35f, 41.5f, 48.5f, 57f };
                    if (_step >= target.Length) { if (p.x < (first ? 17.5f : 57f)) keys = new[] { UnityEngine.InputSystem.Key.D }; else if (ground) { Finish(name, _generated >= (first ? 3 : 1)); return; } }
                    else if (_phase == "route-ground")
                    { if (p.x < takeoff[_step]) keys = new[] { UnityEngine.InputSystem.Key.D }; if (p.x >= takeoff[_step] && ground && flag.CanWave && t > .12) Phase("route-jump", now); }
                    else if (_phase == "route-jump") { keys = new[] { UnityEngine.InputSystem.Key.D, UnityEngine.InputSystem.Key.Space }; if (p.x >= waveAt[_step] && !ground) Phase("route-wave", now); }
                    else if (_phase == "route-wave")
                    { keys = t < .1 ? new[] { UnityEngine.InputSystem.Key.A, UnityEngine.InputSystem.Key.J, UnityEngine.InputSystem.Key.Space } : new[] { UnityEngine.InputSystem.Key.D, UnityEngine.InputSystem.Key.Space }; if (t > .4) Phase("route-fly", now); }
                    else if (_phase == "route-fly")
                    { keys = p.x < target[_step] ? new[] { UnityEngine.InputSystem.Key.D, UnityEngine.InputSystem.Key.Space } : new[] { UnityEngine.InputSystem.Key.Space }; if (ground && p.x >= target[_step] - .5f) { _step++; Phase("route-ground", now); } }
                    if (life.IsDying || p.y < -16 || p.x > 60) throw new InvalidOperationException("连续路线尝试未完成，保留原危险区/越界轨迹。");
                }
                if (now - _at > (name.EndsWith("Route") ? 35 : name.EndsWith("Death") || name == "Pickup" ? 35 : name.StartsWith("Platform-") ? 12 : 15)) throw new TimeoutException(name + " / " + _phase);
                if (_keyboard != null) InputSystem.QueueStateEvent(_keyboard, new KeyboardState(keys));
            }
            catch (Exception error) { _failure = error.ToString(); Finish(name, false); }
        }
        private static async UniTaskVoid Reload(WindwardLevel level)
        {
            try { var flow = WindwardFlowModule.Instance; if (!await flow.RequestReturnAsync()) throw new InvalidOperationException(flow.LastError); if (!await flow.ContinueAsync(level)) throw new InvalidOperationException(flow.LastError); _chapter = null; _presentation = null; _reloadDone = true; }
            catch (Exception error) { _reloadError = error.ToString(); }
        }
        private static void Finish(string name, bool passed)
        {
            passed &= _mismatch == 0 && _maxPlayers == 1;
            File.WriteAllText(Output + name + ".json", Newtonsoft.Json.JsonConvert.SerializeObject(new { scope = "Authorized forest entrance pair; real input and formal lifecycle", name, passed, failure = _failure ?? (passed ? null : "Assertions failed: " + _phase), phase = _phase,
                initialPlayer = _initialPlayer, initialRun = _initialRun, storage = _storage, generated = _generated, crossings = _crossings, recoveries = _recoveries, loads = _loads, unloads = _unloads, cameraMismatchSamples = _mismatch, maxPlayers = _maxPlayers, duplicateRejected = _duplicateRejected, platformEvents = PlatformEvents.ToArray(), frames = Frames.ToArray() }, Newtonsoft.Json.Formatting.Indented));
            Stop();
        }
        private static void Stop() { ReleaseInput(); ReleasePlatforms(); _observing = false; SessionState.SetBool(Key + ".Stopping", true); EmberLevelTrialSession.Stop(); }
    }
}
