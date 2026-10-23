using System;
using UnityEngine;
using Game.WindwardWind;
using Game.Player;

namespace Game.WindwardPlayer
{
    /// <summary>Windward 挥旗唯一配置；由项目根 Definition 捕获，运行只读标量快照。</summary>
    public sealed class WindwardFlagSettings : ScriptableObject
    {
        #region 编辑器面板参数
        [SerializeField] private WindwardWindField _fieldPrefab;
        [SerializeField] private AudioClip _sound;
        [SerializeField] private float _soundVolume = .5f;
        [SerializeField] private float _directionTime = 2f / 60;
        [SerializeField] private float _generateTime = 9f / 60;
        [SerializeField] private float _soundTime = 10f / 60;
        [SerializeField] private float _reboundTime = 13f / 60;
        [SerializeField] private float _releaseTime = 17f / 60;
        [SerializeField] private float _endTime = 27f / 60;
        [SerializeField] private float _jumpInputAge = 2f / 60;
        [SerializeField] private float _recoilSpeed = 15;
        [SerializeField] private float _reboundSpeed = 14;
        [SerializeField] private float _weakLifetime = 1.5f;
        [SerializeField] private float _impulseStrength = .5f, _impulseDuration = .2f;
        [SerializeField] private Vector2 _fieldOffsetFromFeet = new(7.6f, 3);
        [SerializeField] private PlayerFlightSpec _reboundFlight;
        [SerializeField] private WindwardWaveTrajectory _trajectory;
        #endregion
        // --------------------------------------------------------
        #region 外部方法
        public WindwardFlagTuning Capture()
        {
            _reboundFlight.Validate();
            _trajectory.Validate();
            if (_trajectory.Enabled && (!_reboundFlight.Enabled || Physics2D.gravity.x != 0 || Physics2D.gravity.y >= 0))
                throw new InvalidOperationException("完整挥旗轨迹需要独立下降策略和竖直向下世界重力。");
            float[] times = { _directionTime, _generateTime, _soundTime, _reboundTime, _releaseTime, _endTime };
            float previous = 0;
            foreach (float time in times)
            {
                if (!float.IsFinite(time) || time <= previous) throw new InvalidOperationException("挥旗时间线必须有限且严格递增。");
                previous = time;
            }
            if (_fieldPrefab == null || _sound == null || !float.IsFinite(_weakLifetime) || _weakLifetime <= 0 ||
                !float.IsFinite(_jumpInputAge) || _jumpInputAge < 0 || !float.IsFinite(_recoilSpeed) || _recoilSpeed <= 0 ||
                !float.IsFinite(_reboundSpeed) || _reboundSpeed <= 0 || !float.IsFinite(_soundVolume) || _soundVolume < 0 || _soundVolume > 1 ||
                !float.IsFinite(_fieldOffsetFromFeet.x) || !float.IsFinite(_fieldOffsetFromFeet.y))
                throw new InvalidOperationException("挥旗配置缺少素材或参数非法。");
            if (!float.IsFinite(_impulseStrength) || _impulseStrength < 0 || !float.IsFinite(_impulseDuration) || _impulseDuration <= 0)
                throw new InvalidOperationException("挥旗冲量配置非法。");
            return new WindwardFlagTuning(_fieldPrefab, _sound, _soundVolume, _directionTime, _generateTime, _soundTime,
                _reboundTime, _releaseTime, _endTime, _jumpInputAge, _recoilSpeed, _reboundSpeed, _weakLifetime, _fieldOffsetFromFeet, _impulseStrength, _impulseDuration, _reboundFlight, _trajectory);
        }
        public void ConfigureReboundFlight(PlayerFlightSpec flight) { flight.Validate(); _reboundFlight = flight; }
        public void ConfigureTrajectory(WindwardWaveTrajectory trajectory) { trajectory.Validate(); _trajectory = trajectory; }
        #endregion
    }

    /// <summary>挥旗专属准备和回弹时间段；默认关闭，按值冻结，不修改玩家公共手感。</summary>
    [Serializable]
    public struct WindwardWaveTrajectory
    {
        [SerializeField] private bool _enabled;
        [SerializeField] private float _preparationHorizontal, _preparationVertical, _acceleration, _slowSpeed, _slowAcceleration;
        public bool Enabled => _enabled;
        public float PreparationHorizontal => _preparationHorizontal;
        public float PreparationVertical => _preparationVertical;
        public float Acceleration => _acceleration;
        public float SlowSpeed => _slowSpeed;
        public float SlowAcceleration => _slowAcceleration;
        public WindwardWaveTrajectory(float horizontal, float vertical, float acceleration, float slowSpeed, float slowAcceleration)
        {
            _enabled = true; _preparationHorizontal = horizontal; _preparationVertical = vertical;
            _acceleration = acceleration; _slowSpeed = slowSpeed; _slowAcceleration = slowAcceleration; Validate();
        }
        public void Validate()
        {
            if (!_enabled) return;
            foreach (float value in new[] {_preparationHorizontal, _preparationVertical, _acceleration, _slowSpeed, _slowAcceleration})
                if (!float.IsFinite(value) || value <= 0) throw new InvalidOperationException("挥旗轨迹参数必须有限且大于0。");
            if (_slowAcceleration > _acceleration) throw new InvalidOperationException("挥旗低速区加速度不得大于常规值。");
        }
    }

    public sealed class WindwardFlagTuning
    {
        public readonly WindwardWindField Field;
        public readonly AudioClip Sound;
        public readonly float Volume, DirectionTime, GenerateTime, SoundTime, ReboundTime, ReleaseTime, EndTime,
            JumpInputAge, RecoilSpeed, ReboundSpeed, WeakLifetime;
        public readonly Vector2 Offset;
        public readonly float ImpulseStrength, ImpulseDuration;
        public readonly PlayerFlightSpec ReboundFlight;
        public readonly WindwardWaveTrajectory Trajectory;
        internal WindwardFlagTuning(WindwardWindField field, AudioClip sound, float volume, float directionTime, float generateTime,
            float soundTime, float reboundTime, float releaseTime, float endTime, float jumpInputAge, float recoilSpeed,
            float reboundSpeed, float weakLifetime, Vector2 offset, float impulseStrength, float impulseDuration, PlayerFlightSpec reboundFlight, WindwardWaveTrajectory trajectory)
        {
            Field = field; Sound = sound; Volume = volume; DirectionTime = directionTime; GenerateTime = generateTime;
            ReboundFlight = reboundFlight;
            Trajectory = trajectory;
            ImpulseStrength = impulseStrength; ImpulseDuration = impulseDuration;
            SoundTime = soundTime; ReboundTime = reboundTime; ReleaseTime = releaseTime; EndTime = endTime;
            JumpInputAge = jumpInputAge; RecoilSpeed = recoilSpeed; ReboundSpeed = reboundSpeed; WeakLifetime = weakLifetime; Offset = offset;
        }
    }
}
