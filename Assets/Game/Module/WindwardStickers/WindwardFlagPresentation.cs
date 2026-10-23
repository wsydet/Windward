using UnityEngine;

namespace Game.WindwardStickers
{
    /// <summary>原画与原曲线；只提供表现，不驱动玩家 FSM、物理或存档。</summary>
    public sealed class WindwardFlagPresentation : ScriptableObject
    {
        public Sprite[] putDown, pickUp;
        public AnimationCurve flagIn, flagOut, backIn, backOut;
        public const float ActorSeconds = .6666667f;
        public const float CloseEnabledAt = .75f;
        // 原场景 FlagManager.cursor 实际引用 Bag，bag 引用 Cursor，按真实接线保留。
        public const float BagAt = 1.3333334f;
        public const float CursorAt = 1.8333334f;
        public Sprite ActorFrame(bool pickingUp, float elapsed)
        {
            var frames = pickingUp ? pickUp : putDown;
            return frames[Mathf.Clamp(Mathf.FloorToInt(elapsed * 12), 0, frames.Length - 1)];
        }
    }
    public enum WindwardFlagEditPhase { Closed, PuttingDown, Opening, Editing, PickingUp }
}
