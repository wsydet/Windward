using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using Game.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        private static async UniTask DandelionNaturalRoomWind()
        {
            var p = await Enter(DANDELION_ROOM, DANDELION_CONFIG);
            var session = p.GetComponent<WindwardFlagActor>().Session;
            var flowers = p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardDandelion>())
                .Where(d=>d!=null).OrderBy(d=>d.transform.position.x).ToArray();
            int accepted=0; foreach(var d in flowers) d.Launched+=_=>accepted++;
            var animators=flowers.Select(d=>d.GetComponentInChildren<Animator>()).ToArray();
            var roots=flowers.Select(d=>d.transform.position).ToArray();
            Check(animators.All(a=>a!=null),"original room inherits original visual controller");
            double rt=Time.realtimeSinceStartupAsDouble; int frames=Time.frameCount;
            try
            {
                Keys(Key.D);
                await Wait(()=>p.transform.position.x>=251.7f && !p.Context.JumpWindow.HasGroundSupport,
                    "walk off original ledge without jumping");
                Keys();
                await Wait(()=>p.Context.Sensors.Shape.bounds.min.y<153.4f,"descend below flower top before wave");
                Keys(Key.J);
                await Wait(()=>session.InAction,"natural room air wave starts"); Keys();
                await Wait(()=>session.GeneratedCount==1 && session.SelfField!=null,"natural original-size field generated");
                var field=session.SelfField;
                var shape=field.GetComponent<BoxCollider2D>();
                Evidence.Add("OBS natural field position="+field.transform.position+" size="+shape.size+
                    "; no reposition/resize/public Field factory");
                Check(shape.size==new Vector2(14,6),"natural field keeps approved 14x6 size");
                await Wait(()=>flowers.All(d=>d.InWind && !d.LaunchEnabled),"natural field disables both original flowers");
                await Wait(()=>animators.All(a=>a.GetCurrentAnimatorStateInfo(0).IsName("pugy-disappear")),"both original disappear clips start");
                await Wait(()=>animators.All(a=>a.GetCurrentAnimatorStateInfo(0).IsName("pugy-disIdle")),"both original hidden idle clips start");
                Check(flowers.Select((d,i)=>d.transform.position==roots[i]).All(v=>v),"wind animation leaves original trigger positions unchanged");
                await Wait(()=>!session.InAction,"natural wave completes");
                Check(field.IsAlive && field.Strong && session.SoundCount==1 && accepted==0,
                    "natural strong field, one wave sound, no mushroom launch");
                Keys(Key.Space);
                await Wait(()=>!field.Strong,"real jump request weakens own wind"); Keys();
                float remaining=field.Remaining;
                await UniTask.Delay(180);
                Check(field.Remaining<remaining && flowers.All(d=>!d.LaunchEnabled),
                    "weak lifetime advances while original flowers stay disabled");
                await Wait(()=>field==null || !field.IsAlive,"natural weak wind expiry",5);
                await Wait(()=>flowers.All(d=>!d.InWind && !d.Occupied && d.LaunchEnabled),"both original flowers recover after natural expiry");
                await Wait(()=>animators.All(a=>a.GetCurrentAnimatorStateInfo(0).IsName("pugy-appear")),"both original appear clips start");
                await Wait(()=>animators.All(a=>a.GetCurrentAnimatorStateInfo(0).IsName("pugy-idle")),"both original idle clips restored");
                Check(flowers.Select((d,i)=>d.transform.position==roots[i]).All(v=>v),"full visual cycle preserves original trigger roots");
                Check(session.GeneratedCount==1 && accepted==0,"no extra generation or launch during gate cycle");
                Evidence.Add(FormattableString.Invariant($"OBS natural room wave targetFPS={Application.targetFrameRate} actualFPS={(Time.frameCount-frames)/(Time.realtimeSinceStartupAsDouble-rt):F3} fixedDt={Time.fixedDeltaTime:F7}"));
            }
            finally { Keys(); SaveShortTrace(p,"dandelion-natural-room-wind"); await Leave(p,session.SelfField); }
        }

        private static async UniTask DandelionRefreshOwnWind()
        {
            var p=await Enter(S3_PROBE_SCENE,S3_PROBE_CONFIG);
            var session=p.GetComponent<WindwardFlagActor>().Session;
            var flower=Dandelion(p,new Vector2(1000,1000));
            var target=p.GetComponent<PlayerLaunchTarget2D>();
            int accepted=0; flower.Launched+=_=>accepted++;
            try
            {
                Keys(Key.Space); await UniTask.Delay(120);
                Keys(Key.J); await Wait(()=>session.InAction,"refresh air wave starts"); Keys();
                await Wait(()=>!session.InAction && session.SelfField!=null,"refresh wave completes");
                var field=session.SelfField;
                Check(field.Strong,"refresh starts with actual strong own wind");
                // Keep diagnostic source outside wind: a wind-disabled flower must not launch.
                target.enabled=false;
                Check(!flower.TryEnter(p.Context.Sensors.Shape) && field.Strong && accepted==0,
                    "rejected dandelion leaves own wind unchanged");
                target.enabled=true; flower.Exit(p.Context.Sensors.Shape);
                Check(flower.TryEnter(p.Context.Sensors.Shape),"dandelion public entry accepted outside wind probe");
                Check(session.SelfField==field && field.IsAlive && !field.Strong && accepted==1,
                    "successful dandelion weakens same own field");
                await UniTask.Delay(40); float before=field.Remaining;
                flower.Exit(p.Context.Sensors.Shape);
                Check(flower.TryEnter(p.Context.Sensors.Shape),"second diagnostic dandelion entry accepted");
                Check(field.Remaining<=before && session.GeneratedCount==1,"weak lifetime never restarted by second launch");
                await Wait(()=>!target.IsLaunching && session.CanWave,"dandelion releases hold and restores waving");
                Keys(Key.J); await Wait(()=>session.InAction,"new wave after dandelion"); Keys();
                await Wait(()=>session.GeneratedCount==2 && !session.InAction,"replacement wave completes");
                Check((field==null || !field.IsAlive) && session.SelfField!=field && accepted==2,
                    "new natural wave replaces old field once");
            }
            finally { Keys(); target.enabled=true; flower.gameObject.SetActive(false);
                SaveShortTrace(p,"dandelion-refresh-own-wind"); await Leave(p,session.SelfField); }
        }
    }
}
