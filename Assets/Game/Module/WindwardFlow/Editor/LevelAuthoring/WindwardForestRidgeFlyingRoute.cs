using System;
using System.IO;
using System.Linq;
using Game.Player;
using Game.WindwardPlayer;
using Newtonsoft.Json.Linq;
using UnityEngine;
using InputKey=UnityEngine.InputSystem.Key;

namespace Game.WindwardFlow.Editor
{
    public static partial class WindwardForestRidgeAcceptance
    {
        private static JArray _flyingSteps;
        private static int _flyingStep;
        private static double _flyingAt;
        private static float? _windOriginX;
        private static string FlyingPlanPath(string name)=>name=="Carrier-F"?"Tools/Stage2-ForestRidgeCarrierPlanR10.json":"Tools/Stage2-ForestRidgeFlyingPlan.json";
        private static void ResetFlyingRecipe(){_flyingSteps=null;_flyingStep=-1;_flyingAt=0;_windOriginX=null;}
        private static void ObserveCarrierWind(WindwardCarrierMotion carrier)
        {
            if(carrier==null)return;
            if(carrier.StrongBits!=0||carrier.WeakBits!=0){if(!_windOriginX.HasValue)_windOriginX=carrier.transform.position.x;
                if(Mathf.Abs(carrier.transform.position.x-_windOriginX.Value)>.25f)_carrierDriven=true;}
        }
        private static (bool finished,InputKey[] keys) FlyingRecipe(string name,double now,Vector2 p,bool ground,WindwardFlowModule flow,WindwardLife life,PlayerController player,WindwardCarrierMotion carrier)
        {
            // This is a navigation reference, not inherited acceptance: all assertions
            // and original contacts are observed again in the independent content.
            double game=Time.timeAsDouble;
            if(_flyingSteps==null){_flyingSteps=(JArray)JObject.Parse(File.ReadAllText(FlyingPlanPath(name)))["steps"];_flyingStep=0;_flyingAt=game;Phase("f-recipe-"+_flyingStep,now);}
            if(name=="Carrier-F"&&_rode&&_carrierDriven){Finish(name,!life.IsDying&&life.CompletedRecoveries==0,null);return(true,Keys());}
            if(_flyingStep>=_flyingSteps.Count){Finish(name,ground&&life.Recovery.Checkpoint?.CheckpointId==Checkpoints[3]&&_rode&&_carrierDriven,null);return(true,Keys());}
            var step=_flyingSteps[_flyingStep];double age=game-_flyingAt;float duration=(float)step["seconds"];
            var keys=((JArray)step["keys"]).Select(k=>(InputKey)Enum.Parse(typeof(InputKey),(string)k)).ToList();
            if(step["holdJump"]!=null&&!keys.Contains(InputKey.Space))keys.Add(InputKey.Space);
            if(step["targetX"]!=null||step["cloud"]!=null)
            {
                float target=step["cloud"]!=null?carrier.transform.position.x:(float)step["targetX"];
                float vx=step["cloud"]!=null&&player.Context.Support.Source==carrier.Support?player.Context.ExternalMotion.SelfVelocity.x:player.Context.Motor.Velocity.x;
                float error=step["cloud"]!=null?target-p.x-vx*.15f:target-p.x-vx*Mathf.Abs(vx)/120;
                keys.Clear();if(error>.08f)keys.Add(InputKey.D);else if(error<-.08f)keys.Add(InputKey.A);if(step["holdJump"]!=null)keys.Add(InputKey.Space);
            }
            if(step["wallJumpD"]!=null)
            {
                // Fresh buffered presses reach the wall before the floor hazard;
                // waiting for a rendered contact sample can be one physics step late.
                keys.Clear();keys.Add(InputKey.D);if(age%.12<.07)keys.Add(InputKey.Space);
            }
            bool end=age>=duration;
            // A fresh jump must reach the narrow existing ground-wave window.
            // Observe the action timeline instead of assuming a rendered frame rate.
            bool waveToJump=((JArray)step["keys"]).Any(k=>(string)k=="J")&&!((JArray)step["keys"]).Any(k=>(string)k=="Space")&&step["require"]==null;
            if(waveToJump)
            {
                var flag=player.GetComponent<WindwardFlagActor>().Session;
                end=flag.InAction&&flag.ActionElapsed>=flag.Tuning.GenerateTime-.02f;
                if(age>1&&!end)throw new TimeoutException("Ground-wave input was not accepted at Flying step "+_flyingStep);
            }
            if(step["x"]!=null&&p.x>=(float)step["x"])end=true;
            if(step["maxY"]!=null&&p.y<=(float)step["maxY"])end=true;
            if(step["minX"]!=null&&p.x<=(float)step["minX"])end=true;
            // The new auxiliary plan must reach its spatial target. A deadline is
            // a failure, never permission to execute later input in the wrong place.
            if(name=="Carrier-F"&&step["require"]==null&&(step["x"]!=null||step["maxY"]!=null||step["minX"]!=null))
            {
                bool arrived=step["x"]!=null?p.x>=(float)step["x"]-.025f:
                    step["maxY"]!=null?p.y<=(float)step["maxY"]:p.x<=(float)step["minX"]+.025f;
                if(age>=duration&&!arrived)throw new TimeoutException("Carrier spatial target not reached at step "+_flyingStep);
                end=arrived;
            }
            if(step["require"]!=null)
            {
                string requirement=(string)step["require"];
                if(requirement=="lowerGapDrop"&&p.y<82.2f)throw new InvalidOperationException("Missed the early turn into the original lower gap");
                bool satisfied=requirement switch{
                    "lowerGapDrop"=>p.x<139.5f&&p.y<=(float)step["maxY"],
                    "carrierBelow"=>carrier!=null&&carrier.transform.position.y<=(float)step["maxY"],
                    "carrierRight"=>carrier!=null&&player.Context.Support.Source==carrier.Support&&carrier.LaunchCount>0&&
                        (carrier.LastLaunch.SourceId??"").Contains("279250985")&&carrier.transform.position.x>=(float)step["minX"],
                    "rightCheckpoint"=>ground&&p.x>162&&life.Recovery.Checkpoint?.CheckpointId==Checkpoints[3],
                    _=>throw new InvalidOperationException("Unknown route requirement: "+requirement)};
                if(age>=duration&&!satisfied)throw new TimeoutException("Flying step "+_flyingStep+" / "+requirement);
                end=satisfied;
            }
            if(end){_flyingStep++;_flyingAt=game;Phase("f-recipe-"+_flyingStep,now);
                if(_flyingStep<_flyingSteps.Count)return(false,((JArray)_flyingSteps[_flyingStep]["keys"]).Select(k=>(InputKey)Enum.Parse(typeof(InputKey),(string)k)).ToArray());}
            return(false,keys.ToArray());
        }
    }
}
