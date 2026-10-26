#if DEVELOPMENT_BUILD || UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using Ember.Core;
using Game.Module;
using Game.Player;
using Game.WindwardPlayer;
using Newtonsoft.Json;
using UnityEngine;

namespace Game.WindwardFlow
{
    /// <summary>Opt-in development player storage isolation, using the public pre-init storage contract.</summary>
    public static class WindwardS8PlayerDiagnostics
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Configure()
        {
            var args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, "-windward-s8-root");
            if (index < 0) return;
            if (index + 1 >= args.Length || !Path.IsPathFullyQualified(args[index + 1]))
                throw new ArgumentException("-windward-s8-root requires an absolute path.");
            string root = Path.GetFullPath(args[index + 1]);
            PlayerDataModule.Instance.UseDefaultConfigurationForNextInit(root);
            Ember.Basic.EmberDebug.Log("Windward.S8", "Isolated progress root: " + root);
            Directory.CreateDirectory(root);
            var host = new GameObject("Windward S8 observation");
            UnityEngine.Object.DontDestroyOnLoad(host);
            host.AddComponent<WindwardS8PlayerObservation>().Initialize(root);
            if (Array.IndexOf(args, "-windward-s8-driver") >= 0)
                host.AddComponent<WindwardS8DeltaDriver>().Initialize(root);
        }
    }

    /// <summary>Opt-in development evidence only; never sends gameplay or UI commands.</summary>
    public sealed class WindwardS8PlayerObservation : MonoBehaviour
    {
        private string _root;
        private float _next;
        public void Initialize(string root)
        {
            _root = root; Application.logMessageReceived += OnLog;
        }
        private void OnLog(string message, string stack, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert || type == LogType.Warning)
                File.AppendAllText(Path.Combine(_root, "runtime-messages.jsonl"), JsonConvert.SerializeObject(new
                { utc = DateTime.UtcNow, type = type.ToString(), message, stack }) + "\n");
        }
        private void LateUpdate()
        {
            if (Time.unscaledTime < _next) return;
            _next = Time.unscaledTime + 1;
            var flow = WindwardFlowModule.IsValid ? WindwardFlowModule.Instance : null;
            var player = flow?.Active?.GetComponent<PlayerController>();
            var movement = player?.GetComponent<WindwardMovementPresentation>();
            var flag = player?.GetComponent<WindwardFlagActor>()?.Session;
            var snapshot = new
            {
                utc = DateTime.UtcNow, frame = Time.frameCount, timeScale = Time.timeScale,
                width = Screen.width, height = Screen.height, fullscreen = Screen.fullScreenMode.ToString(),
                scenes = Enumerable.Range(0, UnityEngine.SceneManagement.SceneManager.sceneCount)
                    .Select(i => UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).name).ToArray(),
                runId = flow?.RunId, level = flow?.Level?.LevelId, error = flow?.LastError,
                seconds = flow?.Clock?.Seconds, deaths = flow?.Clock?.Deaths,
                region = flow?.Clock?.Region.ToString(), phase = flow?.Clock?.Phase.ToString(),
                state = player?.CurrentStateId, x = player?.transform.position.x, y = player?.transform.position.y,
                jumpSounds = movement?.JumpSounds, landSounds = movement?.LandSounds,
                stepSounds = movement?.StepSounds, dustBursts = movement?.DustBursts,
                windGenerated = flag?.GeneratedCount, flagSounds = flag?.SoundCount,
                texts = Resources.FindObjectsOfTypeAll<TMPro.TMP_Text>()
                    .Where(t => t.gameObject.scene.IsValid() && t.isActiveAndEnabled)
                    .Select(t => new { t.name, t.text, font = t.font?.name }).ToArray()
            };
            string json = JsonConvert.SerializeObject(snapshot);
            File.WriteAllText(Path.Combine(_root, "runtime-current.json"), json);
            File.AppendAllText(Path.Combine(_root, "runtime-history.jsonl"), json + "\n");
            string request = Path.Combine(_root, "capture.request");
            if (File.Exists(request))
            {
                string stamp = DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff");
                File.Move(request, Path.Combine(_root, "capture-" + stamp + ".ack"));
                ScreenCapture.CaptureScreenshot(Path.Combine(_root, "capture-" + stamp + ".png"));
            }
        }
        private void OnDestroy() { Application.logMessageReceived -= OnLog; }
    }
}
#endif
