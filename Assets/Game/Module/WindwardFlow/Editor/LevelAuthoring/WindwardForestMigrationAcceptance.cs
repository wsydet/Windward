using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.LevelAuthoring.Editor;
using Game.Entity;
using Game.Player;
using Game.Player.Editor;
using Game.WindwardPlayer;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using K = UnityEngine.InputSystem.Key;

namespace Game.WindwardFlow.Editor
{
    /// <summary>M1显式验收驱动；只提交真实输入和读取状态，不写玩家位置、资格、生命或机关。</summary>
    [InitializeOnLoad]
    public static partial class WindwardForestMigrationAcceptance
    {
        private const string Key = "Windward.ForestMigration.M1.";
        private const string Root = "Assets/Game/Development/Windward/LevelAuthoring/ForestAbilityMigration20261031";
        public const string Evidence = "docs/implementation/evidence/forest-m1-20261031-r3";
        private const string Grant = "forest.unlock.wall-tech.v1";
        private const string GateDiagnostic = "T03-T07-right-checkpoint-diagnostic";
        private const string GatePositionDiagnostic = "T03-T07-before-gate-position-diagnostic";
        private static readonly string[] Allowed = { "T01", "T02", "T06", "T03-T07", GateDiagnostic, GatePositionDiagnostic, "T08-default", "T08-low" };
        private static readonly List<object> Checks = new();
        private static readonly HashSet<string> Launches = new(), Contacts = new();
        private static readonly HashSet<string> WallStates = new();
        private static readonly List<(WindwardMushroom source, Action<PlayerLaunchTarget2D> callback)> Hooks = new();
        private static Keyboard _keyboard;
        private static InputActionAsset _actions;
        private static InputAction _jumpAction;
        private static Action<InputAction.CallbackContext> _jumpHook;
        private static InputDevice[] _devices;
        private static PlayerController _player;
        private static WindwardRoomChapterParticipant _chapter;
        private static WindwardFlagSession _flag;
        private static Action<float, float> _healthHook;
        private static string _phase, _run, _playerId;
        private static double _began, _phaseAt, _phaseWallAt, _sampleAt, _gameBegan, _inputAt;
        private static float _initialX, _initialY, _maxY, _recoveryX;
        private static int _initialUses, _maxGenerated, _minUses, _wallContacts, _wallRequests, _wallStates, _airWallPresses, _wallSlideIntents, _step, _waveMark;
        private static bool _groundJump, _spentRejected, _refreshed, _sawUnlock, _sawMushroom, _sawEarlyF, _sawDeath;
        private static bool _initialized;
        private static K[] _sent = Array.Empty<K>();
        private static string Case => SessionState.GetString(Key + "Case", "");
        private static bool IsChain => Case == "T06" || Case.StartsWith("T03-T07", StringComparison.Ordinal);
        public static string Output => SessionState.GetString(Key + "Output", "");
        public static string Status => string.IsNullOrEmpty(Case) ? "idle" : SessionState.GetBool(Key + "Stopping", false) ? "stopping" : _initialized ? Case + "/" + _phase : "waiting-ready";
        static WindwardForestMigrationAcceptance() => EditorApplication.update += () => { if (!EditorApplication.isPlaying) Tick(); };
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InstallFrameDriver()
        { if (!string.IsNullOrEmpty(Case)) PlayerLoopHelper.AddAction(PlayerLoopTiming.Update, new FrameDriver()); }
        private sealed class FrameDriver : IPlayerLoopItem
        {
            public bool MoveNext() { if (!EditorApplication.isPlaying) return false; Tick(); return !string.IsNullOrEmpty(Case); }
        }

        public static string Start(string selected)
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardForestMigrationAcceptance.Start");

