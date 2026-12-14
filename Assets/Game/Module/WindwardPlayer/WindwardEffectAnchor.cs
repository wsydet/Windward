using System;
using System.Collections.Generic;
using Ember.Basic;
using UnityEngine;

namespace Game.WindwardPlayer
{
    /// <summary>特效序列的参考挂点身份；路径是唯一契约，Prefab 改名必须同步本表。</summary>
    public enum WindwardEffectAnchor
    {
        None = 0,
        Feet = 1,
        Body = 2,
        WallLeft = 3,
        WallRight = 4,
        Wall = 5,
    }

    /// <summary>某一动画帧触发的那一次生成所使用的偏移覆盖；不做生命周期跟随。</summary>
    [Serializable]
    public struct WindwardEffectFrameOffset
    {
        public string stateId;
        public int frame;
        public Vector2 offset;
    }

    /// <summary>把“序列 → 挂点 → 偏移”解析成世界位置；缺挂点时回退到碰撞体底边，不抛异常。</summary>
    public static class WindwardEffectAnchors
    {
        #region 内部参数
        public const string RootName = "Fx";
        private const string FeetPath = "Fx/Feet";
        private const string BodyPath = "Fx/Body";
        private const string WallLeftPath = "Fx/WallLeft";
        private const string WallRightPath = "Fx/WallRight";
        private static readonly Dictionary<WindwardEffectAnchor, string> Paths = new()
        {
            { WindwardEffectAnchor.Feet, FeetPath },
            { WindwardEffectAnchor.Body, BodyPath },
            { WindwardEffectAnchor.WallLeft, WallLeftPath },
            { WindwardEffectAnchor.WallRight, WallRightPath },
        };
        private static readonly HashSet<string> Warned = new(StringComparer.Ordinal);
        #endregion
        #region 外部方法
        public static string PathOf(WindwardEffectAnchor anchor) => Paths.TryGetValue(anchor, out var path) ? path :
            anchor == WindwardEffectAnchor.Wall ? "Fx/WallLeft|Fx/WallRight" : string.Empty;

        /// <summary>墙面挂点按实际接触面选择；没有接触信息时按朝向取外侧。</summary>
        public static WindwardEffectAnchor SelectWall(WindwardEffectAnchor anchor, int wallSide) => anchor switch
        {
            WindwardEffectAnchor.Wall => wallSide < 0 ? WindwardEffectAnchor.WallLeft
                : wallSide > 0 ? WindwardEffectAnchor.WallRight : WindwardEffectAnchor.Wall,
            _ => anchor,
        };

        public static bool TryResolve(Transform root, WindwardEffectAnchor anchor, int wallSide, out Vector3 position)
        {
            position = default;
            if (root == null) return false;
            var selected = SelectWall(anchor, wallSide);
            if (!Paths.TryGetValue(selected, out var path)) return false;
            var found = root.Find(path);
            if (found == null) return false;
            position = found.position;
            return true;
        }

        /// <summary>解析生成位置；offset 为世界单位且不随朝向镜像，z 沿用玩家根。</summary>
        public static Vector3 Resolve(Transform root, WindwardEffectAnchor anchor, int wallSide, Bounds fallback, Vector2 offset, bool warn = true)
        {
            var z = root != null ? root.position.z : fallback.center.z;
            if (TryResolve(root, anchor, wallSide, out var anchored))
                return new Vector3(anchored.x + offset.x, anchored.y + offset.y, z);
            if (warn && root != null) WarnOnce(root, anchor);
            var fallbackPosition = new Vector3(fallback.center.x, fallback.min.y, z);
            return new Vector3(fallbackPosition.x + offset.x, fallbackPosition.y + offset.y, z);
        }

        /// <summary>取该状态该帧适用的偏移：逐帧覆盖优先，其次序列默认偏移。</summary>
        public static Vector2 OffsetFor(WindwardSpriteSequence sequence, string stateId, int frame)
        {
            if (sequence == null) return Vector2.zero;
            var overrides = sequence.frameOffsets;
            if (overrides != null)
                for (int i = 0; i < overrides.Length; i++)
                {
                    var entry = overrides[i];
                    if (entry.frame != frame) continue;
                    if (!string.IsNullOrEmpty(entry.stateId) && !string.Equals(entry.stateId, stateId, StringComparison.Ordinal)) continue;
                    return entry.offset;
                }
            return sequence.offset;
        }
        #endregion
        #region 内部方法
        private static void WarnOnce(Transform root, WindwardEffectAnchor anchor)
        {
            string key = PathOf(anchor);
            if (string.IsNullOrEmpty(key) || !Warned.Add(key)) return;
            EmberDebug.LogWarning("WindwardEffectAnchor", "挂点缺失：" + root.name + "/" + key + "，回退到碰撞体底边。");
        }
        #endregion
    }
}
