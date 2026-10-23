#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Game.Entity;
using Game.Player;
using UnityEngine;
namespace Game.WindwardPlayer.Editor
{
 // Read-only observation before the next host velocity write, including multiple fixed steps per rendered frame.
 [DefaultExecutionOrder(-2000)]
 public sealed class WindwardCarrierPostPhysicsProbe:MonoBehaviour
 {
  public PlayerController Player;public EntityTranslationSupport2D Support;
  public readonly List<string> Rows=new(){"step\tallowedY\tcommandY\tpostPlayerYVelocity\tpostSupportYVelocity\tplayerDeltaY\tsupportDeltaY\tfeetGap\tsameSupport"};
  public int Samples;public bool Mismatch;private bool _pending;private int _step;private float _allowed,_command,_playerY,_supportY;
  private float _beforePlayerY,_beforeSupportY;
  private void FixedUpdate()
  {
   if(Player==null||Support==null)return;
   if(_pending)
   {
    var body=Player.GetComponent<Rigidbody2D>();float dy=body.position.y-_playerY,sy=Support.Body.position.y-_supportY;
    bool same=Player.Context.Support.Source==Support;float gap=Player.Context.Sensors.Shape.bounds.min.y-Support.GetComponent<BoxCollider2D>().bounds.max.y;
    Rows.Add(FormattableString.Invariant($"{_step}\t{_allowed:F6}\t{_command:F6}\t{body.linearVelocity.y:F6}\t{Support.Body.linearVelocity.y:F6}\t{dy:F6}\t{sy:F6}\t{gap:F6}\t{same}"));
    Mismatch|=!same||Mathf.Abs(dy-sy)>.03f||Mathf.Abs(body.linearVelocity.y-Support.Body.linearVelocity.y)>.04f;Samples++;_pending=false;
   }
   _beforePlayerY=Player.GetComponent<Rigidbody2D>().position.y;_beforeSupportY=Support.Body.position.y;
  }
  public void ObserveSubmission(int step)
  {
   _step=step;_allowed=Support.Velocity.y;_command=Player.Context.Motor.CommandVelocity.y;
   _playerY=_beforePlayerY;_supportY=_beforeSupportY;_pending=true;
  }
 }
}
#endif
