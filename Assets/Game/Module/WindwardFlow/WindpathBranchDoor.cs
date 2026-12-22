using Game.WindwardStickers;
using UnityEngine;


namespace Game.WindwardFlow
{
    // 仅供旧白盒场景迁移时读取，跨房统一由 WindwardRoomPortal 处理。
    public sealed class WindpathBranchDoor : MonoBehaviour
    {
        public WindwardRoomContent content;
        public WindwardStickerPickup pickup;
        public WindpathForest forest;
        public string port, branch;
        public Vector2 arrivalOffset;
        public bool returning;
    }
}
