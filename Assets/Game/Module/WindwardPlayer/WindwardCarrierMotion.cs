using System;
using System.Collections.Generic;
using Game.Entity;
using Game.Player;
using Game.WindwardWind;
using UnityEngine;

namespace Game.WindwardPlayer
{
    public enum WindwardCarrierKind { Mantis, Cloud }

    /// <summary>产品平移载具候选：原风驱/云寿命与点头；承载、碰撞、弹射由正式模板契约执行。往返动画/复活业务另接。</summary>
    [DefaultExecutionOrder(-1000)]
    [RequireComponent(typeof(EntityTranslationSupport2D),typeof(TranslationSupportLaunchTarget2D))]
    public sealed class WindwardCarrierMotion : MonoBehaviour,IWindwardCarrierWindPolicy
    {
        [SerializeField] private WindwardCarrierKind _kind;
        [SerializeField] private float _normalAccX=2,_normalAccY=2,_normalSpeedY=-4,_windSpeedY=-1.5f,_weakSpeed=4,_strongSpeed=8;
        [SerializeField] private float _cloudSpeed=4,_cloudAcc=1,_bobSpeed=10;
        [SerializeField] private int _cloudFrames=240;
        private EntityTranslationSupport2D _support;
        private TranslationSupportLaunchTarget2D _launch;
        private PlayerController _rider;
        private bool _cloudStarted,_cloudExpired,_bobInitialized,_wasRiding;
        private int _cloudDirection=1;
        private float _cloudAge;
        private bool _returning;
        public bool Returning=>_returning;
        public bool CloudStarted=>_cloudStarted;
        public void BeginPresentationReturn()
        {
            _returning=true;_launch.CancelLaunch();_support.SetVelocity(Vector2.zero);
            foreach(var c in GetComponents<Collider2D>())c.enabled=false;
            _rider=null;
        }
        public void ReturnToOrigin(Vector2 origin){_support.Teleport(origin);_support.SetVelocity(Vector2.zero);}
        public void CompletePresentationReturn()
        {
            _cloudStarted=_cloudExpired=false;_cloudAge=0;_bobInitialized=false;_wasRiding=false;_returning=false;_fields.Clear();_rider=null;
            foreach(var c in GetComponents<Collider2D>())c.enabled=true;
        }
        private readonly HashSet<WindwardWindField> _fields=new();
        public WindwardCarrierKind Kind=>_kind;
        public EntityTranslationSupport2D Support=>_support;
        public TranslationSupportLaunchTarget2D Launch=>_launch;
        public bool CancelsPlayerWind=>isActiveAndEnabled;
        public Vector2 ProductTarget {get;private set;}
        public float WindTarget {get;private set;}
        public int StrongBits {get;private set;}
        public int WeakBits {get;private set;}
        public int LaunchCount {get;private set;}
        public LaunchRequest2D LastLaunch {get;private set;}
        public bool HasRider=>_rider!=null&&_rider.Context?.Support.Source==_support;
        public bool CloudExpired=>_cloudExpired;
        public int Direction=>_cloudDirection;
        public void Configure(WindwardCarrierKind kind,LayerMask obstacles,float accX=2,float accY=2,float normalY=-4,float windY=-1.5f,float weak=4,float strong=8,float cloudSpeed=4,float cloudAcc=1,float bobSpeed=10,int cloudFrames=240)
        {
            if(accX<=0||accY<=0||cloudSpeed<=0||cloudAcc<=0||cloudFrames<=0)throw new ArgumentException("Invalid source carrier parameters");
            _kind=kind;_normalAccX=accX;_normalAccY=accY;_normalSpeedY=normalY;_windSpeedY=windY;_weakSpeed=weak;_strongSpeed=strong;
            _cloudSpeed=cloudSpeed;_cloudAcc=cloudAcc;_bobSpeed=bobSpeed;_cloudFrames=cloudFrames;
            Bind();_support.ConfigureMotion(true,obstacles,.025f);
        }
        private void Awake()=>Bind();
        private void Bind(){_support=GetComponent<EntityTranslationSupport2D>();_launch=GetComponent<TranslationSupportLaunchTarget2D>();}
        public LaunchResult2D TryLaunch(MonoBehaviour owner,LaunchRequest2D request)
        {
            if(_kind!=WindwardCarrierKind.Mantis||!isActiveAndEnabled)return LaunchResult2D.Inactive;
            var result=_launch.TryLaunch(owner,request);if(result==LaunchResult2D.Accepted){LaunchCount++;LastLaunch=request;}return result;
        }
        private void OnCollisionEnter2D(Collision2D c)=>ObserveRider(c);
        private void OnCollisionStay2D(Collision2D c)=>ObserveRider(c);
        private void ObserveRider(Collision2D c){var p=c.collider.GetComponentInParent<PlayerController>();if(p!=null&&p.Context?.Support.Source==_support)_rider=p;}
        private void OnTriggerStay2D(Collider2D other)
        {
            if(_kind!=WindwardCarrierKind.Cloud||_cloudExpired||_returning)return;
            var f=other.GetComponentInParent<WindwardWindField>();if(f==null||!f.IsAlive)return;
            // Preserve the original last-callback direction, without inventing wind priority.
            _cloudDirection=f.Direction;_cloudStarted=true;
        }
        private void ReadWind()
        {
            _fields.Clear();StrongBits=WeakBits=0;
            foreach(var shape in GetComponents<BoxCollider2D>())
            {
                if(!shape.enabled||shape.isTrigger)continue;
                // 挥旗风场从脚底起算；支撑皮肤及平台微沉会让下沿高于踏面。
                // 仅扩展顶部感知至既有 .025m 接触间隙，不扩大实体碰撞或风场。
                const float windContactSkin = .025f;
                var sensingBounds = shape.bounds;
                sensingBounds.center += Vector3.up * (windContactSkin * .5f);
                sensingBounds.size += Vector3.up * windContactSkin;
                foreach(var c in Physics2D.OverlapBoxAll(sensingBounds.center,sensingBounds.size,0))
                {var f=c.GetComponentInParent<WindwardWindField>();if(f!=null&&f.IsAlive&&f.isActiveAndEnabled)_fields.Add(f);}
            }
            foreach(var f in _fields){int bit=f.Direction<0?1:2;if(f.Strong)StrongBits|=bit;else WeakBits|=bit;}
            WindTarget=StrongBits==1?-_strongSpeed+(WeakBits==2?_weakSpeed:0):StrongBits==2?_strongSpeed-(WeakBits==1?_weakSpeed:0):WeakBits==1?-_weakSpeed:WeakBits==2?_weakSpeed:0;
        }
        private void FixedUpdate()
        {
            if(!_support.IsAvailable)return;
            if(_returning){_support.SetVelocity(Vector2.zero);return;}
            float dt=Time.fixedDeltaTime;ReadWind();var v=_support.Velocity;
            if(_kind==WindwardCarrierKind.Mantis)
            {
                v.x=Mathf.MoveTowards(v.x,WindTarget,_normalAccX*(WindTarget==0?.125f:1)*60*dt);
                float limit=_fields.Count>0?_windSpeedY:_normalSpeedY;
                v.y=v.y<=limit?limit:v.y-_normalAccY*60*dt;
            }
            else
            {
                if(_cloudExpired){_support.SetVelocity(Vector2.zero);return;}
                if(_cloudStarted)
                {
                    // The original equality case keeps velocity even if direction changes.
                    if(Mathf.Abs(v.x)<_cloudSpeed)v.x+=_cloudDirection*_cloudAcc*60*dt;
                    else if(Mathf.Abs(v.x)>_cloudSpeed)v.x=_cloudDirection*_cloudSpeed;
                    _cloudAge+=dt;
                }
                else v.x=0;
                bool riding=HasRider;bool canDown=riding&&_rider.GetComponent<WindwardFlagActor>()?.Session?.InAction==true;
                v.y=0;
                if(!canDown&&(!_bobInitialized||riding!=_wasRiding)){v.y=(riding?-1:1)*_bobSpeed/(60*dt);_wasRiding=riding;_bobInitialized=true;}
                if(_cloudAge+1e-6f>=_cloudFrames/60f){_cloudExpired=true;v=Vector2.zero;foreach(var c in GetComponents<Collider2D>())c.enabled=false;}
            }
            ProductTarget=v;
            if(_launch.IsLaunching){if(_launch.AllowsHorizontalControl)_launch.TrySetHorizontalVelocity(v.x);}
            else _support.SetVelocity(v);
        }
        private void OnDisable(){_launch?.CancelLaunch();if(_support!=null&&_support.IsAvailable)_support.SetVelocity(Vector2.zero);_rider=null;}
    }
}
