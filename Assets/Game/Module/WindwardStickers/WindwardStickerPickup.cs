using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using Game.WindwardFlow;
using UnityEngine;

namespace Game.WindwardStickers
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class WindwardStickerPickup : MonoBehaviour
    {
        [SerializeField] private WindwardStickerCatalog _catalog;
        [SerializeField] private string _pickupId;
        [SerializeField] private SpriteRenderer _visual;
        private BoxCollider2D _area;
        private WindwardLife _actor;
        private string _levelId, _runId;
        private int _typeId;
        private ContentBinding _content;
        private sealed class ContentBinding : IDisposable
        {
            internal WindwardStickerPickup Pickup;
            internal WindwardLife Actor;
            internal string RuntimeLevel;
            public void Dispose()
            {
                var pickup = Pickup; Pickup = null;
                if (pickup == null || !ReferenceEquals(pickup._content, this)) return;
                pickup._content = null; pickup.Ready = false; pickup._actor = null; pickup.SetVisible(false);
            }
        }
        /// <summary>内容所有者显式绑定同一Gameplay；目录中的原关卡和拾取身份保持。</summary>
        public IDisposable BindContentSession(WindwardLife actor, string sourceLevel, string runtimeLevel)
        {
            if (_content != null || actor == null || !actor.gameObject.scene.isLoaded || !gameObject.scene.isLoaded ||
                sourceLevel != _levelId || string.IsNullOrWhiteSpace(runtimeLevel))
                throw new InvalidOperationException("拾取内容会话重复、来源关卡不符或场景未加载。");
            return _content = new ContentBinding { Pickup = this, Actor = actor, RuntimeLevel = runtimeLevel };
        }
        private bool MatchesLevel(WindwardFlowModule flow)
            => flow.Level != null && (_content == null ? flow.Level.LevelId == _levelId :
                flow.Active == _content.Actor && flow.Level.LevelId == _content.RuntimeLevel);
        public string PickupId => _pickupId;
        public bool Ready { get; private set; }
        public bool Collected { get; private set; }
        public bool Saving { get; private set; }
        public bool LastSaveSucceeded { get; private set; }
        public string LastError { get; private set; }
        public int Commits { get; private set; }

        private void Awake()
        {
            _area = GetComponent<BoxCollider2D>();
            SetVisible(false); // 等待正式进度应用后才显示，续玩不闪现已收集物。
            if (_catalog == null) throw new InvalidOperationException("拾取缺少正式目录。");
            _catalog.Validate();
            if (!_catalog.TryResolve(_pickupId, out _levelId, out _typeId, out var position) ||
                _catalog.RequiresFixedPlacement && Vector3.Distance(WindwardRoomContentPlacement.SourcePoint(this, transform.position), position) > .01f || !_area.isTrigger)
                throw new InvalidOperationException("拾取身份、原位置或触发器配置无效。");
        }
        private void SetVisible(bool visible)
        { if (_area != null) _area.enabled = visible; if (_visual != null) _visual.enabled = visible; }
        private void LateUpdate()
        {
            var flow = WindwardFlowModule.Instance;
            if (flow.Active == null || (_content == null ? flow.Active.gameObject.scene != gameObject.scene : flow.Active != _content.Actor) || flow.IsTransitioning ||
                !MatchesLevel(flow) || flow.Clock.Phase != WindwardRunPhase.Playing) return;
            if (Ready && _actor == flow.Active && _runId == flow.RunId) return;
            var progress = flow.ReadProgressSnapshot().Progress;
            _actor = flow.Active; _runId = flow.RunId; Ready = true;
            Collected = progress.collectedPickupIds.Contains(_pickupId);
            SetVisible(!Collected);
        }
        private void OnTriggerStay2D(Collider2D other)
        { TryCollect(other.GetComponentInParent<WindwardLife>()); }

        /// <summary>同步提交两个数组后立即去重；保存失败仍保留本轮已提交成果。</summary>
        public bool TryCollect(WindwardLife actor)
        {
            var flow = WindwardFlowModule.Instance;
            if (!Ready || Collected || actor == null || actor != _actor || flow.Active != actor ||
                actor.SessionReleased || actor.IsDying || actor.IsRebirthing || actor.IsWorldRecovery ||
                flow.UserPaused || flow.IsTransitioning || flow.RunId != _runId ||
                !MatchesLevel(flow) || flow.Clock.Phase != WindwardRunPhase.Playing) return false;
            var draft = flow.ReadProgressSnapshot();
            if (draft.Progress.collectedPickupIds.Contains(_pickupId))
            { Collected = true; SetVisible(false); return false; }
            draft.Progress.collectedPickupIds = draft.Progress.collectedPickupIds.Append(_pickupId).ToArray();
            draft.Progress.bag = draft.Progress.bag.Append(new WindwardBagItem {
                instanceId = "pickup:" + _pickupId, typeId = _typeId }).ToArray();
            if (!flow.TryCommitProgress(draft, out var error)) { LastError = error; return false; }
            Collected = true; Commits++; SetVisible(false);
            GetComponent<WindwardStickerWorldPresentation>()?.PresentCollected();
            SaveCommittedAsync().Forget();
            return true;
        }
        /// <summary>重试落盘，不重新发物品；离场的写入生命周期由既有保存服务拥有。</summary>
        public async UniTask<bool> SaveCommittedAsync()
        {
            var flow = WindwardFlowModule.Instance;
            if (!Collected || Saving || flow.RunId != _runId || flow.Active != _actor) return false;
            Saving = true;
            bool saved;
            try
            {
                saved = await flow.SaveAsync();
                if (this != null) { LastSaveSucceeded = saved; LastError = saved ? null : flow.LastSaveFailure ?? flow.LastError; }
            }
            catch (Exception error)
            { saved = false; if (this != null) { LastSaveSucceeded = false; LastError = error.Message; } }
            finally { if (this != null) Saving = false; }
            return saved;
        }
    }
}
