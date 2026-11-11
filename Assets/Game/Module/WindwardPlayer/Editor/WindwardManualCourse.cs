using System;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Game.Player;
using Game.Player.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        public const string MANUAL_COURSE_SCENE = "Assets/Game/Development/Windward/WindwardManualCourse.unity";
        public const string MANUAL_COURSE_CONFIG = "Assets/Game/Development/Windward/WindwardManualCourseConfig.asset";

        // Separate from automated geometry fixtures: changing this course cannot change old test obstacles.
        public static string PrepareManualCourse()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardManualCourse.PrepareManualCourse");

            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)
                throw new InvalidOperationException("Saved edit scene required.");
            string reason = Ember.Core.Editor.EmberProjectSetup.GetTemplateSkillExecutionBlockReason("ember-platformer-tune-feel");
            if (!string.IsNullOrEmpty(reason)) throw new InvalidOperationException(reason);
            bool pristineCopy = File.Exists(MANUAL_COURSE_SCENE) &&
                File.ReadAllBytes(MANUAL_COURSE_SCENE).SequenceEqual(File.ReadAllBytes(WindwardFlagPreparation.SCENE));
            if (File.Exists(MANUAL_COURSE_CONFIG) || (File.Exists(MANUAL_COURSE_SCENE) && !pristineCopy))
                throw new InvalidOperationException("Preserve existing manual course; do not overwrite.");
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/GameResource/Player/Windward/S2/WindWhite.png"));
            if (sprite == null) throw new InvalidOperationException("Existing whitebox sprite missing.");
            string previous = EditorSceneManager.GetActiveScene().path;
            if (!pristineCopy && !AssetDatabase.CopyAsset(WindwardFlagPreparation.SCENE, MANUAL_COURSE_SCENE))
                throw new IOException("Cannot copy Windward course.");
            try
            {
                var scene = EditorSceneManager.OpenScene(MANUAL_COURSE_SCENE);
                var surfaces = scene.GetRootGameObjects().Where(g => g.name.StartsWith("WhiteboxSurface")).ToArray();
                var sample = surfaces.First();
                int layer = sample.layer;
                foreach (var surface in surfaces) UnityEngine.Object.DestroyImmediate(surface);
                void Platform(string name, float x, float top, float width, float height, Color color)
                {
                    var obj = new GameObject(name) { layer = layer };
                    obj.transform.position = new Vector3(x, top - height * .5f, 0);
                    obj.AddComponent<BoxCollider2D>().size = new Vector2(width, height);
                    var renderer = obj.AddComponent<SpriteRenderer>();
                    renderer.sprite = sprite; renderer.drawMode = SpriteDrawMode.Sliced;
                    renderer.size = new Vector2(width, height); renderer.color = color;
                }
                var ground = new Color(.35f, .47f, .55f);
                var landing = new Color(.38f, .60f, .45f);
                var wall = new Color(.65f, .48f, .38f);
                Platform("Manual_Runway_80m", 0, 0, 80, 1, ground);
                Platform("Manual_RecoveryFloor", 0, -6, 160, 2, ground);
                foreach (int side in new[] { -1, 1 })
                {
                    Platform("Manual_WindLanding_" + side, side * 48, -2, 16, 1, landing);
                    Platform("Manual_StairLow_" + side, side * 57, 0, 2, 6, landing);
                    Platform("Manual_StairHigh_" + side, side * 59, 2, 2, 8, landing);
                    Platform("Manual_Wall_" + side, side * 63, 5, 6, 11, wall);
                    Platform("Manual_OuterLanding_" + side, side * 70, 2, 8, 8, landing);
                    Platform("Manual_OuterStep_" + side, side * 76, -2, 4, 4, landing);
                    Platform("Manual_Boundary_" + side, side * 80, 14, 1, 22, wall);
                    // Recovery steps under the runway ends allow return after a missed landing.
                    Platform("Manual_ReturnStep_" + side, side * 38, -3, 4, 3, landing);
                }
                EditorSceneManager.MarkSceneDirty(scene);
                if (!EditorSceneManager.SaveScene(scene)) throw new IOException("Course save failed.");
                if (!AssetDatabase.CopyAsset(WindwardFlagPreparation.CONFIG, MANUAL_COURSE_CONFIG))
                    throw new IOException("Course config copy failed.");
                var config = AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(MANUAL_COURSE_CONFIG));
                PlayerSchemeConversion.SelectScheme(config, AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WAVE_TRAJECTORY_SCHEME)), false);
                config.Configure(config.Graph, new Vector2(-8, 1));
                using (var serialized = new SerializedObject(config))
                {
                    serialized.FindProperty("_scene").stringValue = "WindwardManualCourse";
                    serialized.ApplyModifiedPropertiesWithoutUndo();
                }
                EditorUtility.SetDirty(config); AssetDatabase.SaveAssetIfDirty(config);
                return "Created independent 160m manual course, 80m runway, mirrored wind landings/stairs/walls; existing fixtures preserved.";
            }
            finally { EditorSceneManager.OpenScene(previous); }
        }

        [MenuItem("Windward/Acceptance/S2 Original Prologue Keyboard Manual")]
        public static void LaunchOriginalPrologueKeyboard()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardManualCourse.LaunchOriginalPrologueKeyboard");

            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Finish current trial first.");
            SessionState.SetBool("Windward.S2.ManualOriginalRoute", true);
            LaunchWaveTrajectoryKeyboard();
        }

        private static async UniTask VerifyManualCourse()
        {
            var player = await Enter(MANUAL_COURSE_SCENE, MANUAL_COURSE_CONFIG);
            var scene = player.gameObject.scene;
            Check(scene.GetRootGameObjects().Count(g => g.GetComponent<PlayerController>()) == 1, "large course has one player");
            Check(player.GetComponent<WindwardFlagActor>().Session.Tuning.Trajectory.Enabled, "large course uses accepted wave trajectory");
            await HoldKeys(2.5f, Key.D);
            Check(player.transform.position.x > 15 && player.Context.JumpWindow.HasGroundSupport, "continuous long right runway");
            await HoldKeys(.6f, Key.D, Key.Space);
            await Wait(() => player.Context.JumpWindow.HasGroundSupport, "large course ordinary landing");
            await HoldKeys(4.5f, Key.A);
            Check(player.transform.position.x < -15 && player.Context.JumpWindow.HasGroundSupport, "continuous long left runway");
            var camera = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Unity.Cinemachine.CinemachineCamera>(true)).Single();
            Check(camera.Follow == player.transform && Mathf.Approximately(camera.Lens.OrthographicSize, 11.25f),
                "large course preserves restored camera and owner");
            await Leave(player, player.GetComponent<WindwardFlagActor>().Session.SelfField);
        }
    }
}
