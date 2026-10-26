using System.Collections.Generic;
using Ember.Audio;
using Game.Player;
using Unity.Cinemachine;
using UnityEngine;

namespace Game.WindwardPlayer
{
    /// <summary>旧蘑菇动画事件驱动表现；成功弹射才允许播放，表现不写玩家运动。</summary>
    [DisallowMultipleComponent, RequireComponent(typeof(WindwardMushroom), typeof(Animator), typeof(SpriteRenderer))]
    public sealed class WindwardMushroomPresentation : MonoBehaviour
    {
        [SerializeField] private AudioClip _sound;
        [SerializeField, Range(0, 1)] private float _volume = .5f;
        private WindwardMushroom _mushroom;
        private Animator _animator;
        private bool _resetAnimation;
        private bool AnimatorReady => _animator != null && _animator.isActiveAndEnabled &&
            _animator.runtimeAnimatorController != null && _animator.isInitialized;
        private bool _pendingAudio;
        private Vector3 _pendingImpulse;
        private readonly List<EmberAudioPlayback> _sounds = new();
        private CinemachineImpulseManager.ImpulseEvent _impulse;
        private float _impulseExpires;
        public int SoundCount { get; private set; }
        public int ImpulseCount { get; private set; }
        public int AcceptedCount { get; private set; }
        public Vector3 LastImpulseVelocity { get; private set; }
        public float LastAudioTime { get; private set; }
        public int ActiveSoundCount => _sounds.Count;
        public bool AudioPaused { get; private set; }
        public AudioClip Sound => _sound;
        public float Volume => _volume;
        public void Configure(AudioClip sound) => _sound = sound;

        private void OnEnable()
        {
            _mushroom = GetComponent<WindwardMushroom>();
            _animator = GetComponent<Animator>();
            _resetAnimation = true;
            _mushroom.Launched += Accepted;
            _mushroom.CarrierLaunched += CarrierAccepted;
        }
        private void CarrierAccepted(WindwardCarrierMotion target)=>Accepted(null);
        private void Accepted(PlayerLaunchTarget2D target)
        {
            if (!isActiveAndEnabled) return;
            var request = _mushroom.PlayerRequest;
            _pendingImpulse = request.Velocity.x == 0 ? new Vector3(0, .5f, 0)
                : new Vector3(Mathf.Sign(request.Velocity.x), 0, 0);
            _pendingAudio = true;
            AcceptedCount++;
            _resetAnimation = false;
            _animator.SetBool("isOn", true);
        }
        // Original mash-On events are both at t=0; keep their names and order.
        private void Down() { if (AnimatorReady) _animator.SetBool("isOn", false); }
        private void AudioMush()
        {
            if (!_pendingAudio || !isActiveAndEnabled) return;
            _pendingAudio = false;
            if (_sound != null)
            {
                var playback = EmberAudioManager.Instance.PlayOwnedSFX(_sound, _volume);
                playback.SetPaused(Time.timeScale == 0);
                _sounds.Add(playback); SoundCount++;
                LastAudioTime = Time.time;
            }
            CancelImpulse();
            // Original CM2 values: channel=1, shape=1 (Recoil), Uniform, duration=.2.
            var definition = new CinemachineImpulseDefinition
            {
                ImpulseChannel = 1, ImpulseShape = CinemachineImpulseDefinition.ImpulseShapes.Recoil,
                ImpulseType = CinemachineImpulseDefinition.ImpulseTypes.Uniform, ImpulseDuration = .2f
            };
            LastImpulseVelocity = _pendingImpulse;
            _impulse = definition.CreateAndReturnEvent(transform.position, LastImpulseVelocity);
            _impulseExpires = CinemachineImpulseManager.Instance.CurrentTime + .2f;
            ImpulseCount++;
        }
        private void Update()
        {
            // Re-enable can precede Animator initialization; clear the previous visual trigger once ready.
            if (_resetAnimation && AnimatorReady) { Down(); _resetAnimation = false; }
            AudioPaused = Time.timeScale == 0;
            // Time.timeScale can change after this frame's animation delta was cached.
            // Freeze this owned source-speed=1 Animator before its evaluation as well.
            _animator.speed = AudioPaused ? 0 : 1;
            for (int i = _sounds.Count - 1; i >= 0; --i)
            {
                var sound = _sounds[i]; sound.SetPaused(AudioPaused);
                if (sound.IsFinished) { sound.Dispose(); _sounds.RemoveAt(i); }
            }
        }
        private void CancelImpulse()
        {
            float now = CinemachineImpulseManager.Instance.CurrentTime;
            if (_impulse != null && now < _impulseExpires) _impulse.Cancel(now, true);
            _impulse = null;
        }
        private void OnDisable()
        {
            if (_mushroom != null) _mushroom.Launched -= Accepted;
            if (_mushroom != null) _mushroom.CarrierLaunched -= CarrierAccepted;
            _pendingAudio = false;
            Down();
            if (_animator != null) _animator.speed = 1;
            foreach (var sound in _sounds) sound.Dispose();
            _sounds.Clear(); CancelImpulse();
        }
    }
}
