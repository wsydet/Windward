using Game.Entity;
using UnityEngine;

namespace Game.WindwardFlow
{
    [RequireComponent(typeof(EntityRegion2D))]
    public sealed class WindwardRegion : MonoBehaviour
    {
        [SerializeField] private WindwardRegionKind _kind;
        public WindwardRegionKind Kind => _kind;
    }
}
