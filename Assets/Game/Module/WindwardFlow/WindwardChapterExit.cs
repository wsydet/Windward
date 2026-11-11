using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Game.WindwardFlow
{
    /// <summary>只响应明确路线内的关卡，不启用普通单关预设或旧正式章节出口。</summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class WindwardChapterExit : MonoBehaviour
    {
        public WindwardChapterRoute route;
        public WindwardRoomContent content;
        private bool _accepted;
        public int Accepted { get; private set; }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_accepted || route == null || content?.owner == null || content.owner.CurrentRoom != content.roomId) return;
            var life = other.GetComponentInParent<WindwardLife>();
            if (life == null || !life.CanActivateCheckpoint) return;
            var link = route.Find(life.Flow.Level, content.roomId);
            if (link == null) return;
            _accepted = true; Accepted++; Transfer(life, link).Forget();
        }
        private async UniTaskVoid Transfer(WindwardLife life, WindwardChapterLink link)
        {
            route.Validate();
            if (!await life.Flow.TransferExitAsync(life.Flow.Level.LevelId, link.ending ? "ending" : link.destination.LevelId)) _accepted = false;
        }
    }
}
