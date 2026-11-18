using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Ember.Basic;
using Game.Player;
using Game.SceneFlow;
using Game.WindwardPlayer;
using Game.WindwardStickers;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.WindwardFlow
{
    /// <summary>唯一章节结果拥有内容凭证；Scope参与者和玩家始终留在宿主。</summary>
    public sealed partial class WindwardRoomChapterParticipant : GameSceneParticipant
    {
        [SerializeField] private WindwardRoomPresentation _presentation;
        [SerializeField] private WindwardLife _life;
        private sealed class Loaded
        {
            internal Scene Scene;
            internal bool Dormant, Unloading, Discard, Ready;
            internal double DormantSince;
            internal WindwardRoomResidency Suspension;
            internal WindwardRoomContent Content;
            internal string[] Checkpoints;
            internal WindwardCarrierPresentation[] Carriers;
            internal IDisposable HitLease, CarrierLease;
            internal readonly List<IDisposable> PickupLeases = new();
        }
        private readonly Dictionary<string, Loaded> _loaded = new();
        private WindwardRoomPlan _plan;
        private string _checkpointRoom, _entryLevelId;
        private CancellationTokenSource _lifetime;
        private IDisposable _stopRegistration;
        private IDisposable _loadingBudget;
        private bool _started, _closing, _updating, _refreshRequested, _preparing;
        private Task _closeTask;
        private UniTaskCompletionSource _updateFinished, _prepareFinished;
        private float _nextRetentionCheck;
        public string CurrentRoom { get; private set; }
        public string CheckpointRoom => _checkpointRoom;
        public string PresentationRoomId => _plan!=null && _life.IsWorldRecovery
            ? CheckpointOwner(_life.Recovery.Checkpoint?.CheckpointId)??CurrentRoom : CurrentRoom;
        public string LastError { get; private set; }
        // Called after PlayerSceneParticipant initialized the fresh baseline. Saved IDs remain authoritative.
        internal void InitializeDeclaredEntryBaseline()
        {
            if (_plan == null || string.IsNullOrWhiteSpace(_plan.EntryCheckpointId)) return;
            var baseline = _life.Recovery.Checkpoint ?? throw new InvalidOperationException("玩家入口基线尚未初始化。");
            _life.Recovery.SetBaseline(new PlayerCheckpointRecord(_plan.EntryCheckpointId, baseline.Player, baseline.CopyWorld()));
            UpdateCheckpointOwner(_plan.EntryCheckpointId);
        }
        internal void CaptureSavePlacement(WindwardProgress progress, PlayerCheckpointRecord checkpoint)
        {
            if (_plan == null) return;
            string owner = CheckpointOwner(checkpoint.CheckpointId) ?? throw new InvalidOperationException("检查点不属于冻结房图；禁止猜测保存位置。");
            progress.schemaVersion = 4; progress.checkpointRoomId = owner;
            progress.checkpointSourcePosition = _plan.Layout[owner].Source(checkpoint.Player.Position);
        }
        public int Crossings { get; private set; }
        /// <summary>Emitted once at the committed physical boundary crossing, before asynchronous retention refresh.</summary>
        public event Action<WindwardRoomCrossing> Crossed;

        public int LoadCount { get; private set; }
        public int UnloadCount { get; private set; }
        public string[] LoadedRoomIds => _loaded.Keys.OrderBy(x => x).ToArray();
        private static IEnumerable<T> Components<T>(Scene scene) where T : Component
            => scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<T>(true));
        private string CheckpointOwner(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            var known = _plan.Graph.nodes.SingleOrDefault(n => n.room.CheckpointIds.Contains(id) ||
                n.room.HasDefaultSpawn && id == n.room.RoomId + ".default" ||
                n.room.ActiveEndpoints.Any(p => p.entrance && id == n.room.TrialEntryCheckpointId(p.Key)) ||
                n.room.RoomId == _plan.StartRoom && (id == _plan.EntryCheckpointId || id == n.room.LegacyLevelId + "/entry"));
            return known?.room.RoomId ?? _loaded.FirstOrDefault(p => p.Value.Checkpoints?.Contains(id) == true).Key;
        }
        private void UpdateCheckpointOwner(string id) => _checkpointRoom = CheckpointOwner(id);
        private async UniTask Load(string id)
        {
            if (_loaded.TryGetValue(id,out var resident))
            {
                if(!resident.Discard){if(resident.Dormant)Wake(id,resident);return;}
                await Unload(id); // 恢复通知可在另一个加载 await 中到达；丢弃旧副本后串行重建。
            }
            _lifetime.Token.ThrowIfCancellationRequested();
            var definition = _plan.Graph.Room(id); _plan.ValidateContentUnchanged(definition);
            if (SceneManager.GetSceneByPath(definition.ContentScenePath).isLoaded)
                throw new InvalidOperationException("内容场景已有其他所有者：" + definition.ContentScenePath);
            using var placementLease = WindwardRoomContentPlacement.Expect(definition.ContentScenePath, id, _plan.Layout[id], _plan.Graph);
            AsyncOperation operation;
#if UNITY_EDITOR
            operation = UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(definition.ContentScenePath,
                new LoadSceneParameters(LoadSceneMode.Additive));
#else
            operation = SceneManager.LoadSceneAsync(definition.ContentScenePath, LoadSceneMode.Additive);
#endif
            if (operation == null) throw new InvalidOperationException("内容场景加载未创建操作。");
            // 原生加载不可取消。迟到结果必须先归入本结果，再检查取消并统一释放。
            await operation;
            var scene = SceneManager.GetSceneByPath(definition.ContentScenePath);
            if (!scene.IsValid() || !scene.isLoaded) throw new InvalidOperationException("内容场景未实际加载。");
            var item = new Loaded { Scene = scene }; _loaded.Add(id, item); LoadCount++;
            _lifetime.Token.ThrowIfCancellationRequested(); _plan.ValidateContentUnchanged(definition);
            var content = Components<WindwardRoomContent>(scene).Single();
            if (content.roomId != id || content.cameraTrigger == null || Components<PlayerController>(scene).Any() ||
                Components<GameSceneScope>(scene).Any() || Components<GameSceneParticipant>(scene).Any())
                throw new InvalidOperationException("内容身份/镜头缺失或包含重复宿主参与者。");
            if (!content.PlacementApplied) throw new InvalidOperationException("内容未在 Awake 前完成空间安置：" + id);
            item.Content = content;
            content.cameraTrigger.ConfigureRoom(definition);
            item.Checkpoints = Components<WindwardCheckpoint>(scene).Select(c => c.CheckpointId).ToArray();
            if (definition.CheckpointIds.Length > 0 && !definition.CheckpointIds.OrderBy(x => x).SequenceEqual(item.Checkpoints.OrderBy(x => x)))
                throw new InvalidOperationException("内容检查点身份与冻结描述不一致：" + id);
            item.Carriers = Components<WindwardCarrierPresentation>(scene).ToArray();
            item.CarrierLease = _life.RegisterContentCarriers(item.Carriers);
            content.owner = this; content.cameraTrigger.BindOwner(_presentation);
            _presentation.AddContentRoom(content.cameraTrigger);
            if (_started) { BindPlayerResources(id, item); CreateAbilityGates(id, item); }
            item.Ready=true;WindwardRoomProtectionPiece.RefreshSharedCoverage();RefreshAbilityGates();
        }
        private void BindPlayerResources(string id, Loaded item)
        {
            item.HitLease?.Dispose(); item.HitLease = null;
            foreach (var lease in item.PickupLeases) lease.Dispose(); item.PickupLeases.Clear();
            item.HitLease = PlayerModule.Instance.RegisterHitContent(item.Scene);
            foreach (var pickup in Components<WindwardStickerPickup>(item.Scene))
                item.PickupLeases.Add(pickup.BindContentSession(_life, _plan.Graph.Room(id).LegacyLevelId, _entryLevelId));
        }
        private static bool HasActiveCarrier(Loaded item)
            => item.Carriers?.Any(c => c != null && (c.DeathReturnPending ||
                c.GetComponent<WindwardCarrierMotion>() is { } m && (m.HasRider || m.Returning || m.CloudStarted ||
                    m.Launch.IsLaunching || m.StrongBits != 0 || m.WeakBits != 0 || m.Support.Velocity.sqrMagnitude > .0001f))) == true;
        private HashSet<string> Desired()
        {
            var retained = _loaded.Where(pair => !pair.Value.Dormant && (HasActiveCarrier(pair.Value) || HasMovingBody(pair.Value))).Select(pair => pair.Key);
            return _plan.Graph.ResidencyRooms(CurrentRoom, _checkpointRoom, _plan.IncludeNeighbors, retained);
        }
        private async UniTask RefreshContents()
        {
            // 恢复时丢弃休眠副本，防止未参与本次世界重置的旧机关状态复用。
            foreach(var id in _loaded.Where(p=>p.Value.Discard).Select(p=>p.Key).ToArray())await Unload(id);
            foreach (var id in Desired()) await Load(id);
            foreach(var pair in _loaded.ToArray())
                if(!Desired().Contains(pair.Key)&&!pair.Value.Dormant) Sleep(pair.Key,pair.Value);
            foreach(var pair in _loaded.Where(p=>p.Value.Dormant).OrderBy(p=>p.Value.DormantSince).ToArray())
            {
                if(Desired().Contains(pair.Key)){await Load(pair.Key);continue;}
                if(Time.realtimeSinceStartupAsDouble-pair.Value.DormantSince>=CacheSeconds ||
                    _loaded.Count(p=>p.Value.Dormant)>CacheCapacity)await Unload(pair.Key);
            }
            RefreshAbilityGates();
        }
        private async UniTask Unload(string id)
        {
            var item = _loaded[id];item.Ready=false;item.Unloading=true;RefreshAbilityGates();
            foreach (var lease in item.PickupLeases) lease.Dispose(); item.PickupLeases.Clear();
            item.HitLease?.Dispose(); item.HitLease = null;
            item.CarrierLease?.Dispose(); item.CarrierLease = null;
            if (item.Content != null)
            {
                item.Content.owner = null;
                if (_presentation != null) _presentation.RemoveContentRoom(item.Content.cameraTrigger);
            }
            if (item.Scene.IsValid() && item.Scene.isLoaded) await SceneManager.UnloadSceneAsync(item.Scene);
            _loaded.Remove(id); UnloadCount++;
            _abilityGates.RemoveAll(g => g.Room == id); RefreshAbilityGates();
        }
        private void Committed(PlayerController player)
        {
            if (!_started || player == null || player.gameObject.scene != gameObject.scene) return;
            try
            {
                if(_life.IsWorldRecovery)foreach(var item in _loaded.Values.Where(v=>v.Dormant))item.Discard=true;
                foreach (var pair in _loaded.Where(p=>!p.Value.Dormant&&!p.Value.Unloading)) BindPlayerResources(pair.Key, pair.Value);
                UpdateCheckpointOwner(_life.Recovery.Checkpoint?.CheckpointId);
                if (_checkpointRoom != null) CurrentRoom = _checkpointRoom;
                ApplyCurrentAbilityPolicy(player);
                foreach (var pair in _loaded.Where(p=>!p.Value.Dormant&&!p.Value.Unloading)) CreateAbilityGates(pair.Key, pair.Value);
                RefreshAbilityGates(); RequestRefresh();
            }
            catch (Exception failure) { Fail(failure); }
        }
        private void CheckpointActivated(WindwardCheckpoint checkpoint)
        { UpdateCheckpointOwner(checkpoint.CheckpointId); RequestRefresh(); }
        private void Fail(Exception error)
        {
            if (_closing) return;
            LastError = error.ToString();
            _life.Flow?.Clock.SetPhase(WindwardRunPhase.Faulted, Time.realtimeSinceStartupAsDouble);
            PlayerModule.Instance.StopSession(); EmberDebug.LogError("Game.WindwardFlow", LastError);
        }
        public void Cross(WindwardRoomContent content, string port, PlayerController player)
        {
            if (!_started || _closing || LastError != null || player != PlayerModule.Instance.Controller ||
                content.roomId != CurrentRoom || _life.IsDying || !_plan.IncludeNeighbors) return;
            var target = _plan.Graph.Target(CurrentRoom, port);
            if (target == null) return;
            if (_plan.Routes != null)
            {
                var edge = _plan.Graph.connections.Single(c => c.fromRoom == CurrentRoom && c.fromPort == port ||
                    c.bidirectional && c.toRoom == CurrentRoom && c.toPort == port);
                string targetPort = edge.fromRoom == CurrentRoom ? edge.toPort : edge.fromPort;
                if (!Qualified(CurrentRoom, port, target, targetPort))
                { LastAbilityDenial = "出口尚未取得冻结解锁资格。"; RefreshAbilityGates(); return; }
            }
            if (!_loaded.TryGetValue(target, out var item) || item.Content == null || !item.Ready || item.Dormant || item.Unloading)
            { RefreshAbilityGates();RequestRefresh();return; }
            _presentation.Enter(item.Content.cameraTrigger, player);
            if (_presentation.Current != item.Content.cameraTrigger)
            { Fail(new InvalidOperationException("目标镜头未取得正式所有权。")); return; }
            string from = CurrentRoom;
            CurrentRoom = target; Crossings++;
            try { ApplyCurrentAbilityPolicy(player); RefreshAbilityGates(); }
            catch (Exception failure) { Fail(failure); return; }
            var crossing = new WindwardRoomCrossing(from, target, port, Crossings,
                player.Context.Motor.Position, player.Context.Sensors.Shape.bounds,
                player.Context.JumpWindow.HasGroundSupport, Time.fixedTimeAsDouble);
            if (Crossed != null)
                foreach (Action<WindwardRoomCrossing> observer in Crossed.GetInvocationList())
                    try { observer(crossing); }
                    catch (Exception error) { EmberDebug.LogError("Game.WindwardFlow", error.ToString()); }
            UpdateCheckpointOwner(_life.Recovery.Checkpoint?.CheckpointId); RequestRefresh();
        }
        private void RequestRefresh()
        {
            if (_closing || LastError != null) return;
            _refreshRequested = true;
            if (!_updating) UpdateContents().Forget();
        }
        private async UniTaskVoid UpdateContents()
        {
            _updating = true; _updateFinished = new UniTaskCompletionSource();
            try
            {
                while (_refreshRequested && !_closing)
                { _refreshRequested = false; await RefreshContents(); }
            }
            catch (OperationCanceledException) when (_closing) { }
            catch (Exception error) { Fail(error); }
            finally { _updating = false; _updateFinished.TrySetResult(); }
        }
        private void LateUpdate()
        {
            CheckWorldBottom();
            if (!_started || _closing || _updating || LastError != null || Time.unscaledTime < _nextRetentionCheck) return;
            _nextRetentionCheck = Time.unscaledTime + .25f;
            var desired = Desired();
            if (_loaded.Keys.Any(id => !desired.Contains(id))) RequestRefresh();
        }
        private void CheckWorldBottom()
        {
            if (!_started || _closing || _updating || _plan == null || _life == null ||
                !_life.CanActivateCheckpoint || !PlayerModule.IsValid) return;
            var player = PlayerModule.Instance.Controller;
            if (player?.Context?.Sensors.Shape == null || player.Context.Motor.Velocity.y >= 0) return;
            // 以整张冻结图为界，不能以当前房框为界，否则会误杀正常向下穿口。
            // 整个角色低于所有房间底部再留 3 米余量；不生成碰撞体、不修改端口或地形。
            float bottom = _plan.Graph.nodes.Min(n => n.room.ConnectionBoundary.yMin) - 3f;
            if (player.Context.Sensors.Shape.bounds.max.y < bottom) player.RequestEnvironmentalDeath();
        }
        private sealed class Prepared : IGameScenePreparedParticipant
        {
            private readonly WindwardRoomChapterParticipant _owner;
            public Prepared(WindwardRoomChapterParticipant owner) => _owner = owner;
            public void Start()
            {
                _owner._loadingBudget = WindwardRoomLoadingBudget.Acquire();
                _owner._started = true;
                PlayerModule.Instance.SessionCommitted += _owner.Committed;
                _owner._life.CheckpointActivated += _owner.CheckpointActivated;
                var player = PlayerModule.Instance.Controller;
                if (player?.Context != null && player.gameObject.scene == _owner.gameObject.scene)
                {
                    _owner.ApplyCurrentAbilityPolicy(player);
                    foreach (var pair in _owner._loaded) _owner.CreateAbilityGates(pair.Key, pair.Value);
                }
            }
            public void Dispose() => _owner.CloseAsync().AsUniTask().Forget();
        }
        public override async UniTask<IGameScenePreparedParticipant> PrepareAsync(GameScenePreparationContext context)
        {
            if (_plan != null || _life == null || _presentation == null || context.Args is not PlayerEntryRequest entry)
                throw new InvalidOperationException("小关宿主接线缺失或重复准备。");
            _plan = entry.TakeScenePreparation<WindwardRoomPlan>(); _entryLevelId = entry.LevelId;
            _preparing = true; _prepareFinished = new UniTaskCompletionSource();
            _lifetime = CancellationTokenSource.CreateLinkedTokenSource(context.Cancellation);
            _stopRegistration = GameLauncher.CurrentLifetime.RegisterStopOwner(CloseAsync);
            try
            {
                CurrentRoom = _plan.StartRoom;
                var saved = WindwardFlowModule.Instance.Pending(entry);
                _abilityRun = WindwardFlowModule.Instance.PrepareRoomAbilities(_plan, entry);
                if (saved != null)
                {
                    UpdateCheckpointOwner(saved.Checkpoint.CheckpointId);
                    if (_checkpointRoom != null) CurrentRoom = _checkpointRoom;
                }
                bool wave = _abilityRun == null ? _plan.WaveUnlocked : _plan.Routes[CurrentRoom].Effective(_abilityRun).WaveAllowed;
                if (_abilityRun != null && !_plan.Routes[CurrentRoom].Before.IsSubsetOf(_abilityRun.Owned))
                    throw new InvalidOperationException("保存检查点所在小关尚未取得能力资格；保留原存档。");
                _life.GetComponent<WindwardFlagActor>().ConfigureArrival(wave, _plan.WaveUses);
                await RefreshContents(); context.Cancellation.ThrowIfCancellationRequested();
                return new Prepared(this);
            }
            catch
            { _preparing = false; _prepareFinished.TrySetResult(); await CloseAsync().AsUniTask(); throw; }
            finally { _preparing = false; _prepareFinished.TrySetResult(); }
        }
        public Task CloseAsync() => _closeTask ??= Close().AsTask();
        private async UniTask Close()
        {
            try
            {
            _closing = true; _started = false; _lifetime?.Cancel();
            if (_life != null) _life.CheckpointActivated -= CheckpointActivated;
            if (_preparing) await _prepareFinished.Task;
            if (PlayerModule.IsValid) PlayerModule.Instance.SessionCommitted -= Committed;
            if (_updating) await _updateFinished.Task;
            foreach (var id in _loaded.Keys.ToArray()) await Unload(id);
            _abilityGates.Clear(); _abilityRun = null;
            _plan?.Dispose(); _plan = null; _lifetime?.Dispose(); _lifetime = null;
            _stopRegistration?.Dispose(); _stopRegistration = null;
            }
            finally { _loadingBudget?.Dispose(); _loadingBudget = null; }
        }
    }
}
