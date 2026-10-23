using UnityEngine;
namespace Game.WindwardPlayer
{
 // Original controllers drive original sprite/visibility curves and event timing.
 [RequireComponent(typeof(WindwardCarrierMotion),typeof(Animator),typeof(SpriteRenderer))]
 public sealed class WindwardCarrierPresentation:MonoBehaviour
 {
  private WindwardCarrierMotion _motion;private Animator _anim;private SpriteRenderer _view;
  private Vector2 _origin;private bool _riding,_started;private float _away;
  private bool _deathObserved;
  private float _deathReturnDelay=-1;
  public bool DeathReturnPending=>_deathReturnDelay>=0;
  public int DeathReturnRequests{get;private set;}
  // A death notification is distinct from an explicit reset. Idle clouds retain their state.
  public void ObservePlayerDeath(bool beforePlacement)
  {
   if(!beforePlacement){_deathObserved=false;return;}
   if(_deathObserved||!isActiveAndEnabled||_motion.Returning||!_motion.Support.IsAvailable)return;
   if(_motion.Kind==WindwardCarrierKind.Cloud)
   {
    if(!_motion.CloudStarted)return;
    _deathReturnDelay=.5f;
   }
   else RequestReturn();
   _deathObserved=true;DeathReturnRequests++;
  }
  private void OnDisable(){_deathReturnDelay=-1;_deathObserved=false;}
  public int SitCount{get;private set;}
  public int ReturnCount{get;private set;}
  public int OriginEventCount{get;private set;}
  public Vector2 Origin=>_origin;
  public bool RequestReturn()
  {
   if(!isActiveAndEnabled||_motion.Returning)return false;
   _started=true;_motion.BeginPresentationReturn();
   // The source graph only enters disappearance from Cloud-move. An explicit owned
   // reset must also complete while idle, retaining the original clip and its events.
   if(_motion.Kind==WindwardCarrierKind.Cloud)_anim.Play("Cloud-disapear",0,0);
   return true;
  }
  private void Awake(){_motion=GetComponent<WindwardCarrierMotion>();_anim=GetComponent<Animator>();_anim.keepAnimatorStateOnDisable=true;_view=GetComponent<SpriteRenderer>();_origin=transform.position;_away=0;}
  private void Update()
  {
   if(_deathReturnDelay>=0)
   {
    _deathReturnDelay-=Time.deltaTime;
    if(_deathReturnDelay<=0){_deathReturnDelay=-1;if(!_motion.Returning)RequestReturn();}
   }
   if(_motion.Kind==WindwardCarrierKind.Cloud)
   {
    if(_motion.CloudExpired&&!_motion.Returning)_motion.BeginPresentationReturn();
    _anim.SetBool("isStart",_motion.CloudStarted&&!_motion.Returning);
    _anim.SetBool("isCanMove",!_motion.Returning);_anim.SetBool("isMove",!_motion.Returning&&Mathf.Abs(_motion.Support.Velocity.x)>.001f);
    _view.flipX=_motion.Direction<0;
   }
   else
   {
    bool riding=_motion.HasRider;
    if(riding&&!_riding){if(_away>11f/60f)SitCount++;_away=0;}
    if(!riding){_away+=Time.deltaTime;if(_riding)_started=true;}
    if(!riding&&SitCount>=2&&!_motion.Returning)_motion.BeginPresentationReturn();
    _riding=riding;_anim.SetInteger("Times",SitCount);_anim.SetBool("isBack",_motion.Returning);_anim.SetBool("isStart",_started);
   }
  }
  // Exact names required by source AnimationEvents; idempotent against looping clips.
  private void Back(){if(!_motion.Returning)return;_motion.ReturnToOrigin(_origin);OriginEventCount++;_started=false;}
  private void ReBirth(){Finish();}
  private void RebirthPosChange(){if(!_motion.Returning)return;_motion.ReturnToOrigin(_origin);OriginEventCount++;}
  private void EndRebirth(){Finish();}
  private void Finish(){if(!_motion.Returning)return;_motion.CompletePresentationReturn();SitCount=0;_away=0;_riding=false;_started=false;ReturnCount++;}
 }
}
