using System;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Game.Player;
using Game.Player.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        private static PlayerController _manualPlayer;
        private static string _manualPrevious;
        private static string _manualPath;
        private static bool _manualKeyboard;
        private static int _manualGeneration;
        private static bool _manualBackgroundOwned, _manualPreviousBackground;
        private static string _manualLifecyclePath;
        private static string _manualMotionPath;
        private static string _manualWindPath;
        private static double _manualWindTime = -1;
        private static string _manualTraceOwner;
        private static double _manualTraceTime = -1;
        public static string XboxStatus { get; private set; } = "Not started";
        public static string ManualStatus => XboxStatus;

        private static void ManualEvent(string message)
        {
            if (string.IsNullOrEmpty(_manualLifecyclePath)) return;
            File.AppendAllText(_manualLifecyclePath, DateTime.Now.ToString("O") + "\tframe=" + Time.frameCount
                + "\tplaying=" + EditorApplication.isPlaying + "\t" + message + "\n");
        }

        private static void ReleaseManualBackground()
        {
            if (!_manualBackgroundOwned) return;
            Application.runInBackground = _manualPreviousBackground;
            _manualBackgroundOwned = false;
        }

        [InitializeOnLoadMethod]
        private static void InstallXboxObserver()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("Windward.S2.Xbox", false))
                { SessionState.EraseBool("Windward.S2.Xbox"); StartXbox().Forget(); }
                if (state == PlayModeStateChange.ExitingPlayMode)
                {
                    ++_manualGeneration;
                    ManualEvent("ExitingPlayMode; observer detached (exit initiator unknown)");
                    InputSystem.onAfterUpdate -= ObserveXbox; _manualPlayer = null;
                    ReleaseManualBackground();
                    XboxStatus = "Stopped: Play exited; manual acceptance not completed";
                }
            };
        }

        [MenuItem("Windward/Acceptance/S2 Xbox Manual")]
        public static void LaunchXbox()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardXboxAcceptance.LaunchXbox");

            if (EditorApplication.isPlayingOrWillChangePlaymode || UnityEngine.SceneManagement.SceneManager.GetActiveScene().path != "Assets/Game/Scenes/FrameworkScene.unity")
                throw new InvalidOperationException("请在编辑模式打开 FrameworkScene。");
            SessionState.SetBool("Windward.S2.Xbox", true);
            PlayerFormalAcceptance.Launch();
        }

        [MenuItem("Windward/Acceptance/S2 Keyboard Manual")]
        public static void LaunchKeyboard()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardXboxAcceptance.LaunchKeyboard");

            SessionState.SetBool("Windward.S2.ManualKeyboard", true);
            LaunchXbox();
        }

        [MenuItem("Windward/Acceptance/S2 Restore Feel Keyboard Manual")]
        public static void LaunchRestoreKeyboard()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardXboxAcceptance.LaunchRestoreKeyboard");

            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("请先结束当前试跑。");
            SessionState.SetBool("Windward.S2.ManualRestoreFeel", true);
            LaunchKeyboard();
        }

        [MenuItem("Windward/Acceptance/S3 Keyboard Manual/1 Mantis")]
        public static void LaunchS3MantisManual() { global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardXboxAcceptance.LaunchS3MantisManual"); LaunchS3Manual("Carriers/WindwardMantisPresentation"); }
        [MenuItem("Windward/Acceptance/S3 Keyboard Manual/2 Cloud")]
        public static void LaunchS3CloudManual() { global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardXboxAcceptance.LaunchS3CloudManual"); LaunchS3Manual("Carriers/WindwardCloudPresentation"); }
        [MenuItem("Windward/Acceptance/S3 Keyboard Manual/3 Dandelion and Hidden Wall")]
        public static void LaunchS3FlowerManual() { global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardXboxAcceptance.LaunchS3FlowerManual"); LaunchS3Manual("WindwardSecretDandelionBounce"); }
        [MenuItem("Windward/Acceptance/S3 Keyboard Manual/4 Mushroom and Hidden Wall")]
        public static void LaunchS3MushroomManual() { global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardXboxAcceptance.LaunchS3MushroomManual"); LaunchS3Manual("WindwardSecretMushroomRoom"); }
        [MenuItem("Windward/Acceptance/S3 Keyboard Manual/5 Collapse")]
        public static void LaunchS3CollapseManual() { global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardXboxAcceptance.LaunchS3CollapseManual"); LaunchS3Manual("WindwardCollapseFlying"); }

        private static void LaunchS3Manual(string room)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || UnityEngine.SceneManagement.SceneManager.GetActiveScene().path != "Assets/Game/Scenes/FrameworkScene.unity")
                throw new InvalidOperationException("请在编辑模式的 FrameworkScene 选择人工验收房间。");
            string scene = "Assets/Game/Development/Windward/" + room + ".unity";
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(scene)) == null || AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(scene.Replace(".unity", "Config.asset"))) == null)
                throw new InvalidOperationException("人工验收原房间或配置缺失：" + scene);
            PlayerSchemeWorkflow.Validate(AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WAVE_TRAJECTORY_SCHEME)));
            SessionState.SetString("Windward.S3.ManualScene", scene);
            SessionState.SetBool("Windward.S2.ManualWaveTrajectory", true);
            LaunchKeyboard();
        }

        private static async UniTaskVoid StartXbox()
        {
            int generation = ++_manualGeneration;
            string s3Scene = SessionState.GetString("Windward.S3.ManualScene", "");
            SessionState.EraseString("Windward.S3.ManualScene");
            string stage = string.IsNullOrEmpty(s3Scene) ? "s2" : "s3";
            _manualKeyboard = SessionState.GetBool("Windward.S2.ManualKeyboard", false);
            SessionState.EraseBool("Windward.S2.ManualKeyboard");
            Directory.CreateDirectory("docs/implementation/evidence");
            _manualLifecyclePath = "docs/implementation/evidence/" + stage + "-manual-lifecycle-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fff") + ".txt";
            _manualPreviousBackground = Application.runInBackground;
            _manualBackgroundOwned = true;
            Application.runInBackground = true;
            XboxStatus = "Starting: waiting for formal Main";
            ManualEvent("Start; keyboard=" + _manualKeyboard + "; previousBackground=" + _manualPreviousBackground);
            try
            {
                double deadline = Time.realtimeSinceStartupAsDouble + 30;
                while (!(GameLauncher.IsValid && GameLauncher.Instance.Fsm?.Is<MainState>() == true && !GameLauncher.Instance.Fsm.IsTransitioning))
                {
                    if (generation != _manualGeneration || !EditorApplication.isPlaying)
                        throw new OperationCanceledException("Manual session exited while waiting for Main");
                    if (Time.realtimeSinceStartupAsDouble >= deadline)
                        throw new TimeoutException("Manual Main readiness exceeded 30s while Play remained active");
                    await UniTask.Yield();
                }
                if (generation != _manualGeneration || !EditorApplication.isPlaying)
                    throw new OperationCanceledException("Manual session ended before whitebox entry");
                ManualEvent("Main ready; entering S2 through formal flow");
                bool restoreFeel = SessionState.GetBool("Windward.S2.ManualRestoreFeel", false);
                SessionState.EraseBool("Windward.S2.ManualRestoreFeel");
                bool ordinaryFeel = SessionState.GetBool("Windward.S2.ManualOrdinaryFeel", false);
                SessionState.EraseBool("Windward.S2.ManualOrdinaryFeel");
                bool wallRestore = SessionState.GetBool("Windward.S2.ManualWallRestore", false);
                SessionState.EraseBool("Windward.S2.ManualWallRestore");
                bool flightRestore = SessionState.GetBool("Windward.S2.ManualFlightRestore", false);
                SessionState.EraseBool("Windward.S2.ManualFlightRestore");
                bool waveTrajectory = SessionState.GetBool("Windward.S2.ManualWaveTrajectory", false);
                SessionState.EraseBool("Windward.S2.ManualWaveTrajectory");
                string schemePath = waveTrajectory ? WAVE_TRAJECTORY_SCHEME : flightRestore ? FLIGHT_RESTORE_SCHEME : wallRestore ? WALL_RESTORE_SCHEME : ordinaryFeel ? ORDINARY_SCHEME : restoreFeel ? RESTORE_SCHEME : null;
                if (schemePath != null) _feelComparisonScheme = AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(schemePath));
                if (schemePath != null && _feelComparisonScheme == null) throw new InvalidOperationException("还原候选方案缺失：" + schemePath);
                ManualEvent("Scheme=" + (schemePath ?? "original S2 config"));
                bool originalRoute = SessionState.GetBool("Windward.S2.ManualOriginalRoute", false);
                SessionState.EraseBool("Windward.S2.ManualOriginalRoute");
                string manualScene = originalRoute ? "Assets/Game/Development/Windward/WindwardFlagRoute.unity"
                    : waveTrajectory ? MANUAL_COURSE_SCENE : WindwardFlagPreparation.SCENE;
                string manualConfig = originalRoute ? "Assets/Game/Development/Windward/WindwardFlagRouteConfig.asset"
                    : waveTrajectory ? MANUAL_COURSE_CONFIG : WindwardFlagPreparation.CONFIG;
                if (!string.IsNullOrEmpty(s3Scene)) { manualScene = s3Scene; manualConfig = s3Scene.Replace(".unity", "Config.asset"); }
                ManualEvent("Scene=" + manualScene + "; Config=" + manualConfig);
                try { _manualPlayer = await Enter(manualScene, manualConfig); }
                finally { _feelComparisonScheme = null; }
                if (generation != _manualGeneration || !EditorApplication.isPlaying)
                    throw new OperationCanceledException("Manual session ended during whitebox entry");
                _manualPath = "docs/implementation/evidence/" + stage + "-" + (_manualKeyboard ? "keyboard-manual-" : "xbox-") + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".tsv";
                StartManualObservation(_manualPlayer, _manualPath, _manualKeyboard,
                    "Passive physical-input observation; no injected inputs; not an automatic PASS");
                XboxStatus = "Ready; focus Game and use physical " + (_manualKeyboard ? "keyboard; " : "Xbox; ") + _manualPath;
                ManualEvent(XboxStatus);
            }
            catch (Exception error)
            {
                if (generation != _manualGeneration) return;
                XboxStatus = (error is OperationCanceledException ? "Cancelled " : "FAILED ") + error;
                ManualEvent(XboxStatus);
                ReleaseManualBackground();
            }
        }

        private static void StartManualObservation(PlayerController player, string path, bool keyboard, string source)
        {
            InputSystem.onAfterUpdate -= ObserveXbox;
            _manualPlayer = player; _manualPath = path; _manualKeyboard = keyboard;
            _manualMotionPath = Path.ChangeExtension(path, ".motion.tsv");
            _manualWindPath = Path.ChangeExtension(path, ".wind.tsv"); _manualWindTime=-1;
            _manualPrevious = null; _manualTraceOwner = null; _manualTraceTime = -1;
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, "# " + source + "; schema=2; raw input sampled after gameplay input update, state is latest completed gameplay observation\nseconds\tdevice\tmoveX\tjump\tflag\tstate\twinds\tsounds\tflagJumps\tposition\towner\tframe\tinputUpdate\tadapterX\tadapterJump\torigin\tordinary\tactionElapsed\n");
            File.WriteAllText(_manualMotionPath, "# " + source + "; existing MotionTrace samples: observed position and submitted velocity/gravity are different physics phases\nowner\ttime\tx\ty\tvx\tvy\tgravityScale\tbuffer\tcoyote\tstate\n");
            File.WriteAllText(_manualWindPath,"# Latest live state at input observation; one sample per observed physics clock, no reconstruction of missed steps\nowner\tphysicsClock\trealtime\tx\ty\tselfX\tselfY\tcontacts\twindVelocity\tfieldId\tstrong\tminX\tmaxX\tminY\tmaxY\tactionElapsed\tjumpHeld\tstate\n");
            InputSystem.onAfterUpdate += ObserveXbox;
        }

        private static void ObserveXbox()
        {
            // EditorApplication.update reads the editor input buffer, which may be all zero
            // while Game View receives held keys. Never interpret that buffer as gameplay input.
            var update = InputState.currentUpdateType;
            if (update != InputUpdateType.Dynamic && update != InputUpdateType.Fixed) return;
            if (!EditorApplication.isPlaying || !_manualPlayer) return;
            var session = _manualPlayer.GetComponent<WindwardFlagActor>().Session;
            if (session == null) return;
            string owner = _manualPlayer.GetEntityId().ToString();
            if (owner != _manualTraceOwner) { _manualTraceOwner = owner; _manualTraceTime = -1; _manualWindTime=-1; }
            var trace = _manualPlayer.Context.MotionTrace;
            var lines = new System.Text.StringBuilder();
            for (int i = 0; i < trace.Count; i++)
            {
                var sample = trace[i];
                if (sample.Time <= _manualTraceTime) continue;
                lines.AppendLine(FormattableString.Invariant($"{owner}\t{sample.Time:F6}\t{sample.Position.x:F5}\t{sample.Position.y:F5}\t{sample.Velocity.x:F5}\t{sample.Velocity.y:F5}\t{sample.Gravity:F5}\t{sample.Buffer:F5}\t{sample.Coyote:F5}\t{sample.State}"));
                _manualTraceTime = sample.Time;
            }
            if (lines.Length > 0) File.AppendAllText(_manualMotionPath, lines.ToString());
            if(trace.Time>_manualWindTime)
            {
                _manualWindTime=trace.Time;
                var field=session.SelfField;
                var bounds=field==null ? new Bounds() : field.GetComponent<BoxCollider2D>().bounds;
                var receiver=_manualPlayer.GetComponent<Game.WindwardWind.WindwardWindReceiver>();
                var velocity=_manualPlayer.Context.ExternalMotion.SelfVelocity;
                File.AppendAllText(_manualWindPath,FormattableString.Invariant($"{owner}\t{trace.Time:F6}\t{Time.realtimeSinceStartup:F5}\t{_manualPlayer.transform.position.x:F5}\t{_manualPlayer.transform.position.y:F5}\t{velocity.x:F5}\t{velocity.y:F5}\t{receiver.ContactCount}\t{receiver.Velocity:F3}\t{field?.SourceId}\t{field?.Strong}\t{bounds.min.x:F5}\t{bounds.max.x:F5}\t{bounds.min.y:F5}\t{bounds.max.y:F5}\t{session.ActionElapsed:F5}\t{_manualPlayer.Context.Input.JumpHeld}\t{_manualPlayer.CurrentStateId}\n"));
            }
            var pad = Gamepad.all.FirstOrDefault();
            string device = pad == null ? "NONE" : pad.deviceId + ":" + pad.layout + ":" + pad.description;
            float x = pad == null ? 0 : pad.leftStick.x.ReadValue();
            string state = device + "\t" + Math.Round(x, 1) + "\t" + (pad != null && pad.buttonSouth.isPressed) + "\t" + (pad != null && pad.buttonWest.isPressed) + "\t" + _manualPlayer.CurrentStateId + "\t" + session.GeneratedCount + "\t" + session.SoundCount + "\t" + session.FlagJumpCount;
            if (_manualKeyboard)
            {
                var keyboard = Keyboard.current;
                bool left = keyboard != null && (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed);
                bool right = keyboard != null && (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed);
                bool jump = keyboard != null && (keyboard.spaceKey.isPressed || keyboard.kKey.isPressed);
                bool flag = keyboard != null && keyboard.jKey.isPressed;
                state = (keyboard == null ? "NONE" : keyboard.deviceId + ":" + keyboard.description) + "\t" + ((right ? 1 : 0) - (left ? 1 : 0)) + "\t" + jump + "\t" + flag + "\t" + _manualPlayer.CurrentStateId + "\t" + session.GeneratedCount + "\t" + session.SoundCount + "\t" + session.FlagJumpCount;
            }
            string identity = owner + "\t" + state;
            if (identity == _manualPrevious) return;
            _manualPrevious = identity;
            var context = _manualPlayer.Context;
            File.AppendAllText(_manualPath, FormattableString.Invariant($"{Time.realtimeSinceStartup:F3}\t{state}\t{_manualPlayer.transform.position}\t{owner}\t{Time.frameCount}\t{update}\t{context.Input.Horizontal}\t{context.Input.JumpHeld}\t{context.VerticalMotion.Origin}\t{context.VerticalMotion.OrdinaryActive}\t{session.ActionElapsed:F5}\n"));
            XboxStatus = state + " | " + _manualPath;
        }
    }
}
