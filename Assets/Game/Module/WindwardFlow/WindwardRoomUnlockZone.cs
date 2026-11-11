using Game.Player;
using UnityEngine;

namespace Game.WindwardFlow
{
    /// <summary>显式接触拾取事件。逐关配置对象，不在进入房间时自动授予。</summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class WindwardRoomUnlockZone : MonoBehaviour
    {
        public WindwardRoomContent content;
        public string grantId;
        public GameObject presentationRoot, pendingVisual, completedVisual;
        public bool Completed => content?.owner?.HasCompletedGrant(grantId) == true;
        public bool Available => content?.owner != null && content.owner.CurrentRoom == content.roomId &&
            content.owner.ActiveAbilityRoute?.GrantId == grantId;
        public void RefreshPresentation()
        {
            bool visible = Available;
            if (presentationRoot != null && presentationRoot.activeSelf != visible) presentationRoot.SetActive(visible);
            if (pendingVisual != null && pendingVisual.activeSelf == Completed) pendingVisual.SetActive(!Completed);
            if (completedVisual != null && completedVisual.activeSelf != Completed) completedVisual.SetActive(Completed);
        }
        private void OnEnable() => RefreshPresentation();
        private void LateUpdate() => RefreshPresentation();
        private void OnTriggerStay2D(Collider2D other)
        {
            if (!Available || Completed) return;
            var player = other.GetComponentInParent<PlayerController>();
            if (player != null && content?.owner != null && GetComponent<BoxCollider2D>().isTrigger)
                content.owner.TryUnlock(content, grantId, player);
        }
        private void OnDrawGizmosSelected()
        {
            var shape = GetComponent<BoxCollider2D>();
            Gizmos.color = Completed ? Color.green : Color.yellow;
            Gizmos.DrawWireCube(shape.bounds.center, shape.bounds.size);
        }
    }
}
