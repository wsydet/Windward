#if UNITY_EDITOR
using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using Game.Entity;
using Game.Player;
using UnityEngine;

namespace Game.WindwardFlow
{
    public sealed partial class WindwardS4AcceptanceRunner
    {
        private async UniTask SafePlatforms()
        {
            string[] names={"Prologue","Summit","Rest","Crossroad"};
            string[] ids={"prologue-safe-entry","summit-safe-entry","forest-safe-rest","forest-safe-crossroad"};
            float[] tops={-7.25f,-6.25f,95.75f,119.75f};
            var flow=WindwardFlowModule.Instance;
            int first=UnityEditor.SessionState.GetBool("WindwardS4.SafeOnlyCrossroad",false)?3:0;
            for(int i=first;i<names.Length;i++)
            {
                string folder=i<2?"SafePlatforms":"OriginalCheckpoints";
                var level=UnityEditor.AssetDatabase.LoadAssetAtPath<WindwardLevel>("Assets/Game/Development/Windward/S4/"+folder+"/"+names[i]+"Level.asset");
                Check(i==first?await flow.StartNewAsync(level):await flow.EnterAsync(level),names[i]+" safe probe formal session entry");
                var player=PlayerModule.Instance.Controller; var tracker=player.GetComponent<PlayerRegionTracker2D>();
                var safe=player.gameObject.scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<EntityRegion2D>()).Single(r=>r.RegionId==ids[i]);
                var bounds=safe.GetComponent<BoxCollider2D>().bounds;
                if(i>=2) Place(player,Find<WindwardCheckpoint>(player.gameObject.scene).RecoveryPosition);
                await Wait(()=>player.Context.JumpWindow.HasGroundSupport && tracker.Current==safe,names[i]+" landing in approved safe rectangle");
                var body=player.Context.Motor.Body;
                var physical=body.GetComponentsInChildren<Collider2D>().Where(c=>c.enabled&&!c.isTrigger&&c.attachedRigidbody==body).ToArray();
                // A support sample can precede the first physics step after placement. Require actual settled geometry.
                await Wait(()=>Mathf.Abs(physical.Min(c=>c.bounds.min.y)-tops[i])<.08f && Mathf.Abs(body.linearVelocity.y)<.05f,
                    names[i]+" physically settled source support");
                float feet=physical.Min(c=>c.bounds.min.y);
                Check(Mathf.Abs(feet-tops[i])<.08f,names[i]+" actual player feet on source support: "+feet);
                double seconds=flow.Clock.Seconds; float world=Time.time;
                await UniTask.Delay(TimeSpan.FromSeconds(.25),cancellationToken:this.GetCancellationTokenOnDestroy());
                Check(flow.Clock.Region==WindwardRegionKind.Safe && Math.Abs(flow.Clock.Seconds-seconds)<.02 && Time.time>world+.15f && Time.timeScale==1,
                    names[i]+" safe dwell stops timer while world runs");
                Vector2 landing=body.position;
                // Root-point selection is the public contract; full collider overlap must not extend the safe boundary.
                foreach(float x in new[]{bounds.min.x-.1f,bounds.max.x+.1f})
                {
                    Place(player,new Vector2(x,landing.y)); tracker.Reevaluate();
                    Check(tracker.Current!=safe && flow.Clock.Region==WindwardRegionKind.Challenge,names[i]+" outside root x="+x+" is challenge");
                }
                Place(player,new Vector2(landing.x,bounds.max.y+1f)); tracker.Reevaluate();
                Check(tracker.Current!=safe && flow.Clock.Region==WindwardRegionKind.Challenge,names[i]+" above approved region counts as challenge");
                seconds=flow.Clock.Seconds;
                await UniTask.Delay(TimeSpan.FromSeconds(.12),cancellationToken:this.GetCancellationTokenOnDestroy());
                Check(flow.Clock.Seconds>seconds+.05,names[i]+" airborne challenge time advances");
                await Wait(()=>player.Context.JumpWindow.HasGroundSupport&&tracker.Current==safe,names[i]+" physical fall reenters safe area");
                Check(flow.Clock.Region==WindwardRegionKind.Safe,names[i]+" landing reclassifies safe without world pause");
                Check(await flow.SaveAsync(),names[i]+" approved region checkpoint save");
            }
            Check(await flow.SaveAndReturnAsync(),"safe platform probe saves and releases session");
            Check(_errors.Count==0,"no safe platform runtime errors");
        }
    }
}
#endif
