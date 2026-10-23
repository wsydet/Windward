using Game.Entity;
using UnityEngine;

namespace Game.WindwardPlayer
{
    /// <summary>
    /// Windward 蘑菇/蒲公英的玩家弹射请求映射。数值由实例配置提供，
    /// 只选产品策略，不接管玩家输入、物理或资格字段。
    /// 当前仅由独立接入白盒消费，正式机关接线仍受 S3 门槛约束。
    /// </summary>
    public static class WindwardMechanismLaunch
    {
        public static LaunchRequest2D ForPlayer(string sourceId, Vector2 velocity,
            float holdDuration, bool verticalOnly, LaunchEnd2D end = LaunchEnd2D.ContinueVelocity,
            LaunchTailSpec2D tail = default)
        {
            return new LaunchRequest2D(sourceId,
                verticalOnly ? new Vector2(0, velocity.y) : velocity,
                LaunchMode2D.ConstantRise, holdDuration, end,
                horizontal: verticalOnly ? LaunchHorizontal2D.PreserveControl : LaunchHorizontal2D.HoldRequestVelocity,
                wallQualification: LaunchWallQualification2D.RefreshFirstVertical, tail: tail);
        }
    }
}
