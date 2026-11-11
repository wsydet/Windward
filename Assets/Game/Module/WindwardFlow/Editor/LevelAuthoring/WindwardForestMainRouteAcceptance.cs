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
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Game.WindwardFlow.Editor
{
    /// <summary>M2.02定向证据驱动。只提交设备输入，不写运动、能力或机关；不自动签收父任务。</summary>
    [InitializeOnLoad]
    public static class WindwardForestMainRouteAcceptance
    {
        public const string Evidence = "docs/implementation/evidence/forest-m2-02-preparation-20261101";
        public const string Checkpoint = "forest/6271823672192556911/6271823670815076622/checkpoint-9025530827235013759";
        public const string LevelPath = "Assets/Game/Development/Windward/LevelAuthoring/ForestAbilityMigration20261031/Trials/FirstStep_Adjacent_Ready_M20220261101/Level.asset";
        private const string Key = "Windward.ForestMainRoute.M2.02.";
        private const string Grant = "forest.unlock.wall-tech.v1";
        private static readonly string[] Rooms = { "FirstStep", "BrokenRoad", "JumpMushroom", "MushroomForest", "StandOnMantis", "BounceOtherWay", "StickerBehind", "FlyingMantis", "DandelionBounce", "Rest" };
        private static readonly string[] Edges = { "F01", "F02", "F03", "F04", "F05", "F06", "F07", "F09", "F10" };
        private static readonly string[] Ports = { "Right/1", "Top/0", "Right/2", "Top/1", "Right/1", "Top/1", "Right/1", "Right/1", "Top/1" };
        private static readonly List<Action> Unsubscribe = new();
        private static readonly HashSet<Component> Hooked = new();
        private static readonly HashSet<string> Launches = new(), Landings = new();
        private static Keyboard _keyboard;
        private static InputActionAsset _actions;
        private static InputDevice[] _devices;
        private static PlayerController _player;
        private static WindwardRoomChapterParticipant _chapter;
        private static WindwardRoomGraph _graph;
        private static Key[] _keys = Array.Empty<Key>();
        private static string _run, _playerId, _failure;
        private static int _edge, _flagIdentity;
        private static bool _ready, _begun, _unlock;
        private static double _readyAt, _beganAt, _sampleAt, _inputUntil, _inputGameUntil, _segmentAt, _stableAt;
        public static string Output => SessionState.GetString(Key + "Output", "");
        public static string Status => !SessionState.GetBool(Key + "Active", false) ? "idle" : SessionState.GetBool(Key + "Stopping", false) ? "stopping" : _ready ? _begun ? "input/" + _edge : "await-input-start" : "waiting-ready";
        static WindwardForestMainRouteAcceptance()
        {
            EditorApplication.update += () => { if (!EditorApplication.isPlaying) Tick(); };
            EditorApplication.playModeStateChanged += state => { if (state == PlayModeStateChange.ExitingPlayMode && SessionState.GetBool(Key + "Active", false) && !SessionState.GetBool(Key + "Stopping", false)) Finish(false, "外部停止Play，保留中断结果。"); };
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        { if (SessionState.GetBool(Key + "Active", false)) PlayerLoopHelper.AddAction(PlayerLoopTiming.Update, new Driver()); }
        private sealed class Driver : IPlayerLoopItem
        { public bool MoveNext() { Tick(); return EditorApplication.isPlaying && SessionState.GetBool(Key + "Active", false); } }
        private static void Write(string file, object value) => File.WriteAllText(Output + "/" + file, Newtonsoft.Json.JsonConvert.SerializeObject(value, Newtonsoft.Json.Formatting.Indented));
        private static void Append(string file, object value) => File.AppendAllText(Output + "/" + file, Newtonsoft.Json.JsonConvert.SerializeObject(value) + "\n");

        // authorization.json由获得本批明确授权后的操作写入，不由预检或Start自动生成。
        public static string Start()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardForestMainRouteAcceptance.Start");

            var authorization = Newtonsoft.Json.Linq.JObject.Parse(File.ReadAllText(Evidence + "/authorization.json"));
            if ((string)authorization["scope"] != "M2.02" || (bool?)authorization["approved"] != true)
                throw new InvalidOperationException("需本批M2.02明确授权记录。");
            if (Status != "idle" || WindwardForestMigrationAcceptance.Status != "idle" || EditorApplication.isPlayingOrWillChangePlaymode || EmberLevelTrialSession.Active || WindwardLevelAuthoringAdapter.Instance.IsCleaning)
                throw new InvalidOperationException("等待原试玩及清理完成。");
            var level = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(LevelPath));
            if (AssetDatabase.GetAssetDependencyHash(AssetDatabase.GetAssetPath(level.RoomTrial.graph)).ToString() != "d3676f07202984d3f923b7c3dc4553ee" || !level.RoomTrial.includeNeighbors)
                throw new InvalidOperationException("冻结图依赖已变或邻接未启用，请重新准备受影响项。");
            string output = Evidence + "/M2.02-" + DateTime.UtcNow.ToString("HHmmss") + "-" + Guid.NewGuid().ToString("N");
            Directory.CreateDirectory(output); SessionState.SetString(Key + "Output", output);
            // 进入前值独立落盘，避免后轮SessionState覆盖历史恢复依据。
            Write("request.json", new { utc = DateTime.UtcNow.ToString("O"), scope = "M2.02", checkpoint = Checkpoint, level = LevelPath,
                graphHash = AssetDatabase.GetAssetDependencyHash(AssetDatabase.GetAssetPath(level.RoomTrial.graph)).ToString(),
                editor = typeof(WindwardForestMainRouteAcceptance).Assembly.ManifestModule.ModuleVersionId,
                runtime = typeof(WindwardRoomDefinition).Assembly.ManifestModule.ModuleVersionId,
                backgroundBefore = Application.runInBackground, fpsBefore = Application.targetFrameRate,
                scenes = Scenes(), qualification = "isolated F only; formal flag grant not wired", authorization });
            SessionState.SetString(Key + "Started", DateTime.UtcNow.ToString("O"));
            SessionState.SetBool(Key + "Stopping", false); SessionState.SetBool(Key + "Active", true);
            Application.runInBackground = true; Application.targetFrameRate = 60;
            try { WindwardRoomGraphWindow.Start(level, Checkpoint); }
            catch (Exception error) { Finish(false, error.ToString()); throw; }
            return output;
        }
        public static void BeginInputs()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardForestMainRouteAcceptance.BeginInputs");

            if (Status != "await-input-start") throw new InvalidOperationException("需正式Ready后显式开始。");
            _begun = true; _beganAt = _segmentAt = EditorApplication.timeSinceStartup;
            Write("input-start.json", Snapshot());
        }
        public static void Input(string keys, float seconds = .5f)
        {
            if (!_begun || !_ready || Status == "stopping" || !float.IsFinite(seconds) || seconds <= 0 || seconds > 5)
                throw new InvalidOperationException("需活跃输入段，每次0—5秒。");
            var parsed = (keys ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries).Select(k => Enum.Parse<Key>(k.Trim())).ToArray();
            if (parsed.Any(k => k != UnityEngine.InputSystem.Key.A && k != UnityEngine.InputSystem.Key.D && k != UnityEngine.InputSystem.Key.Space && k != UnityEngine.InputSystem.Key.J))
                throw new ArgumentException("本批仅A/D/Space/J。");
            _keys = parsed; _inputUntil = EditorApplication.timeSinceStartup + seconds; _inputGameUntil = Time.timeAsDouble + seconds;
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(_keys));
            Append("inputs.ndjson", new { utc = DateTime.UtcNow.ToString("O"), frame = Time.frameCount, gameTime = Time.time, seconds, keys = _keys.Select(k => k.ToString()).ToArray(), state = Snapshot() });
        }
        public static object Observe() => _ready ? Snapshot() : new { status = Status };
        public static void Stop(string reason = "explicit stop") => Finish(false, reason);
        private static object Scenes() => Enumerable.Range(0, UnityEngine.SceneManagement.SceneManager.sceneCount).Select(i => UnityEngine.SceneManagement.SceneManager.GetSceneAt(i)).Select(s => new { s.path, s.isDirty }).ToArray();
        private static string Id(int index) => _graph.nodes.Single(n => n.room.name == Rooms[index]).room.RoomId;
        private static void Ready()
        {
            _player = PlayerModule.Instance.Controller; _chapter = UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();
            _graph = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(LevelPath)).RoomTrial.graph;
            string storage = PlayerDevelopmentEnvironment.StorageRoot;
            if (string.IsNullOrEmpty(storage) || !Path.GetFullPath(storage).StartsWith(Path.GetFullPath("Library/PlayerFormalAcceptance") + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("缺正式Init前隔离库，禁止正式存储兜底。");
            _run = WindwardFlowModule.Instance.RunId; _playerId = _player.GetEntityId().ToString();
            _edge = 0; _begun = _unlock = false; _failure = null; Hooked.Clear(); Launches.Clear(); Landings.Clear(); Unsubscribe.Clear();
            var progress = WindwardFlowModule.Instance.ReadRoomAbilityProgress(); var p = _player.Context.Motor.Position;
            if (_chapter.CurrentRoom != Id(0) || progress.Events.Length != 0 || progress.Owned.Contains("ability/wall-jump") || Mathf.Abs(p.x + 16.5f) > .3f || Mathf.Abs(p.y + 6.34f) > .5f)
                throw new InvalidOperationException("原低检查点/before F初态不符。");
            _actions = Game.Input.GameInputModule.Instance.Service.GetChannel("gameplay").GetAction("Direction").actionMap.asset;
            _devices = _actions.devices?.ToArray(); _keyboard = InputSystem.AddDevice<Keyboard>("Windward M2 real input"); _actions.devices = new InputDevice[] { _keyboard };
            _chapter.Crossed += Crossing; Unsubscribe.Add(() => { if (_chapter != null) _chapter.Crossed -= Crossing; });
            _flagIdentity = System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(_player.GetComponent<WindwardFlagActor>().Session);
            _ready = true; _readyAt = _sampleAt = EditorApplication.timeSinceStartup; _stableAt = -1;
            Write("entry.json", new { storage, state = Snapshot() });
        }
        private static void Crossing(WindwardRoomCrossing crossing)
        {
            Append("crossings.ndjson", new { crossing.FromRoom, crossing.ToRoom, crossing.Port, crossing.Ordinal, crossing.FixedTime, crossing.Grounded,
                x = crossing.Position.x, y = crossing.Position.y, bodyMinX = crossing.Body.min.x, bodyMinY = crossing.Body.min.y, bodyMaxX = crossing.Body.max.x, bodyMaxY = crossing.Body.max.y,
                expectedEdge = _edge < Edges.Length ? Edges[_edge] : null, state = Snapshot() });
            if (_edge >= Edges.Length || crossing.FromRoom != Id(_edge) || crossing.ToRoom != Id(_edge + 1) || crossing.Port != Ports[_edge] || crossing.Ordinal != _edge + 1 || !Landings.Contains(Id(_edge)))
                _failure = "跨口顺序/端口/计数或源房实际落脚不符；不按目标房名推断通过。";
            else { _edge++; _segmentAt = EditorApplication.timeSinceStartup; }
        }
        private static void HookMechanisms()
        {
            foreach (var c in UnityEngine.Object.FindObjectsByType<CollapsingPlatform2D>())
            {
                if (!Hooked.Add(c)) continue;
                var source = c; Action<CollapsingPlatformPhase> callback = phase => Append("mechanisms.ndjson", new { kind = "collapse", scene = source.gameObject.scene.path, source.StableId, phase = phase.ToString(), state = Snapshot() });
                source.PhaseChanged += callback; Unsubscribe.Add(() => { if (source != null) source.PhaseChanged -= callback; });
            }
            foreach (var m in UnityEngine.Object.FindObjectsByType<WindwardMushroom>())
            {
                if (!Hooked.Add(m)) continue;
                var source = m; Action<PlayerLaunchTarget2D> callback = target => { if (target.GetComponentInParent<PlayerController>() == _player) Launch(source, "mushroom"); };
                source.Launched += callback; Unsubscribe.Add(() => { if (source != null) source.Launched -= callback; });
            }
            foreach (var d in UnityEngine.Object.FindObjectsByType<WindwardDandelion>())
            {
                if (!Hooked.Add(d)) continue;
                var source = d; Action<PlayerLaunchTarget2D> callback = target => { if (target.GetComponentInParent<PlayerController>() == _player) Launch(source, "dandelion"); };
                source.Launched += callback; Unsubscribe.Add(() => { if (source != null) source.Launched -= callback; });
            }
        }
        private static void Launch(Component source, string kind)
        { string identity = source.gameObject.scene.path + "/" + source.name; Launches.Add(identity); Append("mechanisms.ndjson", new { kind, identity, state = Snapshot() }); }
        private static object Snapshot()
        {
            var p = _player.Context.Motor.Position; var flow = WindwardFlowModule.Instance; var life = flow.Active;
            var flag = _player.GetComponent<WindwardFlagActor>().Session; var progress = flow.ReadRoomAbilityProgress();
            var presentation = UnityEngine.Object.FindAnyObjectByType<WindwardRoomPresentation>();
            return new { utc = DateTime.UtcNow.ToString("O"), frame = Time.frameCount, gameTime = Time.time, delta = Time.deltaTime, x = p.x, y = p.y, vx = _player.Context.Motor.Velocity.x, vy = _player.Context.Motor.Velocity.y,
                ground = _player.Context.JumpWindow.HasGroundSupport, wall = _player.Context.ContactWall, state = _player.CurrentStateId, input = new { _player.Context.Input.Horizontal, _player.Context.Input.FreshJumpRequested },
                keys = _keys.Select(k => k.ToString()).ToArray(), player = _player.GetEntityId().ToString(), run = flow.RunId, flagSession = System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(flag),
                room = _chapter.CurrentRoom, loaded = _chapter.LoadedRoomIds, checkpointRoom = _chapter.CheckpointRoom, _chapter.Crossings, _chapter.UnlockCommits,
                actual = _chapter.ActualAllowedAbilities, expected = _chapter.ExpectedAllowedAbilities, progress.Owned, progress.Events,
                flag.RemainingUses, flag.GeneratedCount, flag.CanWave, flag.InAction, health = _player.Context.Health.Current, life.IsDying, life.IsRebirthing, life.CompletedRecoveries,
                checkpoint = life.Recovery.Checkpoint?.CheckpointId, camera = presentation?.Current?.SourceId,
                expectedCamera = UnityEngine.Object.FindObjectsByType<WindwardRoomContent>().SingleOrDefault(c => c.roomId == _chapter.CurrentRoom)?.cameraTrigger?.SourceId,
                cameraX = Camera.main == null ? (float?)null : Camera.main.transform.position.x, cameraY = Camera.main == null ? (float?)null : Camera.main.transform.position.y, presentation?.MusicStarts, presentation?.Released,
                players = UnityEngine.Object.FindObjectsByType<PlayerController>().Length, presentations = UnityEngine.Object.FindObjectsByType<WindwardRoomPresentation>().Length,
                background = presentation?.Background != null && presentation.Background.enabled, mainCamera = Camera.main == null ? null : Camera.main.GetEntityId().ToString(),
                carriers = UnityEngine.Object.FindObjectsByType<WindwardCarrierMotion>().Select(c => new { scene = c.gameObject.scene.path, c.name, x = c.transform.position.x, y = c.transform.position.y, c.HasRider, c.Returning, c.Direction, c.StrongBits, c.WeakBits, c.LaunchCount }).ToArray(),
                pickups = UnityEngine.Object.FindObjectsByType<Game.WindwardStickers.WindwardStickerPickup>().Select(pickup => new { scene = pickup.gameObject.scene.path, pickup.PickupId, pickup.Collected, pickup.Ready, pickup.Commits, pickup.LastSaveSucceeded, pickup.LastError }).ToArray(),
                launches = Launches.ToArray(), landings = Landings.ToArray(), error = _chapter.LastError };
        }
        private static void Tick()
        {
            if (!SessionState.GetBool(Key + "Active", false)) return;
            try
            {
                if (SessionState.GetBool(Key + "Stopping", false))
                {
                    if (EditorApplication.isPlayingOrWillChangePlaymode || EmberLevelTrialSession.Active || WindwardLevelAuthoringAdapter.Instance.IsCleaning) return;
                    RestorePacing();
                    Write("cleanup.json", new { playing = false, trial = false, cleaning = false, scenes = Scenes(), EmberLevelTrialSession.LastError,
                        players = UnityEngine.Object.FindObjectsByType<PlayerController>().Length, testKeyboards = InputSystem.devices.Count(d => d.name.Contains("Windward M2")),
                        background = Application.runInBackground, fps = Application.targetFrameRate, restoredAgainst = "request.json", originalDevices = _devices?.Select(d => d.deviceId).ToArray() });
                    SessionState.SetBool(Key + "Active", false); _ready = _begun = false; return;
                }
                if (!WindwardLevelAuthoringAdapter.Instance.TrialReady)
                {
                    if (DateTime.UtcNow - DateTime.Parse(SessionState.GetString(Key + "Started", ""), null, System.Globalization.DateTimeStyles.RoundtripKind) > TimeSpan.FromSeconds(300))
                        throw new TimeoutException("正式Ready超时300秒。");
                    return;
                }
                if (!_ready) Ready();
                double now = EditorApplication.timeSinceStartup;
                if (_failure != null) throw new InvalidOperationException(_failure);
                var life = WindwardFlowModule.Instance.Active; var flag = _player.GetComponent<WindwardFlagActor>().Session;
                if (life.IsDying || life.IsRebirthing || life.CompletedRecoveries != 0) throw new InvalidOperationException("主路死亡/恢复，保留失败，不拼接复生路线。");
                if (_chapter.LastError != null || WindwardFlowModule.Instance.RunId != _run || _player.GetEntityId().ToString() != _playerId || System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(flag) != _flagIdentity)
                    throw new InvalidOperationException("会话/玩家/旗Session或内容异常。");
                if (!_chapter.ActualAllowedAbilities.OrderBy(x => x).SequenceEqual(_chapter.ExpectedAllowedAbilities.OrderBy(x => x))) throw new InvalidOperationException("实际能力与当地策略不一致。");
                if (_chapter.HasCompletedGrant(Grant)) { if (!_unlock) { _unlock = true; Write("actual-unlock.json", Snapshot()); } if (_chapter.UnlockCommits != 1) throw new InvalidOperationException("真实训练牌提交计数不符。"); }
                if (_edge >= 3 && !_unlock) throw new InvalidOperationException("尚未真实解锁已进入FW后段。");
                if (_player.Context.JumpWindow.HasGroundSupport) Landings.Add(_chapter.CurrentRoom);
                if (now >= _sampleAt) { _sampleAt = now + .05; HookMechanisms(); Append("frames.ndjson", Snapshot()); }
                if (!_begun) { InputSystem.QueueStateEvent(_keyboard, new KeyboardState()); if (now - _readyAt > 300) throw new TimeoutException("等待输入300秒。"); return; }
                if (now - _beganAt > 1200 || now - _segmentAt > 180) throw new TimeoutException("本轮1200秒或当前分段180秒边界。");
                if (now >= _inputUntil || Time.timeAsDouble >= _inputGameUntil) _keys = Array.Empty<Key>();
                InputSystem.QueueStateEvent(_keyboard, new KeyboardState(_keys));
                if (_edge == Edges.Length && _chapter.CurrentRoom == Id(9) && life.Recovery.Checkpoint?.CheckpointId == "forest/572031565/6271823670815076622/checkpoint-9025530827235013759" && _player.Context.JumpWindow.HasGroundSupport && _player.Context.Motor.Velocity.sqrMagnitude < .16f)
                { if (_stableAt < 0) _stableAt = now; if (now - _stableAt > 1) Finish(true, null); }
                else _stableAt = -1;
            }
            catch (Exception error) { Finish(false, error.ToString()); }
        }
        private static void RestorePacing()
        {
            var request = Newtonsoft.Json.Linq.JObject.Parse(File.ReadAllText(Output + "/request.json"));
            Application.runInBackground = (bool)request["backgroundBefore"]; Application.targetFrameRate = (int)request["fpsBefore"];
        }
        private static void Finish(bool routePassed, string failure)
        {
            if (!SessionState.GetBool(Key + "Active", false) || SessionState.GetBool(Key + "Stopping", false)) return;
            Write("result.json", new { routePassed, parentCompleted = false, failure, edgeCount = _edge, terminal = _ready ? Snapshot() : null,
                pending = "逐分段机关实际使用、原拾取身份/去重、镜头/加载依赖审计及cleanup对账后，另行评定M2.02；跨口/到Rest不自动签收父项。" });
            foreach (var unsubscribe in Unsubscribe) unsubscribe(); Unsubscribe.Clear();
            if (_actions != null) _actions.devices = _devices == null ? null : new UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>(_devices);
            if (_keyboard != null && _keyboard.added) { InputSystem.QueueStateEvent(_keyboard, new KeyboardState()); InputSystem.RemoveDevice(_keyboard); }
            _keyboard = null; _actions = null; _keys = Array.Empty<Key>();
            RestorePacing(); SessionState.SetBool(Key + "Stopping", true); EmberLevelTrialSession.Stop();
        }
    }
}
