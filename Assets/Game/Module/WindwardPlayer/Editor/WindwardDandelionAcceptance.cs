using System;
using System.IO;
using Cysharp.Threading.Tasks;
using Game.Entity;
using Game.Player;
using Game.WindwardWind;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        private static WindwardDandelion Dandelion(PlayerController p, Vector2 at)
        {
            var go = new GameObject("DandelionIndependentProbe");
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go, p.gameObject.scene);
            go.transform.position = at;
            var box = go.AddComponent<BoxCollider2D>(); box.isTrigger = true;
            box.size = new Vector2(2, .5f);
            var child = new GameObject("IndependentWindProbe"); child.transform.SetParent(go.transform, false);
            var sensor = child.AddComponent<BoxCollider2D>(); sensor.isTrigger = true; sensor.size = new Vector2(2, 2);
            var d = go.AddComponent<WindwardDandelion>();
            d.Configure("dandelion-player-probe", box, sensor, MushroomLegacyTail);
            return d;
        }

        private static async UniTask DandelionMotion(int side)
        {
            var p = await Enter(S3_PROBE_SCENE, S3_PROBE_CONFIG);
            var d = Dandelion(p, new Vector2(1000, 1000));
            int accepted = 0; d.Launched += _ => accepted++;
            double rt = Time.realtimeSinceStartupAsDouble; int frames = Time.frameCount;
            try
            {
                foreach (float dx in new[] { -.6001f, -.6f, -.5999f, 0, .5999f, .6f, .6001f })
                {
                    // Origin zero removes large-world subtraction rounding from exact boundary audit.
                    d.transform.position = Vector3.zero;
                    var r = d.RequestAt(dx);
                    bool up = dx >= -.6f && dx < .6f;
                    Check(r.Velocity == (up ? new Vector2(0,15) : new Vector2(dx < 0 ? -15 : 15,10)) &&
                        Mathf.Abs(r.Duration - (up ? 11f/60 : 6f/60)) < .00001f &&
                        r.Horizontal == (up ? LaunchHorizontal2D.PreserveControl : LaunchHorizontal2D.HoldRequestVelocity) &&
                        r.WallQualification == LaunchWallQualification2D.RefreshFirstVertical,
                        "dandelion exact partition " + dx);
                }
                d.transform.position = new Vector3(1000, 1000);
                Keys(Key.D, Key.Space);
                await Wait(() => !p.Context.JumpWindow.HasGroundSupport && p.Context.ExternalMotion.SelfVelocity.x >= 9,
                    "dandelion running airborne entry");
                Keys();
                // Boundary probe uses public project entry; original dimensions/route remain separate.
                d.transform.position = p.transform.position - new Vector3(side * .8f, 20);
                Check(d.TryEnter(p.Context.Sensors.Shape) && accepted == 1, "dandelion public launch accepted");
                Check(!d.TryEnter(p.Context.Sensors.Shape) && accepted == 1, "dandelion duplicate contact rejected");
                var target = p.GetComponent<PlayerLaunchTarget2D>();
                await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                Check(target.IsLaunching && Mathf.Abs(p.Context.ExternalMotion.SelfVelocity.y - (side == 0 ? 15 : 10)) < .04f,
                    "dandelion real fixed-step Y");
                if (side != 0) Check(Mathf.Abs(p.Context.ExternalMotion.SelfVelocity.x-side*15) < .04f, "dandelion real fixed-step side X");
                else { Keys(Key.A); await UniTask.Delay(80); Check(p.Context.ExternalMotion.SelfVelocity.x < 8, "central horizontal reversal remains open"); }
                Keys();
                await Wait(() => p.Context.VerticalMotion.LaunchTail?.IsActive == true, "dandelion enters P06 tail");
                d.gameObject.SetActive(false);
                await Wait(() => !p.Context.VerticalMotion.HasFlightPolicy, "dandelion owner disable clears tail");
                Evidence.Add(FormattableString.Invariant($"OBS dandelion side={side} targetFPS={Application.targetFrameRate} actualFPS={(Time.frameCount-frames)/(Time.realtimeSinceStartupAsDouble-rt):F3} fixedDt={Time.fixedDeltaTime:F7}"));
            }
            finally { Keys(); d.gameObject.SetActive(false); SaveShortTrace(p,"dandelion-"+side); await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField); }
        }

        private static UniTask DandelionGate() => DandelionGateSized(false);
        private static async UniTask DandelionGateSized(bool sourceSize, bool originalVisual = false)
        {
            var p = await Enter(S3_PROBE_SCENE, S3_PROBE_CONFIG);
            var d = originalVisual ? PresentedDandelion(p) : Dandelion(p, p.transform.position);
            d.transform.position=p.transform.position;
            if (sourceSize)
                foreach (var box in d.GetComponentsInChildren<BoxCollider2D>())
                    box.size = Vector2.one * 1.5f;
            WindwardWindField a = null, b = null;
            try
            {
                // Synchronous geometry probe before simulation: player occupies disabled launch box.
                var session = p.GetComponent<WindwardFlagActor>().Session;
                a = Field(session,p,1,true); b = Field(session,p,-1,false);
                a.transform.position = d.transform.position; b.transform.position = d.transform.position;
                a.GetComponent<BoxCollider2D>().size = b.GetComponent<BoxCollider2D>().size = Vector2.one * 4;
                Physics2D.SyncTransforms(); d.RefreshGate();
                Check(d.InWind && !d.LaunchEnabled && !d.TryEnter(p.Context.Sensors.Shape), "wind suppresses dandelion");
                if(originalVisual)
                    await Wait(()=>d.GetComponentInChildren<Animator>().GetBool("isDis"),"original visual observes live wind before expiry");
                a.Expire(); Physics2D.SyncTransforms(); d.RefreshGate();
                Check(d.InWind && !d.LaunchEnabled, "other wind remains after first expiry");
                b.Expire(); Physics2D.SyncTransforms(); d.RefreshGate();
                Check(!d.InWind && d.Occupied && !d.LaunchEnabled, "last wind gone but occupied delays restore");
                if(originalVisual)
                {
                    await UniTask.NextFrame(PlayerLoopTiming.LastPostLateUpdate);
                    Check(d.GetComponentInChildren<Animator>().GetBool("isDis"),"occupied original visual stays hidden after wind expiry");
                }
                Keys(Key.D);
                await Wait(() => !d.Occupied && d.LaunchEnabled, "actual player departure restores launch shape");
                Keys();
                int accepted = 0; d.Launched += _ => accepted++;
                Keys(Key.A);
                await Wait(() => accepted == 1, "real trigger reentry after gate restoration");
                Keys();
                Check(accepted == 1, "single reentry launch");
                if(originalVisual)
                {
                    var view=d.GetComponentInChildren<WindwardDandelionPresentation>();
                    Check(view.AcceptedCount==1 && view.ImpulseCount==1,"real collider reentry presents exactly once");
                }
                Evidence.Add("OBS dandelion gate sourceSize=" + sourceSize + "; original launch/probe 1.5x1.5 offsets0; wind probe query-only trigger, not source collision layer reproduction");
            }
            finally { Keys(); if(a != null) a.Expire(); if(b != null) b.Expire(); d.gameObject.SetActive(false); SaveShortTrace(p,"dandelion-gate-"+sourceSize); await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField); }
        }
    }
}
