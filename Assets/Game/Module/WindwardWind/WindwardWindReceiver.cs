using System.Collections.Generic;
using Game.Player;
using UnityEngine;

namespace Game.WindwardWind
{
    public interface IWindwardCarrierWindPolicy { bool CancelsPlayerWind { get; } }
    /// <summary>每玩家的接触合成；只提交一个 T01 外部速度来源，强弱变化立即替换该来源。</summary>
    [DisallowMultipleComponent]
    public sealed class WindwardWindReceiver : MonoBehaviour
    {
        #region 内部参数
        private readonly WindwardWindContacts _contacts = new();
        private readonly Dictionary<WindwardWindField, WindwardWindContacts.Contact> _fields = new();
        private PlayerContext _context;
        private PlayerExternalMotionLease _motion;
        private float _last;
        public int ContactCount => _contacts.Count;
        public float Velocity => _contacts.Evaluate();
        public float AppliedVelocity => _last;
        #endregion
        // --------------------------------------------------------
        #region 生命周期
        private void OnDisable() => Clear();
        private void OnDestroy() => Clear();
        #endregion
        // --------------------------------------------------------
        #region 外部方法
        public void Bind(PlayerContext context) { Clear(); _context = context; }
        public void Touch(WindwardWindField field)
        {
            if (!field.IsAlive || _context == null || _context.Health?.Current <= 0) return;
            if (!_fields.TryGetValue(field, out var contact))
                _fields.Add(field, contact = _contacts.Register(field.SourceId, field.Direction, field.Strong));
            contact.SetStrength(field.Strong); Refresh();
        }
        public void Remove(WindwardWindField field)
        {
            if (!_fields.TryGetValue(field, out var contact)) return;
            contact.Dispose(); _fields.Remove(field); Refresh();
        }
        /// <summary>项目根状态每个宿主固定步调用；弹射清理外部来源后重新登记仍有效的风。</summary>
        public void Refresh()
        {
            float speed = Velocity;
            if (_context == null || !isActiveAndEnabled || _context.Health?.Current <= 0) return;
            // Source player subtracts its own wind from Mantis/Cloud boarding velocity.
            // Keep contacts alive; only suppress their additive contribution while attached.
            if(_context.Support.Source!=null&&_context.Support.Source.GetComponent<IWindwardCarrierWindPolicy>()?.CancelsPlayerWind==true)speed=0;
            if (_motion?.IsActive == true && speed == _last) return;
            _motion?.Dispose(); _motion = null; _last = speed;
            if (speed != 0) _motion = _context.ExternalMotion.Register(this,
                new PlayerExternalMotionRequest("windward-wind", PlayerExternalMotionMode.AddVelocity, new Vector2(speed, 0)));
        }
        public void Clear()
        {
            _motion?.Dispose(); _motion = null; _context = null;
            _fields.Clear(); _contacts.Clear(); _last = 0;
        }
        #endregion
    }
}
