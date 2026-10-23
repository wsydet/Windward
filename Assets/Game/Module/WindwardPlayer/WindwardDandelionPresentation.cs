using Game.Player;
using Unity.Cinemachine;
using UnityEngine;

namespace Game.WindwardPlayer
{
    // Original controller/position curves live on a visual child, never on trigger geometry.
    [RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
    public sealed class WindwardDandelionPresentation : MonoBehaviour
    {
        private WindwardDandelion _flower;
        private Animator _animator;
        private bool _wasWind;
        private CinemachineImpulseManager.ImpulseEvent _impulse;
        private float _expires;
        public int AcceptedCount { get; private set; }
        public int ImpulseCount { get; private set; }
        public Vector3 LastImpulse { get; private set; }
        private void OnEnable()
        {
            _flower=GetComponentInParent<WindwardDandelion>(); _animator=GetComponent<Animator>();
            _flower.Launched+=Accepted; _wasWind=false;
            _flower.CarrierLaunched+=CarrierAccepted;
        }
        private void CarrierAccepted(WindwardCarrierMotion target)=>Play(_flower.CarrierRequestAt(target.transform.position.x).Velocity);
        private void Accepted(PlayerLaunchTarget2D target)
            =>Play(_flower.RequestAt(target.transform.position.x).Velocity);
        private void Play(Vector2 v)
        {
            if(!isActiveAndEnabled) return;
            Down(); _animator.SetBool("isOn",true);
            _animator.SetBool(v.x==0?"isUp":v.x>0?"isRight":"isLeft",true);
            LastImpulse=v.x==0?new Vector3(0,.5f):new Vector3(Mathf.Sign(v.x)*.5f,0);
            Cancel();
            var def=new CinemachineImpulseDefinition { ImpulseChannel=1,
                ImpulseShape=CinemachineImpulseDefinition.ImpulseShapes.Recoil,
                ImpulseType=CinemachineImpulseDefinition.ImpulseTypes.Uniform, ImpulseDuration=.1f };
            _impulse=def.CreateAndReturnEvent(_flower.transform.position,LastImpulse);
            _expires=CinemachineImpulseManager.Instance.CurrentTime+.1f;
            AcceptedCount++; if(_impulse!=null) ImpulseCount++;
        }
        private void Update()
        {
            _animator.speed=Time.timeScale==0?0:1;
            if(!_flower.isActiveAndEnabled)
            {
                Down(); Cancel(); _animator.SetBool("isDis",false);
                transform.localScale=Vector3.one; _wasWind=false;
                return;
            }
            bool wind=_flower.InWind;
            if(wind&&!_wasWind) _animator.SetBool("isOn",true);
            _animator.SetBool("isDis",wind || !_flower.LaunchEnabled);
            transform.localScale=new Vector3(wind?_flower.WindDirection:1,1,1);
            _wasWind=wind;
        }
        private void Down()
        { foreach(var key in new[]{"isOn","isLeft","isRight","isUp"}) _animator.SetBool(key,false); }
        private void Cancel()
        {
            float now=CinemachineImpulseManager.Instance.CurrentTime;
            if(_impulse!=null&&now<_expires) _impulse.Cancel(now,true);
            _impulse=null;
        }
        private void OnDisable()
        {
            if(_flower!=null) _flower.Launched-=Accepted;
            if(_flower!=null) _flower.CarrierLaunched-=CarrierAccepted;
            Cancel(); if(_animator!=null) { Down(); _animator.SetBool("isDis",false); _animator.speed=1; }
            transform.localPosition=Vector3.zero; transform.localScale=Vector3.one;
        }
    }
}
