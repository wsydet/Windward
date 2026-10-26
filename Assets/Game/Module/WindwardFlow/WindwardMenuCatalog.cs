using System;
using UnityEngine;
namespace Game.WindwardFlow
{
    [CreateAssetMenu(menuName = "Windward/Menu Catalog")]
    public sealed class WindwardMenuCatalog : ScriptableObject
    {
        [SerializeField] private WindwardLevel _first;
        public WindwardLevel First => _first;
        public WindwardLevel Find(string id)
        {
            var level = _first;
            for (int i = 0; level != null && i < 3; i++, level = level.Next) if (level.LevelId == id) return level;
            throw new InvalidOperationException("存档没有匹配的正式关卡：" + id);
        }
    }
}
