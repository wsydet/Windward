using System;
using System.IO;
using System.Linq;
using Ember.Core.Fsm;
using Game.Player;
using Game.Player.Editor;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game.WindwardFlow.Editor
{
    public static class WindwardS4LifeSetup
    {
        public const string ROOT = WindwardS4Setup.ROOT + "/Life";
        public static string InstallCandidate()
        {
            foreach (var skill in new[] { "ember-platformer-add-state", "ember-platformer-replace-animation" })
            {
                string block = Ember.Core.Editor.EmberProjectSetup.GetTemplateSkillExecutionBlockReason(skill);
                if (!string.IsNullOrEmpty(block)) throw new InvalidOperationException(block);
            }
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty || Directory.Exists(ROOT))
                throw new InvalidOperationException("需要干净编辑现场与不存在的Life目标；禁止覆盖部分创建结果。");
            AssetDatabase.CreateFolder(WindwardS4Setup.ROOT, "Life");
            var source = AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardS4Setup.ROOT + "/WindwardS4Scheme.asset"));
            var scheme = PlayerSchemeStructureWorkflow.CopyIndependent(source, ROOT + "/Scheme.asset", ROOT + "/Graph.asset", ROOT + "/Player.controller");
            Undo.RecordObjects(new UnityEngine.Object[] { scheme, scheme.Graph, scheme.Animation }, "S4死亡复生独立候选");
            var route = ScriptableObject.CreateInstance<WindwardLifeEntryDefinition>(); route.name = "WindwardLifeEntry";
            var rebirth = ScriptableObject.CreateInstance<WindwardRebirthDefinition>(); rebirth.name = "WindwardRebirth";
            AssetDatabase.AddObjectToAsset(route, scheme.Graph); AssetDatabase.AddObjectToAsset(rebirth, scheme.Graph);
            var nodes = scheme.Graph.Nodes.Select(n => n.Id == scheme.Graph.EntryId
                ? new EmberFsmNode(n.Id, n.DisplayName, n.Definition, n.ParentId, "windward-life-entry", n.Bindings.ToArray()) : n).ToList();
            nodes.Add(new EmberFsmNode("windward-life-entry", "复活入口", route, scheme.Graph.EntryId, null,
                new EmberFsmTargetBinding("normal", "basic-drive"), new EmberFsmTargetBinding("rebirth", "windward-rebirth")));
            nodes.Add(new EmberFsmNode("windward-rebirth", "复生控制阶段", rebirth, scheme.Graph.EntryId, null,
                new EmberFsmTargetBinding("return", "basic-drive")));
            scheme.Graph.Configure(scheme.Graph.EntryId, nodes.ToArray());
            var idle = source.Animation.Slots.Single(s => s.NodeId == "idle").Clip;
            var death = MakeClip("Death", "death 1", 0, true, idle);
            var recovery = MakeClip("Rebirth", "rebirth", WindwardRebirthState.HiddenSeconds, false, idle);
            var controller = (AnimatorController)scheme.Animation.Controller;
            using (var data = new SerializedObject(scheme.Animation))
            {
                var slots = data.FindProperty("_slots");
                for (int i = 0; i < slots.arraySize; i++)
                    if (slots.GetArrayElementAtIndex(i).FindPropertyRelative("_nodeId").stringValue == "life.dead")
                        slots.GetArrayElementAtIndex(i).FindPropertyRelative("_clip").objectReferenceValue = death;
                AddSlot(slots, controller, "windward-life-entry", idle);
                AddSlot(slots, controller, "windward-rebirth", recovery);
                data.ApplyModifiedProperties();
            }
            // 仅该独立候选开启已有效果容器；复生拥有的physical伤害保护不写入Timed存档。
            WindwardS4Setup.Set(scheme, "_enableEffects", true);
            EditorUtility.SetDirty(scheme.Graph); EditorUtility.SetDirty(scheme.Animation);
            AssetDatabase.SaveAssetIfDirty(scheme.Graph); AssetDatabase.SaveAssetIfDirty(controller);
            PlayerSchemeWorkflow.Validate(scheme); PlayerSchemeWorkflow.Save(scheme);
            CopySound("死亡音效 1.mp3", "Death.mp3"); CopySound("重生音效_缩混.mp3", "Rebirth.mp3");
            return "独立死亡复生候选已创建并校验；尚未应用至ConfigA。";
        }
        public static string ApplyToA()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("仅编辑模式应用。");
            var scheme = AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(ROOT + "/Scheme.asset"));
            PlayerSchemeWorkflow.Validate(scheme);
            var config = AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardS4Setup.ROOT + "/ConfigA.asset"));
            PlayerSchemeConversion.SelectScheme(config, scheme); AssetDatabase.SaveAssetIfDirty(config);
            return "仅S4 ConfigA采用独立复生候选；B与四个原检查点配置保持既有方案。";
        }
        private static void CopySound(string source, string target)
        {
            string path = "Assets/GameResource/Resources/Audio/WindwardPlayer/" + target;
            if (File.Exists(path)) throw new IOException("声音目标已存在，禁止覆盖：" + path);
            File.Copy(Path.Combine(@"C:\Users\wuyu\My\Mountain\Assets\Audio", source), path);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        }
        private static AnimationClip MakeClip(string name, string sheet, float delay, bool hide, AnimationClip alignment)
        {
            var sprites = AssetDatabase.LoadAllAssetsAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/GameResource/Player/Windward/Sheets/" + sheet + ".png"))
                .OfType<Sprite>().OrderBy(s => s.name, StringComparer.Ordinal).ToArray();
            if (sprites.Length < 8) throw new InvalidOperationException("原版8帧素材缺失：" + sheet);
            var clip = new AnimationClip { name = "Windward" + name, frameRate = 60 };
            var keys = new System.Collections.Generic.List<ObjectReferenceKeyframe>();
            if (delay > 0) keys.Add(new ObjectReferenceKeyframe { time = 0, value = null });
            for (int i = 0; i < 8; i++) keys.Add(new ObjectReferenceKeyframe { time = delay + i / 15f, value = sprites[i] });
            if (hide) keys.Add(new ObjectReferenceKeyframe { time = 8 / 15f, value = null });
            AnimationUtility.SetObjectReferenceCurve(clip, EditorCurveBinding.PPtrCurve("Sprite", typeof(SpriteRenderer), "m_Sprite"), keys.ToArray());
            foreach (var binding in AnimationUtility.GetCurveBindings(alignment))
                AnimationUtility.SetEditorCurve(clip, binding, AnimationUtility.GetEditorCurve(alignment, binding));
            var settings = AnimationUtility.GetAnimationClipSettings(clip); settings.loopTime = false;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            AssetDatabase.CreateAsset(clip, ROOT + "/" + name + ".anim"); return clip;
        }
        private static void AddSlot(SerializedProperty slots, AnimatorController controller, string id, AnimationClip clip)
        {
            var key = UnityEngine.Object.Instantiate(clip); key.name = id + "-key";
            AssetDatabase.CreateAsset(key, ROOT + "/" + id + "-key.anim");
            controller.layers[0].stateMachine.AddState(id).motion = key;
            var slot = slots.GetArrayElementAtIndex(slots.arraySize++);
            slot.FindPropertyRelative("_nodeId").stringValue = id;
            slot.FindPropertyRelative("_state").stringValue = "Base Layer." + id;
            slot.FindPropertyRelative("_key").objectReferenceValue = key;
            slot.FindPropertyRelative("_clip").objectReferenceValue = clip;
            slot.FindPropertyRelative("_movingRecoveryClip").objectReferenceValue = null;
            slot.FindPropertyRelative("_speed").floatValue = 1;
            slot.FindPropertyRelative("_blendSeconds").floatValue = 0;
        }
    }
}
