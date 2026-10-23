using System;
using System.Collections.Generic;
using Ember.Basic;
using Game.Entity;
using Game.Player;
using Game.WindwardWind;
using UnityEngine;

namespace Game.WindwardPlayer
{
    /// <summary>蒲公英玩家侧：分区弹射、独立风探头和占位恢复。载具弹射另待P01/P04。</summary>
    [DisallowMultipleComponent]
    public sealed class WindwardDandelion : MonoBehaviour
    {
        [SerializeField] private string _sourceId = "windward-dandelion";
        [SerializeField] private BoxCollider2D _launchShape;
        [SerializeField] private BoxCollider2D _windProbe;
        [SerializeField] private float _sideX = 15, _sideY = 10, _partition = .6f;
        [SerializeField] private int _holdFrames = 5;
        [SerializeField] private LaunchTailSpec2D _tail;
        private readonly Dictionary<PlayerLaunchTarget2D, HashSet<Collider2D>> _contacts = new();
        private readonly List<PlayerLaunchTarget2D> _stale = new();
        private readonly WindwardCarrierLaunchContacts _carriers=new();
        public event Action<WindwardCarrierMotion> CarrierLaunched;
        public LaunchRequest2D CarrierRequestAt(float x)=>new LaunchRequest2D(_sourceId,x>=transform.position.x?new Vector2(.5f*_sideX,.8f*_sideY):new Vector2(-.7f*_sideX,.5f*_sideY),LaunchMode2D.ConstantRise,(_holdFrames+1f)/60f,LaunchEnd2D.ContinueVelocity);
        public bool InWind { get; private set; }
        public int WindDirection { get; private set; } = 1;
        public bool Occupied { get; private set; }
        public bool LaunchEnabled => isActiveAndEnabled && _launchShape != null && _launchShape.enabled;
        public event Action<PlayerLaunchTarget2D> Launched;

        public void Configure(string id, BoxCollider2D launch, BoxCollider2D probe,
            LaunchTailSpec2D tail, float sideX = 15, float sideY = 10, int holdFrames = 5, float partition = .6f)
        {
            if (string.IsNullOrWhiteSpace(id) || launch == null || probe == null || launch == probe ||
                !float.IsFinite(sideX) || sideX <= 0 || !float.IsFinite(sideY) || sideY <= 0 ||
                !float.IsFinite(partition) || partition <= 0 || holdFrames < 0)
                throw new ArgumentException("蒲公英需要独立的弹射盒/风探头和有效参数。");
            tail.Validate();
            _sourceId = id; _launchShape = launch; _windProbe = probe; _tail = tail;
            _sideX = sideX; _sideY = sideY; _holdFrames = holdFrames; _partition = partition;
            launch.isTrigger = true; probe.isTrigger = true;
        }

        public LaunchRequest2D RequestAt(float playerWorldX)
        {
            float dx = playerWorldX - transform.position.x;
            bool up = dx >= -_partition && dx < _partition;
            return WindwardMechanismLaunch.ForPlayer(_sourceId,
                up ? new Vector2(0, 1.5f * _sideY) : new Vector2(dx >= _partition ? _sideX : -_sideX, _sideY),
                (_holdFrames + (up ? 5 : 0) + 1f) / 60f, up, tail: _tail);
        }

        private static Collider2D[] Overlaps(BoxCollider2D box)
        {
            var t = box.transform;
            var scale = t.lossyScale;
            return Physics2D.OverlapBoxAll(t.TransformPoint(box.offset),
                new Vector2(Mathf.Abs(scale.x) * box.size.x, Mathf.Abs(scale.y) * box.size.y),
                t.eulerAngles.z);
        }

        private void FixedUpdate() => RefreshGate();
        public void RefreshGate()
        {
            if (!isActiveAndEnabled || _launchShape == null || _windProbe == null) return;
            InWind = false;
            foreach (var c in Overlaps(_windProbe))
            {
                var field = c.GetComponentInParent<WindwardWindField>();
                if (field != null && field.isActiveAndEnabled && field.IsAlive) { InWind = true; WindDirection = field.Direction; }
            }
            Occupied = false;
            foreach (var c in Overlaps(_launchShape))
                if (c.GetComponentInParent<PlayerLaunchTarget2D>() != null ||
                    c.GetComponentInParent<TranslationSupportLaunchTarget2D>() != null)
                { Occupied = true; break; }
            if (InWind) _launchShape.enabled = false;
            else if (!Occupied) _launchShape.enabled = true;
            Prune();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            // The independent probe also participates in trigger callbacks: only launch-box contacts count.
            if (_launchShape != null && _launchShape.enabled && _launchShape.IsTouching(other)) TryEnter(other);
        }
        private void OnTriggerExit2D(Collider2D other) => Exit(other);
        public bool TryEnter(Collider2D other)
        {
            RefreshGate();
            if (!LaunchEnabled || other == null || !other.enabled || !other.gameObject.activeInHierarchy) return false;
            var target = other.GetComponentInParent<PlayerLaunchTarget2D>();
            if (target == null)
            {
                bool accepted=_carriers.TryEnter(other,this,c=>CarrierRequestAt(c.transform.position.x));
                if(accepted)CarrierLaunched?.Invoke(other.GetComponentInParent<WindwardCarrierMotion>());
                return accepted;
            }
            Prune();
            if (_contacts.TryGetValue(target, out var contacts)) { contacts.Add(other); return false; }
            _contacts.Add(target, new HashSet<Collider2D> { other });
            if (target.TryLaunch(this, RequestAt(target.transform.position.x)) != LaunchResult2D.Accepted) return false;
            if (Launched != null)
                foreach (Action<PlayerLaunchTarget2D> callback in Launched.GetInvocationList())
                    try { callback(target); } catch (Exception e) { EmberDebug.LogException("Game.WindwardPlayer", e); }
            return true;
        }
        public void Exit(Collider2D other)
        {
            if (_launchShape != null && _launchShape.enabled && other != null && _launchShape.IsTouching(other)) return;
            _carriers.Exit(other);
            foreach (var pair in _contacts) pair.Value.Remove(other);
            Prune();
        }
        private void Prune()
        {
            _stale.Clear();
            foreach (var pair in _contacts)
            {
                pair.Value.RemoveWhere(c => c == null || !c.enabled || !c.gameObject.activeInHierarchy);
                if (pair.Key == null || pair.Value.Count == 0) _stale.Add(pair.Key);
            }
            foreach (var target in _stale) _contacts.Remove(target);
        }
        private void OnDisable()
        {
            _contacts.Clear(); InWind = false; Occupied = false;
            _carriers.Clear();
            if (_launchShape != null) _launchShape.enabled = false;
        }
    }
}
