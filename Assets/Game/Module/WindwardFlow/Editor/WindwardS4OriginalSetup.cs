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
    /// <summary>仅复制既有原房间候选，消费已解析的原检查点数据。</summary>
    public static class WindwardS4OriginalSetup
    {
        public const string ROOT = WindwardS4Setup.ROOT + "/OriginalCheckpoints";
        [Serializable] private sealed class Plan { public Point[] checkpoints; }
        [Serializable] private sealed class Point
        { public string checkpointId; public Vector3 recoveryPosition; public bool activeInHierarchy, scriptEnabled; public Box[] triggerBoxes; }
        [Serializable] private sealed class Box { public Vector2 worldCenter; public BoundsData worldAabb; public bool activeInHierarchy, enabled, isTrigger; }
        [Serializable] private sealed class BoundsData { public Vector2 min, max; }
        public static readonly string[] Names = { "Rest", "StickerBehind", "AboveMantis", "Crossroad" };
        private static readonly string[] Rooms = { "572031565", "754588450", "1490415776", "1658144489" };
        private static readonly string[] Sources = { "WindwardSecretRest", "WindwardCollapseRoomforest_754588450", "Carriers/WindwardAboveMantis", "WindwardCrossroadCompleteGeometry" };
        private static void Set(UnityEngine.Object target, string field, object value) => WindwardS4Setup.Set(target, field, value);
        public static string Prepare()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4OriginalSetup.Prepare");

            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)
                throw new InvalidOperationException("Saved edit scene required.");
            if (Directory.Exists(ROOT)) throw new InvalidOperationException("Original checkpoint candidates already exist; inspect instead of overwriting.");
            var plan = JsonUtility.FromJson<Plan>(File.ReadAllText("Migration/Mountain/s4-flow-source-plan.json"));
            var points = Rooms.Select(id => plan.checkpoints.Single(p => p.checkpointId.StartsWith("forest/" + id + "/", StringComparison.Ordinal))).ToArray();
            foreach (var p in points)
                if (!p.activeInHierarchy || !p.scriptEnabled || p.triggerBoxes.Length != 1 ||
                    !p.triggerBoxes[0].enabled || !p.triggerBoxes[0].activeInHierarchy || !p.triggerBoxes[0].isTrigger)
                    throw new InvalidOperationException("Unexpected source checkpoint configuration.");
            string previous = EditorSceneManager.GetActiveScene().path;
            AssetDatabase.CreateFolder(WindwardS4Setup.ROOT, "OriginalCheckpoints");
            try
            {
                for (int i = 0; i < Names.Length; i++)
                {
                    string source = "Assets/Game/Development/Windward/" + Sources[i];
                    string scenePath = ROOT + "/" + Names[i] + ".unity";
                    if (!AssetDatabase.CopyAsset(source + ".unity", scenePath)) throw new IOException("Source scene copy failed.");
                    var scene = EditorSceneManager.OpenScene(scenePath);
                    var all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).Select(t => t.gameObject).ToArray();
                    var player = all.Select(g => g.GetComponent<PlayerController>()).Single(p => p != null);
                    var scope = all.Select(g => g.GetComponent<GameSceneScope>()).Single(p => p != null);
                    var world = scope.gameObject.AddComponent<WorldResetScope2D>();
                    var recovery = player.gameObject.AddComponent<PlayerCheckpointRecovery>();
                    Set(recovery, "_world", world); Set(recovery, "_entryCheckpointId", "original-" + Names[i] + "-entry");
                    var tracker = player.gameObject.AddComponent<PlayerRegionTracker2D>();
                    var life = player.gameObject.AddComponent<WindwardLife>();
                    Set(life, "_carriers", all.Select(g => g.GetComponent<WindwardCarrierPresentation>()).Where(c => c != null).Cast<UnityEngine.Object>().ToArray());
                    var participant = scope.gameObject.AddComponent<WindwardSceneParticipant>();
                    Set(participant, "_life", life); Set(participant, "_world", world);
                    using (var so = new SerializedObject(scope))
                    {
                        var list = so.FindProperty("_participants"); int index = list.arraySize++;
                        list.GetArrayElementAtIndex(index).objectReferenceValue = participant; so.ApplyModifiedPropertiesWithoutUndo();
                    }
                    foreach (var camera in all.Select(g => g.GetComponent<EmberCameraRegistration>()).Where(c => c != null))
                        Set(camera, "_cameraKey", "windward-original-" + Names[i]);
                    var area = new GameObject("ExplicitDiagnosticChallenge").AddComponent<BoxCollider2D>();
                    area.size = new Vector2(2000, 2000); area.isTrigger = true;
                    var region = area.gameObject.AddComponent<EntityRegion2D>();
                    Set(region, "_regionId", "original-" + Names[i]); Set(region, "_area", area);
                    Set(area.gameObject.AddComponent<WindwardRegion>(), "_kind", (int)WindwardRegionKind.Challenge);
                    Set(tracker, "_regions", new UnityEngine.Object[] { region });
                    var point = points[i]; var box = point.triggerBoxes[0];
                    var go = new GameObject("SourceCheckpoint"); go.transform.position = point.recoveryPosition;
                    var collider = go.AddComponent<BoxCollider2D>(); collider.isTrigger = true;
                    collider.offset = box.worldCenter - (Vector2)point.recoveryPosition;
                    collider.size = box.worldAabb.max - box.worldAabb.min;
                    var checkpoint = go.AddComponent<WindwardCheckpoint>(); Set(checkpoint, "_checkpointId", point.checkpointId);
                    Set(checkpoint, "_recoveryPosition", (Vector2)point.recoveryPosition);
                    var trapBox = new GameObject("OriginalCheckpointDiagnosticTrap").AddComponent<BoxCollider2D>();
                    trapBox.transform.position = new Vector2(-600, 0); trapBox.size = new Vector2(4, 4); trapBox.isTrigger = true;
                    var trap = trapBox.gameObject.AddComponent<EntityContactTrap>(); Set(trap, "_shape", trapBox);
                    Set(trap, "_stableId", "original-trap-" + Names[i]); Set(trap, "_payload._damage", 10000f); Set(trap, "_payload._stunSeconds", 0f);
                    var config = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(source + "Config.asset")));
                    PlayerSchemeConversion.SelectScheme(config, AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardS4Setup.ROOT + "/WindwardS4Scheme.asset")), false);
                    Set(config, "_scene", Names[i]); AssetDatabase.CreateAsset(config, ROOT + "/" + Names[i] + "Config.asset");
                    var level = ScriptableObject.CreateInstance<WindwardLevel>(); Set(level, "_levelId", "original-" + Names[i]);
                    Set(level, "_scenePath", scenePath); Set(level, "_playerConfig", config); Set(level, "_entrySpawnId", "original-" + Names[i] + "-entry");
                    AssetDatabase.CreateAsset(level, ROOT + "/" + Names[i] + "Level.asset");
                    EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
                }
            }
            finally { EditorSceneManager.OpenScene(previous); }
            return "Four independent checkpoint candidates wired from migration data; source origins and trigger bounds preserved.";
        }
    }
}
