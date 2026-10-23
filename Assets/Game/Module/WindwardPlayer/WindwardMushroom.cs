using System;
using System.Collections.Generic;
using Ember.Basic;
using Game.Entity;
using Game.Player;
using UnityEngine;

namespace Game.WindwardPlayer
{
    /// <summary>
    /// 普通方向蘑菇的玩家触发。旧规则只在进入时弹射；同一玩家的多个碰撞体
    /// 共用一次占位，完全离开后才可再次触发。载具接入另受 S3 碰撞契约约束。
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WindwardMushroom : MonoBehaviour
    {
        [SerializeField] private string _sourceId = "windward-mushroom";
        [SerializeField] private bool _up = true;
        [SerializeField] private int _direction = 1;
        [SerializeField] private float _upSpeed = 20;
        [SerializeField] private float _sideSpeedX = 20;
        [SerializeField] private float _sideSpeedY = 10;
        [SerializeField, Min(0)] private int _sourceHoldFrames = 12;
        [SerializeField] private LaunchTailSpec2D _tail;

        private readonly Dictionary<PlayerLaunchTarget2D, HashSet<Collider2D>> _contacts = new();
        private readonly List<PlayerLaunchTarget2D> _expired = new();
        private readonly WindwardCarrierLaunchContacts _carriers=new();
        public event Action<WindwardCarrierMotion> CarrierLaunched;
        public LaunchRequest2D CarrierRequest=>new LaunchRequest2D(_sourceId,new Vector2(_up?0:_direction*.75f*_sideSpeedX,_up?_upSpeed:_sideSpeedY),LaunchMode2D.ConstantRise,(_sourceHoldFrames+1f)/60f,LaunchEnd2D.ContinueVelocity,horizontal:_up?LaunchHorizontal2D.PreserveControl:LaunchHorizontal2D.HoldRequestVelocity);

        public event Action<PlayerLaunchTarget2D> Launched;
        public LaunchRequest2D PlayerRequest => WindwardMechanismLaunch.ForPlayer(_sourceId,
            _up ? new Vector2(0, _upSpeed) : new Vector2(_direction * _sideSpeedX, _sideSpeedY),
            (_sourceHoldFrames + 1f) / 60f, _up, tail: _tail);

        public void ConfigureTail(LaunchTailSpec2D tail)
        {
            tail.Validate();
            _tail = tail;
        }

        public void Configure(string sourceId, bool up, int direction, float upSpeed = 20,
            float sideSpeedX = 20, float sideSpeedY = 10, int sourceHoldFrames = 12)
        {
            if (string.IsNullOrWhiteSpace(sourceId) ||
                (up ? direction < -1 || direction > 1 : direction != -1 && direction != 1) ||
                !float.IsFinite(upSpeed) || upSpeed < 0 || (up && upSpeed == 0) ||
                !float.IsFinite(sideSpeedX) || sideSpeedX < 0 ||
                !float.IsFinite(sideSpeedY) || sideSpeedY < 0 || (!up && sideSpeedY == 0) || sourceHoldFrames < 0)
                throw new ArgumentException("蘑菇需要来源ID、左右方向、有效速度和非负旧保持帧数。");
            _sourceId = sourceId; _up = up; _direction = direction;
            _upSpeed = upSpeed; _sideSpeedX = sideSpeedX; _sideSpeedY = sideSpeedY;
            _sourceHoldFrames = sourceHoldFrames;
        }

        private void OnTriggerEnter2D(Collider2D other) => TryEnter(other);
        private void OnTriggerExit2D(Collider2D other) => Exit(other);
        private void OnDisable() { _contacts.Clear();_carriers.Clear(); }

        // Public project entry points also permit deterministic duplicate/disable boundary probes.
        // Actual gameplay uses Unity trigger callbacks, not per-frame polling.
        public bool TryEnter(Collider2D other)
        {
            if (!isActiveAndEnabled || other == null || !other.enabled ||
                !other.gameObject.activeInHierarchy) return false;
            Prune();
            var target = other.GetComponentInParent<PlayerLaunchTarget2D>();
            if (target == null)
            {
                bool accepted=_carriers.TryEnter(other,this,_=>CarrierRequest);
                if(accepted)CarrierLaunched?.Invoke(other.GetComponentInParent<WindwardCarrierMotion>());
                return accepted;
            }
            if (_contacts.TryGetValue(target, out var existing))
            {
                existing.Add(other);
                return false;
            }
            _contacts.Add(target, new HashSet<Collider2D> { other });
            // The accepted request is frozen by T03. Subsequent configuration changes
            // affect only a later entry, never an already active launch.
            if (target.TryLaunch(this, PlayerRequest) != LaunchResult2D.Accepted) return false;
            if (Launched != null)
                foreach (Action<PlayerLaunchTarget2D> callback in Launched.GetInvocationList())
                    try { callback(target); }
                    catch (Exception error) { EmberDebug.LogError("Game.WindwardPlayer", "蘑菇表现通知失败：" + error); }
            return true;
        }

        public void Exit(Collider2D other)
        {
            _carriers.Exit(other);
            foreach (var pair in _contacts) pair.Value.Remove(other);
            Prune();
        }

        private void Prune()
        {
            _expired.Clear();
            foreach (var pair in _contacts)
            {
                pair.Value.RemoveWhere(c => c == null || !c.enabled || !c.gameObject.activeInHierarchy);
                if (pair.Key == null || pair.Value.Count == 0) _expired.Add(pair.Key);
            }
            foreach (var target in _expired) _contacts.Remove(target);
            _expired.Clear();
        }
    }
}
