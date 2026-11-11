using System;
using System.Collections.Generic;
using System.IO;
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
    /// <summary>正式入口下的项目键盘白盒子集；不替代原路线或实机手柄验收。</summary>
    [InitializeOnLoad]
    public static class WindwardWhiteboxAcceptance
    {
        #region 内部参数
        private const string ARMED = "Windward.S1.Armed";
        private const string ROUTE = "Windward.S1.Route";
        private const string MOTION_PROBE = "Windward.S2.MotionProbe";
        private static readonly List<string> Evidence = new();
        private static readonly List<string> Trace = new();
        public static string Status { get; private set; } = "Idle";
        #endregion

        // --------------------------------------------------------

        #region 内部方法
        static WindwardWhiteboxAcceptance()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(ARMED, false)) return;
                SessionState.EraseBool(ARMED); Run().Forget();
            };
        }

        private static void Check(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
            Evidence.Add("PASS " + message); Status = message;
        }

        private static async UniTask Wait(Func<bool> predicate, string message)
        {
            double end = Time.realtimeSinceStartupAsDouble + 25;
            while (!predicate())
            {
                if (!EditorApplication.isPlaying || Time.realtimeSinceStartupAsDouble > end) throw new TimeoutException(message);
                await UniTask.Yield();
            }
        }

        private static async UniTask Hold(Keyboard keyboard, float duration, params Key[] keys)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
            await UniTask.Delay(TimeSpan.FromSeconds(duration));
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            await UniTask.Yield();
        }

        private static void Record(PlayerController player, string phase)
        {
            var samples = player.Context.MotionTrace;
            for (int i = 0; i < samples.Count; i++)
            {
                var sample = samples[i];
                Trace.Add(FormattableString.Invariant($"{phase}\t{sample.Time}\t{sample.Position.x}\t{sample.Position.y}\t{sample.Velocity.x}\t{sample.Velocity.y}\t{sample.State}"));
            }
        }

        private static void Artwork(PlayerController player, string sheet)
        {
            var sprite = player.GetComponentInChildren<PlayerAnimationView>().Sprite;
            Check(sprite.sprite != null && sprite.sprite.name.StartsWith(sheet, StringComparison.Ordinal), "Runtime sprite mapping: " + sheet);
            Evidence.Add("ART " + player.CurrentStateId + " -> " + sprite.sprite.name + "; color=" + sprite.color + "; local=" + sprite.transform.localPosition);
        }

        private static async UniTaskVoid Run()
        {
            Evidence.Clear(); Trace.Clear(); Status = "Running";
            Keyboard keyboard = null;
            Gamepad gamepad = null;
            InputActionAsset actions = null;
            UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>? originalDevices = null;
            bool background = Application.runInBackground;
            var inputBackground = InputSystem.settings.backgroundBehavior;
            var editorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
            PlayerEntryRequest entry = null;
            bool route = SessionState.GetBool(ROUTE, false);
            bool motionProbe = SessionState.GetBool(MOTION_PROBE, false);
            SessionState.EraseBool(ROUTE);
            SessionState.EraseBool(MOTION_PROBE);
            try
            {
                Application.runInBackground = true;
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                await Wait(() => GameLauncher.IsValid && GameLauncher.Instance.Fsm != null &&
                    GameLauncher.Instance.Fsm.Is<MainState>() && !GameLauncher.Instance.Fsm.IsTransitioning, "Main readiness");
                var flow = GameLauncher.Instance.Fsm;
                string sceneName = route ? "WindwardPrologueRoute" : "WindwardWhitebox";
                var config = AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Development/Windward/" + sceneName + "Config.asset"));
                entry = PlayerEntryRequest.ForLevel("windward-whitebox", "Assets/Game/Development/Windward/" + sceneName + ".unity", config);
                var gameplay = flow.GetState<GameplayState>();
                // GameGameplayState is in the consumer Assembly-CSharp; invoke its verified public entry.
                var enter = gameplay.GetType().GetMethod("EnterLevel");
                if (enter == null) throw new MissingMethodException("GameGameplayState.EnterLevel");
                var operation = (EmberTransitionOperation)enter.Invoke(gameplay, new object[] { flow, entry, default(System.Threading.CancellationToken) });
                var result = await operation.Completion;
                Check(result.Status == EmberTransitionStatus.Completed, "Formal Main -> WindwardWhitebox entry");
                entry.Dispose(); entry = null;
                Check(EmberModuleCollector.Instance.TryGetModule<PlayerModule>(out var module), "Player module available");
                var player = module.Controller;
                await Wait(() => player.Context.JumpWindow.HasGroundSupport, "Ground support");
                await UniTask.Delay(500);
                keyboard = InputSystem.AddDevice<Keyboard>();
                actions = Ember.Input.EmberInputManager.Instance.GetAction("Gameplay", "Direction").actionMap.asset;
                originalDevices = actions.devices.HasValue
                    ? new UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>(System.Linq.Enumerable.ToArray(actions.devices.Value)) : null;
                actions.devices = new InputDevice[] { keyboard };
                if (motionProbe)
                {
                    await Hold(keyboard, .2f, Key.Space);
                    Check(!player.Context.JumpWindow.HasGroundSupport, "Probe starts airborne through real input");
                    float before = player.transform.position.y;
                    using (var lease = player.Context.ExternalMotion.Register(player,
                        new PlayerExternalMotionRequest("windward-action-contract-probe", PlayerExternalMotionMode.ReplaceVelocity,
                            Vector2.zero, priority: 100, lockInput: true)))
                    {
                        await UniTask.Delay(200);
                        Evidence.Add(FormattableString.Invariant($"PROBE ReplaceVelocity zero/lockInput: y0={before}; y1={player.transform.position.y}; gravityScale={player.Context.Motor.Body.gravityScale}; state={player.CurrentStateId}; composed={player.Context.ExternalMotion.ComposedVelocity}"));
                        Evidence.Add("REQUIRED action owns zero gravity: " + (player.Context.Motor.Body.gravityScale == 0));
                    }
                    bool rejectedZeroRise = false;
                    try { new PlayerExternalMotionRequest("zero-rise-probe", PlayerExternalMotionMode.ForcedRise, Vector2.zero, .2f); }
                    catch (ArgumentException) { rejectedZeroRise = true; }
                    Evidence.Add("PROBE ForcedRise zero Y rejected: " + rejectedZeroRise);
                    await Wait(() => player.Context.JumpWindow.HasGroundSupport, "Probe landing after lease release");
                    var probeExit = await module.ExitToMenuAsync(flow, null);
                    Check(probeExit.Status == PlayerExitStatus.Completed, "Probe releases source and exits formally");
                    Status = "OBSERVED public motion contract; not S2 acceptance";
                    return;
                }
                if (route)
                {
                    await Hold(keyboard, 1.4f, Key.D);
                    await Hold(keyboard, .6f, Key.D, Key.Space);
                    await Wait(() => player.Context.JumpWindow.HasGroundSupport, "Original first step landing");
                    Record(player, "prologue-first-step");
                    Evidence.Add(FormattableString.Invariant($"MEASURE original-step x={player.transform.position.x}; feetY={player.transform.position.y-.875f}; rise={player.Context.MotionTrace.JumpRise}"));
                    ScreenCapture.CaptureScreenshot("docs/implementation/evidence/s1-route-step.png");
                    await UniTask.Delay(200);
                    Check(player.transform.position.x > -9 && player.transform.position.y - .875f >= -5.3f, "Original prologue first two-unit stair reachable");
                    await Hold(keyboard, .75f, Key.D, Key.Space);
                    await Wait(() => player.Context.JumpWindow.HasGroundSupport, "Original second stair landing");
                    Check(player.transform.position.x > -5 && player.transform.position.y - .875f >= -4.3f, "Original second stair reachable");
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D));
                    await Wait(() => player.transform.position.x >= -1.4f, "Approach original gap");
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                    await UniTask.Delay(20);
                    await Hold(keyboard, .85f, Key.D, Key.Space);
                    await Wait(() => player.Context.JumpWindow.HasGroundSupport, "Original gap landing");
                    Record(player, "prologue-gap");
                    Evidence.Add(FormattableString.Invariant($"MEASURE original-gap x={player.transform.position.x}; feetY={player.transform.position.y-.875f}"));
                    ScreenCapture.CaptureScreenshot("docs/implementation/evidence/s1-route-gap.png");
                    await UniTask.Delay(200);
                    Check(player.transform.position.x > 2.4f && player.transform.position.y - .875f >= -3.3f, "Original first gap crossed without extra abilities");
                    await Hold(keyboard, .4f, Key.D);
                    await Hold(keyboard, .2f, Key.D, Key.Space);
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D));
                    await Wait(() => player.CurrentStateId == "wall-slide", "Original three-unit wall contact");
                    await UniTask.Delay(50);
                    Artwork(player, "grab-face2wall");
                    ScreenCapture.CaptureScreenshot("docs/implementation/evidence/s1-route-wall.png");
                    await UniTask.Delay(100);
                    await Hold(keyboard, .08f, Key.D, Key.Space);
                    Check(player.Context.Motor.Velocity.x < 0 && player.Context.Motor.Velocity.y > 0, "Original right wall jump launches up and away");
                    await Hold(keyboard, .6f, Key.D);
                    await Wait(() => player.Context.JumpWindow.HasGroundSupport, "Original wall route landing");
                    Record(player, "prologue-wall-route");
                    Evidence.Add(FormattableString.Invariant($"MEASURE wall-route x={player.transform.position.x}; feetY={player.transform.position.y-.875f}"));
                    ScreenCapture.CaptureScreenshot("docs/implementation/evidence/s1-route-wall-landing.png");
                    await UniTask.Delay(150);
                    Check(player.transform.position.x >= 6 && player.transform.position.x <= 8.5f && player.transform.position.y - .875f >= -.3f, "Original three-unit wall route reaches top landing");
                    var routeExit = await module.ExitToMenuAsync(flow, null);
                    Check(routeExit.Status == PlayerExitStatus.Completed, "Route test exits through formal flow");
                    Status = "PASSED " + Evidence.FindAll(line => line.StartsWith("PASS ", StringComparison.Ordinal)).Count;
                    return;
                }
                ScreenCapture.CaptureScreenshot("docs/implementation/evidence/s1-idle.png");
                Artwork(player, "idle-wind 1");
                await UniTask.Delay(100);
                float startX = player.transform.position.x;
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D));
                await UniTask.Delay(200); Artwork(player, "run-5");
                ScreenCapture.CaptureScreenshot("docs/implementation/evidence/s1-run-right.png");
                await UniTask.Delay(200);
                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                await UniTask.Delay(250);
                Evidence.Add(FormattableString.Invariant($"MEASURE right start={startX}; end={player.transform.position.x}; keyboardEnabled={keyboard.enabled}"));
                Check(player.transform.position.x > startX + .5f, "Keyboard right moves through formal input");
                float rightX = player.transform.position.x;
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.A));
                await UniTask.Delay(200); Artwork(player, "run-5");
                ScreenCapture.CaptureScreenshot("docs/implementation/evidence/s1-run-left.png");
                await UniTask.Delay(200);
                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                await UniTask.Delay(250);
                Check(player.transform.position.x < rightX - .5f, "Keyboard left moves through formal input");
                ScreenCapture.CaptureScreenshot("docs/implementation/evidence/s1-left.png");
                await UniTask.Delay(100);
                float groundY = player.transform.position.y;
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Space));
                await UniTask.Delay(150);
                Artwork(player, "jump6");
                ScreenCapture.CaptureScreenshot("docs/implementation/evidence/s1-rise.png");
                await UniTask.Delay(350);
                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                await UniTask.Delay(100);
                Artwork(player, "jump6");
                ScreenCapture.CaptureScreenshot("docs/implementation/evidence/s1-fall.png");
                await UniTask.Delay(500);
                Check(player.Context.MotionTrace.HasJump, "Space produces a normal jump");
                float longRise = player.Context.MotionTrace.JumpRise;
                Record(player, "long-jump");
                await Wait(() => player.Context.JumpWindow.HasGroundSupport, "Long jump landing");
                await Hold(keyboard, .04f, Key.Space); await UniTask.Delay(800);
                float shortRise = player.Context.MotionTrace.JumpRise;
                Check(longRise > .3f && shortRise > 0 && shortRise < longRise, "Short jump lower than held jump");
                Record(player, "short-jump");
                Evidence.Add(FormattableString.Invariant($"MEASURE fixedDeltaTime={Time.fixedDeltaTime}; longRise={longRise}; shortRise={shortRise}; groundY={groundY}"));
                await Wait(() => player.Context.JumpWindow.HasGroundSupport, "Short jump landing");
                float arrowStart = player.transform.position.x;
                await Hold(keyboard, .3f, Key.RightArrow); await UniTask.Delay(200);
                Check(player.transform.position.x > arrowStart + .3f, "Arrow movement binding");
                await Hold(keyboard, .1f, Key.K);
                Check(!player.Context.JumpWindow.HasGroundSupport, "K jump binding");
                await Wait(() => player.Context.JumpWindow.HasGroundSupport, "K jump landing");
                gamepad = InputSystem.AddDevice<Gamepad>();
                actions.devices = new InputDevice[] { gamepad };
                float padStart = player.transform.position.x;
                InputSystem.QueueStateEvent(gamepad, new GamepadState { leftStick = Vector2.left });
                await UniTask.Delay(300);
                InputSystem.QueueStateEvent(gamepad, new GamepadState());
                await UniTask.Delay(200);
                Check(player.transform.position.x < padStart - .3f, "Synthetic gamepad left-stick movement");
                InputSystem.QueueStateEvent(gamepad, new GamepadState(GamepadButton.South));
                await UniTask.Delay(100);
                Check(!player.Context.JumpWindow.HasGroundSupport, "Synthetic gamepad South jump");
                InputSystem.QueueStateEvent(gamepad, new GamepadState());
                await Wait(() => player.Context.JumpWindow.HasGroundSupport, "Gamepad jump landing");
                actions.devices = new InputDevice[] { keyboard };
                await Hold(keyboard, 2f, Key.A);
                await Hold(keyboard, .45f, Key.A, Key.Space);
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.A));
                await UniTask.Delay(300);
                Check(player.CurrentStateId == "wall-slide", "Holding into wall enters wall slide");
                Artwork(player, "grab-face2wall");
                ScreenCapture.CaptureScreenshot("docs/implementation/evidence/s1-wall-slide.png");
                await UniTask.Delay(100);
                await Hold(keyboard, .08f, Key.A, Key.Space);
                Check(player.Context.Motor.Velocity.x > 0 && player.Context.Motor.Velocity.y > 0, "Left wall jump launches up and away");
                Record(player, "wall-jump");
                await Wait(() => player.Context.JumpWindow.HasGroundSupport, "Wall jump landing");
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D));
                await Wait(() => !player.Context.JumpWindow.HasGroundSupport, "Walk off edge");
                await UniTask.Delay(20);
                await Hold(keyboard, .08f, Key.Space);
                Check(player.Context.Motor.Velocity.y > 0, "Coyote jump after leaving ground");
                await Hold(keyboard, .5f, Key.A);
                await Wait(() => player.Context.JumpWindow.HasGroundSupport, "Coyote jump returns to platform");
                await Hold(keyboard, .1f, Key.Space);
                await Wait(() => player.Context.Motor.Velocity.y < 0 && player.transform.position.y < 1.15f, "Approach ground for buffered input");
                await Hold(keyboard, .08f, Key.Space);
                Check(player.Context.Motor.Velocity.y > 0, "Jump pressed before landing is buffered");
                Record(player, "coyote-and-buffer");
                await Wait(() => player.Context.JumpWindow.HasGroundSupport, "Buffered jump landing");
                using (module.Pause())
                {
                    var position = player.transform.position;
                    var animator = player.GetComponentInChildren<Animator>();
                    float animationTime = animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
                    await UniTask.Delay(200, ignoreTimeScale: true);
                    Check(Vector3.Distance(position, player.transform.position) < .001f, "Formal pause freezes player");
                    Check(Mathf.Abs(animator.GetCurrentAnimatorStateInfo(0).normalizedTime - animationTime) < .001f, "Formal pause freezes animation clock");
                }
                Check(Time.timeScale > 0, "Formal pause releases");
                var resumedAnimator = player.GetComponentInChildren<Animator>();
                float resumedTime = resumedAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime;
                await UniTask.Delay(150);
                Check(resumedAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime > resumedTime, "Animation clock resumes");
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.A));
                await Wait(() => player.transform.position.x <= -12, "Unobstructed range takeoff position");
                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                await UniTask.Delay(100);
                float rangeX = player.transform.position.x;
                await Hold(keyboard, 1f, Key.D, Key.Space);
                await Wait(() => player.Context.JumpWindow.HasGroundSupport, "Unobstructed range landing");
                Record(player, "horizontal-range");
                float distance = player.transform.position.x - rangeX;
                Evidence.Add(FormattableString.Invariant($"MEASURE held-jump-horizontal x0={rangeX}; x1={player.transform.position.x}; distance={distance}; includes grounded movement before input release; use trace for airborne-only range"));
                Check(distance > 4.5f && distance < 5.3f, "Unobstructed held jump horizontal range");
                var exit = await module.ExitToMenuAsync(flow, null);
                Check(exit.Status == PlayerExitStatus.Completed && flow.Is<MainState>(), "Formal whitebox -> menu and session cleanup");
                Status = "PASSED " + Evidence.FindAll(line => line.StartsWith("PASS ", StringComparison.Ordinal)).Count;
            }
            catch (Exception error) { Status = "FAILED " + error; Evidence.Add(Status); }
            finally
            {
                entry?.Dispose();
                if (actions != null) actions.devices = originalDevices;
                if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
                if (gamepad != null && gamepad.added) InputSystem.RemoveDevice(gamepad);
                InputSystem.settings.backgroundBehavior = inputBackground;
                InputSystem.settings.editorInputBehaviorInPlayMode = editorInput;
                Application.runInBackground = background;
                Directory.CreateDirectory("docs/implementation/evidence");
                string evidenceName = motionProbe ? "s2-action-probe" : route ? "s1-route" : "s1-keyboard";
                File.WriteAllLines("docs/implementation/evidence/" + evidenceName + ".txt", new[] { Status }.ConcatLines(Evidence));
                File.WriteAllLines("docs/implementation/evidence/" + (motionProbe ? "s2-action-probe-motion.tsv" : route ? "s1-route-motion.tsv" : "s1-motion.tsv"), Trace);
            }
        }

        private static IEnumerable<string> ConcatLines(this IEnumerable<string> first, IEnumerable<string> second)
        {
            foreach (var line in first) yield return line;
            foreach (var line in second) yield return line;
        }
        #endregion

        // --------------------------------------------------------

        #region 外部方法
        public static void Launch(bool route = false, bool motionProbe = false)
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardWhiteboxAcceptance.Launch");

            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play first.");
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().path != "Assets/Game/Scenes/FrameworkScene.unity")
                throw new InvalidOperationException("Open FrameworkScene first.");
            SessionState.SetBool(ARMED, true);
            SessionState.SetBool(ROUTE, route);
            SessionState.SetBool(MOTION_PROBE, motionProbe);
            PlayerFormalAcceptance.Launch();
        }
        #endregion
    }
}
