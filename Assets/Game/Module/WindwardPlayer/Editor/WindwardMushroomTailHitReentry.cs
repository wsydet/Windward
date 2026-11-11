using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Game.Entity;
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
        private const string P06_HIT_SCENE = "Assets/Game/Development/Windward/WindwardP06HitProbe.unity";
        private const string P06_HIT_SCHEME = "Assets/GameResource/Resources/Config/WindwardPlayer/WindwardP06HitCandidate.asset";
        private const string P06_HIT_CONFIG = "Assets/Game/Development/Windward/WindwardP06HitProbeConfig.asset";
        public static string PrepareP06HitProbe()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardMushroomTailHitReentry.PrepareP06HitProbe");

            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)
                throw new InvalidOperationException("Saved edit scene required");
            var reason = Ember.Core.Editor.EmberProjectSetup.GetTemplateSkillExecutionBlockReason("ember-platformer-tune-feel");
            if (reason != null) throw new InvalidOperationException(reason);
            var source = AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WAVE_TRAJECTORY_SCHEME));
            if (!File.Exists(P06_HIT_SCHEME))
            {
                var candidate = PlayerSchemeWorkflow.Copy(source, P06_HIT_SCHEME);
                PlayerSchemeOwnership.RequireWritable(candidate);
                Undo.RecordObject(candidate, "Independent P06 reaction probe");
                using var so = new SerializedObject(candidate);
                so.FindProperty("_reactions").FindPropertyRelative("_enabled").boolValue = true;
                so.ApplyModifiedProperties();
                PlayerSchemeWorkflow.Validate(candidate); PlayerSchemeWorkflow.Save(candidate);
            }
            var copied = AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(P06_HIT_SCHEME));
            PlayerSchemeWorkflow.Validate(copied);
            if (!File.Exists(P06_HIT_SCENE))
            {
                if (!AssetDatabase.CopyAsset(S3_PROBE_SCENE, P06_HIT_SCENE)) throw new IOException("Scene copy");
                string old = EditorSceneManager.GetActiveScene().path;
                try
                {
                    var scene = EditorSceneManager.OpenScene(P06_HIT_SCENE);
                    var go = new GameObject("P06ContactTrap");
                    go.transform.position = new Vector3(1000, 1000);
                    var box = go.AddComponent<BoxCollider2D>(); box.isTrigger = true; box.size = Vector2.one * 3; box.enabled = false;
                    var trap = go.AddComponent<EntityContactTrap>();
                    using var so = new SerializedObject(trap);
                    so.FindProperty("_stableId").stringValue = "p06-contact-trap";
                    so.FindProperty("_shape").objectReferenceValue = box;
                    so.FindProperty("_interval").floatValue = 10;
                    var payload = so.FindProperty("_payload");
                    payload.FindPropertyRelative("_damage").floatValue = 1;
                    payload.FindPropertyRelative("_stunSeconds").floatValue = .35f;
                    payload.FindPropertyRelative("_knockbackVelocity").vector2Value = new Vector2(4, 5);
                    so.ApplyModifiedProperties();
                    EditorSceneManager.SaveScene(scene);
                }
                finally { EditorSceneManager.OpenScene(old); }
            }
            if (!File.Exists(P06_HIT_CONFIG))
            {
                if (!AssetDatabase.CopyAsset(S3_PROBE_CONFIG, P06_HIT_CONFIG)) throw new IOException("Config copy");
                var config = AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(P06_HIT_CONFIG));
                using var so = new SerializedObject(config);
                so.FindProperty("_scene").stringValue = "WindwardP06HitProbe";
                so.ApplyModifiedProperties();
                AssetDatabase.SaveAssetIfDirty(config);
            }
            // Opening/closing editor scenes may unload assets that are not referenced by them.
            source = AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WAVE_TRAJECTORY_SCHEME));
            copied = AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(P06_HIT_SCHEME));
            var report = "closure=" + PlayerSchemeWorkflow.Configuration(copied).Count + "\n" +
                string.Join("\n", PlayerSchemeWorkflow.Compare(source, copied));
            File.WriteAllText("docs/implementation/evidence/p06-hit-candidate.txt", report);
            return report;
        }

        private static async UniTask MushroomTailHit(string mode)
        {
            var original = _feelComparisonScheme;
            _feelComparisonScheme = AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(mode == "damage-only" ? WAVE_TRAJECTORY_SCHEME : P06_HIT_SCHEME));
            PlayerController p;
            try { p = await Enter(P06_HIT_SCENE, P06_HIT_CONFIG); }
            catch { _feelComparisonScheme = original; throw; }
            double rt = Time.realtimeSinceStartupAsDouble; int frames = Time.frameCount;
            Evidence.Add("OBS hit frozen candidate=" + AssetDatabase.GetAssetPath(_feelComparisonScheme));
            var zone = Mushroom(p, "p06-hit", true, 1);
            var target = p.GetComponent<PlayerLaunchTarget2D>();
            var trap = p.gameObject.scene.GetRootGameObjects().Select(g => g.GetComponent<EntityContactTrap>()).Single(t => t != null);
            PlayerLaunchTailLease old = null;
            try
            {
                Check(zone.TryEnter(p.Context.Sensors.Shape), mode + " mushroom accepted");
                if (mode != "hold")
                {
                    await Wait(() => p.Context.VerticalMotion.LaunchTail?.IsActive == true, mode + " tail active");
                    old = p.Context.VerticalMotion.LaunchTail;
                }
                else await UniTask.Delay(60);
                float health = p.Context.Health.Current;
                trap.transform.position = p.transform.position;
                trap.Shape.enabled = true; Physics2D.SyncTransforms();
                await Wait(() => p.Context.Health.Current < health, mode + " real trap damages player");
                trap.Shape.enabled = false;
                Check(p.Context.Health.Current == health - 1, mode + " one damage");
                if (mode == "damage-only")
                {
                    Check(old.IsActive && p.CurrentStateId != "life.hit", "approved disabled reaction preserves active tail");
                }
                else
                {
                    await Wait(() => p.CurrentStateId == "life.hit", mode + " formal life.hit committed");
                    Check(!target.IsLaunching && !p.Context.VerticalMotion.HasFlightPolicy && (old == null || !old.IsActive),
                        mode + " reaction cancels hold/tail");
                    await UniTask.Delay(260);
                    Check(p.Context.VerticalMotion.LaunchTail == null, mode + " old expiry cannot resurrect tail");
                    await Wait(() => p.CurrentStateId != "life.hit", mode + " reaction finishes");
                }
                await Wait(() => p.Context.JumpWindow.HasGroundSupport && p.CurrentStateId == "idle" &&
                    !p.Context.VerticalMotion.HasFlightPolicy, mode + " stable landing");
                Check(p.Capture("WindwardP06HitProbe") != null, mode + " snapshot restored");
                Keys(Key.D); await Wait(() => p.Context.Motor.Velocity.x > 1, mode + " horizontal input recovered"); Keys();
                Evidence.Add("OBS " + mode + " actual contact damage=" + (health-p.Context.Health.Current) +
                    "; reaction-enabled=" + (mode != "damage-only") + "; no default scheme change" +
                    FormattableString.Invariant($"; targetFPS={Application.targetFrameRate} actualFPS={(Time.frameCount-frames)/(Time.realtimeSinceStartupAsDouble-rt):F3} fixedDt={Time.fixedDeltaTime:F7}"));
            }
            finally
            {
                trap.Shape.enabled = false; zone.gameObject.SetActive(false);
                SaveShortTrace(p, "p06-hit-" + mode);
                await Leave(p, p.GetComponent<WindwardFlagActor>().Session.SelfField);
                _feelComparisonScheme = original;
            }
        }

        private static async UniTask MushroomTailReentry(bool held)
        {
            _feelComparisonScheme = AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WAVE_TRAJECTORY_SCHEME));
            var p = await Enter(S3_PROBE_SCENE, S3_PROBE_CONFIG);
            double rt = Time.realtimeSinceStartupAsDouble; int frames = Time.frameCount;
            Evidence.Add("OBS reentry frozen candidate=" + AssetDatabase.GetAssetPath(_feelComparisonScheme));
            var zone = Mushroom(p, "p06-reentry", true, 1);
            var contacts = new List<ContactPoint2D>();
            PlayerExternalMotionLease updraft = null;
            BoxCollider2D roof = null;
            var rows = new List<string>{"time\tselfY\tworldY\tgravity\tlatched\theld\tstate"};
            try
            {
                Check(zone.TryEnter(p.Context.Sensors.Shape), "reentry accepted");
                await Wait(() => p.Context.VerticalMotion.LaunchTail?.IsActive == true &&
                    !p.Context.VerticalMotion.LaunchTail.SlowPermissionLatched, "latch genuinely released during fall");
                var old = p.Context.VerticalMotion.LaunchTail;
                Check(p.Context.ExternalMotion.SelfVelocity.y < -5, "first descent below band");
                roof = Obstacle(p, "ReentryDiagnosticRoof",
                    new Vector2(p.transform.position.x, p.Context.Sensors.Shape.bounds.max.y + .25f), new Vector2(20, .2f));
                Physics2D.SyncTransforms();
                // Contract diagnostic only: an explicit external vertical source causes physical
                // ceiling contact. Never writes player velocity, private policy or shared gravity.
                updraft = p.Context.ExternalMotion.Register(zone, new PlayerExternalMotionRequest(
                    "p06-diagnostic-updraft", PlayerExternalMotionMode.AddVelocity, Vector2.up * 40));
                Keys(held ? new[]{Key.Space} : Array.Empty<Key>());
                bool touched = false;
                double deadline = Time.realtimeSinceStartupAsDouble + 3;
                while (!touched)
                {
                    if (Time.realtimeSinceStartupAsDouble > deadline) throw new TimeoutException("reentry ceiling");
                    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                    p.Context.Motor.Body.GetContacts(contacts);
                    touched = contacts.Exists(c => c.normal.y < -.5f);
                }
                Check(old.IsActive && p.Context.VerticalMotion.LaunchTail == old &&
                    !old.SlowPermissionLatched, "ceiling preserves same unlatched tail");
                Check(Mathf.Abs(p.Context.ExternalMotion.SelfVelocity.y) <= 5, "physical contact reenters low-speed band");
                updraft.Dispose(); updraft = null;
                // Leave the collider for the next update to remove its blocked normal contribution.
                for (int i = 0; i < 4; i++)
                {
                    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                    float acceleration = -Physics2D.gravity.y * p.Context.Motor.Body.gravityScale;
                    rows.Add(FormattableString.Invariant($"{p.Context.MotionTrace.Time:F6}\t{p.Context.ExternalMotion.SelfVelocity.y:F6}\t{p.Context.Motor.Velocity.y:F6}\t{acceleration:F6}\t{old.SlowPermissionLatched}\t{p.Context.Input.JumpHeld}\t{p.CurrentStateId}"));
                    Check(old.IsActive && !old.SlowPermissionLatched, "reentry never relatches");
                    Check(p.Context.Input.JumpHeld == held, "fresh held/released input reaches tail");
                    Check(Mathf.Abs(acceleration - (held ? 60 : 120)) < .03f, "reentry acceleration follows current JumpHeld");
                    if (i == 0) roof.enabled = false;
                }
                Evidence.Add("OBS reentry held=" + held + " expectedAcceleration=" + (held?60:120) +
                    "; same lease; public AddVelocity+physical ceiling diagnostic, not Mountain wind/route" +
                    FormattableString.Invariant($"; targetFPS={Application.targetFrameRate} actualFPS={(Time.frameCount-frames)/(Time.realtimeSinceStartupAsDouble-rt):F3} fixedDt={Time.fixedDeltaTime:F7}"));
            }
            finally
            {
                Keys(); updraft?.Dispose(); if (roof) roof.enabled = false;
                File.WriteAllLines("docs/implementation/evidence/" + RegressionTraceName("p06-reentry-" + held) + ".tsv", rows);
                SaveShortTrace(p, "p06-reentry-" + held); zone.gameObject.SetActive(false);
                await Leave(p, p.GetComponent<WindwardFlagActor>().Session.SelfField);
            }
        }
    }
}
