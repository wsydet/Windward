using System;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        private static readonly string[] OtherDandelionRooms={"1658144489","608916339","1399359012","1490415776","1547666139"};
        private static string FlowerScene(string id)=>"Assets/Game/Development/Windward/WindwardDandelionRoom"+id+".unity";
        private static string FlowerConfig(string id)=>"Assets/Game/Development/Windward/WindwardDandelionRoom"+id+"Config.asset";
        private static string FlowerData(string id)=>"Migration/Mountain/s3-dandelion-room-"+id+".json";
        public static string PrepareOtherDandelionRooms()
        {
            return string.Join("\n",OtherDandelionRooms.Select(id=>PrepareDandelionRoom(FlowerData(id),FlowerScene(id),FlowerConfig(id))));
        }
        private static readonly string[] DandelionSideCases={"1399359012/283921825/-1","1399359012/516585867/-1","1399359012/2032080436/-1","1490415776/1286459600/-1","1547666139/313498079/1","1547666139/584422933/-1","1547666139/1070059494/-1","1547666139/1332977773/1","608916339/645529785/-1"};
        private static async UniTask DandelionSideEntry(string spec)
        {
            var parts=spec.Split('/'); string room=parts[0], identity=parts[1]; int side=int.Parse(parts[2]);
            var input=JsonUtility.FromJson<DandelionRoomData>(File.ReadAllText(FlowerData(room)));
            var source=input.flowers.Single(f=>f.id.Split('/')[1]==identity);
            var spawn=(Vector2)source.position+new Vector2(side*1.8f,identity=="1070059494"?-.11f:.5f);
            var p=await Enter(FlowerScene(room),FlowerConfig(room),false,spawn);
            var flowers=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardDandelion>()).Where(d=>d!=null).ToArray();
            int count=0; string accepted="";
            foreach(var d in flowers) d.Launched+=_=>{count++;accepted=d.name;};
            double start=Time.realtimeSinceStartupAsDouble; int frame=Time.frameCount;
            try
            {
                Evidence.Add("OBS side entry-ready target="+identity+" position="+p.transform.position+" spawn="+spawn);
                // Diagnostic setup only: formal level transition can advance an airborne actor.
                // Use public frozen motor progress API, then observe only real physics callbacks.
                var motor=p.GetComponent<Game.Entity.EntityMotor2D>();
                motor.Freeze();
                try { motor.Apply(spawn,Vector2.zero,p.Context.Feel.GravityScale); }
                finally { motor.Resume(); }
                Physics2D.SyncTransforms();
                Keys(side<0?Key.D:Key.A);
                await Wait(()=>count>0,"side approach real collision",4); Keys();
                Evidence.Add("OBS side target="+source.id+" accepted="+accepted+" spawn="+spawn+" contact="+p.transform.position);
                Check(accepted==source.id,"specific original side-entry source "+identity);
                await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                Check(p.Context.ExternalMotion.SelfVelocity.y>5,"side entry has real upward velocity");
                var flower=flowers.Single(d=>d.name==source.id);
                var view=flower.GetComponentInChildren<WindwardDandelionPresentation>();
                Evidence.Add("OBS source counts total="+count+" targetAccepted="+view.AcceptedCount+" targetImpulse="+view.ImpulseCount);
                Check(view.AcceptedCount==1 && view.ImpulseCount==1,"one target source launch and presentation");
                Check(flower.transform.position==source.position,"source geometry unchanged");
                Evidence.Add(FormattableString.Invariant($"OBS side-entry targetFPS={Application.targetFrameRate} actualFPS={(Time.frameCount-frame)/(Time.realtimeSinceStartupAsDouble-start):F3} fixedDt={Time.fixedDeltaTime:F7}; diagnostic public Motor.Apply placement after transition; no direct TryEnter; source geometry unchanged"));
            }
            finally {Keys(); await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
        }
        private static async UniTask DandelionOtherRoomEntry(string id, bool crossroadChain=false, string selectedFlower=null)
        {
            var input=JsonUtility.FromJson<DandelionRoomData>(File.ReadAllText(FlowerData(id)));
            Vector2? spawn=null;
            if(selectedFlower!=null)
            {
                var selected=input.flowers.Single(f=>f.id.Split('/')[1]==selectedFlower);
                spawn=(Vector2)selected.position+Vector2.up*2.5f;
            }
            var p=await Enter(FlowerScene(id),FlowerConfig(id),false,spawn);
            var flowers=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardDandelion>()).Where(d=>d!=null).ToArray();
            int count=0; string acceptedId="";
            foreach(var d in flowers) d.Launched+=_=>{count++;acceptedId=d.name;};
            double rt=Time.realtimeSinceStartupAsDouble; int frames=Time.frameCount;
            try
            {
                Check(flowers.Length==input.flowers.Length,"all original room flowers present "+id);
                foreach(var f in input.flowers)
                {
                    var d=flowers.Single(v=>v.name==f.id);
                    Check(d.transform.position==f.position && d.GetComponentInChildren<WindwardDandelionPresentation>()!=null,"source position and original presentation "+f.id);
                }
                Keys();
                await Wait(()=>count>0,"gravity entry into original room flower",5);
                if(selectedFlower!=null) Check(acceptedId.Split('/')[1]==selectedFlower,"selected original flower actually accepted "+selectedFlower);
                await Wait(()=>p.Context.ExternalMotion.SelfVelocity.y>10,"original room upward bounce",2);
                Check(count==1,"single real callback on initial descent");
                float x=p.transform.position.x;
                Keys(Key.D); await UniTask.Delay(80); Keys();
                Check(p.transform.position.x>x,"keyboard horizontal control after original central bounce");
                if(crossroadChain)
                {
                    Keys(Key.D);
                    await Wait(()=>p.Context.JumpWindow.HasGroundSupport,"crossroad original intermediate static ledge",4);
                    Evidence.Add("OBS crossroad intermediate support="+p.transform.position);
                    Keys(Key.D,Key.Space);
                    await Wait(()=>!p.Context.JumpWindow.HasGroundSupport,"crossroad jump off original intermediate ledge",2);
                    Keys(Key.D);
                    await Wait(()=>p.transform.position.x>=223f,"crossroad approach second original flower",5);
                    double until=Time.realtimeSinceStartupAsDouble+5;
                    while(acceptedId!="forest/1861572191/dandelion-5119023265160500952" && Time.realtimeSinceStartupAsDouble<until)
                    {
                        float predicted=p.transform.position.x+p.Context.ExternalMotion.SelfVelocity.x*.15f;
                        if(predicted<224.85f) Keys(Key.D); else if(predicted>225.15f) Keys(Key.A); else Keys();
                        await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                    }
                    Keys();
                    Evidence.Add("OBS crossroad end="+p.transform.position+" accepted="+acceptedId+" count="+count);
                    Check(acceptedId=="forest/1861572191/dandelion-5119023265160500952","crossroad second original flower accepted");
                    Check(count==2,"crossroad exactly two source flower entries");
                    Evidence.Add("PASS original crossroad first-to-second keyboard segment; no substitute collapse support");
                }
                Evidence.Add(FormattableString.Invariant($"OBS room={id} accepted={acceptedId} diagnosticSpawn={spawn ?? input.spawn} targetFPS={Application.targetFrameRate} actualFPS={(Time.frameCount-frames)/(Time.realtimeSinceStartupAsDouble-rt):F3} fixedDt={Time.fixedDeltaTime:F7}; local descent/bounce only, excluded mechanisms and full route pending"));
            }
            finally { Keys(); SaveShortTrace(p,"dandelion-room-"+id); await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField); }
        }
    }
}
