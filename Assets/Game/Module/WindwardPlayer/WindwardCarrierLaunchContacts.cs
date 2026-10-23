using System;
using System.Collections.Generic;
using Game.Entity;
using UnityEngine;

namespace Game.WindwardPlayer
{
    /// <summary>项目机关载具占位：原Machine对象可弹射，Cloud不冒充Machine；多实体形状完整离开后才能重入。</summary>
    internal sealed class WindwardCarrierLaunchContacts
    {
        private readonly Dictionary<WindwardCarrierMotion,HashSet<Collider2D>> _contacts=new();
        private readonly List<WindwardCarrierMotion> _remove=new();
        public bool TryEnter(Collider2D other,MonoBehaviour owner,Func<WindwardCarrierMotion,LaunchRequest2D> request)
        {
            var target=other.GetComponentInParent<WindwardCarrierMotion>();
            if(target==null||target.Kind!=WindwardCarrierKind.Mantis||!target.isActiveAndEnabled)return false;
            Prune();if(_contacts.TryGetValue(target,out var set)){set.Add(other);return false;}
            _contacts.Add(target,new HashSet<Collider2D>{other});
            return target.TryLaunch(owner,request(target))==LaunchResult2D.Accepted;
        }
        public void Exit(Collider2D other){foreach(var s in _contacts.Values)s.Remove(other);Prune();}
        private void Prune(){_remove.Clear();foreach(var p in _contacts){p.Value.RemoveWhere(c=>c==null||!c.enabled||!c.gameObject.activeInHierarchy);if(p.Key==null||!p.Key.isActiveAndEnabled||p.Value.Count==0)_remove.Add(p.Key);}foreach(var k in _remove)_contacts.Remove(k);}
        public void Clear()=>_contacts.Clear();
    }
}
