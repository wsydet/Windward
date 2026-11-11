using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Ember.Core.Fsm;
using Game.Entity;
using Game.Player;
using Game.Player.Editor;
using Game.WindwardWind;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

namespace Game.WindwardPlayer.Editor
{
    /// <summary>正式入口、真实键盘事件与物理步的 S2 子集；不代替实机手柄和整关验收。</summary>
    [InitializeOnLoad]
    public static partial class WindwardFlagAcceptance
    {
        #region 内部参数
        private const string ARMED = "Windward.S2.FlagAcceptance";
        private static readonly List<string> Evidence = new();
        private static Keyboard _keyboard;
        public static string Status { get; private set; } = "Idle";
        #endregion
        // --------------------------------------------------------
        #region 内部方法
        static WindwardFlagAcceptance()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(ARMED, false)) return;
                SessionState.EraseBool(ARMED); Run().Forget();
            };
        }
        private static void Check(bool condition, string label)
        {
            if (!condition) throw new InvalidOperationException(label);
            Evidence.Add("PASS " + label); Status = label;
        }
        private static async UniTask Wait(Func<bool> condition, string label, float timeout = 8)
        {
            double end = Time.realtimeSinceStartupAsDouble + timeout;
            while (!condition())
            {
                if (!EditorApplication.isPlaying || Time.realtimeSinceStartupAsDouble >= end) throw new TimeoutException(label);
                await UniTask.Yield();
            }
        }
        private static void Keys(params Key[] keys) => InputSystem.QueueStateEvent(_keyboard, new KeyboardState(keys));
        private static async UniTask Press(params Key[] keys) { Keys(keys); await UniTask.Delay(40); Keys(); await UniTask.Yield(); }
        private static async UniTask<PlayerController> Enter(string scene = WindwardFlagPreparation.SCENE, string config = WindwardFlagPreparation.CONFIG, bool requireGround = true, Vector2? diagnosticSpawn = null)
        {
            var flow = GameLauncher.Instance.Fsm;
            var sourceConfig = AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(config));
            var selectedConfig = sourceConfig;
            if (_feelComparisonScheme != null || diagnosticSpawn.HasValue)
            {
                selectedConfig = UnityEngine.Object.Instantiate(sourceConfig);
                if(_feelComparisonScheme != null) Game.Player.Editor.PlayerSchemeConversion.SelectScheme(selectedConfig, _feelComparisonScheme, false);
                if(diagnosticSpawn.HasValue) selectedConfig.Configure(selectedConfig.Graph,diagnosticSpawn.Value);
            }
            using var entry = PlayerEntryRequest.ForLevel("windward-s2", scene, selectedConfig);
            var gameplay = flow.GetState<GameplayState>();
            var operation = (EmberTransitionOperation)gameplay.GetType().GetMethod("EnterLevel").Invoke(gameplay,
                new object[] { flow, entry, default(System.Threading.CancellationToken) });
            EmberTransitionResult result;
            try { result = await operation.Completion; }
            finally { if (selectedConfig != sourceConfig) UnityEngine.Object.DestroyImmediate(selectedConfig); }
            Check(result.Status == EmberTransitionStatus.Completed, "Formal Main -> S2 whitebox");
            if (!EmberModuleCollector.Instance.TryGetModule<PlayerModule>(out var module)) throw new InvalidOperationException("PlayerModule missing");
            var player = module.Controller;
            if(requireGround) await Wait(() => player.Context.JumpWindow.HasGroundSupport, "ground support");
            if (!string.IsNullOrEmpty(_wallCandidateCase))
                StartManualObservation(player, "docs/implementation/evidence/" + RegressionTraceName(_wallCandidateCase) + ".tsv", true,
                    "SYNTHETIC wall restoration diagnostic; not physical keyboard acceptance");
            if (SessionState.GetBool("Windward.S2.OrdinaryRegressionReport", false))
            {
                Check(player.Context.Feel.OrdinaryJump.Enabled && Mathf.Approximately(player.Context.Feel.OrdinaryJump.LaunchSpeed, 14)
                    && Mathf.Approximately(player.Context.Feel.MoveSpeed, 10) && Mathf.Approximately(player.Context.Feel.GravityScale, 3),
                    "new ordinary candidate frozen in current session");
            }
            if (SessionState.GetBool("Windward.S2.CameraRetest", false))
            {
                var camera = player.gameObject.scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Unity.Cinemachine.CinemachineCamera>(true)).Single();
                Check(Mathf.Approximately(camera.Lens.OrthographicSize, 11.25f), "camera original-reference size 11.25");
                Check(camera.GetComponent<Unity.Cinemachine.CinemachineFollow>().FollowOffset == new Vector3(0, 0, -10), "camera centered follow offset");
                Check(camera.Follow == player.transform, "camera follows current player owner");
            }
            return player;
        }
        private static async UniTask Leave(PlayerController player, WindwardWindField field)
        {
            Keys();
            var result = await GameLauncher.Instance.Fsm.RequestTransitionTo<MainState>().Completion;
            Check(result.Status == EmberTransitionStatus.Completed, "Formal return Main");
            Check(field == null || !field.IsAlive, "session exit removes self wind");
            Check(player == null || player.GetComponent<WindwardFlagActor>().Session == null, "session exit releases actor");
        }
        private static WindwardWindField Field(WindwardFlagSession session, PlayerController player, int direction, bool strong)
        {
            var field = UnityEngine.Object.Instantiate(session.Tuning.Field, player.transform.position, Quaternion.identity);
            SceneManager.MoveGameObjectToScene(field.gameObject, player.gameObject.scene);
            field.Initialize(direction, 10); if (!strong) field.Weaken(); return field;
        }
        private static async UniTaskVoid Run()
        {
            Evidence.Clear(); Status = "Running";
            bool background = Application.runInBackground;
            var inputBackground = InputSystem.settings.backgroundBehavior;
            var editorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputActionAsset actions = null;
            UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>? originalDevices = null;
            try
            {
                Application.runInBackground = true;
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                await Wait(() => GameLauncher.IsValid && GameLauncher.Instance.Fsm?.Is<MainState>() == true && !GameLauncher.Instance.Fsm.IsTransitioning, "Main readiness", 25);
                _keyboard = InputSystem.AddDevice<Keyboard>();
                actions = Ember.Input.EmberInputManager.Instance.GetAction("Gameplay", "Direction").actionMap.asset;
                // InputActionAsset.devices is a view of a mutable internal array, not a snapshot.
                originalDevices = actions.devices.HasValue
                    ? new UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>(actions.devices.Value.ToArray())
                    : null;
                actions.devices = new InputDevice[] { _keyboard };

                if (SessionState.GetBool("Windward.S2.OrdinaryRegression", false))
                {
                    SessionState.EraseBool("Windward.S2.OrdinaryRegression");
                    await VerifyOrdinaryRegression();
                    Status = SessionState.GetString("Windward.S2.OrdinaryRegressionOnly", "").StartsWith("s3-mushroom:")
                        ? "COMPLETED selected mushroom player-trigger cases; full S3 and controller acceptance pending"
                        : SessionState.GetString("Windward.S2.OrdinaryRegressionOnly", "").StartsWith("s3-carrier:")
                        ? "DIAGNOSTIC COMPLETE; inspect carrier gaps; no S3 signoff"
                        : SessionState.GetString("Windward.S2.OrdinaryRegressionOnly", "").StartsWith("s3-consume:")
                        ? "COMPLETED selected T03 consumption cases; S2 listening/controller and full S3 acceptance remain pending"
                        : SessionState.GetString("Windward.S2.OrdinaryRegressionOnly", "").StartsWith("s3-contract:")
                        ? "DIAGNOSTIC COMPLETE; inspect REPRODUCED entries; no S3 integration or acceptance"
                        : SessionState.GetString("Windward.S2.OrdinaryRegressionOnly", "").StartsWith("wave-trajectory:")
                        ? "PASSED selected independent wave trajectory cases; manual acceptance and full S2 gate pending"
                        : SessionState.GetString("Windward.S2.OrdinaryRegressionOnly", "").StartsWith("wall-restore")
                        ? "COMPLETED independent wall candidate diagnostics; inspect GAP entries; S2 not signed off"
                        : "PASSED new ordinary candidate S2 incremental regression; manual feel/audio and full S2 gate pending";
                    return;
                }
                if (SessionState.GetBool("Windward.S2.Ordinary", false))
                {
                    SessionState.EraseBool("Windward.S2.Ordinary");
                    await VerifyOrdinaryCandidate();
                    Status = "PASSED ordinary jump candidate runtime subset; manual feel and full S2 gate pending";
                    return;
                }
                if (SessionState.GetBool("Windward.S2.Rhythm", false))
                {
                    SessionState.EraseBool("Windward.S2.Rhythm");
                    await VerifyJumpRhythm();
                    Status = "DIAGNOSTIC COMPLETE; candidate not accepted; inspect special preservation and route evidence";
                    return;
                }
                if (SessionState.GetBool("Windward.S2.FeelCompare", false))
                {
                    SessionState.EraseBool("Windward.S2.FeelCompare");
                    await VerifyFeelComparison();
                    Status = "PASSED restore-feel comparison; manual feel pending";
                    return;
                }
                if (SessionState.GetBool("Windward.S2.GateDelta", false))
                {
                    SessionState.EraseBool("Windward.S2.GateDelta");
                    await VerifyGateDelta();
                    Status = "PASSED " + Evidence.Count(line => line.StartsWith("PASS ")) + " incremental S2 gate assertions; manual confirmation pending";
                    return;
                }

                if (SessionState.GetBool("Windward.S2.ShortEdge", false))
                {
                    SessionState.EraseBool("Windward.S2.ShortEdge");
                    await VerifyShortWallAndEdge();
                    Status = "PASSED " + Evidence.Count(line => line.StartsWith("PASS ")) + " short-wall/edge assertions; full S2 pending";
                    return;
                }

                if (SessionState.GetBool("Windward.S2.Presentation", false))
                {
                    SessionState.EraseBool("Windward.S2.Presentation");
                    await VerifyPresentation();
                    Status = "PASSED " + Evidence.Count(line => line.StartsWith("PASS ")) + " presentation assertions; listening and Xbox pending";
                    return;
                }

                if (SessionState.GetBool("Windward.S2.Geometry", false))
                {
                    SessionState.EraseBool("Windward.S2.Geometry");
                    await VerifyGeometryAndRates();
                    Status = "PASSED " + Evidence.Count(line => line.StartsWith("PASS ")) + " S2 geometry/rate assertions; full S2 gate pending";
                    return;
                }

                var player = await Enter(); var session = player.GetComponent<WindwardFlagActor>().Session;
                var receiver = player.GetComponent<WindwardWindReceiver>();
                Check(session != null && session.CanWave, "new session can wave");
                await Press(Key.J); await Wait(() => session.InAction, "ground FlagWave entered");
                Check(player.CurrentStateId == "windward-flag-ground", "ground wave is real FSM leaf");
                Check(player.Context.Motor.Body.gravityScale == 0, "preparation owns zero gravity");
                await Wait(() => session.GeneratedCount == 1, "one self wind generated");
                var first = session.SelfField;
                Check(first.Strong && first.Remaining == 1.5f, "strong wind has full unstarted weak lifetime");
                Check(first.GetComponent<BoxCollider2D>().size == new Vector2(14, 6), "field shape 14x6");
                Check(first.Direction == 1, "right facing produces right wind");
                if (!SessionState.GetBool("Windward.S2.NoCapture", false)) ScreenCapture.CaptureScreenshot("docs/implementation/evidence/s2-ground-flag.png");
                await Wait(() => !session.InAction, "normal flag finish");
                Check(session.GeneratedCount == 1 && session.SoundCount == 1, "one generation and one sound per wave");
                await Wait(() => first != null && !first.Strong, "landing weakens wind");
                float remaining = first.Remaining;
                first.Weaken();
                Check(first.Remaining == remaining, "repeated weakening does not restart timer");
                await Wait(() => first == null || !first.IsAlive, "weak wind expires", 3);
                Check(session.CanWave, "expired wind restores eligibility");

                var right = Field(session, player, 1, false); var right2 = Field(session, player, 1, false);
                var left = Field(session, player, -1, true);
                await Wait(() => receiver.ContactCount == 3, "three physical trigger contacts");
                Check(receiver.Velocity == -3, "overlap strong left plus weak right = -3");
                right.Expire(); await UniTask.Yield();
                Check(receiver.ContactCount == 2 && receiver.Velocity == -3, "destroying duplicate right preserves other right");
                left.Weaken(); Check(receiver.Velocity == 0, "in-place strength change recomputes opposite weak winds");
                left.Expire(); Check(receiver.Velocity == 5, "remaining weak right contributes 5");
                right2.gameObject.SetActive(false); Check(receiver.ContactCount == 0 && receiver.Velocity == 0, "disable removes contact synchronously");
                UnityEngine.Object.Destroy(right2.gameObject);
                float[,] expected = { { 0, -5, 5, 0 }, { -8, -8, -3, -8 }, { 8, 3, 8, 8 }, { 0, -5, 5, 0 } };
                for (int strong = 0; strong < 4; strong++)
                    for (int weak = 0; weak < 4; weak++)
                    {
                        var fields = new List<WindwardWindField>();
                        if ((strong & 1) != 0) fields.Add(Field(session, player, -1, true));
                        if ((strong & 2) != 0) fields.Add(Field(session, player, 1, true));
                        if ((weak & 1) != 0) fields.Add(Field(session, player, -1, false));
                        if ((weak & 2) != 0) fields.Add(Field(session, player, 1, false));
                        await Wait(() => receiver.ContactCount == fields.Count, "runtime matrix contacts");
                        await UniTask.WaitForFixedUpdate(); await UniTask.Yield();
                        Check(receiver.Velocity == expected[strong, weak] &&
                            Mathf.Abs(player.Context.ExternalMotion.EnvironmentVelocity.x - expected[strong, weak]) < .001f,
                            $"runtime matrix strong={strong} weak={weak} value={expected[strong, weak]}");
                        foreach (var field in fields) field.Expire();
                    }
                await Leave(player, session.SelfField);

                player = await Enter(); session = player.GetComponent<WindwardFlagActor>().Session;
                Keys(Key.Space); await UniTask.Delay(120); Keys();
                await Press(Key.J); await Wait(() => session.InAction, "air wave entered");
                Check(player.CurrentStateId == "windward-flag-air", "air wave is real FSM leaf");
                float hover = player.Context.Motor.Position.y;
                await UniTask.Delay(40);
                Check(Mathf.Abs(player.Context.Motor.Position.y - hover) < .005f, "air preparation holds real height");
                if (!SessionState.GetBool("Windward.S2.NoCapture", false)) ScreenCapture.CaptureScreenshot("docs/implementation/evidence/s2-air-flag.png");
                Check(EmberModuleCollector.Instance.TryGetModule<PlayerModule>(out var module), "module available for pause");
                using (module.Pause())
                {
                    float elapsed = session.ActionElapsed;
                    await UniTask.Delay(150, ignoreTimeScale: true);
                    Check(session.ActionElapsed == elapsed, "global pause freezes flag clock");
                }
                await Wait(() => session.ActionElapsed >= .30f, "controllable tail"); Keys(Key.D);
                await UniTask.Delay(40);
                Check(session.InAction && player.Context.Motor.Velocity.x > 0, "tail releases horizontal while keeping FlagWave leaf"); Keys();
                await Wait(() => !session.InAction, "air flag end");
                Check(session.SoundCount == 1, "air wave sound once");
                var saved = session.SelfField;
                await Leave(player, saved);

                player = await Enter(); session = player.GetComponent<WindwardFlagActor>().Session;
                await Press(Key.J);
                await Wait(() => session.ActionElapsed >= .12f, "flag jump input window approach"); Keys(Key.Space);
                await Wait(() => session.FlagJumpCount == 1, "narrow window accepts grounded fresh jump"); Keys();
                Check(player.Context.Motor.Velocity.y > 0 && !session.InAction, "flag jump exits action and launches upward");
                Check(session.SelfField.Strong, "flag jump preserves strong wind");
                Check(session.SoundCount == 1, "flag jump sound once");
                saved = session.SelfField;
                saved.Weaken(); await UniTask.Yield();
                await Press(Key.J); await Wait(() => session.InAction, "weak wind permits new action");
                await Wait(() => session.GeneratedCount == 2, "replacement wind generated");
                Check(saved == null || !saved.IsAlive, "new self wind invalidates previous instance");
                var target = player.GetComponent<PlayerLaunchTarget2D>();
                var launch = target.TryLaunch(player.GetComponent<WindwardFlagActor>(), new LaunchRequest2D("s2-launch", new Vector2(3, 10)));
                Check(launch == LaunchResult2D.Accepted && !session.InAction && session.LastEnd == PlayerActionEndReason.Launch, "T03 accepted launch exits project action first");
                Check(!session.SelfField.Strong, "accepted launch weakens existing self wind");
                await Leave(player, session.SelfField);
                player = await Enter(); session = player.GetComponent<WindwardFlagActor>().Session;
                await Press(Key.A); await Press(Key.J);
                await Wait(() => session.GeneratedCount == 1, "left wind generated");
                Check(session.SelfField.Direction == -1 && !player.Context.Facing.FacesRight, "left wave direction and facing");
                if (!SessionState.GetBool("Windward.S2.NoCapture", false)) ScreenCapture.CaptureScreenshot("docs/implementation/evidence/s2-left-flag.png");
                await Wait(() => session.ActionElapsed >= .25f, "late jump timing");
                await Press(Key.Space);
                Check(session.FlagJumpCount == 0, "jump after narrow flag window is not flag jump");
                await Wait(() => !session.InAction, "left wave normal finish");
                Check(session.SoundCount == 1, "left wave sound once");
                await Wait(() => player.Context.JumpWindow.HasGroundSupport, "left wave lands");
                await UniTask.Delay(60);
                var sprite = player.GetComponentInChildren<PlayerAnimationView>().Sprite;
                Check(Vector3.Distance(sprite.transform.localPosition, new Vector3(-.4f, .425f, 0)) < .001f,
                    "base animation restores original Sprite anchor after flag");
                saved = session.SelfField;
                player.enabled = false;
                Check(saved == null || !saved.IsAlive, "disabled host synchronously invalidates self wind");
                Check(player.GetComponent<WindwardFlagActor>().Session == null && player.GetComponent<WindwardWindReceiver>().ContactCount == 0,
                    "disabled host clears session and contacts");
                await Leave(player, saved);
                await VerifyLifeImpulseAndCapture();
                Status = "PASSED " + Evidence.Count(line => line.StartsWith("PASS ")) + " S2 keyboard/runtime assertions; "
                    + Evidence.Count(line => line.StartsWith("OBS ")) + " observations; full S2 gate still pending";
            }
            catch (Exception error) { Status = "FAILED " + error; }
            finally
            {
                bool cleanupComplete = true;
                void Cleanup(string name, Action action)
                {
                    try { action(); Evidence.Add("CLEANUP PASS " + name); }
                    catch (Exception error)
                    {
                        cleanupComplete = false;
                        Status = "FAILED cleanup " + name;
                        Evidence.Add("CLEANUP FAIL " + name + "\n" + error);
                    }
                }
                Cleanup("restore device filter", () =>
                {
                    if (actions == null) return;
                    actions.devices = originalDevices;
                    var restored = actions.devices;
                    if (restored.HasValue != originalDevices.HasValue ||
                        restored.HasValue && !restored.Value.SequenceEqual(originalDevices.Value))
                        throw new InvalidOperationException("Device filter differs from pre-run snapshot");
                });
                Cleanup("remove synthetic keyboard", () =>
                {
                    if (_keyboard != null && _keyboard.added) InputSystem.RemoveDevice(_keyboard);
                    if (_keyboard != null && _keyboard.added) throw new InvalidOperationException("Synthetic keyboard remains");
                });
                _keyboard = null;
                Cleanup("restore background and editor input", () =>
                {
                    InputSystem.settings.backgroundBehavior = inputBackground;
                    InputSystem.settings.editorInputBehaviorInPlayMode = editorInput;
                    Application.runInBackground = background;
                });
                Evidence.Add("CLEANUP COMPLETE=" + cleanupComplete);
                Directory.CreateDirectory("docs/implementation/evidence");
                _feelComparisonScheme = null;
                if (SessionState.GetBool("Windward.S2.OrdinaryRegressionReport", false))
                {
                    File.WriteAllLines("docs/implementation/evidence/" + SessionState.GetString("Windward.S2.OrdinaryRegressionRun", "ordinary-regression") + ".txt", new[] { Status }.Concat(Evidence));
                    SessionState.EraseBool("Windward.S2.OrdinaryRegressionReport");
                }
                else if (SessionState.GetBool("Windward.S2.OrdinaryReport", false))
                {
                    File.WriteAllLines("docs/implementation/evidence/" + SessionState.GetString("Windward.S2.OrdinaryRun", "ordinary-candidate") + ".txt", new[] { Status }.Concat(Evidence));
                    SessionState.EraseBool("Windward.S2.OrdinaryReport");
                }
                else if (SessionState.GetBool("Windward.S2.RhythmReport", false))
                {
                    File.WriteAllLines("docs/implementation/evidence/s2-jump-rhythm.txt", new[] { Status }.Concat(Evidence));
                    SessionState.EraseBool("Windward.S2.RhythmReport");
                }
                else if (SessionState.GetBool("Windward.S2.FeelCompareReport", false))
                {
                    File.WriteAllLines("docs/implementation/evidence/s2-restore-feel.txt", new[] { Status }.Concat(Evidence));
                    SessionState.EraseBool("Windward.S2.FeelCompareReport");
                }
                else if (SessionState.GetBool("Windward.S2.GateDeltaReport", false))
                {
                    File.WriteAllLines("docs/implementation/evidence/s2-gate-delta.txt", new[] { Status }.Concat(Evidence));
                    SessionState.EraseBool("Windward.S2.GateDeltaReport");
                }
                else if (SessionState.GetBool("Windward.S2.ShortEdgeReport", false))
                {
                    File.WriteAllLines("docs/implementation/evidence/s2-short-wall-edge.txt", new[] { Status }.Concat(Evidence));
                    SessionState.EraseBool("Windward.S2.ShortEdgeReport");
                }
                else
                File.WriteAllLines("docs/implementation/evidence/" + (SessionState.GetBool("Windward.S2.PresentationReport", false) ? "s2-presentation.txt" : SessionState.GetBool("Windward.S2.RouteOnlyReport", false) ? "s2-original-route-rates.txt" : SessionState.GetBool("Windward.S2.GeometryExtraReport", false) ? "s2-air-corners-route.txt" : SessionState.GetBool("Windward.S2.GeometryReport", false) ? "s2-geometry-rates.txt" : "s2-flag-boundaries.txt"), new[] { Status }.Concat(Evidence));
                SessionState.EraseBool("Windward.S2.PresentationReport");
                SessionState.EraseBool("Windward.S2.GeometryReport");
                SessionState.EraseBool("Windward.S2.GeometryExtraReport");
                SessionState.EraseBool("Windward.S2.RouteOnlyReport");
            }
        }
        #endregion
        // --------------------------------------------------------
        #region 外部方法
        public static void Launch()
        {
            string reason = Ember.Core.Editor.EmberProjectSetup.GetTemplateSkillExecutionBlockReason("ember-platformer-add-state");
            if (!string.IsNullOrEmpty(reason)) throw new InvalidOperationException(reason);
            if (EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.GetActiveScene().path != "Assets/Game/Scenes/FrameworkScene.unity")
                throw new InvalidOperationException("请在编辑模式打开 FrameworkScene。");
            SessionState.SetBool(ARMED, true); PlayerFormalAcceptance.Launch();
        }
        #endregion
    }
}
