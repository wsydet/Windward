using System;
using Game.Player;
using UnityEngine;

namespace Game.WindwardFlow
{
    /// <summary>内容场景的显式身份与局部引用；没有独立玩家或场景参与者。</summary>
    public sealed class WindwardRoomContent : MonoBehaviour
    {
        public string roomId;
        public WindwardRoomCameraTrigger cameraTrigger;
        [NonSerialized] public WindwardRoomChapterParticipant owner;
    }
}
