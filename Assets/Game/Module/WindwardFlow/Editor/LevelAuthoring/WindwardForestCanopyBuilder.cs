using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.WindwardFlow.Editor
{
    /// <summary>Copies the passed candidate into a new six-room workspace; source scenes stay immutable.</summary>
    public static partial class WindwardForestCanopyBuilder
    {
        public const string Root = "Assets/Game/Development/Windward/LevelAuthoring/ForestCanopy20261029";
        public const string Evidence = "docs/implementation/evidence/stage2-forest-canopy-20261029";
        private static readonly string[] Names = { "FirstStep", "BrokenRoad", "JumpMushroom", "MushroomForest", "StandOnMantis", "BounceOtherWay" };
        private static readonly string[] Ids = { "wwr-forest-0af5b60b7abb823f", "wwr-forest-c91a320f94ea770a", "wwr-forest-ddcf6fc698203d14", "wwr-forest-9ce2e49aa8757c03", "wwr-forest-7553d1e6c32e272b", "wwr-forest-2df1548254742f3d" };
        private static readonly string[] Blocks = { "forest/1820702166/", "forest/828152402/" };
        private static readonly string[][] Extras = {
            new[] { "forest/950470810/wind-machine-7338410049439587099", "forest/1137387767/collapsing-platform-3726028958213126783", "forest/1434667926/danger-9159914072777334422" },
            new[] { "forest/578296993/collapsing-platform-2576857570966069325", "forest/334394813/directional-mushroom-9037270167134032688", "forest/449786399/directional-mushroom-4205716329157744143", "forest/97697300/danger-9159914072777334422", "forest/300427867/danger-9159914072777334422", "forest/416021160/danger-9159914072777334422", "forest/444947562/danger-9159914072777334422", "forest/863955857/danger-9159914072777334422", "forest/1126994787/danger-9159914072777334422" }
        };
        private static IEnumerable<T> Components<T>(Scene scene) where T : Component => WindwardLevelAuthoringAdapter.Components<T>(scene);
        private static void Text(UnityEngine.Object target, string field, string value)
        { using var so = new SerializedObject(target); so.FindProperty(field).stringValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
        private static void Reference(UnityEngine.Object target, string field, UnityEngine.Object value)
        { using var so = new SerializedObject(target); so.FindProperty(field).objectReferenceValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
        private static bool Belongs(string name, int index) => name.StartsWith(Blocks[index], StringComparison.Ordinal) || Extras[index].Contains(name);
        private static void RequireIdle()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorUtility.scriptCompilationFailed) throw new InvalidOperationException("Compiled idle editor required.");
            for (int i = 0; i < SceneManager.sceneCount; i++) if (SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("Preserve unsaved scenes.");
            string reason = Ember.Core.Editor.EmberProjectSetup.GetTemplateSkillExecutionBlockReason("ember-level-add-mechanism");
            if (reason != null) throw new InvalidOperationException(reason);
        }
        public static string CreateContent()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardForestCanopyBuilder.CreateContent");

            RequireIdle();
            if (AssetDatabase.IsValidFolder(Root)) throw new InvalidOperationException("Candidate exists; do not overwrite.");
            var source = SceneManager.GetSceneByPath("Assets/Game/Levels/Windward/forest.unity"); bool opened = !source.IsValid() || !source.isLoaded;
            var active = SceneManager.GetActiveScene(); if (opened) source = EditorSceneManager.OpenScene("Assets/Game/Levels/Windward/forest.unity", OpenSceneMode.Additive);
            try
            {
                var roots = source.GetRootGameObjects();
                foreach (string name in Extras.SelectMany(x => x)) if (roots.Count(r => r.name == name) != 1) throw new InvalidOperationException("Source root not unique: " + name);
                if (roots.Any(r => Belongs(r.name, 0) && Belongs(r.name, 1))) throw new InvalidOperationException("Duplicated source ownership.");
                AssetDatabase.CreateFolder(Path.GetDirectoryName(Root).Replace('\\', '/'), Path.GetFileName(Root));
                var mapping = new List<object>(); var checkpointMoves = new List<object>();
                for (int index = 0; index < Names.Length; index++)
                {
                    string path = Root + "/" + Names[index] + "_Content.unity";
                    string from = index < 4 ? WindwardForestBranchBuilder.Root + "/" + Names[index] + "_Content.unity" : source.path;
                    if (!AssetDatabase.CopyAsset(from, path)) throw new IOException("Content copy failed: " + path);
                    WindwardRoomDefinition room;
                    if (index < 4) room = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardForestBranchBuilder.Root + "/" + Names[index] + ".asset")));
                    else
                    {
                        var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                        try
                        {
                            SceneManager.SetActiveScene(scene);
                            foreach (var root in scene.GetRootGameObjects()) if (!Belongs(root.name, index - 4)) UnityEngine.Object.DestroyImmediate(root);
                            var triggerSource = Components<WindwardRoomCameraTrigger>(source).Single(t => t.SourceId.StartsWith(Blocks[index - 4], StringComparison.Ordinal) && t.isActiveAndEnabled);
                            var content = new GameObject("WindwardRoomContent").AddComponent<WindwardRoomContent>(); content.roomId = Ids[index];
                            var camera = UnityEngine.Object.Instantiate(triggerSource.Registration.gameObject); camera.name = triggerSource.Registration.name;
                            SceneManager.MoveGameObjectToScene(camera, scene); camera.transform.SetParent(content.transform, true);
                            var trigger = UnityEngine.Object.Instantiate(triggerSource.gameObject); trigger.name = triggerSource.name;
                            SceneManager.MoveGameObjectToScene(trigger, scene); trigger.transform.SetParent(content.transform, true);
                            content.cameraTrigger = trigger.GetComponent<WindwardRoomCameraTrigger>();
                            Reference(content.cameraTrigger, "_owner", null); Reference(content.cameraTrigger, "_registration", camera.GetComponent<Ember.Camera.EmberCameraRegistration>());
                            room = ScriptableObject.CreateInstance<WindwardRoomDefinition>();
                            Text(room, "_roomId", Ids[index]); Text(room, "_sourceSceneGuid", AssetDatabase.AssetPathToGUID(source.path));
                            Text(room, "_sourceCameraKey", triggerSource.Registration.CameraKey); Text(room, "_legacyLevelId", "forest");
                            Text(room, "_authoringTitle", index == 4 ? "螳螂承载 · Stand on Mantis" : "反向弹射 · Bounce the other way");
                            Text(room, "_validationStatus", "独立内容制作中；接口与正式运行待验，未评级");
                            Text(room, "_challengeEvidence", index == 4 ? "原螳螂载具/表现与风响应、原2格塌陷平台、完整危险区、秘密墙及检查点保持；未评级。" : "原左右方向蘑菇、3格塌陷平台、6完整危险区、秘密墙及检查点保持；未评级。");
                            var checkpoints = Components<WindwardCheckpoint>(scene).ToArray();
                            foreach (var cp in checkpoints)
                            {
                                var before = cp.RecoveryPosition; var after = new Vector2(before.x, index == 4 ? 61.66f : 58.66f);
                                using var cs = new SerializedObject(cp); cs.FindProperty("_recoveryPosition").vector2Value = after; cs.ApplyModifiedPropertiesWithoutUndo();
                                checkpointMoves.Add(new { cp.CheckpointId, before = new[] { before.x, before.y }, after = new[] { after.x, after.y }, triggerMoved = false });
                            }
                            using (var so = new SerializedObject(room))
                            {
                                so.FindProperty("_connectionBoundary").rectValue = index == 4 ? new Rect(51, 43.75f, 40, 23) : new Rect(91, 54.75f, 40, 23);
                                var ports = so.FindProperty("_ports"); ports.arraySize = 12; int i = 0;
                                foreach (WindwardRoomSide side in Enum.GetValues(typeof(WindwardRoomSide))) for (int slot = 0; slot < 3; slot++)
                                { var p = ports.GetArrayElementAtIndex(i++); p.FindPropertyRelative("side").enumValueIndex = (int)side; p.FindPropertyRelative("slot").intValue = slot; p.FindPropertyRelative("enabled").boolValue = false; p.FindPropertyRelative("entrance").boolValue = p.FindPropertyRelative("exit").boolValue = true; p.FindPropertyRelative("triggerSize").vector2Value = new Vector2(1, 4); }
                                var ids = so.FindProperty("_checkpointIds"); ids.arraySize = checkpoints.Length; for (i = 0; i < checkpoints.Length; i++) ids.GetArrayElementAtIndex(i).stringValue = checkpoints[i].CheckpointId;
                                so.ApplyModifiedPropertiesWithoutUndo();
                            }
                            EditorSceneManager.SaveScene(scene);
                            mapping.Add(new { room.RoomId, path, source = from, roots = scene.GetRootGameObjects().Where(r => r.GetComponent<WindwardRoomContent>() == null).Select(r => r.name).ToArray(), camera = triggerSource.SourceId });
                        }
                        finally { EditorSceneManager.CloseScene(scene, true); }
                    }
                    room.name = Names[index]; Text(room, "_contentScenePath", path); Text(room, "_contentSceneGuid", AssetDatabase.AssetPathToGUID(path)); Reference(room, "_contentScene", AssetDatabase.LoadAssetAtPath<SceneAsset>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path)));
                    room.Validate(); AssetDatabase.CreateAsset(room, Root + "/" + Names[index] + ".asset");
                }
                if (!AssetDatabase.CopyAsset(WindwardForestBranchBuilder.Root + "/ForestBranchHost.unity", Root + "/ForestCanopyHost.unity")) throw new IOException("Host copy failed.");
                File.WriteAllText(Evidence + "/content-created.json", Newtonsoft.Json.JsonConvert.SerializeObject(new { mapping, checkpointMoves, status = "Independent contents created; new seam layout pending, not run" }, Newtonsoft.Json.Formatting.Indented));
                return Root;
            }
            finally { if (opened) EditorSceneManager.CloseScene(source, true); if (active.IsValid() && active.isLoaded) SceneManager.SetActiveScene(active); }
        }
    }
}
