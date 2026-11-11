using System;
using System.Collections.Generic;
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

namespace Game.WindwardFlow.Editor
{
    /// <summary>显式启动的A/B增量验收；跨域只保留用例游标，不改变产品Tick或物理。</summary>
    [InitializeOnLoad]
    public static class WindwardRoomAcceptance
    {
        private const string Key = "Windward.RoomProduct.Acceptance";
        private const string DefaultEvidence = "docs/implementation/evidence/stage2-room-product-20261028/";
        private static string Evidence => SessionState.GetString(Key + ".Evidence", DefaultEvidence);
        private static readonly string[] Cases = { "A_Single_Locked", "A_Single_Ready", "A_Single_Spent", "B_Single_Locked", "B_Single_Ready", "B_Single_Spent", "A_Adjacent_Ready" };
        private static Keyboard _keyboard;
        private static InputActionAsset _actions;
        private static InputDevice[] _previous;
        private static double _at;
        private static readonly List<object> Frames = new();
        private static bool _observing, _stopping;
        static WindwardRoomAcceptance() => EditorApplication.update += Tick;
        public static void Start()
        {
            if (EmberLevelTrialSession.Active || EditorApplication.isPlayingOrWillChangePlaymode || !string.IsNullOrEmpty(SessionState.GetString(Key, "")))
                throw new InvalidOperationException("已有试玩或验收。");
            string path = DefaultEvidence + "arrival-" + Guid.NewGuid().ToString("N") + "/";
            Directory.CreateDirectory(path); SessionState.SetString(Key + ".Evidence", path);
            SessionState.SetInt(Key + ".First", 0);
            SessionState.SetString(Key, "0"); Begin(0);
        }
        public static void StartCancellation()
        {
            if (EmberLevelTrialSession.Active || EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("已有试玩。");
            string path = DefaultEvidence + "cancel-" + Guid.NewGuid().ToString("N") + "/";
            Directory.CreateDirectory(path); SessionState.SetString(Key + ".Evidence", path);
            SessionState.SetInt(Key + ".First", 6);
            SessionState.SetString(Key, "6"); Begin(6);
        }
        private static void Begin(int index)
        {
            SessionState.SetString(Key + ".Since", EditorApplication.timeSinceStartup.ToString("R", System.Globalization.CultureInfo.InvariantCulture));
            var level = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardRoomSampleBuilder.Root + "/" + Cases[index] + "_Level.asset"));
            WindwardRoomGraphWindow.Start(level);
        }
        private static void ReleaseInput()
        {
            if (_actions != null) _actions.devices = _previous == null ? null : new UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>(_previous);
            if (_keyboard != null && _keyboard.added) InputSystem.RemoveDevice(_keyboard);
            _keyboard = null; _actions = null; _previous = null;
        }
        private static void Tick()
        {
            var state = SessionState.GetString(Key, ""); if (string.IsNullOrEmpty(state)) return;
            int index = int.Parse(state); var now = EditorApplication.timeSinceStartup;
            try
            {
                if (_stopping || SessionState.GetBool(Key + ".Stopping", false))
                {
                    if (EditorApplication.isPlayingOrWillChangePlaymode || EmberLevelTrialSession.Active || WindwardLevelAuthoringAdapter.Instance.IsCleaning) return;
                    var clean = new { @case = Cases[index], play = false, trial = false, cleaning = false, EmberLevelTrialSession.LastError,
                        scenes = Enumerable.Range(0, UnityEngine.SceneManagement.SceneManager.sceneCount).Select(i => {
                            var s = UnityEngine.SceneManagement.SceneManager.GetSceneAt(i); return new { s.path, s.isDirty }; }).ToArray() };
                    File.WriteAllText(Evidence + Cases[index] + "-cleanup.json", Newtonsoft.Json.JsonConvert.SerializeObject(clean, Newtonsoft.Json.Formatting.Indented));
                    _stopping = false; SessionState.SetBool(Key + ".Stopping", false);
                    if (++index == Cases.Length)
                    {
                        SessionState.EraseString(Key);
                        int first = SessionState.GetInt(Key + ".First", 0);
                        File.WriteAllText(Evidence + "arrival-suite-complete.json", Newtonsoft.Json.JsonConvert.SerializeObject(new { firstCase = first, completed = Cases.Length - first }));
                        return;
                    }
                    SessionState.SetString(Key, index.ToString()); Begin(index); return;
                }
                bool ready = WindwardLevelAuthoringAdapter.Instance.TrialReady;
                // 最后一例在宿主准备、内容异步加载期间取消，验证迟到加载清理。
                if (index == 6 && EditorApplication.isPlaying && UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>() != null && !ready)
                {
                    File.WriteAllText(Evidence + "cancel-during-content-prepare.json", "{\"requestedBeforeTrialReady\":true}");
                    Stop(); return;
                }
                if (!ready)
                {
                    double since = double.Parse(SessionState.GetString(Key + ".Since", "0"), System.Globalization.CultureInfo.InvariantCulture);
                    if (now - since > 50) throw new TimeoutException("正式试玩准备超时：" + EmberLevelTrialSession.Status);
                    return;
                }
                var player = PlayerModule.Instance.Controller; var flag = player.GetComponent<WindwardFlagActor>().Session;
                if (!_observing)
                {
                    _observing = true; _at = now; Frames.Clear();
                    _actions = Game.Input.GameInputModule.Instance.Service.GetChannel("gameplay").GetAction("Direction").actionMap.asset;
                    _previous = _actions.devices?.ToArray(); _keyboard = InputSystem.AddDevice<Keyboard>("RoomArrivalProbe");
                    _actions.devices = new InputDevice[] { _keyboard };
                }
                var chapter = UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();
                Frames.Add(new { elapsed = now - _at, x = player.transform.position.x, y = player.transform.position.y,
                    flag.WaveUnlocked, flag.RemainingUses, flag.CanWave, flag.GeneratedCount, flag.InAction,
                    player = player.GetEntityId().ToString(), players = UnityEngine.Object.FindObjectsByType<PlayerController>().Length,
                    chapter.CurrentRoom, chapter.LoadedRoomIds, chapter.LastError, health = player.Context.Health.Current });
                InputSystem.QueueStateEvent(_keyboard, new KeyboardState(now - _at > .15 && now - _at < .3 ? new[] { KeyCode() } : Array.Empty<UnityEngine.InputSystem.Key>()));
                if (now - _at < 2.2) return;
                bool expectedUnlocked = index % 3 != 0, expectedGenerated = index % 3 == 1;
                var result = new { @case = Cases[index], scope = "Formal independent single-room arrival state and real Flag input", storage = PlayerDevelopmentEnvironment.StorageRoot,
                    passed = chapter.LoadedRoomIds.Length == 1 && chapter.LastError == null && flag.WaveUnlocked == expectedUnlocked && (flag.GeneratedCount > 0) == expectedGenerated,
                    frames = Frames.ToArray() };
                File.WriteAllText(Evidence + Cases[index] + ".json", Newtonsoft.Json.JsonConvert.SerializeObject(result, Newtonsoft.Json.Formatting.Indented));
                Stop();
            }
            catch (Exception error)
            {
                File.WriteAllText(Evidence + "arrival-suite-failure.json", Newtonsoft.Json.JsonConvert.SerializeObject(new { @case = Cases[index], error = error.ToString(), status = EmberLevelTrialSession.Status }));
                ReleaseInput(); SessionState.EraseString(Key); EmberLevelTrialSession.Stop();
            }
        }
        private static UnityEngine.InputSystem.Key KeyCode() => UnityEngine.InputSystem.Key.J;
        private static void Stop()
        {
            ReleaseInput(); _observing = false; _stopping = true; SessionState.SetBool(Key + ".Stopping", true);
            EmberLevelTrialSession.Stop();
        }
    }
}
