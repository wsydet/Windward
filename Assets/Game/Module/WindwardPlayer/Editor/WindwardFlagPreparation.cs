using System;
using System.IO;
using System.Linq;
using Ember.Core.Editor;
using Ember.Core.Fsm;
using Game.Player;
using Game.Player.Editor;
using Game.WindwardWind;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    /// <summary>只创建项目 S2 候选；保留 S1 方案、原图、控制器和白盒。</summary>
    public static class WindwardFlagPreparation
    {
        #region 内部参数
        private const string ROOT = "Assets/GameResource/Player/Windward/S2";
        private const string AUDIO = "Assets/GameResource/Resources/Audio/WindwardPlayer/FlagWave.mp3";
        public const string SCHEME = "Assets/GameResource/Resources/Config/WindwardPlayer/WindwardFlagScheme.asset";
        public const string SCENE = "Assets/Game/Development/Windward/WindwardFlagWhitebox.unity";
        public const string CONFIG = "Assets/Game/Development/Windward/WindwardFlagWhiteboxConfig.asset";
        #endregion
        // --------------------------------------------------------
        #region 内部方法
        private static void Reference(UnityEngine.Object target, string name, UnityEngine.Object value)
        {
            using var so = new SerializedObject(target);
            so.FindProperty(name).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        private static AnimationClip Clip(string name, string sheet, int count, float[] times)
        {
            var frames = AssetDatabase.LoadAllAssetsAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/GameResource/Player/Windward/Sheets/" + sheet + ".png"))
                .OfType<Sprite>().OrderBy(s => s.rect.x).Take(count).ToArray();
            if (frames.Length != count) throw new InvalidOperationException("挥旗切片缺失。");
            var clip = new AnimationClip { name = name, frameRate = 60 };
            AnimationUtility.SetObjectReferenceCurve(clip,
                new EditorCurveBinding { path = "Sprite", type = typeof(SpriteRenderer), propertyName = "m_Sprite" },
                frames.Select((sprite, i) => new ObjectReferenceKeyframe { time = times[i], value = sprite }).ToArray());
            // 与 idle 首格帽子像素锚点对齐：新图身体右移10像素，画布宽增10、高增4。
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("Sprite", typeof(Transform), "m_LocalPosition.x"),
                AnimationCurve.Constant(0, .45f, -.9f));
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("Sprite", typeof(Transform), "m_LocalPosition.y"),
                AnimationCurve.Constant(0, .45f, .625f));
            var settings = AnimationUtility.GetAnimationClipSettings(clip); settings.loopTime = false;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            AssetDatabase.CreateAsset(clip, ROOT + "/" + name + ".anim"); return clip;
        }
        private static void CopyBaselineAnchors(PlayerAnimationProfile profile)
        {
            using var so = new SerializedObject(profile);
            var slots = so.FindProperty("_slots");
            for (int i = 0; i < slots.arraySize; i++)
            {
                var reference = slots.GetArrayElementAtIndex(i).FindPropertyRelative("_clip");
                var path = AssetDatabase.GetAssetPath(reference.objectReferenceValue);
                if (!path.Contains("/Animations/Windward")) continue;
                var destination = ROOT + "/" + Path.GetFileName(path);
                if (AssetDatabase.LoadAssetAtPath<AnimationClip>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(destination)) == null && !AssetDatabase.CopyAsset(path, destination))
                    throw new IOException("无法独立复制基础动画：" + path);
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(destination));
                foreach (var axis in new[] { "x", "y", "z" })
                    AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("Sprite", typeof(Transform), "m_LocalPosition." + axis),
                        AnimationCurve.Constant(0, clip.length, axis == "x" ? -.4f : axis == "y" ? .425f : 0));
                EditorUtility.SetDirty(clip);
                reference.objectReferenceValue = clip;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        private static void AddSlot(PlayerAnimationProfile profile, AnimatorController controller, string id, AnimationClip clip)
        {
            var key = UnityEngine.Object.Instantiate(clip); key.name = id + "-key";
            AssetDatabase.CreateAsset(key, ROOT + "/" + id + "-key.anim");
            string stateName = id.Replace('.', '-');
            controller.layers[0].stateMachine.AddState(stateName).motion = key;
            using var so = new SerializedObject(profile);
            var slots = so.FindProperty("_slots"); int index = slots.arraySize++;
            var slot = slots.GetArrayElementAtIndex(index);
            slot.FindPropertyRelative("_nodeId").stringValue = id;
            slot.FindPropertyRelative("_state").stringValue = "Base Layer." + stateName;
            slot.FindPropertyRelative("_key").objectReferenceValue = key;
            slot.FindPropertyRelative("_clip").objectReferenceValue = clip;
            slot.FindPropertyRelative("_speed").floatValue = 1;
            slot.FindPropertyRelative("_blendSeconds").floatValue = 0;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        #endregion
        // --------------------------------------------------------
        #region 外部方法
        public static string UpgradeLifeAndCamera()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardFlagPreparation.UpgradeLifeAndCamera");

            string reason = EmberProjectSetup.GetTemplateSkillExecutionBlockReason("ember-platformer-add-state");
            if (!string.IsNullOrEmpty(reason)) throw new InvalidOperationException(reason);
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)
                throw new InvalidOperationException("要求编辑模式且当前场景已保存。");
            var scheme = AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(SCHEME));
            var graph = scheme.Graph;
            if (!graph.Nodes.Any(n => n.Id == "life.dead"))
            {
                var hit = ScriptableObject.CreateInstance<PlayerHitStateDefinition>(); hit.name = "WindwardHit";
                var death = ScriptableObject.CreateInstance<PlayerDeathStateDefinition>(); death.name = "WindwardDeath";
                var life = ScriptableObject.CreateInstance<PlayerLifeLocomotionStateDefinition>(); life.name = "WindwardLifeTransitions";
                AssetDatabase.AddObjectToAsset(hit, graph); AssetDatabase.AddObjectToAsset(death, graph);
                AssetDatabase.AddObjectToAsset(life, graph);
                var root = graph.Nodes.First(n => n.Id == graph.EntryId);
                using (var rootSo = new SerializedObject(root.Definition))
                {
                    rootSo.FindProperty("_enableLife").boolValue = true; rootSo.ApplyModifiedPropertiesWithoutUndo();
                }
                Reference(graph.Nodes.First(n => n.Definition is WindwardLocomotionDefinition).Definition, "_lifeDefinition", life);
                graph.Configure(graph.EntryId, graph.Nodes.Select(n => n.Id == graph.EntryId || n.Definition is WindwardLocomotionDefinition
                    ? new EmberFsmNode(n.Id, n.DisplayName, n.Definition, n.ParentId, n.DefaultChildId,
                        n.Bindings.Concat(new[] { new EmberFsmTargetBinding("life-hit", "life.hit"), new EmberFsmTargetBinding("life-death", "life.dead") }).ToArray()) : n)
                    .Concat(new[] {
                        new EmberFsmNode("life.hit", "受击（未启用）", hit, graph.EntryId, null, new EmberFsmTargetBinding("ground", "ground"), new EmberFsmTargetBinding("fall", "fall")),
                        new EmberFsmNode("life.dead", "死亡等待恢复", death, graph.EntryId) }).ToArray());
                var idle = scheme.Animation.Slots.First(s => s.NodeId == "idle").Clip;
                AddSlot(scheme.Animation, (AnimatorController)scheme.Animation.Controller, "life.hit", idle);
                AddSlot(scheme.Animation, (AnimatorController)scheme.Animation.Controller, "life.dead", idle);
            }
            // 补齐旧编译版本可能已写入的部分结构，保留节点和子资产身份。
            var sessionRoot = graph.Nodes.First(n => n.Id == graph.EntryId);
            using (var rootSo = new SerializedObject(sessionRoot.Definition))
            {
                rootSo.FindProperty("_enableLife").boolValue = true; rootSo.ApplyModifiedPropertiesWithoutUndo();
            }
            var lifeDefinition = AssetDatabase.LoadAllAssetsAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(AssetDatabase.GetAssetPath(graph))).OfType<PlayerLifeLocomotionStateDefinition>().FirstOrDefault();
            if (lifeDefinition == null)
            {
                lifeDefinition = ScriptableObject.CreateInstance<PlayerLifeLocomotionStateDefinition>();
                lifeDefinition.name = "WindwardLifeTransitions"; AssetDatabase.AddObjectToAsset(lifeDefinition, graph);
            }
            var locomotionNode = graph.Nodes.First(n => n.Definition is WindwardLocomotionDefinition);
            Reference(locomotionNode.Definition, "_lifeDefinition", lifeDefinition);
            graph.Configure(graph.EntryId, graph.Nodes.Select(n => n.Id == locomotionNode.Id && !n.Bindings.Any(b => b.Slot == "life-death")
                ? new EmberFsmNode(n.Id, n.DisplayName, n.Definition, n.ParentId, n.DefaultChildId,
                    n.Bindings.Concat(new[] { new EmberFsmTargetBinding("life-hit", "life.hit"), new EmberFsmTargetBinding("life-death", "life.dead") }).ToArray()) : n).ToArray());
            var animator = (AnimatorController)scheme.Animation.Controller;
            using (var animationSo = new SerializedObject(scheme.Animation))
            {
                var slots = animationSo.FindProperty("_slots");
                for (int i = 0; i < slots.arraySize; i++)
                {
                    var slot = slots.GetArrayElementAtIndex(i);
                    var id = slot.FindPropertyRelative("_nodeId").stringValue;
                    if (id != "life.hit" && id != "life.dead") continue;
                    var key = (AnimationClip)slot.FindPropertyRelative("_key").objectReferenceValue;
                    var state = animator.layers[0].stateMachine.states.FirstOrDefault(s => s.state.motion == key).state;
                    if (state == null) state = animator.layers[0].stateMachine.AddState(id.Replace('.', '-'));
                    state.name = id.Replace('.', '-'); state.motion = key;
                    slot.FindPropertyRelative("_state").stringValue = "Base Layer." + state.name;
                }
                animationSo.ApplyModifiedPropertiesWithoutUndo();
            }
            EditorUtility.SetDirty(animator);
            using (var so = new SerializedObject(scheme))
            {
                so.FindProperty("_life").FindPropertyRelative("_enabled").boolValue = true;
                so.FindProperty("_reactions").FindPropertyRelative("_invulnerability").boolValue = false;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            EditorUtility.SetDirty(graph); AssetDatabase.SaveAssets();
            PlayerSchemeWorkflow.Validate(scheme); PlayerSchemeWorkflow.Save(scheme);
            string previous = EditorSceneManager.GetActiveScene().path;
            var scene = EditorSceneManager.OpenScene(SCENE);
            var camera = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Unity.Cinemachine.CinemachineCamera>(true)).Single();
            var listener = camera.GetComponent<Unity.Cinemachine.CinemachineImpulseListener>();
            if (listener == null) listener = camera.gameObject.AddComponent<Unity.Cinemachine.CinemachineImpulseListener>();
            listener.ChannelMask = 1; listener.Gain = 1; listener.Use2DDistance = true; listener.UseCameraSpace = false;
            listener.ReactionSettings = default;
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); EditorSceneManager.OpenScene(previous);
            return "S2 life nodes and CM3 listener configured; death/hit use explicit idle placeholder pending S4 presentation.";
        }
        public static string Prepare()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardFlagPreparation.Prepare");

            foreach (string skill in new[] { "ember-platformer-add-state", "ember-platformer-replace-animation" })
            {
                string reason = EmberProjectSetup.GetTemplateSkillExecutionBlockReason(skill);
                if (!string.IsNullOrEmpty(reason)) throw new InvalidOperationException(reason);
            }
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)
                throw new InvalidOperationException("准备要求编辑模式且当前场景已保存。");
            if (File.Exists(SCHEME) || File.Exists(SCENE) || Directory.Exists(ROOT))
                throw new InvalidOperationException("S2 产物已存在，保留现场，请使用针对性修正。");
            Directory.CreateDirectory(ROOT); AssetDatabase.Refresh();
            Directory.CreateDirectory(Path.GetDirectoryName(AUDIO));
            File.Copy("Migration/Mountain/Sources/Assets/Audio/旗ばさばさ.mp3", AUDIO);
            AssetDatabase.ImportAsset(AUDIO, ImportAssetOptions.ForceSynchronousImport);
            var texture = new Texture2D(2, 2); texture.SetPixels(new[] { Color.white, Color.white, Color.white, Color.white }); texture.Apply();
            File.WriteAllBytes(ROOT + "/WindWhite.png", texture.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(ROOT + "/WindWhite.png", ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(ROOT + "/WindWhite.png"));
            importer.textureType = TextureImporterType.Sprite; importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 2; importer.filterMode = FilterMode.Point; importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed; importer.SaveAndReimport();
            var fieldObject = new GameObject("WindwardSelfWind");
            WindwardWindField prefab;
            try
            {
                fieldObject.AddComponent<BoxCollider2D>().size = new Vector2(14, 6);
                fieldObject.GetComponent<BoxCollider2D>().isTrigger = true;
                var view = fieldObject.AddComponent<SpriteRenderer>(); view.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(ROOT + "/WindWhite.png"));
                view.drawMode = SpriteDrawMode.Sliced; view.size = new Vector2(14, 6); view.sortingOrder = -1;
                fieldObject.AddComponent<WindwardWindField>();
                prefab = PrefabUtility.SaveAsPrefabAsset(fieldObject, ROOT + "/WindwardSelfWind.prefab").GetComponent<WindwardWindField>();
            }
            finally { UnityEngine.Object.DestroyImmediate(fieldObject); }
            var source = AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/GameResource/Resources/Config/WindwardPlayer/WindwardScheme.asset"));
            var scheme = PlayerSchemeStructureWorkflow.CopyIndependent(source, SCHEME, ROOT + "/WindwardFlagGraph.asset", ROOT + "/WindwardFlag.controller");
            var graph = scheme.Graph; string oldRoot = graph.EntryId;
            var originalRoot = graph.Nodes.First(n => n.Id == oldRoot);
            var tuning = ScriptableObject.CreateInstance<WindwardFlagSettings>(); tuning.name = "WindwardFlagSettings";
            Reference(tuning, "_fieldPrefab", prefab); Reference(tuning, "_sound", AssetDatabase.LoadAssetAtPath<AudioClip>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(AUDIO)));
            var root = ScriptableObject.CreateInstance<WindwardSessionDefinition>(); root.name = "WindwardSession"; Reference(root, "_settings", tuning);
            var locomotion = ScriptableObject.CreateInstance<WindwardLocomotionDefinition>(); locomotion.name = "WindwardLocomotion";
            Reference(locomotion, "_baseDefinition", originalRoot.Definition);
            var flag = ScriptableObject.CreateInstance<WindwardFlagDefinition>(); flag.name = "FlagWave";
            foreach (var item in new ScriptableObject[] { tuning, root, locomotion, flag }) AssetDatabase.AddObjectToAsset(item, graph);
            graph.Configure("windward-session", graph.Nodes.Select(n => n.Id == oldRoot ? new EmberFsmNode(n.Id, n.DisplayName,
                locomotion, "windward-session", n.DefaultChildId, n.Bindings.Concat(new[] {
                    new EmberFsmTargetBinding("windward-flag-ground", "windward-flag-ground"),
                    new EmberFsmTargetBinding("windward-flag-air", "windward-flag-air") }).ToArray()) : n)
                .Concat(new[] {
                    new EmberFsmNode("windward-session", "风径会话", root, null, oldRoot),
                    new EmberFsmNode("windward-flag-ground", "地面挥旗", flag, oldRoot, null, new EmberFsmTargetBinding("return", "air")),
                    new EmberFsmNode("windward-flag-air", "空中挥旗", flag, oldRoot, null, new EmberFsmTargetBinding("return", "air")) }).ToArray());
            if (!graph.Inspect(typeof(PlayerContext)).IsValid) throw new InvalidOperationException("S2 图校验失败。");
            var controller = (AnimatorController)scheme.Animation.Controller;
            var ground = Clip("WindwardGroundFlag", "flag", 7, new[] { 0f, 2f/60, 6f/60, 9f/60, 13f/60, 17f/60, 23f/60 });
            var air = Clip("WindwardAirFlag", "flag-sky", 3, new[] { 0f, 9f/60, 17f/60 });
            AddSlot(scheme.Animation, controller, "windward-session", source.Animation.Slots.First(s => s.NodeId == "idle").Clip);
            AddSlot(scheme.Animation, controller, "windward-flag-ground", ground);
            AddSlot(scheme.Animation, controller, "windward-flag-air", air);
            CopyBaselineAnchors(scheme.Animation);
            AssetDatabase.SaveAssetIfDirty(graph); AssetDatabase.SaveAssetIfDirty(controller);
            PlayerSchemeWorkflow.Validate(scheme); PlayerSchemeWorkflow.Save(scheme);
            var config = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Development/Windward/WindwardWhiteboxConfig.asset")));
            config.name = "WindwardFlagWhiteboxConfig"; Reference(config, "_scheme", scheme);
            using (var so = new SerializedObject(config)) { so.FindProperty("_scene").stringValue = "WindwardFlagWhitebox"; so.ApplyModifiedPropertiesWithoutUndo(); }
            AssetDatabase.CreateAsset(config, CONFIG);
            string inputPath = "Assets/GameResource/Resources/Config/GameInput/GameInputActions.inputactions";
            File.Copy(inputPath, ROOT + "/GameInputActions.before-s2.txt");
            var actions = InputActionAsset.FromJson(File.ReadAllText(inputPath));
            try
            {
                var map = actions.FindActionMap("Gameplay", true);
                if (map.FindAction("Flag") != null) throw new InvalidOperationException("Flag 输入已存在，不能覆盖。");
                var input = map.AddAction("Flag", InputActionType.Button); input.expectedControlType = "Button";
                input.AddBinding("<Keyboard>/j"); input.AddBinding("<Gamepad>/buttonWest");
                File.WriteAllText(inputPath, actions.ToJson());
            }
            finally { UnityEngine.Object.DestroyImmediate(actions); }
            AssetDatabase.ImportAsset(inputPath, ImportAssetOptions.ForceSynchronousImport);
            if (!AssetDatabase.CopyAsset("Assets/Game/Development/Windward/WindwardWhitebox.unity", SCENE)) throw new IOException("白盒复制失败。");
            string previousScene = EditorSceneManager.GetActiveScene().path;
            var scene = EditorSceneManager.OpenScene(SCENE, OpenSceneMode.Single);
            var player = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<PlayerController>(true)).Single();
            player.gameObject.AddComponent<WindwardFlagActor>();
            EditorSceneManager.SaveScene(scene); EditorSceneManager.OpenScene(previousScene, OpenSceneMode.Single);
            return "S2 独立方案/图/动画/风场/声音/Flag 输入/专用白盒已创建并校验；运行验收待执行。";
        }
        #endregion
    }
}
