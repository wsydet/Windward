using System;
using Game.Player;
using UnityEngine;

namespace Game.WindwardFlow
{
    /// <summary>保留原 BirthArea 物体原点；触发位置不作为保存位置。</summary>
    public sealed class WindwardCheckpoint : MonoBehaviour
    {
        [SerializeField] private string _checkpointId;
        [SerializeField] private Vector2 _recoveryPosition;
        public string CheckpointId => _checkpointId;
        public Vector2 RecoveryPosition => _recoveryPosition;
        internal void ApplyPlacement(Vector2 delta) => _recoveryPosition += delta;
        private void OnTriggerStay2D(Collider2D other)
        {
            var actor = other.GetComponentInParent<WindwardLife>();
            if (actor != null && actor.CanActivateCheckpoint) actor.ActivateCheckpoint(this);
        }
        public PlayerCheckpointRecord Build(PlayerCheckpointRecord entry)
        {
            if (entry == null) throw new ArgumentNullException(nameof(entry));
            var source = entry.Player;
            // 复用已验证入口的能力/生命装配，不捕获当前空中、风或死亡阶段。
            var pose = new PlatformerSnapshot(source.Scene, _recoveryPosition, Vector2.zero, source.FacesRight,
                source.Powers, source.EffectsInstalled, Array.Empty<Game.Entity.EntityTimedEffectSnapshot>(), source.Life);
            return new PlayerCheckpointRecord(_checkpointId, pose, entry.CopyWorld());
        }
    }
}