            if (!Allowed.Contains(selected)) throw new ArgumentException("只可选择本批M1固定用例。");
            if (!string.IsNullOrEmpty(Case) || EditorApplication.isPlayingOrWillChangePlaymode || EmberLevelTrialSession.Active || WindwardLevelAuthoringAdapter.Instance.IsCleaning)
                throw new InvalidOperationException("等待原试玩和清理结束。");
            string output = Evidence + "/" + selected + "-" + DateTime.UtcNow.ToString("HHmmss") + "-" + Guid.NewGuid().ToString("N");
            Directory.CreateDirectory(output);
            SessionState.SetString(Key + "Case", selected); SessionState.SetString(Key + "Output", output);
            SessionState.SetString(Key + "Started", DateTime.UtcNow.ToString("O")); SessionState.SetBool(Key + "Stopping", false);
            SessionState.SetBool(Key + "BackgroundBefore", Application.runInBackground);
            SessionState.SetInt(Key + "FpsBefore", Application.targetFrameRate);
            Application.runInBackground = true; Application.targetFrameRate = 60;
            string preset = selected.StartsWith("T08") ? "FirstStep_Default_Ready" : selected == "T02" ? "JumpMushroom_Bottom_Spent" : "JumpMushroom_Bottom_Ready";
            var level = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root + "/Trials/" + preset + "/Level.asset"));
            string checkpoint = selected == "T08-low" ? "forest/6271823672192556911/6271823670815076622/checkpoint-9025530827235013759" : selected == GateDiagnostic ? "forest/172335416/checkpoint-9025530827235013759" : null;
            Vector2 point = selected == GatePositionDiagnostic ? level.RoomTrial.graph.Room(level.RoomTrial.startRoom).Port("Right/2").spawn : Vector2.zero;
            Write("request.json", new { selected, preset, checkpoint, diagnostic = selected == GateDiagnostic || selected == GatePositionDiagnostic,
                entryApi = selected == GatePositionDiagnostic ? "EmberLevelTrialSession.Start Position; original Right/2 coordinate only, not after-port eligibility" : "WindwardRoomGraphWindow.Start",
                diagnosticPosition = selected == GatePositionDiagnostic ? new { x = point.x, y = point.y } : null,
                utc = DateTime.UtcNow.ToString("O"), level = AssetDatabase.GetAssetPath(level), hash = AssetDatabase.GetAssetDependencyHash(AssetDatabase.GetAssetPath(level)).ToString(),
                runtime = typeof(WindwardRoomDefinition).Assembly.ManifestModule.ModuleVersionId, editor = typeof(WindwardForestMigrationAcceptance).Assembly.ManifestModule.ModuleVersionId,
                scope = "Authorized M1 only; no M3/build/adoption. Isolation created by formal entry before Init." });
            try
            {
                if (selected == GatePositionDiagnostic)
                    EmberLevelTrialSession.Start(WindwardLevelAuthoringAdapter.Instance.Discover().Single(d => d.configuration == level), EmberLevelStartMode.Position, point);
                else WindwardRoomGraphWindow.Start(level, checkpoint);
            }
            catch (Exception error) { Write("start-failure.json", new { error = error.ToString() }); RestorePacing(); SessionState.EraseString(Key + "Case"); throw; }
            return output;
        }
        private static void Write(string file, object value) => File.WriteAllText(Output + "/" + file, Newtonsoft.Json.JsonConvert.SerializeObject(value, Newtonsoft.Json.Formatting.Indented));
        private static void Assert(bool condition, string label)
        {
            Checks.Add(new { passed = condition, label, elapsed = EditorApplication.timeSinceStartup - _began });
            if (!condition) throw new InvalidOperationException(label);
        }
        private static void Milestone(string id, bool passed, string detail)
        { Write(id + "-result.json", new { id, passed, detail, frame = Snapshot(), wallStates = WallStates.ToArray(), note = "Requires this run's successful formal cleanup; other milestones remain independent." }); }
        private static void Phase(string phase) { _phase = phase; _phaseAt = Time.time; _phaseWallAt = EditorApplication.timeSinceStartup; _settledAt = -1; _pulseUntil = _restUntil = 0; }
        private static void Press(params K[] keys) { _sent = keys; InputSystem.QueueStateEvent(_keyboard, new KeyboardState(keys)); }
        public static void Hold(string keys, float seconds = 1)
        {
            if (!_initialized || _inputAt <= 0 || SessionState.GetBool(Key + "Stopping", false) || seconds <= 0 || seconds > 5) throw new InvalidOperationException("需活跃且已开始输入的验收，单段输入0—5秒。");
            SessionState.SetString(Key + "Override", keys ?? "");
            SessionState.SetString(Key + "Until", (EditorApplication.timeSinceStartup + seconds).ToString("R", CultureInfo.InvariantCulture));
            Phase("manual");
        }
        public static void Resume(string phase)
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardForestMigrationAcceptance.Resume");
 if (!_initialized) throw new InvalidOperationException("未就绪。"); SessionState.EraseString(Key + "Until"); Phase(phase); }
        public static void BeginInputs()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardForestMigrationAcceptance.BeginInputs");

            if (!_initialized || _phase != "await-input-start" || !EditorApplication.isPlaying || !WindwardLevelAuthoringAdapter.Instance.TrialReady || SessionState.GetBool(Key + "Stopping", false))
                throw new InvalidOperationException("需正式Ready且等待显式输入开始的本批验收。");
            _inputAt = EditorApplication.timeSinceStartup;
            Write("input-start.json", new { utc = DateTime.UtcNow.ToString("O"), readyWait = _inputAt - _began, frame = Snapshot() });
            Phase("entry-settle");
        }
        public static void Stop(string reason = "explicit stop") => Finish(false, reason);
        public static object Observe() => !_initialized || _player?.Context == null || SessionState.GetBool(Key + "Stopping", false) ? new { status = Status } : Snapshot();
        private static void Initialize()
        {
            _player = PlayerModule.Instance.Controller; _chapter = UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>(); _flag = _player.GetComponent<WindwardFlagActor>().Session;
            string storage = PlayerDevelopmentEnvironment.StorageRoot;
            if (string.IsNullOrEmpty(storage) || !Path.GetFullPath(storage).StartsWith(Path.GetFullPath("Library/PlayerFormalAcceptance") + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("未建立本次正式隔离库。");
            _actions = Game.Input.GameInputModule.Instance.Service.GetChannel("gameplay").GetAction("Direction").actionMap.asset;
            _devices = _actions.devices?.ToArray(); _keyboard = InputSystem.AddDevice<Keyboard>("Windward M1 real input"); _actions.devices = new InputDevice[] { _keyboard };
            Checks.Clear(); Launches.Clear(); Contacts.Clear(); WallStates.Clear();
            _began = EditorApplication.timeSinceStartup; _gameBegan = Time.time; _sampleAt = 0; _inputAt = 0;
            _run = WindwardFlowModule.Instance.RunId; _playerId = _player.GetEntityId().ToString();
            _initialX = _player.Context.Motor.Position.x; _initialY = _maxY = _player.Context.Motor.Position.y;
            _initialUses = _minUses = _flag.RemainingUses; _maxGenerated = _wallContacts = _wallRequests = _wallStates = _step = 0;
            _airWallPresses = _wallSlideIntents = 0;
            _jumpAction = _actions.FindAction("Gameplay/Primary", true);
            _jumpHook = _ =>
            {
                if (!_initialized || _player?.Context == null || _player.Context.JumpWindow.HasGroundSupport || _player.Context.JumpWindow.CanJump || _player.Context.ContactWall == 0) return;
                _airWallPresses++;
                var p = _player.Context.Motor.Position;
                File.AppendAllText(Output + "/air-wall-presses.ndjson", Newtonsoft.Json.JsonConvert.SerializeObject(new { time = Time.time, x = p.x, y = p.y, wall = _player.Context.ContactWall, state = _player.CurrentStateId, jumpEligibility = _player.Context.Abilities.Query("wall-jump").ToString() }) + "\n");
            };
            _jumpAction.performed += _jumpHook;
            _groundJump = _spentRejected = _refreshed = _sawUnlock = _sawMushroom = _sawEarlyF = _sawDeath = false;
            _routeStep = 0; _routeY = 0;
            foreach (var mushroom in UnityEngine.Object.FindObjectsByType<WindwardMushroom>())
            { var source = mushroom; Action<PlayerLaunchTarget2D> callback = _ => Launches.Add(source.name); source.Launched += callback; Hooks.Add((source, callback)); }
            _healthHook = (_, health) => { if (health <= 0) CaptureContacts(); }; _player.Context.Health.Changed += _healthHook;
            _initialized = true;
            Phase("await-input-start");
            if (Case == GatePositionDiagnostic)
                Assert(_chapter.ActualAllowedAbilities.SequenceEqual(new[] { WindwardAbilityPlan.FlagWave }) &&
                    WindwardFlowModule.Instance.ReadRoomAbilityProgress().Events.Length == 0 && _chapter.UnlockCommits == 0,
                    "独立Position诊断入口实际before F，无after事件种子；不证明Bottom主路或正式取得资格");
            Write("entry.json", new { storage, run = _run, player = _playerId, initialUses = _initialUses, frame = Snapshot() });
        }
        private static void CaptureContacts()
        {
            if (_player?.Context == null) return;
            foreach (var trap in UnityEngine.Object.FindObjectsByType<EntityContactTrap>())
                if (trap.Shape != null && trap.Shape.Distance(_player.Context.Sensors.Shape).isOverlapped) Contacts.Add(trap.StableId);
        }
        private static object Snapshot()
        {
            var flow = WindwardFlowModule.Instance; var p = _player.Context.Motor.Position; var life = flow.Active;
            var progress = flow.ReadRoomAbilityProgress(); var presentation = UnityEngine.Object.FindAnyObjectByType<WindwardRoomPresentation>();
            var powers = _player.Context.CapturePowerSnapshot();
            return new { elapsed = EditorApplication.timeSinceStartup - _began, frame = Time.frameCount, gameTime = Time.time, gameDelta = Time.deltaTime, fixedDelta = Time.fixedDeltaTime, phase = _phase, keys = _sent.Select(k => k.ToString()).ToArray(),
                x = p.x, y = p.y, vx = _player.Context.Motor.Velocity.x, vy = _player.Context.Motor.Velocity.y, ground = _player.Context.JumpWindow.HasGroundSupport,
                wall = _player.Context.ContactWall, jumpRequested = _player.Context.Input.JumpRequested, freshJumpRequested = _player.Context.Input.FreshJumpRequested, direction = _player.Context.Input.Horizontal, facesRight = _player.Context.Facing.FacesRight,
                state = _player.CurrentStateId, _player.IsRunning, _player.Context.CanStartWallJump, _player.Context.CanContinueWallSlide,
                player = _player.GetEntityId().ToString(), run = flow.RunId, flagSession = System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(_flag),
                room = _chapter.CurrentRoom, checkpointRoom = _chapter.CheckpointRoom, loaded = _chapter.LoadedRoomIds, _chapter.Crossings, _chapter.UnlockCommits,
                expected = _chapter.ExpectedAllowedAbilities, actual = _chapter.ActualAllowedAbilities, owned = progress?.Owned, events = progress?.Events,
                _flag.RemainingUses, _flag.CanWave, _flag.InAction, _flag.ActionElapsed, _flag.GeneratedCount, _flag.WaveUnlocked,
                wallPowers = Enumerable.Range(0, powers.AbilityCount).Select(powers.GetAbility).Where(a => a.Id.Contains("wall")).Select(a => new { a.Id, a.IsOpen }).ToArray(),
                health = _player.Context.Health.Current, life.IsDying, life.IsRebirthing, life.CompletedRecoveries, checkpoint = life.Recovery.Checkpoint?.CheckpointId,
                camera = presentation?.Current?.SourceId, musicStarts = presentation?.MusicStarts, players = UnityEngine.Object.FindObjectsByType<PlayerController>().Length,
                chapterOwner = _chapter.GetEntityId().ToString(), mainCamera = Camera.main == null ? null : Camera.main.GetEntityId().ToString(),
                presentationOwners = UnityEngine.Object.FindObjectsByType<WindwardRoomPresentation>().Select(owner => owner.GetEntityId().ToString()).ToArray(),
                presentationReleased = presentation?.Released,
                backgroundActive = presentation?.Background != null && presentation.Background.enabled && presentation.Background.gameObject.activeInHierarchy,
                signs = UnityEngine.Object.FindObjectsByType<WindwardRoomUnlockZone>().Select(zone => new { zone.name, zone.Available, zone.Completed,
                    root = zone.presentationRoot != null && zone.presentationRoot.activeInHierarchy, pending = zone.pendingVisual != null && zone.pendingVisual.activeInHierarchy,
                    completed = zone.completedVisual != null && zone.completedVisual.activeInHierarchy }).ToArray(),
                gate = UnityEngine.Object.FindObjectsByType<BoxCollider2D>().Where(c => c.name.StartsWith("__RuntimeAbilityGate_")).Select(c => new { c.name, c.enabled, x = c.transform.position.x, y = c.transform.position.y }).ToArray(),
                error = _chapter.LastError, contacts = Contacts.ToArray(), launches = Launches.ToArray() };
        }
        private static void Tick()
        {
            if (string.IsNullOrEmpty(Case)) return;
            try
            {
                if (SessionState.GetBool(Key + "Stopping", false))
                {
                    if (EditorApplication.isPlayingOrWillChangePlaymode || EmberLevelTrialSession.Active || WindwardLevelAuthoringAdapter.Instance.IsCleaning) return;
                    RestorePacing(); // 正式退出流程可能恢复自己的应用快照；最后恢复本用例的进入前值。
                    Write("cleanup.json", new { playing = false, trial = false, cleaning = false, EmberLevelTrialSession.LastError,
                        scenes = Enumerable.Range(0, UnityEngine.SceneManagement.SceneManager.sceneCount).Select(i => UnityEngine.SceneManagement.SceneManager.GetSceneAt(i)).Select(s => new { s.path, s.isDirty }).ToArray(),
                        players = UnityEngine.Object.FindObjectsByType<PlayerController>().Length, testKeyboards = InputSystem.devices.OfType<Keyboard>().Count(k => k.name.Contains("Windward M1")),
                        pacingRestored = Application.runInBackground == SessionState.GetBool(Key + "BackgroundBefore", false) && Application.targetFrameRate == SessionState.GetInt(Key + "FpsBefore", -1) });
                    SessionState.EraseString(Key + "Case"); _initialized = false; return;
                }
                if (!WindwardLevelAuthoringAdapter.Instance.TrialReady)
                {
                    if (DateTime.UtcNow - DateTime.Parse(SessionState.GetString(Key + "Started", ""), null, DateTimeStyles.RoundtripKind) > TimeSpan.FromSeconds(300))
                        throw new TimeoutException("正式入口Ready超时：" + EmberLevelTrialSession.Status);
                    return;
                }
                if (!_initialized) Initialize();
                var flow = WindwardFlowModule.Instance; var life = flow.Active; var p = _player.Context.Motor.Position;
                bool ground = _player.Context.JumpWindow.HasGroundSupport; double now = EditorApplication.timeSinceStartup, elapsed = now - _began, t = Time.time - _phaseAt;
                _flag = _player.GetComponent<WindwardFlagActor>().Session;
                _maxY = Mathf.Max(_maxY, p.y); _minUses = Math.Min(_minUses, _flag.RemainingUses); _maxGenerated = Math.Max(_maxGenerated, _flag.GeneratedCount);
                if (_player.Context.ContactWall != 0 && !ground) { _wallContacts++; if (_sent.Contains(K.Space)) _wallRequests++; }
                if (!ground && _player.Context.ContactWall != 0 && _player.Context.Motor.Velocity.y < 0 && _player.Context.Input.Horizontal * _player.Context.ContactWall > 0) _wallSlideIntents++;
                if (_player.CurrentStateId?.Contains("wall") == true) { _wallStates++; WallStates.Add(_player.CurrentStateId); }
                _groundJump |= _maxY > _initialY + .5f;
                if (now >= _sampleAt) { _sampleAt = now + .05; CaptureContacts(); File.AppendAllText(Output + "/frames.ndjson", Newtonsoft.Json.JsonConvert.SerializeObject(Snapshot()) + "\n"); }
                if (_chapter.LastError != null || flow.RunId != _run || _player.GetEntityId().ToString() != _playerId) throw new InvalidOperationException("会话/玩家/内容所有权异常：" + _chapter.LastError);
                if (_inputAt <= 0 ? elapsed > 300 : now - _inputAt > 180) throw new TimeoutException(_inputAt <= 0 ? "Ready后等待显式开始达到300秒边界。" : "本次输入观察达到180秒边界。");
                if (_phase == "await-input-start") { Press(); return; }
                if (_phase == "entry-settle")
                {
                    Press();
                    if (elapsed > 2 && ground)
                    { _gameBegan = Time.time; Phase(Case == "T06" ? "r3-bottom-approach" : Case == GatePositionDiagnostic ? "gate-hold" : Case == GateDiagnostic ? "gate-diagnostic-jump" : IsChain ? "j-approach" : Case == "T08-low" ? "r3-low-settle" : Case == "T08-default" ? "first-default" : "resources"); }
                    return;
                }
                if (life.IsDying || life.IsRebirthing)
                {
                    CaptureContacts(); _sawDeath = true; Press();
                    if (Case == "T06") throw new InvalidOperationException("T06真实返程触及危险区，保留失败；不拼接旧T07复生或自动重启路线。");
                    if (!IsChain || !_sawUnlock) throw new InvalidOperationException("路线在解锁前触及危险区；保留失败轨迹。");
                    if (_phase != "recover") Phase("recover");
                }
                if (_phase == "manual") { double until = double.Parse(SessionState.GetString(Key + "Until", "0"), CultureInfo.InvariantCulture); Press(now < until ? SessionState.GetString(Key + "Override", "").Split(',', StringSplitOptions.RemoveEmptyEntries).Select(k => Enum.Parse<K>(k)).ToArray() : Array.Empty<K>()); return; }
                if (Case == "T06" && ContinuationChain(t, p, ground)) { }
                else if (Case == "T08-low") ContinuationLow(t, p, ground);
                else if (Case is "T01" or "T02" || IsChain && _phase == "resources") ResourcesCase(Time.time - _gameBegan, p, ground);
                else if (Case.StartsWith("T08")) FirstRoute(t, p, ground);
                else Chain(t, p, ground);
                if (_sawUnlock && WallStates.Any(s => s.Contains("wall-slide")) && WallStates.Any(s => s.Contains("wall-jump")) && !File.Exists(Output + "/T04-result.json"))
                    Milestone("T04", _chapter.UnlockCommits == 1, "真实训练牌成功提交且重复接触仅一次，随后实际进入墙滑和墙跳状态。");
                if (now - _phaseWallAt > 45 && _phase != "recover") throw new TimeoutException("输入步骤未完成：" + _phase);
                if (life.IsDying || life.IsRebirthing)
                {
                    CaptureContacts(); _sawDeath = true; Press();
                    if (!IsChain || !_sawUnlock) throw new InvalidOperationException("路线在解锁前触及危险区；保留失败轨迹。");
                    Phase("recover");
                }
            }
            catch (Exception error) { Finish(false, error.ToString()); }
        }
        private static void ResourcesCase(double t, Vector2 p, bool ground)
        {
            if (Case == "T02")
            {
                if (t < .8) { Press(t > .15 && t < .4 ? new[] { K.J } : Array.Empty<K>()); if (t > .6) _spentRejected = _flag.GeneratedCount == 0 && _flag.RemainingUses == 0; }
                else if (t < 1.1) Press(K.Space);
                else if (t < 2.5) { Press(); _refreshed |= _groundJump && ground && _flag.RemainingUses == 1; }
                else if (t < 2.8) Press(K.J);
                else Press();
                if (t > 4) { Assert(_initialUses == 0 && _spentRejected, "T02 Spent实际挥旗请求被拒绝"); Assert(_groundJump && _refreshed && _maxGenerated == 1, "T02实际起跳落地刷新后仅生成一次挥旗"); Finish(true, null); }
            }
            else
            {
                if (t < .8) Press(t > .15 && t < .35 ? new[] { K.J } : Array.Empty<K>());
                else if (t < 6) Press(t % .65 < .2 ? new[] { K.D, K.Space } : new[] { K.D });
                else Press();
                if (t > 6.5 || _wallContacts > 0 && _wallRequests > 0 && _player.CurrentStateId == "jump" && p.x > _initialX + .5f)
                {
                    Assert(_initialUses == 1 && _maxGenerated > 0 && _minUses == 0, "T01 Ready实际挥旗消耗");
                    Assert(_groundJump && p.x > _initialX + .5f, "T01普通移动和地跳实际执行");
                    Assert(_wallContacts > 0 && _wallRequests > 0 && _wallStates == 0, "T01实际贴墙跳跃/滑墙请求不能执行墙技");
                    Milestone("T01", true, "Ready实际消耗、普通移动/地跳和F墙技拒绝；检查完成后停止此输入段。");
                    Press(); if (IsChain) Phase("j-approach"); else Finish(true, null);
                }
            }
            Assert(_chapter.ActualAllowedAbilities.SequenceEqual(new[] { WindwardAbilityPlan.FlagWave }), "本帧实际F允许集合");
        }
        private static void Chain(double t, Vector2 p, bool ground)
        {
            var flow = WindwardFlowModule.Instance;
            if (_phase.StartsWith("broken-", StringComparison.Ordinal) && _chapter.CurrentRoom == RoomId("FirstStep"))
            { Milestone("T06", _chapter.ActualAllowedAbilities.SequenceEqual(new[] { WindwardAbilityPlan.FlagWave }) && _chapter.HasCompletedGrant(Grant) && flow.ReadRoomAbilityProgress().Owned.Contains("ability/wall-jump"), "同一真实解锁会话Jump→BrokenRoad→FirstStep，F当地屏蔽且owned/事件保留。"); Finish(true, null); return; }
            if (_phase == "gate-diagnostic-jump") { Press(K.Space); if (p.y > 24.5f && !ground) { Phase("gate-jump"); Press(K.D, K.Space); } }
            else if (_phase == "j-approach") { Press(p.x < 32.5f ? t % .55 < .22 ? new[] { K.D, K.Space } : new[] { K.D } : Array.Empty<K>()); if (p.x >= 32.5f && ground && p.y > 26.5f) Phase("j-settle"); }
            else if (_phase == "j-settle") { Press(); if (t > .35) Phase("j-cap"); }
            else if (_phase == "j-cap") { Press(p.x < 35 ? new[] { K.D, K.Space } : t < .22 ? new[] { K.Space } : Array.Empty<K>()); if (Launches.Any(x => x.Contains("/1215955169/"))) Phase("j-launch"); }
            else if (_phase == "j-launch") { Press(K.D); if (p.x >= 38 && p.y > 34 && _flag.CanWave) { _waveMark = _flag.GeneratedCount; Phase("j-turn"); } }
            else if (_phase == "j-turn") { Press(t > .12 && _player.Context.Input.Horizontal < -.5f ? new[] { K.A, K.J, K.Space } : new[] { K.A, K.Space }); if (_flag.GeneratedCount > _waveMark) Phase("j-flight"); }
            else if (_phase == "j-flight") { Press(p.x < 50 ? new[] { K.D } : Array.Empty<K>()); if (p.x > 47 && ground) Phase("j-exit"); }
            else if (_phase == "j-exit") { Press(p.x < 53 ? new[] { K.D } : Array.Empty<K>()); if (p.x >= 53 && ground && p.y < 23) Phase("gate-jump"); }
            else if (_phase == "gate-jump") { Press(K.D, K.Space); if (p.x > 58.5f) Phase("gate-hold"); }
            else if (_phase == "gate-hold")
            {
                if (_player.Context.ContactWall <= 0) Press(K.D);
                else if (!ground) { Press(K.D); Press(K.D, K.Space); } // 提交真实抬起/按下事件，避免把持续按住误记为新墙跳请求。
                else Press(_sent.Contains(K.Space) ? new[] { K.D } : new[] { K.D, K.Space });
                if (t > 1)
                {
                    Milestone("T01-wall-denial", _airWallPresses > 0 && _wallSlideIntents > 0 && _wallStates == 0 && !_chapter.HasCompletedGrant(Grant) &&
                        _chapter.ActualAllowedAbilities.SequenceEqual(new[] { WindwardAbilityPlan.FlagWave }), "before F实际空中贴墙新跳跃按下与向墙下降输入均发生，墙滑/墙跳状态未执行；资源实耗另见T01/T02。");
                    Milestone("T03", !_chapter.HasCompletedGrant(Grant) && _chapter.UnlockCommits == 0 && _chapter.Crossings == 0 && p.x > 58.5f && p.x < 59.2f && _player.Context.ContactWall > 0 &&
                        UnityEngine.Object.FindObjectsByType<BoxCollider2D>().Any(c => c.name == "__RuntimeAbilityGate_Right_2" && c.enabled && !c.isTrigger),
                        Case == GateDiagnostic || Case == GatePositionDiagnostic ? "before F独立实体门诊断；不证明Bottom到门同一主路线，也不证明after端口资格。" : "Bottom F主路实际到达高口；若已触牌则不能据此宣称事件前实体门通过，保留轨迹另诊断。");
                    if (_chapter.HasCompletedGrant(Grant)) { _sawUnlock = true; Phase("sign-repeat"); } else Phase("sign-contact");
                }
            }
            else if (_phase == "sign-contact") { Press(K.A); if (_chapter.HasCompletedGrant(Grant)) { _sawUnlock = true; Assert(_chapter.UnlockCommits == 1 && flow.ReadRoomAbilityProgress().Owned.Contains("ability/wall-jump"), "T04真实接触成功提交W一次"); Phase("sign-repeat"); } }
            else if (_phase == "sign-repeat") { Press(); if (t > .4) { Assert(_chapter.UnlockCommits == 1, "T04持续接触不重复提交"); Milestone("T04-event", flow.ReadRoomAbilityProgress().Owned.Contains("ability/wall-jump"), "真实接触成功提交一次；完整T04另需真实墙滑和墙跳。"); Phase("to-mushroom"); } }
            else if (_phase == "to-mushroom") { Press(p.x < 65 ? new[] { K.D } : Array.Empty<K>()); if (_chapter.CurrentRoom == RoomId("MushroomForest") && p.x >= 64.5f && ground) { _sawMushroom = true; Assert(_chapter.Crossings == 1 && _chapter.HasCompletedGrant(Grant), "T05同会话实际进入MushroomForest"); Milestone("T05-crossing", true, "真实跨口及目标落脚；完整T05另核对镜头/邻接/表现与挥旗Session连续性。"); Phase("back-jump"); } }
            else if (_phase == "back-jump") { Press(t % .55 < .18 ? new[] { K.A, K.Space } : new[] { K.A }); if (_chapter.CurrentRoom == flow.Level.RoomTrial.startRoom && p.x < 59 && ground) Phase(Case == "T06" ? "r3-return-approach" : "back-bottom"); }
            else if (_phase == "back-bottom") { Press(t % .65 < .18 ? new[] { K.A, K.Space } : new[] { K.A }); if (_chapter.CurrentRoom == RoomId("BrokenRoad")) { _sawEarlyF = true; Assert(_chapter.ActualAllowedAbilities.SequenceEqual(new[] { WindwardAbilityPlan.FlagWave }) && flow.ReadRoomAbilityProgress().Owned.Contains("ability/wall-jump"), "T06返程F当地屏蔽但W仍属于本轮"); Phase("return-first"); } }
            else if (_phase == "return-first") Press(K.A);
            else if (_phase == "post-recover-input")
            {
                Press(t < .2 ? new[] { K.D } : Array.Empty<K>());
                if (t > .6)
                {
                    Assert(p.x > _recoveryX + .2f && _player.IsRunning && !_sawEarlyF, "T07完整复生后实际继续移动");
                    Milestone("T07", true, "真实危险柱死亡，完整复生、事件/当地FW/检查点镜头保留，随后实际输入移动。");
                    Phase("return-approach");
                }
            }
            else if (_phase == "return-approach") { Press(p.x > 50.2f ? new[] { K.A } : Array.Empty<K>()); if (p.x <= 50.2f && ground && t > .2) Phase("return-step-settle"); }
            else if (_phase == "return-step-settle") { Press(); if (ground && Mathf.Abs(_player.Context.Motor.Velocity.x) < .2f && t > .25) { _waveMark = _flag.GeneratedCount; Phase("return-step-jump"); Press(K.Space); } }
            else if (_phase == "return-step-jump") { Press(K.Space); if (p.y > 25.7f && !ground) { Phase("return-step-wave"); Press(K.A, K.Space); } }
            else if (_phase == "return-step-wave") { Press(t > .12 && _player.Context.Input.Horizontal < -.5f ? new[] { K.A, K.J, K.Space } : new[] { K.A, K.Space }); if (_flag.GeneratedCount > _waveMark) Phase("return-step-flight"); }
            else if (_phase == "return-step-flight")
            {
                Press(_flag.InAction ? Array.Empty<K>() : p.x > 51.8f ? new[] { K.A } : p.x < 50.6f ? new[] { K.D } : Array.Empty<K>());
                if (ground && p.y > 27) { _waveMark = _flag.GeneratedCount; Phase("return-high-jump"); Press(K.A, K.Space); }
            }
            else if (_phase == "return-high-jump") { Press(K.A, K.Space); if (p.x < 48.4f && p.y > 30.4f) { Phase("return-high-wave"); Press(K.D, K.Space); } }
            else if (_phase == "return-high-wave") { Press(t > .12 && _player.Context.Input.Horizontal > .5f ? new[] { K.D, K.J, K.Space } : new[] { K.D, K.Space }); if (_flag.GeneratedCount > _waveMark) Phase("return-high-flight"); }
            else if (_phase == "return-high-flight") { Press(K.A, K.Space); if (p.x < 38.5f) Phase("return-left"); }
            else if (_phase == "return-left") { Press(p.x > 23.6f ? new[] { K.A } : Array.Empty<K>()); if (p.x < 24 && ground && p.y < 24) Phase("return-bottom-attempt"); }
            else if (_phase == "return-bottom-attempt")
            {
                Press(K.D);
                if (_chapter.CurrentRoom == RoomId("BrokenRoad")) { _sawEarlyF = true; Milestone("T06-local", _chapter.ActualAllowedAbilities.SequenceEqual(new[] { WindwardAbilityPlan.FlagWave }) && flow.ReadRoomAbilityProgress().Owned.Contains("ability/wall-jump"), "实际返回BrokenRoad；完整T06另需继续到FirstStep。"); Phase("broken-return"); }
                else if (t > 5) { Milestone("T06", false, "真实返程已到Bottom前原平台；F/FW不含下穿能力，保留实际移动/下穿请求与实体碰撞结果，未用能力补丁开路。"); Finish(false, "T06 Bottom返程未形成实际跨界；需真实接口缺口处理。"); }
            }
            else if (_phase == "broken-return")
            {
                Press(K.D); if (p.x >= 36.7f) { Phase("broken-drop"); Press(K.A); }
            }
            else if (_phase == "broken-drop") { Press(K.A); if (ground && p.y < 5 && p.x > 33.5f && p.x < 36.5f) { _waveMark = _flag.GeneratedCount; Phase("broken-left-jump"); Press(K.A, K.Space); } }
            else if (_phase == "broken-left-jump") { Press(K.A, K.Space); if (p.x < 32.5f && p.y > 5.5f) { Phase("broken-left-wave"); Press(K.D, K.Space); } }
            else if (_phase == "broken-left-wave") { Press(t > .12 && _player.Context.Input.Horizontal > .5f ? new[] { K.D, K.J, K.Space } : new[] { K.D, K.Space }); if (_flag.GeneratedCount > _waveMark) Phase("broken-left-flight"); }
            else if (_phase == "broken-left-flight") Press(K.A, K.Space);
            else if (_phase == "recover")
            {
                Press(); var life = flow.Active;
                if (life.CompletedRecoveries > 0 && !life.IsDying && !life.IsRebirthing && _player.IsRunning && ground)
                { Assert(_sawDeath && Contacts.Count > 0 && _chapter.HasCompletedGrant(Grant), "T07真实危险区完整恢复后解锁保留"); if (File.Exists(Output + "/T07-result.json")) throw new InvalidOperationException("返程尝试再次触及危险区，保留本次失败。"); _recoveryX = p.x; Phase("post-recover-input"); }
            }
            else Press();
        }
        private static string RoomId(string name) => WindwardFlowModule.Instance.Level.RoomTrial.graph.nodes.Single(n => n.room.name == name).room.RoomId;
        private static void FirstRoute(double t, Vector2 p, bool ground)
        {
            if (Case == "T08-default") { Press(p.x < 17.5f ? new[] { K.D } : Array.Empty<K>()); if (p.x >= 17.5f && ground) { Assert(_chapter.ActualAllowedAbilities.SequenceEqual(new[] { WindwardAbilityPlan.FlagWave }), "T08默认点F短路实际移动"); Finish(true, null); } return; }
            float[] takeoff = { -16, -8.25f, 2.5f }, waveAt = { -12.7f, -3.8f, 6.8f }, target = { -9.25f, 1.5f, 14.5f };
            if (_step >= target.Length) { Press(p.x < 17.5f ? new[] { K.D } : Array.Empty<K>()); if (p.x >= 17.5f && ground) { Assert(_maxGenerated >= 3 && !_sawDeath && WindwardFlowModule.Instance.Active.CompletedRecoveries == 0, "T08原低检查点F内部完整路线"); Finish(true, null); } }
            else if (_phase == "first-ground") { Press(p.x < takeoff[_step] - .4f ? new[] { K.D } : Array.Empty<K>()); if (p.x >= takeoff[_step] - .4f && ground && _flag.CanWave && t > .12) { Phase("first-jump"); Press(K.D, K.Space); } }
            else if (_phase == "first-jump") { Press(K.D, K.Space); if (p.x >= waveAt[_step] - 1 && !ground) { _waveMark = _flag.GeneratedCount; Phase("first-wave"); Press(K.A, K.Space); } }
            else if (_phase == "first-wave") { Press(t > .12 && _player.Context.Input.Horizontal < -.5f ? new[] { K.A, K.J, K.Space } : new[] { K.A, K.Space }); if (_flag.GeneratedCount > _waveMark) { Phase("first-fly"); Press(K.D, K.Space); } }
            else if (_phase == "first-fly") { float brake = Mathf.Max(.5f, Mathf.Abs(_player.Context.Motor.Velocity.x) * Mathf.Max(Time.deltaTime, .1f)); Press(p.x < target[_step] - brake ? new[] { K.D, K.Space } : new[] { K.Space }); if (ground && p.x >= target[_step] - 1.2f) { _step++; Phase("first-ground"); } }
        }
        private static void Finish(bool passed, string failure)
        {
            if (string.IsNullOrEmpty(Case) || SessionState.GetBool(Key + "Stopping", false)) return;
            if (IsChain && Case != "T06" && passed)
            {
                passed = new[] { "T03", "T04", "T05-crossing", "T06", "T07" }.All(id => File.Exists(Output + "/" + id + "-result.json") &&
                    (bool)Newtonsoft.Json.Linq.JObject.Parse(File.ReadAllText(Output + "/" + id + "-result.json"))["passed"]);
                if (!passed) failure = "组合仍有缺失或未通过分项；保留独立结果，不以路线终点覆盖失败。";
            }
            Write("result.json", new { name = Case, passed, failure, phase = _phase, checks = Checks.ToArray(), initialUses = _initialUses, _maxGenerated, _minUses, _wallContacts, _wallRequests, _wallStates, _airWallPresses, _wallSlideIntents,
                _groundJump, _spentRejected, _refreshed, _sawUnlock, _sawMushroom, _sawEarlyF, _sawDeath, contacts = Contacts.ToArray(), terminal = _initialized && _player?.Context != null ? Snapshot() : null,
                note = "Only this named real-input case. Not full forest, build or human acceptance. Pass also requires separate successful formal cleanup." });
            if (_jumpAction != null && _jumpHook != null) _jumpAction.performed -= _jumpHook;
            _jumpAction = null; _jumpHook = null;
            if (_player?.Context?.Health != null && _healthHook != null) _player.Context.Health.Changed -= _healthHook;
            foreach (var hook in Hooks) if (hook.source != null) hook.source.Launched -= hook.callback;
            Hooks.Clear(); _healthHook = null;
            if (_actions != null) _actions.devices = _devices == null ? null : new UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>(_devices);
            if (_keyboard != null && _keyboard.added) { InputSystem.QueueStateEvent(_keyboard, new KeyboardState()); InputSystem.RemoveDevice(_keyboard); }
            _keyboard = null; _actions = null; _devices = null;
            RestorePacing();
            SessionState.SetBool(Key + "Stopping", true); EmberLevelTrialSession.Stop();
        }
        private static void RestorePacing()
        { Application.runInBackground = SessionState.GetBool(Key + "BackgroundBefore", false); Application.targetFrameRate = SessionState.GetInt(Key + "FpsBefore", -1); }
    }
}
