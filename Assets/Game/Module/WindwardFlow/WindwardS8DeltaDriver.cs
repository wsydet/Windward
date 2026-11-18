#if DEVELOPMENT_BUILD || UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Game.Input;
using Game.Player;
using Game.WindwardPlayer;
using Game.WindwardStickers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

namespace Game.WindwardFlow
{
    /// <summary>Explicit development-player delta driver. Public APIs and virtual keyboard only; no scene/physics edits.</summary>
    public sealed class WindwardS8DeltaDriver : MonoBehaviour
    {
        private string _root;
        private bool _busy;
        private float _checkAt;
        private Keyboard _keyboard;
        private PlayerPauseRequest _pause;
        private InputSettings.BackgroundBehavior _previousBackground;
        private bool _previousRunBackground;
        private readonly List<object> _trace = new();
        private readonly HashSet<AudioSource> _observedAudio = new();
        private readonly List<object> _audio = new();
        private UnityEngine.InputSystem.InputActionAsset _actions;
        private InputDevice[] _previousDevices;
        private bool _devicesRestricted;
        private bool _profiling;
        private bool _previousProfiler, _previousBinary;
        private string _previousProfilerPath;
        private bool _pacingOwned;
        private int _previousFrameRate, _previousVSync;
        public void Initialize(string root)
        {
            _root = root; _previousRunBackground = Application.runInBackground;
            _previousBackground = InputSystem.settings.backgroundBehavior;
            Application.runInBackground = true;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            _keyboard = InputSystem.AddDevice<Keyboard>("Windward S8 delta keyboard");
        }
        private void Update()
        {
            if (_root == null || _busy || Time.unscaledTime < _checkAt) return;
            _checkAt = Time.unscaledTime + .1f;
            string path = Path.Combine(_root, "delta-command.json");
            if (!File.Exists(path)) return;
            var command = JObject.Parse(File.ReadAllText(path));
            string id = (string)command["id"];
            if (string.IsNullOrEmpty(id) || id.Any(c => !char.IsLetterOrDigit(c) && c != '-'))
                throw new ArgumentException("Delta command ID must be a simple file name.");
            File.Move(path, Path.Combine(_root, id + ".command.json"));
            _busy = true; Run(command, id).Forget();
        }
        private async UniTaskVoid Run(JObject command, string id)
        {
            _trace.Clear(); _audio.Clear(); _observedAudio.Clear();
            string failure = null;
            try
            {
                var steps = (JArray)command["steps"];
                foreach (JObject step in steps)
                {
                    string action = (string)step["action"];
                    var flow = WindwardFlowModule.Instance;
                    switch (action)
                    {
                        case "frame-rate":
                            int rate = (int?)step["value"] ?? 60;
                            if (rate < 30 || rate > 240) throw new ArgumentException("Diagnostic frame rate must be 30..240.");
                            if (!_pacingOwned)
                            {
                                _previousFrameRate = Application.targetFrameRate; _previousVSync = QualitySettings.vSyncCount;
                                _pacingOwned = true;
                            }
                            QualitySettings.vSyncCount = 0; Application.targetFrameRate = rate;
                            break;
                        case "profile-start":
                            if (_profiling) throw new InvalidOperationException("Profiler already owned by this driver.");
                            _previousProfiler = UnityEngine.Profiling.Profiler.enabled;
                            _previousBinary = UnityEngine.Profiling.Profiler.enableBinaryLog;
                            _previousProfilerPath = UnityEngine.Profiling.Profiler.logFile;
                            UnityEngine.Profiling.Profiler.logFile = Path.Combine(_root, id + ".raw");
                            UnityEngine.Profiling.Profiler.enableBinaryLog = true;
                            UnityEngine.Profiling.Profiler.enabled = true;
                            _profiling = true;
                            break;
                        case "profile-stop": StopProfiler(); break;
                        case "start":
                            if (flow.Active != null || flow.RunId != null) throw new InvalidOperationException("Fresh isolated run required.");
                            var catalog = Resources.Load<WindwardMenuCatalog>("Config/WindwardFlow/MenuCatalog");
                            if (!await flow.StartNewAsync(catalog.First)) throw new InvalidOperationException(flow.LastError);
                            RestrictKeyboard();
                            break;
                        case "keys":
                            RestrictKeyboard();
                            var keys = ((JArray)step["keys"]).Select(k => (Key)Enum.Parse(typeof(Key), (string)k)).ToArray();
                            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(keys));
                            break;
                        case "pause":
                            if (_pause != null) throw new InvalidOperationException("Delta pause already held.");
                            flow.SetUserPaused(true); _pause = PlayerModule.Instance.Pause();
                            break;
                        case "resume":
                            _pause?.Dispose(); _pause = null; flow.SetUserPaused(false);
                            break;
                        case "edit-open":
                            if (!flow.Active.GetComponent<WindwardFlagEditor>().TryOpen()) throw new InvalidOperationException("Edit was not accepted.");
                            break;
                        case "edit-close":
                            if (!flow.Active.GetComponent<WindwardFlagEditor>().RequestClose()) throw new InvalidOperationException("Edit close was not accepted.");
                            break;
                        case "button":
                            var buttons = UnityEngine.Object.FindObjectsByType<Button>()
                                .Where(b => b.isActiveAndEnabled && b.interactable && b.name == (string)step["name"]).ToArray();
                            if (buttons.Length != 1) throw new InvalidOperationException("Button must resolve uniquely: " + (string)step["name"]);
                            buttons[0].onClick.Invoke();
                            break;
                        case "resolution":
                            Screen.SetResolution((int)step["width"], (int)step["height"], FullScreenMode.Windowed);
                            break;
                        case "reenter-level":
                            ReleaseKeyboard();
                            var recovery = flow.Active.Recovery;
                            if (!await recovery.RecoverAsync(PlayerModule.Instance, Ember.Core.GameLauncher.Instance.Fsm,
                                Game.Entity.WorldResetReason2D.Load)) throw new InvalidOperationException(recovery.LastError);
                            break;
                        case "reload-level":
                            ReleaseKeyboard();
                            var reloadLevel = flow.Level;
                            if (!await flow.RequestReturnAsync()) throw new InvalidOperationException(flow.LastError);
                            if (!await flow.ContinueAsync(reloadLevel)) throw new InvalidOperationException(flow.LastError);
                            break;
                        case "return":
                            ReleaseKeyboard();
                            if (!await flow.RequestReturnAsync()) throw new InvalidOperationException(flow.LastError);
                            break;
                        case "wait": break;
                        case "quit": Application.Quit(); return;
                        default: throw new ArgumentException("Unsupported delta action: " + action);
                    }
                    float duration = (float?)step["seconds"] ?? .1f;
                    if (duration < 0 || duration > 10) throw new ArgumentException("Delta step duration must be 0..10 seconds.");
                    double until = Time.realtimeSinceStartupAsDouble + duration;
                    do
                    {
                        await UniTask.NextFrame(this.GetCancellationTokenOnDestroy());
                        _trace.Add(new { action, label = (string)step["label"], sample = Snapshot((bool?)command["performanceOnly"] == true) });
                        if ((bool?)command["performanceOnly"] != true) ObserveAudio();
                    } while (Time.realtimeSinceStartupAsDouble < until);
                    if ((bool?)step["capture"] == true)
                        ScreenCapture.CaptureScreenshot(Path.Combine(_root, id + "-" + (string)step["label"] + ".png"));
                }
            }
            catch (Exception error) { failure = error.ToString(); }
            finally
            {
                StopProfiler();
                InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
                File.WriteAllText(Path.Combine(_root, id + ".result.json"), JsonConvert.SerializeObject(new
                { driverCompleted = failure == null, failure, trace = _trace, audio = _audio }, Formatting.Indented));
                _busy = false;
            }
        }
        private void RestrictKeyboard()
        {
            if (_devicesRestricted) return;
            _actions = GameInputModule.Instance.Service.GetChannel("gameplay").GetAction("Direction").actionMap.asset;
            _previousDevices = _actions.devices.HasValue ? _actions.devices.Value.ToArray() : null;
            _actions.devices = new InputDevice[] { _keyboard }; _devicesRestricted = true;
        }
        private void ReleaseKeyboard()
        {
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
            if (_devicesRestricted && _actions != null) _actions.devices = _previousDevices == null
                ? (UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>?)null
                : new UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>(_previousDevices);
            _actions = null; _devicesRestricted = false;
        }
        private object Snapshot(bool performanceOnly = false)
        {
            var flow = WindwardFlowModule.Instance; var player = flow.Active?.GetComponent<PlayerController>();
            var context = player?.Context; var move = player?.GetComponent<WindwardMovementPresentation>();
            if (performanceOnly)
            {
                var chapter = UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();
                return new { time = Time.realtimeSinceStartupAsDouble, frame = Time.frameCount, dt = Time.unscaledDeltaTime * 1000,
                    x = player?.transform.position.x, y = player?.transform.position.y, ground = context?.JumpWindow.HasGroundSupport,
                    error = flow.LastError, roomError = chapter?.LastError, room = chapter?.CurrentRoom,
                    crossings = chapter?.Crossings, loads = chapter?.LoadCount, priority = Application.backgroundLoadingPriority.ToString() };
            }
            var wind = player?.GetComponent<WindwardFlagActor>()?.Session;
            var fields = UnityEngine.Object.FindObjectsByType<WindwardFieldPresentation>();
            var rooms = UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();
            return new { time = Time.realtimeSinceStartupAsDouble, gameTime = Time.time, scale = Time.timeScale,
                flow.RunId, level = flow.Level?.LevelId, error = flow.LastError, phase = flow.Clock.Phase.ToString(),
                state = player?.CurrentStateId, x = player?.transform.position.x, y = player?.transform.position.y,
                vx = context?.Motor.Velocity.x, vy = context?.Motor.Velocity.y, ground = context?.JumpWindow.HasGroundSupport,
                jumpPress = context?.Input.JumpPressVersion, ordinary = context?.VerticalMotion.OrdinaryActive,
                jump = move?.JumpSounds, land = move?.LandSounds, step = move?.StepSounds, dust = move?.DustBursts,
                generated = wind?.GeneratedCount, flagSound = wind?.SoundCount, fields = fields.Length,
                waveUnlocked = wind?.WaveUnlocked, waveUses = wind?.RemainingUses,
                room = rooms?.CurrentRoom, roomContent = rooms?.LoadedRoomIds, roomError = rooms?.LastError,
                playerIdentity = player == null ? null : player.GetEntityId().ToString(),
                playerCount = UnityEngine.Object.FindObjectsByType<PlayerController>().Length,
                loadedScenes = Enumerable.Range(0, UnityEngine.SceneManagement.SceneManager.sceneCount)
                    .Select(i => UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).path).ToArray(),
                emitted = fields.Sum(f => f.Emitted), streaks = fields.Sum(f => f.LiveStreaks),
                dustLive = UnityEngine.Object.FindObjectsByType<WindwardTransientSprite>().Length,
                fieldAudio = fields.Sum(f => f.GetComponentsInChildren<AudioSource>(true).Length),
                deaths = flow.Clock.Deaths, seconds = flow.Clock.Seconds,
                width = Screen.width, height = Screen.height,
                buildScenes = Enumerable.Range(0, UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings)
                    .Select(UnityEngine.SceneManagement.SceneUtility.GetScenePathByBuildIndex).ToArray(),
                texts = Resources.FindObjectsOfTypeAll<TMPro.TMP_Text>().Where(t => t.gameObject.scene.IsValid() && t.isActiveAndEnabled)
                    .Select(t => new { t.name, t.text, font = t.font?.name, missing = t.textInfo.characterInfo
                        .Take(t.textInfo.characterCount).Count(c => c.character != '\n' && c.character != '\r' && c.character == '\u25a1') }).ToArray() };
        }
        private void ObserveAudio()
        {
            foreach (var source in UnityEngine.Object.FindObjectsByType<AudioSource>())
                if (source.isPlaying && source.clip != null && _observedAudio.Add(source))
                    _audio.Add(new { time = Time.realtimeSinceStartupAsDouble, clip = source.clip.name, source.volume,
                        source.loop, source.spatialBlend, mixer = source.outputAudioMixerGroup?.name });
        }
        private void OnDestroy()
        {
            StopProfiler();
            if (_pacingOwned) { QualitySettings.vSyncCount = _previousVSync; Application.targetFrameRate = _previousFrameRate; }
            _pause?.Dispose(); ReleaseKeyboard();
            if (_keyboard != null && _keyboard.added) InputSystem.RemoveDevice(_keyboard);
            InputSystem.settings.backgroundBehavior = _previousBackground;
            Application.runInBackground = _previousRunBackground;
        }
        private void StopProfiler()
        {
            if (!_profiling) return;
            UnityEngine.Profiling.Profiler.enabled = false;
            UnityEngine.Profiling.Profiler.enableBinaryLog = _previousBinary;
            UnityEngine.Profiling.Profiler.logFile = _previousProfilerPath;
            UnityEngine.Profiling.Profiler.enabled = _previousProfiler;
            _profiling = false;
        }
    }
}
#endif
