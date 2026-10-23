using System;
using System.Collections.Generic;

namespace Game.WindwardWind
{
    /// <summary>项目风接触集合；先按来源归并，再应用原玩家强弱风规则。无物理写入。</summary>
    public sealed class WindwardWindContacts
    {
        #region 内部参数
        private readonly Dictionary<string, Contact> _contacts = new(StringComparer.Ordinal);
        public int Count => _contacts.Count;
        #endregion

        // --------------------------------------------------------

        #region 内部方法
        private bool Owns(Contact contact) => _contacts.TryGetValue(contact.Id, out var current) && ReferenceEquals(current, contact);
        private void Remove(Contact contact)
        {
            if (Owns(contact)) _contacts.Remove(contact.Id);
        }
        #endregion

        // --------------------------------------------------------

        #region 外部方法
        /// <summary>重复来源替换登记但不增加数量；旧凭证释放不影响新登记。</summary>
        public Contact Register(string sourceId, int direction, bool strong)
        {
            if (string.IsNullOrWhiteSpace(sourceId)) throw new ArgumentException("风来源需要稳定运行期标识。", nameof(sourceId));
            if (direction != -1 && direction != 1) throw new ArgumentOutOfRangeException(nameof(direction));
            var contact = new Contact(this, sourceId, direction, strong);
            _contacts[sourceId] = contact;
            return contact;
        }

        /// <summary>玩家默认弱5强8；载具弱4强8由调用方明确传入，云不使用此表。</summary>
        public float Evaluate(float weakSpeed = 5, float strongSpeed = 8)
        {
            if (!float.IsFinite(weakSpeed) || !float.IsFinite(strongSpeed) || weakSpeed < 0 || strongSpeed < weakSpeed)
                throw new ArgumentOutOfRangeException(nameof(strongSpeed));
            int weak = 0, strong = 0;
            foreach (var item in _contacts.Values)
            {
                int bit = item.Direction < 0 ? 1 : 2;
                if (item.Strong) strong |= bit; else weak |= bit;
            }
            if (strong == 0 || strong == 3)
                return weak == 1 ? -weakSpeed : weak == 2 ? weakSpeed : 0;
            if (strong == 1) return weak == 2 ? weakSpeed - strongSpeed : -strongSpeed;
            return weak == 1 ? strongSpeed - weakSpeed : strongSpeed;
        }

        public void Clear() => _contacts.Clear();

        /// <summary>接触租约；离区、禁用或销毁的上层接线必须释放。集合本身不寻找场景对象。</summary>
        public sealed class Contact : IDisposable
        {
            private readonly WindwardWindContacts _owner;
            internal string Id { get; }
            internal int Direction { get; }
            internal bool Strong { get; private set; }
            public bool IsActive => _owner.Owns(this);
            internal Contact(WindwardWindContacts owner, string id, int direction, bool strong)
            { _owner = owner; Id = id; Direction = direction; Strong = strong; }
            public void SetStrength(bool strong) { if (IsActive) Strong = strong; }
            public void Dispose() => _owner.Remove(this);
        }
        #endregion
    }
}
