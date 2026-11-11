using System;
using System.Linq;
using UnityEngine;

namespace Game.WindwardStickers
{
    /// <summary>正式拾取身份与旧场景来源。定义保留未投放项，拾取目录不赠送物品。</summary>
    public sealed class WindwardStickerCatalog : ScriptableObject
    {
        [Serializable] private sealed class Pickup
        {
            public string pickupId, levelId, sourceScene, sourcePrefabInstance;
            public int typeId;
            public Vector3 position;
        }
        [SerializeField] private int[] _definitionIds = Array.Empty<int>();
        [SerializeField] private Pickup[] _pickups = Array.Empty<Pickup>();
        [SerializeField] private bool _authoringCatalog;
        public int DefinitionCount => _definitionIds.Length;
        public int PickupCount => _pickups.Length;
        public bool RequiresFixedPlacement => !_authoringCatalog;
        public void Validate()
        {
            if (_authoringCatalog)
            {
                if (_definitionIds.Length == 0 || _pickups.Any(p => p == null || string.IsNullOrWhiteSpace(p.pickupId) ||
                    string.IsNullOrWhiteSpace(p.levelId) || !_definitionIds.Contains(p.typeId) || p.typeId == 0 || p.typeId == 3 ||
                    !float.IsFinite(p.position.x) || !float.IsFinite(p.position.y)) ||
                    _pickups.Select(p => p.pickupId).Distinct(StringComparer.Ordinal).Count() != _pickups.Length)
                    throw new InvalidOperationException("候选拾取目录身份或位置无效。");
                return;
            }
            if (!_definitionIds.OrderBy(x => x).SequenceEqual(new[] { 0, 1, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13 }) ||
                _pickups.Length != 11 || _pickups.Any(p => p == null || string.IsNullOrWhiteSpace(p.pickupId) ||
                    string.IsNullOrWhiteSpace(p.sourceScene) || string.IsNullOrWhiteSpace(p.sourcePrefabInstance) ||
                    !_definitionIds.Contains(p.typeId) || p.typeId == 0 || p.typeId == 3 ||
                    !float.IsFinite(p.position.x) || !float.IsFinite(p.position.y)) ||
                _pickups.Select(p => p.pickupId).Distinct(StringComparer.Ordinal).Count() != 11 ||
                _pickups.Count(p => p.levelId == "prologue") != 1 || _pickups.Count(p => p.levelId == "forest") != 10)
                throw new InvalidOperationException("Windward 贴纸目录不符合已批准的 13 定义／11 点范围。");
        }
        public bool TryResolve(string pickupId, out string levelId, out int typeId, out Vector3 position)
        {
            var value = _pickups.FirstOrDefault(p => p.pickupId == pickupId);
            levelId = value?.levelId; typeId = value?.typeId ?? -1; position = value?.position ?? default;
            return value != null;
        }
    }
}
