using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Ember.Core.Fsm;
using Game.Player;
using Game.Player.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        public const string FLIGHT_RESTORE_SCHEME = "Assets/GameResource/Resources/Config/WindwardPlayer/WindwardFlightRestoreCandidate.asset";

        public static string PrepareFlightRestoreCandidate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Candidate preparation requires edit mode.");
            if (File.Exists(FLIGHT_RESTORE_SCHEME)) throw new InvalidOperationException("Preserve existing candidate; do not overwrite.");
            var source = AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WALL_RESTORE_SCHEME));
            var candidate = PlayerSchemeWorkflow.Copy(source, FLIGHT_RESTORE_SCHEME);
            PlayerSchemeOwnership.RequireWritable(candidate.Feel.Jump);
            Undo.RecordObject(candidate.Feel.Jump, "Windward W01 independent wall policy");
            // Legacy counters 0..1 and 0..12 include the first physics tick.
            candidate.Feel.Jump.ConfigureWallJump(new PlayerWallJumpSpec(
                new PlayerOrdinaryJumpSpec(14, 2f/60, 13f/60, 120, 120, 20,
                    apexEnabled:true, apexRequiresHeld:true, apexSpeed:5, apexMultiplier:.5f),
                15, 10, 30, true, 3f/60, true));
            EditorUtility.SetDirty(candidate.Feel.Jump);

            // Project-specific settings belong to the project session Definition. Isolate only
            // that configuration; preserve every node ID, binding and other Definition.
            string stem = FLIGHT_RESTORE_SCHEME.Replace(".asset", "");
            var graph = UnityEngine.Object.Instantiate(source.Graph); graph.name = "WindwardFlightRestoreGraph";
            var sourceRoot = source.Graph.Nodes.Select(n=>n.Definition).OfType<WindwardSessionDefinition>().Single();
            var root = UnityEngine.Object.Instantiate(sourceRoot); root.name = "WindwardFlightRestoreSession";
            var settings = UnityEngine.Object.Instantiate(sourceRoot.Settings); settings.name = "WindwardFlightRestoreSettings";
            settings.ConfigureReboundFlight(new PlayerFlightSpec(120, 20, true, 5, 60));
            root.ConfigureSettings(settings);
            graph.Configure(source.Graph.EntryId, source.Graph.Nodes.Select(n => new EmberFsmNode(
                n.Id,n.DisplayName,n.Definition == sourceRoot ? root : n.Definition,n.ParentId,n.DefaultChildId,
                n.Bindings.Select(b=>new EmberFsmTargetBinding(b.Slot,b.TargetId)).ToArray())).ToArray());
            AssetDatabase.CreateAsset(settings, stem + "Settings.asset");
            AssetDatabase.CreateAsset(root, stem + "Session.asset");
            AssetDatabase.CreateAsset(graph, stem + "Graph.asset");
            PlayerSchemeOwnership.RequireWritable(candidate);
            var serialized = new SerializedObject(candidate);
            serialized.FindProperty("_graph").objectReferenceValue = graph;
            serialized.ApplyModifiedProperties();
            PlayerSchemeWorkflow.Validate(candidate);
            PlayerSchemeWorkflow.Save(candidate);
            AssetDatabase.SaveAssetIfDirty(settings); AssetDatabase.SaveAssetIfDirty(root); AssetDatabase.SaveAssetIfDirty(graph);
            string evidence = "docs/implementation/evidence/s2-flight-candidate-configuration.txt";
            File.WriteAllLines(evidence, new[] { "Ember 0.20.3 / platformer-2d 0.8.0; source -> candidate", 
                "Graph isolation is for project session settings; node topology unchanged. Default and next whitebox selection unchanged.",
                "Wall=" + JsonUtility.ToJson(candidate.Feel.Jump.WallJump), "Rebound=" + JsonUtility.ToJson(settings.Capture().ReboundFlight) }
                .Concat(PlayerSchemeWorkflow.Compare(source,candidate)));
            return evidence;
        }

        public static void LaunchFlightRestore(string only = "")
        {
            PlayerSchemeWorkflow.Validate(AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(FLIGHT_RESTORE_SCHEME)));
            LaunchOrdinaryRegression("flight-restore:" + only);
            SessionState.SetString("Windward.S2.OrdinaryRun", SessionState.GetString("Windward.S2.OrdinaryRegressionRun", "flight"));
        }

        [MenuItem("Windward/Acceptance/S2 Flight Restore Keyboard Manual")]
        public static void LaunchFlightRestoreKeyboard()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Finish current trial first.");
            PlayerSchemeWorkflow.Validate(AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(FLIGHT_RESTORE_SCHEME)));
            SessionState.SetBool("Windward.S2.ManualFlightRestore", true);
            LaunchKeyboard();
        }

        private static async UniTask VerifyFlightRestoreCandidate(string selection)
        {
            string filter = selection.Substring(selection.IndexOf(':')+1);
            Application.targetFrameRate = 120; QualitySettings.vSyncCount = 0;
            int passed = 0, failed = 0;
            var curves = new Dictionary<string,Vector4>();
            async UniTask Case(string name, string scheme, Func<UniTask> run)
            {
                if (filter.Length > 0 && !filter.Split(',').Any(name.StartsWith)) return;
                _feelComparisonScheme = AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(scheme));
                Evidence.Add("CASE BEGIN " + name + " scheme=" + scheme);
                try { await run(); passed++; Evidence.Add("CASE PASS " + name); }
                catch (Exception e) { failed++; Evidence.Add("CASE FAIL " + name + "\n" + e); }
                finally
                {
                    Keys();
                    if (GameLauncher.IsValid && !GameLauncher.Instance.Fsm.Is<MainState>())
                        await GameLauncher.Instance.Fsm.RequestTransitionTo<MainState>().Completion;
                    File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("progress")+".txt",Evidence);
                }
            }
            foreach (var setup in new[] { ("baseline", WALL_RESTORE_SCHEME), ("candidate", FLIGHT_RESTORE_SCHEME) })
            {
                string label = setup.Item1, path = setup.Item2;
                await Case(label+"-move",path,async()=> { curves[label+"-move"] = await OrdinaryMovement(label); });
                foreach (int hold in new[] {40,600})
                    await Case(label+"-ordinary-"+hold,path,async()=> { await OrdinaryFlight(label+"-ordinary-"+hold,hold,true); });
                foreach (bool flag in new[] {false,true})
                {
                    string key = label+(flag ? "-flag" : "-wave");
                    await Case(key,path,async()=> { curves[key] = await WallRestoreWave(key,flag); });
                }
            }
            foreach (int hold in new[] {40,600})
                await Case("wall-"+hold,FLIGHT_RESTORE_SCHEME,async()=> { curves["wall-"+hold] = await FlightWall(hold,false); });
            await Case("wall-convert",FLIGHT_RESTORE_SCHEME,async()=> { await FlightWall(600,true); });
            await Case("conversion-right",FLIGHT_RESTORE_SCHEME,async()=> { await FlightWall(600,true,1); });
            await Case("route",FLIGHT_RESTORE_SCHEME,()=>VerifyRestoreRoute("candidate",RegressionTraceName("flight-route")));
            foreach(int facing in new[]{-1,1})
                await Case("corner-"+facing,FLIGHT_RESTORE_SCHEME,()=>CandidateCorner("flight-"+facing,facing,0));
            await Case("edge",FLIGHT_RESTORE_SCHEME,()=>EdgeFlagCase(120,2));
            foreach (int side in new[] {-1,1})
            {
                foreach (int direction in new[] {-1,0,1})
                    await Case("matrix-"+side+"-"+direction,FLIGHT_RESTORE_SCHEME,()=>FlightWallMatrix(side,direction,"branch"));
                foreach (string mode in new[] {"repeat","ceiling","lost"})
                    await Case("matrix-"+side+"-"+mode,FLIGHT_RESTORE_SCHEME,()=>FlightWallMatrix(side,side,mode));
            }
            foreach (string mode in new[] {"ground","held","pause","replace","owner","death","exit","launch"})
                await Case("lifecycle-"+mode,FLIGHT_RESTORE_SCHEME,()=>FlightLifecycle(mode));
            foreach (int rate in new[] {30,240})
            {
                foreach(int side in new[] {-1,1})
                    await Case("rates-"+rate+"-wall-"+side,FLIGHT_RESTORE_SCHEME,async()=>
                    { Application.targetFrameRate=rate; await FlightWallMatrix(side,side,"branch"); });
                await Case("rates-"+rate+"-wave",FLIGHT_RESTORE_SCHEME,async()=>
                { Application.targetFrameRate=rate; await FlightLifecycle("ground"); });
                await Case("long-rate-"+rate,FLIGHT_RESTORE_SCHEME,async()=>
                {
                    Application.targetFrameRate=rate;
                    var result=await FlightWall(600,false);
                    Check(Mathf.Abs(result.x-3.776f)<.1f && Mathf.Abs(result.y-.36f)<.04f,"held wall trajectory stable at target "+rate);
                });
            }
            Application.targetFrameRate=120;
            await Case("new-presentation",FLIGHT_RESTORE_SCHEME,VerifyPresentation);
            await Case("new-observer",FLIGHT_RESTORE_SCHEME,VerifyManualObserverAudit);
            if(curves.ContainsKey("baseline-move") && curves.ContainsKey("candidate-move"))
                Check((curves["baseline-move"]-curves["candidate-move"]).magnitude < .25f,"W01/V01 preserves movement");
            if(curves.ContainsKey("baseline-flag") && curves.ContainsKey("candidate-flag"))
                Check((curves["baseline-flag"]-curves["candidate-flag"]).magnitude < .08f,"V01 preserves complete flag-jump trajectory");
            if(curves.ContainsKey("baseline-wave") && curves.ContainsKey("candidate-wave"))
            {
                var a=curves["baseline-wave"]; var b=curves["candidate-wave"];
                Check(Mathf.Abs(a.x-b.x)<.08f && Mathf.Abs(a.y-b.y)<.04f,"V01 preserves automatic rebound ascent");
                Check(a.z-b.z>.12f,"V01 speeds only automatic rebound descent");
            }
            if(curves.ContainsKey("wall-40") && curves.ContainsKey("wall-600"))
                Check(curves["wall-600"].x > curves["wall-40"].x+1,"W01 short/long wall jump separation");
            Evidence.Add("OBS flight restore cases passed="+passed+" failed="+failed+"; synthetic InputAction input, not manual acceptance");
            Check(passed>0 && failed==0,"selected flight restore cases complete");
        }

        private static async UniTask<Vector4> FlightWall(int hold, bool convert, int side=-1)
        {
            var p=await Enter();
            var wall=Obstacle(p,"FlightRestoreWall",new Vector2(p.transform.position.x+side*3,10),new Vector2(1,20));
            Physics2D.SyncTransforms();
            try
            {
                Keys(SideKey(side),Key.Space); await Wait(()=>p.CurrentStateId=="wall-slide","W01 contact");
                Keys(SideKey(side)); await UniTask.Delay(60);
                Check(Mathf.Abs(p.Context.Motor.Velocity.y+5)<.01f,"W01 slide speed5");
                double start=p.Context.MotionTrace.Time;
                double rt=Time.realtimeSinceStartupAsDouble; int renderedFrames=Time.frameCount;
                Keys(SideKey(side),Key.Space);
                await Wait(()=>p.Context.VerticalMotion.WallActive,"W01 wall launch");
                Check(p.Context.Wall.VerticalBranch && !p.Context.Wall.VerticalAvailable,"W01 first toward jump consumes vertical qualification");
                if(convert)
                {
                    Keys(SideKey(-side),Key.Space);
                    await Wait(()=>!p.Context.Wall.VerticalBranch,"W01 early outward conversion");
                    Check(p.Context.Wall.VerticalAvailable,"W01 conversion restores old qualification");
                }
                await UniTask.Delay(hold); Keys(); await UniTask.Delay(650);
                var t=p.Context.MotionTrace;
                var samples=Enumerable.Range(0,t.Count).Select(i=>t[i]).Where(s=>s.Time>=start).SkipWhile(s=>s.State!="wall-jump").ToArray();
                var first=samples.First(); var peak=samples.OrderByDescending(s=>s.Position.y).First();
                Check(Mathf.Abs(first.Velocity.x)<.01f,"W01 initial branch is vertical");
                if(convert) Check(samples.Any(s=>s.Velocity.x*(-side)>=14.9f),"W01 outward launch15 recorded");
                File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("wall-"+side+"-"+hold+"-"+convert+"-"+Application.targetFrameRate)+".tsv",
                    new[]{"time\tx\ty\tvx\tvy\tgravity\tstate"}.Concat(samples.Select(s=>FormattableString.Invariant($"{s.Time:F5}\t{s.Position.x:F5}\t{s.Position.y:F5}\t{s.Velocity.x:F5}\t{s.Velocity.y:F5}\t{s.Gravity:F5}\t{s.State}"))));
                var value=new Vector4(peak.Position.y-first.Position.y,(float)(peak.Time-first.Time),first.Velocity.x,first.Velocity.y);
                Evidence.Add("CURVE W01 hold="+hold+" convert="+convert+" rise/time/vx/vy="+value.ToString("F5"));
                Evidence.Add(FormattableString.Invariant($"OBS wall side={side} targetFPS={Application.targetFrameRate} actualFPS={(Time.frameCount-renderedFrames)/(Time.realtimeSinceStartupAsDouble-rt):F2} fixedDt={Time.fixedDeltaTime:F5}"));
                return value;
            }
            finally { wall.gameObject.SetActive(false); await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField); }
        }
    }
}
