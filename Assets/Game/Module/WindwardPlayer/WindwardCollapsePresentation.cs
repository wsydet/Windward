using Game.Entity;
using UnityEngine;

namespace Game.WindwardPlayer
{
    [RequireComponent(typeof(Animator),typeof(AudioSource))]
    public sealed class WindwardCollapsePresentation : MonoBehaviour
    {
        private CollapsingPlatform2D _platform;
        private Animator _animator;
        private AudioSource _audio;
        private bool _paused;
        public int AudibleEventCount { get; private set; }
        private void OnEnable()
        {
            _platform=GetComponentInParent<CollapsingPlatform2D>();
            _animator=GetComponent<Animator>(); _audio=GetComponent<AudioSource>();
        }
        private void Update()
        {
            if(!_platform.isActiveAndEnabled)
            {
                _audio.Stop(); _animator.SetBool("isTouch",false); _animator.SetBool("isLive",false);
                return;
            }
            bool paused=Time.timeScale==0;
            _animator.speed=paused?0:1;
            if(paused!=_paused) {if(paused)_audio.Pause();else _audio.UnPause(); _paused=paused;}
            var phase=_platform.Phase;
            _animator.SetBool("isTouch",phase==CollapsingPlatformPhase.Counting);
            _animator.SetBool("isLive",_platform.isActiveAndEnabled && (phase==CollapsingPlatformPhase.Ready || phase==CollapsingPlatformPhase.Counting));
        }
        // Original animation event; muted sibling tiles preserve their original volume.
        private void AudioPlay()
        {
            if(!isActiveAndEnabled || !_platform.isActiveAndEnabled || _audio.clip==null) return;
            _audio.Play(); if(Time.timeScale==0)_audio.Pause();
            if(_audio.volume>0) AudibleEventCount++;
        }
        private void OnDisable(){if(_audio!=null)_audio.Stop(); _paused=false;}
    }
}
