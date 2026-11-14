using UnityEngine;

namespace Game.Entity
{
    /// <summary>Surface action eligibility, independent of solid collision and movement sweep masks.</summary>
    [DisallowMultipleComponent]
    public sealed class EntityWallSurface2D : MonoBehaviour
    {
        [SerializeField] private bool _allowWallActions = true;
        public void Configure(bool allowWallActions) => _allowWallActions = allowWallActions;
        public static bool AllowsWallActions(Collider2D shape)
        {
            if (shape == null) return false;
            var policy = shape.GetComponentInParent<EntityWallSurface2D>();
            return policy == null || policy._allowWallActions;
        }
    }
}
