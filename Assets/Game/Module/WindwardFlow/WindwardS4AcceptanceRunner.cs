#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.Camera;
using Ember.Core;
using Ember.UI;
using Game.Entity;
using Game.Module;
using Game.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.WindwardFlow
{
    /// <summary>独立 S4 业务验证，不替代原路线或表现签收。仅存在于专用 Boot 场景。</summary>
    [DefaultExecutionOrder(-32000)]
    public sealed partial class WindwardS4AcceptanceRunner : MonoBehaviour
    {
        [SerializeField] private WindwardLevel _levelA, _levelB;
        private readonly List<string> _checks = new(), _errors = new();
        private readonly List<string> _log = new();
        private string _root, _report;
        private PlayerDataConfig _storage;
        [Serializable] private sealed class Report
        { public string result, failure, storageRoot, diagnostic; public string[] checks, errors, log; }
        private void Awake()
        {
            Application.runInBackground = true;
            _root = UnityEditor.SessionState.GetString("WindwardS4.Root", "");
            _report = UnityEditor.SessionState.GetString("WindwardS4.Report", "");
            string allowed = Path.GetFullPath(Path.Combine(Application.dataPath, "../Library/WindwardS4")) + Path.DirectorySeparatorChar;
            if (string.IsNullOrEmpty(_root) || !Path.GetFullPath(_root).StartsWith(allowed, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("S4 requires an explicitly isolated storage root.");
            var previous = PlayerLabEditorBridge.Prepare;
            PlayerLabEditorBridge.Prepare = () =>
            {
                previous?.Invoke();
                _storage = ScriptableObject.CreateInstance<PlayerDataConfig>();
                _storage.Configure("WindwardS4", WindwardFlowModule.DATA_TYPE, new[] { 0 });
                PlayerDataModule.Instance.SetConfigurationForNextInit(_storage, _root);
            };
            Application.logMessageReceived += Log;
        }
        private void Log(string message, string stack, LogType type)
        {
            if (type is LogType.Error or LogType.Exception or LogType.Assert) _errors.Add(message + "\n" + stack);
            if (_log.Count == 80) _log.RemoveAt(0);
            _log.Add(type + ": " + message);
        }
        private static string Diagnostic()
        {
            var fsm = GameLauncher.IsValid ? GameLauncher.Instance.Fsm : null;
            var scenes = Enumerable.Range(0, SceneManager.sceneCount).Select(i => SceneManager.GetSceneAt(i).name);
            return "fsm=" + fsm?.Current?.Name + "; transitioning=" + fsm?.IsTransitioning +
                "; scenes=" + string.Join(",", scenes) + "; timeScale=" + Time.timeScale +
                "; frame=" + Time.frameCount + "; storage=" + PlayerDataModule.Instance.State;
        }
        private void OnDestroy()
        { Application.logMessageReceived -= Log; if (_storage != null) Destroy(_storage); }
        private void Start()
        { if (UnityEditor.SessionState.GetBool("WindwardS4.Manual", false)) StartManual().Forget(); else Run().Forget(); }
        private async UniTask WaitForBoot()
        {
            // Initial asset/Editor work can consume the wall deadline before the third player frame.
            // Bound that startup separately; never turn a frame stall into an unbounded wait.
            double started = Time.realtimeSinceStartupAsDouble;
            int firstFrame = Time.frameCount;
            while (Time.frameCount - firstFrame < 10)
            {
                if (Time.realtimeSinceStartupAsDouble - started > 120)
                    throw new TimeoutException("Boot warmup exceeded 120s: " + Diagnostic());
                await UniTask.NextFrame(this.GetCancellationTokenOnDestroy());
            }
            _log.Add("Boot warmup: seconds=" + (Time.realtimeSinceStartupAsDouble - started) +
                "; frames=" + (Time.frameCount - firstFrame));
            await Wait(() => GameLauncher.IsValid && GameLauncher.Instance.Fsm != null &&
                GameLauncher.Instance.Fsm.Is<MainState>() && !GameLauncher.Instance.Fsm.IsTransitioning, "Boot Main");
        }
        private void Check(bool value, string label)
        { if (!value) throw new InvalidOperationException(label); _checks.Add(label); }
        private async UniTask Wait(Func<bool> predicate, string label)
        {
            double end = Time.realtimeSinceStartupAsDouble + 30;
            while (!predicate())
            {
                if (Time.realtimeSinceStartupAsDouble > end) throw new TimeoutException(label + ": " + WindwardFlowModule.Instance.LastError + "; " + Diagnostic());
                await UniTask.Yield(this.GetCancellationTokenOnDestroy());
            }
        }
        private static T Find<T>(Scene scene) where T : Component
            => scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<T>(true)).First();
        private static void Place(PlayerController player, Vector2 position)
        {
            player.Context.Motor.Body.position = position;
            player.Context.Motor.Body.linearVelocity = Vector2.zero;
            Physics2D.SyncTransforms();
        }
        private void CameraBound(string id)
        {
            var camera = EmberCameraManager.Instance.GetCamera("windward-s4-" + id);
            Check(camera != null && camera.Follow == PlayerModule.Instance.Controller.transform &&
                EmberCameraManager.Instance.ActiveCamera == camera, id + " camera follows committed player");
        }
        private async UniTask OriginalCheckpoints()
        {
            string[] names = { "Rest", "StickerBehind", "AboveMantis", "Crossroad" };
            float[] tops = { 95.75f, 80.75f, 176.75f, 119.75f };
            var flow = WindwardFlowModule.Instance;
            for (int i = 0; i < names.Length; i++)
            {
                var level = UnityEditor.AssetDatabase.LoadAssetAtPath<WindwardLevel>(
                    "Assets/Game/Development/Windward/S4/OriginalCheckpoints/" + names[i] + "Level.asset");
                Check(i == 0 ? await flow.StartNewAsync(level) : await flow.EnterAsync(level), names[i] + " formal entry: " + flow.LastError);
                var player = PlayerModule.Instance.Controller;
                var life = flow.Active;
                var checkpoint = Find<WindwardCheckpoint>(player.gameObject.scene);
                Place(player, checkpoint.RecoveryPosition);
                await Wait(() => life.Recovery.Checkpoint.CheckpointId == checkpoint.CheckpointId &&
                    player.Context.JumpWindow.HasGroundSupport, names[i] + " original trigger activation and initial landing");
                Check(life.Recovery.Checkpoint.Player.Position == checkpoint.RecoveryPosition,
                    names[i] + " baseline uses original origin, not grounded position");
                int commits = 0; Vector2 committed = default;
                Action<PlayerController> observer = p => { commits++; committed = p.Context.Motor.Position; };
                PlayerModule.Instance.SessionCommitted += observer;
                var trap = Find<EntityContactTrap>(player.gameObject.scene);
                int deaths = flow.Clock.Deaths;
                try
                {
                    trap.transform.position = player.Context.Motor.Position; Physics2D.SyncTransforms();
                    await Wait(() => flow.Clock.Phase == WindwardRunPhase.Dying, names[i] + " lethal contact");
                    trap.transform.position = new Vector2(-600, 0);
                    await Wait(() => life.CompletedRecoveries == 1, names[i] + " recovery");
                }
                finally { PlayerModule.Instance.SessionCommitted -= observer; }
                Check(commits == 1 && Vector2.Distance(committed, checkpoint.RecoveryPosition) < .02f,
                    names[i] + " one recovery commits at exact original origin: " + committed);
                await Wait(() => player.Context.JumpWindow.HasGroundSupport, names[i] + " post-recovery landing");
                var landed = player.Context.Motor.Position;
                var body = player.Context.Motor.Body;
                var physical = body.GetComponentsInChildren<Collider2D>().Where(c => c.enabled && !c.isTrigger && c.attachedRigidbody == body).ToArray();
                if (physical.Length == 0) throw new InvalidOperationException("Player has no physical collider.");
                float feet = physical.Min(c => c.bounds.min.y);
                Check(Mathf.Abs(landed.x - checkpoint.RecoveryPosition.x) < .1f && Mathf.Abs(feet - tops[i]) < .08f,
                    names[i] + " lands on source generated platform: pivot=" + landed + "; feet=" + feet + "; expectedTop=" + tops[i]);
                Check(player.IsRunning && player.Context.Health.Current > 0 && flow.Clock.Deaths == deaths + 1 && !life.Recovery.IsBlocked,
                    names[i] + " control and health restored; death counted once");
                var camera = EmberCameraManager.Instance.GetCamera("windward-original-" + names[i]);
                Check(camera != null && camera.Follow == player.transform && EmberCameraManager.Instance.ActiveCamera == camera,
                    names[i] + " camera follows restored player");
            }
            Check(await flow.SaveAndReturnAsync(), "original checkpoint sequence save and exit");
            Check(_errors.Count == 0, "no original checkpoint runtime errors");
        }
        private async UniTask LifePresentation()
        {
            var flow = WindwardFlowModule.Instance;
            Check(await flow.StartNewAsync(_levelA), "life candidate formal entry: " + flow.LastError);
            var player = PlayerModule.Instance.Controller; var life = flow.Active;
            await Wait(() => life.PresentationReady, "formal EUI wipe ready");
            Check(player.ObservationGraph.Nodes.Any(n => n.Id == "windward-rebirth") && !life.IsRebirthing,
                "fresh entry routes to original movement, not rebirth");
            var checkpoint = Find<WindwardCheckpoint>(player.gameObject.scene);
            Place(player, checkpoint.RecoveryPosition);
            await Wait(() => player.Context.JumpWindow.HasGroundSupport && life.Recovery.Checkpoint.CheckpointId == checkpoint.CheckpointId, "life setup landing");
            var trap = Find<EntityContactTrap>(player.gameObject.scene);
            var animator = player.GetComponentInChildren<Animator>();
            var sprite = player.GetComponentInChildren<PlayerAnimationView>().Sprite;
            var candidate = UnityEditor.AssetDatabase.LoadAssetAtPath<PlayerScheme>("Assets/Game/Development/Windward/S4/Life/Scheme.asset");
            var deathClip = candidate.Animation.Slots.Single(s => s.NodeId == "life.dead").Clip;
            var rebirthClip = candidate.Animation.Slots.Single(s => s.NodeId == "windward-rebirth").Clip;
            var deathCamera = EmberCameraManager.Instance.GetCamera("windward-s4-A");
            var impulseListener = deathCamera.GetComponent<Unity.Cinemachine.CinemachineImpulseListener>();
            Check(impulseListener != null && impulseListener.enabled && impulseListener.ChannelMask == 1,
                "death camera listener enabled on matching channel");
            trap.transform.position = player.Context.Motor.Position; Physics2D.SyncTransforms();
            await Wait(() => flow.Clock.Phase == WindwardRunPhase.Dying, "life lethal trigger");
            Check(life.DeathSounds == 1 && player.CurrentStateId == "life.dead", "death state and sound once");
            Check(life.DeathImpulses == 1 && life.LastDeathImpulse == new Vector3(.5f, .5f, 0), "original death impulse committed once");
            await Wait(() => deathCamera.State.PositionCorrection.sqrMagnitude > .00000001f,
                "actual death camera impulse response");
            Check(EmberCameraManager.Instance.ActiveCamera == deathCamera,
                "active death camera receives impulse: " + deathCamera.State.PositionCorrection);
            await UniTask.Delay(TimeSpan.FromSeconds(.12), cancellationToken: this.GetCancellationTokenOnDestroy());
            Check(animator.GetCurrentAnimatorClipInfo(0).Any(c => c.clip == deathClip) && sprite.sprite != null,
                "real Animator plays bound death clip: " + string.Join(",", animator.GetCurrentAnimatorClipInfo(0).Select(c => c.clip.name)) + "; sprite=" + sprite.sprite?.name);
            await Wait(() => animator.GetCurrentAnimatorStateInfo(0).normalizedTime * deathClip.length >= .6f,
                "death animation reaches hidden frames");
            await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate, this.GetCancellationTokenOnDestroy());
            Check(sprite.sprite == null && life.CompletedRecoveries == 0,
                "death hides sprite after original 0.533s; no early completion; animation=" +
                animator.GetCurrentAnimatorStateInfo(0).normalizedTime * deathClip.length + "; death=" + life.DeathElapsed + "; sprite=" + sprite.sprite?.name);
            Check(life.DeathCurtain != null && life.DeathCurtain.State == EUICurtainState.Covering, "framework curtain covers after death lead-in");
            trap.transform.position = new Vector2(-600, 0);
            await Wait(() => life.IsRebirthing, "rebirth committed");
            var origin = player.Context.Motor.Position;
            Check(life.DeathCurtain != null && life.DeathCurtain.State == EUICurtainState.Covered,
                "framework curtain holds covered through checkpoint placement");
            Check(Vector2.Distance(origin, checkpoint.RecoveryPosition) < .03f && player.CurrentStateId == "windward-rebirth" &&
                player.Context.Actions.IsActive && life.RebirthPending && !life.CanActivateCheckpoint,
                "placement immediately enters owned rebirth phase, checkpoint/input action gated");
            await Wait(() => !life.IsWorldRecovery && !life.Recovery.IsBlocked, "checkpoint transaction releases its short pause");
            Check(life.IsRebirthing && Time.timeScale == 1 && PlayerModule.Instance.State == PlayerSessionState.Running,
                "rebirth hold does not globally pause world: timeScale=" + Time.timeScale + "; player=" + PlayerModule.Instance.State);
            bool snapshotRejected = false;
            try { player.Capture(player.gameObject.scene.name); } catch (InvalidOperationException) { snapshotRejected = true; }
            Check(snapshotRejected, "transient rebirth cannot be captured as instantaneous save");
            float elapsed = life.RebirthElapsed;
            using (PlayerModule.Instance.Pause())
            {
                await UniTask.Delay(TimeSpan.FromSeconds(.15), ignoreTimeScale: true, cancellationToken: this.GetCancellationTokenOnDestroy());
                Check(Mathf.Approximately(elapsed, life.RebirthElapsed) && animator.speed == 0, "pause freezes rebirth logic and animation");
            }
            // Real repeated damage during the restored stage must not start a second death.
            trap.transform.position = origin; Physics2D.SyncTransforms();
            await Wait(() => life.RebirthElapsed >= .65f, "rebirth visible frames");
            Check(life.IsRebirthing && Vector2.Distance(origin, player.Context.Motor.Position) < .03f &&
                player.Context.Motor.Body.linearVelocity.sqrMagnitude < .001f, "rebirth holds original point and zero motion");
            Check(life.RebirthSounds == 1 && sprite.sprite != null && animator.GetCurrentAnimatorClipInfo(0).Any(c => c.clip == rebirthClip),
                "original rebirth frames and sound begin after 0.5s hidden hold");
            Check(life.DeathCurtain != null && life.DeathCurtain.State == EUICurtainState.Revealing,
                "framework curtain reveals during owned rebirth");
            Check(player.Context.Health.Current > 0 && flow.Clock.Deaths == 1, "restored-stage repeated contact remains one death");
            trap.transform.position = new Vector2(-600, 0);
            await Wait(() => life.CompletedRecoveries == 1, "rebirth control release");
            Check(life.RebirthElapsed >= WindwardRebirthState.Duration && !life.RebirthPending && !player.Context.Actions.IsActive &&
                player.Context.Effects.Count == 0, "timed exit releases movement and owned protection");
            await Wait(() => player.Context.JumpWindow.HasGroundSupport, "rebirth real landing");
            Check(player.CurrentStateId != "windward-rebirth" && flow.Clock.Phase == WindwardRunPhase.Playing,
                "movement and physical landing resume after stage");
            // One incremental cancellation case, not a replay of the prior business chain.
            trap.transform.position = player.Context.Motor.Position; Physics2D.SyncTransforms();
            await Wait(() => flow.Clock.Deaths == 2, "second death");
            trap.transform.position = new Vector2(-600, 0);
            await Wait(() => life.IsRebirthing, "second rebirth");
            await Wait(() => !life.IsWorldRecovery && !life.Recovery.IsBlocked,
                "second checkpoint transaction releases before menu exit");
            var oldContext = player.Context;
            Check(await flow.SaveAndReturnAsync(), "exit during rebirth saves baseline and cancels scene-owned phase: " + flow.LastError);
            Check(!oldContext.Actions.IsActive && oldContext.Effects.IsDisposed && flow.Active == null && Time.timeScale == 1,
                "exit releases action/effects/world pause without stale owner");
            Check(_errors.Count == 0, "no life presentation runtime errors");
        }
        private async UniTaskVoid Run()
        {
            string failure = null;
            try
            {
                await WaitForBoot();
                var flow = WindwardFlowModule.Instance;
                if (UnityEditor.SessionState.GetBool("WindwardS6.Ending", false)) { await S6EndingAcceptance(); return; }
                if (UnityEditor.SessionState.GetBool("WindwardS6.Menu", false)) { await S6MenuAcceptance(); return; }
                if (UnityEditor.SessionState.GetBool("Windward.ReviewDelta", false)) { await ReviewDelta(); return; }
                if (UnityEditor.SessionState.GetBool("WindwardS5.WorldSticker", false)) { await WorldStickerAcceptance(); return; }
                if (UnityEditor.SessionState.GetBool("WindwardS5.Presentation", false)) { await S5PresentationAcceptance(); return; }
                if (UnityEditor.SessionState.GetBool("WindwardS5.ForestPickups", false)) { await ForestPickupAcceptance(); return; }
                if (UnityEditor.SessionState.GetBool("WindwardS5.FlagEditor", false)) { await FlagEditorAcceptance(); return; }
                if (UnityEditor.SessionState.GetBool("WindwardS5.Pickup", false))
                { await StickerPickupAcceptance(); return; }
                if (UnityEditor.SessionState.GetBool("WindwardS4.Curtain", false))
                { await CurtainAcceptance(); return; }
                if (UnityEditor.SessionState.GetBool("WindwardS4.CombinationDeath", false))
                { await CombinationDeath(); return; }
                if (UnityEditor.SessionState.GetBool("WindwardS4.ProductProgress", false))
                { await ProductProgress(); return; }
                if (UnityEditor.SessionState.GetBool("WindwardS4.FormalEntries", false))
                { await FormalEntries(); return; }
                if (UnityEditor.SessionState.GetBool("WindwardS4.RoomPresentation", false))
                { await RoomPresentation(); return; }
                if (UnityEditor.SessionState.GetBool("WindwardS4.SafePlatforms", false))
                { await SafePlatforms(); return; }
                if (UnityEditor.SessionState.GetBool("WindwardS4.WorldPolicy", false))
                { await WorldPolicy(); return; }
                if (UnityEditor.SessionState.GetBool("WindwardS4.Lifecycle", false))
                { await Lifecycle(); return; }
                if (UnityEditor.SessionState.GetBool("WindwardS4.LifePresentation", false))
                { await LifePresentation(); return; }
                if (UnityEditor.SessionState.GetBool("WindwardS4.OriginalCheckpoints", false))
                { await OriginalCheckpoints(); return; }
                if (UnityEditor.SessionState.GetBool("WindwardS4.ResumeOnly", false))
                {
                    Check(flow.Active == null && flow.RunId == null && !PlayerModule.Instance.HasSession,
                        "new Play/domain session has no in-memory run or player");
                    var disk = await flow.ReadAsync();
                    Check(disk.LevelId == _levelB.LevelId && disk.Project.deaths == 1, "prior committed B and death count read from existing disk store");
                    Check(await flow.ContinueAsync(_levelB), "new-session resume: " + flow.LastError);
                    var resumed = PlayerModule.Instance.Controller;
                    Check(flow.RunId == disk.RunId && flow.Clock.Deaths == disk.Project.deaths &&
                        flow.Clock.Seconds >= disk.Project.challengeSeconds, "saved run identity and statistics preserved");
                    Check(Vector2.Distance(resumed.Context.Motor.Position, disk.Checkpoint.Player.Position) < .2f,
                        "new-session placement uses saved checkpoint");
                    await Wait(() => resumed.Context.JumpWindow.HasGroundSupport, "new-session landing");
                    CameraBound("B");
                    Check(resumed.IsRunning && resumed.Context.Health.Current > 0, "new-session control and life restored");
                    Check(await flow.SaveAndReturnAsync(), "new-session save and exit");
                    Check(_errors.Count == 0, "no new-session runtime errors");
                    return;
                }
                Check(await flow.StartNewAsync(_levelA), "formal A entry: " + flow.LastError);
                Check(flow.LastSaveSucceeded, "entry checkpoint saved to isolated slot");
                CameraBound("A");
                var player = PlayerModule.Instance.Controller;
                var life = flow.Active;
                var sceneA = player.gameObject.scene;
                await Wait(() => player.Context.JumpWindow.HasGroundSupport, "A landing");
                double start = flow.Clock.Seconds;
                await UniTask.Delay(300, ignoreTimeScale: true);
                Check(flow.Clock.Seconds > start + .1, "challenge time advances");
                var checkpoint = Find<WindwardCheckpoint>(sceneA);
                Place(player, checkpoint.RecoveryPosition);
                await Wait(() => life.Recovery.Checkpoint.CheckpointId == checkpoint.CheckpointId &&
                    player.Context.JumpWindow.HasGroundSupport, "safe checkpoint activation and landing");
                Check(flow.Clock.Region == WindwardRegionKind.Safe, "explicit safe region selected");
                start = flow.Clock.Seconds; float worldTime = Time.time;
                await UniTask.Delay(350, ignoreTimeScale: true);
                Check(Math.Abs(flow.Clock.Seconds - start) < .02 && Time.time > worldTime + .1f && Time.timeScale > 0,
                    "safe stay stops timer while world continues");
                // Arrange only the hazard position; lethal damage goes through the real contact/hit pipeline.
                Place(player, checkpoint.RecoveryPosition + Vector2.right * 20);
                life.RefreshRegion();
                var trap = Find<EntityContactTrap>(sceneA);
                trap.transform.position = player.Context.Motor.Position;
                Physics2D.SyncTransforms();
                int deaths = flow.Clock.Deaths; start = flow.Clock.Seconds;
                await Wait(() => flow.Clock.Phase == WindwardRunPhase.Dying, "real trap death");
                await UniTask.Delay(200, ignoreTimeScale: true);
                Check(flow.Clock.Deaths == deaths + 1 && flow.Clock.Seconds > start + .1, "one death; challenge death time counts");
                trap.transform.position = new Vector2(-600, 0);
                await Wait(() => life.CompletedRecoveries == 1 && flow.Clock.Phase == WindwardRunPhase.Playing, "T04 recovery");
                await Wait(() => player.Context.JumpWindow.HasGroundSupport, "checkpoint landing after death");
                Check(Mathf.Abs(player.Context.Motor.Position.x - checkpoint.RecoveryPosition.x) < .1f &&
                    player.Context.Health.Current > 0 && player.IsRunning && !life.Recovery.IsBlocked,
                    "checkpoint restores original x, health, grounded control and releases recovery pause");
                CameraBound("A");
                Check(flow.Clock.Deaths == deaths + 1 && flow.Clock.Region == WindwardRegionKind.Safe, "death deduplicated; placement reclassifies region");
                Check(await flow.SaveAsync(), "checkpoint save: " + flow.LastError);
                var saved = await flow.ReadAsync();
                Check(saved.Checkpoint.Player.Position == checkpoint.RecoveryPosition && saved.Project.deaths == deaths + 1,
                    "disk record holds checkpoint origin and death count");
                Check(await flow.SaveAndReturnAsync(), "save and return: " + flow.LastError);
                Check(!sceneA.isLoaded && player == null && EmberCameraManager.Instance.GetCamera("windward-s4-A") == null,
                    "exit releases player, scene and camera");
                Check(await flow.ContinueAsync(_levelA), "continue from disk: " + flow.LastError);
                CameraBound("A");
                player = PlayerModule.Instance.Controller;
                Check(Mathf.Abs(player.Context.Motor.Position.x - saved.Checkpoint.Player.Position.x) < .1f,
                    "continue uses saved checkpoint");
                var oldPlayer = player; var oldScene = player.gameObject.scene;
                // Trigger the wired business exit; no direct EnterAsync call for this transition.
                Place(player, Find<WindwardExit>(oldScene).transform.position);
                await Wait(() => flow.Level == _levelB && !flow.IsTransitioning, "exit A to B");
                CameraBound("B");
                Check(oldPlayer == null && !oldScene.isLoaded && EmberCameraManager.Instance.GetCamera("windward-s4-A") == null,
                    "exit transition releases old ownership");
                Check(flow.LastSaveSucceeded && (await flow.ReadAsync()).LevelId == _levelB.LevelId, "B committed then saved");
                Check(await flow.SaveAndReturnAsync(), "B save and return");
                Check(_errors.Count == 0, "no runtime errors");
            }
            catch (Exception error) { failure = error.ToString(); }
            finally
            {
                if (!string.IsNullOrEmpty(_report))
                    File.WriteAllText(_report, JsonUtility.ToJson(new Report { result = failure == null ? "PASSED" : "FAILED",
                        failure = failure, storageRoot = _root, diagnostic = Diagnostic(), checks = _checks.ToArray(), errors = _errors.ToArray(), log = _log.ToArray() }, true));
                UnityEditor.EditorApplication.isPlaying = false;
            }
        }
    }
}
#endif
