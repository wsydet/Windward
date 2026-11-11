using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Game.Entity;
using Game.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        public static void LaunchS3CarrierProbes(string filter = "")
        {
            LaunchOrdinaryRegression("s3-carrier:" + filter);
            SessionState.SetString("Windward.S2.OrdinaryRegressionRun",
                "s3-carrier-probe-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        }

        private static async UniTask VerifyS3CarrierProbes(string filter)
        {
            if(filter.StartsWith("product-",StringComparison.Ordinal)){await VerifyProductCarriers(filter);return;}
            if(filter.StartsWith("accept-",StringComparison.Ordinal)){await VerifyCarrierAcceptance(filter);return;}
            _feelComparisonScheme = AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WAVE_TRAJECTORY_SCHEME));
            Application.targetFrameRate = 120; QualitySettings.vSyncCount = 0;
            Evidence.Add("Carrier contract diagnostics; Ember0.20.4/template0.9.0; real Unity Play physics; no production wiring");
            Evidence.Add("S2 listening pending; controller deferred; frozen " + WAVE_TRAJECTORY_SCHEME);
            int passed = 0, failed = 0;
            async UniTask Case(string name, Func<UniTask> run)
            {
                if (filter.Length > 0 && !filter.Split(',').Any(name.StartsWith)) return;
                Evidence.Add("CASE BEGIN " + name);
                try { await run(); passed++; Evidence.Add("CASE PASS " + name); }
                catch (Exception e) { failed++; Evidence.Add("CASE FAIL " + name + "\n" + e); }
                finally
                {
                    Keys();
                    if (!GameLauncher.Instance.Fsm.Is<MainState>())
                        await GameLauncher.Instance.Fsm.RequestTransitionTo<MainState>().Completion;
                    File.WriteAllLines("docs/implementation/evidence/" + RegressionTraceName("progress") + ".txt", Evidence);
                }
            }
            foreach (string mode in new[] { "floor", "side", "roof", "diagonal" })
                foreach (bool sweep in new[] { false, true })
                    await Case($"collision-{mode}-{sweep}", () => ProbeCarrierCollision(mode, sweep));
            foreach (int side in new[] { -1, 1 })
                await Case("launch-" + side, () => ProbeCarrierLaunch(side));
            await Case("support-order", ProbeCarrierOrder);
            foreach (int side in new[] { -1, 1 })
                foreach (bool ceiling in new[] { false, true })
                    await Case($"rider-{side}-{ceiling}", () => ProbeCarrierRiderLaunch(side, ceiling));
            Evidence.Add($"OBS diagnostics passed={passed} failed={failed}; REPRODUCED GAP is not acceptance");
            Check(passed > 0 && failed == 0, "carrier diagnostics ran to completion");
        }

        private static WindwardCarrierProbeDriver ProbeCarrier(PlayerController player, Vector2 position,
            Vector2 size, bool sweep)
        {
            var go = new GameObject("WindwardCarrierContractFixture");
            SceneManager.MoveGameObjectToScene(go, player.gameObject.scene);
            go.layer = player.Context.Sensors.Ground.gameObject.layer;
            go.transform.position = position;
            var body = go.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic; body.gravityScale = 0;
            // Stronger native contact setting cannot substitute for collision response.
            body.useFullKinematicContacts = true;
            go.AddComponent<BoxCollider2D>().size = size;
            var support = go.AddComponent<EntityTranslationSupport2D>();
            using (var so = new SerializedObject(support))
            { so.FindProperty("_departure").enumValueIndex = (int)SupportDepartureVelocity.None; so.ApplyModifiedPropertiesWithoutUndo(); }
            var driver = go.AddComponent<WindwardCarrierProbeDriver>();
            driver.Support = support;
            driver.Launch = go.AddComponent<TranslationSupportLaunchTarget2D>();
            if (sweep) driver.Sweep = go.AddComponent<EntityMotor2D>();
            Physics2D.SyncTransforms();
            return driver;
        }

        private static string CarrierRow(WindwardCarrierProbeDriver d, PlayerController p) =>
            FormattableString.Invariant($"{Time.fixedTime:F5}\t{d.Steps}\t{d.Support.Body.position.x:F5}\t{d.Support.Body.position.y:F5}\t{d.Support.Velocity.x:F5}\t{d.Support.Velocity.y:F5}\t{d.Launch.IsLaunching}\t{d.SubmittedAt:F5}\t{d.Submitted.x:F5}\t{d.Submitted.y:F5}\t{p.Context.Support.Velocity.x:F5}\t{p.Context.Motor.CommandVelocity.x:F5}");
        private const string CARRIER_HEADER = "fixedTime\thostSteps\tx\ty\tvx\tvy\tlaunching\thostTime\thostX\thostY\tplayerSupportX\tplayerCommandX";

        private static async UniTask SampleCarrier(WindwardCarrierProbeDriver d, PlayerController p,
            List<string> rows, float seconds)
        {
            float start = Time.fixedTime;
            double deadline = Time.realtimeSinceStartupAsDouble + 8;
            while (Time.fixedTime - start < seconds)
            {
                if (Time.realtimeSinceStartupAsDouble > deadline) throw new TimeoutException("carrier fixed clock");
                await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                rows.Add(CarrierRow(d, p));
            }
        }

        private static async UniTask ProbeCarrierCollision(string mode, bool sweep)
        {
            var p = await Enter(S3_PROBE_SCENE, S3_PROBE_CONFIG);
            string name = $"collision-{mode}-{sweep}";
            var rows = new List<string> { CARRIER_HEADER };
            double startReal = Time.realtimeSinceStartupAsDouble; int frame = Time.frameCount;
            try
            {
                // Far from the player and the authored floor, so no rider can constrain this body.
                Vector2 origin = new(25, 25);
                bool horizontal = mode == "side";
                Vector2 direction = horizontal ? Vector2.right : mode == "roof" ? Vector2.up : Vector2.down;
                var barrier = Obstacle(p, "CarrierSolidBarrier", origin + direction * 2,
                    horizontal ? new Vector2(.5f, 12) : new Vector2(12, .5f));
                var d = ProbeCarrier(p, origin, Vector2.one, sweep);
                d.Desired = mode == "diagonal" ? new Vector2(4, -4) : direction * 4;
                d.Drive = true;
                Physics2D.SyncTransforms();
                Check(!barrier.isTrigger && !Physics2D.GetIgnoreLayerCollision(d.gameObject.layer, barrier.gameObject.layer),
                    name + " solid unignored barrier");
                await SampleCarrier(d, p, rows, .8f);
                d.Drive = false;
                Vector2 delta = d.Support.Body.position-origin;
                float progress = Vector2.Dot(delta, direction);
                Evidence.Add(FormattableString.Invariant($"OBS {name} dx={delta.x:F5} dy={delta.y:F5} normalTravel={progress:F5} limit=1.25 fullKinematicContacts=true fixedDt={Time.fixedDeltaTime:F5} actualFPS={(Time.frameCount-frame)/(Time.realtimeSinceStartupAsDouble-startReal):F2}"));
                if (!sweep)
                {
                    Check(progress > 2.7f, name + " native kinematic velocity crosses barrier");
                    Evidence.Add("REPRODUCED GAP P01 " + name + ": SetVelocity alone does not stop empty carrier");
                }
                else
                {
                    Check(progress <= 1.26f && progress > 1.1f, name + " public sweep stops normal penetration");
                    if (mode == "diagonal")
                    {
                        Check(delta.x < 1.5f && Mathf.Abs(d.Support.Velocity.x) < .01f,
                            name + " sweep also stops required tangential motion");
                        Evidence.Add("REPRODUCED GAP P01 diagonal: whole-vector sweep cannot preserve grounded horizontal wind drive");
                    }
                }
            }
            finally
            {
                File.WriteAllLines("docs/implementation/evidence/" + RegressionTraceName(name) + ".tsv", rows);
                await Leave(p, p.GetComponent<WindwardFlagActor>().Session.SelfField);
            }
        }

        private static async UniTask ProbeCarrierLaunch(int side)
        {
            var p = await Enter(S3_PROBE_SCENE, S3_PROBE_CONFIG);
            var rows = new List<string> { CARRIER_HEADER };
            string name = "launch-" + side;
            try
            {
                var d = ProbeCarrier(p, new Vector2(25, 25), Vector2.one, false);
                var oldOwner = d.gameObject.AddComponent<AudioSource>();
                var newOwner = new GameObject("ReplacementCarrierOwner").AddComponent<AudioSource>();
                SceneManager.MoveGameObjectToScene(newOwner.gameObject, p.gameObject.scene);
                d.Support.SetVelocity(new Vector2(side*4, 0));
                var request = new LaunchRequest2D(name, new Vector2(123, 20), LaunchMode2D.ConstantRise,
                    13f/60, LaunchEnd2D.StopVertical, horizontal: LaunchHorizontal2D.PreserveControl);
                Check(d.Launch.TryLaunch(oldOwner, request) == LaunchResult2D.Accepted, name+" accepted");
                Check(d.Support.Velocity == new Vector2(side*4, 20), name+" request X ignored");
                d.DuringLaunch = true; d.Drive = true; d.Desired = new Vector2(-side*4, -4);
                await SampleCarrier(d, p, rows, .06f);
                Check(d.Support.Velocity == new Vector2(-side*4, 20), name+" host X reversal preserves Y20");
                Check(d.Launch.TryLaunch(newOwner, request) == LaunchResult2D.Accepted, name+" replace same carrier");
                oldOwner.enabled = false;
                await SampleCarrier(d, p, rows, .04f);
                Check(d.Launch.IsLaunching, name+" old owner does not clear replacement");
                newOwner.enabled = false;
                await SampleCarrier(d, p, rows, .04f);
                Check(!d.Launch.IsLaunching && d.Support.Velocity.y == 0, name+" current owner cleanup StopVertical");
                Check(!d.Launch.TrySetHorizontalVelocity(999), name+" inactive horizontal write rejected");
                newOwner.enabled = true;
                Check(d.Launch.TryLaunch(newOwner, request) == LaunchResult2D.Accepted, name+" restart");
                await SampleCarrier(d, p, rows, .3f);
                Check(!d.Launch.IsLaunching && d.Support.Velocity == new Vector2(-side*4, 0), name+" expiry no stale Y reissue");
                Check(d.Launch.TryLaunch(newOwner, request) == LaunchResult2D.Accepted, name+" headroom surrogate start");
                // Only checks API preservation after a constraint; no rider geometry claim.
                d.Support.SetVelocity(new Vector2(2, 0));
                Check(d.Launch.TrySetHorizontalVelocity(-2) && d.Support.Velocity == new Vector2(-2, 0),
                    name+" horizontal API cannot resurrect constrained Y");
                await SampleCarrier(d, p, rows, .04f);
                Check(!d.Launch.IsLaunching, name+" zero Y ends launch");
                d.Drive = false;
            }
            finally
            {
                File.WriteAllLines("docs/implementation/evidence/" + RegressionTraceName(name) + ".tsv", rows);
                await Leave(p, p.GetComponent<WindwardFlagActor>().Session.SelfField);
            }
        }

        private static async UniTask ProbeCarrierOrder()
        {
            var p = await Enter(S3_PROBE_SCENE, S3_PROBE_CONFIG);
            var rows = new List<string> { CARRIER_HEADER };
            try
            {
                var feet = p.Context.Sensors.Shape.bounds.min.y;
                var d = ProbeCarrier(p, new Vector2(p.transform.position.x, feet+.5f), new Vector2(12, .5f), false);
                Keys(Key.Space);
                await Wait(() => p.Context.Motor.Velocity.y > 3, "order real jump");
                Keys();
                await Wait(() => p.Context.Support.Source == d.Support && Mathf.Abs(p.Context.Motor.Velocity.y) < .1f, "order land on isolated carrier");
                int bootOrder = MonoImporter.GetExecutionOrder(MonoScript.FromMonoBehaviour(GameLauncher.Instance));
                int hostOrder = MonoImporter.GetExecutionOrder(MonoScript.FromMonoBehaviour(d));
                var declared = (DefaultExecutionOrder)Attribute.GetCustomAttribute(typeof(WindwardCarrierProbeDriver), typeof(DefaultExecutionOrder));
                Evidence.Add($"OBS importer executionOrder host={hostOrder} GameLauncher={bootOrder}; declared host={declared?.order}; actual order checked below from current-step commands");
                Vector2 relative = p.Context.Motor.Position-d.Support.Body.position;
                d.Alternate = d.Drive = true;
                float start = Time.fixedTime;
                int samples = 0;
                while (Time.fixedTime-start < .5f)
                {
                    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                    rows.Add(CarrierRow(d,p));
                    Check(p.Context.Support.Source == d.Support, "order support retained");
                    Check(Mathf.Abs(d.SubmittedAt-Time.fixedTime) < .001f
                        && Mathf.Abs(p.Context.Support.Velocity.x-d.Submitted.x) < .001f
                        && Mathf.Abs(p.Context.Motor.CommandVelocity.x-d.Submitted.x) < .001f, "same-step alternating support observed once");
                    samples++;
                }
                Check(samples >= 20 && Mathf.Abs((p.Context.Motor.Position-d.Support.Body.position-relative).x) < .03f,
                    "alternating platform no relative horizontal drift");
                d.Drive = false; d.Support.SetVelocity(new Vector2(2,0));
                await SampleCarrier(d,p,rows,.06f);
                Keys(Key.Space);
                await Wait(() => p.Context.Support.Source == null && p.Context.Motor.Velocity.y > 0, "real jump detaches carrier");
                Keys();
                Check(p.Context.Support.InheritedVelocity == Vector2.zero, "None departure does not inherit carrier speed");
                Evidence.Add("OBS P04 isolated flat carrier ordering verified; launch expiry/rider ceiling/wind combination still pending");
            }
            finally
            {
                File.WriteAllLines("docs/implementation/evidence/" + RegressionTraceName("support-order") + ".tsv", rows);
                SaveShortTrace(p, "carrier-support-order");
                await Leave(p, p.GetComponent<WindwardFlagActor>().Session.SelfField);
            }
        }

        private static async UniTask ProbeCarrierRiderLaunch(int side, bool ceiling)
        {
            var p = await Enter(S3_PROBE_SCENE, S3_PROBE_CONFIG);
            string name = $"rider-{side}-{ceiling}";
            var rows = new List<string> { CARRIER_HEADER + "\tplayerY\tplayerTop\tplatformTop\tsupportY\tcommandY\tonCarrier" };
            try
            {
                var d = ProbeCarrier(p, new Vector2(p.transform.position.x,
                    p.Context.Sensors.Shape.bounds.min.y+.5f), new Vector2(12,.5f), false);
                Keys(Key.Space);
                await Wait(() => p.Context.Motor.Velocity.y > 3, name+" real boarding jump");
                Keys();
                await Wait(() => p.Context.Support.Source == d.Support && Mathf.Abs(p.Context.Motor.Velocity.y)<.1f, name+" settled on carrier");
                BoxCollider2D roof = null;
                if (ceiling)
                    roof = Obstacle(p, "CarrierRiderRoof", new Vector2(p.transform.position.x,
                        p.Context.Sensors.Shape.bounds.max.y+1.25f), new Vector2(20,.5f));
                Physics2D.SyncTransforms();
                var request = new LaunchRequest2D(name, new Vector2(999,20), LaunchMode2D.ConstantRise,
                    13f/60, ceiling ? LaunchEnd2D.ContinueVelocity : LaunchEnd2D.StopVertical,
                    horizontal: LaunchHorizontal2D.PreserveControl);
                Check(d.Launch.TryLaunch(d, request) == LaunchResult2D.Accepted, name+" accepted");
                d.DuringLaunch = d.Drive = true; d.Desired = new Vector2(side*2,-4);
                float start = Time.fixedTime, last = start, firstZero = -1, maxTop = p.Context.Sensors.Shape.bounds.max.y;
                double realtime = Time.realtimeSinceStartupAsDouble;
                int frames = Time.frameCount, samples = 0, mismatch = 0;
                bool rose = false, clamped = false;
                while (Time.fixedTime-start < .42f)
                {
                    if (Time.realtimeSinceStartupAsDouble-realtime > 8) throw new TimeoutException(name+" fixed progress");
                    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                    if (Time.fixedTime <= last) continue;
                    last = Time.fixedTime; samples++;
                    var shape = p.Context.Sensors.Shape;
                    maxTop = Mathf.Max(maxTop,shape.bounds.max.y);
                    bool riding = p.Context.Support.Source == d.Support;
                    rows.Add(CarrierRow(d,p)+FormattableString.Invariant(
                        $"\t{p.Context.Motor.Position.y:F5}\t{shape.bounds.max.y:F5}\t{d.GetComponent<BoxCollider2D>().bounds.max.y:F5}\t{p.Context.Support.Velocity.y:F5}\t{p.Context.Motor.CommandVelocity.y:F5}\t{riding}"));
                    rose |= p.Context.Motor.Velocity.y > 5;
                    if (riding && Mathf.Abs(p.Context.Support.Velocity.y-d.Support.Velocity.y)>.01f) mismatch++;
                    if (d.Support.Velocity.y <= .01f)
                    { clamped = true; if(firstZero < 0) firstZero = Time.fixedTime-start; }
                    else if (clamped) throw new InvalidOperationException(name+" host resurrected stopped Y");
                    if (roof != null)
                        Check(shape.bounds.max.y <= roof.bounds.min.y+.04f, name+" actual rider below ceiling");
                }
                d.Drive = false;
                Check(rose && samples >= 18 && !d.Launch.IsLaunching, name+" rose then completed");
                Check(clamped && Mathf.Abs(d.Support.Velocity.y)<.01f, name+" final carrier Y zero");
                if(ceiling) Check(firstZero < .18f && maxTop >= roof.bounds.min.y-.12f, name+" actual rider headroom constrained before expiry");
                Evidence.Add(FormattableString.Invariant(
                    $"OBS {name} samples={samples} firstZero={firstZero:F5} sameStepYMismatch={mismatch} actualFPS={(Time.frameCount-frames)/(Time.realtimeSinceStartupAsDouble-realtime):F2} fixedDt={Time.fixedDeltaTime:F5} targetFPS={Application.targetFrameRate}"));
                if(mismatch > 0) Evidence.Add("REPRODUCED GAP P04 "+name+": carrier final Y differs from player's same-step observed support Y");
                else Evidence.Add("OBS "+name+" current-step final Y agrees with rider support; this case only");
            }
            finally
            {
                File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName(name)+".tsv",rows);
                SaveShortTrace(p,name);
                await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);
            }
        }
    }
}
