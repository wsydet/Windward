using System;
using System.IO;
using System.Linq;
using Ember.Camera;
using Game.Entity;
using Game.Player;
using Game.Player.Editor;
using Game.SceneFlow;
using Game.WindwardPlayer;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game.WindwardFlow.Editor
{
    public static class WindwardS4Setup
    {
        public const string ROOT = "Assets/Game/Development/Windward/S4";
        [InitializeOnLoadMethod]
        private static void ObserveAcceptanceEnd()
        {
            EditorApplication.playModeStateChanged -= RestoreAcceptanceEditor;
            EditorApplication.playModeStateChanged += RestoreAcceptanceEditor;
        }
        private static void RestoreAcceptanceEditor(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.EnteredEditMode || !SessionState.GetBool("WindwardS4.OwnedPlay", false)) return;
            SessionState.SetBool("WindwardS4.OwnedPlay", false);
            PlayerDevelopmentEnvironment.UseWhitebox = SessionState.GetBool("WindwardS4.PreviousWhitebox", false);
            string previous = SessionState.GetString("WindwardS4.PreviousScene", "");
            if (!string.IsNullOrEmpty(previous) && !EditorSceneManager.GetActiveScene().isDirty)
                EditorSceneManager.OpenScene(previous);
        }
        [Serializable] private sealed class PreviousReport { public string result, storageRoot; public string[] checks; }
        public static string LaunchReviewDelta(bool presentationOnly = false)
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.LaunchReviewDelta");
 SessionState.SetBool("Windward.ReviewPresentationOnly", presentationOnly); return Launch(null, reviewDelta: true); }
        public static string LaunchS6Menu() {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.LaunchS6Menu");
 SessionState.SetBool("WindwardS6.Remaining", false); SessionState.SetBool("WindwardS6.Tail", false); return Launch(null, s6Menu: true); }
        public static string LaunchS6MenuTail(string failedReport)
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.LaunchS6MenuTail");

            var prior = JsonUtility.FromJson<PreviousReport>(File.ReadAllText(failedReport));
            string allowed = Path.GetFullPath("Library/WindwardS4") + Path.DirectorySeparatorChar;
            if (prior.result != "FAILED" || !Path.GetFullPath(prior.storageRoot).StartsWith(allowed, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Retained failed isolated report required.");
            string copy = Path.Combine(allowed, "s6-tail-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"));
            Directory.CreateDirectory(copy);
            foreach (string file in Directory.GetFiles(prior.storageRoot, "*", SearchOption.AllDirectories))
            {
                string target = Path.Combine(copy, Path.GetRelativePath(prior.storageRoot, file));
                Directory.CreateDirectory(Path.GetDirectoryName(target)); File.Copy(file, target, false);
            }
            SessionState.SetBool("WindwardS6.Remaining", prior.checks.Contains("new run atomically resets only current run progress and statistics"));
            SessionState.SetBool("WindwardS6.Tail", true); return Launch(copy, s6Menu: true);
        }
        public static string LaunchAcceptance() { global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.LaunchAcceptance"); return Launch(null); }
        public static string LaunchS6Ending() {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.LaunchS6Ending");
 SessionState.SetBool("WindwardS6.EndingViewOnly", false); return Launch(null, s6Ending: true); }
        public static string LaunchS6EndingView(string passedReport, bool visualTail = false, bool manual = false)
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.LaunchS6EndingView");

            var prior = JsonUtility.FromJson<PreviousReport>(File.ReadAllText(passedReport));
            string allowed = Path.GetFullPath("Library/WindwardS4") + Path.DirectorySeparatorChar;
            if (prior.result != "PASSED" || !Path.GetFullPath(prior.storageRoot).StartsWith(allowed, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Passed isolated ending report required.");
            string copy = Path.Combine(allowed, "ending-view-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"));
            Directory.CreateDirectory(copy);
            foreach (string file in Directory.GetFiles(prior.storageRoot, "*", SearchOption.AllDirectories))
            {
                string target = Path.Combine(copy, Path.GetRelativePath(prior.storageRoot, file));
                Directory.CreateDirectory(Path.GetDirectoryName(target)); File.Copy(file, target, false);
            }
            SessionState.SetBool("WindwardS6.EndingViewOnly", true);
            SessionState.SetBool("WindwardS6.EndingViewTail", visualTail);
            SessionState.SetBool("WindwardS6.EndingManual", manual);
            return Launch(copy, manual: manual, s6Ending: !manual);
        }
        public static string LaunchStickerPickup() { global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.LaunchStickerPickup"); return Launch(null, stickerPickup: true); }
        public static string LaunchStickerResume(string report) { global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.LaunchStickerResume"); return LaunchResume(report, stickerPickup: true, allowVerifiedPickupSave: true); }
        public static string LaunchCurtainAcceptance() { global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.LaunchCurtainAcceptance"); return Launch(null, curtain: true); }
        public static string LaunchManual()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.LaunchManual");

            SessionState.SetBool("WindwardS6.EndingManual", false);
            if (!File.Exists(ROOT + "/WindwardS4Boot.unity")) throw new InvalidOperationException("Existing Boot required.");
            return Launch(null, manual: true);
        }
        public static string LaunchProductProgress() { global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.LaunchProductProgress"); return Launch(null, productProgress: true); }
        public static string LaunchCombinationDeath(bool whitebox = false)
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.LaunchCombinationDeath");
 SessionState.SetBool("WindwardS4.CombinationWhitebox", whitebox); return Launch(null, combinationDeath: true); }
        public static string LaunchFormalEntries() { global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.LaunchFormalEntries"); return Launch(null, formalEntries: true); }
        public static string LaunchRoomPresentation()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.LaunchRoomPresentation");
 SessionState.SetBool("WindwardS4.ConfinerOnly",false);return Launch(null, roomPresentation: true); }
        public static string LaunchConfinerTravel()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.LaunchConfinerTravel");
 SessionState.SetBool("WindwardS4.ConfinerOnly",true);return Launch(null, roomPresentation: true); }
        public static string LaunchLifePresentation() { global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.LaunchLifePresentation"); return Launch(null, false, true); }
        public static string LaunchLifecycle() { global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.LaunchLifecycle"); return Launch(null, lifecycle: true); }
        public static string LaunchWorldPolicy() { global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.LaunchWorldPolicy"); return Launch(null, worldPolicy: true); }
        public static string LaunchSafePlatforms()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.LaunchSafePlatforms");
 SessionState.SetBool("WindwardS4.SafeOnlyCrossroad", false); return Launch(null, safePlatforms: true); }
        public static string LaunchSafeCrossroad()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.LaunchSafeCrossroad");
 SessionState.SetBool("WindwardS4.SafeOnlyCrossroad", true); return Launch(null, safePlatforms: true); }
        public static string LaunchOriginalCheckpoints()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.LaunchOriginalCheckpoints");

            foreach (string name in WindwardS4OriginalSetup.Names)
                if (AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardS4OriginalSetup.ROOT + "/" + name + "Level.asset")) == null)
                    throw new InvalidOperationException("Original checkpoint candidates not prepared.");
            return Launch(null, true);
        }
        public static string LaunchResume(string passedReport, bool productProgress = false, bool stickerPickup = false, bool allowVerifiedPickupSave = false)
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.LaunchResume");

            string evidence = Path.GetFullPath("docs/implementation/evidence") + Path.DirectorySeparatorChar;
            if (!Path.GetFullPath(passedReport).StartsWith(evidence, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Expected a project evidence report.");
            var prior = JsonUtility.FromJson<PreviousReport>(File.ReadAllText(passedReport));
            string parent = Path.GetFullPath("Library/WindwardS4") + Path.DirectorySeparatorChar;
            bool verifiedPickupSave = allowVerifiedPickupSave && stickerPickup && prior.result == "FAILED" &&
                prior.checks != null && prior.checks.Contains("single-slot read contains exactly one correct item after retry");
            if (prior.result != "PASSED" && !verifiedPickupSave || string.IsNullOrEmpty(prior.storageRoot) ||
                !Path.GetFullPath(prior.storageRoot).StartsWith(parent, StringComparison.OrdinalIgnoreCase) || !Directory.Exists(prior.storageRoot))
                throw new InvalidOperationException("Resume requires a passed run's existing isolated storage.");
            return Launch(prior.storageRoot, productProgress: productProgress, stickerPickup: stickerPickup);
        }
        public static string LaunchS5Presentation(bool forestOnly = false, bool tail = false) { global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.LaunchS5Presentation"); return Launch(null, s5Presentation: !forestOnly, forestPickups: forestOnly, presentationTail: tail); }
        public static string LaunchWorldSticker(bool manual = false) { global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.LaunchWorldSticker"); return Launch(null, manual: manual, worldSticker: true); }
        public static string LaunchFlagEditor() { global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.LaunchFlagEditor"); return Launch(null, flagEditor: true); }
        public static string LaunchFlagEditorTail(string failedReport)
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.LaunchFlagEditorTail");

            string evidence = Path.GetFullPath("docs/implementation/evidence") + Path.DirectorySeparatorChar;
            if (!Path.GetFullPath(failedReport).StartsWith(evidence, StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Project report required.");
            var prior = JsonUtility.FromJson<PreviousReport>(File.ReadAllText(failedReport));
            string parent = Path.GetFullPath("Library/WindwardS4") + Path.DirectorySeparatorChar;
            if (prior.result != "FAILED" || prior.checks == null || !prior.checks.Contains("duplicate confirm and failed save never double consume or roll back committed placement") ||
                string.IsNullOrEmpty(prior.storageRoot) || !Path.GetFullPath(prior.storageRoot).StartsWith(parent, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Requires the retained failed-save boundary evidence.");
            string copy = Path.Combine(parent, "s5-flag-tail-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N").Substring(0,6));
            Directory.CreateDirectory(copy);
            foreach (string file in Directory.GetFiles(prior.storageRoot, "*", SearchOption.AllDirectories))
            {
                string target = Path.Combine(copy, Path.GetRelativePath(prior.storageRoot, file));
                Directory.CreateDirectory(Path.GetDirectoryName(target)); File.Copy(file, target, false);
            }
            return Launch(copy, flagEditor: true);
        }

        private static string Launch(string resumeRoot, bool originalCheckpoints = false, bool lifePresentation = false, bool lifecycle = false, bool worldPolicy = false, bool safePlatforms = false, bool formalEntries = false, bool roomPresentation = false, bool productProgress = false, bool combinationDeath = false, bool manual = false, bool curtain = false, bool stickerPickup = false, bool flagEditor = false, bool s5Presentation = false, bool forestPickups = false, bool presentationTail = false, bool worldSticker = false, bool reviewDelta = false, bool s6Menu = false, bool s6Ending = false)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)
                throw new InvalidOperationException("Saved edit scene required.");
            string boot = ROOT + "/WindwardS4Boot.unity";
            var a = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(ROOT + "/LevelA.asset"));
            var b = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(ROOT + "/LevelB.asset"));
            if (a == null || b == null || a.Next != b) throw new InvalidOperationException("S4 levels not ready.");
            string previous = EditorSceneManager.GetActiveScene().path;
            if (!File.Exists(boot))
            {
                if (!AssetDatabase.CopyAsset("Assets/Game/Scenes/FrameworkScene.unity", boot)) throw new IOException("Boot copy failed.");
                var scene = EditorSceneManager.OpenScene(boot);
                a = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(ROOT + "/LevelA.asset"));
                b = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(ROOT + "/LevelB.asset"));
                var runner = new GameObject("WindwardS4Acceptance").AddComponent<WindwardS4AcceptanceRunner>();
                Set(runner, "_levelA", a); Set(runner, "_levelB", b); EditorSceneManager.SaveScene(scene);
            }
            else EditorSceneManager.OpenScene(boot);
            if (UnityEngine.Object.FindObjectsByType<WindwardS4AcceptanceRunner>().Length != 1)
                throw new InvalidOperationException("Dedicated Boot must own exactly one runner.");
            string run = DateTime.Now.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N").Substring(0, 6);
            string root = resumeRoot ?? Path.GetFullPath("Library/WindwardS4/" + run);
            string report = Path.GetFullPath("docs/implementation/evidence/" + (s6Menu ? "s6-menu-" : reviewDelta ? "review-delta-" : worldSticker ? (manual ? "s5-manual-" : "s5-world-presentation-") : s5Presentation ? "s5-presentation-" : forestPickups ? "s5-forest-pickups-" : flagEditor ? "s5-flag-editor-" : stickerPickup ? "s5-pickup-" : curtain ? "s4-curtain-" : manual ? "s4-keyboard-manual-" : combinationDeath ? "s4-combination-death-" : productProgress ? "s4-product-progress-" : roomPresentation ? "s4-room-presentation-" : formalEntries ? "s4-formal-entries-" : safePlatforms ? "s4-safe-platforms-" : worldPolicy ? "s4-world-policy-" : lifecycle ? "s4-lifecycle-" : lifePresentation ? "s4-life-" : originalCheckpoints ? "s4-original-checkpoints-" : resumeRoot == null ? "s4-business-" : "s4-relaunch-") + run + ".json");
            Directory.CreateDirectory(root);
            if (s6Ending) report = Path.Combine(Path.GetDirectoryName(report), "s6-ending-" + run + ".json");
            SessionState.SetBool("WindwardS6.Ending", s6Ending);
            SessionState.SetBool("WindwardS6.Menu", s6Menu);
            SessionState.SetBool("Windward.ReviewDelta", reviewDelta);
            SessionState.SetBool("WindwardS5.WorldSticker", worldSticker);
            SessionState.SetBool("WindwardS5.PresentationTail", presentationTail);
            SessionState.SetBool("WindwardS5.Presentation", s5Presentation);
            SessionState.SetBool("WindwardS5.ForestPickups", forestPickups);
            SessionState.SetBool("WindwardS5.Pickup", stickerPickup);
            SessionState.SetBool("WindwardS5.FlagEditor", flagEditor);
            SessionState.SetBool("WindwardS4.Curtain", curtain);
            SessionState.SetBool("WindwardS4.Manual", manual);
            SessionState.SetBool("WindwardS4.ResumeOnly", resumeRoot != null);
            SessionState.SetBool("WindwardS4.OriginalCheckpoints", originalCheckpoints);
            SessionState.SetBool("WindwardS4.LifePresentation", lifePresentation);
            SessionState.SetBool("WindwardS4.Lifecycle", lifecycle);
            SessionState.SetBool("WindwardS4.WorldPolicy", worldPolicy);
            SessionState.SetBool("WindwardS4.SafePlatforms", safePlatforms);
            SessionState.SetBool("WindwardS4.FormalEntries", formalEntries);
            SessionState.SetBool("WindwardS4.RoomPresentation", roomPresentation);
            SessionState.SetBool("WindwardS4.ProductProgress", productProgress);
            SessionState.SetBool("WindwardS4.CombinationDeath", combinationDeath);
            SessionState.SetString("WindwardS4.Root", root); SessionState.SetString("WindwardS4.Report", report);
            SessionState.SetString("WindwardS4.PreviousScene", previous);
            SessionState.SetBool("WindwardS4.PreviousWhitebox", PlayerDevelopmentEnvironment.UseWhitebox);
            SessionState.SetBool("WindwardS4.OwnedPlay", true);
            PlayerDevelopmentEnvironment.UseWhitebox = false;
            EditorApplication.isPlaying = true; return report;
        }
        private const string SOURCE = "Assets/Game/Development/Windward/Carriers/";
        public static void Set(UnityEngine.Object target, string field, object value)
        {
            using var data = new SerializedObject(target);
            var p = data.FindProperty(field) ?? throw new InvalidOperationException("Missing serialized field: " + field);
            if (value is string s) p.stringValue = s;
            else if (value is bool b) p.boolValue = b;
            else if (value is int i) p.intValue = i;
            else if (value is float f) p.floatValue = f;
            else if (value is Vector2 v) p.vector2Value = v;
            else if (value is UnityEngine.Object[] array)
            { p.arraySize = array.Length; for (int n = 0; n < array.Length; n++) p.GetArrayElementAtIndex(n).objectReferenceValue = array[n]; }
            else p.objectReferenceValue = value as UnityEngine.Object;
            data.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(target);
        }
        public static string Create()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.Create");

            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)
                throw new InvalidOperationException("Saved edit scene required.");
            if (!Ember.Core.Editor.EmberProjectSetup.IsTemplateActive("platformer-2d")) throw new InvalidOperationException("Template identity mismatch.");
            if (Directory.Exists(ROOT)) throw new InvalidOperationException("S4 assets already exist; preserve them.");
            Directory.CreateDirectory(ROOT); AssetDatabase.Refresh();
            var scheme = PlayerSchemeWorkflow.Copy(AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(
                "Assets/GameResource/Resources/Config/WindwardPlayer/WindwardWaveTrajectoryCandidate.asset")), ROOT + "/WindwardS4Scheme.asset");
            Set(scheme, "_life._enabled", true); Set(scheme, "_life._death", (int)PlayerDeathMode.Custom);
            Set(scheme, "_life._customDeathHandler", "windward-death"); PlayerSchemeWorkflow.Save(scheme);
            string previous = EditorSceneManager.GetActiveScene().path;
            try
            {
                Build("A", "WindwardMantisPresentation", scheme);
                Build("B", "WindwardCloudPresentation", scheme);
                var a = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(ROOT + "/LevelA.asset"));
                Set(a, "_next", AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(ROOT + "/LevelB.asset"))); AssetDatabase.SaveAssetIfDirty(a);
            }
            finally { EditorSceneManager.OpenScene(previous); }
            return "Created independent S4 A/B, copied scheme via workflow; original sources unchanged.";
        }
        private static void Build(string id, string source, PlayerScheme scheme)
        {
            string scenePath = ROOT + "/WindwardS4" + id + ".unity";
            if (!File.Exists(scenePath) && !AssetDatabase.CopyAsset(SOURCE + source + ".unity", scenePath)) throw new IOException("Scene copy failed.");
            var scene = EditorSceneManager.OpenScene(scenePath);
            // Scene changes may unload unused asset instances. Reacquire persisted references.
            scheme = AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(ROOT + "/WindwardS4Scheme.asset"));
            PlayerSchemeWorkflow.Validate(scheme);
            var all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).Select(t => t.gameObject).ToArray();
            if (all.Any(g => g.GetComponent<WindwardLife>() != null)) throw new InvalidOperationException("Scene already wired; inspect before resuming.");
            var player = all.Select(g => g.GetComponent<PlayerController>()).Single(p => p != null);
            var scope = all.Select(g => g.GetComponent<GameSceneScope>()).Single(p => p != null);
            var world = scope.gameObject.AddComponent<WorldResetScope2D>();
            var recovery = player.gameObject.AddComponent<PlayerCheckpointRecovery>();
            Set(recovery, "_world", world); Set(recovery, "_entryCheckpointId", "s4-" + id + "-entry");
            var tracker = player.gameObject.AddComponent<PlayerRegionTracker2D>();
            var life = player.gameObject.AddComponent<WindwardLife>();
            Set(life, "_carriers", all.Select(g => g.GetComponent<WindwardCarrierPresentation>()).Where(p => p != null).Cast<UnityEngine.Object>().ToArray());
            var project = scope.gameObject.AddComponent<WindwardSceneParticipant>();
            Set(project, "_life", life); Set(project, "_world", world);
            using (var data = new SerializedObject(scope))
            {
                var list = data.FindProperty("_participants"); int index = list.arraySize; list.arraySize++;
                list.GetArrayElementAtIndex(index).objectReferenceValue = project; data.ApplyModifiedPropertiesWithoutUndo();
            }
            foreach (var registration in all.Select(g => g.GetComponent<EmberCameraRegistration>()).Where(c => c != null))
                Set(registration, "_cameraKey", "windward-s4-" + id);
            EntityRegion2D Region(string name, Vector2 center, Vector2 size, WindwardRegionKind kind, int priority)
            {
                var go = new GameObject(name); go.transform.position = center;
                var box = go.AddComponent<BoxCollider2D>(); box.isTrigger = true; box.size = size;
                var region = go.AddComponent<EntityRegion2D>(); Set(region, "_regionId", name); Set(region, "_area", box); Set(region, "_priority", priority);
                Set(go.AddComponent<WindwardRegion>(), "_kind", (int)kind); return region;
            }
            var challenge = Region("s4-" + id + "-challenge", Vector2.zero, new Vector2(2000, 2000), WindwardRegionKind.Challenge, 0);
            // 独立业务白盒安全台，不把任何原相机房间判为安全区。
            var safe = Region("s4-" + id + "-safe", new Vector2(-500, 3), new Vector2(10, 12), WindwardRegionKind.Safe, 10);
            Set(tracker, "_regions", new UnityEngine.Object[] { challenge, safe });
            var floor = new GameObject("S4SafeFloor"); floor.transform.position = new Vector2(-500, -.5f);
            floor.AddComponent<BoxCollider2D>().size = new Vector2(12, 1);
            floor.layer = LayerMask.NameToLayer("Default");
            var cp = new GameObject("S4SafeCheckpoint"); cp.transform.position = new Vector2(-500, 3);
            var cpBox = cp.AddComponent<BoxCollider2D>(); cpBox.isTrigger = true; cpBox.size = new Vector2(4, 8);
            var checkpoint = cp.AddComponent<WindwardCheckpoint>(); Set(checkpoint, "_checkpointId", "s4-" + id + "-safe"); Set(checkpoint, "_recoveryPosition", new Vector2(-500, 3));
            var trapObject = new GameObject("S4DiagnosticTrap"); trapObject.transform.position = new Vector2(-600, 0);
            var trapBox = trapObject.AddComponent<BoxCollider2D>(); trapBox.isTrigger = true; trapBox.size = new Vector2(4, 4);
            var trap = trapObject.AddComponent<EntityContactTrap>(); Set(trap, "_shape", trapBox); Set(trap, "_stableId", "s4-" + id + "-hazard");
            Set(trap, "_payload._damage", 10000f); Set(trap, "_payload._stunSeconds", 0f);
            var exit = new GameObject("S4BusinessExit"); exit.transform.position = new Vector2(-510, 3);
            var exitBox = exit.AddComponent<BoxCollider2D>(); exitBox.isTrigger = true; exitBox.size = new Vector2(2, 6); exit.AddComponent<WindwardExit>();
            var config = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(SOURCE + source + "Config.asset")));
            PlayerSchemeConversion.SelectScheme(config, scheme, false); Set(config, "_scene", "WindwardS4" + id);
            AssetDatabase.CreateAsset(config, ROOT + "/Config" + id + ".asset");
            var level = ScriptableObject.CreateInstance<WindwardLevel>(); Set(level, "_levelId", "windward-s4-" + id); Set(level, "_scenePath", scenePath);
            Set(level, "_entrySpawnId", "s4-" + id + "-entry"); Set(level, "_playerConfig", config);
            AssetDatabase.CreateAsset(level, ROOT + "/Level" + id + ".asset");
            EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
        }
        public static string ResumeUnwired()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4Setup.ResumeUnwired");

            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)
                throw new InvalidOperationException("Saved edit scene required.");
            var previous = EditorSceneManager.GetActiveScene().path;
            try
            {
                foreach (var id in new[] { "A", "B" })
                {
                    if (File.Exists(ROOT + "/Level" + id + ".asset") || File.Exists(ROOT + "/Config" + id + ".asset"))
                        throw new InvalidOperationException("Existing configured level requires explicit inspection.");
                    Build(id, id == "A" ? "WindwardMantisPresentation" : "WindwardCloudPresentation", null);
                }
                var a = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(ROOT + "/LevelA.asset"));
                Set(a, "_next", AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(ROOT + "/LevelB.asset")));
                AssetDatabase.SaveAssets(); return "S4 A/B created and linked.";
            }
            finally { EditorSceneManager.OpenScene(previous); }
        }
    }
}
