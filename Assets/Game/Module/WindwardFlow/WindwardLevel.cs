using Game.Player;
using UnityEngine;
using Game.Entity;
using System;

namespace Game.WindwardFlow
{
    [CreateAssetMenu(menuName = "Windward/Level")]
    public sealed class WindwardLevel : ScriptableObject
    {
        [SerializeField] private string _levelId, _scenePath, _entrySpawnId, _bgmKey;
        [SerializeField] private PlayerConfig _playerConfig;
        [SerializeField] private WindwardLevel _next;
        [SerializeField] private WindwardRoomTrial _roomTrial;
        [SerializeField] private WindwardChapterRoute _chapterRoute;
        public WindwardChapterRoute ChapterRoute => _chapterRoute;
        public WindwardRoomTrial RoomTrial => _roomTrial;
        public string LevelId => _levelId;
        public string ScenePath => _scenePath;
        public string EntrySpawnId => _entrySpawnId;
        public string BgmKey => _bgmKey;
        public WindwardLevel Next => _next;
        public PlayerConfig PlayerConfig => _playerConfig;
#if UNITY_EDITOR
        // 仅冻结本次直达入口，原 Level 和 Trial 保持 P1，继续与重开走正式路径。
        internal PlayerEntryRequest CreatePilotEntry(string roomId, WindwardAbilityRun seed)
        {
            var copy = Instantiate(this);
            copy._roomTrial = Instantiate(_roomTrial);
            try
            {
                copy._roomTrial.AnalysisSeed = seed;
                copy._roomTrial.startRoom = roomId;
                copy._roomTrial.startPort = "";
                copy._entrySpawnId = roomId + ".default";
                return copy.CreateEntry();
            }
            finally
            {
                Destroy(copy._roomTrial);
                Destroy(copy);
            }
        }
#endif
        public PlayerEntryRequest CreateEntry(PlatformerSnapshot snapshot = null)
        {
            WindwardRoomPlan roomPlan=null;PlayerEntryRequest entry=null;
            try
            {
                _chapterRoute?.Validate();
                var initialAbilities = WindwardPlaytestAbilities.Enabled && _roomTrial?.graph?.IsWindpathPilot != true
                    ? WindwardPlaytestAbilities.Capture(_playerConfig.Powers) : _chapterRoute?.first == this
                    ? _chapterRoute.startingProfile?.Capture(_playerConfig.Powers) : null;
                roomPlan=_roomTrial?.Capture(_playerConfig.Powers, _entrySpawnId, initialAbilities);
                if (roomPlan != null && snapshot == null)
                {
                    var life = _playerConfig.Scheme.Life;
                    if (!float.IsFinite(roomPlan.Health) || roomPlan.Health <= 0 || roomPlan.Health > life.Maximum)
                        throw new InvalidOperationException("小关试玩生命初态超出方案范围。");
                    using var powers = PlayerPowerSession.CreateNewGame(_playerConfig.Powers);
                    snapshot = new PlatformerSnapshot(_playerConfig.Scene, roomPlan.StartSpawn, Vector2.zero, true, powers.Capture(),
                        _playerConfig.EnableEffects, Array.Empty<EntityTimedEffectSnapshot>(), new PlatformerLifeRecord(life.Enabled, roomPlan.Health));
                }
                if (roomPlan?.Abilities != null && snapshot != null)
                {
                    var effects = new EntityTimedEffectSnapshot[snapshot.EffectCount];
                    for (int i = 0; i < effects.Length; i++) effects[i] = snapshot.GetEffect(i);
                    snapshot = new PlatformerSnapshot(snapshot.Scene, snapshot.Position, snapshot.Velocity,
                        snapshot.FacesRight, roomPlan.Abilities.Restrict(snapshot.Powers), snapshot.EffectsInstalled, effects, snapshot.Life);
                }
                entry = PlayerEntryRequest.ForLevel(_levelId, _scenePath, _playerConfig, snapshot);
                if(roomPlan!=null){entry.OwnScenePreparation(roomPlan);roomPlan=null;}
                return entry;
            }
            catch { entry?.Dispose(); throw; }
            finally { roomPlan?.Dispose(); }
        }
    }
}
