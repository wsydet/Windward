using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Ember.Core.Editor;
using Ember.LevelAuthoring.Editor;
using Game.Entity;
using Game.Module;
using Game.Player;
using Game.Player.Editor;
using Game.SceneFlow;
using Game.WindwardStickers;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.WindwardFlow.Editor
{
    [InitializeOnLoad]
    public sealed class WindwardLevelAuthoringAdapter : IEmberLevelAdapter
    {
        public const string AdapterId = "windward.level";
        public static readonly WindwardLevelAuthoringAdapter Instance = new();
        private PlayerEntryRequest _entry;
        private WindwardLevel _level;
        private CancellationTokenSource _lifetime;
        private UniTaskCompletionSource _entrySettled;
        private string _requestId, _status = "编辑";
        private bool _ready, _cleaning;
        public string Id => AdapterId;
        public string UnavailableReason => EmberProjectSetup.IsTemplateActive("platformer-2d") ? null : "需要活动平台模板。";
        public string TrialStatus => _ready && !TrialReady ? "试玩已中断，请检查产品诊断并停止本次测试。" : _status;
        public bool TrialReady => _ready && PlayerModule.IsValid && PlayerModule.Instance.HasSession && PlayerModule.Instance.Controller?.IsRunning == true;
        public bool IsCleaning => _cleaning || PlayerDevelopmentEnvironment.IsCleaning;
        static WindwardLevelAuthoringAdapter()
        {
            EmberLevelAdapters.Register(Instance);
            EditorApplication.delayCall += Install;
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.ExitingEditMode) Install();
                if (state == PlayModeStateChange.EnteredPlayMode && OwnsRequest) Instance.Enter().Forget();
                if (state == PlayModeStateChange.ExitingPlayMode) { Instance._lifetime?.Cancel(); Instance._ready = false; }
                if (state == PlayModeStateChange.EnteredEditMode)
                { Instance._entry?.Dispose(); Instance._entry = null; Instance._lifetime?.Dispose(); Instance._lifetime = null; }
            };
        }
        private static bool OwnsRequest => EmberLevelTrialSession.Request?.adapterId == AdapterId;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Install()
        {
            // 保留模板样例处理器，只消费本项目 adapterId。
            PlayerLabEditorBridge.PrepareLevelAuthoring -= Instance.Prepare;
            PlayerLabEditorBridge.PrepareLevelAuthoring += Instance.Prepare;
            PlayerLabEditorBridge.ReportDevelopmentFailure -= ReportFailure;
            PlayerLabEditorBridge.ReportDevelopmentFailure += ReportFailure;
        }
        private static void ReportFailure(string message) { if (OwnsRequest) EmberLevelTrialSession.ReportFailure(message); }
        public static IEnumerable<T> Components<T>(Scene scene) where T : Component
            => scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<T>(true));
        public IEnumerable<EmberLevelDescriptor> Discover()
            => AssetDatabase.FindAssets("t:WindwardLevel", new[]{"Assets/Game/Levels/Windward", "Assets/Game/Development/Windward"}.Where(AssetDatabase.IsValidFolder).ToArray())
                .Select(g => AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(AssetDatabase.GUIDToAssetPath(g))))
                .Where(l => l != null).Select(l => new EmberLevelDescriptor { id = l.LevelId, displayName = l.name,
                    sceneGuid = AssetDatabase.AssetPathToGUID(l.ScenePath), configuration = l, adapterId = Id });

        public IEnumerable<EmberLevelDiagnostic> Validate(EmberLevelDescriptor descriptor, EmberLevelTrialRequest trial)
        {
            var issues = new List<EmberLevelDiagnostic>();
            void Error(string rule, string message, UnityEngine.Object target = null)
                => issues.Add(new EmberLevelDiagnostic(rule, message, EmberLevelSeverity.Error, target));
            var level = descriptor?.configuration as WindwardLevel;
            if (level == null || level.PlayerConfig?.Scheme == null) { Error("windward.config", "缺关卡、Config或完整Scheme。", level); return issues; }
            if (string.IsNullOrWhiteSpace(level.LevelId) || Discover().Count(l => l.id == level.LevelId) != 1) Error("windward.id", "关卡ID为空或重复。", level);
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(level.ScenePath)) == null) { Error("windward.scene", "场景缺失。", level); return issues; }
            if (level.PlayerConfig.Scene != Path.GetFileNameWithoutExtension(level.ScenePath)) Error("windward.scene-config", "Config.Scene与场景身份不同。", level.PlayerConfig);
            Scene scene = SceneManager.GetSceneByPath(level.ScenePath); bool opened = !scene.IsValid() || !scene.isLoaded;
            try
            {
                if (opened) scene = EditorSceneManager.OpenScene(level.ScenePath, OpenSceneMode.Additive);
                foreach (var t in Components<Transform>(scene))
                    if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) > 0 || PrefabUtility.IsPrefabAssetMissing(t.gameObject)) Error("windward.missing", "脚本或Prefab源缺失。", t);
                var players = Components<PlayerController>(scene).ToArray();
                var scopes = Components<GameSceneScope>(scene).Where(s => s.isActiveAndEnabled).ToArray();
                if (players.Length != 1 || scopes.Length != 1) Error("windward.scope", "需要唯一玩家和启用的Scope。", level);
                if (Components<WindwardSceneParticipant>(scene).Count() != 1 || Components<WindwardLife>(scene).Count() != 1) Error("windward.participant", "缺少唯一Windward参与者/生命。", level);
                if (scopes.Length == 1)
                {
                    using var so = new SerializedObject(scopes[0]); var list = so.FindProperty("_participants");
                    var refs = Enumerable.Range(0, list.arraySize).Select(i => list.GetArrayElementAtIndex(i).objectReferenceValue).ToArray();
                    if (refs.Any(r => r == null) || refs.Distinct().Count() != refs.Length || !refs.OfType<PlayerSceneParticipant>().Any() || !refs.OfType<WindwardSceneParticipant>().Any()) Error("windward.scope-wiring", "Scope参与者缺失、重复或未登记产品/玩家。", scopes[0]);
                }
                foreach (var group in Components<WindwardCheckpoint>(scene).GroupBy(c => c.CheckpointId).Where(g => string.IsNullOrWhiteSpace(g.Key) || g.Count() > 1)) Error("windward.checkpoint-id", "检查点身份为空或重复：" + group.Key, group.First());
                foreach (var group in Components<WorldResetParticipant2D>(scene).GroupBy(c => c.StableId).Where(g => string.IsNullOrWhiteSpace(g.Key) || g.Count() > 1)) Error("windward.world-id", "世界身份为空或重复：" + group.Key, group.First());
                foreach (var group in Components<EntityRegion2D>(scene).GroupBy(c => c.RegionId).Where(g => string.IsNullOrWhiteSpace(g.Key) || g.Count() > 1)) Error("windward.region-id", "区域身份为空或重复：" + group.Key, group.First());
                foreach (var group in Components<WindwardStickerPickup>(scene).GroupBy(c => c.PickupId).Where(g => string.IsNullOrWhiteSpace(g.Key) || g.Count() > 1)) Error("windward.pickup-id", "拾取身份为空或重复：" + group.Key, group.First());
                foreach(var exit in Components<WindwardExit>(scene))
                {
                    // Disabled source evidence is retained when an explicit validated route owns the new chapter exit.
                    bool routedSource = false;
                    if (!exit.isActiveAndEnabled && level.ChapterRoute != null && level.RoomTrial?.graph != null)
                    {
                        level.ChapterRoute.Validate();
                        routedSource = level.ChapterRoute.links.Any(link => link.Accepts(level)) &&
                            level.RoomTrial.graph.nodes.All(n => n.room.LegacyLevelId == exit.SourceLevelId);
                    }
                    bool retainedSource = !exit.isActiveAndEnabled && level.Next == null && level.RoomTrial?.graph != null &&
                        level.RoomTrial.graph.nodes.All(n => n.room.LegacyLevelId == exit.SourceLevelId);
                    if (routedSource) issues.Add(new EmberLevelDiagnostic("windward.exit-route", "原出口禁用作对照，明确章节路线由新内容出口接管。", EmberLevelSeverity.Info, exit));
                    else if (retainedSource) issues.Add(new EmberLevelDiagnostic("windward.exit-unadopted", "原章节出口保留作对照，当前隔离候选未采用跨章节路线。", EmberLevelSeverity.Info, exit));
                    else if(!string.IsNullOrEmpty(exit.SourceLevelId)&&exit.SourceLevelId!=level.LevelId) Error("windward.exit-source","出口来源不属于当前关卡。",exit);
                }
                foreach (var root in scene.GetRootGameObjects()) issues.AddRange(new WindwardObjectAdapter().Validate(root));
                if (level.RoomTrial != null) issues.AddRange(WindwardRoomAuthoring.Validate(level, scene, trial));
                if (trial != null && players.Length == 1)
                {
                    if (trial.mode == EmberLevelStartMode.Checkpoint && level.RoomTrial == null)
                    {
                        var found = Components<WindwardCheckpoint>(scene).Where(c => c.CheckpointId == trial.checkpointId && c.isActiveAndEnabled).ToArray();
                        if (found.Length != 1) Error("windward.checkpoint", "请选择唯一且启用的已登记检查点。", level);
                        else trial.position = found[0].RecoveryPosition;
                    }
                    Vector2 point = trial.mode == EmberLevelStartMode.Entrance ? level.RoomTrial!=null?level.RoomTrial.StartSpawn:level.PlayerConfig.Spawn : trial.position;
                    if (!float.IsFinite(point.x) || !float.IsFinite(point.y)) Error("windward.spawn", "测试位置必须为有限坐标。", level);
                    else
                    {
                        var shape = players[0].GetComponent<BoxCollider2D>();
                        if (shape == null) Error("windward.shape", "缺少玩家BoxCollider。", players[0]);
                        else
                        {
                            Physics2D.SyncTransforms();
                            var scale = players[0].transform.lossyScale;
                            foreach (var c in Physics2D.OverlapBoxAll(point + Vector2.Scale(shape.offset, scale), Vector2.Scale(shape.size, new Vector2(Mathf.Abs(scale.x), Mathf.Abs(scale.y))) * .98f, players[0].transform.eulerAngles.z))
                                if (c.gameObject.scene == scene && c.enabled && c.gameObject.activeInHierarchy && !c.isTrigger && !c.transform.IsChildOf(players[0].transform)) Error("windward.spawn-blocked", "出生空间与实体碰撞重叠。", c);
                        }
                    }
                }
            }
            catch (Exception error) { Error("windward.validation", error.ToString(), level); }
            finally { if (opened && scene.IsValid()) EditorSceneManager.CloseScene(scene, true); }
            return issues;
        }

        public EmberLevelDescriptor Create(string folder, string name, EmberLevelDescriptor source)
            => WindwardAuthoringAssets.CreateLevel(folder, name, source);
        public void BeginTrial(EmberLevelTrialRequest request)
        {
            if (IsCleaning) throw new InvalidOperationException("上一轮尚未清理。");
            Install(); _status = "准备隔离进度";
            PlayerDevelopmentEnvironment.Play(true);
        }
        private void Prepare()
        {
            if (!OwnsRequest) return;
            var r = EmberLevelTrialSession.Request;
            if (SessionState.GetString("Windward.Authoring.Consumed", "") == r.requestId) throw new InvalidOperationException("请求已消费。");
            var root = PlayerDevelopmentEnvironment.StorageRoot;
            var parent = Path.GetFullPath("Library/PlayerFormalAcceptance") + Path.DirectorySeparatorChar;
            if (string.IsNullOrEmpty(root) || !Path.GetFullPath(root).StartsWith(parent, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("未建立独立测试存储，禁止正式槽位兜底。");
            _level = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(AssetDatabase.GUIDToAssetPath(r.configurationGuid)));
            if (_level == null || _level.LevelId != r.levelId || AssetDatabase.AssetPathToGUID(_level.ScenePath) != r.sceneGuid || AssetDatabase.GetAssetDependencyHash(AssetDatabase.GetAssetPath(_level)).ToString() != r.configurationHash) throw new InvalidOperationException("冻结关卡已变化，请重新启动。");
            if (_level.RoomTrial != null)
            {
                var config = _level.PlayerConfig; var preset = _level.RoomTrial;
                using var powers = PlayerPowerSession.CreateNewGame(config.Powers);
                var life = config.Scheme.Life;
                var snapshot = new PlatformerSnapshot(config.Scene, r.mode == EmberLevelStartMode.Entrance ? preset.StartSpawn : r.position,
                    Vector2.zero, true, powers.Capture(), config.EnableEffects, Array.Empty<EntityTimedEffectSnapshot>(),
                    new PlatformerLifeRecord(life?.Enabled == true, preset.initialHealth));
                _entry = _level.CreateEntry(snapshot);
            }
            else if (r.mode == EmberLevelStartMode.Entrance) _entry = _level.CreateEntry();
            else
            {
                // ForLevelTrial 有意禁止产品恢复；此处复用正式快照入口与模板检查点初态契约。
                var config = _level.PlayerConfig;
                using var powers = PlayerPowerSession.CreateNewGame(config.Powers);
                var life = config.Scheme.Life;
                var snapshot = new PlatformerSnapshot(config.Scene, r.position, Vector2.zero, true, powers.Capture(),
                    config.EnableEffects, Array.Empty<EntityTimedEffectSnapshot>(),
                    new PlatformerLifeRecord(life?.Enabled == true, life?.Enabled == true ? life.Initial : 0));
                _entry = _level.CreateEntry(snapshot);
            }
            _requestId = r.requestId; _lifetime = new CancellationTokenSource(); _entrySettled = null;
            _status = "等待正式Main与隔离存储";
        }
        private async UniTaskVoid Enter()
        {
            Application.runInBackground = true;
            string ownedRequest = _requestId;
            try
            {
                if (_entry == null || _lifetime == null) throw new InvalidOperationException("Init前未冻结产品入口。");
                var token = _lifetime.Token; double until = EditorApplication.timeSinceStartup + 45;
                while (GameLauncher.CurrentLifetime == null || GameLauncher.Instance.Fsm == null || !GameLauncher.Instance.Fsm.Is<MainState>() || GameLauncher.Instance.Fsm.IsTransitioning)
                { if (EditorApplication.timeSinceStartup > until) throw new TimeoutException("正式Main初始化超时。"); await UniTask.Yield(token); }
                var storage = await PlayerDataModule.Instance.WhenReady.AsUniTask().AttachExternalCancellation(token);
                if (!storage.Succeeded) throw new InvalidOperationException("隔离存储失败：" + storage.Status);
                SessionState.SetString("Windward.Authoring.Consumed", _requestId);
                // Once accepted, the scene transaction owns late results. Stop must drain
                // it before shutting down its framework, even when this request is cancelled.
                var settled = _entrySettled = new UniTaskCompletionSource();
                bool entered;
                try { entered = await WindwardFlowModule.Instance.StartAuthoringAsync(_level, _entry); }
                finally { settled.TrySetResult(); }
                token.ThrowIfCancellationRequested();
                if (!entered) throw new InvalidOperationException(WindwardFlowModule.Instance.LastError ?? "正式关卡进入未完成。");
                var r = EmberLevelTrialSession.Request;
                if (r?.requestId != _requestId) return;
                if (r.mode == EmberLevelStartMode.Checkpoint)
                {
                    var recovery = WindwardFlowModule.Instance.Active.Recovery;
                    recovery.SetBaseline(new PlayerCheckpointRecord(r.checkpointId, recovery.Checkpoint.Player, recovery.Checkpoint.CopyWorld()));
                    if (!await WindwardFlowModule.Instance.SaveAsync()) throw new InvalidOperationException("测试检查点保存失败。");
                }
                if (!PlayerModule.Instance.HasSession || !PlayerModule.Instance.Controller.IsRunning) throw new InvalidOperationException("玩家会话不可运行。");
                _ready = true; _status = "试玩就绪 · 独立测试进度 · " + _level.LevelId;
                _entry = null;
            }
            catch (OperationCanceledException) { }
            catch (Exception error)
            {
                if (EmberLevelTrialSession.Request?.requestId != ownedRequest) return;
                _status = error.ToString(); ReportFailure(_status); StopTrial();
            }
        }
        public void StopTrial() => Stop().Forget();
        private async UniTaskVoid Stop()
        {
            if (_cleaning) return;
            _cleaning = true; _ready = false; _lifetime?.Cancel();
            try
            {
                var settled = _entrySettled;
                if (settled != null) await settled.Task;
                if (GameLauncher.CurrentLifetime != null) await GameLauncher.Instance.ShutdownFrameworkAsync().AsUniTask();
                EditorApplication.isPlaying = false;
            }
            catch (Exception error) { ReportFailure("正式停止失败：" + error); }
            finally { _cleaning = false; }
        }
    }
}
