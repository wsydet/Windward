using System;
using Game.Player;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Game.WindwardPlayer
{
    /// <summary>原隐藏墙的一次性视觉揭示；不拥有或修改任何碰撞器。</summary>
    [DisallowMultipleComponent]
    public sealed class WindwardSecretWall : MonoBehaviour
    {
        [SerializeField] private Tilemap _visual;
        [SerializeField] private float _fadeTime=1;
        private bool _revealed;
        public bool Revealed => _revealed;
        public int RevealCount { get; private set; }
        public float Alpha => _visual!=null?_visual.color.a:0;
        public void Configure(Tilemap visual,float fadeTime)
        {
            if(visual==null || !float.IsFinite(fadeTime) || fadeTime<=0)throw new ArgumentException("Valid tilemap and positive fade duration required");
            if(_revealed)throw new InvalidOperationException("Cannot reconfigure revealed wall");
            _visual=visual;_fadeTime=fadeTime;
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if(!isActiveAndEnabled || _revealed || other==null)return;
            var player=other.GetComponentInParent<PlayerController>();
            if(player==null || !player.isActiveAndEnabled)return;
            _revealed=true;RevealCount++;
        }
        private void Update()
        {
            if(!_revealed || _visual==null || _visual.color.a<=0 || Time.timeScale<=0)return;
            var color=_visual.color;color.a=Mathf.Max(0,color.a-Time.deltaTime/_fadeTime);_visual.color=color;
        }
    }
}
