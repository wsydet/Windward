using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.WindwardWind
{
    /// <summary>项目风场：强风不倒计时；第一次弱化开始寿命。碰撞只登记来源，不写玩家刚体。</summary>
    [DisallowMultipleComponent, RequireComponent(typeof(BoxCollider2D))]
    public sealed class WindwardWindField : MonoBehaviour
    {
        #region 内部参数
        private readonly Dictionary<Collider2D, WindwardWindReceiver> _touches = new();
        private readonly List<Collider2D> _stale = new();
        private SpriteRenderer _view;
        private float _weakLifetime;
        private bool _initialized, _residencySuspended;
        public bool Strong { get; private set; }
        public bool IsAlive { get; private set; }
        public int Direction { get; private set; }
        public float Remaining { get; private set; }
        public string SourceId { get; private set; }
        #endregion

        // --------------------------------------------------------
        #region 生命周期
        private void FixedUpdate()
        {
            if (!IsAlive) return;
            _stale.Clear();
            foreach (var pair in _touches)
                if (pair.Key == null || !pair.Key.enabled || !pair.Key.gameObject.activeInHierarchy ||
                    pair.Value == null || !pair.Value.isActiveAndEnabled) _stale.Add(pair.Key);
            foreach (var collider in _stale) Remove(collider);
            Advance(Time.fixedDeltaTime);
        }
        private void OnTriggerEnter2D(Collider2D other) => Touch(other);
        private void OnTriggerStay2D(Collider2D other) => Touch(other);
        private void OnTriggerExit2D(Collider2D other) => Remove(other);
        private void OnDisable()
        {
            if(!_residencySuspended){Invalidate();return;}
            foreach(var receiver in _touches.Values)if(receiver!=null)receiver.Remove(this);
            _touches.Clear();
        }
        private void OnDestroy() => Invalidate();
        #endregion

        // --------------------------------------------------------
        #region 内部方法
        private void Touch(Collider2D collider)
        {
            if (!IsAlive) return;
            var receiver = collider.GetComponentInParent<WindwardWindReceiver>();
            if (receiver == null || !receiver.isActiveAndEnabled) return;
            _touches[collider] = receiver;
            receiver.Touch(this);
        }
        private void Remove(Collider2D collider)
        {
            if (!_touches.TryGetValue(collider, out var receiver)) return;
            _touches.Remove(collider);
            foreach (var other in _touches.Values) if (other == receiver) return;
            if (receiver != null) receiver.Remove(this);
        }
        private void Invalidate()
        {
            IsAlive = false;
            foreach (var receiver in _touches.Values) if (receiver != null) receiver.Remove(this);
            _touches.Clear();
        }
        #endregion

        // --------------------------------------------------------
        #region 外部方法
        public void SetResidencySuspended(bool suspended)=>_residencySuspended=suspended;
        public void Initialize(int direction, float weakLifetime)
        {
            if (_initialized) throw new InvalidOperationException("风场实例不能重复初始化。");
            if (direction != -1 && direction != 1 || !float.IsFinite(weakLifetime) || weakLifetime <= 0)
                throw new ArgumentException("风场方向或弱化寿命非法。");
            _initialized = true; Direction = direction; _weakLifetime = weakLifetime;
            SourceId = "windward-field-" + Guid.NewGuid().ToString("N");
            Strong = true; IsAlive = true; Remaining = weakLifetime;
            _view = GetComponent<SpriteRenderer>();
            if (_view != null) _view.color = new Color(.65f, .9f, 1, .3f);
        }
        public void Weaken()
        {
            if (!IsAlive || !Strong) return;
            Strong = false; Remaining = _weakLifetime;
            if (_view != null) _view.color = new Color(.65f, .9f, 1, .12f);
            foreach (var receiver in _touches.Values) if (receiver != null) receiver.Touch(this);
        }
        /// <summary>世界时钟推进；整体暂停时 Unity 不派发 FixedUpdate，安全区停表不影响此时钟。</summary>
        public void Advance(float seconds)
        {
            if (!float.IsFinite(seconds) || seconds < 0) throw new ArgumentOutOfRangeException(nameof(seconds));
            if (!IsAlive || Strong) return;
            Remaining = Mathf.Max(0, Remaining - seconds);
            if (Remaining <= .000001f) Expire();
        }
        public void Expire()
        {
            if (!IsAlive) return;
            Invalidate();
            // 先同步撤销来源和碰撞，再交 Unity 延迟销毁，替换当步不会留下两份风。
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
        #endregion
    }
}
