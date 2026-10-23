using Game.Player;
using UnityEngine;

namespace Game.WindwardFlow
{
    [CreateAssetMenu(menuName = "Windward/Level")]
    public sealed class WindwardLevel : ScriptableObject
    {
        [SerializeField] private string _levelId, _scenePath, _entrySpawnId, _bgmKey;
        [SerializeField] private PlayerConfig _playerConfig;
        [SerializeField] private WindwardLevel _next;
        public string LevelId => _levelId;
        public string ScenePath => _scenePath;
        public string EntrySpawnId => _entrySpawnId;
        public string BgmKey => _bgmKey;
        public WindwardLevel Next => _next;
        public PlayerEntryRequest CreateEntry(PlatformerSnapshot snapshot = null)
            => PlayerEntryRequest.ForLevel(_levelId, _scenePath, _playerConfig, snapshot);
    }
}
