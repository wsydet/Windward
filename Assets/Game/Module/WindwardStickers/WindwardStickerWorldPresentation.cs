using Ember.Audio;
using UnityEngine;

namespace Game.WindwardStickers
{
    /// <summary>Original sprite-only idle and one-second pickup effect. Never moves the trigger.</summary>
    [RequireComponent(typeof(WindwardStickerPickup), typeof(SpriteRenderer))]
    public sealed class WindwardStickerWorldPresentation : MonoBehaviour
    {
        [SerializeField] private Sprite[] _idleFrames, _effectFrames;
        [SerializeField] private float[] _idleTimes, _effectTimes;
        [SerializeField] private AudioClip _sound;
        public const float IdleDuration = 1.1833333f;
        public const float EffectDuration = 1f;
        private WindwardStickerPickup _pickup;
        private SpriteRenderer _visual, _effect;
        private EmberAudioPlayback _audio;
        private float _idleElapsed, _effectElapsed;
        public int EffectStarts { get; private set; }
        public int SoundStarts { get; private set; }
        public bool EffectAlive => _effect != null;
        public Sprite EffectSprite => _effect == null ? null : _effect.sprite;
        public float EffectElapsed => _effectElapsed;
        public bool Configured => _idleFrames?.Length == 36 && _idleTimes?.Length == 36 &&
            _effectFrames?.Length == 10 && _effectTimes?.Length == 10 && _sound != null &&
            System.Array.TrueForAll(_idleFrames, s => s != null) && System.Array.TrueForAll(_effectFrames, s => s != null);
        private void Awake()
        { _pickup = GetComponent<WindwardStickerPickup>(); _visual = GetComponent<SpriteRenderer>(); }
        private static Sprite Sample(Sprite[] frames, float[] times, float elapsed)
        {
            int i = frames.Length - 1;
            while (i > 0 && times[i] > elapsed) i--;
            return frames[i];
        }
        private void LateUpdate()
        {
            if (!Configured) return;
            if (_pickup.Ready && !_pickup.Collected)
            {
                _idleElapsed = (_idleElapsed + Time.deltaTime) % IdleDuration;
                var next = Sample(_idleFrames, _idleTimes, _idleElapsed);
                if (_visual.sprite != next) _visual.sprite = next;
            }
            if (_effect == null) return;
            _effectElapsed += Time.deltaTime;
            if (_effectElapsed >= EffectDuration) { ClearEffect(); return; }
            var effectFrame = Sample(_effectFrames, _effectTimes, _effectElapsed);
            if (_effect.sprite != effectFrame) _effect.sprite = effectFrame;
        }
        // Called only after a successful new progress commit, never during restore or save retry.
        public void PresentCollected()
        {
            if (!Configured || !_pickup.Collected || _pickup.Commits == 0 || EffectStarts != 0) return;
            EffectStarts++;
            var go = new GameObject("Sticker pickup shine");
            go.transform.SetParent(transform, false);
            _effect = go.AddComponent<SpriteRenderer>();
            _effect.sortingLayerID = _visual.sortingLayerID; _effect.sortingOrder = _visual.sortingOrder;
            _effect.sprite = _effectFrames[0]; _effectElapsed = 0;
            _audio = EmberAudioManager.Instance.PlayOwnedSFX(_sound, .7f); SoundStarts++;
        }
        private void ClearEffect()
        {
            if (_effect != null) { _effect.enabled = false; Destroy(_effect.gameObject); _effect = null; }
            _audio?.Dispose(); _audio = null;
        }
        private void OnDisable() => ClearEffect();
    }
}
