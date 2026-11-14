using System;
using Game.Player;
using UnityEngine;

namespace Game.WindwardFlow
{
    /// <summary>内容场景的显式身份与局部引用；没有独立玩家或场景参与者。</summary>
    [DefaultExecutionOrder(-32000)]
    public sealed class WindwardRoomContent : MonoBehaviour
    {
        public string roomId;
        [NonSerialized] public bool PlacementApplied;
        [NonSerialized] public WindwardRoomPlacement Placement;
        private void Awake() => WindwardRoomContentPlacement.Initialize(this);
        public WindwardRoomCameraTrigger cameraTrigger;
        [NonSerialized] public WindwardRoomChapterParticipant owner;
    }
}
