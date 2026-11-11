using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Game.Entity;
using Game.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        public static void LaunchS3Mushrooms(string filter = "")
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS3MushroomAcceptance.LaunchS3Mushrooms");

            LaunchOrdinaryRegression("s3-mushroom:" + filter);
            SessionState.SetString("Windward.S2.OrdinaryRegressionRun",
                "s3-mushroom-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        }

        public static string BuildMushroomPrototypes()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS3MushroomAcceptance.BuildMushroomPrototypes");

            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("仅在 Edit 模式创建蘑菇逻辑原型。");
            const string folder = "Assets/Game/Development/Windward/Mushrooms";
            if (!AssetDatabase.IsValidFolder(folder))
                AssetDatabase.CreateFolder("Assets/Game/Development/Windward", "Mushrooms");
            var results = new List<string>();
            foreach (int direction in new[] { 0, 1, -1 })
            {
                bool up = direction == 0;
                string name = "WindwardMushroom" + (up ? "Up" : direction > 0 ? "Right" : "Left");
                string path = folder + "/" + name + ".prefab";
                var asset = AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));
                if (asset == null)
                {
                    var go = new GameObject(name);
                    try
                    {
                        go.transform.rotation = Quaternion.Euler(0, 0, -90 * direction);
                        var box = go.AddComponent<BoxCollider2D>();
                        box.isTrigger = true; box.size = new Vector2(1.4f, .5f);
                        box.offset = new Vector2(0, .25f);
                        go.AddComponent<WindwardMushroom>().Configure(name, up, direction,
                            20, up ? 0 : 20, up ? 0 : 10, 12);
                        PrefabUtility.SaveAsPrefabAsset(go, path);
                    }
                    finally { UnityEngine.Object.DestroyImmediate(go); }
                }
                // Existing assets are validated, never overwritten by this tool.
                var loaded = PrefabUtility.LoadPrefabContents(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));
                try
                {
                    var box = loaded.GetComponent<BoxCollider2D>();
                    var request = loaded.GetComponent<WindwardMushroom>().PlayerRequest;
                    if (box == null || !box.isTrigger || !box.enabled ||
                        Vector2.Distance(box.size, new Vector2(1.4f, .5f)) > .0001f ||
                        Vector2.Distance(box.offset, new Vector2(0, .25f)) > .0001f ||
                        Quaternion.Angle(loaded.transform.rotation, Quaternion.Euler(0, 0, -90 * direction)) > .001f)
                        throw new InvalidOperationException("原型与源触发范围不符：" + path);
                    results.Add(path + " guid=" + AssetDatabase.AssetPathToGUID(path) +
                        " sourceShape=1.4x0.5 offset=0,0.25 rotation=" + (-90 * direction) +
                        " horizontal=" + request.Horizontal + " wall=" + request.WallQualification);
                }
                finally { PrefabUtility.UnloadPrefabContents(loaded); }
            }
            AssetDatabase.SaveAssets();
            string report = string.Join("\n", results);
            File.WriteAllText("docs/implementation/evidence/s3-mushroom-prototype-assets.txt", report);
            return report;
        }

        private static async UniTask VerifyS3Mushrooms(string filter)
        {
            _feelComparisonScheme = AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WAVE_TRAJECTORY_SCHEME));
            Application.targetFrameRate = 120; QualitySettings.vSyncCount = 0;
            Evidence.Add("S3 player mushroom triggers; frozen approved wave candidate; physical controller deferred.");
            Evidence.Add("OBS actual frozen candidate=" + WAVE_TRAJECTORY_SCHEME);
            Evidence.Add("Motion cases use real trigger callbacks and synthetic keyboard. Boundary cases explicitly invoke project entry methods.");
            int passed = 0, failed = 0;
            async UniTask Case(string name, Func<UniTask> run)
            {
                if (filter.Length > 0 && !filter.Split(',').Any(f => name.StartsWith(f, StringComparison.Ordinal))) return;
                Evidence.Add("CASE BEGIN " + name);
                try { await run(); passed++; Evidence.Add("CASE PASS " + name); }
                catch (Exception error) { failed++; Evidence.Add("CASE FAIL " + name + "\n" + error); }
                finally
                {
                    Keys();
                    if (GameLauncher.IsValid && !GameLauncher.Instance.Fsm.Is<MainState>())
                        await GameLauncher.Instance.Fsm.RequestTransitionTo<MainState>().Completion;
                    File.WriteAllLines("docs/implementation/evidence/" + RegressionTraceName("progress") + ".txt", Evidence);
                }
            }
            await Case("trigger-up-right", () => MushroomMotion(true, 1));
            await Case("trigger-up-left", () => MushroomMotion(true, -1));
            await Case("trigger-side-right", () => MushroomMotion(false, 1));
            await Case("trigger-side-left", () => MushroomMotion(false, -1));
            await Case("boundary-occupancy", MushroomOccupancy);
            await Case("boundary-owner-freeze", MushroomOwners);
            await Case("boundary-inactive", MushroomInactive);
            await Case("detail-up-right", () => MushroomMotion(true, 1, true));
            await Case("detail-up-left", () => MushroomMotion(true, -1, true));
            await Case("detail-side-right", () => MushroomMotion(false, 1, true));
            await Case("detail-side-left", () => MushroomMotion(false, -1, true));
            await Case("detail-wind-refresh", MushroomWindRefresh);
            await Case("detail-presentation-life", MushroomPresentationLife);
            await Case("detail-original-route", MushroomOriginalRoute);
            try
            {
                _mushroomTailCandidate = true;
                foreach (int side in new[] {-1, 0, 1})
                    await Case("dandelion-motion-" + side, () => DandelionMotion(side));
                await Case("dandelion-gate", DandelionGate);
                await Case("dandelion-source-gate", () => DandelionGateSized(true));
                await Case("dandelion-original-room", () => DandelionOriginalRoom());
                await Case("dandelion-route-followup-wave", () => DandelionOriginalRoom(true));
                await Case("collapse-flying-local", () => CollapseFlyingLocal());
                await Case("collapse-flying-edge-left", () => CollapseFlyingEdge(-1));
                await Case("collapse-flying-edge-right", () => CollapseFlyingEdge(1));
                await Case("collapse-flying-leave-left", () => CollapseFlyingEdge(-1,true));
                await Case("collapse-flying-leave-right", () => CollapseFlyingEdge(1,true));
                await Case("collapse-flying-route", () => CollapseFlyingEdge(-1,false,true));
                await Case("bounce-relay-exit", () => BounceRelayExit());
                await Case("bounce-full-room", () => BounceRelayExit(true));
                await Case("collapse-bounce-route", () => CollapseBounceRoute());
                await Case("collapse-bounce-early", () => CollapseBounceRoute(true));
                await Case("collapse-bounce-continuous-combination", () => CollapseBounceRoute(false,true));
                await Case("collapse-bounce-flower-wave-secret", () => SecretBounceRoute(true));
                await Case("collapse-broken-road", () => BrokenRoadRoute());
                await Case("collapse-platformless-chain", () => BrokenRoadRoute(true));
                await Case("collapse-platformless-flower-wave", () => DandelionOriginalRoom(true,false,true));
                await Case("collapse-remaining-bounce", () => RemainingCollapseRoute("forest_828152402",0,new Vector2(121.55f,64.65f)));
                await Case("collapse-remaining-sticker-low", () => RemainingCollapseRoute("forest_754588450",0,new Vector2(95.45f,87.65f),true));
                await Case("collapse-remaining-sticker-high", () => RemainingCollapseRoute("forest_754588450",1,new Vector2(104.45f,83.65f),true));
                await Case("collapse-sticker-chain", () => RemainingCollapseRoute("forest_754588450",1,new Vector2(104.45f,83.65f),true,true));
                await Case("collapse-remaining-between", () => RemainingCollapseRoute("forest_1399359012",0,new Vector2(246.45f,128.65f),true));
                await Case("collapse-between-combo", () => RemainingCollapseRoute("forest_1399359012",0,new Vector2(246.45f,128.65f),true,false,true));
                await Case("between-right-exit", () => BetweenRightExit());
                await Case("between-full-exit", () => BetweenRightExit(true));
                await Case("between-full-exit-30", () => BetweenFullExitAt30());
                await Case("upper-control-low-on", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-control-low-on",128.52f));
                await Case("upper-control-low-off", () => UpperFlowerProbe(false,125.5f,0f,true,"upper-control-low-off",128.52f));
                await Case("upper-control-high-on", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-control-high-on",128.696f));
                await Case("upper-control-high-off", () => UpperFlowerProbe(false,125.5f,0f,true,"upper-control-high-off",128.696f));
                await Case("upper-return-low-v0", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-return-low-v0",0,true));
                await Case("upper-return-low-v4", () => UpperFlowerProbe(false,125.5f,4f,false,"upper-return-low-v4",0,true));
                await Case("upper-return-high-v0", () => UpperFlowerProbe(false,126.1f,0f,false,"upper-return-high-v0",0,true));
                await Case("upper-return-high-v4", () => UpperFlowerProbe(false,126.1f,4f,false,"upper-return-high-v4",0,true));
                await Case("upper-window-8", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-window-8",128.52f,false,8));
                await Case("upper-window-9", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-window-9",128.52f,false,9));
                await Case("upper-window-10", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-window-10",128.52f,false,10));
                await Case("upper-window-11", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-window-11",128.52f,false,11));
                await Case("upper-window-12", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-window-12",128.52f,false,12));
                await Case("upper-window-13", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-window-13",128.52f,false,13));
                await Case("upper-sweep-low-8", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-sweep-low-8",128.30f,false,8));
                await Case("upper-sweep-low-9", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-sweep-low-9",128.30f,false,9));
                await Case("upper-sweep-low-10", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-sweep-low-10",128.30f,false,10));
                await Case("upper-sweep-low-11", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-sweep-low-11",128.30f,false,11));
                await Case("upper-sweep-low-12", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-sweep-low-12",128.30f,false,12));
                await Case("upper-sweep-low-13", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-sweep-low-13",128.30f,false,13));
                await Case("upper-sweep-high-8", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-sweep-high-8",128.83f,false,8));
                await Case("upper-sweep-high-9", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-sweep-high-9",128.83f,false,9));
                await Case("upper-sweep-high-10", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-sweep-high-10",128.83f,false,10));
                await Case("upper-sweep-high-11", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-sweep-high-11",128.83f,false,11));
                await Case("upper-sweep-high-12", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-sweep-high-12",128.83f,false,12));
                await Case("upper-sweep-high-13", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-sweep-high-13",128.83f,false,13));
                await Case("upper-edge-low-10", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-edge-low-10",128.30f,false,10,258.6f));
                await Case("upper-edge-low-11", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-edge-low-11",128.30f,false,11,258.6f));
                await Case("upper-edge-mid-13", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-edge-mid-13",128.52f,false,13,258.6f));
                await Case("upper-edge-control-mid-13", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-edge-control-mid-13",128.52f,false,13));
                await Case("upper-margin-low-10", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-margin-low-10",128.30f,false,10,258.7f));
                await Case("upper-margin-mid-13", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-margin-mid-13",128.52f,false,13,258.7f));
                await Case("upper-margin-high-12", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-margin-high-12",128.83f,false,12,258.7f));
                await Case("upper-selfbrake-low-10", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-selfbrake-low-10",128.30f,false,10,258.7f,true));
                await Case("upper-selfbrake-mid-13", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-selfbrake-mid-13",128.52f,false,13,258.7f,true));
                await Case("upper-selfbrake-high-12", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-selfbrake-high-12",128.83f,false,12,258.7f,true));
                await Case("upper-landing-low-10", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-landing-low-10",128.30f,false,10,258.65f,false,true));
                await Case("upper-landing-mid-12", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-landing-mid-12",128.52f,false,12,258.65f,false,true));
                await Case("upper-landing-high-12", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-landing-high-12",128.83f,false,12,258.65f,false,true));
                await Case("between-window-full-30", () => BetweenWindowExitAt30());
                await Case("upper-min-legacy", () => UpperFlowerProbe(false));
                await Case("upper-min-continuous", () => UpperFlowerProbe(true));
                await Case("upper-matrix-low-v0-on", () => UpperFlowerProbe(false,125.5f,0f,false,"upper-matrix-low-v0-on"));
                await Case("upper-matrix-low-v0-off", () => UpperFlowerProbe(false,125.5f,0f,true,"upper-matrix-low-v0-off"));
                await Case("upper-matrix-low-v4-on", () => UpperFlowerProbe(false,125.5f,4f,false,"upper-matrix-low-v4-on"));
                await Case("upper-matrix-low-v4-off", () => UpperFlowerProbe(false,125.5f,4f,true,"upper-matrix-low-v4-off"));
                await Case("upper-matrix-high-v0-on", () => UpperFlowerProbe(false,126.1f,0f,false,"upper-matrix-high-v0-on"));
                await Case("upper-matrix-high-v0-off", () => UpperFlowerProbe(false,126.1f,0f,true,"upper-matrix-high-v0-off"));
                await Case("upper-matrix-high-v4-on", () => UpperFlowerProbe(false,126.1f,4f,false,"upper-matrix-high-v4-on"));
                await Case("upper-matrix-high-v4-off", () => UpperFlowerProbe(false,126.1f,4f,true,"upper-matrix-high-v4-off"));
                await Case("collapse-remaining-summit-other", () => RemainingCollapseRoute("summit_116232857",0,new Vector2(196.45f,46.65f),true));
                await Case("collapse-remaining-summit-wall", () => RemainingCollapseRoute("summit_845093209",0,new Vector2(27.45f,4.65f)));
                await Case("collapse-real-countdown", () => CollapseRealPlayer(false));
                await Case("collapse-real-early-leave", () => CollapseRealPlayer(true));
                await Case("collapse-occupancy-lifecycle", () => CollapseOccupancyLifecycle());
                await Case("collapse-presentation-lifecycle", () => CollapseOccupancyLifecycle(true));
                await Case("collapse-original-room-layers", () => CollapseOriginalRoomLayers());
                await Case("collapse-second-original-platform", () => CollapseOriginalRoomLayers(true));
                await Case("collapse-layer-route-regression", () => DandelionOriginalRoom(true,true));
                await Case("collapse-continuous-route", () => CollapseContinuousRoute());
                await Case("collapse-serial-exit", () => CollapseContinuousRoute(true));
                await Case("collapse-ascent", () => CollapseAscent());
                await Case("collapse-checkpoint", () => CollapseAscent(true));
                await Case("collapse-checkpoint-roundtrip", () => CollapseAscent(true,true));
                await Case("secret-bounce-route", () => SecretBounceRoute());
                await Case("secret-mushroom-route", () => SecretMushroomRoute());
                await Case("secret-rest-route", () => SecretRestRoute());
                await Case("secret-rest-oneway", () => SecretRestOneWay());
                await Case("secret-mantis-flying-local", () => SecretMantisLocal("237546509"));
                await Case("secret-mantis-travel-local", () => SecretMantisLocal("1128353692"));
                await Case("secret-original-room", () => SecretWallAcceptance());
                await Case("secret-multicollider-lifecycle", () => SecretWallAcceptance(true));
                await Case("secret-destroy-reload", () => SecretDestroyAcceptance());
                await Case("dandelion-room-wind-pass", () => DandelionRoomWindPass());
                await Case("dandelion-room-occupied-expiry", () => DandelionRoomWindPass(true));
                await Case("dandelion-visual-real-reentry", () => DandelionGateSized(true,true));
                await Case("dandelion-natural-room-wind", DandelionNaturalRoomWind);
                await Case("dandelion-refresh-own-wind", DandelionRefreshOwnWind);
                foreach(int side in new[]{-1,0,1})
                    await Case("dandelion-presentation-"+side,()=>DandelionPresentationMotion(side));
                await Case("dandelion-presentation-life",DandelionPresentationLife);
                await Case("dandelion-component-life",DandelionPresentationComponentLife);
                foreach(var room in OtherDandelionRooms)
                    await Case("dandelion-local-entry-"+room,()=>DandelionOtherRoomEntry(room));
                await Case("dandelion-crossroad-chain",()=>DandelionOtherRoomEntry("1658144489",true));
                await Case("dandelion-instance-432494100",()=>DandelionOtherRoomEntry("608916339",false,"432494100"));
                await Case("dandelion-instance-1225952782",()=>DandelionOtherRoomEntry("1547666139",false,"1225952782"));
                foreach(var spec in DandelionSideCases)
                    await Case("dandelion-side-instance-"+spec.Split('/')[1],()=>DandelionSideEntry(spec));
                foreach (bool up in new[] { true, false })
                    foreach (int side in new[] { -1, 1 })
                        await Case("tail-motion-" + up + "-" + side, () => MushroomTailMotion(up, side, 120, .02f));
                await Case("tail-rate30", () => MushroomTailMotion(true, 1, 30, .02f));
                await Case("tail-rate240", () => MushroomTailMotion(true, -1, 240, .02f));
                await Case("tail-fixed60", () => MushroomTailMotion(true, 1, 120, 1f / 60));
                foreach (string mode in new[] { "pause", "owner", "replace", "death", "ceiling" })
                    await Case("tail-life-" + mode, () => MushroomTailLife(mode));
                await Case("tail-wind-refresh", MushroomWindRefresh);
                await Case("tail-presentation", MushroomPresentationLife);
                await Case("tail-original-route", MushroomOriginalRoute);
                await Case("tail-route-chain-jump", () => MushroomOriginalRouteChain("jump"));
                await Case("tail-route-chain-wave", () => MushroomOriginalRouteChain("wave"));
                await Case("tail-route-chain-30", () => MushroomOriginalRouteChain("rate30"));
                await Case("tail-protected-move", async () => { await OrdinaryMovement("p06-protected"); });
                await Case("tail-protected-short", async () => { await OrdinaryFlight("p06-short", 40, true); });
                await Case("tail-protected-long", async () => { await OrdinaryFlight("p06-long", 600, true); });
                await Case("tail-protected-flag", async () => { await WallRestoreWave("p06-ground-flag", true); });
                foreach (int side in new[] { -1, 1 })
                {
                    await Case("tail-protected-wall-" + side, () => FlightWallMatrix(side, side, "repeat"));
                    await Case("tail-protected-air-" + side, () => ObserveWaveReentry("p06-air-" + side, side, true));
                }
                await Case("tail-protected-route", () => VerifyRestoreRoute("candidate", RegressionTraceName("p06-protected-route")));
                await Case("tail-protected-presentation", VerifyPresentation);
                foreach (int side in new[] { -1, 1 })
                    foreach (int mode in new[] { 1, 2, 3, 4, 5 })
                        await Case("tail-combo-" + side + "-" + mode, () => MushroomTailCombination(side, mode));
                foreach (string mode in new[] { "damage-only", "hold", "tail" })
                    await Case("tail-hit-" + mode, () => MushroomTailHit(mode));
                foreach (bool held in new[] { false, true })
                    await Case("tail-reentry-" + held, () => MushroomTailReentry(held));
            }
            finally { _mushroomTailCandidate = false; }
            Evidence.Add("RESULT selected passed=" + passed + " failed=" + failed);
            Check(passed > 0 && failed == 0, "selected mushroom player-trigger cases complete");
        }

        private static WindwardMushroom Mushroom(PlayerController p, string id, bool up, int side,
            bool realTrigger = false)
        {
            var go = new GameObject(id);
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go, p.gameObject.scene);
            go.transform.position = p.transform.position + new Vector3(side * 2.5f, .6f);
            if (realTrigger)
            {
                var box = go.AddComponent<BoxCollider2D>();
                box.isTrigger = true; box.size = new Vector2(.6f, 2);
            }
            var mushroom = go.AddComponent<WindwardMushroom>();
            // Preserve the actual source up-mushroom's unused zero fields.
            mushroom.Configure(id, up, up ? 0 : side, 20, up ? 0 : 20, up ? 0 : 10, 12);
            if (_mushroomTailCandidate) mushroom.ConfigureTail(MushroomLegacyTail);
            return mushroom;
        }

        private static WindwardMushroom MushroomPrefab(PlayerController p, bool up, int side)
        {
            string variant = up ? "Up" : side > 0 ? "Right" : "Left";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(
                (_mushroomTailCandidate ? MUSHROOM_TAIL_FOLDER : "Assets/Game/Development/Windward/Mushrooms") +
                "/WindwardMushroom" + variant + ".prefab"));
            var go = UnityEngine.Object.Instantiate(prefab);
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go, p.gameObject.scene);
            go.transform.position = new Vector3(p.transform.position.x + side * 2.5f, up ? 0 : .6f);
            return go.GetComponent<WindwardMushroom>();
        }

        private static async UniTask MushroomMotion(bool up, int side, bool sourceShape = false)
        {
            var p = await Enter(S3_PROBE_SCENE, S3_PROBE_CONFIG);
            var actor = p.GetComponent<WindwardFlagActor>();
            var target = p.GetComponent<PlayerLaunchTarget2D>();
            string label = (sourceShape ? "source-shape-" : "trigger-") + (up ? "up" : "side") + "-" + side;
            var zone = sourceShape ? MushroomPrefab(p, up, side) : Mushroom(p, label, up, side, true);
            var view = zone.GetComponent<WindwardMushroomPresentation>();
            var spriteNames = new HashSet<string>();
            var camera = sourceShape ? p.gameObject.scene.GetRootGameObjects().SelectMany(g =>
                g.GetComponentsInChildren<Unity.Cinemachine.CinemachineCamera>(true)).Single() : null;
            Vector2 correctionPeak = Vector2.zero;
            int accepted = 0, eventFrame = 0;
            double acceptedAt = -1;
            zone.Launched += _ => { accepted++; acceptedAt = p.Context.MotionTrace.Time; eventFrame = Time.frameCount; };
            var rows = new List<string> { "time\tstate\tlaunching\taccepted\tselfX\tselfY\tworldX\tworldY" };
            double startRT = Time.realtimeSinceStartupAsDouble;
            int startFrame = Time.frameCount;
            try
            {
                Physics2D.SyncTransforms();
                Keys(SideKey(side));
                await Wait(() => accepted > 0, label + " real OnTriggerEnter accepted", 6);
                Check(zone.PlayerRequest.Horizontal == (up ? LaunchHorizontal2D.PreserveControl : LaunchHorizontal2D.HoldRequestVelocity)
                    && zone.PlayerRequest.WallQualification == LaunchWallQualification2D.RefreshFirstVertical,
                    label + " product policies");
                double last = -1, deadline = Time.realtimeSinceStartupAsDouble + 5;
                int holdSteps = 0;
                while (p.Context.MotionTrace.Time < acceptedAt + .34)
                {
                    if (Time.realtimeSinceStartupAsDouble > deadline) throw new TimeoutException(label);
                    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                    double now = p.Context.MotionTrace.Time;
                    if (now <= last) continue;
                    last = now;
                    Vector2 v = p.Context.ExternalMotion.SelfVelocity;
                    if (view != null && view.GetComponent<SpriteRenderer>().sprite != null)
                        spriteNames.Add(view.GetComponent<SpriteRenderer>().sprite.name);
                    if (camera != null)
                    {
                        var correction = camera.State.PositionCorrection;
                        correctionPeak = Vector2.Max(correctionPeak, new Vector2(Mathf.Abs(correction.x), Mathf.Abs(correction.y)));
                    }
                    rows.Add(FormattableString.Invariant($"{now-acceptedAt:F6}\t{p.CurrentStateId}\t{target.IsLaunching}\t{accepted}\t{v.x:F5}\t{v.y:F5}\t{p.transform.position.x:F5}\t{p.transform.position.y:F5}"));
                    if (target.IsLaunching && now > acceptedAt + .02)
                    {
                        holdSteps++;
                        Check(Mathf.Abs(v.y - (up ? 20 : 10)) < .03f, label + " held source Y");
                        Check(Mathf.Abs(v.x - side * (up ? 10 : 20)) < .04f,
                            label + (up ? " preserved held horizontal control" : " configured side velocity"));
                    }
                }
                Check(holdSteps >= 4 && accepted == 1 && !target.IsLaunching,
                    label + " one entry, sustained launch, then expiry");
                Check(actor.Session.GeneratedCount == 0 && actor.Session.SoundCount == 0,
                    label + " no unsolicited flag action/audio");
                Evidence.Add(FormattableString.Invariant($"OBS {label} callbackFrame={eventFrame} holdSteps={holdSteps} nominalDuration={13f/60:F6} actualFPS={(Time.frameCount-startFrame)/(Time.realtimeSinceStartupAsDouble-startRT):F2} fixedDt={Time.fixedDeltaTime:F6}; sourceShape={sourceShape}; isolated placement, not original room route"));
                if (sourceShape)
                {
                    Check(view.SoundCount == 1 && view.ImpulseCount == 1 && view.AcceptedCount == 1,
                        label + " one animation-event sound and impulse");
                    Check(view.LastImpulseVelocity == (up ? new Vector3(0, .5f) : new Vector3(side, 0)),
                        label + " impulse world direction does not rotate twice");
                    Check(spriteNames.Count >= 3 && view.Volume == .5f && view.Sound.name == "Mushroom1",
                        label + " original animated sprites and source sound volume");
                    var audio = UnityEngine.Object.FindObjectsByType<AudioSource>()
                        .Single(s => s.clip == view.Sound);
                    Check(audio.isPlaying && Mathf.Approximately(audio.volume, .5f),
                        label + " actual AudioSource playing original clip at half volume");
                    Check(up ? correctionPeak.y > .00001f && correctionPeak.x < .00001f
                        : correctionPeak.x > .00001f && correctionPeak.y < .00001f,
                        label + " actual listener correction follows source world axis");
                    Evidence.Add("OBS " + label + " listener peak abs=" + correctionPeak);
                    var animator = view.GetComponent<Animator>();
                    await Wait(() => animator.GetCurrentAnimatorStateInfo(0).IsName("mash-idle"),
                        label + " source animation returns idle", 3);
                    Check(!animator.GetBool("isOn") && view.SoundCount == 1, label + " Down clears latch without repeating audio");
                    Evidence.Add("OBS " + label + " sprites=" + string.Join(",", spriteNames));
                }
            }
            finally
            {
                Keys();
                File.WriteAllLines("docs/implementation/evidence/" + RegressionTraceName(label) + ".tsv", rows);
                SaveShortTrace(p, label);
                if (zone) zone.gameObject.SetActive(false);
                await Leave(p, actor.Session.SelfField);
            }
        }

        private static async UniTask MushroomOccupancy()
        {
            var p = await Enter(S3_PROBE_SCENE, S3_PROBE_CONFIG);
            var zone = Mushroom(p, "occupancy", true, 1);
            var child = new GameObject("SecondPlayerTrigger");
            child.transform.SetParent(p.transform, false);
            var second = child.AddComponent<BoxCollider2D>(); second.isTrigger = true;
            second.size = Vector2.one * .1f;
            var body = p.Context.Sensors.Shape;
            int count = 0; zone.Launched += _ => count++;
            try
            {
                Check(zone.TryEnter(body) && count == 1, "occupancy first accepted");
                Check(!zone.TryEnter(second) && !zone.TryEnter(body) && count == 1,
                    "occupancy multiple colliders/repeated enter one accepted");
                zone.Exit(body);
                Check(!zone.TryEnter(body) && count == 1, "occupancy one exit retains other contact");
                zone.Exit(body); second.enabled = false;
                Check(zone.TryEnter(body) && count == 2, "occupancy disabled last collider pruned; next entry accepted");
                zone.enabled = false;
                Check(!zone.TryEnter(body), "occupancy disabled source rejects");
                zone.enabled = true;
                Check(zone.TryEnter(body) && count == 3, "occupancy enable starts new contact lifetime");
                await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
            }
            finally
            {
                if (child) child.SetActive(false);
                if (zone) zone.gameObject.SetActive(false);
                await Leave(p, p.GetComponent<WindwardFlagActor>().Session.SelfField);
            }
        }

        private static async UniTask MushroomOwners()
        {
            var p = await Enter(S3_PROBE_SCENE, S3_PROBE_CONFIG);
            var a = Mushroom(p, "owner-a", true, 1);
            var b = Mushroom(p, "owner-b", true, 1);
            var target = p.GetComponent<PlayerLaunchTarget2D>();
            try
            {
                Check(a.TryEnter(p.Context.Sensors.Shape), "owner A accepted");
                a.Configure("owner-a-next", true, 1, 33);
                await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                Check(Mathf.Abs(p.Context.ExternalMotion.SelfVelocity.y - 20) < .03f,
                    "accepted request frozen despite source reconfiguration");
                b.Configure("owner-b", true, 1, 15);
                Check(b.TryEnter(p.Context.Sensors.Shape), "owner B replacement accepted");
                a.gameObject.SetActive(false);
                await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                Check(target.IsLaunching && Mathf.Abs(p.Context.ExternalMotion.SelfVelocity.y - 15) < .03f,
                    "old source disable cannot clear replacement");
                b.gameObject.SetActive(false);
                await Wait(() => !target.IsLaunching, "current source disable releases launch");
                Keys(Key.D); await UniTask.Delay(180);
                Check(p.Context.Motor.Velocity.x > 1, "source cleanup releases horizontal input");
            }
            finally
            {
                Keys();
                if (a) a.gameObject.SetActive(false);
                if (b) b.gameObject.SetActive(false);
                await Leave(p, p.GetComponent<WindwardFlagActor>().Session.SelfField);
            }
        }

        private static async UniTask MushroomWindRefresh()
        {
            var p = await Enter(S3_PROBE_SCENE, S3_PROBE_CONFIG);
            var actor = p.GetComponent<WindwardFlagActor>();
            var session = actor.Session;
            var zone = Mushroom(p, "wind-refresh", true, 1);
            var target = p.GetComponent<PlayerLaunchTarget2D>();
            try
            {
                Keys(Key.Space); await UniTask.Delay(120);
                Keys(Key.J); await Wait(() => session.InAction, "air wave starts"); Keys();
                await Wait(() => !session.InAction && session.SelfField != null, "air wave completes");
                var original = session.SelfField;
                Check(original.Strong && !p.Context.JumpWindow.HasGroundSupport, "refresh starts with genuine airborne strong self wind");
                target.enabled = false;
                Check(!zone.TryEnter(p.Context.Sensors.Shape) && original.Strong, "rejected mushroom does not weaken self wind");
                target.enabled = true; zone.Exit(p.Context.Sensors.Shape);
                Check(zone.TryEnter(p.Context.Sensors.Shape), "mushroom accepted with strong self wind");
                Check(session.SelfField == original && original.IsAlive && !original.Strong && session.GeneratedCount == 1,
                    "Accepted callback weakens existing wind without replacement");
                float first = original.Remaining;
                await UniTask.Delay(100);
                float beforeSecond = original.Remaining;
                zone.Exit(p.Context.Sensors.Shape);
                Check(zone.TryEnter(p.Context.Sensors.Shape), "second mushroom accepted with weak self wind");
                Check(original.Remaining <= beforeSecond && beforeSecond < first,
                    "already weak wind lifetime is never restarted");
                Evidence.Add(FormattableString.Invariant($"OBS weak remaining initial={first:F5} beforeSecond={beforeSecond:F5} afterSecond={original.Remaining:F5}"));
                await Wait(() => !target.IsLaunching && session.CanWave, "mushroom restores flag availability after hold");
                Keys(Key.J); await Wait(() => session.InAction, "new wave accepted after mushroom"); Keys();
                await Wait(() => session.GeneratedCount == 2, "replacement generated by actual flag action");
                Check(!original.IsAlive && session.SelfField != original, "new wave expires old refreshed wind");
                await Wait(() => !session.InAction, "replacement wave complete");
                session.SelfField.Expire();
                await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                zone.Exit(p.Context.Sensors.Shape);
                Check(zone.TryEnter(p.Context.Sensors.Shape), "mushroom accepted with expired self wind");
                Check(session.GeneratedCount == 2, "expired field is not resurrected by mushroom");
            }
            finally
            {
                target.enabled = true; Keys();
                if (zone) zone.gameObject.SetActive(false);
                SaveShortTrace(p, "mushroom-wind-refresh");
                await Leave(p, session.SelfField);
            }
        }

        private static async UniTask MushroomPresentationLife()
        {
            var p = await Enter(S3_PROBE_SCENE, S3_PROBE_CONFIG);
            var zone = MushroomPrefab(p, true, 1);
            var view = zone.GetComponent<WindwardMushroomPresentation>();
            Game.Player.PlayerPauseRequest pause = null;
            try
            {
                Check(zone.TryEnter(p.Context.Sensors.Shape), "presentation lifecycle accepted");
                await Wait(() => view.SoundCount == 1, "real animation event starts audio");
                Check(view.ActiveSoundCount == 1, "owned sound is active");
                var audio = UnityEngine.Object.FindObjectsByType<AudioSource>()
                    .Single(s => s.clip == view.Sound);
                Evidence.Add("OBS actual audio playing=" + audio.isPlaying + " volume=" + audio.volume + " clip=" + audio.clip.name);
                Check(audio.isPlaying && Mathf.Approximately(audio.volume, .5f), "actual AudioSource plays original clip at half volume");
                EmberModuleCollector.Instance.TryGetModule<PlayerModule>(out var module);
                pause = module.Pause();
                float normalized = view.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).normalizedTime;
                await UniTask.Delay(120, ignoreTimeScale: true);
                Evidence.Add(FormattableString.Invariant($"OBS pause timeScale={Time.timeScale} viewPaused={view.AudioPaused} ownedCount={view.ActiveSoundCount} sourcePlaying={audio.isPlaying} animBefore={normalized:F7} animAfter={view.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).normalizedTime:F7}"));
                Check(view.AudioPaused && view.ActiveSoundCount == 1 && !audio.isPlaying &&
                    Mathf.Abs(view.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).normalizedTime - normalized) < .001f,
                    "formal pause freezes animation and pauses owned audio");
                pause.Dispose(); pause = null;
                await UniTask.Delay(40);
                Check(!view.AudioPaused && view.SoundCount == 1, "resume does not replay animation sound");
                Check(audio.isPlaying, "actual paused AudioSource resumes");
                var camera = p.gameObject.scene.GetRootGameObjects().SelectMany(g =>
                    g.GetComponentsInChildren<Unity.Cinemachine.CinemachineCamera>(true)).Single();
                Evidence.Add("OBS mushroom listener correction=" + camera.State.PositionCorrection);
                Check(Mathf.Abs(camera.State.PositionCorrection.y) > .00001f,
                    "CM3 listener consumes upward mushroom impulse");
                zone.gameObject.SetActive(false);
                Check(view.ActiveSoundCount == 0, "disable disposes owned sound");
                zone.gameObject.SetActive(true);
                await UniTask.Delay(100);
                Check(view.SoundCount == 1, "reenable without launch does not replay stale event");
                Check(zone.TryEnter(p.Context.Sensors.Shape), "new lifetime can accept");
                zone.gameObject.SetActive(false);
                await UniTask.Delay(80);
                Check(view.SoundCount == 1 && view.ActiveSoundCount == 0,
                    "disable before animation evaluation suppresses pending sound");
            }
            finally
            {
                pause?.Dispose();
                if (zone) zone.gameObject.SetActive(false);
                await Leave(p, p.GetComponent<WindwardFlagActor>().Session.SelfField);
            }
        }

        private static UniTask MushroomOriginalRoute() => MushroomOriginalRouteChain("");

        private static async UniTask MushroomOriginalRouteChain(string followup)
        {
            int previousRate = Application.targetFrameRate;
            if (followup == "rate30") Application.targetFrameRate = 30;
            var p = await Enter(MUSHROOM_ROUTE, MUSHROOM_ROUTE_CONFIG);
            double realStart = Time.realtimeSinceStartupAsDouble;
            int frameStart = Time.frameCount;
            var session = p.GetComponent<WindwardFlagActor>().Session;
            var zone = p.gameObject.scene.GetRootGameObjects()
                .Select(g => g.GetComponent<WindwardMushroom>()).Single(m => m != null);
            var view = zone.GetComponent<WindwardMushroomPresentation>();
            var trace = new List<string> { PROBE_HEADER };
            if (_mushroomTailCandidate) zone.ConfigureTail(MushroomLegacyTail);
            var target = p.GetComponent<PlayerLaunchTarget2D>();
            double start = p.Context.MotionTrace.Time;
            try
            {
                Check(Vector2.Distance(zone.transform.position, new Vector2(36, 27.75f)) < .001f,
                    "source mushroom world placement");
                // Grounded spawn is a local route test entry, not the original checkpoint.
                Keys(Key.D, Key.Space);
                await Wait(() => p.transform.position.x >= 35.65f, "approach mushroom from original left ledge");
                Keys();
                await Wait(() => view.AcceptedCount == 1, "source-size mushroom triggers on descent", 5);
                Keys(Key.D);
                double last = -1, deadline = Time.realtimeSinceStartupAsDouble + 6;
                while (!(p.Context.JumpWindow.HasGroundSupport && p.transform.position.x >= 42))
                {
                    if (Time.realtimeSinceStartupAsDouble > deadline)
                        throw new TimeoutException("original mushroom -> right ledge; position=" + p.transform.position);
                    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                    if (p.Context.MotionTrace.Time == last) continue;
                    last = p.Context.MotionTrace.Time; trace.Add(ProbeRow(p, target, start));
                    if (p.transform.position.x >= 42.5f) Keys();
                }
                Keys();
                Check(p.transform.position.x <= 44 && Mathf.Abs(p.Context.Sensors.Shape.bounds.min.y - 29.75f) < .15f,
                    "land on original right ledge x42..44 top29.75");
                Check(view.AcceptedCount == 1 && view.SoundCount == 1 && session.GeneratedCount == 0,
                    "route uses single mushroom, no substituted flag jump");
                Evidence.Add("OBS original room forest/75565365 local route completed; source grid333, start33.5 -> mushroom36 -> ledge42..44; not full room/level");
                if (followup == "jump" || followup == "wave")
                {
                    await Wait(() => p.CurrentStateId == "idle" && !p.Context.VerticalMotion.HasFlightPolicy,
                        "original ledge clears mushroom tail before next action");
                    Check(p.Capture("WindwardMushroomRoute") != null, "original ledge snapshot available");
                    float y = p.transform.position.y;
                    Keys(Key.Space);
                    await Wait(() => !p.Context.JumpWindow.HasGroundSupport &&
                        p.Context.ExternalMotion.SelfVelocity.y > 1, "fresh ordinary jump after source mushroom landing");
                    if (followup == "wave")
                    {
                        await UniTask.Delay(120);
                        Keys(Key.J);
                        await Wait(() => session.InAction, "air wave starts above original ledge");
                        Keys();
                        await Wait(() => session.GeneratedCount == 1 && !session.InAction, "air wave completes after route");
                        Check(session.SoundCount == 1 && session.SelfField != null && session.SelfField.IsAlive,
                            "route chain one flag sound and live own wind");
                    }
                    else
                    {
                        await UniTask.Delay(100); Keys();
                        await Wait(() => p.Context.JumpWindow.HasGroundSupport &&
                            p.CurrentStateId == "idle", "ordinary jump returns to original ledge");
                        Check(Mathf.Abs(p.transform.position.y - y) < .15f &&
                            !p.Context.VerticalMotion.HasFlightPolicy, "ordinary jump has no stale mushroom policy");
                    }
                    Check(view.AcceptedCount == 1 && view.SoundCount == 1,
                        "followup does not fabricate second mushroom trigger or audio");
                }
                Evidence.Add(FormattableString.Invariant($"OBS route followup={followup} targetFPS={Application.targetFrameRate} actualFPS={(Time.frameCount-frameStart)/(Time.realtimeSinceStartupAsDouble-realStart):F3} fixedDt={Time.fixedDeltaTime:F7}"));
            }
            finally
            {
                Keys(); SaveShortTrace(p, "mushroom-original-route" + followup);
                File.WriteAllLines("docs/implementation/evidence/" + RegressionTraceName("original-route" + followup) + ".tsv", trace);
                await Leave(p, session.SelfField);
                Application.targetFrameRate = previousRate;
            }
        }

        private static async UniTask MushroomInactive()
        {
            var p = await Enter(S3_PROBE_SCENE, S3_PROBE_CONFIG);
            var zone = Mushroom(p, "inactive", true, 1);
            var target = p.GetComponent<PlayerLaunchTarget2D>();
            int count = 0; zone.Launched += _ => count++;
            try
            {
                target.enabled = false;
                Check(!zone.TryEnter(p.Context.Sensors.Shape) && count == 0, "inactive target has no success presentation");
                target.enabled = true;
                Check(!zone.TryEnter(p.Context.Sensors.Shape) && count == 0,
                    "rejected occupancy does not fabricate another Enter");
                zone.Exit(p.Context.Sensors.Shape);
                Check(zone.TryEnter(p.Context.Sensors.Shape) && count == 1, "full exit/reentry after activation succeeds");
                await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
            }
            finally
            {
                target.enabled = true;
                if (zone) zone.gameObject.SetActive(false);
                await Leave(p, p.GetComponent<WindwardFlagActor>().Session.SelfField);
            }
        }
    }
}
