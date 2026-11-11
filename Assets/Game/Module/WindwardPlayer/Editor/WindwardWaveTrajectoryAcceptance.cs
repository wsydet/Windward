using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Ember.Core.Fsm;
using Game.Player;
using Game.Player.Editor;
using Game.WindwardWind;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        public const string WAVE_TRAJECTORY_SCHEME = "Assets/GameResource/Resources/Config/WindwardPlayer/WindwardWaveTrajectoryCandidate.asset";

        public static string PrepareWaveTrajectoryCandidate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Edit mode required");
            string reason = Ember.Core.Editor.EmberProjectSetup.GetTemplateSkillExecutionBlockReason("ember-platformer-tune-feel");
            if (reason != null) throw new InvalidOperationException(reason);
            if (File.Exists(WAVE_TRAJECTORY_SCHEME)) throw new InvalidOperationException("Preserve existing candidate");
            var source = AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(FLIGHT_RESTORE_SCHEME));
            var candidate = PlayerSchemeWorkflow.Copy(source, WAVE_TRAJECTORY_SCHEME);
            string stem = WAVE_TRAJECTORY_SCHEME.Replace(".asset", "");
            var graph = UnityEngine.Object.Instantiate(source.Graph); graph.name = "WindwardWaveTrajectoryGraph";
            var oldRoot = source.Graph.Nodes.Select(n=>n.Definition).OfType<WindwardSessionDefinition>().Single();
            var root = UnityEngine.Object.Instantiate(oldRoot); root.name = "WindwardWaveTrajectorySession";
            var settings = UnityEngine.Object.Instantiate(oldRoot.Settings); settings.name = "WindwardWaveTrajectorySettings";
            settings.ConfigureTrajectory(new WindwardWaveTrajectory(90,120,120,5,60));
            root.ConfigureSettings(settings);
            graph.Configure(source.Graph.EntryId, source.Graph.Nodes.Select(n=>new EmberFsmNode(n.Id,n.DisplayName,
                n.Definition == oldRoot ? root : n.Definition,n.ParentId,n.DefaultChildId,
                n.Bindings.Select(b=>new EmberFsmTargetBinding(b.Slot,b.TargetId)).ToArray())).ToArray());
            AssetDatabase.CreateAsset(settings,stem+"Settings.asset");
            AssetDatabase.CreateAsset(root,stem+"Session.asset");
            AssetDatabase.CreateAsset(graph,stem+"Graph.asset");
            PlayerSchemeOwnership.RequireWritable(candidate);
            Undo.RecordObject(candidate,"Windward independent full wave trajectory");
            var so = new SerializedObject(candidate); so.FindProperty("_graph").objectReferenceValue=graph; so.ApplyModifiedProperties();
            PlayerSchemeWorkflow.Validate(candidate); PlayerSchemeWorkflow.Save(candidate);
            AssetDatabase.SaveAssetIfDirty(settings); AssetDatabase.SaveAssetIfDirty(root); AssetDatabase.SaveAssetIfDirty(graph);
            string path="docs/implementation/evidence/s2-wave-trajectory-configuration.txt";
            File.WriteAllLines(path,new[]{"Ember 0.20.3 / platformer-2d 0.8.0; independent wave settings, default unchanged",
                "Trajectory="+JsonUtility.ToJson(settings.Capture().Trajectory),"Flight="+JsonUtility.ToJson(settings.Capture().ReboundFlight)}
                .Concat(PlayerSchemeWorkflow.Compare(source,candidate)));
            return path;
        }

        public static void LaunchWaveTrajectory(string filter="")
        {
            LaunchOrdinaryRegression("wave-trajectory:"+filter);
            SessionState.SetString("Windward.S2.OrdinaryRun",SessionState.GetString("Windward.S2.OrdinaryRegressionRun","wave"));
        }

        [MenuItem("Windward/Acceptance/S2 Wave Trajectory Keyboard Manual")]
        public static void LaunchWaveTrajectoryKeyboard()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Finish current trial first");
            PlayerSchemeWorkflow.Validate(AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WAVE_TRAJECTORY_SCHEME)));
            SessionState.SetBool("Windward.S2.ManualWaveTrajectory",true); LaunchKeyboard();
        }

        private static async UniTask VerifyWaveTrajectory(string selection)
        {
            string filter=selection.Substring(selection.IndexOf(':')+1);
            int passed=0,failed=0;
            var curves=new Dictionary<string,Vector4>();
            QualitySettings.vSyncCount=0; Application.targetFrameRate=120;
            async UniTask Case(string name,string scheme,Func<UniTask> run)
            {
                if(filter.Length>0 && !filter.Split(',').Any(name.StartsWith)) return;
                _feelComparisonScheme=AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(scheme));
                Evidence.Add("CASE BEGIN "+name+" scheme="+scheme);
                try { await run(); passed++; Evidence.Add("CASE PASS "+name); }
                catch(Exception e) { failed++; Evidence.Add("CASE FAIL "+name+"\n"+e); }
                finally
                {
                    Keys();
                    if(GameLauncher.IsValid && !GameLauncher.Instance.Fsm.Is<MainState>())
                        await GameLauncher.Instance.Fsm.RequestTransitionTo<MainState>().Completion;
                    File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("progress")+".txt",Evidence);
                }
            }
            foreach(var setup in new[]{("baseline",FLIGHT_RESTORE_SCHEME),("candidate",WAVE_TRAJECTORY_SCHEME)})
            {
                string label=setup.Item1,path=setup.Item2;
                await Case(label+"-move",path,async()=>curves[label+"-move"]=await OrdinaryMovement(label));
                foreach(int hold in new[]{40,600})
                    await Case(label+"-ordinary-"+hold,path,async()=>await OrdinaryFlight(label+"-ordinary-"+hold,hold,true));
                await Case(label+"-flag",path,async()=>curves[label+"-flag"]=await WallRestoreWave(label,true));
            }
            foreach(int rate in new[]{30,120})
            foreach(int direction in new[]{-1,1})
            foreach(bool support in new[]{false,true})
            {
                string name="wind-"+rate+"-"+direction+"-"+support;
                await Case(name,WAVE_TRAJECTORY_SCHEME,async()=>
                { Application.targetFrameRate=rate; await ObserveWaveReentry(name,direction,support); });
            }
            Application.targetFrameRate=120;
            foreach(int side in new[]{-1,1})
                await Case("fixed60-"+side,WAVE_TRAJECTORY_SCHEME,async()=>
                {
                    float originalStep=Time.fixedDeltaTime;
                    try { Time.fixedDeltaTime=1f/60; await ObserveWaveReentry("fixed60-"+side,side,false); }
                    finally { Time.fixedDeltaTime=originalStep; }
                });
            await Case("route",WAVE_TRAJECTORY_SCHEME,()=>VerifyRestoreRoute("candidate",RegressionTraceName("wave-route")));
            await Case("large-course",WAVE_TRAJECTORY_SCHEME,()=>VerifyManualCourse());
            await Case("presentation",WAVE_TRAJECTORY_SCHEME,()=>VerifyPresentation());
            foreach (int rate in new[] { 120, 240 })
                foreach (int mode in new[] { 0, 1, 2 })
                    await Case("remaining-edge-"+rate+"-"+mode,WAVE_TRAJECTORY_SCHEME,async()=>
                    { Application.targetFrameRate=rate; await EdgeFlagCase(rate,mode); });
            Application.targetFrameRate=120;
            foreach (int side in new[] { -1, 1 })
            {
                foreach (int action in new[] { 1, 2 })
                    await Case("remaining-corner-"+side+"-"+action,WAVE_TRAJECTORY_SCHEME,
                        ()=>CandidateCorner("wave-final-"+side+"-"+action,side,action));
                await Case("remaining-handoff-"+side,WAVE_TRAJECTORY_SCHEME,()=>WaveWindHandoff(side));
                await Case("remaining-owner-impulse-"+side,WAVE_TRAJECTORY_SCHEME,()=>WaveOwnerImpulse(side));
            }
            await Case("remaining-input",WAVE_TRAJECTORY_SCHEME,()=>VerifyGateDelta(true));
            foreach(int side in new[]{-1,1})
                await Case("ceiling-"+side,WAVE_TRAJECTORY_SCHEME,()=>CandidateCorner("wave-"+side,side,0));
            foreach(string mode in new[]{"ground","held","replace","owner","death","exit","launch"})
                await Case("tail-"+mode,WAVE_TRAJECTORY_SCHEME,()=>FlightLifecycle(mode));
            foreach(bool death in new[]{false,true})
                await Case("interrupt-"+death,WAVE_TRAJECTORY_SCHEME,()=>WavePreparationInterrupt(death));
            if(curves.ContainsKey("baseline-move") && curves.ContainsKey("candidate-move"))
                Check((curves["baseline-move"]-curves["candidate-move"]).magnitude<.25f,"wave restores no movement regression");
            if(curves.ContainsKey("baseline-flag") && curves.ContainsKey("candidate-flag"))
                Check((curves["baseline-flag"]-curves["candidate-flag"]).magnitude<.08f,"wave preserves complete ground flag jump");
            Evidence.Add("OBS wave cases passed="+passed+" failed="+failed+"; source-based restoration and synthetic keyboard; not old Unity runtime or manual signoff");
            Check(passed>0 && failed==0,"selected wave trajectory cases complete");
        }

        private static async UniTask ObserveWaveReentry(string name,int direction,bool support)
        {
            var p=await Enter(); var session=p.GetComponent<WindwardFlagActor>().Session;
            var receiver=p.GetComponent<WindwardWindReceiver>();
            var lines=new List<string>{"time\tx\ty\tselfX\tselfY\tvx\tvy\tgravity\taction\tstate\tcontacts\twind\tstrong\tminX\tmaxX\tminY\tmaxY\tground"};
            var surfaces=p.gameObject.scene.GetRootGameObjects().Where(o=>o.name.StartsWith("WhiteboxSurface")).ToArray();
            BoxCollider2D platform=null;
            try
            {
                // First build real movement and jump velocity; never teleport or enter a state directly.
                Keys(SideKey(direction),Key.Space);
                await Wait(()=>p.Context.Motor.Velocity.x*direction>=9.9f && !p.Context.JumpWindow.HasGroundSupport,"wave running jump");
                foreach(var surface in surfaces) surface.SetActive(false);
                Keys(SideKey(direction),Key.J);
                await Wait(()=>session.InAction,"wave action"); Keys(SideKey(direction));
                double start=p.Context.MotionTrace.Time-.02;
                double realtime=Time.realtimeSinceStartupAsDouble; int frames=Time.frameCount;
                float entrySpeed=Mathf.Abs(p.Context.Motor.Velocity.x);
                Check(entrySpeed>0 && entrySpeed<10,"preparation brakes inherited horizontal velocity without instant zero");
                bool contacted=false; float contactSpeed=0;
                double end=Time.timeAsDouble+1.8,last=-1;
                while(Time.timeAsDouble<end)
                {
                    if(p.Context.MotionTrace.Time!=last)
                    {
                        last=p.Context.MotionTrace.Time;
                        var field=session.SelfField;
                        var bounds=field==null ? new Bounds() : field.GetComponent<BoxCollider2D>().bounds;
                        if(field!=null && support && platform==null)
                            platform=Obstacle(p,"WaveReturnSupport",new Vector2(p.transform.position.x,bounds.min.y-.35f),new Vector2(24,.5f));
                        if(receiver.ContactCount>0) { contacted=true; contactSpeed=receiver.Velocity; }
                        var v=p.Context.ExternalMotion.SelfVelocity;
                        lines.Add(FormattableString.Invariant($"{last:F5}\t{p.transform.position.x:F5}\t{p.transform.position.y:F5}\t{v.x:F5}\t{v.y:F5}\t{p.Context.Motor.Velocity.x:F5}\t{p.Context.Motor.Velocity.y:F5}\t{p.Context.Motor.Body.gravityScale:F5}\t{session.ActionElapsed:F5}\t{p.CurrentStateId}\t{receiver.ContactCount}\t{receiver.Velocity:F3}\t{field?.Strong}\t{bounds.min.x:F5}\t{bounds.max.x:F5}\t{bounds.min.y:F5}\t{bounds.max.y:F5}\t{p.Context.JumpWindow.HasGroundSupport}"));
                    }
                    await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
                }
                Keys();
                Check(session.GeneratedCount==1 && session.SoundCount==1 && session.FlagJumpCount==0,"single automatic wave and sound");
                var trace=p.Context.MotionTrace;
                var samples=Enumerable.Range(0,trace.Count).Select(i=>trace[i]).Where(s=>s.Time>=start).ToArray();
                var launch=samples.First(s=>s.Velocity.y>13.9f && s.State.StartsWith("windward-flag"));
                var peak=samples.Where(s=>s.Time>=launch.Time).OrderByDescending(s=>s.Position.y).First();
                Check(samples.Any(s=>s.Time>launch.Time && s.Time<launch.Time+.07 && s.Gravity==0 && s.Velocity.y>13.9f),"automatic rebound holds before TempFree");
                Check(samples.Any(s=>s.Gravity>12 && s.Velocity.y>5),"automatic rebound restored ascent acceleration120");
                Check(samples.Any(s=>s.Gravity>6 && s.Gravity<6.2 && s.State.StartsWith("windward-flag")),"wave low-speed acceleration60 without jump held");
                float height=peak.Position.y-launch.Position.y, rise=(float)(peak.Time-launch.Time);
                Check(height>1.4f && height<2.1f && rise>.18f && rise<.32f,"whole automatic rebound old-source rise envelope");
                if(support) Check(contacted && Mathf.Abs(contactSpeed-direction*5)<.01f,"support landing then enters own weak wind");
                else Check(!contacted,"unassisted return misses own field consistently with old-source estimate");
                Evidence.Add(FormattableString.Invariant($"CURVE {name} rise={height:F5} time={rise:F5} contact={contacted} wind={contactSpeed:F3} fixedDt={Time.fixedDeltaTime:F5} actualFPS={(Time.frameCount-frames)/(Time.realtimeSinceStartupAsDouble-realtime):F2}"));
            }
            finally
            {
                File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName(name)+".tsv",lines);
                FeelTrace(p,RegressionTraceName(name+"-motion"));
                if(platform!=null) platform.gameObject.SetActive(false);
                await Leave(p,session.SelfField);
            }
        }

        private static async UniTask WavePreparationInterrupt(bool death)
        {
            var p=await Enter(); var actor=p.GetComponent<WindwardFlagActor>(); var session=actor.Session;
            try
            {
                Keys(Key.J); await Wait(()=>session.InAction,"wave interruption entry"); Keys();
                RejectCapture(p,"项目动作","grounded preparation snapshot rejected");
                await Wait(()=>session.ActionElapsed>=.24f,"wave interruption during held rebound");
                RejectCapture(p,"飞行","airborne wave snapshot rejected by wall qualification first");
                if(death) p.Context.Health.Restore(0); else actor.enabled=false;
                await Wait(()=>!p.Context.Actions.IsActive,"wave interruption returns motion ownership");
                await UniTask.Delay(350);
                Check(p.Context.VerticalMotion.Flight==null,"interrupted wave does not create late descent flight");
                Check(session.SelfField==null || !session.SelfField.IsAlive,"interrupted wave removes field");
            }
            finally { await Leave(p,session.SelfField); }
        }

        private static async UniTask WaveWindHandoff(int direction)
        {
            var p=await Enter(); var session=p.GetComponent<WindwardFlagActor>().Session;
            var receiver=p.GetComponent<WindwardWindReceiver>();
            var field=Field(session,p,direction,true);
            try
            {
                await Wait(()=>receiver.ContactCount==1,"ambient field physically contacts player");
                Keys(Key.J); await Wait(()=>session.InAction,"ambient wave entered"); Keys();
                double started=p.Context.MotionTrace.Time;
                await Wait(()=>!session.InAction && p.Context.VerticalMotion.Flight!=null,"wave tail under ambient wind");
                await UniTask.Delay(80);
                var trace=p.Context.MotionTrace;
                var samples=Enumerable.Range(0,trace.Count).Select(i=>trace[i]).Where(s=>s.Time>=started).ToArray();
                int firstAction=Array.FindIndex(samples,s=>s.State.StartsWith("windward-flag"));
                Check(firstAction>=0,"trace contains active wave before handoff");
                int tail=Array.FindIndex(samples,firstAction+1,s=>!s.State.StartsWith("windward-flag"));
                Check(tail>0,"trace contains adjacent action and tail steps");
                float delta=Mathf.Abs(samples[tail].Velocity.x-samples[tail-1].Velocity.x);
                Evidence.Add(FormattableString.Invariant($"OBS handoff direction={direction} before={samples[tail-1].Velocity.x:F5} after={samples[tail].Velocity.x:F5} delta={delta:F5} environment={p.Context.ExternalMotion.EnvironmentVelocity.x:F5} self={p.Context.ExternalMotion.SelfVelocity.x:F5}"));
                Check(Mathf.Abs(receiver.Velocity-direction*8)<.001f,"strong environmental wind remains one composed source");
                Check(delta<=1.25f,"action to tail does not fold eight-unit wind into self velocity");
                Check(Mathf.Abs(p.Context.ExternalMotion.ComposedVelocity.x-
                    p.Context.ExternalMotion.SelfVelocity.x-direction*8)<.02f,"tail composes wind exactly once");
                field.Expire();
                await UniTask.Delay(100);
                Check(receiver.ContactCount==0 && Mathf.Abs(p.Context.ExternalMotion.EnvironmentVelocity.x)<.001f,
                    "ambient removal leaves no tail wind contribution");
                Check(Mathf.Abs(p.Context.ExternalMotion.SelfVelocity.x)<4,"ambient removal does not become retained self impulse");
            }
            finally
            {
                field.Expire(); SaveShortTrace(p,"wave-final-handoff-"+direction);
                await Leave(p,session.SelfField);
            }
        }

        private static async UniTask WaveOwnerImpulse(int direction)
        {
            var p=await Enter(); var session=p.GetComponent<WindwardFlagActor>().Session;
            try
            {
                await Press(SideKey(direction)); await UniTask.Delay(120);
                Keys(Key.J); await Wait(()=>session.InAction,"wave owner first action"); Keys();
                var old=session.CurrentAction;
                await Wait(()=>session.ImpulseCount==1,"current trajectory impulse");
                Check(session.LastImpulseVelocity==new Vector3(direction*.5f,0,0),"current trajectory impulse follows facing "+direction);
                var camera=p.gameObject.scene.GetRootGameObjects().SelectMany(g=>
                    g.GetComponentsInChildren<Unity.Cinemachine.CinemachineCamera>(true)).Single();
                await Wait(()=>Mathf.Abs(camera.State.PositionCorrection.x)>.00001f,"current trajectory camera consumes impulse");
                Evidence.Add("OBS wave impulse facing="+direction+" request="+session.LastImpulseVelocity+" correction="+camera.State.PositionCorrection);
                await Wait(()=>!session.InAction,"first action completed");
                RejectCapture(p,"飞行","current tail rejects instantaneous capture");
                await Wait(()=>p.Context.JumpWindow.HasGroundSupport,"first wave landed");
                await UniTask.Delay(100);
                Check(p.Capture(p.gameObject.scene.name).Life.Health>0,"stable landing restores snapshot capture");
                Keys(Key.J); await Wait(()=>session.InAction,"next wave accepted after landing"); Keys();
                var current=session.CurrentAction;
                old.Dispose();
                Check(!old.SetHorizontal(100) && !old.Release(PlayerActionChannels.All) && current.IsActive,
                    "old action lease cannot affect new current trajectory action");
                await Wait(()=>session.GeneratedCount==2,"replacement field generated");
                Evidence.Add("OBS replacement generated elapsed="+session.ActionElapsed+" soundTime="+session.Tuning.SoundTime);
                await Wait(()=>session.ActionElapsed>=session.Tuning.SoundTime && session.SoundCount==2,"replacement sound reaches its own event time");
                Check(session.SoundCount==2,"new wave has one additional sound");
            }
            finally { await Leave(p,session.SelfField); }
        }
    }
}
